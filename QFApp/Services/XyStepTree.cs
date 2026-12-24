using System;
using System.Collections.Generic;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 「方案流程」步骤树：每项文本 + 层级，逐条照逍遥 C++ 源码移植。
///
/// 源码位置（Dth742）：
///   FanganXy.cpp:1072  CFanganXy::ShowTermTreeText  —— 清空后先插「■方案名称: 文件名」根项，
///                                                     再看 m_nValidFangan 追「 (无效)」/「 (有错)」
///   FanganXy.cpp:203   CFanganXy::ShowTermItem      —— m_root 挂在根项下
///   FanganXy.cpp:352   CFanganXy::ShowSubTermItem   —— m_pLChild = 第一个子步骤，m_pRChild = 下一个同级
///   FanganXy.cpp:314   CFanganXy::GetText(1 参)     —— 读出参数后交给 GetTiaojianText
///   BaseData.cpp:38096 CBaseData::GetTiaojianText   —— 类名+动作 →「 (有详细参数)」→ 空格 → 提取约定
///   BaseData.cpp:38163~39181 QingqiuXxxText(窗口0..9) —— 各类各类动作的文本
///   BaseData.cpp:39184 CBaseData::GetResultYueding  —— 「提取方式 + 上交方式」
///
/// 树控件是 Dth742.rc:792 的 SysTreeView32:
///   TVS_HASBUTTONS | TVS_HASLINES | TVS_LINESATROOT | TVS_SHOWSELALWAYS
/// 展不展开由系统画（ShowTermItem/ShowSubTermItem 里全部 state=TVIS_EXPANDED，
/// 且 cChildren 只在本结点有 m_pLChild 时才置 1 —— 所以**只有目录循环类那种有子步骤的
/// 结点前面才有方框**），连接线（├ └ │）也是系统画的。
/// => 源码的项文本里**一个缩进空格都没有**，层级完全靠树控件的缩进（每级一个方框宽）。
///    这里按原版实拍把这套画法补成纯文本（见 Prefix）：一级 = 两格半角，方框用 ASCII 的 [-]
///    （⊟ U+229F 在 iOS 中文字体里缺字形，真机会显示成「日」），
///    方框/连接符与后面的 ■/●/文字之间不加空格：`[-]-■方案名称: xxx`、`├-公式查询类.查询`。
/// </summary>
internal static class XyStepTree
{
	// ================================================================== 层级
	/// <summary>树里的一个步骤。左孩子=子步骤，右兄弟=下一个同级（照源码 m_pLChild / m_pRChild）。</summary>
	public sealed class Node
	{
		public int Index;                 // == XyFanScheme.Flat 下标（也是界面上第几步）
		public string Text = "";
		public Node LChild;
		public Node RChild;
		// 下面这些由 Walk 填
		public int Depth;                 // 0 = 根步骤 m_root（它挂在「方案名称」根项下）
		public bool IsLast;               // 同级里最后一项 → └，否则 ├
		public bool HasChild;
		public List<bool> AncestorIsLast = new List<bool>();
	}

	/// <summary>按源码的显示顺序（本结点 → 左子树 → 右子树）摊平成一列。</summary>
	public static List<Node> Flatten(Node root)
	{
		List<Node> rows = new List<Node>();
		if (root != null) Walk(root, 0, true, new List<bool>(), rows);
		return rows;
	}

	private static void Walk(Node n, int depth, bool isLast, List<bool> ancestorIsLast, List<Node> rows)
	{
		if (n == null || depth > 60) return;
		n.Depth = depth;
		n.IsLast = isLast;
		n.HasChild = n.LChild != null;
		n.AncestorIsLast = ancestorIsLast;
		rows.Add(n);
		// 子步骤：源码 ShowSubTermItem 用 for(p = m_pLChild; p; p = p->m_pRChild) 逐个插，
		// 每个子步骤插完立刻递归插它自己的子步骤（先序），所以深度优先展开。
		List<bool> childAnc = new List<bool>(ancestorIsLast.Count + 1);
		childAnc.AddRange(ancestorIsLast);
		childAnc.Add(isLast);
		for (Node c = n.LChild; c != null; c = c.RChild)
			Walk(c, depth + 1, c.RChild == null, childAnc, rows);
	}

