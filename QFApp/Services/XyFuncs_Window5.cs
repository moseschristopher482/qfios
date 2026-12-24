using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

// 窗口5 · 结果综合 —— 逐条对照 Dth742 BaseData.cpp 移植（GBK 源码行号见各函数注释）
//   MakeXy5XuanjuanFenzu      45991   旋转分组统计
//     + ShuxingFenzuTonjiData 46143   组内属性统计
//     + ShowXyTongjiShuju     37570   〖N次〗输出
//   MakeXy5AutoFenzu          33113   生成固定号码分组
//   MakeXy5Lianzhongwei       33261   固定号码连中围/连错围（+ CalLianzhongwei 33352）
//   MakeXy5NiuniuToXyFormData 45451   牛牛数据换XY格式
// 「直接分组统计」已在 WorkbenchPage.DoSynth 里实现，本文件不重复注册。

/// <summary>窗口5/6 共用的小工具（取值名、统计行、期次文本、数据目录、参数文本取值）。</summary>
internal static class Xy56
{
	/// <summary>
	/// 原版 m_strTxDir 下的 Xy 目录，对应 App 数据目录（iOS 上 LocalApplicationData 就是沙盒目录）。
	/// </summary>
	public static string DataRoot
	{
		get
		{
			string dir = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
			if (string.IsNullOrEmpty(dir)) dir = Path.GetTempPath();
			string root = Path.Combine(dir, "QFApp");
			return Path.Combine(root, "XY");
		}
	}

