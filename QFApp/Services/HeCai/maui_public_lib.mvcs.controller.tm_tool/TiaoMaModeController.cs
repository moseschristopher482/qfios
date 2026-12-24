using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.controller.tm_tool;

public class TiaoMaModeController : BaseViewModelV2
{
	private static TiaoMaModeController? instance;

	private bool showKillCode;

	private string killCodeStr = "";

	private TiaoMaSelectModeEnum tmSelecteMode;

	public static TiaoMaModeController Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new TiaoMaModeController();
			}
			return instance;
		}
	}

	public TiaoMaSelectModeEnum TmSelecteMode
	{
		get
		{
			return tmSelecteMode;
		}
		set
		{
			tmSelecteMode = value;
		}
	}

	public bool ShowKillCode
	{
		get
		{
			return showKillCode;
		}
		set
		{
			SetProperty<bool>(ref showKillCode, value, "ShowKillCode");
		}
	}

	public string KillCodeStr
	{
		get
		{
			return killCodeStr;
		}
		set
		{
			SetProperty<string>(ref killCodeStr, value, "KillCodeStr");
		}
	}

	private void outCode(ObservableCollection<CategorySelectedInfo> categorys)
	{
		for (int i = 0; i < categorys.Count; i++)
		{
			categorys[i].Selected = false;
		}
	}

	public void OutCode()
	{
		ObservableCollection<CategorySelectedInfo>[] array = MyGlobalData.Instance._Arr();
		outCode(MyGlobalData.Instance.ZodiacCategoryList);
		foreach (ObservableCollection<CategorySelectedInfo> categorys in array)
		{
			outCode(categorys);
		}
	}

	private void inverseArr(ObservableCollection<CategorySelectedInfo> categorys)
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < categorys.Count; i++)
		{
			if (categorys[i].Selected)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		if (num != 0 && num2 != 0)
		{
			for (int j = 0; j < categorys.Count; j++)
			{
				categorys[j].Inverse();
			}
		}
	}

	public void InverseCategory()
	{
		int num = 0;
		int num2 = 0;
		ObservableCollection<Ball> ballList = BallManager.Instance.BallList;
		for (int i = 0; i < ballList.Count; i++)
		{
			if (ballList[i].SelectedManual)
			{
				num++;
			}
			else
			{
				num2++;
			}
		}
		if (num != 0 && num2 != 0)
		{
			for (int j = 0; j < ballList.Count; j++)
			{
				ballList[j].Inverse();
			}
		}
		inverseArr(MyGlobalData.Instance.ZodiacCategoryList);
		ObservableCollection<CategorySelectedInfo>[] array = MyGlobalData.Instance._Arr();
		foreach (ObservableCollection<CategorySelectedInfo> categorys in array)
		{
			inverseArr(categorys);
		}
		ComputeBalls();
	}

	private void _computeBallsForCategory(ObservableCollection<CategorySelectedInfo> arr, ref List<CategoryEnum> notSelecteCategory)
	{
		for (int i = 0; i < arr.Count; i++)
		{
			CategorySelectedInfo categorySelectedInfo = arr[i];
			if (TmSelecteMode == TiaoMaSelectModeEnum.出码)
			{
				if (categorySelectedInfo.Selected && !notSelecteCategory.Contains(categorySelectedInfo.Value))
				{
					notSelecteCategory.Add(categorySelectedInfo.Value);
				}
			}
			else if (!categorySelectedInfo.Selected && !notSelecteCategory.Contains(categorySelectedInfo.Value))
			{
				notSelecteCategory.Add(categorySelectedInfo.Value);
			}
		}
	}

	private void computeBallForZodiac(ObservableCollection<CategorySelectedInfo> categorys, ref Ball ball)
	{
		for (int i = 0; i < categorys.Count; i++)
		{
			if (categorys[i].Selected && categorys[i].Value == ball.Zodiac)
			{
				ball.CompontNBum++;
			}
		}
	}

	private void computeBallForCategory(ObservableCollection<CategorySelectedInfo> categorys, ref Ball ball)
	{
		for (int i = 0; i < categorys.Count; i++)
		{
			if (categorys[i].Selected && (categorys[i].Value == ball.FiveElement || ball.Categorys.Contains(categorys[i].Value)))
			{
				ball.CompontNBum++;
			}
		}
	}

	public void ComputeBalls()
	{
		ObservableCollection<CategorySelectedInfo> zodiacCategoryList = MyGlobalData.Instance.ZodiacCategoryList;
		ObservableCollection<CategorySelectedInfo>[] array = MyGlobalData.Instance._Arr();
		for (int i = 0; i < BallManager.Instance.BallList.Count; i++)
		{
			BallManager.Instance.BallList[i].CompontNBum = 0;
		}
		bool flag = TmSelecteMode != TiaoMaSelectModeEnum.出码;
		if (SettingOption.Instance.ToolMode == ToolModeEnum.筛选)
		{
			for (int j = 0; j < BallManager.Instance.BallList.Count; j++)
			{
				Ball ball = BallManager.Instance.BallList[j];
				_ = ball.Categorys;
				computeBallForZodiac(zodiacCategoryList, ref ball);
				ObservableCollection<CategorySelectedInfo>[] array2 = array;
				foreach (ObservableCollection<CategorySelectedInfo> categorys in array2)
				{
					computeBallForCategory(categorys, ref ball);
				}
			}
			int num = BallManager.Instance.BallList.Max((Ball t) => t.CompontNBum);
			if (num > 0)
			{
				for (int num2 = 0; num2 < BallManager.Instance.BallList.Count; num2++)
				{
					Ball ball2 = BallManager.Instance.BallList[num2];
					if (ball2.CompontNBum == num)
					{
						ball2.Selected = flag;
					}
					else
					{
						ball2.Selected = !flag;
					}
				}
			}
			else
			{
				for (int num3 = 0; num3 < BallManager.Instance.BallList.Count; num3++)
				{
					BallManager.Instance.BallList[num3].Selected = !flag;
				}
			}
		}
		if (SettingOption.Instance.ToolMode == ToolModeEnum.挑码)
		{
			List<CategoryEnum> notSelecteCategory = new List<CategoryEnum>();
			_computeBallsForCategory(zodiacCategoryList, ref notSelecteCategory);
			foreach (ObservableCollection<CategorySelectedInfo> arr in array)
			{
				_computeBallsForCategory(arr, ref notSelecteCategory);
			}
			for (int num5 = 0; num5 < BallManager.Instance.BallList.Count; num5++)
			{
				Ball ball3 = BallManager.Instance.BallList[num5];
				bool selected = flag;
				List<CategoryEnum> categorys2 = ball3.Categorys;
				if (!ball3.SelectedManual)
				{
					selected = !flag;
				}
				if (notSelecteCategory.Contains(ball3.Zodiac))
				{
					selected = !flag;
				}
				if (notSelecteCategory.Contains(ball3.FiveElement))
				{
					selected = !flag;
				}
				for (int num6 = 0; num6 < categorys2.Count; num6++)
				{
					if (notSelecteCategory.Contains(categorys2[num6]))
					{
						selected = !flag;
					}
				}
				if (!ball3.IsKillCode && !ball3.IsOutCode)
				{
					ball3.Selected = selected;
				}
			}
		}
		BallManager.Instance.ComputeSelectedCount();
	}
}
