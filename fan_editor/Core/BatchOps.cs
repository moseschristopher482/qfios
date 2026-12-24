using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using QFApp.Services;

namespace FanEditor;

/// <summary>方案里「同一种动作」的一组步骤。</summary>
internal sealed class ActionTypeGroup
{
	public int Window;
	public int Act;
	public int Count;
	public readonly List<int> Steps = new List<int>();
	public string Title { get { return ActionCatalog.WindowName(Window) + "." + ActionCatalog.ActionName(Window, Act); } }
}

/// <summary>参数池概要：81 个基础参数 + 自定参数.ca5（每条 720 字节 → 7 个位置：81 + 7*i + pos）。</summary>
internal sealed class ParamPoolInfo
{
	public const int BaseCount = 81;
	public const int RecordSize = 720;     // XYCANSHU_RECORD2
	public const int PositionsPer = 7;

	public int CustomRecords;
	public string Ca5Path = "";
	public int Total { get { return BaseCount + CustomRecords * PositionsPer; } }
	public string Summary
	{
		get
		{
			if (CustomRecords <= 0) return "参数池 1..81（未含自定参数）";
			return "参数池 1.." + Total + "（81 基础 + 自定 " + CustomRecords + " 条 × 7 位置）";
		}
	}

	public static ParamPoolInfo Load(string ca5Path)
	{
		ParamPoolInfo p = new ParamPoolInfo();
		if (string.IsNullOrEmpty(ca5Path) || !File.Exists(ca5Path)) return p;
		try
		{
			long len = new FileInfo(ca5Path).Length;
			if (len % RecordSize == 0 && len > 0)
			{
				p.CustomRecords = (int)(len / RecordSize);
				p.Ca5Path = ca5Path;
			}
		}
		catch { }
		return p;
	}
}

/// <summary>批量能力：按动作类型改值、属性类随机、文本路径批量改/随机、文本转 GBK。</summary>
internal static class BatchOps
{
	// ================================================================ 动作类型

	/// <summary>按「窗口.动作」分组（只列方案里实际出现的），按次数从多到少。</summary>
	public static List<ActionTypeGroup> GroupByAction(FanDoc doc)
	{
		Dictionary<int, ActionTypeGroup> map = new Dictionary<int, ActionTypeGroup>();
		for (int i = 0; i < doc.StepCount; i++)
		{
			EdFanStep s = doc.Node(i);
			int key = s.Window * 1000 + s.WorkType;
			ActionTypeGroup g;
			if (!map.TryGetValue(key, out g))
			{
				g = new ActionTypeGroup { Window = s.Window, Act = s.WorkType };
				map[key] = g;
			}
			g.Count++;
			g.Steps.Add(i);
		}
		List<ActionTypeGroup> list = new List<ActionTypeGroup>(map.Values);
		list.Sort(delegate (ActionTypeGroup a, ActionTypeGroup b)
		{
			if (a.Count != b.Count) return b.Count.CompareTo(a.Count);
			return a.Title.CompareTo(b.Title);
		});
		return list;
	}

	/// <summary>该组步骤是否都有有效设置块号（决定批量面板要不要给设置块字段）。</summary>
	public static bool GroupHasBlock(FanDoc doc, ActionTypeGroup g)
	{
		for (int i = 0; i < g.Steps.Count; i++)
		{
			EdSetValue b = doc.BlockOf(g.Steps[i]);
			if (b != null) return true;
		}
		return false;
	}

	// ================================================================ 同类步骤（以当前步为模板）

	/// <summary>「批量修改同类步骤」的计划：以当前步为模板，把 设置块 的 [2][3][6][12][41] 套到同类型步骤的块上。</summary>
	internal sealed class SameTypePlan
	{
		public int Window;
		public int Act;
		public int TemplateStep;
		public int[] Steps = new int[0];
		public int BlockCount;
		public int ActualChangedBlocks;
		/// <summary>模板值文本：「属性类=8 头数类、项数=4…」</summary>
		public string TemplateText = "";
		/// <summary>将要改的字段（只列有差异的）：「设置块[3] 属性类 4 尾数类→8 头数类」</summary>
		public readonly List<string> Changes = new List<string>();
		/// <summary>要写的字段（值已按 N-1 换算）。</summary>
		public readonly List<KeyValuePair<int, int>> SetFields = new List<KeyValuePair<int, int>>();
		/// <summary>模板块不存在（这一步没有设置块）时为 false。</summary>
		public bool HasTemplate;
	}

	public static readonly int[] SameTypeFields = { 2, 3, 6, 12, 41 };

	/// <summary>字段在「同类步骤」摘要里的短名。</summary>
	public static string SameFieldName(int f)
	{
		switch (f)
		{
			case 2: return "公式级别";
			case 3: return "属性类";
			case 6: return "项数";
			case 12: return "分析期数";
			case 41: return "对错期数(第1级)";
			default: return ActionCatalog.SetFieldName(f);
		}
	}

	private static string SameFieldValue(int f, int raw)
	{
		if (f == 6) return (raw + 1).ToString();          // 项数存 N-1
		if (f == 3) return raw + " " + ActionCatalog.ClassName(raw);
		return raw.ToString();
	}

