using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

// ============================================================================
// 窗口3 · 批量计算（16 个功能）+ 窗口8 共用的公式库读写
//
// 逐行对照 Dth742 BaseData.cpp（GBK 源码，用 GBK 解码后按行号核对）：
//   批量 / 球模批量 / 区域批量        HandleFangangTiaojianIn3 case 4..6
//                                     → MakeXy3NewFilePiliang 28045（nModeJishu = 0/1/2）
//   文件批量 / 文件球模 / 文件区域批量 case 7..9 → 同一个 MakeXy3NewFilePiliang（文件入口）
//   目录批量系                        case 13..15 → MakeXy3NewMuluPiliang 27776
//   分公式 / 球模分公式 / 区域分公式   case 19..21 → MakeXy3NewFenGongshi 28329
//   文件分公式系                      case 22..24 → MakeXy3NewFenGongshi（文件入口）
//   打开分公式目录                    打开 %sXY\分公式 目录（分公式结果 F%03d期.txt）
//
// 单期输出（MakeXy3NewFilePiliang 28224 / MakeXy3NewMuluPiliang 27944）：
//   "%s,%s批量计算结果统计如下(%d条):\r\n%s[FALS%04d]\r\n%s\r\n"
//   "%s,目录%s批量计算结果统计如下(%I64d条):\r\n%s[FALS%04d]\r\n%s\r\n"
// 统计（ShowXyTongjiShuju 37570）：〖N次〗:☆01,★07,(2码)
//   次数组按升序、组内值按升序（InsertDwordData 37841 是「有序不重复插入」）；
//   ☆=平码开出（KaichuShuxingBenqi 43456 记 1），★=特码开出（记 2，覆盖 ☆）
// 分公式（MakeXy3NewFenGongshi 28581）："%s,命中%d期的%s分公式结果:\r\n%s[FALS%04d]\r\n%s\r\n"
//
// 文件层：GONGSHIT 在盘上是定长记录，sizeof(GONGSHIT)=120 字节（BaseData.h 249）：
//   0..71   short m_nItem[36]      0..35 项（参数下标，负数=减项）
//   72..73  short m_nType          公式属性（0..24，-1 = 空白记录）
//   74..109 char  m_bQuaterm[36]   跨期（本版恒 0）
//   110     char  m_nSort          0 落球序 / 1 大小序
//   111     char  m_nDalei         0 普通 / 1 模49 / 2 定位
//   112     char  m_bZuojie        左界
//   113     char  m_bYoujie        右界
//   114     char  m_nNumber        数字项（常数，signed char）
//   115     char  m_nCount         项数（1..36）
//   116     char  m_cKuaqi         跨期标记
//   117..119 char  m_nReservd[3]
//
// 文本格式（GetXy2GongshiText 21727 / ChangeXyTextToGongshi 25684）：
//   [D单特类]期数合+总分合+平码一(009)+01     → 解析时 (009) 这类值括号整段丢掉
// ============================================================================

/// <summary>一条盘上公式（对应 GONGSHIT）。</summary>
internal sealed class XyRec
{
	internal int Sort;        // 0 落球序, 1 大小序
	internal int ClassIdx;    // 0..24
	internal int Count;       // 项数 1..36
	internal int[] Items = new int[36];
	internal int Number;      // 数字项（常数）
	internal int Dalei;       // 0 普通 / 1 模49 / 2 定位
	internal int Left;
	internal int Right;
}

/// <summary>公式库文件层：.txt（行文本）/ .xyk（120 字节记录）双向读写。</summary>
internal static class XyGongshiIo
{
	internal const int RecBytes = 120;
	internal const int OffItem = 0;
	internal const int OffType = 72;
	internal const int OffSort = 110;
	internal const int OffDalei = 111;
	internal const int OffLeft = 112;
	internal const int OffRight = 113;
	internal const int OffNumber = 114;
	internal const int OffCount = 115;

	/// <summary>数据根目录：AppDataDirectory\XY（原版的 %sXY）。
	/// 走 XyDirs，自检台用 RootOverride 指定临时目录时不依赖 MAUI 平台实现。</summary>
	internal static string Root
	{
		get { return XyDirs.Root; }
	}

	/// <summary>AppDataDirectory（自检台用 RootOverride 时取它的上一级）。</summary>
	internal static string AppDataRoot
	{
		get
		{
			if (XyDirs.RootOverride != null)
			{
				string up = Path.GetDirectoryName(XyDirs.Root);
				return string.IsNullOrEmpty(up) ? XyDirs.Root : up;
			}
			return FileSystem.AppDataDirectory;
		}
	}

	/// <summary>取（并创建）数据子目录。</summary>
	internal static string Dir(params string[] parts)
	{
		string p = Root;
		for (int i = 0; i < parts.Length; i++) p = Path.Combine(p, parts[i]);
		try
		{
			if (!Directory.Exists(p)) Directory.CreateDirectory(p);
		}
		catch
		{
		}
		return p;
	}

	/// <summary>
	/// 相对路径的基准目录 = XY 的上一级。
	/// 桌面版里 XY 就是装软件目录下的子目录，相对路径（含界面上选目录存下来的「XY/公式库/x」）
	/// 都是相对这一级；不能用 FileSystem.AppDataDirectory——iOS 上那是 Library，而 XY 在 Documents，
	/// 会把「XY/公式库/x」解析到 Library/XY/… 去。
	/// </summary>
	internal static string RelBase
	{
		get
		{
			try
			{
				string up = Path.GetDirectoryName(Root.TrimEnd('\\', '/'));
				if (!string.IsNullOrEmpty(up)) return up;
			}
			catch
			{
			}
			return AppDataRoot;
		}
	}

	/// <summary>把参数里的路径解析成绝对路径（相对路径按 XY 的上一级算，见 RelBase）。</summary>
	internal static string ResolvePath(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		string t = s.Trim().Trim('"').Trim('\'');
		if (t.Length == 0) return "";
		try
		{
			if (Path.IsPathRooted(t)) return t;
		}
		catch
		{
		}
		// 桌面版方案里的 Windows 绝对路径（D:\六合公式库、C:\...\00001.txt）在手机上不存在，
		// 按最后几级目录名映射到 App 的 XY 根下，方案才能原样跑。
		string mapped = MapDesktopPath(t);
		if (mapped.Length > 0) return mapped;
		return Path.Combine(RelBase, t);
	}

	/// <summary>D:\a\b.txt → {XY根}\a\b.txt；同级目录存在时仍用原路径（桌面调试）。</summary>
	internal static string MapDesktopPath(string s)
	{
		if (string.IsNullOrEmpty(s) || s.Length < 3) return "";
		if (!char.IsLetter(s[0]) || s[1] != ':') return "";
		if (s[2] != '\\' && s[2] != '/') return "";
		try
		{
			if (File.Exists(s) || Directory.Exists(s)) return s;
		}
		catch
		{
		}
		string rest = s.Substring(3).Replace('\\', '/').Trim('/');
		if (rest.Length == 0) return "";
		return Path.Combine(Root, rest.Replace('/', Path.DirectorySeparatorChar));
	}

