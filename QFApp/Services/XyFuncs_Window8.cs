using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace QFApp.Services;

// ============================================================================
// 窗口8 · 随机公式库（6 个功能）
//
// 逐行对照 Dth742 BaseData.cpp（GBK 源码）：
//   开始生成公式库          HandleFangangTiaojianIn8 case 2  → MakeXy8Shuijiku 52945（目标 %sXY\临时公式）
//   生成公式库到指定目录    case 11 → MakeXy8Shuijiku（目标参数目录，不存在则 CreateSubDirectory）
//   文件转换专用库          case 3  → MakeXyTongyongkuToZhuanyongku 53389 → ZhuanhuanXyGsTxttoZyK 37794
//   文件转换通用库          case 4  → MakeXyZhuanyongkuToTongyongku 53427 → ZhuanhuanXyGsZyKtoTxt 53467
//   目录转换专用库          case 5  → MakeXyMuluTongyongkuToZhuanyongku 53515（*.txt 逐个转，转完删源）
//   目录转换通用库          case 6  → MakeXyMuluZhuanyongkuToTongyongku 53578（*.xyk 逐个转，转完删源）
//   另按 MakeFm8ShengchengKu 14639 的库结构（库号/项数/数字项/不重复）与
//   SaveXyTygsFromRichedit 42879 / SaveXyZygsFromRichedit 42959 的存盘口径。
//
// 生成规则（MakeXy8Shuijiku 53000..53170）：
//   球序      m_anXy8Second[0]  0 落球 / 1 大小 / 2 随机
//   公式类    [2]=0 用 [3] 固定；=1 在模数 [4]..[5] 的类里随机
//   项数      [6]..[7] 随机
//   数字项    [9]=0 用 [11] 固定值；=1 取 rand()%模数
//   库类型    [8]  0 .txt / 1 .xyk
//   排除相同  [12]/[13] 前 N 期结果值序列 + 类 + 球序 相同即丢（GetXy1GongshiNTerm 21645）
//   过滤      [17..20] 先算 N 期命中数，不在 [min,max] 的丢（GetXy2GongshiTiqu*）
//   库数/起始/条数  [14]/[15]/[16]
//   文件名    %05d + 扩展名；每库结束报「含%d条公式的文件[%s]已生成.」
//   总报「共生成了从[%d]开始的%d个公式库文件.」
// 默认值取 CheckXy8Shezhi 53229（库数 10、每库 100 条、项数 2..2、数字项 0、排除 30 期…）。
// 对话框里的这些开关在本版表现为输入框里的「键=值」行（见 XyFuncSet）。
// ============================================================================

internal static class XyW8Core
{
	/// <summary>一次最多落盘多少条记录（120 字节/条，20 万条≈23MB），超出部分不再生成并在结果里说明。</summary>
	internal const int MaxTotalRecords = 200000;

	internal static string LibDirDefault
	{
		get { return XyGongshiIo.Dir("临时公式"); }
	}

	// ---------------------------------------------------------------- 生成公式库

