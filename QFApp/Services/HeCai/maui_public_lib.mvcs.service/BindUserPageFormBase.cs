using System.Collections.Generic;

namespace QFApp.Services.HeCai.mvcs.service;

public class BindUserPageFormBase : PageFormBase, I_BindUserModel
{
	public uint BindUserId { get; set; }

	public override Dictionary<string, object> ToForm()
	{
		Dictionary<string, object> dictionary = base.ToForm();
		dictionary["bind_user_id"] = BindUserId;
		return dictionary;
	}
}