	internal static bool LooksLikePath(string s)
	{
		if (string.IsNullOrEmpty(s)) return false;
		string t = s.Trim();
		if (t.IndexOf('/') >= 0 || t.IndexOf('\\') >= 0) return true;
		if (t.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)) return true;
		if (t.EndsWith(".xyk", StringComparison.OrdinalIgnoreCase)) return true;
		if (t.EndsWith(".tmp", StringComparison.OrdinalIgnoreCase)) return true;
		return false;
	}

	// ------------------------------------------------------------ 文本 <-> 记录

	/// <summary>记录 → 公式文本（GetXy2GongshiText 21727）。</summary>
	internal static string Text(XyRec r)
	{
		if (r == null) return "";
		StringBuilder sb = new StringBuilder();
		sb.Append('[').Append(r.Sort == 1 ? 'D' : 'L').Append(XyW3Core.ClassName(r.ClassIdx)).Append(']');
		for (int i = 0; i < r.Count; i++)
		{
			int it = r.Items[i];
			bool neg = it < 0;
			int v = neg ? -it : it;
			if (v < 0 || v >= MxyEngine.Names.Length) continue;
			if (i > 0 && !neg) sb.Append('+');
			else if (neg) sb.Append('-');
			sb.Append(MxyEngine.Names[v]);
		}
		if (r.Number >= 0) sb.Append('+').Append(r.Number.ToString("00"));
		else sb.Append('-').Append((-r.Number).ToString("00"));
		return sb.ToString();
	}

	/// <summary>公式文本 → 记录（ChangeXyTextToGongshi 25684 的等价实现）。</summary>
	internal static bool TryParseText(string line, out XyRec rec)
	{
		rec = null;
		if (string.IsNullOrEmpty(line)) return false;

		int p, sort;
		p = line.IndexOf("[D", StringComparison.Ordinal);
		sort = 1;
		if (p < 0)
		{
			p = line.IndexOf("[L", StringComparison.Ordinal);
			sort = 0;
		}
		if (p < 0) return false;

		int close = line.IndexOf(']', p + 2);
		if (close <= p + 2) return false;
		string cname = line.Substring(p + 2, close - p - 2).Trim();
		int cls = XyClassValue.IndexOf(cname);
		if (cls < 0) return false;

		XyRec r = new XyRec();
		r.Sort = sort;
		r.ClassIdx = cls;

		// 原版在 ' '、'='、'[' 处结束公式体
		int end = line.Length;
		for (int i = close + 1; i < line.Length; i++)
		{
			char ch = line[i];
			if (ch == '=' || ch == '[' || ch <= ' ')
			{
				end = i;
				break;
			}
		}
		string body = line.Substring(close + 1, end - close - 1);

		foreach (string rawTok in body.Split('+'))
		{
			string tok = rawTok;
			int par = tok.IndexOf('(');
			if (par >= 0) tok = tok.Substring(0, par);   // "(009)" 整段丢掉
			tok = tok.Trim();
			if (tok.Length == 0) continue;

			bool neg = tok[0] == '-';
			if (neg) tok = tok.Substring(1).Trim();

			if (!neg && tok.Length == 2 && tok[0] >= '0' && tok[0] <= '9' && tok[1] >= '0' && tok[1] <= '9')
			{
				r.Number = int.Parse(tok, CultureInfo.InvariantCulture);
				break;                                  // 原版遇到两位数字项即结束
			}

			int idx;
			if (MxyEngine.TryIdx(tok, out idx) && r.Count < 36)
			{
				r.Items[r.Count] = neg ? -idx : idx;
				r.Count++;
			}
		}
		if (r.Count == 0) return false;
		rec = r;
		return true;
	}

	/// <summary>记录 → 120 字节（little-endian，与 C++ 结构体同布局）。</summary>
	internal static byte[] ToBytes(XyRec r)
	{
		byte[] b = new byte[RecBytes];
		for (int i = 0; i < 36; i++)
		{
			int v = (r != null && i < r.Count) ? r.Items[i] : 0;
			if (v > 32767) v = 32767;
			if (v < -32768) v = -32768;
			b[OffItem + i * 2] = (byte)(v & 0xFF);
			b[OffItem + i * 2 + 1] = (byte)((v >> 8) & 0xFF);
		}
		if (r == null) return b;
		int type = r.ClassIdx;
		b[OffType] = (byte)(type & 0xFF);
		b[OffType + 1] = (byte)((type >> 8) & 0xFF);
		b[OffSort] = (byte)(sbyte)r.Sort;
		b[OffDalei] = (byte)(sbyte)r.Dalei;
		b[OffLeft] = (byte)(sbyte)r.Left;
		b[OffRight] = (byte)(sbyte)r.Right;
		b[OffNumber] = (byte)(sbyte)r.Number;
		b[OffCount] = (byte)(sbyte)r.Count;
		return b;
	}

	/// <summary>120 字节 → 记录（type 越界或项数非法返回 null）。</summary>
	internal static XyRec FromBytes(byte[] b, int off)
	{
		if (b == null || off + RecBytes > b.Length) return null;
		int type = b[off + OffType] | (b[off + OffType + 1] << 8);
		int count = (sbyte)b[off + OffCount];
		if (type < 0 || type >= MxyEngine.ClassNames.Length) return null;
		if (count < 0 || count > 36) return null;
		XyRec r = new XyRec();
		r.ClassIdx = type;
		r.Count = count;
		for (int i = 0; i < count; i++)
		{
			r.Items[i] = (short)(b[off + OffItem + i * 2] | (b[off + OffItem + i * 2 + 1] << 8));
		}
		r.Sort = (sbyte)b[off + OffSort];
		r.Dalei = (sbyte)b[off + OffDalei];
		r.Left = (sbyte)b[off + OffLeft];
		r.Right = (sbyte)b[off + OffRight];
		r.Number = (sbyte)b[off + OffNumber];
		return r;
	}

	/// <summary>空白记录（原版 gongshitNull：m_nType = -1）。</summary>
	internal static byte[] NullBytes()
	{
		byte[] b = new byte[RecBytes];
		b[OffType] = 0xFF;   // (short)-1
		b[OffType + 1] = 0xFF;
		return b;
	}

	// ------------------------------------------------------------ 编解码

	internal static string DecodeText(byte[] bytes)
	{
		if (bytes == null) return "";
		string s = Encoding.UTF8.GetString(bytes);
		if (s.IndexOf("类", StringComparison.Ordinal) >= 0 || s.IndexOf("平码", StringComparison.Ordinal) >= 0)
		{
			return s;
		}
		try
		{
			return Encoding.GetEncoding(936).GetString(bytes);
		}
		catch
		{
			return s;
		}
	}

	// ------------------------------------------------------------ 文件读写

	internal static bool IsZyk(string path)
	{
		return path != null && path.EndsWith(".xyk", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>读公式库文件（.txt 行文本 / .xyk 定长记录）。bad 记无效行数。</summary>
	internal static List<XyRec> ReadFile(string path, out int bad)
	{
		bad = 0;
		List<XyRec> list = new List<XyRec>();
		if (string.IsNullOrEmpty(path) || !File.Exists(path)) return list;
		if (IsZyk(path))
		{
			byte[] bytes = File.ReadAllBytes(path);
			List<XyRec> raw = new List<XyRec>();
			for (int off = 0; off + RecBytes <= bytes.Length; off += RecBytes)
			{
				XyRec r = FromBytes(bytes, off);
				if (r == null)
				{
					bad++;
					continue;
				}
				raw.Add(r);
			}

			// 判定是不是「桌面版」库：本工程参数下标最大 234（235 个名字），
			// 桌面版自定参数编号可到 800+，出现越界下标就只能是桌面版。
			int maxLocal = MxyEngine.Names.Length - 1;
			bool foreign = false;
			foreach (XyRec r0 in raw)
			{
				for (int i = 0; i < r0.Count; i++)
				{
					if (Math.Abs(r0.Items[i]) > maxLocal) { foreign = true; break; }
				}
				if (foreign) break;
			}

			if (!foreign)
			{
				list.AddRange(raw);
				return list;
			}

			// 桌面版：按参数名把编号换成本工程编号，映射不上的整条如实丢弃并计数
			XykParamMap map = XykParamMap.Default;
			int no = 0;
			foreach (XyRec r in raw)
			{
				no++;
				int[] items = new int[r.Count];
				for (int i = 0; i < r.Count; i++) items[i] = r.Items[i];
				XykMapResult mr = map.MapToLocal(no, items);
				if (mr == null || !mr.Complete)
				{
					bad++;
					continue;
				}
				for (int i = 0; i < r.Count && i < mr.Items.Length; i++) r.Items[i] = mr.Items[i];
				list.Add(r);
			}
			return list;
		}
		string text = DecodeText(File.ReadAllBytes(path));
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length == 0) continue;
			XyRec r;
			if (TryParseText(line, out r)) list.Add(r);
			else bad++;
		}
		return list;
	}

	internal static void WriteZyk(string path, List<XyRec> recs)
	{
		if (Path.GetExtension(path).Length == 0) path += ".xyk";
		List<byte> all = new List<byte>(recs.Count * RecBytes);
		foreach (XyRec r in recs)
		{
			byte[] b = ToBytes(r);
			for (int i = 0; i < b.Length; i++) all.Add(b[i]);
		}
		File.WriteAllBytes(path, all.ToArray());
	}

	internal static void WriteTxt(string path, List<XyRec> recs, bool append)
	{
		if (Path.GetExtension(path).Length == 0) path += ".txt";
		StringBuilder sb = new StringBuilder();
		foreach (XyRec r in recs) sb.Append(Text(r)).Append('\n');
		byte[] bytes = new UTF8Encoding(false).GetBytes(sb.ToString());
		if (append && File.Exists(path))
		{
			using (FileStream fs = new FileStream(path, FileMode.Append, FileAccess.Write))
			{
				fs.Write(bytes, 0, bytes.Length);
			}
		}
		else
		{
			File.WriteAllBytes(path, bytes);
		}
	}

	/// <summary>列出可用的公式库（绝对路径），找不到文件时给用户看。</summary>
	internal static List<string> SuggestLibraries(int max)
	{
		List<string> list = new List<string>();
		try
		{
			Collect(Root, list, max, 0);
			Collect(FileSystem.AppDataDirectory, list, max, 0);
		}
		catch
		{
		}
		return list;
	}

	private static void Collect(string dir, List<string> list, int max, int depth)
	{
		if (list.Count >= max || depth > 2 || string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return;
		try
		{
			foreach (string f in Directory.GetFiles(dir))
			{
				if (list.Count >= max) return;
				if (!IsZyk(f) && !f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)) continue;
				list.Add(f);
			}
			foreach (string d in Directory.GetDirectories(dir))
			{
				if (list.Count >= max) return;
				Collect(d, list, max, depth + 1);
			}
		}
		catch
		{
		}
	}
}

/// <summary>
/// 界面附加设置。本版把原版对话框里的选项做成输入框里的「键=值」行
/// （例：排除=30、项数=2-6、库类型=xyk），不写的取原版 CheckXy8Shezhi 53229 的默认值。
/// </summary>
internal sealed class XyFuncSet
{
	private readonly Dictionary<string, string> _map = new Dictionary<string, string>(StringComparer.Ordinal);

	private static readonly string[] Keys =
	{
		"显码次", "详细信息", "排除", "球序", "项数", "属性变化", "属性模数", "数字项", "常数",
		"库类型", "过滤", "公式类型", "左界", "右界", "目录", "文件", "库数", "每库条数"
	};

