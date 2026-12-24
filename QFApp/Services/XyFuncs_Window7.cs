using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace QFApp.Services;

// ============================================================================
// 窗口7「方案设计」5 个功能 —— 逐行照 Dth742 源码翻译
//
//   .fan 读写        CFanganXy::LoadFile / SaveFile          FanganXy.cpp 567 / 503
//                    CFanganXy::LoadTermItem / LoadLChild / LoadRChild  153 / 175 / 1044
//   方案计算         MakeFanganComputer                       BaseData.cpp 40333
//                    CFanganXy::FanganComputer / ComputeStep  FanganXy.cpp 1162 / 2625
//                    JudgeXyChumaPosNew                      BaseData.cpp 37646
//   自动方案计算     MakeXy7AutoFanganComputer                 BaseData.cpp 53777
//   目录连算         MuluFanganLianshuan                       BaseData.cpp 60931
//                    TiquModeSelectLianshuan                   BaseData.cpp 40923
//   方案结果提取     MakeFanganJieguoTiqu                      BaseData.cpp 48393
//                    TiquTiaojianData                          BaseData.cpp 41679
//                    HuodeFaJieguoQianqiData                   BaseData.cpp 44607
//                    GetTextResultData                         BaseData.cpp 42527
//   送数据中心       MakeFanganJieguoToDataCenter              BaseData.cpp 48639
//   统计显示         ShowXyTongjiShuju / KaichuShuxingBenqi    37570 / 43456
//
// 步骤执行：9 个指令类的步骤全部走 XyFuncs_Window7b.cs 的 XyFanStepExec（逐条对应源码
//   HandleFangangTiaojianIn0..In9 / ChuliFanganWindow0..9），执行时调用 XyFuncRegistry
//   里已注册的功能，把步骤参数组装成 XyFuncContext，结果文本再解析回次数数组交给父步骤。
//   只剩少数「原版功能本身没有注册名」的动作会失败，失败文本给出具体动作码与缺的东西。
// ============================================================================

/// <summary>XIAZHU：long55 m_nfield。字段含义照源码用法：</summary>
internal sealed class XyZhu
{
	public const int FieldDir = 53;    // 计算方向
	public const int FieldPos = 52;    // 期次位置
	public const int FieldType = 54;   // 公式类
	public const int FieldValid = 50;  // 有效标志
	public const int FieldClass = 3;   // 公式类（窗口设置里）
	public const int FieldItems = 6;   // 公式项数
	public const int FieldLian = 42;   // 连对数
	public const int FieldLeft = 53;   // 左界
	public const int FieldRight = 33;  // 右界

	public long[] F = new long[55];

	public XyZhu() { F[FieldType] = -1; }

	public XyZhu Clone()
	{
		XyZhu z = new XyZhu();
		Array.Copy(F, z.F, 55);
		return z;
	}
}

/// <summary>
/// STEPOFFANGAN 的一个结点。磁盘记录长度按实测 = 100 字节
/// （328 个 .fan 样本里 anHead[5]-anHead[11]-4 全是 100 的整数倍）：
/// 0..15 四个指针（只用「是否非 0」，决定子树在文件里存不存在）；
/// 16 m_bValidStep / 17 m_bWindow / 18 m_iWorkType / 20 m_nWorkHelp1 / 24 m_nWorkHelp2 /
/// 28 m_bResultMake / 32 m_nResultSaveTo / 36 m_bHasXiangxiCanshu /
/// 37 取多的标志、40 其位数 / 44 取少的标志、48 其位数 / 52 取第的标志、56 起始、60 结束 /
/// 64 舍多的标志、68 其位数 / 72 舍少的标志、76 其位数 / 80 舍第的标志、84 起始、88 结束 /
/// 92 m_iPosXySetValue / 94 m_iPosPathfile / 96 m_iPosCanshu / 98 m_iDataSpace。
///
/// 实测说明：样本里「取最高位 + 位数 5」的步骤，位数=5 而 37 号标志字节=0，
/// 说明这一版用「位数 &gt; 0」表示该筛选项启用，所以两者取「或」。
/// </summary>
internal sealed class XyFanStep
{
	public const int Size = 100;

	public int Index;
	public int Offset;        // 该记录在 .fan 文件里的字节偏移（插步骤时用）
	public bool HasLChild;
	public bool HasRChild;

	public int ValidStep;     // 0 静态无效, 1 动态无效, 2 有效
	public int Window;        // m_bWindow：0..6、7 基本操作、8 随机、9 方案后期
	public int WorkType;      // m_iWorkType
	public int WorkHelp1;
	public int WorkHelp2;
	public int ResultMake;    // 1..13 提取方式，14 直送数据中心
	public int ResultSaveTo;  // 0 交父步骤，1..11 暂存器
	public int HasXiangxi;

	public int QuZhuiduo;
	public int QuZhuiduoWeishu;
	public int QuZhuishao;
	public int QuZhuishaoWeishu;
	public int QuZhongjian;
	public int QuZhongjianStart;
	public int QuZhongjianEnd;
	public int SheZhuiduo;
	public int SheZhuiduoWeishu;
	public int SheZhuishao;
	public int SheZhuishaoWeishu;
	public int SheZhongjian;
	public int SheZhongjianStart;
	public int SheZhongjianEnd;

	public int PosXySetValue;
	public int PosPathfile;
	public int PosCanshu;
	public int DataSpace;

	/// <summary>
	/// 记录头 16 字节（+0/+4/+8/+12）的**原始值**，字段就是 STEPOFFANGAN 的前四个指针
	/// （BaseData.h 508）：+0 m_pParent、+4 m_pParentTrue、+8 m_pLChild、+12 m_pRChild。
	/// 逍遥的 SaveTermItem 是 `fileSave.Write(pTI,sizeof(STEPOFFANGAN))`，所以**两种格式里
	/// 这 16 字节都是内存绝对地址**（老格式样本 q00013.fan 的 +8=117,608,704）；
	/// 只有我们自己写的老格式才是 0/1。四种字段都只判「非 0 = 指针存在」。
	/// </summary>
	public int RawParent, RawParentTrue, RawLChild, RawRChild;

	/// <summary>指向本记录的绝对地址（读树时由父结点的 LChild 或上一个兄弟的 RChild 带下来）。</summary>
	public int SelfAddr;

	/// <summary>扩展格式下把上面的绝对地址换算成的步骤下标（-1 = 没有/没认出来）。</summary>
	public int ParentIndex = -1, ParentTrueIndex = -1, LChildIndex = -1, RChildIndex = -1;

	public XyFanStep LChild;
	public XyFanStep RChild;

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

	public string Text(int number)
	{
		List<string> ps = new List<string>();
		if (WorkHelp1 != 0) ps.Add(WorkHelp1.ToString());
		if (WorkHelp2 != 0) ps.Add(WorkHelp2.ToString());
		string param = ps.Count == 0 ? "" : "    辅助[" + string.Join(", ", ps) + "]";
		StringBuilder sb = new StringBuilder();
		sb.Append(number).Append(". ").Append(ClassName).Append('.').Append(ActionName).Append(param);
		if (ResultMake > 0) sb.Append("    提取方式:").Append(XyFanNames.ResultMakeName(ResultMake));
		if (ResultSaveTo > 0) sb.Append("    存暂存器:").Append(ResultSaveTo);
		if (PosXySetValue > 0) sb.Append("    设置值#").Append(PosXySetValue);
		return sb.ToString();
	}
}

/// <summary>提取方式名称（m_bResultMake 1..14）。</summary>
internal static class XyFanNames
{
	public static string ResultMakeName(int mode)
	{
		switch (mode)
		{
			case 1: return "取结果综合";
			case 2: return "取百分比综合";
			case 3: return "取最低位";
			case 4: return "取最高位";
			case 5: return "取两头";
			case 6: return "取非最低位";
			case 7: return "取非最高位";
			case 8: return "取非两头";
			case 9: return "取定位";
			case 10: return "取绝对定位";
			case 11: return "取最低位(只一项)";
			case 12: return "取最高位(只一项)";
			case 13: return "取次数";
			case 14: return "直送数据中心";
			default: return "不提取";
		}
	}
}

/// <summary>
/// .fan 方案文件的字节级读写：CFanganXy::LoadFile(567) / SaveFile(503)。
/// 头部 20 个 long：
///   [0]=1313228628（'T','G','F','N'）[1]=80
///   [4]/[5] 目录名字串数量/起始地址（每条 MAX_PATH=260 字节）
///   [6]/[7] 查询参数表数量/起始地址（每条 STRU1024BYTE=1024 字节）
///   [8]/[9] 窗口设置值数量/起始地址（每条 XIAZHU=55*4=220 字节）
///   [11] 条件组合（步骤树）起始地址 = 80
///
/// 两种磁盘布局（Ini\config.ini 的 [Compatibility] ForceOldFormat 决定存哪种）：
///   老格式 ForceOldFormat=1：头 80 → 步骤 100*n → 4 零 → 字符串 260*m → 4 零 →
///       参数表 1024*k → 4 零 → 窗口设置 220*s → 4 零
///   扩展格式 ForceOldFormat=0：参数槽记录被撑大（anHead[3] 写槽跨距，如 80,000），
///       槽里前 1024 字节仍是勾选表、其余全 0；步骤记录头 16 字节在两种格式里都是内存绝对地址
///       （m_pParent/m_pParentTrue/m_pLChild/m_pRChild），详见 MapExtendedPointers。
/// </summary>
public enum XyFanFormat
{
	/// <summary>老格式（ForceOldFormat=1，参数表 1024 字节）。</summary>
	Old = 0,
	/// <summary>扩展格式（ForceOldFormat=0，参数表区和设置区之间多一块扩展区）。</summary>
	Extended = 1,
}

internal sealed class XyFanScheme
{
	public const int HeaderSize = 80;
	public const int StrSize = 260;
	public const int ParamSize = 1024;
	public const int ZhuSize = 220;
	public const int Magic = 1313228628;
	/// <summary>SaveFile 在每个区段后面写一个 long 0（区段分隔符）。</summary>
	public const int SectionGap = 4;

	public readonly List<XyFanStep> Flat = new List<XyFanStep>();
	public readonly List<string> Strings = new List<string>();
	public readonly List<byte[]> Params = new List<byte[]>();
	public readonly List<XyZhu> SetValues = new List<XyZhu>();
	public XyFanStep Root;
	public byte[] Data;
	public string Path = "";
	public string Error = "";

	// ---------- 格式判别与参数槽 ----------
	// 两种格式的区段布局是**同一套** anHead 字段，区别只在「参数槽记录有多大」：
	//   anHead[3] = 参数槽跨距（新版本才写；老版本 = 0）
	//   anHead[4]/[5] = 字符串条数/偏移（每条 260）
	//   anHead[6]/[7] = 参数槽条数/偏移（每槽 ParamStride 字节，槽的第一块 1024 字节是勾选表）
	//   anHead[8]/[9] = 窗口设置条数/偏移（每条 220）
	//   anHead[11]    = 条件组合（步骤树）偏移，一般 80
	// 老格式：槽跨距 = 1024（参数槽紧接设置表）；扩展格式：槽跨距 > 1024（多出来的是全 0）。
	// 例：85KB 那份 2 槽 × 40,960；249KB/179KB 这两份 anHead[3]=80,000。
	public XyFanFormat Format = XyFanFormat.Old;
	public string FormatName { get { return Format == XyFanFormat.Extended ? "扩展格式" : "老格式"; } }
	public bool IsExtended { get { return Format == XyFanFormat.Extended; } }
	/// <summary>参数槽跨距（字节）：anHead[3] 有值就用它，否则 1024（老格式）/ 由参数区长度除以槽数算出。</summary>
	public int ParamStride = ParamSize;
	/// <summary>参数区起点/总长度（parOff .. parOff + parCount*ParamStride）。</summary>
	public int ParamAreaOffset;
	public int ParamAreaLength;
	/// <summary>各参数槽（勾选表）的绝对偏移，下标 = m_iPosCanshu。</summary>
	public readonly List<int> ParamTableOffsets = new List<int>();
	/// <summary>扩展格式里 A(0)=记录 0 的自身地址；下标 =（addr-A(0)）/StepStride。0 = 没认出来。</summary>
	public int AddressBase;
	/// <summary>扩展格式里记录之间的地址步长（= 内存里 sizeof(STEPOFFANGAN)：特围 100，主参肖/多期分析 120）。</summary>
	public int StepStride;
	/// <summary>扩展格式的绝对地址→步骤下标映射是否全部对上（老格式恒 true）。</summary>
	public bool PointerMapOk = true;
	/// <summary>解析过程中的说明/推测（不致命，界面上可以照原样显示）。</summary>
	public readonly List<string> Notes = new List<string>();

	public int StepCount { get { return Flat.Count; } }

	public static XyFanScheme Load(string path)
	{
		XyFanScheme f = new XyFanScheme();
		f.Path = path;
		try
		{
			f.ReadBytes(File.ReadAllBytes(path));
		}
		catch (Exception ex)
		{
			f.Error = ex.GetType().Name + " " + ex.Message;
			f.Root = null;
		}
		return f;
	}

	public static XyFanScheme LoadBytes(byte[] data)
	{
		XyFanScheme f = new XyFanScheme();
		f.ReadBytes(data);
		return f;
	}

	/// <summary>读不了就抛异常（带具体原因），给「读取失败」对话框用，绝不静默返回空方案。</summary>
	public static XyFanScheme LoadOrThrow(string path)
	{
		XyFanScheme f = Load(path);
		if (f.Root == null)
			throw new InvalidOperationException(string.IsNullOrEmpty(f.Error) ? "步骤树读取失败（原因未知）" : f.Error);
		return f;
	}

