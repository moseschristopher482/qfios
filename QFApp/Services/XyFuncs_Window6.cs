using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

// 窗口6 · 分组功能 —— 逐条对照 Dth742 BaseData.cpp 移植（GBK 源码行号见各函数注释）
//   求值方式三种：
//     GetXy2GongshiTiqu     34892  逍遥：Σ % 公式类模数
//     GetXy2GongshiTiquMs   35432  球模：Σ % 49 得号码，再取该类下该号码的属性值
//     GetXy2GongshiTiquDz   35171  区域：逍遥结果 ± 左右界（按模数环绕）
//   分组提取主体：
//     MakeXy6NewFenzuTiqu   58242  （窗口61 结果框 / 指定文件）
//     CalXy6NewFenzuTiqu    58337  （每期统计 → HebinXyDuoleixingTongji 合并 → 提取 → 累计）
//     MakeXy6MuluTongweiTiqu 45187 （目录：逐个文件累加）
//     MakeXy6FileFenzu      45014  （文件分组：把公式文本分成若干文件）
//     HuodeXy6WenbenTongweiData 45610（文本同位提取：按 [FALSxxxx] 分块还原每期统计再提取）
//   提取条件：
//     GetTiquZuheTiaojian   55248  （「且」同行、「或」分行，名称+比较符+数字）
//     TiquXyZuhe* 55644~57752    18 个条件本体
//   输出/合并：
//     ShowXyTongjiShuju     37570   〖N次〗:取值, (N码)
//     ShowXyBufenTongjiShuju 37499  只显示被提取的项，★/☆ 标本期开出
//     HebinXyDuoleixingTongji 42821 多公式类合并（统一折算成号码）
//     BuzouTiquDataShangchuan 41597 跨组累计（折算成号码后相加）

/// <summary>一条提取条件（原版 ZUHE_GONGSHI_TIAOXUAN）。</summary>
internal sealed class Xy6Tiaojian
{
	/// <summary>条件类型 1..19（g_TiquZuheInDataCenter 的功能代码）。</summary>
	public int Type;

	/// <summary>对比模式：1= 2&gt; 3&lt; 4&lt;&gt; 5&gt;= 6&lt;=。</summary>
	public int Mode;

	/// <summary>对比数据（期数/次数/位数）。</summary>
	public int Data;
}

/// <summary>一期的组内统计（原版 XIAZHU：m_nfield[1..模] 次数，另带期次/方向/公式类）。</summary>
internal sealed class Xy6Rec
{
	public int Cls;
	public int Mod;
	public int Period;
	public int[] Count = new int[50];
	public int[] Drawn = new int[0];
}

/// <summary>提取条件文本解析与显示 —— GetTiquZuheTiaojian 55248 / GetDantiaoZuheText 55492。</summary>
internal static class Xy6Zuhe
{
	/// <summary>19 个条件名（顺序=条件类型 1..19）。</summary>
	public static readonly string[] Names =
	{
		"定位", "绝对定位", "次数", "最高定位", "最高绝对定位", "平均次", "同位", "最高同位",
		"绝对同位", "同次", "近期次数范围", "近期定位出最多", "近期定位出最少", "项数限制",
		"最低同位", "最低绝对同位", "最高绝对同位", "留全行", "有同位"
	};

	/// <summary>该条件可用的比较模式个数（源码 g_TiquZuheInDataCenter 的第二列）。</summary>
	public static int ModeCount(int type)
	{
		if (type >= 1 && type <= 3) return 6;
		if (type == 14) return 1;
		return 2;
	}

	public static int TypeOf(string name)
	{
		for (int i = 0; i < Names.Length; i++)
		{
			if (string.Equals(Names[i], name, StringComparison.Ordinal)) return i + 1;
		}
		return 0;
	}

	/// <summary>上一次 Parse 里认不出来的条件片段（按线程隔离，供调用方提示，不再静默丢弃）。</summary>
	[ThreadStatic]
	private static List<string> _unknown;

	public static List<string> LastUnknown
	{
		get
		{
			if (_unknown == null) _unknown = new List<string>();
			return _unknown;
		}
	}

	public static string ModeText(int mode)
	{
		switch (mode)
		{
			case 1: return "=";
			case 2: return ">";
			case 3: return "<";
			case 4: return "<>";
			case 5: return ">=";
			case 6: return "<=";
			default: return "?";
		}
	}

	/// <summary>单条条件文本：定位=3 / 绝对同位&lt;&gt;2。</summary>
	public static string Text(Xy6Tiaojian c)
	{
		if (c == null || c.Type < 1 || c.Type > 19) return "";
		return Names[c.Type - 1] + ModeText(c.Mode) + c.Data;
	}

	/// <summary>整个组合条件文本：同行「且」、分行「或」。</summary>
	public static string Text(List<List<Xy6Tiaojian>> lines)
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < lines.Count; i++)
		{
			if (i > 0) sb.Append(" 或 ");
			for (int k = 0; k < lines[i].Count; k++)
			{
				if (k > 0) sb.Append(" 且 ");
				sb.Append(Text(lines[i][k]));
			}
		}
		return sb.ToString();
	}

	/// <summary>
	/// 解析提取条件文本 —— GetTiquZuheTiaojian 55248。
	/// 规则照源码：名称后跟比较符（= &gt; &lt; &lt;&gt; &gt;= &lt;=）再跟数字；空格分项；
	/// 「且」同一条（AND），「或」新起一条（OR）；名称不认识或数字缺省的条件整条丢弃；
	/// 最后把「留全行」挪到行末、再把「项数限制」挪到最末（源码 55400~55479）。
	/// </summary>
	public static List<List<Xy6Tiaojian>> Parse(string text)
	{
		List<List<Xy6Tiaojian>> result = ParseCore(text);
		if (result.Count > 0) return result;
		// 乱码兜底：文本本身是「UTF-8 中文被按 GBK 解」的乱码时，条名对不上 Names，
		// 这里把整段按 GBK 编回字节再按 UTF-8 解一次（规则见 XyFanText.TryRepairMojibake）。
		// 「数据中心组合处理」的条件文本走的就是这里，纠正之后才解析得出「条件名>=数值」。
		string fixedText = XyFanText.RepairMojibakeText(text);
		if (!string.IsNullOrEmpty(fixedText) && !string.Equals(fixedText, text, StringComparison.Ordinal))
		{
			List<List<Xy6Tiaojian>> fixedResult = ParseCore(fixedText);
			if (fixedResult.Count > 0)
			{
				LastUnknown.Clear();
				return fixedResult;
			}
		}
		return result;
	}

	/// <summary>Parse 的本体（不做乱码兜底，避免递归）。</summary>
	private static List<List<Xy6Tiaojian>> ParseCore(string text)
	{
		List<List<Xy6Tiaojian>> result = new List<List<Xy6Tiaojian>>();
		LastUnknown.Clear();
		if (string.IsNullOrEmpty(text)) return result;
		string s = text.Replace("\r", " ").Replace("\n", " ").Replace("（", "(").Replace("）", ")");
		string[] orParts = s.Split(new[] { "或" }, StringSplitOptions.None);
		foreach (string orPart in orParts)
		{
			List<Xy6Tiaojian> line = new List<Xy6Tiaojian>();
			foreach (string andPart in orPart.Split(new[] { "且" }, StringSplitOptions.None))
			{
				Xy6Tiaojian c = ParseOne(andPart);
				if (c != null) line.Add(c);
				else
				{
					string u = (andPart ?? "").Trim();
					if (u.Length > 0) LastUnknown.Add(u);
				}
			}
			if (line.Count == 0) continue;
			Normalize(line, 18);
			Normalize(line, 14);
			result.Add(line);
		}
		return result;
	}

	/// <summary>把 type 条件挪到行末，多余的同类型条件删掉（源码 55400~55479 的规范动作）。</summary>
	private static void Normalize(List<Xy6Tiaojian> line, int type)
	{
		int keep = -1;
		for (int i = line.Count - 1; i >= 0; i--)
		{
			if (line[i].Type != type) continue;
			if (keep < 0) keep = i;
			else
			{
				line.RemoveAt(i);
				keep--;
			}
		}
		if (keep < 0 || keep >= line.Count - 1) return;
		Xy6Tiaojian tmp = line[keep];
		line[keep] = line[line.Count - 1];
		line[line.Count - 1] = tmp;
	}

	private static Xy6Tiaojian ParseOne(string piece)
	{
		string t = (piece ?? "").Trim();
		if (t.Length == 0) return null;
		int cut = -1;
		for (int i = 0; i < t.Length; i++)
		{
			char ch = t[i];
			if (ch == '=' || ch == '<' || ch == '>') { cut = i; break; }
		}
		if (cut <= 0) return null;

		string name = t.Substring(0, cut).Trim();
		string opText;
		if (cut + 1 < t.Length &&
			((t[cut] == '<' && (t[cut + 1] == '>' || t[cut + 1] == '=')) ||
			 (t[cut] == '>' && t[cut + 1] == '=')))
		{
			opText = t.Substring(cut, 2);
		}
		else
		{
			opText = t.Substring(cut, 1);
		}

		int mode = 0;
		if (opText == "=") mode = 1;
		else if (opText == ">") mode = 2;
		else if (opText == "<") mode = 3;
		else if (opText == "<>") mode = 4;
		else if (opText == ">=") mode = 5;
		else if (opText == "<=") mode = 6;
		if (mode == 0) return null;

		int type = TypeOf(name);
		if (type == 0) return null;

		int p = cut + opText.Length;
		int data = 0;
		bool any = false;
		while (p < t.Length && t[p] >= '0' && t[p] <= '9')
		{
			data = data * 10 + (t[p] - '0');
			p++;
			any = true;
		}
		if (!any) return null;
		if (data < 0) data = 0;

		int modes = ModeCount(type);
		if (modes == 1) mode = 1;
		else if (modes == 2)
		{
			if (mode == 2 || mode == 3) mode = 1;
			else if (mode == 5 || mode == 6) mode = 4;
		}

		Xy6Tiaojian c = new Xy6Tiaojian();
		c.Type = type;
		c.Mode = mode;
		c.Data = data;
		return c;
	}
}

/// <summary>18 个提取条件本体 —— TiquXyZuhe* 55644~57752。</summary>
internal static class Xy6Tiqu
{
	// ---------- 基础比较 ----------

	private static bool Cmp(int a, int mode, int b)
	{
		switch (mode)
		{
			case 1: return a == b;
			case 2: return a > b;
			case 3: return a < b;
			case 4: return a != b;
			case 5: return a >= b;
			case 6: return a <= b;
			default: return false;
		}
	}

	/// <summary>本期次数是否全都一样（源码每处的 nMaxRow 判断，全一样就没有定位/次数可用）。</summary>
	private static bool AllSame(int[] cnt, int mod)
	{
		for (int v = 2; v <= mod; v++)
		{
			if (cnt[v] != cnt[1]) return false;
		}
		return true;
	}

	/// <summary>定位（GetXyDingweiSpecialNo 31131）：次数去重升序后所在序号，并列同位次；全一样返回 null。</summary>
	private static int[] DingweiRank(int mod, int[] cnt)
	{
		if (AllSame(cnt, mod)) return null;
		List<int> sorted = new List<int>();
		for (int v = 1; v <= mod; v++)
		{
			if (!sorted.Contains(cnt[v])) sorted.Add(cnt[v]);
		}
		sorted.Sort();
		// 教程：定位编号按次数从「小」到「大」从 1 开始编，1 = 最低位。次数相同共享同一编号。
		int[] rank = new int[50];
		for (int v = 1; v <= mod; v++) rank[v] = sorted.IndexOf(cnt[v]) + 1;
		return rank;
	}

	/// <summary>绝对定位（GetXyJueduiDingweiSpecialNo 31182）：按 次数*100+值 全序排，名次唯一。</summary>
	private static int[] JueduiRank(int mod, int[] cnt)
	{
		// 共同前提（规格表十三/十六/十九/二十二/二十三）：最大次数必须大于最小次数，
		// 全一样就没有「最高/最低/同位」可言 —— 与 DingweiRank 保持一致，直接不判断。
		if (AllSame(cnt, mod)) return null;
		bool any = false;
		for (int v = 1; v <= mod; v++)
		{
			if (cnt[v] > 0) { any = true; break; }
		}
		if (!any) return null;
		List<int> keys = new List<int>();
		for (int v = 1; v <= mod; v++) keys.Add(cnt[v] * 100 + v);
		keys.Sort();
		int[] rank = new int[50];
		for (int v = 1; v <= mod; v++) rank[v] = keys.IndexOf(cnt[v] * 100 + v) + 1;
		return rank;
	}

