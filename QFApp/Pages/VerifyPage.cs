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
/// 窗口2 · 公式验证 —— 版式照数据大师：
///   公式输入框（右上角 行数 / ⛶ / ⋮）
///   Σ 共 N 条公式        数据大时可暂停/中断
///   验证期数 ▾ | 期数 | 方向 ▾ | 左界 | 右界
///   参数A | 参数B | 功能选择 ▾ | [执行]
///   验证结果（⛶ / ⋮）→ 共验证 N 条公式，耗时 X 毫秒 + 每条公式的逐期明细
/// </summary>
public class VerifyPage : ContentPage
{
	private VerticalStackLayout _root;
	private Border _outBox;
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly Editor _input = new Editor
	{
		Placeholder = "[L肖位类]平五码+…  每行一条公式",
		HeightRequest = 130,
		FontSize = 13,
		BackgroundColor = Colors.White
	};
	private readonly Label _count = new Label { Text = "Σ 共 0 条公式", FontSize = 12, TextColor = TitleColor };
	private readonly Label _lines = new Label { Text = "0行", FontSize = 11, TextColor = SubColor, VerticalOptions = LayoutOptions.Center };
	private readonly Picker _period = new Picker { Title = "验证期数", WidthRequest = 120 };
	private readonly Entry _terms = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly Picker _dir = new Picker { Title = "方向", WidthRequest = 100 };
	private readonly Entry _left = new Entry { Text = "0", Keyboard = Keyboard.Numeric, WidthRequest = 50 };
	private readonly Entry _right = new Entry { Text = "0", Keyboard = Keyboard.Numeric, WidthRequest = 50 };
	private readonly Entry _paramA = new Entry { Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly Entry _paramB = new Entry { Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly Picker _func = new Picker { Title = "功能选择", WidthRequest = 130 };
	private readonly Label _out = new Label { FontSize = 12, TextColor = TitleColor, FontFamily = "Menlo", LineHeight = 1.35, LineBreakMode = LineBreakMode.WordWrap };
	private readonly ActivityIndicator _busy = new ActivityIndicator { IsRunning = false, IsVisible = false, Color = Color.FromArgb("#2F6BFF") };
	private readonly ProgressBar _pbar = new ProgressBar { Progress = 0, IsVisible = false, HeightRequest = 4 };
	private readonly Label _hint = new Label { FontSize = 11, TextColor = SubColor };
	private Grid _resultBox;
	private Border _formBox;
	// 界面记忆（窗口2）：控件 ↔ ui.window2.*（见 Services/UiState.cs、Services/UiBinder.cs）
	private readonly UiBinder _ui;

	public VerifyPage()
	{
		Title = "公式验证 窗口2";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(12, 8, 12, 24) };

		// 顶部窗口切换（点开列表，当前窗口打勾）
		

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
		lib.Clicked += delegate { _ = LibraryPicker.PickSystemAsync(this, _input, "导入公式库（公式验证）"); };
		inHead.Add(lib, 2, 0);
		Button inEx = new Button { ImageSource = Microsoft.Maui.Controls.ImageSource.FromFile("expand.png"), WidthRequest = 34, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent };
		inEx.Clicked += delegate { _input.HeightRequest = _input.HeightRequest > 200 ? 130 : 320; };
		inHead.Add(inEx, 3, 0);
		Button more = new Button { Text = "⋮", FontSize = 18, WidthRequest = 32, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		more.Clicked += delegate { _ = ShowMenu(); };
		inHead.Add(more, 4, 0);
		inIn.Children.Add(inHead);
		inIn.Children.Add(_input);
		inBox.Content = inIn;
		_formBox = inBox;
		root.Children.Add(inBox);

		// 条数
		Grid cntRow = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		cntRow.Add(_count, 0, 0);
		root.Children.Add(cntRow);

		// 验证期数 / 期数 / 方向 / 左右界
		Grid r1 = new Grid { ColumnSpacing = 6 };
		for (int i = 0; i < 5; i++) r1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r1.Add(F("期次(目标期)", _period), 0, 0);
		r1.Add(F("期数", _terms), 1, 0);
		r1.Add(F("方向", _dir), 2, 0);
		r1.Add(F("左界", _left), 3, 0);
		r1.Add(F("右界", _right), 4, 0);
		root.Children.Add(r1);

		// 参数A / 参数B / 功能选择 / 执行
		Grid r2 = new Grid { ColumnSpacing = 6 };
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r2.Add(F("参数A", _paramA), 0, 0);
		r2.Add(F("参数B", _paramB), 1, 0);
		r2.Add(F("功能选择", _func), 2, 0);
		Button run = new Button
		{
			Text = "执行",
			BackgroundColor = Color.FromArgb("#2F6BFF"),
			TextColor = Colors.White,
			CornerRadius = 10,
			WidthRequest = 84,
			HeightRequest = 40,
			VerticalOptions = LayoutOptions.End
		};
		run.Clicked += delegate { _ = ExecuteAsync(); };
		r2.Add(run, 3, 0);
		root.Children.Add(r2);

		// 验证结果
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
		outHead.Add(new Label { Text = "✅ 验证结果", FontSize = 12, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		Button ex = new Button { ImageSource = Microsoft.Maui.Controls.ImageSource.FromFile("expand.png"), WidthRequest = 34, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent };
		ex.Clicked += delegate { ResultPanel.ToggleFullscreen(_root, _outBox); };
		outHead.Add(ex, 1, 0);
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
		Content = WindowNav.Pin(this, 1, new ScrollView { Content = root });

		// 初始化
		_func.Items.Add("验证");
		_func.Items.Add("球模验证");
		_func.Items.Add("定位验证");
		_func.Items.Add("批量验证");
		_func.Items.Add("球模批量验证");
		_func.Items.Add("定位批量验证");
		_func.Items.Add("公式挑选(1)");
		_func.Items.Add("公式变异(2)");
		_func.SelectedIndex = 3;   // 默认批量验证（原版这次就是批量验证）

		_dir.Items.Add("特别号");
		_dir.Items.Add("平码一");
		_dir.Items.Add("平码二");
		_dir.Items.Add("平码三");
		_dir.Items.Add("平码四");
		_dir.Items.Add("平码五");
		_dir.Items.Add("平码六");
		// 原版计算方向共 9 项：特别号(6)、平码一~六(0~5)、纯平码(7)、平特码(8)
		_dir.Items.Add("纯平码");
		_dir.Items.Add("平特码");
		_dir.SelectedIndex = 0;

		_input.TextChanged += delegate { UpdateCount(); };

		// 界面记忆（窗口2）：所有选项都在上面加完了，这里一次回填 + 挂「一改就记」
		_ui = new UiBinder(2)
			.Period(_period, "period")          // 期次(目标期)：存标签
			.EntryBox(_terms, "terms")          // 期数
			.Picker(_dir, "dir")                // 方向
			.EntryBox(_left, "left")            // 左界
			.EntryBox(_right, "right")          // 右界
			.EntryBox(_paramA, "paramA")        // 参数A
			.EntryBox(_paramB, "paramB")        // 参数B
			.Picker(_func, "func");             // 功能选择
		_ui.Load();
	}

	private static View F(string label, View control)
	{
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 2 };
		v.Children.Add(new Label { Text = label, FontSize = 11, TextColor = SubColor });
		v.Children.Add(control);
		return v;
	}

	private int CurDir
	{
		get
		{
			int i = _dir.SelectedIndex;
			return i <= 0 ? 6 : (i <= 6 ? i - 1 : i);
		}
	}

	private void UpdateCount()
	{
		int n = 0;
		foreach (string raw in (_input.Text ?? "").Replace("\r", "").Split('\n'))
		{
			string s = raw.Trim();
			if (s.Length == 0 || s.StartsWith("#")) continue;
			if (s.IndexOf("类]", StringComparison.Ordinal) >= 0 || s.IndexOf('+') >= 0) n++;
		}
		_count.Text = "Σ 共 " + n + " 条公式";
		_lines.Text = ((_input.Text ?? "").Replace("\r", "").Split('\n').Length) + "行";
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (DrawStore.Rows.Count == 0 || DrawStore.LoadedType != DrawRepo.Current)
		{
			await DrawStore.LoadAsync(true);
		}
		// 窗口1「公式添入验证窗口」（源码 IDD_XY_DIALOG1 COMBO5 分支）→ 追加到公式输入框
		List<string> inbox = FormulaInbox.Consume(2);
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
		FillPeriods();
		UpdateCount();
	}

	private void FillPeriods()
	{
		_period.Items.Clear();
		List<Draw> rows = DrawStore.Rows;
		if (rows.Count == 0) return;
		int from = Math.Max(0, rows.Count - 60);
		for (int i = from; i < rows.Count; i++)
		{
			_period.Items.Add(DrawText.YearPeriod(rows[i]));
		}
		// 末尾加「下一期」并默认选中（= 最新已开奖 + 1，和电脑版一致）
		_period.SelectedIndex = _period.Items.Count - 1;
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
		if (DrawStore.Rows.Count == 0)
		{
			await DisplayAlert("提示", "开奖记录还没载入。", "好");
			return;
		}
		string text = _input.Text ?? "";
		int bad;
		List<FormulaParser.Formula> list = FormulaParser.Parse(text, out bad);
		if (list.Count == 0)
		{
			// 常见误用：把「查询结果」整段贴进来了。那段是统计结果，不是公式。
			if (text.IndexOf("查询结果如下", StringComparison.Ordinal) >= 0
				|| text.IndexOf("共找到符合条件的公式", StringComparison.Ordinal) >= 0
				|| text.IndexOf('〖') >= 0 || text.IndexOf('★') >= 0)
			{
				await DisplayAlert("这是查询结果，不是公式",
					"你贴进来的是「查询/统计结果」——里面只有出码次数，没有公式行。\n\n"
					+ "验证需要一行一条公式，例如：\n[L肖位类]特码波+平六波+平五波+00\n\n"
					+ "如果要从查询结果里拿公式：在窗口1把「公式显示和保存」选成「公式在结果框显示」，"
					+ "查询结果最后「此次查询到的公式有：」下面就是公式行，复制那一段再贴进来。", "好");
				return;
			}
			await DisplayAlert("提示", "公式输入框里还没有公式。", "好");
			return;
		}

		int total = DrawStore.Rows.Count;
		int baseFrom = Math.Max(0, total - 60);
		int end = _period.SelectedIndex >= 0 ? Math.Min(total - 1, baseFrom + _period.SelectedIndex) : total - 1;
		int terms = ParseInt(_terms.Text, 10);
		if (terms < 1) terms = 1;

		List<XyVerify.Row> rows = new List<XyVerify.Row>(total);
		foreach (Draw d in DrawStore.Rows)
		{
			// 年/月/日都从开奖日期取：只填年份的话，带「开奖月/开奖日」项的公式会按 1/1 算
			rows.Add(XyVerify.FromDraw(d));
		}

		Stopwatch sw = Stopwatch.StartNew();
		StringBuilder sb = new StringBuilder();
		int dir = CurDir;
		HashSet<int> dirs = new HashSet<int> { dir };
		int left = ParseInt(_left.Text, 0);
		int right = ParseInt(_right.Text, 0);
		string func = _func.SelectedIndex >= 0 ? (_func.Items[_func.SelectedIndex] ?? "验证") : "验证";

		XyVerify.Mode mode = XyVerify.Mode.Xiaoyao;
		if (func == "球模验证" || func == "球模批量验证") mode = XyVerify.Mode.Qiumo;
		else if (func == "定位验证" || func == "定位批量验证") mode = XyVerify.Mode.Dingwei;

		try
		{
			if (func == "公式挑选(1)" || func == "公式变异(2)")
			{
				XyFuncContext ctx0 = new XyFuncContext
				{
					Input = text,
					Rows = rows,
					EndIndex = end,
					Terms = terms,
					Dir = dir,
					ParamA = ParseInt(_paramA.Text, 0),
					ParamB = ParseInt(_paramB.Text, 0),
					ParamAText = _paramA.Text ?? "",
					ParamBText = _paramB.Text ?? "",
					Left = left,
					Right = right,
				};
			_busy.IsVisible = true; _busy.IsRunning = true; _pbar.IsVisible = true; _pbar.Progress = 0.15;
				sb.Append(await XyFuncRegistry.RunOffThreadAsync(func.Replace("(1)", "").Replace("(2)", ""), ctx0) ?? "");
			}
			else
			{
				foreach (FormulaParser.Formula f in list)
				{
					sb.Append(XyVerify.Run(f, rows, end, terms, dirs, mode, left, right).Text);
					sb.Append('\n');
				}
			}
		}
		catch (Exception ex)
		{
			sb.Append("执行出错：").Append(ex.Message);
		}
		sw.Stop();

		_busy.IsRunning = false; _busy.IsVisible = false; _pbar.IsVisible = false;
		_hint.Text = "共验证 " + list.Count + " 条公式，耗时 " + sw.ElapsedMilliseconds + " 毫秒";
		ResultPanel.Set(_out, sb.ToString());
	}

	private async System.Threading.Tasks.Task ShowResultMenu()
	{
		await ResultPanel.ShowMenuAsync(this, Title, _out, _hint, "Verify");
	}

	private async System.Threading.Tasks.Task ShowMenu()
	{
		string pick = await Pickers.Choose(this, "输入框", new string[] { "从 App 文件列表选文件", "导入（文件夹）", "从公式库选文件", "用 Filza 打开公式库", "粘贴", "清空" });
		if (pick == "清空") _input.Text = "";
		else if (pick == "从 App 文件列表选文件") await LibraryPicker.PickSystemAsync(this, _input, "从公式库导入（公式验证）");
		else if (pick == "导入（文件夹）") await LibraryPicker.PickFolderAsync(this, _input, "从公式库文件夹导入（公式验证）");
		else if (pick == "从公式库选文件") await LibraryPicker.PickFileAsync(this, _input, "从文件 App / Filza 导入（公式验证）");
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

	private static int ParseInt(string s, int def)
	{
		int v;
		return int.TryParse((s ?? "").Trim(), out v) ? v : def;
	}
}
