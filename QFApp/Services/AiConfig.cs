using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>
/// AI 的「远程配置」（OTA）：不重新打包也能更新提示词 / 抓取提示词 / 关键词 / op 白名单。
///
/// 三层（后者覆盖前者）：
///   1. 代码里的内置默认（<see cref="AiKnowledge"/>：系统提示词、抓取提示词、关键词、op 白名单）；
///   2. XY\AI配置.json —— 已经下载下来的那份，启动/AI 页手动刷新时原子替换；
///   3. 远端 ai.json —— 默认 https://raw.githubusercontent.com/xiaobosjds/qfdl/main/ai.json，
///      可用 XY\AI更新.ini 的 Url=（也认 地址=）覆盖；file:// 或本地路径也支持（台架/自测用）。
///
/// 配置结构（字段都可缺省，缺省就用内置默认）：
/// <code>
/// {
///   "version": 3,
///   "systemPrompt": "……",
///   "grabPrompt": "……",
///   "keywords": ["数据中心","定位","同位"],
///   "ops": ["latest","query"],
///   "updated": "2026-12-11"
/// }
/// </code>
///
/// 更新流程（静默、不弹窗）：12 秒超时 → 解析校验 → 版本比本地新才写盘（原子替换）→ 记一行日志。
/// 失败一律保留旧配置，只写 XY\AI配置.log，绝不弹窗、绝不挡启动。
/// 安全：prompt 超过 <see cref="MaxPromptChars"/> 字、非法 JSON、version 缺失 → 整份丢弃，保留旧配置。
/// </summary>
public static class AiConfig
{
	/// <summary>默认远端地址（仓库 xiaobosjds/qfdl 的 main 分支 ai.json）。</summary>
	public const string DefaultUrl = "https://raw.githubusercontent.com/xiaobosjds/qfdl/main/ai.json";

	/// <summary>拉取超时（秒）：拖太久就不等了，继续用现有配置。</summary>
	public const int TimeoutSeconds = 12;

	/// <summary>配置里单个 prompt 的长度上限（字）。超了就当非法配置，保留旧配置。</summary>
	public const int MaxPromptChars = 20000;

	/// <summary>内置配置的版本号：没有 XY\AI配置.json 时，远端 version 比这个大才写盘。</summary>
	public const int BuiltinVersion = 1;

	// ------------------------------------------------------------------ 路径

	/// <summary>已下载的配置：XY\AI配置.json。</summary>
	public static string FilePath
	{
		get { return XyDirs.Cfg("AI配置.json"); }
	}

	/// <summary>更新设置：XY\AI更新.ini（只有一行 Url= 也行）。</summary>
	public static string IniPath
	{
		get { return Path.Combine(XyDirs.Root, "AI更新.ini"); }
	}

	/// <summary>更新记录：XY\AI配置.log（一次更新一行）。</summary>
	public static string LogPath
	{
		get { return XyDirs.Cfg("AI配置.log"); }
	}

	// ------------------------------------------------------------------ 配置数据

	/// <summary>一份配置。字段都可能是 null/空（= 用内置默认）。</summary>
	public sealed class Data
	{
		/// <summary>版本号，必须 ≥1；比本地大才覆盖。</summary>
		public int Version;
		/// <summary>系统提示词（AiPage 发请求时的那条 system）。</summary>
		public string SystemPrompt;
		/// <summary>「📥 AI 抓数据」让模型写规则时用的提示词。</summary>
		public string GrabPrompt;
		/// <summary>关键词表（本领域词；用于判断问题是否落在本领域）。</summary>
		public List<string> Keywords;
		/// <summary>本机 &lt;&lt;RUN&gt;&gt; 允许的 op 白名单。</summary>
		public List<string> Ops;
		/// <summary>配置日期（只用于展示/排查）。</summary>
		public string Updated;
		/// <summary>远端抓取规则（OTA）：合并进 XY\抓取规则.json / 抓取源。</summary>
		public List<OtaScrapeRule> ScrapeRules = new List<OtaScrapeRule>();
		/// <summary>parseHints 原始 JSON（生肖表/标记词/跳过已开出/优先最长），由 ParseHints 实际使用。</summary>
		public string ParseHintsRaw = "";
	}

