using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace QFApp.Services;

public class Draw
{
	public string Date;
	public int Period;
	public int[] Balls = new int[20];      // 最多 20 个（快乐8）
	public int BallCount = 7;              // 实际个数：六合彩 7，快乐8 20
	public int Total;

	public string Label
	{
		get { return Date + "  " + Period.ToString("000") + "期"; }
	}
}

/// <summary>
/// 期号的「显示写法」：5 分钟一期的彩种（CC澳5）照网站写全 = 年(4) + 月日(4) + 场次(4)，
/// 例如 2026-12-07 第 148 场 → 202612070148。库里仍存 1207148（int），只在显示时拼年份。
/// </summary>
public static class DrawText
{
	/// <summary>期次选择框用标签：「2026年356期」（普通彩种）/「2026年1222286期」（CC澳5 7位期号，不再叠两次年份）。</summary>
	public static string YearPeriod(Draw d)
	{
		if (d == null) return "";
		try
		{
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsBingo)
				return Period(d) + "期";   // 台湾宾果六合彩：官网期号 115072268
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsCc6)
				return Period(d) + "期";   // CC六合彩：官网期号 20261222
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsCcPw)
				return Period(d) + "期";
		}
		catch { }
		string date = d.Date ?? "";
		if (date.Length < 4) return d.Period.ToString("000") + "期";
		return date.Substring(0, 4) + "年" + Period(d) + "期";
	}

	public static string Period(Draw d)
	{
		if (d == null) return "";
		try
		{
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsBingo) return d.Period.ToString();
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsCc6) return d.Period.ToString();
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsCcPw)
			{
				string date = d.Date ?? "";
				if (date.Length >= 10)
				{
					int sub = d.Period % 1000;
					return date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2) + sub.ToString("0000");
				}
			}
		}
		catch
		{
		}
		return d.Period.ToString("000");
	}

	/// <summary>下一期（同上口径；跨天则进位到次日第 1 场）。</summary>
	public static string NextPeriod(Draw d)
	{
		if (d == null) return "";
		try
		{
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsBingo) return (d.Period + 1).ToString();
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsCc6)
			{
				DateTime dt;
				if (DateTime.TryParse(d.Date ?? "", out dt)) return dt.AddDays(1).ToString("yyyyMMdd");
				return (d.Period + 1).ToString();
			}
			if (DrawRepo.Cur != null && DrawRepo.Cur.IsCcPw)
			{
				string date = d.Date ?? "";
				if (date.Length >= 10)
				{
					int sub = d.Period % 1000 + 1;
					string ymd = date.Substring(0, 4) + date.Substring(5, 2) + date.Substring(8, 2);
					// 5 分钟一期：一天 288 场（00:00 第1场 … 23:55 第288场），288 的下一期是次日第1场
					if (sub > 288)
					{
						DateTime dt;
						if (DateTime.TryParse(date, out dt))
						{
							dt = dt.AddDays(1);
							ymd = dt.ToString("yyyyMMdd");
						}
						sub = 1;
					}
					return ymd + sub.ToString("0000");
				}
			}
		}
		catch
		{
		}
		return (d.Period + 1).ToString("000");
	}
}

/// <summary>开奖记录仓库：全 App 共用一份。</summary>
public static class DrawStore
{
	public static readonly List<Draw> Rows = new List<Draw>();
	/// <summary>当前 Rows 属于哪个彩种（下标）。换了彩种就要重载。</summary>
	public static int LoadedType = -1;

	/// <summary>调试/自测用时钟（默认 DateTime.Now）；自测里设成 21:40 之类即可模拟开奖前后。</summary>
	public static Func<DateTime> Clock;

	/// <summary>现在几点（走 Clock，方便自测模拟时间）。</summary>
	public static DateTime Now
	{
		get
		{
			try
			{
				Func<DateTime> c = Clock;
				if (c != null) return c();
			}
			catch
			{
			}
			return DateTime.Now;
		}
	}

