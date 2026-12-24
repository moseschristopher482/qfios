using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 方案运算窗口7 里 4 项「生成类」功能的实现（都要写 .fan）：
///
///   idx8  目录自动      MuluAutoShengchengFangan     BaseData.cpp:55139
///   idx9  幸运方案变化  MuluXinyunFanganShengji     BaseData.cpp:59004 / 59093
///   idx10 方案自动      MakeXy7AutoFanganComputer   BaseData.cpp:53777
///   idx11 固定方案扩展  MakeXy7GudingFaKuozan       BaseData.cpp:53641
///
/// 全部按源码的「改哪些字段 / 生成到哪 / 文件名怎么拼」实现，字节级只改必需字段
/// （<see cref="XyFanScheme.PatchSetValue"/> / <see cref="XyFanScheme.SetPosPathfile"/> /
/// 字符串区 / 参数槽），其余字节原样保留；生成后立刻用 <see cref="XyFanScheme.Load"/> 复核。
///
/// 安全：默认只读逍遥。生成类写到 &lt;exe&gt;\输出\方案组\…；只有显式 writeBack（桌面 --write）
/// 才写进逍遥 XY\方案组。幸运方案变化在 writeBack 时**原地改，改前留 .bak**；
/// 非 writeBack 时改好的副本写到 输出\方案组\&lt;相对路径&gt;，不动逍遥。
///
/// 数量上限：源码固定扩展是 1000×20×500 = 1000 万个文件，必须限量（默认 500，可改）。
/// 预览先给清单/总数/预计字节，用户确认后才执行；执行过程可中断（XyProgress）。
/// </summary>
public static class PlanGenFuncs
{
	// ------------------------------------------------------------ 结果模型

	/// <summary>一个待生成/待修改的文件。</summary>
	public sealed class GenItem
	{
		/// <summary>写到哪里。</summary>
		public string Dest = "";
		/// <summary>动作：新建 / 覆盖 / 修改(先备份 .bak) / 生成改好的副本。</summary>
		public string Action = "";
		/// <summary>预计字节数。</summary>
		public long Bytes;
		/// <summary>源方案（.fan 全路径）。</summary>
		public string Src = "";
		/// <summary>含义随 op：目录自动/方案自动 = 属性类；固定扩展 = 组号。</summary>
		public int A;
		/// <summary>目录自动/方案自动 = 项数；固定扩展 = 小组号。</summary>
		public int B;
		/// <summary>方案自动 = 连对数；固定扩展 = 组内方案号。</summary>
		public int C;
	}

	public sealed class GenPreview
	{
		public bool Ok;
		public string Op = "";
		public string Summary = "";
		public string Detail = "";
		public string Error = "";
		public long TotalBytes;
		public int TotalCount;
		/// <summary>目录自动/方案自动 会建多少个属性目录。</summary>
		public int TotalDir;
		/// <summary>本次写入根（方案自动时是母方案旁的 自动生成）。</summary>
		public string OutRoot = "";
		/// <summary>true = 写逍遥 XY\方案组；false = 写 输出\方案组。</summary>
		public bool WriteBack;
		/// <summary>预计数量很大 / 会改原文件时，UI 必须先弹确认。</summary>
		public bool NeedsConfirm;
		public readonly List<GenItem> Items = new List<GenItem>();
	}

	public sealed class GenResult
	{
		public bool Ok;
		public string Summary = "";
		public string Text = "";
		public string Path = "";
		public readonly List<string> Files = new List<string>();
	}

	// ------------------------------------------------------------ 编码

	private static Encoding _gbk;

