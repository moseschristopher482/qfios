using System;
using System.Collections.Generic;

namespace QFApp.Services;

/// <summary>
/// 跨窗口公式传递（窗口1「公式显示和保存」的后三项用）：
///   公式添入分组窗口 → 窗口6   公式添入批量窗口 → 窗口3   公式添入验证窗口 → 窗口2
/// 窗口1 查到公式后把公式行 put 进来，目标窗口 OnAppearing 时取走并追加到自己的公式输入框，
/// 于是用户切过去能看到行数/条数变化。用锁保护：查询在后台线程跑。
/// 源码依据：窗口1 IDD_XY_DIALOG1 COMBO5（rc 253）的「公式添入…窗口」分支。
/// </summary>
public static class FormulaInbox
{
	private static readonly object Gate = new object();
	private static readonly Dictionary<int, List<string>> Pending = new Dictionary<int, List<string>>();

	/// <summary>窗口号用 WindowNav 的下标：1=窗口1，2=窗口2，3=窗口3，6=窗口6。</summary>
	public static void Add(int win, IEnumerable<string> lines)
	{
		if (lines == null) return;
		lock (Gate)
		{
			List<string> list;
			if (!Pending.TryGetValue(win, out list))
			{
				list = new List<string>();
				Pending[win] = list;
			}
			foreach (string s in lines)
			{
				if (string.IsNullOrEmpty(s)) continue;
				if (!list.Contains(s)) list.Add(s);
			}
		}
	}

	public static int Count(int win)
	{
		lock (Gate)
		{
			List<string> list;
			return Pending.TryGetValue(win, out list) ? list.Count : 0;
		}
	}

	/// <summary>取走并清空（目标窗口 OnAppearing 调用）。</summary>
	public static List<string> Consume(int win)
	{
		lock (Gate)
		{
			List<string> list;
			if (!Pending.TryGetValue(win, out list) || list.Count == 0) return new List<string>();
			List<string> copy = new List<string>(list);
			list.Clear();
			return copy;
		}
	}

	/// <summary>
	/// 把一批公式追加到窗口自己的「公式输入框」文本后面（窗口2/3/6 共用同一段口径）：
	///   · 已有行原样保留，新公式逐行接在后面（\r\n 分隔）；
	///   · 已经存在的同一条公式不再重复追加，跳过数记在 skipped；
	///   · added = 实际追加条数，页面用它显示「输入框 N 行 → M 行」，条数变化看得见。
	/// 源码依据：窗口1 IDD_XY_DIALOG1 COMBO11 的后三项「公式添入分组/批量/验证窗口」，
	/// 原版是把公式池直接塞给目标窗口的输入框（Dth742.rc 253 的 3/4/5 分支）。
	/// </summary>
	public static string Append(string current, IList<string> lines, out int added, out int skipped)
	{
		added = 0;
		skipped = 0;
		string cur = (current ?? "").TrimEnd();
		if (lines == null || lines.Count == 0) return cur;
		HashSet<string> have = new HashSet<string>(StringComparer.Ordinal);
		foreach (string raw in cur.Replace("\r", "").Split('\n'))
		{
			string s = raw.Trim();
			if (s.Length > 0) have.Add(s);
		}
		System.Text.StringBuilder sb = new System.Text.StringBuilder(cur);
		foreach (string raw in lines)
		{
			string s = (raw ?? "").Trim();
			if (s.Length == 0) continue;
			if (!have.Add(s)) { skipped++; continue; }
			if (sb.Length > 0) sb.Append("\r\n");
			sb.Append(s);
			added++;
		}
		return sb.ToString();
	}

	/// <summary>输入框行数（空串算 0 行），用于显示「N 行 → M 行」。</summary>
	public static int LineCount(string text)
	{
		if (string.IsNullOrEmpty(text)) return 0;
		int n = 0;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			if (raw.Trim().Length > 0) n++;
		}
		return n;
	}

	public static void Clear(int win)
	{
		lock (Gate)
		{
			List<string> list;
			if (Pending.TryGetValue(win, out list)) list.Clear();
		}
	}
}