	/// <summary>确保目录存在；失败返回 null（原版 PathFileExists / DeleteDirFile 的容错）。</summary>
	public static string EnsureDir(string path)
	{
		try
		{
			if (!Directory.Exists(path)) Directory.CreateDirectory(path);
			return path;
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>按行拆（去 \r，去掉空行，行首尾空白裁掉）—— 对应原版 astrData 只收有内容的行。</summary>
	public static List<string> Lines(string text)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(text)) return list;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length > 0) list.Add(line);
		}
		return list;
	}

	/// <summary>按期次文本（原版 GetFmNianQiText）。</summary>
	public static string Qi(XyFuncContext ctx, int index)
	{
		if (ctx == null || ctx.Rows == null || index < 0 || index >= ctx.Rows.Count) return "";
		XyVerify.Row r = ctx.Rows[index];
		return r.Year + "年第" + r.Period.ToString("000") + "期";
	}

	/// <summary>计算方向名（原版 GetFangxiangNameXy）。</summary>
	public static string FangxiangName(int dir)
	{
		switch (dir)
		{
			case 0: return "平码一";
			case 1: return "平码二";
			case 2: return "平码三";
			case 3: return "平码四";
			case 4: return "平码五";
			case 5: return "平码六";
			case 7: return "平码";
			case 8: return "全码";
			default: return "特码";
		}
	}

	/// <summary>方向对应的号码下标区间（原版 HuodeFangxiangMinMax 44999 / KaichuShuxingBenqi 43456）。</summary>
	public static void DirRange(int dir, out int low, out int high)
	{
		if (dir >= 0 && dir < 7)
		{
			low = high = dir;
			return;
		}
		low = 0;
		high = dir == 7 ? 5 : 6;
	}

	/// <summary>取值显示名（原版 m_NameSxValueDA1Xy[类][值]，与 App 属性表同一套名字）。</summary>
	public static string ValueName(int cls, int v, int year)
	{
		if (v <= 0) return "";
		string name = XyClassValue.ValueName(cls, v, year);
		return name ?? "";
	}

	public static string[] ValueNameTable(int cls, int mod, int year)
	{
		string[] names = new string[mod + 2];
		for (int v = 1; v <= mod; v++) names[v] = ValueName(cls, v, year);
		return names;
	}

	/// <summary>升序去重（原版 CDWordArray + InsertDwordData）。</summary>
	public static List<int> DistinctSorted(int[] cnt, int mod)
	{
		List<int> list = new List<int>();
		for (int v = 1; v <= mod; v++)
		{
			int c = cnt[v];
			if (!list.Contains(c)) list.Add(c);
		}
		list.Sort();
		return list;
	}

	/// <summary>ShowXyTongjiShuju 37570：〖N次〗:取值列表 (N码)，★=特码开出 ☆=平码开出。</summary>
	public static string TongjiText(int[] cnt, int mod, int cls, int year, int[] kaichu, bool maCi)
	{
		StringBuilder sb = new StringBuilder();
		string[] names = ValueNameTable(cls, mod, year);
		List<int> cishu = DistinctSorted(cnt, mod);
		for (int i = 0; i < cishu.Count; i++)
		{
			int k = cishu[i];
			StringBuilder line = new StringBuilder();
			line.Append('〖').Append(k).Append("次〗:");
			int nCode = 0;
			for (int v = 1; v <= mod; v++)
			{
				if (cnt[v] != k) continue;
				if (kaichu != null && v < kaichu.Length && kaichu[v] > 0)
				{
					line.Append(kaichu[v] == 2 ? "★" : "☆");
				}
				line.Append(names[v]).Append(',');
				nCode++;
			}
			if (maCi) line.Append('(').Append(nCode).Append("码)");
			sb.AppendLine(line.ToString());
		}
		return sb.ToString();
	}

	/// <summary>KaichuShuxingBenqi 43456：本期该方向开出的取值（特码=2，平码=1）。</summary>
	public static int[] Kaichu(XyFuncContext ctx, int cls)
	{
		int[] k = new int[50];
		if (ctx == null || ctx.Rows == null || ctx.Rows.Count == 0) return k;
		int pos = Math.Max(0, Math.Min(ctx.EndIndex, ctx.Rows.Count - 1));
		XyVerify.Row row = ctx.Rows[pos];
		int low, high;
		DirRange(ctx.Dir, out low, out high);
		for (int d = low; d <= high && d < 7; d++)
		{
			int v = XyClassValue.Of(cls, row.Balls[d], row.Year);
			if (v > 0 && v < 50 && k[v] < 2) k[v] = d == 6 ? 2 : 1;
		}
		return k;
	}

	/// <summary>某期某方向开出的取值（原版「得到值的位置」：方向号码 → 属性值）。</summary>
	public static int[] Drawn(XyVerify.Row row, int cls, int dir)
	{
		if (row == null) return new int[0];
		int low, high;
		DirRange(dir, out low, out high);
		if (high > 6) high = 6;
		int[] buf = new int[8];
		int n = 0;
		for (int d = low; d <= high; d++)
		{
			int v = XyClassValue.Of(cls, row.Balls[d], row.Year);
			if (v > 0) buf[n++] = v;
		}
		int[] res = new int[n];
		Array.Copy(buf, res, n);
		return res;
	}

	/// <summary>
	/// 把文本里出现的取值名统计成次数 —— ShuxingFenzuTonjiData 46143 + ChangeXy5LineDataZongHe 28900。
	/// 文本形如「〖3次〗:01,05,07」或「05★,12☆,」，逗号分隔，★☆只是标记。
	/// </summary>
	public static int[] CountTokens(List<string> lines, int cls, int mod, int year)
	{
		int[] cnt = new int[50];
		if (lines == null || lines.Count == 0) return cnt;
		string[] names = ValueNameTable(cls, mod, year);
		foreach (string raw in lines)
		{
			string s = raw;
			int a = s.IndexOf('〖');
			int b = s.IndexOf('〗');
			if (a >= 0 && b > a) s = s.Substring(b + 1);
			foreach (string rawPart in s.Split(new[] { ',', '，' }))
			{
				string t = rawPart.Replace("★", "").Replace("☆", "").Replace(" ", "").Trim();
				if (t.Length == 0) continue;
				int hit = 0;
				for (int v = 1; v <= mod && hit == 0; v++)
				{
					string nm = names[v];
					if (!string.IsNullOrEmpty(nm) && nm == t) hit = v;
				}
				if (hit == 0)
				{
					int maxLen = Math.Min(t.Length, 4);
					for (int len = maxLen; len >= 1 && hit == 0; len--)
					{
						string tail = t.Substring(t.Length - len);
						for (int v = 1; v <= mod && hit == 0; v++)
						{
							string nm = names[v];
							if (!string.IsNullOrEmpty(nm) && nm == tail) hit = v;
						}
					}
				}
				if (hit > 0 && hit < 50) cnt[hit]++;
			}
		}
		return cnt;
	}

	/// <summary>从参数文本里取「键=数字」，如「组数=8」。找不到返回 def。</summary>
	public static int KeyInt(string text, string key, int def)
	{
		if (string.IsNullOrEmpty(text)) return def;
		int i = text.IndexOf(key, StringComparison.Ordinal);
		if (i < 0) return def;
		int p = i + key.Length;
		int num = 0;
		bool any = false;
		while (p < text.Length && text[p] >= '0' && text[p] <= '9')
		{
			num = num * 10 + (text[p] - '0');
			p++;
			any = true;
		}
		return any ? num : def;
	}

	/// <summary>固定号码分组（「生成固定号码分组」写、连中/连错围读；也解析输入框里的分组文本）。</summary>
	public static readonly List<int[]> FixedGroups = new List<int[]>();

	/// <summary>解析分组文本：第00001组:01,05,07, 或直接 01,05,07。</summary>
	public static List<int[]> ParseGroups(string text)
	{
		List<int[]> list = new List<int[]>();
		foreach (string line in Lines(text))
		{
			List<int> nums = new List<int>();
			string s = line;
			int colon = s.IndexOf(':');
			if (colon < 0) colon = s.IndexOf('：');
			if (colon >= 0) s = s.Substring(colon + 1);
			foreach (string part in s.Split(new[] { ',', '，', ' ', '\t' }))
			{
				string t = part.Trim();
				if (t.Length == 0) continue;
				int v;
				if (!int.TryParse(t, out v)) continue;
				if (v >= 1 && v <= 49 && !nums.Contains(v)) nums.Add(v);
			}
			if (nums.Count > 0)
			{
				nums.Sort();
				list.Add(nums.ToArray());
			}
		}
		return list;
	}

	public static string NumbersText(int[] nums)
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < nums.Length; i++)
		{
			if (i > 0) sb.Append(',');
			sb.Append(nums[i].ToString("00"));
		}
		return sb.ToString();
	}
}

