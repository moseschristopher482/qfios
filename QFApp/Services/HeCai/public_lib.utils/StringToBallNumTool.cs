using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.tm_tool;
using QFApp.Services.HeCai.utils.statics;

namespace QFApp.Services.HeCai.public_lib.utils;

public class StringToBallNumTool
{
	public static uint[] FormatFromStr(string str)
	{
		return Array.Empty<uint>();
	}

	public static List<uint> GetNums(string inputData)
	{
		List<uint> list = new List<uint>();
		string inputData2 = new string(inputData);
		List<CategoryEnum> categorys = GetCategorys(ref inputData2);
		if (categorys.Count > 0)
		{
			ObservableCollection<Ball> ballList = BallManager.Instance.BallList;
			for (int i = 0; i < categorys.Count; i++)
			{
				CategoryEnum categoryEnum = categorys[i];
				for (int j = 0; j < ballList.Count; j++)
				{
					Ball ball = ballList[j];
					if ((ball.Zodiac == categoryEnum || ball.FiveElement == categoryEnum || ball.Rgb == categoryEnum || ball.Categorys.IndexOf(categoryEnum) != -1) && list.IndexOf(ball.Num) == -1)
					{
						list.Add(ball.Num);
					}
				}
			}
		}
		if (uint.TryParse(inputData2, out var result))
		{
			if (result != 0 && result < 50 && list.IndexOf(result) == -1)
			{
				list.Add(result);
			}
		}
		else
		{
			string[] separator = new string[11]
			{
				Environment.NewLine,
				" ",
				"\n",
				"\r",
				",",
				"-",
				"，",
				"；",
				";",
				".",
				"、"
			};
			string[] array = inputData2.Split(separator, StringSplitOptions.RemoveEmptyEntries);
			for (int k = 0; k < array.Length; k++)
			{
				if (uint.TryParse(array[k].Trim(), out result) && result != 0 && result < 50 && list.IndexOf(result) == -1)
				{
					list.Add(result);
				}
			}
		}
		return list;
	}

	public static List<CategoryEnum> GetCategorys(ref string inputData)
	{
		List<CategoryEnum> list = new List<CategoryEnum>();
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.ZodiacCategoryListForTongji, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.SingleOrDoubleCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.BigOrLowCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.HalfSingleOrDoubleCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.MergeSingleOrDoubleCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.MergeBigOrLowCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.HalfRgbCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.HeadSingleOrDoubleCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.HeadCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.TailCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.BigOrLowTailCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.MergeTailCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.MergeCategoryList.Reverse2(), ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.FiveElementCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.PoultryOrBeastCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.PartCategoryList, ref inputData));
		list.AddRange(getCategorysForSingleArr(MyGlobalData.Instance.DoorCategoryList, ref inputData));
		return list;
	}

	private static List<CategoryEnum> getCategorysForSingleArr(ObservableCollection<CategorySelectedInfo> categoryList, ref string inputData)
	{
		List<CategoryEnum> list = new List<CategoryEnum>();
		for (int i = 0; i < categoryList.Count; i++)
		{
			string label = categoryList[i].Label;
			CategoryEnum value = categoryList[i].Value;
			if (findStrCount(ref inputData, label) > 0)
			{
				list.Add(value);
			}
		}
		return list;
	}

	private static int findStrCount(ref string inputData, string fStr)
	{
		int num = 0;
		for (int num2 = inputData.IndexOf(fStr); num2 != -1; num2 = inputData.IndexOf(fStr))
		{
			num++;
			inputData = inputData.Remove(num2, fStr.Length);
		}
		return num;
	}

	public static Dictionary<uint, uint> GetNums2(string inputData)
	{
		Dictionary<uint, uint> dictionary = new Dictionary<uint, uint>();
		List<uint> list = new List<uint>();
		for (uint num = 1u; num < 50; num++)
		{
			list.Add(num);
		}
		list.Reverse();
		while (inputData.Length > 0)
		{
			bool flag = false;
			for (int i = 0; i < list.Count; i++)
			{
				uint num2 = list[i];
				string text = num2.ToString();
				int num3 = inputData.IndexOf(num2.ToString());
				if (num3 != -1)
				{
					if (!dictionary.ContainsKey(num2))
					{
						dictionary[num2] = 0u;
					}
					dictionary[num2]++;
					inputData = inputData.Remove(num3, text.Length);
					flag = true;
					break;
				}
				if (num2 >= 10)
				{
					continue;
				}
				text = num2.ToString().PadLeft(2, '0');
				num3 = inputData.IndexOf(num2.ToString());
				if (num3 != -1)
				{
					if (!dictionary.ContainsKey(num2))
					{
						dictionary[num2] = 0u;
					}
					dictionary[num2]++;
					inputData = inputData.Remove(num3, text.Length);
					flag = true;
					break;
				}
			}
			if (!flag && inputData.Length > 0)
			{
				inputData = inputData.Remove(0, 1);
			}
		}
		return dictionary;
	}
}
