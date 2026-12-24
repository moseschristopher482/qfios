using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.Json;

namespace QFApp.Services;

/// <summary>
/// 「数据大师 APK」里 assets/xy/属性.json + 参数.json 的读取层（368 条自定属性 + 108 条自定参数）。
///
/// 结构与 XyTables（编译期生成的同源表）完全同构，XyAttr 只认这一份结构：
///   AttrName[i] / AttrMo[i] / AttrBianHuan[i] / AttrSegCount[i] / AttrSegOffset[i]
///   AttrSegments[AttrSegOffset[i] + 段 * SegLen + 号码] = 取值 1..mo（号码 1..49）
///   AttrValueOffset[i] / AttrValueName[AttrValueOffset[i] + 取值 - 1] = 值名
///   ParamName[q] / ParamMo[q] / ParamPosName[q * 7 + 位置] / ParamSegments[q * SegLen + 号码]
///
/// segments 语义（见 _fan\apk2\报告_APK解包.md 第 5 节）：每条 50 格，下标 1..49 ↔ 号码 1..49
/// （下标 0 是空位）；360 条只有 1 段（固定），8 条有 12 段（按生肖年平移，第 0 段 = 鼠年）；
/// 108 条参数的 segments 恒 1 段。
///
/// 解析出的表只在「条数/结构对不上」时整份丢弃，由调用方回退到 XyTables，绝不半份生效。
/// </summary>
public sealed class XyAttrData
{
	/// <summary>数据来源说明（自检/日志用）：builtin / json:embedded / json:package / json:file:路径 / file:路径。</summary>
	public string Source = "builtin";

	/// <summary>属性（368 条自定属性）这半边的来源，界面上直接显示：如 <c>XY\自定属性.sh5</c> / <c>内置 JSON</c>。</summary>
	public string AttrFrom = "";

	/// <summary>参数（108 条自定参数）这半边的来源，如 <c>XY\自定参数.ca5</c> / <c>内置 JSON</c>。</summary>
	public string ParamFrom = "";

	/// <summary>每条属性/参数的 segments 格数（号码 0..49）。</summary>
	public int SegLen = 50;

	public string[] AttrName;
	public byte[] AttrMo;
	public byte[] AttrBianHuan;
	public byte[] AttrSegCount;
	public int[] AttrSegOffset;
	public byte[] AttrSegments;
	public int[] AttrValueOffset;
	public string[] AttrValueName;

	public string[] ParamName;
	public byte[] ParamMo;
	public string[] ParamPosName;
	public byte[] ParamSegments;

	public int AttrCount { get { return AttrName == null ? 0 : AttrName.Length; } }

	public int ParamCount { get { return ParamName == null ? 0 : ParamName.Length; } }

	/// <summary>内置生成表（XyTables，和 属性.json/参数.json 同源）——JSON 不可用时的兜底。</summary>
	public static XyAttrData Builtin()
	{
		XyAttrData d = new XyAttrData();
		d.Source = "builtin";
		d.AttrFrom = "内置表";
		d.ParamFrom = "内置表";
		d.SegLen = XyTables.SegLen;
		d.AttrName = XyTables.AttrName;
		d.AttrMo = XyTables.AttrMo;
		d.AttrBianHuan = XyTables.AttrBianHuan;
		d.AttrSegCount = XyTables.AttrSegCount;
		d.AttrSegOffset = XyTables.AttrSegOffset;
		d.AttrSegments = XyTables.AttrSegments;
		d.AttrValueOffset = XyTables.AttrValueOffset;
		d.AttrValueName = XyTables.AttrValueName;
		d.ParamName = XyTables.ParamName;
		d.ParamMo = XyTables.ParamMo;
		d.ParamPosName = XyTables.ParamPosName;
		d.ParamSegments = XyTables.ParamSegments;
		return d;
	}

	/// <summary>
	/// 两份 JSON 文本 → 表。结构/条数/取值越界一律抛 FormatException（附带第几条、哪个字段），
	/// 由 XyAttr 决定回退到内置表，绝不返回半份数据。
	/// </summary>
	public static XyAttrData FromJson(string attrJson, string paramJson, string source)
	{
		if (attrJson == null) throw new FormatException("属性.json 内容为空");
		if (paramJson == null) throw new FormatException("参数.json 内容为空");
		XyAttrData d = new XyAttrData();
		d.Source = source ?? "json";
		using (JsonDocument doc = JsonDocument.Parse(attrJson))
		{
			ParseAttrs(doc.RootElement, d);
		}
		using (JsonDocument doc = JsonDocument.Parse(paramJson))
		{
			ParseParams(doc.RootElement, d);
		}
		return d;
	}