	/// <summary>以 stepIndex 为模板，算出「同类型步骤 + 设置块」要改什么（不写盘）。</summary>
	public static SameTypePlan PlanSameType(FanDoc doc, int stepIndex)
	{
		SameTypePlan plan = new SameTypePlan();
		EdFanStep src = doc.Node(stepIndex);
		if (src == null) return plan;
		plan.Window = src.Window;
		plan.Act = src.WorkType;
		plan.TemplateStep = stepIndex;

		EdSetValue tpl = doc.BlockOf(stepIndex);
		if (tpl == null) return plan;      // 没有设置块 → 按钮置灰
		plan.HasTemplate = true;

		List<int> steps = new List<int>();
		for (int i = 0; i < doc.StepCount; i++)
		{
			EdFanStep s = doc.Node(i);
			if (s.Window == plan.Window && s.WorkType == plan.Act) steps.Add(i);
		}
		plan.Steps = steps.ToArray();

		List<int> blocks = new List<int>();
		HashSet<int> seen = new HashSet<int>();
		for (int i = 0; i < steps.Count; i++)
		{
			EdSetValue b = doc.BlockOf(steps[i]);
			if (b != null && seen.Add(b.Index)) blocks.Add(b.Index);
		}
		plan.BlockCount = blocks.Count;

		List<string> tplParts = new List<string>();
		for (int i = 0; i < SameTypeFields.Length; i++)
		{
			int f = SameTypeFields[i];
			tplParts.Add(SameFieldName(f) + "=" + SameFieldValue(f, tpl.Fields[f]));
		}
		plan.TemplateText = string.Join("、", tplParts.ToArray());
		for (int i = 0; i < SameTypeFields.Length; i++)
		{
			int f = SameTypeFields[i];
			int val = f == 6 ? Math.Max(0, tpl.Fields[6]) : tpl.Fields[f];
			plan.SetFields.Add(new KeyValuePair<int, int>(f, val));
		}

		// 实际要改的块 / 每个字段的 旧→新
		HashSet<int> changed = new HashSet<int>();
		for (int fi = 0; fi < SameTypeFields.Length; fi++)
		{
			int f = SameTypeFields[fi];
			List<string> olds = new List<string>();
			int n = 0;
			for (int bi = 0; bi < blocks.Count; bi++)
			{
				EdSetValue b = doc.Scheme.SetValues[blocks[bi]];
				if (b.Fields[f] == tpl.Fields[f]) continue;
				string o = SameFieldValue(f, b.Fields[f]);
				if (!olds.Contains(o)) olds.Add(o);
				n++;
				changed.Add(blocks[bi]);
			}
			if (n == 0) continue;
			plan.Changes.Add("设置块[" + f + "] " + SameFieldName(f) + " "
				+ string.Join("/", olds.ToArray()) + "→" + SameFieldValue(f, tpl.Fields[f])
				+ "（" + n + " 个块）");
		}
		plan.ActualChangedBlocks = changed.Count;
		return plan;
	}

	/// <summary>执行「批量修改同类步骤」：每个设置块只写一次。</summary>
	public static ApplyResult ApplySameType(FanDoc doc, SameTypePlan plan)
	{
		ApplyResult res = new ApplyResult();
		res.Steps = plan.Steps.Length;
		res.Blocks = plan.BlockCount;
		res.Detail = string.Join("；", plan.Changes.ToArray());
		if (!plan.HasTemplate || plan.Changes.Count == 0) return res;
		doc.ApplySetFields(plan.Steps, plan.SetFields);
		return res;
	}


	// ================================================================ 编号替换（文本路径页）

	internal sealed class NumberChange
	{
		public int Step;
		public int Slot;
		public string Old = "";
		public string New = "";
	}

	internal sealed class NumberOptions
	{
		public string Pattern = @"(\d{3,5})(?=\.\w+$)";
		public int Mode;                 // 0 连续编号 / 1 按目录文件 / 2 自定义列表
		public int Start = 1;
		public int Grow = 1;
		public int Digits = 5;
		public string Dir = "";
		public bool ReplaceDir = true;   // 文件路径是否替换成所选目录
		public readonly List<string> Custom = new List<string>();
	}

