using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 窗口9 · 方案脚本 —— 与其余窗口同一套版式：
///   脚本输入框（行数 / ⛶ / ⋮）
///   功能选择 ▾ | 执行 | 清除 | 保存
///   结果输出框（⛶ / ⋮）
/// 脚本按行执行：支持 打印/print、-- 注释、调用已注册功能名（如「方案计算」）。
/// </summary>
public class LuaPage : ContentPage
{
	private VerticalStackLayout _root;
	private Border _outBox;
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private const string Sample = "-- 数据大师 方案脚本\n-- 每行一条：打印(...) 或直接写已注册的功能名\n打印(\"开始\")\n方案计算\n";

	private readonly Editor _script = new Editor
	{
		Text = Sample,
		HeightRequest = 220,
		FontSize = 12,
		FontFamily = "Menlo",
		BackgroundColor = Colors.White
	};
	private readonly Label _lines = new Label { Text = "0行", FontSize = 11, TextColor = SubColor, VerticalOptions = LayoutOptions.Center };
	private readonly Picker _func = new Picker { Title = "功能选择", WidthRequest = 150 };
	private readonly Label _out = new Label { FontSize = 12, TextColor = TitleColor, FontFamily = "Menlo", LineHeight = 1.35, LineBreakMode = LineBreakMode.WordWrap };
	private readonly ActivityIndicator _busy = new ActivityIndicator { IsRunning = false, IsVisible = false, Color = Color.FromArgb("#2F6BFF") };
	private readonly ProgressBar _pbar = new ProgressBar { Progress = 0, IsVisible = false, HeightRequest = 4 };
	private readonly Label _hint = new Label { FontSize = 11, TextColor = SubColor };
	private Grid _headRow;
	// 界面记忆（窗口9）：控件 ↔ ui.window9.*（见 Services/UiState.cs、Services/UiBinder.cs）
	private readonly UiBinder _ui;

	public LuaPage()
	{
		Title = "方案脚本 窗口9";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(12, 8, 12, 24) };

		// 功能注解 · 官方说明（窗口9 = assets/help/window9.txt）：默认 3 行，可展开
		View luaHelp = HelpCard.Build(9);
		if (luaHelp != null) root.Children.Add(luaHelp);

