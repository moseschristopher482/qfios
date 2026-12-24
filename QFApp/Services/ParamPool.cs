using System;
using System.Collections.Generic;

namespace QFApp.Services;

/// <summary>
/// 参数池：按逍遥「参数类型」分组，可自由勾选（对应原版「选择候选元素 / 选择公式查询参数」）。
///
/// 分组顺序与组内条目 = 源码 BaseData.cpp:59812 的 11 个基本参数类型表
/// （SHUXINGDICK shuxingdickXyCsN，字段为 {名称, 个数, 起始下标}），
/// 下标与 59793 的 PYINDEX pyindex81 一一对应，所以条目名直接取 MxyEngine.Names[起始..起始+个数-1]：
///
///   基本参数   9  0   平码一..平码六 特码数 总分数 上期数
///   开奖日期   3  9   开奖年 开奖月 开奖日
///   合尾参数   9  12  一合尾..六合尾 特合尾 总合尾 期合尾
///   尾数参数   9  21  平一尾..平六尾 特码尾 总分尾 期数尾
///   生肖参数   7  30  平一肖..平六肖 特码肖
///   肖位参数   7  37  一肖位..六肖位 特肖位      （源码表里叫「排位生肖」，真机界面叫「肖位参数」）
///   段码参数   7  44  平一段..平六段 特码段
///   头数参数   7  51  平一头..平六头 特码头
///   五行参数   7  58  一五行..六五行 特五行
///   波色参数   7  65  平一波..平六波 特码波
///   合数参数   9  72  平一合..平六合 特码合 总分合 期数合
///
/// 合计 81 个（= 源码 pyindex81 的 81 个基本参数），组数 11 类。
/// 只调顺序/分组，不改任何参数下标映射：组内 ids 就是源码里的下标本身。
/// </summary>
public static class ParamPool
{
	public sealed class Group
	{
		public string Name;
		/// <summary>该组的参数下标（= 源码 pyindex81 下标，不能改）。</summary>
		public List<int> Ids = new List<int>();
		/// <summary>该组参数的模数（属性类决定；用于界面「模数 N 至 M」条件）。</summary>
		public int Mod;
	}

	public static readonly List<Group> Groups = new List<Group>();
	public static readonly HashSet<int> Selected = new HashSet<int>();

	/// <summary>扩展池选中项：下标对应 XyAttr.AllNames（368 属性 + 108 参数）× 7 位置。</summary>
	public static readonly HashSet<int> SelectedXy = new HashSet<int>();

	/// <summary>「模数 N 至 M」区间条件，真机默认 5 至 13。</summary>
	public static int ModMin = 5;
	public static int ModMax = 13;

	/// <summary>基础参数总个数（源码 81 个基本参数）。</summary>
	public const int BaseCount = 81;

	// 11 个参数类型：名称 / 个数 / 起始下标（BaseData.cpp:59812），模数按属性类补（见类注释）。
	private static readonly string[] TypeNames =
	{
		"基本参数", "开奖日期", "合尾参数", "尾数参数", "生肖参数",
		"肖位参数", "段码参数", "头数参数", "五行参数", "波色参数", "合数参数",
	};

	private static readonly int[] TypeCounts = { 9, 3, 9, 9, 7, 7, 7, 7, 7, 7, 9 };

	// 模数：单特类49 / 单特类49 / 合尾类10 / 尾数类10 / 生肖类12 /
	//       肖位类12 / 码段类7 / 头数类5 / 五行类5 / 波色类3 / 合数类13
	private static readonly int[] TypeMods = { 49, 49, 10, 10, 12, 12, 7, 5, 5, 3, 13 };

	static ParamPool()
	{
		int start = 0;
		for (int i = 0; i < TypeNames.Length; i++)
		{
			Group g = new Group();
			g.Name = TypeNames[i];
			g.Mod = TypeMods[i];
			for (int k = 0; k < TypeCounts[i]; k++)
			{
				int id = start + k;
				if (id < MxyEngine.Names.Length) g.Ids.Add(id);
			}
			if (g.Ids.Count > 0) Groups.Add(g);
			start += TypeCounts[i];
		}
		// 自检：11 组、合计 81 个 —— 与源码 11 个参数类型 / pyindex81 完全一致，不一致就直接报出来。
		if (Groups.Count != 11 || start != BaseCount)
			throw new InvalidOperationException("参数类型分组不符：组数 " + Groups.Count + "，合计 " + start + "（应为 11 / 81）");
		Reset();
	}

	/// <summary>
	/// 默认勾选 —— 与桌面版 XY\参数选择\默认选择.csx 完全一致的 48 个（真机截图「6类,48个」）：
	///   基本参数 9（0..8）、合尾参数 9（12..20）、尾数参数 9（21..29）、
	///   生肖参数 7（30..36）、头数参数 7（51..57）、波色参数 7（65..71）
	/// 此时「可组合」= C(48,2) = 1128，与真机一致。
	/// </summary>
	public static readonly int[] DefaultIds =
	{
		0, 1, 2, 3, 4, 5, 6, 7, 8,
		12, 13, 14, 15, 16, 17, 18, 19, 20,
		21, 22, 23, 24, 25, 26, 27, 28, 29,
		30, 31, 32, 33, 34, 35, 36,
		51, 52, 53, 54, 55, 56, 57,
		65, 66, 67, 68, 69, 70, 71
	};

