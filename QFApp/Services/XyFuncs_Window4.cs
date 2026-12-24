using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace QFApp.Services;

// =====================================================================================
// 窗口4「号码统计」—— 原版 Dth742/BaseData.cpp 的逐行移植（GBK 解码后逐函数对照）。
//
// 对照的源码函数（行号为原版 BaseData.cpp）：
//   删除少于A的行(1)   MakeXy4DeleteRow                    26689
//   删除括号           MakeXy4DeleteKuohao                 26754 + DeleteKuohaoChars 27043
//   过滤号码           MakeXy4Guolu                        26813
//   过滤属性           MakeXy4GuoluShuxing                 26912
//   历史同出(1)        MakeXy4LishiTongchu                 27329
//   号码换属性         MakeXy4HaomaToShuxing               27456
//   生肖换肖位         MakeXy4ShengxiaoToXiaowei           34360
//   属性换号码         MakeXy4ShuxingToHaoma               34456
//   属性表 / 全属性    MakeXy4Shuxinglist                   34674
//   近期统计(1)        MakeXy4JinqiTongji                  34579
//                      + ShowXyTongjiShuju 37570 + KaichuShuxingBenqi 43456
//                      + GetFmNianQiText 8900 + GetTwoTermData 28659
//   不规则号码统计     MakeXy4Tongji 43502 / MakeXy4NewHaomaTongji 43588
//                      + GetXy4TongjiData 26641 + GetHaomaDataFromText 27714
//                      + HebinXyDuoleixingTongji 42821 + XyModeDataToStandNo 25184
//   连中极限(1)        MakeXy4LianzhongJixian              44000
//   连错极限(1)        MakeXy4LiancuoJixian                44145
//   生成随机属性(2)    MakeXy4ShengchengShuijiShuxing       54863 + JudgeHaomachaShuxingvalue 55094
//
// 原版依赖的运行时表 m_NameSxValueDA1Xy（206 个属性值名，按类的 posStart 连续存放）本工程没有
// 数据文件，这里按 dth_tables.json（classes[].posStart / names[]，取自同一份源码常量）原样重建，
// 见 XyWindow4Core.NamesOfClass。
//
// 注册名：需求要求 Name 用带后缀的完整名（"近期统计(1)"），而界面 WorkbenchPage 取名字时走
// WindowSpec.CleanName() 会去掉 "(1)"/"(2)"，因此带后缀的功能同时注册一个无后缀别名，
// 两者指向同一份实现。
// =====================================================================================

/// <summary>
/// 窗口4 的公共零件：原版属性值名表、属性取值、括号删除、号码扫描、统计表输出、期次文本。
/// </summary>
public static class XyWindow4Core
{
	/// <summary>平码一~六 + 特（原版 m_SiXyCanshu 的 7 个方向）。</summary>
	public static readonly string[] CnPos = { "一", "二", "三", "四", "五", "六", "特" };

	/// <summary>原版 DeleteKuohaoChars 认作分隔符的中文符号（26923 的 strFuhaoZhongwen）。</summary>
	private const string ChineseSymbols =
		"，。、；：？！…—·ˉˇ¨‘’“”々～‖∶＂＇｀｜〃〔〕〈〉《》「」『』．〖〗【】（）［］｛｝★☆§№○●◎◇□◆■△▲※→←↑↓〓＿￣";

	private static readonly HashSet<char> SymbolSet = BuildSymbolSet();

	private static HashSet<char> BuildSymbolSet()
	{
		HashSet<char> set = new HashSet<char>();
		for (int i = 0; i < ChineseSymbols.Length; i++) set.Add(ChineseSymbols[i]);
		return set;
	}

	// ---------- 原版 m_NameSxValueDA1Xy ----------

	private static readonly string[] ValueNames;
	private static readonly int[] ValuePos;

	/// <summary>全部 (值名, 类, 值) 按名字排序 —— 对应原版 m_NameSxVSortDA1SortXy。</summary>
	private static readonly List<NameRec> SortedNames;

	/// <summary>一条「属性值名」记录（原版 FMSHUXINGNAME）。</summary>
	private sealed class NameRec
	{
		public string Text;
		public int Cls;
		public int Value;
	}

	static XyWindow4Core()
	{
		int total = 0;
		for (int c = 0; c < XyClassValue.Count; c++) total += XyClassValue.ModOf(c);
		ValueNames = new string[total];
		ValuePos = new int[XyClassValue.Count];
		int k = 0;
		for (int c = 0; c < XyClassValue.Count; c++)
		{
			ValuePos[c] = k;
			string[] arr = NamesOfClass(c);
			for (int i = 0; i < arr.Length; i++) ValueNames[k++] = arr[i];
		}

		List<NameRec> list = new List<NameRec>(total);
		for (int c = 0; c < XyClassValue.Count; c++)
		{
			int mod = XyClassValue.ModOf(c);
			for (int v = 1; v <= mod; v++)
			{
				NameRec r = new NameRec();
				r.Text = ValueName(c, v);
				r.Cls = c;
				r.Value = v;
				list.Add(r);
			}
		}
		list.Sort(delegate (NameRec a, NameRec b) { return string.CompareOrdinal(a.Text, b.Text); });
		SortedNames = list;
	}

