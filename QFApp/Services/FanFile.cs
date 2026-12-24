using System;
using System.Collections;
using System.Collections.Generic;

// 独立方案编辑器（fan_editor 工程）没编 XyFuncs_Window7 里的引擎版 XyFanScheme，
// 统一 Core 后改名成 Ed*；这里只做名字别名，仍然只有一份实现。
#if FANEDITOR_STANDALONE
using XyFanScheme = QFApp.Services.EdFanScheme;
using XyFanStep = QFApp.Services.EdFanStep;
using XyFanFormat = QFApp.Services.EdFanFormat;
#endif

namespace QFApp.Services;

/// <summary>
/// .fan（逍遥/MXY 方案）读写 —— 字节保真模型。
///
/// 文件头是 `long anHead[20]` = **80 字节**（CFanganXy::SaveFile(503) / LoadFile(567)）：
///
///   +0   magic 'T','G','F','N'，+4 = 80（anHead[1] 头长度）
///   +16/+20 anHead[4]/[5] 目录名字串区数量/起点（每条 MAX_PATH=260 字节）
///   +24/+28 anHead[6]/[7] 查询参数表数量/起点（每条 STRU1024BYTE=1024 字节）
///   +32/+36 anHead[8]/[9] 窗口设置值数量/起点（每条 XIAZHU=55×4=220 字节）
///   +44  anHead[11] 步骤区（条件组合）起点（老文件恒 80）
///   +12  anHead[3] 参数槽跨距：老格式 0（按 1024 算），扩展格式写实际跨距
///
/// 每条步骤记录 = STEPOFFANGAN（BaseData.h:508），**sizeof = 100**，源码是把整个结构体
/// 原样写盘（含 4 个指针字段的地址，读树时只判「非 0」）：
///
///   +0/+4/+8/+12  四个指针（m_pParent/m_pParentTrue/m_pLChild/m_pRChild，只判非 0）
///   +16  BYTE   m_bValidStep            0 静态无效 / 1 动态无效 / 2 有效（只显示，不参与执行）
///   +17  BYTE   m_bWindow               0..9
///   +18  USHORT m_iWorkType             窗口内的动作码
///   +20  long   m_nWorkHelp1            辅助1（有符号）
///   +24  long   m_nWorkHelp2            辅助2
///   +28  BYTE   m_bResultMake           0 不提取 / 1..13 提取 / 14 直送数据中心
///   +29  3字节  填充
///   +32  long   m_nResultSaveTo         0 交父步骤 / 1..11 暂存器
///   +36  BYTE   m_bHasXiangxiCanshu     有详细参数
///   +37  BYTE   m_bQuZhuiduo  +40 long m_nQuZhuiduoWeishu
///   +44  BYTE   m_bQuZhuishao +48 long m_nQuZhuishaoWeishu
///   +52  BYTE   m_bQuZhongjian +56 long Start +60 long End
///   +64  BYTE   m_bSheZhuiduo +68 long m_nSheZhuiduoWeishu
///   +72  BYTE   m_bSheZhuishao +76 long m_nSheZhuishaoWeishu
///   +80  BYTE   m_bSheZhongjian +84 long Start +88 long End
///   +92  USHORT m_iPosXySetValue        窗口设置块号（→ 220 字节/条的 XIAZHU）
///   +94  USHORT m_iPosPathfile          文本号（→ 260 字节/条的字串表）
///   +96  USHORT m_iPosCanshu            查询参数表号（→ 1024 字节/条）
///   +98  USHORT m_iDataSpace            本步骤结果槽号
///
/// **旧模型（已删）**：把 +0x14 起的 20 个 dword 当成 `Params[]`。其中 8 个下标横跨两个字段——
/// [4]=HasXiangxi|QuZhuiduo&lt;&lt;8、[6]/[8]/[11]/[13]/[15]=BYTE 标志+3 字节填充、
/// [18]=PosXySetValue|PosPathfile&lt;&lt;16、[19]=PosCanshu|DataSpace&lt;&lt;16。
/// 所以特围方案第 1 步的「数据空间」以前显示 786432（= 0x000C0000），真实值是 **12**。
/// 现在 `Step.Params` 只是一层**只读兼容视图**，逐下标映射到真实字段；写回一律按字段宽度打补丁
/// （BYTE 只写 1 字节，绝不覆盖后面的填充/相邻字段）。
///
/// 设计原则：**只改指定字段，其余字节原样保留**，所以读进来不改再存回去是逐字节相同的。
/// </summary>
public sealed class FanFile
{
	/// <summary>文件头长度：anHead[20] × 4 = 80。</summary>
	public const int HeaderSize = 80;
	/// <summary>老模型残留常量，已不参与解析（保留名字免得破坏调用者）。</summary>
	public const int HeaderStepsOffset = 178;
	/// <summary>步骤区起点：老文件恒 80（= anHead[11]）；旧值 180 是错的。</summary>
	public const int StepStart = 80;
	public const int StepSize = 100;
	/// <summary>兼容常量：0x14 = m_nWorkHelp1 的偏移（旧 Params[] 的起点）。</summary>
	public const int ParamOffset = 0x14;
	/// <summary>兼容常量：旧 Params[] 的下标个数。</summary>
	public const int MaxParams = 20;      // (100 - 0x14) / 4

