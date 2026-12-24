using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Behaviors;
using CommunityToolkit.Maui.Converters;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.Input;
using FFImageLoading.Cache;
using FFImageLoading.Maui;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using Syncfusion.Maui.Toolkit;
using Syncfusion.Maui.Toolkit.TextInputLayout;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.service;
using QFApp.Services.HeCai.mvcs.view.componts;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.view.pages;

[XamlFilePath("mvcs\\view\\pages\\InfoRegSumbitPage.xaml")]
public class InfoRegSumbitPage : ContentPage, IQueryAttributable
{
	public static readonly BindableProperty IsRefreshingProperty = BindableProperty.Create("IsRefreshing", typeof(bool), typeof(InfoRegSumbitPage), (object)false, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage me;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? _routerMyInfoRegListPageCommand;

	public bool IsRefreshing
	{
		get
		{
			return (bool)GetValue(IsRefreshingProperty);
		}
		set
		{
			SetValue(IsRefreshingProperty, (object)value);
		}
	}

	public AppInfoRegRecordService.FormData FormData { get; } = new AppInfoRegRecordService.FormData();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand routerMyInfoRegListPageCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = _routerMyInfoRegListPageCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)routerMyInfoRegListPage);
				RelayCommand val2 = val;
				_routerMyInfoRegListPageCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public InfoRegSumbitPage()
	{
		InitializeComponent();
	}

	private async void routerMyInfoRegListPage()
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object> { { "app_type", FormData.AppType } };
		await HeCaiNav.GoAsync("InfoRegListPage", dictionary);
	}

	private async void handlerSelectImg(object sender, TappedEventArgs e)
	{
		try
		{
			Dictionary<DevicePlatform, IEnumerable<string>> dictionary = new Dictionary<DevicePlatform, IEnumerable<string>>();
			dictionary.Add(DevicePlatform.iOS, new string[1] { "public.my.comic.extension" });
			dictionary.Add(DevicePlatform.Android, new string[2] { "image/jpeg", "image/png" });
			dictionary.Add(DevicePlatform.WinUI, new string[2] { ".jpg", ".png" });
			dictionary.Add(DevicePlatform.Tizen, new string[1] { "*/*" });
			dictionary.Add(DevicePlatform.macOS, new string[2] { ".jpg", ".png" });
			FilePickerFileType fileTypes = new FilePickerFileType((IDictionary<DevicePlatform, IEnumerable<string>>)dictionary);
			FileResult val = await FilePicker.PickAsync(new PickOptions
			{
				PickerTitle = "请选择图片",
				FileTypes = fileTypes
			});
			if (val != null && (((FileBase)val).FileName.EndsWith("jpg", StringComparison.OrdinalIgnoreCase) || ((FileBase)val).FileName.EndsWith("png", StringComparison.OrdinalIgnoreCase)))
			{
				FormData.Img = new FileInfo(((FileBase)val).FullPath);
			}
		}
		catch (Exception ex)
		{
			await ((IAlert)Toast.Make("选择失败" + ex.Message, (ToastDuration)0, 14.0)).Show(default(CancellationToken));
		}
	}

	private async void handlerBackLastPage(object sender, TappedEventArgs e)
	{
	}

	private void handlerSumitInfoReg(object sender, TappedEventArgs e)
	{
		IsRefreshing = true;
		if (string.IsNullOrEmpty(FormData.Title) || string.IsNullOrEmpty(FormData.Message))
		{
			((IAlert)Toast.Make("请详细描述,谢谢配合", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
		}
		else
		{
			Task.Run(async () =>
			{
				BodyBase bodyBase = await SingleServiceInstance<AppInfoRegRecordService>.Instance.Record(FormData);
				if (bodyBase != null && bodyBase.code == 0)
				{
					MainThreadStaticClass.InvokeOnMainThread(() =>
					{
						((IAlert)Toast.Make("提交成功", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
						FormData.Reset();
						_ = HeCaiNav.BackAsync();
					});
				}
				else
				{
					MainThreadStaticClass.InvokeOnMainThread(() =>
					{
						((IAlert)Toast.Make("提交失败", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
					});
				}
			});
		}
		IsRefreshing = false;
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (query.ContainsKey("app_type"))
		{
			FormData.AppType = new AppTypeEnum(query["app_type"].ToString());
		}
		if (!query.IsReadOnly)
		{
			query.Clear();
		}
		FormData.Reset();
	}

	public static void RegisterRouteList()
	{
		Routing.RegisterRoute("InfoRegSumbitPage", typeof(InfoRegSumbitPage));
		Routing.RegisterRoute("InfoRegListPage", typeof(InfoRegListPage));
		Routing.RegisterRoute("InfoRegFeedbackInfoPage", typeof(InfoRegFeedbackInfoPage));
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	private void InitializeComponent()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Expected Obj, but got Unknown
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Expected Obj, but got Unknown
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected Obj, but got Unknown
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected Obj, but got Unknown
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Expected Obj, but got Unknown
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Expected Obj, but got Unknown
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Expected Obj, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Expected Obj, but got Unknown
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
		//IL_01c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01cb: Expected Obj, but got Unknown
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d6: Expected Obj, but got Unknown
		//IL_03d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Expected Obj, but got Unknown
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0400: Unknown result type (might be due to invalid IL or missing references)
		//IL_0406: Expected Obj, but got Unknown
		//IL_0408: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0413: Expected Obj, but got Unknown
		//IL_0415: Unknown result type (might be due to invalid IL or missing references)
		//IL_041a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Expected Obj, but got Unknown
		//IL_0420: Unknown result type (might be due to invalid IL or missing references)
		//IL_042a: Expected Obj, but got Unknown
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_0471: Expected Obj, but got Unknown
		//IL_046c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0476: Expected Obj, but got Unknown
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0528: Unknown result type (might be due to invalid IL or missing references)
		//IL_052d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Expected Obj, but got Unknown
		//IL_05b2: Expected Obj, but got Unknown
		//IL_05b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05db: Expected Obj, but got Unknown
		//IL_05f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0601: Unknown result type (might be due to invalid IL or missing references)
		//IL_0606: Unknown result type (might be due to invalid IL or missing references)
		//IL_0616: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0636: Unknown result type (might be due to invalid IL or missing references)
		//IL_0646: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_0666: Unknown result type (might be due to invalid IL or missing references)
		//IL_068a: Expected Obj, but got Unknown
		//IL_0685: Unknown result type (might be due to invalid IL or missing references)
		//IL_068f: Expected Obj, but got Unknown
		//IL_0694: Expected Obj, but got Unknown
		//IL_071c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0721: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_0785: Expected Obj, but got Unknown
		//IL_078a: Expected Obj, but got Unknown
		//IL_078a: Unknown result type (might be due to invalid IL or missing references)
		//IL_079c: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Expected Obj, but got Unknown
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0801: Unknown result type (might be due to invalid IL or missing references)
		//IL_0811: Unknown result type (might be due to invalid IL or missing references)
		//IL_0821: Unknown result type (might be due to invalid IL or missing references)
		//IL_0831: Unknown result type (might be due to invalid IL or missing references)
		//IL_0841: Unknown result type (might be due to invalid IL or missing references)
		//IL_0865: Expected Obj, but got Unknown
		//IL_0860: Unknown result type (might be due to invalid IL or missing references)
		//IL_086a: Expected Obj, but got Unknown
		//IL_086f: Expected Obj, but got Unknown
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b8: Expected Obj, but got Unknown
		//IL_08ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c5: Expected Obj, but got Unknown
		//IL_08c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08d2: Expected Obj, but got Unknown
		//IL_08d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_08dc: Expected Obj, but got Unknown
		//IL_08e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0911: Unknown result type (might be due to invalid IL or missing references)
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_0986: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Unknown result type (might be due to invalid IL or missing references)
		//IL_098e: Expected Obj, but got Unknown
		//IL_0993: Expected Obj, but got Unknown
		//IL_0993: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09bc: Expected Obj, but got Unknown
		//IL_09d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09da: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a6e: Expected Obj, but got Unknown
		//IL_0a69: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a73: Expected Obj, but got Unknown
		//IL_0a78: Expected Obj, but got Unknown
		//IL_0bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c9e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca6: Expected Obj, but got Unknown
		//IL_0cab: Expected Obj, but got Unknown
		//IL_0cab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd4: Expected Obj, but got Unknown
		//IL_0ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d02: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d86: Expected Obj, but got Unknown
		//IL_0d81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8b: Expected Obj, but got Unknown
		//IL_0d90: Expected Obj, but got Unknown
		//IL_0dde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de8: Expected Obj, but got Unknown
		//IL_0e41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Expected Obj, but got Unknown
		//IL_0e93: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e98: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f2c: Expected Obj, but got Unknown
		//IL_0f27: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f31: Expected Obj, but got Unknown
		//IL_0f36: Expected Obj, but got Unknown
		//IL_0f72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7c: Expected Obj, but got Unknown
		//IL_0ff8: Unknown result type (might be due to invalid IL or missing references)
		//IL_1002: Expected Obj, but got Unknown
		//IL_106b: Unknown result type (might be due to invalid IL or missing references)
		//IL_10af: Unknown result type (might be due to invalid IL or missing references)
		//IL_10b9: Expected Obj, but got Unknown
		//IL_1101: Unknown result type (might be due to invalid IL or missing references)
		//IL_1106: Unknown result type (might be due to invalid IL or missing references)
		//IL_1111: Unknown result type (might be due to invalid IL or missing references)
		//IL_1116: Unknown result type (might be due to invalid IL or missing references)
		//IL_1126: Unknown result type (might be due to invalid IL or missing references)
		//IL_1136: Unknown result type (might be due to invalid IL or missing references)
		//IL_1146: Unknown result type (might be due to invalid IL or missing references)
		//IL_1156: Unknown result type (might be due to invalid IL or missing references)
		//IL_1166: Unknown result type (might be due to invalid IL or missing references)
		//IL_1176: Unknown result type (might be due to invalid IL or missing references)
		//IL_119a: Expected Obj, but got Unknown
		//IL_1195: Unknown result type (might be due to invalid IL or missing references)
		//IL_119f: Expected Obj, but got Unknown
		//IL_11a4: Expected Obj, but got Unknown
		//IL_11ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1268: Unknown result type (might be due to invalid IL or missing references)
		//IL_1272: Expected Obj, but got Unknown
		//IL_12af: Unknown result type (might be due to invalid IL or missing references)
		//IL_12e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_131f: Unknown result type (might be due to invalid IL or missing references)
		//IL_137d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1387: Expected Obj, but got Unknown
		//IL_1382: Unknown result type (might be due to invalid IL or missing references)
		//IL_138c: Expected Obj, but got Unknown
		//IL_1393: Unknown result type (might be due to invalid IL or missing references)
		//IL_1398: Unknown result type (might be due to invalid IL or missing references)
		//IL_13bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_13cc: Expected Obj, but got Unknown
		//IL_13e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f1: Expected Obj, but got Unknown
		//IL_13ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_13f6: Expected Obj, but got Unknown
		//IL_1439: Unknown result type (might be due to invalid IL or missing references)
		//IL_1448: Expected Obj, but got Unknown
		//IL_14dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_14e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_14ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_14f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_1501: Unknown result type (might be due to invalid IL or missing references)
		//IL_1511: Unknown result type (might be due to invalid IL or missing references)
		//IL_1521: Unknown result type (might be due to invalid IL or missing references)
		//IL_1531: Unknown result type (might be due to invalid IL or missing references)
		//IL_1541: Unknown result type (might be due to invalid IL or missing references)
		//IL_1551: Unknown result type (might be due to invalid IL or missing references)
		//IL_1575: Expected Obj, but got Unknown
		//IL_1570: Unknown result type (might be due to invalid IL or missing references)
		//IL_157a: Expected Obj, but got Unknown
		//IL_157f: Expected Obj, but got Unknown
		//IL_159d: Unknown result type (might be due to invalid IL or missing references)
		//IL_15a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_15b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_15f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1602: Unknown result type (might be due to invalid IL or missing references)
		//IL_1612: Unknown result type (might be due to invalid IL or missing references)
		//IL_1636: Expected Obj, but got Unknown
		//IL_1631: Unknown result type (might be due to invalid IL or missing references)
		//IL_163b: Expected Obj, but got Unknown
		//IL_1640: Expected Obj, but got Unknown
		//IL_170f: Unknown result type (might be due to invalid IL or missing references)
		//IL_176a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1774: Expected Obj, but got Unknown
		//IL_17dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1807: Unknown result type (might be due to invalid IL or missing references)
		//IL_1811: Expected Obj, but got Unknown
		//IL_1859: Unknown result type (might be due to invalid IL or missing references)
		//IL_185e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1869: Unknown result type (might be due to invalid IL or missing references)
		//IL_186e: Unknown result type (might be due to invalid IL or missing references)
		//IL_187e: Unknown result type (might be due to invalid IL or missing references)
		//IL_188e: Unknown result type (might be due to invalid IL or missing references)
		//IL_189e: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_18be: Unknown result type (might be due to invalid IL or missing references)
		//IL_18ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f2: Expected Obj, but got Unknown
		//IL_18ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_18f7: Expected Obj, but got Unknown
		//IL_18fc: Expected Obj, but got Unknown
		//IL_1938: Unknown result type (might be due to invalid IL or missing references)
		//IL_1942: Expected Obj, but got Unknown
		//IL_19be: Unknown result type (might be due to invalid IL or missing references)
		//IL_19c8: Expected Obj, but got Unknown
		//IL_1a31: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_1a65: Expected Obj, but got Unknown
		//IL_1aad: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ab2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1abd: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ac2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ae2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1af2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b02: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b22: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b46: Expected Obj, but got Unknown
		//IL_1b41: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b4b: Expected Obj, but got Unknown
		//IL_1b50: Expected Obj, but got Unknown
		//IL_1b8c: Unknown result type (might be due to invalid IL or missing references)
		//IL_1b96: Expected Obj, but got Unknown
		//IL_1c12: Unknown result type (might be due to invalid IL or missing references)
		//IL_1c1c: Expected Obj, but got Unknown
		//IL_1c85: Unknown result type (might be due to invalid IL or missing references)
		//IL_1caf: Unknown result type (might be due to invalid IL or missing references)
		//IL_1cb9: Expected Obj, but got Unknown
		//IL_1d01: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d06: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d11: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d16: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d26: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d36: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d46: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d56: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d9a: Expected Obj, but got Unknown
		//IL_1d95: Unknown result type (might be due to invalid IL or missing references)
		//IL_1d9f: Expected Obj, but got Unknown
		//IL_1da4: Expected Obj, but got Unknown
		//IL_1de0: Unknown result type (might be due to invalid IL or missing references)
		//IL_1dea: Expected Obj, but got Unknown
		//IL_1e66: Unknown result type (might be due to invalid IL or missing references)
		//IL_1e70: Expected Obj, but got Unknown
		//IL_1ed9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f0d: Expected Obj, but got Unknown
		//IL_1f55: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f5a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f65: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f7a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f8a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1f9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1faa: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fba: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fca: Unknown result type (might be due to invalid IL or missing references)
		//IL_1fee: Expected Obj, but got Unknown
		//IL_1fe9: Unknown result type (might be due to invalid IL or missing references)
		//IL_1ff3: Expected Obj, but got Unknown
		//IL_1ff8: Expected Obj, but got Unknown
		//IL_2034: Unknown result type (might be due to invalid IL or missing references)
		//IL_203e: Expected Obj, but got Unknown
		//IL_20ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_20c4: Expected Obj, but got Unknown
		//IL_212d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2157: Unknown result type (might be due to invalid IL or missing references)
		//IL_2161: Expected Obj, but got Unknown
		//IL_21a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_21b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_21be: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_21de: Unknown result type (might be due to invalid IL or missing references)
		//IL_21ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_21fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_220e: Unknown result type (might be due to invalid IL or missing references)
		//IL_221e: Unknown result type (might be due to invalid IL or missing references)
		//IL_2242: Expected Obj, but got Unknown
		//IL_223d: Unknown result type (might be due to invalid IL or missing references)
		//IL_2247: Expected Obj, but got Unknown
		//IL_224c: Expected Obj, but got Unknown
		//IL_2288: Unknown result type (might be due to invalid IL or missing references)
		//IL_2292: Expected Obj, but got Unknown
		//IL_2322: Unknown result type (might be due to invalid IL or missing references)
		//IL_234c: Unknown result type (might be due to invalid IL or missing references)
		//IL_2356: Expected Obj, but got Unknown
		//IL_2351: Unknown result type (might be due to invalid IL or missing references)
		//IL_235b: Expected Obj, but got Unknown
		//IL_2386: Unknown result type (might be due to invalid IL or missing references)
		//IL_23a5: Unknown result type (might be due to invalid IL or missing references)
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		TapGestureRecognizer val3 = new TapGestureRecognizer();
		IconTintColorBehavior val4 = new IconTintColorBehavior();
		Image val5 = new Image();
		HorizontalStackLayout val6 = new HorizontalStackLayout();
		StatusBarView statusBarView = new StatusBarView();
		ReferenceExtension val7 = new ReferenceExtension();
		BindingExtension val8 = new BindingExtension();
		ReferenceExtension val9 = new ReferenceExtension();
		BindingExtension val10 = new BindingExtension();
		AppInfoRegTypeEnum suggestion = AppInfoRegTypeEnum.Suggestion;
		RadioButton val11 = new RadioButton();
		AppInfoRegTypeEnum bug = AppInfoRegTypeEnum.Bug;
		RadioButton val12 = new RadioButton();
		AppInfoRegTypeEnum cooperate = AppInfoRegTypeEnum.Cooperate;
		RadioButton val13 = new RadioButton();
		HorizontalStackLayout val14 = new HorizontalStackLayout();
		ReferenceExtension val15 = new ReferenceExtension();
		BindingExtension val16 = new BindingExtension();
		LabelStyle val17 = new LabelStyle();
		BindingExtension val18 = new BindingExtension();
		Entry val19 = new Entry();
		SfTextInputLayout val20 = new SfTextInputLayout();
		LabelStyle val21 = new LabelStyle();
		BindingExtension val22 = new BindingExtension();
		Editor val23 = new Editor();
		SfTextInputLayout val24 = new SfTextInputLayout();
		Label val25 = new Label();
		TapGestureRecognizer val26 = new TapGestureRecognizer();
		SvgCachedImage val27 = new SvgCachedImage();
		IsNotNullConverter val28 = new IsNotNullConverter();
		BindingExtension val29 = new BindingExtension();
		BindingExtension val30 = new BindingExtension();
		CachedImage val31 = new CachedImage();
		Grid val32 = new Grid();
		Border val33 = new Border();
		Label val34 = new Label();
		LabelStyle val35 = new LabelStyle();
		BindingExtension val36 = new BindingExtension();
		Entry val37 = new Entry();
		SfTextInputLayout val38 = new SfTextInputLayout();
		LabelStyle val39 = new LabelStyle();
		BindingExtension val40 = new BindingExtension();
		Entry val41 = new Entry();
		SfTextInputLayout val42 = new SfTextInputLayout();
		LabelStyle val43 = new LabelStyle();
		BindingExtension val44 = new BindingExtension();
		Entry val45 = new Entry();
		SfTextInputLayout val46 = new SfTextInputLayout();
		LabelStyle val47 = new LabelStyle();
		BindingExtension val48 = new BindingExtension();
		Entry val49 = new Entry();
		SfTextInputLayout val50 = new SfTextInputLayout();
		LabelStyle val51 = new LabelStyle();
		BindingExtension val52 = new BindingExtension();
		Entry val53 = new Entry();
		SfTextInputLayout val54 = new SfTextInputLayout();
		VerticalStackLayout val55 = new VerticalStackLayout();
		ScrollView val56 = new ScrollView();
		TapGestureRecognizer val57 = new TapGestureRecognizer();
		Button val58 = new Button();
		Grid val59 = new Grid();
		RefreshView val60 = new RefreshView();
		NavigationBarView navigationBarView = new NavigationBarView();
		Grid val61 = new Grid();
		InfoRegSumbitPage infoRegSumbitPage;
		NameScope val62 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(infoRegSumbitPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)infoRegSumbitPage, (INameScope)(object)val62);
		((INameScope)val62).RegisterName("me", (object)infoRegSumbitPage);
		if (((Element)infoRegSumbitPage).StyleId == null)
		{
			((Element)infoRegSumbitPage).StyleId = "me";
		}
		((Element)val61).transientNamescope = (INameScope)(object)val62;
		((Element)statusBarView).transientNamescope = (INameScope)(object)val62;
		((Element)val6).transientNamescope = (INameScope)(object)val62;
		((Element)val5).transientNamescope = (INameScope)(object)val62;
		((Element)val3).transientNamescope = (INameScope)(object)val62;
		((Element)val60).transientNamescope = (INameScope)(object)val62;
		((Element)val59).transientNamescope = (INameScope)(object)val62;
		((Element)val14).transientNamescope = (INameScope)(object)val62;
		((Element)val11).transientNamescope = (INameScope)(object)val62;
		((Element)val12).transientNamescope = (INameScope)(object)val62;
		((Element)val13).transientNamescope = (INameScope)(object)val62;
		((Element)val56).transientNamescope = (INameScope)(object)val62;
		((Element)val55).transientNamescope = (INameScope)(object)val62;
		((Element)val20).transientNamescope = (INameScope)(object)val62;
		((Element)val17).transientNamescope = (INameScope)(object)val62;
		((Element)val19).transientNamescope = (INameScope)(object)val62;
		((Element)val24).transientNamescope = (INameScope)(object)val62;
		((Element)val21).transientNamescope = (INameScope)(object)val62;
		((Element)val23).transientNamescope = (INameScope)(object)val62;
		((Element)val25).transientNamescope = (INameScope)(object)val62;
		((Element)val33).transientNamescope = (INameScope)(object)val62;
		((Element)val26).transientNamescope = (INameScope)(object)val62;
		((Element)val32).transientNamescope = (INameScope)(object)val62;
		((Element)val27).transientNamescope = (INameScope)(object)val62;
		((Element)val31).transientNamescope = (INameScope)(object)val62;
		((Element)val34).transientNamescope = (INameScope)(object)val62;
		((Element)val38).transientNamescope = (INameScope)(object)val62;
		((Element)val35).transientNamescope = (INameScope)(object)val62;
		((Element)val37).transientNamescope = (INameScope)(object)val62;
		((Element)val42).transientNamescope = (INameScope)(object)val62;
		((Element)val39).transientNamescope = (INameScope)(object)val62;
		((Element)val41).transientNamescope = (INameScope)(object)val62;
		((Element)val46).transientNamescope = (INameScope)(object)val62;
		((Element)val43).transientNamescope = (INameScope)(object)val62;
		((Element)val45).transientNamescope = (INameScope)(object)val62;
		((Element)val50).transientNamescope = (INameScope)(object)val62;
		((Element)val47).transientNamescope = (INameScope)(object)val62;
		((Element)val49).transientNamescope = (INameScope)(object)val62;
		((Element)val54).transientNamescope = (INameScope)(object)val62;
		((Element)val51).transientNamescope = (INameScope)(object)val62;
		((Element)val53).transientNamescope = (INameScope)(object)val62;
		((Element)val58).transientNamescope = (INameScope)(object)val62;
		((Element)val57).transientNamescope = (INameScope)(object)val62;
		((Element)navigationBarView).transientNamescope = (INameScope)(object)val62;
		me = (ContentPage)(object)infoRegSumbitPage;
		((BindableObject)infoRegSumbitPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)infoRegSumbitPage).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)infoRegSumbitPage).SetValue(Page.TitleProperty, (object)"信息采集");
		((BindableObject)val61).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val61).SetValue(VisualElement.BackgroundProperty, (object)Brush.WhiteSmoke);
		((BindableObject)statusBarView).SetValue(StatusBarView.TitleProperty, (object)"信息采集");
		((BindableObject)statusBarView).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)statusBarView).SetValue(StatusBarView.BackArrowColorProperty, (object)Colors.White);
		((BindableObject)statusBarView).SetValue(StatusBarView.TextColorProperty, (object)Colors.White);
		((BindableObject)val6).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 10.0, 0.0));
		((BindableObject)val5).SetValue(Image.SourceProperty, (object)ImageSource.FromFile("icon_note.png"));
		((BindableObject)val5).SetValue(VisualElement.WidthRequestProperty, (object)30.0);
		((BindableObject)val5).SetValue(VisualElement.HeightRequestProperty, (object)30.0);
		val.Name = "me";
		XamlServiceProvider val63 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 7];
		array[0] = val2;
		array[1] = val3;
		array[2] = val5;
		array[3] = val6;
		array[4] = statusBarView;
		array[5] = val61;
		array[6] = infoRegSumbitPage;
		SimpleValueTargetProvider val64 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val62, val62, val62, val62, val62, val62, val62, val62 }, (object)infoRegSumbitPage);
		object obj = (object)val64;
		val63.Add(typeFromHandle, (object)val64);
		val63.Add(typeof(IReferenceProvider), obj);
		val63.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val63);
		val2.Source = source;
		val2.Path = "routerMyInfoRegListPageCommand";
		XamlServiceProvider val65 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val66 = new XmlNamespaceResolver();
		val66.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val66.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val66.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val66.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val66.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val66.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val66.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val65.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val66, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val67 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val65);
		((BindableObject)val3).SetBinding(TapGestureRecognizer.CommandProperty, val67);
		((View)val5).GestureRecognizers.Add((IGestureRecognizer)(object)val3);
		((BindableObject)val4).SetValue(IconTintColorBehavior.TintColorProperty, (object)Colors.White);
		((ICollection<Behavior>)((BindableObject)val5).GetValue(VisualElement.BehaviorsProperty)).Add((Behavior)(object)val4);
		((Layout)val6).Children.Add((IView)(object)val5);
		((BindableObject)statusBarView).SetValue(StatusBarView.SlotRightContentProperty, (object)val6);
		((Layout)val61).Children.Add((IView)(object)statusBarView);
		((BindableObject)val60).SetValue(Grid.RowProperty, (object)1);
		val7.Name = "me";
		XamlServiceProvider val68 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = val8;
		array2[1] = val60;
		array2[2] = val61;
		array2[3] = infoRegSumbitPage;
		SimpleValueTargetProvider val69 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val62, val62, val62, val62, val62 }, (object)infoRegSumbitPage);
		object obj2 = (object)val69;
		val68.Add(typeFromHandle3, (object)val69);
		val68.Add(typeof(IReferenceProvider), obj2);
		val68.Add(typeof(IRootObjectProvider), obj2);
		object source2 = ((IMarkupExtension)val7).ProvideValue((IServiceProvider)val68);
		val8.Source = source2;
		val8.Path = "IsRefreshing";
		XamlServiceProvider val70 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val71 = new XmlNamespaceResolver();
		val71.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val71.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val71.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val71.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val71.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val71.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val71.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val70.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val71, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val72 = ((IMarkupExtension<BindingBase>)(object)val8).ProvideValue((IServiceProvider)val70);
		((BindableObject)val60).SetBinding(RefreshView.IsRefreshingProperty, val72);
		((BindableObject)val60).SetValue(View.MarginProperty, (object)new Thickness(20.0));
		((BindableObject)val59).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val14).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val14).SetValue(RadioButtonGroup.GroupNameProperty, (object)"regtypes");
		val9.Name = "me";
		XamlServiceProvider val73 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = val10;
		array3[1] = val14;
		array3[2] = val59;
		array3[3] = val60;
		array3[4] = val61;
		array3[5] = infoRegSumbitPage;
		SimpleValueTargetProvider val74 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val62, val62, val62, val62, val62, val62, val62 }, (object)infoRegSumbitPage);
		object obj3 = (object)val74;
		val73.Add(typeFromHandle5, (object)val74);
		val73.Add(typeof(IReferenceProvider), obj3);
		val73.Add(typeof(IRootObjectProvider), obj3);
		object source3 = ((IMarkupExtension)val9).ProvideValue((IServiceProvider)val73);
		val10.Source = source3;
		val10.Path = "FormData.RegType";
		XamlServiceProvider val75 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val76 = new XmlNamespaceResolver();
		val76.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val76.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val76.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val76.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val76.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val76.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val76.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val75.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val76, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val77 = ((IMarkupExtension<BindingBase>)(object)val10).ProvideValue((IServiceProvider)val75);
		((BindableObject)val14).SetBinding(RadioButtonGroup.SelectedValueProperty, val77);
		((BindableObject)val14).SetValue(StackBase.SpacingProperty, (object)15.0);
		((BindableObject)val11).SetValue(RadioButton.ValueProperty, (object)suggestion);
		((BindableObject)val11).SetValue(RadioButton.TextColorProperty, (object)Colors.ForestGreen);
		((BindableObject)val11).SetValue(RadioButton.ContentProperty, (object)"建议");
		((Layout)val14).Children.Add((IView)(object)val11);
		((BindableObject)val12).SetValue(RadioButton.ValueProperty, (object)bug);
		((BindableObject)val12).SetValue(RadioButton.TextColorProperty, (object)Colors.IndianRed);
		((BindableObject)val12).SetValue(RadioButton.ContentProperty, (object)"Bug");
		((Layout)val14).Children.Add((IView)(object)val12);
		((BindableObject)val13).SetValue(RadioButton.ValueProperty, (object)cooperate);
		((BindableObject)val13).SetValue(RadioButton.TextColorProperty, (object)Colors.CadetBlue);
		((BindableObject)val13).SetValue(RadioButton.ContentProperty, (object)"合作");
		((Layout)val14).Children.Add((IView)(object)val13);
		((Layout)val59).Children.Add((IView)(object)val14);
		((BindableObject)val56).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val56).SetValue(ScrollView.OrientationProperty, (object)(ScrollOrientation)0);
		((BindableObject)val56).SetValue(View.MarginProperty, (object)new Thickness(30.0, 0.0, 30.0, 0.0));
		((BindableObject)val55).SetValue(View.MarginProperty, (object)new Thickness(0.0, 30.0, 0.0, 30.0));
		val15.Name = "me";
		XamlServiceProvider val78 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 7];
		array4[0] = val16;
		array4[1] = val55;
		array4[2] = val56;
		array4[3] = val59;
		array4[4] = val60;
		array4[5] = val61;
		array4[6] = infoRegSumbitPage;
		SimpleValueTargetProvider val79 = new SimpleValueTargetProvider(array4, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val62, val62, val62, val62, val62, val62, val62, val62 }, (object)infoRegSumbitPage);
		object obj4 = (object)val79;
		val78.Add(typeFromHandle7, (object)val79);
		val78.Add(typeof(IReferenceProvider), obj4);
		val78.Add(typeof(IRootObjectProvider), obj4);
		object source4 = ((IMarkupExtension)val15).ProvideValue((IServiceProvider)val78);
		val16.Source = source4;
		val16.Path = "FormData";
		XamlServiceProvider val80 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val81 = new XmlNamespaceResolver();
		val81.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val81.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val81.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val81.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val81.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val81.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val81.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val80.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val81, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val82 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val80);
		((BindableObject)val55).SetBinding(BindableObject.BindingContextProperty, val82);
		((BindableObject)val20).SetValue(SfTextInputLayout.HintProperty, (object)"标题");
		((BindableObject)val20).SetValue(SfTextInputLayout.IsHintAlwaysFloatedProperty, (object)true);
		((BindableObject)val20).SetValue(SfTextInputLayout.StrokeProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val20).SetValue(SfTextInputLayout.ContainerTypeProperty, (object)(ContainerType)0);
		((BindableObject)val20).SetValue(SfTextInputLayout.OutlineCornerRadiusProperty, (object)8.0);
		((BindableObject)val20).SetValue(SfTextInputLayout.ReserveSpaceForAssistiveLabelsProperty, (object)false);
		((BindableObject)val17).SetValue(LabelStyle.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val17).SetValue(LabelStyle.FontSizeProperty, (object)18.0);
		((BindableObject)val17).SetValue(LabelStyle.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val20).SetValue(SfTextInputLayout.HintLabelStyleProperty, (object)val17);
		val18.Path = "Title";
		XamlServiceProvider val83 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val84 = new XmlNamespaceResolver();
		val84.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val84.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val84.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val84.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val84.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val84.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val84.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val83.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val84, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val85 = ((IMarkupExtension<BindingBase>)(object)val18).ProvideValue((IServiceProvider)val83);
		((BindableObject)val19).SetBinding(Entry.TextProperty, val85);
		((BindableObject)val19).SetValue(Entry.PlaceholderProperty, (object)"请填写标题");
		((BindableObject)val19).SetValue(Entry.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val19).SetValue(Entry.PlaceholderColorProperty, (object)Colors.DimGray);
		((BindableObject)val19).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val20).SetValue(SfContentView.ContentProperty, (object)val19);
		((Layout)val55).Children.Add((IView)(object)val20);
		((BindableObject)val24).SetValue(SfTextInputLayout.HintProperty, (object)"内容");
		((BindableObject)val24).SetValue(SfTextInputLayout.IsHintAlwaysFloatedProperty, (object)true);
		((BindableObject)val24).SetValue(SfTextInputLayout.StrokeProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val24).SetValue(SfTextInputLayout.ContainerTypeProperty, (object)(ContainerType)0);
		((BindableObject)val24).SetValue(SfTextInputLayout.OutlineCornerRadiusProperty, (object)8.0);
		((BindableObject)val24).SetValue(SfTextInputLayout.ReserveSpaceForAssistiveLabelsProperty, (object)true);
		((BindableObject)val24).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 0.0, 0.0));
		((BindableObject)val24).SetValue(VisualElement.HeightRequestProperty, (object)400.0);
		((BindableObject)val21).SetValue(LabelStyle.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val21).SetValue(LabelStyle.FontSizeProperty, (object)18.0);
		((BindableObject)val21).SetValue(LabelStyle.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val24).SetValue(SfTextInputLayout.HintLabelStyleProperty, (object)val21);
		val22.Path = "Message";
		XamlServiceProvider val86 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val87 = new XmlNamespaceResolver();
		val87.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val87.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val87.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val87.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val87.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val87.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val87.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val86.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val87, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val88 = ((IMarkupExtension<BindingBase>)(object)val22).ProvideValue((IServiceProvider)val86);
		((BindableObject)val23).SetBinding(Editor.TextProperty, val88);
		((BindableObject)val23).SetValue(Editor.PlaceholderProperty, (object)"请详细描述,建议上传截图");
		((BindableObject)val23).SetValue(Editor.TextColorProperty, (object)Colors.Black);
		((BindableObject)val23).SetValue(Editor.PlaceholderColorProperty, (object)Colors.DimGray);
		((BindableObject)val23).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val23).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Fill);
		((BindableObject)val24).SetValue(SfContentView.ContentProperty, (object)val23);
		((Layout)val55).Children.Add((IView)(object)val24);
		((BindableObject)val25).SetValue(Grid.RowProperty, (object)4);
		((BindableObject)val25).SetValue(Label.TextProperty, (object)"截图");
		((BindableObject)val25).SetValue(Label.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val25).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val25).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 0.0, 0.0));
		((Layout)val55).Children.Add((IView)(object)val25);
		((BindableObject)val33).SetValue(Grid.RowProperty, (object)5);
		((BindableObject)val33).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
		((BindableObject)val33).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 0.0, 0.0));
		((BindableObject)val33).SetValue(VisualElement.HeightRequestProperty, (object)80.0);
		((BindableObject)val33).SetValue(VisualElement.WidthRequestProperty, (object)80.0);
		((BindableObject)val33).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(169f / 255f, 169f / 255f, 169f / 255f, 127f / 255f)));
		((BindableObject)val33).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
		{
			CornerRadius = new CornerRadius(4.0, 4.0, 4.0, 4.0)
		});
		((BindableObject)val33).SetValue(Border.StrokeProperty, (object)new SolidColorBrush(new Color(128f / 255f, 128f / 255f, 128f / 255f, 0.2f)));
		((BindableObject)val33).SetValue(Border.StrokeThicknessProperty, (object)1.0);
		val26.Tapped += infoRegSumbitPage.handlerSelectImg;
		((View)val33).GestureRecognizers.Add((IGestureRecognizer)(object)val26);
		((BindableObject)val27).SetValue(CachedImage.SourceProperty, ((TypeConverter)new Microsoft.Maui.Controls.ImageSourceConverter()).ConvertFromInvariantString("add.png"));
		((BindableObject)val27).SetValue(VisualElement.OpacityProperty, (object)0.5);
		((BindableObject)val27).SetValue(VisualElement.WidthRequestProperty, (object)30.0);
		((BindableObject)val27).SetValue(VisualElement.HeightRequestProperty, (object)30.0);
		((BindableObject)val27).SetValue(CachedImage.AspectProperty, (object)(Aspect)2);
		((Layout)val32).Children.Add((IView)(object)val27);
		ICommunityToolkitValueConverter converter = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val28).ProvideValue((IServiceProvider)null);
		val29.Converter = (IValueConverter)(object)converter;
		val29.Path = "Img";
		XamlServiceProvider val89 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val90 = new XmlNamespaceResolver();
		val90.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val90.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val90.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val90.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val90.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val90.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val90.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val89.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val90, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val91 = ((IMarkupExtension<BindingBase>)(object)val29).ProvideValue((IServiceProvider)val89);
		((BindableObject)val31).SetBinding(VisualElement.IsVisibleProperty, val91);
		val30.Path = "Img.FullName";
		XamlServiceProvider val92 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val93 = new XmlNamespaceResolver();
		val93.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val93.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val93.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val93.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val93.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val93.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val93.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val92.Add(typeFromHandle12, (object)new XamlTypeResolver((IXmlNamespaceResolver)val93, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val94 = ((IMarkupExtension<BindingBase>)(object)val30).ProvideValue((IServiceProvider)val92);
		((BindableObject)val31).SetBinding(CachedImage.SourceProperty, val94);
		((BindableObject)val31).SetValue(CachedImage.AspectProperty, (object)(Aspect)2);
		((BindableObject)val31).SetValue(CachedImage.CacheTypeProperty, (object)(CacheType)1);
		((BindableObject)val31).SetValue(CachedImage.FadeAnimationForCachedImagesProperty, (object)true);
		((Layout)val32).Children.Add((IView)(object)val31);
		((BindableObject)val33).SetValue(Border.ContentProperty, (object)val32);
		((Layout)val55).Children.Add((IView)(object)val33);
		((BindableObject)val34).SetValue(Grid.RowProperty, (object)6);
		((BindableObject)val34).SetValue(Label.TextProperty, (object)"*建议上传截图");
		((BindableObject)val34).SetValue(Label.TextColorProperty, (object)Colors.IndianRed);
		((BindableObject)val34).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 0.0, 0.0));
		((Layout)val55).Children.Add((IView)(object)val34);
		((BindableObject)val38).SetValue(SfTextInputLayout.HintProperty, (object)"系统平台");
		((BindableObject)val38).SetValue(SfTextInputLayout.IsHintAlwaysFloatedProperty, (object)true);
		((BindableObject)val38).SetValue(SfTextInputLayout.StrokeProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val38).SetValue(SfTextInputLayout.ContainerTypeProperty, (object)(ContainerType)0);
		((BindableObject)val38).SetValue(SfTextInputLayout.OutlineCornerRadiusProperty, (object)8.0);
		((BindableObject)val38).SetValue(SfTextInputLayout.ReserveSpaceForAssistiveLabelsProperty, (object)false);
		((BindableObject)val38).SetValue(View.MarginProperty, (object)new Thickness(0.0, 20.0, 0.0, 0.0));
		((BindableObject)val35).SetValue(LabelStyle.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val35).SetValue(LabelStyle.FontSizeProperty, (object)18.0);
		((BindableObject)val35).SetValue(LabelStyle.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val38).SetValue(SfTextInputLayout.HintLabelStyleProperty, (object)val35);
		val36.Path = "Platform";
		XamlServiceProvider val95 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val96 = new XmlNamespaceResolver();
		val96.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val96.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val96.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val96.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val96.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val96.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val96.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val95.Add(typeFromHandle13, (object)new XamlTypeResolver((IXmlNamespaceResolver)val96, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val97 = ((IMarkupExtension<BindingBase>)(object)val36).ProvideValue((IServiceProvider)val95);
		((BindableObject)val37).SetBinding(Entry.TextProperty, val97);
		((BindableObject)val37).SetValue(Entry.PlaceholderProperty, (object)"Windows/Android");
		((BindableObject)val37).SetValue(Entry.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val37).SetValue(Entry.PlaceholderColorProperty, (object)Colors.DimGray);
		((BindableObject)val37).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val38).SetValue(SfContentView.ContentProperty, (object)val37);
		((Layout)val55).Children.Add((IView)(object)val38);
		((BindableObject)val42).SetValue(SfTextInputLayout.HintProperty, (object)"系统版本");
		((BindableObject)val42).SetValue(SfTextInputLayout.IsHintAlwaysFloatedProperty, (object)true);
		((BindableObject)val42).SetValue(SfTextInputLayout.StrokeProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val42).SetValue(SfTextInputLayout.ContainerTypeProperty, (object)(ContainerType)0);
		((BindableObject)val42).SetValue(SfTextInputLayout.OutlineCornerRadiusProperty, (object)8.0);
		((BindableObject)val42).SetValue(SfTextInputLayout.ReserveSpaceForAssistiveLabelsProperty, (object)false);
		((BindableObject)val42).SetValue(View.MarginProperty, (object)new Thickness(0.0, 20.0, 0.0, 0.0));
		((BindableObject)val39).SetValue(LabelStyle.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val39).SetValue(LabelStyle.FontSizeProperty, (object)18.0);
		((BindableObject)val39).SetValue(LabelStyle.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val42).SetValue(SfTextInputLayout.HintLabelStyleProperty, (object)val39);
		val40.Path = "PlatformVersion";
		XamlServiceProvider val98 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val99 = new XmlNamespaceResolver();
		val99.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val99.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val99.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val99.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val99.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val99.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val99.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val98.Add(typeFromHandle14, (object)new XamlTypeResolver((IXmlNamespaceResolver)val99, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val100 = ((IMarkupExtension<BindingBase>)(object)val40).ProvideValue((IServiceProvider)val98);
		((BindableObject)val41).SetBinding(Entry.TextProperty, val100);
		((BindableObject)val41).SetValue(Entry.PlaceholderProperty, (object)"");
		((BindableObject)val41).SetValue(Entry.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val41).SetValue(Entry.PlaceholderColorProperty, (object)Colors.DimGray);
		((BindableObject)val41).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val42).SetValue(SfContentView.ContentProperty, (object)val41);
		((Layout)val55).Children.Add((IView)(object)val42);
		((BindableObject)val46).SetValue(SfTextInputLayout.HintProperty, (object)"设备类型");
		((BindableObject)val46).SetValue(SfTextInputLayout.IsHintAlwaysFloatedProperty, (object)true);
		((BindableObject)val46).SetValue(SfTextInputLayout.StrokeProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val46).SetValue(SfTextInputLayout.ContainerTypeProperty, (object)(ContainerType)0);
		((BindableObject)val46).SetValue(SfTextInputLayout.OutlineCornerRadiusProperty, (object)8.0);
		((BindableObject)val46).SetValue(SfTextInputLayout.ReserveSpaceForAssistiveLabelsProperty, (object)false);
		((BindableObject)val46).SetValue(View.MarginProperty, (object)new Thickness(0.0, 20.0, 0.0, 0.0));
		((BindableObject)val43).SetValue(LabelStyle.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val43).SetValue(LabelStyle.FontSizeProperty, (object)18.0);
		((BindableObject)val43).SetValue(LabelStyle.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val46).SetValue(SfTextInputLayout.HintLabelStyleProperty, (object)val43);
		val44.Path = "Idiom";
		XamlServiceProvider val101 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val102 = new XmlNamespaceResolver();
		val102.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val102.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val102.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val102.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val102.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val102.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val102.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val101.Add(typeFromHandle15, (object)new XamlTypeResolver((IXmlNamespaceResolver)val102, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val103 = ((IMarkupExtension<BindingBase>)(object)val44).ProvideValue((IServiceProvider)val101);
		((BindableObject)val45).SetBinding(Entry.TextProperty, val103);
		((BindableObject)val45).SetValue(Entry.PlaceholderProperty, (object)"桌面/平板/手机");
		((BindableObject)val45).SetValue(Entry.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val45).SetValue(Entry.PlaceholderColorProperty, (object)Colors.DimGray);
		((BindableObject)val45).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val46).SetValue(SfContentView.ContentProperty, (object)val45);
		((Layout)val55).Children.Add((IView)(object)val46);
		((BindableObject)val50).SetValue(SfTextInputLayout.HintProperty, (object)"型号");
		((BindableObject)val50).SetValue(SfTextInputLayout.IsHintAlwaysFloatedProperty, (object)true);
		((BindableObject)val50).SetValue(SfTextInputLayout.StrokeProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val50).SetValue(SfTextInputLayout.ContainerTypeProperty, (object)(ContainerType)0);
		((BindableObject)val50).SetValue(SfTextInputLayout.OutlineCornerRadiusProperty, (object)8.0);
		((BindableObject)val50).SetValue(SfTextInputLayout.ReserveSpaceForAssistiveLabelsProperty, (object)false);
		((BindableObject)val50).SetValue(View.MarginProperty, (object)new Thickness(0.0, 20.0, 0.0, 0.0));
		((BindableObject)val47).SetValue(LabelStyle.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val47).SetValue(LabelStyle.FontSizeProperty, (object)18.0);
		((BindableObject)val47).SetValue(LabelStyle.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val50).SetValue(SfTextInputLayout.HintLabelStyleProperty, (object)val47);
		val48.Path = "Model";
		XamlServiceProvider val104 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val105 = new XmlNamespaceResolver();
		val105.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val105.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val105.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val105.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val105.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val105.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val105.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val104.Add(typeFromHandle16, (object)new XamlTypeResolver((IXmlNamespaceResolver)val105, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val106 = ((IMarkupExtension<BindingBase>)(object)val48).ProvideValue((IServiceProvider)val104);
		((BindableObject)val49).SetBinding(Entry.TextProperty, val106);
		((BindableObject)val49).SetValue(Entry.PlaceholderProperty, (object)"");
		((BindableObject)val49).SetValue(Entry.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val49).SetValue(Entry.PlaceholderColorProperty, (object)Colors.DimGray);
		((BindableObject)val49).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val50).SetValue(SfContentView.ContentProperty, (object)val49);
		((Layout)val55).Children.Add((IView)(object)val50);
		((BindableObject)val54).SetValue(SfTextInputLayout.HintProperty, (object)"应用版本");
		((BindableObject)val54).SetValue(SfTextInputLayout.IsHintAlwaysFloatedProperty, (object)true);
		((BindableObject)val54).SetValue(SfTextInputLayout.StrokeProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val54).SetValue(SfTextInputLayout.ContainerTypeProperty, (object)(ContainerType)0);
		((BindableObject)val54).SetValue(SfTextInputLayout.OutlineCornerRadiusProperty, (object)8.0);
		((BindableObject)val54).SetValue(SfTextInputLayout.ReserveSpaceForAssistiveLabelsProperty, (object)false);
		((BindableObject)val54).SetValue(View.MarginProperty, (object)new Thickness(0.0, 20.0, 0.0, 0.0));
		((BindableObject)val51).SetValue(LabelStyle.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val51).SetValue(LabelStyle.FontSizeProperty, (object)18.0);
		((BindableObject)val51).SetValue(LabelStyle.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val54).SetValue(SfTextInputLayout.HintLabelStyleProperty, (object)val51);
		val52.Path = "AppVersion";
		XamlServiceProvider val107 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val108 = new XmlNamespaceResolver();
		val108.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val108.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val108.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val108.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val108.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val108.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val108.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val107.Add(typeFromHandle17, (object)new XamlTypeResolver((IXmlNamespaceResolver)val108, typeof(InfoRegSumbitPage).Assembly));
		BindingBase val109 = ((IMarkupExtension<BindingBase>)(object)val52).ProvideValue((IServiceProvider)val107);
		((BindableObject)val53).SetBinding(Entry.TextProperty, val109);
		((BindableObject)val53).SetValue(Entry.PlaceholderProperty, (object)"");
		((BindableObject)val53).SetValue(Entry.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val53).SetValue(Entry.PlaceholderColorProperty, (object)Colors.DimGray);
		((BindableObject)val53).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val54).SetValue(SfContentView.ContentProperty, (object)val53);
		((Layout)val55).Children.Add((IView)(object)val54);
		val56.Content = (View)(object)val55;
		((Layout)val59).Children.Add((IView)(object)val56);
		((BindableObject)val58).SetValue(Grid.RowProperty, (object)2);
		((BindableObject)val58).SetValue(Button.TextProperty, (object)"提交");
		((BindableObject)val58).SetValue(Button.TextColorProperty, (object)Colors.WhiteSmoke);
		((BindableObject)val58).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Fill);
		((BindableObject)val58).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)val58).SetValue(View.MarginProperty, (object)new Thickness(0.0, 30.0, 0.0, 30.0));
		((BindableObject)val58).SetValue(Button.PaddingProperty, (object)new Thickness(10.0));
		((BindableObject)val58).SetValue(Button.BorderColorProperty, (object)Colors.Transparent);
		val57.Tapped += infoRegSumbitPage.handlerSumitInfoReg;
		((View)val58).GestureRecognizers.Add((IGestureRecognizer)(object)val57);
		((Layout)val59).Children.Add((IView)(object)val58);
		((BindableObject)val60).SetValue(ContentView.ContentProperty, (object)val59);
		((Layout)val61).Children.Add((IView)(object)val60);
		((BindableObject)navigationBarView).SetValue(Grid.RowProperty, (object)2);
		((Layout)val61).Children.Add((IView)(object)navigationBarView);
		((BindableObject)infoRegSumbitPage).SetValue(ContentPage.ContentProperty, (object)val61);
	}
}
