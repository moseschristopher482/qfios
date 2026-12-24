using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

/// <summary>
/// 逍遥的「自定属性.sh5」/「自定参数.ca5」—— 定长记录二进制表，**路径和逍遥一模一样**：
///   &lt;XY根&gt;\自定属性.sh5   每条 1232 字节（源码 XYSHUXING_RECORD2，BaseData.h:335）
///   &lt;XY根&gt;\自定参数.ca5   每条 720 字节（源码 XYCANSHU_RECORD2，BaseData.h:310）
/// iOS 的 XY 根 = Documents\XY；电脑版（XBXY）= exe 旁的 XY\；逍遥 = ...\新澳\XY（--xy 指过去即可）。
///
/// 首次启动：XY 里没有这两个文件，就把 App 包内置的那份（Resources\Raw\qf\ 下同名文件）
/// 复制过去；**已经有了就一个字都不动** —— 用户自己放的文件永远优先，哪怕更旧、条数更少。
/// 「安装（落地）」和「读取优先级」是两件事：落地只补缺，读取永远以 XY 里的那份为准。
///
/// 记录结构（全 char 无填充；名字是本机代码页，实测 GBK，不是 UTF-8）：
///   自定属性 1232 = 值名 50×12(600) + 12段×50格(600) + 属性名[28] + 保留1 + 年变 + 模 + 保留2
///   自定参数  720 = 模(int32) + 参数名[28] + 12段×50格(600) + 位置名 7×12(84) + 4 字节保留
/// 年变标志 = 0 只有 1 段（固定）；≠ 0 有 12 段（第 0 段 = 鼠年，逐年 +1 平移），与内置 JSON 同构。
/// 参数不分年，只取第 0 段（后 11 段实测全是 0）。
///
/// 已对拍：这两份真文件按上面的偏移解析出来，和内置 属性.json / 参数.json **逐格完全一致**
/// （368 条属性名字/模/年变/值名/segments、108 条参数全部相同），所以「换成 sh5 读」不会改变任何计算结果。
///
/// 条数 = 文件长度 / 单条长度；除不尽就报错、整份不用（回退内置 JSON），绝不按半条瞎读。
/// </summary>
public static class XyAttrFile
{
	public const string AttrFileName = "自定属性.sh5";
	public const string ParamFileName = "自定参数.ca5";

	/// <summary>
	/// 落地目标根目录（不写就落到 XyDirs.Root）。电脑版把 XY 根指向逍遥目录时，
	/// 这里指回本程序自己的 XY\，免得往逍遥目录里写文件。
	/// </summary>
	public static string InstallRoot;

	/// <summary>false = 一律不落地（--readonly 时用，保证不写盘）。</summary>
	public static bool InstallAllowed = true;

	/// <summary>App 包内置的相对路径（iOS = MauiAsset LogicalName，电脑版 = exe 旁 Raw\ 下的相对路径）。</summary>
	public const string AttrAssetName = "qf/" + AttrFileName;
	public const string ParamAssetName = "qf/" + ParamFileName;

	/// <summary>sizeof(XYSHUXING_RECORD2) = 50*12 + 600 + 28 + 4。</summary>
	public const int AttrRecordSize = 1232;

	/// <summary>sizeof(XYCANSHU_RECORD2) = 4 + 28 + 600 + 7*12 + 4。</summary>
	public const int ParamRecordSize = 720;

	/// <summary>记录里号码格数的固定长度（号码 0..49，0 是空位）。</summary>
	private const int SegLen = 50;

	/// <summary>年变属性固定 12 段（鼠年…猪年）。</summary>
	private const int SegRows = 12;

	/// <summary>参数固定 7 个位置名（一~六 + 特）。</summary>
	private const int ParamPosCount = 7;

	/// <summary>最近一次「落地」的说明（界面上排查用）。</summary>
	public static string LastInstallInfo { get; private set; } = "";

