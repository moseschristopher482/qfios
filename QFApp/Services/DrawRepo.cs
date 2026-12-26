using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

/// <summary>一个彩种：名字 + 包内随附数据 + 远端更新地址。</summary>
public sealed class DrawType
{
	public string Name = "";
	public string Asset = "";        // 例 "qf/q00011.txt"
	public string Remote = "";       // 仓库里的原始文件
	public string FetchUrl = "";     // 直连数据源（可选，需要转换的留空）
	public bool IsCcPw;                // CC彩票网 JSON 接口
	public bool IsBingo;               // 台湾宾果六合彩：期号直接用官网 officialissue（9位，递增），不按日期+场次拼
	public bool IsCc6;                 // CC六合彩：期号直接用官网 officialissue（8位日期 20261222），下期=次日
	public bool IsSsc;                 // 时时彩（CC5分彩）：每期 5 个数字（0~9），没有特码
	/// <summary>自动更新间隔（秒），0 = 不自动。5 分钟一期的彩种填 60。</summary>
	public int AutoRefreshSeconds;

	/// <summary>本彩种开奖时间（补星/自动更新用）：默认 21:36</summary>
	public int StarHour = 21;
	public int StarMinute = 36;
	public bool IsKl8;                // 快乐8：官方接口返回 JSON
	public bool IsCustom;              // 用户导入的彩种（Asset 是绝对路径）
	/// <summary>期号偏移：显示期号 = 源期号 + 偏移（对齐网站上的期号）。</summary>
	public int PeriodOffset;

	/// <summary>本地缓存文件名。</summary>
	public string CacheName
	{
		get { return Path.GetFileName(Asset); }
	}
}

/// <summary>
/// 彩种表 + 各彩种数据加载/缓存。
/// 目前两个彩种的数据都在安装包里，格式统一为「日期 期号 7个号码」。
/// </summary>
public static class DrawRepo
{
	public static readonly List<DrawType> Types = new List<DrawType>
	{
		new DrawType
		{
			Name = "新澳门私",
			Asset = "qf/q00011.txt",
			Remote = "https://raw.githubusercontent.com/xiaobosjds/qfios-dl/main/q00011.txt",
			FetchUrl = DrawData.SourceXinAoMen,
		},
		new DrawType
		{
			Name = "香港官方",
			Asset = "qf/q00012.txt",
			Remote = "https://raw.githubusercontent.com/xiaobosjds/qfios-dl/main/q00012.txt",
			FetchUrl = DrawData.SourceXiangGang,
		},
		new DrawType
		{
			Name = "福彩官方",
			Asset = "qf/q00015.txt",
			Remote = "https://raw.githubusercontent.com/xiaobosjds/qfios-dl/main/q00015.txt",
			FetchUrl = "https://wuweicb9.com/kj/CBBJHK1.txt",
		},
		new DrawType
		{
			Name = "CC六合彩",
			Asset = "qf/q00021.txt",
			FetchUrl = "https://cccpw.cc/api/result?cbid=CBCC1DHK&page=1",
			IsCcPw = true,
			IsCc6 = true,
			// 每天 11:00 一期：不按 60 秒刷；由 AutoRefreshDue 只在开奖时间窗口内检查
			AutoRefreshSeconds = 0,
			StarHour = 11,
			StarMinute = 0,
		},
		new DrawType
		{
			Name = "台湾官方",
			Asset = "qf/q00018.txt",
			Remote = "https://raw.githubusercontent.com/xiaobosjds/qfios-dl/main/q00018.txt",
			FetchUrl = "https://wuweicb9.com/kj/CBTWHK1.txt",
		},
		// 用户要求加回：澳门5分（澳5，CC 源 CBMO5HK，5 分钟一期，12 位显示期号，库里存 7 位）
		new DrawType
		{
			Name = "澳门5分六合彩",
			Asset = "qf/q00020.txt",
			FetchUrl = "https://cccpw.cc/api/result?cbid=CBMO5HK&page=1",
			IsCcPw = true,
			AutoRefreshSeconds = 270,
		},
		// 用户要求加回：CC5分彩（cc5，CC 源 CBCC5SSC，5 分钟一期，每期 5 个数字）
		new DrawType
		{
			Name = "CC5分彩",
			Asset = "qf/q00022.txt",
			FetchUrl = "https://cccpw.cc/api/result?cbid=CBCC5SSC&page=1",
			IsCcPw = true,
			IsSsc = true,
			AutoRefreshSeconds = 270,
		},
		// 用户要求加回：台湾宾果六合彩（宾果，CC 源 CBBINGOHK，5 分钟一期，9 位官网期号）
		new DrawType
		{
			Name = "台湾宾果六合彩",
			Asset = "qf/q00019.txt",
			FetchUrl = "https://cccpw.cc/api/result?cbid=CBBINGOHK&page=1",
			IsCcPw = true,
			IsBingo = true,
			AutoRefreshSeconds = 270,
		},

	};

	private static string CustomFile
	{
		get
		{
			string dir = Microsoft.Maui.Storage.FileSystem.AppDataDirectory;
			Directory.CreateDirectory(dir);
			return Path.Combine(dir, "custom_types.json");
		}
	}

	/// <summary>把用户导入的彩种登记进来（并持久化）。</summary>
	public static DrawType AddCustom(string name, string filePath)
	{
		DrawType t = new DrawType { Name = name, Asset = filePath, IsCustom = true };
		Types.Add(t);
		SaveCustom();
		return t;
	}

	private static void SaveCustom()
	{
		try
		{
			List<string[]> list = new List<string[]>();
			foreach (DrawType t in Types) if (t.IsCustom) list.Add(new[] { t.Name, t.Asset });
			File.WriteAllText(CustomFile, System.Text.Json.JsonSerializer.Serialize(list));
		}
		catch
		{
		}
	}

