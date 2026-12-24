using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using QFApp.Services;

namespace FanEditor
{
	/// <summary>目录级批量改步骤的选项（多个 .fan 一起改）。</summary>
	internal sealed class DirEditOptions
	{
		public string Dir = "";
		public bool Recursive;
		public readonly List<string> Files = new List<string>();
		public string OutDir = "";
		public bool Overwrite;
		public int Window = -1;      // 要改的动作类型
		public int Act = -1;

		// 设置块字段（null = 不改）
		public int? SetLevel;        // [2]
		public int? SetClass;        // [3]
		public int? SetItems;        // [6] 存 N-1，界面给 N
		public int? SetPeriods;      // [12]
		public int? SetDuiCuo;       // [41]
		public int? Help1;
		public int? Help2;

		// 参数表随机
		public bool RandomParams;
		public int KMin = 20;
		public int KMax = 48;
		public bool IncludeCustom;
		public int Seed;

		// 文本路径组（勾选才生效）
		public readonly TextPathOptions Text = new TextPathOptions();

		/// <summary>有没有「按动作类型改字段」的项（文本路径不算）。</summary>
		public bool HasFieldEdits
		{
			get
			{
				return SetLevel.HasValue || SetClass.HasValue || SetItems.HasValue
					|| SetPeriods.HasValue || SetDuiCuo.HasValue || Help1.HasValue || Help2.HasValue;
			}
		}

		public bool HasAny
		{
			get
			{
				return HasFieldEdits || RandomParams || Text.Any;
			}
		}
	}

	internal sealed class DirEditRow
	{
		public string File = "";
		public string Action = "";
		public int Step;
		public string Field = "";
		public string Old = "";
		public string New = "";
	}

	internal sealed class DirEditResult
	{
		public int Files;
		public int FilesChanged;
		public int Steps;
		public int Failed;
		public readonly List<DirEditRow> Rows = new List<DirEditRow>();
		public readonly List<string> Errors = new List<string>();
		/// <summary>文本路径的按文件汇总：(001).fan：6 步 → 00001…00006。</summary>
		public readonly List<string> TextSummaries = new List<string>();

		public string Summary
		{
			get { return "处理 " + Files + " 文件，改了 " + Steps + " 步（" + Rows.Count + " 处），失败 " + Failed; }
		}
	}

	/// <summary>目录级批量改步骤：把同一套改法套到多个 .fan 的同类步骤上（复用 BatchOps 的字段写入）。</summary>
	internal static class DirBatchEdit
	{
		/// <summary>汇总一批文件里实际出现的动作类型（最多扫前 200 个文件）。</summary>
		public static List<ActionTypeGroup> CollectActions(List<string> files, Action<int, int> progress)
		{
			Dictionary<int, ActionTypeGroup> map = new Dictionary<int, ActionTypeGroup>();
			int n = Math.Min(files.Count, 200);
			for (int i = 0; i < n; i++)
			{
				if (progress != null) progress(i + 1, n);
				FanDoc d = FanDoc.Open(files[i], out string err);
				if (d == null) continue;
				for (int s = 0; s < d.StepCount; s++)
				{
					EdFanStep st = d.Node(s);
					int key = st.Window * 1000 + st.WorkType;
					ActionTypeGroup g;
					if (!map.TryGetValue(key, out g)) { g = new ActionTypeGroup { Window = st.Window, Act = st.WorkType }; map[key] = g; }
					g.Count++;
				}
			}
			List<ActionTypeGroup> list = new List<ActionTypeGroup>(map.Values);
			list.Sort(delegate (ActionTypeGroup a, ActionTypeGroup b) { return b.Count.CompareTo(a.Count); });
			return list;
		}