	/// <summary>包内就不存在的资源：记下来别再反复去读（偶尔某平台读不到也不必每次都试）。</summary>
	private static readonly HashSet<string> MissingAssets = new HashSet<string>();

	private static readonly object InstallGate = new object();

	// ---------------- 落地（首次启动把包内的复制到 XY） ----------------

	/// <summary>
	/// 把包内置的 自定属性.sh5 / 自定参数.ca5 复制到 &lt;XY根&gt;\ 下（缺哪个补哪个）。
	/// 已存在的一律不覆盖 —— 用户自己放的文件优先。幂等、不抛异常，返回一句说明（没动静就是 ""）。
	/// </summary>
	public static string EnsureInstalled()
	{
		if (!InstallAllowed) return "";
		lock (InstallGate)
		{
			StringBuilder log = new StringBuilder();
			bool installed = false;
			installed |= InstallOne(AttrFileName, AttrAssetName, AttrRecordSize, log);
			// 自定参数.ca5 不再「落地」：源码的参数空间 g_nXyCanshuTotal = 81 + 该文件条数×7
			// （BaseData.cpp 59788/59848），文件不存在就是 81。包内置的 108 条只是界面参数库
			// （内置 参数.json 同名同内容，XyAttr 会自动回退过去），把它写进用户的 XY 会凭空
			// 把参数空间撑到 837，.fan 参数表里 >=81 的勾选就变成有效参数，与电脑端不一致
			// （49码排列模型/杀一尾 实测：电脑端 81 参数 → 1157/91，我们 837 → 10000/31779）。
			// 用户自己导入的 自定参数.ca5 仍然照读，条数按文件真实记录数算（见 MxyEngine.CanshuMax）。
			string info = log.ToString();
			if (info.Length > 0) LastInstallInfo = info;
			if (installed)
			{
				// 表/条数都是懒加载缓存：刚落地就得让它们重扫，否则本次启动还按「没装」算。
				try { XyInstalledAttr.Reload(); } catch { }
				try { XyAttr.Reload(); } catch { }
			}
			return info;
		}
	}

	/// <summary>补一个文件；返回 true 表示这次真的写入了（调用方据此清缓存）。</summary>
	private static bool InstallOne(string fileName, string assetName, int recSize, StringBuilder log)
	{
		string target;
		try
		{
			string root = string.IsNullOrEmpty(InstallRoot) ? XyDirs.Root : InstallRoot;
			if (string.IsNullOrEmpty(root)) return false;
			target = Path.Combine(root, "配置", fileName);
		}
		catch
		{
			return false;
		}
		try
		{
			if (File.Exists(target)) return false;      // 用户放的就不要动
		}
		catch
		{
			return false;
		}
		if (MissingAssets.Contains(assetName)) return false;

		byte[] bytes = ReadAsset(assetName);
		if (bytes == null || bytes.Length < recSize)
		{
			MissingAssets.Add(assetName);
			log.Append("包内没有可用的 ").Append(assetName).Append("；");
			return false;
		}
		if (bytes.Length % recSize != 0)
		{
			log.Append("包内 ").Append(assetName).Append(" 长度 ").Append(bytes.Length)
				.Append(" 不是 ").Append(recSize).Append(" 的整数倍，不落地；");
			return false;
		}
		try
		{
			string dir = Path.GetDirectoryName(target);
			if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
			File.WriteAllBytes(target, bytes);
			log.Append("已落地 ").Append(fileName).Append("（").Append(bytes.Length / recSize).Append(" 条）；");
			return true;
		}
		catch (Exception ex)
		{
			log.Append("落地 ").Append(fileName).Append(" 失败：").Append(ex.Message).Append("；");
			return false;
		}
	}

