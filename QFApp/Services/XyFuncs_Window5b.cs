using System;
using System.Collections.Generic;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 窗口5 的两个文本类功能（原版 HandleFangangTiaojianIn5 的 case 2 / case 3）：
///   文本结果综合  MakeXy5DataZonghe      28718 —— 把「〖N次〗/【N次】/[N次]:…」各行按取值累加后综合输出
///   文本结果提取  MakeXy5TextResultTiqu  41315 —— 按组数提取累计最高的若干取值
///
/// 原版这两支都要走 CStdioFile 读临时文件，本版直接吃「综合输入框」里的文本。
/// </summary>
internal static class W5Text
{
	/// <summary>
	/// 解析一行「〖12次〗:鼠,牛,虎,(3码)」→ 次数 + 取值名。
	/// 窗口3/4/6/7 的输出统一是 〖N次〗，窗口5 老格式是 【N次】，外部文本还可能是 [N次]：
	/// 三种括号都认（不用区分全角半角），并去掉 ★/☆ 标记和「,(N码)」尾巴。
	/// </summary>
	private static bool ParseLine(string line, out int count, out List<string> names)
	{
		count = 0;
		names = new List<string>();
		string s = (line ?? "").Trim();
		if (s.Length == 0) return false;

		// 左括号：〖（自家） / 【（老格式） / [（外部文本）
		int a = -1;
		for (int i = 0; i < s.Length; i++)
		{
			char ch = s[i];
			if (ch == '〖' || ch == '【' || ch == '[') { a = i; break; }
		}
		if (a < 0) return false;
		int b = s.IndexOf('次', a + 1);
		if (b < 0) return false;
		if (!int.TryParse(s.Substring(a + 1, b - a - 1).Trim(), out count)) return false;

		// 「次」后：右括号（〗】]）→ 窗口4 的「[6.67%]」→ 冒号
		int p = b + 1;
		while (p < s.Length && (s[p] == '〗' || s[p] == '】' || s[p] == ']')) p++;
		while (p < s.Length && (s[p] == '[' || s[p] == '（'))
		{
			int close = s.IndexOfAny(new[] { ']', '）' }, p + 1);
			if (close < 0) return false;
			p = close + 1;
		}
		int colon = -1;
		for (int i = p; i < s.Length; i++)
		{
			if (s[i] == ':' || s[i] == '：') { colon = i; break; }
			if (s[i] == ',' || s[i] == '，') break;   // 先碰到逗号就不是统计行
		}
		if (colon < 0) return false;

		string rest = s.Substring(colon + 1);
		// 去掉「(3码)」/「（3码）」这类尾巴（行尾半角/全角逗号由 Split 吃掉）
		int paren = rest.IndexOf('(');
		int paren2 = rest.IndexOf('（');
		if (paren < 0 || (paren2 >= 0 && paren2 < paren)) paren = paren2;
		if (paren >= 0) rest = rest.Substring(0, paren);

		foreach (string raw in rest.Split(new[] { ',', '，', '、', ';', '；', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
		{
			string n = raw.Trim().Trim('★', '☆').Trim();
			if (n.Length > 0) names.Add(n);
		}
		return names.Count > 0;
	}

	private static Dictionary<string, long> Accumulate(string text, out int lines, out int used)
	{
		Dictionary<string, long> total = new Dictionary<string, long>();
		lines = 0; used = 0;
		foreach (string raw in (text ?? "").Replace("\r", "").Split('\n'))
		{
			lines++;
			int c;
			List<string> names;
			if (!ParseLine(raw, out c, out names)) continue;
			used++;
			foreach (string n in names)
			{
				long cur;
				total.TryGetValue(n, out cur);
				total[n] = cur + c;
			}
		}
		return total;
	}

	/// <summary>文本结果综合：按取值累加次数，从高到低输出。</summary>
	public static string Zonghe(XyFuncContext ctx)
	{
		int lines, used;
		Dictionary<string, long> total = Accumulate(ctx == null ? "" : ctx.Input, out lines, out used);
		if (total.Count == 0)
		{
			return XyFuncStatus.Fail("文本结果综合：输入框里没有「〖N次〗/【N次】/[N次]:…」这样的行。\n"
				 + "把窗口3/4/6/7 的结果整段粘到综合输入框再点执行。");
		}

		List<KeyValuePair<string, long>> list = new List<KeyValuePair<string, long>>(total);
		list.Sort(delegate (KeyValuePair<string, long> x, KeyValuePair<string, long> y)
		{
			int c = y.Value.CompareTo(x.Value);
			return c != 0 ? c : string.CompareOrdinal(x.Key, y.Key);
		});

		StringBuilder sb = new StringBuilder();
		sb.Append("文本结果综合：读取 ").Append(lines).Append(" 行，有效 ").Append(used)
		  .Append(" 行，合并 ").Append(list.Count).Append(" 个取值\r\n\r\n");
		foreach (KeyValuePair<string, long> kv in list)
		{
			sb.Append('【').Append(kv.Value).Append("次】:").Append(kv.Key).Append("\r\n");
		}
		return sb.ToString();
	}

	/// <summary>文本结果提取：按「需要组数」(ParamA) 取累计最高的前 N 个取值。</summary>
	public static string Tiqu(XyFuncContext ctx)
	{
		int lines, used;
		Dictionary<string, long> total = Accumulate(ctx == null ? "" : ctx.Input, out lines, out used);
		if (total.Count == 0)
		{
			return XyFuncStatus.Fail("文本结果提取：输入框里没有可提取的「〖N次〗/【N次】/[N次]:…」行。");
		}

		int groups = ctx != null && ctx.ParamA > 0 ? ctx.ParamA : 10;
		List<KeyValuePair<string, long>> list = new List<KeyValuePair<string, long>>(total);
		list.Sort(delegate (KeyValuePair<string, long> x, KeyValuePair<string, long> y)
		{
			int c = y.Value.CompareTo(x.Value);
			return c != 0 ? c : string.CompareOrdinal(x.Key, y.Key);
		});

		StringBuilder sb = new StringBuilder();
		sb.Append("文本结果提取：读取 ").Append(lines).Append(" 行，有效 ").Append(used)
		  .Append(" 行，按累计取前 ").Append(groups).Append(" 组\r\n\r\n");
		int n = 0;
		foreach (KeyValuePair<string, long> kv in list)
		{
			if (n >= groups) break;
			sb.Append('【').Append(kv.Value).Append("次】:").Append(kv.Key).Append("\r\n");
			n++;
		}
		return sb.ToString();
	}
}

internal sealed class XyFuncW5Zonghe : IXyFunc
{
	public string Name { get { return "文本结果综合"; } }
	public string Run(XyFuncContext ctx) { return W5Text.Zonghe(ctx); }
}

internal sealed class XyFuncW5Tiqu : IXyFunc
{
	public string Name { get { return "文本结果提取"; } }
	public string Run(XyFuncContext ctx) { return W5Text.Tiqu(ctx); }
}