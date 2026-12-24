using System.Collections.Generic;

namespace QFApp.Services.HeCai.mvcs.service;

public class BindUserLotteryTypePageFormBase : LotteryTypePageFormBase
{
	public uint BindUserId { get; set; }

	public override Dictionary<string, object> ToForm()
	{
		Dictionary<string, object> dictionary = base.ToForm();
		dictionary["bind_user_id"] = BindUserId;
		return dictionary;
	}
}
