using System;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace QFApp.Pages;

/// <summary>
/// 九窗口切换：标题右边的 ▾ 点开后**原地弹一个小下拉**（贴着标题下沿、约 240pt 宽、最多 9 行、
/// 圆角+阴影+半透明遮罩，点遮罩即关），选完关掉浮层再切窗口。
/// 原来的做法是 Push 一整页「切换窗口」列表（带取消按钮），用户嫌它占满屏，已去掉。
/// </summary>
internal static class WindowNav
{
	public static readonly string[] Modes = { "query", "verify", "batch", "stats", "synth", "group", "fangan", "random" };

	/// <summary>九窗口名称：照源码 Dth742.rc 里 9 个主对话框的窗口标题
	/// （IDD_XY_DIALOG1..9：公式查询/公式验证/批量计算/号码统计/结果综合/分组功能/方案设计/随机公式/方案脚本），
	/// 与 XiaoYaoDlg.cpp 7886–7893 的 Tab 文案一致。</summary>
	public static readonly string[] Names =
	{
		"公式查询 窗口1", "公式验证 窗口2", "批量计算 窗口3", "号码统计 窗口4",
		"结果综合 窗口5", "分组功能 窗口6", "方案设计 窗口7", "随机公式 窗口8"
	};

	// 下拉菜单尺寸（pt）。行高固定，9 行必然放得下；总高 = 9 行 + 卡片上下 padding
	private const double MenuRowHeight = 34;
	private const double MenuWidth = 240;
	private const double MenuMinWidth = 220;
	private const double MenuMaxWidth = 260;
	private const double MenuPadding = 4;     // 卡片内边距（上下各 4）
	private const double BarHeight = 40;

	public static string NameOf(int i)
	{
		return (i >= 0 && i < Names.Length) ? Names[i] : "切换窗口";
	}

	// ---------------- 九窗口页面实例缓存 ----------------
	// 用户要求：顶部下拉切来切去，每个窗口的「控件值 / 参数勾选 / 结果区内容 / 滚动位置」必须原样保留，
	// 不能每次切都新建一个页面。所以这里缓存 9 个 Page 实例，切窗口只换「导航栈顶」：
	//   PushAsync(目标实例, false) 之后把旧页 RemovePage
	//   → 栈里始终是 主页 + 当前窗口（右滑一次回主页），而每个窗口的 Page 实例一直活着，状态全在。
	private static readonly System.Collections.Generic.Dictionary<int, Page> PageCache
		= new System.Collections.Generic.Dictionary<int, Page>();

	/// <summary>取窗口页实例（首次创建，之后复用同一个实例）。</summary>
	private static Page PageFor(int i)
	{
		Page cached;
		if (PageCache.TryGetValue(i, out cached) && cached != null) return cached;
		Page created;
		switch (i)
		{
			case 0: created = new WorkbenchPage("query"); break;
			case 1: created = new VerifyPage(); break;
			case 2: created = new BatchPage(); break;
			case 3: created = new StatsPage(); break;
			case 4: created = new SynthPage(); break;
			case 5: created = new GroupPage(); break;
			case 6: created = new PlanPage(); break;
			case 7: created = new RandomPage(); break;
			default: return null;
		}
		PageCache[i] = created;
		return created;
	}

	/// <summary>窗口页实例是否已经建过（主页进来时判断用）。</summary>
	public static bool HasCached(int i) { return PageCache.ContainsKey(i) && PageCache[i] != null; }

	/// <summary>
	/// 从主页/文件页进入某个窗口：**用缓存实例**（和顶部下拉共享同一个页面，状态不丢）。
	/// 已经在栈里就不重复压栈。
	/// </summary>
	public static async Task OpenWindowAsync(Page from, int idx)
	{
		if (from == null) return;
		Page target = PageFor(idx);
		if (target == null) return;
		try
		{
			INavigation nav = from.Navigation;
			if (nav == null) return;
			foreach (Page p in nav.NavigationStack) if (ReferenceEquals(p, target)) return;
			await nav.PushAsync(target, true);
		}
		catch
		{
		}
	}

	/// <summary>文件页「点 .fan 直接打开」：复用方案设计窗口的同一实例，载入指定方案。</summary>
	public static async Task OpenPlanFileAsync(Page from, string path)
	{
		Page target = PageFor(6);
		bool isPlan = target is PlanPage;
		try
		{
			INavigation nav = from != null ? from.Navigation : null;
			if (nav != null)
			{
				bool inStack = false;
				foreach (Page p in nav.NavigationStack) if (ReferenceEquals(p, target)) { inStack = true; break; }
				if (!inStack) await nav.PushAsync(target, true);
			}
			if (isPlan) ((PlanPage)target).OpenPlan(path);
		}
		catch
		{
		}
	}

