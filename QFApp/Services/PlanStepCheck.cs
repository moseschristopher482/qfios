using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 方案/步骤有效性校验：逐条照抄逍遥 C++ 源码的 JudgeValidBuzou* 系列。
///
/// 源码：FanganXy.cpp:709 按 m_bWindow 分发到 BaseData.cpp 39366~40126 的
/// JudgeValidBuzou*；函数返回 0 就把该步骤 m_bValidStep=0，整个方案 m_nValidFangan=0
/// （FanganXy.cpp:745「只要有一个条件无效,那么整个方案无效」）。
///
/// 这里从 Pages/PlanPage.cs 原样搬出来（逻辑一行没改），目的是让它能脱离 MAUI 页面
/// 被桌面版/回归台直接调用（_fan/work/plancheck）。
///
/// 判定只有两种：源码 return 0 → Invalid，其余 Valid；本地无法复现的规则
/// （要读运行时数据）记 Unchecked，绝不静默当有效。规则与源码的逐条对应见 CheckStep。
/// </summary>
	// ======================================================================
	// 方案/步骤有效性校验（界面上原来的 ✗ 和「（无效）」只有「参数勾选数=0」一条，
	// 这里按源码补齐）
	//
	// 源码：FanganXy.cpp:709 JudgeCanshuValid 按 m_bWindow 分发到 BaseData.cpp
	// 39366~40126 的 JudgeValidBuzou*；函数返回 0 就把该步骤 m_bValidStep=0，
	// 整个方案 m_nValidFangan=0（FanganXy.cpp:745「只要有一个条件无效,那么整个方案无效」）。
	// 下面 CheckStep 逐条照抄那些 if(参数不在范围) return 0;，不认识的窗口/动作一律判无效。
	//
	// 数据来源（.fan 每步 100 字节 STEPOFFANGAN，由 XyFanScheme 读出）：
	//   m_bWindow(+17) m_iWorkType(+18) m_nWorkHelp1(+20) m_nWorkHelp2(+24)
	//   m_iPosXySetValue(+92 窗口设置 XIAZHU) m_iPosPathfile(+94 文本参数)
	//   m_iPosCanshu(+96 1024 字节查询参数表)
	//
	// **明确未实现 / 无法判定**（记「未校验」，不能当成有效放行）：
	//   1) 已按源码改正：GetValidXyWindowtext(BaseData.cpp:19057) 只把「工作参数1」映射成
	//      文本框编号（11/12→12、21、22…71/72→72），**不检查文本框里有没有内容**，
	//      所以窗口号合法时源码就是 return 1（有效），我们不再记「未校验」；
	//   2) 开奖记录没加载（DrawStore.Rows.Count==0）时，依赖 g_nTxRecordTotal 的
	//      期次上界、对错期数分段无法判断；
	//   3) 属性类下标：上界 = 运行时 g_nTypeCountXiazhu（内置 25 + **本机装了的** 自定属性条数，
	//      见 TypeCountXiazhu）。超出上界但**引擎内置属性表能解析**（内置 25 + 368 条兜底表）
	//      → **判有效 + 一条提示**「按内置属性表计算」（逍遥加载方案时会用方案自带的属性库，
	//      本机 XY 根没装 sh5 不代表算不出来；用户确认：电脑逍遥能算的，我们不该拦）。
	//      只有内置表也解析不了（例如 9999）才 Invalid；
	//   4) 文本参数（m_iPosPathfile）为空：.fan 里常常是 0/读不到，逍遥运行时会从
	//      窗口或默认值取，所以只记未校验、不判无效（见 NeedText）；
	//   5) 目录存在性：路径属于用户机器，换台机器结论就不同 → 只记未校验。
	// ======================================================================

	internal enum StepCheckState
	{
		Valid,
		Invalid,
		Unchecked
	}

	/// <summary>
	/// 一个步骤的校验结果：
	///   Why    = 硬性违规 → Invalid（整个方案中止）
	///   Gaps   = 规则本地判不了 → Unchecked（不中止）
	///   Warns  = 能算，但和「本机装了什么」有出入 → 仍 Valid，只提示（不中止）
	///   Notes  = 纯说明
	/// </summary>
	internal sealed class StepCheckResult
	{
		public StepCheckState State = StepCheckState.Valid;
		public List<string> Why = new List<string>();    // 判成无效的原因
		public List<string> Gaps = new List<string>();   // 没实现/无法判定的规则
		public List<string> Warns = new List<string>();  // 提示：能算，但按内置属性表算
		public List<string> Notes = new List<string>();  // 说明（不影响有效/无效）
		public void Bad(string s) { Why.Add(s); }
		public void Gap(string s) { Gaps.Add(s); }
		public void Warn(string s) { Warns.Add(s); }
		public void Note(string s) { Notes.Add(s); }
		public void Finish()
		{
			State = Why.Count > 0 ? StepCheckState.Invalid
				: (Gaps.Count > 0 ? StepCheckState.Unchecked : StepCheckState.Valid);
		}
	}

/// <summary>逐条照抄源码 JudgeValidBuzou*：源码 return 0 的规则写 Bad，本地判不了的写 Gap。</summary>
internal static class PlanStepCheck
{
	public static bool InRange(long v, long lo, long hi) { return v >= lo && v <= hi; }

	public static void Need(StepCheckResult r, bool ok, string why) { if (!ok) r.Bad(why); }

	/// <summary>
	/// 文本参数（m_iPosPathfile）为空：只记「未校验」，不能判无效。
	/// .fan 里这一步常常是 0 或读不到，逍遥运行时会从窗口/默认值取（用户真机反馈：
	/// 「默认方案结果的组合提取」就是因为这条被误判成（无效））。
	/// </summary>
	public static void NeedText(StepCheckResult r, string text, string what)
	{
		if (string.IsNullOrEmpty(text))
			r.Gap(what + "：文本参数为空（.fan 里没存/逍遥运行时会从窗口或默认值取，无法判定）");
	}

	public static string Shorten(string s, int n)
	{
		if (string.IsNullOrEmpty(s)) return "";
		return s.Length <= n ? s : s.Substring(0, n) + "…";
	}

	/// <summary>源码 GetValidXyWindowtext(19057)：工作参数1 → 文本框窗口号；非法返回 0。</summary>
	public static int XyWindowNo(int h)
	{
		switch (h)
		{
			case 11:
			case 12: return 12;
			case 21: return 21;
			case 22: return 22;
			case 31: return 31;
			case 32: return 32;
			case 41: return 41;
			case 42: return 42;
			case 51: return 51;
			case 52: return 52;
			case 61: return 61;
			case 62: return 62;
			case 71:
			case 72: return 72;
			default: return 0;
		}
	}

