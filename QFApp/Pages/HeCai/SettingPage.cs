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
using Microsoft.Maui.Layouts;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.mvcs.model.tm_tool;
using QFApp.Services.HeCai.mvcs.view.componts;

namespace QFApp.Pages.HeCai;

[XamlFilePath("mvcs\\view\\pages\\SettingPage.xaml")]
public class SettingPage : ContentPage
{
	public static readonly BindableProperty AppThemeSelectedIndexProperty = BindableProperty.Create("AppThemeSelectedIndex", typeof(int), typeof(SettingPage), (object)(-1), (BindingMode)1);

	public static readonly BindableProperty TongJiResultSeparatorsIndexProperty = BindableProperty.Create("TongJiResultSeparatorsIndex", typeof(int), typeof(SettingPage), (object)(-1), (BindingMode)1);

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private ContentPage me;

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	private DatePicker mDatePicker;

	public int AppThemeSelectedIndex
	{
		get
		{
			return (int)GetValue(AppThemeSelectedIndexProperty);
		}
		set
		{
			SetValue(AppThemeSelectedIndexProperty, (object)value);
		}
	}

	public int TongJiResultSeparatorsIndex
	{
		get
		{
			return (int)GetValue(TongJiResultSeparatorsIndexProperty);
		}
		set
		{
			SetValue(TongJiResultSeparatorsIndexProperty, (object)value);
		}
	}

	public SelectedInfo<string>[] TongJiResultSeparators { get; } = new SelectedInfo<string>[2]
	{
		new SelectedInfo<string>
		{
			Label = "空格",
			Value = " "
		},
		new SelectedInfo<string>
		{
			Label = "英文逗号",
			Value = ","
		}
	};

	public SelectedInfo<ToolThemeEnum>[] AppThemes { get; } = new SelectedInfo<ToolThemeEnum>[2]
	{
		new SelectedInfo<ToolThemeEnum>
		{
			Label = "默认",
			Value = (ToolThemeEnum)0
		},
		new SelectedInfo<ToolThemeEnum>
		{
			Label = "简约",
			Value = (ToolThemeEnum)1
		}
	};

	public SelectedInfo<ToolModeEnum>[] ToolModeList { get; } = new SelectedInfo<ToolModeEnum>[3]
	{
		new SelectedInfo<ToolModeEnum>
		{
			Label = "挑码模式",
			Value = (ToolModeEnum)0
		},
		new SelectedInfo<ToolModeEnum>
		{
			Label = "统计器模式",
			Value = (ToolModeEnum)1
		},
		new SelectedInfo<ToolModeEnum>
		{
			Label = "筛选模式",
			Value = (ToolModeEnum)2
		}
	};

	public SettingPage()
	{
		InitializeComponent();
	}

