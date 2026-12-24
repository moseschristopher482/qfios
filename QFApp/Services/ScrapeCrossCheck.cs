using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>冲突里的一条源记录（含该源原文，供事后核对）。</summary>
public sealed class ScrapeConflictSource
{
	[JsonPropertyName("源")]
	public string Source { get; set; } = "";

	[JsonPropertyName("取值")]
	public string Value { get; set; } = "";

	[JsonPropertyName("原文")]
	public string Raw { get; set; } = "";
}

/// <summary>一条抓取冲突（<c>XY\抓取冲突.json</c> 里的一项）。</summary>
public sealed class ScrapeConflict
{
	[JsonPropertyName("期号")]
	public int Period { get; set; }

	[JsonPropertyName("时间")]
	public string Time { get; set; } = "";

	[JsonPropertyName("结论")]
	public string Verdict { get; set; } = "";

	[JsonPropertyName("各源")]
	public List<ScrapeConflictSource> Sources { get; set; } = new List<ScrapeConflictSource>();

	public string Line()
	{
		return Period.ToString("000") + "期  " + Verdict + "  " + Time;
	}
}

/// <summary>一次交叉校验的结果。</summary>
public sealed class ScrapeCheckResult
{
	public int Period { get; set; }
	public int Year { get; set; }
	/// <summary>true = 有足够一致的源，已入库（或本地本来就有该期）。</summary>
	public bool Ok { get; set; }
	/// <summary>true = 这次真的写进了 2新澳.txt。</summary>
	public bool Wrote { get; set; }
	/// <summary>同意票数。</summary>
	public int Agree { get; set; }
	/// <summary>成功抓到该期的源数。</summary>
	public int Total { get; set; }
	/// <summary>一致的取值（"2026-12-10,344,34,36,38,20,23,40,T13"）。</summary>
	public string Value { get; set; } = "";
	/// <summary>「N 个源全部一致 / 有一致多数（…）/ 全不一致 / 源上暂无该期」。</summary>
	public string Verdict { get; set; } = "";
	/// <summary>失败原因（没源可用 / 所有源都没有这一期）。</summary>
	public string Error { get; set; } = "";
	public ScrapeConflict Conflict { get; set; }

	public string Message()
	{
		string head = Period > 0 ? (Year > 0 ? Year + " 年 " : "") + "第 " + Period + " 期：" : "";
		if (!string.IsNullOrEmpty(Error)) return head + Error;
		string s = head + Verdict;
		if (Value.Length > 0) s += "（" + Value + "）";
		if (Wrote) s += "　已写入 " + ScrapeDrawFile.FilePath;
		return s;
	}
}

/// <summary>
/// 多源交叉校验：同一期从多个已启用的开奖数据源（<c>XY\更新源.ini</c> 里的整份文本源）各抓一次，按号码比对。
///
///   · 全部一致（只有 1 种取值）        → 入库；
///   · 有一致多数（票数 ≥ 2 且无并列）  → 入库，并记「有 N 个源不一致」；
///   · 全不一致 / 并列最多              → 不入库，写 <c>XY\抓取冲突.json</c>（含各源原文）；
///   · 只有一个源抓到                  → 入库，日志里标明「仅 1 个源，无法交叉」。
///
/// 手机端「开奖数据」页的「⚠ 冲突(N)」按钮列的就是抓取冲突.json 里的内容。
/// </summary>
public static class ScrapeCrossCheck
{
	private static readonly object Gate = new object();
	private static readonly JsonSerializerOptions JsonOpt = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static string FilePath
	{
		get { return Path.Combine(ScrapeLog.RootDir, "抓取冲突.json"); }
	}

