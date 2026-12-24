using System;
using System.CodeDom.Compiler;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Xml;
using CommunityToolkit.Mvvm.ComponentModel;
using MauiIcons.Core;
using MauiIcons.Core.Base;
using MauiIcons.Material;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Xaml;
using Microsoft.Maui.Controls.Xaml.Internals;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;
using QFApp.Services.HeCai.mvcs.view.componts;
using QFApp.Services.HeCai.mvcs.view.componts.tm_tool;
using QFApp.Services.HeCai.mvcs.view.componts.tm_tool.tool_mode;
using QFApp.Services.HeCai.utils;

using QFApp.Services.HeCai;
namespace QFApp.Pages.HeCai;

[XamlFilePath("mvcs\\view\\pages\\MainPage.xaml")]
public class MainPage : ContentPage
{
	public static readonly BindableProperty LoadingProperty = BindableProperty.Create("Loading", typeof(bool), typeof(MainPage), (object)false, (BindingMode)1);

	private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

	// 三种工具模式的入口按钮：原来藏在标题栏的「工具 » 挑码模式」下拉里，
	// 用户看不到也懒得点，改成一进页面就平铺在顶部、横排三颗大按钮。
	// 用户要求：统计器只保留「统计器模式」，挑码/筛选模式删掉
	private static readonly ToolModeEnum[] ToolModeValues = new ToolModeEnum[1]
	{
		ToolModeEnum.统计器
	};

	private static readonly string[] ToolModeTexts = new string[1] { "统计器模式" };

	private readonly Button[] toolModeButtons = new Button[1];

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private Grid toolBox;

	public Lazy<ObservableCollection<SelectedInfo<uint>>> CategoryNumForTongJiList { get; } = new Lazy<ObservableCollection<SelectedInfo<uint>>>();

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

	public MainPage()
	{
		InitializeComponent();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		try
		{
			EnsureStatsInputLoaded();
			HookStatsAutoSaveOnce();
			// 有时候下面的分类/号码区不显示：重新挂一次当前模式，保证刷新出来
			reloadFroToolMode();
			UpdateToolModeButtons();
		}
		catch { }
	}

	protected override void OnDisappearing()
	{
		try { SaveStatsInputSilently(); } catch { }
		base.OnDisappearing();
	}

	// ===== 统计器输入自动保存（静默，不弹窗）=====
	private static bool _statsHookInstalled;
	private static string StatsInputFilePath()
	{
		try { return System.IO.Path.Combine(Microsoft.Maui.Storage.FileSystem.AppDataDirectory, "统计器输入.txt"); }
		catch { return ""; }
	}
	private static void HookStatsAutoSaveOnce()
	{
		if (_statsHookInstalled) return;
		try
		{
			((ObservableObject)MyGlobalData.Instance).PropertyChanged += delegate (object sender, PropertyChangedEventArgs e)
			{
				if (e != null && e.PropertyName == "InputData") SaveStatsInputSilently();
			};
			_statsHookInstalled = true;
		}
		catch { }
	}
	private void EnsureStatsInputLoaded()
	{
		try
		{
			string cur = MyGlobalData.Instance.InputData ?? "";
			if (cur.Trim().Length > 0) return;
			string f = StatsInputFilePath();
			if (!string.IsNullOrEmpty(f) && System.IO.File.Exists(f))
			{
				string saved = System.IO.File.ReadAllText(f);
				if (!string.IsNullOrWhiteSpace(saved)) MyGlobalData.Instance.InputData = saved;
			}
		}
		catch { }
	}
	private static void SaveStatsInputSilently()
	{
		try
		{
			string f = StatsInputFilePath();
			if (string.IsNullOrEmpty(f)) return;
			string s = MyGlobalData.Instance.InputData ?? "";
			if (s.Length > 0 || System.IO.File.Exists(f)) System.IO.File.WriteAllText(f, s);
		}
		catch { }
	}

	private void ContentPage_Loaded(object sender, EventArgs e)
	{
		SingleInstance<ToolModeFactory>.Instance.ToolBox = toolBox;
		reloadFroToolMode();
		UpdateToolModeButtons();
		((ObservableObject)SettingOption.Instance).PropertyChanged += Instance_PropertyChanged;
	}

