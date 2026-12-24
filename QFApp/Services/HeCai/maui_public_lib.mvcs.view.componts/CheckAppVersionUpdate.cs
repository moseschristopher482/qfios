using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Converters;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Syncfusion.Maui.Toolkit;
using Syncfusion.Maui.Toolkit.Buttons;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.service;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.view.componts;

[XamlFilePath("mvcs\\view\\componts\\CheckAppVersionUpdate.xaml")]
public class CheckAppVersionUpdate : ContentView
{
	public static readonly BindableProperty CurrentVersionProperty = BindableProperty.Create("CurrentVersion", typeof(string), typeof(CheckAppVersionUpdate), (object)"", (BindingMode)1);

	public static readonly BindableProperty UpgradeProgressProperty = BindableProperty.Create("UpgradeProgress", typeof(double), typeof(CheckAppVersionUpdate), (object)0.0, (BindingMode)1);

	public static readonly BindableProperty UpgradeDowingProperty = BindableProperty.Create("UpgradeDowing", typeof(bool), typeof(CheckAppVersionUpdate), (object)false, (BindingMode)1);

	public static readonly BindableProperty AppTypeProperty = BindableProperty.Create("AppType", typeof(AppTypeEnum), typeof(CheckAppVersionUpdate), (object)AppTypeEnum.TiaoMa, (BindingMode)1);

	public static readonly BindableProperty LoadingProperty = BindableProperty.Create("Loading", typeof(bool), typeof(CheckAppVersionUpdate), (object)false, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? startUpdateAppCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? checkUpdateCommand;

	public UpgradeServiceBase.UpgradeServiceResult UpgradeResult { get; } = new UpgradeServiceBase.UpgradeServiceResult();

	public bool Loading
	{
		get
		{
			return (bool)GetValue(LoadingProperty);
		}
		set
		{
			SetValue(LoadingProperty, (object)value);
		}
	}

	public bool UpgradeDowing
	{
		get
		{
			return (bool)GetValue(UpgradeDowingProperty);
		}
		set
		{
			SetValue(UpgradeDowingProperty, (object)value);
		}
	}

	public AppTypeEnum AppType
	{
		get
		{
			return (AppTypeEnum)GetValue(AppTypeProperty);
		}
		set
		{
			SetValue(AppTypeProperty, (object)value);
		}
	}

	public double UpgradeProgress
	{
		get
		{
			return (double)GetValue(UpgradeProgressProperty);
		}
		set
		{
			SetValue(UpgradeProgressProperty, (object)value);
		}
	}

	public string CurrentVersion
	{
		get
		{
			return (string)GetValue(CurrentVersionProperty);
		}
		set
		{
			SetValue(CurrentVersionProperty, (object)value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand StartUpdateAppCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = startUpdateAppCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)StartUpdateApp);
				RelayCommand val2 = val;
				startUpdateAppCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand CheckUpdateCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = checkUpdateCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)CheckUpdate);
				RelayCommand val2 = val;
				checkUpdateCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public CheckAppVersionUpdate()
	{
		InitializeComponent();
	}

	private void me_Loaded(object sender, EventArgs e)
	{
		QFApp.Services.HeCai.utils.Version version = QFApp.Services.HeCai.utils.Version.GetVersion();
		CurrentVersion = version.CurrentBuild + "." + version.CurrentVersion;
		UpgradeService.Instance.OnDownStartd += handlerDownStarted;
		UpgradeService.Instance.OnDownCompleted += handlerDownCompleted;
		CheckUpdate();
	}

	private void me_Unloaded(object sender, EventArgs e)
	{
		UpgradeService.Instance.OnDownStartd -= handlerDownStarted;
		UpgradeService.Instance.OnDownCompleted -= handlerDownCompleted;
	}

	private void handlerDownCompleted(object? sender, EventArgs e)
	{
		MainThreadStaticClass.InvokeOnMainThread(() =>
		{
			UpgradeDowing = false;
		});
	}

	private void handlerUpgradeServiceDowning(object? sender, double progress)
	{
		if (MainThread.IsMainThread)
		{
			UpgradeDowing = true;
			UpgradeProgress = progress;
			return;
		}
		MainThread.BeginInvokeOnMainThread((Action)(() =>
		{
			UpgradeDowing = true;
			UpgradeProgress = progress;
		}));
	}

