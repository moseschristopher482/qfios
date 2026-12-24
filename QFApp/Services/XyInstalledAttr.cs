using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 本机装了什么自定属性 / 自定参数（逍遥 <c>XY\自定属性.sh5</c> / <c>XY\自定参数.ca5</c>）。
///
/// 源码 BaseData.cpp:59457~59627：
///   nMaxShuxing = 25（内置）+ LoadXyShuxingRecord2("XY\自定属性.sh5") 的条数
///   g_nTypeCountXiazhu = nMaxShuxing
/// 所以「本机有几类属性」完全由这台机器装没装 sh5 决定：
///   · 没装  → 25 类。方案在别的机器上存的 [3]=260 就是无效（和逍遥一致）；
///   · 装了 APK 那份 368 条 → 393 类，260 落进自定属性区，可用。
/// **引擎内建的 368 条兜底表（XyAttr）不算「本机已装」**：那是计算用的数据表，
/// 不是这台机器装了几类属性；把它当已装会让没装 sh5 的手机放行 260，和电脑不一致。
///
/// 记录结构（BaseData.h:335 XYSHUXING_RECORD2，sizeof = 1232，全 char 无填充）：
///   +0    CHAR12 m_ac12SxzName[50]  50*12 = 600（属性值名称）
///   +600  char   m_acHmSxz[600]     120 个号码位置的属性值
///   +1200 char   m_acName[28]       属性名称（本机代码页，实测 GBK）
///   +1228 char   m_cBiaoliu1
///   +1229 char   m_cBianhuanNian   生肖年变化
///   +1230 char   m_cShuxingMo      模数（源码只收 1 &lt; mo &lt; 50）
///   +1231 char   m_cBiaoliu2
/// 自定参数（BaseData.h:310 XYCANSHU_RECORD2，sizeof = 720）：
///   +0 long m_nCanshuMo / +4 m_acName[28] / +32 m_acValue[600] /
///   +632 CHAR12 m_c12NameWeizhi[7]（7*12=84）/ +716 起 4 个 char；
///   同样只收 1 &lt; mo &lt; 50（LoadXyCanshuRecord2:22607）。
///
/// 用法（「导入入口」）：把逍遥/APK 的 自定属性.sh5、自定参数.ca5 丢进 <c>XY\</c>
/// （也认 <c>XY\XY\</c> 这种安装目录布局），下次启动就自动扫进来；
/// 文件不在就是 0 条，绝不拿兜底表凑数。
/// </summary>
public static class XyInstalledAttr
{
	/// <summary>sizeof(XYSHUXING_RECORD2)：50*12 + 600 + 28 + 4。</summary>
	public const int AttrRecordSize = 1232;

	/// <summary>sizeof(XYCANSHU_RECORD2)：4 + 28 + 600 + 7*12 + 4。</summary>
	public const int ParamRecordSize = 720;

	public const string AttrFileName = "自定属性.sh5";
	public const string ParamFileName = "自定参数.ca5";

	/// <summary>一条自定属性/自定参数（名字 + 模数 + 是否随生肖年变化）。</summary>
	public sealed class Entry
	{
		/// <summary>第几条（只数通过 mo 过滤的，0 起）→ 属性类下标 = 25 + Index。</summary>
		public int Index;
		public string Name = "";
		public int Mod;
		public bool YearVarying;
	}

	private static readonly object Sync = new object();
	private static List<Entry> _attrs;      // null = 还没扫过
	private static List<Entry> _params;
	private static string _attrPath = "";
	private static string _paramPath = "";
	private static string _state = "";
	/// <summary>按方案找到的「方案自带属性库」目录（方案组\方案集合\X\XY 那种）；"" = 只用 XY 根目录。</summary>
	private static string _libDir = "";