	private void Instance_PropertyChanged(object? sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "ToolMode")
		{
			reloadFroToolMode();
			UpdateToolModeButtons();
		}
	}

	private async void handlerToAboutPage(object sender, TappedEventArgs e)
	{
		await HeCaiNav.GoAsync("MoreMenu");
	}

	private void reloadFroToolMode()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		// 只保留统计器模式：永远切到统计器
		try
		{
			if (SettingOption.Instance.ToolMode != ToolModeEnum.统计器)
				SettingOption.Instance.ToolMode = ToolModeEnum.统计器;
		}
		catch { }
		ToolModeEnum toolMode = ToolModeEnum.统计器;
		SingleInstance<ToolModeFactory>.Instance.ShowTool(toolMode);
	}

	/// <summary>
	/// 第 0 行：32pt 薄顶栏。系统 NavigationPage 标题栏已经关掉，
	/// 这里自己做「‹ 返回 + 统计器 + 菜单/记事/开奖图标」，比系统栏省 10~15pt。
	/// </summary>
	private Grid CreateTopBar()
	{
		// 用户要求：上面这些全去掉，只留一个返回键
		Grid bar = new Grid
		{
			HeightRequest = 42.0,
			Margin = new Thickness(6.0, 2.0, 8.0, 0.0),
			HorizontalOptions = LayoutOptions.Fill,
			MaximumWidthRequest = 800.0
		};
		bar.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
		Button backBtn = new Button
		{
			Text = "‹ 返回",
			FontSize = 15.0,
			HeightRequest = 36.0,
			MinimumWidthRequest = 84.0,
			Padding = new Thickness(6.0, 0.0, 10.0, 0.0),
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = Color.FromArgb("#1F2A36"),
			CornerRadius = 9,
			HorizontalOptions = LayoutOptions.Start,
			VerticalOptions = LayoutOptions.Center
		};
		backBtn.Clicked += async delegate { await GoBackAsync(); };
		bar.Add(backBtn, 0, 0);
		return bar;
	}

	private Grid CreateModeRow()
	{
		// 模式栏（球数/统计器模式）整体去掉：只保留统计器模式，不占顶部空间
		return new Grid { HeightRequest = 0, IsVisible = false, Opacity = 0 };
	}

	private Grid CreateFileIcon(string fileName, double size, EventHandler<TappedEventArgs> tapped)
	{
		Grid box = new Grid
		{
			WidthRequest = 32.0,
			HeightRequest = 32.0,
			VerticalOptions = LayoutOptions.Center
		};
		Image image = new Image
		{
			Source = ImageSource.FromFile(fileName),
			Aspect = Aspect.AspectFit,
			BackgroundColor = Colors.Transparent,
			WidthRequest = size,
			HeightRequest = size,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		box.Children.Add(image);
		if (tapped != null)
		{
			TapGestureRecognizer tap = new TapGestureRecognizer();
			tap.Tapped += tapped;
			box.GestureRecognizers.Add(tap);
		}
		return box;
	}

	private Grid CreateMaterialIcon(MaterialIcons icon, double size, Color color, EventHandler<TappedEventArgs> tapped)
	{
		Grid box = new Grid
		{
			WidthRequest = 32.0,
			HeightRequest = 32.0,
			VerticalOptions = LayoutOptions.Center
		};
		Image image = new Image
		{
			Aspect = Aspect.AspectFit,
			BackgroundColor = Colors.Transparent,
			WidthRequest = size,
			HeightRequest = size,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		MaterialExtension extension = new MaterialExtension();
		((BindableObject)extension).SetValue(BaseIconExtension<MaterialIcons>.IconProperty, (object)icon);
		((BindableObject)extension).SetValue(BaseIcon.IconColorProperty, (object)color);
		((BindableObject)extension).SetValue(BaseIcon.IconSizeProperty, (object)size);
		XamlServiceProvider provider = new XamlServiceProvider();
		provider.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)image, (object)Image.SourceProperty));
		BindingBase binding = ((IMarkupExtension<BindingBase>)(object)extension).ProvideValue((IServiceProvider)provider);
		((BindableObject)image).SetBinding(Image.SourceProperty, binding);
		box.Children.Add(image);
		if (tapped != null)
		{
			TapGestureRecognizer tap = new TapGestureRecognizer();
			tap.Tapped += tapped;
			box.GestureRecognizers.Add(tap);
		}
		return box;
	}

	private async void handlerBack(object sender, TappedEventArgs e)
	{
		await GoBackAsync();
	}

	/// <summary>返回上一页：优先 Pop 导航栈；不行再 Pop 模态；按钮和边缘点都走这里。</summary>
	private async System.Threading.Tasks.Task GoBackAsync()
	{
		try
		{
			if (Navigation != null && Navigation.NavigationStack.Count > 1)
			{
				await Navigation.PopAsync();
				return;
			}
		}
		catch { }
		try
		{
			if (Navigation != null && Navigation.ModalStack.Count > 0)
				await Navigation.PopModalAsync();
		}
		catch { }
	}

	private void SelectToolMode(ToolModeEnum mode)
	{
		// 只保留统计器模式
		mode = ToolModeEnum.统计器;
		if (SettingOption.Instance.ToolMode == mode)
		{
			UpdateToolModeButtons();
			return;
		}
		SettingOption.Instance.ToolMode = mode;
		UpdateToolModeButtons();
	}

	private void UpdateToolModeButtons()
	{
		ToolModeEnum current = SettingOption.Instance.ToolMode;
		for (int i = 0; i < toolModeButtons.Length; i++)
		{
			Button button = toolModeButtons[i];
			if (button == null)
			{
				continue;
			}
			bool selected = ToolModeValues[i] == current;
			button.BackgroundColor = selected ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#EEF2F6");
			button.TextColor = selected ? Colors.White : Color.FromArgb("#1F2A36");
			button.BorderColor = selected ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#DDE5EE");
		}
	}

	private void TapGestureRecognizer_Tapped(object sender, TappedEventArgs e)
	{
	}

	private async void handlerRouteNotePage(object sender, TappedEventArgs e)
	{
		await HeCaiNav.GoAsync("NotePage");
	}

	private async void handlerRouteLotteryResultPage(object sender, TappedEventArgs e)
	{
		await HeCaiNav.GoAsync("LotteryTypeListPage");
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("toolBox")]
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
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0223: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Expected Obj, but got Unknown
		//IL_0228: Unknown result type (might be due to invalid IL or missing references)
		//IL_0232: Expected Obj, but got Unknown
		//IL_0273: Unknown result type (might be due to invalid IL or missing references)
		//IL_0278: Unknown result type (might be due to invalid IL or missing references)
		//IL_027e: Expected Obj, but got Unknown
		//IL_0280: Unknown result type (might be due to invalid IL or missing references)
		//IL_0285: Unknown result type (might be due to invalid IL or missing references)
		//IL_028b: Expected Obj, but got Unknown
		//IL_028d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0292: Unknown result type (might be due to invalid IL or missing references)
		//IL_0298: Expected Obj, but got Unknown
		//IL_0298: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a2: Expected Obj, but got Unknown
		//IL_02cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_02eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected Obj, but got Unknown
		//IL_02f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_02fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Expected Obj, but got Unknown
		//IL_0305: Unknown result type (might be due to invalid IL or missing references)
		//IL_030a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0310: Expected Obj, but got Unknown
		//IL_0310: Unknown result type (might be due to invalid IL or missing references)
		//IL_031a: Expected Obj, but got Unknown
		//IL_0357: Unknown result type (might be due to invalid IL or missing references)
		//IL_036d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0393: Unknown result type (might be due to invalid IL or missing references)
		//IL_0398: Unknown result type (might be due to invalid IL or missing references)
		//IL_03aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b4: Expected Obj, but got Unknown
		//IL_03b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_03cd: Expected Obj, but got Unknown
		//IL_03c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_03d2: Expected Obj, but got Unknown
		//IL_03d7: Expected Obj, but got Unknown
		//IL_04af: Unknown result type (might be due to invalid IL or missing references)
		//IL_04e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0555: Unknown result type (might be due to invalid IL or missing references)
		//IL_056b: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_05dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_05ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f8: Expected Obj, but got Unknown
		//IL_05fd: Expected Obj, but got Unknown
		//IL_0779: Unknown result type (might be due to invalid IL or missing references)
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0790: Unknown result type (might be due to invalid IL or missing references)
		//IL_079a: Expected Obj, but got Unknown
		//IL_079a: Unknown result type (might be due to invalid IL or missing references)
		//IL_07a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b3: Expected Obj, but got Unknown
		//IL_07ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b8: Expected Obj, but got Unknown
		//IL_07bd: Expected Obj, but got Unknown
		//IL_07e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_084a: Unknown result type (might be due to invalid IL or missing references)
		//IL_084f: Unknown result type (might be due to invalid IL or missing references)
		//IL_085a: Unknown result type (might be due to invalid IL or missing references)
		//IL_085f: Unknown result type (might be due to invalid IL or missing references)
		//IL_086f: Unknown result type (might be due to invalid IL or missing references)
		//IL_087f: Unknown result type (might be due to invalid IL or missing references)
		//IL_088f: Unknown result type (might be due to invalid IL or missing references)
		//IL_089f: Unknown result type (might be due to invalid IL or missing references)
		//IL_08af: Unknown result type (might be due to invalid IL or missing references)
		//IL_08bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e3: Expected Obj, but got Unknown
		//IL_08de: Unknown result type (might be due to invalid IL or missing references)
		//IL_08e8: Expected Obj, but got Unknown
		//IL_08ed: Expected Obj, but got Unknown
		//IL_0904: Unknown result type (might be due to invalid IL or missing references)
		//IL_091a: Unknown result type (might be due to invalid IL or missing references)
		//IL_095b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0960: Unknown result type (might be due to invalid IL or missing references)
		//IL_0972: Unknown result type (might be due to invalid IL or missing references)
		//IL_097c: Expected Obj, but got Unknown
		//IL_0981: Expected Obj, but got Unknown
		//IL_09fc: Unknown result type (might be due to invalid IL or missing references)
		BackButtonBehavior val = new BackButtonBehavior();
		OnIdiomExtension val15 = new OnIdiomExtension();
		Grid val16 = new Grid();
		MyGlobalData instance = MyGlobalData.Instance;
		BindingExtension val17 = new BindingExtension();
		MaterialExtension val18 = new MaterialExtension();
		Image val19 = new Image();
		Label val20 = new Label();
		VerticalStackLayout val21 = new VerticalStackLayout();
		NavigationBarView val22 = new NavigationBarView();
		Grid val23 = new Grid();
		Grid val24 = new Grid();
		MainPage mainPage;
		NameScope val25 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(mainPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)mainPage, (INameScope)(object)val25);
		((INameScope)val25).RegisterName("me", (object)mainPage);
		if (((Element)mainPage).StyleId == null)
		{
			((Element)mainPage).StyleId = "me";
		}
		((Element)val24).transientNamescope = (INameScope)(object)val25;
		((Element)val23).transientNamescope = (INameScope)(object)val25;
		((Element)val16).transientNamescope = (INameScope)(object)val25;
		((INameScope)val25).RegisterName("toolBox", (object)val16);
		if (((Element)val16).StyleId == null)
		{
			((Element)val16).StyleId = "toolBox";
		}
		((Element)val21).transientNamescope = (INameScope)(object)val25;
		((Element)val19).transientNamescope = (INameScope)(object)val25;
		((Element)val20).transientNamescope = (INameScope)(object)val25;
		((Element)val22).transientNamescope = (INameScope)(object)val25;
		me = (ContentPage)(object)mainPage;
		toolBox = val16;
		((BindableObject)mainPage).SetValue(ContentPage.HideSoftInputOnTappedProperty, (object)true);
		((BindableObject)mainPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)mainPage).SetValue(Shell.PresentationModeProperty, (object)(PresentationMode)2);
		((BindableObject)mainPage).SetValue(Page.TitleProperty, (object)"Main");
		((BindableObject)mainPage).SetValue(VisualElement.BackgroundProperty, (object)Color.FromArgb("#F3F5F7"));
		((VisualElement)mainPage).Loaded += mainPage.ContentPage_Loaded;
		// 干掉系统 NavigationPage 的标题栏（iOS 约 44pt），本页自己画一条 34pt 的顶栏。
		NavigationPage.SetHasNavigationBar((Page)(object)mainPage, false);
		((BindableObject)mainPage).SetValue(Page.PaddingProperty, (object)new Thickness(0.0, 4.0, 0.0, 0.0));
		((BindableObject)val).SetValue(BackButtonBehavior.IsVisibleProperty, (object)false);
		((BindableObject)mainPage).SetValue(Shell.BackButtonBehaviorProperty, (object)val);
		((BindableObject)val23).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[4]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val23).SetValue(View.MarginProperty, (object)new Thickness(0.0, 0.0, 0.0, 0.0));
		// 第 0 行：34pt 薄顶栏（‹ 返回 / 统计器 / 菜单+记事+开奖）
		Grid topBar = CreateTopBar();
		((BindableObject)topBar).SetValue(Grid.RowProperty, (object)0);
		((Layout)val23).Children.Add((IView)(object)topBar);
		// 第 1 行：34pt —— 左边「球数 » 49码」，右边三个模式按钮（原来下拉的位置）
		Grid toolModeBar = CreateModeRow();
		((BindableObject)toolModeBar).SetValue(Grid.RowProperty, (object)1);
		((Layout)val23).Children.Add((IView)(object)toolModeBar);
		((BindableObject)val16).SetValue(Grid.RowProperty, (object)2);
		val15.Default = "0,0,0,0";
		val15.Desktop = "0,20,0,0";
		XamlServiceProvider val29 = new XamlServiceProvider();
		val29.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val16, (object)View.MarginProperty));
		val29.Add(typeof(IXmlLineInfoProvider), (object)new XmlLineInfoProvider((IXmlLineInfo)new XmlLineInfo(57, 52)));
		object obj2 = ((IMarkupExtension)val15).ProvideValue((IServiceProvider)val29);
		((BindableObject)val16).SetValue(View.MarginProperty, (obj2 == null || !typeof(BindingBase).IsAssignableFrom(obj2.GetType())) ? ((object)(Thickness)obj2) : obj2);
		((BindableObject)val16).SetValue(VisualElement.MaximumWidthRequestProperty, (object)800.0);
		((Layout)val23).Children.Add((IView)(object)val16);
		((BindableObject)val21).SetValue(Grid.RowProperty, (object)2);
		val17.Source = instance;
		val17.Path = "ToolModeChanging";
		XamlServiceProvider val30 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val31 = new XmlNamespaceResolver();
		val31.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val31.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val31.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val31.Add("tmToolComponents", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts.tm_tool;assembly=QFApp");
		val31.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val31.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val31.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool;assembly=QFApp");
		val30.Add(typeFromHandle, (object)new XamlTypeResolver((IXmlNamespaceResolver)val31, typeof(MainPage).Assembly));
		BindingBase val32 = ((IMarkupExtension<BindingBase>)(object)val17).ProvideValue((IServiceProvider)val30);
		((BindableObject)val21).SetBinding(VisualElement.IsVisibleProperty, val32);
		((BindableObject)val21).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val19).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val18).SetValue(BaseIconExtension<MaterialIcons>.IconProperty, (object)(MaterialIcons)386);
		((BindableObject)val18).SetValue(BaseIcon.IconSizeProperty, (object)40.0);
		XamlServiceProvider val33 = new XamlServiceProvider();
		val33.Add(typeof(IProvideValueTarget), (object)new ValueTargetProvider((object)val19, (object)Image.SourceProperty));
		BindingBase val34 = ((IMarkupExtension<BindingBase>)(object)val18).ProvideValue((IServiceProvider)val33);
		((BindableObject)val19).SetBinding(Image.SourceProperty, val34);
		((BindableObject)val19).SetValue(VisualElement.HeightRequestProperty, (object)40.0);
		((BindableObject)val19).SetValue(VisualElement.WidthRequestProperty, (object)40.0);
		((Layout)val21).Children.Add((IView)(object)val19);
		((BindableObject)val20).SetValue(Label.TextProperty, (object)"模式正在切换");
		((BindableObject)val20).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val20).SetValue(View.HorizontalOptionsProperty, (object)LayoutOptions.Center);
		((BindableObject)val20).SetValue(Label.HorizontalTextAlignmentProperty, (object)(TextAlignment)1);
		((BindableObject)val20).SetValue(Label.VerticalTextAlignmentProperty, (object)(TextAlignment)1);
		((BindableObject)val20).SetValue(Label.FontSizeProperty, (object)16.0);
		((Layout)val21).Children.Add((IView)(object)val20);
		((Layout)val23).Children.Add((IView)(object)val21);
		((BindableObject)val22).SetValue(Grid.RowProperty, (object)3);
		((Layout)val23).Children.Add((IView)(object)val22);
		((Layout)val24).Children.Add((IView)(object)val23);
		((BindableObject)mainPage).SetValue(ContentPage.ContentProperty, (object)val24);
	}
}