	/// <summary>
	/// 平均次距离名次（GetXyPingjunciJuli 31068）：
	/// 按教程口径排序 —— 距离 = |次数*100 - 平均值*100| 升序；距离相同时「次数小的排前面」；
	/// 次数相同（距离必然相同）的两个值并列同名次。1 = 最接近平均值。
	/// </summary>
	private static int[] PingjunciRank(int mod, int[] cnt)
	{
		int[] dw = DingweiRank(mod, cnt);
		if (dw == null) return null;
		long sum = 0;
		for (int v = 1; v <= mod; v++) sum += cnt[v];
		long avg;
		if (sum > 10000000) avg = (sum / mod) * 100;
		else avg = (sum * 100) / mod;
		// 键 = 距离 * 2^20 + 次数：先比距离；距离相同再比次数（教程「次数小的排前面」）。
		// 不能像原来那样把「定位编号」直接加到距离上 —— 定位差最多可盖过 1 次距离差，
		// 会把「距离更近但次数更大」的值排到前面去。
		const long Scale = 1 << 20;
		List<long> keys = new List<long>();
		for (int v = 1; v <= mod; v++)
		{
			long d = Math.Abs((long)cnt[v] * 100 - avg);
			keys.Add(d * Scale + cnt[v]);
		}
		List<long> distinct = new List<long>();
		for (int i = 0; i < keys.Count; i++)
		{
			if (!distinct.Contains(keys[i])) distinct.Add(keys[i]);
		}
		distinct.Sort();
		int[] rank = new int[50];
		for (int v = 1; v <= mod; v++) rank[v] = distinct.IndexOf(keys[v - 1]) + 1;
		return rank;
	}

	private static int MaxRank(int[] rank, int mod)
	{
		int max = 0;
		for (int v = 1; v <= mod; v++) if (rank[v] > max) max = rank[v];
		return max;
	}

	/// <summary>取最近 data 期（不含本期）—— 要求同公式类且期次连续（源码 m_nfield[52] 的判断）。</summary>
	private static bool Window(List<Xy6Rec> root, int data, out List<Xy6Rec> win, out Xy6Rec cur)
	{
		win = new List<Xy6Rec>();
		cur = null;
		if (root == null || root.Count < 2) return false;
		int n = root.Count - 1;
		if (data <= 0 || data > n) return false;
		cur = root[n];
		for (int t = n - data; t < n; t++)
		{
			Xy6Rec r = root[t];
			if (r.Cls != cur.Cls || r.Mod != cur.Mod) return false;
			if (r.Period != cur.Period - (n - t)) return false;
			win.Add(r);
		}
		return true;
	}

	private static bool Mark(int[] mask, int v, ref int ret)
	{
		mask[v] = 1;
		ret++;
		return true;
	}

	// ---------- 1 定位 ----------
	public static int TiquDingwei(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		if (root == null || root.Count == 0) return 0;
		Xy6Rec cur = root[root.Count - 1];
		int mod = cur.Mod;
		if (mod <= 0) return 0;
		int[] rank = DingweiRank(mod, cur.Count);
		if (rank == null) return 0;
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			if (Cmp(rank[v], mode, data)) Mark(mask, v, ref ret);
		}
		if (Environment.GetEnvironmentVariable("QFAPP_DW") == "1")
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			for (int q = 1; q <= mod; q++) sb.Append(cur.Count[q]).Append(q < mod ? "," : "");
			Console.Error.WriteLine("[dw] mode=" + mode + " data=" + data + " 选中=" + ret + " 次数=" + sb);
		}
		return ret;
	}

	// ---------- 2 绝对定位 ----------
	public static int TiquJueduiDingwei(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		if (root == null || root.Count == 0) return 0;
		Xy6Rec cur = root[root.Count - 1];
		int mod = cur.Mod;
		if (mod <= 0) return 0;
		int[] rank = JueduiRank(mod, cur.Count);
		if (rank == null) return 0;
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			if (Cmp(rank[v], mode, data)) Mark(mask, v, ref ret);
		}
		return ret;
	}

	// ---------- 3 次数 ----------
	public static int TiquCishu(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		if (root == null || root.Count == 0) return 0;
		Xy6Rec cur = root[root.Count - 1];
		int mod = cur.Mod;
		if (mod <= 0) return 0;
		if (AllSame(cur.Count, mod)) return 0;
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			if (Cmp(cur.Count[v], mode, data)) Mark(mask, v, ref ret);
		}
		return ret;
	}

	// ---------- 4 最高N个定位 ----------
	public static int TiquZuigaoNDingwei(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		if (root == null || root.Count == 0) return 0;
		Xy6Rec cur = root[root.Count - 1];
		int mod = cur.Mod;
		if (mod <= 0 || data <= 0 || data >= 50) return 0;
		int[] rank = DingweiRank(mod, cur.Count);
		if (rank == null) return 0;
		int nRow = MaxRank(rank, mod) - data;
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			bool ok = mode == 1 ? rank[v] > nRow : rank[v] <= nRow;
			if (ok) Mark(mask, v, ref ret);
		}
		return ret;
	}

	// ---------- 5 最高N个绝对定位 ----------
	public static int TiquZuigaoNJueduiDingwei(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		if (root == null || root.Count == 0) return 0;
		Xy6Rec cur = root[root.Count - 1];
		int mod = cur.Mod;
		if (mod <= 0 || data <= 0 || data >= 50) return 0;
		int[] rank = JueduiRank(mod, cur.Count);
		if (rank == null) return 0;
		int nRow = mod - data;
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			bool ok = mode == 1 ? rank[v] > nRow : rank[v] <= nRow;
			if (ok) Mark(mask, v, ref ret);
		}
		if (Environment.GetEnvironmentVariable("QFAPP_DW") == "1")
		{
			try
			{
				StringBuilder sb = new StringBuilder();
				for (int v = 1; v <= mod; v++)
				{
					sb.Append(v.ToString("00")).Append(":c").Append(cur.Count[v]).Append("/r").Append(rank[v])
					  .Append(rank[v] > nRow ? "*" : "").Append(' ');
				}
				System.Console.Error.WriteLine("[最高绝对定位] data=" + data + " mod=" + mod + " nRow=" + nRow
					+ " mode=" + mode + " 标记=" + ret + "  " + sb.ToString());
			}
			catch
			{
			}
		}
		return ret;
	}

	// ---------- 6 平均次 ----------
	public static int TiquPingjunci(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		if (root == null || root.Count == 0) return 0;
		Xy6Rec cur = root[root.Count - 1];
		int mod = cur.Mod;
		if (mod <= 0 || data <= 0 || data >= 50) return 0;
		int[] rank = PingjunciRank(mod, cur.Count);
		if (rank == null) return 0;
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			bool ok = mode == 1 ? rank[v] <= data : rank[v] > data;
			if (ok) Mark(mask, v, ref ret);
		}
		return ret;
	}

	// ---------- 7 同位 ----------
	public static int TiquTongwei(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		List<Xy6Rec> win;
		Xy6Rec cur;
		if (!Window(root, data, out win, out cur)) return 0;
		int mod = cur.Mod;
		int[] rankCur = DingweiRank(mod, cur.Count);
		if (rankCur == null) return 0;
		int[] hit = new int[50];
		for (int i = 0; i < win.Count; i++)
		{
			Xy6Rec r = win[i];
			int[] rk = DingweiRank(mod, r.Count);
			if (rk == null) return 0;
			bool[] used = new bool[mod + 1];
			for (int k = 0; k < r.Drawn.Length; k++)
			{
				int dv = r.Drawn[k];
				if (dv < 1 || dv > mod) continue;
				int p = rk[dv];
				if (p >= 1 && p <= mod && !used[p])
				{
					used[p] = true;
					hit[p]++;
				}
			}
		}
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			int p = rankCur[v];
			if (p < 1 || p > mod) continue;
			bool ok = mode == 1 ? hit[p] >= data : hit[p] < data;
			if (ok) Mark(mask, v, ref ret);
		}
		return ret;
	}

	// ---------- 8 最高同位 ----------
	public static int TiquZuigaoTongwei(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		List<Xy6Rec> win;
		Xy6Rec cur;
		if (!Window(root, data, out win, out cur)) return 0;
		int mod = cur.Mod;
		int[] rankCur = DingweiRank(mod, cur.Count);
		if (rankCur == null) return 0;
		int total = 0;
		for (int i = 0; i < win.Count; i++)
		{
			Xy6Rec r = win[i];
			int[] rk = DingweiRank(mod, r.Count);
			if (rk == null) return 0;
			int mx = MaxRank(rk, mod);
			for (int k = 0; k < r.Drawn.Length; k++)
			{
				int dv = r.Drawn[k];
				if (dv < 1 || dv > mod) continue;
				if (rk[dv] == mx) { total++; break; }
			}
		}
		bool go = mode == 1 ? total >= data : total < data;
		if (!go) return 0;
		int mxCur = MaxRank(rankCur, mod);
		if (mxCur <= 0 || mxCur > mod) return 0;
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			if (rankCur[v] == mxCur) Mark(mask, v, ref ret);
		}
		return ret;
	}

	// ---------- 9 绝对同位 ----------
	public static int TiquJueduiTongwei(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		List<Xy6Rec> win;
		Xy6Rec cur;
		if (!Window(root, data, out win, out cur)) return 0;
		int mod = cur.Mod;
		int[] rankCur = JueduiRank(mod, cur.Count);
		if (rankCur == null) return 0;
		int[] hit = new int[50];
		for (int i = 0; i < win.Count; i++)
		{
			Xy6Rec r = win[i];
			int[] rk = JueduiRank(mod, r.Count);
			if (rk == null) return 0;
			// 同一期里多个号码可能落在同一编号上（号码换算属性值时重复），
			// 每期对同一位置只算一次，才能和「连续 N 期都在这一位」的阈值比较。
			bool[] used = new bool[mod + 1];
			for (int k = 0; k < r.Drawn.Length; k++)
			{
				int dv = r.Drawn[k];
				if (dv < 1 || dv > mod) continue;
				int p = rk[dv];
				if (p >= 1 && p <= mod && !used[p])
				{
					used[p] = true;
					hit[p]++;
				}
			}
		}
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			int p = rankCur[v];
			if (p < 1 || p > mod) continue;
			bool ok = mode == 1 ? hit[p] >= data : hit[p] < data;
			if (ok) Mark(mask, v, ref ret);
		}
		return ret;
	}

	// ---------- 10 同次 ----------
	public static int TiquTongci(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		List<Xy6Rec> win;
		Xy6Rec cur;
		if (!Window(root, data, out win, out cur)) return 0;
		int mod = cur.Mod;
		if (AllSame(cur.Count, mod)) return 0;   // 共同前提：本期最大次数必须大于最小次数
		List<int> buckets = Xy56.DistinctSorted(cur.Count, mod);
		int nMaxCi = buckets.Count;
		if (nMaxCi <= 0) return 0;
		int[] hit = new int[nMaxCi];
		for (int i = 0; i < win.Count; i++)
		{
			Xy6Rec r = win[i];
			bool[] used = new bool[nMaxCi];
			for (int k = 0; k < r.Drawn.Length; k++)
			{
				int dv = r.Drawn[k];
				if (dv < 1 || dv > mod) continue;
				int idx = buckets.IndexOf(r.Count[dv]);
				if (idx < 0 || used[idx]) continue;
				used[idx] = true;
				hit[idx]++;
			}
		}
		int ret = 0;
		for (int idx = 0; idx < nMaxCi; idx++)
		{
			bool ok = mode == 1 ? hit[idx] >= data : hit[idx] < data;
			if (!ok) continue;
			for (int v = 1; v <= mod; v++)
			{
				if (cur.Count[v] == buckets[idx]) Mark(mask, v, ref ret);
			}
		}
		return ret;
	}

	// ---------- 11 近期次数范围 ----------
	public static int TiquNqiCishuFanwei(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		List<Xy6Rec> win;
		Xy6Rec cur;
		if (!Window(root, data, out win, out cur)) return 0;
		int mod = cur.Mod;
		if (AllSame(cur.Count, mod)) return 0;   // 共同前提：本期最大次数必须大于最小次数
		int nMinCi = -1;
		int nMaxCi = -1;
		for (int i = 0; i < win.Count; i++)
		{
			Xy6Rec r = win[i];
			if (AllSame(r.Count, mod)) continue;
			for (int k = 0; k < r.Drawn.Length; k++)
			{
				int dv = r.Drawn[k];
				if (dv < 1 || dv > mod) continue;
				int c = r.Count[dv];
				if (nMinCi < 0)
				{
					nMinCi = c;
					nMaxCi = c;
				}
				else if (nMaxCi < c) nMaxCi = c;
				else if (nMinCi > c) nMinCi = c;
			}
		}
		if (nMinCi < 0) return 0;
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			int c = cur.Count[v];
			bool ok = mode == 1 ? (c >= nMinCi && c <= nMaxCi) : (c < nMinCi || c > nMaxCi);
			if (ok) Mark(mask, v, ref ret);
		}
		return ret;
	}

	// ---------- 12/13 近期定位出最多 / 最少 ----------
	public static int TiquJinqiDingwei(List<Xy6Rec> root, int mode, int data, int[] mask, bool zhuiduo)
	{
		List<Xy6Rec> win;
		Xy6Rec cur;
		if (!Window(root, data, out win, out cur)) return 0;
		int mod = cur.Mod;
		int[] rankCur = DingweiRank(mod, cur.Count);
		if (rankCur == null) return 0;
		int[] hit = new int[50];
		for (int i = 0; i < win.Count; i++)
		{
			Xy6Rec r = win[i];
			if (AllSame(r.Count, mod)) continue;
			int[] rk = DingweiRank(mod, r.Count);
			if (rk == null) continue;
			for (int k = 0; k < r.Drawn.Length; k++)
			{
				int dv = r.Drawn[k];
				if (dv < 1 || dv > mod) continue;
				int p = rk[dv];
				if (p >= 1 && p <= mod) hit[p]++;
			}
		}
		int mx = hit[1];
		int mn = hit[1];
		for (int v = 2; v <= mod; v++)
		{
			if (mx < hit[v]) mx = hit[v];
			else if (mn > hit[v]) mn = hit[v];
		}
		if (mx <= mn) return 0;   // 源码 if(nMaxRow > nRow)
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			int p = rankCur[v];
			if (p < 1 || p > mod) continue;
			bool ok;
			if (zhuiduo) ok = mode == 1 ? hit[p] == mx : hit[p] < mx;
			else ok = mode == 1 ? hit[p] == mn : hit[p] > mn;
			if (ok) Mark(mask, v, ref ret);
		}
		return ret;
	}

	// ---------- 15/16/17 最低同位 / 最低绝对同位 / 最高绝对同位 ----------
	/// <summary>nTarget：1=最低位(=1)，-1=最高绝对位(=模数)。</summary>
	public static int TiquJiweiTongwei(List<Xy6Rec> root, int mode, int data, int[] mask, bool juedui, int nTarget)
	{
		List<Xy6Rec> win;
		Xy6Rec cur;
		if (!Window(root, data, out win, out cur)) return 0;
		int mod = cur.Mod;
		int[] rankCur = juedui ? JueduiRank(mod, cur.Count) : DingweiRank(mod, cur.Count);
		if (rankCur == null) return 0;
		int target = nTarget < 0 ? mod : nTarget;
		if (target < 1 || target > mod) return 0;
		int total = 0;
		for (int i = 0; i < win.Count; i++)
		{
			Xy6Rec r = win[i];
			int[] rk = juedui ? JueduiRank(mod, r.Count) : DingweiRank(mod, r.Count);
			if (rk == null) return 0;
			for (int k = 0; k < r.Drawn.Length; k++)
			{
				int dv = r.Drawn[k];
				if (dv < 1 || dv > mod) continue;
				if (rk[dv] == target) { total++; break; }
			}
		}
		bool go = mode == 1 ? total >= data : total < data;
		if (!go) return 0;
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			if (rankCur[v] == target) Mark(mask, v, ref ret);
		}
		return ret;
	}

	// ---------- 18 留全行 ----------
	/// <summary>
	/// TiquXyZuheLiuchuanhang 57652：按本期次数分组，同一次数里只要还有没被选中的项，
	/// 模式 1 就补全该次数的所有项，模式 4 就把该次数已选的项全删。
	/// </summary>
	public static void TiquLiuchuanhang(List<Xy6Rec> root, int mode, int[] cand, ref int weishu)
	{
		if (root == null || root.Count == 0 || weishu <= 0) return;
		Xy6Rec cur = root[root.Count - 1];
		int mod = cur.Mod;
		if (mod <= 0 || (mode != 1 && mode != 4)) return;

		// dwordArray = 已选中项的次数（升序去重）
		List<int> arr = new List<int>();
		for (int v = 1; v <= mod; v++)
		{
			if (cand[v] <= 0) continue;
			int c = cur.Count[v];
			if (!arr.Contains(c)) arr.Add(c);
		}
		arr.Sort();
		if (arr.Count == 0) return;

		int[] geshu = new int[arr.Count];
		int[] youxiao = new int[arr.Count];
		for (int v = 1; v <= mod; v++)
		{
			int idx = arr.IndexOf(cur.Count[v]);
			if (idx < 0) continue;
			geshu[idx]++;
			if (cand[v] > 0) youxiao[idx]++;
		}
		for (int i = 0; i < arr.Count; i++)
		{
			if (geshu[i] <= youxiao[i]) continue;
			for (int v = 1; v <= mod; v++)
			{
				if (cur.Count[v] != arr[i]) continue;
				if (mode == 1)
				{
					if (cand[v] < 1)
					{
						cand[v] = 1;
						weishu++;
					}
				}
				else
				{
					if (cand[v] > 0)
					{
						cand[v] = 0;
						weishu--;
					}
				}
			}
		}
	}

	// ---------- 19 有同位（不必连续） ----------
	public static int TiquYoutongwei(List<Xy6Rec> root, int mode, int data, int[] mask)
	{
		List<Xy6Rec> win;
		Xy6Rec cur;
		if (!Window(root, data, out win, out cur)) return 0;
		int mod = cur.Mod;
		int[] rankCur = DingweiRank(mod, cur.Count);
		if (rankCur == null) return 0;
		int[] hit = new int[50];
		for (int i = 0; i < win.Count; i++)
		{
			Xy6Rec r = win[i];
			int[] rk = DingweiRank(mod, r.Count);
			if (rk == null) return 0;
			for (int k = 0; k < r.Drawn.Length; k++)
			{
				int dv = r.Drawn[k];
				if (dv < 1 || dv > mod) continue;
				int p = rk[dv];
				if (p >= 1 && p <= mod) hit[p]++;
			}
		}
		int ret = 0;
		for (int v = 1; v <= mod; v++)
		{
			int p = rankCur[v];
			if (p < 1 || p > mod) continue;
			bool ok = mode == 1 ? hit[p] > 0 : hit[p] < 1;
			if (ok) Mark(mask, v, ref ret);
		}
		return ret;
	}

	/// <summary>按条件类型分派（1..13、15..17、19）；14/18 由调用方单独处理。</summary>
	public static int Apply(List<Xy6Rec> root, Xy6Tiaojian c, int[] mask)
	{
		switch (c.Type)
		{
			case 1: return TiquDingwei(root, c.Mode, c.Data, mask);
			case 2: return TiquJueduiDingwei(root, c.Mode, c.Data, mask);
			case 3: return TiquCishu(root, c.Mode, c.Data, mask);
			case 4: return TiquZuigaoNDingwei(root, c.Mode, c.Data, mask);
			case 5: return TiquZuigaoNJueduiDingwei(root, c.Mode, c.Data, mask);
			case 6: return TiquPingjunci(root, c.Mode, c.Data, mask);
			case 7: return TiquTongwei(root, c.Mode, c.Data, mask);
			case 8: return TiquZuigaoTongwei(root, c.Mode, c.Data, mask);
			case 9: return TiquJueduiTongwei(root, c.Mode, c.Data, mask);
			case 10: return TiquTongci(root, c.Mode, c.Data, mask);
			case 11: return TiquNqiCishuFanwei(root, c.Mode, c.Data, mask);
			case 12: return TiquJinqiDingwei(root, c.Mode, c.Data, mask, true);
			case 13: return TiquJinqiDingwei(root, c.Mode, c.Data, mask, false);
			case 15: return TiquJiweiTongwei(root, c.Mode, c.Data, mask, false, 1);
			case 16: return TiquJiweiTongwei(root, c.Mode, c.Data, mask, true, 1);
			case 17: return TiquJiweiTongwei(root, c.Mode, c.Data, mask, true, -1);
			case 19: return TiquYoutongwei(root, c.Mode, c.Data, mask);
			default: return 0;
		}
	}
}

