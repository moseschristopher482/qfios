using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace QFApp.Services;

// ============================================================================
// 窗口2「公式验证」剩下的 5 个功能 —— 逐行照 Dth742\BaseData.cpp 翻译
//
//   批量验证       MakeXy2PlYangzheng      26364  → 逐条 GetXy2GongshiPyz     35009
//   球模批量验证   MakeXy2PlYangzhengM49   26456  → 逐条 GetXy2GongshiPyzMs   35474
//   定位批量验证   MakeXy2PlYangzhengDawei 26544  → 逐条 GetXy2GongshiPyzQy    35259
//                                                    命中比对 HeduiResult      34983
//                                                             HeduiResultQy    35231
//   公式挑选       MakeXy2GongshiZuheTiaoxuan 54447 + GetGongshiZuheTiaojian  54226
//                                                 + GetXy2GongshiZuheData      54655
//                                                 + TiaoxuanGongshiInZuheTiaojian 54776
//                                                 + GetGongshiZuheText         54374
//   公式变异       MakeXy2GongshiBianyi    34748
//
// 说明（与既有 XyVerify.cs 的分工）：
//   XyVerify.Run 是窗口2「验证 / 球模验证 / 定位验证」的输出格式（GetXyGongshiYangzhengData 26008）。
//   本文件是「批量」三个功能自己的输出格式（GetXy2GongshiPyz 35009 系列，收尾是
//   「验证的公式 / 最久连命中 / 最久连不中 / 本次验证中」，没有「总期:」那一行），
//   两套格式在原版就是两个函数，所以这里按源码各自实现，不互相调用。
//   数值内核（号码→属性值）复用已核对的 MxyEngine.Attributes / XyClassValue.Of。
// ============================================================================

/// <summary>
/// 一条公式的批量验证结果。字段与源码 GetXy2GongshiPyz 的局部变量一一对应：
/// nTotalZhong / nMaxLianZhong / nMaxLianNoZhong / nPosMaxLianzhong / nPosMaxLiancuo /
/// nStateLast / nLianxu。
/// </summary>
internal sealed class XyW2Stats
{
	/// <summary>公式类有效、期次足够，确实算过。</summary>
	public bool Valid;

	/// <summary>逐期明细 + 收尾统计（原版写进临时文件的全部文本）。</summary>
	public string Text = "";

	/// <summary>没有输出时的原因（期次不足 / 公式类无效）。</summary>
	public string Note = "";

	public int TotalTerms;        // nTotalTerms
	public int TotalZhong;        // nTotalZhong
	public int MaxLianZhong;      // nMaxLianZhong
	public int MaxLianNoZhong;    // nMaxLianNoZhong
	public int PosMaxLianZhong;   // nPosMaxLianzhong（原版存 nRow-1，-1 表示没有）
	public int PosMaxLianCuo;     // nPosMaxLiancuo
	public int CurLian;           // nLianxu（末段长度）
	public bool CurIsZhong;       // nStateLast == 1

	/// <summary>逐期对错（只含参与统计的期：i &lt; endIndex），公式挑选复用这份。</summary>
	public List<bool> Hits = new List<bool>();
}

/// <summary>
/// GetXy2GongshiPyz(35009) / GetXy2GongshiPyzMs(35474) / GetXy2GongshiPyzQy(35259)
/// 三个函数的逐行翻译。差异只在「当期结果值怎么算」和「怎么比对下期」，统计段三份源码完全一样。
/// </summary>
internal static class XyW2Engine
{
	/// <summary>anFangxiangName：0..5 平码一~六，6 特别号，7 平码，8 平特。</summary>
	public static readonly string[] DirNames =
	{
		"平码一", "平码二", "平码三", "平码四", "平码五", "平码六",
		"特别号", "平码", "平特"
	};

	/// <summary>期数上限（源码 nTotalTerms 用 long，实际界面 1..99）。</summary>
	public const int MaxTerms = 99;

	public static int NormDir(int dir)
	{
		return (dir >= 0 && dir <= 8) ? dir : 6;
	}

	public static string DirName(int dir)
	{
		return DirNames[NormDir(dir)];
	}

	/// <summary>FenjieJishuanFangxiang：把 0..8 拆成具体方向。7=全部平码，8=平码+特码。</summary>
	public static List<int> SplitDir(int dir)
	{
		List<int> list = new List<int>();
		int d = NormDir(dir);
		if (d < 7) list.Add(d);
		else if (d == 7) for (int i = 0; i <= 5; i++) list.Add(i);
		else for (int i = 0; i <= 6; i++) list.Add(i);
		return list;
	}

	/// <summary>GetFmNianQiText / GetWagerText(n,0,-1)：2026年第323期。</summary>
	public static string PeriodText(XyVerify.Row r)
	{
		if (r == null) return "";
		return r.Year + "年第" + r.Period.ToString("000") + "期";
	}

	/// <summary>GetWagerText(nRow,0,sort)：2026年第323期:33-08-02-09-15-41-T47（大小序排前六个）。</summary>
	public static string WagerText(XyVerify.Row r, bool sizeOrder)
	{
		if (r == null) return "";
		int[] b = new int[6];
		Array.Copy(r.Balls, b, 6);
		if (sizeOrder) Array.Sort(b);
		StringBuilder sb = new StringBuilder();
		sb.Append(PeriodText(r)).Append(':');
		for (int i = 0; i < 6; i++) sb.Append(b[i].ToString("00")).Append('-');
		sb.Append('T').Append(r.Balls[6].ToString("00"));
		return sb.ToString();
	}

