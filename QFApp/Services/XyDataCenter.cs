using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace QFApp.Services;

// ============================================================================
// 数据中心本体 —— 逐条对照 Dth742 BaseData.cpp（GBK 源码，行号 = GBK 解码后的行号）
//
// 原版数据结构（BaseData.h 174 / 401）：
//   typedef long long55[55];
//   struct XIAZHU { long55 m_nfield; };              // 55 个 long，无别的成员
//   typedef CArrayT_0<XIAZHU,XIAZHU&> XiaZhuDA1;     // 可变长数组
//   XiaZhuDA1 g_xiazhuDA1Cpu;                        // ★ 全局数据中心（本文件 = XyDataCenter）
//
//   m_nfield 的约定（全源码统一）：
//     [1 .. 该类模数]  取值/次数
//     [52]            期次位置 nPosScroll
//     [53]            方向 nFangxiang（0..5 平码一~六，6 特码，7 平码全部，8 全部）
//     [54]            公式类 nTypeGongshi；-1 = 空/无效行
//
// 本文件实现的原版函数：
//   SendDataCeterDuoqi            58191  多期送数据中心：先 SetSize(0)，再整表复制
//   SendDataCeterYiqi             58222  一期送数据中心：先 SetSize(0)，再 Add 一条
//   MakeFanganJieguoTiqu(14 支)   48393  mode == 14 → SendDataCeterYiqi(xiazhu)
//   MakeFanganJieguoToDataCenter  48639  取前 N 期整表 → SendDataCeterDuoqi（无 mode 判断）
//   MakeDataCenterYuxianTiqu      48455  数据中心各期先按 1..13 提取一遍（原地替换每行）
//   GetXyDataCenterZuheResult     57892  组合提取：行 = 或，行内项 = 且
//   MakeXyDataCenterZuhe          55558  GetXyDataCenterZuheResult + 1..13 提取
//   MakeXyDataCenterZuheDaicishu  55597  组合结果 + ShowXyBufenTongjiShuju（带次数）
//   MakeXyDataCenterToRichedit    53975  显示：「数据中心数据:」+ 每组一行 [FALS%04d]
//   ShowXyBufenTongjiShuju        37499  只显示被提取项的〖N次〗行（★特码 / ☆平码）
//   TiquTiaojianData              41679  1..13 提取本体
//
// 清空时机（原版语义，照抄调用点，不自己发明）：
//   1) 两个「送」入口自己先清空（58198 / 58227）：
//      · 一期一送（SendYiqi）  → 整表只剩这一条；
//      · 多期一送（SendDuoqi） → 整表正好是这 N 条。
//   2) 各窗口 / 方案步骤在本期开始、且 m_bResultMake == 14 时先清空：
//      19366 19574 27806 28076 28746 29177 34597 43614 43833 44018 44173 45635
//      48064 48403 48582 48706 54473 58255（MakeXy6NewFenzuTiqu 58242 内）
//      —— 本文件用 BeginPeriod() 表达这个动作（等价 SetSize(0)）。
//      另有 FanganXy.cpp 3266 的 DuoqiJishuanSongDataCenter（多期计算）：
//      先清空、循环 N 期收集到 xiaZhuDA1Qici，最后一次性 SendDataCeterDuoqi。
//   3) 显示（53975）与提取（57892 / 55558 / 55597）是「只读」，不清空。
//
// 依赖说明（这些类型不在本文件里，是既有移植）：
//   XyZhu         XyFuncs_Window7.cs   —— XIAZHU 的移植（long F[55] + 52/53/54 常量）
//   XyFanStep     XyFuncs_Window7.cs   —— STEPOFFANGAN 的一个结点（1..13 提取参数）
//   XyFanTiqu     XyFuncs_Window7.cs   —— TiquTiaojianData 41679 的逐分支移植
//   Xy6Tiqu       XyFuncs_Window6.cs   —— 19 种组合条件本体（TiquXyZuhe* 55644~57752）
//   Xy6FenzuEngine XyFuncs_Window6.cs  —— GetXyDataCenterZuheResult 57892 的移植
// 即：条件本体只有一份，本文件只负责「存 / 清 / 送 / 取 / 显示」，不另写第二套算法。
// ============================================================================