/// <summary>分组提取引擎 —— CalXy6NewFenzuTiqu 58337 + GetXyDataCenterZuheResult 57892。</summary>
internal sealed class Xy6FenzuEngine
{
	public XyFuncContext Ctx;
	public int ModeJishuan;                                     // 0 逍遥 1 球模 2 区域
	public List<List<Xy6Tiaojian>> Tiaojian = new List<List<Xy6Tiaojian>>();
	public int[] Total = new int[50];                           // 汇总（按 TotalCls 的值空间，不是号码）
	/// <summary>
	/// 累计结果的公式类与模数 —— 源码 `xiazhuB.m_nfield[54]` / `m_NewShuxingDickDA1Xy[类].m_nTotal`。
	/// **初值 -1 = 还没有任何一组提取过**（源码 `xiazhuB = xiazhuResult` 且 `m_nfield[54] = -1`）。
	/// 第一组提取时整份采用它（BuzouTiquDataShangchuan 41606-41611），所以 Total 天然是
	/// **该类自己的值空间**（肖位类就是 1..12 的肖序），不是号码空间。
	/// 旧实现把每组提取都折算成号码再累加，`ShowTongji` 又按肖位类的名表逐项取名，
	/// 于是「肖序」被当成「号码」显示 —— 特围方案_副本 342..346 五期生肖整体错位就是这么来的。
	/// </summary>
	public int TotalCls = -1;
	public int TotalMod;
	public int GroupCur;                                        // 已处理组数
	public int GroupTiqu;                                       // 有提取的组数
	public int PerGroup;
	public int MaxGroup;
	public int Periods;
	public int PosBase;
	public bool ShowRoot;
	public bool ShowTiqu = true;
	public bool ShowResult = true;
	public string InitError = "";

	/// <summary>按界面参数准备（原版 m_anXy6Second[12]/[13]/[19]/[20]/[2]）。</summary>
	public bool Setup(List<FormulaParser.Formula> formulas, bool fenpei, int groupArg)
	{
		InitError = "";
		if (Ctx == null || Ctx.Rows == null || Ctx.Rows.Count == 0)
		{
			InitError = "开奖记录还没载入。";
			return false;
		}
		int end = Math.Max(0, Math.Min(Ctx.EndIndex, Ctx.Rows.Count - 1));
		int periods = Ctx.Terms;
		if (periods <= 0) periods = 1;
		if (periods > end) periods = end;                       // 源码 nQishuPanduan < nPosScroll
		if (periods <= 0)
		{
			InitError = "期次位置不对或者判断期数不对。";
			return false;
		}
		Periods = periods;
		PosBase = end - periods + 1;

		int n = formulas == null ? 0 : formulas.Count;
		if (n <= 0)
		{
			InitError = "输入框里没有可用的公式（每行一条）。";
			return false;
		}
		// 零头公式按教程舍弃（「所有的分组操作都是舍弃了零头的公式数，这样每组的公式数完全一样」）：
		// 每组条数 = 总数 / 组数（整数除法），RunGroups 只跑满员的 MaxGroup 组，
		// 余数 n - MaxGroup*PerGroup 条不属于任何组，不会塞进最后一组。
		if (fenpei)
		{
			PerGroup = groupArg;
			if (PerGroup <= 0) PerGroup = 1;
			MaxGroup = n / PerGroup;
		}
		else
		{
			MaxGroup = groupArg;
			if (MaxGroup <= 0) MaxGroup = 1;
			PerGroup = n / MaxGroup;
		}
		if (MaxGroup <= 0 || PerGroup <= 0)
		{
			InitError = string.Format("共{0}条公式，按当前分组设置分不出组（每组{1}条，{2}组）。", n, PerGroup, MaxGroup);
			return false;
		}
		return true;
	}

