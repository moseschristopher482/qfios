using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 抓取源管理：列表 / 新增 / 编辑 / 删除（内置=禁用）/ 恢复内置默认 / 测试 / AI 配规则。
///
/// 一条源就是一条抓取规则：
///   Kind          自由文本统计类型（一肖 / 七尾 / 自定义-文字）；
///   Url           列表页或详情页；
///   ListPattern    可选，列表页取链接（命名组 url/title/period）；
///   ItemPattern    必填，正文取值（命名组 value；内置一肖/七尾可用 zodiac/tails）；
///   ContentPattern 可选，先截正文（1 个括号分组）。
///
/// 保存后写 XY\抓取源.json（只存改过的/新增的）并触发 ScrapeRuleStore.Changed，
/// 统计页返回时重建来源与类型，立即生效，不用重启。
/// </summary>
public class ScrapeSourcePage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F5F6F8");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color Ok = Color.FromArgb("#2E9E7E");
	private static readonly Color Hit = Color.FromArgb("#E53935");
	private static readonly Color Accent = Color.FromArgb("#4A6FA5");

	// ---------- 列表 ----------
	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 6 };
	private readonly HashSet<string> _expandedKinds = new HashSet<string>();
	private readonly Label _pageStatus = new Label { FontSize = 10.5F, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };

	// ---------- 编辑表单 ----------
	private readonly VerticalStackLayout _form = new VerticalStackLayout { Spacing = 6, IsVisible = false };
	private readonly Label _formTitle = new Label { FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center };
	private readonly Entry _name = new Entry { Placeholder = "显示名，如 一肖-澳门", FontSize = 12, ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
	private readonly Entry _kind = new Entry { Placeholder = "类型：一肖 / 七尾 / 自定义-文字（自由填写）", FontSize = 12, ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
	private readonly Entry _url = new Entry { Placeholder = "https://…（列表页或详情页）", FontSize = 11, ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
	private readonly Editor _listPattern = new Editor { Placeholder = "列表正则（可选）：(?<url>…链接…)、(?<title>…标题…)", FontSize = 10.5F, FontFamily = "Menlo", HeightRequest = 64, BackgroundColor = Colors.White };
	private readonly Editor _itemPattern = new Editor { Placeholder = "正文正则（必填）：用 (?<value>…) 括住要统计的值", FontSize = 10.5F, FontFamily = "Menlo", HeightRequest = 76, BackgroundColor = Colors.White };
	private readonly Editor _contentPattern = new Editor { Placeholder = "正文截取（可选）：<div class=\"content\">([\\s\\S]*?)</div>", FontSize = 10.5F, FontFamily = "Menlo", HeightRequest = 58, BackgroundColor = Colors.White };
	private readonly Entry _marker = new Entry { Placeholder = "标记关键词（可选，多个用 | 分隔，如 七尾|尾数）", FontSize = 11 };
	private readonly Entry _headers = new Entry { Placeholder = "请求头（可选）：一行一个，如 Referer: https://…", FontSize = 11 };
	private readonly Entry _cookies = new Entry { Placeholder = "Cookie（可选）：a=1; b=2", FontSize = 11 };
	private readonly Picker _encoding = new Picker { Title = "网页编码", FontSize = 11 };
	private readonly Entry _retry = new Entry { Placeholder = "重试次数 0~3", Keyboard = Keyboard.Numeric, FontSize = 11, Text = "1" };
	private readonly Switch _useWebView = new Switch { IsToggled = false, VerticalOptions = LayoutOptions.Center };
	private readonly Switch _enabled = new Switch { IsToggled = true, VerticalOptions = LayoutOptions.Center };
	private readonly Editor _notes = new Editor { Placeholder = "备注（AI 生成时会自动记下时间和你的描述）", FontSize = 10.5F, HeightRequest = 56, BackgroundColor = Colors.White };
	private readonly Entry _testPeriod = new Entry { Placeholder = "测试期号（留空=最新）", Keyboard = Keyboard.Numeric, FontSize = 12, HorizontalTextAlignment = TextAlignment.Center };
	private readonly Label _formStatus = new Label { FontSize = 10.5F, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
	private readonly Button _saveBtn;
	private readonly Button _testBtn;
	private readonly Button _deleteBtn;
	private readonly Button _resetBtn;
	private string _editingId = "";
	private ScrapeRuleStore.ScrapeRuleInfo _editingInfo;
	private CancellationTokenSource _cts;

	// ---------- AI 配规则 ----------
	private readonly VerticalStackLayout _aiPanel = new VerticalStackLayout { Spacing = 6, IsVisible = false };
	private readonly Label _aiTitle = new Label { FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = TitleColor };
	private readonly Entry _aiUrl = new Entry { Placeholder = "网页地址（http/https）", FontSize = 11, ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
	private readonly Editor _aiWant = new Editor { Placeholder = "类型/名称（可选，如 一肖-澳门）；结果示例（可选）：期号 → 值", FontSize = 11, HeightRequest = 62, BackgroundColor = Colors.White };
	private readonly Entry _aiPeriod = new Entry { Placeholder = "测试期号（可留空=最新）", Keyboard = Keyboard.Numeric, FontSize = 11, HorizontalTextAlignment = TextAlignment.Center };
	private readonly Entry _aiSample = new Entry { Placeholder = "结果示例（可选）：一行「期号 → 值」或「一肖：马」", FontSize = 11, ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
	private readonly Editor _aiHtml = new Editor { Placeholder = "可选：读取失败时把网页源码粘到这里（会优先用这段 HTML）", FontSize = 10, FontFamily = "Menlo", HeightRequest = 86, BackgroundColor = Colors.White };
	private readonly Label _aiStatus = new Label { FontSize = 10.5F, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
	private readonly Label _aiResult = new Label { FontSize = 10.5F, TextColor = TitleColor, LineBreakMode = LineBreakMode.WordWrap, IsVisible = false };
	private readonly Editor _aiChat = new Editor { Placeholder = "和 AI 说哪里不对、继续改，例如：要抓36码的具体号码，不是期号", FontSize = 11, HeightRequest = 46, BackgroundColor = Color.FromArgb("#F7F9FC"), AutoSize = EditorAutoSizeOption.Disabled };
	private readonly Button _aiChatBtn = new Button { Text = "💬 继续和 AI 说", FontSize = 11, HeightRequest = 32, CornerRadius = 8, BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White, Padding = new Thickness(8, 0) };
	private readonly Button _aiMainAiBtn = new Button { Text = "🤖 去 AI 助手聊", FontSize = 11, HeightRequest = 32, CornerRadius = 8, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B"), Padding = new Thickness(8, 0) };
	private readonly Button _aiGenerateBtn = new Button { Text = "🚀 开始识别", FontSize = 12, HeightRequest = 34, CornerRadius = 8, BackgroundColor = Accent, TextColor = Colors.White };
	private readonly Button _aiRetryBtn = new Button { Text = "🔁 让 AI 再试一次", FontSize = 11, HeightRequest = 32, CornerRadius = 8, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B"), IsVisible = false };
	private readonly Button _aiWebViewBtn = new Button { Text = "🌐 内置浏览器读取", FontSize = 11, HeightRequest = 32, CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
	private readonly Button _aiRefreshBtn = new Button { Text = "🔄 重新抓取", FontSize = 11, HeightRequest = 32, CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
	private readonly Button _aiManualBtn = new Button { Text = "📋 用粘贴的 HTML 手动配", FontSize = 11, HeightRequest = 32, CornerRadius = 8, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B") };
	private readonly Button _aiToggle = new Button { Text = "🤖 让 AI 帮我配", FontSize = 12, HeightRequest = 32, Padding = new Thickness(10, 0), CornerRadius = 8, BackgroundColor = Accent, TextColor = Colors.White };
	private string _lastAiRaw = "";
	private string _lastAiFailure = "";
	private bool _aiBusy;

	private ScrollView _scroll;

	public ScrapeSourcePage()
	{
		Title = "⚙ 抓取源";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(12, 8, 12, 24) };
		root.Children.Add(BuildHead());
		root.Children.Add(BuildHelp());
		root.Children.Add(BuildAiSection());

		_saveBtn = MakeBtn("💾 保存并生效", Accent, Colors.White);
		_testBtn = MakeBtn("🧪 测试这条规则", Ok, Colors.White);
		_deleteBtn = MakeBtn("🗑 删除", Color.FromArgb("#FF3B30"), Colors.White);
		_resetBtn = MakeBtn("↺ 恢复内置默认", Color.FromArgb("#EEF2F6"), TitleColor);
		root.Children.Add(BuildForm());

		root.Children.Add(new Label { Text = "全部抓取源", FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, Margin = new Thickness(0, 6, 0, 0) });
		// 配置导入/导出（所有类型的抓取源一起存 / 一起恢复）
		HorizontalStackLayout expRow = new HorizontalStackLayout { Spacing = 8 };
		Button expBtn = MakeBtn("📤 导出配置", Color.FromArgb("#EAF1FF"), Color.FromArgb("#1B3A8B"));
		expBtn.Clicked += async delegate { await ExportRulesAsync(); };
		Button impBtn = MakeBtn("📥 导入配置", Color.FromArgb("#E7F7EE"), Color.FromArgb("#1F7A45"));
		impBtn.Clicked += async delegate { await ImportRulesAsync(); };
		Button restoreBtn = MakeBtn("↺ 恢复内置默认", Color.FromArgb("#EEF2F6"), Color.FromArgb("#1F2A36"));
		restoreBtn.HeightRequest = 34;
		restoreBtn.FontSize = 11;
		restoreBtn.Padding = new Thickness(8, 0);
		restoreBtn.Clicked += async delegate
		{
			try
			{
				bool yes = await DisplayAlertAsync("恢复内置默认",
					"把删除/禁用/改过的内置抓取源全部恢复成默认？\n自建源和抓取源配置不动。",
					"恢复", "取消");
				if (!yes) return;
				string err;
				if (ScrapeRuleStore.ResetAllBuiltin(out err))
				{
					ShowPageStatus("✓ 已恢复内置默认（删除/禁用的内置源都回来了）", false);
					RebuildList();
					ApplyAiMode();
				}
				else ShowPageStatus("恢复失败：" + err, true);
			}
			catch (Exception ex) { ShowPageStatus("恢复失败：" + ex.Message, true); }
		};
		expRow.Children.Add(expBtn);
		expRow.Children.Add(impBtn);
		expRow.Children.Add(restoreBtn);
		root.Children.Add(expRow);
		root.Children.Add(new Label { Text = "所有类型的抓取源只保存成一个配置文件，按天带日期：XY\\配置\\抓取源_备份_日期.json（自动备份和导出都用它，一天一个文件，方便分辨）。导入时在应用内文件列表里选对应日期的文件即可。", FontSize = 10, TextColor = Color.FromArgb("#6B7280") });
		root.Children.Add(_pageStatus);
		root.Children.Add(_list);

		_scroll = new ScrollView { Content = root };
		Content = _scroll;

		_encoding.Items.Add("自动（GBK/UTF-8）");
		_encoding.Items.Add("UTF-8");
		_encoding.Items.Add("GBK");
		_encoding.Items.Add("GB18030");
		_encoding.SelectedIndex = 0;

		_kind.TextChanged += delegate { FillKindTemplateIfEmpty(); };
		_aiGenerateBtn.Clicked += async delegate { await GenerateAiAsync(false); };
		_aiRetryBtn.Clicked += async delegate { await GenerateAiAsync(true); };
		_aiWebViewBtn.Clicked += async delegate { await ReadWithWebViewAsync(); };
		_aiManualBtn.Clicked += async delegate { await UsePastedHtmlAsync(); };
		_aiChatBtn.Clicked += async delegate { await SendAiFeedbackAsync(); };
		_aiMainAiBtn.Clicked += delegate { OpenMainAiForScrape(); };
		_aiRefreshBtn.Clicked += delegate
		{
			string url = AiUrl();
			ScrapeRuleAi.ClearHtmlCache(url);
			_aiHtml.Text = "";
			SetAiStatus("已清掉这个网址的 HTML 缓存，下次生成会重新抓取。", false);
		};

		RebuildList();
		ApplyAiMode();
	}

	// ================= 界面骨架 =================

	private View BuildHead()
	{
		Grid g = new Grid { ColumnSpacing = 8 };
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button back = MakeBtn("← 返回", Color.FromArgb("#EEF2F6"), TitleColor);
		back.Padding = new Thickness(10, 0);
		back.HeightRequest = 32;
		back.Clicked += async delegate
		{
			try { await Navigation.PopAsync(); }
			catch
			{
				try { await Navigation.PopModalAsync(); } catch { }
			}
		};
		g.Add(back, 0, 0);
		g.Add(new Label
		{
			Text = "⚙ 抓取源（改完立即生效，不用重启）",
			FontSize = 15,
			FontAttributes = FontAttributes.Bold,
			TextColor = TitleColor,
			VerticalOptions = LayoutOptions.Center,
			LineBreakMode = LineBreakMode.TailTruncation
		}, 1, 0);
		Button otaBtn = MakeBtn("⟳ 更新抓取规则", Color.FromArgb("#EAF1FF"), Color.FromArgb("#1B3A8B"));
		otaBtn.HeightRequest = 32;
		otaBtn.Padding = new Thickness(10, 0);
		otaBtn.FontSize = 11;
		otaBtn.Clicked += async delegate
		{
			try
			{
				SetAiStatus("正在拉取远端抓取规则…", false);
				AiConfig.UpdateResult r = await AiConfig.UpdateAsync("手动");
				if (r.Status == AiConfig.UpdateStatus.Updated) SetAiStatus("已更新 " + ScrapeRuleOta.LastMergedCount + " 条规则（v" + r.Version + "）", false);
				else if (r.Status == AiConfig.UpdateStatus.Latest) SetAiStatus("已是最新（v" + r.Version + "），合并 " + ScrapeRuleOta.LastMergedCount + " 条", false);
				else SetAiStatus(r.Message, true);
			}
			catch (Exception ex) { SetAiStatus("失败：" + ex.Message, true); }
		};
		Button aiBtn = MakeBtn("🤖 AI 匹配", Color.FromArgb("#2F6BFF"), Colors.White);
		aiBtn.HeightRequest = 32;
		aiBtn.Padding = new Thickness(10, 0);
		aiBtn.Clicked += delegate { OpenAiMatch(); };
		Button add = MakeBtn("＋ 新增源", Color.FromArgb("#EAF1FF"), Color.FromArgb("#1B3A8B"));
		add.HeightRequest = 32;
		add.Padding = new Thickness(10, 0);
		add.Clicked += delegate { OpenNewForm(); };
		HorizontalStackLayout headBtns = new HorizontalStackLayout { Spacing = 6 };
		headBtns.Children.Add(otaBtn);
		headBtns.Children.Add(aiBtn);
		headBtns.Children.Add(add);
		g.Add(headBtns, 2, 0);
		return g;
	}

	/// <summary>顶部说明（列表页 vs 单页、命名组怎么填、常见站点示例）。</summary>
	private View BuildHelp()
	{
		Border card = new Border
		{
			BackgroundColor = Color.FromArgb("#F3F7FF"),
			Stroke = Color.FromArgb("#DCE6F5"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 9 },
			Padding = new Thickness(10, 8)
		};
		string help = "填网址即可，规则由 AI 自动识别（正则/请求头/Cookie 不用手填）";
		card.Content = new Label { Text = help, FontSize = 10, TextColor = Color.FromArgb("#35506F"), LineBreakMode = LineBreakMode.WordWrap };
		return card;
	}

	private View BuildForm()
	{
		Border card = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E3E8EF"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 10 },
			Padding = new Thickness(10, 8)
		};
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 6 };
		Grid head = new Grid { ColumnSpacing = 6 };
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.Add(_formTitle, 0, 0);
		Button close = MakeBtn("✕", Color.FromArgb("#F1F3F5"), SubColor);
		close.WidthRequest = 34;
		close.HeightRequest = 28;
		close.Padding = new Thickness(0);
		close.Clicked += delegate { _form.IsVisible = false; };
		head.Add(close, 1, 0);
		v.Children.Add(head);

		v.Children.Add(FieldLabel("名称"));
		v.Children.Add(_name);
		v.Children.Add(FieldLabel("类型（自由文本，统计页按它分组/存档）"));
		v.Children.Add(_kind);
		v.Children.Add(FieldLabel("网址（列表页或详情页，只支持 http/https）"));
		v.Children.Add(_url);

		v.Children.Add(new Label
		{
			Text = "上面的网址填好后，点「🤖 AI 匹配」自动识别；正则 / 请求头 / Cookie 都由 AI 生成，不用手填。",
			FontSize = 10,
			TextColor = SubColor,
			LineBreakMode = LineBreakMode.WordWrap
		});
		Grid opt = new Grid { ColumnSpacing = 8 };
		opt.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		opt.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		opt.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		VerticalStackLayout enc = new VerticalStackLayout { Spacing = 2 };
		enc.Children.Add(FieldLabel("网页编码"));
		enc.Children.Add(_encoding);
		opt.Add(enc, 0, 0);
		VerticalStackLayout retry = new VerticalStackLayout { Spacing = 2 };
		retry.Children.Add(FieldLabel("重试次数"));
		retry.Children.Add(_retry);
		opt.Add(retry, 1, 0);
		VerticalStackLayout switches = new VerticalStackLayout { Spacing = 2 };
		switches.Children.Add(FieldLabel("启用"));
		switches.Children.Add(_enabled);
		opt.Add(switches, 2, 0);
		v.Children.Add(opt);

		HorizontalStackLayout wv = new HorizontalStackLayout { Spacing = 6 };
		wv.Children.Add(_useWebView);
		wv.Children.Add(new Label { Text = "用内置浏览器读取（反爬/JS 页面用；失败自动退回普通请求）", FontSize = 10.5F, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		v.Children.Add(wv);

		v.Children.Add(FieldLabel("备注"));
		v.Children.Add(_notes);

		Grid bar = new Grid { ColumnSpacing = 6 };
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = 84 });
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		bar.Add(_saveBtn, 0, 0);
		bar.Add(_testBtn, 1, 0);
		bar.Add(_testPeriod, 2, 0);
		v.Children.Add(bar);

		HorizontalStackLayout actions = new HorizontalStackLayout { Spacing = 6 };
		actions.Children.Add(_deleteBtn);
		actions.Children.Add(_resetBtn);
		v.Children.Add(actions);

		v.Children.Add(_formStatus);
		card.Content = v;

		_form.Children.Add(card);
		_saveBtn.Clicked += async delegate { await SaveFormAsync(); };
		_testBtn.Clicked += async delegate { await TestFormAsync(); };
		_deleteBtn.Clicked += async delegate { await DeleteFormAsync(); };
		_resetBtn.Clicked += async delegate { await ResetFormAsync(); };
		return _form;
	}

	/// <summary>AI 区块：标题 + 「让 AI 帮我配」按钮常显，点开才显示下面的表单。</summary>
	private View BuildAiSection()
	{
		Border card = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E3E8EF"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 10 },
			Padding = new Thickness(10, 8)
		};
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 6 };
		Grid head = new Grid { ColumnSpacing = 6 };
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.Add(_aiTitle, 0, 0);
		_aiToggle.Clicked += delegate
		{
			_aiPanel.IsVisible = !_aiPanel.IsVisible;
			ApplyAiMode();
		};
		head.Add(_aiToggle, 1, 0);
		v.Children.Add(head);
		v.Children.Add(BuildAiBody());
		card.Content = v;
		return card;
	}

	private View BuildAiBody()
	{
		_aiPanel.Spacing = 6;
		_aiPanel.Children.Add(new Label
		{
			Text = "填网址和「要抓什么」，AI 会自动抓网页、生成规则、逐条测试，测通后自动保存并生效（不用手动点保存）。"
				+ "如果它抓错了（比如只抓到期号、没抓到具体号码），它还会自动重试一次；也可以直接在下面跟它说哪里不对，或点「🤖 去 AI 助手聊」多轮聊着改。没填 API Key 时可粘网页源码手动配。",
			FontSize = 10,
			TextColor = SubColor,
			LineBreakMode = LineBreakMode.WordWrap
		});
		_aiPanel.Children.Add(FieldLabel("网址"));
		_aiPanel.Children.Add(_aiUrl);
		_aiPanel.Children.Add(FieldLabel("要抓什么"));
		_aiPanel.Children.Add(_aiWant);
		_aiPanel.Children.Add(FieldLabel("测试期号"));
		_aiPanel.Children.Add(_aiPeriod);

		HorizontalStackLayout btns = new HorizontalStackLayout { Spacing = 6 };
		btns.Children.Add(_aiGenerateBtn);
		btns.Children.Add(_aiRetryBtn);
		_aiPanel.Children.Add(btns);
		HorizontalStackLayout tools = new HorizontalStackLayout { Spacing = 6 };
		tools.Children.Add(_aiWebViewBtn);
		tools.Children.Add(_aiRefreshBtn);
		tools.Children.Add(_aiManualBtn);
		_aiPanel.Children.Add(tools);

		_aiPanel.Children.Add(FieldLabel("可选：粘贴网页源码（读取失败/没有 Key 时用；填了优先用这段 HTML）"));
		_aiPanel.Children.Add(_aiHtml);
		_aiPanel.Children.Add(_aiStatus);
		_aiPanel.Children.Add(_aiResult);
		_aiPanel.Children.Add(FieldLabel("和 AI 继续聊（没抓对 / 想改抓法时用）"));
		_aiPanel.Children.Add(_aiChat);
		HorizontalStackLayout chatRow = new HorizontalStackLayout { Spacing = 6 };
		chatRow.Children.Add(_aiChatBtn);
		chatRow.Children.Add(_aiMainAiBtn);
		_aiPanel.Children.Add(chatRow);
		return _aiPanel;
	}

	private static Label FieldLabel(string text)
	{
		return new Label { Text = text, FontSize = 10, TextColor = SubColor };
	}

	private static Button MakeBtn(string text, Color bg, Color fg)
	{
		return new Button
		{
			Text = text,
			FontSize = 12,
			HeightRequest = 34,
			Padding = new Thickness(10, 0),
			CornerRadius = 8,
			BackgroundColor = bg,
			TextColor = fg
		};
	}

	// ================= 列表 =================

	/// <summary>抓取页「＋ 新建类型/添加来源」带过来的待办类型和网址，进页面就自动走 AI。</summary>
	public static string PendingKind = "";
	public static string PendingUrl = "";
	public static void QueueAdd(string kind, string url) { PendingKind = kind ?? ""; PendingUrl = url ?? ""; }

	/// <summary>给某个类型加一个来源：粘贴网址 → AI 识别匹配 → 成功自动保存。</summary>
	private async Task AddSourceToKindAsync(string kind, string presetUrl = null)
	{
		try
		{
			string url = presetUrl;
			if (string.IsNullOrWhiteSpace(url))
				url = await DisplayPromptAsync("添加来源 · " + kind, "粘贴要抓的网址（http/https）", "开始识别", "取消", "https://…", -1, Keyboard.Url);
			if (string.IsNullOrWhiteSpace(url)) return;
			url = url.Trim();
			_kind.Text = kind;
			_aiUrl.Text = url;
			_aiWant.Text = "抓这个网站的" + kind + "（按类型严格过滤，只要「" + kind + "」这一类，不要混进别的类型）";
			try { ApplyAiMode(); } catch { }
			SetAiStatus("正在让 AI 匹配这个网址…", false);
			await GenerateAiAsync(true);
			// AI 识别成功会自动把表单填好 → 直接保存，省一步
			if (!string.IsNullOrWhiteSpace(_name.Text) && !string.IsNullOrWhiteSpace(_url.Text))
			{
				await SaveFormAsync();
				ShowPageStatus("✓ 已给「" + kind + "」添加 1 个来源：" + _name.Text, false);
			}
			else
			{
				SetAiStatus("AI 没匹配出规则：可以看下面的失败原因，或手动填表单。", true);
			}
		}
		catch (Exception ex)
		{
			try { SetAiStatus("添加失败：" + ex.Message, true); } catch { }
		}
	}

	/// <summary>把所有类型的抓取源配置导出成 .json（存到 XY\配置，可发给别人/留作备份）。</summary>
	private async System.Threading.Tasks.Task ExportRulesAsync()
	{
		try
		{
			ScrapeRuleStore.Save();
			string src = ScrapeRuleStore.FilePath;
			if (!System.IO.File.Exists(src))
			{
				await DisplayAlertAsync("导出配置", "当前还没有保存过抓取源配置（全是内置默认）。", "好");
				return;
			}
			// 用户要求：所有类型保存成一个配置文件，每次生成带日期，方便分辨（一天一个文件）
			string dst = XyDirs.Cfg("抓取源_备份_" + DateTime.Now.ToString("yyyy-MM-dd") + ".json");
			System.IO.Directory.CreateDirectory(XyDirs.ConfigDir);
			System.IO.File.Copy(src, dst, true);
			try
			{
				string oldAuto = XyDirs.Cfg("抓取源_自动备份.json");
				if (System.IO.File.Exists(oldAuto)) System.IO.File.Delete(oldAuto);
				string oldFixed = XyDirs.Cfg("抓取源_备份.json");
				if (System.IO.File.Exists(oldFixed)) System.IO.File.Delete(oldFixed);
				foreach (string old in System.IO.Directory.GetFiles(XyDirs.ConfigDir, "抓取源_导出_*.json"))
				{
					try { System.IO.File.Delete(old); } catch { }
				}
				// 旧的带日期备份也删掉，只保留今天这一份
				foreach (string old in System.IO.Directory.GetFiles(XyDirs.ConfigDir, "抓取源_备份_*.json"))
				{
					try
					{
						if (!string.Equals(System.IO.Path.GetFileName(old), System.IO.Path.GetFileName(dst), StringComparison.OrdinalIgnoreCase)) System.IO.File.Delete(old);
					}
					catch { }
				}
			}
			catch { }
			ShowPageStatus("✓ 已自动保存到带日期的配置文件：" + dst + "（所有类型一个文件；导入时在应用内选它）", false);
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("导出失败", ex.Message, "好");
		}
	}

	/// <summary>从 .json 导入抓取源配置（覆盖当前自定义/修改部分，内置类型自动合并）。</summary>
	private async System.Threading.Tasks.Task ImportRulesAsync()
	{
		try
		{
			// 用户要求：导入从应用内文件里选（XY\配置 下的导出文件/自动备份），不再用手机文件选择器
			string picked = await FilesPage.PickAsync(this, "选择抓取源配置(.json)", ".json", "配置");
			if (string.IsNullOrEmpty(picked)) return;
			if (!System.IO.File.Exists(picked))
			{
				await DisplayAlertAsync("导入失败", "文件不存在：" + picked, "好");
				return;
			}
			string text = System.IO.File.ReadAllText(picked, System.Text.Encoding.UTF8);
			if (string.IsNullOrWhiteSpace(text) || text.IndexOf("\"rules\"", StringComparison.Ordinal) < 0)
			{
				await DisplayAlertAsync("导入失败", "这个文件不是抓取源配置（应该是导出的 .json）：\n" + System.IO.Path.GetFileName(picked), "好");
				return;
			}
			System.IO.Directory.CreateDirectory(XyDirs.ConfigDir);
			System.IO.File.WriteAllText(ScrapeRuleStore.FilePath, text, new System.Text.UTF8Encoding(false));
			ScrapeRuleStore.Load();
			try { ScrapeRuleStore.Save(); } catch { }   // 导入后立刻自动保存一份带日期备份
			RebuildList();
			int n = ScrapeRuleStore.Infos().Count;
			await DisplayAlertAsync("导入成功", "已从应用内文件导入：" + System.IO.Path.GetFileName(picked) + "\n共 " + n + " 个来源（所有类型）。", "好");
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("导入失败", ex.Message, "好");
		}
	}

	private void RebuildList()
	{
		_list.Children.Clear();
		try
		{
			ScrapeRuleStore.Load();   // 先 Load：触发 Kind 迁移，再列
			List<ScrapeRuleStore.ScrapeRuleInfo> infos = ScrapeRuleStore.Infos()
				.Where(x => x != null && x.Rule != null && !string.IsNullOrEmpty(x.Rule.Kind))
				.ToList();
			if (infos.Count == 0)
			{
				_list.Children.Add(new Label { Text = "还没有抓取源", FontSize = 11, TextColor = SubColor });
				return;
			}
			foreach (var g in infos.GroupBy(x => x.Rule.Kind))
			{
				string kind = g.Key;
				bool expanded = _expandedKinds.Contains(kind);
				VerticalStackLayout box = new VerticalStackLayout { Spacing = 6, IsVisible = expanded };
				foreach (ScrapeRuleStore.ScrapeRuleInfo info in g) box.Children.Add(BuildCard(info));
				Button head = SmallBtn((expanded ? "▾ " : "▸ ") + kind + "（" + g.Count() + " 个来源）");
				head.HorizontalOptions = LayoutOptions.Fill;
				head.FontSize = 12;
				head.FontAttributes = FontAttributes.Bold;
				head.BackgroundColor = Color.FromArgb("#EAF1FF");
				head.TextColor = Accent;
				head.Clicked += delegate
				{
					bool now = !_expandedKinds.Contains(kind);
					if (now) _expandedKinds.Add(kind); else _expandedKinds.Remove(kind);
					box.IsVisible = now;
					head.Text = (now ? "▾ " : "▸ ") + kind + "（" + g.Count() + " 个来源）";
				};
				// 用户要求：每个类型加一个「➕ 添加」：粘贴网址 → AI 识别匹配 → 成功后保存，给这个类型加一个来源
				Button addBtn = SmallBtn("➕ 添加");
				addBtn.FontSize = 12;
				addBtn.BackgroundColor = Color.FromArgb("#E7F7EE");
				addBtn.TextColor = Color.FromArgb("#1F7A45");
				addBtn.Padding = new Thickness(10, 0);
				addBtn.Clicked += async delegate { await AddSourceToKindAsync(kind); };
				// 用户要求：每个类型后面再加「🗑 删除」，可随时删掉整个类型
				Button delTypeBtn = SmallBtn("🗑 删除");
				delTypeBtn.FontSize = 12;
				delTypeBtn.BackgroundColor = Color.FromArgb("#FFF0F0");
				delTypeBtn.TextColor = Color.FromArgb("#C62828");
				delTypeBtn.Padding = new Thickness(10, 0);
				delTypeBtn.Clicked += async delegate
				{
					try
					{
						List<ScrapeRuleStore.ScrapeRuleInfo> toDelete = g.ToList();
						bool yes = await DisplayAlertAsync("删除类型", "删除「" + kind + "」及其 " + toDelete.Count + " 个来源？删除后抓取里不再出现这个类型。", "删除", "取消");
						if (!yes) return;
						int okN = 0;
						foreach (ScrapeRuleStore.ScrapeRuleInfo info in toDelete)
						{
							string err2;
							if (ScrapeRuleStore.Remove(info.Rule.Id, out err2)) okN++;
						}
						// 类型整类删除：内置类型也要真的不出现（写 hiddenKinds，不写死代码）
						try { ScrapeRuleStore.HideKind(kind); } catch { }
						ShowPageStatus("✓ 已删除类型「" + kind + "」（" + okN + " 个来源）", false);
						RebuildList();
					}
					catch (Exception ex)
					{
						try { ShowPageStatus("删除失败：" + ex.Message, true); } catch { }
					}
				};
				Grid headRow = new Grid { ColumnSpacing = 6 };
				headRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
				headRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
				headRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
				headRow.Add(head, 0, 0);
				headRow.Add(addBtn, 1, 0);
				headRow.Add(delTypeBtn, 2, 0);
				_list.Children.Add(headRow);
				_list.Children.Add(box);
			}
		}
		catch (Exception ex)
		{
			_pageStatus.Text = "读取抓取源失败：" + ex.Message;
			_pageStatus.TextColor = Hit;
		}
	}

	private View BuildCard(ScrapeRuleStore.ScrapeRuleInfo info)
	{
		Border card = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E3E8EF"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 9 },
			Padding = new Thickness(9, 7)
		};
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 3 };

		Grid line1 = new Grid { ColumnSpacing = 6 };
		line1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		line1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		line1.Add(new Label
		{
			Text = info.Rule.Name,
			FontSize = 12.5F,
			FontAttributes = FontAttributes.Bold,
			TextColor = info.IsDisabled ? SubColor : TitleColor,
			LineBreakMode = LineBreakMode.TailTruncation
		}, 0, 0);
		line1.Add(new Label
		{
			Text = info.Badge,
			FontSize = 9.5F,
			TextColor = info.IsDisabled ? SubColor : (info.IsBuiltin ? Accent : Ok),
			VerticalOptions = LayoutOptions.Center
		}, 1, 0);
		v.Children.Add(line1);

		string srcUrl = (info.Rule.Url ?? "").Trim();
		Label urlLine = new Label
		{
			Text = "类型：" + info.Rule.Kind + "　" + srcUrl,
			FontSize = 9.5F,
			TextColor = SubColor,
			LineBreakMode = LineBreakMode.TailTruncation
		};
		if (srcUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
		{
			urlLine.TextDecorations = TextDecorations.Underline;
			TapGestureRecognizer urlTap = new TapGestureRecognizer();
			urlTap.Tapped += async delegate
			{
				bool ok = await QFApp.Services.Alook.OpenAsync(srcUrl);
				ShowPageStatus(ok ? "✓ 已用 Alook 打开网址" : "打不开网址（检查 Alook 是否安装）", !ok);
			};
			urlLine.GestureRecognizers.Add(urlTap);
		}
		v.Children.Add(urlLine);
		if (!string.IsNullOrEmpty(info.Rule.Notes))
		{
			string n = info.Rule.Notes.Replace("\r", "").Replace("\n", " · ");
			if (n.Length > 120) n = n.Substring(0, 120) + "…";
			v.Children.Add(new Label { Text = n, FontSize = 9, TextColor = Color.FromArgb("#7C8CA0"), LineBreakMode = LineBreakMode.TailTruncation });
		}

		HorizontalStackLayout row = new HorizontalStackLayout { Spacing = 6 };
		if (srcUrl.StartsWith("http", StringComparison.OrdinalIgnoreCase))
		{
			Button openNew = SmallBtn("🌐 Alook 打开");
			openNew.BackgroundColor = Color.FromArgb("#E7F7EE");
			openNew.TextColor = Color.FromArgb("#1F7A45");
			openNew.Clicked += async delegate
			{
				bool ok = await QFApp.Services.Alook.OpenAsync(srcUrl);
				ShowPageStatus(ok ? "✓ 已用 Alook 打开网址" : "打不开网址（检查 Alook 是否安装）", !ok);
			};
			row.Children.Add(openNew);
		}
		Button edit = SmallBtn("✎ 编辑");
		edit.Clicked += delegate { OpenEditForm(info); };
		row.Children.Add(edit);
		Button test = SmallBtn("🧪 测试");
		// 用户要求：列表里的「测试」只在原地测能不能抓到，不要打开编辑/匹配页
		Label testOut = new Label
		{
			FontSize = 10.5F,
			TextColor = SubColor,
			LineBreakMode = LineBreakMode.WordWrap,
			IsVisible = false,
			Margin = new Thickness(0, 2, 0, 0)
		};
		test.Clicked += async delegate
		{
			if (test.IsEnabled == false) return;
			test.IsEnabled = false;
			testOut.IsVisible = true;
			testOut.TextColor = SubColor;
			testOut.Text = "测试中：抓取并解析…";
			try
			{
				bool pass = await TestRuleAsync(info.Rule, "", testOut);
				try { ShowPageStatus(pass ? "✓ 测试通过：" + info.Rule.Name : "✗ 测试没通过：" + info.Rule.Name, !pass); } catch { }
			}
			catch (Exception ex)
			{
				testOut.TextColor = Hit;
				testOut.Text = "❌ 测试异常：" + ex.Message;
			}
			finally
			{
				test.IsEnabled = true;
			}
		};
		row.Children.Add(test);
		if (info.IsBuiltin)
		{
			Button toggle = SmallBtn(info.IsDisabled ? "启用" : "禁用");
			toggle.Clicked += async delegate { await ToggleBuiltinAsync(info); };
			row.Children.Add(toggle);
		}
		Button del = SmallBtn("🗑 删除");
		del.TextColor = Hit;
		del.Clicked += async delegate { await DeleteInfoAsync(info); };
		row.Children.Add(del);
		v.Children.Add(row);
		v.Children.Add(testOut);
		card.Content = v;
		return card;
	}

	private static Button SmallBtn(string text)
	{
		return new Button
		{
			Text = text,
			FontSize = 10.5F,
			HeightRequest = 28,
			Padding = new Thickness(9, 0),
			CornerRadius = 7,
			BackgroundColor = Color.FromArgb("#F1F3F5"),
			TextColor = TitleColor
		};
	}

	private async Task ToggleBuiltinAsync(ScrapeRuleStore.ScrapeRuleInfo info)
	{
		string error;
		bool ok;
		if (info.IsDisabled)
		{
			ScrapeRule rule = info.Rule.Clone();
			rule.Enabled = true;
			ok = ScrapeRuleStore.Update(rule, out error);
		}
		else
		{
			ok = ScrapeRuleStore.Remove(info.Rule.Id, out error);
		}
		ShowPageStatus(ok ? (info.IsDisabled ? "✓ 已启用" : "✓ 已禁用（内置源不删除，可再启用）") : "操作失败：" + error, !ok);
		RebuildList();
		ApplyAiMode();
	}

	// ================= 表单：新增 / 编辑 =================

	private void OpenNewForm()
	{
		_editingId = "";
		_editingInfo = null;
		_name.Text = "";
		_kind.Text = "自定义";
		_url.Text = AiUrl();
		_listPattern.Text = "";
		_itemPattern.Text = "";
		_contentPattern.Text = "";
		_marker.Text = "";
		_headers.Text = "";
		_cookies.Text = "";
		_encoding.SelectedIndex = 0;
		_retry.Text = "1";
		_useWebView.IsToggled = false;
		_enabled.IsToggled = true;
		_notes.Text = "";
		_testPeriod.Text = _aiPeriod.Text;
		_formTitle.Text = "新增抓取源";
		_deleteBtn.IsVisible = false;
		_resetBtn.IsVisible = false;
		_formStatus.Text = "填好网址和正文正则后先点「🧪 测试这条规则」。";
		_formStatus.TextColor = SubColor;
		_form.IsVisible = true;
		ScrollFormIntoView();
	}

	private void OpenEditForm(ScrapeRuleStore.ScrapeRuleInfo info)
	{
		if (info == null || info.Rule == null) return;
		_editingId = info.Rule.Id ?? "";
		_editingInfo = info;
		ScrapeRule r = info.Rule;
		_name.Text = r.Name ?? "";
		_kind.Text = r.Kind ?? "";
		_url.Text = r.Url ?? "";
		_listPattern.Text = r.ListPattern ?? "";
		_itemPattern.Text = r.ItemPattern ?? "";
		_contentPattern.Text = r.ContentPattern ?? "";
		_marker.Text = r.Marker ?? "";
		_headers.Text = r.Headers ?? "";
		_cookies.Text = r.Cookies ?? "";
		_encoding.SelectedIndex = EncodingIndex(r.Encoding);
		_retry.Text = Math.Max(0, Math.Min(3, r.RetryCount)).ToString();
		_useWebView.IsToggled = r.UseWebView;
		_enabled.IsToggled = r.Enabled;
		_notes.Text = r.Notes ?? "";
		_testPeriod.Text = _aiPeriod.Text;
		_formTitle.Text = "编辑：" + r.Name + "（" + info.Badge + "）";
		_deleteBtn.IsVisible = true;
		_deleteBtn.Text = info.IsBuiltin ? "🚫 禁用" : "🗑 删除";
		_resetBtn.IsVisible = info.IsBuiltin;
		_formStatus.Text = "";
		_formStatus.TextColor = SubColor;
		_form.IsVisible = true;
		ScrollFormIntoView();
	}

	private void ScrollFormIntoView()
	{
		try
		{
			Dispatcher.DispatchSafe("ScrapeSourcePage", async delegate
			{
				await Task.Delay(80);
				try { await _scroll.ScrollToAsync(_form, ScrollToPosition.Start, true); } catch { }
			});
		}
		catch
		{
		}
	}

	private static int EncodingIndex(string enc)
	{
		enc = (enc ?? "").Trim().ToLowerInvariant();
		if (enc == "utf-8" || enc == "utf8") return 1;
		if (enc == "gbk" || enc == "gb2312") return 2;
		if (enc == "gb18030") return 3;
		return 0;
	}

	private static string EncodingValue(int index)
	{
		if (index == 1) return "utf-8";
		if (index == 2) return "gbk";
		if (index == 3) return "gb18030";
		return "";
	}

	/// <summary>类型填成一肖/七尾且正文正则还空着时，自动用内置模板补一份，降低配置门槛。</summary>
	private void FillKindTemplateIfEmpty()
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(_itemPattern.Text)) return;
			string kind = (_kind.Text ?? "").Trim();
			ScrapeRule t = ScrapeRuleStore.TemplateFor(kind);
			if (string.IsNullOrEmpty(t.ItemPattern)) return;
			_itemPattern.Text = t.ItemPattern;
			if (string.IsNullOrEmpty(_contentPattern.Text)) _contentPattern.Text = t.ContentPattern ?? "";
			if (string.IsNullOrEmpty(_marker.Text)) _marker.Text = t.Marker ?? "";
		}
		catch
		{
		}
	}

	private ScrapeRule BuildRuleFromForm()
	{
		string kind = (_kind.Text ?? "").Trim();
		if (kind.Length == 0) kind = "自定义";
		FillKindTemplateIfEmpty();

		ScrapeRule r = _editingInfo != null && _editingInfo.Rule != null
			? _editingInfo.Rule.Clone()
			: ScrapeRuleStore.TemplateFor(kind);
		r.Id = _editingId;
		r.Name = (_name.Text ?? "").Trim();
		r.Kind = kind;
		r.Url = (_url.Text ?? "").Trim();
		r.ListPattern = (_listPattern.Text ?? "").Trim();
		r.ItemPattern = (_itemPattern.Text ?? "").Trim();
		r.ContentPattern = (_contentPattern.Text ?? "").Trim();
		r.Marker = (_marker.Text ?? "").Trim();
		r.Headers = (_headers.Text ?? "").Trim();
		r.Cookies = (_cookies.Text ?? "").Trim();
		r.Encoding = EncodingValue(_encoding.SelectedIndex);
		r.Notes = (_notes.Text ?? "").Trim();
		r.UseWebView = _useWebView.IsToggled;
		r.Enabled = _enabled.IsToggled;
		int retry;
		r.RetryCount = int.TryParse((_retry.Text ?? "").Trim(), out retry) ? Math.Max(0, Math.Min(3, retry)) : 1;
		return r;
	}

	private async Task SaveFormAsync()
	{
		// 手动字段已由 AI 接管：没正则时先按类型用内置模板补；还空着就自动跑一次 AI 识别
		try
		{
			FillKindTemplateIfEmpty();
			if (string.IsNullOrWhiteSpace(_itemPattern.Text))
			{
				string u = (_url.Text ?? "").Trim();
				if (ScrapeRuleAi.ApiKey.Length > 0 && u.Length > 0 && !_aiBusy)
				{
					ShowFormStatus("正在让 AI 自动匹配规则…", false);
					_aiUrl.Text = u;
					if (string.IsNullOrWhiteSpace((_aiWant.Text ?? "").Trim()))
						_aiWant.Text = (((_kind.Text ?? "").Trim()) + " " + ((_name.Text ?? "").Trim())).Trim();
					await GenerateAiAsync(false);
					FillKindTemplateIfEmpty();
				}
				if (string.IsNullOrWhiteSpace(_itemPattern.Text))
				{
					ShowFormStatus("还没匹配到规则：请先关掉表单，点上方「🤖 AI 匹配」识别一下再保存。", true);
					return;
				}
			}
		}
		catch { }
		ScrapeRule r = BuildRuleFromForm();
		string error;
		bool ok = _editingId.Length == 0
			? ScrapeRuleStore.Add(r, out error)
			: ScrapeRuleStore.Update(r, out error);
		if (!ok)
		{
			ShowFormStatus("❌ " + error, true);
			await DisplayAlertAsync("保存失败", error, "好");
			return;
		}
		ShowFormStatus("✓ 已保存并立即生效（配置已自动备份，旧的备份已删）。", false);
		ShowPageStatus("✓ 已保存：" + r.Name + "（" + r.Kind + "）", false);
		_form.IsVisible = false;
		RebuildList();
		ApplyAiMode();
		await Task.CompletedTask;
	}

	private async Task DeleteFormAsync()
	{
		if (string.IsNullOrEmpty(_editingId))
		{
			_form.IsVisible = false;
			return;
		}
		bool builtin = _editingInfo != null && _editingInfo.IsBuiltin;
		bool ok = await DisplayAlertAsync(
			builtin ? "禁用这条内置源？" : "删除这条自建源？",
			builtin
				? "内置源不能删除，会改成「禁用」；以后可以再启用，已改过的字段保留。"
				: "删除后不可恢复（XY\\抓取源.json 里这条会去掉）。",
			builtin ? "禁用" : "删除", "取消");
		if (!ok) return;

		string error;
		bool done = ScrapeRuleStore.Remove(_editingId, out error);
		if (!done) { ShowFormStatus("❌ " + error, true); return; }
		_form.IsVisible = false;
		ShowPageStatus(builtin ? "✓ 已禁用（可再启用）" : "✓ 已删除", false);
		RebuildList();
		ApplyAiMode();
	}

	private async Task ResetFormAsync()
	{
		if (string.IsNullOrEmpty(_editingId) || _editingInfo == null) return;
		bool ok = await DisplayAlertAsync("恢复内置默认",
			"会删掉这条内置源在 XY\\抓取源.json 里的所有修改（地址/正则/启用状态），恢复成代码里的默认值。继续？",
			"恢复", "取消");
		if (!ok) return;
		string error;
		if (!ScrapeRuleStore.Reset(_editingId, out error)) { ShowFormStatus("❌ " + error, true); return; }
		_form.IsVisible = false;
		ShowPageStatus("✓ 已恢复内置默认", false);
		RebuildList();
		ApplyAiMode();
	}

	private async Task DeleteInfoAsync(ScrapeRuleStore.ScrapeRuleInfo info)
	{
		bool builtin = info.IsBuiltin;
		bool ok = await DisplayAlertAsync("删除来源",
			builtin
				? "删除内置来源「" + info.Rule.Name + "」？\n会从列表移除；以后可用上方「↺ 恢复内置默认」找回。"
				: "删除来源「" + info.Rule.Name + "」？\n删除后不可恢复。",
			"删除", "取消");
		if (!ok) return;
		string error;
		// 内置源（含改过的/已禁用的）之前只改 enabled，列表里还在 → 看起来“删除不了”；
		// 现在删除内置源 = 写 hiddenSources 从列表隐藏，可恢复。
		bool done = builtin
			? ScrapeRuleStore.HideSource(info.Rule.Id, out error)
			: ScrapeRuleStore.Remove(info.Rule.Id, out error);
		if (done)
		{
			ShowPageStatus("✓ 已删除：" + info.Rule.Name, false);
			if (_editingId == info.Rule.Id) _form.IsVisible = false;
			RebuildList();
			ApplyAiMode();
		}
		else
		{
			ShowPageStatus("删除失败：" + error, true);
		}
	}

	private Task TestFormAsync()
	{
		return TestRuleAsync(BuildRuleFromForm(), _testPeriod.Text, _formStatus);
	}

	/// <summary>抓一遍规则并显示：成功/失败条数 + 前 5 条「标题→值」。不保存。</summary>
	private async Task<bool> TestRuleAsync(ScrapeRule rule, string periodText, Label output)
	{
		if (_cts != null)
		{
			ShowLabel(output, "正在运行，请稍候…", SubColor);
			return false;
		}
		string name = rule.Name;
		if (string.IsNullOrWhiteSpace(name)) rule.Name = "测试规则";
		string error = ScrapeRuleStore.Validate(rule);
		rule.Name = name;
		if (error.Length > 0)
		{
			ShowLabel(output, "❌ " + error, Hit);
			return false;
		}

		int wantPeriod = ParsePeriod(periodText);
		_cts = new CancellationTokenSource();
		_testBtn.IsEnabled = false;
		ShowLabel(output, "测试中：抓取并解析…", SubColor);
		try
		{
			Progress<string> progress = new(delegate (string s)
			{
				try { ShowLabel(output, "测试中：" + (s ?? "").Trim(), SubColor); } catch { }
			});
			SourceResult sr = await SourceScraper.TestAsync(rule, progress, _cts.Token);
			string report = BuildTestReport(sr, wantPeriod, out bool pass);
			ShowLabel(output, report, pass ? Ok : Hit);
			return pass;
		}
		catch (OperationCanceledException)
		{
			ShowLabel(output, "已中断。", SubColor);
			return false;
		}
		catch (Exception ex)
		{
			ShowLabel(output, "❌ 测试异常：" + ex.GetType().Name + "：" + ex.Message, Hit);
			return false;
		}
		finally
		{
			_cts?.Dispose();
			_cts = null;
			_testBtn.IsEnabled = true;
		}
	}

	private static string BuildTestReport(SourceResult sr, int wantPeriod, out bool pass)
	{
		pass = false;
		if (sr == null) return "❌ 没有返回结果。";
		if (!string.IsNullOrEmpty(sr.Error)) return "❌ " + sr.Error;

		int target = wantPeriod > 0 ? wantPeriod : sr.LatestPeriod;
		List<StatRow> rows = sr.Rows.Where(x => x.Period == target).ToList();
		List<StatFail> fails = sr.Fails.Where(x => x.Period == target).ToList();
		if (rows.Count == 0 && fails.Count == 0 && sr.Rows.Count > 0 && wantPeriod > 0)
		{
			return "❌ 只抓到第 " + sr.LatestPeriod + " 期，没有第 " + wantPeriod + " 期。"
				+ "（已解析 " + sr.Rows.Count + " 条其它期）";
		}
		if (rows.Count == 0 && fails.Count == 0 && sr.Rows.Count == 0)
			return "❌ 没有解析到值：检查「正文正则」的 (?<value>…) 是否和页面结构对得上。"
				+ "（列表条目 " + sr.EntryCount + " 个）";

		pass = rows.Count > 0;
		StringBuilder sb = new StringBuilder();
		sb.Append(pass ? "✅ 测试通过" : "⚠️ 有内容但没解析出合法值")
			.Append("：第 ").Append(target).Append(" 期抓到 ").Append(rows.Count).Append(" 条，失败 ").Append(fails.Count)
			.Append(" 条；列表条目 ").Append(sr.EntryCount).Append(" 个");
		int n = 0;
		foreach (StatRow r in rows)
		{
			if (n >= 5) break;
			sb.Append("\n· ").Append(r.Period).Append("期 ")
				.Append(ShortTitle(r)).Append(" → ").Append(r.Value);
			n++;
		}
		if (rows.Count > 5) sb.Append("\n…还有 ").Append(rows.Count - 5).Append(" 条");
		foreach (StatFail f in fails.Take(2))
			sb.Append("\n✗ ").Append(ShortTitle(f)).Append("：").Append(f.Reason);
		return sb.ToString();
	}

	private static string ShortTitle(StatRow r)
	{
		return ShortTitle(r.Title, r.Source);
	}

	private static string ShortTitle(StatFail f)
	{
		return ShortTitle(f.Title, f.Source);
	}

	private static string ShortTitle(string title, string fallback)
	{
		string s = string.IsNullOrWhiteSpace(title) ? (fallback ?? "") : title;
		s = (s ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
		return s.Length > 28 ? s.Substring(0, 28) + "…" : s;
	}

	// ================= AI 配规则 =================

	private string AiUrl()
	{
		string u = (_aiUrl.Text ?? "").Trim();
		if (u.Length == 0) u = (_url.Text ?? "").Trim();
		return u;
	}

	/// <summary>顶部「🤖 AI 匹配」：展开 AI 表单（网址必填，类型/名称与结果示例可选），开始识别后自动填表并测试。</summary>
	private void OpenAiMatch()
	{
		try
		{
			_aiPanel.IsVisible = true;
			_aiToggle.IsVisible = false;
			if ((_aiWant.Text ?? "").Trim().Length == 0)
			{
				string k = (_kind.Text ?? "").Trim();
				if (k.Length > 0) _aiWant.Text = k;
			}
			SetAiStatus("填网址（必填）；类型/名称、结果示例可选 → 点「🚀 开始识别」，AI 自动填好 4 个字段并测试。", false);
			_ = _scroll.ScrollToAsync(_aiUrl, ScrollToPosition.Start, true);
		}
		catch { }
	}

	private void ApplyAiMode()
	{
		bool hasKey = ScrapeRuleAi.ApiKey.Length > 0;
		_aiTitle.Text = hasKey ? "🤖 AI 配规则" : "📋 粘贴 HTML 手动配（未填 API Key）";
		_aiToggle.Text = hasKey ? "🤖 让 AI 帮我配" : "📋 粘贴 HTML 手动配";
		_aiGenerateBtn.IsVisible = hasKey;
		_aiWebViewBtn.IsVisible = true;
		_aiRefreshBtn.IsVisible = true;
		if (!hasKey)
		{
			SetAiStatus("没有读到 DeepSeek API Key（到 AI 页面填 ai_key 后即可自动识别）。"
				+ "填好 Key 后这里会自动变成「让 AI 帮我配」，点一下就能自动生成规则并测试。", false);
		}
		else if (!_aiPanel.IsVisible)
		{
			SetAiStatus("", false);
		}
	}

	private async Task GenerateAiAsync(bool retry, bool autoRetried = false)
	{
		if (_aiBusy) return;
		if (ScrapeRuleAi.ApiKey.Length == 0)
		{
			ApplyAiMode();
			SetAiStatus("请先在 AI 页面填写 DeepSeek API Key。", true);
			return;
		}
		string url = AiUrl();
		string reason;
		if (!SourceScraper.IsAllowedUrl(url, out reason))
		{
			SetAiStatus("❌ " + reason, true);
			return;
		}
		string want = (_aiWant.Text ?? "").Trim();
		string aiSample = (_aiSample.Text ?? "").Trim();
		if (aiSample.Length > 0) want = (want.Length > 0 ? want + "\n" : "") + "结果示例：" + aiSample;
		if (want.Length == 0)
		{
			SetAiStatus("先写一句「要抓什么」（例如：抓这个站的一肖，每期一个生肖）。", true);
			return;
		}
		_aiBusy = true;
		if (!retry) { _lastAiRaw = ""; _lastAiFailure = ""; }
		_aiGenerateBtn.IsEnabled = false;
		_aiRetryBtn.IsEnabled = false;
		_aiRetryBtn.IsVisible = false;
		_aiResult.IsVisible = false;
		_cts = new CancellationTokenSource();
		try
		{
			// 手动粘贴的 HTML 优先（读取失败/没 Key 时用），并按 URL 缓存
			string pasted = (_aiHtml.Text ?? "").Trim();
			if (pasted.Length > 200) ScrapeRuleAi.PutCachedHtml(url, pasted);
			else if (!retry) ScrapeRuleAi.ClearHtmlCache(url);

			Progress<string> progress = new(delegate (string s)
			{
				try { SetAiStatus(s ?? "", false); } catch { }
			});
			SetAiStatus(retry ? "让 AI 再试一次…" : "开始…", false);
			ScrapeRuleAi.AiResult ar = await ScrapeRuleAi.GenerateAsync(url, want,
				retry ? _lastAiRaw : "", retry ? _lastAiFailure : "", false, progress, _cts.Token);

			if (!ar.Ok)
			{
				HandleAiError(ar);
				return;
			}
			_lastAiRaw = ar.Raw;
			SetAiStatus("AI 给了 " + ar.Candidates.Count + " 条候选，开始逐条自动测试…", false);

			List<string> failures = new List<string>();
			for (int i = 0; i < ar.Candidates.Count; i++)
			{
				ScrapeRuleAi.Candidate c = ar.Candidates[i];
				SetAiStatus("测试候选 " + (i + 1) + "/" + ar.Candidates.Count + "：" + (c.Name ?? c.Kind) + " …", false);
				ScrapeRule rule = RuleFromCandidate(c, url, want);
				string err = ScrapeRuleStore.Validate(rule);
				if (err.Length > 0)
				{
					failures.Add("候选 " + (i + 1) + "：正则无效（" + err + "）");
					continue;
				}

				int wantPeriod = ParsePeriod(_aiPeriod.Text);
				SourceResult sr;
				try
				{
					Progress<string> tp = new(delegate (string s)
					{
						try { SetAiStatus("测试候选 " + (i + 1) + "/" + ar.Candidates.Count + "：" + (s ?? "").Trim(), false); } catch { }
					});
					sr = await SourceScraper.TestAsync(rule, tp, _cts.Token);
				}
				catch (OperationCanceledException)
				{
					SetAiStatus("已中断。", false);
					return;
				}
				catch (Exception ex)
				{
					failures.Add("候选 " + (i + 1) + "：测试异常（" + ex.Message + "）");
					continue;
				}

				// 抓到的值像期号（358/358期/第358期）→ 抓错成期数了，直接判失败，让 AI 改抓具体号码/内容
				if (ScrapeRuleAi.ValuesLookLikePeriod(sr))
				{
					failures.Add("候选 " + (i + 1) + "：抓到的值是期号（" + ScrapeRuleAi.ValueSample(sr) + "），不是你要的具体号码/内容");
					continue;
				}
				string report = BuildTestReport(sr, wantPeriod, out bool pass);
				if (!pass)
				{
					failures.Add("候选 " + (i + 1) + "：" + OneLine(report));
					continue;
				}

				// 通过：填表单 + 展示这一次的测试结果（不重复抓取）
				FillFormFromCandidate(c, url, want);
				try
				{
					string tip = (want ?? "").Trim();
					if (tip.Length > 24) tip = tip.Substring(0, 24);
					if (((_name.Text ?? "").Trim().Length == 0) && tip.Length > 0) _name.Text = tip;
					if (((_kind.Text ?? "").Trim().Length == 0) && tip.Length > 0)
					{
						int dash = tip.IndexOf('-');
						_kind.Text = dash > 0 ? tip.Substring(0, dash) : tip;
					}
					_ = _scroll.ScrollToAsync(_name, ScrollToPosition.Start, true);
				}
				catch { }
				_aiResult.Text = report;
				_aiResult.TextColor = Ok;
				_aiResult.IsVisible = true;
				_lastAiFailure = "";
				_aiRetryBtn.IsVisible = false;
				// 用户要求：AI 测通就自动保存并生效，不用再手动点保存；不对的话在下面继续跟 AI 说
				SetAiStatus("✅ 候选 " + (i + 1) + " 通过，正在自动保存并生效…", false);
				try { await SaveFormAsync(); } catch { }
				if (_form != null && _form.IsVisible)
				{
					SetAiStatus("⚠️ 测通了但自动保存失败（看下面表单提示）；核对后点「💾 保存并生效」，或跟 AI 说继续改。", true);
					return;
				}
				SetAiStatus("✅ AI 已自动保存并生效：类型「" + rule.Kind + "」，来源「" + rule.Name + "」；不对可在下面继续跟 AI 说，或点「🤖 去 AI 助手聊」。", false);
				return;
			}

			_lastAiFailure = string.Join("\n", failures);
			_aiResult.Text = _lastAiFailure;
			_aiResult.TextColor = Hit;
			_aiResult.IsVisible = true;
			// 全是“抓到期号/没抓到号码”这类错 → 自动带上失败原因让 AI 再试一次，不用用户点
			bool periodFail = false;
			foreach (string f in failures) { if (f.Contains("期号") || f.Contains("不是你要的")) { periodFail = true; break; } }
			if (periodFail && !autoRetried)
			{
				SetAiStatus("AI 把期号当结果了，正在自动让它改抓具体号码再试一次…", false);
				_aiBusy = false;
				try { _aiGenerateBtn.IsEnabled = true; _aiRetryBtn.IsEnabled = true; } catch { }
				try { _cts?.Dispose(); _cts = null; } catch { }
				try { await GenerateAiAsync(true, true); } catch { }
				return;
			}
			SetAiStatus("❌ AI 给的 " + ar.Candidates.Count + " 条都没抓到。可以在下面直接跟 AI 说哪里不对，或点「🔁 让 AI 再试一次」。", true);
			_aiRetryBtn.IsVisible = true;
		}
		catch (OperationCanceledException)
		{
			SetAiStatus("已取消。", false);
		}
		catch (Exception ex)
		{
			SetAiStatus("❌ 生成失败：" + ex.GetType().Name + "：" + ex.Message, true);
		}
		finally
		{
			_aiBusy = false;
			_aiGenerateBtn.IsEnabled = true;
			_aiRetryBtn.IsEnabled = true;
			_cts?.Dispose();
			_cts = null;
		}
	}

	/// <summary>用户补充一句“哪里不对/要怎么改”，带上一次输出和失败原因让抓取 AI 重做（可多轮累积）。</summary>
	private async Task SendAiFeedbackAsync()
	{
		try
		{
			string fb = (_aiChat.Text ?? "").Trim();
			if (fb.Length == 0) { SetAiStatus("先写一句哪里不对、要怎么改（例如：要抓36码的具体号码，不是期号）", true); return; }
			if (_aiBusy) { SetAiStatus("AI 正在识别，等它跑完再说…", false); return; }
			_aiChat.Text = "";
			string old = (_aiWant.Text ?? "").Trim();
			_aiWant.Text = (old.Length > 0 ? old + "\n" : "") + "用户补充要求：" + fb;
			_aiResult.IsVisible = true;
			_aiResult.TextColor = TitleColor;
			_aiResult.Text = "你：" + fb + "\n正在让 AI 按这个要求重做…";
			await GenerateAiAsync(true);
		}
		catch (Exception ex) { SetAiStatus("发送补充要求失败：" + ex.Message, true); }
	}

	/// <summary>把当前网址/类型/需求带到主页 AI，和它多轮聊着改规则（它有网页读取 + 保存/替换规则工具）。</summary>
	private void OpenMainAiForScrape()
	{
		try
		{
			string url = AiUrl();
			string kind = (_kind.Text ?? "").Trim();
			string want = (_aiWant.Text ?? "").Trim();
			string cur = _editingId.Length > 0 ? ("当前要改的来源：" + ((_name.Text ?? "").Trim()) + "（Id " + _editingId + "）") : "";
			string prompt = "帮我弄一个抓取源：网址 " + url
				+ "；类型 " + (kind.Length > 0 ? kind : "（未填，你按页面判断）")
				+ "；我要抓：" + (want.Length > 0 ? want : "页面里的具体号码/数值（不要抓期号）") + "。"
				+ (cur.Length > 0 ? "\n" + cur : "")
				+ "\n请先看这个网页，找出能抓到我真正要的具体号码/值的规则（不能把期号当值），测试通过后直接用 save_source_rule 或 ai_make_source(replace=...) 保存/替换；抓不到就告诉我卡在哪，我们继续聊着改。";
			TabbedPage tabs = Application.Current != null ? Application.Current.MainPage as TabbedPage : null;
			if (tabs == null) { SetAiStatus("找不到 AI 页签，请手动切到 AI 页发消息。", true); return; }
			AiPage ai = null;
			foreach (Page ch in tabs.Children)
			{
				NavigationPage np = ch as NavigationPage;
				if (np == null || np.Navigation == null) continue;
				foreach (Page pg in np.Navigation.NavigationStack) if (pg is AiPage a) { ai = a; break; }
				if (ai != null) break;
			}
			if (ai == null) { SetAiStatus("找不到 AI 页面，请手动切到 AI 页发消息。", true); return; }
			foreach (Page ch in tabs.Children) if (ch.Title == "AI") { tabs.CurrentPage = ch; break; }
			ai.OpenWithPrompt(prompt);
		}
		catch (Exception ex) { SetAiStatus("打开 AI 助手失败：" + ex.Message, true); }
	}

	private void HandleAiError(ScrapeRuleAi.AiResult ar)
	{
		string kind = ar.ErrorKind ?? "";
		if (kind == "nokey")
		{
			ApplyAiMode();
			SetAiStatus("请先在 AI 页面填写 DeepSeek API Key。", true);
			return;
		}
		if (kind == "fetch")
		{
			SetAiStatus("❌ " + ar.Error + "\n可以点「🌐 内置浏览器读取」，或把网页源码粘到下面再试。", true);
			_aiRetryBtn.IsVisible = true;
			return;
		}
		if (kind == "http" || kind == "format" || kind == "network")
		{
			SetAiStatus("❌ " + ar.Error + "\n可以点「🔁 让 AI 再试一次」（会带上失败原因）。", true);
			_aiRetryBtn.IsVisible = true;
			return;
		}
		SetAiStatus("❌ " + ar.Error, true);
	}

	private ScrapeRule RuleFromCandidate(ScrapeRuleAi.Candidate c, string url, string want)
	{
		string fixedKind = ScrapeRuleAi.NormalizeKind(c.Kind, want);
		ScrapeRule r = ScrapeRuleStore.TemplateFor(fixedKind);
		r.Id = "";
		r.Name = string.IsNullOrWhiteSpace(c.Name) ? "AI-" + fixedKind : c.Name.Trim();
		r.Kind = fixedKind;
		r.Url = url;
		r.ListPattern = (c.ListPattern ?? "").Trim();
		r.ItemPattern = (c.ItemPattern ?? "").Trim();
		r.ContentPattern = (c.ContentPattern ?? "").Trim();
		r.Notes = AiNotes(want, c.Notes);
		r.Enabled = true;
		return r;
	}

	private static string AiNotes(string want, string aiNotes)
	{
		string s = "由 AI 生成于 " + DateTime.Now.ToString("yyyy-MM-dd HH:mm") + "\n需求：" + (want ?? "").Trim();
		if (!string.IsNullOrWhiteSpace(aiNotes)) s += "\nAI 说明：" + aiNotes.Trim();
		return s;
	}

	private void FillFormFromCandidate(ScrapeRuleAi.Candidate c, string url, string want)
	{
		FillKindTemplateIfEmpty();
		string fixedKind2 = ScrapeRuleAi.NormalizeKind(c.Kind, want);
		_name.Text = string.IsNullOrWhiteSpace(c.Name) ? "AI-" + fixedKind2 : c.Name.Trim();
		_kind.Text = fixedKind2;
		_url.Text = url;
		_listPattern.Text = (c.ListPattern ?? "").Trim();
		_itemPattern.Text = (c.ItemPattern ?? "").Trim();
		_contentPattern.Text = (c.ContentPattern ?? "").Trim();
		_marker.Text = "";
		_notes.Text = AiNotes(want, c.Notes);
		_enabled.IsToggled = true;
		_testPeriod.Text = _aiPeriod.Text;
		if (_editingId.Length == 0) _formTitle.Text = "新增抓取源（AI 生成）";
		_form.IsVisible = true;
		ScrollFormIntoView();
	}

	/// <summary>
	/// 没 Key / 网页抓不到时的保底：用用户粘贴的 HTML 建一条源（缓存起来），
	/// 打开表单让用户手动填正文正则，再走「测试这条规则」。
	/// </summary>
	private async Task UsePastedHtmlAsync()
	{
		string url = AiUrl();
		string reason;
		if (!SourceScraper.IsAllowedUrl(url, out reason))
		{
			SetAiStatus("❌ " + reason, true);
			return;
		}
		string html = (_aiHtml.Text ?? "").Trim();
		if (html.Length < 100)
		{
			SetAiStatus("先把网页源码粘到下面的框里（至少几百个字符）。", true);
			return;
		}
		ScrapeRuleAi.PutCachedHtml(url, html);
		OpenNewForm();
		_url.Text = url;
		if (string.IsNullOrWhiteSpace(_contentPattern.Text)
			&& (html.Contains("class=\"content\"") || html.Contains("class='content'")))
			_contentPattern.Text = "<div[^>]*class=[\"']content[\"'][^>]*>([\\s\\S]*?)</div>";
		_formStatus.Text = "已用粘贴的 HTML（已缓存）。填好「正文正则」后点「🧪 测试这条规则」验证。";
		_formStatus.TextColor = SubColor;
		SetAiStatus("✓ 已把粘贴的 HTML 记到这条源上，接着填正文正则即可。", false);
		await Task.CompletedTask;
	}

	private async Task ReadWithWebViewAsync()
	{
		string url = AiUrl();
		string reason;
		if (!SourceScraper.IsAllowedUrl(url, out reason))
		{
			SetAiStatus("❌ " + reason, true);
			return;
		}
		SetAiStatus("用内置浏览器打开…（最多等 35 秒）", false);
		_aiWebViewBtn.IsEnabled = false;
		try
		{
			string html = await ScrapeWebView.FetchHtmlAsync(url, TimeSpan.FromSeconds(35));
			if (string.IsNullOrEmpty(html))
			{
				SetAiStatus("❌ 内置浏览器没取到内容（网页可能禁止嵌入/加载超时）。可以改「粘贴网页源码」。", true);
				return;
			}
			ScrapeRuleAi.PutCachedHtml(url, html);
			SetAiStatus("✓ 已用内置浏览器读取 " + html.Length + " 字符（已缓存，生成时直接用）。", false);
		}
		catch (Exception ex)
		{
			SetAiStatus("❌ 内置浏览器读取失败：" + ex.Message, true);
		}
		finally
		{
			_aiWebViewBtn.IsEnabled = true;
		}
	}

	// ================= 小工具 =================

	private void ShowFormStatus(string text, bool bad)
	{
		ShowLabel(_formStatus, text, bad ? Hit : Ok);
	}

	private void SetAiStatus(string text, bool bad)
	{
		ShowLabel(_aiStatus, text, bad ? Hit : SubColor);
	}

	private static void ShowLabel(Label label, string text, Color color)
	{
		if (label == null) return;
		try
		{
			label.Text = text ?? "";
			label.TextColor = color;
		}
		catch
		{
		}
	}

	private void ShowPageStatus(string text, bool bad)
	{
		ShowLabel(_pageStatus, text, bad ? Hit : Ok);
	}

	private static string OneLine(string s)
	{
		if (string.IsNullOrEmpty(s)) return "";
		string t = s.Replace("\r", " ").Replace("\n", " ").Trim();
		return t.Length > 160 ? t.Substring(0, 160) + "…" : t;
	}

	/// <summary>期号输入：343 / 343期 / 第343期 / 2026-343 都取 343；留空返回 0。</summary>
	private static int ParsePeriod(string text)
	{
		if (string.IsNullOrWhiteSpace(text)) return 0;
		MatchCollection ms = Regex.Matches(text, @"\d+");
		int period = 0;
		foreach (Match m in ms)
		{
			string s = m.Value;
			if (s.Length >= 4 && s.StartsWith("20", StringComparison.Ordinal) && s.Length > 4) s = s.Substring(4);
			if (int.TryParse(s, out int p) && p > 0 && p < 1000) period = p;
		}
		return period;
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		try { ScrapeRuleStore.BackupNow(); } catch { }
		try
		{
			ApplyAiMode();
			RebuildList();
			string pk = PendingKind; string pu = PendingUrl;
			PendingKind = ""; PendingUrl = "";
			if (!string.IsNullOrWhiteSpace(pk))
				Dispatcher.Dispatch(async delegate { try { await AddSourceToKindAsync(pk, pu); } catch { } });
		}
		catch
		{
		}
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		try
		{
			_cts?.Cancel();
		}
		catch
		{
		}
	}
}
