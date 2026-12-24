using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace QFApp.Services;

// ============================================================================
// .xyk 参数编号空间的映射层：桌面版 g_nXyCanshuTotal ←→ 本工程 MxyEngine.Names
//
// ——— 1. 桌面版编号规则（源码依据，必须照抄） ———
//   ChuliCanshu（BaseData.cpp 59766~59848）：
//       nMaxRow      = LoadXyCanshuRecord2(%sXy\自定参数.ca5)     22585
//                      失败回落 LoadXyCanshuRecord(%sXy\自定参数.rec) 22526
//       nMaxCanshu   = nMaxRow + 11;            // 11 个基础参数类型（59787）
//       nMaxWeizhiname = nMaxRow * 7 + 81;      // ★ 每个自定参数占 7 个位置（59788）
//       g_nXyCanshuTotal = nMaxWeizhiname;      // 59788 / 59848
//   装载循环（59830~59847）逐条把 m_c12NameWeizhi[0..6] 填进 m_XyElementNameDA1，
//   nWeizhiname 从 81 起、每条 +7。所以：
//       ★ 第 i 条自定参数（i 从 0 起，按 .ca5/.rec 的装载顺序）占
//          81 + 7*i + 0 … 81 + 7*i + 6
//         位置 0..5 = 一~六（6 个平码），位置 6 = 特。
//   前 81 个是 pyindex81（59792~59805：平码一…期数合），顺序与 MxyEngine.Names[0..80] 相同
//   （MxyEngine 的注释也写明「下标就是原版编号」），所以 0..80 两侧是恒等映射。
//   「每类占 7 个位置」不是猜的：59788 的 nMaxRow * 7 + 81 就是结论；每类一个的写法会是
//   nMaxRow + 81，源码不是那样。
//   记录结构（BaseData.h 310 XYCANSHU_RECORD2 / 297 XYCANSHU_RECORD30）：
//       XYCANSHU_RECORD2  = 4 + 28 + 600 + 7*12 + 4 = 720 字节（.ca5，LoadXyCanshuRecord2 22600 用它算条数）
//       XYCANSHU_RECORD30 = 4 + 7*12 + 120 + 60 + 4 = 272 字节（.rec，LoadXyCanshuRecord 22542）
//   ★ 注意装载过滤：.ca5 只收 1 < m_nCanshuMo < 50（22607），.rec 只收 0 < m_cTotal < 27（22550），
//     被丢掉的记录不占编号，后面的参数整体前移 —— 所以编号必须按「过滤后的顺序」算。
//
// ——— 2. 本工程编号 ———
//   MxyEngine.Names（MxyEngine.cs 147~199）：
//       [0..80]           81 个基础参数（与桌面版同序）
//       [81..]            PartitionData.Groups 的 22 个分组 × 7 位置 = 154 个
//                         第 g 组占 81 + 7*g + 0 … 81 + 7*g + 6（同一套 7 位置约定）
//   即总长 81 + 22*7 = 235。XyFuncs_Window3 的 XyGongshiIo 直接把 .xyk 里的 short 当这个下标用。
//
// ——— 3. 两边的差别与映射办法 ———
//   结构相同（81 + 每类 7 位置），差的是「自定参数表」本身：
//       桌面版 = 自定参数.ca5/.rec 的装载顺序（标准版 108 条，即 assets/xy/参数.json = XyTables）
//       本工程 = PartitionData 的 22 组
//   两份表几乎不同名（实测只有「单双」「大小」「大小单双」3 个名字两边都有），
//   所以映射按【参数名】对齐、位置序号原样保留（一↔一 … 特↔特）：
//       DesktopToLocal(81+7i+k) = 81 + 7*LocalIndexOf(name_i) + k
//       LocalToDesktop(81+7g+k) = 81 + 7*DesktopIndexOf(name_g) + k
//   对不上的一律返回 -1，并由 MapFormula 生成
//       「第 N 条公式引用了无法映射的参数：桌面版 000284（单双·一）」
//   这样的报告 —— 读库时如实告诉用户哪一条公式坏了，而不是静默错位。
//
//   如果用户的桌面版装的是别的自定参数表（不是标准 108 条），用
//       XykParamMap.FromCa5(path)   /   XykParamTable.LoadDesktopFile(path)
//   按那份 .ca5/.rec 重建编号，映射就跟着那份表走。
//
// ——— 4. 写库自洽 ———
//   写 .xyk 时用 LocalToDesktop：能映射的写成桌面版编号，映射不上的项由调用方决定
//   （MapFormula 返回 Complete=false + 逐条报告）。本工程自己的库如果要能被自己读回，
//   必须保证写出去的每一项都能再 DesktopToLocal 回原值 —— 即 Complete == true 才落盘；
//   否则就退回「本工程私有库」（原样写下标，只给本工程读）。接口说明见 XykParamMap.MapFormula。
// ============================================================================

