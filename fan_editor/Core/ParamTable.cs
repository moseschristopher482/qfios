using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FanEditor;

/// <summary>
/// 方案里的「查询参数表」（1024 字节/槽，byte[id]=1 表示勾选）。
///
/// id 空间（源码 g_nXyCanshuTotal = 81 + 自定参数条数 × 7）：
///   0..80  = 81 个基础参数（pyindex81：平码一..期数合，见 BaseNames）
///   81..   = 自定参数：81 + 7*q + p（q = 第几条，p = 位置 0..5 一..六 / 6 特）
/// </summary>
internal static class ParamTable
{
	public const int BaseCount = 81;
	public const int PositionsPer = 7;
	public const int RecordSize = 720;      // XYCANSHU_RECORD2

	private static readonly string[] CN = { "一", "二", "三", "四", "五", "六" };

	/// <summary>81 个基础参数的名称（顺序与源码 m_XyElementNameDA1 一致，下标就是原版编号）。</summary>
	public static readonly string[] BaseNames = BuildBaseNames();

	private static string[] BuildBaseNames()
	{
		List<string> n = new List<string>(BaseCount);
		for (int i = 0; i < CN.Length; i++) n.Add("平码" + CN[i]);           // 0-5
		n.Add("特码数"); n.Add("总分数"); n.Add("上期数");                     // 6-8
		n.Add("开奖年"); n.Add("开奖月"); n.Add("开奖日");                     // 9-11
		for (int i = 0; i < CN.Length; i++) n.Add(CN[i] + "合尾");           // 12-17
		n.Add("特合尾"); n.Add("总合尾"); n.Add("期合尾");                     // 18-20
		for (int i = 0; i < CN.Length; i++) n.Add("平" + CN[i] + "尾");       // 21-26
		n.Add("特码尾"); n.Add("总分尾"); n.Add("期数尾");                     // 27-29
		for (int i = 0; i < CN.Length; i++) n.Add("平" + CN[i] + "肖");       // 30-35
		n.Add("特码肖");                                                      // 36
		for (int i = 0; i < CN.Length; i++) n.Add(CN[i] + "肖位");            // 37-42
		n.Add("特肖位");                                                      // 43
		for (int i = 0; i < CN.Length; i++) n.Add("平" + CN[i] + "段");       // 44-49
		n.Add("特码段");                                                      // 50
		for (int i = 0; i < CN.Length; i++) n.Add("平" + CN[i] + "头");       // 51-56
		n.Add("特码头");                                                      // 57
		for (int i = 0; i < CN.Length; i++) n.Add(CN[i] + "五行");            // 58-63
		n.Add("特五行");                                                      // 64
		for (int i = 0; i < CN.Length; i++) n.Add("平" + CN[i] + "波");       // 65-70
		n.Add("特码波");                                                      // 71
		for (int i = 0; i < CN.Length; i++) n.Add("平" + CN[i] + "合");       // 72-77
		n.Add("特码合"); n.Add("总分合"); n.Add("期数合");                     // 78-80
		return n.ToArray();
	}

	public static string PosName(int p)
	{
		if (p >= 0 && p < CN.Length) return CN[p];
		return "特";
	}

	public static string Name(int id)
	{
		if (id >= 0 && id < BaseNames.Length) return BaseNames[id];
		int q = (id - BaseCount) / PositionsPer;
		int p = (id - BaseCount) % PositionsPer;
		return "自定参数" + (q + 1) + "·" + PosName(p) + "（id " + id + "）";
	}

	/// <summary>自定参数条数：按源码判据（每条 720 字节，首 4 字节 = 模数，2..49 才算有效条）。</summary>
	public static int Ca5ValidRecords(string ca5Path)
	{
		if (string.IsNullOrEmpty(ca5Path) || !File.Exists(ca5Path)) return 0;
		try
		{
			byte[] all = File.ReadAllBytes(ca5Path);
			int n = 0;
			for (int off = 0; off + RecordSize <= all.Length; off += RecordSize)
			{
				int mo = BitConverter.ToInt32(all, off);
				if (mo > 1 && mo < 50) n++;
			}
			return n;
		}
		catch
		{
			return 0;
		}
	}

	/// <summary>参数池总项数（81 基础 + 自定条数×7）。</summary>
	public static int Total(int ca5ValidRecords)
	{
		return BaseCount + Math.Max(0, ca5ValidRecords) * PositionsPer;
	}

	/// <summary>从 0..total-1 里随机一次：k 在 [min,max] 内随机；distinct=true 不重复抽样。</summary>
	public static List<int> Pick(Random rng, int min, int max, bool distinct, int total, out int k, out int distinctCount)
	{
		if (min < 1) min = 1;
		if (max > total) max = total;
		if (max < min) max = min;
		k = rng.Next(min, max + 1);
		List<int> ids = new List<int>();
		if (distinct)
		{
			List<int> all = new List<int>(total);
			for (int i = 0; i < total; i++) all.Add(i);
			for (int i = 0; i < k && i < total; i++)
			{
				int j = rng.Next(i, total);
				int t = all[i];
				all[i] = all[j];
				all[j] = t;
				ids.Add(all[i]);
			}
			ids.Sort();
		}
		else
		{
			HashSet<int> set = new HashSet<int>();
			for (int i = 0; i < k; i++) set.Add(rng.Next(total));
			ids.AddRange(set);
			ids.Sort();
		}
		distinctCount = ids.Count;
		return ids;
	}

	/// <summary>「前 N 项名字」的展示文本。</summary>
	public static string Describe(IList<int> ids, int maxNames)
	{
		if (ids == null || ids.Count == 0) return "（没有勾选任何参数）";
		StringBuilder sb = new StringBuilder();
		int n = Math.Min(ids.Count, maxNames);
		for (int i = 0; i < n; i++)
		{
			if (i > 0) sb.Append("、");
			sb.Append(Name(ids[i]));
		}
		if (ids.Count > n) sb.Append(" …（共 ").Append(ids.Count).Append(" 项）");
		return sb.ToString();
	}

	/// <summary>从方案文件往上找 自定参数.ca5（最多 5 层，也在同级 XY 子目录里找）。</summary>
	public static string GuessCa5(string fanPath)
	{
		try
		{
			string dir = Path.GetDirectoryName(fanPath);
			if (string.IsNullOrEmpty(dir)) return null;
			DirectoryInfo d = new DirectoryInfo(dir);
			for (int up = 0; up < 5 && d != null; up++)
			{
				string direct = Path.Combine(d.FullName, "自定参数.ca5");
				if (File.Exists(direct)) return direct;
				string[] subs = Directory.GetDirectories(d.FullName);
				for (int i = 0; i < subs.Length; i++)
				{
					string f = Path.Combine(subs[i], "自定参数.ca5");
					if (File.Exists(f)) return f;
				}
				d = d.Parent;
			}
		}
		catch
		{
		}
		return null;
	}
}
