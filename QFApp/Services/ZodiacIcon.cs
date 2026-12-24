using System;
using System.Collections.Generic;
using FFImageLoading.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Controls.Shapes;

namespace QFApp.Services;

/// <summary>当年生肖的小图标：按年份自动换（2026 = 马、2027 = 羊 …），12 生肖都用静态 PNG（不动）。
/// 年份按农历算 —— 大年初一才换生肖，不是公历 1 月 1 日（见 ZodiacYear / SpringFestival）。
/// 主页和统计页共用。</summary>
public static class ZodiacIcon
{
	private static readonly string[] Names = { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };
	private static readonly string[] Emojis = { "🐀", "🐂", "🐅", "🐇", "🐉", "🐍", "🐎", "🐐", "🐒", "🐔", "🐕", "🐖" };

	/// <summary>12 生肖的静态 PNG 文件名（不再用动态 GIF），下标和上面的 Names / Emojis 严格对齐
	/// （子鼠 0 … 亥猪 11）。文件在 Resources\Images\ 下，
	/// 由 QFApp.csproj 的 BundleResource Include="Resources\Images\*.png" 打进 App 根目录。
	/// 某个生肖改名/删图时把这里对应项置空即可回退 emoji，绝不会因为缺图变空白。</summary>
	private static readonly string[] ImgFiles =
	{
		"zodiac_shu.png",    // 0 鼠
		"zodiac_niu.png",    // 1 牛
		"zodiac_hu.png",     // 2 虎
		"zodiac_tu.png",     // 3 兔
		"zodiac_long.png",   // 4 龙
		"zodiac_she.png",    // 5 蛇
		"zodiac_ma.png",     // 6 马
		"zodiac_yang.png",   // 7 羊
		"zodiac_hou.png",    // 8 猴
		"zodiac_ji.png",     // 9 鸡
		"zodiac_gou.png",    // 10 狗
		"zodiac_zhu.png"     // 11 猪
	};

	/// <summary>大年初一（公历）表：年份 → 月/日，2020~2040 精确到大年初一。
	/// 和 Services\ZodiacCalendar.cs 里 WorkbenchPage 用的那张（只到 2031）是同一套春节数据，
	/// 这里补到 2040；以后要延长只要往这张表加行。超出范围见 ZodiacYear 的近似规则。</summary>
	private static readonly (int year, int month, int day)[] SpringFestival =
	{
		(2020, 1, 25), (2021, 2, 12), (2022, 2, 1), (2023, 1, 22), (2024, 2, 10),
		(2025, 1, 29), (2026, 2, 17), (2027, 2, 6), (2028, 1, 26), (2029, 2, 13),
		(2030, 2, 3), (2031, 1, 23), (2032, 2, 11), (2033, 1, 31), (2034, 2, 19),
		(2035, 2, 8), (2036, 1, 28), (2037, 2, 15), (2038, 2, 4), (2039, 1, 24),
		(2040, 2, 12)
	};

	/// <summary>0 基序号：子鼠=0 … 亥猪=11。年份→排名复用 MxyEngine 的干支年换算
	/// （2020 鼠年 = 1），不在这里另算一套模运算。</summary>
	public static int IndexOf(int year)
	{
		return MxyEngine.YearRank(year) - 1;
	}

	/// <summary>
	/// 生肖年（农历）：大年初一才换生肖。
	/// 日期早于当年春节 → 取 year-1（还在上一个生肖年），否则取 year。
	/// 例：2027-01-20 还没过春节 → 返回 2026（马年）；2027-02-10 已在正月初五 → 返回 2027（羊年）。
	/// 表覆盖 2020~2040；表外年份按 2 月 4 日近似（春节在 1/21~2/21 之间，2 月 4 日居中，
	/// 误差最多 ±15 天，且只影响 2020 前 / 2040 后），需要精确时往 SpringFestival 补年份即可。
	/// </summary>
	public static int ZodiacYear(DateTime date)
	{
		int year = date.Year;
		int month = 2, day = 4;   // 表外近似值
		for (int i = 0; i < SpringFestival.Length; i++)
		{
			if (SpringFestival[i].year == year)
			{
				month = SpringFestival[i].month;
				day = SpringFestival[i].day;
				break;
			}
		}
		bool afterCny = date.Month > month || (date.Month == month && date.Day >= day);
		return afterCny ? year : year - 1;
	}

	/// <summary>某个日期属于哪个生肖（0 基下标）。静态 PNG / emoji / 年名都走这里。</summary>
	public static int IndexOf(DateTime date)
	{
		return IndexOf(ZodiacYear(date));
	}

	public static string NameOf(int year) { return Names[IndexOf(year)]; }
	public static string EmojiOf(int year) { return Emojis[IndexOf(year)]; }

	/// <summary>该年份生肖对应的静态图文件名（2026 马年→zodiac_ma.png，2027 羊年→zodiac_yang.png…）。
	/// 年份换算复用 IndexOf/当前生肖年逻辑，不是写死某一张；查不到就返回 null，调用方回退 emoji。</summary>
	public static string ImageOf(int year)
	{
		int index = IndexOf(year);
		if (index < 0 || index >= ImgFiles.Length) return null;
		string file = ImgFiles[index];
		return string.IsNullOrEmpty(file) ? null : file;
	}

