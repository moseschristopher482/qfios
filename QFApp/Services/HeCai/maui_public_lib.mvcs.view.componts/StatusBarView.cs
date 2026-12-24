using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Xml;
#if ANDROID
using Android.App;
using Android.Content.Res;
using Android.Views;
#endif
using CommunityToolkit.Maui.Converters;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;

namespace QFApp.Services.HeCai.mvcs.view.componts;

[XamlFilePath("mvcs\\view\\componts\\StatusBarView.xaml")]
public class StatusBarView : ContentView
{
	public static readonly BindableProperty TopHeightProperty = BindableProperty.Create("TopHeight", typeof(double), typeof(StatusBarView), (object)40.0, (BindingMode)2);

	public static readonly BindableProperty TitleProperty = BindableProperty.Create("Title", typeof(string), typeof(StatusBarView), (object)"", (BindingMode)2);

	public static readonly BindableProperty ShowTopSpaceProperty = BindableProperty.Create("ShowTopSpace", typeof(bool), typeof(StatusBarView), (object)true, (BindingMode)2);

	public static readonly BindableProperty TextColorProperty = BindableProperty.Create("TextColor", typeof(Color), typeof(StatusBarView), (object)Colors.Black, (BindingMode)1);

	public static readonly BindableProperty BackArrowColorProperty = BindableProperty.Create("BackArrowColor", typeof(Color), typeof(StatusBarView), (object)Colors.Black, (BindingMode)1);

	public static readonly BindableProperty SlotRightContentProperty = BindableProperty.Create("SlotRightContent", typeof(View), typeof(StatusBarView), (object)null, (BindingMode)1);

