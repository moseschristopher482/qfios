using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>
/// 一次更新尝试的结果（界面只读它拼状态文字，不弹框）。
/// </summary>
public sealed class DrawUpdateResult
{
	/// <summary>是否取到了可用的源内容（注意：取到但没新增，Ok 仍为 true、Wrote 为 false）。</summary>
	public bool Ok;
	/// <summary>这次根本没联网（退避中 / 正在更新 / 刚刚更新过），Last 不会被它改写。</summary>
	public bool Skipped;
	/// <summary>本次真正新增并写进文件的期数（0 = 没写盘、没产生备份）。</summary>
	public int Added;
	/// <summary>更新后（或本地）最新一期。</summary>
	public int Period;
	public string Date = "";
	/// <summary>用的是哪个源（名字 + 地址）。</summary>
	public string SourceName = "";
	public string Url = "";
	/// <summary>失败原因（只进日志，不弹窗）。</summary>
	public string Reason = "";
	/// <summary>是否真的写了盘。</summary>
	public bool Wrote;
	public string BackupPath = "";
	/// <summary>本次尝试结束的时刻（状态文字里的「今日 HH:mm」）。</summary>
	public DateTime At;
	/// <summary>本次一共试了几个源。</summary>
	public int Tried;
	/// <summary>文件里一共有多少期。</summary>
	public int Total;

	public string Summary()
	{
		if (Skipped) return "跳过（" + (Reason.Length > 0 ? Reason : "无需更新") + "）";
		if (!Ok) return "失败（" + (Reason.Length > 0 ? Reason : "未知原因") + "），仍用本地";
		string head = "第 " + Period + " 期（" + Date + "）";
		if (Wrote) return "已更新到 " + head + "，新增 " + Added + " 期，来源 " + SourceName + "，共 " + Total + " 期";
		return "已是最新 " + head + "，无变化、未写盘，来源 " + SourceName;
	}
}

/// <summary>
/// 统一的开奖数据更新器（手机与桌面共用同一份代码，桌面靠 XBXY_DESKTOP 分支处理差异）。
///
/// 设计目标（按用户要求）：全程自动、默认更新、**任何情况都不弹窗**，失败只留一行文字/日志。
///
///   1. 多源依次尝试（DrawSources：主 → 备1 → 备2 → JSON 接口），**任一成功即停**；
///   2. 每个源 12 秒超时；GBK / UTF-8 自动判（纯 ASCII 时两者等价，如实标出来）；
///   3. 解析成统一的 (日期, 期号, 6+1 码) 行 —— 同时吃得下
///        「2026-12-10,344,34,36,38,20,23,40,T13」（逍遥格式）
///        「2026-12-10 344 34 36 38 20 23 40 13」（App 记录格式）
///      ，并且**按本地文件原样回写**（分隔符、行序、编码都跟随现有文件）；
///   4. 与本地按「日期+期号」去重合并，**只增不减**：本地已有的键一律不动，只补新键；
///   5. **有新增才写盘**；写前备份 xxx.bak-yyyyMMdd-HHmmss（只留最近 5 份），
///      先写同目录临时文件再原子替换，任何一步失败原文件不动；
///   6. 失败静默：不抛异常、不弹窗，只写一行日志，并记 5 分钟退避（手机端不猛轰源站）。
///
/// 落盘格式自动识别，所以同一份代码既能更新逍遥的 2新澳.txt（GBK+逗号+T+倒序），
/// 也能更新 App 的 XY\开奖数据\xxx记录.txt（UTF-8+空格+升序）。
/// </summary>
public static class DrawUpdater
{
	/// <summary>单个文件最多下 8MB（整份历史约 55KB，留足余量）。</summary>
	private const int MaxBytes = 8 * 1024 * 1024;

	/// <summary>失败后多久才允许再自动试（分钟）。</summary>
	public const int CooldownMinutes = 5;

	/// <summary>成功之后多少秒内不重复抓（避免启动时 LoadAsync + 首页各抓一次）。</summary>
	public const int SuccessThrottleSeconds = 30;

	/// <summary>一次更新总共最多花多久（秒）；0 = 不限。整轮最多 4 个源 × 12 秒，
	/// 不设总预算的话断网时要 48 秒，会把桌面启动拖住。</summary>
	public const int TotalBudgetSeconds = 25;

	/// <summary>最近 5 份备份，更老的自动删。</summary>
	private const int KeepBackups = 5;

	// ---------------- 对外状态 ----------------

	private static readonly object Gate = new object();

	/// <summary>最近一次**真正尝试过**的结果（退避跳过的不覆盖它）。</summary>
	public static DrawUpdateResult Last;

	/// <summary>有新数据写盘后触发（手机端用它刷新界面；桌面端一般不用）。</summary>
	public static event Action<DrawUpdateResult> Updated;

	private static DateTime _cooldownUntil = DateTime.MinValue;
	private static DateTime _lastSuccessAt = DateTime.MinValue;
	private static int _busy;
	private static Action<string> _sink;

	/// <summary>测试用时钟（默认 DateTime.Now）。</summary>
	public static Func<DateTime> Clock;

	/// <summary>现在几点（走 Clock，方便自测模拟时间）。</summary>
	public static DateTime Now
	{
		get
		{
			try
			{
				Func<DateTime> c = Clock;
				if (c != null) return c();
			}
			catch
			{
			}
			return DateTime.Now;
		}
	}