	/// <summary>
	/// 一行左边那截，逐字符对齐原版实拍：
	///   [-]-■方案名称: 特围方案
	///     [-]-●目录循环类.汇总  // 取结果综合 上交给父步骤
	///       ├-公式查询类.选择公式查询参数 共44个  (有详细参数)
	///       ├-公式查询类.公式查询窗口设置  (有详细参数)
	///       [-]-●目录循环类.数字循环 从4开始到35结束共32次  // 取结果综合 上交给父步骤
	/// 规则：
	///   1) 一列 = 两个半角格；第 0 列是根项「■方案名称」自己的列（根项唯一，永远画空格），
	///      第 k 列（k&gt;=1）是第 k-1 层祖先的列 —— 祖先不是同级最后一个就画「│ 」延续；
	///   2) 有子步骤的结点：方框「[-]-」直接顶在连接符的位置（原版实拍里这种结点前面没有 ├/└），
	///      方框、连字符、●/■ 三者紧贴，中间没有空格；
	///   3) 叶子结点：`├-` / `└-`，连字符紧贴，不是「├ 」那种留空格的写法；
	///   4) 全用半角填充，不用全角空格 \u3000（iOS 中文字体里宽度不定，会和下一列的竖线错开）。
	/// </summary>
	public static string Prefix(Node n)
	{
		if (n == null) return "";
		StringBuilder sb = new StringBuilder(16);
		for (int k = 0; k <= n.Depth; k++)
		{
			// k=0：根项列；k>=1：第 k-1 层祖先列（祖先 IsLast → 不再往下画竖线）
			bool last = k < 1 || (k - 1 < n.AncestorIsLast.Count && n.AncestorIsLast[k - 1]);
			sb.Append(last ? "  " : "\u2502 ");
		}
		if (n.HasChild) sb.Append("[-]-");
		else sb.Append(n.IsLast ? "\u2514-" : "\u251c-");
		return sb.ToString();
	}

	/// <summary>「■方案名称: 文件名」——FanganXy.cpp:1090-1104，文件名转小写并去掉 .fan。</summary>
	public static string RootText(string pathOrName, bool invalid)
	{
		string name = System.IO.Path.GetFileName(pathOrName ?? "");
		name = name.ToLowerInvariant();
		int n = name.IndexOf(".fan", StringComparison.Ordinal);
		if (n > 0) name = name.Substring(0, n);
		string s = "\u25a0方案名称: " + name;
		if (invalid) s += " (无效)";     // 源码 m_nValidFangan < 1（" (有错)" 是 ==1，源码里不会产生）
		return s;
	}

	/// <summary>根项前面那截：方框和「■」紧贴（`[-]-■方案名称: xxx`）。</summary>
	public const string RootPrefix = "[-]-";

	/// <summary>
	/// 一整行（前缀 + 项文本），供流程表直接显示。
	/// 源码 GetTiaojianText 末尾会补一个空格再拼「// 提取约定」，没有提取约定时行尾就留着空格；
	/// 显示时去掉，免得复制/对照时看着像多了一个字符。
	/// </summary>
	public static string Line(Node n)
	{
		if (n == null) return "";
		return (Prefix(n) + n.Text).TrimEnd(' ');
	}

	// ================================================================== 一项文本
	/// <summary>照 STEPOFFANGAN 需要的字段（PlanPage 从 XyFanStep 填，测试台从字节直接填）。</summary>
	public sealed class StepView
	{
		public int Window;
		public int WorkType;
		public int WorkHelp1;
		public int WorkHelp2;
		public int ResultMake;      // m_bResultMake
		public int ResultSaveTo;    // m_nResultSaveTo
		public int HasXiangxi;      // m_bHasXiangxiCanshu
		public int ValidStep;       // m_bValidStep：<1 无效 → "Ｘ "；<2 → "？ "（源码顺序）
		public string TextParam = "";   // m_astrFile[m_iPosPathfile]
		public int PickCount = -1;      // 参数表里勾了几个（窗口1/动作0「共N个」），<0 = 没有参数表
		public bool QuZhuiduo, QuZhuishao, QuZhongjian, SheZhuiduo, SheZhuishao, SheZhongjian;
		public int QuZhuiduoN, QuZhuishaoN, QuZhongjianS, QuZhongjianE;
		public int SheZhuiduoN, SheZhuishaoN, SheZhongjianS, SheZhongjianE;
	}

	/// <summary>
	/// CBaseData::GetTiaojianText(38096)：
	///   类名+动作（QingqiuXxxText）→ 有详细参数加「 (有详细参数)」→ 结尾补空格 →
	///   接 GetResultYueding 的「提取方式 + 上交方式」→ 最后按 m_bValidStep 在前面加「Ｘ 」/「？ 」
	/// nXiangxiTishi 在树里恒为 1（GetText 只传 pNode，BaseData.h:1324 默认 1）。
	/// 提取约定前按原版实拍留**两个**空格（源码是「空格 + ‖ 」，这里 ‖ 写成「//」），
	/// 即「…汇总  // 取结果综合 上交给父步骤」。
	/// </summary>
	public static string Text(StepView s)
	{
		if (s == null) return "";
		string name = ClassText(s);
		if (s.HasXiangxi != 0) name += " (有详细参数)";
		string yue = ResultYueding(s);
		if (yue.Length > 0)
			name = name.TrimEnd(' ') + "  " + yue;
		else if (name.Length == 0 || name[name.Length - 1] != ' ')
			name += " ";
		if (s.ValidStep < 1) name = "\uff38 " + name;        // Ｘ
		else if (s.ValidStep < 2) name = "\uff1f " + name;   // ？
		return name;
	}

