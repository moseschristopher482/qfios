using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.service;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.view.pages.global;

public class SplashPageBase : ContentPage
{
	public static readonly BindableProperty ShutDownTimeProperty = BindableProperty.Create("ShutDownTime", typeof(uint), typeof(SplashPageBase), (object)3u, (BindingMode)1);

	public static readonly BindableProperty AdItemProperty = BindableProperty.Create("AdItem", typeof(AppAdService.AppAdItem), typeof(SplashPageBase), (object)null, (BindingMode)1);

	public static readonly BindableProperty ShutDowningProperty = BindableProperty.Create("ShutDowning", typeof(bool), typeof(SplashPageBase), (object)false, (BindingMode)1);

	protected uint t;

	public uint ShutDownTime
	{
		get
		{
			return (uint)GetValue(ShutDownTimeProperty);
		}
		set
		{
			SetValue(ShutDownTimeProperty, (object)value);
		}
	}

	public bool ShutDowning
	{
		get
		{
			return (bool)GetValue(ShutDowningProperty);
		}
		set
		{
			SetValue(ShutDowningProperty, (object)value);
		}
	}

	public AppAdService.AppAdItem AdItem
	{
		get
		{
			return (AppAdService.AppAdItem)GetValue(AdItemProperty);
		}
		set
		{
			SetValue(AdItemProperty, (object)value);
		}
	}

	public ICommand? SkinCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				routerMainPage();
			}));
		}
	}

	protected virtual void routerMainPage()
	{
	}

	protected virtual void loadedInit()
	{
	}

	public async void me_Loaded(object sender, EventArgs e)
	{
		IsEnabled = false;
		await Task.Delay(1000);
		IsEnabled = true;
		ShutDownTime = 3u;
		BallManager.Instance.CreateBalls();
		runShutDownTime();
		loadedInit();
	}

	private void getAd()
	{
	}

	private void runShutDownTime()
	{
		t = ShutDownTime;
		Task.Run(async () =>
		{
			MainThreadStaticClass.InvokeOnMainThread(() =>
			{
				ShutDowning = true;
			});
			while (t != 0)
			{
				t--;
				MainThreadStaticClass.InvokeOnMainThread(() =>
				{
					ShutDownTime = t;
				});
				await Task.Delay(1000);
			}
			MainThreadStaticClass.InvokeOnMainThread(() =>
			{
				routerMainPage();
			});
		});
	}
}
