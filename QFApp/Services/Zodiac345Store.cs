using System.Linq;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace QFApp.Services;

/// <summary>
/// 三肖/四肖/五肖统计结果的存档：每期一份文本，放在 XY\三肖统计\。
/// 开完奖后可以拿开奖特肖去对照，命中的肖加 ★（历史页负责渲染）。
/// </summary>
public static class Zodiac345Store
{
	/// <summary>三肖/四肖/五肖存档目录（保持原路径：XY\三肖统计\）。</summary>
	public static string Dir
	{
		get
		{
			return DirOf("");
		}
	}

	/// <summary>
	/// 按类型分目录：3-5肖 → XY\三肖统计\，一肖 → XY\一肖统计\，七尾 → XY\尾数统计\；
	/// 其它自定义类型（抓取源里填的任意 Kind）→ XY\自定义统计\{类型}\。
	/// kind 支持「三四五」「3-5」「一肖」「七尾」「尾数」。
	/// </summary>
	public static string DirOf(string kind)
	{
		XyDirs.Ensure();
		// 旧版合并的「三肖统计」目录保留给空 kind / 三四五 旧数据；新的三肖/四肖/五肖分开存到 自定义统计\<类型>
		string sub = "三肖统计";
		if (kind == "一肖") sub = "一肖统计";
		else if (kind == "七尾" || kind == "尾数") sub = "尾数统计";
		else if (!string.IsNullOrEmpty(kind) && kind != "三四五" && kind != "3-5" && kind != "3-5肖" && kind != "345")
		{
			string custom = Path.Combine(XyDirs.Root, "自定义统计", SafeDirName(kind));
			try { Directory.CreateDirectory(custom); } catch { }
			return custom;
		}
		string d = Path.Combine(XyDirs.Root, sub);
		try { Directory.CreateDirectory(d); } catch { }
		return d;
	}

	/// <summary>自定义类型做目录名：去掉路径非法字符，空串兜底成「自定义」。</summary>
	private static string SafeDirName(string kind)
	{
		string s = (kind ?? "").Trim();
		try
		{
			foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
		}
		catch
		{
		}
		s = s.Replace('/', '_').Replace('\\', '_').Trim();
		if (s.Length == 0) s = "自定义";
		if (s.Length > 40) s = s.Substring(0, 40);
		return s;
	}

	/// <summary>存一份统计结果。文件名用「日期_期号」，同一期重复保存会覆盖。</summary>
	/// <summary>按类型名存：XY\自定义统计\&lt;类型名&gt;\&lt;类型名&gt;_&lt;期号&gt;.txt（同内容指纹去重）。</summary>
	public static string SaveCustom(string kind, int period, string text)
	{
		try
		{
			string k = (kind ?? "").Trim();
			if (k.Length == 0) k = "三肖";
			string dir = Path.Combine(XyDirs.Root, "自定义统计", SafeDirName(k));
			Directory.CreateDirectory(dir);
			string fp = Fingerprint(text);
			// 文件名固定「类型_期号」：一期一条文件
			string path = Path.Combine(dir, k + "_" + period + ".txt");
			string savedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			int rep = 1;
			bool dup = false;
			if (File.Exists(path))
			{
				string[] oldLines = File.ReadAllLines(path, Encoding.UTF8);
				string ofp = null, osaved = "";
				foreach (string line in oldLines)
				{
					if (line.StartsWith("指纹=", StringComparison.Ordinal)) ofp = line.Substring(3).Trim();
					else if (line.StartsWith("保存时间=", StringComparison.Ordinal)) osaved = line.Substring(5).Trim();
				}
				if (string.IsNullOrEmpty(ofp)) ofp = Fingerprint(BodyOf(oldLines));
				if (ofp == fp)
				{
					dup = true;                                   // 内容相同：只加重复次数，保留原时间
					rep = RepeatOf(oldLines) + 1;
					if (!string.IsNullOrEmpty(osaved)) savedAt = osaved;
				}
				// 内容不同：rep=1，覆盖同一个文件（不生成第二个）
			}
			LastSaveDuplicate = dup;
			LastRepeat = rep;
			WriteEntry(path, period + "期", k, savedAt, text ?? "", fp, rep);
			// 用户要求：所有类型的备份只保存为一个文件（历史记录_自动备份.txt）
			try { WriteCombinedAutoBackup(); } catch { }
			return path;
		}
		catch { return ""; }
	}

	/// <summary>按类型名读：XY\自定义统计\&lt;类型名&gt;\*.txt（与 SaveCustom 同一目录）。</summary>
	public static List<Entry> ListCustom(string kind)
	{
		string k = (kind ?? "").Trim();
		if (k.Length == 0) k = "三肖";
		List<Entry> list = ListIn(Path.Combine(XyDirs.Root, "自定义统计", SafeDirName(k)));
		// 每期只出现一次，按期号倒序
		List<Entry> uniq = new List<Entry>();
		HashSet<string> seenQi = new HashSet<string>();
		foreach (Entry e in list.OrderByDescending(x => x.Qi, StringComparer.Ordinal))
			if (seenQi.Add(e.Qi)) uniq.Add(e);
		return uniq;
	}

	public static string Save(string qiText, string text)
	{
		return Save(qiText, text, "");
	}