	/// <summary>
	/// GetXy2GongshiText：公式头 + 各项 + 附加数值。
	/// 例：[D肖位类]平五波+平三波+平五肖+00（常数按 %02d 带正负号）。
	/// </summary>
	public static string FormulaText(FormulaParser.Formula f, int[] items, int number)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append('[').Append(f != null && f.SizeOrder ? "D" : "L")
		  .Append(f == null || string.IsNullOrEmpty(f.Tag) ? "单特类" : f.Tag).Append(']');
		if (items != null)
		{
			bool first = true;
			for (int i = 0; i < items.Length; i++)
			{
				int item = items[i];
				int idx = item < 0 ? -item : item;
				if (idx < 0 || idx >= MxyEngine.Names.Length) continue;
				if (!first && item >= 0) sb.Append('+');
				sb.Append(item < 0 ? "-" : "");
				sb.Append(MxyEngine.Names[idx]);
				first = false;
			}
		}
		sb.Append(number >= 0 ? "+" + number.ToString("00") : "-" + (-number).ToString("00"));
		return sb.ToString();
	}

	/// <summary>源码里 strPlus.Format 的位数规则：项 9 用 %04d，7/8/79/80 用 %03d，其余 %02d。</summary>
	private static string ItemText(int item, int value)
	{
		if (item == 9) return value.ToString("0000");
		if (item == 7 || item == 8 || item == 79 || item == 80) return value.ToString("000");
		return value.ToString("00");
	}

	/// <summary>
	/// m_NameSxValueDA1Xy[pos + value - 1].m_cName：结果值的显示名。
	/// 口径与已验证的 XyVerify.ValueText 保持一致（同一张值名表）。
	/// </summary>
	public static string ValueText(int cls, int val, int year)
	{
		if (cls == 3 || cls == 22) return XyClassValue.AnimalName(val);
		if (cls == 9) return MxyEngine.WuXingNames[(val - 1) % 5];
		if (cls == 10) return new[] { "蓝波", "绿波", "红波" }[Math.Min(val - 1, 2)];
		return val.ToString("00");
	}

	/// <summary>
	/// 一条公式的批量验证。rows 按期次升序，endIndex 是基准期下标（原版 nPosScroll），
	/// totalTerms 是验证期数（原版 nTotalTerms），fangxiang 是 0..8，left/right 只给 Qy 用。
	/// detail=false 时只算不写逐期行（对应原版 m_anXy2Second[2]「无详细信息」）。
	/// </summary>
	public static XyW2Stats Run(FormulaParser.Formula f, List<XyVerify.Row> rows, int endIndex,
		int totalTerms, int fangxiang, XyVerify.Mode mode, int left, int right, bool detail)
	{
		XyW2Stats st = new XyW2Stats();
		st.TotalTerms = totalTerms;
		st.PosMaxLianZhong = -1;
		st.PosMaxLianCuo = -1;
		if (f == null || rows == null || rows.Count == 0) { st.Note = "没有开奖数据"; return st; }
		if (totalTerms < 1) { st.Note = "验证期数为 0"; return st; }

		int cls = XyClassValue.IndexOf(f.Tag);
		if (cls < 0)
		{
			// 源码：gongshit.m_nType 不在 0..g_nTypeCountXiazhu 内直接返回，什么都不写
			st.Note = "公式类无效：" + (string.IsNullOrEmpty(f.Tag) ? "（空）" : f.Tag);
			return st;
		}

		// 源码：if(gongshit.m_nType <0 || >=count || nPosScroll < nTotalTerms) return;
		if (endIndex < totalTerms) { st.Note = "期次不足：验证 " + totalTerms + " 期，但基准期只有第 " + (endIndex + 1) + " 期"; return st; }

		int mog = XyClassValue.ModOf(cls);
		int[] items = f.Terms == null ? new int[0] : f.Terms;
		int number = f.Const;
		bool sizeOrder = f.SizeOrder;

		// Pyz 用公式自己的模数；Qy 还要按模数收缩左右界；Ms 固定 49 球模
		int zuo = Math.Max(0, left);
		int you = Math.Max(0, right);
		if (mode == XyVerify.Mode.Dingwei)
		{
			while (zuo + you + 1 >= mog)
			{
				if (you > 0) you--;
				else zuo--;
				if (zuo < 0 && you <= 0) break;
			}
			if (zuo < 0) zuo = 0;
		}

		List<int> dirs = SplitDir(fangxiang);
		StringBuilder body = new StringBuilder();

		int stateLast = -1;                  // nStateLast
		int posMaxZhong = -1, posMaxCuo = -1; // nPosMaxLianzhong / nPosMaxLiancuo
		int maxZhong = 0, maxCuo = 0;         // nMaxLianZhong / nMaxLianNoZhong
		int lianxu = 0;                       // nLianxu
		int totalZhong = 0;                   // nTotalZhong

		int start = endIndex - totalTerms;
		if (start < 0) start = 0;

		for (int i = start; i <= endIndex && i < rows.Count; i++)
		{
			XyVerify.Row r = rows[i];
			bool tongjiValid = i < endIndex;      // nTongjiValid

			// m_SiXyCanshuDA1[nRow].m_SiXyCanshu[sort].m_XyCanshu[item]
			// 月/日必须取这一期自己的开奖日期：原来写死 1/1，带「开奖月/开奖日」项的公式
			// 折算出来的值和查询窗口（XyFuncs_Window1 用 r.Month/r.Day）不一致，
			// 2级容错--004 第 23 步因此多挑了一条（10920→2730，逍遥是 2184）。
			// 2026-12-11：统一走 XyVerify.ResolveMonthDay（行里没月日时按 Date 解析，解析不出才 1/1 并打日志）。
			int mdMonth, mdDay;
			XyVerify.ResolveMonthDay(r, out mdMonth, out mdDay);
			int[] attrs = MxyEngine.Attributes(r.Balls, sizeOrder, r.Period, 0, r.Year, mdMonth, mdDay);

			int result = 0;
			StringBuilder col = new StringBuilder("[");
			bool firstItem = true;
			for (int t = 0; t < items.Length; t++)
			{
				int item = items[t];
				if (item < 0 || item >= MxyEngine.Names.Length) continue;   // 源码 nItem 越界就跳过
				int value = attrs[item];
				result += value;
				if (!firstItem) col.Append('+');
				col.Append(ItemText(item, value));
				firstItem = false;
			}

			// 附加数值
			result += number;
			col.Append(number >= 0 ? " +" + Math.Abs(number).ToString("00") : " -" + Math.Abs(number).ToString("00")).Append(']');

			// 当期结果值
			if (mode == XyVerify.Mode.Qiumo)
			{
				// GetXy2GongshiPyzMs：先 % 49 得号码，再查该号码在该类下的属性值，
				// 年偏移用 nRow+1 期的（源码 m_long4DA1SxPos[nRow+1]）。
				result %= 49;
				if (result <= 0) result += 49;
				int yearNext = (i + 1 < rows.Count) ? rows[i + 1].Year : r.Year;
				int mapped = XyClassValue.Of(cls, result, yearNext);
				if (mapped > 0) result = mapped;
			}
			else
			{
				// Pyz / Qy：nResult %= m_nTotal; if(<=0) += m_nTotal;
				result %= mog;
				if (result <= 0) result += mog;
			}

			// 显示 + 比对
			bool[] region = null;
			if (mode == XyVerify.Mode.Dingwei)
			{
				region = new bool[mog + 1];
				StringBuilder names = new StringBuilder();
				for (int k = result - zuo; k <= result + you; k++)
				{
					int v = k;
					if (v < 1) v += mog;          // 源码只做一次越界修正（左右界已被收缩到 < 模数）
					else if (v > mog) v -= mog;
					if (v >= 1 && v <= mog)
					{
						region[v] = true;
						names.Append(ValueText(cls, v, r.Year)).Append(',');
					}
				}
				body.Append(WagerText(r, sizeOrder)).Append(' ').Append(names).Append(' ');
			}
			else
			{
				body.Append(WagerText(r, sizeOrder)).Append(' ')
					.Append(ValueText(cls, result, r.Year)).Append(", ");
			}

			// HeduiResult / HeduiResultQy：下期各方向号码在本类下的属性值是否命中
			int right1 = 0;
			if (i + 1 < rows.Count)
			{
				XyVerify.Row nxt = rows[i + 1];
				right1 = 0;
				foreach (int d in dirs)
				{
					int ball = nxt.Balls[d];
					if (ball < 1 || ball > 49) continue;
					int actual = XyClassValue.Of(cls, ball, nxt.Year);
					if (region != null)
					{
						if (actual >= 1 && actual <= mog && region[actual]) { right1 = 1; break; }
					}
					else if (actual == result) { right1 = 1; break; }
				}
			}
			else
			{
				right1 = -1;          // 没有下期：不统计
			}

			body.Append(right1 == 1 ? "√ " : "   ").Append(col).Append('\n');

			// 统计段（三份源码一致）
			if (tongjiValid && right1 >= 0)
			{
				if (right1 == 1) totalZhong++;
				if (stateLast < 0)
				{
					lianxu = 1;
					stateLast = right1;
				}
				else
				{
					if (stateLast == right1) lianxu++;
					else
					{
						if (right1 == 1)          // 以前连不中，现在命中
						{
							if (lianxu >= maxCuo)
							{
								maxCuo = lianxu;
								posMaxCuo = i - 1;
							}
						}
						else                       // 以前连中，现在没中
						{
							if (lianxu >= maxZhong)
							{
								maxZhong = lianxu;
								posMaxZhong = i - 1;
							}
						}
						stateLast = right1;
						lianxu = 1;
					}
				}
			}
			else if (i == endIndex)
			{
				// 末期的收尾结算
				if (maxCuo < lianxu && stateLast == 0)
				{
					posMaxCuo = i - 1;
					maxCuo = lianxu;
				}
				if (maxZhong < lianxu && stateLast == 1)
				{
					posMaxZhong = i - 1;
					maxZhong = lianxu;
				}
			}

			if (tongjiValid) st.Hits.Add(right1 == 1);
		}

		st.Valid = true;
		st.TotalZhong = totalZhong;
		st.MaxLianZhong = maxZhong;
		st.MaxLianNoZhong = maxCuo;
		st.PosMaxLianZhong = posMaxZhong;
		st.PosMaxLianCuo = posMaxCuo;
		st.CurLian = lianxu;
		st.CurIsZhong = stateLast == 1;

		// 收尾显示
		StringBuilder sb = new StringBuilder();
		if (detail) sb.Append(body);
		if (mode == XyVerify.Mode.Dingwei)
			sb.Append("验证的公式:").Append(FormulaText(f, items, number))
			  .Append(" (左界").Append(zuo).Append(",右界").Append(you).Append(")\n");
		else
			sb.Append("验证的公式:").Append(FormulaText(f, items, number)).Append(" \n");
		if (maxZhong > 0)
			sb.Append("最久连命中: ").Append(maxZhong.ToString("00")).Append("期, 落在")
			  .Append(PosPeriodText(rows, posMaxZhong)).Append(" 附近.\n");
		if (maxCuo > 0)
			sb.Append("最久连不中: ").Append(maxCuo.ToString("00")).Append("期, 落在")
			  .Append(PosPeriodText(rows, posMaxCuo)).Append(" 附近.\n");
		if (totalTerms > 0)
			sb.Append("本次验证中: ").Append(totalTerms.ToString("00")).Append("期内命中 ")
			  .Append(totalZhong.ToString("00")).Append("期, 命中率为: ")
			  .Append(totalZhong * 100 / totalTerms).Append("%.\n");
		sb.Append('\n');
		st.Text = sb.ToString();
		return st;
	}

	private static string PosPeriodText(List<XyVerify.Row> rows, int pos)
	{
		if (rows == null || pos < 0 || pos >= rows.Count) return "（无）";
		return PeriodText(rows[pos]);
	}
}

