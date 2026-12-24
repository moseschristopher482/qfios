using System;

namespace QFApp.Services.HeCai.mvcs.service;

public class BodyBase : IDisposable
{
	public int code;

	private string message = string.Empty;

	public string Message
	{
		get
		{
			if (message == null)
			{
				return string.Empty;
			}
			return message;
		}
		set
		{
			message = value;
		}
	}

	public void Dispose()
	{
	}
}