	/// <summary>算「按编号替换文件名」会改哪些文本（不写盘）。同槽只给最后一次，并统计共用槽。</summary>
	public static List<NumberChange> PlanNumbers(FanDoc doc, int[] steps, NumberOptions o, bool perStep,
		out int sharedSlots, out List<string> warnings)
	{
		sharedSlots = 0;
		warnings = new List<string>();
		List<NumberChange> plan = new List<NumberChange>();
		List<string> files = new List<string>();
		if (o.Mode == 1 && !string.IsNullOrEmpty(o.Dir))
		{
			try
			{
				foreach (string f2 in Directory.GetFiles(o.Dir, "*.txt")) files.Add(Path.GetFileName(f2));
				files.Sort(NaturalCompare);
			}
			catch { }
		}
		System.Text.RegularExpressions.Regex re = null;
		try { re = new System.Text.RegularExpressions.Regex(o.Pattern); } catch { }
		List<int> unassigned = new List<int>();
		Dictionary<int, int> slotUsers = new Dictionary<int, int>();
		Dictionary<int, int> slotOrdinal = new Dictionary<int, int>();
		List<int> slotFirstStep = new List<int>();
		int idx = 0;   // 只统计「真正匹配到编号」的步骤（按步骤顺序）
		for (int k = 0; k < steps.Length; k++)
		{
			int si = steps[k];
			TextSlotInfo t = doc.TextOf(si);
			if (t == null || t.IsEmpty || string.IsNullOrEmpty(t.Text)) continue;
			string name = Path.GetFileName(t.Text);
			string dir = null;
			try { dir = Path.GetDirectoryName(t.Text); } catch { }
			bool match = re != null && re.IsMatch(name);
			string newName = name;
			if (o.Mode == 0)
			{
				if (!match) continue;                       // 只改「文件名末尾带编号」的步骤
				int slotNo = 0;
				if (!slotOrdinal.TryGetValue(t.Index, out slotNo))
				{
					slotNo = slotOrdinal.Count;
					slotOrdinal[t.Index] = slotNo;
				}
				int num = o.Start + (perStep ? idx : slotNo) * o.Grow;
				string tok = num.ToString().PadLeft(Math.Max(1, o.Digits), '0');
				newName = ReplaceLastNumber(name, tok, re);
			}
			else if (o.Mode == 1)
			{
				if (files.Count == 0) continue;
				if (!match) continue;                       // 只给「读文本文件」的步骤分配（不是路径的文本不动）
				if (idx >= files.Count) { unassigned.Add(si + 1); continue; }
				newName = files[idx];
				if (o.ReplaceDir) dir = o.Dir;
			}
			else
			{
				if (!match || o.Custom.Count == 0) continue;
				newName = ReplaceLastNumber(name, o.Custom[idx % o.Custom.Count], re);
			}
			string np = string.IsNullOrEmpty(dir) ? newName : Path.Combine(dir, newName);
			plan.Add(new NumberChange { Step = si, Slot = t.Index, Old = t.Text, New = np });
			if (slotUsers.ContainsKey(t.Index)) slotUsers[t.Index] = slotUsers[t.Index] + 1;
			else { slotUsers[t.Index] = 1; slotFirstStep.Add(si); }
			idx++;
		}
		if (o.Mode == 1)
		{
			if (unassigned.Count > 0)
				warnings.Add("步骤 " + string.Join("、", unassigned.ConvertAll(delegate (int v) { return v.ToString(); }).ToArray())
					+ " 未分配（目录里只有 " + files.Count + " 个 txt）");
			if (files.Count > idx && idx > 0)
				warnings.Add("目录里共 " + files.Count + " 个 txt，只用了前 " + idx + " 个");
		}
		foreach (KeyValuePair<int, int> kv in slotUsers)
		{
			if (kv.Value <= 1) continue;
			sharedSlots += kv.Value;
			List<int> who = new List<int>();
			for (int k = 0; k < plan.Count; k++) if (plan[k].Slot == kv.Key) who.Add(plan[k].Step + 1);
			warnings.Add("第 " + string.Join("、", who.ConvertAll(delegate (int v) { return v.ToString(); }).ToArray())
				+ " 步共用文本槽 #" + kv.Key + "，只能同一个值");
		}
		return plan;
	}

	/// <summary>按数字自然排序（00001、00002…00010，而不是 00001、00010、00002）。</summary>
	private static int NaturalCompare(string a, string b)
	{
		int i = 0, j = 0;
		while (i < a.Length && j < b.Length)
		{
			if (char.IsDigit(a[i]) && char.IsDigit(b[j]))
			{
				int si = i, sj = j;
				while (i < a.Length && char.IsDigit(a[i])) i++;
				while (j < b.Length && char.IsDigit(b[j])) j++;
				string na = a.Substring(si, i - si).TrimStart('0');
				string nb = b.Substring(sj, j - sj).TrimStart('0');
				if (na.Length != nb.Length) return na.Length - nb.Length;
				int c = string.CompareOrdinal(na, nb);
				if (c != 0) return c;
				continue;
			}
			int cc = char.ToLowerInvariant(a[i]).CompareTo(char.ToLowerInvariant(b[j]));
			if (cc != 0) return cc;
			i++; j++;
		}
		return (a.Length - i) - (b.Length - j);
	}
	/// <summary>把文件名里最后一段数字换成令牌（没有数字就追加在扩展名前）。</summary>
	private static string ReplaceLastNumber(string name, string token, System.Text.RegularExpressions.Regex re)
	{
		if (re != null)
		{
			System.Text.RegularExpressions.MatchCollection ms = re.Matches(name);
			if (ms.Count > 0)
			{
				System.Text.RegularExpressions.Match m = ms[ms.Count - 1];
				return name.Substring(0, m.Index) + token + name.Substring(m.Index + m.Length);
			}
		}
		int dot = name.LastIndexOf('.');
		return dot > 0 ? name.Substring(0, dot) + token + name.Substring(dot) : name + "_" + token;
	}

