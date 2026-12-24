using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Xml;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\Ball_TongJi_View.xaml")]
public class Ball_TongJi_View : ContentView
{
	public static readonly BindableProperty BallModelProperty = BindableProperty.Create("BallModel", typeof(Ball), typeof(Ball_TongJi_View), (object)new Ball(), (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public Ball BallModel
	{
		get
		{
			return (Ball)GetValue(BallModelProperty);
		}
		set
		{
			if (value != null)
			{
				SetValue(BallModelProperty, (object)value);
			}
		}
	}

	public Ball_TongJi_View()
	{
		InitializeComponent();
	}

	private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		if (e.Parameter is Ball ball)
		{
			ball.Selected = true;
			MyGlobalData.Instance.AddValueToInputData(" " + ball.Num.ToString().PadLeft(2, '0'));
			ball.SelectedManual = ball.Selected;
			BallManager.Instance.ComputeSelectedCount();
			if (SettingOption.Instance.EnableHapticFeedback)
			{
				HapticFeedback.Default.Perform((HapticFeedbackType)0);
			}
		}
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected Obj, but got Unknown
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Expected Obj, but got Unknown
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Expected Obj, but got Unknown
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Expected Obj, but got Unknown
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Expected Obj, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Expected Obj, but got Unknown
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Expected Obj, but got Unknown
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Expected Obj, but got Unknown
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Expected Obj, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Expected Obj, but got Unknown
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Expected Obj, but got Unknown
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Expected Obj, but got Unknown
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Expected Obj, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected Obj, but got Unknown
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Expected Obj, but got Unknown
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ba: Expected Obj, but got Unknown
		//IL_01bf: Expected Obj, but got Unknown
		//IL_01bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e8: Expected Obj, but got Unknown
		//IL_01fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0203: Unknown result type (might be due to invalid IL or missing references)
		//IL_020e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0243: Unknown result type (might be due to invalid IL or missing references)
		//IL_0253: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Expected Obj, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_027c: Expected Obj, but got Unknown
		//IL_0281: Expected Obj, but got Unknown
		//IL_02a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c9: Expected Obj, but got Unknown
		//IL_02c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e2: Expected Obj, but got Unknown
		//IL_02dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e7: Expected Obj, but got Unknown
		//IL_02ec: Expected Obj, but got Unknown
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0356: Unknown result type (might be due to invalid IL or missing references)
		//IL_0360: Expected Obj, but got Unknown
		//IL_0360: Unknown result type (might be due to invalid IL or missing references)
		//IL_036f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0379: Expected Obj, but got Unknown
		//IL_0374: Unknown result type (might be due to invalid IL or missing references)
		//IL_037e: Expected Obj, but got Unknown
		//IL_0383: Expected Obj, but got Unknown
		//IL_03cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0404: Unknown result type (might be due to invalid IL or missing references)
		//IL_0409: Unknown result type (might be due to invalid IL or missing references)
		//IL_0419: Unknown result type (might be due to invalid IL or missing references)
		//IL_0429: Unknown result type (might be due to invalid IL or missing references)
		//IL_0439: Unknown result type (might be due to invalid IL or missing references)
		//IL_0449: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Expected Obj, but got Unknown
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_0472: Expected Obj, but got Unknown
		//IL_0477: Expected Obj, but got Unknown
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d0: Expected Obj, but got Unknown
		//IL_04d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_04df: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Expected Obj, but got Unknown
		//IL_04e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04ee: Expected Obj, but got Unknown
		//IL_04f3: Expected Obj, but got Unknown
		//IL_051f: Unknown result type (might be due to invalid IL or missing references)
		//IL_053b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0540: Unknown result type (might be due to invalid IL or missing references)
		//IL_054b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0550: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_05be: Expected Obj, but got Unknown
		//IL_05c3: Expected Obj, but got Unknown
		//IL_05c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0600: Expected Obj, but got Unknown
		//IL_05fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0605: Expected Obj, but got Unknown
		//IL_060a: Expected Obj, but got Unknown
		//IL_0623: Unknown result type (might be due to invalid IL or missing references)
		//IL_0628: Unknown result type (might be due to invalid IL or missing references)
		//IL_0633: Unknown result type (might be due to invalid IL or missing references)
		//IL_0638: Unknown result type (might be due to invalid IL or missing references)
		//IL_0648: Unknown result type (might be due to invalid IL or missing references)
		//IL_0658: Unknown result type (might be due to invalid IL or missing references)
		//IL_0668: Unknown result type (might be due to invalid IL or missing references)
		//IL_0678: Unknown result type (might be due to invalid IL or missing references)
		//IL_069c: Expected Obj, but got Unknown
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06a1: Expected Obj, but got Unknown
		//IL_06a6: Expected Obj, but got Unknown
		//IL_06c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_06d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_073d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0742: Unknown result type (might be due to invalid IL or missing references)
		//IL_0745: Expected Obj, but got Unknown
		//IL_074a: Expected Obj, but got Unknown
		//IL_074a: Unknown result type (might be due to invalid IL or missing references)
		//IL_075c: Unknown result type (might be due to invalid IL or missing references)
		//IL_076e: Unknown result type (might be due to invalid IL or missing references)
		//IL_077d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0787: Expected Obj, but got Unknown
		//IL_0782: Unknown result type (might be due to invalid IL or missing references)
		//IL_078c: Expected Obj, but got Unknown
		//IL_0791: Expected Obj, but got Unknown
		//IL_07c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0806: Unknown result type (might be due to invalid IL or missing references)
		//IL_0816: Unknown result type (might be due to invalid IL or missing references)
		//IL_083a: Expected Obj, but got Unknown
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_083f: Expected Obj, but got Unknown
		//IL_0844: Expected Obj, but got Unknown
		//IL_086e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0873: Unknown result type (might be due to invalid IL or missing references)
		//IL_087e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0883: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f1: Expected Obj, but got Unknown
		//IL_08f6: Expected Obj, but got Unknown
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0908: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Unknown result type (might be due to invalid IL or missing references)
		//IL_0933: Expected Obj, but got Unknown
		//IL_092e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0938: Expected Obj, but got Unknown
		//IL_093d: Expected Obj, but got Unknown
		//IL_0956: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0966: Unknown result type (might be due to invalid IL or missing references)
		//IL_096b: Unknown result type (might be due to invalid IL or missing references)
		//IL_097b: Unknown result type (might be due to invalid IL or missing references)
		//IL_098b: Unknown result type (might be due to invalid IL or missing references)
		//IL_099b: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_09cf: Expected Obj, but got Unknown
		//IL_09ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_09d4: Expected Obj, but got Unknown
		//IL_09d9: Expected Obj, but got Unknown
		//IL_09f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_09fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a0a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a70: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a75: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a78: Expected Obj, but got Unknown
		//IL_0a7d: Expected Obj, but got Unknown
		//IL_0a7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a8f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aba: Expected Obj, but got Unknown
		//IL_0ab5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0abf: Expected Obj, but got Unknown
		//IL_0ac4: Expected Obj, but got Unknown
		//IL_0af4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0af9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b04: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b19: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b29: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b49: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b6d: Expected Obj, but got Unknown
		//IL_0b68: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b72: Expected Obj, but got Unknown
		//IL_0b77: Expected Obj, but got Unknown
		//IL_0bc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bc8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bd8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0bf8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c08: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c18: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c3c: Expected Obj, but got Unknown
		//IL_0c37: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c41: Expected Obj, but got Unknown
		//IL_0c46: Expected Obj, but got Unknown
		//IL_0c82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c99: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ca3: Expected Obj, but got Unknown
		//IL_0ca3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cb2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbc: Expected Obj, but got Unknown
		//IL_0cb7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc1: Expected Obj, but got Unknown
		//IL_0cc6: Expected Obj, but got Unknown
		//IL_0d09: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d3f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d4f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dab: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0db3: Expected Obj, but got Unknown
		//IL_0db8: Expected Obj, but got Unknown
		//IL_0db8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dca: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ddc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0deb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0df5: Expected Obj, but got Unknown
		//IL_0df0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dfa: Expected Obj, but got Unknown
		//IL_0dff: Expected Obj, but got Unknown
		//IL_0e26: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e2b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e3b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e5b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e6b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9f: Expected Obj, but got Unknown
		//IL_0e9a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea4: Expected Obj, but got Unknown
		//IL_0ea9: Expected Obj, but got Unknown
		//IL_0ed0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ed5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ee5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ef5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f05: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f15: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f25: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f49: Expected Obj, but got Unknown
		//IL_0f44: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4e: Expected Obj, but got Unknown
		//IL_0f53: Expected Obj, but got Unknown
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		OnIdiomExtension val3 = new OnIdiomExtension();
		OnIdiomExtension val4 = new OnIdiomExtension();
		BindingExtension val5 = new BindingExtension();
		TapGestureRecognizer val6 = new TapGestureRecognizer();
		OnIdiomExtension val7 = new OnIdiomExtension();
		StaticResourceExtension val8 = new StaticResourceExtension();
		BindingExtension val9 = new BindingExtension();
		StaticResourceExtension val10 = new StaticResourceExtension();
		ToolThemeEnum toolThemeEnum = ToolThemeEnum.简约;
		SettingOption instance = SettingOption.Instance;
		BindingExtension val11 = new BindingExtension();
		Ellipse val12 = new Ellipse();
		StaticResourceExtension val13 = new StaticResourceExtension();
		BindingExtension val14 = new BindingExtension();
		StaticResourceExtension val15 = new StaticResourceExtension();
		ToolThemeEnum toolThemeEnum2 = ToolThemeEnum.默认;
		SettingOption instance2 = SettingOption.Instance;
		BindingExtension val16 = new BindingExtension();
		Image val17 = new Image();
		Grid val18 = new Grid();
		BindingExtension val19 = new BindingExtension();
		OnIdiomExtension val20 = new OnIdiomExtension();
		StaticResourceExtension val21 = new StaticResourceExtension();
		ToolModeEnum toolModeEnum = ToolModeEnum.统计器;
		BindingExtension val22 = new BindingExtension();
		SettingOption instance3 = SettingOption.Instance;
		BindingExtension val23 = new BindingExtension();
		MultiBinding val24 = new MultiBinding();
		Label val25 = new Label();
		Grid val26 = new Grid();
		Ball_TongJi_View ball_TongJi_View;
		NameScope val27 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(ball_TongJi_View = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)ball_TongJi_View, (INameScope)(object)val27);
		((INameScope)val27).RegisterName("me", (object)ball_TongJi_View);
		if (((Element)ball_TongJi_View).StyleId == null)
		{
			((Element)ball_TongJi_View).StyleId = "me";
		}
		((Element)val26).transientNamescope = (INameScope)(object)val27;
		((Element)val6).transientNamescope = (INameScope)(object)val27;
		((Element)val18).transientNamescope = (INameScope)(object)val27;
		((Element)val12).transientNamescope = (INameScope)(object)val27;
		((Element)val17).transientNamescope = (INameScope)(object)val27;
		((Element)val25).transientNamescope = (INameScope)(object)val27;
		me = (ContentView)(object)ball_TongJi_View;
		val.Name = "me";
		XamlServiceProvider val28 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = val2;
		array[1] = val26;
		array[2] = ball_TongJi_View;
		SimpleValueTargetProvider val29 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[4] { val27, val27, val27, val27 }, (object)ball_TongJi_View);
		object obj = (object)val29;
		val28.Add(typeFromHandle, (object)val29);
		val28.Add(typeof(IReferenceProvider), obj);
		val28.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val28);
		val2.Source = source;
		val2.Path = "BallModel";
		XamlServiceProvider val30 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val31 = new XmlNamespaceResolver();
		val31.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val31.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val31.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val31.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val31.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val30.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val31, typeof(Ball_TongJi_View).Assembly));
		BindingBase val32 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val30);
		((BindableObject)val26).SetBinding(BindableObject.BindingContextProperty, val32);
		val3.Phone = "30";
		val3.Default = "50";
		XamlServiceProvider val33 = new XamlServiceProvider();
		val33.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val26, (object)VisualElement.WidthRequestProperty));
		val33.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(9, 75)));
		object obj2 = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val33);
		((BindableObject)val26).SetValue(VisualElement.WidthRequestProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
		val4.Phone = "30";
		val4.Default = "50";
		XamlServiceProvider val34 = new XamlServiceProvider();
		val34.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val26, (object)VisualElement.HeightRequestProperty));
		val34.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(9, 112)));
		object obj3 = ((IMarkupExtension)val4).ProvideValue((IServiceProvider)val34);
		((BindableObject)val26).SetValue(VisualElement.HeightRequestProperty, (obj3 == null || !typeof(BindingBase).IsAssignableFrom(obj3.GetType())) ? ((object)(double)obj3) : obj3);
		((BindableObject)val26).SetValue(View.MarginProperty, (object)new Thickness(2.0));
		val6.Tapped += ball_TongJi_View.TapGestureRecognizer_Tapped;
		XamlServiceProvider val35 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val36 = new XmlNamespaceResolver();
		val36.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val36.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val36.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val36.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val36.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val35.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val36, typeof(Ball_TongJi_View).Assembly));
		BindingBase val37 = ((IMarkupExtension<BindingBase>)(object)val5).ProvideValue((IServiceProvider)val35);
		((BindableObject)val6).SetBinding(TapGestureRecognizer.CommandParameterProperty, val37);
		((View)val26).GestureRecognizers.Add((IGestureRecognizer)(object)val6);
		val7.Default = "5";
		val7.Phone = "2";
		XamlServiceProvider val38 = new XamlServiceProvider();
		val38.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val18, (object)View.MarginProperty));
		val38.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(13, 19)));
		object obj4 = ((IMarkupExtension)val7).ProvideValue((IServiceProvider)val38);
		((BindableObject)val18).SetValue(View.MarginProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(Thickness)obj4) : obj4);
		val8.Key = "MyBallRgbToColorConverter";
		StaticResourceExtension val39 = new StaticResourceExtension
		{
			Key = "MyBallRgbToColorConverter"
		};
		XamlServiceProvider val40 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 5];
		array2[0] = val9;
		array2[1] = val12;
		array2[2] = val18;
		array2[3] = val26;
		array2[4] = ball_TongJi_View;
		SimpleValueTargetProvider val41 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[6] { val27, val27, val27, val27, val27, val27 }, (object)ball_TongJi_View);
		object obj5 = (object)val41;
		val40.Add(typeFromHandle4, (object)val41);
		val40.Add(typeof(IReferenceProvider), obj5);
		val40.Add(typeof(IRootObjectProvider), obj5);
		val40.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(14, 22)));
		object converter = val39.ProvideValue((IServiceProvider)val40);
		val9.Converter = (IValueConverter)converter;
		val9.Path = "Rgb";
		XamlServiceProvider val42 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val43 = new XmlNamespaceResolver();
		val43.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val43.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val43.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val43.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val43.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val42.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val43, typeof(Ball_TongJi_View).Assembly));
		BindingBase val44 = ((IMarkupExtension<BindingBase>)(object)val9).ProvideValue((IServiceProvider)val42);
		((BindableObject)val12).SetBinding(Shape.FillProperty, val44);
		val10.Key = "IsEqualConverter";
		StaticResourceExtension val45 = new StaticResourceExtension
		{
			Key = "IsEqualConverter"
		};
		XamlServiceProvider val46 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 5];
		array3[0] = val11;
		array3[1] = val12;
		array3[2] = val18;
		array3[3] = val26;
		array3[4] = ball_TongJi_View;
		SimpleValueTargetProvider val47 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[6] { val27, val27, val27, val27, val27, val27 }, (object)ball_TongJi_View);
		object obj6 = (object)val47;
		val46.Add(typeFromHandle6, (object)val47);
		val46.Add(typeof(IReferenceProvider), obj6);
		val46.Add(typeof(IRootObjectProvider), obj6);
		val46.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(14, 99)));
		object converter2 = val45.ProvideValue((IServiceProvider)val46);
		val11.Converter = (IValueConverter)converter2;
		val11.ConverterParameter = toolThemeEnum;
		val11.Source = instance;
		val11.Path = "AppTheme";
		XamlServiceProvider val48 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val49 = new XmlNamespaceResolver();
		val49.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val49.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val49.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val49.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val49.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val48.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val49, typeof(Ball_TongJi_View).Assembly));
		BindingBase val50 = ((IMarkupExtension<BindingBase>)(object)val11).ProvideValue((IServiceProvider)val48);
		((BindableObject)val12).SetBinding(VisualElement.IsVisibleProperty, val50);
		((Layout)val18).Children.Add((IView)(object)val12);
		val13.Key = "MyRgbToBallSkinConverter";
		StaticResourceExtension val51 = new StaticResourceExtension
		{
			Key = "MyRgbToBallSkinConverter"
		};
		XamlServiceProvider val52 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 5];
		array4[0] = val14;
		array4[1] = val17;
		array4[2] = val18;
		array4[3] = val26;
		array4[4] = ball_TongJi_View;
		SimpleValueTargetProvider val53 = new SimpleValueTargetProvider(array4, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[6] { val27, val27, val27, val27, val27, val27 }, (object)ball_TongJi_View);
		object obj7 = (object)val53;
		val52.Add(typeFromHandle8, (object)val53);
		val52.Add(typeof(IReferenceProvider), obj7);
		val52.Add(typeof(IRootObjectProvider), obj7);
		val52.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(15, 20)));
		object converter3 = val51.ProvideValue((IServiceProvider)val52);
		val14.Converter = (IValueConverter)converter3;
		val14.Path = "Rgb";
		XamlServiceProvider val54 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val55 = new XmlNamespaceResolver();
		val55.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val55.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val55.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val55.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val55.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val54.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val55, typeof(Ball_TongJi_View).Assembly));
		BindingBase val56 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val54);
		((BindableObject)val17).SetBinding(Image.SourceProperty, val56);
		val15.Key = "IsEqualConverter";
		StaticResourceExtension val57 = new StaticResourceExtension
		{
			Key = "IsEqualConverter"
		};
		XamlServiceProvider val58 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array5 = new object[0 + 5];
		array5[0] = val16;
		array5[1] = val17;
		array5[2] = val18;
		array5[3] = val26;
		array5[4] = ball_TongJi_View;
		SimpleValueTargetProvider val59 = new SimpleValueTargetProvider(array5, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[6] { val27, val27, val27, val27, val27, val27 }, (object)ball_TongJi_View);
		object obj8 = (object)val59;
		val58.Add(typeFromHandle10, (object)val59);
		val58.Add(typeof(IReferenceProvider), obj8);
		val58.Add(typeof(IRootObjectProvider), obj8);
		val58.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(15, 99)));
		object converter4 = val57.ProvideValue((IServiceProvider)val58);
		val16.Converter = (IValueConverter)converter4;
		val16.ConverterParameter = toolThemeEnum2;
		val16.Source = instance2;
		val16.Path = "AppTheme";
		XamlServiceProvider val60 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val61 = new XmlNamespaceResolver();
		val61.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val61.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val61.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val61.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val61.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val60.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val61, typeof(Ball_TongJi_View).Assembly));
		BindingBase val62 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val60);
		((BindableObject)val17).SetBinding(VisualElement.IsVisibleProperty, val62);
		((BindableObject)val17).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((Layout)val18).Children.Add((IView)(object)val17);
		((Layout)val26).Children.Add((IView)(object)val18);
		val19.Path = "NumStr";
		XamlServiceProvider val63 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val64 = new XmlNamespaceResolver();
		val64.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val64.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val64.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val64.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val64.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val63.Add(typeFromHandle12, (object)new XamlTypeResolver((IXmlNamespaceResolver)val64, typeof(Ball_TongJi_View).Assembly));
		BindingBase val65 = ((IMarkupExtension<BindingBase>)(object)val19).ProvideValue((IServiceProvider)val63);
		((BindableObject)val25).SetBinding(Label.TextProperty, val65);
		((BindableObject)val25).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		val20.Phone = "13";
		val20.Default = "24";
		XamlServiceProvider val66 = new XamlServiceProvider();
		val66.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val25, (object)Label.FontSizeProperty));
		val66.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(18, 68)));
		object obj9 = ((IMarkupExtension)val20).ProvideValue((IServiceProvider)val66);
		((BindableObject)val25).SetValue(Label.FontSizeProperty, (obj9 == null || !typeof(BindingBase).IsAssignableFrom(obj9.GetType())) ? ((object)(double)obj9) : obj9);
		((BindableObject)val25).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val25).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		val21.Key = "MyBallLabelColorMultiConverter";
		StaticResourceExtension val67 = new StaticResourceExtension
		{
			Key = "MyBallLabelColorMultiConverter"
		};
		XamlServiceProvider val68 = new XamlServiceProvider();
		Type? typeFromHandle13 = typeof(IProvideValueTarget);
		object[] array6 = new object[0 + 4];
		array6[0] = val24;
		array6[1] = val25;
		array6[2] = val26;
		array6[3] = ball_TongJi_View;
		SimpleValueTargetProvider val69 = new SimpleValueTargetProvider(array6, (object)typeof(MultiBinding).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val27, val27, val27, val27, val27 }, (object)ball_TongJi_View);
		object obj10 = (object)val69;
		val68.Add(typeFromHandle13, (object)val69);
		val68.Add(typeof(IReferenceProvider), obj10);
		val68.Add(typeof(IRootObjectProvider), obj10);
		val68.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(20, 31)));
		object converter5 = val67.ProvideValue((IServiceProvider)val68);
		val24.Converter = (IMultiValueConverter)converter5;
		val24.ConverterParameter = toolModeEnum;
		val22.Path = "Selected";
		XamlServiceProvider val70 = new XamlServiceProvider();
		Type? typeFromHandle14 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val71 = new XmlNamespaceResolver();
		val71.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val71.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val71.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val71.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val71.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val70.Add(typeFromHandle14, (object)new XamlTypeResolver((IXmlNamespaceResolver)val71, typeof(Ball_TongJi_View).Assembly));
		BindingBase item = ((IMarkupExtension<BindingBase>)(object)val22).ProvideValue((IServiceProvider)val70);
		val24.Bindings.Add(item);
		val23.Path = "AppTheme";
		val23.Source = instance3;
		XamlServiceProvider val72 = new XamlServiceProvider();
		Type? typeFromHandle15 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val73 = new XmlNamespaceResolver();
		val73.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val73.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val73.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val73.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool");
		val73.Add("tmToolEnums", "clr-namespace:QFApp.Services.HeCai.mvcs.model.enums.tm_tool");
		val72.Add(typeFromHandle15, (object)new XamlTypeResolver((IXmlNamespaceResolver)val73, typeof(Ball_TongJi_View).Assembly));
		BindingBase item2 = ((IMarkupExtension<BindingBase>)(object)val23).ProvideValue((IServiceProvider)val72);
		val24.Bindings.Add(item2);
		((BindableObject)val25).SetBinding(Label.TextColorProperty, (BindingBase)(object)val24);
		((Layout)val26).Children.Add((IView)(object)val25);
		((BindableObject)ball_TongJi_View).SetValue(ContentView.ContentProperty, (object)val26);
	}
}
