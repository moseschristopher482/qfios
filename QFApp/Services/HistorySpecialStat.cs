using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QFApp.Services
{
	/// <summary>
	/// 历史特码统计：按最新开出的那一期往前取 N 期，统计特码出现的生肖 / 尾数，
	/// 输出「〖N次〗…」分组（用户重点看 0 次和 1 次）。
	/// 特码 = 第 7 个球（draws 里 Balls[6]），生肖按当年农历年表换算。
	/// </summary>
	public static class HistorySpecialStat
	{
		public const string ZodiacOrder = "鼠牛虎兔龙蛇马羊猴鸡狗猪";

		public sealed class Result
		{
			public int Periods;
			public int FromPeriod;      // 最早那一期
			public int ToPeriod;        // 最新那一期
			public Dictionary<string, int> Zodiac = new Dictionary<string, int>();
			public Dictionary<int, int> Tail = new Dictionary<int, int>();
			public Dictionary<int, int> Number = new Dictionary<int, int>();
			public List<string> Lines = new List<string>();
		}

		/// <summary>取最近 n 期（只算已开出、特码有效的期），做统计。</summary>
		public static Result Build(IList<Draw> rows, int n, string mode = "特码")
		{
			Result r = new Result();
			if (rows == null || rows.Count == 0 || n <= 0) return r;
			List<Draw> picked = new List<Draw>();
			for (int i = rows.Count - 1; i >= 0 && picked.Count < n; i--)
			{
				Draw d = rows[i];
				if (d == null || d.Balls == null || d.Balls.Length < 7) continue;
				int sp = d.Balls[6];
				if (sp < 1 || sp > 49) continue;
				picked.Add(d);
			}
			if (picked.Count == 0) return r;
			r.Periods = picked.Count;
			r.ToPeriod = PeriodNum(picked[0]);
			r.FromPeriod = PeriodNum(picked[picked.Count - 1]);
			foreach (char c in ZodiacOrder) r.Zodiac[c.ToString()] = 0;
			for (int i = 0; i < 10; i++) r.Tail[i] = 0;
			for (int i = 1; i <= 49; i++) r.Number[i] = 0;

			foreach (Draw d in picked)
			{
				int sp = d.Balls[6];
				r.Number[sp]++;
				r.Tail[sp % 10]++;
				string z = "";
				try { z = Zodiac345Store.SpecialZodiac(PeriodNum(d), YearNum(d)); } catch { }
				if (string.IsNullOrEmpty(z))
				{
					try { z = MxyEngine.ShengXiaoNames(MxyEngine.LunarYear(ParseDate(d)))[MxyEngine.ShengXiaoOf(sp) - 1]; } catch { }
				}
				if (!string.IsNullOrEmpty(z) && r.Zodiac.ContainsKey(z)) r.Zodiac[z]++;
			}

			StringBuilder sb = new StringBuilder();
			string md = (mode ?? "").Trim();
			bool zodiacMode = md == "生肖";
			sb.AppendLine("历史特码统计（" + (zodiacMode ? "生肖" : "特码") + "）：近 " + r.Periods + " 期（" + r.FromPeriod + " 期 → " + r.ToPeriod + " 期，按最新开出往前数）");
			sb.AppendLine("预测期：" + (r.ToPeriod + 1) + " 期（" + r.ToPeriod + " 期之后的下一个待开期）");
			// 用户要求：逐期开出的特码/生肖列表不显示，只保留统计分组
			if (zodiacMode)
			{
				AppendGroup(sb, "生肖", r.Zodiac.OrderBy(x => x.Value).ThenBy(x => ZodiacOrder.IndexOf(x.Key.Length > 0 ? x.Key[0] : '鼠')).ToList(), true);
			}
			else
			{
				AppendGroup(sb, "尾数", r.Tail.OrderBy(x => x.Value).ThenBy(x => x.Key).Select(x => new KeyValuePair<string, int>(x.Key + "尾", x.Value)).ToList(), true);
				AppendGroup(sb, "号码", r.Number.Where(x => x.Value > 0).OrderBy(x => x.Value).ThenBy(x => x.Key).Select(x => new KeyValuePair<string, int>(x.Key.ToString("00"), x.Value)).ToList(), true);
			}
			r.Lines = sb.ToString().Replace("\r", "").Split('\n').Where(s => s.Length > 0).ToList();
			return r;
		}

		private static void AppendGroup(StringBuilder sb, string title, List<KeyValuePair<string, int>> list, bool withZero)
		{
			if (list == null || list.Count == 0) return;
			sb.AppendLine("【" + title + "】");
			foreach (IGrouping<int, KeyValuePair<string, int>> g in list.GroupBy(x => x.Value).OrderBy(g2 => g2.Key))
			{
				if (g.Key == 0 && !withZero) continue;
				List<string> names = g.Select(x => x.Key).ToList();
				string tag = g.Key == 0 ? "0次（没开出过）" : g.Key + "次";
				sb.AppendLine("〖" + tag + "〗:" + string.Join(",", names) + ",(" + names.Count + "个)");
			}
		}

		private static int PeriodNum(Draw d)
		{
			try
			{
				int p;
				if (int.TryParse(DrawText.Period(d), out p)) return p;
			}
			catch { }
			return 0;
		}

		private static int YearNum(Draw d)
		{
			try
			{
				int y;
				if (d != null && !string.IsNullOrEmpty(d.Date) && d.Date.Length >= 4 && int.TryParse(d.Date.Substring(0, 4), out y)) return y;
			}
			catch { }
			return 0;
		}

		private static DateTime ParseDate(Draw d)
		{
			try
			{
				DateTime dt;
				if (d != null && !string.IsNullOrEmpty(d.Date) && DateTime.TryParse(d.Date, out dt)) return dt;
			}
			catch { }
			return DateTime.Now;
		}
	}
}