	private void Picker_SelectedAppThemeIndexChanged(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Picker)sender).SelectedIndex;
		if (selectedIndex != -1)
		{
			SettingOption.Instance.AppTheme = AppThemes[selectedIndex].Value;
		}
	}

	private void Picker_SelectedTongJiResultSeparatorsIndexChanged(object sender, EventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		int selectedIndex = ((Picker)sender).SelectedIndex;
		if (selectedIndex != -1)
		{
			SettingOption.Instance.TongJiResultSeparator = TongJiResultSeparators[selectedIndex].Value;
		}
	}

	private void me_Loaded(object sender, EventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		for (int i = 0; i < AppThemes.Length; i++)
		{
			if (AppThemes[i].Value == SettingOption.Instance.AppTheme)
			{
				AppThemeSelectedIndex = i;
				break;
			}
		}
		for (int j = 0; j < TongJiResultSeparators.Length; j++)
		{
			if (TongJiResultSeparators[j].Value == SettingOption.Instance.TongJiResultSeparator)
			{
				TongJiResultSeparatorsIndex = j;
				break;
			}
		}
	}

	[GeneratedCode("Microsoft.Maui.Controls.SourceGen", "1.0.0.0")]
	[MemberNotNull("me")]
	[MemberNotNull("mDatePicker")]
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
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_022f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0239: Expected Obj, but got Unknown
		//IL_0234: Unknown result type (might be due to invalid IL or missing references)
		//IL_023e: Expected Obj, but got Unknown
		//IL_0272: Unknown result type (might be due to invalid IL or missing references)
		//IL_0277: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Expected Obj, but got Unknown
		//IL_027f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0284: Unknown result type (might be due to invalid IL or missing references)
		//IL_028a: Expected Obj, but got Unknown
		//IL_028c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0291: Unknown result type (might be due to invalid IL or missing references)
		//IL_0297: Expected Obj, but got Unknown
		//IL_0297: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Expected Obj, but got Unknown
		//IL_02cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Expected Obj, but got Unknown
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02da: Expected Obj, but got Unknown
		//IL_034d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0377: Unknown result type (might be due to invalid IL or missing references)
		//IL_0381: Expected Obj, but got Unknown
		//IL_037c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0386: Expected Obj, but got Unknown
		//IL_038d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0392: Unknown result type (might be due to invalid IL or missing references)
		//IL_03b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_03c6: Expected Obj, but got Unknown
		//IL_03d6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0451: Unknown result type (might be due to invalid IL or missing references)
		//IL_049b: Unknown result type (might be due to invalid IL or missing references)
		//IL_04a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0524: Unknown result type (might be due to invalid IL or missing references)
		//IL_0529: Unknown result type (might be due to invalid IL or missing references)
		//IL_052c: Expected Obj, but got Unknown
		//IL_0531: Expected Obj, but got Unknown
		//IL_0531: Unknown result type (might be due to invalid IL or missing references)
		//IL_0543: Unknown result type (might be due to invalid IL or missing references)
		//IL_055a: Expected Obj, but got Unknown
		//IL_0570: Unknown result type (might be due to invalid IL or missing references)
		//IL_0575: Unknown result type (might be due to invalid IL or missing references)
		//IL_0580: Unknown result type (might be due to invalid IL or missing references)
		//IL_0585: Unknown result type (might be due to invalid IL or missing references)
		//IL_0595: Unknown result type (might be due to invalid IL or missing references)
		//IL_05a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_05f9: Expected Obj, but got Unknown
		//IL_05f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_05fe: Expected Obj, but got Unknown
		//IL_0603: Expected Obj, but got Unknown
		//IL_0621: Unknown result type (might be due to invalid IL or missing references)
		//IL_0626: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_06b3: Expected Obj, but got Unknown
		//IL_06b8: Expected Obj, but got Unknown
		//IL_06b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_06e1: Expected Obj, but got Unknown
		//IL_06fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_070a: Unknown result type (might be due to invalid IL or missing references)
		//IL_070f: Unknown result type (might be due to invalid IL or missing references)
		//IL_071f: Unknown result type (might be due to invalid IL or missing references)
		//IL_072f: Unknown result type (might be due to invalid IL or missing references)
		//IL_073f: Unknown result type (might be due to invalid IL or missing references)
		//IL_074f: Unknown result type (might be due to invalid IL or missing references)
		//IL_075f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0783: Expected Obj, but got Unknown
		//IL_077e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0788: Expected Obj, but got Unknown
		//IL_078d: Expected Obj, but got Unknown
		//IL_07ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_07b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07bb: Unknown result type (might be due to invalid IL or missing references)
		//IL_07c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_07f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0800: Unknown result type (might be due to invalid IL or missing references)
		//IL_0810: Unknown result type (might be due to invalid IL or missing references)
		//IL_0834: Expected Obj, but got Unknown
		//IL_082f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0839: Expected Obj, but got Unknown
		//IL_083e: Expected Obj, but got Unknown
		//IL_08f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_092a: Unknown result type (might be due to invalid IL or missing references)
		//IL_092f: Unknown result type (might be due to invalid IL or missing references)
		//IL_093a: Unknown result type (might be due to invalid IL or missing references)
		//IL_093f: Unknown result type (might be due to invalid IL or missing references)
		//IL_094f: Unknown result type (might be due to invalid IL or missing references)
		//IL_095f: Unknown result type (might be due to invalid IL or missing references)
		//IL_096f: Unknown result type (might be due to invalid IL or missing references)
		//IL_097f: Unknown result type (might be due to invalid IL or missing references)
		//IL_098f: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b3: Expected Obj, but got Unknown
		//IL_09ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_09b8: Expected Obj, but got Unknown
		//IL_09bd: Expected Obj, but got Unknown
		//IL_0a24: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a77: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a82: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a87: Unknown result type (might be due to invalid IL or missing references)
		//IL_0a97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0aa7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ab7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ac7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ad7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0afb: Expected Obj, but got Unknown
		//IL_0af6: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b00: Expected Obj, but got Unknown
		//IL_0b05: Expected Obj, but got Unknown
		//IL_0b36: Unknown result type (might be due to invalid IL or missing references)
		//IL_0b81: Unknown result type (might be due to invalid IL or missing references)
		//IL_0be7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c34: Unknown result type (might be due to invalid IL or missing references)
		//IL_0c39: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cc6: Expected Obj, but got Unknown
		//IL_0ccb: Expected Obj, but got Unknown
		//IL_0ccb: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cdd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0cf4: Expected Obj, but got Unknown
		//IL_0d0d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d12: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d1d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d22: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d32: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d42: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d52: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d62: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d72: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d96: Expected Obj, but got Unknown
		//IL_0d91: Unknown result type (might be due to invalid IL or missing references)
		//IL_0d9b: Expected Obj, but got Unknown
		//IL_0da0: Expected Obj, but got Unknown
		//IL_0dbe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0dc3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e50: Expected Obj, but got Unknown
		//IL_0e55: Expected Obj, but got Unknown
		//IL_0e55: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e67: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e7e: Expected Obj, but got Unknown
		//IL_0e97: Unknown result type (might be due to invalid IL or missing references)
		//IL_0e9c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ea7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eac: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ebc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0ecc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0edc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0eec: Unknown result type (might be due to invalid IL or missing references)
		//IL_0efc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f20: Expected Obj, but got Unknown
		//IL_0f1b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f25: Expected Obj, but got Unknown
		//IL_0f2a: Expected Obj, but got Unknown
		//IL_0f48: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f4d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f58: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f5d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f6d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f7d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f8d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0f9d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fad: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd1: Expected Obj, but got Unknown
		//IL_0fcc: Unknown result type (might be due to invalid IL or missing references)
		//IL_0fd6: Expected Obj, but got Unknown
		//IL_0fdb: Expected Obj, but got Unknown
		StatusBarView val = new StatusBarView();
		Label val2 = new Label();
		ReferenceExtension val3 = new ReferenceExtension();
		BindingExtension val4 = new BindingExtension();
		ReferenceExtension val5 = new ReferenceExtension();
		BindingExtension val6 = new BindingExtension();
		BindingExtension val7 = new BindingExtension();
		Picker val8 = new Picker();
		FlexLayout val9 = new FlexLayout();
		Border val10 = new Border();
		Label val11 = new Label();
		SettingOption instance = SettingOption.Instance;
		BindingExtension val12 = new BindingExtension();
		Switch val13 = new Switch();
		FlexLayout val14 = new FlexLayout();
		Label val15 = new Label();
		BallManager instance2 = BallManager.Instance;
		BindingExtension val16 = new BindingExtension();
		DatePicker val17 = new DatePicker();
		FlexLayout val18 = new FlexLayout();
		Label val19 = new Label();
		ReferenceExtension val20 = new ReferenceExtension();
		BindingExtension val21 = new BindingExtension();
		ReferenceExtension val22 = new ReferenceExtension();
		BindingExtension val23 = new BindingExtension();
		BindingExtension val24 = new BindingExtension();
		Picker val25 = new Picker();
		FlexLayout val26 = new FlexLayout();
		VerticalStackLayout val27 = new VerticalStackLayout();
		Border val28 = new Border();
		ScrollView val29 = new ScrollView();
		NavigationBarView val30 = new NavigationBarView();
		Grid val31 = new Grid();
		SettingPage settingPage;
		NameScope val32 = (NameScope)(((object)NameScope.GetNameScope((BindableObject)(object)(settingPage = this))) ?? ((object)new NameScope()));
		NameScope.SetNameScope((BindableObject)(object)settingPage, (INameScope)(object)val32);
		((INameScope)val32).RegisterName("me", (object)settingPage);
		if (((Element)settingPage).StyleId == null)
		{
			((Element)settingPage).StyleId = "me";
		}
		((Element)val31).transientNamescope = (INameScope)(object)val32;
		((Element)val).transientNamescope = (INameScope)(object)val32;
		((Element)val29).transientNamescope = (INameScope)(object)val32;
		((Element)val28).transientNamescope = (INameScope)(object)val32;
		((Element)val27).transientNamescope = (INameScope)(object)val32;
		((Element)val9).transientNamescope = (INameScope)(object)val32;
		((Element)val2).transientNamescope = (INameScope)(object)val32;
		((Element)val8).transientNamescope = (INameScope)(object)val32;
		((Element)val10).transientNamescope = (INameScope)(object)val32;
		((Element)val14).transientNamescope = (INameScope)(object)val32;
		((Element)val11).transientNamescope = (INameScope)(object)val32;
		((Element)val13).transientNamescope = (INameScope)(object)val32;
		((Element)val18).transientNamescope = (INameScope)(object)val32;
		((Element)val15).transientNamescope = (INameScope)(object)val32;
		((Element)val17).transientNamescope = (INameScope)(object)val32;
		((INameScope)val32).RegisterName("mDatePicker", (object)val17);
		if (((Element)val17).StyleId == null)
		{
			((Element)val17).StyleId = "mDatePicker";
		}
		((Element)val26).transientNamescope = (INameScope)(object)val32;
		((Element)val19).transientNamescope = (INameScope)(object)val32;
		((Element)val25).transientNamescope = (INameScope)(object)val32;
		((Element)val30).transientNamescope = (INameScope)(object)val32;
		me = (ContentPage)(object)settingPage;
		mDatePicker = val17;
		((BindableObject)settingPage).SetValue(Shell.NavBarIsVisibleProperty, (object)false);
		((BindableObject)settingPage).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)settingPage).SetValue(Page.TitleProperty, (object)"设置");
		((VisualElement)settingPage).Loaded += settingPage.me_Loaded;
		((BindableObject)val31).SetValue(Grid.RowDefinitionsProperty, (object)new RowDefinitionCollection(new RowDefinition[3]
		{
			new RowDefinition(GridLength.Auto),
			new RowDefinition(GridLength.Star),
			new RowDefinition(GridLength.Auto)
		}));
		((BindableObject)val).SetValue(StatusBarView.TitleProperty, (object)"设置");
		((BindableObject)val).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(32f / 255f, 31f / 255f, 31f / 255f, 1f)));
		((BindableObject)val).SetValue(StatusBarView.BackArrowColorProperty, (object)Colors.White);
		((BindableObject)val).SetValue(StatusBarView.TextColorProperty, (object)Colors.White);
		((Layout)val31).Children.Add((IView)(object)val);
		((BindableObject)val29).SetValue(Grid.RowProperty, (object)1);
		((BindableObject)val29).SetValue(ScrollView.OrientationProperty, (object)(ScrollOrientation)0);
		((BindableObject)val29).SetValue(ScrollView.VerticalScrollBarVisibilityProperty, (object)(ScrollBarVisibility)2);
		((BindableObject)val29).SetValue(View.MarginProperty, (object)new Thickness(20.0));
		((BindableObject)val28).SetValue(VisualElement.BackgroundProperty, (object)new SolidColorBrush(new Color(79f / 255f, 77f / 255f, 77f / 255f, 1f)));
		((BindableObject)val28).SetValue(Border.StrokeShapeProperty, (object)new RoundRectangle
		{
			CornerRadius = new CornerRadius(4.0, 4.0, 4.0, 4.0)
		});
		((BindableObject)val28).SetValue(Border.PaddingProperty, (object)new Thickness(20.0));
		((BindableObject)val28).SetValue(Border.StrokeThicknessProperty, (object)0.0);
		((BindableObject)val27).SetValue(StackBase.SpacingProperty, (object)10.0);
		((BindableObject)val9).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		((BindableObject)val2).SetValue(Label.TextProperty, (object)"当前界面主题");
		((BindableObject)val2).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val2).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val9).Children.Add((IView)(object)val2);
		((BindableObject)val8).SetValue(Picker.TextColorProperty, (object)Colors.White);
		((BindableObject)val8).SetValue(Picker.TitleColorProperty, (object)Colors.White);
		val3.Name = "me";
		XamlServiceProvider val33 = new XamlServiceProvider();
		Type? typeFromHandle = typeof(IProvideValueTarget);
		object[] array = new object[0 + 8];
		array[0] = val4;
		array[1] = val8;
		array[2] = val9;
		array[3] = val27;
		array[4] = val28;
		array[5] = val29;
		array[6] = val31;
		array[7] = settingPage;
		SimpleValueTargetProvider val34 = new SimpleValueTargetProvider(array, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[9] { val32, val32, val32, val32, val32, val32, val32, val32, val32 }, (object)settingPage);
		object obj = (object)val34;
		val33.Add(typeFromHandle, (object)val34);
		val33.Add(typeof(IReferenceProvider), obj);
		val33.Add(typeof(IRootObjectProvider), obj);
		object source = ((IMarkupExtension)val3).ProvideValue((IServiceProvider)val33);
		val4.Source = source;
		val4.Path = "AppThemeSelectedIndex";
		XamlServiceProvider val35 = new XamlServiceProvider();
		Type? typeFromHandle2 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val36 = new XmlNamespaceResolver();
		val36.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val36.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val36.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val36.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool;assembly=QFApp");
		val36.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val36.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val35.Add(typeFromHandle2, (object)new XamlTypeResolver((IXmlNamespaceResolver)val36, typeof(SettingPage).Assembly));
		BindingBase val37 = ((IMarkupExtension<BindingBase>)(object)val4).ProvideValue((IServiceProvider)val35);
		((BindableObject)val8).SetBinding(Picker.SelectedIndexProperty, val37);
		val5.Name = "me";
		XamlServiceProvider val38 = new XamlServiceProvider();
		Type? typeFromHandle3 = typeof(IProvideValueTarget);
		object[] array2 = new object[0 + 8];
		array2[0] = val6;
		array2[1] = val8;
		array2[2] = val9;
		array2[3] = val27;
		array2[4] = val28;
		array2[5] = val29;
		array2[6] = val31;
		array2[7] = settingPage;
		SimpleValueTargetProvider val39 = new SimpleValueTargetProvider(array2, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[9] { val32, val32, val32, val32, val32, val32, val32, val32, val32 }, (object)settingPage);
		object obj2 = (object)val39;
		val38.Add(typeFromHandle3, (object)val39);
		val38.Add(typeof(IReferenceProvider), obj2);
		val38.Add(typeof(IRootObjectProvider), obj2);
		object source2 = ((IMarkupExtension)val5).ProvideValue((IServiceProvider)val38);
		val6.Source = source2;
		val6.Path = "AppThemes";
		XamlServiceProvider val40 = new XamlServiceProvider();
		Type? typeFromHandle4 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val41 = new XmlNamespaceResolver();
		val41.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val41.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val41.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val41.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool;assembly=QFApp");
		val41.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val41.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val40.Add(typeFromHandle4, (object)new XamlTypeResolver((IXmlNamespaceResolver)val41, typeof(SettingPage).Assembly));
		BindingBase val42 = ((IMarkupExtension<BindingBase>)(object)val6).ProvideValue((IServiceProvider)val40);
		((BindableObject)val8).SetBinding(Picker.ItemsSourceProperty, val42);
		val7.Path = "Label";
		XamlServiceProvider val43 = new XamlServiceProvider();
		Type? typeFromHandle5 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val44 = new XmlNamespaceResolver();
		val44.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val44.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val44.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val44.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool;assembly=QFApp");
		val44.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val44.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val43.Add(typeFromHandle5, (object)new XamlTypeResolver((IXmlNamespaceResolver)val44, typeof(SettingPage).Assembly));
		BindingBase itemDisplayBinding = ((IMarkupExtension<BindingBase>)(object)val7).ProvideValue((IServiceProvider)val43);
		val8.ItemDisplayBinding = itemDisplayBinding;
		((BindableObject)val8).SetValue(VisualElement.WidthRequestProperty, (object)100.0);
		val8.SelectedIndexChanged += settingPage.Picker_SelectedAppThemeIndexChanged;
		((Layout)val9).Children.Add((IView)(object)val8);
		((Layout)val27).Children.Add((IView)(object)val9);
		((BindableObject)val10).SetValue(Border.StrokeThicknessProperty, (object)0.2);
		((Layout)val27).Children.Add((IView)(object)val10);
		((BindableObject)val14).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		((BindableObject)val11).SetValue(Label.TextProperty, (object)"启动震动反馈");
		((BindableObject)val11).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val11).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val14).Children.Add((IView)(object)val11);
		val12.Source = instance;
		val12.Path = "EnableHapticFeedback";
		XamlServiceProvider val45 = new XamlServiceProvider();
		Type? typeFromHandle6 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val46 = new XmlNamespaceResolver();
		val46.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val46.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val46.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val46.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool;assembly=QFApp");
		val46.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val46.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val45.Add(typeFromHandle6, (object)new XamlTypeResolver((IXmlNamespaceResolver)val46, typeof(SettingPage).Assembly));
		BindingBase val47 = ((IMarkupExtension<BindingBase>)(object)val12).ProvideValue((IServiceProvider)val45);
		((BindableObject)val13).SetBinding(Switch.IsToggledProperty, val47);
		((Layout)val14).Children.Add((IView)(object)val13);
		((Layout)val27).Children.Add((IView)(object)val14);
		((BindableObject)val18).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		((BindableObject)val15).SetValue(Label.TextProperty, (object)"生肖计算日期(临时切换)");
		((BindableObject)val15).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val15).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val18).Children.Add((IView)(object)val15);
		((BindableObject)val17).SetValue(VisualElement.OpacityProperty, (object)0.7);
		val16.Source = instance2;
		val16.Path = "CreateTime";
		XamlServiceProvider val48 = new XamlServiceProvider();
		Type? typeFromHandle7 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val49 = new XmlNamespaceResolver();
		val49.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val49.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val49.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val49.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool;assembly=QFApp");
		val49.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val49.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val48.Add(typeFromHandle7, (object)new XamlTypeResolver((IXmlNamespaceResolver)val49, typeof(SettingPage).Assembly));
		BindingBase val50 = ((IMarkupExtension<BindingBase>)(object)val16).ProvideValue((IServiceProvider)val48);
		((BindableObject)val17).SetBinding(DatePicker.DateProperty, val50);
		((BindableObject)val17).SetValue(DatePicker.FontSizeProperty, (object)12.0);
		((BindableObject)val17).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.End);
		((BindableObject)val17).SetValue(DatePicker.TextColorProperty, (object)Colors.NavajoWhite);
		((BindableObject)val17).SetValue(View.MarginProperty, (object)new Thickness(10.0, 0.0, 0.0, 0.0));
		((Layout)val18).Children.Add((IView)(object)val17);
		((Layout)val27).Children.Add((IView)(object)val18);
		((BindableObject)val26).SetValue(FlexLayout.JustifyContentProperty, (object)(FlexJustify)5);
		((BindableObject)val19).SetValue(Label.TextProperty, (object)"统计器结果分隔符");
		((BindableObject)val19).SetValue(Label.TextColorProperty, (object)Colors.White);
		((BindableObject)val19).SetValue(View.VerticalOptionsProperty, (object)LayoutOptions.Center);
		((Layout)val26).Children.Add((IView)(object)val19);
		((BindableObject)val25).SetValue(Picker.TextColorProperty, (object)Colors.White);
		((BindableObject)val25).SetValue(Picker.TitleColorProperty, (object)Colors.White);
		val20.Name = "me";
		XamlServiceProvider val51 = new XamlServiceProvider();
		Type? typeFromHandle8 = typeof(IProvideValueTarget);
		object[] array3 = new object[0 + 8];
		array3[0] = val21;
		array3[1] = val25;
		array3[2] = val26;
		array3[3] = val27;
		array3[4] = val28;
		array3[5] = val29;
		array3[6] = val31;
		array3[7] = settingPage;
		SimpleValueTargetProvider val52 = new SimpleValueTargetProvider(array3, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[9] { val32, val32, val32, val32, val32, val32, val32, val32, val32 }, (object)settingPage);
		object obj3 = (object)val52;
		val51.Add(typeFromHandle8, (object)val52);
		val51.Add(typeof(IReferenceProvider), obj3);
		val51.Add(typeof(IRootObjectProvider), obj3);
		object source3 = ((IMarkupExtension)val20).ProvideValue((IServiceProvider)val51);
		val21.Source = source3;
		val21.Path = "TongJiResultSeparatorsIndex";
		XamlServiceProvider val53 = new XamlServiceProvider();
		Type? typeFromHandle9 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val54 = new XmlNamespaceResolver();
		val54.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val54.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val54.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val54.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool;assembly=QFApp");
		val54.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val54.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val53.Add(typeFromHandle9, (object)new XamlTypeResolver((IXmlNamespaceResolver)val54, typeof(SettingPage).Assembly));
		BindingBase val55 = ((IMarkupExtension<BindingBase>)(object)val21).ProvideValue((IServiceProvider)val53);
		((BindableObject)val25).SetBinding(Picker.SelectedIndexProperty, val55);
		val22.Name = "me";
		XamlServiceProvider val56 = new XamlServiceProvider();
		Type? typeFromHandle10 = typeof(IProvideValueTarget);
		object[] array4 = new object[0 + 8];
		array4[0] = val23;
		array4[1] = val25;
		array4[2] = val26;
		array4[3] = val27;
		array4[4] = val28;
		array4[5] = val29;
		array4[6] = val31;
		array4[7] = settingPage;
		SimpleValueTargetProvider val57 = new SimpleValueTargetProvider(array4, (object)typeof(BindingExtension).GetRuntimeProperty("Source"), (INameScope[])(object)new NameScope[9] { val32, val32, val32, val32, val32, val32, val32, val32, val32 }, (object)settingPage);
		object obj4 = (object)val57;
		val56.Add(typeFromHandle10, (object)val57);
		val56.Add(typeof(IReferenceProvider), obj4);
		val56.Add(typeof(IRootObjectProvider), obj4);
		object source4 = ((IMarkupExtension)val22).ProvideValue((IServiceProvider)val56);
		val23.Source = source4;
		val23.Path = "TongJiResultSeparators";
		XamlServiceProvider val58 = new XamlServiceProvider();
		Type? typeFromHandle11 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val59 = new XmlNamespaceResolver();
		val59.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val59.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val59.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val59.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool;assembly=QFApp");
		val59.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val59.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val58.Add(typeFromHandle11, (object)new XamlTypeResolver((IXmlNamespaceResolver)val59, typeof(SettingPage).Assembly));
		BindingBase val60 = ((IMarkupExtension<BindingBase>)(object)val23).ProvideValue((IServiceProvider)val58);
		((BindableObject)val25).SetBinding(Picker.ItemsSourceProperty, val60);
		val24.Path = "Label";
		XamlServiceProvider val61 = new XamlServiceProvider();
		Type? typeFromHandle12 = typeof(IXamlTypeResolver);
		XmlNamespaceResolver val62 = new XmlNamespaceResolver();
		val62.Add("", "http://schemas.microsoft.com/dotnet/2021/maui");
		val62.Add("x", "http://schemas.microsoft.com/winfx/2009/xaml");
		val62.Add("model", "clr-namespace:QFApp.Services.HeCai.mvcs.model.tm_tool;assembly=QFApp");
		val62.Add("controller", "clr-namespace:QFApp.Services.HeCai.mvcs.controller.tm_tool;assembly=QFApp");
		val62.Add("mi", "http://www.aathifmahir.com/dotnet/2022/maui/icons");
		val62.Add("QFApp.Services.HeCai", "clr-namespace:QFApp.Services.HeCai.mvcs.view.componts;assembly=QFApp");
		val61.Add(typeFromHandle12, (object)new XamlTypeResolver((IXmlNamespaceResolver)val62, typeof(SettingPage).Assembly));
		BindingBase itemDisplayBinding2 = ((IMarkupExtension<BindingBase>)(object)val24).ProvideValue((IServiceProvider)val61);
		val25.ItemDisplayBinding = itemDisplayBinding2;
		((BindableObject)val25).SetValue(VisualElement.WidthRequestProperty, (object)100.0);
		val25.SelectedIndexChanged += settingPage.Picker_SelectedTongJiResultSeparatorsIndexChanged;
		((Layout)val26).Children.Add((IView)(object)val25);
		((Layout)val27).Children.Add((IView)(object)val26);
		((BindableObject)val28).SetValue(Border.ContentProperty, (object)val27);
		val29.Content = (View)(object)val28;
		((Layout)val31).Children.Add((IView)(object)val29);
		((BindableObject)val30).SetValue(Grid.RowProperty, (object)2);
		((Layout)val31).Children.Add((IView)(object)val30);
		((BindableObject)settingPage).SetValue(ContentPage.ContentProperty, (object)val31);
	}
}
