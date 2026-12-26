using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace QFApp.Services;

/// <summary>
/// 抓取规则（脚本化）：一条规则描述「抓哪个站、怎么找链接、怎么取条目、遇到什么停、怎么统计」。
/// 内置规则在代码里；用户覆盖/新增存在 XY\抓取源.json（见 ScrapeRuleStore），可增删改，不用改代码。
///
/// 多源统计用的字段（类型 Kind 可以是任意文本，不再限定一肖/七尾）：
///   Kind            = 自由文本（"一肖" / "七尾" / "自定义-文字"）；空 = 旧规则，不进多源统计的「来源」列表。
///   ListPattern     列表页取条目链接：推荐命名组 url/title/period；兼容老写法「第 1 组 href、第 2 组标题」。
///                   空 = Url 本身就是一个内容页（不再点详情）。
///   ItemPattern     该源的取值正则（按行匹配）：万能写法用命名组 value（任意号码/文字/一串数字），
///                   内置一肖用 zodiac、七尾用 tails；可选命名组 period（行内没有期号时用上一行的期号）。
///   ContentPattern  可选：先从 HTML 里切出正文（第 1 组），避免标题/导航里的字被误判。
///   Marker          「有标记但解析失败」判定用的关键词，多个用 | 分隔；空则按 Kind 给默认值。
/// </summary>
public sealed class ScrapeRule
{
	/// <summary>「抓取当前页」选择类型时默认完整列出的标准类型（还会并入现有抓取源里自定义的类型）。</summary>
	public static readonly string[] StandardKinds =
	{
		"36码", "三肖", "四肖", "五肖", "七尾", "一肖", "一肖中特", "二肖中特",
		"平特一肖", "平特肖", "杀一肖", "杀一尾", "杀二尾", "杀半波", "杀一合", "合数"
	};
	/// <summary>
	/// 稳定 Id：内置规则写在代码里（如 am1x），用户自建规则由 ScrapeRuleStore 生成（c-xxxx）。
	/// XY\抓取源.json 靠它匹配「同一条源」；老存档（scrape_rules.json）里没有 Id 的按 Name 匹配。
	/// </summary>
	public string Id { get; set; } = "";
	public string Name { get; set; } = "";
	public string Url { get; set; } = "";
	/// <summary>列表页里链接的正则（第 1 组是 href，第 2 组可选是标题）</summary>
	public string ListPattern { get; set; } = "";
	/// <summary>正文条目正则：旧版按 第1组期号/第2组人名/第3组取值；多源版用命名组 period/zodiac/tails</summary>
	public string ItemPattern { get; set; } = "";
	/// <summary>兜底条目正则：第 1 组人名、第 2 组取值</summary>
	public string ItemPattern2 { get; set; } = "";
	/// <summary>看到这个词就停止深挖</summary>
	public string StopKeyword { get; set; } = "";
	public string PeriodPattern { get; set; } = @"(\d+)\s*期";
	/// <summary>取值长度校验，0 表示不校验</summary>
	public int ValueLength { get; set; }
	/// <summary>统计用全集（如 12 生肖 / 0-9 尾数），空表示不统计</summary>
	public string Universe { get; set; } = "";
	public string StatsTitle { get; set; } = "";
	/// <summary>true = 同一个人在不同期算不同条目（回溯抓取用）</summary>
	public bool KeyByPeriod { get; set; }
	/// <summary>理论命中率（四肖 33.33、三肖 25、五肖 41.67、八肖 66.67、九肖 75）</summary>
	public double TheoryPct { get; set; } = 33.33;
	public string TheoryLabel { get; set; } = "12选4";
	/// <summary>列表翻页模板（含 {0}），例如 https://x/list/p/{0}.html</summary>
	public string ListNext { get; set; } = "";
	/// <summary>列表最多翻多少页</summary>
	public int ListMaxPages { get; set; } = 30;
	/// <summary>第二个站点（可选；填了就双站合并统计）</summary>
	public string Url2 { get; set; } = "";
	public string StopKeyword2 { get; set; } = "";

	/// <summary>
	/// 是否启用（只在 XY\抓取源.json 里持久化；不写进老存档 scrape_rules.json）。
	/// 内置源「删除」= Enabled=false，可再次启用；禁用后不进统计页的来源列表。
	/// </summary>
	[JsonIgnore]
	public bool Enabled { get; set; } = true;

	/// <summary>多源统计类型：自由文本（如 "一肖" / "七尾" / "自定义-文字"）；空 = 不进多源来源列表。</summary>
	public string Kind { get; set; } = "";
	/// <summary>可选：先从 HTML 里切出正文（第 1 组）；不填就用整页。</summary>
	public string ContentPattern { get; set; } = "";
	/// <summary>来源显示名（留空用规则名；列表页的每条用标题里的【专栏名】）。</summary>
	public string SourceName { get; set; } = "";
	/// <summary>「有标记但解析失败」的关键词，多个用 | 分隔。</summary>
	public string Marker { get; set; } = "";
	/// <summary>自定义请求头：一行一个「Name: Value」（如 Referer: …）；留空用默认 iPhone UA。</summary>
	public string Headers { get; set; } = "";
	/// <summary>Cookie 字符串（如 a=1; b=2）；留空不发 Cookie。</summary>
	public string Cookies { get; set; } = "";
	/// <summary>网页编码："自动"（默认，GBK/UTF-8 智能判）/ "utf-8" / "gbk" / "gb18030"。</summary>
	public string Encoding { get; set; } = "";
	/// <summary>测试用：浏览器/粘贴拿到的当前页 HTML（只用于 TestAsync，不写进抓取源配置）。</summary>
	[JsonIgnore]
	public string PreviewHtml { get; set; } = "";
	/// <summary>true = 先用内置浏览器（WebView）打开并取渲染后的 HTML，失败再退回普通请求。</summary>
	public bool UseWebView { get; set; }
	/// <summary>失败后的额外重试次数（0~3，默认 1 次）。</summary>
	public int RetryCount { get; set; } = 1;
	/// <summary>备注：AI 生成时记下「生成时间 + 用户描述」，以后抓不到可以判断是不是页面改版了。</summary>
	public string Notes { get; set; } = "";

