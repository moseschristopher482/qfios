using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Pages;
using QFApp.Services;

namespace QFApp;

/// <summary>
/// 底部页签：AI数据大师 / 文件 / AI / 关于。
/// 「文件」放中间，方便管理 .fan 方案文件。
/// </summary>
public class MainTabs : TabbedPage
{
	public MainTabs()
	{
		BackgroundColor = Theme.PageBackground;
		BarBackgroundColor = Colors.White;
		BarTextColor = Theme.Primary;
		UnselectedTabColor = Color.FromArgb("#8A97A5");
		SelectedTabColor = Theme.Primary;

		Children.Add(Nav(new HomePage(), "AI数据大师", "🏠"));
		Children.Add(Nav(new FilesPage(), "文件", "📁"));
		// 用户要求：加回浏览器页签（内置 WKWebView；带「抓取当前页」和「用 Alook 打开」）
		Children.Add(Nav(new AlookBrowserPage(), "浏览器", "🌐"));
		NavigationPage aiNav = Nav(new AiPage(), "AI", "🤖");
		try { aiNav.IconImageSource = ImageSource.FromFile("ai_alien.png"); } catch { }
		Children.Add(aiNav);
		Children.Add(Nav(new AboutPage(), "关于", "ⓘ"));
		// 切页签后再关一次右滑（iOS 会在页面切换时把手势重新打开）
		try { CurrentPageChanged += delegate { SafeNavigationPage.DisableBackSwipe(); }; } catch { }
	}

	private static NavigationPage Nav(Page root, string title, string glyph)
	{
		NavigationPage np = new SafeNavigationPage(root)
		{
			Title = title,
			BarBackgroundColor = Colors.White,
			BarTextColor = Theme.Primary
		};
		np.IconImageSource = new FontImageSource
		{
			Glyph = glyph,
			Size = 22,
			Color = Theme.Primary,
			FontFamily = null
		};
		return np;
	}
}

/// <summary>
/// 页签里的导航栈：iOS 边缘右滑在根页（栈里只有一页）时会把栈顶弹掉、
/// 留下空白页（首页/文件/AI 页都会白屏）。这里统一关掉页签导航栈的右滑返回，
/// 返回用页面左上角的「‹ 返回」按钮。
/// </summary>
public class SafeNavigationPage : NavigationPage
{
	public SafeNavigationPage(Page root) : base(root)
	{
		try { Pushed += delegate { DisableBackSwipe(); }; } catch { }
		try { Loaded += delegate { DisableBackSwipe(); }; } catch { }
		try { Appearing += delegate { DisableBackSwipe(); }; } catch { }
		try { Popped += delegate { DisableBackSwipe(); }; } catch { }
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		DisableBackSwipe();
		// 布局/转场结束后 UIKit 可能把手势重新打开，延迟再关一次
		try { Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(300), delegate { DisableBackSwipe(); }); } catch { }
	}

	internal static void DisableBackSwipe()
	{
#if IOS
		try
		{
			// 关键：Platform.GetCurrentUIViewController() 在 TabbedPage 里拿到的是
			// TabbedPageViewController（UITabBarController），不是各页签里的
			// UINavigationController；所以要「从上往下」遍历子控制器，找到所有导航栈。
			UIKit.UIWindow win = null;
			try
			{
				foreach (UIKit.UIWindow w in UIKit.UIApplication.SharedApplication.Windows)
				{
					if (w != null && w.IsKeyWindow) { win = w; break; }
				}
				if (win == null)
				{
					foreach (UIKit.UIWindow w in UIKit.UIApplication.SharedApplication.Windows)
					{
						if (w != null) { win = w; break; }
					}
				}
			}
			catch { }
			if (win != null) DisableIn(win.RootViewController, 0);
		}
		catch
		{
		}
#endif
	}

#if IOS
	private static void DisableIn(UIKit.UIViewController vc, int depth)
	{
		if (vc == null || depth > 12) return;
		try
		{
			if (vc is UIKit.UINavigationController nc && nc.InteractivePopGestureRecognizer != null)
			{
				nc.InteractivePopGestureRecognizer.Enabled = false;
				// 再把手势 delegate 换掉：即使 MAUI 之后把 Enabled 改回 true，ShouldBegin 也返回 false
				if (!(nc.InteractivePopGestureRecognizer.Delegate is NoPopGestureDelegate))
					nc.InteractivePopGestureRecognizer.Delegate = new NoPopGestureDelegate();
			}
		}
		catch { }
		try
		{
			foreach (UIKit.UIViewController c in vc.ChildViewControllers) DisableIn(c, depth + 1);
		}
		catch { }
		try
		{
			if (vc.PresentedViewController != null) DisableIn(vc.PresentedViewController, depth + 1);
		}
		catch { }
	}

	private sealed class NoPopGestureDelegate : UIKit.UIGestureRecognizerDelegate
	{
		public override bool ShouldBegin(UIKit.UIGestureRecognizer recognizer)
		{
			return false;
		}
	}
#endif
}
