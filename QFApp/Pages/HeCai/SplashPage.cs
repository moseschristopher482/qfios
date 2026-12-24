using System;
using System.CodeDom.Compiler;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.service;
using QFApp.Services.HeCai.mvcs.view.pages.global;

namespace QFApp.Pages.HeCai;

[XamlFilePath("mvcs\\view\\pages\\SplashPage.xaml")]
public class SplashPage : SplashPageBase
{
	private bool hasRouter;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private SplashPageBase me;

	public SplashPage()
	{
		InitializeComponent();
	}

	protected override void routerMainPage()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Expected Obj, but got Unknown
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected Obj, but got Unknown
		base.t = 0u;
		if (!hasRouter)
		{
			hasRouter = true;
			// 原工程这里是把 Shell 的第一个 ShellContent 换成 MainPage（它在自己的 AppShell 里启动）。
			// 数据大师这套宿主没有 Shell（MainTabs + NavigationPage），所以这里加个空判断：
			// 统计器的启动页在本工程里不再使用，真被实例化也不至于空引用崩掉。
			if (Shell.Current != null)
			{
				Shell.Current.Items[0] = (ShellItem)(new ShellContent
				{
					ContentTemplate = new DataTemplate((Func<object>)(() => new MainPage())),
					Title = "MainPage",
					Route = "MainPage"
				});
			}
		}
	}

	protected override void loadedInit()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		loadedInit();
		AppDeviceInfoRecordService.Instance.Record(AppTypeEnum.TiaoMa, false);
		((UpgradeServiceBase)UpgradeService.Instance).Check(AppTypeEnum.TiaoMa, (IView)null);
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
		//IL_00ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Expected Obj, but got Unknown
		//IL_0104: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Expected Obj, but got Unknown
		//IL_012e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_016c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0171: Unknown result type (might be due to invalid IL or missing references)
		//IL_0174: Expected Obj, but got Unknown
		//IL_0179: Expected Obj, but got Unknown
		//IL_0179: Unknown result type (might be due to invalid IL or missing references)
		//IL_018b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Expected Obj, but got Unknown
		//IL_0232: Unknown result type (might be due to invalid IL or missing references)
		//IL_0247: Unknown result type (might be due to invalid IL or missing references)
		//IL_028e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02be: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0302: Expected Obj, but got Unknown
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0307: Expected Obj, but got Unknown
		//IL_030c: Expected Obj, but got Unknown
		//IL_0323: Unknown result type (might be due to invalid IL or missing references)
		//IL_0328: Unknown result type (might be due to invalid IL or missing references)
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_035c: Expected Obj, but got Unknown
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Expected Obj, but got Unknown
		//IL_03a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0412: Unknown result type (might be due to invalid IL or missing references)
		//IL_0417: Unknown result type (might be due to invalid IL or missing references)
		//IL_0422: Unknown result type (might be due to invalid IL or missing references)
		//IL_0427: Unknown result type (might be due to invalid IL or missing references)
		//IL_0437: Unknown result type (might be due to invalid IL or missing references)
		//IL_0447: Unknown result type (might be due to invalid IL or missing references)
		//IL_046b: Expected Obj, but got Unknown
		//IL_0466: Unknown result type (might be due to invalid IL or missing references)
		//IL_0470: Expected Obj, but got Unknown
		//IL_0475: Expected Obj, but got Unknown
		//IL_049a: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_051c: Expected Obj, but got Unknown
		//IL_0517: Unknown result type (might be due to invalid IL or missing references)
		//IL_0521: Expected Obj, but got Unknown
		//IL_0526: Expected Obj, but got Unknown
		//IL_0551: Unknown result type (might be due to invalid IL or missing references)
		//IL_055b: Expected Obj, but got Unknown
		//IL_057c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0592: Unknown result type (might be due to invalid IL or missing references)
		ReferenceExtension val = new ReferenceExtension();
		Image val2 = new Image();
		BindingExtension val3 = new BindingExtension();
		BindingExtension val4 = new BindingExtension();
		TapGestureRecognizer val5 = new TapGestureRecognizer();
		BindingExtension val6 = new BindingExtension();
		Label val7 = new Label();
		VerticalStackLayout val8 = new VerticalStackLayout();
		Border val9 = new Border();
		Grid val10 = new Grid();
		SplashPage splashPage;
		NameScope val11 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(splashPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)splashPage, (INameScope)(object)val11);
		((INameScope)val11).RegisterName("me", (object)splashPage);
		if (((Element)splashPage).StyleId == null)
		{
			((Element)splashPage).StyleId = "me";
		}
		((Element)val10).transientNamescope = (INameScope)(object)val11;
		((Element)val2).transientNamescope = (INameScope)(object)val11;
		((Element)val9).transientNamescope = (INameScope)(object)val11;
		((Element)val5).transientNamescope = (INameScope)(object)val11;
		((Element)val8).transientNamescope = (INameScope)(object)val11;
		((Element)val7).transientNamescope = (INameScope)(object)val11;
		me = (SplashPageBase)(object)splashPage;
		((BindableObject)splashPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)splashPage).SetValue(Page.TitleProperty, (object)"AdPage");
		((BindableObject)splashPage).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((VisualElement)splashPage).Loaded += ((SplashPageBase)splashPage).me_Loaded;
		val.Name = "me";
		XamlServiceProvider val12 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val10;
		array[1] = splashPage;
		SimpleValueTargetProvider val13 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val11, val11, val11 }, (object)splashPage);
		object obj = (object)val13;
		val12.Add(typeFromHandle, (object)val13);
		val12.Add(typeof(IReferenceProvider), obj);
		val12.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val).ProvideValue((IServiceProvider)val12);
		((BindableObject)val10).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		((BindableObject)val2).SetValue(Image.SourceProperty, (object)ImageSource.FromFile("ad_img.png"));
		((BindableObject)val2).SetValue(Image.AspectProperty, (object)(Aspect)0);
		((BindableObject)val2).SetValue(VisualElement.WidthRequestProperty, (object)200.0);
		((BindableObject)val2).SetValue(VisualElement.HeightRequestProperty, (object)200.0);
		((BindableObject)val2).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val2).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val10).Children.Add((IView)(object)val2);
		((BindableObject)val9).SetValue(Border.PaddingProperty, (object)new Thickness(20.0, 10.0, 20.0, 10.0));
		val3.Path = "ShutDowning";
		XamlServiceProvider val14 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val15 = new XmlNamespaceResolver();
		val15.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val15.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val15.Add("mauiPublicLibPagesGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val14.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val15, typeof(SplashPage).Assembly));
		BindingBase val16 = ((IMarkupExtension<BindingBase>)(object)val3).ProvideValue((IServiceProvider)val14);
		((BindableObject)val9).SetBinding(VisualElement.IsVisibleProperty, val16);
		((BindableObject)val9).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
		{
			CornerRadius = new CornerRadius(8.0, 8.0, 8.0, 8.0)
		});
		((BindableObject)val9).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(246f / 255f, 246f / 255f, 246f / 255f, 26f / 255f)));
		((BindableObject)val9).SetValue(Border.StrokeThicknessProperty, (object)0.0);
		((BindableObject)val9).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val9).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val9).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 10.0, 200.0));
		val4.Path = "SkinCommand";
		XamlServiceProvider val17 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val18 = new XmlNamespaceResolver();
		val18.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val18.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val18.Add("mauiPublicLibPagesGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val17.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val18, typeof(SplashPage).Assembly));
		BindingBase val19 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val17);
		((BindableObject)val5).SetBinding(TapGestureRecognizer.CommandProperty, val19);
		((View)val9).GestureRecognizers.Add((IGestureRecognizer)(object)val5);
		((BindableObject)val8).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		val6.StringFormat = "进入({0})";
		val6.Path = "ShutDownTime";
		XamlServiceProvider val20 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val21 = new XmlNamespaceResolver();
		val21.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val21.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val21.Add("mauiPublicLibPagesGlobal", "clr-namespace:QFApp.Services.HeCai.mvcs.view.pages.global;assembly=QFApp");
		val20.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val21, typeof(SplashPage).Assembly));
		BindingBase val22 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val20);
		((BindableObject)val7).SetBinding(Label.TextProperty, val22);
		((BindableObject)val7).SetValue(Label.TextColorProperty, (object)new Color(210f / 255f, 210f / 255f, 210f / 255f, 1f));
		((BindableObject)val7).SetValue(Label.FontSizeProperty, (object)10.0);
		((BindableObject)val7).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val7).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val8).Children.Add((IView)(object)val7);
		((BindableObject)val9).SetValue(Border.ContentProperty, (object)val8);
		((Layout)val10).Children.Add((IView)(object)val9);
		((BindableObject)splashPage).SetValue(ContentPage.ContentProperty, (object)val10);
	}
}