	[JsonIgnore]
	public bool StatsZodiac => !string.IsNullOrEmpty(Universe);

	[JsonIgnore]
	public bool IsMultiSource => !string.IsNullOrEmpty(Kind);

	/// <summary>浅拷贝（全是 string/值类型字段）；ScrapeRuleStore 合并内置与覆盖时用。</summary>
	public ScrapeRule Clone()
	{
		return (ScrapeRule)MemberwiseClone();
	}

	public static string FilePath
	{
		get
		{
			string dir = Microsoft.Maui.Storage.FileSystem.AppDataDirectory;
			Directory.CreateDirectory(dir);
			return Path.Combine(dir, "scrape_rules.json");
		}
	}

	private static readonly JsonSerializerOptions JsonOpt = new()
	{
		WriteIndented = true,
		Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static List<ScrapeRule> Load()
	{
		List<ScrapeRule> list = null;
		try
		{
			string f = FilePath;
			if (File.Exists(f))
			{
				string s = File.ReadAllText(f);
				list = JsonSerializer.Deserialize<List<ScrapeRule>>(s);
			}
		}
		catch
		{
		}
		if (list == null || list.Count == 0)
		{
			list = Builtin();
			Save(list);
			return list;
		}

		// 老存档里没有后来新增的源：按名字把内置规则补进去（用户改过的同名规则保留原样），
		// 并且给空 Kind 的内置规则补上 Kind（否则升级后「一肖」源会从下拉里消失）。
		bool changed = false;
		foreach (ScrapeRule b in Builtin())
		{
			ScrapeRule hit = list.FirstOrDefault(x => x != null && x.Name == b.Name);
			if (hit == null)
			{
				list.Add(b);
				changed = true;
			}
			else if (string.IsNullOrEmpty(hit.Kind) && !string.IsNullOrEmpty(b.Kind))
			{
				hit.Kind = b.Kind;
				changed = true;
			}
		}
		if (changed) Save(list);
		return list;
	}

	public static void Save(List<ScrapeRule> list)
	{
		try
		{
			File.WriteAllText(FilePath, JsonSerializer.Serialize(list, JsonOpt));
		}
		catch
		{
		}
	}

	/// <summary>按名字片段找规则：先看用户保存的 scrape_rules.json，没有再退回内置规则（老存档里没有新规则）。</summary>
	public static ScrapeRule Find(string namePart)
	{
		try
		{
			if (string.IsNullOrEmpty(namePart)) return null;
			foreach (ScrapeRule r in Load())
			{
				if (r != null && (r.Name ?? "").Contains(namePart)) return r;
			}
		}
		catch
		{
		}
		try
		{
			foreach (ScrapeRule r in Builtin())
			{
				if (r != null && (r.Name ?? "").Contains(namePart)) return r;
			}
		}
		catch
		{
		}
		return null;
	}

	// 常用正则片段（逐字字符串，避免转义出错）
	private const string ListPat = @"href=[""']([^""']*(?:show|article)\.aspx\?id=\d+)[""']";
	private const string NamePat = @"[〖【\[]?\s*([\u4e00-\u9fa5A-Za-z0-9]{2,10})\s*[〗】\]]?";
	private const string ZodiacBody = @"[鼠牛虎兔龙蛇马羊猴鸡狗猪]";

	/// <summary>内置规则。</summary>
	public static List<ScrapeRule> Builtin()
	{
		string four = ZodiacBody + "{4})(?!" + ZodiacBody + ")";
		string five = ZodiacBody + "{5})(?!" + ZodiacBody + ")";
		string eight = ZodiacBody + "{8})";
		string nine = ZodiacBody + "{9})";

		return new List<ScrapeRule>
		{
			// 用户给的 646699 刘半仙【爆稳36码】：每期 36 个号码分 3 行（每行 12 个，点号分隔），换行处没有期号，靠 ParsePage 的 lastPeriod 续上；
			// 抓完后 SourceScraper 会把同源同期的 3 行合并成一条 36 个号码（见 Collapse36CodeRows）。
			new ScrapeRule
			{
				Id = "646699-36ma",
				Name = "36码（646699 刘半仙）",
				Kind = "36码",
				Url = "https://b.646699.com/gao.aspx?id=gao10&t=1",
				ContentPattern = @"<div class=""neirong-txt"">([\s\S]*?)</div>",
				// 命中号码会被 <span> 包住，去标签后号码之间可能多出空格（如 21. 42 .43）→ 分隔符放宽为任意空白/点号
				ItemPattern = @"(?<value>\d{2}(?:[\s.．·,，]*\d{2}){11})",
				Marker = "36码",
				SourceName = "646699 刘半仙",
				StatsTitle = "刘半仙爆稳36码：每期 36 个号码（3 行×12 个）",
				Encoding = "自动"
			},
			// 用户给的 bsbs 百顺网【高手帖】36码必中：359期: 『36码必中』 开:？？准 下面 3 行 × 12 个号码（期号单独一行，靠 lastPeriod 续上）
			new ScrapeRule
			{
				Id = "bsbs-36ma",
				Name = "36码必中（bsbs 百顺网）",
				Kind = "36码",
				Url = "https://b.bsbs.vip/gsb.aspx?id=amtxc073",
				ItemPattern = @"(?<value>\d{2}(?:[\s.．·,，]*\d{2}){11})",
				Marker = "36码",
				SourceName = "bsbs 百顺网 36码必中",
				StatsTitle = "百顺网 高手帖 36码必中：每期 36 个号码（3 行×12 个）",
				Encoding = "自动",
				RetryCount = 2
			},
			// 用户给的 99818 金虎堂【捍卫强者】七尾中特：359期七尾：2731098 开:？00 对
			// 7 个尾数可能连写、被 span 高亮拆开或带空格；ParsePage 对七尾有宽松兜底（跨 span/空格/连写都认 7 个不同尾数）
			new ScrapeRule
			{
				Id = "99818-qiwei",
				Name = "七尾中特（99818 金虎堂）",
				Kind = "七尾",
				Url = "https://b.99818.vip/gsb.Aspx?id=023",
				ItemPattern = @"(?<period>\d{3})期七尾[：:]\s*(?<value>[\d\s]+?)\s*开",
				Marker = "七尾",
				SourceName = "99818 金虎堂 七尾中特",
				StatsTitle = "金虎堂 捍卫强者 七尾中特：每期 7 个尾数",
				Encoding = "自动",
				RetryCount = 2
			},
			// 用户给的 28899 至死不渝【36码中特】：每期 36 个号码分 3 行（每行 12 个，点号分隔，个别数字被空格/高亮拆开，如 29.28. 17 .26）
			// 换行处没有期号，靠 ParsePage 的 lastPeriod 续上；抓完合并同源同期 3 行为一条 36 个号码
			new ScrapeRule
			{
				Id = "28899-36ma",
				Name = "36码中特（28899 至死不渝）",
				Kind = "36码",
				Url = "https://b.28899.vip/gsb.aspx?id=00402",
				ItemPattern = @"(?<value>\d{2}(?:[\s.．·,，]*\d{2}){11})",
				Marker = "36码",
				SourceName = "36码中特（28899 至死不渝）",
				StatsTitle = "至死不渝 36码中特：每期 36 个号码（3 行×12 个）",
				Encoding = "自动",
				RetryCount = 2
			},
			// 用户给的跑狗王子（aa5705755）链式详情页：标题行无值，取带【】的那行；顺着「下一篇」走
			// 列表分页（p/{page}.html）：每页一串人名 → 详情页取目标期；六六风起即停
			new ScrapeRule
			{
				Id = "aa5705755-list",
				Name = "跑狗王子列表（aa5705755）",
				Kind = "平特一肖",
				Url = "https://aa.5705755.com/Article/ar_list/id/10/p/{page}.html",
				ListPattern = @"<a[^>]*href=""(?<url>/Article/ar_content/id/\d+(?:/tid/\d+)?\.html)""[^>]*>[^<]*?(?<title>【[^】]+】)",
				ItemPattern = @"(?<period>\d{3})期[^\n]*平特一肖[^\n]*【(?<value>[鼠牛虎兔龙蛇马羊猴鸡狗猪]{1,12})】",
				SourceName = "跑狗王子列表",
				StatsTitle = "列表分页：每页人名 → 详情页；六六风起停止",
				Encoding = "自动"
			},
			new ScrapeRule
			{
				Id = "aa5705755-rungou",
				Name = "跑狗王子 平特一肖（aa5705755）",
				Kind = "平特一肖",
				Url = "https://aa.5705755.com/Article/ar_content/id/100/tid/10.html",
				ListPattern = @"下一篇[^\n]*?\((?<next>/Article/ar_content/id/\d+\.html)\)",
				ItemPattern = @"(?<period>\d{3})期[^\n]*平特一肖[^\n]*【(?<value>[鼠牛虎兔龙蛇马羊猴鸡狗猪]{1,12})】",
				SourceName = "跑狗王子 平特一肖",
				StatsTitle = "跑狗王子 平特一肖；标题行无值，取带【】的那行；遇到六六风起结束",
				Encoding = "自动"
			},
			// 用户要求：再加「平特一尾」——跑狗/平肖平码列表里所有 平特一尾/平特两尾/三尾/四尾/五尾/平特尾 合到一个来源
			// 详情：360期 ‖日行千里‖平特一尾 : 【6尾】开 ?? 准；360期 【佣人自扰】平特两尾 : 【8尾,2尾】开 ?? 准
			new ScrapeRule
			{
				Id = "aa5705755-pt1w",
				Name = "平特一尾（aa5705755 平肖平码）",
				Kind = "平特一尾",
				Url = "https://aa.5705755.com/Article/ar_list/id/10/p/{page}.html",
				ListMaxPages = 4,
				// 用户要求：只要「平特一尾」（含单尾写法 平特尾/平特中一尾）；平特两尾/三尾/四尾/五尾不要
				ListPattern = @"<a[^>]*href=""(?<url>/Article/ar_content/id/\d+/tid/\d+\.html)""[^>]*>(?<title>[^<]*(?:平特一尾|平特尾|平特中一尾)[^<]*)</a>",
				ItemPattern = @"(?<period>\d{3})期[^\n]*?平特[^\n]*?尾[^\n]*?[：:]\s*【\s*(?<value>[^】]*?尾[^】]*?)\s*】",
				SourceName = "平特一尾（跑狗/平肖平码）",
				StatsTitle = "平特尾：每期每人 1~6 个尾数",
				Encoding = "自动",
				RetryCount = 2
			},
			new ScrapeRule
			{
				Id = "48zl-4x",
				Name = "四肖收割机（48zl）",
				Url = "https://48zl.net/article/list.aspx?id=75",
				ListPattern = ListPat,
				ItemPattern = @"(\d+)\s*期\s*[〖【]?\s*([\u4e00-\u9fa5A-Za-z0-9]{2,10})\s*[〗】]?\s*(?:四肖)?\s*[:：]\s*[〖【]?\s*(" + four,
				ItemPattern2 = NamePat + @"\s*(?:四肖)?\s*[:：]\s*[〖【]?\s*(" + four,
				StopKeyword = "听其自流",
				ValueLength = 4,
				Universe = "鼠牛虎兔龙蛇马羊猴鸡狗猪",
				StatsTitle = "四肖出场概率",
				TheoryPct = 33.33,
				TheoryLabel = "12选4"
			},
			new ScrapeRule
			{
				Id = "48zl-3x-retro",
				Name = "三肖回溯（48zl）",
				Url = "https://48zl.net/article/show.aspx?id=2147466718",
				ListPattern = ListPat,
				ItemPattern = @"(\d+)\s*期[\s\S]{0,80}?" + NamePat + @"\s*(?:参赛)?三肖\s*[:：]?\s*[〖【\[]?\s*(" + ZodiacBody + "{3})(?!" + ZodiacBody + ")",
				ItemPattern2 = NamePat + @"\s*(?:参赛)?三肖\s*[:：]?\s*[〖【\[]?\s*(" + ZodiacBody + "{3})(?!" + ZodiacBody + ")",
				StopKeyword = "轰动三省",
				ValueLength = 3,
				Universe = "鼠牛虎兔龙蛇马羊猴鸡狗猪",
				StatsTitle = "三肖出场概率",
				KeyByPeriod = true,
				TheoryPct = 25.0,
				TheoryLabel = "12选3"
			},
			new ScrapeRule
			{
				Id = "48zl-5x-retro",
				Name = "五肖回溯（48zl）",
				Url = "https://48zl.net/article/show.aspx?id=2147466718",
				ListPattern = ListPat,
				ItemPattern = @"(\d+)\s*期[\s\S]{0,80}?" + NamePat + @"\s*(?:参赛)?五肖\s*[:：]?\s*[〖【\[]?\s*(" + five,
				ItemPattern2 = NamePat + @"\s*(?:参赛)?五肖\s*[:：]?\s*[〖【\[]?\s*(" + five,
				StopKeyword = "轰动三省",
				ValueLength = 5,
				Universe = "鼠牛虎兔龙蛇马羊猴鸡狗猪",
				StatsTitle = "五肖出场概率",
				KeyByPeriod = true,
				TheoryPct = 41.67,
				TheoryLabel = "12选5"
			},
			new ScrapeRule
			{
				Id = "48kj-8x",
				Name = "八肖收割机（48kj）",
				Url = "https://48kj.vip/list.aspx?id=77",
				ListPattern = ListPat,
				ItemPattern = NamePat + @"\s*(?:八肖|八码|八肖中特)?\s*[:：]\s*[〖【]?\s*([鼠牛虎兔龙蛇马羊猴鸡狗猪\s、，,]{4,60})",
				ItemPattern2 = "",
				StopKeyword = "一夜秋风",
				ValueLength = 8,
				Universe = "鼠牛虎兔龙蛇马羊猴鸡狗猪",
				StatsTitle = "八肖出场概率",
				TheoryPct = 66.67,
				TheoryLabel = "12选8"
			},
			new ScrapeRule
			{
				Id = "48zl-9x",
				Name = "九肖（48zl）",
				Url = "https://48zl.net/article/list.aspx?id=77",
				ListPattern = ListPat,
				ItemPattern = @"(\d+)\s*期\s*[〖【]?\s*([\u4e00-\u9fa5A-Za-z0-9]{2,10})\s*[〗】]?\s*(?:九肖)?\s*[:：]\s*[〖【]?\s*(" + nine,
				ItemPattern2 = NamePat + @"\s*(?:九肖)?\s*[:：]\s*[〖【]?\s*(" + nine,
				StopKeyword = "唯唯诺诺",
				ValueLength = 9,
				Universe = "鼠牛虎兔龙蛇马羊猴鸡狗猪",
				StatsTitle = "九肖出场概率",
				TheoryPct = 75.0,
				TheoryLabel = "12选9"
			},
			new ScrapeRule
			{
				Id = "48zl-139266-9x",
				Name = "双站九肖（48zl + 139266）",
				Url = "https://48zl.net/article/list.aspx?id=77",
				StopKeyword = "唯唯诺诺",
				Url2 = "https://139266.com/article/list.aspx?id=279",
				StopKeyword2 = "欣欣宝贝",
				ListPattern = ListPat,
				ItemPattern = @"(\d+)\s*期\s*[〖【]?\s*([\u4e00-\u9fa5A-Za-z0-9]{2,10})\s*[〗】]?\s*(?:九肖)?\s*[:：]\s*[〖【]?\s*(" + nine,
				ItemPattern2 = NamePat + @"\s*(?:九肖)?\s*[:：]\s*[〖【]?\s*(" + nine,
				ValueLength = 9,
				Universe = "鼠牛虎兔龙蛇马羊猴鸡狗猪",
				StatsTitle = "九肖出场概率",
				TheoryPct = 75.0,
				TheoryLabel = "12选9"
			},
			// 用户要求：5705755 的两个九肖列表合成一个来源（高手九肖 id/77 + 澳门独家九肖 id/81），每页 15 人、各 3 页
			// 详情页一行一个历史期：359期 把握未来九肖 :【猪牛鼠蛇马兔鸡龙羊】 开 ?? 准
			new ScrapeRule
			{
				Id = "5705755-9x",
				Name = "九肖（5705755 高手+独家）",
				Kind = "九肖",
				Url = "https://aa.5705755.com/Article/ar_list/id/77/p/{page}.html",
				Url2 = "https://aa.5705755.com/Article/ar_list/id/81/p/{page}.html|https://aa.5705755.com/Article/ar_list/id/80/p/{page}.html",
				ListMaxPages = 11,
				ListPattern = @"<a[^>]*href=""(?<url>/Article/ar_content/id/\d+/tid/\d+\.html)""[^>]*>(?<title>[^<]*九肖[^<]*)</a>",
				ItemPattern = @"(?<period>\d{3})期[^\n]*?[：:]\s*【\s*(?<value>[鼠牛虎兔龙蛇马羊猴鸡狗猪\s]{9,}?)\s*】",
				StopKeyword = "唯唯诺诺",
				ValueLength = 9,
				Universe = "鼠牛虎兔龙蛇马羊猴鸡狗猪",
				StatsTitle = "九肖出场概率",
				TheoryPct = 75.0,
				TheoryLabel = "12选9",
				Encoding = "自动",
				RetryCount = 2
			},
			new ScrapeRule
			{
				Id = "5705755-4x",
				Name = "四肖全自动（5705755）",
				Url = "https://aa.5705755.com/Article/ar_list/id/75/p/2.html",
				ListNext = "https://aa.5705755.com/Article/ar_list/id/75/p/{0}.html",
				ListMaxPages = 40,
				ListPattern = "href=[\"']([^\"']*?/ar_content/id/\\d+/[^\"']*?)[\"']",
				ItemPattern = "",
				ItemPattern2 = "([\\u4e00-\\u9fa5A-Za-z0-9]{2,12})[^\\u4e00-\\u9fa5A-Za-z0-9]{0,20}(?:四肖|参赛四肖|四 肖)[^\\u4e00-\\u9fa5]{0,25}([鼠牛虎兔龙蛇马羊猴鸡狗猪]{4})(?![鼠牛虎兔龙蛇马羊猴鸡狗猪])",
				StopKeyword = "蠢弱木鸡",
				PeriodPattern = "(\\d+)\\s*期",
				ValueLength = 4,
				Universe = "鼠牛虎兔龙蛇马羊猴鸡狗猪",
				StatsTitle = "四肖出场概率",
				TheoryPct = 33.33,
				TheoryLabel = "12选4"
			},
			new ScrapeRule
			{
				// 澳门资料站的「①肖中特」：列表页只有最新一期，每个条目链到一个专栏详情页，
				// 详情页里一行一个历史期（343期:『专栏①肖』【兔】开 ?? 准），取该期那一行即可。
				// 统计在「三/四/五/一肖统计」页里选「一肖（多源）」，用 Services/SourceScraper.cs 跑；
				// Url / ListPattern / ContentPattern 都在规则里，页面不写死地址。
				Id = "am1x",
				Name = "一肖（澳门 am1x ①肖中特）",
				Kind = "一肖",
				Url = "https://aa.5705755.com/Article/am1x",
				// 列表页（50 个人名）→ 逐条进详情；只取目标期，历史期丢弃
				ListPattern = @"<a[^>]*href=""(?<url>/Article/am1xinfo/id/\d+\.html)""[^>]*>[^<]*?(?<title>【[^】]+】)",
				ContentPattern = "",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[鼠牛虎兔龙蛇马羊猴鸡狗猪]{1,12})】",


				Marker = "①肖|一肖",
				ItemPattern2 = "",
				StopKeyword = "",
				PeriodPattern = "(\\d+)\\s*期",
				ValueLength = 1,
				Universe = "鼠牛虎兔龙蛇马羊猴鸡狗猪",
				StatsTitle = "一肖出场概率",
				TheoryPct = 8.33,
				TheoryLabel = "12选1"
			},
			new ScrapeRule
			{
				Id = "am1x-yixiao", Name = "一肖中特（am1x）", Kind = "一肖中特",
				Url = "https://aa.5705755.com/Article/am1x",
				ListPattern = @"<a[^>]*href=""(?<url>/Article/am1xinfo/id/\d+\.html)""[^>]*>[^<]*?(?<title>【[^】]+】)",
				ContentPattern = "",
				ItemPattern = @"(?<period>\d{3})期[^\n]*①肖[^\n]*【(?<value>[鼠牛虎兔龙蛇马羊猴鸡狗猪]{1,2})】",
				SourceName = "一肖中特", RetryCount = 4
			},
			new ScrapeRule
			{
				Id = "am1x-erxiao", Name = "二肖中特（am1x）", Kind = "二肖中特",
				Url = "https://aa.5705755.com/Article/am1x",
				ListPattern = @"<a[^>]*href=""(?<url>/Article/am1xinfo/id/\d+\.html)""[^>]*>[^<]*?(?<title>【[^】]+】)",
				ContentPattern = "",
				ItemPattern = @"(?<period>\d{3})期[^\n]*②肖[^\n]*?(?<value>[鼠牛虎兔龙蛇马羊猴鸡狗猪]{2})",
				SourceName = "二肖中特", RetryCount = 4
			},
			// ---------------- 杀料专区（澳门 ar_list/id/83，4 页）----------------
			// 详情：348期 财富专杀二尾 : 【5尾,2尾】开 ?? 准
			new ScrapeRule
			{
				Id = "am83-sha1",
				Name = "杀一尾（澳门杀料专区）",
				Kind = "杀一尾",
				Url = "https://aa.5705755.com/Article/ar_list/id/83/p/{page}.html",
				ListPattern = @"<a[^>]*href=""(?<url>/Article/ar_content/id/\d+/tid/83\.html)""[^>]*>(?<title>[^<]+)<",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[0-9尾,，\s]+)】",
				SourceName = "杀一尾"
			},
			// 详情：350期 金明世家绝杀一尾 : 【0尾】开 ?? 准（一页列多期）
			new ScrapeRule
			{
				Id = "aa603-sha1w",
				Name = "杀一尾（绝杀一尾·金明世家）",
				Kind = "杀一尾",
				Url = "https://aa.5705755.com/Article/ar_content/id/603/tid/40.html",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[0-9]尾)】",
				SourceName = "杀一尾"
			},
			// 详情：348期 飞天雪地杀半波 : ==【红单】==开 ?? 准
			new ScrapeRule
			{
				Id = "am83-banbo",
				Name = "杀半波（澳门杀料专区）",
				Kind = "杀半波",
				Url = "https://aa.5705755.com/Article/ar_list/id/83/p/{page}.html",
				ListPattern = @"<a[^>]*href=""(?<url>/Article/ar_content/id/\d+/tid/83\.html)""[^>]*>(?<title>[^<]+)<",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[红绿蓝][单双])】",
				SourceName = "杀半波"
			},
			// 详情：350期 痛定思痛 : 【蓝波】开 ?? 准；349期 : 【绿波】开 48 准（一页列多期，按波色杀）
			new ScrapeRule
			{
				Id = "aa1375-sha1b",
				Name = "杀半波（绝杀一波·痛定思痛）",
				Kind = "杀半波",
				Url = "https://aa.5705755.com/Article/ar_content/id/1375/tid/80.html",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[红绿蓝]波)】",
				SourceName = "杀半波"
			},
			// 详情：350期 绿树成荫 : ==【红单】==开 ?? 准（一页列多期，标准杀半波）
			new ScrapeRule
			{
				Id = "aa1390-banbo",
				Name = "杀半波（绝杀半波·绿树成荫）",
				Kind = "杀半波",
				Url = "https://aa.5705755.com/Article/ar_content/id/1390/tid/80.html",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[红绿蓝][单双])】",
				SourceName = "杀半波"
			},
			// 详情：350期 叛逆时代 : ==【红单】==开 ?? 准（一页列多期，标准杀半波）
			new ScrapeRule
			{
				Id = "aa1289-banbo",
				Name = "杀半波（绝杀半波·叛逆时代）",
				Kind = "杀半波",
				Url = "https://aa.5705755.com/Article/ar_content/id/1289/tid/80.html",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[红绿蓝][单双])】",
				SourceName = "杀半波"
			},
			// 详情：350期 [至尊]绝杀半波 杀 : ==【红双】==开 ?? 准（一页列多期，标准杀半波）
			new ScrapeRule
			{
				Id = "aa862-banbo",
				Name = "杀半波（绝杀半波·至尊）",
				Kind = "杀半波",
				Url = "https://aa.5705755.com/Article/ar_content/id/862/tid/64.html",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[红绿蓝][单双])】",
				SourceName = "杀半波"
			},
			// 详情：350期 禁半波 : ==【绿双】==开 ?? 准（一页列多期，标准杀半波）
			new ScrapeRule
			{
				Id = "aa813-banbo",
				Name = "杀半波（禁半波·王中王）",
				Kind = "杀半波",
				Url = "https://aa.5705755.com/Article/ar_content/id/813/tid/58.html",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[红绿蓝][单双])】",
				SourceName = "杀半波"
			},
			// 详情：350期 葡京赌侠【绝杀半波】: ==【绿单】==开 ?? 准（一页列多期，标准杀半波）
			new ScrapeRule
			{
				Id = "aa779-banbo",
				Name = "杀半波（绝杀半波·葡京赌侠）",
				Kind = "杀半波",
				Url = "https://aa.5705755.com/Article/ar_content/id/779/tid/55.html",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[红绿蓝][单双])】",
				SourceName = "杀半波"
			},
			// 详情：350期 小龙人干掉半波 : ==【蓝单】==开 ?? 准（一页列多期，标准杀半波）
			new ScrapeRule
			{
				Id = "aa718-banbo",
				Name = "杀半波（干掉半波·小龙人）",
				Kind = "杀半波",
				Url = "https://aa.5705755.com/Article/ar_content/id/718/tid/50.html",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[红绿蓝][单双])】",
				SourceName = "杀半波"
			},
			// 详情：348期 狂杀一肖 :【狗】 开 ?? 准
			new ScrapeRule
			{
				Id = "am83-sha1x",
				Name = "杀一肖（澳门杀料专区）",
				Kind = "杀一肖",
				Url = "https://aa.5705755.com/Article/ar_list/id/83/p/{page}.html",
				ListPattern = @"<a[^>]*href=""(?<url>/Article/ar_content/id/\d+/tid/83\.html)""[^>]*>(?<title>[^<]+)<",
				ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[鼠牛虎兔龙蛇马羊猴鸡狗猪]{1,12})】",
				SourceName = "杀一肖"
			},
			// ---------------- 七尾来源（澳门资料站 ar_content 六个专栏） ----------------
			new ScrapeRule
			{
				// 343期 (7尾) : 【6尾,9尾,1尾,3尾,0尾,7尾,4尾】开 ?? 准
				Id = "am923-7w",
				Name = "七尾（澳门 923 西门庆）",
				Kind = "七尾",
				Url = "https://aa.5705755.com/Article/ar_content/id/923/tid/70.html",
				ContentPattern = "<div[^>]*class=[\"']content[\"'][^>]*>([\\s\\S]*?)</div>",
				ItemPattern = "(?<period>\\d{1,4})\\s*期[^\\n]{0,16}?[（(]\\s*7\\s*尾\\s*[)）]\\s*[:：][^\\n]{0,8}?[【\\[]\\s*(?<tails>[^】\\]]{3,90})",
				Marker = "7尾",
				ValueLength = 7,
				Universe = "0123456789",
				StatsTitle = "七尾出现次数",
				TheoryPct = 58.33,
				TheoryLabel = "12选7尾"
			},
			new ScrapeRule
			{
				// 343期 『 王中王』七尾 : 【2尾,7尾,8尾,4尾,0尾,3尾,5尾】开 ?? 准
				Id = "am822-7w",
				Name = "七尾（澳门 822 王中王）",
				Kind = "七尾",
				Url = "https://aa.5705755.com/Article/ar_content/id/822/tid/58.html",
				ContentPattern = "<div[^>]*class=[\"']content[\"'][^>]*>([\\s\\S]*?)</div>",
				ItemPattern = "(?<period>\\d{1,4})\\s*期[^\\n]{0,30}?七尾\\s*[:：][^\\n]{0,8}?[【\\[]\\s*(?<tails>[^】\\]]{3,90})",
				Marker = "七尾",
				ValueLength = 7,
				Universe = "0123456789",
				StatsTitle = "七尾出现次数",
				TheoryPct = 58.33,
				TheoryLabel = "12选7尾"
			},
			new ScrapeRule
			{
				// 343期 〖刘伯温〗七尾中特 : 【3尾,4尾,1尾,5尾,0尾,7尾,6尾】开 ?? 准
				Id = "am647-7w",
				Name = "七尾（澳门 647 刘伯温）",
				Kind = "七尾",
				Url = "https://aa.5705755.com/Article/ar_content/id/647/tid/43.html",
				ContentPattern = "<div[^>]*class=[\"']content[\"'][^>]*>([\\s\\S]*?)</div>",
				ItemPattern = "(?<period>\\d{1,4})\\s*期[^\\n]{0,30}?七尾中特\\s*[:：][^\\n]{0,8}?[【\\[]\\s*(?<tails>[^】\\]]{3,90})",
				Marker = "七尾中特",
				ValueLength = 7,
				Universe = "0123456789",
				StatsTitle = "七尾出现次数",
				TheoryPct = 58.33,
				TheoryLabel = "12选7尾"
			},
			new ScrapeRule
			{
				// 343期 赛玛会七尾 : 【5尾,3尾,1尾,4尾,0尾,8尾,7尾】开 ?? 准
				Id = "am588-7w",
				Name = "七尾（澳门 588 赛玛会）",
				Kind = "七尾",
				Url = "https://aa.5705755.com/Article/ar_content/id/588/tid/39.html",
				ContentPattern = "<div[^>]*class=[\"']content[\"'][^>]*>([\\s\\S]*?)</div>",
				ItemPattern = "(?<period>\\d{1,4})\\s*期[^\\n]{0,30}?七尾\\s*[:：][^\\n]{0,8}?[【\\[]\\s*(?<tails>[^】\\]]{3,90})",
				Marker = "七尾",
				ValueLength = 7,
				Universe = "0123456789",
				StatsTitle = "七尾出现次数",
				TheoryPct = 58.33,
				TheoryLabel = "12选7尾"
			},
			new ScrapeRule
			{
				// 343期 必中特码尾数 : 【1尾,6尾,4尾,7尾,5尾,2尾,0尾】开 ?? 准
				Id = "am447-7w",
				Name = "七尾（澳门 447 十虎）",
				Kind = "七尾",
				Url = "https://aa.5705755.com/Article/ar_content/id/447/tid/30.html",
				ContentPattern = "<div[^>]*class=[\"']content[\"'][^>]*>([\\s\\S]*?)</div>",
				ItemPattern = "(?<period>\\d{1,4})\\s*期[^\\n]{0,30}?特码尾数\\s*[:：][^\\n]{0,8}?[【\\[]\\s*(?<tails>[^】\\]]{3,90})",
				Marker = "尾数",
				ValueLength = 7,
				Universe = "0123456789",
				StatsTitle = "七尾出现次数",
				TheoryPct = 58.33,
				TheoryLabel = "12选7尾"
			},
			new ScrapeRule
			{
				// 343期 赛玛会提供:《必中尾数》 : 【0尾,8尾,5尾,1尾,7尾,6尾,4尾】开 ?? 准
				Id = "am232-7w",
				Name = "七尾（澳门 232 赛玛会必中尾）",
				Kind = "七尾",
				Url = "https://aa.5705755.com/Article/ar_content/id/232/tid/2.html",
				ContentPattern = "<div[^>]*class=[\"']content[\"'][^>]*>([\\s\\S]*?)</div>",
				ItemPattern = "(?<period>\\d{1,4})\\s*期[^\\n]{0,40}?必中尾数[^\\n:：]{0,6}[:：][^\\n]{0,8}?[【\\[]\\s*(?<tails>[^】\\]]{3,90})",
				Marker = "尾数",
				ValueLength = 7,
				Universe = "0123456789",
				StatsTitle = "七尾出现次数",
				TheoryPct = 58.33,
				TheoryLabel = "12选7尾"
			},
			// ---------------- 七尾来源（站外论坛，页面结构各不相同） ----------------
			new ScrapeRule
			{
				// 343期七尾中特【1.5.6.4.2.0.7】开:？00准（尾数用点分隔，无「尾」字）
				// 本机 curl/.NET 的 TLS 握手被源站拒绝（SEC_E_ILLEGAL_MESSAGE），内容用 web_fetch 核对过；
				// iOS 的 NSUrlSession 走系统网络栈，真机上应能打开，规则按网页实际文本写。
				Id = "193b-7w",
				Name = "七尾（193b 王中王）",
				Kind = "七尾",
				Url = "https://b.193b.com/gsb.aspx?id=gs034",
				ItemPattern = "(?<period>\\d{1,4})\\s*期\\s*七尾中特\\s*[【\\[]\\s*(?<tails>[^】\\]]{3,90})",
				Marker = "七尾中特",
				ValueLength = 7,
				Universe = "0123456789",
				StatsTitle = "七尾出现次数",
				TheoryPct = 58.33,
				TheoryLabel = "12选7尾"
			},
			new ScrapeRule
			{
				// 论坛帖：343期 赛玛会提供:《必中尾数》 : 【0尾,8尾,5尾,1尾,7尾,6尾,4尾】
				Id = "485599-7w",
				Name = "七尾（485599 赛玛会）",
				Kind = "七尾",
				Url = "https://b.485599.com/article/show/907530.html",
				ContentPattern = "<div[^>]*id=[\"']read_tpc[\"'][^>]*>([\\s\\S]*?)</div>\\s*</div>",
				ItemPattern = "(?<period>\\d{1,4})\\s*期[^\\n]{0,40}?必中尾数[^\\n:：]{0,6}[:：][^\\n]{0,8}?[【\\[]\\s*(?<tails>[^】\\]]{3,90})",
				Marker = "尾数",
				ValueLength = 7,
				Universe = "0123456789",
				StatsTitle = "七尾出现次数",
				TheoryPct = 58.33,
				TheoryLabel = "12选7尾"
			},
			new ScrapeRule
			{
				// 论坛帖：343期七尾中特【7.1.9.8.6.2.0】&开 ？00 准（点分隔）
				Id = "646699-7w",
				Name = "七尾（646699 刘半仙）",
				Kind = "七尾",
				Url = "https://b.646699.com/gao.aspx?id=gao09",
				ContentPattern = "<div[^>]*class=[\"']neirong-txt[\"'][^>]*>([\\s\\S]*?)</div>",
				ItemPattern = "(?<period>\\d{1,4})\\s*期\\s*七尾中特\\s*[【\\[]\\s*(?<tails>[^】\\]]{3,90})",
				Marker = "七尾中特",
				ValueLength = 7,
				Universe = "0123456789",
				StatsTitle = "七尾出现次数",
				TheoryPct = 58.33,
				TheoryLabel = "12选7尾"
			},
			new ScrapeRule
			{
				Id = "multi-tails",
				Name = "尾数连抓（多站）",
				Url = "",
				ListPattern = "",
				ItemPattern = @"(\d+)\s*期[\s\S]{0,60}?[〖【\[]\s*((?:\d+尾[，,]?)+)\s*[\]]",
				ItemPattern2 = @"(\d+)\s*期[\s\S]{0,60}?[〖【\[]\s*([\d\s，,.]{2,20})",
				StopKeyword = "",
				ValueLength = 0,
				Universe = "0123456789",
				StatsTitle = "尾数热度统计",
				TheoryPct = 0,
				TheoryLabel = "按来源数"
			}
		};
	}
}
