using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 逍遥格式的开奖数据文件：<c>XY\离线文本\2新澳.txt</c>
/// （「日期,期号,6 平码,T 特码」，GBK，按日期倒序，末行无换行）。
///
/// 手机端（Documents\XY\离线文本）和电脑版（exe\XY\离线文本，见 XBXY\Workspace.DrawFile）
/// 是同一个相对路径，所以这一份代码两边通用。
///
/// 写盘沿用 DrawUpdater 的安全策略：先写同目录临时文件，成功后原子替换，写前留一份
/// <c>2新澳.txt.bak-yyyyMMdd-HHmmss</c> 备份。格式/编码/行序跟随现有文件，不会被我们写坏。
/// </summary>
public static class ScrapeDrawFile
{
	/// <summary>目标文件：XY\离线文本\2新澳.txt。</summary>
	public static string FilePath
	{
		get
		{
			try { return Path.Combine(XyDirs.Root, "离线文本", "2新澳.txt"); }
			catch { return Path.Combine(Path.GetTempPath(), "2新澳.txt"); }
		}
	}

	/// <summary>读全部期次（解析不出就返回空表，绝不抛）。</summary>
	public static List<Draw> ReadAll()
	{
		List<Draw> rows;
		try
		{
			string path = FilePath;
			if (!File.Exists(path)) return new List<Draw>();
			byte[] raw = File.ReadAllBytes(path);
			string text = Decode(raw, out _);
			rows = DrawStore.Parse(text);
		}
		catch
		{
			return new List<Draw>();
		}
		return Dedupe(rows);
	}

	/// <summary>本地已有的（年份,期号）集合。</summary>
	public static HashSet<string> Keys()
	{
		HashSet<string> set = new HashSet<string>(StringComparer.Ordinal);
		foreach (Draw d in ReadAll()) set.Add(Key(d));
		return set;
	}

	/// <summary>
	/// 把抓到的一批记录并进 2新澳.txt：只增不减（同「日期+期号」已存在的一律不动），
	/// 写盘后按日期倒序、逗号 + T、GBK。返回合并后的总期数，added 是本次真正新增的期数。
	/// </summary>
	public static int Merge(IList<Draw> incoming, out int added)
	{
		added = 0;
		string path = FilePath;
		byte[] oldBytes = null;
		string enc = "GBK";
		bool comma = true;
		bool descending = true;
		List<Draw> local = new List<Draw>();
		try
		{
			if (File.Exists(path))
			{
				oldBytes = File.ReadAllBytes(path);
				string text = Decode(oldBytes, out enc);
				local = Dedupe(DrawStore.Parse(text));
				comma = DetectComma(text);
				if (local.Count >= 2) descending = Compare(local[0], local[local.Count - 1]) > 0;
			}
		}
		catch
		{
			local = new List<Draw>();
		}

		Dictionary<string, Draw> map = new Dictionary<string, Draw>(StringComparer.Ordinal);
		foreach (Draw d in local) map[Key(d)] = d;
		int before = map.Count;
		if (incoming != null)
		{
			foreach (Draw d in incoming)
			{
				if (d == null || string.IsNullOrEmpty(d.Date)) continue;
				string k = Key(d);
				if (map.ContainsKey(k)) continue;
				map[k] = d;
			}
		}
		added = map.Count - before;
		if (added == 0) return map.Count;

		List<Draw> all = new List<Draw>(map.Values);
		all.Sort(Compare);
		string outText = BuildText(all, comma, descending);
		byte[] bytes = Encode(outText, enc);

		string dir = Path.GetDirectoryName(Path.GetFullPath(path));
		if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

		// 备份（只留最近 5 份，做法同 DrawUpdater）
		if (oldBytes != null)
		{
			try
			{
				string bak = path + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
				int n = 1;
				string stem = bak;
				while (File.Exists(bak)) bak = stem + "-" + (n++).ToString(CultureInfo.InvariantCulture);
				File.Copy(path, bak, false);
				PruneBackups(path);
			}
			catch
			{
			}
		}

		string tmp = path + ".tmp-" + Environment.ProcessId.ToString(CultureInfo.InvariantCulture);
		try
		{
			File.WriteAllBytes(tmp, bytes);
			File.Move(tmp, path, true);
		}
		catch
		{
			try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
			added = 0;
			return map.Count - added;
		}
		return all.Count;
	}

