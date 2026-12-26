using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using QFApp.Services;

namespace QFApp.Pages
{
	/// <summary>
	/// 三肖/四肖/五肖的「历史统计 + 开奖对照」：把每期存下来的统计列出来。
	/// 开奖后按逍遥的排版，把本期开出的肖前面直接标 ★：
	///   〖1次〗:龙,蛇,猴,鸡,狗,猪,(6码)
	///   〖2次〗:兔,龙,猴,猪,(4码)
	/// 次数顺序、条目顺序、码数都不改；★ 只标特肖（特码那个球，最多 1 个），没开奖的期次只排版不标星。
	///
	/// 顶部有「期号，如 342」输入框 + 「抓取」按钮（+「刷新最新」）：
	/// 填哪一期就只去开奖源抓那一期（年份按存档年份，2026 的 342，不会抓到去年的 342），
	/// 抓到就写进开奖库并立刻标 ★；抓不到就在框下面红字说清原因，绝不填假数据。
	///
	/// 列表顺序按用户要求：旧的在上、最新的在最下面，进页面自动滚到最新一期。
	/// 排版按用户要求压紧：卡片内边距/字号/行距都收小，一屏至少看 1.5~2 期。
	/// </summary>
	public class Zodiac345HistoryPage : ContentPage
	{
		private static readonly Color PageColor = Color.FromArgb("#F5F6F8");
		private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
		private static readonly Color SubColor = Color.FromArgb("#8A97A5");
		private static readonly Color Hit = Color.FromArgb("#E53935");
		private static readonly Color Ok = Color.FromArgb("#2E9E7E");
		private static readonly string[] Zodiacs = { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };

		// 字号/间距集中在这里，方便一眼看出「压紧」到什么程度
		private const double FontTitle = 13;
		private const double FontBody = 12;
		private const double FontAux = 10;
		private const double FontTiny = 9;

		/// <summary>最近一次刷新的结果，例如「拉到第 341 期，还差 2 期」。</summary>
		private string _refreshMsg = "";
		/// <summary>抓单期的结果（成功=抓到哪期；失败=原因），显示在输入框下面。</summary>
		private string _fetchMsg = "";
		private bool _fetchFailed;
		/// <summary>进页面只自动刷新一次，免得每次回来都联网。</summary>
		private bool _autoRefreshed;

		/// <summary>内嵌在三肖统计页时：状态提示交给宿主页显示；「打开统计器」也由宿主页来开（隐藏页没有导航栈）。</summary>
		public Action<string, bool> InlineNotify;
		public Action InlineOpenStats;
		/// <summary>当前这屏的滚动容器 + 要滚到的那张卡片（进页面/抓完要把它滚进视野）。</summary>
		private ScrollView _scroll;
		private View _lastCard;
		/// <summary>自动滚到底失败时的保险：干脆把最新一期放到最上面。</summary>
		private bool _newestFirst = true;
		/// <summary>抓完某一期后，下次重排完把这张卡片滚到眼前。</summary>
		private int _scrollToPeriod;

		// 输入框和结果标签留着，抓取后原地更新，不重建页面（免得输入框失焦、文字被清）
		private Entry _periodEntry;
		private string _periodText = "";
		private Button _fetchBtn;
		private Button _latestBtn;
		private Button _fillBtn;
		private Button _clearBtn;
		private Label _localLatestLabel;
		private Label _fetchLabel;
		private Label _hintLabel;
		private Label _refreshLabel;
		private Label _failLabel;
		private Label _basisLabel;
		private Label _staleLabel;
		private VerticalStackLayout _cardsHost;
		/// <summary>当前类型：三肖 / 四肖 / 五肖 / 七尾 / 其它自定义类型，各自分开存档、分开显示。</summary>
		private string _kind = "三肖";
	private static string QueryKind(string k)
	{
		if (string.IsNullOrEmpty(k)) return "三肖";
		if (k.Contains("平特一尾") || k.Contains("平特尾")) return "平特一尾";
		if (k.Contains("平特一肖")) return "平特一肖";
		if (k.Contains("平特肖")) return "平特肖";
		if (k.Contains("杀一肖")) return "杀一肖";
		if (k.Contains("一肖中特")) return "一肖中特";
		if (k.Contains("二肖中特")) return "二肖中特";
		if (k.Contains("杀一尾")) return "杀一尾";
		if (k.Contains("杀半波")) return "杀半波";
		if (k.Contains("七尾") || k.Contains("尾数")) return "七尾";
		// 用户要求：三肖 / 四肖 / 五肖 分开，不再合成 3-5肖
		if (k.Contains("三肖") || k.Contains("345") || k == "3-5肖" || k == "三四五") return "三肖";
		if (k.Contains("四肖")) return "四肖";
		if (k.Contains("五肖")) return "五肖";
		return k.Replace("（","").Replace("）","").Trim();
	}
	private int _kindIndex;
	private List<string> _kindKeys = new List<string> { "三肖", "四肖", "五肖", "七尾" };
	private List<string> _kindLabels = new List<string>();
	private bool _hideStats;
	private bool _showExcluded;
	private Button _kindBtn;
		private Label _titleLabel;

		/// <summary>从抓取页进来时带上的当前类型（三肖/四肖/五肖/七尾…），历史页默认就停在这个类型。</summary>
		private readonly string _initialKind = "";

		public Zodiac345HistoryPage(string initialKind = "")
		{
			_initialKind = (initialKind ?? "").Trim();
			Title = "肖统计历史";
			BackgroundColor = PageColor;
			Build();
		}

		/// <summary>
		/// 给「三肖统计」等页面内嵌历史记录用：不在这个页面里显示，只把卡片列表建成一个 View 返回。
		/// 复用本页的卡片渲染（🔥标记、命中颜色、统计/不统计等），开过的记录保持原颜色，
		/// 还没开奖的预测期整张卡文字标红。
		/// </summary>
		public View BuildInlineHistory(string kind, int maxCards = 30)
		{
			try
			{
				_kind = QueryKind(kind);
				_hideStats = false;
				_showExcluded = false;
				_cardShow = Math.Max(1, maxCards);
				_cardsHost = new VerticalStackLayout { Spacing = 8 };
				BuildCards(CurrentEntries());
				return _cardsHost;
			}
			catch
			{
				return new VerticalStackLayout();
			}
		}

		/// <summary>把类型条定位到进入时的类型（找不到就保持第一个）。</summary>
		private void ApplyInitialKind()
		{
			try
			{
				if (_initialKind.Length == 0 || _kindKeys == null || _kindKeys.Count == 0) return;
				string want = QueryKind(_initialKind);
				for (int i = 0; i < _kindKeys.Count; i++)
				{
					if (string.Equals(_kindKeys[i], want, StringComparison.Ordinal)) { _kindIndex = i; return; }
				}
			}
			catch { }
		}

		/// <summary>
		/// 进页面：先用本地开奖库把对得上的期次标好 ★（页面立刻有内容）；
		/// 只要还有哪一期在开奖库里查不到，就自动刷新一次，
		/// 刷新后仍没有才在顶部把「拉到哪一期、缺哪几期、为什么失败」写清楚。
		/// </summary>
		protected override async void OnAppearing()
		{
		long __uiT = QFApp.Services.UiPerf.Begin();
			base.OnAppearing();
			try
			{
				await DrawStore.LoadAsync(true);
				// 抓取历史 🔥：每日六合彩的开奖文件先备好（主页选了 5 分/宾果/CC六合时也能对照到开奖）
				try { await Zodiac345Store.EnsureFallbackDrawsAsync(); } catch { }
				RefreshKindOptions();
				try { QFApp.Services.Zodiac345Store.BackupAllHistory(); } catch { }
				Build();
				if (MissingCount() > 0 && !_autoRefreshed)
				{
					_autoRefreshed = true;
					await RefreshAllAsync(false);
					UpdateChrome();
					RebuildCards();
				}
				ScrollLatestIntoView();   // 最新一期第一眼就要在屏幕里
				StartAutoStar();
			}
			catch
			{
			}
		QFApp.Services.UiPerf.End("肖统计历史页", __uiT);
		}

		// ---------- 刷新（联网拉最新） ----------

		/// <summary>
		/// ⟳ / 刷新最新：强制联网重新拉一遍，再把本地开奖记录重读重解析，最后重新装进内存。
		/// 失败会把原因（含地址）留给 UpdateChrome() 显示，并已写进 XY\崩溃日志.txt。
		/// </summary>
		private async System.Threading.Tasks.Task RefreshAllAsync(bool manual)
		{
			bool changed = false;
			try
			{
				changed = await DrawRepo.UpdateAsync(true);
			}
			catch (Exception ex)
			{
				DrawRepo.LastFailText = "刷新开奖数据抛异常：" + ex.GetType().Name + " " + ex.Message;
			}
			try { await DrawStore.ReloadLocalAsync(); } catch { }

			int latest = LatestPeriod();
			int missing = MissingCount();
			string msg = "拉到第 " + (latest > 0 ? latest.ToString() : "?") + " 期，"
				+ (missing > 0 ? "还差 " + missing + " 期" : "已对上全部期次");
			if (changed) msg += "　·　有更新";
			msg += "　·　" + DateTime.Now.ToString("HH:mm:ss");
			_refreshMsg = msg;
		}

		/// <summary>输入期号 → 只抓那一期（成功即写库并标 ★）。</summary>
		private async System.Threading.Tasks.Task FetchEnteredPeriodAsync()
		{
			int period = ParsePeriod(_periodEntry != null ? _periodEntry.Text : _periodText);
			if (period <= 0)
			{
				ShowFetch("期号请填数字，比如 342。", true);
				return;
			}
			int year = GuessYear(period);
			SetBusy(true, true);
			DrawRepo.FetchResult r;
			try
			{
				r = await DrawRepo.FetchPeriodAsync(period, year, true);
			}
			catch (Exception ex)
			{
				r = new DrawRepo.FetchResult { Ok = false, Message = "抓取异常：" + ex.GetType().Name + " " + ex.Message };
			}
			SetBusy(false, true);
			if (r == null)
			{
				ShowFetch("抓取失败：没有返回结果。", true);
			}
			else
			{
				ShowFetch(r.Message, !r.Ok);
				if (r.Ok)
				{
					_scrollToPeriod = period;
					_refreshMsg = "已抓到第 " + period + " 期（" + year + " 年）并写入开奖库";
				}
			}
			UpdateChrome();
			RebuildCards();
			ScrollLatestIntoView();
		}

		/// <summary>「刷新最新」：直接拉最后一期（等同首页的更新到最新）。</summary>
		private async System.Threading.Tasks.Task RefreshLatestAsync()
		{
			SetBusy(true, false);
			bool changed = false;
			try
			{
				changed = await DrawRepo.UpdateAsync(true);
			}
			catch (Exception ex)
			{
				DrawRepo.LastFailText = "刷新开奖数据抛异常：" + ex.GetType().Name + " " + ex.Message;
			}
			try { await DrawStore.ReloadLocalAsync(); } catch { }
			SetBusy(false, false);

			int latest = LatestPeriod();
			int missing = MissingCount();
			_refreshMsg = "拉到第 " + (latest > 0 ? latest.ToString() : "?") + " 期，"
				+ (missing > 0 ? "还差 " + missing + " 期" : "已对上全部期次")
				+ (changed ? "　·　有更新" : "　·　没有新数据");
			if (!string.IsNullOrEmpty(DrawRepo.LastFailText)) ShowFetch(DrawRepo.LastFailText, true);
			else ShowFetch(_refreshMsg, false);
			UpdateChrome();
			RebuildCards();
			ScrollLatestIntoView();
		}

		/// <summary>
		/// 21:36 以后开奖的期号要自动补上 ★：每分钟拉一次数据，
		/// 只要哪一期还没拿到开奖号就继续重试，拿到就重绘。
		/// </summary>
		private void StartAutoStar()
		{
			try
			{
				if (_starTimer != null) { _starTimer.Stop(); _starTimer = null; }
				_starTimer = Dispatcher.CreateTimer();
				_starTimer.Interval = TimeSpan.FromSeconds(60);
				_starTimer.Tick += async delegate
				{
					try
					{
						int sh = 21, sm = 36;
						try { if (DrawRepo.Cur != null) { sh = DrawRepo.Cur.StarHour; sm = DrawRepo.Cur.StarMinute; } } catch { }
						if (DateTime.Now.Hour * 60 + DateTime.Now.Minute < sh * 60 + sm) return;   // 各彩种开奖时间之后才补星

						bool missing = MissingCount() > 0;
						bool changed = await DrawRepo.UpdateAsync();   // 定时补星尊重离线模式
						await DrawStore.LoadAsync(true);
						if (changed || missing)
						{
							UpdateChrome();
							RebuildCards();
							if (changed) ScrollLatestIntoView();
						}
					}
					catch
					{
					}
				};
				_starTimer.Start();
			}
			catch
			{
			}
		}