	/// <summary>按某个日期取静态图：先过大年初一换成生肖年（2027-01-20 仍是马，2027-02-06 起才羊）。</summary>
	public static string ImageOf(DateTime date)
	{
		return ImageOf(ZodiacYear(date));
	}

	/// <summary>生肖 emoji 标签：静态图缺席 / 加载失败时用它顶替，保证图标不会空白。</summary>
	private static Label EmojiView(int year, double size)
	{
		return new Label
		{
			Text = EmojiOf(year),
			FontSize = size * 0.55,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
	}

	/// <summary>圆角徽标：12 生肖都用静态 PNG（不动）；图缺席或加载失败时退回生肖 emoji。</summary>
	public static View Badge(int year, Color back, double size = 48)
	{
		Border b = new Border
		{
			BackgroundColor = back,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = size / 2 },
			WidthRequest = size,
			HeightRequest = size,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};

		string pic = ImageOf(year);
		if (pic == null)
		{
			b.Content = EmojiView(year, size);
			return b;
		}

		// 静态 PNG：用 CachedImage 只做缓存/加载失败兜底，不再逐帧播放动画
		CachedImage img = new CachedImage
		{
			Source = ImageSource.FromFile(pic),
			Aspect = Aspect.AspectFit,
			WidthRequest = size * 0.9,
			HeightRequest = size * 0.9,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		// 兜底：图没打进包 / 解码失败时换成该生肖的 emoji，宁可不动也不能空白
		img.ErrorCommand = new Command(() => { b.Content = EmojiView(year, size); });
		b.Content = img;
		return b;
	}

	/// <summary>按某个日期取徽标：日期先过大年初一换成生肖年（2027-01-20 仍是马，2027-02-06 起才羊）。</summary>
	public static View Badge(DateTime date, Color back, double size = 48)
	{
		return Badge(ZodiacYear(date), back, size);
	}

	/// <summary>🐎 马年 这样的小标签。整体靠右（放在 Grid 的 Auto 列里即可贴右边缘）。</summary>
	public static View Chip(int year, Color back, Color fore, double size = 48)
	{
		HorizontalStackLayout h = new HorizontalStackLayout
		{
			Spacing = 4,
			HorizontalOptions = LayoutOptions.End,
			VerticalOptions = LayoutOptions.Center
		};
		h.Children.Add(Badge(year, back, size));
		h.Children.Add(new Label
		{
			Text = NameOf(year) + "年",
			FontSize = 11,
			TextColor = fore,
			VerticalOptions = LayoutOptions.Center
		});
		return h;
	}

	/// <summary>按某个日期取「静态生肖图 + 马年」标签：同样按农历年判断。</summary>
	public static View Chip(DateTime date, Color back, Color fore, double size = 48)
	{
		return Chip(ZodiacYear(date), back, fore, size);
	}

	/// <summary>
	/// 当期生肖年（不是公历年！）。来源优先级：
	/// 1) 开奖库最新一期的开奖日期 → 用 ZodiacYear 过大年初一表
	///    （Draw 里只有 Date，没有「马年」这样的生肖字段，所以「以开奖期为准」就是认这一期的开奖日期，
	///    而不是手机时钟，逍遥那边也是按期算的）；
	/// 2) 开奖库没有可用日期 → 用本机当前时间过同一张春节表；
	/// 3) 表外年份由 ZodiacYear 按 2 月 4 日近似。
	/// 所以 2027 年 1 月（春节前）返回 2026 → 马年、zodiac_ma.png；
	/// 2027-02-06（大年初一）起返回 2027 → 羊年、zodiac_yang.png。
	/// </summary>
	public static int CurrentYear()
	{
		DateTime drawDate;
		if (TryCurrentDrawDate(out drawDate)) return ZodiacYear(drawDate);
		return ZodiacYear(DateTime.Now);
	}

	/// <summary>本机公历年（确实要「公历年」而不是「生肖年」时才用）。</summary>
	public static int CurrentGregorianYear()
	{
		return DateTime.Now.Year;
	}

	/// <summary>开奖库最新一期的开奖日期（格式 YYYY-MM-DD）；没有数据或解析不出返回 false。</summary>
	private static bool TryCurrentDrawDate(out DateTime date)
	{
		date = DateTime.MinValue;
		try
		{
			if (DrawStore.Rows == null || DrawStore.Rows.Count == 0) return false;
			string s = (DrawStore.Rows[DrawStore.Rows.Count - 1].Date ?? "").Trim();
			if (s.Length < 8) return false;
			DateTime parsed;
			// 记录文件是「YYYY-MM-DD 期号 …」；兼容紧凑写法 YYYYMMDD
			if (DateTime.TryParse(s, out parsed)) { date = parsed; return true; }
			if (s.Length >= 10 && DateTime.TryParse(s.Substring(0, 10), out parsed)) { date = parsed; return true; }
			if (s.Length >= 8 && DateTime.TryParseExact(s.Substring(0, 8), "yyyyMMdd", null,
				System.Globalization.DateTimeStyles.None, out parsed)) { date = parsed; return true; }
		}
		catch
		{
		}
		return false;
	}
}
