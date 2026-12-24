using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>一个源的一次尝试结果（换源/重试诊断用）。</summary>
public sealed class ScrapeAttempt
{
	public string Source { get; set; } = "";
	public string Url { get; set; } = "";
	public bool Ok { get; set; }
	public string Reason { get; set; } = "";
	public long Ms { get; set; }
	public int Rows { get; set; }
}

/// <summary>一次「取某个源」的结果（成功时带整份记录 + 原文）。</summary>
public sealed class ScrapeFetch
{
	public bool Ok { get; set; }
	public string Source { get; set; } = "";
	public string Url { get; set; } = "";
	public string Reason { get; set; } = "";
	/// <summary>源站原文（交叉校验写冲突文件时要留证）。</summary>
	public string RawText { get; set; } = "";
	/// <summary>解析出的期数。</summary>
	public int Rows { get; set; }
	public long Ms { get; set; }
	public List<Draw> All { get; } = new List<Draw>();
	public List<ScrapeAttempt> Attempts { get; } = new List<ScrapeAttempt>();
}

/// <summary>
/// 失败换源 + 重试（不弹窗、不抛异常）。
///
/// 规则（按用户要求）：
///   · 一个源失败，就按 <c>XY\更新源.ini</c>（没有就用 DrawSources 默认）的顺序换下一个；
///   · 单个源最多重试 2 次，每次间隔 3 秒（合计最多 3 次尝试）；
///   · 每个源的成功/失败记进 <c>XY\抓取统计.json</c>，每次结果写一行 <c>XY\抓取日志.txt</c>；
///   · 取到的整份内容缓存 120 秒 —— 补历史要逐期取同几个源，不能每期都重新下一遍。
///
/// 开奖数据源只处理「整份文本」类型（JSON 接口只给最近几期，按需求不参与逐期抓取）。
/// </summary>
public static class ScrapeRetry
{
	/// <summary>单源额外重试次数（2 次 → 最多 3 次尝试）。</summary>
	public const int RetryPerSource = 2;

	/// <summary>重试间隔（毫秒）。</summary>
	public const int RetryDelayMs = 3000;

	/// <summary>同一源这么短时间内不重复下载（秒）。</summary>
	private const int CacheSeconds = 120;

	private sealed class Entry
	{
		public List<Draw> Rows;
		public string Text;
		public DateTime At;
	}

	private static readonly Dictionary<string, Entry> Cache = new Dictionary<string, Entry>(StringComparer.Ordinal);

	public static void ClearCache()
	{
		lock (Cache) Cache.Clear();
	}

	/// <summary>参与逐期抓取的源（整份文本源）。</summary>
	public static List<DrawSource> TxtSources()
	{
		List<DrawSource> list = new List<DrawSource>();
		try
		{
			foreach (DrawSource s in DrawSources.Load(null))
			{
				if (s == null || string.IsNullOrWhiteSpace(s.Url)) continue;
				if (s.Kind != DrawSourceKind.Txt) continue;
				list.Add(s);
			}
		}
		catch
		{
		}
		return list;
	}

	/// <summary>整份取数：按源顺序挨个试，第一个成功的返回（失败原因全在 Attempts 里）。</summary>
	public static async Task<ScrapeFetch> FetchAllAsync(CancellationToken ct, int period)
	{
		ScrapeFetch fail = new ScrapeFetch();
		System.Diagnostics.Stopwatch total = System.Diagnostics.Stopwatch.StartNew();
		List<DrawSource> sources = TxtSources();
		if (sources.Count == 0)
		{
			fail.Reason = "没有可用的开奖数据源（XY\\更新源.ini 里没配整份文本源）";
			return fail;
		}

		foreach (DrawSource s in sources)
		{
			if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
			ScrapeFetch one = await FetchOneAsync(s, ct, period).ConfigureAwait(false);
			fail.Attempts.AddRange(one.Attempts);
			if (one.Ok)
			{
				one.Ms = total.ElapsedMilliseconds;
				return one;
			}
			fail.Reason = one.Reason;
		}
		fail.Ms = total.ElapsedMilliseconds;
		return fail;
	}

