using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;

namespace QFApp.Services.HeCai.utils;

public class BallTool
{
	public static readonly CategoryEnum[] ReadOnlyZodiacValues = new CategoryEnum[12]
	{
		CategoryEnum.鼠,
		CategoryEnum.牛,
		CategoryEnum.虎,
		CategoryEnum.兔,
		CategoryEnum.龙,
		CategoryEnum.蛇,
		CategoryEnum.马,
		CategoryEnum.羊,
		CategoryEnum.猴,
		CategoryEnum.鸡,
		CategoryEnum.狗,
		CategoryEnum.猪
	};

	public static readonly string[] ReadOnlyZodiacLabels = new string[12]
	{
		"鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡",
		"狗", "猪"
	};

	private static Dictionary<string, CategoryEnum> fiveElementDic = new Dictionary<string, CategoryEnum>
	{
		{
			"金",
			CategoryEnum.金
		},
		{
			"木",
			CategoryEnum.木
		},
		{
			"水",
			CategoryEnum.水
		},
		{
			"火",
			CategoryEnum.火
		},
		{
			"土",
			CategoryEnum.土
		}
	};

	private static readonly List<uint> RGB_SINGLE_INDEX;

	public static List<CategoryEnum> POULTRY_LIST;

	public static List<CategoryEnum> BEAST_LIST;

	public static string FormatZodiacLabelFromCategory(CategoryEnum category)
	{
		return category switch
		{
			CategoryEnum.鼠 => "鼠", 
			CategoryEnum.牛 => "牛", 
			CategoryEnum.虎 => "虎", 
			CategoryEnum.兔 => "兔", 
			CategoryEnum.龙 => "龙", 
			CategoryEnum.蛇 => "蛇", 
			CategoryEnum.马 => "马", 
			CategoryEnum.羊 => "羊", 
			CategoryEnum.猴 => "猴", 
			CategoryEnum.鸡 => "鸡", 
			CategoryEnum.狗 => "狗", 
			CategoryEnum.猪 => "猪", 
			_ => "", 
		};
	}

	public static ObservableCollection<CategoryEnum> GetNowZodiacs(DateTime date)
	{
		ObservableCollection<CategoryEnum> observableCollection = new ObservableCollection<CategoryEnum>();
		ChineseLunisolarCalendar chineseLunisolarCalendar = new ChineseLunisolarCalendar();
		int sexagenaryYear = chineseLunisolarCalendar.GetSexagenaryYear(date);
		chineseLunisolarCalendar.GetYear(date);
		CategoryEnum categoryEnum = ReadOnlyZodiacValues[chineseLunisolarCalendar.GetTerrestrialBranch(sexagenaryYear) - 1];
		for (int num = ReadOnlyZodiacValues.Length - 1; num >= 0; num--)
		{
			observableCollection.Add(ReadOnlyZodiacValues[num]);
		}
		while (categoryEnum != observableCollection[0])
		{
			observableCollection.Move(observableCollection.Count - 1, 0);
		}
		return observableCollection;
	}

