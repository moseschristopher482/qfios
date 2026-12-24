using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>一个期号抓到的结果：期号 + 该期的取值列表（一条一行，去重后按页面顺序）。</summary>
public sealed class AiGrabEntry
{
	public int Period { get; set; }
	/// <summary>该期取值的显示行，例如「345 → 虎,兔,马」。</summary>
	public string Line { get; set; } = "";
	public List<string> Values { get; } = new List<string>();
	/// <summary>该期每个值出现了几次（Values 已去重，统计行要用原始次数）。</summary>
	public Dictionary<string, int> Counts { get; } = new Dictionary<string, int>(StringComparer.Ordinal);
}

/// <summary>
/// 「结果示例（可选）」：用户贴的一两行期望格式，例如
/// <code>
/// 344 → 杀蓝波
/// 343 杀红波
/// </code>
/// 每行「期号 → 值」和「期号 值」都要能认；也可以只有值（不写期号）。
/// 只在提示词里当「形态示例」用：值和示例同一种短词形态，别抓成人名/标题。
/// </summary>
public sealed class ResultSample
{
	/// <summary>用户填了可用的示例。</summary>
	public bool Has { get; private set; }
	/// <summary>示例原文（提示词里原样给 AI 看）。</summary>
	public string Raw { get; private set; } = "";
	/// <summary>示例里的「值」（箭头/空格右边那截）。</summary>
	public List<string> Values { get; } = new List<string>();
	/// <summary>示例里的期号。</summary>
	public List<int> Periods { get; } = new List<int>();

	/// <summary>解析示例文本；空文本/认不出值时 Has = false。</summary>
	public static ResultSample Parse(string text)
	{
		ResultSample s = new ResultSample();
		s.Raw = (text ?? "").Trim();
		if (s.Raw.Length == 0) return s;

		foreach (string rawLine in s.Raw.Replace("\r", "").Split('\n'))
		{
			string line = (rawLine ?? "").Trim();
			if (line.Length == 0) continue;

			int period = 0;
			string rest = line;
			// 「344 → 杀蓝波」「344期 杀蓝波」「344 杀蓝波」「第344期：杀蓝波」
			Match m = Regex.Match(line, @"^(?:第)?\s*(\d{1,4})\s*期?");
			if (m.Success && m.Groups[1].Value.Length > 0)
			{
				int.TryParse(m.Groups[1].Value, out period);
				rest = line.Substring(m.Index + m.Length);
			}
			// 去掉箭头/等号/冒号/顿号这类分隔符
			rest = Regex.Replace(rest, @"^[\s\-–—→➜>»=＝:：|,，、·]+", "").Trim();
			rest = rest.Trim('【', '】', '[', ']', '「', '」', '『', '』', '"', '\'', '(', ')', '（', '）');
			rest = Regex.Replace(rest, @"\s+", "").Trim();
			if (rest.Length == 0) continue;

			s.Values.Add(rest);
			if (period > 0) s.Periods.Add(period);
		}
		s.Has = s.Values.Count > 0;
		return s;
	}

	/// <summary>
	/// 抓到的值是否和示例同一种形态：和示例值共用一个字（「杀蓝波」↔「蓝波单」都含「蓝」「波」），
	/// 或示例本身就是单字（生肖/尾数这类）且值也是单字。
	/// </summary>
	public bool Matches(string value)
	{
		if (!Has) return true;
		if (string.IsNullOrEmpty(value)) return false;
		foreach (string s in Values)
		{
			if (s.Length == 1 && value.Length == 1) return true;
			foreach (char c in s)
			{
				if (value.IndexOf(c) >= 0) return true;
			}
		}
		return false;
	}
}

/// <summary>
/// 「AI 抓数据」的结果：Ok=true 时 Message 是成功那句话（含期号/条数/保存位置），
/// Ok=false 时 Message 已经是一句人话（不含正则/异常名/技术名词），页面直接显示就行。
/// </summary>
public sealed class AiGrabResult
{
	public bool Ok { get; set; }
	public string Kind { get; set; } = "";
	/// <summary>整批抓到的期数（= 写出的文件数）。</summary>
	public int PeriodCount { get; set; }
	/// <summary>整批抓到的条数（各期取值个数之和）。</summary>
	public int TotalRows { get; set; }
	/// <summary>页面直接显示的那一句话（成功/失败都只有这一句）。</summary>
	public string Message { get; set; } = "";
	/// <summary>成功时第一个写出的文件（绝对路径）。</summary>
	public string SavedPath { get; set; } = "";
	public List<string> SavedPaths { get; } = new List<string>();
	/// <summary>抓到的期号（新的在前）。</summary>
	public List<AiGrabEntry> Entries { get; } = new List<AiGrabEntry>();
	/// <summary>成功的那条网址。</summary>
	public string Url { get; set; } = "";
	/// <summary>「共抓 N 期 / M 条，已保存到 XY\自定义统计\杀半波\」——预览上方那行。</summary>
	public string CountLine { get; set; } = "";
	/// <summary>跨期汇总：「===== 汇总（本次 N 期） =====」下面按出现期数分组。</summary>
	public string Summary { get; set; } = "";
	/// <summary>页面里出现、但没抓到值的期号（新的在前，最多 12 个）。</summary>
	public List<int> MissingPeriods { get; } = new List<int>();
}

