using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.service;

public class SingleServiceInstance<T> where T : new()
{
	private static T? instance;

	public static T Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new T();
			}
			return instance;
		}
	}

	public async Task<BodyBase> _Get(string url)
	{
		BodyBase result = new BodyBase();
		LiveHttpClient liveHttpClient = new LiveHttpClient(new LiveHttpClient.ServerConfigBean
		{
			ConnectTimeout = 30000.0
		});
		try
		{
			LiveHttpClient.Result result2 = await liveHttpClient.Get(url);
			if (result2 != null)
			{
				result.code = result2.code;
				result.Message = result2.message;
				if (result2.code == 0 && !(result2.result is Dictionary<string, object>))
				{
					result.code = 500;
					result.Message = "无数据";
				}
			}
		}
		catch (Exception ex)
		{
			result.code = 500;
			result.Message = ex.Message;
		}
		return result;
	}

	public async Task<Body<T2>> _Get<T2>(string url) where T2 : I_ServiceData, new()
	{
		Body<T2> result = new Body<T2>();
		LiveHttpClient liveHttpClient = new LiveHttpClient(new LiveHttpClient.ServerConfigBean
		{
			ConnectTimeout = 30000.0
		});
		try
		{
			LiveHttpClient.Result result2 = await liveHttpClient.Get(url);
			if (result2 != null)
			{
				result.code = result2.code;
				result.Message = result2.message;
				if (result2.code == 0)
				{
					if (result2.result is Dictionary<string, object> data)
					{
						if (result.result == null)
						{
							result.result = new T2();
						}
						result.result.Copy(data);
					}
					else
					{
						result.Message = "无数据";
					}
				}
			}
		}
		catch (Exception ex)
		{
			result.code = 500;
			result.Message = ex.Message;
		}
		return result;
	}

	public async Task<Body<ListResult<T2>>> _GetList<T2>(string url) where T2 : I_ServiceData, new()
	{
		new Body<ListResult<T2>>();
		return await _Get<ListResult<T2>>(url);
	}

	public async Task<Body<PageResult<T2>>> _GetPage<T2>(string url) where T2 : I_ServiceData, new()
	{
		new Body<PageResult<T2>>();
		return await _Get<PageResult<T2>>(url);
	}

	public async Task<BodyBase> _Post(string url, I_Form form, FileInfo file, string fileKey = "file")
	{
		if (file == null)
		{
			return await _Post(url, form);
		}
		BodyBase result = new BodyBase();
		LiveHttpClient liveHttpClient = new LiveHttpClient(new LiveHttpClient.ServerConfigBean
		{
			ConnectTimeout = 30000.0
		});
		try
		{
			LiveHttpClient.Result result2 = await liveHttpClient.Post(url, form.ToForm(), file, fileKey);
			if (result2 != null)
			{
				result.code = result2.code;
				if (result2.code == 404)
				{
					result.Message = "404";
				}
				else
				{
					result.Message = result2.message;
				}
				if (result2.code == 0 && !(result2.result is Dictionary<string, object>))
				{
					result.code = 500;
					result.Message = "无数据";
				}
			}
		}
		catch (Exception ex)
		{
			result.code = 500;
			result.Message = ex.Message;
		}
		return result;
	}

	public async Task<BodyBase> _Post(string url, I_Form form, List<FileInfo> imgs, string fileKeys = "imgs")
	{
		BodyBase result = new BodyBase();
		LiveHttpClient liveHttpClient = new LiveHttpClient(new LiveHttpClient.ServerConfigBean
		{
			ConnectTimeout = 30000.0
		});
		try
		{
			LiveHttpClient.Result result2 = await liveHttpClient.Post(url, form.ToForm(), imgs, fileKeys);
			if (result2 != null)
			{
				result.code = result2.code;
				if (result2.code == 404)
				{
					result.Message = "404";
				}
				else
				{
					result.Message = result2.message;
				}
				if (result2.code == 0 && !(result2.result is Dictionary<string, object>))
				{
					result.code = 500;
					result.Message = "无数据";
				}
			}
		}
		catch (Exception ex)
		{
			result.code = 500;
			result.Message = ex.Message;
		}
		return result;
	}

	public async Task<BodyBase> _Post(string url, I_Form form)
	{
		BodyBase result = new BodyBase();
		LiveHttpClient liveHttpClient = new LiveHttpClient(new LiveHttpClient.ServerConfigBean
		{
			ConnectTimeout = 30000.0
		});
		try
		{
			LiveHttpClient.Result result2 = await liveHttpClient.Post(url, form.ToForm());
			if (result2 != null)
			{
				result.code = result2.code;
				if (result2.code == 404)
				{
					result.Message = "404";
				}
				else
				{
					result.Message = result2.message;
				}
				if (result2.code == 0 && !(result2.result is Dictionary<string, object>))
				{
					result.code = 500;
					result.Message = "无数据";
				}
			}
		}
		catch (Exception ex)
		{
			result.code = 500;
			result.Message = ex.Message;
		}
		return result;
	}

	public async Task<Body<T2>> _Post<T2>(string url, I_Form form) where T2 : I_ServiceData, new()
	{
		return await _Post<T2>(url, form.ToForm());
	}

	public async Task<Body<T2>> _Post<T2>(string url) where T2 : I_ServiceData, new()
	{
		return await _Post<T2>(url, new Dictionary<string, object>());
	}

	public async Task<Body<T2>> _Post<T2>(string url, Dictionary<string, object> where) where T2 : I_ServiceData, new()
	{
		Body<T2> result = new Body<T2>();
		LiveHttpClient liveHttpClient = new LiveHttpClient(new LiveHttpClient.ServerConfigBean
		{
			ConnectTimeout = 30000.0
		});
		try
		{
			LiveHttpClient.Result result2 = await liveHttpClient.Post(url, where);
			if (result2 != null)
			{
				result.code = result2.code;
				if (result2.code == 404)
				{
					result.Message = "404";
				}
				else
				{
					result.Message = result2.message;
					if (result2.code == 0)
					{
						if (result2.result is Dictionary<string, object> data)
						{
							if (result.result == null)
							{
								result.result = new T2();
							}
							result.result.Copy(data);
						}
						else
						{
							result.Message = "无数据";
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			result.code = 500;
			result.Message = ex.Message;
		}
		return result;
	}

	public async Task<Body<T2>> _Post<T2>(string url, Dictionary<string, object> where, List<FileInfo> imgs, string fileKeys = "imgs") where T2 : I_ServiceData, new()
	{
		Body<T2> result = new Body<T2>();
		LiveHttpClient liveHttpClient = new LiveHttpClient(new LiveHttpClient.ServerConfigBean
		{
			ConnectTimeout = 30000.0
		});
		try
		{
			LiveHttpClient.Result result2 = await liveHttpClient.Post(url, where, imgs, fileKeys);
			if (result2 != null)
			{
				result.code = result2.code;
				result.Message = result2.message;
				if (result2.code == 0)
				{
					if (result2.result is Dictionary<string, object> data)
					{
						if (result.result == null)
						{
							result.result = new T2();
						}
						result.result.Copy(data);
					}
					else
					{
						result.code = 500;
						result.Message = "无数据";
					}
				}
			}
		}
		catch (Exception ex)
		{
			result.code = 500;
			result.Message = ex.Message;
		}
		return result;
	}

	public async Task<Body<T2>> _Post<T2>(string url, I_Form form, List<FileInfo> imgs, string fileKeys = "imgs") where T2 : I_ServiceData, new()
	{
		return await _Post<T2>(url, form?.ToForm(), imgs, fileKeys);
	}

	public async Task<Body<PageResult<T2>>> _PostPage<T2>(string url, I_PageForm form) where T2 : I_ServiceData, new()
	{
		new Body<PageResult<T2>>();
		return await _Post<PageResult<T2>>(url, form);
	}

	public async Task<Body<ListResult<T2>>> _PostList<T2>(string url, I_Form form) where T2 : I_ServiceData, new()
	{
		new Body<ListResult<T2>>();
		return await _Post<ListResult<T2>>(url, form);
	}
}