	private static void PruneBackups(string path)
	{
		try
		{
			string dir = Path.GetDirectoryName(Path.GetFullPath(path));
			string name = Path.GetFileName(path);
			if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
			List<string> baks = new List<string>(Directory.GetFiles(dir, name + ".bak-*"));
			if (baks.Count <= 5) return;
			baks.Sort(delegate (string a, string b) { return -string.CompareOrdinal(a, b); });
			for (int i = 5; i < baks.Count; i++)
			{
				try { File.Delete(baks[i]); } catch { }
			}
		}
		catch
		{
		}
	}

	/// <summary>格式化成逍遥格式：<c>2026-12-10,344,34,36,38,20,23,40,T13</c>，CRLF，末行无换行。</summary>
	private static string BuildText(List<Draw> rows, bool comma, bool descending)
	{
		List<Draw> list = new List<Draw>(rows);
		list.Sort(Compare);
		if (descending) list.Reverse();

		StringBuilder sb = new StringBuilder(list.Count * 40 + 16);
		for (int i = 0; i < list.Count; i++)
		{
			Draw d = list[i];
			if (i > 0) sb.Append("\r\n");
			sb.Append(d.Date);
			int n = d.BallCount > 0 && d.BallCount <= d.Balls.Length ? d.BallCount : 7;
			if (comma)
			{
				sb.Append(',').Append(d.Period.ToString("D3", CultureInfo.InvariantCulture));
				for (int k = 0; k < 6; k++) sb.Append(',').Append(d.Balls[k].ToString("D2", CultureInfo.InvariantCulture));
				sb.Append(",T").Append(d.Balls[6].ToString("D2", CultureInfo.InvariantCulture));
			}
			else
			{
				sb.Append(' ').Append(d.Period.ToString("D3", CultureInfo.InvariantCulture));
				for (int k = 0; k < n; k++) sb.Append(' ').Append(d.Balls[k].ToString("D2", CultureInfo.InvariantCulture));
			}
		}
		return sb.ToString();
	}

	private static bool DetectComma(string text)
	{
		if (string.IsNullOrEmpty(text)) return true;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length < 8) continue;
			int comma = line.IndexOf(',');
			if (comma < 0) return false;
			int space = line.IndexOf(' ');
			return space < 0 || comma < space;
		}
		return true;
	}

	private static List<Draw> Dedupe(List<Draw> rows)
	{
		List<Draw> list = new List<Draw>();
		if (rows == null) return list;
		HashSet<string> seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (Draw d in rows)
		{
			if (d == null || string.IsNullOrEmpty(d.Date)) continue;
			if (!seen.Add(Key(d))) continue;
			list.Add(d);
		}
		return list;
	}

	private static string Key(Draw d)
	{
		return (d.Date ?? "") + "|" + d.Period.ToString(CultureInfo.InvariantCulture);
	}

	private static int Compare(Draw a, Draw b)
	{
		int c = string.CompareOrdinal(a.Date ?? "", b.Date ?? "");
		if (c != 0) return c;
		return a.Period.CompareTo(b.Period);
	}

	// ---------------- 编解码（GBK / UTF-8 自动判，跟现有文件走） ----------------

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
			System.Reflection.MethodInfo m = typeof(Encoding).GetMethod("RegisterProvider", new Type[] { typeof(EncodingProvider) });
			if (m != null && inst != null) m.Invoke(null, new object[] { inst });
		}
		catch
		{
		}
	}

	/// <summary>纯 ASCII 或合法 UTF-8 → UTF-8，否则 GBK（逍遥原文件就是 GBK）。</summary>
	public static string Decode(byte[] raw, out string enc)
	{
		enc = "GBK";
		if (raw == null || raw.Length == 0) return "";
		bool ascii = true;
		for (int i = 0; i < raw.Length; i++)
		{
			if (raw[i] >= 0x80) { ascii = false; break; }
		}
		if (ascii) { enc = "UTF-8"; return Encoding.UTF8.GetString(raw); }
		try
		{
			string utf8 = new UTF8Encoding(false, true).GetString(raw);
			enc = "UTF-8";
			return utf8;
		}
		catch
		{
		}
		EnsureCodePages();
		try { return Encoding.GetEncoding(936).GetString(raw); }
		catch { }
		char[] chars = new char[raw.Length];
		for (int i = 0; i < raw.Length; i++) chars[i] = (char)raw[i];
		return new string(chars);
	}

	public static byte[] Encode(string text, string enc)
	{
		text = text ?? "";
		if (string.Equals(enc, "UTF-8", StringComparison.OrdinalIgnoreCase))
			return new UTF8Encoding(false).GetBytes(text);
		EnsureCodePages();
		try { return Encoding.GetEncoding(936).GetBytes(text); }
		catch { return new UTF8Encoding(false).GetBytes(text); }
	}
}
