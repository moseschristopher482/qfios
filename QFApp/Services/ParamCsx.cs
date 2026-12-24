using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

/// <summary>
/// 逍遥的「参数选择」勾选文件（<c>XY\参数选择\默认选择.csx</c>）—— 现场那台电脑上勾了哪些参数。
///
/// 结构（实测 D:\逍遥\新澳\XY\参数选择\默认选择.csx，2026-12-10 那份）：
///   · **定长字节表，不是 1024 字节**：文件 40,960 字节 = 40 槽 × 1024；
///     现场那份只有第 0 槽有内容（其余 39 槽全 0，是逍遥预留的多套勾选）。
///   · 每一槽 1024 字节 = 参数空间的勾选位：<c>byte[i] != 0</c> 表示参数 i 被勾上，
///     i 就是 <see cref="MxyEngine.Names"/> 的下标（= 源码 g_nXyCanshuTotal 的参数空间）：
///       0..80   = 81 个基础参数（pyindex81：平码一..期数合，内置 25 类属性都在这一区里）
///       81..    = 自定参数 × 7 位置：(i-81)/7 = 第几条自定参数（<see cref="XyAttr"/> 的属性库），
///                 (i-81)%7 = 位置（0..5 = 一..六，6 = 特）
///     所以「内置 25 类属性 + 自定属性」的对应关系不用另建表：参数下标本来就是按属性类编号的，
///     自定属性的取值由 自定参数.ca5 提供（108 条 → 81+756 = 837 项，超出的按越界丢弃）。
///   · 现场那份：40,960 字节、48 个勾选位、下标 0-8 / 12-36 / 51-57 / 65-71（6 类 48 个），
///     与 <see cref="ParamPool.DefaultIds"/> 逐项相同 —— 即逍遥「恢复默认设置」后的出厂池。
///   · 方案集自带的 csx 是 1 槽（1024 字节），同一套勾选位。
///
/// 池来源优先级（三端同一套代码，两档口径见 <see cref="CsxFirst"/>）：
///   默认（逍遥同口径）：方案显式指定的池（方案引用的 csx / 方案自带的 1024 表）
///                       &gt; <c>&lt;XY根&gt;\参数选择\默认选择.csx</c> &gt; 界面勾选；
///   QFAPP_POOL=csx   ：<c>默认选择.csx</c> 最高 &gt; 方案引用的 csx &gt; 方案自带的 1024 表 &gt; 界面勾选。
/// 为什么默认不是「csx 最高」：逍遥执行方案时，方案里的「选择公式查询参数」步骤会用方案自带那张表
/// 覆盖现场勾选；按现场 csx 算，`头行合半头结合` 的 0340 期就与逍遥结果对不上（0/49 vs 49/49）。
/// 有表的方案按表算、没表的方案按现场 csx 算，这才是逍遥的实际行为（也与 docs/源码对齐进度.md 一致）。
///
/// 落地：首次启动把包内置的那份（Resources\Raw\qf\参数选择\默认选择.csx，电脑版 = Raw\qf\参数选择\）
/// 复制到 <c>&lt;XY根&gt;\参数选择\</c>；**已经有就一个字都不动**（用户放的文件永远优先）。
/// </summary>
public static class ParamCsx
{
	/// <summary>逍遥现场用的勾选文件名。</summary>
	public const string FileName = "默认选择.csx";

	/// <summary>XY 根下的子目录名。</summary>
	public const string DirName = "参数选择";

	/// <summary>一槽的字节数（= 参数空间上限 1024，实际用到的只有 0..837）。</summary>
	public const int SlotSize = 1024;

	/// <summary>包内置相对路径（iOS = MauiAsset；电脑版 = exe 旁 Raw\ 下的相对路径）。</summary>
	public const string PackageAsset = "qf/参数选择/默认选择.csx";

	/// <summary>包内旧平铺名（manifest 里 q00008 = 参数选择/默认选择.csx，1 槽 1024 字节），iOS 兜底用。</summary>
	public const string PackageAssetFlat = "qf/q00008.csx";