	/// <summary>对某一期跑一次交叉校验（换源 + 重试都在 ScrapeRetry 里做）。</summary>
	public static async Task<ScrapeCheckResult> CheckAsync(int period, int year, CancellationToken ct)
	{
		ScrapeCheckResult r = new ScrapeCheckResult { Period = period, Year = year };
		if (period <= 0)
		{
			r.Error = "期号为空";
			return r;
		}
		if (year <= 0) year = DateTime.Now.Year;
		r.Year = year;

		List<DrawSource> sources = ScrapeRetry.TxtSources();
		if (sources.Count == 0)
		{
			r.Error = "没有可用的开奖数据源（XY\\更新源.ini 里没配整份文本源）";
			ScrapeLog.Write(period, "-", "失败", 0, r.Error);
			return r;
		}

		// 每个源各自取一次（源级失败不影响别的源），顺便留下原文
		List<ScrapeConflictSource> ok = new List<ScrapeConflictSource>();
		Dictionary<string, string> raw = new Dictionary<string, string>(StringComparer.Ordinal);
		List<string> fails = new List<string>();
		foreach (DrawSource s in sources)
		{
			if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
			ScrapeFetch f;
			try { f = await ScrapeRetry.FetchOneAsync(s, ct, period).ConfigureAwait(false); }
			catch (OperationCanceledException) { throw; }
			catch (Exception ex) { fails.Add((s.Name ?? "?") + "：" + ex.Message); continue; }

			if (!f.Ok)
			{
				fails.Add((s.Name ?? "?") + "：" + (f.Reason ?? "失败"));
				continue;
			}
			Draw hit = ScrapeRetry.FindPeriod(f.All, period, year);
			if (hit == null)
			{
				fails.Add((s.Name ?? "?") + "：源上暂无该期");
				continue;
			}
			string name = s.Name ?? "?";
			ok.Add(new ScrapeConflictSource { Source = name, Value = Signature(hit) });
			if (!raw.ContainsKey(name)) raw[name] = f.RawText ?? "";
		}

		r.Total = ok.Count;
		if (ok.Count == 0)
		{
			string why = fails.Count == 0 ? "没有源可用" : string.Join("；", fails.ToArray());
			r.Error = "所有源都抓不到这一期：" + why;
			ScrapeLog.Write(period, "-", "失败", 0, r.Error);
			return r;
		}

		// 按取值分组投票
		Dictionary<string, int> votes = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (ScrapeConflictSource x in ok)
		{
			int n;
			votes.TryGetValue(x.Value, out n);
			votes[x.Value] = n + 1;
		}
		string winnerValue = "";
		int winnerVotes = 0;
		bool tie = false;
		foreach (KeyValuePair<string, int> kv in votes)
		{
			if (kv.Value > winnerVotes) { winnerVotes = kv.Value; winnerValue = kv.Key; tie = false; }
			else if (kv.Value == winnerVotes) tie = true;
		}
		string winnerSource = "";
		foreach (ScrapeConflictSource x in ok)
		{
			if (x.Value == winnerValue) { winnerSource = x.Source; break; }
		}

		r.Agree = winnerVotes;
		r.Value = winnerValue;

		bool accept;
		if (votes.Count == 1)
		{
			r.Verdict = ok.Count + " 个源全部一致";
			accept = true;
		}
		else if (winnerVotes >= 2 && !tie)
		{
			int diff = ok.Count - winnerVotes;
			r.Verdict = "有一致多数（" + winnerVotes + "/" + ok.Count + " 源一致，有 " + diff + " 个源不一致）";
			accept = true;
		}
		else
		{
			r.Verdict = "全不一致（" + ok.Count + " 个源 " + votes.Count + " 种取值）";
			accept = false;
		}

		if (!accept)
		{
			// 不入库：把各源取值 + 各源原文写进抓取冲突.json
			ScrapeConflict c = new ScrapeConflict
			{
				Period = period,
				Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
				Verdict = r.Verdict
			};
			foreach (ScrapeConflictSource x in ok)
			{
				x.Raw = RawLine(raw, x.Source, period, year);
				c.Sources.Add(x);
			}
			r.Conflict = c;
			AppendConflict(c);
			ScrapeLog.Write(period, "-", "冲突", 0, r.Verdict + "，未入库，已写 " + FilePath);
			return r;
		}

		// 入库：按一致取值造一条 Draw，只增不减地并进 2新澳.txt
		Draw draw = FromSignature(winnerValue);
		if (draw == null)
		{
			r.Error = "一致取值解析失败：" + winnerValue;
			ScrapeLog.Write(period, winnerSource, "失败", 0, r.Error);
			return r;
		}
		int added;
		int total = ScrapeDrawFile.Merge(new List<Draw> { draw }, out added);
		r.Wrote = added > 0;
		r.Ok = true;
		// 这一期已经入库了：把同期的历史冲突一并清掉，免得「⚠ 冲突(N)」一直挂着旧账
		ResolveConflict(period);
		ScrapeLog.Write(period, winnerSource, "成功", 0,
			r.Verdict + (added > 0 ? "，已入库（共 " + total + " 期）" : "，本地已有该期，未重复写盘"));
		return r;
	}

	/// <summary>「YYYY-MM-DD,期号,6 码,T 特」→ 一条 Draw（解析不出返回 null）。</summary>
	private static Draw FromSignature(string sig)
	{
		if (string.IsNullOrEmpty(sig)) return null;
		List<Draw> list;
		try { list = DrawStore.Parse(sig); }
		catch { return null; }
		return list.Count == 1 ? list[0] : null;
	}

