using System;
using System.Text;
using System.Text.RegularExpressions;
using QFApp.Services;

namespace QFApp.Services.HeCai.mvcs.model;

/// <summary>
/// 统计器「保存记录」的特肖标星。
///
/// 口径和 Pages\Zodiac345HistoryPage.cs 的 BuildCard / Mark 完全一致：
///   特肖 = 开奖第 7 个球（特码）的生肖，
///   换算用 Zodiac345Store.FindDraw(期号, 年份) → MxyEngine.ShengXiaoOf(特码) + MxyEngine.ShengXiaoNames(开奖年份)；
///   只标这一个肖，★ 紧贴在该肖前面、不空格；开奖库里没有这一期就一个星都不标。
///
/// 统计器的保存记录不是结构化数据（NoteBookModel 存的是一整段文本，NotePage 用 Editor 显示），
/// 所以做法是：
///   1) 保存时（NoteBookModel.Add）在每条记录最前面写一行「期号=NNN（YYYY年）」——
///      年份就是记录保存时的年份，期号取开奖库里本年最近一期的下一期（也就是正在统计的这一期）；
///   2) 显示时（NotePage）按这一行找到「期号 + 年份」去开奖库对照，只给特肖补 ★。
/// 旧记录没有这一行 → 期号 0 → 查不到 → 不标星（不猜、不标全部）。
/// </summary>
public static class HeCaiStarMark
{
	/// <summary>12 生肖（单字，用来在文本里认肖）。</summary>
	public static readonly string[] Zodiacs = { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };

	/// <summary>保存记录里的期号行前缀（NoteBookModel.Add 写入）。</summary>
	public const string PeriodKey = "期号=";

	/// <summary>备注里每条记录之间的分隔线（NoteBookModel.Add 写入）。</summary>
	public const string Sep = "----------------------------------";

	/// <summary>期号行：「期号=342（2026年）」，也兼容手写的「期号:342」「期号 342期」。</summary>
	private static readonly Regex HeadRe = new Regex(@"^\s*期号\s*[=＝:：]?\s*(?<qi>[^\r\n]*)$", RegexOptions.Compiled);

	/// <summary>「2026年」这种写法里的年份。</summary>
	private static readonly Regex YearRe = new Regex(@"(?<y>(19|20)\d{2})\s*年", RegexOptions.Compiled);

	/// <summary>记录里的保存时间戳：「[2026/12/7 21:40:00]」。</summary>
	private static readonly Regex TimeRe = new Regex(@"\[\s*(?<y>(19|20)\d{2})/\d{1,2}/\d{1,2}", RegexOptions.Compiled);

	/// <summary>
	/// 保存时用的「当前期」：开奖库里本年最近一期的下一期（就是当天要开的这一期）。
	/// 开奖库没有数据 / 最近一期不是今年 → 返回 0（这条记录就不标星，绝不编期号）。
	/// </summary>
	public static int CurrentPeriod(out int year)
	{
		year = DateTime.Now.Year;
		try
		{
			Draw latest = DrawStore.Latest(DrawStore.Rows);
			if (latest == null || latest.Period <= 0) return 0;
			int latestYear = DrawYear(latest);
			if (latestYear == year) return latest.Period + 1;
			if (latestYear == year - 1) return 1;   // 新年第一期还没开，库里只有去年的记录
		}
		catch
		{
		}
		return 0;
	}

	/// <summary>保存时写进记录第一行的期号头；算不出当前期就返回空串。</summary>
	public static string PeriodHeader()
	{
		int year;
		int period = CurrentPeriod(out year);
		if (period <= 0) return "";
		return PeriodKey + period + "（" + year + "年）";
	}

	/// <summary>开奖记录所属的年份（日期前 4 位；取不到就按今年，绝不写死）。</summary>
	public static int DrawYear(Draw d)
	{
		int y = 0;
		try
		{
			if (d != null && !string.IsNullOrEmpty(d.Date) && d.Date.Length >= 4)
				int.TryParse(d.Date.Substring(0, 4), out y);
		}
		catch
		{
		}
		if (y < 1900 || y > 3000) y = DateTime.Now.Year;
		return y;
	}

	/// <summary>
	/// 某一期（那一年）的特肖：特码 = 第 7 个球；
	/// 生肖名按开奖年份取（MxyEngine.ShengXiaoNames(DrawYear(d))），和三肖统计历史页同一个公式。
	/// 开奖库里没有这一年这一期就返回空串。
	/// </summary>
	public static string SpecialZodiac(int period, int preferYear)
	{
		try
		{
			if (period <= 0) return "";
			Draw d = Zodiac345Store.FindDraw(period, preferYear);
			if (d == null || d.Balls == null) return "";
			int ball = d.Balls.Length > 6 ? d.Balls[6] : 0;
			if (ball <= 0) return "";
			string[] sxs = MxyEngine.ShengXiaoNames(DrawYear(d));
			if (sxs == null || sxs.Length < 12) return "";
			int idx = MxyEngine.ShengXiaoOf(ball);
			if (idx < 1 || idx > 12) return "";
			return sxs[idx - 1] ?? "";
		}
		catch
		{
		}
		return "";
	}