	/// <summary>按 m_bWindow 分发到源码的 10 个 QingqiuXxxText（BaseData.cpp:38096 switch）。</summary>
	private static string ClassText(StepView s)
	{
		switch (s.Window)
		{
			case 0: return W0(s);
			case 1: return W1(s);
			case 2: return W2(s);
			case 3: return W3(s);
			case 4: return W4(s);
			case 5: return W5(s);
			case 6: return W6(s);
			case 7: return W7(s);
			case 8: return W8(s);
			case 9: return W9(s);
			default: return "";
		}
	}

	// ---- 窗口0 目录循环类 QingqiuMuluxunhuanText(38230) ----
	private static string W0(StepView s)
	{
		string t = "\u25cf目录循环类";      // ● —— 帮助文档：「凡是目录循环类的步骤,在它的名称前面都有一个●标记」
		switch (s.WorkType)
		{
			case 0: t += ".汇总"; break;
			case 1:
				int n = s.WorkHelp2 >= s.WorkHelp1
					? s.WorkHelp2 - s.WorkHelp1 + 1
					: s.WorkHelp1 - s.WorkHelp2 + 1;
				t += ".数字循环 从" + s.WorkHelp1 + "开始到" + s.WorkHelp2 + "结束共" + n + "次";
				break;
			case 2: t += ".默认目录的子目录循环 "; break;
			case 3:
				t += ".默认目录的名称循环 ";
				t += s.WorkHelp1 != 0 ? "专用库循环" : "通用库循环";
				break;
			case 4: t += ".默认目录的方案循环 "; break;
			case 5: t += ".同位循环 " + s.WorkHelp1 + "期" + TongweiName(s.WorkHelp2 - 1); break;
			case 6: t += ".多期计算直送数据中心 " + s.WorkHelp1 + "期"; break;
		}
		return t;
	}

	// ---- 窗口1 公式查询类 QingqiuGongshichaxunText(38331) ----
	private static string W1(StepView s)
	{
		string t = "公式查询类";
		switch (s.WorkType)
		{
			case 0:
				t += ".选择公式查询参数";
				// 原版实拍：「共N个」后面 1 个空格 + GetTiaojianText 的「 (有详细参数)」= 共 2 个空格
				t += " 共" + (s.PickCount > 0 ? s.PickCount : 0) + "个 ";
				break;
			case 1: t += ".公式查询窗口设置 "; break;
			case 2: t += ".查询 "; break;
			case 3: t += ".极限 "; break;
			case 4: t += ".球模查询 "; break;
			case 5: t += ".球模极限 "; break;
			case 6: t += ".区域查询 "; break;
			case 7: t += ".区域极限 "; break;
			case 8: t += ".清临时库 "; break;
			case 9: t += ".百里 "; break;
			case 10: t += ".挑一 "; break;
			case 11: t += ".分析 "; break;
			case 12: t += "幸运同位(" + s.TextParam + ") "; break;        // 源码没有前导「.」
			case 13: t += "幸运妹妹同位(" + s.TextParam + ") "; break;
			case 14: t += ".级别挑选 " + WindowText(s.WorkHelp1); break;
			case 15: t += ".球模级别挑选 " + WindowText(s.WorkHelp1); break;
			case 16: t += ".区域级别挑选 " + WindowText(s.WorkHelp1); break;
			case 17: t += ".文件级别挑选 " + s.TextParam; break;
			case 18: t += ".文件球模级别挑选 " + s.TextParam; break;
			case 19: t += ".文件区域级别挑选 " + s.TextParam; break;
			case 20: t += s.WorkHelp1 != 0 ? ".设置球序 大小序" : ".设置球序 落球序"; break;
			case 21: t += ".设置公式级别类型 " + ClassLevelName(s.WorkHelp1); break;
			case 22: t += ".设置无连中 " + SetOrNot(s.WorkHelp1); break;
			case 23:
				t += ".设置公式属性 ";
				if (XyClassValue.IsValid(s.WorkHelp1))
					t += XyClassValue.NameOf(s.WorkHelp1) + " ";
				break;
			case 24: t += ".加减公式属性 " + s.WorkHelp1 + "位 "; break;
			case 25: t += ".设置显码数 " + SetOrNot(s.WorkHelp1); break;
			case 26: t += ".设置强制使用参数 " + SetOrNot(s.WorkHelp1); break;
			case 27: t += ".设置排除相同 " + SetOrNot(s.WorkHelp1); break;
			case 28: t += ".设置排除相同期数 " + s.WorkHelp1 + "期 "; break;
			case 29: t += ".设置公式项数 " + s.WorkHelp1 + "项 "; break;
			case 30: t += ".设置取数字项 " + SetOrNot(s.WorkHelp1); break;
			case 31:
				t += ".公式显示选择 ";
				switch (s.WorkHelp1)
				{
					case 0: t += "带数值带结果 "; break;
					case 1: t += "带数值无结果 "; break;
					case 2: t += "无数值带结果 "; break;
					case 3: t += "无数值无结果 "; break;
					case 4: t += "不显示公式 "; break;
					case 5: t += "只分析不显示 "; break;
				}
				break;
			case 32: t += ".设置结果带%号 " + SetOrNot(s.WorkHelp1); break;   // 「%号」不是格式符
			case 33:
				t += ".公式输出选择 ";
				switch (s.WorkHelp1)
				{
					case 0: t += "公式在结果框显示 "; break;
					case 1: t += "公式强制文本输出 "; break;
					case 2: t += "公式直接文本输出 "; break;
					case 3: t += "公式直接输入分组 "; break;
				}
				break;
			case 34: t += ".设置公式保存 " + SetOrNot(s.WorkHelp1); break;
			case 35: t += ".设置保存专用格式 " + SetOrNot(s.WorkHelp1); break;
			case 36: t += ".分析历史记录 " + (s.WorkHelp1 != 0 ? "选择 " : "不选择 "); break;
			case 37: t += ".设定历史分析期数 " + s.WorkHelp1 + "期 "; break;
			case 38: t += ".首级对错模式选择 " + (s.WorkHelp1 != 0 ? "连错 " : "连对 "); break;
			case 39: t += ".设置第N级对错期数 第" + s.WorkHelp1 + "级设为" + s.WorkHelp2 + "期 "; break;
			case 40: t += ".加减第N级对错期数 第" + s.WorkHelp1 + "级加减" + s.WorkHelp2 + " "; break;
			case 41: t += ".设置定位左界 " + s.WorkHelp1 + " "; break;
			case 42: t += ".设置定位右界 " + s.WorkHelp1 + " "; break;
			case 43: t += ".设置文本公式属性 " + s.TextParam + " "; break;
			case 44: t += ".设置公式项数 " + s.WorkHelp1 + "项 "; break;
			case 45: t += ".加减公式项数 " + s.WorkHelp1 + "项 "; break;
			case 46: t += ".默认文件级别挑选 " + (s.WorkHelp1 != 0 ? "专" : "通") + "用库 "; break;
			case 47: t += ".默认文件球模级别挑选 " + (s.WorkHelp1 != 0 ? "专" : "通") + "用库 "; break;
			case 48: t += ".默认文件区域级别挑选 " + (s.WorkHelp1 != 0 ? "专" : "通") + "用库 "; break;
		}
		return t;
	}