	/// <summary>
	/// 兜底目录：XY 根目录（含 XY\XY）里都没有 sh5/ca5 时再到这个目录找。
	/// 电脑版把 XY 根指向逍遥目录、而逍遥 XY 根没装这两个文件时，指到包内 Raw\qf，
	/// 这样既按老口径读 368 条属性，又不用往逍遥目录写任何文件。
	/// </summary>
	public static string FallbackRoot = "";

	/// <summary>本机自定属性条数（源码 nMaxRow）。没装 = 0。</summary>
	public static int AttrCount { get { Ensure(); return _attrs.Count; } }

	/// <summary>本机自定参数条数（源码 nMaxRow）。没装 = 0。</summary>
	public static int ParamCount { get { Ensure(); return _params.Count; } }

	public static IReadOnlyList<Entry> Attrs { get { Ensure(); return _attrs; } }
	public static IReadOnlyList<Entry> Params { get { Ensure(); return _params; } }

	/// <summary>实际读到的 sh5 路径（没读到 = ""）。</summary>
	public static string AttrPath { get { Ensure(); return _attrPath; } }

	/// <summary>实际读到的 ca5 路径（没读到 = ""）。</summary>
	public static string ParamPath { get { Ensure(); return _paramPath; } }

	/// <summary>加载过程说明（自检/诊断用）。</summary>
	public static string LoadState { get { Ensure(); return _state; } }

	/// <summary>丢掉已扫的结果，下次访问重新扫（导入/替换文件后调用）。</summary>
	public static void Reload()
	{
		lock (Sync)
		{
			_attrs = null;
			_params = null;
			_attrPath = "";
			_paramPath = "";
			_state = "";
		}
	}

	/// <summary>当前用的是哪个「方案自带属性库」目录（"" = 只用 XY 根目录）。</summary>
	public static string PlanLibDir { get { Ensure(); return _libDir; } }

	/// <summary>
	/// 按方案路径切到它自带的属性库（和逍遥一致：逍遥按方案所在目录那套 XY 读自定属性.sh5）。
	/// 查找：方案所在目录 → 逐级上溯 4 层，每层看 <c>&lt;dir&gt;\自定属性.sh5</c>、
	/// <c>&lt;dir&gt;\XY\自定属性.sh5</c>（方案组\方案集合\X\XY\自定属性.sh5 就是后者）。
	/// 找到就用它（优先于 XY 根目录里的那份）；都没找到就回落到 XY 根目录 → 再没有就是 0 条。
	/// 路径没变就什么都不做（不会每次计算都重读文件）。
	/// </summary>
	public static void UseForPlan(string planPath)
	{
		if (string.IsNullOrEmpty(planPath)) return;
		string dir;
		try
		{
			string full = Path.GetFullPath(planPath);
			dir = LocateLibDir(Path.GetDirectoryName(full));
		}
		catch
		{
			dir = "";
		}
		lock (Sync)
		{
			if (string.Equals(dir, _libDir, StringComparison.OrdinalIgnoreCase)) return;
			_libDir = dir;
			_attrs = null;
			_params = null;
			_attrPath = "";
			_paramPath = "";
			_state = "";
		}
		// 换了属性库目录：属性值表（XyAttr，读的就是 sh5/ca5）也要跟着重读，否则还按上一份算。
		try { XyAttr.Reload(); }
		catch
		{
		}
	}

	/// <summary>从 dir 往上找带 自定属性.sh5 / 自定参数.ca5 的目录；没有返回 ""。</summary>
	private static string LocateLibDir(string dir)
	{
		if (string.IsNullOrEmpty(dir)) return "";
		string d = dir;
		for (int up = 0; up < 5 && !string.IsNullOrEmpty(d); up++)
		{
			string hit = FindIn(d);
			if (hit.Length > 0) return hit;
			string xy = Path.Combine(d, "XY");
			if (!string.Equals(xy, d, StringComparison.OrdinalIgnoreCase))
			{
				hit = FindIn(xy);
				if (hit.Length > 0) return hit;
			}
			try
			{
				DirectoryInfo p = Directory.GetParent(d);
				d = p == null ? "" : p.FullName;
			}
			catch
			{
				d = "";
			}
		}
		return "";
	}

