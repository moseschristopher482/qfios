using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

/// <summary>
/// 「🤖 让 AI 帮我配规则」：抓一页 HTML → 截出正文片段 → 请求 DeepSeek（OpenAI 兼容接口）
/// → 让它一次给 3 条候选规则 → 调用方逐条自动测试，取第一条能抓到值的。
///
/// Key / 服务地址 / 模型复用 AI 页面保存的 Preferences（ai_key / ai_base / ai_model），
/// 不改 AI 页面本身的逻辑。本地回归测试可用环境变量临时覆盖：
/// QFAPP_AI_KEY / QFAPP_AI_BASE / QFAPP_AI_MODEL。
///
/// 成本控制：HTML 片段 ≤ 15KB、去掉 script/style/noscript；同一会话同一 URL 只抓一次；
/// 单次请求 30 秒超时；网络/格式失败自动重试 1 次（第二次把失败原因带回去）。
/// </summary>
public static class ScrapeRuleAi
{
	/// <summary>发给 AI 的正文片段上限（字符）。</summary>
	public const int MaxExcerpt = 15000;
	/// <summary>单次 AI 请求超时。</summary>
	public static readonly TimeSpan RequestTimeout = TimeSpan.FromSeconds(30);

	private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(35) };
	private static readonly object Gate = new object();
	private static readonly Dictionary<string, string> HtmlCache = new Dictionary<string, string>(StringComparer.Ordinal);

	/// <summary>AI 给出的单条候选规则。</summary>
	public sealed class Candidate
	{
		public string Kind = "";
		public string Name = "";
		public string ListPattern = "";
		public string ItemPattern = "";
		public string ContentPattern = "";
		public string Notes = "";
	}

	/// <summary>生成结果：Ok=false 时 ErrorKind 说明是哪一类失败（nokey/fetch/http/format/network/cancelled）。</summary>
	public sealed class AiResult
	{
		public bool Ok;
		public string ErrorKind = "";
		public string Error = "";
		public string Raw = "";
		public int HtmlLength;
		public List<Candidate> Candidates = new List<Candidate>();
	}

	// ---------------- Key / 接口地址（只读 AI 页面存的 Preferences） ----------------

	public static string ApiKey
	{
		get
		{
			string env = Env("QFAPP_AI_KEY");
			if (env.Length > 0) return env;
			return Pref("ai_key", "").Trim();
		}
	}

	public static string BaseUrl
	{
		get
		{
			string b = Env("QFAPP_AI_BASE");
			if (b.Length == 0) b = Pref("ai_base", "https://api.deepseek.com");
			b = (b ?? "").Trim();
			if (b.Length == 0) b = "https://api.deepseek.com";
			return b.TrimEnd('/');
		}
	}

	public static string Model
	{
		get
		{
			string m = Env("QFAPP_AI_MODEL");
			if (m.Length == 0) m = Pref("ai_model", "deepseek-chat");
			m = (m ?? "").Trim();
			return m.Length == 0 ? "deepseek-chat" : m;
		}
	}

	private static string Pref(string key, string def)
	{
		try { return Preferences.Get(key, def) ?? def; }
		catch { return def; }
	}

	private static string Env(string name)
	{
		try { return (Environment.GetEnvironmentVariable(name) ?? "").Trim(); }
		catch { return ""; }
	}

	// ---------------- HTML 缓存 ----------------

	public static bool TryGetCachedHtml(string url, out string html)
	{
		html = "";
		if (string.IsNullOrEmpty(url)) return false;
		lock (Gate)
		{
			return HtmlCache.TryGetValue(url, out html) && !string.IsNullOrEmpty(html);
		}
	}

	public static void PutCachedHtml(string url, string html)
	{
		if (string.IsNullOrEmpty(url) || string.IsNullOrEmpty(html)) return;
		lock (Gate)
		{
			HtmlCache[url] = html;
		}
	}

	public static void ClearHtmlCache(string url = null)
	{
		lock (Gate)
		{
			if (string.IsNullOrEmpty(url)) HtmlCache.Clear();
			else HtmlCache.Remove(url);
		}
	}

	/// <summary>取网页 HTML：命中缓存就直接用；refresh=true 强制重新抓（点「重新抓取」）。</summary>
	public static async Task<string> GetHtmlAsync(string url, bool refresh, CancellationToken ct)
	{
		if (!refresh && TryGetCachedHtml(url, out string cached)) return cached;
		string html = await SourceScraper.FetchPageAsync(url, ct);
		PutCachedHtml(url, html);
		return html;
	}

	// ---------------- 生成 ----------------

	/// <summary>
	/// 抓页面 + 请求 AI 生成 3 条候选。
	/// previousRawJson / failure 非空 = 用户点「让 AI 再试一次」，把上一轮结果和失败原因带回去。
	/// </summary>
	public static async Task<AiResult> GenerateAsync(string url, string want, string previousRawJson, string failure,
		bool refreshHtml, IProgress<string> progress, CancellationToken ct)
	{
		AiResult r = new AiResult();
		if (string.IsNullOrWhiteSpace(ApiKey))
		{
			r.ErrorKind = "nokey";
			r.Error = "还没有填 DeepSeek API Key。请先到 AI 页面填写 Key；没有 Key 时可以用「📋 粘贴 HTML 手动配」。";
			return r;
		}

		string reason;
		if (!SourceScraper.IsAllowedUrl(url, out reason))
		{
			r.ErrorKind = "fetch";
			r.Error = reason;
			return r;
		}

		string html;
		try
		{
			progress?.Report("读取网页…");
			html = await GetHtmlAsync(url, refreshHtml, ct);
		}
		catch (OperationCanceledException)
		{
			r.ErrorKind = "cancelled";
			r.Error = "已取消。";
			return r;
		}
		catch (Exception ex)
		{
			r.ErrorKind = "fetch";
			r.Error = "读取网页失败：" + ex.Message;
			return r;
		}
		if (string.IsNullOrWhiteSpace(html))
		{
			r.ErrorKind = "fetch";
			r.Error = "网页内容为空（可能被反爬拦了；试试勾选「用内置浏览器读取」或改用「粘贴 HTML 手动配」）。";
			return r;
		}
		r.HtmlLength = html.Length;

		// 上一轮候选里如果有 contentPattern，就用它来截正文（提高第二次命中率）
		string hint = "";
		if (!string.IsNullOrEmpty(previousRawJson))
		{
			List<Candidate> prev = ParseCandidates(previousRawJson, out _);
			if (prev.Count > 0 && !string.IsNullOrWhiteSpace(prev[0].ContentPattern)) hint = prev[0].ContentPattern;
		}
		string excerpt = BuildExcerpt(html, hint);
		if (excerpt.Length == 0)
		{
			r.ErrorKind = "fetch";
			r.Error = "网页正文是空的，没法让 AI 写正则。";
			return r;
		}

		string system = "你是网页抓取规则生成器。你只输出 JSON，不要解释，不要 markdown。";
		string user = BuildPrompt(url, want, excerpt, previousRawJson, failure);
		progress?.Report("请求 AI 生成候选规则…");

		string content = null;
		string errKind = "";
		string err = "";
		List<Candidate> parsed = null;
		string retryFailure = failure;
		for (int attempt = 0; attempt < 2; attempt++)
		{
			content = null;
			try
			{
				content = await ChatAsync(system, user, ct);
			}
			catch (OperationCanceledException) when (ct.IsCancellationRequested)
			{
				r.ErrorKind = "cancelled";
				r.Error = "已取消。";
				return r;
			}
			catch (AiHttpException ahe)
			{
				errKind = "http";
				err = ahe.Message;
				// Key 无效 / 额度不足：重试也没用，直接报原因
				bool fatal = err.StartsWith("AI 接口 401", StringComparison.Ordinal)
					|| err.StartsWith("AI 接口 402", StringComparison.Ordinal);
				if (fatal || attempt > 0) break;
				progress?.Report("AI 请求失败，重试一次…");
				await Task.Delay(800, ct);
				continue;
			}
			catch (AiFormatException afe)
			{
				errKind = "format";
				err = afe.Message;
				if (attempt > 0) break;
				progress?.Report("AI 返回格式不对，重试一次…");
				await Task.Delay(500, ct);
				continue;
			}
			catch (Exception ex)
			{
				errKind = "network";
				err = "AI 请求失败：" + ex.Message;
				if (attempt > 0) break;
				progress?.Report("AI 请求失败，重试一次…");
				await Task.Delay(800, ct);
				continue;
			}

			// 请求成功但内容不是合法 JSON：把解析错误带回去再要一次（最多重试 1 次）
			parsed = ParseCandidates(content, out string parseError, out errKind);
			if (parsed.Count > 0) break;
			r.ErrorKind = errKind.Length > 0 ? errKind : "format";
			r.Error = "AI 返回的规则解析失败：" + parseError;
			if (attempt > 0) return r;
			retryFailure = "上一次输出不是合法 JSON 或没有有效候选：" + parseError
				+ (string.IsNullOrEmpty(failure) ? "" : "\n" + failure);
			user = BuildPrompt(url, want, excerpt, content, retryFailure);
			progress?.Report("AI 返回格式不对，带上原因重试一次…");
			await Task.Delay(500, ct);
		}
		if (content == null || parsed == null || parsed.Count == 0)
		{
			r.ErrorKind = errKind.Length > 0 ? errKind : "network";
			r.Error = err.Length > 0 ? err : (r.Error.Length > 0 ? r.Error : "AI 没有返回可用规则。");
			return r;
		}

		// 用户要求：AI 给的 3 条候选之外，再补几条「万能匹配」兜底（常见版式都能试）
		try
		{
			string uk = "";
			foreach (Candidate cc in parsed)
			{
				if (!string.IsNullOrWhiteSpace(cc.Kind)) { uk = cc.Kind.Trim(); break; }
			}
			if (uk.Length == 0) uk = (want ?? "").Trim();
			if (uk.Length > 12) uk = uk.Substring(0, 12);
			if (uk.Length == 0) uk = "自定义";
			parsed.Add(new Candidate
			{
				Kind = uk,
				Name = "万能1（期号+【值】）",
				ItemPattern = @"(?<period>\d{2,4})期[^\n]*?[【\[]\s*(?<value>[^】\]]{1,30}?)\s*[】\]]",
				Notes = "内置万能匹配：期号…【值】"
			});
			parsed.Add(new Candidate
			{
				Kind = uk,
				Name = "万能2（期号+常见取值）",
				ItemPattern = @"(?<period>\d{2,4})期[^\n]*?(?<value>[红绿蓝][单双]|[0-9]{1,2}(?:尾|码)|[鼠牛虎兔龙蛇马羊猴鸡狗猪]{1,6})",
				Notes = "内置万能匹配：期号…半波/尾数/号码/生肖"
			});
			parsed.Add(new Candidate
			{
				Kind = uk,
				Name = "万能3（期号+冒号后的值）",
				ItemPattern = @"(?<period>\d{2,4})期[^\n]*?[:：]\s*(?<value>[^\s<>\n]{1,30})",
				Notes = "内置万能匹配：期号…: 值"
			});
		}
		catch { }
		r.Raw = content;
		r.Candidates = parsed;
		r.ErrorKind = "";
		r.Error = "";
		r.Ok = true;
		return r;
	}

	private static string BuildPrompt(string url, string want, string excerpt, string previousRawJson, string failure)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("【任务】为下面的网页写抓取规则，一次给 3 条不同思路的候选（都按同样格式）。\n");
		sb.Append("【网址】").Append(url).Append("\n");
		sb.Append("【用户要抓什么】").Append(string.IsNullOrWhiteSpace(want) ? "网页里的关键数据（按页面上的一期一条来抓）" : want.Trim()).Append("\n\n");
		sb.Append("【页面 HTML 片段（已去掉 script/style/noscript，保留了标签结构）】\n");
		sb.Append(excerpt).Append("\n【片段结束】\n\n");

		if (!string.IsNullOrEmpty(previousRawJson) || !string.IsNullOrEmpty(failure))
		{
			sb.Append("【上一次尝试】\n").Append(Trim(previousRawJson, 2500)).Append("\n");
			if (!string.IsNullOrEmpty(failure))
				sb.Append("【测试失败原因】\n").Append(Trim(failure, 1200)).Append("\n");
			sb.Append("请针对失败原因修正（比如页面是单页却写了列表正则、取值分组没对上、正则太贪心），重新给 3 条候选。\n\n");
		}

		sb.Append("【只输出这个 JSON，不要 markdown】\n");
		sb.Append("{\"candidates\":[{\"kind\":\"统计类型\",\"name\":\"显示名\",\"listPattern\":\"\",\"itemPattern\":\"\",\"contentPattern\":\"\",\"notes\":\"中文说明\"},{\"kind\":\"…\",\"name\":\"…\",\"listPattern\":\"…\",\"itemPattern\":\"…\",\"contentPattern\":\"…\",\"notes\":\"…\"},{\"kind\":\"…\",\"name\":\"…\",\"listPattern\":\"…\",\"itemPattern\":\"…\",\"contentPattern\":\"…\",\"notes\":\"…\"}]}\n\n");
		sb.Append("【字段要求】\n");
		sb.Append("- kind：统计类型名，自由文本。用户要一肖就填「一肖」，要尾数就填「七尾」，其他内容用简短中文（如「自定义-文字」）。\n");
		sb.Append("- listPattern：只有网址是列表页（一页多条链接）才填。用命名组 (?<url>...) 取链接，可选 (?<title>...) 取标题、(?<period>...) 取期号；单页必须填空字符串。\n");
		sb.Append("- itemPattern：必填。按行匹配，用命名组 (?<value>...) 括住要统计的值（生肖、号码、尾数、文字都行）；行里有期号就加 (?<period>\\d{1,4})。\n");
		sb.Append("- contentPattern：可选。先截正文区，如 <div[^>]*class=[\"']content[\"'][^>]*>([\\s\\S]*?)</div>，必须只有 1 个括号分组；不确定就填空字符串。\n");
		sb.Append("- notes：用一句中文说明这条规则靠什么定位，方便以后页面改版时排查。\n\n");
		sb.Append("【硬性要求】\n");
		sb.Append("1. 正则在上面这段 HTML 上必须能匹配到至少一条值；优先用 class、id、中文标签等稳定特征，不要用随时会变的数字/时间。\n");
		sb.Append("2. 3 条候选要有差异（例如：按正文 div 截取、按中文关键词定位、放宽取值范围），不要三条一模一样。\n");
		sb.Append("3. JSON 字符串里的反斜杠必须转义（正则 \\d 写成 \\\\d，\\s 写成 \\\\s）；不要输出注释。\n");
		sb.Append("4. **value 必须是用户要抓的具体内容**（号码 / 生肖 / 尾数 / 文字等）；期号只能放进 (?<period>...)，不能把期号（358期、第358期、358）当作 value。测试时如果 value 抓出来是期号会直接判失败。\n");
		sb.Append("5. 用户说「XX码 / 36码 / 几个号码 / 号码列表」时，value 要抓具体号码（或把一行里的号码都包进去），不是期号；用户说「36码」不要理解成抓 36 期。\n");
		sb.Append("6. 如果上一次失败原因提到「值是期号 / 不是具体号码」，请重新看 HTML 里号码/生肖实际所在的标签位置，换定位方式（比如找号码球、列表、内容区），别再抓期号。\n");
		sb.Append("7. **一期数据跨多行时（如 36码 分 3 行、每行 12 个号码）**：itemPattern 只匹配其中一行号码即可，不要试图跨行写正则（程序按行匹配）；例如 `(?<value>\\d{2}(?:[\\s.．·,，]*\\d{2}){11})`；Kind 写成「36码」，App 会自动把同源同期的多行号码合并成一条 36 个号码。\n");
		sb.Append("8. 命中号码常被 `<span>` / `<font color=red>` 包住，去标签后号码之间可能多出空格（如 `21. 42 .43`）→ 号码之间的分隔符要允许空白（`[\\s.]*`），不要只写 `\\.`。\n");
		sb.Append("9. 用户说「36码」时是要每期的 36 个号码，不是抓 36 期，也不是抓期号；如果页面里一期正好有 36 个号码、分多行显示，就按第 7 条给规则并设 Kind=「36码」。\n");
		return sb.ToString();
	}

	/// <summary>根据用户描述把 AI 给的类型名归一化：用户说 36码 而 AI 给了「自定义」→ 归成「36码」，保证多行号码合并/统计走对分支。</summary>
	public static string NormalizeKind(string kind, string want)
	{
		string k = (kind ?? "").Trim();
		string w = (want ?? "").Trim();
		if (w.Contains("36码") || w.Contains("36个号") || w.Contains("三十六码") || w.Contains("36个码"))
		{
			if (k.Length == 0 || k == "自定义" || k == "号码" || !k.Contains("码")) return "36码";
		}
		return k.Length == 0 ? "自定义" : k;
	}

	/// <summary>这一条值像不像「期号」：358、358期、第358期、2026年358期 等。</summary>
	public static bool IsPeriodLikeValue(string v, int period)
	{
		try
		{
			string x = (v ?? "").Trim();
			if (x.Length == 0) return false;
			if (x.Contains("期")) return true;
			// 一行里多个数字（如 36码 的 36 个号码）不是期号
			int numTokens = System.Text.RegularExpressions.Regex.Matches(x, @"\d+").Count;
			if (numTokens >= 2) return false;
			System.Text.StringBuilder digits = new System.Text.StringBuilder();
			foreach (char ch in x) if (ch >= '0' && ch <= '9') digits.Append(ch);
			int n;
			if (digits.Length > 0 && int.TryParse(digits.ToString(), out n))
			{
				if (period > 0 && n == period) return true;
				if (digits.Length >= 3 && n >= 100 && n <= 999) return true;
				if (digits.Length >= 6) return true;   // 20261224 这种日期期号
			}
			return false;
		}
		catch { return false; }
	}

	/// <summary>抓到的值里有一半以上像期号 → 说明规则抓错成了期号，不是用户要的具体号码/内容。</summary>
	public static bool ValuesLookLikePeriod(SourceResult sr)
	{
		try
		{
			if (sr == null || sr.Rows == null || sr.Rows.Count == 0) return false;
			int total = 0, bad = 0;
			foreach (StatRow r in sr.Rows)
			{
				if (r == null) continue;
				total++;
				if (IsPeriodLikeValue(r.Value, r.Period)) bad++;
			}
			return total > 0 && bad * 2 >= total;
		}
		catch { return false; }
	}

	/// <summary>取前几条 期号=值 给提示文案用。</summary>
	public static string ValueSample(SourceResult sr)
	{
		try
		{
			if (sr == null || sr.Rows == null) return "";
			List<string> a = new List<string>();
			foreach (StatRow r in sr.Rows)
			{
				if (r == null) continue;
				a.Add(r.Period + "期=" + (r.Value ?? ""));
				if (a.Count >= 3) break;
			}
			return string.Join("；", a.ToArray());
		}
		catch { return ""; }
	}

	private static string Trim(string s, int max)
	{
		if (string.IsNullOrEmpty(s)) return "";
		return s.Length <= max ? s : s.Substring(0, max) + "…";
	}

	/// <summary>调用 OpenAI 兼容的 /chat/completions，返回 message.content。</summary>
	private static async Task<string> ChatAsync(string system, string user, CancellationToken ct)
	{
		string key = ApiKey;
		if (key.Length == 0) throw new Exception("没有 API Key");

		JsonObject payload = new JsonObject
		{
			["model"] = Model,
			["messages"] = new JsonArray
			{
				new JsonObject { ["role"] = "system", ["content"] = system },
				new JsonObject { ["role"] = "user", ["content"] = user }
			},
			["temperature"] = 0.2,
			["max_tokens"] = 1800,
			["stream"] = false
		};

		using CancellationTokenSource timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
		timeout.CancelAfter(RequestTimeout);
		try
		{
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, BaseUrl + "/chat/completions");
			req.Headers.TryAddWithoutValidation("Authorization", "Bearer " + key);
			req.Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
			using HttpResponseMessage resp = await Http.SendAsync(req, timeout.Token);
			string body = await resp.Content.ReadAsStringAsync(timeout.Token);
			if (!resp.IsSuccessStatusCode)
			{
				int code = (int)resp.StatusCode;
				if (code == 401) throw new AiHttpException("AI 接口 401：API Key 无效或过期，请到 AI 页面重新填写。");
				if (code == 402) throw new AiHttpException("AI 接口 402：账户额度不足，请到 DeepSeek 充值后再试。");
				if (code == 429) throw new AiHttpException("AI 接口 429：请求太频繁或额度受限，稍后再试。");
				throw new AiHttpException("AI 接口返回 HTTP " + code + "：" + Trim(body, 300));
			}
			using JsonDocument doc = JsonDocument.Parse(body);
			JsonElement choices;
			if (!doc.RootElement.TryGetProperty("choices", out choices) || choices.GetArrayLength() == 0)
				throw new AiFormatException("返回内容不是 OpenAI 格式：" + Trim(body, 300));
			JsonElement msg = choices[0].GetProperty("message");
			if (!msg.TryGetProperty("content", out JsonElement contentEl))
				throw new AiFormatException("返回里没有 content：" + Trim(body, 300));
			string content = contentEl.GetString() ?? "";
			if (content.Trim().Length == 0) throw new AiFormatException("AI 返回了空内容。");
			return content;
		}
		catch (OperationCanceledException) when (!ct.IsCancellationRequested)
		{
			throw new TimeoutException("AI 请求超时（30 秒）。");
		}
	}

	private sealed class AiHttpException : Exception
	{
		public AiHttpException(string msg) : base(msg) { }
	}

	private sealed class AiFormatException : Exception
	{
		public AiFormatException(string msg) : base(msg) { }
	}

	// ---------------- JSON 解析 ----------------

	private static List<Candidate> ParseCandidates(string content, out string error)
	{
		string kind;
		return ParseCandidates(content, out error, out kind);
	}

	/// <summary>从 AI 回复里取候选：支持 {"candidates":[…]}，也兼容只返回一个规则对象。</summary>
	private static List<Candidate> ParseCandidates(string content, out string error, out string errorKind)
	{
		error = "";
		errorKind = "format";
		List<Candidate> list = new List<Candidate>();
		if (string.IsNullOrWhiteSpace(content)) { error = "内容为空"; return list; }

		string json = content.Trim();
		// 去掉 ```json 围栏
		if (json.StartsWith("```", StringComparison.Ordinal))
		{
			int firstLine = json.IndexOf('\n');
			if (firstLine >= 0) json = json.Substring(firstLine + 1);
			int endFence = json.LastIndexOf("```", StringComparison.Ordinal);
			if (endFence >= 0) json = json.Substring(0, endFence);
			json = json.Trim();
		}
		int a = json.IndexOf('{');
		int b = json.LastIndexOf('}');
		if (a < 0 || b <= a) { error = "没找到 JSON 对象"; return list; }
		json = json.Substring(a, b - a + 1);

		try
		{
			using JsonDocument doc = JsonDocument.Parse(json);
			JsonElement root = doc.RootElement;
			JsonElement arr;
			if (root.TryGetProperty("candidates", out arr) && arr.ValueKind == JsonValueKind.Array)
			{
				foreach (JsonElement it in arr.EnumerateArray())
				{
					Candidate c = ReadCandidate(it);
					if (c != null) list.Add(c);
				}
			}
			else
			{
				Candidate one = ReadCandidate(root);
				if (one != null) list.Add(one);
			}
		}
		catch (Exception ex)
		{
			error = "JSON 不合法：" + ex.Message;
			return list;
		}

		if (list.Count == 0) error = "candidates 里没有有效规则（itemPattern 为空）";
		if (list.Count > 3) list = list.Take(3).ToList();
		return list;
	}

	private static Candidate ReadCandidate(JsonElement e)
	{
		if (e.ValueKind != JsonValueKind.Object) return null;
		Candidate c = new Candidate
		{
			Kind = Str(e, "kind"),
			Name = Str(e, "name"),
			ListPattern = Str(e, "listPattern"),
			ItemPattern = Str(e, "itemPattern"),
			ContentPattern = Str(e, "contentPattern"),
			Notes = Str(e, "notes")
		};
		if (string.IsNullOrWhiteSpace(c.ItemPattern)) return null;
		if (string.IsNullOrWhiteSpace(c.Kind)) c.Kind = "自定义";
		if (string.IsNullOrWhiteSpace(c.Name)) c.Name = "AI-" + c.Kind;
		return c;
	}

	private static string Str(JsonElement e, string name)
	{
		JsonElement v;
		if (e.TryGetProperty(name, out v) && v.ValueKind == JsonValueKind.String) return v.GetString() ?? "";
		// 兼容 PascalCase
		foreach (JsonProperty p in e.EnumerateObject())
		{
			if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase) && p.Value.ValueKind == JsonValueKind.String)
				return p.Value.GetString() ?? "";
		}
		return "";
	}

	// ---------------- HTML 片段 ----------------

	/// <summary>
	/// 从整页 HTML 里截一段给 AI：去 script/style/noscript → 有 contentPattern 就按它截正文 →
	/// 否则取 &lt;body&gt; 里文本密度最高的 15KB 区间；保留标签结构。
	/// </summary>
	public static string BuildExcerpt(string html, string contentPattern)
	{
		if (string.IsNullOrEmpty(html)) return "";
		string s = html;
		try
		{
			s = Regex.Replace(s, "<!--.*?-->", " ", RegexOptions.Singleline);
			s = Regex.Replace(s, @"(?is)<script\b[^>]*>.*?</script\s*>", " ", RegexOptions.Singleline);
			s = Regex.Replace(s, @"(?is)<style\b[^>]*>.*?</style\s*>", " ", RegexOptions.Singleline);
			s = Regex.Replace(s, @"(?is)<noscript\b[^>]*>.*?</noscript\s*>", " ", RegexOptions.Singleline);
		}
		catch
		{
		}

		if (!string.IsNullOrWhiteSpace(contentPattern))
		{
			try
			{
				MatchCollection ms = Regex.Matches(s, contentPattern, RegexOptions.Singleline | RegexOptions.IgnoreCase);
				string best = "";
				foreach (Match m in ms)
				{
					if (m.Groups.Count > 1 && m.Groups[1].Value.Length > best.Length) best = m.Groups[1].Value;
				}
				if (best.Length >= 200) s = best;
			}
			catch
			{
			}
		}
		else
		{
			try
			{
				Match body = Regex.Match(s, @"(?is)<body\b[^>]*>(.*?)</body\s*>");
				if (body.Success && body.Groups[1].Value.Length > 200) s = body.Groups[1].Value;
			}
			catch
			{
			}
		}

		if (s.Length > MaxExcerpt) s = DensestWindow(s, MaxExcerpt);
		return s;
	}

	/// <summary>在长 HTML 里滑窗，选文本（去标签后非空白字符）最多的 15KB 区间，尽量对齐到标签边界。</summary>
	private static string DensestWindow(string html, int size)
	{
		if (html.Length <= size) return html;
		int bestStart = 0;
		int bestScore = -1;
		int step = Math.Max(1000, size / 4);
		for (int start = 0; start + size <= html.Length; start += step)
		{
			string chunk = html.Substring(start, size);
			string text = Regex.Replace(chunk, "<[^>]+>", " ");
			int score = 0;
			foreach (char c in text)
			{
				if (!char.IsWhiteSpace(c)) score++;
			}
			if (score > bestScore) { bestScore = score; bestStart = start; }
		}
		int end = Math.Min(html.Length, bestStart + size);
		return html.Substring(bestStart, end - bestStart);
	}
}
