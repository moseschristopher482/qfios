using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

// 窗口1「公式查询」17 个功能 —— 逐行对照 Dth742 BaseData.cpp（GBK）移植。
// 源码行号对应如下（函数入口）：
//   查询            MakeXy1ChaXun              19343 → CalXy1DataNew        35865
//   球模查询        MakeXy1ChaXunM49           29155 → CalXy1DataM49        29362
//   区域查询        MakeXy1ChaXunDawei         19552 → CalXy1DataDawei      19910
//   极限            MakeXy1Jixian              22629
//   球模极限        MakeXy1JixianM49           22850
//   区域极限        MakeXy1JixianDawei         22740
//   级别判定        JudgeXy1DuiCuoModeItemsValid 19767
//   公式文本        GetXy1GongshiValueText     21861 / …M49 21922 / …Daizhuang 21770
//   条件文本        QingqiuXy1ShezhiText       32279；级别名 GetXy1ClassNameText 22956
//   结果统计        ShowXyTongjiShuju           37570
//   挑一 / 百里     MakeXy1BaiLiChaXun 24967 → CalXy1BaiLiData 25008
//   生成杂项数据    MakeXy1ZaxingData          24605
//   杂项分析        MakeXy1ZaxiangFenxiData    23840 → ZaxiangFenxi 24172
//   杂项极限        MakeXy1ZaxiangJixianData   24764
//   宁静数据        MakeXy1LingjingFenxiData   31873 → LingjingFenxi 23949
//   级别挑选        MakeXy1JibieTiaoxuan       48693 → CalXy1JibieTiqoxuan 48777
//   清临时库        CleanXyTempDir             21991
//
// 文件/目录：原版是 m_strTxDir + "XY"（临时公式库、ZaXiangV.dat 都在这里），
// 本版对应 App 数据目录下的 QFApp\XY，iOS 上就是沙盒 Documents/Library 目录。
//
// 参数映射（界面上只有 参数A / 参数B / 参数A原文 三个入口，这里给出固定口径）：
//   参数B   = 公式级别 m_anXy1Second[2]（0..22，默认 22 = 未筛选的顺序全公式集）
//   参数A   = 各级阈值 m_anXy1Second[41..52]（原版每个级别一组独立阈值，这里默认各级同值）
//   参数A原文 可以写更细的源码参数，例如：级别=3;阈值=10,5;项数=4;常数=2;排除=3;显码次
//             （完整关键字见 W1P.ParseTokens）

/// <summary>
/// 排障开关（QFAPP_DIAG / QFAPP_DIAG2 / QFAPP_DIAG_ALL …）的进程级缓存。
///
/// 原来这几个开关是在「每条候选公式」的循环体里用 Environment.GetEnvironmentVariable 读的，
/// 一次读要走一次 P/Invoke 并新建一个字符串；查询类方案一次枚举 19 万条候选，
/// 光开关判断就多出几十万次系统调用（实测是本类方案的主要开销之一）。
/// 开关只在启动前设定、运行期不变，所以读一次记住即可 —— 判定结果与每次重读完全相同。
/// </summary>
internal static class XyEnvFlag
{
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, bool> Cache
		= new System.Collections.Concurrent.ConcurrentDictionary<string, bool>(StringComparer.Ordinal);

	public static bool On(string name)
	{
		bool v;
		if (Cache.TryGetValue(name, out v)) return v;
		v = Environment.GetEnvironmentVariable(name) == "1";
		Cache[name] = v;
		return v;
	}
}

/// <summary>GONGSHIT —— 一条公式：项（属性下标）、附加数值、球序、公式类。</summary>
internal sealed class W1F
{
	public int[] Items = new int[0];
	public int Number;
	public int Sort;      // m_nSort：0 = 落球序(L)，1 = 升球序(D，即大小序)
	public int Type;      // m_nType：公式类下标
}

/// <summary>m_anXy1Second 的子集 + JudgeXy1DuiCuoModeItemsValid 的期数汇总。</summary>
internal sealed class W1P
{
	public int Dir = 6;          // [1] 计算方向
	public int Sort;             // [0] 球序 0=落球序(L) 1=升球序(D)
	public int Type;             // [3] 公式类
	public int Pos;              // [10] 基准期下标

	public int Level = 22;       // [2] 公式级别 0..22
	public int[] Thr = new int[13];   // Thr[1..12] ↔ [41..52]
	public bool Cuo0;            // [21] 一级连错
	public bool[] Cuo = new bool[23]; // [22..32] 二级..十二级连错（只影响条件文本）
	public bool NoLianZhong;     // [18] 无连中判断
	public int Terms = 3;        // [6]+1 公式项数
	public bool UseNumber;       // [7] 取数值项（附加数值枚举 1..模-1）
	public int Number;           // [15] 固定附加数值
	public int MaxValid;         // [34]/[20] 只需要 N 条公式
	public bool ExcludeSame;     // [4] 排除相同公式
	public int NoSameTerms;      // [5] 排除相同 N 期
	public int ShowMode;         // [8] 0..3 公式显示模式，4 = 不显示
	public bool ShowMaCi;        // [17] 显码次
	public bool ShowPercent;     // [9] 显示百分比
	public bool ShowWager;       // [11] 显示本期/下期开奖
	public bool HistoryMode;     // [11] 分析历史
	public int History;          // [12] 历史分析期数
	public bool SaveFormula;     // [16] 保存公式到临时库
	public bool SaveZy;          // [14] 专用格式(.xyk)
	/// <summary>[19] 强制使用参数。未勾选时源码会按公式类自动排除冗余属性（nAutoPaichu）。</summary>
	public bool ForceCanshu;
	public int Left;             // [53] 区域左界
	public int Right;            // [33] 区域右界
	public int TermTotal;        // JudgeXy1DuiCuoModeItemsValid 的返回值

	/// <summary>JudgeXy1DuiCuoModeItemsValid（19767）—— 各级阈值的和。</summary>
	public void Finish()
	{
		int r = Thr[1];
		if (Level < 5)
		{
			// 一级：只有一级阈值
		}
		else if (Level < 16)
		{
			r += Thr[2];
			for (int lv = 6; lv <= Level; lv++) r += Thr[lv - 3];
		}
		else
		{
			r += (Level == 18 || Level == 19) ? Thr[4] : Thr[3];
		}
		TermTotal = r;
	}

	/// <summary>anJieDuan[0..12] 分段（CalXy1DataNew 35830 起同一段代码）。</summary>
	/// <remarks>
	/// 结果只跟 pos 有关（TermTotal/Thr/Level 在 W1P 建好后就不变），而 Judge 是「每条候选调一次」，
	/// 一次查询 19 万条候选原来就 new 19 万个 int[13]。这里按 pos 缓存一份，内容完全相同。
	/// </remarks>
	public int[] Segments(int pos)
	{
		if (_segPos == pos && _segCache != null) return _segCache;
		int[] d = new int[13];
		d[0] = pos - TermTotal;
		if (Level > 19)
		{
			d[1] = d[0] + Thr[1];
			d[2] = d[1] + Thr[3];
		}
		else if (Level > 17)
		{
			d[1] = d[0] + Thr[1];
			d[2] = d[1] + Thr[4];
		}
		else if (Level > 15)
		{
			d[1] = d[0] + Thr[1];
			d[2] = d[1] + Thr[3];
		}
		else
		{
			for (int c = 0; c < 12; c++) d[c + 1] = d[c] + Thr[c + 1];
		}
		_segPos = pos;
		_segCache = d;
		return d;
	}

	// Segments 的单槽缓存（Judge 在一条候选里只用一个 pos，切换 pos 时重建即可）
	private int _segPos = int.MinValue;
	private int[] _segCache;

	/// <summary>从 XyFuncContext 取参数（默认值 + 参数A原文里的关键字覆盖）。</summary>
	public static W1P Parse(XyFuncContext ctx, int cls)
	{
		W1P p = new W1P();
		p.Dir = ctx.Dir;
		if (p.Dir < 0) p.Dir = 0;
		if (p.Dir > 8) p.Dir = 8;
		p.Sort = ctx.SizeOrder ? 1 : 0;
		p.Type = cls;
		p.Pos = ctx.EndIndex;

		string text = (ctx.ParamAText == null ? "" : ctx.ParamAText).Trim();
		bool any = ctx.ParamA > 0 || ctx.ParamB > 0 || text.Length > 0;

		// 源码 CalXy1DataNew: nJibie = m_anXy1Second[2]（窗口设置表下标 2），
		// 不是步骤参数B。设置表里没有才退回参数B（并保持可追溯）。
		p.Level = 22;
		if (ctx.Setting != null && ctx.Setting.Length > 2)
			p.Level = Clamp((int)ctx.Setting[2], 0, 22);
		else if (any)
			p.Level = Clamp(ctx.ParamB, 0, 22);
		// 阈值 = 第 N 级期数，源码存在设置表 [41 + N - 1]
		int thr = 1;
		bool thrFromSetting = false;
		if (ctx.Setting != null && ctx.Setting.Length >= 53)
		{
			for (int i = 1; i <= 12; i++)
			{
				int v = (int)ctx.Setting[41 + i - 1];
				if (v > 0) { p.Thr[i] = v; thrFromSetting = true; }
				else p.Thr[i] = 0;
			}
			if (thrFromSetting) thr = p.Thr[1] > 0 ? p.Thr[1] : 1;
		}
		if (!thrFromSetting)
		{
			thr = ctx.ParamA > 0 ? ctx.ParamA : 1;
			for (int i = 1; i <= 12; i++) p.Thr[i] = thr;
		}
		p.Left = ctx.Left < 0 ? 0 : ctx.Left;
		p.Right = ctx.Right < 0 ? 0 : ctx.Right;
		p.History = ctx.Terms > 0 ? ctx.Terms : 1;
		p.HistoryMode = false;

		ParseTokens(text, p);
		p.Finish();
		return p;
	}

	private static int Clamp(int v, int lo, int hi)
	{
		if (v < lo) return lo;
		if (v > hi) return hi;
		return v;
	}

	/// <summary>参数A原文关键字：级别/阈值/项数/常数/取数值项/只要/排除/显示/显码次/显百分比/显期/连错/无连中/历史/保存公式/专用格式/文件。</summary>
	public static void ParseTokens(string text, W1P p)
	{
		if (string.IsNullOrEmpty(text)) return;
		string[] parts = text.Split(new char[] { ';', '；', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < parts.Length; i++)
		{
			string s = parts[i].Trim();
			if (s.Length == 0) continue;
			int eq = s.IndexOf('=');
			string key = eq > 0 ? s.Substring(0, eq).Trim() : s;
			string val = eq > 0 ? s.Substring(eq + 1).Trim() : "";
			switch (key)
			{
				case "级别": p.Level = Clamp(ToInt(val, p.Level), 0, 22); break;
				case "阈值":
				{
					int[] arr = SplitInts(val);
					for (int k = 0; k < arr.Length && k < 12; k++) p.Thr[k + 1] = arr[k];
					if (arr.Length == 1) for (int k = 1; k <= 12; k++) p.Thr[k] = arr[0];
					break;
				}
				case "项数": p.Terms = Clamp(ToInt(val, p.Terms), 1, 36); break;
				case "常数": p.Number = ToInt(val, p.Number); break;
				case "取数值项": p.UseNumber = true; break;
				case "只要": p.MaxValid = Math.Max(0, ToInt(val, 0)); break;
				case "排除": p.ExcludeSame = true; p.NoSameTerms = Math.Max(1, ToInt(val, 1)); break;
				case "显示": p.ShowMode = Clamp(ToInt(val, 0), 0, 5); break;   // COMBO5：0..5（5=只分析不显示）
				case "显码次": p.ShowMaCi = true; break;
				case "显百分比": p.ShowPercent = true; break;
				case "显期": p.ShowWager = true; break;
				case "历史": p.HistoryMode = true; p.History = Math.Max(2, ToInt(val, 2)); break;
				case "保存公式": p.SaveFormula = true; break;
				case "专用格式": p.SaveZy = true; break;
				case "无连中": p.NoLianZhong = true; break;
				case "强制参数": p.ForceCanshu = true; break;
				case "阶段":
					// 界面「阶段：连准/连错」——只影响一级段的连对/连错方向
					p.Cuo0 = (val == "连错" || val == "错");
					break;
				case "阶段期数": p.Thr[1] = Clamp(ToInt(val, p.Thr[1]), 0, 100); break;
				case "连错":
				{
					if (val.Length == 0)
					{
						p.Cuo0 = true;
						for (int lv = 5; lv <= 15; lv++) p.Cuo[lv] = true;
					}
					else
					{
						int[] arr = SplitInts(val);
						for (int k = 0; k < arr.Length; k++)
						{
							int lv = arr[k];
							if (lv == 0) p.Cuo0 = true;
							else if (lv >= 5 && lv <= 15) p.Cuo[lv] = true;
						}
					}
					break;
				}
				default: break;
			}
		}
	}

	private static int[] SplitInts(string s)
	{
		List<int> list = new List<int>();
		if (!string.IsNullOrEmpty(s))
		{
			string[] a = s.Split(new char[] { ',', '，', ' ', '/', '、' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < a.Length; i++)
			{
				int v;
				if (int.TryParse(a[i].Trim(), out v)) list.Add(v);
			}
		}
		return list.ToArray();
	}

	private static int ToInt(string s, int def)
	{
		int v;
		return int.TryParse((s == null ? "" : s).Trim(), out v) ? v : def;
	}

	private static readonly string[] NumCn =
	{
		"", "一", "二", "三", "四", "五", "六", "七", "八", "九", "十",
		"十一", "十二", "十三", "十四", "十五", "十六", "十七", "十八", "十九", "二十",
		"二十一", "二十二", "二十三", "二十四", "二十五", "二十六", "二十七", "二十八", "二十九", "三十",
		"三十一", "三十二", "三十三", "三十四", "三十五", "三十六"
	};

	/// <summary>QingqiuXy1ShezhiText（32279，nFanganXiangguan = 0 部分）。</summary>
	public string CondText(XyFuncContext ctx, string className, int mod)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append(W1Kit.DirName(Dir)).Append("方向,");
		sb.Append("按平码").Append(Sort == 0 ? "落球序" : "升球序").Append("排序,");
		// GetXy1ClassNameText 自身以「级/期」结尾，源码这里不再补逗号
		sb.Append(ClassNameText());
		sb.Append(Terms >= 1 && Terms < NumCn.Length ? NumCn[Terms] : Terms.ToString()).Append("项");
		// 源码：类名（本身已带「类」字）+ "公式 [模NN]"
		sb.Append(className).Append("公式");
		sb.Append(" [模").Append(mod.ToString("00")).Append("]");
		if (UseNumber) sb.Append("(有附加数值) ");
		else sb.Append("(无附加数值,默认").Append((Number % (mod <= 0 ? 49 : mod)).ToString("00")).Append(") ");
		// 期数口径（用户 2026-12-10 统一口径）：这一行必须写清「基准期 / 目标期」两期。
		// 源码 32361-32364 在方案模式下也只写 GetFmNianQiText([10]) 一期，这里按统一口径补全两期，
		// 免得用户在结果里分不清「用的是哪一期数据 / 算的是哪一期」。
		// 基准期 = Pos（已开出，只用一个）；目标期 = Pos + 1（要预测的那期）。
		if (ctx != null && ctx.Rows != null && Pos >= 0 && Pos < ctx.Rows.Count)
		{
			XyVerify.Row r = ctx.Rows[Pos];
			sb.Append(",基准").Append(r.Year).Append("年").Append(r.Period.ToString("000")).Append("期");
			sb.Append("(已开出),目标").Append(XyFal.TargetQi(ctx.Rows, Pos));
		}
		return sb.ToString();
	}

	/// <summary>GetXy1ClassNameText（22956）。</summary>
	public string ClassNameText()
	{
		string[] names =
		{
			"一级公式", "X期内命中Y期", "X期内不命中Y期", "X期内只命中Y期", "X期内只命中Y-Z期",
			"二级公式", "三级公式", "四级公式", "五级公式", "六级公式", "七级公式",
			"八级公式", "九级公式", "十级公式", "十一级公式", "十二级公式",
			"X期内只命中Y期再连对Z期", "X期内只命中Y期再连错Z期",
			"X期内只命中Y-Z期再连对M期", "X期内只命中Y-Z期再连错M期",
			"X期最大连中Y期再连对Z期", "X期最大连错Y期再连错Z期",
			"未筛选的顺序全公式集"
		};
		int lv = Level;
		if (lv < 0 || lv >= names.Length) lv = 22;
		StringBuilder sb = new StringBuilder();
		sb.Append(names[lv]).Append(',');
		if (lv < 5)
		{
			switch (lv)
			{
				case 0:
					sb.Append(Cuo0 ? "连错" : "连对").Append(Thr[1]).Append("期的");
					break;
				case 1:
					sb.Append(Thr[1]).Append("期内命中").Append(Thr[2]).Append("期的");
					break;
				case 2:
					sb.Append(Thr[1]).Append("期内不命中").Append(Thr[2]).Append("期的");
					break;
				case 3:
					sb.Append(Thr[1]).Append("期内只命中").Append(Thr[2]).Append("期的");
					break;
				case 4:
					sb.Append(Thr[1]).Append("期内命中").Append(Thr[2]).Append("期至").Append(Thr[3]).Append("期的");
					break;
			}
		}
		else if (lv < 16)
		{
			sb.Append(Cuo0 ? "连错" : "连准").Append(Thr[1]).Append("期");
			for (int nCol = 5; nCol <= lv; nCol++)
			{
				bool cuo = Cuo[nCol];
				sb.Append(cuo ? "后连错" : "后连准").Append(Thr[nCol - 3]).Append("期");
			}
			sb.Append("的");
		}
		else
		{
			switch (lv)
			{
				case 16:
					sb.Append(Thr[1]).Append("期内只命中").Append(Thr[2]).Append("期再连对").Append(Thr[3]).Append("期的");
					break;
				case 17:
					sb.Append(Thr[1]).Append("期内只命中").Append(Thr[2]).Append("期再连错").Append(Thr[3]).Append("期的");
					break;
				case 18:
					sb.Append(Thr[1]).Append("期内命中").Append(Thr[2]).Append("到").Append(Thr[3]).Append("期再连对").Append(Thr[4]).Append("期的");
					break;
				case 19:
					sb.Append(Thr[1]).Append("期内命中").Append(Thr[2]).Append("到").Append(Thr[3]).Append("期再连错").Append(Thr[4]).Append("期的");
					break;
				case 20:
					sb.Append(Thr[1]).Append("期最大连中").Append(Thr[2]).Append("期再连对").Append(Thr[3]).Append("期的");
					break;
				case 21:
					sb.Append(Thr[1]).Append("期最大连错").Append(Thr[2]).Append("期再连错").Append(Thr[3]).Append("期的");
					break;
				// 22 = 未筛选的顺序全公式集：不加「X期…」阶段文案（原来会误落到 default 变成 20/21 的说明）
				default:
					break;
			}
		}
		if (NoLianZhong && ((lv >= 3 && lv <= 4) || (lv >= 16 && lv <= 19))) sb.Append("无连中");
		return sb.ToString();
	}
}

/// <summary>本次运行的数据集：开奖 + 属性缓存 + 候选公式 + 参数。</summary>
internal sealed class W1D
{
	public XyFuncContext Ctx;
	public List<XyVerify.Row> Rows = new List<XyVerify.Row>();
	public List<W1F> Gongshi = new List<W1F>();      // 输入框里的公式
	public W1P P = new W1P();
	public int ClassIdx;
	public int Mod;
	public string ClassName = "";
	public string Note = "";
	public int Pos;

