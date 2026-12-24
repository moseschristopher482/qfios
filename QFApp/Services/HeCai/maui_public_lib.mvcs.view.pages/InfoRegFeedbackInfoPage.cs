using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using CommunityToolkit.Maui.Alerts;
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
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.service;
using QFApp.Services.HeCai.mvcs.view.componts;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.view.pages;

[XamlFilePath("mvcs\\view\\pages\\InfoRegFeedbackInfoPage.xaml")]
public class InfoRegFeedbackInfoPage : ContentPage, IQueryAttributable
{
	public static readonly BindableProperty IsRefreshingProperty = BindableProperty.Create("IsRefreshing", typeof(bool), typeof(InfoRegSumbitPage), (object)false, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage me;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? _reloadCommand;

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

	public AppInfoRegRecordService.FeedbackInfoItem Data { get; } = new AppInfoRegRecordService.FeedbackInfoItem();

	private AppInfoRegRecordService.GetFeedbackInfoForm formData { get; } = new AppInfoRegRecordService.GetFeedbackInfoForm();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand reloadCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = _reloadCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)reload);
				RelayCommand val2 = val;
				_reloadCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public InfoRegFeedbackInfoPage()
	{
		InitializeComponent();
	}

	private void reload()
	{
		IsRefreshing = true;
		Task.Run(async () =>
		{
			Body<AppInfoRegRecordService.FeedbackInfoItem> result = await SingleServiceInstance<AppInfoRegRecordService>.Instance.GetYourRecordInfoResult(formData);
			if (result != null && result.code == 0)
			{
				MainThreadStaticClass.InvokeOnMainThread(() =>
				{
					Data.CopyOther(result.result);
				});
			}
			else
			{
				MainThreadStaticClass.InvokeOnMainThread(() =>
				{
					((IAlert)Toast.Make("提交失败", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
				});
			}
			MainThreadStaticClass.InvokeOnMainThread(() =>
			{
				IsRefreshing = false;
			});
		});
	}

	public void ApplyQueryAttributes(IDictionary<string, object> query)
	{
		if (query.ContainsKey("uuid"))
		{
			formData.Uuid = query["uuid"].ToString();
		}
		query.Clear();
		reload();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	private void InitializeComponent()
	{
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
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Expected Obj, but got Unknown
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Expected Obj, but got Unknown
		//IL_0289: Unknown result type (might be due to invalid IL or missing references)
		//IL_0293: Expected Obj, but got Unknown
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Expected Obj, but got Unknown
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cb: Expected Obj, but got Unknown
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected Obj, but got Unknown
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected Obj, but got Unknown
		//IL_031d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0327: Expected Obj, but got Unknown
		//IL_0322: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Expected Obj, but got Unknown
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03df: Expected Obj, but got Unknown
		//IL_03e4: Expected Obj, but got Unknown
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_040d: Expected Obj, but got Unknown
		//IL_0423: Unknown result type (might be due to invalid IL or missing references)
		//IL_0428: Unknown result type (might be due to invalid IL or missing references)
		//IL_0433: Unknown result type (might be due to invalid IL or missing references)
		//IL_0438: Unknown result type (might be due to invalid IL or missing references)
		//IL_0448: Unknown result type (might be due to invalid IL or missing references)
		//IL_0458: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0478: Unknown result type (might be due to invalid IL or missing references)
		//IL_0488: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04bc: Expected Obj, but got Unknown
		//IL_04b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c1: Expected Obj, but got Unknown
		//IL_04c6: Expected Obj, but got Unknown
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_052a: Expected Obj, but got Unknown
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0537: Expected Obj, but got Unknown
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_053e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Expected Obj, but got Unknown
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_054e: Expected Obj, but got Unknown
		//IL_059d: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Expected Obj, but got Unknown
		//IL_0644: Expected Obj, but got Unknown
		//IL_0644: Unknown result type (might be due to invalid IL or missing references)
		//IL_0656: Unknown result type (might be due to invalid IL or missing references)
		//IL_066d: Expected Obj, but got Unknown
		//IL_0686: Unknown result type (might be due to invalid IL or missing references)
		//IL_068b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0696: Unknown result type (might be due to invalid IL or missing references)
		//IL_069b: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06db: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Expected Obj, but got Unknown
		//IL_071a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0724: Expected Obj, but got Unknown
		//IL_0729: Expected Obj, but got Unknown
		//IL_07d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_080c: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0870: Expected Obj, but got Unknown
		//IL_086b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0875: Expected Obj, but got Unknown
		//IL_087a: Expected Obj, but got Unknown
		//IL_08a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Expected Obj, but got Unknown
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0980: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0990: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_09f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a14: Expected Obj, but got Unknown
		//IL_0a0f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a19: Expected Obj, but got Unknown
		//IL_0a1e: Expected Obj, but got Unknown
		//IL_0a49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a53: Expected Obj, but got Unknown
		//IL_0ad6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0adb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ae6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aeb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6f: Expected Obj, but got Unknown
		//IL_0b6a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b74: Expected Obj, but got Unknown
		//IL_0b79: Expected Obj, but got Unknown
		//IL_0bec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c16: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c25: Expected Obj, but got Unknown
		//IL_0c8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ced: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cfd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d41: Expected Obj, but got Unknown
		//IL_0d3c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d46: Expected Obj, but got Unknown
		//IL_0d4b: Expected Obj, but got Unknown
		//IL_0e3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e54: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e74: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e84: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e94: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eb4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed8: Expected Obj, but got Unknown
		//IL_0ed3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edd: Expected Obj, but got Unknown
		//IL_0ee2: Expected Obj, but got Unknown
		//IL_0f0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f17: Expected Obj, but got Unknown
		//IL_0fc9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fce: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fde: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ffe: Unknown result type (might be due to invalid IL or missing references)
		//IL_100e: Unknown result type (might be due to invalid IL or missing references)
		//IL_101e: Unknown result type (might be due to invalid IL or missing references)
		//IL_102e: Unknown result type (might be due to invalid IL or missing references)
		//IL_103e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1062: Expected Obj, but got Unknown
		//IL_105d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1067: Expected Obj, but got Unknown
		//IL_106c: Expected Obj, but got Unknown
		//IL_1097: Unknown result type (might be due to invalid IL or missing references)
		//IL_10a1: Expected Obj, but got Unknown
		//IL_1124: Unknown result type (might be due to invalid IL or missing references)
		//IL_1129: Unknown result type (might be due to invalid IL or missing references)
		//IL_1134: Unknown result type (might be due to invalid IL or missing references)
		//IL_1139: Unknown result type (might be due to invalid IL or missing references)
		//IL_1149: Unknown result type (might be due to invalid IL or missing references)
		//IL_1159: Unknown result type (might be due to invalid IL or missing references)
		//IL_1169: Unknown result type (might be due to invalid IL or missing references)
		//IL_1179: Unknown result type (might be due to invalid IL or missing references)
		//IL_1189: Unknown result type (might be due to invalid IL or missing references)
		//IL_1199: Unknown result type (might be due to invalid IL or missing references)
		//IL_11bd: Expected Obj, but got Unknown
		//IL_11b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c2: Expected Obj, but got Unknown
		//IL_11c7: Expected Obj, but got Unknown
		//IL_123a: Unknown result type (might be due to invalid IL or missing references)
		//IL_123f: Unknown result type (might be due to invalid IL or missing references)
		//IL_1264: Unknown result type (might be due to invalid IL or missing references)
		//IL_1273: Expected Obj, but got Unknown
		//IL_12d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_12f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_12fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_1306: Unknown result type (might be due to invalid IL or missing references)
		//IL_130b: Unknown result type (might be due to invalid IL or missing references)
		//IL_131b: Unknown result type (might be due to invalid IL or missing references)
		//IL_132b: Unknown result type (might be due to invalid IL or missing references)
		//IL_133b: Unknown result type (might be due to invalid IL or missing references)
		//IL_134b: Unknown result type (might be due to invalid IL or missing references)
		//IL_135b: Unknown result type (might be due to invalid IL or missing references)
		//IL_136b: Unknown result type (might be due to invalid IL or missing references)
		//IL_138f: Expected Obj, but got Unknown
		//IL_138a: Unknown result type (might be due to invalid IL or missing references)
		//IL_1394: Expected Obj, but got Unknown
		//IL_1399: Expected Obj, but got Unknown
		StatusBarView statusBarView = new StatusBarView();
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		ReferenceExtension val3 = new ReferenceExtension();
		BindingExtension val4 = new BindingExtension();
		Label val5 = new Label();
		BindingExtension val6 = new BindingExtension();
		Label val7 = new Label();
		VerticalStackLayout val8 = new VerticalStackLayout();
		Label val9 = new Label();
		BindingExtension val10 = new BindingExtension();
		Label val11 = new Label();
		VerticalStackLayout val12 = new VerticalStackLayout();
		IsNotNullConverter val13 = new IsNotNullConverter();
		BindingExtension val14 = new BindingExtension();
		Label val15 = new Label();
		BindingExtension val16 = new BindingExtension();
		CachedImage val17 = new CachedImage();
		Border val18 = new Border();
		VerticalStackLayout val19 = new VerticalStackLayout();
		Label val20 = new Label();
		BindingExtension val21 = new BindingExtension();
		Label val22 = new Label();
		VerticalStackLayout val23 = new VerticalStackLayout();
		Label val24 = new Label();
		BindingExtension val25 = new BindingExtension();
		Label val26 = new Label();
		VerticalStackLayout val27 = new VerticalStackLayout();
		IsNotNullConverter val28 = new IsNotNullConverter();
		BindingExtension val29 = new BindingExtension();
		Label val30 = new Label();
		BindingExtension val31 = new BindingExtension();
		CachedImage val32 = new CachedImage();
		Border val33 = new Border();
		VerticalStackLayout val34 = new VerticalStackLayout();
		VerticalStackLayout val35 = new VerticalStackLayout();
		ScrollView val36 = new ScrollView();
		Grid val37 = new Grid();
		RefreshView val38 = new RefreshView();
		NavigationBarView navigationBarView = new NavigationBarView();
		Grid val39 = new Grid();
		InfoRegFeedbackInfoPage infoRegFeedbackInfoPage;
		NameScope val40 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(infoRegFeedbackInfoPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)infoRegFeedbackInfoPage, (INameScope)(object)val40);
		((INameScope)val40).RegisterName("me", (object)infoRegFeedbackInfoPage);
		if (((Element)infoRegFeedbackInfoPage).StyleId == null)
		{
			((Element)infoRegFeedbackInfoPage).StyleId = "me";
		}
		((Element)val39).transientNamescope = (INameScope)(object)val40;
		((Element)statusBarView).transientNamescope = (INameScope)(object)val40;
		((Element)val38).transientNamescope = (INameScope)(object)val40;
		((Element)val37).transientNamescope = (INameScope)(object)val40;
		((Element)val36).transientNamescope = (INameScope)(object)val40;
		((Element)val35).transientNamescope = (INameScope)(object)val40;
		((Element)val8).transientNamescope = (INameScope)(object)val40;
		((Element)val5).transientNamescope = (INameScope)(object)val40;
		((Element)val7).transientNamescope = (INameScope)(object)val40;
		((Element)val12).transientNamescope = (INameScope)(object)val40;
		((Element)val9).transientNamescope = (INameScope)(object)val40;
		((Element)val11).transientNamescope = (INameScope)(object)val40;
		((Element)val19).transientNamescope = (INameScope)(object)val40;
		((Element)val15).transientNamescope = (INameScope)(object)val40;
		((Element)val18).transientNamescope = (INameScope)(object)val40;
		((Element)val17).transientNamescope = (INameScope)(object)val40;
		((Element)val23).transientNamescope = (INameScope)(object)val40;
		((Element)val20).transientNamescope = (INameScope)(object)val40;
		((Element)val22).transientNamescope = (INameScope)(object)val40;
		((Element)val27).transientNamescope = (INameScope)(object)val40;
		((Element)val24).transientNamescope = (INameScope)(object)val40;
		((Element)val26).transientNamescope = (INameScope)(object)val40;
		((Element)val34).transientNamescope = (INameScope)(object)val40;
		((Element)val30).transientNamescope = (INameScope)(object)val40;
		((Element)val33).transientNamescope = (INameScope)(object)val40;
		((Element)val32).transientNamescope = (INameScope)(object)val40;
		((Element)navigationBarView).transientNamescope = (INameScope)(object)val40;
		me = (ContentPage)(object)infoRegFeedbackInfoPage;
		((BindableObject)infoRegFeedbackInfoPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)infoRegFeedbackInfoPage).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)infoRegFeedbackInfoPage).SetValue(Page.TitleProperty, (object)"官方反馈");
		((BindableObject)val39).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val39).SetValue(VisualElement.BackgroundProperty, (object)Brush.WhiteSmoke);
		((BindableObject)statusBarView).SetValue(StatusBarView.TitleProperty, (object)"官方反馈");
		((BindableObject)statusBarView).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)statusBarView).SetValue(StatusBarView.BackArrowColorProperty, (object)Colors.White);
		((BindableObject)statusBarView).SetValue(StatusBarView.TextColorProperty, (object)Colors.White);
		((Layout)val39).Children.Add((IView)(object)statusBarView);
		((BindableObject)val38).SetValue(Grid.RowProperty, (object)1);
		val.Name = "me";
		XamlServiceProvider val41 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 4];
		array[0] = val2;
		array[1] = val38;
		array[2] = val39;
		array[3] = infoRegFeedbackInfoPage;
		SimpleValueTargetProvider val42 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val40, val40, val40, val40, val40 }, (object)infoRegFeedbackInfoPage);
		object obj = (object)val42;
		val41.Add(typeFromHandle, (object)val42);
		val41.Add(typeof(IReferenceProvider), obj);
		val41.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val41);
		val2.Source = source;
		val2.Path = "IsRefreshing";
		XamlServiceProvider val43 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val44 = new XmlNamespaceResolver();
		val44.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val44.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val44.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val44.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val44.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val44.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val44.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val43.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val44, typeof(InfoRegFeedbackInfoPage).Assembly));
		BindingBase val45 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val43);
		((BindableObject)val38).SetBinding(RefreshView.IsRefreshingProperty, val45);
		((BindableObject)val38).SetValue(View.MarginProperty, (object)new Thickness(20.0, 10.0, 20.0, 10.0));
		((BindableObject)val37).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val36).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val36).SetValue(ScrollView.OrientationProperty, (object)(ScrollOrientation)0);
		((BindableObject)val35).SetValue(View.MarginProperty, (object)new Thickness(0.0, 30.0, 0.0, 30.0));
		val3.Name = "me";
		XamlServiceProvider val46 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 7];
		array2[0] = val4;
		array2[1] = val35;
		array2[2] = val36;
		array2[3] = val37;
		array2[4] = val38;
		array2[5] = val39;
		array2[6] = infoRegFeedbackInfoPage;
		SimpleValueTargetProvider val47 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[8] { val40, val40, val40, val40, val40, val40, val40, val40 }, (object)infoRegFeedbackInfoPage);
		object obj2 = (object)val47;
		val46.Add(typeFromHandle3, (object)val47);
		val46.Add(typeof(IReferenceProvider), obj2);
		val46.Add(typeof(IRootObjectProvider), obj2);
		object source2 = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val46);
		val4.Source = source2;
		val4.Path = "Data";
		XamlServiceProvider val48 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val49 = new XmlNamespaceResolver();
		val49.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val49.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val49.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val49.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val49.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val49.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val49.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val48.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val49, typeof(InfoRegFeedbackInfoPage).Assembly));
		BindingBase val50 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val48);
		((BindableObject)val35).SetBinding(BindableObject.BindingContextProperty, val50);
		((BindableObject)val35).SetValue(StackBase.SpacingProperty, (object)10.0);
		((BindableObject)val8).SetValue(StackBase.SpacingProperty, (object)4.0);
		((BindableObject)val5).SetValue(Label.TextProperty, (object)"标题");
		((BindableObject)val5).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((BindableObject)val5).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val5).SetValue(Label.FontSizeProperty, (object)16.0);
		((Layout)val8).Children.Add((IView)(object)val5);
		val6.Path = "Title";
		XamlServiceProvider val51 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val52 = new XmlNamespaceResolver();
		val52.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val52.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val52.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val52.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val52.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val52.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val52.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val51.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val52, typeof(InfoRegFeedbackInfoPage).Assembly));
		BindingBase val53 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val51);
		((BindableObject)val7).SetBinding(Label.TextProperty, val53);
		((BindableObject)val7).SetValue(Label.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val7).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val7).SetValue(Label.FontSizeProperty, (object)14.0);
		((Layout)val8).Children.Add((IView)(object)val7);
		((Layout)val35).Children.Add((IView)(object)val8);
		((BindableObject)val12).SetValue(StackBase.SpacingProperty, (object)4.0);
		((BindableObject)val9).SetValue(Label.TextProperty, (object)"信息");
		((BindableObject)val9).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((BindableObject)val9).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val9).SetValue(Label.FontSizeProperty, (object)16.0);
		((Layout)val12).Children.Add((IView)(object)val9);
		val10.Path = "Message";
		XamlServiceProvider val54 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val55 = new XmlNamespaceResolver();
		val55.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val55.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val55.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val55.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val55.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val55.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val55.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val54.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val55, typeof(InfoRegFeedbackInfoPage).Assembly));
		BindingBase val56 = ((IMarkupExtension<BindingBase>)(object)val10).ProvideValue((IServiceProvider)val54);
		((BindableObject)val11).SetBinding(Label.TextProperty, val56);
		((BindableObject)val11).SetValue(Label.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val11).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val11).SetValue(Label.FontSizeProperty, (object)14.0);
		((Layout)val12).Children.Add((IView)(object)val11);
		((Layout)val35).Children.Add((IView)(object)val12);
		((BindableObject)val19).SetValue(StackBase.SpacingProperty, (object)4.0);
		ICommunityToolkitValueConverter converter = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val13).ProvideValue((IServiceProvider)null);
		val14.Converter = (IValueConverter)(object)converter;
		val14.Path = "Img";
		XamlServiceProvider val57 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val58 = new XmlNamespaceResolver();
		val58.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val58.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val58.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val58.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val58.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val58.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val58.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val57.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val58, typeof(InfoRegFeedbackInfoPage).Assembly));
		BindingBase val59 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val57);
		((BindableObject)val19).SetBinding(VisualElement.IsVisibleProperty, val59);
		((BindableObject)val15).SetValue(Label.TextProperty, (object)"截图");
		((BindableObject)val15).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((BindableObject)val15).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val15).SetValue(Label.FontSizeProperty, (object)16.0);
		((Layout)val19).Children.Add((IView)(object)val15);
		((BindableObject)val18).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
		{
			CornerRadius = new CornerRadius(4.0, 4.0, 4.0, 4.0)
		});
		((BindableObject)val18).SetValue(Border.StrokeThicknessProperty, (object)0.0);
		((BindableObject)val18).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
		((BindableObject)val18).SetValue(VisualElement.WidthRequestProperty, (object)200.0);
		((BindableObject)val18).SetValue(VisualElement.HeightRequestProperty, (object)200.0);
		((BindableObject)val18).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
		val16.Path = "Img";
		XamlServiceProvider val60 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val61 = new XmlNamespaceResolver();
		val61.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val61.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val61.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val61.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val61.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val61.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val61.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val60.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val61, typeof(InfoRegFeedbackInfoPage).Assembly));
		BindingBase val62 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val60);
		((BindableObject)val17).SetBinding(CachedImage.SourceProperty, val62);
		((BindableObject)val17).SetValue(CachedImage.AspectProperty, (object)(Aspect)0);
		((BindableObject)val17).SetValue(CachedImage.CacheTypeProperty, (object)(CacheType)1);
		((BindableObject)val17).SetValue(CachedImage.FadeAnimationForCachedImagesProperty, (object)true);
		((BindableObject)val18).SetValue(Border.ContentProperty, (object)val17);
		((Layout)val19).Children.Add((IView)(object)val18);
		((Layout)val35).Children.Add((IView)(object)val19);
		((BindableObject)val23).SetValue(StackBase.SpacingProperty, (object)4.0);
		((BindableObject)val20).SetValue(Label.TextProperty, (object)"反馈状态");
		((BindableObject)val20).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((BindableObject)val20).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val20).SetValue(Label.FontSizeProperty, (object)16.0);
		((Layout)val23).Children.Add((IView)(object)val20);
		val21.Path = "FormatFeedbackStatus";
		XamlServiceProvider val63 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val64 = new XmlNamespaceResolver();
		val64.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val64.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val64.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val64.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val64.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val64.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val64.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val63.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val64, typeof(InfoRegFeedbackInfoPage).Assembly));
		BindingBase val65 = ((IMarkupExtension<BindingBase>)(object)val21).ProvideValue((IServiceProvider)val63);
		((BindableObject)val22).SetBinding(Label.TextProperty, val65);
		((BindableObject)val22).SetValue(Label.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val22).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val22).SetValue(Label.FontSizeProperty, (object)14.0);
		((Layout)val23).Children.Add((IView)(object)val22);
		((Layout)val35).Children.Add((IView)(object)val23);
		((BindableObject)val24).SetValue(Label.TextProperty, (object)"反馈信息");
		((BindableObject)val24).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((BindableObject)val24).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val24).SetValue(Label.FontSizeProperty, (object)16.0);
		((Layout)val27).Children.Add((IView)(object)val24);
		val25.Path = "FeedbackMessage";
		XamlServiceProvider val66 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val67 = new XmlNamespaceResolver();
		val67.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val67.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val67.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val67.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val67.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val67.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val67.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val66.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val67, typeof(InfoRegFeedbackInfoPage).Assembly));
		BindingBase val68 = ((IMarkupExtension<BindingBase>)(object)val25).ProvideValue((IServiceProvider)val66);
		((BindableObject)val26).SetBinding(Label.TextProperty, val68);
		((BindableObject)val26).SetValue(Label.TextColorProperty, (object)new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f));
		((BindableObject)val26).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val26).SetValue(Label.FontSizeProperty, (object)14.0);
		((Layout)val27).Children.Add((IView)(object)val26);
		((Layout)val35).Children.Add((IView)(object)val27);
		((BindableObject)val34).SetValue(StackBase.SpacingProperty, (object)4.0);
		ICommunityToolkitValueConverter converter2 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val28).ProvideValue((IServiceProvider)null);
		val29.Converter = (IValueConverter)(object)converter2;
		val29.Path = "FeedbackImg";
		XamlServiceProvider val69 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val70 = new XmlNamespaceResolver();
		val70.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val70.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val70.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val70.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val70.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val70.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val70.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val69.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val70, typeof(InfoRegFeedbackInfoPage).Assembly));
		BindingBase val71 = ((IMarkupExtension<BindingBase>)(object)val29).ProvideValue((IServiceProvider)val69);
		((BindableObject)val34).SetBinding(VisualElement.IsVisibleProperty, val71);
		((BindableObject)val30).SetValue(Label.TextProperty, (object)"反馈截图");
		((BindableObject)val30).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((BindableObject)val30).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val30).SetValue(Label.FontSizeProperty, (object)16.0);
		((Layout)val34).Children.Add((IView)(object)val30);
		((BindableObject)val33).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
		{
			CornerRadius = new CornerRadius(4.0, 4.0, 4.0, 4.0)
		});
		((BindableObject)val33).SetValue(Border.StrokeThicknessProperty, (object)0.0);
		((BindableObject)val33).SetValue(VisualElement.BackgroundProperty, (object)Brush.White);
		((BindableObject)val33).SetValue(VisualElement.WidthRequestProperty, (object)200.0);
		((BindableObject)val33).SetValue(VisualElement.HeightRequestProperty, (object)200.0);
		((BindableObject)val33).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
		val31.Path = "FeedbackImg";
		XamlServiceProvider val72 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val73 = new XmlNamespaceResolver();
		val73.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val73.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val73.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts");
		val73.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val73.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val73.Add("inputLayout", "clr-namespace:Syncfusion.Maui.Toolkit.TextInputLayout;assembly=Syncfusion.Maui.Toolkit");
		val73.Add("ffimageloading", "clr-namespace:FFImageLoading.Maui;assembly=FFImageLoading.Maui");
		val72.Add(typeFromHandle12, (object)new XamlTypeResolver((IXmlNamespaceResolver)val73, typeof(InfoRegFeedbackInfoPage).Assembly));
		BindingBase val74 = ((IMarkupExtension<BindingBase>)(object)val31).ProvideValue((IServiceProvider)val72);
		((BindableObject)val32).SetBinding(CachedImage.SourceProperty, val74);
		((BindableObject)val32).SetValue(CachedImage.AspectProperty, (object)(Aspect)0);
		((BindableObject)val32).SetValue(CachedImage.CacheTypeProperty, (object)(CacheType)1);
		((BindableObject)val32).SetValue(CachedImage.FadeAnimationForCachedImagesProperty, (object)true);
		((BindableObject)val33).SetValue(Border.ContentProperty, (object)val32);
		((Layout)val34).Children.Add((IView)(object)val33);
		((Layout)val35).Children.Add((IView)(object)val34);
		val36.Content = (View)(object)val35;
		((Layout)val37).Children.Add((IView)(object)val36);
		((BindableObject)val38).SetValue(ContentView.ContentProperty, (object)val37);
		((Layout)val39).Children.Add((IView)(object)val38);
		((BindableObject)navigationBarView).SetValue(Grid.RowProperty, (object)2);
		((Layout)val39).Children.Add((IView)(object)navigationBarView);
		((BindableObject)infoRegFeedbackInfoPage).SetValue(ContentPage.ContentProperty, (object)val39);
	}
}