	/// <summary>
	/// 开奖时间阈值（分钟）：新澳大约 21:35。晚场彩种（比如 22:05 的）按它自己声明的开奖时间，
	/// 取两者里较晚的，免得新一期还没开就去抓。
	/// </summary>
	public static int DrawThresholdMinutes()
	{
		int t = 21 * 60 + 35;
		try
		{
			DrawType c = DrawRepo.Cur;
			if (c != null)
			{
				int own = c.StarHour * 60 + c.StarMinute;
				if (own > t) t = own;
			}
		}
		catch
		{
		}
		return t;
	}

	/// <summary>「应该已经开出的那一期」是哪一天：开奖时间之后算今天，之前算昨天。</summary>
	public static DateTime ExpectedDrawDate()
	{
		DateTime now = Now;
		int minutes = now.Hour * 60 + now.Minute;
		return minutes >= DrawThresholdMinutes() ? now.Date : now.Date.AddDays(-1);
	}

	/// <summary>当前「应开期号」：期号每年从 001 重来，所以就是那一天的年内第几天（2026-12-09 = 343）。</summary>
	public static int ExpectedPeriod()
	{
		return ExpectedDrawDate().DayOfYear;
	}

	/// <summary>最近一次「开奖时间后自动读最新」的说明（给人看的话，正常为空）。</summary>
	public static string AutoNote = "";
	/// <summary>开奖时间过了、但库里最新一期还没到应开的那一期（界面要红字提示，不能静默用旧数据）。</summary>
	public static bool AutoStale;

	private static bool _ensuring;
	/// <summary>自动抓取最多让调用方等这么久（毫秒），超时就让它在后台继续，别把界面卡死。</summary>
	private const int AutoWaitMs = 12000;

	/// <summary>
	/// 装载开奖记录：本地缓存（XY\开奖数据\xxx记录.txt）优先，其次包内数据。绝不用没抓到的期次凑数。
	/// 装载前会先按「开奖时间后自动读最新」规则补一次（节流，见 EnsureAfterDrawTimeAsync）。
	/// </summary>
	public static async Task<List<Draw>> LoadAsync(bool force)
	{
		// 用户反馈：各窗口的彩种没跟上主页选的彩种 —— 内存里的行可能还是上一个彩种的；
		// 只要 LoadedType != 当前彩种，不管 force 是 true/false 都重新按当前彩种读。
		bool typeChanged = LoadedType != DrawRepo.Current;
		if (Rows.Count > 0 && !force && !typeChanged)
		{
			// 内存里已有数据也要过一遍（带节流的）自动补最新检查
			if (await EnsureAfterDrawTimeAsync().ConfigureAwait(false))
			{
				SetRows(await ReadLocalAsync().ConfigureAwait(false));
			}
			return Rows;
		}
		SetRows(await ReadLocalAsync().ConfigureAwait(false));
		if (await EnsureAfterDrawTimeAsync().ConfigureAwait(false))
		{
			SetRows(await ReadLocalAsync().ConfigureAwait(false));
		}
		return Rows;
	}

	/// <summary>只读本地文件 + 解析（不触发自动抓取，避免递归）。</summary>
	private static async Task<List<Draw>> ReadLocalAsync()
	{
		string text = await DrawRepo.LoadAsync().ConfigureAwait(false);
		// 换彩种后如果拿不到数据，list 为空 → Rows 必须清空，否则会显示上一个彩种的旧记录
		List<Draw> list = string.IsNullOrWhiteSpace(text) ? new List<Draw>() : Parse(text);
		ApplyOffset(list);
		return list;
	}

	private static void SetRows(List<Draw> list)
	{
		Rows.Clear();
		if (list != null) Rows.AddRange(list);
		LoadedType = DrawRepo.Current;
	}