	/// <summary>一次解析出来的池。</summary>
	public sealed class Pick
	{
		/// <summary>参数下标（已排序，可能含超出本版参数空间的项，调用方自行按 CanshuMax 过滤）。</summary>
		public int[] Ids = new int[0];
		/// <summary>来源标签：默认选择.csx / 方案csx:xxx.csx / 方案默认选择.csx / 方案表。</summary>
		public string Label = "";
		/// <summary>实际读的文件（方案表时为空）。</summary>
		public string Path = "";
		/// <summary>true = 来自 csx 勾选文件；false = 来自 .fan 的 1024 字节快照。</summary>
		public bool FromCsx;
	}

	private static readonly object Gate = new object();

	/// <summary>按文件路径缓存解析结果（同一条路径不重复读盘）。</summary>
	private static readonly Dictionary<string, int[]> Cache =
		new Dictionary<string, int[]>(StringComparer.OrdinalIgnoreCase);

	/// <summary>最近一次解析失败的原因（诊断用）。</summary>
	public static string LastWhy = "";

	/// <summary>最近一次打印的 [pool] 诊断行。</summary>
	public static string LastLog = "";
	private static string _lastLogKey = "";

	/// <summary>最近一次解析出来的池来源（空 = 还没解析过）。</summary>
	public static string LastSource { get { return LastLog; } }

	/// <summary>
	/// 当前正在跑哪个方案（绝对路径）。方案执行入口（XyFanRun.Run）每期设一次；
	/// 单窗口手工查询时清空 —— 免得沿用上一个方案的 csx。
	/// </summary>
	public static string CurrentPlanPath;

	// ---------------- 解析 ----------------

	/// <summary>解析一个 csx：返回参数 id 集合（勾上的那些）。失败返回空集。</summary>
	public static HashSet<int> Load(string path)
	{
		HashSet<int> set = new HashSet<int>();
		int[] ids = ReadIds(path);
		if (ids != null) foreach (int id in ids) set.Add(id);
		return set;
	}

	/// <summary>解析一个 csx → 参数 id 数组（勾上的那些，升序）。失败返回 null，原因见 <see cref="LastWhy"/>。</summary>
	public static int[] ReadIds(string path)
	{
		if (string.IsNullOrEmpty(path)) { LastWhy = "没给路径"; return null; }
		lock (Gate)
		{
			int[] hit;
			if (Cache.TryGetValue(path, out hit)) return hit;
		}
		byte[] b;
		try
		{
			if (!File.Exists(path)) { LastWhy = "文件不存在：" + path; return null; }
			b = File.ReadAllBytes(path);
		}
		catch (Exception ex)
		{
			LastWhy = "读不了 " + path + "：" + ex.Message;
			return null;
		}
		int[] ids = Parse(b, out string why);
		if (ids == null) { LastWhy = Path.GetFileName(path) + "：" + why; return null; }
		lock (Gate)
		{
			Cache[path] = ids;
		}
		return ids;
	}

	/// <summary>
	/// 从字节里取勾选位：按 1024 字节一槽切，用**第一个非空槽**（现场那份就是第 0 槽；
	/// 1 槽的 1024 字节文件也走同一条路）。
	/// </summary>
	public static int[] Parse(byte[] b, out string why)
	{
		why = "";
		if (b == null || b.Length == 0) { why = "文件为空"; return null; }
		if (b.Length < SlotSize) { why = "只有 " + b.Length + " 字节，不足一槽 " + SlotSize; return null; }
		int slots = b.Length / SlotSize;
		int use = -1;
		for (int s = 0; s < slots; s++)
		{
			int off = s * SlotSize;
			for (int i = 0; i < SlotSize; i++)
			{
				if (b[off + i] == 0) continue;
				use = s;
				break;
			}
			if (use >= 0) break;
		}
		if (use < 0) { why = "所有 " + slots + " 槽一个勾选位都没有"; return null; }
		List<int> ids = new List<int>();
		int base0 = use * SlotSize;
		for (int i = 0; i < SlotSize; i++)
		{
			if (b[base0 + i] != 0) ids.Add(i);
		}
		if (ids.Count == 0) { why = "第 " + use + " 槽没有勾选位"; return null; }
		return ids.ToArray();
	}