/// <summary>
/// 数据中心的一行 —— 等价原版 XIAZHU（long55 m_nfield）。
/// 直接保有 55 个 long，字段含义与源码完全一致（52 期次 / 53 方向 / 54 公式类）。
/// </summary>
internal sealed class XyDcPeriod
{
	public const int FieldSize = 55;
	public const int FieldPos = 52;
	public const int FieldDir = 53;
	public const int FieldType = 54;

	public readonly long[] F = new long[FieldSize];

	/// <summary>该期送进来时的结果文本（可空）——Show 里原样显示，便于对照。</summary>
	public string Text = "";

	/// <summary>「2022年第171期」；空则显示时按 Pos 拼。</summary>
	public string QiText = "";

	/// <summary>该期开出的取值（同位/同次类条件要用；来自开奖记录，可为空）。</summary>
	public int[] Drawn = new int[0];

	public XyDcPeriod()
	{
		F[FieldType] = -1;
	}

	public int ClassIdx
	{
		get { return (int)F[FieldType]; }
		set { F[FieldType] = value; }
	}

	public int Dir
	{
		get { return (int)F[FieldDir]; }
		set { F[FieldDir] = value; }
	}

	public int Pos
	{
		get { return (int)F[FieldPos]; }
		set { F[FieldPos] = value; }
	}

	/// <summary>公式类合法（原版 nTypeGongshi >= 0 && < g_nTypeCountXiazhu）。</summary>
	public bool IsValid
	{
		get { return XyClassValue.IsValid(ClassIdx); }
	}

	/// <summary>该类模数（m_NewShuxingDickDA1Xy[类].m_nTotal）；类无效按 49。</summary>
	public int Mod
	{
		get
		{
			int c = ClassIdx;
			return XyClassValue.IsValid(c) ? XyClassValue.ModOf(c) : 49;
		}
	}

	/// <summary>[1..mod] 里非 0 的个数（原版提取的「有效项」个数）。</summary>
	public int ValueCount(int mod)
	{
		if (mod <= 0) mod = Mod;
		int n = 0;
		for (int v = 1; v <= mod && v < FieldSize; v++)
		{
			if (F[v] != 0) n++;
		}
		return n;
	}

	public XyDcPeriod Clone()
	{
		XyDcPeriod p = new XyDcPeriod();
		Array.Copy(F, p.F, FieldSize);
		p.Text = Text;
		p.QiText = QiText;
		p.Drawn = Drawn == null ? new int[0] : (int[])Drawn.Clone();
		return p;
	}

	public XyZhu ToZhu()
	{
		XyZhu z = new XyZhu();
		Array.Copy(F, z.F, FieldSize);
		return z;
	}

	/// <summary>
	/// XIAZHU → 一行。pos &gt; 0 时覆盖 m_nfield[52]（源码 48432-48434 / 48676 也是这么写的），
	/// dir &gt;= 0 时覆盖 [53]。rows 给了就顺手取该期期次文本与开出值。
	/// </summary>
	public static XyDcPeriod FromZhu(XyZhu zhu, int pos, int dir, string text, List<XyVerify.Row> rows)
	{
		XyDcPeriod p = new XyDcPeriod();
		if (zhu != null) Array.Copy(zhu.F, p.F, FieldSize);
		if (pos > 0) p.Pos = pos;
		if (dir >= 0) p.Dir = dir;
		p.Text = text == null ? "" : text;
		p.AttachDraw(rows);
		return p;
	}

	/// <summary>按自己的 Pos / ClassIdx / Dir 从开奖记录取「本期期次文本 + 开出取值」。</summary>
	public void AttachDraw(List<XyVerify.Row> rows)
	{
		if (rows == null || Pos <= 0 || Pos >= rows.Count) return;
		XyVerify.Row row = rows[Pos];
		if (row == null) return;
		// 期数口径（2026-12-10 统一）：Pos 是基准行（列里要判 ★☆ 的那一期），
		// 而这一块写出去的期号是**目标期**（基准 + 1），见 ShowPeriod 的 [FALS]。
		QiText = XyFal.TargetQiB(rows, Pos);
		Drawn = Xy56.Drawn(row, ClassIdx, Dir);
	}
}

