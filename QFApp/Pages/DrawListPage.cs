using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 开奖数据 —— 版式照数据大师：
///   ← 开奖数据            +   ⟳
///   [类型 ▾]  [年数 ▾]
///   ✔ 数据完整 · 共 N 期 · 最新 日期
///   [类型] 第N期       日期
///   (彩球 ×7，最后一颗为特别号)  球下注 生肖/五行
/// </summary>
public class DrawListPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F5F6F8");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private static readonly HashSet<int> RedBalls = new HashSet<int> { 1, 2, 7, 8, 12, 13, 18, 19, 23, 24, 29, 30, 34, 35, 40, 45, 46 };
	private static readonly HashSet<int> BlueBalls = new HashSet<int> { 3, 4, 9, 10, 14, 15, 20, 25, 26, 31, 36, 37, 41, 42, 47, 48 };

	private readonly Picker _type = new Picker { Title = "类型", WidthRequest = 130 };
	private readonly Picker _year = new Picker { Title = "年数", WidthRequest = 110 };
	private readonly Label _status = new Label { FontSize = 12, TextColor = Color.FromArgb("#2E9E7B"), VerticalOptions = LayoutOptions.Center };
	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 10 };
	/// <summary>「⚠ 冲突(N)」按钮：N 是 XY\抓取冲突.json 里的条数。</summary>
	private readonly Button _conflictBtn = new Button
	{
		Text = "⚠ 冲突(0)", FontSize = 12, HeightRequest = 32,
		Padding = new Thickness(8, 0), CornerRadius = 8,
		BackgroundColor = Colors.White, TextColor = TitleColor
	};

	public DrawListPage()
	{
		Title = "开奖数据";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(12, 8, 12, 24) };

		// 顶部：返回 + 标题 + 新增/刷新
		Grid top = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		Button back = new Button { Text = "←", FontSize = 18, WidthRequest = 40, HeightRequest = 36, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		back.Clicked += delegate { _ = Navigation.PopAsync(); };
		top.Add(back, 0, 0);
		top.Add(new Label { Text = "开奖数据", FontSize = 17, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 1, 0);
		Button add = new Button { Text = "＋", FontSize = 18, WidthRequest = 40, HeightRequest = 36, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		add.Clicked += delegate { _ = DisplayAlert("新增期数", "联网刷新会拉到最新一期，可点 ⟳。", "好"); };
		top.Add(add, 2, 0);
		Button refresh = new Button { Text = "⟳", FontSize = 18, WidthRequest = 40, HeightRequest = 36, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		refresh.Clicked += delegate { _ = RefreshAsync(); };
		top.Add(refresh, 3, 0);
		root.Children.Add(top);

		// 抓取操作行：立即更新 / 补历史 / 冲突 / 日志（五项抓取能力的界面入口）
		HorizontalStackLayout acts = new HorizontalStackLayout { Spacing = 6 };
		Button actUpdate = SmallButton("⟳ 立即更新");
		actUpdate.Clicked += delegate { _ = ScrapeNowAsync(); };
		acts.Children.Add(actUpdate);
		Button actBackfill = SmallButton("📥 补历史…");
		actBackfill.Clicked += delegate { _ = BackfillAsync(); };
		acts.Children.Add(actBackfill);
		_conflictBtn.Clicked += delegate { _ = ShowConflictsAsync(); };
		acts.Children.Add(_conflictBtn);
		Button actLog = SmallButton("📄 日志");
		actLog.Clicked += delegate { _ = ShowLogAsync(); };
		acts.Children.Add(actLog);
		root.Children.Add(acts);

		// 类型 / 年数
		Grid filters = new Grid { ColumnSpacing = 8 };
		filters.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		filters.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		VerticalStackLayout t = new VerticalStackLayout { Spacing = 2 };
		t.Children.Add(new Label { Text = "类型", FontSize = 11, TextColor = SubColor });
		t.Children.Add(_type);
		filters.Add(t, 0, 0);
		VerticalStackLayout y = new VerticalStackLayout { Spacing = 2 };
		y.Children.Add(new Label { Text = "年数", FontSize = 11, TextColor = SubColor });
		y.Children.Add(_year);
		filters.Add(y, 1, 0);
		root.Children.Add(filters);

		// 状态条
		Border bar = new Border
		{
			BackgroundColor = Color.FromArgb("#EAF6F0"),
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 8 },
			Padding = new Thickness(10, 6)
		};
		HorizontalStackLayout barIn = new HorizontalStackLayout { Spacing = 6 };
		barIn.Children.Add(new Label { Text = "✔", FontSize = 13, TextColor = Color.FromArgb("#2E9E7B"), VerticalOptions = LayoutOptions.Center });
		barIn.Children.Add(_status);
		bar.Content = barIn;
		root.Children.Add(bar);

		root.Children.Add(_list);
		Content = new ScrollView { Content = root };

		foreach (DrawType dt in DrawRepo.Types) _type.Items.Add(dt.Name);
		_type.SelectedIndex = DrawRepo.Current;
		_type.SelectedIndexChanged += delegate
		{
			int i = _type.SelectedIndex;
			if (i < 0 || i == DrawRepo.Current) return;
			DrawRepo.Current = i;
			_ = ReloadAsync();
		};

		_year.SelectedIndexChanged += delegate { Render(); };
	}

	protected override async void OnAppearing()
	{
		long __uiT = QFApp.Services.UiPerf.Begin();
		base.OnAppearing();
		await ReloadAsync();
		RefreshConflictButton();
		// 开奖时间之后进这个页面 = 「回前台检查一次」：到点且本期没抓过就自动抓（失败静默）
		try
		{
			ScrapeRun run = await ScrapeScheduler.CheckAsync("开奖数据页");
			if (run != null && !run.Skipped)
			{
				await DrawStore.LoadAsync(true);
				FillYears();
				Render();
				RefreshConflictButton();
			}
		}
		catch
		{
		}
		QFApp.Services.UiPerf.End("开奖记录页", __uiT);
	}

	private async System.Threading.Tasks.Task ReloadAsync()
	{
		_status.Text = "读取中…";
		try
		{
			await DrawStore.LoadAsync(true);
		}
		catch
		{
			_status.Text = "读取失败";
			return;
		}
		FillYears();
		Render();
		RefreshStatusText();
	}

	private async System.Threading.Tasks.Task RefreshAsync()
	{
		_status.Text = "数据：正在联网更新…";
		_status.TextColor = SubColor;
		try { await DrawRepo.UpdateCurrentAsync(deep: true); } catch { }
		await DrawStore.LoadAsync(true);
		FillYears();
		Render();
	}

	// ---------------- 五项抓取能力的界面入口 ----------------

	private static Button SmallButton(string text)
	{
		return new Button
		{
			Text = text,
			FontSize = 12,
			HeightRequest = 32,
			Padding = new Thickness(8, 0),
			CornerRadius = 8,
			BackgroundColor = Colors.White,
			TextColor = TitleColor
		};
	}

	/// <summary>「⟳ 立即更新」：更新时间 + 当期多源交叉校验入库（失败只在状态条留一行，不弹窗）。</summary>
	private async System.Threading.Tasks.Task ScrapeNowAsync()
	{
		_status.Text = "抓取中：更新开奖数据 + 交叉校验…";
		_status.TextColor = SubColor;
		try
		{
			ScrapeRun run = await ScrapeScheduler.RunNowAsync("开奖数据页");
			_status.Text = run.Message;
			_status.TextColor = run.Ok ? Color.FromArgb("#2E9E7B") : Color.FromArgb("#C46A00");
		}
		catch (Exception ex)
		{
			// 抓取失败静默：不弹窗，只在状态条留一行
			_status.Text = "抓取失败：" + ex.Message;
			_status.TextColor = Color.FromArgb("#C46A00");
		}
		await DrawStore.LoadAsync(true);
		FillYears();
		Render();
		RefreshConflictButton();
	}

	/// <summary>「📥 补历史…」：输入起始/结束期号，跑完显示进度和报告。</summary>
	private async System.Threading.Tasks.Task BackfillAsync()
	{
		string a = await DisplayPromptAsync("补历史", "起始期号（如 340）", "开始", "取消", "340", 4, Keyboard.Numeric);
		if (string.IsNullOrWhiteSpace(a)) return;
		string b = await DisplayPromptAsync("补历史", "结束期号（如 345）", "开始", "取消", "345", 4, Keyboard.Numeric);
		if (string.IsNullOrWhiteSpace(b)) return;
		int from, to;
		if (!int.TryParse(a.Trim(), out from) || !int.TryParse(b.Trim(), out to))
		{
			await DisplayAlert("补历史", "期号要是数字，比如 340 / 345。", "好");
			return;
		}

		_status.Text = "补历史：准备…";
		_status.TextColor = SubColor;
		IProgress<string> p = new Progress<string>(delegate (string s) { _status.Text = s; });
		BackfillReport rep = null;
		try
		{
			rep = await ScrapeBackfill.RunAsync(from, to, delegate (string s) { p.Report(s); },
				System.Threading.CancellationToken.None);
		}
		catch (Exception ex)
		{
			_status.Text = "补历史失败：" + ex.Message;
			_status.TextColor = Color.FromArgb("#C46A00");
			return;
		}
		if (rep != null)
		{
			_status.Text = rep.Text().Split('\n')[0];
			_status.TextColor = rep.Ok ? Color.FromArgb("#2E9E7B") : Color.FromArgb("#C46A00");
			await DisplayAlert("补历史完成", rep.Text(), "好");
		}
		await DrawStore.LoadAsync(true);
		FillYears();
		Render();
		RefreshConflictButton();
	}

	/// <summary>「⚠ 冲突(N)」：列出 XY\抓取冲突.json 里的冲突。</summary>
	private async System.Threading.Tasks.Task ShowConflictsAsync()
	{
		string text;
		try { text = ScrapeCrossCheck.Describe(); }
		catch (Exception ex) { text = "读取冲突失败：" + ex.Message; }
		await DisplayAlert("抓取冲突", text.Length > 1500 ? text.Substring(0, 1500) + "…" : text, "好");
		RefreshConflictButton();
	}

	/// <summary>「📄 日志」：看 XY\抓取日志.txt 最近 50 行。</summary>
	private async System.Threading.Tasks.Task ShowLogAsync()
	{
		string text;
		try { text = ScrapeLog.TailText(50); }
		catch (Exception ex) { text = "读取日志失败：" + ex.Message; }
		await DisplayAlert("抓取日志", text.Length > 1500 ? text.Substring(0, 1500) + "…" : text, "好");
	}

	private void RefreshConflictButton()
	{
		// 读冲突计数放后台，回主线程只改按钮文字
		_ = System.Threading.Tasks.Task.Run(delegate
		{
			int n = 0;
			try { n = ScrapeCrossCheck.Count(); } catch { }
			Dispatcher.DispatchSafe("开奖记录页·冲突计数", delegate
			{
				try { _conflictBtn.Text = "⚠ 冲突(" + n + ")"; } catch { }
			});
		});
	}

	/// <summary>
	/// 顶部状态条：一行文字（不是弹窗）。
	///   成功 →「数据：第 344 期（今日 21:36 更新）」
	///   失败 →「数据：第 344 期（更新失败，使用本地）」
	/// </summary>
	private void RefreshStatusText()
	{
		try
		{
			string line = DrawUpdater.StatusLine(DrawRepo.LocalPath(DrawRepo.Cur));
			if (DrawStore.Rows.Count > 0)
				line += " · 共 " + DrawStore.Rows.Count + " 期";
			_status.Text = line;
			_status.TextColor = line.IndexOf("失败", StringComparison.Ordinal) >= 0
				? Color.FromArgb("#C46A00")
				: Color.FromArgb("#2E9E7B");
		}
		catch
		{
		}
	}

	private void FillYears()
	{
		int keep = _year.SelectedIndex;
		string keepText = keep >= 0 && keep < _year.Items.Count ? _year.Items[keep] : null;

		List<string> years = new List<string>();
		foreach (Draw d in DrawStore.Rows)
		{
			string yy = d.Date.Length >= 4 ? d.Date.Substring(0, 4) : "0000";
			if (!years.Contains(yy)) years.Add(yy);
		}
		years = years.OrderByDescending(x => x).ToList();

		_year.Items.Clear();
		foreach (string yy in years) _year.Items.Add(yy + " 年");
		if (years.Count > 0)
		{
			int idx = keepText == null ? 0 : _year.Items.IndexOf(keepText);
			_year.SelectedIndex = idx >= 0 ? idx : 0;
		}
	}

	private void Render()
	{
		_list.Children.Clear();
		List<Draw> rows = DrawStore.Rows;
		if (rows.Count == 0)
		{
			_status.Text = "还没有开奖数据";
			return;
		}

		// 顶部状态条只显示「数据：第 N 期（…更新）」这一行文字，不弹框
		RefreshStatusText();

		string yearFilter = null;
		if (_year.SelectedIndex >= 0 && _year.SelectedIndex < _year.Items.Count)
		{
			string s = _year.Items[_year.SelectedIndex] ?? "";
			yearFilter = s.Replace(" 年", "").Trim();
		}

		string typeName = DrawRepo.Types[DrawRepo.Current].Name;
		int shown = 0;
		for (int i = rows.Count - 1; i >= 0 && shown < 80; i--)
		{
			Draw d = rows[i];
			if (yearFilter != null && !d.Date.StartsWith(yearFilter)) continue;
			_list.Children.Add(DrawCard(d, typeName));
			shown++;
		}
	}

	private View DrawCard(Draw d, string typeName)
	{
		Border card = new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(12, 10)
		};
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 8 };

		Grid head = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		Border tag = new Border
		{
			BackgroundColor = Theme.Gold,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 4 },
			Padding = new Thickness(6, 2)
		};
		tag.Content = new Label { Text = typeName, FontSize = 10, TextColor = Colors.White };
		head.Add(tag, 0, 0);
		head.Add(new Label { Text = "第" + d.Period + "期", FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, Margin = new Thickness(8, 0, 0, 0), VerticalOptions = LayoutOptions.Center }, 1, 0);
		head.Add(new Label { Text = d.Date, FontSize = 12, TextColor = SubColor, VerticalOptions = LayoutOptions.Center }, 2, 0);
		v.Children.Add(head);

		HorizontalStackLayout balls = new HorizontalStackLayout { Spacing = 6 };
		int year = int.Parse(d.Date.Substring(0, 4));
		for (int i = 0; i < 7; i++)
		{
			if (i == 6) balls.Children.Add(new Label { Text = "+", FontSize = 15, TextColor = SubColor, VerticalOptions = LayoutOptions.Center, Margin = new Thickness(2, 0) });
			balls.Children.Add(BallCell(d.Balls[i], year, i == 6));
		}
		v.Children.Add(balls);

		card.Content = v;
		return card;
	}

	private View BallCell(int n, int year, bool special)
	{
		Color c = RedBalls.Contains(n) ? Color.FromArgb("#E04B4B")
			: BlueBalls.Contains(n) ? Color.FromArgb("#2F80ED")
			: Color.FromArgb("#2E9E7B");

		string[] sxs = MxyEngine.ShengXiaoNames(year); int sxIdx = MxyEngine.ShengXiaoOf(n); string sx = sxs.Length >= 12 ? sxs[sxIdx - 1] : "";
		int wxi = MxyEngine.WuXing(n, year); string wx = (wxi >= 0 && wxi < MxyEngine.WuXingNames.Length) ? MxyEngine.WuXingNames[wxi] : "";

		VerticalStackLayout v = new VerticalStackLayout { Spacing = 3 };
		Border b = new Border
		{
			BackgroundColor = c,
			StrokeThickness = special ? 2 : 0,
			Stroke = Colors.White,
			StrokeShape = new RoundRectangle { CornerRadius = 19 },
			WidthRequest = 38,
			HeightRequest = 38,
			HorizontalOptions = LayoutOptions.Center
		};
		b.Content = new Label
		{
			Text = n.ToString("00"),
			FontSize = 15,
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		v.Children.Add(b);
		v.Children.Add(new Label { Text = sx + "/" + wx, FontSize = 9, TextColor = SubColor, HorizontalOptions = LayoutOptions.Center });
		return v;
	}
}
