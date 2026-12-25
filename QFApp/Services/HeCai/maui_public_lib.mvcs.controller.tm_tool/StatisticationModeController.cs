using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;
using QFApp.Services.HeCai.utils;
using QFApp.Services.HeCai.utils.statics;
using QFApp.Services.HeCai.public_lib.utils;

namespace QFApp.Services.HeCai.mvcs.controller.tm_tool;

public class StatisticationModeController
{
	private readonly string[] Splits = new string[8] { "(:", " ", ",", ".", ":", ";", "；", "、" };

	private List<string[]> parenthesesGroups = new List<string[]>
	{
		new string[2] { "<", ">" },
		new string[2] { "（", "）" },
		new string[2] { "(", ")" },
		new string[2] { "〈", "〉" },
		new string[2] { "﹛", "﹜" },
		new string[2] { "『", "』" },
		new string[2] { "〖", "〗" },
		new string[2] { "[", "]" },
		new string[2] { "《", "》" },
		new string[2] { "﹝", "﹞" },
		new string[2] { "〔", "〕" },
		new string[2] { "{", "}" },
		new string[2] { "【", "】" },
		new string[2] { "︵", "︶" },
		new string[2] { "︷", "︸" },
		new string[2] { "︿", "﹀" },
		new string[2] { "︹", "︺" },
		new string[2] { "︽", "︾" },
		new string[2] { "﹁", "﹂" },
		new string[2] { "﹃", "﹄" },
		new string[2] { "︻", "︼" }
	};