		/// <summary>预览：算出要改多少文件多少步（不写盘）。</summary>
		public static DirEditResult Preview(DirEditOptions o)
		{
			DirEditResult res = new DirEditResult();
			res.Files = o.Files.Count;
			List<string> txts = o.Text.Any ? TextPath.ScanTxts(o.Text.TxtDir) : null;
			int cursor = 0;      // 分配 txt 的全局游标（跨文件不重复）
			for (int i = 0; i < o.Files.Count; i++)
			{
				FanDoc d = FanDoc.Open(o.Files[i], out string err);
				if (d == null) { res.Failed++; res.Errors.Add(Path.GetFileName(o.Files[i]) + "：" + err); continue; }
				bool touched = false;
				if (o.HasFieldEdits)
				{
					List<int> steps = MatchSteps(d, o);
					if (steps.Count > 0) { touched = true; AddRows(res, d, o.Files[i], steps, o, true); }
				}
				if (o.Text.Any) touched |= AddTextRows(res, d, o.Files[i], o.Text, txts, ref cursor, res.Errors);
				if (touched || o.RandomParams) res.FilesChanged++;
			}
			return res;
		}

		/// <summary>算一份方案的文本路径改动，塞进结果（不写盘）。返回有没有改动。</summary>
		private static bool AddTextRows(DirEditResult res, FanDoc d, string file, TextPathOptions t, List<string> txts,
			ref int cursor, List<string> errors)
		{
			int steps;
			string note;
			List<TextPathRow> rows = TextPath.PlanFile(d, file, t, txts, ref cursor, out steps, out note);
			if (!string.IsNullOrEmpty(note) && errors != null) errors.Add(Path.GetFileName(file) + "：" + note);
			if (steps > 0) res.TextSummaries.Add(TextPath.Summary(file, steps, rows));
			if (rows.Count == 0) return false;
			for (int i = 0; i < rows.Count; i++)
			{
				res.Rows.Add(new DirEditRow
				{
					File = rows[i].File,
					Action = rows[i].Action,
					Step = rows[i].Step,
					Field = "文本路径",
					Old = rows[i].Old,
					New = rows[i].New,
				});
			}
			res.Steps += rows.Count;
			return true;
		}

		private static List<int> MatchSteps(FanDoc d, DirEditOptions o)
		{
			List<int> list = new List<int>();
			for (int i = 0; i < d.StepCount; i++)
			{
				EdFanStep s = d.Node(i);
				if (o.Window >= 0 && s.Window != o.Window) continue;
				if (o.Act >= 0 && s.WorkType != o.Act) continue;
				list.Add(i);
			}
			return list;
		}

		private static void AddRows(DirEditResult res, FanDoc d, string file, List<int> steps, DirEditOptions o, bool previewOnly)
		{
			for (int i = 0; i < steps.Count; i++)
			{
				int si = steps[i];
				EdFanStep s = d.Node(si);
				EdSetValue b = d.BlockOf(si);
				if (b != null)
				{
					if (o.SetLevel.HasValue) res.Rows.Add(Row(file, s, si, "设置块[2] 公式级别", b.Fields[2].ToString(), o.SetLevel.Value.ToString()));
					if (o.SetClass.HasValue) res.Rows.Add(Row(file, s, si, "设置块[3] 属性类", ActionCatalog.ClassName(b.Fields[3]), ActionCatalog.ClassName(o.SetClass.Value)));
					if (o.SetItems.HasValue) res.Rows.Add(Row(file, s, si, "设置块[6] 项数", (b.Fields[6] + 1).ToString(), o.SetItems.Value.ToString()));
					if (o.SetPeriods.HasValue) res.Rows.Add(Row(file, s, si, "设置块[12] 分析期数", b.Fields[12].ToString(), o.SetPeriods.Value.ToString()));
					if (o.SetDuiCuo.HasValue) res.Rows.Add(Row(file, s, si, "设置块[41] 对错期数", b.Fields[41].ToString(), o.SetDuiCuo.Value.ToString()));
				}
				if (o.Help1.HasValue) res.Rows.Add(Row(file, s, si, "数字参数1", s.WorkHelp1.ToString(), o.Help1.Value.ToString()));
				if (o.Help2.HasValue) res.Rows.Add(Row(file, s, si, "数字参数2", s.WorkHelp2.ToString(), o.Help2.Value.ToString()));
				res.Steps++;
			}
		}

