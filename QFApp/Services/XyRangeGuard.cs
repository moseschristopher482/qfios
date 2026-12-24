using System;
using System.Collections.Generic;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 开奖数据的「按年份」索引：每一年单独一张 (期号 → 行下标) 表。
/// 期号每年从 001 重新开始，跨年不连续（2025-342 后面是 2026-001，不是 2025-343），
/// 所以绝不能拿期号在整张表里找 —— 必须先用年份定到那一年，再在该年里找期号。
/// </summary>
internal sealed class XyYearIndex
{
	/// <summary>年份 → (期号 → 行下标)，同年同期的重复行取最新那一条。</summary>
	public readonly SortedDictionary<int, SortedDictionary<int, int>> ByYear =
		new SortedDictionary<int, SortedDictionary<int, int>>();

	/// <summary>数据里出现过的年份，从小到大。</summary>
	public readonly List<int> Years = new List<int>();

	/// <summary>最新一期的年份（没传 year 时的默认年份）。</summary>
	public int LatestYear;

	/// <summary>最新一期在 rows 里的下标。</summary>
	public int LatestIndex = -1;

	public static XyYearIndex Build(List<XyVerify.Row> rows)
	{
		XyYearIndex idx = new XyYearIndex();
		if (rows == null) return idx;
		for (int i = 0; i < rows.Count; i++)
		{
			XyVerify.Row r = rows[i];
			if (r == null || r.Year <= 0 || r.Period <= 0) continue;
			SortedDictionary<int, int> map;
			if (!idx.ByYear.TryGetValue(r.Year, out map))
			{
				map = new SortedDictionary<int, int>();
				idx.ByYear[r.Year] = map;
				idx.Years.Add(r.Year);
			}
			map[r.Period] = i;            // 同年同期重复：留最新一条
			idx.LatestYear = r.Year;
			idx.LatestIndex = i;
		}
		idx.Years.Sort();
		return idx;
	}

	/// <summary>在「指定年份」里找期号。年份必须给对，不做跨年回退。</summary>
	public bool TryFind(int year, int period, out int index)
	{
		index = -1;
		SortedDictionary<int, int> map;
		if (year <= 0 || period <= 0 || !ByYear.TryGetValue(year, out map)) return false;
		return map.TryGetValue(period, out index);
	}

	/// <summary>
	/// 从基准期往前数 take 期时，实际会用到哪些年份：返回 "2026 年 342 期" 或
	/// "2025 年 60 期 + 2026 年 5 期"（按由新到旧）。这就是「跨年累计」的算法：
	/// 本年期数不够就接着数上一年最后一期，而不是只在本年内数。
	/// </summary>
	public string BackText(List<XyVerify.Row> rows, int endIndex, int take)
	{
		if (rows == null || endIndex < 0 || take <= 0) return "";
		int from = Math.Max(0, endIndex - take + 1);
		List<int> years = new List<int>();
		List<int> counts = new List<int>();
		for (int i = endIndex; i >= from; i--)
		{
			XyVerify.Row r = rows[i];
			int y = r == null ? 0 : r.Year;
			if (years.Count == 0 || years[years.Count - 1] != y)
			{
				years.Add(y);
				counts.Add(0);
			}
			counts[counts.Count - 1]++;
		}
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < years.Count; i++)
		{
			if (i > 0) sb.Append(" + ");
			sb.Append(years[i]).Append(" 年 ").Append(counts[i]).Append(" 期");
		}
		return sb.ToString();
	}
}

