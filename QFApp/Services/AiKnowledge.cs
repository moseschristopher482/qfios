using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>
/// AI 助手的「本领域知识 + 当前上下文 + 本机指令调用」三件套。
///
/// 为什么单独放这里：提示词要能改、要能被自检/控制台台架直接跑，
/// 就不能写在 MAUI 页面里（Pages 在电脑版 XBXY 不参与编译，Services 才编）。
///
/// 三块：
///   Prompt()      系统提示词（领域说明 + nq 精要），控制在 1200 字以内，条目式。
///   ContextJson() 每次请求附带的 App 实时上下文（页面/方案/期次/最近结果/最新开奖/nq）。
///   ParseRun()/ExecuteAsync()  解析回复里的 &lt;&lt;RUN&gt;&gt;{…}&lt;&lt;/RUN&gt;&gt; 并在本机执行，结果回传给模型。
///
/// OTA（见 <see cref="AiConfig"/>）：系统提示词、抓取提示词、关键词表、op 白名单
/// 四处都「配置有则用配置、无则用内置默认」，换提示词不用重新打包。
///
/// 只读现有对象：DrawStore / DrawRepo / XyFuncRegistry（窗口1 查询）/ FormulaOutput，
/// 不新写任何算法。
/// </summary>
public static class AiKnowledge
{
	/// <summary>内置系统提示词上限（字）。超过就不许上线：宁短不长的目的就是让模型真的读得进去。</summary>
	public const int MaxPromptChars = 1200;

	// ------------------------------------------------------------------ 系统提示词

	private const string DomainPart =
		"【App】AI数据大师：彩票数据分析工具（多彩种，当前彩种见下方【当前彩种】），自带开奖库、公式库、.fan 方案。\n" +
		"【8 个窗口】1公式查询 2公式验证 3批量计算 4号码统计 5结果综合 6分组功能 7方案运算 8随机公式。\n" +
		"【术语】\n" +
		"· 期次：基准期=已开出的最新一期，目标期=下一期（真正要算的那期）。\n" +
		"· 公式项数 1..36；公式级别一级到二十三级，每级设“连对N期/连错N期”的连续命中要求。\n" +
		"· 属性类：内置 25 类（单特/合尾/生肖/肖位/尾数/码段等）+368 条自定属性。\n" +
		"· 参数池：11 类共 81 个，默认 6 类 48 个；公式按“选中参数+项数”组合枚举。\n" +
		"· 分组功能：均分(组数)/分配(每条)、定位提取，输出〖N次〗:码1,码2,…。\n" +
		"· 提取约定 15 种：不提取、取结果综合、取百分比综合、取最低位、取最高位、取两头、取非最低位、取非最高位、取非两头、取定位、取绝对定位、最低/最高位只一项、取次数、直送数据中心。\n" +
		"· 方案 .fan = 步骤树(每步=窗口+功能+参数)+窗口设置+参数表；步骤顺序执行，上一步结果给下一步。\n" +
		"· 抓取：一肖取澳门 am1x「①肖中特」，七尾取澳门 923/822/647 的「七尾」专栏，按正则取期号+值。\n" +
		"【期号口径】基准期=最新已开奖期，目标期=基准期+1；FALS 后面是期次位置，不是期号。\n";

	private const string NqPart =
		"【nq/FL 管道脚本】一行一条：指令名(参数1※参数2)，※是全角乘号；上一行输出=下一行输入；$名=指令(…) 存结果，${名} 取值，$名 作名参数；# 注释。\n" +
		"常用：载入开奖数据()；预测下一期(模型※方向※Top-N※目标期)，模型=逻辑回归/马尔可夫链/朴素贝叶斯/时间序列/神经网络；数据统计_号码统计(方向※显示码次※分属性※平均次)；数据统计_提取前N行后N行(前※后)；数据暂存(名※追加)、取出暂存数据(名)、清空所有暂存数据()；开奖(N)；方案列表/方案结果(方案名)/逍遥方案计算(方案名※期数※方向)。\n" +
		"例（真实样本）：清空所有暂存数据() → 预测下一期(逻辑回归※全部※20) → 数据统计_号码统计(8※1※0※1) → 数据暂存(我的数据※追加)。\n" +
		"本机 nq 引擎只认这些，其它报“未实现”。贴来脚本要按 nq 语法逐行解释，别当自然语言猜。\n";

