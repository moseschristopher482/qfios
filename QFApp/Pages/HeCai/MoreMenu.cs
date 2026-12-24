using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml;
using CommunityToolkit.Mvvm.Input;
using MauiIcons.Core;
using MauiIcons.Core.Base;
using MauiIcons.Material;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.tm_tool;
using QFApp.Services.HeCai.mvcs.service;
using QFApp.Services.HeCai.mvcs.view.componts;
using QFApp.Services.HeCai.utils;

using QFApp.Services.HeCai;
namespace QFApp.Pages.HeCai;

[XamlFilePath("mvcs\\view\\pages\\MoreMenu.xaml")]
public class MoreMenu : ContentPage
{
	public static readonly BindableProperty AdItemProperty = BindableProperty.Create("AdItem", typeof(AppAdService.AppAdItem), typeof(MoreMenu), (object)null, (BindingMode)1);

	public static readonly BindableProperty CurrentDateProperty = BindableProperty.Create("CurrentDate", typeof(DateTime), typeof(MoreMenu), (object)DateTime.Now, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage me;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? _routeInfoRegPageCommand;

	public AppAdService.AppAdItem AdItem
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (AppAdService.AppAdItem)GetValue(AdItemProperty);
		}
		set
		{
			SetValue(AdItemProperty, (object)value);
		}
	}

	public DateTime CurrentDate
	{
		get
		{
			return (DateTime)GetValue(CurrentDateProperty);
		}
		set
		{
			SetValue(CurrentDateProperty, (object)value);
			BallManager.Instance.CreateBalls(CurrentDate);
		}
	}

	public ICommand? RouteVersionInfoPageCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(async () =>
			{
				await HeCaiNav.GoAsync("VersionInfoPage");
			}));
		}
	}

	public ICommand? RouteLotteryResultPageCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(async () =>
			{
				await HeCaiNav.GoAsync("LotteryTypeListPage");
			}));
		}
	}

	public ICommand? RouteSettingPageCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(async () =>
			{
				await HeCaiNav.GoAsync("SettingPage");
			}));
		}
	}

	public ICommand? JumpAdCommand
	{
		get
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0012: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				AppAdService.AppAdItem adItem = AdItem;
				if (adItem != null)
				{
					((ICommand)adItem.JumpCommand).Execute((object?)null);
				}
			}));
		}
	}

	public ICommand? ShareAppCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(async () =>
			{
				string text = "【好彩头挑码助手 安卓版】是一款集挑码、杀码、出码、统计、开奖直播、开奖记录等功能于一身的强大软件。能够让彩民可以随时随地、方便、快速、高效地进行挑码、统计工作。\r\n\r\n下载地址：https://www.tmzs.com\r\n\r\n中文下载地址：\r\nhttps://www.挑码助手.com\r\n\r\n请用手机自带浏览器或者谷歌浏览器打开下载安装，否则可能无法成功安装。";
				await Share.Default.RequestAsync(new ShareTextRequest
				{
					Uri = "http://www.81788.com",
					Title = "好彩头挑码助手",
					Text = text,
					Subject = text
				});
			}));
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand routeInfoRegPageCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = _routeInfoRegPageCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)routeInfoRegPage);
				RelayCommand val2 = val;
				_routeInfoRegPageCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	private async void routeInfoRegPage()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object> { 
		{
			"app_type",
			AppTypeEnum.TiaoMa
		} };
		await HeCaiNav.GoAsync("InfoRegSumbitPage", dictionary);
	}

	public MoreMenu()
	{
		InitializeComponent();
	}

	private void me_Loaded(object sender, EventArgs e)
	{
		getAd();
	}

	private void me_Unloaded(object sender, EventArgs e)
	{
	}

	private async void handlerRouterOfficialUrl(object sender, TappedEventArgs e)
	{
		try
		{
			Uri uri = new Uri("http://www.81788.com");
			await BrowserExtensions.OpenAsync(Browser.Default, uri, (BrowserLaunchMode)0);
		}
		catch (Exception)
		{
		}
	}

	private async void handlerRouterUrl(object sender, TappedEventArgs e)
	{
		try
		{
			Uri uri = new Uri(((Label)((sender is Label) ? sender : null)).Text ?? "");
			await BrowserExtensions.OpenAsync(Browser.Default, uri, (BrowserLaunchMode)0);
		}
		catch (Exception)
		{
		}
	}

	private void getAd()
	{
		Task.Run(async () =>
		{
			Body<AppAdService.AppAdItem> result = await SingleServiceInstance<AppAdService>.Instance.GetRandInfo(new AppAdService.GetRandForm());
			if (((BodyBase)result).code == 0)
			{
				MainThreadStaticClass.InvokeOnMainThread((Action)(() =>
				{
					AdItem = result.result;
				}));
			}
		});
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Expected Obj, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Expected Obj, but got Unknown
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Expected Obj, but got Unknown
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Expected Obj, but got Unknown
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Expected Obj, but got Unknown
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Expected Obj, but got Unknown
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected Obj, but got Unknown
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Expected Obj, but got Unknown
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Expected Obj, but got Unknown
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Expected Obj, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected Obj, but got Unknown
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Expected Obj, but got Unknown
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Expected Obj, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected Obj, but got Unknown
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Expected Obj, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected Obj, but got Unknown
		//IL_00e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Expected Obj, but got Unknown
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Expected Obj, but got Unknown
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Expected Obj, but got Unknown
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Expected Obj, but got Unknown
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Expected Obj, but got Unknown
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected Obj, but got Unknown
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Expected Obj, but got Unknown
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Expected Obj, but got Unknown
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Expected Obj, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Expected Obj, but got Unknown
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Expected Obj, but got Unknown
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Expected Obj, but got Unknown
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Expected Obj, but got Unknown
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0154: Expected Obj, but got Unknown
		//IL_0154: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Expected Obj, but got Unknown
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Expected Obj, but got Unknown
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Expected Obj, but got Unknown
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Expected Obj, but got Unknown
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Expected Obj, but got Unknown
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Expected Obj, but got Unknown
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Expected Obj, but got Unknown
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Expected Obj, but got Unknown
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Expected Obj, but got Unknown
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_019a: Expected Obj, but got Unknown
		//IL_019a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a1: Expected Obj, but got Unknown
		//IL_01a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a8: Expected Obj, but got Unknown
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Expected Obj, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected Obj, but got Unknown
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Expected Obj, but got Unknown
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c4: Expected Obj, but got Unknown
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected Obj, but got Unknown
		//IL_01cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d2: Expected Obj, but got Unknown
		//IL_01d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected Obj, but got Unknown
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e0: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e7: Expected Obj, but got Unknown
		//IL_01e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ee: Expected Obj, but got Unknown
		//IL_01ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Expected Obj, but got Unknown
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Expected Obj, but got Unknown
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Expected Obj, but got Unknown
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020a: Expected Obj, but got Unknown
		//IL_020a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0211: Expected Obj, but got Unknown
		//IL_0211: Unknown result type (might be due to invalid IL or missing references)
		//IL_0218: Expected Obj, but got Unknown
		//IL_0218: Unknown result type (might be due to invalid IL or missing references)
		//IL_021f: Expected Obj, but got Unknown
		//IL_022c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Unknown result type (might be due to invalid IL or missing references)
		//IL_047a: Expected Obj, but got Unknown
		//IL_0475: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Expected Obj, but got Unknown
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f4: Expected Obj, but got Unknown
		//IL_04f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0501: Expected Obj, but got Unknown
		//IL_0503: Unknown result type (might be due to invalid IL or missing references)
		//IL_0508: Unknown result type (might be due to invalid IL or missing references)
		//IL_050e: Expected Obj, but got Unknown
		//IL_050e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0518: Expected Obj, but got Unknown
		//IL_052b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_0560: Unknown result type (might be due to invalid IL or missing references)
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0590: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Expected Obj, but got Unknown
		//IL_05ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Expected Obj, but got Unknown
		//IL_05fe: Expected Obj, but got Unknown
		//IL_0627: Unknown result type (might be due to invalid IL or missing references)
		//IL_0631: Expected Obj, but got Unknown
		//IL_062c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Expected Obj, but got Unknown
		//IL_06a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Unknown result type (might be due to invalid IL or missing references)
		//IL_086d: Expected Obj, but got Unknown
		//IL_0872: Expected Obj, but got Unknown
		//IL_0872: Unknown result type (might be due to invalid IL or missing references)
		//IL_0884: Unknown result type (might be due to invalid IL or missing references)
		//IL_089b: Expected Obj, but got Unknown
		//IL_08b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_0919: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0939: Unknown result type (might be due to invalid IL or missing references)
		//IL_0949: Unknown result type (might be due to invalid IL or missing references)
		//IL_0959: Unknown result type (might be due to invalid IL or missing references)
		//IL_097d: Expected Obj, but got Unknown
		//IL_0978: Unknown result type (might be due to invalid IL or missing references)
		//IL_0982: Expected Obj, but got Unknown
		//IL_0987: Expected Obj, but got Unknown
		//IL_09c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a7f: Expected Obj, but got Unknown
		//IL_0a84: Expected Obj, but got Unknown
		//IL_0a84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac1: Expected Obj, but got Unknown
		//IL_0abc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac6: Expected Obj, but got Unknown
		//IL_0acb: Expected Obj, but got Unknown
		//IL_0ae4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b76: Expected Obj, but got Unknown
		//IL_0b7b: Expected Obj, but got Unknown
		//IL_0b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba4: Expected Obj, but got Unknown
		//IL_0bbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c86: Expected Obj, but got Unknown
		//IL_0c81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c8b: Expected Obj, but got Unknown
		//IL_0c90: Expected Obj, but got Unknown
		//IL_0cda: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cea: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d2f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d6f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da3: Expected Obj, but got Unknown
		//IL_0d9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da8: Expected Obj, but got Unknown
		//IL_0dad: Expected Obj, but got Unknown
		//IL_0e0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea8: Expected Obj, but got Unknown
		//IL_0ead: Expected Obj, but got Unknown
		//IL_0ead: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed6: Expected Obj, but got Unknown
		//IL_0eef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f14: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fb8: Expected Obj, but got Unknown
		//IL_0fb3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fbd: Expected Obj, but got Unknown
		//IL_0fc2: Expected Obj, but got Unknown
		//IL_1017: Unknown result type (might be due to invalid IL or missing references)
		//IL_1021: Expected Obj, but got Unknown
		//IL_101c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1026: Expected Obj, but got Unknown
		//IL_102d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1032: Unknown result type (might be due to invalid IL or missing references)
		//IL_1057: Unknown result type (might be due to invalid IL or missing references)
		//IL_1066: Expected Obj, but got Unknown
		//IL_1076: Unknown result type (might be due to invalid IL or missing references)
		//IL_10d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_10de: Unknown result type (might be due to invalid IL or missing references)
		//IL_117b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1180: Unknown result type (might be due to invalid IL or missing references)
		//IL_1183: Expected Obj, but got Unknown
		//IL_1188: Expected Obj, but got Unknown
		//IL_1188: Unknown result type (might be due to invalid IL or missing references)
		//IL_119a: Unknown result type (might be due to invalid IL or missing references)
		//IL_11b1: Expected Obj, but got Unknown
		//IL_11ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_11cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_11da: Unknown result type (might be due to invalid IL or missing references)
		//IL_11df: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_11ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_120f: Unknown result type (might be due to invalid IL or missing references)
		//IL_121f: Unknown result type (might be due to invalid IL or missing references)
		//IL_122f: Unknown result type (might be due to invalid IL or missing references)
		//IL_123f: Unknown result type (might be due to invalid IL or missing references)
		//IL_124f: Unknown result type (might be due to invalid IL or missing references)
		//IL_125f: Unknown result type (might be due to invalid IL or missing references)
		//IL_126f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1293: Expected Obj, but got Unknown
		//IL_128e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1298: Expected Obj, but got Unknown
		//IL_129d: Expected Obj, but got Unknown
		//IL_12e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_1333: Unknown result type (might be due to invalid IL or missing references)
		//IL_1338: Unknown result type (might be due to invalid IL or missing references)
		//IL_134a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1354: Expected Obj, but got Unknown
		//IL_1359: Expected Obj, but got Unknown
		//IL_13b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1429: Unknown result type (might be due to invalid IL or missing references)
		//IL_142e: Unknown result type (might be due to invalid IL or missing references)
		//IL_14cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_14d3: Expected Obj, but got Unknown
		//IL_14d8: Expected Obj, but got Unknown
		//IL_14d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_1501: Expected Obj, but got Unknown
		//IL_151a: Unknown result type (might be due to invalid IL or missing references)
		//IL_151f: Unknown result type (might be due to invalid IL or missing references)
		//IL_152a: Unknown result type (might be due to invalid IL or missing references)
		//IL_152f: Unknown result type (might be due to invalid IL or missing references)
		//IL_153f: Unknown result type (might be due to invalid IL or missing references)
		//IL_154f: Unknown result type (might be due to invalid IL or missing references)
		//IL_155f: Unknown result type (might be due to invalid IL or missing references)
		//IL_156f: Unknown result type (might be due to invalid IL or missing references)
		//IL_157f: Unknown result type (might be due to invalid IL or missing references)
		//IL_158f: Unknown result type (might be due to invalid IL or missing references)
		//IL_159f: Unknown result type (might be due to invalid IL or missing references)
		//IL_15af: Unknown result type (might be due to invalid IL or missing references)
		//IL_15bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e3: Expected Obj, but got Unknown
		//IL_15de: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e8: Expected Obj, but got Unknown
		//IL_15ed: Expected Obj, but got Unknown
		//IL_1634: Unknown result type (might be due to invalid IL or missing references)
		//IL_1683: Unknown result type (might be due to invalid IL or missing references)
		//IL_1688: Unknown result type (might be due to invalid IL or missing references)
		//IL_169a: Unknown result type (might be due to invalid IL or missing references)
		//IL_16a4: Expected Obj, but got Unknown
		//IL_16a9: Expected Obj, but got Unknown
		//IL_1706: Unknown result type (might be due to invalid IL or missing references)
		//IL_1779: Unknown result type (might be due to invalid IL or missing references)
		//IL_177e: Unknown result type (might be due to invalid IL or missing references)
		//IL_181b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1820: Unknown result type (might be due to invalid IL or missing references)
		//IL_1823: Expected Obj, but got Unknown
		//IL_1828: Expected Obj, but got Unknown
		//IL_1828: Unknown result type (might be due to invalid IL or missing references)
		//IL_183a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1851: Expected Obj, but got Unknown
		//IL_186a: Unknown result type (might be due to invalid IL or missing references)
		//IL_186f: Unknown result type (might be due to invalid IL or missing references)
		//IL_187a: Unknown result type (might be due to invalid IL or missing references)
		//IL_187f: Unknown result type (might be due to invalid IL or missing references)
		//IL_188f: Unknown result type (might be due to invalid IL or missing references)
		//IL_189f: Unknown result type (might be due to invalid IL or missing references)
		//IL_18af: Unknown result type (might be due to invalid IL or missing references)
		//IL_18bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_18cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_18df: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_190f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1933: Expected Obj, but got Unknown
		//IL_192e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1938: Expected Obj, but got Unknown
		//IL_193d: Expected Obj, but got Unknown
		//IL_1984: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_19d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_19ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_19f4: Expected Obj, but got Unknown
		//IL_19f9: Expected Obj, but got Unknown
		//IL_1a56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b82: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b85: Expected Obj, but got Unknown
		//IL_1b8a: Expected Obj, but got Unknown
		//IL_1b8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bb3: Expected Obj, but got Unknown
		//IL_1bcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bdc: Unknown result type (might be due to invalid IL or missing references)
		//IL_1be1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1bf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c11: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c21: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c41: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c51: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c61: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c71: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c95: Expected Obj, but got Unknown
		//IL_1c90: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c9a: Expected Obj, but got Unknown
		//IL_1c9f: Expected Obj, but got Unknown
		//IL_1ce6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d35: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d4c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d56: Expected Obj, but got Unknown
		//IL_1d5b: Expected Obj, but got Unknown
		//IL_1db8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e46: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ec5: Unknown result type (might be due to invalid IL or missing references)
		//IL_1eef: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ef9: Expected Obj, but got Unknown
		//IL_1f53: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f87: Expected Obj, but got Unknown
		//IL_1fe1: Unknown result type (might be due to invalid IL or missing references)
		//IL_200b: Unknown result type (might be due to invalid IL or missing references)
		//IL_2015: Expected Obj, but got Unknown
		//IL_207d: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_20cb: Expected Obj, but got Unknown
		//IL_214f: Unknown result type (might be due to invalid IL or missing references)
		//IL_2154: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_21f9: Expected Obj, but got Unknown
		//IL_21fe: Expected Obj, but got Unknown
		//IL_21fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_2210: Unknown result type (might be due to invalid IL or missing references)
		//IL_2227: Expected Obj, but got Unknown
		//IL_2240: Unknown result type (might be due to invalid IL or missing references)
		//IL_2245: Unknown result type (might be due to invalid IL or missing references)
		//IL_2250: Unknown result type (might be due to invalid IL or missing references)
		//IL_2255: Unknown result type (might be due to invalid IL or missing references)
		//IL_2265: Unknown result type (might be due to invalid IL or missing references)
		//IL_2275: Unknown result type (might be due to invalid IL or missing references)
		//IL_2285: Unknown result type (might be due to invalid IL or missing references)
		//IL_2295: Unknown result type (might be due to invalid IL or missing references)
		//IL_22a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_22e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_2309: Expected Obj, but got Unknown
		//IL_2304: Unknown result type (might be due to invalid IL or missing references)
		//IL_230e: Expected Obj, but got Unknown
		//IL_2313: Expected Obj, but got Unknown
		//IL_235a: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_23c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_23ca: Expected Obj, but got Unknown
		//IL_23cf: Expected Obj, but got Unknown
		//IL_242c: Unknown result type (might be due to invalid IL or missing references)
		Image val = new Image();
		MyGlobalData instance = MyGlobalData.Instance;
		BindingExtension val2 = new BindingExtension();
		StatusBarView val3 = new StatusBarView();
		Label val4 = new Label();
		Label val5 = new Label();
		Label val6 = new Label();
		VerticalStackLayout val7 = new VerticalStackLayout();
		ReferenceExtension val8 = new ReferenceExtension();
		BindingExtension val9 = new BindingExtension();
		StaticResourceExtension val10 = new StaticResourceExtension();
		ReferenceExtension val11 = new ReferenceExtension();
		BindingExtension val12 = new BindingExtension();
		BindingExtension val13 = new BindingExtension();
		UriImageSource val14 = new UriImageSource();
		ReferenceExtension val15 = new ReferenceExtension();
		BindingExtension val16 = new BindingExtension();
		TapGestureRecognizer val17 = new TapGestureRecognizer();
		Image val18 = new Image();
		Grid val19 = new Grid();
		ReferenceExtension val20 = new ReferenceExtension();
		BindingExtension val21 = new BindingExtension();
		TapGestureRecognizer val22 = new TapGestureRecognizer();
		Label val23 = new Label();
		MaterialExtension val24 = new MaterialExtension();
		Image val25 = new Image();
		FlexLayout val26 = new FlexLayout();
		Border val27 = new Border();
		ReferenceExtension val28 = new ReferenceExtension();
		BindingExtension val29 = new BindingExtension();
		TapGestureRecognizer val30 = new TapGestureRecognizer();
		Label val31 = new Label();
		MaterialExtension val32 = new MaterialExtension();
		Image val33 = new Image();
		FlexLayout val34 = new FlexLayout();
		Border val35 = new Border();
		ReferenceExtension val36 = new ReferenceExtension();
		BindingExtension val37 = new BindingExtension();
		TapGestureRecognizer val38 = new TapGestureRecognizer();
		Label val39 = new Label();
		MaterialExtension val40 = new MaterialExtension();
		Image val41 = new Image();
		FlexLayout val42 = new FlexLayout();
		Border val43 = new Border();
		ReferenceExtension val44 = new ReferenceExtension();
		BindingExtension val45 = new BindingExtension();
		TapGestureRecognizer val46 = new TapGestureRecognizer();
		Label val47 = new Label();
		MaterialExtension val48 = new MaterialExtension();
		Image val49 = new Image();
		FlexLayout val50 = new FlexLayout();
		Border val51 = new Border();
		Label val52 = new Label();
		TapGestureRecognizer val53 = new TapGestureRecognizer();
		Label val54 = new Label();
		TapGestureRecognizer val55 = new TapGestureRecognizer();
		Label val56 = new Label();
		TapGestureRecognizer val57 = new TapGestureRecognizer();
		Label val58 = new Label();
		VerticalStackLayout val59 = new VerticalStackLayout();
		Label val60 = new Label();
		VerticalStackLayout val61 = new VerticalStackLayout();
		FlexLayout val62 = new FlexLayout();
		Border val63 = new Border();
		ReferenceExtension val64 = new ReferenceExtension();
		BindingExtension val65 = new BindingExtension();
		TapGestureRecognizer val66 = new TapGestureRecognizer();
		Label val67 = new Label();
		MaterialExtension val68 = new MaterialExtension();
		Image val69 = new Image();
		FlexLayout val70 = new FlexLayout();
		VerticalStackLayout val71 = new VerticalStackLayout();
		Border val72 = new Border();
		VerticalStackLayout val73 = new VerticalStackLayout();
		ScrollView val74 = new ScrollView();
		NavigationBarView val75 = new NavigationBarView();
		Grid val76 = new Grid();
		Grid val77 = new Grid();
		MoreMenu moreMenu;
		NameScope val78 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(moreMenu = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)moreMenu, (INameScope)(object)val78);
		((INameScope)val78).RegisterName("me", (object)moreMenu);
		if (((Element)moreMenu).StyleId == null)
		{
			((Element)moreMenu).StyleId = "me";
		}
		((Element)val77).transientNamescope = (INameScope)(object)val78;
		((Element)val).transientNamescope = (INameScope)(object)val78;
		((Element)val76).transientNamescope = (INameScope)(object)val78;
		((Element)val3).transientNamescope = (INameScope)(object)val78;
		((Element)val74).transientNamescope = (INameScope)(object)val78;
		((Element)val73).transientNamescope = (INameScope)(object)val78;
		((Element)val7).transientNamescope = (INameScope)(object)val78;
		((Element)val4).transientNamescope = (INameScope)(object)val78;
		((Element)val5).transientNamescope = (INameScope)(object)val78;
		((Element)val6).transientNamescope = (INameScope)(object)val78;
		((Element)val19).transientNamescope = (INameScope)(object)val78;
		((Element)val18).transientNamescope = (INameScope)(object)val78;
		((Element)val14).transientNamescope = (INameScope)(object)val78;
		((Element)val17).transientNamescope = (INameScope)(object)val78;
		((Element)val72).transientNamescope = (INameScope)(object)val78;
		((Element)val71).transientNamescope = (INameScope)(object)val78;
		((Element)val26).transientNamescope = (INameScope)(object)val78;
		((Element)val22).transientNamescope = (INameScope)(object)val78;
		((Element)val23).transientNamescope = (INameScope)(object)val78;
		((Element)val25).transientNamescope = (INameScope)(object)val78;
		((Element)val27).transientNamescope = (INameScope)(object)val78;
		((Element)val34).transientNamescope = (INameScope)(object)val78;
		((Element)val30).transientNamescope = (INameScope)(object)val78;
		((Element)val31).transientNamescope = (INameScope)(object)val78;
		((Element)val33).transientNamescope = (INameScope)(object)val78;
		((Element)val35).transientNamescope = (INameScope)(object)val78;
		((Element)val42).transientNamescope = (INameScope)(object)val78;
		((Element)val38).transientNamescope = (INameScope)(object)val78;
		((Element)val39).transientNamescope = (INameScope)(object)val78;
		((Element)val41).transientNamescope = (INameScope)(object)val78;
		((Element)val43).transientNamescope = (INameScope)(object)val78;
		((Element)val50).transientNamescope = (INameScope)(object)val78;
		((Element)val46).transientNamescope = (INameScope)(object)val78;
		((Element)val47).transientNamescope = (INameScope)(object)val78;
		((Element)val49).transientNamescope = (INameScope)(object)val78;
		((Element)val51).transientNamescope = (INameScope)(object)val78;
		((Element)val62).transientNamescope = (INameScope)(object)val78;
		((Element)val52).transientNamescope = (INameScope)(object)val78;
		((Element)val61).transientNamescope = (INameScope)(object)val78;
		((Element)val59).transientNamescope = (INameScope)(object)val78;
		((Element)val54).transientNamescope = (INameScope)(object)val78;
		((Element)val53).transientNamescope = (INameScope)(object)val78;
		((Element)val56).transientNamescope = (INameScope)(object)val78;
		((Element)val55).transientNamescope = (INameScope)(object)val78;
		((Element)val58).transientNamescope = (INameScope)(object)val78;
		((Element)val57).transientNamescope = (INameScope)(object)val78;
		((Element)val60).transientNamescope = (INameScope)(object)val78;
		((Element)val63).transientNamescope = (INameScope)(object)val78;
		((Element)val70).transientNamescope = (INameScope)(object)val78;
		((Element)val66).transientNamescope = (INameScope)(object)val78;
		((Element)val67).transientNamescope = (INameScope)(object)val78;
		((Element)val69).transientNamescope = (INameScope)(object)val78;
		((Element)val75).transientNamescope = (INameScope)(object)val78;
		me = (ContentPage)(object)moreMenu;
		((BindableObject)moreMenu).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)moreMenu).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((VisualElement)moreMenu).Loaded += moreMenu.me_Loaded;
		((VisualElement)moreMenu).Unloaded += moreMenu.me_Unloaded;
		((BindableObject)val).SetValue(Image.SourceProperty, (object)ImageSource.FromFile("bg.jpg"));
		((BindableObject)val).SetValue(Image.AspectProperty, (object)(Aspect)1);
		((Layout)val77).Children.Add((IView)(object)val);
		((BindableObject)val76).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		val2.Source = instance;
		val2.Path = "AppTitle";
		XamlServiceProvider val79 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val80 = new XmlNamespaceResolver();
		val80.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val80.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val80.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val80.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val80.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val80.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val80.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val80.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val80.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val80.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val79.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val80, typeof(MoreMenu).Assembly));
		BindingBase val81 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val79);
		((BindableObject)val3).SetBinding(StatusBarView.TitleProperty, val81);
		((BindableObject)val3).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)val3).SetValue(StatusBarView.BackArrowColorProperty, (object)Colors.White);
		((BindableObject)val3).SetValue(StatusBarView.TextColorProperty, (object)Colors.White);
		((Layout)val76).Children.Add((IView)(object)val3);
		((BindableObject)val74).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val74).SetValue(ScrollView.OrientationProperty, (object)(ScrollOrientation)0);
		((BindableObject)val74).SetValue(ScrollView.VerticalScrollBarVisibilityProperty, (object)(ScrollBarVisibility)2);
		((BindableObject)val74).SetValue(View.MarginProperty, (object)new Thickness(20.0));
		((BindableObject)val73).SetValue(StackBase.SpacingProperty, (object)20.0);
		((BindableObject)val7).SetValue(StackBase.SpacingProperty, (object)4.0);
		((BindableObject)val4).SetValue(Label.TextProperty, (object)"       好彩头挑码助手 81788.com 工具\ud83d\udee0\ufe0f");
		((BindableObject)val4).SetValue(Label.LineHeightProperty, (object)1.2);
		((BindableObject)val4).SetValue(Label.TextColorProperty, (object)Colors.White);
		((Layout)val7).Children.Add((IView)(object)val4);
		((BindableObject)val5).SetValue(Label.TextProperty, (object)"       帮助用户快捷进行挑码、统计(生肖、五行、号码)等属性归类整合出现的次数，以方便彩友取舍。");
		((BindableObject)val5).SetValue(Label.LineHeightProperty, (object)1.2);
		((BindableObject)val5).SetValue(Label.TextColorProperty, (object)Colors.White);
		((Layout)val7).Children.Add((IView)(object)val5);
		((BindableObject)val6).SetValue(Label.TextProperty, (object)"       好彩头挑码助手工具绿色无病毒，永久免费，大家放心下载安装，如觉得好用请分享安装网址给你需要的朋友，感谢。  ");
		((BindableObject)val6).SetValue(Label.LineHeightProperty, (object)1.2);
		((BindableObject)val6).SetValue(Label.TextColorProperty, (object)Colors.White);
		((Layout)val7).Children.Add((IView)(object)val6);
		((Layout)val73).Children.Add((IView)(object)val7);
		val8.Name = "me";
		XamlServiceProvider val82 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IProvideValueTarget);
		object[] array = new object[0 + 7];
		array[0] = val9;
		array[1] = val19;
		array[2] = val73;
		array[3] = val74;
		array[4] = val76;
		array[5] = val77;
		array[6] = moreMenu;
		SimpleValueTargetProvider val83 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val78, val78, val78, val78, val78, val78, val78, val78 }, (object)moreMenu);
		object obj = (object)val83;
		val82.Add(typeFromHandle2, (object)val83);
		val82.Add(typeof(IReferenceProvider), obj);
		val82.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val8).ProvideValue((IServiceProvider)val82);
		val9.Source = source;
		val9.Path = "AdItem";
		XamlServiceProvider val84 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val85 = new XmlNamespaceResolver();
		val85.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val85.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val85.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val85.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val85.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val85.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val85.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val85.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val85.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val85.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val84.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val85, typeof(MoreMenu).Assembly));
		BindingBase val86 = ((IMarkupExtension<BindingBase>)(object)val9).ProvideValue((IServiceProvider)val84);
		((BindableObject)val19).SetBinding(BindableObject.BindingContextProperty, val86);
		((BindableObject)val19).SetValue(View.MarginProperty, (object)new Thickness(0.0, 5.0, 0.0, 5.0));
		val10.Key = "IsNotNullConverter";
		StaticResourceExtension val87 = new StaticResourceExtension
		{
			Key = "IsNotNullConverter"
		};
		XamlServiceProvider val88 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 8];
		array2[0] = val12;
		array2[1] = val18;
		array2[2] = val19;
		array2[3] = val73;
		array2[4] = val74;
		array2[5] = val76;
		array2[6] = val77;
		array2[7] = moreMenu;
		SimpleValueTargetProvider val89 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[9] { val78, val78, val78, val78, val78, val78, val78, val78, val78 }, (object)moreMenu);
		object obj2 = (object)val89;
		val88.Add(typeFromHandle4, (object)val89);
		val88.Add(typeof(IReferenceProvider), obj2);
		val88.Add(typeof(IRootObjectProvider), obj2);
		val88.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(29, 32)));
		object converter = val87.ProvideValue((IServiceProvider)val88);
		val12.Converter = (IValueConverter)converter;
		val11.Name = "me";
		XamlServiceProvider val90 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 8];
		array3[0] = val12;
		array3[1] = val18;
		array3[2] = val19;
		array3[3] = val73;
		array3[4] = val74;
		array3[5] = val76;
		array3[6] = val77;
		array3[7] = moreMenu;
		SimpleValueTargetProvider val91 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[9] { val78, val78, val78, val78, val78, val78, val78, val78, val78 }, (object)moreMenu);
		object obj3 = (object)val91;
		val90.Add(typeFromHandle5, (object)val91);
		val90.Add(typeof(IReferenceProvider), obj3);
		val90.Add(typeof(IRootObjectProvider), obj3);
		object source2 = ((IMarkupExtension)val11).ProvideValue((IServiceProvider)val90);
		val12.Source = source2;
		val12.Path = "AdItem";
		XamlServiceProvider val92 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val93 = new XmlNamespaceResolver();
		val93.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val93.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val93.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val93.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val93.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val93.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val93.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val93.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val93.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val93.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val92.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val93, typeof(MoreMenu).Assembly));
		BindingBase val94 = ((IMarkupExtension<BindingBase>)(object)val12).ProvideValue((IServiceProvider)val92);
		((BindableObject)val18).SetBinding(VisualElement.IsVisibleProperty, val94);
		((BindableObject)val18).SetValue(Image.AspectProperty, (object)(Aspect)1);
		((BindableObject)val18).SetValue(VisualElement.HeightRequestProperty, (object)70.0);
		val13.Path = "Img";
		XamlServiceProvider val95 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val96 = new XmlNamespaceResolver();
		val96.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val96.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val96.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val96.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val96.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val96.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val96.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val96.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val96.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val96.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val95.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val96, typeof(MoreMenu).Assembly));
		BindingBase val97 = ((IMarkupExtension<BindingBase>)(object)val13).ProvideValue((IServiceProvider)val95);
		((BindableObject)val14).SetBinding(UriImageSource.UriProperty, val97);
		((BindableObject)val14).SetValue(UriImageSource.CacheValidityProperty, (object)new TimeSpan(864000000000L));
		((BindableObject)val14).SetValue(UriImageSource.CachingEnabledProperty, (object)true);
		((BindableObject)val18).SetValue(Image.SourceProperty, (object)val14);
		val15.Name = "me";
		XamlServiceProvider val98 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 9];
		array4[0] = val16;
		array4[1] = val17;
		array4[2] = val18;
		array4[3] = val19;
		array4[4] = val73;
		array4[5] = val74;
		array4[6] = val76;
		array4[7] = val77;
		array4[8] = moreMenu;
		SimpleValueTargetProvider val99 = new SimpleValueTargetProvider(array4, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[10] { val78, val78, val78, val78, val78, val78, val78, val78, val78, val78 }, (object)moreMenu);
		object obj4 = (object)val99;
		val98.Add(typeFromHandle8, (object)val99);
		val98.Add(typeof(IReferenceProvider), obj4);
		val98.Add(typeof(IRootObjectProvider), obj4);
		object source3 = ((IMarkupExtension)val15).ProvideValue((IServiceProvider)val98);
		val16.Source = source3;
		val16.Path = "JumpAdCommand";
		XamlServiceProvider val100 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val101 = new XmlNamespaceResolver();
		val101.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val101.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val101.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val101.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val101.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val101.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val101.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val101.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val101.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val101.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val100.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val101, typeof(MoreMenu).Assembly));
		BindingBase val102 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val100);
		((BindableObject)val17).SetBinding(TapGestureRecognizer.CommandProperty, val102);
		((View)val18).GestureRecognizers.Add((IGestureRecognizer)(object)val17);
		((Layout)val19).Children.Add((IView)(object)val18);
		((Layout)val73).Children.Add((IView)(object)val19);
		((BindableObject)val72).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(79f / 255f, 77f / 255f, 77f / 255f, 1f)));
		((BindableObject)val72).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
		{
			CornerRadius = new CornerRadius(4.0, 4.0, 4.0, 4.0)
		});
		((BindableObject)val72).SetValue(Border.PaddingProperty, (object)new Thickness(20.0));
		((BindableObject)val72).SetValue(Border.StrokeThicknessProperty, (object)0.0);
		((BindableObject)val71).SetValue(StackBase.SpacingProperty, (object)10.0);
		((BindableObject)val26).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		val20.Name = "me";
		XamlServiceProvider val103 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 10];
		array5[0] = val21;
		array5[1] = val22;
		array5[2] = val26;
		array5[3] = val71;
		array5[4] = val72;
		array5[5] = val73;
		array5[6] = val74;
		array5[7] = val76;
		array5[8] = val77;
		array5[9] = moreMenu;
		SimpleValueTargetProvider val104 = new SimpleValueTargetProvider(array5, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[11]
		{
			val78, val78, val78, val78, val78, val78, val78, val78, val78, val78,
			val78
		}, (object)moreMenu);
		object obj5 = (object)val104;
		val103.Add(typeFromHandle10, (object)val104);
		val103.Add(typeof(IReferenceProvider), obj5);
		val103.Add(typeof(IRootObjectProvider), obj5);
		object source4 = ((IMarkupExtension)val20).ProvideValue((IServiceProvider)val103);
		val21.Source = source4;
		val21.Path = "RouteLotteryResultPageCommand";
		XamlServiceProvider val105 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val106 = new XmlNamespaceResolver();
		val106.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val106.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val106.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val106.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val106.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val106.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val106.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val106.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val106.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val106.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val105.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val106, typeof(MoreMenu).Assembly));
		BindingBase val107 = ((IMarkupExtension<BindingBase>)(object)val21).ProvideValue((IServiceProvider)val105);
		((BindableObject)val22).SetBinding(TapGestureRecognizer.CommandProperty, val107);
		((View)val26).GestureRecognizers.Add((IGestureRecognizer)(object)val22);
		((BindableObject)val23).SetValue(Label.TextProperty, (object)"开奖结果");
		((BindableObject)val23).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val23).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val26).Children.Add((IView)(object)val23);
		((BindableObject)val24).SetValue(BaseIconExtension<MaterialIcons>.IconProperty, (object)(MaterialIcons)1052);
		((BindableObject)val24).SetValue(BaseIcon.IconSizeProperty, (object)20.0);
		XamlServiceProvider val108 = new XamlServiceProvider();
		val108.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val25, (object)Image.SourceProperty));
		BindingBase val109 = ((IMarkupExtension<BindingBase>)(object)val24).ProvideValue((IServiceProvider)val108);
		((BindableObject)val25).SetBinding(Image.SourceProperty, val109);
		((BindableObject)val25).SetValue(VisualElement.WidthRequestProperty, (object)20.0);
		((BindableObject)val25).SetValue(VisualElement.HeightRequestProperty, (object)20.0);
		((BindableObject)val25).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((BindableObject)val25).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val26).Children.Add((IView)(object)val25);
		((Layout)val71).Children.Add((IView)(object)val26);
		((BindableObject)val27).SetValue(Border.StrokeThicknessProperty, (object)0.2);
		((Layout)val71).Children.Add((IView)(object)val27);
		((BindableObject)val34).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		val28.Name = "me";
		XamlServiceProvider val110 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 10];
		array6[0] = val29;
		array6[1] = val30;
		array6[2] = val34;
		array6[3] = val71;
		array6[4] = val72;
		array6[5] = val73;
		array6[6] = val74;
		array6[7] = val76;
		array6[8] = val77;
		array6[9] = moreMenu;
		SimpleValueTargetProvider val111 = new SimpleValueTargetProvider(array6, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[11]
		{
			val78, val78, val78, val78, val78, val78, val78, val78, val78, val78,
			val78
		}, (object)moreMenu);
		object obj6 = (object)val111;
		val110.Add(typeFromHandle12, (object)val111);
		val110.Add(typeof(IReferenceProvider), obj6);
		val110.Add(typeof(IRootObjectProvider), obj6);
		object source5 = ((IMarkupExtension)val28).ProvideValue((IServiceProvider)val110);
		val29.Source = source5;
		val29.Path = "routeInfoRegPageCommand";
		XamlServiceProvider val112 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val113 = new XmlNamespaceResolver();
		val113.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val113.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val113.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val113.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val113.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val113.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val113.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val113.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val113.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val113.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val112.Add(typeFromHandle13, (object)new XamlTypeResolver((IXmlNamespaceResolver)val113, typeof(MoreMenu).Assembly));
		BindingBase val114 = ((IMarkupExtension<BindingBase>)(object)val29).ProvideValue((IServiceProvider)val112);
		((BindableObject)val30).SetBinding(TapGestureRecognizer.CommandProperty, val114);
		((View)val34).GestureRecognizers.Add((IGestureRecognizer)(object)val30);
		((BindableObject)val31).SetValue(Label.TextProperty, (object)"意见收集");
		((BindableObject)val31).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val31).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val34).Children.Add((IView)(object)val31);
		((BindableObject)val32).SetValue(BaseIconExtension<MaterialIcons>.IconProperty, (object)(MaterialIcons)1013);
		((BindableObject)val32).SetValue(BaseIcon.IconSizeProperty, (object)20.0);
		XamlServiceProvider val115 = new XamlServiceProvider();
		val115.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val33, (object)Image.SourceProperty));
		BindingBase val116 = ((IMarkupExtension<BindingBase>)(object)val32).ProvideValue((IServiceProvider)val115);
		((BindableObject)val33).SetBinding(Image.SourceProperty, val116);
		((BindableObject)val33).SetValue(VisualElement.WidthRequestProperty, (object)20.0);
		((BindableObject)val33).SetValue(VisualElement.HeightRequestProperty, (object)20.0);
		((BindableObject)val33).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((BindableObject)val33).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val34).Children.Add((IView)(object)val33);
		((Layout)val71).Children.Add((IView)(object)val34);
		((BindableObject)val35).SetValue(Border.StrokeThicknessProperty, (object)0.2);
		((Layout)val71).Children.Add((IView)(object)val35);
		((BindableObject)val42).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		val36.Name = "me";
		XamlServiceProvider val117 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 10];
		array7[0] = val37;
		array7[1] = val38;
		array7[2] = val42;
		array7[3] = val71;
		array7[4] = val72;
		array7[5] = val73;
		array7[6] = val74;
		array7[7] = val76;
		array7[8] = val77;
		array7[9] = moreMenu;
		SimpleValueTargetProvider val118 = new SimpleValueTargetProvider(array7, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[11]
		{
			val78, val78, val78, val78, val78, val78, val78, val78, val78, val78,
			val78
		}, (object)moreMenu);
		object obj7 = (object)val118;
		val117.Add(typeFromHandle14, (object)val118);
		val117.Add(typeof(IReferenceProvider), obj7);
		val117.Add(typeof(IRootObjectProvider), obj7);
		object source6 = ((IMarkupExtension)val36).ProvideValue((IServiceProvider)val117);
		val37.Source = source6;
		val37.Path = "ShareAppCommand";
		XamlServiceProvider val119 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val120 = new XmlNamespaceResolver();
		val120.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val120.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val120.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val120.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val120.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val120.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val120.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val120.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val120.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val120.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val119.Add(typeFromHandle15, (object)new XamlTypeResolver((IXmlNamespaceResolver)val120, typeof(MoreMenu).Assembly));
		BindingBase val121 = ((IMarkupExtension<BindingBase>)(object)val37).ProvideValue((IServiceProvider)val119);
		((BindableObject)val38).SetBinding(TapGestureRecognizer.CommandProperty, val121);
		((View)val42).GestureRecognizers.Add((IGestureRecognizer)(object)val38);
		((BindableObject)val39).SetValue(Label.TextProperty, (object)"分享软件");
		((BindableObject)val39).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val39).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val42).Children.Add((IView)(object)val39);
		((BindableObject)val40).SetValue(BaseIconExtension<MaterialIcons>.IconProperty, (object)(MaterialIcons)1754);
		((BindableObject)val40).SetValue(BaseIcon.IconSizeProperty, (object)20.0);
		XamlServiceProvider val122 = new XamlServiceProvider();
		val122.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val41, (object)Image.SourceProperty));
		BindingBase val123 = ((IMarkupExtension<BindingBase>)(object)val40).ProvideValue((IServiceProvider)val122);
		((BindableObject)val41).SetBinding(Image.SourceProperty, val123);
		((BindableObject)val41).SetValue(VisualElement.WidthRequestProperty, (object)20.0);
		((BindableObject)val41).SetValue(VisualElement.HeightRequestProperty, (object)20.0);
		((BindableObject)val41).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((BindableObject)val41).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val42).Children.Add((IView)(object)val41);
		((Layout)val71).Children.Add((IView)(object)val42);
		((BindableObject)val43).SetValue(Border.StrokeThicknessProperty, (object)0.2);
		((Layout)val71).Children.Add((IView)(object)val43);
		((BindableObject)val50).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		((BindableObject)val50).SetValue(FlexLayout.AlignItemsProperty, (object)(FlexAlignItems)1);
		val44.Name = "me";
		XamlServiceProvider val124 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IProvideValueTarget);
		object[] array8 = new object[0 + 10];
		array8[0] = val45;
		array8[1] = val46;
		array8[2] = val50;
		array8[3] = val71;
		array8[4] = val72;
		array8[5] = val73;
		array8[6] = val74;
		array8[7] = val76;
		array8[8] = val77;
		array8[9] = moreMenu;
		SimpleValueTargetProvider val125 = new SimpleValueTargetProvider(array8, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[11]
		{
			val78, val78, val78, val78, val78, val78, val78, val78, val78, val78,
			val78
		}, (object)moreMenu);
		object obj8 = (object)val125;
		val124.Add(typeFromHandle16, (object)val125);
		val124.Add(typeof(IReferenceProvider), obj8);
		val124.Add(typeof(IRootObjectProvider), obj8);
		object source7 = ((IMarkupExtension)val44).ProvideValue((IServiceProvider)val124);
		val45.Source = source7;
		val45.Path = "RouteVersionInfoPageCommand";
		XamlServiceProvider val126 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val127 = new XmlNamespaceResolver();
		val127.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val127.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val127.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val127.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val127.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val127.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val127.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val127.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val127.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val127.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val126.Add(typeFromHandle17, (object)new XamlTypeResolver((IXmlNamespaceResolver)val127, typeof(MoreMenu).Assembly));
		BindingBase val128 = ((IMarkupExtension<BindingBase>)(object)val45).ProvideValue((IServiceProvider)val126);
		((BindableObject)val46).SetBinding(TapGestureRecognizer.CommandProperty, val128);
		((View)val50).GestureRecognizers.Add((IGestureRecognizer)(object)val46);
		((BindableObject)val47).SetValue(Label.TextProperty, (object)"版本信息");
		((BindableObject)val47).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val47).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val50).Children.Add((IView)(object)val47);
		((BindableObject)val48).SetValue(BaseIconExtension<MaterialIcons>.IconProperty, (object)(MaterialIcons)1959);
		((BindableObject)val48).SetValue(BaseIcon.IconSizeProperty, (object)20.0);
		XamlServiceProvider val129 = new XamlServiceProvider();
		val129.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val49, (object)Image.SourceProperty));
		BindingBase val130 = ((IMarkupExtension<BindingBase>)(object)val48).ProvideValue((IServiceProvider)val129);
		((BindableObject)val49).SetBinding(Image.SourceProperty, val130);
		((BindableObject)val49).SetValue(VisualElement.WidthRequestProperty, (object)20.0);
		((BindableObject)val49).SetValue(VisualElement.HeightRequestProperty, (object)20.0);
		((BindableObject)val49).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((BindableObject)val49).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val50).Children.Add((IView)(object)val49);
		((Layout)val71).Children.Add((IView)(object)val50);
		((BindableObject)val51).SetValue(Border.StrokeThicknessProperty, (object)0.2);
		((Layout)val71).Children.Add((IView)(object)val51);
		((BindableObject)val62).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		((BindableObject)val52).SetValue(Label.TextProperty, (object)"官方网站");
		((BindableObject)val52).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val52).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val62).Children.Add((IView)(object)val52);
		((BindableObject)val61).SetValue(StackBase.SpacingProperty, (object)10.0);
		((BindableObject)val59).SetValue(StackBase.SpacingProperty, (object)20.0);
		((BindableObject)val59).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val54).SetValue(Label.TextProperty, (object)"http://www.tmzs.com");
		((BindableObject)val54).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val54).SetValue(Label.TextColorProperty, (object)new Color(165f / 255f, 165f / 255f, 251f / 255f, 1f));
		((BindableObject)val54).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)2);
		val53.Tapped += moreMenu.handlerRouterUrl;
		((View)val54).GestureRecognizers.Add((IGestureRecognizer)(object)val53);
		((Layout)val59).Children.Add((IView)(object)val54);
		((BindableObject)val56).SetValue(Label.TextProperty, (object)"http://www.81788.com");
		((BindableObject)val56).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val56).SetValue(Label.TextColorProperty, (object)new Color(165f / 255f, 165f / 255f, 251f / 255f, 1f));
		((BindableObject)val56).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)2);
		val55.Tapped += moreMenu.handlerRouterUrl;
		((View)val56).GestureRecognizers.Add((IGestureRecognizer)(object)val55);
		((Layout)val59).Children.Add((IView)(object)val56);
		((BindableObject)val58).SetValue(Label.TextProperty, (object)"http://www.挑码助手.com");
		((BindableObject)val58).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val58).SetValue(Label.TextColorProperty, (object)new Color(165f / 255f, 165f / 255f, 251f / 255f, 1f));
		((BindableObject)val58).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)2);
		val57.Tapped += moreMenu.handlerRouterUrl;
		((View)val58).GestureRecognizers.Add((IGestureRecognizer)(object)val57);
		((Layout)val59).Children.Add((IView)(object)val58);
		((Layout)val61).Children.Add((IView)(object)val59);
		((BindableObject)val60).SetValue(Label.TextProperty, (object)"提示: PC版本请通过电脑浏览器输入以上链接即可");
		((BindableObject)val60).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val60).SetValue(Label.FontSizeProperty, (object)10.0);
		((BindableObject)val60).SetValue(Label.TextColorProperty, (object)new Color(1f, 126f / 255f, 126f / 255f, 1f));
		((BindableObject)val60).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)2);
		((Layout)val61).Children.Add((IView)(object)val60);
		((Layout)val62).Children.Add((IView)(object)val61);
		((Layout)val71).Children.Add((IView)(object)val62);
		((BindableObject)val63).SetValue(Border.StrokeThicknessProperty, (object)0.2);
		((Layout)val71).Children.Add((IView)(object)val63);
		((BindableObject)val70).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		val64.Name = "me";
		XamlServiceProvider val131 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IProvideValueTarget);
		object[] array9 = new object[0 + 10];
		array9[0] = val65;
		array9[1] = val66;
		array9[2] = val70;
		array9[3] = val71;
		array9[4] = val72;
		array9[5] = val73;
		array9[6] = val74;
		array9[7] = val76;
		array9[8] = val77;
		array9[9] = moreMenu;
		SimpleValueTargetProvider val132 = new SimpleValueTargetProvider(array9, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[11]
		{
			val78, val78, val78, val78, val78, val78, val78, val78, val78, val78,
			val78
		}, (object)moreMenu);
		object obj9 = (object)val132;
		val131.Add(typeFromHandle18, (object)val132);
		val131.Add(typeof(IReferenceProvider), obj9);
		val131.Add(typeof(IRootObjectProvider), obj9);
		object source8 = ((IMarkupExtension)val64).ProvideValue((IServiceProvider)val131);
		val65.Source = source8;
		val65.Path = "RouteSettingPageCommand";
		XamlServiceProvider val133 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val134 = new XmlNamespaceResolver();
		val134.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val134.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val134.Add("pageGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val134.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val134.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val134.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val134.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val134.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val134.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val134.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val133.Add(typeFromHandle19, (object)new XamlTypeResolver((IXmlNamespaceResolver)val134, typeof(MoreMenu).Assembly));
		BindingBase val135 = ((IMarkupExtension<BindingBase>)(object)val65).ProvideValue((IServiceProvider)val133);
		((BindableObject)val66).SetBinding(TapGestureRecognizer.CommandProperty, val135);
		((View)val70).GestureRecognizers.Add((IGestureRecognizer)(object)val66);
		((BindableObject)val67).SetValue(Label.TextProperty, (object)"设置");
		((BindableObject)val67).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val67).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val70).Children.Add((IView)(object)val67);
		((BindableObject)val68).SetValue(BaseIconExtension<MaterialIcons>.IconProperty, (object)(MaterialIcons)1731);
		((BindableObject)val68).SetValue(BaseIcon.IconSizeProperty, (object)20.0);
		XamlServiceProvider val136 = new XamlServiceProvider();
		val136.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val69, (object)Image.SourceProperty));
		BindingBase val137 = ((IMarkupExtension<BindingBase>)(object)val68).ProvideValue((IServiceProvider)val136);
		((BindableObject)val69).SetBinding(Image.SourceProperty, val137);
		((BindableObject)val69).SetValue(VisualElement.WidthRequestProperty, (object)20.0);
		((BindableObject)val69).SetValue(VisualElement.HeightRequestProperty, (object)20.0);
		((BindableObject)val69).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((BindableObject)val69).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val70).Children.Add((IView)(object)val69);
		((Layout)val71).Children.Add((IView)(object)val70);
		((BindableObject)val72).SetValue(Border.ContentProperty, (object)val71);
		((Layout)val73).Children.Add((IView)(object)val72);
		val74.Content = (View)(object)val73;
		((Layout)val76).Children.Add((IView)(object)val74);
		((BindableObject)val75).SetValue(Grid.RowProperty, (object)2);
		((Layout)val76).Children.Add((IView)(object)val75);
		((Layout)val77).Children.Add((IView)(object)val76);
		((BindableObject)moreMenu).SetValue(ContentPage.ContentProperty, (object)val77);
	}
}
