using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.service;

namespace QFApp.Services.HeCai.mvcs.model;

public class PostLotteryInfo : BaseViewModelV2, I_ServiceData
{
	private bool has_opened;

	private LotterBall speBall = new LotterBall();

	private DateTime lotteryTime = DateTime.Now;

	public List<LotterBall> Balls { get; set; } = new List<LotterBall>();

	public bool HasOpened
	{
		get
		{
			return has_opened;
		}
		set
		{
			SetProperty<bool>(ref has_opened, value, "HasOpened");
		}
	}

	public ObservableCollection<LotterBall> SixBalls { get; } = new ObservableCollection<LotterBall>();

	public LotterBall SpeBall
	{
		get
		{
			return speBall;
		}
		set
		{
			SetProperty<LotterBall>(ref speBall, value, "SpeBall");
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

	public void CopyOther(PostLotteryInfo other)
	{
		HasOpened = other.HasOpened;
		Balls = other.Balls.ToList();
		SixBalls.Clear();
		for (int i = 0; i < Balls.Count; i++)
		{
			LotterBall item = Balls[i];
			if (i < Balls.Count - 1)
			{
				SixBalls.Add(item);
			}
			else
			{
				SpeBall = item;
			}
		}
		LotteryTime = other.LotteryTime;
	}

	public void Copy(Dictionary<string, object> data)
	{
		if (data.ContainsKey("has_opened"))
		{
			bool.TryParse(data["has_opened"].ToString(), out has_opened);
		}
		if (data.ContainsKey("balls"))
		{
			List<object> list = data["balls"] as List<object>;
			Balls.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				LotterBall lotterBall = new LotterBall();
				lotterBall.CopyFromObj(list[i] as Dictionary<string, object>);
				if (i < list.Count - 1)
				{
					SixBalls.Add(lotterBall);
				}
				else
				{
					SpeBall = lotterBall;
				}
				Balls.Add(lotterBall);
			}
		}
		if (data.ContainsKey("lottery_time"))
		{
			DateTime.TryParse(data["lottery_time"].ToString(), out lotteryTime);
		}
	}
}
