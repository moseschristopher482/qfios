using System;
using System.Collections.Generic;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 早期直接写在界面层、后来被「注册表」机制挡掉的 4 个功能，这里补成标准 IXyFunc：
///   验证 / 球模验证 / 定位验证  —— 窗口2 三种单条验证
///   直接分组统计               —— 窗口5 直接分组统计
///
/// 验证的实现与 XyFuncs_Window2.cs 的批量版共用 XyVerify（原版 GetXyGongshiYangzhengData 26008 /
/// M49 26186 / Daizhuang 25826），只是这里逐条出完整明细。
/// </summary>
internal static class XyLegacyCore
{
	/// <summary>从输入取公式；输入为空就用参数池的三项组合。</summary>
	public static List<FormulaParser.Formula> Formulas(XyFuncContext ctx, out string note)
	{
		List<FormulaParser.Formula> list = new List<FormulaParser.Formula>();
		int bad;
		string text = ctx == null ? "" : (ctx.Input ?? "");
		if (text.Trim().Length > 0)
		{
			list = FormulaParser.Parse(text, out bad);
			note = "导入公式 " + list.Count + " 条" + (bad > 0 ? "（跳过 " + bad + " 行）" : "");
			return list;
		}
		List<int[]> pool = ParamPool.BuildCombos(3);
		foreach (int[] t in pool)
		{
			FormulaParser.Formula f = new FormulaParser.Formula();
			f.Terms = t;
			f.Signs = new int[t.Length];
			for (int i = 0; i < t.Length; i++) f.Signs[i] = 1;
			f.Const = 1;
			f.Mod = ctx != null && ctx.ClassIdx >= 0 && ctx.ClassIdx < MxyEngine.ClassMods.Length
				? MxyEngine.ClassMods[ctx.ClassIdx] : 49;
			f.Tag = ctx != null && ctx.ClassIdx >= 0 && ctx.ClassIdx < MxyEngine.ClassNames.Length
				? MxyEngine.ClassNames[ctx.ClassIdx] : "单特类";
			list.Add(f);
		}
		note = "参数池 3 项组合 " + list.Count + " 条（" + ParamPool.Count + " 个参数）";
		return list;
	}