	/// <summary>某个目录里有没有 sh5/ca5；有就返回这个目录（两个文件分别在两处时，以 sh5 所在为准）。</summary>
	private static string FindIn(string dir)
	{
		try
		{
			if (File.Exists(Path.Combine(dir, AttrFileName))) return dir;
		}
		catch
		{
		}
		try
		{
			if (File.Exists(Path.Combine(dir, ParamFileName))) return dir;
		}
		catch
		{
		}
		return "";
	}

	/// <summary>
	/// 启动时调一次：把 XY 里的 sh5/ca5 扫进来（失败只记 LoadState，绝不抛）。
	/// 之后任何访问都直接用这份缓存；文件是启动后才放进来的，重启即生效。
	/// 扫之前先「落地」：XY 里没有 自定属性.sh5 / 自定参数.ca5 就把包内置那份复制过去
	/// （和逍遥同一路径；用户自己放了的不覆盖），这样首次启动就按 368 / 108 条算。
	/// </summary>
	public static void WarmUp()
	{
		try { XyAttrFile.EnsureInstalled(); }
		catch
		{
		}
		try { Ensure(); }
		catch
		{
		}
	}

	/// <summary>
	/// 某个数据文件（自定属性.sh5 / 自定参数.ca5）实际该读哪个路径：
	/// 方案自带属性库目录 → XY 根目录（含 XY\XY）。找不到返回 ""。
	/// 和 <see cref="Attrs"/> 的扫描口径完全一致，所以「按哪份算条数」和「按哪份算属性值」永远同一份。
	/// </summary>
	public static string InstalledPath(string fileName)
	{
		if (string.IsNullOrEmpty(fileName)) return "";
		try { return FindFile(fileName); }
		catch { return ""; }
	}

	/// <summary>属性类名 → 本机类下标（内置 25 + 本机自定属性）；找不到返回 -1。</summary>
	public static int ClassIndexOf(string name)
	{
		if (string.IsNullOrEmpty(name)) return -1;
		string key = name.Trim();
		if (key.Length == 0) return -1;
		IReadOnlyList<Entry> list = Attrs;
		for (int i = 0; i < list.Count; i++)
		{
			if (string.Equals(list[i].Name, key, StringComparison.Ordinal))
				return XyClassValue.Count + i;
		}
		return -1;
	}

	private static void Ensure()
	{
		lock (Sync)
		{
			if (_attrs != null) return;
			List<Entry> attrs = new List<Entry>();
			List<Entry> pars = new List<Entry>();
			StringBuilder state = new StringBuilder();
			state.Append(string.IsNullOrEmpty(_libDir) ? "方案无自带属性库；" : ("方案自带属性库 " + _libDir + "；"));
			try
			{
				string sh5 = FindFile(AttrFileName);
				if (sh5.Length > 0)
				{
					_attrPath = sh5;
					attrs = ReadRecords(sh5, AttrRecordSize, true);
					state.Append("自定属性 ").Append(attrs.Count).Append(" 条（").Append(sh5).Append("）；");
				}
				else
				{
					_attrPath = "";
					state.Append("没有 ").Append(AttrFileName).Append("（自定属性 0 条）；");
				}

				string ca5 = FindFile(ParamFileName);
				if (ca5.Length > 0)
				{
					_paramPath = ca5;
					pars = ReadRecords(ca5, ParamRecordSize, false);
					state.Append("自定参数 ").Append(pars.Count).Append(" 条（").Append(ca5).Append("）");
				}
				else
				{
					_paramPath = "";
					state.Append("没有 ").Append(ParamFileName).Append("（自定参数 0 条）");
				}
			}
			catch (Exception ex)
			{
				state.Append("扫描失败：").Append(ex.Message);
			}
			_attrs = attrs;
			_params = pars;
			_state = state.ToString();
		}
	}