/// <summary>
/// TiquTiaojianData（41679）用到的「1..13 提取方式 + 取舍参数」。
/// 字段与 STEPOFFANGAN 里那几个成员一一对应，方便从方案步骤直接取（FromStep）。
/// </summary>
internal sealed class XyDcTiquSpec
{
	/// <summary>m_bResultMake：1..13 提取方式，14 直送数据中心，0 不提取。</summary>
	public int Mode = 1;

	public int QuZhuiduo;
	public int QuZhuiduoWeishu = 1;
	public int QuZhuishao;
	public int QuZhuishaoWeishu = 1;
	public int QuZhongjian;
	public int QuZhongjianStart;
	public int QuZhongjianEnd;

	public int SheZhuiduo;
	public int SheZhuiduoWeishu = 1;
	public int SheZhuishao;
	public int SheZhuishaoWeishu = 1;
	public int SheZhongjian;
	public int SheZhongjianStart;
	public int SheZhongjianEnd;

	public bool IsExtract
	{
		get { return Mode >= 1 && Mode <= 13; }
	}

	/// <summary>只指定提取方式，取舍参数全不启用（= 取该方式的全部命中项）。</summary>
	public XyDcTiquSpec()
	{
	}

	public XyDcTiquSpec(int mode)
	{
		Mode = mode;
	}

	/// <summary>转成 XyFanTiqu.Tiqu 认识的步骤（只填 TiquTiaojianData 关心的字段）。</summary>
	public XyFanStep ToStep()
	{
		XyFanStep s = new XyFanStep();
		s.ResultMake = Mode;
		s.QuZhuiduo = QuZhuiduo;
		s.QuZhuiduoWeishu = QuZhuiduoWeishu;
		s.QuZhuishao = QuZhuishao;
		s.QuZhuishaoWeishu = QuZhuishaoWeishu;
		s.QuZhongjian = QuZhongjian;
		s.QuZhongjianStart = QuZhongjianStart;
		s.QuZhongjianEnd = QuZhongjianEnd;
		s.SheZhuiduo = SheZhuiduo;
		s.SheZhuiduoWeishu = SheZhuiduoWeishu;
		s.SheZhuishao = SheZhuishao;
		s.SheZhuishaoWeishu = SheZhuishaoWeishu;
		s.SheZhongjian = SheZhongjian;
		s.SheZhongjianStart = SheZhongjianStart;
		s.SheZhongjianEnd = SheZhongjianEnd;
		return s;
	}

	/// <summary>从 .fan 步骤里取出这 14 个字段（m_bResultMake / m_bQuZhuiduo …）。</summary>
	public static XyDcTiquSpec FromStep(XyFanStep step)
	{
		XyDcTiquSpec t = new XyDcTiquSpec();
		if (step == null) return t;
		t.Mode = step.ResultMake;
		t.QuZhuiduo = step.QuZhuiduo;
		t.QuZhuiduoWeishu = step.QuZhuiduoWeishu;
		t.QuZhuishao = step.QuZhuishao;
		t.QuZhuishaoWeishu = step.QuZhuishaoWeishu;
		t.QuZhongjian = step.QuZhongjian;
		t.QuZhongjianStart = step.QuZhongjianStart;
		t.QuZhongjianEnd = step.QuZhongjianEnd;
		t.SheZhuiduo = step.SheZhuiduo;
		t.SheZhuiduoWeishu = step.SheZhuiduoWeishu;
		t.SheZhuishao = step.SheZhuishao;
		t.SheZhuishaoWeishu = step.SheZhuishaoWeishu;
		t.SheZhongjian = step.SheZhongjian;
		t.SheZhongjianStart = step.SheZhongjianStart;
		t.SheZhongjianEnd = step.SheZhongjianEnd;
		return t;
	}