	private int[][] _d;
	private int[][] _l;

	public static W1D Build(XyFuncContext ctx, bool needFormulas)
	{
		W1D d = new W1D();
		d.Ctx = ctx;
		d.Rows = ctx.Rows == null ? new List<XyVerify.Row>() : ctx.Rows;
		int cls = ctx.ClassIdx;
		if (cls < 0 || cls >= XyClassValue.Count) cls = 0;
		d.ClassIdx = cls;
		d.Mod = XyClassValue.ModOf(cls);
		if (d.Mod <= 0) d.Mod = 49;
		d.ClassName = XyClassValue.NameOf(cls);
		d.Pos = Math.Max(0, Math.Min(ctx.EndIndex, Math.Max(0, d.Rows.Count - 1)));
		d.P = W1P.Parse(ctx, cls);
		d.P.Type = cls;
		d.P.Pos = d.Pos;
		d.P.Left = Math.Max(0, d.P.Left);
		d.P.Right = Math.Max(0, d.P.Right);
		d._d = new int[d.Rows.Count][];
		d._l = new int[d.Rows.Count][];
		if (needFormulas) d.LoadInput();
		return d;
	}

	private void LoadInput()
	{
		string text = Ctx.Input == null ? "" : Ctx.Input;
		int bad;
		List<FormulaParser.Formula> list = FormulaParser.Parse(text, out bad);
		if (list.Count == 0) return;
		for (int i = 0; i < list.Count; i++)
		{
			FormulaParser.Formula src = list[i];
			W1F f = new W1F();
			f.Items = src.Terms;
			f.Number = src.Const;
			f.Sort = src.SizeOrder ? 1 : 0;
			int type = string.IsNullOrEmpty(src.Tag) ? ClassIdx : XyClassValue.IndexOf(src.Tag);
			f.Type = type < 0 ? ClassIdx : type;
			Gongshi.Add(f);
		}
		Note = "输入公式 " + Gongshi.Count + " 条" + (bad > 0 ? "（跳过 " + bad + " 行）" : "");
	}

	/// <summary>一期的 81 个属性值；sort 0 = 落球序(L)，1 = 升球序(D，大小序)。</summary>
	public int[] Attrs(int row, int sort)
	{
		if (row < 0 || row >= Rows.Count) return new int[MxyEngine.Count];
		if (Rows[row].Balls == null || Rows[row].Balls.Length < 7) return new int[MxyEngine.Count];
		int[][] cache = sort == 1 ? _d : _l;
		if (cache[row] == null)
		{
			XyVerify.Row r = Rows[row];
			int prevTotal = 0;
			if (row > 0 && Rows[row - 1].Balls != null)
			{
				string sq = Environment.GetEnvironmentVariable("QFAPP_SHANGQI");
				int[] pb = Rows[row - 1].Balls;
				// 原版 BaseData.cpp:17760 —— 「上期数」就是 tx40data.m_nTimes（该行的期号），不是上一期的和值。
				if (sq == "6") { for (int k = 0; k < 6 && k < pb.Length; k++) prevTotal += pb[k]; }
				else if (sq == "7") { for (int k = 0; k < 7 && k < pb.Length; k++) prevTotal += pb[k]; }
				else if (sq == "sp") { prevTotal = pb.Length > 6 ? pb[6] : 0; }
				else if (sq == "period") { prevTotal = Rows[row - 1].Period; }
				else if (sq == "all") { for (int k = 0; k < 6 && k < pb.Length; k++) prevTotal += pb[k]; prevTotal = prevTotal * 10 + (pb.Length > 6 ? pb[6] : 0); }
				else { prevTotal = r.Period; }
			}
			// 开奖年/月/日来自数据里的日期；月日以前被硬编码成 1/1，「开奖月/开奖日」类属性会算错
			int prevPeriod = row > 0 ? Rows[row - 1].Period : 0;
			int mdMonth, mdDay;
			XyVerify.ResolveMonthDay(r, out mdMonth, out mdDay);
			cache[row] = MxyEngine.Attributes(r.Balls, sort == 1, r.Period, prevTotal, r.Year,
				mdMonth, mdDay, prevPeriod);
		}
		return cache[row];
	}

	/// <summary>
	/// 属性缓存的行数组（sort 0 = 落球序，1 = 升球序）。行内元素可能还是 null（这一期还没算过），
	/// 这时用 <see cref="Attrs"/> 补算一次即可。给 RunAtLeast 这种热循环省掉每期一次方法调用。
	/// </summary>
	public int[][] AttrRows(int sort)
	{
		return sort == 1 ? _d : _l;
	}

	/// <summary>公式在第 row 期的结果值（逍遥/区域 = Σ%模；球模 = Σ%49 后再取该类属性值）。</summary>
	public int Value(W1F f, int row, int mode)
	{
		int mod = XyClassValue.ModOf(f.Type);
		if (mod <= 0) mod = Mod;
		int[] attrs = Attrs(row, f.Sort);
		int s = f.Number;
		for (int i = 0; i < f.Items.Length; i++)
		{
			int item = f.Items[i];
			if (item >= 0 && item < attrs.Length) s += attrs[item];
		}
		if (mode == W1Run.M49)
		{
			int no = s % 49;
			if (no <= 0) no += 49;
			int v = XyClassValue.Of(f.Type, no, Rows[row].Year);
			return v > 0 ? v : no;
		}
		int r = s % mod;
		if (r < 0) r += mod;
		return r == 0 ? mod : r;
	}

	/// <summary>第 row 期结果与第 row+1 期开奖的对错（对应源码 nHedui）。</summary>
	public bool Hit(W1F f, int row, int value, int mode)
	{
		if (row + 1 >= Rows.Count) return false;
		int cls = f.Type;
		// 快路径：非区域方式就是「本期开出的某个属性值 == 结果值」，
		// 而「本期开出过哪些值」只跟类/行/方向范围有关、与候选公式无关，按行缓存成位图（见 HitMasks）。
		// 位图里每个 bit 就是原循环里 actual == value 的那一次比较，集合完全相同。
		if (mode != W1Run.DAI && cls == P.Type && value >= 0 && value < 63)
		{
			long[] masks = HitMasks(cls);
			return ((masks[row] >> value) & 1L) != 0;
		}
		int mod = XyClassValue.ModOf(cls);
		if (mod <= 0) mod = Mod;
		XyVerify.Row nxt = Rows[row + 1];
		for (int dir = DirMin; dir <= DirMax; dir++)
		{
			if (nxt.Balls == null || dir < 0 || dir > 6) continue;
			int actual = XyClassValue.Of(cls, nxt.Balls[dir], nxt.Year);
			if (actual <= 0) actual = nxt.Balls[dir];
			if (mode == W1Run.DAI)
			{
				// 区域方式：基点 = 算术结果 % 模（0 补成模），区域 = [基点-左界 … 基点+右界] 环状回绕
				if (InRegion(actual, value, P.Left, P.Right, mod)) return true;
			}
			else if (actual == value) return true;
		}
		return false;
	}

	// ---- 「本期开出的属性值」位图缓存（见 Hit 的注释）----
	private long[] _hitMasks;
	private int _hitMaskCls = int.MinValue;
	private int _hitMaskDir = int.MinValue;

	/// <summary>
	/// 按行缓存「第 row+1 期在 DirMin..DirMax 各方向开出的号码，在本类下取到的属性值」位图：
	/// bit v = 这个值出现过（long 够放 0..62，属性模最大 49）。
	/// 一张表 = 行数 × 7 次取值，一条候选公式命中判断从 7 次查表降到 1 次位测试；
	/// 取值口径与内联展开的逐方向比较一字不差（含 actual&lt;=0 回退成原号码的那条）。
	/// </summary>
	internal long[] HitMasks(int cls)
	{
		int dirLo = DirMin, dirHi = DirMax;
		if (_hitMasks != null && _hitMaskCls == cls && _hitMaskDir == (dirLo * 16 + dirHi)) return _hitMasks;
		long[] m = new long[Rows.Count];
		for (int row = 0; row + 1 < Rows.Count; row++)
		{
			XyVerify.Row nxt = Rows[row + 1];
			if (nxt.Balls == null) continue;
			long bits = 0;
			for (int dir = dirLo; dir <= dirHi; dir++)
			{
				if (dir < 0 || dir > 6) continue;
				int actual = XyClassValue.Of(cls, nxt.Balls[dir], nxt.Year);
				if (actual <= 0) actual = nxt.Balls[dir];
				if (actual >= 0 && actual < 63) bits |= 1L << actual;
			}
			m[row] = bits;
		}
		_hitMasks = m;
		_hitMaskCls = cls;
		_hitMaskDir = dirLo * 16 + dirHi;
		return m;
	}

	/// <summary>区域方式的基点：算术结果 % 模，结果为 0 补成模数（同默认方式）。</summary>
	public static int RegionBase(int value, int mod)
	{
		if (mod < 1) mod = 1;
		int b = value % mod;
		if (b < 0) b += mod;
		return b == 0 ? mod : b;
	}

	/// <summary>区域：基点-左界 … 基点+右界，按模数环状回绕；宽度 = 左界+1+右界。</summary>
	public static int[] RegionValues(int basePoint, int left, int right, int mod)
	{
		if (mod < 1) return new int[0];
		if (left < 0) left = 0;
		if (right < 0) right = 0;
		int width = left + 1 + right;
		if (width > mod) width = mod;   // 绕满一圈后再出现的是重复值，只算一次
		int[] a = new int[width];
		int start = RegionBase(basePoint, mod) - left;
		for (int i = 0; i < width; i++) a[i] = RegionBase(start + i, mod);
		return a;
	}

	/// <summary>区域命中：本期开出的属性值 actual 是否落在环状区域内。</summary>
	public static bool InRegion(int actual, int basePoint, int left, int right, int mod)
	{
		if (mod < 1 || actual < 1 || actual > mod) return false;
		if (left < 0) left = 0;
		if (right < 0) right = 0;
		int width = left + 1 + right;
		if (width >= mod) return true;          // 区域绕满一圈，全部命中
		int d = (actual - (RegionBase(basePoint, mod) - left)) % mod;
		if (d < 0) d += mod;
		return d < width;
	}

	/// <summary>区域计数：区域内每个属性值各 +1（每个值只加一次，不因回绕重复计）。</summary>
	public static void AddRegion(int[] cnt, int basePoint, int left, int right, int mod)
	{
		if (cnt == null || mod < 1) return;
		int[] a = RegionValues(basePoint, left, right, mod);
		for (int i = 0; i < a.Length; i++)
		{
			int v = a[i];
			if (v > 0 && v < cnt.Length) cnt[v]++;
		}
	}

	/// <summary>方向范围：FenjieJishuanFangxiang（0..6 单个，7 平码全，8 全部）。</summary>
	public int DirMin
	{
		get
		{
			int dir = P.Dir;
			if (dir >= 0 && dir <= 6) return dir;
			return 0;
		}
	}

	public int DirMax
	{
		get
		{
			int dir = P.Dir;
			if (dir >= 0 && dir <= 6) return dir;
			if (dir == 7) return 5;
			return 6;
		}
	}

	/// <summary>第 row 期某方向球的号码（sort 1 = 升球序/大小序，0 = 落球序）。</summary>
	public int Ball(int row, int sort, int idx)
	{
		if (row < 0 || row >= Rows.Count) return 0;
		int[] b = Rows[row].Balls;
		if (b == null) return 0;
		if (idx < 0 || idx > 6) return 0;
		if (sort == 1 && idx < 6)
		{
			int[] flat = new int[6];
			Array.Copy(b, flat, 6);
			Array.Sort(flat);
			return flat[idx];
		}
		return b[idx];
	}

	/// <summary>GetFmNianQiText（8900）：基准期之后那一期的"YYYY年NNN期"。</summary>
	public string NianQi(int pos)
	{
		return W1Kit.QiText(Rows, pos + 1);
	}

	public string QiTextAt(int row)
	{
		return W1Kit.QiText(Rows, row);
	}
}

/// <summary>杂项库（ZaXiangV.dat）：一行 = 一组号码，m_nfield[1..49]。</summary>
internal sealed class W1Zx
{
	public const int XiazhuSize = 55 * 4;   // sizeof(XIAZHU)：long m_nfield[55]

	public static string FilePath
	{
		get { return Path.Combine(W1Kit.DataRoot, "ZaXiangV.dat"); }
	}

	public static List<int[]> Load()
	{
		List<int[]> list = new List<int[]>();
		try
		{
			if (!File.Exists(FilePath)) return list;
			byte[] all = File.ReadAllBytes(FilePath);
			if (all.Length < 80) return list;
			if (all[0] != 'Z' || all[1] != 'a' || all[2] != 'X' || all[3] != 'i') return list;
			int count = BitConverter.ToInt32(all, 8);
			if (count <= 0 || count >= 10000) return list;
			if (all.Length < 80 + count * XiazhuSize) return list;
			for (int i = 0; i < count; i++)
			{
				int[] fields = new int[55];
				int start = 80 + i * XiazhuSize;
				for (int k = 0; k < 55; k++) fields[k] = BitConverter.ToInt32(all, start + k * 4);
				list.Add(fields);
			}
		}
		catch (Exception)
		{
			list.Clear();
		}
		return list;
	}

	public static bool Save(List<int[]> items)
	{
		try
		{
			if (items == null || items.Count == 0) return false;
			string dir = W1Kit.DataRoot;
			if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
			byte[] buf = new byte[80 + items.Count * XiazhuSize];
			buf[0] = (byte)'Z';
			buf[1] = (byte)'a';
			buf[2] = (byte)'X';
			buf[3] = (byte)'i';
			Array.Copy(BitConverter.GetBytes(0), 0, buf, 4, 4);
			Array.Copy(BitConverter.GetBytes(items.Count), 0, buf, 8, 4);
			for (int i = 0; i < items.Count; i++)
			{
				int start = 80 + i * XiazhuSize;
				for (int k = 0; k < 55; k++)
				{
					int v = k < items[i].Length ? items[i][k] : 0;
					Array.Copy(BitConverter.GetBytes(v), 0, buf, start + k * 4, 4);
				}
			}
			File.WriteAllBytes(FilePath, buf);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}
}

/// <summary>路径、名称、期次、统计文本、临时公式库等公共件。</summary>
internal static class W1Kit
{
	/// <summary>
	/// 数据根目录 = <see cref="XyDirs.Root"/>（Documents\XY）。
	///
	/// 这里原来是 %LOCALAPPDATA%\QFApp\XY，和 XyDirs.Root（Documents\XY）是**两套 XY 根**：
	/// 级别挑选 / 清临时库 / ZaXiangV.dat 读一个「临时公式库」，其它窗口的「临时公式库」写另一个，
	/// 「查询(保存公式) → 级别挑选」就会静默取空（报「临时公式库[...]里没有公式文件」）。
	/// 现在统一走 XyDirs.Root；桌面版/测试台照旧用 XyDirs.RootOverride 指到工作目录，
	/// 老的 QFAPP_XY_DIR 环境变量仍保留为覆盖手段。
	/// </summary>
	public static string DataRoot
	{
		get
		{
			string over = Environment.GetEnvironmentVariable("QFAPP_XY_DIR");
			if (!string.IsNullOrEmpty(over)) return over;
			return XyDirs.Root;
		}
	}

	public static string TempDir
	{
		get { return Path.Combine(DataRoot, "临时公式"); }
	}

	public static string DirName(int dir)
	{
		string[] cn = { "平码一", "平码二", "平码三", "平码四", "平码五", "平码六" };
		if (dir >= 0 && dir <= 5) return cn[dir];
		if (dir == 6) return "特别号";
		if (dir == 7) return "纯平码";
		return "平特码";
	}

	/// <summary>
	/// GetFmNianQiText（BaseData.cpp 8900）：参数是「基准行」，返回的是它**下一行**的年期文本。
	/// 源码的开奖数组 m_Tx50DataDA1 在 [g_nTxRecordTotal] 放了一条「下一期占位行」
	/// （BaseData.cpp 514-533：日期 +2 天、期号 +1），所以基准行 = 最后一期时，这里返回的是目标期；
	/// 本版 Rows 只有已开出的行，用 [Count] 表示那条占位行（不再像以前那样夹回最后一期，
	/// 否则「查询期 344 / 块头 343」差一期）。
	/// </summary>
	public static string QiText(List<XyVerify.Row> rows, int row)
	{
		if (rows == null || rows.Count == 0) return "";
		if (row < 0) row = 0;
		if (row == rows.Count) return NextQiText(rows[rows.Count - 1]);
		if (row > rows.Count) row = rows.Count - 1;
		return rows[row].Year + "年" + rows[row].Period.ToString("000") + "期";
	}

