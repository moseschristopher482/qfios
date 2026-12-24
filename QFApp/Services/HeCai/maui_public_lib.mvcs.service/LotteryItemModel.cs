using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.model;

namespace QFApp.Services.HeCai.mvcs.service;

public class LotteryItemModel : BaseViewModelV2, I_ServiceData
{
	private string uuid;

	private LotteryTypeEnum lotteryType;

	private string lotteryTypeName;

	private uint period;

	private uint nextPeriod;

	private DateTime lotteryTime;

	private DateTime nextLotteryTime;

	private List<LotterBall> balls = new List<LotterBall>();

	private List<LotterBall> sixBalls = new List<LotterBall>();

	private LotterBall speBall = new LotterBall();

	private TimeSpan nextShutDownTime = TimeSpan.Zero;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? routerLotterySinglePageCommand;

	public uint Period
	{
		get
		{
			return period;
		}
		set
		{
			SetProperty<uint>(ref period, value, "Period");
		}
	}

	public uint NextPeriod
	{
		get
		{
			return nextPeriod;
		}
		set
		{
			SetProperty<uint>(ref nextPeriod, value, "NextPeriod");
		}
	}

	public DateTime LotteryTime
	{
		get
		{
			return lotteryTime;
		}
		set
		{
			SetProperty<DateTime>(ref lotteryTime, value, "LotteryTime");
		}
	}

	public DateTime NextLotteryTime
	{
		get
		{
			return nextLotteryTime;
		}
		set
		{
			SetProperty<DateTime>(ref nextLotteryTime, value, "NextLotteryTime");
		}
	}

	public List<LotterBall> Balls
	{
		get
		{
			return balls;
		}
		set
		{
			balls = value;
		}
	}

	public LotteryTypeEnum LotteryType
	{
		get
		{
			return lotteryType;
		}
		set
		{
			lotteryType = value;
		}
	}

	public string LotteryTypeName
	{
		get
		{
			return lotteryTypeName;
		}
		set
		{
			lotteryTypeName = value;
		}
	}

	public string Uuid
	{
		get
		{
			return uuid;
		}
		set
		{
			uuid = value;
		}
	}

	public List<LotterBall> SixBalls
	{
		get
		{
			return sixBalls;
		}
		set
		{
			sixBalls = value;
		}
	}

	public LotterBall SpeBall
	{
		get
		{
			return speBall;
		}
		set
		{
			speBall = value;
		}
	}

	public TimeSpan NextShutDownTime
	{
		get
		{
			return nextShutDownTime;
		}
		set
		{
			SetProperty<TimeSpan>(ref nextShutDownTime, value, "NextShutDownTime");
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand RouterLotterySinglePageCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = routerLotterySinglePageCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)RouterLotterySinglePage);
				AsyncRelayCommand val2 = val;
				routerLotterySinglePageCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	public void Copy(Dictionary<string, object> obj)
	{
		if (obj == null)
		{
			return;
		}
		try
		{
			if (obj.ContainsKey("uuid"))
			{
				uuid = obj["uuid"].ToString();
			}
			if (obj.ContainsKey("lottery_type") && byte.TryParse(obj["lottery_type"].ToString(), out var result))
			{
				lotteryType = (LotteryTypeEnum)result;
			}
			if (obj.ContainsKey("lottery_type_name"))
			{
				lotteryTypeName = obj["lottery_type_name"].ToString();
			}
			if (obj.ContainsKey("period"))
			{
				uint.TryParse(obj["period"].ToString(), out period);
			}
			if (obj.ContainsKey("lottery_time"))
			{
				DateTime.TryParse(obj["lottery_time"].ToString(), out lotteryTime);
			}
			if (obj.ContainsKey("next_lottery_time"))
			{
				DateTime.TryParse(obj["next_lottery_time"]?.ToString(), out nextLotteryTime);
			}
			if (NextLotteryTime.Year > LotteryTime.Year)
			{
				nextPeriod = 1u;
			}
			else
			{
				nextPeriod = period + 1;
			}
			Balls.Clear();
			if (!obj.ContainsKey("balls") || !(obj["balls"] is List<object> list))
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				Dictionary<string, object> dictionary = list[i] as Dictionary<string, object>;
				LotterBall lotterBall = new LotterBall();
				if (dictionary != null)
				{
					lotterBall.CopyFromObj(dictionary);
					if (i < list.Count - 1)
					{
						SixBalls.Add(lotterBall);
					}
					else
					{
						speBall = lotterBall;
					}
					Balls.Add(lotterBall);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private async Task RouterLotterySinglePage()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>
		{
			{ "LotteryType", lotteryType },
			{ "hide_status_space", true }
		};
		await HeCaiNav.GoAsync("LotterSingleListPage", dictionary);
	}
}