	public static readonly BindableProperty SlotTitleContentProperty = BindableProperty.Create("SlotTitleContent", typeof(View), typeof(View), (object)null, (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView SlotTitle;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentView SlotRight;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? backCommand;

	public double TopHeight
	{
		get
		{
			return (double)GetValue(TopHeightProperty);
		}
		set
		{
			SetValue(TopHeightProperty, (object)value);
		}
	}

	public string Title
	{
		get
		{
			return (string)GetValue(TitleProperty);
		}
		set
		{
			SetValue(TitleProperty, (object)value);
		}
	}

	public bool ShowTopSpace
	{
		get
		{
			return (bool)GetValue(ShowTopSpaceProperty);
		}
		set
		{
			SetValue(ShowTopSpaceProperty, (object)value);
		}
	}

	public Color TextColor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Color)GetValue(TextColorProperty);
		}
		set
		{
			SetValue(TextColorProperty, (object)value);
		}
	}

	public Color BackArrowColor
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (Color)GetValue(BackArrowColorProperty);
		}
		set
		{
			SetValue(BackArrowColorProperty, (object)value);
		}
	}

	public View SlotRightContent
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (View)GetValue(SlotRightContentProperty);
		}
		set
		{
			SetValue(SlotRightContentProperty, (object)value);
		}
	}

	public View SlotTitleContent
	{
		get
		{
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Expected Obj, but got Unknown
			return (View)GetValue(SlotTitleContentProperty);
		}
		set
		{
			SetValue(SlotTitleContentProperty, (object)value);
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand BackCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = backCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)Back);
				RelayCommand val2 = val;
				backCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	public StatusBarView()
	{
		InitializeComponent();
	}

	private void Back()
	{
		_ = HeCaiNav.BackAsync();
	}

	private void me_Loaded(object sender, EventArgs e)
	{
#if ANDROID
		Activity currentActivity = Platform.CurrentActivity;
		View decorView = currentActivity.Window.DecorView;
		Resources resources = decorView.Resources;
		FragmentManager fragmentManager = currentActivity.FragmentManager;
		if (fragmentManager != null && fragmentManager.BackStackEntryCount == 0)
		{
			TopHeight = 0.0;
			return;
		}
		int identifier = resources.GetIdentifier("config_showNavigationBar", "bool", "android");
		int identifier2 = resources.GetIdentifier("status_bar_height", "dimen", "android");
		if (identifier2 <= 0)
		{
			return;
		}
		float dimension = decorView.Resources.GetDimension(identifier2);
		if (identifier > 0)
		{
			if (resources.DisplayMetrics != null && resources.DisplayMetrics.Density != 0f)
			{
				float density = resources.DisplayMetrics.Density;
				TopHeight = dimension / density;
			}
			else
			{
				TopHeight = dimension / 3f;
			}
		}
		else
		{
			TopHeight = dimension / 3f;
		}
#else
		// iOS: 使用安全区顶部高度（刘海/灵动岛），无安全区时回退 20pt
		double top = 20.0;
		try
		{
			if (Window is Microsoft.Maui.Controls.Window w && w.Page != null)
			{
				top = w.Page.Padding.Top + 20.0;
			}
		}
		catch (Exception)
		{
		}
		TopHeight = top;
#endif
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("SlotTitle")]
	[MemberNotNull("SlotRight")]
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
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01be: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_0204: Expected Obj, but got Unknown
		//IL_0209: Expected Obj, but got Unknown
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		//IL_021b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected Obj, but got Unknown
		//IL_0270: Unknown result type (might be due to invalid IL or missing references)
		//IL_0275: Unknown result type (might be due to invalid IL or missing references)
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_0295: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d9: Expected Obj, but got Unknown
		//IL_02d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_02de: Expected Obj, but got Unknown
		//IL_02e3: Expected Obj, but got Unknown
		//IL_02ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0304: Unknown result type (might be due to invalid IL or missing references)
		//IL_030f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0314: Unknown result type (might be due to invalid IL or missing references)
		//IL_0324: Unknown result type (might be due to invalid IL or missing references)
		//IL_0334: Unknown result type (might be due to invalid IL or missing references)
		//IL_0344: Unknown result type (might be due to invalid IL or missing references)
		//IL_0368: Expected Obj, but got Unknown
		//IL_0363: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Expected Obj, but got Unknown
		//IL_0372: Expected Obj, but got Unknown
		//IL_03dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_03fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_040a: Unknown result type (might be due to invalid IL or missing references)
		//IL_040f: Unknown result type (might be due to invalid IL or missing references)
		//IL_041f: Unknown result type (might be due to invalid IL or missing references)
		//IL_042f: Unknown result type (might be due to invalid IL or missing references)
		//IL_043f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0463: Expected Obj, but got Unknown
		//IL_045e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0468: Expected Obj, but got Unknown
		//IL_046d: Expected Obj, but got Unknown
		//IL_0492: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a1: Expected Obj, but got Unknown
		//IL_04b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_04c9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_04f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_051d: Expected Obj, but got Unknown
		//IL_0518: Unknown result type (might be due to invalid IL or missing references)
		//IL_0522: Expected Obj, but got Unknown
		//IL_0527: Expected Obj, but got Unknown
		//IL_0558: Unknown result type (might be due to invalid IL or missing references)
		//IL_056e: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_05e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0608: Unknown result type (might be due to invalid IL or missing references)
		//IL_0618: Unknown result type (might be due to invalid IL or missing references)
		//IL_063c: Expected Obj, but got Unknown
		//IL_0637: Unknown result type (might be due to invalid IL or missing references)
		//IL_0641: Expected Obj, but got Unknown
		//IL_0646: Expected Obj, but got Unknown
		//IL_0679: Unknown result type (might be due to invalid IL or missing references)
		//IL_067e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0689: Unknown result type (might be due to invalid IL or missing references)
		//IL_068e: Unknown result type (might be due to invalid IL or missing references)
		//IL_069e: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_06be: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e2: Expected Obj, but got Unknown
		//IL_06dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e7: Expected Obj, but got Unknown
		//IL_06ec: Expected Obj, but got Unknown
		//IL_0736: Unknown result type (might be due to invalid IL or missing references)
		//IL_073b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0746: Unknown result type (might be due to invalid IL or missing references)
		//IL_074b: Unknown result type (might be due to invalid IL or missing references)
		//IL_075b: Unknown result type (might be due to invalid IL or missing references)
		//IL_076b: Unknown result type (might be due to invalid IL or missing references)
		//IL_077b: Unknown result type (might be due to invalid IL or missing references)
		//IL_079f: Expected Obj, but got Unknown
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a4: Expected Obj, but got Unknown
		//IL_07a9: Expected Obj, but got Unknown
		//IL_07d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07da: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_07ea: Unknown result type (might be due to invalid IL or missing references)
		//IL_07fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_080a: Unknown result type (might be due to invalid IL or missing references)
		//IL_081a: Unknown result type (might be due to invalid IL or missing references)
		//IL_083e: Expected Obj, but got Unknown
		//IL_0839: Unknown result type (might be due to invalid IL or missing references)
		//IL_0843: Expected Obj, but got Unknown
		//IL_0848: Expected Obj, but got Unknown
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_088a: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_089a: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f3: Expected Obj, but got Unknown
		//IL_08ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_08f8: Expected Obj, but got Unknown
		//IL_08fd: Expected Obj, but got Unknown
		//IL_0914: Unknown result type (might be due to invalid IL or missing references)
		IsNullConverter val = new IsNullConverter();
		ReferenceExtension val2 = new ReferenceExtension();
		BindingExtension val3 = new BindingExtension();
		BindingExtension val4 = new BindingExtension();
		Grid val5 = new Grid();
		BindingExtension val6 = new BindingExtension();
		TapGestureRecognizer val7 = new TapGestureRecognizer();
		BindingExtension val8 = new BindingExtension();
		Polyline val9 = new Polyline();
		Grid val10 = new Grid();
		BindingExtension val11 = new BindingExtension();
		StaticResourceExtension val12 = new StaticResourceExtension();
		BindingExtension val13 = new BindingExtension();
		BindingExtension val14 = new BindingExtension();
		Label val15 = new Label();
		BindingExtension val16 = new BindingExtension();
		ContentView val17 = new ContentView();
		BindingExtension val18 = new BindingExtension();
		ContentView val19 = new ContentView();
		Grid val20 = new Grid();
		VerticalStackLayout val21 = new VerticalStackLayout();
		StatusBarView statusBarView;
		NameScope val22 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(statusBarView = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)statusBarView, (INameScope)(object)val22);
		((INameScope)val22).RegisterName("me", (object)statusBarView);
		if (((Element)statusBarView).StyleId == null)
		{
			((Element)statusBarView).StyleId = "me";
		}
		((Element)val21).transientNamescope = (INameScope)(object)val22;
		((Element)val5).transientNamescope = (INameScope)(object)val22;
		((Element)val20).transientNamescope = (INameScope)(object)val22;
		((Element)val10).transientNamescope = (INameScope)(object)val22;
		((Element)val7).transientNamescope = (INameScope)(object)val22;
		((Element)val9).transientNamescope = (INameScope)(object)val22;
		((Element)val15).transientNamescope = (INameScope)(object)val22;
		((Element)val17).transientNamescope = (INameScope)(object)val22;
		((INameScope)val22).RegisterName("SlotTitle", (object)val17);
		if (((Element)val17).StyleId == null)
		{
			((Element)val17).StyleId = "SlotTitle";
		}
		((Element)val19).transientNamescope = (INameScope)(object)val22;
		((INameScope)val22).RegisterName("SlotRight", (object)val19);
		if (((Element)val19).StyleId == null)
		{
			((Element)val19).StyleId = "SlotRight";
		}
		me = (ContentView)(object)statusBarView;
		SlotTitle = val17;
		SlotRight = val19;
		((VisualElement)statusBarView).Loaded += statusBarView.me_Loaded;
		ICommunityToolkitValueConverter val23 = ((IMarkupExtension<ICommunityToolkitValueConverter>)(object)val).ProvideValue((IServiceProvider)null);
		((VisualElement)statusBarView).Resources.Add("StatusBarIsNullConverter", (object)val23);
		val2.Name = "me";
		XamlServiceProvider val24 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 2];
		array[0] = val21;
		array[1] = statusBarView;
		SimpleValueTargetProvider val25 = new SimpleValueTargetProvider(array, (object)BindableObject.BindingContextProperty, (INameScope[])(object)new NameScope[3] { val22, val22, val22 }, (object)statusBarView);
		object obj = (object)val25;
		val24.Add(typeFromHandle, (object)val25);
		val24.Add(typeof(IReferenceProvider), obj);
		val24.Add(typeof(IRootObjectProvider), obj);
		object obj2 = ((IMarkupExtension)val2).ProvideValue((IServiceProvider)val24);
		((BindableObject)val21).SetValue(BindableObject.BindingContextProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? obj2 : obj2);
		val3.Path = "TopHeight";
		XamlServiceProvider val26 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val27 = new XmlNamespaceResolver();
		val27.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val27.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val27.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val27.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val26.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val27, typeof(StatusBarView).Assembly));
		BindingBase val28 = ((IMarkupExtension<BindingBase>)(object)val3).ProvideValue((IServiceProvider)val26);
		((BindableObject)val5).SetBinding(VisualElement.HeightRequestProperty, val28);
		val4.Path = "ShowTopSpace";
		XamlServiceProvider val29 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val30 = new XmlNamespaceResolver();
		val30.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val30.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val30.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val30.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val29.Add(typeFromHandle3, (object)new XamlTypeResolver((IXmlNamespaceResolver)val30, typeof(StatusBarView).Assembly));
		BindingBase val31 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val29);
		((BindableObject)val5).SetBinding(VisualElement.IsVisibleProperty, val31);
		((Layout)val21).Children.Add((IView)(object)val5);
		((BindableObject)val20).SetValue(VisualElement.HeightRequestProperty, (object)50.0);
		((BindableObject)val10).SetValue(Grid.ColumnProperty, (object)0);
		((BindableObject)val10).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
		((BindableObject)val10).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Start);
		val6.Path = "BackCommand";
		XamlServiceProvider val32 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val33 = new XmlNamespaceResolver();
		val33.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val33.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val33.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val33.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val32.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val33, typeof(StatusBarView).Assembly));
		BindingBase val34 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val32);
		((BindableObject)val7).SetBinding(TapGestureRecognizer.CommandProperty, val34);
		((View)val10).GestureRecognizers.Add((IGestureRecognizer)(object)val7);
		((BindableObject)val9).SetValue(Polyline.PointsProperty, ((TypeConverter)new PointCollectionConverter()).ConvertFromInvariantString("10,0 0,10 10,20"));
		val8.Path = "BackArrowColor";
		XamlServiceProvider val35 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val36 = new XmlNamespaceResolver();
		val36.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val36.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val36.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val36.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val35.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val36, typeof(StatusBarView).Assembly));
		BindingBase val37 = ((IMarkupExtension<BindingBase>)(object)val8).ProvideValue((IServiceProvider)val35);
		((BindableObject)val9).SetBinding(Shape.StrokeProperty, val37);
		((BindableObject)val9).SetValue(Shape.StrokeThicknessProperty, (object)2.0);
		((BindableObject)val9).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val9).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val10).Children.Add((IView)(object)val9);
		((Layout)val20).Children.Add((IView)(object)val10);
		((BindableObject)val15).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val15).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		val11.Path = "Title";
		XamlServiceProvider val38 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val39 = new XmlNamespaceResolver();
		val39.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val39.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val39.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val39.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val38.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val39, typeof(StatusBarView).Assembly));
		BindingBase val40 = ((IMarkupExtension<BindingBase>)(object)val11).ProvideValue((IServiceProvider)val38);
		((BindableObject)val15).SetBinding(Label.TextProperty, val40);
		val12.Key = "StatusBarIsNullConverter";
		val13.Converter = (IValueConverter)(object)val23;
		val13.Path = "SlotTitleContent";
		XamlServiceProvider val41 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val42 = new XmlNamespaceResolver();
		val42.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val42.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val42.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val42.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val41.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val42, typeof(StatusBarView).Assembly));
		BindingBase val43 = ((IMarkupExtension<BindingBase>)(object)val13).ProvideValue((IServiceProvider)val41);
		((BindableObject)val15).SetBinding(VisualElement.IsVisibleProperty, val43);
		((BindableObject)val15).SetValue(Label.FontSizeProperty, (object)20.0);
		((BindableObject)val15).SetValue(Label.FontAttributesProperty, (object)(FontAttributes)1);
		val14.Path = "TextColor";
		XamlServiceProvider val44 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val45 = new XmlNamespaceResolver();
		val45.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val45.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val45.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val45.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val44.Add(typeFromHandle8, (object)new XamlTypeResolver((IXmlNamespaceResolver)val45, typeof(StatusBarView).Assembly));
		BindingBase val46 = ((IMarkupExtension<BindingBase>)(object)val14).ProvideValue((IServiceProvider)val44);
		((BindableObject)val15).SetBinding(Label.TextColorProperty, val46);
		((Layout)val20).Children.Add((IView)(object)val15);
		val16.Path = "SlotTitleContent";
		XamlServiceProvider val47 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val48 = new XmlNamespaceResolver();
		val48.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val48.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val48.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val48.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val47.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val48, typeof(StatusBarView).Assembly));
		BindingBase val49 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val47);
		((BindableObject)val17).SetBinding(ContentView.ContentProperty, val49);
		((BindableObject)val17).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val20).Children.Add((IView)(object)val17);
		val18.Path = "SlotRightContent";
		XamlServiceProvider val50 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val51 = new XmlNamespaceResolver();
		val51.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val51.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val51.Add("button", "clr-namespace:Syncfusion.Maui.Toolkit.Buttons;assembly=Syncfusion.Maui.Toolkit");
		val51.Add("toolkit", "http://schemas.microsoft.com/dotnet/2022/maui/toolkit");
		val50.Add(typeFromHandle10, (object)new XamlTypeResolver((IXmlNamespaceResolver)val51, typeof(StatusBarView).Assembly));
		BindingBase val52 = ((IMarkupExtension<BindingBase>)(object)val18).ProvideValue((IServiceProvider)val50);
		((BindableObject)val19).SetBinding(ContentView.ContentProperty, val52);
		((BindableObject)val19).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.End);
		((Layout)val20).Children.Add((IView)(object)val19);
		((Layout)val21).Children.Add((IView)(object)val20);
		((BindableObject)statusBarView).SetValue(ContentView.ContentProperty, (object)val21);
	}
}
