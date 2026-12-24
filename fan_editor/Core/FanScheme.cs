using System;
using System.Collections.Generic;

namespace QFApp.Services;

/// <summary>.fan 磁盘格式：老格式（参数槽 1024 字节）/ 扩展格式（TGFN，槽被撑大）。</summary>
public enum EdFanFormat
{
	Old = 0,
	Extended = 1,
}

/// <summary>
/// 一条步骤记录（STEPOFFANGAN，磁盘 100 字节）。字段名/偏移与 FanFile.cs 注释里的源码一致：
///   +0/+4/+8/+12 四个指针（m_pParent / m_pParentTrue / m_pLChild / m_pRChild，只判非 0）
///   +16 m_bValidStep  +17 m_bWindow  +18 m_iWorkType  +20 m_nWorkHelp1  +24 m_nWorkHelp2
///   +28 m_bResultMake +32 m_nResultSaveTo +36 m_bHasXiangxiCanshu
///   +92 m_iPosXySetValue（设置块号）  +94 m_iPosPathfile（文本号）
///   +96 m_iPosCanshu（参数表号）      +98 m_iDataSpace（数据空间）
///
/// 树结构：磁盘上是「本结点 → 左子树 → 右子树」的顺序；+8 非 0 表示有左子结点，
/// +12 非 0 表示有右兄弟（同一层级的兄弟链）。读树时只看非 0。
/// </summary>
internal sealed class EdFanStep
{
	public const int Size = 100;

	public int Index;
	public int Offset;
	public int Depth;

	public int RawParent, RawParentTrue, RawLChild, RawRChild;

	public int ValidStep;
	public int Window;
	public int WorkType;
	public int WorkHelp1;
	public int WorkHelp2;
	public int ResultMake;
	public int ResultSaveTo;
	public int HasXiangxi;

	public int PosXySetValue;
	public int PosPathfile;
	public int PosCanshu;
	public int DataSpace;

	public EdFanStep Parent;
	public EdFanStep LChild;
	public EdFanStep RChild;
	public EdFanStep PrevSibling;

	public bool HasLChild { get { return RawLChild != 0; } }
	public bool HasRChild { get { return RawRChild != 0; } }
	/// <summary>没有子结点（可以直接删，不牵连子树）。</summary>
	public bool IsLeaf { get { return LChild == null; } }
	public bool IsRoot { get { return Parent == null && PrevSibling == null; } }

	public string ClassName
	{
		get
		{
			string s;
			return FanNames.ClassNames.TryGetValue(Window, out s) ? s : ("类" + Window);
		}
	}

	public string ActionName
	{
		get
		{
			string s;
			if (Window == 7 && FanNames.BasicOps.TryGetValue(WorkType, out s)) return s;
			if (FanNames.Actions.TryGetValue(Window * 1000 + WorkType, out s)) return s;
			return "#" + WorkType.ToString("X2");
		}
	}
}

/// <summary>目录名字串区的一条（260 字节），Raw = 到第一个 \0 为止的原始字节。</summary>
internal sealed class EdStringSlot
{
	public int Index;
	public int Offset;
	public int ByteLen;
	public byte[] Raw;
}

/// <summary>查询参数表的一条（1024 字节），只记绝对偏移。</summary>
internal sealed class EdParamSlot
{
	public int Index;
	public int Offset;
}

/// <summary>窗口设置值的一条（XIAZHU，55 个 int = 220 字节）。</summary>
internal sealed class EdSetValue
{
	public const int FieldCount = 55;
	public const int Size = FieldCount * 4;

	public int Index;
	public int Offset;
	public readonly int[] Fields = new int[FieldCount];
}

/// <summary>
/// .fan 字节级读取（对照 CFanganXy::LoadFile / EdFanScheme）。
/// 只负责「读成模型」；写回由 FanFile.cs（字段级补丁）与 FanDoc.cs（文本/设置块/增删）负责。
/// 完整性校验：步骤区「步数 × 100 == 区段长度」，对不上直接报错，不静默少读。
/// </summary>
internal sealed class EdFanScheme
{
	public const int HeaderSize = 80;
	public const int StepSize = 100;
	public const int ParamSize = 1024;
	public const int ZhuSize = EdSetValue.Size;
	public const int StrSize = 260;
	public const int SectionGap = 4;
	private const int Magic = 1313228628;   // 'T','G','F','N'

	public byte[] Data;

	public readonly int[] Head = new int[20];
	public EdFanFormat Format = EdFanFormat.Old;
	public string FormatWhy = "";
	public bool IsExtended { get { return Format == EdFanFormat.Extended; } }
	public string FormatName { get { return IsExtended ? "扩展格式" : "老格式"; } }

	public int StepOff;
	public int StepLen;
	public int StepRegionEnd;
	public int StrCount, StrOff;
	public int ParCount, ParOff, ParStride = ParamSize;
	public int SetCount, SetOff;