	/// <summary>
	/// 开奖时间之后自动读最新：过了 21:35（或该彩种自己的开奖时间），
	/// 库里最新一期还不到「应开的那一期」时，自动抓一次最新开奖并落库，让查询/统计/方案运算直接拿到新数据。
	///
	/// 抓取统一交给 DrawUpdater：多源自动切换、12 秒超时、只增不减合并、写前备份、原子替换，
	/// 并且**全程不弹窗**——失败只留一行日志 + 5 分钟退避（退避由 DrawUpdater 统一管），
	/// 状态文字由 DrawUpdater.StatusLine() 给界面显示。
	/// 返回 true = 这次真的补到了新数据（调用方要重读）；false = 不需要补、或没补上（原因在 AutoNote）。
	/// </summary>
	public static async Task<bool> EnsureAfterDrawTimeAsync()
	{
		if (_ensuring) return false;

		DateTime expected = ExpectedDrawDate();
		Draw latest = Latest(Rows);
		if (!IsOlder(latest, expected))
		{
			AutoStale = false;
			AutoNote = "";
			return false;
		}

		// 5 分钟退避统一由 DrawUpdater 记（避免两边各算一套时间）
		if (DrawUpdater.InCooldown)
		{
			StaleText(latest, expected);
			return false;
		}

		_ensuring = true;
		try
		{
			// 抓取整体丢到线程池跑：即使调用方在 UI 线程同步等待，也不会死锁
			Task<bool> job = Task.Run(delegate () { return DrawRepo.UpdateCurrentAsync(); });
			Task done = await Task.WhenAny(job, Task.Delay(AutoWaitMs)).ConfigureAwait(false);
			if (done != job)
			{
				// 超过 12 秒还没抓完：让它在后台继续跑，界面照常用本地数据，下次进来再看状态
				StaleText(latest, expected);
				return false;
			}
			try { await job.ConfigureAwait(false); } catch { }

			List<Draw> fresh = await ReadLocalAsync().ConfigureAwait(false);
			Draw nowLatest = Latest(fresh);
			bool reached = !IsOlder(nowLatest, expected);
			AutoStale = !reached;
			if (reached) AutoNote = "";
			else StaleText(nowLatest, expected);
			return reached;
		}
		catch (Exception ex)
		{
			AutoStale = true;
			AutoNote = "开奖数据自动更新失败：" + ex.GetType().Name + " " + ex.Message;
			return false;
		}
		finally
		{
			_ensuring = false;
		}
	}

	/// <summary>库里最新一期是不是比「应开的那一期」旧（空库、解析不出日期都算旧）。</summary>
	private static bool IsOlder(Draw latest, DateTime expected)
	{
		try
		{
			if (latest == null || string.IsNullOrEmpty(latest.Date)) return true;
			DateTime d;
			if (!DateTime.TryParseExact(latest.Date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out d)) return true;
			return d.Date < expected.Date;
		}
		catch
		{
			return true;
		}
	}

	/// <summary>抓不到时的红字文案（用户指定的措辞）+ 标记 AutoStale。</summary>
	private static void StaleText(Draw latest, DateTime expected)
	{
		AutoStale = true;
		string cur = "无";
		try
		{
			if (latest != null && latest.Date != null && latest.Date.Length >= 4)
				cur = latest.Date.Substring(0, 4) + "-" + latest.Period;
		}
		catch
		{
		}
		// 文案按用户要求一字不改（后台若还在抓，下次进入会再判断）
		AutoNote = "开奖数据未更新到 " + expected.DayOfYear + " 期（当前最新 " + cur + "），请检查网络或稍后重试";
	}

	/// <summary>短提示：「开奖数据未更新到 343 期」（结果头拼一行用；没出状况返回空串）。</summary>
	public static string StaleShortText()
	{
		try
		{
			if (!AutoStale) return "";
			string n = AutoNote ?? "";
			int cut = n.IndexOf('（');
			if (cut > 0) n = n.Substring(0, cut);
			return n;
		}
		catch
		{
			return "";
		}
	}

	/// <summary>结果头后缀：「　｜　⚠ 开奖数据未更新到 343 期」；没出状况返回空串。</summary>
	public static string StaleSuffix()
	{
		string s = StaleShortText();
		return string.IsNullOrEmpty(s) ? "" : "　｜　⚠ " + s;
	}

	/// <summary>整行（基准 + 警示）：查询/统计/方案的结果头直接用这个。</summary>
	public static string BasisLine()
	{
		string b = BasisText();
		string s = StaleSuffix();
		if (b.Length == 0) return s.Length > 0 ? "⚠ " + StaleShortText() : "";
		return b + s;
	}