	/// <summary>执行编号替换：同槽最后一个生效。</summary>
	public static int ApplyNumbers(FanDoc doc, List<NumberChange> plan, out string error)
	{
		error = null;
		Dictionary<int, string> map = new Dictionary<int, string>();
		foreach (NumberChange c in plan) map[c.Slot] = c.New;
		return doc.ApplyTexts(map, out error);
	}
	/// <summary>批量改值的结果（给摘要用）：改了几步、涉及几个设置块、每项 旧→新。</summary>
	internal sealed class ApplyResult
	{
		public int Steps;
		public int Blocks;
		public string Detail = "";

		public string Summary
		{
			get
			{
				return "已修改 " + Steps + " 个步骤" + (Blocks > 0 ? " / 引用 " + Blocks + " 个设置块" : "") + "：" + Detail;
			}
		}
	}

	/// <summary>
	/// 把 FieldEdit 列表里的值一次性写到选中步骤。
	/// **设置块类字段（setN）落到步骤引用的设置块（220 字节/条）的第 N 个 int 上**，
	/// 不是写步骤的 Help1/Help2；同一设置块被多个步骤引用时只写一次。
	/// </summary>
	public static ApplyResult ApplyValueEdits(FanDoc doc, int[] steps, List<FieldEdit> edits, List<int> values)
	{
		ApplyResult res = new ApplyResult();
		res.Steps = steps.Length;

		List<KeyValuePair<string, int>> fields = new List<KeyValuePair<string, int>>();
		List<int> setFields = new List<int>();
		List<int> setValues = new List<int>();
		for (int i = 0; i < edits.Count; i++)
		{
			if (!edits[i].Checked) continue;
			FieldEdit e = edits[i];
			int v = values[i];
			if (e.Key.StartsWith("set", StringComparison.Ordinal))
			{
				int f = int.Parse(e.Key.Substring(3));
				// 项数：界面上填 1..36，设置块里存 N-1（源码 case 29）
				if (f == 6 && v >= 1) v = v - 1;
				setFields.Add(f);
				setValues.Add(v);
			}
			else
			{
				fields.Add(new KeyValuePair<string, int>(e.Key, v));
			}
		}
		if (fields.Count == 0 && setFields.Count == 0) return res;

		// 先统计目标设置块（去重）和旧值，摘要要「N 步 / M 块 + 旧→新」
		List<int> blockIdx = new List<int>();
		HashSet<int> seen = new HashSet<int>();
		EdFanStep first = doc.Node(steps.Length > 0 ? steps[0] : -1);
		for (int i = 0; i < steps.Length; i++)
		{
			EdSetValue b = doc.BlockOf(steps[i]);
			if (b == null) continue;
			if (seen.Add(b.Index)) blockIdx.Add(b.Index);
		}
		res.Blocks = blockIdx.Count;

		List<string> parts = new List<string>();
		for (int i = 0; i < edits.Count; i++)
		{
			if (!edits[i].Checked) continue;
			FieldEdit e = edits[i];
			string label = e.Label;
			if (!e.Key.StartsWith("set", StringComparison.Ordinal))
			{
				int old = first == null ? 0 : FieldValue(first, e.Key);
				parts.Add(label + " " + ValueText(e, old) + "→" + ValueText(e, values[i]));
				continue;
			}
			int f = int.Parse(e.Key.Substring(3));
			// 目标块里该字段的旧值（去重；项数按 N 显示，属性类另外给中文名）
			List<string> olds = new List<string>();
			List<string> oldNames = new List<string>();
			for (int k = 0; k < blockIdx.Count; k++)
			{
				EdSetValue b = doc.Scheme.SetValues[blockIdx[k]];
				int raw = b.Fields[f];
				int show = f == 6 ? raw + 1 : raw;
				string t = show.ToString();
				if (!olds.Contains(t)) olds.Add(t);
				if (e.Kind == 2)
				{
					string n = ActionCatalog.ClassName(show);
					if (!oldNames.Contains(n)) oldNames.Add(n);
				}
			}
			string oldText = olds.Count == 0 ? "?" : string.Join("/", olds.ToArray());
			string newText = values[i].ToString();
			if (e.Kind == 2)
			{
				// 属性类：数字和中文名都给（「4→0（尾数类→单特类）」）
				string on = oldNames.Count == 0 ? "?" : string.Join("/", oldNames.ToArray());
				parts.Add(label + " " + oldText + "→" + newText + "（" + on + "→" + ActionCatalog.ClassName(values[i]) + "）");
			}
			else
			{
				parts.Add(label + " " + oldText + "→" + newText);
			}
		}
		res.Detail = string.Join("；", parts.ToArray());

		if (fields.Count > 0) doc.ApplyBatch(steps, fields);
		if (setFields.Count > 0)
		{
			List<KeyValuePair<int, int>> kv = new List<KeyValuePair<int, int>>();
			for (int i = 0; i < setFields.Count; i++) kv.Add(new KeyValuePair<int, int>(setFields[i], setValues[i]));
			doc.ApplySetFields(steps, kv);
		}
		return res;
	}