	/// <summary>TiquShezhiText 45538 的等价设置说明。</summary>
	public string ShezhiText()
	{
		StringBuilder sb = new StringBuilder();
		sb.Append("分析了").Append(Periods).Append("期数据");
		sb.Append("，共").Append(MaxGroup).Append("组，每组").Append(PerGroup).Append("条");
		sb.Append("，提取条件：").Append(Xy6Zuhe.Text(Tiaojian));
		return sb.ToString();
	}

	private int ClassOf(FormulaParser.Formula f)
	{
		int cls = -1;
		if (f != null && !string.IsNullOrEmpty(f.Tag)) cls = XyClassValue.IndexOf(f.Tag);
		if (cls < 0) cls = Ctx.ClassIdx;
		if (cls < 0 || cls >= XyClassValue.TotalCount) cls = 0;
		return cls;
	}

	/// <summary>一组公式按「每期统计」建记录 —— CalXy6NewFenzuTiqu 的 xiazhuTypeDA2 + HebinXyDuoleixingTongji。</summary>
	private List<Xy6Rec> BuildRecords(List<FormulaParser.Formula> group)
	{
		List<Xy6Rec> list = new List<Xy6Rec>(Periods);
		int[][] typeCount = new int[25][];
		bool[] typeUsed = new bool[25];
		for (int t = 0; t < Periods; t++)
		{
			int pos = PosBase + t;
			if (pos < 0 || pos >= Ctx.Rows.Count) return list;
			XyVerify.Row row = Ctx.Rows[pos];
			for (int c = 0; c < 25; c++)
			{
				typeUsed[c] = false;
				if (typeCount[c] != null) Array.Clear(typeCount[c], 0, typeCount[c].Length);
			}
			for (int fi = 0; fi < group.Count; fi++)
			{
				FormulaParser.Formula f = group[fi];
				if (f == null || f.Terms == null || f.Terms.Length == 0) continue;
				int cls = ClassOf(f);
				int mod = XyClassValue.ModOf(cls);
				if (mod <= 0) continue;
				int prevP = 0;
				int rowIdx = PosBase + t;
				if (rowIdx > 0 && rowIdx <= Ctx.Rows.Count && Ctx.Rows[rowIdx - 1] != null) prevP = Ctx.Rows[rowIdx - 1].Period;
				// 分组提取的公式值必须和查询内核算出来的一模一样（源码 58337 CalXy6NewFenzuTiqu
				// 调的就是 GetXy1GongshiValueText，和查询步骤同一个取值函数）。查询那边用的是
				// 该行真实的开奖 月/日（XyFuncs_Window1 W1Kit.Attrs）；这里原来写死 1,1，
				// 只要公式里出现「开奖月 / 开奖日」，分组统计出来的次数就和查询结果对不上。
				// 2026-12-11：统一走 XyVerify.ResolveMonthDay（行里没月日时按 Date 解析，解析不出才 1/1 并打日志）。
				int attrMonth, attrDay;
				XyVerify.ResolveMonthDay(row, out attrMonth, out attrDay);
				int[] attrs = MxyEngine.Attributes(row.Balls, f.SizeOrder, row.Period, 0, row.Year, attrMonth, attrDay, prevP);
				int sum = f.Const;
				for (int k = 0; k < f.Terms.Length; k++)
				{
					int term = f.Terms[k];
					if (term >= 0 && term < attrs.Length) sum += attrs[term];
				}
				if (typeCount[cls] == null) typeCount[cls] = new int[50];
				typeUsed[cls] = true;
				if (ModeJishuan == 1)
				{
					// 球模：先 Σ % 49 得号码，再取该类下该号码的属性值
					int no = sum % 49;
					if (no <= 0) no += 49;
					int v = XyClassValue.Of(cls, no, row.Year);
					if (v <= 0) v = no;
					if (v >= 1 && v <= mod) typeCount[cls][v]++;
				}
				else
				{
					int baseVal = sum % mod;
					if (baseVal <= 0) baseVal += mod;
					if (ModeJishuan == 2)
					{
						// 区域：结果 ± 左右界，按模数首尾环绕
						for (int k = baseVal - Ctx.Left; k <= baseVal + Ctx.Right; k++)
						{
							int v = k;
							if (v < 1) v += mod;
							else if (v > mod) v -= mod;
							if (v >= 1 && v <= mod) typeCount[cls][v]++;
						}
					}
					else if (baseVal >= 1 && baseVal <= mod)
					{
						typeCount[cls][baseVal]++;
					}
				}
			}

			// 合并多个公式类（HebinXyDuoleixingTongji 42821）
			int usedCount = 0;
			int only = -1;
			for (int c = 0; c < 25; c++)
			{
				if (!typeUsed[c]) continue;
				usedCount++;
				only = c;
			}
			Xy6Rec rec = new Xy6Rec();
			if (usedCount == 1)
			{
				rec.Cls = only;
				rec.Mod = XyClassValue.ModOf(only);
				if (typeCount[only] != null) Array.Copy(typeCount[only], rec.Count, 50);
			}
			else if (usedCount > 1)
			{
				// 多类型：统一折算成号码后相加（XyModeDataToStandNo）
				rec.Cls = 0;
				rec.Mod = 49;
				int[] stand = new int[50];
				for (int c = 0; c < 25; c++)
				{
					if (!typeUsed[c] || typeCount[c] == null) continue;
					int m2 = XyClassValue.ModOf(c);
					for (int n = 1; n <= 49; n++)
					{
						int v = XyClassValue.Of(c, n, row.Year);
						if (v >= 1 && v <= m2) stand[n] += typeCount[c][v];
					}
				}
				Array.Copy(stand, rec.Count, 50);
			}
			else
			{
				rec.Cls = 0;
				rec.Mod = 49;
			}
			rec.Period = row.Period;
			rec.Drawn = Xy56.Drawn(row, rec.Cls, Ctx.Dir);
			list.Add(rec);
		}
		try
		{
			if (Environment.GetEnvironmentVariable("QFAPP_DW") == "1")
			{
				for (int i = 0; i < list.Count; i++)
				{
					long sum = 0;
					for (int v = 1; v <= 49 && v < 50; v++) sum += list[i].Count[v];
					Console.Error.WriteLine("[group] 第" + (i + 1) + "期 cls=" + list[i].Cls
						+ " mod=" + list[i].Mod + " 1..49列合计=" + sum);
				}
			}
		}
		catch
		{
		}
		return list;
	}

	/// <summary>GetXyDataCenterZuheResult 57892：逐条（或）逐项（且）筛出本期要提取的取值。</summary>
	public int ApplyConditions(List<Xy6Rec> recs, int[] result)
	{
		int nRet = 0;
		if (recs == null || recs.Count == 0 || Tiaojian.Count == 0) return 0;
		int mod = recs[recs.Count - 1].Mod;
		if (mod <= 0) return 0;
		for (int li = 0; li < Tiaojian.Count; li++)
		{
			List<Xy6Tiaojian> line = Tiaojian[li];
			if (line.Count == 0) continue;
			int[] cand = new int[50];
			for (int v = 1; v <= mod; v++) cand[v] = 1;
			int weishu = mod;
			for (int ci = 0; ci < line.Count && weishu > 0; ci++)
			{
				Xy6Tiaojian c = line[ci];
				if (c.Type == 14)
				{
					// 项数限制：有效项个数必须正好等于条件值
					if (c.Data < weishu || c.Mode != 1) weishu = 0;
					continue;
				}
				if (c.Type == 18)
				{
					Xy6Tiqu.TiquLiuchuanhang(recs, c.Mode, cand, ref weishu);
					continue;
				}
				int[] m = new int[50];
				int nHas = Xy6Tiqu.Apply(recs, c, m);
				if (Environment.GetEnvironmentVariable("QFAPP_DW") == "1")
				{
					try
					{
						StringBuilder dbg = new StringBuilder();
						for (int v = 1; v <= mod; v++) if (m[v] > 0) dbg.Append(v.ToString("00")).Append(' ');
						System.Console.Error.WriteLine("[条件" + li + "." + ci + "] type=" + c.Type + " mode=" + c.Mode
							+ " data=" + c.Data + " 命中=" + nHas + " 候选=" + dbg.ToString());
					}
					catch
					{
					}
				}
				if (nHas > 0)
				{
					for (int v = 1; v <= mod; v++)
					{
						if (cand[v] > 0 && m[v] < 1)
						{
							cand[v] = 0;
							weishu--;
						}
					}
				}
				else
				{
					weishu = 0;
				}
			}
			if (weishu > 0)
			{
				for (int v = 1; v <= mod; v++)
				{
					if (cand[v] > 0 && result[v] < 1)
					{
						result[v] = 1;
						nRet++;
					}
				}
			}
		}
		return nRet;
	}

	/// <summary>
	/// 跨组累计 —— 逐条对抄 BuzouTiquDataShangchuan 41597（CalXy6NewFenzuTiqu 58489 每组的
	/// `BuzouTiquDataShangchuan(xiazhuB, xiazhu)`）：
	///   41604-41605  子类无效（&lt;0 或越界）→ 什么都不做
	///   41606-41611  父还没定（m_nfield[54] &lt; 0）→ **整份采用子**，类也跟着子走
	///   41614-41618  父子同类 → 按模数逐项相加（就在该类的值空间里加）
	///   41620-41651  父子不同类 → 两边都折成号码再加，父的类变成 0（单特类）
	/// 旧实现无条件走「折成号码」那一支，等于把肖位类的 12 个肖序当成 12 个号码存下来，
	/// 输出时又按肖位类名表取名 → 生肖整体错位（同套次数、名字镜像）。
	/// </summary>
	private void Accumulate(Xy6Rec rec, int[] tiqu)
	{
		if (rec == null || tiqu == null) return;
		int mod = rec.Mod;
		if (mod <= 0) return;

		// 41606-41611：父空 → 采用子
		if (TotalCls < 0)
		{
			TotalCls = rec.Cls;
			TotalMod = mod;
			for (int v = 1; v <= mod; v++) if (tiqu[v] > 0) Total[v]++;
			return;
		}
		// 41614-41618：同类 → 值空间内逐项相加
		if (TotalCls == rec.Cls)
		{
			for (int v = 1; v <= mod; v++) if (tiqu[v] > 0) Total[v]++;
			return;
		}
		// 41620-41651：跨类 → 双方折成号码，父类变 0
		int year = Ctx == null ? DateTime.Now.Year : Ctx.Year;
		int[] buf = new int[50];
		int dstMod = TotalMod > 0 ? TotalMod : XyClassValue.ModOf(TotalCls);
		for (int n = 1; n <= 49; n++)
		{
			int v = XyClassValue.Of(TotalCls, n, year);
			if (v >= 1 && v <= dstMod && Total[v] > 0) buf[n] += Total[v];
			int w = XyClassValue.Of(rec.Cls, n, year);
			if (w >= 1 && w <= mod && tiqu[w] > 0) buf[n]++;
		}
		for (int i = 0; i < 50; i++) Total[i] = buf[i];
		TotalCls = 0;
		TotalMod = 49;
	}

	/// <summary>把另一个引擎的累计并进来（目录分组提取要跨文件求和）。口径同 41597。</summary>
	public void MergeOther(Xy6FenzuEngine other)
	{
		if (other == null || other.TotalCls < 0) return;
		if (TotalCls < 0)
		{
			TotalCls = other.TotalCls;
			TotalMod = other.TotalMod;
			for (int v = 0; v < 50; v++) Total[v] += other.Total[v];
			return;
		}
		if (TotalCls == other.TotalCls)
		{
			for (int v = 0; v < 50; v++) Total[v] += other.Total[v];
			return;
		}
		int year = Ctx == null ? DateTime.Now.Year : Ctx.Year;
		int dstMod = TotalMod > 0 ? TotalMod : XyClassValue.ModOf(TotalCls);
		int srcMod = other.TotalMod > 0 ? other.TotalMod : XyClassValue.ModOf(other.TotalCls);
		int[] buf = new int[50];
		for (int n = 1; n <= 49; n++)
		{
			int v = XyClassValue.Of(TotalCls, n, year);
			if (v >= 1 && v <= dstMod && Total[v] > 0) buf[n] += Total[v];
			int w = XyClassValue.Of(other.TotalCls, n, year);
			if (w >= 1 && w <= srcMod && other.Total[w] > 0) buf[n] += other.Total[w];
		}
		for (int i = 0; i < 50; i++) Total[i] = buf[i];
		TotalCls = 0;
		TotalMod = 49;
	}