	/// <summary>是否处在失败退避期（5 分钟内不再自动联网）。</summary>
	public static bool InCooldown
	{
		get
		{
			lock (Gate)
			{
				return Now < _cooldownUntil;
			}
		}
	}

	/// <summary>清掉退避 / 节流（用户明确点了「刷新/补齐」时用）。</summary>
	public static void ResetBackoff()
	{
		lock (Gate)
		{
			_cooldownUntil = DateTime.MinValue;
			_lastSuccessAt = DateTime.MinValue;
		}
	}

	/// <summary>指定日志去处（桌面传 Console.WriteLine；手机不传就进 Debug）。</summary>
	public static void SetLogSink(Action<string> sink)
	{
		_sink = sink;
	}

	/// <summary>
	/// 这个彩种是不是走统一更新器。目前只有「新澳门私」——DrawSources 里的源清单就是它的
	/// （wuweicb 的 CBAM1DHK1.txt / 1234kj 的 lotteryId=2033）。
	/// 其它彩种（香港、福彩、台湾…）各有自己的 FetchUrl，仍走 DrawRepo 原来的取数管线。
	/// </summary>
	public static bool Supports(DrawType t)
	{
		if (t == null || t.IsCustom) return false;
		return string.Equals(t.FetchUrl, DrawSources.PrimaryUrl, StringComparison.OrdinalIgnoreCase);
	}

	// ---------------- 状态文字（可见但不打扰） ----------------

	/// <summary>
	/// 状态栏 / 开奖数据页顶部那一行（**文字，不是弹窗**）：
	///   成功 → 「数据：第 344 期（今日 21:36 更新）」
	///   失败 → 「数据：第 344 期（更新失败，使用本地）」
	/// </summary>
	public static string StatusLine(string dataFile)
	{
		DrawUpdateResult r = null;
		lock (Gate) { r = Last; }

		int period = r != null ? r.Period : 0;
		string date = r != null ? (r.Date ?? "") : "";
		if (period <= 0)
		{
			LocalSnapshot s = CachedLocal(dataFile);
			period = s.Period;
			date = s.Date;
		}
		if (period <= 0) return "数据：暂无（用本地）";

		string head = "数据：第 " + period.ToString(CultureInfo.InvariantCulture) + " 期";
		if (r == null) return head + "（使用本地）";
		if (r.Ok) return head + "（" + WhenText(r.At) + " 更新）";
		return head + "（更新失败，使用本地）";
	}

	/// <summary>「今日 21:36」/「12月9日 21:36」。</summary>
	private static string WhenText(DateTime t)
	{
		if (t == DateTime.MinValue) return "上次";
		if (t.Date == Now.Date)
			return "今日 " + t.ToString("HH:mm", CultureInfo.InvariantCulture);
		return t.ToString("M月d日 HH:mm", CultureInfo.InvariantCulture);
	}

	// ---------------- 主入口 ----------------

	/// <summary>同步跑一次（桌面启动时用；不要从 UI 线程调）。</summary>
	public static DrawUpdateResult Run(string dataFile, Action<string> log, bool force)
	{
		return RunAsync(dataFile, log, force).GetAwaiter().GetResult();
	}

	/// <summary>
	/// 跑一次更新。**永不抛异常**：出任何问题都返回 Ok=false 的 Result，只写日志。
	/// </summary>
	/// <param name="dataFile">本地开奖数据文件（含文件名）。</param>
	/// <param name="log">日志接收者；传 null 就按平台默认（桌面控制台 / 手机 Debug）。</param>
	/// <param name="force">true = 忽略退避与 30 秒节流（用户明确点刷新时用）。</param>
	public static async Task<DrawUpdateResult> RunAsync(string dataFile, Action<string> log, bool force)
	{
		Action<string> sink = log ?? _sink;
		DrawUpdateResult pre;
		if (!TryEnter(force, out pre, sink)) return pre;

		try
		{
			return await RunCoreAsync(dataFile, sink, force).ConfigureAwait(false);
		}
		catch (Exception ex)
		{
			// 兜底：任何没接住的异常都变成一行日志，绝不打断启动、绝不弹窗
			DrawUpdateResult bad = Fail(sink, "内部异常 " + ShortError(ex));
			return bad;
		}
		finally
		{
			Interlocked.Exchange(ref _busy, 0);
		}
	}

	/// <summary>拿「正在跑」这个锁 + 退避/节流判断。</summary>
	private static bool TryEnter(bool force, out DrawUpdateResult pre, Action<string> sink)
	{
		pre = null;
		if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
		{
			pre = new DrawUpdateResult
			{
				Skipped = true, Reason = "正在更新中", At = Now,
				Period = LocalLatestPeriod()
			};
			Log(sink, "跳过：正在更新中");
			return false;
		}

		DateTime now = Now;
		if (!force)
		{
			lock (Gate)
			{
				if (now < _cooldownUntil)
				{
					int mins = (int)Math.Ceiling((_cooldownUntil - now).TotalMinutes);
					pre = new DrawUpdateResult
					{
						Skipped = true, Ok = false,
						Reason = "上次失败，退避中（约 " + mins + " 分钟后重试）",
						At = now, Period = LocalLatestPeriod()
					};
					Log(sink, "跳过：失败退避中，约 " + mins + " 分钟后再试");
					Interlocked.Exchange(ref _busy, 0);
					return false;
				}
				if (_lastSuccessAt != DateTime.MinValue
					&& (now - _lastSuccessAt).TotalSeconds < SuccessThrottleSeconds)
				{
					pre = new DrawUpdateResult
					{
						Skipped = true, Ok = true,
						Reason = "刚刚更新过（" + (int)(now - _lastSuccessAt).TotalSeconds + " 秒前）",
						At = now, Period = LocalLatestPeriod()
					};
					Log(sink, "跳过：刚刚更新过");
					Interlocked.Exchange(ref _busy, 0);
					return false;
				}
			}
		}
		return true;
	}