	private void handlerDownStarted(object? sender, EventArgs e)
	{
		MainThreadStaticClass.InvokeOnMainThread(() =>
		{
			UpgradeDowing = true;
		});
	}

	public void StartUpdateApp()
	{
		try
		{
			UpgradeService.Instance.DownAndInstall();
		}
		catch (Exception ex)
		{
			((IAlert)Toast.Make("下载错误:" + ex.Message, (ToastDuration)0, 14.0)).Show(default(CancellationToken));
		}
	}

	public void CheckUpdate()
	{
		Loading = true;
		AppTypeEnum app_type = AppType;
		Task.Run(async () =>
		{
			UpgradeServiceBase.UpgradeServiceResult result = await UpgradeService.Instance.CheckUpdatesAsync(app_type);
			MainThreadStaticClass.InvokeOnMainThread(() =>
			{
				UpgradeResult.CopyOther(result);
				if (!result.NeedUpdate)
				{
					((IAlert)Toast.Make("无需更新", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
				}
				Loading = false;
			});
		});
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
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0254: Expected Obj, but got Unknown
		//IL_0256: Unknown result type (might be due to invalid IL or missing references)
		//IL_025b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0261: Expected Obj, but got Unknown
		//IL_0263: Unknown result type (might be due to invalid IL or missing references)
		//IL_0268: Unknown result type (might be due to invalid IL or missing references)
		//IL_026e: Expected Obj, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_027b: Expected Obj, but got Unknown
		//IL_027b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Expected Obj, but got Unknown
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0296: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Expected Obj, but got Unknown
		//IL_02dc: Expected Obj, but got Unknown
		//IL_02dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0305: Expected Obj, but got Unknown
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0348: Unknown result type (might be due to invalid IL or missing references)
		//IL_0353: Unknown result type (might be due to invalid IL or missing references)
		//IL_0358: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Unknown result type (might be due to invalid IL or missing references)
		//IL_0378: Unknown result type (might be due to invalid IL or missing references)
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bc: Expected Obj, but got Unknown
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c1: Expected Obj, but got Unknown
		//IL_03c6: Expected Obj, but got Unknown
		//IL_03fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0426: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0436: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_047b: Unknown result type (might be due to invalid IL or missing references)
		//IL_049f: Expected Obj, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a4: Expected Obj, but got Unknown
		//IL_04a9: Expected Obj, but got Unknown
		//IL_04e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0534: Unknown result type (might be due to invalid IL or missing references)
		//IL_0539: Unknown result type (might be due to invalid IL or missing references)
		//IL_0544: Unknown result type (might be due to invalid IL or missing references)
		//IL_0549: Unknown result type (might be due to invalid IL or missing references)
		//IL_0559: Unknown result type (might be due to invalid IL or missing references)
		//IL_0569: Unknown result type (might be due to invalid IL or missing references)
		//IL_0579: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ad: Expected Obj, but got Unknown
		//IL_05a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b2: Expected Obj, but got Unknown
		//IL_05b7: Expected Obj, but got Unknown
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05da: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_060a: Unknown result type (might be due to invalid IL or missing references)
		//IL_061a: Unknown result type (might be due to invalid IL or missing references)
		//IL_062a: Unknown result type (might be due to invalid IL or missing references)
		//IL_064e: Expected Obj, but got Unknown
		//IL_0649: Unknown result type (might be due to invalid IL or missing references)
		//IL_0653: Expected Obj, but got Unknown
		//IL_0658: Expected Obj, but got Unknown
		//IL_069a: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f1: Expected Obj, but got Unknown
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06fe: Expected Obj, but got Unknown
		//IL_06fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Expected Obj, but got Unknown
		//IL_0716: Unknown result type (might be due to invalid IL or missing references)
		//IL_071b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0777: Unknown result type (might be due to invalid IL or missing references)
		//IL_077c: Unknown result type (might be due to invalid IL or missing references)
		//IL_077f: Expected Obj, but got Unknown
		//IL_0784: Expected Obj, but got Unknown
		//IL_0784: Unknown result type (might be due to invalid IL or missing references)
		//IL_0796: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ad: Expected Obj, but got Unknown
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07db: Unknown result type (might be due to invalid IL or missing references)
		//IL_07eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_080b: Unknown result type (might be due to invalid IL or missing references)
		//IL_081b: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Expected Obj, but got Unknown
		//IL_083a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0844: Expected Obj, but got Unknown
		//IL_0849: Expected Obj, but got Unknown
		//IL_0867: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0877: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e0: Expected Obj, but got Unknown
		//IL_08db: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e5: Expected Obj, but got Unknown
		//IL_08ea: Expected Obj, but got Unknown
		//IL_0909: Unknown result type (might be due to invalid IL or missing references)
		//IL_090e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0914: Expected Obj, but got Unknown
		//IL_0916: Unknown result type (might be due to invalid IL or missing references)
		//IL_091b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0921: Expected Obj, but got Unknown
		//IL_0923: Unknown result type (might be due to invalid IL or missing references)
		//IL_0928: Unknown result type (might be due to invalid IL or missing references)
		//IL_092e: Expected Obj, but got Unknown
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0938: Expected Obj, but got Unknown
		//IL_0961: Unknown result type (might be due to invalid IL or missing references)
		//IL_09a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_09c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_09db: Unknown result type (might be due to invalid IL or missing references)
		//IL_09eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a3f: Expected Obj, but got Unknown
		//IL_0a3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a44: Expected Obj, but got Unknown
		//IL_0a49: Expected Obj, but got Unknown
		//IL_0acd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b47: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4a: Expected Obj, but got Unknown
		//IL_0b4f: Expected Obj, but got Unknown
		//IL_0b4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b61: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b78: Expected Obj, but got Unknown
		//IL_0b91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b96: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ba6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bb6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0a: Expected Obj, but got Unknown
		//IL_0c05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0f: Expected Obj, but got Unknown
		//IL_0c14: Expected Obj, but got Unknown
		//IL_0c7e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d57: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d5f: Expected Obj, but got Unknown
		//IL_0d64: Expected Obj, but got Unknown
		//IL_0d64: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d8d: Expected Obj, but got Unknown
		//IL_0da6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0deb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e1f: Expected Obj, but got Unknown
		//IL_0e1a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e24: Expected Obj, but got Unknown
		//IL_0e29: Expected Obj, but got Unknown
		//IL_0e7c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ec7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f03: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f73: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f76: Expected Obj, but got Unknown
		//IL_0f7b: Expected Obj, but got Unknown
		//IL_0f7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fa4: Expected Obj, but got Unknown
		//IL_0fbd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fc2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fcd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fe2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ff2: Unknown result type (might be due to invalid IL or missing references)
		//IL_1002: Unknown result type (might be due to invalid IL or missing references)
		//IL_1012: Unknown result type (might be due to invalid IL or missing references)
		//IL_1036: Expected Obj, but got Unknown
		//IL_1031: Unknown result type (might be due to invalid IL or missing references)
		//IL_103b: Expected Obj, but got Unknown
		//IL_1040: Expected Obj, but got Unknown
		//IL_10aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_10af: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_10bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_10df: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_10ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_1123: Expected Obj, but got Unknown
		//IL_111e: Unknown result type (might be due to invalid IL or missing references)
		//IL_1128: Expected Obj, but got Unknown
		//IL_112d: Expected Obj, but got Unknown
		//IL_1160: Unknown result type (might be due to invalid IL or missing references)
		//IL_1165: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_11c9: Expected Obj, but got Unknown
		//IL_11ce: Expected Obj, but got Unknown
		//IL_11ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_11e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_11f7: Expected Obj, but got Unknown
		//IL_1210: Unknown result type (might be due to invalid IL or missing references)
		//IL_1215: Unknown result type (might be due to invalid IL or missing references)
		//IL_1220: Unknown result type (might be due to invalid IL or missing references)
		//IL_1225: Unknown result type (might be due to invalid IL or missing references)
		//IL_1235: Unknown result type (might be due to invalid IL or missing references)
		//IL_1245: Unknown result type (might be due to invalid IL or missing references)
		//IL_1255: Unknown result type (might be due to invalid IL or missing references)
		//IL_1265: Unknown result type (might be due to invalid IL or missing references)
		//IL_1289: Expected Obj, but got Unknown
		//IL_1284: Unknown result type (might be due to invalid IL or missing references)
		//IL_128e: Expected Obj, but got Unknown
		//IL_1293: Expected Obj, but got Unknown
		//IL_12e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_1331: Unknown result type (might be due to invalid IL or missing references)
		//IL_1350: Unknown result type (might be due to invalid IL or missing references)
		//IL_136d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1372: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_13d6: Expected Obj, but got Unknown
		//IL_13db: Expected Obj, but got Unknown
		//IL_13db: Unknown result type (might be due to invalid IL or missing references)
		//IL_13ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_1404: Expected Obj, but got Unknown
		//IL_141d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1422: Unknown result type (might be due to invalid IL or missing references)
		//IL_142d: Unknown result type (might be due to invalid IL or missing references)
		//IL_1432: Unknown result type (might be due to invalid IL or missing references)
		//IL_1442: Unknown result type (might be due to invalid IL or missing references)
		//IL_1452: Unknown result type (might be due to invalid IL or missing references)
		//IL_1462: Unknown result type (might be due to invalid IL or missing references)
		//IL_1472: Unknown result type (might be due to invalid IL or missing references)
		//IL_1496: Expected Obj, but got Unknown
		//IL_1491: Unknown result type (might be due to invalid IL or missing references)
		//IL_149b: Expected Obj, but got Unknown
		//IL_14a0: Expected Obj, but got Unknown
		InvertedBoolConverter val = new InvertedBoolConverter();
		ResourceDictionary val2 = new ResourceDictionary();
		ReferenceExtension val3 = new ReferenceExtension();
		BindingExtension val4 = new BindingExtension();
		ActivityIndicator val5 = new ActivityIndicator();
		BindingExtension val6 = new BindingExtension();
		Label val7 = new Label();
		BindingExtension val8 = new BindingExtension();
		BindingExtension val9 = new BindingExtension();
		Label val10 = new Label();
		HorizontalStackLayout val11 = new HorizontalStackLayout();
		ReferenceExtension val12 = new ReferenceExtension();
		BindingExtension val13 = new BindingExtension();
		BindingExtension val14 = new BindingExtension();
		Label val15 = new Label();
		BindingExtension val16 = new BindingExtension();
		Label val17 = new Label();
		ScrollView val18 = new ScrollView();
		ReferenceExtension val19 = new ReferenceExtension();
		BindingExtension val20 = new BindingExtension();
		ActivityIndicator val21 = new ActivityIndicator();
		Label val22 = new Label();
		VerticalStackLayout val23 = new VerticalStackLayout();
		Grid val24 = new Grid();
		StaticResourceExtension val25 = new StaticResourceExtension();
		ReferenceExtension val26 = new ReferenceExtension();
		BindingExtension val27 = new BindingExtension();
		ReferenceExtension val28 = new ReferenceExtension();
		BindingExtension val29 = new BindingExtension();
		SfButton val30 = new SfButton();
		Grid val31 = new Grid();
		StaticResourceExtension val32 = new StaticResourceExtension();
		UpgradeService instance = UpgradeService.Instance;
		BindingExtension val33 = new BindingExtension();
		StaticResourceExtension val34 = new StaticResourceExtension();
		ReferenceExtension val35 = new ReferenceExtension();
		BindingExtension val36 = new BindingExtension();
		ReferenceExtension val37 = new ReferenceExtension();
		BindingExtension val38 = new BindingExtension();
		SfButton val39 = new SfButton();
		Grid val40 = new Grid();
		CheckAppVersionUpdate checkAppVersionUpdate;
		NameScope val41 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(checkAppVersionUpdate = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)checkAppVersionUpdate, (INameScope)(object)val41);
		((INameScope)val41).RegisterName("me", (object)checkAppVersionUpdate);
		if (((Element)checkAppVersionUpdate).StyleId == null)
		{
			((Element)checkAppVersionUpdate).StyleId = "me";
		}
		((Element)val40).transientNamescope = (INameScope)(object)val41;
		((Element)val5).transientNamescope = (INameScope)(object)val41;
		((Element)val11).transientNamescope = (INameScope)(object)val41;
		((Element)val7).transientNamescope = (INameScope)(object)val41;
		((Element)val10).transientNamescope = (INameScope)(object)val41;
		((Element)val31).transientNamescope = (INameScope)(object)val41;
		((Element)val24).transientNamescope = (INameScope)(object)val41;
		((Element)val15).transientNamescope = (INameScope)(object)val41;
		((Element)val18).transientNamescope = (INameScope)(object)val41;
		((Element)val17).transientNamescope = (INameScope)(object)val41;
		((Element)val23).transientNamescope = (INameScope)(object)val41;
		((Element)val21).transientNamescope = (INameScope)(object)val41;
		((Element)val22).transientNamescope = (INameScope)(object)val41;
		((Element)val30).transientNamescope = (INameScope)(object)val41;
		((Element)val39).transientNamescope = (INameScope)(object)val41;
		me = (ContentView)(object)checkAppVersionUpdate;
		((VisualElement)checkAppVersionUpdate).Resources = val2;
		ICommunityToolkitValueConverter val42 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val).ProvideValue((IServiceProvider)null);
		val2.Add("MyInvertedBoolConverter", (object)val42);
		((VisualElement)checkAppVersionUpdate).Loaded += checkAppVersionUpdate.me_Loaded;
		((VisualElement)checkAppVersionUpdate).Unloaded += checkAppVersionUpdate.me_Unloaded;
		((VisualElement)checkAppVersionUpdate).Resources = val2;
		((BindableObject)val40).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[4]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		val3.Name = "me";
		XamlServiceProvider val43 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val40;
		array[1] = checkAppVersionUpdate;
		SimpleValueTargetProvider val44 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val41, val41, val41 }, (object)checkAppVersionUpdate);
		object obj = (object)val44;
		val43.Add(typeFromHandle, (object)val44);
		val43.Add(typeof(IReferenceProvider), obj);
		val43.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val43);
		((BindableObject)val40).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		val4.Path = "Loading";
		XamlServiceProvider val45 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val46 = new XmlNamespaceResolver();
		val46.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val46.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val46.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val46.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val46.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val45.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val46, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val47 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val45);
		((BindableObject)val5).SetBinding(ActivityIndicator.IsRunningProperty, val47);
		((Layout)val40).Children.Add((IView)(object)val5);
		((BindableObject)val11).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val11).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		val6.StringFormat = "当前版本:{0}";
		val6.Path = "CurrentVersion";
		XamlServiceProvider val48 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val49 = new XmlNamespaceResolver();
		val49.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val49.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val49.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val49.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val49.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val48.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val49, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val50 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val48);
		((BindableObject)val7).SetBinding(Label.TextProperty, val50);
		((BindableObject)val7).SetValue(Label.TextColorProperty, (object)Colors.Black);
		((BindableObject)val7).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0));
		((BindableObject)val7).SetValue(Label.FontSizeProperty, (object)16.0);
		((Layout)val11).Children.Add((IView)(object)val7);
		val8.StringFormat = "-> 新版本:{0}";
		val8.Path = "UpgradeResult.NewVersion";
		XamlServiceProvider val51 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val52 = new XmlNamespaceResolver();
		val52.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val52.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val52.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val52.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val52.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val51.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val52, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val53 = ((IMarkupExtension<BindingBase>)(object)val8).ProvideValue((IServiceProvider)val51);
		((BindableObject)val10).SetBinding(Label.TextProperty, val53);
		val9.Path = "UpgradeResult.NeedUpdate";
		XamlServiceProvider val54 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val55 = new XmlNamespaceResolver();
		val55.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val55.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val55.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val55.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val55.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val54.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val55, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val56 = ((IMarkupExtension<BindingBase>)(object)val9).ProvideValue((IServiceProvider)val54);
		((BindableObject)val10).SetBinding(VisualElement.IsVisibleProperty, val56);
		((BindableObject)val10).SetValue(Label.TextColorProperty, (object)Colors.DarkRed);
		((BindableObject)val10).SetValue(Label.FontSizeProperty, (object)16.0);
		((BindableObject)val10).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val11).Children.Add((IView)(object)val10);
		((Layout)val40).Children.Add((IView)(object)val11);
		((BindableObject)val31).SetValue(Grid.RowProperty, (object)2);
		((BindableObject)val31).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
		{
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		val12.Name = "me";
		XamlServiceProvider val57 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = val13;
		array2[1] = val31;
		array2[2] = val40;
		array2[3] = checkAppVersionUpdate;
		SimpleValueTargetProvider val58 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val41, val41, val41, val41, val41 }, (object)checkAppVersionUpdate);
		object obj3 = (object)val58;
		val57.Add(typeFromHandle6, (object)val58);
		val57.Add(typeof(IReferenceProvider), obj3);
		val57.Add(typeof(IRootObjectProvider), obj3);
		object source = ((IMarkupExtension)val12).ProvideValue((IServiceProvider)val57);
		val13.Source = source;
		val13.Path = "UpgradeResult";
		XamlServiceProvider val59 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val60 = new XmlNamespaceResolver();
		val60.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val60.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val60.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val60.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val60.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val59.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val60, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val61 = ((IMarkupExtension<BindingBase>)(object)val13).ProvideValue((IServiceProvider)val59);
		((BindableObject)val31).SetBinding(BindableObject.BindingContextProperty, val61);
		val14.Path = "NeedUpdate";
		XamlServiceProvider val62 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val63 = new XmlNamespaceResolver();
		val63.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val63.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val63.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val63.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val63.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val62.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val63, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val64 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val62);
		((BindableObject)val31).SetBinding(VisualElement.IsVisibleProperty, val64);
		((BindableObject)val24).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val15).SetValue(Label.TextProperty, (object)"--  新版说明 --");
		((BindableObject)val15).SetValue(Label.TextColorProperty, (object)Colors.DarkGreen);
		((BindableObject)val15).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val24).Children.Add((IView)(object)val15);
		((BindableObject)val18).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val18).SetValue(View.MarginProperty, (object)new Thickness(20.0, 10.0));
		val16.Path = "NewVersionDes";
		XamlServiceProvider val65 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val66 = new XmlNamespaceResolver();
		val66.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val66.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val66.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val66.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val66.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val65.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val66, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val67 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val65);
		((BindableObject)val17).SetBinding(Label.TextProperty, val67);
		((BindableObject)val17).SetValue(Label.TextColorProperty, (object)Colors.DarkGreen);
		((BindableObject)val17).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)3);
		((BindableObject)val17).SetValue(Label.FontSizeProperty, (object)12.0);
		val18.Content = (View)(object)val17;
		((Layout)val24).Children.Add((IView)(object)val18);
		((BindableObject)val23).SetValue(Grid.RowProperty, (object)2);
		val19.Name = "me";
		XamlServiceProvider val68 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = val20;
		array3[1] = val23;
		array3[2] = val24;
		array3[3] = val31;
		array3[4] = val40;
		array3[5] = checkAppVersionUpdate;
		SimpleValueTargetProvider val69 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val41, val41, val41, val41, val41, val41, val41 }, (object)checkAppVersionUpdate);
		object obj4 = (object)val69;
		val68.Add(typeFromHandle10, (object)val69);
		val68.Add(typeof(IReferenceProvider), obj4);
		val68.Add(typeof(IRootObjectProvider), obj4);
		object source2 = ((IMarkupExtension)val19).ProvideValue((IServiceProvider)val68);
		val20.Source = source2;
		val20.Path = "UpgradeDowing";
		XamlServiceProvider val70 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val71 = new XmlNamespaceResolver();
		val71.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val71.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val71.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val71.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val71.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val70.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val71, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val72 = ((IMarkupExtension<BindingBase>)(object)val20).ProvideValue((IServiceProvider)val70);
		((BindableObject)val23).SetBinding(VisualElement.IsVisibleProperty, val72);
		((BindableObject)val21).SetValue(ActivityIndicator.IsRunningProperty, (object)true);
		((BindableObject)val21).SetValue(ActivityIndicator.ColorProperty, (object)Colors.OrangeRed);
		((Layout)val23).Children.Add((IView)(object)val21);
		((BindableObject)val22).SetValue(Label.TextProperty, (object)"--  正在更新 --");
		((BindableObject)val22).SetValue(Label.TextColorProperty, (object)Colors.OrangeRed);
		((BindableObject)val22).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val23).Children.Add((IView)(object)val22);
		((Layout)val24).Children.Add((IView)(object)val23);
		((Layout)val31).Children.Add((IView)(object)val24);
		((BindableObject)val30).SetValue(Grid.RowProperty, (object)1);
		val25.Key = "MyInvertedBoolConverter";
		val27.Converter = (IValueConverter)(object)val42;
		val26.Name = "me";
		XamlServiceProvider val73 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = val27;
		array4[1] = val30;
		array4[2] = val31;
		array4[3] = val40;
		array4[4] = checkAppVersionUpdate;
		SimpleValueTargetProvider val74 = new SimpleValueTargetProvider(array4, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[6] { val41, val41, val41, val41, val41, val41 }, (object)checkAppVersionUpdate);
		object obj5 = (object)val74;
		val73.Add(typeFromHandle12, (object)val74);
		val73.Add(typeof(IReferenceProvider), obj5);
		val73.Add(typeof(IRootObjectProvider), obj5);
		object source3 = ((IMarkupExtension)val26).ProvideValue((IServiceProvider)val73);
		val27.Source = source3;
		val27.Path = "UpgradeDowing";
		XamlServiceProvider val75 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val76 = new XmlNamespaceResolver();
		val76.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val76.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val76.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val76.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val76.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val75.Add(typeFromHandle13, (object)new XamlTypeResolver((IXmlNamespaceResolver)val76, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val77 = ((IMarkupExtension<BindingBase>)(object)val27).ProvideValue((IServiceProvider)val75);
		((BindableObject)val30).SetBinding(VisualElement.IsVisibleProperty, val77);
		((BindableObject)val30).SetValue(ButtonBase.TextProperty, (object)"开始更新");
		((BindableObject)val30).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val30).SetValue(ButtonBase.FontSizeProperty, (object)14.0);
		((BindableObject)val30).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val30).SetValue(SfButton.BackgroundProperty, (object)Brush.CadetBlue);
		((BindableObject)val30).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 0.0, 0.0));
		((BindableObject)val30).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(4.0));
		val28.Name = "me";
		XamlServiceProvider val78 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = val29;
		array5[1] = val30;
		array5[2] = val31;
		array5[3] = val40;
		array5[4] = checkAppVersionUpdate;
		SimpleValueTargetProvider val79 = new SimpleValueTargetProvider(array5, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[6] { val41, val41, val41, val41, val41, val41 }, (object)checkAppVersionUpdate);
		object obj6 = (object)val79;
		val78.Add(typeFromHandle14, (object)val79);
		val78.Add(typeof(IReferenceProvider), obj6);
		val78.Add(typeof(IRootObjectProvider), obj6);
		object source4 = ((IMarkupExtension)val28).ProvideValue((IServiceProvider)val78);
		val29.Source = source4;
		val29.Path = "StartUpdateAppCommand";
		XamlServiceProvider val80 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val81 = new XmlNamespaceResolver();
		val81.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val81.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val81.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val81.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val81.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val80.Add(typeFromHandle15, (object)new XamlTypeResolver((IXmlNamespaceResolver)val81, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val82 = ((IMarkupExtension<BindingBase>)(object)val29).ProvideValue((IServiceProvider)val80);
		((BindableObject)val30).SetBinding(ButtonBase.CommandProperty, val82);
		((Layout)val31).Children.Add((IView)(object)val30);
		((Layout)val40).Children.Add((IView)(object)val31);
		((BindableObject)val39).SetValue(Grid.RowProperty, (object)3);
		val32.Key = "MyInvertedBoolConverter";
		val33.Converter = (IValueConverter)(object)val42;
		val33.Source = instance;
		val33.Path = "UpgradeResult.NeedUpdate";
		XamlServiceProvider val83 = new XamlServiceProvider();
		Type? typeFromHandle16 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val84 = new XmlNamespaceResolver();
		val84.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val84.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val84.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val84.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val84.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val83.Add(typeFromHandle16, (object)new XamlTypeResolver((IXmlNamespaceResolver)val84, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val85 = ((IMarkupExtension<BindingBase>)(object)val33).ProvideValue((IServiceProvider)val83);
		((BindableObject)val39).SetBinding(VisualElement.IsVisibleProperty, val85);
		val34.Key = "MyInvertedBoolConverter";
		val36.Converter = (IValueConverter)(object)val42;
		val35.Name = "me";
		XamlServiceProvider val86 = new XamlServiceProvider();
		Type? typeFromHandle17 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = val36;
		array6[1] = val39;
		array6[2] = val40;
		array6[3] = checkAppVersionUpdate;
		SimpleValueTargetProvider val87 = new SimpleValueTargetProvider(array6, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val41, val41, val41, val41, val41 }, (object)checkAppVersionUpdate);
		object obj7 = (object)val87;
		val86.Add(typeFromHandle17, (object)val87);
		val86.Add(typeof(IReferenceProvider), obj7);
		val86.Add(typeof(IRootObjectProvider), obj7);
		object source5 = ((IMarkupExtension)val35).ProvideValue((IServiceProvider)val86);
		val36.Source = source5;
		val36.Path = "UpgradeDowing";
		XamlServiceProvider val88 = new XamlServiceProvider();
		Type? typeFromHandle18 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val89 = new XmlNamespaceResolver();
		val89.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val89.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val89.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val89.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val89.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val88.Add(typeFromHandle18, (object)new XamlTypeResolver((IXmlNamespaceResolver)val89, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val90 = ((IMarkupExtension<BindingBase>)(object)val36).ProvideValue((IServiceProvider)val88);
		((BindableObject)val39).SetBinding(VisualElement.IsEnabledProperty, val90);
		((BindableObject)val39).SetValue(ButtonBase.TextProperty, (object)"检查更新");
		((BindableObject)val39).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val39).SetValue(ButtonBase.FontSizeProperty, (object)14.0);
		((BindableObject)val39).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val39).SetValue(SfButton.BackgroundProperty, (object)Brush.BlueViolet);
		((BindableObject)val39).SetValue(View.MarginProperty, (object)new Thickness(0.0, 10.0, 0.0, 50.0));
		((BindableObject)val39).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(4.0));
		val37.Name = "me";
		XamlServiceProvider val91 = new XamlServiceProvider();
		Type? typeFromHandle19 = typeof(IProvideValueTarget);
		object[] array7 = new object[0 + 4];
		array7[0] = val38;
		array7[1] = val39;
		array7[2] = val40;
		array7[3] = checkAppVersionUpdate;
		SimpleValueTargetProvider val92 = new SimpleValueTargetProvider(array7, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[5] { val41, val41, val41, val41, val41 }, (object)checkAppVersionUpdate);
		object obj8 = (object)val92;
		val91.Add(typeFromHandle19, (object)val92);
		val91.Add(typeof(IReferenceProvider), obj8);
		val91.Add(typeof(IRootObjectProvider), obj8);
		object source6 = ((IMarkupExtension)val37).ProvideValue((IServiceProvider)val91);
		val38.Source = source6;
		val38.Path = "CheckUpdateCommand";
		XamlServiceProvider val93 = new XamlServiceProvider();
		Type? typeFromHandle20 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val94 = new XmlNamespaceResolver();
		val94.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val94.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val94.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val94.Add("service", "clr-namespace:QFApp.Services.HeCai.mvcs.service");
		val94.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val93.Add(typeFromHandle20, (object)new XamlTypeResolver((IXmlNamespaceResolver)val94, typeof(CheckAppVersionUpdate).Assembly));
		BindingBase val95 = ((IMarkupExtension<BindingBase>)(object)val38).ProvideValue((IServiceProvider)val93);
		((BindableObject)val39).SetBinding(ButtonBase.CommandProperty, val95);
		((Layout)val40).Children.Add((IView)(object)val39);
		((BindableObject)checkAppVersionUpdate).SetValue(ContentView.ContentProperty, (object)val40);
	}
}
