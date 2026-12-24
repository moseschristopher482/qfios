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
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model;

namespace QFApp.Services.HeCai.mvcs.view.componts.tm_tool;

[XamlFilePath("mvcs\\view\\componts\\tm_tool\\Ball_SaiXuan_View.xaml")]
public class Ball_SaiXuan_View : ContentView
{
	public static readonly BindableProperty BallModelProperty = BindableProperty.Create("BallModel", typeof(Ball), typeof(Ball_SaiXuan_View), (object)new Ball(), (BindingMode)1);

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

	public Ball_SaiXuan_View()
	{
		InitializeComponent();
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
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Expected Obj, but got Unknown
		//IL_0149: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Expected Obj, but got Unknown
		//IL_0188: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e1: Expected Obj, but got Unknown
		//IL_01dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e6: Expected Obj, but got Unknown
		//IL_01eb: Expected Obj, but got Unknown
		//IL_0212: Unknown result type (might be due to invalid IL or missing references)
		//IL_0217: Unknown result type (might be due to invalid IL or missing references)
		//IL_0229: Unknown result type (might be due to invalid IL or missing references)
		//IL_0233: Expected Obj, but got Unknown
		//IL_0233: Unknown result type (might be due to invalid IL or missing references)
		//IL_0242: Unknown result type (might be due to invalid IL or missing references)
		//IL_024c: Expected Obj, but got Unknown
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_0251: Expected Obj, but got Unknown
		//IL_0256: Expected Obj, but got Unknown
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ca: Expected Obj, but got Unknown
		//IL_02ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e3: Expected Obj, but got Unknown
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e8: Expected Obj, but got Unknown
		//IL_02ed: Expected Obj, but got Unknown
		//IL_0339: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		//IL_0364: Unknown result type (might be due to invalid IL or missing references)
		//IL_0369: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected Obj, but got Unknown
		//IL_03d2: Expected Obj, but got Unknown
		//IL_03d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_03e4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0405: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Expected Obj, but got Unknown
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0414: Expected Obj, but got Unknown
		//IL_0419: Expected Obj, but got Unknown
		//IL_0432: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0442: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_0457: Unknown result type (might be due to invalid IL or missing references)
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_048b: Expected Obj, but got Unknown
		//IL_0486: Unknown result type (might be due to invalid IL or missing references)
		//IL_0490: Expected Obj, but got Unknown
		//IL_0495: Expected Obj, but got Unknown
		//IL_04b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0507: Unknown result type (might be due to invalid IL or missing references)
		//IL_052b: Expected Obj, but got Unknown
		//IL_0526: Unknown result type (might be due to invalid IL or missing references)
		//IL_0530: Expected Obj, but got Unknown
		//IL_0535: Expected Obj, but got Unknown
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0578: Expected Obj, but got Unknown
		//IL_0584: Unknown result type (might be due to invalid IL or missing references)
		//IL_0589: Unknown result type (might be due to invalid IL or missing references)
		//IL_0594: Unknown result type (might be due to invalid IL or missing references)
		//IL_0599: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fd: Expected Obj, but got Unknown
		//IL_0602: Expected Obj, but got Unknown
		//IL_0602: Unknown result type (might be due to invalid IL or missing references)
		//IL_0614: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_0635: Unknown result type (might be due to invalid IL or missing references)
		//IL_063f: Expected Obj, but got Unknown
		//IL_063a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0644: Expected Obj, but got Unknown
		//IL_0649: Expected Obj, but got Unknown
		//IL_0662: Unknown result type (might be due to invalid IL or missing references)
		//IL_0667: Unknown result type (might be due to invalid IL or missing references)
		//IL_0672: Unknown result type (might be due to invalid IL or missing references)
		//IL_0677: Unknown result type (might be due to invalid IL or missing references)
		//IL_0687: Unknown result type (might be due to invalid IL or missing references)
		//IL_0697: Unknown result type (might be due to invalid IL or missing references)
		//IL_06bb: Expected Obj, but got Unknown
		//IL_06b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_06c0: Expected Obj, but got Unknown
		//IL_06c5: Expected Obj, but got Unknown
		//IL_06e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0708: Unknown result type (might be due to invalid IL or missing references)
		//IL_0718: Unknown result type (might be due to invalid IL or missing references)
		//IL_073c: Expected Obj, but got Unknown
		//IL_0737: Unknown result type (might be due to invalid IL or missing references)
		//IL_0741: Expected Obj, but got Unknown
		//IL_0746: Expected Obj, but got Unknown
		//IL_0789: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_0815: Unknown result type (might be due to invalid IL or missing references)
		//IL_0820: Unknown result type (might be due to invalid IL or missing references)
		//IL_0825: Unknown result type (might be due to invalid IL or missing references)
		//IL_0835: Unknown result type (might be due to invalid IL or missing references)
		//IL_0845: Unknown result type (might be due to invalid IL or missing references)
		//IL_0869: Expected Obj, but got Unknown
		//IL_0864: Unknown result type (might be due to invalid IL or missing references)
		//IL_086e: Expected Obj, but got Unknown
		//IL_0873: Expected Obj, but got Unknown
		//IL_0891: Unknown result type (might be due to invalid IL or missing references)
		//IL_0896: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_08a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ea: Expected Obj, but got Unknown
		//IL_08e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_08ef: Expected Obj, but got Unknown
		//IL_08f4: Expected Obj, but got Unknown
		//IL_091f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0929: Expected Obj, but got Unknown
		//IL_094a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0984: Unknown result type (might be due to invalid IL or missing references)
		//IL_09ac: Unknown result type (might be due to invalid IL or missing references)
		ReferenceExtension val = new ReferenceExtension();
		BindingExtension val2 = new BindingExtension();
		OnIdiomExtension val3 = new OnIdiomExtension();
		OnIdiomExtension val4 = new OnIdiomExtension();
		StaticResourceExtension val5 = new StaticResourceExtension();
		BindingExtension val6 = new BindingExtension();
		BindingExtension val7 = new BindingExtension();
		Ellipse val8 = new Ellipse();
		StaticResourceExtension val9 = new StaticResourceExtension();
		BindingExtension val10 = new BindingExtension();
		BindingExtension val11 = new BindingExtension();
		Label val12 = new Label();
		BindingExtension val13 = new BindingExtension();
		BindingExtension val14 = new BindingExtension();
		Label val15 = new Label();
		Grid val16 = new Grid();
		Ball_SaiXuan_View ball_SaiXuan_View;
		NameScope val17 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(ball_SaiXuan_View = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)ball_SaiXuan_View, (INameScope)(object)val17);
		((INameScope)val17).RegisterName("me", (object)ball_SaiXuan_View);
		if (((Element)ball_SaiXuan_View).StyleId == null)
		{
			((Element)ball_SaiXuan_View).StyleId = "me";
		}
		((Element)val16).transientNamescope = (INameScope)(object)val17;
		((Element)val8).transientNamescope = (INameScope)(object)val17;
		((Element)val12).transientNamescope = (INameScope)(object)val17;
		((Element)val15).transientNamescope = (INameScope)(object)val17;
		me = (ContentView)(object)ball_SaiXuan_View;
		val.Name = "me";
		XamlServiceProvider val18 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 3];
		array[0] = val2;
		array[1] = val16;
		array[2] = ball_SaiXuan_View;
		SimpleValueTargetProvider val19 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[4] { val17, val17, val17, val17 }, (object)ball_SaiXuan_View);
		object obj = (object)val19;
		val18.Add(typeFromHandle, (object)val19);
		val18.Add(typeof(IReferenceProvider), obj);
		val18.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val18);
		val2.Source = source;
		val2.Path = "BallModel";
		XamlServiceProvider val20 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val21 = new XmlNamespaceResolver();
		val21.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val21.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val21.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val20.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val21, typeof(Ball_SaiXuan_View).Assembly));
		BindingBase val22 = ((IMarkupExtension<BindingBase>)(object)val2).ProvideValue((IServiceProvider)val20);
		((BindableObject)val16).SetBinding(BindableObject.BindingContextProperty, val22);
		val3.Phone = "30";
		val3.Default = "50";
		XamlServiceProvider val23 = new XamlServiceProvider();
		val23.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val16, (object)VisualElement.WidthRequestProperty));
		val23.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(9, 73)));
		object obj2 = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val23);
		((BindableObject)val16).SetValue(VisualElement.WidthRequestProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(double)obj2) : obj2);
		val4.Phone = "30";
		val4.Default = "50";
		XamlServiceProvider val24 = new XamlServiceProvider();
		val24.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val16, (object)VisualElement.HeightRequestProperty));
		val24.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(9, 110)));
		object obj3 = ((IMarkupExtension)val4).ProvideValue((IServiceProvider)val24);
		((BindableObject)val16).SetValue(VisualElement.HeightRequestProperty, (obj3 == null || !typeof(BindingBase).IsAssignableFrom(obj3.GetType())) ? ((object)(double)obj3) : obj3);
		((BindableObject)val16).SetValue(View.MarginProperty, (object)new Thickness(2.0));
		val5.Key = "MyBallRgbToColorConverter";
		StaticResourceExtension val25 = new StaticResourceExtension
		{
			Key = "MyBallRgbToColorConverter"
		};
		XamlServiceProvider val26 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 4];
		array2[0] = val6;
		array2[1] = val8;
		array2[2] = val16;
		array2[3] = ball_SaiXuan_View;
		SimpleValueTargetProvider val27 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val17, val17, val17, val17, val17 }, (object)ball_SaiXuan_View);
		object obj4 = (object)val27;
		val26.Add(typeFromHandle3, (object)val27);
		val26.Add(typeof(IReferenceProvider), obj4);
		val26.Add(typeof(IRootObjectProvider), obj4);
		val26.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(11, 18)));
		object converter = val25.ProvideValue((IServiceProvider)val26);
		val6.Converter = (IValueConverter)converter;
		val6.Path = "Rgb";
		XamlServiceProvider val28 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val29 = new XmlNamespaceResolver();
		val29.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val29.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val29.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val28.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val29, typeof(Ball_SaiXuan_View).Assembly));
		BindingBase val30 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val28);
		((BindableObject)val8).SetBinding(Shape.FillProperty, val30);
		((BindableObject)val8).SetValue(View.MarginProperty, (object)new Thickness(1.0));
		val7.Path = "Selected";
		XamlServiceProvider val31 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val32 = new XmlNamespaceResolver();
		val32.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val32.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val32.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val31.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val32, typeof(Ball_SaiXuan_View).Assembly));
		BindingBase val33 = ((IMarkupExtension<BindingBase>)(object)val7).ProvideValue((IServiceProvider)val31);
		((BindableObject)val8).SetBinding(VisualElement.IsVisibleProperty, val33);
		((Layout)val16).Children.Add((IView)(object)val8);
		((BindableObject)val12).SetValue(Label.TextColorProperty, (object)new Color(1f, 1f, 1f, 0.8f));
		val9.Key = "MySelectedToAlpha";
		StaticResourceExtension val34 = new StaticResourceExtension
		{
			Key = "MySelectedToAlpha"
		};
		XamlServiceProvider val35 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 4];
		array3[0] = val10;
		array3[1] = val12;
		array3[2] = val16;
		array3[3] = ball_SaiXuan_View;
		SimpleValueTargetProvider val36 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Converter"), (INameScope[])(object)new NameScope[5] { val17, val17, val17, val17, val17 }, (object)ball_SaiXuan_View);
		object obj5 = (object)val36;
		val35.Add(typeFromHandle6, (object)val36);
		val35.Add(typeof(IReferenceProvider), obj5);
		val35.Add(typeof(IRootObjectProvider), obj5);
		val35.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(13, 9)));
		object converter2 = val34.ProvideValue((IServiceProvider)val35);
		val10.Converter = (IValueConverter)converter2;
		val10.Path = "Selected";
		XamlServiceProvider val37 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val38 = new XmlNamespaceResolver();
		val38.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val38.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val38.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val37.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val38, typeof(Ball_SaiXuan_View).Assembly));
		BindingBase val39 = ((IMarkupExtension<BindingBase>)(object)val10).ProvideValue((IServiceProvider)val37);
		((BindableObject)val12).SetBinding(VisualElement.OpacityProperty, val39);
		val11.Path = "NumStr";
		XamlServiceProvider val40 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val41 = new XmlNamespaceResolver();
		val41.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val41.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val41.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val40.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val41, typeof(Ball_SaiXuan_View).Assembly));
		BindingBase val42 = ((IMarkupExtension<BindingBase>)(object)val11).ProvideValue((IServiceProvider)val40);
		((BindableObject)val12).SetBinding(Label.TextProperty, val42);
		((BindableObject)val12).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		((BindableObject)val12).SetValue(Label.FontSizeProperty, (object)12.0);
		((BindableObject)val12).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val12).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val12).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 0.0, 8.0));
		((Layout)val16).Children.Add((IView)(object)val12);
		val13.StringFormat = "{0}次";
		val13.Path = "CompontNBum";
		XamlServiceProvider val43 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val44 = new XmlNamespaceResolver();
		val44.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val44.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val44.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val43.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val44, typeof(Ball_SaiXuan_View).Assembly));
		BindingBase val45 = ((IMarkupExtension<BindingBase>)(object)val13).ProvideValue((IServiceProvider)val43);
		((BindableObject)val15).SetBinding(Label.TextProperty, val45);
		val14.Path = "Selected";
		XamlServiceProvider val46 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val47 = new XmlNamespaceResolver();
		val47.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val47.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val47.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val46.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val47, typeof(Ball_SaiXuan_View).Assembly));
		BindingBase val48 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val46);
		((BindableObject)val15).SetBinding(VisualElement.IsVisibleProperty, val48);
		((BindableObject)val15).SetValue(Label.TextColorProperty, (object)new Color(1f, 1f, 1f, 0.8f));
		((BindableObject)val15).SetValue(Label.FontSizeProperty, (object)6.0);
		((BindableObject)val15).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val15).SetValue(View.MarginProperty, (object)new Thickness(0.0, 16.0, 0.0, 0.0));
		((BindableObject)val15).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)1);
		((BindableObject)val15).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val16).Children.Add((IView)(object)val15);
		((BindableObject)ball_SaiXuan_View).SetValue(ContentView.ContentProperty, (object)val16);
	}
}