		private static DirEditRow Row(string file, EdFanStep s, int si, string field, string oldV, string newV)
		{
			return new DirEditRow
			{
				File = Path.GetFileName(file),
				Action = s.ClassName + "." + ActionCatalog.CleanName(s.ActionName),
				Step = si + 1,
				Field = field,
				Old = oldV,
				New = newV,
			};
		}

		/// <summary>执行：每个文件改内存 → 另存到 输出目录\批量改\（保留原文件名）；不生成 .bak。</summary>
		public static DirEditResult Run(DirEditOptions o, Action<int, int, string> progress)
		{
			DirEditResult res = new DirEditResult();
			res.Files = o.Files.Count;
			string outDir = string.IsNullOrEmpty(o.OutDir) ? Path.Combine(o.Dir, "批量改") : o.OutDir;
			try { Directory.CreateDirectory(outDir); } catch (Exception ex) { res.Errors.Add("建输出目录失败：" + ex.Message); return res; }

			int ca5 = o.IncludeCustom ? 0 : 0;
			int total = ParamTable.Total(ca5);
			if (o.KMax > total) o.KMax = total;
			Random rng = o.Seed != 0 ? new Random(o.Seed) : new Random(Environment.TickCount);
			HashSet<string> used = new HashSet<string>();
			List<string> txts = o.Text.Any ? TextPath.ScanTxts(o.Text.TxtDir) : null;
			int cursor = 0;      // 分配 txt 的全局游标（跨文件不重复）

			for (int i = 0; i < o.Files.Count; i++)
			{
				string src = o.Files[i];
				if (progress != null) progress(i + 1, o.Files.Count, Path.GetFileName(src));
				try
				{
					FanDoc d = FanDoc.Open(src, out string err);
					if (d == null) { res.Failed++; res.Errors.Add(Path.GetFileName(src) + "：" + err); continue; }
					bool changed = false;

					// 参数表随机（每个文件 K 各自随机，两两不同）
					if (o.RandomParams)
					{
						int slot = BatchOps.FindParamSlot(d);
						if (slot >= 0)
						{
							string key = null;
							for (int attempt = 0; attempt < 200; attempt++)
							{
								if (attempt > 0 && attempt % 50 == 0) rng = new Random(Environment.TickCount + attempt * 7919);
								int k, dc;
								List<int> ids = ParamTable.Pick(rng, o.KMin, o.KMax, true, total, out k, out dc);
								key = BatchOps.IdsKey(ids);
								if (used.Add(key)) { BatchOps.WriteParamIds(d, slot, ids, out err); changed = true; res.Steps++; break; }
							}
						}
					}

					if (o.HasFieldEdits)
					{
						List<int> steps = MatchSteps(d, o);
						if (steps.Count > 0)
						{
							AddRowsToResult(res, d, src, steps, o);
							List<KeyValuePair<int, int>> setFields = new List<KeyValuePair<int, int>>();
							if (o.SetLevel.HasValue) setFields.Add(new KeyValuePair<int, int>(2, o.SetLevel.Value));
							if (o.SetClass.HasValue) setFields.Add(new KeyValuePair<int, int>(3, o.SetClass.Value));
							if (o.SetItems.HasValue) setFields.Add(new KeyValuePair<int, int>(6, Math.Max(0, o.SetItems.Value - 1)));
							if (o.SetPeriods.HasValue) setFields.Add(new KeyValuePair<int, int>(12, o.SetPeriods.Value));
							if (o.SetDuiCuo.HasValue) setFields.Add(new KeyValuePair<int, int>(41, o.SetDuiCuo.Value));
							if (setFields.Count > 0) { d.ApplySetFields(steps.ToArray(), setFields); changed = true; }
							List<KeyValuePair<string, int>> fields = new List<KeyValuePair<string, int>>();
							if (o.Help1.HasValue) fields.Add(new KeyValuePair<string, int>("help1", o.Help1.Value));
							if (o.Help2.HasValue) fields.Add(new KeyValuePair<string, int>("help2", o.Help2.Value));
							if (fields.Count > 0) { d.ApplyBatch(steps.ToArray(), fields); changed = true; }
						}
					}

					// 文本路径组：只改文本槽，算完立刻写回内存
					if (o.Text.Any)
					{
						int tsteps;
						string note;
						List<TextPathRow> trows = TextPath.PlanFile(d, src, o.Text, txts, ref cursor, out tsteps, out note);
						if (!string.IsNullOrEmpty(note)) res.Errors.Add(Path.GetFileName(src) + "：" + note);
						if (tsteps > 0) res.TextSummaries.Add(TextPath.Summary(src, tsteps, trows));
						if (trows.Count > 0)
						{
							for (int k = 0; k < trows.Count; k++)
							{
								res.Rows.Add(new DirEditRow
								{
									File = trows[k].File,
									Action = trows[k].Action,
									Step = trows[k].Step,
									Field = "文本路径",
									Old = trows[k].Old,
									New = trows[k].New,
								});
							}
							string terr;
							int slots = TextPath.ApplyToDoc(d, trows, out terr);
							if (slots > 0) { changed = true; res.Steps += trows.Count; }
							else if (!string.IsNullOrEmpty(terr)) res.Errors.Add(Path.GetFileName(src) + "：" + terr);
						}
					}

					if (!changed) continue;
					string dst = o.Overwrite ? src : Path.Combine(outDir, Path.GetFileName(src));
					// 写盘统一走 FanGuard（计算期间会被拦下并记日志）
					if (!d.SaveGuarded(dst, out err)) { res.Failed++; res.Errors.Add(Path.GetFileName(dst) + "：" + err); continue; }
					res.FilesChanged++;
				}
				catch (Exception ex) { res.Failed++; res.Errors.Add(Path.GetFileName(src) + "：" + ex.Message); }
			}
			return res;
		}

