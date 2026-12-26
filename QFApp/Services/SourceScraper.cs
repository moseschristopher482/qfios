using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>一条统计值：某来源、某期、取值（生肖 / 尾数 / 任意文字，由规则的正则命名组决定）。</summary>
public sealed class StatRow
{
	public string Source { get; set; } = "";
	public int Period { get; set; }
	/// <summary>取值：内置一肖=单个生肖；七尾="0,2,3,5,6,8,9"；自定义=正则 (?&lt;value&gt;) 抓到的文本。</summary>
	public string Value { get; set; } = "";
	/// <summary>页面上这条值的标题/人名（列表源=列表标题，单页=来源名），测试模式显示「标题→值」用。</summary>
	public string Title { get; set; } = "";
}

/// <summary>一条解析失败：来源 / 期号 / 标题 / 地址 / 原因。</summary>
public sealed class StatFail
{
	public string Source { get; set; } = "";
	public int Period { get; set; }
	public string Title { get; set; } = "";
	public string Url { get; set; } = "";
	public string Reason { get; set; } = "";
}

/// <summary>单个来源的抓取结果（含失败清单）。</summary>
public sealed class SourceResult
{
	public string Name { get; set; } = "";
	public string Url { get; set; } = "";
	public string Kind { get; set; } = "";
	/// <summary>true = 列表源（Url 是列表页，详情逐条抓）；false = Url 本身就是内容页。</summary>
	public bool IsListSource { get; set; }
	/// <summary>链式抓取结束说明（例如「（到此结束：六六风起）」）。</summary>
	public string ChainNote { get; set; } = "";
	/// <summary>这个源里出现过的最新期号（用于「框留空=最新」和「这些源里没有 N 期」的说明）。</summary>
	public int LatestPeriod { get; set; }
	/// <summary>抓了几个内容页/条目（列表源 = 详情页数）。</summary>
	public int EntryCount { get; set; }
	/// <summary>页面里是否出现过该类型的标记（七尾/①肖…）；false 表示该源压根不提供这种资料。</summary>
	public bool MarkerSeen { get; set; }
	public List<StatRow> Rows { get; } = new List<StatRow>();
	public List<StatFail> Fails { get; } = new List<StatFail>();
	/// <summary>整个源打不开/规则坏了的致命错误；单条解析失败不算。</summary>
	public string Error { get; set; } = "";
}

/// <summary>多个来源合并后的结果。</summary>
public sealed class MultiStatResult
{
	/// <summary>实际统计的期号（用户填的，或留空时的最新期）。</summary>
	public int Period { get; set; }
	/// <summary>true = 期号框留空，用了各源最新一期。</summary>
	public bool PeriodFromBlank { get; set; }
	/// <summary>期号显示文本，如「343期」「2026年343期」。</summary>
	public string PeriodLabel { get; set; } = "";
	public string Kind { get; set; } = "";
	public List<SourceResult> Sources { get; } = new List<SourceResult>();
	/// <summary>致命错误（全部源都打不开 / 没选来源）。</summary>
	public string Error { get; set; } = "";
	/// <summary>「这些来源里没有第 N 期」的详细说明（不是失败，只是该期还没发布）。</summary>
	public string MissingPeriodNote { get; set; } = "";
	/// <summary>失败来源汇总（「失败 N 个：源（原因）」）。</summary>
	public string FailNote { get; set; } = "";
	/// <summary>用户中断（剩下的来源标记为「未抓」，不算错误）。</summary>
	public bool Interrupted { get; set; }
	/// <summary>非目标期（历史期）被忽略的行数，汇总里显示。</summary>
	public int HistoryIgnored { get; set; }

	public int RowCount(int period)
	{
		int n = 0;
		foreach (SourceResult s in Sources) n += s.Rows.Count(x => x.Period == period);
		return n;
	}

	public int FailCount(int period)
	{
		int n = 0;
		foreach (SourceResult s in Sources) n += s.Fails.Count(x => x.Period == period);
		return n;
	}
}

/// <summary>
/// 多来源统计（一肖 / 七尾 / 任意自定义类型）：按 ScrapeRule 里每条来源规则抓页面，宽进严出地解析，
/// 只保留用户指定期号（留空时用各源最新一期），并把「按源计数 / 失败清单」一起返回。
///
/// 规则怎么驱动：
///   - ListPattern 非空 → 先抓列表页，再逐条抓详情（命名组 url/title/period，兼容老的第 1/2 组写法）；
///   - ListPattern 为空 → Url 本身就是一个内容页（七尾那批 ar_content / 论坛帖）；
///   - ContentPattern 可选，先切出正文；ItemPattern 用命名组 value（任意文本），内置一肖/七尾用 zodiac/tails；
///   - Marker 用来判断「有标记但没解析出合法值」的失败，避免把标题/导航算成失败；
///   - Headers / Cookies / Encoding / UseWebView / RetryCount 控制请求方式。
/// </summary>
public static class SourceScraper
{
	/// <summary>列表源里并发抓详情的上限（用户要求 6~8）。</summary>
	private static readonly ConcurrentDictionary<string, SemaphoreSlim> HostGates = new ConcurrentDictionary<string, SemaphoreSlim>(StringComparer.OrdinalIgnoreCase);
	private static readonly SemaphoreSlim HostGateInit = new SemaphoreSlim(1, 1);

	private const int MaxDetailParallel = 3;   // 列表→详情并发（3~5）
	/// <summary>来源之间的并发数：某个站点被墙/超时不会拖住别的源。</summary>
	private const int MaxSourceParallel = 3;   // 来源间并发（同站点另有 3 并发上限）
	private const string ZodiacChars = "鼠牛虎兔龙蛇马羊猴鸡狗猪";
	private static readonly Regex PeriodRe = new Regex(@"(?<!\d)(\d{1,4})\s*期", RegexOptions.Compiled);

	private static readonly HttpClient Http = CreateClient();