	internal static string Generate(XyFuncContext ctx, string title, bool toDir)
	{
		if (ctx == null) return XyFuncStatus.Fail(title + "\n没有可用的上下文。");
		List<XyVerify.Row> rows = ctx.Rows;
		if (rows == null || rows.Count < 3) return XyFuncStatus.Fail(title + "\n开奖记录不足（至少 3 期），无法生成公式库。");

		XyFuncSet set = new XyFuncSet(ctx.Input);
		int basePos = Math.Min(ctx.EndIndex, rows.Count - 1);

		// 目标目录：界面上填了「目录=」且是「生成公式库到指定目录」才用它；
		// 没填（两种生成都一样）→ 存进 XY\公式库 下按属性类的子文件夹
		string dirArg = set.Str("目录", "");
		string dir = (toDir && dirArg.Length > 0) ? XyGongshiIo.ResolvePath(dirArg) : "";
		if (dir.Length == 0) dir = LibDirDefault;

		// 库数 / 每库条数（参数A = 库数，参数B = 每库条数）
		int kuCount = ctx.ParamA > 0 ? ctx.ParamA : set.Int("库数", 10);
		int perKu = ctx.ParamB > 0 ? ctx.ParamB : set.Int("每库条数", 100);
		if (kuCount < 1) kuCount = 1;
		if (perKu < 1) perKu = 1;
		if (perKu > MaxTotalRecords) perKu = MaxTotalRecords;
		if (kuCount > MaxTotalRecords) kuCount = MaxTotalRecords;

		// 项数起止
		int itemMin = 2;
		int itemMax = 2;
		set.Range("项数", ref itemMin, ref itemMax);
		if (itemMin < 1) itemMin = 1;
		if (itemMin > 36) itemMin = 36;
		if (itemMax < itemMin) itemMax = itemMin;
		if (itemMax > 36) itemMax = 36;

		// 球序
		int sortMode = ctx.SizeOrder ? 1 : 0;
		string sortText = set.Str("球序", "");
		if (sortText.Length > 0)
		{
			string s = sortText.ToLowerInvariant();
			if (s.IndexOf("随") >= 0) sortMode = 2;
			else if (s.IndexOf("大") >= 0 || s == "1" || s.IndexOf("dx") >= 0) sortMode = 1;
			else if (s.IndexOf("落") >= 0 || s == "0" || s.IndexOf("lq") >= 0) sortMode = 0;
		}

		// 公式类：固定 or 按模数区间随机
		bool clsChange = set.Int("属性变化", 0) != 0;
		int cls = XyW3Core.ClassOf(ctx);
		// 用户要求：随机生成的公式库要存进「公式库」，并按属性进对应子文件夹
		// （「生成公式库到指定目录」才写到用户指定的目录）
		if (!toDir || string.IsNullOrEmpty(dirArg))
		{
			try
			{
				string libRoot = FormulaLibrary.Dir;
				try { FormulaLibrary.EnsureFolders(); } catch { }
				string folder = "";
				if (!clsChange)
				{
					folder = XyW3Core.ClassName(cls) ?? "";
					if (folder == "单特类") folder = "";
				}
				dir = folder.Length > 0 ? Path.Combine(libRoot, folder) : libRoot;
			}
			catch { }
		}
		try
		{
			if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
		}
		catch (Exception ex)
		{
			return title + "\n目录建不了：" + dir + "\n" + ex.Message;
		}
		int modMin = XyW3Core.ModOf(cls);
		int modMax = modMin;
		set.Range("属性模数", ref modMin, ref modMax);
		if (modMin < 2) modMin = 2;
		if (modMax < modMin) modMax = modMin;
		if (modMax > 49) modMax = 49;
		List<int> clsPool = new List<int>();
		if (clsChange)
		{
			for (int c = 0; c < MxyEngine.ClassMods.Length; c++)
			{
				int m = MxyEngine.ClassMods[c];
				if (m >= modMin && m <= modMax) clsPool.Add(c);
			}
			if (clsPool.Count == 0) clsPool.Add(cls);
		}

		// 数字项
		bool numberRandom = set.Int("数字项", 0) != 0;
		int fixedNumber = set.Int("常数", 0);

		// 库类型
		bool zyk = set.Str("库类型", "txt").ToLowerInvariant().IndexOf("xyk") >= 0;
		string ext = zyk ? ".xyk" : ".txt";

		// 排除相同 N 期
		int noSame = set.Int("排除", 0);
		if (noSame < 0) noSame = 0;
		if (noSame > 99) noSame = 99;
		string noSameNote = "";
		if (noSame > 0 && basePos <= noSame)
		{
			// 原版 GetXy1GongshiNTerm 在 nPos<=nTerms 时整体返回 0，前 N 期值全一样，等于把所有公式判重
			noSameNote = "（历史只有 " + basePos + " 期，凑不出 " + noSame + " 期，原版此时前 N 期值全 0，会把公式全判成重复，请把「排除」改小）";
		}

		// 过滤：过滤=期数,最小,最大
		int gTerms = 0;
		int gMin = 0;
		int gMax = 0;
		if (set.Has("过滤"))
		{
			set.Triple("过滤", ref gTerms, ref gMin, ref gMax);
			if (gTerms < 1) gTerms = 1;
			if (gTerms > 2000) gTerms = 2000;
			if (gMin < 0) gMin = 0;
			if (gMax < gMin) gMax = gMin;
			if (gMax > gTerms) gMax = gTerms;
		}

		// 公式类型 0 普通 / 1 模49 / 2 定位
		int mode = set.Int("公式类型", 0);
		if (mode < 0) mode = 0;
		if (mode > 2) mode = 2;
		int left = set.Has("左界") ? set.Int("左界", ctx.Left) : ctx.Left;
		int right = set.Has("右界") ? set.Int("右界", ctx.Right) : ctx.Right;
		if (left < 0) left = 0;
		if (right < 0) right = 0;

		int dirIdx = XyW3Core.DirOf(ctx);

		// 参数池：本工程 MxyEngine.Names 的全部下标（原版是界面勾选的参数集合）
		int poolCount = MxyEngine.Names.Length;

		long requested = (long)kuCount * perKu;
		long allowed = Math.Min(requested, MaxTotalRecords);
		long made = 0;

		Random rnd = new Random((int)(DateTime.Now.Ticks & 0x7FFFFFFF));

		StringBuilder sb = new StringBuilder();
		sb.AppendLine(title);
		sb.Append("目录：").Append(dir).AppendLine();
		sb.Append("生成设置：库数 ").Append(kuCount).Append("｜每库 ").Append(perKu).Append(" 条")
			.Append("｜项数 ").Append(itemMin);
		if (itemMax > itemMin) sb.Append("~").Append(itemMax);
		sb.Append("｜球序 ").Append(sortMode == 2 ? "随机" : (sortMode == 1 ? "大小序" : "落球序"));
		if (clsChange) sb.Append("｜公式类 模").Append(modMin).Append("~").Append(modMax).Append("随机");
		else sb.Append("｜公式类 ").Append(XyW3Core.ClassName(cls)).Append("（模 ").Append(XyW3Core.ModOf(cls)).Append("）");
		sb.Append("｜数字项 ").Append(numberRandom ? "0..模数-1 随机" : fixedNumber.ToString());
		sb.Append("｜库类型 ").Append(zyk ? "专用库(.xyk)" : "通用库(.txt)");
		if (noSame > 0) sb.Append("｜排除相同 ").Append(noSame).Append(" 期");
		if (gTerms > 0) sb.Append("｜过滤 ").Append(gTerms).Append(" 期命中 ").Append(gMin).Append("~").Append(gMax);
		sb.Append("｜公式类型 ").Append(mode == 1 ? "模49" : (mode == 2 ? "定位" : "普通"));
		if (mode == 2) sb.Append("（左").Append(left).Append(" 右").Append(right).Append("）");
		// 期数口径（2026-12-10 统一）：随机公式与期号无关，只用基准期（最新开出）那期的属性表，
		// 所以这里写「基准期 X（已开出）」，并顺带给出去重期数的目标期，避免和别的窗口混读。
		sb.Append("｜基准期 ").Append(XyW3Core.PeriodLabel(rows[basePos])).Append("（已开出）");
		sb.Append("｜目标期 ").Append(XyFal.TargetQiB(rows, basePos));
		sb.AppendLine();
		if (noSameNote.Length > 0) sb.AppendLine(noSameNote);
		if (allowed < requested)
		{
			sb.Append("（请求 ").Append(requested).Append(" 条，单次上限 ").Append(MaxTotalRecords)
				.Append(" 条，超出部分不再生成）").AppendLine();
		}
		sb.AppendLine();

		int opened = 0;
		int fileIndex = 1;
		StringBuilder sample = new StringBuilder();
		for (int ku = 1; ku <= kuCount && made < allowed; ku++)
		{
			string name = DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + fileIndex.ToString("000");
			fileIndex++;
			string path = Path.Combine(dir, name + ext);
			List<XyRec> recs = new List<XyRec>();
			HashSet<string> dedupe = new HashSet<string>(StringComparer.Ordinal);
			long guolued = 0;
			long paichued = 0;
			int guard = 0;
			int guardMax = perKu * 40 + 4000;

			while (recs.Count < perKu && made < allowed && guard < guardMax)
			{
				guard++;
				XyRec r = new XyRec();
				r.Sort = sortMode == 2 ? rnd.Next(2) : sortMode;
				int clsCur = cls;
				if (clsChange && clsPool.Count > 0) clsCur = clsPool[rnd.Next(clsPool.Count)];
				r.ClassIdx = clsCur;
				int modCur = XyW3Core.ModOf(clsCur);

				int count = itemMin;
				if (itemMax > itemMin) count += rnd.Next(itemMax - itemMin + 1);
				r.Count = count;
				for (int t = 0; t < count; t++) r.Items[t] = rnd.Next(poolCount);

				r.Number = numberRandom ? rnd.Next(modCur) : fixedNumber;
				r.Dalei = mode;
				r.Left = left;
				r.Right = right;

				FormulaParser.Formula f = XyW3Core.ToFormula(r);
				if (f == null) continue;

				// 过滤（MakeXy8Shuijiku 53123）
				if (gTerms > 0)
				{
					int fit = XyW3Core.CountHits(f, rows, basePos, gTerms, mode, clsCur, dirIdx, left, right);
					if (fit < 0 || fit < gMin || fit > gMax)
					{
						guolued++;
						continue;
					}
				}

				// 排除相同 N 期（53144）
				if (noSame > 0)
				{
					string key = XyW3Core.DedupeKey(f, rows, basePos, noSame, mode, clsCur);
					if (!dedupe.Add(key))
					{
						paichued++;
						continue;
					}
				}

				recs.Add(r);
				made++;
				if (sample.Length < 400)
				{
					sample.Append("    ").Append(ku).Append('-').Append(recs.Count).Append("  ")
						.Append(XyGongshiIo.Text(r)).Append('\n');
				}
			}

			// 一条都没生成就别留 0 字节的空文件（用户看到会以为算坏了）
			if (recs.Count == 0)
			{
				sb.Append("第").Append(ku).Append("库没有符合条件的公式（过滤了 ").Append(guolued)
					.Append(" 条、排除了 ").Append(paichued).Append(" 条），跳过不写空文件。").AppendLine();
				continue;
			}

			try
			{
				if (zyk) XyGongshiIo.WriteZyk(path, recs);
				else XyGongshiIo.WriteTxt(path, recs, false);
			}
			catch (Exception ex)
			{
				sb.Append("写入失败：").Append(path).Append("  ").Append(ex.Message).AppendLine();
				break;
			}
			opened++;

			sb.Append("含").Append(recs.Count).Append("条公式的文件[").Append(path).Append("]已生成.");
			if (gTerms > 0) sb.Append("过滤公式").Append(guolued).Append("条.");
			if (noSame > 0) sb.Append("排除公式").Append(paichued).Append("条.");
			sb.AppendLine();
		}

		sb.Append("共生成了从[").Append(1).Append("]开始的").Append(opened).Append("个公式库文件，共 ")
			.Append(made).Append(" 条公式。").AppendLine();
		if (sample.Length > 0)
		{
			sb.AppendLine("示例（前几条）：");
			sb.Append(sample);
		}
		if (zyk)
		{
			sb.Append("每库为定长记录：sizeof(GONGSHIT)=").Append(XyGongshiIo.RecBytes)
				.Append(" 字节，可直接用于窗口3 的「文件批量 / 文件分公式」。").AppendLine();
		}
		else
		{
			sb.Append("通用库为一行一条公式的文本，可先跑「文件转换专用库」再用于窗口3。").AppendLine();
		}
		return sb.ToString();
	}