	/// <summary>CheckTypeShuxingXy(43232)：文本必须正好是属性类别名。
	/// 返回 1=本机可用类名（内置 25 类之一，或本机装了的自定属性），0=空（源码判无效），
	/// -1=内置属性表里也查不到（真无效），-2=内置表里有、但本机没装这份属性库（能算，出提示）。</summary>
	public static int ShuxingNameState(string s)
	{
		if (string.IsNullOrEmpty(s)) return 0;
		string key = s.Trim();
		if (key.Length == 0) return 0;
		// 先按「本机装了哪些自定属性」查（方案自带/XY 根目录的 自定属性.sh5）
		if (XyInstalledAttr.ClassIndexOf(key) >= 0) return 1;
		int idx = XyClassValue.IndexOf(key);
		if (idx < 0) return -1;
		if (idx < TypeCountXiazhu) return 1;
		return CanResolveClass(idx) ? -2 : -1;
	}

	/// <summary>本机自定属性条数（逍遥 LoadXyShuxingRecord2("XY\自定属性.sh5") 读到的条数）。
	/// 只认 XY 目录里真有的 sh5：没装就是 0，**不拿引擎内建的 368 条兜底表凑数**。</summary>
	public static int CustomAttrCount
	{
		get
		{
			try
			{
				int n = XyInstalledAttr.AttrCount;
				return n < 0 ? 0 : n;
			}
			catch
			{
				return 0;
			}
		}
	}

	/// <summary>
	/// 运行时属性类别总数（源码 g_nTypeCountXiazhu，BaseData.cpp:59457/59627）：
	///   nMaxShuxing = 25（内置）+ LoadXyShuxingRecord2 读到的自定属性条数。
	/// 上界就取「内置 25 + 本机 XY 里自定属性.sh5 的条数」：
	///   · 没装 sh5 → 25。方案在别的机器上存的 [3]=260 直接判无效（和逍遥一致）；
	///   · 装了 APK 那份 368 条 → 393，260 落进自定属性区，可用。
	///
	/// **不封顶 XyClassValue.TotalCount(393)、更不拿内建 368 条当已装**：
	/// 那是引擎算属性值用的兜底数据表，不是「这台机器装了几类属性」。
	/// 用它当上界会让没装 sh5 的手机放行 260，和电脑/逍遥判得不一样。
	/// </summary>
	public static int TypeCountXiazhu
	{
		get
		{
			int n = XyClassValue.Count + CustomAttrCount;   // 内置 25 + 本机自定属性条数
			if (n < XyClassValue.Count) n = XyClassValue.Count;
			return n;
		}
	}

	/// <summary>
	/// 属性类下标的上界判定（源码 `0 &lt;= v &lt; g_nTypeCountXiazhu`，JudgeValidXy1Window:32158 /
	/// Xy2:32214 / Xy4:32552）。
	///
	/// 口径（用户确认：电脑逍遥能算的方案，我们不该拦）：
	///   · v &lt; 0 → Invalid（源码一定 return 0）
	///   · v 在**引擎内置属性表**里能解析（内置 25 类 + 368 条自定属性兜底表）
	///       → **有效**；只是超出「本机已装属性库」时补一条 Warning
	///         「按内置属性表计算」——逍遥加载方案时会用方案自带的属性库，
	///         本机 XY 根没装 sh5 也不代表这个下标算不出来。
	///   · 连内置表都解析不了（例如 9999）→ Invalid（真无效）
	/// </summary>
	public static void TypeIndexRule(string what, long v, StepCheckResult r)
	{
		int upper = TypeCountXiazhu;
		if (v < 0)
		{
			r.Bad(what + "不能是负数（当前 " + v + "）");
			return;
		}
		if (v <= int.MaxValue && CanResolveClass((int)v))
		{
			if (v < XyClassValue.Count) return;                  // 内置 25 类：正常
			if (v < upper) { r.Note(what + "：" + v + " 落在本机自定属性区，按自定属性处理"); return; }
			r.Warn(what + " " + v + " 超出本机已装属性库（内置 " + XyClassValue.Count
				+ " + 本机自定属性 " + CustomAttrCount + " = " + upper
				+ "），按内置属性表计算（本机未装对应 自定属性.sh5）");
			return;
		}
		r.Bad(what + " " + v + " 连内置属性表都解析不了（内置 " + XyClassValue.TotalCount
			+ " 类），源码判无效");
	}

	/// <summary>
	/// 类下标 v 能不能在**引擎内置属性表**里取到值（XyClassValue = 内置 25 类 + 368 条自定属性兜底表）。
	/// 判定「有值」用 Of() 抽几个号码试算；只有全部取不到才算解析不了。
	/// </summary>
	public static bool CanResolveClass(int cls)
	{
		try
		{
			if (!XyClassValue.IsValid(cls)) return false;
			if (XyClassValue.ModOf(cls) <= 0) return false;
			int y = ResolveYear();
			for (int n = 1; n <= 49; n += 6)
			{
				if (XyClassValue.Of(cls, n, y) > 0) return true;
			}
			for (int n = 1; n <= 49; n++)
			{
				if (XyClassValue.Of(cls, n, y) > 0) return true;
			}
			return false;
		}
		catch
		{
			return false;
		}
	}

	/// <summary>试算取值用哪一年：优先开奖数据最新一期那年，没数据就用今年。</summary>
	private static int ResolveYear()
	{
		try
		{
			int n = DrawStore.Rows.Count;
			if (n > 0)
			{
				string d = DrawStore.Rows[n - 1].Date ?? "";
				int y;
				if (d.Length >= 4 && int.TryParse(d.Substring(0, 4), out y) && y > 1900) return y;
			}
		}
		catch
		{
		}
		return DateTime.Now.Year;
	}

	/// <summary>某一步的 1024 字节查询参数表；没有返回 null（等价源码 ZeroMemory 出来的空表）。</summary>
	public static byte[] CanshuTableOf(XyFanScheme sc, XyFanStep fs)
	{
		if (sc == null || fs == null || fs.PosCanshu <= 0 || fs.PosCanshu >= sc.Params.Count) return null;
		return sc.Params[fs.PosCanshu];
	}

	/// <summary>步骤文本参数（m_iPosPathfile 指向的目录/文件/条件）；没有返回 ""。</summary>
	public static string StepTextOf(XyFanScheme sc, XyFanStep fs)
	{
		if (sc == null || fs == null || fs.PosPathfile <= 0 || fs.PosPathfile >= sc.Strings.Count) return "";
		return sc.Strings[fs.PosPathfile] ?? "";
	}

	/// <summary>步骤自带的窗口设置 XIAZHU（55 个 long）；没有就是全 0（源码 ZeroMemory）。</summary>
	public static long[] SetValuesOf(XyFanScheme sc, XyFanStep fs)
	{
		long[] z = new long[55];
		if (sc != null && fs != null && fs.PosXySetValue > 0 && fs.PosXySetValue < sc.SetValues.Count)
			Array.Copy(sc.SetValues[fs.PosXySetValue].F, z, 55);
		return z;
	}