	/// <summary>跑完所有组，返回逐组文本（原版 m_strXyTemp1 的内容）。</summary>
	public string RunGroups(List<FormulaParser.Formula> formulas, string srcName, bool showGroupText)
	{
		StringBuilder sb = new StringBuilder();
		for (int g = 0; g < MaxGroup; g++)
		{
			int start = g * PerGroup;
			if (start + PerGroup > formulas.Count) break;
			List<FormulaParser.Formula> slice = formulas.GetRange(start, PerGroup);
			List<Xy6Rec> recs = BuildRecords(slice);
			GroupCur++;
			if (recs.Count == 0) continue;
			Xy6Rec cur = recs[recs.Count - 1];

			if (ShowRoot)
			{
				sb.AppendLine("第" + GroupCur + "组原始数据:");
				for (int t = 0; t < recs.Count; t++)
				{
					int pos = PosBase + t;
					sb.AppendLine(Xy56.Qi(Ctx, pos) + "[FALS" + pos.ToString("0000") + "]");
					int[] kk = Xy56.Kaichu(Ctx, recs[t].Cls);
					sb.Append(Xy56.TongjiText(recs[t].Count, recs[t].Mod, recs[t].Cls, Ctx.Year, kk, true));
				}
			}

			int[] tiqu = new int[50];
			int nTiqu = ApplyConditions(recs, tiqu);
			if (nTiqu > 0)
			{
				GroupTiqu++;
				Accumulate(cur, tiqu);
				if (showGroupText)
				{
					sb.AppendLine("第" + GroupCur + "组提取结果:");
					sb.Append(Xy6Show.Bufen(cur, tiqu, Xy56.Kaichu(Ctx, cur.Cls), Ctx.Year));
				}
			}
		}
		if (srcName == null) sb.Append("");
		return sb.ToString();
	}

	/// <summary>最终汇总文本（原版「%s,%s分组提取结果数据(库共%d组,每组%d条)」）。</summary>
	public string ResultText(string srcName, string modeText)
	{
		StringBuilder sb = new StringBuilder();
		int end = Math.Max(0, Math.Min(Ctx.EndIndex, Ctx.Rows.Count - 1));
		int cls = TotalCls < 0 ? 0 : TotalCls;
		int mod = TotalMod > 0 ? TotalMod : (cls == 0 ? 49 : XyClassValue.ModOf(cls));
		// ★/☆ 要按**累计结果的类**取本期开出值（源码 ShowXyTongjiShuju(..., anSpecialNo[54], ...)）；
		// 按 0（单特类）取会把 12 个肖序当成 12 个号码标星。
		int[] kaichu = Xy56.Kaichu(Ctx, cls);
		sb.AppendLine(string.Format("{0},{1}分组提取结果数据({2}库共{3}组,每组{4}条):",
			XyFal.TargetQiB(Ctx.Rows, end), modeText, srcName, GroupCur, PerGroup));
		// 期数口径（2026-12-10 统一）：块头 = 目标期，FALS = 目标期位置
		// （BaseData.cpp 58529 `%s,%s分组提取结果数据…` + `%s[FALS%04d]`，v% 与 %04d 同源）
		sb.AppendLine(XyFal.TargetQiB(Ctx.Rows, end) + "[FALS" + XyFal.OfBase(end).ToString("0000") + "]");
		// 58532 ShowXyTongjiShuju(anSpecialNo, ..., anSpecialNo[54], ...)：按累计结果自己的类输出
		sb.Append(Xy56.TongjiText(Total, mod, cls, Ctx.Year, kaichu, true));
		return sb.ToString();
	}
}

/// <summary>ShowXyBufenTongjiShuju 37499：只列被提取的项，按次数分组，★/☆ 标本期开出。</summary>
internal static class Xy6Show
{
	public static string Bufen(Xy6Rec rec, int[] tiqu, int[] kaichu, int year)
	{
		if (rec == null || tiqu == null) return "";
		int mod = rec.Mod;
		if (mod <= 0) return "";
		StringBuilder sb = new StringBuilder();
		string[] names = Xy56.ValueNameTable(rec.Cls, mod, year);
		// 只用被提取项的次数来分组（源码 dwordArray 只收 xiazhuTiqu>0 的项）
		List<int> cishu = new List<int>();
		for (int v = 1; v <= mod; v++)
		{
			if (tiqu[v] <= 0) continue;
			int c = rec.Count[v];
			if (!cishu.Contains(c)) cishu.Add(c);
		}
		cishu.Sort();
		for (int i = 0; i < cishu.Count; i++)
		{
			int k = cishu[i];
			StringBuilder line = new StringBuilder();
			line.Append('〖').Append(k.ToString("00")).Append("次〗:");
			int nCode = 0;
			for (int v = 1; v <= mod; v++)
			{
				if (rec.Count[v] != k || tiqu[v] <= 0) continue;
				if (kaichu != null && v < kaichu.Length && kaichu[v] > 0)
				{
					line.Append(kaichu[v] == 2 ? "★" : "☆");
				}
				line.Append(names[v]).Append(',');
				nCode++;
			}
			if (nCode > 0) sb.AppendLine(line.ToString());
		}
		// 逍遥版式：末尾来一行「平均每码杀 X.XX 次」（参与提取的号码取平均）
		try
		{
			long sum = 0;
			int cnt2 = 0;
			for (int v = 1; v <= mod; v++)
			{
				if (tiqu[v] <= 0) continue;
				sum += rec.Count[v];
				cnt2++;
			}
			if (cnt2 > 0)
			{
				double avg = (double)sum / cnt2;
				sb.AppendLine("=====> 平均每码杀" + avg.ToString("0.00") + "次 <=====");
			}
		}
		catch
		{
		}
		return sb.ToString();
	}
}

/// <summary>
/// 分组提取的「目录=… / 球模=0|1|2」两个键值参数。
///
/// 方案里 6011/6012/6013（窗口6 动作码 11/12/13）由 XyFuncs_Window7b.RunWindow6 拼成
/// 「目录=当前目录 球模=0|1|2」跟着步骤文本参数传下来；界面/自检台直接调功能时也可能放在 ctx.Note。
/// 这里统一解析：**解析失败必须报错**，不能悄悄退回「文件分组 + 逍遥」，否则结果会安静地算错。
/// </summary>
internal sealed class Xy6Args
{
	public const int ModeXiaoyao = 0;
	public const int ModeQiumo = 1;
	public const int ModeQuyu = 2;

	/// <summary>方案/界面有没有给「目录=」。</summary>
	public bool HasDir;
	/// <summary>「目录=」原文（可能是相对 XY 根的写法）。</summary>
	public string Dir = "";
	/// <summary>方案/界面有没有给「球模=」。</summary>
	public bool HasMode;
	/// <summary>0 逍遥 / 1 球模 / 2 区域。</summary>
	public int Mode;
	/// <summary>解析失败的原因（非空表示调用方必须报错停手）。</summary>
	public string Error = "";

	/// <summary>把 ctx.Note / 参数文本 / 步骤文本参数里的 目录= 与 球模= 都捞出来。</summary>
	public static Xy6Args Parse(XyFuncContext ctx)
	{
		Xy6Args a = new Xy6Args();
		if (ctx == null) return a;
		string text = (ctx.Note ?? "") + "\n" + (ctx.ParamAText ?? "") + "\n" + (ctx.TextParam ?? "");
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length == 0) continue;

			int dp = line.IndexOf("目录=", StringComparison.Ordinal);
			if (dp >= 0)
			{
				string v = line.Substring(dp + 3);
				// 同一行里后面还跟着别的键（目录=X 球模=1 这种写法）就截断
				int cut = v.IndexOf("球模=", StringComparison.Ordinal);
				if (cut >= 0) v = v.Substring(0, cut);
				v = v.Trim().Trim('"', '\'', '“', '”');
				if (v.Length == 0)
				{
					if (a.Error.Length == 0) a.Error = "目录= 后面没有写目录";
				}
				else if (a.HasDir && !string.Equals(a.Dir, v, StringComparison.OrdinalIgnoreCase))
				{
					if (a.Error.Length == 0) a.Error = "目录= 给了两个不同的目录（" + a.Dir + " / " + v + "）";
				}
				else
				{
					a.HasDir = true;
					a.Dir = v;
				}
			}

			int mp = line.IndexOf("球模=", StringComparison.Ordinal);
			if (mp >= 0)
			{
				string v = line.Substring(mp + 3).Trim();
				int n = 0;
				int i = 0;
				bool any = false;
				int sign = 1;
				if (i < v.Length && (v[i] == '-' || v[i] == '+'))
				{
					if (v[i] == '-') sign = -1;
					i++;
				}
				while (i < v.Length && v[i] >= '0' && v[i] <= '9')
				{
					n = n * 10 + (v[i] - '0');
					i++;
					any = true;
				}
				n *= sign;
				if (!any || n < ModeXiaoyao || n > ModeQuyu)
				{
					if (a.Error.Length == 0)
						a.Error = "球模= 只能是 0（逍遥）/1（球模）/2（区域），实际写的是「" + v + "」";
				}
				else if (a.HasMode && a.Mode != n)
				{
					if (a.Error.Length == 0) a.Error = "球模= 给了两个不同的值（" + a.Mode + " / " + n + "）";
				}
				else
				{
					a.HasMode = true;
					a.Mode = n;
				}
			}
		}
		return a;
	}

	/// <summary>把相对写法补成 XY 根下的绝对路径（桌面方案里也常写绝对路径，原样保留）。</summary>
	public static string ResolveDir(string raw)
	{
		string p = (raw ?? "").Trim().Trim('"', '\'', '“', '”').TrimEnd('\\', '/');
		if (p.Length == 0) return "";
		try
		{
			if (!Path.IsPathRooted(p)) p = Path.Combine(Xy56.DataRoot, p);
		}
		catch (Exception)
		{
			return "";
		}
		return p;
	}

	/// <summary>
	/// 把 目录=/球模=/文件=/每组=/组数= 这些「路由/参数」键从提取条件文本里剔掉
	/// （它们不是提取条件，留着会被 Xy6Zuhe.Parse 当成认不出的条件名打一行警告）。
	/// </summary>
	public static string StripKeys(string text)
	{
		if (string.IsNullOrEmpty(text)) return "";
		string[] keys = { "目录=", "球模=", "文件=", "每组=", "组数=" };
		StringBuilder sb = new StringBuilder();
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw;
			foreach (string key in keys)
			{
				int at = line.IndexOf(key, StringComparison.Ordinal);
				if (at >= 0) line = line.Substring(0, at);
			}
			line = line.Trim();
			if (line.Length > 0) sb.Append(line).Append('\n');
		}
		return sb.ToString();
	}
}

/// <summary>窗口6 分组提取/文件分组/目录提取/文本同位提取的公共部分。</summary>
internal static class Xy6Common
{
	public static string ModeText(int mode)
	{
		if (mode == 1) return "球模";
		if (mode == 2) return "区域";
		return "逍遥";
	}