	/// <summary>
	/// 一条步骤记录（STEPOFFANGAN，100 字节）。字段名/类型/偏移与源码一致；
	/// `Sub`/`Act`/`Params` 是旧名字的兼容壳，指向同一份数据。
	/// </summary>
	public sealed class Step
	{
		public int Index;          // 0 基
		public int Offset;         // 在文件中的起始偏移

		// ---- STEPOFFANGAN 真实字段 ----
		public int ValidStep;          // +16 m_bValidStep：0 静态无效 / 1 动态无效 / 2 有效
		public int Window;             // +17 m_bWindow：0 目录循环…9 方案后期
		public int WorkType;           // +18 m_iWorkType（USHORT）
		public int WorkHelp1;          // +20 m_nWorkHelp1（有符号）
		public int WorkHelp2;          // +24 m_nWorkHelp2
		public int ResultMake;         // +28 m_bResultMake（BYTE）
		public int ResultSaveTo;       // +32 m_nResultSaveTo
		public int HasXiangxi;         // +36 m_bHasXiangxiCanshu（BYTE）

		public int QuZhuiduo;          // +37 m_bQuZhuiduo（BYTE，只认标志）
		public int QuZhuiduoWeishu;    // +40 m_nQuZhuiduoWeishu
		public int QuZhuishao;         // +44 m_bQuZhuishao（BYTE）
		public int QuZhuishaoWeishu;   // +48 m_nQuZhuishaoWeishu
		public int QuZhongjian;        // +52 m_bQuZhongjian（BYTE）
		public int QuZhongjianStart;   // +56 m_nQuZhongjianWeishuStart
		public int QuZhongjianEnd;     // +60 m_nQuZhongjianWeishuEnd
		public int SheZhuiduo;         // +64 m_bSheZhuiduo（BYTE）
		public int SheZhuiduoWeishu;   // +68 m_nSheZhuiduoWeishu
		public int SheZhuishao;        // +72 m_bSheZhuishao（BYTE）
		public int SheZhuishaoWeishu;  // +76 m_nSheZhuishaoWeishu
		public int SheZhongjian;       // +80 m_bSheZhongjian（BYTE）
		public int SheZhongjianStart;  // +84 m_nSheZhongjianWeishuStart
		public int SheZhongjianEnd;    // +88 m_nSheZhongjianWeishuEnd

		public int PosXySetValue;      // +92 m_iPosXySetValue（USHORT）
		public int PosPathfile;        // +94 m_iPosPathfile（USHORT）
		public int PosCanshu;          // +96 m_iPosCanshu（USHORT）
		public int DataSpace;          // +98 m_iDataSpace（USHORT）

		/// <summary>兼容旧名：Sub 就是 m_bWindow（+17）。</summary>
		public int Sub
		{
			get { return Window; }
			set { Window = value; }
		}

		/// <summary>兼容旧名：Act 就是 m_iWorkType（+18）。</summary>
		public int Act
		{
			get { return WorkType; }
			set { WorkType = value; }
		}

		/// <summary>兼容旧名：旧的「20 个参数」。只读视图，见 <see cref="StepParams"/>。</summary>
		public StepParams Params
		{
			get { return _params ?? (_params = new StepParams(this)); }
		}
		private StepParams _params;