	/// <summary>启动时恢复用户导入的彩种。</summary>
	public static void LoadCustom()
	{
		try
		{
			string f = CustomFile;
			if (!File.Exists(f)) return;
			List<string[]> list = System.Text.Json.JsonSerializer.Deserialize<List<string[]>>(File.ReadAllText(f));
			if (list == null) return;
			foreach (string[] it in list)
			{
				if (it == null || it.Length < 2) continue;
				if (File.Exists(it[1]) && !Types.Exists(x => x.Name == it[0]))
					Types.Add(new DrawType { Name = it[0], Asset = it[1], IsCustom = true });
			}
		}
		catch
		{
		}
	}

	/// <summary>记住当前彩种（下次启动恢复）。</summary>
	public static void SaveCurrent()
	{
		try
		{
			if (Current >= 0 && Current < Types.Count)
				Microsoft.Maui.Storage.Preferences.Set("draw_type_name", Types[Current].Name);
		}
		catch
		{
		}
	}

	/// <summary>启动时恢复上次的彩种。</summary>
	public static void RestoreCurrent()
	{
		try
		{
			string name = Microsoft.Maui.Storage.Preferences.Get("draw_type_name", "");
			if (string.IsNullOrEmpty(name)) return;
			for (int i = 0; i < Types.Count; i++)
			{
				if (Types[i].Name == name) { Current = i; return; }
			}
		}
		catch
		{
		}
	}

	/// <summary>
	/// 各彩种分开刷新：
	///   · 5 分钟一期（澳门5分 / 台湾宾果）：AutoRefreshSeconds=270，每 4 分 30 秒拉一次；
	///   · 每天一期（新澳/香港/福彩/老澳/台湾/CC六合）：不常驻轮询，只在开奖时间后 3 小时内每 4 分 30 秒检查一次；
	///   · 其余时间不联网，点「更新到最新」才手动拉。
	/// </summary>
	public static int AutoRefreshCheckSeconds(DrawType t)
	{
		if (t == null) return 0;
		if (t.AutoRefreshSeconds > 0) return Math.Max(30, t.AutoRefreshSeconds);
		return 270;
	}

	/// <summary>现在是否到了该彩种该刷新的时段：5分彩一直刷；每日彩种只在开奖时间后 3 小时内刷。</summary>
	public static bool AutoRefreshDue(DrawType t)
	{
		try
		{
			if (t == null) return false;
			if (t.AutoRefreshSeconds > 0) return true;
			int now = DateTime.Now.Hour * 60 + DateTime.Now.Minute;
			int draw = t.StarHour * 60 + t.StarMinute;
			int diff = ((now - draw) % 1440 + 1440) % 1440;
			return diff <= 180;
		}
		catch { return false; }
	}

	/// <summary>当前彩种下标。</summary>
	public static int Current;

	public static DrawType Cur
	{
		get { return Types[Math.Max(0, Math.Min(Current, Types.Count - 1))]; }
	}

	public static string LocalPath(DrawType t)
	{
		// 和桌面版一样放在 XY\开奖数据\新澳门记录.txt / 香港彩记录.txt
		try
		{
			Services.XyDirs.Ensure();
			return Path.Combine(Services.XyDirs.DrawDir, t.Name + "记录.txt");
		}
		catch
		{
			return Path.Combine(FileSystem.AppDataDirectory, t.CacheName);
		}
	}

