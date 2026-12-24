using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>一次「方案级功能」的执行结果：页面拿它做明确反馈（成功/失败 + 摘要 + 正文 + 落盘位置）。</summary>
public sealed class PlanOpResult
{
	public bool Ok;
	public string Title = "";
	/// <summary>一行摘要（弹框标题下那行，如「3 个文件 / 12 组结果」）。</summary>
	public string Summary = "";
	/// <summary>完整正文（进结果区，也常常就是落盘的文本）。</summary>
	public string Text = "";
	/// <summary>写到哪个文件/目录（空 = 不落盘）。</summary>
	public string Path = "";
	/// <summary>这次用的是哪个目录（桌面版用来在结果区第一行显示「目录：…（来自左侧选中）」）。</summary>
	public string DirNote = "";

	public static PlanOpResult Fail(string title, string msg)
	{
		return new PlanOpResult { Ok = false, Title = title, Summary = msg, Text = "[" + title + "] 失败：" + msg };
	}
}

/// <summary>
/// 方案运算页（窗口7）的「方案级功能」—— 照逍遥原版窗口7 的「功能」下拉
/// （<c>IDC_XIAOYAO7_COMBO8</c> → <c>g_BaseData.m_anXy7SetValue[37]</c>）补的。
///
/// 源码对照（Dth742，GBK；物品名来自 Dth742.rc:2117-2135 的 DLGINIT，我按 GBK 解出来的）：
///   idx0 计算方案        XiaoYaoDlg.cpp:255  CBaseData::MakeFanganComputer        （本页「执行」已有）
///   idx1 删除方案部分结果 XiaoYaoDlg.cpp:270  CBaseData::MakeShanFaRecord          BaseData.cpp:44355
///   idx2 目录连算        XiaoYaoDlg.cpp:276  CBaseData::MuluFanganLianshuan       BaseData.cpp:60931
///   idx3 新目录连算      XiaoYaoDlg.cpp:288  CBaseData::MuluFanganLianshuanNew    BaseData.cpp:61102（源码空实现）
///   idx4 连算结果        XiaoYaoDlg.cpp:296  直接开 3 个文件/目录（无计算）
///   idx5 目录方案同位    XiaoYaoDlg.cpp:321  CBaseData::MuluFanganTongwei         BaseData.cpp:44489
///   idx6 目录方案提取    XiaoYaoDlg.cpp:326  CBaseData::MakeMuluTiqu              BaseData.cpp:45873
///   idx7 合并方案结果    XiaoYaoDlg.cpp:331  CBaseData::MakeHebingFaResult        BaseData.cpp:54077
///   idx8 目录自动        XiaoYaoDlg.cpp:344  CBaseData::MuluAutoShengchengFangan  BaseData.cpp:55139
///   idx9 幸运方案变化    XiaoYaoDlg.cpp:349  CBaseData::MuluXinyunFanganShengji   BaseData.cpp:59004
///   idx10 方案自动       XiaoYaoDlg.cpp:5514 CBaseData::MakeXy7AutoFanganComputer BaseData.cpp:53777
///   idx11 固定方案扩展   XiaoYaoDlg.cpp:5516 CBaseData::MakeXy7GudingFaKuozan    BaseData.cpp:53641
///
/// 本文件只做**文件层面**的事（读写 方案结果/方案连算、目录枚举、汇总），
/// 一步计算都不碰 —— 计算走已注册功能（XyFuncRegistry）和已有引擎（XyFanResult/XyFanTiqu）。
///
/// 落盘口径（源码）：
///   XY\方案结果\&lt;方案组之后的相对名小写&gt;.txt   —— BaocunFanganResult 40963 写的一期一块
///   XY\方案连算\&lt;目录相对名&gt;.txt              —— MuluFanganLianshuan 61058
///   XY\方案连算\目录连算.txt                     —— MuluFanganLianshuan 61069（整屏文本）
///
/// 块标记：<c>---------------[FALS0001]---------------</c>，0001 = 目标期位置（见 XyFal.cs）。
/// </summary>
public static class PlanMoreFuncs
{
	/// <summary>方案结果块的标记前缀（BaseData.cpp:40971 / 44439 / 54088 同一串）。</summary>
	public const string MarkPrefix = "---------------[FALS";

	/// <summary>
	/// 落盘根目录（空 = 沿用 <c>XyDirs.Root</c>，手机端/逍遥同目录行为不变）。
	///
	/// 桌面版（XBXY）默认**只读逍遥**，所以读还走 <c>XyDirs.Root</c>（逍遥的 方案结果），
	/// 而写全部落到这个覆盖根（<c>&lt;exe&gt;\输出\</c>），除非用户显式 --write。
	/// 读、写根拆开后，源码那套「读写同一个 方案结果 目录」的语义在本程序里仍然成立，
	/// 只是写不会碰逍遥目录。
	/// </summary>
	public static string OutRoot;

	/// <summary>输出根：OutRoot 优先，否则 XyDirs.Root。</summary>
	public static string ResultRoot
	{
		get { return string.IsNullOrEmpty(OutRoot) ? XyDirs.Root : OutRoot; }
	}

	/// <summary>写盘用的 方案结果 目录（读仍用 XyDirs.ResultDir / XyFanResult 那一套）。</summary>
	public static string ResultOutDir
	{
		get { return Path.Combine(ResultRoot, "方案结果"); }
	}

	/// <summary>%sXy\方案连算（源码里没有独立常量，61058/61069 直接拼的）。写盘用 ResultRoot。</summary>
	public static string LianshuanDir
	{
		get { return Path.Combine(ResultRoot, "方案连算"); }
	}

	// ---------------------------------------------------------------- 目录/名称

