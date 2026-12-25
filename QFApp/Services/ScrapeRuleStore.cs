using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace QFApp.Services;

/// <summary>
/// 「抓取源」的持久化 + 内置规则合并。
///
/// 规则来源三层（后者覆盖前者）：
///   1. 代码里的内置规则 <see cref="ScrapeRule.Builtin"/>（启动即默认值，永远存在）；
///   2. XY\抓取源.json 里的用户覆盖（同 Id 覆盖内置规则；新 Id 作为追加源）；
///   3. 老版本 AppData\scrape_rules.json（ScrapePage 的「规则」JSON）：只在
///      XY\抓取源.json 还不存在时，把与内置不同的部分一次性搬进新文件，老用户改过的地址不会丢。
///
/// 文件只存「改过的 / 新增的」：内置默认值不写进文件，所以升级内置规则时，
/// 用户没动过的字段能自动跟上（Update 按字段和内置值做 diff）。
///
/// 文件格式（UTF-8，无 BOM）：
/// <code>
/// {"version":1,"rules":[
///   {"id":"am1x","name":"一肖（澳门 am1x ①肖中特）","url":"https://…","kind":"一肖","enabled":true}
/// ]}
/// </code>
/// 字段都是可选的：没写的字段用内置默认值；enabled=false 表示禁用（内置源「删除」=禁用）。
/// </summary>
public static class ScrapeRuleStore
{
	/// <summary>配置文件版本号（将来结构变化时用来迁移）。</summary>
	public const int Version = 1;

	/// <summary>用户覆盖文件：XY\抓取源.json。</summary>
	public static string FilePath
	{
		get { return XyDirs.Cfg("抓取源.json"); }
	}

	/// <summary>规则有增/删/改（保存成功后）触发：统计页据此立刻重建来源列表，不用重启。</summary>
	public static event Action Changed;

	/// <summary>最近一次读/写/校验失败的原因（管理页显示）。</summary>
	public static string LastError { get; private set; } = "";

	private static readonly object Gate = new object();
	private static bool _kindMigrated;

	/// <summary>启动迁移：规则名/网址含「平特一肖」但 Kind 写成「一肖」的，自动改成「平特一肖」并写回。</summary>
	private static void MigrateKinds()
	{
		try
		{
			foreach (ScrapeRuleInfo info in BuildInfos())
			{
				ScrapeRule r = info != null ? info.Rule : null;
				if (r == null || r.Kind != "一肖") continue;
				string text = (r.Name ?? "") + " " + (r.SourceName ?? "") + " " + (r.Url ?? "") + " " + (r.StatsTitle ?? "");
				if (text.IndexOf("平特一肖", StringComparison.Ordinal) < 0) continue;
				r.Kind = "平特一肖";
				string err;
				Update(r, out err);
				try
				{
					System.IO.File.AppendAllText(System.IO.Path.Combine(XyDirs.Root, "抓取规则迁移.log"),
						DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + r.Id + " 一肖 → 平特一肖\r\n",
						new UTF8Encoding(false));
				}
				catch { }
			}
		}
		catch { }
	}
	private static List<ScrapeRuleInfo> _cache;