	/// <summary>设置说明文本（例：取最高位（取舍多 &gt; 3））。</summary>
	public string Describe()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append(XyFanNames.ResultMakeName(Mode));
		if (!IsExtract) return sb.ToString();
		List<string> parts = new List<string>();
		if (QuZhuiduo != 0) parts.Add("取多>" + QuZhuiduoWeishu.ToString(CultureInfo.InvariantCulture));
		if (QuZhuishao != 0) parts.Add("取少<" + QuZhuishaoWeishu.ToString(CultureInfo.InvariantCulture));
		if (QuZhongjian != 0)
			parts.Add("取中" + QuZhongjianStart.ToString(CultureInfo.InvariantCulture)
				+ "~" + QuZhongjianEnd.ToString(CultureInfo.InvariantCulture));
		if (SheZhuiduo != 0) parts.Add("舍多>" + SheZhuiduoWeishu.ToString(CultureInfo.InvariantCulture));
		if (SheZhuishao != 0) parts.Add("舍少<" + SheZhuishaoWeishu.ToString(CultureInfo.InvariantCulture));
		if (SheZhongjian != 0)
			parts.Add("舍中" + SheZhongjianStart.ToString(CultureInfo.InvariantCulture)
				+ "~" + SheZhongjianEnd.ToString(CultureInfo.InvariantCulture));
		if (parts.Count > 0) sb.Append("（").Append(string.Join("，", parts.ToArray())).Append("）");
		return sb.ToString();
	}
}

/// <summary>
/// 数据中心 —— 原版全局 g_xiazhuDA1Cpu。
/// 全局实例用 <see cref="Global"/>；需要独立一份（例如一次计算里临时比对）就 new 一个。
/// </summary>
internal sealed class XyDataCenter
{
	/// <summary>源码里前 N 期有上限：nTotalTerms &gt; 0 &amp;&amp; nTotalTerms &lt; 100（48665 / 48520）。</summary>
	public const int MaxTerms = 100;

	/// <summary>全局数据中心（g_xiazhuDA1Cpu）。</summary>
	public static readonly XyDataCenter Global = new XyDataCenter();

	private readonly List<XyDcPeriod> _rows = new List<XyDcPeriod>();

	/// <summary>开奖记录（算 ★/☆ 与期次文本用；可空，不影响存储与提取）。</summary>
	private List<XyVerify.Row> _drawRows;

	public int Count
	{
		get { return _rows.Count; }
	}

	public bool IsEmpty
	{
		get { return _rows.Count == 0; }
	}

	/// <summary>每次内容变化 +1。调用方可据此判断「这次算出来的中心是不是新的」。</summary>
	public int Revision { get; private set; }

	public IList<XyDcPeriod> Rows
	{
		get { return _rows; }
	}

	public XyDcPeriod this[int index]
	{
		get
		{
			if (index < 0 || index >= _rows.Count) return null;
			return _rows[index];
		}
	}

	/// <summary>最后一行（GetXyDataCenterZuheResult 57906 / Daicishu 55618 都取它）。</summary>
	public XyDcPeriod Last
	{
		get { return _rows.Count == 0 ? null : _rows[_rows.Count - 1]; }
	}

	public List<XyVerify.Row> DrawRows
	{
		get { return _drawRows; }
		set { _drawRows = value; }
	}

	public void AttachDrawRows(List<XyVerify.Row> rows)
	{
		_drawRows = rows;
	}

	// ---------------------------------------------------------------- 清空 / 容量

	/// <summary>原版 g_xiazhuDA1Cpu.SetSize(0)。</summary>
	public void Clear()
	{
		if (_rows.Count == 0) return;
		_rows.Clear();
		Revision++;
	}

	/// <summary>
	/// 各期开始前清空（原版 20 处
	/// <c>if(m_bResultMake == 14 &amp;&amp; g_xiazhuDA1Cpu.GetSize() &gt; 0) g_xiazhuDA1Cpu.SetSize(0);</c>，
	/// 行号见文件头；另有 FanganXy.cpp 3266 的多期计算入口）。
	/// </summary>
	public void BeginPeriod()
	{
		Clear();
	}