	private static HttpClient CreateClient()
	{
		// 关掉自动跳转：手动跟随并在每一跳校验地址，避免被跳到内网/本机；
		// UA/Accept 每请求单独加（支持规则里的自定义请求头覆盖）。
		HttpClientHandler handler = new HttpClientHandler
		{
			AllowAutoRedirect = false,
			AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
		};
		return new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(25) };
	}

	/// <summary>默认 iPhone Safari UA（规则里写了 User-Agent 就用规则的）。</summary>
	private const string DefaultUserAgent =
		"Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Mobile/15E148 Safari/604.1";

	/// <summary>本地回归测试开关：设 QFAPP_ALLOW_LOCAL_FETCH=1 才允许抓 127.0.0.1 等内网地址。</summary>
	private static bool AllowLocalFetch
	{
		get
		{
			try { return Environment.GetEnvironmentVariable("QFAPP_ALLOW_LOCAL_FETCH") == "1"; }
			catch { return false; }
		}
	}

	/// <summary>
	/// 只允许 http/https，并拒绝本机/内网地址（127.*、10.*、192.168.*、172.16-31.*、169.254.*、::1、fc00::/7 等）。
	/// 域名会做一次 DNS 解析，防止域名指到内网；解析失败就交给 HttpClient 去报错。
	/// </summary>
	public static bool IsAllowedUrl(string url, out string reason)
	{
		reason = "";
		Uri uri;
		if (string.IsNullOrWhiteSpace(url)) { reason = "地址为空"; return false; }
		if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out uri)) { reason = "网址格式不对"; return false; }
		if (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
		{
			reason = "只支持 http/https 网址（不能是 " + uri.Scheme + ":）";
			return false;
		}
		string host = uri.DnsSafeHost;
		if (string.IsNullOrEmpty(host)) { reason = "网址里没有域名"; return false; }
		if (AllowLocalFetch) return true;
		if (host.Equals("localhost", StringComparison.OrdinalIgnoreCase)
			|| host.EndsWith(".localhost", StringComparison.OrdinalIgnoreCase)
			|| host.EndsWith(".local", StringComparison.OrdinalIgnoreCase))
		{
			reason = "不能抓取本机/内网地址（" + host + "）";
			return false;
		}
		IPAddress ip;
		if (IPAddress.TryParse(host, out ip) && IsBlockedAddress(ip))
		{
			reason = "不能抓取本机/内网地址（" + host + "）";
			return false;
		}
		return true;
	}

	private static bool IsBlockedAddress(IPAddress ip)
	{
		if (ip == null || AllowLocalFetch) return false;
		try
		{
			if (IPAddress.IsLoopback(ip)) return true;
			if (ip.AddressFamily == AddressFamily.InterNetworkV6)
			{
				if (ip.IsIPv4MappedToIPv6) return IsBlockedAddress(ip.MapToIPv4());
				byte[] b6 = ip.GetAddressBytes();
				if ((b6[0] & 0xFE) == 0xFC) return true;                 // fc00::/7
				if (b6[0] == 0xFE && (b6[1] & 0xC0) == 0x80) return true; // fe80::/10
				return false;
			}
			if (ip.AddressFamily != AddressFamily.InterNetwork) return false;
			byte[] b = ip.GetAddressBytes();
			if (b[0] == 0 || b[0] == 10 || b[0] == 127) return true;
			if (b[0] == 169 && b[1] == 254) return true;
			if (b[0] == 192 && b[1] == 168) return true;
			if (b[0] == 172 && b[1] >= 16 && b[1] <= 31) return true;
			if (b[0] >= 224) return true;                                // 组播/保留
		}
		catch
		{
		}
		return false;
	}

	private static async Task EnsureAllowedHostAsync(Uri uri, CancellationToken ct)
	{
		if (AllowLocalFetch) return;
		string host = uri.DnsSafeHost;
		IPAddress ip;
		if (IPAddress.TryParse(host, out ip))
		{
			if (IsBlockedAddress(ip)) throw new Exception("不允许抓取本机/内网地址（" + host + "）");
			return;
		}
		IPAddress[] addrs;
		try
		{
			addrs = await Dns.GetHostAddressesAsync(host, ct);
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch
		{
			return;   // DNS 解析不了：让 HttpClient 去报具体错误
		}
		if (addrs == null) return;
		foreach (IPAddress a in addrs)
		{
			if (IsBlockedAddress(a))
				throw new Exception("不允许抓取内网地址（" + host + " → " + a + "）");
		}
	}

	/// <summary>所有可用于多源统计的规则（Kind 非空）。统一从 ScrapeRuleStore.Current 取，保存后立即生效。</summary>
	public static List<ScrapeRule> AllRules()
	{
		try
		{
			return ScrapeRuleStore.Current
				.Where(r => r != null && !string.IsNullOrEmpty(r.Kind))
				.ToList();
		}
		catch
		{
			return ScrapeRule.Builtin().Where(r => r != null && !string.IsNullOrEmpty(r.Kind)).ToList();
		}
	}

	public static List<ScrapeRule> RulesOf(string kind)
	{
		return AllRules().Where(r => r.Kind == kind).ToList();
	}

	/// <summary>当前所有类型（按来源列表出现顺序去重），统计页的类型下拉用。</summary>
	public static List<string> Kinds()
	{
		List<string> list = new List<string>();
		foreach (ScrapeRule r in AllRules())
		{
			if (!string.IsNullOrEmpty(r.Kind) && !list.Contains(r.Kind)) list.Add(r.Kind);
		}
		return list;
	}

	/// <summary>
	/// 测试一条规则（管理页「测试这条规则」）：抓一遍、解析，返回结果但不保存、不过滤期号。
	/// period 只是给调用方提示；调用方自己按 period 过滤显示即可。
	/// </summary>
	/// <summary>一肖类公共收口：每个（来源,期号）只留 1 个生肖（次数最多→最早）。TestAsync/FetchAsync 共用。</summary>
	public static void CollapseZodiacRows(SourceResult sr, string kind)
	{
		try
		{
			string k = kind ?? "";
			bool zodiac = k.Contains("一肖") || k.Contains("平特肖") || k.Contains("肖中特") || k == "杀一尾" || k == "杀半波" || k == "杀二尾";
			if (sr == null || !zodiac) return;
			List<StatRow> one = new List<StatRow>();
			foreach (var g in sr.Rows.GroupBy(x => new { x.Source, x.Period }))
			{
				// 每人每期只留一条：优先取「单/双肖」那行（值里没有数字），再按出现顺序取第一条
				StatRow best = g.FirstOrDefault(x => !string.IsNullOrEmpty(x.Value) && !x.Value.Any(char.IsDigit));
				if (best == null) best = g.FirstOrDefault();
				if (best != null) one.Add(best);
			}
			sr.Rows.Clear();
			sr.Rows.AddRange(one);
		}
		catch { }
	}
	public static async Task<SourceResult> TestAsync(ScrapeRule rule, IProgress<string> progress, CancellationToken ct)
	{
		if (rule == null) return new SourceResult { Error = "规则为空。" };
		SourceResult sr = await ScrapeSourceAsync(rule, progress, ct);
		CollapseZodiacRows(sr, rule.Kind);
		return sr;
	}

	/// <summary>抓取并合并。period &lt;= 0 表示「各源最新一期」。</summary>
	public static async Task<MultiStatResult> FetchAsync(IList<ScrapeRule> rules, int period,
		IProgress<string> progress, CancellationToken ct)
	{
		YuePeriod = period;
		MultiStatResult result = new MultiStatResult { Kind = rules != null && rules.Count > 0 ? rules[0].Kind : "" };
		try { System.IO.File.AppendAllText(XyDirs.Cfg("抓取日志.txt"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  [目标期] " + period + "｜来源 " + (rules == null ? 0 : rules.Count) + "\r\n"); } catch { }
		if (rules == null || rules.Count == 0)
		{
			result.Error = "没有选择任何来源。";
			return result;
		}

		// 来源之间并发 MaxSourceParallel 个：某个站点被墙/超时不会拖住别的源
		SourceResult[] slots = new SourceResult[rules.Count];
		SemaphoreSlim gate = new SemaphoreSlim(MaxSourceParallel);
		System.Collections.Concurrent.ConcurrentDictionary<string, int> failStreak = new System.Collections.Concurrent.ConcurrentDictionary<string, int>();
		int doneCount = 0;
		List<Task> tasks = new List<Task>(rules.Count);
		for (int i = 0; i < rules.Count; i++)
		{
			int idx = i;
			ScrapeRule rule = rules[i];
			tasks.Add(Task.Run(async delegate
			{
					await gate.WaitAsync(ct);
					try
					{
						XyProgress.Checkpoint();
						progress?.Report("来源 " + (idx + 1) + "/" + rules.Count + "：" + rule.Name);
						DateTime t0 = DateTime.Now;
						int timeoutSec = 35;
						try { int v; if (int.TryParse(Environment.GetEnvironmentVariable("QFAPP_SOURCE_TIMEOUT"), out v) && v >= 3) timeoutSec = v; } catch { }
						SourceResult sr = null;
						string why = "";
						bool retried = false;
						for (int attempt = 1; attempt <= 2; attempt++)
						{
							try
							{
								using (CancellationTokenSource per = CancellationTokenSource.CreateLinkedTokenSource(ct))
								{
									per.CancelAfter(TimeSpan.FromSeconds(timeoutSec));
									sr = await ScrapeSourceAsync(rule, progress, per.Token);
								}
								break;
							}
							catch (OperationCanceledException)
							{
								if (ct.IsCancellationRequested) throw;
								why = "超时 " + timeoutSec + "s";
							}
							catch (Exception ex)
							{
								why = ex.GetType().Name + " " + ex.Message;
							}
							if (attempt == 1) { retried = true; progress?.Report("来源 " + (idx + 1) + "/" + rules.Count + "：" + rule.Name + "（重试 1 次）"); }
						}
						// 用户反馈：抓不到时失败清单里没有网址 —— 超时/异常时 sr 是 null，补出来的 SourceResult 要把来源名和网址带上
						if (sr == null) sr = new SourceResult { Name = rule.Name ?? "", Kind = rule.Kind ?? "", Url = rule.Url ?? "", Error = why.Length > 0 ? why : "抓取失败" };
						// 一肖/二肖/平特肖：每人每期只留一条（UI 抓取路径也必须收口）
						CollapseZodiacRows(sr, rule.Kind);
						slots[idx] = sr;
						if (string.IsNullOrEmpty(sr.Error)) failStreak[rule.Name ?? ""] = 0;
						else failStreak.AddOrUpdate(rule.Name ?? "", 1, (k, v) => v + 1);
						progress?.Report("已完成 " + System.Threading.Interlocked.Increment(ref doneCount) + "/" + rules.Count + " 个来源");
						try
						{
							string logDir = null;
							try { logDir = XyDirs.Root; } catch { }
							if (!string.IsNullOrEmpty(logDir))
							{
								string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\t" + rule.Name + "\t"
									+ ((int)(DateTime.Now - t0).TotalMilliseconds) + "ms\t"
									+ (string.IsNullOrEmpty(sr.Error) ? ("成功 " + sr.Rows.Count + " 条") : ("失败：" + sr.Error))
									+ (retried ? "（重试 1 次）" : "") + "\r\n";
								System.IO.File.AppendAllText(XyDirs.Cfg("抓取日志.txt"), line);
							}
						}
						catch { }
					}
					finally
					{
						gate.Release();
					}
			}, ct));
		}
		try
		{
			await Task.WhenAll(tasks);
		}
		catch (OperationCanceledException)
		{
			// 用户中断：剩下的来源标记为「未抓」，不报错
			result.Interrupted = true;
		}
		foreach (SourceResult s in slots)
		{
			if (s != null) result.Sources.Add(s);
			else result.Sources.Add(new SourceResult { Error = result.Interrupted ? "未抓（已中断）" : "未完成" });
		}
		try
		{
			int failN = 0;
			System.Text.StringBuilder fn = new System.Text.StringBuilder();
			foreach (SourceResult s in result.Sources)
			{
				if (string.IsNullOrEmpty(s.Error)) continue;
				failN++;
				if (fn.Length > 0) fn.Append("；");
				fn.Append(s.Name).Append("（").Append(s.Error).Append("）");
			}
			if (failN > 0) result.FailNote = "失败 " + failN + " 个：" + fn.ToString();
		}
		catch { }

		int latest = 0;
		foreach (SourceResult s in result.Sources)
		{
			if (s.LatestPeriod > latest) latest = s.LatestPeriod;
			foreach (StatRow r in s.Rows) if (r.Period > latest) latest = r.Period;
			foreach (StatFail f in s.Fails) if (f.Period > latest) latest = f.Period;
		}

		int chosen = period > 0 ? period : latest;
		result.Period = chosen;
		result.PeriodFromBlank = period <= 0;
		result.PeriodLabel = chosen > 0 ? chosen + "期" : "";
		if (chosen <= 0)
		{
			result.Error = "所有来源都没有解析出期号，没法确定统计哪一期。";
			return result;
		}

		int rows = 0;
		foreach (SourceResult s in result.Sources)
		{
			s.Rows.RemoveAll(x => x.Period != chosen);
			s.Fails.RemoveAll(x => x.Period != chosen);
			rows += s.Rows.Count;
		}

		if (rows == 0)
		{
			int fails = result.FailCount(chosen);
			if (fails > 0) return result;   // 有该期内容但全解析失败 → 页面只报失败条数

			// 所有源都打不开 → 算抓取失败；只是「这一期还没发布」→ 归到「没有第 N 期」，不算失败
			bool allBroken = result.Sources.Count > 0
				&& result.Sources.All(s => !string.IsNullOrEmpty(s.Error));
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			if (allBroken) sb.Append("所有来源都打不开：");
			else sb.Append("这些来源里没有第 ").Append(chosen).Append(" 期。");
			foreach (SourceResult s in result.Sources)
			{
				if (!string.IsNullOrEmpty(s.Error))
				{
					sb.Append("\n· ").Append(s.Name).Append("：").Append(s.Error).Append("（").Append(s.Url).Append("）");
					continue;
				}
				if (s.LatestPeriod > 0)
					sb.Append("\n· ").Append(s.Name).Append("：最新只有第 ").Append(s.LatestPeriod).Append(" 期");
				else
					sb.Append("\n· ").Append(s.Name).Append("：没有解析到期号");
			}
			if (allBroken) result.Error = sb.ToString();
			else result.MissingPeriodNote = sb.ToString();
		}
		return result;
	}

	// ---------------- 单个来源 ----------------

	/// <summary>49论坛类规则要用的目标期（由 FetchAsync / CLI 设置）。</summary>
	public static int YuePeriod;

	private static async Task<SourceResult> ScrapeSourceAsync(ScrapeRule rule, IProgress<string> progress, CancellationToken ct)
	{
		SourceResult sr = new SourceResult
		{
			Name = string.IsNullOrEmpty(rule.SourceName) ? rule.Name : rule.SourceName,
			Url = rule.Url ?? "",
			Kind = rule.Kind ?? "",
			IsListSource = !string.IsNullOrEmpty(rule.ListPattern)
		};
		try
		{
			// 49论坛（JSON 接口）：规则 Id 以 yue- 开头，走 YueForumScraper，不解析 HTML
			if ((rule.Id ?? "").StartsWith("yue-", StringComparison.Ordinal))
			{
				int per = YuePeriod > 0 ? YuePeriod : (DateTime.Now.Year * 1000 + 1);
				string typeName = rule.Kind ?? "";
				SourceResult ys = await QFApp.Services.YueForumScraper.FetchAsync(typeName, per, 2, progress, ct);
				sr.Rows.AddRange(ys.Rows);
				sr.Fails.AddRange(ys.Fails);
				sr.EntryCount = ys.EntryCount;
				sr.MarkerSeen = ys.MarkerSeen;
				return sr;
			}
			if ((rule.Url ?? "").IndexOf("{page}", StringComparison.Ordinal) >= 0)
			{
				await ScrapePagedListAsync(rule, sr, progress, ct);
			}
			else if (!string.IsNullOrEmpty(rule.ListPattern) && rule.ListPattern.IndexOf("?<next>", StringComparison.Ordinal) >= 0)
			{
				await ScrapeChainAsync(rule, sr, progress, ct);
			}
			else if (!string.IsNullOrEmpty(rule.ListPattern))
			{
				await ScrapeListAsync(rule, sr, progress, ct);
			}
			else
			{
				progress?.Report("  " + sr.Name + "：抓内容页…");
				// 浏览器「抓取当前页」/粘贴源码：直接解析当前页 HTML（不重新请求，避免 JS 渲染/反爬/登录导致抓到空页）
				string html = !string.IsNullOrEmpty(rule.PreviewHtml) ? rule.PreviewHtml : await GetAsync(rule.Url, ct, "内容页", rule);
				ParsePage(rule, sr, html, rule.Url, sr.Name, null);
				sr.EntryCount = 1;
			}
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex)
		{
			sr.Error = "打不开/抓取异常：" + Describe(ex);
		}
		// 一肖类收口：每期只保留 1 个生肖（次数最多→最早），避免整页/多来源 12 肖全进统计
		try
		{
			string k0 = rule.Kind ?? "";
			if (k0.Contains("一肖") || k0.Contains("平特肖"))
			{
				List<StatRow> one = new List<StatRow>();
				foreach (var g in sr.Rows.GroupBy(x => new { x.Source, x.Period }))
				{
					StatRow best = g.GroupBy(x => x.Value).OrderByDescending(v => v.Count()).Select(v => v.First()).FirstOrDefault();
					if (best != null) one.Add(best);
				}
				sr.Rows.Clear();
				sr.Rows.AddRange(one);
			}
		}
		catch { }
		// 号码列表类（36码/六码/号码… 含「码」非杀）：同源同期分多行 → 合并成一条号码串，统计/方案里才是一期一个结果
		try { if (IsCodeListKind(rule.Kind)) CollapseCodeListRows(sr); } catch { }
		sr.LatestPeriod = MaxPeriod(sr);
		return sr;
	}

	/// <summary>号码列表类类型（含「码」且不是杀类）：36码 / 六码 / 号码 等。</summary>
	private static bool IsCodeListKind(string kind)
	{
		string k = kind ?? "";
		return k.Contains("码") && !k.Contains("杀") && !k.Contains("特码") && !k.Contains("生肖");
	}

	/// <summary>把同源同期的多行号码合并成一条：Value = "01 02 … 49"（去重、只留 01~49）。
	/// 只在确实是「一串号码」时合并（有行含 ≥2 个号码，或同期多行）；非数字/单值类型保持原样。</summary>
	private static void CollapseCodeListRows(SourceResult sr)
	{
		try
		{
			if (sr == null || sr.Rows == null || sr.Rows.Count == 0) return;
			List<StatRow> merged = new List<StatRow>();
			foreach (var g in sr.Rows.GroupBy(x => new { x.Source, x.Period }))
			{
				List<string> nums = new List<string>();
				StatRow first = null;
				bool allNumeric = true;
				bool multi = false;
				bool periodLike = false;
				foreach (StatRow r in g)
				{
					if (ScrapeRuleAi.IsPeriodLikeValue(r.Value, r.Period)) periodLike = true;
				}
				// 抓到期号的行不要合并（合并会把 336 拆成 33 06，反而绕过“值是期号”检查）→ 原样留给上层判失败
				if (periodLike) continue;
				foreach (StatRow r in g)
				{
					if (first == null) first = r;
					string v = r.Value ?? "";
				foreach (Match m in Regex.Matches(v, @"\d{1,2}"))
					{
						int n; if (int.TryParse(m.Value, out n) && n >= 1 && n <= 49)
						{
							string s2 = n.ToString("00");
							if (!nums.Contains(s2)) nums.Add(s2);
							if (v.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length >= 2) multi = true;
						}
					}
					if (Regex.Matches(v, @"\d+").Count == 0) allNumeric = false;
				}
				if (first == null || nums.Count == 0 || !allNumeric || (!multi && nums.Count <= 1)) continue;
				merged.Add(new StatRow { Source = first.Source, Title = first.Title, Period = first.Period, Value = string.Join(" ", nums.ToArray()) });
			}
			// 没有需要合并的行 → 原样返回（别把别的类型改坏）
			if (merged.Count == 0) return;
			merged.Sort(delegate (StatRow a, StatRow b)
			{
				int c = a.Period.CompareTo(b.Period);
				if (c != 0) return c;
				return string.CompareOrdinal(a.Source ?? "", b.Source ?? "");
			});
			sr.Rows.Clear();
			sr.Rows.AddRange(merged);
		}
		catch { }
	}

	private sealed class ListItem
	{
		public string Url = "";
		public string Title = "";
		public int Period;
	}

	/// <summary>链式「下一篇」抓取：从 rule.Url 起顺着 next 链接走，最多 10 条，每页间隔 300ms。</summary>
	/// <summary>列表分页（p/{page}.html）：逐页抓人名链接 → 并发 4 进详情解析目标期 → 去重 → 六六风起即停。</summary>
	private static async Task ScrapePagedListAsync(ScrapeRule rule, SourceResult sr, IProgress<string> progress, CancellationToken ct)
	{
		Regex listRe = BuildRegex(rule.ListPattern, null);
		if (listRe == null) { sr.Error = "列表正则无效"; return; }
		List<ListItem> items = new List<ListItem>();
		HashSet<string> seenPeople = new HashSet<string>();
		int pagesDone = 0;
		List<string> pageCounts = new List<string>();
		bool stop = false;
		// 一个来源可以合并两个列表（Url + Url2，如 5705755 的高手九肖 id/77 + 独家九肖 id/81）
		List<string> templates = new List<string>();
		foreach (string t0 in (rule.Url ?? "").Split(new[] { '|', '\n', ';' }, StringSplitOptions.RemoveEmptyEntries))
		{
			string tt = t0.Trim();
			if (tt.Length > 0 && !templates.Contains(tt)) templates.Add(tt);
		}
		foreach (string t0 in (rule.Url2 ?? "").Split(new[] { '|', '\n', ';' }, StringSplitOptions.RemoveEmptyEntries))
		{
			string tt = t0.Trim();
			if (tt.Length > 0 && !templates.Contains(tt)) templates.Add(tt);
		}
		for (int ti = 0; ti < templates.Count && !stop; ti++)
		{
			string tpl = templates[ti];
			string listTag = templates.Count > 1 ? (ti == 0 ? "列表1" : "列表2") : "";
			int pageFrom = 1, pageTo = 4;
			var pm = Regex.Match(tpl, @"p/(?<p>\d+)\.html");
			if (pm.Success) int.TryParse(pm.Groups["p"].Value, out pageFrom);
			if (pageFrom < 1) pageFrom = 1;
			pageTo = pageFrom + 3;
			if (tpl.Contains("{page}") && rule.ListMaxPages > 0 && rule.ListMaxPages < 50)
			{
				pageFrom = 1;
				pageTo = Math.Min(rule.ListMaxPages, 20);
			}
			for (int page = pageFrom; page <= pageTo && !stop; page++)
			{
				string listUrl = tpl.Replace("{page}", page.ToString());
				string html = null;
				try
				{
					using (CancellationTokenSource dts = CancellationTokenSource.CreateLinkedTokenSource(ct))
					{
						dts.CancelAfter(TimeSpan.FromSeconds(15));
						html = await GetAsync(listUrl, dts.Token, "列表页", rule);
					}
				}
				catch (Exception ex)
				{
					if (page > pageFrom) break;   // 翻到后面没了就算了，不当失败
					sr.Fails.Add(new StatFail { Source = rule.Name, Period = page, Title = listTag + "第 " + page + " 页", Url = listUrl, Reason = "列表页失败：" + Describe(ex) });
					continue;
				}
				pagesDone++;
				int before = items.Count;
				foreach (Match m in listRe.Matches(html ?? ""))
				{
					string href = m.Groups["url"].Success ? m.Groups["url"].Value : (m.Groups.Count > 1 ? m.Groups[1].Value : "");
					if (string.IsNullOrEmpty(href)) continue;
					string title = m.Groups["title"].Success ? m.Groups["title"].Value : (m.Groups.Count > 2 ? m.Groups[2].Value : "");
					title = CleanText(title);
					string abs;
					try { abs = new Uri(new Uri(listUrl), WebUtility.HtmlDecode(href)).ToString(); } catch { abs = href; }
					if (!seenPeople.Add(title + "|" + abs)) continue;
					bool isLast = title.IndexOf("六六风起", StringComparison.Ordinal) >= 0;
					items.Add(new ListItem { Url = abs, Title = title, Period = page });
					if (isLast) { stop = true; break; }
				}
				int added = items.Count - before;
				pageCounts.Add(listTag + "第" + page + "页 " + added + " 人");
				progress?.Report("  " + rule.Name + "：" + listTag + "第 " + page + " 页 +" + added + " 人");
				try { await Task.Delay(300, ct); } catch (OperationCanceledException) { throw; }
				if (added == 0 && page > pageFrom) break;
			}
		}
		// 详情页：并发 4，15s 超时
		List<StatRow>[] slots = new List<StatRow>[items.Count];
		SemaphoreSlim gate = new SemaphoreSlim(4);
		int done = 0;
		List<Task> tasks = new List<Task>();
		for (int i = 0; i < items.Count; i++)
		{
			int idx = i; ListItem it = items[i];
			tasks.Add(Task.Run(async delegate
			{
				await gate.WaitAsync(ct);
				try
				{
					string html;
					try
					{
						using (CancellationTokenSource dts = CancellationTokenSource.CreateLinkedTokenSource(ct))
						{
							dts.CancelAfter(TimeSpan.FromSeconds(15));
							await Task.Delay(150, ct);
						html = await GetAsync(it.Url, dts.Token, "详情页", rule);
						}
					}
					catch { return; }
					SourceResult one = new SourceResult { Name = it.Title, Kind = rule.Kind, Url = it.Url };
					string nm = it.Title ?? "";
					if (nm.StartsWith("【", StringComparison.Ordinal) && nm.EndsWith("】", StringComparison.Ordinal) && nm.Length > 2)
						nm = nm.Substring(1, nm.Length - 2);
					ParsePage(rule, one, html, it.Url, nm, nm);
					if (one.Rows.Count > 0) slots[idx] = one.Rows;
				}
				finally
				{
					gate.Release();
					Interlocked.Increment(ref done);
					progress?.Report("  详情 " + done + "/" + items.Count);
				}
			}, ct));
		}
		try { await Task.WhenAll(tasks); } catch (OperationCanceledException) { throw; }
		HashSet<string> pairs = new HashSet<string>();
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i] == null) continue;
			foreach (StatRow r in slots[i])
			{
				if (pairs.Add(r.Source + "|" + r.Period + "|" + r.Value)) sr.Rows.Add(r);
			}
		}
		sr.EntryCount = items.Count;
		sr.ChainNote = "共 " + pagesDone + " 页（" + string.Join("、", pageCounts) + "）/ 抓到 " + items.Count + " 人 / 最后一条 " + (items.Count > 0 ? items[items.Count - 1].Title : "无") + " / 目标期命中待统计";
	}
	private static async Task ScrapeChainAsync(ScrapeRule rule, SourceResult sr, IProgress<string> progress, CancellationToken ct, int maxPages = 150)
	{
		string url = rule.Url;
		if (maxPages <= 0) maxPages = 10;
		HashSet<string> visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		HashSet<string> pairs = new HashSet<string>();
		List<string> names = new List<string>();
		string last = "";
		string note = "";
		for (int page = 0; page < maxPages && !string.IsNullOrEmpty(url); page++)
		{
			if (!visited.Add(url)) break;
			string html = null;
			try
			{
				using (CancellationTokenSource dts = CancellationTokenSource.CreateLinkedTokenSource(ct))
				{
					dts.CancelAfter(TimeSpan.FromSeconds(15));
					html = await GetAsync(url, dts.Token, "详情页", rule);
				}
			}
			catch (OperationCanceledException) when (!ct.IsCancellationRequested)
			{
				sr.Fails.Add(new StatFail { Source = rule.SourceName ?? rule.Name, Period = 0, Title = "第 " + (page + 1) + " 页", Url = url, Reason = "超时 15s，已跳过" });
				progress?.Report("  第 " + (page + 1) + " 页超时，已跳过");
			}
			catch (Exception ex)
			{
				sr.Fails.Add(new StatFail { Source = rule.SourceName ?? rule.Name, Period = 0, Title = "第 " + (page + 1) + " 页", Url = url, Reason = Describe(ex) + "，已跳过" });
			}
			if (!string.IsNullOrEmpty(html))
			{
				string name = "";
				Match tm = Regex.Match(html, "【([^】]{2,16})】");
				if (tm.Success) name = CleanText(tm.Groups[1].Value);
				if (string.IsNullOrEmpty(name))
				{
					Match hm = Regex.Match(html, @"期[:：]\s*([^【<>\n]{2,20}?)\s*平特一肖");
					if (hm.Success) name = CleanText(hm.Groups[1].Value);
				}
				if (string.IsNullOrEmpty(name)) name = "第" + (page + 1) + "条";
				SourceResult one = new SourceResult { Name = name, Kind = rule.Kind, Url = url };
				ParsePage(rule, one, html, url, name, name);
				foreach (StatRow row in one.Rows)
				{
					string key = name + "|" + row.Period + "|" + row.Value;
					if (pairs.Add(key)) sr.Rows.Add(row);
				}
				sr.Fails.AddRange(one.Fails);
				if (names.IndexOf(name) < 0) names.Add(name);
				last = name;
				progress?.Report("  " + (rule.SourceName ?? rule.Name) + "：第 " + (page + 1) + " 条【" + name + "】");
				if (name.IndexOf("六六风起", StringComparison.Ordinal) >= 0)
				{
					note = "共 " + names.Count + " 条，最后一条 " + name;
					break;
				}
				string next = ExtractNext(html, url, visited);
				if (string.IsNullOrEmpty(next)) { note = "共 " + names.Count + " 条，到底了（最后 " + last + "）"; break; }
				url = next;
				try { await Task.Delay(300, ct); } catch (OperationCanceledException) { throw; }
			}
		}
		if (string.IsNullOrEmpty(note)) note = "共 " + names.Count + " 条，达到上限 " + maxPages + " 条（最后 " + last + "）";
		sr.ChainNote = note;
		sr.EntryCount = names.Count;
	}

	/// <summary>三级兜底提取「下一篇」链接：href 形式 / markdown 形式 / 全页同目录链接（取比当前 id 小的最大一个）。</summary>
	public static string ExtractNext(string html, string currentUrl, HashSet<string> visited)
	{
		if (string.IsNullOrEmpty(html)) return "";
		visited = visited ?? new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		int curId = 0;
		Match cm = Regex.Match(currentUrl ?? "", @"ar_content/id/(\d+)(?:/|\.html)");
		if (cm.Success) int.TryParse(cm.Groups[1].Value, out curId);
		// 相对链接的基准：截到 .../ar_content/ 为止（这样 ./id/98.html 不会落到 .../tid/id/98.html）
		string relBase = currentUrl ?? "";
		Match bm = Regex.Match(relBase, @"^(?<pre>.*/ar_content/)id/\d+");
		if (bm.Success) relBase = bm.Groups["pre"].Value;
		// 所有形如 .../id/N.html 的链接，全部收集（href="…"、href='…'、markdown ](…) 三种写法都认）
		var cands = new List<KeyValuePair<int, string>>();
		var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (Match m in Regex.Matches(html, @"(?:href\s*=\s*[""'](?<u>[^""']+)[""']|\]\((?<u>[^)\s]+)\)|(?<u>\.{0,2}/?[^\s""'()<>]*?id/\d+\.html))"))
		{
			string href = WebUtility.HtmlDecode(m.Groups["u"].Value ?? "").Trim();
			if (href.Length == 0) continue;
			Match im = Regex.Match(href, @"id/(\d+)\.html");
			if (!im.Success) continue;
			int id;
			if (!int.TryParse(im.Groups[1].Value, out id)) continue;
			string abs;
			try { abs = new Uri(new Uri(relBase.Length > 0 ? relBase : currentUrl), href).ToString(); } catch { abs = href; }
			if (abs.Length == 0 || !seen.Add(abs)) continue;
			if (visited.Contains(abs)) continue;
			cands.Add(new KeyValuePair<int, string>(id, abs));
		}
		if (cands.Count == 0) return "";
		if (Environment.GetEnvironmentVariable("QFAPP_CHAINDBG") == "1")
		{
			try
			{
				Console.Error.WriteLine("[chain] html=" + html.Length + " curId=" + curId + " cands=" + cands.Count +
					" list=" + string.Join(",", cands.ConvertAll(x => x.Key + ":" + x.Value)));
			}
			catch { }
		}
		// 「下一篇」= 比当前页 id 小的里面最大的那个（同一批文章按 id 递减排序）；
		// 当前页没有 id 时，取「下一篇」字样附近的第一条，再退回第一候选。
		if (curId > 0)
		{
			int bestId = int.MinValue; string best = "";
			foreach (var kv in cands)
			{
				if (kv.Key >= curId) continue;
				if (kv.Key > bestId) { bestId = kv.Key; best = kv.Value; }
			}
			if (best.Length > 0) return best;
			return "";
		}
		int nPos = html.IndexOf("下一篇", StringComparison.Ordinal);
		if (nPos >= 0)
		{
			foreach (var kv in cands)
			{
				int p = html.IndexOf(kv.Value, StringComparison.OrdinalIgnoreCase);
				if (p >= nPos) return kv.Value;
			}
		}
		return cands[0].Value;
	}

	/// <summary>离线自检：3 段真实 HTML 的 next 提取（99/99/98）+ 停止词识别。</summary>
	public static List<string> SelfTestChainNext()
	{
		string u0 = "https://aa.5705755.com/Article/ar_content/id/100/tid/10.html";
		string h1 = "<a href=\"/Article/ar_content/id/101.html\">上一篇</a>\n<a href=\"/Article/ar_content/id/99.html\">下一篇</a>";
		string h2 = "下一篇：[347期: 【不识人心】平特一肖](/Article/ar_content/id/99.html)";
		string h3 = "<a class=\"next\" href=\"./id/98.html\">下一篇：六六风起</a>";
		string n1 = ExtractNext(h1, u0, null);
		string n2 = ExtractNext(h2, u0, null);
		string n3 = ExtractNext(h3, u0, null);
		bool stop = h3.IndexOf("六六风起", StringComparison.Ordinal) >= 0;
		return new List<string>
		{
			Regex.Match(n1 ?? "", @"id/(\d+)").Groups.Count > 1 ? Regex.Match(n1, @"id/(\d+)").Groups[1].Value : "",
			Regex.Match(n2 ?? "", @"id/(\d+)").Groups.Count > 1 ? Regex.Match(n2, @"id/(\d+)").Groups[1].Value : "",
			Regex.Match(n3 ?? "", @"id/(\d+)").Groups.Count > 1 ? Regex.Match(n3, @"id/(\d+)").Groups[1].Value : "",
			stop ? "停止词=六六风起" : "无停止词"
		};
	}
	private static async Task ScrapeListAsync(ScrapeRule rule, SourceResult sr, IProgress<string> progress, CancellationToken ct)
	{
		string listHtml = await GetAsync(rule.Url, ct, "列表页", rule);
		Regex listRe = BuildRegex(rule.ListPattern, null);
		if (listRe == null)
		{
			sr.Error = "列表页正则无效（ListPattern）";
			return;
		}
		List<ListItem> items = new List<ListItem>();
		foreach (Match m in listRe.Matches(listHtml ?? ""))
		{
			// 优先命名组 url/title/period（万能规则写法）；兼容老规则「第 1 组链接、第 2 组标题」
			string href = GroupOf(m, "url");
			if (href.Length == 0 && m.Groups.Count > 1) href = m.Groups[1].Value;
			if (string.IsNullOrEmpty(href)) continue;

			string full = href;
			try { full = new Uri(new Uri(rule.Url), WebUtility.HtmlDecode(href)).ToString(); }
			catch { }

			string title = GroupOf(m, "title");
			if (title.Length == 0 && m.Groups.Count > 2) title = m.Groups[2].Value;
			title = CleanText(title);

			int period = 0;
			string periodText = GroupOf(m, "period");
			if (periodText.Length > 0)
			{
				Match ppm = Regex.Match(periodText, @"\d{1,4}");
				if (ppm.Success) int.TryParse(ppm.Value, out period);
			}
			if (period <= 0)
			{
				Match pm = PeriodRe.Match(title);
				if (pm.Success) int.TryParse(pm.Groups[1].Value, out period);
			}
			// 杀料专区：同一列表里既有「杀一尾」也有「杀二尾」，只收当前类型那几篇
			if (rule.Kind == "杀一尾" && title.IndexOf("二尾", StringComparison.Ordinal) >= 0) continue;
			if (rule.Kind == "杀二尾" && title.IndexOf("一尾", StringComparison.Ordinal) >= 0) continue;
			items.Add(new ListItem { Url = full, Title = title, Period = period });
		}
		if (items.Count == 0)
		{
			sr.Error = "列表页里没找到条目（ListPattern 可能过期）";
			return;
		}

		progress?.Report("  " + sr.Name + "：列表 " + items.Count + " 条，开始抓详情…");
		List<StatRow>[] slots = new List<StatRow>[items.Count];
		List<StatFail>[] fails = new List<StatFail>[items.Count];
		int done = 0;
		SemaphoreSlim gate = new SemaphoreSlim(MaxDetailParallel);
		List<Task> tasks = new List<Task>(items.Count);
		for (int i = 0; i < items.Count; i++)
		{
			int idx = i;
			ListItem it = items[i];
			tasks.Add(Task.Run(async delegate
			{
				await gate.WaitAsync(ct);
				try
				{
					string name = NameFromTitle(it.Title, rule);
					SourceResult one = new SourceResult { Name = name, Kind = rule.Kind, Url = it.Url };
					string html;
					try
					{
					using (CancellationTokenSource dts = CancellationTokenSource.CreateLinkedTokenSource(ct))
					{
						dts.CancelAfter(TimeSpan.FromSeconds(15));
						await Task.Delay(150, ct);
						html = await GetAsync(it.Url, dts.Token, "详情页", rule);
					}
					}
					catch (OperationCanceledException)
					{
						throw;
					}
					catch (Exception ex)
					{
						fails[idx] = new List<StatFail>
						{
							new StatFail
							{
								Source = name,
								Period = it.Period,
								Title = it.Title,
								Url = it.Url,
								Reason = "网络失败：" + Describe(ex)
							}
						};
						return;
					}
					// 同一来源多个人的详情：Source 统一用来源名（人名放 Title），后面按期合并
					ParsePage(rule, one, html, it.Url, name, it.Title);   // 每个人名算一个来源
					if (one.Rows.Count > 0) slots[idx] = one.Rows;
					if (one.Fails.Count > 0) fails[idx] = one.Fails;
					if (one.MarkerSeen) sr.MarkerSeen = true;
				}
				finally
				{
					gate.Release();
					int n = Interlocked.Increment(ref done);
					progress?.Report("  " + sr.Name + " 已抓 " + n + "/" + items.Count);
				}
			}, ct));
		}
		try
		{
			await Task.WhenAll(tasks);
		}
		catch (OperationCanceledException)
		{
			throw;
		}

		HashSet<string> seen = new HashSet<string>();
		for (int i = 0; i < slots.Length; i++)
		{
			if (slots[i] != null)
			{
				foreach (StatRow r in slots[i])
				{
					// 自定义 value 源同一期可以有多个值，按 Source|期|值 去重
					string key = r.Source + "|" + r.Period + "|" + r.Value;
					if (seen.Add(key)) sr.Rows.Add(r);
				}
			}
			if (fails[i] != null) sr.Fails.AddRange(fails[i]);
		}
		sr.EntryCount = items.Count;
	}

	/// <summary>
	/// 用一条规则解析「已经抓到的 HTML」（不重新联网）。
	/// AI 抓数据用：页面内容只抓一次，解析直接在这份 HTML 上做。
	/// </summary>
	/// <summary>宽容生肖解析：标记词（平特一肖/①肖/一肖/生肖/肖…）后取连续生肖串，容忍分隔符。</summary>
	private static readonly string[] ZodiacMarkers = { "平特一肖", "平特1肖", "①肖", "一肖", "生肖", "肖" };


	/// <summary>从一行里取「标记后」的生肖串（多个生肖去重后按出现顺序拼接）；没有返回空。</summary>
	public static string LenientZodiacValue(string line)
	{
		if (string.IsNullOrEmpty(line)) return "";
		string s = line.Replace("：", ":").Replace("｜", "|").Replace("，", ",").Replace("、", ",").Replace(" ", "");
		int at = -1;
		string used = "";
		foreach (string mk in ParseHints.Markers)
		{
			int k = s.IndexOf(mk, StringComparison.Ordinal);
			if (k >= 0 && (at < 0 || k < at)) { at = k; used = mk; }
		}
		if (at < 0) return "";
		string rest = s.Substring(at + used.Length);
		// 去掉标记后紧跟的分隔符/说明
		rest = rest.TrimStart(':', '|', ',', '。', '.', '-', '—');
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		foreach (char c in rest)
		{
			if (ParseHints.Zodiac.IndexOf(c) >= 0) { if (sb.ToString().IndexOf(c) < 0) sb.Append(c); }
			else if (c == ':' || c == '|' || c == ',' || c == '。' || c == '.' || c == '\t' || c == '\u3000') continue;
			else break;   // 遇到其它文字：这一行的生肖串到此为止（避免把人名等当值）
		}
		return sb.ToString();
	}

	/// <summary>整页宽容解析：逐行尝试，合并成 StatRow（期号取行内「N期」，没有则沿用上一期）。</summary>
	public static List<StatRow> LenientZodiacRows(string text, string sourceName, string rowTitle)
	{
		List<StatRow> list = new List<StatRow>();
		int last = 0;
		foreach (string raw in (text ?? "").Replace("\r", "").Split('\n'))
		{
			string line = (raw ?? "").Trim();
			if (line.Length == 0) continue;

			Match pm = PeriodRe.Match(line);
			int own = 0;
			if (pm.Success) int.TryParse(pm.Groups[1].Value, out own);
			if (own > 0) last = own;
			string v = LenientZodiacValue(line);
			if (v.Length == 0) continue;
			int period = own > 0 ? own : last;
			if (period <= 0) continue;
			if (list.Any(x => x.Period == period)) continue;
			list.Add(new StatRow { Source = sourceName ?? "", Title = rowTitle ?? "", Period = period, Value = v });
		}
		return list;
	}

	/// <summary>自检：三份真实片段都应解析出 4 个生肖（鼠牛虎兔）。</summary>
	public static List<string> SelfTestZodiac()
	{
		return new List<string>
		{
			LenientZodiacValue("平特一肖：鼠牛虎兔"),
			LenientZodiacValue("平特一肖 鼠 牛 虎 兔"),
			LenientZodiacValue("①肖|一肖 鼠、牛、虎、兔")
		};
	}

	/// <summary>格式无关：按目标期号定位文本块（找不到整页），返回块文本；同时给出页面最近 3 个期号。</summary>
	public static string TargetBlock(string text, int target, out List<int> seen)
	{
		seen = new List<int>();
		string src = (text ?? "").Replace("\r", "");
		string[] lines = src.Split('\n');
		foreach (string raw in lines)
		{
			Match pm = PeriodRe.Match(raw ?? "");
			if (pm.Success)
			{
				int v;
				if (int.TryParse(pm.Groups[1].Value, out v) && v > 0 && !seen.Contains(v)) seen.Add(v);
			}
		}
		if (target <= 0) return src;
		int at = -1;
		for (int i = 0; i < lines.Length; i++)
		{
			string line = lines[i] ?? "";
			if (line.IndexOf(target.ToString(), StringComparison.Ordinal) < 0) continue;
			Match pm = PeriodRe.Match(line);
			if (pm.Success)
			{
				int v;
				if (int.TryParse(pm.Groups[1].Value, out v) && v == target) { at = i; break; }
				continue;
			}
			// 没有「N期」字样但行内含目标号（如 0347/347 紧邻）
			if (line.IndexOf("第" + target, StringComparison.Ordinal) >= 0) { at = i; break; }
		}
		if (at < 0) return "";
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		for (int i = at; i < lines.Length && i < at + 200; i++)
		{
			string line = lines[i] ?? "";
			if (i > at)
			{
				Match pm = PeriodRe.Match(line);
				if (pm.Success)
				{
					int v;
					if (int.TryParse(pm.Groups[1].Value, out v) && v > 0 && v != target) break;
				}
			}
			sb.AppendLine(line);
		}
		return sb.ToString();
	}

	private static bool ZodiacSep(char c) { return c == '、' || c == ',' || c == '，' || c == '/' || c == '|' || c == '｜' || c == ' ' || c == '\t' || c == '\u3000' || c == '+' || c == '【' || c == '】' || c == '[' || c == ']' || c == '(' || c == ')'; }

	/// <summary>格式无关：块内最长生肖串（允许分隔符），并列取靠后的；返回去重后的生肖串。</summary>
	public static string LongestZodiac(string block)
	{
		if (string.IsNullOrEmpty(block)) return "";
		string best = "";
		int bestAt = -1;
		int i = 0;
		while (i < block.Length)
		{
			if (ParseHints.Zodiac.IndexOf(block[i]) < 0) { i++; continue; }
			int j = i; System.Text.StringBuilder sb = new System.Text.StringBuilder();
			int lastZ = -1;
			while (j < block.Length)
			{
				char c = block[j];
				if (ZodiacChars.IndexOf(c) >= 0) { if (sb.ToString().IndexOf(c) < 0) sb.Append(c); lastZ = j; j++; continue; }
				if (ZodiacSep(c)) { j++; continue; }
				break;
			}
			string cand = sb.ToString();
			if (cand.Length >= 2 && (cand.Length > best.Length || (cand.Length == best.Length && lastZ > bestAt)))
			{
				best = cand; bestAt = lastZ;
			}
			i = Math.Max(j, i + 1);
		}
		return best;
	}

	/// <summary>格式无关：块内最长数字串（尾数类），允许 , 、 / 空格 分隔。</summary>
	public static string LongestTails(string block)
	{
		if (string.IsNullOrEmpty(block)) return "";
		string best = "";
		System.Text.RegularExpressions.MatchCollection ms = System.Text.RegularExpressions.Regex.Matches(block, @"\d[\d,，、/\s\|]*");
		foreach (System.Text.RegularExpressions.Match m in ms)
		{
			string digits = new string(m.Value.Where(char.IsDigit).ToArray());
			if (digits.Length >= 1 && digits.Length <= 10 && digits.Length > best.Length) best = digits;
		}
		return best;
	}

	/// <summary>自检：4 种真实写法的解析结果（格式无关，不依赖固定标记词）。</summary>
	public static List<string> SelfTestFormatFree()
	{
		List<string> r = new List<string>();
		string[] samples = { "平特一肖：鼠牛虎兔", "①肖|一肖 鼠、牛、虎、兔", "347期 三肖：蛇鸡猴", "第347期 一肖【猪狗牛羊】" };
		foreach (string s in samples)
		{
			string block = TargetBlock(s, 347, out List<int> seen);
			if (string.IsNullOrEmpty(block)) block = s;
			string v = LongestZodiac(block);
			r.Add(v);
		}
		r.Add(LongestTails("347期 七尾：1,2,3,5,6,8,9"));
		return r;
	}

	public static SourceResult ParseHtml(ScrapeRule rule, string html, string sourceName)
	{
		SourceResult sr = new SourceResult
		{
			Name = sourceName ?? "",
			Url = rule != null ? rule.Url ?? "" : "",
			Kind = rule != null ? rule.Kind ?? "" : ""
		};
		if (rule == null)
		{
			sr.Error = "规则为空。";
			return sr;
		}
		try
		{
			ParsePage(rule, sr, html ?? "", rule.Url ?? "", sr.Name, null);
		}
		catch (Exception ex)
		{
			sr.Error = "解析失败：" + Describe(ex);
		}
		sr.LatestPeriod = MaxPeriod(sr);
		return sr;
	}

	// ---------------- 页面解析 ----------------

	/// <summary>
	/// 解析一页：正文正则按行匹配，取命名组 value（万能）/ zodiac（一肖）/ tails（七尾）。
	/// 同一个源的一肖/七尾每期只留一条；自定义 value 源同一期可以有多个不同值（按值分组计数）。
	/// </summary>
	/// <summary>格式无关解析：按「期号行」切块，每块取最长生肖/尾数串（不依赖固定标记词）。</summary>
	/// <summary>行是否属于当前类型栏目：平特一肖只认「平特一肖/平特肖/平特1肖」，不认平特一尾。</summary>
	/// <summary>诊断用：最近一次解析到的所有生肖候选（期号 + 值 + 所在行）。</summary>
	public static List<string> LastZodiacCandidates = new List<string>();

	public static bool LineMatchesKind(string line, string kind)
	{
		string s = line ?? "";
		string k = kind ?? "";
		if (k.Contains("一肖中特")) return s.Contains("①肖") || s.Contains("①") || s.Contains("实战①肖");
		if (k.Contains("二肖中特")) return s.Contains("②肖") || s.Contains("②") || s.Contains("实战②肖");
		if (k.Contains("平特一肖") || k.Contains("平特肖") || k.Contains("平特1肖"))
			return s.Contains("平特一肖") || s.Contains("平特肖") || s.Contains("平特1肖");
		if (k.Contains("平特一尾")) return s.Contains("平特一尾") || s.Contains("平特尾") || s.Contains("尾");
		// 九肖/8肖等：详情行可能不带「九肖」字样（如「359期 空谷足音 :【龙牛虎马猪猴羊鸡蛇】」），按行里生肖数量认
		if (k.Contains("九肖") || k.Contains("9肖") || k.Contains("八肖") || k.Contains("8肖"))
		{
			int zc = 0;
			foreach (char c in s) if (ZodiacChars.IndexOf(c) >= 0) zc++;
			return zc >= 6;
		}
		bool zodiac = k.Contains("肖");
		bool tail = k.Contains("尾");
		if (zodiac && !tail) return (s.Contains("肖") || s.Contains("生肖")) && !s.Contains("尾");
		if (tail && !zodiac) return s.Contains("尾") && !s.Contains("肖");
		if (zodiac && tail) return s.Contains("尾") || s.Contains("肖");
		return true;
	}

	public static List<StatRow> FormatFreeRows(string text, string sourceName, string title, bool zodiac, string kind = "")
	{
		List<StatRow> rows = new List<StatRow>();
		if (string.IsNullOrEmpty(text)) return rows;
		string[] lines = text.Replace("\r", "").Split('\n');
		int cur = 0;
		System.Text.StringBuilder seg = new System.Text.StringBuilder();
		for (int i = 0; i <= lines.Length; i++)
		{
			string line = i < lines.Length ? (lines[i] ?? "") : "";
			if (line.Length > 0 && !LineMatchesKind(line, kind)) line = "";
			int own = 0;
			Match pm = PeriodRe.Match(line);
			if (pm.Success) int.TryParse(pm.Groups[1].Value, out own);
			bool boundary = i == lines.Length || own > 0;
			if (!boundary)
			{
				seg.AppendLine(line);
				continue;
			}
			if (cur > 0)
			{
				string v = zodiac ? NormalizeZodiac(LongestZodiac(seg.ToString())) : NormalizeTails(LongestTails(seg.ToString()), out _);
				if (v.Length > 0) rows.Add(new StatRow { Source = sourceName ?? "", Title = title ?? "", Period = cur, Value = v });
			}
			cur = own > 0 ? own : 0;
			seg.Clear();
			if (own > 0)
			{
				// 期号行本身也可能带值（「347期 三肖：蛇鸡猴」）
				string v0 = zodiac ? NormalizeZodiac(LongestZodiac(line)) : NormalizeTails(LongestTails(line), out _);
				if (v0.Length > 0) rows.Add(new StatRow { Source = sourceName ?? "", Title = title ?? "", Period = own, Value = v0 });
			}
		}
		return rows;
	}

	private static void ParsePage(ScrapeRule rule, SourceResult sr, string html, string url, string sourceName, string title)
	{
		// 杀料专区同一列表里混着 杀一尾/杀二尾/杀半波/杀一肖：按标题只收当前类型那几篇
		string t2 = title ?? "";
		string k2 = rule.Kind ?? "";
		if (k2 == "杀一尾" && (t2.IndexOf("二尾", StringComparison.Ordinal) >= 0 || t2.IndexOf("一尾", StringComparison.Ordinal) < 0)) return;
		if (k2 == "杀半波" && t2.IndexOf("半波", StringComparison.Ordinal) < 0) return;
		if (k2 == "杀一肖" && (t2.IndexOf("一肖", StringComparison.Ordinal) < 0 || t2.IndexOf("二肖", StringComparison.Ordinal) >= 0)) return;
		// 杀料专区：每个详情页是一个人，来源名必须唯一（否则同名条目会被收口合并）
		if ((k2 ?? "").StartsWith("杀", StringComparison.Ordinal))
		{
			Match idm = Regex.Match(url ?? "", @"id/(\d+)");
			if (idm.Success) sourceName = (t2.Length > 0 ? t2 : "杀料") + "#" + idm.Groups[1].Value;
		}
		string content = html ?? "";
		if (!string.IsNullOrEmpty(rule.ContentPattern))
		{
			Regex cr = BuildRegex(rule.ContentPattern, RegexOptions.Singleline);
			if (cr != null)
			{
				// 有的页面同 class 的 div 出现多次（第一个是页头 logo），取正文最长的那块
				string best = "";
				foreach (Match cm in cr.Matches(content))
				{
					if (cm.Groups.Count > 1 && cm.Groups[1].Value.Length > best.Length) best = cm.Groups[1].Value;
				}
				if (best.Trim().Length > 0) content = best;
			}
		}

		Regex itemRe = BuildRegex(rule.ItemPattern, null);
		if (itemRe == null)
		{
			sr.Error = "正文正则无效（ItemPattern）";
			return;
		}

		string[] groupNames = itemRe.GetGroupNames();
		bool hasValue = groupNames.Contains("value");
		bool hasZodiac = groupNames.Contains("zodiac");
		bool hasTails = groupNames.Contains("tails");
		string valueGroup = hasValue ? "value" : (hasTails ? "tails" : (hasZodiac ? "zodiac" : ""));
		if (valueGroup.Length == 0)
		{
			sr.Error = "正文正则里没有取值命名组（要有 (?<value>...)）";
			return;
		}

		// 内置语义：一肖/七尾按老口径归一化（种类少、能校验），其它类型按抓到的文本原样统计
		bool zodiacMode = valueGroup == "zodiac" || (valueGroup == "value" && (rule.Kind == "一肖" || rule.Kind == "杀一肖"));
		bool tailMode = valueGroup == "tails" || (valueGroup == "value" && (rule.Kind == "七尾" || rule.Kind == "杀尾"));
		bool singlePerPeriod = valueGroup != "value" || zodiacMode || tailMode;

		string marker = rule.Marker;
		if (string.IsNullOrEmpty(marker))
		{
			if (tailMode) marker = "七尾";
			else if (zodiacMode) marker = "①肖";
		}

		string[] markers = (marker ?? "").Split('|');
		string rowTitle = string.IsNullOrEmpty(title) ? sourceName : title;

		string text = ToText(content);
		HashSet<int> markerPeriods = new HashSet<int>();
		HashSet<int> resolvedPeriods = new HashSet<int>();
		HashSet<string> rowKeys = new HashSet<string>();
		HashSet<string> failKeys = new HashSet<string>();
		int lastPeriod = 0;
		// 一肖类：同页可能出现 12 个生肖，先收集候选，最后只取带标记的那个
		Dictionary<int, List<string>> zodCand = new Dictionary<int, List<string>>();
		LastZodiacCandidates = new List<string>();
		Dictionary<int, string> zodMarked = new Dictionary<int, string>();

		foreach (string raw in text.Split('\n'))
		{
			string line = (raw ?? "").Trim();
			if (line.Length == 0) continue;
			if (!LineMatchesKind(line, rule.Kind)) continue;   // 行不含该类型标记词 → 丢弃



			int own = 0;
			Match pm = PeriodRe.Match(line);
			if (pm.Success && int.TryParse(pm.Groups[1].Value, out int pp) && pp > 0) own = pp;
			if (own > 0) lastPeriod = own;
			int eff = own > 0 ? own : lastPeriod;

			bool hasMarker = false;
			foreach (string mk in markers)
			{
				if (mk.Length > 0 && line.Contains(mk)) { hasMarker = true; break; }
			}
			if (hasMarker && eff > 0)
			{
				markerPeriods.Add(eff);
				sr.MarkerSeen = true;
			}

			Match m = itemRe.Match(line);
			if (!m.Success) continue;
			sr.MarkerSeen = true;

			int period = eff;
			Group pg = m.Groups["period"];
			if (pg != null && pg.Success && int.TryParse(pg.Value, out int gp) && gp > 0) period = gp;
			if (period <= 0) continue;

			Group vg = m.Groups[valueGroup];
			string rawValue = vg != null && vg.Success ? vg.Value : "";
			string value = "";
			string reason = "";
			if (tailMode)
			{
				value = NormalizeTails(rawValue, out reason);
				if (value.Length == 0 && reason.Length == 0) continue;   // 不是尾数行（例如标题）
			}
			else if (zodiacMode)
			{
				value = NormalizeZodiac(rawValue);
				if (value.Length > 0)
				{
					if (!zodCand.ContainsKey(period)) zodCand[period] = new List<string>();
					zodCand[period].Add(value);
					LastZodiacCandidates.Add(period + "期 " + value + "｜" + line);
					if (!zodMarked.ContainsKey(period)
						&& (line.Contains("★") || line.Contains("中") || line.Contains("准") || line.Contains("特") || line.Contains("开")))
						zodMarked[period] = value;
				}
				if (System.Text.RegularExpressions.Regex.IsMatch(rawValue ?? "", @"\d"))
				{
					value = "";
					reason = "行内容不符类型（读到：" + Shorten(rawValue) + "）";
				}
				else if (value.Length == 0)
					reason = "「" + marker + "」后面没有合法生肖（读到：" + Shorten(rawValue) + "）";
			}




			else
			{
				value = NormalizeGeneric(rawValue, out reason);
				if (value.Length == 0 && reason.Length == 0) continue;
			}

			// 九肖：取值必须是 9 个不同生肖（页面可能带空格，如「兔猪虎蛇牛鼠马羊 猴」）
			if (value.Length > 0 && ((rule.Kind ?? "").Contains("九肖") || (rule.Kind ?? "").Contains("9肖")))
			{
				string zs = new string((value ?? "").Where(c => ZodiacChars.IndexOf(c) >= 0).Distinct().ToArray());
				if (zs.Length == 9) value = zs;
				else { reason = "九肖需要 9 个不同生肖（读到：" + Shorten(value) + "）"; value = ""; }
			}

			if (value.Length > 0)
			{
				bool exists = singlePerPeriod
					? resolvedPeriods.Contains(period) || sr.Rows.Any(x => x.Source == sourceName && x.Period == period)
					: !rowKeys.Add(sourceName + "|" + period + "|" + value);
				if (!exists)
				{
					sr.Rows.Add(new StatRow { Source = sourceName, Title = rowTitle, Period = period, Value = value });
					resolvedPeriods.Add(period);
				}
			}
			else if (reason.Length > 0)
			{
				string key = sourceName + "|" + period + "|" + reason;
				if (failKeys.Add(key))
				{
					sr.Fails.Add(new StatFail
					{
						Source = sourceName,
						Period = period,
						Title = rowTitle + " 第 " + period + " 期",
						Url = url,
						Reason = reason
					});
				}
			}
		}

		// ContentPattern 常因嵌套 div 截错（只截到标题）→ 一条都没抓到时，退回整页再解析一次
		if (sr.Rows.Count == 0 && !string.IsNullOrEmpty(rule.ContentPattern))
		{
			List<StatFail> oldFails = new List<StatFail>(sr.Fails);
			sr.Fails.Clear();
			try
			{
				ScrapeRule bare = rule.Clone();
				bare.ContentPattern = "";
				ParsePage(bare, sr, html, url, sourceName, title);
				if (sr.Rows.Count > 0) { sr.Error = ""; return; }
			}
			catch { }
			if (sr.Fails.Count == 0) sr.Fails.AddRange(oldFails);
		}

		// 格式无关兜底：正则没抓到（或站点没有固定标记）时，按「期号分块 + 最长生肖/尾数串」再解析一次
		if (sr.Rows.Count == 0 && (zodiacMode || tailMode))
		{
			foreach (StatRow fr in FormatFreeRows(text, sourceName, rowTitle, zodiacMode, rule.Kind))
			{
				if (sr.Rows.Any(x => x.Source == fr.Source && x.Period == fr.Period)) continue;
				sr.Rows.Add(fr);
			}
			if (sr.Rows.Count > 0) sr.MarkerSeen = true;
		}

		// 七尾：就算正则只抓到部分期，也用宽松解析把缺的期补齐（7 个不同尾数、跨 span/空格、连写都认）
		if (tailMode && (rule.Kind ?? "").Contains("七尾") && sr.Rows.Count < 8)
		{
			try
			{
				foreach (StatRow fr in FormatFreeRows(text, sourceName, rowTitle, false, rule.Kind))
				{
					if (sr.Rows.Any(x => x.Source == fr.Source && x.Period == fr.Period)) continue;
					sr.Rows.Add(fr);
				}
				if (sr.Rows.Count > 0) sr.MarkerSeen = true;
				if (sr.Rows.Count > 0) sr.Error = "";
			}
			catch { }
		}

		// 一肖类收口：每期只留 1 个生肖；多候选时取带标记的，否则失败（不把整页 12 肖当结果）
		if (zodiacMode && zodCand.Count > 0)
		{
			foreach (KeyValuePair<int, List<string>> kv in zodCand)
			{
				List<string> distinct = kv.Value.Distinct().ToList();
				if (distinct.Count <= 1) continue;
				string pick = null;
				if (zodMarked.ContainsKey(kv.Key)) pick = zodMarked[kv.Key];
				if (pick == null)
				{
					sr.Rows.RemoveAll(x => x.Period == kv.Key);
					sr.Fails.Add(new StatFail
					{
						Source = sourceName,
						Period = kv.Key,
						Title = rowTitle + " 第 " + kv.Key + " 期",
						Url = url,
						Reason = "页面有多个生肖且无标记，无法确定一肖（读到：" + string.Join("、", distinct.Take(6)) + "）"
					});
				}
				else
				{
					sr.Rows.RemoveAll(x => x.Period == kv.Key);
					sr.Rows.Add(new StatRow { Source = sourceName, Title = rowTitle, Period = kv.Key, Value = NormalizeZodiac(pick) });
				}
			}
		}

		// 有标记、但既没有合法值也没有记失败（例如标记后面没有括号/数字）→ 也算解析失败，不静默
		foreach (int p in markerPeriods)
		{
			if (resolvedPeriods.Contains(p)) continue;
			if (sr.Fails.Any(x => x.Source == sourceName && x.Period == p)) continue;
			string reason;
			if (tailMode) reason = "有「" + marker + "」标记，但没解析出正好 7 个尾数";
			else if (zodiacMode) reason = "有「" + marker + "」标记，但没解析出合法生肖";
			else reason = "有「" + marker + "」标记，但没解析出合法取值";
			sr.Fails.Add(new StatFail
			{
				Source = sourceName,
				Period = p,
				Title = rowTitle + " 第 " + p + " 期",
				Url = url,
				Reason = reason
			});
		}
	}

	/// <summary>万能取值：任意文本，压掉多余空白；过长只截断显示（防止正则失手抓整页）。</summary>
	private static string NormalizeGeneric(string raw, out string reason)
	{
		reason = "";
		if (string.IsNullOrEmpty(raw))
		{
			reason = "正则匹配到了，但 (?<value>) 是空的";
			return "";
		}
		string v = Regex.Replace(raw, @"\s+", " ").Trim();
		if (v.Length == 0)
		{
			reason = "正则匹配到了，但 (?<value>) 是空的";
			return "";
		}
		if (v.Length > 200) v = v.Substring(0, 200);
		return v;
	}

	private static string NormalizeZodiac(string raw)
	{
		if (string.IsNullOrEmpty(raw)) return "";
		string zs = new string(raw.Where(c => ZodiacChars.IndexOf(c) >= 0).Distinct().ToArray());
		return zs.Length == 1 ? zs : "";
	}

	/// <summary>七尾：宽进（0-9 任意分隔、全角数字都认）严出（必须正好 7 个不同尾数）。</summary>
	private static string NormalizeTails(string raw, out string reason)
	{
		reason = "";
		if (string.IsNullOrEmpty(raw)) return "";
		List<int> digits = new List<int>();
		foreach (char c in raw)
		{
			int d = -1;
			if (c >= '0' && c <= '9') d = c - '0';
			else if (c >= '０' && c <= '９') d = c - '０';
			if (d < 0) continue;
			if (!digits.Contains(d)) digits.Add(d);
		}
		if (digits.Count == 0) return "";          // 这行没有尾数（例如标题），不算失败
		if (digits.Count != 7)
		{
			reason = "七尾个数=" + digits.Count + "（要正好 7 个不同尾数）：" + Shorten(raw);
			return "";
		}
		digits.Sort();
		return string.Join(",", digits);
	}

	// ---------------- 工具 ----------------

	private static Regex BuildRegex(string pattern, RegexOptions? extra)
	{
		if (string.IsNullOrEmpty(pattern)) return null;
		try
		{
			return new Regex(pattern, RegexOptions.IgnoreCase | (extra ?? RegexOptions.None));
		}
		catch
		{
			return null;
		}
	}

	private static int MaxPeriod(SourceResult s)
	{
		int max = 0;
		foreach (StatRow r in s.Rows) if (r.Period > max) max = r.Period;
		foreach (StatFail f in s.Fails) if (f.Period > max) max = f.Period;
		return max;
	}

	private static string NameFromTitle(string title, ScrapeRule rule)
	{
		try
		{
			Match m = Regex.Match(title ?? "", @"[【〖\[](?<s>[^】〗\]]{1,16})[】〗\]]");
			if (m.Success) return m.Groups["s"].Value.Trim();
			Match m2 = Regex.Match(title ?? "", @"《(?<s>[^》]{1,16})》");
			if (m2.Success) return m2.Groups["s"].Value.Trim();
		}
		catch
		{
		}
		return string.IsNullOrEmpty(rule.SourceName) ? rule.Name : rule.SourceName;
	}

	/// <summary>取命名组（不存在/没匹配返回空串），兼容老规则的编号分组写法。</summary>
	private static string GroupOf(Match m, string name)
	{
		try
		{
			Group g = m.Groups[name];
			return g != null && g.Success ? g.Value : "";
		}
		catch
		{
			return "";
		}
	}

	/// <summary>抓一页 HTML（GBK/UTF-8 自动判；AI 配规则、测试都用这一条通道）。</summary>
	public static Task<string> FetchPageAsync(string url, CancellationToken ct)
	{
		return GetAsync(url, ct, "页面", null);
	}

	private static async Task<string> GetAsync(string url, CancellationToken ct, string what, ScrapeRule rule)
	{
		// 每次请求前过一个「暂停/中断」检查点（多源抓取的暂停就是停在这里，继续后接着抓）
		XyProgress.Checkpoint();
		if (string.IsNullOrEmpty(url)) throw new Exception("地址为空");
		string reason;
		if (!IsAllowedUrl(url, out reason)) throw new Exception(reason);

		// 可选：先用内置浏览器打开（能拿到 JS 渲染后的 DOM，部分反爬站也只认浏览器）；
		// 失败就自动退回普通网络请求，不把用户卡死。
		if (rule != null && rule.UseWebView)
		{
			string rendered = await ScrapeWebView.FetchHtmlAsync(url, TimeSpan.FromSeconds(30));
			if (!string.IsNullOrEmpty(rendered)) return rendered;
		}

		// 同一站点最多 3 个并发：列表源会同时抓很多详情页，并发太高会被站点直接断连接（网络连接丢失）
		SemaphoreSlim hostGate = null;
		try
		{
			string host = new Uri(url).Host.ToLowerInvariant();
			hostGate = HostGates.GetOrAdd(host, delegate { return new SemaphoreSlim(3, 3); });
		}
		catch { }
		if (hostGate != null) await hostGate.WaitAsync(ct);
		Exception last = null;
		try
		{
			int extra = rule != null ? Math.Max(0, Math.Min(4, rule.RetryCount)) : 1;
			// 用户反馈：原先能抓的 aa5705755 等站点现在常报“网络连接丢失/超时” → 临时性错误至少重试 3 次
			int attempts = Math.Max(1 + extra, 3);
			for (int attempt = 0; attempt < attempts; attempt++)
			{
				if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
				try
				{
					return await GetOnceAsync(url, ct, rule);
				}
				catch (OperationCanceledException oce) when (!ct.IsCancellationRequested)
				{
					// HttpClient 的 25 秒超时也是 OperationCanceledException，这里当成超时重试
					last = new TimeoutException("请求超时（" + Http.Timeout.TotalSeconds.ToString("0") + " 秒）", oce);
				}
				catch (OperationCanceledException)
				{
					throw;
				}
				catch (Exception ex)
				{
					last = ex;
					// HTTP 4xx 不是临时问题，不重试（408 超时 / 429 限流除外）
					string msg = ex.Message ?? "";
					if (msg.StartsWith("HTTP 4", StringComparison.Ordinal) && !msg.StartsWith("HTTP 408", StringComparison.Ordinal) && !msg.StartsWith("HTTP 429", StringComparison.Ordinal)) break;
				}
				if (attempt < attempts - 1) await Task.Delay(500 + attempt * 600, ct);
			}
			// 直连多次失败 → 再用内置 WKWebView（和 Safari/Alook 同引擎）抓一次：有些站只认浏览器/会断直连
			try
			{
				if (rule == null || !rule.UseWebView)
				{
					string rendered2 = await ScrapeWebView.FetchHtmlAsync(url, TimeSpan.FromSeconds(25));
					if (!string.IsNullOrEmpty(rendered2)) return rendered2;
				}
			}
			catch { }
			throw new Exception((what ?? "页面") + " 打不开：" + Describe(last));
		}
		finally
		{
			try { if (hostGate != null) hostGate.Release(); } catch { }
		}
	}

	private static async Task<string> GetOnceAsync(string url, CancellationToken ct, ScrapeRule rule)
	{
		string current = url;
		for (int hop = 0; hop < 6; hop++)
		{
			Uri uri;
			string reason;
			if (!IsAllowedUrl(current, out reason)) throw new Exception(reason);
			if (!Uri.TryCreate(current, UriKind.Absolute, out uri)) throw new Exception("网址格式不对");
			await EnsureAllowedHostAsync(uri, ct);

			using HttpRequestMessage req = BuildRequest(current, rule);
			using HttpResponseMessage resp = await Http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
			int code = (int)resp.StatusCode;
			if (code == 301 || code == 302 || code == 303 || code == 307 || code == 308)
			{
				Uri loc = resp.Headers.Location;
				if (loc == null) throw new Exception("HTTP " + code + " 但没有跳转地址");
				string next = loc.IsAbsoluteUri ? loc.ToString() : new Uri(uri, loc).ToString();
				if (!IsAllowedUrl(next, out reason)) throw new Exception("跳转到了不允许的地址：" + reason);
				current = next;
				continue;
			}
			if (!resp.IsSuccessStatusCode)
				throw new Exception("HTTP " + code + " " + (resp.ReasonPhrase ?? ""));
			byte[] raw = await resp.Content.ReadAsByteArrayAsync(ct);
			return DecodeHtml(raw, rule != null ? rule.Encoding : "");
		}
		throw new Exception("跳转次数过多");
	}

	private static HttpRequestMessage BuildRequest(string url, ScrapeRule rule)
	{
		HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, url);
		req.Headers.TryAddWithoutValidation("Accept-Language", "zh-CN,zh;q=0.9");
		req.Headers.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,*/*;q=0.8");
		string ua = DefaultUserAgent;
		if (rule != null && !string.IsNullOrWhiteSpace(rule.Headers))
		{
			foreach (string raw in rule.Headers.Replace("\r", "").Split('\n'))
			{
				string line = (raw ?? "").Trim();
				if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) continue;
				int i = line.IndexOf(':');
				if (i <= 0) continue;
				string name = line.Substring(0, i).Trim();
				string val = line.Substring(i + 1).Trim();
				if (name.Length == 0) continue;
				if (string.Equals(name, "User-Agent", StringComparison.OrdinalIgnoreCase)) { ua = val; continue; }
				try { req.Headers.TryAddWithoutValidation(name, val); } catch { }
			}
		}
		req.Headers.TryAddWithoutValidation("User-Agent", ua);
		if (rule != null && !string.IsNullOrWhiteSpace(rule.Url))
			req.Headers.TryAddWithoutValidation("Referer", rule.Url);
		if (rule != null && !string.IsNullOrWhiteSpace(rule.Cookies))
		{
			string ck = rule.Cookies.Trim();
			if (ck.StartsWith("Cookie:", StringComparison.OrdinalIgnoreCase)) ck = ck.Substring(7).Trim();
			try { req.Headers.TryAddWithoutValidation("Cookie", ck); } catch { }
		}
		return req;
	}

	private static string DecodeHtml(byte[] raw, string encoding)
	{
		if (raw == null || raw.Length == 0) return "";
		string enc = (encoding ?? "").Trim().ToLowerInvariant();
		if (enc.Length == 0 || enc == "auto" || enc == "自动") return XyFanText.DecodeText(raw);
		try
		{
			if (enc == "utf-8" || enc == "utf8") return Encoding.UTF8.GetString(raw);
			if (enc == "gbk" || enc == "gb2312") return XyFanText.Gbk(raw);
			if (enc == "gb18030")
			{
				EnsureCodePages();
				try { return Encoding.GetEncoding(18030).GetString(raw); }
				catch { return XyFanText.Gbk(raw); }
			}
			EnsureCodePages();
			return Encoding.GetEncoding(enc).GetString(raw);
		}
		catch
		{
			return XyFanText.DecodeText(raw);
		}
	}

	private static bool _codePagesReady;

	private static void EnsureCodePages()
	{
		if (_codePagesReady) return;
		_codePagesReady = true;
		try
		{
			Type t = Type.GetType("System.Text.CodePagesEncodingProvider, System.Text.Encoding.CodePages", false);
			if (t == null) return;
			System.Reflection.PropertyInfo pi = t.GetProperty("Instance",
				System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
			if (pi == null) return;
			object inst = pi.GetValue(null, null);
			System.Reflection.MethodInfo m = typeof(Encoding).GetMethod("RegisterProvider",
				new Type[] { typeof(EncodingProvider) });
			if (m != null && inst != null) m.Invoke(null, new object[] { inst });
		}
		catch
		{
		}
	}

	private static string Describe(Exception ex)
	{
		if (ex == null) return "未知错误";
		string msg = ex.Message ?? "";
		if (msg.Length > 220) msg = msg.Substring(0, 220) + "…";
		return ex.GetType().Name + "：" + msg;
	}

	private static string Shorten(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		s = Regex.Replace(s, @"\s+", " ").Trim();
		return s.Length > 60 ? s.Substring(0, 60) + "…" : s;
	}

	private static string ToText(string html)
	{
		string t = Regex.Replace(html ?? "", "(?is)<(script|style).*?</\\1>", " ");
		t = Regex.Replace(t, "(?i)<br\\s*/?>", "\n");
		t = Regex.Replace(t, "(?i)</p\\s*>", "\n");
		t = Regex.Replace(t, "(?i)</div\\s*>", "\n");
		t = Regex.Replace(t, "(?i)</tr\\s*>", "\n");
		t = Regex.Replace(t, "(?i)</t[dh]\\s*>", " ");
		t = Regex.Replace(t, "<[^>]+>", " ");
		t = WebUtility.HtmlDecode(t);
		t = Regex.Replace(t, "[ \\t\\u3000]+", " ");
		return t;
	}

	private static string CleanText(string html)
	{
		string t = Regex.Replace(html ?? "", "<[^>]+>", " ");
		t = WebUtility.HtmlDecode(t);
		t = Regex.Replace(t, "[\\s\\u3000]+", " ");
		return t.Trim();
	}
}