	/// <summary>
	/// 只判格式：参数区按「每槽 1024 字节」算，如果设置表还排在后面更远的地方
	/// （即参数槽里有多出来的字节），就是扩展格式（ForceOldFormat=0）。
	/// **不能用「步骤头是不是绝对地址」来判**：逍遥的 SaveTermItem 是把 STEPOFFANGAN 原样
	/// 写盘的，指针字段在老格式文件里也是绝对地址（例如仓库里 q00013.fan 的 +8=117,608,704，
	/// 但它的参数槽跨距是 1024）；我们自己的写入器才写 0/1。
	/// </summary>
	public static XyFanFormat DetectFormat(byte[] data, out string why)
	{
		why = "";
		if (data == null || data.Length < HeaderSize + 4)
		{
			why = "文件太小";
			return XyFanFormat.Old;
		}
		if (BitConverter.ToInt32(data, 0) != Magic || BitConverter.ToInt32(data, 4) != 80)
		{
			why = "文件头不是 TGFN/80";
			return XyFanFormat.Old;
		}
		int stride = BitConverter.ToInt32(data, 12);        // anHead[3] 参数槽跨距
		int parCount = BitConverter.ToInt32(data, 24);
		int parOff = BitConverter.ToInt32(data, 28);
		int setOff = BitConverter.ToInt32(data, 36);
		if (parOff <= 0 || parCount < 0)
		{
			why = "参数区头无效（anHead[6]/[7]=" + parCount + "/" + parOff + "）";
			return XyFanFormat.Old;
		}
		if (stride > ParamSize)
		{
			why = "参数槽跨距 anHead[3]=" + stride + " 字节（老格式是 " + ParamSize + "），判为扩展格式";
			return XyFanFormat.Extended;
		}
		if (stride <= 0) stride = ParamSize;
		int gap = setOff - (parOff + parCount * stride + SectionGap);
		if (gap > 0)
		{
			why = "参数区按 " + stride + " 字节/槽算完还多出 " + gap + " 字节（设置表在 " + setOff + "），判为扩展格式";
			return XyFanFormat.Extended;
		}
		why = "参数槽跨距 " + stride + " 字节，参数区紧接窗口设置区（设置表在 " + setOff + "）";
		return XyFanFormat.Old;
	}

	private void ReadBytes(byte[] data)
	{
		Error = "";
		Notes.Clear();
		Flat.Clear();
		Strings.Clear();
		Params.Clear();
		SetValues.Clear();
		ParamTableOffsets.Clear();
		Root = null;
		Data = null;
		if (data == null || data.Length < HeaderSize + XyFanStep.Size)
		{
			Error = "文件太小（" + (data == null ? 0 : data.Length) + " 字节），不是 .fan 方案文件";
			return;
		}
		if (BitConverter.ToInt32(data, 0) != Magic || BitConverter.ToInt32(data, 4) != 80)
		{
			Error = "文件头不是 TGFN/80，不是 .fan 方案文件";
			return;
		}
		int stepOff = BitConverter.ToInt32(data, 44);       // anHead[11]
		if (stepOff < HeaderSize || stepOff > data.Length - XyFanStep.Size)
		{
			Error = "条件组合区偏移无效：anHead[11]=" + stepOff + "，文件长度 " + data.Length;
			return;
		}

		int strideHdr = BitConverter.ToInt32(data, 12);     // anHead[3]
		int strCount = BitConverter.ToInt32(data, 16);      // anHead[4]
		int strOff = BitConverter.ToInt32(data, 20);        // anHead[5]
		int parCount = BitConverter.ToInt32(data, 24);      // anHead[6]
		int parOff = BitConverter.ToInt32(data, 28);        // anHead[7]
		int setCount = BitConverter.ToInt32(data, 32);      // anHead[8]
		int setOff = BitConverter.ToInt32(data, 36);        // anHead[9]
		if (parCount < 0 || setCount < 0 || strCount < 0)
		{
			Error = "文件头里的区段数量是负数（" + strCount + "/" + parCount + "/" + setCount + "），文件已损坏";
			return;
		}
		if (setCount > 0)
		{
			if (setOff <= 0 || setOff + setCount * ZhuSize > data.Length)
			{
				Error = "窗口设置区越界：anHead[9]=" + setOff + "，" + setCount + " 条 × " + ZhuSize
					+ " 字节，文件长度 " + data.Length;
				return;
			}
		}
		// 参数槽跨距：新版本直接写在 anHead[3]；老版本是 0，此时槽跨距 = 1024；
		// 85KB 那批「anHead[3]=0 但参数区被撑大了」的文件，用参数区总长/槽数反推。
		ParamStride = strideHdr > 0 ? strideHdr : ParamSize;
		if (parCount > 0)
		{
			int span = setOff - SectionGap - parOff;
			if (strideHdr <= 0 && span > parCount * ParamSize && span % parCount == 0)
				ParamStride = span / parCount;
			ParamAreaOffset = parOff;
			ParamAreaLength = parCount * ParamStride;
			if (parOff <= 0 || (long)parOff + ParamAreaLength > data.Length)
			{
				Error = "查询参数表区越界：anHead[7]=" + parOff + "，" + parCount + " 槽 × " + ParamStride
					+ " 字节，文件长度 " + data.Length;
				return;
			}
		}

		string why;
		Format = DetectFormat(data, out why);
		Data = (byte[])data.Clone();
		if (!string.IsNullOrEmpty(why)) Notes.Add("格式判别：" + why);

		// ---- 条件组合（步骤树）：两种格式的顺序都是「本结点 → 左子树 → 右子树」，
		//      子树字段只判非 0，所以一套递归读法通吃；扩展格式的绝对地址另外映射成下标做校验。
		int off = stepOff;
		int guard = 0;
		Root = ReadNode(data, ref off, 0, ref guard, 0);
		if (Root == null)
		{
			Error = "条件组合（步骤树）读取失败：在偏移 " + off + " 处读不出 100 字节的步骤记录";
			return;
		}
		// ---- 完整性校验：步数 × 100 必须正好等于步骤区字节数 ----
		// 步骤区后面紧跟一个 long 0（SectionGap），再是字符串区，所以上界 = anHead[5]-4；
		// anHead[5] 不可用时依次退到参数区（anHead[7]）/设置区（anHead[9]）起点 —— 它们都排在步骤区之后。
		// 以前只有「off+100 > 文件长」就 return，尾部被截断的步骤会静默少读（ext\bad\trunc.fan：
		// 步骤区 1200 字节应 12 步，只读出 4 步还照常显示）。这里宁可显式失败，也不静默少读。
		int stepAfter = 0;
		if (strCount > 0 && strOff > stepOff + SectionGap) stepAfter = strOff;
		else if (parCount > 0 && parOff > stepOff + SectionGap) stepAfter = parOff;
		else if (setCount > 0 && setOff > stepOff + SectionGap) stepAfter = setOff;
		if (stepAfter > 0)
		{
			int span = stepAfter - SectionGap - stepOff;
			int expect = span / XyFanStep.Size;
			if (span % XyFanStep.Size != 0 || Flat.Count != expect)
			{
				throw new InvalidOperationException("步骤区长度校验失败：步骤区 " + span + " 字节 = "
					+ (span / (double)XyFanStep.Size).ToString("0.##") + " 步（每条 " + XyFanStep.Size
					+ " 字节），树里只读出 " + Flat.Count + " 步。文件可能被截断或来自未知版本"
					+ "（步骤树起点 anHead[11]=" + stepOff + "，字符串区 anHead[5]=" + strOff
					+ "，参数区 anHead[7]=" + parOff + "，设置区 anHead[9]=" + setOff + "）");
			}
			Notes.Add("步骤区校验：步骤区 " + span + " 字节 = " + expect + " 步 × " + XyFanStep.Size
				+ "，树里读出 " + Flat.Count + " 步，正好走完");
		}
		else
		{
			Notes.Add("步骤区校验：拿不到步骤区上界（anHead[5]/[7]/[9] 都无效），跳过完整性校验");
		}
		if (Format == XyFanFormat.Extended) MapExtendedPointers();

		if (strCount > 0 && (strOff <= 0 || strOff >= data.Length))
			Notes.Add("目录名字串区偏移无效（anHead[5]=" + strOff + "），按没有字符串处理");
		else
		{
			for (int i = 0; i < strCount; i++)
			{
				int p = strOff + i * StrSize;
				if (p + StrSize > data.Length) break;
				Strings.Add(ReadCString(data, p, StrSize));
			}
		}

		// ---- 参数槽：第 k 槽 = parOff + k*ParamStride 起的前 1024 字节（勾选表）。
		//      m_iPosCanshu 就是 k（0 号在老格式里是空表占位；新格式里 0 号也可能是真的空槽）。
		for (int i = 0; i < parCount; i++)
		{
			int p = parOff + i * ParamStride;
			byte[] buf = new byte[ParamSize];
			if (p >= 0 && p + ParamSize <= data.Length) Array.Copy(data, p, buf, 0, ParamSize);
			Params.Add(buf);
			ParamTableOffsets.Add(p);
		}
		int pickedTotal = 0;
		for (int i = 0; i < Params.Count; i++) pickedTotal += CountNonZero(Params[i]);
		if (parCount > 0)
			Notes.Add("参数区 " + parCount + " 槽 × " + ParamStride + " 字节（" + parOff + ".." + (parOff + ParamAreaLength)
				+ "），每槽前 " + ParamSize + " 字节是勾选表；非 0 勾选位合计 " + pickedTotal);

		if (setCount > 0)
		{
			for (int i = 0; i < setCount; i++)
			{
				int p = setOff + i * ZhuSize;
				if (p + ZhuSize > data.Length) break;
				XyZhu z = new XyZhu();
				for (int k = 0; k < 55; k++) z.F[k] = BitConverter.ToInt32(data, p + k * 4);
				SetValues.Add(z);
			}
		}
	}

	// ================================================================== 扩展区（ForceOldFormat=0）
	private static int CountNonZero(byte[] b)
	{
		int n = 0;
		if (b == null) return 0;
		int max = Math.Min(ParamSize, b.Length);
		for (int i = 0; i < max; i++) if (b[i] != 0) n++;
		return n;
	}

	/// <summary>
	/// 扩展格式的步骤记录头 16 字节是内存里的绝对地址（STEPOFFANGAN 前四个指针）：
	///   +0 m_pParent  +4 m_pParentTrue  +8 m_pLChild  +12 m_pRChild
	/// 同一批分配出来的记录地址是 A(i) = A(0) + 步长*i，下标 =（addr - A(0)）/ 步长。
	/// 步长 = 内存里 sizeof(STEPOFFANGAN)，不一定是 100：特围/鸿泰/动态肖 是 100，
	/// 主参肖13次、多期分析 是 120。这里用「前两条记录的自身地址之差」现算。
	/// 记录的自身地址不单独存盘，但读树时可以顺手带下来：node 的地址等于父结点的 LChild，
	/// 或者上一个兄弟的 RChild；根结点的地址取「第 1 条记录的 m_pParent」。
	/// 跨分配的记录不一定连续（特围最后两条在另一段堆里），这套映射只用于**校验/诊断/以后写回**；
	/// 读树只看字段非 0，顺序永远是「本结点 → 左子树 → 右子树」。
	/// </summary>
	private void MapExtendedPointers()
	{
		int n = Flat.Count;
		if (n == 0) return;
		Dictionary<int, int> map = new Dictionary<int, int>();
		for (int i = 0; i < n; i++)
		{
			int a = Flat[i].SelfAddr;
			if (a != 0 && !map.ContainsKey(a)) map[a] = i;
		}
		// 根结点的自身地址：第 1 条记录的 m_pParent
		if (n > 1 && Flat[1].RawParent != 0 && !map.ContainsKey(Flat[1].RawParent))
			map[Flat[1].RawParent] = 0;
		AddressBase = 0;
		foreach (KeyValuePair<int, int> kv in map) if (kv.Value == 0) { AddressBase = kv.Key; break; }

		// 步长：前两条记录自身地址之差（地址是 32 位有符号，用 long 防溢出）
		StepStride = 0;
		if (n > 2 && Flat[1].SelfAddr != 0 && Flat[2].SelfAddr != 0)
		{
			long d = (long)Flat[2].SelfAddr - Flat[1].SelfAddr;
			if (d > 0 && d <= 4096) StepStride = (int)d;
		}
		if (StepStride == 0) StepStride = XyFanStep.Size;

		int unresolved = 0;
		PointerMapOk = true;
		foreach (XyFanStep s in Flat)
		{
			s.ParentIndex = Idx(map, s.RawParent);
			s.ParentTrueIndex = Idx(map, s.RawParentTrue);
			s.LChildIndex = Idx(map, s.RawLChild);
			s.RChildIndex = Idx(map, s.RawRChild);
			if ((s.RawLChild != 0 && s.LChildIndex < 0) || (s.RawRChild != 0 && s.RChildIndex < 0))
			{
				PointerMapOk = false;
				unresolved++;
			}
			// 交叉校验：地址映射出来的子/兄弟下标，应该和顺序读出来的树完全一致
			if (s.LChildIndex >= 0 && (s.LChild == null || s.LChild.Index != s.LChildIndex)) PointerMapOk = false;
			if (s.RChildIndex >= 0 && (s.RChild == null || s.RChild.Index != s.RChildIndex)) PointerMapOk = false;
			if (s.ParentIndex >= 0 && !IsUnder(Flat[s.ParentIndex], s)) PointerMapOk = false;
		}
		Notes.Add("步骤指针：共 " + n + " 条，A(0)=" + AddressBase + "，地址步长 " + StepStride
			+ "（下标=（地址-A(0)）/步长），地址映射 "
			+ (PointerMapOk ? "全部对上" : "有 " + unresolved + " 个地址对不上（树按出现顺序读，不受影响）"));
	}

	private static int Idx(Dictionary<int, int> map, int addr)
	{
		if (addr == 0) return -1;
		int i;
		return map.TryGetValue(addr, out i) ? i : -1;
	}

	/// <summary>child 是不是 parent 的孩子（孩子链 = LChild 起沿 RChild 走）。</summary>
	private static bool IsUnder(XyFanStep parent, XyFanStep child)
	{
		if (parent == null || child == null) return false;
		for (XyFanStep c = parent.LChild; c != null; c = c.RChild) if (c == child) return true;
		return false;
	}