/// <summary>
/// 基准期 + 往前期数的严格校验（防止「期号相同、年份不同」再拿错数据算）。
///
/// 背景（真实事故）：<c>新澳-最新.txt</c> 里 2025 和 2026 都有第 342 期
/// （2025-12-08 与 2026-12-08）。旧逻辑只按期号匹配，算 2026-342 时落到了
/// 2025-342，所有对比数字全错。
///
/// 规则（与逍遥一致，范围不对就直说，不给结果）：
///   1. 期号按年组织：先定年份，再在该年里找期号；找不到直接报
///      「期次或范围设置无效,不能计算.」，绝不回退到别的年份。
///   2. 往前期数跨年累计：从基准期往前数 need 期，本年期数不够就接着数上一年最后一期；
///      仍然不够就报「期次或范围设置无效,不能计算.」并不进入计算。
///   3. need = 各项「会往回读多少期」的最大值（只要真正用到的期数，放开到最小）：
///        · 期数 N（命令行 --periods / 界面「期数」）
///        · 各级「连对/连错」期数合计（窗口1 级别阈值 [41..52]，按级别实际用到的段求和）
///        · 历史分析期数（窗口1 [12]）
///        · 各窗口验证/批量/分析/统计期数（窗口2 [37]、窗口3 [9]、窗口4 [12]、窗口6 [12]）
///        · 排除相同公式期数（窗口1 [5]）、方案后期分析期数等提取条件里用到的期数
///      注意：「基准期在本年的期号」（例如 342）只是年份定位，**不算** need ——
///      只拿最近几十期数据也能算，只要够 need 期就行。
///   4. 每次运行往 stderr 打一行固定格式，便于和逍遥对拍：
///        [base] 2026-342 FALS1437 本年已开 342 期 need=10 数据范围 2023-001..2026-342 往前可用 1438 期
/// </summary>
internal static class XyRangeGuard
{
	/// <summary>找不到期次 / 范围不够时，报错的第一行（逍遥原文，逗号半角、句尾句点，逐字一致）。</summary>
	public const string InvalidLine = "期次或范围设置无效,不能计算.";

	/// <summary>2026-342 这样的一期。</summary>
	public static string Label(XyVerify.Row r)
	{
		if (r == null) return "?";
		return r.Year + "-" + r.Period.ToString("000");
	}

	/// <summary>
	/// 基准期定位：先定年份（year &lt;= 0 时用数据最新一期的年份），再在该年份里找期号。
	/// 找到返回下标，找不到返回 -1（调用方必须报错，不能回退到别的年份）。
	/// </summary>
	public static int FindBase(List<XyVerify.Row> rows, XyYearIndex index, int year, int period, out int usedYear)
	{
		usedYear = 0;
		if (index == null || period <= 0) return -1;
		usedYear = year > 0 ? year : index.LatestYear;
		int idx;
		return index.TryFind(usedYear, period, out idx) ? idx : -1;
	}

	/// <summary>
	/// 算本次运行往前的期数 need，并返回 need 的各个来源（按名称=值列出，便于排障）。
	/// </summary>
	public static int NeedOf(XyFanScheme scheme, List<XyVerify.Row> rows, int endIndex, int terms,
		out string sources)
	{
		Dictionary<string, int> parts = new Dictionary<string, int>(StringComparer.Ordinal);
		int need = 0;
		Action<string, int> add = delegate (string name, int v)
		{
			if (v <= 0) return;
			int old;
			if (parts.TryGetValue(name, out old) && old >= v) return;
			parts[name] = v;
			if (v > need) need = v;
		};

		// 注意：这里不把「基准期在本年的期号」算进来。342 只是年份里的定位，
		// 不是查询深度 —— 数据只留最近几十期、但够 need 期，就应该照常算。
		add("期数N", terms);

		if (scheme != null && scheme.Flat != null && scheme.SetValues != null)
		{
			for (int i = 0; i < scheme.Flat.Count; i++)
			{
				XyFanStep step = scheme.Flat[i];
				if (step == null) continue;
				XyZhu sv = SettingsOf(scheme, step);
				if (sv == null) continue;
				AddWindow(sv, step, add);
			}
		}

		if (need <= 0) need = 1;
		List<string> list = new List<string>();
		foreach (KeyValuePair<string, int> kv in parts) list.Add(kv.Key + "=" + kv.Value);
		list.Sort(StringComparer.Ordinal);
		sources = string.Join("、", list.ToArray());
		return need;
	}