	/// <summary>当前块的目标期文本（基准+1）；保存公式的文件名必须用它，不能用块序号/下标。</summary>
	public static string TargetQiText(W1D d)
	{
		if (d == null) return "";
		return QiText(d.Rows, d.P.Pos + 1);
	}

	/// <summary>占位行的年期：最后一期 +1（跨年时年份 +1、期号回 001）。</summary>
	private static string NextQiText(XyVerify.Row last)
	{
		int year = last == null ? DateTime.Now.Year : last.Year;
		int period = (last == null ? 0 : last.Period) + 1;
		if (period > 999)
		{
			period = 1;
			year++;
		}
		return year + "年" + period.ToString("000") + "期";
	}

	/// <summary>GetWagerText（7007）的本版写法：YYYY年MM月DD日第NNN期: + 6 平码 + T特码。</summary>
	public static string WagerText(W1D d, int row, int sort)
	{
		if (row < 0 || row >= d.Rows.Count) return "";
		XyVerify.Row r = d.Rows[row];
		if (r.Balls == null || r.Balls.Length < 7) return "";
		bool any = false;
		for (int i = 0; i < 7; i++) if (r.Balls[i] >= 1) { any = true; break; }
		if (!any) return "";   // 还没有开奖的占位行不显示
		StringBuilder sb = new StringBuilder();
		// 源码 GetWagerText 7022：ctime1.Format("%Y年%m月%d日") + "第%03d期"
		sb.Append(r.Year).Append('年')
		  .Append((r.Month < 1 || r.Month > 12 ? 1 : r.Month).ToString("00")).Append('月')
		  .Append((r.Day < 1 || r.Day > 31 ? 1 : r.Day).ToString("00")).Append('日')
		  .Append("第").Append(r.Period.ToString("000")).Append("期:");
		for (int i = 0; i < 6; i++) sb.Append(d.Ball(row, sort, i).ToString("00")).Append('-');
		sb.Append('T').Append(r.Balls[6].ToString("00"));
		return sb.ToString();
	}

	/// <summary>公式类取值名（m_NameSxValueDA1Xy[类的起始 + 值 - 1]）。</summary>
	public static string ValueName(int cls, int value, int year)
	{
		if (value <= 0) return "—";
		// 尾数/合尾这类值名是「1尾…9尾,0尾」，不能退化成 01/02
		switch (cls)
		{
			case 1: return value == 10 ? "0合尾" : value + "合尾";
			case 4: return value == 10 ? "0尾" : value + "尾";
			case 5: return value + "段";
			case 8: return value == 5 ? "0头" : value + "头";
			case 20: return value.ToString("00") + "合";
		}
		for (int n = 1; n <= 49; n++)
		{
			if (XyClassValue.Of(cls, n, year) == value) return XyClassValue.Describe(cls, n, year);
		}
		return value.ToString("00");
	}

	/// <summary>
	/// 方案执行时由 .fan 的 1024 字节「查询参数表」指定的参数下标（null = 方案里没有这张表）。
	/// 注意：它只是**兜底**那一档 —— 池的实际来源见 ParamCsx.ResolvePlan：
	/// 默认选择.csx → 方案引用的 csx → 这张表 → 界面池。
	/// </summary>
	public static int[] CanshuOverride;

	/// <summary>
	/// 最近一次 PoolFormulas 真正拿来组合的有效参数个数（AutoExclude 之后）和来源。
	/// 原来诊断日志打的是 ParamPool.Selected.Count —— 那是界面默认池，恒为 48，
	/// 跟「这次用没用方案表」「AutoExclude 掉了几个」都无关，看不出真正用了几个参数。
	/// </summary>
	public static int LastActCount;
	public static string LastPoolSource = "";

	/// <summary>最近一次 PoolFormulas 枚举的「数值项常数」档数（逍遥/区域 = 该类模-1；球模 = 48）。</summary>
	public static int LastConstCount;

	/// <summary>
	/// 源码 CalXy1DataNew 35969-36036 的 nAutoPaichu：未勾「强制使用参数」时，
	/// 按公式类把与本号码属性重复的参数列清零，再统计有效参数（nMinChaXunShuXing）。
	/// 列区间（与 MxyEngine.Names 下标一一对应：12..20 合尾、21..29 尾数、30..36 生肖）：
	///   1 → 清 21..29；2 → 清 30..36；3 → 清 21..36；4 → 清 12..20 与 30..36
	/// </summary>
	private static void AutoExclude(List<int> act, int cls)
	{
		int mode = 0;
		if (cls < 25)
		{
			switch (cls)
			{
				case 1: case 4: case 8: case 9: case 21:
					mode = 1;
					break;
				case 2: case 3: case 7: case 10: case 17: case 18: case 19: case 23:
					mode = 2;
					break;
				case 11: case 12: case 13: case 14: case 15: case 16: case 22:
					mode = 3;
					break;
				case 20:
					mode = 4;
					break;
			}
		}
		else
		{
			switch (XyClassValue.ModOf(cls))
			{
				case 5: case 10:
					mode = 1;
					break;
				case 3: case 4: case 6: case 12:
					mode = 2;
					break;
				case 2:
					mode = 3;
					break;
			}
		}
		if (mode == 0) return;
		for (int i = act.Count - 1; i >= 0; i--)
		{
			int id = act[i];
			bool cut;
			if (mode == 1) cut = id >= 21 && id <= 29;
			else if (mode == 2) cut = id >= 30 && id <= 36;
			else if (mode == 3) cut = id >= 21 && id <= 36;
			else cut = (id >= 12 && id <= 20) || (id >= 30 && id <= 36);
			if (cut) act.RemoveAt(i);
		}
	}

	/// <summary>候选公式：输入框里的公式，否则按参数池的项数组合枚举（同 CalXy1DataNew 的组合生成）。</summary>
	public static IEnumerable<W1F> Formulas(W1D d, int mode)
	{
		// 直接返回（不再套一层 yield 迭代器）：每条候选少一次状态机 MoveNext
		if (d.Gongshi.Count > 0) return d.Gongshi;
		return PoolFormulas(d, mode);
	}

	/// <summary>
	/// CalXy1DataNew 36102 的组合枚举（含取数值项时的常数循环）。顺序与原版一致。
	///
	/// mode 决定两件事（规格：球模49 CalXy1DataM49）：
	///   · 自动排除只属于逍遥（mode==0）：球模按「勾选元素全部参与组合」，nAutoPaichu 不执行；
	///   · 数值项常数范围：逍遥/区域 = 该类模数-1；球模固定按 49 模，即 1..48。
	/// </summary>
	public static IEnumerable<W1F> PoolFormulas(W1D d, int mode)
	{
		List<int> act = new List<int>();
		// 参数池来源（三端同一套优先级，见 ParamCsx）：
		//   ① XY\参数选择\默认选择.csx —— 逍遥现场勾选文件（最高）；
		//   ② 方案里显式指定/引用的 .csx；
		//   ③ .fan 里的「1024 字节查询参数表」（选择公式查询参数 动作码 0）—— 仅兜底。
		// 原来这里只看 ParamPool.Selected / CanshuOverride，csx 根本没读，
		// 于是三端各用各的池：手机端永远 48 项，桌面版也用不上现场勾选。
		int[] over = CanshuOverride;
		ParamCsx.Pick pool = ParamCsx.ResolvePlan(over);
		if (pool != null)
		{
			for (int i = 0; i < pool.Ids.Length; i++)
			{
				int id = pool.Ids[i];
				if (id >= 0 && id < MxyEngine.CanshuMax) act.Add(id);
			}
		}
		else
		{
			foreach (int id in ParamPool.Selected)
			{
				if (id >= 0 && id < MxyEngine.CanshuMax) act.Add(id);
			}
		}
		act.Sort();
		string src = pool != null ? pool.Label : "界面池";
		if (act.Count == 0)
		{
			src = "全量";
			for (int i = 0; i < MxyEngine.Names.Length; i++) act.Add(i);
		}
		// 源码 35969 起：未勾「强制使用参数」时按公式类排除冗余属性列，再统计有效参数个数。
		// 三种口径的规格分别是：
		//   逍遥 CalXy1DataNew       —— 自动排除（nAutoPaichu）
		//   区域 CalXy1DataDawei     —— 自动排除同类元素
		//   球模 CalXy1DataM49       —— **不自动排除**，勾选元素全部参与组合
		// 所以只有球模跳过 AutoExclude；极限（JiXian）共用这套枚举，口径随之统一。
		bool doExclude = (mode != W1Run.M49) && !d.P.ForceCanshu;
		if (doExclude) AutoExclude(act, d.P.Type);
		LastActCount = act.Count;
		LastPoolSource = src + (d.P.ForceCanshu ? ""
			: (mode == W1Run.M49 ? "·球模不排除" : (mode == W1Run.DAI ? "·区域排除后" : "·排除后")));
		int k = d.P.Terms;
		if (k < 1) k = 1;
		if (k > act.Count) k = act.Count;
		if (k < 1) yield break;

		int[] begin = new int[k];
		int[] end = new int[k];
		int[] cur = new int[k];
		for (int i = 0; i < k; i++)
		{
			begin[i] = act.Count - 1 - i;
			end[i] = k - 1 - i;
			cur[i] = begin[i];
		}
		// 整个枚举复用这一个公式对象（见 FillRec 的约定）：一次查询 19 万条候选 × 50 期块
		W1F _rec = new W1F();

		// 排障开关：只影响「公式清单的顺序」，不影响集合。
		//   ""    原版：常数外层（1..mod-1），组合内层（下标从大到小）
		//   "rev" ：同样嵌套，组合方向翻过来（从小到大）
		//   "cin" ：组合外层，常数内层
		string ord = Environment.GetEnvironmentVariable("QFAPP_POOLORDER") ?? "";
		bool revCombo = ord == "rev" || ord == "cin";
		bool constInner = ord == "cin";

		List<int> consts = new List<int>();
		{
			// 数值项常数的模数：球模固定按 49（1..48，模数 49-1）；其余按公式类模数（1..模-1）。
			int mod = XyClassValue.ModOf(d.P.Type);
			if (mod <= 0) mod = d.Mod;
			if (mode == W1Run.M49) mod = 49;
			if (d.P.UseNumber)
			{
				for (int c = 1; c < mod; c++) consts.Add(c);
			}
			else
			{
				consts.Add(d.P.Number % mod);
			}
			LastConstCount = d.P.UseNumber ? consts.Count : 1;
		}

		// 进度总数（对齐逍遥状态栏「正进行 N 次计算」的口径）：
		//   总数 = 参数组合数 C(有效参数数, 项数) × 常数档 × 级期数合计(TermTotal) × 历史块数
		// 截图那组：48 参数、二项、强制使用参数（不排除）→ C(48,2)=1128；不取数值项 → 常数档 1；
		// 级别期数合计 21 → 1128 × 1 × 21 = 23688（与逍遥一致）。
		// 内核每枚举一条候选就 Bump(TermTotal) 次（一条候选要和 TermTotal 期比对）。
		try
		{
			long nCombos = CombCount(act.Count, k);
			long total = nCombos * Math.Max(1, LastConstCount) * Math.Max(1, d.P.TermTotal) * Math.Max(1, XyProgress.Blocks);
			XyProgress.SetTotal((int)Math.Min(int.MaxValue, total));
		}
		catch
		{
		}

		long guard = 0;
		// 进度按「候选 × 级期数合计」计（与 SetTotal 的口径一致）。Bump 里有 Interlocked 和「停止」检查，
		// 而这里一条查询就是上亿条候选，逐条调相当于把一条 lock 指令塞进最内层。改成每 64 条汇总一次：
		// 进度条仍按同一总数走，点「停止」最多晚 64 条（微秒级），计数总量不变。
		long perCand = Math.Max(1, d.P.TermTotal);
		long pend = 0;
		// 组合按 NextCombo 的原顺序「现算现用」，不再先把整张表建成 List&lt;int[]&gt;：
		// C(81,5) 有 2500 万条，一张表就是 1GB 内存（手机端直接爆），而调用方每拿到一条就当场判完。
		// items 也只有这一条缓冲区、原地改写（配合 FillRec 的「只在本次 MoveNext 内有效」约定）。
		int[] items = new int[k];
		if (revCombo)
		{
			// 排障开关「反序」必须知道整张表，只有这条路保留整表构建（默认不会开）
			List<int[]> combos = new List<int[]>();
			for (int i = 0; i < k; i++) cur[i] = begin[i];
			bool nf = true;
			while (nf)
			{
				int[] one = new int[k];
				for (int i = 0; i < k; i++) one[i] = act[cur[i]];
				combos.Add(one);
				NextCombo(cur, begin, end, ref nf);
			}
			combos.Reverse();
			if (constInner)
			{
				for (int i = 0; i < combos.Count; i++)
					for (int ci = 0; ci < consts.Count; ci++)
					{
						FillRec(_rec, combos[i], consts[ci], d);
						yield return _rec;
						if (++guard > 30000000) yield break;
					}
			}
			else
			{
				for (int ci = 0; ci < consts.Count; ci++)
					for (int i = 0; i < combos.Count; i++)
					{
						FillRec(_rec, combos[i], consts[ci], d);
						yield return _rec;
						if (++guard > 30000000) yield break;
					}
			}
			yield break;
		}
		if (constInner)
		{
			bool noFinish = true;
			for (int i = 0; i < k; i++) cur[i] = begin[i];
			while (noFinish)
			{
				for (int i = 0; i < k; i++) items[i] = act[cur[i]];
				for (int ci = 0; ci < consts.Count; ci++)
				{
					FillRec(_rec, items, consts[ci], d);
					yield return _rec;
					guard++;
					pend += perCand;
					if ((guard & 63) == 0) { XyProgress.Bump(pend); pend = 0; }
					if (guard > 30000000) { if (pend > 0) XyProgress.Bump(pend); yield break; }
				}
				NextCombo(cur, begin, end, ref noFinish);
			}
			if (pend > 0) XyProgress.Bump(pend);
			yield break;
		}
		for (int ci = 0; ci < consts.Count; ci++)
		{
			bool noFinish = true;
			for (int i = 0; i < k; i++) cur[i] = begin[i];
			while (noFinish)
			{
				for (int i = 0; i < k; i++) items[i] = act[cur[i]];
				FillRec(_rec, items, consts[ci], d);
				yield return _rec;
				guard++;
				pend += perCand;
				if ((guard & 63) == 0) { XyProgress.Bump(pend); pend = 0; }
				// 原版组合枚举没有上限（特围一次查询 = 四项 × 48 常数 × 球序 ≈ 一千九百万条候选）。
				// 这里原来卡在 120 万，直接把「通过」卡在 1 万条量级，分组每组只剩 255 条。
				if (guard > 30000000) { if (pend > 0) XyProgress.Bump(pend); yield break; }
				NextCombo(cur, begin, end, ref noFinish);
			}
		}
		if (pend > 0) XyProgress.Bump(pend);
	}

	/// <summary>原版组合累加：从最后一位递减，越界则回起点并向高位借位（PoolFormulas 用）。</summary>
	private static void NextCombo(int[] cur, int[] begin, int[] end, ref bool noFinish)
	{
		int k = cur.Length;
		for (int c = k - 1; c >= 0; c--)
		{
			cur[c]--;
			if (cur[c] < end[c])
			{
				if (c > 0) cur[c] = begin[c];
				else noFinish = false;
			}
			else
			{
				break;
			}
		}
		for (int c = 1; c < k; c++)
		{
			if (cur[c] >= cur[c - 1]) cur[c] = cur[c - 1] - 1;
		}
	}

	/// <remarks>
	/// 复用同一个 W1F 实例（由 PoolFormulas 的迭代器持有）：一条查询要枚举 19 万条候选 × 50 期块，
	/// 每条都 new 一个 W1F 就是几千万次小对象分配。**约定：yield 出来的对象只在下一次 MoveNext
	/// 之前有效，调用方必须当场用完，不能存进列表/字段**（本文件里 5 个调用点都是 foreach 里立刻判/记文本）。
	/// </remarks>
	private static void FillRec(W1F f, int[] items, int number, W1D d)
	{
		f.Items = items;
		f.Number = number;
		f.Sort = d.P.Sort;
		f.Type = d.P.Type;
	}

	/// <summary>组合数 C(n,k)（long，够进度估算用）。</summary>
	private static long CombCount(int n, int k)
	{
		if (n < 0 || k < 0 || n < k) return 0;
		if (k > n - k) k = n - k;
		long r = 1;
		for (int i = 1; i <= k; i++) r = r * (n - k + i) / i;
		return r;
	}


	/// <summary>
	/// 幸运同位 / 幸运妹妹同位 的两期取值统计 —— CalXy1XinyunTongweiQy 46420。
	/// 枚举与对错判断完全复用「区域查询」那套（W1Engine.Judge + W1Run.DAI），区别只在收数：
	///   第 pos 期：合格公式的取值按 左界/右界 展开成一条次数带，累加进 Prev（原版 anSpecialNo1）；
	///   第 pos+1 期：妹妹同位同样展开累加进 Cur；普通幸运同位只记单个取值（原版 anSpecialNo2）。
	/// 原版把 m_anXy1Second[10] 先减一再当 nPosScroll 传进来，两期就是 pos 与 pos+1。
	/// </summary>
	public sealed class XinyunTongwei
	{
		public readonly int[] Prev = new int[50];
		public readonly int[] Cur = new int[50];
		public int Valid;
		public int Pos;
		public int Cls;
		public int Mod;
	}