	public EdFanStep Root;
	public readonly List<EdFanStep> Flat = new List<EdFanStep>();
	public readonly List<EdStringSlot> Strings = new List<EdStringSlot>();
	public readonly List<EdParamSlot> Params = new List<EdParamSlot>();
	public readonly List<EdSetValue> SetValues = new List<EdSetValue>();
	public readonly List<string> Notes = new List<string>();

	/// <summary>非空 = 解析失败（FanFile.Load 会把它包成异常抛出）。</summary>
	public string Error = "";

	public int StepCount { get { return Flat.Count; } }

	public static EdFanScheme LoadBytes(byte[] data)
	{
		EdFanScheme s = new EdFanScheme();
		s.ReadBytes(data);
		return s;
	}

	/// <summary>只判格式：参数区按「每槽 1024 字节」算完，设置表还排在后面更远 = 扩展格式。</summary>
	public static EdFanFormat DetectFormat(byte[] data, out string why)
	{
		why = "";
		if (data == null || data.Length < HeaderSize + 4)
		{
			why = "文件太小";
			return EdFanFormat.Old;
		}
		if (BitConverter.ToInt32(data, 0) != Magic || BitConverter.ToInt32(data, 4) != 80)
		{
			why = "文件头不是 TGFN/80";
			return EdFanFormat.Old;
		}
		int stride = BitConverter.ToInt32(data, 12);      // anHead[3]
		int parCount = BitConverter.ToInt32(data, 24);    // anHead[6]
		int parOff = BitConverter.ToInt32(data, 28);      // anHead[7]
		int setOff = BitConverter.ToInt32(data, 36);      // anHead[9]
		if (parOff <= 0 || parCount < 0)
		{
			why = "参数区头无效（anHead[6]/[7]=" + parCount + "/" + parOff + "）";
			return EdFanFormat.Old;
		}
		if (stride > ParamSize)
		{
			why = "参数槽跨距 anHead[3]=" + stride + " 字节（老格式是 " + ParamSize + "），判为 TGFN";
			return EdFanFormat.Extended;
		}
		int st = stride <= 0 ? ParamSize : stride;
		long gap = (long)setOff - ((long)parOff + (long)parCount * st + SectionGap);
		if (gap > 0)
		{
			why = "参数区按 " + st + " 字节/槽算完还多出 " + gap + " 字节，判为 TGFN";
			return EdFanFormat.Extended;
		}
		why = "参数槽跨距 " + st + " 字节，参数区紧接窗口设置区";
		return EdFanFormat.Old;
	}