	/// <summary>
	/// 参数表里勾了多少项；没有参数表返回 -1。
	/// 源码 39536 是 `memcmp(全 0 表, stru1024byte, min(g_nXyCanshuTotal,1024))`：
	/// **只要范围内有一个非 0 字节就算勾过**（不要求字节 &gt; 0，0xFF 这类标志同样算），
	/// 所以这里必须用 `!= 0`，不能用 `&gt; 0`——否则带 0xFF/负值标志的参数表会被误判成「一个都没勾」。
	/// </summary>
	public static int CountPickedParams(XyFanScheme sc, XyFanStep fs)
	{
		byte[] tbl = CanshuTableOf(sc, fs);
		if (tbl == null) return -1;
		// 逍遥「共N个」的数法：只数**基础 81 个参数**里勾了的（自定位 ≥81 不算），
		// 并且按「勾选标志 = 1」数（0x01 是逍遥写进表的勾选值；0xFF 之类是别的标志位，不算勾选）。
		int max = Math.Min(81, tbl.Length);
		int one = 0, any = 0;
		for (int i = 0; i < max; i++)
		{
			if (tbl[i] != 0) any++;
			if (tbl[i] == 1) one++;
		}
		// 表里如果确实全用 1 表示勾选（有 1 就按 1 数），否则退回「非 0 即勾」
		return one > 0 ? one : any;
	}