		private static void AddRowsToResult(DirEditResult res, FanDoc d, string file, List<int> steps, DirEditOptions o)
		{
			for (int i = 0; i < steps.Count; i++)
			{
				int si = steps[i];
				EdFanStep s = d.Node(si);
				EdSetValue b = d.BlockOf(si);
				int n = 0;
				if (b != null)
				{
					if (o.SetLevel.HasValue) { res.Rows.Add(Row(file, s, si, "设置块[2] 公式级别", "→", o.SetLevel.Value.ToString())); n++; }
					if (o.SetClass.HasValue) { res.Rows.Add(Row(file, s, si, "设置块[3] 属性类", "→", ActionCatalog.ClassName(b.Fields[3]))); n++; }
					if (o.SetItems.HasValue) { res.Rows.Add(Row(file, s, si, "设置块[6] 项数", "→", (b.Fields[6] + 1).ToString())); n++; }
					if (o.SetPeriods.HasValue) { res.Rows.Add(Row(file, s, si, "设置块[12] 分析期数", "→", b.Fields[12].ToString())); n++; }
					if (o.SetDuiCuo.HasValue) { res.Rows.Add(Row(file, s, si, "设置块[41] 对错期数", "→", b.Fields[41].ToString())); n++; }
				}
				if (o.Help1.HasValue) { res.Rows.Add(Row(file, s, si, "数字参数1", "→", s.WorkHelp1.ToString())); n++; }
				if (o.Help2.HasValue) { res.Rows.Add(Row(file, s, si, "数字参数2", "→", s.WorkHelp2.ToString())); n++; }
				if (n > 0) res.Steps++;
			}
		}

		public static string WriteCsv(DirEditResult r, string path)
		{
			StringBuilder sb = new StringBuilder();
			sb.Append("文件,动作,步骤号,字段,旧值,新值\r\n");
			for (int i = 0; i < r.Rows.Count; i++)
			{
				DirEditRow x = r.Rows[i];
				sb.Append('"').Append(x.File).Append('"').Append(',')
				  .Append('"').Append(x.Action).Append('"').Append(',')
				  .Append(x.Step).Append(',')
				  .Append('"').Append(x.Field).Append('"').Append(',')
				  .Append('"').Append(x.Old).Append('"').Append(',')
				  .Append('"').Append(x.New).Append('"').Append("\r\n");
			}
			try { File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true)); return null; }
			catch (Exception ex) { return ex.Message; }
		}
	}
}
