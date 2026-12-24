using System;
using Microsoft.Maui.ApplicationModel;

namespace QFApp.Services.HeCai.utils;

public static class MainThreadStaticClass
{
	public static void InvokeOnMainThread(Action action)
	{
		if (action != null)
		{
			if (MainThread.IsMainThread)
			{
				action();
			}
			else
			{
				MainThread.BeginInvokeOnMainThread(action);
			}
		}
	}
}