/// <summary>
/// MakeXy2PlYangzheng(26364) / MakeXy2PlYangzhengM49(26456) / MakeXy2PlYangzhengDawei(26544)
/// 的公共流程：写验证条件 → 逐行读公式 → 调单条验证 → 收尾写处理条数。
/// </summary>
internal static class XyW2Batch
{
	/// <summary>逐条明细最多显示多少条；超出只出「总期/命中/命中率/最久连中/最久连不中/当前」汇总行。</summary>
	public const int DetailLimit = 20;

	public static string Run(XyFuncContext ctx, XyVerify.Mode mode)
	{
		if (ctx == null) return XyFuncStatus.Fail("批量验证：上下文为空。");
		StringBuilder sb = new StringBuilder();

		int totalTerms = ctx.Terms;
		if (totalTerms < 1) totalTerms = 10;
		if (totalTerms > XyW2Engine.MaxTerms) totalTerms = XyW2Engine.MaxTerms;
		int dir = XyW2Engine.NormDir(ctx.Dir);
		int left = Math.Max(0, ctx.Left);
		int right = Math.Max(0, ctx.Right);
		int bad;
		List<FormulaParser.Formula> list = ParseFormulas(ctx, out bad);

		List<XyVerify.Row> rows = ctx.Rows;
		int end = rows == null || rows.Count == 0 ? 0 : Math.Min(Math.Max(0, ctx.EndIndex), rows.Count - 1);
		XyVerify.Row baseRow = (rows != null && rows.Count > 0) ? rows[end] : null;

		// 验证条件（源码三处 Format 的文本）
		//   逍遥  ：验证的条件:%s位置,验证%d期,%s方向.
		//   球模  ：球模验证的条件:%s位置,验证%d期,%s方向.
		//   定位  ：验证的条件:%s位置,验证%d期,%s方向,左界%d,右界%d.
		sb.Append(mode == XyVerify.Mode.Qiumo ? "球模验证的条件:" : "验证的条件:")
		  .Append(XyW2Engine.PeriodText(baseRow)).Append("位置(基准,已开出),验证")
		  .Append(totalTerms).Append("期,").Append(XyW2Engine.DirName(dir)).Append("方向");
		if (mode == XyVerify.Mode.Dingwei)
			sb.Append(",左界").Append(left).Append(",右界").Append(right);
		// 期数口径（2026-12-10 统一）：验证区间 = 基准期往前 totalTerms 期，全是已开期；
		// 目标期 = 基准期 + 1（要预测的那一期），单独写出来。
		if (rows != null && rows.Count > 0)
		{
			int startRow = Math.Max(0, end - totalTerms + 1);
			sb.Append("；期数 ").Append(end - startRow + 1).Append("（")
			  .Append(XyW2Engine.PeriodText(rows[startRow])).Append(" ~ ")
			  .Append(XyW2Engine.PeriodText(rows[end])).Append("，均为已开期）")
			  .Append("，目标期 ").Append(XyFal.TargetQiB(rows, end));
		}
		sb.Append("。\n");
		sb.Append('\n');

		if (rows == null || rows.Count == 0)
		{
			sb.Append("没有开奖数据，无法批量验证。\n");
			return sb.ToString();
		}
		if (list.Count == 0)
		{
			sb.Append("输入框里没有可解析的公式").Append(bad > 0 ? "（跳过 " + bad + " 行）" : "").Append("。\n");
			sb.Append("可粘贴的公式行：[D肖位类]平五波+平三波+平五肖+00  或  平五波+平三波+1\n");
			return sb.ToString();
		}

		bool detail = list.Count <= DetailLimit;
		int done = 0, skipped = 0;
		int sumTerms = 0, sumHits = 0, maxZhong = 0, maxCuo = 0, curZhong = 0;
		StringBuilder compact = new StringBuilder();

		foreach (FormulaParser.Formula f in list)
		{
			XyW2Stats st = XyW2Engine.Run(f, rows, end, totalTerms, dir, mode, left, right, detail);
			if (!st.Valid)
			{
				skipped++;
				if (detail) sb.Append(XyW2Engine.FormulaText(f, f.Terms, f.Const)).Append("  →  ").Append(st.Note).Append('\n');
				continue;
			}
			done++;
			sb.Append(st.Text);
			sumTerms += totalTerms;
			sumHits += st.TotalZhong;
			if (st.MaxLianZhong > maxZhong) maxZhong = st.MaxLianZhong;
			if (st.MaxLianNoZhong > maxCuo) maxCuo = st.MaxLianNoZhong;
			if (st.CurIsZhong) curZhong++;
			if (!detail)
			{
				compact.Append(XyW2Engine.FormulaText(f, f.Terms, f.Const)).Append("  总期:")
					.Append(totalTerms).Append(" 命中:").Append(st.TotalZhong)
					.Append(" 命中率:").Append(totalTerms > 0 ? st.TotalZhong * 100 / totalTerms : 0)
					.Append("% 最久连中:").Append(st.MaxLianZhong)
					.Append(" 最久连不中:").Append(st.MaxLianNoZhong)
					.Append(" 当前:").Append(st.CurLian == 0 ? "—" : (st.CurIsZhong ? "连中" : "连不中") + st.CurLian)
					.Append('\n');
			}
		}

		if (!detail)
		{
			sb.Append("—— 公式 ").Append(list.Count).Append(" 条，超过 ").Append(DetailLimit)
			  .Append(" 条，只出汇总行 ——\n");
			sb.Append(compact);
			sb.Append('\n');
			sb.Append("—— 汇总 ——\n");
			sb.Append("总期:").Append(totalTerms).Append(" 命中:").Append(sumHits)
			  .Append(" 命中率:").Append(sumTerms > 0 ? sumHits * 100 / sumTerms : 0).Append("%")
			  .Append(" 最久连中:").Append(maxZhong)
			  .Append(" 最久连不中:").Append(maxCuo)
			  .Append(" 当前:连中 ").Append(curZhong).Append('/').Append(done).Append(" 条\n");
			sb.Append('\n');
		}

		// 源码收尾：公式验证:处理了%d条公式
		sb.Append("公式验证:处理了").Append(done).Append("条公式");
		if (skipped > 0) sb.Append("（跳过 ").Append(skipped).Append("条：期次不足或公式类无效）");
		sb.Append('\n');
		return sb.ToString();
	}

	/// <summary>解析 ctx.Input；没有类前缀的行套用界面选的公式类（与原版 ChangeXyTextToGongshi 一致）。</summary>
	/// <summary>TextParam 可能是目录、也可能是 txt 文件；是文件就读它，是目录就用目录里第一个 txt。</summary>
	internal static string FormulaFileOf(string textParam)
	{
		try
		{
			if (string.IsNullOrEmpty(textParam)) return "";
			string p = textParam.Trim().Trim('"');
			if (p.Length == 0) return "";
			if (System.IO.File.Exists(p)) return p;
			if (System.IO.Directory.Exists(p))
			{
				string[] fs = System.IO.Directory.GetFiles(p, "*.txt");
				System.Array.Sort(fs, System.StringComparer.OrdinalIgnoreCase);
				if (fs.Length > 0) return fs[0];
			}
		}
		catch
		{
		}
		return "";
	}

	public static List<FormulaParser.Formula> ParseFormulas(XyFuncContext ctx, out int bad)
	{
		bad = 0;
		List<FormulaParser.Formula> list = FormulaParser.Parse(ctx.Input == null ? "" : ctx.Input, out bad);
		// 公式挑选这类步骤，公式其实是放在「步骤参数里的 txt 文件」里（桌面版就是这么存的）。
		// 输入框为空、或者一行都解析不出来时，去读那个文件。
		if (list.Count == 0)
		{
			string fp = FormulaFileOf(ctx.TextParam);
			if (fp.Length > 0)
			{
				try
				{
					string text = System.IO.File.ReadAllText(fp);
					int b2;
					List<FormulaParser.Formula> fromFile = FormulaParser.Parse(text, out b2);
					if (fromFile.Count > 0) { list = fromFile; bad = b2; }
				}
				catch
				{
				}
			}
		}
		int cls = (ctx.ClassIdx >= 0 && ctx.ClassIdx < XyClassValue.Count) ? ctx.ClassIdx : 0;
		foreach (FormulaParser.Formula f in list)
		{
			if (f.Mod <= 0)
			{
				f.Mod = XyClassValue.ModOf(cls);
				f.Tag = XyClassValue.NameOf(cls);
			}
		}
		return list;
	}
}

