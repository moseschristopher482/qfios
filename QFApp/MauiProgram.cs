using System;
using CommunityToolkit.Maui;
using FFImageLoading.Maui;
using MauiIcons.Core;
using MauiIcons.Material;
using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.Maui.LifecycleEvents;
using Syncfusion.Maui.Toolkit.Hosting;

namespace QFApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		MauiAppBuilder builder = MauiApp.CreateBuilder();

		// 「统计器」(HeCai) 移植进来后，这些第三方控件库必须在这里注册，
		// 否则它的页面一打开就会因为没有 handler / 没有字体而崩。
		// 注册顺序与 _fan\port_heca\HeCai\HeCai\MauiProgram.cs 保持一致
		// （只去掉它的 iOS 生命周期钩子和 ConfigureFonts，那些由本工程自己管）。
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit(options =>
			{
				options.SetShouldEnableSnackbarOnWindows(true);
			})
			.ConfigureSyncfusionToolkit()
			.UseFFImageLoading()
			.UseMaterialMauiIcons()
			.UseMauiIconsCore(x =>
			{
				x.SetDefaultIconSize(30.0);
				x.SetDefaultFontOverride(true);
			})
			// 统计器的设置存在 LivePlayerPrefs 里（内存 + 显式 Save 落盘）。
			// 原工程在 iOS 的 OnResignActivation / DidEnterBackground 里 Save，这里照做，
			// 否则统计器里改过的模式/选项退到后台就丢了。
			.ConfigureLifecycleEvents(events =>
			{
#if IOS
				events.AddiOS(ios =>
				{
					ios.OnResignActivation(app => QFApp.Services.HeCai.utils.LivePlayerPrefs.Save());
					ios.DidEnterBackground(app => QFApp.Services.HeCai.utils.LivePlayerPrefs.Save());
				});
#endif
			});

		return builder.Build();
	}
}