		public string ClassName => FanNames.ClassNames.TryGetValue(Sub, out string c) ? c : ("类" + Sub);

		public string ActionName
		{
			get
			{
				if (Sub == 7 && FanNames.BasicOps.TryGetValue(Act, out string b)) return b.TrimStart('.');
				if (FanNames.Actions.TryGetValue(Sub * 1000 + Act, out string n)) return n.TrimStart('.');
				return "#" + Act.ToString("X2");
			}
		}

		public string Text(int number)
		{
			System.Text.StringBuilder ps = new System.Text.StringBuilder();
			foreach (int v in Params)
			{
				if (v != 0) { if (ps.Length > 0) ps.Append(", "); ps.Append(v); }
			}
			string param = ps.Length == 0 ? "" : "    参数[" + ps.ToString() + "]";
			return number + ". " + ClassName + "." + ActionName + param;
		}
	}

	/// <summary>
	/// 兼容视图：旧代码里的 `step.Params[i]`（`int[]` → 这个只读类，`p[i]` / `p.Length` / foreach 都还能用）。
	/// 下标 → 真实字段：
	///   0 WorkHelp1        1 WorkHelp2        2 ResultMake      3 ResultSaveTo     4 HasXiangxi
	///   5 QuZhuiduoWeishu  6 QuZhuishao       7 QuZhuishaoWeishu 8 QuZhongjian     9 QuZhongjianStart
	///   10 QuZhongjianEnd  11 SheZhuiduo      12 SheZhuiduoWeishu 13 SheZhuishao     14 SheZhuishaoWeishu
	///   15 SheZhongjian    16 SheZhongjianStart 17 SheZhongjianEnd 18 PosXySetValue   19 DataSpace
	/// 旧模型里 4/6/8/11/13/15/18/19 读到的是跨字段垃圾；现在每个下标都是一个真实字段。
	/// 只读：要改值请走 <see cref="SetParam"/> / SetPos*（它们按字段宽度写盘，并同步内存模型）。
	/// </summary>
	public sealed class StepParams : IEnumerable<int>
	{
		private readonly Step _s;
		internal StepParams(Step s) { _s = s; }
		public int Length { get { return MaxParams; } }
		public int this[int index] { get { return ParamValue(_s, index); } }
		public IEnumerator<int> GetEnumerator()
		{
			for (int i = 0; i < MaxParams; i++) yield return this[i];
		}
		IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
	}

	public readonly List<Step> Steps = new List<Step>();
	public byte[] Data { get; private set; }
	public string Path { get; set; }
	/// <summary>磁盘格式：老格式（1024 参数槽）/ 扩展格式（多一块扩展区）。</summary>
	public XyFanFormat Format { get; private set; }
	public string FormatName { get { return Format == XyFanFormat.Extended ? "扩展格式" : "老格式"; } }
	/// <summary>解析说明（格式判别、扩展区里找到几张参数表等），给界面/日志看。</summary>
	public readonly List<string> Notes = new List<string>();

	/// <summary>
	/// 是不是 .fan：只判文件头 80 字节可读 + 'T','G','F','N','P' 魔数。
	/// （以前还要求 ≥180 字节，把小于 180 字节的合法方案误判成「不是方案文件」。）
	/// </summary>
	public static bool IsFan(byte[] data)
	{
		return data != null && data.Length >= HeaderSize
			&& data[0] == (byte)'T' && data[1] == (byte)'G' && data[2] == (byte)'F'
			&& data[3] == (byte)'N' && data[4] == (byte)'P';
	}

