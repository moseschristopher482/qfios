using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using QFApp.Services;

namespace FanEditor
{
	/// <summary>「文本路径」这一组的勾选项（全部只改文本参数里的文件路径）。</summary>
	internal sealed class TextPathOptions
	{
		public bool Prefix;                 // 替换目录前缀
		public string OldPrefix = "";
		public string NewPrefix = "";

		public bool Keyword;                // 替换关键字
		public string OldWord = "";
		public string NewWord = "";

		public bool Ext;                    // 替换扩展名
		public string OldExt = "";
		public string NewExt = "";

		public bool Renumber;               // 按序号连续编号（每个文件内从 00001 起）

		public bool AssignTxt;              // 按目录分配 txt（每文件 N 个，跨文件不重复）
		public string TxtDir = "";

		public bool Any
		{
			get { return Prefix || Keyword || Ext || Renumber || AssignTxt; }
		}
	}

	internal sealed class TextPathRow
	{
		public string File = "";
		public string Action = "";
		public int Step;        // 1 基
		public int Slot;
		public string Old = "";
		public string New = "";
	}

	/// <summary>
	/// 文本路径批量改（目录批量改步骤里的「文本路径」组）：
	///   替换目录前缀 / 替换关键字 / 替换扩展名 / 按序号连续编号 / 按目录分配 txt。
	/// 只动「文本参数里看起来是文件路径」的槽，其它文本一律不碰；写盘走 FanGuard.Write。
	/// </summary>
	internal static class TextPath
	{
		private static readonly Regex TailNumber = new Regex(@"(\d{3,5})(?=\.[^\\/.]*$)", RegexOptions.Compiled);

		/// <summary>txt 目录里的文件：数字自然序（00001.txt &lt; 00002.txt &lt; 00010.txt）。</summary>
		public static List<string> ScanTxts(string dir)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return list;
			try
			{
				foreach (string f in Directory.EnumerateFiles(dir))
				{
					if (f.IndexOf(".bak-", StringComparison.OrdinalIgnoreCase) >= 0) continue;
					list.Add(f);
				}
			}
			catch { }
			list.Sort(delegate (string a, string b) { return Natural.Compare(Path.GetFileName(a), Path.GetFileName(b)); });
			return list;
		}

		/// <summary>这段文本像不像一个文件路径（含扩展名，或以分隔符结尾的目录）。</summary>
		public static bool IsPath(string text)
		{
			if (string.IsNullOrEmpty(text)) return false;
			string t = text.Trim();
			if (t.Length < 3) return false;
			if (t.IndexOf('\n') >= 0 || t.IndexOf('\r') >= 0) return false;
			bool sep = t.IndexOf('\\') >= 0 || t.IndexOf('/') >= 0;
			bool drive = t.Length > 2 && char.IsLetter(t[0]) && t[1] == ':';
			if (!sep && !drive) return false;
			string name = t;
			int k = Math.Max(t.LastIndexOf('\\'), t.LastIndexOf('/'));
			if (k >= 0) name = t.Substring(k + 1);
			if (name.Length == 0) return true;          // 以分隔符结尾 = 目录
			int dot = name.LastIndexOf('.');
			return dot > 0 && dot < name.Length - 1;    // 有扩展名
		}

		/// <summary>这份方案里「文本是路径」的步骤（同一步只算一次）。</summary>
		public static List<int> PathSteps(FanDoc d)
		{
			List<int> list = new List<int>();
			if (d == null) return list;
			for (int i = 0; i < d.StepCount; i++)
			{
				TextSlotInfo t = d.TextOf(i);
				if (t == null || string.IsNullOrEmpty(t.Text)) continue;
				if (!IsPath(t.Text)) continue;
				list.Add(i);
			}
			return list;
		}