	/// <summary>读输入框里的公式（原版是把 61 号结果框存成文件再读）。</summary>
	public static List<FormulaParser.Formula> InputFormulas(XyFuncContext ctx, out int bad, out string srcName)
	{
		srcName = "输入框";
		int b = 0;
		string input = ctx.Input;
		// 查询结果按「历史分析期数」逐段输出（一段一个期次、每段都带一份完整公式池）。
		// 分组提取只能用**最后一期那一段**的池子：段内一行都不能截。
		// 以前这里直接把整段文本丢进解析器，多段叠在一起时池子会被放大 N 倍。
		if (input != null)
		{
			int cut = input.LastIndexOf("此次查询到的公式有", StringComparison.Ordinal);
			if (cut > 0) input = input.Substring(cut);
		}
		List<FormulaParser.Formula> list = FormulaParser.Parse(input, out b);
		if (list.Count == 0)
		{
			// 输入框为空时退到数据目录里的默认公式库（原版就是从文件读）
			string file = Path.Combine(Xy56.DataRoot, "公式库.txt");
			try
			{
				if (File.Exists(file))
				{
					string text = File.ReadAllText(file);
					list = FormulaParser.Parse(text, out b);
					srcName = Path.GetFileName(file);
				}
			}
			catch (Exception)
			{
			}
		}
		foreach (FormulaParser.Formula f in list)
		{
			if (f.Mod <= 0)
			{
				f.Mod = MxyEngine.ModOfClass(ctx.ClassIdx >= 0 && ctx.ClassIdx < MxyEngine.ClassNames.Length
					? MxyEngine.ClassNames[ctx.ClassIdx] : "单特类");
				if (f.Mod <= 0) f.Mod = 49;
			}
			if (string.IsNullOrEmpty(f.Tag))
			{
				f.Tag = ctx.ClassIdx >= 0 && ctx.ClassIdx < MxyEngine.ClassNames.Length
					? MxyEngine.ClassNames[ctx.ClassIdx] : "单特类";
			}
		}
		bad = b;
		return list;
	}

	/// <summary>参数设置：分组方式、组数/每组条数、显示开关。</summary>
	public static void ReadSettings(XyFuncContext ctx, out bool fenpei, out int groupArg,
		out bool showRoot, out bool showTiqu, out bool showResult, out string tiaojianText)
	{
		string a = ctx.ParamAText ?? "";
		int per = Xy56.KeyInt(a, "每组=", 0);
		int grp = Xy56.KeyInt(a, "组数=", 0);
		if (per > 0)
		{
			fenpei = true;
			groupArg = per;
		}
		else if (grp > 0)
		{
			fenpei = false;
			groupArg = grp;
		}
		else if (ctx.ParamB > 0)
		{
			// 参数B 当组数用（原版是界面上的「组数」框）
			fenpei = false;
			groupArg = ctx.ParamB;
		}
		else
		{
			// 原版：组数取窗口6 设置表 m_anXy6Second[2]（方案里存的就是 40 组）
			fenpei = false;
			groupArg = 8;
			try
			{
				if (ctx.Setting != null && ctx.Setting.Length > 2 && ctx.Setting[2] > 0)
					groupArg = (int)ctx.Setting[2];
			}
			catch
			{
			}
		}
		showRoot = a.IndexOf("原始数据", StringComparison.Ordinal) >= 0;
		showTiqu = !(a.IndexOf("不显示提取", StringComparison.Ordinal) >= 0);
		showResult = true;
		// 「目录=…」「球模=N」是路由参数，不是提取条件：剔掉再交给 Xy6Zuhe.Parse，
		// 否则它们会被当成「无法识别的提取条件」打一行警告。
		tiaojianText = Xy6Args.StripKeys(a);
	}

	public static string SetupError(XyFuncContext ctx, bool fenpei, int groupArg)
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("分组提取没有可用的输入：" + (fenpei ? "每组" + groupArg + "条" : "共" + groupArg + "组"));
		sb.AppendLine("请在输入框里粘贴公式（每行一条，可带 [D单特类] 前缀），参数A 填提取条件，如「绝对同位=1」。");
		return sb.ToString();
	}
}

/// <summary>分组提取(1) —— MakeXy6NewFenzuTiqu 58242（逍遥方式）。</summary>
public class Xy6FenzuTiqu : IXyFunc
{
	public virtual string Name { get { return "分组提取(1)"; } }

	protected virtual int ModeJishuan { get { return 0; } }

	public string Run(XyFuncContext ctx)
	{
		return Xy6RunFenzu(ctx, ModeJishuan);
	}

	internal static string Xy6RunFenzu(XyFuncContext ctx, int mode)
	{
		// 方案/界面可以用「球模=0|1|2」改计算方式（0 逍遥 / 1 球模 / 2 区域）。
		// 写错了就报错停手 —— 以前这里一律按逍遥算，结果错了却看不出来。
		Xy6Args args = Xy6Args.Parse(ctx);
		if (args.Error.Length > 0)
			return XyFuncStatus.Fail("分组提取：参数错误 —— " + args.Error + "\r\n没有计算（避免按错的口径悄悄出结果）。");
		if (args.HasMode) mode = args.Mode;

		bool fenpei, showRoot, showTiqu, showResult;
		int groupArg;
		string tiaojianText;
		Xy6Common.ReadSettings(ctx, out fenpei, out groupArg, out showRoot, out showTiqu, out showResult, out tiaojianText);

		int bad;
		string srcName;
		List<FormulaParser.Formula> formulas = Xy6Common.InputFormulas(ctx, out bad, out srcName);

		string fz = Environment.GetEnvironmentVariable("QFAPP_FENZU");
		if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1" || !string.IsNullOrEmpty(fz))
		{
			try
			{
				int lines = 0;
				string s0 = ctx.Input ?? "";
				foreach (char ch in s0) if (ch == '\n') lines++;
				string head = s0.Length > 0 ? s0.Substring(0, Math.Min(160, s0.Length)).Replace("\r", "").Replace("\n", "⏎") : "";
				Console.Error.WriteLine("[fenzu] 输入字符=" + s0.Length + " 换行=" + lines
					+ " 公式=" + formulas.Count + " 坏行=" + bad + " 源=" + srcName
					+ " 分组方式=" + (fenpei ? "每组" + groupArg + "条" : "共" + groupArg + "组")
					+ " 设置[" + (ctx.Setting == null ? "null" : string.Join(",", new long[] {
						ctx.Setting.Length > 2 ? ctx.Setting[2] : -1,
						ctx.Setting.Length > 12 ? ctx.Setting[12] : -1,
						ctx.Setting.Length > 19 ? ctx.Setting[19] : -1,
						ctx.Setting.Length > 20 ? ctx.Setting[20] : -1 })) + "]"
					+ "\n[fenzu] 头160字=" + head);
				if (Environment.GetEnvironmentVariable("QFAPP_FENZU") == "2")
				{
					string dump = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "fenzu_input.txt");
					System.IO.File.WriteAllText(dump, s0, System.Text.Encoding.UTF8);
					Console.Error.WriteLine("[fenzu] 已导出输入文本到 " + dump);
				}
			}
			catch
			{
			}
		}

		Xy6FenzuEngine eng = new Xy6FenzuEngine();
		eng.Ctx = ctx;
		eng.ModeJishuan = mode;
		eng.Tiaojian = Xy6Zuhe.Parse(tiaojianText);
		eng.ShowRoot = showRoot;
		eng.ShowTiqu = showTiqu;
		eng.ShowResult = showResult;

		StringBuilder sb = new StringBuilder();
		if (Xy6Zuhe.LastUnknown.Count > 0)
			sb.AppendLine("（无法识别的提取条件，已忽略：" + string.Join("；", Xy6Zuhe.LastUnknown) + "）");
		if (eng.Tiaojian.Count == 0)
		{
			sb.AppendLine("参数A 里要写提取条件，例如「定位=3」「绝对同位=1」「次数>=5 且 定位<>2」「有同位=2 或 同次=2」。");
			return sb.ToString();
		}
		if (!eng.Setup(formulas, fenpei, groupArg))
		{
			sb.AppendLine(eng.InitError);
			return sb.ToString();
		}
		sb.AppendLine(eng.ShezhiText());
		// 明确写出这些参数来自「方案设置」，不是界面默认值；计算方式也写出来（逍遥/球模/区域）
		try
		{
			bool fromScheme = ctx.Setting != null && ctx.Setting.Length > 2 && ctx.Setting[2] > 0;
			// 期数口径（2026-12-10 统一）：这一行写清「分析的是哪些已开期 / 出的是哪一期数据」。
			// 公式集合与开奖数据都取基准期（最新开出）及之前；块头/目标写下一期。
			int baseRow = ctx.Rows == null || ctx.Rows.Count == 0 ? -1
				: Math.Min(Math.Max(0, ctx.EndIndex), ctx.Rows.Count - 1);
			string qiMark = baseRow < 0 ? "" : "｜基准 " + XyFal.TargetQiB(ctx.Rows, baseRow - 1) + " → 目标 " + XyFal.TargetQiB(ctx.Rows, baseRow);
			sb.AppendLine(string.Format("参数来源：{0}；方向={1} 属性类={2} 分析期数={3} 组数={4} 计算方式={5}（球模={6}）{7}",
				fromScheme ? "方案设置表" : "步骤参数", XyW2Engine.DirName(ctx.Dir), ctx.ClassIdx,
				eng.Periods, eng.MaxGroup, Xy6Common.ModeText(mode), mode, qiMark));
		}
		catch
		{
		}
		if (bad > 0) sb.AppendLine("（跳过 " + bad + " 行无法解析的公式）");
		sb.Append(eng.RunGroups(formulas, srcName, showTiqu));
		sb.Append(eng.ResultText(srcName, Xy6Common.ModeText(mode)));
		return sb.ToString();
	}
}

/// <summary>球模分组提取(1)。</summary>
public sealed class Xy6QiuboFenzuTiqu : Xy6FenzuTiqu
{
	public override string Name { get { return "球模分组提取(1)"; } }

	protected override int ModeJishuan { get { return 1; } }
}

/// <summary>区域分组提取(1)。</summary>
public sealed class Xy6QuyuFenzuTiqu : Xy6FenzuTiqu
{
	public override string Name { get { return "区域分组提取(1)"; } }

	protected override int ModeJishuan { get { return 2; } }
}

/// <summary>文件分组提取(1)：输入框为空时读数据目录里的公式库文件（原版 MakeXy6NewFenzuTiqu 指定文件）。</summary>
public class Xy6WenjianFenzuTiqu : IXyFunc
{
	public virtual string Name { get { return "文件分组提取(1)"; } }

	/// <summary>0 逍遥 / 1 球模 / 2 区域（6007 / 6008 / 6009 三个动作码分别落到这三档）。</summary>
	protected virtual int ModeJishuan { get { return 0; } }

	public string Run(XyFuncContext ctx)
	{
		return Xy6FenzuTiqu.Xy6RunFenzu(ctx, ModeJishuan);
	}
}

/// <summary>文件球模分组提取(1) —— 6008：默认库 + 球模口径。</summary>
public sealed class Xy6WenjianQiuboFenzuTiqu : Xy6WenjianFenzuTiqu
{
	public override string Name { get { return "文件球模分组提取(1)"; } }

	protected override int ModeJishuan { get { return 1; } }
}

/// <summary>文件区域分组提取(1) —— 6009：默认库 + 区域口径（左右界取窗口6 设置 [53]/[33]）。</summary>
public sealed class Xy6WenjianQuyuFenzuTiqu : Xy6WenjianFenzuTiqu
{
	public override string Name { get { return "文件区域分组提取(1)"; } }

	protected override int ModeJishuan { get { return 2; } }
}

/// <summary>
/// 目录分组提取(1) —— MakeXy6MuluTongweiTiqu 45187：
/// 把指定目录里的每个 .txt 当成一个公式库，逐个做分组提取，最后合并汇总。
///
/// 目录与计算方式由方案给的「目录=… / 球模=0|1|2」决定（6011/6012/6013）；
/// 原来这里写死 Xy\文件分组 + 逍遥口径，方案里拼好的参数全被丢掉，结果必然不同还不报错。
/// 现在：给了 目录= 就按它扫，扫不到就报错；没给才用默认目录（并在输出里写明「默认目录」）。
/// </summary>
public class Xy6MuluFenzuTiqu : IXyFunc
{
	public virtual string Name { get { return "目录分组提取(1)"; } }

	/// <summary>0 逍遥 / 1 球模 / 2 区域（6011 / 6012 / 6013 三个动作码分别落到这三档）。</summary>
	protected virtual int ModeJishuan { get { return 0; } }

	public string Run(XyFuncContext ctx)
	{
		return RunCore(ctx, ModeJishuan);
	}