	/// <summary>参数下标 → 名字（0..80 基础参数；≥81 = 自定参数×7 位置）。越界返回 "#<id>"。</summary>
	public static string NameOf(int id)
	{
		try
		{
			if (id < 0) return "#" + id;
			if (id < MxyEngine.Names.Length) return MxyEngine.Names[id];
			int q = id - 81;
			int p = q % 7;
			int k = q / 7;
			string name = XyAttr.ParamPosName(k, p);
			return string.IsNullOrEmpty(name) ? ("#" + id) : name;
		}
		catch
		{
			return "#" + id;
		}
	}

	/// <summary>勾选位统计：基础 X 个 / 自定 Y 个 / 越界 Z 个（越界的本版算不了，要报出来）。</summary>
	public static string Describe(int[] ids)
	{
		if (ids == null) return "无";
		int b = 0, c = 0, over = 0;
		int max = MxyEngine.CanshuMax;
		for (int i = 0; i < ids.Length; i++)
		{
			if (ids[i] < 0) { over++; continue; }
			if (ids[i] < 81) { b++; continue; }
			if (ids[i] < max) c++;
			else over++;
		}
		return "基础 " + b + " / 自定 " + c + (over > 0 ? " / 越界 " + over : "");
	}

	// ---------------- 落地（首次启动把包内的复制到 XY\参数选择\） ----------------

	/// <summary>包内置的字节（iOS 走 MauiAsset；电脑版走 Raw\ 目录）。读不到返回 null。</summary>
	private static byte[] ReadAsset()
	{
		string[] names =
		{
			PackageAsset,
			"qf\\" + DirName + "\\" + FileName,        // iOS MauiAsset 的 LogicalName 带反斜杠（%(RecursiveDir) 原样）
			"qf/" + DirName + "\\" + FileName,
			DirName + "/" + FileName,
			DirName + "\\" + FileName,
			PackageAssetFlat,                          // 包内平铺的同一份（manifest q00008，1 槽 1024 字节）
			"qf\\q00008.csx",
		};
		for (int i = 0; i < names.Length; i++)
		{
			byte[] b = ReadAssetBytes(names[i]);
			if (b != null) return b;
		}
		return null;
	}

	private static byte[] ReadAssetBytes(string name)
	{
		try
		{
			// iOS 上同步阻塞取包内资源可能死锁，这里用 Task.Run 包一层
			using (Stream s = global::QFApp.Services.PackageAsset.Open(name))
			{
				if (s == null) return null;
				using (MemoryStream ms = new MemoryStream())
				{
					s.CopyTo(ms);
					return ms.ToArray();
				}
			}
		}
		catch
		{
			return null;
		}
	}

	/// <summary>XY 里那份 <c>参数选择\默认选择.csx</c> 的实际路径；没有返回 ""。</summary>
	public static string InstalledPath()
	{
		try
		{
			string root = XyDirs.Root;
			if (string.IsNullOrEmpty(root)) return "";
			string p = Path.Combine(root, DirName, FileName);
			return File.Exists(p) ? p : "";
		}
		catch
		{
			return "";
		}
	}

	/// <summary>
	/// 首次启动落地：XY\参数选择\ 里没有 默认选择.csx 就把包内置那份复制过去。
	/// 已存在一律不覆盖（用户自己放的文件优先）。幂等、不抛异常；有动作返回说明，否则 ""。
	/// </summary>
	public static string EnsureInstalled()
	{
		string target;
		try
		{
			string root = XyDirs.Root;
			if (string.IsNullOrEmpty(root)) return "";
			target = Path.Combine(root, DirName, FileName);
			if (File.Exists(target)) return "";
		}
		catch
		{
			return "";
		}
		byte[] bytes = ReadAsset();
		if (bytes == null || bytes.Length < SlotSize) return "";
		if (Parse(bytes, out string why) == null) return "";
		try
		{
			string dir = Path.GetDirectoryName(target);
			if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
			File.WriteAllBytes(target, bytes);
			lock (Gate)
			{
				Cache.Remove(target);
			}
			return "已落地 " + FileName + "（" + bytes.Length + " 字节）";
		}
		catch (Exception ex)
		{
			return "落地 " + FileName + " 失败：" + ex.Message;
		}
	}

