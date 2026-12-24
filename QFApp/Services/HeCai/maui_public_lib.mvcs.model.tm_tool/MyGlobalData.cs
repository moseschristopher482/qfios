using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;

namespace QFApp.Services.HeCai.mvcs.model.tm_tool;

public class MyGlobalData : BaseViewModel
{
	private static MyGlobalData? instance;

	private string inputData = "";

	private string formatOutData = "";

	private string officialUrl = "http://www.81788.com";

	private string appTitle = "好彩头挑码助手";

	private bool toolModeChanging;

	private ObservableCollection<StatisticationItemModel> tmpResultModelList = new ObservableCollection<StatisticationItemModel>();

	private bool isLockKillOrOutCode;

	private ObservableCollection<CategorySelectedInfo> zodiacCategoryListForTongji = new ObservableCollection<CategorySelectedInfo>();

	public static MyGlobalData Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new MyGlobalData();
			}
			return instance;
		}
	}

	public string InputData
	{
		get
		{
			return inputData;
		}
		set
		{
			if (!(inputData == value))
			{
				inputData = value;
				RaisePropertyChanged("InputData");
			}
		}
	}

	public string FormatOutData
	{
		get
		{
			return formatOutData;
		}
		set
		{
			if (!(formatOutData == value))
			{
				formatOutData = value;
				RaisePropertyChanged("FormatOutData");
			}
		}
	}

	public ObservableCollection<CategorySelectedInfo> ZodiacCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>();

	public ObservableCollection<CategorySelectedInfo> ZodiacCategoryListForTongji
	{
		get
		{
			return zodiacCategoryListForTongji;
		}
		set
		{
			zodiacCategoryListForTongji = value;
			RaisePropertyChanged("ZodiacCategoryListForTongji");
		}
	}

	public ObservableCollection<CategorySelectedInfo> DoorCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "1门",
			Value = CategoryEnum._1门,
			Color = CategoryColorEnum.门数
		},
		new CategorySelectedInfo
		{
			Label = "2门",
			Value = CategoryEnum._2门,
			Color = CategoryColorEnum.门数
		},
		new CategorySelectedInfo
		{
			Label = "3门",
			Value = CategoryEnum._3门,
			Color = CategoryColorEnum.门数
		},
		new CategorySelectedInfo
		{
			Label = "4门",
			Value = CategoryEnum._4门,
			Color = CategoryColorEnum.门数
		},
		new CategorySelectedInfo
		{
			Label = "5门",
			Value = CategoryEnum._5门,
			Color = CategoryColorEnum.门数
		}
	};

	public ObservableCollection<CategorySelectedInfo> PartCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "1段",
			Value = CategoryEnum._1段
		},
		new CategorySelectedInfo
		{
			Label = "2段",
			Value = CategoryEnum._2段
		},
		new CategorySelectedInfo
		{
			Label = "3段",
			Value = CategoryEnum._3段
		},
		new CategorySelectedInfo
		{
			Label = "4段",
			Value = CategoryEnum._4段
		},
		new CategorySelectedInfo
		{
			Label = "5段",
			Value = CategoryEnum._5段
		},
		new CategorySelectedInfo
		{
			Label = "6段",
			Value = CategoryEnum._6段
		},
		new CategorySelectedInfo
		{
			Label = "7段",
			Value = CategoryEnum._7段
		}
	};

	public ObservableCollection<CategorySelectedInfo> PoultryOrBeastCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "家禽",
			Value = CategoryEnum.家禽,
			Color = CategoryColorEnum.家野
		},
		new CategorySelectedInfo
		{
			Label = "野兽",
			Value = CategoryEnum.野兽,
			Color = CategoryColorEnum.家野
		}
	};

	public ObservableCollection<CategorySelectedInfo> SingleOrDoubleCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "单数",
			Value = CategoryEnum.单,
			Color = CategoryColorEnum.单双
		},
		new CategorySelectedInfo
		{
			Label = "双数",
			Value = CategoryEnum.双,
			Color = CategoryColorEnum.单双
		}
	};

	public ObservableCollection<CategorySelectedInfo> BigOrLowCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "大数",
			Value = CategoryEnum.大,
			Color = CategoryColorEnum.大小
		},
		new CategorySelectedInfo
		{
			Label = "小数",
			Value = CategoryEnum.小,
			Color = CategoryColorEnum.大小
		}
	};

	public ObservableCollection<CategorySelectedInfo> HalfSingleOrDoubleCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "大单",
			Value = CategoryEnum.大单,
			Color = CategoryColorEnum.半单双
		},
		new CategorySelectedInfo
		{
			Label = "小单",
			Value = CategoryEnum.小单,
			Color = CategoryColorEnum.半单双
		},
		new CategorySelectedInfo
		{
			Label = "大双",
			Value = CategoryEnum.大双,
			Color = CategoryColorEnum.半单双
		},
		new CategorySelectedInfo
		{
			Label = "小双",
			Value = CategoryEnum.小双,
			Color = CategoryColorEnum.半单双
		}
	};

	public ObservableCollection<CategorySelectedInfo> MergeSingleOrDoubleCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "合单",
			Value = CategoryEnum.合单,
			Color = CategoryColorEnum.合单双
		},
		new CategorySelectedInfo
		{
			Label = "合双",
			Value = CategoryEnum.合双,
			Color = CategoryColorEnum.合单双
		}
	};

	public ObservableCollection<CategorySelectedInfo> MergeBigOrLowCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "合大",
			Value = CategoryEnum.合大,
			Color = CategoryColorEnum.合大小
		},
		new CategorySelectedInfo
		{
			Label = "合小",
			Value = CategoryEnum.合小,
			Color = CategoryColorEnum.合大小
		}
	};

	public ObservableCollection<CategorySelectedInfo> RgbCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "红",
			Value = CategoryEnum.红,
			Color = CategoryColorEnum.波色
		},
		new CategorySelectedInfo
		{
			Label = "蓝",
			Value = CategoryEnum.蓝,
			Color = CategoryColorEnum.波色
		},
		new CategorySelectedInfo
		{
			Label = "绿",
			Value = CategoryEnum.绿,
			Color = CategoryColorEnum.波色
		}
	};

	public ObservableCollection<CategorySelectedInfo> HalfRgbCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "红单",
			Value = CategoryEnum.红单,
			Color = CategoryColorEnum.半波
		},
		new CategorySelectedInfo
		{
			Label = "红双",
			Value = CategoryEnum.红双,
			Color = CategoryColorEnum.半波
		},
		new CategorySelectedInfo
		{
			Label = "绿单",
			Value = CategoryEnum.绿单,
			Color = CategoryColorEnum.半波
		},
		new CategorySelectedInfo
		{
			Label = "绿双",
			Value = CategoryEnum.绿双,
			Color = CategoryColorEnum.半波
		},
		new CategorySelectedInfo
		{
			Label = "蓝单",
			Value = CategoryEnum.蓝单,
			Color = CategoryColorEnum.半波
		},
		new CategorySelectedInfo
		{
			Label = "蓝双",
			Value = CategoryEnum.蓝双,
			Color = CategoryColorEnum.半波
		}
	};

	public ObservableCollection<CategorySelectedInfo> HeadCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "0头",
			Value = CategoryEnum._0头,
			Color = CategoryColorEnum.头数
		},
		new CategorySelectedInfo
		{
			Label = "1头",
			Value = CategoryEnum._1头,
			Color = CategoryColorEnum.头数
		},
		new CategorySelectedInfo
		{
			Label = "2头",
			Value = CategoryEnum._2头,
			Color = CategoryColorEnum.头数
		},
		new CategorySelectedInfo
		{
			Label = "3头",
			Value = CategoryEnum._3头,
			Color = CategoryColorEnum.头数
		},
		new CategorySelectedInfo
		{
			Label = "4头",
			Value = CategoryEnum._4头,
			Color = CategoryColorEnum.头数
		}
	};

	public ObservableCollection<CategorySelectedInfo> HeadSingleOrDoubleCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "0头单",
			Value = CategoryEnum._0头单,
			Color = CategoryColorEnum.头单双
		},
		new CategorySelectedInfo
		{
			Label = "1头单",
			Value = CategoryEnum._1头单,
			Color = CategoryColorEnum.头单双
		},
		new CategorySelectedInfo
		{
			Label = "2头单",
			Value = CategoryEnum._2头单,
			Color = CategoryColorEnum.头单双
		},
		new CategorySelectedInfo
		{
			Label = "3头单",
			Value = CategoryEnum._3头单,
			Color = CategoryColorEnum.头单双
		},
		new CategorySelectedInfo
		{
			Label = "4头单",
			Value = CategoryEnum._4头单,
			Color = CategoryColorEnum.头单双
		},
		new CategorySelectedInfo
		{
			Label = "0头双",
			Value = CategoryEnum._0头双,
			Color = CategoryColorEnum.头单双
		},
		new CategorySelectedInfo
		{
			Label = "1头双",
			Value = CategoryEnum._1头双,
			Color = CategoryColorEnum.头单双
		},
		new CategorySelectedInfo
		{
			Label = "2头双",
			Value = CategoryEnum._2头双,
			Color = CategoryColorEnum.头单双
		},
		new CategorySelectedInfo
		{
			Label = "3头双",
			Value = CategoryEnum._3头双,
			Color = CategoryColorEnum.头单双
		},
		new CategorySelectedInfo
		{
			Label = "4头双",
			Value = CategoryEnum._4头双,
			Color = CategoryColorEnum.头单双
		}
	};

	public ObservableCollection<CategorySelectedInfo> TailCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "0尾",
			Value = CategoryEnum._0尾,
			Color = CategoryColorEnum.尾数
		},
		new CategorySelectedInfo
		{
			Label = "1尾",
			Value = CategoryEnum._1尾,
			Color = CategoryColorEnum.尾数
		},
		new CategorySelectedInfo
		{
			Label = "2尾",
			Value = CategoryEnum._2尾,
			Color = CategoryColorEnum.尾数
		},
		new CategorySelectedInfo
		{
			Label = "3尾",
			Value = CategoryEnum._3尾,
			Color = CategoryColorEnum.尾数
		},
		new CategorySelectedInfo
		{
			Label = "4尾",
			Value = CategoryEnum._4尾,
			Color = CategoryColorEnum.尾数
		},
		new CategorySelectedInfo
		{
			Label = "5尾",
			Value = CategoryEnum._5尾,
			Color = CategoryColorEnum.尾数
		},
		new CategorySelectedInfo
		{
			Label = "6尾",
			Value = CategoryEnum._6尾,
			Color = CategoryColorEnum.尾数
		},
		new CategorySelectedInfo
		{
			Label = "7尾",
			Value = CategoryEnum._7尾,
			Color = CategoryColorEnum.尾数
		},
		new CategorySelectedInfo
		{
			Label = "8尾",
			Value = CategoryEnum._8尾,
			Color = CategoryColorEnum.尾数
		},
		new CategorySelectedInfo
		{
			Label = "9尾",
			Value = CategoryEnum._9尾,
			Color = CategoryColorEnum.尾数
		}
	};

	public ObservableCollection<CategorySelectedInfo> BigOrLowTailCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "大尾",
			Value = CategoryEnum.大尾,
			Color = CategoryColorEnum.大小尾
		},
		new CategorySelectedInfo
		{
			Label = "小尾",
			Value = CategoryEnum.小尾,
			Color = CategoryColorEnum.大小尾
		}
	};

	public ObservableCollection<CategorySelectedInfo> MergeCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "1合",
			Value = CategoryEnum._1合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "2合",
			Value = CategoryEnum._2合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "3合",
			Value = CategoryEnum._3合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "4合",
			Value = CategoryEnum._4合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "5合",
			Value = CategoryEnum._5合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "6合",
			Value = CategoryEnum._6合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "7合",
			Value = CategoryEnum._7合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "8合",
			Value = CategoryEnum._8合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "9合",
			Value = CategoryEnum._9合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "10合",
			Value = CategoryEnum._10合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "11合",
			Value = CategoryEnum._11合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "12合",
			Value = CategoryEnum._12合,
			Color = CategoryColorEnum.合数
		},
		new CategorySelectedInfo
		{
			Label = "13合",
			Value = CategoryEnum._13合,
			Color = CategoryColorEnum.合数
		}
	};

	public ObservableCollection<CategorySelectedInfo> MergeTailCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "0合尾",
			Value = CategoryEnum._0合尾,
			Color = CategoryColorEnum.合尾数
		},
		new CategorySelectedInfo
		{
			Label = "1合尾",
			Value = CategoryEnum._1合尾,
			Color = CategoryColorEnum.合尾数
		},
		new CategorySelectedInfo
		{
			Label = "2合尾",
			Value = CategoryEnum._2合尾,
			Color = CategoryColorEnum.合尾数
		},
		new CategorySelectedInfo
		{
			Label = "3合尾",
			Value = CategoryEnum._3合尾,
			Color = CategoryColorEnum.合尾数
		},
		new CategorySelectedInfo
		{
			Label = "4合尾",
			Value = CategoryEnum._4合尾,
			Color = CategoryColorEnum.合尾数
		},
		new CategorySelectedInfo
		{
			Label = "5合尾",
			Value = CategoryEnum._5合尾,
			Color = CategoryColorEnum.合尾数
		},
		new CategorySelectedInfo
		{
			Label = "6合尾",
			Value = CategoryEnum._6合尾,
			Color = CategoryColorEnum.合尾数
		},
		new CategorySelectedInfo
		{
			Label = "7合尾",
			Value = CategoryEnum._7合尾,
			Color = CategoryColorEnum.合尾数
		},
		new CategorySelectedInfo
		{
			Label = "8合尾",
			Value = CategoryEnum._8合尾,
			Color = CategoryColorEnum.合尾数
		},
		new CategorySelectedInfo
		{
			Label = "9合尾",
			Value = CategoryEnum._9合尾,
			Color = CategoryColorEnum.合尾数
		}
	};

	public ObservableCollection<CategorySelectedInfo> FiveElementCategoryList { get; } = new ObservableCollection<CategorySelectedInfo>
	{
		new CategorySelectedInfo
		{
			Label = "金",
			Value = CategoryEnum.金,
			Color = CategoryColorEnum.五行
		},
		new CategorySelectedInfo
		{
			Label = "木",
			Value = CategoryEnum.木,
			Color = CategoryColorEnum.五行
		},
		new CategorySelectedInfo
		{
			Label = "水",
			Value = CategoryEnum.水,
			Color = CategoryColorEnum.五行
		},
		new CategorySelectedInfo
		{
			Label = "火",
			Value = CategoryEnum.火,
			Color = CategoryColorEnum.五行
		},
		new CategorySelectedInfo
		{
			Label = "土",
			Value = CategoryEnum.土,
			Color = CategoryColorEnum.五行
		}
	};

	[Obsolete]
	public string OfficialUrl
	{
		get
		{
			return officialUrl;
		}
		set
		{
			officialUrl = value;
		}
	}

	[Obsolete]
	public string AppTitle
	{
		get
		{
			return appTitle;
		}
		set
		{
			appTitle = value;
		}
	}

	public ObservableCollection<StatisticationItemModel> TmpResultModelList
	{
		get
		{
			return tmpResultModelList;
		}
		set
		{
			tmpResultModelList = value;
		}
	}

	public bool IsLockKillOrOutCode
	{
		get
		{
			return isLockKillOrOutCode;
		}
		set
		{
			if (isLockKillOrOutCode != value)
			{
				isLockKillOrOutCode = value;
				RaisePropertyChanged("IsLockKillOrOutCode");
			}
		}
	}

	public bool ToolModeChanging
	{
		get
		{
			return toolModeChanging;
		}
		set
		{
			if (toolModeChanging != value)
			{
				toolModeChanging = value;
				RaisePropertyChanged("ToolModeChanging");
			}
		}
	}

	public void ClearInputData()
	{
		inputData = "";
		RaisePropertyChanged("InputData");
	}

	public void AddValueToInputData(string value)
	{
		string text = inputData.TrimEnd() + " ";
		string text2 = text + value;
		if (!(text2 == text))
		{
			inputData = text2;
			RaisePropertyChanged("InputData");
		}
	}

	public void ResetHeadCategoryList(ToolNumModeEnum numMode)
	{
		HeadCategoryList.Clear();
		int num = 4;
		switch (numMode)
		{
		case ToolNumModeEnum._49码:
			num = 4;
			break;
		case ToolNumModeEnum._61码:
			num = 6;
			break;
		}
		_ = SettingOption.Instance.ToolMode;
		for (int i = 0; i < num + 1; i++)
		{
			CategorySelectedInfo item = new CategorySelectedInfo
			{
				Label = $"{i}头",
				Value = (CategoryEnum)(600uL + (ulong)i),
				Color = CategoryColorEnum.头数
			};
			HeadCategoryList.Add(item);
		}
	}

	public void ResetHeadSingleOrDoubleCategoryList(ToolNumModeEnum numMode)
	{
		HeadSingleOrDoubleCategoryList.Clear();
		int num = 4;
		switch (numMode)
		{
		case ToolNumModeEnum._49码:
			num = 4;
			break;
		case ToolNumModeEnum._61码:
			num = 6;
			break;
		}
		for (int i = 0; i < num + 1; i++)
		{
			CategorySelectedInfo item = new CategorySelectedInfo
			{
				Label = $"{i}头单",
				Value = (CategoryEnum)(610uL + (ulong)i),
				Color = CategoryColorEnum.头单双
			};
			HeadSingleOrDoubleCategoryList.Add(item);
		}
		for (int j = 0; j < num + 1; j++)
		{
			CategorySelectedInfo item2 = new CategorySelectedInfo
			{
				Label = $"{j}头双",
				Value = (CategoryEnum)(620uL + (ulong)j),
				Color = CategoryColorEnum.头单双
			};
			HeadSingleOrDoubleCategoryList.Add(item2);
		}
	}

	public void ResetMergeCategoryList(ToolNumModeEnum numMode)
	{
		MergeCategoryList.Clear();
		int num = 13;
		switch (numMode)
		{
		case ToolNumModeEnum._49码:
			num = 13;
			break;
		case ToolNumModeEnum._61码:
			num = 14;
			break;
		}
		for (int i = 0; i < num; i++)
		{
			CategorySelectedInfo item = new CategorySelectedInfo
			{
				Label = $"{i + 1}合",
				Value = (CategoryEnum)(201uL + (ulong)i),
				Color = CategoryColorEnum.合数
			};
			MergeCategoryList.Add(item);
		}
	}

	public ObservableCollection<CategorySelectedInfo>[] _Arr()
	{
		return new ObservableCollection<CategorySelectedInfo>[17]
		{
			DoorCategoryList, PartCategoryList, PoultryOrBeastCategoryList, SingleOrDoubleCategoryList, BigOrLowCategoryList, HalfSingleOrDoubleCategoryList, MergeSingleOrDoubleCategoryList, MergeBigOrLowCategoryList, RgbCategoryList, HalfRgbCategoryList,
			HeadCategoryList, HeadSingleOrDoubleCategoryList, TailCategoryList, BigOrLowTailCategoryList, MergeCategoryList, MergeTailCategoryList, FiveElementCategoryList
		};
	}

	public void ResetForToolMode(ToolModeEnum toolMode)
	{
		ObservableCollection<CategorySelectedInfo>[] array = _Arr();
		switch (toolMode)
		{
		case ToolModeEnum.挑码:
		{
			foreach (ObservableCollection<CategorySelectedInfo> observableCollection2 in array)
			{
				for (int m = 0; m < observableCollection2.Count; m++)
				{
					CategorySelectedInfo categorySelectedInfo3 = observableCollection2[m];
					categorySelectedInfo3.Selected = true;
					categorySelectedInfo3.IsKillCode = false;
					categorySelectedInfo3.IsOutCode = false;
				}
			}
			for (int n = 0; n < ZodiacCategoryList.Count; n++)
			{
				CategorySelectedInfo categorySelectedInfo4 = ZodiacCategoryList[n];
				categorySelectedInfo4.Selected = true;
				categorySelectedInfo4.IsKillCode = false;
				categorySelectedInfo4.IsOutCode = false;
			}
			break;
		}
		case ToolModeEnum.统计器:
		{
			for (int num = 0; num < zodiacCategoryListForTongji.Count; num++)
			{
				zodiacCategoryListForTongji[num].Selected = false;
			}
			foreach (ObservableCollection<CategorySelectedInfo> observableCollection3 in array)
			{
				for (int num3 = 0; num3 < observableCollection3.Count; num3++)
				{
					observableCollection3[num3].Selected = false;
				}
			}
			break;
		}
		case ToolModeEnum.筛选:
		{
			for (int i = 0; i < ZodiacCategoryList.Count; i++)
			{
				CategorySelectedInfo categorySelectedInfo = ZodiacCategoryList[i];
				categorySelectedInfo.Selected = false;
				categorySelectedInfo.IsKillCode = false;
				categorySelectedInfo.IsOutCode = false;
				categorySelectedInfo.SelectedNum = 0;
			}
			foreach (ObservableCollection<CategorySelectedInfo> observableCollection in array)
			{
				for (int k = 0; k < observableCollection.Count; k++)
				{
					CategorySelectedInfo categorySelectedInfo2 = observableCollection[k];
					categorySelectedInfo2.Selected = false;
					categorySelectedInfo2.IsKillCode = false;
					categorySelectedInfo2.IsOutCode = false;
					categorySelectedInfo2.SelectedNum = 0;
				}
			}
			break;
		}
		}
	}

	public void SetSelected(bool selected)
	{
		ObservableCollection<CategorySelectedInfo>[] array = _Arr();
		for (int i = 0; i < ZodiacCategoryList.Count; i++)
		{
			CategorySelectedInfo categorySelectedInfo = ZodiacCategoryList[i];
			categorySelectedInfo.Selected = selected;
			categorySelectedInfo.IsKillCode = false;
			categorySelectedInfo.IsOutCode = false;
		}
		foreach (ObservableCollection<CategorySelectedInfo> observableCollection in array)
		{
			for (int k = 0; k < observableCollection.Count; k++)
			{
				CategorySelectedInfo categorySelectedInfo2 = observableCollection[k];
				categorySelectedInfo2.Selected = selected;
				categorySelectedInfo2.IsKillCode = false;
				categorySelectedInfo2.IsOutCode = false;
			}
		}
		for (int l = 0; l < BallManager.Instance.BallList.Count; l++)
		{
			BallManager.Instance.BallList[l].Selected = selected;
			BallManager.Instance.BallList[l].SelectedManual = selected;
			BallManager.Instance.BallList[l].IsKillCode = false;
			BallManager.Instance.BallList[l].IsOutCode = false;
		}
		BallManager.Instance.ComputeSelectedCount();
	}

	public void ResetZodiacCategoryFromMemo(List<object> arr)
	{
		List<CategoryEnum> list = new List<CategoryEnum>();
		for (int i = 0; i < arr.Count; i++)
		{
			if (ushort.TryParse(arr[i].ToString(), out var result))
			{
				list.Add((CategoryEnum)result);
			}
		}
		for (int j = 0; j < ZodiacCategoryList.Count; j++)
		{
			CategorySelectedInfo categorySelectedInfo = ZodiacCategoryList[j];
			categorySelectedInfo.Selected = true;
			foreach (CategoryEnum item in list)
			{
				if (item == categorySelectedInfo.Value)
				{
					categorySelectedInfo.Selected = false;
				}
			}
		}
	}

	public void ResetOtherCategoryFromMemo(List<object> arr)
	{
		List<CategoryEnum> list = new List<CategoryEnum>();
		for (int i = 0; i < arr.Count; i++)
		{
			if (ushort.TryParse(arr[i].ToString(), out var result))
			{
				list.Add((CategoryEnum)result);
			}
		}
		ObservableCollection<CategorySelectedInfo>[] array = _Arr();
		for (int j = 0; j < array.Length; j++)
		{
			foreach (CategorySelectedInfo item in array[j])
			{
				item.Selected = true;
				foreach (CategoryEnum item2 in list)
				{
					if (item2 == item.Value)
					{
						item.Selected = false;
					}
				}
			}
		}
	}

	public List<ushort> GetNotSelectedZodiacCategoryArr()
	{
		List<ushort> list = new List<ushort>();
		ObservableCollection<CategorySelectedInfo> zodiacCategoryList = ZodiacCategoryList;
		for (int i = 0; i < zodiacCategoryList.Count; i++)
		{
			CategorySelectedInfo categorySelectedInfo = zodiacCategoryList[i];
			if (!categorySelectedInfo.Selected)
			{
				list.Add((ushort)categorySelectedInfo.Value);
			}
		}
		return list;
	}

	public List<ushort> GetNotSelectedCategoryArr()
	{
		List<ushort> list = new List<ushort>();
		ObservableCollection<CategorySelectedInfo>[] array = _Arr();
		foreach (ObservableCollection<CategorySelectedInfo> observableCollection in array)
		{
			for (int j = 0; j < observableCollection.Count; j++)
			{
				CategorySelectedInfo categorySelectedInfo = observableCollection[j];
				if (!categorySelectedInfo.Selected)
				{
					list.Add((ushort)categorySelectedInfo.Value);
				}
			}
		}
		return list;
	}
}
