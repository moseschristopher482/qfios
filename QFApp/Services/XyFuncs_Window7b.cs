using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

// ============================================================================
// 窗口7「方案运算」的步骤执行引擎（XyFuncs_Window7.cs 的补充文件）
//
// 本文件把「一个方案步骤」翻译成「一次已注册功能的调用」+「原版的循环/提取/上交」，
// 对应源码（Dth742，GBK）：
//   CFanganXy::ComputeStep             FanganXy.cpp 2625  本步骤 → 结果上存 → 兄弟步骤
//   CFanganXy::JieguoShangcun          FanganXy.cpp 2698  上交父步骤 / 暂存器
//   CBaseData::BuzouTiquDataShangchuan BaseData.cpp 41597 次数数组合并（跨类折算成号码）
//   CFanganXy::ChuliFanganWindow0      FanganXy.cpp 1820  目录循环类（汇总/数字/子目录/名称/方案/同位/多期）
//   CFanganXy::XunhuanTongwei          FanganXy.cpp 3146  同位循环
//   CFanganXy::DuoqiJishuanSongDataCenter FanganXy.cpp 3264 多期计算直送数据中心
//   CBaseData::HandleFangangTiaojianIn0 BaseData.cpp 41402 基本操作类（文本框/文件/公式库）
//   CBaseData::HandleFangangTiaojianIn1 BaseData.cpp 40554 公式查询类
//   CBaseData::HandleFangangTiaojianIn2 BaseData.cpp 40829 公式验证类
//   CBaseData::HandleFangangTiaojianIn3 BaseData.cpp 41043 批量计算类
//   CBaseData::HandleFangangTiaojianIn4 BaseData.cpp 41148 号码统计类
//   CBaseData::HandleFangangTiaojianIn5 BaseData.cpp 41299 结果综合类
//   CBaseData::HandleFangangTiaojianIn6 BaseData.cpp 41341 分组功能类
//   CBaseData::HandleFangangTiaojianIn8 BaseData.cpp 41232 随机公式类
//   CBaseData::HandleFangangTiaojianIn9 BaseData.cpp 40473 方案后期处理类
//   CBaseData::MakeFanganJieguoTiqu     48393 / ZuheTiqu 48486 / Tongwei 48571 / ToDataCenter 48639
//   CBaseData::HuodeFaJieguoQianqiData  44607  读「方案结果」文件的最近 N 期
//   CBaseData::TiquFanganTongwei        44720  方案结果同位（6 种模式）
//   CBaseData::GetMorenFileFullPath     45974  默认库 = 当前目录\当前名称.txt(.xyk)
//
// 与原版的对应关系（步骤字段 → 功能参数）：
//   m_nWorkHelp1/2   → XyFuncContext.ParamA / ParamB
//   m_iPosPathfile   → XyFuncContext.ParamAText（参数文本：文件/目录/提取条件）
//   m_iPosCanshu     → 方案里的 1024 字节查询参数表
//   m_iPosXySetValue → 窗口设置值 XIAZHU（[1]=计算方向、[10]=期次，[3]/[4]=公式类，
//                      [53]/[33]=定位左右界，其余按窗口语义，见各 XyTokens* 函数）
//   m_bResultMake    → 步骤结束时统一套 TiquTiaojianData（1..13）或直送数据中心（14）
//
// 文本框模型：原版方案步骤靠 richedit 12..82 传文本（21 窗口1 结果、31 窗口3 输入、
// 41/51/61 同理）。本版把「编号 → 文本」放在 XyFanState.Box 里，窗口 N 的输出写
// OutBox(N)，输入读 InBox(N)；目标框为空时退回「最近一次步骤输出的文本」（原版靠
// 基本操作类步骤搬框，这里只是省掉那一步也能跑通，命中这个回退会记一条说明）。
// ============================================================================

/// <summary>
/// 一次方案执行的可变状态：对应 CFanganXy 的 m_nDangqianQici / m_nDangqianFangxiang /
/// m_strDangqianMulu / m_strDangqianMingchen / m_nDangqianShuzi，加上文本框、暂存器、
/// 数据中心和「设置」类步骤保存的窗口设置值。
/// </summary>
internal sealed class XyFanState
{
	public const int TempCount = 11;

	/// <summary>最近一次确定过的公式类（0..24，-1 表示还没定）；窗口设置没给出时沿用它。</summary>
	public int LastClass = -1;
	// 本次取值用的是哪份窗口设置：步骤自带 / 窗口继承 / 回落最后一份 / 源码默认值
	public string SetSource;

	/// <summary>当前期次位置（对应 XyVerify.Row 下标，1 起；0 是方案基准）。</summary>
	public int Pos = 1;

	/// <summary>当前计算方向 0..8。</summary>
	public int Dir = 6;

	/// <summary>当前默认目录（m_strDangqianMulu）。</summary>
	public string Mulu = "";

	/// <summary>当前默认名称（m_strDangqianMingchen，不含扩展名）。</summary>
	public string Mingchen = "";

	/// <summary>当前循环数字（m_nDangqianShuzi）。</summary>
	public int Shuzi;

	/// <summary>本版剪贴板（原版 WM_COPY/WM_PASTE 的替身）。</summary>
	public string Clipboard = "";

	/// <summary>g_nYunxuWriteTemp11：允许写测试暂存器 11（后期处理类第 1 个动作）。</summary>
	public bool AllowWriteTemp11;

	/// <summary>m_strXyTempDataFile 的内容（基本操作类「文本框→暂存 / 暂存→文本框」）。</summary>
	public string TempData = "";

	/// <summary>「选择公式查询参数」步骤给的 1024 字节参数表（文本形式，只作说明用）。</summary>
	public string QueryCanshu = "";

	/// <summary>文本框（原版 richedit 编号 12..82 → 文本）。</summary>
	public readonly Dictionary<int, string> Box = new Dictionary<int, string>();

	/// <summary>暂存器 1..11（原版 g_memfileTempSave）。</summary>
	public readonly string[] Temp = new string[TempCount];

	/// <summary>各窗口的「窗口设置值」（原版 m_anXy1Third..m_anXy8Third），下标 = 窗口号。</summary>
	public readonly XyZhu[] WinSet = new XyZhu[10];

	/// <summary>数据中心（原版 g_xiazhuDA1Cpu，这里每条留着期次/方向/公式类）。</summary>
	public readonly List<XyZhu> DataCenter = new List<XyZhu>();

	/// <summary>最近一次步骤输出的文本（文本框为空时的回退来源）。</summary>
	public string LastText = "";

	/// <summary>最近一次写过的输出框编号。</summary>
	public int LastBox;

	public XyFanState()
	{
		for (int i = 0; i < WinSet.Length; i++)
		{
			WinSet[i] = new XyZhu();
		}
		for (int i = 0; i < Temp.Length; i++)
		{
			Temp[i] = "";
		}
	}

	/// <summary>
	/// ChushihuaDuizanCaozuo（FanganXy.cpp 1469，FanganComputer 每期开头调一次）：
	///   1474 ZeroMemory(m_anXy0SetValue)             窗口0 设置清零
	///   1486 g_memfileTempSave[0..10].SetLength(0)   暂存器 1..11 清空
	///   1488 g_xiazhuDA1Cpu.SetSize(0)               ★数据中心清空（每期一份，不是越积越多）
	///   1490 ClearAllXyRichedit()                    所有文本框清空
	///   1505/1562/1604/1622/1642/1662/1694           m_anXyNThird 先 ZeroMemory 再写默认值
	/// 结论：**每期从头开始**——数据中心不跨期累加，窗口设置也不跨期沿用。
	/// 原来本版把上一期的 WinSet / LastClass 直接搬过来，连算第 2 期起和单期不一致
	/// （查询分公式分12肖排列模型：单期=肖位类 12 肖，连算=单特类 49 码）。
	/// 前四项由「每期 new XyFanState()」已经做到，这里再显式清一遍，把不变量写死在代码里。
	/// </summary>
	public void ResetForPeriod(int pos)
	{
		Box.Clear();
		for (int i = 0; i < Temp.Length; i++) Temp[i] = "";
		DataCenter.Clear();
		LastText = "";
		LastBox = 0;
		Shuzi = 0;
		AllowWriteTemp11 = false;
		LastClass = -1;
		SetSource = null;
		for (int i = 0; i < WinSet.Length; i++) WinSet[i] = new XyZhu();

		// ---- 窗口1（1505-1557）----
		XyZhu w1 = WinSet[1];
		w1.F[1] = 6;                  // 计算方向
		w1.F[5] = 10;
		w1.F[6] = 1;                  // 公式项数-1
		w1.F[10] = pos;               // 期次位置
		w1.F[12] = 10;                // 历史分析期数
		w1.F[20] = 1000;              // 需要的公式条数
		w1.F[21] = w1.F[23] = w1.F[25] = w1.F[27] = w1.F[29] = w1.F[31] = 0;   // 对错方向开关
		w1.F[22] = w1.F[24] = w1.F[26] = w1.F[28] = w1.F[30] = w1.F[32] = 1;
		for (int i = 0; i < 12; i++) w1.F[41 + i] = 10;                        // 对错期数 12 段

		// ---- 窗口2（1562-1600）----
		XyZhu w2 = WinSet[2];
		w2.F[1] = 6;
		w2.F[9] = pos - 10;
		w2.F[10] = pos;
		w2.F[21] = 1;
		w2.F[22] = 1;

		// ---- 窗口3（1604-1618）----
		XyZhu w3 = WinSet[3];
		w3.F[1] = 6;
		w3.F[9] = 1;
		w3.F[16] = 1;
		w3.F[3] = 10;

		// ---- 窗口4（1622-1638）----
		XyZhu w4 = WinSet[4];
		w4.F[1] = 6;
		w4.F[3] = 10;
		w4.F[10] = pos;

		// ---- 窗口5（1642-1658）----
		XyZhu w5 = WinSet[5];
		w5.F[1] = 6;
		w5.F[2] = 1;
		w5.F[5] = 100;
		w5.F[7] = 3;
		w5.F[8] = 24;
		w5.F[10] = pos;

		// ---- 窗口6（1662-1690）----
		XyZhu w6 = WinSet[6];
		w6.F[1] = 6;
		w6.F[2] = 10;
		w6.F[10] = pos;
		w6.F[12] = 10;
		w6.F[13] = 1;
		w6.F[20] = 10;

		// ---- 窗口8（1694-1739）----
		XyZhu w8 = WinSet[8];
		w8.F[1] = 6;
		w8.F[4] = 10;
		w8.F[5] = 10;
		w8.F[7] = 1;
		w8.F[10] = pos;
		w8.F[13] = 30;
		w8.F[14] = 1;
		w8.F[15] = 1;
		w8.F[16] = 100;
		w8.F[18] = 1;
	}

	/// <summary>RuzanCaozuo 1400：入栈只保存 5 个循环变量（原版就是这样）。</summary>
	public XyFanState Save()
	{
		XyFanState s = new XyFanState();
		s.Pos = Pos;
		s.Dir = Dir;
		s.Mulu = Mulu;
		s.Mingchen = Mingchen;
		s.Shuzi = Shuzi;
		s.Clipboard = Clipboard;
		s.AllowWriteTemp11 = AllowWriteTemp11;
		return s;
	}

	/// <summary>ChuzanCaozuo 1426：出栈恢复 5 个循环变量，不动文本框/暂存器/数据中心。</summary>
	public void Restore(XyFanState s)
	{
		if (s == null) return;
		Pos = s.Pos;
		Dir = s.Dir;
		Mulu = s.Mulu;
		Mingchen = s.Mingchen;
		Shuzi = s.Shuzi;
		Clipboard = s.Clipboard;
		AllowWriteTemp11 = s.AllowWriteTemp11;
	}

	public string Get(int box)
	{
		string s;
		return Box.TryGetValue(box, out s) ? (s ?? "") : "";
	}

	public void Set(int box, string text)
	{
		Box[box] = text ?? "";
	}

	public void Append(int box, string text)
	{
		Box[box] = Get(box) + (text ?? "");
	}

	public string TempText(int no)
	{
		return (no >= 1 && no <= TempCount) ? (Temp[no - 1] ?? "") : "";
	}

	public void TempAppend(int no, string text)
	{
		if (no < 1 || no > TempCount) return;
		Temp[no - 1] = TempText(no) + (text ?? "");
	}

	/// <summary>m_strDangqianMulu + "\" + m_strDangqianMingchen + 扩展名（GetMorenFileFullPath 45974）。</summary>
	public string DefaultFile(bool zhuanyong)
	{
		if (string.IsNullOrEmpty(Mulu)) return "";
		string dir = Mulu;
		if (!dir.EndsWith("\\", StringComparison.Ordinal) && !dir.EndsWith("/", StringComparison.Ordinal)) dir += "\\";
		return dir + (Mingchen ?? "") + (zhuanyong ? ".xyk" : ".txt");
	}
}