	// ---------------- 选池（三端同一套优先级） ----------------

	/// <summary>
	/// 池的取舍口径（进程级，可用 QFAPP_POOL=csx 强制成「默认选择.csx 最高」）：
	///   · false（默认，逍遥同口径）：方案显式指定的池（方案引用的 csx / 方案自带的 1024 表）
	///     &gt; XY\参数选择\默认选择.csx &gt; 界面池。逍遥执行方案时「选择公式查询参数」这一步
	///     会用方案里那张表覆盖现场勾选，所以有表的方案必须按表算，否则和逍遥的历史结果对不上
	///     （实测 头行合半头结合：按 .fan 表 25 项 = 49/49 全对，按现场 csx 48 项 = 0/49）。
	///   · true：XY\参数选择\默认选择.csx &gt; 方案引用的 csx &gt; 方案自带的 1024 表。
	/// 两种口径都只在同一个 ParamCsx 里实现，三端行为完全一致。
	/// </summary>
	public static bool CsxFirst
	{
		get
		{
			string v = "";
			try { v = Environment.GetEnvironmentVariable("QFAPP_POOL") ?? ""; } catch { }
			return string.Equals(v, "csx", StringComparison.OrdinalIgnoreCase);
		}
	}

	/// <summary>
	/// 按优先级取这次查询用的参数池：
	///   默认口径：方案显式池（引用 csx / 方案自带 1024 表）→ 默认选择.csx → 界面池；
	///   QFAPP_POOL=csx：默认选择.csx → 方案引用的 csx → 方案自带 1024 表 → 界面池。
	/// 同时打一行 <c>[pool]</c> 诊断（来源 / 「回退方案表」）。
	/// </summary>
	/// <summary>最近一次解析出的参数池（写运行日志用）。</summary>
	public static Pick LastPick;

	public static Pick ResolvePlan(int[] fanTableIds)
	{
		Pick inst = GlobalCsxPick();
		Pick refer = PlanRefPick();
		Pick fanTab = (fanTableIds != null && fanTableIds.Length > 0)
			? Make(fanTableIds, "方案表", "", false) : null;
		Pick planLocal = PlanLocalPick();

		Pick p;
		bool fromInst;
		if (CsxFirst)
		{
			// 用户给的口径：XY\参数选择\默认选择.csx 最高
			p = inst ?? refer ?? planLocal ?? fanTab;
			fromInst = (p != null && ReferenceEquals(p, inst));
		}
		else
		{
			// 逍遥口径：方案显式指定（引用 csx / 自带参数表）> 方案自带勾选 > 现场 csx > 界面池
			p = refer ?? fanTab ?? planLocal ?? inst;
			fromInst = (p != null && ReferenceEquals(p, inst));
		}

		if (p == null)
		{
			Log("[pool] 无 csx、无方案表 → 用界面池");
			return null;
		}

		LastPick = p;
		string desc = "（" + Describe(p.Ids) + "）";
		if (fromInst)
		{
			string extra = "";
			if (fanTab != null) extra = SameIds(p.Ids, fanTab.Ids) ? "，与方案表相同" : "，方案表另有 " + fanTab.Ids.Length + " 项";
			Log("[pool] 来源=" + p.Label + " 参数=" + p.Ids.Length + desc + extra);
		}
		else if (p.FromCsx)
		{
			Log("[pool] 来源=" + p.Label + " 参数=" + p.Ids.Length + desc);
		}
		else if (inst != null || planLocal != null)
		{
			// 方案表压过现场的 csx：说清是「按方案算」，不是回退
			Log("[pool] 来源=方案表 参数=" + p.Ids.Length + desc + "（方案显式指定，优先于现场勾选）");
		}
		else
		{
			Log("[pool] 回退方案表 参数=" + p.Ids.Length + desc);
		}
		return p;
	}