	/// <summary>取步骤自己的数字字段（help1/help2/...），摘要里显示旧值用。</summary>
	private static int FieldValue(EdFanStep s, string key)
	{
		switch (key)
		{
			case "help1": return s.WorkHelp1;
			case "help2": return s.WorkHelp2;
			case "win": return s.Window;
			case "act": return s.WorkType;
			case "ds": return s.DataSpace;
			default: return 0;
		}
	}

	/// <summary>旧版签名（不带摘要），保留给自检调用。</summary>
	public static int ApplyValueEditsCount(FanDoc doc, int[] steps, List<FieldEdit> edits, List<int> values)
	{
		return ApplyValueEdits(doc, steps, edits, values).Steps;
	}

	public static string LabelOf(FieldEdit e)
	{
		return e.Label;
	}

	public static string ValueText(FieldEdit e, int v)
	{
		if (e.Kind == 2) return ActionCatalog.ClassName(v);
		if (e.Kind == 1 && e.Options != null && v >= 0 && v < e.Options.Length) return e.Options[v];
		return v.ToString();
	}

	// ================================================================ 属性类随机

	/// <summary>
	/// 属性类随机：pool 里为每个选中步骤各抽一个（perStep=true）或整批同一个。
	/// 同时把设置块[3] 同步成对应步骤的类，保证「设置公式属性」这一步真正生效。
	/// 返回分布摘要。
	/// </summary>
	public static string ApplyClassRandom(FanDoc doc, int[] steps, int[] pool, bool perStep, int seed)
	{
		if (pool == null || pool.Length == 0) return "没有可选的属性类";
		Random rng = seed != 0 ? new Random(seed) : new Random(Guid.NewGuid().GetHashCode());
		int shared = pool[rng.Next(pool.Length)];
		Dictionary<string, int> dist = new Dictionary<string, int>();
		List<string> order = new List<string>();
		Dictionary<int, int> blockClass = new Dictionary<int, int>();

		foreach (int si in steps)
		{
			EdFanStep s = doc.Node(si);
			if (s == null) continue;
			int cls = perStep ? pool[rng.Next(pool.Length)] : shared;
			doc.SetField(si, "help1", cls);
			string name = ActionCatalog.ClassName(cls);
			if (dist.ContainsKey(name)) dist[name]++;
			else { dist[name] = 1; order.Add(name); }
			EdSetValue b = doc.BlockOf(si);
			if (b != null) blockClass[b.Index] = cls;
		}
		foreach (KeyValuePair<int, int> kv in blockClass)
		{
			FanTreeOp.WriteI32(doc.Bytes, doc.Scheme.SetValues[kv.Key].Offset + 3 * 4, kv.Value);
		}
		doc.Reload();

		StringBuilder sb = new StringBuilder();
		sb.Append("属性类随机：").Append(steps.Length).Append(" 步（");
		for (int i = 0; i < order.Count; i++)
		{
			if (i > 0) sb.Append("/");
			sb.Append(order[i]).Append(" ").Append(dist[order[i]]);
		}
		sb.Append("）");
		return sb.ToString();
	}

	// ================================================================ 文本路径

	/// <summary>文本路径变换。</summary>
	internal sealed class PathTransform
	{
		public const int Prefix = 0;
		public const int Keyword = 1;
		public const int Ext = 2;

		public int Kind;
		public string A = "";
		public string B = "";
		public string Describe()
		{
			if (Kind == Prefix) return "目录前缀 \"" + A + "\"→\"" + B + "\"";
			if (Kind == Keyword) return "文件关键字 \"" + A + "\"→\"" + B + "\"";
			return "扩展名 \"" + A + "\"→\"" + B + "\"";
		}

		public bool Apply(string s, out string outp)
		{
			outp = s;
			if (string.IsNullOrEmpty(s)) return false;
			if (Kind == Prefix)
			{
				if (string.IsNullOrEmpty(A)) return false;
				if (!s.StartsWith(A, StringComparison.OrdinalIgnoreCase)) return false;
				outp = B + s.Substring(A.Length);
				return outp != s;
			}
			if (Kind == Keyword)
			{
				if (string.IsNullOrEmpty(A)) return false;
				if (s.IndexOf(A, StringComparison.OrdinalIgnoreCase) < 0) return false;
				outp = ReplaceIgnoreCase(s, A, B);
				return outp != s;
			}
			if (string.IsNullOrEmpty(A)) return false;
			if (!s.EndsWith(A, StringComparison.OrdinalIgnoreCase)) return false;
			if (s.Length == A.Length) return false;
			outp = s.Substring(0, s.Length - A.Length) + B;
			return outp != s;
		}

		private static string ReplaceIgnoreCase(string s, string a, string b)
		{
			StringBuilder sb = new StringBuilder();
			int i = 0;
			while (i < s.Length)
			{
				int k = s.IndexOf(a, i, StringComparison.OrdinalIgnoreCase);
				if (k < 0) { sb.Append(s, i, s.Length - i); break; }
				sb.Append(s, i, k - i).Append(b);
				i = k + a.Length;
			}
			return sb.ToString();
		}
	}

