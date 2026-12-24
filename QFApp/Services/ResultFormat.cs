using System;
using System.Collections.Generic;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 结果文本排版：把 〖N次〗 统计行理顺，避免在 〖0 次〗 中间断行、长号码串挤成一坨。
/// </summary>
public static class ResultFormat
{
	/// <summary>整理结果文本（幂等，可以重复调用）。</summary>
	public static string Tidy(string text)
	{
		if (string.IsNullOrEmpty(text)) return text;
		// 不插 U+2060（word joiner）：之前为了不让 iOS 在 〖 和 0 之间换行加过，
		// 但用户复制/比对时会出现看不见的字符（〖⁠0⁠次〗），这里彻底去掉，保持 〖0次〗 原文。
		// 只有特码才加五角星：平码的 ☆ 去掉
		text = text.Replace("☆", "");

		StringBuilder sb = new StringBuilder(text.Length + 64);
		foreach (string raw in text.Replace("\r\n", "\n").Split('\n'))
		{
			string line = raw.TrimEnd();
			if (line.Length <= 46 || line.IndexOf("次〗", StringComparison.Ordinal) < 0)
			{
				sb.Append(line).Append('\n');
				continue;
			}

			// 找到统计前缀（〖…次〗: / 〖…次〗[百分比]:），后面是一串逗号分隔的值
			int colon = line.IndexOf(':', line.IndexOf("次〗", StringComparison.Ordinal));
			if (colon < 0)
			{
				sb.Append(line).Append('\n');
				continue;
			}
			string head = line.Substring(0, colon + 1);
			string rest = line.Substring(colon + 1).Trim();
			string tail = "";
			int paren = rest.LastIndexOf('(');
			if (paren > 0 && rest.EndsWith(")", StringComparison.Ordinal))
			{
				tail = rest.Substring(paren);
				rest = rest.Substring(0, paren).Trim().TrimEnd(',');
			}
			string[] vals = rest.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
			// 同一「次」的数尽量放在同一行（不硬换行），间距留出来即可
			sb.Append(head).Append(' ');
			sb.Append(string.Join(", ", vals));
			if (tail.Length > 0) sb.Append("  ").Append(tail);
			sb.Append('\n');
		}
		return sb.ToString().TrimEnd('\n');
	}
}
