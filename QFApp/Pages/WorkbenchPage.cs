using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Layouts;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>通用计算台：一个引擎，六种用法（查询/验证/批量/号码统计/结果综合/分组）。</summary>
public class WorkbenchPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private static List<int[]> _pool;

	private readonly string _mode;
	private readonly Picker _sort = new Picker { Title = "号码球序" };
	private readonly Picker _level = new Picker { Title = "公式级别" };
	private readonly Picker _period = new Picker { Title = "查询期" };
	/// <summary>
	/// 公式显示格式（源码窗口1 IDD_XY_DIALOG1 COMBO5，Dth742.rc 253；DLGINIT 里的 6 项，
	/// 顺序就是 m_anXy1SetValue[8] 的 0..5；BaseData.cpp 32337-32353 的分支文案与之一致）。
	/// 0 带数值带结果 / 1 带数值无结果 / 2 无数值带结果 / 3 无数值无结果 / 4 不显示公式 / 5 只分析不显示
	/// </summary>
	private static readonly string[] ShowModeNames =
	{
		"带数值带结果", "带数值无结果", "无数值带结果", "无数值无结果", "不显示公式", "只分析不显示"
	};
	private readonly Picker _showMode = new Picker { Title = "公式显示格式" };
	private readonly Picker _display = new Picker { Title = "显示方式" };
	// 源码默认值（BaseData.cpp 18172-18175 / 18162-18165）：保存公式 [16]=0、专用格式 [14]=0。
	private readonly CheckBox _saveFormula = new CheckBox { IsChecked = false };
	private readonly CheckBox _zyk = new CheckBox();
	private readonly CheckBox _excludeSame = new CheckBox();
	private readonly CheckBox _forceParam = new CheckBox();
	private readonly CheckBox _limitFind = new CheckBox();
	private readonly CheckBox _history = new CheckBox();
	private readonly Entry _excludeN = new Entry { Text = "10", WidthRequest = 60, Keyboard = Keyboard.Numeric };
	private readonly Entry _findN = new Entry { Text = "200", WidthRequest = 70, Keyboard = Keyboard.Numeric };
	private readonly Entry _historyN = new Entry { Text = "1", WidthRequest = 60, Keyboard = Keyboard.Numeric };
	private readonly Button _pickParams = new Button { Text = "已选 0 个", FontSize = 12, HeightRequest = 34, CornerRadius = 8, BackgroundColor = Color.FromArgb("#F1F6FF"), TextColor = Color.FromArgb("#1E4FD8") };
	private static bool s_sortSize = false;   // false=落球序，true=大小序
	private static int s_level = 0;
	private readonly Picker _stage = new Picker { Title = "阶段", WidthRequest = 78 };
	private readonly Entry _stageN = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 56 };
	private static int s_stageKind = 0, s_stageN = 10;
	private static int s_displayMode = 0;
	private readonly ActivityIndicator _busy = new ActivityIndicator { IsRunning = false, IsVisible = false, Color = Color.FromArgb("#2F6BFF") };
	private Button _stopBtn;
	private readonly ProgressBar _pbar = new ProgressBar { Progress = 0, IsVisible = false, HeightRequest = 4 };
	// 计算进度：照原版状态栏「开始时间(13:35:58), 正进行3262623次计算...」
	private readonly Label _progText = new Label { FontSize = 11, TextColor = SubColor, IsVisible = false };
	// 统一的「计算中… N/M 组合 + 暂停/中断」进度卡（见 Pages/CalcProgressCard.cs）
	private CalcProgressCard _calcCard;
	private IDispatcherTimer _progTimer;
	private readonly Entry _termsN = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 80 };
	private readonly Entry _groupSize = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 70 };
	private readonly Entry _minCount = new Entry { Text = "3", Keyboard = Keyboard.Numeric, WidthRequest = 70 };
	private readonly Entry _topN = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 70 };
	private readonly Picker _terms = new Picker { Title = "项数" };
	private readonly Picker _class = new Picker { Title = "公式类", WidthRequest = 130 };
	private readonly Picker _func = new Picker { Title = "功能" };
	private readonly Entry _paramA = new Entry { Placeholder = "参数A", Keyboard = Keyboard.Numeric, WidthRequest = 130 };
	private readonly Entry _paramB = new Entry { Placeholder = "参数B", Keyboard = Keyboard.Numeric, WidthRequest = 130 };
	private readonly Label _funcNote = new Label { FontSize = 11, TextColor = SubColor };
	// 基准期显示：基准 2026-342（最新开出）→ 算 343 期
	private Label _baseNote;
	private bool _fillingPeriod;
	private string _periodNotice = "";
	// 功能注解：跟着「功能选择」实时变（小字、默认 3 行、可展开）
	private Label _funcDoc;
	private Button _funcDocMore;
	private bool _funcDocExpanded;
	// 官方帮助原文（APK assets/help/window1..9.txt，见 Services/WindowHelp.cs）：
	// 同一张「功能注解」卡里放最上面，默认 3 行、可展开；正文下面才是逐功能手写注解。
	private Label _helpDoc;
	private Button _helpMore;
	private bool _helpExpanded;
	private View _paramARow;
	private View _paramBRow;
	private WindowSpec _spec;
	private readonly Entry _mod = new Entry { Text = "49", Keyboard = Keyboard.Numeric, WidthRequest = 70, IsReadOnly = true };
	private readonly Entry _left = new Entry { Text = "0", Keyboard = Keyboard.Numeric, WidthRequest = 50 };
	private readonly Entry _right = new Entry { Text = "0", Keyboard = Keyboard.Numeric, WidthRequest = 50 };
	private static int s_left = 0, s_right = 0;
	private readonly CheckBox _region = new CheckBox { IsChecked = false, Color = Color.FromArgb("#2F6BFF") };
	private static bool s_region = false;
	private static int s_mod = 49;
	private static int s_dir = 6;   // 计算方向：0..5 平码一~六，6 特别号
	private readonly Picker _dir = new Picker { Title = "计算方向", WidthRequest = 110 };
	private readonly Label _out = new Label { FontSize = 18, TextColor = TitleColor, FontFamily = "Menlo", LineHeight = 1.35, LineBreakMode = LineBreakMode.WordWrap };
	private readonly Label _info = new Label { FontSize = 12, TextColor = SubColor };
	/// <summary>从公式库导入的公式（窗口1 用；非空时查询只算这些，不再用参数池）。</summary>
	private string _imported = "";

	// ---------- 界面记忆（统一走 Services/UiState.cs，键 = ui.window{N}.xxx） ----------
	/// <summary>本页负责的窗口编号（query=1、verify=2 … group=6）。六个窗口各记一份，互不串味。</summary>
	private readonly int _win;
	/// <summary>记忆器：构造末尾 Load()，控件一改就写（200ms 防抖），离开页面 SaveNow() 兜底。</summary>
	private readonly UiBinder _ui;

	public WorkbenchPage(string mode)
	{
		_mode = mode;
		_win = WindowOf(mode);
		_ui = new UiBinder(_win);
		Title = TitleOf(mode);
		// 项数：1..36（原版「设置公式项数」范围 1..36），用全屏列表选，不再用 iOS 原生小滚轮
		for (int i = 1; i <= 36; i++) _terms.Items.Add(CnNum(i) + "项");
		_terms.SelectedIndex = 5;   // 原版默认六项

		// 属性类型：显示成「肖位类[模12]」这种原版写法
		for (int ci = 0; ci < MxyEngine.ClassNames.Length; ci++)
		{
			_class.Items.Add(MxyEngine.ClassNames[ci] + "[模" + MxyEngine.ClassMods[ci] + "]");
		}
		// 默认对齐原版：尾数类[模10]
		for (int ci = 0; ci < MxyEngine.ClassNames.Length; ci++) { if (MxyEngine.ClassNames[ci].Contains("尾数")) { _class.SelectedIndex = ci; break; } }
		_mod.Text = MxyEngine.ClassMods[0].ToString();
		_class.SelectedIndexChanged += delegate
		{
			int i = _class.SelectedIndex;
			if (i >= 0 && i < MxyEngine.ClassMods.Length) _mod.Text = MxyEngine.ClassMods[i].ToString();
		};

		// 号码球序
		_sort.Items.Add("落球序");
		_sort.Items.Add("大小序");
		_sort.SelectedIndex = 0;
		_sort.SelectedIndexChanged += delegate { s_sortSize = _sort.SelectedIndex == 1; };

		// 公式级别：源码窗口1 IDC_XIAOYAO1_COMBO2（rc 239），项来自 m_astrXyClassName[0..22]
		// （BaseData.cpp 185-210），XiaoYaoDlg.cpp 3147-3158 用 AddString 装载、默认 SetCurSel([2]=0)。
		// 文案逐字照源码，0..22；不是写死的显示值，点开就是这 23 项。
		_level.Items.Add("一级公式");                       // 0
		_level.Items.Add("X期内命中Y期");                    // 1
		_level.Items.Add("X期内不命中Y期");                  // 2
		_level.Items.Add("X期内只命中Y期");                  // 3
		_level.Items.Add("X期内只命中Y-Z期");                // 4
		_level.Items.Add("二级公式");                       // 5
		_level.Items.Add("三级公式");                       // 6
		_level.Items.Add("四级公式");                       // 7
		_level.Items.Add("五级公式");                       // 8
		_level.Items.Add("六级公式");                       // 9
		_level.Items.Add("七级公式");                       // 10
		_level.Items.Add("八级公式");                       // 11
		_level.Items.Add("九级公式");                       // 12
		_level.Items.Add("十级公式");                       // 13
		_level.Items.Add("十一级公式");                     // 14
		_level.Items.Add("十二级公式");                     // 15
		_level.Items.Add("X期内只命中Y期再连对Z期");           // 16
		_level.Items.Add("X期内只命中Y期再连错Z期");           // 17
		_level.Items.Add("X期内只命中Y-Z期再连对M期");         // 18
		_level.Items.Add("X期内只命中Y-Z期再连错M期");         // 19
		_level.Items.Add("X期最大连中Y期再连对Z期");           // 20
		_level.Items.Add("X期最大连错Y期再连错Z期");           // 21
		_level.Items.Add("未筛选的顺序全公式集");             // 22
		_level.SelectedIndex = 0;   // 源码默认 m_anXy1SetValue[2]=0 = 一级公式
		_level.SelectedIndexChanged += delegate { s_level = _level.SelectedIndex; };
		_stage.Items.Add("连准");
		_stage.Items.Add("连错");
		_stage.SelectedIndex = 0;
		_stage.SelectedIndexChanged += delegate { s_stageKind = _stage.SelectedIndex; };
		_stageN.TextChanged += delegate
		{
			int v;
			if (int.TryParse((_stageN.Text ?? "").Trim(), out v))
			{
				if (v < 1) { _stageN.Text = "1"; v = 1; }
				if (v > 1500) { _stageN.Text = "1500"; v = 1500; }
				s_stageN = v;
			}
		};

		// 公式显示格式（COMBO5，[8]）：默认 0 = 带数值带结果（BaseData.cpp 18135-18138 的 Ini 默认值 0）
		foreach (string name in ShowModeNames) _showMode.Items.Add(name);
		_showMode.SelectedIndex = 0;

		// 公式输出方式（COMBO11，[13]）：源码 DLGINIT 的 6 项，默认 0 = 公式在结果框显示。
		// 第 5 项源码是「公式添入批量窗口」（Dth742.rc DLGINIT / BaseData.cpp 32394），不是「批里」。
		foreach (string name in FormulaOutput.Names) _display.Items.Add(name);
		_display.SelectedIndex = 0;
		_display.SelectedIndexChanged += delegate { s_displayMode = _display.SelectedIndex; };

		// 专用格式（CHECK101）只有勾了「保存公式」（CHECK102）才可用：
		// XiaoYaoDlg.cpp 3214 / 10522：CHECK101->EnableWindow(m_anXy1SetValue[16] > 0)。
		_saveFormula.CheckedChanged += delegate
		{
			_zyk.IsEnabled = _saveFormula.IsChecked;
		};
		_zyk.IsEnabled = _saveFormula.IsChecked;

		// 参数按钮
		_pickParams.Clicked += delegate { _ = Navigation.PushAsync(new ParamSelectPage()); };
		UpdateParamButton();

		// 功能清单：按窗口取原版命名，缺的也列出来并标注
		_spec = WindowSpecs.Of(mode);
		foreach (string f in _spec.Funcs) _func.Items.Add(f);
		_func.SelectedIndex = 0;
		_func.SelectedIndexChanged += delegate { SyncFunc(); };
		_paramA.Placeholder = _spec.ParamAHint;
		_paramB.Placeholder = _spec.ParamBHint;

		// 计算方向：原版是 9 项 —— 特别号(6)、平码一~六(0~5)、纯平码(7)、平特码(8)
		_dir.Items.Add("特别号");
		_dir.Items.Add("平码一");
		_dir.Items.Add("平码二");
		_dir.Items.Add("平码三");
		_dir.Items.Add("平码四");
		_dir.Items.Add("平码五");
		_dir.Items.Add("平码六");
		_dir.Items.Add("纯平码");
		_dir.Items.Add("平特码");
		_dir.SelectedIndex = 0;
		s_dir = 6;
		_dir.SelectedIndexChanged += delegate
		{
			int i = _dir.SelectedIndex;
			if (i <= 0) s_dir = 6;
			else if (i <= 6) s_dir = i - 1;
			else s_dir = i;          // 7=纯平码, 8=平特码
		};

		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 6, Padding = new Thickness(12, 6, 12, 16) };
		
		root.Children.Add(_info);

		Border box = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(12)
		};
		VerticalStackLayout form = new VerticalStackLayout { Spacing = 10 };

		// ① 号码球序 / 计算方向 / 属性类型
		Grid r1 = ThreeCol();
		r1.Add(Field("号码球序", _sort), 0, 0);
		r1.Add(Field("计算方向", _dir), 1, 0);
		r1.Add(Field("属性类型", PickList.Attach(this, _class, "属性类型")), 2, 0);
		form.Children.Add(r1);

		// ② 公式级别
		Grid lv = new Grid { ColumnSpacing = 6 };
		lv.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		lv.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		lv.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		lv.Add(Field("公式级别", PickList.Attach(this, _level, "公式级别")), 0, 0);
		lv.Add(Field("阶段", _stage), 1, 0);
		lv.Add(Field("期数", _stageN), 2, 0);
		form.Children.Add(lv);

		// ③ 查询期 / 参数 / 项数
		Grid r3 = ThreeCol();
			r3.Add(Field("期次", PickList.Attach(this, _period, "期次")), 0, 0);
		r3.Add(Field("参数", _pickParams), 1, 0);
		r3.Add(Field("项数", PickList.Attach(this, _terms, "项数")), 2, 0);
		form.Children.Add(r3);

		// ④ 公式显示和保存：布局照 Dth742.rc 252-256 ——
		//    第 1 行 COMBO5「公式显示格式」 + 保存公式（CHECK102）；第 2 行 COMBO11「公式输出方式」 + 专用格式（CHECK101）。
		Border showBox = new Border
		{
			BackgroundColor = Color.FromArgb("#F7F9FC"),
			Stroke = Color.FromArgb("#E3E9F2"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 10 },
			Padding = new Thickness(10)
		};
		VerticalStackLayout showIn = new VerticalStackLayout { Spacing = 8 };
		showIn.Children.Add(new Label { Text = "公式显示和保存", FontSize = 11, TextColor = SubColor });

		Grid showRow1 = new Grid { ColumnSpacing = 8 };
		showRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		showRow1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		showRow1.Add(Field("公式显示格式", _showMode), 0, 0);
		showRow1.Add(Check("保存公式", _saveFormula), 1, 0);
		showIn.Children.Add(showRow1);

		Grid showRow2 = new Grid { ColumnSpacing = 8 };
		showRow2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		showRow2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		showRow2.Add(Field("公式输出方式", _display), 0, 0);
		showRow2.Add(Check("专用格式", _zyk), 1, 0);
		showIn.Children.Add(showRow2);
		showBox.Content = showIn;
		form.Children.Add(showBox);

		// ⑤ 排除相同 / 强制使用参数；只需要找到 / 历史分析
		Grid r5 = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Star }
			}
		};
		r5.Add(InlineCheck("排除相同", _excludeSame, _excludeN, "期公式"), 0, 0);
		r5.Add(Check("强制使用参数", _forceParam), 1, 0);
		form.Children.Add(r5);

		Grid r6 = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Star }
			}
		};
		r6.Add(InlineCheck("只需要找到", _limitFind, _findN, "条"), 0, 0);
		r6.Add(InlineCheck("历史分析", _history, _historyN, "期（最多100）"), 1, 0);
		form.Children.Add(r6);

		// ⑥ 左界 / 右界
		HorizontalStackLayout lr = new HorizontalStackLayout { Spacing = 8 };
		lr.Children.Add(new Label { Text = "左界", FontSize = 12, TextColor = SubColor, VerticalOptions = LayoutOptions.Center });
		lr.Children.Add(_left);
		lr.Children.Add(new Label { Text = "右界", FontSize = 12, TextColor = SubColor, VerticalOptions = LayoutOptions.Center });
		lr.Children.Add(_right);
		form.Children.Add(lr);

		// ⑦ 功能选择 + 处理按钮
		Grid r7 = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		r7.Add(Field("功能选择", PickList.Attach(this, _func, "功能选择")), 0, 0);
		Button run = new Button
		{
			Text = "🔍 处理选定功能",
			BackgroundColor = Color.FromArgb("#2F6BFF"),
			TextColor = Colors.White,
			CornerRadius = 10,
			HeightRequest = 40,
			VerticalOptions = LayoutOptions.End,
			Margin = new Thickness(8, 0, 0, 0)
		};
		run.Clicked += async delegate
		{
			QFApp.Services.RunGuard.ArmUser();
			_ = ComputeAsync();
		};
		r7.Add(run, 1, 0);
		_stopBtn = new Button
		{
			Text = "⏹ 停止",
			BackgroundColor = Color.FromArgb("#E5484D"),
			TextColor = Colors.White,
			CornerRadius = 10,
			HeightRequest = 40,
			IsVisible = false,
			VerticalOptions = LayoutOptions.End,
			Margin = new Thickness(6, 0, 0, 0)
		};
		_stopBtn.Clicked += delegate
		{
			XyProgress.RequestCancel();
			if (_stopBtn != null) { _stopBtn.Text = "正在停止…"; _stopBtn.IsEnabled = false; }
		};
		r7.Add(_stopBtn, 2, 0);
		form.Children.Add(r7);


		box.Content = form;
		_formHost = box;
		root.Children.Add(box);

		// 结果区：标题 + 放大缩小 + 三点菜单（照原版）
		Border outBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(8),
			// 结果区至少占半屏（约 55%），设置区只占上面一小截
			MinimumHeightRequest = 240,
			HeightRequest = Math.Max(340, ScreenHeightDip() * 0.55)
		};
		VerticalStackLayout outIn = new VerticalStackLayout { Spacing = 6 };

		Grid outHead = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		outHead.Add(new Label { Text = "🔍 统计结果", FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);

		// 复制：复制结果区**原文**（ResultPanel 用 FormattedText 上色，Label.Text 是空的，必须走 RawText）
		Button copy = new Button
		{
			Text = "📋",
			FontSize = 15,
			WidthRequest = 38,
			HeightRequest = 32,
			CornerRadius = 8,
			Padding = new Thickness(0),
			BackgroundColor = Colors.Transparent,
			TextColor = TitleColor
		};
		copy.Clicked += async delegate { await CopyAllAsync(copy); };
		outHead.Add(copy, 1, 0);

		Button expand = new Button
		{
			Text = "⤢",
			FontSize = 16,
			WidthRequest = 38,
			HeightRequest = 32,
			CornerRadius = 8,
			Padding = new Thickness(0),
			BackgroundColor = Colors.Transparent,
			TextColor = TitleColor
		};
		expand.Clicked += delegate { ToggleExpand(); };
		outHead.Add(expand, 2, 0);

		Button more = new Button
		{
			Text = "⋮",
			FontSize = 18,
			WidthRequest = 38,
			HeightRequest = 32,
			CornerRadius = 8,
			Padding = new Thickness(0),
			BackgroundColor = Colors.Transparent,
			TextColor = TitleColor
		};
		more.Clicked += delegate { _ = ShowResultMenu(more); };
		outHead.Add(more, 3, 0);

		outIn.Children.Add(outHead);
		_baseNote = new Label { FontSize = 10, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
		outIn.Children.Add(_baseNote);
		_calcCard = new CalcProgressCard();
		outIn.Children.Add(_calcCard);
		outIn.Children.Add(_busy);
		// 旧的细进度条不再显示：进度条 + 暂停/中断统一由 _calcCard 提供（统一样式）
		outIn.Children.Add(_progText);
		outIn.Children.Add(_runClock);
		outIn.Children.Add(_out);
		outBox.Content = outIn;
		_outHost = outBox;
		root.Children.Add(outBox);

		Content = WindowNav.Pin(this, Array.IndexOf(WindowNav.Modes, _mode), new ScrollView { Content = root });
		SyncFunc();
		HookSettings();
	}

	// ---------- 界面记忆（统一走 Services/UiState.cs；本页只声明「哪个控件记到哪个键」） ----------

	/// <summary>老版本（wset_{mode}_xxx）的键名，只在 MigrateLegacySettings 里读一次，不再写入。</summary>
	private string Sk(string name) { return "wset_" + _mode + "_" + name; }

	/// <summary>窗口号 = 本页负责的窗口编号（与标题「窗口N」一致）。</summary>
	private static int WindowOf(string mode)
	{
		int i = Array.IndexOf(WindowNav.Modes, mode);
		return (i >= 0 && i < 9) ? i + 1 : 1;
	}

	/// <summary>
	/// 老版本（wset_{mode}_xxx）一次性搬到新键 ui.windowN.*，免得升级后设置回默认。
	/// 只搬走过 v4 默认值修正的（wset_ver>=4）；更老的直接吃源码默认值，
	/// 免得把当年写坏的「排除相同/保存公式/公式级别」带回来。
	/// </summary>
	private void MigrateLegacySettings()
	{
		if (UiState.Get(_win, "migrated", false)) return;
		try
		{
			if (Microsoft.Maui.Storage.Preferences.Get("wset_ver", 0) >= 4)
			{
				UiState.Set(_win, "sort", PrefInt(Sk("sort"), _sort.SelectedIndex));
				UiState.Set(_win, "dir", PrefInt(Sk("dir"), _dir.SelectedIndex));
				UiState.Set(_win, "class", PrefInt(Sk("class"), _class.SelectedIndex));
				UiState.Set(_win, "level", PrefInt(Sk("level"), _level.SelectedIndex));
				UiState.Set(_win, "stage", PrefInt(Sk("stage"), _stage.SelectedIndex));
				UiState.Set(_win, "terms", PrefInt(Sk("terms"), _terms.SelectedIndex));
				UiState.Set(_win, "display", PrefInt(Sk("display2"), _display.SelectedIndex));
				UiState.Set(_win, "showMode", PrefInt(Sk("showMode"), _showMode.SelectedIndex));
				UiState.Set(_win, "func", PrefInt(Sk("func"), _func.SelectedIndex));
				UiState.Set(_win, "stageN", PrefText(Sk("stageN"), _stageN.Text ?? ""));
				UiState.Set(_win, "excludeN", PrefText(Sk("exN"), _excludeN.Text ?? ""));
				UiState.Set(_win, "findN", PrefText(Sk("findN"), _findN.Text ?? ""));
				UiState.Set(_win, "historyN", PrefText(Sk("histN"), _historyN.Text ?? ""));
				UiState.Set(_win, "left", PrefText(Sk("left"), _left.Text ?? ""));
				UiState.Set(_win, "right", PrefText(Sk("right"), _right.Text ?? ""));
				UiState.Set(_win, "saveFormula", PrefBool(Sk("saveF"), _saveFormula.IsChecked));
				UiState.Set(_win, "zyk", PrefBool(Sk("zyk"), _zyk.IsChecked));
				UiState.Set(_win, "excludeSame", PrefBool(Sk("exSame"), _excludeSame.IsChecked));
				UiState.Set(_win, "forceParam", PrefBool(Sk("force"), _forceParam.IsChecked));
				UiState.Set(_win, "limitFind", PrefBool(Sk("limit"), _limitFind.IsChecked));
				UiState.Set(_win, "history", PrefBool(Sk("hist"), _history.IsChecked));
				string ids = PrefText(Sk("params"), "");
				if (ids.Length > 0) UiState.SetRaw(UiState.KeyOf(_win, "params"), ids);
				string savedPeriod = PrefText(Sk("period"), "");
				if (savedPeriod.Length > 0) UiState.Set(_win, "period", savedPeriod);
			}
			UiState.Set(_win, "migrated", true);
		}
		catch
		{
		}
	}

	private static int PrefInt(string key, int def)
	{
		try { return Microsoft.Maui.Storage.Preferences.Get(key, def); } catch { return def; }
	}

	private static string PrefText(string key, string def)
	{
		try { return Microsoft.Maui.Storage.Preferences.Get(key, def) ?? def; } catch { return def; }
	}

	private static bool PrefBool(string key, bool def)
	{
		try { return Microsoft.Maui.Storage.Preferences.Get(key, def); } catch { return def; }
	}

	/// <summary>挂「历史分析期数夹到 100」这类行为钩子 + 建立界面记忆（回填一次）。</summary>
	private void HookSettings()
	{
		try
		{
			// 历史分析期数：输入超过 100 就立刻夹回 100（最多 100 期）
			_historyN.TextChanged += delegate
			{
				int v;
				if (int.TryParse((_historyN.Text ?? "").Trim(), out v) && v > 100) _historyN.Text = "100";
			};
			_period.SelectedIndexChanged += delegate
			{
				if (!_fillingPeriod) RefreshBaseNote(DrawStore.Rows);
			};
			MigrateLegacySettings();
			BindSettings();
			_ui.Load();          // 回填（期间控件事件不写回）
			UpdateParamButton();
		}
		catch
		{
		}
	}

	/// <summary>
	/// 哪些控件记到哪个键（窗口1）。加新控件只要在这里补一行；
	/// 值的读写/防抖/落盘都由 UiBinder + UiState 统一负责，页面里不再出现 Preferences。
	/// </summary>
	private void BindSettings()
	{
		_ui
			.Picker(_sort, "sort")
			.Picker(_dir, "dir")
			.Picker(_class, "class")
			.Picker(_level, "level")
			.Picker(_stage, "stage")
			.Picker(_showMode, "showMode")
			.Picker(_display, "display")
			.Picker(_terms, "terms")
			.Picker(_func, "func")
			.Period(_period, "period")          // 查询期(目标期)：存标签，列表重建后再恢复（LoadDeferred）
			.EntryBox(_stageN, "stageN")        // 阶段期数
			.EntryBox(_excludeN, "excludeN")    // 排除相同 N 期公式
			.EntryBox(_findN, "findN")          // 只需要找到 N 条
			.EntryBox(_historyN, "historyN")    // 历史分析 N 期
			.EntryBox(_left, "left")            // 左界
			.EntryBox(_right, "right")          // 右界
			.Check(_saveFormula, "saveFormula")
			.Check(_zyk, "zyk")
			.Check(_excludeSame, "excludeSame")
			.Check(_forceParam, "forceParam")
			.Check(_limitFind, "limitFind")
			.Check(_history, "history")
			// 「已选参数集合」：id 列表 → 逗号串；恢复时回填 ParamPool 并刷新「已选 N 类 M 个」
			.Ints("params",
				delegate { return new List<int>(ParamPool.Selected); },
				delegate (List<int> ids)
				{
					ParamPool.Selected.Clear();
					foreach (int id in ids) ParamPool.Selected.Add(id);
					UpdateParamButton();
				});
		// 专用格式只在勾了「保存公式」时可用（源码 XiaoYaoDlg.cpp 3214）：记忆回填后也要对一次
		_zyk.IsEnabled = _saveFormula.IsChecked;
	}

	private static View Stack(string label, View field)
	{
		VerticalStackLayout s = new VerticalStackLayout { Spacing = 4 };
		s.Children.Add(new Label { Text = label, FontSize = 11, TextColor = SubColor });
		s.Children.Add(field);
		return s;
	}

	/// <summary>1~36 的中文数字（一项…三十六项）。</summary>
	private static string CnNum(int n)
	{
		string[] d = { "", "一", "二", "三", "四", "五", "六", "七", "八", "九" };
		if (n <= 0) return n.ToString();
		if (n < 10) return d[n];
		if (n == 10) return "十";
		if (n < 20) return "十" + d[n - 10];
		int t = n / 10, o = n % 10;
		return d[t] + "十" + (o > 0 ? d[o] : "");
	}

	private static string TitleOf(string mode)
	{
		switch (mode)
		{
			case "query": return "公式查询";
			case "verify": return "公式验证";
			case "batch": return "批量计算";
			case "stats": return "号码统计";
			case "synth": return "结果综合";
			case "group": return "分组功能";
			default: return "计算";
		}
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		UpdateParamButton();
		if (DrawStore.Rows.Count > 0 && DrawStore.LoadedType == DrawRepo.Current)
		{
			FillPickers(DrawStore.Rows);
			return;
		}
		try
		{
			_info.Text = "读取开奖记录…";
			List<Draw> rows = await DrawStore.LoadAsync(false);
			FillPickers(rows);
			_info.Text = "共 " + rows.Count + " 期（" + rows[0].Date + " ~ " + rows[rows.Count - 1].Date + "）";
		}
		catch (Exception ex)
		{
			_info.Text = "读取失败: " + ex.Message;
		}
	}

	/// <summary>离开页面：把当前控件值全写一遍并立刻落盘（防抖队列里没写完的也不丢）。</summary>
	protected override void OnDisappearing()
	{
		try { _ui.SaveNow(); } catch { }
		base.OnDisappearing();
	}

	private void FillPickers(List<Draw> rows)
	{
		// 查询期 = 目标期（逍遥口径，见 XiaoYaoDlg.cpp 3288-3300 / BaseData.cpp 8900-8911）：
		// 框里显示的是「要算的那一期」，内部用它的**上一期**做基准；
		// 所以最后一项目标期是「最新开出的下一期」，默认选它（343 已开 → 默认 344，基准 343）。
		_fillingPeriod = true;
		try
		{
			_period.Items.Clear();
			if (rows == null || rows.Count == 0) return;
			int last = LastDrawnRow(rows);
			if (last < 0) return;
			int from = Math.Max(1, last - 59);
			for (int i = from; i <= last; i++)
			{
				if (!IsDrawn(rows[i])) continue;
				_period.Items.Add(PeriodKey(rows[i]));      // 期次 = 已开出的这一期（选中即基准）
			}
			if (_period.Items.Count == 0) return;
			// 用户要求：期次统一显示「目标期 = 最新开出 + 1」，默认就停在目标期；
			// 选中目标期时内部仍以最新开出那期为基准（见 RowOfKey 的映射）
			// 用户要求：期次只列已开出的期，默认最新开出的那一期（计算基准）


			_period.SelectedIndex = _period.Items.Count - 1; // 默认：最新开出的那一期（计算基准）
			RefreshBaseNote(rows);
		}
		finally
		{
			_fillingPeriod = false;
		}
		UpdateParamButton();
		// 查询期列表刚建好：这时候才能按「上次选的目标期标签」恢复（见 UiBinder.Period）
		try { _ui.LoadDeferred(); } catch { }
		try { if (_period.SelectedIndex < 0 && _period.Items.Count > 0) _period.SelectedIndex = _period.Items.Count - 1; } catch { }
	}

	/// <summary>期次标签：2026342（年 + 期号）。</summary>
	private static string PeriodKey(Draw d)
	{
		return DrawText.YearPeriod(d);
	}

	/// <summary>「最新开出的下一期」标签（查询期的最后一项 = 目标期）。</summary>
	private static string NextPeriodKey(List<Draw> rows)
	{
		int last = LastDrawnRow(rows);
		if (last < 0) return "";
		Draw d = rows[last];
		return d.Date.Substring(0, 4) + DrawText.NextPeriod(d);
	}

	/// <summary>这一行是不是「已开出」：至少有一个号码有值才算（防止把还没开的那期当基准）。</summary>
	private static bool IsDrawn(Draw d)
	{
		if (d == null || d.Balls == null || d.Balls.Length < 7) return false;
		for (int i = 0; i < d.Balls.Length; i++)
		{
			if (d.Balls[i] >= 1) return true;
		}
		return false;
	}

	private static int LastDrawnRow(List<Draw> rows)
	{
		if (rows == null || rows.Count == 0) return -1;
		for (int i = rows.Count - 1; i >= 0; i--)
		{
			if (IsDrawn(rows[i])) return i;
		}
		return rows.Count - 1;
	}

	private static int FindPeriodRow(List<Draw> rows, string key)
	{
		if (rows == null || string.IsNullOrEmpty(key)) return -1;
		for (int i = rows.Count - 1; i >= 0; i--)
		{
			if (IsDrawn(rows[i]) && PeriodKey(rows[i]) == key) return i;
		}
		return -1;
	}

	/// <summary>
	/// 查询期（= 目标期）选中项 → 基准行下标。
	/// 逍遥口径（XiaoYaoDlg.cpp 3288-3300、BaseData.cpp 35935/37461）：[10] 是基准行，界面显示 GetFmNianQiText([10]) = 基准的下一期；
	/// 所以这里反过来：选中的目标期如果已开出，基准 = 它的上一期；选「最新开出的下一期」时基准 = 最新开出那一期。
	/// </summary>
	private int SelectedBaseRow(List<Draw> rows)
	{
		if (rows == null || rows.Count == 0) return -1;
		int idx = _period.SelectedIndex;
		if (idx >= 0 && idx < _period.Items.Count)
		{
			string key = (_period.Items[idx] ?? "").Trim();
			if (key.Length > 0 && key == NextPeriodKey(rows)) return LastDrawnRow(rows);   // 目标=下一期 → 基准=最新开出
			int target = FindPeriodRow(rows, key);
			if (target > 0) return target;                                                 // 选中项就是基准（内部目标 = 基准 + 1）
			if (target == 0) return 0;
		}
		return LastDrawnRow(rows);
	}

	/// <summary>显示基准期与目标期：基准 2026-343（最新开出）→ 算 2026-344 期（块头也用 344）。</summary>
	private void RefreshBaseNote(List<Draw> rows)
	{
		if (_baseNote == null) return;
		List<Draw> list = (rows != null && rows.Count > 0) ? rows : DrawStore.Rows;
		int b = SelectedBaseRow(list);
		if (b < 0) { _baseNote.Text = ""; return; }
		Draw d = list[b];
		string cur = d.Date.Substring(0, 4) + "-" + DrawText.Period(d);
		string next = d.Date.Substring(0, 4) + "-" + DrawText.NextPeriod(d);
		_baseNote.Text = "";   // 用户要求：界面不显示「基准 …（最新开出）→ 算 … 期」这类长提示
		if (!string.IsNullOrEmpty(_periodNotice))
		{
			_baseNote.Text += "  ·  " + _periodNotice;
			_periodNotice = "";
		}
		// 开奖时间过了但库里没补上：同一行后面标红提示，不静默用旧数据
		_baseNote.Text += DrawStore.StaleSuffix();
		_baseNote.TextColor = DrawStore.AutoStale ? Color.FromArgb("#E53935") : SubColor;
	}


	private static List<FormulaParser.Formula> ToFormulas(List<int[]> pool)
	{
		List<FormulaParser.Formula> list = new List<FormulaParser.Formula>(pool.Count);
		foreach (int[] t in pool)
		{
			FormulaParser.Formula f = new FormulaParser.Formula();
			f.Terms = t;
			f.Const = 1;
			list.Add(f);
		}
		return list;
	}

	private static List<string> ImplementedList(WindowSpec spec)
	{
		List<string> list = new List<string>();
		if (spec == null) return list;
		foreach (string f in spec.Funcs)
		{
			if (WindowSpecs.Implemented.Contains(f) || XyFuncRegistry.Has(WindowSpec.CleanName(f))) list.Add(WindowSpec.CleanName(f));
		}
		return list;
	}

	// ---------- 版面小零件 ----------
	// ---------- 结果区：放大 / 三点菜单 ----------
	private Border _formHost;
	private Border _outHost;
#if IOS
	private nint _bgTask;
#endif
	private bool _expanded;
	private static bool s_showPercent = true;
	private static bool s_showMaCi = true;
	private static bool s_markStar = true;

	private void ToggleExpand()
	{
		_expanded = !_expanded;
		if (_formHost != null) _formHost.IsVisible = !_expanded;
		if (_out != null) _out.FontSize = _expanded ? 13 : 12;
	}

	/// <summary>
	/// 复制结果区全文（不是可见部分）：走 ResultPanel.RawText —— 结果区用 FormattedText 上色，
	/// Label.Text 是空的，以前直接取 _out.Text 就复制了个空串，看起来「点了没反应」。
	/// 成功：按钮短暂变「✓ 已复制」（2 秒复原）；为空/异常都弹提示。
	/// </summary>
	private async System.Threading.Tasks.Task CopyAllAsync(Button source)
	{
		string text = ResultPanel.RawText(_out);
		if (string.IsNullOrEmpty(text))
		{
			await DisplayAlertAsync("结果为空", "结果为空，没有可复制的内容", "好");
			return;
		}
		try
		{
			await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.Default.SetTextAsync(text);
			if (source != null)
			{
				string old = source.Text;
				source.Text = "✓";
				source.FontSize = 13;
				await System.Threading.Tasks.Task.Delay(2000);
				source.Text = old;
				source.FontSize = 15;
			}
			else
			{
				await DisplayAlertAsync("已复制", "已复制 " + text.Length + " 字符", "好");
			}
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("复制失败", ex.Message, "好");
		}
	}

	private async System.Threading.Tasks.Task ShowResultMenu(Button source = null)
	{
		string[] items =
		{
			(s_showPercent ? "✓ " : "") + "显示百分比",
			(s_showMaCi ? "✓ " : "") + "显示码次",
			(s_markStar ? "✓ " : "") + "本期☆标记",
			"复制全部",
			"另存为",
			"存入公式库",
			"清除结果"
		};
		string pick = await Pickers.Choose(this, "结果操作", items);
		if (pick == null || pick == "取消") return;

		string clean = pick.Replace("✓ ", "");
		switch (clean)
		{
			case "显示百分比":
				s_showPercent = !s_showPercent;
				break;
			case "显示码次":
				s_showMaCi = !s_showMaCi;
				break;
			case "本期☆标记":
				s_markStar = !s_markStar;
				break;
			case "复制全部":
				await CopyAllAsync(null);   // 菜单里复制：弹「已复制 N 字符」
				break;
			case "另存为":
				await SaveResultAsync();
				break;
			case "存入公式库":
				await SaveToLibAsync();
				break;
			case "清除结果":
				ResultPanel.Set(_out, "");
				break;
		}
	}

	private async System.Threading.Tasks.Task SaveResultAsync()
	{
		try
		{
			XyDirs.Ensure();
			string name = "结果_" + DateTime.Now.ToString("MMdd_HHmmss") + ".txt";
			string path = System.IO.Path.Combine(XyDirs.Root, name);
			await System.IO.File.WriteAllTextAsync(path, ResultPanel.RawText(_out));
			await DisplayAlert("已另存为", path, "好");
		}
		catch (Exception ex)
		{
			await DisplayAlert("另存失败", ex.Message, "好");
		}
	}

	private async System.Threading.Tasks.Task SaveToLibAsync()
	{
		try
		{
			XyDirs.Ensure();
			string _cf = QFApp.Services.FormulaLibrary.ClassFolder(ResultPanel.RawText(_out)); if (_cf.Length > 0) { try { System.IO.Directory.CreateDirectory(System.IO.Path.Combine(XyDirs.LibDir, _cf)); } catch { } } string path = _cf.Length > 0 ? System.IO.Path.Combine(XyDirs.LibDir, _cf, "公式库.txt") : System.IO.Path.Combine(XyDirs.LibDir, "公式库.txt");
			string text = ResultPanel.RawText(_out);
			await System.IO.File.AppendAllTextAsync(path, text + "\n");
			await DisplayAlert("已存入公式库", path, "好");
		}
		catch (Exception ex)
		{
			await DisplayAlert("存入失败", ex.Message, "好");
		}
	}

	/// <summary>
	/// 勾了「保存公式」时，查询完弹 App 内置目录选择器（XY 目录树，不弹系统 Files），
	/// 用户自己选目录 + 文件名；目标文件已有内容时问「追加/覆盖/取消」。
	/// 成功后只显示相对 XY 的路径（不显示 /var/mobile/... 的绝对路径）。
	/// </summary>
	private async System.Threading.Tasks.Task SaveCollectedFormulasAsync(XyFuncContext ctx)
	{
		if (!_saveFormula.IsChecked) return;
		List<string> lines = ctx != null && ctx.SavedFormulas != null ? ctx.SavedFormulas : new List<string>();
		if (lines.Count == 0)
		{
			await DisplayAlertAsync("没有保存", "本次没有找到可保存的公式。", "好");
			return;
		}
		string startDir = UiState.Get(_win, "saveDir", "公式库");
		string startName = UiState.Get(_win, "saveName", "公式库.txt");
		string path = "";
		try
		{
			path = await FormulaSavePicker.PickAsync(this, startDir, startName);
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("打开选择器失败", ex.Message, "好");
			return;
		}
		if (string.IsNullOrEmpty(path)) return;   // 取消：什么都不写

		// 记住上次目录/文件名（下次默认用它）
		try
		{
			string dir = System.IO.Path.GetDirectoryName(path) ?? XyDirs.Root;
			string relDir = System.IO.Path.GetRelativePath(XyDirs.Root, dir).Replace('\\', '/');
			if (relDir == ".") relDir = "";
			UiState.Set(_win, "saveDir", relDir);
			UiState.Set(_win, "saveName", System.IO.Path.GetFileName(path));
		}
		catch
		{
		}

		string mode = "覆盖";
		try
		{
			if (System.IO.File.Exists(path) && new System.IO.FileInfo(path).Length > 0)
			{
				string pick = await QFApp.Services.TopChoose.ShowAsync(this, "文件已有内容", new[] { "追加", "覆盖" }, 0);
				if (string.IsNullOrEmpty(pick) || pick == "取消") return;
				mode = pick;
			}
			string dir = System.IO.Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir) && !System.IO.Directory.Exists(dir)) System.IO.Directory.CreateDirectory(dir);
			string text = string.Join("\r\n", lines) + "\r\n";
			if (mode == "追加") await System.IO.File.AppendAllTextAsync(path, text);
			else await System.IO.File.WriteAllTextAsync(path, text);
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("保存失败", ex.Message, "好");
			return;
		}

		string relPath = path;
		try
		{
			relPath = System.IO.Path.GetRelativePath(XyDirs.Root, path).Replace('\\', '/');
		}
		catch
		{
		}
		await DisplayAlertAsync("已保存", "已保存 " + lines.Count + " 条公式到 XY/" + relPath, "好");
	}

	private static Grid ThreeCol()
	{
		Grid g = new Grid { ColumnSpacing = 8 };
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		return g;
	}

	private static View Field(string label, View control)
	{
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 2 };
		v.Children.Add(new Label { Text = label, FontSize = 11, TextColor = SubColor });
		v.Children.Add(control);
		return v;
	}

	private static View Check(string text, CheckBox box)
	{
		HorizontalStackLayout h = new HorizontalStackLayout { Spacing = 4 };
		h.Children.Add(box);
		h.Children.Add(new Label { Text = text, FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		return h;
	}

	private static View InlineCheck(string pre, CheckBox box, Entry value, string post)
	{
		HorizontalStackLayout h = new HorizontalStackLayout { Spacing = 4 };
		h.Children.Add(box);
		h.Children.Add(new Label { Text = pre, FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		h.Children.Add(value);
		h.Children.Add(new Label { Text = post, FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		return h;
	}

	private void UpdateParamButton()
	{
		// 与「选择候选元素」页同口径：已选 N 类，M 个（真机「已选参数:N类,M个」）
		_pickParams.Text = "已选 " + ParamPool.TypeCount + " 类 " + ParamPool.Count + " 个";
	}

	private void SyncFunc()
	{
		int i = _func.SelectedIndex;
		if (_spec == null || i < 0 || i >= _spec.Funcs.Length) return;
		string func = _spec.Funcs[i];
		int need = WindowSpec.NeedArgs(func);
		if (_paramARow != null) _paramARow.IsVisible = need >= 1;
		if (_paramBRow != null) _paramBRow.IsVisible = need >= 2;
		bool done = WindowSpecs.Implemented.Contains(func) || XyFuncRegistry.Has(WindowSpec.CleanName(func));
		// 已实现的就不再显示「本版已实现 · 查询」这类提示，只有未实现才提示
		_funcNote.IsVisible = !done;
		_funcNote.Text = done ? "" : "⚠ 原版有此功能，本版尚未实现：" + WindowSpec.CleanName(func);
		_funcNote.TextColor = done ? Theme.Success : Theme.Warning;
		UpdateFuncDoc();   // 注解跟着当前功能实时变
	}

	/// <summary>按当前「功能选择」刷新功能注解；切功能时回到折叠（3 行）。</summary>
	private void UpdateFuncDoc()
	{
		if (_funcDoc == null) return;
		string func = "";
		if (_spec != null && _func.SelectedIndex >= 0 && _func.SelectedIndex < _spec.Funcs.Length)
			func = _spec.Funcs[_func.SelectedIndex];
		string doc = FuncDocOf(func);
		_funcDoc.Text = doc;
		_funcDocExpanded = false;
		_funcDoc.MaxLines = 3;
		if (_funcDocMore != null)
		{
			_funcDocMore.Text = "展开 ▾";
			_funcDocMore.IsVisible = doc != null && doc.Length > 100;   // 3 行左右放不下才给「展开」
		}
	}

	/// <summary>各功能怎么取值 / 怎么命中 / 输出什么（照源码规格写）。</summary>
	private static string FuncDocOf(string func)
	{
		string f = WindowSpec.CleanName(func ?? "");
		switch (f)
		{
			case "查询":
				return "算值 = 各项属性值之和 + 常数，再对属性模数取余（余 0 → 模数）。命中 = 与下一期该方向球位的属性值精确相等；同类元素自动排除（勾「强制使用参数」才全用）。标题：查询结果如下[FALSxxxx]。";
			case "球模查询":
				return "算值 = 和 + 常数后对 49 取余，得 1~49 号码（0 → 49），再查属性值表；命中 = 与下一期方向球位的属性值相等。球模不自动排除（勾选元素全部参与），常数 1~48。标题：球模查询结果如下[FALSxxxx]。";
			case "区域查询":
				return "算值同普通查询，取余得中心值 v；命中 = 下期属性值落在 [v-左界, v+右界]（含 ±模 回绕）。每条公式对应 左界+1+右界 个属性值，左右界各 0~24；同类元素自动排除，出码统计按值带展开；标题：区域查询结果如下[FALSxxxx]。";
			case "极限":
				return "从候选公式里按设置找连中/连错的极限公式，输出极限值与前 N 条。";
			case "球模极限":
				return "球模口径：先转成 1~49 号码再取属性值，找连中/连错极限公式。";
			case "区域极限":
				return "区域口径：按 [值-左界, 值+右界] 值带算，找连中/连错极限公式。";
			case "挑一计算":
				return "按当前条件从候选公式里挑一条最符合条件的输出。";
			case "百里计算":
				return "按百分比/百里口径统计并挑出公式。";
			case "生成杂项数据":
				return "把开奖数据整理成杂项库（ZaXiangV.dat），供杂项分析/极限使用。";
			case "杂项分析":
				return "读杂项库，按设置分析各期取值分布。";
			case "杂项极限":
				return "读杂项库，统计连中/连错极限。";
			case "宁静数据":
				return "从杂项数据里按宁静口径筛取值。";
			case "级别挑选":
				return "按公式级别 + 连对期数从公式库筛公式；球模/区域/文件版本换数据源与取值口径。";
			case "球模级别挑选":
				return "球模级别挑选：按 1~49 号码口径取属性值，再按级别 + 连对期数筛公式。";
			case "区域级别挑选":
				return "区域级别挑选：按值带口径取属性值，再按级别 + 连对期数筛公式。";
			case "文件级别挑选":
				return "文件级别挑选：从指定文件读公式，按级别 + 连对期数筛。";
			case "文件球模级别挑选":
				return "文件球模级别挑选：文件公式 + 球模(49 号码)口径筛级别。";
			case "文件区域级别挑选":
				return "文件区域级别挑选：文件公式 + 值带口径筛级别。";
			case "清临时库":
				return "清空临时公式库（XY\\临时公式）。";
			case "验证":
				return "对每条公式逐期求值，统计命中「平码六」的次数并排序；输出总期/命中/命中率/连中连不中。";
			case "球模验证":
				return "球模验证：按 1~49 号码口径求属性值，统计命中次数。";
			case "定位验证":
				return "定位验证：按定位编号（次数升序 1..模数）判定命中。";
			case "批量验证":
				return "逐条公式跑批量验证，输出每条公式的命中统计（验证的公式 / 最久连中 / 最久连不中 / 本次验证中）。";
			case "球模批量验证":
				return "球模口径的批量验证：49 号码取值后逐条统计。";
			case "定位批量验证":
				return "定位口径的批量验证：按定位编号逐条统计。";
			case "公式挑选":
				return "按组合条件（名称 + 比较符 + 数字，「且」同行、「或」分行）从公式结果里挑公式。";
			case "公式变异":
				return "对选中公式做变异（换项/换常数）生成新公式。";
			case "批量":
				return "逐期计算候选公式，列出每期结果最集中的号码；文件/目录版本从对应文件读公式。";
			case "分公式":
				return "按命中 N~M 期把结果分档，写到 分公式\\F%03d期.txt。";
			case "号码统计":
				return "统计文本里各号码出现次数并排序输出。";
			case "删除少于A的行":
				return "删掉每行里出现次数少于 A 的号码/属性。";
			case "删除括号":
				return "删掉行里的括号与括号内内容。";
			case "过滤号码":
				return "按号码条件过滤行。";
			case "过滤属性":
				return "按属性条件过滤行。";
			case "单属性号码统计":
				return "按单一属性的取值统计号码分布。";
			case "近期统计":
				return "统计最近若干期的属性/号码出现情况。";
			case "连中极限":
				return "统计每个号码/属性的最长连中与当前连中。";
			case "连错极限":
				return "统计每个号码/属性的最长连错与当前连错。";
			case "全属性":
				return "列出所选公式类的全部属性取值。";
			case "文本结果综合":
				return "把结果框文本按当前规则综合统计。";
			case "文本结果提取":
				return "从结果综合框里按条件提取。";
			case "直接分组统计":
				return "每 N 行一组，组内某号码出现 ≥M 次记命中，跨组累计输出 〖k次〗:号码。";
			case "旋转分组统计":
				return "按旋转方式分组（每组 N 行），统计组内属性取值。";
			case "生成固定号码分组":
				return "按分组数把号码均分成固定组。";
			case "固定号码连中围":
			case "固定号码连错围":
				return "按固定号码组统计连中围/连错围。";
			case "牛牛数据换XY格式":
				return "把牛牛数据转换成 XY 统计格式。";
			case "分组提取":
				return "对查询结果按条件分组并提取（逍遥/球模/区域三种取值口径）。";
			case "文件分组":
				return "把公式文本按条件分成若干文件。";
			case "文本同位提取":
				return "按 [FALSxxxx] 分块还原每期统计，再按条件提取同位。";
			case "生成公式库":
				return "按随机公式设置批量生成公式库文件。";
			case "开始生成公式库":
				return "按随机公式窗口设置（球序/方向/项数/库数/每库条数/排除期数）批量生成公式库文件。";
			case "生成公式库到指定目录":
			case "生成公式库到默认目录":
				return "把生成的公式库写到指定目录（默认目录即 XY\\临时公式）。";
			case "文件转换专用库":
			case "文件转换通用库":
				return "单个公式文件在通用库(.txt)与专用库(.xyk)之间转换（转完删源）。";
			case "目录转换专用库":
			case "目录转换通用库":
				return "整个目录逐个文件在通用库(.txt)与专用库(.xyk)之间转换（转完删源）。";
			case "打开分公式目录":
				return "打开 XY\\分公式 目录（分公式结果 F%03d期.txt）。";
			case "属性表":
				return "列出所选公式类的 81 项属性表（掩码下标 0..80）。";
			case "属性换号码":
				return "把属性值按公式类折算成号码（多码合并）。";
			case "号码换属性":
				return "把号码按公式类折算成属性值。";
			case "生肖换肖位":
				return "生肖取值 → 肖位编号换算。";
			case "历史同出":
				return "统计历史上同时出现的组合。";
			case "不规则号码统计":
				return "按多类型/不规则口径统计号码。";
			case "生成随机属性":
				return "按号码/属性表生成随机属性取值。";
			case "随机公式":
				return "按随机公式窗口设置生成/转换公式库。";
		}
		// 兜底：按关键字归类（先判复合类型，再看 区域/球模 这类修饰词），保证任何功能都有注解
		if (f.Contains("分公式")) return "分公式口径：按命中期数分档输出到分公式目录；球模/区域版本换取值口径。";
		if (f.Contains("分组")) return "分组口径：按组统计属性取值/号码次数，再按条件提取。";
		if (f.Contains("验证")) return "验证口径：逐期求值后统计命中次数/连中连错并排序输出。";
		if (f.Contains("批量")) return "批量口径：逐期计算候选公式，汇总每期/每条公式的结果。";
		if (f.Contains("极限")) return "极限口径：统计连中/连错极限值。";
		if (f.Contains("挑选")) return "挑选口径：按组合条件从公式结果里筛公式。";
		if (f.Contains("统计")) return "统计口径：按号码或属性统计出现次数并排序。";
		if (f.Contains("级别")) return "级别挑选口径：按公式级别 + 连对期数筛公式。";
		if (f.Contains("转换") || f.Contains("生成公式库")) return "公式库生成/转换口径：通用库(.txt) ↔ 专用库(.xyk) 互转，或按随机设置生成库文件。";
		if (f.Contains("方案")) return "方案口径：按 .fan 步骤逐步执行，结果按提取方式上交或送数据中心。";
		if (f.Contains("区域")) return "区域口径：算值取余得中心值 v，命中取 [v-左界, v+右界] 值带（含 ±模）；左右界各 0~24。";
		if (f.Contains("球模")) return "球模口径：和 + 常数对 49 取余得号码（0→49），再查属性值；勾选元素全部参与、不自动排除。";
		return "按原版该功能的窗口设置取候选公式，逐期求值后按当前条件输出；具体口径见《源码规格表》。";
	}

	private static void AddFlex(FlexLayout parent, View child, double rightMargin)
	{
		child.Margin = new Thickness(0, 4, rightMargin, 4);
		parent.Children.Add(child);
	}

	private int ClassMod()
	{
		int i = _class.SelectedIndex;
		return (i >= 0 && i < MxyEngine.ClassMods.Length) ? MxyEngine.ClassMods[i] : 49;
	}

	private string ClassName()
	{
		int i = _class.SelectedIndex;
		return (i >= 0 && i < MxyEngine.ClassNames.Length) ? MxyEngine.ClassNames[i] : "单特类";
	}

	private List<FormulaParser.Formula> ResolveFormulas(out string note)
	{
		string text = _imported ?? "";
		if (!string.IsNullOrEmpty(text) && text.Trim().Length > 0)
		{
			int bad;
			List<FormulaParser.Formula> list = FormulaParser.Parse(text, out bad);
			// 没有类前缀的行，套用界面上选的公式类
			foreach (FormulaParser.Formula f in list)
			{
				if (f.Mod <= 0) { f.Mod = ClassMod(); f.Tag = ClassName(); }
			}
			note = "导入公式 " + list.Count + " 条" + (bad > 0 ? "（跳过 " + bad + " 行）" : "");
			return list;
		}
		int terms = _terms.SelectedIndex >= 0 ? _terms.SelectedIndex + 1 : 3;
		List<int[]> triples = ParamPool.BuildCombos(terms);
		List<FormulaParser.Formula> pool = new List<FormulaParser.Formula>(triples.Count);
		foreach (int[] t in triples)
		{
			FormulaParser.Formula f = new FormulaParser.Formula();
			f.Terms = t;
			f.Const = 1;
			f.Mod = ClassMod();
			f.Tag = ClassName();
			pool.Add(f);
		}
		note = "参数池 " + terms + " 项组合 " + pool.Count + " 条（" + ParamPool.Count + " 个参数）";
		return pool;
	}

	/// <summary>窗口1 的「导入公式」：从公式库读一批公式，本次查询只算这些。</summary>
	private async Task ImportFormulasAsync()
	{
		string pick = await QFApp.Services.TopChoose.ShowAsync(this, "导入公式", new[] { "从公式库导入", "清除导入" }, 0);
		if (string.IsNullOrEmpty(pick) || pick == "取消") return;
		if (pick == "清除导入")
		{
			_imported = "";
			_funcNote.Text = "已清除导入：查询改用参数池组合";
			return;
		}
		string text = await LibraryPicker.PickTextAsync(this, "导入公式库（公式查询）");
		if (string.IsNullOrWhiteSpace(text)) return;
		_imported = text;
		_funcNote.Text = "已导入 " + FormulaLibrary.CountLines(text) + " 条公式：本次查询只算这些（参数池不生效）";
	}

	private readonly Label _runClock = new Label { FontSize = 12, TextColor = Color.FromArgb("#2F6BFF"), FontFamily = "Menlo", Margin = new Thickness(2, 2, 2, 0) };
	private Microsoft.Maui.Dispatching.IDispatcherTimer _clockTimer;
	private DateTime _clockStartUtc;
	private double _clockPrev;

	private void StartRunClock()
	{
		try
		{
			_clockStartUtc = DateTime.UtcNow;
			try { _clockPrev = UiState.Get(_win, "dur.last", 0.0); } catch { }
			if (_clockTimer != null) { try { _clockTimer.Stop(); } catch { } }
			_clockTimer = Dispatcher.CreateTimer();
			_clockTimer.Interval = TimeSpan.FromSeconds(1);
			_clockTimer.Tick += delegate
			{
				try
				{
					double used = (DateTime.UtcNow - _clockStartUtc).TotalSeconds;
					// 进度百分比：XyProgress（计算内核更新 Total/Count）；没有进度时按上次总耗时
					double pct = 0;
					try
					{
						int total = XyProgress.Total;
						long count = XyProgress.Count;
						if (total > 0) pct = Math.Max(0, Math.Min(1, (double)count / total));
					}
					catch { }
					string left = _clockPrev > 0 ? Math.Max(0, _clockPrev * (1 - pct)).ToString("0") + " 秒" : "--";
					_runClock.Text = "运行中… 已用 " + used.ToString("0.0") + " 秒｜预计剩余 " + left;
				}
				catch { }
			};
			_clockTimer.Start();
			_runClock.Text = "运行中… 已用 0.0 秒｜预计剩余 " + (_clockPrev > 0 ? _clockPrev.ToString("0") + " 秒" : "--");
		}
		catch { }
	}

	private void StopRunClock(double seconds)
	{
		try
		{
			if (_clockTimer != null) { _clockTimer.Stop(); _clockTimer = null; }
			try { UiState.Set(_win, "dur.last", seconds); } catch { }
			_runClock.Text = "完成：执行｜用时 " + seconds.ToString("0.0") + " 秒" + (_clockPrev > 0 ? "（上次 " + _clockPrev.ToString("0.0") + "）" : "");
		}
		catch { }
	}

	private void BeginBgTask()
	{
#if IOS
		try { if (_bgTask == 0) _bgTask = UIKit.UIApplication.SharedApplication.BeginBackgroundTask("dsh.compute", delegate { }); } catch { }
#endif
	}

	private void EndBgTask()
	{
#if IOS
		try { if (_bgTask != 0) { UIKit.UIApplication.SharedApplication.EndBackgroundTask(_bgTask); _bgTask = 0; } } catch { }
#endif
	}

	private async Task ComputeAsync()
	{
		if (!QFApp.Services.RunGuard.TryEnter("窗口" + (_win + 1) + " 执行"))
		{
			try { if (_out != null) _out.Text = "已拦截：不是用户点击触发的计算（见 XY\\自动运算拦截.txt）。"; } catch { }
			return;
		}
		if (DrawStore.Rows.Count == 0)
		{
			await DisplayAlertAsync("提示", "开奖记录还没载入。", "好");
			return;
		}
		XyProgress.ResetCancel();
		StartRunClock();
		W1Kit.CanshuOverride = null;   // 单窗口查询不沿用方案里的参数表
		ParamCsx.CurrentPlanPath = null;   // 也不沿用方案的 csx：手工查询按 XY\参数选择\默认选择.csx
		// 基准期 = 查询期选中项（默认最新开出那一期），历史分析只决定往前铺几块，不改变基准
		int total = DrawStore.Rows.Count;
		int b = SelectedBaseRow(DrawStore.Rows);
		if (b < 0) b = LastDrawnRow(DrawStore.Rows);
		if (b < 0) b = 0;
		RefreshBaseNote(DrawStore.Rows);
		string baseLine = _baseNote != null ? _baseNote.Text : "";
		// 不勾「历史分析」：只算基准这一期（Terms=1 → 一块结果）；
		// 勾了才往前铺 N 块，期数默认 1、上限 100
		int nTerms = 1;
		if (_history.IsChecked)
		{
			nTerms = ParseInt(_historyN.Text, 1);
			// 逍遥口径（用户 2026-12-10 说明）：历史分析 N 期 = 从最新开出往后预测凑 N 块，
			// N=1 就是只出「下一期」这一块；所以这里允许 1，不再夹到 2。
			if (nTerms < 1) nTerms = 1;
			if (nTerms > 100) nTerms = 100;
		}
		int a = nTerms <= 1 ? b : Math.Max(0, b - nTerms + 1);

		// 原版功能清单里本版没做的，直接说明，不要用一个笼统按钮糊过去
		int fi = _func.SelectedIndex;
		string func = (_spec != null && fi >= 0 && fi < _spec.Funcs.Length) ? _spec.Funcs[fi] : "";
		if (func.Length > 0 && !WindowSpecs.Implemented.Contains(func) && !XyFuncRegistry.Has(WindowSpec.CleanName(func)))
		{
			await DisplayAlertAsync("未实现",
				"原版的「" + WindowSpec.CleanName(func) + "」本版还没做。\n\n" +
				"已实现：" + string.Join("、", ImplementedList(_spec)), "好");
			return;
		}
		string funcPickerName = WindowSpec.CleanName(func);

		// 原版功能注册表优先（按源码移植的实现），后面才是历史兜底。
		// 一定要丢到后台线程：查询组合量可达千万级，跑在 UI 线程上就是「卡死」。
		if (XyFuncRegistry.Has(funcPickerName))
		{
			ResultPanel.Set(_out, "计算中…");
			ShowBusy(true);
			BeginProgress();
			_calcCard.Start("查询");
			// 保存公式改由页面弹内置目录选择器：内核只收集公式行，不再自动写死到 公式库.txt
			XyFuncContext runCtx = BuildContext(a, b, funcPickerName);
			runCtx.AutoSaveFormula = false;
			try
			{
				string outp = await XyFuncRegistry.RunOffThreadAsync(funcPickerName, runCtx, 180000);
				outp = ApplyDisplayChoice(outp);
				ResultPanel.Set(_out, ResultFormat.Tidy(baseLine + "\r\n" + outp));
			}
			catch (OperationCanceledException)
			{
				_calcCard.MarkInterrupted();
				// 结果区和进度卡同一句话（已中断：已算 N/M 组合），口径由 CalcProgressCard 统一
				ResultPanel.Set(_out, _calcCard.StatusText);
			}
			finally
			{
				if (XyProgress.CancelRequested) _calcCard.MarkInterrupted();
				else _calcCard.Finish("计算完成 · 已算 " + XyProgress.Count.ToString("N0") + " 组合");
				StopRunClock((DateTime.UtcNow - _clockStartUtc).TotalSeconds);   // 内核报完成就停表，外层收尾不再显示「运行中」
				EndProgress();
				ShowBusy(false);
			}
			_ = SaveCollectedFormulasAsync(runCtx);
			return;
		}

		// 文本/属性转换类功能：直接处理输入框文字，不走公式池
		string textOut = TryTextFunc(funcPickerName, b);
		if (textOut != null)
		{
			ResultPanel.Set(_out, ResultFormat.Tidy(baseLine + "\r\n" + textOut));
			return;
		}

		int size = ParseInt(_groupSize.Text, 10);
		int minCount = ParseInt(_minCount.Text, 3);
		int topN = ParseInt(_topN.Text, 10);
		s_mod = ClassMod();
		s_left = ParseIntAllowZero(_left.Text);
		s_right = ParseIntAllowZero(_right.Text);
		s_region = _region.IsChecked;

		string note;
		List<FormulaParser.Formula> formulas = ResolveFormulas(out note);

		ResultPanel.Set(_out, "计算中…");
		ShowBusy(true);
		BeginProgress();
		_calcCard.Start("查询");
		Task<string> work = Task.Run(delegate
		{
			switch (_mode)
			{
				case "synth": return DoSynth(a, b, formulas, size, minCount, note);
				case "group": return DoGroup(b, formulas, size, topN, note);
				case "verify": return DoVerify(a, b, formulas, topN, note, funcPickerName);
				case "batch": return DoBatch(a, b, formulas, size, minCount, topN, note);
				case "random":
				{
					int seed = (int)(DateTime.Now.Ticks & 0x7FFFFFFF);
					List<int[]> randomPool = MxyEngine.BuildRandomPool(10000, seed);
					List<FormulaParser.Formula> rf = ToFormulas(randomPool);
					return DoBatch(a, b, rf, size, minCount, topN, "随机生成公式 " + rf.Count + " 条");
				}
				case "stats": return DoStats(a, b, formulas, topN, note);
				default: return DoStats(a, b, formulas, topN, note);
			}
		});

		// 超时保护：窗口1/3 的组合量可能极大，跑太久不能让界面像卡死
		Task done = await Task.WhenAny(work, Task.Delay(180000));
		if (done != (Task)work)
		{
			_calcCard.MarkInterrupted();
			EndProgress();
			ShowBusy(false);
			ResultPanel.Set(_out, _calcCard.StatusText
				+ "\r\n计算超过 180 秒已放弃等待（后台可能仍在跑）。\r\n请把期数或参数数量调小后重试。");
			return;
		}
		EndBgTask();
		StopRunClock((DateTime.UtcNow - _clockStartUtc).TotalSeconds);
		bool cancelled = XyProgress.CancelRequested;
		EndProgress();
		ShowBusy(false);
		if (cancelled)
		{
			_calcCard.MarkInterrupted();
			ResultPanel.Set(_out, _calcCard.StatusText);
			return;
		}
		try
		{
			string res = _mode == "query" ? ApplyDisplayChoice(work.Result) : work.Result;
			ResultPanel.Set(_out, ResultFormat.Tidy(baseLine + "\r\n" + res));
			_calcCard.Finish("计算完成");
		}
		catch (OperationCanceledException)
		{
			_calcCard.MarkInterrupted();
			ResultPanel.Set(_out, _calcCard.StatusText);
		}
		catch (Exception ex)
		{
			_calcCard.Finish("执行出错");
			ResultPanel.Set(_out, "执行出错：" + ex.GetType().Name + " " + ex.Message);
		}
	}

	/// <summary>计算转圈 + 进度条开关。</summary>
	private void ShowBusy(bool on)
	{
		_busy.IsRunning = on;
		_busy.IsVisible = on;
		_pbar.IsVisible = on;
		_pbar.Progress = on ? 0.1 : 0;
		if (_stopBtn != null)
		{
			_stopBtn.IsVisible = on;
			_stopBtn.IsEnabled = on;
			if (on) _stopBtn.Text = "⏹ 停止";
		}
	}

	/// <summary>状态栏「已用 mm:ss · 已算 N 次 · 开始时间」——独立后台泵每 300ms 刷新，不依赖 Dispatcher 计时器。</summary>
	private void BeginProgress()
	{
		DateTime start = DateTime.Now;
		_progText.IsVisible = true;
		_progText.Text = "已用 00:00  ·  已算 0 次  ·  开始 " + start.ToString("HH:mm:ss");
		_ = PumpProgressAsync(start);
	}

	private async System.Threading.Tasks.Task PumpProgressAsync(DateTime start)
	{
		try
		{
			while (_busy.IsVisible)
			{
				string line = XyProgress.Line(start);
				try
				{
					Microsoft.Maui.ApplicationModel.MainThread.BeginInvokeOnMainThread(delegate { _progText.Text = line; });
				}
				catch
				{
					_progText.Text = line;
				}
				await System.Threading.Tasks.Task.Delay(300);
			}
		}
		catch
		{
		}
	}

	private void EndProgress()
	{
		try
		{
			if (_progTimer != null)
			{
				_progTimer.Stop();
				_progTimer = null;
			}
		}
		catch
		{
		}
		_progText.IsVisible = false;
	}

	private static int ParseIntAllowZero(string s)
	{
		int v;
		return int.TryParse((s ?? "").Trim(), out v) && v >= 0 ? v : 0;
	}

	private static bool InRegion(int value, int baseValue)
	{
		for (int k = -s_left; k <= s_right; k++)
		{
			int v = ((baseValue - 1 + k) % s_mod + s_mod) % s_mod + 1;
			if (v == value) return true;
		}
		return false;
	}

	private static int ParseInt(string s, int def)
	{
		int v;
		return int.TryParse((s ?? "").Trim(), out v) && v > 0 ? v : def;
	}

	private static int[] ResultsFor(int index, List<FormulaParser.Formula> formulas)
	{
		DrawInput input = DrawStore.InputAt(index);
		int[] d = MxyEngine.Attributes(input.Balls, true, input.Period, input.PrevTotal,
			input.Year, input.Month, input.Day);
		int[] l = MxyEngine.Attributes(input.Balls, false, input.Period, input.PrevTotal,
			input.Year, input.Month, input.Day);
		int[] res = new int[formulas.Count];
		for (int i = 0; i < formulas.Count; i++)
		{
			int[] attrs = formulas[i].SizeOrder ? d : l;
			int mod = formulas[i].Mod > 0 ? formulas[i].Mod : s_mod;
			res[i] = MxyEngine.EvalMod(attrs, formulas[i].Terms, formulas[i].Const, mod);
		}
		return res;
	}

	/// <summary>按界面当前状态构造功能上下文。</summary>
	/// <summary>
	/// 窗口1「公式显示和保存」6 项的去向（源码 IDD_XY_DIALOG1 COMBO5，Dth742.rc 253；
	/// 分支语义照 XiaoYaoDlg.cpp 的 0..5 选项）。具体分派见 Services/FormulaOutput.cs：
	///   0 公式在结果框显示 → 原样输出（结果区就是"结果框"）
	///   1 公式强制文本输出 → 不走结果清单，只写公式文本
	///   2 公式直接文本输出 → 直接输出公式文本（不带说明）
	///   3 公式添入分组窗口 → FormulaInbox 给窗口6（GroupPage 追加到公式输入框）
	///   4 公式添入批量窗口 → 窗口3（BatchPage）
	///   5 公式添入验证窗口 → 窗口2（VerifyPage）
	/// </summary>
	private string ApplyDisplayChoice(string outp)
	{
		return FormulaOutput.Apply(_display.SelectedIndex, outp);
	}

	private XyFuncContext BuildContext(int from, int to, string func)
	{
		List<XyVerify.Row> rows = new List<XyVerify.Row>(DrawStore.Rows.Count);
		foreach (Draw d in DrawStore.Rows)
		{
			rows.Add(new XyVerify.Row
			{
				Year = ParseYear(d.Date),
				Month = ParseDatePart(d.Date, 5),
				Day = ParseDatePart(d.Date, 8),
				Period = d.Period,
				Balls = d.Balls
			});
		}
		// 窗口1：把「公式显示格式 / 公式输出方式 / 保存公式 / 专用格式」传给查询内核
		// （ParseTokens 认 显示=N、保存公式、专用格式；显示 = COMBO5 的 m_anXy1SetValue[8]，0..5）
		string pa = _paramA.Text ?? "";
		if (_mode == "query")
		{
			int showMode = _showMode.SelectedIndex;
			if (showMode < 0) showMode = 0;
			pa = "显示=" + showMode + ";项数=" + (_terms.SelectedIndex + 1)
				+ ";阶段=" + (s_stageKind == 1 ? "连错" : "连准")
				+ ";阶段期数=" + s_stageN
				+ (_saveFormula.IsChecked ? ";保存公式" : "")
				// 源码：专用格式（[14]）只在保存公式（[16]）勾上时生效，见 XiaoYaoDlg.cpp 3214
				+ (_saveFormula.IsChecked && _zyk.IsChecked ? ";专用格式" : "");
			// 「历史分析」只有勾上才铺历史块（Terms 由 from/to 决定）；这里把模式也传给内核
			if (_history.IsChecked)
			{
				int hn = ParseInt(_historyN.Text, 100);
				if (hn < 1) hn = 1;
				if (hn > 100) hn = 100;
				pa += ";历史=" + hn;
			}
			if (_excludeSame.IsChecked) pa += ";排除=" + ParseInt(_excludeN.Text, 10);
			if (_limitFind.IsChecked) pa += ";只要=" + ParseInt(_findN.Text, 200);
		}

		XyFuncContext ctx = new XyFuncContext
		{
			Input = _imported ?? "",
			Rows = rows,
			EndIndex = Math.Max(0, Math.Min(to, rows.Count - 1)),
			Terms = Math.Max(0, to - from + 1),
			// 单窗口「公式查询」：属性类型就用界面下拉（记忆键 ui.window1.class）。
			// 这是**唯一**允许把界面值当属性类用的地方；方案运算（PlanPage → XyFanganOps.ComputeInner）
			// 一律忽略这个值，只认方案里的「设置公式属性」/窗口设置。
			ClassIdx = _class.SelectedIndex < 0 ? 0 : _class.SelectedIndex,
			Dir = s_dir,
			ParamA = _mode == "query" ? 0 : (_limitFind.IsChecked ? ParseInt(_findN.Text, 200) : ParseInt(_paramA.Text, 0)),
			// 窗口1：参数B 就是「公式级别」序号（0..22，最后一项=未筛选的顺序全公式集）
			ParamB = _mode == "query" ? s_level : (_excludeSame.IsChecked ? ParseInt(_excludeN.Text, 10) : ParseInt(_paramB.Text, 0)),
			ParamAText = pa,
			ParamBText = _paramB.Text ?? "",
			Left = s_left,
			Right = s_right,
			SizeOrder = s_sortSize,
			Note = func
		};
		return ctx;
	}

	/// <summary>
	/// 窗口4 的文本/属性转换类功能（原版 MakeXy4* 系列）。
	/// 返回 null 表示这个功能不走这条路径，继续走公式池。
	/// </summary>
	private string TryTextFunc(string func, int endIndex)
	{
		string input = "";
		int cls = _class.SelectedIndex;
		if (cls < 0 || cls >= XyClassValue.Count) cls = 0;
		int year = (endIndex >= 0 && endIndex < DrawStore.Rows.Count)
			? ParseYear(DrawStore.Rows[endIndex].Date) : DateTime.Now.Year;
		string arg = (_paramA.Text ?? "").Trim();

		switch (func)
		{
			case "删除括号":
				return XyTextFuncs.DeleteBrackets(input);
			case "过滤号码":
				if (arg.Length == 0) return "参数A 里填要保留的号码，如 03,08,15";
				return XyTextFuncs.FilterNumbers(input, arg);
			case "过滤属性":
				if (arg.Length == 0) return "参数A 里填要保留的属性名，如 马,兔";
				return XyTextFuncs.FilterAttrs(input, arg);
			case "号码换属性":
				return XyTextFuncs.HaomaToShuxing(input, cls, year);
			case "属性换号码":
				return XyTextFuncs.ShuxingToHaoma(input, cls, year);
			case "生肖换肖位":
				return XyTextFuncs.ShengxiaoToXiaowei(input, year);
			case "属性表":
			case "全属性":
				return XyTextFuncs.AttrTable(cls, year);
			default:
				return null;
		}
	}

	private static string DoStats(int a, int b, List<FormulaParser.Formula> formulas, int topN, string note)
	{
		int[] count = new int[50];
		int periods = 0;
		for (int i = a; i <= b; i++)
		{
			foreach (int r in ResultsFor(i, formulas)) count[r]++;
			periods++;
		}
		List<int> order = new List<int>();
		for (int n = 1; n <= 49; n++) order.Add(n);
		order.Sort(delegate (int x, int y) { return count[y].CompareTo(count[x]); });

		StringBuilder sb = new StringBuilder();
		sb.AppendLine(note + "；最近 " + periods + " 期（到 " + DrawStore.Rows[b].Date + "）");
		int total = 0;
		for (int n = 1; n <= 49; n++) total += count[n];
		sb.AppendLine("合计 " + total + " 次，平均 " + (total / 49.0).ToString("0.0") + " 次/号");
		sb.AppendLine();
		for (int i = 0; i < Math.Min(topN, 49); i++)
		{
			int n = order[i];
			sb.AppendLine((i + 1) + ". 号" + n.ToString("00") + "  " + count[n] + " 次");
		}
		sb.AppendLine();
		sb.AppendLine("全部：");
		for (int n = 1; n <= 49; n++) sb.Append(n.ToString("00") + ":" + count[n] + "  ");
		if (s_mod == 12)
		{
			string[] d2 = DrawStore.Rows[b].Date.Split('-');
			int yi = ZodiacCalendar.YearIndex(int.Parse(d2[0]), int.Parse(d2[1]), int.Parse(d2[2]));
			sb.AppendLine();
			sb.AppendLine("生肖（" + ZodiacCalendar.Zodiac[yi] + "年，模12）:");
			for (int v = 1; v <= 12; v++) sb.Append(ZodiacCalendar.Name(v, yi) + ":" + count[v] + "  ");
		}
		return sb.ToString();
	}

	private static string DoSynth(int a, int b, List<FormulaParser.Formula> formulas, int size, int minCount, string note)
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine(note + "；每组 " + size + " 行，取次数≥" + minCount);
		int step = Math.Max(1, (b - a) / 5 + 1);
		for (int i = a; i <= b; i += step)
		{
			int[] res = ResultsFor(i, formulas);
			int[] sel = MxyEngine.Synthesize(res, size, minCount);
			sb.AppendLine();
			sb.AppendLine(DrawStore.Rows[i].Label);
			sb.Append(MxyEngine.Describe(sel));
			if (i + 1 < DrawStore.Rows.Count)
			{
				int target = DrawStore.Rows[i + 1].Balls[5];
				sb.AppendLine();
				sb.Append("下一期平码六 " + target.ToString("00") + " → 〖" + sel[target] + "次〗");
			}
		}
		return sb.ToString();
	}

	private static string DoGroup(int index, List<FormulaParser.Formula> formulas, int size, int topN, string note)
	{
		int[] res = ResultsFor(index, formulas);
		StringBuilder sb = new StringBuilder();
		sb.AppendLine(note + "；" + DrawStore.Rows[index].Label + "，每组 " + size + " 行");
		int groups = (res.Length + size - 1) / size;
		sb.AppendLine("共 " + groups + " 组，显示前 " + Math.Min(topN, groups) + " 组");
		for (int g = 0; g < Math.Min(topN, groups); g++)
		{
			int[] cnt = new int[50];
			int start = g * size;
			int end = Math.Min(start + size, res.Length);
			for (int k = start; k < end; k++) cnt[res[k]]++;
			sb.AppendLine();
			sb.AppendLine("第" + (g + 1) + "组（" + (end - start) + "行）：");
			List<int> nums = new List<int>();
			for (int n = 1; n <= 49; n++) if (cnt[n] > 0) nums.Add(n);
			nums.Sort(delegate (int x, int y) { return cnt[y].CompareTo(cnt[x]); });
			foreach (int n in nums) sb.Append(n.ToString("00") + "×" + cnt[n] + "  ");
		}
		return sb.ToString();
	}


	/// <summary>屏幕高度（DIP，去掉像素密度）：用来让结果区至少占半屏。</summary>
	private static double ScreenHeightDip()
	{
		try
		{
			Microsoft.Maui.Devices.DisplayInfo d = Microsoft.Maui.Devices.DeviceDisplay.MainDisplayInfo;
			double s = d.Density <= 0 ? 1 : d.Density;
			return d.Height / s;
		}
		catch { return 800; }
	}
	private static string DoVerify(int a, int b, List<FormulaParser.Formula> formulas, int topN, string note, string func = "")
	{
		// 照原版 GetXyGongshiYangzhengData 的输出格式：公式头 → 统计行 → 逐期明细
		List<XyVerify.Row> rows = new List<XyVerify.Row>(DrawStore.Rows.Count);
		foreach (Draw d in DrawStore.Rows)
		{
			rows.Add(new XyVerify.Row
			{
				Year = ParseYear(d.Date),
				Month = ParseDatePart(d.Date, 5),
				Day = ParseDatePart(d.Date, 8),
				Period = d.Period,
				Balls = d.Balls
			});
		}
		HashSet<int> dirs = new HashSet<int> { s_dir };
		int n = b - a + 1;
		XyVerify.Mode mode = XyVerify.Mode.Xiaoyao;
		if (func == "球模验证") mode = XyVerify.Mode.Qiumo;
		else if (func == "定位验证") mode = XyVerify.Mode.Dingwei;
		StringBuilder sb = new StringBuilder();
		int shown = 0;
		foreach (FormulaParser.Formula f in formulas)
		{
			if (shown >= topN) break;
			shown++;
			sb.Append(XyVerify.Run(f, rows, b, n, dirs, mode, s_left, s_right).Text);
			sb.Append('\n');
		}
		if (shown == 0) sb.AppendLine("没有可验证的公式。");
		return sb.ToString();
	}

	private static int ParseYear(string date)
	{
		if (string.IsNullOrEmpty(date) || date.Length < 4) return DateTime.Now.Year;
		int y;
		return int.TryParse(date.Substring(0, 4), out y) ? y : DateTime.Now.Year;
	}

	/// <summary>从 "2026-12-08" 里取月/日（两期开奖行要写 YYYY年MM月DD日）。</summary>
	private static int ParseDatePart(string date, int start)
	{
		if (string.IsNullOrEmpty(date) || date.Length < start + 2) return 1;
		int v;
		return int.TryParse(date.Substring(start, 2), out v) ? v : 1;
	}

	private static string DoVerifyOld(int a, int b, List<FormulaParser.Formula> formulas, int topN, string note)
	{
		int n = b - a + 1;
		int[] hits = new int[formulas.Count];
		for (int i = a; i <= b; i++)
		{
			int[] res = ResultsFor(i, formulas);
			int target = i + 1 < DrawStore.Rows.Count ? DrawStore.Rows[i + 1].Balls[5] : 0;
			if (target == 0) continue;
			for (int f = 0; f < res.Length; f++) if (res[f] == target) hits[f]++;
		}
		List<int> order = new List<int>();
		for (int f = 0; f < formulas.Count; f++) order.Add(f);
		order.Sort(delegate (int x, int y) { return hits[y].CompareTo(hits[x]); });

		StringBuilder sb = new StringBuilder();
		sb.AppendLine(note + "；验证 " + n + " 期，方向=特别号，模 " + s_mod);
		if (s_mod == 12 && DrawStore.Rows.Count > b)
		{
			string[] dz = DrawStore.Rows[b].Date.Split('-');
			int yl = ZodiacCalendar.YearIndex(int.Parse(dz[0]), int.Parse(dz[1]), int.Parse(dz[2]));
			sb.Append("号码对照：");
			for (int v = 1; v <= 12; v++) sb.Append(v.ToString("00") + ZodiacCalendar.Name(v, yl) + " ");
			sb.AppendLine();
		}
		sb.AppendLine();
		int shown = 0;
		foreach (int f in order)
		{
			if (shown >= topN) break;
			shown++;
			int runHit = 0, runMiss = 0, bestHit = 0, bestMiss = 0;
			List<string> rows = new List<string>();
			for (int i = a; i <= b; i++)
			{
				int[] res = ResultsFor(i, formulas);
				int target = i + 1 < DrawStore.Rows.Count ? DrawStore.Rows[i + 1].Balls[6] : 0;
				int val = res[f];
				int tgtVal = target == 0 ? 0 : ((((target - 1) % s_mod) + s_mod) % s_mod) + 1;
				bool ok = target != 0 && (s_region ? InRegion(tgtVal, val) : val == tgtVal);
				if (ok) { runHit++; runMiss = 0; } else { runMiss++; runHit = 0; }
				if (runHit > bestHit) bestHit = runHit;
				if (runMiss > bestMiss) bestMiss = runMiss;
				if (target != 0)
				{
					Draw dr = DrawStore.Rows[i];
					string[] dd = dr.Date.Split('-');
					int yi = ZodiacCalendar.YearIndex(int.Parse(dd[0]), int.Parse(dd[1]), int.Parse(dd[2]));
					rows.Add("  " + dr.Label + ":" + string.Join("-", Array.ConvertAll(dr.Balls, delegate (int x) { return x.ToString("00"); }))
						+ "  " + ZodiacCalendar.StandardName(tgtVal) + ", " + (ok ? "√" : "  ") + " [" + val.ToString("00") + "]");
				}
			}
			sb.AppendLine("公式#" + (f + 1) + "  总期:" + n + "  命中:" + hits[f]
				+ "  命中率:" + (n == 0 ? 0 : hits[f] * 100 / n) + "%"
				+ "  最久连中:" + bestHit + "  最久连不中:" + bestMiss);
			if (shown == 1)
			{
				foreach (string r in rows) sb.AppendLine(r);
			}
			sb.AppendLine();
		}
		return sb.ToString();
	}

	private static string DoBatch(int a, int b, List<FormulaParser.Formula> formulas, int size, int minCount, int topN, string note)
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine(note + "；逐期计算（每组 " + size + " 行，次数≥" + minCount + "）");
		for (int i = a; i <= b; i++)
		{
			int[] res = ResultsFor(i, formulas);
			int[] sel = MxyEngine.Synthesize(res, size, minCount);
			List<int> order = new List<int>();
			for (int n = 1; n <= 49; n++) order.Add(n);
			order.Sort(delegate (int x, int y) { return sel[y].CompareTo(sel[x]); });
			sb.Append(DrawStore.Rows[i].Label + " 前" + Math.Min(topN, 5) + ": ");
			for (int k = 0; k < Math.Min(topN, 5); k++) sb.Append(order[k].ToString("00") + "(" + sel[order[k]] + ") ");
			if (i + 1 < DrawStore.Rows.Count)
			{
				int target = DrawStore.Rows[i + 1].Balls[5];
				sb.Append("| 实开 " + target.ToString("00") + " → 〖" + sel[target] + "次〗");
			}
			sb.AppendLine();
		}
		return sb.ToString();
	}
}