/// <summary>
/// 多源统计结果的文字排版（结果区只保留：期号/类型/总条数/失败条数 + 统计 + 一行来源汇总），
/// 不逐条列来源明细；没有数据的源只在汇总行里点名，真正的解析失败最多点 3 个名字。
/// </summary>
public static class SourceStatsFormat
{
	private const string Zodiac = "鼠牛虎兔龙蛇马羊猴鸡狗猪";

	public static string Build(MultiStatResult r)
	{
		if (r == null) return "";
		int period = r.Period;
		List<StatRow> rows = new List<StatRow>();
		foreach (SourceResult s in r.Sources) rows.AddRange(s.Rows.Where(x => x.Period == period));
		int total = rows.Count;
		int failCount = r.FailCount(period);

		List<string> lines = new List<string>();
		// 期号/来源可见性（用户要求）：第一行固定写「抓取期号：347（基准 346，已开出）…」
		int baseP = period > 0 ? period - 1 : 0;
		int srcCount = 0;
		try { srcCount = r.Sources.SelectMany(s => s.Rows).Where(x => x.Period == period).Select(x => x.Source).Distinct().Count(); } catch { }
		if (srcCount <= 0) srcCount = r.Sources.Count;
		lines.Add("抓取期号：" + period + "（基准 " + baseP + "）｜来源总数 " + r.Sources.Count + " 个｜时间 " + DateTime.Now.ToString("MM-dd HH:mm"));
		// 不逐源列明细：一行有数据/打不开 + 失败来源名字（最多 3 条）
		int withData = r.Sources.Count(s => s.Rows.Any(x => x.Period == period));
		int failSrc = r.Sources.Count - withData;
		lines.Add("抓到 " + period + " 期 " + withData + " 个来源 / 共 " + r.Sources.Count + " 个（结果 " + total + " 条；另有历史期 " + r.HistoryIgnored + " 条已忽略）");
		lines.Add("📊 " + r.PeriodLabel + " " + r.Kind + "统计｜共 " + total + " 条");
		// 没抓到的来源：明确点名（用户要求「哪个没抓到就显示出来」），最多列 8 个
		List<SourceResult> missing = r.Sources.Where(s => !s.Rows.Any(x => x.Period == period)).ToList();
		if (missing.Count > 0)
		{
			lines.Add("⚠️ 没抓到 " + missing.Count + " 个来源（含网址，方便核对）：");
			foreach (SourceResult s in missing)
			{
				string why = string.IsNullOrEmpty(s.Error) ? "" : s.Error;
				try
				{
					foreach (StatFail f in s.Fails)
					{
						if (f == null || f.Period != period) continue;
						string fr = (f.Reason ?? "").Trim();
						if (fr.Length > 0) { why = (why.Length > 0 ? why + "；" : "") + fr; }
					}
				}
				catch { }
				if (why.Length == 0) why = "没有 " + period + " 期";
				lines.Add("  · " + s.Name + "（" + why + "）");
				if (!string.IsNullOrEmpty(s.Url)) lines.Add("    " + s.Url);
			}
		}
		if (r.PeriodFromBlank) lines.Add("说明：期号留空 → 用了最新 " + period + " 期");

		int check = 0;
		if (r.Kind == "七尾" || r.Kind == "杀尾")
		{
			Dictionary<int, int> tc = new Dictionary<int, int>();
			for (int i = 0; i < 10; i++) tc[i] = 0;
			foreach (StatRow row in rows)
			{
				foreach (string part in (row.Value ?? "").Split(','))
				{
					if (!int.TryParse(part, out int t) || !tc.ContainsKey(t)) continue;
					tc[t]++;
					check++;
				}
			}
			lines.Add("统计：共 " + withData + " 个来源｜" + period + " 期｜不同尾数 " + tc.Count(x => x.Value > 0) + " 个");
			lines.Add("校验 " + total + "×7=" + (total * 7) + " 实际 " + check + " " + (check == total * 7 ? "✅" : "⚠️"));
			foreach (var g in tc.GroupBy(x => x.Value).OrderBy(g2 => g2.Key))
			{
				List<int> ts = g.Select(x => x.Key).OrderBy(x => x).ToList();
				lines.Add("〖" + g.Key + "次〗:" + string.Join(",", ts.Select(t => t + "尾")) + ",(" + ts.Count + "码)");
			}
		}
		// 所有「肖」类（一肖/九肖/八肖/六肖/三肖/四肖/五肖/平特肖/肖中特…）都按 12 生肖逐个计数：
		// 九肖一个人有 9 个生肖，每个生肖 +1（不再把一整组 9 肖当成一种值 → 60 人=60 种没意义）
		else if (r.Kind == "平特一尾" || r.Kind == "平特尾")
		{
			// 平特尾：每人 1~6 个尾；按单个尾数统计（和七尾/尾数一样的口径），0~9 尾没出现的进 0 次
			Dictionary<int, int> pt = new Dictionary<int, int>();
			for (int i = 0; i < 10; i++) pt[i] = 0;
			int ptTails = 0;
			foreach (StatRow row in rows)
			{
				foreach (string part in (row.Value ?? "").Split(new[] { ',', '，', '、', ' ', '\t', '|', '；', ';' }, StringSplitOptions.RemoveEmptyEntries))
				{
					Match m = Regex.Match(part, @"(\d)\s*尾");
					if (!m.Success) m = Regex.Match(part, @"(\d)");
					if (!m.Success) continue;
					int t;
					if (!int.TryParse(m.Groups[1].Value, out t) || t < 0 || t > 9) continue;
					pt[t]++; ptTails++;
				}
			}
			lines.Add("统计：共 " + total + " 人｜" + period + " 期｜不同尾数 " + pt.Count(x => x.Value > 0) + " 个");
			lines.Add("校验 抓到 " + total + " 条，共 " + ptTails + " 个尾");
			foreach (var g in pt.GroupBy(x => x.Value).OrderBy(g2 => g2.Key))
			{
				List<int> ts = g.Select(x => x.Key).OrderBy(x => x).ToList();
				lines.Add("〖" + g.Key + "次〗:" + string.Join(",", ts.Select(t => t + "尾")) + ",(" + ts.Count + "码)");
			}
		}
		else if (!string.IsNullOrEmpty(r.Kind) && r.Kind.Contains("肖"))
		{
			// 生肖出现次数：按字数统计（一个人可能写「鼠狗兔」多肖），次数升序，同次数并列
			Dictionary<string, int> zc = new Dictionary<string, int>();
			foreach (char c in Zodiac) zc[c.ToString()] = 0;
			foreach (StatRow row in rows)
			{
				foreach (char c in (row.Value ?? ""))
				{
					string z = c.ToString();
					if (zc.ContainsKey(z)) { zc[z]++; check++; }
				}
			}
			int kindsCount = zc.Count(x => x.Value > 0);
			lines.Add("统计：共 " + total + " 人｜" + period + " 期命中 " + total + " 条｜不同生肖 " + kindsCount + " 个");
			if ((r.Kind ?? "").Contains("九肖") || (r.Kind ?? "").Contains("9肖"))
			{
				int expect9 = total * 9;
				lines.Add("校验 " + total + "×9=" + expect9 + " 实际 " + check + " " + (check == expect9 ? "✅" : "⚠️"));
			}
			foreach (var g in zc.GroupBy(x => x.Value).OrderBy(g2 => g2.Key))
			{
				List<string> zs = g.Select(x => x.Key).OrderBy(z => Zodiac.IndexOf(z[0])).ToList();
				lines.Add("〖" + g.Key + "次〗:" + string.Join(",", zs) + ",(" + zs.Count + "码)");
			}
		}
		else
		{
			// 万能取值：不假设是生肖/尾数，直接按 (?<value>) 抓到的文本分组计数
			// 「36码 / 号码」这类一行是一串号码的：拆成单个号码再计数（否则 7 个来源只会算成 7 种）
			bool codeList = !string.IsNullOrEmpty(r.Kind) && r.Kind.Contains("码") && !r.Kind.Contains("杀");
			// 合数类（杀一合/合数/杀二合…）：没出现的合数也要列在 〖00次〗 里；值统一成「NN合」（03合/04/08 都按合数算）
			bool heKind = !string.IsNullOrEmpty(r.Kind) && r.Kind.Contains("合") && !r.Kind.Contains("半波") && !r.Kind.Contains("尾") && !r.Kind.Contains("单双");
			List<string> heIgnored = new List<string>();
			Dictionary<string, int> vc = new Dictionary<string, int>(StringComparer.Ordinal);
			int pieceCount = 0;
			foreach (StatRow row in rows)
			{
				string v = row.Value ?? "";
				if (v.Length == 0) continue;
				if (codeList)
				{
					foreach (string raw in v.Split(new[] { ',', '，', '、', ' ', '\t', '|' }, StringSplitOptions.RemoveEmptyEntries))
					{
						string t = raw.Trim();
						if (t.Length == 0) continue;
						int no;
						if (int.TryParse(t, out no) && no >= 1 && no <= 49) t = no.ToString("00");
						if (!vc.ContainsKey(t)) vc[t] = 0;
						vc[t]++; pieceCount++;
					}
				}
				else if (heKind)
				{
					foreach (string raw in v.Split(new[] { ' ', ',', '，', '、', '\t', '|', ';', '；' }, StringSplitOptions.RemoveEmptyEntries))
					{
						string k2 = NormalizeHeVal(raw);
						if (k2.Length == 0) continue;
						if (!Regex.IsMatch(k2, @"^\d{1,2}合$"))
						{
							// 合数统计里混进的非合数（如生肖「羊」）不参与计数，但记下来源方便核对
							string tag = k2 + "（来自：" + (row.Source ?? "").Trim() + "）";
							if (!heIgnored.Contains(tag)) heIgnored.Add(tag);
							continue;
						}
						if (!vc.ContainsKey(k2)) vc[k2] = 0;
						vc[k2]++;
						pieceCount++;
					}
				}
				else
				{
					if (!vc.ContainsKey(v)) vc[v] = 0;
					vc[v]++; pieceCount++;
				}
			}
			if (r.Kind == "杀半波")
			{
				foreach (string bb in new[] { "红单", "红双", "蓝单", "蓝双", "绿单", "绿双" })
					if (!vc.ContainsKey(bb)) vc[bb] = 0;
			}
			if (r.Kind == "杀一尾" || r.Kind == "杀二尾")
			{
				for (int i = 0; i <= 9; i++)
					if (!vc.ContainsKey(i + "尾")) vc[i + "尾"] = 0;
			}
			if (heKind)
			{
				// 特码 01~49 的合数范围是 1~13（如 20→2合、49→13合）；没出现的合数补 0 次
				for (int i = 1; i <= 13; i++)
				{
					string hk = i.ToString("00") + "合";
					if (!vc.ContainsKey(hk)) vc[hk] = 0;
				}
			}
			lines.Add((codeList ? "取值 " + pieceCount + " 码" : "取值 " + (heKind ? pieceCount : total) + " 条") + "，" + vc.Count(x => x.Value > 0) + " 种（0 次 " + vc.Count(x => x.Value == 0) + " 种）");
			foreach (var g in vc.GroupBy(x => x.Value).OrderBy(g2 => g2.Key))
			{
				List<string> vs = SortStatValues(g.Select(x => x.Key).ToList());
				lines.Add("〖" + g.Key.ToString("00") + "次〗 " + string.Join(" ", vs) + (codeList ? " (共" + vs.Count + "码)" : " (共" + vs.Count + "个)"));
			}
		}

		// 一行来源汇总：有数据 / 没有这一期 / 打不开（只在这行点名，不再逐条列明细）
		int ok = r.Sources.Count(s => s.Rows.Any(x => x.Period == period));
		List<SourceResult> noData = r.Sources.Where(s => !s.Rows.Any(x => x.Period == period)
			&& !s.Fails.Any(f => f.Period == period)
			&& string.IsNullOrEmpty(s.Error)).ToList();
		List<SourceResult> broken = r.Sources.Where(s => !string.IsNullOrEmpty(s.Error)).ToList();
		List<string> parts = new List<string> { ok + " 个有数据" };
		if (noData.Count > 0)
			parts.Add(noData.Count + " 个没有第 " + period + " 期（" + JoinNames(noData.Select(x => ShortName(x.Name))) + "）");
		if (broken.Count > 0)
			parts.Add(broken.Count + " 个打不开（" + JoinNames(broken.Select(x => ShortName(x.Name))) + "）");
		string sourceLabel;
		if (r.Kind == "七尾" || r.Kind == "杀尾" || r.Kind == "平特一尾" || r.Kind == "平特尾") sourceLabel = "尾数源";
		else if (r.Kind == "一肖") sourceLabel = "生肖源";
		else if (string.IsNullOrEmpty(r.Kind)) sourceLabel = "来源";
		else sourceLabel = r.Kind + "源";
		lines.Add(sourceLabel + " " + r.Sources.Count + " 个：" + string.Join("，", parts));

		// 真正解析失败（页面有内容但认不出）才点名字，最多 3 个
		List<StatFail> fails = new List<StatFail>();
		foreach (SourceResult s in r.Sources) fails.AddRange(s.Fails.Where(f => f.Period == period));
		if (fails.Count > 0)
		{
			List<string> names = fails.Select(f => ShortName(f.Source)).Distinct().Take(3).ToList();
			string more = fails.Select(f => f.Source).Distinct().Count() > names.Count ? " 等" : "";
			lines.Add("解析失败 " + fails.Count + " 个：" + string.Join("、", names) + more);
		}
		return string.Join("\n", lines);
	}

