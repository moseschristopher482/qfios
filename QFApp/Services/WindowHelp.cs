using System;
using System.Collections.Generic;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// APK 自带帮助（assets/help/window1.txt … window9.txt）—— 官方原文，按窗口归属给「功能注解」用。
///
/// 文件已原样拷进 Resources\Raw\qf\help\windowN.txt：
///   iOS ：MauiAsset，运行路径 qf/help/windowN.txt；
///   电脑版 XBXY：Content 拷到 exe 旁 Raw\qf\help\windowN.txt，同一个相对路径。
/// 读法与 属性.json/参数.json 一致（XyAttrData.ReadPackageFile）。
///
/// Clean() 只做「手机可读」的清洗，不改内容：
///   · 去 BOM、CRLF/CR → LF、制表符 → 空格、去掉其它控制字符、NBSP → 空格；
///   · 行首尾空白裁掉、连续空行折成一个、去掉标题后面的空行；
///   · Markdown 轻量化：# 标题 → 纯标题行，## 小节 → 【小节】，- 列表 → ·，去掉 ** 和 ` 符号。
/// </summary>
public static class WindowHelp
{
	/// <summary>窗口号范围（1..9，对应 window1..window9.txt）。</summary>
	public const int MinWindow = 1;
	public const int MaxWindow = 9;

	private static readonly object Gate = new object();
	private static readonly Dictionary<int, string> Cache = new Dictionary<int, string>();

	/// <summary>包内相对路径，例 "qf/help/window1.txt"。</summary>
	public static string AssetName(int windowNo)
	{
		return "qf/help/window" + windowNo + ".txt";
	}

	/// <summary>读某个窗口的官方帮助（已清洗）；没有就返回空串。</summary>
	public static string Of(int windowNo)
	{
		if (windowNo < MinWindow || windowNo > MaxWindow) return "";
		lock (Gate)
		{
			string hit;
			if (Cache.TryGetValue(windowNo, out hit)) return hit;
			string raw = null;
			try
			{
				raw = XyAttrData.ReadPackageFile(AssetName(windowNo));
			}
			catch (Exception)
			{
				raw = null;
			}
			string text = Clean(raw);
			Cache[windowNo] = text;
			return text;
		}
	}

	/// <summary>原始文本（未清洗），调试/自检用。</summary>
	public static string Raw(int windowNo)
	{
		if (windowNo < MinWindow || windowNo > MaxWindow) return "";
		try
		{
			return XyAttrData.ReadPackageFile(AssetName(windowNo)) ?? "";
		}
		catch (Exception)
		{
			return "";
		}
	}

	/// <summary>「窗口N」。</summary>
	public static string WindowName(int windowNo)
	{
		return "窗口" + windowNo;
	}

	/// <summary>行数（折叠判断用）。</summary>
	public static int LineCount(string text)
	{
		if (string.IsNullOrEmpty(text)) return 0;
		return text.Split('\n').Length;
	}

	/// <summary>取前 n 行（「默认 3 行」预览/自检用）。</summary>
	public static string Head(string text, int n)
	{
		if (string.IsNullOrEmpty(text) || n <= 0) return "";
		string[] lines = text.Split('\n');
		if (lines.Length <= n) return text;
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < n; i++)
		{
			if (i > 0) sb.Append('\n');
			sb.Append(lines[i]);
		}
		return sb.ToString();
	}

	/// <summary>清洗成手机可读文本（换行/制表符/Markdown 符号）。</summary>
	public static string Clean(string raw)
	{
		if (string.IsNullOrEmpty(raw)) return "";
		// ① 编码残留：BOM、NBSP、换行风格、制表符、其它控制字符
		string s = raw.Replace("\uFEFF", "").Replace('\u00A0', ' ');
		s = s.Replace("\r\n", "\n").Replace('\r', '\n').Replace('\t', ' ');
		StringBuilder keep = new StringBuilder(s.Length);
		for (int i = 0; i < s.Length; i++)
		{
			char ch = s[i];
			if (ch == '\n' || ch >= ' ') keep.Append(ch);
		}
		s = keep.ToString();

		// ② 逐行轻量化
		List<string> lines = new List<string>();
		List<bool> heading = new List<bool>();
		foreach (string rawLine in s.Split('\n'))
		{
			string line = rawLine.Trim();
			bool isHeading = false;
			if (line.StartsWith("```", StringComparison.Ordinal))
			{
				line = "";                                  // 代码围栏行直接当空行
			}
			else if (line.StartsWith("### ", StringComparison.Ordinal))
			{
				line = line.Substring(4).Trim();
				isHeading = true;
			}
			else if (line.StartsWith("## ", StringComparison.Ordinal))
			{
				line = "【" + line.Substring(3).Trim() + "】";
				isHeading = true;
			}
			else if (line.StartsWith("# ", StringComparison.Ordinal))
			{
				line = line.Substring(2).Trim();
				isHeading = true;
			}
			else if (line.StartsWith("- ", StringComparison.Ordinal))
			{
				line = "· " + line.Substring(2).Trim();
			}
			line = line.Replace("**", "").Replace("`", "").TrimEnd();
			lines.Add(line);
			heading.Add(isHeading);
		}

		// ③ 空行折叠：连续空行只留一个；标题行前后空行去掉（【】已经起分隔作用）；去掉首尾空行
		StringBuilder sb = new StringBuilder();
		bool prevBlank = false;
		bool prevHeading = false;
		for (int i = 0; i < lines.Count; i++)
		{
			string line = lines[i];
			bool blank = line.Length == 0;
			if (blank)
			{
				if (prevBlank || prevHeading) continue;
				if (i + 1 < lines.Count && heading[i + 1]) continue;
				prevBlank = true;
			}
			else
			{
				prevBlank = false;
			}
			if (sb.Length > 0) sb.Append('\n');
			sb.Append(line);
			prevHeading = heading[i];
		}
		return sb.ToString().Trim();
	}
}