/// <summary>
/// MakeXy2GongshiZuheTiaoxuan(54447) + GetXy2GongshiZuheData(54655)
/// + TiaoxuanGongshiInZuheTiaojian(54776) + GetGongshiZuheText(54374)：公式挑选。
///
/// 条件文本 = 若干个「条件」用 且 / 或 连接（也支持括号分组）；
/// 单个条件 = 7 种类型之一 + 6 种判断模式（= &gt; &lt; &lt;&gt; &gt;= &lt;=）+ 整数。
/// 优先级：且 高于 或 —— 先按「且」分组，再算「或」，
/// 即「A 且 B 或 C」= (A 且 B) 或 C，不是从左到右边算边短路。
/// 换行 / 分号 视同「或」；解析失败直接报错（不静默跳过未知条件）。
/// </summary>
internal static class XyW2Pick
{
	/// <summary>
	/// 上一次「公式挑选」产出的结构化结果的公式类（-1 = 没产出）。
	/// 源码 MakeXy2GongshiZuheTiaoxuan 是直接产出 XIAZHU 的：类由 HebinXyDuoleixingTongji
	/// 42874 写进 m_nfield[54]，**不是**步骤设置里的属性。本版功能只能返回文本，
	/// 步骤层再 XyFanText.Parse 回来，所以要把这个类带出去，否则统计行里的「虎/兔/鼠」
	/// 会按步骤设置的「单特类」去认（认不出来 → 0 次 → 整步无数据）。
	/// </summary>
	public static int LastResultClass = -1;

	/// <summary>ZUHE_GONGSHI_TIAOXUAN 的一个条件。</summary>
	private sealed class Cond
	{
		public int Type;    // 1总对 2总错 3历史最多连对 4历史最多连错 5最后连对 6最后连错 7准确率
		public int Compare; // 1= 2> 3< 4<> 5>= 6<=
		public int Data;
	}

	/// <summary>GONGSHI_ZUHE_DATA：一条公式在验证期内的 7 项统计。</summary>
	private sealed class ZuheData
	{
		public int TotalRight;
		public int TotalError;
		public int MaxLianRight;
		public int MaxLianError;
		public int CurLianRight;
		public int CurLianError;
		public int PercentRight;
	}

	private static readonly string[] TypeNames =
	{
		"", "总对", "总错", "历史最多连对", "历史最多连错", "最后连对", "最后连错", "准确率"
	};

	/// <summary>
	/// 公式签名（缓存键）：类 + 球序 + 常数 + 各项下标 + 各项符号。
	/// 文本框 21 累加后同一条公式会重复出现很多遍，靠它把「同一公式」的验证结果复用，
	/// 重复条目仍然各计一次，计数结果不变。
	/// </summary>
	private static string FormulaKey(FormulaParser.Formula f)
	{
		if (f == null) return "";
		StringBuilder sb = new StringBuilder();
		sb.Append(f.Tag).Append('|').Append(f.SizeOrder ? 'D' : 'L').Append('|').Append(f.Const).Append('|');
		if (f.Terms != null)
			for (int i = 0; i < f.Terms.Length; i++) sb.Append(f.Terms[i]).Append(',');
		sb.Append('|');
		if (f.Signs != null)
			for (int i = 0; i < f.Signs.Length; i++) sb.Append(f.Signs[i] < 0 ? '-' : '+');
		return sb.ToString();
	}

	// ------------------------------------------------------------------
	// 条件表达式：Or( And(…), … )。
	// 语法：Expr := Term (或 Term)*；Term := Factor (且 Factor)*；
	//       Factor := 条件 | '(' Expr ')'。
	// 「且」在 Term 里先结合，所以 A 且 B 或 C 的根是 Or，左孩子是 And(A,B)。
	// ------------------------------------------------------------------
	private abstract class Node
	{
		public abstract bool Eval(ZuheData d);
		public abstract string Text();
		/// <summary>1=或 2=且 3=原子；还原文本时用来决定要不要加括号。</summary>
		public abstract int Prec { get; }

		protected static string ChildText(Node n, int parentPrec)
		{
			return n.Prec < parentPrec ? "(" + n.Text() + ")" : n.Text();
		}
	}

	private sealed class AtomNode : Node
	{
		public Cond C;

		public override int Prec { get { return 3; } }

		public override bool Eval(ZuheData d)
		{
			return Compare(ValueOf(d, C.Type), C.Compare, C.Data);
		}

		public override string Text()
		{
			return TypeNames[C.Type] + OpText(C.Compare) + C.Data;
		}
	}

	private sealed class AndNode : Node
	{
		public List<Node> Kids = new List<Node>();

		public override int Prec { get { return 2; } }

		public override bool Eval(ZuheData d)
		{
			bool ok = true;
			// 全部子条件都求值（不做从左到右的短路，分组只由语法树决定）
			for (int i = 0; i < Kids.Count; i++)
				if (!Kids[i].Eval(d)) ok = false;
			return ok;
		}

