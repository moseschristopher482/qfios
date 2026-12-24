using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using QFApp.Services;

namespace FanEditor;

/// <summary>随机出方案的选项。</summary>
internal sealed class RandomOptions
{
	public int Seed;                       // 0 = 不固定（用时钟）
	public int K = 48;                     // 随机几个参数
	public bool IncludeCustom;             // 含自定参数（81+）
	public ParamPoolInfo Pool = new ParamPoolInfo();

	public bool RandomClass;
	public int[] ClassPool;
	public bool PerStepClass;              // true = 每步各抽一个；false = 整批同一个

	public bool RandomItems;
	public int ItemsMin = 2;
	public int ItemsMax = 4;

	public bool RandomDuiCuo;
	public int DcMin = 5;
	public int DcMax = 20;
}

/// <summary>生成结果表里的一行。</summary>
internal sealed class GenRow
{
	public string File = "";
	public int Params;
	public string ClassName = "";
	public string Items = "";
	public string Dc = "";
	public string ParamsText = "";
}

/// <summary>
/// 随机（不重复）批量生成方案副本：
///   · 从 81 个基础参数（勾了自定参数再加 81+7*i+pos）里无重复抽 K 个，写进方案的参数表；
///   · 可选再随机 属性类 / 项数 / 对错期数；
///   · 每个副本的「参数集合 + 随机项」两两不重复（重复就重抽，最多 50 次）；
///   · 相同种子能复现同一批。
/// </summary>
internal static class RandomGen
{
	public const int MaxRetry = 50;

	public static List<GenRow> Generate(FanDoc src, string targetDir, int count, RandomOptions opt, out string error)
	{
		error = null;
		List<GenRow> rows = new List<GenRow>();
		if (src == null || src.Model == null) { error = "源方案没有打开"; return rows; }
		if (count <= 0) { error = "生成个数必须 > 0"; return rows; }
		int slot = BatchOps.FindParamSlot(src);
		if (slot < 0) { error = "这份方案没有查询参数表（anHead[6]=0），无法随机参数"; return rows; }
		if (opt.K <= 0) { error = "参数个数必须 > 0"; return rows; }

		int total = ParamPoolInfo.BaseCount;
		if (opt.IncludeCustom && opt.Pool != null && opt.Pool.CustomRecords > 0) total = opt.Pool.Total;
		if (opt.K > total) { error = "参数个数 " + opt.K + " 超过参数池上限 " + total; return rows; }

		try { Directory.CreateDirectory(targetDir); }
		catch (Exception ex) { error = "建目标目录失败：" + ex.Message; return rows; }

		Random rng = opt.Seed != 0 ? new Random(opt.Seed) : new Random(Environment.TickCount);
		HashSet<string> keys = new HashSet<string>();
		string stem = Path.GetFileNameWithoutExtension(src.FilePath);

		for (int i = 1; i <= count; i++)
		{
			List<int> ids = null;
			int cls = -1;
			int items = -1;
			int dc = -1;
			bool ok = false;
			for (int attempt = 0; attempt < MaxRetry; attempt++)
			{
				ids = BatchOps.PickDistinct(rng, opt.K, total);
				cls = (opt.RandomClass && opt.ClassPool != null && opt.ClassPool.Length > 0 && !opt.PerStepClass)
					? opt.ClassPool[rng.Next(opt.ClassPool.Length)] : -1;
				items = opt.RandomItems ? rng.Next(opt.ItemsMin, opt.ItemsMax + 1) : -1;
				dc = opt.RandomDuiCuo ? rng.Next(opt.DcMin, opt.DcMax + 1) : -1;
				string key = BatchOps.IdsKey(ids) + "|" + cls + "|" + items + "|" + dc;
				if (keys.Add(key)) { ok = true; break; }
			}
			if (!ok) { error = "连续 " + MaxRetry + " 次都抽到重复组合，请把参数个数调小或加大个数"; return rows; }

			string e;
			FanDoc d = FanDoc.FromBytes(src.Bytes, src.FilePath, out e);
			if (d == null) { error = "复制源方案失败：" + e; return rows; }
			if (!BatchOps.WriteParamIds(d, slot, ids, out e)) { error = "写参数表失败：" + e; return rows; }

			if (items >= 0) ApplyItems(d, items);
			if (dc >= 0) ApplyDuiCuo(d, dc);
			if (opt.RandomClass && opt.ClassPool != null && opt.ClassPool.Length > 0) ApplyClass(d, opt.ClassPool, opt.PerStepClass, cls, rng);

			string file = stem + "_随机" + i.ToString("000") + ".fan";
			string full = Path.Combine(targetDir, file);
			try { File.WriteAllBytes(full, d.Bytes); }
			catch (Exception ex) { error = "写文件失败：" + ex.Message; return rows; }

			// 写后立刻重读校验
			FanDoc re = FanDoc.Open(full, out e);
			if (re == null) { error = file + " 写后读不出来：" + e; return rows; }
			if (re.StepCount != src.StepCount) { error = file + " 步数变了：" + src.StepCount + "→" + re.StepCount; return rows; }
			List<int> got = BatchOps.ReadParamIds(re, slot);
			if (got.Count != opt.K) { error = file + " 参数个数 " + got.Count + "≠" + opt.K; return rows; }
			for (int k = 0; k < got.Count; k++)
			{
				if (got[k] < 0 || got[k] >= total) { error = file + " 参数 id " + got[k] + " 越界"; return rows; }
			}

			GenRow r = new GenRow { File = file, Params = got.Count, ParamsText = BatchOps.IdsKey(got) };
			if (opt.RandomClass) r.ClassName = opt.PerStepClass ? "(每步各抽)" : ActionCatalog.ClassName(cls);
			if (opt.RandomItems) r.Items = items.ToString();
			if (opt.RandomDuiCuo) r.Dc = dc.ToString();
			rows.Add(r);
		}
		return rows;
	}