		private Microsoft.Maui.Dispatching.IDispatcherTimer _starTimer;

		protected override void OnDisappearing()
		{
			base.OnDisappearing();
			try
			{
				if (_starTimer != null) { _starTimer.Stop(); _starTimer = null; }
			}
			catch
			{
			}
		}

		// ---------- 界面 ----------

		private void Build()
		{
			VerticalStackLayout root = new VerticalStackLayout { Spacing = 6, Padding = new Thickness(12, 6, 12, 20) };
			root.Children.Add(BuildHead());
			root.Children.Add(BuildKindRow());
			root.Children.Add(BuildStatusRow());

			// 「基准 2026-343（最新开出）→ 算 344 期」：统一口径（查询/统计/方案都按这个基准算）
			_basisLabel = new Label { FontSize = FontAux, TextColor = TitleColor, LineBreakMode = LineBreakMode.WordWrap, IsVisible = false };
			root.Children.Add(_basisLabel);

			root.Children.Add(BuildFetchRow());
			root.Children.Add(BuildCopyRow());

			// 抓取结果（成功绿字 / 失败红字）
			_fetchLabel = new Label { FontSize = FontAux, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap, IsVisible = false };
			root.Children.Add(_fetchLabel);

			_hintLabel = new Label { FontSize = FontAux, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
			root.Children.Add(_hintLabel);

			_refreshLabel = new Label { FontSize = FontAux, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap, IsVisible = false };
			root.Children.Add(_refreshLabel);

			// 刷新失败（网络/解析/源站变更）的具体原因 + 尝试过的地址
			_failLabel = new Label { FontSize = FontTiny, TextColor = Hit, LineBreakMode = LineBreakMode.WordWrap, IsVisible = false };
			root.Children.Add(_failLabel);

			// 开奖时间已过、但库里还没补到应开的那一期：醒目红字，绝不静默用旧数据
			_staleLabel = new Label { FontSize = FontAux, TextColor = Hit, LineBreakMode = LineBreakMode.WordWrap, IsVisible = false };
			root.Children.Add(_staleLabel);

			_cardsHost = new VerticalStackLayout { Spacing = 4 };
			ScrollView sv = new ScrollView { Content = _cardsHost };
			_scroll = sv;

			// 用户要求：上方信息区固定不动，只有下面的历史卡片区域可以上下滑动
			Grid pageGrid = new Grid { RowSpacing = 0 };
			pageGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
			pageGrid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
			pageGrid.Add(root, 0, 0);
			pageGrid.Add(sv, 0, 1);
			Content = pageGrid;

			UpdateChrome();
			RebuildCards();
		}

		private View BuildHead()
		{
			Grid head = new Grid { ColumnSpacing = 8 };
			head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // 「清空历史」用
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
			_titleLabel = new Label
			{
				Text = "肖统计历史 · " + KindLabel,
				FontSize = 15,
				FontAttributes = FontAttributes.Bold,
				TextColor = TitleColor,
				VerticalOptions = LayoutOptions.Center,
				LineBreakMode = LineBreakMode.TailTruncation
			};
			head.Add(_titleLabel, 1, 0);
			// 右上角刷新：强制联网重新拉最新（失败原因会显示在下面红字里）
			Button refresh = new Button
			{
				Text = "⟳",
				FontSize = 18,
				WidthRequest = 40,
				HeightRequest = 32,
				Padding = new Thickness(0),
				CornerRadius = 8,
				BackgroundColor = Color.FromArgb("#EEF2F6"),
				TextColor = TitleColor
			};
			refresh.Clicked += async delegate
			{
				try
				{
					refresh.IsEnabled = false;
					refresh.Text = "…";
					await RefreshAllAsync(true);
					UpdateChrome();
					RebuildCards();
					ScrollLatestIntoView();
					// 点了按钮就得给个明确结果：拉到第几期、还差几期、为什么失败
					try
					{
						string detail = _refreshMsg;
						if (!string.IsNullOrEmpty(DrawRepo.LastFailText)) detail += "\n\n" + DrawRepo.LastFailText;
						await DisplayAlertAsync("刷新完成", detail, "好");
					}
					catch
					{
					}
				}
				catch
				{
				}
				finally
				{
					try { refresh.IsEnabled = true; refresh.Text = "⟳"; } catch { }
				}
			};
			head.Add(refresh, 2, 0);

			// 「清空历史」：低调的灰字小按钮，和 ⟳ 同一排、紧挨着它右边；没有存档时置灰
			Button clear = new Button
			{
				Text = "🗑 清空",
				FontSize = 12,
				HeightRequest = 32,
				Padding = new Thickness(10, 0),
				CornerRadius = 8,
				BackgroundColor = Color.FromArgb("#F1F3F5"),
				TextColor = SubColor,
				IsEnabled = CurrentEntries().Count > 0
			};
			_clearBtn = clear;
			clear.Clicked += async delegate { await ClearHistoryAsync(); };
			head.Add(clear, 3, 0);

			return head;
		}

	/// <summary>
	/// 历史页的类型清单：常驻类型 + 抓取源里所有类型（含新建的，如 36码）+ 已有存档目录。
	/// key = 查询/存档用的规范类型名。
	/// </summary>
	private void BuildKindOptions(out List<string> labels, out List<string> keys)
	{
		// 用户要求：三肖 / 四肖 / 五肖 分开列，不再合成「3-5肖」
		labels = new List<string> { "三肖", "四肖", "五肖", "七尾", "平特一肖", "平特一尾", "一肖中特", "二肖中特", "杀一肖", "杀一尾", "杀半波" };
		keys = new List<string> { "三肖", "四肖", "五肖", "七尾", "平特一肖", "平特一尾", "一肖中特", "二肖中特", "杀一肖", "杀一尾", "杀半波" };
		try
		{
			foreach (ScrapeRuleStore.ScrapeRuleInfo info in ScrapeRuleStore.Infos())
			{
				if (info == null || info.Rule == null) continue;
				string nm = (info.Rule.Kind ?? "").Trim();
				if (nm.Length == 0) continue;
				string key = QueryKind(nm);
				if (string.IsNullOrEmpty(key) || key == "七尾" || key == "一肖" || key == "三肖" || key == "四肖" || key == "五肖") continue;
				if (keys.Contains(key)) continue;
				labels.Add(nm.Replace("（", "").Replace("）", "")); keys.Add(key);
			}
		}
		catch { }
		try
		{
			string baseDir = System.IO.Path.Combine(XyDirs.Root, "自定义统计");
			if (System.IO.Directory.Exists(baseDir))
				foreach (string d in System.IO.Directory.GetDirectories(baseDir))
				{
					string name = System.IO.Path.GetFileName(d);
					string key = QueryKind(name);
					if (name == "一肖") continue;          // 「一肖」与「一肖中特」重复
					if (key == "七尾" || key == "三肖" || key == "四肖" || key == "五肖") continue;   // 已由上面的常驻项覆盖
					if (string.IsNullOrEmpty(name) || keys.Contains(key)) continue;
					labels.Add(name); keys.Add(key);
				}
		}
		catch { }
		// 长按删除过的类型：记住隐藏，不再出现在类型条
		try
		{
			List<string> hidden = HiddenKindTokens();
			if (hidden.Count > 0)
			{
				HashSet<string> present = new HashSet<string>();
				foreach (ScrapeRuleStore.ScrapeRuleInfo info in ScrapeRuleStore.Infos())
				{
					if (info != null && info.Rule != null) present.Add(QueryKind((info.Rule.Kind ?? "").Trim()));
				}
				bool changed = false;
				for (int hi = hidden.Count - 1; hi >= 0; hi--)
				{
					string hk = HiddenTokenToKey(hidden[hi]);
					if (!string.IsNullOrEmpty(hk) && present.Contains(hk)) { hidden.RemoveAt(hi); changed = true; }
				}
				if (changed) SaveHiddenKindTokens(hidden);
				for (int li = labels.Count - 1; li >= 0; li--)
				{
					if (hidden.Contains(KindToken(keys[li]))) { labels.RemoveAt(li); keys.RemoveAt(li); }
				}
			}
		}
		catch { }
	}

	/// <summary>页面重新显示时刷新类型下拉（新建了类型后历史页也要自动出现）。</summary>
	private void RefreshKindOptions()
	{
		try
		{
			if (_kindChips == null) return;
			List<string> labels, keys;
			BuildKindOptions(out labels, out keys);
			_kindLabels = labels; _kindKeys = keys;
			if (_kindIndex < 0 || _kindIndex >= labels.Count) _kindIndex = 0;
			ApplyInitialKind();
			_kind = _kindIndex >= 0 && _kindIndex < _kindKeys.Count ? _kindKeys[_kindIndex] : "三肖";
			RebuildKindChips();
		}
		catch { }
	}

	private HorizontalStackLayout _kindChips;

	/// <summary>类型改成横向滑动的标签条（左右滑动看不同类型，点一下就切）。</summary>
	private View BuildKindRow()
	{
		BuildKindOptions(out List<string> labels, out List<string> keys);
		_kindLabels = labels; _kindKeys = keys;
		ApplyInitialKind();
		if (_kindIndex >= 0 && _kindIndex < _kindKeys.Count) _kind = _kindKeys[_kindIndex];
		_kindChips = new HorizontalStackLayout { Spacing = 6 };
		RebuildKindChips();
		return new ScrollView
		{
			Orientation = ScrollOrientation.Horizontal,
			HorizontalScrollBarVisibility = ScrollBarVisibility.Never,
			HeightRequest = 42,
			Content = _kindChips
		};
	}

	private void RebuildKindChips()
	{
		try
		{
			if (_kindChips == null) return;
			_kindChips.Children.Clear();
			for (int i = 0; i < _kindLabels.Count; i++)
			{
				int idx = i;
				bool sel = i == _kindIndex;
				Button b = new Button
				{
					Text = _kindLabels[i],
					FontSize = 12,
					HeightRequest = 34,
					Padding = new Thickness(12, 0),
					CornerRadius = 17,
					BackgroundColor = sel ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#F1F3F5"),
					TextColor = sel ? Colors.White : Color.FromArgb("#1F2A36")
				};
				b.Clicked += delegate
				{
					_kindIndex = idx;
					_kind = _kindIndex >= 0 && _kindIndex < _kindKeys.Count ? _kindKeys[_kindIndex] : "";
					if (_titleLabel != null) _titleLabel.Text = "肖统计历史 · " + KindLabel;
					_scrollToPeriod = 0;
					_newestFirst = false;
					RebuildKindChips();
					UpdateChrome();
					RebuildCards();
					ScrollLatestIntoView();
				};
				#if IOS
				HookKindLongPress(b, _kindLabels[i], _kindKeys[i]);
				#endif
				_kindChips.Children.Add(b);
			}
		}
		catch { }
	}

	/// <summary>开奖号码对应的半波（红单/红双/蓝单/蓝双/绿单/绿双）。</summary>
	private static string HalfWaveToken(int ball)
	{
		string color;
		if (new[] { 1, 2, 7, 8, 12, 13, 18, 19, 23, 24, 29, 30, 34, 35, 40, 45, 46 }.Contains(ball)) color = "红";
		else if (new[] { 3, 4, 9, 10, 14, 15, 20, 25, 26, 31, 36, 37, 41, 42, 47, 48 }.Contains(ball)) color = "蓝";
		else color = "绿";
		return color + (ball % 2 == 1 ? "单" : "双");
	}

	private static string KindToken(string key)
	{
		return string.IsNullOrEmpty(key) ? "@345" : key;
	}
	
	private static string HiddenTokenToKey(string token)
	{
		return token == "@345" ? "" : token;
	}
	
	private static List<string> HiddenKindTokens()
	{
		List<string> list = new List<string>();
		try
		{
			string s = Microsoft.Maui.Storage.Preferences.Default.Get("ui.history_hidden_kinds", "") ?? "";
			if (s.Length == 0) return list;
			foreach (string p in s.Split('|')) { string t = (p ?? "").Trim(); if (t.Length > 0 && !list.Contains(t)) list.Add(t); }
		}
		catch { }
		return list;
	}
	
	private static void SaveHiddenKindTokens(List<string> list)
	{
		try { Microsoft.Maui.Storage.Preferences.Default.Set("ui.history_hidden_kinds", string.Join("|", list ?? new List<string>())); } catch { }
	}
	
	private async System.Threading.Tasks.Task DeleteKindAsync(string label, string key)
	{
		try
		{
			bool ok = await DisplayAlertAsync("删除类型", "确定删除类型「" + label + "」？会同时删除它的历史存档（不可恢复），并从抓取源里隐藏该类型。", "删除", "取消");
			if (!ok) return;
			string curKey = _kind;
			// 1) 从抓取源中隐藏该类型
			try
			{
				foreach (ScrapeRuleStore.ScrapeRuleInfo info in ScrapeRuleStore.Infos())
				{
					if (info == null || info.Rule == null) continue;
					string nm = (info.Rule.Kind ?? "").Trim();
					if (nm.Length > 0 && QueryKind(nm) == key) { ScrapeRuleStore.HideKind(nm); break; }
				}
			}
			catch { }
			// 2) 删除该类型的存档目录
			try
			{
				string dir = Zodiac345Store.DirOf(key);
				if (!string.IsNullOrEmpty(dir) && System.IO.Directory.Exists(dir)) System.IO.Directory.Delete(dir, true);
			try { Zodiac345Store.DeleteAutoBackups(key); } catch { }
			}
			catch { }
			// 3) 记住不再显示这个类型
			try { List<string> hidden = HiddenKindTokens(); string tok = KindToken(key); if (!hidden.Contains(tok)) { hidden.Add(tok); SaveHiddenKindTokens(hidden); } } catch { }
			// 4) 刷新类型列表，尽量保持原来的选择
			RefreshKindOptions();
			int ni = -1;
			try { ni = _kindKeys.IndexOf(curKey); } catch { }
			if (ni < 0) ni = 0;
			if (ni >= _kindKeys.Count) ni = Math.Max(0, _kindKeys.Count - 1);
			_kindIndex = ni;
			_kind = _kindIndex >= 0 && _kindIndex < _kindKeys.Count ? _kindKeys[_kindIndex] : "";
			if (_titleLabel != null) _titleLabel.Text = "肖统计历史 · " + KindLabel;
			RebuildKindChips();
			UpdateChrome();
			RebuildCards();
			ShowFetch("已删除类型「" + label + "」", false);
		}
		catch (Exception ex)
		{
			try { ShowFetch("删除类型失败：" + ex.Message, true); } catch { }
		}
	}
	
	#if IOS
	private void HookKindLongPress(Button b, string label, string key)
	{
		if (b == null) return;
		if (b.Handler != null) AttachKindLongPress(b, label, key);
		b.HandlerChanged += delegate { AttachKindLongPress(b, label, key); };
	}
	
	private void AttachKindLongPress(Button b, string label, string key)
	{
		try
		{
			UIKit.UIView view = b.Handler != null ? b.Handler.PlatformView as UIKit.UIView : null;
			if (view == null) return;
			if (view.GestureRecognizers != null)
			{
				for (int i = 0; i < view.GestureRecognizers.Length; i++)
				if (view.GestureRecognizers[i] is UIKit.UILongPressGestureRecognizer) return;
			}
			UIKit.UILongPressGestureRecognizer lp = new UIKit.UILongPressGestureRecognizer(delegate (UIKit.UILongPressGestureRecognizer gr)
			{
				try { if (gr == null || gr.State != UIKit.UIGestureRecognizerState.Began) return; _ = DeleteKindAsync(label, key); } catch { }
			});
			lp.MinimumPressDuration = 0.5;
			lp.CancelsTouchesInView = false;
			view.UserInteractionEnabled = true;
			view.AddGestureRecognizer(lp);
		}
		catch { }
	}
	#endif
	
	private string KindLabel => (_kindIndex >= 0 && _kindIndex < _kindLabels.Count && !string.IsNullOrEmpty(_kindLabels[_kindIndex])) ? _kindLabels[_kindIndex] : (_kind == "一肖" ? "一肖" : (_kind == "七尾" ? "尾数（七尾）" : (_kind.Length > 0 ? _kind : "三肖")));

		/// <summary>当前类型的存档（3-5肖 → 三肖统计；一肖 → 一肖统计；七尾 → 尾数统计）。</summary>
		private List<Zodiac345Store.Entry> CurrentEntries()
		{
			return Zodiac345Store.ListCustom(QueryKind(_kind));
		}
		/// <summary>
		/// 清空历史：只删当前类型目录（XY\三肖统计\ / XY\一肖统计\ / XY\尾数统计\）下那些「N 期存档」文件，
		/// 开奖数据（XY\开奖数据）、料记录子目录、统计器/挑码的数据一律不动。
		/// </summary>
		private async System.Threading.Tasks.Task ClearHistoryAsync()
		{
			try
			{
				List<Zodiac345Store.Entry> list = CurrentEntries();
				int n = list.Count;
				if (n <= 0)
				{
					ShowFetch("还没有存档，不用清。", false);
					UpdateChrome();
					return;
				}
				bool ok = false;
				try
				{
					ok = await DisplayAlertAsync("清空历史记录",
						"将删除全部 " + n + " 期存档（不可恢复），确定继续？", "清空", "取消");
				}
				catch
				{
					ok = false;
				}
				if (!ok) return;

				int cleared = 0;
				int failed = 0;
				foreach (Zodiac345Store.Entry e in CurrentEntries())
				{
					try
					{
						if (string.IsNullOrEmpty(e.Path)) { failed++; continue; }
						System.IO.File.Delete(e.Path);
						cleared++;
					}
					catch
					{
						failed++;
					}
				}

				if (failed > 0) ShowFetch("已清空 " + cleared + " 期，" + failed + " 个文件删不掉（权限？）", true);
				else ShowFetch("已清空 " + cleared + " 期（开奖数据没动，存档目录 " + Zodiac345Store.DirOf(_kind) + "）", false);
				_refreshMsg = "已清空 " + cleared + " 期存档";
				UpdateChrome();
				RebuildCards();
				ScrollLatestIntoView();
			}
			catch (Exception ex)
			{
				ShowFetch("清空失败：" + ex.GetType().Name + " " + ex.Message, true);
			}
		}

		/// <summary>
		/// 「本地开奖库最新第 N 期」+ 显眼的「补齐到最新」按钮：一眼看出库里有多旧，一键补到最新。
		/// </summary>
		private View BuildStatusRow()
		{
			Grid g = new Grid { ColumnSpacing = 8 };
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

			_localLatestLabel = new Label
			{
				Text = "本地开奖库最新第 ? 期",
				FontSize = FontTitle,
				FontAttributes = FontAttributes.Bold,
				TextColor = TitleColor,
				LineBreakMode = LineBreakMode.WordWrap,
				VerticalOptions = LayoutOptions.Center
			};
			g.Add(_localLatestLabel, 0, 0);

			_fillBtn = new Button
			{
				Text = "补齐到最新",
				FontSize = 13,
				FontAttributes = FontAttributes.Bold,
				HeightRequest = 40,
				Padding = new Thickness(16, 0),
				CornerRadius = 9,
				BackgroundColor = Color.FromArgb("#E5533D"),
				TextColor = Colors.White
			};
			_fillBtn.Clicked += async delegate { await FillToLatestAsync(); };
			g.Add(_fillBtn, 1, 0);
			return g;
		}

		/// <summary>
		/// 一键补齐：从源站把整份记录拉回来，从本地最新那期往后逐期写进开奖库，
		/// 进度显示在框下面（「已补到第 335 期（7/14）」），补完 342 的卡片立刻带 ★。
		/// </summary>
		private async System.Threading.Tasks.Task FillToLatestAsync()
		{
			SetBusy(true, false);
			ShowFetch("正在连接开奖源…", false);
			DrawRepo.FetchResult r;
			try
			{
				r = await DrawRepo.FillToLatestAsync(delegate (string s)
				{
					// 逐期进度：可能在后台线程回调，切回界面线程再写标签
					try { Dispatcher.DispatchSafe("Zodiac345HistoryPage", delegate { ShowFetch(s, false); }); } catch { }
				});
			}
			catch (Exception ex)
			{
				r = new DrawRepo.FetchResult { Ok = false, Message = "补齐异常：" + ex.GetType().Name + " " + ex.Message };
			}
			SetBusy(false, false);
			if (r == null)
			{
				ShowFetch("补齐失败：没有返回结果。", true);
			}
			else
			{
				ShowFetch(r.Message, !r.Ok);
				_refreshMsg = r.Message;
				if (r.Ok) _scrollToPeriod = LatestPeriod();
			}
			UpdateChrome();
			RebuildCards();
			ScrollLatestIntoView();
		}

		/// <summary>「期号，如 342」输入框 + 抓取 + 刷新最新。</summary>
		private View BuildFetchRow()
		{
			Grid g = new Grid { ColumnSpacing = 6 };
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

			_periodEntry = new Entry
			{
				Placeholder = "期号，如 342",
				Keyboard = Keyboard.Numeric,
				FontSize = 13,
				HeightRequest = 38,
				Text = _periodText ?? "",
				BackgroundColor = Colors.White,
				TextColor = TitleColor,
				ClearButtonVisibility = ClearButtonVisibility.WhileEditing
			};
			_periodEntry.TextChanged += delegate { _periodText = _periodEntry.Text; };
			_periodEntry.Completed += async delegate { await FetchEnteredPeriodAsync(); };
			g.Add(_periodEntry, 0, 0);

			_fetchBtn = new Button
			{
				Text = "抓取",
				FontSize = 12,
				HeightRequest = 38,
				Padding = new Thickness(12, 0),
				CornerRadius = 8,
				BackgroundColor = Ok,
				TextColor = Colors.White
			};
			_fetchBtn.Clicked += async delegate { await FetchEnteredPeriodAsync(); };
			g.Add(_fetchBtn, 1, 0);

			_latestBtn = new Button
			{
				Text = "刷新最新",
				FontSize = 12,
				HeightRequest = 38,
				Padding = new Thickness(12, 0),
				CornerRadius = 8,
				BackgroundColor = Color.FromArgb("#4A6FA5"),
				TextColor = Colors.White
			};
			_latestBtn.Clicked += async delegate { await RefreshLatestAsync(); };
			g.Add(_latestBtn, 2, 0);
			return g;
		}

		private void SetBusy(bool busy, bool fetch)
		{
			try
			{
				if (_fetchBtn != null) _fetchBtn.IsEnabled = !busy;
				if (_latestBtn != null) _latestBtn.IsEnabled = !busy;
				if (_fillBtn != null) _fillBtn.IsEnabled = !busy;
				if (fetch && _fetchBtn != null) _fetchBtn.Text = busy ? "抓取中…" : "抓取";
			}
			catch
			{
			}
		}

		private void ShowFetch(string text, bool failed)
		{
			_fetchMsg = text ?? "";
			_fetchFailed = failed;
			try
			{
				if (_fetchLabel == null) return;
				_fetchLabel.Text = _fetchMsg;
				_fetchLabel.TextColor = failed ? Hit : Ok;
				_fetchLabel.IsVisible = _fetchMsg.Length > 0;
			}
			catch
			{
			}
			try { if (InlineNotify != null) InlineNotify(_fetchMsg, failed); } catch { }
		}

		/// <summary>更新顶部提示文字（不重建控件，抓取后原地刷新）。</summary>
		private void UpdateChrome()
		{
			List<Zodiac345Store.Entry> list = CurrentEntries();
			int missing = MissingCount();
			int latest = LatestPeriod();

			string hintText;
			if (list.Count == 0)
			{
				hintText = "还没有保存过「" + KindLabel + "」统计。回到「三肖统计」页跑一次，结果会自动存下来。";
			}
			else if (missing > 0)
			{
				List<int> lack = MissingPeriods();
				// 说清具体数字：拉到第 X 期、缺 341、342，而不是笼统的「还差 2 期」
				hintText = "共 " + list.Count + " 期存档　｜　开奖库里还差 " + missing + " 期："
					+ (latest > 0 ? "拉到第 " + latest + " 期，" : "本地开奖库是空的，")
					+ (lack.Count > 0 ? "缺 " + JoinPeriods(lack) + "。" : "。");
			}
			else
			{
				hintText = "共 " + list.Count + " 期存档　｜　开奖库已对上全部期次"
					+ (latest > 0 ? "（最新第 " + latest + " 期）" : "");
			}
			try
			{
				// 没有存档时「清空历史」置灰
				if (_clearBtn != null) _clearBtn.IsEnabled = list.Count > 0;
				if (_localLatestLabel != null)
				{
					int arch = ArchiveLatestPeriod();
					string t = "本地开奖库最新第 " + (latest > 0 ? latest.ToString() : "无") + " 期";
					if (arch > 0) t += "　｜　" + KindLabel + "存档最新第 " + arch + " 期";
					_localLatestLabel.Text = t;
					// 库里跟不上存档就标红，一眼看出「旧了，该点补齐」
					_localLatestLabel.TextColor = (latest <= 0 || (arch > 0 && latest < arch)) ? Hit : TitleColor;
				}
				if (_hintLabel != null)
				{
					_hintLabel.Text = hintText;
					_hintLabel.TextColor = missing > 0 ? Hit : SubColor;
				}
				if (_refreshLabel != null)
				{
					_refreshLabel.Text = _refreshMsg ?? "";
					_refreshLabel.TextColor = missing > 0 ? Hit : Ok;
					_refreshLabel.IsVisible = !string.IsNullOrEmpty(_refreshMsg);
				}
				if (_failLabel != null)
				{
					_failLabel.Text = DrawRepo.LastFailText ?? "";
					_failLabel.IsVisible = !string.IsNullOrEmpty(DrawRepo.LastFailText);
				}
				if (_basisLabel != null)
				{
					string basis = DrawStore.BasisText();
					_basisLabel.Text = basis;
					_basisLabel.IsVisible = basis.Length > 0;
				}
				if (_staleLabel != null)
				{
					bool stale = DrawStore.AutoStale && !string.IsNullOrEmpty(DrawStore.AutoNote);
					_staleLabel.Text = stale ? DrawStore.AutoNote : "";
					_staleLabel.IsVisible = stale;
				}
			}
			catch
			{
			}
		}

		/// <summary>只重排卡片（★ 变了就调这个，输入框不会失焦）。</summary>
		private int _cardShow = 100;

		private void RebuildCards()
		{
			// 读历史条目放后台（可能读 XML/JSON），回主线程只建卡片；卡片分页：前 100 条 + 「加载更多」
			_ = System.Threading.Tasks.Task.Run(delegate
			{
				List<Zodiac345Store.Entry> list = null;
				try { list = CurrentEntries(); } catch { }
				Dispatcher.DispatchSafe("肖统计历史页·历史卡片", delegate
				{
					try { BuildCards(list ?? new List<Zodiac345Store.Entry>()); } catch { }
				});
			});
		}

		private void BuildCards(List<Zodiac345Store.Entry> list)
		{
			if (_cardsHost == null) return;
			_cardsHost.Children.Clear();
			View last = null;
			View wanted = null;
			int total = list.Count;
			int show = Math.Min(_cardShow, total);
			// 用户要求：默认先显示最新的一期，历史期数按最新在上的顺序往下排（list 本身就是期号倒序）
			for (int i = 0; i < show; i++)
			{
				View card = BuildCard(list[i]);
				_cardsHost.Children.Add(card);
				if (i == 0) last = card;
				if (_scrollToPeriod > 0 && PeriodOf(list[i].Qi) == _scrollToPeriod) wanted = card;
			}
			if (total > show)
			{
				Button more = new Button
				{
					Text = "加载更多（已显示 " + show + " / 共 " + total + " 条）",
					FontSize = 12,
					HeightRequest = 34,
					CornerRadius = 8,
					BackgroundColor = Color.FromArgb("#EEF2F6"),
					TextColor = Color.FromArgb("#1F2A36")
				};
				more.Clicked += delegate { _cardShow += 100; RebuildCards(); };
				_cardsHost.Children.Add(more);
			}
			_lastCard = wanted ?? last;
			_scrollToPeriod = 0;
		}

		/// <summary>
		/// 把目标卡片（默认最新一期）滚进视野（用户原话：新的要第一眼看到，不用上下拉）。
		/// 布局还没算完时滚动会落空，所以隔一会儿重试几次；实在滚不动就翻成「最新在最上」。
		/// </summary>
		private void ScrollLatestIntoView()
		{
			try
			{
				Dispatcher.DispatchSafe("Zodiac345HistoryPage", async delegate
				{
					try
					{
						await System.Threading.Tasks.Task.Delay(120);
						ScrollView sv = _scroll;
						if (sv == null) return;
						// 最新一期排在最上面：默认滚回顶部；指定期号才滚到对应卡片
						if (_scrollToPeriod > 0 && _lastCard != null)
							await sv.ScrollToAsync(_lastCard, ScrollToPosition.Start, false);
						else
							await sv.ScrollToAsync(0, 0, false);
					}
					catch
					{
					}
				});
			}
			catch
			{
			}
		}

		/// <summary>紧凑卡片：标题 13 + 保存时间同行，正文 12，辅助行（校验/人数）10 号灰字。</summary>
		/// <summary>自动命中：开奖特肖/特尾 是否落在本次统计「最低次数」那一组里。</summary>
		/// <summary>
		/// 自动命中（所有类型通用）：从统计块里取出该记录「所列的值」，
		/// 杀类（杀一尾/杀二尾/杀一肖/杀半波）= 开奖值不在列表里算命中；
		/// 其它（一肖/一肖中特/二肖中特/平特一肖/七尾/平特肖）= 开奖值在列表里算命中；
		/// 历史特码/随机特码 = 开奖值落在「最低次数」那一组算命中。
		/// </summary>
		private static bool JudgeHitKind(string kind, string text, bool tailKind, string specialZodiac, int specialTail)
		{
			if (string.IsNullOrEmpty(text)) return false;
			if (!tailKind && string.IsNullOrEmpty(specialZodiac)) return false;
			if (tailKind && specialTail < 0) return false;
			string k = kind ?? "";
			bool kill = k.Contains("杀");
			bool specialModel = k.Contains("历史特码") || k.Contains("随机特码");
			// 收集 〖N次〗 行里的值：zero = 0 次组，many = 次数≥1 的组
			StringBuilder zero = new StringBuilder();
			StringBuilder many = new StringBuilder();
			foreach (string raw in text.Replace("\r", "").Split('\n'))
			{
				string line = raw.Trim();
				int a = line.IndexOf('〖');
				int b = line.IndexOf("次〗", StringComparison.Ordinal);
				if (a < 0 || b <= a) continue;
				int n;
				if (!int.TryParse(line.Substring(a + 1, b - a - 1), out n)) continue;
				string vals = line.Substring(b + 2);
				if (n <= 0) zero.Append(vals).Append(',');
				else many.Append(vals).Append(',');
			}
			// 正常类：开奖值出现在「出现过的组」里算命中
			// 杀类（杀一尾/杀二尾/杀一肖/杀半波）：开奖值落在「0 次组」（没被杀的）里算命中
			// 历史特码/随机特码：开奖值落在 0 次组算命中
			string hay = (kill || specialModel) ? zero.ToString() : many.ToString();
			if (hay.Length == 0) return false;
			bool inList = tailKind ? ContainsTail(hay, specialTail) : hay.IndexOf(specialZodiac, StringComparison.Ordinal) >= 0;
			return inList;
		}

		private static bool ContainsTail(string hay, int tail)
		{
			// 兼容「9尾」与「9」两种写法
			return hay.IndexOf(tail + "尾", StringComparison.Ordinal) >= 0
				|| System.Text.RegularExpressions.Regex.IsMatch(hay, @"(?:^|[^0-9])" + tail + @"(?:[^0-9]|$)");
		}

		private static bool JudgeHit(string text, bool tailKind, string specialZodiac, int specialTail)
		{
			if (string.IsNullOrEmpty(text)) return false;
			if (!tailKind && string.IsNullOrEmpty(specialZodiac)) return false;
			if (tailKind && specialTail < 0) return false;
			string best = "";
			int bestN = int.MaxValue;
			foreach (string raw in text.Replace("\r", "").Split('\n'))
			{
				string line = raw.Trim();
				int a = line.IndexOf('〖');
				int b = line.IndexOf("次〗", StringComparison.Ordinal);
				if (a < 0 || b <= a) continue;
				int n;
				if (!int.TryParse(line.Substring(a + 1, b - a - 1), out n)) continue;
				if (n < bestN) { bestN = n; best = line.Substring(b + 2); }
			}
			if (best.Length == 0) return false;
			if (tailKind) return best.Contains(specialTail + "尾");
			return best.Contains(specialZodiac);
		}

		private View BuildCard(Zodiac345Store.Entry e)
		{
			Border card = new Border
			{
				BackgroundColor = Colors.White,
				Stroke = Color.FromArgb("#E8ECF1"),
				StrokeThickness = 1,
				StrokeShape = new RoundRectangle { CornerRadius = 10 },
				Padding = new Thickness(8, 4)
			};
			VerticalStackLayout v = new VerticalStackLayout { Spacing = 1 };

			// 存档期号是「342期」这种写法，先取出数字；年份用存档年份，避免拿去年同号的那一期
			int period = PeriodOf(e.Qi);
			int year = SavedYear(e.SavedAt);
			bool tailKind = _kind == "七尾" || _kind == "平特一尾" || _kind == "平特尾";
			// 3-5肖/一肖：特肖 = 特码（第 7 个球）的生肖；七尾：特码尾数 = 特码 % 10。
			// 都用 Zodiac345Store 的口径（MxyEngine.ShengXiaoOf / SpecialZodiac），拿不到就不标星。
			string sx = "";
			int specialTail = -1;
			if (period > 0)
			{
				if (tailKind) specialTail = Zodiac345Store.SpecialTail(period, year);
				else sx = Zodiac345Store.SpecialZodiac(period, year);
			}
			// 用户要求：还没开奖的「预测期」整张卡标红；已经开过的记录保持原来的颜色。
			bool forecast = period > 0 && (tailKind ? specialTail < 0 : sx.Length == 0);
			// ★ 最多 1 个：只标本期特肖（一肖/3-5肖）或本期特码尾（七尾），不标平码、不标全部。
			HashSet<string> drawn = new HashSet<string>();
			if (sx.Length > 0) drawn.Add(sx);
			// 平特类（平特一肖/平特肖）：7 个球（6 平码 + 特码）的生肖都算「开出生肖」，都要标 🔥
			bool pingte = ((e.Type ?? "") + " " + (_kind ?? "")).Contains("平特");
			if (pingte && period > 0)
			{
				try
				{
					HashSet<string> all = Zodiac345Store.DrawnZodiacs(period, year);
					if (all != null && all.Count > 0) drawn = all;
				}
				catch { }
			}
			// 通用 🔥 标记：把本期特码换算成各种「写法」（号码/生肖/尾/半波/头/波色…），
			// 以后新加的任何类型只要统计值里出现这些写法，就自动标 🔥，不用再改代码
			List<string> markToks = new List<string>();
			try
			{
				int spBall = Zodiac345Store.SpecialBall(period, year);
				if (spBall > 0)
				{
					markToks.Add(spBall.ToString("00"));                    // 号码
					string tz = Zodiac345Store.SpecialZodiac(period, year);
					if (tz.Length > 0) markToks.Add(tz);                    // 生肖
					markToks.Add((spBall % 10) + "尾");                      // 尾数
					string _hw = HalfWaveToken(spBall);
					markToks.Add(_hw);                                       // 半波（红单/蓝双…）
					markToks.Add(_hw.Substring(0, 1) + "波");               // 波色（红波/蓝波/绿波）
					markToks.Add((spBall / 10) + "头");                      // 头数
					markToks.Add(spBall % 2 == 1 ? "单数" : "双数");         // 单双
					markToks.Add(spBall >= 25 ? "大数" : "小数");            // 大小
					// 合数类（杀一合/合数/杀一合…）：特码各位相加的合数（如 20 → 合数 2 → 02 / 2合 / 02合）
					string kindAll = ((e.Type ?? "") + " " + (_kind ?? ""));
					if (kindAll.Contains("合"))
					{
						int hs = (spBall / 10) + (spBall % 10);
						markToks.Add(hs.ToString("00") + "合");
						markToks.Add(hs + "合");
						markToks.Add(hs.ToString("00"));
						if (hs >= 10) markToks.Add(hs.ToString());
					}
				}
			}
			catch { }

			// 自动命中：开奖特肖/特尾 落在本次统计的「最低次数」那一组里
			bool autoHit = false;
			try
			{
				if (pingte && !tailKind)
				{
					// 平特：7 个球的生肖里任意一个出现在统计里就算命中
					foreach (string z in drawn)
					{
						if (JudgeHitKind(e.Type, e.Text, false, z, specialTail)) { autoHit = true; break; }
					}
				}
				else autoHit = JudgeHitKind(e.Type, e.Text, tailKind, sx, specialTail);
			}
			catch { }
			bool hit = e.Star == 1 ? true : (e.Star == 0 ? false : autoHit);

			string title = period > 0
				? "第" + QiText(e.Qi) + "期"
				: "期号" + (string.IsNullOrEmpty(e.Qi) ? "未知" : " " + e.Qi.Trim());
			// 一份存档标了类型（例如「一肖」「七尾」）就在期号前戴上，和别的类型一眼分开
			if (!string.IsNullOrEmpty(e.Type)) title = "【" + e.Type + "】" + title;
			if (tailKind)
			{
				if (specialTail >= 0)
				{
					int tb = -1; string tz = "";
					try { tb = Zodiac345Store.SpecialBall(period, year); tz = Zodiac345Store.SpecialZodiac(period, year); } catch { }
					title += "　已开奖：特码 " + (tb > 0 ? tb.ToString("00") : "") + (tz.Length > 0 ? " " + tz : "") + "｜尾 " + specialTail;
				}
				else if (period <= 0) title += "　（期号未知，没法对照开奖）";
				else title += "　开奖库里没有这一期";
			}
			else
			{
				if (sx.Length > 0)
				{
					int tb = -1;
					try { tb = Zodiac345Store.SpecialBall(period, year); } catch { }
					title += "　已开奖：特码 " + (tb > 0 ? tb.ToString("00") : "") + " 生肖 " + sx;
				}
				else if (period <= 0) title += "　（期号未知，没法对照开奖）";
				else title += "　开奖库里没有这一期";
			}

			// 标题 + 保存时间挤同一行，省一行高度
			if (hit) title += "　🔥命中";
			Grid line1 = new Grid { ColumnSpacing = 6 };
			line1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			line1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			line1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // ☆/★ 加星
			line1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });   // 📋 复制这一条
			line1.Add(new Label
			{
				Text = title,
				FontSize = FontTitle,
				FontAttributes = FontAttributes.Bold,
				TextColor = (tailKind ? specialTail >= 0 : sx.Length > 0) ? Hit : TitleColor,
				LineBreakMode = LineBreakMode.WordWrap
			}, 0, 0);
			line1.Add(new Label
			{
				Text = ShortTime(e.SavedAt),
				FontSize = FontTiny,
				TextColor = SubColor,
				VerticalOptions = LayoutOptions.Center
			}, 1, 0);
			Button copyOne = SmallBtn("📋");
			copyOne.FontSize = 12;
			copyOne.WidthRequest = 34;
			copyOne.HeightRequest = 24;
			copyOne.Padding = new Thickness(0);
			copyOne.CornerRadius = 6;
			copyOne.VerticalOptions = LayoutOptions.Center;
			copyOne.Clicked += async delegate { await CopyOneAsync(e); };
			line1.Add(copyOne, 3, 0);
			// 用户要求：五角星换成 🔥（点亮=命中，暗=未命中；点一下手动切换）
			Button starBtn = SmallBtn("🔥");
			starBtn.FontSize = 15;
			starBtn.WidthRequest = 32;
			starBtn.HeightRequest = 24;
			starBtn.Padding = new Thickness(0);
			starBtn.CornerRadius = 6;
			starBtn.VerticalOptions = LayoutOptions.Center;
			starBtn.TextColor = hit ? Hit : Color.FromArgb("#C9CED6");
			starBtn.Clicked += delegate
			{
				try
				{
					Zodiac345Store.SetStar(e.Path, !hit);
					e.Star = hit ? 0 : 1;
					RebuildCards();
				}
				catch { }
			};
			line1.Add(starBtn, 2, 0);
			v.Children.Add(line1);