	/// <summary>25 个类各自的值名表，顺序即原版值序 1..m_nTotal。</summary>
	private static string[] NamesOfClass(int cls)
	{
		List<string> a = new List<string>();
		switch (cls)
		{
			case 0: for (int i = 1; i <= 49; i++) a.Add(i.ToString("00")); break;
			case 1: for (int i = 1; i <= 9; i++) a.Add(i + "合尾"); a.Add("0合尾"); break;
			case 2: for (int i = 1; i <= 12; i++) a.Add(i.ToString("00") + "肖"); break;
			case 3: a.AddRange(new[] { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" }); break;
			case 4: for (int i = 1; i <= 9; i++) a.Add(i + "尾"); a.Add("0尾"); break;
			case 5: for (int i = 1; i <= 7; i++) a.Add(i + "段"); break;
			case 6: for (int i = 1; i <= 6; i++) a.Add("7余" + i); a.Add("7余0"); break;
			case 7: a.AddRange(new[] { "红单", "蓝双", "蓝单", "绿双", "绿单", "红双" }); break;
			case 8: for (int i = 1; i <= 4; i++) a.Add(i + "头"); a.Add("0头"); break;
			case 9: a.AddRange(new[] { "木", "水", "火", "土", "金" }); break;
			case 10: a.AddRange(new[] { "蓝波", "绿波", "红波" }); break;
			case 11: a.AddRange(new[] { "单", "双" }); break;
			case 12: a.AddRange(new[] { "大", "小" }); break;
			case 13: a.AddRange(new[] { "小单", "大双", "大单", "小双" }); break;
			case 14: a.AddRange(new[] { "合大", "合小" }); break;
			case 15: a.AddRange(new[] { "合单", "合双" }); break;
			case 16: a.AddRange(new[] { "尾大", "尾小" }); break;
			case 17: for (int i = 1; i <= 5; i++) a.Add("6余" + i); a.Add("6余0"); break;
			case 18: for (int i = 1; i <= 3; i++) a.Add("4余" + i); a.Add("4余0"); break;
			case 19: for (int i = 1; i <= 2; i++) a.Add("3余" + i); a.Add("3余0"); break;
			case 20: for (int i = 1; i <= 13; i++) a.Add(i.ToString("00") + "合"); break;
			case 21: a.AddRange(new[] { "0头单", "1头双", "1头单", "2头双", "2头单", "3头双", "3头单", "4头双", "4头单", "0头双" }); break;
			case 22: a.AddRange(new[] { "野兽", "家畜" }); break;
			case 23: a.AddRange(new[] { "合双大", "合单小", "合单大", "合双小" }); break;
			case 24: for (int i = 1; i <= 24; i++) a.Add("24余" + i.ToString("00")); break;
		}
		int mod = XyClassValue.ModOf(cls);
		while (a.Count < mod) a.Add((a.Count + 1).ToString("00"));
		if (a.Count > mod) a.RemoveRange(mod, a.Count - mod);
		return a.ToArray();
	}

	/// <summary>属性值名：原版 m_NameSxValueDA1Xy[m_nPosStart + 值 - 1]；25..392 的自定属性走 XyAttr 自己的值名表。</summary>
	public static string ValueName(int cls, int value)
	{
		if (cls >= XyClassValue.Count) return XyClassValue.ValueName(cls, value, DateTime.Now.Year);
		if (cls < 0) return "—";
		if (value <= 0) return "—";
		int idx = ValuePos[cls] + value - 1;
		if (idx < 0 || idx >= ValueNames.Length) return "—";
		return ValueNames[idx];
	}

	/// <summary>
	/// 号码在某个类里的取值（原版 m_ListShuxingDA1Xy600[类][nPosGzN + 号码]）。
	/// 五行类：原版基表的原始值是 1木 2水 3火 4土 5金（见值名表顺序），而本工程 XyClassValue
	/// 内部用 0..4 且 0=金，这里还原成原版值序，使取出的值能直接查 ValueName。
	/// </summary>
	public static int ValueOf(int cls, int ball, int year)
	{
		if (cls < 0 || cls >= XyClassValue.Count) return 0;
		if (ball < 1 || ball > 49) return 0;
		if (cls == 9)
		{
			int wx = MxyEngine.WuXing(ball, year);   // 0金 1木 2水 3火 4土
			return wx == 0 ? 5 : wx;                  // 原版值序 1木 2水 3火 4土 5金
		}
		return XyClassValue.Of(cls, ball, year);
	}

	/// <summary>原版 XyModeDataToStandNo（25184）：值域计数 → 号码域计数。</summary>
	public static int[] ToHaomaField(int cls, int[] field, int year)
	{
		int[] res = new int[50];
		int mod = XyClassValue.ModOf(cls);
		for (int n = 1; n <= 49; n++)
		{
			int v = ValueOf(cls, n, year);
			if (v >= 1 && v <= mod && field != null && v < field.Length) res[n] = field[v];
		}
		return res;
	}

	/// <summary>某类某值包含的号码（原版逐个号码比 byte600[nPosGzN + 号码]）。</summary>
	public static List<int> BallsOf(int cls, int value, int year)
	{
		List<int> list = new List<int>();
		int mod = XyClassValue.ModOf(cls);
		if (value < 1 || value > mod) return list;
		for (int n = 1; n <= 49; n++)
		{
			if (ValueOf(cls, n, year) == value) list.Add(n);
		}
		return list;
	}

	// ---------- 上下文 ----------

	/// <summary>基准期下标（夹到 0..Rows.Count-1）；没有数据返回 -1。</summary>
	public static int NormEnd(XyFuncContext ctx)
	{
		if (ctx == null || ctx.Rows == null || ctx.Rows.Count == 0) return -1;
		int e = ctx.EndIndex;
		if (e < 0) e = 0;
		if (e >= ctx.Rows.Count) e = ctx.Rows.Count - 1;
		return e;
	}

	public static int NormClass(int cls)
	{
		if (cls < 0) return 0;
		if (cls >= XyClassValue.Count) return XyClassValue.Count - 1;
		return cls;
	}

	/// <summary>
	/// 原版取属性年偏移用 m_anXy4Second[10] + 1 那一行（下期）；本版保持一致：
	/// 基准期后面还有一期就用下一期的年份，否则用基准期年份。
	/// </summary>
	public static int NextYear(XyFuncContext ctx)
	{
		int end = NormEnd(ctx);
		if (end < 0) return DateTime.Now.Year;
		int idx = end + 1 < ctx.Rows.Count ? end + 1 : end;
		return ctx.Rows[idx].Year;
	}

	/// <summary>原版 HuodeFangxiangMinMax（44999）：方向 → 位置区间。</summary>
	public static void DirRange(int dir, out int min, out int max)
	{
		if (dir >= 0 && dir <= 6) { min = dir; max = dir; return; }
		min = 0;
		max = dir == 7 ? 5 : 6;
	}

	public static bool HasBalls(XyVerify.Row r)
	{
		return r != null && r.Balls != null && r.Balls.Length >= 7;
	}

	// ---------- 期次 / 号码文本 ----------

	/// <summary>原版 GetFmNianQiText（8900）：<c>2026年330期</c>。</summary>
	public static string FmText(XyVerify.Row r)
	{
		if (r == null) return "";
		return r.Year + "年" + r.Period.ToString("000") + "期";
	}

	/// <summary>原版 GetWagerText(idx,0,-1)（7007）：<c>2026年第330期</c>。</summary>
	public static string WagerText(XyVerify.Row r)
	{
		if (r == null) return "";
		return r.Year + "年第" + r.Period.ToString("000") + "期";
	}

	/// <summary>行下标 →「在…附近」的期次；下标 &lt;1 或不合法返回空（GetWagerText 的行为）。</summary>
	public static string WagerTextAt(XyFuncContext ctx, int idx)
	{
		if (ctx == null || ctx.Rows == null) return "";
		if (idx < 1 || idx >= ctx.Rows.Count) return "";
		return WagerText(ctx.Rows[idx]);
	}

	/// <summary>落球序 6 平码 + 特：<c>01-02-03-04-05-06-T07</c>。</summary>
	public static string BallsText(XyVerify.Row r)
	{
		if (!HasBalls(r)) return "";
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < 6; i++) sb.Append(r.Balls[i].ToString("00")).Append('-');
		sb.Append('T').Append(r.Balls[6].ToString("00"));
		return sb.ToString();
	}

	/// <summary>原版 GetTwoTermData(pos,0)（28659）：本期 + 下期两行。</summary>
	public static string TwoTermText(XyFuncContext ctx, int end)
	{
		if (ctx == null || ctx.Rows == null) return "";
		if (end < 0 || end >= ctx.Rows.Count) return "";
		StringBuilder sb = new StringBuilder();
		sb.Append(' ').Append(FmText(ctx.Rows[end])).Append(": ").Append(BallsText(ctx.Rows[end])).Append('\n');
		if (end + 1 < ctx.Rows.Count)
		{
			sb.Append(' ').Append(FmText(ctx.Rows[end + 1])).Append(": ").Append(BallsText(ctx.Rows[end + 1])).Append('\n');
		}
		return sb.ToString();
	}

	// ---------- 字符处理 ----------

	/// <summary>
	/// 原版 DeleteKuohaoChars（27043）：：★☆→空格，中文逗号→英文逗号，
	/// 再成对删掉 〖〗【】＜＞（）&lt;&gt;()[]，每删一对留一个空格接后文。
	/// </summary>
	public static string DeleteKuohao(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		s = s.Replace("：", " ");
		s = s.Replace("★", " ");
		s = s.Replace("☆", " ");
		s = s.Replace("，", ",");
		s = RemovePairs(s, "〖", "〗");
		s = RemovePairs(s, "【", "】");
		s = RemovePairs(s, "＜", "＞");
		s = RemovePairs(s, "（", "）");
		s = RemovePairs(s, "<", ">");
		s = RemovePairs(s, "(", ")");
		s = RemovePairs(s, "[", "]");
		return s;
	}

	private static string RemovePairs(string s, string open, string close)
	{
		int guard = 0;
		while (guard++ < 20000)
		{
			int i = s.IndexOf(open, StringComparison.Ordinal);
			int j = s.IndexOf(close, StringComparison.Ordinal);
			if (i >= 0 && i < j && i + 100 > j)
			{
				s = s.Substring(0, i) + " " + s.Substring(j + close.Length);
				continue;
			}
			if (j > 0 && i > j)
			{
				s = s.Substring(0, j) + " " + s.Substring(j + close.Length);
				continue;
			}
			break;
		}
		return s;
	}

	/// <summary>
	/// 原版 GetHaomaDataFromText（27714）：把「正好两位」的数字串当号码计数（0&lt;号码&lt;50）。
	/// 返回命中个数，anData[号码] 累加。
	/// </summary>
	public static int HaomaDataFromText(string text, int[] anData)
	{
		if (anData == null || string.IsNullOrEmpty(text)) return 0;
		int found = 0;
		string digits = "";
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (c >= '0' && c <= '9')
			{
				digits += c;
				continue;
			}
			if (digits.Length == 2)
			{
				int n = ParseTwo(digits);
				if (n > 0 && n < 50)
				{
					anData[n]++;
					found++;
				}
			}
			digits = "";
		}
		if (digits.Length == 2)
		{
			int n = ParseTwo(digits);
			if (n > 0 && n < 50)
			{
				anData[n]++;
				found++;
			}
		}
		return found;
	}