	public void ReadBytes(byte[] data)
	{
		Error = "";
		Notes.Clear();
		Flat.Clear();
		Strings.Clear();
		Params.Clear();
		SetValues.Clear();
		Root = null;
		Data = null;

		if (data == null || data.Length < HeaderSize + StepSize)
		{
			Error = "文件太小（" + (data == null ? 0 : data.Length) + " 字节），不是 .fan 方案文件";
			return;
		}
		if (BitConverter.ToInt32(data, 0) != Magic || BitConverter.ToInt32(data, 4) != 80)
		{
			Error = "文件头不是 TGFN/80，不是 .fan 方案文件";
			return;
		}
		Data = data;
		for (int i = 0; i < 20; i++) Head[i] = BitConverter.ToInt32(data, i * 4);

		StepOff = Head[11];
		StrCount = Head[4]; StrOff = Head[5];
		ParCount = Head[6]; ParOff = Head[7];
		SetCount = Head[8]; SetOff = Head[9];
		ParStride = Head[3] > 0 ? Head[3] : ParamSize;

		Format = DetectFormat(data, out string why);
		FormatWhy = why;
		Notes.Add("磁盘格式：" + FormatName + "（" + why + "）");

		if (StepOff < HeaderSize || StepOff > data.Length - StepSize)
		{
			Error = "步骤区偏移无效：anHead[11]=" + StepOff + "，文件长度 " + data.Length;
			return;
		}
		if (StrCount < 0 || ParCount < 0 || SetCount < 0)
		{
			Error = "区段数量为负（" + StrCount + "/" + ParCount + "/" + SetCount + "），文件已损坏";
			return;
		}
		if (StrCount > 0 && (StrOff <= 0 || (long)StrOff + (long)StrCount * StrSize > data.Length))
		{
			Error = "目录名字串区越界：anHead[4]/[5]=" + StrCount + "/" + StrOff + "，文件长度 " + data.Length;
			return;
		}
		if (ParCount > 0 && (ParOff <= 0 || (long)ParOff + (long)ParCount * ParStride > data.Length))
		{
			Error = "参数表区越界：anHead[6]/[7]=" + ParCount + "/" + ParOff + "，" + ParCount
				+ " 槽 × " + ParStride + " 字节，文件长度 " + data.Length;
			return;
		}
		if (SetCount > 0 && (SetOff <= 0 || (long)SetOff + (long)SetCount * ZhuSize > data.Length))
		{
			Error = "窗口设置区越界：anHead[8]/[9]=" + SetCount + "/" + SetOff + "，" + SetCount
				+ " 条 × " + ZhuSize + " 字节，文件长度 " + data.Length;
			return;
		}

		// 步骤区终点 = 下一个区段的起点 - 4（区段之间有一个 4 字节 0 分隔）
		int end = int.MaxValue;
		if (StrOff > StepOff) end = Math.Min(end, StrOff - SectionGap);
		if (ParOff > StepOff) end = Math.Min(end, ParOff - SectionGap);
		if (SetOff > StepOff) end = Math.Min(end, SetOff - SectionGap);
		if (end == int.MaxValue) end = data.Length;
		if (end > data.Length) end = data.Length;
		StepRegionEnd = end;
		StepLen = end - StepOff;

		if (StepLen <= 0 || StepLen % StepSize != 0)
		{
			Error = "步骤区长度 " + StepLen + " 字节不是 100 的整数倍（步骤区 " + StepOff + ".." + end + "），文件已损坏";
			return;
		}

		int off = StepOff;
		int guard = 0;
		Root = ParseNode(data, ref off, 0, null, null, ref guard);
		if (Root == null)
		{
			Error = "步骤树读取失败：偏移 " + StepOff + " 处读不出 100 字节的步骤记录";
			return;
		}
		if (Flat.Count * StepSize != StepLen)
		{
			Error = "完整性校验失败：步骤区 " + StepLen + " 字节 = " + (StepLen / StepSize)
				+ " 步，实际读出 " + Flat.Count + " 步（步骤区 " + StepOff + ".." + end + "）";
			return;
		}
		Notes.Add("完整性校验通过：步骤区 " + StepLen + " 字节 = " + Flat.Count + " 步 × 100 ✓");

		for (int i = 0; i < StrCount; i++)
		{
			int p = StrOff + i * StrSize;
			int n = 0;
			while (n < StrSize && data[p + n] != 0) n++;
			byte[] raw = new byte[n];
			if (n > 0) Array.Copy(data, p, raw, 0, n);
			Strings.Add(new EdStringSlot { Index = i, Offset = p, ByteLen = n, Raw = raw });
		}
		for (int i = 0; i < ParCount; i++)
		{
			Params.Add(new EdParamSlot { Index = i, Offset = ParOff + i * ParStride });
		}
		for (int i = 0; i < SetCount; i++)
		{
			EdSetValue v = new EdSetValue { Index = i, Offset = SetOff + i * ZhuSize };
			for (int k = 0; k < EdSetValue.FieldCount; k++)
			{
				v.Fields[k] = BitConverter.ToInt32(data, v.Offset + k * 4);
			}
			SetValues.Add(v);
		}
	}

	private EdFanStep ParseNode(byte[] data, ref int off, int depth, EdFanStep parent, EdFanStep prev, ref int guard)
	{
		if (depth > 200 || guard > 50000) return null;
		if (off < StepOff || off + StepSize > StepRegionEnd) return null;

		EdFanStep s = ReadStep(data, off, Flat.Count, depth);
		s.Parent = parent;
		s.PrevSibling = prev;
		Flat.Add(s);
		guard++;

		bool hasL = s.RawLChild != 0;
		bool hasR = s.RawRChild != 0;
		off += StepSize;

		if (hasL) s.LChild = ParseNode(data, ref off, depth + 1, s, null, ref guard);
		if (hasR) s.RChild = ParseNode(data, ref off, depth, parent, s, ref guard);
		return s;
	}

	private static EdFanStep ReadStep(byte[] data, int off, int index, int depth)
	{
		return new EdFanStep
		{
			Index = index,
			Offset = off,
			Depth = depth,
			RawParent = BitConverter.ToInt32(data, off),
			RawParentTrue = BitConverter.ToInt32(data, off + 4),
			RawLChild = BitConverter.ToInt32(data, off + 8),
			RawRChild = BitConverter.ToInt32(data, off + 12),
			ValidStep = data[off + 16],
			Window = data[off + 17],
			WorkType = BitConverter.ToUInt16(data, off + 18),
			WorkHelp1 = BitConverter.ToInt32(data, off + 20),
			WorkHelp2 = BitConverter.ToInt32(data, off + 24),
			ResultMake = data[off + 28],
			ResultSaveTo = BitConverter.ToInt32(data, off + 32),
			HasXiangxi = data[off + 36],
			PosXySetValue = BitConverter.ToUInt16(data, off + 92),
			PosPathfile = BitConverter.ToUInt16(data, off + 94),
			PosCanshu = BitConverter.ToUInt16(data, off + 96),
			DataSpace = BitConverter.ToUInt16(data, off + 98),
		};
	}
}