	/// <summary>按窗口分发，逐条照抄源码的 JudgeValidBuzou*。fs=null 表示结构读不出，记未校验。</summary>
	public static StepCheckResult CheckStep(XyFanScheme sc, XyFanStep st)
	{
		StepCheckResult r = new StepCheckResult();
		if (st == null)
		{
			r.Gap("读不到这个步骤的 100 字节结构（XyFanScheme 解析失败）");
			r.Finish();
			return r;
		}
		int win = st.Window;
		int act = st.WorkType;
		int h1 = st.WorkHelp1;
		int h2 = st.WorkHelp2;
		string text = StepTextOf(sc, st);
		int canshuTotal = MxyEngine.CanshuMax;   // 源码 g_nXyCanshuTotal
		int total = 0;
		try { total = DrawStore.Rows.Count; } catch { total = 0; }
		bool totalKnown = total > 0;

		switch (win)
		{
			// ---- 窗口0 JudgeValidBuzouHuizongxunhuan(39476) 汇总循环 ----
			case 0:
				switch (act)
				{
					case 0: break;                                  // 汇总
					case 1:                                         // 数字循环(1.. 1..)
						Need(r, InRange(h1, 1, 100000) && InRange(h2, 1, 100000),
							"数字循环：两个计数都要 1..100000（当前 " + h1 + " / " + h2 + "）");
						break;
					case 2: break;                                  // 子目录循环
					case 3:                                         // 名称循环(0 1)
						Need(r, InRange(h1, 0, 1), "名称循环：取值只能是 0 或 1（当前 " + h1 + "）");
						break;
					case 4: break;                                  // 方案循环
					case 5:                                         // 同位循环(1..99 1..6)
						Need(r, InRange(h1, 1, 99) && InRange(h2, 1, 6),
							"同位循环：需要 1..99 / 1..6（当前 " + h1 + " / " + h2 + "）");
						break;
					case 6:                                         // 多期计算直送数据中心(1..99)
						Need(r, InRange(h1, 2, 99), "多期计算直送数据中心：期数需要 2..99（当前 " + h1 + "）");
						break;
					default:
						r.Bad("动作码 " + act + " 不是窗口0（汇总循环）的有效动作");
						break;
				}
				break;

			// ---- 窗口1 JudgeValidBuzouGongshichaxun(39523) 公式查询 ----
			case 1:
				switch (act)
				{
					case 0:                                         // 选择公式查询参数
					{
						int n = CountPickedParams(sc, st);
						Need(r, n > 0, "选择公式查询参数：1024 字节参数表里一个都没勾（源码只比前 min(g_nXyCanshuTotal,1024) 字节）");
						break;
					}
					case 1:                                         // 设置窗口控件值
						CheckXy1Window(SetValuesOf(sc, st), total, totalKnown, r);
						break;
					case 2: case 3: case 4: case 5: case 6: case 7: case 8: case 9: case 10: case 11:
						break;
					case 14: case 15: case 16:                     // 级别挑选(12..82)
						// 源码 39565：m_nWorkHelp1 != 21 && GetValidXyWindowtext(...) → nRet=1。
						// GetValidXyWindowtext(19057) 只做「编号→窗口号」的映射，**不检查文本框里有没有内容**，
						// 所以窗口号合法就是有效，不存在「未校验」。
						if (h1 == 21) r.Bad("动作" + act + "：级别挑选不能选 21（源码要求 n != 21）");
						else if (XyWindowNo(h1) <= 0) r.Bad("动作" + act + "：工作参数1=" + h1 + " 不是可用的文本框编号（11/12/21/22/31/32/41/42/51/52/61/62/71/72）");
						break;
					case 12: case 13: case 17: case 18: case 19:   // 文件/幸运同位
						NeedText(r, text, "动作" + act + "（需要公式文件/目录/条件）");
						break;
					case 20: case 22: case 25: case 26: case 27:   // 开关 0/1
						Need(r, InRange(h1, 0, 1), "动作" + act + " 的开关只能是 0 或 1（当前 " + h1 + "）");
						break;
					case 21:                                        // 设置公式级别类型(0..22)
						Need(r, InRange(h1, 0, 22), "公式级别类型需要 0..22（当前 " + h1 + "）");
						break;
					case 23:                                        // 设置公式属性(0..<属性总数)
						TypeIndexRule("公式属性", h1, r);
						break;
					case 24:                                        // 加减公式属性(-100..100)
						Need(r, InRange(h1, -100, 100), "加减公式属性需要 -100..100（当前 " + h1 + "）");
						break;
					case 28:                                        // 排除相同期数(1..100)
						Need(r, InRange(h1, 1, 100), "排除相同期数需要 1..100（当前 " + h1 + "）");
						break;
					case 29: case 44:                               // 公式项数(1..36)
						Need(r, InRange(h1, 1, 36), "公式项数需要 1..36（当前 " + h1 + "）");
						break;
					case 30: case 32: case 34: case 35: case 36: case 38:
						Need(r, InRange(h1, 0, 1), "动作" + act + " 的开关只能是 0 或 1（当前 " + h1 + "）");
						break;
					case 31:                                        // 公式显示选择(0..5)
						Need(r, InRange(h1, 0, 5), "公式显示选择需要 0..5（当前 " + h1 + "）");
						break;
					case 33:                                        // 公式输出选择(0..3)
						Need(r, InRange(h1, 0, 3), "公式输出选择需要 0..3（当前 " + h1 + "）");
						break;
					case 37:                                        // 历史分析期数(2..1000)
						Need(r, InRange(h1, 2, 1000), "历史分析期数需要 2..1000（当前 " + h1 + "）");
						break;
					case 39:                                        // N级对错期数(1..12 1..1000)
						Need(r, InRange(h1, 1, 12) && InRange(h2, 1, 1000),
							"N级对错期数需要 1..12 / 1..1000（当前 " + h1 + " / " + h2 + "）");
						break;
					case 40:                                        // 加减N级对错期数(1..12 -100..100)
						Need(r, InRange(h1, 1, 12) && InRange(h2, -100, 100),
							"加减N级对错期数需要 1..12 / -100..100（当前 " + h1 + " / " + h2 + "）");
						break;
					case 41: case 42:                               // 定位左右界(0..24)
						Need(r, InRange(h1, 0, 24), "定位左右界需要 0..24（当前 " + h1 + "）");
						break;
					case 43:                                        // 设置文本公式属性
					{
						// 源码 39671：CheckTypeShuxingXy(strCanshuText) >= 0 才有效。
						// 它在本机可用属性类名表（内置 25 + 自定属性，m_pNewShuxingDickDA1XySort）里
						// 二分查找，查不到返回 -1 → 这一步无效。
						int stx = ShuxingNameState(text);
						if (stx == 0) r.Gap("设置文本公式属性：文本参数为空（.fan 里没存，运行时可能从窗口/默认值取）");
						else if (stx == -2)
							r.Warn("设置文本公式属性：“" + Shorten(text.Trim(), 12) + "”本机没装对应属性库（已装自定属性 "
								+ CustomAttrCount + " 条），按内置属性表计算");
						else if (stx < 0)
							r.Bad("设置文本公式属性：“" + Shorten(text.Trim(), 12) + "”不是任何已知属性类名（内置 "
								+ XyClassValue.Count + " + 自定属性 " + CustomAttrCount + "）→ CheckTypeShuxingXy 返回 -1，判无效");
						break;
					}
					case 45:                                        // 加减公式项数(-35..35)
						Need(r, InRange(h1, -35, 35), "加减公式项数需要 -35..35（当前 " + h1 + "）");
						break;
					case 46: case 47: case 48: break;               // 默认文件级别挑选
					default:
						r.Bad("动作码 " + act + " 不是窗口1（公式查询）的有效动作");
						break;
				}
				break;

			// ---- 窗口2 JudgeValidBuzouGongshiyanzheng(39694) 公式验证 ----
			case 2:
				switch (act)
				{
					case 1:                                         // 设置窗口控件值
						CheckXy2Window(SetValuesOf(sc, st), total, totalKnown, canshuTotal, r);
						break;
					case 2: case 3: case 4: case 5: case 6: case 7: break;
					case 8:                                         // 设置新查询期数(0..<总期数)
						if (!totalKnown) r.Gap("设置新查询期数：开奖记录未加载，上界 g_nTxRecordTotal 无法判断");
						else Need(r, h1 >= 0 && h1 < total, "设置新查询期数需要 0.." + (total - 1) + "（当前 " + h1 + "）");
						break;
					case 9:                                         // 排除相同公式(文本框)
						WindowTextRule(h1, act, r);
						break;
					case 10:                                        // 文件排除相同公式
						NeedText(r, text, "文件排除相同公式（公式文件）");
						break;
					case 11: break;
					case 12:                                        // 随机化公式(文本框)
						WindowTextRule(h1, act, r);
						break;
					case 13:                                        // 文件随机化公式
						NeedText(r, text, "文件随机化公式（公式文件）");
						break;
					case 14: break;
					case 15: case 16: case 17:                     // 公式挑选(文本框/文件)
						NeedText(r, text, "公式挑选（公式文件）");
						break;
					case 18: case 19: case 20:                     // 默认文件公式挑选
						NeedText(r, text, "默认文件公式挑选（公式文件）");
						break;
					default:
						r.Bad("动作码 " + act + " 不是窗口2（公式验证）的有效动作");
						break;
				}
				break;

			// ---- 窗口3 JudgeValidBuzouPiliangjishuan(39764) 批量计算 ----
			case 3:
				switch (act)
				{
					case 1:                                         // 设置窗口控件值
						CheckXy3Window(SetValuesOf(sc, st), total, totalKnown, r);
						break;
					case 2:                                         // 设置批量窗口期数(1..<总期数)
						if (!totalKnown) r.Gap("设置批量窗口期数：开奖记录未加载，上界 g_nTxRecordTotal 无法判断");
						else Need(r, InRange(h1, 1, total - 1), "批量窗口期数需要 1.." + (total - 1) + "（当前 " + h1 + "）");
						break;
					case 3:                                         // 增减批量窗口期数(-100..100)
						Need(r, h1 > -100 && h1 < 100, "增减批量窗口期数需要 -99..99（当前 " + h1 + "）");
						break;
					case 4: case 5: case 6: break;                  // 批量/球模/区域
					case 7: case 8: case 9:
						NeedText(r, text, "文件批量（公式文件）");
						break;
					case 10: case 11: case 12: break;               // 默认公式库批量
					case 13: case 14: case 15:
						NeedText(r, text, "目录批量（目录）");
						break;
					case 16: case 17: case 18: break;               // 默认目录批量
					case 19: case 20: case 21: break;               // 分公式
					case 22: case 23: case 24:
						NeedText(r, text, "文件分公式（公式文件）");
						break;
					case 25: case 26: case 27: case 28: case 29: case 30: break; // 默认库分公式
					default:
						r.Bad("动作码 " + act + " 不是窗口3（批量计算）的有效动作");
						break;
				}
				break;

			// ---- 窗口4 JudgeValidBuzouHaomatongji(39849) 号码统计 ----
			case 4:
				switch (act)
				{
					case 1:                                         // 设置窗口控件值
						CheckXy4Window(SetValuesOf(sc, st), r);
						break;
					case 2: case 4: case 5: case 6: case 10: case 11: break;
					case 7:                                         // 加减公式属性(-100..100)
						Need(r, InRange(h1, -100, 100), "加减公式属性需要 -100..100（当前 " + h1 + "）");
						break;
					case 3:                                         // 删除少于A的行(0..200)
						Need(r, InRange(h1, 0, 200), "删除少于A的行需要 0..200（当前 " + h1 + "）");
						break;
					case 8: case 9: case 12:                        // 连中/连错极限、近期统计
						Need(r, h1 >= 0, "动作" + act + " 需要不小于 0 的期数（当前 " + h1 + "）");
						break;
					default:
						r.Bad("动作码 " + act + " 不是窗口4（号码统计）的有效动作");
						break;
				}
				break;

			// ---- 窗口5 JudgeValidBuzouJieguozonghe(39897) 结果综合 ----
			case 5:
				switch (act)
				{
					case 1:                                         // 设置窗口控件值
						CheckXy5Window(SetValuesOf(sc, st), r);
						break;
					case 2: case 3: break;                          // 文本结果综合/提取
					case 4:                                         // 直接分组统计(1..10000)
						Need(r, InRange(h1, 1, 10000), "直接分组统计需要 1..10000（当前 " + h1 + "）");
						break;
					case 5:                                         // 旋转分组统计(文本框 12..82 且 !=52, 1..10000)
						// 源码 39930：GetValidXyWindowtext(...) && != 52 && 1..10000 → nRet=1（不查运行时内容）
						if (h1 == 52) r.Bad("旋转分组统计：不能用 52 号文本框（源码要求 n != 52）");
						else if (XyWindowNo(h1) <= 0) r.Bad("旋转分组统计：工作参数1=" + h1 + " 不是可用的文本框编号");
						else Need(r, InRange(h2, 1, 10000), "旋转分组统计：分组数需要 1..10000（当前 " + h2 + "）");
						break;
					default:
						r.Bad("动作码 " + act + " 不是窗口5（结果综合）的有效动作");
						break;
				}
				break;

			// ---- 窗口6 JudgeValidBuzouFenzugongneng(39943) 分组功能 ----
			case 6:
				switch (act)
				{
					case 1:                                         // 设置窗口控件值
						CheckXy6Window(SetValuesOf(sc, st), r);
						break;
					case 2:                                         // 设置分析期数(1..100)
						Need(r, InRange(h1, 1, 100), "设置分析期数需要 1..100（当前 " + h1 + "）");
						break;
					case 3:                                         // 分析期数增减(-10..10)
						Need(r, InRange(h1, -10, 10), "分析期数增减需要 -10..10（当前 " + h1 + "）");
						break;
					case 4: case 5: case 6: case 7: case 8: case 9:
					case 10: case 11: case 12: case 13:             // 分组提取/文件分组
						NeedText(r, text, "动作" + act + "（需要公式文件/目录/条件）");
						break;
					case 14:                                        // 文本同位提取(文本框 !=62 + 文本)
						// 源码 39988：GetValidXyWindowtext(...) && != 62 && 文本非空 → nRet=1。
						// 文本为空时源码判无效；.fan 里文本参数常读不到（逍遥运行时从窗口/默认值取），
						// 按用户口径不据此判无效，只记「未校验」。
						if (h1 == 62) r.Bad("文本同位提取：不能用 62 号文本框（源码要求 n != 62）");
						else if (XyWindowNo(h1) <= 0) r.Bad("文本同位提取：工作参数1=" + h1 + " 不是可用的文本框编号");
						else if (text.Length <= 0) r.Gap("文本同位提取：需要同位条件文本，.fan 里没有（运行时可能从窗口取）");
						break;
					default:
						r.Bad("动作码 " + act + " 不是窗口6（分组功能）的有效动作");
						break;
				}
				break;

			// ---- 窗口7 JudgeValidBuzouJibencaozuo(40001) 基本操作 ----
			case 7:
				if (act >= 0 && act <= 20)
				{
					// 外层：nRichNo1 = GetValidXyWindowtext(m_nWorkHelp1) 必须 > 0
					int n1 = XyWindowNo(h1);
					if (n1 <= 0)
					{
						r.Bad("动作" + act + "：工作参数1=" + h1 + " 不是可用的文本框编号（11/12/21/22/31/32/41/42/51/52/61/62/71/72）");
						break;
					}
					switch (act)
					{
						// 源码 40019~40059：窗口号合法后，0..6、17..20 直接 nRet=1；
						// 7/8/9-10/11-12 只要源文本框不是目标窗口就 nRet=1；
						// 13/14 要求两个窗口号都合法且不同；15/16 要求文本参数非空。
						// GetValidXyWindowtext 不查运行时内容，所以这些动作没有「未校验」。
						case 7:                                     // 文本框提取公式→批量
							if (n1 == 31) r.Bad("文本框提取公式→批量：源文本框不能是 31（源码 nRichNo1 != 31）");
							break;
						case 8:                                     // 文本框提取公式→分组
							if (n1 == 61) r.Bad("文本框提取公式→分组：源文本框不能是 61（源码 nRichNo1 != 61）");
							break;
						case 9: case 10:                            // 统计结果→综合
							if (n1 == 51) r.Bad("动作" + act + "：源文本框不能是 51（源码 nRichNo1 != 51）");
							break;
						case 11: case 12:                           // 统计结果最低/最高位→统计
							if (n1 == 41) r.Bad("动作" + act + "：源文本框不能是 41（源码 nRichNo1 != 41）");
							break;
						case 13: case 14:                           // 添到/替换另一文本框
						{
							int n2 = XyWindowNo(h2);
							if (n2 <= 0) r.Bad("动作" + act + "：工作参数2=" + h2 + " 不是可用的文本框编号");
							else Need(r, n1 != n2, "动作" + act + "：源和目标不能是同一个文本框（都是窗口" + n1 + "）");
							break;
						}
						case 15: case 16:                           // 保存到/替换自指定文本文件
							NeedText(r, text, "动作" + act + "（文件）");
							break;
						default:                                    // 0..6、17..20
							break;
					}
				}
				else if (act == 21)                             // 修改计算方向(1..9)
					Need(r, h1 > 0 && h1 < 10, "修改当前循环的计算方向需要 1..9（当前 " + h1 + "）");
				else if (act == 22)                             // 增减期次位置(-1000..1000)
					Need(r, InRange(h1, -1000, 1000), "增减当前循环的期次位置需要 -1000..1000（当前 " + h1 + "）");
				else if (act == 23 || act == 24) { }            // 永远有效
				else if (act == 25)                             // 设置当前循环默认目录
				{
					if (text.Length <= 0) r.Gap("设置当前循环默认目录：文本参数为空（运行时可能从窗口/默认值取）");
					else if (!System.IO.Path.IsPathRooted(text)) r.Gap("设置当前循环默认目录：“" + Shorten(text, 16) + "”是相对路径，无法按原版 PathIsDirectory 判目录是否存在");
					else r.Gap("设置当前循环默认目录：目录 " + text + (Directory.Exists(text) ? " 本机存在" : " 本机不存在") + "，目标机器上是否存在无法判断");
				}
				else if (act == 26)                             // 设置当前循环默认名称
					NeedText(r, text, "设置当前循环默认名称");
				else if (act == 27) { }                         // 清空所有文本框：永远有效
				else if (act >= 28 && act <= 37)
				{
					// 源码 40097~40120：窗口号合法后，28..36 要求文本参数非空，37 永远 nRet=1
					int n1 = XyWindowNo(h1);
					if (n1 <= 0) r.Bad("动作" + act + "：工作参数1=" + h1 + " 不是可用的文本框编号");
					else if (act <= 36) NeedText(r, text, "动作" + act + "（文件）");
				}
				else
					r.Bad("动作码 " + act + " 不是窗口7（基本操作）的有效动作");
				break;

			// ---- 窗口8 JudgeValidBuzouShuijiGsXy8(39366) 随机公式 ----
			case 8:
				switch (act)
				{
					case 1:                                         // 设置窗口控件值
						CheckXy8Window(SetValuesOf(sc, st), r);
						break;
					case 2: break;                                  // 开始生成公式库
					case 3: case 4: case 5: case 6: case 11:        // 转换/生成到指定目录
						NeedText(r, text, "动作" + act + "（目录）");
						break;
					case 7: case 8: case 9: case 10: case 12: break; // 默认库/默认目录
					default:
						r.Bad("动作码 " + act + " 不是窗口8（随机公式）的有效动作");
						break;
				}
				break;

			// ---- 窗口9 JudgeValidBuzouFaHouchuliXy9(39410) 方案后处理 ----
			case 9:
				switch (act)
				{
					case 1: case 3: case 13: break;
					case 2:                                         // 默认方案结果的组合提取(1..99 + 文本)
						Need(r, InRange(h1, 1, 99), "组合提取：分析期数需要 1..99（当前 " + h1 + "）");
						NeedText(r, text, "组合提取");
						break;
					case 4:                                         // 默认方案结果的同位(1..99 1..6)
						Need(r, InRange(h1, 1, 99) && InRange(h2, 1, 6), "默认方案结果同位需要 1..99 / 1..6（当前 " + h1 + " / " + h2 + "）");
						break;
					case 5: break;                                  // 清空所有暂存器
					case 6:                                         // 清空指定暂存器(1..11)
						Need(r, InRange(h1, 1, 11), "清空指定暂存器需要 1..11（当前 " + h1 + "）");
						break;
					case 7: case 8:                                 // 暂存器 替换/添加 文本框(1..11, 12..82)
						// 源码 39446：GetValidXyWindowtext(m_nWorkHelp2) && 1..11 → nRet=1（不查运行时内容）
						if (!InRange(h1, 1, 11)) r.Bad("动作" + act + "：暂存器号需要 1..11（当前 " + h1 + "）");
						else if (XyWindowNo(h2) <= 0) r.Bad("动作" + act + "：工作参数2=" + h2 + " 不是可用的文本框编号");
						break;
					case 9: case 10:                                // 数据中心组合处理
						NeedText(r, text, "数据中心组合处理");
						break;
					case 11:                                        // 默认方案结果送数据中心(1..99)
						Need(r, InRange(h1, 1, 99), "默认方案结果送数据中心需要 1..99（当前 " + h1 + "）");
						break;
					case 12:                                        // 数据中心显示到文本框(12..82)
						// 源码 39464：GetValidXyWindowtext(...) → nRet=1（不查运行时内容）
						if (XyWindowNo(h1) <= 0) r.Bad("数据中心显示到文本框：工作参数1=" + h1 + " 不是可用的文本框编号");
						break;
					default:
						r.Bad("动作码 " + act + " 不是窗口9（方案后处理）的有效动作");
						break;
				}
				break;

			default:
				r.Bad("窗口号 " + win + " 不在 0..9，源码 switch(m_bWindow) 没有这个分支 → 无效");
				break;
		}
		r.Finish();
		return r;
	}