	/// <summary>正好两位数字 → 数值；不是两位纯数字返回 -1。</summary>
	public static int ParseTwo(string twoDigits)
	{
		if (string.IsNullOrEmpty(twoDigits) || twoDigits.Length != 2) return -1;
		int v = 0;
		for (int i = 0; i < 2; i++)
		{
			if (twoDigits[i] < '0' || twoDigits[i] > '9') return -1;
			v = v * 10 + (twoDigits[i] - '0');
		}
		return v;
	}

	/// <summary>把 text 里所有 key 换成 "." 并返回替换次数（原版 strBlock.Replace(strPlus,".")）。</summary>
	public static int ReplaceCount(string key, ref string text)
	{
		if (string.IsNullOrEmpty(key) || string.IsNullOrEmpty(text)) return 0;
		int count = 0;
		int from = 0;
		StringBuilder sb = new StringBuilder(text.Length);
		while (true)
		{
			int i = text.IndexOf(key, from, StringComparison.Ordinal);
			if (i < 0)
			{
				sb.Append(text, from, text.Length - from);
				break;
			}
			sb.Append(text, from, i - from);
			sb.Append('.');
			count++;
			from = i + key.Length;
		}
		if (count > 0) text = sb.ToString();
		return count;
	}

	/// <summary>按行切（\r 去掉），末尾空行不算一行。</summary>
	public static List<string> SplitLines(string text)
	{
		List<string> lines = new List<string>();
		if (string.IsNullOrEmpty(text)) return lines;
		string[] arr = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
		int last = arr.Length;
		if (last > 0 && arr[last - 1].Length == 0) last--;
		for (int i = 0; i < last; i++) lines.Add(arr[i]);
		return lines;
	}

	// ---------- 统计表输出（原版 ShowXyTongjiShuju 37570） ----------

	/// <summary>
	/// 原版 ShowXyTongjiShuju：<c>〖k次〗[百分比]:值名,值名,  (n码)</c>，次数由多到少（含 0 次）。
	/// curField 是 KaichuShuxingBenqi 算出的本期出码值域：值为 2 打 ★，为 1 打 ☆。
	/// </summary>
	public static string TongjiText(int[] field, int mod, int[] curField, bool showMaci, int labelCls)
	{
		if (field == null || mod < 1) return "";
		int total = 0;
		List<int> counts = new List<int>();
		for (int v = 1; v <= mod && v < field.Length; v++)
		{
			total += field[v];
			if (!counts.Contains(field[v])) counts.Add(field[v]);
		}
		if (total < 1) total = 1;
		counts.Sort(delegate (int a, int b) { return b.CompareTo(a); });

		StringBuilder sb = new StringBuilder();
		for (int r = 0; r < counts.Count; r++)
		{
			int cishu = counts[r];
			int num = 0;
			StringBuilder line = new StringBuilder();
			line.Append("〖").Append(cishu).Append("次〗[")
				.Append((100.0 * cishu / total).ToString("0.00", CultureInfo.InvariantCulture))
				.Append("%]:");
			for (int v = 1; v <= mod && v < field.Length; v++)
			{
				if (field[v] != cishu) continue;
				if (curField != null && v < curField.Length && curField[v] > 0)
				{
					line.Append(curField[v] == 2 ? "★" : "☆");
				}
				line.Append(ValueName(labelCls, v));
				line.Append(',');
				num++;
			}
			if (showMaci) line.Append('(').Append(num).Append("码)\n");
			else line.Append('\n');
			sb.Append(line);
		}
		return sb.ToString();
	}

	/// <summary>该字符是否被原版 DeleteKuohaoChars 当分隔符（strFuhaoZhongwen）。</summary>
	public static bool IsChineseSymbol(char c)
	{
		return SymbolSet.Contains(c);
	}

	/// <summary>一条「属性值名」的命中数（原版 GetXy4TongjiData 的统计结果）。</summary>
	public sealed class ValueHit
	{
		public int Cls;
		public int Value;
		public int Count;
	}

	/// <summary>
	/// 原版 GetXy4TongjiData（26641）：从排序表末尾往前，逐个值名把文本里的出现替换成 "."
	/// 并累计出现次数（只管类 &gt; 0 的值名，号码交给 GetHaomaDataFromText）。
	/// </summary>
	public static List<ValueHit> CountValueNames(ref string block)
	{
		List<ValueHit> hits = new List<ValueHit>();
		if (string.IsNullOrEmpty(block)) return hits;
		for (int i = SortedNames.Count - 1; i >= 0; i--)
		{
			NameRec r = SortedNames[i];
			if (r.Cls <= 0) continue;
			if (r.Value <= 0 || r.Value >= 50) continue;
			int n = ReplaceCount(r.Text, ref block);
			if (n <= 0) continue;
			ValueHit h = new ValueHit();
			h.Cls = r.Cls;
			h.Value = r.Value;
			h.Count = n;
			hits.Add(h);
		}
		return hits;
	}

	// ---------- 值名 ↔ 号码 的整段替换（原版 34360 / 34456 的 strBlock.Replace） ----------

	/// <summary>
	/// 原版 MakeXy4ShuxingToHaoma（34456）：把文本里所有「属性值名,」换成「该值包含的号码,」。
	/// 原版从排序表末尾往前逐个 Replace，号码用单特类的值名（即 01..49）。
	/// </summary>
	public static string ShuxingNamesToHaoma(string text, int year)
	{
		if (string.IsNullOrEmpty(text)) return "";
		for (int i = SortedNames.Count - 1; i >= 0; i--)
		{
			NameRec r = SortedNames[i];
			if (r.Cls == 0) continue;                 // 原版循环里 fmshuxingname.m_nTypeShuxing > 0
			List<int> balls = BallsOf(r.Cls, r.Value, year);
			StringBuilder to = new StringBuilder();
			for (int b = 0; b < balls.Count; b++) to.Append(balls[b].ToString("00")).Append(',');
			text = text.Replace(r.Text + ",", to.ToString());
		}
		return text;
	}

	/// <summary>
	/// 原版 MakeXy4ShengxiaoToXiaowei（34360）：生肖类的 12 个值名 → 肖位类的实际生肖名。
	/// 对应关系：生肖类第 i 个值 ↔ 号码 i 在肖位类里的值名。
	/// </summary>
	public static string ShengxiaoToXiaoweiText(string text, int year)
	{
		if (string.IsNullOrEmpty(text)) return "";
		for (int i = 1; i <= 12; i++)
		{
			int v = ValueOf(3, i, year);
			if (v < 1 || v > 12) continue;
			string from = ValueName(2, i) + ",";
			string to = ValueName(3, v) + ",";
			text = text.Replace(from, to);
		}
		return text;
	}