/// <summary>步骤文本 ↔ 次数数组（TiquTiaojianData 的输入/输出口径）。</summary>
internal static class XyFanText
{
	/// <summary>
	/// 静态构造：注册 GBK/GB18030 代码页。
	/// .NET 只内置 Unicode/ASCII/Latin1；不注册 CodePages，`Encoding.GetEncoding(936)` 会抛异常，
	/// 方案里的中文条件（GBK）就解不出来 → 查询匹配 0 条（手机端原来没注册，桌面版在别处注册过）。
	/// </summary>
	static XyFanText()
	{
		try { System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance); } catch { }
	}

	public static int Clamp(int v, int lo, int hi)
	{
		if (v < lo) return lo;
		if (v > hi) return hi;
		return v;
	}

	/// <summary>类的模数（内置 25 类 + 自定属性 368 条都支持）；不合法回 49。</summary>
	public static int ModOf(int cls)
	{
		int m = XyClassValue.IsValid(cls) ? XyClassValue.ModOf(cls) : 0;
		return m > 0 ? m : 49;
	}

	/// <summary>类下标是否合法：源码 g_nTypeCountXiazhu = 内置 25 类 + 自定属性.sh5 的条数。</summary>
	public static bool ValidClass(int cls)
	{
		return XyClassValue.IsValid(cls);
	}

	/// <summary>一个「无效数据」：m_nfield[54] = -1（源码 ZeroMemory + 置 -1）。</summary>
	public static XyZhu Empty()
	{
		XyZhu z = new XyZhu();
		z.F[XyZhu.FieldType] = -1;
		return z;
	}

	/// <summary>
	/// 方案文件里的字符串解码。桌面版（C++/ANSI）写的是 GBK，也有少数方案被 UTF-8 工具导出/另存。
	///
	/// 旧判据是「能严格按 UTF-8 解开就当 UTF-8」，但 **GBK 的双字节序列有一部分本身就是合法 UTF-8**：
	/// 「同位」的 GBK 是 <c>CD AC CE BB</c>，按 UTF-8 正好解成 <c>ͬλ</c>（组合符号 + 希腊字母），
	/// 提取条件就变成「无法识别的提取条件，已忽略：ͬλ=1」被整条丢掉，这一步等于没做。
	///
	/// 现在的判据：GBK(936) 先解（老数据都是 GBK）；GBK 出现非法序列/替换字符时才用 UTF-8。
	/// 两边都能解时按「常用汉字（GB2312 一级字）占比」打分，高的为准 ——
	/// 把 UTF-8 的中文当 GBK 解出来的是「缁濆瀹氫綅」这类生僻字，分低；
	/// 而真正的 GBK 中文（「同位」）分是 1.0，绝不会再被判成拉丁扩展/组合字符。
	///
	/// ④ 打分之后再走一道 <see cref="TryRepairMojibake"/>：有的乱码（「鍚屼綅」「骞崇爜」
	/// 或者再套一层）里本来就是有效汉字，占比打分拉不开差距，靠领域词命中来拍板。
	/// </summary>
	public static string DecodeText(byte[] raw)
	{
		if (raw == null || raw.Length == 0) return "";
		bool hasHigh = false;
		for (int i = 0; i < raw.Length; i++)
		{
			if (raw[i] >= 0x80) { hasHigh = true; break; }
		}
		if (!hasHigh) return Gbk(raw);   // 纯 ASCII：两种解出来一样

		string pick;
		// ① GBK 优先（非法序列/替换字符才算不成立）
		string gbk = TryDecode(raw, 936);
		// ② UTF-8 导出（老方案里确实有）；严格解不开就是坏字节，不参与打分
		string utf8 = TryDecodeUtf8(raw);
		if (gbk == null)
		{
			pick = utf8 != null ? utf8 : Gbk(raw);
		}
		else if (utf8 == null)
		{
			pick = gbk;
		}
		else if (string.Equals(gbk, utf8, StringComparison.Ordinal))
		{
			return gbk;
		}
		else
		{
			// ③ 两边都能解：选「汉字占比高」的那个；占比相同（都不含汉字）才用 UTF-8
			double g = ChineseScore(gbk);
			double u = ChineseScore(utf8);
			pick = g > u + 1e-9 ? gbk : utf8;
		}
		// ④ 乱码纠正（领域词命中拍板；不像乱码时原样返回，见 TryRepairMojibake）
		string fixedText;
		if (TryRepairMojibake(raw, out fixedText) && !string.IsNullOrEmpty(fixedText)) return fixedText;
		return pick;
	}

	// ==================================================================== 乱码纠正
	//
	// 现场：方案文件是 UTF-8 中文，却被按 GBK 解码，于是「消」变成「缫消」这类
	// 「生僻字 + 常用字」交替的串；这些字本身都是有效汉字，③ 的占比打分拉不开差距，
	// 于是提取条件解析不出来（条件名对不上 Xy6Zuhe.Names），整个方案算空。
	//
	// 纠正判据（判分之后再过一道，谁命中更多领域词就用谁）：
	//   ① 先按 GBK 得 s（这就是 ③ 会看到的那份文本）；
	//   ② 把 s 按 GBK 编码回字节，若这些字节能按 UTF-8 严格解开，就得到候选 u；
	//      文件里直接存着「乱码的 UTF-8 形态」时再多套一层（s → u → u2），最多三层；
	//   ③ 反向同样成立：原文确实是 GBK 时，编回去的字节不是合法 UTF-8（或占比明显更低），
	//      于是原样保留 —— 正确 GBK（「同位=1」「绝对定位>=2」）一条都不改；
	//   ④ 裁判 = 内置领域词表的命中次数；持平且原文确实是乱码时，才比常用字占比
	//      （候选 >= 0.90 且原文 <= 0.34，即「候选像正常中文、原文像乱码」）。

	/// <summary>
	/// 乱码纠正用的领域词表：逍遥方案文本里高频、又不会在乱码里偶然凑出来的词。
	/// 判据是「谁解出来的文本命中更多词就用谁」，所以这张表只求小而准。
	/// </summary>
	private static readonly string[] MojibakeWords =
	{
		"数据中心", "组合处理", "特别号",
		"条件", "定位", "同位", "提取", "分组", "公式", "查询", "号码", "方向", "平码",
		"消", "杀"
	};

	/// <summary>
	/// 字节级乱码纠正：<paramref name="raw"/> 是方案文件里的原始字节。
	/// 只有「确实是乱码、且纠正后领域词命中更多（或明显更像正常中文）」才返回 true。
	/// 正确 GBK 文本（如「同位=1」）一定返回 false。
	/// </summary>
	/// <param name="fixedText">纠正后的文本；没纠正时为 null。</param>
	public static bool TryRepairMojibake(byte[] raw, out string fixedText)
	{
		fixedText = null;
		if (raw == null || raw.Length == 0) return false;
		bool hasHigh = false;
		for (int i = 0; i < raw.Length; i++)
		{
			if (raw[i] >= 0x80) { hasHigh = true; break; }
		}
		if (!hasHigh) return false;

		// ① 先按 GBK 得 s。严格解不开时用宽松版，只是拿来参与比较/记录日志。
		string s = TryDecode(raw, 936);
		if (s == null) s = Gbk(raw);
		if (string.IsNullOrEmpty(s)) return false;

		// 闸门：s 不像乱码就别动。正确 GBK 中文（「同位=1」）常用字占比 1.0、也没有乱码标记字，
		// 这里就退出了 —— 第 3 条「不能误伤」靠这道闸门 + ② 的 UTF-8 严格校验双保险。
		string asUtf8 = TryDecodeUtf8(raw);
		if (!LooksLikeMojibake(s) && (asUtf8 == null || !LooksLikeMojibake(asUtf8))) return false;

		List<string> candidates = new List<string>();
		// ② 把 s 按 GBK 编回字节再严格解 UTF-8（可递归：乱码本身又存成 UTF-8 的情况）
		AddRepairChain(candidates, s);
		// 原始字节的 UTF-8 解释也当一层种子（文件里存的就是乱码的 UTF-8 形态时，从它往回退）
		if (asUtf8 != null && !string.Equals(asUtf8, s, StringComparison.Ordinal))
			AddRepairChain(candidates, asUtf8);

		// ④ 裁判：领域词命中次数；持平才比常用字占比
		int baseHits = WordHits(s);
		double baseScore = ChineseScore(s);
		string best = null;
		int bestHits = baseHits;
		double bestScore = baseScore;
		for (int i = 0; i < candidates.Count; i++)
		{
			string cand = candidates[i];
			if (string.IsNullOrEmpty(cand) || string.Equals(cand, s, StringComparison.Ordinal)) continue;
			int hits = WordHits(cand);
			double score = ChineseScore(cand);
			bool better;
			if (hits > baseHits) better = true;
			else if (hits == baseHits) better = score >= 0.90 && baseScore <= 0.34 && score > baseScore + 1e-9;
			else better = false;
			if (!better) continue;
			if (best != null && (hits < bestHits || (hits == bestHits && score <= bestScore + 1e-9))) continue;
			best = cand;
			bestHits = hits;
			bestScore = score;
		}
		if (best == null) return false;

		fixedText = best;
		if (XyEnvFlag.On("QFAPP_DIAG")) DiagMojibake(s, best, baseHits, bestHits);
		return true;
	}

	/// <summary>
	/// 字符串版乱码纠正（给「组合条件文本」这类已经解成 string、再回头发现解析不出条件的场景）。
	/// 把 s 按 GBK 编回字节再严格解 UTF-8，最多三层；规则同 <see cref="TryRepairMojibake"/>。
	/// 没有可纠正的结果返回 null。
	/// </summary>
	public static string RepairMojibakeText(string s)
	{
		if (string.IsNullOrEmpty(s)) return null;
		bool hasHigh = false;
		for (int i = 0; i < s.Length; i++)
		{
			if (s[i] >= 0x80) { hasHigh = true; break; }
		}
		if (!hasHigh) return null;
		if (!LooksLikeMojibake(s)) return null;

		List<string> candidates = new List<string>();
		AddRepairChain(candidates, s);
		int baseHits = WordHits(s);
		double baseScore = ChineseScore(s);
		string best = null;
		int bestHits = baseHits;
		double bestScore = baseScore;
		for (int i = 0; i < candidates.Count; i++)
		{
			string cand = candidates[i];
			if (string.IsNullOrEmpty(cand) || string.Equals(cand, s, StringComparison.Ordinal)) continue;
			int hits = WordHits(cand);
			double score = ChineseScore(cand);
			bool better = hits > baseHits
				|| (hits == baseHits && score >= 0.90 && baseScore <= 0.34 && score > baseScore + 1e-9);
			if (!better) continue;
			if (best != null && (hits < bestHits || (hits == bestHits && score <= bestScore + 1e-9))) continue;
			best = cand;
			bestHits = hits;
			bestScore = score;
		}
		if (best == null) return null;
		if (XyEnvFlag.On("QFAPP_DIAG")) DiagMojibake(s, best, baseHits, bestHits);
		return best;
	}

	/// <summary>沿「按 GBK 编回字节 → 严格解 UTF-8」走最多三层，把每层的文本都丢进候选表。</summary>
	private static void AddRepairChain(List<string> candidates, string seed)
	{
		string cur = seed ?? "";
		for (int level = 0; level < 3; level++)
		{
			byte[] back = GbkEncodeStrict(cur);
			if (back == null || back.Length == 0) return;
			string next = TryDecodeUtf8(back);
			if (next == null || next.Length == 0 || string.Equals(next, cur, StringComparison.Ordinal)) return;
			candidates.Add(next);
			cur = next;
		}
	}

	/// <summary>领域词命中次数（按出现次数算，「同位」出现两次算两次）。</summary>
	public static int WordHits(string s)
	{
		if (string.IsNullOrEmpty(s)) return 0;
		int n = 0;
		for (int w = 0; w < MojibakeWords.Length; w++)
		{
			string word = MojibakeWords[w];
			if (word.Length == 0) continue;
			int at = 0;
			while (true)
			{
				at = s.IndexOf(word, at, StringComparison.Ordinal);
				if (at < 0) break;
				n++;
				at += word.Length;
			}
		}
		return n;
	}

	/// <summary>
	/// 像不像乱码：
	/// ① 含典型的乱码标记字（「锟」= UTF-8 替换字符被按 GBK 解出来的样子，还有「銆」「閿」…）；
	/// ② 出现「生僻字 + 常用字」交替（「缫消」「浠氢」这种拼接感）；
	/// ③ 非 ASCII 字符里常用字（GB2312 一级字）占比过低（正常方案文本是 1.0）。
	/// </summary>
	private static bool LooksLikeMojibake(string s)
	{
		if (string.IsNullOrEmpty(s)) return false;
		int nonAscii = 0, level1 = 0, alternate = 0;
		int prevKind = 0;   // 1 = 生僻字, 2 = 一级常用字
		int n = Math.Min(s.Length, 4096);
		for (int i = 0; i < n; i++)
		{
			char ch = s[i];
			if (ch < 0x80) { prevKind = 0; continue; }
			if (IsMojibakeMark(ch)) return true;
			nonAscii++;
			bool common = IsLevel1Hanzi(ch);
			if (common) level1++;
			int kind = common ? 2 : 1;
			if (prevKind != 0 && kind != prevKind) alternate++;
			prevKind = kind;
		}
		if (nonAscii == 0) return false;
		double ratio = (double)level1 / nonAscii;
		if (ratio <= 0.70) return true;
		// 占比够高但一直是「生僻 + 常用」交替（至少两处）也当乱码
		return alternate >= 2 && nonAscii >= 4;
	}

	/// <summary>典型乱码里才会出现的字（UTF-8 的中文被按 GBK 解码后落在这些字上）。</summary>
	private static bool IsMojibakeMark(char ch)
	{
		switch (ch)
		{
			case '锟':   // EF BF BD（UTF-8 替换字符）按 GBK 解 = 锟斤拷
			case '銆':   // E3 80（全角标点的头两个字节）
			case '閿':   // E9 97 …（「错」等字的 UTF-8 头）
			case '鍚':   // E5 90（「同」的 UTF-8 头）
			case '缁':   // E7 BB（「绝」的 UTF-8 头）
			case '濆':   // E5 AF（「对」的 UTF-8 中段）
			case '瀹':   // E5 AE（「定」的 UTF-8 中段）
			case '鏁':   // E6 95（「数」的 UTF-8 头）
			case '鎻':   // E6 8F（「提」的 UTF-8 头）
			case '缂':   // E7 BC（「编」的 UTF-8 头）
			case '锛':   // E3 80 9B（全角分号）
				return true;
			default:
				return false;
		}
	}

	/// <summary>严格 GBK 编码：出现编不出来的字就返回 null（说明不是 GBK 文本）。</summary>
	private static byte[] GbkEncodeStrict(string s)
	{
		if (string.IsNullOrEmpty(s)) return null;
		try
		{
			EnsureGbk();
			Encoding enc = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback,
				DecoderFallback.ReplacementFallback);
			return enc.GetBytes(s);
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>QFAPP_DIAG=1 时的纠正日志：<c>[text] 纠正乱码: 鍚屼綅>=2 -> 同位>=2（命中 0→1）</c>。</summary>
	private static void DiagMojibake(string from, string to, int fromHits, int toHits)
	{
		try
		{
			Console.Error.WriteLine("[text] 纠正乱码: " + Clip(from) + " -> " + Clip(to)
				+ "（命中 " + fromHits + "→" + toHits + "）");
		}
		catch (Exception)
		{
		}
	}

	private static string Clip(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		string t = s.Replace("\r", " ").Replace("\n", " ");
		return t.Length <= 80 ? t : t.Substring(0, 80) + "…";
	}

	/// <summary>按代码页严格解码：有坏字节 / 替换字符就返回 null（不静默出错）。</summary>
	private static string TryDecode(byte[] raw, int codePage)
	{
		if (raw == null || raw.Length == 0) return "";
		try
		{
			EnsureGbk();
			Encoding enc = Encoding.GetEncoding(codePage, EncoderFallback.ReplacementFallback,
				DecoderFallback.ExceptionFallback);
			string s = enc.GetString(raw);
			// 有的 provider 不抛异常、只给替换字符
			return s.IndexOf('\uFFFD') >= 0 ? null : s;
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>UTF-8 严格解码：不是合法 UTF-8 就返回 null。</summary>
	private static string TryDecodeUtf8(byte[] raw)
	{
		if (raw == null || raw.Length == 0) return "";
		try
		{
			string s = new UTF8Encoding(false, true).GetString(raw);
			return s.IndexOf('\uFFFD') >= 0 ? null : s;
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>
	/// 中文打分：非 ASCII 字符里「GB2312 一级常用字（B0A1–D7F9，3755 个）」的占比。
	/// 只看前 4096 个字符：解码判定不需要整段长文本。
	/// </summary>
	private static double ChineseScore(string s)
	{
		if (string.IsNullOrEmpty(s)) return 0.0;
		int total = 0, common = 0;
		int n = Math.Min(s.Length, 4096);
		for (int i = 0; i < n; i++)
		{
			char ch = s[i];
			if (ch < 0x80) continue;
			total++;
			if (IsLevel1Hanzi(ch)) common++;
		}
		return total == 0 ? 0.0 : (double)common / total;
	}

	/// <summary>是否 GB2312 一级常用字（GBK 编码落在 B0A1–D7F9）。</summary>
	private static bool IsLevel1Hanzi(char ch)
	{
		byte[] b = GbkBytes(ch);
		return b != null && b.Length == 2 && b[0] >= 0xB0 && b[0] <= 0xD7 && b[1] >= 0xA1 && b[1] <= 0xFE;
	}

	private static Encoding _gbkEnc;

	/// <summary>936 编码器（打分时逐字用；注册不上返回 null）。</summary>
	private static byte[] GbkBytes(char ch)
	{
		try
		{
			if (_gbkEnc == null)
			{
				EnsureGbk();
				_gbkEnc = Encoding.GetEncoding(936);
			}
			if (_gbkEnc == null) return null;
			return _gbkEnc.GetBytes(new char[] { ch });
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>
	/// GBK(936) 解码。.NET 里要先注册 CodePagesEncodingProvider 才能取到 936
	/// （XykParamMap 也做这件事，但方案文件可能在它之前被读，所以这里自己保证注册过）；
	/// 注册不上就退化成逐字节。
	/// </summary>
	public static string Gbk(byte[] raw)
	{
		if (raw == null || raw.Length == 0) return "";
		EnsureGbk();
		Encoding enc = null;
		try
		{
			enc = Encoding.GetEncoding(936);
		}
		catch (Exception)
		{
			enc = null;
		}
		if (enc != null)
		{
			try
			{
				return enc.GetString(raw);
			}
			catch (Exception)
			{
			}
		}
		StringBuilder sb = new StringBuilder(raw.Length);
		for (int i = 0; i < raw.Length; i++) sb.Append((char)raw[i]);
		return sb.ToString();
	}

	private static bool _gbkReady;

	private static void EnsureGbk()
	{
		if (_gbkReady) return;
		_gbkReady = true;
		try
		{
			Type t = Type.GetType("System.Text.CodePagesEncodingProvider, System.Text.Encoding.CodePages", false);
			if (t == null) return;
			System.Reflection.PropertyInfo pi = t.GetProperty("Instance",
				System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static);
			if (pi == null) return;
			object inst = pi.GetValue(null, null);
			System.Reflection.MethodInfo m = typeof(Encoding).GetMethod("RegisterProvider",
				new Type[] { typeof(EncodingProvider) });
			if (m != null && inst != null) m.Invoke(null, new object[] { inst });
		}
		catch (Exception)
		{
		}
	}

	/// <summary>GBK 解码（参数表 / 目录名字串），失败退化成逐字节。</summary>
	public static string Bytes(byte[] b)
	{
		if (b == null) return "";
		int n = 0;
		while (n < b.Length && b[n] != 0) n++;
		if (n == 0) return "";
		byte[] raw = new byte[n];
		Array.Copy(b, raw, n);
		return Gbk(raw);
	}

	/// <summary>取值名表（下标 1..模数，对应 m_NameSxValueDA1Xy）。</summary>
	public static string[] Names(int cls, int year)
	{
		int mod = ModOf(cls);
		return Xy56.ValueNameTable(cls, mod, year);
	}

	/// <summary>文本里的一个取值 → 下标（号码或属性值名）。</summary>
	public static int ValueOf(string token, int cls, int year)
	{
		if (string.IsNullOrEmpty(token)) return 0;
		string t = token.Trim();
		if (t.Length == 0) return 0;
		int v;
		if (int.TryParse(t, out v))
		{
			return (v >= 1 && v <= 49) ? v : 0;
		}
		string[] names = Names(cls, year);
		for (int i = 1; i < names.Length; i++)
		{
			if (!string.IsNullOrEmpty(names[i]) && string.Equals(names[i], t, StringComparison.Ordinal)) return i;
		}
		// 名字带前后缀（如「平码一」「01波」）时按尾部匹配，源码也是只找回字符
		int maxLen = Math.Min(t.Length, 4);
		for (int len = maxLen; len >= 1; len--)
		{
			string tail = t.Substring(t.Length - len);
			for (int i = 1; i < names.Length; i++)
			{
				if (!string.IsNullOrEmpty(names[i]) && string.Equals(names[i], tail, StringComparison.Ordinal)) return i;
			}
		}
		// 取值名常带单位后缀：查询结果框写「2尾」「3头」「0尾」，而取值名表里是「02」「03」这种纯数字。
		// 不认这类写法的话，整段统计行会被解析成 0 次（222 条 方案组\尾属性 全 0 次就是这个原因）。
		// 先用「显示用取名函数」反查一遍 —— 它是产出这些文本的同一个函数，映射最可靠
		// （尾数类 1..9 → 1尾..9尾，第 10 个是 0尾；头数类第 5 个是 0头）。
		bool hasNonDigit = false;
		for (int i = 0; i < t.Length; i++)
		{
			if (t[i] < '0' || t[i] > '9') { hasNonDigit = true; break; }
		}
		if (hasNonDigit)
		{
			int cm = ModOf(cls);
			for (int vv = 1; vv <= cm; vv++)
			{
				if (string.Equals(W1Kit.ValueName(cls, vv, year), t, StringComparison.Ordinal)) return vv;
			}
		}
		// 最后兜底：数字在前（2尾 / 3头 / 12生肖）或数字在后（尾2）
		int lead = 0;
		while (lead < t.Length && t[lead] >= '0' && t[lead] <= '9') lead++;
		if (lead > 0 && lead <= 2 && int.TryParse(t.Substring(0, lead), out v) && v >= 1 && v <= 49) return v;
		int trail = 0;
		while (trail < t.Length && t[t.Length - 1 - trail] >= '0' && t[t.Length - 1 - trail] <= '9') trail++;
		if (trail > 0 && trail <= 2 && int.TryParse(t.Substring(t.Length - trail), out v) && v >= 1 && v <= 49) return v;
		return 0;
	}

	/// <summary>
	/// 把「〖N次〗:01,02,(2码)」这类统计文本（ShowXyTongjiShuju 37570 的输出）累加成次数数组。
	/// 文本里有多个统计块时只取**最后一块**（原版方案步骤只把本期那块当结果，前面的期只是明细；
	/// 见 MakeXy3NewFilePiliang 28045 里 nPosScroll == nPosScrollEnd 才 TiquTiaojianData）。
	/// cls &lt; 0 时自动认公式类：全是号码 → 单特类（0），否则按取值名表匹配
	/// （对应 GetTextResultData 42527 的 GetHaomaDataFromText 分支）。
	/// 文本里没有 〖〗 统计行时返回 m_nfield[54] = -1 的空数据。
	/// </summary>
	public static XyZhu Parse(string text, int cls, int year)
	{
		XyZhu z = Empty();
		if (string.IsNullOrEmpty(text)) return z;

		List<int> times = new List<int>();
		List<List<string>> toks = new List<List<string>>();
		bool boundary = false;
		string[] lines = text.Replace("\r", "").Split('\n');
		for (int li = 0; li < lines.Length; li++)
		{
			string line = lines[li];
			int a = line.IndexOf('〖');
			int b = line.IndexOf("次〗", StringComparison.Ordinal);
			if (a < 0 || b <= a)
			{
				// 非统计行：后面再出现统计行就算新的一块
				if (line.Trim().Length > 0 && times.Count > 0) boundary = true;
				continue;
			}
			int c = line.IndexOf(':', b);
			if (c < 0) continue;
			int n;
			if (!int.TryParse(line.Substring(a + 1, b - a - 1).Trim(), out n)) continue;
			if (n < 0) continue;
			string data = line.Substring(c + 1);
			int par = data.IndexOf('(');
			if (par >= 0) data = data.Substring(0, par);
			List<string> one = new List<string>();
			string[] parts = data.Split(',', '，');
			for (int pi = 0; pi < parts.Length; pi++)
			{
				string t = parts[pi].Replace("★", "").Replace("☆", "").Replace(" ", "").Replace("\t", "").Trim();
				if (t.Length == 0) continue;
				one.Add(t);
			}
			if (one.Count == 0) continue;
			if (boundary && times.Count > 0)
			{
				times.Clear();
				toks.Clear();
			}
			boundary = false;
			times.Add(n);
			toks.Add(one);
		}
		if (times.Count == 0) return z;

		// 调用方给了类提示时先验一遍：这批 token 在提示的类下都能解析就用它，否则退回自动识别。
		// 这样「传对了类」的场景不会因为表头没有类名而丢次数，传错了也不会因此解析失败。
		int use = cls;
		bool hintOk = ValidClass(use);
		if (hintOk)
		{
			for (int i = 0; i < toks.Count && hintOk; i++)
			{
				for (int k = 0; k < toks[i].Count; k++)
				{
					if (ValueOf(toks[i][k], use, year) <= 0) { hintOk = false; break; }
				}
			}
		}
		if (!hintOk)
		{
			bool allNum = true;
			for (int i = 0; i < toks.Count && allNum; i++)
			{
				for (int k = 0; k < toks[i].Count; k++)
				{
					int v;
					if (!int.TryParse(toks[i][k], out v)) { allNum = false; break; }
				}
			}
			if (allNum)
			{
				use = 0;
			}
			else
			{
				use = -1;
				for (int c2 = 0; c2 < XyClassTables.Count && use < 0; c2++)
				{
					bool ok = true;
					for (int i = 0; i < toks.Count && ok; i++)
					{
						for (int k = 0; k < toks[i].Count; k++)
						{
							if (ValueOf(toks[i][k], c2, year) <= 0) { ok = false; break; }
						}
					}
					if (ok) use = c2;
				}
				if (use < 0) use = 0;
			}
		}

		int mod = ModOf(use);
		for (int i = 0; i < toks.Count; i++)
		{
			for (int k = 0; k < toks[i].Count; k++)
			{
				int v = ValueOf(toks[i][k], use, year);
				if (v < 1 || v > mod) continue;
				z.F[v] += times[i];
			}
		}
		z.F[XyZhu.FieldType] = use;
		return z;
	}

	/// <summary>
	/// 把多期查询/方案结果文本拆成「每期一个 XyZhu」，并尽量从块里的「YYYY年第N期」找到期次下标。
	/// 原版查询在历史分析模式下把 N 期结果整表 SendDataCeterDuoqi（BaseData.cpp 19533），
	/// 数据中心后续的「组合处理」再用这 N 期做跨期条件。
	/// </summary>
	public static List<XyZhu> ParseAll(string text, int cls, int year, List<XyVerify.Row> rows)
	{
		List<XyZhu> list = new List<XyZhu>();
		if (string.IsNullOrEmpty(text)) return list;

		List<string> blocks = new List<string>();
		StringBuilder cur = new StringBuilder();
		string[] lines = text.Replace("\r", "").Split('\n');
		for (int i = 0; i < lines.Length; i++)
		{
			string line = lines[i];
			bool start = line.StartsWith("本次查询条件") || line.StartsWith("方案:") || line.StartsWith("方案：");
			if (start && cur.ToString().IndexOf('〖') >= 0)
			{
				blocks.Add(cur.ToString());
				cur.Length = 0;
			}
			cur.Append(line).Append('\n');
		}
		if (cur.Length > 0) blocks.Add(cur.ToString());

		for (int b = 0; b < blocks.Count; b++)
		{
			XyZhu z = Parse(blocks[b], cls, year);
			if (z.F[XyZhu.FieldType] < 0) continue;
			int pos = -1;
			foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(
				blocks[b], @"(\d{4})年第(\d+)期"))
			{
				int y, p;
				if (!int.TryParse(m.Groups[1].Value, out y)) continue;
				if (!int.TryParse(m.Groups[2].Value, out p)) continue;
				pos = FindRow(rows, y, p);
				if (pos >= 0) break;
			}
			if (pos < 0)
			{
				// 查询结果头 [FALS1409] = (pos + 1) 四位；块里没有期次文本时靠它定位
				System.Text.RegularExpressions.Match fm = System.Text.RegularExpressions.Regex.Match(
					blocks[b], @"FALS(\d+)");
				int n;
				if (fm.Success && int.TryParse(fm.Groups[1].Value, out n)) pos = n - 1;
			}
			z.F[XyZhu.FieldPos] = pos;
			list.Add(z);
		}
		return list;
	}

	private static int FindRow(List<XyVerify.Row> rows, int year, int period)
	{
		if (rows == null) return -1;
		for (int i = rows.Count - 1; i >= 0; i--)
		{
			if (rows[i] != null && rows[i].Year == year && rows[i].Period == period) return i;
		}
		return -1;
	}

	/// <summary>次数数组 → 「01,02,03,」（源码 m_NameSxValueDA1Xy 顺序，只列 &gt; 0 的项）。</summary>
	public static string ValueList(XyZhu z, int cls, int year, int maxCount)
	{
		if (z == null) return "";
		int mod = ModOf(cls);
		string[] names = Names(cls, year);
		StringBuilder sb = new StringBuilder();
		int n = 0;
		for (int v = 1; v <= mod; v++)
		{
			if (z.F[v] <= 0) continue;
			string nm = (v < names.Length && !string.IsNullOrEmpty(names[v])) ? names[v] : v.ToString("00");
			sb.Append(nm).Append(',');
			n++;
			if (maxCount > 0 && n >= maxCount) break;
		}
		return sb.ToString();
	}

	/// <summary>次数数组 → 一行摘要（窗口7 结果文本里用）。</summary>
	public static string Brief(XyZhu z, int year)
	{
		if (z == null || z.F[XyZhu.FieldType] < 0) return "（无数据）";
		int cls = (int)z.F[XyZhu.FieldType];
		int mod = ModOf(cls);
		StringBuilder sb = new StringBuilder();
		sb.Append(XyClassValue.NameOf(cls)).Append(':');
		string[] names = Names(cls, year);
		int n = 0;
		for (int v = 1; v <= mod; v++)
		{
			if (z.F[v] <= 0) continue;
			if (n > 0) sb.Append(',');
			sb.Append(v < names.Length && !string.IsNullOrEmpty(names[v]) ? names[v] : v.ToString("00"));
			n++;
			if (n >= 20) { sb.Append("…"); break; }
		}
		return sb.ToString();
	}
}

/// <summary>
/// 「方案结果」文件的读写 —— BaocunFanganResult 48393 / HuodeFaJieguoQianqiData 44607。
/// 文件存在 XY\方案结果\&lt;方案简称&gt;.txt，一期一块：
///   ---------------[FALS0323]---------------
///   〖2次〗:01,07,★12,(3码)
/// 后期处理类的「提取 / 组合提取 / 同位提取 / 送数据中心」都读这份数据。
/// </summary>
internal static class XyFanResult
{
	/// <summary>%sXy\方案结果。</summary>
	public static string Dir
	{
		get { return XyGongshiIo.Dir("方案结果"); }
	}

	/// <summary>方案简称：源码取路径里「方案组」之后的部分、小写、去掉 .fan。</summary>
	public static string ShortName(string fanPath)
	{
		if (string.IsNullOrEmpty(fanPath)) return "未命名";
		string s = fanPath.Replace('/', '\\');
		int p = s.IndexOf("方案组", StringComparison.Ordinal);
		if (p >= 0) s = s.Substring(p + 3);
		else s = Path.GetFileName(fanPath);
		int dot = s.ToLowerInvariant().IndexOf(".fan", StringComparison.Ordinal);
		if (dot >= 0) s = s.Substring(0, dot);
		s = s.Trim('\\', ' ');
		while (s.StartsWith("\\", StringComparison.Ordinal)) s = s.Substring(1);
		return s.Length == 0 ? "未命名" : s.ToLowerInvariant();
	}

	public static string FileOf(string fanPath)
	{
		string name;
		try
		{
			name = Path.Combine(Dir, ShortName(fanPath) + ".txt");
		}
		catch (Exception)
		{
			return "";
		}
		try
		{
			string sub = Path.GetDirectoryName(name);
			if (!string.IsNullOrEmpty(sub) && !Directory.Exists(sub)) Directory.CreateDirectory(sub);
		}
		catch (Exception)
		{
		}
		return name;
	}

	/// <summary>BaocunFanganResult 48393：按位置排序插入（同期覆盖）。</summary>
	public static void Save(string fanPath, int pos, string blockText)
	{
		string path = FileOf(fanPath);
		if (pos < 1) return;
		// FALS 编号口径（见 XyFal）：写「目标期位置」= 基准行 + 1，
		// 和块里那句「方案：x 2026年第344期」是同一期（源码 BaocunFanganResult 40971-41022
		// 写 `---------------[FALS%04d]` 时传的是同一个 nPosScroll）。
		int key = XyFal.OfBase(pos);
		List<KeyValuePair<int, string>> blocks = ReadBlocks(path);
		for (int i = blocks.Count - 1; i >= 0; i--)
		{
			if (blocks[i].Key == key) blocks.RemoveAt(i);
		}
		blocks.Add(new KeyValuePair<int, string>(key, blockText ?? ""));
		blocks.Sort(delegate(KeyValuePair<int, string> x, KeyValuePair<int, string> y)
		{
			return x.Key.CompareTo(y.Key);
		});
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < blocks.Count; i++)
		{
			sb.Append("---------------[FALS").Append(blocks[i].Key.ToString("0000")).Append("]---------------\r\n");
			sb.Append(blocks[i].Value ?? "");
			if (!blocks[i].Value.EndsWith("\n", StringComparison.Ordinal)) sb.Append("\r\n");
		}
		try
		{
			File.WriteAllText(path, sb.ToString());
		}
		catch (Exception)
		{
		}
	}

	/// <summary>读回「位置 → 该期文本」。</summary>
	public static List<KeyValuePair<int, string>> ReadBlocks(string path)
	{
		List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
		if (string.IsNullOrEmpty(path) || !File.Exists(path)) return list;
		string text;
		try
		{
			text = File.ReadAllText(path);
		}
		catch (Exception)
		{
			return list;
		}
		int curPos = -1;
		StringBuilder cur = new StringBuilder();
		string[] lines = text.Replace("\r", "").Split('\n');
		for (int li = 0; li < lines.Length; li++)
		{
			string raw = lines[li];
			int mark = raw.IndexOf("[FALS", StringComparison.Ordinal);
			if (mark >= 0)
			{
				if (curPos >= 0) list.Add(new KeyValuePair<int, string>(curPos, cur.ToString()));
				cur.Length = 0;
				curPos = 0;
				for (int i = mark + 5; i < raw.Length && raw[i] >= '0' && raw[i] <= '9'; i++)
					curPos = curPos * 10 + (raw[i] - '0');
				continue;
			}
			if (curPos >= 0) cur.Append(raw).Append('\n');
		}
		if (curPos >= 0) list.Add(new KeyValuePair<int, string>(curPos, cur.ToString()));
		return list;
	}

	/// <summary>
	/// HuodeFaJieguoQianqiData 44607：取 [nPosScroll - nQishu, nPosScroll] 共 nQishu+1 期
	/// 的方案结果；只有这些期的公式类全都一致时才返回 true（源码同样要求）。
	/// </summary>
	public static bool LoadPeriods(string fanPath, int posEnd, int qishu, int year,
		out List<XyZhu> periods, out List<int> poses, out int commonCls)
	{
		periods = new List<XyZhu>();
		poses = new List<int>();
		commonCls = -1;
		int basePos = posEnd - qishu;
		if (qishu < 0 || basePos < 1) return false;

		List<KeyValuePair<int, string>> blocks = ReadBlocks(FileOf(fanPath));
		for (int i = 0; i <= qishu; i++)
		{
			periods.Add(XyFanText.Empty());
			poses.Add(basePos + i);
		}
		for (int i = 0; i < blocks.Count; i++)
		{
			// 文件里的 FALS = 目标期位置；换算回「基准行」才是 Rows 的下标（XyFal）
			int pos = XyFal.BaseOf(blocks[i].Key);
			if (pos < basePos || pos > posEnd) continue;
			// 这里就是要「自己认出类」再校验各期一致，不能给提示
			XyZhu z = XyFanText.Parse(blocks[i].Value, -1, year);
			if (z.F[XyZhu.FieldType] < 0) continue;
			periods[pos - basePos] = z;
			poses[pos - basePos] = pos;
		}

		int cls = (int)periods[0].F[XyZhu.FieldType];
		if (!XyFanText.ValidClass(cls)) return false;
		for (int i = 1; i <= qishu; i++)
		{
			if ((int)periods[i].F[XyZhu.FieldType] != cls) return false;
		}
		commonCls = cls;
		return true;
	}

	/// <summary>这个方案有没有方案结果（给「提取」类步骤判断用）。</summary>
	public static bool HasResult(string fanPath)
	{
		string path = FileOf(fanPath);
		return path.Length > 0 && File.Exists(path) && new FileInfo(path).Length > 0;
	}

	/// <summary>
	/// 「当前方案」的 .fan 路径 —— 源码 MakeFanganJieguoTiqu 48393 用的是
	/// m_strDangqianMulu + "\" + m_strDangqianWenbenXy（当前循环的目录/名称），
	/// 所以方案循环里的后期处理步骤读的是**被循环的那个方案**的结果，不是外层方案。
	/// 拼出来的路径不含「方案组」或文件不存在时退回外层方案自己的路径。
	/// </summary>
	public static string CurrentFanPath(XyFanRun run)
	{
		if (run == null) return "";
		string mulu = run.State.Mulu ?? "";
		string ming = run.State.Mingchen ?? "";
		string cur = "";
		if (mulu.Length > 0)
		{
			string dir = mulu;
			if (!dir.EndsWith("\\", StringComparison.Ordinal) && !dir.EndsWith("/", StringComparison.Ordinal)) dir += "\\";
			cur = dir + ming + ".fan";
		}
		if (cur.Length > 0 && cur.IndexOf("方案组", StringComparison.Ordinal) >= 0)
		{
			try
			{
				if (File.Exists(cur)) return cur;
			}
			catch (Exception)
			{
			}
		}
		return run.Scheme != null ? (run.Scheme.Path ?? "") : "";
	}

	// -------------------------------------------------------- TiquFanganTongwei 44720

	/// <summary>
	/// TiquFanganTongwei 44720：按 6 种模式从「方案结果的前 N 期 + 本期」里取同位。
	/// mode 0 同位 / 1 最高同位 / 2 最低同位 / 3 绝对同位 / 4 最高绝对同位 / 5 最低绝对同位。
	/// periods[0..qishu]，第 qishu 项是本期；poses 是对应的期次位置。
	/// 取不到时返回 null。
	/// </summary>
	public static XyZhu Tongwei(XyFanRun run, int cls, int dir, int qishu, int mode,
		List<XyZhu> periods, List<int> poses, out string tiquText)
	{
		tiquText = "";
		if (!XyFanText.ValidClass(cls) || periods == null || poses == null) return null;
		if (periods.Count <= qishu || poses.Count <= qishu) return null;
		int mod = XyFanText.ModOf(cls);

		// 归一化：mode < 3 用「定位」（GetXyDingweiSpecialNo 31131），否则「绝对定位」（31182）
		List<long[]> rank = new List<long[]>();
		for (int i = 0; i <= qishu; i++)
		{
			if (periods[i] == null || periods[i].F[XyZhu.FieldType] < 0) return null;
			long[] r = mode < 3 ? DingweiRank(mod, periods[i].F) : JueduiRank(mod, periods[i].F);
			if (r == null) return null;
			rank.Add(r);
		}

		XyZhu outZhu = XyFanText.Empty();
		outZhu.F[XyZhu.FieldType] = cls;
		outZhu.F[XyZhu.FieldPos] = poses[qishu];
		outZhu.F[XyZhu.FieldDir] = dir;

		int nTiqu = 0;
		if (mode == 0 || mode == 3)
		{
			// 同位：最近 qishu 期每一期都开出「同一个次数档」的球，本期就取那个次数档的取值
			long[] anGroupCi = new long[55];
			bool noFinish = true;
			for (int g = 0; g < qishu && noFinish; g++)
			{
				noFinish = false;
				long[] anDanqiCi = new long[55];
				int[] drawn = Xy56.Drawn(RowOf(run, poses[g]), cls, dir);
				for (int k = 0; k < drawn.Length; k++)
				{
					int v = drawn[k];
					if (v < 1 || v > mod) continue;
					long t = rank[g][v];
					if (t < 1 || t > mod) continue;
					if (anDanqiCi[t] >= 1) continue;
					anDanqiCi[t] = 1;
					anGroupCi[t]++;
					if (anGroupCi[t] == g + 1) noFinish = true;
					else anGroupCi[t] = 0;
				}
			}
			if (noFinish)
			{
				for (int v = 1; v <= mod; v++)
				{
					long t = rank[qishu][v];
					if (t < 1 || t > mod) continue;
					if (anGroupCi[t] != qishu) continue;
					outZhu.F[v]++;
					nTiqu++;
				}
			}
		}
		else if (mode == 1 || mode == 4)
		{
			// 最高同位：每一期开出的球都是本期次数最高的那一档，本期取最高档的取值
			int termsTw = 0;
			bool ok = true;
			for (int g = 0; g < qishu && ok; g++)
			{
				ok = false;
				long top = rank[g][1];
				for (int v = 2; v <= mod; v++)
				{
					if (top < rank[g][v]) top = rank[g][v];
				}
				int[] drawn = Xy56.Drawn(RowOf(run, poses[g]), cls, dir);
				for (int k = 0; k < drawn.Length; k++)
				{
					int v = drawn[k];
					if (v < 1 || v > mod) continue;
					if (rank[g][v] == top) { ok = true; termsTw++; break; }
				}
			}
			if (ok && termsTw == qishu)
			{
				long top = rank[qishu][1];
				for (int v = 2; v <= mod; v++)
				{
					if (top < rank[qishu][v]) top = rank[qishu][v];
				}
				for (int v = 1; v <= mod; v++)
				{
					if (rank[qishu][v] != top) continue;
					outZhu.F[v]++;
					nTiqu++;
				}
			}
		}
		else
		{
			// 最低同位：每一期开出的球都是本期次数最低的那一档
			int termsTw = 0;
			bool ok = true;
			for (int g = 0; g < qishu && ok; g++)
			{
				ok = false;
				long low = rank[g][1];
				for (int v = 2; v <= mod; v++)
				{
					if (low > rank[g][v]) low = rank[g][v];
				}
				int[] drawn = Xy56.Drawn(RowOf(run, poses[g]), cls, dir);
				for (int k = 0; k < drawn.Length; k++)
				{
					int v = drawn[k];
					if (v < 1 || v > mod) continue;
					if (rank[g][v] == low) { ok = true; termsTw++; break; }
				}
			}
			if (ok && termsTw == qishu)
			{
				long low = rank[qishu][1];
				for (int v = 2; v <= mod; v++)
				{
					if (low > rank[qishu][v]) low = rank[qishu][v];
				}
				for (int v = 1; v <= mod; v++)
				{
					if (rank[qishu][v] != low) continue;
					outZhu.F[v]++;
					nTiqu++;
				}
			}
		}

		if (nTiqu <= 0) return null;

		// 出码标记：★ = 本期特码开出，☆ = 本期平码开出（KaichuShuxingBenqi 43456）
		long[] marks = XyFanTiqu.Kaichu(run.Rows, poses[qishu], cls, dir);
		string[] names = XyFanText.Names(cls, XyFanStepExec.Year(run));
		StringBuilder sb = new StringBuilder();
		for (int v = 1; v <= mod; v++)
		{
			if (outZhu.F[v] <= 0) continue;
			if (marks[v] > 1) sb.Append('★');
			else if (marks[v] > 0) sb.Append('☆');
			sb.Append(v < names.Length && !string.IsNullOrEmpty(names[v]) ? names[v] : v.ToString("00"));
			sb.Append(',');
		}
		tiquText = sb.ToString();
		return outZhu;
	}

	private static XyVerify.Row RowOf(XyFanRun run, int pos)
	{
		if (run == null || run.Rows == null || pos < 0 || pos >= run.Rows.Count) return null;
		return run.Rows[pos];
	}

	/// <summary>定位（GetXyDingweiSpecialNo 31131）：次数去重升序后的序号，并列同名次；全一样返回 null。</summary>
	private static long[] DingweiRank(int mod, long[] a)
	{
		bool same = true;
		for (int v = 2; v <= mod; v++)
		{
			if (a[v] != a[1]) { same = false; break; }
		}
		if (same) return null;
		List<long> sorted = new List<long>();
		for (int v = 1; v <= mod; v++)
		{
			if (!sorted.Contains(a[v])) sorted.Add(a[v]);
		}
		sorted.Sort();
		long[] r = new long[55];
		for (int v = 1; v <= mod; v++) r[v] = sorted.IndexOf(a[v]) + 1;
		return r;
	}

	/// <summary>绝对定位（GetXyJueduiDingweiSpecialNo 31182）：按 次数*100+值 全序排，名次唯一。</summary>
	private static long[] JueduiRank(int mod, long[] a)
	{
		bool any = false;
		for (int v = 1; v <= mod; v++)
		{
			if (a[v] > 0) { any = true; break; }
		}
		if (!any) return null;
		List<long> keys = new List<long>();
		for (int v = 1; v <= mod; v++) keys.Add(a[v] * 100 + v);
		keys.Sort();
		long[] r = new long[55];
		for (int v = 1; v <= mod; v++) r[v] = keys.IndexOf(a[v] * 100 + v) + 1;
		return r;
	}
}

/// <summary>方案的步骤执行（每个窗口一个函数）。</summary>
internal static class XyFanStepExec
{
	// ---------------------------------------------------------------- 公用

	/// <summary>步骤的可读描述：步骤 3 目录循环类.汇总。</summary>
	public static string Desc(XyFanStep step)
	{
		if (step == null) return "步骤 ?";
		return "步骤 " + (step.Index + 1) + " " + step.ClassName + "." + step.ActionName;
	}

	/// <summary>步骤的参数文本：m_iPosPathfile 指向的目录名/文件名字串。</summary>
	public static string ParamText(XyFanRun run, XyFanStep step)
	{
		if (run == null || run.Scheme == null || step == null) return "";
		int p = step.PosPathfile;
		if (p > 0 && p < run.Scheme.Strings.Count) return RemapPath(run.Scheme.Strings[p] ?? "");
		return "";
	}

	/// <summary>步骤的查询参数表（1024 字节原始数据）。</summary>
	public static byte[] CanshuBytes(XyFanRun run, XyFanStep step)
	{
		if (run == null || run.Scheme == null || step == null) return null;
		int p = step.PosCanshu;
		if (p <= 0 || p >= run.Scheme.Params.Count) return null;
		return run.Scheme.Params[p];
	}

	/// <summary>步骤的查询参数表（1024 字节）文本。</summary>
	public static string CanshuText(XyFanRun run, XyFanStep step)
	{
		if (run == null || run.Scheme == null || step == null) return "";
		int p = step.PosCanshu;
		if (p > 0 && p < run.Scheme.Params.Count) return XyFanText.Bytes(run.Scheme.Params[p]);
		return "";
	}

	/// <summary>
	/// 方案声明的公式属性类：按方案自己的步骤顺序，第一个显式的「设置公式属性」（窗口1 动作 23）
	/// 或「设置文本公式属性」（动作 43）给定的类；方案没有显式声明返回 -1。
	///
	/// 只用于「这一步自己既没有设置块、也没有可继承的窗口设置」时的缺省类（见 Settings 最后兜底）。
	/// 取第一个而不是最后一个：「加减公式属性」这类步骤写在方案末尾（例
	/// 查询分公式分12肖排列模型的最后一步是「加减公式属性 1位」），取最后会把类算成 3+1=尾数类。
	/// </summary>
	public static int DeclaredClass(XyFanScheme scheme)
	{
		if (scheme == null || scheme.Flat == null) return -1;
		foreach (XyFanStep s in scheme.Flat)
		{
			if (s == null || s.Window != 1) continue;
			if (s.WorkType == 23)
			{
				if (XyFanText.ValidClass(s.WorkHelp1)) return s.WorkHelp1;
			}
			else if (s.WorkType == 43)
			{
				string name = "";
				if (s.PosPathfile > 0 && s.PosPathfile < scheme.Strings.Count) name = (scheme.Strings[s.PosPathfile] ?? "").Trim();
				int cls = XyClassValue.IndexOf(name);
				if (XyFanText.ValidClass(cls)) return cls;
			}
		}
		return -1;
	}

	/// <summary>
	/// 步骤的窗口设置值。源码每个窗口的 ChuliFanganWindowN 都会：
	///   xiazhuXySet = m_XySetValueDA1[m_iPosXySetValue];
	///   xiazhuXySet.m_nfield[1] = 当前方向; xiazhuXySet.m_nfield[10] = 当前期次;
	/// 没有设置值时就沿用本版「设置类步骤」存下来的那一份。
	/// </summary>
	public static XyZhu Settings(XyFanRun run, XyFanStep step)
	{
		XyZhu z = null;
		bool fromFan = step != null && run != null && run.Scheme != null
			&& step.PosXySetValue > 0 && step.PosXySetValue < run.Scheme.SetValues.Count;
		// ① 本步之前已经用「设置窗口N的控件值」（动作1）载入过这个窗口：
		//    源码里 m_anXyNThird 就是**按步骤顺序**维护的活状态（动作1 整份覆盖，
		//    动作 20..45 就地改它），后续步骤只读它，**不会再去看自己那份 .fan 设置块**。
		//    原来这里先看步骤自带块，等于把「还没轮到的设置」提前拿来用，
		//    已载入块里的取值（尤其是属性类/期数）反而被顶掉。
		bool loaded = run != null && run.State != null && step != null
			&& step.Window >= 0 && step.Window < run.State.WinSet.Length
			&& run.LoadedWindows.Contains(step.Window);
		if (loaded)
		{
			z = run.State.WinSet[step.Window].Clone();
			run.State.SetSource = "窗口" + step.Window + "继承";
		}
		if (z == null && fromFan)
		{
			// .fan 里这个步骤自己的「窗口设置」
			z = run.Scheme.SetValues[step.PosXySetValue].Clone();
			if (run != null && run.State != null) run.State.SetSource = "步骤自带设置#" + step.PosXySetValue;
		}
		else if (z == null && run != null && step != null && step.Window >= 0 && step.Window < run.State.WinSet.Length
			&& run.LoadedWindows.Contains(step.Window))
		{
			// 方案里「窗口设置」步骤写进来的那份（同样来自 .fan）
			z = run.State.WinSet[step.Window].Clone();
			run.State.SetSource = "窗口" + step.Window + "继承";
		}
		if (z == null && run != null && run.Scheme != null && step != null && run.Scheme.Flat != null)
		{
			// 按方案的真实顺序继承：找「同一个窗口、排在当前步骤之前、最近的那一次设置」。
			// 桌面版每个窗口各有一份 m_XySetValueDA1，这里用它所在窗口的上一份，
			// 而不是拿方案里最后一份去顶替（那样多个窗口会共用同一份，看起来像写死）。
			XyFanStep best = null;
			foreach (XyFanStep q in run.Scheme.Flat)
			{
				if (q == null || q.Index >= step.Index) continue;
				if (q.Window != step.Window) continue;
				if (q.PosXySetValue <= 0 || q.PosXySetValue >= run.Scheme.SetValues.Count) continue;
				if (best == null || q.Index > best.Index) best = q;
			}
			if (best != null)
			{
				z = run.Scheme.SetValues[best.PosXySetValue].Clone();
				if (run.State != null)
				{
					run.State.SetSource = "按方案顺序继承步骤" + (best.Index + 1) + "的设置#" + best.PosXySetValue;
				}
			}
		}
		// 方案还没跑到「设置窗口N的控件值」（动作1）、也没有任何动作20..45 改过窗口N 的状态时，
		// 走**源码的默认值**，不能拿方案里后面那份设置块顶替：桌面每个窗口的「窗口设置」是一份
		// 运行状态（m_anXy1Third），只有动作1 会用 m_XySetValueDA1[m_iPosXySetValue] 覆盖它，
		// 动作20..45（含 23 设置公式属性）改的也是这份运行状态
		// （FanganXy.cpp:2044-2058 设置状态；FanganXy.cpp:2065-2066 其它动作才把状态抄进
		//  m_anXy1Second；初始值是 FanganXy.cpp:1505-1557 ChushihuaDuizanCaozuo 的默认值）。
		// 例：查询分公式分12肖排列模型的第 3 步「幸运妹妹同位」排在设置#1（第 4 步）之前，
		// 逍遥这步用的是默认值（属性=单特类[模49]、二项、连对10期、左0 右0、无附加数值），
		// 命中 0 条公式；以前这里回落成设置#1（属性=肖位类[模12]、排除相同 1/15、带附加数值、
		// 对错期数 3/1/12…），多命中 5 条、多上交 1 项，把「牛」抬高 1 次、12 肖排列整体错档。
		if (z == null && run != null && step != null)
		{
			XyZhu def = DefaultWinSet(step.Window);
			if (def != null)
			{
				z = def;
				run.State.SetSource = "←方案还没载入窗口" + step.Window + "设置，用源码默认值";
			}
		}
		if (z == null && run != null && run.State != null && step != null
			&& step.Window >= 0 && step.Window < run.State.WinSet.Length)
		{
			// 最终兜底：用本期的窗口默认状态（ChushihuaDuizanCaozuo 1505-1739），
			// 不再「回落方案里最后一份有效设置块」——源码里没有这种回落，
			// 那会把后面步骤的设置提前套到前面的步骤上（属性类/期数/排除相同都会错位）。
			z = run.State.WinSet[step.Window].Clone();
			run.State.SetSource = "←本期窗口" + step.Window + "默认状态（源码默认值）";
		}
		if (z == null) z = new XyZhu();
		z.F[1] = run.State.Dir;
		z.F[10] = run.State.Pos;
		return z;
	}

	/// <summary>
	/// 窗口设置的**源码初始值**：FanganXy.cpp:1469 ChushihuaDuizanCaozuo（1505-1557）——
	/// 方案开算前把每个窗口的「窗口设置」状态清零再填默认值；只有「设置窗口N的控件值」
	/// （动作1）会用 .fan 里的设置块覆盖它。所以方案里第一个动作1 之前的步骤读到的就是这套。
	/// 目前只移植窗口1（其它窗口的默认值在源码里另有一段，用到时再补）。
	/// </summary>
	public static XyZhu DefaultWinSet(int window)
	{
		if (window != 1) return null;
		XyZhu z = XyFanText.Empty();
		z.F[1] = 6;                       // 计算方向（每期开始时按方案当前方向重写）
		z.F[5] = 10;                      // 排除相同公式的期数
		z.F[6] = 1;                       // 公式项数 - 1（源码 [6]=1 → 2 项）
		z.F[12] = 10;                     // 历史分析期数
		z.F[20] = 1000;                   // 需要找到的公式条数（[34] 为 0 时不生效）
		z.F[21] = 0; z.F[22] = 1;         // 各级对错模式：奇数位 0、偶数位 1
		z.F[23] = 0; z.F[24] = 1;
		z.F[25] = 0; z.F[26] = 1;
		z.F[27] = 0; z.F[28] = 1;
		z.F[29] = 0; z.F[30] = 1;
		z.F[31] = 0; z.F[32] = 1;
		for (int i = 0; i < 12; i++) z.F[41 + i] = 10;   // 各级对错期数
		// 其余（[0] 球序、[2] 级别、[3] 属性=单特类、[4] 排除相同、[33] 右界、[53] 左界…）保持 0
		return z;
	}

	/// <summary>加载步骤的窗口设置值到 State.WinSet[窗口]，对应 ChuliFanganWindowN 的 workType==1 分支。</summary>
	public static bool LoadSettings(XyFanRun run, XyFanStep step)
	{
		if (step.PosXySetValue <= 0 || step.PosXySetValue >= run.Scheme.SetValues.Count)
		{
			run.Gaps.Add(Desc(step) + "：没有找到窗口" + step.Window + "的设置数据（m_iPosXySetValue="
				+ step.PosXySetValue + "，方案里只有 " + run.Scheme.SetValues.Count + " 组）");
			return false;
		}
		XyZhu z = run.Scheme.SetValues[step.PosXySetValue].Clone();
		z.F[1] = run.State.Dir;
		z.F[10] = run.State.Pos;
		run.State.WinSet[step.Window] = z;
		run.LoadedWindows.Add(step.Window);
		run.Notes.Add(Desc(step) + "：窗口" + step.Window + "设置已载入（设置#"
			+ step.PosXySetValue + "，属性=" + (int)z.F[ClassFieldOf(step.Window) > 0 ? ClassFieldOf(step.Window) : 3] + "）");
		return true;
	}

	/// <summary>
	/// 公式属性类：窗口1 取 [3]、窗口4 取 [4]；两者都没有时，取方案里已载入的窗口1 设置
	/// （那也是方案自己的参数，不是界面默认值）；方案完全没给时才按**源码默认值**
	/// （DefaultWinSet 的 [3]=0 = 单特类）算，并记一条执行说明——绝不退到界面下拉/记忆值。
	///
	/// 「界面 → ctx.ClassIdx」只属于单窗口「公式查询」页（WorkbenchPage.BuildContext），
	/// 方案运算这条链（XyFanganOps.ComputeInner）不接收外部属性类。
	/// </summary>
	public static int ClassOf(XyFanRun run, XyFanStep step, XyZhu sv)
	{
		int cls = -1;
		// 属性类在源码里是「窗口设置状态」的一个字段，各窗口位置不同（都是 m_anXyNThird[m]）：
		//   窗口1 m_anXy1Third[3]  —— 1513 判断自定义属性；动作 23/43 写它（40641/40649）
		//   窗口4 m_anXy4Third[4]  —— 1632 转换属性；41186-41196 写它
		//   窗口8 m_anXy8Third[3]  —— 1702 公式计算属性
		// 窗口2/3/5/6/7/9 的设置块里**没有**结果属性类：
		//   窗口2 的 [21] 是「属性组合框」，只用于生成公式（25449 gongshit.m_nType），
		//   公式挑选/验证的结果类来自被挑公式自己的标注 + HebinXyDuoleixingTongji 42874。
		// 优先级（用户口径 + 源码状态模型）：
		//   ① 本步之前最近一次「设置公式属性」写进状态的值（动作 23 写的就是 WinSet[1][3]）
		//   ② 当前已载入的窗口设置块（动作 1 把 .fan 设置块整份写进 WinSet[N]）
		//   ③ 源码默认（ChushihuaDuizanCaozuo 1505-1739）
		// ①②在源码里是同一个对象（先载入块、再被设置动作改），所以「活状态」优先读，其次才是
		// 步骤自带的 .fan 块，最后才是窗口1 的显式设置；不再因为没有显式步骤就提前丢状态退默认。
		int wfield = ClassFieldOf(step.Window);
		if (wfield > 0 && run != null && run.State != null && step.Window >= 0
			&& step.Window < run.State.WinSet.Length && run.State.WinSet[step.Window] != null)
		{
			int v = (int)run.State.WinSet[step.Window].F[wfield];
			if (XyFanText.ValidClass(v)) cls = v;
		}
		if (sv != null)
		{
			if (wfield > 0)
			{
				int v = (int)sv.F[wfield];
				if (XyFanText.ValidClass(v) && !XyFanText.ValidClass(cls)) cls = v;
			}
		}
		if (!XyFanText.ValidClass(cls) && run != null && run.State != null && run.State.WinSet[1] != null)
		{
			int v = (int)run.State.WinSet[1].F[3];
			if (XyFanText.ValidClass(v)) cls = v;
		}
		if (!XyFanText.ValidClass(cls) && run != null && run.State != null && XyFanText.ValidClass(run.State.LastClass))
		{
			// 本期这份设置里没写类：沿用方案里上一次确定过的类（桌面是 m_XySetValueDA1 常驻，
			// 不会每期变一次；不这么做循环里会出现「这一期单特、下一期二四余」）
			cls = run.State.LastClass;
			string note0 = "公式属性：本期设置没给出，沿用上次的类 " + cls;
			if (!run.Notes.Contains(note0)) run.Notes.Add(note0);
		}
		// 公式挑选的类不看设置块：源码 54604→42874 由被挑公式的类合并决定（HebinXyDuoleixingTongji）。
		// 这一步自己已经算出了那个类（XyW2Pick.LastResultClass，就在本次 Func 调用里），
		// 诊断和解析提示都该用它：否则窗口2 前面没有「窗口1设置」时这里会显示成「单特类」，
		// 看起来像退回了默认（公式挑选2.fan 的 4/6/8… 步就是这个显示）。
		if (step != null && step.Window == 2 && XyW2Pick.LastResultClass >= 0
			&& XyFanText.ValidClass(XyW2Pick.LastResultClass) && IsPickFormulaAction(step.ActionName))
		{
			cls = XyW2Pick.LastResultClass;
		}
		if (!XyFanText.ValidClass(cls))
		{
			// 方案里一处设置都没给出属性类：按源码默认（DefaultWinSet [3]=0 = 单特类）。
			// **不再退到 run.ClassIdx / 界面记忆**：方案运算只认方案自己的设置。
			cls = 0;
		}
		if (run != null && run.Notes != null && run.PlanClass < 0 && cls == 0 && wfield > 0)
		{
			// 只有「设置块里有属性类字段」的窗口才可能真的算错类（窗口1 [3] / 窗口4 [4] / 窗口8 [3]）。
			// 明确说一句，避免「明明想算生肖/肖位，结果悄悄按 49 码算」。
			string head1 = "公式属性：方案里没有「设置公式属性」步骤";
			bool said = false;
			for (int i = 0; i < run.Notes.Count && !said; i++)
			{
				if (run.Notes[i] != null && run.Notes[i].StartsWith(head1, StringComparison.Ordinal)) said = true;
			}
			if (!said)
			{
				run.Notes.Add(head1 + "，属性类只能按方案窗口1设置/源码默认（单特类 0，49 码）计算"
					+ "；要按生肖/肖位算，请在方案里加这一步");
			}
		}
		if (!XyFanText.ValidClass(cls)) cls = 0;
		if (run != null && run.State != null && XyFanText.ValidClass(cls)) run.State.LastClass = cls;
		// 诊断：把每一步最终用的类记进执行说明，方便和桌面结果比对
		if (run != null && run.Notes != null && step != null)
		{
			string src = run.State != null ? run.State.SetSource : null;
			string dn = "第" + (step.Index + 1) + "步 " + XyClassValue.NameOf(cls)
				+ "（设置#" + step.PosXySetValue + (string.IsNullOrEmpty(src) ? "" : "，" + src) + "）";
			// 同一步可能被问两次（公式挑选先按设置块给一次「单特类」、算完再按公式自身类给「肖位类」），
			// 只对「公式挑选」这类步骤留最后那条；其它步骤每次的说明可能对应不同设置状态，不能删。
			if (IsPickFormulaAction(step.ActionName))
			{
				string prefix = "第" + (step.Index + 1) + "步 ";
				for (int i = run.Notes.Count - 1; i >= 0; i--)
				{
					if (run.Notes[i] != null && run.Notes[i] != dn
						&& run.Notes[i].StartsWith(prefix, StringComparison.Ordinal))
					{
						run.Notes.RemoveAt(i);
					}
				}
			}
			if (!run.Notes.Contains(dn)) run.Notes.Add(dn);
		}
		return cls;
	}

	/// <summary>
	/// 各窗口设置块（m_anXyNThird）里「属性类」的下标；0 = 该窗口没有这个字段。
	/// 源码出处：窗口1 [3] 判断自定义属性（1513，动作 23 写 40641/40649）；
	/// 窗口4 [4] 转换属性（1632，动作 41186-41196）；窗口8 [3] 公式计算属性（1702）。
	/// 窗口2 [21] 是「属性组合框」，只用于**生成**公式（25449 gongshit.m_nType），
	/// 不是公式挑选/验证的结果类。
	/// </summary>
	public static int ClassFieldOf(int window)
	{
		switch (window)
		{
			case 1: return 3;
			case 4: return 4;
			case 8: return 3;
			default: return 0;
		}
	}

	/// <summary>这一步是不是「公式挑选」三档（动作码 2015/2016/2017）。</summary>
	private static bool IsPickFormulaAction(string name)
	{
		if (string.IsNullOrEmpty(name)) return false;
		// FanNames 里的动作名带前导点（例：".公式挑选(%s) "），先去掉再比
		string s = name.Trim().TrimStart('.', ' ', '　');
		return s.StartsWith("公式挑选", StringComparison.Ordinal)
			|| s.StartsWith("球模公式挑选", StringComparison.Ordinal)
			|| s.StartsWith("区域公式挑选", StringComparison.Ordinal);
	}

	/// <summary>期数：按窗口的设置值取（窗口1 [12]、窗口2 [37]、窗口3 [9]、窗口6 [12]）。</summary>
	public static int TermsOf(XyFanRun run, XyFanStep step, XyZhu sv)
	{
		int[] field = new int[10];
		field[1] = 12;    // m_anXy1Third[12] 历史分析期数
		field[2] = 37;    // m_anXy2Third[37] 查询/验证期数
		field[3] = 9;     // m_anXy3Third[9]  批量窗口期数
		field[6] = 12;    // m_anXy6Third[12] 分析期数
		int f = (step.Window >= 0 && step.Window < field.Length) ? field[step.Window] : 0;
		if (f > 0 && sv != null)
		{
			int v = (int)sv.F[f];
			if (v > 0) return v;
		}
		if (step.Window == 2 && step.WorkType >= 2 && step.WorkType <= 7 && step.WorkHelp1 > 0) return step.WorkHelp1;
		int fallback = run.Terms > 0 ? run.Terms : 10;
		string note = "期数：窗口" + step.Window + " 的方案设置里没有给出，退用默认 " + fallback;
		if (!run.Notes.Contains(note)) run.Notes.Add(note);
		return fallback;
	}

	public static int Year(XyFanRun run)
	{
		int pos = run.State.Pos;
		if (run.Rows != null && pos >= 0 && pos < run.Rows.Count) return run.Rows[pos].Year;
		return DateTime.Now.Year;
	}

	/// <summary>窗口 N 的输入框（原版窗口2 读 21、窗口3 读 31、窗口4 读 41、窗口5 读 51、窗口6 读 61）。</summary>
	public static int InBox(int window)
	{
		switch (window)
		{
			case 2: return 21;
			case 3: return 31;
			case 4: return 41;
			case 5: return 51;
			case 6: return 61;
			case 7: return 71;
			default: return 0;
		}
	}

	/// <summary>窗口 N 的结果框。</summary>
	public static int OutBox(int window)
	{
		switch (window)
		{
			// 窗口1 的查询结果写文本框 12（MakeXy1ChaXun 19444/19527/19660/19743 都是
			// AddXyRicheditTextFromTmp(12,...)）。原来这里写 21，导致方案里常见的
			// 「文本框内容添到另一文本框 12→31」永远拷到空文本，分公式只能退回用上一步输出的文本。
			case 1: return 12;
			case 2: return 22;
			case 3: return 32;
			case 4: return 42;
			case 5: return 52;
			case 6: return 62;
			default: return 0;
		}
	}

	/// <summary>读输入框；为空时退回最近一次步骤输出（原版靠基本操作类步骤搬框）。</summary>
	public static string InputOf(XyFanRun run, int window, string what)
	{
		// 分组功能（窗口6）读的是「查询结果」，不是自己上一次的输出：
		// 方案的 5 个「分组提取(定位=N)」都吃同一份查询结果，
		// 如果让它读窗口6自己的输出框，第一个提取写进去之后，第二个开始就拿到结果文本 →
		// 报「输入框里没有可用的公式」。
		if (what != null && what.IndexOf("分组", StringComparison.Ordinal) >= 0)
		{
			int qbox = OutBox(1);
			if (qbox > 0)
			{
				string q = run.State.Get(qbox);
				if (q.Length > 0) return q;
			}
		}
		int box = InBox(window);
		if (box > 0)
		{
			string s = run.State.Get(box);
			if (s.Length > 0) return s;
		}
		if (run.State.LastText.Length > 0)
		{
			string note = "步骤取输入文本：" + what + " 的输入框为空，改用最近一次步骤输出的文本";
			if (!run.Notes.Contains(note)) run.Notes.Add(note);
			return run.State.LastText;
		}
		return "";
	}

	private static XyFuncContext MakeCtx(XyFanRun run, XyFanStep step, XyZhu sv, string input, string paramText)
	{
		XyFuncContext c = new XyFuncContext();
		c.Rows = run.Rows != null ? run.Rows : new List<XyVerify.Row>();
		int end = 0;
		// 方案内每一步的基准期就是当前循环期次 State.Pos（电脑端 [FALSnnnn] 同义）。
		// 曾经为了绕开 ChaXunMulti 的尾部截断在这里 +1，截断修好后必须退回 0：
		// +1 会让最后两块落到同一行，338/339 两期就永远对不上。
		int bump = 0;
		if (run.Rows != null && run.Rows.Count > 0)
			end = Math.Min(Math.Max(0, run.State.Pos + bump), run.Rows.Count - 1);
		c.EndIndex = end;
		if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
		{
			try
			{
				System.Console.Error.WriteLine("[ctx] StatePos=" + run.State.Pos + " bump=" + bump
					+ " end=" + end + " rows=" + run.Rows.Count + " step=" + (step == null ? "null" : step.ActionName));
			}
			catch
			{
			}
		}
		c.Dir = XyW2Engine.NormDir(run.State.Dir);
		c.Input = input == null ? "" : input;
		try { c.TextParam = XyFanStepExec.ParamText(run, step); } catch { c.TextParam = ""; }
		try { c.Setting = sv == null ? null : sv.F; } catch { c.Setting = null; }
		c.ClassIdx = ClassOf(run, step, sv);
		c.Terms = TermsOf(run, step, sv);
		c.ParamA = step.WorkHelp1;
		c.ParamB = step.WorkHelp2;
		c.ParamAText = paramText == null ? "" : paramText;
		c.ParamBText = c.ParamAText;
		c.Left = XyFanText.Clamp((int)sv.F[XyZhu.FieldLeft], 0, 49);
		c.Right = XyFanText.Clamp((int)sv.F[XyZhu.FieldRight], 0, 49);
		// 球序：按方案取值。步骤自带设置值块就用它；否则用该窗口已被方案载入的设置；
		// 再不行才退到方案里窗口1 的设置（球序是方案级参数），最后才用默认值并记录说明。
		bool sortKnown = step.PosXySetValue > 0
			|| (run != null && run.LoadedWindows != null && run.LoadedWindows.Contains(step.Window));
		if (sortKnown)
		{
			c.SizeOrder = sv.F[0] != 0;
		}
		else if (run.State != null && run.State.WinSet[1] != null)
		{
			c.SizeOrder = run.State.WinSet[1].F[0] != 0;
			string noteS = "球序：窗口" + step.Window + " 的设置里没有，按方案窗口1 的球序（"
				+ (c.SizeOrder ? "升球序" : "落球序") + "）计算";
			if (!run.Notes.Contains(noteS)) run.Notes.Add(noteS);
		}
		else
		{
			c.SizeOrder = false;
			string noteS = "球序：方案里没有给出，退用默认（落球序）";
			if (!run.Notes.Contains(noteS)) run.Notes.Add(noteS);
		}
		c.Note = "方案" + Desc(step);
		return c;
	}

	/// <summary>
	/// 调一个已注册功能，把结果文本当成本步骤的输出，并把文本里的〖N次〗统计解析回次数数组。
	/// 功能名没注册 → 给出具体缺口（哪个动作码、要哪个功能）。
	/// </summary>
	public static bool Call(XyFanRun run, XyFanStep step, string name, string input, string paramText, out string text)
	{
		text = "";
		XyZhu sv = Settings(run, step);
		XyFuncContext c = MakeCtx(run, step, sv, input, paramText);
		// QFAPP_STEPLOG=1：把「这一步调的是哪个功能函数」打到 stderr，用来定位慢在哪
		try
		{
			if (Environment.GetEnvironmentVariable("QFAPP_STEPLOG") == "1")
				Console.Error.WriteLine("[step] " + Desc(step) + " → func=" + name + " window=" + step.Window
					+ " worktype=" + step.WorkType + " h1=" + step.WorkHelp1 + " h2=" + step.WorkHelp2);
		}
		catch
		{
		}
		System.Diagnostics.Stopwatch swCall = System.Diagnostics.Stopwatch.StartNew();
		string result = XyFuncRegistry.Run(name, c);
		swCall.Stop();
		// 每一步的「输入字数 → 输出字数 → 用时」都记一笔：手机端某个方案在中间某步断了，
		// 详细内容里一眼就能看出是哪一步把数据丢了 / 哪一步慢。
		try
		{
			run.Trace.Add(string.Format("{0}：输入 {1} 字 → 输出 {2} 字，用时 {3} ms",
				Desc(step), (input ?? "").Length, (result ?? "").Length, swCall.ElapsedMilliseconds));
			// 逐步对比：把每一步的原始输出落盘，和原版逍遥逐步核对用
			string dumpDir = Environment.GetEnvironmentVariable("QFAPP_DUMPDIR");
			if (!string.IsNullOrEmpty(dumpDir))
			{
				try
				{
					if (!System.IO.Directory.Exists(dumpDir)) System.IO.Directory.CreateDirectory(dumpDir);
					string fn = System.IO.Path.Combine(dumpDir,
						string.Format("步骤{0:00}-{1}-期{2}.txt", step.Index + 1,
							(string.IsNullOrEmpty(name) ? "func" : name), step.Index + 1));
					System.IO.File.WriteAllText(fn, (result ?? ""), new System.Text.UTF8Encoding(false));
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		if (result == null)
		{
			run.Gaps.Add(Desc(step) + "：动作码 0x" + step.WorkType.ToString("X")
				+ " 要调用功能「" + name + "」，但 XyFuncRegistry 里没有这个功能名");
			return false;
		}
		if (result.Length == 0) result = "（" + name + " 没有输出）";
		text = result;
		try
		{
			run.Trace.Add(string.Format("{0}：输入 {1} 字 → 输出 {2} 字",
				Desc(step), (input ?? "").Length, (result ?? "").Length));
		}
		catch
		{
		}
		return true;
	}

	/// <summary>调功能 → 解析次数数组 → 套本步骤的提取方式 → 存进本步骤的数据空间。</summary>
	public static bool Func(XyFanRun run, XyFanStep step, string name, string input, string paramText)
	{
		string text;
		if (!Call(run, step, name, input, paramText, out text)) return false;
		// 成败只看功能的返回值（XyFuncStatus = 源码 nRet）。结果 0 条也算成功。
		if (XyFuncStatus.Failed)
		{
			run.Gaps.Add(Desc(step) + " 失败：" + FirstLine(text));
			return false;
		}
		// 带上本步骤配置的公式属性：有些功能（区域/球模查询、各类统计）的输出表头不写类名，
		// 只靠「〖1354次〗:★2尾」这种值名很难反推类，猜错就整段次数归零。
		int hint = ClassOf(run, step, Settings(run, step));
		// 「公式挑选」的类由它自己算（源码 54604→42874 把 HebinXyDuoleixingTongji 的类写进
		// XIAZHU.m_nfield[54]），不是步骤设置里的属性；照抄它交回来的那个类。
		if ((name == "公式挑选" || name == "球模公式挑选" || name == "区域公式挑选")
			&& XyW2Pick.LastResultClass >= 0)
		{
			hint = XyW2Pick.LastResultClass;
		}
		XyZhu z = XyFanText.Parse(text, hint, Year(run));
		return Store(run, step, text, z);
	}

	/// <summary>
	/// 方案里常写 Windows 绝对路径（D:\六合公式库）。iOS 沙盒没这个盘，映射到 XY\公式库\&lt;目录名&gt;，
	/// 保证这一步能像桌面一样把公式库生成出来，而不是整期「计算结果出错」。
	/// </summary>
	private static string RemapPath(string text)
	{
		if (string.IsNullOrEmpty(text)) return "";
		string s = text;
		try
		{
			s = System.Text.RegularExpressions.Regex.Replace(s, @"[A-Za-z]:[\\/][^\s，,；;]*", delegate (System.Text.RegularExpressions.Match m)
			{
				string raw = m.Value.TrimEnd('\\', '/');
				// 原路径在本机存在（Windows 上直接跑桌面方案做对照时）就用原路径，
				// 逍遥那套方案大量用「D:\逍遥\...\方案组\9肖」这种目录驱动，映射进沙盒就找不到文件了。
				// iOS 上这些盘符永远不存在，仍走下面的映射。
				try
				{
					if (System.IO.File.Exists(raw) || System.IO.Directory.Exists(raw)) return raw;
				}
				catch
				{
				}
				// 保留盘符后面的整段相对路径：D:\六合公式库\a.txt → XY\公式库\六合公式库\a.txt
				string rel = raw.Length > 2 ? raw.Substring(2) : "";
				rel = rel.Replace('\\', '/').TrimStart('/');
				if (rel.Length == 0) rel = "公式库";
				return Path.Combine(XyDirs.LibDir, rel.Replace('/', Path.DirectorySeparatorChar));
			});
		}
		catch
		{
		}
		return s;
	}

	/// <summary>
	/// 步骤成败：**只看功能的返回值**（<see cref="XyFuncStatus"/> = 源码 nRet），
	/// 不再看输出文本里有没有某个词。源码 FanganXy.cpp:2625 ComputeStep → ChuliFanganWindowN
	/// → HandleFangangTiaojianInN → MakeXy… 的返回值才决定成败：
	///   nRet = 1：参数/文件/输入合法、算完了（**0 条结果也算成功**，见 54641 / 19536）；
	///   nRet = 0：参数不成立、文件打不开、条件解析不出来、期次位置不对、抛异常。
	/// 「挑选了 0 条」这类空结果由 ComputeStep 记一行 [空] 诊断，不写成失败。
	/// </summary>

	private static string FirstLine(string text)
	{
		if (string.IsNullOrEmpty(text)) return "";
		string s = text.Replace("\r", "").Trim();
		int i = s.IndexOf('\n');
		string head = i > 0 ? s.Substring(0, i).Trim() : s;
		string rest = i > 0 ? s.Substring(i + 1).Trim() : "";
		if (rest.Length > 0)
		{
			int j = rest.IndexOf('\n');
			string second = j > 0 ? rest.Substring(0, j).Trim() : rest;
			if (second.Length > 0) head = head + " / " + second;
		}
		return head.Length > 160 ? head.Substring(0, 160) + "…" : head;
	}

	/// <summary>
	/// 公式查询类步骤：MakeXy1ChaXun 19343 / MakeXy1ChaXunDawei 19552 在函数内部还会对
	/// 查到的公式做一次「本期结果值统计」再 TiquTiaojianData（19455 / 19671）。
	/// 本版查询功能输出的是公式清单 + 统计文本；如果里面没有〖N次〗行，就按「批量」的口径
	/// （MakeXy3NewFilePiliang 28045：逐条算本期结果值再分类统计）补一份次数数组。
	/// </summary>
	/// <summary>
	/// 窗口1「公式输出选择」([13]) 的文本框落点：3→61、4→31、5→21（MakeXy1ChaXun 19385-19398），
	/// 且只在「公式显示选择」([8]) &lt; 4 时才走这条路（CalXy1DataNew 37420 的 nShowSaveModeGs &lt; 4）。
	///
	/// 源码用 AddXyRicheditTextFromTmp —— **追加**，不是覆盖：循环里每跑一次查询，就把本次的公式
	/// 清单接到同一个框尾上。窗口2「公式挑选」读的正是这一整框（BaseData.cpp 40891 固定读 21），
	/// 所以循环 N 次后它看到的是 N 次查询的公式总量。这是逍遥「多期累加」方案的量级来源：
	/// 我们原来只把「最近一次输出」喂给公式挑选，等于每次只看一轮，总量就少了一个数量级。
	/// </summary>
	private static void AppendFormulaBox(XyFanRun run, XyFanStep step, string name)
	{
		if (name != "查询" && name != "球模查询" && name != "区域查询") return;   // 只有 MakeXy1ChaXun 这一支
		string ftxt = W1Run.LastFormulaText;
		if (string.IsNullOrEmpty(ftxt)) return;
		XyZhu sv = Settings(run, step);
		int showMode = (int)sv.F[8];
		if (showMode < 0 || showMode > 7 || showMode == 6) showMode = 4;
		else if (showMode == 7) showMode = 3;
		if (showMode >= 4) return;      // 公式不进框（只显示 / 只存库）
		int showSel = (int)sv.F[13];
		if (showSel < 3 || showSel > 5) return;
		int box = showSel == 3 ? 61 : (showSel == 4 ? 31 : 21);
		run.State.Append(box, ftxt);
		run.State.LastBox = box;
		if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
		{
			try
			{
				Console.Error.WriteLine("[fbox] 步骤" + step.Index + " 公式清单追加到文本框" + box
					+ " 本次" + CountLines(ftxt) + "行，框内累计" + CountLines(run.State.Get(box)) + "行");
			}
			catch
			{
			}
		}
	}

	private static int CountLines(string s)
	{
		if (string.IsNullOrEmpty(s)) return 0;
		int n = 0;
		for (int i = 0; i < s.Length; i++) if (s[i] == '\n') n++;
		return n + 1;
	}

	public static bool QueryFunc(XyFanRun run, XyFanStep step, string name, string paramText)
	{
		string text;
		if (!Call(run, step, name, "", paramText, out text)) return false;
		// 查询把「公式清单」追加进 61/31/21 号文本框（MakeXy1ChaXun 19385-19398 + 37420-37444）
		AppendFormulaBox(run, step, name);
		// 查询类同样只认功能的返回值（XyFuncStatus = nRet）：
		// MakeXy1ChaXun 只要跑完就 return 1，查到 0 条公式也算成功（19536）。
		if (XyFuncStatus.Failed)
		{
			run.Gaps.Add(Desc(step) + " 失败：" + FirstLine(text));
			return false;
		}
		int year = Year(run);
		// 历史分析：一次查询会带出 N 期明细，原版整表 SendDataCeterDuoqi（BaseData.cpp 19533）
		if (step.ResultMake == 14)
		{
			int qcls0 = ClassOf(run, step, Settings(run, step));
			List<XyZhu> periods = XyFanText.ParseAll(text, qcls0, year, run.Rows);
			if (periods.Count > 0)
			{
				run.State.DataCenter.Clear();
				int qcls = ClassOf(run, step, Settings(run, step));
				// 只留公式行给批量（去掉表头/统计行），否则批量算不出次数
				StringBuilder ftxt = new StringBuilder();
				foreach (string ln in (text ?? "").Split('\n'))
				{
					string t2 = ln.Trim();
					if (t2.Length < 6) continue;
					if (t2.IndexOf('〖') >= 0) continue;
					if (t2.StartsWith("方案")) continue;
					if (t2.IndexOf('[') >= 0 && t2.IndexOf(']') > 0) ftxt.Append(t2).Append('\n');
				}
				string fonly = ftxt.Length > 0 ? ftxt.ToString() : text;
				for (int i = 0; i < periods.Count; i++)
				{
					XyZhu pz = periods[i];
					pz.F[XyZhu.FieldDir] = run.State.Dir;
					if ((int)pz.F[XyZhu.FieldPos] < 0) pz.F[XyZhu.FieldPos] = run.State.Pos;
					if (XyFanText.ValidClass(qcls)) pz.F[XyZhu.FieldType] = qcls;
					if (i == 0) run.Notes.Add("查询直送数据中心：" + periods.Count + " 条，qcls=" + qcls);
					// 次数数组优先用**本次查询自己算出来的 〖N次〗统计**（ParseAll 解析结果）。
					// 源码直送数据中心送的就是本步的 anTongjiData（CalXy1DataNew 37353 对每个合格
					// 公式 nResult 累加），不是另跑一遍批量。这里原来无条件用「批量」重算覆盖，
					// 而批量是另一条口径（球序/公式类/期次都可能不同），次数数组整张错位：
					// 49码排列模型 实测名次表 49 档只有 1 档相同。批量只作兜底（解析不出次数时才用）。
					bool pzEmpty = true;
					try
					{
						int modpz = XyClassValue.ModOf((int)pz.F[XyZhu.FieldType]);
						if (modpz <= 0) modpz = 49;
						for (int vv = 1; vv <= modpz && vv < pz.F.Length; vv++)
						{
							if (pz.F[vv] != 0) { pzEmpty = false; break; }
						}
					}
					catch { pzEmpty = true; }
					try
					{
						if (pzEmpty)
						{
							int pzp = (int)pz.F[XyZhu.FieldPos];
							XyFuncContext cb = new XyFuncContext();
							cb.Rows = run.Rows != null ? run.Rows : new List<XyVerify.Row>();
							int qoff = 0;
							try { int.TryParse(Environment.GetEnvironmentVariable("QF_QOFF"), out qoff); } catch { }
							cb.EndIndex = Math.Min(Math.Max(0, pzp + qoff), Math.Max(0, cb.Rows.Count - 1));
							cb.Dir = XyW2Engine.NormDir(run.State.Dir);
							cb.ClassIdx = qcls;
							cb.Terms = 1;
							cb.Input = fonly;
							// 球序必须跟本次查询步骤的设置一致（落球序查询不能按升球序补次数）
							try
							{
								XyZhu svb = Settings(run, step);
								cb.SizeOrder = svb != null && svb.F[0] != 0;
							}
							catch { cb.SizeOrder = true; }
							string bt = XyFuncRegistry.Run("批量", cb);
							XyZhu bz = string.IsNullOrEmpty(bt) ? null : XyFanText.Parse(bt, -1, year);
							if (bz != null && bz.F[XyZhu.FieldType] >= 0)
							{
								bz.F[XyZhu.FieldDir] = run.State.Dir;
								bz.F[XyZhu.FieldPos] = pzp;
								if (qcls >= 0 && qcls < 23) bz.F[XyZhu.FieldType] = qcls;
								pz = bz;
								run.Notes.Add("查询直送数据中心：本次统计为空，改用「批量」口径补次数");
							}
						}
					}
					catch
					{
					}
					run.State.DataCenter.Add(pz);
				}
				// 写进数据中心的记录必须带本步骤的公式属性：类丢了后面全按 49 个号码排名，
				// 尾数类就会算成单特类。这里统一校正一次，并记下改了几条。
				if (XyFanText.ValidClass(qcls))
				{
					int fixedN = 0;
					for (int i = 0; i < run.State.DataCenter.Count; i++)
					{
						XyZhu zz = run.State.DataCenter[i];
						if (zz == null) continue;
						if ((int)zz.F[XyZhu.FieldType] != qcls)
						{
							zz.F[XyZhu.FieldType] = qcls;
							fixedN++;
						}
					}
					run.Notes.Add("直送数据中心：共 " + run.State.DataCenter.Count + " 条，校正类型 " + fixedN + " 条为 " + XyClassValue.NameOf(qcls));
				}
				return Store(run, step, text, XyFanText.Empty());
			}
			// 直送数据中心没解析出任何期：别再静默 → 下一步只会报「数据中心是空的」，误导成少了送数据中心步骤。
			// 这里明确说是「这一步没有命中/没有 〖N次〗 统计行」，并尽量带上自查线索。
			try
			{
				int cntN = 0;
				foreach (string ln in (text ?? "").Replace("\r", "").Split('\n')) if (ln.IndexOf('〖') >= 0 && ln.IndexOf("次〗", StringComparison.Ordinal) > 0) cntN++;
				bool zero = (text ?? "").Contains("没有符合条件的公式") || (text ?? "").Contains("符合条件的公式0条")
					|| (text ?? "").Contains("符合条件的公式 0 条");
				run.Gaps.Add(Desc(step) + "：查询结果没有可送数据中心的统计行（输出 " + (text ?? "").Length + " 字，〖N次〗行 " + cntN + " 条"
					+ (zero ? "；本次查询命中 0 条公式 —— 多半是公式库没导入/公式库为空，或查询参数/排除期数把公式全排除了" : "")
					+ "）。因此下一步「数据中心组合处理」会看到数据中心为空");
			}
			catch { }
		}
		// 解析时要把本步骤配置的公式属性带进去：区域/球模查询输出的表头未必写类名，
		// 只看「〖1354次〗:★2尾」这种值名推不出是尾数类还是单特类，推错就整段次数丢掉
		// （222 条 方案组\尾属性 全 0 次就是这个原因）。
		int parseCls = ClassOf(run, step, Settings(run, step));
		XyZhu z = XyFanText.Parse(text, parseCls, year);
		if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
		{
			try
			{
				int nl = 0;
				string first = "";
				foreach (string ln in (text ?? "").Replace("\r", "").Split('\n'))
				{
					if (ln.IndexOf('〖') >= 0) { nl++; if (first.Length == 0) first = ln; }
				}
				System.Console.Error.WriteLine("[queryfunc] 文本长度=" + (text == null ? 0 : text.Length)
					+ " 〖行数=" + nl + " 解析type=" + (int)z.F[XyZhu.FieldType]
					+ " 首条=" + (first.Length > 60 ? first.Substring(0, 60) : first));
			}
			catch
			{
			}
		}
		if (z.F[XyZhu.FieldType] < 0)
		{
			XyZhu got;
			if (CountByBatch(run, step, text, year, out got)) z = got;
		}
		return Store(run, step, text, z);
	}

	/// <summary>用「批量」的口径给公式清单补一份本期结果值次数数组。</summary>
	private static bool CountByBatch(XyFanRun run, XyFanStep step, string formulaText, int year, out XyZhu z)
	{
		z = null;
		if (string.IsNullOrEmpty(formulaText)) return false;
		int bad;
		List<FormulaParser.Formula> list = FormulaParser.Parse(formulaText, out bad);
		if (list.Count == 0) return false;
		XyFuncContext c = new XyFuncContext();
		c.Rows = run.Rows != null ? run.Rows : new List<XyVerify.Row>();
		c.EndIndex = Math.Min(Math.Max(0, run.State.Pos), Math.Max(0, c.Rows.Count - 1));
		c.Dir = XyW2Engine.NormDir(run.State.Dir);
		c.ClassIdx = ClassOf(run, step, Settings(run, step));
		c.Terms = 1;
		c.Input = formulaText;
		c.SizeOrder = true;
		string t = XyFuncRegistry.Run("批量", c);
		if (t == null) return false;
		XyZhu got = XyFanText.Parse(t, c.ClassIdx, year);
		if (got.F[XyZhu.FieldType] < 0) return false;
		z = got;
		return true;
	}

	/// <summary>
	/// 结果落到本步骤：写输出框 + 套 ResultMake（1..13 提取、14 送数据中心）+ 存数据空间。
	/// 源码里提取由各窗口函数内部做（如 TiquTiaojianData 19455 / 28234），
	/// 本版统一放在步骤结束时做一次，效果一致。
	/// </summary>
	/// <summary>
	/// 把「〖N次〗:值,值,」形式的统计文本解析成 XyZhu 计数表（值可以是号码或生肖名）。
	/// 公式挑选/验证类步骤只产出文本，原版是先有 XIAZHU 再显示，这里补回结构化数据。
	/// </summary>
	internal static XyZhu ZhuFromTongji(string text, int cls, int year)
	{
		XyZhu z = XyFanText.Empty();
		if (string.IsNullOrEmpty(text) || !XyFanText.ValidClass(cls)) return z;
		int mod = XyClassValue.ModOf(cls);
		if (mod <= 0) return z;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			int a = line.IndexOf('〖');
			int b = line.IndexOf("〗", StringComparison.Ordinal);
			if (a < 0 || b <= a) continue;
			string mid = line.Substring(a + 1, b - a - 1).Replace("次", "").Trim();
			int cnt;
			if (!int.TryParse(mid, out cnt) || cnt < 0) continue;
			int colon = line.IndexOf(':', b);
			if (colon < 0) colon = line.IndexOf('：', b);
			if (colon < 0) continue;
			string body = line.Substring(colon + 1).Trim();
			foreach (string part in body.Split(','))
			{
				string v = part.Replace("★", "").Replace("☆", "").Trim();
				if (v.Length == 0) continue;
				if (v.IndexOf('码') >= 0) continue;      // "(7码)" 这类注记
				int idx;
				if (int.TryParse(v, out idx))
				{
					if (idx >= 1 && idx <= mod) z.F[idx] += cnt;
				}
				else
				{
					int vv = XyFanText.ValueOf(v, cls, year);
					if (vv >= 1 && vv <= mod) z.F[vv] += cnt;
				}
			}
			z.F[XyZhu.FieldType] = cls;
		}
		return z;
	}

	public static bool Store(XyFanRun run, XyFanStep step, string text, XyZhu z)
	{
		int box = OutBox(step.Window);
		// 「分组提取」不覆盖自己窗口的输出框：它下一步还要读同一份查询结果
		bool isFenzuTiqu = (step.ActionName ?? "").StartsWith("分组提取", StringComparison.Ordinal);
		if (box > 0 && !isFenzuTiqu)
		{
			run.State.Set(box, text ?? "");
			run.State.LastBox = box;
		}
		if (!string.IsNullOrEmpty(text))
		{
			// 「窗口设置 / 选择参数 / 分析期数增减」这类是配置步骤，输出的是状态话术，
			// 不能当成「最近一次数据输出」——否则下一步取输入时会拿到一句「窗口6设置已载入…」，
			// 分组提取就会报「输入框里没有可用的公式」。
			string an = step.ActionName ?? "";
			bool isSetup = an.IndexOf("设置", StringComparison.Ordinal) >= 0
				|| an.IndexOf("选择公式查询参数", StringComparison.Ordinal) >= 0
				|| an.IndexOf("期数增", StringComparison.Ordinal) >= 0;
			if (!isSetup) run.State.LastText = text;
		}

		if (z == null || z.F[XyZhu.FieldType] < 0) return true;   // 纯文本步骤（验证/查询/统计的文本）
		if (!XyFanText.ValidClass((int)z.F[XyZhu.FieldType])) return true;

		z.F[XyZhu.FieldPos] = run.State.Pos;
		z.F[XyZhu.FieldDir] = run.State.Dir;

		if (step.ResultMake == 14)
		{
			// SendDataCeterYiqi 58222：g_xiazhuDA1Cpu.SetSize(0) 再 Add —— 数据中心是「本期一份」
			run.State.DataCenter.Clear();
			XyZhu c = z.Clone();
			c.F[XyZhu.FieldPos] = run.State.Pos;
			c.F[XyZhu.FieldDir] = run.State.Dir;
			run.State.DataCenter.Add(c);
			return true;
		}
		if (step.ResultMake >= 1 && step.ResultMake <= 13)
		{
			XyZhu t = XyFanTiqu.Tiqu(z, step);
			// 源码各窗口：TiquTiaojianData 的结果**无条件**写回 m_XiaZhuDA1[nPos]，
			// 提取不出东西就是空数据（不是保留原值）。
			if (t == null) t = XyFanText.Empty();
			t.F[XyZhu.FieldPos] = run.State.Pos;
			t.F[XyZhu.FieldDir] = run.State.Dir;
			if (t.F[XyZhu.FieldType] < 0 && run.Notes.Count < 200)
			{
				run.Notes.Add(Desc(step) + "：按「" + XyFanNames.ResultMakeName(step.ResultMake) + "」提取后没有数据");
			}
			z = t;
		}
		run.SpaceSet(step.DataSpace, z);
		return true;
	}

	/// <summary>把文本当成公式库读成「一行一条公式」的文本（文件 / 目录 / 输入框都用它）。</summary>
	public static string FormulaTextFromPath(string path)
	{
		if (string.IsNullOrEmpty(path)) return "";
		string p = XyGongshiIo.ResolvePath(path);
		if (p.Length == 0 || !File.Exists(p)) return "";
		int bad;
		List<XyRec> recs = XyGongshiIo.ReadFile(p, out bad);
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < recs.Count; i++) sb.Append(XyGongshiIo.Text(recs[i])).Append('\n');
		return sb.ToString();
	}

	// ---------------------------------------------------------------- 总入口

	/// <summary>
	/// 逐步执行轨迹：每执行完一个步骤回调一行（步骤号/窗口/动作/输出字数/成功失败/耗时）。
	/// 界面层把它写成「运行日志」，用于和逍遥逐条对比；不设回调时零开销。
	/// </summary>
	public static Action<string> StepTrace;

	public static bool RunStep(XyFanRun run, XyFanStep step)
	{
		// 用户要求：点「停止」要立刻停——每个步骤开始先检查一次取消
		try { XyProgress.Checkpoint(); } catch { throw; }
		if (StepTrace == null)
		{
			switch (step.Window)
			{
				case 0: return RunWindow0(run, step);
				case 1: return RunWindow1(run, step);
				case 2: return RunWindow2(run, step);
				case 3: return RunWindow3(run, step);
				case 4: return RunWindow4(run, step);
				case 5: return RunWindow5(run, step);
				case 6: return RunWindow6(run, step);
				case 7: return RunWindow7(run, step);
				case 8: return RunWindow8(run, step);
				case 9: return RunWindow9(run, step);
			}
			run.Gaps.Add(Desc(step) + "：m_bWindow=" + step.Window + " 不在 0..9");
			return false;
		}

		int gapsBefore = run.Gaps.Count;
		var sw = System.Diagnostics.Stopwatch.StartNew();
		bool ok;
		switch (step.Window)
		{
			case 0: ok = RunWindow0(run, step); break;
			case 1: ok = RunWindow1(run, step); break;
			case 2: ok = RunWindow2(run, step); break;
			case 3: ok = RunWindow3(run, step); break;
			case 4: ok = RunWindow4(run, step); break;
			case 5: ok = RunWindow5(run, step); break;
			case 6: ok = RunWindow6(run, step); break;
			case 7: ok = RunWindow7(run, step); break;
			case 8: ok = RunWindow8(run, step); break;
			case 9: ok = RunWindow9(run, step); break;
			default:
				run.Gaps.Add(Desc(step) + "：m_bWindow=" + step.Window + " 不在 0..9");
				ok = false;
				break;
		}
		sw.Stop();
		try
		{
			string extra = "";
			if (!ok)
			{
				// 失败原因就用本次新增的说明最后一条（源码 nRet 之外没有别的信息）
				for (int g = run.Gaps.Count - 1; g >= gapsBefore; g--)
				{
					if (g < run.Gaps.Count) { extra = "  失败：" + run.Gaps[g]; break; }
				}
			}
			string line = string.Format(
				"[步 {0}] 窗口{1} 动作{2} {3}{4} → {5}  ({6} ms)",
				step.Index + 1, step.Window, step.WorkType, step.ClassName, step.ActionName,
				ok ? "成功" : "失败", sw.ElapsedMilliseconds) + extra;
			StepTrace(line);
		}
		catch { }
		return ok;
	}

	// ------------------------------------------------------- 目录循环类（窗口0）

	/// <summary>
	/// 次数合计：只加 1..模数（对应源码 XIAZHU.m_nfield[1..m_nTotal]），
	/// 不把 52 期次 / 53 方向 / 54 类 也算进去（那三个不是次数）。
	/// 只在 QFAPP_DIAG=1 的诊断行里用。
	/// </summary>
	internal static long CountSum(XyZhu z)
	{
		if (z == null) return 0;
		int t = (int)z.F[XyZhu.FieldType];
		int mod = XyFanText.ValidClass(t) ? XyClassValue.ModOf(t) : 49;
		long s = 0;
		for (int i = 1; i <= mod && i < 55; i++) s += z.F[i];
		return s;
	}

	/// <summary>QFAPP_DIAG=1 时打一行「第几次循环、当前数字、当前属性/项数、本层已汇总的次数合计」。</summary>
	private static void LoopTrace(XyFanRun run, XyFanStep step, int n, int a, int b)
	{
		if (Environment.GetEnvironmentVariable("QFAPP_DIAG") != "1") return;
		try
		{
			XyZhu sv = run.State.WinSet[1];
			// 标签一律 ASCII：控制台默认代码页会把中文打成乱码，日志就不好 grep 了
			Console.Error.WriteLine("[loop] step=" + step.Index
				+ " iter=" + (n - a + 1) + "/" + (Math.Abs(b - a) + 1)
				+ " n=" + n + " range=" + a + ".." + b
				+ " cls=" + (sv == null ? -1 : (int)sv.F[3])
				+ " items=" + (sv == null ? -1 : (int)sv.F[6] + 1)
				+ " layerSum=" + CountSum(run.SpaceGet(step.DataSpace)));
		}
		catch
		{
		}
	}

	/// <summary>
	/// ChuliFanganWindow0 1820：入栈 → 按 m_iWorkType 循环执行左子树 → 出栈 → 本步骤提取。
	/// </summary>
	public static bool RunWindow0(XyFanRun run, XyFanStep step)
	{
		// 源码 1832：整个循环块（含出栈与本步骤提取）以 m_pLChild != NULL 为前提。
		// 没有子步骤时源码既不循环也不提取，nRet 仍是开头的 1 —— 即「空循环」算成功，
		// 所以这里也只记一条说明、照常返回 true（原来返回 false 会把整期方案判成出错）。
		if (step.LChild == null && step.WorkType != 0 && !(step.WorkType >= 21 && step.WorkType <= 26))
		{
			run.Notes.Add(Desc(step) + "：目录循环类步骤没有子步骤（m_pLChild 为空），循环体是空的（源码 1832 跳过整段）");
			return true;
		}
		XyFanState saved = null;
		bool ok = true;
		if (step.LChild != null)
		{
		saved = run.State.Save();

		switch (step.WorkType)
		{
			case 0:   // 汇总
				ok = run.ComputeStep(step.LChild, step);
				break;

			case 1:   // 数字循环（m_nWorkHelp1 → m_nWorkHelp2）
			{
				// 源码 1842-1869：
				//   nRowBegin = m_nWorkHelp1; nRowEnd = m_nWorkHelp2;
				//   参数1 <= 参数2 → for(nRow = 起; nRow <= 止; nRow++)   次数 = 止-起+1
				//   参数1 >  参数2 → for(nRow = 起; nRow >= 止; nRow--)   次数 = 起-止+1（反向也算合法循环）
				//   每次循环体之前 m_nDangqianShuzi = nRow（1852 / 1865），循环结束由 ChuzanCaozuo 出栈还原。
				//   循环条件是 nRet > 0，所以任何一次子步骤出错就停（本版用 ok 表示）。
				int a = step.WorkHelp1;
				int b = step.WorkHelp2;
				try { XyProgress.SetTotal(Math.Abs(b - a) + 1); } catch { }
				if (a <= b)
				{
					for (int n = a; ok && n <= b; n++)
					{
						run.State.Shuzi = n;
						LoopTrace(run, step, n, a, b);
						ok = run.ComputeStep(step.LChild, step);
					}
				}
				else
				{
					for (int n = a; ok && n >= b; n--)
					{
						run.State.Shuzi = n;
						LoopTrace(run, step, n, a, b);
						ok = run.ComputeStep(step.LChild, step);
					}
				}
				break;
			}

			case 2:   // 默认目录的子目录循环
			{
				string dir = run.State.Mulu;
				if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
				{
					run.Gaps.Add(Desc(step) + "：子目录循环的默认目录[" + dir + "]不存在");
					ok = false;
					break;
				}
				string[] subs;
				try
				{
					subs = Directory.GetDirectories(dir);
				}
				catch (Exception ex)
				{
					run.Gaps.Add(Desc(step) + "：列子目录失败 " + ex.Message);
					ok = false;
					break;
				}
				for (int i = 0; ok && i < subs.Length; i++)
				{
					run.State.Mulu = subs[i];
					ok = run.ComputeStep(step.LChild, step);
				}
				break;
			}

			case 3:   // 默认目录的名称循环（m_nWorkHelp1 &gt; 0 → *.xyk，否则 *.txt）
			{
				string dir = run.State.Mulu;
				if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
				{
					run.Gaps.Add(Desc(step) + "：名称循环的默认目录[" + dir + "]不存在");
					ok = false;
					break;
				}
				string pat = step.WorkHelp1 > 0 ? "*.xyk" : "*.txt";
				string[] files;
				try
				{
					files = Directory.GetFiles(dir, pat);
				}
				catch (Exception ex)
				{
					run.Gaps.Add(Desc(step) + "：列文件失败 " + ex.Message);
					ok = false;
					break;
				}
				Array.Sort(files, StringComparer.OrdinalIgnoreCase);
				for (int i = 0; ok && i < files.Length; i++)
				{
					run.State.Mingchen = Path.GetFileNameWithoutExtension(files[i]);
					ok = run.ComputeStep(step.LChild, step);
				}
				if (ok && files.Length == 0)
				{
					run.Notes.Add(Desc(step) + "：目录[" + dir + "]里没有 " + pat + " 文件，名称循环没有执行");
				}
				break;
			}

			case 4:   // 默认目录的方案循环（*.fan）
			{
				string dir = run.State.Mulu;
				if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir))
				{
					run.Gaps.Add(Desc(step) + "：方案循环的默认目录[" + dir + "]不存在");
					ok = false;
					break;
				}
				string[] files;
				try
				{
					files = Directory.GetFiles(dir, "*.fan");
				}
				catch (Exception ex)
				{
					run.Gaps.Add(Desc(step) + "：列方案文件失败 " + ex.Message);
					ok = false;
					break;
				}
				Array.Sort(files, StringComparer.OrdinalIgnoreCase);
				for (int i = 0; ok && i < files.Length; i++)
				{
					run.State.Mingchen = Path.GetFileNameWithoutExtension(files[i]);
					ok = run.ComputeStep(step.LChild, step);
				}
				if (files.Length == 0)
				{
					run.Notes.Add(Desc(step) + "：目录[" + dir + "]里没有 *.fan 方案文件，方案循环没有执行");
				}
				break;
			}

			case 5:   // 同位循环（XunhuanTongwei 3146）
				ok = TongweiLoop(run, step);
				break;

			case 6:   // 多期计算直送数据中心（DuoqiJishuanSongDataCenter 3264）
				ok = DuoqiLoop(run, step);
				break;

			case 21:  // 修改当前循环方向（ModifyWindowsFangxiang）
				run.State.Dir = Math.Max(0, Math.Min(8, step.WorkHelp1 - 1));
				break;

			case 22:  // 增减当前循环的期次位置（ModifyWindowsScrollPos 1243）
				// 源码 1248：nScrollPos = m_nDangqianQici + nJuli —— 是**相对增减**，
				// 不是绝对位置（界面上写的就是「增减…期次位置」）。夹紧：源码 1249-1252
				// 先把下限压到 110，再压到不超过 m_nScrollPos（本版 = 本期方案起始位置 BasePos）。
				run.State.Pos = Math.Max(0, step.WorkHelp1 - 1);
				break;

			case 23:  // 当前循环数字 → 当前循环名称
				run.State.Mingchen = run.State.Shuzi.ToString();
				break;

			case 24:  // 名称转目录（自动建目录）
			{
				string baseDir = run.State.Mulu;
				string name = run.State.Mingchen;
				if (!string.IsNullOrEmpty(name))
				{
					string full = string.IsNullOrEmpty(baseDir) ? name : Path.Combine(baseDir, name);
					try
					{
						if (!Directory.Exists(full)) Directory.CreateDirectory(full);
						run.State.Mulu = full;
					}
					catch (Exception ex)
					{
						run.Gaps.Add(Desc(step) + "：建目录失败 " + ex.Message);
						ok = false;
					}
				}
				break;
			}

			case 25:  // 设置当前循环默认目录
			{
				string text = XyFanStepExec.ParamText(run, step);
				if (!string.IsNullOrEmpty(text))
				{
					// 手机上没有 D 盘：方案里可能存的是 XY/公式库/xxx 这种相对写法（界面上选目录就是这么存的），
					// 先按「相对 XY 上一级」解析成绝对路径，再建目录 / 记到 m_strDangqianMulu。
					string abs = XyGongshiIo.ResolvePath(text);
					if (string.IsNullOrEmpty(abs)) abs = text;
					try
					{
						if (!Directory.Exists(abs)) Directory.CreateDirectory(abs);
					}
					catch
					{
					}
					run.State.Mulu = abs;
				}
				break;
			}

			case 26:  // 设置当前循环默认名称
			{
				string text = XyFanStepExec.ParamText(run, step);
				if (!string.IsNullOrEmpty(text)) run.State.Mingchen = text;
				break;
			}

			default:
				run.Gaps.Add(Desc(step) + "：目录循环类的动作码 " + step.WorkType + " 不在 0..6 / 21..26");
				ok = false;
				break;
		}

		run.State.Restore(saved);
		}

		// 本步骤的提取（源码 1993-2008：出栈之后取 m_XiaZhuDA1[m_iDataSpace]）
		if (ok)
		{
			XyZhu z = run.SpaceGet(step.DataSpace);
			if (z != null && z.F[XyZhu.FieldType] >= 0)
			{
				if (step.ResultMake >= 1 && step.ResultMake <= 13)
				{
					// 源码 2000-2001：TiquTiaojianData(xiazhuR,xiazhuD,本步) 之后**无条件**写回
					// m_XiaZhuDA1[nRow] = xiazhuD。所以「提取不出东西」＝本层结果是空（m_nfield[54] = -1），
					// 不是保留汇总原值——原来这里提取失败就退回原始次数，内层空结果会带着整份次数上交，
					// 外层汇总就被放大一次（嵌套循环最典型的「数据串」）。
					if (z.F[XyZhu.FieldPos] < 1) z.F[XyZhu.FieldPos] = run.State.Pos;
					z.F[XyZhu.FieldDir] = run.State.Dir;
					XyZhu t = XyFanTiqu.Tiqu(z, step);
					if (t == null) t = XyFanText.Empty();
					if (t.F[XyZhu.FieldPos] < 1) t.F[XyZhu.FieldPos] = run.State.Pos;
					t.F[XyZhu.FieldDir] = run.State.Dir;
					if (t.F[XyZhu.FieldType] < 0 && run.Notes.Count < 200)
					{
						run.Notes.Add(Desc(step) + "：按「" + XyFanNames.ResultMakeName(step.ResultMake)
							+ "」提取后没有数据（本层结果为空，源码同样是空数据上交）");
					}
					run.SpaceSet(step.DataSpace, t);
				}
				else if (step.ResultMake == 14)
				{
					// 源码 2005 SendDataCeterYiqi(58222)：先把 g_xiazhuDA1Cpu 清空再放这一条
					// （数据中心是「本期一份」，不是越积越多）。
					run.State.DataCenter.Clear();
					XyZhu c = z.Clone();
					c.F[XyZhu.FieldPos] = run.State.Pos;
					c.F[XyZhu.FieldDir] = run.State.Dir;
					run.State.DataCenter.Add(c);
					run.Notes.Add("循环直送数据中心：本条类=" + (int)z.F[XyZhu.FieldType]
						+ "，cntsum=" + CountSum(z));
				}
			}
		}
		return ok;
	}

	/// <summary>
	/// XunhuanTongwei 3146：最近 N 期逐期跑子步骤，再把 N+1 期结果按 TiquFanganTongwei 44720 取同位。
	/// m_nWorkHelp1 = 判断期数，m_nWorkHelp2-1 = 同位模式（0..5）。
	/// </summary>
	private static bool TongweiLoop(XyFanRun run, XyFanStep step)
	{
		int qishu = step.WorkHelp1;
		int mode = step.WorkHelp2 - 1;
		if (qishu <= 0 || qishu >= 100)
		{
			run.Gaps.Add(Desc(step) + "：同位循环的判断期数 " + qishu + " 不在 1..99（m_nWorkHelp1）");
			return false;
		}
		if (mode < 0 || mode > 5)
		{
			run.Gaps.Add(Desc(step) + "：同位循环的模式 " + step.WorkHelp2 + " 不在 1..6（m_nWorkHelp2）");
			return false;
		}
		int endPos = run.State.Pos;
		if (qishu >= endPos)
		{
			run.Gaps.Add(Desc(step) + "：判断期数 " + qishu + " 不小于当前期次 " + endPos + "，没有足够的历史期");
			return false;
		}
		int basePos = endPos - qishu;
		int dir = run.State.Dir;

		List<XyZhu> got = new List<XyZhu>();
		List<int> poses = new List<int>();
		for (int pos = basePos; pos <= endPos; pos++)
		{
			XyFanState saved = run.State.Save();
			run.State.Pos = pos;
			run.SpaceSet(step.DataSpace, XyFanText.Empty());
			bool ok = run.ComputeStep(step.LChild, step);
			run.State.Restore(saved);
			XyZhu z = run.SpaceGet(step.DataSpace);
			if (!ok || z == null || z.F[XyZhu.FieldType] < 0) break;
			got.Add(z.Clone());
			poses.Add(pos);
		}

		// 恢复期次
		run.State.Pos = endPos;
		run.SpaceSet(step.DataSpace, XyFanText.Empty());

		if (got.Count <= qishu)
		{
			// 源码 3204：`if(nQishu > nQishuPanduan && nRet > 0)` 才做同位；不够期数就什么都不做，
			// nRet 仍是 1（函数开头 3155 赋值，函数里没有再改过）——「没取到」不是失败。
			run.Notes.Add(Desc(step) + "：同位循环只取到 " + got.Count + " 期结果（需要 " + (qishu + 1) + " 期），本步结果是空（源码同样返回成功）");
			return true;
		}
		int cls = (int)got[0].F[XyZhu.FieldType];
		for (int i = 1; i < got.Count; i++)
		{
			if ((int)got[i].F[XyZhu.FieldType] != cls)
			{
				// 源码 3211-3216：各期类不一致 → nTypeGongshi = -1，接着 3218 的 if 不成立，
				// 既不调 TiquFanganTongwei 也不写数据空间，nRet 仍是 1（成功、空结果）。
				run.Notes.Add(Desc(step) + "：同位循环各期的公式类不一致（第 " + (i + 1) + " 期不同），本步结果是空（源码同样返回成功）");
				return true;
			}
		}

		XyZhu outZhu = null;
		string tiqu = "";
		outZhu = XyFanResult.Tongwei(run, cls, dir, qishu, mode, got, poses, out tiqu);
		run.State.Pos = endPos;
		if (outZhu == null || outZhu.F[XyZhu.FieldType] < 0)
		{
			// 源码 3220：`if(TiquFanganTongwei(...))` 为 0 时什么都不写，nRet 仍是 1。
			run.Notes.Add(Desc(step) + "：按「" + TongweiModeName(mode) + "」没有取到同位（最近 " + (qishu + 1) + " 期不满足），本步结果是空（源码同样返回成功）");
			return true;
		}
		run.SpaceSet(step.DataSpace, outZhu);
		if (run.State.AllowWriteTemp11 && tiqu.Length > 0) run.State.TempAppend(11, tiqu);
		return true;
	}

	public static string TongweiModeName(int mode)
	{
		switch (mode)
		{
			case 0: return "同位";
			case 1: return "最高同位";
			case 2: return "最低同位";
			case 3: return "绝对同位";
			case 4: return "最高绝对同位";
			case 5: return "最低绝对同位";
			default: return "模式" + mode;
		}
	}

	/// <summary>
	/// DuoqiJishuanSongDataCenter 3264：最近 N 期逐期跑子步骤，凑齐 N 期后整批送数据中心。
	/// m_nWorkHelp1 = 期数（2..99）。
	/// </summary>
	private static bool DuoqiLoop(XyFanRun run, XyFanStep step)
	{
		int qishu = step.WorkHelp1;
		int endPos = run.State.Pos;
		// 源码 3276-3277：进函数就把数据中心清空（在参数判断之前，无条件执行）
		run.State.DataCenter.Clear();
		if (qishu <= 1 || qishu >= 100)
		{
			// 源码 3289 的参数判断不成立时整段处理被跳过，nRet 仍是 1（成功、什么都没送）
			run.Notes.Add(Desc(step) + "：多期计算的期数 " + qishu + " 不在 2..99（m_nWorkHelp1），本步不做（源码返回成功）");
			return true;
		}
		int basePos = endPos - qishu + 1;
		if (basePos < 1) basePos = 1;
		if (qishu >= endPos)
		{
			run.Notes.Add(Desc(step) + "：多期计算的期数 " + qishu + " 不小于当前期次 " + endPos + "，本步不做（源码返回成功）");
			return true;
		}
		string mulu = run.State.Mulu;
		string mingchen = run.State.Mingchen;
		int dir = run.State.Dir;
		List<XyZhu> got = new List<XyZhu>();
		for (int pos = basePos; pos <= endPos; pos++)
		{
			run.State.Pos = pos;
			run.State.Dir = dir;
			run.State.Mulu = mulu;
			run.State.Mingchen = mingchen;
			run.SpaceSet(step.DataSpace, XyFanText.Empty());
			bool ok = run.ComputeStep(step.LChild, step);
			XyZhu z = run.SpaceGet(step.DataSpace);
			if (!ok || z == null || z.F[XyZhu.FieldType] < 0) break;
			got.Add(z.Clone());
		}
		run.State.Pos = endPos;
		run.State.Dir = dir;
		run.State.Mulu = mulu;
		run.State.Mingchen = mingchen;
		run.SpaceSet(step.DataSpace, XyFanText.Empty());

		if (got.Count != qishu)
		{
			// 源码 3328-3329：`if(nQishu == nQishuPanduan)` 不成立就只是不送数据中心，
			// nRet 仍是 1（成功、数据中心为空）——不是方案出错。
			run.Notes.Add(Desc(step) + "：多期计算只成功 " + got.Count + " 期（需要 " + qishu + " 期），没有送数据中心（源码返回成功）");
			return true;
		}
		for (int i = 0; i < got.Count; i++) run.State.DataCenter.Add(got[i]);
		return true;
	}

	// ------------------------------------------------------- 公式查询类（窗口1）

	/// <summary>HandleFangangTiaojianIn1 40554。</summary>
	public static bool RunWindow1(XyFanRun run, XyFanStep step)
	{
		string param = ParamText(run, step);
		switch (step.WorkType)
		{
			case 0:   // 选择公式查询参数：1024 字节表按属性下标勾选（与桌面 m_anChaxunCanshuYushuan 一致）
			{
				byte[] buf = CanshuBytes(run, step);
				if (buf == null || buf.Length == 0)
				{
					run.Gaps.Add(Desc(step) + "：没有查询参数（m_iPosCanshu=" + step.PosCanshu + "）");
					return false;
				}
				System.Collections.Generic.List<int> ids = new System.Collections.Generic.List<int>();
				int dropped = 0;
				for (int i = 0; i < buf.Length; i++)
				{
					if (buf[i] <= 0) continue;
					if (i < MxyEngine.CanshuMax) ids.Add(i);
					else dropped++;                 // 超出电脑端参数空间（81 + 自定参数条数*7）
				}
				W1Kit.CanshuOverride = ids.Count > 0 ? ids.ToArray() : null;
				run.State.QueryCanshu = ids.Count + " 个参数（.fan 参数表）";
				run.Notes.Add(Desc(step) + "：按 .fan 的 1024 字节查询参数表选参数（" + ids.Count + " 个）");
				if (dropped > 0)
				{
					// 本版参数空间只有 81 基础 + 154 自定（235 项），电脑端可达 452 项以上。
					// 超出部分只能忽略 —— 但必须说出来，否则结果会「安静地不一样」。
					run.Notes.Add(Desc(step) + "：参数表里另有 " + dropped + " 项超出本版参数空间（本版 "
						+ MxyEngine.Names.Length + " 项），这些参数没有参与计算，结果可能与电脑端不同");
				}
				return true;
			}
			case 1:   // 设置窗口1的控件值
				return LoadSettings(run, step);

			case 2: return QueryFunc(run, step, "查询", Tokens1(run, step, param));
			case 3: return QueryFunc(run, step, "极限", Tokens1(run, step, param));
			case 4: return QueryFunc(run, step, "球模查询", Tokens1(run, step, param));
			case 5: return QueryFunc(run, step, "球模极限", Tokens1(run, step, param));
			case 6: return QueryFunc(run, step, "区域查询", Tokens1(run, step, param));
			case 7: return QueryFunc(run, step, "区域极限", Tokens1(run, step, param));
			case 8: return Func(run, step, "清临时库", "", "");
			case 9: return Func(run, step, "百里计算", run.State.Get(21), param);
			case 10: return Func(run, step, "挑一计算", run.State.Get(21), param);
			case 11: return Func(run, step, "杂项分析", run.State.Get(21), param);

			case 12:
			case 13:
				return LuckySamePos(run, step, param, step.WorkType == 13);

			case 14:
			case 15:
			case 16:
				return Func(run, step, LevelName(step.WorkType - 14), run.State.Get(21), param);
			// 动作码 1017 / 1018 / 1019（窗口1 动作 17/18/19）：文件级别挑选 / 文件球模 / 文件区域。
			// 以前三个都调「文件级别挑选」，球模与区域口径全丢 → 结果必然不同却不报错。
			case 17:
			case 18:
			case 19:
				return Func(run, step, FileLevelName(step.WorkType - 17), FormulaTextFromPath(param), param);

			// 动作码 1046 / 1047 / 1048（窗口1 动作 46/47/48）：默认文件级别挑选三档
			case 46:
			case 47:
			case 48:
			{
				string file = run.State.DefaultFile(step.WorkType - 46 > 0);
				return Func(run, step, FileLevelName(step.WorkType - 46), FormulaTextFromPath(file),
					param + "\n文件=" + file);
			}

			default:
				if (step.WorkType >= 20 && step.WorkType <= 45) return Setting1(run, step, param);
				run.Gaps.Add(Desc(step) + "：公式查询类的动作码 " + step.WorkType + " 不在源码 switch 里（HandleFangangTiaojianIn1）");
				return false;
		}
	}

	private static string LevelName(int kind)
	{
		switch (kind)
		{
			case 1: return "球模级别挑选";
			case 2: return "区域级别挑选";
			default: return "级别挑选";
		}
	}

	/// <summary>文件级别挑选的三档（1017 逍遥 / 1018 球模 / 1019 区域，1046/1047/1048 同）。</summary>
	private static string FileLevelName(int kind)
	{
		switch (kind)
		{
			case 1: return "文件球模级别挑选";
			case 2: return "文件区域级别挑选";
			default: return "文件级别挑选";
		}
	}

	/// <summary>公式挑选的三档（2015 逍遥 / 2016 球模 / 2017 区域，2018~2020 同）。</summary>
	private static string FormulaPickName(int kind)
	{
		switch (kind)
		{
			case 1: return "球模公式挑选";
			case 2: return "区域公式挑选";
			default: return "公式挑选";
		}
	}

	/// <summary>文件分组提取的三档（6007 逍遥 / 6008 球模 / 6009 区域）。</summary>
	private static string FileFenzuName(int kind)
	{
		switch (kind)
		{
			case 1: return "文件球模分组提取";
			case 2: return "文件区域分组提取";
			default: return "文件分组提取";
		}
	}

	/// <summary>目录分组提取的三档（6011 逍遥 / 6012 球模 / 6013 区域）。</summary>
	private static string MuluFenzuName(int kind)
	{
		switch (kind)
		{
			case 1: return "目录球模分组提取";
			case 2: return "目录区域分组提取";
			default: return "目录分组提取";
		}
	}

	/// <summary>
	/// 窗口1 的设置值 → 查询类功能的「键=值」参数文本（W1P.ParseTokens 认的键）。
	/// 字段对应 HandleFangangTiaojianIn1 的各 case：
	///   [2] 公式级别 [3] 公式属性 [4]/[5] 排除相同 [6] 项数-1 [7] 取数值项 [8] 显示选择
	///   [9] 带%号 [11]/[12] 历史分析 [14] 专用格式 [15] 常数 [16] 保存公式 [17] 显码次
	///   [18] 无连中 [19] 强制使用参数 [20] 需要条数 [41..52] 各级对错期数 [53]/[33] 左右界
	/// </summary>
	private static string Tokens1(XyFanRun run, XyFanStep step, string extra)
	{
		XyZhu sv = Settings(run, step);
		StringBuilder sb = new StringBuilder();
		int level = XyFanText.Clamp((int)sv.F[2], 0, 22);
		sb.Append("级别=").Append(level).Append(';');
		StringBuilder thr = new StringBuilder();
		for (int i = 0; i < 12; i++)
		{
			if (i > 0) thr.Append(',');
			thr.Append(sv.F[41 + i]);
		}
		sb.Append("阈值=").Append(thr).Append(';');
		int items = (int)sv.F[6] + 1;
		sb.Append("项数=").Append(XyFanText.Clamp(items, 1, 36)).Append(';');
		sb.Append("常数=").Append(sv.F[15]).Append(';');
		if (sv.F[4] != 0) sb.Append("排除=").Append(Math.Max(1, (int)sv.F[5])).Append(';');
		if (sv.F[7] != 0) sb.Append("取数值项;");
		sb.Append("显示=").Append(XyFanText.Clamp((int)sv.F[8], 0, 5)).Append(';');
		if (sv.F[9] != 0) sb.Append("显百分比;");
		if (sv.F[17] != 0) sb.Append("显码次;");
		if (sv.F[18] != 0) sb.Append("无连中;");
		if (sv.F[19] != 0) sb.Append("强制参数;");
		// 各级「连错」开关：[21] 一级，[22..32] 二级..十二级（对应级别 5..15）。
		// 少了这一段，一级公式会用「连对」算，方案结果会完全不同（原版默认一级是连错）。
		StringBuilder cuo = new StringBuilder();
		if (sv.F[21] != 0) cuo.Append("0,");
		for (int lv = 5; lv <= 15; lv++)
		{
			if (sv.F[22 + (lv - 5)] != 0) cuo.Append(lv).Append(',');
		}
		if (cuo.Length > 0) sb.Append("连错=").Append(cuo.ToString().TrimEnd(',')).Append(';');
		if (sv.F[11] != 0) sb.Append("历史=").Append(Math.Max(2, (int)sv.F[12])).Append(';');
		if (sv.F[16] != 0) sb.Append("保存公式;");
		if (sv.F[14] != 0) sb.Append("专用格式;");
		// 源码 36092：只有 m_anXy1Second[34] 非零时，「只需要找到 N 条」才生效
		if (sv.F[20] > 0 && sv.F[34] != 0) sb.Append("只要=").Append(sv.F[20]).Append(';');
		if (!string.IsNullOrEmpty(extra))
		{
			sb.Append('\n').Append(extra);
		}
		return sb.ToString();
	}

	/// <summary>HandleFangangTiaojianIn1 的 case 20..45：都是改 m_anXy1Third 的某一项。</summary>
	private static bool Setting1(XyFanRun run, XyFanStep step, string param)
	{
		XyZhu sv = Settings(run, step);
		int v = step.WorkHelp1;
		switch (step.WorkType)
		{
			case 20: if (v >= 0 && v <= 1) sv.F[0] = v; break;                       // 设置球序
			case 21: if (v >= 0 && v <= 22) sv.F[2] = v; break;                      // 设置公式级别类型
			case 22: if (v == 0 || v == 1) sv.F[18] = v; break;                      // 设置无连中开关
			case 23: if (XyFanText.ValidClass(v)) sv.F[3] = v; break;                // 设置公式属性
			case 24: sv.F[3] = XyFanText.Clamp((int)sv.F[3] + v, 0, XyClassValue.TotalCount - 1); break; // 加减公式属性
			case 25: if (v == 0 || v == 1) sv.F[17] = v; break;                      // 设置显码数
			case 26: if (v == 0 || v == 1) sv.F[19] = v; break;                      // 设置强制使用参数
			case 27: if (v == 0 || v == 1) sv.F[4] = v; break;                       // 设置排除相同
			case 28: if (v >= 1 && v <= 100) sv.F[5] = v; break;                     // 设置排除相同期数
			case 29: if (v >= 1 && v <= 36) sv.F[6] = v - 1; break;                  // 设置公式项数
			case 30: if (v >= 0 && v <= 1) sv.F[7] = v; break;                       // 设置取数字项
			case 31: if (v >= 0 && v <= 5) sv.F[8] = v; break;                       // 公式显示选择
			case 32: if (v >= 0 && v <= 1) sv.F[9] = v; break;                       // 结果带%号
			case 33: if (v >= 0 && v <= 3) sv.F[13] = v; break;                      // 公式输出选择
			case 34: if (v >= 0 && v <= 1) sv.F[16] = v; break;                      // 公式保存开关
			case 35: if (v >= 0 && v <= 1) sv.F[14] = v; break;                      // 保存专用格式
			case 36: if (v >= 0 && v <= 1) sv.F[11] = v; break;                      // 分析历史记录
			case 37: if (v >= 2 && v <= 1000) sv.F[12] = v; break;                   // 设置历史分析期数
			case 38: if (v >= 0 && v <= 1) sv.F[21] = v; break;                      // 首级对错模式
			case 39:                                                                 // 设置第N级对错期数
				if (v >= 1 && v <= 12 && step.WorkHelp2 >= 1 && step.WorkHelp2 <= 1000)
					sv.F[41 + v - 1] = step.WorkHelp2;
				break;
			case 40:                                                                 // 加减第N级对错期数
				if (v >= 1 && v <= 12 && step.WorkHelp2 >= -100 && step.WorkHelp2 <= 100)
					sv.F[41 + v - 1] = XyFanText.Clamp((int)sv.F[41 + v - 1] + step.WorkHelp2, 0, 1000);
				break;
			case 41: if (v >= 0 && v <= 24) sv.F[XyZhu.FieldLeft] = v; break;        // 设置定位左界
			case 42: if (v >= 0 && v <= 24) sv.F[XyZhu.FieldRight] = v; break;       // 设置定位右界
			case 43:                                                                // 设置文本公式属性
			{
				int cls = XyClassValue.IndexOf((param ?? "").Trim());
				if (cls < 0) cls = XyFanText.ValueOf((param ?? "").Trim(), 0, Year(run));
				if (XyFanText.ValidClass(cls)) sv.F[3] = cls;
				else return false;
				break;
			}
			case 44: if (v - 1 >= 0 && v - 1 < 36) sv.F[6] = v - 1; break;          // 设置公式项数
			case 45:                                                                // 加减公式项数
			{
				int items = (int)sv.F[6] + v;
				if (items >= 0 && items < 36) sv.F[6] = items;
				else run.Notes.Add(Desc(step) + "：加减后为 " + (items + 1) + " 项，没执行");
				break;
			}
			default:
				run.Gaps.Add(Desc(step) + "：公式查询类的动作码 " + step.WorkType + " 没有对应实现");
				return false;
		}
		sv.F[1] = run.State.Dir;
		sv.F[10] = run.State.Pos;
		run.State.WinSet[1] = sv;
		// 动作 20..45 改的是「运行中的窗口1设置」（源码 m_anXy1Third），不是 .fan 里的设置块：
		// 从这一步起，后面的步骤必须看到改过的这份状态。以前只写 WinSet[1] 不算「已载入」，
		// Settings() 只认动作1 载入的窗口 → 方案里「设置公式属性=肖位类」之后紧跟的查询
		// 仍按设置块/源码默认（单特类）算，12 肖会算成 49 码。
		run.LoadedWindows.Add(1);
		return true;
	}

	/// <summary>
	/// MakeXy1XinyunQy 48047：幸运同位（动作码 12）/ 幸运妹妹同位（13）。
	/// 先用窗口1 的当前设置算两期取值次数（CalXy1XinyunTongweiQy 46420），
	/// 再拿 .fan 里的组合条件过一遍（GetXyDataCenterZuheResult 57892）：
	/// 筛不出东西时整步不输出那三段（原版 nRet 仍然是 1，只把说明行留在临时文件里）。
	///
	/// 注：原版 48114-48128 这一段自己的期次标注是「数据取 pos 期，标 pos-1 期、[FALS] 也写 pos-1」。
	/// 2026-12-10 统一期数口径时按 FALS = 该行期号的位置（见 XyFal）保持同行一致：
	/// 期号与 [FALS] 永远指向同一行，不再出现「写 343 标 1437」这种错位。
	/// </summary>
	private static bool LuckySamePos(XyFanRun run, XyFanStep step, string cond, bool meimei)
	{
		XyZhu sv = Settings(run, step);
		XyFuncContext c = MakeCtx(run, step, sv, "", Tokens1(run, step, cond));
		W1Kit.XinyunTongwei xy = W1Kit.CalcXinyunTongwei(c, meimei);
		// QFAPP_DIAG=1：把这一步的「输入（查询参数池+窗口1设置）/ 条件 / 输出（命中条数）」
		// 打一行，历史和逍遥逐步对照用（0 条那种最容易在这一行看出来是哪半边不同）。
		try
		{
			if (XyEnvFlag.On("QFAPP_DIAG"))
			{
				System.Console.Error.WriteLine("[xinyun-step] " + Desc(step)
					+ " 动作=" + step.WorkType + " 条件=\"" + (cond ?? "") + "\""
					+ " 设置源=" + (run.State == null ? "" : run.State.SetSource)
					+ " 属性=" + (int)sv.F[3] + "([" + XyClassValue.NameOf((int)sv.F[3]) + "])"
					+ " 级别=" + (int)sv.F[2] + " 项数=" + ((int)sv.F[6] + 1)
					+ " 左界=" + (int)sv.F[53] + " 右界=" + (int)sv.F[33]
					+ " 排除相同=" + (int)sv.F[4] + "/" + (int)sv.F[5]
					+ " 期数=" + c.Terms + " 对错期数[41..43]="
					+ (int)sv.F[41] + "," + (int)sv.F[42] + "," + (int)sv.F[43]
					+ " 期次=" + (int)sv.F[10]
					+ " 命中公式=" + (xy == null ? -1 : xy.Valid)
					+ " pos=" + (xy == null ? -1 : xy.Pos) + " 模=" + (xy == null ? -1 : xy.Mod));
			}
		}
		catch
		{
		}
		if (xy == null)
		{
			run.Gaps.Add(Desc(step) + "：幸运同位算不出来（开奖数据不足 3 期，或基准期之前没有足够的对错期数）");
			return false;
		}

		string dirName = XyW2Engine.DirName(run.State.Dir);
		StringBuilder sb = new StringBuilder();
		sb.Append(XyW2Engine.PeriodText(run.Rows[xy.Pos])).Append(',')
		  .Append(dirName).Append(",幸运").Append(meimei ? "妹妹" : "").Append("同位提取结果(")
		  .Append(cond ?? "").Append(")\n");

		List<List<Xy6Tiaojian>> tj = Xy6Zuhe.Parse(cond ?? "");
		if (tj.Count == 0)
		{
			// 原版 48133：GetTiquZuheTiaojian 失败只写一句「条件组合(%s)无效.」，步骤不算失败
			sb.Append("条件组合(").Append(cond ?? "").Append(")无效.\n");
			run.Notes.Add(Desc(step) + "：组合条件「" + (cond ?? "") + "」解析不出条件");
			return Store(run, step, sb.ToString(), XyFanText.Empty());
		}

		XyZhu z0 = XinyunPeriodZhu(xy, xy.Pos, xy.Prev, run.State.Dir);
		XyZhu z1 = XinyunPeriodZhu(xy, xy.Pos + 1, xy.Cur, run.State.Dir);

		List<Xy6Rec> recs = new List<Xy6Rec>();
		Xy6Rec r0 = ToRec(z0, run.Rows, xy.Pos, run.State.Dir);
		Xy6Rec r1 = ToRec(z1, run.Rows, xy.Pos + 1, run.State.Dir);
		if (r0 != null) recs.Add(r0);
		if (r1 != null) recs.Add(r1);

		Xy6FenzuEngine eng = new Xy6FenzuEngine();
		eng.Tiaojian = tj;
		int[] mask = new int[50];
		int found = recs.Count > 0 ? eng.ApplyConditions(recs, mask) : 0;

		if (found <= 0)
		{
			run.Notes.Add(Desc(step) + "：幸运同位 两期各 " + xy.Valid + " 条公式，组合条件没有筛出取值");
			return Store(run, step, sb.ToString(), XyFanText.Empty());
		}

		// 提取结果 = 条件筛出的取值（原版 TiquTiaojianData(xiazhu, xiazhuResult, ...)）
		XyZhu tiqu = XyFanText.Empty();
		tiqu.F[XyZhu.FieldType] = xy.Cls;
		tiqu.F[XyZhu.FieldPos] = xy.Pos + 1;
		tiqu.F[XyZhu.FieldDir] = run.State.Dir;
		for (int v = 1; v <= 49 && v < mask.Length; v++) if (mask[v] > 0) tiqu.F[v] = 1;

		// 前一期的数据（原版标 pos-1）
		int p1 = xy.Pos - 1;
		sb.Append(XyW2Engine.PeriodText(run.Rows[p1]))
		  .Append("[FALS").Append(p1.ToString("0000")).Append("],").Append(dirName)
		  .Append(",区域查询结果:\n");
		sb.Append(XyFanTiqu.ShowTongji(z0, run.Rows, p1, true, true)).Append('\n');

		// 本期的数据（原版标 pos）
		sb.Append(XyW2Engine.PeriodText(run.Rows[xy.Pos]))
		  .Append("[FALS").Append(xy.Pos.ToString("0000")).Append("],").Append(dirName)
		  .Append(",批量计算结果:\n");
		sb.Append(XyFanTiqu.ShowTongji(z1, run.Rows, xy.Pos, true, true)).Append('\n');

		run.Notes.Add(Desc(step) + "：幸运同位 两期各 " + xy.Valid + " 条公式，组合条件筛出 " + found + " 项");
		return Store(run, step, sb.ToString(), tiqu);
	}

	private static XyZhu XinyunPeriodZhu(W1Kit.XinyunTongwei xy, int pos, int[] cnt, int dir)
	{
		XyZhu z = XyFanText.Empty();
		z.F[XyZhu.FieldType] = xy.Cls;
		z.F[XyZhu.FieldPos] = pos;
		z.F[XyZhu.FieldDir] = dir;
		for (int v = 1; v <= 49 && v < cnt.Length; v++) z.F[v] = cnt[v];
		return z;
	}

	// ------------------------------------------------------- 公式验证类（窗口2）

	/// <summary>HandleFangangTiaojianIn2 40829。</summary>
	public static bool RunWindow2(XyFanRun run, XyFanStep step)
	{
		string param = ParamText(run, step);
		switch (step.WorkType)
		{
			case 1:
			{
				bool okSet = LoadSettings(run, step);
				try
				{
					if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
					{
						XyZhu sv2 = Settings(run, step);
						Console.Error.WriteLine("[set6] 组数=" + sv2.F[2] + " 分析期数=" + sv2.F[12]
							+ " 期次=" + sv2.F[10] + " 方向=" + sv2.F[1] + " 属性=" + sv2.F[3]);
					}
				}
				catch
				{
				}
				return okSet;
			}
			case 8:   // 设置新查询期数
			{
				XyZhu sv = Settings(run, step);
				int v = XyFanText.Clamp(step.WorkHelp1, 0, 1000);
				sv.F[37] = v;
				sv.F[1] = run.State.Dir;
				sv.F[10] = run.State.Pos;
				run.State.WinSet[2] = sv;
				return true;
			}

			// case 2/3/6：单条「验证 / 球模验证 / 定位验证」——源码 MakeXy2Yangzheng 只写文本，
			// 不产生次数数组（签名里没有 XIAZHU& 参数），所以这里也只出文本。
			case 2: return SingleVerify(run, step, XyVerify.Mode.Xiaoyao);
			case 3: return SingleVerify(run, step, XyVerify.Mode.Qiumo);
			case 6: return SingleVerify(run, step, XyVerify.Mode.Dingwei);

			case 4: return Func(run, step, "批量验证", InputOf(run, 2, "公式验证"), param);
			case 5: return Func(run, step, "球模批量验证", InputOf(run, 2, "公式验证"), param);
			case 7: return Func(run, step, "定位批量验证", InputOf(run, 2, "公式验证"), param);

			case 9:   // 排除相同公式（文本框）
			case 10:  // 文件排除相同公式
			case 11:  // 默认文件排除相同公式
			{
				string path = step.WorkType == 9 ? "" : (step.WorkType == 11 ? run.State.DefaultFile(false) : param);
				return Dedupe(run, step, step.WorkType == 9 ? InputOf(run, 2, "排除相同公式") : path);
			}

			case 12:  // 随机化公式（文本框 21）
				return ShuffleLibrary(run, step, InputOf(run, 2, "随机化公式"));
			case 13:  // 文件随机化公式
				return ShuffleLibrary(run, step, param);
			case 14:  // 默认文件随机化公式
				return ShuffleLibrary(run, step, run.State.DefaultFile(step.WorkHelp1 > 0));

			// 动作码 2015 / 2016 / 2017（窗口2 动作 15/16/17）：公式挑选 / 球模 / 区域
			case 15:
			case 16:
			case 17:
			{
				bool okPick = Func(run, step, FormulaPickName(step.WorkType - 15), InputOf(run, 2, "公式挑选"), param);
				try
				{
					if (okPick && step.DataSpace > 0)
					{
						int pcls = ClassOf(run, step, Settings(run, step));
						// 结果类以「公式挑选」自己算出来的为准（源码 54604→42874：类写在 XIAZHU.m_nfield[54]），
						// 步骤设置里的属性只是它的输入条件之一。
						if (XyW2Pick.LastResultClass >= 0) pcls = XyW2Pick.LastResultClass;
						string ptext = run.State.Get(OutBox(2));
						XyZhu pz = ZhuFromTongji(ptext, pcls, Year(run));
						if (pz != null && pz.F[XyZhu.FieldType] >= 0)
						{
							pz.F[XyZhu.FieldPos] = run.State.Pos;
							pz.F[XyZhu.FieldDir] = run.State.Dir;
							run.SpaceSet(step.DataSpace, pz);
						}
					}
				}
				catch
				{
				}
				return okPick;
			}
			// 动作码 2018 / 2019 / 2020（窗口2 动作 18/19/20）：默认文件公式挑选三档
			case 18:
			case 19:
			case 20:
			{
				string file = run.State.DefaultFile(step.WorkType - 18 > 0);
				return Func(run, step, FormulaPickName(step.WorkType - 18), FormulaTextFromPath(file),
					param + "\n文件=" + file);
			}

			default:
				run.Gaps.Add(Desc(step) + "：公式验证类的动作码 " + step.WorkType + " 不在源码 switch 里（HandleFangangTiaojianIn2）");
				return false;
		}
	}

	private static bool SingleVerify(XyFanRun run, XyFanStep step, XyVerify.Mode mode)
	{
		string src = InputOf(run, 2, "公式验证");
		int bad;
		List<FormulaParser.Formula> list = FormulaParser.Parse(src, out bad);
		if (list.Count == 0)
		{
			run.Gaps.Add(Desc(step) + "：公式来源框里没有可解析的公式（0 条有效，" + bad + " 行无效）");
			return false;
		}
		XyZhu sv = Settings(run, step);
		int terms = TermsOf(run, step, sv);
		int dir = run.State.Dir;
		int pos = run.State.Pos;
		if (run.Rows == null || pos < 1 || pos >= run.Rows.Count)
		{
			run.Gaps.Add(Desc(step) + "：期次位置 " + pos + " 没有开奖数据");
			return false;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("公式验证（").Append(mode.ToString()).Append("）：").Append(list.Count).Append(" 条公式\n");
		int valid = 0;
		for (int i = 0; i < list.Count && i < 200; i++)
		{
			XyW2Stats st = XyW2Engine.Run(list[i], run.Rows, Math.Min(pos, run.Rows.Count - 1), terms, dir,
				mode, (int)sv.F[XyZhu.FieldLeft], (int)sv.F[XyZhu.FieldRight], true);
			if (!st.Valid) continue;
			valid++;
			sb.Append(st.Text);
		}
		if (valid == 0)
		{
			run.Gaps.Add(Desc(step) + "：公式期次不足或公式类无效，一条也验证不出来");
			return false;
		}
		return Store(run, step, sb.ToString(), XyFanText.Empty());
	}

	/// <summary>PaichuXiangtongGongshi（源码窗口2 case 9..11）：公式库去重。</summary>
	private static bool Dedupe(XyFanRun run, XyFanStep step, string pathOrText)
	{
		if (string.IsNullOrEmpty(pathOrText))
		{
			run.Gaps.Add(Desc(step) + "：没有给出公式来源（参数文本为空、文本框也为空）");
			return false;
		}
		string p = XyGongshiIo.ResolvePath(pathOrText.Trim());
		if (p.Length > 0 && File.Exists(p))
		{
			int bad;
			List<XyRec> recs = XyGongshiIo.ReadFile(p, out bad);
			List<XyRec> keep = new List<XyRec>();
			Dictionary<string, int> seen = new Dictionary<string, int>(StringComparer.Ordinal);
			for (int i = 0; i < recs.Count; i++)
			{
				string key = XyGongshiIo.Text(recs[i]);
				if (seen.ContainsKey(key)) continue;
				seen[key] = 1;
				keep.Add(recs[i]);
			}
			try
			{
				if (XyGongshiIo.IsZyk(p)) XyGongshiIo.WriteZyk(p, keep);
				else XyGongshiIo.WriteTxt(p, keep, false);
			}
			catch (Exception ex)
			{
				run.Gaps.Add(Desc(step) + "：写回公式库失败 " + ex.Message);
				return false;
			}
			string text = "排除相同公式:" + recs.Count + " 行 → " + keep.Count + " 条不重复公式\n";
			return Store(run, step, text, XyFanText.Empty());
		}
		// 文本框内容
		string[] lines = pathOrText.Replace("\r", "").Split('\n');
		List<string> keepLines = new List<string>();
		Dictionary<string, int> hit = new Dictionary<string, int>(StringComparer.Ordinal);
		for (int i = 0; i < lines.Length; i++)
		{
			string line = lines[i].Trim();
			if (line.Length == 0) continue;
			if (hit.ContainsKey(line)) continue;
			hit[line] = 1;
			keepLines.Add(line);
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("排除相同公式:").Append(lines.Length).Append(" 行 → ").Append(keepLines.Count).Append(" 条不重复公式\n");
		for (int i = 0; i < keepLines.Count; i++) sb.Append(keepLines[i]).Append('\n');
		return Store(run, step, sb.ToString(), XyFanText.Empty());
	}

	/// <summary>
	/// 随机化公式 —— ShuijihuaKuNew 48155（窗口2 case 12/13/14）。
	/// 原版不改公式内容，只把它们在库里的顺序随机打乱：
	///   .xyk → 复制到临时库、按 HuodeShuijiDataChuan 42343 的随机排列逐条落到新位置、再合并回原文件；
	///   .txt/.tmp → 先转 .xyk、同样打乱、再按 GetXy2GongshiText 逐条写成文本行。
	/// 两者等价于「记录/行的随机重排」，所以这里直接按原格式重排后写回同一路径。
	/// </summary>
	private static bool ShuffleLibrary(XyFanRun run, XyFanStep step, string pathOrText)
	{
		if (string.IsNullOrEmpty(pathOrText))
		{
			run.Gaps.Add(Desc(step) + "：没有给出公式来源（参数文本为空、文本框也为空）");
			return false;
		}
		Random rnd = new Random();
		string p = XyGongshiIo.ResolvePath(pathOrText.Trim());
		if (p.Length > 0 && File.Exists(p))
		{
			int bad;
			List<XyRec> recs = XyGongshiIo.ReadFile(p, out bad);
			for (int i = recs.Count - 1; i > 0; i--)
			{
				int j = rnd.Next(i + 1);
				XyRec t = recs[i];
				recs[i] = recs[j];
				recs[j] = t;
			}
			try
			{
				if (XyGongshiIo.IsZyk(p)) XyGongshiIo.WriteZyk(p, recs);
				else XyGongshiIo.WriteTxt(p, recs, false);
			}
			catch (Exception ex)
			{
				run.Gaps.Add(Desc(step) + "：写回公式库失败 " + ex.Message);
				return false;
			}
			string done = "随机化公式:处理了" + recs.Count + "条公式\n";
			return Store(run, step, done, XyFanText.Empty());
		}
		// 文本框内容：打乱行序，结果作为本步骤的输出
		string[] raw = pathOrText.Replace("\r", "").Split('\n');
		List<string> lines = new List<string>();
		for (int i = 0; i < raw.Length; i++)
		{
			string line = raw[i].Trim();
			if (line.Length > 0) lines.Add(line);
		}
		if (lines.Count == 0)
		{
			run.Gaps.Add(Desc(step) + "：公式来源框里没有可打乱的公式");
			return false;
		}
		for (int i = lines.Count - 1; i > 0; i--)
		{
			int j = rnd.Next(i + 1);
			string t = lines[i];
			lines[i] = lines[j];
			lines[j] = t;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("随机化公式:处理了").Append(lines.Count).Append("条公式\n");
		for (int i = 0; i < lines.Count; i++) sb.Append(lines[i]).Append('\n');
		return Store(run, step, sb.ToString(), XyFanText.Empty());
	}

	// ------------------------------------------------------- 批量计算类（窗口3）

	/// <summary>HandleFangangTiaojianIn3 41043。</summary>
	public static bool RunWindow3(XyFanRun run, XyFanStep step)
	{
		string param = ParamText(run, step);
		switch (step.WorkType)
		{
			case 1:
				return LoadSettings(run, step);
			case 2:   // 设置批量窗口期数
			{
				if (step.WorkHelp1 <= 0) return false;
				XyZhu sv = Settings(run, step);
				sv.F[9] = step.WorkHelp1;
				sv.F[1] = run.State.Dir;
				sv.F[10] = run.State.Pos;
				run.State.WinSet[3] = sv;
				return true;
			}
			case 3:   // 增减批量窗口期数
			{
				XyZhu sv = Settings(run, step);
				sv.F[9] = XyFanText.Clamp((int)sv.F[9] + step.WorkHelp1, 1, 999);
				sv.F[1] = run.State.Dir;
				sv.F[10] = run.State.Pos;
				run.State.WinSet[3] = sv;
				return true;
			}

			case 4: return Func(run, step, "批量", InputOf(run, 3, "批量计算"), param);
			case 5: return Func(run, step, "球模批量", InputOf(run, 3, "批量计算"), param);
			case 6: return Func(run, step, "区域批量", InputOf(run, 3, "批量计算"), param);

			case 7: return Func(run, step, "文件批量", "", param);
			case 8: return Func(run, step, "文件球模批量", "", param);
			case 9: return Func(run, step, "文件区域批量", "", param);

			case 10: return Func(run, step, "文件批量", "", run.State.DefaultFile(false));
			case 11: return Func(run, step, "文件球模批量", "", run.State.DefaultFile(false));
			case 12: return Func(run, step, "文件区域批量", "", run.State.DefaultFile(false));

			case 13: return Func(run, step, "目录批量", "", param);
			case 14: return Func(run, step, "目录球模批量", "", param);
			case 15: return Func(run, step, "目录区域批量", "", param);

			case 16: return Func(run, step, "目录批量", "", run.State.Mulu);
			case 17: return Func(run, step, "目录球模批量", "", run.State.Mulu);
			case 18: return Func(run, step, "目录区域批量", "", run.State.Mulu);

			case 19: return Func(run, step, "分公式", InputOf(run, 3, "分公式"), param);
			case 20: return Func(run, step, "球模分公式", InputOf(run, 3, "分公式"), param);
			case 21: return Func(run, step, "区域分公式", InputOf(run, 3, "分公式"), param);

			case 22: return Func(run, step, "文件分公式", "", param);
			case 23: return Func(run, step, "球模文件分公式", "", param);
			case 24: return Func(run, step, "区域文件分公式", "", param);

			case 25: return Func(run, step, "文件分公式", "", run.State.DefaultFile(false));
			case 26: return Func(run, step, "球模文件分公式", "", run.State.DefaultFile(false));
			case 27: return Func(run, step, "区域文件分公式", "", run.State.DefaultFile(false));

			case 28: return Func(run, step, "文件分公式", "", run.State.DefaultFile(true));
			case 29: return Func(run, step, "球模文件分公式", "", run.State.DefaultFile(true));
			case 30: return Func(run, step, "区域文件分公式", "", run.State.DefaultFile(true));

			default:
				run.Gaps.Add(Desc(step) + "：批量计算类的动作码 " + step.WorkType + " 不在源码 switch 里（HandleFangangTiaojianIn3）");
				return false;
		}
	}

	// ------------------------------------------------------- 号码统计类（窗口4）

	/// <summary>HandleFangangTiaojianIn4 41148。</summary>
	public static bool RunWindow4(XyFanRun run, XyFanStep step)
	{
		string param = ParamText(run, step);
		switch (step.WorkType)
		{
			case 1:
				return LoadSettings(run, step);
			case 2:   // 号码统计 = MakeXy4NewHaomaTongji 43588（本版注册名「不规则号码统计」）
				return Func(run, step, "不规则号码统计", InputOf(run, 4, "号码统计"), param);
			case 3:   // 删除少于A的行（m_nNiuniuCanshuA = m_nWorkHelp1）
				return Func(run, step, "删除少于A的行", InputOf(run, 4, "号码统计"), param);
			case 4:   // 过滤号码
				return Func(run, step, "过滤号码", InputOf(run, 4, "号码统计"), param);
			case 5:   // 单属性号码统计（MakeXy4DanshuxingHaomaTongji 43807）
				return Func(run, step, "单属性号码统计", InputOf(run, 4, "号码统计"), param);
			case 6:   // 设置文本公式属性
			{
				int cls = XyClassValue.IndexOf((param ?? "").Trim());
				if (!XyFanText.ValidClass(cls))
				{
					run.Gaps.Add(Desc(step) + "：设置文本公式属性的参数文本「" + param + "」不是公式类名");
					return false;
				}
				XyZhu sv = Settings(run, step);
				sv.F[4] = cls;
				sv.F[1] = run.State.Dir;
				sv.F[10] = run.State.Pos;
				run.State.WinSet[4] = sv;
				return true;
			}
			case 7:   // 加减公式属性
			{
				XyZhu sv = Settings(run, step);
				sv.F[4] = XyFanText.Clamp((int)sv.F[4] + step.WorkHelp1, 0, XyClassValue.TotalCount - 1);
				sv.F[1] = run.State.Dir;
				sv.F[10] = run.State.Pos;
				run.State.WinSet[4] = sv;
				return true;
			}
			case 8: return Func(run, step, "连中极限", InputOf(run, 4, "号码统计"), param);
			case 9: return Func(run, step, "连错极限", InputOf(run, 4, "号码统计"), param);
			case 10: return Func(run, step, "删除括号", InputOf(run, 4, "号码统计"), param);
			case 11: return Func(run, step, "过滤属性", InputOf(run, 4, "号码统计"), param);
			case 12: return Func(run, step, "近期统计", InputOf(run, 4, "号码统计"), param);

			default:
				run.Gaps.Add(Desc(step) + "：号码统计类的动作码 " + step.WorkType + " 不在源码 switch 里（HandleFangangTiaojianIn4）");
				return false;
		}
	}

	// ------------------------------------------------------- 结果综合类（窗口5）

	/// <summary>HandleFangangTiaojianIn5 41299。</summary>
	public static bool RunWindow5(XyFanRun run, XyFanStep step)
	{
		string param = ParamText(run, step);
		switch (step.WorkType)
		{
			case 1:
				return LoadSettings(run, step);
			// MakeXy5DataZonghe 28718 / MakeXy5TextResultTiqu 42406 都读文本框 51（综合输入框），
			// 与 case 4 同一个框；实现见 XyFuncs_Window5b.cs。
			case 2:   // 文本结果综合 MakeXy5DataZonghe
				return Func(run, step, "文本结果综合", InputOf(run, 5, "结果综合"), param);
			case 3:   // 文本结果提取 MakeXy5TextResultTiqu
				return Func(run, step, "文本结果提取", InputOf(run, 5, "结果综合"), param);
			case 4:   // 直接分组统计 MakeXy5ZhijieFenzu（每组 m_nWorkHelp1 行）
			{
				string input = InputOf(run, 5, "结果综合");
				if (string.IsNullOrEmpty(input))
				{
					run.Gaps.Add(Desc(step) + "：直接分组统计没有输入（结果综合框是空的）");
					return false;
				}
				int groupSize = step.WorkHelp1 > 0 ? step.WorkHelp1 : 10;
				int minCount = step.WorkHelp2 > 0 ? step.WorkHelp2 : 1;
				string text = DirectGroupText(input, groupSize, minCount);
				if (string.IsNullOrEmpty(text))
				{
					string dbg = (input ?? "").Replace("\r", "").Trim();
					if (dbg.Length > 100) dbg = dbg.Substring(0, 100);
					run.Gaps.Add(Desc(step) + "：直接分组统计没有可统计的号码（输入里找不到 1~49）；输入 " + (input == null ? 0 : input.Length) + " 字：" + dbg);
					return false;
				}
				XyZhu z = XyFanText.Parse(text, ClassOf(run, step, Settings(run, step)), Year(run));
				return Store(run, step, text, z);
			}
			case 5:   // 旋转分组统计 MakeXy5XuanjuanFenzu（框 m_nWorkHelp1，每组 m_nWorkHelp2 行）
				return Func(run, step, "旋转分组统计",
					run.State.Get(step.WorkHelp1 > 0 ? step.WorkHelp1 : 51), param);
			default:
				run.Gaps.Add(Desc(step) + "：结果综合类的动作码 " + step.WorkType + " 不在源码 switch 里（HandleFangangTiaojianIn5）");
				return false;
		}
	}

	/// <summary>
	/// 直接分组统计：把输入按每 groupSize 行一组，组内某号码出现 ≥ minCount 次就记「这一组命中」，
	/// 跨组累计后输出 〖k次〗:号码列表。
	/// </summary>
	private static string DirectGroupText(string input, int groupSize, int minCount)
	{
		if (groupSize < 1) groupSize = 1;
		if (minCount < 1) minCount = 1;
		List<List<int>> lines = new List<List<int>>();
		foreach (string raw in input.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length == 0) continue;
			List<int> nums = new List<int>();
			foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(line, @"\d{1,2}"))
			{
				int v;
				if (int.TryParse(m.Value, out v) && v >= 1 && v <= 49) nums.Add(v);
			}
			if (nums.Count > 0) lines.Add(nums);
		}
		if (lines.Count == 0) return "";

		int[] total = new int[50];
		for (int start = 0; start < lines.Count; start += groupSize)
		{
			int end = Math.Min(lines.Count, start + groupSize);
			int[] cnt = new int[50];
			for (int i = start; i < end; i++)
			{
				List<int> nums = lines[i];
				for (int k = 0; k < nums.Count; k++) cnt[nums[k]]++;
			}
			for (int n = 1; n <= 49; n++) if (cnt[n] >= minCount) total[n]++;
		}

		StringBuilder sb = new StringBuilder();
		List<int> kinds = new List<int>();
		for (int n = 1; n <= 49; n++) if (total[n] > 0 && !kinds.Contains(total[n])) kinds.Add(total[n]);
		kinds.Sort(delegate (int a, int b) { return b.CompareTo(a); });
		foreach (int k in kinds)
		{
			List<string> vals = new List<string>();
			for (int n = 1; n <= 49; n++) if (total[n] == k) vals.Add(n.ToString("00"));
			sb.Append('〖').Append(k).Append("次〗:");
			sb.Append(string.Join(",", vals));
			sb.Append(" (").Append(vals.Count).Append("码)");
			sb.AppendLine();
		}
		return sb.ToString();
	}

	// ------------------------------------------------------- 分组功能类（窗口6）

	/// <summary>HandleFangangTiaojianIn6 41341。</summary>
	public static bool RunWindow6(XyFanRun run, XyFanStep step)
	{
		string param = ParamText(run, step);
		switch (step.WorkType)
		{
			case 1:
				return LoadSettings(run, step);
			case 2:   // 设置分析期数
			case 3:   // 分析期数增减
			{
				XyZhu sv = Settings(run, step);
				int v = step.WorkType == 2 ? step.WorkHelp1 : (int)sv.F[12] + step.WorkHelp1;
				sv.F[12] = XyFanText.Clamp(v, 1, 100);
				sv.F[1] = run.State.Dir;
				sv.F[10] = run.State.Pos;
				run.State.WinSet[6] = sv;
				return true;
			}
			case 4: return Func(run, step, "分组提取", InputOf(run, 6, "分组功能"), param);
			case 5: return Func(run, step, "球模分组提取", InputOf(run, 6, "分组功能"), param);
			case 6: return Func(run, step, "区域分组提取", InputOf(run, 6, "分组功能"), param);

			// 动作码 6007 / 6008 / 6009：默认库分组提取 / 球模 / 区域。
			// 以前三个都调「文件分组提取」且不带模式，球模与区域都按逍遥算。
			case 7:
			case 8:
			case 9:
			{
				string file = step.WorkType == 8 ? run.State.DefaultFile(true)
					: (step.WorkType == 9 ? run.State.DefaultFile(step.WorkHelp1 > 0) : run.State.DefaultFile(false));
				int kind = step.WorkType - 7;
				return Func(run, step, FileFenzuName(kind), FormulaTextFromPath(file),
					param + "\n文件=" + file + "\n球模=" + kind);
			}

			case 10: return Func(run, step, "文件分组", "", param);

			// 动作码 6011 / 6012 / 6013：目录分组提取 / 球模 / 区域。
			// 目录= 与 球模= 必须跟着参数传下去（以前这两个串一下去就被丢掉，永远扫默认「文件分组」+ 逍遥口径）。
			// 步骤文本参数里自己写了 目录= 就用它，没写才用方案默认目录（方案文件所在目录）。
			case 11:
			case 12:
			case 13:
			{
				int kind = step.WorkType - 11;
				string extra = param;
				if (extra.IndexOf("目录=", StringComparison.Ordinal) < 0)
					extra += "\n目录=" + run.State.Mulu;
				extra += "\n球模=" + kind;
				return Func(run, step, MuluFenzuName(kind), "", extra);
			}

			case 14: return Func(run, step, "文本同位提取",
				run.State.Get(step.WorkHelp1 > 0 ? step.WorkHelp1 : 61), param);

			default:
				run.Gaps.Add(Desc(step) + "：分组功能类的动作码 " + step.WorkType + " 不在源码 switch 里（HandleFangangTiaojianIn6）");
				return false;
		}
	}

	// ------------------------------------------------------- 随机公式类（窗口8）

	/// <summary>HandleFangangTiaojianIn8 41232。</summary>
	public static bool RunWindow8(XyFanRun run, XyFanStep step)
	{
		string param = ParamText(run, step);
		switch (step.WorkType)
		{
			case 1:
				return LoadSettings(run, step);
			case 2:   // 开始生成公式库（写到 XY\临时公式）
				return Func(run, step, "开始生成公式库",
					"目录=" + Path.Combine(XyGongshiIo.Root, "临时公式"), param);
			case 3: return Func(run, step, "文件转换专用库", "", param);
			case 4: return Func(run, step, "文件转换通用库", "", param);
			case 5: return Func(run, step, "目录转换专用库", "", param);
			case 6: return Func(run, step, "目录转换通用库", "", param);
			case 7: return Func(run, step, "文件转换专用库", "", run.State.DefaultFile(false));
			case 8: return Func(run, step, "文件转换通用库", "", run.State.DefaultFile(true));
			case 9: return Func(run, step, "目录转换专用库", "", run.State.Mulu);
			case 10: return Func(run, step, "目录转换通用库", "", run.State.Mulu);
			case 11: return Func(run, step, "生成公式库到指定目录", "", RemapPath(param));
			case 12: return Func(run, step, "生成公式库到指定目录", "", RemapPath(run.State.Mulu));
			default:
				run.Gaps.Add(Desc(step) + "：随机公式类的动作码 " + step.WorkType + " 不在源码 switch 里（HandleFangangTiaojianIn8）");
				return false;
		}
	}

	// ------------------------------------------------------- 基本操作类（窗口7）

	/// <summary>
	/// ChuliFanganWindow7 2548：21..26 改循环变量；其余交给 HandleFangangTiaojianIn0 41402。
	/// </summary>
	public static bool RunWindow7(XyFanRun run, XyFanStep step)
	{
		string param = ParamText(run, step);
		switch (step.WorkType)
		{
			case 21:   // 修改当前循环的计算方向(1..9)
				run.State.Dir = XyW2Engine.NormDir(step.WorkHelp1 - 1);
				return true;
			case 22:   // 增减当前循环的期次位置(-1000..1000)
			{
				// 源码 ModifyWindowsScrollPos 1243-1252：nScrollPos = m_nDangqianQici + nJuli（相对增减），
				// 下限 110，上限 m_nScrollPos = 本期方案起始位置。所以「往前推」最多推到本期，
				// 不能越过本期去看还没开的期（原来夹到 rows-1，等于允许读到后面的开奖）。
				int pos = run.State.Pos + step.WorkHelp1;
				pos = XyFanText.Clamp(pos, 1, Math.Max(1, run.BasePos));
				run.State.Pos = pos;
				return true;
			}
			case 23:   // 当前循环数字 → 默认名称
				run.State.Mingchen = run.State.Shuzi.ToString();
				return true;
			case 24:   // 默认名称 → 默认目录（子目录，不存在就建）
			{
				string dir = (run.State.Mulu ?? "").TrimEnd('\\', '/');
				string sub = dir + "\\" + run.State.Mingchen;
				try
				{
					if (!Directory.Exists(sub)) Directory.CreateDirectory(sub);
				}
				catch (Exception ex)
				{
					run.Gaps.Add(Desc(step) + "：建目录[" + sub + "]失败 " + ex.Message);
					return false;
				}
				run.State.Mulu = sub;
				return true;
			}
			case 25:   // 设置当前循环默认目录
			{
				if (string.IsNullOrEmpty(param))
				{
					run.Gaps.Add(Desc(step) + "：设置默认目录要参数文本（m_iPosPathfile 指向的目录名），步骤里没有");
					return false;
				}
				// 相对写法（XY/公式库/xxx）按 XY 解析成绝对路径；绝对路径原样用
				string abs = XyGongshiIo.ResolvePath(param);
				if (string.IsNullOrEmpty(abs)) abs = param;
				try
				{
					if (!Directory.Exists(abs)) Directory.CreateDirectory(abs);
				}
				catch (Exception ex)
				{
					run.Gaps.Add(Desc(step) + "：建目录[" + abs + "]失败 " + ex.Message);
					return false;
				}
				run.State.Mulu = abs;
				return true;
			}
			case 26:   // 设置当前循环默认名称
				if (string.IsNullOrEmpty(param)) return false;
				run.State.Mingchen = param;
				return true;
		}
		return Basic0(run, step, param);
	}

	/// <summary>HandleFangangTiaojianIn0 41402：文本框 / 文本文件 / 公式库的搬运。</summary>
	private static bool Basic0(XyFanRun run, XyFanStep step, string param)
	{
		int box = step.WorkHelp1;
		int box2 = step.WorkHelp2;
		string path = param;
		switch (step.WorkType)
		{
			case 0:   // 文本框内容 → 暂存
			{
				string text = run.State.Get(box);
				if (text.Length == 0 && box <= 0) return false;
				run.State.TempData = text;
				return true;
			}
			case 1:   // 暂存内容 → 文本框
				if (box <= 0) return false;
				run.State.Set(box, run.State.TempData);
				return true;
			case 2:   // 文本框内容全选（无界面 → 记下选中范围）
				if (box <= 0) return false;
				run.State.Clipboard = run.State.Get(box);
				return true;
			case 3:   // 选定内容剪切
				if (box <= 0) return false;
				run.State.Clipboard = run.State.Get(box);
				run.State.Set(box, "");
				return true;
			case 4:   // 选定内容复制
				if (box <= 0) return false;
				run.State.Clipboard = run.State.Get(box);
				return true;
			case 5:   // 文本框内粘贴（追加到末尾）
				if (box <= 0) return false;
				run.State.Append(box, run.State.Clipboard);
				return true;
			case 6:   // 文本框内容全部清除
				if (box <= 0) return false;
				run.State.Set(box, "");
				return true;
			case 7:   // 文本框提取公式 → 批量（搬到窗口3 输入框）
				run.State.Set(31, run.State.Get(box) + "\n" + FormulaText(run.State.Get(box)));
				return true;
			case 8:   // 文本框提取公式 → 分组（搬到窗口6 输入框）
				run.State.Set(61, run.State.Get(box) + "\n" + FormulaText(run.State.Get(box)));
				return true;
			case 9:   // 文本框统计结果 → 综合
				run.State.Set(51, run.State.Get(box));
				return true;
			case 10:  // 文本框百分比结果 → 综合
				run.State.Set(51, run.State.Get(box));
				return true;
			case 11:  // 文本框统计结果最低位 → 统计
				return TextToTongji(run, step, box, 3);
			case 12:  // 文本框统计结果最高位 → 统计
				return TextToTongji(run, step, box, 4);
			case 13:  // 文本框内容添到另一文本框
				run.State.Append(box2, run.State.Get(box));
				return true;
			case 14:  // 文本框内容替换另一文本框
				run.State.Set(box2, run.State.Get(box));
				return true;
			case 15:  // 文本框内容保存到指定文本文件
			case 28:  // 文本框内容添加到指定文本文件
			{
				if (string.IsNullOrEmpty(path))
				{
					run.Gaps.Add(Desc(step) + "：动作码 " + step.WorkType + " 要参数文本里的目标文件路径，步骤里没有");
					return false;
				}
				string p = XyGongshiIo.ResolvePath(path);
				try
				{
					string sub = Path.GetDirectoryName(p);
					if (!string.IsNullOrEmpty(sub) && !Directory.Exists(sub)) Directory.CreateDirectory(sub);
					File.WriteAllText(p, run.State.Get(box));
				}
				catch (Exception ex)
				{
					run.Gaps.Add(Desc(step) + "：写文件[" + p + "]失败 " + ex.Message);
					return false;
				}
				return true;
			}
			case 16:  // 指定文本文件内容替换文本框
			case 29:  // 指定文本文件内容添加文本框
			{
				if (string.IsNullOrEmpty(path))
				{
					run.Gaps.Add(Desc(step) + "：动作码 " + step.WorkType + " 要参数文本里的源文件路径，步骤里没有");
					return false;
				}
				string p = XyGongshiIo.ResolvePath(path);
				string text = "";
				try
				{
					// 源码 MakeXyLoadTextToRichedit 23185-23192（动作 16/29 → 41511/41538）是
					// `CFile::modeRead` 把**原始字节**并进文本框临时文件（MemFileHebingFunXy），
					// 后续按 ANSI(GBK) 解析。这里原来用 File.ReadAllText（默认 UTF-8），
					// GBK 的公式库整份变成乱码 → 公式挑选「跳过 1000 行 / 输入框里没有可解析的公式」
					// （公式挑选2.fan 实测：六轮全废、整期失败）。
					if (File.Exists(p)) text = ReadTextSmart(p);
				}
				catch (Exception ex)
				{
					run.Gaps.Add(Desc(step) + "：读文件[" + p + "]失败 " + ex.Message);
					return false;
				}
				if (step.WorkType == 16) run.State.Set(box, text);
				else run.State.Append(box, text);
				return true;
			}
			case 17:  // 文本框公式保存到默认通用公式库
				return SaveToDefaultLibrary(run, step, box, false, false);
			case 18:  // 文本框公式保存到默认专用公式库
				return SaveToDefaultLibrary(run, step, box, true, false);
			case 19:  // 默认通用公式库替换文本框
				return LoadFromDefaultLibrary(run, step, box, false);
			case 20:  // 默认专用公式库替换文本框
				return LoadFromDefaultLibrary(run, step, box, true);
			case 27:  // 清空所有文本框
				run.State.Box.Clear();
				return true;
			case 30:  // 保存公式到指定通用文件
			case 31:  // 添加公式到指定通用文件
			case 32:  // 保存公式到指定专用文件
			case 33:  // 添加公式到指定专用文件
				return SaveToPath(run, step, box, path, step.WorkType == 31 || step.WorkType == 33,
					step.WorkType >= 32);
			case 34:  // 从指定专用文件替换公式
			case 35:  // 从指定专用文件添加公式
			{
				if (string.IsNullOrEmpty(path))
				{
					run.Gaps.Add(Desc(step) + "：动作码 " + step.WorkType + " 要参数文本里的专用库路径，步骤里没有");
					return false;
				}
				string text = FormulaTextFromPath(path);
				if (step.WorkType == 34) run.State.Set(box, text);
				else run.State.Append(box, text);
				return true;
			}
			case 36:  // 转换公式属性（MakeXyGongshiShuxingModify）
			{
				int cls = XyClassValue.IndexOf((path ?? "").Trim());
				if (!XyFanText.ValidClass(cls))
				{
					run.Gaps.Add(Desc(step) + "：转换公式属性的参数文本「" + path + "」不是公式类名");
					return false;
				}
				run.State.Set(box, ConvertFormulaClass(run.State.Get(box), cls));
				return true;
			}
			case 37:  // 转换公式球序（MakeXyGongshiQiuxuModify）
				run.State.Set(box, ConvertFormulaSort(run.State.Get(box), box2 != 0));
				return true;
			default:
				run.Gaps.Add(Desc(step) + "：基本操作类的动作码 " + step.WorkType + " 不在源码 switch 里（HandleFangangTiaojianIn0）");
				return false;
		}
	}

	/// <summary>把方案里的路径解析成本机路径：绝对路径原样用，相对路径按 XY 根目录拼。</summary>
	internal static string ResolveXyPath(string p)
	{
		try
		{
			if (string.IsNullOrEmpty(p)) return "";
			string t = p.Trim().Trim('"', '\'', ' ');
			if (t.Length == 0) return "";
			t = t.Replace('/', System.IO.Path.DirectorySeparatorChar);
			if (System.IO.Path.IsPathRooted(t)) return t;
			XyDirs.Ensure();
			return System.IO.Path.Combine(XyDirs.Root, t);
		}
		catch
		{
			return p ?? "";
		}
	}

	/// <summary>按 UTF8 读，失败再用 GBK（方案里的 txt 两种编码都有）。</summary>
	internal static string ReadTextSmart(string path)
	{
		byte[] bytes = System.IO.File.ReadAllBytes(path);
		try
		{
			return new System.Text.UTF8Encoding(false, true).GetString(bytes);
		}
		catch
		{
			try
			{
				System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
				return System.Text.Encoding.GetEncoding(936).GetString(bytes);
			}
			catch
			{
				return System.Text.Encoding.Latin1.GetString(bytes);
			}
		}
	}

	/// <summary>文本框里的公式行（去掉解释性文字）。</summary>
	private static string FormulaText(string text)
	{
		int bad;
		List<FormulaParser.Formula> list = FormulaParser.Parse(text ?? "", out bad);
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < list.Count; i++)
		{
			FormulaParser.Formula f = list[i];
			sb.Append('[').Append(f.SizeOrder ? "D" : "L")
			  .Append(string.IsNullOrEmpty(f.Tag) ? "单特类" : f.Tag).Append(']');
			int[] items = f.Terms == null ? new int[0] : f.Terms;
			for (int k = 0; k < items.Length; k++)
			{
				int it = items[k];
				int idx = it < 0 ? -it : it;
				if (idx < 0 || idx >= MxyEngine.Names.Length) continue;
				if (it >= 0) sb.Append(k == 0 ? "" : "+");
				else sb.Append('-');
				sb.Append(MxyEngine.Names[idx]);
			}
			sb.Append(f.Const >= 0 ? "+" + f.Const.ToString("00") : "-" + (-f.Const).ToString("00"));
			sb.Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>文本框统计结果取最高/最低位 → 统计框（MakeXyLowToTongji / MakeXyHighToTongji）。</summary>
	private static bool TextToTongji(XyFanRun run, XyFanStep step, int box, int mode)
	{
		string text = run.State.Get(box);
		XyZhu z = XyFanText.Parse(text, ClassOf(run, step, Settings(run, step)), Year(run));
		if (z.F[XyZhu.FieldType] < 0)
		{
			string dbg = (text ?? "").Replace("\r", "").Trim();
			if (dbg.Length > 0)
			{
				int nl = dbg.IndexOf('\n');
				dbg = nl > 0 ? dbg.Substring(0, nl) : dbg;
			}
			run.Gaps.Add(Desc(step) + "：文本框 " + box + " 里没有〖N次〗统计行，取不了最高/最低位"
				+ (dbg.Length > 0 ? "；框里是：" + (dbg.Length > 80 ? dbg.Substring(0, 80) : dbg) + "；含〖=" + ((text ?? "").Contains("〖") ? "是" : "否") : "；框是空的"));
			return false;
		}
		XyFanStep t = new XyFanStep();
		t.ResultMake = mode;
		XyZhu o = XyFanTiqu.Tiqu(z, t);
		if (o == null || o.F[XyZhu.FieldType] < 0)
		{
			run.Gaps.Add(Desc(step) + "：取" + (mode == 4 ? "最高" : "最低") + "位没有数据");
			return false;
		}
		int cls = (int)o.F[XyZhu.FieldType];
		StringBuilder sb = new StringBuilder();
		sb.Append(XyClassValue.NameOf(cls)).Append(':').Append(XyFanText.ValueList(o, cls, Year(run), 0)).Append('\n');
		// 目标框：步骤里 m_nWorkHelp2 指定（如 51），没指定才回落到 41
		int outBox = step.WorkHelp2 > 0 ? step.WorkHelp2 : 41;
		run.State.Set(outBox, sb.ToString());
		return true;
	}

	private static bool SaveToDefaultLibrary(XyFanRun run, XyFanStep step, int box, bool zhuanyong, bool append)
	{
		string path = run.State.DefaultFile(zhuanyong);
		if (path.Length == 0)
		{
			run.Gaps.Add(Desc(step) + "：默认库路径为空（当前目录/名称为空），源码 GetMorenFileFullPath 45974 也取不到");
			return false;
		}
		return SaveToPath(run, step, box, path, append, zhuanyong);
	}

	private static bool LoadFromDefaultLibrary(XyFanRun run, XyFanStep step, int box, bool zhuanyong)
	{
		string path = run.State.DefaultFile(zhuanyong);
		if (path.Length == 0 || !File.Exists(path))
		{
			run.Gaps.Add(Desc(step) + "：默认库[" + path + "]不存在（源码 GetMorenFileFullPath 45974 由当前目录+名称组成）");
			return false;
		}
		run.State.Set(box, FormulaTextFromPath(path));
		return true;
	}

	private static bool SaveToPath(XyFanRun run, XyFanStep step, int box, string path, bool append, bool zyk)
	{
		if (string.IsNullOrEmpty(path))
		{
			run.Gaps.Add(Desc(step) + "：动作码 " + step.WorkType + " 要参数文本里的目标公式库路径，步骤里没有");
			return false;
		}
		string p = XyGongshiIo.ResolvePath(path);
		if (zyk && !XyGongshiIo.IsZyk(p)) p = p + ".xyk";
		int bad;
		List<FormulaParser.Formula> list = FormulaParser.Parse(run.State.Get(box), out bad);
		if (list.Count == 0)
		{
			run.Gaps.Add(Desc(step) + "：文本框 " + box + " 里没有可保存的公式");
			return false;
		}
		List<XyRec> recs = new List<XyRec>();
		for (int i = 0; i < list.Count; i++)
		{
			FormulaParser.Formula f = list[i];
			XyRec r = new XyRec();
			r.ClassIdx = string.IsNullOrEmpty(f.Tag) ? 0 : Math.Max(0, XyClassValue.IndexOf(f.Tag));
			r.Sort = f.SizeOrder ? 1 : 0;
			int[] items = f.Terms == null ? new int[0] : f.Terms;
			r.Count = Math.Min(items.Length, 36);
			for (int k = 0; k < r.Count; k++) r.Items[k] = items[k];
			r.Number = f.Const;
			recs.Add(r);
		}
		try
		{
			string sub = Path.GetDirectoryName(p);
			if (!string.IsNullOrEmpty(sub) && !Directory.Exists(sub)) Directory.CreateDirectory(sub);
			if (XyGongshiIo.IsZyk(p)) XyGongshiIo.WriteZyk(p, recs);
			else XyGongshiIo.WriteTxt(p, recs, append);
		}
		catch (Exception ex)
		{
			run.Gaps.Add(Desc(step) + "：写公式库[" + p + "]失败 " + ex.Message);
			return false;
		}
		return true;
	}

	/// <summary>MakeXyGongshiShuxingModify：把公式头 [L/D类] 换成指定类。</summary>
	private static string ConvertFormulaClass(string text, int cls)
	{
		if (string.IsNullOrEmpty(text)) return "";
		StringBuilder sb = new StringBuilder();
		string[] lines = text.Replace("\r", "").Split('\n');
		string name = XyClassValue.NameOf(cls);
		for (int i = 0; i < lines.Length; i++)
		{
			string line = lines[i];
			int a = line.IndexOf('[');
			int b = a >= 0 ? line.IndexOf(']', a) : -1;
			if (a == 0 && b > a)
			{
				string head = line.Substring(1, b - 1);
				char sort = head.Length > 0 && (head[0] == 'D' || head[0] == 'L') ? head[0] : 'L';
				sb.Append('[').Append(sort).Append(name).Append(']').Append(line.Substring(b + 1));
			}
			else
			{
				sb.Append(line);
			}
			sb.Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>MakeXyGongshiQiuxuModify：把 [L…] / [D…] 统一改成落球序 / 大小序。</summary>
	private static string ConvertFormulaSort(string text, bool sizeOrder)
	{
		if (string.IsNullOrEmpty(text)) return "";
		StringBuilder sb = new StringBuilder();
		string[] lines = text.Replace("\r", "").Split('\n');
		char want = sizeOrder ? 'D' : 'L';
		for (int i = 0; i < lines.Length; i++)
		{
			string line = lines[i];
			int a = line.IndexOf('[');
			if (a == 0 && line.Length > 2 && (line[1] == 'D' || line[1] == 'L'))
			{
				sb.Append('[').Append(want).Append(line.Substring(2));
			}
			else
			{
				sb.Append(line);
			}
			sb.Append('\n');
		}
		return sb.ToString();
	}

	// ------------------------------------------------------- 方案后期处理类（窗口9）

	/// <summary>HandleFangangTiaojianIn9 40473。</summary>
	public static bool RunWindow9(XyFanRun run, XyFanStep step)
	{
		string param = ParamText(run, step);
		switch (step.WorkType)
		{
			case 1:   // 设置写测试暂存器
				run.State.AllowWriteTemp11 = step.WorkHelp1 != 0;
				return true;

			case 2:   // 默认方案结果的组合提取（MakeFanganJieguoZuheTiqu 48486）
				return ZuheTiqu(run, step, param);

			case 3:   // 默认方案结果的提取（MakeFanganJieguoTiqu 48393）
				return PeriodTiqu(run, step);

			case 4:   // 默认方案结果的同位（MakeFanganJieguoTongwei 48571）
				return PeriodTongwei(run, step);

			case 5:   // 清空所有暂存器
				for (int i = 0; i < XyFanState.TempCount; i++) run.State.Temp[i] = "";
				return true;

			case 6:   // 清空指定暂存器 1..11
			{
				int no = step.WorkHelp1;
				if (no < 1 || no > XyFanState.TempCount)
				{
					run.Gaps.Add(Desc(step) + "：暂存器编号 " + no + " 不在 1..11（m_nWorkHelp1）");
					return false;
				}
				run.State.Temp[no - 1] = "";
				return true;
			}

			case 7:   // 暂存器替换文本框（MakeXyTempsaveToRichedit(m_nWorkHelp2 文本框, m_nWorkHelp1 暂存器, 0)）
			case 8:   // 暂存器添加文本框（同上，nAdd=1）
			{
				int box = step.WorkHelp2;
				int no = step.WorkHelp1;
				if (no < 1 || no > XyFanState.TempCount)
				{
					run.Gaps.Add(Desc(step) + "：暂存器编号 " + no + " 不在 1..11（m_nWorkHelp1）");
					return false;
				}
				if (box <= 0)
				{
					run.Gaps.Add(Desc(step) + "：文本框编号 " + box + " 无效（m_nWorkHelp2，源码 MakeXyTempsaveToRichedit 的第一个参数）");
					return false;
				}
				if (step.WorkType == 7) run.State.Set(box, run.State.TempText(no));
				else run.State.Append(box, run.State.TempText(no));
				return true;
			}

			case 9:   // 数据中心组合处理
				return DataCenterZuhe(run, step, param, false);

			case 10:  // 数据中心带次数组合处理
				return DataCenterZuhe(run, step, param, true);

			case 11:  // 默认方案结果送数据中心（MakeFanganJieguoToDataCenter 48639）
				return PeriodToDataCenter(run, step);

			case 12:  // 数据中心显示到文本框
			{
				int box = step.WorkHelp1;
				if (box <= 0)
				{
					run.Gaps.Add(Desc(step) + "：文本框编号 " + box + " 无效（m_nWorkHelp1 应为 12..82）");
					return false;
				}
				StringBuilder sb = new StringBuilder();
				sb.Append("数据中心数据:\n");
				for (int i = 0; i < run.State.DataCenter.Count; i++)
				{
					sb.Append(XyFanText.Brief(run.State.DataCenter[i], Year(run))).Append('\n');
				}
				run.State.Set(box, sb.ToString());
				return true;
			}

			case 13:  // 数据中心各期数据预先处理
			{
				if (step.ResultMake < 1 || step.ResultMake > 13)
					return true;   // 源码：m_bResultMake 不在 1..13 时什么都不做，返回 1
				for (int i = 0; i < run.State.DataCenter.Count; i++)
				{
					XyZhu z = run.State.DataCenter[i];
					if (z == null || z.F[XyZhu.FieldType] < 0) continue;
					XyZhu t = XyFanTiqu.Tiqu(z.Clone(), step);
					if (t != null && t.F[XyZhu.FieldType] >= 0) run.State.DataCenter[i] = t;
				}
				return true;
			}

			default:
				run.Gaps.Add(Desc(step) + "：方案后期处理类的动作码 " + step.WorkType + " 不在源码 switch 里（HandleFangangTiaojianIn9）");
				return false;
		}
	}

	/// <summary>MakeFanganJieguoTiqu 48393：取本期方案结果，套本步骤的提取方式。</summary>
	private static bool PeriodTiqu(XyFanRun run, XyFanStep step)
	{
		string fan = XyFanResult.CurrentFanPath(run);
		if (!XyFanResult.HasResult(fan))
		{
			run.Gaps.Add(Desc(step) + "：还没有方案结果文件（" + XyFanResult.FileOf(fan)
				+ "），方案计算跑过之后才有；源码 MakeFanganJieguoTiqu 48393 也是读这个文件");
			return false;
		}
		int pos = run.State.Pos;
		List<XyZhu> periods;
		List<int> poses;
		int cls;
		if (!XyFanResult.LoadPeriods(fan, pos, 0, Year(run), out periods, out poses, out cls))
		{
			run.Gaps.Add(Desc(step) + "：方案结果文件里没有第 " + pos.ToString("0000") + " 期的记录");
			return false;
		}
		XyZhu z = periods[0];
		z.F[XyZhu.FieldPos] = pos;
		z.F[XyZhu.FieldDir] = run.State.Dir;
		XyZhu outZhu = XyFanText.Empty();
		if (step.ResultMake >= 1 && step.ResultMake <= 13)
		{
			outZhu = XyFanTiqu.Tiqu(z, step) ?? XyFanText.Empty();
		}
		else if (step.ResultMake == 14)
		{
			run.State.DataCenter.Add(z.Clone());
			outZhu = XyFanText.Empty();
		}
		if (outZhu.F[XyZhu.FieldType] < 0)
		{
			run.Gaps.Add(Desc(step) + "：第 " + pos.ToString("0000") + " 期方案结果按「"
				+ XyFanNames.ResultMakeName(step.ResultMake) + "」提取为空");
			return false;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("方案结果提取 第").Append(pos.ToString("0000")).Append("期 ")
		  .Append(XyW2Engine.DirName(run.State.Dir)).Append('\n');
		sb.Append(XyFanTiqu.ShowTongji(outZhu, run.Rows, pos, true, false));
		return Store(run, step, sb.ToString(), outZhu);
	}

	/// <summary>
	/// MakeFanganJieguoZuheTiqu 48486：读最近 N 期方案结果，按组合条件（GetXyDataCenterZuheResult 57892）
	/// 筛出本期要提取的取值。条件文本来自 m_iPosPathfile。
	/// </summary>
	private static bool ZuheTiqu(XyFanRun run, XyFanStep step, string param)
	{
		int totalTerms = step.WorkHelp1;
		if (totalTerms <= 0 || totalTerms >= 100)
		{
			run.Gaps.Add(Desc(step) + "：组合提取的期数 " + totalTerms + " 不在 1..99（m_nWorkHelp1）");
			return false;
		}
		if (step.ResultMake != 1)
		{
			run.Gaps.Add(Desc(step) + "：组合提取要求提取方式=取结果综合(1)，本步骤是「"
				+ XyFanNames.ResultMakeName(step.ResultMake) + "」（源码 MakeFanganJieguoZuheTiqu 同样要求 nResultMake==1）");
			return false;
		}
		if (string.IsNullOrEmpty(param.Trim()))
		{
			run.Gaps.Add(Desc(step) + "：组合条件文本为空（m_iPosPathfile=" + step.PosPathfile + "）");
			return false;
		}
		List<List<Xy6Tiaojian>> tj = Xy6Zuhe.Parse(param);
		if (tj.Count == 0)
		{
			run.Gaps.Add(Desc(step) + "：组合条件「" + param + "」解析不出任何条件（GetTiquZuheTiaojian 55248 认的是"
				+ "「定位=3」「绝对同位<>2」这种写法，多个条件同行用「且」、分行用「或」）");
			return false;
		}
		string fan = XyFanResult.CurrentFanPath(run);
		int pos = run.State.Pos;
		List<XyZhu> periods;
		List<int> poses;
		int cls;
		if (!XyFanResult.LoadPeriods(fan, pos, totalTerms - 1, Year(run), out periods, out poses, out cls))
		{
			run.Gaps.Add(Desc(step) + "：最近 " + totalTerms + " 期（第 " + (pos - totalTerms + 1) + "~" + pos
				+ " 期）的方案结果不全或公式类不一致（" + XyFanResult.FileOf(fan) + "）");
			return false;
		}
		List<Xy6Rec> recs = ToRecs(run, periods, poses, cls);
		Xy6FenzuEngine eng = new Xy6FenzuEngine();
		eng.Tiaojian = tj;
		int[] mask = new int[50];
		int n = eng.ApplyConditions(recs, mask);
		XyZhu tiqu = XyFanText.Empty();
		if (n > 0)
		{
			tiqu.F[XyZhu.FieldType] = cls;
			tiqu.F[XyZhu.FieldPos] = pos;
			tiqu.F[XyZhu.FieldDir] = run.State.Dir;
			for (int v = 1; v <= 49; v++) if (mask[v] > 0) tiqu.F[v] = 1;
		}
		if (n <= 0)
		{
			run.Gaps.Add(Desc(step) + "：组合条件「" + Xy6Zuhe.Text(tj) + "」在第 " + pos.ToString("0000")
				+ " 期没有筛出取值");
			return false;
		}
		int saveTo = step.ResultSaveTo;
		StringBuilder sb = new StringBuilder();
		sb.Append("方案[").Append(XyFanResult.ShortName(fan)).Append("]的提取(组合条件 ")
		  .Append(Xy6Zuhe.Text(tj)).Append(",共 ").Append(totalTerms).Append(" 期):\n");
		sb.Append(XyFanTiqu.ShowTongji(tiqu, run.Rows, pos, true, false));
		if (saveTo == 0)
		{
			return Store(run, step, sb.ToString(), tiqu);
		}
		if (saveTo >= 1 && saveTo <= XyFanState.TempCount)
		{
			run.State.TempAppend(saveTo, sb.ToString() + "\n");
			return Store(run, step, sb.ToString(), XyFanText.Empty());
		}
		run.Gaps.Add(Desc(step) + "：结果保存位置 " + saveTo + " 不在 0..11（m_nResultSaveTo）");
		return false;
	}

	/// <summary>MakeFanganJieguoTongwei 48571 + TiquFanganTongwei 44720。</summary>
	private static bool PeriodTongwei(XyFanRun run, XyFanStep step)
	{
		int qishu = step.WorkHelp1;
		int mode = step.WorkHelp2 - 1;
		if (qishu <= 0 || qishu >= 100)
		{
			run.Gaps.Add(Desc(step) + "：同位的判断期数 " + qishu + " 不在 1..99（m_nWorkHelp1）");
			return false;
		}
		if (mode < 0 || mode > 5)
		{
			run.Gaps.Add(Desc(step) + "：同位模式 " + step.WorkHelp2 + " 不在 1..6（m_nWorkHelp2）");
			return false;
		}
		string fan = XyFanResult.CurrentFanPath(run);
		int pos = run.State.Pos;
		List<XyZhu> periods;
		List<int> poses;
		int cls;
		if (!XyFanResult.LoadPeriods(fan, pos, qishu, Year(run), out periods, out poses, out cls))
		{
			run.Gaps.Add(Desc(step) + "：最近 " + (qishu + 1) + " 期的方案结果不全或公式类不一致（"
				+ XyFanResult.FileOf(fan) + "）");
			return false;
		}
		string tiqu;
		XyZhu z = XyFanResult.Tongwei(run, cls, run.State.Dir, qishu, mode, periods, poses, out tiqu);
		if (z == null || z.F[XyZhu.FieldType] < 0)
		{
			run.Gaps.Add(Desc(step) + "：按「" + TongweiModeName(mode) + "」没有取到同位（最近 " + (qishu + 1) + " 期不满足）");
			return false;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append("方案[").Append(XyFanResult.ShortName(fan)).Append("]的同位(").Append(TongweiModeName(mode))
		  .Append(",判断 ").Append(qishu).Append(" 期):\n").Append(tiqu).Append('\n');
		return Store(run, step, sb.ToString(), z);
	}

	/// <summary>MakeFanganJieguoToDataCenter 48639：最近 N 期方案结果整批送数据中心。</summary>
	private static bool PeriodToDataCenter(XyFanRun run, XyFanStep step)
	{
		int totalTerms = step.WorkHelp1;
		if (totalTerms <= 0 || totalTerms >= 100)
		{
			run.Gaps.Add(Desc(step) + "：送数据中心的期数 " + totalTerms + " 不在 1..99（m_nWorkHelp1）");
			return false;
		}
		string fan = XyFanResult.CurrentFanPath(run);
		int pos = run.State.Pos;
		List<XyZhu> periods;
		List<int> poses;
		int cls;
		if (!XyFanResult.LoadPeriods(fan, pos, totalTerms - 1, Year(run), out periods, out poses, out cls))
		{
			run.Gaps.Add(Desc(step) + "：最近 " + totalTerms + " 期的方案结果不全或公式类不一致（"
				+ XyFanResult.FileOf(fan) + "）");
			return false;
		}
		run.State.DataCenter.Clear();
		for (int i = 0; i < periods.Count; i++)
		{
			XyZhu z = periods[i].Clone();
			z.F[XyZhu.FieldPos] = poses[i];
			z.F[XyZhu.FieldDir] = run.State.Dir;
			run.State.DataCenter.Add(z);
		}
		return true;
	}

	/// <summary>
	/// MakeXyDataCenterZuhe 55558 / MakeXyDataCenterZuheDaicishu 55597：
	/// 都是把**整个数据中心**当前 N 期一起交给 GetXyDataCenterZuheResult（这样「同位」这类
	/// 跨期条件才算得出来），再按 m_bResultMake 提取。
	/// 带次数版要求提取方式=1 且 m_nResultSaveTo 在 1..11，只把带 ★☆ 的文本写进暂存器。
	/// </summary>
	private static bool DataCenterZuhe(XyFanRun run, XyFanStep step, string param, bool daicishu)
	{
		if (run.State.DataCenter.Count == 0)
		{
			// 用户要求：和逍遥一致 —— 数据中心为空时本步不提取、不算出错，继续走完；最终结果为空显示「无提取」
			run.Notes.Add(Desc(step) + "：数据中心是空的，本步无提取（按逍遥口径继续）");
			return true;
		}
		// 「近期定位出最多」这类条件：桌面是把数据中心最近一期的结果直接统计成 〖N次〗，
		// 不再做取值筛选（条件里的数字是统计期数）。
		if ((param ?? "").IndexOf("定位出最多", StringComparison.Ordinal) >= 0
			|| (param ?? "").IndexOf("出最多", StringComparison.Ordinal) >= 0)
		{
			XyZhu last = null;
			for (int i = run.State.DataCenter.Count - 1; i >= 0; i--)
			{
				XyZhu z = run.State.DataCenter[i];
				if (z != null && z.F[XyZhu.FieldType] >= 0) { last = z; break; }
			}
			if (last == null)
			{
				run.Gaps.Add(Desc(step) + "：数据中心里没有可统计的结果");
				return false;
			}
			int posL = (int)last.F[XyZhu.FieldPos];
			try
			{
				// 文档：定位=结果按次数从小到大编号（相同次数同号）；近期定位出最多=N：
				// 统计前 N 期「开奖值所在定位编号」的出现次数，取最多的编号，本期取该编号上的值。
				int nWin = 0;
				string ptxt = param ?? "";
				int from = 0;
				int key = ptxt.IndexOf("出最多", StringComparison.Ordinal);
				if (key >= 0) from = key + 3;                       // 「近期定位出最多30期」
				else
				{
					int eq0 = ptxt.IndexOf('=');
					if (eq0 >= 0) from = eq0 + 1;                   // 「…=30」
				}
				for (int k = from; k < ptxt.Length; k++)
				{
					if (ptxt[k] < '0' || ptxt[k] > '9') continue;
					int j = k;
					while (j < ptxt.Length && ptxt[j] >= '0' && ptxt[j] <= '9') j++;
					int v0;
					if (int.TryParse(ptxt.Substring(k, j - k), out v0)) { nWin = v0; break; }
					k = j;
				}
				if (nWin < 2 || nWin > 99) nWin = 29;
				// 调试用：QF_NWIN 可强制窗口期数，便于和桌面版逐项比对
				string ovn = Environment.GetEnvironmentVariable("QF_NWIN");
				if (!string.IsNullOrEmpty(ovn) && int.TryParse(ovn, out int ovv) && ovv >= 2 && ovv <= 99) nWin = ovv;
				int clsL = (int)last.F[XyZhu.FieldType];
				// 排名只在「本类的模数」里排：尾数类只有 10 个值，若按 1..49 排，
				// 39 个空槽（次数 0）都会被算成「更小」，名次会虚高到 40 名。
				int mogL = XyFanText.ModOf(clsL);
				if (mogL < 1 || mogL > 49) mogL = 49;
				Func<XyZhu, int, int> RankOf = delegate (XyZhu zz, int v)
				{
					int c = (int)zz.F[v];
					// 定位 = 次数「去重」升序后的档位（相同次数同名次）。
					HashSet<int> seen = new HashSet<int>();
					int r = 1;
					for (int u = 1; u <= mogL && u < zz.F.Length; u++)
					{
						int cu = (int)zz.F[u];
						if (cu < c && seen.Add(cu)) r++;
					}
					return r;
				};
				Func<XyZhu, int> DrawnRank = delegate (XyZhu zz)
				{
					int pz = (int)zz.F[XyZhu.FieldPos];
					// 记录里的 FieldPos 指向「上期」行号，开奖值属于下一期：必须 +1。
					// 否则统计出来的名次分布全是错的（bestRank 变成 1/2，逍遥应为 6）。
					pz += 1;
					if (run.Rows == null || pz < 0 || pz >= run.Rows.Count) return 0;
					XyVerify.Row row = run.Rows[pz];
					string dn = XyW2Engine.DirName(run.State.Dir);
					int ball = (dn != null && dn.IndexOf("特", StringComparison.Ordinal) >= 0) ? row.Balls[6] : row.Balls[0];
					int d = XyClassValue.Of(clsL, ball, Year(run));
					if (d <= 0 || d >= zz.F.Length) return 0;
					return RankOf(zz, d);
				};
				if (Environment.GetEnvironmentVariable("QF_DUMP2") == "1")
				{
					for (int i = run.State.DataCenter.Count - 1; i >= 0; i--)
					{
						XyZhu zz2 = run.State.DataCenter[i];
						if (zz2 == null || zz2.F[XyZhu.FieldType] < 0) continue;
						int pz2 = (int)zz2.F[XyZhu.FieldPos];
						int bl2 = -1, dd2 = -1, rk2 = 0;
						if (run.Rows != null && pz2 >= 0 && pz2 < run.Rows.Count)
						{
							XyVerify.Row rw = run.Rows[pz2];
							string dn2 = XyW2Engine.DirName(run.State.Dir);
							bl2 = (dn2 != null && dn2.IndexOf("特", StringComparison.Ordinal) >= 0) ? rw.Balls[6] : rw.Balls[0];
							dd2 = XyClassValue.Of(clsL, bl2, Year(run));
							if (dd2 > 0 && dd2 < zz2.F.Length) rk2 = RankOf(zz2, dd2);
						}
						StringBuilder cl2 = new StringBuilder();
						cl2.Append("DRANK,").Append(pz2).Append(',').Append(bl2).Append(',').Append(dd2).Append(',').Append(rk2);
						for (int vv = 1; vv <= 10 && vv < zz2.F.Length; vv++) cl2.Append(',').Append((int)zz2.F[vv]);
						Console.WriteLine(cl2.ToString());
					}
				}
				int[] rc = new int[64];
				int got = 0;
				for (int i = run.State.DataCenter.Count - 1; i >= 0 && got < nWin; i--)
				{
					XyZhu zz = run.State.DataCenter[i];
					if (zz == null || zz.F[XyZhu.FieldType] < 0) continue;
					got++;
					int r = DrawnRank(zz);
					if (r > 0 && r < rc.Length) rc[r]++;
				}
				int bestRank = 0, bestCount = 0;
				for (int r = 1; r < rc.Length; r++)
					if (rc[r] > bestCount) { bestCount = rc[r]; bestRank = r; }
				if (bestRank > 0)
				{
					// 先把名次全部算完再改写：原来是在循环里边排名边把 F[v] 改成 0/1，
					// 后面几个值的排名读到的已经是被改过的数组，结果自己污染自己。
					// F[1]=方向、F[10]=位置、F[54]=类型 跟"每个值出现没出现"共用同一个数组，
					// 排名写回 0/1 时会把这三项一起抹掉（尾数类 mogL=10 正好覆盖 1 和 10）。
					// 所以先存下来，写完再还原，否则后面读到的类永远是 0 → 尾数类显示成单特类。
					int keepDir = (int)last.F[XyZhu.FieldDir];
					int keepPos = (int)last.F[XyZhu.FieldPos];
					int keepType = (int)last.F[XyZhu.FieldType];
					int[] ranksL = new int[mogL + 1];
					for (int v = 1; v <= mogL && v < last.F.Length; v++) ranksL[v] = RankOf(last, v);
					for (int v = 1; v <= mogL && v < last.F.Length; v++) last.F[v] = (ranksL[v] == bestRank) ? 1 : 0;
					for (int v = mogL + 1; v < last.F.Length; v++) last.F[v] = 0;
					last.F[XyZhu.FieldDir] = keepDir;
					last.F[XyZhu.FieldPos] = keepPos;
					last.F[XyZhu.FieldType] = keepType;
					run.Notes.Add(Desc(step) + "：近期定位出最多=" + nWin + "，出最多的定位编号=" + bestRank + "（" + bestCount + " 次）");
				}
			}
			catch
			{
			}
			StringBuilder sbL = new StringBuilder();
			run.Notes.Add("数据中心 " + run.State.DataCenter.Count + " 条；本期记录类="
				+ (int)last.F[XyZhu.FieldType] + "，pos=" + posL);
			sbL.Append("方案: ").Append(XyFanResult.ShortName(XyFanResult.CurrentFanPath(run)))
			   // 期数口径（2026-12-10 统一）：这里原来把「位置」当 4 位期号写（2026年1439期），
			   // 改成写目标期的真实期号（2026年第344期），FALS/位置另由数据中心那行承载。
			   .Append(' ').Append(run.Rows != null && posL >= 0 && posL < run.Rows.Count
					? XyFal.TargetQiB(run.Rows, posL) : Year(run) + "年").Append(' ')
			   .Append(XyClassValue.NameOf((int)last.F[XyZhu.FieldType])).Append(' ')
			   .Append(XyW2Engine.DirName(run.State.Dir)).Append("方向 计算结果\n");
			sbL.Append(XyFanTiqu.ShowTongji(last, run.Rows, posL, true, true));
			return Store(run, step, sbL.ToString(), last.Clone());
		}
		List<List<Xy6Tiaojian>> tj = Xy6Zuhe.Parse(param ?? "");
		if (tj.Count == 0)
		{
			run.Gaps.Add(Desc(step) + "：组合条件文本为空或解析不出条件（m_iPosPathfile=" + step.PosPathfile + "）");
			return false;
		}
		if (daicishu)
		{
			int saveTo = step.ResultSaveTo - 1;
			if (step.ResultMake != 1 || saveTo < 0 || saveTo >= XyFanState.TempCount)
			{
				run.Gaps.Add(Desc(step) + "：带次数的数据中心组合处理要求提取方式=取结果综合(1)、存暂存器 1..11，"
					+ "本步骤是「" + XyFanNames.ResultMakeName(step.ResultMake) + "」/存" + step.ResultSaveTo);
				return false;
			}
		}

		List<Xy6Rec> recs = new List<Xy6Rec>();
		List<int> poses = new List<int>();
		int cls = 0;
		bool haveCls = false;
		for (int i = 0; i < run.State.DataCenter.Count; i++)
		{
			XyZhu z = run.State.DataCenter[i];
			if (z == null || z.F[XyZhu.FieldType] < 0) continue;
			int pos = (int)z.F[XyZhu.FieldPos];
			Xy6Rec rec = ToRec(z, run.Rows, pos, (int)z.F[XyZhu.FieldDir]);
			if (rec == null) continue;
			if (!haveCls) { cls = rec.Cls; haveCls = true; }
			recs.Add(rec);
			poses.Add(pos);
		}
		if (recs.Count == 0)
		{
			run.Gaps.Add(Desc(step) + "：数据中心里的记录都没有有效数据");
			return false;
		}

		Xy6FenzuEngine eng = new Xy6FenzuEngine();
		eng.Tiaojian = tj;
		int[] mask = new int[50];
		int n = eng.ApplyConditions(recs, mask);
		int lastPos = poses[poses.Count - 1];
		XyZhu tiqu = XyFanText.Empty();
		StringBuilder sb = new StringBuilder();
		if (n > 0)
		{
			tiqu.F[XyZhu.FieldType] = cls;
			tiqu.F[XyZhu.FieldPos] = lastPos;
			tiqu.F[XyZhu.FieldDir] = run.State.Dir;
			for (int v = 1; v <= 49; v++) if (mask[v] > 0) tiqu.F[v] = 1;
			if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1")
			{
				try
				{
					StringBuilder dbg = new StringBuilder();
					for (int v = 1; v <= 49; v++) if (tiqu.F[v] > 0) dbg.Append(v.ToString("00")).Append(' ');
					System.Console.Error.WriteLine("[数据中心组合] n=" + n + " 提取码=" + dbg.ToString());
				}
				catch
				{
				}
			}
			sb.Append("数据中心组合处理(").Append(Xy6Zuhe.Text(tj)).Append(")：筛出 ").Append(n).Append(" 项\n");
			sb.Append(XyFanTiqu.ShowTongji(tiqu, run.Rows, lastPos, true, false));
		}
		else
		{
			// 源码这里 nRet 仍是 1（步骤不算失败），只是没有筛出东西。
			// 但「筛不出」有两种完全不同的原因，原来一句话都报成「数据中心 N 期里没有筛出取值」，
			// 看起来就像「期数不够」。这里把最常见的一种点出来：数据中心最近一期那一行
			// 的取值次数全是 0 —— 那是「送数据中心」的上一步（查询/批量）本身没命中公式，
			// 跟数据中心里存了几期无关（源码 TiquXyZuheJueduiDingwei 55780 先判
			// 「次数不全一样」，次数全 0 一律不成立）。
			string why = "";
			Xy6Rec tail = recs[recs.Count - 1];
			bool allZero = true;
			for (int v = 1; v <= tail.Mod && v < tail.Count.Length; v++)
			{
				if (tail.Count[v] != 0) { allZero = false; break; }
			}
			if (allZero)
			{
				why = "（数据中心最近一期那一行的次数全是 0：送数据中心那一步没有命中公式，不是期数不够）";
			}
			run.Notes.Add(Desc(step) + "：组合条件「" + Xy6Zuhe.Text(tj) + "」在数据中心 " + recs.Count
				+ " 期里没有筛出取值" + why);
			return true;
		}

		if (daicishu)
		{
			run.State.TempAppend(step.ResultSaveTo, sb.ToString() + "\n");
			return Store(run, step, sb.ToString(), XyFanText.Empty());
		}
		return Store(run, step, sb.ToString(), tiqu);
	}

	/// <summary>次数数组 → Xy6Rec（窗口6 的提取条件引擎要这个类型）。</summary>
	private static Xy6Rec ToRec(XyZhu z, List<XyVerify.Row> rows, int pos, int dir)
	{
		if (z == null || z.F[XyZhu.FieldType] < 0) return null;
		int cls = (int)z.F[XyZhu.FieldType];
		if (!XyFanText.ValidClass(cls)) return null;
		Xy6Rec r = new Xy6Rec();
		r.Cls = cls;
		r.Mod = XyFanText.ModOf(cls);
		r.Period = pos;
		for (int v = 1; v <= 49 && v < z.F.Length; v++)
		{
			int c = (int)z.F[v];
			r.Count[v] = c < 0 ? 0 : c;
		}
		if (rows != null && pos >= 0 && pos < rows.Count) r.Drawn = Xy56.Drawn(rows[pos], cls, dir);
		return r;
	}

	private static List<Xy6Rec> ToRecs(XyFanRun run, List<XyZhu> periods, List<int> poses, int cls)
	{
		List<Xy6Rec> list = new List<Xy6Rec>();
		for (int i = 0; i < periods.Count; i++)
		{
			Xy6Rec r = ToRec(periods[i], run.Rows, poses[i], run.State.Dir);
			if (r == null)
			{
				r = new Xy6Rec();
				r.Cls = cls;
				r.Mod = XyFanText.ModOf(cls);
				r.Period = poses[i];
				r.Drawn = new int[0];
			}
			list.Add(r);
		}
		return list;
	}
}

