using System;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 自定属性 / 自定参数的读取层（正常 368 条属性 + 108 条参数）。
///
/// 数据来源（按优先级，和逍遥同一口径）：
///   ① <c>&lt;XY根&gt;\自定属性.sh5</c> / <c>&lt;XY根&gt;\自定参数.ca5</c>
///      —— 逍遥就认这两个文件（1232 / 720 字节定长记录），iOS 的 XY 根是 Documents\XY，
///      电脑版是 exe 旁的 XY\。XY 里有就用它，**哪怕条数比内置的少**（用户自己放的文件优先）。
///      条数 = 文件长度 / 单条长度，除不尽或结构不对就报错、这半边整份不用；
///   ② 程序集内嵌的 属性.json / 参数.json（Resources\Raw\qf\ 下那两份，csproj 以 EmbeddedResource 打包）；
///   ③ 应用包内文件 qf/属性.json（电脑版是 exe 旁的 Raw\qf\）；
///   ④ 内置生成表 XyTables（同一份 JSON 的编译期常量，永远可用）。
/// ①②③④ 的每半边要么整份生效要么整份回退，不会半份生效；当前用的是哪份见
/// <see cref="Source"/> / <see cref="LoadState"/> / <see cref="SummaryLine"/>。
///
/// 约定（已核验）：
///   · segments 每条 50 格，下标 = 号码 0..49，0 是空位
///   · bianHuan = 0 的属性只有 1 段（固定）
///   · bianHuan = 1 的属性有 12 段，第 0 段 = 鼠年，逐年 +1 平移
///   · 属性取值 1..mo，对应 AttrValueName 里该类自己的值名
///   · 自定属性类下标 = 25 + 第几条；自定参数 id = 第几条（都按所读文件的顺序顺延）
/// </summary>
public static class XyAttr
{
	/// <summary>csproj 里给 属性.json / 参数.json 指定的 EmbeddedResource LogicalName。</summary>
	public const string AttrResName = "Xy.AttrTable.json";
	public const string ParamResName = "Xy.ParamTable.json";

	/// <summary>应用包内相对路径（MauiAsset 的 LogicalName / 电脑版 Raw 目录下的相对路径）。</summary>
	public const string AttrAssetName = "qf/属性.json";
	public const string ParamAssetName = "qf/参数.json";

	private static readonly object Sync = new object();
	private static XyAttrData _data;
	private static string _state = "";

	/// <summary>当前表（首次访问时按 ①→②→③ 解析一次）。</summary>
	public static XyAttrData Data
	{
		get
		{
			XyAttrData d = _data;
			if (d != null) return d;
			lock (Sync)
			{
				if (_data == null) _data = Resolve();
				return _data;
			}
		}
	}

	/// <summary>数据来源：file:XY\自定属性.sh5 / json:embedded / json:package / json:file:… / builtin。</summary>
	public static string Source { get { return Data.Source; } }

	/// <summary>
	/// 界面上显示的一行（「关于」页用）：
	/// <c>自定属性 368 条 / 自定参数 108 条（来自 XY\自定属性.sh5）</c>
	/// 两边来源不同就分别标出来（例如属性用 sh5、参数回退内置 JSON）。
	/// </summary>
	public static string SummaryLine
	{
		get
		{
			XyAttrData d = Data;
			string a = string.IsNullOrEmpty(d.AttrFrom) ? "内置 JSON" : d.AttrFrom;
			string p = string.IsNullOrEmpty(d.ParamFrom) ? a : d.ParamFrom;
			// 两个文件在同一个目录（正常情况都是 XY\）时只报属性那份，和逍遥的说法一致：
			//   自定属性 368 条 / 自定参数 108 条（来自 XY\自定属性.sh5）
			string src;
			if (string.Equals(a, p, StringComparison.Ordinal) || SameDir(a, p)) src = a;
			else src = a + " / " + p;
			return "自定属性 " + d.AttrCount + " 条 / 自定参数 " + d.ParamCount + " 条（来自 " + src + "）";
		}
	}

	private static bool SameDir(string a, string b)
	{
		if (string.IsNullOrEmpty(a) || string.IsNullOrEmpty(b)) return false;
		try
		{
			string da = Path.GetDirectoryName(a) ?? "";
			string db = Path.GetDirectoryName(b) ?? "";
			return da.Length > 0 && string.Equals(da, db, StringComparison.OrdinalIgnoreCase);
		}
		catch
		{
			return false;
		}
	}

	/// <summary>数据来源的详细说明（绝对路径、回退原因都在里面），自检/排查用。</summary>
	public static string LoadState
	{
		get
		{
			XyAttrData d = Data;
			return _state;
		}
	}

