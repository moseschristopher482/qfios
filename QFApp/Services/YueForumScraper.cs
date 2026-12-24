using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services
{
	/// <summary>
	/// 49论坛（wzzbuo.yuemeijie.com）JSON 接口抓取：
	///   榜单 topRank → 拿到每个用户的 userId / predictionTypeId；
	///   详情 prediction/detail → 逐条预测（period / detailList[0].value 就是生肖或尾数）。
	/// 只取目标期的预测，按生肖/尾数汇总。接口与字段由用户抓包（2026-12-14）确认。
	/// </summary>
	public static class YueForumScraper
	{
		public const string Host = "https://wzzbuo.yuemeijie.com";
		private static readonly HttpClient Http = CreateClient();

		private static HttpClient CreateClient()
		{
			HttpClient c = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
			try
			{
				c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent",
					"Mozilla/5.0 (iPhone; CPU iPhone OS 15_4_1 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/15.4.1 Mobile/15E148 Safari/604.1");
				c.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json, text/plain, */*");
				c.DefaultRequestHeaders.TryAddWithoutValidation("Referer", Host + "/");
			}
			catch { }
			return c;
		}

		public sealed class Entry
		{
			public string Nick = "";
			public long UserId;
			public int TypeId;
			public string TypeName = "";
			public int Period;
			public List<string> Values = new List<string>();
		}

		/// <summary>拉一页榜单（pageSize 最大 50）。</summary>
		public static async Task<List<(string Nick, long UserId, int TypeId, string TypeName, string Title)>> TopRankAsync(
			int lotteryType, int pageNum, int pageSize, CancellationToken ct)
		{
			List<(string, long, int, string, string)> list = new List<(string, long, int, string, string)>();
			string url = Host + "/forums/h5/prediction/topRank?lotteryType=" + lotteryType
				+ "&type=0&predictionTypeId=0&pageNum=" + pageNum + "&pageSize=" + pageSize;
			string json = await GetAsync(url, ct);
			using (JsonDocument doc = JsonDocument.Parse(json))
			{
				JsonElement data;
				if (!doc.RootElement.TryGetProperty("data", out data) || data.ValueKind != JsonValueKind.Array) return list;
				foreach (JsonElement group in data.EnumerateArray())
				{
					JsonElement arr;
					if (!group.TryGetProperty("list", out arr) || arr.ValueKind != JsonValueKind.Array) continue;
					foreach (JsonElement it in arr.EnumerateArray())
					{
						string nick = Str(it, "nickname");
						long uid = Long(it, "userId");
						int tid = (int)Long(it, "predictionTypeId");
						string title = Str(it, "title");
						string tname = "";
						int p = title.IndexOf("澳门六合彩");
						if (p >= 0) tname = title.Substring(p + 5).Trim();
						if (uid <= 0 || tid <= 0) continue;
						list.Add((nick, uid, tid, tname, title));
					}
				}
			}
			return list;
		}

		/// <summary>拉某个用户的全部历史预测，只保留目标期。</summary>
		public static async Task<Entry> UserPeriodAsync(string nick, long userId, int typeId, string typeName, int period, CancellationToken ct)
		{
			string url = Host + "/forums/h5/prediction/prediction/detail?pageNum=1&pageSize=15&predictionTypeId="
				+ typeId + "&userId=" + userId + "&lotteryType=2";
			string json = await GetAsync(url, ct);
			using (JsonDocument doc = JsonDocument.Parse(json))
			{
				JsonElement data, rows;
				if (!doc.RootElement.TryGetProperty("data", out data)) return null;
				if (!data.TryGetProperty("list", out rows) || rows.ValueKind != JsonValueKind.Array) return null;
				foreach (JsonElement it in rows.EnumerateArray())
				{
					if ((int)Long(it, "period") != period) continue;
					Entry e = new Entry { Nick = nick, UserId = userId, TypeId = typeId, TypeName = typeName, Period = period };
					JsonElement dl;
					if (it.TryGetProperty("detailList", out dl) && dl.ValueKind == JsonValueKind.Array)
					{
						foreach (JsonElement one in dl.EnumerateArray())
						{
							JsonElement vals;
							if (one.TryGetProperty("value", out vals) && vals.ValueKind == JsonValueKind.Array)
								foreach (JsonElement v in vals.EnumerateArray())
									if (v.ValueKind == JsonValueKind.String) e.Values.Add(v.GetString());
							break;
						}
					}
					return e;
				}
			}
			return null;
		}

		/// <summary>
		/// 抓某个类型名（如「九肖中特」）在目标期的全部预测。
		/// </summary>
		public static async Task<SourceResult> FetchAsync(string typeName, int period, int pages,
			IProgress<string> progress, CancellationToken ct)
		{
			SourceResult sr = new SourceResult { Name = "49论坛 · " + typeName, Kind = typeName, IsListSource = true };
			List<(string Nick, long UserId, int TypeId, string TypeName, string Title)> users =
				new List<(string, long, int, string, string)>();
			for (int p = 1; p <= Math.Max(1, pages); p++)
			{
				ct.ThrowIfCancellationRequested();
				progress?.Report("49论坛：取榜单第 " + p + " 页");
				List<(string, long, int, string, string)> one = await TopRankAsync(2, p, 50, ct);
				if (one.Count == 0) break;
				users.AddRange(one);
				if (users.Count >= 200) break;
			}
			List<(string Nick, long UserId, int TypeId)> picked = new List<(string, long, int)>();
			foreach (var u in users)
				if (typeName.Length == 0 || u.TypeName == typeName) picked.Add((u.Nick, u.UserId, u.TypeId));
			if (picked.Count > 200) picked = picked.Take(200).ToList();
			sr.EntryCount = picked.Count;
			int done = 0;
			foreach (var u in picked)
			{
				ct.ThrowIfCancellationRequested();
				progress?.Report("49论坛：" + (++done) + "/" + picked.Count + " " + u.Nick);
				try
				{
					Entry e = await UserPeriodAsync(u.Nick, u.UserId, u.TypeId, typeName, period, ct);
					if (e == null) { sr.Fails.Add(new StatFail { Source = u.Nick, Period = period, Reason = "没有 " + period + " 期" }); continue; }
					if (e.Values.Count == 0) { sr.Fails.Add(new StatFail { Source = u.Nick, Period = period, Reason = "该期没有预测内容" }); continue; }
					foreach (string v in e.Values)
					{
						sr.Rows.Add(new StatRow { Source = u.Nick, Period = period, Value = v, Title = typeName });
					}
				}
				catch (OperationCanceledException) { throw; }
				catch (Exception ex) { sr.Fails.Add(new StatFail { Source = u.Nick, Period = period, Reason = ex.Message }); }
			}
			sr.MarkerSeen = sr.Rows.Count > 0;
			return sr;
		}

		private static async Task<string> GetAsync(string url, CancellationToken ct)
		{
			using (HttpResponseMessage resp = await Http.GetAsync(url, ct).ConfigureAwait(false))
			{
				string body = await resp.Content.ReadAsStringAsync(ct).ConfigureAwait(false);
				if (!resp.IsSuccessStatusCode) throw new Exception("HTTP " + (int)resp.StatusCode);
				return body;
			}
		}

		private static string Str(JsonElement e, string name)
		{
			JsonElement v;
			return e.TryGetProperty(name, out v) && v.ValueKind == JsonValueKind.String ? (v.GetString() ?? "") : "";
		}

		private static long Long(JsonElement e, string name)
		{
			JsonElement v;
			if (!e.TryGetProperty(name, out v)) return 0;
			if (v.ValueKind == JsonValueKind.Number) return v.GetInt64();
			long n;
			return v.ValueKind == JsonValueKind.String && long.TryParse(v.GetString(), out n) ? n : 0;
		}
	}
}