	/// <summary>把数据整理成桌面版开奖记录格式：日期 期号 7个号码（空格分隔，一行一期）。</summary>
	public static string ToRecordFormat(string text)
	{
		if (string.IsNullOrEmpty(text)) return "";
		System.Text.StringBuilder sb = new System.Text.StringBuilder(text.Length);
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length < 12) continue;
			string[] p = line.Replace(',', ' ').Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			if (p.Length < 7) continue;
			if (p[0].Length < 8) continue;
			int ncol = p.Length >= 9 ? 9 : p.Length;   // CC5分彩只有 5 个数字（7 列）；六合彩 9 列
			int v;
			if (!int.TryParse(p[1], out v)) continue;
			bool ok = true;
			for (int i = 2; i < ncol; i++) if (!int.TryParse(p[i], out v)) { ok = false; break; }
			if (!ok) continue;
			sb.Append(p[0]).Append(' ').Append(p[1]);
			for (int i = 2; i < ncol; i++) sb.Append(' ').Append(p[i]);
			sb.Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>
	/// 清洗旧缓存里的「错期号」行：宾果只认 9 位官网期号、CC六合只认 8 位日期期号、5分彩只认 7 位内部期号。
	/// 以前版本可能把宾果存成 202612240056 这种 12 位行，和 115072527 混在一起按字符串排序会排到后面 → 最新一期变成错行（数据对不上）。
	/// </summary>
	private static string CleanForType(DrawType t, string text)
	{
		if (t == null || string.IsNullOrEmpty(text)) return text;
		if (!(t.IsBingo || t.IsCc6 || t.IsCcPw)) return text;
		int wantLen = t.IsBingo ? 9 : (t.IsCc6 ? 8 : 7);
		try
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder(text.Length);
			foreach (string raw in text.Replace("\r", "").Split('\n'))
			{
				string line = raw.Trim();
				if (line.Length == 0) continue;
				string[] p = line.Replace(',', ' ').Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
				if (p.Length < 7) continue;
				string per = p[1];
				bool digits = per.Length > 0;
				for (int i = 0; i < per.Length; i++) if (per[i] < '0' || per[i] > '9') { digits = false; break; }
				if (!digits || per.Length != wantLen) continue;
				int ncol = p.Length >= 9 ? 9 : p.Length;   // CC5分彩 5 个数字（7 列）；六合彩 7 个（9 列）
				sb.Append(p[0]).Append(' ').Append(per);
				for (int i = 2; i < ncol; i++) sb.Append(' ').Append(p[i]);
				sb.Append('\n');
			}
			return sb.Length > 0 ? sb.ToString() : text;
		}
		catch { return text; }
	}

	/// <summary>读当前彩种数据：本地缓存优先，其次包内。</summary>
	public static Task<string> LoadAsync()
	{
		return LoadForAsync(Cur);
	}

	/// <summary>读指定彩种的数据（不改当前彩种）：本地缓存优先，其次包内。</summary>
	public static async Task<string> LoadForAsync(DrawType t)
	{
		if (t == null) return "";
		if (t.IsCustom && File.Exists(t.Asset))
		{
			try { return await File.ReadAllTextAsync(t.Asset); } catch { }
		}
		try
		{
			string p = LocalPath(t);
			if (File.Exists(p))
			{
				string s = await File.ReadAllTextAsync(p);
				// 本地缓存可能比包里旧（老安装留下的）：算新一期时就会一条公式都匹配不到。
				// 这里比一下「最新期号」，包内更新就直接换成包内的。
				if (s != null && s.Length > 500 && !await BundleNewerThan(t, s))
					return CleanForType(t, s);
			}
		}
		catch
		{
		}
		try
		{
			using Stream stream = await FileSystem.OpenAppPackageFileAsync(t.Asset);
			using StreamReader reader = new StreamReader(stream);
			string builtin = await reader.ReadToEndAsync();
			// 把包内数据落到 XY\开奖数据\xxx记录.txt，和桌面版目录一致（用户可直接替换）
			try
			{
				string p = LocalPath(t);
				string dir = Path.GetDirectoryName(p);
				if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
				await File.WriteAllTextAsync(p, ToRecordFormat(builtin));
			}
			catch
			{
			}
			return CleanForType(t, builtin);
		}
		catch
		{
			return "";
		}
	}

	/// <summary>
	/// 包内那份数据是否比本地缓存新（按「最新期号」比）。包内读不到就返回 false（保留本地）。
	/// 只比期号，不解析日期，够用且快（读一次包内文本，几万字节）。
	/// </summary>
	private static async Task<bool> BundleNewerThan(DrawType t, string local)
	{
		try
		{
			if (t == null || string.IsNullOrEmpty(t.Asset)) return false;
			using Stream stream = await FileSystem.OpenAppPackageFileAsync(t.Asset);
			using StreamReader reader = new StreamReader(stream);
			string builtin = await reader.ReadToEndAsync();
			if (string.IsNullOrEmpty(builtin)) return false;
			long a = LatestPeriodOf(builtin);
			long b = LatestPeriodOf(local);
			return a > b && b > 0;
		}
		catch
		{
			return false;
		}
	}

	/// <summary>文本里最大的期号（3~4 位数字，取第二列；读不到返回 0）。</summary>
	private static long LatestPeriodOf(string text)
	{
		if (string.IsNullOrEmpty(text)) return 0;
		long best = 0;
		string[] lines = text.Split('\n');
		for (int i = 0; i < lines.Length; i++)
		{
			string line = lines[i].Trim();
			if (line.Length == 0) continue;
			// 固定取第 2 列（日期 期号 号码…）；5分彩是 7 位期号，旧逻辑只认 3~4 位，会拿球号当新期号，导致包内旧数据覆盖本地新数据
			string[] f = line.Replace(',', ' ').Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			if (f.Length < 7) continue;
			string d = Digits(f[1]);
			long v;
			if (d.Length >= 3 && long.TryParse(d, out v) && v > best) best = v;
		}
		return best;
	}

	private static string Digits(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		System.Text.StringBuilder sb = new System.Text.StringBuilder(s.Length);
		foreach (char c in s) if (c >= '0' && c <= '9') sb.Append(c);
		return sb.ToString();
	}

	/// <summary>最近一次更新的诊断信息（界面直接显示，便于定位「为什么没更新」）。</summary>
	public static string LastDetail = "";

	/// <summary>
	/// 最近一次更新失败时给用户看的多行说明：失败原因 + 尝试过的地址。
	/// 成功时清空。历史页顶部的红字直接显示这一段，不再静默失败。
	/// </summary>
	public static string LastFailText = "";

	/// <summary>本次更新尝试过的地址（顺序即尝试顺序）。</summary>
	public static readonly List<string> LastTried = new List<string>();

	private static string _lastLogKey = "";
	private static DateTime _lastLogAt = DateTime.MinValue;

	/// <summary>联网更新当前彩种；有新数据返回 true。</summary>
	/// <summary>把所有彩种都更新一遍（新澳、香港…），启动时调用。</summary>
	public static async Task<int> UpdateAllAsync()
	{
		int changed = 0;
		int keep = Current;
		for (int i = 0; i < Types.Count; i++)
		{
			try
			{
				Current = i;
				if (await UpdateAsync()) changed++;
			}
			catch
			{
			}
		}
		Current = keep;
		return changed;
	}

	/// <summary>本次操作是否把「离线」掰成了「在线」（用户明确点刷新/补齐时允许）。</summary>
	public static bool OfflineSwitched;

	/// <summary>
	/// 刷新当前彩种（自动更新/手动刷新都走这里）：
	///   新澳门私 → 统一更新器 DrawUpdater（多源自动切换、12 秒超时、只增不减合并、
	///              写前备份、原子替换、失败静默 + 5 分钟退避，全程不弹窗）；
	///   其它彩种 → 各自的 FetchUrl / 仓库地址（原管线）。
	/// 永不抛异常；返回 true = 这次真的写进了新数据。
	/// </summary>
	public static async Task<bool> UpdateCurrentAsync(bool deep = false, int deepMaxPages = 40)
	{
		if (!DrawUpdater.Supports(Cur))
		{
			// deep=true（手动刷新 / 切彩种 / 回首页）：CC 类只补「当天」漏掉的期数 ——
			// 从第 1 页往后翻，一直翻到今天的第一期（遇到日期 < 今天 就停）；最多 40 页（一天最多 288 期，15 页够）；
			// 历史老数据用包里随附的完整记录，不反复抓旧日期；合并时按日期+期号去重。
			try { return await UpdateAsync(false, deep ? 3 : 1, deep ? Math.Max(1, deepMaxPages) : 1); }
			catch { return false; }
		}

		// 用户明确切到「离线」时不联网（和原来的语义一致），只提示一行
		if (!AppMode.Online)
		{
			LastDetail = "离线模式：不联网更新，使用本地缓存/包内数据（首页切到「在线」可更新）";
			LastFailText = "";
			return false;
		}

		DrawUpdateResult r = null;
		try { r = await DrawUpdater.RunAsync(LocalPath(Cur), null, false); }
		catch { r = null; }
		if (r == null)
		{
			LastDetail = "更新失败：更新器返回空";
			return false;
		}

		LastDetail = "统一更新器：" + r.Summary();
		if (r.Ok)
		{
			LastFailText = "";
			return r.Wrote;
		}
		// 失败只留一行文字（界面显示 DrawUpdater.StatusLine()），不弹框
		if (!r.Skipped)
		{
			LastFailText = "开奖数据更新失败（" + r.Reason + "），仍用本地数据。";
			LogEvent("[开奖更新失败] " + (Cur != null ? Cur.Name : ""), new List<string> { r.Reason });
		}
		return false;
	}

	/// <summary>
	/// 联网更新当前彩种；有新数据返回 true。
	/// forceOnline=true 时忽略离线模式（用户明确点了「刷新/抓取/补齐到最新」，那就是要联网）。
	/// </summary>
	public static async Task<bool> UpdateAsync(bool forceOnline = false, int ccMinPages = 1, int ccMaxPages = 1)
	{
		DrawType t = Cur;
		DrawData.LastError = "";
		LastTried.Clear();
		LastFailText = "";
		OfflineSwitched = false;
		// 每个源「为什么没成」的原因，失败时整段丢给界面
		List<string> notes = new List<string>();

		if (!AppMode.Online)
		{
			if (!forceOnline)
			{
				LastDetail = "离线模式：不联网更新，使用本地缓存/包内数据（在首页切到「在线」可更新）";
				LastFailText = "离线模式，没有联网刷新。";
				return false;
			}
			// 用户明确要拉数据 → 按在线处理并记住（不然下次自动更新还是被离线挡住）
			AppMode.Online = true;
			OfflineSwitched = true;
		}

		// 直连 → 直连(http) → 仓库 → 镜像，全部走同一个取数入口，失败原因逐条记下来
		Pulled got = await PullFirstAsync(t, notes, ccMinPages, ccMaxPages);
		if (got == null || string.IsNullOrEmpty(got.Text))
		{
			LastDetail = "更新失败：" + SourceFailHead(notes);
			LastFailText = BuildFailText(t, notes);
			LogEvent("[开奖更新失败] " + (t != null ? t.Name : ""), notes);
			return false;
		}

		string text = got.Text;
		string src = got.Kind + "（" + got.Bytes + " 字节 · " + got.Rows.Count + " 期）";
		Draw newestSrc = DrawStore.Latest(got.Rows);
		LastDetail = (OfflineSwitched ? "已切到在线模式 · " : "") + src
			+ " · 最新 " + (newestSrc != null ? newestSrc.Date + " 第" + DrawText.Period(newestSrc) + " 期" : "?");

		string old = "";
		try
		{
			string p = LocalPath(t);
			if (File.Exists(p)) old = await File.ReadAllTextAsync(p);
			old = CleanForType(t, old);
		}
		catch
		{
		}
		if (string.IsNullOrEmpty(old))
		{
			// 本地还没有缓存：拿包内自带当底稿，免得直连源的历史比包内短
			try
			{
				using Stream stream = await FileSystem.OpenAppPackageFileAsync(t.Asset);
				using StreamReader reader = new StreamReader(stream);
				old = await reader.ReadToEndAsync();
			}
			catch
			{
			}
		}
		// 合并而不是整份替换：直连源只带近十几年，直接覆盖会丢老历史
		text = DrawData.Merge(old, text);
		if (old == text)
		{
			LastDetail = "已是最新（" + LastDetail + "）";
			LastFailText = "";
			return false;
		}
		try
		{
			await File.WriteAllTextAsync(LocalPath(t), ToRecordFormat(text));
			DrawData.LastSource = t.Name;
			LastFailText = "";
			return true;
		}
		catch (Exception ex)
		{
			LastDetail = "写缓存失败：" + ex.Message;
			LastFailText = "写本地开奖记录失败：" + ex.Message + "\n文件：" + LocalPath(t) + "（已写入 XY\\崩溃日志.txt）";
			LogEvent("[开奖写盘失败] " + LocalPath(t), new List<string> { ex.GetType().Name + " " + ex.Message });
			return false;
		}
	}

	/// <summary>
	/// 把数据源原文转成 App 的记录格式。先用各彩种的正规转换（CSV/JSON）；
	/// 源站一旦改成「2026-12-07,{0341期} 28 01 … ★04」这种逍遥格式，正规转换会整份丢弃，
	/// 这里退回 DrawStore.Parse（Digits 提取数字，能吃 {0341期}/★04），避免「拿到了数据却用不上」。
	/// </summary>
	private static string Convert(DrawType t, string raw)
	{
		string text = null;
		try
		{
			text = t.IsKl8 ? DrawData.ConvertKl8(raw) : (t.IsCcPw ? DrawData.ConvertCcCpw(raw, t.IsBingo || t.IsCc6, t.IsSsc) : DrawData.ConvertXinAoMen(raw));
		}
		catch
		{
			text = null;
		}
		if (!string.IsNullOrEmpty(text)) return text;
		try
		{
			List<Draw> rows = DrawStore.Parse(raw.Replace('\t', ' '));
			if (rows.Count >= 100) return DrawStore.ToText(rows);
		}
		catch
		{
		}
		return null;
	}

	private static string FirstLine(string text)
	{
		try
		{
			foreach (string line0 in text.Replace("\r", "").Split('\n'))
			{
				string s = line0.Trim();
				if (s.Length == 0) continue;
				return s.Length > 40 ? s.Substring(0, 40) : s;
			}
		}
		catch
		{
		}
		return "";
	}

	/// <summary>失败说明（人话 + 具体地址 + 每条为什么没成），历史页顶部红字直接显示这一段。</summary>
	private static string BuildFailText(DrawType t, List<string> notes)
	{
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		sb.Append("刷新开奖数据失败（").Append(t != null ? t.Name : "?").Append("）：");
		if (notes == null || notes.Count == 0)
		{
			sb.Append("这个彩种没有配置数据源。");
		}
		else
		{
			// 一句结论，再逐条列原因：直连/镜像都试过了
			sb.Append(SourceFailHead(notes));
			for (int i = 0; i < notes.Count; i++) sb.Append("\n").Append(notes[i]);
			sb.Append("\n已试地址：");
			for (int i = 0; i < LastTried.Count; i++)
			{
				if (i > 0) sb.Append(" ；");
				sb.Append(LastTried[i]);
			}
		}
		sb.Append("\n明细已写入 XY\\崩溃日志.txt");
		return sb.ToString();
	}

	/// <summary>一句话结论：到底是「连不上」还是「连上了但解析不出来」。</summary>
	private static string SourceFailHead(List<string> notes)
	{
		if (!LastPullGotBytes) return "源站不可达，已试：直连/镜像，均失败";
		return "源站能连上，但拿到内容解析不出开奖记录";
	}

	/// <summary>
	/// 往 XY\崩溃日志.txt 追加一条（抓取/补齐的成功和失败都记）。
	/// 同样内容 10 分钟内只记一次，避免每分钟自动刷新把日志刷爆。
	/// </summary>
	private static void LogEvent(string title, List<string> lines)
	{
		try
		{
			string first = (lines != null && lines.Count > 0) ? lines[0] : "";
			string key = title + "|" + first;
			DateTime now = DateTime.Now;
			if (key == _lastLogKey && (now - _lastLogAt).TotalMinutes < 10) return;
			_lastLogKey = key;
			_lastLogAt = now;

			XyDirs.Ensure();
			string path = XyDirs.Cfg("崩溃日志.txt");
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			sb.Append(now.ToString("yyyy-MM-dd HH:mm:ss")).Append("  ").Append(title).Append("\r\n");
			if (lines != null)
			{
				foreach (string n in lines) sb.Append("    ").Append(n).Append("\r\n");
			}
			sb.Append("    已试地址：").Append(LastTried.Count == 0 ? "（无）" : string.Join(" ; ", LastTried.ToArray())).Append("\r\n\r\n");
			File.AppendAllText(path, sb.ToString());
		}
		catch
		{
		}
	}

	// ---------- 取数管线：直连 → 直连(http) → 仓库 → 国内镜像 ----------

	/// <summary>一个候选地址。</summary>
	private sealed class Candidate
	{
		public string Url = "";
		public string Kind = "";        // 直连 / 直连(http) / 仓库 / 镜像
		public bool Latin1;             // 网站原始文件是 GBK，按字节取再逐字节解码
		public bool NeedConvert;        // 原始 CSV / JSON 需要转换成记录格式
		public int TimeoutMs = 15000;   // 单个地址最多等这么久，否则手机上一个卡死整页转圈
	}

	/// <summary>拉回来并解析好的一份记录。</summary>
	private sealed class Pulled
	{
		public List<Draw> Rows = new List<Draw>();
		public string Text = "";
		public string Url = "";
		public string Kind = "";
		public int Bytes;
	}

	/// <summary>本次取数是否有任何一个地址真的返回了内容（区分「连不上」和「连上了解析不出」）。</summary>
	private static bool LastPullGotBytes;

	/// <summary>取数过程中的进度文字（界面可显示「正在试 镜像（3/5）…」）。</summary>
	public static string PullProgress = "";
	public static Action<string> PullProgressSink;

	/// <summary>候选地址：直连 https → 直连 http → 仓库 → 国内镜像（多个口子）。</summary>
	private static List<Candidate> BuildCandidates(DrawType t)
	{
		List<Candidate> list = new List<Candidate>();
		if (t == null) return list;
		if (!string.IsNullOrEmpty(t.FetchUrl))
		{
			bool json = t.IsKl8 || t.IsCcPw;
			list.Add(new Candidate { Url = t.FetchUrl, Kind = "直连", Latin1 = !json, NeedConvert = true, TimeoutMs = 20000 });
			// 同一份数据再走 http 试一次：iOS 的 ATS 只约束 NSURLSession，SocketsHttpHandler 走裸 socket
			if (t.FetchUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
			{
				list.Add(new Candidate { Url = "http://" + t.FetchUrl.Substring(8), Kind = "直连(http)", Latin1 = !json, NeedConvert = true, TimeoutMs = 15000 });
			}
		}
		if (!string.IsNullOrEmpty(t.Remote))
		{
			list.Add(new Candidate { Url = t.Remote, Kind = "仓库", Latin1 = false, NeedConvert = false, TimeoutMs = 15000 });
			foreach (string m in MirrorsOf(t.Remote))
			{
				list.Add(new Candidate { Url = m, Kind = "镜像", Latin1 = false, NeedConvert = false, TimeoutMs = 15000 });
			}
		}
		return list;
	}

	/// <summary>
	/// 国内加速镜像（手机直连 GitHub 常被墙，多给几个口子，每个都会试）。
	/// 实测可用：jsDelivr（cdn/fastly 都能取到仓库文件）、ghfast.top；
	/// ghproxy.net 现在返回 502、ghproxy.cc / raw.gitmirror.com 已解析不到，所以不再用它们。
	/// </summary>
	private static string[] MirrorsOf(string url)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(url)) return list.ToArray();
		const string raw = "https://raw.githubusercontent.com/";
		if (url.StartsWith(raw, StringComparison.OrdinalIgnoreCase))
		{
			string[] seg = url.Substring(raw.Length).Split('/');
			if (seg.Length >= 4)
			{
				string path = string.Join("/", seg, 3, seg.Length - 3);
				string gh = seg[0] + "/" + seg[1] + "@" + seg[2] + "/" + path;
				list.Add("https://cdn.jsdelivr.net/gh/" + gh);
				list.Add("https://fastly.jsdelivr.net/gh/" + gh);
			}
		}
		list.Add("https://ghfast.top/" + url);
		return list.ToArray();
	}

	/// <summary>取一个地址，最多等 timeoutMs（超时就算这个地址失败，继续下一个）。</summary>
	private static async Task<string> FetchRawAsync(string url, bool latin1, int timeoutMs)
	{
		try
		{
			Task<string> job = latin1 ? DrawData.TryGetLatin1Async(url) : DrawData.TryGetAsync(url);
			Task done = await Task.WhenAny(job, Task.Delay(timeoutMs));
			if (done != job)
			{
				DrawData.LastError = "超过 " + (timeoutMs / 1000) + " 秒没响应（网络被墙/源站卡住）";
				return null;
			}
			return await job;
		}
		catch (Exception ex)
		{
			DrawData.LastError = ex.GetType().Name + " " + ex.Message;
			return null;
		}
	}

	/// <summary>
	/// CC 类按页抓：只补「当天」——从第 1 页往后翻，翻到今天的第一期（遇到日期早于今天）就停，最多 maxPages 页。
	/// 返回合并去重后的文本；历史旧日期由包里/本地已有记录保留，不重复抓。
	/// </summary>
	private static async Task<string> FetchCcPagesAsync(DrawType t, Candidate c, int minPages, int maxPages)
	{
		if (maxPages < 1) maxPages = 1;
		string today = DateTime.Now.ToString("yyyy-MM-dd");
		StringBuilder all = new StringBuilder();
		for (int pg = 1; pg <= maxPages; pg++)
		{
			string url = Regex.Replace(c.Url, @"([?&]page=)\d+", "${1}" + pg, RegexOptions.IgnoreCase);
			string rawPage = await FetchRawAsync(url, c.Latin1, c.TimeoutMs);
			if (string.IsNullOrEmpty(rawPage)) { if (pg == 1) return ""; break; }
			string txt = Convert(t, rawPage);
			if (string.IsNullOrEmpty(txt)) { if (pg == 1) return ""; break; }
			List<Draw> pageRows = DrawStore.Parse(txt);
			if (pageRows.Count == 0) break;
			all.Append(txt);
			bool passedToday = false;
			foreach (Draw d in pageRows) if (d != null && !string.IsNullOrEmpty(d.Date) && string.CompareOrdinal(d.Date, today) < 0) { passedToday = true; break; }
			if (passedToday) break;                 // 已经翻到昨天 → 今天所有期都拿到了
			if (pageRows.Count < 20) break;         // 源站没有更多了
		}
		if (all.Length == 0) return "";
		return DrawData.Merge("", all.ToString());   // 去重 + 按日期/期号排序
	}

	/// <summary>按候选顺序挨个试，第一个拿到可用记录的返回；全失败返回 null，原因写进 notes。</summary>
	private static async Task<Pulled> PullFirstAsync(DrawType t, List<string> notes, int ccMinPages = 1, int ccMaxPages = 1)
	{
		LastPullGotBytes = false;
		List<Candidate> cands = BuildCandidates(t);
		for (int i = 0; i < cands.Count; i++)
		{
			Candidate c = cands[i];
			DrawData.LastError = "";
			LastTried.Add(c.Kind + " " + c.Url);
			PullProgress = "正在试 " + c.Kind + "（" + (i + 1) + "/" + cands.Count + "）…";
			if (PullProgressSink != null) { try { PullProgressSink(PullProgress); } catch { } }

			string raw = null;
			string text = null;
			// 手动刷新 / 启动补历史：CC 类（澳5分、宾果、CC六合）至少抓 3 页（60 期），并往后翻到和本地最新重叠，
			// 这样没玩的时候漏掉的期数也会补回来；合并时按日期+期号去重，不会重复。
			if (t != null && t.IsCcPw && c.NeedConvert && ccMaxPages > 1 && !string.IsNullOrEmpty(c.Url) && c.Url.IndexOf("page=", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				try
				{
					string combined = await FetchCcPagesAsync(t, c, ccMinPages, ccMaxPages);
					if (!string.IsNullOrEmpty(combined)) { raw = combined; text = combined; }
				}
				catch { }
			}
			if (string.IsNullOrEmpty(raw))
			{
				raw = await FetchRawAsync(c.Url, c.Latin1, c.TimeoutMs);
				if (string.IsNullOrEmpty(raw))
				{
					notes.Add(c.Kind + " " + c.Url + " → " + (string.IsNullOrEmpty(DrawData.LastError) ? "没有返回内容" : DrawData.LastError));
					continue;
				}
				text = c.NeedConvert ? Convert(t, raw) : raw;
			}
			LastPullGotBytes = true;
			List<Draw> rows = string.IsNullOrEmpty(text) ? new List<Draw>() : DrawStore.Parse(text);
			if (rows.Count == 0) rows = DrawStore.Parse(raw);      // 兜底：Digits 解析器能吃 {0341期}/★04
			if (rows.Count == 0)
			{
				notes.Add(c.Kind + " " + c.Url + " → 拿到 " + raw.Length + " 字节，但解析不出开奖记录（源站格式变了？首行：" + FirstLine(raw) + "）");
				continue;
			}
			Pulled p = new Pulled();
			p.Rows = rows;
			p.Text = DrawStore.ToText(rows);
			p.Url = c.Url;
			p.Kind = c.Kind;
			p.Bytes = raw.Length;
			LastFetchSource = c.Url;
			PullProgress = "取数成功：" + c.Kind + " · " + rows.Count + " 期";
			if (PullProgressSink != null) { try { PullProgressSink(PullProgress); } catch { } }
			return p;
		}
		return null;
	}

	// ---------- 按需抓单期 / 补齐到最新 ----------

	/// <summary>抓取、补齐的结果。</summary>
	public sealed class FetchResult
	{
		public bool Ok;
		public Draw Draw;
		/// <summary>成功 = 抓到哪一期、号码是什么；失败 = 原因（网络 / 源站没有这一期 / 解析失败），含尝试过的地址。</summary>
		public string Message = "";
	}

	/// <summary>最近一次抓取用的是哪个地址（界面/日志排查用）。</summary>
	public static string LastFetchSource = "";

	/// <summary>
	/// 「补齐到最新」：一次把源站整份记录拉回来，从本地最新那期往后逐期写进开奖库。
	/// progress 每写一期回调一次（界面显示「已补到第 N 期」）；绝不伪造没抓到的期次。
	/// </summary>
	public static async Task<FetchResult> FillToLatestAsync(Action<string> progress)
	{
		FetchResult r = new FetchResult();
		DrawType t = Cur;
		LastTried.Clear();
		LastFailText = "";
		LastFetchSource = "";
		OfflineSwitched = false;
		PullProgressSink = progress;
		List<string> notes = new List<string>();

		try
		{
			if (!AppMode.Online)
			{
				AppMode.Online = true;      // 用户明确点了「补齐到最新」→ 按在线处理并记住
				OfflineSwitched = true;
			}

			Pulled got = null;
			try
			{
				got = await PullFirstAsync(t, notes);
			}
			catch (Exception ex)
			{
				notes.Add("拉取异常：" + ex.GetType().Name + " " + ex.Message);
			}
			if (got == null || got.Rows == null || got.Rows.Count == 0)
			{
				r.Message = BuildFailText(t, notes);
				LastFailText = r.Message;
				LogEvent("[开奖补齐失败] " + (t != null ? t.Name : ""), notes);
				return r;
			}

			await DrawStore.LoadAsync(true);
			Draw localLast = DrawStore.Latest(DrawStore.Rows);
			int off = t != null ? t.PeriodOffset : 0;

			// 源站里比本地新的那些期，按日期升序逐期写
			List<Draw> newer = new List<Draw>();
			foreach (Draw d in got.Rows)
			{
				if (d == null || string.IsNullOrEmpty(d.Date)) continue;
				if (localLast != null && CompareRow(d, localLast) <= 0) continue;
				newer.Add(d);
			}
			newer.Sort(CompareRow);

			if (newer.Count == 0)
			{
				r.Ok = true;
				r.Message = "本地开奖库已经是最新（第 " + (localLast != null ? localLast.Period + off : 0) + " 期），来源：" + got.Kind;
				LastFailText = "";
				LogEvent("[开奖补齐] 已是最新", new List<string> { r.Message, "来源：" + got.Url });
				return r;
			}

			if (progress != null)
			{
				try { progress("源站最新第 " + (newer[newer.Count - 1].Period + off) + " 期，开始逐期写入（共 " + newer.Count + " 期）…"); } catch { }
			}

			int done = 0;
			int bad = 0;
			foreach (Draw d in newer)
			{
				bool saved = false;
				try { saved = await DrawStore.SaveDrawAsync(d); } catch { saved = false; }
				if (saved) done++; else bad++;
				if (progress != null)
				{
					try { progress("已补到第 " + (d.Period + off) + " 期（" + (done + bad) + "/" + newer.Count + "）"); } catch { }
				}
			}

			await DrawStore.LoadAsync(true);
			Draw now = DrawStore.Latest(DrawStore.Rows);
			int nowPeriod = now != null ? now.Period + off : 0;
			r.Ok = done > 0;
			r.Message = (r.Ok ? "已补到第 " + nowPeriod + " 期" : "补齐失败：一期都没写进开奖库")
				+ "（本次新增 " + done + " 期" + (bad > 0 ? "，" + bad + " 期写盘失败" : "") + "，来源：" + got.Kind + "）"
				+ (OfflineSwitched ? "　·　已从离线切到在线" : "");
			List<string> log = new List<string>();
			log.Add("来源：" + got.Url);
			log.Add("本地原最新：" + (localLast != null ? localLast.Date + " 第" + (localLast.Period + off) + "期" : "无"));
			log.Add("本次新增 " + done + " 期，写盘失败 " + bad + " 期，现在补到第 " + nowPeriod + " 期");
			LogEvent("[开奖补齐" + (r.Ok ? "" : "失败") + "] " + (t != null ? t.Name : ""), log);
			LastFailText = r.Ok ? "" : r.Message;
			return r;
		}
		finally
		{
			PullProgressSink = null;
		}
	}

	/// <summary>
	/// 按（年份, 期号）去开奖源抓那一期：源站没有「单期查询」接口，只能把整份记录拉回来再筛。
	/// 年份必须一起比，否则会抓到往年同号的 342 期。抓到就写盘，抓不到如实报，绝不伪造数据。
	/// </summary>
	public static async Task<FetchResult> FetchPeriodAsync(int period, int year, bool forceOnline = false)
	{
		FetchResult r = new FetchResult();
		DrawType t = Cur;
		LastTried.Clear();
		LastFailText = "";
		LastFetchSource = "";
		OfflineSwitched = false;

		if (period <= 0 || period > 999)
		{
			r.Message = "期号填得不对，填 1~999 的数字，比如 342。";
			LastFailText = r.Message;
			return r;
		}
		if (!AppMode.Online)
		{
			if (!forceOnline)
			{
				r.Message = "现在是离线模式，抓不了。点「补齐到最新」会自动切回在线。";
				LastFailText = r.Message;
				LogEvent("[开奖抓取未执行] 离线模式", new List<string> { r.Message });
				return r;
			}
			AppMode.Online = true;
			OfflineSwitched = true;
		}

		List<string> notes = new List<string>();
		Pulled got = null;
		try
		{
			got = await PullFirstAsync(t, notes);
		}
		catch (Exception ex)
		{
			notes.Add("拉取异常：" + ex.GetType().Name + " " + ex.Message);
		}

		if (got == null || got.Rows == null || got.Rows.Count == 0)
		{
			r.Message = BuildFailText(t, notes);
			LastFailText = r.Message;
			LogEvent("[开奖抓取失败] " + (t != null ? t.Name : "") + " 第" + period + "期", notes);
			return r;
		}

		int off = t != null ? t.PeriodOffset : 0;
		Draw hit = null;
		foreach (Draw d in got.Rows)
		{
			if (d == null) continue;
			if (DrawYearOf(d) != year) continue;          // 年份必须对，否则会拿到去年同号的期
			if (d.Period + off != period) continue;
			hit = d;
			break;
		}

		Draw newest = DrawStore.Latest(got.Rows);
		if (hit == null)
		{
			// 源站自己都没有这一期 —— 如实说，绝不编一条填进去
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			sb.Append("源站没有 ").Append(year).Append(" 年第 ").Append(period).Append(" 期（解析出 ").Append(got.Rows.Count).Append(" 期记录");
			if (newest != null)
				sb.Append("，最新是 ").Append(newest.Date).Append(" 第 ").Append(newest.Period + off).Append(" 期");
			sb.Append("）。");
			sb.Append("\n来源：").Append(string.IsNullOrEmpty(got.Url) ? "?" : got.Url);
			sb.Append("\n等源站出了这一期再点「补齐到最新」；明细已写入 XY\\崩溃日志.txt");
			r.Message = sb.ToString();
			LastFailText = r.Message;
			LogEvent("[开奖抓取失败] 源站没有该期",
				new List<string> { "要抓：" + year + " 年第" + period + "期", "源站最新：" + (newest != null ? newest.Date + " 第" + (newest.Period + off) : "?") + "，共 " + got.Rows.Count + " 期", "来源：" + got.Url });
			return r;
		}

		bool saved = await DrawStore.SaveDrawAsync(hit);
		r.Ok = true;
		r.Draw = hit;
		r.Message = "已抓到 " + DrawYearOf(hit) + " 年第 " + (hit.Period + off) + " 期（" + hit.Date + "）："
			+ BallText(hit)
			+ (saved ? "　已写入开奖库" : "　（写入开奖库失败，重启后可能丢）")
			+ (OfflineSwitched ? "　·　已从离线切到在线" : "");
		LogEvent("[开奖抓取成功] " + (t != null ? t.Name : ""), new List<string> { r.Message, "来源：" + got.Url, "写入：" + (saved ? "成功" : "失败") });
		if (!saved) LastFailText = "抓到了第 " + (hit.Period + off) + " 期，但写本地开奖记录失败（XY\\开奖数据 目录不可写？）";
		return r;
	}

	/// <summary>比较两期的先后：先比开奖日期，再比期号。</summary>
	private static int CompareRow(Draw a, Draw b)
	{
		int c = string.CompareOrdinal(a.Date ?? "", b.Date ?? "");
		if (c != 0) return c;
		return a.Period.CompareTo(b.Period);
	}

	/// <summary>把 7 个号码排成「01 02 03 04 05 06 + 07」，历史页确认用。</summary>
	private static string BallText(Draw d)
	{
		try
		{
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			int n = d.BallCount > 0 && d.BallCount <= d.Balls.Length ? d.BallCount : 7;
			for (int i = 0; i < n; i++)
			{
				if (n == 7 && i == 6) sb.Append(" + ");
				else if (i > 0) sb.Append(' ');
				sb.Append(d.Balls[i].ToString("00"));
			}
			return sb.ToString();
		}
		catch
		{
			return "";
		}
	}

	private static int DrawYearOf(Draw d)
	{
		int y = 0;
		try
		{
			if (d != null && !string.IsNullOrEmpty(d.Date) && d.Date.Length >= 4) int.TryParse(d.Date.Substring(0, 4), out y);
		}
		catch
		{
		}
		if (y < 1900 || y > 3000) y = DateTime.Now.Year;
		return y;
	}
}