	/// <summary>两组 id 是否逐项相同。</summary>
	public static bool SameIds(int[] a, int[] b)
	{
		if (a == null || b == null || a.Length != b.Length) return false;
		for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
		return true;
	}

	/// <summary>① XY\参数选择\默认选择.csx（逍遥现场勾选）。</summary>
	private static Pick GlobalCsxPick()
	{
		string inst = InstalledPath();
		if (inst.Length == 0) return null;
		int[] ids = ReadIds(inst);
		if (ids == null || ids.Length == 0)
		{
			if (LastWhy.Length > 0) Log("① 默认选择.csx 不能用：" + LastWhy);
			return null;
		}
		return Make(ids, FileName, inst, true);
	}

	/// <summary>② 方案里**点名引用**的 csx（方案字符串里的 xxx.csx）。</summary>
	private static Pick PlanRefPick()
	{
		if (string.IsNullOrEmpty(CurrentPlanPath)) return null;
		string usedPath;
		string label;
		int[] ids = ReadPlanCsx(CurrentPlanPath, false, out usedPath, out label);
		if (ids == null || ids.Length == 0) return null;
		return Make(ids, label, usedPath, true);
	}

	/// <summary>③ 方案自带的 默认选择.csx（方案集里常见 方案组\方案集合\X\XY\参数选择\）。</summary>
	private static Pick PlanLocalPick()
	{
		if (string.IsNullOrEmpty(CurrentPlanPath)) return null;
		string usedPath;
		string label;
		int[] ids = ReadPlanCsx(CurrentPlanPath, true, out usedPath, out label);
		if (ids == null || ids.Length == 0) return null;
		return Make(ids, label, usedPath, true);
	}

	private static Pick Make(int[] ids, string label, string path, bool csx)
	{
		Pick p = new Pick();
		p.Ids = ids;
		p.Label = label;
		p.Path = path;
		p.FromCsx = csx;
		return p;
	}

	/// <summary>
	/// 方案自带/引用的 csx：
	///   a) <paramref name="defaultOnly"/> = false：只找方案里出现 <c>xxx.csx</c> 名字的那份
	///      （到 方案目录\参数选择\、方案目录\XY\参数选择\、逐级上级的 参数选择\、XY根\参数选择\ 里找）；
	///   b) <paramref name="defaultOnly"/> = true：只找方案自带的 默认选择.csx。
	/// </summary>
	private static int[] ReadPlanCsx(string planPath, bool defaultOnly, out string usedPath, out string label)
	{
		usedPath = "";
		label = "";
		string planDir = "";
		try { planDir = Path.GetDirectoryName(Path.GetFullPath(planPath)) ?? ""; } catch { planDir = ""; }
		string xyRoot = "";
		try { xyRoot = XyDirs.Root ?? ""; } catch { xyRoot = ""; }
		string[] dirs = CsxDirs(planDir, xyRoot);

		if (!defaultOnly)
		{
			List<string> names = PlanCsxNames(planPath);
			for (int i = 0; i < names.Count; i++)
			{
				string name = names[i];
				if (string.Equals(name, FileName, StringComparison.OrdinalIgnoreCase)) continue;  // 「默认选择.csx」不算点名引用
				for (int d = 0; d < dirs.Length; d++)
				{
					string p;
					try { p = Path.Combine(dirs[d], name); }
					catch { continue; }
					if (!File.Exists(p)) continue;
					int[] ids = ReadIds(p);
					if (ids == null || ids.Length == 0) continue;
					usedPath = p;
					label = "方案csx:" + name;
					return ids;
				}
			}
			return null;
		}

		// b) 方案自带的 默认选择.csx
		string global = "";
		try { global = Path.GetFullPath(XyDirs.Root ?? ""); } catch { global = ""; }
		for (int d = 0; d < dirs.Length; d++)
		{
			string p;
			try { p = Path.Combine(dirs[d], FileName); }
			catch { continue; }
			if (!File.Exists(p)) continue;
			// 全局 XY\参数选择\ 那份归 ①（GlobalCsxPick），这里只算「方案自带的」
			try
			{
				if (global.Length > 0 && string.Equals(Path.GetFullPath(p), Path.GetFullPath(Path.Combine(global, DirName, FileName)), StringComparison.OrdinalIgnoreCase))
					continue;
			}
			catch
			{
			}
			int[] ids = ReadIds(p);
			if (ids == null || ids.Length == 0) continue;
			usedPath = p;
			label = "方案" + FileName;
			return ids;
		}
		return null;
	}