	/// <summary>丢掉已解析的表，下次访问重新按「XY 的 sh5/ca5 → 内嵌 JSON → 包内 JSON → 内置表」解析。</summary>
	public static void Reload()
	{
		lock (Sync)
		{
			_data = null;
			_state = "";
			_allNames = null;
		}
	}

	/// <summary>
	/// 直接从两个 JSON 文件装上表（校验台架/导入用）。返回 false 时 message 说明原因，当前表不变。
	/// </summary>
	public static bool TryLoadFromFiles(string attrJsonPath, string paramJsonPath, out string message)
	{
		try
		{
			if (!File.Exists(attrJsonPath)) { message = "找不到 " + attrJsonPath; return false; }
			if (!File.Exists(paramJsonPath)) { message = "找不到 " + paramJsonPath; return false; }
			string aj = File.ReadAllText(attrJsonPath, new UTF8Encoding(false, true));
			string pj = File.ReadAllText(paramJsonPath, new UTF8Encoding(false, true));
			XyAttrData d = XyAttrData.FromJson(aj, pj, "json:file:" + attrJsonPath);
			d.AttrFrom = XyAttrFile.DisplayPath(attrJsonPath);
			d.ParamFrom = XyAttrFile.DisplayPath(paramJsonPath);
			lock (Sync)
			{
				_data = d;
				_state = "已从文件装入 " + attrJsonPath;
			}
			message = "属性 " + d.AttrCount + " 条 / 参数 " + d.ParamCount + " 条";
			return true;
		}
		catch (Exception ex)
		{
			message = ex.Message;
			return false;
		}
	}

	private static XyAttrData Resolve()
	{
		StringBuilder why = new StringBuilder();

		// 数据源优先级（和逍遥同一口径）：
		//   ① <XY根>\自定属性.sh5 / 自定参数.ca5 —— XY 里有就用它，优先于内置 JSON；
		//   ② 内嵌/包内 属性.json、参数.json；③ 内置 XyTables。
		// 每一半（属性 / 参数）各自整份生效或整份回退，不会半份生效。
		string apath = "";
		string ppath = "";
		try { apath = XyAttrFile.InstalledAttrPath(); } catch { apath = ""; }
		try { ppath = XyAttrFile.InstalledParamPath(); } catch { ppath = ""; }

		XyAttrData d = new XyAttrData();
		d.SegLen = XyTables.SegLen;
		bool attrOk = false;
		bool paramOk = false;
		string alabel = "";
		string plabel = "";

		if (apath.Length > 0)
		{
			byte[] bytes = ReadBytes(apath, why, XyAttrFile.AttrFileName);
			string e = "";
			if (bytes != null && XyAttrFile.TryFillAttrs(d, bytes, out e))
			{
				attrOk = true;
				alabel = XyAttrFile.DisplayPath(apath);
				why.Append("自定属性 ").Append(d.AttrCount).Append(" 条（").Append(alabel).Append("）；");
			}
			else
			{
				why.Append("XY 的 ").Append(XyAttrFile.AttrFileName).Append(" 不能用（").Append(e).Append("），属性回退内置；");
			}
		}

		if (ppath.Length > 0)
		{
			byte[] bytes = ReadBytes(ppath, why, XyAttrFile.ParamFileName);
			string e = "";
			if (bytes != null && XyAttrFile.TryFillParams(d, bytes, out e))
			{
				paramOk = true;
				plabel = XyAttrFile.DisplayPath(ppath);
				why.Append("自定参数 ").Append(d.ParamCount).Append(" 条（").Append(plabel).Append("）；");
			}
			else
			{
				why.Append("XY 的 ").Append(XyAttrFile.ParamFileName).Append(" 不能用（").Append(e).Append("），参数回退内置；");
			}
		}

		// 缺了哪一半才去解析内置 JSON / 内置表（都在时一次都不用解析，启动更快）
		if (!attrOk || !paramOk)
		{
			StringBuilder whyBuiltin = new StringBuilder();
			XyAttrData baseTable = ResolveBuiltin(whyBuiltin);
			if (!attrOk)
			{
				d.AttrName = baseTable.AttrName;
				d.AttrMo = baseTable.AttrMo;
				d.AttrBianHuan = baseTable.AttrBianHuan;
				d.AttrSegCount = baseTable.AttrSegCount;
				d.AttrSegOffset = baseTable.AttrSegOffset;
				d.AttrSegments = baseTable.AttrSegments;
				d.AttrValueOffset = baseTable.AttrValueOffset;
				d.AttrValueName = baseTable.AttrValueName;
				alabel = SourceLabel(baseTable.Source);
			}
			if (!paramOk)
			{
				d.ParamName = baseTable.ParamName;
				d.ParamMo = baseTable.ParamMo;
				d.ParamPosName = baseTable.ParamPosName;
				d.ParamSegments = baseTable.ParamSegments;
				plabel = SourceLabel(baseTable.Source);
			}
			d.Source = (attrOk ? "file:" + apath : baseTable.Source);
			if (attrOk != paramOk) d.Source += " + " + (paramOk ? "file:" + ppath : baseTable.Source);
			why.Append(whyBuiltin.ToString());
		}
		else
		{
			d.Source = "file:" + apath + " + file:" + ppath;
		}

		d.AttrFrom = alabel;
		d.ParamFrom = plabel;
		_state = why.ToString();
		return d;
	}