	/// <summary>一个步骤实际用的窗口设置值：与 XyFanStepExec.Settings 的顺序一致。</summary>
	private static XyZhu SettingsOf(XyFanScheme scheme, XyFanStep step)
	{
		if (scheme == null || step == null || scheme.SetValues == null) return null;
		if (step.PosXySetValue > 0 && step.PosXySetValue < scheme.SetValues.Count)
			return scheme.SetValues[step.PosXySetValue];

		// 方案里同一个窗口、排在当前步骤之前、最近的那一次设置
		XyFanStep best = null;
		for (int i = 0; i < scheme.Flat.Count; i++)
		{
			XyFanStep q = scheme.Flat[i];
			if (q == null || q.Index >= step.Index) continue;
			if (q.Window != step.Window) continue;
			if (q.PosXySetValue <= 0 || q.PosXySetValue >= scheme.SetValues.Count) continue;
			if (best == null || q.Index > best.Index) best = q;
		}
		if (best != null) return scheme.SetValues[best.PosXySetValue];

		// 兜底：最后一份属性合法的设置（桌面 ChuliFanganWindowN 也有一份常驻设置）
		for (int i = scheme.SetValues.Count - 1; i >= 1; i--)
		{
			XyZhu s = scheme.SetValues[i];
			if (s != null && s.F != null && XyFanText.ValidClass((int)s.F[3])) return s;
		}
		return null;
	}

	/// <summary>把某一步的窗口设置里「会往回读多少期」的字段都算进去。</summary>
	private static void AddWindow(XyZhu sv, XyFanStep step, Action<string, int> add)
	{
		long[] f = sv.F;
		if (f == null || f.Length < 55) return;
		switch (step.Window)
		{
			case 1:
			{
				// 级别 → 各级连对/连错期数（源码 JudgeXy1DuiCuoModeItemsValid 19767 / W1P.Finish）
				int level = XyFanText.Clamp((int)f[2], 0, 22);
				add("窗口1级别" + level + "连对错期数", LevelTotal(level, f));
				add("窗口1历史分析期数", (int)f[12]);
				if ((int)f[4] != 0) add("窗口1排除相同期数", (int)f[5]);
				break;
			}
			case 2:
			{
				int v = (int)f[37];
				if (v <= 0 && step.WorkType >= 2 && step.WorkType <= 7) v = step.WorkHelp1;
				add("窗口2验证期数", v);
				break;
			}
			case 3:
				add("窗口3批量期数", (int)f[9]);
				break;
			case 4:
				add("窗口4统计期数", (int)f[12]);
				break;
			case 6:
				add("窗口6分析期数", (int)f[12]);
				break;
		}
		// 方案后期处理类：默认方案结果的组合提取(分析%d期) / 同位 %d期
		if (step.Window == 9 && step.WorkHelp1 > 0) add("窗口9分析期数", step.WorkHelp1);
	}

	/// <summary>各级阈值按级别实际用到的那几段求和（与 W1P.Finish 完全一致）。</summary>
	private static int LevelTotal(int level, long[] f)
	{
		int[] thr = new int[13];
		for (int i = 1; i <= 12; i++) thr[i] = (int)f[41 + i - 1];
		int r = thr[1];
		if (level < 5)
		{
			// 一级：只有一级阈值
		}
		else if (level < 16)
		{
			r += thr[2];
			for (int lv = 6; lv <= level; lv++) r += thr[lv - 3];
		}
		else
		{
			r += (level == 18 || level == 19) ? thr[4] : thr[3];
		}
		return r;
	}