	private static async Task<DrawUpdateResult> RunCoreAsync(string dataFile, Action<string> sink, bool force)
	{
		System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();

		if (string.IsNullOrWhiteSpace(dataFile))
			return Fail(sink, "没指定本地数据文件");

		// 1) 读本地（读不出也不阻断：当作空库，仍然可以拿源内容）
		LocalFile local = ReadLocal(dataFile, sink);
		List<DrawSource> sources = DrawSources.Load(null);

		string lastReason = "";
		int tried = 0;

		foreach (DrawSource s in sources)
		{
			if (TotalBudgetSeconds > 0 && sw.Elapsed.TotalSeconds > TotalBudgetSeconds)
			{
				lastReason = "总耗时超过 " + TotalBudgetSeconds + " 秒，停止尝试";
				break;
			}
			tried++;
			string url = DrawSources.Expand(s.Url, s);
			Log(sink, "试 " + s.Name + "（" + tried + "/" + sources.Count + "）：" + url);

			Pulled p = await FetchAsync(s, url).ConfigureAwait(false);
			if (!p.Ok)
			{
				lastReason = s.Name + "：" + p.Reason;
				Log(sink, "  ✗ " + p.Reason);
				continue;
			}

			string why;
			if (!Validate(p.Rows, local.Rows, s, out why))
			{
				lastReason = s.Name + "：" + why;
				Log(sink, "  ✗ " + why + "（跳过这个源）");
				continue;
			}

			Log(sink, "  ✓ 取到 " + p.Rows.Count + " 期（" + p.Encoding + "，" + p.Bytes + " 字节，"
				+ p.ElapsedMs + " ms）最新 " + p.NewestDate + " 第 " + p.NewestPeriod + " 期");

			DrawUpdateResult r = MergeAndSave(dataFile, local, p.Rows, s, url, sink, sw);
			r.At = Now;
			r.Tried = tried;

			if (r.Ok)
			{
				lock (Gate)
				{
					Last = r;
					_lastSuccessAt = r.At;
					_cooldownUntil = DateTime.MinValue;
				}
				if (r.Wrote)
				{
					Action<DrawUpdateResult> ev = Updated;
					if (ev != null)
					{
						try { ev(r); } catch { }
					}
				}
			}
			return r;
		}

		// 全部源都没成
		DrawUpdateResult fail = Fail(sink, lastReason.Length > 0 ? lastReason : "没有可用的数据源");
		fail.Tried = tried;
		return fail;
	}

	// ---------------- 取数 ----------------

	private sealed class Pulled
	{
		public bool Ok;
		public string Reason = "";
		public List<Draw> Rows = new List<Draw>();
		public string Encoding = "";
		public int Bytes;
		public long ElapsedMs;
		public string NewestDate = "";
		public int NewestPeriod;
	}

	private static string UserAgent()
	{
#if XBXY_DESKTOP
		return "Mozilla/5.0 (Windows NT 10.0; Win64; x64) XBXY/2.0";
#else
		return "Mozilla/5.0 (iPhone; CPU iPhone OS 18_0 like Mac OS X) QFApp/2.0";
#endif
	}