/// <summary>一个自定参数（桌面版 XYCANSHU_RECORD2 / 本工程 PartitionData 的一组）。</summary>
internal sealed class XykParamDef
{
	public const int Positions = 7;

	public string Name = "";
	public int Mo;
	public string[] PosNames = new string[Positions];

	public XykParamDef()
	{
		for (int i = 0; i < Positions; i++) PosNames[i] = "";
	}

	/// <summary>位置名（0..5 = 一~六，6 = 特）；空则回落到「一…特」。</summary>
	public string PosName(int pos)
	{
		if (pos >= 0 && pos < Positions && !string.IsNullOrEmpty(PosNames[pos])) return PosNames[pos];
		return XykParamTable.PosLabel(pos);
	}
}

/// <summary>
/// 一张参数表（桌面版或本工程）。下标空间 = 81 个基础参数 + Count × 7 个自定参数位置。
/// </summary>
internal sealed class XykParamTable
{
	/// <summary>基础参数个数（pyindex81，BaseData.cpp 59792）。</summary>
	public const int BaseCount = 81;

	/// <summary>每个自定参数占的位置数（59830~59844 的 nWeizhiname++ 循环）。</summary>
	public const int Positions = 7;

	private static readonly string[] PosNames6 = { "一", "二", "三", "四", "五", "六", "特" };

	public string Space = "";
	public string Source = "";
	public readonly List<XykParamDef> Items = new List<XykParamDef>();
	public readonly List<string> Warnings = new List<string>();

	public int Count
	{
		get { return Items.Count; }
	}

	/// <summary>这张表能表示的最大下标 + 1（81 + Count×7）。</summary>
	public int TotalIndices
	{
		get { return BaseCount + Items.Count * Positions; }
	}

	public static string PosLabel(int pos)
	{
		if (pos >= 0 && pos < Positions) return PosNames6[pos];
		return "?";
	}

	/// <summary>某个下标属于哪个参数、哪个位置；不是自定参数段就返回 false。</summary>
	public bool Split(int index, out int param, out int pos)
	{
		param = -1;
		pos = -1;
		if (index < BaseCount) return false;
		int p = index - BaseCount;
		param = p / Positions;
		pos = p % Positions;
		return param >= 0 && param < Items.Count;
	}

	public XykParamDef Def(int param)
	{
		if (param < 0 || param >= Items.Count) return null;
		return Items[param];
	}

	/// <summary>按下标取参数名（基础段用 MxyEngine.Names）。</summary>
	public string NameAt(int index)
	{
		if (index < 0) return "";
		if (index < BaseCount) return index < MxyEngine.Names.Length ? MxyEngine.Names[index] : "#" + index;
		int p, k;
		if (!Split(index, out p, out k)) return "#" + index;
		return Items[p].Name;
	}

	public string PosNameAt(int index)
	{
		int p, k;
		if (!Split(index, out p, out k)) return "";
		return Items[p].PosName(k);
	}

	/// <summary>参数名 → 序号（找不到 -1）。比较时忽略半角/全角空格。</summary>
	public int IndexOf(string name)
	{
		if (string.IsNullOrEmpty(name)) return -1;
		string key = KeyOf(name);
		if (key.Length == 0) return -1;
		for (int i = 0; i < Items.Count; i++)
		{
			if (KeyOf(Items[i].Name) == key) return i;
		}
		return -1;
	}

	private static string KeyOf(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		StringBuilder sb = new StringBuilder(s.Length);
		for (int i = 0; i < s.Length; i++)
		{
			char c = s[i];
			if (c == ' ' || c == '\u3000' || c == '\t') continue;
			sb.Append(c);
		}
		return sb.ToString();
	}