	public static List<Ball> CreateBalls(DateTime date, ToolNumModeEnum numMode = ToolNumModeEnum._49码)
	{
		List<Ball> list = new List<Ball>();
		List<string> nayinList = getNayinList();
		ChineseLunisolarCalendar chineseLunisolarCalendar = new ChineseLunisolarCalendar();
		int sexagenaryYear = chineseLunisolarCalendar.GetSexagenaryYear(date);
		int year = chineseLunisolarCalendar.GetYear(date);
		_ = ReadOnlyZodiacValues[chineseLunisolarCalendar.GetTerrestrialBranch(sexagenaryYear) - 1];
		ObservableCollection<CategoryEnum> nowZodiacs = GetNowZodiacs(date);
		ObservableCollection<CategoryEnum> observableCollection = new ObservableCollection<CategoryEnum>();
		for (int i = 0; i < ReadOnlyZodiacValues.Length; i++)
		{
			observableCollection.Add(ReadOnlyZodiacValues[i]);
		}
		int num = 0;
		CategoryEnum categoryEnum = CategoryEnum.红;
		int num2 = 0;
		int num3 = 0;
		int num4 = 49;
		switch (numMode)
		{
		case ToolNumModeEnum._49码:
			num4 = 49;
			break;
		case ToolNumModeEnum._61码:
			num4 = 61;
			break;
		}
		for (uint num5 = 1u; num5 <= num4; num5++)
		{
			uint num6 = num5;
			CategoryEnum categoryEnum2 = nowZodiacs[num];
			Ball ball = new Ball
			{
				Num = num5,
				Zodiac = categoryEnum2
			};
			ball.Col = num;
			ball.Row = num3;
			if (num < nowZodiacs.Count - 1)
			{
				num++;
			}
			else
			{
				num = 0;
				num3++;
			}
			computePoultryOrBeast(categoryEnum2, ref ball);
			ball.Categorys.Add((CategoryEnum)((ushort)Math.Ceiling((double)num5 / 7.0 - 1.0) + 31));
			computeFiveElement(nayinList, year, num6, ref ball);
			ball.Rgb = categoryEnum;
			ball.Categorys.Add(ball.Rgb);
			num2 = ((RGB_SINGLE_INDEX.IndexOf(num6) != -1) ? 2 : (num2 + 1));
			if (num2 == 2)
			{
				switch (categoryEnum)
				{
				case CategoryEnum.红:
					categoryEnum = CategoryEnum.蓝;
					break;
				case CategoryEnum.蓝:
					categoryEnum = CategoryEnum.绿;
					break;
				case CategoryEnum.绿:
					categoryEnum = CategoryEnum.红;
					break;
				}
				num2 = 0;
			}
			computeBigOrSmall(num4, num6, ref ball);
			uint[] nums = createNums(num6.ToString());
			computeTail(nums, ref ball);
			computeMerge(nums, numMode, ref ball);
			computeSingleOrDouble(num4, num6, ref ball);
			computeHeadNum(num6, ref ball);
			computeMergeTail(nums, ref ball);
			computeDoor(num6, ref ball);
			list.Add(ball);
		}
		return list;
	}

	private static uint[] createNums(string num)
	{
		char[] array = num.ToString().ToArray();
		uint[] array2 = new uint[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = uint.Parse(array[i].ToString());
		}
		return array2;
	}

	private static uint createMerge(uint[] _nums)
	{
		uint num = 0u;
		for (int i = 0; i < _nums.Length; i++)
		{
			num += _nums[i];
		}
		return num;
	}

	public static void computeBigOrSmall(int ballLength, uint num, ref Ball ball)
	{
		uint num2 = (uint)Math.Floor((float)ballLength / 2f);
		if (num > num2)
		{
			ball.BigOrSamll = CategoryEnum.大;
			ball.Categorys.Add(CategoryEnum.大);
		}
		else
		{
			ball.BigOrSamll = CategoryEnum.小;
			ball.Categorys.Add(CategoryEnum.小);
		}
	}

	public static void computeMergeTail(uint[] _nums, ref Ball ball)
	{
		string text = createMerge(_nums).ToString();
		uint num = uint.Parse(text[text.Length - 1].ToString());
		ball.Categorys.Add((CategoryEnum)(700 + num));
	}

	public static void computeTail(uint[] nums, ref Ball ball)
	{
		uint num = nums[^1];
		if (num < 5)
		{
			ball.TailBigOrSamll = CategoryEnum.小尾;
			ball.Categorys.Add(CategoryEnum.小尾);
		}
		else
		{
			ball.TailBigOrSamll = CategoryEnum.大尾;
			ball.Categorys.Add(CategoryEnum.大尾);
		}
		ball.Categorys.Add((CategoryEnum)(100 + num));
	}

	public static void computeMerge(uint[] nums, ToolNumModeEnum numMode, ref Ball ball)
	{
		uint num = createMerge(nums);
		if (num % 2 != 0)
		{
			ball.MergeSingleOrDouble = CategoryEnum.合单;
			ball.Categorys.Add(CategoryEnum.合单);
		}
		else
		{
			ball.MergeSingleOrDouble = CategoryEnum.合双;
			ball.Categorys.Add(CategoryEnum.合双);
		}
		uint num2 = 6u;
		switch (numMode)
		{
		case ToolNumModeEnum._49码:
			num2 = 6u;
			break;
		case ToolNumModeEnum._61码:
			num2 = 7u;
			break;
		}
		if (num > num2)
		{
			ball.MergeBigOrSamll = CategoryEnum.合大;
			ball.Categorys.Add(CategoryEnum.合大);
		}
		else
		{
			ball.MergeBigOrSamll = CategoryEnum.合小;
			ball.Categorys.Add(CategoryEnum.合小);
		}
		ball.Categorys.Add((CategoryEnum)(201 + num - 1));
	}

