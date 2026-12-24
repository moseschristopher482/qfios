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
/// 窗口4 · 号码统计 —— 版式照数据大师：
///   属性输入框（⛶ / ⋮）
///   属性手工选择（可展开）
///   功能选择等（可折叠）：计算方向 ▾ / 期次 ▾ / ☑强制号码
///                        ☑分属性显示 ☑显示码次
///                        功能选择 ▾ / 参数A
///                        参数B / [号码统计] [单属性号码统计] [执行] / [上移] [清除]
///   结果输出框（可展开）
/// </summary>
public class StatsPage : ContentPage
{
	private VerticalStackLayout _root;
	private Border _outBox;
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly Editor _input = new Editor { Placeholder = "平五波, 平三波, 平五肖", HeightRequest = 110, FontSize = 13, BackgroundColor = Colors.White };
	private readonly Picker _dir = new Picker { Title = "计算方向", WidthRequest = 110 };
	private readonly Picker _period = new Picker { Title = "期次", WidthRequest = 140 };
	// 源码窗口4 IDC_XIAOYAO4_LIST1「公式属性类」：m_anXy4SetValue[4]，默认 0（IninCtrl4 6160-6162）
	private readonly Picker _class = new Picker { Title = "公式属性类", WidthRequest = 150 };
	private readonly CheckBox _force = new CheckBox();
	private readonly CheckBox _split = new CheckBox { IsChecked = true };
	private readonly CheckBox _maCi = new CheckBox { IsChecked = true };
	private readonly Picker _func = new Picker { Title = "功能选择", WidthRequest = 150 };
	private readonly Entry _paramA = new Entry { Text = "", Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly Entry _paramB = new Entry { Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly Label _out = new Label { FontSize = 12, TextColor = TitleColor, FontFamily = "Menlo", LineHeight = 1.35, LineBreakMode = LineBreakMode.WordWrap };
	/// <summary>结果头第一行：基准 2026-343（最新开出）→ 算 344 期（开奖没补上会标红）。</summary>
	private readonly Label _basis = new Label { FontSize = 10, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap, IsVisible = false };
	private readonly ActivityIndicator _busy = new ActivityIndicator { IsRunning = false, IsVisible = false, Color = Color.FromArgb("#2F6BFF") };
	private readonly ProgressBar _pbar = new ProgressBar { Progress = 0, IsVisible = false, HeightRequest = 4 };
	// 统一进度卡：计算中… N/M 组合 + 暂停/中断（XyProgress 计数）
	private CalcProgressCard _calcCard;
	private readonly Label _hint = new Label { FontSize = 11, TextColor = SubColor };
	private Border _pickPanel;
	private Border _formPanel;
	// 界面记忆（窗口4）：控件 ↔ ui.window4.*（见 Services/UiState.cs、Services/UiBinder.cs）
	private readonly UiBinder _ui;

	public StatsPage()
	{
		Title = "号码统计 窗口4";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(12, 8, 12, 24) };
		

		// 属性输入框
		Border inBox = Card();
		VerticalStackLayout inIn = new VerticalStackLayout { Spacing = 6 };
		Grid inHead = Head("📄 属性输入框", out Button inImp, out Button inEx, out Button inMore);
		inEx.Clicked += delegate { _input.HeightRequest = _input.HeightRequest > 200 ? 110 : 320; };
		inMore.Clicked += delegate { _ = ShowInputMenu(); };
		inImp.Clicked += delegate { _ = LibraryPicker.PickSystemAsync(this, _input, "导入（号码统计）"); };
		inIn.Children.Add(inHead);
		inIn.Children.Add(_input);
		inBox.Content = inIn;
		root.Children.Add(inBox);

		// 属性手工选择
		Border pick = Card();
		VerticalStackLayout pickIn = new VerticalStackLayout { Spacing = 6 };
		Button pickToggle = new Button
		{
			Text = "▦ 属性手工选择   ▾",
			FontSize = 13,
			HeightRequest = 40,
			HorizontalOptions = LayoutOptions.Fill,
			BackgroundColor = Colors.Transparent,
			TextColor = TitleColor
		};
		View pickBody = BuildPickBody();
		pickBody.IsVisible = false;
		pickToggle.Clicked += delegate { pickBody.IsVisible = !pickBody.IsVisible; };
		pickIn.Children.Add(pickToggle);
		pickIn.Children.Add(pickBody);
		pick.Content = pickIn;
		_pickPanel = pick;
		root.Children.Add(pick);

		// 功能选择等
		Border form = Card();
		VerticalStackLayout formIn = new VerticalStackLayout { Spacing = 8 };
		Button formToggle = new Button
		{
			Text = "🎛 功能选择等   ▴",
			FontSize = 13,
			HeightRequest = 36,
			HorizontalOptions = LayoutOptions.Fill,
			BackgroundColor = Colors.Transparent,
			TextColor = TitleColor
		};
		VerticalStackLayout formBody = new VerticalStackLayout { Spacing = 8 };

		Grid r1 = new Grid { ColumnSpacing = 6 };
		r1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r1.Add(F("计算方向", _dir), 0, 0);
		r1.Add(F("期次(目标期)", _period), 1, 0);
		r1.Add(Cb("强制号码", _force), 2, 0);
		formBody.Children.Add(r1);

		Grid r1b = new Grid { ColumnSpacing = 6 };
		r1b.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r1b.Add(F("公式属性类", _class), 0, 0);
		formBody.Children.Add(r1b);

		Grid r2 = new Grid { ColumnSpacing = 6 };
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.Add(Cb("分属性显示", _split), 0, 0);
		r2.Add(Cb("显示码次", _maCi), 1, 0);
		formBody.Children.Add(r2);

		Grid r3 = new Grid { ColumnSpacing = 6 };
		r3.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r3.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r3.Add(F("功能选择", _func), 0, 0);
		r3.Add(F("参数A", _paramA), 1, 0);
		formBody.Children.Add(r3);

		Grid r4 = new Grid { ColumnSpacing = 6 };
		r4.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r4.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r4.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r4.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r4.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r4.Add(F("参数B", _paramB), 0, 0);
		r4.Add(Btn("号码统计", false, delegate { _ = RunNamedAsync("不规则号码统计"); }), 1, 0);
		r4.Add(Btn("单属性号码统计", false, delegate { _ = RunNamedAsync("不规则号码统计"); }), 2, 0);
		r4.Add(Btn("执行", true, delegate { _ = ExecuteAsync(); }), 3, 0);
		PageStop.Attach(this, r4);
		formBody.Children.Add(r4);

		HorizontalStackLayout ops = new HorizontalStackLayout { Spacing = 8 };
		ops.Children.Add(Btn("上移", false, delegate { _input.Text = ""; }));
		ops.Children.Add(Btn("清除", false, delegate { _input.Text = ""; _out.Text = ""; _hint.Text = ""; }));
		formBody.Children.Add(ops);

		formToggle.Clicked += delegate { formBody.IsVisible = !formBody.IsVisible; };
		formIn.Children.Add(formToggle);
		formIn.Children.Add(formBody);
		form.Content = formIn;
		_formPanel = form;
		root.Children.Add(form);

		// 结果输出框
		Border outBox = Card();
		VerticalStackLayout outIn = new VerticalStackLayout { Spacing = 6 };
		Grid outHead = Head("🧾 结果输出框", out Button outEx, out Button outMore);
		outEx.Clicked += delegate { ResultPanel.ToggleFullscreen(_root, _outBox); };
		outMore.Clicked += delegate { _ = ShowResultMenu(); };
		outIn.Children.Add(outHead);
		outIn.Children.Add(_basis);
		_calcCard = new CalcProgressCard();
		outIn.Children.Add(_calcCard);
		outIn.Children.Add(_busy);
		// 旧的细进度条不放进界面：进度条 + 暂停/中断统一由 _calcCard 提供（统一样式）
		outIn.Children.Add(_hint);
		outIn.Children.Add(_out);
		outBox.Content = outIn;
		_outBox = outBox;
		root.Children.Add(outBox);

		_root = root;
		Content = WindowNav.Pin(this, 3, new ScrollView { Content = root });

		_dir.Items.Add("特别号");
		for (int i = 1; i <= 6; i++) _dir.Items.Add("平码" + "一二三四五六"[i - 1]);
		// 原版计算方向共 9 项：特别号(6)、平码一~六(0~5)、纯平码(7)、平特码(8)
		_dir.Items.Add("纯平码");
		_dir.Items.Add("平特码");
		_dir.SelectedIndex = 0;
		foreach (string f in WindowSpecs.Of("stats").Funcs) _func.Items.Add(f);
		_func.SelectedIndex = 0;
		// 公式属性类：照源码 LIST1 的写法「名称公式[模NN]」，默认第 0 项
		for (int ci = 0; ci < MxyEngine.ClassNames.Length; ci++)
			_class.Items.Add(MxyEngine.ClassNames[ci] + "公式[模" + MxyEngine.ClassMods[ci].ToString("00") + "]");
		_class.SelectedIndex = 0;

		// 界面记忆（窗口4）：所有选项都加完了，这里一次回填 + 挂「一改就记」
		_ui = new UiBinder(4)
			.Picker(_dir, "dir")                // 计算方向
			.Period(_period, "period")          // 期次(目标期)：存标签
			.Check(_force, "force")             // 强制号码
			.Check(_split, "split")             // 分属性显示
			.Check(_maCi, "maCi")               // 显示码次
			.Picker(_class, "class")            // 公式属性类
			.Picker(_func, "func")              // 功能选择
			.EntryBox(_paramA, "paramA")        // 参数A
			.EntryBox(_paramB, "paramB");       // 参数B
		_ui.Load();
	}

	/// <summary>
	/// 属性手工选择：上半是原版那套「25 个类 → 属性值名 → 点一下追加到属性输入框」的选择器；
	/// 下半把 81 个基础参数名（原来的那些按钮）收进一个可展开的抽屉，老用法不受影响。
	/// </summary>
	private View BuildPickBody()
	{
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 8 };
		v.Children.Add(AttrPickerView.Build(this, _input, 0));

		View paramBody = BuildParamBody();
		paramBody.IsVisible = false;
		Button paramToggle = new Button
		{
			Text = "＋ 基础参数名（81 项）",
			FontSize = 12,
			HeightRequest = 32,
			HorizontalOptions = LayoutOptions.Fill,
			BackgroundColor = Colors.Transparent,
			TextColor = SubColor
		};
		paramToggle.Clicked += delegate
		{
			paramBody.IsVisible = !paramBody.IsVisible;
			paramToggle.Text = paramBody.IsVisible ? "－ 基础参数名（81 项）" : "＋ 基础参数名（81 项）";
		};
		v.Children.Add(paramToggle);
		v.Children.Add(paramBody);
		return v;
	}