	/// <summary>带文本的步骤（PosPathfile 有效且文本非空）。</summary>
	public static List<int> StepsWithText(FanDoc doc)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < doc.StepCount; i++)
		{
			TextSlotInfo t = doc.TextOf(i);
			if (t != null && !t.IsEmpty && (t.Text ?? "").Trim().Length > 0) list.Add(i);
		}
		return list;
	}

	internal sealed class TextChange
	{
		public int Step;
		public int Slot;
		public string Old = "";
		public string New = "";
	}

	/// <summary>算出「路径批量改」会改哪些文本（不写盘）。</summary>
	public static List<TextChange> PlanPathTransform(FanDoc doc, int[] steps, PathTransform tr)
	{
		List<TextChange> list = new List<TextChange>();
		HashSet<int> seen = new HashSet<int>();
		foreach (int si in steps)
		{
			TextSlotInfo t = doc.TextOf(si);
			if (t == null || t.IsEmpty) continue;
			string np;
			if (!tr.Apply(t.Text, out np)) continue;
			if (!seen.Add(t.Index)) continue;
			list.Add(new TextChange { Step = si, Slot = t.Index, Old = t.Text, New = np });
		}
		return list;
	}

	/// <summary>执行路径批量改，返回改动的文本槽数。</summary>
	public static int ApplyPathTransform(FanDoc doc, List<TextChange> plan, out string error)
	{
		error = null;
		Dictionary<int, string> map = new Dictionary<int, string>();
		foreach (TextChange c in plan) map[c.Slot] = c.New;
		int n = doc.ApplyTexts(map, out error);
		return n;
	}

	/// <summary>路径随机：为每个步骤随机挑目录里的一个文件（尽量不重复）。</summary>
	public static List<TextChange> PlanRandomFiles(FanDoc doc, int[] steps, string dir, bool noRepeat, int seed, out string error)
	{
		error = null;
		List<TextChange> plan = new List<TextChange>();
		string[] files;
		try { files = Directory.GetFiles(dir); }
		catch (Exception ex) { error = "枚举目录失败：" + ex.Message; return plan; }
		if (files.Length == 0) { error = "目录里没有文件"; return plan; }
		Array.Sort(files, StringComparer.OrdinalIgnoreCase);
		Random rng = seed != 0 ? new Random(seed) : new Random(Guid.NewGuid().GetHashCode());
		List<int> idx = new List<int>();
		for (int i = 0; i < files.Length; i++) idx.Add(i);
		if (noRepeat) Shuffle(rng, idx);
		Dictionary<int, string> used = new Dictionary<int, string>();
		foreach (int si in steps)
		{
			TextSlotInfo t = doc.TextOf(si);
			if (t == null || t.IsEmpty || (t.Text ?? "").Trim().Length == 0) continue;   // 只给「本来就有文本」的步骤随机挑文件
			string pick;
			if (noRepeat && used.ContainsKey(t.Index)) pick = used[t.Index];
			else if (noRepeat)
			{
				int pos = (used.Count) % files.Length;
				pick = files[idx[pos]];
				used[t.Index] = pick;
			}
			else pick = files[rng.Next(files.Length)];
			plan.Add(new TextChange { Step = si, Slot = t.Index, Old = t.Text, New = pick });
		}
		return plan;
	}

	public static void Shuffle(Random rng, List<int> list)
	{
		for (int i = list.Count - 1; i > 0; i--)
		{
			int j = rng.Next(i + 1);
			int t = list[i];
			list[i] = list[j];
			list[j] = t;
		}
	}

	// ================================================================ 参数表

	/// <summary>找出这份方案实际在用的参数表槽（非零字节最多的那一槽）。</summary>
	public static int FindParamSlot(FanDoc doc)
	{
		if (doc.Scheme == null || doc.Scheme.Params.Count == 0) return -1;
		int best = -1, bestN = -1;
		for (int i = 0; i < doc.Scheme.Params.Count; i++)
		{
			int n = 0;
			int off = doc.Scheme.Params[i].Offset;
			for (int k = 0; k < EdFanScheme.ParamSize; k++) if (doc.Bytes[off + k] != 0) n++;
			if (n > bestN) { bestN = n; best = i; }
		}
		return best;
	}

	public static List<int> ReadParamIds(FanDoc doc, int slot)
	{
		List<int> ids = new List<int>();
		if (doc.Scheme == null || slot < 0 || slot >= doc.Scheme.Params.Count) return ids;
		int off = doc.Scheme.Params[slot].Offset;
		for (int k = 0; k < EdFanScheme.ParamSize; k++) if (doc.Bytes[off + k] != 0) ids.Add(k);
		return ids;
	}

	/// <summary>把参数 id 集合写进参数表（1024 字节，勾选的位写 1）。</summary>
	public static bool WriteParamIds(FanDoc doc, int slot, IList<int> ids, out string error)
	{
		error = null;
		if (doc.Scheme == null || slot < 0 || slot >= doc.Scheme.Params.Count) { error = "参数表号无效"; return false; }
		int off = doc.Scheme.Params[slot].Offset;
		if (off < 0 || off + EdFanScheme.ParamSize > doc.Bytes.Length) { error = "参数表越界"; return false; }
		Array.Clear(doc.Bytes, off, EdFanScheme.ParamSize);
		for (int i = 0; i < ids.Count; i++)
		{
			int id = ids[i];
			if (id < 0 || id >= EdFanScheme.ParamSize) continue;
			doc.Bytes[off + id] = 1;
		}
		return doc.Reload();
	}

	/// <summary>无重复抽 k 个参数 id（0 基，范围 0..total-1）。</summary>
	public static List<int> PickDistinct(Random rng, int k, int total)
	{
		List<int> all = new List<int>(total);
		for (int i = 0; i < total; i++) all.Add(i);
		if (k > total) k = total;
		for (int i = 0; i < k; i++)
		{
			int j = rng.Next(i, total);
			int t = all[i];
			all[i] = all[j];
			all[j] = t;
		}
		return all.GetRange(0, k);
	}

	public static string IdsKey(IList<int> ids)
	{
		List<int> copy = new List<int>(ids);
		copy.Sort();
		StringBuilder sb = new StringBuilder(copy.Count * 4);
		for (int i = 0; i < copy.Count; i++)
		{
			if (i > 0) sb.Append(',');
			sb.Append(copy[i]);
		}
		return sb.ToString();
	}
}

