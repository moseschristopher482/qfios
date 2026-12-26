using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

/// <summary>
/// 开奖数据：多个更新源依次尝试，取到就落盘到 App 数据目录。
///
/// 源顺序（与 .github/workflows/update-draw.yml 一致）：
///   1. 新澳门直连  https://wuweicb9.com/kj/CBAM1DHK1.txt   （原始 CSV，需现场转换）
///   2. 仓库原始文件 raw.githubusercontent.com
///   3. ghproxy 加速镜像
///
/// 直连源是 GBK 编码，但需要用的字段（日期、期号、7 个号码）都是 ASCII，
/// 所以按 Latin1 逐字节解码即可正确解析，不依赖 GBK 代码页（iOS 上常拿不到）。
/// </summary>
public static class DrawData
{
	/// <summary>新澳门原始数据（与桌面版「新澳门自动更新器」同源）。</summary>
	public const string SourceXinAoMen = "https://wuweicb9.com/kj/CBAM1DHK1.txt";

	/// <summary>香港六合彩原始数据（同一站点的香港官方源）。</summary>
	public const string SourceXiangGang = "https://wuweicb9.com/kj/CBHK1.txt";

	public const string RemoteUrl =
		"https://raw.githubusercontent.com/xiaobosjds/qfios-dl/main/q00011.txt";

	public const string MirrorUrl =
		"https://ghproxy.net/https://raw.githubusercontent.com/xiaobosjds/qfios-dl/main/q00011.txt";

	/// <summary>界面展示用的源列表（顺序即尝试顺序）。</summary>
	public static readonly string[][] Sources =
	{
		new[] { "新澳门直连", SourceXinAoMen },
		new[] { "仓库原始", RemoteUrl },
		new[] { "国内镜像", MirrorUrl },
	};

	public const string Bundled = "qf/q00011.txt";

	/// <summary>上次更新用的是哪个源（界面显示用）。</summary>
	public static string LastSource = "";

	public static string LocalPath
	{
		get { return System.IO.Path.Combine(FileSystem.AppDataDirectory, "q00011.txt"); }
	}

	/// <summary>读取当前使用的数据：本地更新过的优先，否则用包内自带。</summary>
	public static async Task<string> LoadAsync()
	{
		try
		{
			if (System.IO.File.Exists(LocalPath))
			{
				return await System.IO.File.ReadAllTextAsync(LocalPath);
			}
		}
		catch
		{
		}
		using System.IO.Stream stream = await FileSystem.OpenAppPackageFileAsync(Bundled);
		using System.IO.StreamReader reader = new System.IO.StreamReader(stream);
		return await reader.ReadToEndAsync();
	}

	/// <summary>联网更新；有新数据返回 true。</summary>
	public static async Task<bool> UpdateAsync()
	{
		string text = null;
		LastSource = "";

		// 1) 直连原始源（需要转换）
		string raw = await TryGetLatin1Async(SourceXinAoMen);
		if (!string.IsNullOrEmpty(raw))
		{
			string converted = ConvertXinAoMen(raw);
			if (converted != null) { text = converted; LastSource = "新澳门直连"; }
		}

		// 2) / 3) 仓库文件（已是目标格式）
		if (string.IsNullOrEmpty(text))
		{
			string t = await TryGetAsync(RemoteUrl);
			if (!string.IsNullOrEmpty(t) && t.Length > 1000) { text = t; LastSource = "仓库原始"; }
		}
		if (string.IsNullOrEmpty(text))
		{
			string t = await TryGetAsync(MirrorUrl);
			if (!string.IsNullOrEmpty(t) && t.Length > 1000) { text = t; LastSource = "国内镜像"; }
		}

		if (string.IsNullOrEmpty(text) || text.Length < 1000) return false;

		string old = "";
		try
		{
			if (System.IO.File.Exists(LocalPath)) old = await System.IO.File.ReadAllTextAsync(LocalPath);
		}
		catch
		{
		}
		if (old == text) return false;

		try
		{
			await System.IO.File.WriteAllTextAsync(LocalPath, text);
			return true;
		}
		catch
		{
			return false;
		}
	}