	internal static string RunCore(XyFuncContext ctx, int declaredMode)
	{
		Xy6Args args = Xy6Args.Parse(ctx);
		if (args.Error.Length > 0)
			return XyFuncStatus.Fail("目录分组提取：参数错误 —— " + args.Error + "\r\n没有计算（避免按错的口径悄悄出结果）。");
		int mode = args.HasMode ? args.Mode : declaredMode;

		bool fenpei, showRoot, showTiqu, showResult;
		int groupArg;
		string tiaojianText;
		Xy6Common.ReadSettings(ctx, out fenpei, out groupArg, out showRoot, out showTiqu, out showResult, out tiaojianText);

		StringBuilder sb = new StringBuilder();
		List<List<Xy6Tiaojian>> tiaojian = Xy6Zuhe.Parse(tiaojianText);
		if (Xy6Zuhe.LastUnknown.Count > 0)
			sb.AppendLine("（无法识别的提取条件，已忽略：" + string.Join("；", Xy6Zuhe.LastUnknown) + "）");
		if (tiaojian.Count == 0)
		{
			sb.AppendLine("参数A 里要写提取条件，例如「定位=3」「绝对同位=1」。");
			return sb.ToString();
		}

		string dir;
		string dirFrom;
		if (args.HasDir)
		{
			dir = Xy6Args.ResolveDir(args.Dir);
			dirFrom = "方案给的 目录=" + args.Dir;
			if (dir.Length == 0)
				return XyFuncStatus.Fail("目录分组提取：参数错误 —— 目录= 的写法解析不出路径（原文「" + args.Dir + "」），没有计算。");
			if (!Directory.Exists(dir))
				return XyFuncStatus.Fail("目录分组提取：目录不存在[" + dir + "]（来自方案的 目录=" + args.Dir + "），没有计算"
					+ "（不会退回默认的「文件分组」目录，否则会安静地算错）。");
		}
		else
		{
			// 和「文件分组」写盘同一处（Documents\XY\文件分组），否则写完默认读不到
			dir = XyDirs.FileGroupDir;
			dirFrom = "默认目录（方案没有给 目录=）";
		}

		List<string> files = new List<string>();
		try
		{
			if (Directory.Exists(dir))
			{
				string[] all = Directory.GetFiles(dir, "*.txt");
				Array.Sort(all);
				files.AddRange(all);
			}
		}
		catch (Exception ex)
		{
			return XyFuncStatus.Fail("目录分组提取：读目录[" + dir + "]失败 —— " + ex.Message);
		}

		Xy6FenzuEngine eng = new Xy6FenzuEngine();
		eng.Ctx = ctx;
		eng.ModeJishuan = mode;
		eng.Tiaojian = tiaojian;
		eng.ShowRoot = showRoot;
		eng.ShowTiqu = showTiqu;

		StringBuilder body = new StringBuilder();
		string head = null;
		body.AppendLine("目录：" + dir + "（" + files.Count + " 个文件；" + dirFrom + "）");
		body.AppendLine("计算方式：" + Xy6Common.ModeText(mode) + "（球模=" + mode + "）"
			+ (mode == 2 ? "，左界=" + ctx.Left + " 右界=" + ctx.Right : ""));

		if (files.Count == 0)
		{
			// 目录里还没有文件：直接用输入框内容当唯一一个库（与「文件分组提取」同一条代码路径）
			int bad;
			string srcName;
			List<FormulaParser.Formula> formulas = Xy6Common.InputFormulas(ctx, out bad, out srcName);
			if (!eng.Setup(formulas, fenpei, groupArg))
			{
				sb.AppendLine(eng.InitError);
				body.AppendLine("目录里没有 .txt 文件，先用「文件分组」分出一个目录。");
				sb.Append(body.ToString());
				return sb.ToString();
			}
			head = eng.ShezhiText();
			body.Append(eng.RunGroups(formulas, srcName, showTiqu));
		}
		else
		{
			for (int i = 0; i < files.Count; i++)
			{
				string text = "";
				try
				{
					text = File.ReadAllText(files[i]);
				}
				catch (Exception)
				{
					continue;
				}
				int bad;
				List<FormulaParser.Formula> formulas = FormulaParser.Parse(text, out bad);
				foreach (FormulaParser.Formula f in formulas)
				{
					if (f.Mod <= 0) f.Mod = MxyEngine.ModOfClass(
						ctx.ClassIdx >= 0 && ctx.ClassIdx < MxyEngine.ClassNames.Length
							? MxyEngine.ClassNames[ctx.ClassIdx] : "单特类");
					if (f.Mod <= 0) f.Mod = 49;
					if (string.IsNullOrEmpty(f.Tag)) f.Tag =
						ctx.ClassIdx >= 0 && ctx.ClassIdx < MxyEngine.ClassNames.Length
							? MxyEngine.ClassNames[ctx.ClassIdx] : "单特类";
				}
				Xy6FenzuEngine one = new Xy6FenzuEngine();
				one.Ctx = ctx;
				// 计算方式必须跟着下去：原来这里写死 0，球模/区域两个变体永远按逍遥算
				one.ModeJishuan = mode;
				one.Tiaojian = tiaojian;
				one.ShowRoot = showRoot;
				one.ShowTiqu = showTiqu;
				if (!one.Setup(formulas, fenpei, groupArg)) continue;
				if (head == null) head = one.ShezhiText();
				body.AppendLine();
				body.AppendLine("文件：" + Path.GetFileName(files[i]));
				body.Append(one.RunGroups(formulas, Path.GetFileName(files[i]), showTiqu));
				// 跨文件求和也要走 41597 的口径（同类直接加，跨类折号码），
				// 不能像原来那样无条件 `eng.Total[v] += one.Total[v]` —— 那会把不同类混在一起。
				eng.MergeOther(one);
				eng.GroupCur += one.GroupCur;
				eng.GroupTiqu += one.GroupTiqu;
				// 汇总口径沿用本文件的组大小（原版也是同一套 m_anXy6Second）
				eng.PerGroup = one.PerGroup;
				eng.MaxGroup = one.MaxGroup;
				eng.Periods = one.Periods;
				eng.PosBase = one.PosBase;
			}
		}

		if (head != null) sb.AppendLine(head);
		sb.Append(body.ToString());
		sb.Append(eng.ResultText("目录", Xy6Common.ModeText(mode)));
		return sb.ToString();
	}
}

/// <summary>目录球模分组提取(1) —— 6012：目录里的每个文件按球模口径算。</summary>
public sealed class Xy6MuluQiuboFenzuTiqu : Xy6MuluFenzuTiqu
{
	public override string Name { get { return "目录球模分组提取(1)"; } }

	protected override int ModeJishuan { get { return 1; } }
}

/// <summary>目录区域分组提取(1) —— 6013：目录里的每个文件按区域口径算（左右界取窗口6 设置）。</summary>
public sealed class Xy6MuluQuyuFenzuTiqu : Xy6MuluFenzuTiqu
{
	public override string Name { get { return "目录区域分组提取(1)"; } }

	protected override int ModeJishuan { get { return 2; } }
}

/// <summary>
/// 文件分组 —— MakeXy6FileFenzu 45014。
/// 把公式文本按「组数」均分或按「每组条数」分配，写到 App 的 Documents\XY\文件分组\F00001.txt…。
/// 参数A=组数，参数B=每组条数（&gt;0 表示按组内条数分配），参数A 里写「随机」则随机分配。
/// </summary>
public sealed class Xy6WenjianFenzu : IXyFunc
{
	public string Name { get { return "文件分组"; } }

	public string Run(XyFuncContext ctx)
	{
		StringBuilder sb = new StringBuilder();
		string text = ctx.Input ?? "";
		string srcName = "输入框";
		List<string> lines = new List<string>();
		foreach (string raw in text.Replace("\r", "").Split('\n')) lines.Add(raw);
		if (lines.Count > 0 && lines[lines.Count - 1].Length == 0) lines.RemoveAt(lines.Count - 1);
		if (lines.Count == 0)
		{
			string file = Path.Combine(Xy56.DataRoot, "公式库.txt");
			try
			{
				if (File.Exists(file))
				{
					foreach (string raw in File.ReadAllText(file).Replace("\r", "").Split('\n')) lines.Add(raw);
					if (lines.Count > 0 && lines[lines.Count - 1].Length == 0) lines.RemoveAt(lines.Count - 1);
					srcName = Path.GetFileName(file);
				}
			}
			catch (Exception)
			{
			}
		}
		int total = lines.Count;

		bool suiji = (ctx.ParamAText ?? "").IndexOf("随机", StringComparison.Ordinal) >= 0;
		int perGroup;
		int maxGroup;
		if (ctx.ParamB > 0)
		{
			perGroup = ctx.ParamB;
			maxGroup = total / perGroup;
		}
		else
		{
			maxGroup = ctx.ParamA;
			if (maxGroup <= 0) maxGroup = 10;
			perGroup = maxGroup > 0 ? total / maxGroup : 0;
		}

		if (!(perGroup > 0 && perGroup <= total && maxGroup > 0 && maxGroup < 100000))
		{
			sb.AppendLine(string.Format("共{0}行，按当前设置分不出组（每组{1}行，{2}组）。", total, perGroup, maxGroup));
			return sb.ToString();
		}

		// 写盘目录统一走 App 的 Documents\XY\文件分组（XyDirs.FileGroupDir），
		// 不再用 %LOCALAPPDATA%：后者和用户在 XY\文件分组 里看到的不是一处。
		string dir = XyDirs.FileGroupDir;
		try
		{
			dir = Path.GetFullPath(dir);
			Directory.CreateDirectory(dir);
		}
		catch (Exception ex)
		{
			// 建不了目录就是这一步失败：把路径、异常类型和消息原样交给上层
			sb.AppendLine("写文件失败：" + dir + " " + ex.GetType().Name + " " + ex.Message);
			return sb.ToString();
		}

		List<List<string>> groups = new List<List<string>>();
		for (int i = 0; i < maxGroup; i++) groups.Add(new List<string>());

		if (suiji)
		{
			// 随机分配（源码 m_anXy6Second[0]）：每行随机落到还没满的组里
			Random rnd = new Random(Environment.TickCount);
			List<int> alive = new List<int>();
			for (int i = 0; i < maxGroup; i++) alive.Add(i);
			for (int i = 0; i < total && alive.Count > 0; i++)
			{
				int pick = rnd.Next(alive.Count);
				int gi = alive[pick];
				groups[gi].Add(lines[i]);
				if (groups[gi].Count >= perGroup)
				{
					alive.RemoveAt(pick);
				}
			}
		}
		else
		{
			for (int g = 0; g < maxGroup; g++)
			{
				int start = g * perGroup;
				if (start + perGroup > total) break;
				for (int k = 0; k < perGroup; k++) groups[g].Add(lines[start + k]);
			}
		}

		int valid = 0;
		for (int g = 0; g < maxGroup; g++)
		{
			List<string> one = groups[g];
			string file = Path.Combine(dir, "F" + (g + 1).ToString("00000") + ".txt");
			if (one.Count < perGroup)
			{
				// 不够一组的文件按源码删掉（顺序分组时源码是 DeleteFile + break）
				if (!suiji)
				{
					try
					{
						if (File.Exists(file)) File.Delete(file);
					}
					catch (Exception)
					{
					}
					break;
				}
				continue;
			}
			try
			{
				StringBuilder body = new StringBuilder();
				for (int k = 0; k < one.Count; k++) body.AppendLine(one[k]);
				File.WriteAllText(file, body.ToString());
				valid++;
			}
			catch (Exception ex)
			{
				// 写盘失败必须向上返回失败：以前 catch{} 吞掉异常，结果报「分出0个文件」还退 0
				sb.AppendLine("写文件失败：" + file + " " + ex.GetType().Name + " " + ex.Message);
				sb.AppendLine("目录：" + dir);
				return sb.ToString();
			}
		}

		sb.AppendLine(string.Format("共{0}行,{1}分出{2}个文件,每个{3}行",
			total, suiji ? "随机" : "", valid, perGroup));
		sb.AppendLine("写出 " + valid + " 个文件到 " + dir);
		sb.AppendLine("目录：" + dir);
		return sb.ToString();
	}
}

/// <summary>
/// 文本同位提取(1) —— HuodeXy6WenbenTongweiData 45610。
/// 直接在结果文本上做：按 [FALSxxxx] 分块还原每期统计（ChangeXy5LineDataZongHe 28900），
/// 连续「分析期数」期凑成一组，按提取条件筛出本期要的项，最后合并汇总。
/// </summary>
public sealed class Xy6WenbenTongwei : IXyFunc
{
	public string Name { get { return "文本同位提取(1)"; } }