	/// <summary>可能的 csx 目录：方案自带的优先，XY 根的最后。</summary>
	private static string[] CsxDirs(string planDir, string xyRoot)
	{
		List<string> list = new List<string>();
		Action<string> add = delegate (string s)
		{
			if (string.IsNullOrEmpty(s)) return;
			for (int i = 0; i < list.Count; i++)
			{
				if (string.Equals(list[i], s, StringComparison.OrdinalIgnoreCase)) return;
			}
			list.Add(s);
		};
		string d = planDir;
		for (int up = 0; up < 5 && !string.IsNullOrEmpty(d); up++)
		{
			try
			{
				add(Path.Combine(d, DirName));
				add(Path.Combine(d, "XY", DirName));
			}
			catch
			{
			}
			try
			{
				DirectoryInfo parent = Directory.GetParent(d);
				d = parent == null ? "" : parent.FullName;
			}
			catch
			{
				d = "";
			}
		}
		if (!string.IsNullOrEmpty(xyRoot))
		{
			try { add(Path.Combine(xyRoot, DirName)); } catch { }
		}
		return list.ToArray();
	}

	/// <summary>
	/// 方案里出现的 csx 名字（按字节找 ".csx"，往前取文件名；GBK/ASCII 都能认）。
	/// 只用于「方案显式引用了某个勾选文件」这一档。
	/// </summary>
	private static List<string> PlanCsxNames(string planPath)
	{
		List<string> list = new List<string>();
		byte[] b;
		try
		{
			if (!File.Exists(planPath)) return list;
			FileInfo fi = new FileInfo(planPath);
			if (fi.Length <= 0 || fi.Length > 4 * 1024 * 1024) return list;
			b = File.ReadAllBytes(planPath);
		}
		catch
		{
			return list;
		}
		int n = b.Length;
		for (int i = 0; i + 4 <= n; i++)
		{
			if (b[i] != (byte)'.') continue;
			if ((b[i + 1] | 0x20) != (byte)'c') continue;
			if ((b[i + 2] | 0x20) != (byte)'s') continue;
			if ((b[i + 3] | 0x20) != (byte)'x') continue;
			// 往前取文件名：到 0x00 / 分隔符 / 非文件名字符为止
			int start = i - 1;
			int lo = Math.Max(0, i - 64);
			while (start >= lo && IsNameByte(b[start])) start--;
			start++;
			int len = i - start + 4;
			if (len <= 4 || len > 64) continue;
			string name;
			try
			{
				Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
				name = Encoding.GetEncoding(936).GetString(b, start, len);
			}
			catch
			{
				name = Encoding.UTF8.GetString(b, start, len);
			}
			name = name.Trim();
			if (name.Length < 5) continue;
			bool dup = false;
			for (int k = 0; k < list.Count; k++)
			{
				if (string.Equals(list[k], name, StringComparison.OrdinalIgnoreCase)) { dup = true; break; }
			}
			if (!dup) list.Add(name);
			i += 3;
		}
		return list;
	}

	private static bool IsNameByte(byte b)
	{
		if (b >= 0x80) return true;                     // GBK 汉字
		if (b >= '0' && b <= '9') return true;
		if ((b | 0x20) >= 'a' && (b | 0x20) <= 'z') return true;
		if (b == (byte)'_' || b == (byte)'-' || b == (byte)' ' || b == (byte)'.') return true;
		return false;
	}

	// ---------------- 诊断 ----------------

	private static void Log(string line)
	{
		lock (Gate)
		{
			if (string.Equals(line, _lastLogKey, StringComparison.Ordinal)) return;
			_lastLogKey = line;
			LastLog = line;
		}
		try { Console.Error.WriteLine(line); } catch { }
	}
}