	/// <summary>原版 MakeXy4Shuxinglist（34674）的单个类：表头 + 每个值的号码表。</summary>
	public static string AttrTableText(int cls, int year)
	{
		const char NL = (char)10;
		StringBuilder sb = new StringBuilder();
		sb.Append("-----------").Append(XyClassValue.NameOf(cls)).Append(" 属性表-----------").Append(NL);
		if (cls > 0)
		{
			int mod = XyClassValue.ModOf(cls);
			for (int v = 1; v <= mod; v++)
			{
				sb.Append(ValueName(cls, v)).Append('(').Append(v.ToString("00")).Append(")‖");
				List<int> balls = BallsOf(cls, v, year);
				for (int b = 0; b < balls.Count; b++) sb.Append(balls[b].ToString("00")).Append(',');
				sb.Append(NL);
			}
		}
		sb.Append(NL);
		return sb.ToString();
	}

	/// <summary>「全属性」：把 25 个类的属性表逐个列出（同一个 builder）。</summary>
	public static string AllAttrTableText(int year)
	{
		StringBuilder sb = new StringBuilder();
		for (int c = 0; c < XyClassValue.Count; c++) sb.Append(AttrTableText(c, year));
		return sb.ToString();
	}
}

/// <summary>窗口4 各功能的实现体（与界面解耦，IXyFunc 只是转发）。</summary>
public static class XyWindow4Ops
{
	private const char NL = (char)10;

	private static string InputOf(XyFuncContext ctx)
	{
		return ctx == null ? "" : (ctx.Input ?? "");
	}

	// =================================================================================
	// 删除少于A的行(1) —— MakeXy4DeleteRow 26689
	// 原版 26714：strText.GetLength() >= m_nNiuniuCanshuA 的行写回结果，其余丢弃，
	// 行数统计写状态栏（不写结果文本）。这里结果文本只放保留下来的行。
	// =================================================================================
	public static string DeleteFewRows(XyFuncContext ctx)
	{
		int need = ctx == null ? 0 : ctx.ParamA;
		if (need < 0) need = 0;
		List<string> lines = XyWindow4Core.SplitLines(InputOf(ctx));
		StringBuilder sb = new StringBuilder();
		int keep = 0;
		for (int i = 0; i < lines.Count; i++)
		{
			if (lines[i].Length >= need)
			{
				sb.Append(lines[i]).Append(NL);
				keep++;
			}
		}
		if (keep == 0 && lines.Count > 0)
		{
			return "处理了 " + lines.Count + " 行,删除了少于 " + need + " 字符的 "
				+ lines.Count + " 行，结果为空。";
		}
		return sb.ToString();
	}

