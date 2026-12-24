using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using QFApp.Pages.HeCai;
using QFApp.Services.HeCai.mvcs.view.pages;

namespace QFApp.Services.HeCai;

/// <summary>
/// 统计器（HeCai）内部的导航。
///
/// 原工程是 Shell + AppShell 路由表（Routing.RegisterRoute(...) + Shell.Current.GoToAsync("SettingPage")…）。
/// 但 AppShell/AppWindow/MauiProgram 不能一起搬（会和数据大师的 MainTabs 宿主打架），
/// 所以这里做了一层等价替换：同样的路由名，改走数据大师自己的 NavigationPage 栈。
///
/// 搬迁时已经把原来的
///     await Shell.Current.GoToAsync((ShellNavigationState)"X", true)
/// 机械替换成
///     await HeCaiNav.GoAsync("X")
///     await HeCaiNav.BackAsync()      ← 对应原来的 ".."
/// 查询参数（ShellNavigationQueryParameters）照旧交给页面的 IQueryAttributable。
/// </summary>
public static class HeCaiNav
{
	private static INavigation _nav;

	private static readonly Dictionary<string, Func<Page>> Routes =
		new Dictionary<string, Func<Page>>(StringComparer.Ordinal)
		{
			{ "MoreMenu", (Func<Page>)(() => new MoreMenu()) },
			{ "SettingPage", (Func<Page>)(() => new SettingPage()) },
			{ "VersionInfoPage", (Func<Page>)(() => new VersionInfoPage()) },
			{ "MemoTiaomaPage", (Func<Page>)(() => new MemoTiaomaPage()) },
			{ "NotePage", (Func<Page>)(() => new NotePage()) },
			{ "LotteryTypeListPage", (Func<Page>)(() => new LotteryTypeListPage()) },
			{ "LotterSingleListPage", (Func<Page>)(() => new LotterSingleListPage()) },
			{ "TmToolStatisticationModeResultPage", (Func<Page>)(() => new TmToolStatisticationModeResultPage()) },
			{ "WebViewPage", (Func<Page>)(() => new WebViewPage()) },
			{ "InfoRegSumbitPage", (Func<Page>)(() => new InfoRegSumbitPage()) },
			{ "InfoRegListPage", (Func<Page>)(() => new InfoRegListPage()) },
			{ "InfoRegFeedbackInfoPage", (Func<Page>)(() => new InfoRegFeedbackInfoPage()) }
		};

	/// <summary>进入统计器时由 HeCaiEntry 传入数据大师当前的导航栈。</summary>
	public static void Attach(INavigation navigation)
	{
		_nav = navigation;
	}

	private static INavigation Nav
	{
		get
		{
			if (_nav != null) return _nav;
			try
			{
				IReadOnlyList<Window> windows = Application.Current != null ? Application.Current.Windows : null;
				if (windows == null || windows.Count == 0) return null;
				return FindNavigation(windows[0].Page);
			}
			catch
			{
				return null;
			}
		}
	}

	private static INavigation FindNavigation(Page page)
	{
		if (page == null) return null;
		if (page is NavigationPage navigationPage) return navigationPage.Navigation;
		if (page is TabbedPage tabbed)
		{
			foreach (Page child in tabbed.Children)
			{
				INavigation found = FindNavigation(child);
				if (found != null) return found;
			}
		}
		if (page is FlyoutPage flyout) return FindNavigation(flyout.Detail);
		return null;
	}

	public static async Task GoAsync(string route)
	{
		await GoAsync(route, null);
	}

	public static async Task GoAsync(string route, IDictionary<string, object> query)
	{
		try
		{
			INavigation nav = Nav;
			if (nav == null || string.IsNullOrEmpty(route)) return;
			Func<Page> factory;
			if (!Routes.TryGetValue(route, out factory) || factory == null) return;
			Page page = factory();
			if (page == null) return;
			if (query != null && query.Count > 0 && page is IQueryAttributable attributable)
			{
				attributable.ApplyQueryAttributes(query);
			}
			// 统计器的页面自带 StatusBarView 顶栏，不要再叠一条原生导航栏
			NavigationPage.SetHasNavigationBar(page, false);
			await nav.PushAsync(page);
		}
		catch (Exception)
		{
		}
	}

	/// <summary>对应原来的 GoToAsync("..")。</summary>
	public static async Task BackAsync()
	{
		try
		{
			INavigation nav = Nav;
			if (nav == null) return;
			// 别把统计器的根页（MainPage）弹掉 —— 那是数据大师首页
			if (nav.NavigationStack == null || nav.NavigationStack.Count <= 1) return;
			await nav.PopAsync();
		}
		catch (Exception)
		{
		}
	}
}
