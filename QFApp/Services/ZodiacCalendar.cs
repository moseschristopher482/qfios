using System;

namespace QFApp.Services;

/// <summary>
/// 生肖历法：大年初一换生肖，号码→生肖的对应随之整体平移。
///
/// 2026 年（马年）实测：1=马 2=蛇 3=龙 4=兔 5=虎 6=牛 7=鼠 8=猪 9=狗 10=鸡 11=猴 12=羊
/// 即「从当年生肖开始，按 鼠牛虎兔龙蛇马羊猴鸡狗猪 逆序排列」。
/// </summary>
public static class ZodiacCalendar
{
	// 正序生肖（0 基）
	public static readonly string[] Zodiac =
		{ "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };

	// 大年初一（公历）与当年生肖：年份, 月, 日, 生肖在 Zodiac 中的下标
	private static readonly int[,] Cny =
	{
		{ 2020, 1, 25, 0 },   // 鼠
		{ 2021, 2, 12, 1 },   // 牛
		{ 2022, 2, 1, 2 },    // 虎
		{ 2023, 1, 22, 3 },   // 兔
		{ 2024, 2, 10, 4 },   // 龙
		{ 2025, 1, 29, 5 },   // 蛇
		{ 2026, 2, 17, 6 },   // 马
		{ 2027, 2, 6, 7 },    // 羊
		{ 2028, 1, 26, 8 },   // 猴
		{ 2029, 2, 13, 9 },   // 鸡
		{ 2030, 2, 3, 10 },   // 狗
		{ 2031, 1, 23, 11 },  // 猪
	};

	/// <summary>某天属于哪个生肖年（返回 Zodiac 下标）。</summary>
	public static int YearIndex(int year, int month, int day)
	{
		int idx = 0;
		for (int i = 0; i < Cny.GetLength(0); i++)
		{
			int y = Cny[i, 0];
			int m = Cny[i, 1];
			int d = Cny[i, 2];
			bool after = year > y || (year == y && (month > m || (month == m && day >= d)));
			if (after)
			{
				idx = Cny[i, 3];
			}
			else
			{
				break;
			}
		}
		return idx;
	}


	/// <summary>标准顺序显示：1=鼠 2=牛 … 12=猪（原版结果列就是这么显示的）。</summary>
	public static string StandardName(int value)
	{
		int v = ((value - 1) % 12 + 12) % 12;
		return Zodiac[v];
	}

	/// <summary>数值 1..12 → 生肖名（按当年生肖逆序排）。</summary>
	public static string Name(int value, int yearIndex)
	{
		int v = ((value - 1) % 12 + 12) % 12;
		int i = ((yearIndex - v) % 12 + 12) % 12;
		return Zodiac[i];
	}

	public static string Name(int value, int year, int month, int day)
	{
		return Name(value, YearIndex(year, month, day));
	}

	/// <summary>当年生肖名。</summary>
	public static string YearName(int year, int month, int day)
	{
		return Zodiac[YearIndex(year, month, day)];
	}

	/// <summary>号码 n 的生肖名（按该期开奖日期所在生肖年）。</summary>
	public static string OfNumber(int n, int year, int month, int day)
	{
		return Name(((n - 1) % 12) + 1, year, month, day);
	}
}