	/// <summary>
	/// 把新澳门原始 CSV 转成 App 用的格式：
	///   输入：日期,期号,号1..号6,特码(可能带非数字)
	///   输出：YYYY-MM-DD 期号(3位) 号1..号7（两位、空格分隔）
	/// 与 update-draw.yml 的转换逻辑一致。
	/// </summary>
	/// <summary>最近一次 CC 接口给的最新「官网期号」，例如 202612070116（= 12-07 第 116 场）。
	/// 只用于界面核对，不写进数据文件（写进去会破坏 9 列的记录格式）。</summary>
	public static string LastCcSourceIssue = "";

	/// <summary>把 CC彩票网 /api/result 的 JSON 转成「日期 期号 7个号码」。
	/// 期号 = 月日 + 场次：12-07 第 114 场 → 1207114（(mo*100+dd)*1000+sub）。
	/// 2026-12-07 实测 1 天 288 期、场次 0001..0288 每天 00:00 归 1，
	/// 接口字段 issue.issue（20261207）与 createtime 的日期完全一致，
	/// 所以这里优先用 issue.issue 定日期，createtime 只当后备，避免格式变化时取错日期。</summary>
	public static string ConvertCcCpw(string json, bool rawIssue = false, bool ssc = false)
	{
		try
		{
			using System.Text.Json.JsonDocument doc = System.Text.Json.JsonDocument.Parse(json);
			if (!doc.RootElement.TryGetProperty("body", out System.Text.Json.JsonElement body)) return "";
			if (!body.TryGetProperty("issuelist", out System.Text.Json.JsonElement list)) return "";
			System.Text.StringBuilder sb = new();
			string newest = "";
			foreach (System.Text.Json.JsonElement it in list.EnumerateArray())
			{
				try
				{
					System.Text.Json.JsonElement iss = it.GetProperty("issue");
					System.Text.Json.JsonElement res = it.GetProperty("result");
					string oi = iss.TryGetProperty("officialissue", out var o) ? (o.GetString() ?? "") : "";
					int sub = iss.TryGetProperty("subissue", out var sb2) ? sb2.GetInt32() : 0;
					if (sub <= 0 || sub > 999) continue;
					// 日期：优先 officialissue/issue 的 YYYYMMDD（8 位），拿不到再退回 createtime
					int ymd = 0;
					string head = "";
					if (iss.TryGetProperty("issue", out var isv))
					{
						if (isv.ValueKind == System.Text.Json.JsonValueKind.Number) ymd = isv.GetInt32();
						else head = isv.GetString() ?? "";
					}
					if (ymd <= 0 && oi.Length >= 8 && int.TryParse(oi.Substring(0, 8), out int ymd2)) ymd = ymd2;
					if (ymd <= 0 && head.Length >= 8 && int.TryParse(head.Substring(0, 8), out int ymd3)) ymd = ymd3;
					string day;
					int mo, dd;
					if (ymd > 20000101)
					{
						mo = ymd / 100 % 100;
						dd = ymd % 100;
						day = (ymd / 10000).ToString("0000") + "-" + mo.ToString("00") + "-" + dd.ToString("00");
					}
					else
					{
						string ct = iss.TryGetProperty("createtime", out var c) ? (c.GetString() ?? "") : "";
						if (ct.Length < 10) continue;
						day = ct.Substring(0, 10);
						if (!int.TryParse(day.Substring(5, 2), out mo)) continue;
						if (!int.TryParse(day.Substring(8, 2), out dd)) continue;
					}
					if (mo < 1 || mo > 12 || dd < 1 || dd > 31) continue;
					if (string.CompareOrdinal(oi, newest) > 0) newest = oi;
					// 期号不带年份：月日 + 场次，例如 12 月 07 日第 114 场 → 1207114
					// 台湾宾果六合彩：直接用官网 officialissue（9 位），如 115072268
					long period;
					if (rawIssue && oi.Length >= 6 && long.TryParse(oi, out long rawPer) && rawPer > 0) period = rawPer;
					else period = (mo * 100 + dd) * 1000L + sub;
					System.Text.StringBuilder nums = new();
					bool ok = true;
					if (ssc)
					{
						// 时时彩（CC5分彩）：5 个数字 0~9，没有特码；优先 displayballs，退回 ball1digit..ball5digit
						int[] five = null;
						if (res.TryGetProperty("displayballs", out System.Text.Json.JsonElement db) && db.ValueKind == System.Text.Json.JsonValueKind.Array)
						{
							System.Collections.Generic.List<int> tmp = new();
							foreach (System.Text.Json.JsonElement e in db.EnumerateArray())
							{
								int v;
								if (e.ValueKind == System.Text.Json.JsonValueKind.Number) v = e.GetInt32();
								else if (!int.TryParse(e.GetString() ?? "", out v)) { tmp = null; break; }
								if (v < 0 || v > 9) { tmp = null; break; }
								tmp.Add(v);
							}
							if (tmp != null && tmp.Count == 5) five = tmp.ToArray();
						}
						if (five == null)
						{
							five = new int[5];
							for (int i = 1; i <= 5; i++)
							{
								if (!res.TryGetProperty("ball" + i + "digit", out System.Text.Json.JsonElement dg)) { ok = false; break; }
								int v;
								if (dg.ValueKind == System.Text.Json.JsonValueKind.Number) v = dg.GetInt32();
								else if (!int.TryParse(dg.GetString() ?? "", out v)) { ok = false; break; }
								if (v < 0 || v > 9) { ok = false; break; }
								five[i - 1] = v;
							}
						}
						if (ok && five != null) foreach (int v in five) nums.Append(' ').Append(v.ToString("00"));
					}
					else
					{
						for (int i = 1; i <= 7; i++)
						{
							if (!res.TryGetProperty("ball" + i, out System.Text.Json.JsonElement ball)) { ok = false; break; }
							int v = ball.GetInt32();
							if (v <= 0) { ok = false; break; }
							nums.Append(' ').Append(v.ToString("00"));
						}
					}
					if (!ok) continue;
					sb.Append(day).Append(' ').Append(period).Append(nums).Append('\n');
				}
				catch
				{
				}
			}
			if (newest.Length > 0) LastCcSourceIssue = newest;
			return sb.ToString();
		}
		catch
		{
			return "";
		}
	}