		public override string Text()
		{
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < Kids.Count; i++)
			{
				if (i > 0) sb.Append(" 且 ");
				sb.Append(ChildText(Kids[i], Prec));
			}
			return sb.ToString();
		}
	}

	private sealed class OrNode : Node
	{
		public List<Node> Kids = new List<Node>();

		public override int Prec { get { return 1; } }

		public override bool Eval(ZuheData d)
		{
			bool ok = false;
			for (int i = 0; i < Kids.Count; i++)
				if (Kids[i].Eval(d)) ok = true;
			return ok;
		}

		public override string Text()
		{
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < Kids.Count; i++)
			{
				if (i > 0) sb.Append(" 或 ");
				sb.Append(ChildText(Kids[i], Prec));
			}
			return sb.ToString();
		}
	}

	public static string Run(XyFuncContext ctx)
	{
		return Run(ctx, XyVerify.Mode.Xiaoyao);
	}

	/// <param name="mode">计算方式：逍遥 / 球模 / 区域（原版三个 MakeXy2…Ms/Qy 函数）。</param>
	public static string Run(XyFuncContext ctx, XyVerify.Mode mode)
	{
		if (ctx == null) return XyFuncStatus.Fail("公式挑选：上下文为空。");
		StringBuilder sb = new StringBuilder();
		LastResultClass = -1;

		string condText = (ctx.ParamAText == null ? "" : ctx.ParamAText).Trim();
		if (condText.Length == 0)
		{
			sb.Append("公式挑选：参数A 里要填条件文本（本步骤没有可用的输入）。\n");
			sb.Append("例：总对>=5 且 总对<=6   或   最后连对>=3   或   历史最多连对>=4 且 准确率>=60\n");
			sb.Append("支持的条件名：总对 / 总错 / 历史最多连对 / 历史最多连错 / 最后连对 / 最后连错 / 准确率\n");
			sb.Append("支持的比较：=  >  <  <>  >=  <=（也可以写 ≥ ≤ ≠），判断数据填整数。\n");
			sb.Append("用「且」「或」连接，且优先于或（也可加括号改变分组）；换行 / 分号视同「或」。\n");
			return XyFuncStatus.Fail(sb.ToString());   // 源码：没有组合条件 → return 0（54512）
		}

		string err;
		Node conds = ParseConditions(condText, out err);
		if (conds == null)
		{
			sb.Append("公式挑选：解析失败（本步骤没有可用的输入）—— 条件「").Append(condText)
			  .Append("」：").Append(err).Append('\n');
			sb.Append("可用条件名：总对 / 总错 / 历史最多连对 / 历史最多连错 / 最后连对 / 最后连错 / 准确率\n");
			sb.Append("判断模式：=  >  <  <>  >=  <=（也可写 ≥ ≤ ≠），判断数据是整数；用「且」「或」（或换行）连接。\n");
			return XyFuncStatus.Fail(sb.ToString());   // 源码：条件解析不出来 → return 0
		}

		int bad;
		List<FormulaParser.Formula> list = XyW2Batch.ParseFormulas(ctx, out bad);
		List<XyVerify.Row> rows = ctx.Rows;
		if (rows == null || rows.Count == 0)
		{
			sb.Append("公式挑选：没有开奖数据。\n");
			return XyFuncStatus.Fail(sb.ToString());
		}
		if (list.Count == 0)
		{
			sb.Append("公式挑选：输入框里没有可解析的公式").Append(bad > 0 ? "（跳过 " + bad + " 行）" : "").Append("。\n");
			return XyFuncStatus.Fail(sb.ToString());   // 源码：公式库无效 → return 0（54512）
		}

		int totalTerms = ctx.Terms > 0 ? ctx.Terms : 10;
		if (totalTerms > XyW2Engine.MaxTerms) totalTerms = XyW2Engine.MaxTerms;
		int end = Math.Min(Math.Max(0, ctx.EndIndex), rows.Count - 1);
		int dir = XyW2Engine.NormDir(ctx.Dir);
		int cls = (ctx.ClassIdx >= 0 && ctx.ClassIdx < XyClassValue.Count) ? ctx.ClassIdx : 0;
		int year = rows[end] == null ? 0 : rows[end].Year;
		// 区域口径的左右界（来自窗口2 设置 [53]/[33]，和「区域验证」同一套）
		int left = ctx.Left < 0 ? 0 : ctx.Left;
		int right = ctx.Right < 0 ? 0 : ctx.Right;

		// 表头（源码：公式挑选条件:%s,查询%d期,%s）
		sb.Append("公式挑选条件:").Append(conds.Text())
		  .Append(",查询").Append(totalTerms).Append("期,").Append(XyW2Engine.DirName(dir)).Append("方向");
		// 计算方式跟着写进表头：三种口径的结果不一样，不能让人猜是哪种（逍遥的老格式保持原样）
		if (mode == XyVerify.Mode.Qiumo) sb.Append(",计算方式:球模");
		else if (mode == XyVerify.Mode.Dingwei)
			sb.Append(",计算方式:区域(左界").Append(left).Append(",右界").Append(right).Append(')');
		if (bad > 0) sb.Append(",跳过").Append(bad).Append("行");
		sb.Append('\n');

		int picked = 0;
		int shown = 0;
		const int ShowLimit = 300;
		StringBuilder matched = new StringBuilder();
		// 挑选结果 → 本步骤的结构化数据：把选中公式的「本期结果值」按出现次数汇总。
		// 源码里公式挑选是先产出 XIAZHU 再显示文本，方案靠这份数据「结果上存」。
		// 源码 54541：每期先把 xiazhuTypeDA1 清零；54570 是**按公式自己的类**累加
		// （xiazhuTypeDA1[gongshit.m_nType].m_nfield[nValue]++），不是按步骤设置的属性。
		// 收尾 54604-54606 交给 HebinXyDuoleixingTongji 合并（42821-42875）：
		//   有数据的类 == 1 个 → 结果就是那一类的次数表，类 = 该类；
		//   有数据的类 > 1 个  → 每类各自折算成号码（XyModeDataToStandNo 42854）后相加，类 = 0。
		// 以前这里只收「公式类 == 步骤设置属性」的公式，其它类全丢：
		// 公式挑选.fan 的 6 个「公式挑选」步骤公式都是肖位类、步骤属性是单特类，
		// 于是 78 条 / 12 条挑选结果一条都没进次数表，整份方案「结果为空」。
		Dictionary<int, Dictionary<int, int>> byType = new Dictionary<int, Dictionary<int, int>>();
		// 文本框 21 是**累加**的（查询每次都把公式清单接在框尾，见 XyFanStepExec.AppendFormulaBox）：
		// 循环跑几百次后，同一条公式会重复出现很多遍。本步骤的验证参数（rows/基准期/期数/方向/
		// 口径/左右界）在一次调用里是常量，所以按公式签名把「验证结果/预测值」缓存起来复用。
		// 语义不变（重复条目仍然各计一次次数），但不必把同一条公式验证 N 遍——逍遥这里就是
		// O(n²) 的重复验证，实测 48.9 秒。
		Dictionary<string, XyW2Stats> stCache = new Dictionary<string, XyW2Stats>(StringComparer.Ordinal);
		Dictionary<string, List<int>> valCache = new Dictionary<string, List<int>>(StringComparer.Ordinal);
		foreach (FormulaParser.Formula f in list)
		{
			string fkey = FormulaKey(f);
			XyW2Stats st;
			if (!stCache.TryGetValue(fkey, out st))
			{
				st = XyW2Engine.Run(f, rows, end, totalTerms, dir, mode, left, right, false);
				stCache[fkey] = st;
			}
			if (!st.Valid) continue;
			ZuheData data = FromHits(st.Hits);
			if (!conds.Eval(data)) continue;
			if (rows[end] == null) continue;

			// 源码顺序（BaseData.cpp:54552→54560）：组合条件通过后先算「本期结果值」，
			// 值必须落在 1..本条公式所属类的模数 才 nHuodeGongshi++（计入「挑选了 N 条」），
			// 值越界的公式既不上屏也不计数。原来我们把 picked++ 放在值判定之前、且只判 v<1，
			// 结果比逍遥多计（2级容错--004：2730 对 2184，每轮多 1 条）。
			int fcls = XyClassValue.IndexOf(f.Tag);
			if (fcls < 0) fcls = cls;
			int fmog = XyClassValue.ModOf(fcls);
			if (fmog <= 0) continue;
			// 汇总口径必须和验证口径一致：球模先 %49 再折属性值，区域展开成一段；
			// 原来这里写死逍遥，球模/区域挑选出来的公式会汇总成另一套号码。
			List<int> vals;
			string vkey = fkey + "|" + fcls;
			if (!valCache.TryGetValue(vkey, out vals))
			{
				vals = PredictedValues(f, rows, end, fcls, mode, left, right);
				valCache[vkey] = vals;
			}
			bool valueValid = false;
			for (int vi = 0; vi < vals.Count; vi++)
			{
				int v = vals[vi];
				if (v < 1 || v > fmog) continue;   // 54560：nValue > 0 && nValue <= nGongshiMo
				valueValid = true;
				Dictionary<int, int> bucket;
				if (!byType.TryGetValue(fcls, out bucket))
				{
					bucket = new Dictionary<int, int>();
					byType[fcls] = bucket;
				}
				int n;
				bucket.TryGetValue(v, out n);
				bucket[v] = n + 1;
			}
			if (!valueValid) continue;
			picked++;

			if (shown < ShowLimit)
			{
				shown++;
				matched.Append(XyW2Engine.FormulaText(f, f.Terms, f.Const)).Append('\n')
					.Append("    总对:").Append(data.TotalRight)
					.Append(" 总错:").Append(data.TotalError)
					.Append(" 准确率:").Append(data.PercentRight).Append('%')
					.Append(" 历史最多连对:").Append(data.MaxLianRight)
					.Append(" 历史最多连错:").Append(data.MaxLianError)
					.Append(" 最后连对:").Append(data.CurLianRight)
					.Append(" 最后连错:").Append(data.CurLianError)
					.Append('\n');
			}
		}

		// HebinXyDuoleixingTongji 42832-42875：有数据的类的个数决定结果类
		int outCls = cls;
		Dictionary<int, int> dist = new Dictionary<int, int>();
		{
			List<int> types = new List<int>();
			foreach (KeyValuePair<int, Dictionary<int, int>> kv in byType)
			{
				if (kv.Value != null && kv.Value.Count > 0) types.Add(kv.Key);
			}
			types.Sort();
			if (types.Count == 1)
			{
				outCls = types[0];
				foreach (KeyValuePair<int, int> kv in byType[outCls]) dist[kv.Key] = kv.Value;
			}
			else if (types.Count > 1)
			{
				// 42841-42858：混合结果 → 每类先折成号码（XyModeDataToStandNo）再按号码相加，类 = 0
				outCls = 0;
				for (int ni = 1; ni <= 49; ni++)
				{
					int cnt = 0;
					for (int ti = 0; ti < types.Count; ti++)
					{
						int t = types[ti];
						int vv = XyClassValue.Of(t, ni, year);
						int c;
						if (vv >= 1 && byType[t].TryGetValue(vv, out c)) cnt += c;
					}
					if (cnt > 0) dist[ni] = cnt;
				}
			}
		}

		// 源码收尾：%s公式挑选结果(公式%d条,挑选了%d条)
		if (XyEnvFlag.On("QFAPP_DIAG"))
		{
			try
			{
				StringBuilder dd = new StringBuilder("[pick] 公式=" + list.Count + " 挑选=" + picked
					+ " 出类=" + outCls + " 期数=" + totalTerms + " dist=");
				foreach (KeyValuePair<int, int> kv in dist) dd.Append(kv.Key).Append(':').Append(kv.Value).Append(' ');
				Console.Error.WriteLine(dd.ToString());
			}
			catch
			{
			}
		}
		sb.Append(XyW2Engine.PeriodText(rows[end])).Append("公式挑选结果(公式").Append(list.Count)
		  .Append("条,挑选了").Append(picked).Append("条):\n");
		if (picked == 0) sb.Append("没有符合条件的公式。\n");
		else
		{
			sb.Append(matched);
			if (picked > shown) sb.Append("……还有 ").Append(picked - shown).Append(" 条未列出\n");
			AppendDist(sb, dist, outCls, year, 0);
		}
		// 42874：结果类由合并结果决定，交回步骤层当解析提示
		LastResultClass = outCls;
		return sb.ToString();
	}

	/// <summary>
	/// GetXy2GongshiZuheData(54655)：逐期对错序列 → 7 项统计。
	/// 定义严格按源码规格表第三十三～四十一节：
	///   总对/总错 = 验证期内命中/不命中次数（两者之和 = 期数）；
	///   历史最多连对 = 最后一次不命中**之前**最长的连续命中（末尾那段不算）；
	///   历史最多连错 = 最后一次命中**之前**最长的连续不命中（末尾那段不算）；
	///   最后连对/最后连错 = 从最后一期往前数，遇到相反结果就停；
	///   准确率 = 命中数 * 100 / 期数（整数百分比，50 而不是 0.5）。
	/// </summary>
	private static ZuheData FromHits(List<bool> hits)
	{
		ZuheData d = new ZuheData();
		if (hits == null || hits.Count == 0) return d;

		int n = hits.Count;
		int lastMiss = -1;
		int lastHit = -1;
		for (int i = 0; i < n; i++)
		{
			if (hits[i]) { d.TotalRight++; lastHit = i; }
			else { d.TotalError++; lastMiss = i; }
		}
		if (n > 0) d.PercentRight = d.TotalRight * 100 / n;

		// 历史最多连对：只看最后一次不命中之前的一段 [0, lastMiss)
		int run = 0;
		int limit = lastMiss >= 0 ? lastMiss : 0;
		for (int i = 0; i < limit; i++)
		{
			if (hits[i])
			{
				run++;
				if (run > d.MaxLianRight) d.MaxLianRight = run;
			}
			else
			{
				run = 0;
			}
		}

		// 历史最多连错：只看最后一次命中之前的一段 [0, lastHit)
		run = 0;
		limit = lastHit >= 0 ? lastHit : 0;
		for (int i = 0; i < limit; i++)
		{
			if (!hits[i])
			{
				run++;
				if (run > d.MaxLianError) d.MaxLianError = run;
			}
			else
			{
				run = 0;
			}
		}

		// 最后连对 / 最后连错：从末尾往前数
		for (int i = n - 1; i >= 0 && hits[i]; i--) d.CurLianRight++;
		for (int i = n - 1; i >= 0 && !hits[i]; i--) d.CurLianError++;
		return d;
	}

	/// <summary>
	/// 批量口径的「本期结果值」：各项属性值 + 常数，按所选计算方式折算（与 XyW2Engine.Run 完全同一套）：
	///   逍遥  Σ % 模数（&lt;=0 补模数）
	///   球模  Σ % 49 得号码，再取该号码在本类下的属性值
	///   区域  逍遥的基点 ± 左右界（按模数环绕），返回区域内全部取值
	/// </summary>
	private static List<int> PredictedValues(FormulaParser.Formula f, List<XyVerify.Row> rows, int end,
		int cls, XyVerify.Mode mode, int left, int right)
	{
		List<int> list = new List<int>();
		if (f == null || rows == null || end < 0 || end >= rows.Count) return list;
		if (cls < 0 || cls >= XyClassValue.TotalCount) return list;
		int mog = XyClassValue.ModOf(cls);
		if (mog <= 0) return list;
		XyVerify.Row row = rows[end];
		if (row == null) return list;
		int[] items = f.Terms == null ? new int[0] : f.Terms;
		int mdMonth, mdDay;
		XyVerify.ResolveMonthDay(row, out mdMonth, out mdDay);
		int[] attrs = MxyEngine.Attributes(row.Balls, f.SizeOrder, row.Period, 0, row.Year, mdMonth, mdDay);
		int result = f.Const;
		for (int i = 0; i < items.Length; i++)
		{
			int item = items[i];
			if (item < 0 || item >= MxyEngine.Names.Length) continue;
			result += attrs[item];
		}
		if (mode == XyVerify.Mode.Qiumo)
		{
			result %= 49;
			if (result <= 0) result += 49;
			int yearNext = (end + 1 < rows.Count && rows[end + 1] != null) ? rows[end + 1].Year : row.Year;
			int mapped = XyClassValue.Of(cls, result, yearNext);
			if (mapped > 0) result = mapped;
			list.Add(result);
			return list;
		}
		result %= mog;
		if (result <= 0) result += mog;
		if (mode != XyVerify.Mode.Dingwei)
		{
			list.Add(result);
			return list;
		}
		int zuo = Math.Max(0, left);
		int you = Math.Max(0, right);
		// 和 XyW2Engine.Run 一样先把左右界收缩到 左+右+1 < 模数
		while (zuo + you + 1 >= mog)
		{
			if (you > 0) you--;
			else zuo--;
			if (zuo < 0 && you <= 0) break;
		}
		if (zuo < 0) zuo = 0;
		for (int k = result - zuo; k <= result + you; k++)
		{
			int v = k;
			if (v < 1) v += mog;
			else if (v > mog) v -= mog;
			if (v >= 1 && v <= mog && !list.Contains(v)) list.Add(v);
		}
		return list;
	}

	/// <summary>
	/// 把挑选结果写成「〖N次〗:值,…」统计块（ShowXyTongjiShuju 37570 的格式）。
	/// 方案执行时 XyFanText.Parse / ZhuFromTongji 靠这段拿到本步骤的结构化结果，
	/// 这样「公式挑选」的输出可以直接成为方案结果；纯文本输出保持原样。
	/// </summary>
	private static void AppendDist(StringBuilder sb, Dictionary<int, int> dist, int cls, int year, int otherCls)
	{
		if (dist == null || dist.Count == 0)
		{
			if (otherCls > 0)
				sb.Append("（另有 ").Append(otherCls).Append(" 条公式的公式类与步骤属性不一致，未计入结果值统计）\n");
			return;
		}

		List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>(dist);
		list.Sort(delegate (KeyValuePair<int, int> a, KeyValuePair<int, int> b)
		{
			if (a.Value != b.Value) return b.Value - a.Value;   // 次数多的在前
			return a.Key - b.Key;                               // 同次数按取值升序
		});

		sb.Append("本期结果值统计(挑选出的公式按本期结果值汇总,供方案结果使用):\n");
		int i = 0;
		while (i < list.Count)
		{
			int times = list[i].Value;
			int start = i;
			StringBuilder line = new StringBuilder();
			line.Append('〖').Append(times).Append("次〗:");
			while (i < list.Count && list[i].Value == times)
			{
				line.Append(W1Kit.ValueName(cls, list[i].Key, year)).Append(',');
				i++;
			}
			line.Append('(').Append(i - start).Append("码)");
			sb.Append(line).Append('\n');
		}
		if (otherCls > 0)
			sb.Append("（另有 ").Append(otherCls).Append(" 条公式的公式类与步骤属性不一致，未计入结果值统计）\n");
	}

	private static int ValueOf(ZuheData d, int type)
	{
		switch (type)
		{
			case 1: return d.TotalRight;
			case 2: return d.TotalError;
			case 3: return d.MaxLianRight;
			case 4: return d.MaxLianError;
			case 5: return d.CurLianRight;
			case 6: return d.CurLianError;
			case 7: return d.PercentRight;
			default: return 0;
		}
	}

	/// <summary>6 种判断模式：= &gt; &lt; &lt;&gt; &gt;= &lt;=。</summary>
	private static bool Compare(int a, int mode, int b)
	{
		switch (mode)
		{
			case 1: return a == b;
			case 2: return a > b;
			case 3: return a < b;
			case 4: return a != b;
			case 5: return a >= b;
			case 6: return a <= b;
			default: return false;
		}
	}

	private static string OpText(int mode)
	{
		switch (mode)
		{
			case 1: return "=";
			case 2: return ">";
			case 3: return "<";
			case 4: return "<>";
			case 5: return ">=";
			case 6: return "<=";
			default: return "?";
		}
	}

	/// <summary>
	/// 解析条件文本。失败时返回 null 并给出具体原因（err），调用方直接报错。
	/// 规则：换行/分号 = 或；「且」优先于「或」；支持括号；未知条件名/缺数字/多连接词都算失败。
	/// </summary>
	private static Node ParseConditions(string text, out string err)
	{
		err = "";
		if (text == null) { err = "条件为空"; return null; }

		string s = text.Replace("\uFEFF", "").Replace("\r\n", "\n").Replace('\r', '\n');
		s = s.Replace('（', '(').Replace('）', ')')
		     .Replace("≥", ">=").Replace("≤", "<=").Replace("≠", "<>")
		     .Replace("＝", "=").Replace("＞", ">").Replace("＜", "<")
		     .Replace('；', ';')
		     .Replace('，', ' ').Replace(',', ' ');

		string[] clauses = s.Split(new[] { '\n', ';' }, StringSplitOptions.None);
		List<Node> ors = new List<Node>();
		for (int i = 0; i < clauses.Length; i++)
		{
			string clause = clauses[i].Trim();
			if (clause.Length == 0) continue;
			CondParser cp = new CondParser(clause);
			Node n = cp.ParseExpr();
			if (n == null)
			{
				err = cp.Error.Length > 0 ? cp.Error : "条件文本不完整";
				return null;
			}
			string tail = cp.CheckEnd();
			if (tail.Length > 0)
			{
				err = tail;
				return null;
			}
			ors.Add(n);
		}
		if (ors.Count == 0) { err = "没有有效的条件"; return null; }
		if (ors.Count == 1) return ors[0];
		OrNode root = new OrNode();
		root.Kids = ors;
		return root;
	}

	/// <summary>条件文本的递归下降解析器（只在 clauses 内工作）。</summary>
	private sealed class CondParser
	{
		private readonly string s;
		private int p;
		public string Error = "";

		public CondParser(string text) { s = text == null ? "" : text; }

		private bool End { get { return p >= s.Length; } }
		private char Cur { get { return p < s.Length ? s[p] : '\0'; } }

		private void SkipSpace()
		{
			while (p < s.Length && char.IsWhiteSpace(s[p])) p++;
		}

		private bool MatchWord(string w)
		{
			int n = w.Length;
			if (p + n > s.Length) return false;
			if (string.Compare(s, p, w, 0, n, StringComparison.OrdinalIgnoreCase) != 0) return false;
			if (p > 0 && char.IsLetter(s[p - 1])) return false;
			if (p + n < s.Length && char.IsLetter(s[p + n])) return false;
			p += n;
			return true;
		}

		private bool EatAnd()
		{
			SkipSpace();
			if (Cur == '且') { p++; return true; }
			int save = p;
			if (MatchWord("AND")) return true;
			p = save;
			return false;
		}

		private bool EatOr()
		{
			SkipSpace();
			if (Cur == '或') { p++; return true; }
			int save = p;
			if (MatchWord("OR")) return true;
			p = save;
			return false;
		}

		public Node ParseExpr()
		{
			Node first = ParseTerm();
			if (first == null) return null;
			List<Node> kids = new List<Node>();
			kids.Add(first);
			while (true)
			{
				int save = p;
				if (!EatOr()) { p = save; break; }
				Node next = ParseTerm();
				if (next == null)
				{
					if (Error.Length == 0) Error = "「或」后面缺少条件";
					return null;
				}
				kids.Add(next);
			}
			if (kids.Count == 1) return first;
			OrNode node = new OrNode();
			node.Kids = kids;
			return node;
		}

		private Node ParseTerm()
		{
			Node first = ParseFactor();
			if (first == null) return null;
			List<Node> kids = new List<Node>();
			kids.Add(first);
			while (true)
			{
				int save = p;
				if (!EatAnd()) { p = save; break; }
				Node next = ParseFactor();
				if (next == null)
				{
					if (Error.Length == 0) Error = "「且」后面缺少条件";
					return null;
				}
				kids.Add(next);
			}
			if (kids.Count == 1) return first;
			AndNode node = new AndNode();
			node.Kids = kids;
			return node;
		}

		private Node ParseFactor()
		{
			SkipSpace();
			if (End)
			{
				if (Error.Length == 0) Error = "条件文本不完整（缺少条件）";
				return null;
			}
			if (Cur == '(')
			{
				p++;
				Node n = ParseExpr();
				if (n == null) return null;
				SkipSpace();
				if (Cur != ')')
				{
					Error = "括号没有闭合";
					return null;
				}
				p++;
				return n;
			}
			if (Cur == ')')
			{
				Error = "多了一个右括号";
				return null;
			}
			return ParseAtom();
		}

		private Node ParseAtom()
		{
			int start = p;
			while (p < s.Length)
			{
				char ch = s[p];
				if (ch == ' ' || ch == '\t' || ch == '(' || ch == ')' ||
					ch == '=' || ch == '>' || ch == '<' || ch == '!' ||
					ch == '且' || ch == '或') break;
				p++;
			}
			string name = s.Substring(start, p - start).Trim();
			if (name.Length == 0)
			{
				Error = "缺少条件名";
				return null;
			}
			SkipSpace();

			string op = "";
			if (!End)
			{
				char opch = Cur;
				if (opch == '>' || opch == '<')
				{
					if (p + 1 < s.Length && s[p + 1] == '=')
					{
						op = opch == '>' ? ">=" : "<=";
						p += 2;
					}
					else if (opch == '<' && p + 1 < s.Length && s[p + 1] == '>')
					{
						op = "<>";
						p += 2;
					}
					else
					{
						op = opch.ToString();
						p++;
					}
				}
				else if (opch == '=')
				{
					op = "=";
					p++;
					if (!End && Cur == '=') p++;    // 允许 ==
				}
				else if (opch == '!')
				{
					if (p + 1 < s.Length && s[p + 1] == '=')
					{
						op = "<>";
						p += 2;
					}
					else
					{
						Error = "不认识的比较符「!」";
						return null;
					}
				}
			}
			if (op.Length == 0)
			{
				// 兼容「总对 5」这种省略比较符的写法：默认等于
				op = "=";
			}
			SkipSpace();

			int numStart = p;
			if (!End && (Cur == '+' || Cur == '-')) p++;
			int digits = 0;
			while (!End && s[p] >= '0' && s[p] <= '9') { p++; digits++; }
			if (digits == 0)
			{
				Error = "「" + name + "」后面缺少判断数据（数字）";
				return null;
			}
			string numText = s.Substring(numStart, p - numStart);
			// 教程里常写「>=2次」「>=70%」，单位后缀不影响数值
			if (!End && (Cur == '次' || Cur == '期' || Cur == '%')) p++;

			SkipSpace();
			if (!End)
			{
				char endch = Cur;
				bool ok = endch == ')' || endch == '且' || endch == '或';
				if (!ok)
				{
					Error = "「" + name + op + numText + "」后面有多余内容「" + Tail() + "」";
					return null;
				}
			}

			int type = TypeOf(name);
			if (type == 0)
			{
				Error = "不认识的条件名「" + name + "」";
				return null;
			}
			int cmp = CompareOf(op);
			if (cmp == 0)
			{
				Error = "不认识的比较符「" + op + "」";
				return null;
			}
			int data;
			if (!int.TryParse(numText, out data))
			{
				Error = "数值「" + numText + "」不是整数";
				return null;
			}

			Cond c = new Cond();
			c.Type = type;
			c.Compare = cmp;
			c.Data = data;
			AtomNode atom = new AtomNode();
			atom.C = c;
			return atom;
		}

		private string Tail()
		{
			string t = p < s.Length ? s.Substring(p) : "";
			t = t.Trim();
			return t.Length > 20 ? t.Substring(0, 20) + "…" : t;
		}

		/// <summary>解析结束后必须整段吃完；否则给出明确原因。</summary>
		public string CheckEnd()
		{
			SkipSpace();
			if (p >= s.Length) return "";
			if (s[p] == ')') return "多了一个右括号";
			return "条件末尾有多余内容「" + Tail() + "」";
		}
	}

	private static int TypeOf(string name)
	{
		string s = (name == null ? "" : name).Trim();
		switch (s)
		{
			case "总对": case "总中": case "总命中": case "总对期数": case "总对数": case "命中次数": case "总命中数":
				return 1;
			case "总错": case "总不中": case "总错期数": case "总错数": case "不中次数": case "未中次数":
				return 2;
			case "历史最多连对": case "最久连中": case "最久连对": case "历史最多连中": case "最多连对": case "历史连对":
				return 3;
			case "历史最多连错": case "最久连不中": case "最久连错": case "历史最多连不中": case "最多连错": case "历史连错":
				return 4;
			case "最后连对": case "当前连对": case "最后连中": case "当前连中": case "最后连对数":
				return 5;
			case "最后连错": case "当前连错": case "最后连不中": case "当前连不中": case "最后连错数":
				return 6;
			case "准确率": case "命中率": case "正确率": case "准确度":
				return 7;
			default:
				return 0;
		}
	}

	private static int CompareOf(string op)
	{
		switch ((op == null ? "" : op).Trim())
		{
			case "=": case "==": return 1;
			case ">": return 2;
			case "<": return 3;
			case "<>": case "!=": case "≠": return 4;
			case ">=": case "≥": return 5;
			case "<=": case "≤": return 6;
			default: return 0;
		}
	}
}

