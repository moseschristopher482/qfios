using System.Collections.Generic;
using QFApp.Services.HeCai.model;

namespace QFApp.Services.HeCai.mvcs.service;

public class FormBase : BaseViewModelV2, I_Form
{
	public virtual Dictionary<string, object> ToForm()
	{
		return new Dictionary<string, object>();
	}
}
