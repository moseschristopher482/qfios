using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.mvcs.model;

namespace QFApp.Services.HeCai.model;

public class BaseViewModelV2 : ObservableObject
{
	protected string formatHttpUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return "";
		}
		if (url.IndexOf("http://") == 0 || url.IndexOf("https://") == 0)
		{
			return url;
		}
		return DefaultData.DownServiceUrl + url;
	}

	protected bool TryParse(Dictionary<string, object> dic, string key, ref uint value)
	{
		if (dic.ContainsKey(key))
		{
			return uint.TryParse(dic[key].ToString(), out value);
		}
		return false;
	}

	protected bool TryParse(Dictionary<string, object> dic, string key, ref bool value)
	{
		if (dic.ContainsKey(key))
		{
			return bool.TryParse(dic[key].ToString(), out value);
		}
		return false;
	}

	public virtual Dictionary<string, object> ToDic()
	{
		return new Dictionary<string, object>();
	}
}