	private XyFanStep ReadNode(byte[] data, ref int off, int depth, ref int guard, int selfAddr)
	{
		// guard 只防递归失控：每读一条 off 只前进 100，所以读取条数天然 ≤ 文件长度/100。
		// 以前写死 50000，14MB 的真实方案（小金个人版本金字塔样板方案，62649 步）会被截断在
		// 50001 步还不报错；现在按文件大小给上限，既不会失控也不会少读。
		int guardCap = data.Length / XyFanStep.Size + 16;
		if (depth > 200 || guard > guardCap) return null;
		if (off + XyFanStep.Size > data.Length) return null;
		XyFanStep s = new XyFanStep();
		s.Index = Flat.Count;
		s.Offset = off;
		s.SelfAddr = selfAddr;
		s.RawParent = BitConverter.ToInt32(data, off + 0);
		s.RawParentTrue = BitConverter.ToInt32(data, off + 4);
		s.RawLChild = BitConverter.ToInt32(data, off + 8);
		s.RawRChild = BitConverter.ToInt32(data, off + 12);
		s.HasLChild = s.RawLChild != 0;
		s.HasRChild = s.RawRChild != 0;
		s.ValidStep = data[off + 16];
		s.Window = data[off + 17];
		s.WorkType = BitConverter.ToUInt16(data, off + 18);
		s.WorkHelp1 = BitConverter.ToInt32(data, off + 20);
		s.WorkHelp2 = BitConverter.ToInt32(data, off + 24);
		s.ResultMake = data[off + 28];
		s.ResultSaveTo = BitConverter.ToInt32(data, off + 32);
		s.HasXiangxi = data[off + 36];

		s.QuZhuiduoWeishu = BitConverter.ToInt32(data, off + 40);
		s.QuZhuishaoWeishu = BitConverter.ToInt32(data, off + 48);
		s.QuZhongjianStart = BitConverter.ToInt32(data, off + 56);
		s.QuZhongjianEnd = BitConverter.ToInt32(data, off + 60);
		s.SheZhuiduoWeishu = BitConverter.ToInt32(data, off + 68);
		s.SheZhuishaoWeishu = BitConverter.ToInt32(data, off + 76);
		s.SheZhongjianStart = BitConverter.ToInt32(data, off + 84);
		s.SheZhongjianEnd = BitConverter.ToInt32(data, off + 88);

		// 筛选开关按 STEPOFFANGAN 结构体（BaseData.h 508）只认标志字节：
		//   m_bQuZhuiduo(37) / m_bQuZhuishao(44) / m_bQuZhongjian(52) / m_bShe*(64/72/80)，
		//   TiquTiaojianData 41679 里也只判这些 BYTE，不看位数。
		//   早先的版本用「位数 > 0」或标志字节，会把「取最高位」当成「取最高位且大于N次」
		//   而提取不出东西（例如 各类\9后处理 的样本 位数=5、标志=0），所以这里改回只认标志。
		s.QuZhuiduo = data[off + 37] != 0 ? 1 : 0;
		s.QuZhuishao = data[off + 44] != 0 ? 1 : 0;
		s.QuZhongjian = data[off + 52] != 0 ? 1 : 0;
		s.SheZhuiduo = data[off + 64] != 0 ? 1 : 0;
		s.SheZhuishao = data[off + 72] != 0 ? 1 : 0;
		s.SheZhongjian = data[off + 80] != 0 ? 1 : 0;

		s.PosXySetValue = BitConverter.ToUInt16(data, off + 92);
		s.PosPathfile = BitConverter.ToUInt16(data, off + 94);
		s.PosCanshu = BitConverter.ToUInt16(data, off + 96);
		s.DataSpace = BitConverter.ToUInt16(data, off + 98);

		Flat.Add(s);
		off += XyFanStep.Size;
		guard++;

		// 源码 SaveTermItem：本结点 → 左子树 → 右子树；LoadLChild 同样顺序递归。
		// 右子树是**同一个层级**的兄弟链，递归深度不能 +1：动态肖那种 854 步的兄弟链以前会在
		// depth>40 处被截断，只读出前 294 步（扩展格式验收时发现）。
		// selfAddr：本记录的自身地址由父结点 LChild / 上一个兄弟 RChild 带下来（扩展格式做地址映射用）。
		if (s.HasLChild) s.LChild = ReadNode(data, ref off, depth + 1, ref guard, s.RawLChild);
		if (s.HasRChild) s.RChild = ReadNode(data, ref off, depth, ref guard, s.RawRChild);
		return s;
	}

	private static string ReadCString(byte[] data, int off, int size)
	{
		int n = 0;
		while (n < size && data[off + n] != 0) n++;
		if (n == 0) return "";
		// 原版写的是 GBK 串，但也有 UTF-8 导出的方案；DecodeText 两种都认
		byte[] raw = new byte[n];
		Array.Copy(data, off, raw, 0, n);
		return XyFanText.DecodeText(raw);
	}

	/// <summary>把某个窗口设置值写进内存副本（自动方案计算用），只改 55 个 long 里指定的字段。</summary>
	public void PatchSetValue(int index, int field, int value)
	{
		if (Data == null) return;
		int setOff = BitConverter.ToInt32(Data, 36);
		if (setOff <= 0 || index < 0 || index >= SetValues.Count) return;
		int p = setOff + index * ZhuSize + field * 4;
		if (p + 4 > Data.Length) return;
		byte[] b = BitConverter.GetBytes(value);
		Array.Copy(b, 0, Data, p, 4);
		if (index < SetValues.Count) SetValues[index].F[field] = value;
	}

	/// <summary>改一条步骤的 m_iPosPathfile（+94，USHORT）：指向字符串区里的参数文本。</summary>
	public bool SetStepPosPathfile(int stepIndex, int value)
	{
		return PatchStepU16(stepIndex, 94, value);
	}

	/// <summary>只改一条步骤记录里的一个 USHORT 字段（不碰相邻字段）。</summary>
	public bool PatchStepU16(int stepIndex, int offset, int value)
	{
		if (Data == null || stepIndex < 0 || stepIndex >= Flat.Count) return false;
		XyFanStep s = Flat[stepIndex];
		if (s == null) return false;
		int p = s.Offset + offset;
		if (p < 0 || p + 2 > Data.Length) return false;
		int v = value & 0xFFFF;
		Data[p] = (byte)(v & 0xFF);
		Data[p + 1] = (byte)((v >> 8) & 0xFF);
		if (offset == 94) s.PosPathfile = v;
		else if (offset == 98) s.DataSpace = v;
		else if (offset == 92) s.PosXySetValue = v;
		else if (offset == 96) s.PosCanshu = v;
		return true;
	}

	/// <summary>步骤树文本（1 层缩进表示子步骤）。</summary>
	public string StepText()
	{
		StringBuilder sb = new StringBuilder();
		int n = 0;
		Walk(Root, 0, ref n, sb);
		return sb.ToString();
	}

	private static void Walk(XyFanStep s, int depth, ref int n, StringBuilder sb)
	{
		if (s == null || depth > 20) return;
		n++;
		sb.Append(new string(' ', depth * 2)).Append(s.Text(n)).Append('\n');
		Walk(s.LChild, depth + 1, ref n, sb);
		Walk(s.RChild, depth, ref n, sb);
	}
}

/// <summary>
/// CFanganXy::FanganComputer(1162) / ComputeStep(2625) 的翻译。
/// 一期的执行 = 从根步骤开始按「本步骤 → 左子树 → 右子树」递归；
/// 每个步骤把结果写进自己的数据空间（m_iDataSpace），再由 JieguoShangcun 上交。
/// </summary>
internal sealed class XyFanRun
{
	public List<XyVerify.Row> Rows;
	public int EndIndex;
	public int Dir = 6;
	public bool SizeOrder = true;
	public int Terms = 10;

	/// <summary>
	/// 【已删除】外部（界面/记忆）传入的属性类。方案运算的属性类只从方案的窗口设置和
	/// 「设置公式属性」步骤里取（见 XyFanStepExec.ClassOf），不再有「外部默认」这条退路。
	/// 单窗口「公式查询」页的界面下拉仍然走 XyFuncContext.ClassIdx（WorkbenchPage.BuildContext）。
	/// </summary>

	/// <summary>超时计时器（TimeoutMs &gt; 0 时才用）。</summary>
	public System.Diagnostics.Stopwatch Deadline;

	/// <summary>
	/// 超时保护：执行开始计时，超过 TimeoutMs 就中止。默认 0 = **不限制**，只靠界面「停止」按钮
	/// （XyProgress.RequestCancel，内核每次 Bump 都会检查）。重方案（数字循环套幸运同位，
	/// q00111 是 1176 次搜索/期、约 11 分钟/期）需要这样才跑得完；
	/// 想临时设上限可用环境变量 QFAPP_FAN_TIMEOUT_MS。
	/// </summary>
	public int TimeoutMs;

	/// <summary>本次是否因为超时被中止（TimeoutMs &lt;= 0 时永远为 false）。</summary>
	public bool TimedOut;

	/// <summary>步骤数据空间（下标 = m_iDataSpace；0 是方案基准，源码 BuildDataSpace 414 从 1 开始分配）。</summary>
	public readonly List<XyZhu> Space = new List<XyZhu>();

	/// <summary>本期的执行缺口（步骤不可执行的具体原因）。</summary>
	public readonly List<string> Gaps = new List<string>();

	/// <summary>最后一次运行的实例（性能诊断用）。</summary>
	public static XyFanRun Last;

	/// <summary>逐步轨迹：每步「输入多少字 → 输出多少字」，详细内容里显示，用来定位哪一步把数据丢了。</summary>
	public readonly List<string> Trace = new List<string>();

	/// <summary>哪些窗口的「窗口设置」是从 .fan 里读到的（严格按 fan 条件算，没读到要提示）。</summary>
	public readonly HashSet<int> LoadedWindows = new HashSet<int>();
	public readonly HashSet<int> WarnedWindows = new HashSet<int>();

	/// <summary>执行说明：文本框回退、参数近似这类不算失败的情况。</summary>
	public readonly List<string> Notes = new List<string>();

	public XyFanScheme Scheme;

	/// <summary>
	/// 方案里「设置公式属性」步骤（窗口1 动作 23/43）声明的公式属性类；-1 = 方案没有显式声明。
	/// 只给「自己既没有设置块、也没有可继承的窗口设置」的步骤当缺省用（见 XyFanStepExec.Settings）。
	/// 为什么需要它：这类步骤排在前面的很常见（例：查询分公式分12肖排列模型的第 3 步「幸运妹妹同位」
	/// 就排在「设置公式属性 肖位类」之前），以前会退到方案里最后一组设置里的 F[3]=0（单特类），
	/// 一旦这一步命中，它的单特类结果先上交给父步骤，父槽的类就成了单特类，
	/// 后面 12 个肖位类的组合结果再跨类折算成号码 —— 同一个方案同一期，输出从 12 肖变成 49 码。
	/// </summary>
	public int PlanClass = -1;

	/// <summary>当前循环状态（期次/方向/目录/名称/数字/文本框/暂存器/数据中心）。</summary>
	public XyFanState State = new XyFanState();

	/// <summary>方案简称（方案结果文件的文件名）。</summary>
	public string SchemeName = "";

	/// <summary>是否把本期结果写进「方案结果」文件（BaocunFanganResult 48393 的行为）。</summary>
	public bool SaveResults = true;

	/// <summary>
	/// 本期方案起始期次位置（源码 CFanganXy::m_nScrollPos）：
	/// 「增减期次位置」的上限就是它（ModifyWindowsScrollPos 1251）。
	/// </summary>
	public int BasePos = 1;

	/// <summary>
	/// 一期的计算 —— CFanganXy::FanganComputer 1162：
	/// 初始化循环状态（ChushihuaDuizanCaozuo 1469）→ 基准数据进 Space[0] → 从根步骤递归。
	/// 返回本期结果（Space[0]）；执行失败返回 null。
	/// </summary>
	public XyZhu Run(int pos, int dir)
	{
		if (Scheme == null || Scheme.Root == null) return null;
		try { W1Kit.CanshuOverride = null; } catch { }
		EnsureSpace(Scheme.Root, 0);
		for (int i = 0; i < Space.Count; i++) Space[i] = XyFanText.Empty();
		Gaps.Clear();
		Notes.Clear();

		// 每期开头 = 源码 ChushihuaDuizanCaozuo（FanganXy.cpp 1469）：
		//   暂存器/文本框/数据中心全部清空，窗口设置 m_anXyNThird 先 ZeroMemory 再写默认值。
		// 所以**上一期步骤改过的「公式属性/项数/阈值」不带到下一期**，数据中心也是每期一份。
		// 以前这里把上一期的 WinSet/LastClass 原样搬过来，连算 N 期时第 2 期起就和单期不一致
		// （查询分公式分12肖排列模型：单期=肖位类 12 肖，连算=单特类 49 码）。
		// 保留期次/方向这类「本期的输入」由下面单独设置。
		State = new XyFanState();
		State.Pos = pos < 1 ? 1 : pos;
		State.Dir = XyW2Engine.NormDir(dir);
		State.ResetForPeriod(State.Pos);
		// 「窗口 N 的设置已由方案步骤载入」也是本期的事：不清的话，第 1 期跑过
		// 「公式查询窗口设置」之后，第 2 期起那些「没有自己设置的步骤」会读到上一期
		// 的设置表，单期与连算又会不一致。
		LoadedWindows.Clear();
		BasePos = State.Pos;   // m_nScrollPos

		string fanPath = Scheme.Path ?? "";
		try
		{
			State.Mulu = Path.GetDirectoryName(fanPath) ?? "";
			State.Mingchen = Path.GetFileNameWithoutExtension(fanPath) ?? "";
		}
		catch (Exception)
		{
			State.Mulu = "";
			State.Mingchen = "";
		}
		SchemeName = XyFanResult.ShortName(fanPath);

		// 参数池：方案执行期间记下当前方案，ParamCsx 才能按优先级找「方案引用/自带的 csx」。
		try { ParamCsx.CurrentPlanPath = fanPath; } catch { }

		XyZhu baseZhu = XyFanText.Empty();
		baseZhu.F[XyZhu.FieldDir] = State.Dir;
		baseZhu.F[XyZhu.FieldPos] = State.Pos;
		Space[0] = baseZhu;

		bool ok = ComputeStep(Scheme.Root, null);
		if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
		{
			try
			{
				XyZhu z0 = Space[0];
				long sum = 0; long mx = 0; int at = 0;
				if (z0 != null)
				{
					for (int i = 1; i <= 49; i++)
					{
						sum += z0.F[i];
						if (z0.F[i] > mx) { mx = z0.F[i]; at = i; }
					}
				}
				Console.Error.WriteLine("[root] 根槽0 列和=" + sum + " 最大=" + mx + "@" + at
					+ " 类型=" + (z0 == null ? "-" : z0.F[XyZhu.FieldType].ToString()));
			}
			catch
			{
			}
		}
		if (!ok) return null;
		return Space[0];
	}

	/// <summary>取/存某个数据空间（0 号是方案基准，写入一律走 SpaceSet）。</summary>
	internal XyZhu SpaceGet(int idx)
	{
		if (idx < 0 || idx >= Space.Count) return null;
		return Space[idx];
	}

	internal void SpaceSet(int idx, XyZhu z)
	{
		if (idx <= 0) return;
		while (Space.Count <= idx) Space.Add(XyFanText.Empty());
		Space[idx] = z;
	}

	/// <summary>本期那一行（没有数据时返回 null）。</summary>
	internal XyVerify.Row CurrentRow()
	{
		if (Rows == null || State.Pos < 0 || State.Pos >= Rows.Count) return null;
		return Rows[State.Pos];
	}

