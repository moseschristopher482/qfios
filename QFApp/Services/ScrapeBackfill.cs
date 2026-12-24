using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>补历史结束报告：补了几期、跳过几期、失败几期。</summary>
public sealed class BackfillReport
{
	public int From { get; set; }
	public int To { get; set; }
	public int Year { get; set; }
	/// <summary>补上的期数。</summary>
	public int Added { get; set; }
	/// <summary>本地已有、跳过的期数。</summary>
	public int Skipped { get; set; }
	/// <summary>抓不到/没入库的期数。</summary>
	public int Failed { get; set; }
	/// <summary>合并后 2新澳.txt 一共多少期。</summary>
	public int Total { get; set; }
	/// <summary>逐期结果（给日志/排查）。</summary>
	public List<string> Lines { get; } = new List<string>();

	public bool Ok
	{
		get { return Failed == 0; }
	}

	public string Text()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("补历史 ").Append(From).Append("~").Append(To).Append(" 期（").Append(Year).Append(" 年）：")
		  .Append("补了 ").Append(Added).Append(" 期，跳过 ").Append(Skipped).Append(" 期，失败 ").Append(Failed).Append(" 期")
		  .Append("；2新澳.txt 现共 ").Append(Total).Append(" 期");
		if (Lines.Count > 0)
		{
			sb.Append("\n");
			int from = Lines.Count > 20 ? Lines.Count - 20 : 0;
			for (int i = from; i < Lines.Count; i++) sb.Append(i > from ? "\n" : "").Append("· ").Append(Lines[i]);
		}
		return sb.ToString();
	}
}

/// <summary>
/// 补历史：把 <paramref name="fromQi"/>~<paramref name="toQi"/> 之间**本地缺的期号**从开奖数据源补齐，
/// 合并进 <c>XY\离线文本\2新澳.txt</c>（保持倒序、GBK、逗号 + T）。
///
/// 抓法：
///   · 有多个源就逐个源顺着来（ScrapeRetry：单源重试 2 次、间隔 3 秒，失败换下一个源）；
///   · 开奖数据源本身就是「整份历史文本」，一次取回后按期取用（缓存 120 秒），
///     等价于逐期抓，但不重复下载同一份文件；
///   · 本地已经有的期号直接跳过，绝不覆盖；
///   · 抓不到就如实记失败，**绝不伪造数据**。
///
/// 进度通过 progress 回调（手机端显示进度条，桌面端打日志）。
/// </summary>
public static class ScrapeBackfill
{
	/// <summary>一次区间最多补多少期（防手滑填个大区间跑到天亮）。</summary>
	public const int MaxPeriods = 400;

	public static async Task<BackfillReport> RunAsync(int fromQi, int toQi, Action<string> progress, CancellationToken ct)
	{
		BackfillReport r = new BackfillReport();
		if (fromQi > toQi)
		{
			int t = fromQi;
			fromQi = toQi;
			toQi = t;
		}
		if (fromQi < 1) fromQi = 1;
		if (toQi > 999) toQi = 999;
		r.From = fromQi;
		r.To = toQi;
		r.Year = DateTime.Now.Year;

		if (toQi - fromQi + 1 > MaxPeriods)
		{
			r.Failed = toQi - fromQi + 1;
			r.Lines.Add("区间太大（" + (toQi - fromQi + 1) + " 期），最多一次 " + MaxPeriods + " 期");
			return r;
		}

		// 1) 本地已有的期号（只补缺的）
		HashSet<int> have = new HashSet<int>();
		foreach (Draw d in ScrapeDrawFile.ReadAll())
		{
			if (d != null && YearOf(d) == r.Year) have.Add(d.Period);
		}
		List<Draw> add = new List<Draw>();
		int index = 0;
		int total = toQi - fromQi + 1;
		for (int p = fromQi; p <= toQi; p++)
		{
			index++;
			if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);

			if (have.Contains(p))
			{
				r.Skipped++;
				Report(progress, index, total, p, "跳过（本地已有）");
				continue;
			}

			Report(progress, index, total, p, "抓取中…");
			ScrapeFetch f;
			try
			{
				f = await ScrapeRetry.FetchPeriodAsync(p, r.Year, ct).ConfigureAwait(false);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				f = new ScrapeFetch { Reason = ex.Message };
			}

			if (f == null || !f.Ok || f.All.Count == 0)
			{
				r.Failed++;
				string why = f == null ? "抓取无结果" : (f.Reason ?? "抓取失败");
				r.Lines.Add(p + " 期：失败（" + why + "）");
				Report(progress, index, total, p, "失败：" + why);
				continue;
			}

			Draw d = f.All[0];
			add.Add(d);
			have.Add(d.Period);
			r.Added++;
			r.Lines.Add(p + " 期：" + d.Date + " 抓到（来源 " + f.Source + "）");
			Report(progress, index, total, p, "已抓到 " + d.Date + "（来源 " + f.Source + "）");
		}

		// 2) 一次性合并写盘（保持倒序 / GBK / 逗号 + T）
		int added = 0;
		int count = 0;
		if (add.Count > 0)
		{
			try { count = ScrapeDrawFile.Merge(add, out added); }
			catch (Exception ex)
			{
				r.Lines.Add("写 2新澳.txt 失败：" + ex.Message);
				r.Added = 0;
				r.Failed += add.Count;
				Report(progress, total, total, 0, "写盘失败：" + ex.Message);
				try { count = ScrapeDrawFile.ReadAll().Count; } catch { count = 0; }
				r.Total = count;
				return r;
			}
		}
		else
		{
			try { count = ScrapeDrawFile.ReadAll().Count; } catch { count = 0; }
		}
		r.Added = added;
		r.Total = count;

		ScrapeLog.Write(0, "-", r.Failed == 0 ? "成功" : "失败", 0,
			"补历史 " + r.From + "~" + r.To + "：补 " + r.Added + " 期，跳过 " + r.Skipped + " 期，失败 " + r.Failed + " 期");

		Report(progress, total, total, 0, r.Text());
		return r;
	}

	private static int YearOf(Draw d)
	{
		int y = 0;
		try { if (d != null && !string.IsNullOrEmpty(d.Date) && d.Date.Length >= 4) int.TryParse(d.Date.Substring(0, 4), out y); }
		catch { }
		return y;
	}

	private static void Report(Action<string> progress, int index, int total, int period, string what)
	{
		if (progress == null) return;
		try
		{
			progress("补历史 " + index + "/" + total + "　第 " + (period > 0 ? period + " 期" : "—") + "： " + what);
		}
		catch
		{
		}
	}
}