	/// <summary>「单双·一」这种可读名（报告与界面提示用）。</summary>
	public string Describe(int index)
	{
		if (index < 0) return "无效下标 " + index.ToString(CultureInfo.InvariantCulture);
		if (index < BaseCount)
			return NameAt(index) + "（基础参数 " + index.ToString(CultureInfo.InvariantCulture) + "）";
		int p, k;
		if (!Split(index, out p, out k))
			return "#" + index.ToString(CultureInfo.InvariantCulture) + "（超出参数表：本表只有 "
				+ Count.ToString(CultureInfo.InvariantCulture) + " 条自定参数）";
		return Items[p].Name + "·" + PosLabel(k);
	}

	// ------------------------------------------------------------ 三张表

	/// <summary>
	/// 桌面版标准参数表：108 条（XyTables，来自数据大师 APK 的 assets/xy/参数.json），
	/// 也就是原版发行包里的「%sXy\自定参数.ca5」。
	/// </summary>
	public static XykParamTable CreateDesktopStandard()
	{
		XykParamTable t = new XykParamTable();
		t.Space = "桌面版";
		t.Source = "XyTables.ParamName（标准 108 条自定参数）";
		for (int i = 0; i < XyTables.ParamCount; i++)
		{
			XykParamDef d = new XykParamDef();
			d.Name = i < XyTables.ParamName.Length ? XyTables.ParamName[i] : ("参数" + i);
			d.Mo = i < XyTables.ParamMo.Length ? XyTables.ParamMo[i] : 0;
			for (int k = 0; k < Positions; k++)
			{
				int n = i * Positions + k;
				if (n < XyTables.ParamPosName.Length) d.PosNames[k] = XyTables.ParamPosName[n];
			}
			t.Items.Add(d);
		}
		if (XyTables.ParamName.Length != XyTables.ParamCount)
			t.Warnings.Add("XyTables.ParamName 长度 " + XyTables.ParamName.Length + " 与 ParamCount " + XyTables.ParamCount + " 不一致");
		return t;
	}

	/// <summary>
	/// 本工程参数表：MxyEngine.Names 的扩展段 —— PartitionData 的 22 个分组 × 7 位置。
	/// </summary>
	public static XykParamTable CreateLocal()
	{
		XykParamTable t = new XykParamTable();
		t.Space = "本工程";
		t.Source = "MxyEngine.Names（81 基础 + PartitionData " + PartitionData.Count + " 组 × 7 位置）";
		for (int g = 0; g < PartitionData.Count; g++)
		{
			XykParamDef d = new XykParamDef();
			d.Name = PartitionData.Groups[g];
			d.Mo = MaxValue(PartitionData.Maps[g]);
			for (int k = 0; k < Positions; k++) d.PosNames[k] = PosNames6[k];
			t.Items.Add(d);
		}
		int expect = BaseCount + PartitionData.Count * Positions;
		if (MxyEngine.Names.Length != expect)
			t.Warnings.Add("MxyEngine.Names 长度 " + MxyEngine.Names.Length + "，按 81+22×7 应为 " + expect
				+ "（PartitionData 变了？）");
		return t;
	}

	private static int MaxValue(int[] map)
	{
		int m = 0;
		if (map == null) return 0;
		for (int i = 0; i < map.Length; i++) if (map[i] > m) m = map[i];
		return m;
	}

	/// <summary>按扩展名读桌面版的 .ca5 / .rec（LoadXyCanshuRecord2 22585 / LoadXyCanshuRecord 22526）。</summary>
	public static XykParamTable LoadDesktopFile(string path)
	{
		if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
		byte[] data;
		try
		{
			data = File.ReadAllBytes(path);
		}
		catch (Exception)
		{
			return null;
		}
		string ext = Path.GetExtension(path) == null ? "" : Path.GetExtension(path).ToLowerInvariant();
		if (ext == ".ca5") return ParseCa5(data, path);
		if (ext == ".rec") return ParseRec(data, path);
		// 扩展名不认识就按记录长度猜（720 / 272）
		if (data.Length % RecSizeCa5 == 0) return ParseCa5(data, path);
		if (data.Length % RecSizeRec == 0) return ParseRec(data, path);
		return null;
	}

	/// <summary>sizeof(XYCANSHU_RECORD2)（BaseData.h 310）。</summary>
	public const int RecSizeCa5 = 720;