	public static XinyunTongwei CalcXinyunTongwei(XyFuncContext ctx, bool meimei)
	{
		if (ctx == null) return null;
		W1D d = W1D.Build(ctx, false);
		if (d.Rows.Count < 3) return null;
		int mod = d.Mod;

		// 左右界收敛：MakeXy1XinyunQy 48079「先处理好左右界」
		int spin = 0;
		while (mod <= (d.P.Left + d.P.Right + 1) && spin++ < 200)
		{
			if (d.P.Right > 0) d.P.Right--;
			else if (d.P.Left > 0) d.P.Left--;
			else break;
		}

		int pos = d.P.Pos - 1;                       // 源码：m_anXy1Second[10]--
		if (pos < 1 || pos + 1 >= d.Rows.Count) return null;
		if (d.P.Level < 22 && pos < d.P.TermTotal) return null;

		XinyunTongwei r = new XinyunTongwei();
		r.Pos = pos;
		r.Cls = d.P.Type;
		r.Mod = mod;

		int cap = d.P.MaxValid > 0 ? d.P.MaxValid : 120000;
		HashSet<string> same = new HashSet<string>();
		bool diag = XyEnvFlag.On("QFAPP_DIAG");
		System.Diagnostics.Stopwatch sw = diag ? System.Diagnostics.Stopwatch.StartNew() : null;
		foreach (W1F f in Formulas(d, W1Run.DAI))
		{
			if (r.Valid >= cap) break;
			if (!W1Engine.Judge(d, f, pos, W1Run.DAI)) continue;
			if (d.P.ExcludeSame && !same.Add(SameKey(d, f, d.P.NoSameTerms))) continue;
			r.Valid++;

			int m = XyClassValue.ModOf(f.Type);
			if (m <= 0) m = mod;
			AddBand(r.Prev, d.Value(f, pos, W1Run.DAI), d.P.Left, d.P.Right, m);

			int v1 = d.Value(f, pos + 1, W1Run.DAI);
			if (meimei) AddBand(r.Cur, v1, d.P.Left, d.P.Right, m);
			else if (v1 > 0 && v1 <= m && v1 < r.Cur.Length) r.Cur[v1]++;
		}
		if (diag)
		{
			try
			{
				System.Console.Error.WriteLine("[xinyun] pos=" + pos + " 项数=" + d.P.Terms + " 级别=" + d.P.Level
					+ " 期数合计=" + d.P.TermTotal + " 左=" + d.P.Left + " 右=" + d.P.Right
					+ " 池=" + W1Kit.LastActCount + "(" + W1Kit.LastPoolSource + ") 命中公式=" + r.Valid
					+ " ms=" + sw.ElapsedMilliseconds);
			}
			catch
			{
			}
		}
		return r;
	}

	/// <summary>区域方式的取值展开：环状区域内每个属性值各 +1（基点-左界 … 基点+右界，按模数回绕）。</summary>
	public static void AddBand(int[] cnt, int value, int left, int right, int mod)
	{
		W1D.AddRegion(cnt, value, left, right, mod);
	}

	/// <summary>GetXy1GongshiNTerm（21940 附近）：公式前 N 期结果 + 类型 + 球序 作为排除相同的键。</summary>
	public static string SameKey(W1D d, W1F f, int terms)
	{
		if (terms < 1) terms = 1;
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < terms; i++)
		{
			int row = d.Pos - i;
			int v = row >= 0 ? d.Value(f, row, W1Run.MXY) : 0;
			sb.Append(v).Append(',');
		}
		sb.Append(f.Type).Append(',').Append(f.Sort);
		return sb.ToString();
	}

	/// <summary>ShowXyTongjiShuju（37570）。</summary>
	public static string StatText(W1D d, int[] cnt, int cls, int pos, bool maCi, bool percent)
	{
		int mod = XyClassValue.ModOf(cls);
		if (mod <= 0) mod = d.Mod;
		if (mod < 1) mod = 49;
		int year = d.Rows.Count > 0 ? d.Rows[Math.Max(0, Math.Min(pos, d.Rows.Count - 1))].Year : DateTime.Now.Year;

		int special = -1;
		bool[] flat = new bool[mod + 1];
		if (pos >= 0 && pos < d.Rows.Count && d.Rows[pos].Balls != null)
		{
			XyVerify.Row r = d.Rows[pos];
			int sv = XyClassValue.Of(cls, r.Balls[6], r.Year);
			if (sv > 0 && sv <= mod) special = sv;
			for (int k = 0; k < 6; k++)
			{
				int v = XyClassValue.Of(cls, r.Balls[k], r.Year);
				if (v > 0 && v <= mod) flat[v] = true;
			}
		}

		int total = 0;
		for (int v = 1; v <= mod; v++) total += cnt[v];
		if (total < 1) total = 1;

		List<int> keys = new List<int>();
		for (int v = 1; v <= mod; v++)
		{
			if (!keys.Contains(cnt[v])) keys.Add(cnt[v]);
		}
		keys.Sort();

		StringBuilder sb = new StringBuilder();
		for (int ki = 0; ki < keys.Count; ki++)
		{
			int k = keys[ki];
			sb.Append("〖").Append(k).Append("次〗");
			if (percent) sb.Append('[').Append((100.0 * k / total).ToString("0.00")).Append("%]");
			sb.Append(':');
			int cishu = 0;
			for (int v = 1; v <= mod; v++)
			{
				if (cnt[v] != k) continue;
				if (special == v) sb.Append('★');
				else if (flat[v]) sb.Append('☆');
				sb.Append(ValueName(cls, v, year)).Append(',');
				cishu++;
			}
			if (maCi) sb.Append('(').Append(cishu).Append("码)");
			sb.Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>GetXy1GongshiValueText / …M49 / …Daizhuang 的公式文本。</summary>
	public static string FormulaLine(W1D d, W1F f, int pos, int showMode, int mode, int value)
	{
		if (showMode >= 4) return "";
		int[] attrs = d.Attrs(pos, f.Sort);
		StringBuilder sb = new StringBuilder();
		sb.Append('[').Append(f.Sort == 1 ? 'D' : 'L').Append(XyClassValue.NameOf(f.Type)).Append(']');
		for (int i = 0; i < f.Items.Length; i++)
		{
			int item = f.Items[i];
			int v = (item >= 0 && item < attrs.Length) ? attrs[item] : 0;
			sb.Append(MxyEngine.Names[item]);
			if (showMode < 2) sb.Append('(').Append(v.ToString("000")).Append(')');
			sb.Append('+');
		}
		sb.Append(f.Number.ToString("00"));
		if (showMode == 0 || showMode == 2)
		{
			sb.Append('=');
			if (mode == W1Run.DAI)
			{
				int mod = XyClassValue.ModOf(f.Type);
				if (mod <= 0) mod = d.Mod;
				int year = d.Rows[pos].Year;
				int[] rg = W1D.RegionValues(value, d.P.Left, d.P.Right, mod);
				for (int i = 0; i < rg.Length; i++) sb.Append(ValueName(f.Type, rg[i], year)).Append(',');
			}
			else
			{
				sb.Append(ValueName(f.Type, value, d.Rows[pos].Year)).Append(',');
			}
		}
		sb.Append('\n');
		return sb.ToString();
	}

	/// <summary>公式的保存文本（专用库/临时库都按这个格式落盘）。</summary>
	public static string SaveLine(W1D d, W1F f, int pos)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append('[').Append(f.Sort == 1 ? 'D' : 'L').Append(XyClassValue.NameOf(f.Type)).Append(']');
		for (int i = 0; i < f.Items.Length; i++)
		{
			if (i > 0) sb.Append('+');
			sb.Append(MxyEngine.Names[f.Items[i]]);
		}
		sb.Append('+').Append(f.Number.ToString("00"));
		return sb.ToString();
	}

	public static void AppendTempFormula(W1D d, string content)
	{
		try
		{
			string dir = TempDir;
			if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
			string name = TargetQiText(d) + d.ClassName + (d.P.SaveZy ? ".xyk" : ".txt");
			string path = Path.Combine(dir, name);
			File.AppendAllText(path, content, Encoding.UTF8);
			// 同时写一份到 XY\公式库，导入窗口里能直接选（完整保存查询到的公式）
			try
			{
				string libDir = XyDirs.LibDir;
				if (!Directory.Exists(libDir)) Directory.CreateDirectory(libDir);
				File.AppendAllText(Path.Combine(libDir, name), content, Encoding.UTF8);
			}
			catch
			{
			}
		}
		catch (Exception)
		{
			// 落盘失败不影响查询结果（原版 CFile 打开失败同样继续计算）
		}
	}

	/// <summary>从临时公式库读公式（.xyk/.txt 都按文本行解析）。</summary>
	public static List<W1F> LoadLibFormulas(W1D d, string file, out string note)
	{
		List<W1F> list = new List<W1F>();
		note = "";
		List<string> files = new List<string>();
		try
		{
			if (!string.IsNullOrEmpty(file) && File.Exists(file))
			{
				files.Add(file);
			}
			else if (Directory.Exists(TempDir))
			{
				string[] all = Directory.GetFiles(TempDir);
				for (int i = 0; i < all.Length; i++)
				{
					string ext = Path.GetExtension(all[i]).ToLowerInvariant();
					if (ext == ".txt" || ext == ".xyk") files.Add(all[i]);
				}
			}
		}
		catch (Exception)
		{
			files.Clear();
		}
		if (files.Count == 0)
		{
			note = "临时公式库[" + TempDir + "]里没有公式文件，也没有输入公式。";
			return list;
		}
		int bad = 0;
		for (int i = 0; i < files.Count; i++)
		{
			try
			{
				string text = File.ReadAllText(files[i], Encoding.UTF8);
				int b;
				List<FormulaParser.Formula> part = FormulaParser.Parse(text, out b);
				bad += b;
				for (int k = 0; k < part.Count; k++)
				{
					FormulaParser.Formula src = part[k];
					W1F f = new W1F();
					f.Items = src.Terms;
					f.Number = src.Const;
					f.Sort = src.SizeOrder ? 1 : 0;
					int type = string.IsNullOrEmpty(src.Tag) ? d.ClassIdx : XyClassValue.IndexOf(src.Tag);
					f.Type = type < 0 ? d.ClassIdx : type;
					list.Add(f);
				}
			}
			catch (Exception)
			{
				bad++;
			}
		}
		note = "从临时公式库 " + files.Count + " 个文件读到公式 " + list.Count + " 条" + (bad > 0 ? "（跳过 " + bad + " 行）" : "");
		return list;
	}

	/// <summary>清空并删除临时公式目录，返回删除的文件数。</summary>
	public static int CleanTempDir()
	{
		int n = 0;
		try
		{
			string dir = TempDir;
			if (!Directory.Exists(dir)) return -1;
			string[] files = Directory.GetFiles(dir);
			for (int i = 0; i < files.Length; i++)
			{
				try
				{
					File.Delete(files[i]);
					n++;
				}
				catch (Exception)
				{
				}
			}
			string[] subs = Directory.GetDirectories(dir);
			for (int i = 0; i < subs.Length; i++)
			{
				try
				{
					Directory.Delete(subs[i], true);
					n++;
				}
				catch (Exception)
				{
				}
			}
			try
			{
				Directory.Delete(dir, false);
			}
			catch (Exception)
			{
			}
		}
		catch (Exception)
		{
		}
		return n;
	}
}

/// <summary>级别判定（JudgeXy1DuiCuoModeItemsValid + CalXy1DataNew 35865 起的 23 个级别分支）。</summary>
internal static class W1Engine
{
	private static int CountTrue(bool[] a)
	{
		int n = 0;
		for (int i = 0; i < a.Length; i++) if (a[i]) n++;
		return n;
	}

	private static int Consecutive(bool[] a, bool wantEqual)
	{
		int n = 0;
		for (int i = 0; i < a.Length; i++)
		{
			if (a[i] == wantEqual) n++;
			else break;
		}
		return n;
	}

	private static int MaxRun(bool[] a, bool wantEqual)
	{
		int best = 0;
		int cur = 0;
		for (int i = 0; i < a.Length; i++)
		{
			if (a[i] == wantEqual)
			{
				cur++;
				if (cur > best) best = cur;
			}
			else
			{
				cur = 0;
			}
		}
		return best;
	}

	/// <summary>区间内逐期对错（第 row 期结果 vs 第 row+1 期开奖）。</summary>
	private static bool[] HitRange(W1D d, W1F f, int from, int to, int mode)
	{
		int n = to - from;
		if (n < 0) n = 0;
		bool[] a = new bool[n];
		for (int i = 0; i < n; i++)
		{
			int row = from + i;
			int v = d.Value(f, row, mode);
			a[i] = d.Hit(f, row, v, mode);
		}
		return a;
	}

	/// <summary>
	/// 「从 from 起连续 want 的期数是否 ≥ need」，第一处不符立刻停。
	///
	/// 与 <c>Consecutive(HitRange(d,f,from,to,mode), want) &gt;= need</c> **完全等价**：
	/// Consecutive 本来就只数开头那段连续值，后面的期算出来也不参与判断
	/// （源码 36396-36438 的循环里本来就带 break，只有 1..4 级那种「数总数」才需要整段）。
	/// 原来这里先用 HitRange 把 95 期全部算完再数，等于把「一发现不符就该跳过」的候选
	/// 也老老实实算满 95 期 —— 查询类方案 95% 的耗时都在这儿。
	///
	/// 循环体里把 W1D.Value / W1D.Hit 的算法原样内联：这两个方法每条候选要进 2 次，
	/// 而 f（类/项/常数/球序）和 d 在一条候选里不变，mod、属性缓存、命中位图都可以提到循环外。
	/// 算式逐行对应 Value/Hit，只是不再每条候选/每一期重算一遍不变量。
	/// 空段（to ≤ from）照原写法一律 false。
	/// </summary>
	private static bool RunAtLeast(W1D d, W1F f, int from, int to, bool want, int need, int mode)
	{
		if (to <= from) return false;
		if (need <= 0) return true;
		int n = to - from;
		if (n < need) return false;

		// —— 以下全部是「一条候选内不变」的量，对应 W1D.Value / W1D.Hit 里的同名局部 ——
		int cls = f.Type;
		int mod = XyClassValue.ModOf(cls);
		if (mod <= 0) mod = d.Mod;
		int[] items = f.Items;
		int nitems = items == null ? 0 : items.Length;
		int fixedNo = f.Number;
		int sort = f.Sort;
		int[][] attrRows = d.AttrRows(sort);
		bool maskHit = mode != W1Run.DAI && cls == d.P.Type;
		long[] masks = maskHit ? d.HitMasks(cls) : null;
		List<XyVerify.Row> rows = d.Rows;
		int run = 0;
		for (int i = 0; i < n; i++)
		{
			int row = from + i;
			int[] attrs = attrRows[row];
			if (attrs == null) attrs = d.Attrs(row, sort);   // 还没算过的行补算一次（之后走缓存）
			int s = fixedNo;
			for (int k = 0; k < nitems; k++)
			{
				int item = items[k];
				if (item >= 0 && item < attrs.Length) s += attrs[item];   // 同 Value：越界项按 0 计
			}
			int val;
			if (mode == W1Run.M49)
			{
				int no = s % 49;
				if (no <= 0) no += 49;
				int v = XyClassValue.Of(cls, no, rows[row].Year);
				val = v > 0 ? v : no;
			}
			else
			{
				int r = s % mod;
				if (r < 0) r += mod;
				val = r == 0 ? mod : r;
			}
			bool hit = maskHit
				? (val >= 0 && val < 63 && ((masks[row] >> val) & 1L) != 0)
				: d.Hit(f, row, val, mode);
			if (hit != want) break;
			run++;
			if (run >= need) return true;
		}
		return run >= need;
	}

	/// <summary>3/4/16/17/18/19 级的「X 期内(只)命中 Y 期」+ 无连中判断（原版 nWuLianzhong）。</summary>
	private static void CountWithWu(W1D d, W1F f, int from, int to, int mode, out int fit, out int wu)
	{
		fit = 0;
		wu = 0;
		if (d.P.NoLianZhong && from > 0)
		{
			int row = from - 1;
			int v = d.Value(f, row, mode);
			if (d.Hit(f, row, v, mode)) wu++;
		}
		for (int row = from; row < to; row++)
		{
			int v = d.Value(f, row, mode);
			bool h = d.Hit(f, row, v, mode);
			if (h)
			{
				fit++;
				if (d.P.NoLianZhong)
				{
					wu++;
					if (wu >= 2) break;
				}
			}
			else if (d.P.NoLianZhong)
			{
				wu = 0;
			}
		}
	}

