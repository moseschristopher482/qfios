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
/// 窗口5 · 结果综合 —— 版式照数据大师：
///   综合输入框（行数 / ⛶ / ⋮）
///   方向 ▾ | 期次 ▾ | ☐显码次
///   ☐详细信息 ☐强制号码  需要组数 [N]
///   [文本结果综合] [文本结果提取]  参数A  参数B
///   功能选择 ▾ | 执行 | 清除 | 保存
///   综合结果输出框（⛶ / ⋮）
/// </summary>
public class SynthPage : ContentPage
{
	private VerticalStackLayout _root;
	private Border _outBox;
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly Editor _input = new Editor { Placeholder = "把其他窗口的结果粘进来", HeightRequest = 150, FontSize = 13, BackgroundColor = Colors.White };
	private readonly Label _lines = new Label { Text = "0行", FontSize = 11, TextColor = SubColor, VerticalOptions = LayoutOptions.Center };
	private readonly Picker _dir = new Picker { Title = "方向", WidthRequest = 110 };
	private readonly Picker _period = new Picker { Title = "期次", WidthRequest = 140 };
	private readonly CheckBox _maCi = new CheckBox();
	private readonly CheckBox _detail = new CheckBox();
	private readonly CheckBox _force = new CheckBox();
	private readonly Entry _groups = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly Entry _paramA = new Entry { Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly Entry _paramB = new Entry { Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly Picker _func = new Picker { Title = "功能选择", WidthRequest = 150 };
	private readonly Label _out = new Label { FontSize = 12, TextColor = TitleColor, FontFamily = "Menlo", LineHeight = 1.35, LineBreakMode = LineBreakMode.WordWrap };
	private readonly ActivityIndicator _busy = new ActivityIndicator { IsRunning = false, IsVisible = false, Color = Color.FromArgb("#2F6BFF") };
	private readonly ProgressBar _pbar = new ProgressBar { Progress = 0, IsVisible = false, HeightRequest = 4 };
	private readonly Label _hint = new Label { FontSize = 11, TextColor = SubColor };
	// 界面记忆（窗口5）：控件 ↔ ui.window5.*（见 Services/UiState.cs、Services/UiBinder.cs）
	private readonly UiBinder _ui;

	public SynthPage()
	{
		Title = "结果综合 窗口5";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(12, 8, 12, 24) };
		

		// 综合输入框
		Border inBox = Card();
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
		inHead.Add(new Label { Text = "📄 综合输入框", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		inHead.Add(_lines, 1, 0);
		Button inImp = new Button { Text = "📥导入", FontSize = 12, WidthRequest = 66, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Color.FromArgb("#EEF4FF"), TextColor = Color.FromArgb("#1E4FD8"), CornerRadius = 8 };
		inImp.Clicked += delegate { _ = LibraryPicker.PickSystemAsync(this, _input, "导入（结果综合）"); };
		inHead.Add(inImp, 2, 0);
		Button inEx = new Button { ImageSource = Microsoft.Maui.Controls.ImageSource.FromFile("expand.png"), WidthRequest = 34, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent };
		inEx.Clicked += delegate { _input.HeightRequest = _input.HeightRequest > 220 ? 150 : 340; };
		inHead.Add(inEx, 3, 0);
		Button inMore = new Button { Text = "⋮", FontSize = 18, WidthRequest = 32, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		inMore.Clicked += delegate { _ = ShowInputMenu(); };
		inHead.Add(inMore, 4, 0);
		inIn.Children.Add(inHead);
		inIn.Children.Add(_input);
		inBox.Content = inIn;
		root.Children.Add(inBox);

		// 方向 / 期次 / 显码次
		Grid r1 = new Grid { ColumnSpacing = 6 };
		r1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r1.Add(F("方向", _dir), 0, 0);
		r1.Add(F("期次(目标期)", _period), 1, 0);
		r1.Add(Cb("显码次", _maCi), 2, 0);
		root.Children.Add(r1);

		// 详细信息 / 强制号码 / 需要组数
		Grid r2 = new Grid { ColumnSpacing = 6 };
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r2.Add(Cb("详细信息", _detail), 0, 0);
		r2.Add(Cb("强制号码", _force), 1, 0);
		HorizontalStackLayout g = new HorizontalStackLayout { Spacing = 4 };
		g.Children.Add(new Label { Text = "需要组数", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		g.Children.Add(_groups);
		r2.Add(g, 2, 0);
		root.Children.Add(r2);

		// 文本结果综合 / 文本结果提取 / 参数A / 参数B
		Grid r3 = new Grid { ColumnSpacing = 6 };
		r3.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r3.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r3.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r3.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r3.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r3.Add(Btn("文本结果综合", false, delegate { _ = RunNamedAsync("文本结果综合"); }), 0, 0);
		r3.Add(Btn("文本结果提取", false, delegate { _ = RunNamedAsync("文本结果提取"); }), 1, 0);
		r3.Add(F("参数A", _paramA), 2, 0);
		r3.Add(F("参数B", _paramB), 3, 0);
		root.Children.Add(r3);

		// 功能选择 + 执行/清除/保存
		Grid r4 = new Grid { ColumnSpacing = 6 };
		r4.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r4.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r4.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r4.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r4.Add(F("功能选择", _func), 0, 0);
		r4.Add(Btn("执行", true, delegate { _ = ExecuteAsync(); }), 1, 0);
		PageStop.Attach(this, r4);
		r4.Add(Btn("清除", false, delegate { _input.Text = ""; _out.Text = ""; _hint.Text = ""; }), 2, 0);
		r4.Add(Btn("保存", false, delegate { _ = SaveAsync(); }), 3, 0);
		root.Children.Add(r4);

		// 综合结果输出框
		Border outBox = Card();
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
		outHead.Add(new Label { Text = "📈 综合结果输出框", FontSize = 12, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		Button oEx = new Button { ImageSource = Microsoft.Maui.Controls.ImageSource.FromFile("expand.png"), WidthRequest = 34, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent };
		oEx.Clicked += delegate { ResultPanel.ToggleFullscreen(_root, _outBox); };
		outHead.Add(oEx, 1, 0);
		Button oMore = new Button { Text = "⋮", FontSize = 18, WidthRequest = 32, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		oMore.Clicked += delegate { _ = ShowResultMenu(); };
		outHead.Add(oMore, 2, 0);
		outIn.Children.Add(outHead);
		outIn.Children.Add(_busy);
		outIn.Children.Add(_pbar);
		outIn.Children.Add(_hint);
		outIn.Children.Add(_out);
		outBox.Content = outIn;
		_outBox = outBox;
		root.Children.Add(outBox);

		_root = root;
		Content = WindowNav.Pin(this, 4, new ScrollView { Content = root });

		_dir.Items.Add("特别号");
		for (int i = 1; i <= 6; i++) _dir.Items.Add("平码" + "一二三四五六"[i - 1]);
		// 原版计算方向共 9 项：特别号(6)、平码一~六(0~5)、纯平码(7)、平特码(8)
		_dir.Items.Add("纯平码");
		_dir.Items.Add("平特码");
		_dir.SelectedIndex = 0;
		foreach (string f in WindowSpecs.Of("synth").Funcs) _func.Items.Add(f);
		_func.SelectedIndex = 0;

		_input.TextChanged += delegate { UpdateLines(); };
		UpdateLines();

		// 界面记忆（窗口5）：所有选项都加完了，这里一次回填 + 挂「一改就记」
		_ui = new UiBinder(5)
			.Picker(_dir, "dir")                // 方向
			.Period(_period, "period")          // 期次(目标期)：存标签
			.Check(_maCi, "maCi")               // 显码次
			.Check(_detail, "detail")           // 详细信息
			.Check(_force, "force")             // 强制号码
			.EntryBox(_groups, "groups")        // 需要组数
			.EntryBox(_paramA, "paramA")        // 参数A
			.EntryBox(_paramB, "paramB")        // 参数B
			.Picker(_func, "func");             // 功能选择
		_ui.Load();
	}

	private void UpdateLines()
	{
		_lines.Text = ((_input.Text ?? "").Replace("\r", "").Split('\n').Length) + "行";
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
			if (i == 6) { _ = Navigation.PushAsync(new PlanPage()); return; }
			_ = Navigation.PushAsync(new WorkbenchPage(modes[i]));
		};
		return win;
	}

	private static Border Card()
	{
		return new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10)
		};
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
			FontSize = 12,
			CornerRadius = 10,
			HeightRequest = 36,
			VerticalOptions = LayoutOptions.End,
			Padding = new Thickness(10, 0),
			BackgroundColor = primary ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#EEF2F6"),
			TextColor = primary ? Colors.White : TitleColor
		};
		b.Clicked += handler;
		return b;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (DrawStore.Rows.Count == 0 || DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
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
		string func = _func.SelectedIndex >= 0 ? _func.Items[_func.SelectedIndex] : "";
		if (string.IsNullOrEmpty(func)) { await DisplayAlert("提示", "先选功能。", "好"); return; }
		await RunNamedAsync(func);
	}

	private async System.Threading.Tasks.Task RunNamedAsync(string func)
	{
		if (DrawStore.Rows.Count == 0) { await DisplayAlert("提示", "开奖记录还没载入。", "好"); return; }
		int total = DrawStore.Rows.Count;
		int baseFrom = Math.Max(0, total - 60);
		int end = _period.SelectedIndex >= 0 ? Math.Min(total - 1, baseFrom + _period.SelectedIndex) : total - 1;

		List<XyVerify.Row> rows = new List<XyVerify.Row>(total);
		foreach (Draw d in DrawStore.Rows)
		{
			// 年/月/日都从开奖日期取：只填年份的话，带「开奖月/开奖日」项的公式会按 1/1 算
			rows.Add(XyVerify.FromDraw(d));
		}

		XyFuncContext ctx = new XyFuncContext
		{
			Input = _input.Text ?? "",
			Rows = rows,
			EndIndex = end,
			Terms = 10,
			Dir = _dir.SelectedIndex <= 0 ? 6 : (_dir.SelectedIndex <= 6 ? _dir.SelectedIndex - 1 : _dir.SelectedIndex),
			ParamA = ParseInt(_groups.Text, 10),
			ParamB = ParseInt(_paramB.Text, 1),
			ParamAText = (_maCi.IsChecked ? "显码次;" : "") + (_detail.IsChecked ? "详细;" : "") + (_force.IsChecked ? "强制号码;" : "") + "组数=" + ParseInt(_groups.Text, 10) + ";",
			ParamBText = "",
		};

		Stopwatch sw = Stopwatch.StartNew();
		string outp;
		try
		{
			_busy.IsVisible = true; _busy.IsRunning = true; _pbar.IsVisible = true; _pbar.Progress = 0.15;
			outp = await XyFuncRegistry.RunOffThreadAsync(func, ctx);
			if (string.IsNullOrEmpty(outp)) outp = "该功能没有输出。";
		}
		catch (Exception ex) { outp = "执行出错：" + ex.Message; }
		sw.Stop();
		_busy.IsRunning = false; _busy.IsVisible = false; _pbar.IsVisible = false;
		_hint.Text = func + " · 耗时 " + sw.ElapsedMilliseconds + " 毫秒";
		ResultPanel.Set(_out, ResultFormat.Tidy(outp));
	}

	private async System.Threading.Tasks.Task SaveAsync()
	{
		try
		{
			XyDirs.Ensure();
			string path = System.IO.Path.Combine(XyDirs.Root, "综合结果_" + DateTime.Now.ToString("MMdd_HHmmss") + ".txt");
			await System.IO.File.WriteAllTextAsync(path, _out.Text ?? "");
			await DisplayAlert("已保存", path, "好");
		}
		catch (Exception ex) { await DisplayAlert("保存失败", ex.Message, "好"); }
	}

	private async System.Threading.Tasks.Task ShowInputMenu()
	{
		string pick = await Pickers.Choose(this, "综合输入框", new string[] { "从 App 文件列表选文件", "导入（文件夹）", "粘贴", "清空" });
		if (pick == "清空") _input.Text = "";
		else if (pick == "从 App 文件列表选文件") await LibraryPicker.PickSystemAsync(this, _input, "从公式库导入（结果综合）");
		else if (pick == "导入（文件夹）") await LibraryPicker.PickFolderAsync(this, _input, "从公式库文件夹导入（结果综合）");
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
		await ResultPanel.ShowMenuAsync(this, Title, _out, _hint, "Synth");
	}

	private static int ParseInt(string s, int def)
	{
		int v;
		return int.TryParse((s ?? "").Trim(), out v) ? v : def;
	}
}
