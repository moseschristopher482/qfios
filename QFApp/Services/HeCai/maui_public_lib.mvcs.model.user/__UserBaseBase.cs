using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.service;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.model.user;

public class __UserBaseBase : BaseViewModelV2, I_ServiceData, I_Form
{
	protected string nickName = "";

	protected string headImg = "";

	public virtual string NickName
	{
		get
		{
			return nickName;
		}
		set
		{
			SetProperty<string>(ref nickName, value, "NickName");
		}
	}

	public virtual string HeadImg
	{
		get
		{
			return HttpTool.FormatHttpUrl(headImg);
		}
		set
		{
			SetProperty<string>(ref headImg, value, "HeadImg");
		}
	}

	public virtual void Copy(Dictionary<string, object> data)
	{
		if (data.ContainsKey("nickname"))
		{
			nickName = data["nickname"].ToString();
		}
		if (data.ContainsKey("headimg"))
		{
			headImg = data["headimg"].ToString();
		}
	}

	public virtual void CopyFromOther(__UserBaseBase other)
	{
		NickName = other.NickName;
		HeadImg = other.HeadImg;
	}

	public virtual Dictionary<string, object> ToForm()
	{
		return new Dictionary<string, object>
		{
			{ "nickname", nickName },
			{ "headimg", HeadImg }
		};
	}
}