		// 脚本输入框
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
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		inHead.Add(new Label { Text = "📜 脚本输入框", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		inHead.Add(_lines, 1, 0);
		Button inEx = new Button { ImageSource = Microsoft.Maui.Controls.ImageSource.FromFile("expand.png"), WidthRequest = 34, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent };
		inEx.Clicked += delegate { _script.HeightRequest = _script.HeightRequest > 300 ? 220 : 460; };
		inHead.Add(inEx, 2, 0);
		Button inMore = new Button { Text = "⋮", FontSize = 18, WidthRequest = 32, HeightRequest = 30, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		inMore.Clicked += delegate { _ = ShowInputMenu(); };
		inHead.Add(inMore, 3, 0);
		inIn.Children.Add(inHead);
		inIn.Children.Add(_script);
		inBox.Content = inIn;
		root.Children.Add(inBox);

		// 功能选择 + 执行/清除/保存
		Grid r = new Grid { ColumnSpacing = 6 };
		r.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		r.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		r.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		VerticalStackLayout fv = new VerticalStackLayout { Spacing = 2 };
		fv.Children.Add(new Label { Text = "功能选择", FontSize = 11, TextColor = SubColor });
		fv.Children.Add(_func);
		r.Add(fv, 0, 0);
		r.Add(Btn("执行", true, delegate { _ = ExecuteAsync(); }), 1, 0);
		PageStop.Attach(this, r);
		r.Add(Btn("清除", false, delegate { _script.Text = ""; _out.Text = ""; _hint.Text = ""; }), 2, 0);
		r.Add(Btn("保存", false, delegate { _ = SaveAsync(); }), 3, 0);
		root.Children.Add(r);
		_headRow = r;

		// 结果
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
		oh.Add(new Label { Text = "📜 脚本结果", FontSize = 12, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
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
		Content = WindowNav.Pin(this, 8, new ScrollView { Content = root });

		_func.Items.Add("执行脚本");
		_func.Items.Add("仅检查语法");
		_func.Items.Add("插入示例");
		_func.SelectedIndex = 0;

		_script.TextChanged += delegate { UpdateLines(); };
		UpdateLines();

		// 界面记忆（窗口9）：脚本正文 + 功能选择都记（下次打开还是上次写的那份脚本）
		_ui = new UiBinder(9)
			.EditorBox(_script, "script")
			.Picker(_func, "func");
		_ui.Load();
	}

	/// <summary>离开页面：把当前控件值全写一遍并立刻落盘。</summary>
	protected override void OnDisappearing()
	{
		try { _ui.SaveNow(); } catch { }
		base.OnDisappearing();
	}

	private void UpdateLines()
	{
		_lines.Text = ((_script.Text ?? "").Replace("\r", "").Split('\n').Length) + "行";
	}

	private View BuildSwitcher(int cur)
	{
		Picker win = new Picker { Title = "切换窗口", FontSize = 13 };
		string[] modes = { "query", "verify", "batch", "stats", "synth", "group", "fangan", "random", "lua" };
		string[] names =
		{
			"公式查询 窗口1", "公式验证 窗口2", "批量计算 窗口3", "号码统计 窗口4",
			"结果综合 窗口5", "分组功能 窗口6", "方案设计 窗口7", "随机公式 窗口8", "方案脚本 窗口9"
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
			if (i == 7) { _ = Navigation.PushAsync(new RandomPage()); return; }
			_ = Navigation.PushAsync(new WorkbenchPage(modes[i]));
		};
		return win;
	}

	private static Button Btn(string text, bool primary, EventHandler handler)
	{
		Button b = new Button
		{
			Text = text,
			FontSize = 12,
			CornerRadius = 10,
			HeightRequest = 38,
			WidthRequest = 80,
			VerticalOptions = LayoutOptions.End,
			BackgroundColor = primary ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#EEF2F6"),
			TextColor = primary ? Colors.White : TitleColor
		};
		b.Clicked += handler;
		return b;
	}

	private async System.Threading.Tasks.Task ExecuteAsync()
	{
		string mode = _func.SelectedIndex >= 0 ? _func.Items[_func.SelectedIndex] : "执行脚本";
		if (mode == "插入示例")
		{
			_script.Text = Sample;
			return;
		}

		string[] lines = (_script.Text ?? "").Replace("\r", "").Split('\n');
		StringBuilder sb = new StringBuilder();
		int run = 0, skip = 0, fail = 0;

		if (DrawStore.Rows.Count == 0 || DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(false);
		int total = DrawStore.Rows.Count;
		List<XyVerify.Row> rows = new List<XyVerify.Row>(total);
		foreach (Draw d in DrawStore.Rows)
		{
			// 年/月/日都从开奖日期取：只填年份的话，带「开奖月/开奖日」项的公式会按 1/1 算
			rows.Add(XyVerify.FromDraw(d));
		}

		for (int i = 0; i < lines.Length; i++)
		{
			string line = lines[i].Trim();
			if (line.Length == 0 || line.StartsWith("--")) continue;

			// 打印(...)
			string inner = Between(line, "打印(", ")");
			if (inner == null) inner = Between(line, "print(", ")");
			if (inner != null)
			{
				if (inner.StartsWith("\"") && inner.EndsWith("\"") && inner.Length >= 2) inner = inner.Substring(1, inner.Length - 2);
				sb.Append(inner).Append('\n');
				run++;
				continue;
			}

			// 直接写功能名
			if (XyFuncRegistry.Has(line))
			{
				if (mode == "仅检查语法") { run++; continue; }
				XyFuncContext ctx = new XyFuncContext
				{
					Rows = rows,
					EndIndex = Math.Max(0, total - 1),
					Terms = 10,
					Dir = 6,
					ParamAText = "",
				};
				try
				{
			_busy.IsVisible = true; _busy.IsRunning = true; _pbar.IsVisible = true; _pbar.Progress = 0.15;
					string outp = await XyFuncRegistry.RunOffThreadAsync(line, ctx);
					sb.Append("[").Append(line).Append("]\n").Append(outp ?? "").Append('\n');
					run++;
				}
				catch (Exception ex)
				{
					sb.Append("[").Append(line).Append("] 出错：").Append(ex.Message).Append('\n');
					fail++;
				}
				continue;
			}

			sb.Append("第 ").Append(i + 1).Append(" 行无法识别：").Append(line).Append('\n');
			skip++;
		}

		_hint.Text = "执行 " + run + " 条，跳过 " + skip + " 条，出错 " + fail + " 条";
		ResultPanel.Set(_out, sb.Length == 0 ? "脚本没有产生输出。" : sb.ToString());
	}

	private static string Between(string s, string a, string b)
	{
		int i = s.IndexOf(a, StringComparison.Ordinal);
		if (i < 0) return null;
		int j = s.IndexOf(b, i + a.Length, StringComparison.Ordinal);
		if (j < 0) return null;
		return s.Substring(i + a.Length, j - i - a.Length).Trim();
	}

	private async System.Threading.Tasks.Task SaveAsync()
	{
		try
		{
			XyDirs.Ensure();
			string path = System.IO.Path.Combine(XyDirs.Root, "脚本_" + DateTime.Now.ToString("MMdd_HHmmss") + ".lua");
			await File.WriteAllTextAsync(path, _script.Text ?? "");
			await DisplayAlert("已保存", path, "好");
		}
		catch (Exception ex)
		{
			await DisplayAlert("保存失败", ex.Message, "好");
		}
	}

	private async System.Threading.Tasks.Task ShowInputMenu()
	{
		string pick = await Pickers.Choose(this, "脚本输入框", new string[] { "清空", "插入示例" });
		if (pick == "清空") _script.Text = "";
		else if (pick == "插入示例") _script.Text = Sample;
	}

	private async System.Threading.Tasks.Task ShowResultMenu()
	{
		await ResultPanel.ShowMenuAsync(this, Title, _out, _hint, "Lua");
	}
}