	private const string RunPart =
		"【本机执行】要真实号码/命中条数时，单独输出一行 <<RUN>>{\"op\":\"latest\"}<</RUN>> 或 <<RUN>>{\"op\":\"query\",\"window\":1,\"formulas\":\"[L肖位类]……\",\"terms\":10}<</RUN>>；App 在本机算完回给你再总结。\n";

	private const string RulePart =
		"【回答要求】先判断问哪个窗口/哪一步，不确定反问一句；给“哪个窗口、点哪个控件、填什么”；结论先说，不编数字。";

	/// <summary>内置系统提示词（领域 + nq + 指令协议 + 回答要求）：远端/本地配置都没有时用它兜底。</summary>
	public static string BuiltinPrompt()
	{
		return DomainPart + NqPart + RunPart + RulePart;
	}

	/// <summary>
	/// 完整系统提示词：<c>XY\AI配置.json</c> 的 systemPrompt 有就用它，
	/// 没有（或那份配置非法）就用内置 <see cref="BuiltinPrompt"/>。
	/// 配置是启动/「⟳ 更新 AI 配置」时下载的，换版本不用重新打包。
	/// </summary>
	public static string Prompt()
	{
		string p = AiConfig.SystemPromptOr(BuiltinPrompt());
		// 用户要求：AI 窗口也接上主页选中的彩种 —— 每次请求都把当前彩种写进系统提示词
		try
		{
			QFApp.Services.DrawType t = QFApp.Services.DrawRepo.Cur;
			if (t != null && !string.IsNullOrEmpty(t.Name))
			{
				p += "\n【当前彩种】" + t.Name + "（开奖记录、期号、预测期号、方案/统计都以这个彩种为准；用户问别的彩种时，提醒他回首页切换彩种）。";
				if (t.IsSsc)
					p += "\n【玩法口径】当前是时时彩（CC5分彩）：每期 5 个 0~9 数字（万/千/百/十/个位），没有特码、生肖、波色、49 码。预测请按 5 个位置分别给 0~9 候选，或和值/大小单双/跨度等；不要套用六合彩术语，也不要用 nq 的「预测下一期」（那是六合彩模型）。";
				else if (t.IsKl8 || t.Name.Contains("快乐8"))
					p += "\n【玩法口径】当前是快乐8类：每期 20 个号码（01~80），没有特码/生肖；预测按 20 码走势给候选。";
				else
					p += "\n【玩法口径】当前是六合彩（7 个号码：6 平码 + 1 特码，01~49）；预测可给特码、生肖、尾数、波色、平特等。";
				p += "\n【预测做法】用户要预测时：只读【当前彩种】的最近开奖（用上下文里的「最近开奖」或 draw_data），基于真实走势给候选+简短理由；不要混用其它彩种；不要承诺必中。";
			}
		}
		catch { }
		return p;
	}

	/// <summary>提示词字数（自检/台架用；中文按字符数）。</summary>
	public static int PromptLength { get { return Prompt().Length; } }

	// ------------------------------------------------------------------ 抓取提示词（AI 抓数据）

	/// <summary>内置抓取提示词：让模型「只输出一个 JSON 规则」的那两行。</summary>
	public const string BuiltinGrabPrompt =
		"【任务】按下面这个网页的内容，给出一条能抓到「用户要抓的东西」的规则。\n" +
		"只输出一个 JSON 对象，不要解释，不要 markdown。\n";

	/// <summary>抓取提示词：配置有 grabPrompt 就用它，没有就用内置那份。</summary>
	public static string GrabPrompt()
	{
		return AiConfig.GrabPromptOr(BuiltinGrabPrompt);
	}

	// ------------------------------------------------------------------ 关键词表 / op 白名单

	/// <summary>内置关键词表：本领域里最常被问到的词（配置改用远端那份）。</summary>
	private static readonly string[] BuiltinKeywords = { "数据中心", "定位", "同位", "公式", "期次", "抓取", "nq" };

	/// <summary>内置 op 白名单：本机 &lt;&lt;RUN&gt;&gt; 只认这两个。</summary>
	private static readonly string[] BuiltinOps = { "latest", "query" };