/// <summary>
/// 「AI 抓数据」：用户只给「类型名 + 网址 + 要抓什么」，剩下全自动——
///
///   1. 抓网页（GBK/UTF-8 自动判；一个网址打不开就换下一个）；
///   2. 去掉 script/style 截 ≤15KB 正文喂给 AI（Key / 地址 / 模型都复用 AI 页面那一套）；
///   3. 要 AI 只回 {"kind","listPattern","itemPattern","contentPattern"}，本机校验规则能不能用、
///      能不能真抓到东西，不行就带上原因重试（最多 3 轮，用户看不到这些）；
///   4. 用 AI 给的规则解析页面（复用 SourceScraper 的解析/归一化），得到「期号 → 值列表」；
///   5. 至少 1 条且期号认得出才算成功：每期存一份 XY\自定义统计\{类型}\{期号}.txt
///      （格式与现有统计一致：期号= / 正文统计行）；
///   6. 成功后把这条规则「追加」进 XY\抓取源.json（只追加，不动用户手改过的条目），
///      下次类型下拉里就能选到这个类型。
///
/// 失败只回一句人话（见 <see cref="AiGrabResult.Message"/>），绝不把正则/异常原样抛给用户。
/// </summary>
public static class AiGrab
{
	/// <summary>一次最多处理几个网址（多了费钱也费时间）。</summary>
	public const int MaxUrls = 6;
	/// <summary>预览最多显示多少条（期）。</summary>
	public const int MaxPreview = 10;
	/// <summary>一个网址最多让 AI 试几轮（含换详情页内容再问一次）。</summary>
	private const int MaxRounds = 3;

	/// <summary>给 AI 的正文片段上限：和「抓取源」AI 配规则保持同一口径。</summary>
	public const int MaxExcerpt = ScrapeRuleAi.MaxExcerpt;