	/// <summary>恢复默认：勾满原版的 48 个参数（真机「6类,48个 · 可组合 1128 条公式」）。</summary>
	public static void Reset()
	{
		Selected.Clear();
		foreach (int id in DefaultIds) Selected.Add(id);
	}

	/// <summary>选择所有：勾满 11 类共 81 个（真机「11类,81个 · 可组合 3240 条公式」）。</summary>
	public static void SelectAll()
	{
		foreach (Group g in Groups) foreach (int id in g.Ids) Selected.Add(id);
	}

	/// <summary>不选所有：清空基础池（扩展池由界面单独处理）。</summary>
	public static void ClearAll()
	{
		Selected.Clear();
	}

	/// <summary>反选：在 11 类共 81 个参数上逐项取反（与真机「反选」一致）。</summary>
	public static void Invert()
	{
		foreach (Group g in Groups)
		{
			foreach (int id in g.Ids)
			{
				if (Selected.Contains(id)) Selected.Remove(id);
				else Selected.Add(id);
			}
		}
	}

	/// <summary>智能选择：把模数落在「模数 N 至 M」区间内的参数全选（默认 5..13）。</summary>
	public static void SmartSelect()
	{
		foreach (Group g in Groups)
		{
			if (g.Mod < ModMin || g.Mod > ModMax) continue;
			foreach (int id in g.Ids) Selected.Add(id);
		}
	}

	public static int Count
	{
		get { return Selected.Count; }
	}

	/// <summary>已选参数类型数（真机「已选参数:N类,M个」里的 N）。</summary>
	public static int TypeCount
	{
		get
		{
			int n = 0;
			foreach (Group g in Groups)
			{
				foreach (int id in g.Ids)
				{
					if (Selected.Contains(id)) { n++; break; }
				}
			}
			return n;
		}
	}

	/// <summary>
	/// 「可组合」公式数 = 选中参数两两组合 C(N,2)（与真机吻合：48 → 1128，81 → 3240）。
	/// 注意：这不是三项组合；三项组合见 ComboCountFor(3) / BuildCombos(3)，留给计算引擎用。
	/// </summary>
	public static long ComboCount
	{
		get
		{
			long n = Selected.Count;
			return n * (n - 1) / 2;
		}
	}

	/// <summary>按指定项数算组合数（引擎用：k=3 即三项公式组合）。</summary>
	public static long ComboCountFor(int k)
	{
		long n = Selected.Count;
		if (k <= 0 || k > n) return 0;
		long r = 1;
		for (int i = 0; i < k; i++)
		{
			r = r * (n - i) / (i + 1);
		}
		return r;
	}

	/// <summary>扩展池（XyAttr.AllNames）已选条数。</summary>
	public static int CountXy
	{
		get { return SelectedXy.Count; }
	}

	/// <summary>按参数下标找它所属的分组序号（找不到 -1）。</summary>
	public static int GroupOf(int id)
	{
		for (int i = 0; i < Groups.Count; i++)
		{
			if (Groups[i].Ids.Contains(id)) return i;
		}
		return -1;
	}

	/// <summary>导出勾选：逗号分隔的下标文本（与原版 参数选择\*.csx 的位置对应）。</summary>
	public static string ExportText()
	{
		List<int> ids = new List<int>(Selected);
		ids.Sort();
		return string.Join(",", ids.ToArray());
	}

	/// <summary>导入勾选：解析逗号/空白分隔的下标，越界项丢弃，返回实际导入个数。</summary>
	public static int ImportText(string text)
	{
		if (text == null) return 0;
		HashSet<int> set = new HashSet<int>();
		foreach (string part in text.Split(new char[] { ',', ';', ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries))
		{
			int id;
			if (!int.TryParse(part, out id)) continue;
			if (id >= 0 && id < BaseCount) set.Add(id);
		}
		if (set.Count == 0) return 0;
		Selected.Clear();
		foreach (int id in set) Selected.Add(id);
		return set.Count;
	}

	/// <summary>把勾选的参数按 k 项组合展开成公式。</summary>
	public static List<int[]> BuildCombos(int k)
	{
		List<int> ids = new List<int>(Selected);
		ids.Sort();
		List<int[]> list = new List<int[]>();
		if (k <= 0 || k > ids.Count) return list;
		int[] cur = new int[k];
		Combine(ids, 0, cur, 0, k, list);
		return list;
	}

	private static void Combine(List<int> ids, int start, int[] cur, int depth, int k, List<int[]> outList)
	{
		if (depth == k)
		{
			outList.Add((int[])cur.Clone());
			return;
		}
		for (int i = start; i <= ids.Count - (k - depth); i++)
		{
			cur[depth] = ids[i];
			Combine(ids, i + 1, cur, depth + 1, k, outList);
		}
	}

	/// <summary>把勾选的参数按三项组合展开成公式。</summary>
	public static List<int[]> BuildTriples()
	{
		return BuildCombos(3);
	}
}