	/// <summary>一条公式在 pos 期是否通过本次级别筛选。</summary>
	public static bool Judge(W1D d, W1F f, int pos, int mode)
	{
		W1P p = d.P;
		if (p.Level >= 22) return true;
		if (p.Level < 0) return true;
		int[] dd = p.Segments(pos);
		// 逐候选刷屏诊断单独用 QFAPP_DIAG_ALL，避免 QFAPP_DIAG=1 时把汇总也淹了
		if (XyEnvFlag.On("QFAPP_DIAG_ALL"))
		{
			try { Console.Error.WriteLine("[seg] pos=" + pos + " 起=" + dd[0] + " 止=" + dd[1]); } catch { }
		}
		if (dd[0] < 0) return false;

		switch (p.Level)
		{
			case 0:
			{
				return RunAtLeast(d, f, dd[0], dd[1], !p.Cuo0, p.Thr[1], mode);
			}
			case 1:
			{
				bool[] a = HitRange(d, f, dd[0], dd[1], mode);
				if (a.Length == 0) return false;
				return CountTrue(a) >= p.Thr[2];
			}
			case 2:
			{
				bool[] a = HitRange(d, f, dd[0], dd[1], mode);
				if (a.Length == 0) return false;
				return (a.Length - CountTrue(a)) >= p.Thr[2];
			}
			case 3:
			case 4:
			{
				if (dd[1] <= dd[0]) return false;
				int fit, wu;
				CountWithWu(d, f, dd[0], dd[1], mode, out fit, out wu);
				if (p.Level == 3) return fit == p.Thr[2] && wu < 2;
				return fit >= p.Thr[2] && fit <= p.Thr[3] && wu < 2;
			}
			case 5:
			case 6:
			case 7:
			case 8:
			case 9:
			case 10:
			case 11:
			case 12:
			case 13:
			case 14:
			case 15:
			{
				// 一级段：连对(或连错) Thr[1] 期（源码 36396-36438，带 break）
				if (!RunAtLeast(d, f, dd[0], dd[1], !p.Cuo0, p.Thr[1], mode)) return false;
				// 二级..十二级：每段同样是「连续」判断，且各自有连对/连错方向开关 Second[20+s]
				// （源码 36443-36484 起，逐段 break + nFit < Second[41+s]）。原来这里写成数总命中数，是错的。
				int segs = p.Level - 3;
				for (int s = 2; s <= segs; s++)
				{
					// 段长 = 阈值（anJieDuan 相邻差）。阈值为 0 时源码那个 for 一次都不进、
					// nFit 保持 0，随后只判 `nFit < 本段阈值`（36483 / 36529 / 36575 / 36621 …），
					// 0 < 0 为假 ⇒ 这一级恒通过。原来把「空段」当不通过（RunAtLeast 的
					// `to <= from` 直接 return false），于是凡是「N 级 + 后 0 期」的方案
					// （杀一尾 就是「连错 18 期后连准 0 期」，[41]=18、[42]=0）每一条候选
					// 都在二级段被判掉，命中公式恒 0、结果十尾全 0 次。
					if (p.Thr[s] <= 0) continue;
					if (!RunAtLeast(d, f, dd[s - 1], dd[s], !p.Cuo[s + 3], p.Thr[s], mode)) return false;
				}
				return true;
			}
			case 16:
			case 17:
			{
				if (dd[1] <= dd[0]) return false;
				int fit, wu;
				CountWithWu(d, f, dd[0], dd[1], mode, out fit, out wu);
				if (!(fit == p.Thr[2] && wu < 2)) return false;
				// 第二段的段长 = 本段阈值；阈值为 0 时源码同样只判 `nFit < 阈值`（37090/37095），
				// 空段恒通过，不能按「不通过」处理（同 5..15 级那条注释）。
				if (p.Thr[3] <= 0) return true;
				return RunAtLeast(d, f, dd[1], dd[2], p.Level == 16, p.Thr[3], mode);
			}
			case 18:
			case 19:
			{
				if (dd[1] <= dd[0]) return false;
				int fit, wu;
				CountWithWu(d, f, dd[0], dd[1], mode, out fit, out wu);
				if (!(fit >= p.Thr[2] && fit <= p.Thr[3] && wu < 2)) return false;
				if (p.Thr[4] <= 0) return true;
				return RunAtLeast(d, f, dd[1], dd[2], p.Level == 18, p.Thr[4], mode);
			}
			default:
			{
				// 20 最大连中 / 21 最大连错
				bool want = p.Level == 20;
				bool[] a = HitRange(d, f, dd[0], dd[1], mode);
				if (a.Length == 0) return false;
				if (MaxRun(a, want) != p.Thr[2]) return false;
				bool[] b = HitRange(d, f, dd[1], dd[2], mode);
				if (b.Length == 0) return false;
				return Consecutive(b, want) >= p.Thr[3];
			}
		}
	}
}

/// <summary>查询 / 极限 三兄弟的公共流程。</summary>
internal static class W1Run
{
	public const int MXY = 0;   // 查询       CalXy1DataNew
	public const int M49 = 1;   // 球模查询   CalXy1DataM49
	public const int DAI = 2;   // 区域查询   CalXy1DataDawei

	/// <summary>
	/// 本次查询的「公式清单」正文（= 桌面 m_strXyGongshi 那份，CalXy1DataNew 37443 把它并进
	/// fileIn6 → m_strXyTemp2，再由 MakeXy1ChaXun 19444 追加到文本框 61/31/21）。
	/// 只存公式行，不带「此次查询到的公式有 / 本次查询条件 / 查询结果如下」这些说明行。
	/// 查询步骤跑完立刻被 QueryFunc 取走写进文本框，所以按线程隔离，避免并行跑方案时串味。
	/// </summary>
	[ThreadStatic]
	internal static string LastFormulaText;

	/// <summary>公式清单的累计缓冲：历史分析一次查询有多块，源码是逐块 MemFileHebingFunXy 合并。</summary>
	[ThreadStatic]
	private static System.Text.StringBuilder _formulaAll;

	public static string ModeName(int mode)
	{
		if (mode == M49) return "球模";
		if (mode == DAI) return "区域";
		return "逍遥";
	}

	public static string TitleName(int mode)
	{
		if (mode == M49) return "球模查询";
		if (mode == DAI) return "区域查询";
		return "查询";
	}

	/// <summary>
	/// 按期逐段输出（原版：314→315、315→316… 每段一块「此次查询到的公式有 / 本次查询条件 /
	/// 两期开奖 / 查询结果如下 / 次数列表」）。段数 = 历史分析期数，最多 30 段。
	/// </summary>
	public static string ChaXunMulti(XyFuncContext ctx, int mode)
	{
		LastFormulaText = "";
		if (ctx == null) return XyFuncStatus.Fail("查询：上下文为空。");
		if (ctx.Rows == null || ctx.Rows.Count == 0) return XyFuncStatus.Fail("没有开奖数据，请先更新开奖记录。");

		int terms = ctx.Terms > 0 ? ctx.Terms : 10;
		if (!HistoryOn(ctx))
		{
			// 「进行历史分析」这个开关（窗口设置 [11]）没勾时，原版一次查询只看当前这一期：
			// 帮助文档「可以设置进行历史分析的期数…图中没有设置」——[12] 只是勾上之后才生效的窗口大小。
			// 我们原来无条件按 [12] 循环 N 块（本方案 [12]=50），等于把同一次查询整跑 50 遍；
			// 而这块输出的后续消费者（查询步骤的〖N次〗统计、分组提取的公式池）都只取**最后一块**，
			// 前面 N-1 块的文字只进「出特率」小结，不影响任何后续步骤的结果。
			// 所以这里按开关剪掉多余块：最后一块的内容与原来逐字相同，结果不变。
			terms = 1;
		}
		int end = Math.Max(0, Math.Min(ctx.EndIndex, ctx.Rows.Count - 1));
		int from = Math.Max(1, end - terms + 1);

		// 分段文本按「由旧到新」排列，一段都不能截：每段末尾的「此次查询到的公式有：」
		// 就是该期的公式池，分组提取要按「最后一期那一段」吃全量（见 Xy6Common.InputFormulas）。
		// 以前这里是 “sb.Length > 120000 就 break”，等于把当前期整段丢掉、只留最早那期，
		// 池子直接错了 9 期；也已经没有按字符截断的余地了 —— 段内公式行必须完整。
		List<string> parts = new List<string>();
		List<int> blockPos = new List<int>();
		List<int[]> blockCounts = new List<int[]>();
		int blocks = 0;
		// 历史分析的多块公式清单要合到同一份里（源码 37426/37443 逐块 MemFileHebingFunXy
		// 把 fileShowGongshi 并进 fileOut1 / fileIn6），所以这里也逐块收拢。
		_formulaAll = new System.Text.StringBuilder();
		LastFormulaText = "";
		// 历史分析会按块重复枚举，进度总数要乘块数（窗口1 的 N/M 口径 = 组合数 × 期块数）
		XyProgress.Blocks = Math.Max(1, Math.Min(60, end - from + 1));
		XyProgress.Begin();
		try
		{
			for (int p = from; p <= end && blocks < 60; p++)
			{
			int[] cnt;
			parts.Add(ChaXun(SubCtx(ctx, p, terms), mode, out cnt));
			if (!string.IsNullOrEmpty(LastFormulaText)) _formulaAll.Append(LastFormulaText);
			blockPos.Add(p);
			blockCounts.Add(cnt);
			blocks++;
			}
		}
		finally
		{
			XyProgress.End();
			XyProgress.Blocks = 1;
			// 本次查询的公式清单（供查询步骤写 61/31/21 号文本框，见 QueryFunc）
			LastFormulaText = _formulaAll == null ? "" : _formulaAll.ToString();
			_formulaAll = null;
		}
		if (blocks == 0) return XyFuncStatus.Fail("期数不够，无法查询。");
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < parts.Count; i++)
		{
			if (i > 0) sb.Append("\r\n");
			sb.Append(parts[i]);
		}
		// 历史分析小结（源码 MakeXy1ChaXun 19456-19525）：每块目标期的「开在」+ 最多/最少 + 出特率
		if (blocks > 1) sb.Append(HistorySummary(ctx, terms, blockPos, blockCounts, end));
		return sb.ToString();
	}

	/// <summary>
	/// 本次查询是否开了「进行历史分析」：窗口设置 [11] 是那个勾，参数A原文写「历史=N」也认。
	/// 没开就只算当前一期（见 ChaXunMulti 里的说明）。
	/// </summary>
	private static bool HistoryOn(XyFuncContext ctx)
	{
		try
		{
			if (ctx.Setting != null && ctx.Setting.Length > 11 && ctx.Setting[11] != 0) return true;
			W1P probe = W1P.Parse(ctx, ctx.ClassIdx);
			return probe.HistoryMode;
		}
		catch
		{
			return false;
		}
	}

	/// <summary>复制一份「基准行 = p」的上下文（块循环和历史小结共用）。</summary>
	private static XyFuncContext SubCtx(XyFuncContext ctx, int p, int terms)
	{
		return new XyFuncContext
		{
			Input = ctx.Input,
			Rows = ctx.Rows,
			EndIndex = p,
			Terms = terms,
			ClassIdx = ctx.ClassIdx,
			Dir = ctx.Dir,
			// 设置表必须一起带过去：级别[2]、分析期数[12]、阈值[41..] 全在里面
			Setting = ctx.Setting,
			TextParam = ctx.TextParam,
			ParamA = ctx.ParamA,
			ParamB = ctx.ParamB,
			ParamAText = ctx.ParamAText,
			ParamBText = ctx.ParamBText,
			Left = ctx.Left,
			Right = ctx.Right,
			SizeOrder = ctx.SizeOrder,
			Note = ctx.Note,
			AutoSaveFormula = ctx.AutoSaveFormula,
			SavedFormulas = ctx.SavedFormulas
		};
	}

	/// <summary>
	/// 历史分析末尾的小结（逐条照 BaseData.cpp 19456-19525）：
	///   strBegin = 第一块目标期，strEnd = 最后一块目标期；
	///   每行「目标期 - 开在( X次 … )」，X = 目标期开出号码在**本块统计**里的次数（升序去重）；
	///   最多/最少 = 所有块里这些次数的最小/最大；
	///   出特率 = (nCiShuTotal - nCiShuZero) / nCiShuTotal × 100%，nCiShuZero = 出现过 0 次的块数。
	/// 只统计「目标期已经开出」的块（源码 nPosScroll &lt; nPosScrollEnd）。
	/// </summary>
	private static string HistorySummary(XyFuncContext ctx, int terms, List<int> blockPos, List<int[]> blockCounts, int end)
	{
		int nCiShuTotal = 0, nCiShuZero = 0;
		int max = -1, min = -1;
		string strBegin = "", strEnd = "";
		StringBuilder mid = new StringBuilder();
		for (int i = 0; i < blockPos.Count; i++)
		{
			int p = blockPos[i];
			if (p >= end) continue;                       // 最后一块的目标期还没开出，不入小结
			if (blockCounts[i] == null) continue;
			if (p + 1 >= ctx.Rows.Count) continue;
			W1D d = W1D.Build(SubCtx(ctx, p, terms), false);
			List<int> vals = ChumaCounts(d, blockCounts[i], p);
			if (vals.Count == 0) continue;
			nCiShuTotal++;
			if (vals[0] == 0) nCiShuZero++;
			string cur = d.NianQi(p);                     // 目标期（基准 +1）
			mid.Append(cur).Append(" - 开在(");
			for (int k = 0; k < vals.Count; k++) mid.Append(' ').Append(vals[k]).Append("次");
			mid.Append(" )\r\n");
			if (max < 0)
			{
				max = vals[vals.Count - 1];
				min = vals[0];
				strBegin = cur;
			}
			else
			{
				if (vals[0] < min) min = vals[0];
				if (vals[vals.Count - 1] > max) max = vals[vals.Count - 1];
			}
			strEnd = cur;
		}
		if (min < 0) return "";
		StringBuilder sb = new StringBuilder();
		// 用户口径：分析正文首行必须是「下一期 预测」，历史区间只作为预测依据挂在下面
		string predLabel = strEnd;
		try
		{
			System.Text.RegularExpressions.Match pm = System.Text.RegularExpressions.Regex.Match(strEnd ?? "", @"(\d{4})年(\d{1,3})期");
			if (pm.Success)
			{
				int y = int.Parse(pm.Groups[1].Value), n = int.Parse(pm.Groups[2].Value);
				predLabel = y + "年" + (n + 1) + "期";
			}
		}
		catch { }


		sb.Append("\r\n").Append(predLabel).Append(" 预测\r\n");
		sb.Append("预测依据：").Append(strBegin).Append(" ~ ").Append(strEnd).Append(" 期命中情况\r\n");
		sb.Append(mid);
		sb.Append("最多出在").Append(max).Append("次,最少出在").Append(min).Append("次.\r\n");
		if (nCiShuTotal > 0)
		{
			double pct = 100.0 * (nCiShuTotal - nCiShuZero) / nCiShuTotal;
			sb.Append("前").Append(nCiShuTotal).Append("期,共有").Append(nCiShuZero).Append("期开出0次,出特率为:")
			  .Append(pct.ToString("0.00")).Append("%\r\n");
		}
		return sb.ToString();
	}


	/// <summary>单期查询内核（MakeXy1ChaXun / M49 / 区域共用）。</summary>
	public static string ChaXun(XyFuncContext ctx, int mode)
	{
		int[] ignored;
		return ChaXun(ctx, mode, out ignored);
	}

