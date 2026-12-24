using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Xml;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\ZodiacView_SaiXuan.xaml")]
public class ZodiacView_SaiXuan : ContentView
{
	public static readonly BindableProperty ZodiacModelProperty = BindableProperty.Create("ZodiacModel", typeof(SelectedInfo<CategoryEnum>), typeof(ZodiacView_SaiXuan), (object)new SelectedInfo<CategoryEnum>(), (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	public SelectedInfo<CategoryEnum> ZodiacModel
	{
		get
		{
			return (SelectedInfo<CategoryEnum>)GetValue(ZodiacModelProperty);
		}
		set
		{
			if (value != null)
			{
				SetValue(ZodiacModelProperty, (object)value);
			}
		}
	}

	public ZodiacView_SaiXuan()
	{
		InitializeComponent();
	}

	private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
		if (e.Parameter is SelectedInfo<CategoryEnum> selectedInfo)
		{
			selectedInfo.Selected = !selectedInfo.Selected;
			TiaoMaModeController.Instance.ComputeBalls();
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
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Expected Obj, but got Unknown
		//IL_0106: Expected Obj, but got Unknown
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_0185: Unknown result type (might be due to invalid IL or missing references)
		//IL_0190: Unknown result type (might be due to invalid IL or missing references)
		//IL_0195: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Expected Obj, but got Unknown
		//IL_01d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Expected Obj, but got Unknown
		//IL_01e3: Expected Obj, but got Unknown
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0220: Unknown result type (might be due to invalid IL or missing references)
		//IL_022b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0230: Unknown result type (might be due to invalid IL or missing references)
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0294: Expected Obj, but got Unknown
		//IL_0299: Expected Obj, but got Unknown
		//IL_0299: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d6: Expected Obj, but got Unknown
		//IL_02d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02db: Expected Obj, but got Unknown
		//IL_02e0: Expected Obj, but got Unknown
		//IL_02f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Unknown result type (might be due to invalid IL or missing references)
		//IL_030e: Unknown result type (might be due to invalid IL or missing references)
		//IL_031e: Unknown result type (might be due to invalid IL or missing references)
		//IL_032e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0352: Expected Obj, but got Unknown
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0357: Expected Obj, but got Unknown
		//IL_035c: Expected Obj, but got Unknown
		//IL_0388: Unknown result type (might be due to invalid IL or missing references)
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_039d: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e1: Expected Obj, but got Unknown
		//IL_03dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e6: Expected Obj, but got Unknown
		//IL_03eb: Expected Obj, but got Unknown
		//IL_0416: Unknown result type (might be due to invalid IL or missing references)
		//IL_0420: Expected Obj, but got Unknown
		//IL_043a: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_045b: Expected Obj, but got Unknown
		//IL_045b: Unknown result type (might be due to invalid IL or missing references)
		//IL_046a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0474: Expected Obj, but got Unknown
		//IL_046f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0479: Expected Obj, but got Unknown
		//IL_047e: Expected Obj, but got Unknown
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		TapGestureRecognizer val3 = new TapGestureRecognizer();
		StaticResourceExtension val4 = new StaticResourceExtension();
		BindingExtension val5 = new BindingExtension();
		BoxView val6 = new BoxView();
		BindingExtension val7 = new BindingExtension();
		OnIdiomExtension val8 = new OnIdiomExtension();
		Label val9 = new Label();
		Grid val10 = new Grid();
		ZodiacView_SaiXuan zodiacView_SaiXuan;
		NameScope val11 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(zodiacView_SaiXuan = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)zodiacView_SaiXuan, (INameScope)(object)val11);
		((INameScope)val11).RegisterName("me", (object)zodiacView_SaiXuan);
		if (((Element)zodiacView_SaiXuan).StyleId == null)
		{
			((Element)zodiacView_SaiXuan).StyleId = "me";
		}
		((Element)val10).transientNamescope = (INameScope)(object)val11;
		((Element)val3).transientNamescope = (INameScope)(object)val11;
		((Element)val6).transientNamescope = (INameScope)(object)val11;
		((Element)val9).transientNamescope = (INameScope)(object)val11;
		me = (ContentView)(object)zodiacView_SaiXuan;
		val.Name = "me";
		XamlServiceProvider val12 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val10;
		array[1] = zodiacView_SaiXuan;
		SimpleValueTargetProvider val13 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val11, val11, val11 }, (object)zodiacView_SaiXuan);
		object obj = (object)val13;
		val12.Add(typeFromHandle, (object)val13);
		val12.Add(typeof(IReferenceProvider), obj);
		val12.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val12);
		((BindableObject)val10).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		val3.Tapped += zodiacView_SaiXuan.TapGestureRecognizer_Tapped;
		val2.Path = "ZodiacModel";
		XamlServiceProvider val14 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val15 = new XmlNamespaceResolver();
		val15.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val15.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val15.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val14.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val15, typeof(ZodiacView_SaiXuan).Assembly));
		BindingBase val16 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val14);
		((BindableObject)val3).SetBinding(TapGestureRecognizer.CommandParameterProperty, val16);
		((View)val10).GestureRecognizers.Add((IGestureRecognizer)(object)val3);
		((BindableObject)val6).SetValue(VisualElement.BackgroundProperty, (object)Brush.IndianRed);
		val4.Key = "MySelectedToAlpha";
		StaticResourceExtension val17 = new StaticResourceExtension
		{
			Key = "MySelectedToAlpha"
		};
		XamlServiceProvider val18 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = val5;
		array2[1] = val6;
		array2[2] = val10;
		array2[3] = zodiacView_SaiXuan;
		SimpleValueTargetProvider val19 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val11, val11, val11, val11, val11 }, (object)zodiacView_SaiXuan);
		object obj3 = (object)val19;
		val18.Add(typeFromHandle3, (object)val19);
		val18.Add(typeof(IReferenceProvider), obj3);
		val18.Add(typeof(IRootObjectProvider), obj3);
		val18.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(12, 42)));
		object converter = val17.ProvideValue((IServiceProvider)val18);
		val5.Converter = (IValueConverter)converter;
		val5.Path = "ZodiacModel.Selected";
		XamlServiceProvider val20 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val21 = new XmlNamespaceResolver();
		val21.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val21.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val21.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val20.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val21, typeof(ZodiacView_SaiXuan).Assembly));
		BindingBase val22 = ((IMarkupExtension<BindingBase>)(object)val5).ProvideValue((IServiceProvider)val20);
		((BindableObject)val6).SetBinding(VisualElement.OpacityProperty, val22);
		((Layout)val10).Children.Add((IView)(object)val6);
		val7.Path = "ZodiacModel.Label";
		XamlServiceProvider val23 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val24 = new XmlNamespaceResolver();
		val24.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val24.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val24.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val23.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val24, typeof(ZodiacView_SaiXuan).Assembly));
		BindingBase val25 = ((IMarkupExtension<BindingBase>)(object)val7).ProvideValue((IServiceProvider)val23);
		((BindableObject)val9).SetBinding(Label.TextProperty, val25);
		((BindableObject)val9).SetValue(Label.TextColorProperty, (object)new Color(246f / 255f, 246f / 255f, 246f / 255f, 1f));
		val8.Phone = "14";
		val8.Default = "24";
		XamlServiceProvider val26 = new XamlServiceProvider();
		val26.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val9, (object)Label.FontSizeProperty));
		val26.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(14, 74)));
		object obj4 = ((IMarkupExtension)val8).ProvideValue((IServiceProvider)val26);
		((BindableObject)val9).SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
		((BindableObject)val9).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val9).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val9).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val10).Children.Add((IView)(object)val9);
		((BindableObject)zodiacView_SaiXuan).SetValue(ContentView.ContentProperty, (object)val10);
	}
}