	private static string ShortName(string name)
	{
		string n = name ?? "";
		foreach (string p in new[] { "七尾（", "一肖（" })
		{
			if (n.StartsWith(p, StringComparison.Ordinal)) n = n.Substring(p.Length);
		}
		if (n.EndsWith("）", StringComparison.Ordinal)) n = n.Substring(0, n.Length - 1);
		else if (n.EndsWith(")", StringComparison.Ordinal)) n = n.Substring(0, n.Length - 1);
		return n.Trim();
	}

	private static string JoinNames(IEnumerable<string> names)
	{
		List<string> list = names.Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
		if (list.Count == 0) return "";
		if (list.Count <= 5) return string.Join("、", list);
		return string.Join("、", list.Take(5)) + " 等 " + list.Count + " 个";
	}

	/// <summary>统计值排序：纯数字按数值大小（01,02,03…），其它按字符串。</summary>
	/// <summary>合数取值归一：03合/03/3合 → 03合；非合数（如 羊）原样保留。</summary>
	private static string NormalizeHeVal(string raw)
	{
		try
		{
			string t = (raw ?? "").Trim().Trim('【', '】', '(', ')', '（', '）', '[', ']');
			if (t.Length == 0) return "";
			Match m = Regex.Match(t, @"\d{1,2}");
			if (m.Success)
			{
				int n;
				if (int.TryParse(m.Value, out n) && n >= 0 && n <= 18) return (n < 10 ? "0" + n : n.ToString()) + "合";
			}
			return t;
		}
		catch { return (raw ?? "").Trim(); }
	}

	private static List<string> SortStatValues(List<string> vs)
	{
		int n;
		if (vs.Count > 0 && vs.All(x => int.TryParse(x, out n)))
			return vs.OrderBy(x => int.Parse(x)).ToList();
		return vs.OrderBy(x => x, StringComparer.Ordinal).ToList();
	}
}
