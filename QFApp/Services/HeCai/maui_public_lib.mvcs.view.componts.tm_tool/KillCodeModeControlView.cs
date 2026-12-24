using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Windows.Input;
using System.Xml;
using CommunityToolkit.Maui.Converters;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using Syncfusion.Maui.Toolkit;
using Syncfusion.Maui.Toolkit.Buttons;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;
using QFApp.Services.HeCai.public_lib.utils;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\KillCodeModeControlView.xaml")]
public class KillCodeModeControlView : ContentView
{
	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public ICommand? ClearCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				TiaoMaModeController.Instance.KillCodeStr = "";
			}));
		}
	}

	public ICommand? KillCodeCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				TiaoMaModeController.Instance.TmSelecteMode = TiaoMaSelectModeEnum.杀码;
				MyGlobalData.Instance.SetSelected(selected: true);
				List<uint> nums = StringToBallNumTool.GetNums(TiaoMaModeController.Instance.KillCodeStr);
				for (int i = 0; i < BallManager.Instance.BallList.Count; i++)
				{
					Ball ball = BallManager.Instance.BallList[i];
					ball.Selected = true;
					for (int j = 0; j < nums.Count; j++)
					{
						if (ball.Num == nums[j])
						{
							ball.IsKillCode = true;
							break;
						}
					}
				}
				BallManager.Instance.ComputeSelectedCount();
			}));
		}
	}

	public ICommand? OutCodeCommand
	{
		get
		{
			//IL_001f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Expected Obj, but got Unknown
			return (ICommand?)new Command((Action)(() =>
			{
				TiaoMaModeController.Instance.TmSelecteMode = TiaoMaSelectModeEnum.出码;
				MyGlobalData.Instance.SetSelected(selected: true);
				List<uint> nums = StringToBallNumTool.GetNums(TiaoMaModeController.Instance.KillCodeStr);
				for (int i = 0; i < BallManager.Instance.BallList.Count; i++)
				{
					Ball ball = BallManager.Instance.BallList[i];
					ball.Selected = false;
					for (int j = 0; j < nums.Count; j++)
					{
						if (ball.Num == nums[j])
						{
							ball.IsOutCode = true;
							break;
						}
					}
				}
				TiaoMaModeController.Instance.OutCode();
				BallManager.Instance.ComputeSelectedCount();
			}));
		}
	}

	public KillCodeModeControlView()
	{
		InitializeComponent();
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	private void InitializeComponent()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected Obj, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected Obj, but got Unknown
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected Obj, but got Unknown
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Expected Obj, but got Unknown
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Expected Obj, but got Unknown
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Expected Obj, but got Unknown
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected Obj, but got Unknown
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Expected Obj, but got Unknown
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Expected Obj, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Expected Obj, but got Unknown
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Expected Obj, but got Unknown
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Expected Obj, but got Unknown
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected Obj, but got Unknown
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Expected Obj, but got Unknown
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Expected Obj, but got Unknown
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Expected Obj, but got Unknown
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Expected Obj, but got Unknown
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Expected Obj, but got Unknown
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Expected Obj, but got Unknown
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0221: Expected Obj, but got Unknown
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_022e: Expected Obj, but got Unknown
		//IL_022e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0238: Expected Obj, but got Unknown
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d3: Expected Obj, but got Unknown
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Expected Obj, but got Unknown
		//IL_02df: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0331: Unknown result type (might be due to invalid IL or missing references)
		//IL_0397: Unknown result type (might be due to invalid IL or missing references)
		//IL_039c: Unknown result type (might be due to invalid IL or missing references)
		//IL_039f: Expected Obj, but got Unknown
		//IL_03a4: Expected Obj, but got Unknown
		//IL_03a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected Obj, but got Unknown
		//IL_03e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_040b: Unknown result type (might be due to invalid IL or missing references)
		//IL_041b: Unknown result type (might be due to invalid IL or missing references)
		//IL_042b: Unknown result type (might be due to invalid IL or missing references)
		//IL_043b: Unknown result type (might be due to invalid IL or missing references)
		//IL_044b: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Unknown result type (might be due to invalid IL or missing references)
		//IL_048f: Expected Obj, but got Unknown
		//IL_048a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0494: Expected Obj, but got Unknown
		//IL_0499: Expected Obj, but got Unknown
		//IL_04be: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0564: Unknown result type (might be due to invalid IL or missing references)
		//IL_059f: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05af: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0604: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0624: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Expected Obj, but got Unknown
		//IL_0643: Unknown result type (might be due to invalid IL or missing references)
		//IL_064d: Expected Obj, but got Unknown
		//IL_0652: Expected Obj, but got Unknown
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_069d: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0702: Unknown result type (might be due to invalid IL or missing references)
		//IL_0712: Unknown result type (might be due to invalid IL or missing references)
		//IL_0722: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Expected Obj, but got Unknown
		//IL_0741: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Expected Obj, but got Unknown
		//IL_0750: Expected Obj, but got Unknown
		//IL_07cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d7: Expected Obj, but got Unknown
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07de: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e4: Expected Obj, but got Unknown
		//IL_07e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ee: Expected Obj, but got Unknown
		//IL_0817: Unknown result type (might be due to invalid IL or missing references)
		//IL_081c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0827: Unknown result type (might be due to invalid IL or missing references)
		//IL_082c: Unknown result type (might be due to invalid IL or missing references)
		//IL_083c: Unknown result type (might be due to invalid IL or missing references)
		//IL_084c: Unknown result type (might be due to invalid IL or missing references)
		//IL_085c: Unknown result type (might be due to invalid IL or missing references)
		//IL_086c: Unknown result type (might be due to invalid IL or missing references)
		//IL_087c: Unknown result type (might be due to invalid IL or missing references)
		//IL_088c: Unknown result type (might be due to invalid IL or missing references)
		//IL_089c: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c0: Expected Obj, but got Unknown
		//IL_08bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c5: Expected Obj, but got Unknown
		//IL_08ca: Expected Obj, but got Unknown
		//IL_0906: Unknown result type (might be due to invalid IL or missing references)
		//IL_0910: Expected Obj, but got Unknown
		//IL_090b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0915: Expected Obj, but got Unknown
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0965: Expected Obj, but got Unknown
		//IL_09e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a2e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a85: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b17: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b1f: Expected Obj, but got Unknown
		//IL_0b24: Expected Obj, but got Unknown
		//IL_0b24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b4d: Expected Obj, but got Unknown
		//IL_0b66: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b76: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b8b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b9b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bbb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bcb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bdb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0beb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c0f: Expected Obj, but got Unknown
		//IL_0c0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c14: Expected Obj, but got Unknown
		//IL_0c19: Expected Obj, but got Unknown
		//IL_0c58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c7f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0caf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ccc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cd1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d41: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d46: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d49: Expected Obj, but got Unknown
		//IL_0d4e: Expected Obj, but got Unknown
		//IL_0d4e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d60: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d77: Expected Obj, but got Unknown
		//IL_0d90: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d95: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0da5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dd5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0de5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e39: Expected Obj, but got Unknown
		//IL_0e34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3e: Expected Obj, but got Unknown
		//IL_0e43: Expected Obj, but got Unknown
		double num = 0.3;
		double num2 = 1.0;
		StaticResourceExtension val = new StaticResourceExtension();
		StaticResourceExtension val2 = new StaticResourceExtension();
		BoolToObjectConverter val3 = new BoolToObjectConverter();
		ResourceDictionary val4 = new ResourceDictionary();
		ReferenceExtension val5 = new ReferenceExtension();
		BindingExtension val6 = new BindingExtension();
		SfButton val7 = new SfButton();
		StaticResourceExtension val8 = new StaticResourceExtension();
		MyGlobalData instance = MyGlobalData.Instance;
		BindingExtension val9 = new BindingExtension();
		Label val10 = new Label();
		MyGlobalData instance2 = MyGlobalData.Instance;
		BindingExtension val11 = new BindingExtension();
		Switch val12 = new Switch();
		HorizontalStackLayout val13 = new HorizontalStackLayout();
		FlexLayout val14 = new FlexLayout();
		TiaoMaModeController instance3 = TiaoMaModeController.Instance;
		BindingExtension val15 = new BindingExtension();
		Editor val16 = new Editor();
		ReferenceExtension val17 = new ReferenceExtension();
		BindingExtension val18 = new BindingExtension();
		SfButton val19 = new SfButton();
		ReferenceExtension val20 = new ReferenceExtension();
		BindingExtension val21 = new BindingExtension();
		SfButton val22 = new SfButton();
		VerticalStackLayout val23 = new VerticalStackLayout();
		Grid val24 = new Grid();
		Grid val25 = new Grid();
		KillCodeModeControlView killCodeModeControlView;
		NameScope val26 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(killCodeModeControlView = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)killCodeModeControlView, (INameScope)(object)val26);
		((INameScope)val26).RegisterName("me", (object)killCodeModeControlView);
		if (((Element)killCodeModeControlView).StyleId == null)
		{
			((Element)killCodeModeControlView).StyleId = "me";
		}
		((Element)val25).transientNamescope = (INameScope)(object)val26;
		((Element)val14).transientNamescope = (INameScope)(object)val26;
		((Element)val7).transientNamescope = (INameScope)(object)val26;
		((Element)val13).transientNamescope = (INameScope)(object)val26;
		((Element)val10).transientNamescope = (INameScope)(object)val26;
		((Element)val12).transientNamescope = (INameScope)(object)val26;
		((Element)val24).transientNamescope = (INameScope)(object)val26;
		((Element)val16).transientNamescope = (INameScope)(object)val26;
		((Element)val23).transientNamescope = (INameScope)(object)val26;
		((Element)val19).transientNamescope = (INameScope)(object)val26;
		((Element)val22).transientNamescope = (INameScope)(object)val26;
		me = (ContentView)(object)killCodeModeControlView;
		((VisualElement)killCodeModeControlView).Resources = val4;
		val4.Add("KillCodeShowAlpha", (object)num);
		val4.Add("KillCodeHideAlpha", (object)num2);
		val.Key = "KillCodeShowAlpha";
		((BoolToObjectConverter<object>)(object)val3).TrueObject = num;
		val2.Key = "KillCodeHideAlpha";
		((BoolToObjectConverter<object>)(object)val3).FalseObject = num2;
		ICommunityToolkitValueConverter val27 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val3).ProvideValue((IServiceProvider)null);
		val4.Add("lockAlphaValidConverter", (object)val27);
		((VisualElement)killCodeModeControlView).Resources = val4;
		((BindableObject)val25).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[2]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star)
		}));
		((BindableObject)val14).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)3);
		((BindableObject)val7).SetValue(ButtonBase.TextProperty, (object)"清除");
		((BindableObject)val7).SetValue(ButtonBase.PaddingProperty, (object)new Thickness(0.0));
		((BindableObject)val7).SetValue(ButtonBase.FontSizeProperty, (object)10.0);
		((BindableObject)val7).SetValue(VisualElement.HeightRequestProperty, (object)24.0);
		((BindableObject)val7).SetValue(SfButton.BackgroundProperty, (object)new SolidColorBrush(new Color(120f / 255f, 7f / 255f, 7f / 255f, 1f)));
		((BindableObject)val7).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val7).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val7).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val5.Name = "me";
		XamlServiceProvider val28 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 5];
		array[0] = val6;
		array[1] = val7;
		array[2] = val14;
		array[3] = val25;
		array[4] = killCodeModeControlView;
		SimpleValueTargetProvider val29 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[6] { val26, val26, val26, val26, val26, val26 }, (object)killCodeModeControlView);
		object obj = (object)val29;
		val28.Add(typeFromHandle, (object)val29);
		val28.Add(typeof(IReferenceProvider), obj);
		val28.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val5).ProvideValue((IServiceProvider)val28);
		val6.Source = source;
		val6.Path = "ClearCommand";
		XamlServiceProvider val30 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val31 = new XmlNamespaceResolver();
		val31.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val31.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val31.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val31.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val31.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val31.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val31.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val31.Add("ChipControl", "clr-namespace:Syncfusion.Maui.Toolkit.Chips;assembly=Syncfusion.Maui.Toolkit");
		val30.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val31, typeof(KillCodeModeControlView).Assembly));
		BindingBase val32 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val30);
		((BindableObject)val7).SetBinding(ButtonBase.CommandProperty, val32);
		((Layout)val14).Children.Add((IView)(object)val7);
		((BindableObject)val13).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
		((BindableObject)val13).SetValue(StackBase.SpacingProperty, (object)5.0);
		((BindableObject)val13).SetValue(VisualElement.HeightRequestProperty, (object)30.0);
		((BindableObject)val13).SetValue(View.MarginProperty, (object)new Thickness(10.0, 0.0, 0.0, 0.0));
		((BindableObject)val10).SetValue(Label.TextProperty, (object)"锁定杀/出码：");
		((BindableObject)val10).SetValue(Label.TextColorProperty, (object)Colors.Gray);
		((BindableObject)val10).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		val8.Key = "lockAlphaValidConverter";
		val9.Converter = (IValueConverter)(object)val27;
		val9.Source = instance;
		val9.Path = "IsLockKillOrOutCode";
		XamlServiceProvider val33 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val34 = new XmlNamespaceResolver();
		val34.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val34.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val34.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val34.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val34.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val34.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val34.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val34.Add("ChipControl", "clr-namespace:Syncfusion.Maui.Toolkit.Chips;assembly=Syncfusion.Maui.Toolkit");
		val33.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val34, typeof(KillCodeModeControlView).Assembly));
		BindingBase val35 = ((IMarkupExtension<BindingBase>)(object)val9).ProvideValue((IServiceProvider)val33);
		((BindableObject)val10).SetBinding(VisualElement.OpacityProperty, val35);
		((Layout)val13).Children.Add((IView)(object)val10);
		((BindableObject)val12).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		val11.Source = instance2;
		val11.Path = "IsLockKillOrOutCode";
		XamlServiceProvider val36 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val37 = new XmlNamespaceResolver();
		val37.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val37.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val37.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val37.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val37.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val37.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val37.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val37.Add("ChipControl", "clr-namespace:Syncfusion.Maui.Toolkit.Chips;assembly=Syncfusion.Maui.Toolkit");
		val36.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val37, typeof(KillCodeModeControlView).Assembly));
		BindingBase val38 = ((IMarkupExtension<BindingBase>)(object)val11).ProvideValue((IServiceProvider)val36);
		((BindableObject)val12).SetBinding(Switch.IsToggledProperty, val38);
		((BindableObject)val12).SetValue(VisualElement.BackgroundProperty, (object)Brush.Transparent);
		((BindableObject)val12).SetValue(Switch.OnColorProperty, (object)Colors.Orange);
		((BindableObject)val12).SetValue(Switch.ThumbColorProperty, (object)Colors.CadetBlue);
		((Layout)val13).Children.Add((IView)(object)val12);
		((Layout)val14).Children.Add((IView)(object)val13);
		((Layout)val25).Children.Add((IView)(object)val14);
		((BindableObject)val24).SetValue(Grid.ColumnDefinitionsProperty, (object)new ColumnDefinitionCollection(new ColumnDefinition[2]
		{
			new ColumnDefinition(GridLength.Star),
			new ColumnDefinition(GridLength.Auto)
		}));
		((BindableObject)val24).SetValue(Grid.RowProperty, (object)1);
		val15.Source = instance3;
		val15.Path = "KillCodeStr";
		XamlServiceProvider val39 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val40 = new XmlNamespaceResolver();
		val40.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val40.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val40.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val40.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val40.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val40.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val40.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val40.Add("ChipControl", "clr-namespace:Syncfusion.Maui.Toolkit.Chips;assembly=Syncfusion.Maui.Toolkit");
		val39.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val40, typeof(KillCodeModeControlView).Assembly));
		BindingBase val41 = ((IMarkupExtension<BindingBase>)(object)val15).ProvideValue((IServiceProvider)val39);
		((BindableObject)val16).SetBinding(Editor.TextProperty, val41);
		((BindableObject)val16).SetValue(Editor.PlaceholderProperty, (object)"请填写需要杀码/出码的号码或者分类,空格隔开,例如:蛇 金 01 32");
		((BindableObject)val16).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(128f / 255f, 128f / 255f, 128f / 255f, 0.2f)));
		((BindableObject)val16).SetValue(Editor.TextColorProperty, (object)Colors.White);
		((BindableObject)val16).SetValue(VisualElement.MaximumHeightRequestProperty, (object)300.0);
		((BindableObject)val16).SetValue(Editor.PlaceholderColorProperty, (object)new Color(245f / 255f, 245f / 255f, 245f / 255f, 127f / 255f));
		((BindableObject)val16).SetValue(Editor.FontSizeProperty, (object)14.0);
		((Layout)val24).Children.Add((IView)(object)val16);
		((BindableObject)val23).SetValue(Grid.ColumnProperty, (object)1);
		((BindableObject)val23).SetValue(VisualElement.WidthRequestProperty, (object)50.0);
		((BindableObject)val23).SetValue(View.MarginProperty, (object)new Thickness(5.0, 0.0, 0.0, 0.0));
		((BindableObject)val23).SetValue(StackBase.SpacingProperty, (object)5.0);
		((BindableObject)val19).SetValue(ButtonBase.TextProperty, (object)"杀码");
		((BindableObject)val19).SetValue(ButtonBase.PaddingProperty, (object)new Thickness(0.0));
		((BindableObject)val19).SetValue(SfButton.BackgroundProperty, (object)Brush.PaleVioletRed);
		((BindableObject)val19).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val19).SetValue(SfButton.TextColorProperty, (object)Colors.White);
		((BindableObject)val19).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val17.Name = "me";
		XamlServiceProvider val42 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 6];
		array2[0] = val18;
		array2[1] = val19;
		array2[2] = val23;
		array2[3] = val24;
		array2[4] = val25;
		array2[5] = killCodeModeControlView;
		SimpleValueTargetProvider val43 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val26, val26, val26, val26, val26, val26, val26 }, (object)killCodeModeControlView);
		object obj2 = (object)val43;
		val42.Add(typeFromHandle6, (object)val43);
		val42.Add(typeof(IReferenceProvider), obj2);
		val42.Add(typeof(IRootObjectProvider), obj2);
		object source2 = ((IMarkupExtension)val17).ProvideValue((IServiceProvider)val42);
		val18.Source = source2;
		val18.Path = "KillCodeCommand";
		XamlServiceProvider val44 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val45 = new XmlNamespaceResolver();
		val45.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val45.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val45.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val45.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val45.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val45.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val45.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val45.Add("ChipControl", "clr-namespace:Syncfusion.Maui.Toolkit.Chips;assembly=Syncfusion.Maui.Toolkit");
		val44.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val45, typeof(KillCodeModeControlView).Assembly));
		BindingBase val46 = ((IMarkupExtension<BindingBase>)(object)val18).ProvideValue((IServiceProvider)val44);
		((BindableObject)val19).SetBinding(ButtonBase.CommandProperty, val46);
		((Layout)val23).Children.Add((IView)(object)val19);
		((BindableObject)val22).SetValue(ButtonBase.TextProperty, (object)"出码");
		((BindableObject)val22).SetValue(ButtonBase.PaddingProperty, (object)new Thickness(0.0));
		((BindableObject)val22).SetValue(SfButton.BackgroundProperty, (object)Brush.Yellow);
		((BindableObject)val22).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val22).SetValue(SfButton.TextColorProperty, (object)Colors.Black);
		((BindableObject)val22).SetValue(SfButton.CornerRadiusProperty, (object)new CornerRadius(2.0));
		val20.Name = "me";
		XamlServiceProvider val47 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 6];
		array3[0] = val21;
		array3[1] = val22;
		array3[2] = val23;
		array3[3] = val24;
		array3[4] = val25;
		array3[5] = killCodeModeControlView;
		SimpleValueTargetProvider val48 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[7] { val26, val26, val26, val26, val26, val26, val26 }, (object)killCodeModeControlView);
		object obj3 = (object)val48;
		val47.Add(typeFromHandle8, (object)val48);
		val47.Add(typeof(IReferenceProvider), obj3);
		val47.Add(typeof(IRootObjectProvider), obj3);
		object source3 = ((IMarkupExtension)val20).ProvideValue((IServiceProvider)val47);
		val21.Source = source3;
		val21.Path = "OutCodeCommand";
		XamlServiceProvider val49 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val50 = new XmlNamespaceResolver();
		val50.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val50.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val50.Add("componts", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool");
		val50.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val50.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool");
		val50.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val50.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val50.Add("ChipControl", "clr-namespace:Syncfusion.Maui.Toolkit.Chips;assembly=Syncfusion.Maui.Toolkit");
		val49.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val50, typeof(KillCodeModeControlView).Assembly));
		BindingBase val51 = ((IMarkupExtension<BindingBase>)(object)val21).ProvideValue((IServiceProvider)val49);
		((BindableObject)val22).SetBinding(ButtonBase.CommandProperty, val51);
		((Layout)val23).Children.Add((IView)(object)val22);
		((Layout)val24).Children.Add((IView)(object)val23);
		((Layout)val25).Children.Add((IView)(object)val24);
		((BindableObject)killCodeModeControlView).SetValue(ContentView.ContentProperty, (object)val25);
	}
}