	// ---- 窗口2 公式验证类 QingqiuGongshiyanzhengText(38608) ----
	private static string W2(StepView s)
	{
		string t = "公式验证类";
		switch (s.WorkType)
		{
			case 1: t += ".公式验证窗口设置 "; break;
			case 2: t += ".验证 "; break;
			case 3: t += ".球模验证 "; break;
			case 4: t += ".批验 "; break;
			case 5: t += ".球模批验 "; break;
			case 6: t += ".定位验证 "; break;
			case 7: t += ".定位批验 "; break;
			case 8: t += ".设置新查询期数 " + s.WorkHelp1 + "期"; break;
			case 9: t += ".排除相同公式 " + WindowText(s.WorkHelp1); break;
			case 10: t += ".文件排除相同公式 " + s.TextParam; break;
			case 11: t += ".默认文件排除相同公式 " + (s.WorkHelp1 != 0 ? "专用库" : "通用库"); break;
			case 12: t += ".随机化公式 " + WindowText(s.WorkHelp1); break;
			case 13: t += ".文件随机化公式 " + s.TextParam; break;
			case 14: t += ".默认文件随机化公式 " + (s.WorkHelp1 != 0 ? "专用库" : "通用库"); break;
			case 15: t += ".公式挑选(" + s.TextParam + ") "; break;
			case 16: t += ".球模公式挑选(" + s.TextParam + ") "; break;
			case 17: t += ".区域公式挑选(" + s.TextParam + ") "; break;
			case 18: t += ".默认文件公式挑选(" + s.TextParam + ") " + (s.WorkHelp1 != 0 ? "专用库" : "通用库"); break;
			case 19: t += ".默认文件球模公式挑选(" + s.TextParam + ") " + (s.WorkHelp1 != 0 ? "专用库" : "通用库"); break;
			case 20: t += ".默认文件区域公式挑选(" + s.TextParam + ") " + (s.WorkHelp1 != 0 ? "专用库" : "通用库"); break;
		}
		return t;
	}