	/// <summary>
	/// 只依赖 GetValidXyWindowtext(19057) 的规则：窗口号不对 → 源码 return 0（无效）；
	/// 窗口号合法 → 源码 return 1（有效）。GetValidXyWindowtext 只做编号映射，
	/// **不看文本框里有没有内容**，所以这里不再记「未校验」。
	/// </summary>
	public static void WindowTextRule(int h, int act, StepCheckResult r)
	{
		int no = XyWindowNo(h);
		if (no <= 0)
		{
			r.Bad("动作" + act + "：工作参数1=" + h + " 不是可用的文本框编号（11/12/21/22/31/32/41/42/51/52/61/62/71/72）");
			return;
		}
	}

	/// <summary>JudgeValidXy1Window(32143)：窗口1「查询窗口设置」的数值范围。</summary>
	public static void CheckXy1Window(long[] z, int total, bool totalKnown, StepCheckResult r)
	{
		Need(r, InRange(z[0], 0, 1), "查询窗口设置：球序需要 0..1（当前 " + z[0] + "）");
		Need(r, InRange(z[1], 0, 8), "查询窗口设置：计算方向需要 0..8（当前 " + z[1] + "）");
		TypeIndexRule("查询窗口设置：公式属性", z[3], r);		if (z[4] > 0)
			Need(r, InRange(z[5], 1, 100), "查询窗口设置：排除相同的期数需要 1..100（当前 " + z[5] + "）");
		Need(r, InRange(z[6], 0, 35), "查询窗口设置：公式项数需要 0..35（当前 " + z[6] + "）");
		Need(r, InRange(z[8], 0, 5), "查询窗口设置：显示公式设置需要 0..5（当前 " + z[8] + "）");
		// 源码先把 >= 总期数 的期次位置夹到 总期数-1，再判 >=100，所以只需判夹取后的下界
		if (z[10] < 100) r.Bad("查询窗口设置：当前日期期次需要 ≥100（当前 " + z[10] + "）");
		else if (!totalKnown) r.Gap("查询窗口设置：开奖记录未加载，期次上界 g_nTxRecordTotal 无法判断");
		else Need(r, Math.Min(z[10], (long)total - 1) >= 100, "查询窗口设置：当前日期期次需要 100.." + (total - 1) + "（当前 " + z[10] + "）");
		if (z[11] != 0)
		{
			if (z[12] < 1) r.Bad("查询窗口设置：历史分析期数需要 ≥1（当前 " + z[12] + "）");
			else if (!totalKnown) r.Gap("查询窗口设置：开奖记录未加载，历史分析期数上界 g_nTxRecordTotal-90 无法判断");
			else Need(r, z[12] <= total - 90, "查询窗口设置：历史分析期数需要 1.." + (total - 90) + "（当前 " + z[12] + "）");
		}
		Need(r, InRange(z[13], 0, 5), "查询窗口设置：装载公式文本显示模式需要 0..5（当前 " + z[13] + "）");
		Need(r, InRange(z[33], 0, 24) && InRange(z[53], 0, 24),
			"查询窗口设置：定位左右界需要 0..24（当前 右=" + z[33] + " 左=" + z[53] + "）");
		// JudgeValidXy1Window 还会调 JudgeXy1DuiCuoModeItemsValid(19767)，它返回 0 一样算无效
		CheckXy1DuiCuo(z, total, totalKnown, r);
	}