	/// <summary>
	/// 同上，带类型前缀（例如一肖存成「20261209_一肖_343期.txt」），
	/// 和三肖/四肖/五肖的存档分开，不混在一起。
	/// </summary>
	public static string Save(string qiText, string text, string prefix)
	{
		try
		{
			string fp = Fingerprint(text);
			string dir = DirOf(prefix);
			try { Directory.CreateDirectory(dir); } catch { }
			// 同内容（指纹相同）不新增：更新已有文件的重复次数，保留最早保存时间
			foreach (string old in Directory.GetFiles(dir, "*.txt"))
			{
				try
				{
					string[] lines = File.ReadAllLines(old, Encoding.UTF8);
					string oldFp = null, oldQi = "", oldSaved = "";
					foreach (string line in lines)
					{
						if (line.StartsWith("指纹=", StringComparison.Ordinal)) oldFp = line.Substring(3).Trim();
						else if (line.StartsWith("期号=", StringComparison.Ordinal)) oldQi = line.Substring(3).Trim();
						else if (line.StartsWith("保存时间=", StringComparison.Ordinal)) oldSaved = line.Substring(5).Trim();
					}
					if (string.IsNullOrEmpty(oldFp)) oldFp = Fingerprint(BodyOf(lines));
					if (oldFp == fp)
					{
						int rep = RepeatOf(lines) + 1;
						WriteEntry(old, string.IsNullOrEmpty(oldQi) ? (qiText ?? "") : oldQi, prefix,
							string.IsNullOrEmpty(oldSaved) ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") : oldSaved,
							text ?? "", fp, rep);
						return old;
					}
				}
				catch { }
			}
			string safe = (qiText ?? "").Replace("/", "-").Replace("\\", "-").Replace(":", "").Trim();
			if (safe.Length == 0) safe = DateTime.Now.ToString("yyyyMMdd-HHmm");
			string head = string.IsNullOrEmpty(prefix) ? "" : prefix.Trim() + "_";
			string name = DateTime.Now.ToString("yyyyMMdd") + "_" + head + safe + ".txt";
			string path = Path.Combine(dir, name);
			WriteEntry(path, qiText ?? "", prefix, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), text ?? "", fp, 1);
			return path;
		}
		catch
		{
			return "";
		}
	}

	/// <summary>历史记录自动备份目录（和「抓取源」备份分开，名字一眼能区分）。</summary>
	public static string AutoBackupDir
	{
		get
		{
			XyDirs.Ensure();
			return Path.Combine(XyDirs.Root, "历史记录自动备份");
		}
	}

	private static string AutoBackupTypeKey(string kind)
	{
		string k = (kind ?? "").Trim();
		if (k.Length == 0) k = "三肖";
		return k;
	}

	/// <summary>
	/// 把某一类型的全部历史快照写成文件名带「历史记录_类型_自动保存_日期」的文本，
	/// 内容和历史页「📋 全部」同一套可解析格式，恢复时直接读回来。
	/// </summary>
	public static string WriteAutoBackup(string kind)
	{
		// 统一：所有类型写进同一个备份文件（不再按类型拆文件）
		return WriteCombinedAutoBackup();
	}

	/// <summary>把现有所有类型的历史各备份一份（进历史页时调一次，老数据也能立即有备份）。</summary>
	public static void BackupAllHistory()
	{
		try { SplitLegacy345Records(); } catch { }
		try { WriteCombinedAutoBackup(); } catch { }
	}

	/// <summary>
	/// 旧版把三肖/四肖/五肖混存成一条记录（正文含「📊 … 三肖」「📊 … 四肖」「📊 … 五肖」多段）。
	/// 用户要求：把三肖/四肖/五肖的记录剥离出来放到对应类型里。
	/// 这里扫描旧记录，按 📊 段拆开，分别写进 自定义统计\三肖 / 四肖 / 五肖。
	/// </summary>
	public static int SplitLegacy345Records()
	{
		int done = 0;
		try
		{
			List<string> dirs = new List<string>();
			try { dirs.Add(Path.Combine(XyDirs.Root, "自定义统计", "三肖")); } catch { }
			try { dirs.Add(DirOf("")); } catch { }   // 旧版 XY\三肖统计
			foreach (string dir in dirs)
			{
				if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) continue;
				foreach (string f in Directory.GetFiles(dir, "*.txt"))
				{
					try { if (SplitLegacy345File(f)) done++; } catch { }
				}
			}
		}
		catch { }
		return done;
	}

	private static bool SplitLegacy345File(string path)
	{
		try
		{
			string[] lines = File.ReadAllLines(path, Encoding.UTF8);
			int bodyStart = -1;
			string qiText = "";
			for (int i = 0; i < lines.Length; i++)
			{
				if (lines[i] == "----") { bodyStart = i + 1; break; }
				if (lines[i].StartsWith("期号=", StringComparison.Ordinal)) qiText = lines[i].Substring(3).Trim();
			}
			if (bodyStart < 0) return false;
			string body = string.Join("\n", lines.Skip(bodyStart));
			// 按 📊 开头的段分块，并识别这一段是 三肖 / 四肖 / 五肖
			List<KeyValuePair<string, string>> secs = new List<KeyValuePair<string, string>>();
			string curType = ""; StringBuilder cur = null; bool multi = false;
			foreach (string raw in body.Split('\n'))
			{
				string line = raw ?? "";
				string t = "";
				if (line.TrimStart().StartsWith("📊", StringComparison.Ordinal))
				{
					if (line.Contains("三肖")) t = "三肖";
					else if (line.Contains("四肖")) t = "四肖";
					else if (line.Contains("五肖")) t = "五肖";
				}
				if (t.Length > 0)
				{
					if (cur != null && curType.Length > 0) secs.Add(new KeyValuePair<string, string>(curType, cur.ToString().Trim()));
					curType = t; cur = new StringBuilder();
					multi = true;
				}
				if (cur != null) { cur.Append(line); cur.Append('\n'); }
			}
			if (cur != null && curType.Length > 0) secs.Add(new KeyValuePair<string, string>(curType, cur.ToString().Trim()));
			if (!multi || secs.Count < 2) return false;
			HashSet<string> types = new HashSet<string>();
			foreach (var kv in secs) types.Add(kv.Key);
			if (types.Count < 2) return false;   // 只有一种类型，不用拆

			int period = 0;
			foreach (Match m in Regex.Matches(qiText, "\\d+"))
			{
				int v;
				if (int.TryParse(m.Value, out v) && v > 0) { if (v > 999) v = v % 1000; period = v; }
			}
			if (period <= 0)
			{
				foreach (Match m in Regex.Matches(body, "\\d{1,3}\\s*期"))
				{
					int v; if (int.TryParse(Regex.Match(m.Value, "\\d+").Value, out v) && v > 0) { period = v; break; }
				}
			}
			if (period <= 0) period = 1;
			HashSet<string> saved = new HashSet<string>();
			foreach (var kv in secs)
			{
				string t = kv.Key;
				if (t != "三肖" && t != "四肖" && t != "五肖") continue;
				string bodyText = kv.Value ?? "";
				if (bodyText.Trim().Length == 0) continue;
				SaveCustom(t, period, bodyText);
				saved.Add(t);
			}
			if (saved.Count == 0) return false;
			// 原文件在三肖目录里：三肖那段已覆盖原文件；若没有三肖段就删掉原文件
			try
			{
				string threeDir = Path.Combine(XyDirs.Root, "自定义统计", "三肖");
				if (string.Equals(Path.GetDirectoryName(path), threeDir, StringComparison.OrdinalIgnoreCase) && !saved.Contains("三肖"))
				{
					File.Delete(path);
				}
			}
			catch { }
			return true;
		}
		catch { return false; }
	}

	/// <summary>把全部类型的历史记录合成一个文件（一键导入恢复所有类型用）。</summary>
	public static string WriteCombinedAutoBackup()
	{
		try
		{
			string dir = AutoBackupDir;
			Directory.CreateDirectory(dir);
			StringBuilder sb = new StringBuilder();
			string baseDir = Path.Combine(XyDirs.Root, "自定义统计");
			if (Directory.Exists(baseDir))
			{
				foreach (string d in Directory.GetDirectories(baseDir))
				{
					string k = Path.GetFileName(d);
					if (string.IsNullOrWhiteSpace(k)) continue;
					foreach (Entry e in ListCustom(k))
					{
						if (e == null) continue;
						sb.Append("类型=").Append(k).Append('\n');
						sb.Append("期号=").Append(e.Qi ?? "").Append('\n');
						sb.Append("----\n");
						sb.Append((e.Text ?? "").TrimEnd()).Append('\n');
						sb.Append('\n');
					}
				}
			}
			if (sb.Length == 0) return "";
			// 用户要求：所有类型合成一个配置文件，并且文件名带日期（一天一个），方便分辨
			string path = Path.Combine(dir, "历史记录_自动备份_" + DateTime.Now.ToString("yyyy-MM-dd") + ".txt");
			File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
			try
			{
				foreach (string old in Directory.GetFiles(dir, "历史记录_*_自动保存_*.txt"))
				{
					try { if (!string.Equals(old, path, StringComparison.OrdinalIgnoreCase)) File.Delete(old); } catch { }
				}
				string undated = Path.Combine(dir, "历史记录_自动备份.txt");
				if (File.Exists(undated)) File.Delete(undated);
			}
			catch { }
			return path;
		}
		catch
		{
			return "";
		}
	}

	/// <summary>找最新一份「全部类型」自动备份。</summary>
	public static string FindLatestAllAutoBackup()
	{
		try
		{
			string dir = AutoBackupDir;
			if (!Directory.Exists(dir)) return "";
			string[] dated = Directory.GetFiles(dir, "历史记录_自动备份_*.txt");
			if (dated.Length > 0)
			{
				Array.Sort(dated, StringComparer.OrdinalIgnoreCase);
				return dated[dated.Length - 1];
			}
			string one = Path.Combine(dir, "历史记录_自动备份.txt");
			if (File.Exists(one)) return one;
			string[] files = Directory.GetFiles(dir, "历史记录_全部类型_自动保存_*.txt");
			if (files.Length == 0) return "";
			Array.Sort(files, StringComparer.OrdinalIgnoreCase);
			return files[files.Length - 1];
		}
		catch
		{
			return "";
		}
	}

	/// <summary>找某类型最新的自动备份文件。</summary>
	public static string FindLatestAutoBackup(string kind)
	{
		try
		{
			string k = AutoBackupTypeKey(kind);
			string dir = AutoBackupDir;
			if (!Directory.Exists(dir)) return "";
			string[] dated = Directory.GetFiles(dir, "历史记录_自动备份_*.txt");
			if (dated.Length > 0)
			{
				Array.Sort(dated, StringComparer.OrdinalIgnoreCase);
				return dated[dated.Length - 1];
			}
			string one = Path.Combine(dir, "历史记录_自动备份.txt");
			if (File.Exists(one)) return one;
			string prefix = "历史记录_" + SafeDirName(k) + "_自动保存_";
			string[] files = Directory.GetFiles(dir, prefix + "*.txt");
			if (files.Length == 0) return "";
			Array.Sort(files, StringComparer.OrdinalIgnoreCase);
			return files[files.Length - 1];
		}
		catch
		{
			return "";
		}
	}

	/// <summary>删除某类型自动保存的全部历史备份（删类型时一起清掉）。</summary>
	public static void DeleteAutoBackups(string kind)
	{
		try
		{
			string k = AutoBackupTypeKey(kind);
			string dir = AutoBackupDir;
			if (!Directory.Exists(dir)) return;
			string prefix = "历史记录_" + SafeDirName(k) + "_自动保存_";
			foreach (string f in Directory.GetFiles(dir, prefix + "*.txt"))
			{
				try { File.Delete(f); } catch { }
			}
			try { WriteCombinedAutoBackup(); } catch { }
		}
		catch
		{
		}
	}
	private static string BodyOf(string[] lines)
	{
		StringBuilder sb = new StringBuilder();
		bool body = false;
		foreach (string line in lines)
		{
			if (!body) { if (line == "----") body = true; continue; }
			sb.AppendLine(line);
		}
		return sb.ToString();
	}

	private static int RepeatOf(string[] lines)
	{
		foreach (string line in lines)
			if (line.StartsWith("重复=", StringComparison.Ordinal))
			{
				int n;
				return int.TryParse(line.Substring(3).Trim(), out n) && n > 0 ? n : 1;
			}
		return 1;
	}

	/// <summary>正文指纹：去掉时间戳/空白后的 SHA256（同一份统计重复抓取指纹相同）。</summary>
	public static string Fingerprint(string text)
	{
		try
		{
			string[] lines = (text ?? "").Replace("\r", "").Split('\n');
			StringBuilder sb = new StringBuilder();
			foreach (string raw in lines)
			{
				string line = raw.Trim();
				if (line.Length == 0) continue;
				if (line.StartsWith("保存时间") || line.StartsWith("期号=") || line.StartsWith("类型=")
					|| line.StartsWith("指纹=") || line.StartsWith("重复=") || line == "----") continue;
				sb.Append(line).Append('\n');
			}
			using (System.Security.Cryptography.SHA256 sha = System.Security.Cryptography.SHA256.Create())
			{
				byte[] h = sha.ComputeHash(Encoding.UTF8.GetBytes(sb.ToString()));
				StringBuilder hex = new StringBuilder();
				foreach (byte b in h) hex.Append(b.ToString("x2"));
				return hex.ToString();
			}
		}
		catch { return ""; }
	}

	/// <summary>历史记录导出/导入用的备份条。</summary>
	public sealed class HistoryExportEntry
	{
		public string Kind { get; set; } = "";
		public string Qi { get; set; } = "";
		public string Type { get; set; } = "";
		public string SavedAt { get; set; } = "";
		public string Text { get; set; } = "";
		public int Star { get; set; } = -1;
		public int Repeat { get; set; } = 1;
	}

	public sealed class HistoryExportFile
	{
		public string App { get; set; } = "AI数据大师";
		public string Kind { get; set; } = "history";
		public int Version { get; set; } = 1;
		public string ExportedAt { get; set; } = "";
		public int Count { get; set; }
		public List<HistoryExportEntry> Entries { get; set; } = new List<HistoryExportEntry>();
	}

	/// <summary>导出全部类型的历史记录（XY\自定义统计\*）成一个 JSON 文本；count=条数。</summary>
	public static string ExportHistoryJson(out int count, out string error)
	{
		count = 0;
		error = "";
		try
		{
			string root = Path.Combine(XyDirs.Root, "自定义统计");
			List<HistoryExportEntry> entries = new List<HistoryExportEntry>();
			if (Directory.Exists(root))
			{
				foreach (string dir in Directory.GetDirectories(root).OrderBy(x => x, StringComparer.Ordinal))
				{
					string kind = Path.GetFileName(dir);
					List<Entry> list;
					try { list = ListCustom(kind); } catch { continue; }
					foreach (Entry e in list)
					{
						if (e == null || string.IsNullOrWhiteSpace(e.Text)) continue;
						entries.Add(new HistoryExportEntry
						{
							Kind = kind,
							Qi = e.Qi ?? "",
							Type = e.Type ?? "",
							SavedAt = e.SavedAt ?? "",
							Text = e.Text ?? "",
							Star = e.Star,
							Repeat = e.Repeat
						});
					}
				}
			}
			entries = entries.OrderBy(e => e.Kind, StringComparer.Ordinal).ThenBy(e => e.Qi, StringComparer.Ordinal).ToList();
			count = entries.Count;
			HistoryExportFile file = new HistoryExportFile { ExportedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), Count = count, Entries = entries };
			JsonSerializerOptions opt = new JsonSerializerOptions { WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
			return JsonSerializer.Serialize(file, opt);
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return "";
		}
	}

	/// <summary>导入历史记录备份（JSON 导出文件）：按类型写回；重复/同期已有的跳过，不覆盖现有。</summary>
	/// <summary>最近一次导入涉及的类型（按出现顺序；导入后界面据此切到对应类型展示）。</summary>
	public static List<string> LastImportKinds = new List<string>();

	public static bool ImportHistoryJson(string json, out int added, out int skipped, out string error)
	{
		added = 0; skipped = 0; error = "";
		try
		{
			if (string.IsNullOrWhiteSpace(json)) { error = "文件是空的"; return false; }
			HistoryExportFile file = null;
			try
			{
				file = JsonSerializer.Deserialize<HistoryExportFile>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
			}
			catch (Exception ex) { error = "不是有效的历史记录备份文件（" + ex.Message + "）"; return false; }
			if (file == null || file.Entries == null || file.Entries.Count == 0) { error = "备份文件里没有历史记录"; return false; }
			return ImportHistoryEntries(file.Entries, out added, out skipped, out error);
		}
		catch (Exception ex) { error = ex.Message; return false; }
	}

	/// <summary>
	/// 导入历史记录：自动识别 .json（导出文件）或 .txt（XY\历史记录自动备份\历史记录_自动备份_YYYY-MM-DD.txt 自动备份）。
	/// 按类型合并；重复内容/同类型同期已有的跳过，不覆盖现有记录。
	/// </summary>
	public static bool ImportHistoryText(string text, out int added, out int skipped, out string error)
	{
		added = 0; skipped = 0; error = "";
		try
		{
			if (string.IsNullOrWhiteSpace(text)) { error = "文件是空的"; return false; }
			string t = text.TrimStart('\uFEFF', ' ', '\r', '\n', '\t');
			if (t.StartsWith("{", StringComparison.Ordinal)) return ImportHistoryJson(text, out added, out skipped, out error);
			List<HistoryExportEntry> list = ParseAutoBackupTxt(text);
			if (list.Count == 0)
			{
				error = "不是有效的历史记录备份（支持 .json 导出文件，或 历史记录_自动备份_*.txt 自动备份）";
				return false;
			}
			return ImportHistoryEntries(list, out added, out skipped, out error);
		}
		catch (Exception ex) { error = ex.Message; return false; }
	}

	/// <summary>解析自动备份 TXT：每条「类型=xxx / 期号=xxx / ---- / 正文」，多条连写；也兼容旧版单类型文件。</summary>
	private static List<HistoryExportEntry> ParseAutoBackupTxt(string text)
	{
		List<HistoryExportEntry> list = new List<HistoryExportEntry>();
		if (string.IsNullOrEmpty(text)) return list;
		string curKind = "", curQi = "";
		bool inBody = false;
		StringBuilder body = new StringBuilder();
		Action flush = delegate
		{
			string bt = body.ToString().Trim();
			if (bt.Length > 0 && (curKind.Length > 0 || curQi.Length > 0))
				list.Add(new HistoryExportEntry { Kind = curKind, Qi = curQi, Type = curKind, Text = bt, Star = -1, SavedAt = "" });
			body.Clear();
		};
		foreach (string raw0 in text.Replace("\r", "").Split('\n'))
		{
			string line = raw0 ?? "";
			string trimmed = line.Trim();
			if (!inBody)
			{
				if (trimmed.StartsWith("类型=", StringComparison.Ordinal)) curKind = trimmed.Substring(3).Trim();
				else if (trimmed.StartsWith("期号=", StringComparison.Ordinal)) curQi = trimmed.Substring(3).Trim();
				else if (trimmed == "----") { inBody = true; body.Clear(); }
				continue;
			}
			// 正文里遇到下一条的「类型=」→ 收尾并切到下一条
			if (trimmed.StartsWith("类型=", StringComparison.Ordinal) && body.Length > 0)
			{
				flush();
				curKind = trimmed.Substring(3).Trim(); curQi = ""; inBody = false;
				continue;
			}
			body.Append(line).Append('\n');
		}
		flush();
		return list;
	}

	private static bool ImportHistoryEntries(List<HistoryExportEntry> entries, out int added, out int skipped, out string error)
	{
		added = 0;
		skipped = 0;
		error = "";
		try { LastImportKinds = new List<string>(); } catch { }
		try
		{
			if (entries == null || entries.Count == 0) { error = "备份文件里没有历史记录"; return false; }
			Dictionary<string, HashSet<string>> fps = new Dictionary<string, HashSet<string>>(StringComparer.Ordinal);
			Dictionary<string, HashSet<int>> periods = new Dictionary<string, HashSet<int>>(StringComparer.Ordinal);
			string root = Path.Combine(XyDirs.Root, "自定义统计");
			foreach (HistoryExportEntry it in entries)
			{
				if (it == null || string.IsNullOrWhiteSpace(it.Text)) { skipped++; continue; }
				string kind = (it.Kind ?? "").Trim();
				if (kind.Length == 0) kind = "三肖";
				try { if (!LastImportKinds.Contains(kind)) LastImportKinds.Add(kind); } catch { }
				HashSet<string> fset;
				HashSet<int> pset;
				if (!fps.TryGetValue(kind, out fset))
				{
					List<Entry> old = ListCustom(kind);
					fset = new HashSet<string>(old.Where(x => x != null && !string.IsNullOrEmpty(x.Fingerprint)).Select(x => x.Fingerprint));
					pset = new HashSet<int>(old.Where(x => x != null).Select(x => PeriodOfQi(x.Qi)));
					fps[kind] = fset;
					periods[kind] = pset;
				}
				else pset = periods[kind];
				string fp = Fingerprint(it.Text);
				if (fp.Length > 0 && fset.Contains(fp)) { skipped++; continue; }
				int period = PeriodOfQi(it.Qi);
				if (period > 0 && pset.Contains(period)) { skipped++; continue; }
				string dir = Path.Combine(root, SafeDirName(kind));
				Directory.CreateDirectory(dir);
				string qi = string.IsNullOrWhiteSpace(it.Qi) ? (period > 0 ? period + "期" : "") : it.Qi.Trim();
				string prefix = string.IsNullOrWhiteSpace(it.Type) ? kind : it.Type.Trim();
				string path = period > 0
					? Path.Combine(dir, SafeDirName(kind) + "_" + period + ".txt")
					: Path.Combine(dir, SafeDirName(kind) + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + ".txt");
				string basePath = path;
				int suffix = 1;
				while (File.Exists(path)) { path = basePath.Substring(0, basePath.Length - 4) + "_" + suffix + ".txt"; suffix++; }
				string savedAt = string.IsNullOrWhiteSpace(it.SavedAt) ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") : it.SavedAt.Trim();
				WriteEntry(path, qi, prefix, savedAt, it.Text ?? "", fp, 1);
				if (it.Star == 0 || it.Star == 1) { try { SetStar(path, it.Star == 1); } catch { } }
				fset.Add(fp);
				if (period > 0) pset.Add(period);
				added++;
			}
			try { WriteCombinedAutoBackup(); } catch { }
			return true;
		}
		catch (Exception ex)
		{
			error = ex.Message;
			return false;
		}
	}

	private static int PeriodOfQi(string qi)
	{
		try
		{
			Match m = Regex.Match(qi ?? "", @"\d+");
			int n;
			return m.Success && int.TryParse(m.Value, out n) ? n : 0;
		}
		catch { return 0; }
	}

	private static void WriteEntry(string path, string qi, string prefix, string savedAt, string text, string fp, int repeat)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("期号=").Append(qi ?? "").Append("\r\n");
		if (!string.IsNullOrEmpty(prefix)) sb.Append("类型=").Append(prefix.Trim()).Append("\r\n");
		sb.Append("保存时间=").Append(savedAt ?? "").Append("\r\n");
		sb.Append("指纹=").Append(fp ?? "").Append("\r\n");
		sb.Append("重复=").Append(Math.Max(1, repeat)).Append("\r\n");
		sb.Append("----\r\n");
		sb.Append(text ?? "");
		File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
	}

	/// <summary>历史记录里某一行「不统计」：写回文件加/去掉 [不统计] 前缀（不删数据）。</summary>
	public static bool SetLineExcluded(string path, string bodyLine, bool exclude)
	{
		try
		{
			if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;
			string[] lines = File.ReadAllLines(path, Encoding.UTF8);
			bool changed = false;
			string mark = "[不统计]" + bodyLine;
			for (int i = 0; i < lines.Length; i++)
			{
				if (exclude)
				{
					if (lines[i] == bodyLine) { lines[i] = mark; changed = true; }
				}
				else
				{
					if (lines[i] == mark) { lines[i] = bodyLine; changed = true; }
				}
			}
			if (changed) File.WriteAllLines(path, lines, new UTF8Encoding(false));
			return true;
		}
		catch { return false; }
	}

	/// <summary>手动加星/取消：写回记录文件头 star=1/0（保留正文与其它字段）。</summary>
	public static bool SetStar(string path, bool star)
	{
		try
		{
			if (string.IsNullOrEmpty(path) || !File.Exists(path)) return false;
			string[] lines = File.ReadAllLines(path, Encoding.UTF8);
			List<string> outLines = new List<string>();
			bool put = false;
			foreach (string line in lines)
			{
				if (line.StartsWith("star=", StringComparison.Ordinal)) { outLines.Add("star=" + (star ? "1" : "0")); put = true; }
				else outLines.Add(line);
			}
			if (!put)
			{
				int at = outLines.FindIndex(x => x == "----");
				if (at < 0) at = outLines.Count;
				outLines.Insert(at, "star=" + (star ? "1" : "0"));
			}
			File.WriteAllLines(path, outLines, new UTF8Encoding(false));
			return true;
		}
		catch { return false; }
	}
	/// <summary>最近一次 SaveCustom：是否内容重复 / 当前重复次数。</summary>
	public static bool LastSaveDuplicate { get; private set; }
	public static int LastRepeat { get; private set; }

	public sealed class Entry
	{
		public string Path = "";
		public string Qi = "";
		/// <summary>存档类型（「一肖」这类带前缀的存档；普通三/四/五肖为空）。</summary>
		public string Type = "";
		public string SavedAt = "";
		public string Text = "";
		/// <summary>正文指纹（去时间戳/空白后的 SHA256），同一指纹只留一条。</summary>
		public string Fingerprint = "";
		/// <summary>重复抓取次数（同内容抓过几次）。</summary>
		public int Repeat = 1;
		/// <summary>手动加星：1=命中，0=未命中，-1=未设置（用自动判定）。</summary>
		public int Star = -1;
	}

	public static List<Entry> List()
	{
		return List("");
	}

	/// <summary>按类型列存档：kind = 「一肖」/「七尾」/ 其它（3-5肖）。</summary>
	public static List<Entry> List(string kind)
	{
		return ListIn(DirOf(kind));
	}

	private static List<Entry> ListIn(string dir)
	{
		List<Entry> list = new List<Entry>();
		try
		{
			if (!Directory.Exists(dir)) return list;
			string[] files = Directory.GetFiles(dir, "*.txt");
			Array.Sort(files, StringComparer.OrdinalIgnoreCase);
			foreach (string f in files)
			{
				Entry e = new Entry { Path = f };
				string[] lines = File.ReadAllLines(f, Encoding.UTF8);
				foreach (string line in lines)
				{
					if (line.StartsWith("期号=", StringComparison.Ordinal)) e.Qi = line.Substring(3).Trim();
					else if (line.StartsWith("类型=", StringComparison.Ordinal)) e.Type = line.Substring(3).Trim();
					else if (line.StartsWith("保存时间=", StringComparison.Ordinal)) e.SavedAt = line.Substring(5).Trim();
					else if (line.StartsWith("指纹=", StringComparison.Ordinal)) e.Fingerprint = line.Substring(3).Trim();
					else if (line.StartsWith("重复=", StringComparison.Ordinal)) { int n; if (int.TryParse(line.Substring(3).Trim(), out n) && n > 0) e.Repeat = n; }
					else if (line.StartsWith("star=", StringComparison.Ordinal)) { int st; if (int.TryParse(line.Substring(5).Trim(), out st)) e.Star = st; }
					else if (line == "----") continue;
					else e.Text += line + "\n";
				}
				if (string.IsNullOrEmpty(e.Fingerprint)) e.Fingerprint = Fingerprint(e.Text);
				list.Add(e);
			}
			// 同一指纹只留一条：保留最早保存时间、重复次数相加，并把合并结果写回存储（删掉多余文件）
			Dictionary<string, Entry> map = new Dictionary<string, Entry>();
			List<Entry> merged = new List<Entry>();
			foreach (Entry e in list)
			{
				if (string.IsNullOrEmpty(e.Fingerprint)) { merged.Add(e); continue; }
				Entry first;
				if (!map.TryGetValue(e.Fingerprint, out first)) { map[e.Fingerprint] = e; merged.Add(e); continue; }
				first.Repeat = Math.Max(1, first.Repeat) + Math.Max(1, e.Repeat);
				// 保留最早的保存时间（字符串 yyyy-MM-dd HH:mm:ss 可直接比较）
				if (!string.IsNullOrEmpty(e.SavedAt) && (string.IsNullOrEmpty(first.SavedAt) || string.CompareOrdinal(e.SavedAt, first.SavedAt) < 0))
					first.SavedAt = e.SavedAt;
				try { File.Delete(e.Path); } catch { }
				try
				{
					WriteEntry(first.Path, first.Qi, first.Type, first.SavedAt, first.Text, first.Fingerprint, first.Repeat);
				}
				catch { }
			}
			return merged;
		}
		catch
		{
		}
		return list;
	}

	/// <summary>开奖记录所属的年份（日期前 4 位；取不到就按今年，绝不写死）。</summary>
	public static int DrawYear(Draw d)
	{
		int y = 0;
		try
		{
			if (d != null && !string.IsNullOrEmpty(d.Date) && d.Date.Length >= 4)
				int.TryParse(d.Date.Substring(0, 4), out y);
		}
		catch
		{
		}
		if (y < 1900 || y > 3000) y = DateTime.Now.Year;
		// 生肖年以春节为界：春节那期之前仍用上一年的生肖表（例如 2027-01 的开奖按 2026 马年算）
		try
		{
			if (d != null && !string.IsNullOrEmpty(d.Date))
			{
				DateTime dt;
				if (DateTime.TryParse(d.Date, out dt)) y = MxyEngine.LunarYear(dt);
			}
		}
		catch { }
		return y;
	}

	/// <summary>
	/// 按（期号, 年份）在开奖库里找那一期。期号每年都从 001 重新数，
	/// 所以 preferYear &gt; 0 时只认同一年的记录——找不到就返回 null，
	/// 绝不能拿去年同号的那一期来冒充（否则会标错 ★）。
	/// preferYear &lt;= 0 时退回「最近的一条同号记录」（兼容旧调用）。
	/// </summary>
	public static Draw FindDraw(int period, int preferYear)
	{
		try
		{
			if (period <= 0) return null;
			Draw hit = FindInRows(DrawStore.Rows, period, preferYear);
			if (hit != null) return hit;
			// 用户反馈：抓取历史没加 🔥 —— 抓取（一肖/七尾/三肖…）用的是每日六合彩期号；
			// 主页选了澳门5分/宾果/CC六合后，当前开奖库期号对不上，就到每日六合彩的本地开奖库里找。
			DrawType cur = null;
			try { cur = DrawRepo.Cur; } catch { }
			DrawType[] order = null;
			try { order = DrawRepo.Types.ToArray(); } catch { }
			if (order == null) return null;
			// 当前是每日六合彩就先查它（已查过），其余按 新澳→香港→老澳→台湾→福彩 的常见顺序
			foreach (DrawType t in order)
			{
				if (t == null || t.IsCcPw || t.IsBingo || t.IsCc6 || t.AutoRefreshSeconds > 0) continue;
				if (cur != null && t.Name == cur.Name) continue;
				try
				{
					string lp = DrawRepo.LocalPath(t);
					if (string.IsNullOrEmpty(lp) || !System.IO.File.Exists(lp)) continue;
					List<Draw> rows = DrawStore.Parse(System.IO.File.ReadAllText(lp));
					hit = FindInRows(rows, period, preferYear);
					if (hit != null) return hit;
				}
				catch { }
			}
		}
		catch
		{
		}
		return null;
	}

	private static Draw FindInRows(List<Draw> rows, int period, int preferYear)
	{
		try
		{
			if (rows == null || rows.Count == 0) return null;
			for (int i = rows.Count - 1; i >= 0; i--)
			{
				Draw d = rows[i];
				if (d == null || d.Period != period) continue;
				if (preferYear <= 0) return d;
				if (DrawYear(d) == preferYear) return d;
			}
		}
		catch { }
		return null;
	}

	/// <summary>兜底：把每日六合彩的本地开奖文件先准备好（没有就读包内落一份），供 FindDraw 跨彩种找开奖。</summary>
	public static async Task EnsureFallbackDrawsAsync()
	{
		try
		{
			foreach (DrawType t in DrawRepo.Types)
			{
				if (t == null || t.IsCcPw || t.IsBingo || t.IsCc6 || t.AutoRefreshSeconds > 0) continue;
				try
				{
					string lp = DrawRepo.LocalPath(t);
					if (string.IsNullOrEmpty(lp) || System.IO.File.Exists(lp)) continue;
					await DrawRepo.LoadForAsync(t);
				}
				catch { }
			}
		}
		catch { }
	}

	/// <summary>
	/// 该期「开出的生肖」集合：7 个球（6 个平码 + 特码）各自的生肖，开出几个算几个。
	/// 和 SpecialZodiac 用同一套换算：MxyEngine.ShengXiaoOf + ShengXiaoNames(开奖日期那年)。
	/// 开奖库里没有这一年这一期就返回空集合（只排版、不标 ★）。
	/// </summary>
	public static HashSet<string> DrawnZodiacs(int period, int preferYear)
	{
		HashSet<string> set = new HashSet<string>();
		try
		{
			Draw d = FindDraw(period, preferYear);
			if (d == null || d.Balls == null) return set;
			string[] sxs = MxyEngine.ShengXiaoNames(DrawYear(d));
			if (sxs == null || sxs.Length < 12) return set;
			int count = d.BallCount > 0 ? d.BallCount : 7;
			if (count > d.Balls.Length) count = d.Balls.Length;
			for (int k = 0; k < count; k++)
			{
				int idx = MxyEngine.ShengXiaoOf(d.Balls[k]);
				if (idx < 1 || idx > 12) continue;
				string z = sxs[idx - 1];
				if (!string.IsNullOrEmpty(z) && z.Length == 1) set.Add(z);
			}
		}
		catch
		{
		}
		return set;
	}

	/// <summary>按开奖库找出某一期的特肖（特别号的生肖），找不到返回空。</summary>
	public static string SpecialZodiac(int period)
	{
		return SpecialZodiac(period, 0);
	}

	/// <summary>同上；preferYear &gt; 0 时只认这一年这一期（见 FindDraw）。</summary>
	public static string SpecialZodiac(int period, int preferYear)
	{
		try
		{
			Draw d = FindDraw(period, preferYear);
			if (d == null || d.Balls == null) return "";
			int ball = d.Balls.Length > 6 ? d.Balls[6] : 0;
			if (ball <= 0) return "";
			string[] sxs = MxyEngine.ShengXiaoNames(DrawYear(d));
			int idx = MxyEngine.ShengXiaoOf(ball);
			if (sxs.Length >= 12 && idx >= 1 && idx <= 12) return sxs[idx - 1];
		}
		catch
		{
		}
		return "";
	}

	/// <summary>该期特码（特别号那个球；开奖库没有这一期返回 0）。和 SpecialZodiac 同一口径。</summary>
	public static int SpecialBall(int period, int preferYear)
	{
		try
		{
			Draw d = FindDraw(period, preferYear);
			if (d == null || d.Balls == null) return 0;
			int ball = d.Balls.Length > 6 ? d.Balls[6] : 0;
			return ball > 0 ? ball : 0;
		}
		catch
		{
			return 0;
		}
	}

	/// <summary>该期特码尾数（0-9）；拿不到该期开奖返回 -1（历史页据此不标星）。</summary>
	public static int SpecialTail(int period, int preferYear)
	{
		int ball = SpecialBall(period, preferYear);
		return ball > 0 ? ball % 10 : -1;
	}

	/// <summary>料记录：存到 XY\三肖统计\料记录\NNN期.txt（与三肖统计分开）。</summary>
	public static string SaveMaterial(int period, string text)
	{
		try
		{
			string dir = System.IO.Path.Combine(XyDirs.Root, "三肖统计", "料记录");
			System.IO.Directory.CreateDirectory(dir);
			string path = System.IO.Path.Combine(dir, period + "期.txt");
			System.IO.File.WriteAllText(path, text ?? "", System.Text.Encoding.UTF8);
			return path;
		}
		catch
		{
			return "";
		}
	}
}