	/// <summary>sizeof(XYCANSHU_RECORD30)（BaseData.h 297）。</summary>
	public const int RecSizeRec = 272;

	private const int OffCa5Mo = 0;            // long m_nCanshuMo
	private const int OffCa5Name = 4;          // char m_acName[28]
	private const int OffCa5PosNames = 632;    // CHAR12 m_c12NameWeizhi[7]（4+28+600）
	private const int OffRecPosNames = 4;      // CHAR12 m_c12NameWeizhi[7]
	private const int OffRecName = 208;        // char m_acName[60]（4+84+120）
	private const int OffRecTotal = 270;       // char m_cTotal（208+60, cQishi 268, cBianhuanNian 269）

	/// <summary>
	/// LoadXyCanshuRecord2（22585）：按 720 字节切记录，过滤 1 &lt; m_nCanshuMo &lt; 50（22607），
	/// 过滤后按顺序编号 —— 被丢弃的记录不占位。
	/// </summary>
	private static XykParamTable ParseCa5(byte[] data, string path)
	{
		XykParamTable t = new XykParamTable();
		t.Space = "桌面版";
		t.Source = "ca5 " + Path.GetFileName(path);
		int n = data.Length / RecSizeCa5;
		for (int i = 0; i < n; i++)
		{
			int off = i * RecSizeCa5;
			int mo = BitConverter.ToInt32(data, off + OffCa5Mo);
			if (mo <= 1 || mo >= 50)
			{
				t.Warnings.Add("第 " + (i + 1) + " 条记录模数 " + mo + " 越界（源码 22607 的条件），已跳过，后续编号前移");
				continue;
			}
			XykParamDef d = new XykParamDef();
			d.Mo = mo;
			d.Name = ReadCString(data, off + OffCa5Name, 28);
			for (int k = 0; k < Positions; k++)
				d.PosNames[k] = ReadCString(data, off + OffCa5PosNames + k * 12, 12);
			t.Items.Add(d);
		}
		return t;
	}

	/// <summary>
	/// LoadXyCanshuRecord（22526）：按 272 字节切，过滤 0 &lt; m_cTotal &lt; 27（22550），
	/// 模数取 m_cTotal（22552）。
	/// </summary>
	private static XykParamTable ParseRec(byte[] data, string path)
	{
		XykParamTable t = new XykParamTable();
		t.Space = "桌面版";
		t.Source = "rec " + Path.GetFileName(path);
		int n = data.Length / RecSizeRec;
		for (int i = 0; i < n; i++)
		{
			int off = i * RecSizeRec;
			int total = (sbyte)data[off + OffRecTotal];
			if (total <= 0 || total >= 27)
			{
				t.Warnings.Add("第 " + (i + 1) + " 条记录参数个数 " + total + " 越界（源码 22550 的条件），已跳过，后续编号前移");
				continue;
			}
			XykParamDef d = new XykParamDef();
			d.Mo = total;
			d.Name = ReadCString(data, off + OffRecName, 60);
			for (int k = 0; k < Positions; k++)
				d.PosNames[k] = ReadCString(data, off + OffRecPosNames + k * 12, 12);
			t.Items.Add(d);
		}
		return t;
	}

	// ------------------------------------------------------------ GBK 解码

	private static Encoding _gbk;

	/// <summary>GBK（936）。.NET 需要先注册 CodePages 提供程序；都失败时退回单字节。</summary>
	private static Encoding Gbk
	{
		get
		{
			if (_gbk != null) return _gbk;
			try
			{
				_gbk = Encoding.GetEncoding(936);
			}
			catch (Exception)
			{
				try
				{
					Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
					_gbk = Encoding.GetEncoding(936);
				}
				catch (Exception)
				{
					_gbk = Encoding.GetEncoding("iso-8859-1");
				}
			}
			return _gbk;
		}
	}

	private static string ReadCString(byte[] data, int off, int size)
	{
		int n = 0;
		while (n < size && off + n < data.Length && data[off + n] != 0) n++;
		if (n == 0) return "";
		try
		{
			byte[] raw = new byte[n];
			Array.Copy(data, off, raw, 0, n);
			return Gbk.GetString(raw);
		}
		catch (Exception)
		{
			StringBuilder sb = new StringBuilder(n);
			for (int i = 0; i < n; i++) sb.Append((char)data[off + i]);
			return sb.ToString();
		}
	}
}