	// ---- 窗口3 批量计算类 QingqiuPilianjishuanText(38700)：只在 m_bWindow==3 时给文本 ----
	private static string W3(StepView s)
	{
		if (s.Window != 3) return "";
		string t = "批量计算类";
		string lib = s.WorkHelp1 != 0 ? "专用库" : "通用库";
		switch (s.WorkType)
		{
			case 1: t += ".批量计算窗口设置 "; break;
			case 2: t += ".设置批量窗口期数 " + s.WorkHelp1 + "期"; break;
			case 3: t += ".增减批量窗口期数 " + s.WorkHelp1 + "期"; break;
			case 4: t += ".批量 "; break;
			case 5: t += ".球模批量 "; break;
			case 6: t += ".区域批量 "; break;
			case 7: t += ".文件批量 " + s.TextParam; break;
			case 8: t += ".文件球模批量 " + s.TextParam; break;
			case 9: t += ".文件区域批量 " + s.TextParam; break;
			case 10: t += ".默认公式库批量 " + lib; break;
			case 11: t += ".默认公式库球模批量 " + lib; break;
			case 12: t += ".默认公式库区域批量 " + lib; break;
			case 13: t += ".目录批量 " + s.TextParam; break;
			case 14: t += ".目录球模批量 " + s.TextParam; break;
			case 15: t += ".目录区域批量 " + s.TextParam; break;
			case 16: t += ".默认目录批量 "; break;
			case 17: t += ".默认目录球模批量 "; break;
			case 18: t += ".默认目录区域批量 "; break;
			case 19: t += ".分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期)"; break;
			case 20: t += ".球模分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期)"; break;
			case 21: t += ".区域分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期)"; break;
			case 22: t += ".文件分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期) " + s.TextParam; break;
			case 23: t += ".文件球模分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期) " + s.TextParam; break;
			case 24: t += ".文件区域分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期) " + s.TextParam; break;
			case 25: t += ".默认通用库分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期)"; break;
			case 26: t += ".默认通用库球模分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期)"; break;
			case 27: t += ".默认通用库区域分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期)"; break;
			case 28: t += ".默认专用库分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期)"; break;
			case 29: t += ".默认专用库球模分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期)"; break;
			case 30: t += ".默认专用库区域分公式(命中" + s.WorkHelp1 + " - " + s.WorkHelp2 + "期)"; break;
		}
		return t;
	}

	// ---- 窗口4 号码统计类 QingqiuHaomatongjiText(38826) ----
	private static string W4(StepView s)
	{
		string t = "号码统计类";
		switch (s.WorkType)
		{
			case 1: t += ".号码统计窗口设置 "; break;
			case 2: t += ".号码统计 "; break;
			case 3: t += ".删除少于A的行 " + s.WorkHelp1; break;
			case 4: t += ".过滤号码 "; break;
			case 5: t += ".单属性号码统计 "; break;
			case 6: t += ".设置文本公式属性 " + s.TextParam + " "; break;
			case 7: t += ".加减公式属性 " + s.WorkHelp1 + "位 "; break;
			case 8: t += s.WorkHelp1 == 0 ? ".属性连中极限 整个历史 " : ".属性连中极限 " + s.WorkHelp1 + "期 "; break;
			case 9: t += s.WorkHelp1 == 0 ? ".属性连错极限 整个历史 " : ".属性连错极限 " + s.WorkHelp1 + "期 "; break;
			case 10: t += ".删除括号 "; break;
			case 11: t += ".过滤属性 "; break;
			case 12: t += s.WorkHelp1 == 0 ? ".近期统计 整个历史 " : ".近期统计 " + s.WorkHelp1 + "期 "; break;
		}
		return t;
	}

	// ---- 窗口5 结果综合类 QingqiuJieguozongheText(38892) ----
	private static string W5(StepView s)
	{
		string t = "结果综合类";
		switch (s.WorkType)
		{
			case 1: t += ".结果综合窗口设置 "; break;
			case 2: t += ".文本结果综合 "; break;
			case 3: t += ".文本结果提取 "; break;
			case 4: t += ".直接分组统计 每组" + s.WorkHelp1 + "行" + (s.WorkHelp2 != 0 ? "且零头行统计" : ""); break;
			case 5: t += ".旋转分组统计 " + WindowText(s.WorkHelp1) + " 每组" + s.WorkHelp2 + "行"; break;
		}
		return t;
	}

	// ---- 窗口6 分组功能类 QingqiuFenzugongnengText(38925) ----
	private static string W6(StepView s)
	{
		string t = "分组功能类";
		string lib = s.WorkHelp1 != 0 ? "专用库" : "通用库";
		switch (s.WorkType)
		{
			case 1: t += ".分组功能窗口设置 "; break;
			case 2: t += ".设置分析期数 " + s.WorkHelp1 + "期"; break;
			case 3: t += ".分析期数增减 " + s.WorkHelp1 + "期"; break;
			case 4: t += ".分组提取(" + s.TextParam + ") "; break;
			case 5: t += ".球模分组提取(" + s.TextParam + ") "; break;
			case 6: t += ".区域分组提取(" + s.TextParam + ") "; break;
			case 7: t += ".默认库分组提取(" + s.TextParam + ") " + lib; break;
			case 8: t += ".默认库球模分组提取(" + s.TextParam + ") " + lib; break;
			case 9: t += ".默认库区域分组提取(" + s.TextParam + ") " + lib; break;
			case 10: t += ".文件分组 " + s.TextParam; break;
			case 11: t += ".默认目录分组提取(" + s.TextParam + ")"; break;
			case 12: t += ".默认目录球模分组提取(" + s.TextParam + ")"; break;
			case 13: t += ".默认目录区域分组提取(" + s.TextParam + ")"; break;
			case 14: t += ".文本同位提取(" + s.TextParam + ") " + WindowText(s.WorkHelp1); break;
		}
		return t;
	}