/// <summary>批量转码（UTF-8 → GBK）：扫描 / 执行 / 校验，能力对齐 FanRecode-GUI。</summary>
internal static class RecodeBatch
{
	internal sealed class Row
	{
		public string Path = "";
		public string Status = "";
		public int Converted;
		public int GbkFields;
		public int AsciiFields;
		public string Note = "";
		public byte[] Result;
		public string Fail = "";
		public string FormatName = "";
		public int Steps;
		public int Fields;
		public string Replaced = "";
		public bool Need { get { return Result != null; } }
	}

	public static List<Row> Scan(string dir, bool recursive, out string error)
	{
		error = null;
		List<Row> rows = new List<Row>();
		List<string> files = new List<string>();
		try
		{
			SearchOption opt = recursive ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
			foreach (string f in Directory.EnumerateFiles(dir, "*.fan", opt))
			{
				if (f.IndexOf(".bak-", StringComparison.OrdinalIgnoreCase) >= 0) continue;
				files.Add(f);
			}
		}
		catch (Exception ex) { error = "枚举失败：" + ex.Message; return rows; }
		files.Sort(StringComparer.OrdinalIgnoreCase);
		return ScanFiles(files);
	}

	public static List<Row> ScanFiles(List<string> files)
	{
		List<Row> rows = new List<Row>();
		for (int fi = 0; fi < files.Count; fi++)
		{
			string f = files[fi];
			Row r = new Row { Path = f };
			byte[] data;
			try { data = File.ReadAllBytes(f); }
			catch (Exception ex) { r.Status = "跳过"; r.Note = "读取失败：" + ex.Message; rows.Add(r); continue; }
			EdFanScheme sc = EdFanScheme.LoadBytes(data);
			if (!string.IsNullOrEmpty(sc.Error)) { r.Status = "跳过"; r.Note = sc.Error; rows.Add(r); continue; }
			r.FormatName = sc.FormatName;
			r.Steps = sc.Flat.Count;
			r.Fields = sc.Strings.Count;
			byte[] nd = (byte[])data.Clone();
			List<int> changed = new List<int>();
			int conv = 0;
			bool fail = false;
			for (int i = 0; i < sc.Strings.Count; i++)
			{
				EdStringSlot s = sc.Strings[i];
				if (s.ByteLen == 0) continue;
				if (!FanText.HasHigh(s.Raw)) { r.AsciiFields++; continue; }
				TextEnc enc;
				string text = FanText.DecodeStrict(s.Raw, out enc);
				if (enc != TextEnc.Utf8) { r.GbkFields++; continue; }
				List<string> bad;
				byte[] gbk = FanText.Encode(text, TextEnc.Gbk, out bad);
				if (gbk.Length > FanText.SlotSize - 1) { r.Fail = "文本#" + i + " 转 GBK 后超长"; fail = true; break; }
				Array.Clear(nd, s.Offset, FanText.SlotSize);
				Array.Copy(gbk, 0, nd, s.Offset, gbk.Length);
				changed.Add(i);
				conv++;
				if (bad.Count > 0) r.Replaced = (r.Replaced.Length > 0 ? r.Replaced + " " : "") + "文本#" + i + ":" + string.Join("", bad.ToArray());
			}
			if (fail) { r.Status = "跳过"; rows.Add(r); continue; }
			r.Converted = conv;
			if (conv == 0)
			{
				r.Status = "跳过";
				StringBuilder sb = new StringBuilder();
				if (r.GbkFields > 0) sb.Append("已是 GBK ").Append(r.GbkFields).Append(" 个字段");
				if (r.AsciiFields > 0) { if (sb.Length > 0) sb.Append("；"); sb.Append("纯 ASCII ").Append(r.AsciiFields).Append(" 个"); }
				if (sb.Length == 0) sb.Append("没有文本字段");
				r.Note = sb.ToString();
				rows.Add(r);
				continue;
			}
			string verr;
			if (!Verify(data, nd, changed, out verr))
			{
				r.Status = "跳过";
				r.Note = "校验未通过：" + verr;
				rows.Add(r);
				continue;
			}
			r.Status = "待转换";
			r.Result = nd;
			rows.Add(r);
		}
		return rows;
	}