	// =================================================================================
	// 删除括号 —— MakeXy4DeleteKuohao 26754（每行套一次 DeleteKuohaoChars 27043）
	// =================================================================================
	public static string DeleteBrackets(XyFuncContext ctx)
	{
		List<string> lines = XyWindow4Core.SplitLines(InputOf(ctx));
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < lines.Count; i++)
		{
			sb.Append(XyWindow4Core.DeleteKuohao(lines[i])).Append(NL);
		}
		return sb.ToString();
	}

	// =================================================================================
	// 过滤号码 —— MakeXy4Guolu 26813
	// 每行先删括号，再把「正好两位」的数字串当号码，按 "%02d," 拼起来；
	// 拼出长度 > 1 的行才输出（原版 26871）。
	// =================================================================================
	public static string FilterNumbers(XyFuncContext ctx)
	{
		List<string> lines = XyWindow4Core.SplitLines(InputOf(ctx));
		StringBuilder outSb = new StringBuilder();
		for (int li = 0; li < lines.Count; li++)
		{
			string s = XyWindow4Core.DeleteKuohao(lines[li]) + NL;
			StringBuilder res = new StringBuilder();
			string digits = "";
			for (int i = 0; i < s.Length; i++)
			{
				char c = s[i];
				if (c >= '0' && c <= '9')
				{
					digits += c;
					continue;
				}
				if (digits.Length == 2)
				{
					int n = XyWindow4Core.ParseTwo(digits);
					if (n > 0 && n < 50) res.Append(n.ToString("00")).Append(',');
				}
				digits = "";
			}
			if (res.Length > 1) outSb.Append(res).Append(NL);
		}
		return outSb.ToString();
	}

	// =================================================================================
	// 过滤属性 —— MakeXy4GuoluShuxing 26912
	// 每行先删括号，再按字符切词（单字节非字母数字、中文符号都是分隔符），
	// 词长 0 < n < 12 且等于当前公式类的某个值名时，拼 "%s," 输出；有内容才输出该行。
	// =================================================================================
	public static string FilterAttrs(XyFuncContext ctx)
	{
		int cls = XyWindow4Core.NormClass(ctx == null ? 0 : ctx.ClassIdx);
		int mod = XyClassValue.ModOf(cls);
		string[] names = new string[mod];
		for (int v = 1; v <= mod; v++) names[v - 1] = XyWindow4Core.ValueName(cls, v);

		List<string> lines = XyWindow4Core.SplitLines(InputOf(ctx));
		StringBuilder outSb = new StringBuilder();
		for (int li = 0; li < lines.Count; li++)
		{
			string s = XyWindow4Core.DeleteKuohao(lines[li]);
			StringBuilder res = new StringBuilder();
			StringBuilder token = new StringBuilder();
			for (int i = 0; i <= s.Length; i++)
			{
				bool isDelim = true;
				if (i < s.Length)
				{
					char c = s[i];
					if (c < 128)
					{
						bool keep = (c == '_') || (c >= '0' && c <= '9')
							|| (c >= 'A' && c <= 'Z') || (c >= 'a' && c <= 'z');
						isDelim = !keep;
						if (!isDelim)
						{
							token.Append(c);
							continue;
						}
					}
					else
					{
						isDelim = XyWindow4Core.IsChineseSymbol(c);
						if (!isDelim)
						{
							token.Append(c);
							continue;
						}
					}
				}
				if (!isDelim) continue;

				string t = token.ToString();
				if (t.Length > 0 && t.Length < 12)
				{
					for (int v = 0; v < names.Length; v++)
					{
						if (names[v] == t)
						{
							res.Append(t).Append(',');
							break;
						}
					}
				}
				token.Length = 0;
			}
			if (res.Length > 0) outSb.Append(res).Append(NL);
		}
		return outSb.ToString();
	}

	// =================================================================================
	// 号码换属性 —— MakeXy4HaomaToShuxing 27456
	// 每行先删括号，再把「两位数字 + 空格/逗号/换行（或块尾）」的号码换成当前公式类的值名。
	// =================================================================================
	public static string HaomaToShuxing(XyFuncContext ctx)
	{
		int cls = XyWindow4Core.NormClass(ctx == null ? 0 : ctx.ClassIdx);
		int year = XyWindow4Core.NextYear(ctx);
		List<string> lines = XyWindow4Core.SplitLines(InputOf(ctx));
		StringBuilder outSb = new StringBuilder();
		for (int li = 0; li < lines.Count; li++)
		{
			string s = XyWindow4Core.DeleteKuohao(lines[li]) + NL;
			StringBuilder des = new StringBuilder();
			string digits = "";
			for (int i = 0; i < s.Length; i++)
			{
				char c = s[i];
				if (c >= '0' && c <= '9')
				{
					digits += c;
					continue;
				}
				bool isEnd = (i == s.Length - 1);
				if (digits.Length == 2 && (c == ' ' || c == ',' || c == (char)13 || c == NL || isEnd))
				{
					int n = XyWindow4Core.ParseTwo(digits);
					if (n > 0 && n <= 49)
					{
						des.Append(XyWindow4Core.ValueName(cls, XyWindow4Core.ValueOf(cls, n, year)));
					}
					else
					{
						des.Append(digits);
					}
				}
				else
				{
					des.Append(digits);
				}
				digits = "";
				des.Append(c);
			}
			if (digits.Length == 2)
			{
				int n = XyWindow4Core.ParseTwo(digits);
				if (n > 0 && n <= 49) des.Append(XyWindow4Core.ValueName(cls, XyWindow4Core.ValueOf(cls, n, year)));
				else des.Append(digits);
			}
			else
			{
				des.Append(digits);
			}
			outSb.Append(des);
		}
		return outSb.ToString();
	}

	// =================================================================================
	// 属性换号码 —— MakeXy4ShuxingToHaoma 34456
	// =================================================================================
	public static string ShuxingToHaoma(XyFuncContext ctx)
	{
		int year = XyWindow4Core.NextYear(ctx);
		string text = InputOf(ctx).Replace("，", ",");
		return XyWindow4Core.ShuxingNamesToHaoma(text, year);
	}

	// =================================================================================
	// 生肖换肖位 —— MakeXy4ShengxiaoToXiaowei 34360
	// =================================================================================
	public static string ShengxiaoToXiaowei(XyFuncContext ctx)
	{
		int year = XyWindow4Core.NextYear(ctx);
		string text = InputOf(ctx).Replace("，", ",");
		return XyWindow4Core.ShengxiaoToXiaoweiText(text, year);
	}

	// =================================================================================
	// 属性表 —— MakeXy4Shuxinglist 34674（当前公式类）
	// =================================================================================
	public static string AttrTable(XyFuncContext ctx)
	{
		int cls = XyWindow4Core.NormClass(ctx == null ? 0 : ctx.ClassIdx);
		return XyWindow4Core.AttrTableText(cls, XyWindow4Core.NextYear(ctx));
	}

	// =================================================================================
	// 全属性 —— 同一 builder，把 25 个类的属性表逐个列出
	// =================================================================================
	public static string AllAttrTable(XyFuncContext ctx)
	{
		return XyWindow4Core.AllAttrTableText(XyWindow4Core.NextYear(ctx));
	}

	// =================================================================================
	// 近期统计(1) —— MakeXy4JinqiTongji 34579 + ShowXyTongjiShuju 37570
	// nPosScroll = nPosEnd - A + 1（A=0 时取 0），循环到 nPosEnd（含本期）；
	// 每个方向：号码 → 类取值 → m_nfield[值]++，最后按次数由多到少输出。
	// =================================================================================
	public static string RecentStats(XyFuncContext ctx)
	{
		int end = XyWindow4Core.NormEnd(ctx);
		if (end < 0) return XyFuncStatus.Fail("还没有载入开奖数据。");
		int cls = XyWindow4Core.NormClass(ctx.ClassIdx);
		int mod = XyClassValue.ModOf(cls);
		int a = ctx.ParamA;
		int start = a > 0 ? Math.Max(0, end - a + 1) : 0;
		int dmin, dmax;
		XyWindow4Core.DirRange(ctx.Dir, out dmin, out dmax);
		// 进度总数：本期统计按「期块数 × 属性值数」计（每期 Bump(mod) 一次，口径与 Bump 一致）。
		// 只在窗口4 页面自己跑（XyProgress.StatsRun）时启用；只影响进度卡，不参与任何结果计算。
		int periods = end - start + 1;
		if (XyProgress.StatsRun) XyProgress.SetTotal(Math.Max(1, periods * Math.Max(1, mod)));

		int[] field = new int[mod + 1];
		for (int i = start; i <= end; i++)
		{
			XyVerify.Row r = ctx.Rows[i];
			if (!XyWindow4Core.HasBalls(r)) { if (XyProgress.StatsRun) XyProgress.Bump(mod); continue; }
			for (int d = dmin; d <= dmax; d++)
			{
				int v = XyWindow4Core.ValueOf(cls, r.Balls[d], r.Year);
				if (v >= 1 && v <= mod) field[v]++;
			}
			if (XyProgress.StatsRun) XyProgress.Bump(mod);
		}
		int[] cur = KaichuField(ctx, cls, mod, dmin, dmax, end);

		string span = a > 0 ? a + "期" : "整个历史";
		StringBuilder sb = new StringBuilder();
		// 期数口径（2026-12-10 统一）：块头写**目标期**（= 基准 + 1，要预测的那一期），
		// 括号里再标一句「基准 X 期」——统计只用已开出数据（BaseData.cpp 34647 的
		// GetFmNianQiText(nPosEnd) 就是期次框里那期，即目标期）。
		sb.Append(XyFal.TargetQi(ctx.Rows, end))
		  .Append(",近期统计结果(").Append(XyClassValue.NameOf(cls)).Append(',').Append(span)
		  .Append(",基准").Append(XyWindow4Core.FmText(ctx.Rows[end])).Append("):").Append(NL);
		sb.Append(XyWindow4Core.TwoTermText(ctx, end));
		// FALS = 目标期位置（= 基准行 + 1），与块头同一期
		sb.Append("[FALS").Append(XyFal.OfBase(end).ToString("0000")).Append(']').Append(NL);
		sb.Append(XyWindow4Core.TongjiText(field, mod, cur, true, cls));
		return sb.ToString();
	}

	/// <summary>
	/// 原版 KaichuShuxingBenqi（43456）：取基准期的下一期各方向出码，
	/// 特码（方向 6）记 2、平码记 1，ShowXyTongjiShuju 据此打 ★ / ☆。
	/// </summary>
	private static int[] KaichuField(XyFuncContext ctx, int cls, int mod, int dmin, int dmax, int end)
	{
		int[] cur = new int[mod + 1];
		if (end + 1 >= ctx.Rows.Count) return cur;
		XyVerify.Row r = ctx.Rows[end + 1];
		if (!XyWindow4Core.HasBalls(r)) return cur;
		for (int d = dmin; d <= dmax; d++)
		{
			int v = XyWindow4Core.ValueOf(cls, r.Balls[d], r.Year);
			if (v < 1 || v > mod) continue;
			if (cur[v] < 2) cur[v] = (d == 6) ? 2 : 1;
		}
		return cur;
	}

	// =================================================================================
	// 连中极限(1) / 连错极限(1) —— 44000 / 44145
	// 原版 44054：nScroll = nPosScroll - A，循环到 nPosScroll（含本期）；
	// 逐值累计连续期数，断开时刷新历史最大值与期次（xiazhuQici = nScroll - 1）；
	// 当前连续期数已超过历史最大值（best>0 且 best<cur）的，行尾打 ★ 并作为提取结果。
	// =================================================================================
	public static string StreakLimit(XyFuncContext ctx, bool hit)
	{
		int end = XyWindow4Core.NormEnd(ctx);
		if (end < 0) return XyFuncStatus.Fail("还没有载入开奖数据。");
		int cls = XyWindow4Core.NormClass(ctx.ClassIdx);
		int mod = XyClassValue.ModOf(cls);
		int a = ctx.ParamA;
		int start = a > 0 ? Math.Max(0, end - a) : 0;
		int dmin, dmax;
		XyWindow4Core.DirRange(ctx.Dir, out dmin, out dmax);

		int[] best = new int[mod + 1];
		int[] cur = new int[mod + 1];
		int[] bestIdx = new int[mod + 1];
		bool[] present = new bool[mod + 1];
		// 进度总数：连中/连错极限按「期块数 × 属性值数」计（每期 Bump(mod) 一次），
		// 与循环里的实际工作量同口径；只在窗口4 页面自己跑时启用，不改结果。
		if (XyProgress.StatsRun) XyProgress.SetTotal(Math.Max(1, (end - start + 1) * Math.Max(1, mod)));

		for (int i = start; i <= end; i++)
		{
			for (int v = 0; v <= mod; v++) present[v] = false;
			XyVerify.Row r = ctx.Rows[i];
			if (XyWindow4Core.HasBalls(r))
			{
				for (int d = dmin; d <= dmax; d++)
				{
					int v = XyWindow4Core.ValueOf(cls, r.Balls[d], r.Year);
					if (v >= 1 && v <= mod) present[v] = true;
				}
			}
			for (int v = 1; v <= mod; v++)
			{
				bool good = hit ? present[v] : !present[v];
				if (good)
				{
					cur[v]++;
				}
				else
				{
					if (cur[v] > best[v])
					{
						best[v] = cur[v];
						bestIdx[v] = i - 1;
					}
					cur[v] = 0;
				}
			}
			if (XyProgress.StatsRun) XyProgress.Bump(mod);   // 这一期算完（暂停/中断在这里生效），口径与 SetTotal 一致
		}

		int[] pickField = new int[mod + 1];
		StringBuilder detail = new StringBuilder();
		for (int v = 1; v <= mod; v++)
		{
			bool pick = best[v] > 0 && best[v] < cur[v];
			if (pick) pickField[v] = 1;
			detail.Append('[').Append(XyWindow4Core.ValueName(cls, v)).Append(']')
				  .Append("历史最大连").Append(hit ? "中" : "错").Append(Pad4(best[v]))
				  .Append("期,在").Append(XyWindow4Core.WagerTextAt(ctx, bestIdx[v]))
				  .Append("附近,当前连").Append(hit ? "中" : "错").Append(Pad4(cur[v]))
				  .Append("期     ").Append(pick ? "★" : "").Append(NL);
		}

		int[] curField = KaichuField(ctx, cls, mod, dmin, dmax, end);
		string span = a > 0 ? a + "期" : "整个历史";
		StringBuilder sb = new StringBuilder();
		sb.Append(detail);
		sb.Append(XyWindow4Core.FmText(ctx.Rows[end]))
		  .Append(",属性连").Append(hit ? "中" : "错").Append("极限提取结果(")
		  .Append(XyClassValue.NameOf(cls)).Append(',').Append(span).Append("):").Append(NL);
		sb.Append(XyWindow4Core.TongjiText(pickField, mod, curField, true, cls));
		return sb.ToString();
	}

	private static string Pad4(int v)
	{
		return v.ToString(CultureInfo.InvariantCulture).PadLeft(4);
	}

	// =================================================================================
	// 历史同出(1) —— MakeXy4LishiTongchu 27329
	// 基准期特号 → 往前 A 期（A=0 取整个历史，27392）里特号相同的历史期，
	// 逐个列出它们**下一期**的出码与 波色/大小/单双（27402-27437）。
	// =================================================================================
	public static string HistorySame(XyFuncContext ctx)
	{
		int end = XyWindow4Core.NormEnd(ctx);
		if (end < 0) return XyFuncStatus.Fail("还没有载入开奖数据。");
		XyVerify.Row cur = ctx.Rows[end];
		if (!XyWindow4Core.HasBalls(cur)) return "本期开奖数据不完整。";

		int target = cur.Balls[6];
		int a = ctx.ParamA;
		int startRow = a > 0 ? Math.Max(0, end - a) : 0;

		StringBuilder sb = new StringBuilder();
		sb.Append("本期出码情况:").Append(NL);
		sb.Append(XyWindow4Core.WagerText(cur)).Append(": ")
		  .Append(HaomaLine(cur)).Append(" 属性:")
		  .Append(AttrLine(cur, target)).Append(NL);
		sb.Append(NL);

		string span = a > 0 ? a + "期" : "整个历史";
		sb.Append("过去").Append(span).Append("有同样特号的下期出码情况").Append(NL);
		// 进度总数：历史同出按「期块数」计（每期 Bump() 一次），只在窗口4 页面自己跑时启用
		if (XyProgress.StatsRun) XyProgress.SetTotal(Math.Max(1, end - startRow));

		for (int i = startRow; i < end; i++)
		{
			if (XyProgress.StatsRun) XyProgress.Bump();
			XyVerify.Row r = ctx.Rows[i];
			if (!XyWindow4Core.HasBalls(r)) continue;
			if (r.Balls[6] != target) continue;
			if (i + 1 >= ctx.Rows.Count) continue;
			XyVerify.Row nxt = ctx.Rows[i + 1];
			if (!XyWindow4Core.HasBalls(nxt)) continue;
			sb.Append(XyWindow4Core.WagerText(nxt)).Append(": ")
			  .Append(HaomaLine(nxt)).Append(" 属性:")
			  .Append(AttrLine(nxt, nxt.Balls[6])).Append(NL);
		}
		return sb.ToString();
	}

	/// <summary>原版 "%02d %02d %02d %02d %02d %02d T%02d"。</summary>
	private static string HaomaLine(XyVerify.Row r)
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < 6; i++) sb.Append(r.Balls[i].ToString("00")).Append(' ');
		sb.Append('T').Append(r.Balls[6].ToString("00"));
		return sb.ToString();
	}

	/// <summary>原版取 波色(类10) / 大小(类12) / 单双(类11) 三个值名，各带一个空格。</summary>
	private static string AttrLine(XyVerify.Row r, int special)
	{
		int y = r == null ? DateTime.Now.Year : r.Year;
		StringBuilder sb = new StringBuilder();
		sb.Append(XyWindow4Core.ValueName(10, XyWindow4Core.ValueOf(10, special, y))).Append(' ');
		sb.Append(XyWindow4Core.ValueName(12, XyWindow4Core.ValueOf(12, special, y))).Append(' ');
		sb.Append(XyWindow4Core.ValueName(11, XyWindow4Core.ValueOf(11, special, y)));
		return sb.ToString();
	}

	// =================================================================================
	// 不规则号码统计 —— MakeXy4Tongji 43502 / MakeXy4NewHaomaTongji 43588
	// 1) DeleteKuohaoChars
	// 2) GetXy4TongjiData：按排序表逐个值名计数（类>0），再用 GetHaomaDataFromText 数号码
	// 3) HebinXyDuoleixingTongji：多个类 → 各自 ToHaomaField 后相加、合并成单特类；
	//    只有一个类 → 直接用它自己的值域
	// 4) 分属性结果（类>1 时）+ 综合结果表格
	// =================================================================================
	public static string IrregularStats(XyFuncContext ctx)
	{
		int end = XyWindow4Core.NormEnd(ctx);
		string raw = InputOf(ctx);
		if (raw.Trim().Length == 0) return "输入框是空的：先把要统计的号码或属性值文本放进输入框。";
		int year = XyWindow4Core.NextYear(ctx);

		string block = XyWindow4Core.DeleteKuohao(raw);
		int[][] field = new int[XyClassValue.Count][];
		int[] typeHit = new int[XyClassValue.Count];
		for (int c = 0; c < XyClassValue.Count; c++) field[c] = new int[XyClassValue.ModOf(c) + 1];

		int dataTotal = 0;
		List<XyWindow4Core.ValueHit> hits = XyWindow4Core.CountValueNames(ref block);
		for (int i = 0; i < hits.Count; i++)
		{
			field[hits[i].Cls][hits[i].Value] += hits[i].Count;
			typeHit[hits[i].Cls] = 1;
			dataTotal += hits[i].Count;
		}

		int[] dantelei = new int[50];
		XyWindow4Core.HaomaDataFromText(block, dantelei);
		for (int n = 1; n <= 49; n++)
		{
			if (dantelei[n] <= 0) continue;
			field[0][n] += dantelei[n];
			typeHit[0] = 1;
			dataTotal += dantelei[n];
		}

		if (dataTotal <= 0) return XyFuncStatus.Fail("输入里没有找到可统计的号码(01-49)或属性值名。");

		int typeCount = 0;
		for (int c = 0; c < XyClassValue.Count; c++)
		{
			if (typeHit[c] != 0) typeCount++;
		}

		int showCls;
		int[] resultField;
		if (typeCount > 1)
		{
			showCls = 0;
			resultField = new int[50];
			for (int c = 0; c < XyClassValue.Count; c++)
			{
				if (typeHit[c] == 0) continue;
				int[] balls = XyWindow4Core.ToHaomaField(c, field[c], year);
				for (int n = 1; n <= 49; n++) resultField[n] += balls[n];
			}
		}
		else
		{
			showCls = 0;
			for (int c = 0; c < XyClassValue.Count; c++)
			{
				if (typeHit[c] != 0) { showCls = c; break; }
			}
			resultField = field[showCls];
		}
		int showMod = XyClassValue.ModOf(showCls);

		StringBuilder sb = new StringBuilder();
		if (typeCount > 1)
		{
			sb.Append(end >= 0 ? XyFal.TargetQi(ctx.Rows, end) : "")
			  .Append("号码统计的分属性结果:").Append(NL);
			for (int c = 0; c < XyClassValue.Count; c++)
			{
				if (typeHit[c] == 0) continue;
				sb.Append(XyClassValue.NameOf(c)).Append("属性:").Append(NL);
				sb.Append(XyWindow4Core.TongjiText(field[c], XyClassValue.ModOf(c), null, true, c));
				sb.Append(NL);
			}
		}

		int rowNo = end >= 0 ? end : 0;
		sb.Append(end >= 0 ? XyFal.TargetQi(ctx.Rows, end) : "")
		  .Append(",号码统计综合结果(").Append(dataTotal).Append(",基准")
		  .Append(XyWindow4Core.FmText(end >= 0 ? ctx.Rows[end] : null)).Append("):").Append(NL);
		sb.Append(end >= 0 ? XyWindow4Core.TwoTermText(ctx, end) : "");
		// FALS = 目标期位置（= 基准行 + 1）
		sb.Append("[FALS").Append(XyFal.OfBase(rowNo).ToString("0000")).Append(']').Append(NL);
		sb.Append(XyWindow4Core.TongjiText(resultField, showMod, null, true, showCls));
		return sb.ToString();
	}

	// =================================================================================
	// 单属性号码统计 —— MakeXy4DanshuxingHaomaTongji 43807（方案执行器窗口4 case 5）
	// 原版逐行扫描文本框 41：按「,」切词，词里的中文/字母/数字/_ 累积成候选名，
	// 到排序表 m_NameSxVDA1NewSortXy 里二分查这个名字，命中且
	//   m_nTypeShuxing == 单属性(m_anXy4Second[4]) 且 0 < m_nPosShuxingIn < 50
	// 就把 xiazhu.m_nfield[值的号码位置]++。
	// 也就是「只统计指定的那一个属性类」的值出现次数，其余类一律不认。
	// 输出格式与原版 43968 的 Format 完全一致：
	//   %s,%s,单属性号码统计结果(%d):  +  两期数据  +  [FALS%04d]  +  ShowXyTongjiShuju
	// =================================================================================

	/// <summary>单属性号码统计：只统计 ClassIdx 这一个属性类的值名出现次数。</summary>
	public static string SingleAttrStats(XyFuncContext ctx)
	{
		int end = XyWindow4Core.NormEnd(ctx);
		string raw = InputOf(ctx);
		if (raw.Trim().Length == 0) return "输入框是空的：先把要统计的文本放进号码统计输入框。";

		int cls = XyWindow4Core.NormClass(ctx == null ? 0 : ctx.ClassIdx);
		int mod = XyClassValue.ModOf(cls);
		int[] field = new int[mod + 1];
		int dataTotal = 0;

		string block = XyWindow4Core.DeleteKuohao(raw);
		if (cls == 0)
		{
			// 单属性就是「单特类」时，属性值就是号码本身，走号码计数（原版 GetHaomaDataFromText）
			int[] dantelei = new int[50];
			XyWindow4Core.HaomaDataFromText(block, dantelei);
			for (int n = 1; n <= 49 && n <= mod; n++)
			{
				if (dantelei[n] <= 0) continue;
				field[n] += dantelei[n];
				dataTotal += dantelei[n];
			}
		}
		else
		{
			List<XyWindow4Core.ValueHit> hits = XyWindow4Core.CountValueNames(ref block);
			for (int i = 0; i < hits.Count; i++)
			{
				if (hits[i].Cls != cls) continue;                  // 只认指定的这一个属性类
				if (hits[i].Value < 1 || hits[i].Value > mod) continue;
				field[hits[i].Value] += hits[i].Count;
				dataTotal += hits[i].Count;
			}
		}

		int rowNo = end >= 0 ? end : 0;
		StringBuilder sb = new StringBuilder();
		sb.Append(end >= 0 ? XyFal.TargetQi(ctx.Rows, end) : "")
		  .Append(',').Append(XyClassValue.NameOf(cls))
		  .Append(",单属性号码统计结果(").Append(dataTotal).Append(",基准")
		  .Append(XyWindow4Core.FmText(end >= 0 ? ctx.Rows[end] : null)).Append("):").Append(NL);
		sb.Append(end >= 0 ? XyWindow4Core.TwoTermText(ctx, end) : "");
		// FALS = 目标期位置（= 基准行 + 1）
		sb.Append("[FALS").Append(XyFal.OfBase(rowNo).ToString("0000")).Append(']').Append(NL);
		sb.Append(XyWindow4Core.TongjiText(field, mod, null, true, cls));
		return sb.ToString();
	}

	// =================================================================================
	// 生成随机属性(2) —— MakeXy4ShengchengShuijiShuxing 54863
	// A = 属性模数（2..49），B = 号码差别（0..49/模-1）；
	// 每个属性值的号码数 = 49/模，余数分给前几个值（54950-54961）；
	// 随机分配后要求任意两组之间「不一致的号码数」>= 差别（JudgeHaomachaShuxingvalue 55094），
	// 并与本次已找到的属性逐一比对；属性名从 'A'+模-1 起的三字符，逐个末位 +1（55009）。
	// =================================================================================
	private const int WantCount = 3;
	private const int MaxTries = 20000;

	public static string RandomAttr(XyFuncContext ctx)
	{
		int mod = ctx == null ? 0 : ctx.ParamA;
		int diff = ctx == null ? 0 : ctx.ParamB;

		if (mod < 2 || mod > 49)
		{
			return XyFuncStatus.Fail("属性模数" + mod + "不在范围(2 - 49)内,请调整.");
		}
		int maxDiff = 49 / mod - 1;
		if (maxDiff < 0) maxDiff = 0;
		if (diff < 0 || diff > maxDiff)
		{
			return XyFuncStatus.Fail("属性模数为" + mod + ",号码差别只能在在范围(0 - " + maxDiff + ")内,请调整.");
		}

		int baseSize = 49 / mod;
		int rest = 49 % mod;
		int[] size = new int[mod];
		for (int i = 0; i < mod; i++) size[i] = baseSize + (i < rest ? 1 : 0);

		char nameChar = (char)('A' + mod - 1);
		char[] nm = { nameChar, nameChar, nameChar };

		int[] pool = new int[49];
		for (int i = 0; i < 49; i++) pool[i] = i + 1;

		Random rnd = new Random(Environment.TickCount ^ (mod * 131 + diff * 17));
		List<List<int>> accepted = new List<List<int>>();

		StringBuilder sb = new StringBuilder();
		sb.Append("生成随机属性的条件:属性模数为").Append(mod)
		  .Append(",属性值间").Append(diff).Append("个号码差别:").Append(NL);

		int found = 0;
		int tries = 0;
		while (found < WantCount && tries < MaxTries)
		{
			tries++;
			for (int i = pool.Length - 1; i > 0; i--)
			{
				int j = rnd.Next(i + 1);
				int t = pool[i];
				pool[i] = pool[j];
				pool[j] = t;
			}
			List<int>[] groups = new List<int>[mod];
			int k = 0;
			for (int g = 0; g < mod; g++)
			{
				groups[g] = new List<int>(size[g]);
				for (int c = 0; c < size[g]; c++) groups[g].Add(pool[k++]);
				groups[g].Sort();
			}
			if (!PassDiff(accepted, groups, diff)) continue;

			found++;
			if (found > 1) NextName(nm);
			string name = new string(nm);

			sb.Append("找到第").Append(found).Append("个属性").Append(NL);
			sb.Append("-----------").Append(name).Append(" 属性表-----------").Append(NL);
			for (int g = 0; g < mod; g++)
			{
				sb.Append(name).Append((g + 1).ToString("00")).Append('‖');
				for (int c = 0; c < groups[g].Count; c++)
				{
					sb.Append(groups[g][c].ToString("00")).Append(',');
				}
				sb.Append(NL);
				accepted.Add(groups[g]);
			}
			sb.Append(NL);
		}

		if (found == 0)
		{
			sb.Append("尝试 ").Append(MaxTries).Append(" 次没有找到满足「号码差别 ").Append(diff)
			  .Append("」的属性,请把参数B 调小.").Append(NL);
			return sb.ToString();
		}
		sb.Append("获得了").Append(found).Append("个属性");
		if (found < WantCount)
		{
			sb.Append("(尝试 ").Append(tries).Append(" 次后停止)");
		}
		sb.Append(",属性表见上.").Append(NL);
		return sb.ToString();
	}

	/// <summary>原版 55009：名字末位 A..Z 递增，溢出往前进位。</summary>
	private static void NextName(char[] nm)
	{
		if (++nm[2] > 'Z')
		{
			nm[2] = 'A';
			if (++nm[1] > 'Z')
			{
				nm[1] = 'A';
				if (++nm[0] > 'Z') nm[0] = 'A';
			}
		}
	}

	/// <summary>
	/// 原版 JudgeHaomachaShuxingvalue（55094）：任意两组号码之间，共同号码数 fit，
	/// 两组较小 size - fit 就是「不一致的号码数」，必须 >= 号码差别。
	/// </summary>
	private static bool PassDiff(List<List<int>> accepted, List<int>[] cur, int diff)
	{
		for (int a = 0; a < accepted.Count; a++)
		{
			List<int> root = accepted[a];
			for (int c = 0; c < cur.Length; c++)
			{
				List<int> now = cur[c];
				int fit = 0;
				for (int i = 0; i < root.Count; i++)
				{
					if (now.Contains(root[i])) fit++;
				}
				int smaller = Math.Min(root.Count, now.Count);
				if (smaller - fit < diff) return false;
			}
		}
		return true;
	}
}

