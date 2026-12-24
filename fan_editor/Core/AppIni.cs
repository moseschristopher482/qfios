using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FanEditor
{
	/// <summary>
	/// exe 同目录的 FanEditor.ini：记住各对话框上次进入的目录 + 最近用过的目录（下拉用）。
	/// 形如：
	///   last.open=D:\逍遥\新澳\XY\方案组\杀3尾
	///   last.save=D:\...
	///   last.open.recent.1=...（最多 5 条）
	/// 目录不存在就退回默认（D:\逍遥\新澳\XY\方案组，再不行 exe 目录）。
	/// </summary>
	internal static class AppIni
	{
		public const string DefaultDir = @"D:\逍遥\新澳\XY\方案组";
		public const int RecentMax = 5;

		private static readonly object Lock = new object();

		/// <summary>配置目录：%APPDATA%\FanEditor（exe 目录不再放任何文件）。</summary>
		public static string AppDataDir
		{
			get
			{
				try
				{
					string root = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
					if (string.IsNullOrEmpty(root)) root = Path.GetTempPath();
					return Path.Combine(root, "FanEditor");
				}
				catch { return Path.Combine(Path.GetTempPath(), "FanEditor"); }
			}
		}

		public static string IniPath
		{
			get
			{
				string ov = Environment.GetEnvironmentVariable("FANEDITOR_INI");
				if (!string.IsNullOrEmpty(ov)) return ov;
				return Path.Combine(AppDataDir, "FanEditor.ini");
			}
		}

		/// <summary>目录不存在就退回默认目录（默认也没有就 exe 目录）。</summary>
		public static string Fallback(string dir)
		{
			if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) return dir;
			if (Directory.Exists(DefaultDir)) return DefaultDir;
			try { return AppContext.BaseDirectory; } catch { return "."; }
		}

		public static Dictionary<string, string> Read()
		{
			Dictionary<string, string> map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
			try
			{
				string p = IniPath;
				if (!File.Exists(p)) return map;
				foreach (string raw in File.ReadAllLines(p, Encoding.UTF8))
				{
					string line = raw.Trim();
					if (line.Length == 0 || line.StartsWith(";") || line.StartsWith("#")) continue;
					int eq = line.IndexOf('=');
					if (eq <= 0) continue;
					map[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim();
				}
			}
			catch { }
			return map;
		}

		public static string Get(string key)
		{
			Dictionary<string, string> map = Read();
			string v;
			return map.TryGetValue(key, out v) ? v : "";
		}

		/// <summary>取上次目录（不存在就回默认）。</summary>
		public static string GetDir(string key)
		{
			return Fallback(Get(key));
		}

		public static void Set(string key, string value)
		{
			lock (Lock)
			{
				Dictionary<string, string> map = Read();
				map[key] = value ?? "";
				Write(map);
			}
		}

		/// <summary>记住目录（同时压进该 key 的最近列表）。文件路径也行，会自动取目录。</summary>
		public static void SetDir(string key, string pathOrDir)
		{
			if (string.IsNullOrEmpty(pathOrDir)) return;
			string dir = pathOrDir;
			try { if (File.Exists(pathOrDir)) dir = Path.GetDirectoryName(pathOrDir); } catch { }
			if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
			lock (Lock)
			{
				Dictionary<string, string> map = Read();
				map[key] = dir;
				List<string> recent = RecentFrom(map, key);
				recent.RemoveAll(delegate (string d) { return string.Equals(d, dir, StringComparison.OrdinalIgnoreCase); });
				recent.Insert(0, dir);
				while (recent.Count > RecentMax) recent.RemoveAt(recent.Count - 1);
				for (int i = 0; i < RecentMax; i++)
				{
					string k = key + ".recent." + (i + 1);
					if (i < recent.Count) map[k] = recent[i];
					else map.Remove(k);
				}
				Write(map);
			}
		}


		/// <summary>把某个 key 记的目录退到上一级；已在根目录时 atRoot=true（不修改）。</summary>
		public static string UpDir(string key, out bool atRoot)
		{
			atRoot = false;
			string cur = GetDir(key);
			try
			{
				DirectoryInfo d = new DirectoryInfo(cur);
				if (d.Parent == null) { atRoot = true; return cur; }
				SetDir(key, d.Parent.FullName);
				return d.Parent.FullName;
			}
			catch { atRoot = true; return cur; }
		}
		/// <summary>最近用过的目录（新的在前，最多 5 个）。</summary>
		public static List<string> Recent(string key)
		{
			return RecentFrom(Read(), key);
		}

		private static List<string> RecentFrom(Dictionary<string, string> map, string key)
		{
			List<string> list = new List<string>();
			for (int i = 1; i <= RecentMax; i++)
			{
				string v;
				if (map.TryGetValue(key + ".recent." + i, out v) && !string.IsNullOrEmpty(v)) list.Add(v);
			}
			return list;
		}

		private static void Write(Dictionary<string, string> map)
		{
			try
			{
				List<string> keys = new List<string>(map.Keys);
				keys.Sort(StringComparer.OrdinalIgnoreCase);
				StringBuilder sb = new StringBuilder();
				sb.Append("; FanEditor 配置（自动生成，可删）\r\n");
				for (int i = 0; i < keys.Count; i++)
				{
					if (string.IsNullOrEmpty(map[keys[i]])) continue;
					sb.Append(keys[i]).Append('=').Append(map[keys[i]]).Append("\r\n");
				}
				Directory.CreateDirectory(Path.GetDirectoryName(IniPath));
				File.WriteAllText(IniPath, sb.ToString(), new UTF8Encoding(true));
			}
			catch { }
		}
	}
}
