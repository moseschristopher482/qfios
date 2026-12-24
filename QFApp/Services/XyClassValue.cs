using System;

namespace QFApp.Services;

/// <summary>
/// 「号码 → 某公式类下的属性值」——对应源码 m_ListShuxingDA1Xy600[类][年偏移 + 号码]。
///
/// 这是验证/查询/批量/分组全部窗口的地基：命中判定就是
///   结果 == 下期该方向号码在本公式类下的属性值
///
/// 类空间（源码 g_nTypeCountXiazhu）：
///   0..24 = 内置 25 类（XyClassTables / newByte600[25]，206 个属性值）；
///   25..   = 自定属性（「自定属性.sh5」/ 数据大师 APK 里的 368 条，XyAttr）。
///   .fan 的窗口设置里 [3] 存的类下标可以落进自定属性区（例如 260 → 自定属性 #235）。
///   以前只认 0..24，260 被当成非法 → 退化成类 0，查询/统计按错的属性算，最后没有可提取结果。
///
/// 年变化（与源码 BaseData.cpp 59289 SetShuxingNianBianhua 一致）：
///   Flag = 0 → 固定，直接查基表（XyClassTables.Flat，源码 newByte600[25]）
///   Flag = 1 → 逐年换帧：帧 0 = 2020 鼠年，帧 r = 源码按 12 生肖轮转出来的第 r 帧
///   Flag = 2 → 甲子 60 年偏移：值 = newByte600[9][甲子偏移 + 号码]（1木 2水 3火 4土 5金）
/// 自定属性走 XyAttr（AttrSegments / AttrBranch，年变规则和内置一致）。
/// </summary>
public static class XyClassValue
{
	/// <summary>内置公式类个数（0..24）。</summary>
	public static int Count => XyClassTables.Count;

	/// <summary>类空间总个数 = 内置 25 + 自定属性 368（.fan 里的类下标必须按这个范围判）。</summary>
	public static int TotalCount => XyClassTables.Count + XyAttr.Count;

	/// <summary>是不是自定属性区的类下标（&gt;= 25）。</summary>
	public static bool IsCustom(int cls) => cls >= XyClassTables.Count;

	/// <summary>类下标是否在合法空间里（内置 + 自定属性）。</summary>
	public static bool IsValid(int cls) => cls >= 0 && cls < TotalCount;

	/// <summary>内置 25 个类的类名。</summary>
	public static string[] Names => XyClassTables.Names;

	/// <summary>类的模数（几个属性值）。自定属性用 XyAttr.Mo。</summary>
	public static int ModOf(int cls)
	{
		if (cls < 0) return 0;
		if (!IsCustom(cls)) return XyClassTables.Mods[cls];
		int a = cls - XyClassTables.Count;
		return (a >= 0 && a < XyAttr.Count) ? XyAttr.Mo(a) : 0;
	}

	/// <summary>类名：内置取 XyClassTables.Names，自定属性取 XyAttr.Name。</summary>
	public static string NameOf(int cls)
	{
		if (cls < 0) return "#" + cls;
		if (!IsCustom(cls)) return XyClassTables.Names[cls];
		int a = cls - XyClassTables.Count;
		return (a >= 0 && a < XyAttr.Count) ? XyAttr.Name(a) : ("自定属性#" + a);
	}

	/// <summary>该类在内置 206 项值名表里的起始下标（自定属性没有 206 下标，返回 -1）。</summary>
	public static int StartOf(int cls)
	{
		if (cls < 0 || IsCustom(cls)) return -1;
		return MxyEngine.AttrClasses[cls].Start;
	}

	/// <summary>该类年变化标志：0 固定 / 1 干支年变化 / 2 甲子变化（自定属性见 XyAttr）。</summary>
	public static int FlagOf(int cls)
	{
		if (cls < 0) return 0;
		if (!IsCustom(cls)) return MxyEngine.AttrClasses[cls].Flag;
		int a = cls - XyClassTables.Count;
		return (a >= 0 && a < XyAttr.Count && XyAttr.IsYearVarying(a)) ? 1 : 0;
	}

	/// <summary>最近一次取值的错误（空 = 正常）；缺数据时以「缺属性记录数据」开头。</summary>
	public static string LastError { get; private set; }