	// ---- 窗口7 基本操作类 QingqiuJibencaozuoText(38995) ----
	// 动作名取 m_XyFanganShowDA1Jibencaozuo[nWorkType].m_cNameShuxing（XiaoYaoDlg.cpp:738 那张 38 条表），
	// 并且统一截到第一个 '(' 之前 —— 所以「文本框内容保存到指定文本文件(12..82)」显示成「文本框内容保存到指定文本文件」。
	private static string W7(StepView s)
	{
		if (s.Window != 7) return "";
		string t = "基本操作类";
		int a = s.WorkType;
		string name = (a >= 0 && a < BasicOps.Length) ? BasicOps[a] : "";
		int p = name.IndexOf('(');
		if (p > 0) name = name.Substring(0, p);
		string win = WindowText(s.WorkHelp1);
		string win2 = WindowText(s.WorkHelp2);
		if (a >= 0 && a < 13) t += "." + name + " " + win;
		else if (a >= 13 && a <= 14) t += "." + name + " " + win + " \u2192 " + win2;   // →
		else if (a == 15) t += "." + name + " " + win + " \u2192 " + s.TextParam;
		else if (a == 16) t += "." + name + " " + win + " \u2190 " + s.TextParam;        // ←
		else if (a >= 17 && a <= 20) t += "." + name + " " + win;
		else if (a == 21)
		{
			int n = s.WorkHelp1;
			string dir = (n > 0 && n < 10) ? Directions[n - 1] : "无效";
			t += "." + name + " " + dir + "方向";
		}
		else if (a == 22) t += "." + name + " " + s.WorkHelp1 + "期 ";
		else if (a >= 23 && a <= 24) t += "." + name;
		else if (a >= 25 && a <= 26) t += "." + name + " \u2501 " + s.TextParam + " ";   // ━
		else if (a == 27) t += "." + name;
		else if (a == 28) t += "." + name + " " + win + " \u2192 " + s.TextParam;
		else if (a == 29) t += "." + name + " " + win + " \u2190 " + s.TextParam;
		else if (a >= 30 && a <= 33) t += "." + name + " " + win + " \u2192 " + s.TextParam;
		else if (a >= 34 && a <= 35) t += "." + name + " " + win + " \u2190 " + s.TextParam;
		else if (a == 36) t += "." + name + " " + win + "的公式属性转换为" + s.TextParam;
		else if (a == 37) t += "." + name + " " + win + "的公式球序转换为" + (s.WorkHelp2 != 0 ? "大小序" : "落球序");
		return t;
	}

	// ---- 窗口8 随机公式类 QingqiuShuijiGongshiTextXy8(38280) ----
	private static string W8(StepView s)
	{
		string t = "随机公式类";
		switch (s.WorkType)
		{
			case 1: t += ".随机公式窗口设置 "; break;
			case 2: t += ".开始生成公式库 "; break;
			case 3: t += ".文件转换专用库 " + s.TextParam; break;
			case 4: t += ".文件转换通用库 " + s.TextParam; break;
			case 5: t += ".目录转换专用库 " + s.TextParam; break;
			case 6: t += ".目录转换通用库 " + s.TextParam; break;
			case 7: t += ".默认库文件转换专用库 "; break;
			case 8: t += ".默认库文件转换通用库 "; break;
			case 9: t += ".默认目录转换专用库 "; break;
			case 10: t += ".默认目录转换通用库 "; break;
			case 11: t += ".生成公式库到指定目录 " + s.TextParam; break;
			case 12: t += ".生成公式库到默认目录 "; break;
		}
		return t;
	}

	// ---- 窗口9 方案后期处理类 QingqiuFananHouchuliTextXy9(38163)：类名自带尾点，动作名没有前导「.」----
	private static string W9(StepView s)
	{
		string t = "方案后期处理类.";
		switch (s.WorkType)
		{
			case 1: t += "设置写测试暂存器 " + (s.WorkHelp1 != 0 ? "" : "不") + "允许"; break;
			case 2: t += "默认方案结果的组合提取(分析" + s.WorkHelp1 + "期," + s.TextParam + ")"; break;
			case 3: t += "默认方案结果的提取 "; break;
			case 4: t += "默认方案结果的同位 " + s.WorkHelp1 + "期" + TongweiName(s.WorkHelp2 - 1); break;
			case 5: t += "清空所有暂存器"; break;
			case 6: t += "清空指定暂存器 暂存器" + s.WorkHelp1; break;
			case 7: t += "暂存器替换文本框 暂存器" + s.WorkHelp1 + " -> " + WindowText(s.WorkHelp2); break;
			case 8: t += "暂存器添加文本框 暂存器" + s.WorkHelp1 + " -> " + WindowText(s.WorkHelp2); break;
			case 9: t += "数据中心组合处理(" + s.TextParam + ")"; break;
			case 10: t += "数据中心带次数组合处理(" + s.TextParam + ")"; break;
			case 11: t += "默认方案结果送数据中心 " + s.WorkHelp1 + "期"; break;
			case 12: t += "数据中心显示到文本框 " + WindowText(s.WorkHelp1); break;
			case 13: t += "数据中心各期数据预先处理"; break;
		}
		return t;
	}