	/// <summary>JudgeXy1DuiCuoModeItemsValid(19767)：公式级别 / 对错期数 12 段的检查。
	/// 源码返回 0 时 JudgeValidXy1Window(32143) 也判无效。</summary>
	public static void CheckXy1DuiCuo(long[] z, int total, bool totalKnown, StepCheckResult r)
	{
		if (!totalKnown)
		{
			r.Gap("查询窗口设置：开奖记录未加载，对错期数分段（12 段都要 &lt; 期次位置）无法判断");
			return;
		}
		// 源码在调用前已把 >= 总期数 的期次位置夹到 总期数-1，这里同样先夹再判
		long z10 = Math.Min(z[10], (long)total - 1);
		if (z10 < 101)
		{
			r.Bad("查询窗口设置：当前日期期次需要 ≥101（对错期数分段拿它当上界，当前 " + z[10] + "）");
			return;
		}
		bool segBad = false;
		for (int i = 0; i < 12; i++)
		{
			long v = z[41 + i];
			if (v < 0 || v >= z10)
			{
				r.Bad("查询窗口设置：对错期数的第 " + (i + 1) + " 段需要 0.." + (z10 - 1) + "（当前 " + v + "）");
				segBad = true;
				break;
			}
		}
		long nJuli = z[11] != 0 ? z[12] - 1 : 0;
		long nReturn = z[41];
		long nNoSame = (z[4] != 0 ? z[5] : 0) + nJuli;
		if (nReturn < 1 || nNoSame >= z10)
			r.Bad("查询窗口设置：排除期数设置错误（一级期数 " + nReturn + "，排除+间距 " + nNoSame + "，期次位置 " + z10 + "）");
		if (segBad) return;    // 分段数据已经不对，后面的级别合计没有意义
		int lvl = (z[2] < 0 || z[2] > 22) ? 0 : (int)z[2];   // 源码对越界级别按 0 纠正
		long sum = nReturn;
		if (lvl < 5)
		{
			// 一级：只判 nReturn
		}
		else if (lvl < 16)
		{
			// 二级..第 lvl 级：依次加 z[42]..z[37+lvl]
			for (int k = 42; k <= 37 + lvl && k <= 52; k++) sum += z[k];
		}
		else
		{
			// 16..22 级：X期只命中Y期，源码只加 z[44]（18/19 级）或 z[43]
			sum += (lvl == 18 || lvl == 19) ? z[44] : z[43];
		}
		if (sum + nJuli >= z10)
			r.Bad("查询窗口设置：对错期数太大（合计 " + sum + " + 间距 " + nJuli + " ≥ 期次位置 " + z10 + "）");
	}

