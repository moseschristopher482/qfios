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

namespace QFApp.Services;

/// <summary>
/// 抓取 AI 代理（比"一次生成 3 条候选"更聪明的工作方式）：
///   翻网页真实内容 → 写规则 → 用 App 自己的抓取引擎真跑一遍 → 读真实结果（期号=值）
///   → 发现抓到期号/抓不全就继续改 → 测到真号码后直接保存/替换成抓取源。
/// 会像人一样多轮调用工具，并记住对话；用户在抓取页继续说的补充要求会作为下一轮输入。
/// </summary>
public sealed class ScrapeAgent
{
	public sealed class AgentResult
	{
		public bool Ok;
		public bool Saved;
		public string Error = "";
		public string Summary = "";
		public ScrapeRule Rule;
	}

	private sealed class ToolOutcome
	{
		public string Text = "";
		public bool Saved;
		public string Summary = "";
		public ScrapeRule Rule;
	}

	private const int MaxRounds = 25;
	private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(40) };

	private readonly List<JsonObject> _messages = new List<JsonObject>();
	private string _url = "";
	private string _want = "";
	private string _kindHint = "";
	private string _replaceKey = "";
	private string _html = "";
	private string _lastFailure = "";
	private string _presetHtml = "";
	private string _presetCookies = "";
	private string _presetHeaders = "";
	private string _lastTestFail = "";
	private int _sameFail;
	private string _mismatch = "";

	public void Reset()
	{
		_messages.Clear();
		_html = "";
		_lastFailure = "";
	}

	/// <summary>跑一轮（或带反馈继续一轮）：看网页→测试→改→保存。成功后返回 Saved=true。</summary>
	public async Task<AgentResult> RunAsync(string url, string want, string kindHint, string replaceKey,
		string feedback, IProgress<string> progress, CancellationToken ct,
		string presetHtml = null, string presetCookies = null, string presetHeaders = null)
	{
		AgentResult res = new AgentResult();
		try
		{
			if (string.IsNullOrWhiteSpace(ScrapeRuleAi.ApiKey))
			{
				res.Error = "还没有填 DeepSeek API Key：请先到「AI」页面填写 Key（抓取 AI 与主页 AI 共用同一个 Key）。";
				return res;
			}
			_url = (url ?? "").Trim();
			_want = (want ?? "").Trim();
			_kindHint = (kindHint ?? "").Trim();
			_replaceKey = (replaceKey ?? "").Trim();
			_mismatch = "";
			_presetHtml = (presetHtml ?? "").Trim();
			_presetCookies = (presetCookies ?? "").Trim();
			_presetHeaders = (presetHeaders ?? "").Trim();
			if (_presetHtml.Length > 200)
			{
				// 页面号码常放在 iframe 里：自动把 iframe 内容也取下来拼进预览 HTML，AI 不用猜
				try { await AugmentPreviewWithIframesAsync(ct); } catch { }
				_html = _presetHtml;
			}
			if (_url.Length == 0) { res.Error = "网址为空。"; return res; }
			if (_want.Length == 0) _want = "页面里每期的具体号码/内容（按页面上的一期一条来抓）";

			if (_messages.Count == 0)
			{
				_messages.Add(new JsonObject { ["role"] = "system", ["content"] = BuildSystemPrompt() });
				StringBuilder u = new StringBuilder();
				u.AppendLine("【网址】" + _url);
				u.AppendLine("【用户要抓什么】" + _want);
				if (_kindHint.Length > 0) u.AppendLine("【类型提示】" + _kindHint);
				if (_presetHtml.Length > 200) u.AppendLine("【当前浏览器页面 HTML】已由 App 浏览器读到（" + _presetHtml.Length + " 字符，已自动把页面里的 iframe 内容也拼进来），get_html 会直接返回它，不用重新请求；test_rule 也会用这份 HTML 测试。");
				if (_presetCookies.Length > 0) u.AppendLine("【当前浏览器 Cookie】" + TrimText(_presetCookies, 800) + "（test_rule / save_rule 会自动带上）");
				try
				{
					ScrapeRuleStore.ScrapeRuleInfo target = null;
					if (_replaceKey.Length > 0) target = FindSourceInfo(_replaceKey);
					if (target != null && target.Rule != null)
					{
						u.AppendLine("【要替换的已有来源】" + target.Rule.Name + "（Id " + target.Rule.Id + "，类型 " + target.Rule.Kind + "）");
						u.AppendLine("  现有规则：itemPattern=" + (target.Rule.ItemPattern ?? "") + "；contentPattern=" + (target.Rule.ContentPattern ?? ""));
					}
				}
				catch { }
				u.AppendLine();
				u.AppendLine("请开始工作：先 get_html 看网页；再写规则并 test_rule 看真实抓到的值；不对就改（注意 value 不能是期号，36码 多行号码见系统说明）；测通后用 save_rule 保存。");
				_messages.Add(new JsonObject { ["role"] = "user", ["content"] = u.ToString() });
			}
			else if (!string.IsNullOrWhiteSpace(feedback))
			{
				StringBuilder fb = new StringBuilder();
				fb.AppendLine("【用户反馈】" + feedback.Trim());
				if (!string.IsNullOrEmpty(_lastFailure)) fb.AppendLine("【上一次失败/没通过的原因】" + TrimText(_lastFailure, 1500));
				fb.AppendLine("请根据用户反馈继续改：用 get_html/test_rule 验证，测通后 save_rule 保存。");
				_messages.Add(new JsonObject { ["role"] = "user", ["content"] = fb.ToString() });
			}
			else if (_messages.Count > 2)
			{
				_messages.Add(new JsonObject { ["role"] = "user", ["content"] = "请继续：还没保存成功。继续用工具检查/修改，直到测试通过并 save_rule 保存。" });
			}

			for (int round = 1; round <= MaxRounds; round++)
			{
				ct.ThrowIfCancellationRequested();
				progress?.Report("AI 工程师第 " + round + " 轮：看网页 / 写规则 / 真跑测试 / 改…");
				var chat = await ChatAsync(ct);
				JsonObject msg = chat.msg;
				string err = chat.error ?? "";
				if (msg == null)
				{
					res.Error = err.Length > 0 ? err : "AI 接口没有返回内容。";
					return res;
				}
				JsonArray calls = msg["tool_calls"] as JsonArray;
				string content = msg["content"]?.GetValue<string>() ?? "";
				if (calls == null || calls.Count == 0)
				{
					if (content.Trim().Length > 0) _messages.Add(new JsonObject { ["role"] = "assistant", ["content"] = content });
					// 只解释不干活 → 催一下继续用工具（最后几轮才放弃）
					if (round < MaxRounds - 1)
					{
						_messages.Add(new JsonObject { ["role"] = "user", ["content"] = "别只解释：请直接调用工具（get_html / test_rule / save_rule）。先 test_rule 看真实抓到的值，不对就修正则，测通后 save_rule 保存。" });
						continue;
					}
					res.Error = content.Trim().Length > 0 ? ("AI 说了但它没保存：" + TrimText(content, 800)) : "AI 没有调用任何工具，也没保存。";
					return res;
				}

				JsonObject assistant = new JsonObject
				{
					["role"] = "assistant",
					["content"] = content,
					["tool_calls"] = calls.DeepClone()
				};
				_messages.Add(assistant);
				foreach (JsonNode call in calls)
				{
					ct.ThrowIfCancellationRequested();
					string id = call?["id"]?.GetValue<string>() ?? "";
					string name = call?["function"]?["name"]?.GetValue<string>() ?? "";
					string args = call?["function"]?["arguments"]?.GetValue<string>() ?? "{}";
					progress?.Report("AI 正在执行：" + ToolLabel(name));
					ToolOutcome oc = new ToolOutcome();
					try { oc = await ExecuteToolAsync(name, args, ct); }
					catch (OperationCanceledException) { throw; }
					catch (Exception ex) { oc.Text = "工具执行失败：" + ex.GetType().Name + "：" + ex.Message; }
					if (oc.Saved && oc.Rule != null)
					{
						res.Ok = true;
						res.Saved = true;
						res.Summary = oc.Summary;
						res.Rule = oc.Rule;
						return res;
					}
					_messages.Add(new JsonObject { ["role"] = "tool", ["tool_call_id"] = id, ["content"] = TrimText(oc.Text ?? "", 6000) });
					if (!string.IsNullOrEmpty(_mismatch))
					{
						res.Ok = false;
						res.Saved = false;
						res.Error = _mismatch;
						return res;
					}
					// 连续同样失败 → 自动提醒换思路（别在同一个错上打转）
					if (name == "test_rule" && !string.IsNullOrEmpty(_lastFailure))
					{
						if (_lastFailure == _lastTestFail) _sameFail++;
						else { _lastTestFail = _lastFailure; _sameFail = 1; }
						if (_sameFail >= 2 && _sameFail % 2 == 0)
						{
							_messages.Add(new JsonObject { ["role"] = "user", ["content"] = "你已经连续 " + _sameFail + " 次遇到同样的失败。请立刻换思路，不要重复同一写法：1) 去掉或换 ContentPattern（先看 get_html 确认正文在哪）；2) itemPattern 换成匹配整页里真正的号码特征（如连续两位数字/点号/空格/球号）；3) 检查是否要以整行匹配/是否行里有期号；4) 检查是否 iframe/JS（get_html 里搜关键词）；5) 36码 一期分多行时只匹配一行号码即可。改完必须 test_rule 验证，直到通过再 save_rule。" });
						}
					}
				}
			}
			res.Error = "AI 试了 " + MaxRounds + " 轮还没保存成功。" + (string.IsNullOrEmpty(_lastFailure) ? "" : "\n最后一次失败原因：" + TrimText(_lastFailure, 1200));
			return res;
		}
		catch (OperationCanceledException)
		{
			res.Error = "已中断。";
			return res;
		}
		catch (Exception ex)
		{
			res.Error = "AI 抓取代理异常：" + ex.GetType().Name + "：" + ex.Message;
			return res;
		}
	}

	private static string BuildSystemPrompt()
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("你是「AI数据大师」App 里的抓取规则工程师。你的工作方式像真人工程师：先看真实网页，再写规则，用 App 的抓取引擎真跑一遍，看真实结果，发现不对就改，直到抓到用户要的数据，然后保存。");
		sb.AppendLine();
		sb.AppendLine("【可用工具】");
		sb.AppendLine("- get_html：读网页源码（可给 keyword 只取关键词附近片段，避免太长）。必须先用它看真实 HTML，不要凭空猜。");
		sb.AppendLine("- test_rule：用 App 真实的抓取引擎测试一条规则（不保存），返回抓到的 期号=值、每个值含几个号码、是否被当成期号、失败原因。改完必须 test_rule 验证。");
		sb.AppendLine("- save_rule：再次测试并保存/替换成抓取源（replace 填已有来源 Id/名称/网址；不填=新增）。测不通或值像期号会被拒绝保存。");
		sb.AppendLine("- list_sources：看现有抓取源（Id/类型/名称/网址/内置/已改/禁用）。");
		sb.AppendLine();
		sb.AppendLine("【硬性规则（之前用户踩过的坑）】");
		sb.AppendLine("1. value 必须是用户要的**具体内容**（号码 / 生肖 / 尾数 / 文字等）；**绝不能把期号（如 358、358期、第358期）当 value**。期号只能放 (?<period>...)。测试返回「抓到的值是期号」就是抓错了，要换定位。");
		sb.AppendLine("2. 用户说「36码 / XX码 / 号码列表」时，要的是每期的具体号码（如 36 个号码），不是抓 36 期，也不是抓期号。");
		sb.AppendLine("3. 如果页面里一期号码跨多行（比如 36码 分 3 行、每行 12 个号码，行间用 <br>）：itemPattern **只匹配其中一行号码**即可，不要跨行写；例如 (?<value>\\d{2}(?:[\\s.．·,，]*\\d{2}){11})；Kind 写成含「36码」的类型（如 36码），App 会自动把同源同期的多行号码合并成一条 36 个号码（并去重 01~49）。");
		sb.AppendLine("4. 命中号码常被 <span> / <font color=red> 包住：去掉标签后号码之间可能多出空格（如 21. 42 .43），号码分隔符要允许空白（[\\s.]*），不要只写点号。");
		sb.AppendLine("5. 列表页才填 listPattern（命名组 url/title/period）；单页 listPattern 留空。ContentPattern 可选，用 1 个括号分组先截正文（如 <div class=\"neirong-txt\">([\\s\\S]*?)</div>）。");
		sb.AppendLine("6. 规则在 App 里是**按行匹配**的（<br> 换行后一行一行试 itemPattern）；行里没有期号时，程序会沿用上一行的期号。");
		sb.AppendLine("7. 不要轻易放弃：test_rule 失败就看返回原因（没匹配到 / 值是期号 / 号码数量不对 / 只抓到部分行），改正则或 contentPattern 再测。至少验证抓到的值里有具体号码、数量符合用户要求（如 36 个）后再 save_rule。");
		sb.AppendLine("8. 保存成功后立刻结束，回复简短结果：类型、来源名、抓到几期/几条、示例值。");
		sb.AppendLine("9. **类型选错必须提示**：如果 test_rule 返回「类型可能选错了」（例如用户选 36码，但页面其实是杀一肖/合数/七尾），**不要改规则硬凑、不要保存**，立刻结束并告诉用户：页面实际是什么类型、建议重新选择哪个类型。");
		sb.AppendLine("10. **页面里的「禁」就是「杀」**：稳禁一合 = 杀一合、禁一肖 = 杀一肖、禁一尾 = 杀一尾、禁半波 = 杀半波；类型名照常用「杀一合/杀一肖」，写正则时用 (?:杀|禁) 兼顾两种写法（例如 禁[：:]\\s*【(?<value>\\d{2}合)】）。");
		sb.AppendLine("11. **正文截取（ContentPattern）截错是最常见的 0 条原因**：页面常有嵌套 <div>（<div class=\"detail\"><div class=\"big-tit\">…</div>…），写 <div class=\"detail\">([\\s\\S]*?)</div> 会在第一个内层 </div> 就截断（只剩标题）。遇到 0 条先**去掉 ContentPattern** 再 test_rule；确实要截就截到不含嵌套的容器/标题后。");
		sb.AppendLine("12. **七尾**：页面常见写法「359期七尾：2731098 开:？00 对」「358期七尾：439620 1 开:猴11 对」——7 个尾数可能连写，也可能被 <span>/空格拆成几段。value 要抓整段到「开」前，用 `[\\d\\s]+?`，例如 `(?<period>\\d{3})期七尾[：:]\\s*(?<value>[\\d\\s]+?)\\s*开`；**不要用 \\d{7}**（被 span 拆开就只剩 6 位）。");
		return sb.ToString();
	}

	private static JsonArray Tools()
	{
		return new JsonArray
		{
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "get_html",
					["description"] = "读取网页源码（去 script/style）。可传 keyword 只返回关键词附近片段，start/max 控制范围。",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["keyword"] = new JsonObject { ["type"] = "string", ["description"] = "只看这个关键词附近的片段（如 36码 / 期号 / 号码）" },
							["start"] = new JsonObject { ["type"] = "integer", ["description"] = "从第几个字符开始，默认 0" },
							["max"] = new JsonObject { ["type"] = "integer", ["description"] = "最多返回多少字符，默认 14000，最大 24000" }
						}
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "test_rule",
					["description"] = "用 App 真实的抓取引擎测试规则（不保存）：返回抓到的 期号=值、值里号码个数、是否像期号、失败原因。",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["kind"] = new JsonObject { ["type"] = "string", ["description"] = "类型，如 36码/七尾/一肖/平特一肖" },
							["name"] = new JsonObject { ["type"] = "string", ["description"] = "来源名，可留空" },
							["listPattern"] = new JsonObject { ["type"] = "string", ["description"] = "列表正则（可选）" },
							["contentPattern"] = new JsonObject { ["type"] = "string", ["description"] = "正文截取（可选，1 个括号分组）" },
							["itemPattern"] = new JsonObject { ["type"] = "string", ["description"] = "正文正则（必填，命名组 value/period）" },
							["cookies"] = new JsonObject { ["type"] = "string", ["description"] = "Cookie（可选；浏览器抓取当前页时会自动带上）" },
							["headers"] = new JsonObject { ["type"] = "string", ["description"] = "请求头（可选）" }
						},
						["required"] = new JsonArray { "itemPattern" }
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "save_rule",
					["description"] = "测试通过后保存/替换抓取源（测不通或值是期号会拒绝保存）；保存后抓取页立即生效。",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["replace"] = new JsonObject { ["type"] = "string", ["description"] = "要替换的已有来源 Id/名称/网址；留空=新增（在编辑某条时默认替换它）" },
							["kind"] = new JsonObject { ["type"] = "string", ["description"] = "类型" },
							["name"] = new JsonObject { ["type"] = "string", ["description"] = "来源名" },
							["url"] = new JsonObject { ["type"] = "string", ["description"] = "抓取网址（默认当前网址）" },
							["listPattern"] = new JsonObject { ["type"] = "string", ["description"] = "列表正则（可选）" },
							["contentPattern"] = new JsonObject { ["type"] = "string", ["description"] = "正文截取（可选）" },
							["itemPattern"] = new JsonObject { ["type"] = "string", ["description"] = "正文正则（必填）" },
							["headers"] = new JsonObject { ["type"] = "string", ["description"] = "请求头（可选）" },
							["cookies"] = new JsonObject { ["type"] = "string", ["description"] = "Cookie（可选）" },
							["marker"] = new JsonObject { ["type"] = "string", ["description"] = "标记关键词（可选）" }
						},
						["required"] = new JsonArray { "itemPattern" }
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "list_sources",
					["description"] = "列出 App 现有抓取源（Id、类型、名称、网址、内置/已改/禁用）。",
					["parameters"] = new JsonObject { ["type"] = "object", ["properties"] = new JsonObject() }
				}
			}
		};
	}

	private async Task<ToolOutcome> ExecuteToolAsync(string name, string argsJson, CancellationToken ct)
	{
		JsonObject a = null;
		try { a = JsonNode.Parse(string.IsNullOrWhiteSpace(argsJson) ? "{}" : argsJson) as JsonObject; } catch { a = new JsonObject(); }
		if (a == null) a = new JsonObject();
		ToolOutcome oc = new ToolOutcome();
		if (name == "get_html") { oc.Text = await GetHtmlToolAsync(a, ct); return oc; }
		if (name == "list_sources") { oc.Text = ListSourcesText(); return oc; }
		if (name == "test_rule")
		{
			string kind = ScrapeRuleAi.NormalizeKind(ArgStr(a, "kind", _kindHint), _want);
			string nm = ArgStr(a, "name", "");
			ScrapeRule r = BuildRule(kind, nm, ArgStr(a, "itemPattern", ""), ArgStr(a, "contentPattern", ""), ArgStr(a, "listPattern", ""), _url);
			string tck = ArgStr(a, "cookies", _presetCookies);
			string thd = ArgStr(a, "headers", _presetHeaders);
			if (tck.Length > 0) r.Cookies = tck;
			if (thd.Length > 0) r.Headers = thd;
			var t = await TestCandidateAsync(r, _url, _want, ct, _presetHtml);
			oc.Text = t.report;
			_lastFailure = t.pass ? "" : t.report;
			if (!t.pass && (t.report ?? "").Contains("类型可能选错")) _mismatch = t.report;
			return oc;
		}
		if (name == "save_rule")
		{
			string replace = ArgStr(a, "replace", _replaceKey);
			if (replace.Length == 0) replace = _replaceKey;
			ScrapeRuleStore.ScrapeRuleInfo target = null;
			if (replace.Length > 0)
			{
				target = FindSourceInfo(replace);
				if (target == null || target.Rule == null) { oc.Text = "找不到要替换的抓取源「" + replace + "」；可以先 list_sources 看现有来源 Id/名称。"; return oc; }
			}
			string kind = ScrapeRuleAi.NormalizeKind(ArgStr(a, "kind", target != null ? target.Rule.Kind : _kindHint), _want);
			string nm = ArgStr(a, "name", target != null ? target.Rule.Name : "");
			string url = ArgStr(a, "url", _url);
			ScrapeRule r = target != null
				? target.Rule.Clone()
				: ScrapeRuleStore.TemplateFor(kind);
			if (target == null) { r.Id = ""; r.Name = nm.Length > 0 ? nm : ("AI-" + kind); }
			else if (nm.Length > 0) r.Name = nm;
			r.Kind = kind.Length > 0 ? kind : "自定义";
			r.Url = url;
			r.ItemPattern = ArgStr(a, "itemPattern", target != null ? target.Rule.ItemPattern : "");
			r.ContentPattern = ArgStr(a, "contentPattern", target != null ? target.Rule.ContentPattern : "");
			r.ListPattern = ArgStr(a, "listPattern", target != null ? target.Rule.ListPattern : "");
			string hd = ArgStr(a, "headers", target != null && !string.IsNullOrEmpty(target.Rule.Headers) ? target.Rule.Headers : _presetHeaders);
			string ck = ArgStr(a, "cookies", target != null && !string.IsNullOrEmpty(target.Rule.Cookies) ? target.Rule.Cookies : _presetCookies);
			string mk = ArgStr(a, "marker", target != null ? target.Rule.Marker : "");
			if (hd.Length > 0) r.Headers = hd;
			if (ck.Length > 0) r.Cookies = ck;
			if (mk.Length > 0) r.Marker = mk;
			r.Enabled = true;
			var t = await TestCandidateAsync(r, url, _want, ct, _presetHtml);
			if (!t.pass)
			{
				_lastFailure = t.report;
				oc.Text = "未保存（测试没通过）：\n" + t.report;
				return oc;
			}
			// 浏览器当前页/粘贴HTML 只是测试预览；保存后是在线抓取，必须用「真正的抓取方式」再验证一遍：
			// 1) 直接联网抓不到 → 自动启用内置浏览器(UseWebView)再试；2) 抓到的内容与当前页不一致 → 不保存（否则保存后抓不到/抓错）。
			if (!string.IsNullOrEmpty(r.PreviewHtml))
			{
				List<StatRow> prevRows = null;
				try
				{
					Progress<string> quiet = new Progress<string>(delegate (string s) { });
					var pr = await SourceScraper.TestAsync(r, quiet, ct);
					prevRows = pr.Rows ?? new List<StatRow>();
				}
				catch { }
				r.PreviewHtml = "";
				var live = await TestCandidateAsync(r, url, _want, ct);
				if (!live.pass)
				{
					r.UseWebView = true;
					var live2 = await TestCandidateAsync(r, url, _want, ct);
					if (live2.pass) live = live2;
				}
				if (!live.pass)
				{
					_lastFailure = live.report;
					oc.Text = "未保存：当前页能解析，但真正在线抓取抓不到（保存后在抓取页也会抓不了）。\n" + live.report + "\n请检查网址/Cookie、页面是否要登录，或点「内置浏览器读取」后再试。";
					return oc;
				}
				try
				{
					Progress<string> quiet2 = new Progress<string>(delegate (string s) { });
					var lr = await SourceScraper.TestAsync(r, quiet2, ct);
					List<StatRow> liveRows = lr.Rows ?? new List<StatRow>();
					if (prevRows != null && prevRows.Count > 0 && liveRows.Count > 0)
					{
						Dictionary<int, string> pm = new Dictionary<int, string>();
						foreach (StatRow x in prevRows) { if (x != null && !pm.ContainsKey(x.Period)) pm[x.Period] = (x.Value ?? "").Trim(); }
						int common = 0, same = 0;
						foreach (StatRow x in liveRows)
						{
							if (x == null || !pm.ContainsKey(x.Period)) continue;
							common++;
							if (string.Equals(pm[x.Period], (x.Value ?? "").Trim(), StringComparison.Ordinal)) same++;
						}
						if (common == 0 || same == 0)
						{
							StatRow a0 = prevRows.FirstOrDefault();
							StatRow b0 = liveRows.FirstOrDefault();
							_lastFailure = "浏览器当前页与在线抓取内容不一致";
							oc.Text = "未保存：当前浏览器页和真正在线抓到的内容不一致（可能网址不对/页面轮换/需登录或 Cookie）。\n当前页示例：" + (a0 != null ? a0.Period + "期=" + Shorten(a0.Value, 40) : "无") + "；在线抓到示例：" + (b0 != null ? b0.Period + "期=" + Shorten(b0.Value, 40) : "无") + "\n保存后在抓取页会抓错或抓不到，所以先不保存；请确认网址/Cookie，或点「内置浏览器读取」后再试。";
							return oc;
						}
					}
				}
				catch { }
			}
			string serr;
			bool ok = target != null ? ScrapeRuleStore.Update(r, out serr) : ScrapeRuleStore.Add(r, out serr);
			if (!ok) { oc.Text = "保存失败：" + serr; return oc; }
			try { ScrapeRuleStore.UnhideKind(r.Kind); } catch { }
			oc.Saved = true;
			oc.Rule = r;
			oc.Summary = "已" + (target != null ? "替换" : "新增") + "抓取源「" + r.Name + "」（Id " + r.Id + "），类型「" + r.Kind + "」；" + t.shortReport + (r.UseWebView ? "（在线抓取将用内置浏览器读取）" : "");
			oc.Text = oc.Summary;
			return oc;
		}
		oc.Text = "未知工具：" + name + "。可用：get_html / test_rule / save_rule / list_sources。";
		return oc;
	}

	/// <summary>给 test_rule / save_rule 用：真跑测试并生成给 AI 看的报告。</summary>
	public static async Task<(bool pass, string report, string shortReport)> TestCandidateAsync(ScrapeRule rule, string url, string want, CancellationToken ct, string previewHtml = null)
	{
		try
		{
			string verr = ScrapeRuleStore.Validate(rule);
			if (verr.Length > 0) return (false, "❌ 规则校验失败：" + verr, "");
			if (!string.IsNullOrEmpty(previewHtml) && previewHtml.Length > 100) rule.PreviewHtml = previewHtml;
			Progress<string> prog = new Progress<string>(delegate (string s) { });
			SourceResult sr = await SourceScraper.TestAsync(rule, prog, ct);
			List<StatRow> rows = sr.Rows ?? new List<StatRow>();
			StringBuilder sb = new StringBuilder();
			string head = "抓取：error=[" + (sr.Error ?? "") + "]，共 " + rows.Count + " 条，最新期 " + sr.LatestPeriod;
			if (rows.Count > 0)
			{
				sb.AppendLine("样例（期号 | 值 | 值里号码个数/是否像期号）：");
				foreach (StatRow r in rows.OrderByDescending(x => x.Period).Take(10))
				{
					string v = r.Value ?? "";
					int nums = Regex.Matches(v, @"\d{1,2}").Count;
					bool periodLike = ScrapeRuleAi.IsPeriodLikeValue(v, r.Period);
					sb.AppendLine("  " + r.Period + "期 | " + (v.Length > 160 ? v.Substring(0, 160) + "…" : v) + " | 号码数=" + nums + (periodLike ? " ⚠️像期号" : ""));
				}
				int periods = rows.Select(x => x.Period).Distinct().Count();
				sb.AppendLine("期数=" + periods + "；每期条数示例：" + string.Join("，", rows.GroupBy(x => x.Period).OrderByDescending(g => g.Key).Take(3).Select(g => g.Key + "期=" + g.Count() + "条")));
			}
			// 类型是否选错：页面内容/抓到的值 vs 用户选的类型（选错了要提示，不能强行保存）
			try
			{
				string mm = KindMismatch(rule.Kind, sr, previewHtml ?? rule.PreviewHtml, want);
				if (mm.Length > 0) return (false, mm, "");
			}
			catch { }
			if (ScrapeRuleAi.ValuesLookLikePeriod(sr))
			{
				string smp = ScrapeRuleAi.ValueSample(sr);
				return (false, "❌ 抓到的值是期号/像期号（" + smp + "），不是用户要的具体号码/内容。\n请换定位：value 要抓具体号码/生肖/尾数，期号只能放 (?<period>...)。\n" + head + "\n" + sb.ToString(), "");
			}
			if (!string.IsNullOrEmpty(sr.Error) || rows.Count == 0)
			{
				string why = string.IsNullOrEmpty(sr.Error) ? "一条都没抓到（正则没匹配到，或正文截取/换行不对）" : sr.Error;
				StringBuilder fs = new StringBuilder();
				try
				{
					if (sr.Fails != null && sr.Fails.Count > 0)
					{
						fs.AppendLine("失败原因（前 " + Math.Min(5, sr.Fails.Count) + " 条）：");
						foreach (StatFail f in sr.Fails.Take(5)) fs.AppendLine("  " + f.Period + "期：" + f.Reason);
					}
				}
				catch { }
				string hint = rows.Count == 0 ? "\n提示：先去掉 ContentPattern 再试（嵌套 div 会截断正文）；七尾/生肖可改用宽松匹配（如 (?<value>[\\d\\s]+?)\\s*开）。" : "";
				return (false, "❌ 测试失败：" + why + "\n" + head + "\n" + fs.ToString() + sb.ToString() + hint, "");
			}
			// 值里完全没有数字时提醒（用户要号码时）
			bool wantNumbers = want != null && (want.Contains("码") || want.Contains("号"));
			bool hasNumbers = rows.Any(r => Regex.IsMatch(r.Value ?? "", @"\d"));
			string extra = "";
			if (wantNumbers && !hasNumbers) extra = "\n⚠️ 用户要的是号码，但抓到的值里没有数字，确认是不是抓错字段。";
			string report = "✅ 测试通过：" + head + "\n" + sb.ToString() + extra;
			StatRow top = rows.OrderByDescending(x => x.Period).FirstOrDefault();
			string shortRep = "抓到 " + rows.Count + " 条（" + rows.Select(x => x.Period).Distinct().Count() + " 期），最新 " + (top != null ? top.Period + "期=" + Shorten(top.Value, 60) : "?");
			return (true, report, shortRep);
		}
		catch (OperationCanceledException) { throw; }
		catch (Exception ex)
		{
			return (false, "❌ 测试异常：" + ex.GetType().Name + "：" + ex.Message, "");
		}
	}

	private static string StripHtmlText(string html)
	{
		try
		{
			string txt = Regex.Replace(html ?? "", @"<script[\s\S]*?</script>", " ", RegexOptions.IgnoreCase);
			txt = Regex.Replace(txt, @"<style[\s\S]*?</style>", " ", RegexOptions.IgnoreCase);
			txt = Regex.Replace(txt, @"<[^>]+>", " ");
			return Regex.Replace(txt, @"\s+", " ");
		}
		catch { return ""; }
	}

	/// <summary>页面实际像是什么类型：优先看正文取值特征（【02合】/红单/02尾/生肖/36码），再看标题+开头关键词；避免侧栏/导航里的其他类型误报。拿不准返回空。</summary>
	private static string DetectPageKind(string html)
	{
		try
		{
			if (string.IsNullOrEmpty(html)) return "";
			string txt = StripHtmlText(html).Replace("禁", "杀");
			string title = "";
			try
			{
				Match tm = Regex.Match(html, @"<title[^>]*>([\s\S]*?)</title>", RegexOptions.IgnoreCase);
				if (tm.Success) title = StripHtmlText(tm.Groups[1].Value);
			}
			catch { }

			// 1) 正文取值特征（最可靠）
			if (Regex.IsMatch(txt, @"【\s*\d{1,2}\s*合\s*】") || Regex.IsMatch(txt, @"(?<!\d)\d{1,2}\s*合(?!尾|彩)")) return "杀一合";
			if (Regex.IsMatch(txt, @"(杀|禁)[^\n]{0,10}合数")) return "杀一合";
			if (Regex.IsMatch(txt, @"(红|蓝|绿)\s*(单|双)")) return "杀半波";
			// 平特尾（平特一尾/两尾/三尾/四尾/五尾/平特尾）：按开头里「平特…尾」和「平特…肖」谁先出现来判断，
			// 避免文末「下一篇」里另一类链接把类型带偏
			string headEarly = title + " " + (txt.Length > 360 ? txt.Substring(0, 360) : txt);
			string[] ptTailKeys = { "平特一尾", "平特尾", "平特中一尾", "平特两尾", "平特三尾", "平特四尾", "平特五尾" };
			int ptTailAt = -1;
			foreach (string kk in ptTailKeys) { int at = headEarly.IndexOf(kk, StringComparison.Ordinal); if (at >= 0 && (ptTailAt < 0 || at < ptTailAt)) ptTailAt = at; }
			int ptZodAt = -1;
			foreach (string kk in new[] { "平特一肖", "平特肖" }) { int at = headEarly.IndexOf(kk, StringComparison.Ordinal); if (at >= 0 && (ptZodAt < 0 || at < ptZodAt)) ptZodAt = at; }
			if (ptTailAt >= 0 && (ptZodAt < 0 || ptTailAt < ptZodAt)) return "平特一尾";
			if (Regex.IsMatch(txt, @"(杀|禁)[^\n]{0,16}【?\s*\d{1,2}\s*尾")) return "杀一尾";
			// 36码 强特征：要么有一长串号码，要么标题/开头就有「36码」；不能因为文末「下一篇：精准36码」就把九肖页误判成36码
			bool hasLongNums36 = Regex.IsMatch(txt, @"(?:\d{2}[\s,，.．·]*){20,}");
			string head36 = title + " " + (txt.Length > 240 ? txt.Substring(0, 240) : txt);
			if ((txt.Contains("36码") || txt.Contains("三十六码")) && (hasLongNums36 || head36.Contains("36码") || head36.Contains("三十六码"))) return "36码";
			if (Regex.IsMatch(txt, @"(杀|禁)[^\n]{0,24}[鼠牛虎兔龙蛇马羊猴鸡狗猪]")) return "杀一肖";
			if (Regex.IsMatch(txt, @"(杀|禁)[^\n]{0,16}【?\s*\d{1,2}\s*尾")) return "杀一尾";

			// 2) 标题 + 正文开头 800 字里的明确关键词（只看开头，避免侧栏/底部推荐干扰）
			string head = (title + " " + (txt.Length > 800 ? txt.Substring(0, 800) : txt));
			(string name, string[] keys)[] pats =
			{
				("36码", new[] { "36码", "爆稳36码", "三十六码" }),
				("杀一合", new[] { "杀一合", "杀合" }),
				("合数", new[] { "合数" }),
				("杀一肖", new[] { "杀一肖", "杀肖", "无错杀肖" }),
				("杀一尾", new[] { "杀一尾" }),
				("杀二尾", new[] { "杀二尾" }),
				("九肖", new[] { "九肖", "9肖", "连中九肖", "品牌九肖" }),
				("杀半波", new[] { "杀半波" }),
				("平特一尾", new[] { "平特一尾", "平特尾", "平特中一尾", "平特两尾", "平特三尾", "平特四尾", "平特五尾" }),
				("平特一肖", new[] { "平特一肖" }),
				("平特肖", new[] { "平特肖" }),
				("一肖中特", new[] { "一肖中特", "①肖中特" }),
				("二肖中特", new[] { "二肖中特", "②肖中特" }),
				("七尾", new[] { "七尾" }),
				("三肖", new[] { "三肖" }),
				("四肖", new[] { "四肖" }),
				("五肖", new[] { "五肖" }),
				("一肖", new[] { "一肖", "①肖" })
			};
			int bestAt = int.MaxValue, bestLen = 0;
			string best = "";
			foreach (var pat in pats)
			{
				foreach (string k in pat.keys)
				{
					int at = head.IndexOf(k, StringComparison.OrdinalIgnoreCase);
					if (at < 0) continue;
					if (at < bestAt || (at == bestAt && k.Length > bestLen)) { bestAt = at; bestLen = k.Length; best = pat.name; }
				}
			}
			return best;
		}
		catch { return ""; }
	}

	/// <summary>所选类型是否真的在页面正文里出现（要看到取值特征，不能只看导航/侧栏里的类型名，否则容易误判）。</summary>
	private static bool ChosenKindAppearsInPage(string kind, string html)
	{
		try
		{
			string c = (kind ?? "").Trim().Replace("禁", "杀");
			if (c.Length == 0 || string.IsNullOrEmpty(html)) return false;
			string txt = StripHtmlText(html).Replace("禁", "杀");
			bool hasZodiac = txt.IndexOfAny("鼠牛虎兔龙蛇马羊猴鸡狗猪".ToCharArray()) >= 0;
			bool hasLongNumbers = Regex.IsMatch(txt, @"(?:\d{2}[\s,，.．·]*){20,}");
			if (c.Contains("36码") || c.Contains("三十六码"))
				return hasLongNumbers;   // 要真有一长串号码，不能只看导航里写了 36码
			if (c.Contains("合"))
				return Regex.IsMatch(txt, @"【\s*\d{1,2}\s*合\s*】") || Regex.IsMatch(txt, @"(?<!\d)\d{1,2}\s*合(?!尾|彩)");
			if (c.Contains("半波"))
				return Regex.IsMatch(txt, @"(红|蓝|绿)\s*(单|双)");
			if (c.Contains("杀") && c.Contains("尾"))
				return Regex.IsMatch(txt, @"(?<!\d)\d\s*尾");
			if (c.Contains("一肖中特"))
				return txt.Contains("一肖中特") && hasZodiac;
			if (c.Contains("二肖中特"))
				return txt.Contains("二肖中特") && hasZodiac;
			if (c.Contains("平特") && c.Contains("尾"))
				return txt.Contains("平特") && Regex.IsMatch(txt, @"\d\s*尾");
			if (c.Contains("平特"))
				return txt.Contains("平特") && hasZodiac;
			if (c.Contains("杀") && c.Contains("肖"))
				return hasZodiac && (txt.Contains("杀") || txt.Contains("禁"));
			if (c == "一肖" || c == "①肖")
				return hasZodiac && Regex.IsMatch(txt, @"(?<!杀)(?<!特)一肖(?!中特)");
			if (c.Contains("七尾"))
				return Regex.IsMatch(txt, @"(?<!\d)\d\s*尾") || (txt.Contains("七尾") && hasZodiac);
			return txt.Contains(c);
		}
		catch { return false; }
	}

	private static bool KindCompatible(string chosen, string expected)
	{
		string c = chosen ?? "", e = expected ?? "";
		if (e.Length == 0) return true;
		if (e == "36码") return c.Contains("36码") || c.Contains("三十六码") || c.Contains("36个");
		if (e == "杀一肖") return c.Contains("杀") && (c.Contains("一肖") || c.Contains("杀肖") || c.Contains("肖"));
		if (e == "杀一合" || e == "合数") return c.Contains("合");
		if (e == "平特一尾") return c.Contains("平特") && c.Contains("尾");
		if (e == "平特一肖" || e == "平特肖") return c.Contains("平特") && c.Contains("肖");
		if (e == "一肖中特") return c.Contains("一肖中特") || c.Contains("①肖中特");
		if (e == "二肖中特") return c.Contains("二肖中特") || c.Contains("②肖中特");
		if (e == "七尾") return c.Contains("尾");
		if (e == "三肖" || e == "四肖" || e == "五肖") return c.Contains(e);
		if (e == "一肖") return c.Contains("一肖") && !c.Contains("杀") && !c.Contains("平特") && !c.Contains("中特");
		if (e == "杀半波") return c.Contains("半波") && c.Contains("杀");
		if (e == "杀一尾") return c.Contains("尾") && c.Contains("杀");
		if (e == "杀二尾") return c.Contains("尾") && c.Contains("杀");
		return c.Contains(e);
	}

	/// <summary>类型选错检测：返回提示文本；空=没发现问题。</summary>
	private static string KindMismatch(string kind, SourceResult sr, string html, string want)
	{
		try
		{
			string k = (kind ?? "").Trim();
			if (k.Length == 0) return "";
			string expected = DetectPageKind(html);
			bool chosenInPage = ChosenKindAppearsInPage(k, html);
			// 1) 页面显示的类型和用户选的不一致（但所选类型确实出现在页面上时不算错，避免导航/侧栏里别的类型误报）
			if (!chosenInPage && expected.Length > 0 && !KindCompatible(k, expected))
			{
				return "❌ 类型可能选错了：你选的是「" + k + "」，但页面内容看起来是「" + expected + "」。\n请不要保存；请确认页面实际类型后重新选择（建议选「" + expected + "」）。如果确实要抓「" + k + "」，请告诉我。";
			}
			// 2) 抓到的值明显不像所选类型
			List<StatRow> rows = sr != null && sr.Rows != null ? sr.Rows : new List<StatRow>();
			if (rows.Count == 0) return "";
			StatRow top = rows.OrderByDescending(x => x.Period).FirstOrDefault();
			string v = top != null ? (top.Value ?? "") : "";
			if (v.Length == 0) return "";
			bool hasZodiac = v.IndexOfAny("鼠牛虎兔龙蛇马羊猴鸡狗猪".ToCharArray()) >= 0;
			if (k.Contains("肖"))
			{
				if (!hasZodiac)
					return "❌ 类型可能选错了：你选的是「" + k + "」（要生肖），但抓到的是「" + Shorten(v, 60) + "」，里面没有生肖。" + (expected.Length > 0 ? "页面看起来是「" + expected + "」。" : "") + "\n请不要保存；请重新选择类型。";
			}
			else if (k.Contains("半波"))
			{
				bool hw = v.Contains("红") || v.Contains("蓝") || v.Contains("绿");
				if (!hw)
					return "❌ 类型可能选错了：你选的是「" + k + "」（要半波：红单/蓝双…），但抓到的是「" + Shorten(v, 60) + "」。" + (expected.Length > 0 ? "页面看起来是「" + expected + "」。" : "") + "\n请不要保存；请重新选择类型。";
			}
			else if (k.Contains("尾") && !k.Contains("杀"))
			{
				bool tailLike = v.Contains("尾");
				if (!tailLike)
				{
					string[] toks = v.Split(new[] { ' ', ',', '，', '、' }, StringSplitOptions.RemoveEmptyEntries);
					tailLike = toks.Length > 0;
					foreach (string t in toks) { int n; if (!int.TryParse(t.Trim().TrimEnd('尾'), out n) || n < 0 || n > 9) { tailLike = false; break; } }
				}
				if (!tailLike)
					return "❌ 类型可能选错了：你选的是「" + k + "」（要尾数 0-9），但抓到的是「" + Shorten(v, 60) + "」。" + (expected.Length > 0 ? "页面看起来是「" + expected + "」。" : "") + "\n请不要保存；请重新选择类型。";
			}
			else if ((k.Contains("36码") || k.Contains("三十六码")) && !k.Contains("杀"))
			{
				int nums = Regex.Matches(v, @"\d{1,2}").Count;
				if (nums < 25)
					return "❌ 类型可能选错了：你选的是「" + k + "」（每期要 36 个号码），但每期只抓到 " + nums + " 个号码（" + Shorten(v, 60) + "）。" + (expected.Length > 0 ? "页面看起来是「" + expected + "」。" : "") + "\n请不要保存；请重新选择类型。";
			}
			return "";
		}
		catch { return ""; }
	}

	private ScrapeRule BuildRule(string kind, string name, string itemPattern, string contentPattern, string listPattern, string url)
	{
		string k = string.IsNullOrWhiteSpace(kind) ? "自定义" : kind.Trim();
		ScrapeRule r = ScrapeRuleStore.TemplateFor(k);
		r.Id = "";
		r.Kind = k;
		r.Name = string.IsNullOrWhiteSpace(name) ? ("AI-" + k) : name.Trim();
		r.Url = url;
		r.ItemPattern = (itemPattern ?? "").Trim();
		r.ContentPattern = (contentPattern ?? "").Trim();
		r.ListPattern = (listPattern ?? "").Trim();
		r.Enabled = true;
		return r;
	}

	private async Task<string> GetHtmlToolAsync(JsonObject a, CancellationToken ct)
	{
		try
		{
			if (_html.Length == 0)
			{
				string raw = await FetchHtmlAsync(_url, ct);
				if (string.IsNullOrEmpty(raw)) return "❌ 读取网页失败（空内容）。可以让用户把网页源码粘到抓取页 AI 的「可选：粘贴网页源码」再用，或点「内置浏览器读取」。";
				raw = Regex.Replace(raw, @"<script[\s\S]*?</script>", "", RegexOptions.IgnoreCase);
				raw = Regex.Replace(raw, @"<style[\s\S]*?</style>", "", RegexOptions.IgnoreCase);
				_html = raw;
			}
			string kw = ArgStr(a, "keyword", "").Trim();
			int start = ArgInt(a, "start", 0);
			int max = ArgInt(a, "max", 14000);
			if (max <= 0) max = 14000; if (max > 24000) max = 24000;
			string text = _html;
			if (kw.Length > 0)
			{
				int at = text.IndexOf(kw, StringComparison.OrdinalIgnoreCase);
				if (at < 0) return "网页源码里没找到关键词「" + kw + "」（总长 " + text.Length + " 字符）。可以不带 keyword 看开头，或换关键词。";
				start = Math.Max(0, at - 2500);
				max = Math.Min(14000, Math.Max(max, 7000));
			}
			if (start < 0) start = 0;
			if (start >= text.Length) return "start 超出范围（总长 " + text.Length + " 字符）。";
			int len = Math.Min(max, text.Length - start);
			string part = text.Substring(start, len);
			return "【网页源码】总长 " + text.Length + " 字符，本次返回 [" + start + ".." + (start + len) + "]（已去 script/style）：\n" + part + (start + len < text.Length ? "\n…（还有更多，可传 start 继续看）" : "");
		}
		catch (OperationCanceledException) { throw; }
		catch (Exception ex) { return "❌ 读取网页异常：" + ex.GetType().Name + "：" + ex.Message; }
	}

	/// <summary>把页面里的 iframe 内容也取下来拼进 _presetHtml（最多 4 个）。</summary>
	private async Task AugmentPreviewWithIframesAsync(CancellationToken ct)
	{
		try
		{
			MatchCollection ms = Regex.Matches(_presetHtml, @"<iframe[^>]*?\bsrc\s*=\s*[""']([^""']+)[""']", RegexOptions.IgnoreCase);
			if (ms.Count == 0) return;
			List<string> urls = new List<string>();
			foreach (Match m in ms)
			{
				string src = (m.Groups[1].Value ?? "").Trim();
				if (src.Length == 0 || src.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) || src.StartsWith("about:", StringComparison.OrdinalIgnoreCase)) continue;
				string abs;
				try { abs = new Uri(new Uri(_url), src).ToString(); } catch { abs = src; }
				if (!abs.StartsWith("http", StringComparison.OrdinalIgnoreCase)) continue;
				if (!urls.Contains(abs)) urls.Add(abs);
				if (urls.Count >= 4) break;
			}
			if (urls.Count == 0) return;
			StringBuilder extra = new StringBuilder();
			foreach (string u in urls)
			{
				ct.ThrowIfCancellationRequested();
				string h = await FetchHtmlAsync(u, ct, _presetCookies, _presetHeaders);
				if (string.IsNullOrEmpty(h)) continue;
				h = Regex.Replace(h, @"<script[\s\S]*?</script>", "", RegexOptions.IgnoreCase);
				h = Regex.Replace(h, @"<style[\s\S]*?</style>", "", RegexOptions.IgnoreCase);
				extra.Append("\n<!-- iframe src=").Append(u).Append(" -->\n").Append(h).Append("\n");
			}
			if (extra.Length > 0) _presetHtml = _presetHtml + extra.ToString();
		}
		catch (OperationCanceledException) { throw; }
		catch { }
	}

	private static async Task<string> FetchHtmlAsync(string url, CancellationToken ct, string cookies = null, string headers = null)
	{
		using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, url);
		req.Headers.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Mobile/15E148 Safari/604.1");
		req.Headers.TryAddWithoutValidation("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,*/*;q=0.8");
		req.Headers.TryAddWithoutValidation("Accept-Language", "zh-CN,zh;q=0.9");
		try { if (!string.IsNullOrEmpty(cookies)) req.Headers.TryAddWithoutValidation("Cookie", cookies); } catch { }
		try
		{
			if (!string.IsNullOrEmpty(headers))
			{
				foreach (string line in headers.Replace("\r", "").Split('\n'))
				{
					int c = line.IndexOf(':');
					if (c > 0) req.Headers.TryAddWithoutValidation(line.Substring(0, c).Trim(), line.Substring(c + 1).Trim());
				}
			}
		}
		catch { }
		using HttpResponseMessage resp = await Http.SendAsync(req, ct);
		if (!resp.IsSuccessStatusCode) return "";
		byte[] bytes = await resp.Content.ReadAsByteArrayAsync(ct);
		string encName = resp.Content.Headers.ContentType != null ? (resp.Content.Headers.ContentType.CharSet ?? "") : "";
		string html = "";
		try
		{
			if (encName.IndexOf("gb", StringComparison.OrdinalIgnoreCase) >= 0) html = Encoding.GetEncoding("GB18030").GetString(bytes);
		}
		catch { }
		if (string.IsNullOrEmpty(html))
		{
			try { html = new UTF8Encoding(false).GetString(bytes); } catch { html = ""; }
			// UTF-8 解出乱码但实际是 GBK 的页面：含 <meta charset=gb 时改用 GB18030
			if (html.Length > 0 && (html.Contains("charset=gb", StringComparison.OrdinalIgnoreCase) || html.Contains("charset=\"gb", StringComparison.OrdinalIgnoreCase)))
			{
				try { html = Encoding.GetEncoding("GB18030").GetString(bytes); } catch { }
			}
		}
		return html ?? "";
	}

	private static string ListSourcesText()
	{
		try
		{
			List<ScrapeRuleStore.ScrapeRuleInfo> infos = ScrapeRuleStore.Infos();
			if (infos.Count == 0) return "还没有抓取源。";
			StringBuilder sb = new StringBuilder();
			foreach (var info in infos)
			{
				ScrapeRule r = info.Rule; if (r == null) continue;
				string flags = (info.IsBuiltin ? (info.IsModified ? "已改" : "内置") : "自建") + (info.IsDisabled ? "·已禁用" : "");
				sb.AppendLine("- [" + flags + "] " + (string.IsNullOrEmpty(r.Name) ? r.SourceName : r.Name) + "（Id " + r.Id + "，类型 " + r.Kind + "）" + r.Url);
			}
			return TrimText(sb.ToString(), 5000);
		}
		catch (Exception ex) { return "读取抓取源失败：" + ex.Message; }
	}

	public static ScrapeRuleStore.ScrapeRuleInfo FindSourceInfo(string key, string kind = null)
	{
		try
		{
			string k = (key ?? "").Trim();
			if (k.Length == 0) return null;
			string wantKind = (kind ?? "").Trim();
			List<ScrapeRuleStore.ScrapeRuleInfo> infos = ScrapeRuleStore.Infos();
			var hit = infos.FirstOrDefault(x => x.Rule != null && string.Equals(x.Rule.Id ?? "", k, StringComparison.OrdinalIgnoreCase));
			if (hit != null) return hit;
			hit = infos.FirstOrDefault(x => x.Rule != null && string.Equals(((x.Rule.Name ?? x.Rule.SourceName) ?? "").Trim(), k, StringComparison.OrdinalIgnoreCase));
			if (hit != null) return hit;
			hit = infos.FirstOrDefault(x => x.Rule != null && ((x.Rule.Name ?? x.Rule.SourceName) ?? "").IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);
			if (hit != null) return hit;
			hit = infos.FirstOrDefault(x => x.Rule != null && string.Equals((x.Rule.Url ?? "").Trim(), k, StringComparison.OrdinalIgnoreCase)
				&& (wantKind.Length == 0 || string.Equals((x.Rule.Kind ?? "").Trim(), wantKind, StringComparison.OrdinalIgnoreCase)));
			if (hit != null) return hit;
			// 网址归一化匹配：&t=1 / &t=2、http/https、末尾斜杠、query 顺序不同都算同一个页面
			string nk = ScrapeRuleStore.NormUrl(k);
			if (nk.Length > 0)
				hit = infos.FirstOrDefault(x => x.Rule != null && ScrapeRuleStore.NormUrl(x.Rule.Url) == nk
					&& (wantKind.Length == 0 || string.Equals((x.Rule.Kind ?? "").Trim(), wantKind, StringComparison.OrdinalIgnoreCase)));
			return hit;
		}
		catch { return null; }
	}

	private async Task<(JsonObject msg, string error)> ChatAsync(CancellationToken ct)
	{
		string error = "";
		try
		{
			string model = ScrapeRuleAi.Model;
			if (model.IndexOf("reasoner", StringComparison.OrdinalIgnoreCase) >= 0) model = "deepseek-chat";
			JsonObject payload = new JsonObject
			{
				["model"] = model,
				["messages"] = new JsonArray(_messages.Select(m => (JsonNode)m.DeepClone()).ToArray()),
				["tools"] = Tools(),
				["tool_choice"] = "auto",
				["stream"] = false,
				["temperature"] = 0.2
			};
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, ScrapeRuleAi.BaseUrl.TrimEnd('/') + "/chat/completions");
			req.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", ScrapeRuleAi.ApiKey);
			req.Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
			using HttpResponseMessage resp = await Http.SendAsync(req, ct);
			string body = await resp.Content.ReadAsStringAsync(ct);
			if (!resp.IsSuccessStatusCode)
			{
				if ((int)resp.StatusCode == 402) error = "AI 接口 402：账户额度不足，请到 DeepSeek 充值后再试。";
				else if ((int)resp.StatusCode == 401) error = "AI 接口 401：API Key 无效，请到 AI 页面重新填写。";
				else error = "AI 接口返回 " + (int)resp.StatusCode + "：" + TrimText(body, 400);
				return (null, error);
			}
			JsonNode root = JsonNode.Parse(body);
			JsonNode msg = root?["choices"]?[0]?["message"];
			if (msg == null) { error = "AI 返回解析失败：" + TrimText(body, 300); return (null, error); }
			return (msg as JsonObject, "");
		}
		catch (OperationCanceledException) { throw; }
		catch (Exception ex) { error = "AI 请求异常：" + ex.GetType().Name + "：" + ex.Message; return (null, error); }
	}

	private static string ToolLabel(string name)
	{
		if (name == "get_html") return "看网页源码";
		if (name == "test_rule") return "真跑测试规则";
		if (name == "save_rule") return "测试并保存抓取源";
		if (name == "list_sources") return "查看现有抓取源";
		return name;
	}

	private static string ArgStr(JsonObject a, string key, string def)
	{
		try
		{
			if (a != null && a.TryGetPropertyValue(key, out JsonNode n) && n != null)
			{
				if (n is JsonValue v && v.TryGetValue<string>(out string s)) return s ?? def;
			}
		}
		catch { }
		return def ?? "";
	}

	private static int ArgInt(JsonObject a, string key, int def)
	{
		try
		{
			if (a != null && a.TryGetPropertyValue(key, out JsonNode n) && n != null)
			{
				int i;
				if (n is JsonValue v && v.TryGetValue<int>(out i)) return i;
				double d;
				if (n is JsonValue v2 && v2.TryGetValue<double>(out d)) return (int)d;
				string s = n.ToString();
				if (int.TryParse(s, out i)) return i;
			}
		}
		catch { }
		return def;
	}

	private static string TrimText(string s, int max)
	{
		if (string.IsNullOrEmpty(s)) return "";
		return s.Length <= max ? s : s.Substring(0, max) + "…";
	}

	private static string Shorten(string s, int max)
	{
		s = s ?? "";
		return s.Length <= max ? s : s.Substring(0, max) + "…";
	}
}