/// <summary>
/// MakeXy2GongshiBianyi(34748)：公式变异。
/// 参数A = 变化的参数项个数（源码 m_nNiuniuCanshuA），
/// 参数B = 1 时同时变常数（源码 m_nNiuniuCanshuB → nYouNumberBianyi）。
///
/// 源码要点（逐条对应）：
///   nMaxGongshiWei = m_nCount;  nMinGongshiWei = nMax - ParamA;  nMax--;
///   if(nMin &lt; 1) nMin = 1;        ← 第 0 项永远不参与变异
///   起始值：m_nItem[nMin..nMax] = 0,1,2,…（从 nMin 开始递增）
///   上界  ：m_nItem[nMax..nMin] = 参数总数, 参数总数-1, …
///   常数  ：变时 0..模数-1 轮换，进位后参数项才进一
///   进位后再做一次「严格递增」修补：if(item[k] &lt;= item[k-1]) item[k] = item[k-1]+1
/// </summary>
internal static class XyW2Variant
{
	/// <summary>单个公式最多输出多少条（源码不设上限，这里防止界面被几十万行拖死）。</summary>
	public const int MaxLinesPerFormula = 20000;

	/// <summary>一次调用最多输出多少条。</summary>
	public const int MaxLinesTotal = 60000;

	public static string Run(XyFuncContext ctx)
	{
		if (ctx == null) return XyFuncStatus.Fail("公式变异：上下文为空。");
		StringBuilder sb = new StringBuilder();

		int paramA = ctx.ParamA;
		if (paramA < 1) paramA = 1;
		bool numberBianyi = ctx.ParamB != 0;

		int bad;
		List<FormulaParser.Formula> bases = XyW2Batch.ParseFormulas(ctx, out bad);
		int totalCanshu = MxyEngine.Count;

		sb.Append("公式变异:参数项数 A=").Append(paramA)
		  .Append(",常数变化 ").Append(numberBianyi ? "开" : "关")
		  .Append(",参数总数=").Append(totalCanshu);
		if (bad > 0) sb.Append(",跳过").Append(bad).Append("行");
		sb.Append('\n').Append('\n');

		if (bases.Count == 0)
		{
			sb.Append("输入框里没有可解析的公式，没有可变异的对象。\n");
			return sb.ToString();
		}

		int totalOut = 0;
		foreach (FormulaParser.Formula f in bases)
		{
			int[] items = f.Terms == null ? new int[0] : f.Terms;
			int count = items.Length;
			if (count <= 1)
			{
				sb.Append(XyW2Engine.FormulaText(f, items, f.Const))
				  .Append("：只有 ").Append(count).Append(" 项，没有可变异的位置（源码同）。\n");
				continue;
			}

			int nMin = count - paramA;
			if (nMin < 1) nMin = 1;
			int nMax = count - 1;
			if (nMax < nMin)
			{
				sb.Append(XyW2Engine.FormulaText(f, items, f.Const)).Append("：项数不足，无法变异。\n");
				continue;
			}

			int mod = f.Mod > 0 ? f.Mod : 49;
			int[] cur = new int[count];
			int[] high = new int[count];
			Array.Copy(items, cur, count);
			Array.Copy(items, high, count);
			for (int k = nMin; k <= nMax; k++)
			{
				cur[k] = k - nMin;                       // 起始 0,1,2,…
				high[k] = totalCanshu - (nMax - k);      // 上界（nMax 处 = 参数总数）
			}
			int number = numberBianyi ? 0 : f.Const;     // 源码：变常数时 m_nNumber = 0

			int emitted = 0;
			bool finish = false;
			while (!finish)
			{
				if (totalOut >= MaxLinesTotal || emitted >= MaxLinesPerFormula) break;
				bool okItems = true;
				for (int k = 0; k < count; k++)
				{
					if (cur[k] < 0 || cur[k] >= totalCanshu) { okItems = false; break; }
				}
				if (okItems)
				{
					sb.Append(XyW2Engine.FormulaText(f, cur, number)).Append('\n');
					emitted++;
					totalOut++;
				}

				// 增 1，并判断是否结束（源码 nTiaozhengCanshu / nJinwei）
				int jinwei;
				int tiaozheng = 0;
				if (numberBianyi)
				{
					number++;
					if (number >= mod) { number = 0; jinwei = 1; }
					else jinwei = 0;
				}
				else
				{
					jinwei = 1;
				}

				if (jinwei != 0)
				{
					for (int k = nMax; k >= nMin; k--)
					{
						cur[k]++;
						if (cur[k] < high[k]) { jinwei = 0; break; }
						cur[k] = 0;
						tiaozheng = 1;
					}
					if (jinwei != 0) finish = true;
					else if (tiaozheng != 0)
					{
						for (int k = nMin + 1; k <= nMax; k++)
						{
							if (cur[k] <= cur[k - 1]) cur[k] = cur[k - 1] + 1;
						}
					}
				}
			}

			// 源码：公式变异:找到了[%s]的%d个变异公式.
			sb.Append("公式变异:找到了[").Append(XyW2Engine.FormulaText(f, items, f.Const)).Append("]的")
			  .Append(emitted).Append("个变异公式.");
			if (emitted >= MaxLinesPerFormula) sb.Append("（单条上限 ").Append(MaxLinesPerFormula).Append(" 条，已截断）");
			sb.Append('\n').Append('\n');
		}
		sb.Append("公式变异合计输出 ").Append(totalOut).Append(" 条。\n");
		return sb.ToString();
	}
}