			// 逐行显示：统计行排成逍遥版式，本期开出的肖前面加 🔥
			string cardText = e.Text ?? "";
			if (!cardText.Contains("预测期"))
			{
				// 老记录（改版前存的）没有预测期行：显示时补上
				string[] oldLines = cardText.Replace("\r", "").Split('\n');
				StringBuilder ins = new StringBuilder();
				for (int li = 0; li < oldLines.Length; li++)
				{
					ins.AppendLine(oldLines[li]);
					if (li == 0)
					{
						int pnum;
						int.TryParse(e.Qi, out pnum);
						if (pnum <= 0)
						{
							// 老存档没有 Qi 字段：从正文「抓取期号：349」或「349期」里取
							var mm = System.Text.RegularExpressions.Regex.Match(cardText, @"(?:抓取期号[：:]\s*|第\s*)(\d{2,4})\s*期?");
							if (mm.Success) int.TryParse(mm.Groups[1].Value, out pnum);
						}
						if (pnum > 0)
							ins.AppendLine("预测期：" + (pnum + 1) + " 期（" + pnum + " 期之后的下一个待开期）");
					}
				}
				cardText = ins.ToString();
			}
			foreach (string raw in cardText.Replace("\r", "").Split('\n'))
			{
				string line = raw.TrimEnd();
				if (line.Length == 0) continue;
				// 用户要求：标「不统计」的行只做标记，不删除也不隐藏，仍然显示出来
				bool excluded = line.StartsWith("[不统计]", StringComparison.Ordinal);
				string bodyLine = excluded ? line.Substring("[不统计]".Length) : line;
				if (_hideStats && (bodyLine.Contains("次〗") || bodyLine.StartsWith("取值", StringComparison.Ordinal) || bodyLine.Contains("统计", StringComparison.Ordinal) || bodyLine.Contains("校验", StringComparison.Ordinal) || bodyLine.Contains("码源", StringComparison.Ordinal) || bodyLine.Contains("来源", StringComparison.Ordinal) && bodyLine.Contains("抓到", StringComparison.Ordinal))) continue;
				string shown = tailKind ? MarkTail(bodyLine, specialTail) : Mark(bodyLine, drawn);
				if (markToks.Count > 0)
				{
					// 只在「次〗」后面的取值区里标 🔥，不能在「〖02次〗」次数标签或「(共N个)」里误标；
					// 否则特码合数 02 会把 🔥 标到下一行的「02次」上（用户截图反馈）。
					int bodyStart = 0;
					try
					{
						int ce = shown.IndexOf("次〗", StringComparison.Ordinal);
						if (ce < 0) ce = shown.IndexOf("次】", StringComparison.Ordinal);
						if (ce < 0) ce = shown.IndexOf("次]", StringComparison.Ordinal);
						if (ce >= 0) bodyStart = ce + 2;
					}
					catch { }
					int valueEnd = shown.Length;
					try
					{
						int cg = shown.IndexOf("(共", bodyStart, StringComparison.Ordinal);
						if (cg < 0) cg = shown.IndexOf("（共", bodyStart, StringComparison.Ordinal);
						if (cg >= 0) valueEnd = cg;
					}
					catch { }
					foreach (string markTok in markToks)
					{
						if (markTok.Length == 0) continue;
						int from = bodyStart;
						while (true)
						{
							int k = shown.IndexOf(markTok, from, StringComparison.Ordinal);
							if (k < 0 || k >= valueEnd) break;
							// 号码/尾/头这类以数字开头结尾的标记，不能匹配到数字中间（如 48 不能匹配 348、2合 不能匹配 12合）
							bool startsDigit = markTok[0] >= '0' && markTok[0] <= '9';
							bool endsDigit = markTok[markTok.Length - 1] >= '0' && markTok[markTok.Length - 1] <= '9';
							bool leftOk = !startsDigit || k == 0 || !(shown[k - 1] >= '0' && shown[k - 1] <= '9');
							bool rightOk = !endsDigit || k + markTok.Length >= shown.Length || !(shown[k + markTok.Length] >= '0' && shown[k + markTok.Length] <= '9');
							bool already = k >= 2 && string.CompareOrdinal(shown, k - 2, "🔥", 0, 2) == 0;
							if (leftOk && rightOk && !already && k + markTok.Length <= valueEnd)
							{
								shown = shown.Insert(k, "🔥");
								break;
							}
							from = k + markTok.Length;
						}
						if (shown.Contains("🔥", StringComparison.Ordinal)) break;
					}
				}
				bool aux = IsAux(bodyLine);      // 校验/人数这类辅助行：小字灰字，不占主角
				// 兼容两种统计行：有冒号（〖3次〗:2尾）和没冒号（〖05次〗 39 (共1码)，36码/新建类型走这种）——都要显示「不统计」按钮
				bool isStatLine = Regex.IsMatch(bodyLine ?? "", @"^\s*[〖【\[]?\s*\d+\s*次\s*[〗】\]]?\s*[:：]?");
				string shownText = (excluded ? "（不统计）" : "") + shown;
				if (isStatLine)
				{
					// 每行后面放「统计」「不统计」两个按钮：只改标记，不删数据、不隐藏
					Grid lineRow = new Grid { ColumnSpacing = 4 };
					lineRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
					lineRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
					lineRow.Add(new Label
					{
						Text = shownText,
						FontSize = aux ? FontAux : FontBody,
						TextColor = excluded ? SubColor : TitleColor,
						LineHeight = 1.05,
						LineBreakMode = LineBreakMode.WordWrap
					}, 0, 0);
					HorizontalStackLayout btns = new HorizontalStackLayout { Spacing = 3, VerticalOptions = LayoutOptions.Start };
					string thisBody = bodyLine;
					bool thisExcluded = excluded;
					// 用户要求：每行只保留一个「不统计」按钮（已不统计时显示「统计」点一下恢复）；不再放两个按钮
					Button tog = new Button { Text = thisExcluded ? "统计" : "不统计", FontSize = 9.5F, HeightRequest = 22, Padding = new Thickness(6, 0), CornerRadius = 5, BackgroundColor = thisExcluded ? Color.FromArgb("#E7F7EE") : Color.FromArgb("#FFF0F0"), TextColor = thisExcluded ? Color.FromArgb("#1F7A45") : Color.FromArgb("#C62828") };
					tog.Clicked += delegate
					{
						try
						{
							Zodiac345Store.SetLineExcluded(e.Path, thisBody, !thisExcluded);
							RebuildCards();
						}
						catch { }
					};
					btns.Children.Add(tog);
					lineRow.Add(btns, 1, 0);
					v.Children.Add(lineRow);
				}
				else
				{
					v.Children.Add(new Label
					{
						Text = shownText,
						FontSize = aux ? FontAux : FontBody,
						TextColor = excluded ? SubColor : TitleColor,
						LineHeight = 1.05,
						LineBreakMode = LineBreakMode.WordWrap
					});
				}
			}