	/// <summary>81 个基础参数名（平码一…期数合），点击同样追加到输入框。</summary>
	private View BuildParamBody()
	{
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 4 };
		HorizontalStackLayout row = new HorizontalStackLayout { Spacing = 4 };
		int col = 0;
		foreach (string n in MxyEngine.Names)
		{
			Button b = new Button
			{
				Text = n,
				FontSize = 11,
				HeightRequest = 28,
				Padding = new Thickness(6, 0),
				CornerRadius = 6,
				BackgroundColor = Color.FromArgb("#EEF2F6"),
				TextColor = TitleColor
			};
			string captured = n;
			b.Clicked += delegate
			{
				string cur = _input.Text ?? "";
				_input.Text = cur.Length == 0 ? captured : cur.TrimEnd() + ", " + captured;
			};
			row.Children.Add(b);
			if (++col % 3 == 0) { v.Children.Add(row); row = new HorizontalStackLayout { Spacing = 4 }; }
		}
		if (row.Children.Count > 0) v.Children.Add(row);
		return v;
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

	private static Grid Head(string title, out Button expand, out Button more)
	{
		Button imp;
		Grid g = Head(title, out imp, out expand, out more);
		imp.IsVisible = false;   // 结果框不需要导入
		return g;
	}

	private static Grid Head(string title, out Button import, out Button expand, out Button more)
	{
		Grid g = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		g.Add(new Label { Text = title, FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		import = new Button { Text = "📥导入", FontSize = 12, WidthRequest = 66, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Color.FromArgb("#EEF4FF"), TextColor = Color.FromArgb("#1E4FD8"), CornerRadius = 8 };
		expand = new Button { ImageSource = Microsoft.Maui.Controls.ImageSource.FromFile("expand.png"), WidthRequest = 34, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent };
		more = new Button { Text = "⋮", FontSize = 18, WidthRequest = 32, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		g.Add(import, 1, 0);
		g.Add(expand, 2, 0);
		g.Add(more, 3, 0);
		return g;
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

	/// <summary>其它页面（如历史统计）「添加到统计器」带过来的输入文本，进页面自动填进输入框。</summary>
	public static string PendingInput = "";

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (!string.IsNullOrEmpty(PendingInput))
		{
			try
			{
				_input.Text = PendingInput;
				PendingInput = "";
			}
			catch { }
		}
		if (DrawStore.Rows.Count == 0 || DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
		RefreshBasis();
		_period.Items.Clear();
		List<Draw> rows = DrawStore.Rows;
		if (rows.Count > 0)
		{
			// 用户要求：期次框只列已开出的期，默认最新开出的那一期；计算从它开始，结果里才显示下一期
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
			ClassIdx = _class.SelectedIndex < 0 ? 0 : _class.SelectedIndex,
			Dir = _dir.SelectedIndex <= 0 ? 6 : (_dir.SelectedIndex <= 6 ? _dir.SelectedIndex - 1 : _dir.SelectedIndex),
			ParamA = ParseInt(_paramA.Text, 0),
			ParamB = ParseInt(_paramB.Text, 0),
			ParamAText = (_split.IsChecked ? "分属性;" : "") + (_maCi.IsChecked ? "显码次;" : "") + (_force.IsChecked ? "强制号码;" : ""),
			ParamBText = "",
		};

		Stopwatch sw = Stopwatch.StartNew();
		string outp;
		// 告诉统计内核「这是窗口4 页面自己跑」：它才会写 Total/Bump，进度卡上的 N/M 才是真的；
		// 方案运算里跑同样的统计步骤时不置位，免得冲掉方案卡片的总数。
		XyProgress.StatsRun = true;
		_calcCard.Start("统计");
		try
		{
			_busy.IsVisible = true; _busy.IsRunning = true; _pbar.IsVisible = true; _pbar.Progress = 0.15;
			outp = await XyFuncRegistry.RunOffThreadAsync(func.Replace("(1)", "").Replace("(2)", ""), ctx);
			if (string.IsNullOrEmpty(outp)) outp = "该功能没有输出。";
			if (XyProgress.CancelRequested)
			{
				_calcCard.MarkInterrupted();
				outp = _calcCard.StatusText;   // 已中断：已算 N/M 组合（与卡片同一句话）
			}
			else
			{
				_calcCard.Finish("计算完成");
			}
		}
		catch (OperationCanceledException)
		{
			_calcCard.MarkInterrupted();
			outp = _calcCard.StatusText;
		}
		catch (Exception ex) { _calcCard.Finish("执行出错"); outp = "执行出错：" + ex.Message; }
		finally { XyProgress.StatsRun = false; }
		sw.Stop();
		_busy.IsRunning = false; _busy.IsVisible = false; _pbar.IsVisible = false;
		_hint.Text = func + " · 耗时 " + sw.ElapsedMilliseconds + " 毫秒";
		ResultPanel.Set(_out, ResultFormat.Tidy(outp));
		RefreshBasis();
	}

	/// <summary>结果头：基准 2026-343（最新开出）→ 算 344 期；开奖数据没补上就标红。</summary>
	private void RefreshBasis()
	{
		try
		{
			_basis.Text = DrawStore.BasisLine();
			_basis.TextColor = DrawStore.AutoStale ? Color.FromArgb("#E53935") : SubColor;
			_basis.IsVisible = _basis.Text.Length > 0;
		}
		catch
		{
		}
	}

	private async System.Threading.Tasks.Task ShowInputMenu()
	{
		string pick = await Pickers.Choose(this, "属性输入框", new string[] { "从 App 文件列表选文件", "导入（文件夹）", "粘贴", "清空" });
		if (pick == "清空") _input.Text = "";
		else if (pick == "从 App 文件列表选文件") await LibraryPicker.PickSystemAsync(this, _input, "从公式库导入（号码统计）");
		else if (pick == "导入（文件夹）") await LibraryPicker.PickFolderAsync(this, _input, "从公式库文件夹导入（号码统计）");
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
		await ResultPanel.ShowMenuAsync(this, Title, _out, _hint, "Stats");
	}

	private static int ParseInt(string s, int def)
	{
		int v;
		return int.TryParse((s ?? "").Trim(), out v) ? v : def;
	}
}