/// <summary>
/// 旋转分组统计 —— MakeXy5XuanjuanFenzu 45991。
/// 输入框里是结果文本（每行一组结果），每「参数A」行一组，组与组之间只前进一行（首尾相接地旋转），
/// 所以共 nTotal 组；每组做 ShuxingFenzuTonjiData 统计后按 ShowXyTongjiShuju 输出。
/// </summary>
public sealed class Xy5XuanjuanFenzu : IXyFunc
{
	public string Name { get { return "旋转分组统计"; } }

	public string Run(XyFuncContext ctx)
	{
		StringBuilder sb = new StringBuilder();
		int cls = ctx.ClassIdx;
		if (cls < 0 || cls >= XyClassValue.TotalCount) cls = 0;
		int mod = XyClassValue.ModOf(cls);
		if (mod <= 0) mod = 49;
		int year = ctx.Year;
		int lineInGroup = ctx.ParamA;                       // m_nNiuniuCanshuA
		List<string> lines = Xy56.Lines(ctx.Input);
		int total = lines.Count;

		if (lineInGroup < 1 || lineInGroup > 10000 || lineInGroup > total)
		{
			sb.AppendLine(string.Format(
				"旋转分组出错:设置每组{0}行,共有{1}行,行数不在(1至10000)内,或总行数不够分组。",
				lineInGroup, total));
			sb.AppendLine();
			return sb.ToString();
		}

		// 原版：把前 (每组行数-1) 行接在文件末尾，然后按行滑动读取
		List<string> rot = new List<string>(lines);
		if (total > lineInGroup)
		{
			for (int i = 0; i < lineInGroup - 1; i++) rot.Add(lines[i]);
		}

		int groupCur = total == lineInGroup ? 1 : total;
		sb.AppendLine(string.Format("旋转分组基本情况:共{0}有效行,每分组{1}行,可旋转{2}组。",
			total, lineInGroup, groupCur));

		int[] kaichu = Xy56.Kaichu(ctx, cls);
		string fangxiang = Xy56.FangxiangName(ctx.Dir);
		// 期数口径（2026-12-10 统一）：块头写目标期、FALS 写目标期位置（BaseData.cpp 46093
		// `%s[FALS%04d]` 的 %s 与 %04d 同源，都是期次框那一期 = 目标期）。
		string qi = XyFal.TargetQiB(ctx.Rows, ctx.EndIndex);
		int pos = XyFal.OfBase(Math.Max(0, Math.Min(ctx.EndIndex, ctx.Rows != null && ctx.Rows.Count > 0 ? ctx.Rows.Count - 1 : 0)));

		for (int g = 0; g < groupCur; g++)
		{
			List<string> win = new List<string>();
			for (int k = 0; k < lineInGroup; k++) win.Add(rot[g + k]);
			int[] cnt = Xy56.CountTokens(win, cls, mod, year);
			sb.AppendLine();
			sb.AppendLine(string.Format("{0}[FALS{1}],第{2}组,{3},旋转数据:",
				qi, pos.ToString("0000"), g + 1, fangxiang));
			sb.Append(Xy56.TongjiText(cnt, mod, cls, year, kaichu, true));
		}
		return sb.ToString();
	}
}