/// <summary>一处的映射失败。</summary>
internal sealed class XykMapIssue
{
	public int FormulaNo;
	public int ItemNo;          // 1 起
	public int SourceIndex;     // 源编号
	public bool FromDesktop;    // true = 桌面版编号 → 本工程
	public string SourceName = "";

	public string Text
	{
		get
		{
			StringBuilder sb = new StringBuilder();
			sb.Append("第 ").Append(FormulaNo.ToString(CultureInfo.InvariantCulture))
				.Append(" 条公式引用了无法映射的参数：");
			sb.Append(FromDesktop ? "桌面版" : "本工程").Append(' ');
			sb.Append(SourceIndex.ToString("000000", CultureInfo.InvariantCulture));
			if (!string.IsNullOrEmpty(SourceName)) sb.Append('（').Append(SourceName).Append('）');
			sb.Append("（第 ").Append(ItemNo.ToString(CultureInfo.InvariantCulture)).Append(" 项）");
			return sb.ToString();
		}
	}
}

/// <summary>一条公式的转换结果。</summary>
internal sealed class XykMapResult
{
	public int FormulaNo;
	public bool ToLocal;

	/// <summary>转换后的项（已去掉映射不上的项，符号与源一致）。</summary>
	public int[] Items = new int[0];

	public int TotalItems;
	public int Unmapped;
	public readonly List<XykMapIssue> Issues = new List<XykMapIssue>();

	public bool Complete
	{
		get { return Unmapped == 0; }
	}

	/// <summary>逐条失败说明（每行一条「第 N 条公式引用了无法映射的参数…」）。</summary>
	public string IssueText
	{
		get
		{
			if (Issues.Count == 0) return "";
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < Issues.Count; i++)
			{
				if (i > 0) sb.Append('\n');
				sb.Append(Issues[i].Text);
			}
			return sb.ToString();
		}
	}
}

/// <summary>
/// .xyk 参数下标在「桌面版编号」与「本工程编号」之间的互转。
/// 默认双向按标准表建（桌面 = 108 条 XyTables，本工程 = PartitionData 22 组）；
/// 用户的桌面版参数表不同时用 FromCa5 / FromTables 换掉。
/// </summary>
internal sealed class XykParamMap
{
	/// <summary>默认映射（标准桌面表 ↔ 本工程表）。</summary>
	public static readonly XykParamMap Default = new XykParamMap(XykParamTable.CreateDesktopStandard(), XykParamTable.CreateLocal());

	public readonly XykParamTable Desktop;
	public readonly XykParamTable Local;
	public readonly List<string> Warnings = new List<string>();

	private readonly int[] _desktopToLocal;
	private readonly int[] _localToDesktop;

	/// <summary>两边同名、能互转的自定参数个数。</summary>
	public int MappedParamCount { get; private set; }

	public XykParamMap(XykParamTable desktop, XykParamTable local)
	{
		Desktop = desktop == null ? XykParamTable.CreateDesktopStandard() : desktop;
		Local = local == null ? XykParamTable.CreateLocal() : local;

		_desktopToLocal = BuildMap(Desktop, Local);
		_localToDesktop = BuildMap(Local, Desktop);

		int n = 0;
		for (int i = 0; i < Desktop.Count; i++)
		{
			if (Local.IndexOf(Desktop.Items[i].Name) >= 0) n++;
		}
		MappedParamCount = n;

		for (int i = 0; i < Desktop.Warnings.Count; i++) Warnings.Add(Desktop.Warnings[i]);
		for (int i = 0; i < Local.Warnings.Count; i++) Warnings.Add(Local.Warnings[i]);
	}

	/// <summary>用一份真实的 %sXy\自定参数.ca5（或 .rec）建映射 —— 编号跟着那份表走。</summary>
	public static XykParamMap FromCa5(string path)
	{
		XykParamTable t = XykParamTable.LoadDesktopFile(path);
		return new XykParamMap(t, XykParamTable.CreateLocal());
	}

	/// <summary>两边表都由调用方给（例如把桌面参数表换成另一份解出来的）。</summary>
	public static XykParamMap FromTables(XykParamTable desktop, XykParamTable local)
	{
		return new XykParamMap(desktop, local);
	}