	private void EnsureSpace(XyFanStep s, int depth)
	{
		if (s == null || depth > 40) return;
		int need = s.DataSpace + 1;
		while (Space.Count < need) Space.Add(new XyZhu());
		EnsureSpace(s.LChild, depth + 1);
		EnsureSpace(s.RChild, depth + 1);
	}

	/// <summary>
	/// ComputeStep 2625：清零本步骤数据空间 → 按窗口执行 → 结果上存 → 兄弟步骤。
	/// parentTrue 是「上交目标」的步骤（源码 pParentTrue；根传 NULL，目标就是 Space[0]）。
	/// </summary>
	internal bool ComputeStep(XyFanStep step, XyFanStep parentTrue)
	{
		if (step == null) return false;
		XyProgress.Bump();   // 方案运算的「正进行 N 次计算」按步骤计

		// 超时保护：TimeoutMs <= 0 表示不限制（默认），此时只靠「停止」按钮经 XyProgress 中断。
		if (TimeoutMs > 0 && Deadline != null && Deadline.ElapsedMilliseconds > TimeoutMs)
		{
			TimedOut = true;
			Gaps.Add("执行超过 " + (TimeoutMs / 1000) + " 秒，已中止（可把期数/循环范围调小后重算）");
			return false;
		}

		if (step.Window < 0 || step.Window > 9)
		{
			Gaps.Add(XyFanStepExec.Desc(step) + "：m_bWindow=" + step.Window + " 不在 0..9");
			return false;
		}
		// QinglingDataspace 1763：m_iDataSpace > 0 才清零；源码同一处还写了
		//   xiazhu.m_nfield[54] = -1（类无效）、[53] = m_nDangqianFangxiang、[52] = m_nDangqianQici。
		// 这两个字段是后面 TiquTiaojianData / 暂存器文本 / 结果文件的期次-方向来源，漏了它们
		// 汇总类步骤就得靠「事后补 State.Pos」将就，嵌套循环里还会补成上一层的位置。
		if (step.DataSpace > 0)
		{
			if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
			{
				try
				{
					Console.Error.WriteLine("[clear] 步骤" + step.Index + " 清槽" + step.DataSpace
						+ " 清前cntsum=" + XyFanStepExec.CountSum(SpaceGet(step.DataSpace)));
				}
				catch
				{
				}
			}
			XyZhu blank = XyFanText.Empty();
			blank.F[XyZhu.FieldPos] = State.Pos;
			blank.F[XyZhu.FieldDir] = State.Dir;
			SpaceSet(step.DataSpace, blank);
		}

		// 分窗口处理（ChuliFanganWindow0..9 都在 XyFanStepExec 里）
		bool ok = XyFanStepExec.RunStep(this, step);

		// 源码口径：nRet = 1 就是成功，**结果 0 条也算成功**
		// （MakeXy2GongshiZuheTiaoxuan 54641 挑选了 0 条照样 nRet = 1；
		//   MakeXy1ChaXun 19536 查到 0 条公式也一样）。
		// 「跑完了但没产出」不进失败列表；这行诊断只在排查时（QFAPP_DIAG=1）输出，
		// 正常结果里不显示（用户要求：这种没必要显示）。
		if (ok && step.ResultMake > 0 && !(step.Window == 9 && step.WorkType == 13))
		{
			if (XyFanStepExec.CountSum(SpaceGet(step.DataSpace)) <= 0
				&& Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
			{
				string tag = "[空] 步骤" + (step.Index + 1) + " 产出 0 条（正常）";
				if (!Notes.Contains(tag)) Notes.Add(tag);
			}
		}

		// 本条件的结果上存（源码：窗口9 的第 13 个动作不上存）
		if (ok && step.ResultMake > 0 && !(step.Window == 9 && step.WorkType == 13))
		{
			JieguoShangcun(step, parentTrue);
		}

		// 计算兄弟条件（源码：nRet > 0 才算）
		if (ok && step.RChild != null)
		{
			if (!ComputeStep(step.RChild, parentTrue)) ok = false;
		}
		return ok;
	}

	/// <summary>
	/// JieguoShangcun 2698：m_nResultSaveTo==0 → 上交父步骤（BuzouTiquDataShangchuan 41597
	/// 的次数合并）；1..11 → 写暂存器（SaveTextDataToTempsave 53922）。
	/// </summary>
	internal void JieguoShangcun(XyFanStep step, XyFanStep parentTrue)
	{
		if (step == null || step.ResultMake <= 0 || step.ResultMake >= 14) return;
		int nPosChild = step.DataSpace;
		if (nPosChild <= 0 || nPosChild >= Space.Count) return;
		XyZhu child = Space[nPosChild];
		if (child == null || child.F[XyZhu.FieldType] < 0) return;

		int saveTo = step.ResultSaveTo;
		if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
		{
			try
			{
				Console.Error.WriteLine("[store] " + step.Index + " " + step.ActionName
					+ " make=" + step.ResultMake + " saveTo=" + saveTo
					+ " cls=" + child.F[XyZhu.FieldType] + " cntsum=" + XyFanStepExec.CountSum(child)
					+ " | 本步槽=" + step.DataSpace
					+ " 父步=" + (parentTrue == null ? "null" : parentTrue.Index.ToString())
					+ " 父槽=" + (parentTrue == null ? "-" : parentTrue.DataSpace.ToString()));
			}
			catch
			{
			}
		}
		if (saveTo == 0)
		{
			int nPosParent = parentTrue == null ? 0 : parentTrue.DataSpace;
			if (nPosParent < 0 || nPosParent >= Space.Count) nPosParent = 0;
			XyZhu parent = Space[nPosParent];
			if (parent == null) parent = XyFanText.Empty();
			// 上交前把「属性类不可信」的步骤折算成方案声明的类：
			// 这一步自己既没有设置块（m_iPosXySetValue=0）、方案里也还没载入本窗口的设置时，
			// 它的公式属性只能退到空表/别的步骤那组设置（常常是 0 = 单特类）。
			// 这种步骤一旦命中，它那份单特类（号码）数据先交给父步骤，父槽的类就成了单特类；
			// 后面的肖位类数据再跨类折算成号码 —— 同一个方案同一期，输出从 12 肖变成 49 码
			// （查询分公式分12肖排列模型的第 3 步「幸运妹妹同位」就排在「设置公式属性 肖位类」之前）。
			// 只对这类步骤折算，步骤自带设置的照旧（那是方案自己给它的类）。
			if (step.PosXySetValue <= 0 && !LoadedWindows.Contains(step.Window)
				&& PlanClass >= 0 && XyFanText.ValidClass(PlanClass)
				&& (int)child.F[XyZhu.FieldType] != PlanClass)
			{
				int oldCls = (int)child.F[XyZhu.FieldType];
				child = ToClass(child, PlanClass, YearOf(State.Pos));
				if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
				{
					try
					{
						Console.Error.WriteLine("[store] 上交给父步骤前折算属性类：" + XyClassValue.NameOf(oldCls)
							+ " → " + XyClassValue.NameOf(PlanClass) + "（这一步没有自己的设置块）");
					}
					catch
					{
					}
				}
			}
			MergeShangchuan(parent, child, YearOf(State.Pos));
			Space[nPosParent] = parent;
			return;
		}
		if (saveTo >= 1 && saveTo <= 11)
		{
			StringBuilder sb = new StringBuilder();
			if (step.Window == 9 && step.WorkType >= 3 && step.WorkType <= 4)
			{
				sb.Append(XyFanResult.ShortName(Scheme != null ? Scheme.Path : "")).Append(":  ");
				if (step.ResultMake < 3) sb.Append('\n');
			}
			if (step.ResultMake < 3)
			{
				sb.Append(XyFanTiqu.ShowTongji(child, Rows, State.Pos, true, false));
			}
			else
			{
				int cls = (int)child.F[XyZhu.FieldType];
				sb.Append(XyFanText.ValueList(child, cls, YearOf(State.Pos), 0)).Append('\n');
			}
			State.TempAppend(saveTo, sb.ToString());
			if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
			{
				try
				{
					Console.Error.WriteLine("[temp] step=" + step.Index + " saveTo=" + saveTo
						+ " make=" + step.ResultMake + " cls=" + (int)child.F[XyZhu.FieldType]
						+ " added=" + sb.Length + " total=" + State.TempText(saveTo).Length);
				}
				catch
				{
				}
			}
		}
	}

	internal int YearOf(int pos)
	{
		if (Rows != null && pos >= 0 && pos < Rows.Count) return Rows[pos].Year;
		return DateTime.Now.Year;
	}

	/// <summary>
	/// 把一份次数表折算成指定公式类的次数表：按号码逐个取值再合并
	/// （和 <see cref="MergeShangchuan"/> 的跨类口径一致，方向反过来用）。
	/// 类相同或任一类的模数无效时原样返回。
	/// </summary>
	private static XyZhu ToClass(XyZhu src, int cls, int year)
	{
		if (src == null) return null;
		int st = (int)src.F[XyZhu.FieldType];
		if (st == cls || !XyFanText.ValidClass(st) || !XyFanText.ValidClass(cls)) return src;
		int modS = XyClassValue.ModOf(st);
		int modD = XyClassValue.ModOf(cls);
		if (modS <= 0 || modD <= 0) return src;
		XyZhu dst = new XyZhu();
		for (int n = 1; n <= 49; n++)
		{
			int w = XyClassValue.Of(st, n, year);
			if (w < 1 || w > modS || w >= XyZhu.FieldValid) continue;
			long c = src.F[w];
			if (c == 0) continue;
			int v = XyClassValue.Of(cls, n, year);
			if (v < 1 || v > modD || v >= XyZhu.FieldValid) continue;
			dst.F[v] += c;
		}
		dst.F[XyZhu.FieldType] = cls;
		dst.F[XyZhu.FieldDir] = src.F[XyZhu.FieldDir];
		dst.F[XyZhu.FieldPos] = src.F[XyZhu.FieldPos];
		return dst;
	}

	/// <summary>
	/// BuzouTiquDataShangchuan 41597：父步骤还没有数据就整份接管；同类按项累加；
	/// 不同类先各自折算成号码（XyModeDataToStandNo）再累加。目录连算的跨类汇总也走这里。
	/// </summary>
	internal static void MergeShangchuan(XyZhu dst, XyZhu src, int year)
	{
		if (dst == null || src == null) return;
		int st = (int)src.F[XyZhu.FieldType];
		if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
		{
			try
			{
				long s1 = XyFanStepExec.CountSum(dst), s2 = XyFanStepExec.CountSum(src);
				Console.Error.WriteLine("[merge] dstType=" + dst.F[XyZhu.FieldType] + " srcType=" + st
					+ " dstsum=" + s1 + " srcsum=" + s2);
			}
			catch
			{
			}
		}
		if (!XyFanText.ValidClass(st)) return;
		int dt = (int)dst.F[XyZhu.FieldType];
		if (!XyFanText.ValidClass(dt))
		{
			for (int i = 1; i < 55; i++) dst.F[i] = src.F[i];
			dst.F[XyZhu.FieldType] = src.F[XyZhu.FieldType];
			return;
		}
		if (dt == st)
		{
			int mod = XyClassValue.ModOf(st);
			long added = 0;
			for (int i = 1; i <= mod && i < 55; i++) { dst.F[i] += src.F[i]; added += src.F[i]; }
			if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
			{
				try
				{
					Console.Error.WriteLine("[add] cls=" + st + " mod=" + mod + " 本次累加=" + added
						+ " after=" + XyFanStepExec.CountSum(dst));
				}
				catch
				{
				}
			}
			return;
		}
		// 跨类：两边都折算成号码
		int modD = XyClassValue.ModOf(dt);
		int modS = XyClassValue.ModOf(st);
		long[] buf = new long[55];
		for (int n = 1; n <= 49; n++)
		{
			int v = XyClassValue.Of(dt, n, year);
			if (v >= 1 && v <= modD && dst.F[v] > 0) buf[n] += dst.F[v];
			int w = XyClassValue.Of(st, n, year);
			if (w >= 1 && w <= modS && src.F[w] > 0) buf[n] += src.F[w];
		}
		for (int i = 0; i < 55; i++) dst.F[i] = buf[i];
		dst.F[XyZhu.FieldType] = 0;
		dst.F[XyZhu.FieldDir] = src.F[XyZhu.FieldDir];
		dst.F[XyZhu.FieldPos] = src.F[XyZhu.FieldPos];
	}


}

/// <summary>
/// TiquTiaojianData(41679) 的逐分支翻译 —— 提取方式 1..13。
/// ShowXyTongjiShuju(37570) / KaichuShuxingBenqi(43456) / JudgeXyChumaPosNew(37646) 也在这里。
/// </summary>
internal static class XyFanTiqu
{
	/// <summary>提取本条件指定的数据；失败返回 null。</summary>
	public static XyZhu Tiqu(XyZhu src, XyFanStep step)
	{
		if (src == null || step == null) return null;
		int mode = step.ResultMake;
		int type = (int)src.F[XyZhu.FieldType];
		int dir = (int)src.F[XyZhu.FieldDir];
		int pos = (int)src.F[XyZhu.FieldPos];
		if (mode < 1 || mode > 13 || type < 0 || type >= XyClassValue.TotalCount) return null;
		if (dir < 0 || dir > 8) return null;

		int mog = XyClassValue.ModOf(type);
		long[] a = src.F;
		XyZhu dst = new XyZhu();
		dst.F[XyZhu.FieldType] = type;
		dst.F[XyZhu.FieldDir] = dir;
		dst.F[XyZhu.FieldPos] = pos;

		long maxTimes = a[1], minTimes = a[1];
		for (int c = 2; c <= mog; c++)
		{
			if (maxTimes < a[c]) maxTimes = a[c];
			else if (minTimes > a[c]) minTimes = a[c];
		}
		bool hasDiff = maxTimes > minTimes && minTimes >= 0;

		if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1" && mode >= 3 && mode <= 6)
		{
			try
			{
				StringBuilder dbg = new StringBuilder();
				StringBuilder who = new StringBuilder();
				for (int c = 1; c <= mog; c++)
				{
					dbg.Append(a[c]).Append(',');
					if (a[c] == minTimes) who.Append(c).Append(',');
				}
				System.Console.Error.WriteLine("[tiqu] mode=" + mode + " mog=" + mog + " max=" + maxTimes
					+ " min=" + minTimes + " hasDiff=" + hasDiff + " 全部次数=" + dbg
					+ " 最低位下标=" + who);
			}
			catch
			{
			}
		}

		switch (mode)
		{
			case 1:      // 取结果综合
				return src.Clone();

			case 2:      // 取百分比综合
			{
				long total = 0;
				for (int c = 1; c <= mog; c++) total += a[c];
				if (total > 0)
					for (int c = 1; c <= mog; c++) dst.F[c] = a[c] * 10000 / total;
				return dst;
			}

			case 3:      // 取最低位
			{
				if (!hasDiff) return dst;
				if (step.QuZhuishao != 0)
				{
					if (minTimes < step.QuZhuishaoWeishu)
						for (int c = 1; c <= mog; c++) if (a[c] == minTimes) dst.F[c] = 1;
				}
				else
				{
					for (int c = 1; c <= mog; c++) if (a[c] == minTimes) dst.F[c] = 1;
				}
				return dst;
			}

			case 4:      // 取最高位
			{
				if (!hasDiff) return dst;
				if (step.QuZhuiduo != 0)
				{
					if (maxTimes > step.QuZhuiduoWeishu)
						for (int c = 1; c <= mog; c++) if (a[c] == maxTimes) dst.F[c] = 1;
				}
				else
				{
					for (int c = 1; c <= mog; c++) if (a[c] == maxTimes) dst.F[c] = 1;
				}
				return dst;
			}

			case 5:      // 取两头
			{
				if (!hasDiff) return dst;
				for (int c = 1; c <= mog; c++) if (a[c] == maxTimes || a[c] == minTimes) dst.F[c] = 1;
				return dst;
			}

			case 6:      // 取非最低位
			{
				if (!hasDiff) return dst;
				for (int c = 1; c <= mog; c++) if (a[c] != minTimes) dst.F[c] = 1;
				return dst;
			}

			case 7:      // 取非最高位
			{
				if (!hasDiff) return dst;
				for (int c = 1; c <= mog; c++) if (a[c] != maxTimes) dst.F[c] = 1;
				return dst;
			}

			case 8:      // 取非两头
			{
				if (!hasDiff) return dst;
				for (int c = 1; c <= mog; c++) if (a[c] != maxTimes && a[c] != minTimes) dst.F[c] = 1;
				return dst;
			}

			case 9:      // 取定位
			case 10:     // 取绝对同位
			{
				if (!hasDiff) return dst;
				long[] anData = new long[55];
				long add = 0;
				for (long line = minTimes; line <= maxTimes; line++)
				{
					if (mode == 9)
					{
						long noFind = 1;
						for (int c = 1; c <= mog; c++)
						{
							if (a[c] == line)
							{
								if (noFind != 0) { noFind = 0; add++; }
								anData[c] = add;
							}
						}
					}
					else
					{
						for (int c = 1; c <= mog; c++)
						{
							if (a[c] == line) { add++; anData[c] = add; }
						}
					}
				}
				if (step.QuZhongjian != 0 || step.QuZhuiduo != 0 || step.QuZhuishao != 0)
				{
					if (step.QuZhuiduo != 0)
					{
						long v = add - step.QuZhuiduoWeishu;
						for (int c = 1; c <= mog; c++) if (anData[c] > v) dst.F[c] = 1;
					}
					if (step.QuZhuishao != 0)
					{
						long v = step.QuZhuishaoWeishu;
						for (int c = 1; c <= mog; c++) if (anData[c] <= v) dst.F[c] = 1;
					}
					if (step.QuZhongjian != 0)
					{
						long v1 = step.QuZhongjianStart;
						long v2 = step.QuZhongjianEnd;
						for (int c = 1; c <= mog; c++) if (anData[c] >= v1 && anData[c] <= v2) dst.F[c] = 1;
					}
				}
				else
				{
					for (int c = 1; c <= mog; c++) dst.F[c] = 1;
				}
				if (step.SheZhuiduo != 0)
				{
					long v = add - step.SheZhuiduoWeishu;
					for (int c = 1; c <= mog; c++) if (anData[c] > v) dst.F[c] = 0;
				}
				if (step.SheZhuishao != 0)
				{
					long v = step.SheZhuishaoWeishu;
					for (int c = 1; c <= mog; c++) if (anData[c] <= v) dst.F[c] = 0;
				}
				if (step.SheZhongjian != 0)
				{
					long v1 = step.SheZhongjianStart;
					long v2 = step.SheZhongjianEnd;
					for (int c = 1; c <= mog; c++) if (anData[c] >= v1 && anData[c] <= v2) dst.F[c] = 0;
				}
				return dst;
			}

			case 11:     // 取最低位(只一项)
			{
				if (!hasDiff) return dst;
				List<int> hits = new List<int>();
				for (int c = 1; c <= mog; c++) if (a[c] == minTimes) hits.Add(c);
				if (hits.Count != 1) return dst;
				int c0 = hits[0];
				if (step.QuZhuishao != 0 && a[c0] >= step.QuZhuishaoWeishu) return dst;
				dst.F[c0] = 1;
				return dst;
			}

			case 12:     // 取最高位(只一项)
			{
				if (!hasDiff) return dst;
				List<int> hits = new List<int>();
				for (int c = 1; c <= mog; c++) if (a[c] == maxTimes) hits.Add(c);
				if (hits.Count != 1) return dst;
				int c0 = hits[0];
				if (step.QuZhuiduo != 0 && a[c0] <= step.QuZhuiduoWeishu) return dst;
				dst.F[c0] = 1;
				return dst;
			}

			case 13:     // 取次数
			{
				if (!hasDiff) return dst;
				if (step.QuZhongjian != 0 || step.QuZhuiduo != 0 || step.QuZhuishao != 0)
				{
					if (step.QuZhuiduo != 0)
						for (int c = 1; c <= mog; c++) if (a[c] > step.QuZhuiduoWeishu) dst.F[c] = 1;
					if (step.QuZhuishao != 0)
						for (int c = 1; c <= mog; c++) if (a[c] < step.QuZhuishaoWeishu) dst.F[c] = 1;
					if (step.QuZhongjian != 0)
						for (int c = 1; c <= mog; c++)
							if (a[c] >= step.QuZhongjianStart && a[c] <= step.QuZhongjianEnd) dst.F[c] = 1;
				}
				else
				{
					for (int c = 1; c <= mog; c++) dst.F[c] = 1;
				}
				if (step.SheZhuiduo != 0)
					for (int c = 1; c <= mog; c++) if (a[c] > step.SheZhuiduoWeishu) dst.F[c] = 0;
				if (step.SheZhuishao != 0)
					for (int c = 1; c <= mog; c++) if (a[c] < step.SheZhuishaoWeishu) dst.F[c] = 0;
				if (step.SheZhongjian != 0)
					for (int c = 1; c <= mog; c++)
						if (a[c] >= step.SheZhongjianStart && a[c] <= step.SheZhongjianEnd) dst.F[c] = 0;
				return dst;
			}
		}
		return null;
	}