	/// <summary>JudgeValidXy2Window(32192)：窗口2「验证窗口设置」的数值范围。</summary>
	public static void CheckXy2Window(long[] z, int total, bool totalKnown, int canshuTotal, StepCheckResult r)
	{
		Need(r, InRange(z[1], 0, 8), "验证窗口设置：计算方向需要 0..8（当前 " + z[1] + "）");
		if (!totalKnown) r.Gap("验证窗口设置：开奖记录未加载，查询期数上界 g_nTxRecordTotal-100 无法判断");
		else Need(r, z[37] >= 0 && z[37] <= total - 100, "验证窗口设置：查询的期数需要 0.." + (total - 100) + "（当前 " + z[37] + "）");
		Need(r, InRange(z[20], 0, 1), "验证窗口设置：球序需要 0..1（当前 " + z[20] + "）");
		TypeIndexRule("验证窗口设置：属性", z[21], r);
		for (int k = 22; k <= 29; k++)
			Need(r, z[k] >= 0 && z[k] <= canshuTotal, "验证窗口设置：公式项" + (k - 21) + " 需要 0.." + canshuTotal + "（当前 " + z[k] + "）");
		Need(r, InRange(z[53], 0, 24) && InRange(z[33], 0, 24),
			"验证窗口设置：查询左右界需要 0..24（当前 左=" + z[53] + " 右=" + z[33] + "）");
	}

	/// <summary>JudgeValidXy3Window(32252)：窗口3「批量窗口设置」。</summary>
	public static void CheckXy3Window(long[] z, int total, bool totalKnown, StepCheckResult r)
	{
		Need(r, InRange(z[1], 0, 8), "批量窗口设置：计算方向需要 0..8（当前 " + z[1] + "）");
		if (!totalKnown) r.Gap("批量窗口设置：开奖记录未加载，查询期数上界 g_nTxRecordTotal 无法判断");
		else Need(r, z[9] >= 1 && z[9] < total, "批量窗口设置：查询的期数需要 1.." + (total - 1) + "（当前 " + z[9] + "）");
		Need(r, InRange(z[22], 0, 24) && InRange(z[23], 0, 24),
			"批量窗口设置：左右界需要 0..24（当前 " + z[22] + " / " + z[23] + "）");
		if (z[2] != 0)
			Need(r, InRange(z[3], 1, 100), "批量窗口设置：排除相同期数需要 1..100（当前 " + z[3] + "）");
	}

	/// <summary>JudgeValidXy4Window(32537)：窗口4「统计窗口设置」。</summary>
	public static void CheckXy4Window(long[] z, StepCheckResult r)
	{
		Need(r, InRange(z[1], 0, 8), "统计窗口设置：计算方向需要 0..8（当前 " + z[1] + "）");
		TypeIndexRule("统计窗口设置：转换属性", z[4], r);
		// 源码先把期次夹到 总期数-1，再判 1..总期数-1，所以上界永远成立，只看下界
		Need(r, z[10] >= 1, "统计窗口设置：期次需要 ≥1（当前 " + z[10] + "）");
	}

	/// <summary>JudgeValidXy5Window(32562)：窗口5「综合窗口设置」。</summary>
	public static void CheckXy5Window(long[] z, StepCheckResult r)
	{
		Need(r, InRange(z[1], 0, 8), "综合窗口设置：计算方向需要 0..8（当前 " + z[1] + "）");
		Need(r, z[10] >= 1, "综合窗口设置：期次需要 ≥1（当前 " + z[10] + "）");
	}