	/// <summary>同上；counts 返回本块的次数统计（历史小结要用它算「开在」）。</summary>
	public static string ChaXun(XyFuncContext ctx, int mode, out int[] counts)
	{
		counts = null;
		LastFormulaText = "";
		try
		{
			if (XyEnvFlag.On("QFAPP_DIAG"))
			{
				W1D dx = W1D.Build(ctx, false);
				System.Text.StringBuilder sb2 = new System.Text.StringBuilder();
				for (int i = 0; i < dx.P.Thr.Length; i++) sb2.Append(dx.P.Thr[i]).Append(',');
				Console.Error.WriteLine("[qp] mode=" + mode + " 级别=" + dx.P.Level + " 阈值=[" + sb2 + "]"
					+ " 期数=" + dx.P.TermTotal + " 项数=" + dx.P.Terms + " 类=" + dx.P.Type
					+ " 模=" + dx.Mod + " 左=" + dx.P.Left + " 右=" + dx.P.Right
					+ " pos=" + dx.P.Pos + " 排重=" + (dx.P.ExcludeSame ? 1 : 0)
					+ " 上限=" + dx.P.MaxValid + " 球序=" + dx.P.Sort
					+ " | ctx期数=" + ctx.Terms
					+ " 设置[2]=" + (ctx.Setting != null && ctx.Setting.Length > 2 ? ctx.Setting[2] : -999)
					+ " 设置[12]=" + (ctx.Setting != null && ctx.Setting.Length > 12 ? ctx.Setting[12] : -999));
			}
		}
		catch (Exception exq)
		{
			try { Console.Error.WriteLine("[qp] 异常 " + exq.Message); } catch { }
		}
		W1D d = W1D.Build(ctx, true);
		if (d.Rows.Count == 0) return XyFuncStatus.Fail("没有开奖数据，无法计算。请先载入开奖记录。");
		if (d.Rows.Count < 3) return XyFuncStatus.Fail("开奖数据不足 3 期，无法进行查询。");

		// 区域：左右界先收到 左+右+1 < 模（MakeXy1ChaXunDawei 313 行）
		if (mode == DAI)
		{
			int mod = d.Mod;
			while (mod <= (d.P.Left + d.P.Right + 1))
			{
				if (d.P.Right > 0) d.P.Right--;
				else if (d.P.Left > 0) d.P.Left--;
				else break;
			}
		}

		if (d.P.Level < 22 && d.P.Pos < d.P.TermTotal)
		{
			return "期数不够：本次级别需要基准期之前 " + d.P.TermTotal + " 期开奖数据，当前基准期是第 "
				+ (d.P.Pos + 1) + " 期。请把期数范围往后移，或把级别/阈值调小。";
		}

		int[] cnt = new int[50];
		StringBuilder formulaText = new StringBuilder();
		StringBuilder saveText = new StringBuilder();
		int valid = 0;
		int shown = 0;
		// 不截断：分组提取得吃全部枚举公式（逍遥一次查询落 19 万条、40 组每组 4757）。
		// 原来这里是 600，7 个期块 × 600 = 4200 条，正是「每组 105 条」的来源。
		const int MaxListLines = 400000;
		HashSet<string> same = new HashSet<string>();
		// 「只需要找到 N 条」只有方案里显式设置([34])时才生效；没设就是不设上限（逍遥没设也是全量）
		int cap = d.P.MaxValid > 0 ? d.P.MaxValid : 0;

		int __cand = 0, __pass = 0, __shown = 0;
		// 排障开关提到循环外读一次（见 XyEnvFlag）：原来每条候选都读一次环境变量，
		// 一次查询 19 万条候选就是几十万次 GetEnvironmentVariable。
		bool diagOn = XyEnvFlag.On("QFAPP_DIAG");
		bool diag2On = XyEnvFlag.On("QFAPP_DIAG2");
		foreach (W1F f in W1Kit.Formulas(d, mode))
		{
			__cand++;
			if (diagOn && __cand <= 5)
			{
				try
				{
					bool __p = W1Engine.Judge(d, f, d.P.Pos, mode);
					System.Text.StringBuilder __it = new System.Text.StringBuilder();
					int[] __attrs = d.Attrs(d.P.Pos, f.Sort);
					int __sum = f.Number;
					for (int __k = 0; __k < f.Items.Length; __k++)
					{
						int __id = f.Items[__k];
						int __v = (__id >= 0 && __id < __attrs.Length) ? __attrs[__id] : 0;
						__sum += __v;
						__it.Append(MxyEngine.Names[__id]).Append("(").Append(__v).Append(")+");
					}
					Console.Error.WriteLine("[qz] 候选#" + __cand + " 类=" + f.Type + " 项数=" + f.Items.Length
						+ " 常数=" + f.Number + " 判定=" + (__p ? 1 : 0) + " 值=" + d.Value(f, d.P.Pos, mode)
						+ " | 各项=" + __it + " 合计=" + __sum);
				}
				catch (Exception __e)
				{
					Console.Error.WriteLine("[qz] 候选#" + __cand + " 异常 " + __e.Message);
				}
			}
			if (cap > 0 && valid >= cap) break;
			bool pass = W1Engine.Judge(d, f, d.P.Pos, mode);
			if (diag2On)
			{
				try
				{
					System.Console.Error.WriteLine("[cand] pass=" + (pass ? 1 : 0)
						+ " val=" + d.Value(f, d.P.Pos, mode) + " " + W1Kit.SaveLine(d, f, d.P.Pos));
				}
				catch { }
			}
			if (!pass) continue;
			if (d.P.ExcludeSame)
			{
				string key = W1Kit.SameKey(d, f, d.P.NoSameTerms);
				if (!same.Add(key)) continue;
			}
			valid++;
			int value = d.Value(f, d.P.Pos, mode);
			if (value <= 0 && diagOn)
			{
				try { System.Console.Error.WriteLine("[zero] type=" + f.Type + " value=" + value + " " + W1Kit.SaveLine(d, f, d.P.Pos)); }
				catch { }
			}
			if (mode == DAI)
			{
				int mod = XyClassValue.ModOf(f.Type);
				if (mod <= 0) mod = d.Mod;
				W1D.AddRegion(cnt, value, d.P.Left, d.P.Right, mod);
			}
			else if (value > 0 && value < 50)
			{
				cnt[value]++;
			}
			// 所有符合条件的公式都参与统计；结果框只列前 2000 条，避免几十万行文本把界面拖死
			if (shown < MaxListLines)
			{
				formulaText.Append(W1Kit.FormulaLine(d, f, d.P.Pos, d.P.ShowMode, mode, value));
				shown++;
			}
			if (d.P.SaveFormula)
			{
				string saveLine = W1Kit.SaveLine(d, f, d.P.Pos);
				saveText.Append(saveLine).Append('\n');
				// 窗口1 页面改成「用户自己选目录」：内核只把公式行收集到 ctx，页面落盘
				if (d.Ctx != null && d.Ctx.SavedFormulas != null && !d.Ctx.SavedFormulas.Contains(saveLine))
					d.Ctx.SavedFormulas.Add(saveLine);
			}
		}

		// 方案步骤仍旧自动写临时库/公式库；窗口1 页面把 AutoSaveFormula=false，由页面弹选择器
		if (d.P.SaveFormula && saveText.Length > 0 && (d.Ctx == null || d.Ctx.AutoSaveFormula))
			W1Kit.AppendTempFormula(d, saveText.ToString());

		if (XyEnvFlag.On("QFAPP_DIAG"))
		{
			try
			{
				string perTxt = "";
				try
				{
					if (d.P.Pos >= 0 && d.P.Pos < d.Rows.Count)
						perTxt = " 基准=" + d.Rows[d.P.Pos].Year + "-" + d.Rows[d.P.Pos].Period;
				}
				catch { }
				System.Console.Error.WriteLine("[chaxun] mode=" + mode + " 级别=" + d.P.Level + " 项数=" + d.P.Terms
					+ " 池=" + W1Kit.LastActCount + "(" + W1Kit.LastPoolSource + ") 左=" + d.P.Left + " 右=" + d.P.Right
					+ " 期数合计=" + d.P.TermTotal + " 命中公式=" + valid + perTxt);
				{
					StringBuilder cb = new StringBuilder("[cnt] ");
					int mod0 = XyClassValue.ModOf(d.P.Type);
					if (mod0 <= 0) mod0 = d.Mod;
					for (int v = 1; v <= mod0; v++) cb.Append(v).Append('=').Append(cnt[v]).Append(' ');
					System.Console.Error.WriteLine(cb.ToString());
				}
			}
			catch
			{
			}
		}

		StringBuilder sb = new StringBuilder();

		// 本次查询的公式清单（原版 m_strXyGongshi 那份）：桌面在 CalXy1DataNew 37420-37444
		// 按「公式输出选择」把它并进结果框或 61/31/21 号文本框。这里只留公式行本身，
		// 由查询步骤（QueryFunc）追加到对应文本框。
		LastFormulaText = formulaText.ToString();

		// 说明条件（CalXy1DataNew 37447 / M49 30893 / Dawei 21598）
		if (mode == DAI)
		{
			sb.Append("本次区域查询(左界").Append(d.P.Left).Append("--右界").Append(d.P.Right).Append(")的条件:\r\n  ");
		}
		else if (mode == M49)
		{
			sb.Append("本次球模查询条件:\r\n  ");
		}
		else
		{
			sb.Append("本次查询条件:\r\n  ");
		}
		sb.Append(d.P.CondText(d.Ctx, d.ClassName, d.Mod)).Append('\n');
		// 不再把「输入公式 N 条」这类内部说明写进结果：安卓端输出里没有这一行，
		// 导入状态在页面「功能注解」里已经显示。

		// 本期/下期出码（源码 37453：m_anXy1Second[11] 打开时才显示 = 勾了「历史分析」）
		if (d.P.HistoryMode || d.P.ShowWager)
		{
			sb.Append(' ').Append(W1Kit.WagerText(d, d.P.Pos, d.P.Sort)).Append('\n');
			if (d.P.Pos + 1 < d.Rows.Count) sb.Append(' ').Append(W1Kit.WagerText(d, d.P.Pos + 1, d.P.Sort)).Append('\n');
		}

		// 汇总结果
		// FALS 编号 = 目标期下标（= 基准行 + 1），与下面 yearQi 写的目标期严格同一期。
		// 源码 37466：`查询结果如下[FALS%04d]` 与 37479 的 GetFmNianQiText(nPosScroll) 用同一个变量。
		string fal = XyFal.OfBase(d.P.Pos).ToString("0000");
		if (mode == DAI) sb.Append("区域查询结果如下[FALS").Append(fal).Append("]:\r\n");
		else if (mode == M49) sb.Append("球模查询结果如下[FALS").Append(fal).Append("]:\r\n");
		else sb.Append("查询结果如下[FALS").Append(fal).Append("]:\r\n");

		int cls = d.P.Type;
		int modOfCls = XyClassValue.ModOf(cls);
		if (modOfCls <= 0) modOfCls = d.Mod;
		sb.Append(W1Kit.StatText(d, cnt, cls, d.P.Pos, d.P.ShowMaCi, d.P.ShowPercent));

		// 收尾：出码位置 + 平均值
		string chuma = ChumaText(d, cnt, d.P.Pos);
		string yearQi = d.NianQi(d.P.Pos);
		if (mode == DAI)
		{
			if (XyEnvFlag.On("QFAPP_DIAG"))
			{
				try { Console.Error.WriteLine("[qz] 枚举=" + __cand + " 通过=" + valid); } catch { }
			}
			sb.Append(yearQi).Append(",共找到符合条件的公式").Append(valid).Append("条,");
			if (chuma.Length > 0) sb.Append("出码位置(").Append(chuma).Append(" )");
			sb.Append("\r\n\r\n");
		}
		else
		{
			sb.Append(yearQi).Append(",共找到符合条件的公式").Append(valid).Append("条,");
			if (chuma.Length > 0) sb.Append("出码位置(").Append(chuma).Append(" ),");
			double avg = modOfCls > 0 ? (double)valid / modOfCls : 0.0;
			sb.Append("平均值:[").Append(avg.ToString("0.00")).Append("次]\r\n\r\n");
		}

		// 符合条件的所有公式，统一列在最后（原版「此次查询到的公式有：」）。
		// 符合条件的所有公式：源码把「此次查询到的公式有:」写在最前（BaseData.cpp 36085-36088），
		// 公式行本身由 m_strXyGongshi 合并进结果（37420-37443）。本版把表头和公式行一起放在块首，
		// 保证顺序是「公式清单 → 本次查询条件 → 查询结果如下」，并且下拉「添入窗口」能直接抓到这段。
		StringBuilder head = new StringBuilder();
		if (d.P.ShowMode < 5)
		{
			head.Append("此次查询到的公式有:\r\n");
			if (formulaText.Length > 0)
			{
				head.Append(formulaText.ToString());
				if (valid > shown) head.Append("……共 ").Append(valid).Append(" 条公式，只列出前 ").Append(shown).Append(" 条\n");
			}
			else if (valid == 0)
			{
				head.Append("（本次没有符合条件的公式）\r\n");
			}
			if (head.Length > 0) head.Append("\r\n");
		}
		counts = cnt;   // 本块统计结果，历史小结按目标期号码查它
		return head.ToString() + sb.ToString();
	}

	/// <summary>JudgeXyChumaPosNew（37646）+ GetChumaText（37688）。</summary>
	private static string ChumaText(W1D d, int[] cnt, int pos)
	{
		List<int> vals = ChumaCounts(d, cnt, pos);
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < vals.Count; i++) sb.Append(' ').Append(vals[i]).Append("次");
		return sb.ToString();
	}

	/// <summary>
	/// 「开在」的码次：目标行（pos+1）各方向号码在本块统计里的次数，升序去重。
	/// 对应源码 JudgeXyChumaPosNew(37646) 填 anPosChuma + LongDataSortQuci 排序；
	/// 同时给历史小结用（[0]=最少、最后一位=最多、[0]==0 记一期开出 0 次）。
	/// </summary>
	public static List<int> ChumaCounts(W1D d, int[] cnt, int pos)
	{
		List<int> vals = new List<int>();
		if (d == null || cnt == null || pos + 1 >= d.Rows.Count) return vals;
		XyVerify.Row nxt = d.Rows[pos + 1];
		if (nxt == null || nxt.Balls == null) return vals;
		for (int dir = d.DirMin; dir <= d.DirMax; dir++)
		{
			if (dir < 0 || dir > 6) continue;
			int v = XyClassValue.Of(d.P.Type, nxt.Balls[dir], nxt.Year);
			if (v > 0 && v < cnt.Length) vals.Add(cnt[v]);
		}
		vals.Sort();
		List<int> distinct = new List<int>();
		for (int i = 0; i < vals.Count; i++)
		{
			if (distinct.Count == 0 || distinct[distinct.Count - 1] != vals[i]) distinct.Add(vals[i]);
		}
		return distinct;
	}

	/// <summary>极限（MakeXy1Jixian 22629 / …M49 22850 / …Dawei 22740）。</summary>
	public static string JiXian(XyFuncContext ctx, int mode)
	{
		W1D d = W1D.Build(ctx, true);
		if (d.Rows.Count == 0) return XyFuncStatus.Fail("没有开奖数据，无法计算。请先载入开奖记录。");

		if (mode == DAI)
		{
			int mod = d.Mod;
			while (mod <= (d.P.Left + d.P.Right + 1))
			{
				if (d.P.Right > 0) d.P.Right--;
				else if (d.P.Left > 0) d.P.Left--;
				else break;
			}
		}

		int span = d.P.History > 0 ? d.P.History : 1;
		bool spanCapped = false;
		if (span > 200)
		{
			span = 200;
			spanCapped = true;
		}
		int begin = d.P.Pos - span + 1;
		if (begin < 0) begin = 0;
		if (d.P.Level < 22 && begin < d.P.TermTotal) begin = d.P.TermTotal;
		if (begin > d.P.Pos) begin = d.P.Pos;

		List<int> found = new List<int>();
		int total = 0;
		int noZero = 0;
		bool benqi = false;
		int cap = d.P.MaxValid > 0 ? d.P.MaxValid : 0;

		for (int p = begin; p <= d.P.Pos; p++)
		{
			bool has = AnyValid(d, p, mode, cap);
			if (p < d.P.Pos)
			{
				total++;
				if (has) noZero++;
			}
			if (has)
			{
				if (p == d.P.Pos) benqi = true;
				found.Add(p);
			}
		}

		StringBuilder sb = new StringBuilder();
		if (mode == DAI) sb.Append("本次区域极限分析条件:\r\n  ");
		else if (mode == M49) sb.Append("本次球模极限分析条件:\r\n  ");
		else sb.Append("本次极限分析条件:\r\n  ");
		sb.Append(d.P.CondText(d.Ctx, d.ClassName, d.Mod)).Append('\n');
		// 不再把「输入公式 N 条」这类内部说明写进结果：安卓端输出里没有这一行，
		// 导入状态在页面「功能注解」里已经显示。
		if (spanCapped) sb.Append("  （期数范围超过 200 期，本次极限只回溯最近 200 期）\n");

		// 年 + 期列表（每行 15 期）。原版标签取 data[nPosScroll+1]（= 该期预测的那一期），
		// 基准期若后面没有下一行，就用本期的期次并标注(本期)，避免与上一行的预测期重名。
		int curYear = -1;
		int countInLine = 0;
		for (int i = 0; i < found.Count; i++)
		{
			int label = found[i] + 1;
			bool noNext = label >= d.Rows.Count;
			if (noNext) label = found[i];
			XyVerify.Row r = d.Rows[label];
			string tail = noNext ? "期(本期), " : "期, ";
			if (r.Year > curYear)
			{
				if (countInLine > 0) sb.Append("\r\n");
				sb.Append(r.Year).Append("年: ").Append(r.Period.ToString("000")).Append(tail);
				curYear = r.Year;
				countInLine = 1;
			}
			else
			{
				sb.Append(r.Period.ToString("000")).Append(tail);
				countInLine++;
				if (countInLine >= 15)
				{
					sb.Append("\r\n        ");
					countInLine = 0;
				}
			}
		}
		if (countInLine > 0) sb.Append("\r\n");

		if (total > 0)
		{
			sb.Append("前").Append(total).Append("期,命中").Append(noZero).Append("期. 出特率为: ")
				.Append((100.0 * noZero / total).ToString("0.00")).Append("%\r\n");
		}
		else
		{
			sb.Append("前").Append(total).Append("期,命中").Append(noZero).Append("期.\r\n");
		}
		sb.Append(benqi ? "本期有符合条件的公式.\r\n\r\n" : "本期无符合条件的公式.\r\n\r\n");
		return sb.ToString();
	}

	private static bool AnyValid(W1D d, int pos, int mode, int cap)
	{
		int n = 0;
		foreach (W1F f in W1Kit.Formulas(d, mode))
		{
			if (cap > 0 && n >= cap) break;
			n++;
			if (W1Engine.Judge(d, f, pos, mode)) return true;
		}
		return false;
	}
}

/// <summary>挑一计算 / 百里计算（CalXy1BaiLiData 25008）。</summary>
internal static class W1BaiLi
{
	public static string Run(XyFuncContext ctx, bool baiLi)
	{
		W1D d = W1D.Build(ctx, false);
		if (d.Rows.Count == 0) return XyFuncStatus.Fail("没有开奖数据，无法计算。请先载入开奖记录。");
		if (d.Rows.Count < 3) return XyFuncStatus.Fail("开奖数据不足 3 期，无法定位。");
		int pos = d.Pos;
		int sort = d.P.Sort;

		int[] curNo = new int[7];
		for (int i = 0; i < 7; i++) curNo[i] = d.Ball(pos, sort, i);

		StringBuilder sb = new StringBuilder();
		sb.Append(d.NianQi(pos)).Append(" 百里定位条件:");
		sb.Append(" 平码按").Append(sort == 0 ? "落球序" : "升球序").Append("排序");
		sb.Append(d.P.ExcludeSame ? " 同期属性不重复" : " 同期属性可重复");
		sb.Append("\r\n");
		sb.Append(W1Kit.WagerText(d, pos, sort)).Append("\r\n");

		int[][] hui = new int[24][];
		List<int> used = new List<int>();
		for (int nPing = 0; nPing < 7; nPing++)
		{
			int no = curNo[nPing];
			int finded = -1;
			for (int row = pos - 1; row >= 0; row--)
			{
				if (d.Ball(row, sort, nPing) != no) continue;
				if (used.Contains(row)) continue;
				finded = row;
				break;
			}
			if (finded < 0) continue;
			used.Add(finded);
			int found = finded + 1;
			if (found >= d.Rows.Count) continue;
			int yearFound = d.Rows[found].Year;

			for (int shuXing = 0; shuXing < 24; shuXing++)
			{
				int mod = XyClassValue.ModOf(shuXing);
				if (mod <= 0) continue;
				int[] anSpecialNo = new int[mod + 2];
				StringBuilder line = new StringBuilder();
				if (shuXing == 0) line.Append(d.QiTextAt(found)).Append(':');
				else line.Append("                     :");
				for (int col = 0; col < 7; col++)
				{
					int ball = d.Ball(found, sort, col);
					int v = XyClassValue.Of(shuXing, ball, yearFound);
					if (v < 1 || v > mod) continue;
					anSpecialNo[v]++;
					line.Append(' ').Append(W1Kit.ValueName(shuXing, v, yearFound)).Append("    ");
				}
				line.Append("\r\n");
				if (hui[shuXing] == null) hui[shuXing] = new int[mod + 2];
				for (int v = 1; v <= mod; v++)
				{
					if (anSpecialNo[v] <= 0) continue;
					if (d.P.ExcludeSame) hui[shuXing][v] += 1;
					else hui[shuXing][v] += anSpecialNo[v];
				}
				if ((shuXing == 0 || d.P.ShowMode < 4) && (baiLi || d.ClassIdx == shuXing))
				{
					sb.Append(line.ToString());
				}
			}
		}

		// 各属性汇总
		for (int shuXing = 0; shuXing < 24; shuXing++)
		{
			if (!(baiLi || d.ClassIdx == shuXing)) continue;
			if (hui[shuXing] == null) continue;
			string zh = W1Kit.StatText(d, hui[shuXing], shuXing, pos, false, false);
			if (baiLi)
			{
				sb.Append(XyClassValue.NameOf(shuXing)).Append("百里定位属性\r\n").Append(zh);
			}
			else
			{
				sb.Append(d.NianQi(pos)).Append(XyClassValue.NameOf(shuXing))
					.Append("挑一定位结果[FALS").Append(XyFal.OfBase(pos).ToString("0000")).Append("]\r\n")
					.Append(zh).Append("\r\n");
			}
		}

		if (!baiLi) return sb.ToString();

		// 百里：把各模类的结果换算成号码后综合（XyModeDataToStandNo 25184）
		int[] stand = new int[50];
		int yearNext = (pos + 1 < d.Rows.Count) ? d.Rows[pos + 1].Year : d.Rows[pos].Year;
		for (int shuXing = 0; shuXing < 22; shuXing++)
		{
			if (shuXing == 0 || shuXing == 2 || shuXing == 7 || shuXing == 8 || shuXing == 9 || shuXing == 10
				|| shuXing == 11 || shuXing == 12 || shuXing == 13 || shuXing == 14 || shuXing == 15
				|| shuXing == 16 || shuXing == 17 || shuXing == 18 || shuXing == 19) continue;
			if (hui[shuXing] == null) continue;
			int mod = XyClassValue.ModOf(shuXing);
			if (mod <= 0) continue;
			for (int n = 1; n <= 49; n++)
			{
				int v = XyClassValue.Of(shuXing, n, yearNext);
				if (v >= 1 && v <= mod) stand[n] += hui[shuXing][v];
			}
		}
		sb.Append(d.NianQi(pos)).Append("百里定位出码综合结果(模07到模13)[FALS")
			.Append(XyFal.OfBase(pos).ToString("0000")).Append("]:\r\n")
			.Append(W1Kit.StatText(d, stand, 0, pos, false, false)).Append("\r\n");
		return sb.ToString();
	}
}