	/// <summary>三种验证共用的输出。</summary>
	public static string Verify(XyFuncContext ctx, XyVerify.Mode mode)
	{
		if (ctx == null) return XyFuncStatus.Fail("验证：上下文为空。");
		string note;
		List<FormulaParser.Formula> list = Formulas(ctx, out note);
		if (list.Count == 0) return XyFuncStatus.Fail("没有可验证的公式：把公式粘到输入框，或先勾选参数。");

		int terms = ctx.Terms > 0 ? ctx.Terms : 10;
		int end = Math.Max(0, Math.Min(ctx.EndIndex, (ctx.Rows == null ? 0 : ctx.Rows.Count - 1)));
		HashSet<int> dirs = new HashSet<int> { ctx.Dir };

		StringBuilder sb = new StringBuilder();
		sb.Append(note).Append("；最近 ").Append(terms).Append(" 期\n");
		// 期数口径（2026-12-10 统一）：窗2 是回溯窗口，验证区间**一律是已开出期**，
		// 所以这里把 A~B 写出来，并单独标出目标期（= B + 1，要预测的那一期）。
		if (ctx.Rows != null && ctx.Rows.Count > 0)
		{
			int startRow = Math.Max(0, end - terms + 1);
			sb.Append("期数 ").Append(end - startRow + 1).Append("（")
			  .Append(XyW2Engine.PeriodText(ctx.Rows[startRow])).Append(" ~ ")
			  .Append(XyW2Engine.PeriodText(ctx.Rows[end])).Append("，均为已开期）"); 
			sb.Append("；基准 ").Append(XyW2Engine.PeriodText(ctx.Rows[end]));
			sb.Append("；目标期 ").Append(XyFal.TargetQiB(ctx.Rows, end)).Append('\n');
		}
		sb.Append('\n');
		int shown = 0;
		foreach (FormulaParser.Formula f in list)
		{
			if (shown >= 50) { sb.Append("（只显示前 50 条）\n"); break; }
			shown++;
			sb.Append(XyVerify.Run(f, ctx.Rows, end, terms, dirs, mode, ctx.Left, ctx.Right).Text);
			sb.Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>直接分组统计（MakeXy5ZhijieFenzu 46271）：每组 N 行 → 组内出现次数 ≥ minCount 的号码 → 跨组累计。</summary>
	public static string DirectGroup(XyFuncContext ctx)
	{
		if (ctx == null) return XyFuncStatus.Fail("直接分组统计：上下文为空。");
		string note;
		List<FormulaParser.Formula> list = Formulas(ctx, out note);
		if (list.Count == 0) return XyFuncStatus.Fail("没有公式：把公式粘到输入框，或先勾选参数。");

		int groupSize = ctx.ParamA > 0 ? ctx.ParamA : 10;
		int minCount = ctx.ParamB > 0 ? ctx.ParamB : 3;
		int end = Math.Max(0, Math.Min(ctx.EndIndex, (ctx.Rows == null ? 0 : ctx.Rows.Count - 1)));
		int start = Math.Max(0, end - (ctx.Terms > 0 ? ctx.Terms : 10) + 1);

		int[] count = new int[50];
		int periods = 0;
		for (int pos = start; pos <= end && ctx.Rows != null && pos < ctx.Rows.Count; pos++)
		{
			XyVerify.Row r = ctx.Rows[pos];
			// 月/日取这一期真实的开奖日期：原来写死 1,1，带「开奖月/开奖日」项的公式会算错
			int month, day;
			XyVerify.ResolveMonthDay(r, out month, out day);
			int[] attrs = MxyEngine.Attributes(r.Balls, true, r.Period, 0, r.Year, month, day);
			foreach (FormulaParser.Formula f in list)
			{
				int mod = f.Mod > 0 ? f.Mod : 49;
				int v = MxyEngine.EvalMod(attrs, f.Terms, f.Const, mod, f.Signs);
				if (v >= 1 && v <= 49) count[v]++;
			}
			periods++;
		}

		StringBuilder sb = new StringBuilder();
		sb.Append(note).Append("；").Append(periods).Append(" 期，每组 ").Append(groupSize)
		  .Append(" 行，取次数≥").Append(minCount).Append('\n');
		int total = 0;
		for (int i = 1; i <= 49; i++) total += count[i];
		sb.Append("合计 ").Append(total).Append(" 次\n\n");
		for (int i = 1; i <= 49; i++)
		{
			if (count[i] < minCount) continue;
			sb.Append(i.ToString("00")).Append(':').Append(count[i]).Append(' ');
		}
		sb.Append('\n');
		return sb.ToString();
	}
}

internal sealed class XyFuncVerify : IXyFunc
{
	public string Name { get { return "验证"; } }
	public string Run(XyFuncContext ctx) { return XyLegacyCore.Verify(ctx, XyVerify.Mode.Xiaoyao); }
}

internal sealed class XyFuncVerifyM49 : IXyFunc
{
	public string Name { get { return "球模验证"; } }
	public string Run(XyFuncContext ctx) { return XyLegacyCore.Verify(ctx, XyVerify.Mode.Qiumo); }
}

internal sealed class XyFuncVerifyQy : IXyFunc
{
	public string Name { get { return "定位验证"; } }
	public string Run(XyFuncContext ctx) { return XyLegacyCore.Verify(ctx, XyVerify.Mode.Dingwei); }
}

internal sealed class XyFuncDirectGroup : IXyFunc
{
	public string Name { get { return "直接分组统计"; } }
	public string Run(XyFuncContext ctx) { return XyLegacyCore.DirectGroup(ctx); }
}