	public string Run(XyFuncContext ctx)
	{
		bool fenpei, showRoot, showTiqu, showResult;
		int groupArg;
		string tiaojianText;
		Xy6Common.ReadSettings(ctx, out fenpei, out groupArg, out showRoot, out showTiqu, out showResult, out tiaojianText);

		StringBuilder sb = new StringBuilder();
		List<List<Xy6Tiaojian>> tiaojian = Xy6Zuhe.Parse(tiaojianText);
		if (Xy6Zuhe.LastUnknown.Count > 0)
			sb.AppendLine("（无法识别的提取条件，已忽略：" + string.Join("；", Xy6Zuhe.LastUnknown) + "）");
		if (tiaojian.Count == 0)
		{
			sb.AppendLine("参数A 里要写提取条件，例如「同位=2」「同次>=2」。");
			return sb.ToString();
		}
		int cls = ctx.ClassIdx;
		if (cls < 0 || cls >= XyClassValue.TotalCount) cls = 0;
		int mod = XyClassValue.ModOf(cls);
		if (mod <= 0) mod = 49;
		int year = ctx.Year;

		List<Xy6Rec> periods = ParsePeriods(ctx, cls, mod, year);
		if (periods.Count == 0)
		{
			sb.AppendLine("文本里没有可分析的期块：结果行形如「〖3次〗:01,05,07」，每期开头带 [FALSxxxx]。");
			return sb.ToString();
		}
		int end = Math.Max(0, Math.Min(ctx.EndIndex, ctx.Rows.Count - 1));
		int periodsNeed = ctx.Terms;
		if (periodsNeed <= 0) periodsNeed = 1;
		if (periodsNeed > end) periodsNeed = end;
		if (periodsNeed <= 0) periodsNeed = 1;
		int posBase = end - periodsNeed + 1;

		// 按期块位置排序，取 posBase..end 之间的连续期块
		periods.Sort(delegate (Xy6Rec a, Xy6Rec b) { return a.Period.CompareTo(b.Period); });
		List<Xy6Rec> usable = new List<Xy6Rec>();
		for (int i = 0; i < periods.Count; i++)
		{
			if (periods[i].Period >= posBase && periods[i].Period <= end) usable.Add(periods[i]);
		}

		int groupCur = 0;
		int groupTiqu = 0;
		int[] totalAcc = new int[50];
		StringBuilder body = new StringBuilder();
		int startIdx = 0;
		while (startIdx + periodsNeed <= usable.Count)
		{
			List<Xy6Rec> win = new List<Xy6Rec>();
			bool ok = true;
			for (int k = 0; k < periodsNeed; k++)
			{
				Xy6Rec r = usable[startIdx + k];
				if (k > 0 && r.Period != usable[startIdx + k - 1].Period + 1) { ok = false; break; }
				win.Add(r);
			}
			if (!ok)
			{
				startIdx++;
				continue;
			}
			groupCur++;
			Xy6FenzuEngine eng = new Xy6FenzuEngine();
			eng.Ctx = ctx;
			eng.Tiaojian = tiaojian;
			eng.Periods = periodsNeed;
			eng.PerGroup = periodsNeed;
			eng.MaxGroup = 1;
			int[] tiqu = new int[50];
			int nTiqu = eng.ApplyConditions(win, tiqu);
			if (nTiqu > 0)
			{
				groupTiqu++;
				Xy6Rec cur = win[win.Count - 1];
				if (cur.Cls == 0)
				{
					for (int n = 1; n <= 49; n++) if (tiqu[n] > 0) totalAcc[n]++;
				}
				else
				{
					for (int n = 1; n <= 49; n++)
					{
						int v = XyClassValue.Of(cur.Cls, n, year);
						if (v >= 1 && v <= cur.Mod && tiqu[v] > 0) totalAcc[n]++;
					}
				}
				if (showTiqu)
				{
					body.AppendLine("第" + groupCur + "组提取结果:");
					body.Append(Xy6Show.Bufen(cur, tiqu, Xy56.Kaichu(ctx, cur.Cls), year));
				}
			}
			startIdx += periodsNeed;
		}

		sb.AppendLine(string.Format("{0},文本同位提取结果(输入框中,{1}组有效,{2}组提取):",
			XyFal.TargetQiB(ctx.Rows, end), groupCur, groupTiqu));
		sb.Append(body);
		// 块头 = 目标期，FALS = 目标期位置（45840 的 %s 与 %04d 同源）
		sb.AppendLine(XyFal.TargetQiB(ctx.Rows, end) + "[FALS" + XyFal.OfBase(end).ToString("0000") + "]");
		sb.Append(Xy56.TongjiText(totalAcc, 49, 0, ctx.Year, Xy56.Kaichu(ctx, 0), true));
		return sb.ToString();
	}

	/// <summary>按 [FALSxxxx] 分块还原每期统计（GetTextResultData 42527 + ChangeXy5LineDataZongHe 28900）。</summary>
	private static List<Xy6Rec> ParsePeriods(XyFuncContext ctx, int cls, int mod, int year)
	{
		List<Xy6Rec> list = new List<Xy6Rec>();
		if (string.IsNullOrEmpty(ctx.Input)) return list;
		string[] names = Xy56.ValueNameTable(cls, mod, year);
		Xy6Rec cur = null;
		foreach (string raw in ctx.Input.Replace("\r", "").Split('\n'))
		{
			string s = raw.Trim();
			if (s.Length == 0) continue;
			int mark = s.IndexOf("[FALS", StringComparison.Ordinal);
			if (mark >= 0)
			{
				int p = mark + 5;
				int num = 0;
				while (p < s.Length && s[p] >= '0' && s[p] <= '9')
				{
					num = num * 10 + (s[p] - '0');
					p++;
				}
				cur = new Xy6Rec();
				cur.Cls = cls;
				cur.Mod = mod;
				cur.Period = num;
				// FALS 编号口径（见 XyFal）：= 该块写的目标期位置 = 基准行 + 1。
				// 老结果文件（本次统一之前窗口4/6 写的）是「FALS = 基准行」，靠同一行的
				// 期号文本区分：文本落在第 num 行 → 老口径；落在 num-1 行或（目标期还没开出、
				// 查不到行）→ 新口径。判不出就按新口径（num - 1）。
				int baseRow = XyFal.BaseOf(num);
				int textRow = RowOfPeriodText(s, ctx.Rows);
				if (textRow >= 0)
				{
					if (textRow == num) baseRow = num;        // 老口径
					else if (textRow == num - 1) baseRow = num - 1;   // 新口径
				}
				if (ctx.Rows != null && baseRow >= 0 && baseRow < ctx.Rows.Count) cur.Drawn = Xy56.Drawn(ctx.Rows[baseRow], cls, ctx.Dir);
				else cur.Drawn = new int[0];
				list.Add(cur);
				continue;
			}
			if (cur == null) continue;
			int a = s.IndexOf('〖');
			int b = s.IndexOf("次〗", StringComparison.Ordinal);
			if (a < 0 || b <= a) continue;
			int times;
			if (!int.TryParse(s.Substring(a + 1, b - a - 1).Trim(), out times)) continue;
			if (times <= 0) continue;
			int colon = s.IndexOf(':', b);
			if (colon < 0) colon = s.IndexOf('：', b);
			if (colon < 0) continue;
			string rest = s.Substring(colon + 1);
			foreach (string rawPart in rest.Split(new[] { ',', '，' }))
			{
				string t = rawPart.Replace("★", "").Replace("☆", "").Replace(" ", "").Trim();
				if (t.Length == 0) continue;
				int hit = MatchName(names, mod, t);
				if (hit > 0) cur.Count[hit] += times;
			}
		}
		return list;
	}

	/// <summary>行里「YYYY年(第)NNN期」落在开奖表第几行；没有/查不到返回 -1。</summary>
	private static int RowOfPeriodText(string s, List<XyVerify.Row> rows)
	{
		if (string.IsNullOrEmpty(s) || rows == null || rows.Count == 0) return -1;
		System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(s, @"(\d{4})年第?(\d{1,3})期");
		if (!m.Success) return -1;
		int y, p;
		if (!int.TryParse(m.Groups[1].Value, out y)) return -1;
		if (!int.TryParse(m.Groups[2].Value, out p)) return -1;
		for (int i = rows.Count - 1; i >= 0; i--)
		{
			if (rows[i] != null && rows[i].Year == y && rows[i].Period == p) return i;
		}
		return -1;
	}

	private static int MatchName(string[] names, int mod, string t)
	{		for (int v = 1; v <= mod; v++)
		{
			string nm = names[v];
			if (!string.IsNullOrEmpty(nm) && nm == t) return v;
		}
		int maxLen = Math.Min(t.Length, 4);
		for (int len = maxLen; len >= 1; len--)
		{
			string tail = t.Substring(t.Length - len);
			for (int v = 1; v <= mod; v++)
			{
				string nm = names[v];
				if (!string.IsNullOrEmpty(nm) && nm == tail) return v;
			}
		}
		return 0;
	}
}

// ---------------------------------------------------------------------------
// 界面按 WindowSpec.CleanName 查名时会去掉 "(1)"（WindowSpecs.Funcs 里带后缀、
// 注册表里的 Name 带后缀），这里再注册一份去后缀的别名，转发到同一实现，
// 保证窗口6 的「分组提取」等功能在界面上点得动。
// ---------------------------------------------------------------------------

/// <summary>别名：分组提取 → 分组提取(1)。</summary>
public sealed class Xy6FenzuTiquAlias : IXyFunc
{
	public string Name { get { return "分组提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return Xy6FenzuTiqu.Xy6RunFenzu(ctx, 0);
	}
}

/// <summary>别名：球模分组提取 → 球模分组提取(1)。</summary>
public sealed class Xy6QiuboFenzuTiquAlias : IXyFunc
{
	public string Name { get { return "球模分组提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return Xy6FenzuTiqu.Xy6RunFenzu(ctx, 1);
	}
}

/// <summary>别名：区域分组提取 → 区域分组提取(1)。</summary>
public sealed class Xy6QuyuFenzuTiquAlias : IXyFunc
{
	public string Name { get { return "区域分组提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return Xy6FenzuTiqu.Xy6RunFenzu(ctx, 2);
	}
}

/// <summary>别名：文件分组提取 → 文件分组提取(1)。</summary>
public sealed class Xy6WenjianFenzuTiquAlias : IXyFunc
{
	public string Name { get { return "文件分组提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return new Xy6WenjianFenzuTiqu().Run(ctx);
	}
}

/// <summary>别名：目录分组提取 → 目录分组提取(1)。</summary>
public sealed class Xy6MuluFenzuTiquAlias : IXyFunc
{
	public string Name { get { return "目录分组提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return new Xy6MuluFenzuTiqu().Run(ctx);
	}
}

/// <summary>别名：文件球模分组提取 → 文件球模分组提取(1)。</summary>
public sealed class Xy6WenjianQiuboFenzuTiquAlias : IXyFunc
{
	public string Name { get { return "文件球模分组提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return new Xy6WenjianQiuboFenzuTiqu().Run(ctx);
	}
}

/// <summary>别名：文件区域分组提取 → 文件区域分组提取(1)。</summary>
public sealed class Xy6WenjianQuyuFenzuTiquAlias : IXyFunc
{
	public string Name { get { return "文件区域分组提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return new Xy6WenjianQuyuFenzuTiqu().Run(ctx);
	}
}

/// <summary>别名：目录球模分组提取 → 目录球模分组提取(1)。</summary>
public sealed class Xy6MuluQiuboFenzuTiquAlias : IXyFunc
{
	public string Name { get { return "目录球模分组提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return new Xy6MuluQiuboFenzuTiqu().Run(ctx);
	}
}

/// <summary>别名：目录区域分组提取 → 目录区域分组提取(1)。</summary>
public sealed class Xy6MuluQuyuFenzuTiquAlias : IXyFunc
{
	public string Name { get { return "目录区域分组提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return new Xy6MuluQuyuFenzuTiqu().Run(ctx);
	}
}

/// <summary>别名：文本同位提取 → 文本同位提取(1)。</summary>
public sealed class Xy6WenbenTongweiAlias : IXyFunc
{
	public string Name { get { return "文本同位提取"; } }

	public string Run(XyFuncContext ctx)
	{
		return new Xy6WenbenTongwei().Run(ctx);
	}
}