/// <summary>杂项数据（ZaXiangV.dat）的生成与三种分析（源自 MakeXy1ZaxingData / ZaxiangFenxi / ZaxiangJixian / LingjingFenxi）。</summary>
internal static class W1ZxRun
{
	/// <summary>MakeXy1ZaxingData（24605）：随机生成互不相同、组间差别足够的号码组。</summary>
	public static string Generate(XyFuncContext ctx)
	{
		int maxNumber = 12;          // [12] 每组有效号码数（原版 10..30）
		int countNoSame = 3;         // [5] 组间差别数
		int maxMustCount = 20;       // [20] 组数

		string text = (ctx.ParamAText == null ? "" : ctx.ParamAText).Trim();
		string[] parts = text.Split(new char[] { ';', '；' }, StringSplitOptions.RemoveEmptyEntries);
		for (int i = 0; i < parts.Length; i++)
		{
			int eq = parts[i].IndexOf('=');
			if (eq <= 0) continue;
			string key = parts[i].Substring(0, eq).Trim();
			string val = parts[i].Substring(eq + 1).Trim();
			int v;
			if (!int.TryParse(val, out v)) continue;
			if (key == "每组") maxNumber = v;
			else if (key == "差别") countNoSame = v;
			else if (key == "组数") maxMustCount = v;
		}
		// 没写关键字时用 参数A=每组号码数、参数B=组间差别数
		bool hasSpec = text.IndexOf("每组") >= 0 || text.IndexOf("差别") >= 0 || text.IndexOf("组数") >= 0;
		if (!hasSpec)
		{
			if (ctx.ParamA > 0) maxNumber = ctx.ParamA;
			if (ctx.ParamB > 0) countNoSame = ctx.ParamB;
		}

		StringBuilder sb = new StringBuilder();
		if (maxNumber < 10 || maxNumber > 30 || countNoSame < 2 || countNoSame >= maxNumber)
		{
			sb.Append("需要设置每组的有效号码数和组间的号码差别数:\r\n");
			sb.Append("有效号码数设置在「每组号码数」(参数A),值在10到30之间\r\n");
			sb.Append("组间的号码差别数设置在「组间差别数」(参数B),值在2到组内号码数之间\r\n");
			sb.Append("也可以直接在参数A原文里写:每组=12;差别=4;组数=20\r\n");
			return sb.ToString();
		}

		List<int[]> list = new List<int[]>();
		Random rnd = new Random((int)(DateTime.Now.Ticks & 0x7FFFFFFF));
		int finded = 0;
		long tries = 0;
		long maxTries = 200000L + (long)maxMustCount * 20000L;
		while (finded < maxMustCount && tries < maxTries)
		{
			tries++;
			int[] fields = new int[55];
			int number = 0;
			while (number < maxNumber)
			{
				int v = rnd.Next(49) + 1;
				if (fields[v] >= 1) continue;
				fields[v] = 1;
				number++;
			}
			bool valid = true;
			for (int i = 0; i < list.Count; i++)
			{
				int curNoSame = 0;
				for (int n = 1; n < 50; n++)
				{
					if (fields[n] + list[i][n] == 1) curNoSame++;
				}
				if (curNoSame < countNoSame)
				{
					valid = false;
					break;
				}
			}
			if (!valid) continue;
			finded++;
			list.Add(fields);
			W1Zx.Save(list);
			sb.Append(DateTime.Now.ToString("HH:mm  "))
				.Append("找到第").Append(list.Count.ToString("000")).Append("组号码:");
			for (int n = 1; n < 50; n++)
			{
				if (fields[n] == 1) sb.Append(n.ToString("00")).Append(',');
			}
			sb.Append("\r\n");
		}
		sb.Append("共找到并保存了").Append(list.Count).Append("组有效号码\r\n");
		sb.Append("保存位置: ").Append(W1Zx.FilePath).Append("\r\n");
		if (finded < maxMustCount) sb.Append("（达到尝试上限，未能凑满要求的组数）\r\n");
		return sb.ToString();
	}

	/// <summary>ZaxiangFenxi（24172）/ LingjingFenxi（23949）共用的单步计算。</summary>
	private static string Analyze(W1D d, List<int[]> items, int pos, bool lingjing, int minLimit, out int nPos)
	{
		nPos = -1;
		int dir = d.P.Dir > 6 ? 6 : d.P.Dir;
		if (dir < 0) dir = 0;
		int[] drawn = new int[30];
		for (int c = 0; c < 30; c++)
		{
			int row = pos - c;
			drawn[c] = (row >= 0 && row < d.Rows.Count) ? d.Ball(row, 0, dir) : 0;
		}
		int nextNo = 0;
		if (pos + 1 < d.Rows.Count && d.Rows[pos + 1].Balls != null) nextNo = d.Rows[pos + 1].Balls[dir];

		int[] anHuiZongYes = new int[50];
		int[] anHuiZongNo = new int[50];
		List<int[]> dui = new List<int[]>();
		List<int[]> cuo = new List<int[]>();
		StringBuilder strTextYes = new StringBuilder();
		StringBuilder strTextNo = new StringBuilder();
		int groupYes = 0;
		int groupNo = 0;

		StringBuilder sb = new StringBuilder();
		sb.Append("■").Append(d.NianQi(pos)).Append("的").Append(W1Kit.DirName(d.P.Dir)).Append("方向循环数据分析 ▲\r\n");

		for (int nRow = 0; nRow < items.Count; nRow++)
		{
			int[] item = items[nRow];
			bool[] right = new bool[30];
			for (int c = 0; c < 30; c++)
			{
				int no = drawn[c];
				right[c] = no > 0 && no < 50 && item[no] > 0;
			}
			string name = "【杂项" + nRow.ToString("0000") + " ";
			int validLine = -1;
			StringBuilder hitText = new StringBuilder();

			// 应出码：梅花间竹二~五（要求当前为 1）、连不中（要求当前为 0）
			if (!lingjing)
			{
				validLine = -1;
				if (right[1] != true && right[0] == true)
				{
					int mei = 2;
					for (int p2 = 2; p2 < 30; p2++)
					{
						if (right[p2] == right[p2 % 2]) mei++;
						else break;
					}
					if (mei > 12) { validLine = 0; hitText.Append(name).Append("梅花间竹二").Append(mei.ToString("00")).Append("次】"); }
				}
				if (validLine < 0 && right[2] != true && (right[0] != right[1] || right[0] != right[2]))
				{
					int mei = 3;
					for (int p2 = 3; p2 < 30; p2++)
					{
						if (right[p2] == right[p2 % 3]) mei++;
						else break;
					}
					if (mei > 12) { validLine = 1; hitText.Length = 0; hitText.Append(name).Append("梅花间竹三").Append(mei.ToString("00")).Append("次】"); }
				}
				if (validLine < 0 && right[3] != true && (right[0] != right[1] || right[1] != right[2] || right[2] != right[3]))
				{
					int mei = 4;
					for (int p2 = 4; p2 < 30; p2++)
					{
						if (right[p2] == right[p2 % 4]) mei++;
						else break;
					}
					if (mei > 12) { validLine = 2; hitText.Length = 0; hitText.Append(name).Append("梅花间竹四").Append(mei.ToString("00")).Append("次】"); }
				}
				if (validLine < 0 && right[4] != true && (right[0] != right[1] || right[1] != right[2] || right[2] != right[3] || right[3] != right[4]))
				{
					int mei = 5;
					for (int p2 = 5; p2 < 30; p2++)
					{
						if (right[p2] == right[p2 % 5]) mei++;
						else break;
					}
					if (mei > 12) { validLine = 3; hitText.Length = 0; hitText.Append(name).Append("梅花间竹五").Append(mei.ToString("00")).Append("次】"); }
				}
				if (validLine < 0 && !right[0] && !right[1] && !right[2])
				{
					int mei = 3;
					for (int p2 = 3; p2 < 30; p2++)
					{
						if (!right[p2]) mei++;
						else break;
					}
					if (mei > 12) { validLine = 4; hitText.Length = 0; hitText.Append(name).Append("连不中    ").Append(mei.ToString("00")).Append("次】"); }
				}
			}
			else
			{
				// 宁静数据只做 连不中 / 连中（LingjingFenxi 的阈值是 nMinLimit）
				if (!right[0] && !right[1] && !right[2])
				{
					int mei = 3;
					for (int p2 = 3; p2 < 30; p2++)
					{
						if (!right[p2]) mei++;
						else break;
					}
					if (mei > minLimit) { validLine = 4; hitText.Append(name).Append("连不中    ").Append(mei.ToString("00")).Append("次】"); }
				}
			}

			if (validLine >= 0)
			{
				dui.Add(item);
				groupYes++;
				for (int n = 1; n < 50; n++)
				{
					if (item[n] <= 0) continue;
					anHuiZongYes[n]++;
					hitText.Append(n == nextNo ? n.ToString("00") + "★," : n.ToString("00") + ",");
				}
				hitText.Append(" \r\n");
				strTextYes.Append(hitText.ToString());
				continue;
			}

			// 不出码判断
			validLine = -1;
			hitText.Length = 0;
			if (!lingjing)
			{
				if (right[1] == true && right[0] != true)
				{
					int mei = 2;
					for (int p2 = 2; p2 < 30; p2++)
					{
						if (right[p2] == right[p2 % 2]) mei++;
						else break;
					}
					if (mei > 12) { validLine = 0; hitText.Append(name).Append("梅花间竹二").Append(mei.ToString("00")).Append("次】"); }
				}
				if (validLine < 0 && right[2] == true && (right[0] != right[1] || right[0] != right[2]))
				{
					int mei = 3;
					for (int p2 = 3; p2 < 30; p2++)
					{
						if (right[p2] == right[p2 % 3]) mei++;
						else break;
					}
					if (mei > 12) { validLine = 1; hitText.Length = 0; hitText.Append(name).Append("梅花间竹三").Append(mei.ToString("00")).Append("次】"); }
				}
				if (validLine < 0 && right[3] == true && (right[0] != right[1] || right[1] != right[2] || right[2] != right[3]))
				{
					int mei = 4;
					for (int p2 = 4; p2 < 30; p2++)
					{
						if (right[p2] == right[p2 % 4]) mei++;
						else break;
					}
					if (mei > 12) { validLine = 2; hitText.Length = 0; hitText.Append(name).Append("梅花间竹四").Append(mei.ToString("00")).Append("次】"); }
				}
				if (validLine < 0 && right[4] == true && (right[0] != right[1] || right[1] != right[2] || right[2] != right[3] || right[3] != right[4]))
				{
					int mei = 5;
					for (int p2 = 5; p2 < 30; p2++)
					{
						if (right[p2] == right[p2 % 5]) mei++;
						else break;
					}
					if (mei > 12) { validLine = 3; hitText.Length = 0; hitText.Append(name).Append("梅花间竹五").Append(mei.ToString("00")).Append("次】"); }
				}
				if (validLine < 0 && right[0] && right[1] && right[2])
				{
					int mei = 3;
					for (int p2 = 3; p2 < 30; p2++)
					{
						if (right[p2]) mei++;
						else break;
					}
					if (mei > 12) { validLine = 4; hitText.Length = 0; hitText.Append(name).Append("连中      ").Append(mei.ToString("00")).Append("次】"); }
				}
			}
			else
			{
				if (right[0] && right[1] && right[2])
				{
					int mei = 3;
					for (int p2 = 3; p2 < 30; p2++)
					{
						if (right[p2]) mei++;
						else break;
					}
					if (mei > minLimit) { validLine = 4; hitText.Append(name).Append("连中      ").Append(mei.ToString("00")).Append("次】"); }
				}
			}

			if (validLine >= 0)
			{
				cuo.Add(item);
				groupNo++;
				for (int n = 1; n < 50; n++)
				{
					if (item[n] <= 0) continue;
					anHuiZongNo[n]++;
					hitText.Append(n == nextNo ? n.ToString("00") + "★," : n.ToString("00") + ",");
				}
				hitText.Append(" \r\n");
				strTextNo.Append(hitText.ToString());
			}
		}

		// 汇总显示应出码 / 不出码
		if (d.P.ShowMode < 4 && groupYes > 0)
		{
			sb.Append(strTextYes.ToString());
			sb.Append("共").Append(groupYes).Append("组应出码汇总:\r\n");
			sb.Append(W1Kit.StatText(d, anHuiZongYes, 0, pos, false, false));
		}
		if (d.P.ShowMode < 4 && groupNo > 0)
		{
			sb.Append(strTextNo.ToString());
			sb.Append("共").Append(groupNo).Append("组不出码汇总:\r\n");
			sb.Append(W1Kit.StatText(d, anHuiZongNo, 0, pos, false, false));
		}

		// 合并结果：不出码取反后与应出码逐条比对，差异 <= 8 的不重复计入
		if (groupNo > 0)
		{
			for (int i = 0; i < cuo.Count; i++)
			{
				int[] inv = new int[55];
				for (int n = 1; n < 50; n++) inv[n] = cuo[i][n] > 0 ? 0 : 1;
				bool valid = true;
				for (int k = 0; k < dui.Count; k++)
				{
					int diff = 0;
					for (int n = 1; n < 50; n++)
					{
						if ((inv[n] > 0 && dui[k][n] < 1) || (inv[n] < 1 && dui[k][n] > 0)) diff++;
					}
					if (diff <= 8)
					{
						valid = false;
						break;
					}
				}
				if (!valid) continue;
				groupYes++;
				for (int n = 1; n < 50; n++)
				{
					if (inv[n] > 0) anHuiZongYes[n]++;
				}
			}
		}

		sb.Append("本期汇总[").Append(groupYes).Append("组]:\r\n");
		sb.Append(W1Kit.StatText(d, anHuiZongYes, 0, pos, false, false));

		if (nextNo >= 1 && nextNo <= 49) nPos = anHuiZongYes[nextNo];
		else nPos = -1;
		return sb.ToString();
	}

	public static string FenXi(XyFuncContext ctx)
	{
		W1D d = W1D.Build(ctx, false);
		if (d.Rows.Count == 0) return XyFuncStatus.Fail("没有开奖数据，无法计算。请先载入开奖记录。");
		List<int[]> items = W1Zx.Load();
		if (items.Count < 10)
		{
			return XyFuncStatus.Fail("文件[" + W1Zx.FilePath + "]不存在或数据不足.没有可供分析的杂项数据.\r\n请先运行「生成杂项数据」生成杂项库.");
		}
		int pos = d.Pos;
		int minLimit = 3;
		W1P p = W1P.Parse(ctx, d.ClassIdx);
		if (p.Thr[1] > 3 && p.Thr[1] < 22) minLimit = p.Thr[1];

		if (!p.HistoryMode)
		{
			if (pos < 29) return "杂项分析需要基准期之前 30 期开奖数据（当前基准期是第 " + (pos + 1) + " 期）。";
			int nPos;
			return Analyze(d, items, pos, false, minLimit, out nPos);
		}

		int nTermTotal = p.TermTotal;
		if (nTermTotal < 1) return XyFuncStatus.Fail("本次级别参数无效（阈值/级别不成立）。");
		if (p.History < 2) return "历史分析的期数必须大于2";
		int maxRow = pos;
		int row = maxRow - p.History + 1;
		if (row <= 40) row = 41;
		StringBuilder sb = new StringBuilder();
		int ciShuTotal = 0;
		int ciShuZero = 0;
		int maxFenXi = -1;
		int minFenXi = -1;
		StringBuilder mid = new StringBuilder();
		string begin = W1Kit.QiText(d.Rows, row);
		string end = "";
		for (int cur = row; cur <= maxRow; cur++)
		{
			if (cur < 29) continue;
			int nPos;
			string text = Analyze(d, items, cur, false, minLimit, out nPos);
			sb.Append(text);
			string curQi = d.NianQi(cur);
			if (nPos >= 0)
			{
				ciShuTotal++;
				if (nPos == 0) ciShuZero++;
				if (maxFenXi < 0) maxFenXi = minFenXi = nPos;
				else if (nPos > maxFenXi) maxFenXi = nPos;
				else if (nPos < minFenXi) minFenXi = nPos;
				mid.Append(curQi).Append(" - 开在 ").Append(nPos).Append("次\r\n");
				end = curQi;
			}
		}
		if (minFenXi >= 0)
		{
			sb.Append("\r\n").Append(begin).Append(" -- ").Append(end).Append("的分析结果如下:\r\n");
			sb.Append(mid.ToString());
			sb.Append("最多出在 ").Append(maxFenXi).Append(" 次\r\n");
			sb.Append("最少出在 ").Append(minFenXi).Append(" 次\r\n\r\n");
			if (ciShuTotal > 0)
			{
				sb.Append("前 ").Append(ciShuTotal).Append("期, 共有 ").Append(ciShuZero).Append("期开出0次, 出特率为:")
					.Append((100.0 * (ciShuTotal - ciShuZero) / ciShuTotal).ToString("0.00")).Append("%");
			}
		}
		return sb.ToString();
	}

