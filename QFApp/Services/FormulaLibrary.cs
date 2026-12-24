using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 各窗口共用的「公式库」——XY/公式库 目录下的 .txt / .xyk。
/// 一个窗口存进去，别的窗口（批量、验证、分组…）都能在这里选出来用。
/// </summary>
public static class FormulaLibrary
{
	/// <summary>公式库根目录（不存在就建）。</summary>
	public static string Dir
	{
		get
		{
			XyDirs.Ensure();
			return XyDirs.LibDir;
		}
	}

	/// <summary>目录里有没有公式库文件（.txt/.xyk，或方案生成的无后缀文件）。</summary>
	private static bool HasLibraryFiles(string dir)
	{
		try
		{
			foreach (string f in Directory.GetFiles(dir))
			{
				string ext = Path.GetExtension(f).ToLowerInvariant();
				if (ext == ".txt" || ext == ".xyk" || ext.Length == 0) return true;
			}
		}
		catch
		{
		}
		return false;
	}

	/// <summary>列出公式库文件（.txt/.xyk，递归，最近修改的在前）。</summary>
	public static List<string> Files()
	{
		List<string> list = new List<string>();
		try
		{
			if (!Directory.Exists(Dir)) return list;
			foreach (string f in Directory.GetFiles(Dir, "*.*", SearchOption.AllDirectories))
			{
				string ext = Path.GetExtension(f).ToLowerInvariant();
				if (ext == ".txt" || ext == ".xyk")
				{
					try { if (new FileInfo(f).Length <= 2) continue; } catch { }
				}
				if (ext.Length == 0)
				{
					// 以前写出来的无后缀文件：补上 .txt，手机「文件」里才认
					try
					{
						string fixedPath = f + ".txt";
						if (!File.Exists(fixedPath)) { File.Move(f, fixedPath); list.Add(fixedPath); continue; }
					}
					catch
					{
					}
				}
				if (ext == ".txt" || ext == ".xyk") list.Add(f);
			}
		}
		catch
		{
		}
		list.Sort(delegate (string a, string b)
		{
			try { return File.GetLastWriteTime(b).CompareTo(File.GetLastWriteTime(a)); }
			catch { return string.CompareOrdinal(a, b); }
		});
		return list;
	}