/// <summary>
/// 生成固定号码分组 —— MakeXy5AutoFenzu 33113。
/// 参数A=每组号码个数(3..40)，参数B=组间相同个数，参数文本里可写「组数=N」（不写=尽量多）。
/// 生成结果同时写进 App 数据目录 Xy\固定号码\固定NN组.dat，供连中围/连错围直接使用。
/// </summary>
public sealed class Xy5AutoFenzu : IXyFunc
{
	public string Name { get { return "生成固定号码分组"; } }

	public string Run(XyFuncContext ctx)
	{
		StringBuilder sb = new StringBuilder();
		int perGroup = ctx.ParamA;                        // m_nNiuniuCanshuA 每组号码
		int maxSame = ctx.ParamB;                         // m_nNiuniuCanshuB 组间相同个数
		int need = Xy56.KeyInt(ctx.ParamAText, "组数=", 0); // m_anXy5Second[5] 需要的组数，0=尽量多
		if (maxSame < 0) maxSame = 0;
		if (perGroup < 3 || perGroup > 40 || maxSame >= perGroup)
		{
			sb.AppendLine(string.Format("每组号码{0}不在范围(3-40)中,或组间相同个数{1}太大.",
				perGroup, maxSame));
			sb.AppendLine();
			return sb.ToString();
		}

		string needText;
		int maxGroup;
		if (need > 0)
		{
			needText = "需要" + need + "组数据";
			maxGroup = need;
		}
		else
		{
			needText = "需要尽量多组数据";
			maxGroup = 1000000;
		}
		sb.AppendLine(string.Format("生成固定号码组条件:{0},每组{1}个号码,组间相同{2}个",
			needText, perGroup, maxSame));

		// 原版 srand((UINT)time(NULL))：每次运行结果不同
		Random rnd = new Random(Environment.TickCount);
		List<int[]> found = new List<int[]>();
		int maxAttempt = need > 0 ? need * 2000 + 2000 : 20000;
		if (maxAttempt > 200000) maxAttempt = 200000;
		int attempt = 0;

		while (found.Count < maxGroup && attempt < maxAttempt)
		{
			attempt++;
			// 产生号码：每组 perGroup 个互不相同的号码
			int[] pick = new int[perGroup];
			int n = 0;
			int guard = 0;
			while (n < perGroup && guard < 10000)
			{
				guard++;
				int v = rnd.Next(49) + 1;
				bool dup = false;
				for (int i = 0; i < n; i++) if (pick[i] == v) { dup = true; break; }
				if (!dup) pick[n++] = v;
			}
			if (n != perGroup) continue;
			Array.Sort(pick);

			// 组间相同个数判断：与已存每组比，相同个数 > maxSame 就作废
			bool valid = true;
			for (int i = 0; i < found.Count && valid; i++)
			{
				int same = 0;
				int[] old = found[i];
				for (int k = 0; k < pick.Length; k++)
				{
					for (int j = 0; j < old.Length; j++)
					{
						if (pick[k] == old[j]) { same++; break; }
					}
				}
				if (same > maxSame) valid = false;
			}
			if (!valid) continue;
			found.Add(pick);
		}

		for (int i = 0; i < found.Count; i++)
		{
			sb.Append("第").Append((i + 1).ToString("00000")).Append("组:");
			sb.AppendLine(Xy56.NumbersText(found[i]) + ",");
		}

		// 存盘（原版写 Xy\固定号码\固定NN组.dat 的 XIAZHU 记录；这里按扩展名写 220 字节二进制，
		// 与 APK 自带的 固定24组.dat/固定25组.dat 同格式，见 Services/FixedNumberGroup.cs）
		string dir = Xy56.EnsureDir(Path.Combine(Xy56.DataRoot, "固定号码"));
		string file = null;
		if (dir != null)
		{
			string target = Path.Combine(dir, "固定" + perGroup.ToString("00") + "组.dat");
			file = FixedNumberGroup.Save(target, found);
		}

		// 内存里也留一份（原版下一个功能读文件，本版不必落盘也能连做）
		Xy56.FixedGroups.Clear();
		for (int i = 0; i < found.Count; i++) Xy56.FixedGroups.Add(found[i]);

		sb.AppendLine(string.Format("获得了{0}组有效数据,保存到了[{1}]中。",
			found.Count, file ?? "(未能写入数据目录)"));
		return sb.ToString();
	}
}

