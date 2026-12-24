using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using QFApp.Services;

namespace FanEditor
{
	internal sealed class CopyOptions
	{
		public string SourceDir = "";
		public string OutDir = "";
		public bool Recursive;
		public readonly List<string> Files = new List<string>();
		public int Copies = 1;
		public int NamingMode;                 // 0 原名_序号 / 1 原名_日期 / 2 原名_序号_日期 / 3 自定义
		public string Custom = "{name}_{index}";
		public int Digits = 3;
		public int Start = 1;
		public string Date = DateTime.Now.ToString("yyyyMMdd");
		public bool Overwrite;
		public bool Randomize;
		public int KMin = 20;
		public int KMax = 48;
		public bool RandomClass;
		public int[] ClassPool = new int[0];
		public bool PerStepClass = true;
		public bool RandomItems;
		public int ItemsMin = 2;
		public int ItemsMax = 4;
		public int Seed;
	}

	internal sealed class CopyItem
	{
		public string Src = "";
		public string Dst = "";
		public bool Exists;
	}

	internal sealed class CopyResult
	{
		public int Made;
		public int Skipped;
		public int Failed;
		public int Randomized;
		public readonly List<string> Errors = new List<string>();
	}

	/// <summary>
	/// 批量复制方案：按命名规则把选中的 .fan 复制 N 份到输出目录，可选「复制时随机化」
	/// （参数表随机 K 个 / 属性类随机 / 项数随机），同目录重名默认跳过。
	/// </summary>
	internal static class BatchCopy
	{
		public static List<string> ScanFans(string dir, bool recursive)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return list;
			try
			{
				SearchOption opt = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
				foreach (string f in Directory.EnumerateFiles(dir, "*.fan", opt))
				{
					if (f.IndexOf(".bak-", StringComparison.OrdinalIgnoreCase) >= 0) continue;
					list.Add(f);
				}
			}
			catch { }
			list.Sort(StringComparer.OrdinalIgnoreCase);
			return list;
		}

		public static string NameOf(string srcPath, int index, CopyOptions o)
		{
			string stem = Path.GetFileNameWithoutExtension(srcPath);
			string idx = (o.Start + index).ToString().PadLeft(Math.Max(1, o.Digits), '0');
			switch (o.NamingMode)
			{
				case 0: return idx + ".fan";
				case 1: return stem + "_" + idx + ".fan";
				case 2: return stem + "_" + idx + "_" + o.Date + ".fan";
				case 3:
					string p = string.IsNullOrEmpty(o.Custom) ? "{name}_{index}" : o.Custom;
					p = p.Replace("{name}", stem).Replace("{index}", idx).Replace("{date}", o.Date);
					if (!p.EndsWith(".fan", StringComparison.OrdinalIgnoreCase)) p += ".fan";
					return p;
				default: return stem + "_" + idx + ".fan";
			}
		}

		public static List<CopyItem> Plan(CopyOptions o)
		{
			List<CopyItem> list = new List<CopyItem>();
			for (int i = 0; i < o.Files.Count; i++)
			{
				for (int c = 0; c < Math.Max(1, o.Copies); c++)
				{
					int idx = i * Math.Max(1, o.Copies) + c;
					string dst = Path.Combine(o.OutDir, NameOf(o.Files[i], idx, o));
					list.Add(new CopyItem { Src = o.Files[i], Dst = dst, Exists = File.Exists(dst) });
				}
			}
			return list;
		}

		public static CopyResult Run(CopyOptions o, Action<int, int, string> progress)
		{
			CopyResult res = new CopyResult();
			List<CopyItem> plan = Plan(o);
			try { Directory.CreateDirectory(o.OutDir); }
			catch (Exception ex) { res.Errors.Add("建输出目录失败：" + ex.Message); return res; }
			Random rng = o.Seed != 0 ? new Random(o.Seed) : new Random(Environment.TickCount);
			HashSet<string> usedKeys = new HashSet<string>();
			for (int i = 0; i < plan.Count; i++)
			{
				CopyItem it = plan[i];
				if (progress != null) progress(i + 1, plan.Count, Path.GetFileName(it.Dst));
				if (it.Exists && !o.Overwrite) { res.Skipped++; continue; }
				try
				{
					if (!o.Randomize)
					{
						File.Copy(it.Src, it.Dst, o.Overwrite);
						res.Made++;
						continue;
					}
					FanDoc d = FanDoc.Open(it.Src, out string err);
					if (d == null) { res.Failed++; res.Errors.Add(Path.GetFileName(it.Src) + "：" + err); continue; }
					if (RandomizeDoc(d, o, rng, usedKeys)) res.Randomized++;
					string bak;
					if (!d.SaveTo(it.Dst, false, out bak, out err)) { res.Failed++; res.Errors.Add(Path.GetFileName(it.Dst) + "：" + err); continue; }
					res.Made++;
				}
				catch (Exception ex)
				{
					res.Failed++;
					res.Errors.Add(Path.GetFileName(it.Dst) + "：" + ex.Message);
				}
			}
			return res;
		}

		private static bool RandomizeDoc(FanDoc d, CopyOptions o, Random rng, HashSet<string> usedKeys)
		{
			bool did = false;
			int slot = BatchOps.FindParamSlot(d);
			if (slot >= 0)
			{
				int total = 81 + (o.RandomClass ? 0 : 0); // 参数池按基础 81（自定参数可在总面板里选）
				int min = Math.Max(1, Math.Min(o.KMin, total));
				int max = Math.Max(min, Math.Min(o.KMax, total));
				List<int> ids = null;
				string key = null;
				for (int retry = 0; retry < 20; retry++)
				{
					int k, dc;
					ids = ParamTable.Pick(rng, min, max, true, total, out k, out dc);
					key = BatchOps.IdsKey(ids) + "|" + (o.RandomClass ? "c" + rng.Next(1000) : "") + (o.RandomItems ? "i" : "");
					if (!usedKeys.Contains(key)) break;
				}
				usedKeys.Add(key);
				string err;
				if (BatchOps.WriteParamIds(d, slot, ids, out err)) did = true;
			}
			if (o.RandomClass && o.ClassPool != null && o.ClassPool.Length > 0)
			{
				List<int> steps = new List<int>();
				for (int i = 0; i < d.StepCount; i++)
				{
					EdFanStep s = d.Node(i);
					if (s.Window == 1 && s.WorkType == 23) steps.Add(i);
				}
				if (steps.Count > 0) { BatchOps.ApplyClassRandom(d, steps.ToArray(), o.ClassPool, o.PerStepClass, 0); did = true; }
			}
			if (o.RandomItems)
			{
				int items = rng.Next(Math.Max(1, o.ItemsMin), Math.Max(o.ItemsMin, o.ItemsMax) + 1);
				List<int> all = new List<int>();
				for (int i = 0; i < d.StepCount; i++) all.Add(i);
				List<KeyValuePair<int, int>> kv = new List<KeyValuePair<int, int>>();
				kv.Add(new KeyValuePair<int, int>(6, items - 1));
				if (d.ApplySetFields(all.ToArray(), kv)) did = true;
			}
			return did;
		}
	}
}