	/// <summary>项数：设置公式项数步骤的 Help1 + 所有设置块的 [6]（存 N-1）。</summary>
	private static void ApplyItems(FanDoc d, int items)
	{
		List<int> steps = FindSteps(d, 1, 29);
		steps.AddRange(FindSteps(d, 1, 44));
		if (steps.Count > 0)
		{
			List<KeyValuePair<string, int>> f = new List<KeyValuePair<string, int>>();
			f.Add(new KeyValuePair<string, int>("help1", items));
			d.ApplyBatch(steps.ToArray(), f);
		}
		List<int> all = AllSteps(d);
		List<KeyValuePair<int, int>> setf = new List<KeyValuePair<int, int>>();
		setf.Add(new KeyValuePair<int, int>(6, items - 1));
		d.ApplySetFields(all.ToArray(), setf);
	}

	/// <summary>对错期数：设置第N级对错期数步骤的 Help2 + 各块 [41]（第1级）。</summary>
	private static void ApplyDuiCuo(FanDoc d, int dc)
	{
		List<int> steps = FindSteps(d, 1, 39);
		if (steps.Count > 0)
		{
			List<KeyValuePair<string, int>> f = new List<KeyValuePair<string, int>>();
			f.Add(new KeyValuePair<string, int>("help2", dc));
			d.ApplyBatch(steps.ToArray(), f);
		}
		List<int> all = AllSteps(d);
		List<KeyValuePair<int, int>> setf = new List<KeyValuePair<int, int>>();
		setf.Add(new KeyValuePair<int, int>(41, dc));
		d.ApplySetFields(all.ToArray(), setf);
	}

	/// <summary>属性类：设置公式属性步骤的 Help1 + 其设置块的 [3]。</summary>
	private static void ApplyClass(FanDoc d, int[] pool, bool perStep, int shared, Random rng)
	{
		List<int> steps = FindSteps(d, 1, 23);
		if (steps.Count == 0) return;
		Dictionary<int, int> blockCls = new Dictionary<int, int>();
		foreach (int si in steps)
		{
			int c = perStep ? pool[rng.Next(pool.Length)] : shared;
			if (c < 0) c = pool[0];
			d.SetField(si, "help1", c);
			DumpBlock(d, si);
		}
		foreach (int si in steps)
		{
			EdSetValue b = d.BlockOf(si);
			if (b == null) continue;
			int c = d.Node(si).WorkHelp1;
			FanTreeOp.WriteI32(d.Bytes, b.Offset + 3 * 4, c);
			blockCls[b.Index] = c;
		}
		d.Reload();
	}

	private static void DumpBlock(FanDoc d, int si) { }

	private static List<int> FindSteps(FanDoc d, int win, int act)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < d.StepCount; i++)
		{
			EdFanStep s = d.Node(i);
			if (s.Window == win && s.WorkType == act) list.Add(i);
		}
		return list;
	}

	private static List<int> AllSteps(FanDoc d)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < d.StepCount; i++) list.Add(i);
		return list;
	}
}