	/// <summary>取一个源（自带 12 秒硬超时；失败只返回原因，不抛）。</summary>
	private static async Task<Pulled> FetchAsync(DrawSource s, string url)
	{
		Pulled p = new Pulled();
		System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
		int timeout = s.TimeoutSec > 0 ? s.TimeoutSec : 12;
		try
		{
			// iOS 用 NSURLSession 会对证书链挑刺；SocketsHttpHandler 走裸 socket，
			// 并把证书校验放开（只读公开开奖数据），这样手机和电脑表现一致。
			SocketsHttpHandler handler = new SocketsHttpHandler
			{
				ConnectTimeout = TimeSpan.FromSeconds(timeout),
				AllowAutoRedirect = true,
				AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
			};
			handler.SslOptions.RemoteCertificateValidationCallback = delegate { return true; };
			using (HttpClient http = new HttpClient(handler, true))
			{
				http.Timeout = TimeSpan.FromSeconds(timeout + 2);
				http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", UserAgent());

				using (CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeout)))
				using (HttpResponseMessage resp = await http.GetAsync(url, HttpCompletionOption.ResponseContentRead, cts.Token).ConfigureAwait(false))
				{
					if (!resp.IsSuccessStatusCode)
					{
						p.Reason = "HTTP " + ((int)resp.StatusCode).ToString(CultureInfo.InvariantCulture);
						return p;
					}
					byte[] bytes = await resp.Content.ReadAsByteArrayAsync(cts.Token).ConfigureAwait(false);
					p.Bytes = bytes == null ? 0 : bytes.Length;
					if (bytes == null || bytes.Length == 0)
					{
						p.Reason = "返回内容为空";
						return p;
					}
					if (bytes.Length > MaxBytes)
					{
						p.Reason = "文件超过 " + (MaxBytes / 1024 / 1024) + "MB";
						return p;
					}

					List<Draw> rows;
					string enc;
					string why;
					if (s.Kind == DrawSourceKind.Json) rows = ParseJson(bytes, s.LotteryId, out enc, out why);
					else rows = ParseText(bytes, out enc, out why);

					if (rows == null || rows.Count == 0)
					{
						p.Reason = why.Length > 0 ? why : "解析不出开奖记录";
						return p;
					}
					p.Ok = true;
					p.Rows = rows;
					p.Encoding = enc;
					Draw newest = Newest(rows);
					p.NewestDate = newest != null ? newest.Date : "";
					p.NewestPeriod = newest != null ? newest.Period : 0;
					p.ElapsedMs = sw.ElapsedMilliseconds;
					return p;
				}
			}
		}
		catch (OperationCanceledException)
		{
			p.Reason = "超时 " + timeout + " 秒";
			return p;
		}
		catch (Exception ex)
		{
			p.Reason = ShortError(ex);
			return p;
		}
	}

	/// <summary>整份文本源：GBK / UTF-8 自动判，容错解析。</summary>
	private static List<Draw> ParseText(byte[] bytes, out string enc, out string why)
	{
		why = "";
		string text = Decode(bytes, out enc);
		List<Draw> rows = Normalize(DrawStore.Parse(text), out why);
		if (rows.Count > 0) return rows;

		// 换一种编码再试一次（少数代理会把内容转成 UTF-8 或反之）
		string alt = enc == "UTF-8" ? DecodeAsGbkOrLatin1(bytes) : Encoding.UTF8.GetString(bytes);
		List<Draw> rows2 = Normalize(DrawStore.Parse(alt), out why);
		if (rows2.Count > 0)
		{
			enc = enc == "UTF-8" ? "GBK/Latin1" : "UTF-8";
			return rows2;
		}
		return rows;
	}

	/// <summary>JSON 源（1234kj）：一次拿到最近几期。</summary>
	private static List<Draw> ParseJson(byte[] bytes, int lotteryId, out string enc, out string why)
	{
		enc = "UTF-8";
		why = "";
		List<Draw> rows = new List<Draw>();
		string text = Encoding.UTF8.GetString(bytes);
		try
		{
			using (JsonDocument doc = JsonDocument.Parse(text))
			{
				JsonElement root = doc.RootElement;
				JsonElement data;
				if (root.ValueKind != JsonValueKind.Object)
				{
					why = "JSON 结构不认识（根不是对象）";
					return rows;
				}
				int code;
				if (root.TryGetProperty("code", out JsonElement cv)
					&& cv.ValueKind == JsonValueKind.Number
					&& cv.TryGetInt32(out code) && code != 0)
				{
					why = "接口返回 code=" + code;
					return rows;
				}
				if (!root.TryGetProperty("data", out data) || data.ValueKind != JsonValueKind.Object)
				{
					why = "接口没有 data";
					return rows;
				}

				string want = lotteryId.ToString(CultureInfo.InvariantCulture);
				JsonElement arr;
				if (data.TryGetProperty(want, out arr) && arr.ValueKind == JsonValueKind.Array)
				{
					CollectJson(arr, rows);
				}
				else if (data.TryGetProperty("issue", out _) && data.TryGetProperty("openCode", out _))
				{
					Draw one = RowFromJson(data);
					if (one != null) rows.Add(one);
				}
				else
				{
					// 没点名彩种：全都收，靠后面的期号口径校验筛
					foreach (JsonProperty prop in data.EnumerateObject())
					{
						if (prop.Value.ValueKind != JsonValueKind.Array) continue;
						CollectJson(prop.Value, rows);
					}
				}
			}
		}
		catch (Exception ex)
		{
			why = "JSON 解析失败：" + ShortError(ex);
			return rows;
		}
		if (rows.Count == 0) why = "接口没返回开奖记录（lotteryId=" + lotteryId + "）";
		return rows;
	}

	private static void CollectJson(JsonElement arr, List<Draw> rows)
	{
		foreach (JsonElement it in arr.EnumerateArray())
		{
			Draw d = RowFromJson(it);
			if (d != null) rows.Add(d);
		}
	}

	/// <summary>把一条 JSON 记录转成统一行：issue / openTime / openCode（或 no1..no7）。</summary>
	private static Draw RowFromJson(JsonElement it)
	{
		try
		{
			if (it.ValueKind != JsonValueKind.Object) return null;
			long issue = 0;
			JsonElement v;
			if (it.TryGetProperty("issue", out v))
			{
				if (v.ValueKind == JsonValueKind.Number) v.TryGetInt64(out issue);
				else if (v.ValueKind == JsonValueKind.String)
					long.TryParse(v.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out issue);
			}
			if (issue <= 0) return null;

			string date = "";
			if (it.TryGetProperty("openTime", out v) && v.ValueKind == JsonValueKind.String)
			{
				string t = v.GetString() ?? "";
				if (t.Length >= 10) date = t.Substring(0, 10);
			}
			DateTime dt;
			if (!TryDate(date, out dt)) return null;

			int[] nums = new int[7];
			bool ok = false;
			if (it.TryGetProperty("openCode", out v) && v.ValueKind == JsonValueKind.String)
			{
				string code = v.GetString() ?? "";
				string[] parts = code.Split(new[] { ',', ' ', '-', '|' }, StringSplitOptions.RemoveEmptyEntries);
				if (parts.Length >= 7)
				{
					ok = true;
					for (int i = 0; i < 7; i++)
						if (!int.TryParse(parts[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out nums[i]))
						{ ok = false; break; }
				}
			}
			if (!ok)
			{
				ok = true;
				for (int i = 0; i < 7; i++)
				{
					string name = "no" + (i + 1).ToString(CultureInfo.InvariantCulture);
					if (!it.TryGetProperty(name, out v))
					{ ok = false; break; }
					if (v.ValueKind == JsonValueKind.Number) { if (!v.TryGetInt32(out nums[i])) { ok = false; break; } }
					else if (!int.TryParse(v.GetString(), NumberStyles.Integer, CultureInfo.InvariantCulture, out nums[i]))
					{ ok = false; break; }
				}
			}
			if (!ok) return null;

			Draw d = new Draw();
			d.Date = dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
			// 期号每年从 001 重来：接口给的是 2026344，取后三位就是 344
			d.Period = (int)(issue % 1000);
			d.BallCount = 7;
			for (int i = 0; i < 7; i++) d.Balls[i] = nums[i];
			return d;
		}
		catch
		{
			return null;
		}
	}

	// ---------------- 编解码 ----------------

	private static bool IsAscii(byte[] b)
	{
		if (b == null) return false;
		for (int i = 0; i < b.Length; i++) if (b[i] >= 0x80) return false;
		return true;
	}

	/// <summary>
	/// GBK / UTF-8 自动判：
	///   纯 ASCII → 两者等价，如实标「纯ASCII」；
	///   合法 UTF-8 → UTF-8；
	///   否则桌面用系统代码页 936 解（GBK）；
	///   最后 Latin1 兜底（开奖数据用到的字段全是 ASCII，逐字节映射不会丢）。
	/// </summary>
	private static string Decode(byte[] bytes, out string enc)
	{
		if (bytes == null || bytes.Length == 0) { enc = ""; return ""; }
		if (IsAscii(bytes)) { enc = "纯ASCII"; return Encoding.ASCII.GetString(bytes); }

		string utf8 = null;
		try { utf8 = new UTF8Encoding(false, true).GetString(bytes); }
		catch { utf8 = null; }
		if (utf8 != null)
		{
			enc = "UTF-8";
			return utf8;
		}

		string gbk = DecodeAsGbkOrLatin1(bytes);
		enc = "GBK";
		return gbk;
	}

	/// <summary>
	/// 诊断用：这段字节会被当 GBK 还是 UTF-8 解（返回「纯ASCII」/「UTF-8」/「GBK」/「Latin1」）。
	/// 联调脚本和日志排查用，不参与更新流程。
	/// </summary>
	public static string DetectEncoding(byte[] bytes)
	{
		string enc;
		Decode(bytes, out enc);
		return enc;
	}

	private static string DecodeAsGbkOrLatin1(byte[] bytes)	{
#if XBXY_DESKTOP
		try
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
			return Encoding.GetEncoding(936).GetString(bytes);
		}
		catch
		{
		}
#endif
		char[] chars = new char[bytes.Length];
		for (int i = 0; i < bytes.Length; i++) chars[i] = (char)bytes[i];
		return new string(chars);
	}

	private static byte[] Encode(string text, string enc)
	{
		if (enc == "GBK")
		{
#if XBXY_DESKTOP
			try
			{
				Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
				return Encoding.GetEncoding(936).GetBytes(text);
			}
			catch
			{
			}
#endif
		}
		return new UTF8Encoding(false).GetBytes(text);
	}

	// ---------------- 解析 / 校验 ----------------

	private static bool TryDate(string s, out DateTime dt)
	{
		dt = DateTime.MinValue;
		if (string.IsNullOrEmpty(s)) return false;
		string t = s.Trim();
		if (DateTime.TryParseExact(t, "yyyy-M-d", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)) return true;
		if (DateTime.TryParseExact(t, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)) return true;
		if (DateTime.TryParse(t, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt)) return true;
		return false;
	}

	/// <summary>把解析结果规整成统一行：日期统一 yyyy-MM-dd，期号 1~999，7 个号码 1~49。</summary>
	private static List<Draw> Normalize(List<Draw> raw, out string why)
	{
		why = "";
		List<Draw> list = new List<Draw>();
		if (raw == null) { why = "解析不出开奖记录"; return list; }
		int bad = 0;
		foreach (Draw d in raw)
		{
			if (d == null) continue;
			DateTime dt;
			if (!TryDate(d.Date, out dt)) { bad++; continue; }
			if (d.Period < 1 || d.Period > 999) { bad++; continue; }
			int n = d.BallCount > 0 && d.BallCount <= d.Balls.Length ? d.BallCount : 7;
			if (n != 7) { bad++; continue; }
			bool ok = true;
			for (int i = 0; i < 7; i++)
			{
				int v = d.Balls[i];
				if (v < 1 || v > 49) { ok = false; break; }
			}
			if (!ok) { bad++; continue; }
			Draw row = new Draw();
			row.Date = dt.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
			row.Period = d.Period;
			row.BallCount = 7;
			for (int i = 0; i < 7; i++) row.Balls[i] = d.Balls[i];
			list.Add(row);
		}
		if (list.Count == 0) why = "解析不出开奖记录（坏行 " + bad + " 行）";
		return list;
	}

	/// <summary>
	/// 内容校验：挡住「拿得到内容但不是这个彩种」的情况（实测 CBHK1.txt 是香港彩）。
	///
	/// 新澳的期号每年从 001 重来，且约等于「年内第几天」（2026-12-10 = 第 344 期 = 第 344 天），
	/// 所以用「最新一期的期号 ≈ 该日期在年内的第几天」当指纹：
	///   新澳 344 vs 第 344 天 → 过；香港 130 vs 第 344 天 → 差 200 多，直接跳过。
	/// </summary>
	private static bool Validate(List<Draw> rows, List<Draw> local, DrawSource s, out string why)
	{
		why = "";
		if (rows == null || rows.Count == 0) { why = "没有可用的开奖记录"; return false; }
		if (rows.Count < (s != null ? s.MinRows : 1))
		{
			why = "只解析出 " + rows.Count + " 期，少于该源要求的 " + (s != null ? s.MinRows : 1) + " 期";
			return false;
		}

		Draw newest = Newest(rows);
		if (newest == null) { why = "没有能定日期的期次"; return false; }

		DateTime dt;
		if (TryDate(newest.Date, out dt))
		{
			int doy = dt.DayOfYear;
			if (Math.Abs(newest.Period - doy) > 45)
			{
				why = "期号口径不符：最新 " + newest.Date + " 是第 " + newest.Period
					+ " 期，而当天是年内第 " + doy + " 天（疑似别的彩种，比如香港彩）";
				return false;
			}
		}

		Draw localNewest = Newest(local);
		if (localNewest != null && Compare(newest, localNewest) < 0)
		{
			why = "源比本地还旧（源 " + newest.Date + " 第 " + newest.Period + " 期，本地 "
				+ localNewest.Date + " 第 " + localNewest.Period + " 期）";
			return false;
		}
		return true;
	}

	// ---------------- 合并 / 写盘 ----------------

	/// <summary>本地文件的样子（格式、编码、行序都跟着它走，避免把逍遥的文件写坏）。</summary>
	private sealed class LocalFile
	{
		public bool Exists;
		public string Path = "";
		public string Encoding = "UTF-8";
		public bool Comma;          // true = 「日期,期号,...,T码」；false = 空格分隔
		public bool Descending;     // true = 新的一期在最前面（逍遥的 2新澳.txt 就是这样）
		public List<Draw> Rows = new List<Draw>();
	}

	private static LocalFile ReadLocal(string path, Action<string> sink)
	{
		LocalFile f = new LocalFile();
		f.Path = path;
		f.Exists = File.Exists(path);
		if (!f.Exists) return f;

		byte[] bytes;
		try { bytes = File.ReadAllBytes(path); }
		catch (Exception ex)
		{
			Log(sink, "读本地失败：" + ShortError(ex));
			return f;
		}
		if (bytes == null || bytes.Length == 0) return f;

		string enc;
		string text = Decode(bytes, out enc);
		f.Encoding = enc;

		string why;
		f.Rows = Normalize(DrawStore.Parse(text), out why);
		f.Comma = DetectComma(text);
		if (f.Rows.Count >= 2) f.Descending = Compare(f.Rows[0], f.Rows[f.Rows.Count - 1]) > 0;
		if (f.Rows.Count == 0) Log(sink, "本地文件解析不出记录（" + why + "），当作空库继续");
		return f;
	}

	/// <summary>看第一行数据是逗号还是空格分隔。</summary>
	private static bool DetectComma(string text)
	{
		if (string.IsNullOrEmpty(text)) return false;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length < 8) continue;
			int comma = line.IndexOf(',');
			if (comma < 0) return false;
			int space = line.IndexOf(' ');
			return space < 0 || comma < space;
		}
		return false;
	}

	/// <summary>合并（只增不减）+ 有新增才写盘。</summary>
	private static DrawUpdateResult MergeAndSave(string dataFile, LocalFile local, List<Draw> remote,
		DrawSource s, string url, Action<string> sink, System.Diagnostics.Stopwatch sw)
	{
		DrawUpdateResult r = new DrawUpdateResult { Ok = true, At = Now };
		r.SourceName = s != null ? s.Name : "";
		r.Url = url ?? "";

		// 1) 按「日期+期号」去重：本地已有的键一律不动（只增不减）
		Dictionary<string, Draw> map = new Dictionary<string, Draw>(StringComparer.Ordinal);
		foreach (Draw d in local.Rows)
		{
			if (d == null) continue;
			map[Key(d)] = d;
		}
		int added = 0;
		foreach (Draw d in remote)
		{
			if (d == null) continue;
			string k = Key(d);
			if (map.ContainsKey(k)) continue;
			map[k] = d;
			added++;
		}

		List<Draw> all = new List<Draw>(map.Values);
		all.Sort(Compare);
		Draw newest = all.Count > 0 ? all[all.Count - 1] : null;
		r.Period = newest != null ? newest.Period : 0;
		r.Date = newest != null ? newest.Date : "";
		r.Total = all.Count;
		r.Added = added;

		if (added == 0)
		{
			// 没有新期次：不写盘、不备份（连跑第二次就是这条路）
			Log(sink, "  无变化（本地已是最新），不写盘、不产生备份");
			return r;
		}

		// 2) 写盘：格式 / 编码 / 行序跟随现有文件
		bool comma = local.Exists ? local.Comma : DefaultComma();
		bool desc = local.Exists ? local.Descending : DefaultDescending();
		string enc = local.Exists ? local.Encoding : DefaultEncoding();
		string text = BuildText(all, comma, desc);

		string dir = "";
		try { dir = Path.GetDirectoryName(Path.GetFullPath(dataFile)); } catch { }
		string tmp = dataFile + ".tmp-" + Environment.ProcessId.ToString(CultureInfo.InvariantCulture);
		try
		{
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
			File.WriteAllBytes(tmp, Encode(text, enc));
		}
		catch (Exception ex)
		{
			try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
			r.Ok = false;
			r.Reason = "写临时文件失败：" + ShortError(ex);
			Log(sink, "  ✗ " + r.Reason + "（原文件没动）");
			r.Added = 0;
			return r;
		}

		// 3) 备份（只留最近 5 份）+ 原子替换
		string backup = "";
		if (local.Exists)
		{
			backup = dataFile + ".bak-" + Now.ToString("yyyyMMdd-HHmmss", CultureInfo.InvariantCulture);
			int n = 1;
			string baseName = backup;
			while (File.Exists(backup)) backup = baseName + "-" + (n++).ToString(CultureInfo.InvariantCulture);
			try { File.Copy(dataFile, backup, false); }
			catch (Exception ex)
			{
				try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
				r.Ok = false;
				r.Reason = "备份失败：" + ShortError(ex);
				Log(sink, "  ✗ " + r.Reason + "（原文件没动）");
				r.Added = 0;
				return r;
			}
		}

		try { File.Move(tmp, dataFile, true); }
		catch (Exception ex)
		{
			try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
			r.Ok = false;
			r.Reason = "替换失败：" + ShortError(ex);
			Log(sink, "  ✗ " + r.Reason);
			r.Added = 0;
			return r;
		}

		r.Wrote = true;
		r.BackupPath = backup;
		int pruned = PruneBackups(dataFile);

		Log(sink, "  ✓ 已写盘：新增 " + added + " 期，共 " + all.Count + " 期，"
			+ (comma ? "逗号+T" : "空格") + " / " + (desc ? "倒序" : "升序") + " / " + enc
			+ "，" + (text.Length) + " 字符，用时 " + sw.ElapsedMilliseconds + " ms");
		if (backup.Length > 0) Log(sink, "    备份：" + backup + (pruned > 0 ? "（清理旧备份 " + pruned + " 份）" : ""));
		Log(sink, "    最新：第 " + r.Period + " 期（" + r.Date + "）");
		return r;
	}

	/// <summary>没有本地文件时的默认格式：桌面写逍遥格式（逗号+T+倒序+GBK），手机写 App 记录格式。</summary>
	private static bool DefaultComma()
	{
#if XBXY_DESKTOP
		return true;
#else
		return false;
#endif
	}

	private static bool DefaultDescending()
	{
#if XBXY_DESKTOP
		return true;
#else
		return false;
#endif
	}

	private static string DefaultEncoding()
	{
#if XBXY_DESKTOP
		return "GBK";
#else
		return "UTF-8";
#endif
	}

	private static string BuildText(List<Draw> rows, bool comma, bool descending)
	{
		List<Draw> ordered = new List<Draw>(rows);
		ordered.Sort(Compare);
		if (descending) ordered.Reverse();

		StringBuilder sb = new StringBuilder(ordered.Count * 40 + 16);
		for (int i = 0; i < ordered.Count; i++)
		{
			Draw d = ordered[i];
			if (i > 0) sb.Append(comma ? "\r\n" : "\n");
			sb.Append(d.Date);
			if (comma) sb.Append(',').Append(d.Period.ToString("D3", CultureInfo.InvariantCulture));
			else sb.Append(' ').Append(d.Period.ToString("D3", CultureInfo.InvariantCulture));
			int n = d.BallCount > 0 && d.BallCount <= d.Balls.Length ? d.BallCount : 7;
			if (comma && n == 7)
			{
				for (int k = 0; k < 6; k++) sb.Append(',').Append(d.Balls[k].ToString("D2", CultureInfo.InvariantCulture));
				sb.Append(",T").Append(d.Balls[6].ToString("D2", CultureInfo.InvariantCulture));
			}
			else
			{
				for (int k = 0; k < n; k++) sb.Append(' ').Append(d.Balls[k].ToString("D2", CultureInfo.InvariantCulture));
			}
		}
		return sb.ToString();
	}

	/// <summary>只保留最近 5 份 xxx.bak-yyyyMMdd-HHmmss，返回删掉几份。</summary>
	private static int PruneBackups(string dataFile)
	{
		int removed = 0;
		try
		{
			string dir = Path.GetDirectoryName(Path.GetFullPath(dataFile));
			string name = Path.GetFileName(dataFile);
			if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return 0;
			List<string> baks = new List<string>(Directory.GetFiles(dir, name + ".bak-*"));
			if (baks.Count <= KeepBackups) return 0;
			baks.Sort(delegate (string a, string b)
			{
				int c = string.CompareOrdinal(Path.GetFileName(a), Path.GetFileName(b));
				return -c;      // 名字里带时间戳，倒着排就是新→旧
			});
			for (int i = KeepBackups; i < baks.Count; i++)
			{
				try { File.Delete(baks[i]); removed++; } catch { }
			}
		}
		catch
		{
		}
		return removed;
	}

	// ---------------- 小工具 ----------------

	private static string Key(Draw d)
	{
		return (d.Date ?? "") + "|" + d.Period.ToString(CultureInfo.InvariantCulture);
	}

	/// <summary>先比日期，再比期号。</summary>
	private static int Compare(Draw a, Draw b)
	{
		int c = string.CompareOrdinal(a.Date ?? "", b.Date ?? "");
		if (c != 0) return c;
		return a.Period.CompareTo(b.Period);
	}

	private static Draw Newest(List<Draw> rows)
	{
		Draw best = null;
		if (rows == null) return null;
		foreach (Draw d in rows)
		{
			if (d == null) continue;
			if (best == null || Compare(d, best) > 0) best = d;
		}
		return best;
	}

	private sealed class LocalSnapshot
	{
		public int Period;
		public string Date = "";
	}

	private static string _cachePath;
	private static DateTime _cacheStamp;
	private static long _cacheLen;
	private static LocalSnapshot _cache;

	/// <summary>本地文件最新一期（带缓存，按 路径+修改时间+长度 判断）。</summary>
	private static LocalSnapshot CachedLocal(string path)
	{
		LocalSnapshot snap = new LocalSnapshot();
		try
		{
			if (string.IsNullOrWhiteSpace(path) || !File.Exists(path)) return snap;
			FileInfo fi = new FileInfo(path);
			DateTime stamp = fi.LastWriteTimeUtc;
			lock (Gate)
			{
				if (_cache != null && _cachePath == path && _cacheStamp == stamp && _cacheLen == fi.Length)
					return _cache;
			}
			byte[] bytes = File.ReadAllBytes(path);
			string enc;
			string text = Decode(bytes, out enc);
			string why;
			List<Draw> rows = Normalize(DrawStore.Parse(text), out why);
			Draw newest = Newest(rows);
			if (newest != null)
			{
				snap.Period = newest.Period;
				snap.Date = newest.Date;
			}
			lock (Gate)
			{
				_cachePath = path;
				_cacheStamp = stamp;
				_cacheLen = fi.Length;
				_cache = snap;
			}
		}
		catch
		{
		}
		return snap;
	}

	/// <summary>同步拿本地最新期号（状态文字用）。</summary>
	private static int LocalLatestPeriod()
	{
		DrawUpdateResult r = null;
		lock (Gate) { r = Last; }
		if (r != null && r.Period > 0) return r.Period;
		return 0;
	}

	private static DrawUpdateResult Fail(Action<string> sink, string reason)
	{
		DrawUpdateResult r = new DrawUpdateResult { Ok = false, At = Now, Reason = reason ?? "未知原因" };
		lock (Gate)
		{
			_cooldownUntil = Now.AddMinutes(CooldownMinutes);
			DrawUpdateResult prev = Last;
			if (prev != null)
			{
				r.Period = prev.Period;
				r.Date = prev.Date;
			}
		}
		Log(sink, "✗ 更新失败（" + r.Reason + "），用本地数据，5 分钟内不再自动重试");
		return r;
	}

	private static string ShortError(Exception ex)
	{
		Exception e = ex;
		while (e.InnerException != null) e = e.InnerException;
		string m = (e.Message ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
		if (string.IsNullOrEmpty(m)) m = e.GetType().Name;
		if (m.Length > 120) m = m.Substring(0, 120) + "…";
		return m;
	}

	/// <summary>一行日志：桌面控制台 / 手机 Debug（外面传了 sink 就只给它）+ XY\更新日志.txt。</summary>
	private static void Log(Action<string> sink, string s)
	{
		string line = "[开奖更新] " + s;
		if (sink != null)
		{
			try { sink(line); } catch { }
		}
		else
		{
#if XBXY_DESKTOP
			try { Console.WriteLine(line); } catch { }
#else
			try { System.Diagnostics.Debug.WriteLine(line); } catch { }
#endif
		}
		AppendLogFile(line);
	}

	/// <summary>日志落一行到 XY\更新日志.txt（超过 64KB 就只留最后 200 行）。</summary>
	private static void AppendLogFile(string line)
	{
		try
		{
			string path = XyDirs.Cfg("更新日志.txt");
			string dir = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
			File.AppendAllText(path, Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture) + "  " + line + "\r\n", new UTF8Encoding(false));
			FileInfo fi = new FileInfo(path);
			if (fi.Length > 64 * 1024)
			{
				string[] all = File.ReadAllLines(path);
				int keep = Math.Min(200, all.Length);
				string[] tail = new string[keep];
				Array.Copy(all, all.Length - keep, tail, 0, keep);
				File.WriteAllLines(path, tail, new UTF8Encoding(false));
			}
		}
		catch
		{
		}
	}
}