	/// <summary>
	/// 原版 CArrayT_0::SetSize：扩容补空行（内存清零 → m_nfield[54] = -1），缩容截断。
	/// </summary>
	public void SetSize(int n)
	{
		if (n < 0) n = 0;
		bool changed = false;
		while (_rows.Count < n)
		{
			_rows.Add(new XyDcPeriod());
			changed = true;
		}
		if (_rows.Count > n)
		{
			_rows.RemoveRange(n, _rows.Count - n);
			changed = true;
		}
		if (changed) Revision++;
	}

	// ---------------------------------------------------------------- 送数据中心

	/// <summary>
	/// SendDataCeterDuoqi（58191）：先 SetSize(0)，再整表复制。
	/// 返回值 = 送进去的期数。
	/// </summary>
	public int SendDuoqi(IList<XyDcPeriod> src)
	{
		// 先取副本再清空：src 可能就是本对象的 Rows（自己送自己）
		List<XyDcPeriod> copy = new List<XyDcPeriod>();
		if (src != null)
		{
			for (int i = 0; i < src.Count; i++)
			{
				if (src[i] != null) copy.Add(src[i].Clone());
			}
		}
		Clear();
		for (int i = 0; i < copy.Count; i++) _rows.Add(copy[i]);
		Revision++;
		return _rows.Count;
	}

	/// <summary>
	/// SendDataCeterDuoqi 的另一种入参：一组 XIAZHU + 统一方向
	/// （MakeFanganJieguoToDataCenter 48674-48678 先给每行写方向，再整表送）。
	/// </summary>
	public int SendDuoqi(IList<XyZhu> zhus, int dir, IList<string> texts)
	{
		// 同样先落地成 XyDcPeriod 再清空，避免入参与本对象发生别名
		List<XyDcPeriod> copy = new List<XyDcPeriod>();
		if (zhus != null)
		{
			for (int i = 0; i < zhus.Count; i++)
			{
				if (zhus[i] == null) continue;
				string text = (texts != null && i < texts.Count) ? texts[i] : "";
				copy.Add(XyDcPeriod.FromZhu(zhus[i], -1, dir, text, _drawRows));
			}
		}
		Clear();
		for (int i = 0; i < copy.Count; i++) _rows.Add(copy[i]);
		Revision++;
		return _rows.Count;
	}

	/// <summary>
	/// SendDataCeterYiqi（58222）：先 SetSize(0)，再 Add 一条。
	/// 一期一送只留这一行，所以「清空」不是可选项，是语义本身。
	/// </summary>
	public int SendYiqi(XyZhu zhu, string text)
	{
		Clear();
		if (zhu != null) _rows.Add(XyDcPeriod.FromZhu(zhu, -1, -1, text, _drawRows));
		Revision++;
		return _rows.Count;
	}

	/// <summary>SendDataCeterYiqi 的行版本。</summary>
	public int SendYiqi(XyDcPeriod period)
	{
		Clear();
		if (period != null) _rows.Add(period.Clone());
		Revision++;
		return _rows.Count;
	}

	/// <summary>
	/// MakeFanganJieguoTiqu（48393）的 mode==14 分支 + MakeFanganJieguoToDataCenter（48639）：
	/// 把「方案结果」的前 N 期整表送进去；N == 1 就是 SendYiqi 的语义（整表只剩一行）。
	/// </summary>
	/// <returns>送进去的期数</returns>
	public int SendFanganResult(IList<XyZhu> periods, int dir, IList<string> texts)
	{
		return SendDuoqi(periods, dir, texts);
	}

	// ---------------------------------------------------------------- 逐期提取

	/// <summary>
	/// TiquTiaojianData（41679）逐期提取，返回每期的结果（不动数据中心本身）。
	/// 方案后期处理「结果提取 1..13」就是这个口径：一期一组 0/1 标记。
	/// </summary>
	public List<XyDcPeriod> ExtractAll(XyDcTiquSpec spec)
	{
		List<XyDcPeriod> list = new List<XyDcPeriod>(_rows.Count);
		if (spec == null || !spec.IsExtract) return list;
		XyFanStep step = spec.ToStep();
		for (int i = 0; i < _rows.Count; i++)
		{
			XyDcPeriod src = _rows[i];
			XyDcPeriod dst = ExtractOne(src, step);
			list.Add(dst);
		}
		return list;
	}