	/// <summary>KaichuShuxingBenqi(43456)：下期实出值在本类下出现的次数标记（1 平码，2 特码）。</summary>
	public static long[] Kaichu(List<XyVerify.Row> rows, int pos, int type, int dir)
	{
		long[] marks = new long[55];
		if (rows == null || type < 0 || type >= XyClassValue.TotalCount) return marks;
		if (pos < 0 || pos + 1 >= rows.Count) return marks;
		int d = dir < 0 || dir > 8 ? 6 : dir;
		int low, high;
		if (d < 7) { low = high = d; }
		else if (d == 8) { low = 0; high = 6; }
		else { low = 0; high = 5; }
		int mog = XyClassValue.ModOf(type);
		XyVerify.Row nxt = rows[pos + 1];
		for (int f = low; f <= high; f++)
		{
			int ball = nxt.Balls[f];
			int v = XyClassValue.Of(type, ball, nxt.Year);
			if (v > 0 && v <= mog)
			{
				if (marks[v] < 2) marks[v] = (f == 6) ? 2 : 1;
			}
		}
		return marks;
	}

	/// <summary>
	/// 取值显示名：优先用和「查询结果」同一套取名函数（W1Kit.ValueName），
	/// 这样汇总框里的写法跟桌面一致——尾数类显示「1尾…9尾,0尾」而不是 01..10。
	/// 取不到再退回 XyW2Engine.ValueText。
	/// </summary>
	public static string ValueNameOf(int cls, int value, int year)
	{
		string n = null;
		try { n = W1Kit.ValueName(cls, value, year); } catch { n = null; }
		if (!string.IsNullOrEmpty(n) && n != "—") return n;
		return XyW2Engine.ValueText(cls, value, year);
	}