			// 每期卡片底部：把这一期（未标不统计的行）加到统计器；不会清空之前的统计
			Button cardToStats = SmallBtn("📊 加到统计器");
			cardToStats.FontSize = 11;
			cardToStats.HeightRequest = 26;
			cardToStats.Padding = new Thickness(8, 0);
			cardToStats.CornerRadius = 6;
			cardToStats.HorizontalOptions = LayoutOptions.End;
			cardToStats.BackgroundColor = Color.FromArgb("#E7F7EE");
			cardToStats.TextColor = Color.FromArgb("#1F7A45");
			Zodiac345Store.Entry capturedEntry = e;
			cardToStats.Clicked += async delegate
			{
				try
				{
					List<string> toks = CollectStatTokens(capturedEntry.Text);
					if (toks.Count == 0) { ShowFetch("这一期没有可统计的值（可能全标了不统计）", true); return; }
					List<KeyValuePair<string, List<string>>> batch = new List<KeyValuePair<string, List<string>>>();
					batch.Add(new KeyValuePair<string, List<string>>(StatsTagFor(capturedEntry), toks));
					int total = MergeStatBatches(batch);
					if (total < 0) ShowFetch("加到统计器失败", true);
					else ShowFetch("✓ 已把第" + QiText(capturedEntry.Qi) + "期加入统计器（" + toks.Count + " 个值），统计器累计 " + total + " 期；之前的不会清空，点「📊 打开统计器」看最终统计", false);
				}
				catch (Exception ex) { ShowFetch("加到统计器失败：" + ex.Message, true); }
			};
			// 用户要求：「加到统计器」旁边加回「打开统计器」
			Button cardOpenStats = SmallBtn("📊 打开统计器");
			cardOpenStats.FontSize = 11;
			cardOpenStats.HeightRequest = 26;
			cardOpenStats.Padding = new Thickness(8, 0);
			cardOpenStats.CornerRadius = 6;
			cardOpenStats.BackgroundColor = Color.FromArgb("#EAF1FF");
			cardOpenStats.TextColor = Color.FromArgb("#1B3A8B");
			cardOpenStats.Clicked += async delegate { await OpenStatsAsync(); };
			HorizontalStackLayout cardStatBtns = new HorizontalStackLayout { Spacing = 6, HorizontalOptions = LayoutOptions.End };
			cardStatBtns.Children.Add(cardToStats);
			cardStatBtns.Children.Add(cardOpenStats);
			v.Children.Add(cardStatBtns);