	/// <summary>原来的 ①内嵌 JSON → ②包内 JSON → ③内置表；作为「XY 里没装文件」时的那半边。</summary>
	private static XyAttrData ResolveBuiltin(StringBuilder why)
	{
		// 内嵌 JSON（iOS/电脑版都有，打包进程序集，最稳）
		string aj = XyAttrData.ReadEmbedded(AttrResName);
		string pj = XyAttrData.ReadEmbedded(ParamResName);
		if (aj != null && pj != null)
		{
			try
			{
				XyAttrData d = XyAttrData.FromJson(aj, pj, "json:embedded");
				why.Append("内嵌 ").Append(AttrResName).Append(" / ").Append(ParamResName)
					.Append(" → 属性 ").Append(d.AttrCount).Append(" 条、参数 ").Append(d.ParamCount).Append(" 条；");
				return d;
			}
			catch (Exception ex)
			{
				why.Append("内嵌 JSON 解析失败（").Append(ex.Message).Append("）；");
			}
		}
		else
		{
			why.Append("程序集里没有内嵌 ").Append(AttrResName).Append('/').Append(ParamResName).Append("；");
		}

		// 应用包内的 qf/属性.json（电脑版 exe 旁的 Raw\qf\，或 iOS 的 MauiAsset）
		aj = XyAttrData.ReadPackageFile(AttrAssetName);
		pj = XyAttrData.ReadPackageFile(ParamAssetName);
		if (aj != null && pj != null)
		{
			try
			{
				XyAttrData d = XyAttrData.FromJson(aj, pj, "json:package:" + AttrAssetName);
				why.Append("包内 ").Append(AttrAssetName).Append(" / ").Append(ParamAssetName)
					.Append(" → 属性 ").Append(d.AttrCount).Append(" 条、参数 ").Append(d.ParamCount).Append(" 条；");
				return d;
			}
			catch (Exception ex)
			{
				why.Append("包内 JSON 解析失败（").Append(ex.Message).Append("）；");
			}
		}
		else
		{
			why.Append("包内找不到 ").Append(AttrAssetName).Append('/').Append(ParamAssetName).Append("；");
		}

		// 兜底：内置生成表
		why.Append("回退到内置 XyTables（属性 ").Append(XyTables.AttrCount).Append(" 条、参数 ").Append(XyTables.ParamCount).Append(" 条）");
		return XyAttrData.Builtin();
	}

	/// <summary>读 XY 里的二进制表；失败把原因写进 why，返回 null。</summary>
	private static byte[] ReadBytes(string path, StringBuilder why, string what)
	{
		try
		{
			byte[] b = File.ReadAllBytes(path);
			if (b == null || b.Length == 0)
			{
				why.Append("XY 的 ").Append(what).Append(" 是空文件，");
				return null;
			}
			return b;
		}
		catch (Exception ex)
		{
			why.Append("读 ").Append(what).Append(" 失败（").Append(ex.Message).Append("），");
			return null;
		}
	}

	/// <summary>把 <see cref="Source"/> 的机器串翻成界面上好看的说法。</summary>
	private static string SourceLabel(string source)
	{
		if (string.IsNullOrEmpty(source)) return "内置 JSON";
		if (source == "builtin") return "内置表";
		if (source.StartsWith("json:embedded", StringComparison.Ordinal)) return "内置 JSON";
		if (source.StartsWith("json:package", StringComparison.Ordinal)) return "内置 JSON";   // 同一批字节，不区分嵌在哪
		if (source.StartsWith("json:file:", StringComparison.Ordinal)) return XyAttrFile.DisplayPath(source.Substring("json:file:".Length));
		if (source.StartsWith("file:", StringComparison.Ordinal)) return XyAttrFile.DisplayPath(source.Substring("file:".Length));
		return source;
	}

	/// <summary>年份桶：0=鼠年，1=牛年 … 11=猪年（2020 鼠年 → 0）。</summary>
	public static int YearBucket(int year) => ((year - 2020) % 12 + 12) % 12;

	public static int Count => Data.AttrCount;

	public static string Name(int attr) => Data.AttrName[attr];

	public static int Mo(int attr) => Data.AttrMo[attr];

	public static bool IsYearVarying(int attr) => Data.AttrBianHuan[attr] != 0;

