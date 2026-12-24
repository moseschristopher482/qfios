using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 窗口8 · 随机公式 —— 版式照数据大师：
///   平码球序 ▾ | 计算方向 ▾ | 期次 ▾
///   公式属性：○直接生成 [类 ▾]  ○混合属性
///   公式项数 [2]→[8] 项   ☐专用库   数字项：○固定值 [0] ○模数内变化
///   ☑排除相同 [30] 期公式  创建 [10] 库，从第 [1] 库开始，每个库 [100] 条公式
///   ☑只选择 [10] 期命中 [0]→[10]
///   公式类型 [区域 ▾]  左界 [4] 右界 [4]
///   功能选择 ▾  [执行] [清除]
///   [保存]  生成前将清空目标目录旧库文件
///   生成结果（⛶ / ⋮）
/// </summary>
public class RandomPage : ContentPage
{
	private VerticalStackLayout _root;
	private Border _outBox;
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly Picker _sort = new Picker { Title = "平码球序" };
	private readonly Picker _dir = new Picker { Title = "计算方向" };
	private readonly Picker _period = new Picker { Title = "期次" };
	private readonly RadioButton _direct = new RadioButton { IsChecked = true };
	private readonly RadioButton _mixed = new RadioButton();
	private readonly Picker _class = new Picker { Title = "公式属性" };
	private readonly Entry _termFrom = new Entry { Text = "2", Keyboard = Keyboard.Numeric, WidthRequest = 46 };
	private readonly Entry _termTo = new Entry { Text = "8", Keyboard = Keyboard.Numeric, WidthRequest = 46 };
	private readonly CheckBox _zyk = new CheckBox();
	private readonly RadioButton _fixed = new RadioButton { IsChecked = true };
	private readonly RadioButton _rand = new RadioButton();
	private readonly Entry _fixedVal = new Entry { Text = "0", Keyboard = Keyboard.Numeric, WidthRequest = 46 };
	private readonly CheckBox _exclude = new CheckBox { IsChecked = true };
	private readonly Entry _excludeN = new Entry { Text = "30", Keyboard = Keyboard.Numeric, WidthRequest = 46 };
	private readonly Entry _kuCount = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 46 };
	private readonly Entry _kuStart = new Entry { Text = "1", Keyboard = Keyboard.Numeric, WidthRequest = 46 };
	private readonly Entry _perKu = new Entry { Text = "100", Keyboard = Keyboard.Numeric, WidthRequest = 56 };
	private readonly CheckBox _only = new CheckBox { IsChecked = true };
	private readonly Entry _onlyTerms = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 46 };
	private readonly Entry _hitFrom = new Entry { Text = "0", Keyboard = Keyboard.Numeric, WidthRequest = 42 };
	private readonly Entry _hitTo = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 42 };
	private readonly Picker _type = new Picker { Title = "公式类型" };
	private readonly Entry _left = new Entry { Text = "4", Keyboard = Keyboard.Numeric, WidthRequest = 42 };
	private readonly Entry _right = new Entry { Text = "4", Keyboard = Keyboard.Numeric, WidthRequest = 42 };
	private readonly Picker _func = new Picker { Title = "功能选择" };
	private readonly Entry _outDir = new Entry { Placeholder = "生成公式库保存目录（可留空；留空=公式库下按属性文件夹）", FontSize = 12 };
	private readonly Label _out = new Label { FontSize = 11, TextColor = TitleColor, FontFamily = "Menlo", LineHeight = 1.35, LineBreakMode = LineBreakMode.WordWrap };
	private readonly ActivityIndicator _busy = new ActivityIndicator { IsRunning = false, IsVisible = false, Color = Color.FromArgb("#2F6BFF") };
	private readonly ProgressBar _pbar = new ProgressBar { Progress = 0, IsVisible = false, HeightRequest = 4 };
	private readonly Label _hint = new Label { FontSize = 11, TextColor = SubColor };
	private Grid _formRow;
	// 界面记忆（窗口8）：控件 ↔ ui.window8.*（见 Services/UiState.cs、Services/UiBinder.cs）
	private readonly UiBinder _ui;

	public RandomPage()
	{
		Title = "随机公式 窗口8";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(12, 8, 12, 24) };
		

		// 球序 / 方向 / 期次
		Grid r1 = new Grid { ColumnSpacing = 6 };
		for (int i = 0; i < 3; i++) r1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r1.Add(F("平码球序", PickList.Attach(this, _sort, "平码球序")), 0, 0);
		r1.Add(F("计算方向", PickList.Attach(this, _dir, "计算方向")), 1, 0);
		r1.Add(F("期次(目标期)", PickList.Attach(this, _period, "期次(目标期)")), 2, 0);
		root.Children.Add(r1);
		_formRow = r1;

		// 公式属性
		Grid r2 = new Grid { ColumnSpacing = 6 };
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r2.Add(Radio("直接生成", _direct), 0, 0);
		r2.Add(Radio("混合属性", _mixed), 1, 0);
		r2.Add(F("", PickList.Attach(this, _class, "公式属性")), 2, 0);
		root.Children.Add(r2);

		// 项数 / 专用库
		HorizontalStackLayout r3 = new HorizontalStackLayout { Spacing = 6 };
		r3.Children.Add(new Label { Text = "公式项数", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r3.Children.Add(_termFrom);
		r3.Children.Add(new Label { Text = "→", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r3.Children.Add(_termTo);
		r3.Children.Add(new Label { Text = "项", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r3.Children.Add(_zyk);
		r3.Children.Add(new Label { Text = "专用库  数字项：", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		root.Children.Add(r3);

		// 数字项
		HorizontalStackLayout r4 = new HorizontalStackLayout { Spacing = 6 };
		r4.Children.Add(_fixed);
		r4.Children.Add(new Label { Text = "固定值", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r4.Children.Add(_fixedVal);
		r4.Children.Add(_rand);
		r4.Children.Add(new Label { Text = "模数内变化", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		root.Children.Add(r4);

		// 排除 / 创建
		HorizontalStackLayout r5 = new HorizontalStackLayout { Spacing = 4 };
		r5.Children.Add(_exclude);
		r5.Children.Add(new Label { Text = "排除相同", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r5.Children.Add(_excludeN);
		r5.Children.Add(new Label { Text = "期公式  创建", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r5.Children.Add(_kuCount);
		r5.Children.Add(new Label { Text = "库，从第", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		root.Children.Add(r5);

		HorizontalStackLayout r6 = new HorizontalStackLayout { Spacing = 4 };
		r6.Children.Add(_kuStart);
		r6.Children.Add(new Label { Text = "库开始，每个库", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r6.Children.Add(_perKu);
		r6.Children.Add(new Label { Text = "条公式", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		root.Children.Add(r6);

		// 只选择命中
		HorizontalStackLayout r7 = new HorizontalStackLayout { Spacing = 4 };
		r7.Children.Add(_only);
		r7.Children.Add(new Label { Text = "只选择", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r7.Children.Add(_onlyTerms);
		r7.Children.Add(new Label { Text = "期命中", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r7.Children.Add(_hitFrom);
		r7.Children.Add(new Label { Text = "→", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r7.Children.Add(_hitTo);
		root.Children.Add(r7);

		// 公式类型 / 左右界
		Grid r8 = new Grid { ColumnSpacing = 6 };
		r8.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r8.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r8.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r8.Add(F("公式类型", PickList.Attach(this, _type, "公式类型")), 0, 0);
		r8.Add(F("左界", _left), 1, 0);
		r8.Add(F("右界", _right), 2, 0);
		root.Children.Add(r8);

		// 功能选择 + 执行/清除
		Grid r9 = new Grid { ColumnSpacing = 6 };
		r9.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r9.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r9.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r9.Add(F("功能选择", PickList.Attach(this, _func, "功能选择")), 0, 0);
		Button exec = new Button { Text = "执行", BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White, CornerRadius = 10, HeightRequest = 38, WidthRequest = 84, VerticalOptions = LayoutOptions.End };
		exec.Clicked += delegate { _ = ExecuteAsync(); };
		r9.Add(exec, 1, 0);
		Button clear = new Button { Text = "清除", BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor, CornerRadius = 10, HeightRequest = 38, WidthRequest = 84, VerticalOptions = LayoutOptions.End };
		clear.Clicked += delegate { _out.Text = ""; _hint.Text = ""; };
		r9.Add(clear, 2, 0);
		root.Children.Add(r9);

		// 指定目录（「生成公式库到指定目录」用；留空则自动存进公式库对应属性文件夹）
		Grid r9b = new Grid { ColumnSpacing = 6 };
		r9b.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r9b.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r9b.Add(new Label { Text = "目录", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		r9b.Add(_outDir, 1, 0);
		root.Children.Add(r9b);

		HorizontalStackLayout r10 = new HorizontalStackLayout { Spacing = 10 };
		Button save = new Button { Text = "保存", BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor, CornerRadius = 10, HeightRequest = 34, WidthRequest = 84 };
		save.Clicked += delegate { _ = SaveAsync(); };
		r10.Children.Add(save);
		r10.Children.Add(new Label { Text = "生成前将清空目标目录旧库文件", FontSize = 11, TextColor = Color.FromArgb("#B9C4BE"), VerticalOptions = LayoutOptions.Center });
		root.Children.Add(r10);

		// 生成结果
		Border outBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10)
		};
		VerticalStackLayout outIn = new VerticalStackLayout { Spacing = 6 };
		Grid oh = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		oh.Add(new Label { Text = "✦ 生成结果", FontSize = 12, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		Button oEx = new Button { ImageSource = Microsoft.Maui.Controls.ImageSource.FromFile("expand.png"), WidthRequest = 34, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent };
		oEx.Clicked += delegate { ResultPanel.ToggleFullscreen(_root, _outBox); };
		oh.Add(oEx, 1, 0);
		Button oMore = new Button { Text = "⋮", FontSize = 18, WidthRequest = 32, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		oMore.Clicked += delegate { _ = ShowResultMenu(); };
		oh.Add(oMore, 2, 0);
		outIn.Children.Add(oh);
		outIn.Children.Add(_busy);
		outIn.Children.Add(_pbar);
		outIn.Children.Add(_hint);
		outIn.Children.Add(new ScrollView { Content = _out, HeightRequest = 400 });
		outBox.Content = outIn;
		_outBox = outBox;
		root.Children.Add(outBox);

		_root = root;
		Content = WindowNav.Pin(this, 7, new ScrollView { Content = root });

		_sort.Items.Add("落球序");
		_sort.Items.Add("大小序");
		_sort.SelectedIndex = 0;

		_dir.Items.Add("特别号");
		for (int i = 1; i <= 6; i++) _dir.Items.Add("平码" + "一二三四五六"[i - 1]);
		// 原版计算方向共 9 项：特别号(6)、平码一~六(0~5)、纯平码(7)、平特码(8)
		_dir.Items.Add("纯平码");
		_dir.Items.Add("平特码");
		_dir.SelectedIndex = 0;

		for (int i = 0; i < MxyEngine.ClassNames.Length; i++)
		{
			_class.Items.Add(MxyEngine.ClassNames[i] + "[模" + MxyEngine.ClassMods[i] + "]");
		}
		_class.SelectedIndex = 0;

		_type.Items.Add("逍遥");
		_type.Items.Add("球模");
		_type.Items.Add("区域");
		_type.SelectedIndex = 2;

		foreach (string f in WindowSpecs.Of("random").Funcs) _func.Items.Add(f);
		_func.SelectedIndex = 0;

		// 界面记忆（窗口8）：所有选项都加完了，这里一次回填 + 挂「一改就记」
		_ui = new UiBinder(8)
			.Picker(_sort, "sort")              // 平码球序
			.Picker(_dir, "dir")                // 计算方向
			.Period(_period, "period")          // 期次(目标期)：存标签
			.Radio(_direct, "formDirect")       // 公式属性：直接生成
			.Radio(_mixed, "formMixed")         // 公式属性：混合属性
			.Picker(_class, "class")            // 公式属性类
			.EntryBox(_termFrom, "termFrom")    // 公式项数（从）
			.EntryBox(_termTo, "termTo")        // 公式项数（到）
			.Check(_zyk, "zyk")                 // 专用库
			.Radio(_fixed, "numFixed")          // 数字项：固定值
			.Radio(_rand, "numRand")            // 数字项：模数内变化
			.EntryBox(_fixedVal, "fixedVal")    // 固定值
			.Check(_exclude, "excludeSame")     // 排除相同
			.EntryBox(_excludeN, "excludeN")    // 排除相同 N 期公式
			.EntryBox(_kuCount, "kuCount")      // 创建 N 库
			.EntryBox(_kuStart, "kuStart")      // 从第 N 库开始
			.EntryBox(_perKu, "perKu")          // 每库 N 条公式
			.Check(_only, "only")               // 只选择
			.EntryBox(_onlyTerms, "onlyTerms")  // 只选择 N 期
			.EntryBox(_hitFrom, "hitFrom")      // 命中（从）
			.EntryBox(_hitTo, "hitTo")          // 命中（到）
			.Picker(_type, "type")              // 公式类型
			.EntryBox(_left, "left")            // 左界
			.EntryBox(_right, "right")          // 右界
			.Picker(_func, "func")              // 功能选择
			.EntryBox(_outDir, "outDir");       // 指定目录
		_ui.Load();
	}

	private static View F(string label, View control)
	{
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 2 };
		if (!string.IsNullOrEmpty(label)) v.Children.Add(new Label { Text = label, FontSize = 11, TextColor = SubColor });
		v.Children.Add(control);
		return v;
	}

	private static View Radio(string text, RadioButton rb)
	{
		HorizontalStackLayout h = new HorizontalStackLayout { Spacing = 4 };
		h.Children.Add(rb);
		h.Children.Add(new Label { Text = text, FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		return h;
	}

	private View BuildSwitcher(int cur)
	{
		Picker win = new Picker { Title = "切换窗口", FontSize = 13 };
		string[] modes = { "query", "verify", "batch", "stats", "synth", "group", "fangan", "random" };
		string[] names =
		{
			"公式查询 窗口1", "公式验证 窗口2", "批量计算 窗口3", "号码统计 窗口4",
			"结果综合 窗口5", "分组功能 窗口6", "方案设计 窗口7", "随机公式 窗口8"
		};
		foreach (string n in names) win.Items.Add(n);
		win.SelectedIndex = cur;
		win.SelectedIndexChanged += delegate
		{
			int i = win.SelectedIndex;
			if (i < 0 || i == cur) return;
			if (i == 1) { _ = Navigation.PushAsync(new VerifyPage()); return; }
			if (i == 2) { _ = Navigation.PushAsync(new BatchPage()); return; }
			if (i == 3) { _ = Navigation.PushAsync(new StatsPage()); return; }
			if (i == 4) { _ = Navigation.PushAsync(new SynthPage()); return; }
			if (i == 5) { _ = Navigation.PushAsync(new GroupPage()); return; }
			if (i == 6) { _ = Navigation.PushAsync(new PlanPage()); return; }
			_ = Navigation.PushAsync(new WorkbenchPage(modes[i]));
		};
		return win;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (DrawStore.Rows.Count == 0 || DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(false);
		_period.Items.Clear();
		List<Draw> rows = DrawStore.Rows;
		if (rows.Count > 0)
		{
			int from = Math.Max(0, rows.Count - 60);
			for (int i = from; i < rows.Count; i++)
			{
				_period.Items.Add(DrawText.YearPeriod(rows[i]));
			}
			// 用户要求：期次框只列已开出的期，默认最新开出的那一期
			_period.SelectedIndex = _period.Items.Count - 1;
		}
		// 期次列表刚建好：这时候才能按「上次选的目标期标签」恢复
		try { _ui.LoadDeferred(); } catch { }
		try { if (_period.SelectedIndex < 0 && _period.Items.Count > 0) _period.SelectedIndex = _period.Items.Count - 1; } catch { }
	}

	/// <summary>离开页面：把当前控件值全写一遍并立刻落盘。</summary>
	protected override void OnDisappearing()
	{
		try { _ui.SaveNow(); } catch { }
		base.OnDisappearing();
	}

	private string BuildTokens()
	{
		StringBuilder sb = new StringBuilder();
		if (_exclude.IsChecked) sb.Append("排除=").Append(ParseInt(_excludeN.Text, 30)).Append(';');
		sb.Append("项数=").Append(ParseInt(_termFrom.Text, 2)).Append('-').Append(ParseInt(_termTo.Text, 8)).Append(';');
		sb.Append("库数=").Append(ParseInt(_kuCount.Text, 10)).Append(';');
		sb.Append("起始库=").Append(ParseInt(_kuStart.Text, 1)).Append(';');
		sb.Append("每库=").Append(ParseInt(_perKu.Text, 100)).Append(';');
		if (_only.IsChecked)
		{
			sb.Append("只选择=").Append(ParseInt(_onlyTerms.Text, 10)).Append(',')
			  .Append(ParseInt(_hitFrom.Text, 0)).Append(',').Append(ParseInt(_hitTo.Text, 10)).Append(';');
		}
		sb.Append("类型=").Append(_type.SelectedIndex >= 0 ? _type.Items[_type.SelectedIndex] : "区域").Append(';');
		sb.Append("左界=").Append(ParseInt(_left.Text, 4)).Append(';');
		sb.Append("右界=").Append(ParseInt(_right.Text, 4)).Append(';');
		if (_zyk.IsChecked) sb.Append("专用库;");
		sb.Append(_fixed.IsChecked ? "数字项=固定," + ParseInt(_fixedVal.Text, 0) : "数字项=模内");
		sb.Append(';');
		sb.Append("类=").Append(_class.SelectedIndex >= 0 ? MxyEngine.ClassNames[_class.SelectedIndex] : "单特类");
		string _od = (_outDir.Text ?? "").Trim();
		if (_od.Length > 0) sb.Append(";目录=").Append(_od);
		return sb.ToString();
	}

	private async System.Threading.Tasks.Task ExecuteAsync()
	{
		if (DrawStore.Rows.Count == 0 || DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(false);
		int total = DrawStore.Rows.Count;
		int baseFrom = Math.Max(0, total - 60);
		int end = _period.SelectedIndex >= 0 ? Math.Min(total - 1, baseFrom + _period.SelectedIndex) : total - 1;

		List<XyVerify.Row> rows = new List<XyVerify.Row>(total);
		foreach (Draw d in DrawStore.Rows)
		{
			// 年/月/日都从开奖日期取：只填年份的话，带「开奖月/开奖日」项的公式会按 1/1 算
			rows.Add(XyVerify.FromDraw(d));
		}

		string func = _func.SelectedIndex >= 0 ? _func.Items[_func.SelectedIndex] : "开始生成公式库";
		XyFuncContext ctx = new XyFuncContext
		{
			Input = BuildTokens(),
			Rows = rows,
			EndIndex = end,
			Terms = ParseInt(_onlyTerms.Text, 10),
			ClassIdx = _class.SelectedIndex < 0 ? 0 : _class.SelectedIndex,
			Dir = _dir.SelectedIndex <= 0 ? 6 : (_dir.SelectedIndex <= 6 ? _dir.SelectedIndex - 1 : _dir.SelectedIndex),
			ParamA = ParseInt(_kuCount.Text, 10),
			ParamB = ParseInt(_perKu.Text, 100),
			ParamAText = BuildTokens(),
			ParamBText = "",
			Left = ParseInt(_left.Text, 4),
			Right = ParseInt(_right.Text, 4),
			SizeOrder = _sort.SelectedIndex == 1,
		};

		Stopwatch sw = Stopwatch.StartNew();
		string outp;
			_busy.IsVisible = true; _busy.IsRunning = true; _pbar.IsVisible = true; _pbar.Progress = 0.15;
		try { outp = await XyFuncRegistry.RunOffThreadAsync(func, ctx); }
		catch (Exception ex) { outp = "执行出错：" + ex.Message; }
		sw.Stop();
		if (string.IsNullOrEmpty(outp)) outp = "该功能没有输出。";
		_busy.IsRunning = false; _busy.IsVisible = false; _pbar.IsVisible = false;
		_hint.Text = func + " · 耗时 " + sw.ElapsedMilliseconds + " 毫秒";
		ResultPanel.Set(_out, outp);
	}

	private async System.Threading.Tasks.Task SaveAsync()
	{
		try
		{
			XyDirs.Ensure();
			string path = System.IO.Path.Combine(XyDirs.LibDir, "随机设置_" + DateTime.Now.ToString("MMdd_HHmmss") + ".txt");
			await System.IO.File.WriteAllTextAsync(path, BuildTokens());
			await DisplayAlert("已保存", path, "好");
		}
		catch (Exception ex) { await DisplayAlert("保存失败", ex.Message, "好"); }
	}

	private async System.Threading.Tasks.Task ShowResultMenu()
	{
		await ResultPanel.ShowMenuAsync(this, Title, _out, _hint, "Random");
	}

	private static int ParseInt(string s, int def)
	{
		int v;
		return int.TryParse((s ?? "").Trim(), out v) ? v : def;
	}
}