	private static Encoding Gbk()
	{
		if (_gbk != null) return _gbk;
		try
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
			_gbk = Encoding.GetEncoding(936);
		}
		catch (Exception)
		{
			_gbk = new UTF8Encoding(false);
		}
		return _gbk;
	}

	// ------------------------------------------------------------ 入口

	/// <summary>
	/// 生成前的预览（不写任何文件）：返回要生成/修改的清单、总数、预计字节。
	/// </summary>
	/// <param name="op">目录自动 / 幸运方案变化 / 方案自动 / 固定方案扩展。</param>
	/// <param name="target">目录自动、幸运方案变化 = 目录；方案自动、固定扩展 = 一个 .fan。</param>
	/// <param name="stepIndex">选中的步骤（1 基，对应步骤树里的序号）；0 = 自动找第一个符合的步骤。</param>
	/// <param name="limit">数量上限；0 = 源码默认（固定扩展按 500，其它不限）。</param>
	/// <param name="writeBack">true = 写逍遥 XY\方案组；false = 写 &lt;输出&gt;\方案组。</param>
	/// <param name="xyPlanRoot">逍遥 方案组 目录。</param>
	/// <param name="outputPlanRoot">本程序 输出\方案组 目录。</param>
	public static GenPreview Preview(string op, string target, int stepIndex, int limit, bool writeBack,
		string xyPlanRoot, string outputPlanRoot)
	{
		GenPreview p = new GenPreview();
		p.Op = op ?? "";
		try
		{
			Build(p, op, target, stepIndex, limit, writeBack, xyPlanRoot, outputPlanRoot);
			p.Ok = string.IsNullOrEmpty(p.Error);
		}
		catch (Exception ex)
		{
			p.Ok = false;
			p.Error = ex.GetType().Name + " " + ex.Message;
		}
		if (!p.Ok && p.Summary.Length == 0) p.Summary = "预览失败：" + p.Error;
		return p;
	}

	/// <summary>
	/// 执行生成。progress(cur,total) 可为 null（界面也可直接读 XyProgress）。
	/// 中断：点「中断」后下一次 XyProgress.Checkpoint 抛 OperationCanceledException。
	/// </summary>
	public static GenResult Execute(string op, string target, int stepIndex, int limit, bool writeBack,
		string xyPlanRoot, string outputPlanRoot, Action<int, int> progress)
	{
		GenResult r = new GenResult();
		StringBuilder sb = new StringBuilder();
		GenPreview p = Preview(op, target, stepIndex, limit, writeBack, xyPlanRoot, outputPlanRoot);
		if (!p.Ok)
		{
			r.Ok = false;
			r.Summary = p.Summary;
			r.Text = "[" + op + "] 失败：" + p.Error;
			return r;
		}
		sb.Append(op).Append("\n");
		sb.Append(p.Detail);
		sb.Append("────── 生成 ──────\n");

		// 源码是先把属性目录全部建好再逐个存方案（55172-55180 / 53855-53876）。
		// Preview 不建目录（避免预览就落盘），到 Execute 这里补齐。
		if (op == "目录自动")
		{
			for (int cls = XyClassTables.Count; cls < XyClassValue.TotalCount; cls++)
				MakeDir(ItemDir(p.OutRoot, cls));
		}
		else if (op == "方案自动")
		{
			string baseDir = AutoDirOfPlan(target, writeBack, xyPlanRoot, p.OutRoot);
			List<int> attrs = AutoAttrs();
			for (int k = 0; k < attrs.Count; k++)
				MakeDir(Path.Combine(baseDir, (k + 1).ToString("000") + XyClassValue.NameOf(attrs[k])));
		}

		int done = 0, failed = 0;
		string lastErr = "";
		XyProgress.Begin();
		try
		{
			for (int i = 0; i < p.Items.Count; i++)
			{
				XyProgress.Checkpoint();
				GenItem it = p.Items[i];
				try
				{
					DoItem(op, it, p, sb);
					r.Files.Add(it.Dest);
					done++;
				}
				catch (Exception ex)
				{
					failed++;
					lastErr = ex.Message;
					sb.Append("✖ ").Append(it.Dest).Append("：").Append(ex.Message).Append('\n');
				}
				XyProgress.Bump();
				if (progress != null)
				{
					try { progress(done + failed, p.Items.Count); } catch (Exception) { }
				}
			}
		}
		finally
		{
			XyProgress.End();
		}

		string line;
		if (op == "目录自动") line = "共生成了" + p.TotalDir + "个目录," + done + "个方案.";
		else if (op == "方案自动") line = "共生成了" + p.TotalDir + "个目录," + done + "个方案.";
		else if (op == "固定方案扩展") line = "共生成" + done + "个方案.";
		else line = "目录[" + target + "]处理完毕,共处理了" + done + "个方案.";
		sb.Append('\n').Append(line).Append('\n');
		if (p.TotalCount > p.Items.Count)
			sb.Append("（已按上限截断：预计 ").Append(p.TotalCount).Append(" 个，本次只生成 ").Append(p.Items.Count).Append(" 个）\n");
		if (failed > 0) sb.Append("失败 ").Append(failed).Append(" 个，最后一个原因：").Append(lastErr).Append('\n');

		// 复核：生成出来的方案能被引擎正常载入
		int checkedOk = 0, checkedBad = 0;
		for (int i = 0; i < r.Files.Count; i++)
		{
			try
			{
				XyFanScheme sc = XyFanScheme.Load(r.Files[i]);
				if (sc.Root != null && sc.Flat.Count > 0) checkedOk++;
				else checkedBad++;
			}
			catch (Exception)
			{
				checkedBad++;
			}
		}
		sb.Append("复核：载入成功 ").Append(checkedOk).Append(" 个");
		if (checkedBad > 0) sb.Append("，失败 ").Append(checkedBad).Append(" 个");
		sb.Append('\n');

		r.Ok = done > 0 && checkedBad == 0;
		r.Summary = line + "（复核 " + checkedOk + " 个可载入" + (failed > 0 ? "，失败 " + failed : "") + "）";
		r.Text = sb.ToString();
		r.Path = p.OutRoot;
		return r;
	}

	// ------------------------------------------------------------ 规划

	private static void Build(GenPreview p, string op, string target, int stepIndex, int limit, bool writeBack,
		string xyPlanRoot, string outputPlanRoot)
	{
		if (string.IsNullOrEmpty(op)) { p.Error = "没有指定功能"; return; }
		if (string.IsNullOrEmpty(xyPlanRoot)) xyPlanRoot = XyDirs.PlanDir;
		if (string.IsNullOrEmpty(outputPlanRoot)) outputPlanRoot = Path.Combine(XyDirs.Root, "输出", "方案组");
		string root = writeBack ? xyPlanRoot : outputPlanRoot;
		p.OutRoot = root;
		p.WriteBack = writeBack;

		switch (op)
		{
			case "目录自动":
				BuildMuluAuto(p, target, limit, root);
				break;
			case "幸运方案变化":
				BuildXinyun(p, target, limit, writeBack, xyPlanRoot, root);
				break;
			case "方案自动":
				BuildAuto(p, target, stepIndex, limit, writeBack, xyPlanRoot, root);
				break;
			case "固定方案扩展":
				BuildGuding(p, target, stepIndex, limit, root);
				break;
			default:
				p.Error = "不认识的生成功能：" + op;
				break;
		}
	}

	// ------------------------------------------------------------ 目录自动 55139

	private static void BuildMuluAuto(GenPreview p, string dir, int limit, string root)
	{
		if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) { p.Error = "方案目录不存在：" + dir; return; }
		List<string> fans = TopFans(dir);
		if (fans.Count == 0) { p.Error = "这个目录里没有 .fan：" + dir; return; }

		// 源码 55172-55179：属性 25..g_nTypeCountXiazhu-1，每个属性一个目录，先全部建好。
		List<int> classes = new List<int>();
		for (int cls = XyClassTables.Count; cls < XyClassValue.TotalCount; cls++) classes.Add(cls);
		if (classes.Count == 0) { p.Error = "没有自定属性（自定属性表为空）"; return; }

		int skipped = 0;
		long total = 0;
		for (int f = 0; f < fans.Count; f++)
		{
			string fan = fans[f];
			int setIndex;
			int stepNo;
			try { stepNo = FindSetStep(fan, 1, 1, out setIndex); }
			catch (Exception) { stepNo = -1; }
			if (stepNo <= 0) { skipped++; continue; }
			long size = FileSize(fan);
			foreach (int cls in classes)
			{
				GenItem it = new GenItem();
				it.Src = fan;
				it.Dest = Path.Combine(ItemDir(root, cls), Path.GetFileName(fan));
				it.Action = "新建";
				it.Bytes = size;
				it.A = cls;
				p.Items.Add(it);
				total += size;
			}
		}
		p.TotalCount = p.Items.Count;
		p.TotalDir = classes.Count;
		int fullCount = p.Items.Count;
		long fullBytes = total;
		int cap = limit > 0 ? limit : 500;              // 源码不限量，这里必须有默认安全上限
		if (p.Items.Count > cap) Trim(p, cap);
		p.TotalBytes = fullBytes;
		p.NeedsConfirm = fullCount > 200;
		p.Summary = "目录自动：属性 " + classes.Count + " 个 × 方案 " + (fans.Count - skipped) + " 个 = 预计 "
			+ fullCount + " 个文件，约 " + Mb(fullBytes) + "（" + root + "\\自动生成）"
			+ (p.Items.Count < fullCount ? "；本次生成 " + p.Items.Count + " 个（上限 " + cap + "）" : "");
		p.Detail = "源码 55139：只扫本目录（不递归）的 *.fan，找 [公式查询类.查询窗口设置] 步骤，"
			+ "把设置值 [3] 依次写成属性 25.." + (XyClassValue.TotalCount - 1)
			+ "，每个属性一份副本到 方案组\\自动生成\\(NNN)属性名公式\\。\n"
			+ "方案 " + fans.Count + " 个（" + skipped + " 个没有可用设置步骤，跳过），属性目录 "
			+ classes.Count + " 个；预计生成 " + fullCount + " 个，约 " + Mb(fullBytes)
			+ (p.Items.Count < fullCount ? "；本次只生成前 " + p.Items.Count + " 个" : "") + "。\n";
		if (p.Items.Count > 0) p.Detail += "前几个：\n" + Head(p.Items, 6);
	}

	private static string ItemDir(string root, int cls)
	{
		int nLine = cls - XyClassTables.Count + 1;
		return Path.Combine(root, "自动生成", "(" + nLine.ToString("000") + ")" + XyClassValue.NameOf(cls) + "公式");
	}

	// ------------------------------------------------------------ 方案自动 53777

	private static void BuildAuto(GenPreview p, string planPath, int stepIndex, int limit, bool writeBack,
		string xyPlanRoot, string root)
	{
		if (string.IsNullOrEmpty(planPath) || !File.Exists(planPath)) { p.Error = "方案文件不存在：" + planPath; return; }
		XyFanScheme sc = XyFanScheme.Load(planPath);
		if (sc.Root == null) { p.Error = "方案读取失败：" + sc.Error; return; }
		int si = stepIndex;
		int setIndex;
		if (si <= 0)
		{
			try { si = FindSetStep(planPath, 1, 1, out setIndex); }
			catch (Exception) { si = -1; setIndex = -1; }
		}
		else
		{
			setIndex = (si <= sc.Flat.Count) ? sc.Flat[si - 1].PosXySetValue : -1;
		}
		if (si <= 0 || si > sc.Flat.Count) { p.Error = "没找到 [公式查询类.查询窗口设置] 步骤（或步序号无效：" + stepIndex + "）"; return; }
		XyFanStep step = sc.Flat[si - 1];
		if (step.Window != 1 || step.WorkType != 1 || step.PosXySetValue <= 0 || step.PosXySetValue >= sc.SetValues.Count)
		{ p.Error = "第 " + si + " 步不是带窗口设置值的 [公式查询类.查询窗口设置]（窗口" + step.Window + " 动作" + step.WorkType + "）"; return; }
		setIndex = step.PosXySetValue;

		List<int> attrs = AutoAttrs();
		if (attrs.Count == 0) { p.Error = "没有可循环的属性类（模10/模12 且不带干支变化）"; return; }

		string baseDir = AutoDirOfPlan(planPath, writeBack, xyPlanRoot, root);
		long size = FileSize(planPath);
		long total = 0;
		for (int k = 0; k < attrs.Count; k++)
		{
			int cls = attrs[k];
			int nLine = k + 1;
			string sub = Path.Combine(baseDir, nLine.ToString("000") + XyClassValue.NameOf(cls));
			p.TotalDir++;
			int bianhao = 1;
			for (int items = 4; items < 7; items++)
			{
				for (int lian = 3; lian < 29; lian++)
				{
					GenItem it = new GenItem();
					it.Src = planPath;
					it.Dest = Path.Combine(sub, bianhao.ToString("000") + XiangName(items) + lian + "对.fan");
					it.Action = "新建";
					it.Bytes = size;
					it.A = cls;
					it.B = items;
					it.C = lian;
					p.Items.Add(it);
					total += size;
					bianhao++;
				}
			}
		}
		p.TotalCount = p.Items.Count;
		int fullCount = p.Items.Count;
		long fullBytes = total;
		int cap = limit > 0 ? limit : 500;              // 源码不限量，这里必须有默认安全上限
		if (p.Items.Count > cap) Trim(p, cap);
		p.TotalBytes = fullBytes;
		p.NeedsConfirm = fullCount > 200;
		p.Summary = "方案自动：属性 " + attrs.Count + " 个 × 78 份 = 预计 " + fullCount
			+ " 个方案，约 " + Mb(fullBytes) + "（" + baseDir + "）"
			+ (p.Items.Count < fullCount ? "；本次生成 " + p.Items.Count + " 个（上限 " + cap + "）" : "");
		p.Detail = "源码 53777：用第 " + si + " 步 [公式查询类.查询窗口设置]（设置值 #" + setIndex + "），"
			+ "属性取模10/模12 且不带干支变化的 " + attrs.Count + " 个；"
			+ "项数 4..6 × 连对 3..28 = 78 份/属性；写到母方案所在目录\\自动生成\\NNN属性名\\NNN四项N对.fan。\n"
			+ "预计 " + fullCount + " 个，约 " + Mb(fullBytes)
			+ (p.Items.Count < fullCount ? "；本次只生成前 " + p.Items.Count + " 个" : "") + "。\n";
		if (p.Items.Count > 0) p.Detail += "前几个：\n" + Head(p.Items, 6);
	}

	/// <summary>方案自动的输出基目录：writeBack = 母方案所在目录\自动生成；否则 输出\方案组\&lt;相对目录&gt;\自动生成。</summary>
	private static string AutoDirOfPlan(string planPath, bool writeBack, string xyPlanRoot, string root)
	{
		if (writeBack)
		{
			try { return Path.Combine(Path.GetDirectoryName(planPath) ?? "", "自动生成"); } catch (Exception) { return Path.Combine(root, "自动生成"); }
		}
		string rel = RelUnder(planPath, xyPlanRoot);
		return rel.Length == 0 ? Path.Combine(root, "自动生成") : Path.Combine(root, rel, "自动生成");
	}

	// ------------------------------------------------------------ 固定方案扩展 53641

	private static void BuildGuding(GenPreview p, string planPath, int stepIndex, int limit, string root)
	{
		if (string.IsNullOrEmpty(planPath) || !File.Exists(planPath)) { p.Error = "方案文件不存在：" + planPath; return; }
		XyFanScheme sc = XyFanScheme.Load(planPath);
		if (sc.Root == null) { p.Error = "方案读取失败：" + sc.Error; return; }
		int si = stepIndex;
		if (si <= 0)
		{
			for (int i = 0; i < sc.Flat.Count; i++)
			{
				XyFanStep s = sc.Flat[i];
				if (s.Window == 3 && ((s.WorkType >= 7 && s.WorkType <= 9) || (s.WorkType >= 22 && s.WorkType <= 24))
					&& s.PosPathfile > 0 && s.PosPathfile < sc.Strings.Count)
				{
					si = i + 1;
					break;
				}
			}
		}
		if (si <= 0 || si > sc.Flat.Count) { p.Error = "没找到 [文件批量/文件分公式]（窗口3 动作7..9/22..24）且带文件路径的步骤"; return; }
		XyFanStep step = sc.Flat[si - 1];
		if (step.Window != 3 || !((step.WorkType >= 7 && step.WorkType <= 9) || (step.WorkType >= 22 && step.WorkType <= 24)))
		{ p.Error = "第 " + si + " 步不是窗口3 的批量计算类步骤（窗口" + step.Window + " 动作" + step.WorkType + "）"; return; }
		if (step.PosPathfile <= 0 || step.PosPathfile >= sc.Strings.Count) { p.Error = "第 " + si + " 步没有文件路径字符串（PosPathfile=" + step.PosPathfile + "）"; return; }

		int cap = limit > 0 ? limit : 500;             // 源码 1000×20×500，必须限量；默认 500
		string ext = KuExt(sc.Strings[step.PosPathfile]);
		long size = FileSize(planPath);
		long total = 0;
		int made = 0;
		for (int group = 0; group < 1000 && made < cap; group++)
		{
			int perGroup = 1;
			for (int small = 1; small <= 20 && made < cap; small++)
			{
				for (int n = 1; n <= 500 && made < cap; n++)
				{
					GenItem it = new GenItem();
					it.Src = planPath;
					it.Dest = Path.Combine(root, "固定扩展", @group.ToString("000"),
						group.ToString("000") + small.ToString("00"), n.ToString("00000") + ".fan");
					it.Action = "新建";
					it.Bytes = size;
					it.A = group;
					it.B = small;
					it.C = perGroup;
					p.Items.Add(it);
					total += size;
					made++;
					perGroup++;
				}
			}
		}
		p.TotalCount = made;
		p.TotalBytes = total;
		p.NeedsConfirm = true;
		p.Summary = "固定方案扩展：预计生成 " + made + " 个，约 " + Mb(total)
			+ (limit > 0 ? "（上限 " + limit + "）" : "（默认上限 500；源码会生成 1000 万，已限流）");
		p.Detail = "源码 53641：选中第 " + si + " 步（窗口3 动作" + step.WorkType + "，文件路径槽 #"
			+ step.PosPathfile + "），把路径改成 D:\\固定\\<组>\\<组内号>." + ext
			+ "，按 组 0..999 × 小组 1..20 × 每小组 500 份 另存到 方案组\\固定扩展\\GGG\\GGGSS\\NNNNN.fan。\n"
			+ "本次按上限只生成 " + made + " 个，约 " + Mb(total) + "。\n";
		if (p.Items.Count > 0) p.Detail += "前几个：\n" + Head(p.Items, 6);
	}

	// ------------------------------------------------------------ 幸运方案变化 59004/59093

	private static void BuildXinyun(GenPreview p, string dir, int limit, bool writeBack, string xyPlanRoot, string root)
	{
		if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) { p.Error = "方案目录不存在：" + dir; return; }
		List<string> fans = PlanMoreFuncs.ListFans(dir);
		if (fans.Count == 0) { p.Error = "这个目录里没有 .fan：" + dir; return; }
		int skipped = 0, modified = 0;
		List<string> skipWhy = new List<string>();
		for (int f = 0; f < fans.Count; f++)
		{
			string fan = fans[f];
			string tishi;
			try { tishi = XinyunText(fan); }
			catch (Exception ex) { tishi = ""; if (skipWhy.Count < 8) skipWhy.Add(Path.GetFileName(fan) + "：读方案失败 " + ex.Message); }
			if (string.IsNullOrEmpty(tishi))
			{
				skipped++;
				if (skipWhy.Count < 8) skipWhy.Add(Path.GetFileName(fan)
					+ "：没有可用的幸运条件（源码 59113 要「窗口6 动作1」且[42][44][48][37][34] 至少一个非 0）；结构=" + LastXinyunDiag);
				continue;
			}
			XyFanScheme sc;
			try { sc = XyFanScheme.Load(fan); } catch (Exception) { skipped++; continue; }
			if (sc.Root == null) { skipped++; continue; }
			int hits = 0;
			for (int i = 0; i < sc.Flat.Count; i++)
			{
				XyFanStep s = sc.Flat[i];
				if (s.Window == 1 && (s.WorkType == 12 || s.WorkType == 13)) hits++;
			}
			if (hits == 0)
			{
				skipped++;
				if (skipWhy.Count < 8) skipWhy.Add(Path.GetFileName(fan) + "：有幸运条件，但没有「窗口1 动作12/13」（幸运同位/幸运妹妹同位）步骤");
				continue;
			}
			GenItem it = new GenItem();
			it.Src = fan;
			if (writeBack)
			{
				it.Dest = fan;
				it.Action = "修改";
			}
			else
			{
				string rel = RelUnder(fan, xyPlanRoot);
				it.Dest = rel.Length == 0
					? Path.Combine(root, "_外部", Path.GetFileName(fan))
					: Path.Combine(root, rel, Path.GetFileName(fan));
				it.Action = "生成改好的副本";
			}
			it.Bytes = FileSize(fan);
			it.A = hits;
			p.Items.Add(it);
			modified++;
		}
		p.TotalCount = p.Items.Count;
		long total = 0;
		for (int i = 0; i < p.Items.Count; i++) total += p.Items[i].Bytes;
		if (limit > 0 && p.Items.Count > limit) Trim(p, limit);
		p.TotalBytes = total;
		p.NeedsConfirm = writeBack || p.Items.Count > 100;
		p.Summary = "幸运方案变化：" + (writeBack ? "原地修改 " : "生成改好的副本 ") + p.Items.Count
			+ " 个方案（跳过 " + skipped + " 个），约 " + Mb(total);
		p.Detail = "源码 59004/59093：递归扫目录里每个 .fan，找窗口6 动作1 的设置值，按 同位/最低同位/绝对同位/"
			+ "最高同位/同次/最高绝对同位 拼出提取条件文本；再把这个文本写进每个窗口1 动作12/13（幸运同位/幸运妹妹同位）"
			+ "步骤的字符串参数（PosPathfile=1）。\n"
			+ (writeBack ? "本次会原地改逍遥方案组里的文件。\n" : "本次不改逍遥：改好的副本写到 " + root + " 下同样的相对路径。\n")
			+ "有幸运条件且能找到窗口1 动作12/13 的方案 " + modified + " 个，跳过 " + skipped + " 个。\n";
		for (int i = 0; i < skipWhy.Count; i++) p.Detail += "  跳过·" + skipWhy[i] + "\n";
		if (p.Items.Count > 0) p.Detail += "前几个：\n" + Head(p.Items, 6);
	}

	// ------------------------------------------------------------ 执行单项

	private static void DoItem(string op, GenItem it, GenPreview p, StringBuilder log)
	{
		switch (op)
		{
			case "目录自动":
				GenMuluAuto(it);
				break;
			case "方案自动":
				GenAuto(it);
				break;
			case "固定方案扩展":
				GenGuding(it);
				break;
			case "幸运方案变化":
				GenXinyun(it, p.WriteBack);
				break;
			default:
				throw new InvalidOperationException("不认识的生成功能：" + op);
		}
		if (log.Length < 4000)
			log.Append("✔ ").Append(it.Action).Append(' ').Append(it.Dest).Append('\n');
	}

	private static void GenMuluAuto(GenItem it)
	{
		XyFanScheme sc = XyFanScheme.Load(it.Src);
		if (sc.Root == null) throw new InvalidOperationException("源方案读取失败：" + sc.Error);
		int setIndex = FindSetStepIn(sc, 1, 1);
		if (setIndex <= 0) throw new InvalidOperationException("源方案没有可用的设置步骤");
		sc.PatchSetValue(setIndex, XyZhu.FieldClass, it.A);
		Write(it.Dest, sc.Data);
	}

	private static void GenAuto(GenItem it)
	{
		XyFanScheme sc = XyFanScheme.Load(it.Src);
		if (sc.Root == null) throw new InvalidOperationException("母方案读取失败：" + sc.Error);
		int setIndex = FindSetStepIn(sc, 1, 1);
		if (setIndex <= 0) throw new InvalidOperationException("母方案没有可用的设置步骤");
		int mod = XyClassValue.ModOf(it.A);
		sc.PatchSetValue(setIndex, XyZhu.FieldClass, it.A);
		sc.PatchSetValue(setIndex, XyZhu.FieldDir, mod == 10 ? 3 : 4);
		sc.PatchSetValue(setIndex, XyZhu.FieldRight, mod == 10 ? 3 : 4);
		sc.PatchSetValue(setIndex, XyZhu.FieldItems, it.B);
		sc.PatchSetValue(setIndex, XyZhu.FieldLian, it.C);
		Write(it.Dest, sc.Data);
	}

	private static void GenGuding(GenItem it)
	{
		XyFanScheme sc = XyFanScheme.Load(it.Src);
		if (sc.Root == null) throw new InvalidOperationException("母方案读取失败：" + sc.Error);
		int si = FindGudingStep(sc);
		if (si <= 0) throw new InvalidOperationException("母方案没有可用的批量步骤");
		int slot = sc.Flat[si - 1].PosPathfile;
		string ext = KuExt(sc.Strings[slot]);
		string value = "D:\\固定\\" + it.A.ToString("000") + "\\" + it.C.ToString("00000") + "." + ext;
		WriteStringSlot(sc, slot, value);
		Write(it.Dest, sc.Data);
	}

	private static void GenXinyun(GenItem it, bool writeBack)
	{
		byte[] raw = File.ReadAllBytes(it.Src);
		XyFanScheme sc = XyFanScheme.LoadBytes(raw);
		if (sc.Root == null) throw new InvalidOperationException("源方案读取失败：" + sc.Error);
		string tishi = XinyunTextFromScheme(sc);
		if (string.IsNullOrEmpty(tishi)) throw new InvalidOperationException("没有幸运条件");
		List<int> targets = new List<int>();
		for (int i = 0; i < sc.Flat.Count; i++)
		{
			XyFanStep s = sc.Flat[i];
			if (s.Window == 1 && (s.WorkType == 12 || s.WorkType == 13)) targets.Add(i);
		}
		if (targets.Count == 0) throw new InvalidOperationException("没有窗口1 动作12/13 步骤");

		int strCount = BitConverter.ToInt32(raw, 16);
		int strOff = BitConverter.ToInt32(raw, 20);
		int parOff = BitConverter.ToInt32(raw, 28);
		if (strOff <= 0 && parOff <= 0) throw new InvalidOperationException("方案既没有字符串区也没有参数区，无法写入条件文本");
		List<string> texts = new List<string>();
		for (int i = 0; i < targets.Count; i++) texts.Add(tishi);
		List<int> idx;
		byte[] data = AppendStrings(raw, texts, out idx);
		XyFanScheme sc2 = XyFanScheme.LoadBytes(data);
		if (sc2.Root == null) throw new InvalidOperationException("追加字符串后方案解析失败：" + sc2.Error);
		int setOff = BitConverter.ToInt32(sc2.Data, 36);
		for (int i = 0; i < targets.Count; i++)
		{
			int ti = targets[i];
			XyFanStep old = sc.Flat[ti];
			sc2.SetStepPosPathfile(ti, idx[i]);
			if (old.PosCanshu > 0 && old.PosCanshu < sc2.ParamTableOffsets.Count)
				Array.Clear(sc2.Data, sc2.ParamTableOffsets[old.PosCanshu], XyFanScheme.ParamSize);
			if (old.PosXySetValue > 0 && old.PosXySetValue < sc2.SetValues.Count && setOff > 0)
				Array.Clear(sc2.Data, setOff + old.PosXySetValue * XyFanScheme.ZhuSize, XyFanScheme.ZhuSize);
		}
		XyFanScheme check = XyFanScheme.LoadBytes(sc2.Data);
		if (check.Root == null || check.Flat.Count != sc.Flat.Count)
			throw new InvalidOperationException("写回后复核失败（步骤数变了）");

		// 用户要求：不生成 .bak 备份（原地改就直接覆盖）
		Write(it.Dest, sc2.Data);
	}

	// ------------------------------------------------------------ .fan 辅助

	/// <summary>在方案里找第一个 窗口1 动作1 且带有效设置值的步骤；返回 1 基步号，setIndex = 设置值下标。</summary>
	private static int FindSetStep(string fanPath, int window, int workType, out int setIndex)
	{
		setIndex = -1;
		XyFanScheme sc = XyFanScheme.Load(fanPath);
		if (sc.Root == null) return -1;
		for (int i = 0; i < sc.Flat.Count; i++)
		{
			XyFanStep s = sc.Flat[i];
			if (s.Window == window && s.WorkType == workType && s.PosXySetValue > 0 && s.PosXySetValue < sc.SetValues.Count)
			{
				setIndex = s.PosXySetValue;
				return i + 1;
			}
		}
		return -1;
	}

	private static int FindSetStepIn(XyFanScheme sc, int window, int workType)
	{
		if (sc == null) return -1;
		for (int i = 0; i < sc.Flat.Count; i++)
		{
			XyFanStep s = sc.Flat[i];
			if (s.Window == window && s.WorkType == workType && s.PosXySetValue > 0 && s.PosXySetValue < sc.SetValues.Count)
				return s.PosXySetValue;
		}
		return -1;
	}

	/// <summary>固定扩展要找的步骤：窗口3 动作 7..9 / 22..24 且带文件路径。</summary>
	private static int FindGudingStep(XyFanScheme sc)
	{
		for (int i = 0; i < sc.Flat.Count; i++)
		{
			XyFanStep s = sc.Flat[i];
			if (s.Window == 3 && ((s.WorkType >= 7 && s.WorkType <= 9) || (s.WorkType >= 22 && s.WorkType <= 24))
				&& s.PosPathfile > 0 && s.PosPathfile < sc.Strings.Count)
				return i + 1;
		}
		return -1;
	}

	/// <summary>固定扩展的库类型后缀：源码 53696-53705（.txt → txt，其余 → xyk，空 → ".xyk" 的源码写法）。</summary>
	private static string KuExt(string s)
	{
		if (string.IsNullOrEmpty(s)) return ".xyk";
		string t = s.ToLowerInvariant();
		if (t.EndsWith(".txt", StringComparison.Ordinal)) return "txt";
		return "xyk";
	}

	/// <summary>把字符串写进已有槽（260 字节，GBK，补 0）。</summary>
	private static void WriteStringSlot(XyFanScheme sc, int slot, string text)
	{
		int strOff = BitConverter.ToInt32(sc.Data, 20);
		if (strOff <= 0 || slot < 0) throw new InvalidOperationException("方案没有字符串区");
		int p = strOff + slot * XyFanScheme.StrSize;
		if (p < 0 || p + XyFanScheme.StrSize > sc.Data.Length) throw new InvalidOperationException("字符串槽越界");
		byte[] raw = Gbk().GetBytes(text ?? "");
		Array.Clear(sc.Data, p, XyFanScheme.StrSize);
		int n = Math.Min(raw.Length, XyFanScheme.StrSize - 1);
		Array.Copy(raw, 0, sc.Data, p, n);
	}

	/// <summary>
	/// 在字符串区末尾追加 k 条 260 字节字符串，并把后面的参数区/设置区整体后移，
	/// 同时更新 anHead[4]/[5]/[7]/[9]。返回新字节，idx 是新字符串下标。
	/// </summary>
	private static byte[] AppendStrings(byte[] data, List<string> texts, out List<int> idx)
	{
		idx = new List<int>();
		int strCount = BitConverter.ToInt32(data, 16);
		int strOff = BitConverter.ToInt32(data, 20);
		int parOff = BitConverter.ToInt32(data, 28);
		int setOff = BitConverter.ToInt32(data, 36);
		if (strCount < 0) throw new InvalidOperationException("字符串条数为负");
		int add = texts.Count * XyFanScheme.StrSize;
		if (add <= 0) return data;

		int at;
		bool newRegion = false;
		if (strOff > 0 && strCount >= 0 && strOff + strCount * XyFanScheme.StrSize <= data.Length)
		{
			at = strOff + strCount * XyFanScheme.StrSize;
		}
		else
		{
			// 没有字符串区：插在参数区前那个 long 0 之前
			if (parOff <= 0) throw new InvalidOperationException("方案没有参数区，无法定位字符串插入点");
			at = parOff - 4;
			newRegion = true;
		}
		if (at < 0 || at > data.Length) throw new InvalidOperationException("字符串插入点越界");

		byte[] outb = new byte[data.Length + add];
		Array.Copy(data, 0, outb, 0, at);
		for (int i = 0; i < texts.Count; i++)
		{
			int p = at + i * XyFanScheme.StrSize;
			byte[] raw = Gbk().GetBytes(texts[i] ?? "");
			int n = Math.Min(raw.Length, XyFanScheme.StrSize - 1);
			Array.Copy(raw, 0, outb, p, n);
			idx.Add(strCount + i);
		}
		Array.Copy(data, at, outb, at + add, data.Length - at);

		WriteInt(outb, 16, strCount + texts.Count);
		if (newRegion) WriteInt(outb, 20, at);
		if (parOff > 0) WriteInt(outb, 28, parOff + add);
		if (setOff > 0) WriteInt(outb, 36, setOff + add);
		return outb;
	}

	private static void WriteInt(byte[] data, int off, int value)
	{
		byte[] b = BitConverter.GetBytes(value);
		Array.Copy(b, 0, data, off, 4);
	}

	// ------------------------------------------------------------ 幸运条件的文本（源码 59130-59191）

	/// <summary>上一次解析幸运条件时看到的结构（诊断用，写进预览明细）。</summary>
	public static string LastXinyunDiag = "";

	private static string XinyunText(string fanPath)
	{
		XyFanScheme sc = XyFanScheme.Load(fanPath);
		if (sc.Root == null) return "";
		return XinyunTextFromScheme(sc);
	}

	private static string XinyunTextFromScheme(XyFanScheme sc)
	{
		if (sc == null) return "";
		int setIndex = -1;
		StringBuilder seen = new StringBuilder();
		for (int i = 0; i < sc.Flat.Count; i++)
		{
			XyFanStep s = sc.Flat[i];
			seen.Append("[w").Append(s.Window).Append("/a").Append(s.WorkType)
				.Append("/set").Append(s.PosXySetValue).Append(']');
			if (s.Window == 6 && s.WorkType == 1 && s.PosXySetValue > 0 && s.PosXySetValue < sc.SetValues.Count)
			{
				setIndex = s.PosXySetValue;
				break;
			}
		}
		LastXinyunDiag = "Flat=" + sc.Flat.Count + " SetValues=" + sc.SetValues.Count
			+ " setIndex=" + setIndex + " steps=" + seen;
		if (setIndex < 0) return "";
		long[] f = sc.SetValues[setIndex].F;
		int wz = 0;
		if (f[46] != 0 && f[47] > 0 && f[47] < 50) wz = (int)f[47];
		List<string> parts = new List<string>();
		if (f[42] != 0)
		{
			if (wz == 1) parts.Add("最低同位=1");
			else
			{
				string s = "同位=1";
				if (wz != 0) s += " 且 定位=" + wz;
				parts.Add(s);
			}
		}
		if (f[44] != 0)
		{
			if (wz == 1) parts.Add("最低绝对同位=1");
			else
			{
				string s = "绝对同位=1";
				if (wz != 0) s += " 且 绝对定位=" + wz;
				parts.Add(s);
			}
		}
		if (f[48] != 0) parts.Add("最高同位=1");
		if (f[37] != 0) parts.Add("同次=1");
		if (f[34] != 0) parts.Add("最高绝对同位=1");
		if (parts.Count == 0) return "";
		return string.Join(" 或 ", parts.ToArray());
	}

	// ------------------------------------------------------------ 小工具

	private static List<string> TopFans(string dir)
	{
		List<string> list = new List<string>();
		try { list.AddRange(Directory.GetFiles(dir, "*.fan", SearchOption.TopDirectoryOnly)); }
		catch (Exception) { }
		list.Sort(delegate(string a, string b)
		{
			return string.Compare(Path.GetFileName(a), Path.GetFileName(b), StringComparison.OrdinalIgnoreCase);
		});
		return list;
	}

	private static string XiangName(int items)
	{
		string[] names = { "一项", "二项", "三项", "四项", "五项", "六项", "七项", "八项" };
		return (items >= 1 && items < names.Length) ? names[items - 1] : (items + "项");
	}

	/// <summary>
	/// 方案自动可循环的属性：模 10/12 且不带干支变化（源码 53835-53844 的
	/// m_nTotal==10||12 &amp;&amp; m_nGanzhi&lt;1）。内置 25 类 + 自定属性都算。
	/// </summary>
	private static List<int> AutoAttrs()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < XyClassValue.TotalCount; i++)
		{
			int mod = XyClassValue.ModOf(i);
			if (mod != 10 && mod != 12) continue;
			int flag = XyClassValue.IsCustom(i) ? XyClassValue.FlagOf(i) : XyClassTables.Ganzhi[i];
			if (flag < 1) list.Add(i);
		}
		return list;
	}

	/// <summary>相对 方案组 的目录（统一反斜杠）；不在其下返回 ""。</summary>
	private static string RelUnder(string path, string root)
	{
		try
		{
			string p = Path.GetFullPath(path);
			string r = Path.GetFullPath(root).TrimEnd('\\', '/');
			if (p.StartsWith(r + Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase))
			{
				string rel = p.Substring(r.Length + 1);
				int slash = rel.LastIndexOf(Path.DirectorySeparatorChar);
				if (slash < 0) return "";
				return rel.Substring(0, slash);
			}
		}
		catch (Exception)
		{
		}
		return "";
	}

	private static long FileSize(string path)
	{
		try { return new FileInfo(path).Length; } catch (Exception) { return 0; }
	}

	private static void MakeDir(string dir)
	{
		try { if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir); }
		catch (Exception) { }
	}

	private static void Write(string path, byte[] data)
	{
		// 所有 .fan 写入统一走 FanGuard：计算期间会被拦下（方案文件只读），
		// 每次写都留一行日志，事后能查「谁在什么时候改了哪个方案」。
		FanGuard.Write(path, data, "生成类功能");
	}

	private static string Mb(long bytes)
	{
		return (bytes / 1024.0 / 1024.0).ToString("0.##") + " MB";
	}

	private static string Head(List<GenItem> items, int n)
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < items.Count && i < n; i++)
			sb.Append("  ").Append(items[i].Action).Append(' ').Append(items[i].Dest).Append('\n');
		if (items.Count > n) sb.Append("  …还有 ").Append(items.Count - n).Append(" 个\n");
		return sb.ToString();
	}

	private static void Trim(GenPreview p, int limit)
	{
		if (limit <= 0 || p.Items.Count <= limit) return;
		p.Items.RemoveRange(limit, p.Items.Count - limit);
	}
}