	// ---------------------------------------------------------------- 转换

	/// <summary>文件转换专用库 / 文件转换通用库。</summary>
	internal static string ConvertFile(XyFuncContext ctx, string title, bool toZyk)
	{
		XyFuncSet set = new XyFuncSet(ctx == null ? "" : ctx.Input);
		string arg = set.Has("文件") ? set.Str("文件", "") : (ctx == null ? "" : (ctx.ParamAText ?? ""));
		string path = XyGongshiIo.ResolvePath(arg);
		if (path.Length == 0)
		{
			return title + "\n参数A 里填要转换的文件路径（.txt 或 .xyk）。\n本版可用的公式库：\n"
				+ XyW3Impl.LibraryList();
		}
		if (!File.Exists(path))
		{
			return XyFuncStatus.Fail(title + "\n文件不存在：" + path + "\n本版可用的公式库：\n" + XyW3Impl.LibraryList());
		}

		string des = ChangeExt(path, toZyk);
		if (string.Equals(des, path, StringComparison.OrdinalIgnoreCase))
		{
			return title + "\n这个文件已经是" + (toZyk ? "专用库(.xyk)" : "通用库(.txt)")
				+ "，不用再转：" + path;
		}
		StringBuilder sb = new StringBuilder();
		sb.AppendLine(title);
		sb.Append("源：").Append(path).AppendLine();
		sb.Append("目标：").Append(des).AppendLine();

		int count = toZyk ? TxtToZyk(path, des) : ZykToTxt(path, des);
		if (count > 0)
		{
			try
			{
				File.Delete(path);      // 原版转完删源文件（53389 / 53427）
				sb.Append("（源文件已删除，与原版一致）").AppendLine();
			}
			catch
			{
			}
		}
		sb.Append("转换为").Append(toZyk ? "专用库" : "通用库").Append(":处理了").Append(count).Append("条公式");
		return sb.ToString();
	}