	private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(40) };

	// ------------------------------------------------------------------ 目录 / 类型

	/// <summary>自定义统计根目录：XY\自定义统计。</summary>
	public static string RootDir
	{
		get
		{
			XyDirs.Ensure();
			return Path.Combine(XyDirs.Root, "自定义统计");
		}
	}

	/// <summary>类型名做目录名：去掉路径非法字符，空串兜底成「自定义」。</summary>
	public static string SafeKind(string kind)
	{
		string s = (kind ?? "").Trim();
		try
		{
			foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
		}
		catch
		{
		}
		s = s.Replace('/', '_').Replace('\\', '_').Replace(':', '_').Trim();
		if (s.Length == 0) s = "自定义";
		if (s.Length > 40) s = s.Substring(0, 40);
		return s;
	}

	/// <summary>该类型的保存目录（自动创建）：XY\自定义统计\{类型}\。</summary>
	public static string DirOf(string kind)
	{
		string d = Path.Combine(RootDir, SafeKind(kind));
		try { Directory.CreateDirectory(d); } catch { }
		return d;
	}

	/// <summary>界面显示用的保存位置（不露手机上的真实路径）：XY\自定义统计\{类型}\。</summary>
	public static string DisplayDir(string kind)
	{
		return "XY\\自定义统计\\" + SafeKind(kind) + "\\";
	}

	/// <summary>已有的类型名（抓取源里出现过的 + 两个常用类型），页面「选已有」用。</summary>
	public static List<string> KnownKinds()
	{
		List<string> list = new List<string>();
		try
		{
			foreach (string k in SourceScraper.Kinds())
			{
				if (!string.IsNullOrEmpty(k) && !list.Contains(k)) list.Add(k);
			}
		}
		catch
		{
		}
		foreach (string k in new[] { "一肖", "七尾" })
		{
			if (!list.Contains(k)) list.Add(k);
		}
		return list;
	}

	// ------------------------------------------------------------------ 主流程

	/// <summary>
	/// 跑一次「AI 抓数据」。urlsText 是多行网址（一行一个）；want 是「要抓什么」的白话；
	/// sampleText 是「结果示例（可选）」，填了就按示例的形态抓。
	/// 整个过程不抛异常：任何失败都折成 <see cref="AiGrabResult.Message"/> 里的一句人话。
	/// </summary>
	public static async Task<AiGrabResult> RunAsync(string kind, string urlsText, string want,
		IProgress<string> progress, CancellationToken ct, string sampleText = null, int grabPeriods = 1)
	{
		AiGrabResult r = new AiGrabResult { Kind = (kind ?? "").Trim() };
		string wantText = (want ?? "").Trim();
		ResultSample sample = ResultSample.Parse(sampleText);
		List<string> urls = ParseUrls(urlsText);
		if (r.Kind.Length == 0) return Fail(r, "❌ 先填一下类型名（比如 一肖、七尾）。");
		if (wantText.Length == 0) return Fail(r, "❌ 再填一下要抓什么（比如 每期的生肖）。");
		if (urls.Count == 0) return Fail(r, "❌ 先填网址，一行一个。");
		if (ScrapeRuleAi.ApiKey.Length == 0)
			return Fail(r, "❌ 还没填 AI 的 Key：到 AI 页面填好，再回来点开始。");

		bool anyPageOk = false;
		// 自检最后一轮的问题（空 = 没有这个问题）：最终提示要按原因说人话
		string lastProblem = "";
		for (int i = 0; i < urls.Count; i++)
		{
			ct.ThrowIfCancellationRequested();
			string url = urls[i];
			progress?.Report(urls.Count > 1
				? "正在打开第 " + (i + 1) + "/" + urls.Count + " 个网页…"
				: "正在打开网页…");

			string html = "";
			try
			{
				html = await SourceScraper.FetchPageAsync(url, ct);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch
			{
				continue;   // 这个网址打不开 → 自动换下一个
			}
			if (string.IsNullOrWhiteSpace(html)) continue;
			anyPageOk = true;

			string excerpt = ScrapeRuleAi.BuildExcerpt(html, null);
			if (excerpt.Length == 0) continue;

			GrabOutcome got;
			try
			{
				got = await TryUrlAsync(r.Kind, wantText, sample, url, html, excerpt, progress, ct);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (AiGrabAiException ex)
			{
				// AI 那边的问题：Key / 额度 / 连不上 —— 换网址也没用，直接给人话
				return Fail(r, ex.Human);
			}
			catch
			{
				got = null;
			}
			if (got != null && got.Rows.Count > 0 && got.Problem.Length == 0)
			{
				AiGrabEntry[] entries = GroupByPeriod(got.Rows);
				if (entries.Length > 0)
				{
					// 期数口径（用户要求）：目标期 = 开奖记录「最新开出的一期 + 1」，只存目标期这一条
					Draw latestDrawn = FindLatestDrawn();
					if (latestDrawn != null)
					{
						string targetPeriod = DrawText.NextPeriod(latestDrawn).Trim();
						string newest = entries[0].Period.ToString();
						int tp0 = 0;
						int.TryParse(targetPeriod.TrimStart('0'), out tp0);
						int wantN = Math.Max(1, Math.Min(10, grabPeriods));
						System.Collections.Generic.HashSet<string> targets = new System.Collections.Generic.HashSet<string>();
						for (int k = 0; k < wantN; k++)
						{
							int pv = tp0 - k;
							if (pv <= 0) break;
							targets.Add(pv.ToString());
						}
						List<AiGrabEntry> hits = new List<AiGrabEntry>();
						foreach (AiGrabEntry e2 in entries)
						{
							if (targets.Contains(e2.Period.ToString())) hits.Add(e2);
						}
						if (hits.Count == 0)
						{
							string recent = "";
							for (int ri = 0; ri < Math.Min(3, entries.Length); ri++) recent += (ri > 0 ? "、" : "") + entries[ri].Period + " 期";
							return Fail(r, "❌ 页面还没有 " + targetPeriod + " 期的数据（最新是 " + newest + " 期），等开奖后再试。\n页面上最近的期号：" + recent);
						}
						if (!SamePeriod(newest, targetPeriod))
							return Fail(r, "❌ 抓到的不是最新一期（页面最新 " + newest + "，目标 " + targetPeriod + "），未保存。");
						progress?.Report("正在保存…");
						List<string> paths = SaveAll(r, hits.ToArray(), url);
						if (paths.Count == 0) return Fail(r, "❌ 抓到了，但没存下来，稍后再试一次。");
						Remember(got.Rule, wantText);
						return Succeed(r, hits.ToArray(), paths, url, html);
					}

					progress?.Report("正在保存…");
					List<string> paths2 = SaveAll(r, entries, url);
					if (paths2.Count == 0) return Fail(r, "❌ 抓到了，但没存下来，稍后再试一次。");
					Remember(got.Rule, wantText);
					return Succeed(r, entries, paths2, url, html);
				}

			}
			// 这个网址没抓到 → 继续换下一个
			if (got != null && got.Problem.Length > 0) lastProblem = got.Problem;
		}

		if (!anyPageOk) return Fail(r, "❌ 这个网址打不开，换个网址试试？");
		if (lastProblem.Length > 0)
		{
			if (lastProblem.IndexOf("人名", StringComparison.Ordinal) >= 0
				|| lastProblem.IndexOf("标题", StringComparison.Ordinal) >= 0)
				return Fail(r, "❌ 抓到的像是人名/标题，不是你要的数据。试试在「结果示例」里贴一行期望格式。");
			if (lastProblem.IndexOf("形态", StringComparison.Ordinal) >= 0)
				return Fail(r, "❌ 抓到的和「结果示例」不是同一种格式，试试把示例改成页面上真实的样子。");
			return Fail(r, "❌ 抓到的数据不太对：换个网址，或在「结果示例」里贴一行期望格式。");
		}
		return Fail(r, "❌ 没抓到数据：这个页面里没找到你说的“" + Trim(wantText, 12) + "”，换个网址试试？");
	}

	/// <summary>一次尝试的结果：规则 + 解析出来的行。</summary>
	private sealed class GrabOutcome
	{
		public ScrapeRule Rule;
		public List<StatRow> Rows = new List<StatRow>();
		/// <summary>自检没通过时的问题描述（空 = 通过）。</summary>
		public string Problem = "";
	}

	/// <summary>
	/// 对一条网址：问 AI → 校验 → 解析，最多 3 轮。
	/// 如果 AI 说这个页面只是「一堆链接」，第 2 轮就把其中一条内容页的内容也给它看，
	/// 让它按内容页写取值的写法；这时取链接的那条规则沿用上一轮的（这样每一列的内容页都会被抓到，
	/// 不会只抓到看过的这一条）。
	/// </summary>
	private static async Task<GrabOutcome> TryUrlAsync(string kind, string want, ResultSample sample, string url,
		string html, string excerpt, IProgress<string> progress, CancellationToken ct)
	{
		string forAi = excerpt;
		string note = "";
		string previousJson = "";
		string failure = "";
		// 已经验证过能取到链接的「列表规则」：下一轮如果 AI 只写了取值，就拼在它前面用
		string listPatternSoFar = "";
		GrabOutcome last = null;

		for (int round = 0; round < MaxRounds; round++)
		{
			ct.ThrowIfCancellationRequested();
			progress?.Report(round == 0 ? "AI 正在看网页…" : "AI 正在再试一次…");

			string user = BuildPrompt(kind, want, sample, url, forAi, note, previousJson, failure);
			string content = await ChatAsync("你是网页抓取规则生成器。只输出一个 JSON 对象，不要解释，不要 markdown。", user, ct);
			previousJson = content;

			ScrapeRule rule = ReadRule(content, kind, url, out string ruleError);
			if (rule == null)
			{
				failure = "上一次输出不能直接用：" + ruleError;
				continue;
			}

			ScrapeRule use = rule;
			if (listPatternSoFar.Length > 0 && string.IsNullOrWhiteSpace(rule.ListPattern))
			{
				use = rule.Clone();
				use.ListPattern = listPatternSoFar;
			}

			SourceResult sr;
			try
			{
				// 网址本身就是内容页 → 直接用已经抓下来的 HTML 解析，不再联网；
				// 是列表页（规则要给链接）→ 交给 SourceScraper 的列表+详情流程。
				sr = string.IsNullOrWhiteSpace(use.ListPattern)
					? SourceScraper.ParseHtml(use, html, want)
					: await SourceScraper.TestAsync(use, null, ct);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				failure = "用上一次的规则解析时出错：" + Trim(ex.Message, 120);
				continue;
			}

			last = new GrabOutcome { Rule = use };
			if (sr != null)
			{
				foreach (StatRow row in sr.Rows)
				{
					if (row == null || row.Period <= 0 || string.IsNullOrWhiteSpace(row.Value)) continue;
					last.Rows.Add(row);
				}
			}
			// 抓到了，先自检：像不像人名/标题、值和示例形态对不对；不合格就带着问题再问一次
			if (last.Rows.Count > 0)
			{
				string problem = InspectRows(last.Rows, sample, html);
				if (problem.Length == 0) return last;
				last.Problem = problem;
				if (round + 1 >= MaxRounds) return last;
				previousJson = content;
				failure = problem + "。请换一种写法，只抓目标数据本身，不要人名/标题/作者/正文。";
				continue;
			}

			// 一条都没抓到：把原因带回去，必要时换「内容页」内容再问一次
			if (!string.IsNullOrWhiteSpace(rule.ListPattern) && round == 0)
			{
				string detail = await FirstDetailExcerptAsync(rule, html, ct);
				if (detail.Length > 0)
				{
					listPatternSoFar = rule.ListPattern;
					forAi = detail;
					note = "【补充】上面那段是列表页（只有链接）。下面这段是列表里点进去的第一条内容页，"
						+ "同一个站点的每一条内容页结构都一样：要抓的内容在这里面。\n";
					failure = "上一次只写了取链接的规则，没有给出内容页里取值的写法。";
					continue;
				}
			}
			failure = string.IsNullOrEmpty(sr != null ? sr.Error : "")
				? "用上一次的规则，这段内容里一条都没抓到。"
				: "用上一次的规则解析失败：" + Trim(sr.Error, 120);
		}
		return last;
	}

	/// <summary>列表页规则匹配到的第一条链接，抓下来截一段给 AI 当参考（失败返回空串）。</summary>
	private static async Task<string> FirstDetailExcerptAsync(ScrapeRule rule, string listHtml, CancellationToken ct)
	{
		try
		{
			Regex re = new Regex(rule.ListPattern, RegexOptions.IgnoreCase);
			foreach (Match m in re.Matches(listHtml ?? ""))
			{
				string href = "";
				try { href = m.Groups["url"].Success ? m.Groups["url"].Value : (m.Groups.Count > 1 ? m.Groups[1].Value : ""); }
				catch { }
				if (string.IsNullOrWhiteSpace(href)) continue;
				string full = href;
				try { full = new Uri(new Uri(rule.Url), WebUtility.HtmlDecode(href)).ToString(); } catch { }
				string html = await SourceScraper.FetchPageAsync(full, ct);
				string ex = ScrapeRuleAi.BuildExcerpt(html, rule.ContentPattern);
				if (ex.Length > 400) return ex;
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch
		{
		}
		return "";
	}

	// ------------------------------------------------------------------ 期号 / 保存

		/// <summary>开奖记录里最新「已开出」的一期（目标期 = 它的下一期）。</summary>
		private static Draw FindLatestDrawn()
		{
			try
			{
				for (int i = DrawStore.Rows.Count - 1; i >= 0; i--)
				{
					Draw d = DrawStore.Rows[i];
					if (d != null && d.Balls != null && d.Balls.Length >= 7 && d.Balls[0] >= 1) return d;
				}
			}
			catch { }
			return null;
		}

		private static bool SamePeriod(string a, string b)
		{
			if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
			return string.Equals(a.Trim().TrimStart('0'), b.Trim().TrimStart('0'), StringComparison.OrdinalIgnoreCase);
		}

		/// <summary>把解析出来的行按「期号」归并：新的在前，值去重后按页面顺序（同时记住每个值出现几次）。</summary>
	/// <summary>把解析出来的行按「期号」归并：新的在前，值去重后按页面顺序（同时记住每个值出现几次）。</summary>
	private static AiGrabEntry[] GroupByPeriod(List<StatRow> rows)
	{
		List<AiGrabEntry> list = new List<AiGrabEntry>();
		foreach (IGrouping<int, StatRow> g in rows.Where(x => x != null && x.Period > 0)
			.GroupBy(x => x.Period).OrderByDescending(x => x.Key))
		{
			AiGrabEntry e = new AiGrabEntry { Period = g.Key };
			foreach (StatRow row in g)
			{
				string v = NormalizeValue(row.Value);
				if (v.Length == 0) continue;
				int n;
				if (!e.Counts.TryGetValue(v, out n))
				{
					e.Values.Add(v);
					e.Counts[v] = 1;
				}
				else
				{
					e.Counts[v] = n + 1;
				}
			}
			if (e.Values.Count == 0) continue;
			e.Line = g.Key + " → " + string.Join(",", e.Values.ToArray());
			list.Add(e);
		}
		return list.ToArray();
	}

	/// <summary>值统一一下：去掉【】引号、去掉所有空白（「绿波 双」→「绿波双」）。</summary>
	public static string NormalizeValue(string value)
	{
		string s = (value ?? "").Trim();
		if (s.Length == 0) return "";
		s = s.Trim('【', '】', '[', ']', '「', '」', '『', '』', '\u201c', '\u201d', '"', '\'',
			'(', ')', '（', '）', '<', '>', '《', '》', '：', ':', '，', ',', '。', '·', '=', '＊', '*');
		s = Regex.Replace(s, @"\s+", "");
		if (s.Length > 40) s = s.Substring(0, 40);
		return s.Trim();
	}

	/// <summary>每期写一份 XY\自定义统计\{类型}\{期号}.txt（格式与现有统计一致）。返回写出的文件。</summary>
	private static List<string> SaveAll(AiGrabResult r, AiGrabEntry[] entries, string url)
	{
		List<string> paths = new List<string>();
		foreach (AiGrabEntry e in entries)
		{
			string path = SaveOne(r.Kind, e, url);
			if (path.Length > 0) paths.Add(path);
		}
		return paths;
	}

	private static string SaveOne(string kind, AiGrabEntry entry, string url)
	{
		try
		{
			string body = StatsBody(kind, entry, url);
			StringBuilder sb = new StringBuilder();
			sb.Append("期号=").Append(entry.Period.ToString()).Append("\r\n");
			sb.Append("类型=").Append(kind).Append("\r\n");
			sb.Append("保存时间=").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append("\r\n");
			if (!string.IsNullOrEmpty(url)) sb.Append("来源=").Append(url).Append("\r\n");
			sb.Append("----\r\n");
			sb.Append(body ?? "");

			string path = Path.Combine(DirOf(kind), entry.Period.ToString() + ".txt");
			File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
			return path;
		}
		catch
		{
			return "";
		}
	}

	/// <summary>
	/// 正文（和现有「三肖/七尾」统计一个写法，只是换成按值计数）：
	/// <code>
	/// 📊 344期 杀半波｜共 6 条
	/// 〖6次〗:杀蓝波,(1码)
	/// </code>
	/// </summary>
	private static string StatsBody(string kind, AiGrabEntry entry, string url)
	{
		StringBuilder sb = new StringBuilder();
		int total = 0;
		foreach (KeyValuePair<string, int> kv in entry.Counts) total += kv.Value;
		if (total == 0) total = entry.Values.Count;
		sb.Append("📊 ").Append(entry.Period).Append("期 ").Append(kind).Append("｜共 ").Append(total).Append(" 条\n");
		foreach (IGrouping<int, KeyValuePair<string, int>> g in entry.Counts
			.GroupBy(x => x.Value)
			.OrderByDescending(g2 => g2.Key)
			.ThenBy(g2 => g2.First().Key, StringComparer.Ordinal))
		{
			List<string> vs = g.Select(x => x.Key).ToList();
			sb.Append("〖").Append(g.Key).Append("次〗:").Append(string.Join(",", vs.ToArray()))
			  .Append(",(").Append(vs.Count).Append("码)\n");
		}
		return sb.ToString();
	}

	/// <summary>
	/// 跨期汇总（页面结果区用）：
	/// <code>
	/// ===== 汇总（本次 10 期） =====
	/// 〖12次〗:杀蓝波,(1个)
	/// </code>
	/// 次数 = 这个值出现在几期里。
	/// </summary>
	public static string BuildSummary(List<AiGrabEntry> entries)
	{
		if (entries == null || entries.Count == 0) return "";
		Dictionary<string, int> freq = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (AiGrabEntry e in entries)
		{
			foreach (string v in e.Values)
			{
				int n;
				freq[v] = freq.TryGetValue(v, out n) ? n + 1 : 1;
			}
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("===== 汇总（本次 ").Append(entries.Count).Append(" 期） =====\n");
		foreach (IGrouping<int, KeyValuePair<string, int>> g in freq
			.GroupBy(x => x.Value)
			.OrderByDescending(g2 => g2.Key)
			.ThenBy(g2 => g2.First().Key, StringComparer.Ordinal))
		{
			List<string> vs = g.Select(x => x.Key).ToList();
			sb.Append("〖").Append(g.Key).Append("次〗:").Append(string.Join(",", vs.ToArray()))
			  .Append(",(").Append(vs.Count).Append("个)\n");
		}
		return sb.ToString().TrimEnd('\n');
	}

	/// <summary>页面里出现、但这次没抓到值的期号（新的在前，最多 12 个；没有就给空表）。</summary>
	private static List<int> FindMissing(string html, AiGrabEntry[] entries)
	{
		List<int> missing = new List<int>();
		if (entries == null || entries.Length == 0) return missing;
		HashSet<int> got = new HashSet<int>();
		foreach (AiGrabEntry e in entries) got.Add(e.Period);
		int newest = 0;
		int oldest = int.MaxValue;
		foreach (AiGrabEntry e in entries)
		{
			if (e.Period > newest) newest = e.Period;
			if (e.Period < oldest) oldest = e.Period;
		}

		HashSet<int> onPage = new HashSet<int>();
		try
		{
			foreach (Match m in Regex.Matches(html ?? "", @"(\d{2,4})\s*期"))
			{
				int p;
				if (!int.TryParse(m.Groups[1].Value, out p)) continue;
				if (p < newest - 80 || p > newest + 10) continue;   // 只认这附近的期，避开别的彩种/年份
				onPage.Add(p);
			}
		}
		catch
		{
		}
		foreach (int p in onPage)
		{
			if (got.Contains(p)) continue;
			if (p < oldest) continue;                               // 比这次抓到的最老一期还老：不算漏
			missing.Add(p);
		}
		missing.Sort(delegate (int a, int b) { return b.CompareTo(a); });
		if (missing.Count > 12) missing = missing.GetRange(0, 12);
		return missing;
	}

	/// <summary>
	/// 抓完的自检：值像不像「人名/标题」、和示例的形态一不一样。
	/// 返回空串 = 合格；否则返回一句内部用的原因（下一轮会连同它一起再问 AI）。
	/// </summary>
	private static string InspectRows(List<StatRow> rows, ResultSample sample, string html)
	{
		if (rows == null || rows.Count == 0) return "一条都没抓到";
		List<string> values = new List<string>();
		foreach (StatRow row in rows)
		{
			string v = NormalizeValue(row.Value);
			if (v.Length == 0) continue;
			if (!values.Contains(v)) values.Add(v);
		}
		if (values.Count == 0) return "抓到的值是空的";

		List<string> suspects = new List<string>();
		foreach (string v in values)
		{
			if (LooksLikeNameOrTitle(v, rows, sample, html)) suspects.Add(v);
		}
		if (suspects.Count > 0 && suspects.Count * 2 >= values.Count)
			return "抓到的像人名/标题（例如「" + Trim(suspects[0], 10) + "」），不是你要的数据";

		if (sample.Has)
		{
			List<string> wrong = new List<string>();
			foreach (string v in values)
			{
				if (!sample.Matches(v)) wrong.Add(v);
			}
			if (wrong.Count > 0 && wrong.Count * 2 >= values.Count)
				return "抓到的值和「结果示例」不是同一种形态（例如「" + Trim(wrong[0], 10) + "」）";
		}
		return "";
	}

	/// <summary>2~4 个汉字、没有「杀/波/肖/尾」这类数据关键字、又在作者/来源旁边或跨期重复 → 判成人名。</summary>
	private static bool LooksLikeNameOrTitle(string value, List<StatRow> rows, ResultSample sample, string html)
	{
		if (string.IsNullOrEmpty(value)) return false;
		if (value.Length >= 10) return true;                 // 一整句 = 标题/正文
		if (value.Length < 2 || value.Length > 4) return false;
		if (!AllHanzi(value)) return false;
		if (sample.Has && sample.Matches(value)) return false;
		if (HasDataWord(value)) return false;

		// 在「作者/编辑/来源/发布」附近出现 → 人名/出处
		if (NearByline(html, value)) return true;

		// 同一个值在很多期里反复出现（目标数据一般不会每期都一模一样）
		HashSet<int> periods = new HashSet<int>();
		foreach (StatRow row in rows)
		{
			if (row == null) continue;
			if (NormalizeValue(row.Value) == value) periods.Add(row.Period);
		}
		return periods.Count >= 2;
	}

	private static bool AllHanzi(string s)
	{
		foreach (char c in s)
		{
			if (c < 0x4E00 || c > 0x9FFF) return false;
		}
		return true;
	}

	/// <summary>像不像「目标数据」的短词：带杀/波/肖/尾/码，或「红单/蓝波/绿波双」这种波色组合，或纯数字。</summary>
	private static bool HasDataWord(string s)
	{
		foreach (char c in "杀波肖尾码")
		{
			if (s.IndexOf(c) >= 0) return true;
		}
		if (Regex.IsMatch(s, @"^(红|蓝|绿|白|金|木|水|火|土)(单|双|波)*$")) return true;
		if (Regex.IsMatch(s, @"^\d+$")) return true;
		return false;
	}

	/// <summary>这个值是否出现在「作者/编辑/来源/发布/责编/记者/出处」附近（前后 30 字内）。</summary>
	private static bool NearByline(string html, string value)
	{
		if (string.IsNullOrEmpty(html) || string.IsNullOrEmpty(value)) return false;
		try
		{
			int from = 0;
			int hits = 0;
			while (hits < 5)
			{
				int i = html.IndexOf(value, from, StringComparison.Ordinal);
				if (i < 0) break;
				hits++;
				int s = Math.Max(0, i - 30);
				int len = Math.Min(html.Length - s, value.Length + 60);
				string near = html.Substring(s, len);
				foreach (string w in new[] { "作者", "编辑", "来源", "发布", "责编", "记者", "出处", "投稿" })
				{
					if (near.IndexOf(w, StringComparison.Ordinal) >= 0) return true;
				}
				from = i + value.Length;
			}
		}
		catch
		{
		}
		return false;
	}

	private static AiGrabResult Succeed(AiGrabResult r, AiGrabEntry[] entries, List<string> paths, string url, string html)
	{
		r.Ok = true;
		r.Url = url ?? "";
		r.Entries.AddRange(entries);
		r.SavedPaths.AddRange(paths);
		r.SavedPath = paths.Count > 0 ? paths[0] : "";
		r.PeriodCount = entries.Length;
		int total = 0;
		foreach (AiGrabEntry e in entries)
		{
			foreach (KeyValuePair<string, int> kv in e.Counts) total += kv.Value;
		}
		if (total == 0)
		{
			foreach (AiGrabEntry e in entries) total += e.Values.Count;
		}
		r.TotalRows = total;
		r.Summary = BuildSummary(new List<AiGrabEntry>(entries));
		r.MissingPeriods.AddRange(FindMissing(html, entries));

		string periods;
		if (entries.Length == 1)
		{
			periods = entries[0].Period + " 期";
		}
		else if (entries.Length == 2)
		{
			periods = entries[0].Period + "、" + entries[1].Period + " 期";
		}
		else
		{
			periods = entries[0].Period + "～" + entries[entries.Length - 1].Period + " 期（共 " + entries.Length + " 期）";
		}
		string where = "已保存到 " + DisplayDir(r.Kind);
		if (entries.Length == 1)
			where += Path.GetFileName(paths[0]);
		else
			where += "（" + paths.Count + " 个文件）";
		r.CountLine = "共抓 " + entries.Length + " 期 / " + total + " 条，已保存到 " + DisplayDir(r.Kind);
		r.Message = "✅ 抓取成功：" + periods + "，共 " + total + " 条，" + where;
		return r;
	}

	private static AiGrabResult Fail(AiGrabResult r, string message)
	{
		r.Ok = false;
		r.Message = message ?? "";
		return r;
	}

	// ------------------------------------------------------------------ 记住类型（追加到抓取源.json）

	/// <summary>
	/// 把这次能用的规则「追加」进 XY\抓取源.json（作为一条普通源），下次类型下拉里就能选到这个类型。
	/// 只追加：同一个类型 + 同一个网址已经有一条源了就不再重复加（否则统计页会把同一份数据算两遍），
	/// 也绝不覆盖用户手改过的条目；这一步失败不影响抓取结果。
	/// </summary>
	private static void Remember(ScrapeRule rule, string want)
	{
		if (rule == null) return;
		try
		{
			foreach (ScrapeRuleStore.ScrapeRuleInfo info in ScrapeRuleStore.Infos())
			{
				ScrapeRule ex = info != null ? info.Rule : null;
				if (ex == null) continue;
				if (!string.Equals((ex.Kind ?? "").Trim(), (rule.Kind ?? "").Trim(), StringComparison.Ordinal)) continue;
				if (!string.Equals((ex.Url ?? "").Trim(), (rule.Url ?? "").Trim(), StringComparison.OrdinalIgnoreCase)) continue;
				return;   // 同类型同网址已经有源了：不重复加（内置的、用户改过的都不动）
			}
			ScrapeRule add = rule.Clone();
			add.Id = "";
			add.Name = rule.Kind + "（AI 抓数据）";
			add.Marker = "";
			add.Notes = "AI 抓数据：" + Trim(want, 60) + " · " + DateTime.Now.ToString("yyyy-MM-dd HH:mm");
			ScrapeRuleStore.Add(add, out _);
		}
		catch
		{
		}
	}

	// ------------------------------------------------------------------ 让 AI 写规则

	private static string BuildPrompt(string kind, string want, ResultSample sample, string url, string excerpt,
		string note, string previousJson, string failure)
	{
		// 提示词头部（「按这个网页写一条抓取规则，只输出 JSON」）可由远端配置覆盖：
		// XY\AI配置.json 的 grabPrompt → 没有就用 AiKnowledge 内置那句。下面的字段要求是本机硬约束，不动。
		StringBuilder sb = new StringBuilder();
		sb.Append(AiKnowledge.GrabPrompt());
		if (sb.Length > 0 && sb[sb.Length - 1] != '\n') sb.Append('\n');
		sb.Append("【类型】").Append(kind).Append('\n');
		sb.Append("【用户要抓什么】").Append(want).Append('\n');
		if (sample != null && sample.Has)
		{
			// 用户贴了示例：按示例的形态抓（每行「期号 → 值」或「期号 值」）
			sb.Append("【结果示例（用户给的期望格式）】\n").Append(Trim(sample.Raw, 400)).Append('\n');
			sb.Append("示例里「→」左边是期号、右边才是要抓的值。只抓示例里「值」那种形态的短词；\n");
			sb.Append("不要人名、不要标题、不要作者、不要段落正文；页面里出现「作者/编辑/来源/发布时间」一律忽略。\n");
		}
		else
		{
			// 没填示例：强制一句约束，别把人名/标题当数据
			sb.Append("【硬性要求】只提取期号与目标数据本身（如“杀蓝波”这类短词），");
			sb.Append("不要人名、不要标题、不要作者、不要段落正文；\n");
			sb.Append("若页面里出现「作者/编辑/来源/发布时间」等字段，一律忽略，绝不能把它们当成数据。\n");
		}
		sb.Append("【网址】").Append(url).Append("\n\n");
		if (!string.IsNullOrEmpty(note)) sb.Append(note).Append('\n');
		sb.Append("【网页内容（已去掉 script/style，保留了标签结构）】\n");
		sb.Append(excerpt).Append("\n【内容结束】\n\n");
		if (!string.IsNullOrEmpty(previousJson))
		{
			sb.Append("【上一次的输出】\n").Append(Trim(previousJson, 2200)).Append('\n');
			sb.Append("【上一次为什么不行】\n").Append(Trim(failure, 600)).Append('\n');
			sb.Append("请针对这个问题改一版，重新只输出一个 JSON。\n\n");
		}
		sb.Append("【只输出这个 JSON】\n");
		sb.Append("{\"kind\":\"").Append(kind).Append("\",\"listPattern\":\"\",\"itemPattern\":\"\",\"contentPattern\":\"\"}\n\n");
		sb.Append("【字段要求】\n");
		sb.Append("· itemPattern：必填。用 (?<value>…) 把要抓的那段文字括起来（文字/号码/生肖都行）；\n");
		sb.Append("  如果这一行里有期号（像「344期」），就在同一行再加 (?<period>\\d{1,4})。\n");
		sb.Append("· value 只括目标数据本身（短词），不要把后面的「开」「准」「对」和开奖结果一起括进去；\n");
		sb.Append("  也不要用 (?<value>[^<]{1,80}) 这种贪心写法——那会把标题、正文、人名一起抓进来。\n");
		sb.Append("· contentPattern：可选。页面里其他地方也有相似文字时，先用它把正文区切出来；只能有 1 个括号；\n");
		sb.Append("  不确定就写空字符串。\n");
		sb.Append("· listPattern：只有「这个页面本身只是一堆链接，点进去才是内容」时才写，用 (?<url>…) 括住链接；\n");
		sb.Append("  否则写空字符串。\n");
		sb.Append("· 按「一期一条」来抓，不要把标题、导航、日期里的字当成数据；太窄的写法要放宽一点。\n");
		sb.Append("· JSON 里的反斜杠要转义：\\d 写成 \\\\d，\\s 写成 \\\\s。\n");
		return sb.ToString();
	}

	/// <summary>AI 返回的内容 → 一条可用的规则；读不出来/不能用返回 null（error 里是原因，只给内部重试用）。</summary>
	private static ScrapeRule ReadRule(string content, string kind, string url, out string error)
	{
		error = "";
		string json = ExtractJson(content);
		if (json.Length == 0)
		{
			error = "没找到 JSON";
			return null;
		}
		string kindText = kind;
		string list, item, content2;
		try
		{
			using JsonDocument doc = JsonDocument.Parse(json);
			JsonElement root = doc.RootElement;
			JsonElement obj = root;
			// 兼容模型多包一层 {"candidates":[…]} 的写法：取第一条
			JsonElement arr;
			if (root.ValueKind == JsonValueKind.Object
				&& root.TryGetProperty("candidates", out arr)
				&& arr.ValueKind == JsonValueKind.Array
				&& arr.GetArrayLength() > 0)
			{
				obj = arr[0];
			}
			if (obj.ValueKind != JsonValueKind.Object)
			{
				error = "不是 JSON 对象";
				return null;
			}
			list = Field(obj, "listPattern");
			item = Field(obj, "itemPattern");
			content2 = Field(obj, "contentPattern");
			string k = Field(obj, "kind");
			if (!string.IsNullOrWhiteSpace(k)) kindText = k.Trim();
		}
		catch (Exception ex)
		{
			error = "JSON 不合法：" + Trim(ex.Message, 120);
			return null;
		}
		if (string.IsNullOrWhiteSpace(item))
		{
			error = "没有给 itemPattern";
			return null;
		}

		ScrapeRule rule = new ScrapeRule
		{
			Name = "AI 抓数据-" + kindText,
			Kind = kindText,
			Url = (url ?? "").Trim(),
			ListPattern = list ?? "",
			ItemPattern = item ?? "",
			ContentPattern = content2 ?? "",
			Encoding = "自动",
			RetryCount = 1
		};
		// 本机校验：正则能不能编译、有没有取值命名组、网址是否允许……错误文本只用于让 AI 再试一次
		string bad = ScrapeRuleStore.Validate(rule);
		if (!string.IsNullOrEmpty(bad))
		{
			error = bad;
			return null;
		}
		return rule;
	}

	private static string Field(JsonElement obj, string name)
	{
		foreach (JsonProperty p in obj.EnumerateObject())
		{
			if (!string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)) continue;
			if (p.Value.ValueKind == JsonValueKind.String) return p.Value.GetString() ?? "";
			return "";
		}
		return "";
	}

	/// <summary>从回复里抠出 JSON（去掉 ``` 围栏，取第一个 { 到最后一个 }）。</summary>
	private static string ExtractJson(string content)
	{
		if (string.IsNullOrWhiteSpace(content)) return "";
		string s = content.Trim();
		if (s.StartsWith("```", StringComparison.Ordinal))
		{
			int nl = s.IndexOf('\n');
			if (nl >= 0) s = s.Substring(nl + 1);
			int end = s.LastIndexOf("```", StringComparison.Ordinal);
			if (end >= 0) s = s.Substring(0, end);
			s = s.Trim();
		}
		int a = s.IndexOf('{');
		int b = s.LastIndexOf('}');
		if (a < 0 || b <= a) return "";
		return s.Substring(a, b - a + 1);
	}

	// ------------------------------------------------------------------ AI 接口

	private sealed class AiGrabAiException : Exception
	{
		public string Human;
		public AiGrabAiException(string human) : base(human) { Human = human; }
	}

	/// <summary>调用 OpenAI 兼容的 /chat/completions（Key/地址/模型都取 AI 页面存的那一份）。</summary>
	private static async Task<string> ChatAsync(string system, string user, CancellationToken ct)
	{
		string key = ScrapeRuleAi.ApiKey;
		if (key.Length == 0) throw new AiGrabAiException("❌ 还没填 AI 的 Key：到 AI 页面填好，再回来点开始。");

		JsonObject payload = new JsonObject
		{
			["model"] = ScrapeRuleAi.Model,
			["messages"] = new JsonArray
			{
				new JsonObject { ["role"] = "system", ["content"] = system },
				new JsonObject { ["role"] = "user", ["content"] = user }
			},
			["temperature"] = 0.1,
			["max_tokens"] = 900,
			["stream"] = false
		};

		using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
		timeout.CancelAfter(TimeSpan.FromSeconds(35));
		try
		{
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, ScrapeRuleAi.BaseUrl + "/chat/completions");
			req.Headers.TryAddWithoutValidation("Authorization", "Bearer " + key);
			req.Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
			using HttpResponseMessage resp = await Http.SendAsync(req, timeout.Token);
			string body = await resp.Content.ReadAsStringAsync(timeout.Token);
			if (!resp.IsSuccessStatusCode)
			{
				int code = (int)resp.StatusCode;
				if (code == 401 || code == 403)
					throw new AiGrabAiException("❌ AI 的 Key 不对或过期了：到 AI 页面重新填一下。");
				if (code == 402)
					throw new AiGrabAiException("❌ AI 的额度用完了，充值后再试。");
				throw new AiGrabAiException("❌ AI 那边没回应，稍等一下再点一次。");
			}
			using JsonDocument doc = JsonDocument.Parse(body);
			JsonElement choices;
			if (!doc.RootElement.TryGetProperty("choices", out choices) || choices.GetArrayLength() == 0)
				throw new AiGrabAiException("❌ AI 没给出能用的结果，稍等一下再点一次。");
			JsonElement msg = choices[0].GetProperty("message");
			JsonElement contentEl;
			if (!msg.TryGetProperty("content", out contentEl))
				throw new AiGrabAiException("❌ AI 没给出能用的结果，稍等一下再点一次。");
			string content = contentEl.GetString() ?? "";
			if (content.Trim().Length == 0)
				throw new AiGrabAiException("❌ AI 没给出能用的结果，稍等一下再点一次。");
			return content;
		}
		catch (OperationCanceledException) when (!ct.IsCancellationRequested)
		{
			throw new AiGrabAiException("❌ AI 那边有点慢，稍等一下再点一次。");
		}
		catch (HttpRequestException)
		{
			throw new AiGrabAiException("❌ 现在连不上 AI，稍等一下再点一次。");
		}
	}

	// ------------------------------------------------------------------ 小工具

	/// <summary>多行网址 → 干净列表（只认 http/https，去重，最多 <see cref="MaxUrls"/> 个）。</summary>
	private static List<string> ParseUrls(string text)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrWhiteSpace(text)) return list;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = (raw ?? "").Trim().Trim('"', '\'', '<', '>');
			if (line.Length == 0) continue;
			if (!line.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
				&& !line.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
			{
				if (!line.Contains(".")) continue;
				line = "https://" + line;
			}
			if (list.Contains(line, StringComparer.OrdinalIgnoreCase)) continue;
			list.Add(line);
			if (list.Count >= MaxUrls) break;
		}
		return list;
	}

	private static string Trim(string s, int max)
	{
		if (string.IsNullOrEmpty(s)) return "";
		s = Regex.Replace(s, "\\s+", " ").Trim();
		return s.Length <= max ? s : s.Substring(0, max) + "…";
	}
}
