using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace QFApp.Services;

/// <summary>
/// 窗口4 号码统计里的「文本/属性转换」类功能 —— 照原版 MakeXy4* 系列移植。
///
/// 这些函数输入输出都是结果文本，不碰文件，先落地这一批：
///   删除括号          MakeXy4DeleteKuohao      26754
///   过滤号码          MakeXy4Guolu             26813
///   过滤属性          MakeXy4GuoluShuxing      26912
///   号码换属性        MakeXy4HaomaToShuxing    27456
///   属性换号码        MakeXy4ShuxingToHaoma    34456
///   生肖换肖位        MakeXy4ShengxiaoToXiaowei 34360
///   属性表            MakeXy4Shuxinglist       34674
/// </summary>
public static class XyTextFuncs
{
	/// <summary>删除括号：去掉 (...) 与 （...） 的内容。</summary>
	public static string DeleteBrackets(string text)
	{
		if (string.IsNullOrEmpty(text)) return "";
		string s = Regex.Replace(text, @"\([^)]*\)", "");
		s = Regex.Replace(s, @"（[^）]*）", "");
		return s;
	}

	/// <summary>过滤号码：只保留 keep 里的号码所在的「〖N次〗」行内容。</summary>
	public static string FilterNumbers(string text, string keep)
	{
		HashSet<int> want = ParseNumbers(keep);
		if (want.Count == 0) return text;
		return FilterTokens(text, delegate (string tok)
		{
			int n;
			return int.TryParse(tok, out n) && want.Contains(n);
		});
	}

	/// <summary>过滤属性：只保留 keep 里列出的属性值所在行。</summary>
	public static string FilterAttrs(string text, string keep)
	{
		List<string> keys = new List<string>();
		foreach (string k in keep.Split(new[] { ',', '，', ' ', '、' }, StringSplitOptions.RemoveEmptyEntries))
		{
			keys.Add(k.Trim());
		}
		if (keys.Count == 0) return text;
		StringBuilder sb = new StringBuilder();
		foreach (string line in text.Replace("\r", "").Split('\n'))
		{
			foreach (string k in keys)
			{
				if (line.IndexOf(k, StringComparison.Ordinal) >= 0)
				{
					sb.AppendLine(line);
					break;
				}
			}
		}
		return sb.ToString();
	}

	/// <summary>
	/// 号码换属性：把文本里的号码（01..49）换成它在指定公式类下的属性值。
	/// 原版用当前期 + 公式类查 m_ListShuxingDA1Xy600。
	/// </summary>
	public static string HaomaToShuxing(string text, int classIdx, int year)
	{
		return ReplaceNumbers(text, delegate (int n)
		{
			if (n < 1 || n > 49) return null;
			int v = XyClassValue.Of(classIdx, n, year);
			return v <= 0 ? null : XyClassValue.Describe(classIdx, n, year);
		});
	}

	/// <summary>
	/// 属性换号码：把属性值（如 生肖/肖位 的 1..12）换回该类的号码集合。
	/// </summary>
	public static string ShuxingToHaoma(string text, int classIdx, int year)
	{
		return ReplaceNumbers(text, delegate (int v)
		{
			if (v < 1) return null;
			List<int> nums = new List<int>();
			for (int n = 1; n <= 49; n++)
			{
				if (XyClassValue.Of(classIdx, n, year) == v) nums.Add(n);
			}
			if (nums.Count == 0) return null;
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < nums.Count; i++)
			{
				if (i > 0) sb.Append(',');
				sb.Append(nums[i].ToString("00"));
			}
			return sb.ToString();
		});
	}

	/// <summary>生肖换肖位：把「生肖序号」按当年换算成「实际生肖排名」。</summary>
	public static string ShengxiaoToXiaowei(string text, int year)
	{
		return ReplaceNumbers(text, delegate (int s)
		{
			if (s < 1 || s > 12) return null;
			int v = ((XyClassValue.YearBucket(year) + 1 - s) % 12 + 12) % 12 + 1;
			return XyClassValue.AnimalName(v);
		});
	}

	/// <summary>属性表：列出某一期 01..49 每个号码在该公式类下的取值。</summary>
	public static string AttrTable(int classIdx, int year)
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine(XyClassValue.NameOf(classIdx) + " · 模 " + XyClassValue.ModOf(classIdx));
		for (int n = 1; n <= 49; n++)
		{
			sb.Append(n.ToString("00")).Append(':').Append(XyClassValue.Describe(classIdx, n, year));
			sb.Append(n % 7 == 0 ? "\n" : "  ");
		}
		return sb.ToString();
	}

	// ---------- 工具 ----------

	private static HashSet<int> ParseNumbers(string s)
	{
		HashSet<int> set = new HashSet<int>();
		foreach (Match m in Regex.Matches(s ?? "", @"\d{1,2}"))
		{
			int n;
			if (int.TryParse(m.Value, out n) && n >= 1 && n <= 49) set.Add(n);
		}
		return set;
	}

	/// <summary>按 01..49 的两位数字串逐个替换；replace 返回 null 表示保持原样。</summary>
	private static string ReplaceNumbers(string text, Func<int, string> replace)
	{
		if (string.IsNullOrEmpty(text)) return "";
		return Regex.Replace(text, @"(?<!\d)(\d{2})(?!\d)", delegate (Match m)
		{
			int n;
			if (!int.TryParse(m.Groups[1].Value, out n)) return m.Value;
			string r = replace(n);
			return r ?? m.Value;
		});
	}

	/// <summary>按「〖N次〗:02,03,05」这种行做过滤。</summary>
	private static string FilterTokens(string text, Func<string, bool> keep)
	{
		StringBuilder sb = new StringBuilder();
		foreach (string line in text.Replace("\r", "").Split('\n'))
		{
			if (line.IndexOf("〖", StringComparison.Ordinal) < 0)
			{
				sb.AppendLine(line);
				continue;
			}
			StringBuilder outLine = new StringBuilder();
			bool first = true;
			foreach (string tok in Regex.Split(line, @"(?<=,)"))
			{
				string t = tok.Trim();
				string core = t.TrimEnd(',');
				if (core.Length == 0) continue;
				if (keep(core))
				{
					if (!first) outLine.Append(',');
					outLine.Append(core);
					first = false;
				}
			}
			if (!first) sb.AppendLine(outLine.ToString());
		}
		return sb.ToString();
	}
}