	/// <summary>
	/// MakeDataCenterYuxianTiqu（48455）：数据中心各期先按 1..13 提取一遍，结果原地替换。
	/// 源码只有在 0 &lt; m_bResultMake &lt; 14 时才动；14/0 时一行都不改。
	/// </summary>
	/// <returns>被替换的期数</returns>
	public int PreExtract(XyDcTiquSpec spec)
	{
		if (spec == null || !spec.IsExtract || _rows.Count == 0) return 0;
		XyFanStep step = spec.ToStep();
		for (int i = 0; i < _rows.Count; i++)
		{
			XyDcPeriod src = _rows[i];
			XyDcPeriod dst = ExtractOne(src, step);
			dst.Drawn = src.Drawn;
			_rows[i] = dst;
		}
		Revision++;
		return _rows.Count;
	}

	/// <summary>一期一次 TiquTiaojianData（xiazhuR → xiazhuD）。</summary>
	private static XyDcPeriod ExtractOne(XyDcPeriod src, XyFanStep step)
	{
		if (src == null) return new XyDcPeriod();
		XyZhu outZhu = XyFanTiqu.Tiqu(src.ToZhu(), step);
		// 源码 41688-41689：xiazhuD 先清零、[54] = -1；提取不成立时就是这个空结果。
		XyDcPeriod dst = XyDcPeriod.FromZhu(outZhu, src.Pos, src.Dir, src.Text, null);
		dst.QiText = src.QiText;
		return dst;
	}

	// ---------------------------------------------------------------- 组合提取

	/// <summary>
	/// GetXyDataCenterZuheResult（57892）：逐条（或）逐项（且）筛出要提取的取值。
	/// 条件本体与 57892 的算法在 XyFuncs_Window6（Xy6Tiqu / Xy6FenzuEngine.ApplyConditions），
	/// 这里只把数据中心的行转成它认识的 Xy6Rec，保证同一套条件得到同一份结果。
	/// </summary>
	/// <param name="conditions">行 = 或；行内 = 且（Xy6Zuhe.Parse 的产物）</param>
	/// <param name="nHit">命中项数（源码返回值 nRet）</param>
	/// <returns>0/1 标记的一行；没命中返回 null（源码返回 0 且 [54] = -1）</returns>
	public XyDcPeriod GetZuheResult(IList<List<Xy6Tiaojian>> conditions, out int nHit)
	{
		nHit = 0;
		if (_rows.Count == 0 || conditions == null || conditions.Count == 0) return null;
		// 源码 57912-57913：期次/方向/公式类都取自最后一行，取不到就整段不成立
		XyDcPeriod cur = _rows[_rows.Count - 1];
		if (!cur.IsValid) return null;
		List<Xy6Rec> recs = ToRecs();
		Xy6FenzuEngine engine = new Xy6FenzuEngine();
		engine.Tiaojian = new List<List<Xy6Tiaojian>>();
		for (int i = 0; i < conditions.Count; i++)
		{
			List<Xy6Tiaojian> line = conditions[i];
			if (line == null || line.Count == 0) continue;
			engine.Tiaojian.Add(new List<Xy6Tiaojian>(line));
		}
		if (engine.Tiaojian.Count == 0) return null;

		int[] mask = new int[50];
		nHit = engine.ApplyConditions(recs, mask);
		if (nHit <= 0) return null;

		// 源码 57906-57918：类型/方向/期次取数据中心的最后一行
		XyDcPeriod ret = new XyDcPeriod();
		ret.ClassIdx = cur.ClassIdx;
		ret.Dir = cur.Dir;
		ret.Pos = cur.Pos;
		ret.QiText = cur.QiText;
		for (int v = 1; v < 50; v++) ret.F[v] = mask[v];
		return ret;
	}

	/// <summary>MakeXyDataCenterZuhe（55558）：组合提取 + 1..13 提取。</summary>
	public XyDcPeriod MakeZuhe(IList<List<Xy6Tiaojian>> conditions, XyDcTiquSpec spec, out int nHit)
	{
		XyDcPeriod zuhe = GetZuheResult(conditions, out nHit);
		if (zuhe == null) return null;
		if (spec == null || !spec.IsExtract) return zuhe;
		return ExtractOne(zuhe, spec.ToStep());
	}