/// <summary>
/// 固定号码连中围 / 连错围 —— MakeXy5Lianzhongwei 33261 + CalLianzhongwei 33352。
/// 参数A=每块组数(100..100000)，参数B=取第几块(≥1)。
/// 数据来自「生成固定号码分组」（内存或 Xy\固定号码\默认分组.dat），也可以直接把分组文本粘到输入框。
/// 说明：源码里 nCuowei 只用于每段标题的「中/错」二字，统计口径（连中几期）两者完全一样，这里保持一致。
/// </summary>
public abstract class Xy5LianweiBase : IXyFunc
{
	private readonly int _cuowei;

	protected Xy5LianweiBase(int cuowei)
	{
		_cuowei = cuowei;
	}

	public string Name
	{
		get { return _cuowei == 0 ? "固定号码连中围" : "固定号码连错围"; }
	}

	public string Run(XyFuncContext ctx)
	{
		StringBuilder sb = new StringBuilder();
		if (ctx.Rows == null || ctx.Rows.Count == 0)
		{
			sb.AppendLine("开奖记录还没载入。");
			return sb.ToString();
		}
		List<int[]> groups = new List<int[]>();
		if (Xy56.FixedGroups.Count > 0)
		{
			groups.AddRange(Xy56.FixedGroups);
		}
		else
		{
			// 退到文件：Xy\固定号码\默认分组.dat（原版就是读它），没有就取最近生成的「固定NN组.dat」
			string fixDir = Path.Combine(Xy56.DataRoot, "固定号码");
			try
			{
				string file = Path.Combine(fixDir, "默认分组.dat");
				if (!File.Exists(file) && Directory.Exists(fixDir))
				{
					string[] all = Directory.GetFiles(fixDir, "固定*组.dat");
					if (all.Length > 0)
					{
						Array.Sort(all);
						file = all[0];
					}
				}
				// 优先按 220 字节二进制 .dat 读（APK 原格式），不像二进制就退回文本行
				if (File.Exists(file)) groups.AddRange(FixedNumberGroup.Load(file));
			}
			catch (Exception)
			{
			}
		}
		if (groups.Count == 0)
		{
			groups.AddRange(Xy56.ParseGroups(ctx.Input));
		}
		if (groups.Count == 0)
		{
			sb.AppendLine("没有固定号码分组数据：请先做「生成固定号码分组」，或把分组文本(第00001组:01,05,07)粘贴到输入框。");
			return sb.ToString();
		}

		int perBlock = ctx.ParamA;                       // m_anXy5Second[20] 每块组数
		if (perBlock < 100) perBlock = 100;
		else if (perBlock > 100000) perBlock = 100000;
		int block = ctx.ParamB;                          // m_anXy5Second[12] 第几块
		if (block < 1) block = 1;

		int nMaxRow = groups.Count;
		int rowEnd = block * perBlock;
		if (rowEnd > nMaxRow) rowEnd = nMaxRow;
		int rowBegin = nMaxRow - perBlock;

		int dir = ctx.Dir;
		if (dir < 0 || dir > 6) dir = 6;
		int posScroll = Math.Max(0, Math.Min(ctx.EndIndex, ctx.Rows != null && ctx.Rows.Count > 0 ? ctx.Rows.Count - 1 : 0));
		string fangxiang = Xy56.FangxiangName(ctx.Dir);
		string qi = Xy56.Qi(ctx, posScroll);

		sb.AppendLine(string.Format("■{0}的{1}方向连中围(共{2}条数据,每块{3}组,取第{4}块)",
			qi, fangxiang, nMaxRow, perBlock, block));

		if (rowBegin <= 0 || rowEnd <= rowBegin)
		{
			sb.AppendLine("文件中记录条数不够.");
			return sb.ToString();
		}

		// 本期与下一期的开奖（原版 anSpecialNo / nSpecialNoNext）
		int nSpecialNoNext = 0;
		if (ctx.Rows != null && posScroll + 1 < ctx.Rows.Count) nSpecialNoNext = ctx.Rows[posScroll + 1].Balls[dir];
		else nSpecialNoNext = 0;

		// 连中(几期) → 分组条数 / 累计号码次数
		int lim = (ctx.Rows == null ? 0 : ctx.Rows.Count) + 2;
		if (lim < 8) lim = 8;
		int maxGroup = 0;
		int[] perCi = new int[lim];
		int[][] heji = new int[lim][];
		List<string>[] detail = new List<string>[lim];

		for (int row = rowBegin; row < rowEnd; row++)
		{
			int[] grp = groups[row];
			int meiHua = 0;
			int p = posScroll;
			while (p > 0)
			{
				int v = ctx.Rows[p].Balls[dir];
				bool hit = false;
				for (int k = 0; k < grp.Length; k++) if (grp[k] == v) { hit = true; break; }
				if (!hit) break;
				meiHua++;
				p--;
			}
			if (meiHua <= 0) continue;
			if (meiHua >= lim) meiHua = lim - 1;
			if (meiHua > maxGroup) maxGroup = meiHua;
			perCi[meiHua]++;
			if (heji[meiHua] == null) heji[meiHua] = new int[50];
			if (detail[meiHua] == null) detail[meiHua] = new List<string>();

			StringBuilder line = new StringBuilder();
			line.Append('【').Append("数据组").Append((row + 1).ToString("00000")).Append('】');
			for (int k = 0; k < grp.Length; k++)
			{
				int v = grp[k];
				heji[meiHua][v]++;
				line.Append(v.ToString("00"));
				line.Append(v == nSpecialNoNext ? "★," : ",");
			}
			line.Append(' ');
			detail[meiHua].Add(line.ToString());
		}

		string zhongcuo = _cuowei == 0 ? "中" : "错";
		for (int nRow = 1; nRow <= maxGroup; nRow++)
		{
			if (perCi[nRow] <= 0) continue;
			sb.AppendLine(string.Format("连{0}{1}期数据围({2}条):", zhongcuo, nRow.ToString("00"), perCi[nRow]));
			if (detail[nRow] != null)
			{
				foreach (string d in detail[nRow]) sb.AppendLine(d);
			}
			sb.Append(Xy56.TongjiText(heji[nRow], 49, 0, ctx.Year, null, false));
		}
		return sb.ToString();
	}
}