		/// <summary>按勾选项把一条文本改成新值（不勾的项不动）。</summary>
		public static string Transform(string text, TextPathOptions o, int number)
		{
			string t = text ?? "";
			if (o.Prefix && !string.IsNullOrEmpty(o.OldPrefix))
			{
				string old = o.OldPrefix.Trim();
				if (t.StartsWith(old, StringComparison.OrdinalIgnoreCase)) t = (o.NewPrefix ?? "") + t.Substring(old.Length);
			}
			if (o.Keyword && !string.IsNullOrEmpty(o.OldWord)) t = t.Replace(o.OldWord, o.NewWord ?? "");
			if (o.Ext && !string.IsNullOrEmpty(o.OldExt))
			{
				string oldExt = o.OldExt.Trim();
				if (oldExt.Length > 0 && oldExt[0] != '.') oldExt = "." + oldExt;
				string newExt = (o.NewExt ?? "").Trim();
				if (newExt.Length > 0 && newExt[0] != '.') newExt = "." + newExt;
				if (t.EndsWith(oldExt, StringComparison.OrdinalIgnoreCase)) t = t.Substring(0, t.Length - oldExt.Length) + newExt;
			}
			if (o.Renumber && number > 0)
			{
				Match m = TailNumber.Match(t);
				if (m.Success) t = t.Substring(0, m.Index) + number.ToString("D5") + t.Substring(m.Index + m.Length);
			}
			return t;
		}

		/// <summary>
		/// 算一个文件的文本路径改动（不写盘）。
		/// cursor = 分配 txt 时已用掉几个（跨文件共享，保证不重复）；steps = 该文件的文本步数。
		/// </summary>
		public static List<TextPathRow> PlanFile(FanDoc d, string file, TextPathOptions o, List<string> txts,
			ref int cursor, out int steps, out string note)
		{
			steps = 0;
			note = null;
			List<TextPathRow> rows = new List<TextPathRow>();
			if (d == null || o == null || !o.Any) return rows;
			List<int> pathSteps = PathSteps(d);
			steps = pathSteps.Count;
			if (steps == 0) return rows;
			if (o.AssignTxt)
			{
				if (txts == null || cursor + steps > txts.Count)
				{
					note = "txt 不够：这份方案要 " + steps + " 个，目录里剩 " + Math.Max(0, (txts == null ? 0 : txts.Count) - cursor) + " 个";
					return rows;
				}
			}
			int seq = 0;
			for (int i = 0; i < pathSteps.Count; i++)
			{
				int si = pathSteps[i];
				TextSlotInfo t = d.TextOf(si);
				if (t == null) continue;
				string oldText = t.Text ?? "";
				seq++;
				string newText;
				if (o.AssignTxt)
				{
					newText = txts[cursor + i];
				}
				else
				{
					newText = Transform(oldText, o, seq);
				}
				if (string.Equals(newText, oldText, StringComparison.Ordinal)) continue;
				EdFanStep s = d.Node(si);
				rows.Add(new TextPathRow
				{
					File = Path.GetFileName(file),
					Action = s == null ? "" : s.ClassName + "." + ActionCatalog.CleanName(s.ActionName),
					Step = si + 1,
					Slot = t.Index,
					Old = oldText,
					New = newText,
				});
			}
			if (o.AssignTxt) cursor += steps;
			return rows;
		}

		/// <summary>预览里的一行汇总：(001).fan：6 步 → 00001…00006。</summary>
		public static string Summary(string file, int steps, List<TextPathRow> rows)
		{
			string name = Path.GetFileName(file);
			if (rows == null || rows.Count == 0) return name + "：" + steps + " 步（无变化）";
			string first = Path.GetFileNameWithoutExtension(rows[0].New);
			string last = Path.GetFileNameWithoutExtension(rows[rows.Count - 1].New);
			string range = first == last ? first : first + "…" + last;
			return name + "：" + steps + " 步 → " + range;
		}

		/// <summary>把改动写进内存（同一文本槽只写一次）。返回真正改动的槽数。</summary>
		public static int ApplyToDoc(FanDoc d, List<TextPathRow> rows, out string error)
		{
			error = null;
			if (d == null || rows == null || rows.Count == 0) return 0;
			Dictionary<int, string> map = new Dictionary<int, string>();
			for (int i = 0; i < rows.Count; i++) map[rows[i].Slot] = rows[i].New;
			return d.ApplyTexts(map, out error);
		}
	}
}
