using System;
using QFApp.Services.HeCai.mvcs.model;

namespace QFApp.Services.HeCai.utils;

public class HttpTool
{
	public static string FormatHttpUrl(string url, bool need_t = false)
	{
		if (string.IsNullOrEmpty(url))
		{
			return "";
		}
		if (url.IndexOf("http://") == 0 || url.IndexOf("https://") == 0)
		{
			return url;
		}
		if (need_t && url.IndexOf("?") > 0)
		{
			url += $"&t={DateTimeOffset.Now.ToUnixTimeSeconds()}";
		}
		else if (need_t)
		{
			url += $"?t={DateTimeOffset.Now.ToUnixTimeSeconds()}";
		}
		return DefaultData.DownServiceUrl + url;
	}
}