/// <summary>固定号码连中围。</summary>
public sealed class Xy5Lianzhongwei : Xy5LianweiBase
{
	public Xy5Lianzhongwei() : base(0)
	{
	}
}

/// <summary>固定号码连错围。</summary>
public sealed class Xy5Liancuowei : Xy5LianweiBase
{
	public Xy5Liancuowei() : base(1)
	{
	}
}

/// <summary>
/// 牛牛数据换XY格式 —— MakeXy5NiuniuToXyFormData 45451。
/// 牛牛行「共3次：01,05,07 = x」换成「〖3次〗:01,05,07」；
/// 含 ' 的行前面加期次标记 [FALSxxxx]，含 . 的行后面多空一行（源码原样）。
/// </summary>
public sealed class Xy5NiuniuToXy : IXyFunc
{
	public string Name { get { return "牛牛数据换XY格式"; } }

	public string Run(XyFuncContext ctx)
	{
		StringBuilder sb = new StringBuilder();
		// 期数口径（2026-12-10 统一）：牛牛数据的块头 = 目标期，FALS = 目标期位置
		// （BaseData.cpp 45471 `%s[FALS%04d]` 两个参数同源）。
		int baseRow = Math.Max(0, Math.Min(ctx.EndIndex, ctx.Rows != null && ctx.Rows.Count > 0 ? ctx.Rows.Count - 1 : 0));
		string qiText = XyFal.TargetQiB(ctx.Rows, baseRow) + "[FALS" + XyFal.OfBase(baseRow).ToString("0000") + "]";
		int lineCount = 0;
		int validLine = 0;
		string text = (ctx.Input ?? "").Replace("\r", "");
		string[] lines = text.Split('\n');
		for (int i = 0; i < lines.Length; i++)
		{
			string s = lines[i];
			if (s.Length == 0 && i == lines.Length - 1) continue;   // 末尾空行不算
			lineCount++;
			int p1 = s.IndexOf('共');
			if (p1 < 0 || p1 >= 3) continue;                        // 源码 nPos1 < 3
			int p2 = s.IndexOf('次', p1 + 1);
			if (p2 <= p1 || p2 >= 20) continue;                     // 源码 nPos2 < 20
			int value;
			string numText = s.Substring(p1 + 1, p2 - p1 - 1).Trim();
			if (!int.TryParse(numText, out value)) value = 0;

			int p3 = p2 + 1;
			if (p3 < s.Length && (s[p3] == '：' || s[p3] == ':')) p3++;
			string rest = s.Substring(p3);

			bool charBegin = rest.IndexOf('\'') > 0 ? true : false; // 源码 strPlus.Find("'") > 0
			bool charReturn = rest.IndexOf('.') > 0 ? true : false; // 源码 strPlus.Find(".") > 0
			int eq = rest.IndexOf(" =", StringComparison.Ordinal);
			if (eq > 0) rest = rest.Substring(0, eq);

			validLine++;
			string line = "〖" + value + "次〗:" + rest;
			if (charBegin) line = qiText + "\n" + line;
			if (charReturn) line = line + "\n";
			sb.AppendLine(line);
		}
		sb.AppendLine("处理了" + lineCount + "行,找到" + validLine + "组数据.");
		return sb.ToString();
	}
}