	/// <summary>MakeXyDataCenterZuheDaicishu（55597）：组合结果 + 带次数的提取文本。</summary>
	public string MakeZuheDaiCishu(IList<List<Xy6Tiaojian>> conditions, out int nHit)
	{
		XyDcPeriod zuhe = GetZuheResult(conditions, out nHit);
		if (zuhe == null) return "";
		XyDcPeriod root = Last;
		string text = ShowBufen(root, zuhe);
		return text.Length == 0 ? "" : text + "\n";
	}

	/// <summary>数据中心的行 → Xy6Rec（XyFuncs_Window6 的组合提取引擎用）。</summary>
	public List<Xy6Rec> ToRecs()
	{
		List<Xy6Rec> list = new List<Xy6Rec>(_rows.Count);
		for (int i = 0; i < _rows.Count; i++)
		{
			XyDcPeriod p = _rows[i];
			Xy6Rec r = new Xy6Rec();
			r.Cls = p.ClassIdx;
			r.Mod = p.Mod;
			r.Period = p.Pos;
			int mod = p.Mod;
			for (int v = 1; v <= mod && v < 50; v++) r.Count[v] = (int)p.F[v];
			r.Drawn = p.Drawn == null ? new int[0] : (int[])p.Drawn.Clone();
			list.Add(r);
		}
		return list;
	}

	// ---------------------------------------------------------------- 显示

	/// <summary>
	/// MakeXyDataCenterToRichedit（53975）的输出格式：
	///   数据中心数据:
	///   2022年第171期,数据中心第1组数据:[FALS0171]
	///   〖3次〗:01,02,(2码)
	/// </summary>
	public string Show()
	{
		StringBuilder sb = new StringBuilder();
		if (_rows.Count == 0)
		{
			sb.Append("数据中心为空。").Append('\n');
			return sb.ToString();
		}
		sb.Append("数据中心数据:").Append('\n');
		for (int i = 0; i < _rows.Count; i++) sb.Append(ShowPeriod(i));
		return sb.ToString();
	}

	/// <summary>第 index 组（0 起）那一行 + 该期数据块。</summary>
	public string ShowPeriod(int index)
	{
		if (index < 0 || index >= _rows.Count) return "";
		XyDcPeriod p = _rows[index];
		StringBuilder sb = new StringBuilder();
		sb.Append(QiOf(p)).Append(",数据中心第").Append((index + 1).ToString(CultureInfo.InvariantCulture))
			// FALS = 目标期位置（= 基准行 p.Pos + 1），与前面那期号同一期（XyFal）
			.Append("组数据:[FALS").Append(XyFal.OfBase(p.Pos).ToString("0000", CultureInfo.InvariantCulture)).Append(']').Append('\n');
		string block = DataBlock(p);
		if (block.Length > 0) sb.Append(block).Append('\n');
		return sb.ToString();
	}

	/// <summary>一行的「〖N次〗:…」数据块（ShowXyTongjiShuju 37570，带 (N码)）。</summary>
	public string DataBlock(XyDcPeriod p)
	{
		if (p == null || !p.IsValid) return "";
		return XyFanTiqu.ShowTongji(p.ToZhu(), _drawRows, p.Pos, true, false);
	}