	/// <summary>
	/// 编号映射表：0..80 恒等，81 以上按「参数名 + 位置序号」对齐。
	/// 对不上的写 -1。
	/// </summary>
	private static int[] BuildMap(XykParamTable from, XykParamTable to)
	{
		int[] map = new int[from.TotalIndices];
		for (int i = 0; i < map.Length; i++) map[i] = -1;
		for (int i = 0; i < XykParamTable.BaseCount && i < map.Length; i++) map[i] = i;
		for (int p = 0; p < from.Count; p++)
		{
			int j = to.IndexOf(from.Items[p].Name);
			for (int k = 0; k < XykParamTable.Positions; k++)
			{
				int idx = XykParamTable.BaseCount + p * XykParamTable.Positions + k;
				if (idx >= map.Length) break;
				map[idx] = j >= 0 ? XykParamTable.BaseCount + j * XykParamTable.Positions + k : -1;
			}
		}
		return map;
	}

	// ------------------------------------------------------------ 单点转换

	/// <summary>桌面版编号 → 本工程编号；未知返回 -1。</summary>
	public int DesktopToLocal(int desktop)
	{
		if (desktop < 0) return -1;
		if (desktop < XykParamTable.BaseCount) return desktop;
		if (desktop >= _desktopToLocal.Length) return -1;
		return _desktopToLocal[desktop];
	}

	/// <summary>本工程编号 → 桌面版编号；未知返回 -1。</summary>
	public int LocalToDesktop(int local)
	{
		if (local < 0) return -1;
		if (local < XykParamTable.BaseCount) return local;
		if (local >= _localToDesktop.Length) return -1;
		return _localToDesktop[local];
	}

	/// <summary>带原因的转换（-1 时给出「为什么」）。</summary>
	public bool TryDesktopToLocal(int desktop, out int local, out string reason)
	{
		local = -1;
		reason = "";
		if (desktop < 0)
		{
			reason = "负数下标";
			return false;
		}
		if (desktop < XykParamTable.BaseCount)
		{
			local = desktop;
			return true;
		}
		int p, k;
		if (!Desktop.Split(desktop, out p, out k))
		{
			reason = "超出桌面版参数表（共 " + Desktop.Count + " 条自定参数，编号 81.." + (Desktop.TotalIndices - 1) + "）";
			return false;
		}
		local = _desktopToLocal[desktop];
		if (local < 0)
		{
			reason = "桌面版参数「" + Desktop.Items[p].Name + "」在本工程参数表里没有同名项";
			return false;
		}
		return true;
	}

	/// <summary>带原因的转换（反方向）。</summary>
	public bool TryLocalToDesktop(int local, out int desktop, out string reason)
	{
		desktop = -1;
		reason = "";
		if (local < 0)
		{
			reason = "负数下标";
			return false;
		}
		if (local < XykParamTable.BaseCount)
		{
			desktop = local;
			return true;
		}
		int p, k;
		if (!Local.Split(local, out p, out k))
		{
			reason = "超出本工程参数表（MxyEngine.Names 共 " + MxyEngine.Names.Length + " 项）";
			return false;
		}
		desktop = _localToDesktop[local];
		if (desktop < 0)
		{
			reason = "本工程参数「" + Local.Items[p].Name + "」在桌面版参数表里没有同名项";
			return false;
		}
		return true;
	}

	// ------------------------------------------------------------ 整条公式转换