	/// <summary>类名 → 类下标（内置 25 类 + 自定属性 368 条）；找不到返回 -1。</summary>
	public static int IndexOf(string name)
	{
		if (string.IsNullOrEmpty(name)) return -1;
		for (int i = 0; i < XyClassTables.Count; i++)
		{
			if (string.Equals(XyClassTables.Names[i], name, StringComparison.Ordinal)) return i;
		}
		for (int a = 0; a < XyAttr.Count; a++)
		{
			if (string.Equals(XyAttr.Name(a), name, StringComparison.Ordinal)) return XyClassTables.Count + a;
		}
		return -1;
	}

	/// <summary>年份桶：0=鼠年 … 11=猪年（2020 鼠年 → 0）。</summary>
	public static int YearBucket(int year) => MxyEngine.YearBucket(year);

	/// <summary>
	/// 号码 ball 在第 cls 类、第 year 年的属性值（1..模数；0 表示取值失败，原因见 LastError）。
	/// 源码：nValue = m_ListShuxingDA1Xy600[cls][nPosGzN + ball]；自定属性取 XyAttr 的段表。
	/// </summary>
	public static int Of(int cls, int ball, int year)
	{
		if (!IsValid(cls))
		{
			LastError = "属性类下标越界：" + cls;
			return 0;
		}
		if (ball < 1 || ball >= 50)
		{
			LastError = "号码越界：" + ball;
			return 0;
		}
		if (IsCustom(cls))
		{
			int a = cls - XyClassTables.Count;
			int cv = XyAttr.Value(a, ball, year);
			LastError = cv > 0 ? "" : "缺属性记录数据（自定属性 " + XyAttr.Name(a) + " 号码" + ball + "）";
			return cv;
		}
		int v = MxyEngine.ClassValue(cls, ball, year);
		LastError = v > 0 ? "" : (MxyEngine.LastAttrError ?? MxyEngine.MissingAttrData);
		return v;
	}

	/// <summary>带错误文本的取值：返回 false 时 error 说明缺什么数据（不会静默返回默认值）。</summary>
	public static bool TryOf(int cls, int ball, int year, out int value, out string error)
	{
		value = Of(cls, ball, year);
		error = LastError;
		return value > 0;
	}

	/// <summary>
	/// 球模方式：号码 = 算术结果 % 49（0 补成 49），返回该号码在本类的属性值。
	/// 缺数据时抛 InvalidOperationException（「缺属性记录数据…」），不退化成号码/0。
	/// </summary>
	public static int OfResult(int result, int cls, int year)
	{
		if (IsCustom(cls))
		{
			int ball = MxyEngine.NumberOfResult(result);
			int v = Of(cls, ball, year);
			if (v <= 0) throw new InvalidOperationException("缺属性记录数据：" + LastError);
			return v;
		}
		return MxyEngine.BallValue(result, cls, year);
	}

	/// <summary>球模方式（按类名）；找不到类名抛异常。</summary>
	public static int OfResult(string className, int result, int year)
	{
		int cls = IndexOf(className);
		if (cls < 0) throw new InvalidOperationException("未知属性类：" + className);
		return OfResult(result, cls, year);
	}

	/// <summary>按类名查值。</summary>
	public static int Of(string className, int ball, int year)
	{
		int cls = IndexOf(className);
		if (cls < 0)
		{
			LastError = "未知属性类：" + className;
			return 0;
		}
		return Of(cls, ball, year);
	}

	/// <summary>类 + 值（1..模）→ 206 值下标；自定属性没有 206 下标，返回 -1。</summary>
	public static int IndexOfValue(int cls, int value)
	{
		if (IsCustom(cls)) return -1;
		return MxyEngine.AttrValueIndex(cls, value);
	}

	/// <summary>该类的第 value 个取值名（内置查 206 项表，自定属性查 XyAttr 自己的值名）。</summary>
	public static string ValueName(int cls, int value, int year)
	{
		if (!IsValid(cls))
		{
			LastError = "属性类下标越界：" + cls;
			return "—";
		}
		if (value <= 0 || value > ModOf(cls)) return "—";
		if (IsCustom(cls)) return XyAttr.ValueName(cls - XyClassTables.Count, value);
		return MxyEngine.AttrValueName(cls, value);
	}

	/// <summary>把号码在某类下的取值变成可读文本。</summary>
	public static string Describe(int cls, int ball, int year)
	{
		int v = Of(cls, ball, year);
		if (v <= 0) return "—";
		return ValueName(cls, v, year);
	}

	public static string AnimalName(int v)
	{
		string[] a = { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };
		return (v >= 1 && v <= 12) ? a[v - 1] : "—";
	}
}