	// ================================================================== 结果约定
	/// <summary>
	/// CBaseData::GetResultYueding(39184)：「提取方式 + 上交方式」。
	/// 源码前缀是「‖」(U+2016)—— 实拍和用户要求都写「//」，且 ‖ 在部分机器上会缺字形，
	/// 这里统一用「// 」，后面接法完全照源码：
	///   1..13 →「// 取结果综合 上交给父步骤」/「// 取定位(取最多3位 ) 添加到暂存器2」
	///   14    →「// 直送数据中心 」（这种不带上交方式）
	/// </summary>
	public static string ResultYueding(StepView p)
	{
		int rm = p.ResultMake;
		if (rm < 1 || rm > 14) return "";
		if (rm == 14) return "// 直送数据中心 ";
		StringBuilder sb = new StringBuilder("// ");
		switch (rm)
		{
			case 1: sb.Append("取结果综合"); break;
			case 2: sb.Append("取百分比综合"); break;
			case 3: sb.Append("取最低位"); break;
			case 4: sb.Append("取最高位"); break;
			case 5: sb.Append("取两头"); break;
			case 6: sb.Append("取非最低位"); break;
			case 7: sb.Append("取非最高位"); break;
			case 8: sb.Append("取非两头"); break;
			case 9: sb.Append("取定位"); break;
			case 10: sb.Append("取绝对定位"); break;
			case 11: sb.Append("取最低位(只一项)"); break;
			case 12: sb.Append("取最高位(只一项)"); break;
			case 13: sb.Append("取次数"); break;
		}
		// 定位 / 绝对定位：括号里列「取最多」「取最少」「取第」「舍最多」「舍最少」「舍第」
		if (rm == 9 || rm == 10)
		{
			sb.Append('(');
			if (p.QuZhuiduo) sb.Append("取最多").Append(p.QuZhuiduoN).Append("位 ");
			if (p.QuZhuishao) sb.Append("取最少").Append(p.QuZhuishaoN).Append("位 ");
			if (p.QuZhongjian) sb.Append("取第").Append(p.QuZhongjianS).Append('\u2192').Append(p.QuZhongjianE).Append("位 ");   // →
			if (p.SheZhuiduo) sb.Append("舍最多").Append(p.SheZhuiduoN).Append("位 ");
			if (p.SheZhuishao) sb.Append("舍最少").Append(p.SheZhuishaoN).Append("位 ");
			if (p.SheZhongjian) sb.Append("舍第").Append(p.SheZhongjianS).Append('\u2192').Append(p.SheZhongjianE).Append("位 ");
			sb.Append(')');
		}
		if ((rm == 3 || rm == 11) && p.QuZhuishao)
			sb.Append("且小于").Append(p.QuZhuishaoN).Append("次 ");
		if ((rm == 4 || rm == 12) && p.QuZhuiduo)
			sb.Append("且大于").Append(p.QuZhuiduoN).Append("次 ");
		if (rm == 13)
		{
			sb.Append('(');
			if (p.QuZhuiduo) sb.Append("取大于").Append(p.QuZhuiduoN).Append("次 ");
			if (p.QuZhuishao) sb.Append("取小于").Append(p.QuZhuishaoN).Append("次 ");
			if (p.QuZhongjian) sb.Append("取第").Append(p.QuZhongjianS).Append('\u2192').Append(p.QuZhongjianE).Append("次 ");
			if (p.SheZhuiduo) sb.Append("舍大于").Append(p.SheZhuiduoN).Append("次 ");
			if (p.SheZhuishao) sb.Append("舍小于").Append(p.SheZhuishaoN).Append("次 ");
			if (p.SheZhongjian) sb.Append("舍第").Append(p.SheZhongjianS).Append('\u2192').Append(p.SheZhongjianE).Append("次 ");
			sb.Append(')');
		}
		if (sb.Length > 0 && sb[sb.Length - 1] != ' ') sb.Append(' ');
		// 方案后期处理类「数据中心各期数据预先处理」不写上交给谁
		if (p.Window != 9 || p.WorkType != 13)
			sb.Append(p.ResultSaveTo > 0 ? "添加到暂存器" + p.ResultSaveTo : "上交给父步骤");
		return sb.ToString();
	}

