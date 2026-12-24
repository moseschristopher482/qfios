using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;

namespace QFApp.Pages;

/// <summary>
/// 网页自动点击：App 内置浏览器（WKWebView）打开网站，登录一次后状态保留；
/// 复制号码（01~49 / 5尾 / 生肖 / 红波等）后，自动在网页里点对应的按钮。
/// iOS 不允许 App 控制 Safari 等别的 App，所以必须在 App 内置浏览器里点。
/// </summary>
public sealed class WebClickPage : ContentPage
{
	private static readonly Color TitleColor = Color.FromArgb("#142535");
	private static readonly Color SubColor = Color.FromArgb("#6B7A8A");
	private static readonly Color PageColor = Color.FromArgb("#F6F8FA");

	private readonly Entry _url = new Entry
	{
		Placeholder = "输入网址，例如 https://...",
		FontSize = 13,
		ClearButtonVisibility = ClearButtonVisibility.WhileEditing,
		BackgroundColor = Colors.White
	};
	private readonly WebView _web = new WebView { BackgroundColor = Colors.White, HorizontalOptions = LayoutOptions.Fill, VerticalOptions = LayoutOptions.Fill };
	private readonly Label _status = new Label { Text = "", FontSize = 11, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
	private readonly Switch _auto = new Switch { IsToggled = true, VerticalOptions = LayoutOptions.Center };
	private Button _backBtn;
	private bool _busy;
	private bool _loaded;
	private string _lastClip = "";
	private bool _subscribed;
	private Microsoft.Maui.Dispatching.IDispatcherTimer _loginTimer;
	private string _loginHost = "";
	private string _lastSavedUser = "";
	private string _lastSavedPass = "";
	private bool _loginTickBusy;
	private bool _autofillTried;

	public WebClickPage()
	{
		Title = "内置浏览器";
		BackgroundColor = PageColor;

		Grid root = new Grid
		{
			RowSpacing = 6,
			Padding = new Thickness(12, 8, 12, 10),
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Star }
			}
		};

