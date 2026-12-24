using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using QFApp.Services;

namespace FanEditor
{
	internal sealed class DirRandomOptions
	{
		public string Dir = "";
		public bool Recursive;
		public readonly List<string> Files = new List<string>();
		public string OutDir = "";
		public bool Overwrite;
		public int KMin = 20;
		public int KMax = 48;
		public bool Distinct = true;
		public bool IncludeCustom;
		public string Ca5Path = "";
		public int Seed;
		public bool RandomClass;
		public int[] ClassPool = new int[0];
		public bool PerStepClass = true;
		public bool RandomItems;
		public int ItemsMin = 2;
		public int ItemsMax = 4;
	}

	internal sealed class DirRandomResult
	{
		public int Total;
		public int Made;
		public int Failed;
		public readonly List<string> Errors = new List<string>();
		public readonly List<string> Ks = new List<string>();     // 每个文件的 K（用于摘要）
		public string Summary
		{
			get
			{
				return "处理 " + Total + " 个文件，成功 " + Made + "，失败 " + Failed
					+ (Ks.Count > 0 ? "（K 分别：" + string.Join("/", Ks.ToArray()) + "）" : "");
			}
		}
	}

	/// <summary>
	/// 目录批量随机参数：对已有 .fan 逐个随机一张参数表（K 在范围内），
	/// 默认另存到「输出目录\随机参数\」保留原文件名；各文件参数组合两两不同（重复重抽，最多 50 次）。
	/// </summary>
	internal static class DirRandom
	{
		public const int MaxRetry = 50;

		public static List<string> Scan(string dir, bool recursive)
		{
			return BatchCopy.ScanFans(dir, recursive);
		}

		public static string DefaultOut(string dir)
		{
			string b = string.IsNullOrEmpty(dir) ? AppIni.Fallback("") : dir;
			return Path.Combine(b, "随机参数");
		}

		public static DirRandomResult Run(DirRandomOptions o, Action<int, int, string> progress)
		{
			DirRandomResult res = new DirRandomResult();
			res.Total = o.Files.Count;
			string outDir = string.IsNullOrEmpty(o.OutDir) ? DefaultOut(o.Dir) : o.OutDir;
			try { Directory.CreateDirectory(outDir); } catch (Exception ex) { res.Errors.Add("建输出目录失败：" + ex.Message); return res; }

			int ca5 = o.IncludeCustom ? ParamTable.Ca5ValidRecords(string.IsNullOrEmpty(o.Ca5Path) ? ParamTable.GuessCa5(o.Files.Count > 0 ? o.Files[0] : "") : o.Ca5Path) : 0;
			int total = ParamTable.Total(ca5);
			if (o.KMax > total) o.KMax = total;
			if (o.KMin < 1) o.KMin = 1;
			if (o.KMax < o.KMin) o.KMax = o.KMin;

			Random rng = o.Seed != 0 ? new Random(o.Seed) : new Random(Environment.TickCount);
			HashSet<string> used = new HashSet<string>();

			for (int i = 0; i < o.Files.Count; i++)
			{
				string src = o.Files[i];
				if (progress != null) progress(i + 1, o.Files.Count, Path.GetFileName(src));
				try
				{
					FanDoc d = FanDoc.Open(src, out string err);
					if (d == null) { res.Failed++; res.Errors.Add(Path.GetFileName(src) + "：" + err); continue; }
					int slot = BatchOps.FindParamSlot(d);
					if (slot < 0) { res.Failed++; res.Errors.Add(Path.GetFileName(src) + "：没有参数表"); continue; }

					List<int> ids = null;
					int k = 0, dc = 0;
					int cls = -1, items = -1;
					bool ok = false;
					for (int attempt = 0; attempt < MaxRetry; attempt++)
					{
						ids = ParamTable.Pick(rng, o.KMin, o.KMax, o.Distinct, total, out k, out dc);
						cls = (o.RandomClass && o.ClassPool != null && o.ClassPool.Length > 0 && !o.PerStepClass)
							? o.ClassPool[rng.Next(o.ClassPool.Length)] : -1;
						items = o.RandomItems ? rng.Next(o.ItemsMin, o.ItemsMax + 1) : -1;
						string key = BatchOps.IdsKey(ids) + "|" + cls + "|" + items;
						if (used.Add(key)) { ok = true; break; }
					}
					if (!ok) { res.Failed++; res.Errors.Add(Path.GetFileName(src) + "：连续 " + MaxRetry + " 次抽到重复组合（把 K 范围调大些）"); continue; }

					if (!BatchOps.WriteParamIds(d, slot, ids, out err)) { res.Failed++; res.Errors.Add(Path.GetFileName(src) + "：写参数表失败 " + err); continue; }
					if (o.RandomClass && o.ClassPool != null && o.ClassPool.Length > 0)
					{
						List<int> steps = new List<int>();
						for (int x = 0; x < d.StepCount; x++) { EdFanStep s = d.Node(x); if (s.Window == 1 && s.WorkType == 23) steps.Add(x); }
						if (steps.Count > 0) BatchOps.ApplyClassRandom(d, steps.ToArray(), o.ClassPool, o.PerStepClass, 0);
					}
					if (o.RandomItems)
					{
						List<int> all = new List<int>();
						for (int x = 0; x < d.StepCount; x++) all.Add(x);
						List<KeyValuePair<int, int>> kv = new List<KeyValuePair<int, int>>();
						kv.Add(new KeyValuePair<int, int>(6, items - 1));
						d.ApplySetFields(all.ToArray(), kv);
					}

					string dst = o.Overwrite ? src : Path.Combine(outDir, Path.GetFileName(src));
					string bak;
					if (!d.SaveTo(dst, false, out bak, out err)) { res.Failed++; res.Errors.Add(Path.GetFileName(dst) + "：" + err); continue; }
					res.Made++;
					res.Ks.Add(ids.Count.ToString());
				}
				catch (Exception ex)
				{
					res.Failed++;
					res.Errors.Add(Path.GetFileName(src) + "：" + ex.Message);
				}
			}
			return res;
		}
	}
}