	/// <summary>
	/// 校验基准期往前够不够 need 期（跨年累计）。够 → 返回 null；
	/// 不够 → 返回报错文本（第一行固定为 <see cref="InvalidLine"/>）。
	/// </summary>
	public static string Check(XyFanScheme scheme, List<XyVerify.Row> rows, int endIndex, int terms,
		out int need, out string sources)
	{
		need = 0;
		sources = "";
		if (rows == null || rows.Count == 0 || endIndex < 0 || endIndex >= rows.Count) return null;
		need = NeedOf(scheme, rows, endIndex, terms, out sources);
		// 往前数 need 期是「跨年累计」：数据按 (年, 期内) 升序排，从基准行往前连续取 need 行，
		// 本年期数不够就接着从上一年最后一期继续数（不是只在本年内数）。
		// 所以「能不能取满 need 期」等价于 基准下标 - need + 1 >= 0。
		if (endIndex - need + 1 >= 0) return null;
		return ErrorText(rows, endIndex, need, sources);
	}

	/// <summary>
	/// 报错文案：第一行逐字是逍遥原文「期次或范围设置无效,不能计算.」，
	/// 后面写清基准、需要多少期（跨年累计）、实际有多少、差多少。
	/// </summary>
	public static string ErrorText(List<XyVerify.Row> rows, int endIndex, int need, string sources)
	{
		XyYearIndex idx = XyYearIndex.Build(rows);
		int available = endIndex + 1;
		int missing = need - available;
		int year = rows[endIndex] == null ? 0 : rows[endIndex].Year;
		StringBuilder sb = new StringBuilder();
		sb.Append(InvalidLine).Append("\r\n");
		sb.Append("基准 ").Append(Label(rows[endIndex]))
		  .Append(" 需要往前 ").Append(need).Append(" 期开奖记录（跨年累计），当前数据只有 ")
		  .Append(available).Append(" 期（").Append(idx.BackText(rows, endIndex, available)).Append("：")
		  .Append(available > 0 ? Label(rows[0]) + ".." + Label(rows[endIndex]) : "无")
		  .Append("），差 ").Append(missing).Append(" 期。\r\n");
		sb.Append("请补齐开奖记录，或把级别/历史分析期数调小。");
		if (!string.IsNullOrEmpty(sources)) sb.Append("（need 来源：").Append(sources).Append("）");
		return sb.ToString();
	}

	/// <summary>找不到期次时的报错（第一行同样逐字是逍遥原文）。</summary>
	public static string NotFoundText(XyYearIndex index, List<XyVerify.Row> rows, int year, int period)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append(InvalidLine).Append("\r\n");
		sb.Append("开奖库里没有 ").Append(year).Append("-").Append(period.ToString("000")).Append(" 期");
		if (rows != null && rows.Count > 0)
		{
			sb.Append("（现有数据 ").Append(Label(rows[0])).Append("..").Append(Label(rows[rows.Count - 1]))
			  .Append("，共 ").Append(rows.Count).Append(" 期");
			if (index != null && index.Years.Count > 0)
			{
				sb.Append("；按年份组织期次，现有年份 ");
				for (int i = 0; i < index.Years.Count && i < 8; i++)
				{
					if (i > 0) sb.Append('、');
					sb.Append(index.Years[i]);
				}
				if (index.Years.Count > 8) sb.Append("…");
			}
			sb.Append("）");
		}
		return sb.ToString();
	}

	/// <summary>
	/// 往 stderr 打固定格式的基准诊断行（每次运行一行，方便和逍遥对拍）：
	/// <c>[base] 2026-342 FALS1437 本年已开 342 期 need=10 数据范围 2023-001..2026-342 往前可用 1438 期</c>
	/// </summary>
	public static void WriteDiag(List<XyVerify.Row> rows, int endIndex, int need)
	{
		if (rows == null || rows.Count == 0 || endIndex < 0 || endIndex >= rows.Count) return;
		try
		{
			XyVerify.Row b = rows[endIndex];
			Console.Error.WriteLine("[base] " + Label(b)
				+ " FALS" + endIndex
				+ " 本年已开 " + (b == null ? 0 : b.Period) + " 期"
				+ " need=" + need
				+ " 数据范围 " + Label(rows[0]) + ".." + Label(b)
				+ " 往前可用 " + (endIndex + 1) + " 期");
		}
		catch
		{
			// 没有 stderr（WinExe / 沙盒）时不影响计算
		}
	}
}