	/// <summary>
	/// 结果头统一口径：「基准 2026-343（最新开出）→ 算 344 期」。
	/// 基准 = 本地库里最新已开出的那一期；算的期 = 基准 + 1。
	/// </summary>
	public static string BasisText()
	{
		try
		{
			Draw latest = Latest(Rows);
			if (latest == null || string.IsNullOrEmpty(latest.Date) || latest.Date.Length < 4) return "";
			int p = latest.Period;
			return "基准 " + latest.Date.Substring(0, 4) + "-" + p + "（最新开出）→ 算 " + (p + 1) + " 期";
		}
		catch
		{
			return "";
		}
	}

	/// <summary>显示期号对齐网站：源期号 + 该彩种的偏移（写入本地文件的一律是源期号，不带偏移）。</summary>
	private static void ApplyOffset(List<Draw> list)
	{
		try
		{
			int off = DrawRepo.Cur != null ? DrawRepo.Cur.PeriodOffset : 0;
			if (off == 0 || list == null) return;
			foreach (Draw d in list) d.Period += off;
		}
		catch
		{
		}
	}

	/// <summary>重新读本地开奖记录文件 + 重新解析 + 重新装进内存（历史页 ⟳ 用，绝不联网造数据）。</summary>
	public static async Task ReloadLocalAsync()
	{
		await LoadAsync(true);
	}

	/// <summary>
	/// 把「抓到的单期」并进本地开奖库并落盘（XY\开奖数据\xxx记录.txt），然后重新装进内存。
	/// 只写真实抓到的记录：同（日期, 期号）已有记录会被这条覆盖，其它期次一字不动。
	/// </summary>
	public static async Task<bool> SaveDrawAsync(Draw one)
	{
		if (one == null || string.IsNullOrEmpty(one.Date)) return false;
		try
		{
			DrawType t = DrawRepo.Cur;
			if (t == null || t.IsCustom) return false;
			string text = await DrawRepo.LoadAsync();
			List<Draw> list = string.IsNullOrWhiteSpace(text) ? new List<Draw>() : Parse(text);
			List<Draw> merged = Merge(list, new List<Draw> { one });
			WriteCache(merged);
			await LoadAsync(true);
			return true;
		}
		catch
		{
			return false;
		}
	}

	/// <summary>把合并后的记录写回本地缓存（源格式，不含期号偏移）。</summary>
	private static void WriteCache(List<Draw> rows)
	{
		try
		{
			DrawType t = DrawRepo.Cur;
			if (t == null || t.IsCustom) return;
			string path = DrawRepo.LocalPath(t);
			string dir = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
			File.WriteAllText(path, ToText(rows));
		}
		catch
		{
		}
	}