	/// <summary>关键词表（配置有就用配置的，没有就用内置默认）。</summary>
	public static List<string> Keywords()
	{
		return AiConfig.KeywordsOr(BuiltinKeywords);
	}

	/// <summary>op 白名单（配置有就用配置的，没有就用内置默认）——统一小写，配置里写 QUERY 也认。</summary>
	public static List<string> Ops()
	{
		List<string> src = AiConfig.OpsOr(BuiltinOps);
		List<string> list = new List<string>(src.Count);
		foreach (string s in src)
		{
			string t = (s ?? "").Trim().ToLowerInvariant();
			if (t.Length > 0) list.Add(t);
		}
		return list;
	}

	/// <summary>这个 op 在不在白名单里。</summary>
	public static bool OpAllowed(string op)
	{
		string o = (op ?? "").Trim().ToLowerInvariant();
		if (o.Length == 0) return false;
		foreach (string k in Ops())
		{
			if (string.Equals(k, o, StringComparison.Ordinal)) return true;
		}
		return false;
	}

	/// <summary>问题里命中了哪些关键词（命中为空表示不像本领域的问题）。</summary>
	public static List<string> KeywordHit(string text)
	{
		List<string> hit = new List<string>();
		if (string.IsNullOrEmpty(text)) return hit;
		string q = text.Trim().ToLowerInvariant();
		foreach (string k in Keywords())
		{
			if (string.IsNullOrEmpty(k)) continue;
			if (q.IndexOf(k.ToLowerInvariant(), StringComparison.Ordinal) >= 0) hit.Add(k);
		}
		return hit;
	}

	// ------------------------------------------------------------------ 当前上下文

	/// <summary>一次请求附带的 App 实时上下文。取不到的字段一律 null（JSON 里就是 null）。</summary>
	public sealed class ContextInfo
	{
		/// <summary>当前页面（如「窗口7 方案运算」）。</summary>
		public string Page;
		/// <summary>当前方案（.fan 的文件名，不带扩展名）。</summary>
		public string Plan;
		/// <summary>基准期，如「2026-338」。</summary>
		public string BasePeriod;
		/// <summary>目标期，如「2026-339」。</summary>
		public string TargetPeriod;
		/// <summary>最近一次结果文本的前 N 行。</summary>
		public string RecentResult;
		/// <summary>开奖库最新一期，如「338期 02 22 19 09 46 40 特42」。</summary>
		public string LatestDraw;
		/// <summary>当前彩种最近 N 期开奖（预测用；日期 期号 号码）。</summary>
		public string RecentDraws;
		/// <summary>当前（或最近执行过的）nq 脚本前 30 行。</summary>
		public string NqScript;
		/// <summary>最近一次 nq 执行结果摘要。</summary>
		public string NqResult;
		/// <summary>当前彩种名（辅助字段）。</summary>
		public string DrawType;
	}