	// ================================================================== 小字典（源码里的名字表）
	/// <summary>同位方式名（BaseData.cpp:44325，注意**自带尾空格**）。mode = m_nWorkHelp2 - 1。</summary>
	public static string TongweiName(int mode)
	{
		switch (mode)
		{
			case 0: return "同位 ";
			case 1: return "最高同位 ";
			case 2: return "最低同位 ";
			case 3: return "绝对同位 ";
			case 4: return "最高绝对同位 ";
			case 5: return "最低绝对同位 ";
			default: return "";
		}
	}

	/// <summary>文本框编号 → 窗口名（BaseData.cpp:19057 GetValidXyWindowtext，只覆盖这些号）。</summary>
	public static string WindowText(int n)
	{
		switch (n)
		{
			case 11:
			case 12: return "公式查询窗口文本框";
			case 21: return "公式验证窗口左文本框";
			case 22: return "公式验证窗口右文本框";
			case 31: return "批量计算窗口左文本框";
			case 32: return "批量计算窗口右文本框";
			case 41: return "号码统计窗口上文本框";
			case 42: return "号码统计窗口下文本框";
			case 51: return "结果综合窗口左文本框";
			case 52: return "结果综合窗口右文本框";
			case 61: return "分组功能窗口上文本框";
			case 62: return "分组功能窗口下文本框";
			case 71:
			case 72: return "方案设计窗口文本框";
			default: return "";
		}
	}

	/// <summary>1设置 / 0不设置（源码里 10 来处都是这一对）。</summary>
	private static string SetOrNot(int v) { return v != 0 ? "1设置 " : "0不设置 "; }

	/// <summary>公式级别类型名（BaseData.cpp:185 m_astrXyClassName，23 条）。</summary>
	private static string ClassLevelName(int i)
	{
		if (i < 0 || i >= ClassLevels.Length) return "";
		return ClassLevels[i];
	}

	/// <summary>方向名（BaseData.cpp:128 m_anFangxiangName，9 条）。</summary>
	private static readonly string[] Directions =
	{
		"平码一", "平码二", "平码三", "平码四", "平码五", "平码六", "特别号", "纯平码", "平特码"
	};

	private static readonly string[] ClassLevels =
	{
		"一级公式", "X期内命中Y期", "X期内不命中Y期", "X期内只命中Y期", "X期内只命中Y-Z期",
		"二级公式", "三级公式", "四级公式", "五级公式", "六级公式", "七级公式", "八级公式",
		"九级公式", "十级公式", "十一级公式", "十二级公式",
		"X期内只命中Y期再连对Z期", "X期内只命中Y期再连错Z期",
		"X期内只命中Y-Z期再连对M期", "X期内只命中Y-Z期再连错M期",
		"X期最大连中Y期再连对Z期", "X期最大连错Y期再连错Z期",
		"未筛选的顺序全公式集"
	};

	/// <summary>基本操作类 38 条动作名（XiaoYaoDlg.cpp:738 xyyfanganshow7[38] 的 m_cNameShuxing）。</summary>
	private static readonly string[] BasicOps =
	{
		"文本框内容→暂存(12..82)",
		"暂存内容→文本框(12..82)",
		"文本框内容全选(12..82)",
		"文本框选定内容剪切(12..82)",
		"文本框选定内容复制(12..82)",
		"文本框内进行粘贴(12..82)",
		"文本框内容全部清除(12..82)",
		"文本框提取公式→批量(12..82)",
		"文本框提取公式→分组(12..82)",
		"文本框统计结果→综合(12..82)",
		"文本框百分比结果→综合(12..82)",
		"文本框统计结果最低位→统计(12..82)",
		"文本框统计结果最高位→统计(12..82)",
		"文本框内容添到另一文本框(12..82  12..82)",
		"文本框内容替换另一文本框(12..82  12..82)",
		"文本框内容保存到指定文本文件(12..82)",
		"指定文本文件内容替换文本框(12..82)",
		"文本框公式保存到默认通用公式库(12..82)",
		"文本框公式保存到默认专用公式库(12..82)",
		"默认通用公式库替换文本框(12..82)",
		"默认专用公式库替换文本框(12..82)",
		"修改当前循环的计算方向(1..9)",
		"增减当前循环的期次位置(-1000..1000)",
		"当前循环数字转换为当前循环默认名称",
		"当前循环默认名称转换(创建)当前循环默认目录",
		"设置当前循环默认目录",
		"设置当前循环默认名称",
		"清空所有文本框",
		"文本框内容添加到指定文本文件(12..82)",
		"从指定文本文件添加到文本框(12..82)",
		"保存公式到指定通用文件(12..82)",
		"添加公式到指定通用文件(12..82)",
		"保存公式到指定专用文件(12..82)",
		"添加公式到指定专用文件(12..82)",
		"从指定专用文件替换公式(12..82)",
		"从指定专用文件添加公式(12..82)",
		"转换公式属性(12..82)",
		"转换公式球序(12..82)"
	};
}