// =====================================================================================
// IXyFunc 注册（反射自动发现）。每个功能一个类，Name 与 WindowSpecs 里的功能名一致；
// 带 (1)/(2) 后缀的功能另挂一个无后缀别名（界面取名字时会去掉后缀）。
// =====================================================================================

/// <summary>删除少于A的行(1) —— MakeXy4DeleteRow 26689。</summary>
public sealed class Xy4DeleteFewRowsFunc : IXyFunc
{
	public string Name { get { return "删除少于A的行(1)"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.DeleteFewRows(ctx); }
}

/// <summary>删除少于A的行 —— 无后缀别名。</summary>
public sealed class Xy4DeleteFewRowsAlias : IXyFunc
{
	public string Name { get { return "删除少于A的行"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.DeleteFewRows(ctx); }
}

/// <summary>删除括号 —— MakeXy4DeleteKuohao 26754。</summary>
public sealed class Xy4DeleteBracketsFunc : IXyFunc
{
	public string Name { get { return "删除括号"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.DeleteBrackets(ctx); }
}

/// <summary>过滤号码 —— MakeXy4Guolu 26813。</summary>
public sealed class Xy4FilterNumbersFunc : IXyFunc
{
	public string Name { get { return "过滤号码"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.FilterNumbers(ctx); }
}

/// <summary>过滤属性 —— MakeXy4GuoluShuxing 26912。</summary>
public sealed class Xy4FilterAttrsFunc : IXyFunc
{
	public string Name { get { return "过滤属性"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.FilterAttrs(ctx); }
}

/// <summary>属性表 —— MakeXy4Shuxinglist 34674。</summary>
public sealed class Xy4AttrTableFunc : IXyFunc
{
	public string Name { get { return "属性表"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.AttrTable(ctx); }
}

/// <summary>全属性 —— 同一 builder 列出 25 个类的属性表。</summary>
public sealed class Xy4AllAttrTableFunc : IXyFunc
{
	public string Name { get { return "全属性"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.AllAttrTable(ctx); }
}

/// <summary>近期统计(1) —— MakeXy4JinqiTongji 34579。</summary>
public sealed class Xy4RecentStatsFunc : IXyFunc
{
	public string Name { get { return "近期统计(1)"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.RecentStats(ctx); }
}

/// <summary>近期统计 —— 无后缀别名。</summary>
public sealed class Xy4RecentStatsAlias : IXyFunc
{
	public string Name { get { return "近期统计"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.RecentStats(ctx); }
}

/// <summary>连中极限(1) —— MakeXy4LianzhongJixian 44000。</summary>
public sealed class Xy4StreakHitFunc : IXyFunc
{
	public string Name { get { return "连中极限(1)"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.StreakLimit(ctx, true); }
}

/// <summary>连中极限 —— 无后缀别名。</summary>
public sealed class Xy4StreakHitAlias : IXyFunc
{
	public string Name { get { return "连中极限"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.StreakLimit(ctx, true); }
}

/// <summary>连错极限(1) —— MakeXy4LiancuoJixian 44145。</summary>
public sealed class Xy4StreakMissFunc : IXyFunc
{
	public string Name { get { return "连错极限(1)"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.StreakLimit(ctx, false); }
}

/// <summary>连错极限 —— 无后缀别名。</summary>
public sealed class Xy4StreakMissAlias : IXyFunc
{
	public string Name { get { return "连错极限"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.StreakLimit(ctx, false); }
}

/// <summary>历史同出(1) —— MakeXy4LishiTongchu 27329。</summary>
public sealed class Xy4HistorySameFunc : IXyFunc
{
	public string Name { get { return "历史同出(1)"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.HistorySame(ctx); }
}

/// <summary>历史同出 —— 无后缀别名。</summary>
public sealed class Xy4HistorySameAlias : IXyFunc
{
	public string Name { get { return "历史同出"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.HistorySame(ctx); }
}

/// <summary>号码换属性 —— MakeXy4HaomaToShuxing 27456。</summary>
public sealed class Xy4HaomaToShuxingFunc : IXyFunc
{
	public string Name { get { return "号码换属性"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.HaomaToShuxing(ctx); }
}

/// <summary>属性换号码 —— MakeXy4ShuxingToHaoma 34456。</summary>
public sealed class Xy4ShuxingToHaomaFunc : IXyFunc
{
	public string Name { get { return "属性换号码"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.ShuxingToHaoma(ctx); }
}

/// <summary>生肖换肖位 —— MakeXy4ShengxiaoToXiaowei 34360。</summary>
public sealed class Xy4ShengxiaoToXiaoweiFunc : IXyFunc
{
	public string Name { get { return "生肖换肖位"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.ShengxiaoToXiaowei(ctx); }
}

/// <summary>不规则号码统计 —— MakeXy4Tongji 43502 / MakeXy4NewHaomaTongji 43588。</summary>
public sealed class Xy4IrregularStatsFunc : IXyFunc
{
	public string Name { get { return "不规则号码统计"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.IrregularStats(ctx); }
}

/// <summary>生成随机属性(2) —— MakeXy4ShengchengShuijiShuxing 54863。</summary>
public sealed class Xy4RandomAttrFunc : IXyFunc
{
	public string Name { get { return "生成随机属性(2)"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.RandomAttr(ctx); }
}

/// <summary>生成随机属性 —— 无后缀别名。</summary>
public sealed class Xy4RandomAttrAlias : IXyFunc
{
	public string Name { get { return "生成随机属性"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.RandomAttr(ctx); }
}

/// <summary>单属性号码统计 —— MakeXy4DanshuxingHaomaTongji 43807（方案执行器窗口4 case 5）。
/// 窗口4 功能下拉里没有这一项（原版说明书也只列了 15 个），所以只做注册表功能，
/// 由方案执行器按名字调用。</summary>
public sealed class Xy4SingleAttrStatsFunc : IXyFunc
{
	public string Name { get { return "单属性号码统计"; } }
	public string Run(XyFuncContext ctx) { return XyWindow4Ops.SingleAttrStats(ctx); }
}