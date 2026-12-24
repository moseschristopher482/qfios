using System;
using System.Collections.Generic;

namespace QFApp.Services;

/// <summary>
/// FALS 编号的统一口径（全工程只此一处定义，别再各写各的）。
///
/// 源码依据（BaseData.cpp）：
///   GetFmNianQiText(8900)  —— 参数是「期次位置」nPosScroll，返回该位置的年期文本；
///   [FALS%04d] 的每一处（21617/30912/34647/37466/43776/45471/45930/54007/58529…）
///   都**和期次文本用同一个变量**：GetFmNianQiText(nPosScroll) 与 nPosScroll 一起写。
///   也就是说 FALS 后面那 4 位，不是期号，是「这一行期号在开奖表里的位置」。
///   原版开奖数组 m_Tx50DataDA1 比记录数多一格（第一格是表头/占位，BaseData.cpp
///   61305-61307 SetSize(nMaxRow+1)），所以原版的「位置」= 记录下标 + 1 = 下一期下标。
///
/// 原版实测（scripts/步骤 抓包）：steps334 步骤05 七块 FALS1421..1427 对应 2026年326..332期，
/// steps334 步骤08 分组提取 `2026年第334期[FALS1429]` —— FALS 与同一行的期号严格一一对应。
///
/// 本版 Rows 是 0 基的已开期数组，所以：
///   FALS = 该块写的**目标期**下标 = 基准行下标 + 1
///   基准 2026-343（最后一行，下标 1438）→ 目标 2026-344 → FALS1439。
///   读回时：基准行 = FALS - 1。
///
/// 为什么要 +1：逍遥的「期次框」显示的是要算的那一期（目标期），基准 = 它的上一期；
/// 而计算只用已开出的数据。块头写目标期，FALS 就写目标期的位置，两者永远同一期。
/// </summary>
public static class XyFal
{
	/// <summary>基准行下标 → FALS 编号（= 目标期下标 = 基准行 + 1）。</summary>
	public static int OfBase(int baseRow)
	{
		return baseRow + 1;
	}

	/// <summary>基准行下标 → 「[FALS1439]」。</summary>
	public static string Tag(int baseRow)
	{
		return "[FALS" + OfBase(baseRow).ToString("0000") + "]";
	}

	/// <summary>基准行下标 → 「---------------[FALS1439]---------------」（方案结果块分隔行）。</summary>
	public static string Sep(int baseRow)
	{
		return "---------------[FALS" + OfBase(baseRow).ToString("0000") + "]---------------";
	}

	/// <summary>FALS 编号 → 基准行下标（读回结果文本时用）。</summary>
	public static int BaseOf(int fal)
	{
		return fal - 1;
	}

	/// <summary>FALS 编号 → 该块写的目标期下标。</summary>
	public static int TargetOf(int fal)
	{
		return fal;
	}

	/// <summary>
	/// 目标期文本「2026年344期」：基准行下标 + 1 那一期；基准行是最后一行时
	/// 用「最后一期 +1」（跨年 999 → 次年 001，同 W1Kit.NextQiText / 原版占位行）。
	/// </summary>
	public static string TargetQi(List<XyVerify.Row> rows, int baseRow)
	{
		if (rows == null || rows.Count == 0 || baseRow < 0) return "";
		if (baseRow + 1 < rows.Count)
		{
			XyVerify.Row r = rows[baseRow + 1];
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsBingo)
				return r.Period + "期";
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsCc6)
				return r.Period + "期";
			if (r.Period > 999)
			{
				// 澳门5分六合彩：官网期号 = 年(4)+月日(4)+场次(4)，如 202612230006
				int md0 = r.Period / 1000;
				return r.Year.ToString("0000") + (md0 / 100).ToString("00") + (md0 % 100).ToString("00")
					+ (r.Period % 1000).ToString("0000") + "期";
			}
			return r.Year + "年" + r.Period.ToString("000") + "期";
		}
		XyVerify.Row last = rows[baseRow];
		int year = last.Year;
		if (DrawRepo.Cur != null && DrawRepo.Cur.IsBingo)
			return (last.Period + 1) + "期";
		if (DrawRepo.Cur != null && DrawRepo.Cur.IsCc6)
		{
			DateTime dt;
			if (DateTime.TryParse(last.Date ?? "", out dt)) return dt.AddDays(1).ToString("yyyyMMdd") + "期";
			return (last.Period + 1) + "期";
		}
		if (last.Period > 999)
		{
			// CC澳5（5分钟一期）：期号 = 月日(4位)+场次(3位)，一天 288 场；288 后进次日第 1 场
			int md = last.Period / 1000;
			int sub = last.Period % 1000 + 1;
			int mo = md / 100;
			int dd = md % 100;
			if (sub > 288)
			{
				sub = 1;
				DateTime dt;
				if (!DateTime.TryParse(last.Date ?? "", out dt))
					dt = new DateTime(year, Math.Max(1, Math.Min(12, mo)), Math.Max(1, Math.Min(28, dd)));
				dt = dt.AddDays(1);
				year = dt.Year; mo = dt.Month; dd = dt.Day;
			}
			int np = (mo * 100 + dd) * 1000 + sub;
			return year.ToString("0000") + mo.ToString("00") + dd.ToString("00") + sub.ToString("0000") + "期";
		}
		int period = last.Period + 1;
		if (period > 999) { period = 1; year++; }
		return year + "年" + period.ToString("000") + "期";
	}

	/// <summary>同上，带「第」字：「2026年第344期」（窗口5/6/7 的块头写法）。</summary>
	public static string TargetQiB(List<XyVerify.Row> rows, int baseRow)
	{
		string s = TargetQi(rows, baseRow);
		int p = s.IndexOf('年');
		if (p < 0) return s;
		return s.Substring(0, p + 1) + "第" + s.Substring(p + 1);
	}
}