	private static readonly JsonSerializerOptions JsonOpt = new JsonSerializerOptions
	{
		WriteIndented = true,
		PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
		PropertyNameCaseInsensitive = true,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
		Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	// ---------------- 对外：读取 / 保存 ----------------

	/// <summary>当前生效的规则（已禁用/已删除的不返回）。抓取统一从这里取。</summary>
	public static List<ScrapeRule> Current
	{
		get
		{
			return Infos()
				.Where(x => x != null && x.Rule != null && x.Rule.Enabled)
				.Select(x => x.Rule)
				.ToList();
		}
	}

	/// <summary>重新读文件并合并内置规则（返回生效规则）。</summary>
	public static List<ScrapeRule> Load()
	{
		if (!_kindMigrated) { _kindMigrated = true; try { MigrateKinds(); } catch { } }
		lock (Gate)
		{
			_cache = BuildInfos();
			return Enabled(_cache);
		}
	}

	/// <summary>所有规则（含已禁用的），管理页用；带「内置/已改/自建」状态。</summary>
	public static List<ScrapeRuleInfo> Infos()
	{
		lock (Gate)
		{
			if (_cache == null) _cache = BuildInfos();
			return _cache;
		}
	}

	/// <summary>把当前用户覆盖原样重写一遍（Add/Update/Remove 内部已经落盘，这里给外部一个显式入口）。</summary>
	public static void Save()
	{
		lock (Gate)
		{
			try
			{
				WriteEntries(ReadEntries(false));
				_cache = null;
				LastError = "";
			}
			catch (Exception ex)
			{
				LastError = "保存抓取源失败：" + ex.Message;
			}
		}
		RaiseChanged();
	}

	/// <summary>网址去重用的规范形式：忽略 http/https、忽略 t/_t/ts/spm 等跟踪参数、忽略 query 顺序、锚点、末尾斜杠、大小写。同一页面只保留一条。</summary>
	public static string NormUrl(string url)
	{
		try
		{
			string u = (url ?? "").Trim();
			if (u.Length == 0) return "";
			if (!u.Contains("://", StringComparison.Ordinal)) u = "http://" + u;
			Uri uri;
			if (!Uri.TryCreate(u, UriKind.Absolute, out uri)) return u.TrimEnd('/').ToLowerInvariant();
			string host = (uri.Host ?? "").ToLowerInvariant();
			string path = (uri.AbsolutePath ?? "").TrimEnd('/');
			string query = uri.Query ?? "";
			if (query.StartsWith("?", StringComparison.Ordinal)) query = query.Substring(1);
			List<string> parts = new List<string>();
			foreach (string kv in query.Split('&'))
			{
				if (kv.Length == 0) continue;
				string k = kv;
				int eq = kv.IndexOf('=');
				if (eq >= 0) k = kv.Substring(0, eq);
				string kl = k.ToLowerInvariant();
				// 常见跟踪/模板参数：同一页面会变，不参与去重
				if (kl == "t" || kl == "_t" || kl == "ts" || kl == "timestamp" || kl == "spm" || kl == "from" || kl == "ref" || kl == "_" || kl == "rand" || kl == "rnd" || kl == "r" || kl == "share") continue;
				parts.Add(kv);
			}
			parts.Sort(StringComparer.Ordinal);
			string q = parts.Count > 0 ? ("?" + string.Join("&", parts)) : "";
			bool defPort = (uri.Scheme == "http" && uri.Port == 80) || (uri.Scheme == "https" && uri.Port == 443);
			string port = defPort ? "" : (":" + uri.Port);
			return (host + port + path + q).ToLowerInvariant();
		}
		catch { return (url ?? "").Trim().TrimEnd('/').ToLowerInvariant(); }
	}

	private static string NormTitle(string name)
	{
		try
		{
			string t = (name ?? "").Trim().ToLowerInvariant();
			foreach (char c in new[] { ' ', '\t', '（', '）', '(', ')', '【', '】', '[', ']', '-', '_', '·', '：', ':' })
				t = t.Replace(c.ToString(), "");
			return t;
		}
		catch { return (name ?? "").Trim().ToLowerInvariant(); }
	}

	/// <summary>
	/// 按网址找重复来源：同网址 + 同类型（或同标题）才算重复；不同类型共用同一网址（如 am1x 的 一肖中特/二肖中特/平特一肖、杀料专区的杀一尾/杀二尾/杀半波/杀一肖）不算重复。
	/// rule 为空时退化为只按网址匹配（兼容旧调用）。
	/// </summary>
	public static ScrapeRuleInfo FindByUrl(string url, string exceptId, ScrapeRule rule = null)
	{
		try
		{
			string key = NormUrl(url);
			if (key.Length == 0) return null;
			string kind = rule != null ? (rule.Kind ?? "").Trim().ToLowerInvariant() : null;
			string title = rule != null ? NormTitle((rule.Name ?? "") + " " + (rule.SourceName ?? "")) : null;
			foreach (ScrapeRuleInfo info in Infos())
			{
				ScrapeRule r = info != null ? info.Rule : null;
				if (r == null || !r.Enabled) continue;
				if (!string.IsNullOrEmpty(exceptId) && r.Id == exceptId) continue;
				if (NormUrl(r.Url) != key) continue;
				if (rule == null) return info;
				string rk = (r.Kind ?? "").Trim().ToLowerInvariant();
				string rt = NormTitle((r.Name ?? "") + " " + (r.SourceName ?? ""));
				if ((kind.Length > 0 && rk == kind) || (title.Length > 0 && rt == title)) return info;
			}
		}
		catch { }
		return null;
	}

	/// <summary>新增一条自建源；成功后 <paramref name="rule"/>.Id 会被填上。</summary>
	public static bool Add(ScrapeRule rule, out string error)
	{
		error = Validate(rule);
		if (error.Length > 0) return false;
		ScrapeRuleInfo dup = FindByUrl(rule.Url, null, rule);
		if (dup != null && dup.Rule != null)
		{
			error = "这个网址 + 同类型/同标题的来源已经存在了（类型：" + dup.Rule.Kind + "，来源：" + (string.IsNullOrEmpty(dup.Rule.Name) ? dup.Rule.SourceName : dup.Rule.Name) + "）。同一网址的不同类型可以并存。";
			LastError = error;
			return false;
		}
		lock (Gate)
		{
			try
			{
				List<ScrapeRuleEntry> entries = ReadEntries(true);
				if (string.IsNullOrEmpty(rule.Id) || IsIdUsed(entries, rule.Id))
					rule.Id = NewCustomId(entries);
				ScrapeRuleEntry e = EntryFromRule(rule, rule.Id);
				Upsert(entries, e);
				WriteEntries(entries);
				_cache = null;
				LastError = "";
			}
			catch (Exception ex)
			{
				error = "保存失败：" + ex.Message;
				LastError = error;
				return false;
			}
		}
		try { UnhideKind(rule.Kind); } catch { }
		RaiseChanged();
		return true;
	}

	/// <summary>保存一条源的编辑（内置规则只写和内置值不同的字段，方便内置升级）。</summary>
	public static bool Update(ScrapeRule rule, out string error)
	{
		error = Validate(rule);
		if (error.Length == 0)
		{
			ScrapeRuleInfo dup = FindByUrl(rule.Url, rule.Id, rule);
			if (dup != null && dup.Rule != null)
			{
				error = "这个网址已经被别的来源用了（类型：" + dup.Rule.Kind + "，来源：" + (string.IsNullOrEmpty(dup.Rule.Name) ? dup.Rule.SourceName : dup.Rule.Name) + "）。";
				LastError = error;
				return false;
			}
		}
		if (error.Length > 0) return false;
		if (string.IsNullOrEmpty(rule.Id)) { error = "这条源没有 Id，无法保存。"; return false; }
		lock (Gate)
		{
			try
			{
				List<ScrapeRuleEntry> entries = ReadEntries(true);
				ScrapeRuleInfo info = BuildInfos().FirstOrDefault(x => x.Rule != null && x.Rule.Id == rule.Id);
				if (info == null) { error = "找不到这条源（可能已被删除）。"; return false; }

				ScrapeRuleEntry e;
				bool remove = false;
				if (info.IsBuiltin && info.Base != null)
				{
					// 内置：只存和内置默认不同的字段；全部相同且启用 → 等效于恢复默认，直接删掉覆盖项
					e = DiffEntry(info.Base, rule, rule.Id);
					if (e == null && rule.Enabled) remove = true;
					else
					{
						if (e == null) e = new ScrapeRuleEntry { Id = rule.Id };
						e.Enabled = rule.Enabled ? (bool?)null : false;
					}
				}
				else
				{
					e = EntryFromRule(rule, rule.Id);
					if (!rule.Enabled) e.Enabled = false;
				}

				if (remove) RemoveEntry(entries, rule.Id);
				else Upsert(entries, e);
				WriteEntries(entries);
				_cache = null;
				LastError = "";
			}
			catch (Exception ex)
			{
				error = "保存失败：" + ex.Message;
				LastError = error;
				return false;
			}
		}
		RaiseChanged();
		return true;
	}

	/// <summary>删除一条源：内置源不真删，改成 enabled=false（可再启用）；自建源直接删掉。</summary>
	public static bool Remove(string id, out string error)
	{
		error = "";
		if (string.IsNullOrEmpty(id)) { error = "Id 为空。"; return false; }
		lock (Gate)
		{
			try
			{
				List<ScrapeRuleEntry> entries = ReadEntries(true);
				ScrapeRuleInfo info = BuildInfos().FirstOrDefault(x => x.Rule != null && x.Rule.Id == id);
				if (info == null) { error = "找不到这条源。"; return false; }
				if (info.IsBuiltin)
				{
					ScrapeRuleEntry e = entries.FirstOrDefault(x => x != null && x.Id == id);
					if (e == null)
					{
						e = new ScrapeRuleEntry { Id = id };
						entries.Add(e);
					}
					e.Enabled = false;
				}
				else
				{
					RemoveEntry(entries, id);
				}
				WriteEntries(entries);
				_cache = null;
				LastError = "";
			}
			catch (Exception ex)
			{
				error = "保存失败：" + ex.Message;
				LastError = error;
				return false;
			}
		}
		RaiseChanged();
		return true;
	}

	/// <summary>恢复内置默认：删掉 XY\抓取源.json 里这条源的覆盖项（自建源等同删除）。</summary>
	public static bool Reset(string id, out string error)
	{
		error = "";
		if (string.IsNullOrEmpty(id)) { error = "Id 为空。"; return false; }
		lock (Gate)
		{
			try
			{
				List<ScrapeRuleEntry> entries = ReadEntries(true);
				RemoveEntry(entries, id);
				List<string> hiddenSrc = ReadHiddenSources();
				hiddenSrc.Remove(id);
				WriteAll(entries, ReadHiddenKinds(), hiddenSrc);
				_cache = null;
				LastError = "";
			}
			catch (Exception ex)
			{
				error = "保存失败：" + ex.Message;
				LastError = error;
				return false;
			}
		}
		RaiseChanged();
		return true;
	}

	// ---------------- 校验 / 模板 ----------------

	/// <summary>
	/// 校验一条规则能否用于多源抓取。错误文本非空 = 不能保存/测试。
	/// 列表页的「列表正则」可有可无；正文正则必须能取出 (?&lt;value&gt;...)（或内置的 zodiac/tails）。
	/// </summary>
	public static string Validate(ScrapeRule rule)
	{
		if (rule == null) return "规则为空。";
		if (string.IsNullOrWhiteSpace(rule.Name)) return "名称不能为空。";
		if (string.IsNullOrWhiteSpace(rule.Kind)) return "类型不能为空（如 一肖 / 七尾 / 自定义-文字）。";
		string url = (rule.Url ?? "").Trim();
		if (url.Length == 0) return "网址不能为空。";
		string urlError;
		if (!SourceScraper.IsAllowedUrl(url, out urlError)) return urlError + "。";
		if (string.IsNullOrWhiteSpace(rule.ItemPattern))
			return "正文正则不能为空：要用 (?<value>...) 命名组把要统计的值括起来。";

		string enc = (rule.Encoding ?? "").Trim();
		if (enc.Length > 0
			&& !enc.Equals("auto", StringComparison.OrdinalIgnoreCase)
			&& !enc.Equals("自动", StringComparison.Ordinal)
			&& !enc.Equals("utf-8", StringComparison.OrdinalIgnoreCase)
			&& !enc.Equals("utf8", StringComparison.OrdinalIgnoreCase)
			&& !enc.Equals("gbk", StringComparison.OrdinalIgnoreCase)
			&& !enc.Equals("gb2312", StringComparison.OrdinalIgnoreCase)
			&& !enc.Equals("gb18030", StringComparison.OrdinalIgnoreCase))
			return "编码只支持 自动 / utf-8 / gbk / gb18030。";

		try
		{
			if (!string.IsNullOrWhiteSpace(rule.ListPattern))
			{
				Regex list = new Regex(rule.ListPattern);
				bool hasUrl = HasGroup(list, "url") || list.GetGroupNumbers().Any(n => n > 0);
				if (!hasUrl) return "列表正则里要有 (?<url>...) 命名组（或用第 1 个括号分组取链接）。";
			}
		}
		catch (Exception ex)
		{
			return "列表正则无效：" + ex.Message;
		}

		try
		{
			Regex item = new Regex(rule.ItemPattern);
			if (!HasGroup(item, "value") && !HasGroup(item, "zodiac") && !HasGroup(item, "tails"))
				return "正文正则里要有 (?<value>...) 命名组（内置的一肖/七尾也可用 (?<zodiac>...) / (?<tails>...)）。";
		}
		catch (Exception ex)
		{
			return "正文正则无效：" + ex.Message;
		}

		try
		{
			if (!string.IsNullOrWhiteSpace(rule.ContentPattern))
			{
				Regex content = new Regex(rule.ContentPattern);
				if (!content.GetGroupNumbers().Any(n => n > 0))
					return "正文截取正则至少要有 1 个括号分组，用来截出正文。";
			}
		}
		catch (Exception ex)
		{
			return "正文截取正则无效：" + ex.Message;
		}
		return "";
	}

	/// <summary>
	/// 新建源时的模板：一肖 / 七尾 各给一份能直接跑的内置正则（网址、名称留空）。
	/// 其它类型返回空白规则，正则由用户自己填。
	/// </summary>
	public static ScrapeRule TemplateFor(string kind)
	{
		ScrapeRule t = new ScrapeRule { Kind = kind ?? "" };
		List<ScrapeRule> all = ScrapeRule.Builtin();
		ScrapeRule src = null;
		if (string.Equals(kind, "七尾", StringComparison.Ordinal))
			src = all.FirstOrDefault(x => x.Id == "am822-7w");
		else if (string.Equals(kind, "一肖", StringComparison.Ordinal))
			src = all.FirstOrDefault(x => x.Id == "am1x");
		if (src == null) return t;

		// 模板只带「详情页」的正文规则，不带 ListPattern —— 用户填的大多是单页；
		// 要抓列表页时再自己填「列表正则」，帮助里写着。
		t.ItemPattern = src.ItemPattern;
		t.ContentPattern = src.ContentPattern;
		t.Marker = src.Marker;
		t.PeriodPattern = src.PeriodPattern;
		t.ValueLength = src.ValueLength;
		t.Universe = src.Universe;
		t.StatsTitle = src.StatsTitle;
		t.TheoryPct = src.TheoryPct;
		t.TheoryLabel = src.TheoryLabel;
		t.Headers = src.Headers;
		t.Cookies = src.Cookies;
		t.Encoding = src.Encoding;
		t.UseWebView = src.UseWebView;
		t.RetryCount = src.RetryCount;
		return t;
	}

	/// <summary>规则状态（管理页显示「内置 / 已改 / 自建」+ 是否禁用）。</summary>
	public sealed class ScrapeRuleInfo
	{
		public ScrapeRule Rule { get; set; }
		/// <summary>覆盖前的基线（内置规则 = 代码里的默认值；自建规则为空）。</summary>
		public ScrapeRule Base { get; set; }
		public bool IsBuiltin { get; set; }
		public bool IsCustom { get; set; }
		public bool IsDisabled { get; set; }
		/// <summary>内置规则被改过（有一个以上字段和内置默认不同）。</summary>
		public bool IsModified { get; set; }

		public string Badge
		{
			get
			{
				string s = IsBuiltin ? (IsModified ? "已改" : "内置") : "自建";
				if (IsDisabled) s += "·已禁用";
				return s;
			}
		}
	}

	// ---------------- 文件模型 ----------------

	/// <summary>XY\抓取源.json 的根对象。</summary>
	public sealed class ScrapeRuleFile
	{
		public int Version { get; set; } = ScrapeRuleStore.Version;
		public List<ScrapeRuleEntry> Rules { get; set; } = new List<ScrapeRuleEntry>();
		/// <summary>被用户整类删除的类型名（内置类型也靠这个隐藏，不写死代码）。</summary>
		public List<string> HiddenKinds { get; set; } = new List<string>();
		/// <summary>被用户单条删除的内置源 Id（删除=从列表隐藏，可用「恢复内置默认」找回）。</summary>
		public List<string> HiddenSources { get; set; } = new List<string>();
	}

	/// <summary>
	/// 一条用户覆盖（只写非 null 字段；null = 用内置/模板默认值）。
	/// 除了界面上能编辑的字段，也保留内置规则里的其它字段，老存档迁移时不会丢配置。
	/// </summary>
	public sealed class ScrapeRuleEntry
	{
		public string Id { get; set; }
		public string Name { get; set; }
		public string Url { get; set; }
		public string Kind { get; set; }
		public string ListPattern { get; set; }
		public string ItemPattern { get; set; }
		public string ItemPattern2 { get; set; }
		public string ContentPattern { get; set; }
		public string Marker { get; set; }
		public string SourceName { get; set; }
		public string PeriodPattern { get; set; }
		public string StopKeyword { get; set; }
		public string StopKeyword2 { get; set; }
		public string ListNext { get; set; }
		public string Url2 { get; set; }
		public string Universe { get; set; }
		public string StatsTitle { get; set; }
		public string TheoryLabel { get; set; }
		public string Headers { get; set; }
		public string Cookies { get; set; }
		public string Encoding { get; set; }
		public string Notes { get; set; }
		public bool? UseWebView { get; set; }
		public int? RetryCount { get; set; }
		public int? ValueLength { get; set; }
		public int? ListMaxPages { get; set; }
		public double? TheoryPct { get; set; }
		public bool? KeyByPeriod { get; set; }
		public bool? Enabled { get; set; }
	}

	// ---------------- 合并 ----------------

	private static List<ScrapeRule> Enabled(List<ScrapeRuleInfo> infos)
	{
		return infos.Where(x => x != null && x.Rule != null && x.Rule.Enabled)
			.Select(x => x.Rule).ToList();
	}

	private static List<ScrapeRuleInfo> BuildInfos()
	{
		List<ScrapeRuleInfo> list = new List<ScrapeRuleInfo>();
		try
		{
			foreach (ScrapeRule b in ScrapeRule.Builtin())
			{
				if (b == null) continue;
				list.Add(new ScrapeRuleInfo
				{
					Rule = b.Clone(),
					Base = b.Clone(),
					IsBuiltin = true,
					IsCustom = false
				});
			}

			List<ScrapeRuleEntry> entries = ReadEntries(true);
			foreach (ScrapeRuleEntry entry in entries)
			{
				if (entry == null || string.IsNullOrEmpty(entry.Id)) continue;
				// 用户要求：49论坛那批类型（yue-*）彻底不加载，老的存档也不再生效
				if (entry.Id.StartsWith("yue-", StringComparison.Ordinal)) continue;
				ScrapeRuleInfo info = list.FirstOrDefault(x => x.Rule != null && x.Rule.Id == entry.Id)
					?? list.FirstOrDefault(x => x.IsBuiltin && x.Base != null && x.Base.Id == entry.Id);
				if (info == null)
				{
					// 内置里已经没有这个 Id（或老存档里多出来的规则）→ 当自建源，用类型模板兜底
					ScrapeRule r = TemplateFor(entry.Kind ?? "");
					r.Id = entry.Id;
					r.Name = entry.Name ?? ("自建源 " + entry.Id);
					ApplyEntry(r, entry);
					if (string.IsNullOrEmpty(r.Kind) && !string.IsNullOrEmpty(entry.Kind)) r.Kind = entry.Kind;
					info = new ScrapeRuleInfo { Rule = r, Base = null, IsBuiltin = false, IsCustom = true };
					list.Add(info);
				}
				else
				{
					ApplyEntry(info.Rule, entry);
				}
				info.IsDisabled = entry.Enabled == false;
				info.Rule.Enabled = !info.IsDisabled;
				if (info.IsBuiltin && info.Base != null)
					info.IsModified = DiffEntry(info.Base, info.Rule, info.Rule.Id) != null;
			}
		}
		catch (Exception ex)
		{
			LastError = "读取抓取源失败：" + ex.Message;
		}
		// 用户整类删除过的类型名（写在 抓取源.json 的 hiddenKinds 里），列表里不再出现
		try
		{
			List<string> hidden = ReadHiddenKinds();
			if (hidden.Count > 0)
				list.RemoveAll(x => x != null && x.Rule != null && !string.IsNullOrEmpty(x.Rule.Kind) && hidden.Contains(x.Rule.Kind.Trim()));
		}
		catch { }
		// 用户单条删除过的内置源（hiddenSources）也不出现
		try
		{
			List<string> hiddenSrc = ReadHiddenSources();
			if (hiddenSrc.Count > 0)
				list.RemoveAll(x => x != null && x.Rule != null && hiddenSrc.Contains(x.Rule.Id));
		}
		catch { }
		// 同一网址（归一化后）只保留一条：历史遗留的重复源在这里合并掉，优先保留启用的
		try
		{
			Dictionary<string, int> seen = new Dictionary<string, int>(StringComparer.Ordinal);
			List<ScrapeRuleInfo> keep = new List<ScrapeRuleInfo>();
			foreach (ScrapeRuleInfo info in list)
			{
				ScrapeRule rr = info != null ? info.Rule : null;
				string ukey = rr != null ? NormUrl(rr.Url) : "";
				string kkey = rr != null ? (rr.Kind ?? "").Trim().ToLowerInvariant() : "";
				// 同网址 + 同类型 才合并；同网址不同类型（一肖中特/二肖中特/平特一肖等共用列表页）必须都保留
				string key = ukey.Length == 0 ? "" : (ukey + "|" + kkey);
				if (key.Length == 0) { keep.Add(info); continue; }
				int at;
				if (!seen.TryGetValue(key, out at))
				{
					seen[key] = keep.Count;
					keep.Add(info);
				}
				else
				{
					ScrapeRuleInfo old = keep[at];
					bool oldOff = old == null || old.IsDisabled;
					bool newOn = info != null && !info.IsDisabled;
					if (oldOff && newOn) { keep[at] = info; }
				}
			}
			list = keep;
		}
		catch { }
		return list;
	}

	/// <summary>读取 抓取源.json 里的 hiddenKinds（整类删除的类型名）。</summary>
	private static List<string> ReadHiddenKinds()
	{
		List<string> list = new List<string>();
		try
		{
			string path = FilePath;
			if (!File.Exists(path)) return list;
			string json = File.ReadAllText(path, Encoding.UTF8);
			ScrapeRuleFile f = JsonSerializer.Deserialize<ScrapeRuleFile>(json, JsonOpt);
			if (f != null && f.HiddenKinds != null)
			{
				foreach (string k in f.HiddenKinds)
				{
					string kk = (k ?? "").Trim();
					if (kk.Length > 0 && !list.Contains(kk)) list.Add(kk);
				}
			}
		}
		catch { }
		return list;
	}

	/// <summary>读取 抓取源.json 里的 hiddenSources（被单条删除的内置源 Id）。</summary>
	private static List<string> ReadHiddenSources()
	{
		List<string> list = new List<string>();
		try
		{
			string path = FilePath;
			if (!File.Exists(path)) return list;
			string json = File.ReadAllText(path, Encoding.UTF8);
			ScrapeRuleFile f = JsonSerializer.Deserialize<ScrapeRuleFile>(json, JsonOpt);
			if (f != null && f.HiddenSources != null)
			{
				foreach (string k in f.HiddenSources)
				{
					string kk = (k ?? "").Trim();
					if (kk.Length > 0 && !list.Contains(kk)) list.Add(kk);
				}
			}
		}
		catch { }
		return list;
	}

	/// <summary>删除一条内置源：从列表隐藏（写 hiddenSources，并清掉它的覆盖项），可用「恢复内置默认」找回。</summary>
	public static bool HideSource(string id, out string error)
	{
		error = "";
		if (string.IsNullOrEmpty(id)) { error = "Id 为空。"; return false; }
		lock (Gate)
		{
			try
			{
				List<string> hidden = ReadHiddenSources();
				if (!hidden.Contains(id)) hidden.Add(id);
				List<ScrapeRuleEntry> entries = ReadEntries(true);
				RemoveEntry(entries, id);
				WriteAll(entries, ReadHiddenKinds(), hidden);
				_cache = null;
				LastError = "";
			}
			catch (Exception ex)
			{
				error = "保存失败：" + ex.Message;
				LastError = error;
				return false;
			}
		}
		RaiseChanged();
		return true;
	}

	/// <summary>恢复内置默认：清掉所有内置隐藏（hiddenKinds / hiddenSources）和内置覆盖项；自建源保留。</summary>
	public static bool ResetAllBuiltin(out string error)
	{
		error = "";
		lock (Gate)
		{
			try
			{
				List<ScrapeRuleEntry> entries = ReadEntries(true);
				List<string> builtinIds = new List<string>();
				foreach (ScrapeRule b in ScrapeRule.Builtin())
				{
					if (b != null && !string.IsNullOrEmpty(b.Id)) builtinIds.Add(b.Id);
				}
				entries.RemoveAll(x => x != null && builtinIds.Contains(x.Id));
				WriteAll(entries, new List<string>(), new List<string>());
				_cache = null;
				LastError = "";
			}
			catch (Exception ex)
			{
				error = "保存失败：" + ex.Message;
				LastError = error;
				return false;
			}
		}
		RaiseChanged();
		return true;
	}

	/// <summary>把某个类型整类隐藏（删除类型用；内置类型也生效，写入 hiddenKinds）。</summary>
	public static void HideKind(string kind)
	{
		try
		{
			string kk = (kind ?? "").Trim();
			if (kk.Length == 0) return;
			lock (Gate)
			{
				List<string> hidden = ReadHiddenKinds();
				if (!hidden.Contains(kk)) hidden.Add(kk);
				List<ScrapeRuleEntry> entries = ReadEntries(true);
				WriteEntriesWithHidden(entries, hidden);
				_cache = null;
			}
			RaiseChanged();
		}
		catch { }
	}

	/// <summary>重新出现某个类型时（新增/修改该类型来源、新建同名类型）从隐藏列表移除。</summary>
	public static void UnhideKind(string kind)
	{
		try
		{
			string kk = (kind ?? "").Trim();
			if (kk.Length == 0) return;
			lock (Gate)
			{
				List<string> hidden = ReadHiddenKinds();
				if (hidden.Remove(kk))
				{
					List<ScrapeRuleEntry> entries = ReadEntries(true);
					WriteEntriesWithHidden(entries, hidden);
					_cache = null;
				}
			}
		}
		catch { }
	}

	private static void WriteEntriesWithHidden(List<ScrapeRuleEntry> entries, List<string> hidden)
	{
		WriteAll(entries, hidden ?? new List<string>(), ReadHiddenSources());
	}

	private static void WriteAll(List<ScrapeRuleEntry> entries, List<string> hiddenKinds, List<string> hiddenSources)
	{
		string path = FilePath;
		string dir = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
		ScrapeRuleFile f = new ScrapeRuleFile
		{
			Version = Version,
			Rules = entries ?? new List<ScrapeRuleEntry>(),
			HiddenKinds = hiddenKinds ?? new List<string>(),
			HiddenSources = hiddenSources ?? new List<string>()
		};
		File.WriteAllText(path, JsonSerializer.Serialize(f, JsonOpt), new UTF8Encoding(false));
		AutoBackup();
	}

	private static List<ScrapeRuleEntry> ReadEntries(bool allowMigrate)
	{
		try
		{
			string path = FilePath;
			if (!File.Exists(path))
			{
				if (!allowMigrate) return new List<ScrapeRuleEntry>();
				List<ScrapeRuleEntry> migrated = MigrateLegacy();
				if (migrated.Count > 0) WriteEntries(migrated);
				return migrated;
			}
			string json = File.ReadAllText(path, Encoding.UTF8);
			ScrapeRuleFile f = JsonSerializer.Deserialize<ScrapeRuleFile>(json, JsonOpt);
			List<ScrapeRuleEntry> list = f != null && f.Rules != null ? f.Rules : new List<ScrapeRuleEntry>();
			list.RemoveAll(x => x == null || string.IsNullOrEmpty(x.Id));
			return list;
		}
		catch (Exception ex)
		{
			LastError = "读取 " + FilePath + " 失败：" + ex.Message;
			return new List<ScrapeRuleEntry>();
		}
	}

	private static void WriteEntries(List<ScrapeRuleEntry> entries)
	{
		string path = FilePath;
		string dir = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
		ScrapeRuleFile f = new ScrapeRuleFile
		{
			Version = Version,
			Rules = entries ?? new List<ScrapeRuleEntry>(),
			HiddenKinds = ReadHiddenKinds(),
			HiddenSources = ReadHiddenSources()
		};
		File.WriteAllText(path, JsonSerializer.Serialize(f, JsonOpt), new UTF8Encoding(false));
		AutoBackup();
	}

	/// <summary>
	/// 老版本把规则存在 AppData\scrape_rules.json（ScrapePage 的「规则」JSON 直接编辑这个文件）。
	/// 第一次读抓取源.json（文件不存在）时，把老存档里和内置不同的部分搬进新文件：
	/// 老用户改过的地址/正则不会丢，没改过的继续跟内置升级。
	/// </summary>
	private static List<ScrapeRuleEntry> MigrateLegacy()
	{
		List<ScrapeRuleEntry> result = new List<ScrapeRuleEntry>();
		List<ScrapeRule> legacy = null;
		try
		{
			string p = ScrapeRule.FilePath;
			if (File.Exists(p))
			{
				string json = File.ReadAllText(p, Encoding.UTF8);
				legacy = JsonSerializer.Deserialize<List<ScrapeRule>>(json);
			}
		}
		catch
		{
			return result;
		}
		if (legacy == null || legacy.Count == 0) return result;

		List<ScrapeRule> builtins = ScrapeRule.Builtin();
		Dictionary<string, ScrapeRuleEntry> byId = new Dictionary<string, ScrapeRuleEntry>();
		foreach (ScrapeRule lr in legacy)
		{
			if (lr == null || string.IsNullOrWhiteSpace(lr.Name)) continue;
			ScrapeRule b = builtins.FirstOrDefault(x => string.Equals(x.Name, lr.Name, StringComparison.Ordinal));
			// 老存档里的 Kind 可能是空（后来才加的字段）：按老版本 ScrapeRule.Load 的规则补上，
			// 否则迁移会把「一肖」源的类型写成空、从统计页来源列表里消失。
			if (b != null && string.IsNullOrEmpty(lr.Kind) && !string.IsNullOrEmpty(b.Kind)) lr.Kind = b.Kind;
			// RetryCount 也是后加的字段：老文件没有它时反序列化是 0，别把升级后的默认重试吃掉
			if (lr.RetryCount <= 0) lr.RetryCount = 1;
			ScrapeRuleEntry e = b != null
				? DiffEntry(b, lr, b.Id)
				: EntryFromRule(lr, LegacyId(lr.Name));
			if (e != null) byId[e.Id] = e;
		}
		result.AddRange(byId.Values);
		return result;
	}

	private static string LegacyId(string name)
	{
		uint h = 2166136261;
		foreach (char c in name ?? "")
		{
			h ^= c;
			h *= 16777619;
		}
		return "legacy-" + h.ToString("x8");
	}

	// ---------------- 字段复制 / diff ----------------

	private static ScrapeRuleEntry DiffEntry(ScrapeRule b, ScrapeRule e, string id)
	{
		ScrapeRuleEntry d = new ScrapeRuleEntry { Id = id };
		bool any = false;

		void S(string a, string c, Action<string> set)
		{
			if (!string.Equals(a ?? "", c ?? "", StringComparison.Ordinal))
			{
				set(c);
				any = true;
			}
		}

		S(b.Name, e.Name, v => d.Name = v);
		S(b.Url, e.Url, v => d.Url = v);
		S(b.Kind, e.Kind, v => d.Kind = v);
		S(b.ListPattern, e.ListPattern, v => d.ListPattern = v);
		S(b.ItemPattern, e.ItemPattern, v => d.ItemPattern = v);
		S(b.ItemPattern2, e.ItemPattern2, v => d.ItemPattern2 = v);
		S(b.ContentPattern, e.ContentPattern, v => d.ContentPattern = v);
		S(b.Marker, e.Marker, v => d.Marker = v);
		S(b.SourceName, e.SourceName, v => d.SourceName = v);
		S(b.PeriodPattern, e.PeriodPattern, v => d.PeriodPattern = v);
		S(b.StopKeyword, e.StopKeyword, v => d.StopKeyword = v);
		S(b.StopKeyword2, e.StopKeyword2, v => d.StopKeyword2 = v);
		S(b.ListNext, e.ListNext, v => d.ListNext = v);
		S(b.Url2, e.Url2, v => d.Url2 = v);
		S(b.Universe, e.Universe, v => d.Universe = v);
		S(b.StatsTitle, e.StatsTitle, v => d.StatsTitle = v);
		S(b.TheoryLabel, e.TheoryLabel, v => d.TheoryLabel = v);
		S(b.Headers, e.Headers, v => d.Headers = v);
		S(b.Cookies, e.Cookies, v => d.Cookies = v);
		S(b.Encoding, e.Encoding, v => d.Encoding = v);
		S(b.Notes, e.Notes, v => d.Notes = v);

		if (b.UseWebView != e.UseWebView) { d.UseWebView = e.UseWebView; any = true; }
		if (b.RetryCount != e.RetryCount) { d.RetryCount = e.RetryCount; any = true; }
		if (b.ValueLength != e.ValueLength) { d.ValueLength = e.ValueLength; any = true; }
		if (b.ListMaxPages != e.ListMaxPages) { d.ListMaxPages = e.ListMaxPages; any = true; }
		if (Math.Abs(b.TheoryPct - e.TheoryPct) > 0.0001) { d.TheoryPct = e.TheoryPct; any = true; }
		if (b.KeyByPeriod != e.KeyByPeriod) { d.KeyByPeriod = e.KeyByPeriod; any = true; }
		if (!e.Enabled) { d.Enabled = false; any = true; }
		return any ? d : null;
	}

	private static ScrapeRuleEntry EntryFromRule(ScrapeRule r, string id)
	{
		ScrapeRuleEntry e = new ScrapeRuleEntry { Id = id };
		e.Name = r.Name ?? "";
		e.Url = r.Url ?? "";
		e.Kind = r.Kind ?? "";
		if (!string.IsNullOrEmpty(r.ListPattern)) e.ListPattern = r.ListPattern;
		if (!string.IsNullOrEmpty(r.ItemPattern)) e.ItemPattern = r.ItemPattern;
		if (!string.IsNullOrEmpty(r.ItemPattern2)) e.ItemPattern2 = r.ItemPattern2;
		if (!string.IsNullOrEmpty(r.ContentPattern)) e.ContentPattern = r.ContentPattern;
		if (!string.IsNullOrEmpty(r.Marker)) e.Marker = r.Marker;
		if (!string.IsNullOrEmpty(r.SourceName)) e.SourceName = r.SourceName;
		if (!string.IsNullOrEmpty(r.PeriodPattern)) e.PeriodPattern = r.PeriodPattern;
		if (!string.IsNullOrEmpty(r.StopKeyword)) e.StopKeyword = r.StopKeyword;
		if (!string.IsNullOrEmpty(r.StopKeyword2)) e.StopKeyword2 = r.StopKeyword2;
		if (!string.IsNullOrEmpty(r.ListNext)) e.ListNext = r.ListNext;
		if (!string.IsNullOrEmpty(r.Url2)) e.Url2 = r.Url2;
		if (!string.IsNullOrEmpty(r.Universe)) e.Universe = r.Universe;
		if (!string.IsNullOrEmpty(r.StatsTitle)) e.StatsTitle = r.StatsTitle;
		if (!string.IsNullOrEmpty(r.TheoryLabel)) e.TheoryLabel = r.TheoryLabel;
		if (!string.IsNullOrEmpty(r.Headers)) e.Headers = r.Headers;
		if (!string.IsNullOrEmpty(r.Cookies)) e.Cookies = r.Cookies;
		if (!string.IsNullOrEmpty(r.Encoding)) e.Encoding = r.Encoding;
		if (!string.IsNullOrEmpty(r.Notes)) e.Notes = r.Notes;
		if (r.UseWebView) e.UseWebView = true;
		if (r.RetryCount != 1) e.RetryCount = r.RetryCount;
		if (r.ValueLength != 0) e.ValueLength = r.ValueLength;
		if (r.ListMaxPages != 30) e.ListMaxPages = r.ListMaxPages;
		if (Math.Abs(r.TheoryPct - 33.33) > 0.0001) e.TheoryPct = r.TheoryPct;
		if (r.KeyByPeriod) e.KeyByPeriod = true;
		if (!r.Enabled) e.Enabled = false;
		return e;
	}

	private static void ApplyEntry(ScrapeRule r, ScrapeRuleEntry e)
	{
		if (r == null || e == null) return;
		if (e.Name != null) r.Name = e.Name;
		if (e.Url != null) r.Url = e.Url;
		if (e.Kind != null) r.Kind = e.Kind;
		if (e.ListPattern != null) r.ListPattern = e.ListPattern;
		if (e.ItemPattern != null) r.ItemPattern = e.ItemPattern;
		if (e.ItemPattern2 != null) r.ItemPattern2 = e.ItemPattern2;
		if (e.ContentPattern != null) r.ContentPattern = e.ContentPattern;
		if (e.Marker != null) r.Marker = e.Marker;
		if (e.SourceName != null) r.SourceName = e.SourceName;
		if (e.PeriodPattern != null) r.PeriodPattern = e.PeriodPattern;
		if (e.StopKeyword != null) r.StopKeyword = e.StopKeyword;
		if (e.StopKeyword2 != null) r.StopKeyword2 = e.StopKeyword2;
		if (e.ListNext != null) r.ListNext = e.ListNext;
		if (e.Url2 != null) r.Url2 = e.Url2;
		if (e.Universe != null) r.Universe = e.Universe;
		if (e.StatsTitle != null) r.StatsTitle = e.StatsTitle;
		if (e.TheoryLabel != null) r.TheoryLabel = e.TheoryLabel;
		if (e.Headers != null) r.Headers = e.Headers;
		if (e.Cookies != null) r.Cookies = e.Cookies;
		if (e.Encoding != null) r.Encoding = e.Encoding;
		if (e.Notes != null) r.Notes = e.Notes;
		if (e.UseWebView.HasValue) r.UseWebView = e.UseWebView.Value;
		if (e.RetryCount.HasValue) r.RetryCount = e.RetryCount.Value;
		if (e.ValueLength.HasValue) r.ValueLength = e.ValueLength.Value;
		if (e.ListMaxPages.HasValue) r.ListMaxPages = e.ListMaxPages.Value;
		if (e.TheoryPct.HasValue) r.TheoryPct = e.TheoryPct.Value;
		if (e.KeyByPeriod.HasValue) r.KeyByPeriod = e.KeyByPeriod.Value;
		if (e.Enabled.HasValue) r.Enabled = e.Enabled.Value;
	}

	// ---------------- 小工具 ----------------

	private static bool HasGroup(Regex re, string name)
	{
		if (re == null || string.IsNullOrEmpty(name)) return false;
		try { return re.GetGroupNames().Any(x => string.Equals(x, name, StringComparison.Ordinal)); }
		catch { return false; }
	}

	private static bool IsIdUsed(List<ScrapeRuleEntry> entries, string id)
	{
		return entries.Any(x => x != null && string.Equals(x.Id, id, StringComparison.Ordinal));
	}

	private static string NewCustomId(List<ScrapeRuleEntry> entries)
	{
		HashSet<string> used = new HashSet<string>(StringComparer.Ordinal);
		foreach (ScrapeRuleEntry e in entries) if (e != null && e.Id != null) used.Add(e.Id);
		foreach (ScrapeRule b in ScrapeRule.Builtin()) if (b != null && b.Id != null) used.Add(b.Id);
		for (int i = 0; i < 100; i++)
		{
			string id = "c-" + Guid.NewGuid().ToString("N").Substring(0, 8);
			if (!used.Contains(id)) return id;
		}
		return "c-" + DateTime.Now.ToString("yyyyMMddHHmmssfff");
	}

	private static void Upsert(List<ScrapeRuleEntry> entries, ScrapeRuleEntry e)
	{
		if (e == null) return;
		int i = entries.FindIndex(x => x != null && string.Equals(x.Id, e.Id, StringComparison.Ordinal));
		if (i >= 0) entries[i] = e;
		else entries.Add(e);
	}

	private static void RemoveEntry(List<ScrapeRuleEntry> entries, string id)
	{
		entries.RemoveAll(x => x == null || string.Equals(x.Id, id, StringComparison.Ordinal));
	}

	/// <summary>外部叫它立即自动备份一次（App 启动/打开抓取源页时）。</summary>
	public static void BackupNow()
	{
		try { AutoBackup(); } catch { }
	}

	/// <summary>
	/// 每次抓取源增/删/改后自动备份：所有类型仍在一个配置文件里，但文件名带日期
	/// （XY\配置\抓取源_备份_yyyy-MM-dd.json），一天一个文件，方便分辨。
	/// </summary>
	private static void AutoBackup()
	{
		try
		{
			string src = FilePath;
			if (!System.IO.File.Exists(src)) return;
			System.IO.Directory.CreateDirectory(XyDirs.ConfigDir);
			string todayName = "抓取源_备份_" + DateTime.Now.ToString("yyyy-MM-dd") + ".json";
			string dst = XyDirs.Cfg(todayName);
			System.IO.File.Copy(src, dst, true);
			// 用户要求：保存时把旧的删掉 —— 旧的带日期备份也只保留最新这一份
			try
			{
				foreach (string oldBk in System.IO.Directory.GetFiles(XyDirs.ConfigDir, "抓取源_备份_*.json"))
				{
					try
					{
						if (!string.Equals(System.IO.Path.GetFileName(oldBk), todayName, StringComparison.OrdinalIgnoreCase)) System.IO.File.Delete(oldBk);
					}
					catch { }
				}
			}
			catch { }
			// 清理旧版无日期/按时间拆的备份（所有类型都已在带日期的文件里）
			try
			{
				string oldAuto = XyDirs.Cfg("抓取源_自动备份.json");
				if (System.IO.File.Exists(oldAuto)) System.IO.File.Delete(oldAuto);
				string oldFixed = XyDirs.Cfg("抓取源_备份.json");
				if (System.IO.File.Exists(oldFixed)) System.IO.File.Delete(oldFixed);
				foreach (string old in System.IO.Directory.GetFiles(XyDirs.ConfigDir, "抓取源_导出_*.json"))
				{
					try { System.IO.File.Delete(old); } catch { }
				}
			}
			catch { }
		}
		catch { }
	}

	private static void RaiseChanged()
	{
		try { AutoBackup(); } catch { }
		try { Changed?.Invoke(); }
		catch
		{
		}
	}
}