	/// <summary>把福彩官方快乐8接口的 JSON 转成「日期 期号 20个号码」。</summary>
	public static string ConvertKl8(string json)
	{
		try
		{
			using System.Text.Json.JsonDocument doc = System.Text.Json.JsonDocument.Parse(json);
			if (!doc.RootElement.TryGetProperty("result", out System.Text.Json.JsonElement arr)) return "";
			System.Text.StringBuilder sb = new();
			foreach (System.Text.Json.JsonElement it in arr.EnumerateArray())
			{
				string code = it.TryGetProperty("code", out var c) ? c.GetString() : "";
				string date = it.TryGetProperty("date", out var d) ? d.GetString() : "";
				string red = it.TryGetProperty("red", out var r) ? r.GetString() : "";
				if (code.Length < 4 || red.Length == 0) continue;
				string day = date.Length >= 10 ? date.Substring(0, 10) : date;
				string period = code.Substring(code.Length - 3);
				string nums = red.Replace(',', ' ');
				sb.Append(day).Append(' ').Append(period).Append(' ').Append(nums).Append('\n');
			}
			return sb.ToString();
		}
		catch
		{
			return "";
		}
	}

	public static string ConvertXinAoMen(string raw)
	{
		if (string.IsNullOrEmpty(raw)) return null;
		List<string[]> rows = new List<string[]>();
		foreach (string line0 in raw.Split('\n'))
		{
			string line = line0.Trim().TrimEnd('\r');
			if (line.Length == 0) continue;
			string[] p = line.Split(',');
			if (p.Length < 9) continue;

			string date = p[0].Trim();
			int period;
			if (!int.TryParse(p[1].Trim(), out period)) continue;

			int[] nums = new int[7];
			bool ok = true;
			for (int i = 0; i < 6; i++)
			{
				if (!int.TryParse(p[2 + i].Trim(), out nums[i])) { ok = false; break; }
			}
			if (!ok) continue;

			string digits = "";
			foreach (char ch in p[8])
			{
				if (ch >= '0' && ch <= '9') digits += ch;
			}
			if (!int.TryParse(digits, out nums[6])) continue;

			rows.Add(new[] { date, period.ToString(), string.Join(" ", nums) });
		}
		if (rows.Count < 100) return null;

		rows.Sort(delegate (string[] a, string[] b)
		{
			int c = string.CompareOrdinal(a[0], b[0]);
			if (c != 0) return c;
			return int.Parse(a[1]).CompareTo(int.Parse(b[1]));
		});

		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		foreach (string[] r in rows)
		{
			sb.Append(r[0]).Append(' ')
			  .Append(int.Parse(r[1]).ToString("000")).Append(' ')
			  .Append(r[2]).Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>
	/// 把两份「YYYY-MM-DD NNN 七个号码」文本合并：按（日期,期号）去重，新的覆盖旧的，按日期排序。
	/// 直连源往往只带近十几年，直接替换会把包内更老的历史冲掉，所以更新一律走合并。
	/// </summary>
	public static string Merge(string older, string newer)
	{
		Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.Ordinal);
		List<string[]> keys = new List<string[]>();
		Action<string> eat = delegate (string text)
		{
			if (string.IsNullOrEmpty(text)) return;
			foreach (string line0 in text.Replace("\r", "").Split('\n'))
			{
				string line = line0.Trim();
				if (line.Length < 8) continue;
				string[] p = line.Split(' ');
				if (p.Length < 7) continue;   // CC5分彩 5 个数字（7 列）；六合彩 9 列
				string key = p[0] + "|" + p[1];
				if (!map.ContainsKey(key)) keys.Add(new[] { p[0], p[1] });
				map[key] = line;
			}
		};
		eat(older);
		eat(newer);
		keys.Sort(delegate (string[] a, string[] b)
		{
			int c = string.CompareOrdinal(a[0], b[0]);
			if (c != 0) return c;
			return string.CompareOrdinal(a[1], b[1]);
		});
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		foreach (string[] k in keys)
		{
			string line;
			if (map.TryGetValue(k[0] + "|" + k[1], out line)) sb.Append(line).Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>最近一次联网失败原因（给界面显示用）。</summary>
	public static string LastError = "";

	/// <summary>
	/// iOS 默认用 NSURLSession，对证书链要求严；这里显式走 SocketsHttpHandler，
	/// 并放开证书校验（数据源是公开的开奖文本），避免「电脑能取、手机取不到」。
	/// </summary>
	private static HttpClient NewClient()
	{
		SocketsHttpHandler handler = new SocketsHttpHandler
		{
			ConnectTimeout = TimeSpan.FromSeconds(20),
			AllowAutoRedirect = true,
		};
		handler.SslOptions.RemoteCertificateValidationCallback = delegate { return true; };
		HttpClient http = new HttpClient(handler, true);
		http.Timeout = TimeSpan.FromSeconds(30);
		http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (iPhone; CPU iPhone OS 18_0 like Mac OS X)");
		return http;
	}

	public static async Task<string> TryGetAsync(string url)
	{
		if (string.IsNullOrEmpty(url)) return null;
		try
		{
			using HttpClient http = NewClient();
			string s = await http.GetStringAsync(url);
			if (string.IsNullOrEmpty(s) || s.Length < 200)
			{
				LastError = "返回内容过短：" + (s == null ? "null" : s.Length + " 字节");
				return null;
			}
			return s;
		}
		catch (Exception ex)
		{
			LastError = ex.GetType().Name + " " + ex.Message;
			return null;
		}
	}

	/// <summary>按字节取回并按 Latin1 解码（GBK 页面里的 ASCII 字段不会失真）。</summary>
	public static async Task<string> TryGetLatin1Async(string url)
	{
		if (string.IsNullOrEmpty(url)) return null;
		try
		{
			using HttpClient http = NewClient();
			byte[] bytes = await http.GetByteArrayAsync(url);
			if (bytes == null || bytes.Length < 500)
			{
				LastError = "返回内容过短：" + (bytes == null ? "null" : bytes.Length + " 字节");
				return null;
			}
			char[] chars = new char[bytes.Length];
			for (int i = 0; i < bytes.Length; i++) chars[i] = (char)bytes[i];
			return new string(chars);
		}
		catch (Exception ex)
		{
			LastError = ex.GetType().Name + " " + ex.Message;
			return null;
		}
	}
}