	public static void computeSingleOrDouble(int ballLength, uint num, ref Ball ball)
	{
		uint num2 = (uint)Math.Ceiling((float)ballLength / 2f);
		if (num % 2 != 0)
		{
			ball.SingleOrDouble = CategoryEnum.单;
			ball.Categorys.Add(CategoryEnum.单);
			switch (ball.Rgb)
			{
			case CategoryEnum.红:
				ball.Categorys.Add(CategoryEnum.红单);
				break;
			case CategoryEnum.蓝:
				ball.Categorys.Add(CategoryEnum.蓝单);
				break;
			case CategoryEnum.绿:
				ball.Categorys.Add(CategoryEnum.绿单);
				break;
			}
			if (num < num2)
			{
				ball.Categorys.Add(CategoryEnum.小单);
			}
			else
			{
				ball.Categorys.Add(CategoryEnum.大单);
			}
		}
		else
		{
			ball.SingleOrDouble = CategoryEnum.双;
			ball.Categorys.Add(CategoryEnum.双);
			switch (ball.Rgb)
			{
			case CategoryEnum.红:
				ball.Categorys.Add(CategoryEnum.红双);
				break;
			case CategoryEnum.蓝:
				ball.Categorys.Add(CategoryEnum.蓝双);
				break;
			case CategoryEnum.绿:
				ball.Categorys.Add(CategoryEnum.绿双);
				break;
			}
			if (num < num2)
			{
				ball.Categorys.Add(CategoryEnum.小双);
			}
			else
			{
				ball.Categorys.Add(CategoryEnum.大双);
			}
		}
	}

	public static void computePoultryOrBeast(CategoryEnum zodia, ref Ball ball)
	{
		if (POULTRY_LIST.Contains(zodia))
		{
			ball.Categorys.Add(CategoryEnum.家禽);
		}
		if (BEAST_LIST.Contains(zodia))
		{
			ball.Categorys.Add(CategoryEnum.野兽);
		}
	}

	public static void computeFiveElement(List<string> nayinList, int currentYear, uint num, ref Ball ball)
	{
		int num2 = currentYear - 1922 - (int)num - 1;
		string key = nayinList[num2 % 60];
		if (fiveElementDic.ContainsKey(key))
		{
			ball.FiveElement = fiveElementDic[key];
		}
	}

	public static void computeHeadNum(uint num, ref Ball ball)
	{
		char[] array = num.ToString().PadLeft(2, '0').ToArray();
		uint num2 = uint.Parse(array[0].ToString());
		uint num3 = uint.Parse(array[1].ToString());
		ball.Categorys.Add((CategoryEnum)(600 + num2));
		if (num3 % 2 == 0)
		{
			ball.Categorys.Add((CategoryEnum)(620 + num2));
		}
		else
		{
			ball.Categorys.Add((CategoryEnum)(610 + num2));
		}
	}

	public static void computeDoor(uint num, ref Ball ball)
	{
		if (num < 10)
		{
			ball.Categorys.Add(CategoryEnum._1门);
		}
		else if (num > 9 && num < 20)
		{
			ball.Categorys.Add(CategoryEnum._2门);
		}
		else if (num > 19 && num < 30)
		{
			ball.Categorys.Add(CategoryEnum._3门);
		}
		else if (num > 29 && num < 40)
		{
			ball.Categorys.Add(CategoryEnum._4门);
		}
		else if (num > 39)
		{
			ball.Categorys.Add(CategoryEnum._5门);
		}
	}

	public static List<string> GetJiazhi()
	{
		List<string> list = new List<string>();
		string[] array = " 甲子 乙丑 丙寅 丁卯 戊辰 己巳 庚午 辛未 壬申 癸酉 \r\n甲戌 乙亥 丙子 丁丑 戊寅 己卯 庚辰 辛巳 壬午 癸未 \r\n甲申 乙酉 丙戌 丁亥 戊子 己丑 庚寅 辛卯 壬辰 癸巳 \r\n甲午 乙未 丙申 丁酉 戊戌 己亥 庚子 辛丑 壬寅 癸卯 \r\n甲辰 乙巳 丙午 丁未 戊申 己酉 庚戌 辛亥 壬子 癸丑 \r\n甲寅 乙卯 丙辰 丁巳 戊午 己未 庚申 辛酉 壬戌 癸亥 ".Split(' ');
		foreach (string text in array)
		{
			if (!string.IsNullOrEmpty(text))
			{
				list.Add(text.Replace(" \r\n ", ""));
			}
		}
		return list;
	}