			if (forecast)
			{
				try
				{
					card.Stroke = Color.FromArgb("#FF3B30");
					TintForecast(v);
				}
				catch { }
			}

			card.Content = v;
			return card;
		}

		/// <summary>把一张卡里的文字全部染红（未开奖的预测期用）。</summary>
		private static void TintForecast(Element el)
		{
			try
			{
				if (el == null) return;
				Color red = Color.FromArgb("#FF3B30");
				if (el is Label lbl) { lbl.TextColor = red; }
				else if (el is Button btn) { btn.TextColor = red; }
				if (el is Layout layout)
				{
					foreach (Microsoft.Maui.IView ch in layout.Children)
					{
						if (ch is Element ce) TintForecast(ce);
					}
				}
				if (el is ContentView cv && cv.Content is Element c1) TintForecast(c1);
				if (el is Border bd && bd.Content is Element c2) TintForecast(c2);
				if (el is ScrollView sv && sv.Content is Element c3) TintForecast(c3);
			}
			catch { }
		}


	// ================= 统计器：每行可标记统计/不统计，按期限追加，不清空 =================
	/// <summary>统计器累计输入保存位置（重启后也不丢）。</summary>
	private static string StatsInputPath
	{
		get
		{
			try { return System.IO.Path.Combine(Microsoft.Maui.Storage.FileSystem.AppDataDirectory, "统计器输入.txt"); }
			catch { return ""; }
		}
	}