	/// <summary>
	/// 读方案。**读不出来就抛异常**（带具体原因），不再静默返回空方案：
	/// 以前树读失败会退化成「按 180 起、u16@178 条数」的兜底，扩展格式上会读出一堆假步骤。
	/// 步骤区「步数 × 100 == 步骤区字节数」的完整性校验收在 XyFanScheme.ReadBytes 里，
	/// 对不上会抛错（把「静默少读尾部步骤」变成显式失败）。
	/// </summary>
	public static FanFile Load(byte[] data)
	{
		if (!IsFan(data)) throw new InvalidOperationException("不是有效的 .fan 方案文件（缺少 TGFNP 头，或文件不足 80 字节头）");
		FanFile f = new FanFile();
		f.Data = (byte[])data.Clone();
		f.Format = XyFanScheme.DetectFormat(data, out string fmtWhy);

		// 步骤区起点是 anHead[11]（文件头 80 字节），不是固定的 180；
		// 步骤条数也没有单独字段，按「根 → 左子树 → 右子树」递归读，所以直接借 XyFanScheme 的树解析。
		XyFanScheme scheme = XyFanScheme.LoadBytes(data);
		if (scheme.Root == null)
		{
			string why = string.IsNullOrEmpty(scheme.Error) ? "步骤树读取失败（原因未知）" : scheme.Error;
			throw new InvalidOperationException("解析 .fan 失败：" + why + "（" + fmtWhy + "）");
		}
		f.Format = scheme.Format;
		f.Notes.AddRange(scheme.Notes);

		f.Steps.Capacity = scheme.Flat.Count;
		foreach (XyFanStep s in scheme.Flat)
		{
			// 越界就是读错了，不能 continue 静默丢步骤（ReadNode 已保证 100 字节可读，这里防的是写坏的 offset）
			if (s.Offset < 0 || s.Offset + StepSize > data.Length)
				throw new InvalidOperationException("解析 .fan 失败：第 " + (s.Index + 1) + " 步的记录偏移 " + s.Offset
					+ " 越界（文件长度 " + data.Length + "）");
			f.Steps.Add(ReadStep(data, s.Offset, s.Index));
		}
		if (f.Steps.Count == 0) throw new InvalidOperationException("解析 .fan 失败：一条步骤也没读出来");
		return f;
	}

	/// <summary>按 STEPOFFANGAN 的偏移/类型读一条步骤（100 字节）。</summary>
	private static Step ReadStep(byte[] data, int off, int index)
	{
		return new Step
		{
			Index = index,
			Offset = off,
			ValidStep = data[off + 16],
			Window = data[off + 17],
			WorkType = BitConverter.ToUInt16(data, off + 18),
			WorkHelp1 = BitConverter.ToInt32(data, off + 20),
			WorkHelp2 = BitConverter.ToInt32(data, off + 24),
			ResultMake = data[off + 28],
			ResultSaveTo = BitConverter.ToInt32(data, off + 32),
			HasXiangxi = data[off + 36],
			QuZhuiduo = data[off + 37],
			QuZhuiduoWeishu = BitConverter.ToInt32(data, off + 40),
			QuZhuishao = data[off + 44],
			QuZhuishaoWeishu = BitConverter.ToInt32(data, off + 48),
			QuZhongjian = data[off + 52],
			QuZhongjianStart = BitConverter.ToInt32(data, off + 56),
			QuZhongjianEnd = BitConverter.ToInt32(data, off + 60),
			SheZhuiduo = data[off + 64],
			SheZhuiduoWeishu = BitConverter.ToInt32(data, off + 68),
			SheZhuishao = data[off + 72],
			SheZhuishaoWeishu = BitConverter.ToInt32(data, off + 76),
			SheZhongjian = data[off + 80],
			SheZhongjianStart = BitConverter.ToInt32(data, off + 84),
			SheZhongjianEnd = BitConverter.ToInt32(data, off + 88),
			PosXySetValue = BitConverter.ToUInt16(data, off + 92),
			PosPathfile = BitConverter.ToUInt16(data, off + 94),
			PosCanshu = BitConverter.ToUInt16(data, off + 96),
			DataSpace = BitConverter.ToUInt16(data, off + 98)
		};
	}

	public byte[] Save()
	{
		return (byte[])Data.Clone();
	}

	// ---------- 兼容视图下标 → 真实字段 ----------