	/// <summary>
	/// ShowXyTongjiShuju(37570)：把次数数组变成 〖N次〗 行。
	/// 次数分组按「先出现先列出」（源码 InsertDwordData 的插入顺序）。
	/// </summary>
	public static string ShowTongji(XyZhu z, List<XyVerify.Row> rows, int pos, bool maCi, bool percent, bool historyCounts = false)
	{
		if (z == null) return "";
		int type = (int)z.F[XyZhu.FieldType];
		int dir = (int)z.F[XyZhu.FieldDir];
		if (type < 0 || type >= XyClassValue.TotalCount) return "";
		int mog = XyClassValue.ModOf(type);

		long total = 0;
		List<long> order = new List<long>();
		for (int c = 1; c <= mog; c++)
		{
			long v = z.F[c];
			total += v;
			if (!order.Contains(v)) order.Add(v);
		}
		order.Sort();   // 桌面版是 0 次 → 1 次 → 2 次… 升序，不是按号码出现顺序
		if (total < 1) total = 1;

		long[] marks = Kaichu(rows, pos, type, dir);
		StringBuilder sb = new StringBuilder();
		foreach (long times in order)
		{
			StringBuilder line = new StringBuilder();
			if (percent) line.Append("〖").Append(times).Append("次〗[")
				.Append((100.0 * times / total).ToString("0.00")).Append("%]:");
			else line.Append("〖").Append(times).Append("次〗:");
			int count = 0;
			for (int c = 1; c <= mog; c++)
			{
				if (z.F[c] != times) continue;
				if (marks[c] > 0) line.Append(marks[c] == 2 ? "★" : "☆");
				line.Append(ValueNameOf(type, c, rows != null && pos >= 0 && pos < rows.Count ? rows[pos].Year : DateTime.Now.Year));
				line.Append(',');
				count++;
			}
			if (maCi) line.Append('(').Append(count).Append("码)");
			sb.Append(line).Append('\n');
		}
		// 用户要求：目录连算把每个值「历史开出的次数」列出来
		if (historyCounts)
		{
			long[] hist = HistoryCounts(rows, type, dir, mog);
			int hy = rows != null && rows.Count > 0 ? rows[rows.Count - 1].Year : DateTime.Now.Year;
			StringBuilder hb = new StringBuilder();
			bool first = true;
			foreach (long times in order)
			{
				for (int c = 1; c <= mog; c++)
				{
					if (z.F[c] != times) continue;
					if (!first) hb.Append('、');
					first = false;
					hb.Append(ValueNameOf(type, c, hy)).Append(' ').Append(hist[c]).Append("次");
				}
			}
			if (hb.Length > 0) sb.Append("历史开出次数：").Append(hb).Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>按当前类+方向统计每个取值在全部历史里出现在多少期（同1期多个球只算1次）。</summary>
	private static long[] HistoryCounts(List<XyVerify.Row> rows, int type, int dir, int mog)
	{
		long[] hist = new long[55];
		if (rows == null || rows.Count == 0 || mog <= 0 || mog > 54) return hist;
		int d = dir < 0 || dir > 8 ? 6 : dir;
		int low, high;
		if (d < 7) { low = high = d; }
		else if (d == 8) { low = 0; high = 6; }
		else { low = 0; high = 5; }
		foreach (XyVerify.Row r in rows)
		{
			if (r == null || r.Balls == null || r.Balls.Length < 7) continue;
			bool[] seen = new bool[55];
			for (int f = low; f <= high; f++)
			{
				int v = XyClassValue.Of(type, r.Balls[f], r.Year);
				if (v > 0 && v <= mog && !seen[v]) { seen[v] = true; hist[v]++; }
			}
		}
		return hist;
	}

	/// <summary>JudgeXyChumaPosNew(37646)：本期实出值落在次数数组的哪个位置，返回 0/1。</summary>
	public static bool ChumaPos(XyZhu z, List<XyVerify.Row> rows, int pos, int dir, out long top)
	{
		top = -1;
		if (z == null || rows == null) return false;
		int type = (int)z.F[XyZhu.FieldType];
		if (type < 0 || type >= XyClassValue.TotalCount) return false;
		if (pos < 0 || pos + 1 >= rows.Count) return false;
		int mog = XyClassValue.ModOf(type);
		int d = dir < 0 || dir > 8 ? 6 : dir;
		int low, high;
		if (d < 7) { low = high = d; }
		else if (d == 8) { low = 0; high = 6; }
		else { low = 0; high = 5; }
		XyVerify.Row nxt = rows[pos + 1];
		bool any = false;
		long maxv = -1;
		for (int f = low; f <= high; f++)
		{
			int v = XyClassValue.Of(type, nxt.Balls[f], nxt.Year);
			if (v > 0 && v <= mog)
			{
				any = true;
				long times = z.F[v];
				if (times > maxv) maxv = times;
			}
		}
		if (!any) return false;
		top = maxv;
		return true;
	}
}

/// <summary>
/// 方案结果文本的解析：HuodeFaJieguoQianqiData(44607) + GetTextResultData(42527)。
/// 记录分隔行是「---------------[FALSnnnn]」（nnnn 是期次位置）；
/// 记录里的数据行形如「〖N次〗:01,02,(2码)」。
/// </summary>
internal static class XyFanResultText
{
	public sealed class Record
	{
		public int Pos;
		public XyZhu Zhu = new XyZhu();
	}

	public static List<Record> Parse(string text)
	{
		List<Record> list = new List<Record>();
		if (string.IsNullOrEmpty(text)) return list;

		List<string> cur = null;
		int curPos = 0;
		string[] lines = text.Replace("\r", "").Split('\n');
		foreach (string raw in lines)
		{
			string line = raw;
			int mark = line.IndexOf("[FALS", StringComparison.Ordinal);
			if (mark >= 0)
			{
				if (cur != null && cur.Count > 0)
				{
					Record r = new Record();
					r.Pos = curPos;
					r.Zhu = BuildZhu(cur);
					list.Add(r);
				}
				cur = new List<string>();
				curPos = 0;
				for (int i = mark + 5; i < line.Length && char.IsDigit(line[i]); i++)
					curPos = curPos * 10 + (line[i] - '0');
				continue;
			}
			if (cur == null) continue;
			int p1 = line.IndexOf('〖');
			int p2 = line.IndexOf("次〗", StringComparison.Ordinal);
			int p3 = p2 >= 0 ? line.IndexOf(':', p2) : -1;
			if (p1 >= 0 && p1 < 3 && p2 > p1 && p3 > p2) cur.Add(line);
		}
		if (cur != null && cur.Count > 0)
		{
			Record r = new Record();
			r.Pos = curPos;
			r.Zhu = BuildZhu(cur);
			list.Add(r);
		}
		return list;
	}

	/// <summary>GetTextResultData(42527)：把「〖N次〗:号码…」行累加成一期的次数数组（按号码=单特类）。</summary>
	private static XyZhu BuildZhu(List<string> dataLines)
	{
		XyZhu z = new XyZhu();
		bool any = false;
		foreach (string line in dataLines)
		{
			int p1 = line.IndexOf('〖');
			int p2 = line.IndexOf("次〗", StringComparison.Ordinal);
			int p3 = p2 >= 0 ? line.IndexOf(':', p2) : -1;
			if (p1 < 0 || p2 <= p1 || p3 <= p2) continue;
			int times;
			if (!int.TryParse(line.Substring(p1 + 1, p2 - p1 - 1).Trim(), out times) || times <= 0) continue;
			string data = line.Substring(p3 + 1);
			data = Regex.Replace(data, @"\([^)]*\)", "");
			foreach (System.Text.RegularExpressions.Match m in Regex.Matches(data, @"\d+"))
			{
				int n;
				if (!int.TryParse(m.Value, out n)) continue;
				if (n < 1 || n > 49) continue;
				z.F[n] += times;
				any = true;
			}
		}
		z.F[XyZhu.FieldType] = any ? 0 : -1;   // 只有号码时按单特类（源码：GetHaomaDataFromText 走 xiazhuTypeDA1[0]）
		return z;
	}
}

// ============================== 注册的 5 个功能 ==============================

/// <summary>方案计算 —— MakeFanganComputer 40333。</summary>
public sealed class XyFuncFanganCompute : IXyFunc
{
	public string Name { get { return "方案计算"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyFanganOps.Compute(ctx);
	}
}

/// <summary>自动方案计算 —— MakeXy7AutoFanganComputer 53777。</summary>
public sealed class XyFuncFanganAutoCompute : IXyFunc
{
	public string Name { get { return "自动方案计算"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyFanganOps.AutoCompute(ctx);
	}
}

/// <summary>目录连算 —— MuluFanganLianshuan 60931。</summary>
public sealed class XyFuncFanganDirSeries : IXyFunc
{
	public string Name { get { return "目录连算"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyFanganOps.DirSeries(ctx);
	}
}

/// <summary>方案结果提取 —— MakeFanganJieguoTiqu 48393。</summary>
public sealed class XyFuncFanganResultExtract : IXyFunc
{
	public string Name { get { return "方案结果提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyFanganOps.ResultExtract(ctx);
	}
}

/// <summary>送数据中心 —— MakeFanganJieguoToDataCenter 48639。</summary>
public sealed class XyFuncFanganToDataCenter : IXyFunc
{
	public string Name { get { return "送数据中心"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyFanganOps.ToDataCenter(ctx);
	}
}

/// <summary>窗口7 五个功能的实现主体。</summary>
internal static class XyFanganOps
{
	/// <summary>输入里找 .fan 路径（整行或带引号都认）。</summary>
	public static string FindFanPath(string text)
	{
		if (string.IsNullOrEmpty(text)) return null;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim().Trim('"', '\'', '　', ' ');
			if (line.Length == 0) continue;
			int p = line.IndexOf(".fan", StringComparison.OrdinalIgnoreCase);
			if (p < 0) continue;
			string path = line.Substring(0, p + 4).Trim().Trim('"', '\'', ' ');
			// 「方案：C:\…\x.fan」这种前缀，从盘符或「/」起截
			int drive = path.IndexOf(":\\", StringComparison.Ordinal);
			if (drive >= 1) path = path.Substring(drive - 1);
			return path;
		}
		return null;
	}

	/// <summary>输入里找目录（存在才算）。</summary>
	public static string FindDirectory(string text)
	{
		if (string.IsNullOrEmpty(text)) return null;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim().Trim('"', '\'', '　', ' ');
			if (line.Length == 0 || line.IndexOf(".fan", StringComparison.OrdinalIgnoreCase) >= 0) continue;
			if (!line.Contains(":\\") && !line.StartsWith("/")) continue;
			try
			{
				if (Directory.Exists(line)) return line;
			}
			catch (Exception)
			{
				// 路径非法就当没有
			}
		}
		return null;
	}

	/// <summary>
	/// 方案结果文本：输入框里直接贴文本，或者只写一个「方案结果」txt 的路径（读文件）。
	/// </summary>
	public static string ResultText(string input)
	{
		if (string.IsNullOrEmpty(input)) return "";
		string t = input.Trim();
		if (t.IndexOf('\n') < 0)
		{
			string p = XyGongshiIo.ResolvePath(t.Trim('"', '\'', ' '));
			try
			{
				if (p.Length > 0 && File.Exists(p)) return File.ReadAllText(p);
			}
			catch (Exception)
			{
			}
		}
		return input;
	}

	// ---------------------------------------------------------------- 方案计算

	public static string Compute(XyFuncContext ctx)
	{
		string r = ComputeInner(ctx);
		try
		{
			if (Environment.GetEnvironmentVariable("QFAPP_TRACE") == "1")
			{
				XyFanRun run = XyFanRun.Last;
				if (run != null && run.Trace != null && run.Trace.Count > 0)
				{
					System.Text.StringBuilder sb = new System.Text.StringBuilder();
					sb.Append("\r\n\r\n[每步耗时]\r\n");
					foreach (string t in run.Trace) sb.Append(t).Append("\r\n");
					r = (r ?? "") + sb.ToString();
				}
			}
		}
		catch
		{
		}
		return r;
	}

	public static string ComputeInner(XyFuncContext ctx)
	{
		if (ctx == null) return XyFuncStatus.Fail("方案计算：上下文为空。");
		StringBuilder sb = new StringBuilder();
		int totalTerms = ctx.Terms > 0 ? ctx.Terms : 10;
		int dir = XyW2Engine.NormDir(ctx.Dir);
		List<XyVerify.Row> rows = ctx.Rows;
		int end = (rows == null || rows.Count == 0) ? 0 : Math.Min(Math.Max(0, ctx.EndIndex), rows.Count - 1);

		string path = FindFanPath(ctx.Input);
		if (path == null)
		{
			// 原版：方案都在 XY\方案组 下；这里首次运行会把包内样本导进去
			XyDirs.Ensure();
			List<string> plans = XyDirs.ListPlans();
			string key = (ctx.ParamAText ?? "").Trim();
			if (key.Length > 0)
			{
				foreach (string p in plans)
				{
					if (Path.GetFileNameWithoutExtension(p).IndexOf(key, StringComparison.OrdinalIgnoreCase) >= 0)
					{
						path = p;
						break;
					}
				}
			}
			if (path == null && plans.Count == 1) path = plans[0];
			if (path == null)
			{
				sb.Append("方案目录：").Append(XyDirs.PlanDir).Append('\n');
				if (plans.Count == 0)
				{
					sb.Append("目录里还没有 .fan 方案文件：把方案文件放进这个目录，或在输入框第一行写完整路径。\n");
				}
				else
				{
					sb.Append("目录里有 ").Append(plans.Count).Append(" 个方案。在「参数A」里写方案名（可只写一部分）即可指定：\n");
					int show = Math.Min(plans.Count, 15);
					for (int i = 0; i < show; i++)
					{
						sb.Append("    ").Append(Path.GetFileNameWithoutExtension(plans[i])).Append('\n');
					}
					if (plans.Count > show) sb.Append("    …（共 ").Append(plans.Count).Append(" 个）\n");
				}
				return sb.ToString();
			}
		}
		XyFanScheme scheme = XyFanScheme.Load(path);

		// 基准期 + 往前查期数严格校验（防 2025-342 / 2026-342 这种同年期号串年份）：
		// 每次运行先算 need 并打一行 [base] 诊断到 stderr；范围不够就直接报「期次或范围设置无效」，
		// 绝不进计算。
		int needPeriods;
		string needSources;
		string rangeError = XyRangeGuard.Check(scheme, rows, end, totalTerms, out needPeriods, out needSources);
		XyRangeGuard.WriteDiag(rows, end, needPeriods);
		if (rangeError != null) return rangeError;

		XyFanRun run = new XyFanRun();
		XyFanRun.Last = run;
		run.Deadline = System.Diagnostics.Stopwatch.StartNew();
		// 每期预算：默认 180 秒（界面另有「停止」）。重方案（数字循环 × 数字循环，
		// 例如幸运同位 q00111 是 56×21=1176 次搜索/期）在慢机器上会撞这个上限，
		// 需要时用环境变量 QFAPP_FAN_TIMEOUT_MS 放大（自检台/桌面排障用）。
		try
		{
			string tmo = Environment.GetEnvironmentVariable("QFAPP_FAN_TIMEOUT_MS");
			int ms;
			if (!string.IsNullOrEmpty(tmo) && int.TryParse(tmo, out ms) && ms >= 1000) run.TimeoutMs = ms;
		}
		catch
		{
		}
		run.Rows = rows;
		run.EndIndex = end;
		run.Dir = dir;
		run.Terms = totalTerms;
		// 方案运算**不使用** ctx.ClassIdx：属性类只从方案窗口设置 + 「设置公式属性」步骤取
		// （XyFanStepExec.ClassOf）。ctx.ClassIdx 是单窗口「公式查询」页的界面下拉值，
		// 以前在这里抄给 run 当「外部默认」，方案没写类时会被它覆盖 → 12 肖算成 49 码。
		run.Scheme = scheme;
		run.PlanClass = XyFanStepExec.DeclaredClass(scheme);
		// 回归自检（--difftest）只算不写：绝不去改逍遥的 XY\方案结果（对拍用的参照文件）。
		run.SaveResults = !ctx.NoResultSave;

		int start = end - totalTerms + 1;
		if (start < 1) start = 1;

		// 源码：统计出特率（nCiShuTotal / nCiShuZero / nMaxFenXi / nMinFenXi）
		int ciShuTotal = 0, ciShuZero = 0;
		long maxFenXi = -1, minFenXi = -1;
		string begin = "", last = "";
		StringBuilder mid = new StringBuilder();
		StringBuilder gaps = new StringBuilder();
		StringBuilder notes = new StringBuilder();
		int okPeriods = 0;         // 跑完并且有可提取输出
		int emptyPeriods = 0;      // 跑完、但没有可提取输出（不提取数据 / 结果为空）——不算失败
		int failPeriods = 0;       // 真失败：计算出错 / 抛异常 / 方案结果写盘失败
		List<string> periodBlocks = new List<string>();   // 每期的输出块，最后按「目标期在前」倒序贴出

		XyProgress.Begin();
		// 计算区：这期间任何代码试图写 .fan 都会被 FanGuard 拦下（方案文件只读，用户没改就不该变）
		using (FanGuard.EnterCompute(Path.GetFileNameWithoutExtension(path)))
		try
		{
		for (int pos = start; pos <= end && pos < (rows == null ? 0 : rows.Count); pos++)
		{
			run.Gaps.Clear();
			StringBuilder pblk = new StringBuilder();          // 这一期的输出块（最后统一倒序贴）
			string cur = PredictPeriodText(rows, pos);
			// 源码 FanganComputer 的文本：方案名 + 期次 + 结果
			pblk.Append("方案： ").Append(Path.GetFileNameWithoutExtension(path)).Append(' ').Append(cur).Append(' ');
			XyZhu z = null;
			bool threw = false;
			try
			{
				z = run.Run(pos, dir);
			}
			catch (OperationCanceledException)
			{
				throw;   // 「停止」按钮：整次计算照旧中断
			}
			catch (Exception ex)
			{
				threw = true;
				failPeriods++;
				pblk.Append("计算结果出错!\n    ").Append(ex.Message).Append('\n');
				gaps.Append("第 ").Append(cur).Append(" 期计算抛异常：").Append(ex.Message).Append('\n');
			}
			CollectGaps(gaps, run.Gaps);
			for (int i = 0; i < run.Notes.Count; i++)
			{
				if (notes.ToString().IndexOf(run.Notes[i], StringComparison.Ordinal) < 0)
					notes.Append(run.Notes[i]).Append('\n');
			}
			if (threw)
			{
				pblk.Append('\n');
				periodBlocks.Add(pblk.ToString());
				continue;
			}
			if (z == null)
			{
				failPeriods++;
				pblk.Append("计算结果出错!\n");
				for (int i = 0; i < run.Gaps.Count; i++) pblk.Append("    ").Append(run.Gaps[i]).Append('\n');
				pblk.Append('\n');
				periodBlocks.Add(pblk.ToString());
				continue;
			}
			if (z.F[XyZhu.FieldType] < 0)
			{
				// 用户要求：没有可提取输出时和逍遥一样只显示「无提取」，不报错、不带下面长提示
				emptyPeriods++;
				pblk.Append("无提取").Append('\n');
				pblk.Append('\n');
				periodBlocks.Add(pblk.ToString());
				continue;
			}
			int type = (int)z.F[XyZhu.FieldType];
			pblk.Append(XyClassValue.NameOf(type)).Append(' ').Append(XyW2Engine.DirName((int)z.F[XyZhu.FieldDir]))
			  .Append(" 计算结果\n");
			pblk.Append(XyFanTiqu.ShowTongji(z, rows, pos, true, false)).Append('\n');

			// 写「方案结果」（BaocunFanganResult 48393），方案后期处理类靠它取前 N 期
			bool saveFail = false;
			string saveErr = "";
			if (run.SaveResults)
			{
				StringBuilder sblk = new StringBuilder();
				sblk.Append("方案： ").Append(Path.GetFileNameWithoutExtension(path)).Append(' ').Append(cur).Append('\n');
				sblk.Append(XyFanTiqu.ShowTongji(z, rows, pos, true, false));
				try
				{
					XyFanResult.Save(path, pos, sblk.ToString());
				}
				catch (Exception ex)
				{
					saveFail = true;
					saveErr = ex.Message;
					pblk.Append("方案结果写盘失败：").Append(saveErr).Append('\n');
					gaps.Append("第 ").Append(cur).Append(" 期方案结果写盘失败：").Append(saveErr).Append('\n');
				}
			}

			long top;
			if (XyFanTiqu.ChumaPos(z, rows, pos, dir, out top))
			{
				ciShuTotal++;
				if (top == 0) ciShuZero++;
				mid.Append(cur).Append(" - 开在( ").Append(top).Append("次 )\n");
				if (maxFenXi < 0) { maxFenXi = minFenXi = top; begin = cur; }
				else if (top < minFenXi) minFenXi = top;
				if (top > maxFenXi) maxFenXi = top;
				last = cur;
			}
			if (saveFail) failPeriods++;
			else okPeriods++;
			periodBlocks.Add(pblk.ToString());
		}
		}
		finally
		{
			// 中断会从 run.Run 里抛 OperationCanceledException 直接跳出循环：
			// End 必须放 finally，否则 depth 永远 >0，下一次 Begin 清不掉计数
			XyProgress.End();
		}

		// 每期结果按**时间升序**贴出：老的在上、最新一期在最下面（用户要求）。
		// 计算顺序本来就是升序，这里直接按收集顺序输出即可；「方案结果」写盘与后期处理的
		// 先后依赖不受影响（它们用的是 periodBlocks 之前的 resultSave）。
		for (int i = 0; i < periodBlocks.Count; i++) sb.Append(periodBlocks[i]);

		sb.Append('\n');
		if (maxFenXi >= 0)
		{
			sb.Append(begin).Append(" -- ").Append(last).Append("的综合分析结果如下:\n");
			sb.Append(mid);
			sb.Append("最多出在 ").Append(maxFenXi).Append(" 次\n");
			sb.Append("最少出在 ").Append(minFenXi).Append(" 次\n");
			if (ciShuTotal > 0)
			{
				double p = 100.0 * (ciShuTotal - ciShuZero) / ciShuTotal;
				sb.Append("前 ").Append(ciShuTotal).Append("期, 共有 ").Append(ciShuZero)
				  .Append("期开出0次, 出特率为:").Append(p.ToString("0.00")).Append("%\n");
			}
		}
		// 用户要求：结果区不显示「本期范围内成功计算 N 期，失败 M 期。」和「方案结果：/路径」这两行；
		// 失败时仍保留失败原因说明（不显示路径；结果文件照常写入）。
		// 用户要求：不要下面那一长串提示（失败汇总/执行失败步骤）；每期出错原因已在上面每期块里简短写出

		// 「执行说明」这类过程提示默认不显示（用户要求：界面只留结果和失败原因）；
		// 排查时设 QFAPP_DIAG=1 才输出。
		if (notes.Length > 0 && Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
		{
			sb.Append("\n执行说明：\n");
			sb.Append(notes);
		}

		// 把这次运行的现场写进 XY\运行日志.txt（界面不显示）：数据期数、基准/目标期、
		// 参数个数、每步的公式条数、失败原因。用户把这个文件发回来就能定位，不用再猜。
		try
		{
			System.Text.StringBuilder log = new System.Text.StringBuilder();
			log.Append("\r\n==================== ").Append(DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")).Append(" ====================\r\n");
			log.Append("方案：").Append(path).Append("\r\n");
			log.Append("数据行数：").Append(rows == null ? 0 : rows.Count).Append("  基准行：").Append(start).Append("  目标行：").Append(end).Append("  方向：").Append(dir).Append("\r\n");
			log.Append("参数池：").Append(PlanParamNote()).Append("\r\n");
			log.Append("---- 结果全文 ----\r\n").Append(sb.ToString()).Append("\r\n");
			log.Append("---- 执行说明（全部）----\r\n").Append(notes.ToString()).Append("\r\n");
			log.Append("---- 失败步骤 ----\r\n").Append(gaps.ToString()).Append("\r\n");
			string logDir = Environment.GetEnvironmentVariable("QFAPP_LOG_DIR");
			if (string.IsNullOrEmpty(logDir)) logDir = XyDirs.ConfigDir;
			string logPath = System.IO.Path.Combine(logDir ?? "", "运行日志.txt");
			try { string ld = System.IO.Path.GetDirectoryName(logPath); if (!string.IsNullOrEmpty(ld) && !System.IO.Directory.Exists(ld)) System.IO.Directory.CreateDirectory(ld); } catch { }
			System.IO.File.AppendAllText(logPath, log.ToString(), System.Text.Encoding.UTF8);
		}
		catch
		{
		}
		return sb.ToString();
	}

	/// <summary>参数池一句话（来源 + 个数），写日志用。</summary>
	private static string PlanParamNote()
	{
		try
		{
			QFApp.Services.ParamCsx.Pick p = QFApp.Services.ParamCsx.LastPick;
			if (p == null) return "（未取到）";
			return p.Label + "  " + p.Ids.Length + " 个";
		}
		catch
		{
			return "（读取失败）";
		}
	}

	/// <summary>
	/// 方案输出里标的期次：电脑端标的是**被预测的那一期**——用 P 期的数据算，就标 P+1 期
	/// （最新一期时标下一期的期号，即使还没开奖）。
	/// 期数口径（2026-12-10 统一）：块头期号 = 目标期 = 基准 + 1，[FALS] 号 = 同一期的位置
	/// （= 基准行 + 1，见 XyFal），两者永远同一期。
	/// </summary>
	private static string PredictPeriodText(List<XyVerify.Row> rows, int pos)
	{
		if (rows == null || pos < 0 || pos >= rows.Count) return "";
		if (pos + 1 < rows.Count) return XyW2Engine.PeriodText(rows[pos + 1]);
		XyVerify.Row r = rows[pos];
		return r.Year + "年第" + (r.Period + 1).ToString("000") + "期";
	}

	/// <summary>把本期的失败原因汇总去重（跨期只留一条）。</summary>
	private static void CollectGaps(StringBuilder gaps, List<string> list)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (gaps.ToString().IndexOf(list[i], StringComparison.Ordinal) < 0)
				gaps.Append(list[i]).Append('\n');
		}
	}

	// ------------------------------------------------------------ 自动方案计算

	public static string AutoCompute(XyFuncContext ctx)
	{
		if (ctx == null) return XyFuncStatus.Fail("自动方案计算：上下文为空。");
		StringBuilder sb = new StringBuilder();
		sb.Append("自动方案计算（MakeXy7AutoFanganComputer）\n");

		string path = FindFanPath(ctx.Input);
		if (path == null)
		{
			sb.Append("输入框第一行要给出母方案 .fan 的完整路径（原版用当前打开的方案）。\n");
			return sb.ToString();
		}
		XyFanScheme parent = XyFanScheme.Load(path);
		if (parent.Root == null)
		{
			sb.Append("母方案读取失败：").Append(parent.Error).Append('\n');
			return sb.ToString();
		}

		// 源码：在步骤里找 [公式查询类.查询窗口设置] 步骤，取它的 m_iPosXySetValue
		int setIndex = -1;
		foreach (XyFanStep s in parent.Flat)
		{
			if (s.Window == 1 && s.WorkType == 1 && s.PosXySetValue > 0
				&& s.PosXySetValue < parent.SetValues.Count)
			{
				setIndex = s.PosXySetValue;
				break;
			}
		}
		if (setIndex < 0)
		{
			sb.Append("没找到[公式查询类.查询窗口设置]步骤（源码同一判断），无法自动生成。\n");
			return sb.ToString();
		}
		sb.Append("母方案：").Append(path).Append("，设置值 #").Append(setIndex).Append('\n');

		// 属性：模 10 / 模 12 且不带干支变化（源码 m_nTotal==10||12 && m_nGanzhi<1）
		List<int> attrs = new List<int>();
		for (int i = 0; i < XyClassTables.Count; i++)
		{
			int mod = XyClassValue.ModOf(i);
			if ((mod == 10 || mod == 12) && XyClassTables.Ganzhi[i] < 1) attrs.Add(i);
		}
		if (attrs.Count == 0)
		{
			sb.Append("没有可循环的属性类。\n");
			return sb.ToString();
		}

		string baseDir;
		try
		{
			baseDir = Path.Combine(Path.GetDirectoryName(path) ?? "", "自动生成");
		}
		catch (Exception ex)
		{
			sb.Append("路径无效：").Append(ex.Message).Append('\n');
			return sb.ToString();
		}

		int totalDir = 0, totalFa = 0;
		StringBuilder detail = new StringBuilder();
		try
		{
			Directory.CreateDirectory(baseDir);
			for (int k = 0; k < attrs.Count; k++)
			{
				int cls = attrs[k];
				int mod = XyClassValue.ModOf(cls);
				string sub = Path.Combine(baseDir, (k + 1).ToString("000") + XyClassValue.NameOf(cls));
				Directory.CreateDirectory(sub);
				totalDir++;
				int bianhao = 1;
				for (int items = 4; items < 7; items++)
				{
					for (int lian = 3; lian < 29; lian++)
					{
						// 源码逐个设置 xiazhu 字段后再 SaveFile
						parent.PatchSetValue(setIndex, XyZhu.FieldClass, cls);
						parent.PatchSetValue(setIndex, XyZhu.FieldDir, mod == 10 ? 3 : 4);
						parent.PatchSetValue(setIndex, XyZhu.FieldRight, mod == 10 ? 3 : 4);
						parent.PatchSetValue(setIndex, XyZhu.FieldItems, items);
						parent.PatchSetValue(setIndex, XyZhu.FieldLian, lian);
						string name = Path.Combine(sub,
							bianhao.ToString("000") + items + "项" + lian + "对.fan");
						File.WriteAllBytes(name, parent.Data);
						totalFa++;
						if (totalFa <= 6) detail.Append("    ").Append(name).Append('\n');
						bianhao++;
					}
				}
			}
		}
		catch (Exception ex)
		{
			sb.Append("写文件失败：").Append(ex.GetType().Name).Append(' ').Append(ex.Message).Append('\n');
			sb.Append("已生成目录 ").Append(totalDir).Append(" 个、方案 ").Append(totalFa).Append(" 个。\n");
			return sb.ToString();
		}

		sb.Append("生成位置：").Append(baseDir).Append('\n');
		sb.Append("属性循环：").Append(attrs.Count).Append(" 个（模10/模12 且不带干支变化）\n");
		sb.Append("项数循环：4~6 项 × 连对循环：3~28 对 = 78 个/属性\n");
		sb.Append("样例：\n").Append(detail);
		sb.Append("共生成了").Append(totalDir).Append("个目录,").Append(totalFa).Append("个方案.\n");
		sb.Append("（文件名里的「N项」用数字代替源码 m_anXiangshu 的项数简称，其余内容与母方案一致，只改了窗口设置值。）\n");
		return sb.ToString();
	}

	// ---------------------------------------------------------------- 目录连算

	/// <summary>
	/// 目录连算 —— MuluFanganLianshuan(BaseData.cpp:60931)，逐句照源码：
	///   60970 每期：strCur = GetFmNianQiText(nQici)（**不带「第」**，例「2026年344期」）
	///   60975 [35]=1 时才写「开始进行[期次]的方案连算:」
	///   60984 逐方案：ZhuangzaiFangan → FanganComputer
	///   61007 FanganComputer 内部（FanganXy.cpp:1206-1218）把本方案本期写进
	///         方案结果\&lt;相对名&gt;.txt（BaocunFanganResult）
	///   61010 本期无效 → 写「[名]方案无效」、longDA1FaYouxiao=0，后续期不再算
	///   61019 有效计数 +1；61021 有属性类才算「能提取」；61025 TiquTiaojianData
	///   61041 本期汇总：期次[目录]目录方案连算,共有N个方案,M个有效,K个能提取,提取结果:
	///   61047 有类：属性名,方向方向:\r\n+统计；61055 否则「无提取」
	///   61058/61069 写 方案连算\&lt;目录&gt;.txt / 目录连算.txt
	///
	/// 提取方式 0（= 参数 [10] 为 0）就是**不提取**：能提取数计 0，汇总输出「无提取」。
	/// 目录只认调用方传进来的那个，不再回落 方案组 根；没传就报错。
	/// </summary>
	public static string DirSeries(XyFuncContext ctx)
	{
		PlanMoreFuncs.LastLianshuan = null;
		PlanMoreFuncs.LastLianshuanError = "";
		if (ctx == null)
		{
			PlanMoreFuncs.LastLianshuanError = "目录连算：上下文为空。";
			return XyFuncStatus.Fail("[目录连算] 失败：" + PlanMoreFuncs.LastLianshuanError);
		}

		int totalTerms = ctx.Terms > 0 ? ctx.Terms : 10;
		int dir = XyW2Engine.NormDir(ctx.Dir);
		List<XyVerify.Row> rows = ctx.Rows;
		int end = (rows == null || rows.Count == 0) ? 0 : Math.Min(Math.Max(0, ctx.EndIndex), rows.Count - 1);

		// 目录来源：调用方（桌面版 = 左侧选中）传进来的那个；没传就报错，绝不静默回落。
		string folder = FindDirectory(ctx.Input);
		if (folder == null || !Directory.Exists(folder))
		{
			PlanMoreFuncs.LastLianshuanError = "没有传入有效的方案目录（原版用当前方案目录 / 桌面版跟随左侧选中）："
				+ (string.IsNullOrEmpty(ctx.Input) ? "（输入为空）" : ctx.Input);
			return XyFuncStatus.Fail("[目录连算] 失败：" + PlanMoreFuncs.LastLianshuanError);
		}
		List<string> files = new List<string>();
		CollectFanganNames(folder, files);
		if (files.Count == 0)
		{
			PlanMoreFuncs.LastLianshuanError = "这个目录里没有方案文件：" + folder;
			return XyFuncStatus.Fail("[目录连算] 失败：" + PlanMoreFuncs.LastLianshuanError);
		}
		if (rows == null || rows.Count == 0)
		{
			PlanMoreFuncs.LastLianshuanError = "没有开奖数据。";
			return XyFuncStatus.Fail("[目录连算] 失败：" + PlanMoreFuncs.LastLianshuanError);
		}

		// TiquModeSelectLianshuan 40923：m_anXy7Second[10] = 0 → stepoffangan 全 0 = 不提取。
		XyFanStep tiquStep = new XyFanStep();
		tiquStep.ResultMake = (ctx.ParamA >= 1 && ctx.ParamA <= 13) ? ctx.ParamA : 0;
		tiquStep.QuZhuiduo = ctx.ParamB > 0 ? 1 : 0;
		tiquStep.QuZhuiduoWeishu = 1;
		tiquStep.QuZhuishao = 0;
		tiquStep.QuZhongjian = 0;
		bool showDetail = ctx.Detail == 1;

		string dirRel = PlanMoreFuncs.DirRelName(folder);
		int start = end - totalTerms + 1;
		if (start < 1) start = 1;

		// 源码 longDA1FaYouxiao：某方案某期无效后，后续期直接跳过、不再重算。
		bool[] valid = new bool[files.Count];
		for (int i = 0; i < valid.Length; i++) valid[i] = true;

		StringBuilder full = new StringBuilder();
		List<KeyValuePair<int, string>> blocks = new List<KeyValuePair<int, string>>();
		// 综合分析（同方案计算末尾）：每期实际开在哪个次数组、最多/最少、0次期数/出特率
		StringBuilder mid = new StringBuilder();
		long maxFenXi = -1, minFenXi = -1;
		string beginQi = "", lastQi = "";
		int ciShuTotal = 0, ciShuZero = 0;

		for (int pos = start; pos <= end && pos < rows.Count; pos++)
		{
			XyProgress.Checkpoint();
			string cur = XyFal.TargetQi(rows, pos);      // 源码 GetFmNianQiText：2026年344期
			StringBuilder detail = new StringBuilder();
			if (showDetail) detail.Append("开始进行[").Append(cur).Append("]的方案连算:\r\n");

			int fanganCount = 0, tiquCount = 0;
			XyZhu parent = XyFanText.Empty();
			parent.F[XyZhu.FieldDir] = dir;
			parent.F[XyZhu.FieldPos] = pos;

			for (int i = 0; i < files.Count; i++)
			{
				if (!valid[i]) continue;                 // 源码 60990：无效方案后续期不再进
				XyProgress.Checkpoint();
				string file = files[i];
				string rel = PlanMoreFuncs.RelName(file);
				XyFanScheme scheme = null;
				try
				{
					scheme = XyFanScheme.Load(file);
				}
				catch (Exception)
				{
					scheme = null;
				}
				XyZhu z = null;
				if (scheme != null && scheme.Root != null && scheme.Flat.Count > 0)
				{
					try
					{
						XyFanRun run = new XyFanRun();
						XyFanRun.Last = run;
						run.Rows = rows;
						run.Dir = dir;
						run.Terms = totalTerms;
						run.Scheme = scheme;
						z = run.Run(pos, dir);
					}
					catch (OperationCanceledException)
					{
						throw;
					}
					catch (Exception)
					{
						z = null;
					}
				}
				if (z == null)
				{
					// 源码 61012：方案无效 —— 只进 目录连算.txt 明细，不进汇总块。
					string bad = "[" + rel + "]方案无效\r\n";
					if (showDetail) detail.Append(bad);
					valid[i] = false;
					continue;
				}
				fanganCount++;
				// 源码 FanganXy.cpp:1206-1218：本方案本期整块写进 方案结果\相对名.txt。
				string block = SchemeResultText(scheme, file, rel, cur, z, rows, pos, dir);
				try
				{
					PlanMoreFuncs.SaveResultBlock(file, pos, block);
				}
				catch (Exception)
				{
				}
				if (showDetail) detail.Append(block);
				// 源码 61021：只有结果带属性类才 +1；提取方式 0 时一个都不提取。
				if (tiquStep.ResultMake > 0 && z.F[XyZhu.FieldType] >= 0)
				{
					XyZhu t = null;
					try
					{
						t = XyFanTiqu.Tiqu(z, tiquStep);
					}
					catch (Exception)
					{
						t = null;
					}
					if (t != null && t.F[XyZhu.FieldType] >= 0)
					{
						tiquCount++;
						int year = rows[pos].Year;
						XyFanRun.MergeShangchuan(parent, t, year);
					}
				}
			}

			// 本期汇总（源码 61041-61056）
			StringBuilder blockSb = new StringBuilder();
			blockSb.Append(cur).Append('[').Append(dirRel).Append("]目录方案连算,共有")
				.Append(files.Count).Append("个方案,").Append(fanganCount).Append("个有效,")
				.Append(tiquCount).Append("个能提取,提取结果:\r\n");
			int pt = (int)parent.F[XyZhu.FieldType];
			if (XyFanText.ValidClass(pt))
			{
				parent.F[XyZhu.FieldDir] = dir;
				parent.F[XyZhu.FieldPos] = pos;
				blockSb.Append(XyClassValue.NameOf(pt)).Append(',').Append(XyW2Engine.DirName(dir))
					.Append("方向:\r\n");
				blockSb.Append(Crlf(XyFanTiqu.ShowTongji(parent, rows, pos, true, false))).Append("\r\n");
			}
			else
			{
				blockSb.Append("无提取\r\n\r\n");
			}
			string summary = blockSb.ToString();
			full.Append(detail).Append(summary);
			blocks.Add(new KeyValuePair<int, string>(XyFal.OfBase(pos), summary));

			// 本期已开出：看实际开出的值在本期次数统计里落在哪一组（开在 N 次）
			long top;
			string curB = XyFal.TargetQiB(rows, pos);
			if (XyFanTiqu.ChumaPos(parent, rows, pos, dir, out top))
			{
				ciShuTotal++;
				if (top == 0) ciShuZero++;
				mid.Append(curB).Append(" - 开在( ").Append(top).Append("次 )\r\n");
				if (maxFenXi < 0) { maxFenXi = minFenXi = top; beginQi = curB; }
				else if (top < minFenXi) minFenXi = top;
				if (top > maxFenXi) maxFenXi = top;
				lastQi = curB;
			}
		}

		// 末尾附「综合分析结果」，让用户看到历史每期实际开在哪个次数位置
		if (maxFenXi >= 0)
		{
			full.Append("\r\n").Append(beginQi).Append(" -- ").Append(lastQi).Append("的综合分析结果如下:\r\n");
			full.Append(mid);
			full.Append("最多出在 ").Append(maxFenXi).Append(" 次\r\n");
			full.Append("最少出在 ").Append(minFenXi).Append(" 次\r\n");
			if (ciShuTotal > 0)
			{
				double p = 100.0 * (ciShuTotal - ciShuZero) / ciShuTotal;
				full.Append("前 ").Append(ciShuTotal).Append("期, 共有 ").Append(ciShuZero)
					.Append("期开出0次, 出特率为:").Append(p.ToString("0.00")).Append("%\r\n");
			}
		}

		PlanMoreFuncs.LianshuanOutput outp = new PlanMoreFuncs.LianshuanOutput();
		outp.DirRel = dirRel;
		outp.Text = full.ToString();
		outp.Root = PlanMoreFuncs.ResultRoot;
		outp.Blocks.AddRange(blocks);
		PlanMoreFuncs.LastLianshuan = outp;
		return outp.Text;
	}

	/// <summary>把统计文本统一成 CRLF（ShowTongji 用 \n；逍遥全程 CRLF）。</summary>
	private static string Crlf(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		return s.Replace("\r\n", "\n").Replace("\r", "\n").Replace("\n", "\r\n");
	}

	/// <summary>
	/// ShoujiFanganNameAll 43162 的等价物：先本目录 *.fan（按相对名排序），再子目录（按目录名排序）递归。
	/// 顺序和源码一致，方案明细 / 方案结果的出现次序才不会随文件系统返回顺序变。
	/// </summary>
	private static void CollectFanganNames(string dir, List<string> list)
	{
		if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
		List<string> fans = new List<string>();
		try
		{
			fans.AddRange(Directory.GetFiles(dir, "*.fan", SearchOption.TopDirectoryOnly));
		}
		catch (Exception)
		{
		}
		fans.Sort(delegate(string a, string b)
		{
			return string.Compare(PlanMoreFuncs.RelName(a), PlanMoreFuncs.RelName(b), StringComparison.OrdinalIgnoreCase);
		});
		list.AddRange(fans);
		List<string> subs = new List<string>();
		try
		{
			subs.AddRange(Directory.GetDirectories(dir));
		}
		catch (Exception)
		{
		}
		subs.Sort(StringComparer.OrdinalIgnoreCase);
		for (int i = 0; i < subs.Count; i++) CollectFanganNames(subs[i], list);
	}

	/// <summary>
	/// 源码 CFanganXy::FanganComputer 1162 里那句结果文本（写完就进 方案结果\相对名.txt）：
	///   「方案: &lt;名称&gt; &lt;期次&gt; 」+ 计算结果 / 计算完毕(不提取数据) / 无提取
	/// 有结果时：&lt;属性名&gt; &lt;方向&gt;方向 计算结果\r\n + 〖N次〗分布 + 空行。
	/// </summary>
	private static string SchemeResultText(XyFanScheme scheme, string file, string rel, string cur,
		XyZhu z, List<XyVerify.Row> rows, int pos, int dir)
	{
		string name;
		try
		{
			name = Path.GetFileNameWithoutExtension(file).ToLowerInvariant();
		}
		catch (Exception)
		{
			name = rel;
		}
		StringBuilder t = new StringBuilder();
		t.Append("方案: ").Append(name).Append(' ').Append(cur).Append(' ');
		if (z == null || z.F[XyZhu.FieldType] < 0)
		{
			int rootMake = (scheme != null && scheme.Root != null) ? scheme.Root.ResultMake : 0;
			t.Append(rootMake < 1 ? "计算完毕(不提取数据)" : "无提取").Append("\r\n\r\n");
			return t.ToString();
		}
		int type = (int)z.F[XyZhu.FieldType];
		t.Append(XyClassValue.NameOf(type)).Append(' ').Append(XyW2Engine.DirName(dir))
			.Append("方向 计算结果\r\n");
		t.Append(Crlf(XyFanTiqu.ShowTongji(z, rows, pos, true, false))).Append("\r\n");
		return t.ToString();
	}

	// ------------------------------------------------------------ 方案结果提取

	public static string ResultExtract(XyFuncContext ctx)
	{
		if (ctx == null) return XyFuncStatus.Fail("方案结果提取：上下文为空。");
		StringBuilder sb = new StringBuilder();
		sb.Append("方案结果提取（MakeFanganJieguoTiqu + TiquTiaojianData）\n");

		List<XyFanResultText.Record> records = XyFanResultText.Parse(ResultText(ctx.Input));
		if (records.Count == 0)
		{
			sb.Append("输入里没有方案结果记录。\n");
			sb.Append("格式：---------------[FALS0323] 开头，下面跟「〖N次〗:01,02,(2码)」数据行。\n");
			return sb.ToString();
		}

		int mode = (ctx.ParamA >= 1 && ctx.ParamA <= 13) ? ctx.ParamA : 1;
		XyFanStep step = new XyFanStep();
		step.ResultMake = mode;
		step.QuZhuiduo = 0;
		step.QuZhuishao = 0;
		step.QuZhongjian = 0;
		step.QuZhuiduoWeishu = 1;
		step.QuZhuishaoWeishu = 1;

		int dir = XyW2Engine.NormDir(ctx.Dir);
		sb.Append("提取方式：").Append(XyFanNames.ResultMakeName(mode)).Append("，")
		  .Append(XyW2Engine.DirName(dir)).Append("方向\n");
		sb.Append("识别到记录 ").Append(records.Count).Append(" 条\n\n");

		XyZhu sum = new XyZhu();
		int ok = 0;
		foreach (XyFanResultText.Record r in records)
		{
			XyZhu src = r.Zhu;
			if (src == null || src.F[XyZhu.FieldType] < 0) continue;
			src.F[XyZhu.FieldDir] = dir;
			src.F[XyZhu.FieldPos] = r.Pos;
			XyZhu outZhu = XyFanTiqu.Tiqu(src, step);
			if (outZhu == null || outZhu.F[XyZhu.FieldType] < 0) continue;
			ok++;
			int type = (int)outZhu.F[XyZhu.FieldType];
			int mod = XyClassValue.ModOf(type);
			StringBuilder vals = new StringBuilder();
			int cnt = 0;
			for (int i = 1; i <= mod && i < 55; i++)
			{
				if (outZhu.F[i] == 0) continue;
				cnt++;
				if (cnt <= 12) vals.Append(XyW2Engine.ValueText(type, i, DateTime.Now.Year)).Append(',');
				sum.F[i]++;
			}
			if (cnt > 12) vals.Append("…");
			sb.Append("期次位置 ").Append(r.Pos.ToString("0000")).Append("：提取 ").Append(cnt).Append(" 项 ");
			sb.Append(vals).Append('\n');
		}
		sb.Append('\n');
		sb.Append("有效记录 ").Append(ok).Append(" 条，合计 ").Append(records.Count).Append(" 条\n");
		if (sum.F[XyZhu.FieldType] < 0 && ok > 0) sum.F[XyZhu.FieldType] = 0;
		if (ok > 0)
		{
			sb.Append("\n各位置被提取到的期数：\n");
			int type = 0;
			int mod = XyClassValue.ModOf(type);
			for (int i = 1; i <= mod; i++)
			{
				if (sum.F[i] == 0) continue;
				sb.Append(XyW2Engine.ValueText(type, i, DateTime.Now.Year)).Append(' ').Append(sum.F[i]).Append(" 期\n");
			}
		}
		return sb.ToString();
	}

	// -------------------------------------------------------------- 送数据中心

	public static string ToDataCenter(XyFuncContext ctx)
	{
		if (ctx == null) return XyFuncStatus.Fail("送数据中心：上下文为空。");
		StringBuilder sb = new StringBuilder();
		sb.Append("送数据中心（MakeFanganJieguoToDataCenter）\n");

		List<XyFanResultText.Record> records = XyFanResultText.Parse(ResultText(ctx.Input));
		if (records.Count == 0)
		{
			sb.Append("输入里没有方案结果记录。\n");
			return sb.ToString();
		}
		int dir = XyW2Engine.NormDir(ctx.Dir);
		sb.Append("方向：").Append(XyW2Engine.DirName(dir)).Append("，记录 ").Append(records.Count).Append(" 条\n\n");

		// 真正送进数据中心（SendDataCeterDuoqi 58191：先清空再整表）
		XyDataCenter dc = XyDataCenter.Global;
		dc.AttachDrawRows(ctx.Rows);
		List<XyDcPeriod> list = new List<XyDcPeriod>();
		foreach (XyFanResultText.Record r in records)
		{
			if (r.Zhu == null || r.Zhu.F[XyZhu.FieldType] < 0) continue;
			list.Add(XyDcPeriod.FromZhu(r.Zhu, r.Pos, dir, "", ctx.Rows));
		}
		int sent = dc.SendDuoqi(list);
		sb.Append("送进数据中心的记录 ").Append(sent).Append(" 条。\n\n");
		sb.Append(dc.Summary());
		sb.Append(dc.Show());
		return sb.ToString();
	}
}