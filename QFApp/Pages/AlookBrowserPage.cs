using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 内置浏览器（WKWebView）+ 「抓取当前页」：
///   逛到要抓的页面 → 点「📥 抓取当前页」→ 弹出选择类型（现有类型或新建）→
///   AI 拿当前页 HTML（含登录后的 Cookie）自动配规则、真测试、自动保存到该类型。
///   需要 Alook 的登录/下载等能力时，可点「用 Alook 打开」跳过去；iOS 不允许把 Alook 整个嵌进本 App。
/// </summary>
public sealed class AlookBrowserPage : ContentPage
{
	private static readonly Color Bg = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly Entry _url = new Entry { Placeholder = "输入网址（https://…）", FontSize = 12, ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
	private readonly WebView _web = new WebView { HorizontalOptions = LayoutOptions.Fill, VerticalOptions = LayoutOptions.Fill };
	private readonly Label _status = new Label { Text = "打开页面 → 点「📥 抓取当前页」→ 选类型，AI 自动配规则并保存。", FontSize = 10, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
	private readonly ProgressBar _loadBar = new ProgressBar { Progress = 0, ProgressColor = Color.FromArgb("#2F6BFF"), HeightRequest = 3, IsVisible = false, Margin = new Thickness(0) };
	private CancellationTokenSource _barCts;
	private readonly Button _grabBtn;
	private string _currentUrl = "";
	private bool _started;
	private Grid _root;
	private TaskCompletionSource<string> _pickTcs;
	private bool _grabbing;
	private CancellationTokenSource _grabCts;
	private bool _picking;
	private Grid _pickOverlay;
	// 导航竞态保护：手动输入新网址后，旧页面迟到的 Navigating/Navigated 事件不能再把网址栏改回旧网址
	private string _pendingTarget = "";
	private string _blockedOldUrl = "";
	private DateTime _pendingAtUtc = DateTime.MinValue;

	/// <summary>页面内链接修复（当前页立即生效；新文档由 MauiProgram 的 WKUserScript 兜底）。</summary>
	private const string FixBlankLinksJs = @"(function(){try{var b=document.querySelector('base[target]');if(b)b.setAttribute('target','_self');var els=document.querySelectorAll('a[target],form[target],area[target]');for(var i=0;i<els.length;i++){var t=(els[i].getAttribute('target')||'').toLowerCase();if(t==='_blank'||t==='_new'||t==='_top'||t==='_parent')els[i].setAttribute('target','_self');}try{window.open=function(u){if(u){try{window.location.href=u;}catch(e){}}return window;};}catch(e){}document.addEventListener('click',function(ev){var a=ev.target;while(a&&a.tagName&&a.tagName!=='A')a=a.parentElement;if(a&&a.target&&a.target!=='_self')a.setAttribute('target','_self');},true);}catch(e){}})();";

	public AlookBrowserPage()
	{
		Title = "浏览器";
		BackgroundColor = Bg;
		try
		{
			// 用 iPhone Safari 的 UA（和 Alook/Safari 一致），避免站点按 App WebView 返回更重/更慢的页面
			_web.UserAgent = "Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Mobile/15E148 Safari/604.1";
		}
		catch { }

		// 紧凑布局：不单独占一行标题；网址行 + 工具行 + 状态行 + 网页
		Grid root = new Grid { RowSpacing = 3, Padding = new Thickness(8, 4, 8, 4) };
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });   // 网址
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });   // 工具
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });   // 状态
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });   // 加载进度条
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });   // 网页

		Grid urlRow = new Grid { ColumnSpacing = 4 };
		urlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		urlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		_url.FontSize = 12;
		_url.HeightRequest = 34;
		_url.Margin = new Thickness(0);
		urlRow.Add(_url, 0, 0);
		Button go = new Button { Text = "前往", FontSize = 11.5, HeightRequest = 32, WidthRequest = 46, CornerRadius = 7, Padding = new Thickness(0), BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White };
		go.Clicked += delegate { Navigate(_url.Text); };
		_url.Completed += delegate { Navigate(_url.Text); };
		urlRow.Add(go, 1, 0);
		root.Add(urlRow, 0, 0);

		Grid tools = new Grid { ColumnSpacing = 4 };
		tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		Button back = SmallBtn("◀"); back.Clicked += delegate { try { if (_web.CanGoBack) _web.GoBack(); } catch { } };
		Button fwd = SmallBtn("▶"); fwd.Clicked += delegate { try { if (_web.CanGoForward) _web.GoForward(); } catch { } };
		Button reload = SmallBtn("⟳"); reload.Clicked += delegate { try { _web.Reload(); } catch { } };
		tools.Add(back, 0, 0); tools.Add(fwd, 1, 0); tools.Add(reload, 2, 0);
		Button alook = new Button { Text = "Alook 打开", FontSize = 10.5, HeightRequest = 30, CornerRadius = 7, Padding = new Thickness(7, 0), BackgroundColor = Color.FromArgb("#E7F7EE"), TextColor = Color.FromArgb("#1F7A45") };
		alook.Clicked += async delegate
		{
			try
			{
				string u = (_currentUrl ?? "").Trim();
				if (u.Length == 0) u = (_url.Text ?? "").Trim();
				if (u.Length == 0) { ShowStatus("先输入/打开一个网址。", true); return; }
				bool ok = await Alook.OpenAsync(u);
				ShowStatus(ok ? "✓ 已用 Alook 打开（抓取请在本页操作）" : "打不开 Alook（检查是否安装）", !ok);
			}
			catch (Exception ex) { ShowStatus("打开 Alook 失败：" + ex.Message, true); }
		};
		tools.Add(alook, 3, 0);
		_grabBtn = new Button { Text = "📥 抓取当前页", FontSize = 12, HeightRequest = 32, CornerRadius = 7, Padding = new Thickness(8, 0), BackgroundColor = Color.FromArgb("#1F7A45"), TextColor = Colors.White, HorizontalOptions = LayoutOptions.End };
		_grabBtn.Clicked += async delegate { await GrabCurrentPageAsync(); };
		tools.Add(_grabBtn, 4, 0);
		root.Add(tools, 0, 1);

		_status.FontSize = 10;
		_status.Margin = new Thickness(0);
		root.Add(_status, 0, 2);
		root.Add(_loadBar, 0, 3);
		Border webBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E3E8EF"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 8 },
			Padding = 0,
			Content = _web
		};
		root.Add(webBox, 0, 4);
		_root = root;
		Content = root;

		_web.Navigating += delegate (object s, WebNavigatingEventArgs e)
		{
			try
			{
				if (string.IsNullOrEmpty(e.Url) || !e.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return;
				if (IsStaleOldNav(e.Url)) return;   // 旧页面迟到的加载事件：忽略，别把新填的网址改回旧网址
				AcceptNavUrl(e.Url, false);
				StartLoading();
				ShowStatus("正在加载：" + Shorten(e.Url, 70), false);
			}
			catch { }
		};
		_web.Navigated += delegate (object s, WebNavigatedEventArgs e)
		{
			try
			{
				if (!string.IsNullOrEmpty(e.Url) && e.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase) && IsStaleOldNav(e.Url)) return;
			}
			catch { }
			try { FinishLoading(); } catch { }
			try { _ = _web.EvaluateJavaScriptAsync(FixBlankLinksJs); } catch { }
			try
			{
				if (!string.IsNullOrEmpty(e.Url) && e.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
				{
					AcceptNavUrl(e.Url, true);
					ShowStatus("已打开，点「📥 抓取当前页」选类型即可。", false);
				}
			}
			catch { }
		};
	}

	protected override void OnDisappearing()
	{
		try { _barCts?.Cancel(); _loadBar.IsVisible = false; } catch { }
		// 切走时若类型选择框还开着：取消并移除，防止回来后被透明遮罩挡住点不动
		try { if (_pickTcs != null) _pickTcs.TrySetResult(null); } catch { }
		try { if (_pickOverlay != null) { _root?.Children.Remove(_pickOverlay); _pickOverlay = null; } } catch { }
		base.OnDisappearing();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		try
		{
			if (_started) return;
			_started = true;
			// 只在还没打开过任何页面时才恢复上次网址；已有页面就保持当前页，不自动跳回旧网址
			string last = Preferences.Get("browser_last_url", "") ?? "";
			if (last.Length > 0 && string.IsNullOrEmpty(_currentUrl)) Navigate(last);
		}
		catch { }
	}

	private static Button SmallBtn(string text)
	{
		return new Button { Text = text, FontSize = 12, HeightRequest = 30, WidthRequest = 32, CornerRadius = 7, Padding = new Thickness(0), BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
	}

	private void StartLoading()
	{
		try
		{
			_barCts?.Cancel();
			_barCts = new CancellationTokenSource();
			_loadBar.IsVisible = true;
			_loadBar.Progress = 0.08;
			CancellationToken tok = _barCts.Token;
			_ = AnimateBarAsync(tok);
		}
		catch { }
	}

	private async Task AnimateBarAsync(CancellationToken tok)
	{
		try
		{
			while (!tok.IsCancellationRequested && _loadBar.Progress < 0.9)
			{
				await Task.Delay(220);
				if (tok.IsCancellationRequested) break;
				// 越接近 0.9 走得越慢；等真正 Navigated 再冲到 100%
				_loadBar.Progress = Math.Min(0.9, _loadBar.Progress + (0.9 - _loadBar.Progress) * 0.16 + 0.012);
			}
		}
		catch { }
	}

	private async void FinishLoading()
	{
		try
		{
			_barCts?.Cancel();
			_loadBar.Progress = 1;
			await Task.Delay(240);
			_loadBar.IsVisible = false;
			_loadBar.Progress = 0;
		}
		catch { }
	}

	private void ShowStatus(string text, bool failed)
	{
		try
		{
			_status.Text = text ?? "";
			_status.TextColor = failed ? Color.FromArgb("#FF3B30") : (text != null && text.StartsWith("✓") || text != null && text.StartsWith("✅") ? Color.FromArgb("#34C759") : Color.FromArgb("#2F6BFF"));
		}
		catch { }
	}

	private static string NormUrl(string u)
	{
		u = (u ?? "").Trim();
		int h = u.IndexOf('#');
		if (h >= 0) u = u.Substring(0, h);
		return u.TrimEnd('/');
	}

	/// <summary>这次到达的 URL 是不是「手动跳转前旧页面」迟到的导航事件。</summary>
	private bool IsStaleOldNav(string url)
	{
		try
		{
			if (string.IsNullOrEmpty(url)) return false;
			if (_pendingTarget.Length == 0 || _blockedOldUrl.Length == 0) return false;
			if ((DateTime.UtcNow - _pendingAtUtc).TotalSeconds > 15) return false;
			if (NormUrl(url) == NormUrl(_pendingTarget)) return false;   // 用户就是要回这个网址
			return NormUrl(url) == NormUrl(_blockedOldUrl);
		}
		catch { return false; }
	}

	/// <summary>接受一次导航的 URL：更新网址栏/当前网址；只在用户没在输入时改网址栏（不抢光标）。</summary>
	private void AcceptNavUrl(string url, bool navigated)
	{
		try
		{
			if (string.IsNullOrEmpty(url) || !url.StartsWith("http", StringComparison.OrdinalIgnoreCase)) return;
			_currentUrl = url;
			Preferences.Set("browser_last_url", url);
			bool focused = false;
			try { focused = _url.IsFocused; } catch { }
			if (navigated || !focused)
			{
				try { _url.Text = url; } catch { }
			}
			// 已经到达新目标（或发生了新站内跳转）：解除旧页面保护，之后的正常点击都放行
			if (_blockedOldUrl.Length > 0 && NormUrl(url) != NormUrl(_blockedOldUrl))
			{
				_blockedOldUrl = "";
				_pendingTarget = "";
			}
			else if (_pendingTarget.Length > 0 && NormUrl(url) == NormUrl(_pendingTarget))
			{
				_blockedOldUrl = "";
				_pendingTarget = "";
			}
		}
		catch { }
	}

	private void Navigate(string raw)
	{
		try
		{
			string u = (raw ?? "").Trim();
			if (u.Length == 0) { ShowStatus("先输入网址。", true); return; }
			if (!u.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !u.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				u = "https://" + u;
			string old = _currentUrl ?? "";
			_blockedOldUrl = (old.Length > 0 && NormUrl(old) != NormUrl(u)) ? old : "";
			_pendingTarget = u;
			_pendingAtUtc = DateTime.UtcNow;
			try { _url.Unfocus(); } catch { }   // 收起键盘，避免输入时被页面事件改字
			try { _ = _web.EvaluateJavaScriptAsync("try{window.stop()}catch(e){}"); } catch { }   // 停掉旧页面还没完成的加载
			_currentUrl = u;
			_url.Text = u;
			Preferences.Set("browser_last_url", u);
			ShowStatus("正在加载：" + Shorten(u, 70), false);
			StartLoading();
			_web.Source = new UrlWebViewSource { Url = u };
		}
		catch (Exception ex) { ShowStatus("打开失败：" + ex.Message, true); }
	}

	private static string Shorten(string s, int max)
	{
		s = s ?? "";
		return s.Length <= max ? s : s.Substring(0, max) + "…";
	}

	/// <summary>App 内完整类型选择列表（标准类型 + 现有自定义类型），滚动显示全部，选错还能在抓取时被提示重选。</summary>
	private async Task<string> PickKindAsync()
	{
		// 只列「抓取页/主页里实际存在的类型」：三肖/四肖/五肖内置模式 + 现有抓取源里的类型 + 用户自定义类型；
		// 不再把没在用的标准类型全塞进来。
		List<string> kinds = new List<string>();
		List<string> existing = new List<string>();
		try
		{
			foreach (var info in ScrapeRuleStore.Infos())
			{
				if (info == null || info.Rule == null) continue;
				string k = (info.Rule.Kind ?? "").Trim();
				if (k.Length > 0 && !existing.Contains(k)) existing.Add(k);
			}
		}
		catch { }
		// 抓取页固定有的三肖/四肖/五肖模式（即使暂时没有自定义源也在）
		foreach (string k in new[] { "三肖", "四肖", "五肖" })
			if (!existing.Contains(k)) existing.Add(k);
		// 顺序：优先按抓取页里用户调过的类型顺序（ui.kind_order），其次按现有来源顺序
		try
		{
			string saved = Preferences.Get("ui.kind_order", "") ?? "";
			foreach (string tok in saved.Split('|'))
			{
				string k = (tok ?? "").Trim();
				if (k.Length > 0 && existing.Contains(k) && !kinds.Contains(k)) kinds.Add(k);
			}
		}
		catch { }
		foreach (string k in existing)
			if (!kinds.Contains(k)) kinds.Add(k);
		if (kinds.Count == 0)
			foreach (string k in new[] { "三肖", "四肖", "五肖" }) kinds.Add(k);

		if (_pickTcs != null) return null;   // 已有选择框开着，防止双重点击叠出多个遮罩
		_pickTcs = new TaskCompletionSource<string>();
		if (_root == null) return null;
		Grid overlay = new Grid { BackgroundColor = Color.FromArgb("#99000000") };
		// 关键：要盖满整页（默认只落在第 0 行 → 卡片按钮超出遮罩范围点不到）
		Grid.SetRowSpan(overlay, 5);
		Grid.SetColumnSpan(overlay, 1);
		overlay.ZIndex = 200;
		_pickOverlay = overlay;
		Border card = new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 16 },
			Padding = new Thickness(10, 8, 10, 8),
			WidthRequest = 300,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 4 };
		v.Children.Add(new Label { Text = "抓取当前页 → 存到哪个类型？", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, HorizontalOptions = LayoutOptions.Center });
		v.Children.Add(new Label { Text = "只列出抓取页现有类型；选错会在抓取测试时提示重选。", FontSize = 9.5, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap, HorizontalOptions = LayoutOptions.Center });
		VerticalStackLayout list = new VerticalStackLayout { Spacing = 1 };
		foreach (string k in kinds)
		{
			string captured = k;
			Button b = new Button
			{
				Text = k,
				FontSize = 13.5,
				HeightRequest = 33,
				CornerRadius = 7,
				Padding = new Thickness(6, 0),
				BackgroundColor = Color.FromArgb("#F5F7FA"),
				TextColor = TitleColor,
				HorizontalOptions = LayoutOptions.Fill
			};
			b.Clicked += delegate { try { if (_pickTcs != null) _pickTcs.TrySetResult(captured); } catch { } };
			list.Children.Add(b);
		}
		ScrollView sv = new ScrollView { Content = list, MaximumHeightRequest = 330 };
		v.Children.Add(sv);
		Grid pickBtns = new Grid { ColumnSpacing = 6 };
		pickBtns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		pickBtns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		Button newBtn = new Button { Text = "＋ 新建类型…", FontSize = 12.5, HeightRequest = 34, CornerRadius = 7, Padding = new Thickness(4, 0), BackgroundColor = Color.FromArgb("#E7F7EE"), TextColor = Color.FromArgb("#1F7A45") };
		newBtn.Clicked += delegate { try { if (_pickTcs != null) _pickTcs.TrySetResult("__new__"); } catch { } };
		Button cancel = new Button { Text = "取消", FontSize = 12.5, HeightRequest = 34, CornerRadius = 7, Padding = new Thickness(4, 0), BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
		cancel.Clicked += delegate { try { if (_pickTcs != null) _pickTcs.TrySetResult(null); } catch { } };
		pickBtns.Add(newBtn, 0, 0);
		pickBtns.Add(cancel, 1, 0);
		v.Children.Add(pickBtns);
		card.Content = v;
		overlay.Children.Add(card);
		_root.Children.Add(overlay);
		string result = null;
		try { result = await _pickTcs.Task; } catch { }
		try { _root.Children.Remove(overlay); } catch { }
		if (ReferenceEquals(_pickOverlay, overlay)) _pickOverlay = null;
		_pickTcs = null;
		return result;
	}

	/// <summary>按用户选/建的类型，拼一句「要抓什么」给 AI 代理。</summary>
	private static string WantForKind(string kind, string url)
	{
		string k = kind ?? "";
		if (k.Contains("36码") || k.Contains("三十六码") || k.Contains("36个"))
			return "抓这个页面每期的 36 个具体号码（是具体号码，不是期号，也不是抓 36 期）";
		if (k.Contains("七尾") || k.Contains("尾"))
			return "抓这个页面每期的尾数（" + k + "，具体尾数，不是期号）";
		if (k.Contains("肖"))
			return "抓这个页面每期「" + k + "」的具体生肖（不是期号）";
		return "抓这个页面每期「" + k + "」的具体号码/内容（不是期号）";
	}

	private async Task GrabCurrentPageAsync()
	{
		// 抓取进行中再点按钮 = 手动停止（按钮此时显示「⏹ 停止」）
		if (_grabbing)
		{
			try { _grabCts?.Cancel(); ShowStatus("⏹ 正在停止抓取…", false); } catch { }
			return;
		}
		try
		{
			string url = (_currentUrl ?? "").Trim();
			if (url.Length == 0) url = (_url.Text ?? "").Trim();
			if (url.Length == 0 || !url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
			{
				ShowStatus("先在浏览器里打开要抓的页面（网址要 http/https）。", true);
				return;
			}
			if (ScrapeRuleAi.ApiKey.Length == 0)
			{
				ShowStatus("还没有填 DeepSeek API Key：先到「AI」页面填好，再回来点抓取当前页。", true);
				await DisplayAlert("还没配 Key", "抓取当前页要用 AI 配规则：请先到「AI」页面填写 DeepSeek API Key（抓取页/浏览器共用同一个 Key）。", "好");
				return;
			}

			// 1) 弹出完整的类型选择列表（App 内滚动列表，不会像系统 ActionSheet 那样显示不全）
			if (_picking || _pickTcs != null) return;   // 正在选类型时重复点「抓取当前页」不叠加弹层
			_picking = true;
			string pick;
			try { pick = await PickKindAsync(); }
			finally { _picking = false; }
			if (pick == null) return;
			string kind = pick;
			if (pick == "__new__")
			{
				kind = await DisplayPromptAsync("新建类型", "类型名称（如 36码 / 七尾 / 一肖 / 平特一肖 / 合数）", "开始抓取", "取消", "", -1, Keyboard.Text);
				kind = (kind ?? "").Trim();
				if (kind.Length == 0) return;
			}

			// 2) 取当前页 HTML + Cookie（用浏览器已渲染、已登录的页面，AI 不用再猜）
			string html = "";
			try
			{
				// 等页面把 JS 内容/异步号码渲染出来再取，取两次用更长的（有些站点晚一点才出内容）
				await Task.Delay(700);
				html = await _web.EvaluateJavaScriptAsync("document.documentElement.outerHTML") ?? "";
				await Task.Delay(500);
				string h2 = await _web.EvaluateJavaScriptAsync("document.documentElement.outerHTML") ?? "";
				if (h2 != null && h2 != "null" && h2.Length > html.Length) html = h2;
			}
			catch { }
			if (html == "null") html = "";
			string cookies = "";
			try { cookies = await _web.EvaluateJavaScriptAsync("document.cookie") ?? ""; } catch { }
			if (cookies == "null") cookies = "";
			if (html.Length > 220000) html = html.Substring(0, 220000);

			// 3) 这个网址如果已经有抓取源 → 直接替换它的规则；否则新建
			string replaceKey = "";
			try
			{
				var exist = ScrapeAgent.FindSourceInfo(url, kind);
				if (exist != null && exist.Rule != null) replaceKey = exist.Rule.Id;
			}
			catch { }

			_grabbing = true;
			_grabCts = new CancellationTokenSource();
			_grabBtn.Text = "⏹ 停止";
			_grabBtn.BackgroundColor = Color.FromArgb("#C62828");
			_grabBtn.IsEnabled = true;
			string want = WantForKind(kind, url);
			string autoFb = "";
			ScrapeAgent.AgentResult ar = null;
			string lastErr = "";
			string tip = "";
			// 全自动：没成功就自动换思路继续，不弹失败框、不等用户点；最多 3 轮大尝试 × 每轮 25 步
			for (int attempt = 1; attempt <= 3; attempt++)
			{
				// 每次都重新取一次当前页（晚渲染的号码可能这时才出来）
				try
				{
					await Task.Delay(attempt == 1 ? 500 : 1200);
					string h1 = await _web.EvaluateJavaScriptAsync("document.documentElement.outerHTML") ?? "";
					await Task.Delay(400);
					string h2 = await _web.EvaluateJavaScriptAsync("document.documentElement.outerHTML") ?? "";
					if (h2 != null && h2 != "null" && h2.Length > h1.Length) h1 = h2;
					if (h1 == "null") h1 = "";
					if (h1.Length > 0) html = h1;
					string ck = await _web.EvaluateJavaScriptAsync("document.cookie") ?? "";
					if (ck != "null" && ck.Length > 0) cookies = ck;
				}
				catch { }
				if (html.Length > 220000) html = html.Substring(0, 220000);
				ShowStatus("AI 自动抓取中（第 " + attempt + "/3 轮）：看当前页 → 写规则 → 真测试 → 自改 → 测通自动保存…", false);
				Progress<string> prog = new Progress<string>(delegate (string s) { try { ShowStatus(s ?? "", false); } catch { } });
				ScrapeAgent agent = new ScrapeAgent();
				if (_grabCts != null && _grabCts.IsCancellationRequested) break;
				ar = await agent.RunAsync(url, want, kind, replaceKey, autoFb, prog, _grabCts != null ? _grabCts.Token : CancellationToken.None, html, cookies, "");
				if (ar != null && ar.Ok && ar.Saved) break;
				lastErr = ar != null && !string.IsNullOrEmpty(ar.Error) ? ar.Error : "AI 没配成功";
				if (lastErr.Contains("API Key") || lastErr.Contains("401") || lastErr.Contains("402") || lastErr.Contains("额度") || lastErr.Contains("已中断")) break;
				autoFb = "上一次自动尝试失败：" + (lastErr.Length > 700 ? lastErr.Substring(0, 700) : lastErr) + "\n请换完全不同的思路（换 ContentPattern / 换 ItemPattern / 去掉截取 / 注意 iframe、JS、换行；36码多行只匹配一行号码），继续 get_html→test_rule→改，直到通过并 save_rule。";
			}
			if (_grabCts != null && _grabCts.IsCancellationRequested)
			{
				ShowStatus("⏹ 已停止抓取（可随时再点「📥 抓取当前页」重新开始）。", false);
				return;
			}
			if (ar != null && ar.Ok && ar.Saved)
			{
				ShowStatus("✅ " + (ar.Summary ?? ""), false);
				string k2 = ar.Rule != null ? ar.Rule.Kind : kind;
				await DisplayAlert("抓取成功", (ar.Summary ?? "") + "\n\n已保存为抓取源：到「在线抓取统计」切到「" + k2 + "」就能抓这一页了。", "好");
			}
			else
			{
				string err = lastErr.Length > 0 ? lastErr : "AI 没配成功";
				ShowStatus("❌ 自动尝试 3 轮仍未成功：" + err, true);
				if (html.Length < 1500) tip += "\n当前页面 HTML 很短（" + html.Length + " 字符）：内容可能是 JS 延迟加载/在 iframe 里，等页面完全显示后再点「抓取当前页」，或把网页源码粘到抓取源 AI 的「粘贴网页源码」。";
				else if (html.IndexOf("<iframe", StringComparison.OrdinalIgnoreCase) >= 0) tip += "\n当前页面含 iframe：已自动尝试读取 iframe 内容；如仍失败，点「用 Alook 打开」后复制 iframe 的网址，回到浏览器打开那个地址再抓。";
				if (err.Contains("类型可能选错"))
				{
					bool reselect = await DisplayAlert("类型可能选错了", err + "\n\n要重新选择类型吗？", "重新选择类型", "先不选");
					if (reselect)
					{
						await GrabCurrentPageAsync();
					}
					return;
				}
				await DisplayAlert("自动尝试 3 轮还没成功", err + "\n\n" + tip + "\n\n可以再点一次「抓取当前页」，它会继续自动换思路试。", "好");
			}
		}
		catch (Exception ex)
		{
			ShowStatus("❌ 抓取当前页出错：" + ex.GetType().Name + "：" + ex.Message, true);
		}
		finally
		{
			try
			{
				_grabbing = false;
				try { _grabCts?.Dispose(); } catch { }
				_grabCts = null;
				_grabBtn.Text = "📥 抓取当前页";
				_grabBtn.BackgroundColor = Color.FromArgb("#1F7A45");
				_grabBtn.IsEnabled = true;
			}
			catch { }
		}
	}
}