	// ---------- 属性 368 条 ----------

	private static void ParseAttrs(JsonElement root, XyAttrData d)
	{
		JsonElement arr = Prop(root, "attrs");
		if (arr.ValueKind != JsonValueKind.Array) throw new FormatException("属性.json 的 attrs 不是数组");

		int n = arr.GetArrayLength();
		List<string> names = new List<string>(n);
		List<byte> mos = new List<byte>(n);
		List<byte> bian = new List<byte>(n);
		List<byte> segCnt = new List<byte>(n);
		List<int> segOff = new List<int>(n + 1);
		List<int> valOff = new List<int>(n + 1);
		List<byte> segs = new List<byte>(n * XyTables.SegLen);
		List<string> valNames = new List<string>(XyTables.AttrValueName.Length);

		int i = 0;
		foreach (JsonElement a in arr.EnumerateArray())
		{
			i++;
			string name = StrOf(a, "name").Trim();
			if (name.Length == 0) throw new FormatException("第 " + i + " 条属性没有名字");
			int mo = IntOf(a, "mo");
			int bh = OptInt(a, "bianHuan");
			if (mo < 1 || mo > 49) throw new FormatException("属性「" + name + "」的 mo=" + mo + " 越界（应 1..49）");

			JsonElement vals = Prop(a, "values");
			if (vals.ValueKind != JsonValueKind.Array) throw new FormatException("属性「" + name + "」的 values 不是数组");
			if (vals.GetArrayLength() != mo)
			{
				throw new FormatException("属性「" + name + "」的 mo=" + mo + " 与值名个数 " + vals.GetArrayLength() + " 不一致");
			}

			JsonElement rows = Prop(a, "segments");
			if (rows.ValueKind != JsonValueKind.Array) throw new FormatException("属性「" + name + "」的 segments 不是数组");
			int rowCount = rows.GetArrayLength();
			if (rowCount != 1 && rowCount != 12)
			{
				throw new FormatException("属性「" + name + "」有 " + rowCount + " 段（只支持 1 段固定 / 12 段年变）");
			}
			if (bh != 0 && rowCount != 12) throw new FormatException("属性「" + name + "」标了 bianHuan=" + bh + " 却只有 " + rowCount + " 段");

			names.Add(name);
			mos.Add((byte)mo);
			bian.Add((byte)bh);
			segCnt.Add((byte)rowCount);
			segOff.Add(segs.Count);

			foreach (JsonElement row in rows.EnumerateArray())
			{
				if (row.ValueKind != JsonValueKind.Array) throw new FormatException("属性「" + name + "」的 segments 里有非数组行");
				if (row.GetArrayLength() != XyTables.SegLen)
				{
					throw new FormatException("属性「" + name + "」的 segments 行有 " + row.GetArrayLength() + " 格（应为 " + XyTables.SegLen + "）");
				}
				foreach (JsonElement cell in row.EnumerateArray())
				{
					int v = cell.GetInt32();
					if (v < 0 || v > mo) throw new FormatException("属性「" + name + "」有越界取值 " + v + "（mo=" + mo + "）");
					segs.Add((byte)v);
				}
			}

			valOff.Add(valNames.Count);
			foreach (JsonElement vn in vals.EnumerateArray())
			{
				string s = vn.ValueKind == JsonValueKind.String ? (vn.GetString() ?? "") : "";
				if (s.Length == 0) throw new FormatException("属性「" + name + "」有空值名");
				valNames.Add(s);
			}
		}

		valOff.Add(valNames.Count);
		// 注意：AttrSegOffset 和 XyTables 一样只放 368 个起点（没有收尾元素），
		// AttrValueOffset 才有第 369 个 = 值名总数（ValueName 用它判上界）。

		if (names.Count != XyTables.AttrCount)
		{
			throw new FormatException("属性条数 " + names.Count + "，期望 " + XyTables.AttrCount + "（类下标 25..392 依赖这个条数）");
		}

		d.SegLen = XyTables.SegLen;
		d.AttrName = names.ToArray();
		d.AttrMo = mos.ToArray();
		d.AttrBianHuan = bian.ToArray();
		d.AttrSegCount = segCnt.ToArray();
		d.AttrSegOffset = segOff.ToArray();
		d.AttrSegments = segs.ToArray();
		d.AttrValueOffset = valOff.ToArray();
		d.AttrValueName = valNames.ToArray();
	}