	/// <summary>目录转换专用库 / 目录转换通用库。</summary>
	internal static string ConvertDir(XyFuncContext ctx, string title, bool toZyk)
	{
		XyFuncSet set = new XyFuncSet(ctx == null ? "" : ctx.Input);
		string arg = set.Has("目录") ? set.Str("目录", "") : (ctx == null ? "" : (ctx.ParamAText ?? ""));
		string dir = XyGongshiIo.ResolvePath(arg);
		if (dir.Length == 0) dir = LibDirDefault;
		if (!Directory.Exists(dir))
		{
			return XyFuncStatus.Fail(title + "\n目录不存在：" + dir);
		}

		string pattern = toZyk ? "*.txt" : "*.xyk";
		string[] files;
		try
		{
			files = Directory.GetFiles(dir, pattern);
		}
		catch (Exception ex)
		{
			return XyFuncStatus.Fail(title + "\n读取目录失败：" + ex.Message);
		}
		Array.Sort(files, StringComparer.Ordinal);

		StringBuilder sb = new StringBuilder();
		sb.AppendLine(title);
		sb.Append("目录：").Append(dir).AppendLine();
		sb.Append("匹配：").Append(pattern).Append("（").Append(files.Length).Append(" 个）").AppendLine();
		sb.AppendLine();

		int filesDone = 0;
		StringBuilder detail = new StringBuilder();
		foreach (string f in files)
		{
			string des = ChangeExt(f, toZyk);
			int n;
			try
			{
				n = toZyk ? TxtToZyk(f, des) : ZykToTxt(f, des);
			}
			catch (Exception ex)
			{
				detail.Append("  ").Append(Path.GetFileName(f)).Append(" 出错：").Append(ex.Message).Append('\n');
				continue;
			}
			if (n > 0)
			{
				try
				{
					File.Delete(f);
				}
				catch
				{
				}
				filesDone++;
				detail.Append("  ").Append(Path.GetFileName(f)).Append(" → ")
					.Append(Path.GetFileName(des)).Append("  ").Append(n).Append(" 条\n");
			}
			else
			{
				detail.Append("  ").Append(Path.GetFileName(f)).Append("  没有可用公式，跳过\n");
			}
		}
		sb.Append(detail);
		sb.AppendLine();
		sb.Append("目录转换").Append(toZyk ? "专用库" : "通用库").Append(":处理了").Append(filesDone).Append("个文件");
		return sb.ToString();
	}