	/// <summary>在「方案自带属性库目录 → XY 根目录（含 XY\XY）」里找文件。</summary>
	private static string FindFile(string name)
	{
		string[] roots = RootCandidates();
		for (int i = 0; i < roots.Length; i++)
		{
			try
			{
				string p = Path.Combine(roots[i], name);
				if (File.Exists(p)) return p;
			}
			catch
			{
			}
		}
		return "";
	}

	/// <summary>候选根目录（去重、保持顺序）：方案自带的先，XY 根目录兜底。</summary>
	private static string[] RootCandidates()
	{
		List<string> list = new List<string>();
		System.Action<string> add = delegate (string s)
		{
			if (string.IsNullOrEmpty(s)) return;
			for (int i = 0; i < list.Count; i++)
			{
				if (string.Equals(list[i], s, StringComparison.OrdinalIgnoreCase)) return;
			}
			list.Add(s);
		};
		if (!string.IsNullOrEmpty(_libDir))
		{
			add(_libDir);
			try { add(Path.Combine(_libDir, "XY")); } catch { }
		}
		try
		{
			string root = XyDirs.Root;
			add(root);
			if (!string.IsNullOrEmpty(root))
			{
				try { add(Path.Combine(root, "配置")); } catch { }   // 配置文件夹优先
				try { add(Path.Combine(root, "XY")); } catch { }
				try { add(Path.Combine(root, "Xy")); } catch { }
			}
		}
		catch
		{
		}
		try { add(FallbackRoot); } catch { }
		return list.ToArray();
	}

	/// <summary>
	/// 按定长记录读文件：条数 = 长度 / 记录大小，只收 1 &lt; 模数 &lt; 50 的记录
	/// （LoadXyShuxingRecord2:33514/33521、LoadXyCanshuRecord2:22600/22607）。
	/// </summary>
	private static List<Entry> ReadRecords(string path, int recSize, bool isAttr)
	{
		List<Entry> list = new List<Entry>();
		byte[] b = File.ReadAllBytes(path);
		int total = recSize > 0 ? b.Length / recSize : 0;
		for (int r = 0; r < total; r++)
		{
			int off = r * recSize;
			int mo;
			string name;
			bool year;
			if (isAttr)
			{
				// +1200 m_acName[28]，+1229 m_cBianhuanNian，+1230 m_cShuxingMo
				name = DecodeName(b, off + 1200, 28);
				year = b[off + 1229] != 0;
				mo = b[off + 1230];
			}
			else
			{
				// +0 long m_nCanshuMo，+4 m_acName[28]，+716 m_cBianhuanNian
				mo = (int)BitConverter.ToInt32(b, off);
				name = DecodeName(b, off + 4, 28);
				year = b[off + 716] != 0;
			}
			if (mo <= 1 || mo >= 50) continue;    // 源码口径：1 < 模数 < 50
			Entry e = new Entry();
			e.Index = list.Count;
			e.Name = name;
			e.Mod = mo;
			e.YearVarying = year;
			list.Add(e);
		}
		return list;
	}

	private static Encoding _gbk;

	/// <summary>名字按本机代码页（GBK）解码——逍遥写的是 char[28]，不是 UTF-8。</summary>
	private static string DecodeName(byte[] b, int off, int len)
	{
		if (off < 0 || off >= b.Length) return "";
		int n = Math.Min(len, b.Length - off);
		int end = 0;
		while (end < n && b[off + end] != 0) end++;
		if (end <= 0) return "";
		if (_gbk == null)
		{
			try
			{
				Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
				_gbk = Encoding.GetEncoding(936);
			}
			catch
			{
				_gbk = Encoding.UTF8;
			}
		}
		return _gbk.GetString(b, off, end).Trim();
	}
}