	/// <summary>
	/// ShowXyBufenTongjiShuju（37499）：只显示被提取到的项，按次数分行；
	/// 本期开出标 ★（特码）/ ☆（平码）。次数顺序是 InsertDwordData（37841）的升序去重。
	/// </summary>
	public string ShowBufen(XyDcPeriod root, XyDcPeriod tiqu)
	{
		if (root == null || tiqu == null || !root.IsValid) return "";
		int mod = root.Mod;
		long[] kaichu = XyFanTiqu.Kaichu(_drawRows, root.Pos, root.ClassIdx, root.Dir);
		int year = YearOf(root.Pos);

		List<int> cishu = new List<int>();
		for (int v = 1; v <= mod && v < XyDcPeriod.FieldSize; v++)
		{
			if (tiqu.F[v] <= 0) continue;
			int c = (int)root.F[v];
			if (!cishu.Contains(c)) cishu.Add(c);
		}
		cishu.Sort();

		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < cishu.Count; i++)
		{
			int c = cishu[i];
			StringBuilder line = new StringBuilder();
			line.Append('〖').Append(c.ToString(CultureInfo.InvariantCulture)).Append("次〗:");
			int nCode = 0;
			for (int v = 1; v <= mod && v < XyDcPeriod.FieldSize; v++)
			{
				if (root.F[v] != c) continue;
				if (tiqu.F[v] <= 0) continue;
				if (v < kaichu.Length && kaichu[v] > 0) line.Append(kaichu[v] == 2 ? "★" : "☆");
				line.Append(XyW2Engine.ValueText(root.ClassIdx, v, year)).Append(',');
				nCode++;
			}
			if (nCode > 0) sb.Append(line).Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>一句话摘要（「数据中心现有 5 期…」），给功能输出用。</summary>
	public string Summary()
	{
		if (_rows.Count == 0) return "数据中心：空。";
		XyDcPeriod first = _rows[0];
		XyDcPeriod last = _rows[_rows.Count - 1];
		StringBuilder sb = new StringBuilder();
		sb.Append("数据中心：").Append(_rows.Count.ToString(CultureInfo.InvariantCulture)).Append(" 期");
		if (first.IsValid)
		{
			sb.Append("（").Append(QiOf(first));
			if (_rows.Count > 1) sb.Append(" … ").Append(QiOf(last));
			sb.Append("，").Append(XyClassValue.NameOf(first.ClassIdx));
			sb.Append("，").Append(XyW2Engine.DirName(first.Dir)).Append("方向）");
		}
		sb.Append('\n');
		return sb.ToString();
	}

	private string QiOf(XyDcPeriod p)
	{
		if (p == null) return "";
		if (!string.IsNullOrEmpty(p.QiText)) return p.QiText;
		if (_drawRows != null && p.Pos > 0 && p.Pos < _drawRows.Count)
		{
			XyVerify.Row row = _drawRows[p.Pos];
			if (row != null)
				return row.Year.ToString(CultureInfo.InvariantCulture) + "年第"
					+ row.Period.ToString("000", CultureInfo.InvariantCulture) + "期";
		}
		return "第" + p.Pos.ToString(CultureInfo.InvariantCulture) + "期";
	}

	private int YearOf(int pos)
	{
		if (_drawRows != null && pos >= 0 && pos < _drawRows.Count)
		{
			XyVerify.Row row = _drawRows[pos];
			if (row != null && row.Year > 0) return row.Year;
		}
		if (_rows.Count > 0)
		{
			XyDcPeriod p = _rows[_rows.Count - 1];
			if (_drawRows != null && p.Pos >= 0 && p.Pos < _drawRows.Count && _drawRows[p.Pos] != null)
				return _drawRows[p.Pos].Year;
		}
		return DateTime.Now.Year;
	}

	// ---------------------------------------------------------------- 口径换算

	/// <summary>
	/// 多期提取结果按「号码」累加（XyModeDataToStandNo / HebinXyDuoleixingTongji 42821 的口径）：
	/// 单特类就是号码本身；其它类把取值折回 1..49 的号码。
	/// </summary>
	public long[] AccumulateStandard(IList<XyDcPeriod> results)
	{
		long[] sum = new long[XyDcPeriod.FieldSize];
		if (results == null) return sum;
		for (int i = 0; i < results.Count; i++)
		{
			XyDcPeriod p = results[i];
			if (p == null || !p.IsValid) continue;
			if (p.ClassIdx == 0)
			{
				for (int n = 1; n <= 49; n++)
				{
					if (p.F[n] > 0) sum[n]++;
				}
				continue;
			}
			int mod = p.Mod;
			int year = YearOf(p.Pos);
			for (int n = 1; n <= 49; n++)
			{
				int v = XyClassValue.Of(p.ClassIdx, n, year);
				if (v >= 1 && v <= mod && p.F[v] > 0) sum[n]++;
			}
		}
		return sum;
	}
}
