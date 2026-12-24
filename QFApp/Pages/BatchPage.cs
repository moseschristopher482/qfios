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
/// 窗口3 · 批量计算 —— 版式照数据大师：
///   公式输入框（行数 / ⛶ / ⋮）
///   期数 ▾ | 方向 ▾ | 查询N期
///   功能选择 ▾ | 执行 | 清除 | 保存
///   左界 | 右界 | 参数A | 参数B
///   ☑显码次 ☐详细内容 ☑排除相同 [N] 期公式
///   分组 [N] 条/组  操作 [N] 期分公式
///   统计结果（⛶ / ⋮）
/// </summary>
public class BatchPage : ContentPage
{
	private VerticalStackLayout _root;
	private Border _outBox;
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly Editor _input = new Editor { Placeholder = "每行一条公式", HeightRequest = 140, FontSize = 13, BackgroundColor = Colors.White };
	private readonly Label _lines = new Label { Text = "0行", FontSize = 11, TextColor = SubColor, VerticalOptions = LayoutOptions.Center };
	private readonly Picker _period = new Picker { Title = "期数", WidthRequest = 120 };
	private readonly Picker _dir = new Picker { Title = "方向", WidthRequest = 100 };
	private readonly Entry _nTerms = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 70 };
	private readonly Picker _func = new Picker { Title = "功能选择", WidthRequest = 140 };
	private readonly Entry _left = new Entry { Text = "3", Keyboard = Keyboard.Numeric, WidthRequest = 50 };
	private readonly Entry _right = new Entry { Text = "3", Keyboard = Keyboard.Numeric, WidthRequest = 50 };
	private readonly Entry _paramA = new Entry { Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly Entry _paramB = new Entry { Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly CheckBox _showMaCi = new CheckBox { IsChecked = true };
	private readonly CheckBox _detail = new CheckBox();
	private readonly CheckBox _exclude = new CheckBox { IsChecked = true };
	private readonly Entry _excludeN = new Entry { Text = "5", Keyboard = Keyboard.Numeric, WidthRequest = 50 };
	private readonly Entry _group = new Entry { Text = "1", Keyboard = Keyboard.Numeric, WidthRequest = 50 };
	private readonly Entry _op = new Entry { Text = "0", Keyboard = Keyboard.Numeric, WidthRequest = 50 };
	private readonly Label _out = new Label { FontSize = 12, TextColor = TitleColor, FontFamily = "Menlo", LineHeight = 1.35, LineBreakMode = LineBreakMode.WordWrap };
	private readonly ActivityIndicator _busy = new ActivityIndicator { IsRunning = false, IsVisible = false, Color = Color.FromArgb("#2F6BFF") };
	private readonly ProgressBar _pbar = new ProgressBar { Progress = 0, IsVisible = false, HeightRequest = 4 };
	private readonly Label _hint = new Label { FontSize = 11, TextColor = SubColor };
	private readonly Label _progText = new Label { FontSize = 11, TextColor = SubColor, IsVisible = false };
	private Border _formBox;
	// 界面记忆（窗口3）：控件 ↔ ui.window3.*（见 Services/UiState.cs、Services/UiBinder.cs）
	private readonly UiBinder _ui;

	public BatchPage()
	{
		Title = "批量计算 窗口3";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(12, 8, 12, 24) };
		

		// 公式输入框
		Border inBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10)
		};
		VerticalStackLayout inIn = new VerticalStackLayout { Spacing = 6 };
		Grid inHead = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		inHead.Add(new Label { Text = "📄 公式输入框", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		inHead.Add(_lines, 1, 0);
		Button lib = new Button { Text = "📥导入", FontSize = 12, WidthRequest = 66, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Color.FromArgb("#EEF4FF"), TextColor = Color.FromArgb("#1E4FD8"), CornerRadius = 8 };
		lib.Clicked += delegate { _ = LibraryPicker.PickSystemAsync(this, _input, "导入公式库（批量计算）"); };
		inHead.Add(lib, 2, 0);
		Button inEx = new Button { ImageSource = Microsoft.Maui.Controls.ImageSource.FromFile("expand.png"), WidthRequest = 34, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent };
		inEx.Clicked += delegate { _input.HeightRequest = _input.HeightRequest > 220 ? 140 : 340; };
		inHead.Add(inEx, 3, 0);
		Button more = new Button { Text = "⋮", FontSize = 18, WidthRequest = 32, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		more.Clicked += delegate { _ = ShowInputMenu(); };
		inHead.Add(more, 4, 0);
		inIn.Children.Add(inHead);
		inIn.Children.Add(_input);
		inBox.Content = inIn;
		_formBox = inBox;
		root.Children.Add(inBox);

		// 期数 / 方向 / 查询N期
		Grid r1 = new Grid { ColumnSpacing = 6 };
		for (int i = 0; i < 3; i++) r1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r1.Add(F("期次(目标期)", _period), 0, 0);
		r1.Add(F("方向", _dir), 1, 0);
		r1.Add(F("查询N期", _nTerms), 2, 0);
		root.Children.Add(r1);

		// 功能选择 + 执行/清除/保存
		Grid r2 = new Grid { ColumnSpacing = 6 };
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.Add(F("功能选择", _func), 0, 0);
		r2.Add(Btn("执行", true, delegate { _ = ExecuteAsync(); }), 1, 0);
		PageStop.Attach(this, r2);
		r2.Add(Btn("清除", false, delegate { _input.Text = ""; _out.Text = ""; _hint.Text = ""; }), 2, 0);
		r2.Add(Btn("保存", false, delegate { _ = SaveAsync(); }), 3, 0);
		root.Children.Add(r2);

		// 左界 / 右界 / 参数A / 参数B
		Grid r3 = new Grid { ColumnSpacing = 6 };
		for (int i = 0; i < 4; i++) r3.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r3.Add(F("左界", _left), 0, 0);
		r3.Add(F("右界", _right), 1, 0);
		r3.Add(F("参数A", _paramA), 2, 0);
		r3.Add(F("参数B", _paramB), 3, 0);
		root.Children.Add(r3);

		// 显码次 / 详细内容 / 排除相同 N 期公式
		Grid r4 = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Star }
			}
		};
		r4.Add(Cb("显码次", _showMaCi), 0, 0);
		r4.Add(Cb("详细内容", _detail), 1, 0);
		HorizontalStackLayout ex = new HorizontalStackLayout { Spacing = 4 };
		ex.Children.Add(_exclude);
		ex.Children.Add(new Label { Text = "排除相同", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		ex.Children.Add(_excludeN);
		ex.Children.Add(new Label { Text = "期公式", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		r4.Add(ex, 2, 0);
		root.Children.Add(r4);

		// 分组 / 操作
		Grid r5 = new Grid { ColumnSpacing = 6 };
		r5.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r5.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r5.Add(F("分组（条/组）", _group), 0, 0);
		r5.Add(F("操作（期分公式）", _op), 1, 0);
		root.Children.Add(r5);

		// 统计结果
		Border outBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10)
		};
		VerticalStackLayout outIn = new VerticalStackLayout { Spacing = 6 };
		Grid outHead = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		outHead.Add(new Label { Text = "Σ 统计结果", FontSize = 12, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		Button ex2 = new Button { ImageSource = Microsoft.Maui.Controls.ImageSource.FromFile("expand.png"), WidthRequest = 34, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent };
		ex2.Clicked += delegate { ResultPanel.ToggleFullscreen(_root, _outBox); };
		outHead.Add(ex2, 1, 0);
		Button om = new Button { Text = "⋮", FontSize = 18, WidthRequest = 32, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		om.Clicked += delegate { _ = ShowResultMenu(); };
		outHead.Add(om, 2, 0);
		outIn.Children.Add(outHead);
		outIn.Children.Add(_busy);
		outIn.Children.Add(_pbar);
		outIn.Children.Add(_hint);
		outIn.Children.Add(_out);
		outBox.Content = outIn;
		_outBox = outBox;
		root.Children.Add(outBox);

		_root = root;
		Content = WindowNav.Pin(this, 2, new ScrollView { Content = root });

		_func.Items.Add("批量");
		_func.Items.Add("球模批量");
		_func.Items.Add("区域批量");
		_func.Items.Add("文件批量");
		_func.Items.Add("文件球模批量");
		_func.Items.Add("文件区域批量");
		_func.Items.Add("目录批量");
		_func.Items.Add("目录球模批量");
		_func.Items.Add("目录区域批量");
		_func.Items.Add("分公式(2)");
		_func.Items.Add("球模分公式(2)");
		_func.Items.Add("区域分公式(2)");
		_func.SelectedIndex = 0;

		_dir.Items.Add("特别号");
		for (int i = 1; i <= 6; i++) _dir.Items.Add("平码" + "一二三四五六"[i - 1]);
		// 原版计算方向共 9 项：特别号(6)、平码一~六(0~5)、纯平码(7)、平特码(8)
		_dir.Items.Add("纯平码");
		_dir.Items.Add("平特码");
		_dir.SelectedIndex = 0;

		_input.TextChanged += delegate { UpdateLines(); };
		UpdateLines();

		// 界面记忆（窗口3）：所有选项都加完了，这里一次回填 + 挂「一改就记」
		_ui = new UiBinder(3)
			.Period(_period, "period")          // 期次(目标期)：存标签
			.Picker(_dir, "dir")                // 方向
			.EntryBox(_nTerms, "nTerms")        // 查询N期
			.Picker(_func, "func")              // 功能选择
			.EntryBox(_left, "left")            // 左界
			.EntryBox(_right, "right")          // 右界
			.EntryBox(_paramA, "paramA")        // 参数A
			.EntryBox(_paramB, "paramB")        // 参数B
			.Check(_showMaCi, "showMaCi")       // 显码次
			.Check(_detail, "detail")           // 详细内容
			.Check(_exclude, "excludeSame")     // 排除相同
			.EntryBox(_excludeN, "excludeN")    // 排除相同 N 期公式
			.EntryBox(_group, "group")          // 分组（条/组）
			.EntryBox(_op, "op");               // 操作（期分公式）
		_ui.Load();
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
			if (i == 6) { _ = Navigation.PushAsync(new PlanPage()); return; }
			_ = Navigation.PushAsync(new WorkbenchPage(modes[i]));
		};
		return win;
	}

	private static View F(string label, View control)
	{
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 2 };
		v.Children.Add(new Label { Text = label, FontSize = 11, TextColor = SubColor });
		v.Children.Add(control);
		return v;
	}

	private static View Cb(string text, CheckBox box)
	{
		HorizontalStackLayout h = new HorizontalStackLayout { Spacing = 4 };
		h.Children.Add(box);
		h.Children.Add(new Label { Text = text, FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		return h;
	}

	private static Button Btn(string text, bool primary, EventHandler handler)
	{
		Button b = new Button
		{
			Text = text,
			FontSize = 13,
			CornerRadius = 10,
			HeightRequest = 38,
			WidthRequest = 76,
			VerticalOptions = LayoutOptions.End,
			BackgroundColor = primary ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#EEF2F6"),
			TextColor = primary ? Colors.White : TitleColor
		};
		b.Clicked += handler;
		return b;
	}

	private void UpdateLines()
	{
		_lines.Text = ((_input.Text ?? "").Replace("\r", "").Split('\n').Length) + "行";
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (DrawStore.Rows.Count == 0 || DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
		// 窗口1「公式添入批量窗口」（源码 IDD_XY_DIALOG1 COMBO11 第 5 项 / BaseData.cpp 32394）→ 追加到公式输入框
		List<string> inbox = FormulaInbox.Consume(3);
		if (inbox.Count > 0)
		{
			// 追加口径统一在 FormulaInbox.Append（已有行保留、重复公式跳过），
			// _hint 直接给出「N 行 → M 行」，条数变化看得见。
			int added, skipped;
			string before = _input.Text ?? "";
			_input.Text = FormulaInbox.Append(before, inbox, out added, out skipped);
			_hint.Text = "窗口1 已添入 " + added + " 条公式" + (skipped > 0 ? "（重复 " + skipped + " 条已跳过）" : "")
				+ "：公式输入框 " + FormulaInbox.LineCount(before) + " 行 → " + FormulaInbox.LineCount(_input.Text) + " 行";
		}
		_period.Items.Clear();
		List<Draw> rows = DrawStore.Rows;
		if (rows.Count > 0)
		{
			int from = Math.Max(0, rows.Count - 60);
			for (int i = from; i < rows.Count; i++)
			{
				_period.Items.Add(DrawText.YearPeriod(rows[i]));
			}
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

	private async System.Threading.Tasks.Task ExecuteAsync()
	{
		if (DrawStore.Rows.Count == 0) { await DisplayAlert("提示", "开奖记录还没载入。", "好"); return; }
		int bad;
		List<FormulaParser.Formula> list = FormulaParser.Parse(_input.Text ?? "", out bad);
		if (list.Count == 0) { await DisplayAlert("提示", "公式输入框里没有公式。", "好"); return; }

		int total = DrawStore.Rows.Count;
		int baseFrom = Math.Max(0, total - 60);
		int end = _period.SelectedIndex >= 0 ? Math.Min(total - 1, baseFrom + _period.SelectedIndex) : total - 1;

		List<XyVerify.Row> rows = new List<XyVerify.Row>(total);
		foreach (Draw d in DrawStore.Rows)
		{
			// 年/月/日都从开奖日期取：只填年份的话，带「开奖月/开奖日」项的公式会按 1/1 算
			rows.Add(XyVerify.FromDraw(d));
		}

		string func = _func.SelectedIndex >= 0 ? _func.Items[_func.SelectedIndex] : "批量";
		XyFuncContext ctx = new XyFuncContext
		{
			Input = _input.Text ?? "",
			Rows = rows,
			EndIndex = end,
			Terms = ParseInt(_nTerms.Text, 10),
			Dir = _dir.SelectedIndex <= 0 ? 6 : (_dir.SelectedIndex <= 6 ? _dir.SelectedIndex - 1 : _dir.SelectedIndex),
			ParamA = ParseInt(_paramA.Text, 0),
			ParamB = ParseInt(_paramB.Text, 0),
			ParamAText = BuildTokens(),
			ParamBText = "",
			Left = ParseInt(_left.Text, 0),
			Right = ParseInt(_right.Text, 0),
		};

		Stopwatch sw = Stopwatch.StartNew();
		string outp;
		try
		{
			_busy.IsVisible = true; _busy.IsRunning = true; _pbar.IsVisible = true; _pbar.Progress = 0.15;
			// 批量计算：显示进度、可点⏹停止；不设自动放弃时间（内核每条公式都会检查停止）
			XyProgress.Begin();
			outp = await XyFuncRegistry.RunOffThreadAsync(func.Replace("(2)", ""), ctx, 0);
			if (string.IsNullOrEmpty(outp)) outp = "该功能没有输出。";
		}
		catch (Exception ex)
		{
			outp = "执行出错：" + ex.Message;
		}
		finally
		{
			try { XyProgress.End(); } catch { }
		}
		sw.Stop();
		_busy.IsRunning = false; _busy.IsVisible = false; _pbar.IsVisible = false;
		_hint.Text = "共 " + list.Count + " 条公式，耗时 " + sw.ElapsedMilliseconds + " 毫秒";
		ResultPanel.Set(_out, ResultFormat.Tidy(outp));
	}

	private string BuildTokens()
	{
		StringBuilder sb = new StringBuilder();
		if (_showMaCi.IsChecked) sb.Append("显码次;");
		if (_detail.IsChecked) sb.Append("详细;");
		if (_exclude.IsChecked) sb.Append("排除=").Append(ParseInt(_excludeN.Text, 5)).Append(';');
		sb.Append("分组=").Append(ParseInt(_group.Text, 1)).Append(';');
		sb.Append("操作=").Append(ParseInt(_op.Text, 0)).Append(';');
		return sb.ToString();
	}

	private async System.Threading.Tasks.Task SaveAsync()
	{
		try
		{
			string def = "批量_" + DateTime.Now.ToString("MMdd_HHmmss");
			string name = await DisplayPromptAsync("保存到公式库", "文件名（存在 XY/公式库，其它窗口能直接选）",
				"保存", "取消", "例如 我的公式库", -1, Keyboard.Text, def);
			if (string.IsNullOrWhiteSpace(name)) return;
			// 用户要求：再生成/导入时先清空旧公式，只保留本次结果（覆盖写）
			string path = FormulaLibrary.Save(name, _input.Text ?? "", false);
			await DisplayAlert("已保存", path, "好");
		}
		catch (Exception ex)
		{
			await DisplayAlert("保存失败", ex.Message, "好");
		}
	}

	private async System.Threading.Tasks.Task ShowInputMenu()
	{
		string pick = await Pickers.Choose(this, "输入框", new string[] { "从 App 文件列表选文件", "导入（文件夹）", "从公式库选文件", "用 Filza 打开公式库", "粘贴", "清空" });
		if (pick == "清空") _input.Text = "";
		else if (pick == "从 App 文件列表选文件") await LibraryPicker.PickSystemAsync(this, _input, "从公式库导入（批量计算）");
		else if (pick == "导入（文件夹）") await LibraryPicker.PickFolderAsync(this, _input, "从公式库文件夹导入（批量计算）");
		else if (pick == "从公式库选文件") await LibraryPicker.PickFileAsync(this, _input, "从文件 App / Filza 导入（批量计算）");
		else if (pick == "用 Filza 打开公式库") await LibraryPicker.OpenFilzaAsync(this, _input);
		else if (pick == "粘贴")
		{
			try
			{
				string clip = await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.GetTextAsync();
				if (!string.IsNullOrEmpty(clip)) _input.Text = (_input.Text ?? "") + clip;
			}
			catch { }
		}
	}

	private async System.Threading.Tasks.Task ShowResultMenu()
	{
		await ResultPanel.ShowMenuAsync(this, Title, _out, _hint, "Batch");
	}

	private static int ParseInt(string s, int def)
	{
		int v;
		return int.TryParse((s ?? "").Trim(), out v) ? v : def;
	}
}