	internal XyFuncSet(string text)
	{
		if (string.IsNullOrEmpty(text)) return;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			int eq = line.IndexOf('=');
			if (eq <= 0) continue;
			string key = line.Substring(0, eq).Trim();
			bool known = false;
			for (int i = 0; i < Keys.Length; i++)
			{
				if (Keys[i] == key) { known = true; break; }
			}
			if (!known) continue;
			_map[key] = line.Substring(eq + 1).Trim();
		}
	}

	internal bool Has(string key)
	{
		return _map.ContainsKey(key);
	}

	internal string Str(string key, string def)
	{
		string v;
		return _map.TryGetValue(key, out v) ? v : def;
	}

	internal int Int(string key, int def)
	{
		string v;
		if (!_map.TryGetValue(key, out v)) return def;
		int n;
		return int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out n) ? n : def;
	}

	/// <summary>读取 "a-b" 或 "a,b" 形式的两个整数。</summary>
	internal void Range(string key, ref int a, ref int b)
	{
		string v;
		if (!_map.TryGetValue(key, out v)) return;
		string[] parts = v.Split('-', ',', '~');
		int n;
		if (parts.Length > 0 && int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) a = n;
		if (parts.Length > 1 && int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) b = n;
	}

	/// <summary>读取 "a,b,c" 形式的三个整数。</summary>
	internal void Triple(string key, ref int a, ref int b, ref int c)
	{
		string v;
		if (!_map.TryGetValue(key, out v)) return;
		string[] parts = v.Split('-', ',', '~');
		int n;
		if (parts.Length > 0 && int.TryParse(parts[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) a = n;
		if (parts.Length > 1 && int.TryParse(parts[1].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) b = n;
		if (parts.Length > 2 && int.TryParse(parts[2].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out n)) c = n;
	}
}

/// <summary>一批公式（一个输入框，或目录里的一个文件）。</summary>
internal sealed class XyFormulaSource
{
	internal string Label;
	internal readonly List<FormulaParser.Formula> Formulas = new List<FormulaParser.Formula>();

	internal XyFormulaSource(string label)
	{
		Label = label;
	}
}

internal static class XyW3Core
{
	internal const int MaxFormulas = 20000;
	internal const int DetailLineCap = 5000;
	internal const int DetailPerBucket = 2000;

	// ---------------------------------------------------------------- 基础

	internal static int ClassOf(XyFuncContext ctx)
	{
		int cls = ctx == null ? 0 : ctx.ClassIdx;
		if (cls < 0 || cls >= MxyEngine.ClassNames.Length) cls = 0;
		return cls;
	}

	internal static int DirOf(XyFuncContext ctx)
	{
		int dir = ctx == null ? 6 : ctx.Dir;
		if (dir < 0 || dir > 6) dir = 6;
		return dir;
	}

	internal static int ModOf(int cls)
	{
		if (cls < 0 || cls >= MxyEngine.ClassMods.Length) return 49;
		return MxyEngine.ClassMods[cls];
	}

	internal static string ClassName(int cls)
	{
		if (cls < 0 || cls >= MxyEngine.ClassNames.Length) return "单特类";
		return MxyEngine.ClassNames[cls];
	}

	/// <summary>计算方式文本（GongshiJishuanModeText 27763）。</summary>
	internal static string ModeText(int mode)
	{
		if (mode == 1) return "球模";
		if (mode == 2) return "区域";
		return "";
	}

	internal static string DirText(int dir)
	{
		string[] cn = { "平码一", "平码二", "平码三", "平码四", "平码五", "平码六", "特别号" };
		if (dir >= 0 && dir < cn.Length) return cn[dir];
		return "特别号";
	}

	internal static int FormulaClass(FormulaParser.Formula f, int fallback)
	{
		int c = XyClassValue.IndexOf(f == null ? "" : f.Tag);
		return c >= 0 ? c : fallback;
	}

	/// <summary>类值名（原版 m_NameSxValueDA1Xy[类的值起点 + 值-1]，与该工程 Describe 的口径一致）。</summary>
	internal static string ValueName(int cls, int val, int year)
	{
		if (val <= 0) return "—";
		switch (cls)
		{
			case 2: return val.ToString("00") + "肖";           // 生肖类：01肖…12肖
			case 3: return XyClassValue.AnimalName(val);         // 肖位类：鼠…猪
			case 9: return MxyEngine.WuXingNames[(val - 1) % 5]; // 五行类：金木水火土
			case 10: return new[] { "蓝", "绿", "红" }[Math.Min(val - 1, 2)]; // 波色类
			case 22: return val == 1 ? "家" : "野";              // 家野类
			default: return val.ToString("00");
		}
	}

	/// <summary>通用库公式文本（GetXy2GongshiText 21727）。</summary>
	internal static string FormulaText(FormulaParser.Formula f)
	{
		int cls = FormulaClass(f, 0);
		StringBuilder sb = new StringBuilder();
		sb.Append('[').Append(f.SizeOrder ? 'D' : 'L').Append(ClassName(cls)).Append(']');
		for (int i = 0; i < f.Terms.Length; i++)
		{
			if (i > 0) sb.Append('+');
			sb.Append(MxyEngine.Names[f.Terms[i]]);
		}
		if (f.Const >= 0) sb.Append('+').Append(f.Const.ToString("00"));
		else sb.Append('-').Append((-f.Const).ToString("00"));
		return sb.ToString();
	}

	/// <summary>带结果值的公式文本（GetXy1GongshiValueText 21861，nShowMode=2）。</summary>
	internal static string FormulaValueText(FormulaParser.Formula f, int val, int year)
	{
		int cls = FormulaClass(f, 0);
		return FormulaText(f) + "=" + ValueName(cls, val, year) + ",";
	}

	/// <summary>期次文本（GetFmNianQiText 8900）。</summary>
	internal static string PeriodLabel(XyVerify.Row r)
	{
		if (r == null) return "";
		return r.Year.ToString(CultureInfo.InvariantCulture) + "年第" + r.Period.ToString("000") + "期";
	}

	/// <summary>一期开奖号码（GetTwoTermData 28659，落球序）。</summary>
	internal static string DrawLine(XyVerify.Row r)
	{
		if (r == null) return "";
		StringBuilder sb = new StringBuilder();
		sb.Append(' ').Append(r.Year).Append("年第").Append(r.Period.ToString("000")).Append("期: ");
		for (int i = 0; i < 6; i++) sb.Append(r.Balls[i].ToString("00")).Append('-');
		sb.Append('T').Append(r.Balls[6].ToString("00"));
		return sb.ToString();
	}

	// ---------------------------------------------------------------- 解析

	/// <summary>输入框里的「键=值」设置行，不参与公式解析。</summary>
	private static readonly string[] SettingKeys =
	{
		"显码次", "详细信息", "排除", "球序", "项数", "属性变化", "属性模数", "数字项", "常数",
		"库类型", "过滤", "公式类型", "左界", "右界", "目录", "文件", "库数", "每库条数"
	};

	internal static bool IsSettingLine(string line)
	{
		if (string.IsNullOrEmpty(line)) return false;
		int eq = line.IndexOf('=');
		if (eq <= 0) return false;
		string key = line.Substring(0, eq).Trim();
		for (int i = 0; i < SettingKeys.Length; i++)
		{
			if (SettingKeys[i] == key) return true;
		}
		return false;
	}

	internal static List<FormulaParser.Formula> ParseFormulas(string text, int fallbackCls, out int bad)
	{
		bad = 0;
		List<FormulaParser.Formula> list = new List<FormulaParser.Formula>();
		if (string.IsNullOrEmpty(text)) return list;

		StringBuilder sb = new StringBuilder();
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim().TrimEnd(',', '，');
			if (line.Length == 0) continue;
			if (IsSettingLine(line)) continue;                  // 「排除=30」这类设置行
			int eq = line.IndexOf('=');
			if (eq > 0) line = line.Substring(0, eq).Trim();   // 明细行尾的 "=45," 去掉
			if (line.Length == 0) continue;
			sb.Append(line).Append('\n');
		}
		int badInner;
		list = FormulaParser.Parse(sb.ToString(), out badInner);
		bad = badInner;
		foreach (FormulaParser.Formula f in list)
		{
			if (f.Mod <= 0)
			{
				f.Mod = ModOf(fallbackCls);
				f.Tag = ClassName(fallbackCls);
			}
		}
		return list;
	}

	/// <summary>记录 → 公式（属性下标与 MxyEngine.Names 对齐）。</summary>
	internal static FormulaParser.Formula ToFormula(XyRec r)
	{
		if (r == null) return null;
		FormulaParser.Formula f = new FormulaParser.Formula();
		int count = Math.Max(0, Math.Min(36, r.Count));
		List<int> terms = new List<int>(count);
		for (int i = 0; i < count; i++)
		{
			int it = r.Items[i];
			if (it < 0) continue;                       // 减项本引擎不支持，跳过（原版用负数表示减项）
			if (it >= MxyEngine.Names.Length) continue;
			terms.Add(it);
		}
		if (terms.Count == 0) return null;
		f.Terms = terms.ToArray();
		f.Const = r.Number;
		f.SizeOrder = r.Sort == 1;
		f.Tag = ClassName(r.ClassIdx);
		f.Mod = ModOf(r.ClassIdx);
		return f;
	}

	// ---------------------------------------------------------------- 求值

	internal static int[] Attrs(XyVerify.Row r, bool sizeOrder)
	{
		// 月/日取这一期真实的开奖日期：原来写死 1,1，带「开奖月/开奖日」项的批量公式会算错
		int month, day;
		XyVerify.ResolveMonthDay(r, out month, out day);
		return MxyEngine.Attributes(r.Balls, sizeOrder, r.Period, 0, r.Year, month, day);
	}

	internal static int Wrap(int val, int mod)
	{
		if (mod <= 0) mod = 49;
		return ((val - 1) % mod + mod) % mod + 1;
	}

	/// <summary>
	/// 一期公式结果值。
	/// mode 0/2：Σ项+常数 取模（0 记模数）；mode 1：Σ % 49 取号再查类值（GetXy1GongshiValueTextM49 21922）。
	/// </summary>
	internal static int ValueOf(FormulaParser.Formula f, int[] attrs, int mode, int cls, int year)
	{
		if (f == null || f.Terms == null || attrs == null) return 0;
		int sum = f.Const;
		for (int i = 0; i < f.Terms.Length; i++)
		{
			int t = f.Terms[i];
			if (t >= 0 && t < attrs.Length) sum += attrs[t];
		}
		int mod = f.Mod > 0 ? f.Mod : ModOf(cls);
		if (mode == 1)
		{
			int no = sum % 49;
			if (no <= 0) no += 49;
			int v = XyClassValue.Of(cls, no, year);
			return v > 0 ? v : no;
		}
		int val = sum % mod;
		while (val <= 0) val += mod;
		return val;
	}

	/// <summary>命中判定（HeduiResult 34983 / HeduiResultQy 35231）。</summary>
	internal static bool IsHit(int val, FormulaParser.Formula f, int mode, int cls,
		XyVerify.Row draw, int dir, int left, int right)
	{
		if (draw == null || draw.Balls == null || dir < 0 || dir > 6) return false;
		int mod = f.Mod > 0 ? f.Mod : ModOf(cls);
		int actual = XyClassValue.Of(cls, draw.Balls[dir], draw.Year);
		if (mode == 2)
		{
			if (left < 0) left = 0;
			if (right < 0) right = 0;
			for (int k = -left; k <= right; k++)
			{
				if (Wrap(val + k, mod) == actual) return true;
			}
			return false;
		}
		return actual == val;
	}

	/// <summary>N 期内命中几期（GetXy2GongshiTiqu 34892 / Ms 35432 / Dz 35171）。-1 = 期数越界。</summary>
	internal static int CountHits(FormulaParser.Formula f, List<XyVerify.Row> rows, int baseIdx,
		int terms, int mode, int cls, int dir, int left, int right)
	{
		int start = baseIdx - terms;
		if (start < 0 || baseIdx >= rows.Count) return -1;
		int hits = 0;
		for (int i = start; i < baseIdx; i++)
		{
			int[] attrs = Attrs(rows[i], f.SizeOrder);
			int val = ValueOf(f, attrs, mode, cls, rows[i].Year);
			if (IsHit(val, f, mode, cls, rows[i + 1], dir, left, right)) hits++;
		}
		return hits;
	}

	/// <summary>
	/// 「排除相同 N 期公式」的去重键（GetXy1GongshiNTerm 21645 / M49 版本 21684）：
	/// 前 N 期结果值序列 + 公式类 + 球序。原版把这串字节算 CRC32 当键，这里直接用字符串，判定等价。
	/// </summary>
	internal static string DedupeKey(FormulaParser.Formula f, List<XyVerify.Row> rows,
		int pos, int terms, int mode, int cls)
	{
		StringBuilder sb = new StringBuilder(terms * 3 + 8);
		if (pos > terms)
		{
			for (int r = 0; r < terms; r++)
			{
				int idx = pos - r;
				if (idx < 0 || idx >= rows.Count)
				{
					sb.Append('0').Append(',');
					continue;
				}
				int[] attrs = Attrs(rows[idx], f.SizeOrder);
				int val;
				int fmod = f.Mod > 0 ? f.Mod : ModOf(cls);
				if (mode == 1)
				{
					int sum = f.Const;
					for (int i = 0; i < f.Terms.Length; i++) sum += attrs[f.Terms[i]];
					int no = sum % 49;
					if (no <= 0) no += 49;
					int v = XyClassValue.Of(cls, no, rows[idx].Year);
					val = v > 0 ? v : no;
				}
				else
				{
					int sum = f.Const;
					for (int i = 0; i < f.Terms.Length; i++) sum += attrs[f.Terms[i]];
					val = sum % fmod;
					if (val == 0) val = fmod;
					while (val <= 0) val += fmod;
				}
				sb.Append(val).Append(',');
			}
		}
		sb.Append('|').Append(cls).Append('|').Append(f.SizeOrder ? 1 : 0);
		return sb.ToString();
	}

	// ---------------------------------------------------------------- 统计

	/// <summary>统计文本（ShowXyTongjiShuju 37570）。</summary>
	internal static string StatsText(int[] counts, int mod, int cls, int year, int dir,
		XyVerify.Row draw, bool showMaCi)
	{
		if (counts == null) return "";
		if (mod <= 0) mod = 49;

		int[] mark = new int[50];   // 0 无, 1 ☆(平码), 2 ★(特码)
		if (draw != null && draw.Balls != null)
		{
			int pos = (dir >= 0 && dir < 7) ? dir : 6;
			int v = XyClassValue.Of(cls, draw.Balls[pos], draw.Year);
			if (v > 0 && v < mark.Length) mark[v] = (pos == 6) ? 2 : 1;
		}

		List<int> groups = new List<int>();
		for (int v = 1; v <= mod; v++)
		{
			int c = (v < counts.Length) ? counts[v] : 0;
			if (!groups.Contains(c)) groups.Add(c);
		}
		groups.Sort();

		StringBuilder sb = new StringBuilder();
		foreach (int g in groups)
		{
			StringBuilder line = new StringBuilder();
			line.Append("〖").Append(g).Append("次〗:");
			int n = 0;
			for (int v = 1; v <= mod; v++)
			{
				int c = (v < counts.Length) ? counts[v] : 0;
				if (c != g) continue;
				if (mark[v] == 2) line.Append('★');
				else if (mark[v] == 1) line.Append('☆');
				line.Append(ValueName(cls, v, year)).Append(',');
				n++;
			}
			if (showMaCi) line.Append('(').Append(n).Append("码)");
			sb.Append(line).Append('\n');
		}
		return sb.ToString();
	}

	/// <summary>多类混算折算到号码空间 1..49（XyModeDataToStandNo 25184 / HebinXyDuoleixingTongji 42821）。</summary>
	internal static int[] ToDisplayCounts(Dictionary<int, int[]> byClass, int year,
		out int displayCls, out int displayMod)
	{
		displayCls = 0;
		displayMod = 49;
		if (byClass == null || byClass.Count == 0) return new int[50];

		if (byClass.Count == 1)
		{
			foreach (KeyValuePair<int, int[]> kv in byClass)
			{
				displayCls = kv.Key;
				displayMod = ModOf(kv.Key);
				int[] copy = new int[displayMod + 1];
				int len = Math.Min(copy.Length, kv.Value.Length);
				Array.Copy(kv.Value, copy, len);
				return copy;
			}
		}

		int[] stand = new int[50];
		foreach (KeyValuePair<int, int[]> kv in byClass)
		{
			int c2 = kv.Key;
			int m2 = ModOf(c2);
			int[] c = kv.Value;
			for (int n = 1; n <= 49; n++)
			{
				int v = XyClassValue.Of(c2, n, year);
				if (v > 0 && v <= m2 && v < c.Length) stand[n] += c[v];
			}
		}
		return stand;
	}

	internal static int[] CountsOf(Dictionary<int, int[]> byClass, int cls, int mod)
	{
		int[] arr;
		if (!byClass.TryGetValue(cls, out arr))
		{
			arr = new int[mod + 1];
			byClass[cls] = arr;
		}
		return arr;
	}

	// ---------------------------------------------------------------- 批量

	/// <summary>
	/// 批量主流程。逐期（nPosScrollBegin..nPosScrollEnd）对每个来源的每条公式求值，
	/// 按公式类累计「值出现次数」，再走 ShowXyTongjiShuju 的口径输出；最后给出开在X次的汇总。
	/// </summary>
	internal static string BatchReport(XyFuncContext ctx, int mode, string title,
		List<XyFormulaSource> sources, string note, XyFuncSet set, bool dirWord)
	{
		if (ctx == null) return XyFuncStatus.Fail(title + "\n没有可用的上下文。");
		List<XyVerify.Row> rows = ctx.Rows;
		if (rows == null || rows.Count < 3) return XyFuncStatus.Fail(title + "\n开奖记录不足（至少 3 期），无法批量计算。");

		int cls = ClassOf(ctx);
		int dir = DirOf(ctx);
		int left = ctx.Left < 0 ? 0 : ctx.Left;
		int right = ctx.Right < 0 ? 0 : ctx.Right;
		int noSame = set == null ? 0 : set.Int("排除", 0);
		bool showMaCi = set == null || set.Int("显码次", 1) != 0;
		bool showDetail = !dirWord && (set == null || set.Int("详细信息", 1) != 0);

		int totalFormulas = 0;
		foreach (XyFormulaSource s in sources) totalFormulas += s.Formulas.Count;
		if (totalFormulas == 0)
		{
			return XyFuncStatus.Fail(title + "\n没有可用的公式。\n"
				+ "用法：一行一条公式，例如\n[D单特类]期数合+总分合+平码一+01");
		}

		int terms = ctx.Terms > 0 ? ctx.Terms : 10;
		// 期数口径（2026-12-10 统一）：批量算 N 期 = 从目标期往前凑 N 块，
		// 最后一块是「目标期」（= 基准 + 1，可能还没开出）。所以基准行可以是最后一行。
		int end = Math.Min(ctx.EndIndex, rows.Count - 1);
		if (end < 1) return XyFuncStatus.Fail(title + "\n基准期太靠前（至少要有 1 期历史 + 1 期下期），无法批量计算。");
		int start = Math.Max(0, end - terms + 1);
		int realTerms = end - start + 1;

		StringBuilder sb = new StringBuilder();
		sb.AppendLine(title);
		sb.AppendLine(note);
		sb.Append("公式 ").Append(totalFormulas).Append(" 条");
		if (sources.Count > 1) sb.Append("（").Append(sources.Count).Append(" 个库）");
		sb.Append("｜计算方式 ").Append(ModeText(mode).Length == 0 ? "普通" : ModeText(mode))
			.Append("｜界面公式类 ").Append(ClassName(cls)).Append("（模 ").Append(ModOf(cls)).Append("）")
			.Append("｜方向 ").Append(DirText(dir));
		if (mode == 2) sb.Append("｜区域 左").Append(left).Append(" 右").Append(right);
		// 抬头区间写「块头期号」的起止 = 目标期（start+1 ~ end+1），与下面每块的第一行一致
		sb.Append("｜期数 ").Append(realTerms)
			.Append("（").Append(XyFal.TargetQiB(rows, start)).Append(" ~ ").Append(XyFal.TargetQiB(rows, end)).Append("）");
		if (noSame > 0) sb.Append("｜排除相同 ").Append(noSame).Append(" 期公式");
		sb.AppendLine();
		sb.AppendLine();

		int shownPeriods = 0;
		int minFenXi = -1;
		int maxFenXi = -1;
		string beginText = "";
		string endText = "";
		int ciShuTotal = 0;
		int ciShuZero = 0;
		int ciShuNoZero = 0;
		StringBuilder fenxi = new StringBuilder();
		int detailLines = 0;
		bool detailCapped = false;

		for (int i = start; i <= end; i++)
		{
			int[] attrsD = Attrs(rows[i], true);
			int[] attrsL = Attrs(rows[i], false);
			Dictionary<int, int[]> byClass = new Dictionary<int, int[]>();
			StringBuilder detail = new StringBuilder();
			int valid = 0;

			foreach (XyFormulaSource src in sources)
			{
				// 原版：排除相同的去重表按「文件 × 期」重置（MakeXy3NewMuluPiliang 27852 在文件循环里清零）
				HashSet<string> dedupe = new HashSet<string>(StringComparer.Ordinal);
				foreach (FormulaParser.Formula f in src.Formulas)
				{
					XyProgress.Bump(1);
					int fcls = FormulaClass(f, cls);
					int fmod = f.Mod > 0 ? f.Mod : ModOf(fcls);
					if (noSame > 0)
					{
						string key = DedupeKey(f, rows, i, noSame, mode, fcls);
						if (!dedupe.Add(key)) continue;
					}
					int[] attrs = f.SizeOrder ? attrsD : attrsL;
					int val = ValueOf(f, attrs, mode, fcls, rows[i].Year);
					if (val <= 0 || val > 49) continue;   // 原版：nValue>0 && nValue<50
					valid++;
					int[] arr = CountsOf(byClass, fcls, ModOf(fcls));
					if (mode == 2)
					{
						for (int k = -left; k <= right; k++)
						{
							int v = Wrap(val + k, fmod);
							if (v >= 1 && v < arr.Length) arr[v]++;
						}
					}
					else if (val < arr.Length) arr[val]++;

					if (showDetail)
					{
						if (detailLines < DetailLineCap)
						{
							detail.Append("  ").Append(FormulaValueText(f, val, rows[i].Year)).Append('\n');
							detailLines++;
						}
						else
						{
							detailCapped = true;
						}
					}
				}
			}

			if (valid == 0) continue;
			shownPeriods++;

			int dispCls;
			int dispMod;
			int[] disp = ToDisplayCounts(byClass, rows[i].Year, out dispCls, out dispMod);

			XyVerify.Row draw = (i + 1 < rows.Count) ? rows[i + 1] : null;
			// 块头期号 = 目标期（基准 i 的下一期）；最后一块是还没开出的预测期时用「最后一期 +1」。
			string qiText = XyFal.TargetQiB(rows, i);

			sb.Append(qiText).Append(',');
			if (dirWord) sb.Append("目录");
			sb.Append(ModeText(mode)).Append("批量计算结果统计如下(").Append(valid).Append("条):\n");
			sb.Append(DrawLine(rows[i])).Append('\n');
			if (draw != null) sb.Append(DrawLine(draw)).Append('\n');
			// FALS = 目标期位置（= 基准行 + 1），与上面 qiText 写的是同一期（BaseData.cpp 28224-28227）
			sb.Append("[FALS").Append(XyFal.OfBase(i).ToString("0000")).Append("]\n");
			if (showDetail) sb.Append(detail);
			sb.Append(StatsText(disp, dispMod, dispCls, rows[i].Year, dir, draw, showMaCi));
			sb.Append('\n');

			// 开在X次（JudgeXyChumaPosNew 37646 + 汇总 28284）
			if (draw != null && i < end)
			{
				int ball = draw.Balls[dir];
				int key = (dispCls == 0) ? ball : XyClassValue.Of(dispCls, ball, draw.Year);
				if (key > 0 && key < disp.Length)
				{
					int cnt = disp[key];
					ciShuTotal++;
					if (cnt == 0) ciShuZero++;
					if (cnt > 0) ciShuNoZero++;
					if (maxFenXi < 0)
					{
						maxFenXi = minFenXi = cnt;
						beginText = PeriodLabel(draw);
					}
					else
					{
						if (cnt < minFenXi) minFenXi = cnt;
						if (cnt > maxFenXi) maxFenXi = cnt;
					}
					fenxi.Append(PeriodLabel(draw)).Append(" - 开在( ").Append(cnt).Append("次 )\n");
					endText = PeriodLabel(draw);
				}
			}
		}

		if (shownPeriods == 0)
		{
			sb.AppendLine("没有可统计的期（所有公式结果都不在 1..49 之间）。");
			return sb.ToString();
		}

		if (minFenXi >= 0)
		{
			sb.Append(beginText).Append(" -- ").Append(endText).Append("的分析结果如下:\n");
			sb.Append(fenxi);
			sb.Append("最多出在").Append(maxFenXi).Append("次,最少出在").Append(minFenXi).Append("次\n");
			if (ciShuTotal > 0)
			{
				sb.Append("前").Append(ciShuTotal).Append("期,有").Append(ciShuZero)
					.Append("期开出0次,有").Append(ciShuNoZero).Append("期开出非0次,出特率为:")
					.Append((100.0 * ciShuNoZero / ciShuTotal).ToString("0.00", CultureInfo.InvariantCulture))
					.Append("%\n");
			}
		}
		if (detailCapped)
		{
			sb.Append("（本版界面文本框放不下更多明细，公式明细已列到 ").Append(DetailLineCap)
				.Append(" 行；统计结果不受影响）\n");
		}
		return sb.ToString();
	}

	// ---------------------------------------------------------------- 分公式

	/// <summary>
	/// 分公式主流程（MakeXy3NewFenGongshi 28329）。
	/// 参数A=最小命中期数、参数B=最大命中期数；每个命中档写 XY\分公式\F%03d期.txt，
	/// 只对 [A,B] 档做统计，末行给「N期分公式,共X条公式,Y条有效」。
	/// </summary>
	internal static string FenReport(XyFuncContext ctx, int mode, string title,
		List<XyFormulaSource> sources, string note, XyFuncSet set)
	{
		if (ctx == null) return XyFuncStatus.Fail(title + "\n没有可用的上下文。");
		List<XyVerify.Row> rows = ctx.Rows;
		if (rows == null || rows.Count < 3) return XyFuncStatus.Fail(title + "\n开奖记录不足（至少 3 期），无法分公式。");

		int cls = ClassOf(ctx);
		int dir = DirOf(ctx);
		int left = ctx.Left < 0 ? 0 : ctx.Left;
		int right = ctx.Right < 0 ? 0 : ctx.Right;
		int noSame = set == null ? 0 : set.Int("排除", 0);
		bool showMaCi = set == null || set.Int("显码次", 1) != 0;
		bool showDetail = set == null || set.Int("详细信息", 1) != 0;

		int total = 0;
		foreach (XyFormulaSource s in sources) total += s.Formulas.Count;
		// QFAPP_DIAG=1 时的分公式中间量（排查「期数/档位/条数」用，不影响计算）：
		// 公式条数是「框里累计了多少条」，ParamA/B 是步骤 m_nWorkHelp1/2。
		if (XyEnvFlag.On("QFAPP_DIAG"))
		{
			try
			{
				System.Console.Error.WriteLine("[fen] mode=" + mode + " 公式源=" + sources.Count
					+ " 公式条数=" + total + " terms=" + ctx.Terms + " end=" + ctx.EndIndex
					+ " ParamA=" + ctx.ParamA + " ParamB=" + ctx.ParamB);
			}
			catch { }
		}
		if (total == 0)
		{
			return XyFuncStatus.Fail(title + "\n没有可用的公式。\n"
				+ "用法：一行一条公式；参数A/参数B 填「最小命中/最大命中」期数。");
		}

		int terms = ctx.Terms > 0 ? ctx.Terms : 10;
		int end = Math.Min(ctx.EndIndex, rows.Count - 1);
		if (end - terms < 0)
		{
			terms = end;
			if (terms <= 0) return XyFuncStatus.Fail(title + "\n历史期数不足，无法分公式。");
		}

		// 分档区间 = 窗口设置里的「命中 nTiquMin ~ nTiquMax 期」。
		// 源码 BaseData.cpp 28372-28377（MakeXy3NewFenGongshi）：
		//   nTiquMin = m_nNiuniuCanshuA;   ← 步骤 m_nWorkHelp1
		//   nTiquMax = m_nNiuniuCanshuB;   ← 步骤 m_nWorkHelp2
		//   if(nTiquMin < 0) nTiquMin = 0;
		//   if(nTiquMax > nTotalTerms) nTiquMax = nTotalTerms;
		// **只有这两条夹紧**：B 传 0 就是「只看命中 0 期」，源码没有
		// 「B<=0 就当 B=nTotalTerms」这条回落 —— 旧代码自己加了这条，
		// 于是 A=0/B=0 的步骤（01.fan 第 13 步「分公式」）被放大成 0..1 两档，
		// 报告里多出一段「命中1期」的 〖N次〗，而 Store 解析只认最后一段
		// → 这一步 18 条公式只剩 1 条进累计，最终 49 码的次数表退化成 38 个 0，
		// 「取非最低位」于是把 11 个非零码当最低档排掉，0次/1次 正好反过来。
		// 下面 `if(minHit > maxHit) minHit = maxHit` 同样是本版加的（源码无），
		// 一起删掉：源码在 min>max 时 for 循环一次都不走（结果为空），不是把区间压平。
		//
		// 【已知残留口径，本次没改】源码 28554-28590 是
		//   for(nFit=nTiquMin; nFit<=nTiquMax; nFit++) { … TiquTiaojianData(…,pstepoffangan);
		//                                                 BuzouTiquDataShangchuan(xiazhuResult,xiazhuB); }
		// 即「每一档各自提取，再把提取结果叠加上交」；本版把整份报告文本交给
		// XyFanText.Parse，而 Parse 只认**最后一段** 〖N次〗（见 XyFuncs_Window7b.cs 的 boundary 逻辑）。
		// 区间只有一档时两者等价（当前所有方案的分公式步骤都是 命中0~0 期，辅助[0,0]）；
		// 区间多档（如 命中0~3 期）时不等价 —— 要改得先把「每档一提取再合并」搬进
		// RunWindow3 的 case 19..21，因为 TiquTiaojianData 是非线性的（取最低位/取两头），
		// 先合并次数再提取 ≠ 先提取再合并。没有实测方案能验这条，按要求不动。
		int minHit = ctx.ParamA;
		int maxHit = ctx.ParamB;
		if (minHit < 0) minHit = 0;
		if (maxHit > terms) maxHit = terms;

		// 原版先清空 XY\分公式 目录（28359 DeleteDirFile），本版如实删除旧结果
		string fenDir = XyGongshiIo.Dir("分公式");
		bool cleared = false;
		try
		{
			foreach (string f in Directory.GetFiles(fenDir, "F*期.txt")) File.Delete(f);
			cleared = true;
		}
		catch
		{
		}

		List<string>[] textBucket = new List<string>[terms + 1];
		Dictionary<int, int[]>[] tallyBucket = new Dictionary<int, int[]>[terms + 1];
		int[] perBucket = new int[terms + 1];
		for (int k = 0; k <= terms; k++)
		{
			textBucket[k] = new List<string>();
			tallyBucket[k] = new Dictionary<int, int[]>();
		}

		int effective = 0;
		int baseYear = rows[end].Year;
		foreach (XyFormulaSource src in sources)
		{
			HashSet<string> dedupe = new HashSet<string>(StringComparer.Ordinal);
			foreach (FormulaParser.Formula f in src.Formulas)
			{
				XyProgress.Bump(1);
				int fcls = FormulaClass(f, cls);
				int fmod = f.Mod > 0 ? f.Mod : ModOf(fcls);
				if (noSame > 0)
				{
					string key = DedupeKey(f, rows, end, noSame, mode, fcls);
					if (!dedupe.Add(key)) continue;
				}
				int fit = CountHits(f, rows, end, terms, mode, fcls, dir, left, right);
				if (fit < 0 || fit > terms) continue;
				effective++;

				int[] attrs = Attrs(rows[end], f.SizeOrder);
				int val = ValueOf(f, attrs, mode, fcls, baseYear);
				if (val <= 0 || val > 49) continue;   // 原版：nValue>0 && nValue<=g_nTotalQiushu

				perBucket[fit]++;
				textBucket[fit].Add(FormulaValueText(f, val, baseYear));

				if (fit < minHit || fit > maxHit) continue;
				int[] arr = CountsOf(tallyBucket[fit], fcls, ModOf(fcls));
				if (mode == 2)
				{
					for (int k = -left; k <= right; k++)
					{
						int v = Wrap(val + k, fmod);
						if (v >= 1 && v < arr.Length) arr[v]++;
					}
				}
				else if (val < arr.Length) arr[val]++;
			}
		}

		// QFAPP_DIAG=1：每档「命中 k 期」有几条公式、累加了多少次数，以及最终的取档区间
		// （minHit~maxHit）。判定「本次分公式到底往累计里交了多少」就看这里：
		// 01.fan 347 期出问题时这一段是「0期:条=17,累计=17 1期:条=1,累计=1 minHit=0 maxHit=1」，
		// 而正确口径是 minHit=0 maxHit=0（源码 BaseData.cpp 28376-28377 只夹上界）。
		if (XyEnvFlag.On("QFAPP_DIAG"))
		{
			try
			{
				StringBuilder dbg = new StringBuilder("[fen2] effective=" + effective + " 分档:");
				for (int k = 0; k <= terms; k++)
				{
					if (perBucket[k] == 0 && tallyBucket[k].Count == 0) continue;
					long s = 0;
					foreach (KeyValuePair<int, int[]> kv in tallyBucket[k])
					{
						for (int v = 0; v < kv.Value.Length; v++) s += kv.Value[v];
					}
					dbg.Append(' ').Append(k).Append("期:条=").Append(perBucket[k])
						.Append(",累计=").Append(s);
				}
				dbg.Append(" minHit=").Append(minHit).Append(" maxHit=").Append(maxHit);
				System.Console.Error.WriteLine(dbg.ToString());
			}
			catch { }
		}

		// 落盘：每个命中档一个文件（原版 F%03d期.txt，超过 40000 字符会续写同一个文件）
		int wroteFiles = 0;
		int wroteLines = 0;
		string writeError = "";
		for (int k = 0; k <= terms; k++)
		{
			if (textBucket[k].Count == 0) continue;
			try
			{
				string path = Path.Combine(fenDir, "F" + k.ToString("000") + "期.txt");
				StringBuilder body = new StringBuilder();
				foreach (string line in textBucket[k])
				{
					body.Append(line).Append('\n');
					wroteLines++;
				}
				File.WriteAllBytes(path, new UTF8Encoding(false).GetBytes(body.ToString()));
				wroteFiles++;
			}
			catch (Exception ex)
			{
				writeError = ex.Message;
			}
		}

		StringBuilder sb = new StringBuilder();
		sb.AppendLine(title);
		sb.AppendLine(note);
		sb.Append("公式 ").Append(total).Append(" 条");
		if (sources.Count > 1) sb.Append("（").Append(sources.Count).Append(" 个库）");
		sb.Append("｜计算方式 ").Append(ModeText(mode).Length == 0 ? "普通" : ModeText(mode))
			.Append("｜界面公式类 ").Append(ClassName(cls)).Append("（模 ").Append(ModOf(cls)).Append("）")
			.Append("｜方向 ").Append(DirText(dir));
		if (mode == 2) sb.Append("｜区域 左").Append(left).Append(" 右").Append(right);
		// 期数口径（2026-12-10 统一）：统计窗口 = 基准期往前 terms 期（全是已开期），
		// 块头写目标期（基准 + 1）。
		sb.Append("｜统计 ").Append(terms).Append(" 期（基准 ").Append(PeriodLabel(rows[end]))
		  .Append(" 往前 ").Append(terms).Append(" 期，均为已开期）｜目标期 ").Append(XyFal.TargetQiB(rows, end));
		if (noSame > 0) sb.Append("｜排除相同 ").Append(noSame).Append(" 期公式");
		sb.AppendLine();

		sb.Append("分档区间 命中 ").Append(minHit).Append(" ~ ").Append(maxHit).Append(" 期；分档概览：");
		bool first = true;
		for (int k = 0; k <= terms; k++)
		{
			if (perBucket[k] == 0) continue;
			if (!first) sb.Append("｜");
			first = false;
			sb.Append(k).Append("期 ").Append(perBucket[k]).Append(" 条");
		}
		sb.AppendLine();
		sb.Append("分公式目录：").Append(fenDir)
			.Append("（写入 ").Append(wroteFiles).Append(" 个文件 / ").Append(wroteLines).Append(" 条公式")
			.Append(cleared ? "" : "；旧文件未能清理")
			.Append(writeError.Length > 0 ? "；写盘出错：" + writeError : "")
			.Append("）");
		sb.AppendLine();
		sb.AppendLine();

		int validCount = 0;
		for (int k = minHit; k <= maxHit; k++)
		{
			if (tallyBucket[k].Count == 0)
			{
				if (textBucket[k].Count > 0)
				{
					sb.Append("过去").Append(terms).Append("期命中").Append(k).Append("期的公式: ")
						.Append(textBucket[k].Count).Append(" 条（本档结果值不在 1..49 或未纳入统计区间，只落盘不统计）\n\n");
				}
				continue;
			}
			validCount += perBucket[k];

			if (showDetail && textBucket[k].Count > 0)
			{
				sb.Append("过去").Append(terms).Append("期命中").Append(k).Append("期的公式:\n");
				int shown = 0;
				foreach (string line in textBucket[k])
				{
					if (shown >= DetailPerBucket) break;
					sb.Append("  ").Append(line).Append('\n');
					shown++;
				}
				if (textBucket[k].Count > shown)
				{
					sb.Append("  …共 ").Append(textBucket[k].Count).Append(" 条，其余在 F")
						.Append(k.ToString("000")).Append("期.txt 里\n");
				}
				sb.Append('\n');
			}

			int dispCls;
			int dispMod;
			int[] disp = ToDisplayCounts(tallyBucket[k], baseYear, out dispCls, out dispMod);

			XyVerify.Row draw = (end + 1 < rows.Count) ? rows[end + 1] : null;
			// 块头期号 = 目标期（基准 end 的下一期）；FALS 与它同一期（28224-28227 同源）
			sb.Append(XyFal.TargetQiB(rows, end)).Append(",命中").Append(k).Append("期的")
				.Append(ModeText(mode)).Append("分公式结果:\n");
			sb.Append(DrawLine(rows[end])).Append('\n');
			if (draw != null) sb.Append(DrawLine(draw)).Append('\n');
			sb.Append("[FALS").Append(XyFal.OfBase(end).ToString("0000")).Append("]\n");
			sb.Append(StatsText(disp, dispMod, dispCls, baseYear, dir, draw, showMaCi));
			sb.Append('\n');
		}

		if (validCount == 0) sb.AppendLine("命中 " + minHit + " ~ " + maxHit + " 期的公式一条也没有。");
		sb.Append(terms).Append("期").Append(ModeText(mode)).Append("分公式,共").Append(total)
			.Append("条公式,").Append(validCount).Append("条有效\n");
		if (effective < total)
		{
			sb.Append("（另有 ").Append(total - effective).Append(" 条公式期数越界或重复被排除）\n");
		}
		return sb.ToString();
	}
}

// ============================================================================
// 16 个功能实现（分公式同时注册 "X(2)" 与 "X"：界面按 CleanName 查，说明书按带 (2) 的写法）
// ============================================================================

internal abstract class XyW3BatchFunc : IXyFunc
{
	private readonly string _name;
	private readonly int _mode;
	private readonly int _kind;   // 0 输入框, 1 文件, 2 目录

	protected XyW3BatchFunc(string name, int mode, int kind)
	{
		_name = name;
		_mode = mode;
		_kind = kind;
	}

	public string Name { get { return _name; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW3Impl.RunBatch(ctx, _name, _mode, _kind);
	}
}

internal abstract class XyW3FenFunc : IXyFunc
{
	private readonly string _name;
	private readonly int _mode;
	private readonly bool _file;

	protected XyW3FenFunc(string name, int mode, bool file)
	{
		_name = name;
		_mode = mode;
		_file = file;
	}

	public string Name { get { return _name; } }

	public string Run(XyFuncContext ctx)
	{
		return XyW3Impl.RunFen(ctx, _name, _mode, _file);
	}
}

/// <summary>窗口3 的调用包装：输入框 / 文件 / 目录三种取数方式。</summary>
internal static class XyW3Impl
{
	internal static string RunBatch(XyFuncContext ctx, string title, int mode, int kind)
	{
		XyFuncSet set = new XyFuncSet(ctx == null ? "" : ctx.Input);
		int fallback = XyW3Core.ClassOf(ctx);

		if (kind == 0)
		{
			int bad;
			XyFormulaSource src = new XyFormulaSource("输入框");
			src.Formulas.AddRange(XyW3Core.ParseFormulas(ctx == null ? "" : ctx.Input, fallback, out bad));
			if (src.Formulas.Count > XyW3Core.MaxFormulas)
			{
				src.Formulas.RemoveRange(XyW3Core.MaxFormulas, src.Formulas.Count - XyW3Core.MaxFormulas);
			}
			List<XyFormulaSource> sources = new List<XyFormulaSource>();
			sources.Add(src);
			string note = "数据来源：输入框公式 " + src.Formulas.Count + " 条"
				+ (bad > 0 ? "（跳过 " + bad + " 行无效）" : "");
			return XyW3Core.BatchReport(ctx, mode, title, sources, note, set, false);
		}

		if (kind == 1)
		{
			string arg = ctx == null ? "" : (set.Has("文件") ? set.Str("文件", "") : (ctx.ParamAText ?? ""));
			if (!XyGongshiIo.LooksLikePath(arg))
			{
				arg = set.Str("文件", "");
			}
			string path = XyGongshiIo.ResolvePath(arg);
			if (path.Length == 0)
			{
				return title + "\n参数A 里填公式库文件路径（.txt 或 .xyk）。\n"
					+ "本版可用的公式库：\n" + LibraryList();
			}
			if (!File.Exists(path))
			{
				return XyFuncStatus.Fail(title + "\n文件不存在：" + path + "\n本版可用的公式库：\n" + LibraryList());
			}
			int bad;
			List<XyRec> recs = XyGongshiIo.ReadFile(path, out bad);
			XyFormulaSource src = new XyFormulaSource(Path.GetFileName(path));
			foreach (XyRec r in recs)
			{
				FormulaParser.Formula f = XyW3Core.ToFormula(r);
				if (f != null) src.Formulas.Add(f);
			}
			List<XyFormulaSource> sources = new List<XyFormulaSource>();
			sources.Add(src);
			string note = "数据来源：文件 " + path + "（" + recs.Count + " 条记录"
				+ (bad > 0 ? "，跳过 " + bad + " 条无效" : "") + "）";
			return XyW3Core.BatchReport(ctx, mode, title, sources, note, set, false);
		}

		// 目录批量（MakeXy3NewMuluPiliang 27776）
		return RunDirBatch(ctx, title, mode, set);
	}

	/// <summary>目录批量：*.txt 先转 .xyk 到「批量过渡」，再并入同名 .xyk（同名只留一份）。</summary>
	private static string RunDirBatch(XyFuncContext ctx, string title, int mode, XyFuncSet set)
	{
		string arg = set.Has("目录") ? set.Str("目录", "") : (ctx == null ? "" : (ctx.ParamAText ?? ""));
		string dir = XyGongshiIo.ResolvePath(arg);
		if (dir.Length == 0) dir = XyGongshiIo.Dir("批量");
		if (!Directory.Exists(dir))
		{
			return XyFuncStatus.Fail(title + "\n目录不存在：" + dir + "\n本版可用的公式库：\n" + LibraryList());
		}

		string trans = XyGongshiIo.Dir("批量过渡");
		// 原版先清空过渡目录（27810 DeleteDirFile）
		try
		{
			foreach (string f in Directory.GetFiles(trans)) File.Delete(f);
		}
		catch
		{
		}

		List<string> names = new List<string>();
		int converted = 0;
		int copied = 0;
		try
		{
			// 1) *.txt → .xyk
			foreach (string f in Directory.GetFiles(dir, "*.txt"))
			{
				string name = Path.GetFileNameWithoutExtension(f);
				string des = Path.Combine(trans, name + ".xyk");
				// 原版 ZhuanhuanXyGsTxttoZyK(...,1)：认不出的行写一条 m_nType=-1 的空白记录，行数不变
				List<byte> bytes = new List<byte>();
				string text = XyGongshiIo.DecodeText(File.ReadAllBytes(f));
				foreach (string raw in text.Replace("\r", "").Split('\n'))
				{
					string line = raw.Trim();
					if (line.Length == 0) continue;
					XyRec rec;
					byte[] b;
					if (XyGongshiIo.TryParseText(line, out rec)) b = XyGongshiIo.ToBytes(rec);
					else b = XyGongshiIo.NullBytes();
					for (int i = 0; i < b.Length; i++) bytes.Add(b[i]);
				}
				File.WriteAllBytes(des, bytes.ToArray());
				if (!names.Contains(name))
				{
					names.Add(name);
					converted++;
				}
			}
			// 2) *.xyk 复制过来；目标已存在（同名 txt 已经转出同名 xyk）就不重复收（原版 CopyFile 失败即不计）
			foreach (string f in Directory.GetFiles(dir, "*.xyk"))
			{
				string name = Path.GetFileNameWithoutExtension(f);
				string des = Path.Combine(trans, name + ".xyk");
				if (File.Exists(des))
				{
					if (!names.Contains(name))
					{
						names.Add(name);
						copied++;
					}
					continue;
				}
				File.Copy(f, des, false);
				if (!names.Contains(name))
				{
					names.Add(name);
					copied++;
				}
			}
		}
		catch (Exception ex)
		{
			return XyFuncStatus.Fail(title + "\n目录处理失败：" + ex.Message);
		}

		if (names.Count == 0)
		{
			return XyFuncStatus.Fail("[" + dir + "]目录没有公式库文件。");
		}

		List<XyFormulaSource> sources = new List<XyFormulaSource>();
		int badTotal = 0;
		foreach (string name in names)
		{
			string path = Path.Combine(trans, name + ".xyk");
			int bad;
			List<XyRec> recs = XyGongshiIo.ReadFile(path, out bad);
			badTotal += bad;
			XyFormulaSource src = new XyFormulaSource(name);
			foreach (XyRec r in recs)
			{
				FormulaParser.Formula f = XyW3Core.ToFormula(r);
				if (f != null) src.Formulas.Add(f);
			}
			sources.Add(src);
		}

		string note = "数据来源：目录 " + dir + "（" + names.Count + " 个库：txt 转 " + converted
			+ " 个，xyk 并入 " + copied + " 个；过渡目录 " + trans
			+ (badTotal > 0 ? "；跳过 " + badTotal + " 条无效记录" : "") + "）";
		return XyW3Core.BatchReport(ctx, mode, title, sources, note, set, true);
	}

	internal static string RunFen(XyFuncContext ctx, string title, int mode, bool file)
	{
		XyFuncSet set = new XyFuncSet(ctx == null ? "" : ctx.Input);
		int fallback = XyW3Core.ClassOf(ctx);
		List<XyFormulaSource> sources = new List<XyFormulaSource>();
		string note;

		if (!file)
		{
			int bad;
			XyFormulaSource src = new XyFormulaSource("输入框");
			src.Formulas.AddRange(XyW3Core.ParseFormulas(ctx == null ? "" : ctx.Input, fallback, out bad));
			if (src.Formulas.Count > XyW3Core.MaxFormulas)
			{
				src.Formulas.RemoveRange(XyW3Core.MaxFormulas, src.Formulas.Count - XyW3Core.MaxFormulas);
			}
			sources.Add(src);
			note = "数据来源：输入框公式 " + src.Formulas.Count + " 条"
				+ (bad > 0 ? "（跳过 " + bad + " 行无效）" : "");
			return XyW3Core.FenReport(ctx, mode, title, sources, note, set);
		}

		// 文件分公式：路径可能写在「文件=」，也可能直接写在参数A（那时参数A 当路径用，命中下限取 0）
		string arg = set.Str("文件", "");
		if (arg.Length == 0 && ctx != null && XyGongshiIo.LooksLikePath(ctx.ParamAText)) arg = ctx.ParamAText;
		string path = XyGongshiIo.ResolvePath(arg);
		if (path.Length == 0)
		{
			return title + "\n参数A 里填公式库文件路径（.txt 或 .xyk）；命中区间用参数A/参数B 的数字填。\n"
				+ "本版可用的公式库：\n" + LibraryList();
		}
		if (!File.Exists(path))
		{
			return XyFuncStatus.Fail(title + "\n文件不存在：" + path + "\n本版可用的公式库：\n" + LibraryList());
		}
		int bad2;
		List<XyRec> recs = XyGongshiIo.ReadFile(path, out bad2);
		XyFormulaSource src2 = new XyFormulaSource(Path.GetFileName(path));
		foreach (XyRec r in recs)
		{
			FormulaParser.Formula f = XyW3Core.ToFormula(r);
			if (f != null) src2.Formulas.Add(f);
		}
		sources.Add(src2);
		note = "数据来源：文件 " + path + "（" + recs.Count + " 条记录"
			+ (bad2 > 0 ? "，跳过 " + bad2 + " 条无效" : "") + "）";
		return XyW3Core.FenReport(ctx, mode, title, sources, note, set);
	}

	internal static string LibraryList()
	{
		List<string> list = XyGongshiIo.SuggestLibraries(12);
		if (list.Count == 0) return "  （还没有公式库文件；先用窗口8「开始生成公式库」生成）";
		StringBuilder sb = new StringBuilder();
		foreach (string f in list) sb.Append("  ").Append(f).Append('\n');
		return sb.ToString();
	}
}

internal sealed class XyW3Batch : XyW3BatchFunc
{
	public XyW3Batch() : base("批量", 0, 0) { }
}

internal sealed class XyW3BatchQiuMo : XyW3BatchFunc
{
	public XyW3BatchQiuMo() : base("球模批量", 1, 0) { }
}

internal sealed class XyW3BatchQuYu : XyW3BatchFunc
{
	public XyW3BatchQuYu() : base("区域批量", 2, 0) { }
}

internal sealed class XyW3FileBatch : XyW3BatchFunc
{
	public XyW3FileBatch() : base("文件批量", 0, 1) { }
}

internal sealed class XyW3FileBatchQiuMo : XyW3BatchFunc
{
	public XyW3FileBatchQiuMo() : base("文件球模批量", 1, 1) { }
}

internal sealed class XyW3FileBatchQuYu : XyW3BatchFunc
{
	public XyW3FileBatchQuYu() : base("文件区域批量", 2, 1) { }
}

internal sealed class XyW3DirBatch : XyW3BatchFunc
{
	public XyW3DirBatch() : base("目录批量", 0, 2) { }
}

internal sealed class XyW3DirBatchQiuMo : XyW3BatchFunc
{
	public XyW3DirBatchQiuMo() : base("目录球模批量", 1, 2) { }
}

internal sealed class XyW3DirBatchQuYu : XyW3BatchFunc
{
	public XyW3DirBatchQuYu() : base("目录区域批量", 2, 2) { }
}

internal sealed class XyW3Fen : XyW3FenFunc
{
	public XyW3Fen() : base("分公式", 0, false) { }
}

internal sealed class XyW3FenQiuMo : XyW3FenFunc
{
	public XyW3FenQiuMo() : base("球模分公式", 1, false) { }
}

internal sealed class XyW3FenQuYu : XyW3FenFunc
{
	public XyW3FenQuYu() : base("区域分公式", 2, false) { }
}

internal sealed class XyW3FileFen : XyW3FenFunc
{
	public XyW3FileFen() : base("文件分公式", 0, true) { }
}

internal sealed class XyW3FileFenQiuMo : XyW3FenFunc
{
	public XyW3FileFenQiuMo() : base("球模文件分公式", 1, true) { }
}

internal sealed class XyW3FileFenQuYu : XyW3FenFunc
{
	public XyW3FileFenQuYu() : base("区域文件分公式", 2, true) { }
}

internal sealed class XyW3FenAlias : XyW3FenFunc
{
	public XyW3FenAlias() : base("分公式(2)", 0, false) { }
}

internal sealed class XyW3FenQiuMoAlias : XyW3FenFunc
{
	public XyW3FenQiuMoAlias() : base("球模分公式(2)", 1, false) { }
}

internal sealed class XyW3FenQuYuAlias : XyW3FenFunc
{
	public XyW3FenQuYuAlias() : base("区域分公式(2)", 2, false) { }
}

internal sealed class XyW3FileFenAlias : XyW3FenFunc
{
	public XyW3FileFenAlias() : base("文件分公式(2)", 0, true) { }
}

internal sealed class XyW3FileFenQiuMoAlias : XyW3FenFunc
{
	public XyW3FileFenQiuMoAlias() : base("球模文件分公式(2)", 1, true) { }
}

internal sealed class XyW3FileFenQuYuAlias : XyW3FenFunc
{
	public XyW3FileFenQuYuAlias() : base("区域文件分公式(2)", 2, true) { }
}

/// <summary>
/// 打开分公式目录 —— 原版 MakeXy3NewFenGongshi 28359 把每档写到 %sXY\分公式\F%03d期.txt，
/// 然后打开该目录。本版直接列目录里的真实文件和条数（没有文件管理器可弹）。
/// </summary>
internal sealed class XyW3OpenFenDir : IXyFunc
{
	public string Name { get { return "打开分公式目录"; } }

	public string Run(XyFuncContext ctx)
	{
		string dir = XyGongshiIo.Dir("分公式");
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("打开分公式目录");
		sb.Append("目录：").Append(dir).AppendLine();
		string[] files;
		try
		{
			files = Directory.GetFiles(dir, "F*期.txt");
		}
		catch (Exception ex)
		{
			sb.Append("读取目录失败：").Append(ex.Message).AppendLine();
			return sb.ToString();
		}
		Array.Sort(files, StringComparer.Ordinal);
		if (files.Length == 0)
		{
			sb.AppendLine("目录里还没有分公式结果。先跑「分公式(2)」（参数A=最小命中期数、参数B=最大）。");
			return sb.ToString();
		}
		sb.Append("共 ").Append(files.Length).AppendLine(" 个分档文件（F000期.txt = 零命中档）：");
		foreach (string f in files)
		{
			long size = 0;
			int lines = 0;
			try
			{
				FileInfo fi = new FileInfo(f);
				size = fi.Length;
				string text = Encoding.UTF8.GetString(File.ReadAllBytes(f));
				foreach (string raw in text.Replace("\r", "").Split('\n'))
				{
					if (raw.Trim().Length > 0) lines++;
				}
			}
			catch
			{
			}
			sb.Append("  ").Append(Path.GetFileName(f)).Append("  ").Append(lines)
				.Append(" 条  ").Append(size).AppendLine(" 字节");
		}
		return sb.ToString();
	}
}