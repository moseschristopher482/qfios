using System;
using System.Collections.Generic;
using Microsoft.Maui;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Layouts;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

public class HomePage : ContentPage
{
	private readonly VerticalStackLayout _drawSlots = new VerticalStackLayout { Spacing = 0 };
	private Button _switchBtn;
	private Button _bingoQuick;
	private Button _mo5Quick;
	private Button _cc6Quick;
	private readonly System.Collections.Generic.List<Button> _typeBtns = new System.Collections.Generic.List<Button>();
	private IDispatcherTimer _autoTimer;
	/// <summary>「数据：第 344 期（今日 21:36 更新）」——一行文字，不是弹窗。</summary>
	private readonly Label _drawStatus = new Label
	{
		Text = "",
		FontSize = 11,
		TextColor = Color.FromArgb("#CFE7DE")
	};
	private readonly Label _drawTitle = new Label
	{
		Text = "正在加载开奖数据…",
		FontSize = Theme.FontSub,
		TextColor = Theme.SubText
	};

	public HomePage()
	{
		Title = Theme.AppTitle;
		BackgroundColor = Theme.PageBackground;

		// 首屏构建失败也要能看到原因，不能白屏
		try
		{
			// 下拉刷新开奖记录（顶部转菊花）
			RefreshView rv = new RefreshView();
			rv.Content = new ScrollView { Content = BuildRoot() };
			rv.RefreshColor = Color.FromArgb("#2F6BFF");
			rv.Command = new Command((Action)(async delegate
			{
				try
				{
					await RefreshNowAsync(true);
				}
				catch (Exception ex)
				{
					try { _drawStatus.Text = "刷新失败：" + ex.Message; } catch { }
				}
				finally { rv.IsRefreshing = false; }
			}));
			Content = rv;
		}
		catch (Exception ex)
		{
			try { QFApp.Services.UiPerf.Crash("主页·构建", ex); } catch { }
			Content = new ScrollView
			{
				Content = new Label
				{
					Text = "加载失败：" + ex.GetType().Name + " " + ex.Message + "\n\n" + (ex.StackTrace ?? ""),
					FontSize = 12,
					TextColor = Color.FromArgb("#E53935"),
					Margin = new Thickness(16)
				}
			};
		}
		_ = RefreshDrawsAsync();
		_ = XyDirs.EnsureAsync();   // 首次运行把包内 .fan 方案导入 XY\方案组
	}

	/// <summary>回到首页：启动自动刷新（原来只有“切换彩种”才启动，重启 App 后 5 分彩不会自动更新）。</summary>
	protected override async void OnAppearing()
	{
		base.OnAppearing();
		try { RestartAutoRefresh(); } catch { }
		try
		{
			if (DrawRepo.Cur != null && (DrawRepo.Cur.AutoRefreshSeconds > 0 || DrawRepo.AutoRefreshDue(DrawRepo.Cur)))
			{
				bool ch = await DrawRepo.UpdateCurrentAsync(deep: true);
				if (ch)
				{
					await DrawStore.LoadAsync(true);
					FillDraws();
				}
				RefreshStatusText();
			}
		}
		catch { }
	}

	protected override void OnDisappearing()
	{
		try { if (_autoTimer != null) { _autoTimer.Stop(); _autoTimer = null; } } catch { }
		base.OnDisappearing();
	}