	/// <summary>
	/// 把整段备注重新标一遍星（幂等）：
	///   先清掉上一轮标在生肖前面的 ★（只清「★+生肖」，用户自己写的别的星不动），
	///   再按每条记录的期号行去开奖库查特肖，只在那个肖前面插 ★。
	/// 查不到开奖的记录原样保留（不标全部，也不标空星）。
	/// </summary>
	public static string Refresh(string memo)
	{
		try
		{
			if (string.IsNullOrEmpty(memo)) return memo ?? "";
			string[] lines = memo.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
			StringBuilder sb = new StringBuilder(memo.Length + 64);
			string sx = "";
			for (int i = 0; i < lines.Length; i++)
			{
				string clean = StripStars(lines[i]);
				Match m = HeadRe.Match(clean);
				if (m.Success)
				{
					int period = ParsePeriod(m.Groups["qi"].Value);
					int year = ParseYear(m.Groups["qi"].Value, i, lines);
					sx = SpecialZodiac(period, year);
				}
				sb.Append(Mark(clean, sx));
				if (i < lines.Length - 1) sb.Append("\r\n");
			}
			return sb.ToString();
		}
		catch
		{
			return memo;
		}
	}

	/// <summary>把一行里的特肖前面插上 ★（紧贴该肖、不空格；别的字符一个不动）。</summary>
	private static string Mark(string line, string sx)
	{
		try
		{
			if (string.IsNullOrEmpty(line) || string.IsNullOrEmpty(sx) || line.IndexOf(sx, StringComparison.Ordinal) < 0) return line ?? "";
			StringBuilder sb = new StringBuilder(line.Length + 8);
			foreach (char c in line)
			{
				if (c == sx[0]) sb.Append("🔥");
				sb.Append(c);
			}
			return sb.ToString();
		}
		catch
		{
			return line;
		}
	}

	/// <summary>去掉上一轮标在生肖前面的 ★（其余字符照原样）。</summary>
	private static string StripStars(string line)
	{
		try
		{
			if (string.IsNullOrEmpty(line) || line.IndexOf('★') < 0) return line ?? "";
			StringBuilder sb = new StringBuilder(line.Length);
			for (int i = 0; i < line.Length; i++)
			{
				char c = line[i];
				if (string.CompareOrdinal(line, i, "🔥", 0, 2) == 0 && i + 2 < line.Length && IsZodiac(line[i + 2])) { i += 1; continue; }
				if (c == '★' && i + 1 < line.Length && IsZodiac(line[i + 1])) continue;
				sb.Append(c);
			}
			return sb.ToString();
		}
		catch
		{
			return line;
		}
	}

	private static bool IsZodiac(char c)
	{
		return Array.IndexOf(Zodiacs, c.ToString()) >= 0;
	}

	/// <summary>
	/// 期号行里取期号数字：「342」「342（2026年）」「342期」「第342期」「2026/342」都取 342。
	/// 期号每年从 001 重来，所以「（2026年）」这种年份串要先摘掉，不能当成期号。
	/// </summary>
	private static int ParsePeriod(string qi)
	{
		try
		{
			if (string.IsNullOrEmpty(qi)) return 0;
			string text = Regex.Replace(qi, @"[（(]\s*(19|20)\d{2}\s*年\s*[)）]", " ");
			MatchCollection ms = Regex.Matches(text, @"\d+");
			if (ms.Count == 0) return 0;
			string digits = ms[ms.Count - 1].Value;
			if (digits.Length > 4) digits = digits.Substring(digits.Length - 3);
			int p;
			if (int.TryParse(digits, out p) && p > 0 && p < 1000) return p;
		}
		catch
		{
		}
		return 0;
	}

	/// <summary>
	/// 期号行里的年份（「期号=342（2026年）」，就是记录保存时的年份）。
	/// 没有写年份的老记录，退回去看这条记录后面的保存时间戳 [2026/12/7 …]；
	/// 都没有就按今年（只影响生肖名怎么排，不会凭空造期号）。
	/// </summary>
	private static int ParseYear(string qiText, int lineIndex, string[] lines)
	{
		try
		{
			Match m = YearRe.Match(qiText ?? "");
			if (m.Success)
			{
				int y;
				if (int.TryParse(m.Groups["y"].Value, out y) && y >= 1900 && y <= 3000) return y;
			}
			if (lines != null)
			{
				int end = Math.Min(lines.Length, lineIndex + 40);
				for (int k = lineIndex; k < end; k++)
				{
					string line = lines[k] ?? "";
					if (k > lineIndex && HeadRe.Match(line).Success) break;   // 已经到下一条记录了
					Match t = TimeRe.Match(line);
					if (!t.Success) continue;
					int y2;
					if (int.TryParse(t.Groups["y"].Value, out y2) && y2 >= 1900 && y2 <= 3000) return y2;
				}
			}
		}
		catch
		{
		}
		return DateTime.Now.Year;
	}
}
