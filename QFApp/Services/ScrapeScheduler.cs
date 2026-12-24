using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>「这一期已经抓过了」的记录（<c>XY\抓取记录.json</c> 里的一项）。</summary>
public sealed class ScrapeRecord
{
	[JsonPropertyName("期号")]
	public int Period { get; set; }

	[JsonPropertyName("来源")]
	public string Source { get; set; } = "";

	[JsonPropertyName("时间")]
	public string Time { get; set; } = "";

	[JsonPropertyName("备注")]
	public string Note { get; set; } = "";
}

/// <summary>一次「立即更新」的结果（给界面/控制台显示，一句话）。</summary>
public sealed class ScrapeRun
{
	public bool Ok { get; set; }
	/// <summary>true = 没抓（还没到开奖时间 / 当期内已抓过）。</summary>
	public bool Skipped { get; set; }
	public int Period { get; set; }
	public string Source { get; set; } = "";
	public string Message { get; set; } = "";
	public long Ms { get; set; }
	public ScrapeCheckResult Check { get; set; }
	public List<string> Lines { get; } = new List<string>();
}

/// <summary>
/// 定时自动抓：开奖时间（新澳 21:36）之后自动跑一次「更新时间 + 开奖抓取」。
///
///   · 抓到的当期写进 <c>XY\抓取记录.json</c>（期号 + 来源 + 时间），当期内不重复抓；
///   · 手机端在 App 启动、回前台各检查一次（App.cs 里调 <see cref="CheckAsync"/>），
///     另外 <see cref="StartWatch"/> 挂一个 5 分钟的后台定时器，长时间开着也会自己补；
///   · 桌面端启动时检查（XBXY\Program.cs 里调 <see cref="CheckAsync"/>）；
///   · **失败静默**：不弹窗、不抛异常，只写一行抓取日志，下次再试（退避由 DrawUpdater 管）。
/// </summary>
public static class ScrapeScheduler
{
	private static readonly object Gate = new object();
	private static readonly JsonSerializerOptions JsonOpt = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	private static Timer _timer;
	private static int _busy;

	/// <summary>最近一次检查/抓取的一句话（界面直接显示，不弹窗）。</summary>
	public static string Status = "";

	public static string FilePath
	{
		get { return XyDirs.Cfg("抓取记录.json"); }
	}

	/// <summary>已经过了开奖时间（新澳约 21:36，晚场彩种按它自己的时间取较晚的）。</summary>
	public static bool AfterDrawTime()
	{
		try
		{
			DateTime now = DrawStore.Now;
			return now.Hour * 60 + now.Minute >= DrawStore.DrawThresholdMinutes();
		}
		catch
		{
			return false;
		}
	}

	/// <summary>「应该已经开出的那一期」（新澳期号 = 年内第几天）。</summary>
	public static int ExpectedPeriod()
	{
		try { return DrawStore.ExpectedPeriod(); }
		catch { return 0; }
	}

	public static int ExpectedYear()
	{
		try { return DrawStore.ExpectedDrawDate().Year; }
		catch { return DateTime.Now.Year; }
	}

	/// <summary>这一期是否已经抓过了（当期内不重复抓）。</summary>
	public static bool AlreadyDone(int period)
	{
		if (period <= 0) return false;
		List<ScrapeRecord> list = LoadCore();
		foreach (ScrapeRecord r in list)
		{
			if (r != null && r.Period == period) return true;
		}
		return false;
	}

	public static void Record(int period, string source, string note)
	{
		if (period <= 0) return;
		lock (Gate)
		{
			List<ScrapeRecord> list = LoadCore();
			list.RemoveAll(x => x != null && x.Period == period);
			list.Add(new ScrapeRecord
			{
				Period = period,
				Source = source ?? "",
				Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
				Note = note ?? ""
			});
			list.Sort(delegate (ScrapeRecord a, ScrapeRecord b) { return b.Period.CompareTo(a.Period); });
			// 只留最近 60 条，文件别无限长
			if (list.Count > 60) list.RemoveRange(60, list.Count - 60);
			SaveCore(list);
		}
	}

	/// <summary>已经抓过的期号列表（期号倒序，给界面/排查用）。</summary>
	public static List<ScrapeRecord> Records()
	{
		lock (Gate) { return LoadCore(); }
	}

	/// <summary>
	/// 到点/回前台时的检查：没到开奖时间、或本期已经抓过 → 什么都不做（Skipped）。
	/// 需要抓就转 <see cref="RunNowAsync"/>。永不抛异常。
	/// </summary>
	public static async Task<ScrapeRun> CheckAsync(string trigger)
	{
		try
		{
			if (!AfterDrawTime())
			{
				return new ScrapeRun { Skipped = true, Message = "未到开奖时间（" + DrawStore.DrawThresholdMinutes() / 60 + ":" + (DrawStore.DrawThresholdMinutes() % 60).ToString("00") + " 之后才抓）" };
			}
			int period = ExpectedPeriod();
			if (period <= 0)
			{
				return new ScrapeRun { Skipped = true, Message = "算不出应开期号" };
			}
			if (AlreadyDone(period))
			{
				return new ScrapeRun { Skipped = true, Period = period, Message = "第 " + period + " 期已抓过（" + trigger + "），本期不重复抓" };
			}
			return await RunNowAsync(trigger, period, ExpectedYear()).ConfigureAwait(false);
		}
		catch (Exception ex)
		{
			Status = "定时抓取异常：" + ex.Message;
			SafeLog(0, "-", "失败", "定时检查异常：" + ex.Message);
			return new ScrapeRun { Ok = false, Message = Status };
		}
	}