	/// <summary>旧的 Params[i] 读到的值（逐下标映射到真实字段）。</summary>
	private static int ParamValue(Step s, int i)
	{
		if (s == null) return 0;
		switch (i)
		{
			case 0: return s.WorkHelp1;
			case 1: return s.WorkHelp2;
			case 2: return s.ResultMake;
			case 3: return s.ResultSaveTo;
			case 4: return s.HasXiangxi;
			case 5: return s.QuZhuiduoWeishu;
			case 6: return s.QuZhuishao;
			case 7: return s.QuZhuishaoWeishu;
			case 8: return s.QuZhongjian;
			case 9: return s.QuZhongjianStart;
			case 10: return s.QuZhongjianEnd;
			case 11: return s.SheZhuiduo;
			case 12: return s.SheZhuiduoWeishu;
			case 13: return s.SheZhuishao;
			case 14: return s.SheZhuishaoWeishu;
			case 15: return s.SheZhongjian;
			case 16: return s.SheZhongjianStart;
			case 17: return s.SheZhongjianEnd;
			case 18: return s.PosXySetValue;
			case 19: return s.DataSpace;
			default: return 0;
		}
	}

	/// <summary>
	/// 旧下标 → 真实字段的（偏移, 字节宽度）。宽度 1 = BYTE，2 = USHORT，4 = long。
	/// 注意 [19]：旧 dword 覆盖 +96..+99 = PosCanshu|DataSpace&lt;&lt;16，调用者要的是「数据空间」，
	/// 所以这里映射到 +98 的 m_iDataSpace（u16），不会碰 +96 的 m_iPosCanshu。
	/// </summary>
	private static bool ParamSlot(int i, out int offset, out int width)
	{
		switch (i)
		{
			case 0: offset = 20; width = 4; return true;   // m_nWorkHelp1
			case 1: offset = 24; width = 4; return true;   // m_nWorkHelp2
			case 2: offset = 28; width = 1; return true;   // m_bResultMake
			case 3: offset = 32; width = 4; return true;   // m_nResultSaveTo
			case 4: offset = 36; width = 1; return true;   // m_bHasXiangxiCanshu
			case 5: offset = 40; width = 4; return true;   // m_nQuZhuiduoWeishu
			case 6: offset = 44; width = 1; return true;   // m_bQuZhuishao
			case 7: offset = 48; width = 4; return true;   // m_nQuZhuishaoWeishu
			case 8: offset = 52; width = 1; return true;   // m_bQuZhongjian
			case 9: offset = 56; width = 4; return true;   // m_nQuZhongjianWeishuStart
			case 10: offset = 60; width = 4; return true;  // m_nQuZhongjianWeishuEnd
			case 11: offset = 64; width = 1; return true;  // m_bSheZhuiduo
			case 12: offset = 68; width = 4; return true;  // m_nSheZhuiduoWeishu
			case 13: offset = 72; width = 1; return true;  // m_bSheZhuishao
			case 14: offset = 76; width = 4; return true;  // m_nSheZhuishaoWeishu
			case 15: offset = 80; width = 1; return true;  // m_bSheZhongjian
			case 16: offset = 84; width = 4; return true;  // m_nSheZhongjianWeishuStart
			case 17: offset = 88; width = 4; return true;  // m_nSheZhongjianWeishuEnd
			case 18: offset = 92; width = 2; return true;  // m_iPosXySetValue
			case 19: offset = 98; width = 2; return true;  // m_iDataSpace
			default: offset = 0; width = 0; return false;
		}
	}

	// ---------- 修改（只打补丁） ----------

	/// <summary>
	/// 按旧下标改一个参数（0..19）。写回按真实字段的宽度：BYTE 只写 1 字节，USHORT 写 2 字节，
	/// long 写 4 字节 —— 不会覆盖相邻字段，也不会动填充。成功返回 true。
	/// </summary>
	public bool SetParam(int stepIndex, int paramIndex, int value)
	{
		int off, width;
		if (!ParamSlot(paramIndex, out off, out width)) return false;
		return SetFieldAt(stepIndex, off, width, value);
	}

	public bool SetAct(int stepIndex, int act)
	{
		return SetFieldAt(stepIndex, 18, 2, act);      // m_iWorkType（USHORT）
	}

	public bool SetSub(int stepIndex, int sub)
	{
		return SetFieldAt(stepIndex, 17, 1, sub);      // m_bWindow（BYTE）
	}

	/// <summary>m_bValidStep（+16，BYTE）。</summary>
	public bool SetValidStep(int stepIndex, int v)
	{
		return SetFieldAt(stepIndex, 16, 1, v);
	}