	/// <summary>公式库里含公式文件的子目录（相对路径，含根目录 ""），用于整目录导入。</summary>
	public static List<string> Directories()
	{
		List<string> list = new List<string>();
		try
		{
			string root = Dir;
			if (!Directory.Exists(root)) return list;
			if (HasLibraryFiles(root))
				list.Add("");
			foreach (string d in Directory.GetDirectories(root, "*", SearchOption.AllDirectories))
			{
				try
				{
					if (HasLibraryFiles(d))
					{
						string rel = d.Substring(root.Length).TrimStart(Path.DirectorySeparatorChar);
						list.Add(rel);
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list;
	}

	/// <summary>把一个目录（含子目录）里的公式库全部读出来拼成文本。</summary>
	public static string LoadDirectory(string rel, out int files, out int bad)
	{
		files = 0;
		bad = 0;
		StringBuilder sb = new StringBuilder();
		try
		{
			string dir = string.IsNullOrEmpty(rel) ? Dir : Path.Combine(Dir, rel);
			if (!Directory.Exists(dir)) return "";
			List<string> all = new List<string>(Directory.GetFiles(dir, "*.txt", SearchOption.AllDirectories));
			all.AddRange(Directory.GetFiles(dir, "*.xyk", SearchOption.AllDirectories));
			// 方案生成的公式库有时没有后缀名，也当成公式库读
			foreach (string f in Directory.GetFiles(dir, "*", SearchOption.AllDirectories))
			{
				if (Path.GetExtension(f).Length == 0) all.Add(f);
			}
			all.Sort(StringComparer.OrdinalIgnoreCase);
			foreach (string f in all)
			{
				int b;
				string text = LoadText(f, out b);
				bad += b;
				if (string.IsNullOrWhiteSpace(text)) continue;
				files++;
				sb.Append(text);
				if (!text.EndsWith("\n", StringComparison.Ordinal)) sb.Append('\n');
			}
		}
		catch
		{
		}
		return sb.ToString();
	}

	/// <summary>显示名：相对 公式库 的路径。</summary>
	public static string DisplayName(string path)
	{
		try
		{
			string root = Dir.TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;
			if (path.StartsWith(root, StringComparison.OrdinalIgnoreCase)) return path.Substring(root.Length);
		}
		catch
		{
		}
		return Path.GetFileName(path);
	}

	/// <summary>读成公式文本：.txt 原样；.xyk 转成一行一条公式。</summary>
	public static string LoadText(string path, out int bad)
	{
		bad = 0;
		if (string.IsNullOrEmpty(path) || !File.Exists(path)) return "";
		try
		{
			byte[] bytes = File.ReadAllBytes(path);
			if (bytes == null || bytes.Length == 0) return "";

			if (path.EndsWith(".xyk", StringComparison.OrdinalIgnoreCase))
			{
				try
				{
					List<XyRec> recs = XyGongshiIo.ReadFile(path, out bad);
					StringBuilder sb = new StringBuilder();
					foreach (XyRec r in recs) sb.Append(XyGongshiIo.Text(r)).Append('\n');
					if (sb.Length > 0) return sb.ToString();
				}
				catch
				{
					// 不是标准 .xyk 就按文本继续试
				}
			}
			// 文本文件：UTF-8 读不了就试 GBK/GB18030（桌面导出的公式库常是 ANSI）
			return DecodeText(bytes);
		}
		catch
		{
			return "";
		}
	}

	private static string DecodeText(byte[] bytes)
	{
		if (bytes.Length >= 2 && bytes[0] == 0xFF && bytes[1] == 0xFE)
		{
			return Encoding.Unicode.GetString(bytes, 2, bytes.Length - 2);
		}
		if (bytes.Length >= 2 && bytes[0] == 0xFE && bytes[1] == 0xFF)
		{
			return Encoding.BigEndianUnicode.GetString(bytes, 2, bytes.Length - 2);
		}
		if (bytes.Length >= 4 && bytes[0] != 0 && bytes[1] == 0 && bytes[2] != 0 && bytes[3] == 0)
		{
			// 无 BOM 的 UTF-16LE（记事本「Unicode」常见）
			return Encoding.Unicode.GetString(bytes);
		}
		if (bytes.Length >= 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF)
		{
			return Encoding.UTF8.GetString(bytes, 3, bytes.Length - 3);
		}
		try
		{
			return new UTF8Encoding(false, true).GetString(bytes);
		}
		catch
		{
		}
		try
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
			return Encoding.GetEncoding(936).GetString(bytes);
		}
		catch
		{
		}
		return Encoding.Latin1.GetString(bytes);
	}

	/// <summary>按公式内容判断属性，返回子文件夹名（尾数类 / 肖位类 / 单特类 …）。</summary>
	public static string ClassFolder(string text)
	{
		try
		{
			if (string.IsNullOrEmpty(text)) return "";
			string[] lines = text.Replace("\r", "").Split('\n');
			HashSet<string> known = null;
			try { known = new HashSet<string>(MxyEngine.ClassNames, StringComparer.Ordinal); } catch { }
			int scanned = 0;
			for (int li = 0; li < lines.Length && scanned < 300; li++, scanned++)
			{
				string line = (lines[li] ?? "").Trim();
				if (line.Length == 0) continue;
				// 形如 [L肖位类] / [D尾数类]（结果文本前面可能还有说明行，所以逐行找公式行）
				System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(line, @"\[[DL]?([^\]\[]+类)\]");
				if (m.Success)
				{
					string name = m.Groups[1].Value.Trim();
					if (name.Length > 0 && name != "单特类" && (known == null || known.Contains(name))) return name;
				}
				// 形如 [模12]
				System.Text.RegularExpressions.Match mm = System.Text.RegularExpressions.Regex.Match(line, @"\[模(\d+)\]");
				if (mm.Success && int.TryParse(mm.Groups[1].Value, out int mod))
				{
					for (int ci = 0; ci < XyClassTables.Count; ci++)
					{
						if (XyClassValue.ModOf(ci) == mod) { string nm = XyClassValue.NameOf(ci); if (nm != "单特类") return nm; }
					}
				}
			}
		}
		catch
		{
		}
		return "";
	}

	/// <summary>公式库下的 24 个属性文件夹（除「单特类」外，和 MxyEngine.ClassNames 一致）。</summary>
	public static string[] ClassFolders
	{
		get
		{
			List<string> list = new List<string>();
			try
			{
				foreach (string n in MxyEngine.ClassNames)
				{
					if (n == "单特类") continue;   // 单特类（号码）不建文件夹，留根目录
					list.Add(n);
				}
			}
			catch { }
			return list.ToArray();
		}
	}

	/// <summary>确保公式库下 24 个属性文件夹都存在（幂等）。</summary>
	public static int EnsureFolders()
	{
		int made = 0;
		try
		{
			if (!Directory.Exists(Dir)) Directory.CreateDirectory(Dir);
			foreach (string n in ClassFolders)
			{
				string p = Path.Combine(Dir, n);
				if (!Directory.Exists(p)) { Directory.CreateDirectory(p); made++; }
			}
		}
		catch { }
		return made;
	}

	/// <summary>把公式库根目录里已有的 txt/xyk 按属性移进子文件夹。返回移动数量。</summary>
	public static int OrganizeExisting()
	{
		int moved = 0;
		try
		{
			EnsureFolders();
			if (!Directory.Exists(Dir)) return 0;
			foreach (string f in Directory.GetFiles(Dir))
			{
				string ext = Path.GetExtension(f).ToLowerInvariant();
				if (ext != ".txt" && ext != ".xyk") continue;
				string text = "";
				try { text = LoadText(f, out _); } catch { }
				string folder = ClassFolder(text);
				if (folder.Length == 0) continue;
				string targetDir = Path.Combine(Dir, folder);
				Directory.CreateDirectory(targetDir);
				string target = Path.Combine(targetDir, Path.GetFileName(f));
				if (File.Exists(target)) continue;
				try { File.Move(f, target); moved++; } catch { }
			}
		}
		catch
		{
		}
		return moved;
	}

	/// <summary>把文本存进公式库（追加），返回实际路径。</summary>
	public static string Save(string name, string text, bool append)
	{
		if (string.IsNullOrWhiteSpace(text)) return "";   // 空内容不建空文件
		string file = Normalize(name);
		// 按属性分文件夹（尾数类/肖位类/单特类…），读不出属性就放根目录
		string folder = ClassFolder(text);
		string path = folder.Length > 0 ? Path.Combine(Path.Combine(Dir, folder), file) : Path.Combine(Dir, file);
		string dir = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
		if (append && File.Exists(path))
			File.AppendAllText(path, (text ?? "") + "\n");
		else
			File.WriteAllText(path, text ?? "");
		return path;
	}

	/// <summary>另存为专用库 .xyk（120 字节记录）。</summary>
	public static string SaveZyk(string name, string text)
	{
		string file = Normalize(name);
		if (file.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)) file = file.Substring(0, file.Length - 4);
		if (!file.EndsWith(".xyk", StringComparison.OrdinalIgnoreCase)) file += ".xyk";
		string folder = ClassFolder(text);
		string path = folder.Length > 0 ? Path.Combine(Path.Combine(Dir, folder), file) : Path.Combine(Dir, file);
		string dir = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
		WriteZyk(path, text ?? "");
		return path;
	}

	/// <summary>把一行一条的公式文本转成专用库 .xyk（120 字节记录）。</summary>
	private static void WriteZyk(string path, string text)
	{
		int bad;
		List<FormulaParser.Formula> list = FormulaParser.Parse(text, out bad);
		if (list.Count == 0) return;
		List<XyRec> recs = new List<XyRec>();
		foreach (FormulaParser.Formula f in list)
		{
			int cls = XyClassValue.IndexOf(f.Tag);
			if (cls < 0) continue;
			XyRec r = new XyRec();
			r.Sort = f.SizeOrder ? 1 : 0;
			r.ClassIdx = cls;
			int n = f.Terms == null ? 0 : f.Terms.Length;
			if (n > 36) n = 36;
			r.Count = n;
			for (int i = 0; i < n; i++)
			{
				int v = f.Terms[i];
				r.Items[i] = v < 0 ? -v : v;
			}
			r.Number = f.Const;
			r.Dalei = 0;
			recs.Add(r);
		}
		if (recs.Count > 0) XyGongshiIo.WriteZyk(path, recs);
	}

	/// <summary>把用户输入的名字规整成安全的文件名（保留子目录，去掉非法字符）。</summary>
	public static string Normalize(string name)
	{
		string s = (name ?? "").Trim();
		if (s.Length == 0) s = "公式_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
		foreach (char c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_');
		s = s.Replace('\\', '/');
		if (s.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) || s.EndsWith(".xyk", StringComparison.OrdinalIgnoreCase))
			return s;
		return s + ".txt";
	}

	/// <summary>几行公式（界面提示用）。</summary>
	public static int CountLines(string text)
	{
		if (string.IsNullOrEmpty(text)) return 0;
		int n = 0;
		foreach (string l in text.Replace("\r", "").Split('\n'))
		{
			if (l.Trim().Length > 0) n++;
		}
		return n;
	}
}