	/// <summary>记录格式化成「YYYY-MM-DD 期号 7 个号码」（和包内 qf/q00011.txt、桌面版记录文件一致）。</summary>
	public static string ToText(List<Draw> rows)
	{
		StringBuilder sb = new StringBuilder();
		if (rows == null) return "";
		foreach (Draw d in rows)
		{
			if (d == null || string.IsNullOrEmpty(d.Date)) continue;
			sb.Append(d.Date).Append(' ').Append(d.Period.ToString("000"));
			int n = d.BallCount > 0 && d.BallCount <= d.Balls.Length ? d.BallCount : 7;
			for (int i = 0; i < n; i++) sb.Append(' ').Append(d.Balls[i].ToString("00"));
			sb.Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>最近一期（按开奖日期，其次期号）。</summary>
	public static Draw Latest(List<Draw> list)
	{
		Draw best = null;
		try
		{
			if (list == null) return null;
			foreach (Draw d in list)
			{
				if (d == null || string.IsNullOrEmpty(d.Date)) continue;
				if (best == null || CompareDraw(d, best) > 0) best = d;
			}
		}
		catch
		{
		}
		return best;
	}

	/// <summary>比较两期的先后：先比开奖日期，再比期号（期号每年从 001 重来，单比期号会乱）。</summary>
	private static int CompareDraw(Draw a, Draw b)
	{
		int c = string.CompareOrdinal(a.Date ?? "", b.Date ?? "");
		if (c != 0) return c;
		return a.Period.CompareTo(b.Period);
	}

	/// <summary>按（日期, 期号）合并两份记录：second 里同键的覆盖 first，结果按日期排序。</summary>
	private static List<Draw> Merge(List<Draw> first, List<Draw> second)
	{
		List<Draw> result = new List<Draw>(first.Count + second.Count);
		Dictionary<string, int> index = new Dictionary<string, int>(StringComparer.Ordinal);
		if (first != null)
		{
			foreach (Draw d in first)
			{
				if (d == null || string.IsNullOrEmpty(d.Date)) continue;
				index[d.Date + "|" + d.Period] = result.Count;
				result.Add(d);
			}
		}
		if (second != null)
		{
			foreach (Draw d in second)
			{
				if (d == null || string.IsNullOrEmpty(d.Date)) continue;
				string key = d.Date + "|" + d.Period;
				int at;
				if (index.TryGetValue(key, out at)) result[at] = d;
				else
				{
					index[key] = result.Count;
					result.Add(d);
				}
			}
		}
		result.Sort(CompareDraw);
		return result;
	}

	public static List<Draw> Parse(string text)
	{
		List<Draw> list = new List<Draw>();
		if (string.IsNullOrEmpty(text))
		{
			return list;
		}
		foreach (string raw in text.Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length < 12) continue;
			// 兼容两种格式：逗号 CSV（网站/内置）和空格分隔（桌面版 开奖数据\新澳门记录.txt）
			string[] parts = line.Replace(',', ' ').Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			if (parts.Length < 7) continue;
			int period;
			// 期号兼容两种写法：App/仓库的「342」和网站导出格式的「{0342期}」
			if (!int.TryParse(Digits(parts[1]), out period) || period <= 0) continue;
			Draw d = new Draw();
			d.Date = parts[0];
			d.Period = period;
			int nballs = parts.Length - 2;
			int cnt;
			if (nballs > 7) cnt = 20;             // 快乐8
			else if (nballs == 5) cnt = 5;        // 时时彩（CC5分彩）：5 个数字
			else cnt = 7;                         // 六合彩
			d.BallCount = cnt;
			bool ok = true;
			for (int i = 0; i < cnt; i++)
			{
				int n;
				// 号码兼容「02」和网站导出的「★02」（特码前面的星号）
				if (!int.TryParse(Digits(parts[2 + i]), out n)) { ok = false; break; }
				d.Balls[i] = n;
				d.Total += n;
			}
			if (ok) list.Add(d);
		}
		return list;
	}

	/// <summary>
	/// 只取字符串里的数字：「{0342期}」→「342」、「★02」→「02」、「342」原样返回。
	/// 网站的期号/特码带括号和星号，直接 int.TryParse 会失败，整行都会被丢掉。
	/// </summary>
	private static string Digits(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		bool pure = true;
		foreach (char c in s)
		{
			if (c < '0' || c > '9') { pure = false; break; }
		}
		if (pure) return s;
		StringBuilder sb = new StringBuilder(s.Length);
		foreach (char c in s)
		{
			if (c >= '0' && c <= '9') sb.Append(c);
		}
		return sb.ToString();
	}

	public static DrawInput InputAt(int index)
	{
		Draw cur = Rows[index];
		string[] d = cur.Date.Split('-');
		DrawInput input = new DrawInput();
		input.Date = cur.Date;
		input.Period = cur.Period;
		input.Balls = cur.Balls;
		input.PrevTotal = index > 0 ? Rows[index - 1].Total : 0;
		input.Year = int.Parse(d[0]);
		input.Month = int.Parse(d[1]);
		input.Day = int.Parse(d[2]);
		if (index + 1 < Rows.Count)
		{
			input.NextDate = Rows[index + 1].Date;
			input.NextPeriod = Rows[index + 1].Period;
			input.NextBalls = Rows[index + 1].Balls;
		}
		return input;
	}

	public static int[] AttributesAt(int index)
	{
		DrawInput input = InputAt(index);
		return MxyEngine.Attributes(input.Balls, true, input.Period, input.PrevTotal,
			input.Year, input.Month, input.Day);
	}
}
