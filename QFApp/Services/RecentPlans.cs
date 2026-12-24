using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>「最近打开 / 常用」里的一个方案。</summary>
public sealed class RecentPlan
{
	/// <summary>绝对路径（打开时用）。</summary>
	public string Path;
	/// <summary>显示名（不带 .fan）。</summary>
	public string Name;
	/// <summary>打开次数（「常用」排序用，界面显示成「N 次」）。</summary>
	public int Count;
	public DateTime Last;
}

/// <summary>
/// 最近打开 / 常用的方案，记在 <c>XY\最近方案.txt</c>（一行一个：次数 TAB 时间 TAB 相对路径）。
///
/// 用途：方案列表第一次渲染时先摆这 20 行，页面立刻有内容，不用等目录枚举完。
/// 路径存成「相对 XY 根目录」的写法（分隔符统一 '/')，iOS 重装后 Documents 容器号变了也还能认；
/// 不在 XY 里的（用户自己导入到别处）就存绝对路径。
/// 文件最多留 50 行，读一遍只有几 KB，不会成为新的慢点。
/// </summary>
public static class RecentPlans
{
	/// <summary>界面首屏显示多少个。</summary>
	public const int MaxShown = 20;
	/// <summary>文件里最多留多少个（多了截掉最旧/最少用的）。</summary>
	private const int MaxStored = 50;
	public const string FileName = "最近方案.txt";

	private static readonly object Gate = new object();

	public static string FilePath(string root)
	{
		if (string.IsNullOrEmpty(root)) return FileName;
		return Path.Combine(root, FileName);
	}

	/// <summary>记一次打开（次数 +1、时间刷新），同一个方案只留一行。</summary>
	public static void Touch(string root, string planPath)
	{
		if (string.IsNullOrEmpty(root) || string.IsNullOrEmpty(planPath)) return;
		try
		{
			string rel = ToStored(root, planPath);
			if (rel.Length == 0) return;
			lock (Gate)
			{
				List<RecentPlan> all = Read(root);
				RecentPlan found = null;
				for (int i = 0; i < all.Count; i++)
				{
					if (string.Equals(ToStored(root, all[i].Path), rel, StringComparison.OrdinalIgnoreCase))
					{
						found = all[i];
						all.RemoveAt(i);
						break;
					}
				}
				if (found == null) found = new RecentPlan { Path = planPath, Count = 0 };
				found.Path = planPath;
				found.Name = Path.GetFileNameWithoutExtension(planPath);
				found.Count = found.Count + 1;
				found.Last = DateTime.Now;
				all.Insert(0, found);
				if (all.Count > MaxStored) all.RemoveRange(MaxStored, all.Count - MaxStored);
				Write(root, all);
			}
		}
		catch
		{
			// 记录失败不影响打开方案
		}
	}

	/// <summary>读最近/常用方案（已按「次数多、最近打开」排好；不存在的文件自动跳过）。</summary>
	public static List<RecentPlan> Load(string root, int max = MaxShown)
	{
		List<RecentPlan> list = new List<RecentPlan>();
		if (string.IsNullOrEmpty(root)) return list;
		try
		{
			List<RecentPlan> all = Read(root);
			all.Sort(delegate (RecentPlan a, RecentPlan b)
			{
				int c = b.Count.CompareTo(a.Count);
				if (c != 0) return c;
				return b.Last.CompareTo(a.Last);
			});
			int n = max > 0 ? max : MaxShown;
			for (int i = 0; i < all.Count && list.Count < n; i++)
			{
				string p = all[i].Path;
				try
				{
					if (string.IsNullOrEmpty(p) || !File.Exists(p)) continue;
				}
				catch
				{
					continue;
				}
				all[i].Name = Path.GetFileNameWithoutExtension(p);
				list.Add(all[i]);
			}
		}
		catch
		{
		}
		return list;
	}

	private static string ToStored(string root, string path)
	{
		if (string.IsNullOrEmpty(path)) return "";
		try
		{
			string full = Path.GetFullPath(path);
			string r = Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
			string sep = Path.DirectorySeparatorChar.ToString();
			if (string.Equals(full.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar), r, StringComparison.OrdinalIgnoreCase))
				return "";
			if (full.StartsWith(r + sep, StringComparison.OrdinalIgnoreCase))
				return full.Substring(r.Length + 1).Replace('\\', '/');
			return full;   // XY 之外：原样存绝对路径
		}
		catch
		{
			return path;
		}
	}

	private static string ToFull(string root, string stored)
	{
		if (string.IsNullOrEmpty(stored)) return "";
		try
		{
			if (Path.IsPathRooted(stored)) return stored;
			string rel = stored.Replace('/', Path.DirectorySeparatorChar);
			return Path.GetFullPath(Path.Combine(root, rel));
		}
		catch
		{
			return stored;
		}
	}

	private static List<RecentPlan> Read(string root)
	{
		List<RecentPlan> list = new List<RecentPlan>();
		string file = FilePath(root);
		try
		{
			if (!File.Exists(file)) return list;
			foreach (string raw in File.ReadAllLines(file, Encoding.UTF8))
			{
				string line = (raw ?? "").TrimEnd();
				if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal)) continue;
				string[] parts = line.Split('\t');
				if (parts.Length < 2) continue;
				int count = 0;
				DateTime last = DateTime.MinValue;
				string stored;
				if (parts.Length >= 3)
				{
					int.TryParse(parts[0].Trim(), out count);
					DateTime.TryParse(parts[1].Trim(), out last);
					stored = parts[2].Trim();
				}
				else
				{
					// 兼容只有「路径」或「时间 TAB 路径」的老格式
					DateTime.TryParse(parts[0].Trim(), out last);
					stored = parts[parts.Length - 1].Trim();
				}
				string full = ToFull(root, stored);
				if (full.Length == 0) continue;
				list.Add(new RecentPlan
				{
					Path = full,
					Name = Path.GetFileNameWithoutExtension(full),
					Count = Math.Max(0, count),
					Last = last
				});
			}
		}
		catch
		{
		}
		return list;
	}

	private static void Write(string root, List<RecentPlan> list)
	{
		string file = FilePath(root);
		string dir = Path.GetDirectoryName(file);
		if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("# 数据大师 最近方案（次数 TAB 时间 TAB 相对XY的路径）");
		for (int i = 0; i < list.Count; i++)
		{
			RecentPlan r = list[i];
			sb.Append(Math.Max(0, r.Count)).Append('\t')
				.Append(r.Last.ToString("yyyy-MM-dd HH:mm:ss")).Append('\t')
				.Append(ToStored(root, r.Path)).AppendLine();
		}
		string tmp = file + ".tmp";
		File.WriteAllText(tmp, sb.ToString(), new UTF8Encoding(false));
		File.Move(tmp, file, true);
	}
}