	/// <summary>JudgeValidXy6Window(32584)：窗口6「分组窗口设置」。</summary>
	public static void CheckXy6Window(long[] z, StepCheckResult r)
	{
		Need(r, InRange(z[1], 0, 8), "分组窗口设置：计算方向需要 0..8（当前 " + z[1] + "）");
		Need(r, InRange(z[2], 1, 1000000), "分组窗口设置：均分的组数需要 1..1000000（当前 " + z[2] + "）");
		Need(r, z[10] >= 1, "分组窗口设置：结束期次需要 ≥1（当前 " + z[10] + "）");
		Need(r, InRange(z[12], 1, 100), "分组窗口设置：分析期数需要 1..100（当前 " + z[12] + "）");
		Need(r, InRange(z[20], 1, 1000000000), "分组窗口设置：每组条数需要 1..1000000000（当前 " + z[20] + "）");
		Need(r, InRange(z[22], 0, 24) && InRange(z[23], 0, 24),
			"分组窗口设置：左右界需要 0..24（当前 " + z[22] + " / " + z[23] + "）");
	}

	/// <summary>JudgeValidXy8Window(32621)：窗口8「随机公式窗口设置」。</summary>
	public static void CheckXy8Window(long[] z, StepCheckResult r)
	{
		Need(r, InRange(z[0], 0, 2), "随机公式设置：球序需要 0..2（当前 " + z[0] + "）");
		Need(r, InRange(z[1], 0, 8), "随机公式设置：计算方向需要 0..8（当前 " + z[1] + "）");
		Need(r, InRange(z[13], 1, 99), "随机公式设置：排除相同公式的期数需要 1..99（当前 " + z[13] + "）");
		Need(r, InRange(z[14], 1, 100000), "随机公式设置：公式库数需要 1..100000（当前 " + z[14] + "）");
		Need(r, InRange(z[15], 1, 100000), "随机公式设置：公式库开始号需要 1..100000（当前 " + z[15] + "）");
		Need(r, InRange(z[18], 1, 2000), "随机公式设置：过滤总期数需要 1..2000（当前 " + z[18] + "）");
		Need(r, InRange(z[21], 0, 3), "随机公式设置：公式类型需要 0..3（当前 " + z[21] + "）");
	}

	// ================================================================== 方案级校验
	/// <summary>
	/// 逍遥原文：BaseData.cpp:40360 `g_strFanganText += "方案检验无效,计算过程中止.\r\n";`
	/// （MakeFanganComputer 里 m_pFanganXyN->JudgeCanshuValid() 之后 m_nValidFangan &lt; 1 时）。
	/// 逐字一致，标点/无空格都不能改。
	/// </summary>
	public const string InvalidPlanText = "方案检验无效,计算过程中止.";

	/// <summary>整个方案的校验结果（对应源码 m_nValidFangan：任一步骤 return 0 就 &lt; 1）。</summary>
	internal sealed class PlanCheckResult
	{
		public bool Ok = true;
		public int BadSteps;
		/// <summary>每一条硬性违规一行：「第N步 类名.动作名（窗口W 动作A）：哪条规则 值是多少」。</summary>
		public List<string> Reasons = new List<string>();
		/// <summary>能算、但需要提示的一句/几句（例如「按内置属性表计算」）。**不影响 Ok**。</summary>
		public List<string> Warns = new List<string>();

		/// <summary>诊断文本（多行）；方案有效时为空串。</summary>
		public string Detail
		{
			get { return Join(Reasons); }
		}

		/// <summary>提示文本（多行）；没有提示时为空串。</summary>
		public string WarnDetail
		{
			get { return Join(Warns); }
		}

		/// <summary>一句话提示（去重、去「第N步…」前缀太长的部分），给结果区顶部那行小字用。</summary>
		public string WarnOneLine
		{
			get
			{
				if (Warns.Count == 0) return "";
				return "提示：" + (Warns.Count > 1 ? (Warns[0] + "（另有 " + (Warns.Count - 1) + " 处同类提示）") : Warns[0]);
			}
		}

		private static string Join(List<string> list)
		{
			if (list == null || list.Count == 0) return "";
			StringBuilder sb = new StringBuilder();
			for (int i = 0; i < list.Count; i++)
			{
				if (i > 0) sb.Append("\r\n");
				sb.Append(list[i]);
			}
			return sb.ToString();
		}
	}

	/// <summary>
	/// 照 CFanganXy::JudgeCanshuValid(FanganXy.cpp:670)：逐步骤调 JudgeValidBuzou*，
	/// **任一步 return 0 就整个方案无效**（FanganXy.cpp:747「只要有一个条件无效,那么整个方案无效」）。
	///
	/// 判定口径：Invalid（源码明确 return 0）才算不通过；
	/// Unchecked（本地判不了的规则：开奖记录没加载、文本参数读不到、目录在本机不存在）
	/// 不算不通过——这些在逍遥那边也可能是有效的，据此中止就是误伤；
	/// Warns（能算，但本机没装属性库、要走内置属性表）也**不中止**，只提示。
	/// </summary>
	public static PlanCheckResult CheckPlan(XyFanScheme sc)
	{
		PlanCheckResult res = new PlanCheckResult();
		if (sc == null || sc.Flat == null) return res;    // 文件都读不出：不在这里判，交给调用方的读文件错误路径
		for (int i = 0; i < sc.Flat.Count; i++)
		{
			XyFanStep st = sc.Flat[i];
			StepCheckResult one;
			try
			{
				one = CheckStep(sc, st);
			}
			catch (Exception ex)
			{
				one = new StepCheckResult();
				one.Gap("校验异常：" + ex.Message);
				one.Finish();
			}
			string who = StepWho(st, i);
			// 提示：能算，只是本机没装对应属性库/要走内置表 —— 不中止，收集起来给界面/诊断
			for (int k = 0; k < one.Warns.Count; k++) res.Warns.Add(who + "：" + one.Warns[k]);
			if (one.State != StepCheckState.Invalid) continue;
			res.Ok = false;
			res.BadSteps++;
			if (one.Why.Count == 0) res.Reasons.Add(who + "：校验不通过");
			for (int k = 0; k < one.Why.Count; k++) res.Reasons.Add(who + "：" + one.Why[k]);
		}
		return res;
	}

	/// <summary>诊断里的「第N步（序号i）类名.动作名（窗口W 动作A，参数1=… 参数2=…）」。</summary>
	public static string StepWho(XyFanStep st, int fallbackIndex)
	{
		if (st == null) return "第" + (fallbackIndex + 1) + "步（序号" + fallbackIndex + "）";
		// 类名/动作名都取自 .fan 的那两张表，动作名自带前导「.」时会出现「类..动作」，
		// 这里压成一个点，免得出诊断时和逍遥界面上的项名对不上。
		string name = (st.ClassName + "." + st.ActionName).Replace("..", ".").Trim();
		return "第" + (st.Index + 1) + "步（序号" + st.Index + "）" + name
			+ "（窗口" + st.Window + " 动作" + st.WorkType
			+ "，参数1=" + st.WorkHelp1 + " 参数2=" + st.WorkHelp2 + "）";
	}
}