using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

/// <summary>
/// 对比自检：用 MXY 原版那 10000 条公式 + 2022-06-20(0171期) 开奖数据，
/// 看 App 算出的 〖k次〗 分布是否与 MXY 屏幕上的完全一致。
/// </summary>
public static class SelfTest
{
	// 2022-06-20 0171期（老澳，落球序）；上期数 171
	private static readonly int[] Balls = { 9, 42, 20, 30, 27, 16, 49 };

	public static async Task<string> RunAsync()
	{
		StringBuilder log = new StringBuilder();

		string formulas = await ReadAsync("qf/selfcheck_formulas.txt");
		string expected = await ReadAsync("qf/selfcheck_expected.txt");

		string[] lines = formulas.Split('\n');
		List<int[]> pool = new List<int[]>();
		foreach (string raw in lines)
		{
			string line = raw.Trim();
			if (line.Length == 0) continue;
			string[] parts = line.Split('+');
			int[] terms = new int[parts.Length];
			bool ok = true;
			for (int i = 0; i < parts.Length; i++)
			{
				string p = parts[i].Trim();
				if (p.Length == 0) { ok = false; break; }
				if (int.TryParse(p, out int constVal))
				{
					// 常量单独处理，这里先记为 -1 占位
					terms[i] = -1;
					continue;
				}
				if (!TryIdx(p, out terms[i])) { ok = false; break; }
			}
			if (ok) pool.Add(terms);
		}
		log.AppendLine("样例公式: " + pool.Count + " 条");
		if (pool.Count == 0) return log.AppendLine("样例公式读取失败").ToString();

		int total = 0;
		foreach (int n in Balls) total += n;
		int[] attrs = MxyEngine.Attributes(Balls, true, 171, 171, 2022, 6, 20);

		int[] results = new int[pool.Count];
		for (int i = 0; i < pool.Count; i++)
		{
			int s = 1;                       // 样例常量固定为 01
			int[] t = pool[i];
			for (int k = 0; k < t.Length; k++)
			{
				if (t[k] >= 0) s += attrs[t[k]];
			}
			int r = s % 49;
			results[i] = r == 0 ? 49 : r;
		}

		int[] sel = MxyEngine.Synthesize(results, 10, 3);
		int sum = 0, max = 0;
		for (int n = 1; n <= 49; n++)
		{
			sum += sel[n];
			if (sel[n] > max) max = sel[n];
		}
		log.AppendLine("App 计算: 合计 " + sum + " 次，最大 " + max + " 次");

		Dictionary<int, int> exp = ParseExpected(expected);
		int diff = 0;
		StringBuilder detail = new StringBuilder();
		for (int n = 1; n <= 49; n++)
		{
			int want;
			exp.TryGetValue(n, out want);
			if (want != sel[n])
			{
				diff++;
				if (diff <= 6) detail.Append("  号" + n.ToString("00") + " 原版 " + want + " / App " + sel[n] + "\n");
			}
		}
		log.AppendLine("期望: 合计 " + Sum(exp) + " 次，最大 " + Max(exp) + " 次");
		if (diff == 0)
		{
			log.AppendLine();
			log.AppendLine("✅ 完全一致：49 个号码的次数全部相同");
		}
		else
		{
			log.AppendLine();
			log.AppendLine("❌ 不一致的号码数: " + diff);
			log.Append(detail);
		}
		return log.ToString();
	}

	private static int Sum(Dictionary<int, int> d)
	{
		int s = 0;
		foreach (var kv in d) s += kv.Value;
		return s;
	}

	private static int Max(Dictionary<int, int> d)
	{
		int m = 0;
		foreach (var kv in d) if (kv.Value > m) m = kv.Value;
		return m;
	}

	private static Dictionary<int, int> ParseExpected(string text)
	{
		Dictionary<int, int> map = new Dictionary<int, int>();
		foreach (string raw in text.Split('\n'))
		{
			string line = raw.Trim();
			if (!line.StartsWith("〖")) continue;
			int p1 = line.IndexOf('〗');
			if (p1 < 0) continue;
			int colon = line.IndexOf(':', p1);
			if (colon < 0) continue;
			int end = line.IndexOf("(", colon);
			if (end < 0) end = line.Length;
			string times = line.Substring(0, p1).Replace("〖", "").Replace("次", "");
			int k;
			if (!int.TryParse(times, out k)) continue;
			string nums = line.Substring(colon + 1, end - colon - 1).TrimEnd(',', ' ');
			foreach (string part in nums.Split(','))
			{
				string q = part.Trim();
				if (q.Length == 0) continue;
				int n;
				if (int.TryParse(q, out n)) map[n] = k;
			}
		}
		return map;
	}

	private static bool TryIdx(string name, out int idx)
	{
		return MxyEngine.TryIdx(name, out idx);
	}

	private static async Task<string> ReadAsync(string path)
	{
		using System.IO.Stream stream = await FileSystem.OpenAppPackageFileAsync(path);
		using System.IO.StreamReader reader = new System.IO.StreamReader(stream);
		return await reader.ReadToEndAsync();
	}
}
