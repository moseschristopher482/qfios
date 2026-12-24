using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.interfaces;
using QFApp.Services.HeCai.mvcs.model.user;
using QFApp.Services.HeCai.mvcs.service;

namespace QFApp.Services.HeCai.model;

public class _PostBaseModel : _BindUserBaseBase, I_ServiceData, I_PostDataModel
{
	private string uuid = string.Empty;

	private uint _period;

	private string year = string.Empty;

	private uint total_comment_num;

	private uint total_read_num;

	private uint totalLikeNum;

	private bool totalisLiked;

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

	public uint Period
	{
		get
		{
			return _period;
		}
		set
		{
			SetProperty<uint>(ref _period, value, "Period");
		}
	}

	public string Year
	{
		get
		{
			return year;
		}
		set
		{
			SetProperty<string>(ref year, value, "Year");
		}
	}

	public uint TotalReadNum
	{
		get
		{
			return total_read_num;
		}
		set
		{
			SetProperty<uint>(ref total_read_num, value, "TotalReadNum");
		}
	}

	public uint TotalCommentNum
	{
		get
		{
			return total_comment_num;
		}
		set
		{
			SetProperty<uint>(ref total_comment_num, value, "TotalCommentNum");
		}
	}

	public uint TotalLikeNum
	{
		get
		{
			return totalLikeNum;
		}
		set
		{
			SetProperty<uint>(ref totalLikeNum, value, "TotalLikeNum");
		}
	}

	public bool TodayIsLiked
	{
		get
		{
			return totalisLiked;
		}
		set
		{
			SetProperty<bool>(ref totalisLiked, value, "TodayIsLiked");
		}
	}

	public PostLotteryInfo LotteryInfo { get; } = new PostLotteryInfo();

	public void CopyOther(_PostBaseModel other)
	{
		CopyOther((_BindUserBaseBase)other);
		Uuid = other.Uuid;
		Period = other.Period;
		Year = other.Year;
		TotalReadNum = other.TotalReadNum;
		TotalCommentNum = other.TotalCommentNum;
		TotalLikeNum = other.TotalLikeNum;
		TodayIsLiked = other.TodayIsLiked;
		LotteryInfo.CopyOther(other.LotteryInfo);
	}

	public override void Copy(Dictionary<string, object> data)
	{
		base.Copy(data);
		if (data == null)
		{
			return;
		}
		try
		{
			if (data.ContainsKey("uuid"))
			{
				uuid = data["uuid"].ToString();
			}
			if (data.ContainsKey("period"))
			{
				uint.TryParse(data["period"].ToString(), out _period);
			}
			if (data.ContainsKey("year"))
			{
				year = data["year"].ToString();
			}
			if (data.ContainsKey("total_read_num"))
			{
				uint.TryParse(data["total_read_num"].ToString(), out total_read_num);
			}
			if (data.ContainsKey("total_comment_num "))
			{
				uint.TryParse(data["total_comment_num"].ToString(), out total_comment_num);
			}
			if (data.ContainsKey("total_like_num"))
			{
				uint.TryParse(data["total_like_num"].ToString(), out totalLikeNum);
			}
			if (data.ContainsKey("today_is_liked"))
			{
				bool.TryParse(data["today_is_liked"].ToString(), out totalisLiked);
			}
			if (data.ContainsKey("lottery_info"))
			{
				LotteryInfo.Copy(data["lottery_info"] as Dictionary<string, object>);
			}
		}
		catch (Exception)
		{
		}
	}
}
