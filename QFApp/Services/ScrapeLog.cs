using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 抓取日志：<c>XY\抓取日志.txt</c>，一行一次抓取结果，滚动只保留最近 500 行。
///
/// 每行固定六段（空格分隔，源名/备注里的空白会压成一个空格）：
///   <c>时间 期号 源 结果(成功/失败/冲突) 耗时ms 备注</c>
/// 例：<c>2026-12-11 21:40:05 344 主 成功 812 已入库（3 源一致）</c>
///
/// 手机端「开奖数据」页的「📄 日志」、桌面端启动日志都读这里。
/// </summary>
public static class ScrapeLog
{
	/// <summary>滚动保留的行数。</summary>
	public const int KeepLines = 500;

	private static readonly object Gate = new object();

	/// <summary>XY 根目录（拿不到就退到临时目录，日志本身不能反过来把流程搞崩）。</summary>
	public static string RootDir
	{
		get
		{
			try
			{
				string r = XyDirs.Root;
				if (!string.IsNullOrEmpty(r))
				{
					if (!Directory.Exists(r)) Directory.CreateDirectory(r);
					return r;
				}
			}
			catch
			{
			}
			return Path.GetTempPath();
		}
	}

	public static string FilePath
	{
		get { return XyDirs.Cfg("抓取日志.txt"); }
	}

	/// <summary>记一行。result 建议用「成功 / 失败 / 冲突」三选一。</summary>
	public static void Write(int period, string source, string result, long ms, string note)
	{
		try
		{
			string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
				+ " " + (period > 0 ? period.ToString() : "-")
				+ " " + Squash(source)
				+ " " + Squash(result)
				+ " " + (ms >= 0 ? ms : 0).ToString()
				+ " " + Squash(note);
			AppendLine(line);
		}
		catch
		{
		}
	}

	private static void AppendLine(string line)
	{
		lock (Gate)
		{
			string path = FilePath;
			string dir = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

			File.AppendAllText(path, line + "\r\n", new UTF8Encoding(false));

			// 超过 500 行就从头部砍掉，只留最近 500 行（文件最多几十 KB，每次读一遍不心疼）
			string[] all;
			try { all = File.ReadAllLines(path, Encoding.UTF8); }
			catch { return; }
			if (all.Length <= KeepLines) return;
			string[] tail = new string[KeepLines];
			Array.Copy(all, all.Length - KeepLines, tail, 0, KeepLines);
			File.WriteAllLines(path, tail, new UTF8Encoding(false));
		}
	}

	/// <summary>最近 n 行（n &lt;= 0 取全部）。文件不存在返回空表。</summary>
	public static List<string> Tail(int n)
	{
		List<string> list = new List<string>();
		try
		{
			string path = FilePath;
			if (!File.Exists(path)) return list;
			string[] all = File.ReadAllLines(path, Encoding.UTF8);
			int from = (n > 0 && all.Length > n) ? all.Length - n : 0;
			for (int i = from; i < all.Length; i++) list.Add(all[i]);
		}
		catch
		{
		}
		return list;
	}

	/// <summary>给界面用的一段文字（最近 n 行；没有就给一句说明）。</summary>
	public static string TailText(int n)
	{
		List<string> lines = Tail(n);
		if (lines.Count == 0) return "还没有抓取日志（" + FilePath + "）";
		StringBuilder sb = new StringBuilder();
		sb.Append("最近 ").Append(lines.Count).Append(" 行（").Append(FilePath).Append("）：");
		foreach (string s in lines)
		{
			sb.Append("\n").Append(s);
		}
		return sb.ToString();
	}

	public static void Clear()
	{
		try
		{
			lock (Gate)
			{
				if (File.Exists(FilePath)) File.Delete(FilePath);
			}
		}
		catch
		{
		}
	}

	private static string Squash(string s)
	{
		if (string.IsNullOrEmpty(s)) return "-";
		string t = s.Replace("\r", " ").Replace("\n", " ").Replace("\t", " ").Trim();
		while (t.IndexOf("  ", StringComparison.Ordinal) >= 0) t = t.Replace("  ", " ");
		if (t.Length > 160) t = t.Substring(0, 160) + "…";
		return t.Length == 0 ? "-" : t;
	}
}