	private static string LoadStatsInput()
	{
		try
		{
			string old = QFApp.Services.HeCai.mvcs.model.tm_tool.MyGlobalData.Instance.InputData ?? "";
			old = old.Replace("\r", "").TrimEnd('\n');
			if (old.Length == 0)
			{
				string f = StatsInputPath;
				if (!string.IsNullOrEmpty(f) && System.IO.File.Exists(f)) old = System.IO.File.ReadAllText(f).Replace("\r", "").TrimEnd('\n');
			}
			return old;
		}
		catch { return ""; }
	}

	/// <summary>把一批「期标签 + 值」合并进统计器输入：不同期追加，同一期替换该期行；其他行一律保留（不清空）。返回统计器累计期数，负数=失败。</summary>
	private static int MergeStatBatches(List<KeyValuePair<string, List<string>>> batches)
	{
		try
		{
			if (batches == null || batches.Count == 0) return -1;
			string oldInput = LoadStatsInput();
			List<string> lines = oldInput.Length == 0 ? new List<string>() : oldInput.Split('\n').ToList();
			int added = 0;
			foreach (KeyValuePair<string, List<string>> b in batches)
			{
				List<string> toks = b.Value ?? new List<string>();
				if (toks.Count == 0) continue;
				List<string> ordered = toks.Distinct()
					.OrderBy(x => { int n; return int.TryParse(x, out n) ? 0 : 1; })
					.ThenBy(x => { int n; return int.TryParse(x, out n) ? n : 9999; })
					.ThenBy(x => x, StringComparer.Ordinal)
					.ToList();
				string tag = "【" + (b.Key ?? "").Trim() + "】";
				string joined = tag + string.Join(",", ordered);
				int at = lines.FindIndex(x => x.StartsWith(tag, StringComparison.Ordinal));
				if (at >= 0) lines[at] = joined;
				else { lines.Add(joined); added++; }
			}
			if (lines.Count == 0) return -1;
			string combined = string.Join("\r\n", lines);
			try { string f = StatsInputPath; if (!string.IsNullOrEmpty(f)) System.IO.File.WriteAllText(f, combined); } catch { }
			try
			{
				QFApp.Services.HeCai.mvcs.model.tm_tool.SettingOption.Instance.ToolMode =
					QFApp.Services.HeCai.mvcs.model.enums.tm_tool.ToolModeEnum.统计器;
			}
			catch { }
			try { QFApp.Services.HeCai.mvcs.model.tm_tool.MyGlobalData.Instance.InputData = combined; } catch { }
			return lines.Count;
		}
		catch { return -1; }
	}

	private string StatsTagFor(Zodiac345Store.Entry e)
	{
		try
		{
			string k = (KindLabel ?? "").Trim();
			string q = QiText(e == null ? "" : e.Qi);
			return (k.Length > 0 ? k + " " : "") + q + "期";
		}
		catch { return "未知期"; }
	}