	private static readonly JsonSerializerOptions JsonOpts = new JsonSerializerOptions
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
		WriteIndented = false
	};

	private static void Put(JsonObject o, string key, string value)
	{
		o[key] = string.IsNullOrEmpty(value) ? null : JsonValue.Create(value);
	}

	/// <summary>把上下文拼成一行 JSON（键序固定，中文不转义）。空值就是 null。</summary>
	public static string ContextJson(ContextInfo c)
	{
		JsonObject o = new JsonObject();
		Put(o, "当前页面", c != null ? c.Page : null);
		Put(o, "当前方案", c != null ? c.Plan : null);
		Put(o, "基准期", c != null ? c.BasePeriod : null);
		Put(o, "目标期", c != null ? c.TargetPeriod : null);
		Put(o, "最近结果摘要", c != null ? c.RecentResult : null);
		Put(o, "开奖库最新", c != null ? c.LatestDraw : null);
		Put(o, "最近开奖", c != null ? c.RecentDraws : null);
		Put(o, "当前nq脚本", c != null ? c.NqScript : null);
		Put(o, "最近nq结果", c != null ? c.NqResult : null);
		Put(o, "彩种", c != null ? c.DrawType : null);
		return o.ToJsonString(JsonOpts);
	}

	/// <summary>上下文并入消息用的 system 段（单独一条，不写进对话历史）。</summary>
	public static string ContextMessage(ContextInfo c)
	{
		return "【当前上下文】App 实时数据（null = 本机没有；回答时直接用，不要让用户再贴一遍）：\n"
			+ ContextJson(c);
	}

	// ------------------------------------------------------------------ nq 脚本记录（页面执行后回写，供下一次上下文注入）

	/// <summary>最近一次执行/贴入的 nq 脚本（只留前 30 行，防提示词过长）。</summary>
	public static string LastNqScript = "";
	/// <summary>最近一次 nq 执行结果摘要。</summary>
	public static string LastNqResult = "";

	/// <summary>记录一次 nq 执行：脚本取前 30 行，结果截断到 800 字。</summary>
	public static void NoteNq(string script, string result)
	{
		try
		{
			LastNqScript = Head(script, 30, 1200);
			LastNqResult = result == null ? "" : (result.Length <= 800 ? result : result.Substring(0, 800) + "…");
		}
		catch
		{
		}
	}

	// ------------------------------------------------------------------ <<RUN>> 协议

	/// <summary>一条本机指令。</summary>
	public sealed class RunCmd
	{
		public string Op = "";
		public JsonObject Args;
		/// <summary>原始 JSON（回传给模型时原样展示，方便它对齐）。</summary>
		public string Raw = "";
	}

	/// <summary>最多认几条：多了说明模型在乱喷，只执行前 3 条。</summary>
	private const int MaxRuns = 3;

	/// <summary>从模型回复里抽出 &lt;&lt;RUN&gt;&gt;{json}&lt;&lt;/RUN&gt;&gt; 块。</summary>
	public static List<RunCmd> ParseRun(string reply)
	{
		List<RunCmd> list = new List<RunCmd>();
		if (string.IsNullOrEmpty(reply)) return list;
		foreach (Match m in Regex.Matches(reply, "<<RUN>>([\\s\\S]*?)<</RUN>>", RegexOptions.IgnoreCase))
		{
			string body = (m.Groups[1].Value ?? "").Trim();
			if (body.Length == 0) continue;
			try
			{
				JsonNode node = JsonNode.Parse(body);
				JsonObject o = node as JsonObject;
				if (o == null) continue;
				RunCmd c = new RunCmd
				{
					Op = (o["op"]?.GetValue<string>() ?? "").Trim().ToLowerInvariant(),
					Args = o,
					Raw = body
				};
				if (c.Op.Length == 0) continue;
				list.Add(c);
				if (list.Count >= MaxRuns) break;
			}
			catch
			{
				// 不是合法 JSON：当作没写，别把原始控制标记回给用户
			}
		}
		return list;
	}

	/// <summary>去掉控制标记后的回复（给用户看的版本）。</summary>
	public static string StripRun(string reply)
	{
		if (string.IsNullOrEmpty(reply)) return "";
		string s = Regex.Replace(reply, "<<RUN>>[\\s\\S]*?<</RUN>>", "", RegexOptions.IgnoreCase);
		return Regex.Replace(s, "\\n{3,}", "\n\n").Trim();
	}

	/// <summary>
	/// 执行一条本机指令。op 白名单来自 <see cref="Ops"/>（配置可改）；
	/// 白名单里但本机没实现的 op 会说「未实现」，白名单外的直接拒绝。
	/// </summary>
	public static async Task<string> ExecuteAsync(RunCmd cmd)
	{
		if (cmd == null) return "空指令";
		try
		{
			string op = (cmd.Op ?? "").Trim().ToLowerInvariant();
			if (!OpAllowed(op))
				return "不支持的 op：" + cmd.Op + "（当前白名单：" + string.Join(" / ", Ops().ToArray()) + "）";
			if (op == "latest") return await LatestAsync();
			if (op == "query") return await QueryAsync(cmd.Args);
			return "op=" + op + " 在白名单里，但本机还没有实现（只实现了 latest / query）。";
		}
		catch (Exception ex)
		{
			return "本机执行失败：" + ex.Message;
		}
	}

	/// <summary>回传给模型的一段文本（附在对话里让它总结）。</summary>
	public static string RunResultText(List<RunCmd> cmds, List<string> results)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("【RUN 结果】以下是 App 在本机刚算出来的真实数据，请据此回答（不要再说拿不到数据）：\n");
		for (int i = 0; i < cmds.Count && i < results.Count; i++)
		{
			sb.Append("· op=").Append(cmds[i].Op).Append(' ').Append(cmds[i].Raw).Append('\n');
			sb.Append(results[i]).Append('\n');
		}
		return sb.ToString().TrimEnd();
	}

	// ------------------------------------------------------------------ op: latest

	/// <summary>最新一期开奖（期号口径与 App 一致：年份-期号）。</summary>
	private static async Task<string> LatestAsync()
	{
		await EnsureRowsAsync();
		Draw d = DrawStore.Latest(DrawStore.Rows);
		if (d == null) return "开奖库为空（要先在首页更新开奖数据）。";
		string year = YearOf(d);
		string qi = PeriodOf(d);
		string next = TargetPeriodOf(d);
		StringBuilder sb = new StringBuilder();
		sb.Append("开奖库最新：").Append(qi).Append("期 ");
		sb.Append(BallsText(d));
		sb.Append("（开奖日期 ").Append(d.Date).Append("）\n");
		sb.Append("共 ").Append(DrawStore.Rows.Count).Append(" 期；基准期=").Append(qi)
		  .Append("，目标期=").Append(next).Append('。');
		return sb.ToString();
	}

	/// <summary>「31 10 19 09 45 39 特01」这种写法（前 6 个平码 + 特码）。</summary>
	public static string BallsText(Draw d)
	{
		if (d == null) return "";
		int n = d.BallCount > 0 && d.BallCount <= d.Balls.Length ? d.BallCount : 7;
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < n; i++)
		{
			// 只有六合彩（7 个球）第 7 个才叫特码；CC5分彩（5 个数字）没有特码，快乐8（20 个）也没有
			if (n == 7 && i == 6) sb.Append("特");
			sb.Append(d.Balls[i].ToString("00"));
			if (i < n - 1) sb.Append(' ');
		}
		return sb.ToString().TrimEnd();
	}

	/// <summary>「2026-338」这种期号口径（年份 + 期号；跨年按记录日期算）。</summary>
	public static string PeriodOf(Draw d)
	{
		if (d == null) return null;
		string year = YearOf(d);
		return (year.Length > 0 ? year + "-" : "") + DrawText.Period(d);
	}

	/// <summary>目标期 = 基准期 + 1（跨年进位：366 期之后是下一年 001）。</summary>
	public static string TargetPeriodOf(Draw d)
	{
		if (d == null) return null;
		int y;
		int.TryParse(YearOf(d), out y);
		// 5 分钟彩种（澳门5分/CC5/宾果/CC六合）按各彩种自己口径算下一期：期号显示 12 位/9 位/8 位，不能直接 +1
		try
		{
			QFApp.Services.DrawType dt = QFApp.Services.DrawRepo.Cur;
			if (dt != null && dt.IsCcPw)
			{
				string np = QFApp.Services.DrawText.NextPeriod(d);
				if (!string.IsNullOrEmpty(np)) return (y > 1900 ? y + "-" : "") + np;
			}
		}
		catch { }
		int p = d.Period + 1;
		if (p > 366 && y > 1900)
		{
			y += 1;
			p = 1;
		}
		return y > 1900 ? y + "-" + p.ToString("000") : p.ToString("000");
	}

	private static string YearOf(Draw d)
	{
		try
		{
			if (d != null && !string.IsNullOrEmpty(d.Date) && d.Date.Length >= 4)
			{
				int y;
				if (int.TryParse(d.Date.Substring(0, 4), out y) && y > 1900) return y.ToString();
			}
		}
		catch
		{
		}
		return "";
	}

	// ------------------------------------------------------------------ op: query（窗口1 查询）

	/// <summary>
	/// 窗口1「查询」：把模型给的公式丢给现有查询接口，回报命中条数 + 前几条公式。
	/// 参数：window(=1) / formulas(一行一条) / terms(分析期数，默认10) / dir / left / right。
	/// </summary>
	private static async Task<string> QueryAsync(JsonObject args)
	{
		int window = ArgInt(args, "window", 1);
		if (window != 1) return "op=query 目前只支持 window=1（窗口1 公式查询）；其它窗口请提示用户自己去对应窗口操作。";
		string formulas = ArgStr(args, "formulas");
		if (string.IsNullOrWhiteSpace(formulas)) return "query 缺少 formulas（要查的公式，一行一条，如 [L肖位类]平码三+平码二+00）。";
		int terms = ArgInt(args, "terms", 10);
		if (terms < 1) terms = 1;
		if (terms > 60) terms = 60;
		int left = ArgInt(args, "left", 10);
		int right = ArgInt(args, "right", 0);
		if (left < 0) left = 0;
		if (right < 0) right = 0;
		int dir = DirOf(ArgStr(args, "dir"));

		await EnsureRowsAsync();
		List<XyVerify.Row> rows = new List<XyVerify.Row>();
		foreach (Draw d in DrawStore.Rows)
		{
			// 年/月/日都从开奖日期取：只填年份的话，带「开奖月/开奖日」项的公式会按 1/1 算
			rows.Add(XyVerify.FromDraw(d));
		}
		if (rows.Count == 0) return "开奖数据为空，先在首页更新开奖数据。";

		XyFuncContext ctx = new XyFuncContext
		{
			Input = formulas,
			Rows = rows,
			EndIndex = rows.Count - 1,
			Terms = terms,
			Dir = dir,
			Left = left,
			Right = right,
			ParamAText = "AI 查询"
		};
		string outp = await XyFuncRegistry.RunOffThreadAsync("查询", ctx, 180000) ?? "";

		// 命中条数：历史分析会按期分块，取最后一块（= 最新一期）的数字
		int hit = -1;
		foreach (Match m in Regex.Matches(outp, "共找到符合条件的公式\\s*(\\d+)\\s*条"))
		{
			int v;
			if (int.TryParse(m.Groups[1].Value, out v)) hit = v;
		}
		List<string> lines = FormulaOutput.ExtractFormulaLines(outp);
		if (hit < 0) hit = lines.Count;

		Draw latest = DrawStore.Latest(DrawStore.Rows);
		StringBuilder sb = new StringBuilder();
		sb.Append("窗口1 公式查询：基准期=").Append(PeriodOf(latest) ?? "?");
		sb.Append("，目标期=").Append(TargetPeriodOf(latest) ?? "?");
		sb.Append("，分析 ").Append(terms).Append(" 期，方向 ").Append(DirName(dir)).Append('\n');
		sb.Append("命中公式 ").Append(hit).Append(" 条");
		if (hit > 0 && lines.Count > 0)
		{
			sb.Append("；前 ").Append(Math.Min(lines.Count, 8)).Append(" 条：\n");
			for (int i = 0; i < lines.Count && i < 8; i++) sb.Append("  ").Append(lines[i]).Append('\n');
			if (lines.Count > 8) sb.Append("  ……共 ").Append(lines.Count).Append(" 条清单，只列前 8 条\n");
		}
		else
		{
			sb.Append("；一条都没有（本次没有符合条件的公式）。\n");
		}
		string cond = ConditionText(outp);
		if (cond.Length > 0) sb.Append("查询条件：").Append(cond).Append('\n');
		return Trunc(sb.ToString().TrimEnd(), 1800);
	}

	private static int ArgInt(JsonObject o, string key, int def)
	{
		try
		{
			JsonNode n = o != null ? o[key] : null;
			if (n == null) return def;
			int v;
			if (int.TryParse(n.ToString(), out v)) return v;
		}
		catch
		{
		}
		return def;
	}

	private static string ArgStr(JsonObject o, string key)
	{
		try
		{
			JsonNode n = o != null ? o[key] : null;
			return n == null ? "" : (n.ToString() ?? "");
		}
		catch
		{
			return "";
		}
	}

	/// <summary>方向文字 → 参数（0..5 平码一~六，6 特别号，7 纯平码，8 平特码）。</summary>
	private static int DirOf(string s)
	{
		if (string.IsNullOrEmpty(s)) return 6;
		if (s.Contains("平特")) return 8;
		if (s.Contains("纯平")) return 7;
		string[] cn = { "平码一", "平码二", "平码三", "平码四", "平码五", "平码六" };
		for (int i = 0; i < cn.Length; i++) if (s.Contains(cn[i])) return i;
		if (s.Contains("平")) return 7;
		return 6;
	}

	private static string DirName(int dir)
	{
		string[] cn = { "平码一", "平码二", "平码三", "平码四", "平码五", "平码六" };
		if (dir >= 0 && dir < cn.Length) return cn[dir];
		if (dir == 7) return "纯平码";
		if (dir == 8) return "平特码";
		return "特别号";
	}

	/// <summary>「本次查询条件」下面那行（出错排查要看条件，不是只看公式）。历史分析是旧→新分块，取最后一块。</summary>
	private static string ConditionText(string outp)
	{
		if (string.IsNullOrEmpty(outp)) return "";
		int i = outp.LastIndexOf("本次查询条件", StringComparison.Ordinal);
		if (i < 0) i = outp.LastIndexOf("本次区域查询", StringComparison.Ordinal);
		if (i < 0) i = outp.LastIndexOf("本次球模查询", StringComparison.Ordinal);
		if (i < 0) return "";
		int nl = outp.IndexOf('\n', i);
		if (nl < 0) return "";
		int end = outp.IndexOf('\n', nl + 1);
		if (end < 0) end = Math.Min(outp.Length, nl + 200);
		string s = outp.Substring(nl + 1, Math.Max(0, end - nl - 1)).Replace("\r", "").Trim();
		return s.Length > 200 ? s.Substring(0, 200) + "…" : s;
	}

	// ------------------------------------------------------------------ 公共小工具

	/// <summary>按当前彩种装载开奖数据（参照 AiPage 原有工具的做法，切过彩种也不会读到旧数据）。</summary>
	private static async Task EnsureRowsAsync()
	{
		if (DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
		else await DrawStore.LoadAsync(false);
	}

	private static string Trunc(string s, int max)
	{
		if (string.IsNullOrEmpty(s)) return "";
		return s.Length <= max ? s : s.Substring(0, max) + "\n…（已截断）";
	}

	/// <summary>取前 n 行（不做别的处理），上限 max 字。</summary>
	public static string Head(string text, int lines, int max)
	{
		if (string.IsNullOrEmpty(text)) return "";
		string[] all = text.Replace("\r", "").Split('\n');
		StringBuilder sb = new StringBuilder();
		int n = 0;
		foreach (string ln in all)
		{
			if (n >= lines) break;
			if (ln.Trim().Length == 0 && n == 0) continue;
			sb.Append(ln).Append('\n');
			n++;
		}
		string s = sb.ToString().TrimEnd();
		return s.Length <= max ? s : s.Substring(0, max) + "…";
	}

	// ------------------------------------------------------------------ 供页面取上下文的只读小工具

	/// <summary>结果目录里最近改动的那个 .txt（方案结果落盘就是这里）。</summary>
	public static string NewestResultFile(out string planName)
	{
		planName = null;
		try
		{
			string dir = XyDirs.ResultDir;
			if (!Directory.Exists(dir)) return null;
			string best = null;
			DateTime bestTime = DateTime.MinValue;
			foreach (string f in Directory.GetFiles(dir, "*.txt", SearchOption.AllDirectories))
			{
				DateTime t;
				try { t = File.GetLastWriteTime(f); } catch { continue; }
				if (best == null || t > bestTime) { best = f; bestTime = t; }
			}
			if (best != null) planName = Path.GetFileNameWithoutExtension(best);
			return best;
		}
		catch
		{
			return null;
		}
	}

	/// <summary>读一个文本文件的前 n 行（读不到返回 null）。</summary>
	public static string ReadHead(string path, int lines, int max)
	{
		if (string.IsNullOrEmpty(path)) return null;
		try
		{
			if (!File.Exists(path)) return null;
			using StreamReader sr = new StreamReader(path, Encoding.UTF8, true);
			StringBuilder sb = new StringBuilder();
			int n = 0;
			while (!sr.EndOfStream && n < lines && sb.Length < max)
			{
				string ln = sr.ReadLine() ?? "";
				sb.Append(ln).Append('\n');
				if (ln.Trim().Length > 0) n++;
			}
			return Trunc(sb.ToString().TrimEnd(), max);
		}
		catch
		{
			return null;
		}
	}
}