	/// <summary>读包内资源（iOS = MauiAsset；电脑版 = Raw\ 目录）。同步等异步容易死锁，包一层 Task.Run。</summary>
	private static byte[] ReadAsset(string name)
	{
		try
		{
			using (Stream s = PackageAsset.Open(name))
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

	// ---------------- 找文件（XY 根 / 方案自带属性库） ----------------

	/// <summary>实际要读的 自定属性.sh5 路径（方案自带的优先，其次 XY 根）；没有返回 ""。</summary>
	public static string InstalledAttrPath()
	{
		try { return XyInstalledAttr.InstalledPath(AttrFileName); }
		catch { return ""; }
	}

	/// <summary>实际要读的 自定参数.ca5 路径；没有返回 ""。</summary>
	public static string InstalledParamPath()
	{
		try { return XyInstalledAttr.InstalledPath(ParamFileName); }
		catch { return ""; }
	}

	/// <summary>界面上显示的路径：相对「XY 的上一级」，也就是 <c>XY\自定属性.sh5</c>（和逍遥说法一致）。</summary>
	public static string DisplayPath(string path)
	{
		if (string.IsNullOrEmpty(path)) return "";
		try
		{
			string root = XyDirs.Root;
			string parent = string.IsNullOrEmpty(root) ? "" : Path.GetDirectoryName(root.TrimEnd('\\', '/'));
			if (!string.IsNullOrEmpty(parent))
			{
				string rel = Path.GetRelativePath(Path.GetFullPath(parent), Path.GetFullPath(path));
				if (!rel.StartsWith("..", StringComparison.Ordinal)) return rel.Replace('/', '\\');
			}
			return Path.GetFileName(path);
		}
		catch
		{
			return path;
		}
	}

	// ---------------- 解析 .sh5 → 属性半边 ----------------

	/// <summary>
	/// 把 自定属性.sh5 的字节填进 d 的 Attr* 字段。任何结构问题都返回 false 并给出原因
	/// （调用方据此整份回退内置 JSON，绝不半份生效）。属性类下标一律 = 25 + 第几条。
	/// </summary>
	public static bool TryFillAttrs(XyAttrData d, byte[] b, out string why)
	{
		why = "";
		if (d == null) { why = "目标表为空"; return false; }
		if (b == null) { why = "内容为空"; return false; }
		if (b.Length % AttrRecordSize != 0)
		{
			why = "长度 " + b.Length + " 不是 " + AttrRecordSize + " 的整数倍";
			return false;
		}
		int n = b.Length / AttrRecordSize;
		if (n <= 0) { why = "一条记录都没有"; return false; }

		string[] names = new string[n];
		byte[] mos = new byte[n];
		byte[] bian = new byte[n];
		byte[] segCnt = new byte[n];
		int[] segOff = new int[n];
		int[] valOff = new int[n + 1];
		List<byte> segs = new List<byte>(n * SegLen);
		List<string> valNames = new List<string>(n * 4);

		for (int i = 0; i < n; i++)
		{
			int off = i * AttrRecordSize;
			string name = DecodeName(b, off + 1200, 28);
			if (name.Length == 0) { why = "第 " + (i + 1) + " 条属性没有名字"; return false; }
			int mo = b[off + 1230];
			if (mo < 1 || mo > 49) { why = "属性「" + name + "」的模数 " + mo + " 越界（应 1..49）"; return false; }
			bool year = b[off + 1229] != 0;
			int rows = year ? SegRows : 1;

			names[i] = name;
			mos[i] = (byte)mo;
			bian[i] = (byte)(year ? 1 : 0);
			segCnt[i] = (byte)rows;
			segOff[i] = segs.Count;
			valOff[i] = valNames.Count;

			// +0 值名：50 个 12 字节定长（只有前 mo 个有内容）
			for (int v = 0; v < mo; v++)
			{
				string vn = DecodeName(b, off + v * 12, 12);
				if (vn.Length == 0)
				{
					why = "属性「" + name + "」第 " + (v + 1) + " 个值名为空";
					return false;
				}
				valNames.Add(vn);
			}
			// +600 段表：12 段 × 50 格（固定属性只有第 0 段有效，后 11 段是 0）
			for (int r = 0; r < rows; r++)
			{
				int rowOff = off + 600 + r * SegLen;
				for (int k = 0; k < SegLen; k++)
				{
					byte cell = b[rowOff + k];
					if (cell > mo)
					{
						why = "属性「" + name + "」第 " + (r + 1) + " 段第 " + k + " 格取值 " + cell + " 越界（模 " + mo + "）";
						return false;
					}
					segs.Add(cell);
				}
			}
		}
		valOff[n] = valNames.Count;

		d.SegLen = SegLen;
		d.AttrName = names;
		d.AttrMo = mos;
		d.AttrBianHuan = bian;
		d.AttrSegCount = segCnt;
		d.AttrSegOffset = segOff;
		d.AttrSegments = segs.ToArray();
		d.AttrValueOffset = valOff;
		d.AttrValueName = valNames.ToArray();
		return true;
	}

	// ---------------- 解析 .ca5 → 参数半边 ----------------

	/// <summary>
	/// 把 自定参数.ca5 的字节填进 d 的 Param* 字段。参数 id 按文件顺序 0,1,2…（「顺延」），
	/// 名字 + 7 个位置名 + 第 0 段 50 格。结构不对整份不用。
	/// </summary>
	public static bool TryFillParams(XyAttrData d, byte[] b, out string why)
	{
		why = "";
		if (d == null) { why = "目标表为空"; return false; }
		if (b == null) { why = "内容为空"; return false; }
		if (b.Length % ParamRecordSize != 0)
		{
			why = "长度 " + b.Length + " 不是 " + ParamRecordSize + " 的整数倍";
			return false;
		}
		int n = b.Length / ParamRecordSize;
		if (n <= 0) { why = "一条记录都没有"; return false; }

		string[] names = new string[n];
		byte[] mos = new byte[n];
		string[] posNames = new string[n * ParamPosCount];
		byte[] segs = new byte[n * SegLen];

		for (int i = 0; i < n; i++)
		{
			int off = i * ParamRecordSize;
			int mo = BitConverter.ToInt32(b, off);
			string name = DecodeName(b, off + 4, 28);
			if (name.Length == 0) { why = "第 " + (i + 1) + " 条参数没有名字"; return false; }
			if (mo < 1 || mo > 49) { why = "参数「" + name + "」的模数 " + mo + " 越界（应 1..49）"; return false; }

			names[i] = name;
			mos[i] = (byte)mo;

			// +632 位置名：7 个 12 字节定长（一~六 + 特）
			for (int p = 0; p < ParamPosCount; p++)
			{
				string pn = DecodeName(b, off + 632 + p * 12, 12);
				if (pn.Length == 0)
				{
					why = "参数「" + name + "」第 " + (p + 1) + " 个位置名为空";
					return false;
				}
				posNames[i * ParamPosCount + p] = pn;
			}
			// +32 值表：只取第 0 段（参数不分年）
			for (int k = 0; k < SegLen; k++)
			{
				byte cell = b[off + 32 + k];
				if (cell > mo)
				{
					why = "参数「" + name + "」第 " + k + " 格取值 " + cell + " 越界（模 " + mo + "）";
					return false;
				}
				segs[i * SegLen + k] = cell;
			}
		}

		d.SegLen = SegLen;
		d.ParamName = names;
		d.ParamMo = mos;
		d.ParamPosName = posNames;
		d.ParamSegments = segs;
		return true;
	}

	// ---------------- 名字解码 ----------------

	private static Encoding _gbk;

	/// <summary>定长 char[] 名字按本机代码页（GBK）解码，取到第一个 \0 为止。</summary>
	private static string DecodeName(byte[] b, int off, int len)
	{
		if (b == null || off < 0 || off >= b.Length) return "";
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