	/// <summary>
	/// 一条公式的项下标数组整体转换（保留负号：原版用负数表示减项，GONGSHIT.m_nItem）。
	/// 映射不上的项会被移出 Items，并在 Issues 里留下
	/// 「第 N 条公式引用了无法映射的参数：…」。Complete == false 表示这条公式不能原样搬。
	/// </summary>
	/// <param name="formulaNo">公式序号（1 起，读库时就是记录序号）</param>
	/// <param name="items">GONGSHIT.m_nItem[0..项数-1]</param>
	/// <param name="toLocal">true = 桌面版 → 本工程；false = 本工程 → 桌面版</param>
	public XykMapResult MapFormula(int formulaNo, int[] items, bool toLocal)
	{
		XykMapResult r = new XykMapResult();
		r.FormulaNo = formulaNo;
		r.ToLocal = toLocal;
		r.TotalItems = items == null ? 0 : items.Length;
		if (items == null || items.Length == 0) return r;

		List<int> mapped = new List<int>(items.Length);
		for (int i = 0; i < items.Length; i++)
		{
			int src = items[i];
			bool neg = src < 0;
			int idx = neg ? -src : src;
			int dst = toLocal ? DesktopToLocal(idx) : LocalToDesktop(idx);
			if (dst < 0)
			{
				r.Unmapped++;
				XykMapIssue issue = new XykMapIssue();
				issue.FormulaNo = formulaNo;
				issue.ItemNo = i + 1;
				issue.SourceIndex = idx;
				issue.FromDesktop = toLocal;
				issue.SourceName = toLocal ? Desktop.Describe(idx) : Local.Describe(idx);
				r.Issues.Add(issue);
				continue;
			}
			mapped.Add(neg ? -dst : dst);
		}
		r.Items = mapped.ToArray();
		return r;
	}

	/// <summary>读库方向：桌面版 .xyk 的项 → 本工程下标。</summary>
	public XykMapResult MapToLocal(int formulaNo, int[] items)
	{
		return MapFormula(formulaNo, items, true);
	}

	/// <summary>写库方向：本工程下标 → 桌面版 .xyk 的项。</summary>
	public XykMapResult MapToDesktop(int formulaNo, int[] items)
	{
		return MapFormula(formulaNo, items, false);
	}

	/// <summary>
	/// 写库的另一条路：能映射的写成桌面版编号，映射不上的**原样保留**。
	/// 结果是「本工程私有库」——本工程能读回，桌面版会把这几个下标当成别的参数。
	/// 报告（Issues / Unmapped）照旧给出，调用方据此决定要不要接受私有库。
	/// </summary>
	public XykMapResult MapToDesktopKeepRaw(int formulaNo, int[] items)
	{
		XykMapResult r = MapFormula(formulaNo, items, false);
		if (r.Unmapped == 0 || items == null) return r;
		int[] all = new int[items.Length];
		for (int i = 0; i < items.Length; i++)
		{
			int src = items[i];
			bool neg = src < 0;
			int idx = neg ? -src : src;
			int dst = LocalToDesktop(idx);
			int val = dst >= 0 ? dst : idx;
			all[i] = neg ? -val : val;
		}
		r.Items = all;
		return r;
	}

	// ------------------------------------------------------------ 说明文本

	/// <summary>映射现状（写进功能输出，让用户知道哪些自定参数能过、哪些不能）。</summary>
	public string Report()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("参数编号映射：桌面版 ").Append(Desktop.Count).Append(" 条自定参数（编号 81..")
			.Append(Desktop.TotalIndices - 1).Append("） ←→ 本工程 ").Append(Local.Count)
			.Append(" 组（编号 81..").Append(Local.TotalIndices - 1).Append("），两边都是「一条 7 个位置」")
			.Append("，按参数名对齐，同名可互转 ").Append(MappedParamCount).Append(" 条。").Append('\n');
		List<string> names = new List<string>();
		for (int i = 0; i < Desktop.Count; i++)
		{
			int j = Local.IndexOf(Desktop.Items[i].Name);
			if (j < 0) continue;
			names.Add(Desktop.Items[i].Name + "（桌面 " + (XykParamTable.BaseCount + i * XykParamTable.Positions)
				+ ".." + (XykParamTable.BaseCount + i * XykParamTable.Positions + 6) + " ↔ 本工程 "
				+ (XykParamTable.BaseCount + j * XykParamTable.Positions)
				+ ".." + (XykParamTable.BaseCount + j * XykParamTable.Positions + 6) + "）");
		}
		if (names.Count > 0)
		{
			sb.Append("可互转：").Append(string.Join("、", names.ToArray())).Append('\n');
		}
		if (MappedParamCount < Desktop.Count)
		{
			sb.Append("其余 ").Append(Desktop.Count - MappedParamCount)
				.Append(" 条桌面版自定参数在本工程没有同名项，读库时会逐条报告「无法映射」。").Append('\n');
		}
		if (Warnings.Count > 0)
		{
			for (int i = 0; i < Warnings.Count; i++) sb.Append("注意：").Append(Warnings[i]).Append('\n');
		}
		return sb.ToString();
	}
}