	// ---------- 参数 108 条 ----------

	private static void ParseParams(JsonElement root, XyAttrData d)
	{
		JsonElement arr = Prop(root, "params");
		if (arr.ValueKind != JsonValueKind.Array) throw new FormatException("参数.json 的 params 不是数组");

		int n = arr.GetArrayLength();
		List<string> names = new List<string>(n);
		List<byte> mos = new List<byte>(n);
		List<string> posNames = new List<string>(n * 7);
		List<byte> segs = new List<byte>(n * XyTables.SegLen);

		int i = 0;
		foreach (JsonElement p in arr.EnumerateArray())
		{
			i++;
			string name = StrOf(p, "name").Trim();
			if (name.Length == 0) throw new FormatException("第 " + i + " 条参数没有名字");
			int mo = IntOf(p, "mo");
			if (mo < 1 || mo > 49) throw new FormatException("参数「" + name + "」的 mo=" + mo + " 越界（应 1..49）");

			JsonElement pn = Prop(p, "posNames");
			if (pn.ValueKind != JsonValueKind.Array) throw new FormatException("参数「" + name + "」的 posNames 不是数组");
			if (pn.GetArrayLength() != 7) throw new FormatException("参数「" + name + "」的 posNames 有 " + pn.GetArrayLength() + " 项（应为 7：一~六 + 特）");

			JsonElement rows = Prop(p, "segments");
			if (rows.ValueKind != JsonValueKind.Array) throw new FormatException("参数「" + name + "」的 segments 不是数组");
			if (rows.GetArrayLength() < 1) throw new FormatException("参数「" + name + "」没有 segments 行");
			JsonElement row0 = rows[0];
			if (row0.ValueKind != JsonValueKind.Array) throw new FormatException("参数「" + name + "」的 segments 行不是数组");
			if (row0.GetArrayLength() != XyTables.SegLen)
			{
				throw new FormatException("参数「" + name + "」的 segments 行有 " + row0.GetArrayLength() + " 格（应为 " + XyTables.SegLen + "）");
			}

			names.Add(name);
			mos.Add((byte)mo);
			foreach (JsonElement pv in pn.EnumerateArray())
			{
				string s = pv.ValueKind == JsonValueKind.String ? (pv.GetString() ?? "") : "";
				posNames.Add(s);
			}
			// 参数固定不分年：只取第 0 段（与 XyTables.ParamSegments 的口径一致）
			foreach (JsonElement cell in row0.EnumerateArray())
			{
				int v = cell.GetInt32();
				if (v < 0 || v > mo) throw new FormatException("参数「" + name + "」有越界取值 " + v + "（mo=" + mo + "）");
				segs.Add((byte)v);
			}
		}

		if (names.Count != XyTables.ParamCount)
		{
			throw new FormatException("参数条数 " + names.Count + "，期望 " + XyTables.ParamCount);
		}

		d.ParamName = names.ToArray();
		d.ParamMo = mos.ToArray();
		d.ParamPosName = posNames.ToArray();
		d.ParamSegments = segs.ToArray();
	}

	// ---------- 自检：和内置表逐格比对 ----------

	/// <summary>
	/// 逐格比对两份表（名字、模、年变、段偏移、segments 全部格、值名、参数）。
	/// 返回空串表示完全一致；否则给出前几处差异（校验台架用）。
	/// </summary>
	public string DiffWith(XyAttrData other)
	{
		if (other == null) return "另一份表为空";
		List<string> d = new List<string>(8);
		DiffStr("属性名", AttrName, other.AttrName, d);
		DiffArr("属性模", AttrMo, other.AttrMo, d);
		DiffArr("属性年变", AttrBianHuan, other.AttrBianHuan, d);
		DiffArr("属性段数", AttrSegCount, other.AttrSegCount, d);
		DiffArr("属性段偏移", AttrSegOffset, other.AttrSegOffset, d);
		DiffArr("属性 segments", AttrSegments, other.AttrSegments, d);
		DiffArr("属性值偏移", AttrValueOffset, other.AttrValueOffset, d);
		DiffStr("属性值名", AttrValueName, other.AttrValueName, d);
		DiffStr("参数名", ParamName, other.ParamName, d);
		DiffArr("参数模", ParamMo, other.ParamMo, d);
		DiffStr("参数位置名", ParamPosName, other.ParamPosName, d);
		DiffArr("参数 segments", ParamSegments, other.ParamSegments, d);
		return d.Count == 0 ? "" : string.Join("；", d.ToArray());
	}

