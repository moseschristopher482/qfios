using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace QFApp.Services
{
	/// <summary>
	/// 随机特围生成：每次从 01~49 里随机取 42 个不重复号码（一组特围），
	/// 生成 N 组后统计每个号码被选中的次数，输出〖N次〗分组（次数越多越"热"）。
	/// 纯随机，不受历史数据影响；随机源用 Random.Shared（足够用，不做密码学保证）。
	/// </summary>
	public static class Random42Stat
	{
		public const int PoolSize = 49;
		public const int GroupSize = 42;

		public sealed class Result
		{
			public int Groups;
			public Dictionary<int, int> Count = new Dictionary<int, int>();
			public List<string> Lines = new List<string>();
			public List<string> Sample = new List<string>();   // 前 5 组，便于核对
		}

		public static Result Build(int groups)
		{
			Result r = new Result();
			if (groups < 1) groups = 1;
			if (groups > 20000) groups = 20000;
			r.Groups = groups;
			for (int i = 1; i <= PoolSize; i++) r.Count[i] = 0;
			int[] pool = Enumerable.Range(1, PoolSize).ToArray();
			for (int g = 0; g < groups; g++)
			{
				// 洗牌前 42 个 = 随机 42 码
				for (int i = 0; i < GroupSize; i++)
				{
					int j = Random.Shared.Next(i, PoolSize);
					int t = pool[i]; pool[i] = pool[j]; pool[j] = t;
				}
				List<int> pick = new List<int>();
				for (int i = 0; i < GroupSize; i++)
				{
					r.Count[pool[i]]++;
					pick.Add(pool[i]);
				}
				if (r.Sample.Count < 5)
					r.Sample.Add("第 " + (g + 1) + " 组：" + string.Join(",", pick.OrderBy(x => x).Select(x => x.ToString("00"))));
			}

			StringBuilder sb = new StringBuilder();
			sb.AppendLine("随机特围统计：" + r.Groups + " 组 × 每组 " + GroupSize + " 码（01~49 随机，不重复）");
			foreach (IGrouping<int, KeyValuePair<int, int>> grp in r.Count.GroupBy(x => x.Value).OrderByDescending(g => g.Key))
			{
				List<int> nums = grp.Select(x => x.Key).OrderBy(x => x).ToList();
				sb.AppendLine("〖" + grp.Key + "次〗:" + string.Join(",", nums.Select(n => n.ToString("00"))) + ",(" + nums.Count + "码)");
			}
			sb.AppendLine();
			sb.AppendLine("前 5 组明细：");
			foreach (string s in r.Sample) sb.AppendLine(s);
			r.Lines = sb.ToString().Replace("\r", "").Split('\n').Where(s => s.Length > 0).ToList();
			return r;
		}
	}
}
