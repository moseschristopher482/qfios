using System.Collections.Generic;
using QFApp.Services.HeCai.model;

namespace QFApp.Services.HeCai.mvcs.service;

public class PageFormBase : BaseViewModelV2, I_PageForm, I_Form
{
	public virtual string Token { get; set; } = string.Empty;

	public uint Page { get; set; } = 1u;

	public uint PageSize { get; set; } = 20u;

	public virtual void CopyOther(PageFormBase other)
	{
		if (other != null)
		{
			Page = other.Page;
			PageSize = other.PageSize;
		}
	}

	public virtual Dictionary<string, object> ToForm()
	{
		return new Dictionary<string, object>
		{
			["token"] = Token,
			["page"] = Page,
			["pageSize"] = PageSize
		};
	}
}
