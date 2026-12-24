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
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\ZodiacView_TiaoMa.xaml")]
public class ZodiacView_TiaoMa : ContentView
{
	public static readonly BindableProperty ZodiacModelProperty = BindableProperty.Create("ZodiacModel", typeof(SelectedInfo<CategoryEnum>), typeof(ZodiacView_TiaoMa), (object)new SelectedInfo<CategoryEnum>(), (BindingMode)1);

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

	public ZodiacView_TiaoMa()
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
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Expected Obj, but got Unknown
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected Obj, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Expected Obj, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected Obj, but got Unknown
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_0127: Unknown result type (might be due to invalid IL or missing references)
		//IL_012c: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Expected Obj, but got Unknown
		//IL_0134: Expected Obj, but got Unknown
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Expected Obj, but got Unknown
		//IL_01ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0207: Expected Obj, but got Unknown
		//IL_0202: Unknown result type (might be due to invalid IL or missing references)
		//IL_020c: Expected Obj, but got Unknown
		//IL_0211: Expected Obj, but got Unknown
		//IL_0249: Unknown result type (might be due to invalid IL or missing references)
		//IL_024e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_025e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c2: Expected Obj, but got Unknown
		//IL_02c7: Expected Obj, but got Unknown
		//IL_02c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Expected Obj, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0309: Expected Obj, but got Unknown
		//IL_030e: Expected Obj, but got Unknown
		//IL_0327: Unknown result type (might be due to invalid IL or missing references)
		//IL_032c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0337: Unknown result type (might be due to invalid IL or missing references)
		//IL_033c: Unknown result type (might be due to invalid IL or missing references)
		//IL_034c: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0380: Expected Obj, but got Unknown
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0385: Expected Obj, but got Unknown
		//IL_038a: Expected Obj, but got Unknown
		//IL_03b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_03db: Unknown result type (might be due to invalid IL or missing references)
		//IL_03eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected Obj, but got Unknown
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Expected Obj, but got Unknown
		//IL_0419: Expected Obj, but got Unknown
		//IL_0444: Unknown result type (might be due to invalid IL or missing references)
		//IL_044e: Expected Obj, but got Unknown
		//IL_0468: Unknown result type (might be due to invalid IL or missing references)
		//IL_046d: Unknown result type (might be due to invalid IL or missing references)
		//IL_047f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0489: Expected Obj, but got Unknown
		//IL_0489: Unknown result type (might be due to invalid IL or missing references)
		//IL_0498: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a2: Expected Obj, but got Unknown
		//IL_049d: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a7: Expected Obj, but got Unknown
		//IL_04ac: Expected Obj, but got Unknown
		//IL_0501: Unknown result type (might be due to invalid IL or missing references)
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0542: Unknown result type (might be due to invalid IL or missing references)
		//IL_0547: Unknown result type (might be due to invalid IL or missing references)
		//IL_0552: Unknown result type (might be due to invalid IL or missing references)
		//IL_0557: Unknown result type (might be due to invalid IL or missing references)
		//IL_0567: Unknown result type (might be due to invalid IL or missing references)
		//IL_0577: Unknown result type (might be due to invalid IL or missing references)
		//IL_059b: Expected Obj, but got Unknown
		//IL_0596: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Expected Obj, but got Unknown
		//IL_05a5: Expected Obj, but got Unknown
		//IL_05f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_061b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0620: Unknown result type (might be due to invalid IL or missing references)
		//IL_062b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0630: Unknown result type (might be due to invalid IL or missing references)
		//IL_0640: Unknown result type (might be due to invalid IL or missing references)
		//IL_0650: Unknown result type (might be due to invalid IL or missing references)
		//IL_0674: Expected Obj, but got Unknown
		//IL_066f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0679: Expected Obj, but got Unknown
		//IL_067e: Expected Obj, but got Unknown
		//IL_06c9: Unknown result type (might be due to invalid IL or missing references)
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		TapGestureRecognizer val3 = new TapGestureRecognizer();
		StaticResourceExtension val4 = new StaticResourceExtension();
		BindingExtension val5 = new BindingExtension();
		BoxView val6 = new BoxView();
		BindingExtension val7 = new BindingExtension();
		OnIdiomExtension val8 = new OnIdiomExtension();
		Label val9 = new Label();
		BindingExtension val10 = new BindingExtension();
		Ellipse val11 = new Ellipse();
		BindingExtension val12 = new BindingExtension();
		Ellipse val13 = new Ellipse();
		Grid val14 = new Grid();
		ZodiacView_TiaoMa zodiacView_TiaoMa;
		NameScope val15 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(zodiacView_TiaoMa = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)zodiacView_TiaoMa, (INameScope)(object)val15);
		((INameScope)val15).RegisterName("me", (object)zodiacView_TiaoMa);
		if (((Element)zodiacView_TiaoMa).StyleId == null)
		{
			((Element)zodiacView_TiaoMa).StyleId = "me";
		}
		((Element)val14).transientNamescope = (INameScope)(object)val15;
		((Element)val3).transientNamescope = (INameScope)(object)val15;
		((Element)val6).transientNamescope = (INameScope)(object)val15;
		((Element)val9).transientNamescope = (INameScope)(object)val15;
		((Element)val11).transientNamescope = (INameScope)(object)val15;
		((Element)val13).transientNamescope = (INameScope)(object)val15;
		me = (ContentView)(object)zodiacView_TiaoMa;
		val.Name = "me";
		XamlServiceProvider val16 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val14;
		array[1] = zodiacView_TiaoMa;
		SimpleValueTargetProvider val17 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val15, val15, val15 }, (object)zodiacView_TiaoMa);
		object obj = (object)val17;
		val16.Add(typeFromHandle, (object)val17);
		val16.Add(typeof(IReferenceProvider), obj);
		val16.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val16);
		((BindableObject)val14).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		val3.Tapped += zodiacView_TiaoMa.TapGestureRecognizer_Tapped;
		val2.Path = "ZodiacModel";
		XamlServiceProvider val18 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val19 = new XmlNamespaceResolver();
		val19.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val19.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val19.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val18.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val19, typeof(ZodiacView_TiaoMa).Assembly));
		BindingBase val20 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val18);
		((BindableObject)val3).SetBinding(TapGestureRecognizer.CommandParameterProperty, val20);
		((View)val14).GestureRecognizers.Add((IGestureRecognizer)(object)val3);
		((BindableObject)val6).SetValue(VisualElement.BackgroundProperty, (object)Brush.IndianRed);
		val4.Key = "MySelectedToAlpha";
		StaticResourceExtension val21 = new StaticResourceExtension
		{
			Key = "MySelectedToAlpha"
		};
		XamlServiceProvider val22 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = val5;
		array2[1] = val6;
		array2[2] = val14;
		array2[3] = zodiacView_TiaoMa;
		SimpleValueTargetProvider val23 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val15, val15, val15, val15, val15 }, (object)zodiacView_TiaoMa);
		object obj3 = (object)val23;
		val22.Add(typeFromHandle3, (object)val23);
		val22.Add(typeof(IReferenceProvider), obj3);
		val22.Add(typeof(IRootObjectProvider), obj3);
		val22.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(12, 42)));
		object converter = val21.ProvideValue((IServiceProvider)val22);
		val5.Converter = (IValueConverter)converter;
		val5.Path = "ZodiacModel.Selected";
		XamlServiceProvider val24 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val25 = new XmlNamespaceResolver();
		val25.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val25.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val25.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val24.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val25, typeof(ZodiacView_TiaoMa).Assembly));
		BindingBase val26 = ((IMarkupExtension<BindingBase>)(object)val5).ProvideValue((IServiceProvider)val24);
		((BindableObject)val6).SetBinding(VisualElement.OpacityProperty, val26);
		((Layout)val14).Children.Add((IView)(object)val6);
		val7.Path = "ZodiacModel.Label";
		XamlServiceProvider val27 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val28 = new XmlNamespaceResolver();
		val28.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val28.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val28.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val27.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val28, typeof(ZodiacView_TiaoMa).Assembly));
		BindingBase val29 = ((IMarkupExtension<BindingBase>)(object)val7).ProvideValue((IServiceProvider)val27);
		((BindableObject)val9).SetBinding(Label.TextProperty, val29);
		((BindableObject)val9).SetValue(Label.TextColorProperty, (object)new Color(246f / 255f, 246f / 255f, 246f / 255f, 1f));
		val8.Phone = "12";
		val8.Default = "20";
		XamlServiceProvider val30 = new XamlServiceProvider();
		val30.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val9, (object)Label.FontSizeProperty));
		val30.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(14, 74)));
		object obj4 = ((IMarkupExtension)val8).ProvideValue((IServiceProvider)val30);
		((BindableObject)val9).SetValue(Label.FontSizeProperty, (obj4 == null || !typeof(BindingBase).IsAssignableFrom(obj4.GetType())) ? ((object)(double)obj4) : obj4);
		((BindableObject)val9).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val9).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val9).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val14).Children.Add((IView)(object)val9);
		val10.Path = "ZodiacModel.IsOutCode";
		XamlServiceProvider val31 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val32 = new XmlNamespaceResolver();
		val32.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val32.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val32.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val31.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val32, typeof(ZodiacView_TiaoMa).Assembly));
		BindingBase val33 = ((IMarkupExtension<BindingBase>)(object)val10).ProvideValue((IServiceProvider)val31);
		((BindableObject)val11).SetBinding(VisualElement.IsVisibleProperty, val33);
		((BindableObject)val11).SetValue(Shape.StrokeProperty, (object)Brush.Yellow);
		((BindableObject)val11).SetValue(Shape.StrokeThicknessProperty, (object)1.0);
		((BindableObject)val11).SetValue(View.MarginProperty, (object)new Thickness(2.0));
		((Layout)val14).Children.Add((IView)(object)val11);
		val12.Path = "ZodiacModel.IsKillCode";
		XamlServiceProvider val34 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val35 = new XmlNamespaceResolver();
		val35.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val35.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val35.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val34.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val35, typeof(ZodiacView_TiaoMa).Assembly));
		BindingBase val36 = ((IMarkupExtension<BindingBase>)(object)val12).ProvideValue((IServiceProvider)val34);
		((BindableObject)val13).SetBinding(VisualElement.IsVisibleProperty, val36);
		((BindableObject)val13).SetValue(Shape.StrokeProperty, (object)Brush.Red);
		((BindableObject)val13).SetValue(Shape.StrokeThicknessProperty, (object)1.0);
		((BindableObject)val13).SetValue(View.MarginProperty, (object)new Thickness(2.0));
		((Layout)val14).Children.Add((IView)(object)val13);
		((BindableObject)zodiacView_TiaoMa).SetValue(ContentView.ContentProperty, (object)val14);
	}
}