	/// <summary>
	/// 写回前校验：只允许 changed 里的文本槽变；步数 / 每步动作码 / 参数表 / 设置表 一律不变。
	/// </summary>
	public static bool Verify(byte[] before, byte[] after, List<int> changedSlots, out string error)
	{
		error = null;
		if (before.Length != after.Length) { error = "长度变了 " + before.Length + "→" + after.Length; return false; }
		EdFanScheme a = EdFanScheme.LoadBytes(before);
		EdFanScheme b = EdFanScheme.LoadBytes(after);
		if (!string.IsNullOrEmpty(b.Error)) { error = "转码后重新解析失败：" + b.Error; return false; }
		bool[] allow = new bool[after.Length];
		for (int k = 0; k < changedSlots.Count; k++)
		{
			int off = a.Strings[changedSlots[k]].Offset;
			for (int j = 0; j < EdFanScheme.StrSize; j++) if (off + j < allow.Length) allow[off + j] = true;
		}
		int outside = 0;
		int first = -1;
		for (int i = 0; i < after.Length; i++)
		{
			if (before[i] == after[i]) continue;
			if (!allow[i]) { outside++; if (first < 0) first = i; }
		}
		if (outside > 0) { error = "文本区外有 " + outside + " 字节被改动（首个偏移 " + first + "）"; return false; }
		if (a.Flat.Count != b.Flat.Count) { error = "步数变了 " + a.Flat.Count + "→" + b.Flat.Count; return false; }
		for (int i = 0; i < a.Flat.Count; i++)
		{
			if (a.Flat[i].WorkType != b.Flat[i].WorkType || a.Flat[i].Window != b.Flat[i].Window)
			{ error = "第 " + (i + 1) + " 步动作码变了"; return false; }
		}
		if (a.Params.Count != b.Params.Count) { error = "参数表数量变了"; return false; }
		for (int i = 0; i < a.Params.Count; i++)
		{
			int oa = a.Params[i].Offset, ob = b.Params[i].Offset;
			for (int k = 0; k < EdFanScheme.ParamSize; k++)
			{
				if (before[oa + k] != after[ob + k]) { error = "参数表 #" + i + " 变了（+" + k + "）"; return false; }
			}
		}
		if (a.SetValues.Count != b.SetValues.Count) { error = "设置表数量变了"; return false; }
		for (int i = 0; i < a.SetValues.Count; i++)
		{
			int oa = a.SetValues[i].Offset, ob = b.SetValues[i].Offset;
			for (int k = 0; k < EdSetValue.Size; k++)
			{
				if (before[oa + k] != after[ob + k]) { error = "设置表 #" + i + " 变了（+" + k + "）"; return false; }
			}
		}
		return true;
	}

	/// <summary>写回（backup=true 先备份 .bak-时间），写后回读校验。</summary>
	public static bool Apply(Row r, bool backup, out string error)
	{
		error = null;
		if (r.Result == null) { error = "没有可写的内容"; return false; }
		try
		{
			if (backup)
			{
				string ts = DateTime.Now.ToString("yyyyMMdd-HHmmss");
				string bak = r.Path + ".bak-" + ts;
				if (!File.Exists(bak)) File.Copy(r.Path, bak, false);
			}
			File.WriteAllBytes(r.Path, r.Result);
			byte[] check = File.ReadAllBytes(r.Path);
			if (!FanDoc.BytesEqual(check, r.Result)) { error = "写后回读不一致"; return false; }
			return true;
		}
		catch (Exception ex)
		{
			error = ex.GetType().Name + " " + ex.Message;
			return false;
		}
	}

	/// <summary>导出 apply.csv（UTF-8 带 BOM，Excel 直接打开）。</summary>
	public static string WriteCsv(List<Row> rows, string path)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("文件,格式,步数,文本字段数,要转字段数,状态,跳过原因,替换字符\r\n");
		for (int i = 0; i < rows.Count; i++)
		{
			Row r = rows[i];
			sb.Append('"').Append(r.Path.Replace("\"", "\"\"")).Append('"').Append(',')
			  .Append('"').Append(r.FormatName).Append('"').Append(',')
			  .Append(r.Steps).Append(',').Append(r.Fields).Append(',').Append(r.Converted).Append(',')
			  .Append('"').Append(r.Need ? "待转换" : r.Status).Append('"').Append(',')
			  .Append('"').Append((r.Note ?? "").Replace("\"", "\"\"")).Append('"').Append(',')
			  .Append('"').Append(r.Replaced ?? "").Append('"').Append("\r\n");
		}
		try { File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true)); return null; }
		catch (Exception ex) { return ex.Message; }
	}
}