	/// <summary>固定顶部：窗口切换条一直显示，下面才是可滚动内容。</summary>
	public static View Pin(Page page, int cur, View body)
	{
		// 导航栏标题和顶部切换条会重复显示同一个窗口名，只保留切换条
		try
		{
			if (page != null) page.Title = "";
		}
		catch
		{
		}

		Grid host = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },   // 0：顶部「窗口N ▾」条
				new RowDefinition { Height = GridLength.Star }    // 1：窗口内容
			}
		};

		// 下拉浮层（平时隐藏）：整页铺满的半透明遮罩 + 一张贴边的小卡片
		AbsoluteLayout layer = new AbsoluteLayout { IsVisible = false };
		BoxView scrim = new BoxView { Color = Color.FromArgb("#66000000") };
		AbsoluteLayout.SetLayoutBounds(scrim, new Rect(0, 0, 1, 1));
		AbsoluteLayout.SetLayoutFlags(scrim, Microsoft.Maui.Layouts.AbsoluteLayoutFlags.All);
		layer.Children.Add(scrim);

		VerticalStackLayout list = new VerticalStackLayout { Spacing = 0 };
		Border card = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#D5DBE3"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(MenuPadding),
			Content = list,
			Shadow = new Shadow { Brush = new SolidColorBrush(Colors.Black), Offset = new Point(0, 4), Radius = 12, Opacity = 0.30f }
		};
		layer.Children.Add(card);

		Action open = delegate { OpenMenu(page, cur, host, layer, card, list); };
		View bar = BuildBar(cur, open);
		bar.Margin = new Thickness(12, 6, 12, 0);
		host.Add(bar, 0, 0);
		host.Add(body, 0, 1);

		// 遮罩：点一下即关（不切窗口）
		TapGestureRecognizer closeTap = new TapGestureRecognizer();
		closeTap.Tapped += delegate { CloseMenu(layer); };
		scrim.GestureRecognizers.Add(closeTap);

		// 浮层压在最上层（最后加），横跨两行
		Grid.SetRowSpan(layer, 2);
		host.Add(layer, 0, 0);
		return host;
	}

	/// <summary>顶部那条「公式查询 窗口1 ▾」：左边窗口名，右边 ▾，整条可点。</summary>
	private static View BuildBar(int cur, Action onTap)
	{
		Grid inner = new Grid
		{
			HeightRequest = BarHeight,
			Padding = new Thickness(12, 0, 12, 0),
			ColumnSpacing = 6,
			BackgroundColor = Colors.Transparent
		};
		inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		inner.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		inner.Add(new Label
		{
			Text = NameOf(cur),
			FontSize = 15,
			TextColor = Color.FromArgb("#2F6BFF"),
			VerticalOptions = LayoutOptions.Center,
			VerticalTextAlignment = TextAlignment.Center,
			LineBreakMode = LineBreakMode.TailTruncation
		}, 0, 0);
		inner.Add(new Label
		{
			Text = "▾",
			FontSize = 16,
			TextColor = Color.FromArgb("#2F6BFF"),
			VerticalOptions = LayoutOptions.Center,
			VerticalTextAlignment = TextAlignment.Center
		}, 1, 0);

		Border bar = new Border
		{
			HeightRequest = BarHeight,
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E3EAF3"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 10 },
			Content = inner
		};
		TapGestureRecognizer tap = new TapGestureRecognizer();
		tap.Tapped += delegate { onTap(); };
		bar.GestureRecognizers.Add(tap);
		return bar;
	}

	/// <summary>
	/// 弹出下拉：9 项、当前项打 ✓；位置贴在 ▾ 下方（Y 取标题条底边，X 右对齐到 ▾），
	/// 下面放不下就上翻到标题上方，再夹进可视区，别被状态栏/刘海挡住。
	/// </summary>
	private static void OpenMenu(Page page, int cur, Grid host, AbsoluteLayout layer, Border card, VerticalStackLayout list)
	{
		list.Children.Clear();
		for (int i = 0; i < Names.Length; i++)
		{
			int idx = i;
			bool sel = i == cur;
			Grid row = new Grid { HeightRequest = MenuRowHeight, Padding = new Thickness(12, 0, 12, 0), BackgroundColor = Colors.Transparent };
			row.Add(new Label
			{
				Text = (sel ? "✓ " : "  ") + Names[i],
				FontSize = 13,
				TextColor = sel ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#1F2A36"),
				VerticalOptions = LayoutOptions.Center,
				VerticalTextAlignment = TextAlignment.Center,
				LineBreakMode = LineBreakMode.TailTruncation
			});
			TapGestureRecognizer tap = new TapGestureRecognizer();
			tap.Tapped += delegate
			{
				// 先把浮层关掉，再切窗口：Push 不跟在 Pop 后面，新页不会被带走
				CloseMenu(layer);
				_ = SwitchToAsync(page, idx, cur);
			};
			row.GestureRecognizers.Add(tap);
			list.Children.Add(row);
			if (i + 1 < Names.Length)
				list.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#EEF2F6") });
		}

		double menuHeight = Names.Length * MenuRowHeight + (Names.Length - 1) + MenuPadding * 2;

		double hostW = host.Width > 0 ? host.Width : (page != null && page.Width > 0 ? page.Width : 390);
		double hostH = host.Height > 0 ? host.Height : (page != null && page.Height > 0 ? page.Height : 780);

		double w = MenuWidth;
		if (w > MenuMaxWidth) w = MenuMaxWidth;
		if (w < MenuMinWidth) w = MenuMinWidth;
		if (w > hostW - 16) w = Math.Max(160, hostW - 16);

		// Y：标题条底边 + 6（和标题之间留一条缝）；X：贴 ▾（右对齐标题条）
		double barTop = 6;                       // 标题条 Margin.Top
		double barBottom = barTop + BarHeight;
		double top = barBottom + 6;
		if (top + menuHeight > hostH - 8)
		{
			// 下面放不下：翻到标题上方；上面也不够就夹在可视区里（至少留 8pt）
			top = barTop - menuHeight - 6;
			if (top < 8) top = Math.Max(8, Math.Min(hostH - 8 - menuHeight, barBottom + 6));
			if (top < 8) top = 8;
		}
		double left = hostW - 12 - w;
		if (left < 8) left = 8;
		if (left + w > hostW - 8) left = Math.Max(8, hostW - 8 - w);

		AbsoluteLayout.SetLayoutBounds(card, new Rect(left, top, w, menuHeight));
		layer.IsVisible = true;
	}

	/// <summary>关浮层：只隐藏（不在某个菜单项自己的点击回调里清空父容器，避免把正在派发的视图拆掉）。</summary>
	private static void CloseMenu(AbsoluteLayout layer)
	{
		try
		{
			if (layer != null) layer.IsVisible = false;
		}
		catch
		{
		}
	}

	/// <summary>
	/// 切到第 idx 个窗口：**复用页面实例**，不新建页面。
	/// 做法：PushAsync(缓存的实例, 无动画) → 把离开的页面从导航栈里 RemovePage。
	/// 结果：栈里始终是 主页 + 当前窗口（右滑一次回主页），而每个窗口页实例一直活着，
	/// 控件值、参数勾选、结果区文本、滚动位置都保留（切回来还是离开时那套）。
	/// </summary>
	private static async Task SwitchToAsync(Page page, int idx, int cur)
	{
		if (page == null || idx == cur) return;
		Page target = PageFor(idx);
		if (target == null || ReferenceEquals(target, page)) return;
		try
		{
			await Task.Yield();
			INavigation nav = page.Navigation;
			if (nav != null && nav.NavigationStack != null && nav.NavigationStack.Count > 0)
			{
				// 目标已经在栈里（比如从 PlanRunPage 切走又切回）时，先把它上面的页清掉再回到它
				bool inStack = false;
				foreach (Page p in nav.NavigationStack) if (ReferenceEquals(p, target)) { inStack = true; break; }
				if (inStack)
				{
					// 没有「激活已有页」的公开 API：用 PopTo 语义手写——从顶往下弹，直到 target 成为栈顶
					while (nav.NavigationStack.Count > 0 && !ReferenceEquals(nav.NavigationStack[nav.NavigationStack.Count - 1], target))
					{
						Page top = nav.NavigationStack[nav.NavigationStack.Count - 1];
						if (nav.NavigationStack.Count <= 2) break;   // 保留主页
						nav.RemovePage(top);
					}
				}
				else
				{
					await nav.PushAsync(target, false);
				}
				// 离开的页面从栈里摘掉（实例仍被 PageCache 持有，状态不丢）
				try
				{
					if (!ReferenceEquals(page, target))
					{
						bool stillThere = false;
						foreach (Page p in nav.NavigationStack) if (ReferenceEquals(p, page)) { stillThere = true; break; }
						if (stillThere && nav.NavigationStack.Count > 1) nav.RemovePage(page);
					}
				}
				catch
				{
				}
			}
			else
			{
				// 页面不在导航栈里（异常场景）：退回模态打开，至少能切过去
				Page root = Application.Current != null ? Application.Current.MainPage : null;
				if (root == null) return;
				await root.Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(new NavigationPage(target)));
			}
		}
		catch (Exception ex)
		{
			await AlertAsync(page, "窗口切换失败", ex.Message);
		}
	}

	private static async Task AlertAsync(Page page, string title, string message)
	{
		try
		{
			if (page != null) await page.DisplayAlertAsync(title, message, "好");
		}
		catch
		{
		}
	}
}