	/// <summary>m_iPosXySetValue（+92，USHORT）。</summary>
	public bool SetPosXySetValue(int stepIndex, int v)
	{
		return SetFieldAt(stepIndex, 92, 2, v);
	}

	/// <summary>m_iPosPathfile（+94，USHORT）。</summary>
	public bool SetPosPathfile(int stepIndex, int v)
	{
		return SetFieldAt(stepIndex, 94, 2, v);
	}

	/// <summary>m_iPosCanshu（+96，USHORT）。</summary>
	public bool SetPosCanshu(int stepIndex, int v)
	{
		return SetFieldAt(stepIndex, 96, 2, v);
	}

	/// <summary>m_iDataSpace（+98，USHORT）。</summary>
	public bool SetDataSpace(int stepIndex, int v)
	{
		return SetFieldAt(stepIndex, 98, 2, v);
	}

	/// <summary>只写这一条步骤的这一个字段（宽度 1/2/4 字节），并同步内存模型。</summary>
	private bool SetFieldAt(int stepIndex, int offset, int width, int value)
	{
		if (Data == null) return false;
		if (stepIndex < 0 || stepIndex >= Steps.Count) return false;
		Step s = Steps[stepIndex];
		if (s == null) return false;
		int p = s.Offset + offset;
		if (offset < 0 || offset + width > StepSize || p < 0 || p + width > Data.Length) return false;
		int v = value;
		if (width == 1)
		{
			v = value & 0xFF;                       // BYTE：高字节丢掉，绝不串到后面的填充
			Data[p] = (byte)v;
		}
		else if (width == 2)
		{
			v = value & 0xFFFF;
			Data[p] = (byte)(v & 0xFF);
			Data[p + 1] = (byte)((v >> 8) & 0xFF);
		}
		else
		{
			byte[] b = BitConverter.GetBytes(v);
			for (int i = 0; i < 4; i++) Data[p + i] = b[i];
		}
		ApplyField(s, offset, v);
		return true;
	}

	/// <summary>把刚写进去的值同步到内存里的 Step（不重读文件，界面立刻能反映）。</summary>
	private static void ApplyField(Step s, int offset, int v)
	{
		switch (offset)
		{
			case 16: s.ValidStep = v; break;
			case 17: s.Window = v; break;
			case 18: s.WorkType = v; break;
			case 20: s.WorkHelp1 = v; break;
			case 24: s.WorkHelp2 = v; break;
			case 28: s.ResultMake = v; break;
			case 32: s.ResultSaveTo = v; break;
			case 36: s.HasXiangxi = v; break;
			case 37: s.QuZhuiduo = v; break;
			case 40: s.QuZhuiduoWeishu = v; break;
			case 44: s.QuZhuishao = v; break;
			case 48: s.QuZhuishaoWeishu = v; break;
			case 52: s.QuZhongjian = v; break;
			case 56: s.QuZhongjianStart = v; break;
			case 60: s.QuZhongjianEnd = v; break;
			case 64: s.SheZhuiduo = v; break;
			case 68: s.SheZhuiduoWeishu = v; break;
			case 72: s.SheZhuishao = v; break;
			case 76: s.SheZhuishaoWeishu = v; break;
			case 80: s.SheZhongjian = v; break;
			case 84: s.SheZhongjianStart = v; break;
			case 88: s.SheZhongjianEnd = v; break;
			case 92: s.PosXySetValue = v; break;
			case 94: s.PosPathfile = v; break;
			case 96: s.PosCanshu = v; break;
			case 98: s.DataSpace = v; break;
		}
	}

	/// <summary>改过没有（与原文件逐字节比较；调用方自己留原份）。</summary>
	public static bool Differs(byte[] a, byte[] b)
	{
		if (a == null || b == null || a.Length != b.Length) return true;
		for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return true;
		return false;
	}

	/// <summary>翻译成可读步骤文本（与原 FanTranslator 输出一致）。</summary>
	public string Translate()
	{
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		sb.AppendLine("方案步骤：" + Steps.Count + " 步");
		sb.AppendLine();
		for (int i = 0; i < Steps.Count; i++)
		{
			sb.AppendLine(Steps[i].Text(i + 1));
		}
		return sb.ToString();
	}
}