	/// <summary>递归列出目录下所有 .fan（源码 ShoujiFanganNameAll 43162 的等价物）。</summary>
	public static List<string> ListFans(string dir)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return list;
		try
		{
			list.AddRange(Directory.GetFiles(dir, "*.fan", SearchOption.AllDirectories));
		}
		catch (Exception)
		{
		}
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list;
	}

	/// <summary>
	/// 方案组之后的相对名（小写、无 .fan）—— 方案结果文件就是按它命名
	/// （源码 ShoujiNameJutiFangan 43123：找 "方案组" 取后面、MakeLower、去掉 ".fan"）。
	/// </summary>
	public static string RelName(string fanPath)
	{
		return XyFanResult.ShortName(fanPath ?? "");
	}

	/// <summary>目录名本身变成落盘用的名字：&lt;XY&gt;\方案组\各类 → 各类；不在方案组下就只取目录名。</summary>
	public static string DirRelName(string dir)
	{
		if (string.IsNullOrEmpty(dir)) return "";
		string s = dir.Replace('/', '\\').TrimEnd('\\');
		int p = s.IndexOf("方案组", StringComparison.Ordinal);
		if (p >= 0)
		{
			s = s.Substring(p + 3).Trim('\\');
			return s.Length == 0 ? "方案组" : s;
		}
		try
		{
			string n = Path.GetFileName(s);
			return string.IsNullOrEmpty(n) ? "方案组" : n;
		}
		catch (Exception)
		{
			return "方案组";
		}
	}

	// ---------------------------------------------------------------- 块读写

	/// <summary>
	/// 写盘编码（默认 UTF-8 无 BOM，和手机端一致）。
	/// 逍遥的 方案结果/方案连算 是 GBK；桌面版 --write 写回逍遥时切成 GBK，
	/// 否则逍遥自己读会是乱码。
	/// </summary>
	public static Encoding WriteEncoding = new UTF8Encoding(false);

	/// <summary>
	/// 读结果文本：先按严格 UTF-8 解，失败再按 GBK（逍遥原版编码）解。
	/// 两种编码的结果文件混在一个目录里也能读，不会出现「锟斤拷」。
	/// </summary>
	public static string ReadTextFile(string path)
	{
		if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
		byte[] raw;
		try
		{
			raw = File.ReadAllBytes(path);
		}
		catch (Exception)
		{
			return null;
		}
		if (raw.Length >= 3 && raw[0] == 0xEF && raw[1] == 0xBB && raw[2] == 0xBF)
			return Encoding.UTF8.GetString(raw, 3, raw.Length - 3);
		try
		{
			return new UTF8Encoding(false, true).GetString(raw);
		}
		catch (Exception)
		{
			try
			{
				Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
				return Encoding.GetEncoding(936).GetString(raw);
			}
			catch (Exception)
			{
				return Encoding.UTF8.GetString(raw);
			}
		}
	}

	/// <summary>读「位置 → 该期文本」（引擎同一份块格式，编码自动识别 UTF-8 / GBK）。</summary>
	public static List<KeyValuePair<int, string>> ReadBlocks(string path)
	{
		List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
		string text = ReadTextFile(path);
		if (string.IsNullOrEmpty(text)) return list;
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

	/// <summary>按位置升序整文件重写（BaocunFanganResult 40963 的写盘格式）。</summary>
	public static void WriteBlocks(string path, List<KeyValuePair<int, string>> blocks)
	{
		if (string.IsNullOrEmpty(path)) return;
		string dir = Path.GetDirectoryName(path);
		if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
		List<KeyValuePair<int, string>> sorted = new List<KeyValuePair<int, string>>(blocks ?? new List<KeyValuePair<int, string>>());
		sorted.Sort(delegate (KeyValuePair<int, string> a, KeyValuePair<int, string> b) { return a.Key.CompareTo(b.Key); });
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < sorted.Count; i++)
		{
			sb.Append(MarkPrefix).Append(sorted[i].Key.ToString("0000")).Append("]---------------\r\n");
			string t = sorted[i].Value ?? "";
			sb.Append(t);
			if (!t.EndsWith("\n", StringComparison.Ordinal)) sb.Append("\r\n");
		}
		File.WriteAllText(path, sb.ToString(), WriteEncoding);
	}

	// ---------------------------------------------------------------- idx7 合并方案结果

	/// <summary>
	/// 合并方案结果 —— MakeHebingFaResult(BaseData.cpp:54077)。
	///
	/// 源码行为：用户在**文件夹选择框**（XiaoYaoDlg.cpp:331）里选一个目录，
	/// 函数把「当前方案目录」里的每个方案，去那个目录里读同名结果 txt
	/// （<c>strRoot = &lt;当前方案目录&gt;\&lt;相对名&gt;.txt</c>，54096-54126 用 Replace 把当前目录换成所选目录），
	/// 只保留 期次 ∈ [目标期-连算期+1, 目标期] 的块（54100-54102/54169），
	/// 再用 BaocunFanganResult 追加进 <c>XY\方案结果\&lt;相对名&gt;.txt</c>（54126/54162）。
	/// 结果文本：<c>收集了%d个方案</c>(54113) → <c>找到了%d个文件,添加了%d组方案结果</c>(54203)。
	///
	/// 本版实现：先把所选目录（含 方案结果/ 方案组/ 两层）里的结果 txt 做成
	/// 「相对名 → 文件」表，再和方案目录里的方案求交集。和源码逐方案找文件的判定等价，
	/// 但方案组有 5 万多个 .fan 时不用做十几万次 File.Exists。
	/// 写盘走 <see cref="ResultOutDir"/>（桌面版 = &lt;exe&gt;\输出\方案结果）。
	/// </summary>
	public static PlanOpResult MergeResults(string planDir, string sourceDir, int posFrom, int posTo)
	{
		PlanOpResult r = new PlanOpResult { Title = "合并方案结果" };
		if (string.IsNullOrEmpty(planDir) || !Directory.Exists(planDir))
			return PlanOpResult.Fail(r.Title, "方案目录不存在：" + planDir);
		if (string.IsNullOrEmpty(sourceDir) || !Directory.Exists(sourceDir))
			return PlanOpResult.Fail(r.Title, "合并来源目录不存在（先选一个目录）");

		List<string> fans = ListFans(planDir);
		StringBuilder sb = new StringBuilder();
		sb.Append("合并方案结果（MakeHebingFaResult 54077）\n");
		sb.Append("方案目录：").Append(planDir).Append('\n');
		sb.Append("合并来源：").Append(sourceDir).Append("（只按源码口径 <来源>\\Xy\\方案组\\<相对名>.txt 找，不兜底）\n");
		sb.Append("期次范围：").Append(posFrom).Append(" ~ ").Append(posTo).Append("（FALS 位置）\n");
		sb.Append("收集了").Append(fans.Count).Append("个方案.\n\n");

		int hitFiles = 0, missFiles = 0, totalBlocks = 0;
		foreach (string fan in fans)
		{
			string rel = RelName(fan);
			string src = SourceResultPath(sourceDir, rel);
			if (string.IsNullOrEmpty(src) || !File.Exists(src))
			{
				missFiles++;
				if (missFiles <= 5) sb.Append('[').Append(rel).Append("] 来源里没有这个结果文件（").Append(src).Append("）\n");
				continue;
			}
			List<KeyValuePair<int, string>> blocks = ReadBlocks(src);
			int kept = 0;
			for (int i = 0; i < blocks.Count; i++)
			{
				if (blocks[i].Key < posFrom || blocks[i].Key > posTo) continue;
				// 块号就是 FALS 位置（BaocunFanganResult 40963 写的同一口径），按它写回
				SaveBlock(ResultOutDir, rel, blocks[i].Key, blocks[i].Value);
				kept++;
			}
			if (kept > 0)
			{
				hitFiles++;
				totalBlocks += kept;
				sb.Append('[').Append(rel).Append("] 取 ").Append(kept).Append(" 块 ← ").Append(src).Append('\n');
			}
			else
			{
				missFiles++;
				sb.Append('[').Append(rel).Append("] 该期间没数据，跳过（源 ").Append(src).Append("）\n");
			}
		}

		string line = "找到了" + hitFiles + "个文件,添加了" + totalBlocks + "组方案结果.";
		sb.Append('\n').Append(line);
		if (missFiles > 0) sb.Append("（另有 ").Append(missFiles).Append(" 个方案在来源目录里没有对应结果）");
		sb.Append('\n');
		sb.Append("落盘：").Append(ResultOutDir).Append("\\<方案相对名>.txt\n");

		r.Ok = totalBlocks > 0;
		r.Summary = line;
		r.Text = sb.ToString();
		r.Path = ResultOutDir;
		return r;
	}

	/// <summary>
	/// 源码口径的「外来结果文件」路径（MakeHebingFaResult 54122-54126）：
	///   strRoot = "&lt;TxDir&gt;Xy\方案组\&lt;相对名&gt;.txt"，再把「当前方案目录前缀」替换成用户选定的来源目录前缀，
	///   ⇒ <c>&lt;来源&gt;\&lt;相对名&gt;.txt</c>；当来源就是整个 方案组 时等价于
	///   <c>&lt;来源&gt;\Xy\方案组\&lt;相对名&gt;.txt</c>。
	/// 不做「根 / 方案结果 / 方案组」三层兜底 —— 选错目录就是找不到，源码也是这样。
	/// </summary>
	private static string SourceResultPath(string sourceDir, string rel)
	{
		if (string.IsNullOrEmpty(sourceDir) || string.IsNullOrEmpty(rel)) return "";
		string s = sourceDir.TrimEnd('\\', '/');
		string r = rel.Replace('/', '\\').TrimStart('\\');
		// 严格按源码：只拼 <来源>\Xy\方案组\<相对名>.txt，不做任何兜底/回退。
		return Path.Combine(s, "Xy", "方案组", r + ".txt");
	}

	/// <summary>
	/// 目录连算的直接产物（不再靠事后按文本切段猜块号）。
	/// 块号 = FALS 编号（= 基准行 + 1，见 XyFal），和源码 BaocunFanganResult(nQici) 同一口径。
	/// </summary>
	public sealed class LianshuanOutput
	{
		/// <summary>目录相对名（「方案组」之后的那段）。</summary>
		public string DirRel = "";
		/// <summary>整屏文本（= 逍遥 方案连算\目录连算.txt 的内容，全程 CRLF）。</summary>
		public string Text = "";
		/// <summary>每期一块的汇总（写 方案连算\&lt;目录相对名&gt;.txt）。</summary>
		public readonly List<KeyValuePair<int, string>> Blocks = new List<KeyValuePair<int, string>>();
		/// <summary>本次连算的输出根（方案结果/方案连算 都写在它下面）。</summary>
		public string Root = "";
	}

	/// <summary>最近一次「目录连算」的结构化结果（DirSeries 填，SaveLianshuan 用）。</summary>
	public static LianshuanOutput LastLianshuan;

	/// <summary>最近一次「目录连算」的失败原因（非空时 SaveLianshuan 不再写盘）。</summary>
	public static string LastLianshuanError = "";

	/// <summary>
	/// 写一个方案的当期结果块 —— 源码在 CFanganXy::FanganComputer 末尾
	/// （FanganXy.cpp:1206-1218）用 BaocunFanganResult 写
	/// <c>XY\方案结果\&lt;方案相对名&gt;.txt</c>：按 FALS 期号升序插入、同期整块覆盖。
	/// 落盘根用 <see cref="ResultOutDir"/>（桌面版默认 &lt;exe&gt;\输出\方案结果）。
	/// </summary>
	/// <param name="fanPath">方案的 .fan 全路径（用它算相对名）。</param>
	/// <param name="basePos">基准行（0 基）；写盘块号 = basePos + 1（XyFal）。</param>
	/// <param name="blockText">该期整块文本（含「方案: …」头行，CRLF 结尾）。</param>
	public static void SaveResultBlock(string fanPath, int basePos, string blockText)
	{
		if (string.IsNullOrEmpty(fanPath) || basePos < 0) return;
		SaveBlock(ResultOutDir, RelName(fanPath), XyFal.OfBase(basePos), blockText);
	}

	/// <summary>按块写回一个结果文件（= BaocunFanganResult 的「同期覆盖 + 按位置排序」）。</summary>
	private static void SaveBlock(string resultDir, string rel, int key, string value)
	{
		if (string.IsNullOrEmpty(rel)) return;
		string path = Path.Combine(resultDir, rel + ".txt");
		List<KeyValuePair<int, string>> blocks = ReadBlocks(path);
		for (int i = blocks.Count - 1; i >= 0; i--)
		{
			if (blocks[i].Key == key) blocks.RemoveAt(i);
		}
		blocks.Add(new KeyValuePair<int, string>(key, value ?? ""));
		WriteBlocks(path, blocks);
	}

	/// <summary>
	/// 某方案的结果文件：**优先本程序输出根**（桌面版 &lt;exe&gt;\输出\方案结果），
	/// 没有再退回逍遥那套 XyFanResult.FileOf。手机端两个根是同一个，行为不变。
	/// 这样「合并方案结果」刚写进 输出\ 的块，紧接着的「同位 / 提取」就能读到。
	/// </summary>
	private static string ResultFileOf(string fan)
	{
		string rel = RelName(fan);
		if (!string.IsNullOrEmpty(rel))
		{
			try
			{
				string p = Path.Combine(ResultOutDir, rel + ".txt");
				if (File.Exists(p)) return p;
			}
			catch (Exception)
			{
			}
		}
		return XyFanResult.FileOf(fan);
	}

	/// <summary>
	/// HuodeFaJieguoQianqiData 44607 的等价物，只是文件路径走 <see cref="ResultFileOf"/>：
	/// 取 [posEnd-qishu, posEnd] 共 qishu+1 期的结果，只有各期公式类一致才返回 true。
	/// </summary>
	private static bool LoadPeriods(string fan, int posEnd, int qishu, int year,
		out List<XyZhu> periods, out List<int> poses, out int commonCls)
	{
		periods = new List<XyZhu>();
		poses = new List<int>();
		commonCls = -1;
		int basePos = posEnd - qishu;
		if (qishu < 0 || basePos < 1) return false;

		List<KeyValuePair<int, string>> blocks = ReadBlocks(ResultFileOf(fan));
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

	// ---------------------------------------------------------------- idx1 删除方案部分结果

	/// <summary>
	/// 删除方案部分结果 —— MakeShanFaRecord(BaseData.cpp:44355)。
	///
	/// 源码：<c>nQici = m_anXy7Second[30]</c>（目标期位置）；<c>m_anXy7Second[31] &gt; 10</c>
	/// 就减连算期数，否则减 100（44363-44367）；然后对
	/// <c>XY\方案结果</c> 和 <c>XY\方案连算</c> 两个目录**递归**处理每个 .txt
	/// （DeleteFanganInMulu 44388），把 <c>[FALS0000]</c> 号 &lt;= nQici 的块全删掉
	/// （ShanRecordInFaFile 44431：读到号 &lt;= nQici 就停，前面已写的不动）。
	/// 结果文本：<c>对%d个文件删除了%s前的方案记录</c>（44375）。
	/// </summary>
	public static PlanOpResult DeletePartialResults(int posTo, int terms, List<XyVerify.Row> rows = null)
	{
		PlanOpResult r = new PlanOpResult { Title = "删除方案部分结果" };
		int keep = terms > 10 ? terms : 100;         // 源码 44364-44367
		int threshold = posTo - keep;                // 源码 44363-44367 的 nQici
		// 源码 44375 的 "%s" 是 GetFmNianQiText(nQici)（"2026年240期"这种期次文本），不是裸位置数字
		string qiText = "";
		try
		{
			if (rows != null && threshold >= 0 && threshold < rows.Count) qiText = XyFal.TargetQi(rows, threshold);
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(qiText)) qiText = "位置" + Math.Max(0, threshold);
		StringBuilder sb = new StringBuilder();
		sb.Append("删除方案部分结果（MakeShanFaRecord 44355）\n");
		sb.Append("目标期位置：").Append(posTo).Append("，保留最近 ").Append(keep)
		  .Append(" 期 → 删除 [FALS").Append(Math.Max(0, threshold).ToString("0000")).Append("] 及更早的块\n\n");

		int files = 0, blocks = 0;
		string[] dirs = { ResultOutDir, LianshuanDir };
		foreach (string dir in dirs)
		{
			sb.Append(dir).Append("：");
			if (!Directory.Exists(dir))
			{
				sb.Append("目录不存在，跳过\n");
				continue;
			}
			int df = 0, db = 0;
			List<string> txts = new List<string>();
			try
			{
				txts.AddRange(Directory.GetFiles(dir, "*.txt", SearchOption.AllDirectories));
			}
			catch (Exception ex)
			{
				sb.Append("列目录失败：").Append(ex.Message).Append('\n');
				continue;
			}
			foreach (string txt in txts)
			{
				List<KeyValuePair<int, string>> all = ReadBlocks(txt);
				if (all.Count == 0) continue;
				List<KeyValuePair<int, string>> kept = new List<KeyValuePair<int, string>>();
				int removed = 0;
				for (int i = 0; i < all.Count; i++)
				{
					if (all[i].Key <= threshold) removed++;
					else kept.Add(all[i]);
				}
				if (removed == 0) continue;
				WriteBlocks(txt, kept);
				df++;
				db += removed;
			}
			files += df;
			blocks += db;
			sb.Append("处理 ").Append(txts.Count).Append(" 个文件，删 ").Append(db)
			  .Append(" 块（").Append(df).Append(" 个文件有改动）\n");
		}

		string line = "对" + files + "个文件删除了" + qiText + "前的方案记录，共删除 " + blocks + " 块.";
		sb.Append('\n').Append(line).Append('\n');
		// 源码 MakeShanFaRecord 没有失败分支（44361-44384 只有 try/catch 写错误日志），
		// 所以「没有更早的块」也算执行成功，只是把结果说清楚。
		r.Ok = true;
		r.Summary = blocks > 0 ? line : line + "（没有更早的块可删）";
		r.Text = sb.ToString();
		r.Path = ResultOutDir;
		return r;
	}

	// ---------------------------------------------------------------- idx2/idx3 目录连算

	/// <summary>
	/// 目录连算的落盘 —— MuluFanganLianshuan 61058/61068-61070：
	/// 每期汇总块进 <c>XY\方案连算\&lt;目录相对名&gt;.txt</c>（BaocunFanganResult，61059），
	/// 整屏文本再拷一份到 <c>XY\方案连算\目录连算.txt</c>（CopyFile，61070）。
	/// 方案结果块由 <see cref="SaveResultBlock"/> 在连算过程中逐方案逐期写好（源码同一处）。
	///
	/// 正文由已注册功能「目录连算」（XyFuncs_Window7.cs:1595 → DirSeries）执行，
	/// 它同时把「每期汇总块」放进 <see cref="LastLianshuan"/>（块号 = 基准行 + 1）。
	/// 拿不到结构化结果时（例如手机端旧调用）才退回按「[目录方案连算」切段的旧算法。
	/// </summary>
	public static PlanOpResult SaveLianshuan(string dirRel, string fullText, int posFrom, int posTo)
	{
		PlanOpResult r = new PlanOpResult { Title = "目录连算" };
		if (!string.IsNullOrEmpty(LastLianshuanError))
		{
			r.Ok = false;
			r.Summary = LastLianshuanError;
			r.Text = "[目录连算] 失败：" + LastLianshuanError;
			return r;
		}
		if (string.IsNullOrEmpty(fullText))
		{
			r.Ok = false;
			r.Summary = "连算没有输出";
			r.Text = "[目录连算] 失败：没有输出";
			return r;
		}
		try
		{
			Directory.CreateDirectory(LianshuanDir);
		}
		catch (Exception ex)
		{
			return PlanOpResult.Fail(r.Title, "建不了 方案连算 目录：" + ex.Message);
		}

		string textFile = Path.Combine(LianshuanDir, "目录连算.txt");
		string blockFile = Path.Combine(LianshuanDir, (string.IsNullOrEmpty(dirRel) ? "方案组" : dirRel) + ".txt");
		try
		{
			File.WriteAllText(textFile, fullText, WriteEncoding);
		}
		catch (Exception ex)
		{
			return PlanOpResult.Fail(r.Title, "写 目录连算.txt 失败：" + ex.Message);
		}

		List<KeyValuePair<int, string>> blocks;
		LianshuanOutput outp = LastLianshuan;
		if (outp != null && string.Equals(outp.Text ?? "", fullText, StringComparison.Ordinal))
		{
			// 块号由 DirSeries 直接给出（= FALS = 基准行 + 1），不靠期次顺序推。
			blocks = new List<KeyValuePair<int, string>>(outp.Blocks);
		}
		else
		{
			// 兼容旧路径：以含「[目录方案连算」的行开新的一段（源码 61041 的汇总行）
			List<string> sections = new List<string>();
			StringBuilder cur = null;
			foreach (string raw in fullText.Replace("\r", "").Split('\n'))
			{
				if (raw.IndexOf("[目录方案连算", StringComparison.Ordinal) >= 0)
				{
					if (cur != null) sections.Add(cur.ToString());
					cur = new StringBuilder();
				}
				if (cur != null) cur.Append(raw).Append("\r\n");
			}
			if (cur != null) sections.Add(cur.ToString());
			blocks = new List<KeyValuePair<int, string>>();
			for (int i = 0; i < sections.Count; i++)
			{
				int key = posFrom + i;
				if (key > posTo) break;
				blocks.Add(new KeyValuePair<int, string>(key, sections[i]));
			}
		}
		string err = "";
		try
		{
			WriteBlocks(blockFile, blocks);
		}
		catch (Exception ex)
		{
			err = ex.Message;
		}

		// 用户要求：结果里不再显示下面那排「落盘」路径，文件照常写
		r.Ok = blocks.Count > 0 && err.Length == 0;
		r.Summary = "写出 " + blocks.Count + " 期，整屏文本 " + fullText.Length + " 字";
		r.Text = fullText;
		r.Path = blockFile;
		return r;
	}

	/// <summary>新目录连算（MuluFanganLianshuanNew 61102）：源码第一步就是删掉旧的 目录连算.txt（61115-61117）。</summary>
	public static bool ClearLianshuanText()
	{
		try
		{
			string p = Path.Combine(LianshuanDir, "目录连算.txt");
			if (File.Exists(p)) File.Delete(p);
			return true;
		}
		catch (Exception)
		{
			return false;
		}
	}

	// ---------------------------------------------------------------- idx4 连算结果

	/// <summary>
	/// 连算结果 —— 源码没有计算，只开三个位置（XiaoYaoDlg.cpp:296-317）：
	/// <c>XY\方案结果\&lt;目录相对名&gt;\</c>、<c>XY\方案连算\&lt;目录相对名&gt;.txt</c>、
	/// <c>XY\方案连算\目录连算.txt</c>。App 里没有资源管理器，改成把这三处**内容读出来**：
	/// 结果目录列文件，两个 txt 各给头尾几行。
	/// </summary>
	public static PlanOpResult LianshuanResult(string dirRel, int headLines)
	{
		PlanOpResult r = new PlanOpResult { Title = "连算结果" };
		StringBuilder sb = new StringBuilder();
		sb.Append("连算结果（XiaoYaoDlg.cpp:296-317）\n");
		string sub = string.IsNullOrEmpty(dirRel) ? "" : dirRel;
		string resultDir = Path.Combine(ResultOutDir, sub);
		string readDir = Path.Combine(XyDirs.ResultDir, sub);
		sb.Append("\n[1] 方案结果目录：").Append(resultDir).Append('\n');
		if (!Directory.Exists(resultDir) && Directory.Exists(readDir))
		{
			resultDir = readDir;
			sb.Append("     （本程序输出里还没有，改看逍遥的：").Append(readDir).Append("）\n");
		}
		if (Directory.Exists(resultDir))
		{
			List<string> files = new List<string>(Directory.GetFiles(resultDir, "*.txt", SearchOption.AllDirectories));
			files.Sort(StringComparer.OrdinalIgnoreCase);
			sb.Append("共 ").Append(files.Count).Append(" 个结果文件\n");
			for (int i = 0; i < files.Count && i < 30; i++)
			{
				sb.Append("  ").Append(Path.GetFileNameWithoutExtension(files[i]));
				sb.Append("（").Append(new FileInfo(files[i]).Length).Append(" 字节）\n");
			}
			if (files.Count > 30) sb.Append("  …还有 ").Append(files.Count - 30).Append(" 个\n");
		}
		else
		{
			sb.Append("（目录不存在：这个目录还没算过方案结果）\n");
		}

		string blockFile = Path.Combine(LianshuanDir, (string.IsNullOrEmpty(dirRel) ? "方案组" : dirRel) + ".txt");
		sb.Append("\n[2] 连算分档文件：").Append(blockFile).Append('\n');
		AppendHeadTail(sb, blockFile, headLines);

		string textFile = Path.Combine(LianshuanDir, "目录连算.txt");
		sb.Append("\n[3] 连算整屏文件：").Append(textFile).Append('\n');
		AppendHeadTail(sb, textFile, headLines);

		string head = "";
		try
		{
			if (File.Exists(blockFile)) head = FirstLine(ReadTextFile(blockFile));
		}
		catch (Exception)
		{
		}
		bool ok = File.Exists(blockFile) || File.Exists(textFile);
		r.Ok = ok;
		r.Summary = ok ? ("读回 " + (File.Exists(blockFile) ? "分档+整屏" : "整屏") + (head.Length > 0 ? "：「" + Trim(head, 40) + "」" : ""))
			: "还没有连算结果，先跑一次「目录连算」";
		r.Text = sb.ToString();
		r.Path = File.Exists(blockFile) ? blockFile : textFile;
		return r;
	}

	private static void AppendHeadTail(StringBuilder sb, string path, int n)
	{
		if (!File.Exists(path))
		{
			sb.Append("（文件不存在）\n");
			return;
		}
		try
		{
			string[] lines = (ReadTextFile(path) ?? "").Replace("\r", "").Split('\n');
			if (n < 1) n = 5;
			sb.Append("共 ").Append(lines.Length).Append(" 行，前 ").Append(n).Append(" 行：\n");
			for (int i = 0; i < lines.Length && i < n; i++) sb.Append("  ").Append(lines[i]).Append('\n');
			if (lines.Length > n)
			{
				sb.Append("  …\n  末 ").Append(n).Append(" 行：\n");
				for (int i = Math.Max(n, lines.Length - n); i < lines.Length; i++) sb.Append("  ").Append(lines[i]).Append('\n');
			}
		}
		catch (Exception ex)
		{
			sb.Append("读取失败：").Append(ex.Message).Append('\n');
		}
	}

	private static string FirstLine(string text)
	{
		foreach (string raw in (text ?? "").Replace("\r", "").Split('\n'))
		{
			string s = raw.Trim();
			if (s.Length > 0) return s;
		}
		return "";
	}

	private static string Trim(string s, int n)
	{
		if (string.IsNullOrEmpty(s)) return "";
		return s.Length <= n ? s : s.Substring(0, n) + "…";
	}

	// ---------------------------------------------------------------- idx5 目录方案同位

	/// <summary>6 种同位模式（源码 44521-44541；页面「同位」下拉同一套顺序）。</summary>
	public static string TongweiModeName(int mode)
	{
		switch (mode)
		{
			case 0: return "同位";
			case 1: return "最高同位";
			case 2: return "最低同位";
			case 3: return "绝对同位";
			case 4: return "最高绝对同位";
			default: return "最低绝对同位";
		}
	}

	/// <summary>
	/// 目录方案同位 —— MuluFanganTongwei(BaseData.cpp:44489)。
	///
	/// 输入：<c>m_anXy7Second[33]</c> 同位模式、<c>[32]</c> 方向、<c>[30]</c> 目标期位置、
	/// <c>[31]</c> 同位期数；对目录下每个方案读 <c>XY\方案结果\&lt;相对名&gt;.txt</c> 的前 N 期
	/// （HuodeFaJieguoQianqiData 44607 -> 本版 XyFanResult.LoadPeriods），
	/// 再按模式取同位（TiquFanganTongwei 44720 -> XyFanResult.Tongwei），
	/// 各方案结果累加进父级（BuzouTiquDataShangchuan 41597），最后出 <c>ShowXyTongjiShuju</c> 汇总。
	/// 头行 44542、汇总 44583。落盘：整段正文进 方案连算\&lt;目录相对名&gt;-同位.txt。
	/// </summary>
	public static PlanOpResult MuluTongwei(string planDir, List<XyVerify.Row> rows, int baseRow, int qishu, int dir, int mode, int year)
	{
		PlanOpResult r = new PlanOpResult { Title = "目录方案同位" };
		if (string.IsNullOrEmpty(planDir) || !Directory.Exists(planDir))
			return PlanOpResult.Fail(r.Title, "方案目录不存在：" + planDir);
		if (rows == null || rows.Count == 0)
			return PlanOpResult.Fail(r.Title, "没有开奖数据");
		if (qishu < 1 || qishu >= baseRow)
			return PlanOpResult.Fail(r.Title, "同位期数无效：" + qishu + "（源码 44546 要求 0 < N < 目标期位置）");

		string dirRel = DirRelName(planDir);
		List<string> fans = ListFans(planDir);
		XyFanRun run = new XyFanRun();
		run.Rows = rows;
		run.Dir = dir;
		run.State.Pos = baseRow;

		StringBuilder sb = new StringBuilder();
		sb.Append(XyFal.TargetQi(rows, baseRow)).Append('[').Append(dirRel).Append("]目录")
		  .Append(XyW2Engine.DirName(dir)).Append("方案").Append(TongweiModeName(mode))
		  .Append(qishu).Append("期提取情况:\n");

		XyZhu parent = XyFanText.Empty();
		int youxiao = 0, tiqu = 0;
		foreach (string fan in fans)
		{
			string rel = RelName(fan);
			List<XyZhu> periods = null;
			List<int> poses = null;
			int cls = -1;
			bool ok;
			try
			{
				ok = LoadPeriods(fan, baseRow, qishu, year, out periods, out poses, out cls);
			}
			catch (Exception)
			{
				ok = false;
			}
			if (!ok) continue;
			youxiao++;
			string tiquText = "";
			XyZhu child = null;
			try
			{
				child = XyFanResult.Tongwei(run, cls, dir, qishu, mode, periods, poses, out tiquText);
			}
			catch (Exception)
			{
				child = null;
			}
			string line;
			if (child != null)
			{
				tiqu++;
				int mod = XyFanText.ModOf(cls);
				for (int i = 1; i <= mod && i < 55; i++) parent.F[i] += child.F[i];
				parent.F[XyZhu.FieldType] = cls;
				parent.F[XyZhu.FieldDir] = dir;
				parent.F[XyZhu.FieldPos] = baseRow;
				line = rel + "方案获得前期数据,提取:" + tiquText;
			}
			else
			{
				line = rel + "方案获得前期数据,提取:（无同位）";
			}
			sb.Append(line).Append('\n');
		}

		int pType = (int)parent.F[XyZhu.FieldType];
		sb.Append('\n').Append(XyFal.TargetQi(rows, baseRow)).Append('[').Append(dirRel).Append("]目录")
		  .Append(XyW2Engine.DirName(dir)).Append("方案同位").Append(qishu).Append("期提取结果(")
		  .Append(fans.Count).Append("方案,").Append(youxiao).Append("数据,").Append(tiqu).Append("提取):\n");
		if (pType >= 0 && pType < XyClassValue.TotalCount)
			sb.Append(XyFanTiqu.ShowTongji(parent, rows, baseRow, true, false));
		else
			sb.Append("无同位提取\n");

		// 源码 44595 只把这段文本 AddXyRicheditTextFromTmp(72)（送 72 号结果框），不落盘、不加说明文字。

		r.Ok = true;
		r.Summary = fans.Count + "个方案，" + youxiao + "个有前期数据，" + tiqu + "个取到同位";
		r.Text = sb.ToString();
		r.Path = "";
		return r;
	}

	// ---------------------------------------------------------------- idx6 目录方案提取

	/// <summary>
	/// 目录方案提取 —— MakeMuluTiqu(BaseData.cpp:45873)。
	///
	/// 输入：<c>[30]</c> 目标期位置、<c>[32]</c> 方向、提取方式（TiquModeSelectLianshuan，45904）；
	/// 对目录下每个方案读 <c>XY\方案结果\&lt;相对名&gt;.txt</c> 的**本期块**
	/// （HuodeFaJieguoQianqiData 45920，qishu=0），套一次提取（TiquTiaojianData 45937），
	/// 逐方案输出「方案[名],2026年第344期[FALS1439],类名,方向,计算结果」（45930），
	/// 最后出目录级汇总（45951）。落盘：方案连算\&lt;目录相对名&gt;-提取.txt。
	/// </summary>
	public static PlanOpResult MuluTiqu(string planDir, List<XyVerify.Row> rows, int baseRow, int dir, int mode, int year)
	{
		PlanOpResult r = new PlanOpResult { Title = "目录方案提取" };
		if (string.IsNullOrEmpty(planDir) || !Directory.Exists(planDir))
			return PlanOpResult.Fail(r.Title, "方案目录不存在：" + planDir);
		if (rows == null || rows.Count == 0)
			return PlanOpResult.Fail(r.Title, "没有开奖数据");
		if (mode < 1 || mode > 13)
			return PlanOpResult.Fail(r.Title, "提取方式必须是 1..13（当前 " + mode + "）");

		string dirRel = DirRelName(planDir);
		List<string> fans = ListFans(planDir);
		XyFanStep step = new XyFanStep();
		step.ResultMake = mode;
		step.QuZhuiduoWeishu = 1;
		step.QuZhuishaoWeishu = 1;

		StringBuilder sb = new StringBuilder();
		// 源码 45905： "[%s]目录提取开始:\r\n"（%s = 方案组之后的相对目录名），不加任何说明文字
		sb.Append('[').Append(dirRel).Append("]目录提取开始:\n");

		XyZhu parent = XyFanText.Empty();
		int youxiao = 0;
		foreach (string fan in fans)
		{
			string rel = RelName(fan);
			List<XyZhu> periods = null;
			List<int> poses = null;
			int cls = -1;
			bool ok;
			try
			{
				ok = LoadPeriods(fan, baseRow, 0, year, out periods, out poses, out cls);
			}
			catch (Exception)
			{
				ok = false;
			}
			if (!ok || periods.Count == 0)
			{
				sb.Append("方案[").Append(rel).Append("],").Append(XyFal.TargetQi(rows, baseRow)).Append("无结果\n\n");
				continue;
			}
			XyZhu src = periods[0];
			src.F[XyZhu.FieldDir] = dir;
			src.F[XyZhu.FieldPos] = baseRow;
			youxiao++;
			XyZhu t = null;
			try
			{
				t = XyFanTiqu.Tiqu(src, step);
			}
			catch (Exception)
			{
				t = null;
			}
			sb.Append("方案[").Append(rel).Append("],").Append(XyFal.TargetQi(rows, baseRow)).Append("[FALS")
			  .Append((baseRow + 1).ToString("0000")).Append("],")
			  .Append(XyClassValue.NameOf(cls)).Append(',').Append(XyW2Engine.DirName(dir)).Append(",计算结果\n");
			sb.Append(XyFanTiqu.ShowTongji(src, rows, baseRow, true, false)).Append('\n');
			if (t != null && t.F[XyZhu.FieldType] >= 0)
			{
				int mod = XyFanText.ModOf((int)t.F[XyZhu.FieldType]);
				for (int i = 1; i <= mod && i < 55; i++) parent.F[i] += t.F[i];
				parent.F[XyZhu.FieldType] = t.F[XyZhu.FieldType];
				parent.F[XyZhu.FieldDir] = dir;
				parent.F[XyZhu.FieldPos] = baseRow;
			}
		}

		int pType = (int)parent.F[XyZhu.FieldType];
		sb.Append(XyFal.TargetQi(rows, baseRow)).Append(",[").Append(dirRel).Append("],")
		  .Append(XyW2Engine.DirName(dir)).Append("目录提取结果(").Append(fans.Count).Append("方案,")
		  .Append(youxiao).Append("有数据):\n");
		if (pType >= 0 && pType < XyClassValue.TotalCount)
			sb.Append(XyFanTiqu.ShowTongji(parent, rows, baseRow, true, false));
		else
			sb.Append("无提取\n");

		string file = Path.Combine(LianshuanDir, dirRel + "-提取.txt");
		string err = "";
		try
		{
			Directory.CreateDirectory(LianshuanDir);
			File.WriteAllText(file, sb.ToString(), WriteEncoding);
		}
		catch (Exception ex)
		{
			err = ex.Message;
		}
		// 结果文本只放源码 45873 会写进 72 号框的内容；落盘位置不进正文（UI 的「位置：」那行已经给了），
		// 写盘失败才追加一行真错误。
		if (err.Length > 0) sb.Append('\n').Append("方案结果写盘失败：").Append(err).Append('\n');

		r.Ok = youxiao > 0;
		r.Summary = fans.Count + "个方案，" + youxiao + "个有本期结果" + (err.Length > 0 ? "（写盘失败）" : "");
		r.Text = sb.ToString();
		r.Path = err.Length > 0 ? "" : file;
		return r;
	}

	// ---------------------------------------------------------------- idx8..11 生成类（未做）

	/// <summary>
	/// 生成类方案功能（目录自动/幸运方案变化/方案自动/固定方案扩展）的现状说明。
	/// 源码都要**改写 .fan 二进制**（SaveFile：55189/55199/53737/53792 与幸运升级 59093），
	/// 本版 XyFanScheme 只有 Load 没有 Save，所以这批还没做。
	/// </summary>
	public static string NotDoneReason(string name)
	{
		switch (name)
		{
			case "目录自动":
				return "要按属性(25..g_nTypeCountXiazhu)批量改写 .fan 的窗口设置值再另存（源码 MuluAutoShengchengFangan 55139，"
					+ "55189-55222 每个属性存一份到 XY\\方案组\\自动生成\\(NNN)属性名公式\\），本版 XyFanScheme 只有 Load 没有 Save，"
					+ "写回 .fan 需要另写字节级写入器（Services 里还没有）。";
			case "幸运方案变化":
				return "要改 .fan 里「窗口6动作1」步骤的参数再写回（源码 MuluXinyunFanganShengji 59004 / XinyunFanganShengjiCaozuo 59093），"
					+ "同样卡在 .fan 写回。";
			case "方案自动":
				return "要先在方案树里选中一个步骤（XiaoYaoDlg.cpp:5504-5516 取 GetItemData），再按「项数 4..6 × 连对 3..28」"
					+ "生成 3×26 份方案（MakeXy7AutoFanganComputer 53777），卡在 .fan 写回。";
			case "固定方案扩展":
				return "同上需先选步骤，且源码的循环是 组 0..999 × 小组 1..20 × 500 份 = **1000 万个 .fan**"
					+ "（MakeXy7GudingFaKuozan 53641，53713-53752），既卡在写回也不适合在手机上跑。";
			default:
				return "未实现。";
		}
	}
}