		// 顶部：返回 + 标题 + 刷新
		Grid head = new Grid { ColumnSpacing = 8 };
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button back = new Button
		{
			Text = "← 返回", FontSize = 13, HeightRequest = 32, Padding = new Thickness(10, 0),
			CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor
		};
		back.Clicked += async delegate { try { await Navigation.PopAsync(); } catch { try { await Navigation.PopModalAsync(); } catch { } } };
		_backBtn = back;
		head.Add(back, 0, 0);
		head.Add(new Label { Text = "🌐 内置浏览器", FontSize = 16, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 1, 0);
		Button reload = new Button
		{
			Text = "⟳", FontSize = 16, HeightRequest = 32, WidthRequest = 38, Padding = new Thickness(0),
			CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor
		};
		reload.Clicked += delegate { try { _web.Reload(); } catch { } };
		head.Add(reload, 2, 0);
		root.Add(head, 0, 0);

		// 网址行
		Grid urlRow = new Grid { ColumnSpacing = 4 };
		urlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		urlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		urlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		urlRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button webBack = new Button { Text = "‹", FontSize = 20, HeightRequest = 36, WidthRequest = 32, Padding = new Thickness(0), CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
		webBack.Clicked += delegate { try { if (_web.CanGoBack) _web.GoBack(); } catch { } };
		urlRow.Add(webBack, 0, 0);
		Button webFwd = new Button { Text = "›", FontSize = 20, HeightRequest = 36, WidthRequest = 32, Padding = new Thickness(0), CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
		webFwd.Clicked += delegate { try { if (_web.CanGoForward) _web.GoForward(); } catch { } };
		urlRow.Add(webFwd, 1, 0);
		_url.Text = Preferences.Get("webclick_url", "");
		urlRow.Add(_url, 2, 0);
		Button open = new Button
		{
			Text = "打开", FontSize = 13, HeightRequest = 36, WidthRequest = 52, Padding = new Thickness(0),
			CornerRadius = 8, BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White
		};
		open.Clicked += async delegate { await OpenUrlAsync(); };
		urlRow.Add(open, 3, 0);
		root.Add(urlRow, 0, 1);

		// 操作行：读取剪贴板并点击 + 自动开关
		Grid actRow = new Grid { ColumnSpacing = 6 };
		actRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		actRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		actRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button pasteClick = new Button
		{
			Text = "📋 读取剪贴板并点击", FontSize = 13, HeightRequest = 36, Padding = new Thickness(10, 0),
			CornerRadius = 8, BackgroundColor = Color.FromArgb("#E7F7EE"), TextColor = Color.FromArgb("#1F7A45")
		};
		pasteClick.Clicked += async delegate { await CheckClipboardAndClickAsync(true); };
		actRow.Add(pasteClick, 0, 0);
		actRow.Add(_auto, 1, 0);
		actRow.Add(new Label { Text = "复制后自动点", FontSize = 11, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 2, 0);
		root.Add(actRow, 0, 2);

		root.Add(_status, 0, 3);

		// 说明
		Label tip = new Label
		{
			Text = "用法：① 输入网址并打开，需要登录就先登录（登录状态会保留）；② 登录时输入一次账号密码，App 会自动记住到本机钥匙串，下次打开登录页自动填入（不上传）；③ 在 App 复制号码，例如 01 02 03、5尾、鼠 牛；④ 开着「复制后自动点」，复制后会自动点网页里对应按钮；也可以点上面按钮手动点。\n首次读取剪贴板会弹「允许粘贴」，点允许即可。本工具只点号码，不点确认/投注。",
			FontSize = 10,
			TextColor = SubColor,
			LineBreakMode = LineBreakMode.WordWrap
		};
		// 用户要求：这段「用法/首次读取剪贴板…」长说明不显示
		tip.IsVisible = false;

		Button clearPw = new Button
		{
			Text = "清除本机已保存的登录密码", FontSize = 10, HeightRequest = 26, Padding = new Thickness(6, 0),
			CornerRadius = 6, BackgroundColor = Colors.Transparent, TextColor = SubColor, HorizontalOptions = LayoutOptions.Start
		};
		clearPw.Clicked += async delegate
		{
			try
			{
				string h = GetHost();
				if (h.Length > 0)
				{
					SecureStorage.Default.Remove("webclick_pw_" + h);
					Preferences.Remove("webclick_user_" + h);
				}
				_lastSavedPass = ""; _lastSavedUser = "";
				SetStatus(h.Length > 0 ? "已清除 " + h + " 的本机保存密码" : "已清除本机保存的密码");
				await Task.CompletedTask;
			}
			catch (Exception ex) { SetStatus("清除失败：" + ex.Message); }
		};
		root.Add(clearPw, 0, 5);

		// 内置浏览器
		Border webBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 10 },
			Padding = new Thickness(1),
			Content = _web
		};
		root.Add(webBox, 0, 6);

		_web.Navigated += delegate (object s, WebNavigatedEventArgs e)
		{
			try
			{
				if (!string.IsNullOrEmpty(e.Url) && e.Url.StartsWith("http", StringComparison.OrdinalIgnoreCase))
				{
					_url.Text = e.Url;
					Preferences.Set("webclick_url", e.Url);
				}
				_loaded = e.Result == WebNavigationResult.Success || e.Result == WebNavigationResult.Timeout;
				_loginHost = GetHost(e.Url);
				_autofillTried = false;
				SetStatus(e.Result == WebNavigationResult.Success ? "网页已打开。登录后复制号码即可自动点。" : ("网页打开：" + e.Result));
				if (e.Result == WebNavigationResult.Success)
				{
					_ = Task.Run(async delegate
					{
						try { await Task.Delay(900); await MainThread.InvokeOnMainThreadAsync(async delegate { await TryAutoFillAsync(); }); } catch { }
					});
				}
			}
			catch { }
		};
		_web.Navigating += delegate { SetStatus("正在打开网页…"); };

		_auto.IsToggled = Preferences.Get("webclick_auto", true);
		_auto.Toggled += delegate { try { Preferences.Set("webclick_auto", _auto.IsToggled); } catch { } };

		Content = root;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		try
		{
			// 作为底部页签根页时不需要「返回」按钮
			try { _backBtn.IsVisible = Navigation != null && Navigation.NavigationStack != null && Navigation.NavigationStack.Count > 1; } catch { }
			if (!_subscribed)
			{
				try { Clipboard.Default.ClipboardContentChanged += OnClipboardChanged; _subscribed = true; } catch { }
			}
			string saved = Preferences.Get("webclick_url", "");
			if (!_loaded && !string.IsNullOrEmpty(saved) && string.IsNullOrEmpty(_url.Text))
			{
				_url.Text = saved;
				await OpenUrlAsync();
			}
			// 进入页面时剪贴板里已经有号码（刚复制完就进来）→ 自动点一次
			if (_auto.IsToggled) await Task.Delay(400);
			if (_auto.IsToggled) await CheckClipboardAndClickAsync(false);
			StartLoginWatch();
		}
		catch { }
	}

	protected override void OnDisappearing()
	{
		try
		{
			if (_subscribed)
			{
				try { Clipboard.Default.ClipboardContentChanged -= OnClipboardChanged; } catch { }
				_subscribed = false;
			}
			try { if (_loginTimer != null) { _loginTimer.Stop(); _loginTimer = null; } } catch { }
		}
		catch { }
		base.OnDisappearing();
	}

	private string GetHost(string url = null)
	{
		try
		{
			string u = url;
			if (string.IsNullOrEmpty(u))
			{
				try { u = _web.Source is UrlWebViewSource us ? us.Url : null; } catch { }
			}
			if (string.IsNullOrEmpty(u))
			{
				try { u = _url.Text; } catch { }
			}
			if (string.IsNullOrEmpty(u)) return "";
			if (!u.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !u.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) u = "https://" + u;
			return new Uri(u).Host.ToLowerInvariant();
		}
		catch { return ""; }
	}

	/// <summary>每 900ms 看一次登录框：用户输入账号密码后自动存进本机钥匙串；登录页出现时自动填入。</summary>
	private void StartLoginWatch()
	{
		try
		{
			if (_loginTimer != null) { _loginTimer.Stop(); _loginTimer = null; }
			_loginTimer = Dispatcher.CreateTimer();
			_loginTimer.Interval = TimeSpan.FromMilliseconds(900);
			_loginTimer.Tick += async delegate { try { await WatchLoginAsync(); } catch { } };
			_loginTimer.Start();
		}
		catch { }
	}

	private async Task WatchLoginAsync()
	{
		if (_loginTickBusy || _busy || !_loaded) return;
		_loginTickBusy = true;
		try
		{
			string raw = await _web.EvaluateJavaScriptAsync(ReadLoginScript);
			LoginForm f = ParseLoginForm(raw);
			if (f == null || !f.Login) return;
			string host = f.Host.Length > 0 ? f.Host : GetHost();
			if (host.Length == 0) return;
			bool empty = f.Pass.Length == 0 && f.User.Length == 0;
			if (empty)
			{
				if (!_autofillTried) { _autofillTried = true; await TryAutoFillAsync(); }
				return;
			}
			if (f.Pass.Length > 0 && (f.Pass != _lastSavedPass || f.User != _lastSavedUser))
			{
				_lastSavedPass = f.Pass;
				_lastSavedUser = f.User;
				try
				{
					await SecureStorage.Default.SetAsync("webclick_pw_" + host, f.Pass);
					if (f.User.Length > 0) Preferences.Set("webclick_user_" + host, f.User);
					SetStatus("✓ 已自动记住登录密码（只存本机钥匙串，不上传）");
				}
				catch (Exception ex)
				{
					SetStatus("记住密码失败：" + ex.Message);
				}
			}
		}
		catch { }
		finally
		{
			_loginTickBusy = false;
		}
	}

	private async Task TryAutoFillAsync()
	{
		try
		{
			string host = GetHost();
			if (host.Length == 0) return;
			string pw = await SecureStorage.Default.GetAsync("webclick_pw_" + host);
			string user = Preferences.Get("webclick_user_" + host, "");
			if (string.IsNullOrEmpty(pw)) return;
			string script = "(function(u,p){" +
				"var pw=document.querySelector('input[type=password]');" +
				"if(!pw) return JSON.stringify({filled:false});" +
				"var form=pw.closest('form')||document;" +
				"var us=form.querySelector('input[type=text],input[type=email],input[type=tel],input[autocomplete=username]');" +
				"function set(el,val){ if(!el||!val||el.value) return; try { var d=Object.getOwnPropertyDescriptor(HTMLInputElement.prototype,'value'); if(d&&d.set) d.set.call(el,val); else el.value=val; } catch(e){ try{el.value=val;}catch(e2){} } try{ el.dispatchEvent(new Event('input',{bubbles:true})); el.dispatchEvent(new Event('change',{bubbles:true})); }catch(e){} }" +
				"set(us,u); set(pw,p);" +
				"return JSON.stringify({filled:true, hasUser:!!us});" +
				"})(" + JsonSerializer.Serialize(user) + "," + JsonSerializer.Serialize(pw) + ")";
			string raw = await _web.EvaluateJavaScriptAsync(script);
			string s = (raw ?? "").Trim();
			if (s.Length >= 2 && s[0] == '"' && s[s.Length - 1] == '"') { try { s = JsonSerializer.Deserialize<string>(s) ?? s; } catch { } }
			if (s.Contains("\"filled\":true") || s.Contains("filled\":true"))
			{
				_lastSavedUser = user; _lastSavedPass = pw;
				SetStatus("✓ 已自动填入保存的账号密码，点登录即可");
			}
		}
		catch { }
	}

	private sealed class LoginForm
	{
		public bool Login;
		public string User = "";
		public string Pass = "";
		public string Host = "";
	}

	private static LoginForm ParseLoginForm(string raw)
	{
		try
		{
			string s = (raw ?? "").Trim();
			if (s.Length >= 2 && s[0] == '"' && s[s.Length - 1] == '"') { try { s = JsonSerializer.Deserialize<string>(s) ?? s; } catch { } }
			s = s.Trim();
			if (!s.StartsWith("{")) return null;
			using JsonDocument doc = JsonDocument.Parse(s);
			LoginForm f = new LoginForm();
			JsonElement e;
			if (doc.RootElement.TryGetProperty("login", out e)) f.Login = e.ValueKind == JsonValueKind.True || (e.ValueKind == JsonValueKind.String && e.GetString() == "true");
			if (doc.RootElement.TryGetProperty("user", out e) && e.ValueKind == JsonValueKind.String) f.User = e.GetString() ?? "";
			if (doc.RootElement.TryGetProperty("pass", out e) && e.ValueKind == JsonValueKind.String) f.Pass = e.GetString() ?? "";
			if (doc.RootElement.TryGetProperty("host", out e) && e.ValueKind == JsonValueKind.String) f.Host = (e.GetString() ?? "").ToLowerInvariant();
			return f;
		}
		catch { return null; }
	}

	private const string ReadLoginScript = """
(function(){
  try{
    var p=document.querySelector('input[type=password]');
    if(!p) return JSON.stringify({login:false});
    var form=p.closest('form')||document;
    var us=form.querySelector('input[type=text],input[type=email],input[type=tel],input[autocomplete=username],input[name*="user" i],input[name*="account" i],input[id*="user" i],input[id*="account" i]');
    return JSON.stringify({login:true, user:us?us.value:'', pass:p.value, host:(location.host||'').toLowerCase()});
  }catch(e){ return JSON.stringify({login:false}); }
})()
""";

	private void OnClipboardChanged(object sender, EventArgs e)
	{
		try
		{
			if (!_auto.IsToggled) return;
			MainThread.BeginInvokeOnMainThread(async delegate { await CheckClipboardAndClickAsync(false); });
		}
		catch { }
	}

	private void SetStatus(string text)
	{
		try { _status.Text = text ?? ""; } catch { }
	}

	private async Task OpenUrlAsync()
	{
		try
		{
			string u = (_url.Text ?? "").Trim();
			if (u.Length == 0) { SetStatus("先输入网址"); return; }
			if (!u.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !u.StartsWith("https://", StringComparison.OrdinalIgnoreCase)) u = "https://" + u;
			_url.Text = u;
			Preferences.Set("webclick_url", u);
			_loaded = false;
			SetStatus("正在打开网页…");
			_web.Source = new UrlWebViewSource { Url = u };
			await Task.CompletedTask;
		}
		catch (Exception ex)
		{
			SetStatus("打开失败：" + ex.Message);
		}
	}

	/// <summary>读取剪贴板 → 识别号码/尾数/生肖 → 在网页里逐个点击。</summary>
	private async Task CheckClipboardAndClickAsync(bool manual)
	{
		if (_busy) return;
		_busy = true;
		try
		{
			string text = "";
			try { text = await Clipboard.Default.GetTextAsync() ?? ""; } catch (Exception ex) { if (manual) SetStatus("读取剪贴板失败：" + ex.Message); return; }
			if (text.Trim().Length == 0)
			{
				if (manual) SetStatus("剪贴板是空的，先复制号码");
				return;
			}
			if (!manual)
			{
				if (text == _lastClip) return;
				_lastClip = text;
			}
			List<WebToken> tokens = ParseTokens(text);
			if (tokens.Count == 0)
			{
				if (manual) SetStatus("剪贴板里没识别到号码（支持：01~49、5尾、鼠牛…、红波/蓝波/绿波）");
				return;
			}
			if (!_loaded)
			{
				if (manual) SetStatus("网页还没打开；先输入网址并打开（需要登录就先登录）");
				return;
			}

			SetStatus("识别到：" + TokensText(tokens) + "，正在网页里点击…");
			string raw = await _web.EvaluateJavaScriptAsync(BuildClickScript(tokens));
			ClickResult res = ParseClickResult(raw);
			if (res == null)
			{
				SetStatus("点击脚本没有返回结果；可以点「读取剪贴板并点击」再试");
				return;
			}
			StringBuilder sb = new StringBuilder();
			if (res.Clicked.Count > 0) sb.Append("✓ 已点击：").Append(string.Join("、", res.Clicked.ToArray()));
			if (res.Missing.Count > 0)
			{
				if (sb.Length > 0) sb.Append("　");
				sb.Append("⚠ 网页没找到：").Append(string.Join("、", res.Missing.ToArray()));
			}
			if (sb.Length == 0) sb.Append("网页里没找到这些号码按钮；把登录后的号码区截图发我，我按页面调整识别");
			SetStatus(sb.ToString());
		}
		catch (Exception ex)
		{
			SetStatus("点击失败：" + ex.Message);
		}
		finally
		{
			_busy = false;
		}
	}

	private static string TokensText(List<WebToken> tokens)
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < tokens.Count; i++)
		{
			if (i > 0) sb.Append(' ');
			sb.Append(tokens[i].Text);
		}
		return sb.ToString();
	}

	private static string BuildClickScript(List<WebToken> tokens)
	{
		List<object> arr = new List<object>();
		foreach (WebToken t in tokens) arr.Add(new { text = t.Text, kind = t.Kind });
		string json = JsonSerializer.Serialize(arr);
		string js = """
(function(tokens, expandTail){
  function norm(s){ return (s||'').replace(/\s+/g,'').replace(/[号]/g,'').trim(); }
  function allDocs(){
    var docs=[document];
    try {
      var fs=document.querySelectorAll('iframe');
      for(var i=0;i<fs.length;i++){ try{ if(fs[i].contentDocument) docs.push(fs[i].contentDocument); }catch(e){} }
    } catch(e){}
    return docs;
  }
  function visible(el){
    try {
      var r=el.getBoundingClientRect();
      if(r.width<5 || r.height<5) return false;
      var cs=getComputedStyle(el);
      if(cs.display==='none' || cs.visibility==='hidden' || parseFloat(cs.opacity||'1')<0.05) return false;
      return true;
    } catch(e){ return false; }
  }
  function score(el){
    var s=0; var tag=(el.tagName||'').toLowerCase();
    if(tag==='button'||tag==='a'||tag==='label'||tag==='input') s+=40;
    try { if(el.getAttribute('role')==='button') s+=35; } catch(e){}
    try { if(el.hasAttribute('onclick')) s+=20; } catch(e){}
    var cur=el; for(var k=0;k<4 && cur;k++){
      try { if(getComputedStyle(cur).cursor==='pointer'){ s+=25; break; } } catch(e){}
      cur=cur.parentElement;
    }
    var cls=((el.className && el.className.toString())||'')+' '+((el.id)||'');
    if(/(btn|button|num|ball|item|cell|chip|select|option|码|号)/i.test(cls)) s+=20;
    var kids=0; try { kids=el.querySelectorAll('*').length; } catch(e){}
    if(kids===0) s+=15; else if(kids<=2) s+=5;
    try {
      var r=el.getBoundingClientRect();
      if(r.width<=100 && r.height<=90) s+=15;
      if(r.width>240 || r.height>130) s-=40;
    } catch(e){}
    try { if(el.closest && el.closest('header,nav')) s-=10; } catch(e){}
    return s;
  }
  function find(token){
    var numeric = token.kind === 'num';
    var wants = numeric ? [token.text, String(parseInt(token.text,10))] : [token.text];
    var best=null;
    var docs=allDocs();
    for(var di=0; di<docs.length; di++){
      var nodes; try { nodes=docs[di].querySelectorAll('body *'); } catch(e){ continue; }
      for(var i=0;i<nodes.length;i++){
        var el=nodes[i];
        if(el.children && el.children.length>2) continue;
        var txt=''; try { txt=norm(el.innerText!==undefined?el.innerText:el.textContent); } catch(e){ continue; }
        if(!txt || txt.length>8 || wants.indexOf(txt)<0) continue;
        if(!visible(el)) continue;
        var sc=score(el);
        if(!best || sc>best.sc) best={el:el, sc:sc, tag:el.tagName};
      }
    }
    return best;
  }
  var clicked=[], missing=[];
  for(var ti=0; ti<tokens.length; ti++){
    var t=tokens[ti];
    var hit=find(t);
    if(!hit && t.kind==='tail' && expandTail){
      var d=parseInt(t.text,10);
      var start=(d===0?10:d);
      var any=false;
      for(var n=start; n<=49; n+=10){
        var t2={text:(n<10?'0':'')+n, kind:'num'};
        var h=find(t2);
        if(h){ try { h.el.click(); clicked.push(t2.text); any=true; } catch(e){} }
      }
      if(any) continue;
    }
    if(hit){ try { hit.el.click(); clicked.push(t.text); } catch(e){ missing.push(t.text); } }
    else missing.push(t.text);
  }
  return JSON.stringify({clicked:clicked, missing:missing});
})
""";
		return js + "(" + json + ", true)";
	}

	private static ClickResult ParseClickResult(string raw)
	{
		try
		{
			string s = (raw ?? "").Trim();
			if (s.Length >= 2 && s[0] == '"' && s[s.Length - 1] == '"')
			{
				try { s = JsonSerializer.Deserialize<string>(s) ?? s; } catch { }
			}
			s = s.Trim();
			if (!s.StartsWith("{")) return null;
			using JsonDocument doc = JsonDocument.Parse(s);
			ClickResult r = new ClickResult();
			JsonElement e;
			if (doc.RootElement.TryGetProperty("clicked", out e) && e.ValueKind == JsonValueKind.Array)
				foreach (JsonElement x in e.EnumerateArray()) { string v = x.GetString(); if (!string.IsNullOrEmpty(v)) r.Clicked.Add(v); }
			if (doc.RootElement.TryGetProperty("missing", out e) && e.ValueKind == JsonValueKind.Array)
				foreach (JsonElement x in e.EnumerateArray()) { string v = x.GetString(); if (!string.IsNullOrEmpty(v)) r.Missing.Add(v); }
			return r;
		}
		catch
		{
			return null;
		}
	}

	private sealed class ClickResult
	{
		public readonly List<string> Clicked = new List<string>();
		public readonly List<string> Missing = new List<string>();
	}

	private sealed class WebToken
	{
		public string Text = "";
		public string Kind = "num";
	}

	/// <summary>从剪贴板文本里识别：01~49 号码、5尾、鼠牛…生肖、红波/蓝波/绿波、0~9头。</summary>
	private static List<WebToken> ParseTokens(string text)
	{
		List<WebToken> list = new List<WebToken>();
		HashSet<string> seen = new HashSet<string>();
		Action<string, string> add = delegate (string t, string k)
		{
			if (string.IsNullOrEmpty(t)) return;
			if (seen.Add(k + ":" + t)) list.Add(new WebToken { Text = t, Kind = k });
		};
		string s = text ?? "";
		// 去掉日期、期号、时间、码数/次数/百分比等，避免把年份期号当号码
		s = Regex.Replace(s, @"\d{4}\s*[-/年]\s*\d{1,2}\s*[-/月]\s*\d{1,2}\s*日?", " ");
		s = Regex.Replace(s, @"\d{4,12}\s*期", " ");
		s = Regex.Replace(s, @"\d{1,2}\s*[:：]\s*\d{2}(?::\d{2})?", " ");
		s = Regex.Replace(s, @"[（(]\s*\d+\s*(?:码|个|次)?\s*[）)]", " ");
		s = Regex.Replace(s, @"\d+\s*(?:次|码|个|%|元|倍|期|年|月|日|时|分|秒)", " ");
		// 尾数
		foreach (Match m in Regex.Matches(s, @"([0-9])\s*尾")) add(m.Groups[1].Value + "尾", "tail");
		s = Regex.Replace(s, @"([0-9])\s*尾", " ");
		// 头数
		foreach (Match m in Regex.Matches(s, @"([0-9])\s*头")) add(m.Groups[1].Value + "头", "head");
		s = Regex.Replace(s, @"([0-9])\s*头", " ");
		// 波色
		foreach (Match m in Regex.Matches(s, @"(红波|蓝波|绿波)")) add(m.Groups[1].Value, "color");
		s = Regex.Replace(s, @"(红波|蓝波|绿波)", " ");
		// 生肖
		foreach (Match m in Regex.Matches(s, @"(鼠|牛|虎|兔|龙|蛇|马|羊|猴|鸡|狗|猪)")) add(m.Groups[1].Value, "zodiac");
		s = Regex.Replace(s, @"(鼠|牛|虎|兔|龙|蛇|马|羊|猴|鸡|狗|猪)", " ");
		// 号码 01~49
		foreach (Match m in Regex.Matches(s, @"(?<![0-9])([0-9]{1,2})(?![0-9])"))
		{
			int n;
			if (!int.TryParse(m.Groups[1].Value, out n) || n < 1 || n > 49) continue;
			add(n.ToString("00"), "num");
		}
		return list;
	}
}