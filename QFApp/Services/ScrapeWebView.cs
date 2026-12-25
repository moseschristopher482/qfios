#if XBXY_DESKTOP
// 电脑版（XBXY，没有 MAUI）：WebView 取页用不了，这里给同一签名的空壳，
// 让 SourceScraper「用内置浏览器读取」拿不到内容时自动退回普通 HttpClient。
// 手机端不定义 XBXY_DESKTOP，编的是下面 #else 里的真实现，行为不变。
using System;
using System.Threading.Tasks;

namespace QFApp.Services;

public static class ScrapeWebView
{
	/// <summary>桌面版没有 WebView：一律返回 null（上层自动退回普通请求）。</summary>
	public static Task<string> FetchHtmlAsync(string url, TimeSpan timeout)
	{
		return Task.FromResult<string>(null);
	}
}
#else

using System;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;

namespace QFApp.Services;

/// <summary>
/// 用内置浏览器（WebView）打开网页并取回渲染后的 outerHTML。
/// 用途：有些站点只认浏览器（反爬/JS 渲染/需要执行脚本），普通 HttpClient 拿到的是空壳；
/// 规则里打开「用内置浏览器读取」就走这里。失败返回 null，由 SourceScraper 自动退回普通请求。
///
/// 实现：在主线程临时 push 一个 WebView 页面（只有放进窗口才能真正创建 handler 并加载），
/// 加载完用 EvaluateJavaScriptAsync 取 outerHTML，取完立刻 pop；带超时，不会卡死。
/// </summary>
public static class ScrapeWebView
{
	/// <summary>打开 url 并取回 document.documentElement.outerHTML；超时/失败返回 null。</summary>
	public static async Task<string> FetchHtmlAsync(string url, TimeSpan timeout)
	{
		if (string.IsNullOrWhiteSpace(url)) return null;
		// 没有 MAUI 应用上下文（例如命令行测试/桌面）时不要等主线程，直接退回普通请求
		try { if (Microsoft.Maui.Controls.Application.Current == null) return null; } catch { return null; }
		TaskCompletionSource<string> tcs = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
		WebView wv = null;
		ContentPage page = null;
		Page root = null;
		bool pushed = false;
		try
		{
			await MainThread.InvokeOnMainThreadAsync(async delegate
			{
				root = CurrentRootPage();
				if (root == null || root.Navigation == null)
				{
					tcs.TrySetResult(null);
					return;
				}
				wv = new WebView();
				page = new ContentPage { Title = "读取网页", Content = wv };
				wv.Navigated += async delegate (object sender, WebNavigatedEventArgs e)
				{
					try
					{
						// about:blank 之类的中转页不算取到内容，等真正的页面加载完
						if (string.IsNullOrEmpty(e.Url) || e.Url.StartsWith("about:", StringComparison.OrdinalIgnoreCase))
							return;
						// 不依赖 WebNavigationResult 枚举（不同 MAUI 版本命名空间不一样）；
						// 打不开时 EvaluateJavaScriptAsync 会失败/返回空，上层自动退回普通请求。
						string html = await wv.EvaluateJavaScriptAsync("document.documentElement.outerHTML");
						html = Unquote(html);
						if (string.IsNullOrEmpty(html) || html.Length < 100) return;
						tcs.TrySetResult(html);
					}
					catch (Exception ex)
					{
						tcs.TrySetException(ex);
					}
				};
				await root.Navigation.PushModalAsync(page);
				pushed = true;
				wv.Source = new UrlWebViewSource { Url = url };
			});

			Task completed = await Task.WhenAny(tcs.Task, Task.Delay(timeout));
			if (completed != tcs.Task) return null;
			return await tcs.Task;
		}
		catch
		{
			return null;
		}
		finally
		{
			if (pushed && page != null)
			{
				try
				{
					await MainThread.InvokeOnMainThreadAsync(async delegate
					{
						try { await page.Navigation.PopModalAsync(); }
						catch { }
					});
				}
				catch
				{
				}
			}
		}
	}

	private static Page CurrentRootPage()
	{
		try
		{
			Application app = Application.Current;
			if (app == null) return null;
			if (app.Windows != null && app.Windows.Count > 0 && app.Windows[0] != null)
				return app.Windows[0].Page;
		}
		catch
		{
		}
		return null;
	}

	/// <summary>有些平台的 EvaluateJavaScriptAsync 返回的是 JSON 字符串字面量，这里还原成原始 HTML。</summary>
	private static string Unquote(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		string t = s.Trim();
		if (t.Length >= 2 && t[0] == '"' && t[t.Length - 1] == '"')
		{
			try
			{
				string un = JsonSerializer.Deserialize<string>(t);
				if (!string.IsNullOrEmpty(un)) return un;
			}
			catch
			{
			}
		}
		return s;
	}
}

#endif