	public static string GetNayin(string jiazhi)
	{
		int startIndex = " 甲子乙丑海中金 丙寅丁卯炉中火 戊辰己巳大林木 庚午辛未路旁土 壬申癸酉剑锋金 \r\n甲戌乙亥山头火 丙子丁丑涧下水 戊寅己卯城头土 庚辰辛巳白腊金 壬午癸未杨柳木 \r\n甲申乙酉泉中水 丙戌丁亥屋上土 戊子己丑劈雳火 庚寅辛卯松柏木 壬辰癸巳长流水 \r\n甲午乙未沙中金 丙申丁酉山下火 戊戌己亥平地木 庚子辛丑壁上土 壬寅癸卯金箔金 \r\n甲辰乙巳佛灯火 丙午丁未天河水 戊申己酉大驿土 庚戌辛亥插环金 壬子癸丑桑枝木 \r\n甲寅乙卯大溪水 丙辰丁巳沙中土 戊午己未天上火 庚申辛酉石榴木 壬戌癸亥大海水  ".IndexOf(jiazhi);
		string text = " 甲子乙丑海中金 丙寅丁卯炉中火 戊辰己巳大林木 庚午辛未路旁土 壬申癸酉剑锋金 \r\n甲戌乙亥山头火 丙子丁丑涧下水 戊寅己卯城头土 庚辰辛巳白腊金 壬午癸未杨柳木 \r\n甲申乙酉泉中水 丙戌丁亥屋上土 戊子己丑劈雳火 庚寅辛卯松柏木 壬辰癸巳长流水 \r\n甲午乙未沙中金 丙申丁酉山下火 戊戌己亥平地木 庚子辛丑壁上土 壬寅癸卯金箔金 \r\n甲辰乙巳佛灯火 丙午丁未天河水 戊申己酉大驿土 庚戌辛亥插环金 壬子癸丑桑枝木 \r\n甲寅乙卯大溪水 丙辰丁巳沙中土 戊午己未天上火 庚申辛酉石榴木 壬戌癸亥大海水  ".Substring(startIndex);
		string text2 = text[..text.IndexOf(' ')];
		return text2.Substring(text2.Length - 1, 1);
	}

	public static List<string> getNayinList()
	{
		List<string> jiazhi = GetJiazhi();
		List<string> list = new List<string>();
		for (int i = 1; i <= 60; i++)
		{
			string nayin = GetNayin(jiazhi[i - 1]);
			list.Add(nayin);
		}
		return list;
	}

	static BallTool()
	{
		int num = 5;
		List<uint> list = new List<uint>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<uint> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = 11u;
		num2++;
		span[num2] = 20u;
		num2++;
		span[num2] = 31u;
		num2++;
		span[num2] = 40u;
		num2++;
		span[num2] = 49u;
		RGB_SINGLE_INDEX = list;
		num2 = 6;
		List<CategoryEnum> list2 = new List<CategoryEnum>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<CategoryEnum> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = CategoryEnum.牛;
		num++;
		span2[num] = CategoryEnum.马;
		num++;
		span2[num] = CategoryEnum.羊;
		num++;
		span2[num] = CategoryEnum.鸡;
		num++;
		span2[num] = CategoryEnum.狗;
		num++;
		span2[num] = CategoryEnum.猪;
		POULTRY_LIST = list2;
		num = 6;
		List<CategoryEnum> list3 = new List<CategoryEnum>(num);
		CollectionsMarshal.SetCount(list3, num);
		Span<CategoryEnum> span3 = CollectionsMarshal.AsSpan(list3);
		num2 = 0;
		span3[num2] = CategoryEnum.鼠;
		num2++;
		span3[num2] = CategoryEnum.虎;
		num2++;
		span3[num2] = CategoryEnum.兔;
		num2++;
		span3[num2] = CategoryEnum.龙;
		num2++;
		span3[num2] = CategoryEnum.蛇;
		num2++;
		span3[num2] = CategoryEnum.猴;
		BEAST_LIST = list3;
	}
}