	/// <summary>手动「⟳ 立即更新」：不看是否抓过，直接跑一次（更新时间 + 交叉校验入库）。</summary>
	public static Task<ScrapeRun> RunNowAsync(string trigger)
	{
		return RunNowAsync(trigger, ExpectedPeriod(), ExpectedYear());
	}

	/// <summary>跑一次：先走 DrawUpdater 更新时间，再对当期做多源交叉校验入库。</summary>
	public static async Task<ScrapeRun> RunNowAsync(string trigger, int period, int year)
	{
		if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0)
		{
			return new ScrapeRun { Skipped = true, Message = "正在抓取中，稍等" };
		}
		System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
		ScrapeRun run = new ScrapeRun { Period = period };
		try
		{
			SafeLog(period, "-", "成功", "开始（" + trigger + "）：先更新开奖时间，再交叉校验 " + year + " 年第 " + period + " 期");

			// 1) 更新时间（DrawUpdater：多源切换 / 只增不减 / 备份 / 失败静默）
			string updateText = "";
			try
			{
				bool wrote = await DrawRepo.UpdateCurrentAsync().ConfigureAwait(false);
				updateText = "数据更新：" + (wrote ? "已写入新数据" : "无新数据") + "（" + (DrawRepo.LastDetail ?? "") + "）";
			}
			catch (Exception ex)
			{
				updateText = "数据更新异常：" + ex.Message;
			}
			run.Lines.Add(updateText);

			// 2) 交叉校验当期（多源各抓一次，一致才入库）
			ScrapeCheckResult check = null;
			try
			{
				check = await ScrapeCrossCheck.CheckAsync(period, year, CancellationToken.None).ConfigureAwait(false);
			}
			catch (Exception ex)
			{
				check = new ScrapeCheckResult { Period = period, Year = year, Error = "抓取异常：" + ex.Message };
			}
			run.Check = check;
			run.Lines.Add(check.Message());
			run.Period = period;
			run.Source = check != null ? (check.Ok ? "多源交叉" : "") : "";
			run.Ok = check != null && check.Ok;
			if (check != null && check.Conflict != null) run.Source = "冲突";

			if (run.Ok)
			{
				Record(period, run.Source, check.Verdict);
				run.Message = "已抓到第 " + period + " 期：" + check.Verdict + (check.Wrote ? "，已入库" : "，本地已有");
			}
			else if (check != null && check.Conflict != null)
			{
				run.Message = "第 " + period + " 期多源不一致，未入库（已写抓取冲突.json）";
			}
			else
			{
				run.Message = check != null && !string.IsNullOrEmpty(check.Error)
					? check.Error
					: "第 " + period + " 期没抓到（" + updateText + "）";
				// 抓不到的原因已经在 ScrapeRetry/CrossCheck 里写过日志了，这里不再重复
			}

			run.Ms = sw.ElapsedMilliseconds;
			Status = run.Message;
			SafeLog(period, run.Source.Length > 0 ? run.Source : "-", run.Ok ? "成功" : "失败", "结束：" + run.Message);
			return run;
		}
		catch (Exception ex)
		{
			run.Ok = false;
			run.Ms = sw.ElapsedMilliseconds;
			run.Message = "抓取异常：" + ex.Message;
			Status = run.Message;
			SafeLog(period, "-", "失败", run.Message);
			return run;   // 静默：不弹窗、不抛
		}
		finally
		{
			Interlocked.Exchange(ref _busy, 0);
		}
	}

	/// <summary>
	/// 挂一个 5 分钟的后台定时器：常驻（手机长时间在前台 / 桌面版一直开着）也能到点自己抓。
	/// 幂等，可以重复调用。
	/// </summary>
	public static void StartWatch()
	{
		lock (Gate)
		{
			if (_timer != null) return;
			try
			{
				_timer = new Timer(delegate
				{
					try { CheckAsync("定时").ConfigureAwait(false); }
					catch { }
				}, null, TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(5));
			}
			catch
			{
			}
		}
	}

	public static void StopWatch()
	{
		lock (Gate)
		{
			try
			{
				if (_timer != null) _timer.Dispose();
			}
			catch
			{
			}
			_timer = null;
		}
	}

	private static void SafeLog(int period, string source, string result, string note)
	{
		try { ScrapeLog.Write(period, source, result, 0, note); }
		catch
		{
		}
	}

	private static List<ScrapeRecord> LoadCore()
	{
		List<ScrapeRecord> list = null;
		try
		{
			string f = FilePath;
			if (File.Exists(f))
			{
				string s = File.ReadAllText(f, Encoding.UTF8);
				if (!string.IsNullOrWhiteSpace(s)) list = JsonSerializer.Deserialize<List<ScrapeRecord>>(s);
			}
		}
		catch
		{
			list = null;
		}
		if (list == null) list = new List<ScrapeRecord>();
		return list;
	}

	private static void SaveCore(List<ScrapeRecord> list)
	{
		try
		{
			string f = FilePath;
			string dir = Path.GetDirectoryName(f);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
			string tmp = f + ".tmp";
			File.WriteAllText(tmp, JsonSerializer.Serialize(list, JsonOpt), new UTF8Encoding(false));
			File.Move(tmp, f, true);
		}
		catch
		{
		}
	}
}
