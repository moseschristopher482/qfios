using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.controller.tm_tool;

public class BallManager : INotifyPropertyChanged
{
	private static BallManager? instance;

	public readonly ObservableCollection<SelectedInfo<CategoryEnum>> readonlyZodiacs = new ObservableCollection<SelectedInfo<CategoryEnum>>
	{
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.鼠,
			Label = "鼠",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.牛,
			Label = "牛",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.虎,
			Label = "虎",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.兔,
			Label = "兔",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.龙,
			Label = "龙",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.蛇,
			Label = "蛇",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.马,
			Label = "马",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.羊,
			Label = "羊",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.猴,
			Label = "猴",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.鸡,
			Label = "鸡",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.狗,
			Label = "狗",
			Color = CategoryColorEnum.生肖
		},
		new SelectedInfo<CategoryEnum>
		{
			Value = CategoryEnum.猪,
			Label = "猪",
			Color = CategoryColorEnum.生肖
		}
	};

	private ObservableCollection<Ball> ballList = new ObservableCollection<Ball>();

	private uint selectedBallNum;

	private DateTime createTime = DateTime.Now;

	public static BallManager Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new BallManager();
				instance.CreateBalls();
			}
			return instance;
		}
	}

	public ObservableCollection<Ball> BallList
	{
		get
		{
			return ballList;
		}
		set
		{
			ballList = value;
		}
	}

	public uint SelectedBallNum
	{
		get
		{
			return selectedBallNum;
		}
		set
		{
			if (selectedBallNum != value)
			{
				selectedBallNum = value;
				RaisePropertyChanged("SelectedBallNum");
			}
		}
	}

	public DateTime CreateTime
	{
		get
		{
			return createTime;
		}
		set
		{
			if (!(createTime == value))
			{
				createTime = value;
				RaisePropertyChanged("CreateTime");
				CreateBalls(createTime);
			}
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	public virtual void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	public Ball GetBallFromNum(uint num)
	{
		for (int i = 0; i < ballList.Count; i++)
		{
			Ball ball = ballList[i];
			if (ball.Num == num)
			{
				return ball;
			}
		}
		return null;
	}

	public void ResetForToolMode(ToolModeEnum toolMode)
	{
		switch (toolMode)
		{
		case ToolModeEnum.挑码:
		{
			for (int j = 0; j < BallList.Count; j++)
			{
				BallList[j].Selected = true;
				BallList[j].SelectedManual = true;
				BallList[j].IsKillCode = false;
				BallList[j].IsOutCode = false;
			}
			break;
		}
		case ToolModeEnum.统计器:
		{
			for (int k = 0; k < BallList.Count; k++)
			{
				BallList[k].Selected = false;
				BallList[k].SelectedManual = false;
				BallList[k].IsKillCode = false;
				BallList[k].IsOutCode = false;
			}
			break;
		}
		case ToolModeEnum.筛选:
		{
			for (int i = 0; i < BallList.Count; i++)
			{
				BallList[i].Selected = false;
				BallList[i].SelectedManual = true;
			}
			break;
		}
		}
		ComputeSelectedCount();
	}

	public void CreateBalls()
	{
		CreateBalls(CreateTime);
	}

	protected void CreateBalls(List<Ball> balls, ObservableCollection<CategoryEnum> _zodiacs)
	{
		TmToolSetting.Instance.ResetForNumMode(SettingOption.Instance.NumMode);
		BallList.Clear();
		for (int i = 0; i < balls.Count; i++)
		{
			BallList.Add(balls[i]);
		}
		MyGlobalData.Instance.ZodiacCategoryList.Clear();
		for (int j = 0; j < _zodiacs.Count; j++)
		{
			MyGlobalData.Instance.ZodiacCategoryList.Add(new CategorySelectedInfo
			{
				Value = _zodiacs[j],
				Label = BallTool.FormatZodiacLabelFromCategory(_zodiacs[j]),
				Color = CategoryColorEnum.生肖,
				Selected = true
			});
		}
		MyGlobalData.Instance.ZodiacCategoryListForTongji.Clear();
		for (int k = 0; k < BallTool.ReadOnlyZodiacValues.Length; k++)
		{
			MyGlobalData.Instance.ZodiacCategoryListForTongji.Add(new CategorySelectedInfo
			{
				Value = BallTool.ReadOnlyZodiacValues[k],
				Label = BallTool.FormatZodiacLabelFromCategory(BallTool.ReadOnlyZodiacValues[k]),
				Color = CategoryColorEnum.生肖,
				Selected = false
			});
		}
		ComputeSelectedCount();
	}

	public void CreateBalls(DateTime date)
	{
		ToolNumModeEnum numMode = SettingOption.Instance.NumMode;
		Task.Run(() =>
		{
			List<Ball> balls = BallTool.CreateBalls(date, numMode);
			ObservableCollection<CategoryEnum> _zodiacs = BallTool.GetNowZodiacs(date);
			MainThreadStaticClass.InvokeOnMainThread(() =>
			{
				CreateBalls(balls, _zodiacs);
			});
		});
	}

	public string CreateBallToCopyString()
	{
		DateTime now = DateTime.Now;
		List<string> list = new List<string>();
		for (int i = 0; i < ballList.Count; i++)
		{
			if (ballList[i].Selected)
			{
				list.Add(ballList[i].Num.ToString().PadLeft(2, '0'));
			}
		}
		string value = string.Join(" ", list.ToArray());
		return $"挑码结果:{value} (共{SelectedBallNum}码)\r\n\r\n[{now.ToString("yyyy/M/d HH:mm:ss")}]";
	}

	public void ComputeSelectedCount()
	{
		uint num = 0u;
		for (int i = 0; i < ballList.Count; i++)
		{
			if (ballList[i].Selected)
			{
				num++;
			}
		}
		SelectedBallNum = num;
	}

	public List<uint> GetBallNumsFromCategory(CategoryEnum category)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < ballList.Count; i++)
		{
			if (ballList[i].Categorys.Contains(category))
			{
				list.Add(ballList[i].Num);
			}
			if (ballList[i].Zodiac == category)
			{
				list.Add(ballList[i].Num);
			}
			if (ballList[i].FiveElement == category)
			{
				list.Add(ballList[i].Num);
			}
		}
		return list;
	}

	public List<uint> GetNotSelectedBallArr()
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < ballList.Count; i++)
		{
			Ball ball = ballList[i];
			if (!ball.SelectedManual)
			{
				list.Add(ball.Num);
			}
		}
		return list;
	}

	public void ResetBallFromMemo(List<object> arr)
	{
		List<uint> list = new List<uint>();
		for (int i = 0; i < arr.Count; i++)
		{
			if (uint.TryParse(arr[i].ToString(), out var result))
			{
				list.Add(result);
			}
		}
		for (int j = 0; j < ballList.Count; j++)
		{
			Ball ball = ballList[j];
			ball.Selected = true;
			ball.SelectedManual = true;
			foreach (uint item in list)
			{
				if (item == ball.Num)
				{
					ball.SelectedManual = false;
					ball.Selected = false;
				}
			}
		}
	}
}