	/// <summary>一条记录的比较签名（日期 + 期号 + 7 个号码，逗号 + T）。</summary>
	private static string Signature(Draw d)
	{
		int n = d.BallCount > 0 && d.BallCount <= d.Balls.Length ? d.BallCount : 7;
		StringBuilder sb = new StringBuilder();
		sb.Append(d.Date ?? "").Append(',').Append(d.Period.ToString("D3", CultureInfo.InvariantCulture));
		for (int i = 0; i < n; i++)
		{
			sb.Append(i == 6 ? ",T" : ",").Append(d.Balls[i].ToString("D2", CultureInfo.InvariantCulture));
		}
		return sb.ToString();
	}

	/// <summary>取某个源里「这一期」的原文行（找不到就给该源前 200 字）。</summary>
	private static string RawLine(Dictionary<string, string> raw, string name, int period, int year)
	{
		string text;
		if (!raw.TryGetValue(name, out text) || string.IsNullOrEmpty(text)) return "";
		try
		{
			foreach (string lineRaw in text.Replace("\r", "").Split('\n'))
			{
				string line = lineRaw.Trim();
				if (line.Length < 8) continue;
				List<Draw> one;
				try { one = DrawStore.Parse(line); }
				catch { continue; }
				if (one.Count != 1) continue;
				Draw d = one[0];
				if (d.Period != period) continue;
				int y = 0;
				if (d.Date.Length >= 4) int.TryParse(d.Date.Substring(0, 4), out y);
				if (y != year) continue;
				return line.Length > 300 ? line.Substring(0, 300) : line;
			}
			return text.Length > 200 ? text.Substring(0, 200) + "…" : text;
		}
		catch
		{
			return "";
		}
	}

	// ---------------- 冲突文件读写 ----------------

	private static void AppendConflict(ScrapeConflict c)
	{
		if (c == null) return;
		lock (Gate)
		{
			List<ScrapeConflict> list = LoadCore();
			list.RemoveAll(x => x != null && x.Period == c.Period);   // 同期只留最新一条
			list.Add(c);
			list.Sort(delegate (ScrapeConflict a, ScrapeConflict b) { return b.Period.CompareTo(a.Period); });
			SaveCore(list);
		}
	}

	private static List<ScrapeConflict> LoadCore()
	{
		List<ScrapeConflict> list = null;
		try
		{
			string f = FilePath;
			if (File.Exists(f))
			{
				string s = File.ReadAllText(f, Encoding.UTF8);
				if (!string.IsNullOrWhiteSpace(s)) list = JsonSerializer.Deserialize<List<ScrapeConflict>>(s);
			}
		}
		catch
		{
			list = null;
		}
		if (list == null) list = new List<ScrapeConflict>();
		return list;
	}

	private static void SaveCore(List<ScrapeConflict> list)
	{
		try
		{
			string f = FilePath;
			string dir = Path.GetDirectoryName(f);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
			if (list == null || list.Count == 0)
			{
				if (File.Exists(f)) File.Delete(f);     // 空表就删文件，「冲突(N)」自然回到 0
				return;
			}
			string tmp = f + ".tmp";
			File.WriteAllText(tmp, JsonSerializer.Serialize(list, JsonOpt), new UTF8Encoding(false));
			File.Move(tmp, f, true);
		}
		catch
		{
		}
	}

	/// <summary>清掉某一期的冲突记录（该期已经按多数入库后调用）。</summary>
	public static void ResolveConflict(int period)
	{
		lock (Gate)
		{
			List<ScrapeConflict> list = LoadCore();
			if (list.RemoveAll(x => x != null && x.Period == period) > 0) SaveCore(list);
		}
	}

	/// <summary>当前冲突列表（期号倒序）。</summary>
	public static List<ScrapeConflict> Conflicts()
	{
		lock (Gate) { return LoadCore(); }
	}

	public static int Count()
	{
		return Conflicts().Count;
	}

	public static void Clear()
	{
		lock (Gate) { SaveCore(new List<ScrapeConflict>()); }
	}

	/// <summary>给界面用的一段文字。</summary>
	public static string Describe()
	{
		List<ScrapeConflict> list = Conflicts();
		if (list.Count == 0) return "没有抓取冲突（" + FilePath + "）";
		StringBuilder sb = new StringBuilder();
		sb.Append("抓到 ").Append(list.Count).Append(" 条冲突（").Append(FilePath).Append("）：");
		foreach (ScrapeConflict c in list)
		{
			sb.Append("\n· ").Append(c.Line());
			foreach (ScrapeConflictSource s in c.Sources) sb.Append("\n    ").Append(s.Source).Append("：").Append(s.Value);
		}
		return sb.ToString();
	}
}