	private static void DiffStr(string label, string[] a, string[] b, List<string> d)
	{
		if (d.Count >= 8) return;
		if (a == null || b == null)
		{
			if (!ReferenceEquals(a, b)) d.Add(label + "：一侧为空");
			return;
		}
		if (a.Length != b.Length) d.Add(label + "：长度 " + a.Length + " ≠ " + b.Length);
		int n = Math.Min(a.Length, b.Length);
		for (int i = 0; i < n && d.Count < 8; i++)
		{
			if (!string.Equals(a[i], b[i], StringComparison.Ordinal)) d.Add(label + "[" + i + "]：" + a[i] + " ≠ " + b[i]);
		}
	}

	private static void DiffArr<T>(string label, T[] a, T[] b, List<string> d) where T : struct
	{
		if (d.Count >= 8) return;
		if (a == null || b == null)
		{
			if (!ReferenceEquals(a, b)) d.Add(label + "：一侧为空");
			return;
		}
		if (a.Length != b.Length) d.Add(label + "：长度 " + a.Length + " ≠ " + b.Length);
		int n = Math.Min(a.Length, b.Length);
		for (int i = 0; i < n && d.Count < 8; i++)
		{
			if (!a[i].Equals(b[i])) d.Add(label + "[" + i + "]：" + a[i] + " ≠ " + b[i]);
		}
	}

	// ---------- 读包内 JSON ----------

	/// <summary>
	/// 从程序集里找内嵌的 属性.json/参数.json（csproj 的 EmbeddedResource + LogicalName），
	/// 找不到返回 null。iOS 端走这一条，不依赖包内文件名。
	/// </summary>
	public static string ReadEmbedded(string logicalName)
	{
		try
		{
			Assembly asm = typeof(XyAttrData).Assembly;
			using (Stream s = asm.GetManifestResourceStream(logicalName))
			{
				if (s == null) return null;
				using (StreamReader r = new StreamReader(s, new UTF8Encoding(false), true))
				{
					return r.ReadToEnd();
				}
			}
		}
		catch
		{
			return null;
		}
	}

	/// <summary>
	/// 从「应用包内的相对路径」读文本（iOS = MauiAsset，电脑版 = exe 旁的 Raw 目录）。
	/// iOS 上同步等异步接口容易死锁，这里用 Task.Run 包一层（和 XyDirs 的读法一致）。
	/// </summary>
	public static string ReadPackageFile(string name)
	{
		try
		{
			using (Stream s = PackageAsset.Open(name))
			{
				if (s == null) return null;
				using (StreamReader r = new StreamReader(s, new UTF8Encoding(false), true))
				{
					return r.ReadToEnd();
				}
			}
		}
		catch
		{
			return null;
		}
	}

	// ---------- JSON 小工具 ----------

	private static JsonElement Prop(JsonElement e, string name)
	{
		JsonElement v;
		if (!e.TryGetProperty(name, out v)) throw new FormatException("缺字段：" + name);
		return v;
	}

	private static string StrOf(JsonElement e, string name)
	{
		JsonElement v = Prop(e, name);
		if (v.ValueKind != JsonValueKind.String) throw new FormatException("字段 " + name + " 不是字符串");
		return v.GetString() ?? "";
	}

	private static int IntOf(JsonElement e, string name)
	{
		JsonElement v = Prop(e, name);
		if (v.ValueKind != JsonValueKind.Number) throw new FormatException("字段 " + name + " 不是数字");
		return v.GetInt32();
	}

	private static int OptInt(JsonElement e, string name)
	{
		JsonElement v;
		if (!e.TryGetProperty(name, out v) || v.ValueKind != JsonValueKind.Number) return 0;
		return v.GetInt32();
	}
}