	/// <summary>
	/// 收集一条历史记录里「统计行」的值（N次：鼠、牛、虎（3） / 〖N次〗:01,02,03,(3码) 都认）。
	/// 标了 [不统计] 的行整行跳过；同一条记录内去重，跨记录由统计器累计。
	/// </summary>
	private static List<string> CollectStatTokens(string text)
	{
		List<string> vals = new List<string>();
		try
		{
			foreach (string raw in (text ?? "").Replace("\r", "").Split('\n'))
			{
				string line = raw.Trim();
				if (line.StartsWith("[不统计]", StringComparison.Ordinal)) continue;
				// 兼容两种行：有冒号（〖3次〗:2尾）和没冒号（〖05次〗 01 02 … (共36码)，新建类型/36码走这种）
				Match m = Regex.Match(line, @"^\s*[〖【\[]?\s*\d+\s*次\s*[〗】\]]?\s*[:：]?\s*(.*)$");
				if (!m.Success) continue;
				string rest = m.Groups[1].Value.Trim();
				rest = Regex.Replace(rest, @"[（(]\s*(?:共)?\s*\d+\s*(?:码|个)?\s*[）)]\s*$", "").Trim();
				rest = rest.TrimEnd(',', '，', '、', ' ');
				foreach (string tok in rest.Split(new[] { ',', '，', '、', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
				{
					string t = tok.Trim().Trim('(', '（', ')', '）', '【', '】', '[', ']');
					if (t.Length == 0) continue;
					if (t.EndsWith("码", StringComparison.Ordinal) || t.EndsWith("个", StringComparison.Ordinal)) continue;
					int n;
					if (int.TryParse(t, out n) && n >= 1 && n <= 49) t = n.ToString("00");
					if (!vals.Contains(t)) vals.Add(t);
				}
			}
		}
		catch { }
		return vals;
	}

	private async Task OpenStatsAsync()
	{
		try
		{
			// 内嵌在三肖统计页时，由宿主页打开统计器（隐藏的本页没有导航栈）
			if (InlineOpenStats != null) { InlineOpenStats(); return; }
			string oldInput = LoadStatsInput();
			try { QFApp.Services.HeCai.mvcs.model.tm_tool.MyGlobalData.Instance.InputData = oldInput; } catch { }
			try
			{
				QFApp.Services.HeCai.mvcs.model.tm_tool.SettingOption.Instance.ToolMode =
					QFApp.Services.HeCai.mvcs.model.enums.tm_tool.ToolModeEnum.统计器;
			}
			catch { }
			QFApp.Pages.HeCai.HeCaiEntry.Open(this);
			await Task.CompletedTask;
		}
		catch (Exception ex) { ShowFetch("打开统计器失败：" + ex.Message, true); }
	}

	/// <summary>辅助行（校验 / 人数 / 合计）：压成 10 号灰字，一屏能多显示几期。</summary>
		private static bool IsAux(string line)
		{
			try
			{
				string s = (line ?? "").TrimStart();
				return s.StartsWith("校验", StringComparison.Ordinal)
					|| s.StartsWith("人数", StringComparison.Ordinal)
					|| s.StartsWith("合计", StringComparison.Ordinal);
			}
			catch
			{
				return false;
			}
		}

		/// <summary>把「2026-12-07 21:40:00」缩成「12-07 21:40」，跟标题同行时不抢地方。</summary>
		private static string ShortTime(string savedAt)
		{
			try
			{
				string s = (savedAt ?? "").Trim();
				if (s.Length >= 16) return s.Substring(5, 11).TrimEnd();
				return s;
			}
			catch
			{
				return "";
			}
		}

		/// <summary>
		/// 一行按逍遥版式标星：
		///   存档里的「1次：鼠、牛、虎（3）」→「〖1次〗:★鼠,牛,虎,(3码)」
		/// 次数、条目顺序、码数照原样；★ 只加在本期特肖前面，紧贴该肖、不空格。
		/// 不是统计行（期号 / 人数 / 校验那些）就只在出现特肖时补 ★，其余一个字不动。
		/// </summary>
		private static string Mark(string line, HashSet<string> drawn)
		{
			try
			{
				if (line.Length == 0) return line;

				Match m = Regex.Match(line, @"^\s*〖?(\d+)次〗?\s*[：:]\s*(.*)$");
				if (m.Success)
				{
					List<string> zs = ZodiacList(m.Groups[2].Value);
					if (zs.Count > 0)
					{
						StringBuilder sb = new StringBuilder();
						sb.Append('〖').Append(m.Groups[1].Value).Append("次〗:");
						foreach (string z in zs)
						{
							if (drawn != null && drawn.Contains(z)) sb.Append("🔥");
							sb.Append(z).Append(',');
						}
						sb.Append('(').Append(zs.Count).Append("码)");
						return sb.ToString();
					}
				}
				return MarkInline(line, drawn);
			}
			catch
			{
				return line;
			}
		}

		/// <summary>非统计行：只把特肖前面补 ★（不改变别的字符、不影响任何计数）。</summary>
				/// <summary>
		/// 七尾存档标星：只在统计行（〖N次〗:…）里，把本期特码尾前面加 ★（最多 1 个，如 ★7尾）。
		/// 拿不到该期特码（tail &lt; 0）就原样返回，不标空星、不标全部。
		/// </summary>
		private static string MarkTail(string line, int tail)
		{
			try
			{
				if (tail < 0 || string.IsNullOrEmpty(line)) return line;
				if (!Regex.IsMatch(line, @"^\s*〖?\d+次〗?\s*[：:]")) return line;
				string token = tail + "尾";
				if (line.Contains("🔥" + token)) return line;
				return Regex.Replace(line, "(?<!\\d)" + token, "🔥" + token);
			}
			catch
			{
				return line;
			}
		}

		// ---------- 复制 / 粘贴 ----------

		/// <summary>顶部两个低调小按钮：复制全部（当前类型）、从剪贴板粘贴导入。</summary>
		private View BuildCopyRow()
		{
			FlexLayout row = new FlexLayout { Wrap = FlexWrap.Wrap, Direction = FlexDirection.Row, AlignItems = FlexAlignItems.Center };
			Button all = SmallBtn("📋 全部");
			all.Margin = new Thickness(0, 0, 6, 4);
			all.Clicked += async delegate { await CopyAllAsync(); };
			row.Children.Add(all);
			Button paste = SmallBtn("📥 粘贴");
			paste.Margin = new Thickness(0, 0, 6, 4);
			paste.Clicked += async delegate { await PasteAsync(); };
			Button restore = SmallBtn("♻ 恢复");
			restore.Margin = new Thickness(0, 0, 6, 4);
			restore.Clicked += async delegate { await RestoreAutoBackupAsync(); };
			row.Children.Add(restore);
			Button restoreAll = SmallBtn("♻ 全部恢复");
			restoreAll.Margin = new Thickness(0, 0, 6, 4);
			restoreAll.Clicked += async delegate { await RestoreAllAutoBackupAsync(); };
			row.Children.Add(restoreAll);
			row.Children.Add(paste);

			// 用户要求：当前类型全部记录加到统计器（追加、不清空）；每次加同一期会替换该期旧行
			Button addAll = SmallBtn("📊 全部加到统计器");
			addAll.Margin = new Thickness(0, 0, 6, 4);
			addAll.BackgroundColor = Color.FromArgb("#E7F7EE");
			addAll.TextColor = Color.FromArgb("#1F7A45");
			addAll.Clicked += async delegate
			{
				try
				{
					List<KeyValuePair<string, List<string>>> batches = new List<KeyValuePair<string, List<string>>>();
					foreach (Zodiac345Store.Entry en in CurrentEntries())
					{
						List<string> toks = CollectStatTokens(en.Text);
						if (toks.Count > 0) batches.Add(new KeyValuePair<string, List<string>>(StatsTagFor(en), toks));
					}
					if (batches.Count == 0) { ShowFetch("当前类型没有可统计的记录（都标了不统计？）", true); return; }
					int total = MergeStatBatches(batches);
					if (total < 0) ShowFetch("加到统计器失败", true);
					else ShowFetch("✓ 已把「" + KindLabel + "」" + batches.Count + " 期加入统计器（累计 " + total + " 期，之前的不清空）；点「📊 打开统计器」看最终统计", false);
				}
				catch (Exception ex) { ShowFetch("加到统计器失败：" + ex.Message, true); }
			};
			row.Children.Add(addAll);

			Button openStats = SmallBtn("📊 打开统计器");
			openStats.Margin = new Thickness(0, 0, 6, 4);
			openStats.BackgroundColor = Color.FromArgb("#2F6BFF");
			openStats.TextColor = Colors.White;
			openStats.Clicked += async delegate { await OpenStatsAsync(); };
			row.Children.Add(openStats);
			return row;
		}

		/// <summary>灰底 12 号小按钮（低调，不抢 ⟳ / 🗑 的风头）。</summary>
		private static Button SmallBtn(string text)
		{
			return new Button
			{
				Text = text,
				FontSize = 12,
				HeightRequest = 30,
				Padding = new Thickness(10, 0),
				CornerRadius = 8,
				BackgroundColor = Color.FromArgb("#F1F3F5"),
				TextColor = SubColor
			};
		}

		/// <summary>一条记录渲染后的统计行（和卡片上看到的完全一致：★ 只标特肖 / 特码尾）。</summary>
		private List<string> RenderedLines(Zodiac345Store.Entry e)
		{
			List<string> lines = new List<string>();
			try
			{
				int period = PeriodOf(e.Qi);
				int year = SavedYear(e.SavedAt);
				bool tailKind = _kind == "七尾" || _kind == "平特一尾" || _kind == "平特尾";
				string sx = "";
				int specialTail = -1;
				if (period > 0)
				{
					if (tailKind) specialTail = Zodiac345Store.SpecialTail(period, year);
					else sx = Zodiac345Store.SpecialZodiac(period, year);
				}
				HashSet<string> drawn = new HashSet<string>();
				if (sx.Length > 0) drawn.Add(sx);
				foreach (string raw in (e.Text ?? "").Replace("\r", "").Split('\n'))
				{
					string line = raw.TrimEnd();
					if (line.Length == 0) continue;
					lines.Add(tailKind ? MarkTail(line, specialTail) : Mark(line, drawn));
				}
			}
			catch
			{
			}
			return lines;
		}

		/// <summary>当前类型对应的存档前缀：一肖→「一肖」，七尾→「七尾」，3-5肖→空。</summary>
		private string KindPrefix
		{
			get { return _kind.Length > 0 ? _kind : "三肖"; }
		}

		/// <summary>
		/// 复制格式：类型= / 期号= / 渲染后的统计行（〖N次〗:…(M码)）。
		/// 粘贴时按同一套格式解析回来，所以复制→粘贴是逐字符一致的。
		/// </summary>
		private string RecordText(Zodiac345Store.Entry e)
		{
			StringBuilder sb = new StringBuilder();
			string type = !string.IsNullOrEmpty(e.Type) ? e.Type : KindPrefix;
			if (type == "3-5肖" || type == "三四五") type = "三肖";
			if (type.Length > 0) sb.Append("类型=").Append(type).Append('\n');
			int p = PeriodOf(e.Qi);
			string qi = p > 0 ? p + "期" : (e.Qi ?? "");
			sb.Append("期号=").Append(qi).Append('\n');
			foreach (string line in RenderedLines(e)) sb.Append(line).Append('\n');
			return sb.ToString().TrimEnd('\n');
		}

		/// <summary>复制这一条（卡片右上角 📋）。</summary>
		private async System.Threading.Tasks.Task CopyOneAsync(Zodiac345Store.Entry e)
		{
			try
			{
				if (e == null) return;
				await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(RecordText(e));
				ShowFetch("已复制 1 条（" + (e.Qi ?? "") + "）", false);
			}
			catch (Exception ex)
			{
				ShowFetch("复制失败：" + ex.GetType().Name + " " + ex.Message, true);
			}
		}

		/// <summary>复制当前类型的全部记录：按时间顺序，每期之间空一行。</summary>
		private async System.Threading.Tasks.Task CopyAllAsync()
		{
			try
			{
				List<Zodiac345Store.Entry> list = CurrentEntries();
				if (list.Count == 0)
				{
					ShowFetch("没有可复制的记录。", false);
					return;
				}
				StringBuilder sb = new StringBuilder();
				for (int i = 0; i < list.Count; i++)
				{
					if (i > 0) sb.Append("\n\n");
					sb.Append(RecordText(list[i]));
				}
				await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(sb.ToString());
				ShowFetch("已复制 " + list.Count + " 条", false);
			}
			catch (Exception ex)
			{
				ShowFetch("复制失败：" + ex.GetType().Name + " " + ex.Message, true);
			}
		}

		/// <summary>从剪贴板粘贴：解析 → 弹确认 → 写进当前类型目录（和正常存档同一套格式）。</summary>
		/// <summary>一键恢复全部类型：读取「历史记录_全部类型_自动保存_日期.txt」，按每条记录自带的类型分别写回。</summary>
		private async System.Threading.Tasks.Task RestoreAllAutoBackupAsync()
		{
			try
			{
				string file = Zodiac345Store.FindLatestAllAutoBackup();
				if (string.IsNullOrEmpty(file))
				{
					ShowFetch("没有找到全部类型的自动备份（抓取或打开历史页后会自动保存，位置 XY\\历史记录自动备份\\历史记录_自动备份.txt）", true);
					return;
				}
				string text = System.IO.File.ReadAllText(file, Encoding.UTF8);
				List<ParsedRec> recs = ParseRecords(text);
				if (recs.Count == 0) { ShowFetch("自动备份里没有可识别的统计记录", true); return; }
				HashSet<string> types = new HashSet<string>();
				foreach (ParsedRec r in recs) if (!string.IsNullOrEmpty(r.Type)) types.Add(r.Type);
				bool ok = false;
				try { ok = await DisplayAlertAsync("恢复全部类型历史", "找到全部类型统一备份：\n" + System.IO.Path.GetFileName(file) + "\n共 " + recs.Count + " 期 / " + types.Count + " 个类型，是否一键恢复/补回？", "恢复全部", "取消"); } catch { }
				if (!ok) return;
				int done = 0;
				foreach (ParsedRec r in recs)
				{
					int p = r.Period > 0 ? r.Period : PeriodFromLines(r.Lines);
					if (p <= 0) continue;
					string rk = !string.IsNullOrEmpty(r.Type) ? r.Type : (string.IsNullOrEmpty(_kind) ? "三肖" : QueryKind(_kind));
					string saved = Zodiac345Store.SaveCustom(rk, p, string.Join("\n", r.Lines.ToArray()));
					if (!string.IsNullOrEmpty(saved)) done++;
				}
				ShowFetch("已恢复/补回 " + done + " 期（" + types.Count + " 个类型）", false);
				RefreshKindOptions();
				UpdateChrome();
				RebuildCards();
			}
			catch (Exception ex)
			{
				ShowFetch("恢复全部失败：" + ex.GetType().Name + " " + ex.Message, true);
			}
		}

		/// <summary>从「历史记录自动备份」恢复当前类型的记录（自动保存的文件名带类型+日期）。</summary>
		private async System.Threading.Tasks.Task RestoreAutoBackupAsync()
		{
			try
			{
				string bk = string.IsNullOrEmpty(_kind) ? "三肖" : QueryKind(_kind);
				string file = Zodiac345Store.FindLatestAutoBackup(bk);
				if (string.IsNullOrEmpty(file))
				{
					ShowFetch("没有找到自动备份（抓取一次后会自动保存，位置 XY\\历史记录自动备份）", true);
					return;
				}
				string text = System.IO.File.ReadAllText(file, Encoding.UTF8);
				List<ParsedRec> allRecs = ParseRecords(text);
				// 统一备份文件里含所有类型：这里只挑当前类型的记录恢复
				List<ParsedRec> recs = new List<ParsedRec>();
				foreach (ParsedRec r0 in allRecs)
				{
					string rt = !string.IsNullOrEmpty(r0.Type) ? r0.Type : TypeFromLines(r0.Lines);
					if (QueryKind(rt) == bk) recs.Add(r0);
				}
				if (recs.Count == 0) { ShowFetch("备份文件里没有「" + KindLabel + "」的记录（所有类型都在 " + System.IO.Path.GetFileName(file) + " 里）", true); return; }
				bool ok = false;
				try { ok = await DisplayAlertAsync("恢复历史", "从统一备份里找到「" + KindLabel + "」：" + recs.Count + " 期\n文件：" + System.IO.Path.GetFileName(file) + "\n是否恢复/补回这些记录？", "恢复", "取消"); } catch { }
				if (!ok) return;
				int done = 0;
				foreach (ParsedRec r in recs)
				{
					int p = r.Period > 0 ? r.Period : PeriodFromLines(r.Lines);
					if (p <= 0) continue;
					string rk = !string.IsNullOrEmpty(r.Type) ? QueryKind(r.Type) : bk;
					if (string.IsNullOrEmpty(rk)) rk = bk;
					string saved = Zodiac345Store.SaveCustom(rk, p, string.Join("\n", r.Lines.ToArray()));
					if (!string.IsNullOrEmpty(saved)) done++;
				}
				ShowFetch("已从统一备份恢复/补回 " + done + " 期到「" + KindLabel + "」", false);
				RefreshKindOptions();
				UpdateChrome();
				RebuildCards();
			}
			catch (Exception ex)
			{
				ShowFetch("恢复失败：" + ex.GetType().Name + " " + ex.Message, true);
			}
		}
		
		private async System.Threading.Tasks.Task PasteAsync()
		{
			try
			{
				string text = "";
				try { text = await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.GetTextAsync(); } catch { }
				if (string.IsNullOrWhiteSpace(text))
				{
					ShowFetch("剪贴板是空的。", true);
					return;
				}
				List<ParsedRec> recs = ParseRecords(text);
				if (recs.Count == 0)
				{
					ShowFetch("剪贴板里没有可识别的统计记录", true);
					return;
				}
				int min = recs[0].Period;
				int max = recs[0].Period;
				foreach (ParsedRec r in recs)
				{
					if (r.Period < min) min = r.Period;
					if (r.Period > max) max = r.Period;
				}
				string type = "";
				foreach (ParsedRec r in recs)
				{
					if (!string.IsNullOrEmpty(r.Type)) { type = r.Type; break; }
				}
				if (type.Length == 0) type = KindLabel;
				// 目标目录跟着记录自带的类型走（一肖 → 一肖统计，七尾 → 尾数统计，其余 → 三肖统计）
				string targetPrefix = PrefixOf(type);
				if (targetPrefix.Length == 0) targetPrefix = KindPrefix;
				string targetDir = Zodiac345Store.DirOf(targetPrefix);
				string targetName = System.IO.Path.GetFileName(targetDir);

				bool ok = false;
				try
				{
					ok = await DisplayAlertAsync("粘贴记录",
						"识别到 " + recs.Count + " 期记录（期号 " + min + "~" + max + "，类型 " + type + "），导入到当前类型（" + targetName + "）？",
						"导入", "取消");
				}
				catch
				{
					ok = false;
				}
				if (!ok) return;

				int done = 0;
				foreach (ParsedRec r in recs)
				{
					string prefix = PrefixOf(r.Type);
					if (prefix.Length == 0) prefix = KindPrefix;
					string path = Zodiac345Store.Save(r.Qi, string.Join("\n", r.Lines.ToArray()), prefix);
					if (!string.IsNullOrEmpty(path)) done++;
				}
				if (done > 0)
				{
					ShowFetch("已导入 " + done + " 期到 " + targetDir, false);
					UpdateChrome();
					RebuildCards();
					ScrollLatestIntoView();
				}
				else
				{
					ShowFetch("导入失败：一个文件都没写成（目录不可写？）", true);
				}
			}
			catch (Exception ex)
			{
				ShowFetch("粘贴失败：" + ex.GetType().Name + " " + ex.Message, true);
			}
		}

		/// <summary>解析出来的一条记录。</summary>
		private sealed class ParsedRec
		{
			public string Qi = "";
			public string Type = "";
			public int Period;
			public List<string> Lines = new List<string>();
		}

		/// <summary>类型 → 存档前缀（三肖/四肖/五肖 各自独立；一肖/七尾分开）。</summary>
		private static string PrefixOf(string type)
		{
			if (string.IsNullOrEmpty(type)) return "三肖";
			if (type.Contains("一肖")) return "一肖";
			if (type.Contains("尾")) return "七尾";
			if (type.Contains("三肖") || type.Contains("345") || type == "3-5肖" || type == "三四五") return "三肖";
			if (type.Contains("四肖")) return "四肖";
			if (type.Contains("五肖")) return "五肖";
			return QueryKind(type);
		}

		/// <summary>全角/半角、〖〗【】[]、★☆ 统一，方便宽容解析。</summary>
		private static string NormalizeLine(string line)
		{
			if (line == null) return "";
			string s = line.Replace('　', ' ').TrimEnd();
			s = s.Replace('【', '〖').Replace('】', '〗').Replace('[', '〖').Replace(']', '〗');
			s = s.Replace('☆', '★');
			s = s.Replace('，', ',').Replace('：', ':');
			return s;
		}

		/// <summary>去掉已有的 ★/☆，导入后用卡片自己的规则重新标（避免出现 ★★）。</summary>
		private static string Strip(string line)
		{
			if (string.IsNullOrEmpty(line)) return "";
			return line.Replace("★", "").Replace("☆", "").TrimEnd();
		}

		/// <summary>这一块里有没有统计行（〖N次〗:… / N次：…）。</summary>
		private static bool HasStat(ParsedRec r)
		{
			if (r == null || r.Lines == null) return false;
			foreach (string l in r.Lines)
			{
				if (Regex.IsMatch(l, "^\\s*〖?\\d+次〗?\\s*[：:]")) return true;
			}
			return false;
		}

		private static int PeriodFromLine(string line)
		{
			if (string.IsNullOrEmpty(line)) return 0;
			Match m = Regex.Match(line, "(?:📊\\s*)?(\\d{1,3})\\s*期");
			if (m.Success)
			{
				int p;
				if (int.TryParse(m.Groups[1].Value, out p) && p > 0 && p < 1000) return p;
			}
			return 0;
		}

		private static int PeriodFromLines(List<string> lines)
		{
			foreach (string l in lines)
			{
				int p = PeriodFromLine(l);
				if (p > 0) return p;
			}
			return 0;
		}

		/// <summary>从正文里认类型：一肖 / 七尾 / 三肖 / 四肖 / 五肖。</summary>
		private static string TypeFromLines(List<string> lines)
		{
			string t = "";
			foreach (string l in lines)
			{
				if (l.Contains("一肖")) return "一肖";
				if (l.Contains("七尾") || l.Contains("尾数")) t = "七尾";
				else if (t.Length == 0 && l.Contains("三肖")) t = "三肖";
				else if (t.Length == 0 && l.Contains("四肖")) t = "四肖";
				else if (t.Length == 0 && l.Contains("五肖")) t = "五肖";
			}
			return t;
		}

		/// <summary>
		/// 宽容解析：认「期号= / 类型=」头，也认「📊 342期」「第342期」这种行；
		/// 〖N次〗/【N次】/[N次]、全角半角逗号、★/☆ 都吃。没有统计行的块直接丢。
		/// </summary>
		private static List<ParsedRec> ParseRecords(string text)
		{
			List<ParsedRec> list = new List<ParsedRec>();
			if (string.IsNullOrEmpty(text)) return list;

			List<string> lines = new List<string>();
			foreach (string raw in text.Replace("\r", "").Split('\n')) lines.Add(NormalizeLine(raw));

			bool hasHeader = false;
			foreach (string l in lines)
			{
				if (l.StartsWith("期号=", StringComparison.Ordinal)) { hasHeader = true; break; }
			}

			List<ParsedRec> blocks = new List<ParsedRec>();
			if (hasHeader)
			{
				ParsedRec cur = null;
				string pendingType = "";
				foreach (string l in lines)
				{
					if (l.StartsWith("类型=", StringComparison.Ordinal))
					{
						pendingType = l.Substring(3).Trim();
						continue;
					}
					if (l.StartsWith("期号=", StringComparison.Ordinal))
					{
						if (cur != null) blocks.Add(cur);
						cur = new ParsedRec();
						cur.Type = pendingType;
						pendingType = "";
						cur.Qi = l.Substring(3).Trim();
						continue;
					}
					if (l.StartsWith("保存时间=", StringComparison.Ordinal) || l == "----") continue;
					if (l.Trim().Length == 0) continue;
					if (cur == null) { cur = new ParsedRec(); cur.Type = pendingType; pendingType = ""; }
					cur.Lines.Add(Strip(l));
				}
				if (cur != null) blocks.Add(cur);
			}
			else
			{
				// 没有 期号= 头：先按空行分块，只有一块时再按「📊 x期」「第x期」切
				List<ParsedRec> byBlank = new List<ParsedRec>();
				ParsedRec c = null;
				foreach (string l in lines)
				{
					if (l.Trim().Length == 0)
					{
						if (c != null) { byBlank.Add(c); c = null; }
						continue;
					}
					if (c == null) c = new ParsedRec();
					c.Lines.Add(Strip(l));
				}
				if (c != null) byBlank.Add(c);

				if (byBlank.Count > 1)
				{
					blocks = byBlank;
				}
				else
				{
					ParsedRec cur = null;
					foreach (string l in lines)
					{
						if (l.Trim().Length == 0) continue;
						int p = PeriodFromLine(l);
						if (p > 0 && cur != null && HasStat(cur)) { blocks.Add(cur); cur = null; }
						if (cur == null) { cur = new ParsedRec(); if (p > 0) cur.Period = p; }
						if (p > 0 && cur.Period <= 0) cur.Period = p;
						cur.Lines.Add(Strip(l));
					}
					if (cur != null) blocks.Add(cur);
				}
			}

			foreach (ParsedRec r in blocks)
			{
				if (r.Lines == null || r.Lines.Count == 0) continue;
				if (!HasStat(r)) continue;                        // 没有「N次:…」就不算统计记录
				if (r.Period <= 0) r.Period = PeriodOf(r.Qi);
				if (r.Period <= 0) r.Period = PeriodFromLines(r.Lines);
				if (r.Period <= 0) continue;                      // 期号认不出也不要
				if (string.IsNullOrEmpty(r.Qi) || PeriodOf(r.Qi) <= 0) r.Qi = r.Period + "期";
				if (string.IsNullOrEmpty(r.Type)) r.Type = TypeFromLines(r.Lines);
				list.Add(r);
			}
			return list;
		}

private static string MarkInline(string line, HashSet<string> drawn)
		{
			try
			{
				if (drawn == null || drawn.Count == 0 || line.Length == 0) return line;
				StringBuilder sb = new StringBuilder(line.Length + 8);
				foreach (char c in line)
				{
					if (Array.IndexOf(Zodiacs, c.ToString()) >= 0 && drawn.Contains(c.ToString())) sb.Append("🔥");
					sb.Append(c);
				}
				return sb.ToString();
			}
			catch
			{
				return line;
			}
		}

		/// <summary>从一段文本里按出现顺序取出生肖（去重）。</summary>
		private static List<string> ZodiacList(string text)
		{
			List<string> list = new List<string>();
			try
			{
				foreach (char c in text ?? "")
				{
					string s = c.ToString();
					if (Array.IndexOf(Zodiacs, s) < 0) continue;
					if (!list.Contains(s)) list.Add(s);
				}
			}
			catch
			{
			}
			return list;
		}

		/// <summary>从输入框里取期号数字：「342」「342期」「2026342」都取 342。</summary>
		private static int ParsePeriod(string text)
		{
			try
			{
				if (string.IsNullOrEmpty(text)) return 0;
				Match m = Regex.Match(text, @"\d+");
				if (!m.Success) return 0;
				string digits = m.Value;
				if (digits.Length > 3) digits = digits.Substring(digits.Length - 3);
				int p;
				if (int.TryParse(digits, out p) && p > 0 && p < 1000) return p;
			}
			catch
			{
			}
			return 0;
		}

		/// <summary>
		/// 这一期属于哪一年：优先用「三肖统计存档」里同一期的存档年份（例如存档是 2026 年 342 期），
		/// 没存过就按今年 —— 保证抓的是 2026 年的 342，不会抓到往年同号的 342。
		/// </summary>
		private int GuessYear(int period)
		{
			try
			{
				if (period > 0)
				{
					foreach (Zodiac345Store.Entry e in CurrentEntries())
					{
						if (PeriodOf(e.Qi) != period) continue;
						int y = SavedYear(e.SavedAt);
						if (y >= 2000 && y <= 3000) return y;
					}
				}
			}
			catch
			{
			}
			return DateTime.Now.Year;
		}

		/// <summary>
		/// 存档里的期号文本取数字：「342」「342期」「第342期」「2026/342」都取 342。
		/// 历史存档的期号写的是「342期」，直接 int.TryParse 整串会失败（期号=0 → 永远查不到开奖）。
		/// </summary>
		private static int PeriodOf(string qi)
		{
			try
			{
				if (string.IsNullOrEmpty(qi)) return 0;
				MatchCollection ms = Regex.Matches(qi, @"\d+");
				if (ms.Count == 0) return 0;
				string digits = ms[ms.Count - 1].Value;                 // 多段数字取最后一段
				if (digits.Length > 4) digits = digits.Substring(digits.Length - 3);   // 2026342 → 342
				int p;
				if (int.TryParse(digits, out p) && p > 0 && p < 1000) return p;
			}
			catch
			{
			}
			return 0;
		}

		/// <summary>期号显示：去掉「第」「期」，避免出现「第342期期」。</summary>
		private static string QiText(string qi)
		{
			try
			{
				string s = (qi ?? "").Trim().Replace(" ", "").Replace("　", "");
				if (s.StartsWith("第", StringComparison.Ordinal)) s = s.Substring(1);
				if (s.EndsWith("期", StringComparison.Ordinal)) s = s.Substring(0, s.Length - 1);
				return s.Length == 0 ? "?" : s;
			}
			catch
			{
				return "?";
			}
		}

		/// <summary>存档年份（保存时间前 4 位）：期号每年从 001 重来，靠它区分去年同号的期。</summary>
		private static int SavedYear(string savedAt)
		{
			try
			{
				if (!string.IsNullOrEmpty(savedAt) && savedAt.Length >= 4)
				{
					int y;
					if (int.TryParse(savedAt.Substring(0, 4), out y) && y >= 2000 && y <= 3000) return y;
				}
			}
			catch
			{
			}
			return DateTime.Now.Year;
		}

		/// <summary>开奖库里目前最新的期号（取最近一条记录；本地库空的时候返回 0）。</summary>
		private static int LatestPeriod()
		{
			try
			{
				Draw d = DrawStore.Latest(DrawStore.Rows);
				return d != null ? d.Period : 0;
			}
			catch
			{
				return 0;
			}
		}

		/// <summary>三肖统计存档里最新的期号（用来和本地开奖库对比，看出库有多旧）。</summary>
		private int ArchiveLatestPeriod()
		{
			int max = 0;
			try
			{
				foreach (Zodiac345Store.Entry e in CurrentEntries())
				{
					int p = PeriodOf(e.Qi);
					if (p > max) max = p;
				}
			}
			catch
			{
			}
			return max;
		}

		/// <summary>开奖库里还查不到的期号（去重、从小到大）；期号认不出来的不算，因为本来就没法查。</summary>
		private List<int> MissingPeriods()
		{
			List<int> list = new List<int>();
			try
			{
				foreach (Zodiac345Store.Entry e in CurrentEntries())
				{
					int period = PeriodOf(e.Qi);
					if (period <= 0) continue;
					if (Zodiac345Store.FindDraw(period, SavedYear(e.SavedAt)) == null && !list.Contains(period)) list.Add(period);
				}
				list.Sort();
			}
			catch
			{
			}
			return list;
		}

		private static string JoinPeriods(List<int> list)
		{
			try
			{
				if (list == null || list.Count == 0) return "";
				List<string> parts = new List<string>(list.Count);
				foreach (int p in list) parts.Add(p.ToString());
				return string.Join("、", parts.ToArray());
			}
			catch
			{
				return "";
			}
		}

		/// <summary>开奖库里还查不到的期次数量（期号认不出来的不算，因为本来就没法查）。</summary>
		private int MissingCount()
		{
			return MissingPeriods().Count;
		}
	}
}