// ============================== 注册的 5 个功能 ==============================

/// <summary>批量验证（逍遥方式）—— MakeXy2PlYangzheng 26364。</summary>
public sealed class XyFuncBatchVerify : IXyFunc
{
	public string Name { get { return "批量验证"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW2Batch.Run(ctx, XyVerify.Mode.Xiaoyao);
	}
}

/// <summary>球模批量验证 —— MakeXy2PlYangzhengM49 26456。</summary>
public sealed class XyFuncBatchVerifyQiumo : IXyFunc
{
	public string Name { get { return "球模批量验证"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW2Batch.Run(ctx, XyVerify.Mode.Qiumo);
	}
}

/// <summary>定位批量验证（区域）—— MakeXy2PlYangzhengDawei 26544。</summary>
public sealed class XyFuncBatchVerifyDingwei : IXyFunc
{
	public string Name { get { return "定位批量验证"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW2Batch.Run(ctx, XyVerify.Mode.Dingwei);
	}
}

/// <summary>公式挑选(1) —— MakeXy2GongshiZuheTiaoxuan 54447。</summary>
public sealed class XyFuncPickFormulas : IXyFunc
{
	public string Name { get { return "公式挑选"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW2Pick.Run(ctx, XyVerify.Mode.Xiaoyao);
	}
}

/// <summary>球模公式挑选(1) —— 动作码 2016（原来落到「公式挑选」，按逍遥口径算）。</summary>
public sealed class XyFuncPickFormulasM49 : IXyFunc
{
	public string Name { get { return "球模公式挑选"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW2Pick.Run(ctx, XyVerify.Mode.Qiumo);
	}
}

/// <summary>区域公式挑选(1) —— 动作码 2017（左右界取窗口2 设置 [53]/[33]）。</summary>
public sealed class XyFuncPickFormulasDawei : IXyFunc
{
	public string Name { get { return "区域公式挑选"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW2Pick.Run(ctx, XyVerify.Mode.Dingwei);
	}
}

/// <summary>公式变异(2) —— MakeXy2GongshiBianyi 34748。</summary>
public sealed class XyFuncVariantFormulas : IXyFunc
{
	public string Name { get { return "公式变异"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW2Variant.Run(ctx);
	}
}