	public static string NingJing(XyFuncContext ctx)
	{
		W1D d = W1D.Build(ctx, false);
		if (d.Rows.Count == 0) return XyFuncStatus.Fail("没有开奖数据，无法计算。请先载入开奖记录。");
		List<int[]> items = W1Zx.Load();
		if (items.Count < 10) return XyFuncStatus.Fail("没有可供分析的杂项数据[" + W1Zx.FilePath + "],请先生成该数据.");
		int pos = d.Pos;
		W1P p = W1P.Parse(ctx, d.ClassIdx);
		int minLimit = 3;
		if (p.Thr[1] > 3 && p.Thr[1] < 22) minLimit = p.Thr[1];
		if (pos < 29) return "宁静数据需要基准期之前 30 期开奖数据（当前基准期是第 " + (pos + 1) + " 期）。";
		if (p.HistoryMode)
		{
			// MakeXy1LingjingFenxiData（31873）历史方式：逐期跑一遍 LingjingFenxi
			if (p.History < 2) return "历史分析的期数必须大于2";
			int from = pos - p.History + 1;
			if (from <= 40) from = 41;
			StringBuilder sb = new StringBuilder();
			for (int cur = from; cur <= pos; cur++)
			{
				if (cur < 29) continue;
				int np;
				sb.Append(Analyze(d, items, cur, true, minLimit, out np));
			}
			return sb.ToString();
		}
		int nPos;
		return Analyze(d, items, pos, true, minLimit, out nPos);
	}

	/// <summary>MakeXy1ZaxiangJixianData（24764）：全历史「梅花间竹二~五」极限。</summary>
	public static string JiXian(XyFuncContext ctx)
	{
		W1D d = W1D.Build(ctx, false);
		if (d.Rows.Count <= 110) return "杂项极限需要至少 111 期开奖数据（当前只有 " + d.Rows.Count + " 期）。";
		List<int[]> items = W1Zx.Load();
		if (items.Count < 10) return XyFuncStatus.Fail("没有可供分析的杂项数据,请先生成该数据.");
		int dir = d.P.Dir > 6 ? 6 : d.P.Dir;
		if (dir < 0) dir = 0;

		int total = d.Rows.Count;
		int[] panSpecialNo = new int[total];
		for (int i = 0; i < total; i++) panSpecialNo[i] = d.Ball(i, 0, dir);

		StringBuilder sb = new StringBuilder();
		sb.Append("■").Append(W1Kit.DirName(d.P.Dir)).Append("方向的杂项极限:\r\n");

		int maxAll2 = 0;
		int maxAll3 = 0;
		int maxAll4 = 0;
		int maxAll5 = 0;
		for (int nRow = 0; nRow < items.Count; nRow++)
		{
			int[] item = items[nRow];
			bool[] p2 = new bool[total];
			for (int line = 0; line < total; line++)
			{
				int no = panSpecialNo[line];
				bool v = no > 0 && no < 50 && item[no] > 0;
				p2[line] = v;
			}
			int maxMeiHua2 = 1;
			int maxMeiHua3 = 2;
			int maxMeiHua4 = 3;
			int maxMeiHua5 = 4;
			for (int line = 30; line < total; line++)
			{
				int mei = 1;
				if (p2[line] != p2[line - 1])
				{
					mei = 2;
					for (int k = 2; k < 30; k++)
					{
						if (p2[line - k] == p2[line - (k % 2)]) mei++;
						else break;
					}
				}
				if (maxMeiHua2 < mei) maxMeiHua2 = mei;

				mei = 2;
				if (p2[line] != p2[line - 1] || p2[line] != p2[line - 2])
				{
					mei = 3;
					for (int k = 3; k < 30; k++)
					{
						if (p2[line - k] == p2[line - (k % 3)]) mei++;
						else break;
					}
				}
				if (maxMeiHua3 < mei) maxMeiHua3 = mei;

				mei = 3;
				if (p2[line] != p2[line - 1] || p2[line] != p2[line - 2] || p2[line] != p2[line - 3])
				{
					mei = 4;
					for (int k = 4; k < 30; k++)
					{
						if (p2[line - k] == p2[line - (k % 4)]) mei++;
						else break;
					}
				}
				if (maxMeiHua4 < mei) maxMeiHua4 = mei;

				mei = 4;
				if (p2[line] != p2[line - 1] || p2[line] != p2[line - 2] || p2[line] != p2[line - 3] || p2[line] != p2[line - 4])
				{
					mei = 5;
					for (int k = 5; k < 30; k++)
					{
						if (p2[line - k] == p2[line - (k % 5)]) mei++;
						else break;
					}
				}
				if (maxMeiHua5 < mei) maxMeiHua5 = mei;
			}
			if (maxAll2 < maxMeiHua2) maxAll2 = maxMeiHua2;
			if (maxAll3 < maxMeiHua3) maxAll3 = maxMeiHua3;
			if (maxAll4 < maxMeiHua4) maxAll4 = maxMeiHua4;
			if (maxAll5 < maxMeiHua5) maxAll5 = maxMeiHua5;

			sb.Append("[杂项").Append(nRow.ToString("000")).Append(']');
			for (int n = 1; n < 50; n++)
			{
				if (item[n] > 0) sb.Append(' ').Append(n.ToString("00"));
			}
			sb.Append(" 梅花间竹二:").Append(maxMeiHua2.ToString("00")).Append(' ');
			sb.Append("梅花间竹三:").Append(maxMeiHua3.ToString("00")).Append(' ');
			sb.Append("梅花间竹四:").Append(maxMeiHua4.ToString("00")).Append(' ');
			sb.Append("梅花间竹五:").Append(maxMeiHua5.ToString("00")).Append(' ');
			sb.Append(" \r\n");
		}
		sb.Append("▲梅花间竹汇总:");
		sb.Append("梅花间竹二:").Append(maxAll2).Append(' ');
		sb.Append("梅花间竹三:").Append(maxAll3).Append(' ');
		sb.Append("梅花间竹四:").Append(maxAll4).Append(' ');
		sb.Append("梅花间竹五:").Append(maxAll5).Append(' ');
		sb.Append(" \r\n");
		return sb.ToString();
	}
}

/// <summary>级别挑选（MakeXy1JibieTiaoxuan 48693 / CalXy1JibieTiqoxuan 48777 …Qm 50119 …Qy 51484）。</summary>
internal static class W1JiBieRun
{
	public static string Run(XyFuncContext ctx, int mode, bool fromFile)
	{
		W1D d = W1D.Build(ctx, false);
		if (d.Rows.Count == 0) return XyFuncStatus.Fail("没有开奖数据，无法计算。请先载入开奖记录。");

		string note = "";
		List<W1F> list = new List<W1F>();
		if (fromFile)
		{
			string file = "";
			string text = (ctx.ParamAText == null ? "" : ctx.ParamAText).Trim();
			string[] parts = text.Split(new char[] { ';', '；' }, StringSplitOptions.RemoveEmptyEntries);
			for (int i = 0; i < parts.Length; i++)
			{
				int eq = parts[i].IndexOf('=');
				if (eq > 0 && parts[i].Substring(0, eq).Trim() == "文件") file = parts[i].Substring(eq + 1).Trim();
			}
			list = W1Kit.LoadLibFormulas(d, file, out note);
		}
		else
		{
			d = W1D.Build(ctx, true);
			for (int i = 0; i < d.Gongshi.Count; i++) list.Add(d.Gongshi[i]);
			note = d.Note;
			if (list.Count == 0)
			{
				d = W1D.Build(ctx, false);
				list = W1Kit.LoadLibFormulas(d, "", out note);
			}
		}

		if (mode == W1Run.DAI)
		{
			int mod = d.Mod;
			while (mod <= (d.P.Left + d.P.Right + 1))
			{
				if (d.P.Right > 0) d.P.Right--;
				else if (d.P.Left > 0) d.P.Left--;
				else break;
			}
		}
		if (d.P.Level < 22 && d.P.Pos < d.P.TermTotal)
		{
			return "期数不够：本次级别需要基准期之前 " + d.P.TermTotal + " 期开奖数据，当前基准期是第 "
				+ (d.P.Pos + 1) + " 期。";
		}
		if (list.Count == 0)
		{
			return XyFuncStatus.Fail("没有可挑选的公式。\r\n" + note + "\r\n请在输入框里贴公式行，或先运行「查询」把公式存到临时公式库（参数A原文加「保存公式」）。");
		}

		int[] anSpecialNo = new int[50];
		int total = 0;
		StringBuilder formulaText = new StringBuilder();
		HashSet<string> same = new HashSet<string>();
		List<W1F> keep = new List<W1F>();
		for (int i = 0; i < list.Count; i++)
		{
			W1F f = list[i];
			if (!W1Engine.Judge(d, f, d.P.Pos, mode)) continue;
			if (d.P.ExcludeSame)
			{
				string key = W1Kit.SameKey(d, f, d.P.NoSameTerms);
				if (!same.Add(key)) continue;
			}
			total++;
			keep.Add(f);
			int value = d.Value(f, d.P.Pos, mode);
			if (mode == W1Run.DAI)
			{
				int mod = XyClassValue.ModOf(f.Type);
				if (mod <= 0) mod = d.Mod;
				W1D.AddRegion(anSpecialNo, value, d.P.Left, d.P.Right, mod);
			}
			else if (value > 0 && value < 50) anSpecialNo[value]++;
			if (d.P.ShowMode < 4 && total <= 2000)
			{
				formulaText.Append(W1Kit.FormulaLine(d, f, d.P.Pos, d.P.ShowMode, mode, value));
			}
		}

		StringBuilder sb = new StringBuilder();
		sb.Append("本次").Append(W1Run.ModeName(mode)).Append("查询条件:").Append(d.P.ClassNameText()).Append("\r\n");
		if (note.Length > 0) sb.Append(note).Append("\r\n");
		if (d.P.ShowMode < 4)
		{
			sb.Append(formulaText.ToString());
			if (total > 2000) sb.Append("……共 ").Append(total).Append(" 条公式，只列出前 2000 条\r\n");
		}
		string fal = XyFal.OfBase(d.P.Pos).ToString("0000");
		sb.Append(d.NianQi(d.P.Pos)).Append(",级别挑选结果(").Append(total).Append("条):\r\n");
		sb.Append(W1Kit.WagerText(d, d.P.Pos, d.P.Sort)).Append("\r\n");
		if (d.P.Pos + 1 < d.Rows.Count) sb.Append(W1Kit.WagerText(d, d.P.Pos + 1, d.P.Sort)).Append("\r\n");
		sb.Append("[FALS").Append(fal).Append("]\r\n");
		int cls = d.P.Type;
		sb.Append(W1Kit.StatText(d, anSpecialNo, cls, d.P.Pos, d.P.ShowMaCi, d.P.ShowPercent)).Append("\r\n");
		return sb.ToString();
	}
}

// ───────────────────────────── 17 个功能 ─────────────────────────────

/// <summary>查询（MakeXy1ChaXun 19343）。</summary>
public sealed class XyW1ChaXun : IXyFunc
{
	public string Name { get { return "查询"; } }
	public string Run(XyFuncContext ctx) { return W1Run.ChaXunMulti(ctx, W1Run.MXY); }
}

/// <summary>球模查询（MakeXy1ChaXunM49 29155）。</summary>
public sealed class XyW1ChaXunM49 : IXyFunc
{
	public string Name { get { return "球模查询"; } }
	public string Run(XyFuncContext ctx) { return W1Run.ChaXunMulti(ctx, W1Run.M49); }
}

/// <summary>区域查询（MakeXy1ChaXunDawei 19552）。</summary>
public sealed class XyW1ChaXunDawei : IXyFunc
{
	public string Name { get { return "区域查询"; } }
	public string Run(XyFuncContext ctx) { return W1Run.ChaXunMulti(ctx, W1Run.DAI); }
}

/// <summary>极限（MakeXy1Jixian 22629）。</summary>
public sealed class XyW1JiXian : IXyFunc
{
	public string Name { get { return "极限"; } }
	public string Run(XyFuncContext ctx) { return W1Run.JiXian(ctx, W1Run.MXY); }
}

/// <summary>球模极限（MakeXy1JixianM49 22850）。</summary>
public sealed class XyW1JiXianM49 : IXyFunc
{
	public string Name { get { return "球模极限"; } }
	public string Run(XyFuncContext ctx) { return W1Run.JiXian(ctx, W1Run.M49); }
}

/// <summary>区域极限（MakeXy1JixianDawei 22740）。</summary>
public sealed class XyW1JiXianDawei : IXyFunc
{
	public string Name { get { return "区域极限"; } }
	public string Run(XyFuncContext ctx) { return W1Run.JiXian(ctx, W1Run.DAI); }
}

/// <summary>挑一计算（MakeXy1BaiLiChaXun(0) 24967 → CalXy1BaiLiData 25008）。</summary>
public sealed class XyW1TiaoYi : IXyFunc
{
	public string Name { get { return "挑一计算"; } }
	public string Run(XyFuncContext ctx) { return W1BaiLi.Run(ctx, false); }
}

/// <summary>百里计算（MakeXy1BaiLiChaXun(1) 24967 → CalXy1BaiLiData 25008）。</summary>
public sealed class XyW1BaiLi : IXyFunc
{
	public string Name { get { return "百里计算"; } }
	public string Run(XyFuncContext ctx) { return W1BaiLi.Run(ctx, true); }
}

/// <summary>生成杂项数据（MakeXy1ZaxingData 24605，写 ZaXiangV.dat）。</summary>
public sealed class XyW1ZaXiangGen : IXyFunc
{
	public string Name { get { return "生成杂项数据"; } }
	public string Run(XyFuncContext ctx) { return W1ZxRun.Generate(ctx); }
}

/// <summary>杂项分析（MakeXy1ZaxiangFenxiData 23840 + ZaxiangFenxi 24172）。</summary>
public sealed class XyW1ZaXiangFenXi : IXyFunc
{
	public string Name { get { return "杂项分析"; } }
	public string Run(XyFuncContext ctx) { return W1ZxRun.FenXi(ctx); }
}

/// <summary>杂项极限（MakeXy1ZaxiangJixianData 24764）。</summary>
public sealed class XyW1ZaXiangJiXian : IXyFunc
{
	public string Name { get { return "杂项极限"; } }
	public string Run(XyFuncContext ctx) { return W1ZxRun.JiXian(ctx); }
}

/// <summary>宁静数据（MakeXy1LingjingFenxiData 31873 + LingjingFenxi 23949）。</summary>
public sealed class XyW1NingJing : IXyFunc
{
	public string Name { get { return "宁静数据"; } }
	public string Run(XyFuncContext ctx) { return W1ZxRun.NingJing(ctx); }
}

/// <summary>级别挑选（MakeXy1JibieTiaoxuan 48693 / CalXy1JibieTiqoxuan 48777）。</summary>
public sealed class XyW1JiBie : IXyFunc
{
	public string Name { get { return "级别挑选"; } }
	public string Run(XyFuncContext ctx) { return W1JiBieRun.Run(ctx, W1Run.MXY, false); }
}

/// <summary>球模级别挑选（CalXy1JibieTiqoxuanQm 50119）。</summary>
public sealed class XyW1JiBieM49 : IXyFunc
{
	public string Name { get { return "球模级别挑选"; } }
	public string Run(XyFuncContext ctx) { return W1JiBieRun.Run(ctx, W1Run.M49, false); }
}

/// <summary>区域级别挑选（CalXy1JibieTiqoxuanQy 51484）。</summary>
public sealed class XyW1JiBieDawei : IXyFunc
{
	public string Name { get { return "区域级别挑选"; } }
	public string Run(XyFuncContext ctx) { return W1JiBieRun.Run(ctx, W1Run.DAI, false); }
}

/// <summary>文件级别挑选（MakeXy1JibieTiaoxuan 的文件入口；临时公式库 = App 数据目录 XY\临时公式）。</summary>
public sealed class XyW1JiBieFile : IXyFunc
{
	public string Name { get { return "文件级别挑选"; } }
	public string Run(XyFuncContext ctx) { return W1JiBieRun.Run(ctx, W1Run.MXY, true); }
}

/// <summary>
/// 文件球模级别挑选（CalXy1JibieTiqoxuanQm 50119 的文件入口）—— 动作码 1018 / 1047。
/// 原来自接落到「文件级别挑选」按逍遥口径算，球模口径丢失，这里把 mode=1 一路传进内核。
/// </summary>
public sealed class XyW1JiBieFileM49 : IXyFunc
{
	public string Name { get { return "文件球模级别挑选"; } }
	public string Run(XyFuncContext ctx) { return W1JiBieRun.Run(ctx, W1Run.M49, true); }
}

/// <summary>
/// 文件区域级别挑选（CalXy1JibieTiqoxuanQy 51484 的文件入口）—— 动作码 1019 / 1048。
/// mode=2：取值按「基点 ± 左右界」环状展开（左右界来自窗口1 设置 [53]/[33]）。
/// </summary>
public sealed class XyW1JiBieFileDawei : IXyFunc
{
	public string Name { get { return "文件区域级别挑选"; } }
	public string Run(XyFuncContext ctx) { return W1JiBieRun.Run(ctx, W1Run.DAI, true); }
}

/// <summary>清临时库（CleanXyTempDir 21991）。</summary>
public sealed class XyW1QingLinShiKu : IXyFunc
{
	public string Name { get { return "清临时库"; } }

	public string Run(XyFuncContext ctx)
	{
		string dir = W1Kit.TempDir;
		int n = W1Kit.CleanTempDir();
		StringBuilder sb = new StringBuilder();
		sb.Append("清临时库\r\n");
		sb.Append("临时公式目录: ").Append(dir).Append("\r\n");
		if (n < 0) sb.Append("该目录不存在，没有需要清理的临时公式。\r\n");
		else sb.Append("已删除 ").Append(n).Append(" 个文件/子目录，临时公式库已清空。\r\n");
		sb.Append("（查询时在参数A原文里写「保存公式」会把公式写进这个目录；级别挑选的「文件级别挑选」默认也从这里读。）\r\n");
		return sb.ToString();
	}
}