	/// <summary>取一个源（内含 2 次重试 / 3 秒间隔 / 120 秒缓存 / 统计 + 日志）。</summary>
	public static async Task<ScrapeFetch> FetchOneAsync(DrawSource s, CancellationToken ct, int period)
	{
		ScrapeFetch r = new ScrapeFetch();
		if (s == null) { r.Reason = "源为空"; return r; }
		r.Source = s.Name ?? "";
		r.Url = DrawSources.Expand(s.Url, s);

		// 缓存命中：补历史逐期取同一份数据，不重复下载
		Entry cached = null;
		lock (Cache)
		{
			Entry e;
			if (Cache.TryGetValue(r.Url, out e) && e != null && (DateTime.Now - e.At).TotalSeconds <= CacheSeconds)
				cached = e;
		}
		if (cached != null)
		{
			r.Ok = true;
			r.All.AddRange(cached.Rows);
			r.Rows = cached.Rows.Count;
			r.RawText = cached.Text;
			r.Attempts.Add(new ScrapeAttempt { Source = r.Source, Url = r.Url, Ok = true, Rows = r.Rows, Reason = "缓存", Ms = 0 });
			return r;
		}

		string lastReason = "";
		long elapsed = 0;
		for (int round = 0; round <= RetryPerSource; round++)
		{
			if (ct.IsCancellationRequested) throw new OperationCanceledException(ct);
			if (round > 0)
			{
				try { await Task.Delay(RetryDelayMs, ct).ConfigureAwait(false); }
				catch (OperationCanceledException) { throw; }
			}

			System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
			string text = null;
			string reason = "";
			try
			{
				text = await SourceScraper.FetchPageAsync(r.Url, ct).ConfigureAwait(false);
				if (string.IsNullOrWhiteSpace(text)) reason = "返回内容为空";
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				reason = Short(ex);
			}
			elapsed = sw.ElapsedMilliseconds;

			List<Draw> rows = null;
			if (reason.Length == 0)
			{
				try { rows = DrawStore.Parse(text); }
				catch (Exception ex) { reason = "解析异常：" + Short(ex); }
				if (reason.Length == 0 && (rows == null || rows.Count == 0)) reason = "解析不出开奖记录（源站格式变了？）";
			}

			if (reason.Length == 0 && rows != null && rows.Count > 0)
			{
				r.Ok = true;
				r.All.AddRange(rows);
				r.Rows = rows.Count;
				r.RawText = text ?? "";
				r.Ms = elapsed;
				r.Attempts.Add(new ScrapeAttempt { Source = r.Source, Url = r.Url, Ok = true, Rows = r.Rows, Ms = elapsed });
				lock (Cache)
				{
					Cache[r.Url] = new Entry { Rows = new List<Draw>(rows), Text = text ?? "", At = DateTime.Now };
				}
				ScrapeStats.Record(r.Source, true);
				ScrapeLog.Write(period, r.Source, "成功", elapsed, "取到 " + r.Rows + " 期" + (round > 0 ? "（第 " + (round + 1) + " 次尝试）" : ""));
				return r;
			}

			lastReason = reason.Length > 0 ? reason : "未知原因";
			r.Attempts.Add(new ScrapeAttempt { Source = r.Source, Url = r.Url, Ok = false, Reason = lastReason, Ms = elapsed });
		}

		r.Ok = false;
		r.Reason = lastReason;
		r.Ms = elapsed;
		ScrapeStats.Record(r.Source, false);
		ScrapeLog.Write(period, r.Source, "失败", elapsed, lastReason + "（已重试 " + RetryPerSource + " 次）");
		return r;
	}

	/// <summary>在一批记录里找「某一年 + 某一期」（期号每年从 001 重来，必须带年份比）。</summary>
	public static Draw FindPeriod(List<Draw> rows, int period, int year)
	{
		if (rows == null) return null;
		Draw hit = null;
		foreach (Draw d in rows)
		{
			if (d == null || string.IsNullOrEmpty(d.Date)) continue;
			if (d.Period != period) continue;
			int y = 0;
			try { if (d.Date.Length >= 4) int.TryParse(d.Date.Substring(0, 4), out y); }
			catch { }
			if (y != year) continue;
			if (hit == null || string.CompareOrdinal(d.Date, hit.Date) > 0) hit = d;
		}
		return hit;
	}

	/// <summary>
	/// 取「某一年的某一期」：换源 + 重试，返回那一期的记录（找不到返回 null，原因在 Fetch 里）。
	/// </summary>
	public static async Task<ScrapeFetch> FetchPeriodAsync(int period, int year, CancellationToken ct)
	{
		ScrapeFetch f = await FetchAllAsync(ct, period).ConfigureAwait(false);
		if (!f.Ok) return f;

		Draw hit = FindPeriod(f.All, period, year);
		if (hit == null)
		{
			ScrapeFetch miss = new ScrapeFetch { Source = f.Source, Url = f.Url, Rows = f.Rows, RawText = f.RawText };
			miss.Attempts.AddRange(f.Attempts);
			miss.Reason = "源上暂无 " + year + " 年第 " + period + " 期（最新 " + LatestText(f.All) + "）";
			ScrapeLog.Write(period, f.Source, "失败", f.Ms, miss.Reason);
			return miss;
		}

		ScrapeFetch ok = new ScrapeFetch { Ok = true, Source = f.Source, Url = f.Url, Rows = f.Rows, RawText = f.RawText, Ms = f.Ms };
		ok.All.Add(hit);
		ok.Attempts.AddRange(f.Attempts);
		return ok;
	}

	/// <summary>最新一期的一句话（写日志/报告用）。</summary>
	public static string LatestText(List<Draw> rows)
	{
		Draw latest = null;
		if (rows != null)
		{
			foreach (Draw d in rows)
			{
				if (d == null || string.IsNullOrEmpty(d.Date)) continue;
				if (latest == null
					|| string.CompareOrdinal(d.Date, latest.Date) > 0
					|| (string.CompareOrdinal(d.Date, latest.Date) == 0 && d.Period > latest.Period)) latest = d;
			}
		}
		return latest == null ? "无" : latest.Date + " 第" + latest.Period.ToString("000") + "期";
	}

	private static string Short(Exception ex)
	{
		Exception e = ex;
		while (e.InnerException != null) e = e.InnerException;
		string m = (e.Message ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
		if (string.IsNullOrEmpty(m)) m = e.GetType().Name;
		if (m.Length > 120) m = m.Substring(0, 120) + "…";
		return m;
	}
}