	/// <summary>某属性在某号码上的取值（1..mo；0 表示该号码无值）。</summary>
	public static int Value(int attr, int ball, int year)
	{
		XyAttrData d = Data;
		if (attr < 0 || attr >= d.AttrCount) return 0;
		if (ball < 0 || ball >= d.SegLen) return 0;
		int seg = d.AttrSegCount[attr] == 1 ? 0 : YearBucket(year);
		int idx = d.AttrSegOffset[attr] + seg * d.SegLen + ball;
		return d.AttrSegments[idx];
	}

	/// <summary>把取值翻成值名（如 天地肖 的 天肖/地肖）。</summary>
	public static string ValueName(int attr, int value)
	{
		XyAttrData d = Data;
		if (value <= 0 || attr < 0 || attr >= d.AttrCount) return "—";
		int off = d.AttrValueOffset[attr];
		int end = d.AttrValueOffset[attr + 1];
		int idx = off + value - 1;
		return idx < end ? d.AttrValueName[idx] : "—";
	}

	/// <summary>按名字找属性下标（找不到 -1）。</summary>
	public static int IndexOf(string name)
	{
		XyAttrData d = Data;
		for (int i = 0; i < d.AttrCount; i++)
		{
			if (string.Equals(d.AttrName[i], name, StringComparison.Ordinal)) return i;
		}
		return -1;
	}

	// ---------- 自定参数（108 条，固定，不分年） ----------

	public static int ParamCount => Data.ParamCount;

	public static string ParamName(int param) => Data.ParamName[param];

	public static int ParamMo(int param) => Data.ParamMo[param];

	/// <summary>参数在某位置的取值：pos 0..5 = 一~六，6 = 特。</summary>
	public static int ParamValue(int param, int pos, int ball)
	{
		XyAttrData d = Data;
		if (param < 0 || param >= d.ParamCount) return 0;
		if (ball < 0 || ball >= d.SegLen) return 0;
		return d.ParamSegments[param * d.SegLen + ball];
	}

	/// <summary>参数某位置的显示名（如下标 0 的「一半头」）。</summary>
	public static string ParamPosName(int param, int pos)
	{
		XyAttrData d = Data;
		if (param < 0 || param >= d.ParamCount) return "";
		return d.ParamPosName[param * 7 + pos];
	}

	/// <summary>
	/// 扩展池条目（AllNames 下标，形如 属性×7 + 位置）的模数。
	/// 368 属性各用自己的 mo；108 参数同理。原版「属性决定结果模数」。
	/// </summary>
	public static int ModOfItem(int id)
	{
		XyAttrData d = Data;
		if (id < 0) return 49;
		int a = id / 7;
		if (a < d.AttrCount) return d.AttrMo[a];
		int q = a - d.AttrCount;
		if (q < d.ParamCount) return d.ParamMo[q];
		return 49;
	}

	// ---------- 组合成「属性 × 7 位置」的名字表 ----------

	private static readonly string[] CnPos = { "一", "二", "三", "四", "五", "六", "特" };

	private static string[] _allNames;

	/// <summary>
	/// 全部可选名字：368 属性 × 7 位置 + 108 参数 × 7 位置 = 3332 条。
	/// 命名形如「天地肖-一」「半头-特」。
	/// </summary>
	public static string[] AllNames
	{
		get
		{
			if (_allNames != null) return _allNames;
			XyAttrData d = Data;
			string[] arr = new string[(d.AttrCount + d.ParamCount) * 7];
			int k = 0;
			for (int a = 0; a < d.AttrCount; a++)
			{
				for (int p = 0; p < 7; p++) arr[k++] = d.AttrName[a] + "-" + CnPos[p];
			}
			for (int q = 0; q < d.ParamCount; q++)
			{
				for (int p = 0; p < 7; p++) arr[k++] = d.ParamName[q] + "-" + CnPos[p];
			}
			_allNames = arr;
			return arr;
		}
	}

	/// <summary>
	/// 算一期的全部扩展取值，下标与 AllNames 对齐。
	/// balls 为落球序 6 平码 + 特码；sizeOrder=true 时平码先升序（D 类公式）。
	/// </summary>
	public static int[] Values(int[] balls, bool sizeOrder, int year)
	{
		XyAttrData d = Data;
		int[] flat = new int[6];
		Array.Copy(balls, flat, 6);
		if (sizeOrder) Array.Sort(flat);

		int[] arr = new int[AllNames.Length];
		int k = 0;
		for (int a = 0; a < d.AttrCount; a++)
		{
			for (int p = 0; p < 7; p++)
			{
				int ball = p < 6 ? flat[p] : balls[6];
				arr[k++] = Value(a, ball, year);
			}
		}
		for (int q = 0; q < d.ParamCount; q++)
		{
			for (int p = 0; p < 7; p++)
			{
				int ball = p < 6 ? flat[p] : balls[6];
				arr[k++] = ParamValue(q, p, ball);
			}
		}
		return arr;
	}
}
