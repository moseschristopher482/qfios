using System;
using System.Collections.Generic;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 某个号码的历史：从首页点号码球进来，列出最近这些期里出现过的记录。
/// 每一期的 7 个球都按波色上色（和首页一致），当前号码加黄框高亮。
/// </summary>
public class BallHistoryPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F5F6F8");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly int _ball;
	private int _cap = 100;   // 每次最多列多少期（统一按 100 期）；点「显示完整历史」后放开

	// 顶部「列出全部期」开关的记忆：键名固定，默认开（第一次进页面就显示全部期）；
	// 只有键不存在时才用默认值，用户以前存过的 true/false 都照旧生效
	private const string ShowAllKey = "ballhist_show_all";
	private readonly Switch _allSwitch;
	private Action _rebuild;          // 重建列表（开关变化时用）
	private bool _restoringPrefs;     // 正在按记忆恢复开关，期间不写 Preferences

	public BallHistoryPage(int ball)
	{
		_ball = ball;
		Title = ball.ToString("00") + " 号历史";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(12, 8, 12, 20) };

		// 顶部：返回 + 标题 + 提示
		Grid head = new Grid { ColumnSpacing = 8 };
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		Button back = new Button
		{
			Text = "← 返回",
			FontSize = 13,
			HeightRequest = 32,
			Padding = new Thickness(10, 0),
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		back.Clicked += async delegate
		{
			try { await Navigation.PopAsync(); }
			catch
			{
				try { await Navigation.PopModalAsync(); } catch { }
			}
		};
		head.Add(back, 0, 0);
		head.Add(new Label
		{
			Text = "号码 " + ball.ToString("00") + " 的历史",
			FontSize = 16,
			FontAttributes = FontAttributes.Bold,
			TextColor = TitleColor,
			VerticalOptions = LayoutOptions.Center
		}, 1, 0);
		root.Children.Add(head);

		string typeName = "";
		try { typeName = DrawRepo.Cur != null ? DrawRepo.Cur.Name : ""; } catch { }
		Label hint = new Label { FontSize = 11, TextColor = SubColor };
		root.Children.Add(hint);

		HorizontalStackLayout swRow = new HorizontalStackLayout { Spacing = 6 };
		// 先读记忆再挂事件：构造时恢复 IsToggled 不会触发保存
		_allSwitch = new Switch { IsToggled = ReadShowAllPref(), VerticalOptions = LayoutOptions.Center };
		swRow.Children.Add(_allSwitch);
		swRow.Children.Add(new Label
		{
			Text = "列出全部期（没出过的也显示）",
			FontSize = 11,
			TextColor = TitleColor,
			VerticalOptions = LayoutOptions.Center
		});
		root.Children.Add(swRow);

		VerticalStackLayout list = new VerticalStackLayout { Spacing = 6 };
		root.Children.Add(list);

		// 列表底部：看完整历史（解除 100 期上限）
		Button more = new Button
		{
			Text = "📜 显示完整历史（全部期）",
			FontSize = 12,
			HeightRequest = 36,
			CornerRadius = 10,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		root.Children.Add(more);

		Action rebuild = null;
		rebuild = delegate
		{
			try
			{
				list.Children.Clear();
				// 不在这里同步等数据（会把 UI 卡住）：数据没载入就先显示一行提示，
				// 后台载完再重建一次列表。
				if (DrawStore.LoadedType != DrawRepo.Current)
				{
					list.Children.Add(new Label { Text = "正在载入开奖数据…", FontSize = 12, TextColor = Colors.Gray });
					_ = System.Threading.Tasks.Task.Run(async delegate
					{
						try { await DrawStore.LoadAsync(true); } catch { }
						try { Dispatcher.DispatchSafe("BallHistoryPage", delegate { rebuild(); }); } catch { }
					});
					return;
				}
				List<Draw> rows = DrawStore.Rows;
				bool showAll = _allSwitch.IsToggled;
				int cap = _cap == int.MaxValue ? rows.Count : _cap;   // 默认 100 期，点「显示完整历史」后不设限
				int shown = 0;
				int scanned = 0;
				bool specialOnly = false;
				// 从最新往旧列：只看出现过的最多 100 次；全列模式则最多 100 期
				for (int i = rows.Count - 1; i >= 0; i--)
				{
					Draw d = rows[i];
					int pos = Array.IndexOf(d.Balls, ball);
					bool has = pos >= 0;
					if (has && pos == 6) specialOnly = true;
					if (!has && !showAll) continue;
					if (showAll) { if (scanned >= cap) break; scanned++; }
					else if (shown >= cap) break;
					list.Children.Add(BuildRow(d, d.Balls, has ? pos : -1, ball, typeName, has));
					if (has) shown++;
				}
				if (shown == 0 && !showAll)
					list.Children.Add(new Label { Text = "最近 " + cap + " 期里没出过这个号码。", FontSize = 12, TextColor = SubColor });
				hint.Text = typeName + " · 最近 " + (showAll ? scanned : cap) + " 期里出过 " + shown + " 次"
					+ (specialOnly ? "（含特码）" : "") + " · 黄框 = 这个号码";
			}
			catch (Exception ex)
			{
				list.Children.Add(new Label { Text = "读取失败：" + ex.Message, FontSize = 12, TextColor = SubColor });
			}
		};
		_rebuild = rebuild;
		// 构造时已按记忆设过 IsToggled，这里才挂事件；
		// 用户拨动 -> 立即写 Preferences，再重建列表
		_allSwitch.Toggled += OnShowAllToggled;
		more.Clicked += delegate
		{
			_cap = int.MaxValue;
			more.Text = "已显示全部历史";
			more.IsEnabled = false;
			rebuild();
		};
		rebuild();

		Content = new ScrollView { Content = root };
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		// 回到页面时再校准一次记忆值；恢复期间不写 Preferences（见 OnShowAllToggled 的标志位）
		RestoreShowAllPref();
	}

	private static bool ReadShowAllPref()
	{
		// 默认 true：从没设置过的用户进来就是「列出全部期」；
		// 老版本存过 false 的仍然是 false（Get 只在键不存在时才返回默认值）
		try { return Microsoft.Maui.Storage.Preferences.Get(ShowAllKey, true); }
		catch { return true; }
	}

	private void RestoreShowAllPref()
	{
		bool saved = ReadShowAllPref();
		if (_allSwitch == null || _allSwitch.IsToggled == saved) return;
		_restoringPrefs = true;
		try { _allSwitch.IsToggled = saved; }
		finally { _restoringPrefs = false; }
		if (_rebuild != null) _rebuild();
	}

	private void OnShowAllToggled(object sender, ToggledEventArgs e)
	{
		if (_restoringPrefs) return;   // 恢复记忆时赋值也会触发 Toggled，不能当作用户操作再存一次
		try { Microsoft.Maui.Storage.Preferences.Set(ShowAllKey, e.Value); } catch { }
		if (_rebuild != null) _rebuild();
	}

	private View BuildRow(Draw d, int[] balls, int pos, int ball, string typeName, bool has)
	{
		Border card = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10, 8)
		};
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 6 };

		// 头：彩种标签 + 第N期 + 日期（照开奖数据页）
		Grid head = new Grid { ColumnSpacing = 8 };
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Border tag = new Border
		{
			BackgroundColor = Theme.Gold,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 4 },
			Padding = new Thickness(6, 2)
		};
		tag.Content = new Label { Text = typeName, FontSize = 10, TextColor = Colors.White };
		head.Add(tag, 0, 0);
		head.Add(new Label
		{
			Text = "第" + DrawText.Period(d) + "期" + (pos == 6 ? "（特码）" : (has ? "" : "（未出）")),
			FontSize = 15,
			FontAttributes = FontAttributes.Bold,
			TextColor = TitleColor,
			Margin = new Thickness(4, 0, 0, 0),
			VerticalOptions = LayoutOptions.Center
		}, 1, 0);
		head.Add(new Label { Text = d.Date ?? "", FontSize = 12, TextColor = SubColor, VerticalOptions = LayoutOptions.Center }, 2, 0);
		v.Children.Add(head);

		// 7 个球：和首页/开奖数据页一致（球下注 生肖/五行），当前号码加黄圈
		HorizontalStackLayout line = new HorizontalStackLayout { Spacing = 6 };
		int count = d.BallCount > 0 ? d.BallCount : 7;
		int year = ParseYear(d.Date);
		for (int k = 0; k < count && k < balls.Length; k++)
		{
			if (count == 7 && k == 6)
				line.Children.Add(new Label { Text = "+", FontSize = 15, TextColor = SubColor, VerticalOptions = LayoutOptions.Center, Margin = new Thickness(2, 0) });
			line.Children.Add(BallCell(balls[k], year, k == 6, balls[k] == ball && k == pos));
		}
		v.Children.Add(line);
		card.Content = v;
		return card;
	}

	private static int ParseYear(string date)
	{
		int y;
		if (!string.IsNullOrEmpty(date) && date.Length >= 4 && int.TryParse(date.Substring(0, 4), out y)) return y;
		return DateTime.Now.Year;
	}

	private static View BallCell(int n, int year, bool special, bool highlight)
	{
		Color c;
		switch (MxyEngine.Wave(n))
		{
			case 0: c = Color.FromArgb("#E04B4B"); break;
			case 1: c = Color.FromArgb("#2F80ED"); break;
			default: c = Color.FromArgb("#2E9E7B"); break;
		}
		string[] sxs = MxyEngine.ShengXiaoNames(year);
		int sxIdx = MxyEngine.ShengXiaoOf(n);
		string sx = sxs.Length >= 12 && sxIdx >= 1 ? sxs[sxIdx - 1] : "";
		int wxi = MxyEngine.WuXing(n, year);
		string wx = (wxi >= 0 && wxi < MxyEngine.WuXingNames.Length) ? MxyEngine.WuXingNames[wxi] : "";

		VerticalStackLayout v = new VerticalStackLayout { Spacing = 3 };
		Border b = new Border
		{
			BackgroundColor = c,
			StrokeThickness = highlight ? 3 : (special ? 2 : 0),
			Stroke = highlight ? Color.FromArgb("#FFD60A") : Colors.White,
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
