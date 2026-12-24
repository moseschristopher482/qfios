using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.mvcs.service;

namespace QFApp.Services.HeCai.mvcs.model.user;

public class _BindUserBaseBase : __UserBaseBase, I_BindUserModel
{
	protected uint bindUserId;

	public virtual uint BindUserId
	{
		get
		{
			return bindUserId;
		}
		set
		{
			SetProperty<uint>(ref bindUserId, value, "BindUserId");
		}
	}

	public _BindUserBaseBase()
	{
	}

	public _BindUserBaseBase(Dictionary<string, object> data)
	{
		Copy(data);
	}

	public void CopyOther(_BindUserBaseBase other)
	{
		BindUserId = other.BindUserId;
	}

	public override void Copy(Dictionary<string, object> data)
	{
		base.Copy(data);
		if (data.ContainsKey("bind_user_id"))
		{
			uint.TryParse(data["bind_user_id"].ToString(), out bindUserId);
		}
	}

	public override Dictionary<string, object> ToForm()
	{
		Dictionary<string, object> dictionary = base.ToForm();
		dictionary["bind_user_id"] = BindUserId;
		return dictionary;
	}
}
