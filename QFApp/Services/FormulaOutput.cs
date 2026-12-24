using System;
using System.Collections.Generic;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 窗口1「公式输出方式」下拉的 6 个分支 —— 文案照源码 Dth742.rc 252-256 的
/// IDD_XY_DIALOG1 COMBO11（DLGINIT 第 5 项是「公式添入批里窗口」），顺序和 SetCurSel 的 0..5 一致：
///   0 公式在结果框显示      结果区就是原版「结果框」，原样输出（现状）
///   1 公式强制文本输出      不走结果清单，把公式强制转成纯文本输出到结果区
///   2 公式直接文本输出      直接输出公式文本（不加任何说明/统计）
///   3 公式添入分组窗口      追加到窗口6 的公式列表（FormulaInbox → GroupPage）
///   4 公式添入批里窗口      追加到窗口3 的公式列表（FormulaInbox → BatchPage）
///   5 公式添入验证窗口      追加到窗口2 的公式列表（FormulaInbox → VerifyPage）
/// 第 4 项界面文案以实拍逍遥为准：`公式添入批里窗口`（DLGINIT 里 GBK 字形易误读为「批量」，用户确认是「批里」）
/// 追加目标仍是窗口3（批量计算页），只改文案。
/// 未实现的编号一定提示「该输出方式暂未实现」，不静默按第 0 项处理。
/// 单独拆成服务是为了能脱离 MAUI 直接跑（见自检/控制台实测），页面只负责把结果写回结果区。
/// </summary>
public static class FormulaOutput
{
	/// <summary>下拉项文案（照源码 DLGINIT，一个字都不许改）。</summary>
	public static readonly string[] Names =
	{
		"公式在结果框显示",
		"公式强制文本输出",
		"公式直接文本输出",
		"公式添入分组窗口",
		"公式添入批里窗口",
		"公式添入验证窗口"
	};

	/// <summary>该项要「添入」的目标窗口号（0 = 不添入，留在本窗口结果区）。</summary>
	public static int TargetWindow(int mode)
	{
		if (mode == 3) return 6;   // 分组窗口
		if (mode == 4) return 3;   // 批里窗口
		if (mode == 5) return 2;   // 验证窗口
		return 0;
	}

	/// <summary>目标窗口名（提示文案用）。</summary>
	public static string TargetName(int mode)
	{
		if (mode == 3) return "分组窗口";
		if (mode == 4) return "批里窗口";
		if (mode == 5) return "验证窗口";
		return "";
	}

	/// <summary>下拉下面那行「去向」提示（界面上要一眼看出这一项写到哪儿）。</summary>
	public static string Describe(int mode)
	{
		switch (mode)
		{
			case 0: return "去向：本窗口结果区（公式清单原样显示）";
			case 1: return "去向：本窗口结果区，只输出公式文本，不走结果清单";
			case 2: return "去向：本窗口结果区，直接输出公式文本";
			case 3: return "去向：窗口6「分组功能」的公式输入框（追加到公式列表）";
			case 4: return "去向：窗口3「批里(批量计算)」的公式输入框（追加到公式列表）";
			case 5: return "去向：窗口2「公式验证」的公式输入框（追加到公式列表）";
			default: return "该输出方式暂未实现";
		}
	}

	/// <summary>
	/// 按「公式显示和保存」处理查询内核的输出，返回要写进结果区的文本。
	/// mode 超出 0..5 时返回「该输出方式暂未实现」，绝不悄悄按第 0 项处理。
	/// </summary>
	public static string Apply(int mode, string outp)
	{
		if (mode == 0) return outp;                        // 0：结果框直接显示
		if (mode < 0 || mode >= Names.Length)
			return "该输出方式暂未实现。\r\n\r\n" + (outp ?? "");
		if (string.IsNullOrEmpty(outp)) return outp;       // 没有结果就没有公式可转
		List<string> formulas = ExtractFormulaLines(outp);
		if (formulas.Count == 0)
			return "该输出方式需要公式清单，但本次结果里没有可提取的公式（可能一条都没查到）。\r\n\r\n" + outp;
		switch (mode)
		{
			case 1:
				return TextOut("强制文本输出", formulas, true);
			case 2:
				return TextOut("直接文本输出", formulas, false);
			case 3:
			case 4:
			case 5:
			{
				int win = TargetWindow(mode);
				string name = TargetName(mode);
				FormulaInbox.Add(win, formulas);
				return "已把 " + formulas.Count + " 条公式添入" + name + "（当前待接收 " + FormulaInbox.Count(win)
					+ " 条），切到该窗口后会自动追加到公式输入框。\r\n\r\n" + outp;
			}
			default:
				return "该输出方式暂未实现。\r\n\r\n" + outp;
		}
	}

	/// <summary>1 强制文本输出：带一行说明 + 公式文本；2 直接文本输出：只有公式文本。</summary>
	private static string TextOut(string title, List<string> formulas, bool withHeader)
	{
		StringBuilder sb = new StringBuilder();
		if (withHeader)
		{
			sb.Append(title).Append(' ').Append(formulas.Count).Append(" 条公式：\r\n");
		}
		foreach (string f in formulas) sb.Append(f).Append("\r\n");
		return sb.ToString();
	}

	/// <summary>
	/// 从查询结果里取「此次查询到的公式有：」后面那段公式清单。
	/// 公式行固定以 [L类] / [D类] 开头（XyFuncs_Window1.cs 的 W1Kit.FormulaLine），
	/// 用这个特征过滤掉「……共 N 条公式」「（本次没有符合条件的公式）」这类说明行。
	/// 勾了「历史分析」时内核按 旧→新 输出多块（ChaXunMulti），这里取**最后一块有公式的**
	/// —— 那是最新一期的公式池，和原版「添入」的目标一致。
	/// </summary>
	public static List<string> ExtractFormulaLines(string text)
	{
		List<string> result = new List<string>();
		if (string.IsNullOrEmpty(text)) return result;
		List<string> block = null;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string s = raw.Trim();
			if (s.StartsWith("此次查询到的公式有"))
			{
				block = new List<string>();
				continue;
			}
			if (block == null) continue;
			if (s.Length == 0)
			{
				// 一块结束：有公式就记为「最后一块」，然后等下一块
				if (block.Count > 0) result = block;
				block = null;
				continue;
			}
			if (s.StartsWith("……共") || s.StartsWith("（")) continue;
			if (s[0] != '[') continue;                       // 只认公式行
			block.Add(s);
		}
		if (block != null && block.Count > 0) result = block;
		if (result.Count > 0) return result;

		// 兜底：极限 / 级别挑选 这类输出没有「此次查询到的公式有」这一段，
		// 公式行直接跟在「本次…查询条件」后面。公式行的特征很明确：[L类]/[D类] 开头且带 +。
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string s = raw.Trim();
			if (s.Length < 4 || s[0] != '[') continue;
			if (!(s.StartsWith("[L") || s.StartsWith("[D"))) continue;
			if (s.IndexOf('+') < 0) continue;
			result.Add(s);
		}
		return result;
	}
}