	// ------------------------------------------------------------------ 缓存

	private static readonly object Gate = new object();
	private static readonly HttpClient Http = CreateClient();
	private static Data _cache;
	private static bool _loaded;
	private static DateTime _stamp = DateTime.MinValue;

	private static HttpClient CreateClient()
	{
		HttpClientHandler handler = new HttpClientHandler();
		try { handler.AllowAutoRedirect = true; } catch { }
		HttpClient c = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(TimeoutSeconds) };
		try
		{
			c.DefaultRequestHeaders.UserAgent.ParseAdd("QFApp-AiConfig/1.0");
			c.DefaultRequestHeaders.CacheControl = new System.Net.Http.Headers.CacheControlHeaderValue { NoCache = true };
		}
		catch
		{
		}
		return c;
	}

	/// <summary>最近一次读/写失败的原因（排查用；界面不需要显示）。</summary>
	public static string LastError { get; private set; } = "";

	/// <summary>
	/// 当前生效的配置（XY\AI配置.json 有就用它）；没有/非法就返回 null，
	/// 调用方用内置默认兜底。文件被外部改过（时间戳变了）会自动重读。
	/// </summary>
	public static Data Current
	{
		get
		{
			lock (Gate)
			{
				string path = FilePath;
				DateTime stamp = Stamp(path);
				if (_loaded && stamp == _stamp) return _cache;
				_cache = ReadFile(path);
				_stamp = stamp;
				_loaded = true;
				return _cache;
			}
		}
	}

	/// <summary>丢掉内存缓存，下次取 Current 时重读文件（更新成功后自动做）。</summary>
	public static void Reload()
	{
		lock (Gate)
		{
			_loaded = false;
			_cache = null;
			_stamp = DateTime.MinValue;
		}
	}

	/// <summary>本地版本号：有配置就是配置的 version，没有就是 <see cref="BuiltinVersion"/>。</summary>
	public static int CurrentVersion
	{
		get
		{
			Data d = Current;
			return d != null && d.Version > 0 ? d.Version : BuiltinVersion;
		}
	}

	// ------------------------------------------------------------------ 四个「有则用、无则内置」

	/// <summary>系统提示词：配置有就用配置的，否则用内置那份。</summary>
	public static string SystemPromptOr(string fallback)
	{
		Data d = Current;
		string s = d != null ? (d.SystemPrompt ?? "").Trim() : "";
		return s.Length > 0 ? s : fallback;
	}

	/// <summary>抓取提示词：配置有就用配置的，否则用内置那份。</summary>
	public static string GrabPromptOr(string fallback)
	{
		Data d = Current;
		string s = d != null ? (d.GrabPrompt ?? "").Trim() : "";
		return s.Length > 0 ? s : fallback;
	}

	/// <summary>关键词表：配置有就用配置的，否则用内置那份。</summary>
	public static List<string> KeywordsOr(string[] fallback)
	{
		Data d = Current;
		if (d != null && d.Keywords != null && d.Keywords.Count > 0) return new List<string>(d.Keywords);
		return new List<string>(fallback ?? new string[0]);
	}

	/// <summary>op 白名单：配置有就用配置的，否则用内置那份。</summary>
	public static List<string> OpsOr(string[] fallback)
	{
		Data d = Current;
		if (d != null && d.Ops != null && d.Ops.Count > 0) return new List<string>(d.Ops);
		return new List<string>(fallback ?? new string[0]);
	}

	// ------------------------------------------------------------------ 远端地址（XY\AI更新.ini）

	/// <summary>远端地址：XY\AI更新.ini 里的 Url= 优先，没有就用 <see cref="DefaultUrl"/>。</summary>
	public static string Url
	{
		get
		{
			try
			{
				string path = IniPath;
				if (File.Exists(path))
				{
					foreach (string raw in File.ReadAllLines(path, Encoding.UTF8))
					{
						string line = (raw ?? "").Trim();
						if (line.Length == 0) continue;
						if (line[0] == ';' || line[0] == '#' || line[0] == '[') continue;
						int eq = line.IndexOf('=');
						if (eq <= 0) continue;
						string key = line.Substring(0, eq).Trim();
						if (!IsUrlKey(key)) continue;
						string val = line.Substring(eq + 1).Trim().Trim('"', '\'');
						if (val.Length > 0) return val;
					}
				}
			}
			catch
			{
			}
			return DefaultUrl;
		}
	}

	private static bool IsUrlKey(string key)
	{
		if (string.IsNullOrEmpty(key)) return false;
		if (string.Equals(key, "Url", StringComparison.OrdinalIgnoreCase)) return true;
		if (string.Equals(key, "地址", StringComparison.Ordinal)) return true;
		if (string.Equals(key, "配置地址", StringComparison.Ordinal)) return true;
		return false;
	}

	// ------------------------------------------------------------------ 更新结果

	public enum UpdateStatus
	{
		/// <summary>下载到更新的版本并已写盘。</summary>
		Updated,
		/// <summary>远端不比本地新，没动。</summary>
		Latest,
		/// <summary>拉取/解析/写盘失败，旧配置原样保留。</summary>
		Failed
	}

	public sealed class UpdateResult
	{
		public UpdateStatus Status;
		/// <summary>远端版本号；拉不到就是 0。</summary>
		public int Version;
		/// <summary>给用户看的一句话：「已更新到 v3」/「已是最新（v3）」/「失败：…」。</summary>
		public string Message;
		public long ElapsedMs;
	}

	// ------------------------------------------------------------------ 更新

	/// <summary>启动时后台拉一次：不等待、不弹窗、失败静默。</summary>
	public static void StartBackgroundPull()
	{
		_ = Task.Run(async delegate
		{
			try { await UpdateAsync("启动"); }
			catch
			{
			}
		});
	}

	/// <summary>
	/// 拉一次远端配置：比 version，新才写 XY\AI配置.json（原子替换），并记一行日志。
	/// 任何失败都返回 <see cref="UpdateStatus.Failed"/> 且保留旧配置；不抛异常。
	/// </summary>
	/// <param name="source">调用来源（只写进日志注释，如「启动」「手动」）。</param>
	/// <summary>保存 API Key：Preferences(ai_key) + XY\AI配置.json 的 apiKey 字段（两边都存，读时 Preferences 优先）。</summary>
	public static void SaveApiKey(string key)
	{
		try
		{
			Microsoft.Maui.Storage.Preferences.Set("ai_key", key ?? "");
		}
		catch (Exception ex) { LastError = "Preferences 写入失败：" + ex.Message; }
		try
		{
			string path = FilePath;
			string json = System.IO.File.Exists(path) ? System.IO.File.ReadAllText(path) : "{}";
			string esc = (key ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"");
			int at = json.IndexOf("\"apiKey\"", StringComparison.Ordinal);
			if (at >= 0)
			{
				int colon = json.IndexOf(':', at);
				if (colon > 0)
				{
					int q1 = json.IndexOf('"', colon + 1);
					if (q1 > 0)
					{
						int q2 = q1 + 1;
						while (q2 < json.Length && json[q2] != '"') q2++;
						if (q2 < json.Length) json = json.Substring(0, q1 + 1) + esc + json.Substring(q2);
					}
				}
			}
			else
			{
				int close = json.LastIndexOf('}');
				if (close < 0) json = "{\"apiKey\":\"" + esc + "\"}";
				else
				{
					string head = json.Substring(0, close).TrimEnd();
					string comma = head.EndsWith("{", StringComparison.Ordinal) ? "" : ",";
					json = head + comma + "\"apiKey\":\"" + esc + "\"" + json.Substring(close);
				}
			}
			System.IO.File.WriteAllText(path, json);
		}
		catch (Exception ex) { LastError = "AI配置.json 写入失败：" + ex.Message; }
	}

	/// <summary>读已保存的 Key：Preferences 优先，其次 XY\AI配置.json 的 apiKey。</summary>
	public static string SavedKey
	{
		get
		{
			try
			{
				string k = Microsoft.Maui.Storage.Preferences.Get("ai_key", "");
				if (!string.IsNullOrEmpty(k)) return k;
			}
			catch { }
			try
			{
				string path = FilePath;
				if (!System.IO.File.Exists(path)) return "";
				string json = System.IO.File.ReadAllText(path);
				int at = json.IndexOf("\"apiKey\"", StringComparison.Ordinal);
				if (at < 0) return "";
				int colon = json.IndexOf(':', at);
				int q1 = colon > 0 ? json.IndexOf('"', colon + 1) : -1;
				if (q1 < 0) return "";
				int q2 = q1 + 1;
				while (q2 < json.Length && json[q2] != '"') q2++;
				return q2 > q1 ? json.Substring(q1 + 1, q2 - q1 - 1) : "";
			}
			catch { return ""; }
		}
	}

	public static async Task<UpdateResult> UpdateAsync(string source)
	{
		Stopwatch sw = Stopwatch.StartNew();
		string url = Url;
		int remoteVersion = 0;
		try
		{
			string text = await FetchAsync(url);
			string why;
			Data data = Parse(text, out why);
			if (data == null) throw new InvalidDataException(why);
			remoteVersion = data.Version;
			// 抓取规则 OTA：解析到 scrapeRules 就合并（同 id 覆盖、保留自建），与版本号无关
			if (!string.IsNullOrEmpty(data.ParseHintsRaw)) { try { ParseHints.Save(data.ParseHintsRaw); } catch { } }
			if (data.ScrapeRules != null && data.ScrapeRules.Count > 0)
			{
				try { ScrapeRuleOta.Apply(data.ScrapeRules, data.Version); } catch { }
			}

			int local = CurrentVersion;
			if (data.Version <= local)
			{
				sw.Stop();
				string latest = "已是最新（v" + local + "）";
				WriteLog(remoteVersion, latest, sw.ElapsedMilliseconds);
				return new UpdateResult
				{
					Status = UpdateStatus.Latest,
					Version = remoteVersion,
					Message = latest,
					ElapsedMs = sw.ElapsedMilliseconds
				};
			}

			WriteFile(FilePath, ToJson(data));
			lock (Gate)
			{
				_cache = data;
				_stamp = Stamp(FilePath);
				_loaded = true;
			}
			sw.Stop();
			string done = "已更新（v" + local + " → v" + data.Version + "）";
			WriteLog(remoteVersion, done, sw.ElapsedMilliseconds);
			return new UpdateResult
			{
				Status = UpdateStatus.Updated,
				Version = remoteVersion,
				Message = "已更新到 v" + data.Version,
				ElapsedMs = sw.ElapsedMilliseconds
			};
		}
		catch (Exception ex)
		{
			sw.Stop();
			string why = FailText(ex);
			LastError = why;
			WriteLog(remoteVersion, "失败：" + why, sw.ElapsedMilliseconds);
			return new UpdateResult
			{
				Status = UpdateStatus.Failed,
				Version = remoteVersion,
				Message = "失败：" + why,
				ElapsedMs = sw.ElapsedMilliseconds
			};
		}
	}

	// ------------------------------------------------------------------ 下载

	private static async Task<string> FetchAsync(string url)
	{
		string u = (url ?? "").Trim();
		if (u.Length == 0) throw new InvalidOperationException("没有配置地址");

		string localPath;
		if (TryLocalPath(u, out localPath))
		{
			if (!File.Exists(localPath)) throw new FileNotFoundException("文件不存在：" + localPath);
			return File.ReadAllText(localPath, Encoding.UTF8);
		}

		using CancellationTokenSource cts = new CancellationTokenSource(TimeSpan.FromSeconds(TimeoutSeconds));
		using HttpResponseMessage resp = await Http.GetAsync(u, cts.Token).ConfigureAwait(false);
		resp.EnsureSuccessStatusCode();
		return await resp.Content.ReadAsStringAsync().ConfigureAwait(false);
	}

	/// <summary>file:// 或本地路径（台架/内网自测用）→ 直接读文件，不走 HTTP。</summary>
	private static bool TryLocalPath(string url, out string path)
	{
		path = null;
		try
		{
			if (url.StartsWith("file:", StringComparison.OrdinalIgnoreCase))
			{
				Uri uri = new Uri(url);
				path = uri.LocalPath;
				return !string.IsNullOrEmpty(path);
			}
			if (url.IndexOf("://", StringComparison.Ordinal) >= 0) return false;
			// 没有协议头：当成文件路径（相对路径按 XY 目录算，方便手写 AI更新.ini）
			path = Path.IsPathRooted(url) ? url : Path.Combine(XyDirs.Root, url);
			return true;
		}
		catch
		{
			return false;
		}
	}

	// ------------------------------------------------------------------ 解析 / 校验

	/// <summary>
	/// 一段 JSON → 配置。非法（不是对象 / 没有 version / prompt 超长）返回 null，why 里是原因。
	/// 说明：非法 JSON 一律整份丢弃，旧配置不动。
	/// </summary>
	public static Data Parse(string json, out string why)
	{
		why = "";
		if (string.IsNullOrWhiteSpace(json))
		{
			why = "内容为空";
			return null;
		}
		try
		{
			using JsonDocument doc = JsonDocument.Parse(json);
			JsonElement root = doc.RootElement;
			if (root.ValueKind != JsonValueKind.Object)
			{
				why = "不是 JSON 对象";
				return null;
			}

			Data d = new Data();
			d.Version = IntOf(root, "version");
			if (d.Version <= 0)
			{
				why = "缺少 version（或不是正整数）";
				return null;
			}

			d.SystemPrompt = StrOf(root, "systemPrompt", "system_prompt", "prompt");
			if (d.SystemPrompt != null && d.SystemPrompt.Length > MaxPromptChars)
			{
				why = "systemPrompt 超长（" + d.SystemPrompt.Length + " 字 > " + MaxPromptChars + "）";
				return null;
			}

			d.GrabPrompt = StrOf(root, "grabPrompt", "grab_prompt");
			if (d.GrabPrompt != null && d.GrabPrompt.Length > MaxPromptChars)
			{
				why = "grabPrompt 超长（" + d.GrabPrompt.Length + " 字 > " + MaxPromptChars + "）";
				return null;
			}

			d.Updated = StrOf(root, "updated", "date");
			d.Keywords = ListOf(root, "keywords");
			d.Ops = ListOf(root, "ops");
			d.ScrapeRules = OtaRulesOf(root);
			JsonElement ph;
			if (TryProp(root, "parseHints", out ph) && ph.ValueKind == JsonValueKind.Object) d.ParseHintsRaw = ph.GetRawText();
			return d;
		}
		catch (JsonException ex)
		{
			why = "非法 JSON：" + Short(ex.Message, 120);
			return null;
		}
		catch (Exception ex)
		{
			why = "解析失败：" + Short(ex.Message, 120);
			return null;
		}
	}

	/// <summary>解析 scrapeRules 数组（缺省/非法就返回空表，不因此丢弃整份配置）。</summary>
	private static List<OtaScrapeRule> OtaRulesOf(JsonElement root)
	{
		List<OtaScrapeRule> list = new List<OtaScrapeRule>();
		try
		{
			JsonElement arr;
			if (!TryProp(root, "scrapeRules", out arr) || arr.ValueKind != JsonValueKind.Array) return list;
			foreach (JsonElement it in arr.EnumerateArray())
			{
				if (it.ValueKind != JsonValueKind.Object) continue;
				OtaScrapeRule r = new OtaScrapeRule
				{
					Id = StrOf(it, "id"),
					Kind = StrOf(it, "kind"),
					ListUrl = StrOf(it, "listUrl", "list_url", "url"),
					ListRegex = StrOf(it, "listRegex", "list_regex"),
					BodyRegex = StrOf(it, "bodyRegex", "body_regex", "itemRegex", "item_regex"),
					Note = StrOf(it, "note", "name")
				};
				if (string.IsNullOrEmpty(r.Id)) continue;
				list.Add(r);
			}
		}
		catch { }
		return list;
	}

	private static int IntOf(JsonElement root, string name)
	{
		JsonElement v;
		if (!TryProp(root, name, out v)) return 0;
		try
		{
			if (v.ValueKind == JsonValueKind.Number)
			{
				int n;
				if (v.TryGetInt32(out n)) return n;
				double dv;
				if (v.TryGetDouble(out dv)) return (int)dv;
				return 0;
			}
			if (v.ValueKind == JsonValueKind.String)
			{
				int n;
				if (int.TryParse((v.GetString() ?? "").Trim(), out n)) return n;
			}
		}
		catch
		{
		}
		return 0;
	}

	private static string StrOf(JsonElement root, params string[] names)
	{
		foreach (string name in names)
		{
			JsonElement v;
			if (!TryProp(root, name, out v)) continue;
			try
			{
				if (v.ValueKind != JsonValueKind.String) return null;
				string s = v.GetString();
				return s == null ? null : s.Replace("\r\n", "\n");
			}
			catch
			{
				return null;
			}
		}
		return null;
	}

	private static List<string> ListOf(JsonElement root, string name)
	{
		JsonElement v;
		if (!TryProp(root, name, out v)) return null;
		try
		{
			if (v.ValueKind != JsonValueKind.Array) return null;
			List<string> list = new List<string>();
			foreach (JsonElement item in v.EnumerateArray())
			{
				string s = null;
				if (item.ValueKind == JsonValueKind.String) s = item.GetString();
				else if (item.ValueKind == JsonValueKind.Number) s = item.ToString();
				if (s == null) continue;
				s = s.Trim();
				if (s.Length == 0) continue;
				if (s.Length > 200) s = s.Substring(0, 200);          // 单条太长没意义，截断防呆
				if (list.Count >= 500) break;
				list.Add(s);
			}
			return list;
		}
		catch
		{
			return null;
		}
	}

	/// <summary>按名字取属性（大小写不敏感，兼容 systemPrompt / system_prompt 两种写法）。</summary>
	private static bool TryProp(JsonElement root, string name, out JsonElement value)
	{
		value = default(JsonElement);
		if (root.ValueKind != JsonValueKind.Object) return false;
		foreach (JsonProperty p in root.EnumerateObject())
		{
			if (!string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase)) continue;
			value = p.Value;
			return true;
		}
		return false;
	}

	// ------------------------------------------------------------------ 写盘 / 读盘

	private static readonly JsonSerializerOptions WriteOpt = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	/// <summary>配置 → JSON 文本（键序固定，中文不转义）。</summary>
	public static string ToJson(Data d)
	{
		JsonObject o = new JsonObject();
		if (d == null)
		{
			o["version"] = 0;
			return o.ToJsonString(WriteOpt);
		}
		o["version"] = d.Version;
		if (!string.IsNullOrEmpty(d.SystemPrompt)) o["systemPrompt"] = d.SystemPrompt;
		if (!string.IsNullOrEmpty(d.GrabPrompt)) o["grabPrompt"] = d.GrabPrompt;
		if (d.Keywords != null && d.Keywords.Count > 0)
		{
			JsonArray arr = new JsonArray();
			foreach (string k in d.Keywords) arr.Add(k);
			o["keywords"] = arr;
		}
		if (d.Ops != null && d.Ops.Count > 0)
		{
			JsonArray arr = new JsonArray();
			foreach (string k in d.Ops) arr.Add(k);
			o["ops"] = arr;
		}
		if (!string.IsNullOrEmpty(d.Updated)) o["updated"] = d.Updated;
		if (d.ScrapeRules != null && d.ScrapeRules.Count > 0)
		{
			JsonArray sr = new JsonArray();
			foreach (OtaScrapeRule r in d.ScrapeRules)
			{
				if (r == null) continue;
				sr.Add(new JsonObject
				{
					["id"] = r.Id,
					["kind"] = r.Kind,
					["listUrl"] = r.ListUrl,
					["listRegex"] = r.ListRegex,
					["bodyRegex"] = r.BodyRegex,
					["note"] = r.Note
				});
			}
			o["scrapeRules"] = sr;
		}
		return o.ToJsonString(WriteOpt);
	}

	/// <summary>
	/// 原子替换写盘：先写同目录的 .tmp，再整体换过去（换的时候不会出现「写了一半」的配置文件）。
	/// </summary>
	private static void WriteFile(string path, string text)
	{
		string dir = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
		string tmp = path + ".tmp";
		File.WriteAllText(tmp, text, new UTF8Encoding(false));
		try
		{
			if (File.Exists(path)) File.Replace(tmp, path, null);
			else File.Move(tmp, path);
		}
		catch
		{
			// 某些文件系统（容器/网络盘）不支持 Replace：退化成覆盖式 Move
			File.Move(tmp, path, true);
		}
	}

	private static Data ReadFile(string path)
	{
		LastError = "";
		try
		{
			if (!File.Exists(path)) return null;
			string json = File.ReadAllText(path, Encoding.UTF8);
			string why;
			Data d = Parse(json, out why);
			if (d == null)
			{
				LastError = "XY\\AI配置.json 不可用（" + why + "），改用内置配置";
				return null;
			}
			return d;
		}
		catch (Exception ex)
		{
			LastError = "读取 XY\\AI配置.json 失败：" + Short(ex.Message, 120);
			return null;
		}
	}

	private static DateTime Stamp(string path)
	{
		try
		{
			return File.Exists(path) ? File.GetLastWriteTimeUtc(path) : DateTime.MinValue;
		}
		catch
		{
			return DateTime.MinValue;
		}
	}

	// ------------------------------------------------------------------ 日志（XY\AI配置.log）

	/// <summary>记一行：时间 / 版本 / 结果 / 耗时。写不进去就算了，绝不抛。</summary>
	private static void WriteLog(int version, string result, long ms)
	{
		try
		{
			string path = LogPath;
			string dir = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
			string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
				+ "\t版本 " + (version > 0 ? version.ToString() : "?")
				+ "\t" + (result ?? "")
				+ "\t" + ms + "ms" + Environment.NewLine;
			File.AppendAllText(path, line, new UTF8Encoding(false));
		}
		catch
		{
		}
	}

	// ------------------------------------------------------------------ 小工具

	private static string FailText(Exception ex)
	{
		if (ex == null) return "未知错误";
		string msg;
		if (ex is TaskCanceledException)
			msg = "超时（" + TimeoutSeconds + " 秒）";
		else if (ex is HttpRequestException)
			msg = "连不上：" + Short(ex.Message, 100);
		else if (ex is InvalidDataException)
			msg = ex.Message;
		else
			msg = Short(ex.Message, 140);
		return msg.Length == 0 ? "未知错误" : msg;
	}

	private static string Short(string s, int max)
	{
		if (string.IsNullOrEmpty(s)) return "";
		s = s.Replace("\r", " ").Replace("\n", " ").Trim();
		return s.Length <= max ? s : s.Substring(0, max) + "…";
	}
}