	// ---------- 顶部：品牌 ----------
	private View Header()
	{
		Grid g = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = 56 },
				new ColumnDefinition { Width = GridLength.Star }
			},
			Padding = new Thickness(Theme.PagePadding, 6, Theme.PagePadding, 14)
		};

		Border logoBox = new Border
		{
			BackgroundColor = Theme.CardBackground,
			Stroke = Theme.PrimaryLine,
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 14 },
			WidthRequest = 48,
			HeightRequest = 48,
			VerticalOptions = LayoutOptions.Center
		};
		logoBox.Content = new Image
		{
			Source = "logo.png",
			Aspect = Aspect.AspectFit,
			Margin = new Thickness(4)
		};

		VerticalStackLayout txt = new VerticalStackLayout { Spacing = 3, VerticalOptions = LayoutOptions.Center };
		txt.Children.Add(new Label
		{
			Text = Theme.AppTitle,
			FontSize = Theme.FontHero,
			FontAttributes = FontAttributes.Bold,
			TextColor = Theme.TitleText
		});
		txt.Children.Add(new Label
		{
			Text = Theme.AppSlogan + "  ·  " + Theme.BuildStamp,
			FontSize = Theme.FontSub,
			TextColor = Theme.SubText
		});

		g.Add(logoBox, 0, 0);
		g.Add(txt, 1, 0);
		return g;
	}

	// ---------- 顶部：彩种切换 + 最新开奖记录 ----------
	private View DrawCard()
	{
		Border card = new Border
		{
			BackgroundColor = Theme.Primary,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = Theme.RadiusCard },
			Margin = new Thickness(Theme.PagePadding, 0, Theme.PagePadding, 4),
			Padding = new Thickness(10, 10)
		};

		VerticalStackLayout col = new VerticalStackLayout { Spacing = 8 };

		// 彩种：平时只显示当前一个，点一下才切换
		Button switchBtn = new Button
		{
			Text = DrawRepo.Cur.Name + "  ⇄",
			FontSize = 12,
			CornerRadius = 8,
			HeightRequest = 30,
			Padding = new Thickness(12, 0),
			BackgroundColor = Color.FromArgb("#2E9E7E"),
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.Start
		};
		_switchBtn = switchBtn;
		// 彩种下拉：点一下列出全部，直接选
		switchBtn.Clicked += async delegate
		{
			string[] names = new string[DrawRepo.Types.Count];
			for (int i = 0; i < names.Length; i++) names[i] = DrawRepo.Types[i].Name;
			string picked = await Pickers.Choose(this, "选择彩种", names);
			if (string.IsNullOrEmpty(picked) || picked == "取消") return;
			int idx = Array.IndexOf(names, picked);
			if (idx >= 0) await SwitchType(idx);
		};

		// 实时更新按钮
		Button refresh = new Button
		{
			Text = "🔄 手动刷新",
			FontSize = 12,
			CornerRadius = 8,
			HeightRequest = 30,
			Padding = new Thickness(12, 0),
			BackgroundColor = Color.FromArgb("#2E9E7E"),
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.Start
		};
		refresh.Clicked += delegate { _ = RefreshNowAsync(true); };

		// 在线 / 离线：离线时完全不联网，只用本地缓存和包内数据
		Button modeBtn = new Button
		{
			Text = AppMode.Online ? "🌐 在线" : "📴 离线",
			FontSize = 12,
			CornerRadius = 8,
			HeightRequest = 30,
			Padding = new Thickness(12, 0),
			BackgroundColor = AppMode.Online ? Color.FromArgb("#2E9E7E") : Color.FromArgb("#6B7A8A"),
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.Start
		};
		modeBtn.Clicked += delegate
		{
			AppMode.Online = !AppMode.Online;
			bool online = AppMode.Online;
			modeBtn.Text = online ? "🌐 在线" : "📴 离线";
			modeBtn.BackgroundColor = online ? Color.FromArgb("#2E9E7E") : Color.FromArgb("#6B7A8A");
			if (online) _ = RefreshNowAsync(false);
			else _ = DisplayAlert("已切到离线", "不会再联网更新，查询/验证/方案都用本地缓存和包内数据计算。", "好");
		};

		// 左边两个按钮，右边生肖图标：用 Grid 的 Star + Auto 两列，图标才能贴住卡片右边缘
		Grid topRow = new Grid
		{
			ColumnSpacing = 8,
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		HorizontalStackLayout topLeft = new HorizontalStackLayout { Spacing = 8, VerticalOptions = LayoutOptions.Center };
		// 用户要求：加了下拉刷新后，去掉「⟳ 更新到最新」按钮
		// topLeft.Children.Add(refresh);
		// 按用户要求：主页不再显示「离线」切换按钮，默认走在线
		// topLeft.Children.Add(modeBtn);
		topRow.Add(topLeft, 0, 0);
		// 当年生肖图标（随年份自动变：2026 马、2027 羊…），靠右对齐
		try
		{
			View zodiac = QFApp.Services.ZodiacIcon.Chip(QFApp.Services.ZodiacIcon.CurrentYear(),
				Color.FromArgb("#2E9E7E"), Colors.White);
			zodiac.HorizontalOptions = LayoutOptions.End;
			topRow.Add(zodiac, 1, 0);
		}
		catch
		{
		}
		col.Children.Add(topRow);

		// 用户要求：顶部的「彩种 · 最新 … 期 · 总分 … · 基准 … → 算 … 期」不显示了，只留号码球
		_drawTitle.TextColor = Color.FromArgb("#CFE7DE");
		_drawTitle.IsVisible = false;
		col.Children.Add(_drawSlots);
		col.Children.Add(_drawStatus);
		card.Content = col;
		return card;
	}

	/// <summary>
	/// 刷新那一行状态文字（**文字，不弹窗**）：
	///   成功 →「数据：第 344 期（今日 21:36 更新）」
	///   失败 →「数据：第 344 期（更新失败，使用本地）」
	/// </summary>
	private void RefreshStatusText()
	{
		try
		{
			string text = DrawUpdater.StatusLine(DrawRepo.LocalPath(DrawRepo.Cur));
			_drawStatus.Text = text;
			bool bad = text.IndexOf("失败", StringComparison.Ordinal) >= 0;
			_drawStatus.TextColor = bad ? Color.FromArgb("#FFD08A") : Color.FromArgb("#CFE7DE");
		}
		catch
		{
		}
	}

	/// <summary>按当前彩种间隔启动/停止自动更新（高频彩种用）。</summary>
	private void RestartAutoRefresh()
	{
		try
		{
			if (_autoTimer != null)
			{
				_autoTimer.Stop();
				_autoTimer = null;
			}
			// 各彩种分开刷新：5分彩/宾果 60 秒；每日彩种 5 分钟检查一次，但只有开奖后 3 小时内才真正联网
			int sec = DrawRepo.AutoRefreshCheckSeconds(DrawRepo.Cur);
			if (sec <= 0) return;

			_autoTimer = Dispatcher.CreateTimer();
			_autoTimer.Interval = TimeSpan.FromSeconds(sec);
			_autoTimer.Tick += async delegate
			{
				try
				{
					// 每日彩种：不在开奖时段就不刷（避免所有彩种都几分钟刷一次）
					if (!DrawRepo.AutoRefreshDue(DrawRepo.Cur)) { RefreshStatusText(); return; }
					bool ch = await DrawRepo.UpdateCurrentAsync();
					if (ch)
					{
						await DrawStore.LoadAsync(true);
						FillDraws();
					}
					RefreshStatusText();
				}
				catch
				{
				}
			};
			_autoTimer.Start();
		}
		catch
		{
		}
	}

	private async System.Threading.Tasks.Task SwitchType(int index)
	{
		if (index < 0 || index >= DrawRepo.Types.Count) return;
		DrawRepo.Current = index;
		DrawRepo.SaveCurrent();
		// 只换数据，不重建页面（重建会把已挂到界面上的控件再挂一次，导致异常/不能滑动）
		// 高频彩种（如 CC澳5，5 分钟一期）：切过来先立刻拉一次最新
		try
		{
			if (DrawRepo.Cur != null && (DrawRepo.Cur.AutoRefreshSeconds > 0 || DrawRepo.AutoRefreshDue(DrawRepo.Cur)))
			{
				await DrawRepo.UpdateCurrentAsync(deep: true);
			}
		}
		catch
		{
		}
		await DrawStore.LoadAsync(true);
		FillDraws();
		RefreshStatusText();
		RefreshTypeButtons();
		if (_switchBtn != null) _switchBtn.Text = DrawRepo.Cur.Name + "  ⇄";
		if (_bingoQuick != null)
		{
			int bi = DrawRepo.Types.FindIndex(t => t.IsBingo);
			_bingoQuick.Text = DrawRepo.Current == bi ? "🎯 宾果（当前）" : "🎯 宾果";
		}
		if (_mo5Quick != null)
		{
			int mi = DrawRepo.Types.FindIndex(t => t.Name == "澳门5分六合彩");
			_mo5Quick.Text = DrawRepo.Current == mi ? "🇲🇴 澳5分（当前）" : "🇲🇴 澳5分";
		}
		if (_cc6Quick != null)
		{
			int ci = DrawRepo.Types.FindIndex(t => t.Name == "CC六合彩");
			_cc6Quick.Text = DrawRepo.Current == ci ? "CC六合（当前）" : "CC六合";
		}
		RestartAutoRefresh();
	}

	private VerticalStackLayout BuildRoot()
	{
		VerticalStackLayout root = new VerticalStackLayout
		{
			Spacing = 0,
			Padding = new Thickness(0, 8, 0, 28)
		};
		// 用户要求：彩种全显示出来后放最上面，开奖记录在下面
		root.Children.Add(Section("彩种"));
		root.Children.Add(BuildTypeBar());
		root.Children.Add(DrawCard());

		// 「统计器」：从 APK 统计器移植过来的那一套（号码/生肖统计、挑码、选号）。
		root.Children.Add(Section("统计器"));
		root.Children.Add(Row("📈", "统计器", "号码 / 生肖统计 · 挑码 · 选号", delegate
		{
			QFApp.Pages.HeCai.HeCaiEntry.Open(this);
		}));

		root.Children.Add(Section("计算"));
		string zxIcon = "🐲";
		try { zxIcon = QFApp.Services.ZodiacIcon.EmojiOf(QFApp.Services.ZodiacIcon.CurrentYear()); } catch { }
		root.Children.Add(Row(zxIcon, "在线抓取统计", "三/四/五肖 · 多源在线抓", delegate
		{
			_ = Navigation.PushAsync(new Zodiac345Page());
		}));
		root.Children.Add(Row("🔍", "公式查询", "窗口1 · X 期内命中 Y 期 / 级别挑选", delegate { _ = QFApp.Pages.WindowNav.OpenWindowAsync(this, 0); }));
		root.Children.Add(Row("📋", "公式验证", "窗口2 · 命中 / 连中 / 批量验证", delegate { _ = QFApp.Pages.WindowNav.OpenWindowAsync(this, 1); }));
		root.Children.Add(Row("📚", "批量计算", "窗口3 · 16 功能批量 / 分公式", delegate { _ = QFApp.Pages.WindowNav.OpenWindowAsync(this, 2); }));
		root.Children.Add(Row("📊", "号码统计", "窗口4 · 属性号码统计分析", delegate { _ = QFApp.Pages.WindowNav.OpenWindowAsync(this, 3); }));
		root.Children.Add(Row("🧩", "结果综合", "窗口5 · 多窗口结果综合提取", delegate { _ = QFApp.Pages.WindowNav.OpenWindowAsync(this, 4); }));
		root.Children.Add(Row("📅", "分组功能", "窗口6 · 公式分组 / 同位提取", delegate { _ = QFApp.Pages.WindowNav.OpenWindowAsync(this, 5); }));

		root.Children.Add(Section("方案与公式"));
		root.Children.Add(Row("📐", "方案设计", "窗口7 · 管理 / 设计 / 信息 · 方案运算（同一个窗口）", delegate
		{
			_ = QFApp.Pages.WindowNav.OpenWindowAsync(this, 6);
		}));
		root.Children.Add(Row("🎲", "随机公式", "窗口8 · 随机生成公式库", delegate { _ = QFApp.Pages.WindowNav.OpenWindowAsync(this, 7); }));
		root.Children.Add(Row("🛠", "方案编辑器", "独立页面 · 打开 .fan / 批量改 / 复制（不动原方案）", delegate
		{
			// 独立整页：有自己的标题栏与返回，不影响方案页状态
			try { _ = Navigation.PushAsync(new PlanEditorPage()); }
			catch { try { _ = Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(new NavigationPage(new PlanEditorPage()))); } catch { } }
		}));

		root.Children.Add(Section("数据与设置"));
		root.Children.Add(Row("🎱", "开奖数据", "全部历史记录（只读）", delegate
		{
			// 兜底：PushAsync 失败（导航栈异常）时改用模态打开，避免「点了没反应」
			try
			{
				_ = Navigation.PushAsync(new DrawListPage());
			}
			catch
			{
				try { _ = Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(new NavigationPage(new DrawListPage()))); } catch { }
			}
		}));
		root.Children.Add(Row("⚙️", "自定义属性", "大年初一变肖 · 属性库 " + XyAttr.Count + " 条", delegate
		{
			_ = Navigation.PushAsync(new XyAttrPage(0));
		}));
		root.Children.Add(Row("📏", "自定义参数", "参数库 " + XyAttr.ParamCount + " 条 · 一X~六X / 特X", delegate
		{
			_ = Navigation.PushAsync(new XyAttrPage(1));
		}));
		root.Children.Add(Row("🎨", "主题外观", "多套配色可选，主色一键切换", delegate { _ = Navigation.PushAsync(new ThemePage()); }));
		return root;
	}

	/// <summary>主页彩种选择条：全部彩种平铺（3 列）；当前选中的高亮，没选的灰色。</summary>
	private View BuildTypeBar()
	{
		Border box = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Margin = new Thickness(Theme.PagePadding, 0, Theme.PagePadding, 4),
			Padding = new Thickness(5)
		};
		Grid g = new Grid { ColumnSpacing = 4, RowSpacing = 4 };
		int cols = 4;
		int count = DrawRepo.Types.Count;
		int rows = (count + cols - 1) / cols;
		for (int c = 0; c < cols; c++) g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		for (int r = 0; r < rows; r++) g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		_typeBtns.Clear();
		for (int i = 0; i < count; i++)
		{
			int idx = i;
			Button b = new Button
			{
				Text = DrawRepo.Types[i].Name,
				FontSize = 10,
				HeightRequest = 28,
				MinimumHeightRequest = 28,
				Padding = new Thickness(1, 0),
				CornerRadius = 7
			};
			b.Clicked += async delegate { try { await SwitchType(idx); } catch { } };
			_typeBtns.Add(b);
			g.Add(b, i % cols, i / cols);
		}
		box.Content = g;
		RefreshTypeButtons();
		return box;
	}

	/// <summary>选中彩种高亮（蓝底白字加粗），未选中的灰色（浅灰底灰字）。</summary>
	private void RefreshTypeButtons()
	{
		try
		{
			for (int i = 0; i < _typeBtns.Count; i++)
			{
				bool on = i == DrawRepo.Current;
				Button b = _typeBtns[i];
				b.BackgroundColor = on ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#EEF2F6");
				b.TextColor = on ? Colors.White : Color.FromArgb("#8A97A5");
				b.FontAttributes = on ? FontAttributes.Bold : FontAttributes.None;
			}
		}
		catch { }
	}

	private async System.Threading.Tasks.Task RefreshDrawsAsync()
	{
		try
		{
			await DrawStore.LoadAsync(false);
			FillDraws();
			RefreshStatusText();
			// 进页面就后台联网更新，有新数据再刷新（实时到最新一期）；不阻塞、不弹窗
			_ = AutoUpdateAsync();
		}
		catch (Exception)
		{
			_drawTitle.Text = "开奖数据未就绪";
			_drawSlots.Children.Clear();
			RefreshStatusText();
		}
	}

	/// <summary>后台自动更新；有变化就重载并重绘（状态文字跟着刷新，永不弹框）。</summary>
	private async System.Threading.Tasks.Task AutoUpdateAsync()
	{
		try
		{
			// 启动时补历史：至少 60 期并翻到和本地重叠；合并去重
			bool changed = await DrawRepo.UpdateCurrentAsync(deep: true);
			if (changed)
			{
				await DrawStore.LoadAsync(true);
				FillDraws();
			}
			RefreshStatusText();
		}
		catch
		{
			RefreshStatusText();
		}
	}

	/// <summary>
	/// 手动「更新到最新」：强制联网 + 重读本地记录并重新解析。
	/// 按用户要求改成**只更新状态文字**，不弹任何框（失败也是一行文字 + 日志）。
	/// </summary>
	private async System.Threading.Tasks.Task RefreshNowAsync(bool toast)
	{
		_drawTitle.Text = "正在更新…";
		_drawStatus.Text = "数据：正在联网更新…";
		try { await DrawRepo.UpdateCurrentAsync(deep: true); }
		catch (Exception ex) { DrawRepo.LastFailText = "刷新开奖数据异常：" + ex.GetType().Name + " " + ex.Message; }
		try { await DrawStore.ReloadLocalAsync(); } catch { }
		FillDraws();
		RefreshStatusText();
	}

	/// <summary>首页的 AI 入口：显示最新一期 + Key 状态，点一下切到 AI 页签。</summary>
	private View AiCard()
	{
		Border b = new Border
		{
			BackgroundColor = Color.FromArgb("#EAF1FF"),
			Stroke = Color.FromArgb("#D3E0FB"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 14 },
			Padding = new Thickness(14, 12, 14, 12),
			Margin = new Thickness(0, 8, 0, 4)
		};
		Grid g = new Grid { ColumnSpacing = 10, RowSpacing = 2 };
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		g.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		string last = "开奖数据未载入";
		try
		{
			if (DrawStore.Rows.Count > 0)
			{
				Draw d = DrawStore.Rows[DrawStore.Rows.Count - 1];
				last = "最新 " + d.Date + " 第" + DrawText.Period(d) + "期";
			}
		}
		catch
		{
		}
		bool hasKey = Microsoft.Maui.Storage.Preferences.Get("ai_key", "").Length > 0;

		Label t = new Label { Text = "🤖 AI 助手", FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1B3A8B") };
		Label sub2 = new Label
		{
			Text = last + " · " + (hasKey ? "已配置 Key" : "未配置 Key（可在 AI 页填）"),
			FontSize = 11,
			TextColor = Color.FromArgb("#5B7BC0")
		};
		Button go = new Button
		{
			Text = "打开",
			FontSize = 12,
			WidthRequest = 66,
			HeightRequest = 34,
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#2F6BFF"),
			TextColor = Colors.White
		};
		go.Clicked += delegate
		{
			try
			{
				TabbedPage tabs = this.Parent?.Parent as TabbedPage ?? this.Parent as TabbedPage;
				if (tabs != null)
				{
					for (int i = 0; i < tabs.Children.Count; i++)
					{
						if (tabs.Children[i].Title == "AI") { tabs.CurrentPage = tabs.Children[i]; break; }
					}
				}
			}
			catch
			{
			}
		};
		g.Add(t, 0, 0);
		g.Add(sub2, 0, 1);
		g.Add(go, 1, 0);
		Grid.SetRowSpan(go, 2);
		b.Content = g;
		return b;
	}

	private void FillDraws()
	{
		List<Draw> rows = DrawStore.Rows;
		if (rows == null || rows.Count == 0)
		{
			_drawTitle.Text = "暂无开奖数据";
			_drawSlots.Children.Clear();
			return;
		}

		Draw latest = rows[rows.Count - 1];
		_drawTitle.Text = string.Format("{0} · 最新 {1} 期 · 总分 {2}",
			DrawRepo.Cur.Name, latest.Label, latest.Total);

		_drawSlots.Children.Clear();
		// 只显示最新一期
		Draw d1 = rows[rows.Count - 1];
		HorizontalStackLayout line = new HorizontalStackLayout { Spacing = 2 };
		line.Children.Add(new Label
		{
			Text = DrawText.Period(d1) + "期",
			FontSize = 11,
			TextColor = Color.FromArgb("#CFE7DE"),
			WidthRequest = 50,
			VerticalOptions = LayoutOptions.Center
		});
		int ballCount = d1.BallCount > 0 ? d1.BallCount : 7;
		for (int i = 0; i < ballCount; i++)
		{
			if (ballCount == 7 && i == 6)
			{
				// 特别号前加个 +，一眼看出是特码
				line.Children.Add(new Label
				{
					Text = "+",
					FontSize = 16,
					TextColor = Color.FromArgb("#9AA6B2"),
					VerticalOptions = LayoutOptions.Center,
					Margin = new Thickness(4, 0, 4, 0)
				});
			}
			line.Children.Add(BallWithZodiac(d1.Balls[i], ballCount == 7 && i == 6));
		}
		ScrollView hs = new ScrollView { Orientation = ScrollOrientation.Horizontal, HorizontalScrollBarVisibility = ScrollBarVisibility.Never };
		hs.Content = line;
		_drawSlots.Children.Add(hs);
		_drawTitle.Text = string.Format("{0} · 最新 {1} · 总分 {2}",
			DrawRepo.Cur.Name, d1.Label, d1.Total);
		// 统一基准口径：「基准 2026-343（最新开出）→ 算 344 期」；开奖时间后没补上就红字提示，不静默用旧数据
		try
		{
			string basis = DrawStore.BasisText();
			if (basis.Length > 0) _drawTitle.Text += "　·　" + basis;
			if (DrawStore.AutoStale && !string.IsNullOrEmpty(DrawStore.AutoNote)) _drawTitle.Text += "\n⚠ " + DrawStore.AutoNote;
		}
		catch
		{
		}
		// CC 源（澳5/天六）把官网原始期号也亮出来：
		// 官网 202612070116 = 12-07 第 116 场 = 我们显示的 1207116，一眼能看出是「进位」还是「日期取错」。
		if (DrawRepo.Cur.IsCcPw && DrawData.LastCcSourceIssue.Length > 0)
		{
			_drawTitle.Text += " · 源 " + DrawData.LastCcSourceIssue;
		}
	}

	/// <summary>大号号码球：球体 + 下方生肖。</summary>
	private View BallWithZodiac(int n, bool special)
	{
		VerticalStackLayout box = new VerticalStackLayout { Spacing = 2, WidthRequest = 38 };
		Border b = new Border
		{
			BackgroundColor = BallColor(n),
			Stroke = special ? Color.FromArgb("#FFD60A") : Color.FromArgb("#FFFFFF"),
			StrokeThickness = special ? 2 : 1,
			StrokeShape = new RoundRectangle { CornerRadius = 16 },
			WidthRequest = 32,
			HeightRequest = 32,
			HorizontalOptions = LayoutOptions.Center
		};
		b.Content = new Label
		{
			Text = n.ToString("00"),
			FontSize = 13,
			FontAttributes = FontAttributes.Bold,
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		box.Children.Add(b);
		// 点号码球 → 看这个号的历史（每期都按波色上色）
		TapGestureRecognizer tapBall = new TapGestureRecognizer();
		tapBall.Tapped += delegate { _ = Navigation.PushAsync(new BallHistoryPage(n)); };
		b.GestureRecognizers.Add(tapBall);
		box.GestureRecognizers.Add(tapBall);

		string z = "";
		try
		{
			int yr = 2026;
			if (DrawStore.Rows.Count > 0)
			{
				Draw last = DrawStore.Rows[DrawStore.Rows.Count - 1];
				if (last.Date.Length >= 4) int.TryParse(last.Date.Substring(0, 4), out yr);
			}
			z = ZodiacOfNumber(n, yr);
		}
		catch
		{
		}
		box.Children.Add(new Label
		{
			Text = z,
			FontSize = 9,
			TextColor = Color.FromArgb("#CFE7DE"),
			HorizontalOptions = LayoutOptions.Center
		});
		return box;
	}

	/// <summary>开奖记录里用的紧凑号码球。</summary>
	private View SmallBall(int n, bool special)
	{
		Border b = new Border
		{
			BackgroundColor = BallColor(n),
			Stroke = Color.FromArgb("#FFFFFF"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 13 },
			WidthRequest = 25,
			HeightRequest = 25,
			VerticalOptions = LayoutOptions.Center
		};
		b.Content = new Label
		{
			Text = n.ToString("00"),
			FontSize = 10,
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		return b;
	}

	private View Ball(int n, bool special)
	{
		Border b = new Border
		{
			BackgroundColor = BallColor(n),
			Stroke = special ? Color.FromArgb("#F6E6B4") : Color.FromArgb("#FFFFFF"),
			StrokeThickness = 2,
			StrokeShape = new RoundRectangle { CornerRadius = 18 },
			WidthRequest = 34,
			HeightRequest = 34,
			VerticalOptions = LayoutOptions.Center
		};
		b.Content = new Label
		{
			Text = n.ToString("00"),
			FontSize = 13,
			FontAttributes = FontAttributes.Bold,
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		return b;
	}

	/// <summary>号码对应的生肖（按该年立春后的生肖年）。</summary>
	private static string ZodiacOfNumber(int n, int year)
	{
		const string Z = "鼠牛虎兔龙蛇马羊猴鸡狗猪";
		try
		{
			int baseIdx = ((year - 4) % 12 + 12) % 12;      // 2026 → 6（马）
			int idx = ((baseIdx - (n - 1)) % 12 + 12) % 12; // 1 号 = 当年生肖
			return Z[idx].ToString();
		}
		catch
		{
			return "";
		}
	}

	private static Color BallColor(int n)
	{
		switch (MxyEngine.Wave(n))
		{
			case 0: return Theme.BallRed;
			case 1: return Theme.BallBlue;
			default: return Theme.BallGreen;
		}
	}

	// ---------- 通用 ----------
	private View Section(string text)
	{
		return new Label
		{
			Text = text,
			FontSize = Theme.FontSub,
			FontAttributes = FontAttributes.Bold,
			TextColor = Theme.SubText,
			Margin = new Thickness(Theme.PagePadding + 4, 14, 0, 2)
		};
	}

	private void Open(string mode)
	{
		_ = Navigation.PushAsync(new WorkbenchPage(mode));
	}

	private async void NotReady(string name)
	{
		await DisplayAlert(name, "这个功能还在做，先按已有模块用。", "好");
	}

	private View Row(string icon, string title, string desc, Action onTap, string chip = null)
	{
		Border box = new Border
		{
			BackgroundColor = Theme.CardBackground,
			Stroke = Theme.CardStroke,
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = Theme.RadiusCard },
			Margin = new Thickness(Theme.PagePadding, 4),
			Padding = new Thickness(14, 13)
		};

		Grid g = new Grid
		{
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = 44 },
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};

		Border iconBox = new Border
		{
			BackgroundColor = Theme.PrimarySoft,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = Theme.RadiusIcon },
			WidthRequest = 38,
			HeightRequest = 38,
			VerticalOptions = LayoutOptions.Center
		};
		iconBox.Content = new Label
		{
			Text = icon,
			FontSize = 20,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};

		VerticalStackLayout txt = new VerticalStackLayout { Spacing = 3, VerticalOptions = LayoutOptions.Center };
		txt.Children.Add(new Label { Text = title, FontSize = Theme.FontTitle, TextColor = Theme.TitleText });
		txt.Children.Add(new Label { Text = desc, FontSize = Theme.FontSub, TextColor = Theme.SubText });

		g.Add(iconBox, 0, 0);
		g.Add(txt, 1, 0);
		g.Add(chip == null ? (View)Arrow() : Chip(chip), 2, 0);

		TapGestureRecognizer tap = new TapGestureRecognizer();
		tap.Tapped += delegate { onTap(); };
		g.GestureRecognizers.Add(tap);
		box.Content = g;
		return box;
	}

	private View Arrow()
	{
		return new Label
		{
			Text = "›",
			FontSize = 22,
			TextColor = Theme.MutedText,
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End
		};
	}

	private View Chip(string text)
	{
		Border b = new Border
		{
			BackgroundColor = Theme.GoldSoft,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = Theme.RadiusChip },
			Padding = new Thickness(7, 3),
			VerticalOptions = LayoutOptions.Center
		};
		b.Content = new Label
		{
			Text = text,
			FontSize = 11,
			TextColor = Theme.Gold
		};
		return b;
	}
}