	private List<string> numListToStringList<T>(List<T> numlist)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < numlist.Count; i++)
		{
			list.Add(numlist[i].ToString().PadLeft(2, '0'));
		}
		return list;
	}

	private string numListToFormatStr<T>(List<T> numlist, bool showTotal)
	{
		List<string> list = numListToStringList(numlist);
		if (showTotal)
		{
			return $"{string.Join(' ', list)}(共{list.Count}码)";
		}
		return string.Join(' ', list) ?? "";
	}

	private string statFormat<T>(string formatTitle, int calculateNum, List<T> numList1, List<T> numList2, bool showTotal)
	{
		string value = numListToFormatStr(numList1, showTotal);
		string value2 = numListToFormatStr(numList2, showTotal);
		return $"【{formatTitle}】(总次数:{calculateNum}次)\r\n〖00次〗{value}\r\n〖01次〗{value2}";
	}

	public async void Build(bool isFullNumedReduction, bool isFilterParenthesesContent)
	{
		// 用户反馈：各窗口彩种没跟上主页 —— 统计前先确保开奖库是当前彩种（预测期号/🔥/特肖都靠它）
		try { if (QFApp.Services.DrawStore.LoadedType != QFApp.Services.DrawRepo.Current) await QFApp.Services.DrawStore.LoadAsync(true); } catch { }
		string rawInput = MyGlobalData.Instance.InputData ?? "";
		string input = rawInput.Trim();
		input = Regex.Replace(input, "\\r?|\\r", "");
		if (isFilterParenthesesContent)
		{
			for (int i = 0; i < parenthesesGroups.Count; i++)
			{
				string[] array = parenthesesGroups[i];
				string pattern = "\\" + array[0] + "(.*?)\\" + array[1];
				input = Regex.Replace(input, pattern, string.Empty);
			}
		}
		else
		{
			for (int j = 0; j < parenthesesGroups.Count; j++)
			{
				string[] array2 = parenthesesGroups[j];
				input = input.Replace(array2[0], "").Replace(array2[1], "");
			}
		}
		if (input.Length > 0)
		{
			List<CategoryEnum> tmpCategorys = new List<CategoryEnum>();
			MyGlobalData.Instance.TmpResultModelList.Clear();
			ObservableCollection<string> tmpResult = new ObservableCollection<string>();
			string inputData = new StringBuilder(input).ToString();
			// 用户要求：统计结果统一转数字显示 —— 不再单独显示「生肖统计」，把生肖按当年对应号码并入号码统计
			try
			{
				foreach (CategorySelectedInfo z in MyGlobalData.Instance.ZodiacCategoryListForTongji)
				{
					string zl = z == null ? "" : (z.Label ?? "");
					if (zl.Length == 0) continue;
					if (inputData.IndexOf(zl, StringComparison.Ordinal) < 0) continue;
					List<uint> zs = BallManager.Instance.GetBallNumsFromCategory(z.Value);
					if (zs == null || zs.Count == 0) continue;
					string nums = string.Join(" ", zs.Select(x => x.ToString().PadLeft(2, '0')));
					inputData = inputData.Replace(zl, " " + nums + " ");
				}
			}
			catch { }
			// 用户要求：结果只显示数字 —— 尾数（4尾→04/14/24/34/44，0尾→10/20/30/40）、头数（2头→20..29）也转成号码并入号码统计
			try
			{
				inputData = Regex.Replace(inputData, @"(?<!\d)([0-9])尾", delegate (Match m)
				{
					int d = m.Groups[1].Value[0] - '0';
					StringBuilder t = new StringBuilder(" ");
					int start = d == 0 ? 10 : d;
					for (int n = start; n <= 49; n += 10) t.Append(n.ToString("00")).Append(' ');
					return t.ToString();
				});
				inputData = Regex.Replace(inputData, @"(?<!\d)([0-4])头", delegate (Match m)
				{
					int h = m.Groups[1].Value[0] - '0';
					StringBuilder t = new StringBuilder(" ");
					int lo = h == 0 ? 1 : h * 10;
					int hi = h == 0 ? 9 : Math.Min(49, h * 10 + 9);
					for (int n = lo; n <= hi; n++) t.Append(n.ToString("00")).Append(' ');
					return t.ToString();
				});
			}
			catch { }
			getFormatedFromCategory("单双统计", ref inputData, MyGlobalData.Instance.SingleOrDoubleCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("大小统计", ref inputData, MyGlobalData.Instance.BigOrLowCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("半单双统计", ref inputData, MyGlobalData.Instance.HalfSingleOrDoubleCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("合单双统计", ref inputData, MyGlobalData.Instance.MergeSingleOrDoubleCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("合大小统计", ref inputData, MyGlobalData.Instance.MergeBigOrLowCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("半波统计", ref inputData, MyGlobalData.Instance.HalfRgbCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("波色统计", ref inputData, MyGlobalData.Instance.RgbCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("半波统计", ref inputData, MyGlobalData.Instance.HalfRgbCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("头单双统计", ref inputData, MyGlobalData.Instance.HeadSingleOrDoubleCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("头数统计", ref inputData, MyGlobalData.Instance.HeadCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("尾数统计", ref inputData, MyGlobalData.Instance.TailCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("大小尾统计", ref inputData, MyGlobalData.Instance.BigOrLowTailCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("合尾数统计", ref inputData, MyGlobalData.Instance.MergeTailCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("合数统计", ref inputData, MyGlobalData.Instance.MergeCategoryList.Reverse2(), ref tmpResult, ref tmpCategorys, (string a, string b) =>
			{
				string s = Regex.Replace(a, "[^\\d]*", "");
				string s2 = Regex.Replace(b, "[^\\d]*", "");
				int result;
				int result2;
				return (!int.TryParse(s, out result) || !int.TryParse(s2, out result2)) ? 1 : ((result > result2) ? 1 : (-1));
			});
			getFormatedFromCategory("五行统计", ref inputData, MyGlobalData.Instance.FiveElementCategoryList, ref tmpResult, ref tmpCategorys, (string a, string b) =>
			{
				List<string> list5 = new List<string> { "金", "木", "水", "火", "土" };
				int num6 = list5.IndexOf(a);
				return (list5.IndexOf(b) < num6) ? 1 : (-1);
			});
			getFormatedFromCategory("家禽统计", ref inputData, MyGlobalData.Instance.PoultryOrBeastCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("段数统计", ref inputData, MyGlobalData.Instance.PartCategoryList, ref tmpResult, ref tmpCategorys);
			getFormatedFromCategory("门数统计", ref inputData, MyGlobalData.Instance.DoorCategoryList, ref tmpResult, ref tmpCategorys);
			Dictionary<string, uint> numDics = new Dictionary<string, uint>();
			Dictionary<uint, List<string>> dictionary = new Dictionary<uint, List<string>>();
			int totalCount = 0;
			computationFromNum(inputData, ref totalCount, ref numDics);
			for (int num = 0; num < tmpCategorys.Count; num++)
			{
				CategoryEnum category = tmpCategorys[num];
				List<uint> ballNumsFromCategory = BallManager.Instance.GetBallNumsFromCategory(category);
				totalCount += ballNumsFromCategory.Count;
				for (int num2 = 0; num2 < ballNumsFromCategory.Count; num2++)
				{
					string key = ballNumsFromCategory[num2].ToString().PadLeft(2, '0');
					if (!numDics.ContainsKey(key))
					{
						numDics[key] = 0u;
					}
					numDics[key]++;
				}
			}
			foreach (KeyValuePair<string, uint> item2 in numDics)
			{
				uint value = item2.Value;
				if (!dictionary.ContainsKey(value))
				{
					dictionary[value] = new List<string>();
				}
				dictionary[value].Add(item2.Key);
			}
			List<uint> list = dictionary.Keys.ToList();
			if (list.Count > 0)
			{
				list.Sort();
				List<string> list2 = numDics.Keys.ToList();
				List<string> list3 = new List<string>();
				int ballMaxNum = getBallMaxNum();
				for (uint num3 = 1u; num3 <= ballMaxNum; num3++)
				{
					string item = num3.ToString().PadLeft(2, '0');
					if (!list2.Contains(item))
					{
						list3.Add(item);
					}
				}
				StatisticationItemModel statisticationItemModel = new StatisticationItemModel
				{
					itemTitle = "号码统计",
					IsNum = true
				};
				if (list3.Count > 0)
				{
					statisticationItemModel.List.Add(new StatisticationModel
					{
						numKey = 0,
						numList = list3
					});
				}
				for (int num4 = 0; num4 < list.Count; num4++)
				{
					uint num5 = list[num4];
					List<string> list4 = dictionary[num5];
					if (list4.Count != 0)
					{
						list4.Sort();
						statisticationItemModel.List.Add(new StatisticationModel
						{
							numKey = (int)num5,
							numList = list4
						});
					}
				}
				if (isFullNumedReduction)
				{
					statisticationItemModel.ComputeFullNumedReduction();
				}
				statisticationItemModel.FormatResult();
				if (statisticationItemModel.List.Count > 0)
				{
					MyGlobalData.Instance.TmpResultModelList.Insert(0, statisticationItemModel);
				}
				// 用户要求：统计器里的结果不要加 🔥（最新统计的预测期还没开奖，却被按上一期开奖号标了🔥）—— 这里不再调用 MarkDrawnSpecials()
				CombineResultCards(rawInput);
				await HeCaiNav.GoAsync("TmToolStatisticationModeResultPage");
			}
			else
			{
				await ((IAlert)Toast.Make("无统计条件", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
			}
		}
		else
		{
			await ((IAlert)Toast.Make("无统计条件", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
		}
	}

	/// <summary>
	/// 用户要求：统计器结果顶部写期号 —— 写「最新预测的期号」，不是最新已开期。
	/// 优先取输入里【三肖 356期】这类标签中最大的期号；没有标签就用最新已开 + 1。
	/// </summary>
	private static string PredictionPeriodLabel(string rawInput)
	{
		try
		{
			QFApp.Services.DrawType t = null;
			try { t = QFApp.Services.DrawRepo.Cur; } catch { }
			List<QFApp.Services.Draw> rows = null;
			try { rows = QFApp.Services.DrawStore.Rows; } catch { }
			bool hasRows = rows != null && rows.Count > 0;
			if (t != null && !t.IsCcPw)
			{
				// 每日一期（新澳/香港/福彩/老澳/台湾/CC六合）：按「下一期开奖时间」算预测期号 ——
				// 还没到开奖时间 → 今天这期；已经过了开奖时间 → 明天那期（不是最新已开的那一期）。
				DateTime now = DateTime.Now;
				int drawMin = t.StarHour * 60 + t.StarMinute;
				if (drawMin <= 0) drawMin = 21 * 60 + 36;
				DateTime predDate = (now.Hour * 60 + now.Minute < drawMin) ? now.Date : now.Date.AddDays(1);
				if (t.IsCc6)
					return "📅 预测期号：" + predDate.ToString("yyyyMMdd") + "期";
				return "📅 预测期号：" + predDate.Year + "年第" + predDate.DayOfYear + "期";
			}
			// 5 分钟一期（宾果/澳门5分）：最新已开 + 1
			int best = 0;
			if (hasRows)
			{
				for (int i = rows.Count - 1; i >= 0; i--)
				{
					if (rows[i] != null && rows[i].Balls != null && rows[i].Balls.Length >= 7)
					{
						int next = rows[i].Period + 1;
						if (next > 0) best = next;
						break;
					}
				}
			}
			if (best <= 0)
			{
				foreach (Match m in Regex.Matches(rawInput ?? "", @"【[^】]*?(\d{1,4})\s*期"))
				{
					int p;
					if (int.TryParse(m.Groups[1].Value, out p) && p > 0 && p > best) best = p;
				}
			}
			return best > 0 ? ("📅 预测期号：" + best + "期") : "";
		}
		catch { return ""; }
	}

	/// <summary>
	/// 用户要求：所有「类型」（号码统计/生肖统计/头单双统计/头数统计/尾数统计…）放一起放上面，不分开；
	/// 统计结果放下面。这里把多个结果卡片合并成一张：顶部是预测期号 + 类型清单，下面依次是各类型的结果。
	/// </summary>
	private void CombineResultCards(string rawInput)
	{
		try
		{
			ObservableCollection<StatisticationItemModel> items = MyGlobalData.Instance.TmpResultModelList;
			if (items == null || items.Count == 0) return;
			if (items.Count == 1 && items[0] != null && items[0].itemTitle == "统计结果") return;
			// 用户要求：统计最终结果只显示数字结果 —— 只保留「号码统计」，生肖/尾数/头数等类型都不显示
			try
			{
				List<StatisticationItemModel> onlyNum = new List<StatisticationItemModel>();
				foreach (StatisticationItemModel it0 in items) if (it0 != null && it0.itemTitle == "号码统计") onlyNum.Add(it0);
				if (onlyNum.Count > 0)
				{
					items.Clear();
					foreach (StatisticationItemModel it0 in onlyNum) items.Add(it0);
				}
			}
			catch { }
			List<string> types = new List<string>();
			foreach (StatisticationItemModel it in items)
			{
				if (it == null || string.IsNullOrWhiteSpace(it.itemTitle)) continue;
				if (!types.Contains(it.itemTitle)) types.Add(it.itemTitle);
			}
			string period = PredictionPeriodLabel(rawInput);
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			if (period.Length > 0) sb.Append(period).Append("\r\n");
			// 用户要求：统计结果显示当前彩种
			try
			{
				QFApp.Services.DrawType curT = QFApp.Services.DrawRepo.Cur;
				if (curT != null && !string.IsNullOrEmpty(curT.Name)) sb.Append("彩种：").Append(curT.Name).Append("\r\n");
			}
			catch { }
			if (types.Count > 0) sb.Append("类型：").Append(string.Join("、", types)).Append("\r\n");
			sb.Append("────────────────────\r\n");
			bool first = true;
			foreach (StatisticationItemModel it in items)
			{
				if (it == null || string.IsNullOrEmpty(it.Result)) continue;
				if (!first) sb.Append("\r\n");
				first = false;
				sb.Append(it.Result.TrimEnd()).Append("\r\n");
			}
			string text = sb.ToString().TrimEnd() + "\r\n";
			StatisticationItemModel combined = new StatisticationItemModel
			{
				itemTitle = "统计结果"
			};
			combined.Result = text;
			combined.ResetResult = text;
			items.Clear();
			items.Add(combined);
		}
		catch { }
	}

	private void ApplyPredictionPeriodHeader(string rawInput)
	{
		try
		{
			string label = PredictionPeriodLabel(rawInput);
			if (label.Length == 0) return;
			foreach (StatisticationItemModel item in MyGlobalData.Instance.TmpResultModelList)
			{
				if (item == null || string.IsNullOrEmpty(item.Result)) continue;
				if (item.Result.StartsWith(label, StringComparison.Ordinal)) continue;
				item.Result = label + "\r\n" + item.Result;
			}
		}
		catch { }
	}

	/// <summary>
	/// 统计结果里给本期开奖的「特肖 / 特尾 / 特码」加 🔥（和首页历史记录一致）。
	/// 每个条目的 Result 文本里，在对应值前面插一个 🔥，不重复插。
	/// </summary>
	private void MarkDrawnSpecials()
	{
		// 用户要求：统计器结果不加 🔥（预测期还没开奖）。保留空实现兼容旧调用。
		if (true) return;
		try
		{
			List<QFApp.Services.Draw> rows = QFApp.Services.DrawStore.Rows;
			QFApp.Services.Draw d = null;
			for (int i = rows.Count - 1; i >= 0; i--)
			{
				if (rows[i] != null && rows[i].Balls != null && rows[i].Balls.Length >= 7) { d = rows[i]; break; }
			}
			if (d == null) return;
			int ball = d.Balls[6];
			int yr = DateTime.Now.Year;
			try
			{
				if (!string.IsNullOrEmpty(d.Date) && d.Date.Length >= 4) int.TryParse(d.Date.Substring(0, 4), out yr);
			}
			catch { }
			string sx = "";
			try
			{
				DateTime dt = DateTime.Now;
				DateTime.TryParse(d.Date ?? "", out dt);
				string[] sxs = QFApp.Services.MxyEngine.ShengXiaoNames(QFApp.Services.MxyEngine.LunarYear(dt));
				int idx = QFApp.Services.MxyEngine.ShengXiaoOf(ball);
				if (sxs != null && idx >= 1 && idx <= sxs.Length) sx = sxs[idx - 1];
			}
			catch { }
			string tail = (ball % 10) + "尾";
			string num = ball.ToString("00");
			foreach (StatisticationItemModel item in MyGlobalData.Instance.TmpResultModelList)
			{
				if (item == null || string.IsNullOrEmpty(item.Result)) continue;
				string title = item.itemTitle ?? "";
				string mark = null;
				if (title.Contains("生肖")) mark = sx;
				else if (title.Contains("尾")) mark = tail;
				else if (title.Contains("号码")) mark = num;
				if (string.IsNullOrEmpty(mark)) continue;
				int at = item.Result.IndexOf(mark, StringComparison.Ordinal);
				if (at < 0) continue;
				bool already = at >= "🔥".Length && string.CompareOrdinal(item.Result, at - "🔥".Length, "🔥", 0, "🔥".Length) == 0;
				if (already) continue;
				item.Result = item.Result.Insert(at, "🔥");
			}
		}
		catch { }
	}

	private int getBallMaxNum()
	{
		int result = 49;
		switch (SettingOption.Instance.NumMode)
		{
		case ToolNumModeEnum._49码:
			result = 49;
			break;
		case ToolNumModeEnum._61码:
			result = 61;
			break;
		}
		return result;
	}

	private void _computationFromNum(string[] labels, ref int totalCount, ref Dictionary<string, uint> numDics, ref List<string> notComList)
	{
		for (int i = 0; i < labels.Length; i++)
		{
			string item = labels[i];
			if (uint.TryParse(labels[i], out var result))
			{
				if (result <= 49)
				{
					string key = result.ToString().PadLeft(2, '0');
					if (!numDics.ContainsKey(key))
					{
						numDics[key] = 0u;
					}
					numDics[key]++;
					totalCount++;
				}
			}
			else
			{
				notComList.Add(item);
			}
		}
	}

	private void getLabelsFromSplit(string inputData, ref List<uint> nums)
	{
		int ballMaxNum = getBallMaxNum();
		List<string> list = new List<string>();
		for (int i = 0; i < Splits.Length; i++)
		{
			if (!inputData.Contains(Splits[i]))
			{
				continue;
			}
			string[] array = inputData.Split(Splits[i]);
			foreach (string text in array)
			{
				if (uint.TryParse(text, out var result))
				{
					if (result <= ballMaxNum)
					{
						nums.Add(result);
					}
				}
				else
				{
					list.Add(text);
				}
			}
		}
		for (int k = 0; k < list.Count; k++)
		{
			getLabelsFromSplit(list[k], ref nums);
		}
	}

	private void computationFromNum(string inputData, ref int totalCount, ref Dictionary<string, uint> numDics)
	{
		foreach (KeyValuePair<uint, uint> item in StringToBallNumTool.GetNums2(inputData))
		{
			string key = item.Key.ToString().PadLeft(2, '0');
			uint value = item.Value;
			if (!numDics.ContainsKey(key))
			{
				numDics[key] = 0u;
			}
			numDics[key] += value;
			totalCount += (int)value;
		}
	}

	private void fullNumedReduction(ref Dictionary<string, uint> numDics)
	{
		uint num = 10000u;
		foreach (KeyValuePair<string, uint> numDic in numDics)
		{
			num = Math.Min(numDic.Value, num);
		}
		if (num < 2)
		{
			return;
		}
		num--;
		Dictionary<string, uint> dictionary = new Dictionary<string, uint>();
		foreach (KeyValuePair<string, uint> numDic2 in numDics)
		{
			dictionary[numDic2.Key] = numDic2.Value - num;
		}
		numDics = dictionary;
	}

	private string getFormatedFromCategory(string formatTitle, ref string inputData, ObservableCollection<CategorySelectedInfo> categoryList, ref ObservableCollection<string> tmpResult, ref List<CategoryEnum> tmpCategorys, Comparison<string> comparison = null)
	{
		StatisticationItemModel statisticationItemModel = new StatisticationItemModel
		{
			itemTitle = formatTitle
		};
		Dictionary<int, List<string>> dictionary = new Dictionary<int, List<string>>();
		int num = 0;
		for (int i = 0; i < categoryList.Count; i++)
		{
			string label = categoryList[i].Label;
			CategoryEnum value = categoryList[i].Value;
			int num2 = findStrCount(ref inputData, label);
			num += num2;
			if (!dictionary.ContainsKey(num2))
			{
				dictionary[num2] = new List<string>();
			}
			dictionary[num2].Add(label);
			for (int j = 0; j < num2; j++)
			{
				tmpCategorys.Add(value);
			}
		}
		List<string> list = new List<string>();
		List<int> list2 = dictionary.Keys.ToList();
		list2.Sort();
		if (list2.Count < 2 && list2[0] == 0)
		{
			return "";
		}
		for (int k = 0; k < list2.Count; k++)
		{
			int num3 = list2[k];
			List<string> list3 = dictionary[num3];
			if (list3.Count != 0)
			{
				if (comparison == null)
				{
					list3.Sort();
				}
				else
				{
					list3.Sort(comparison);
				}
				statisticationItemModel.List.Add(new StatisticationModel
				{
					numKey = num3,
					numList = list3
				});
			}
		}
		statisticationItemModel.FormatResult();
		if (num > 0)
		{
			MyGlobalData.Instance.TmpResultModelList.Add(statisticationItemModel);
		}
		string text = $"【{formatTitle}】(总次数:{num}次)\r\n{string.Join("\r\n", list.ToArray())}";
		tmpResult.Add(text);
		return text;
	}

	private int _findStrCount(string[] labels, string fStr)
	{
		int num = 0;
		for (int i = 0; i < labels.Length; i++)
		{
			if (labels[i] == fStr)
			{
				num++;
			}
		}
		return num;
	}

	private int findStrCount(ref string inputData, string fStr)
	{
		int num = 0;
		for (int num2 = inputData.IndexOf(fStr); num2 != -1; num2 = inputData.IndexOf(fStr))
		{
			num++;
			inputData = inputData.Remove(num2, fStr.Length);
		}
		return num;
	}
}