	private static string ChangeExt(string path, bool toZyk)
	{
		string p = path;
		if (p.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)) p = p.Substring(0, p.Length - 4);
		else if (p.EndsWith(".xyk", StringComparison.OrdinalIgnoreCase)) p = p.Substring(0, p.Length - 4);
		else if (p.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase)) p = p.Substring(0, p.Length - 4);
		return p + (toZyk ? ".xyk" : ".txt");
	}

	/// <summary>
	/// 通用库(.txt) → 专用库(.xyk)。原版 ZhuanhuanXyGsTxttoZyK 37794 用 nAll=1：
	/// 认不出的行写一条「m_nType=-1」的空白记录，行数不变，返回值含空白记录。
	/// </summary>
	private static int TxtToZyk(string src, string des)
	{
		string text = XyGongshiIo.DecodeText(File.ReadAllBytes(src));
		List<byte> bytes = new List<byte>();
		int count = 0;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length == 0) continue;
			XyRec r;
			if (XyGongshiIo.TryParseText(line, out r))
			{
				byte[] b = XyGongshiIo.ToBytes(r);
				for (int i = 0; i < b.Length; i++) bytes.Add(b[i]);
				count++;
			}
			else
			{
				byte[] b = XyGongshiIo.NullBytes();
				for (int i = 0; i < b.Length; i++) bytes.Add(b[i]);
				count++;
			}
		}
		File.WriteAllBytes(des, bytes.ToArray());
		return count;
	}

	/// <summary>
	/// 专用库(.xyk) → 通用库(.txt)。原版 ZhuanhuanXyGsZyKtoTxt 53467 用 nAll=1：
	/// 无效记录写一个空行，行数与记录数一致。
	/// </summary>
	private static int ZykToTxt(string src, string des)
	{
		byte[] bytes = File.ReadAllBytes(src);
		StringBuilder sb = new StringBuilder();
		int count = 0;
		for (int off = 0; off + XyGongshiIo.RecBytes <= bytes.Length; off += XyGongshiIo.RecBytes)
		{
			XyRec r = XyGongshiIo.FromBytes(bytes, off);
			if (r != null) sb.Append(XyGongshiIo.Text(r));
			sb.Append('\n');
			count++;
		}
		File.WriteAllBytes(des, new UTF8Encoding(false).GetBytes(sb.ToString()));
		return count;
	}
}

// ============================================================================
// 6 个功能
// ============================================================================

internal sealed class XyW8Gen : IXyFunc
{
	public string Name { get { return "开始生成公式库"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW8Core.Generate(ctx, Name, false);
	}
}

internal sealed class XyW8GenToDir : IXyFunc
{
	public string Name { get { return "生成公式库到指定目录"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW8Core.Generate(ctx, Name, true);
	}
}

internal sealed class XyW8FileToZyk : IXyFunc
{
	public string Name { get { return "文件转换专用库"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW8Core.ConvertFile(ctx, Name, true);
	}
}

internal sealed class XyW8FileToTxt : IXyFunc
{
	public string Name { get { return "文件转换通用库"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW8Core.ConvertFile(ctx, Name, false);
	}
}

internal sealed class XyW8DirToZyk : IXyFunc
{
	public string Name { get { return "目录转换专用库"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW8Core.ConvertDir(ctx, Name, true);
	}
}

internal sealed class XyW8DirToTxt : IXyFunc
{
	public string Name { get { return "目录转换通用库"; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW8Core.ConvertDir(ctx, Name, false);
	}
}