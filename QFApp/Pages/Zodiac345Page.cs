using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;
using Microsoft.Maui.Layouts;

namespace QFApp.Pages;

/// <summary>
/// 在线抓取统计（三/四/五肖 · 多源在线抓，由 Pythonista 脚本改写）：
/// 抓列表页 → 逐篇文章解析「【人名】N肖：【生肖】」→ 按人名去重 → 分次数统计（带校验）。
/// </summary>
public class Zodiac345Page : ContentPage
{
	private const string Zodiac = "鼠牛虎兔龙蛇马羊猴鸡狗猪";
	private static readonly string[] BadWords =
	{
		"资料", "公开", "澳门", "提供", "本期", "上期", "点击", "预测", "文章", "更多",
		"查看", "首页", "上一页", "下一页", "记录", "投注", "娱乐", "记住网址", "中特",
		"参赛", "发表", "开奖", "直播"
	};

	private static readonly HttpClient Http = CreateClient();

	/// <summary>三四五肖默认列表地址（一肖模式的地址来自 ScrapeRule，不在这里写）。</summary>
	private const string Default345Url = "https://aa.5705755.com/Article/ar_list/id/75/p/1.html";
	/// <summary>删除/恢复下拉的序号 → 肖数（1 = 一肖）。</summary>
	private static readonly int[] KindValues = { 3, 4, 5, 1 };

	private readonly Entry _url = new() { Text = Default345Url, FontSize = 11 };
	private readonly Entry _qi = new() { Text = "读取中…", Placeholder = "期号", Keyboard = Keyboard.Numeric, FontSize = 11.5, HeightRequest = 28, WidthRequest = 62, HorizontalTextAlignment = TextAlignment.Center };
	private readonly Entry _qiN = new() { Text = "1", Keyboard = Keyboard.Numeric, FontSize = 12, WidthRequest = 46, HorizontalTextAlignment = TextAlignment.Center };
	private readonly Label _qiNote = new() { FontSize = 11, TextColor = Color.FromArgb("#8A97A5"), LineBreakMode = LineBreakMode.WordWrap, Margin = new Thickness(4, 0, 4, 2) };
	private readonly Label _status = new() { Text = "准备就绪", FontSize = 11, TextColor = Color.FromArgb("#8A97A5") };
	private readonly Label _headLabel = new() { Text = "🐲 在线抓取统计", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1F2A36"), VerticalOptions = LayoutOptions.Center };
	private readonly Editor _out = new() { IsReadOnly = true, FontSize = 11, FontFamily = "Menlo", BackgroundColor = Colors.White, HeightRequest = 200 };
	private readonly Picker _kind = new() { Title = "肖数" };
	/// <summary>统计类型：三/四/五肖（ar_list 全量）、一肖（多源）、七尾（多源），以及抓取源里自定义的任意类型。</summary>
	private readonly Picker _mode = new() { Title = "统计类型" };
	private FlexLayout _modeChips;
	private readonly List<Button> _modeChipButtons = new();
	private readonly List<int> _modeChipOrder = new();
	private int _modeDragFrom = -1;
	private int _modeDragTo = -1;
	private double _modeDragTx, _modeDragTy;
	/// <summary>类型下拉的取值（和 Items 一一对应；空串 = 三/四/五肖）。</summary>
	private readonly List<string> _modeKinds = new() { "三肖", "四肖", "五肖", "七尾" };
	private bool _rebuildingModes;
	/// <summary>「来源」按钮：展开/收起多选；多源模式下才显示。</summary>
	private readonly Button _srcBtn = new() { Text = "来源：", FontSize = 11, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = Color.FromArgb("#1F2A36") };
	/// <summary>「⚙ 抓取源」：打开管理页（新增/编辑/测试/AI 配规则）。</summary>
	private readonly Button _srcMgrBtn = new() { Text = "⚙ 抓取源", FontSize = 11, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B") };
	private readonly VerticalStackLayout _srcPanel = new() { Spacing = 2, IsVisible = false };
	private readonly List<(ScrapeRule rule, CheckBox box)> _srcChecks = new();
	private Grid _delRow;
	private VerticalStackLayout _failPanel;
	private readonly List<FailItem> _runFails = new List<FailItem>();
	private readonly Entry _delNo = new() { Placeholder = "删编号，如 1,3,5", FontSize = 12 };
	private readonly Button _run;
	private Button _runAll;
	private bool _allRunning;
	private bool _allMode;
	/// <summary>
	/// 抓取进度卡（手动模式）：三肖/四肖/五肖按「第 N/40 页」，一肖/七尾按「第 i/n 个来源」。
	/// 和查询/统计/方案用同一张 CalcProgressCard，暂停靠 XyProgress.Paused + 循环里的
	/// XyProgress.Checkpoint() 真的停，中断靠 CTS + Checkpoint 抛异常真的断。
	/// </summary>
	private CalcProgressCard _calcCard;
	private VerticalStackLayout _histInlineHost;
	private int _pageNo;
	/// <summary>三四五肖列表页上限：源码列表地址 /p/{0}.html 从 1 翻到 40。</summary>
	private const int MaxListPages = 40;
	private int _srcDone;
	private int _srcTotal;
	/// <summary>多源（一肖/七尾）最近一次的结果，重绘统计时要用。</summary>
	private MultiStatResult _last;

	private readonly Dictionary<int, Dictionary<string, string>> _data = new()
	{
		{ 3, new Dictionary<string, string>() },
		{ 4, new Dictionary<string, string>() },
		{ 5, new Dictionary<string, string>() },
		{ 1, new Dictionary<string, string>() }
	};

	private readonly Dictionary<int, Dictionary<string, int>> _idx = new()
	{
		{ 3, new Dictionary<string, int>() },
		{ 4, new Dictionary<string, int>() },
		{ 5, new Dictionary<string, int>() },
		{ 1, new Dictionary<string, int>() }
	};

	private readonly Dictionary<int, HashSet<int>> _deleted = new()
	{
		{ 3, new HashSet<int>() },
		{ 4, new HashSet<int>() },
		{ 5, new HashSet<int>() },
		{ 1, new HashSet<int>() }
	};

	private string _ql = "本期";
	private CancellationTokenSource _cts;

	private VerticalStackLayout _advPanel;

	public Zodiac345Page()
	{
		Title = "在线抓取统计";
		BackgroundColor = Color.FromArgb("#EEF4FF");

		VerticalStackLayout root = new() { Spacing = 5, Padding = new Thickness(6) };
		// 标题行：左边文字，右边挂当年生肖图标（随年份变）
		Grid headRow = new() { ColumnSpacing = 8 };
		headRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		headRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		headRow.Add(_headLabel, 0, 0);		try
		{
			headRow.Add(QFApp.Services.ZodiacIcon.Chip(QFApp.Services.ZodiacIcon.CurrentYear(),
				Color.FromArgb("#E8EFFF"), Color.FromArgb("#1F2A36")), 1, 0);
		}
		catch
		{
		}
		root.Children.Add(headRow);

		// 统计类型：小标签自动换行（一行放不下就排下一行），全部一屏看完
		ApplyModeKinds(new List<string> { "三肖", "四肖", "五肖", "七尾" }, "三肖");
		_mode.SelectedIndex = 0;
		_mode.IsVisible = false;
		VerticalStackLayout typeCol = new() { Spacing = 2 };
		typeCol.Children.Add(new Label { Text = "类型", FontSize = 11, TextColor = Color.FromArgb("#1F2A36") });
		_modeChips = new FlexLayout { Wrap = FlexWrap.Wrap, Direction = FlexDirection.Row, AlignItems = FlexAlignItems.Start, JustifyContent = FlexJustify.Start };
		RebuildModeChips();
		typeCol.Children.Add(_modeChips);
		typeCol.Children.Add(_mode);
		root.Children.Add(typeCol);

		// 多源模式：来源多选（勾选要合并统计的站点/专栏）+ 抓取源管理入口
		_srcBtn.Clicked += delegate { _srcPanel.IsVisible = !_srcPanel.IsVisible; };
		_srcMgrBtn.Clicked += async delegate { await OpenSourceManagerAsync(); };
		// 用户要求：抓取页上方加「＋ 新建类型」——命名 + 粘网址 → AI 匹配 → 保存成新类型
		Button newKindBtn = new() { Text = "＋ 新建类型", FontSize = 11, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#E7F7EE"), TextColor = Color.FromArgb("#1F7A45"), Padding = new Thickness(8, 0) };
		newKindBtn.Clicked += async delegate
		{
			try
			{
				string name = await DisplayPromptAsync("新建类型", "类型名称（例如：平特一肖 / 七尾 / 杀一尾）", "下一步", "取消", "", -1, Keyboard.Text);
				if (string.IsNullOrWhiteSpace(name)) return;
				name = name.Trim();
				string url = await DisplayPromptAsync("新建类型 · " + name, "粘贴要抓的网址（http/https）", "开始识别", "取消", "https://…", -1, Keyboard.Url);
				if (string.IsNullOrWhiteSpace(url)) return;
				ScrapeSourcePage.QueueAdd(name, url.Trim());
				await OpenSourceManagerAsync();
			}
			catch (Exception ex)
			{
				try { _status.Text = "新建类型失败：" + ex.Message; } catch { }
			}
		};
		Grid srcRow = new() { ColumnSpacing = 6 };
		srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		srcRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		srcRow.Add(_srcBtn, 0, 0);
		srcRow.Add(_srcMgrBtn, 1, 0);
		srcRow.Add(newKindBtn, 2, 0);
		root.Children.Add(srcRow);
		root.Children.Add(_srcPanel);

		root.Children.Add(_url);

		// 用户要求：只把期号框和开始按钮缩小并排一行，其他保持原先款式
		Grid runRow = new() { ColumnSpacing = 4 };
		runRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		runRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(56) });
		runRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		runRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		runRow.Add(new Label { Text = "期号", FontSize = 10.5F, TextColor = Color.FromArgb("#1F2A36"), VerticalOptions = LayoutOptions.Center }, 0, 0);
		runRow.Add(_qi, 1, 0);
		Button run = new() { Text = "▶ 开始抓取", FontSize = 12F, FontAttributes = FontAttributes.Bold, CornerRadius = 8, HeightRequest = 30, Padding = new Thickness(2, 0), BackgroundColor = Color.FromArgb("#5856D6"), TextColor = Colors.White };
		run.Clicked += async delegate { QFApp.Services.RunGuard.ArmUser(); await RunAsync(); };
		_run = run;
		runRow.Add(run, 2, 0);
		// 一键全部自动抓取：所有类型依次抓（多源类型默认用全部来源）
		Button runAll = new() { Text = "⚡ 一键全部抓取", FontSize = 11.5F, FontAttributes = FontAttributes.Bold, CornerRadius = 8, HeightRequest = 30, Padding = new Thickness(2, 0), BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White };
		runAll.Clicked += async delegate { QFApp.Services.RunGuard.ArmUser(); await RunAllAsync(); };
		_runAll = runAll;
		runRow.Add(runAll, 3, 0);
		root.Children.Add(runRow);

		// 高级 / 手动（默认收起）：手动网址、抓取源管理、删除号码都在这里
		Button advToggle = new() { Text = "⚙ 高级 / 手动 ▾", FontSize = 11, CornerRadius = 8, HeightRequest = 30, HorizontalOptions = LayoutOptions.Start, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = Color.FromArgb("#1F2A36") };
		VerticalStackLayout advPanel = new() { Spacing = 6, IsVisible = false };
		advToggle.Clicked += delegate
		{
			advPanel.IsVisible = !advPanel.IsVisible;
			advToggle.Text = advPanel.IsVisible ? "⚙ 高级 / 手动 ▴" : "⚙ 高级 / 手动 ▾";
		};
		advPanel.Children.Add(new Label { Text = "手动网址（可选；默认用抓取源里的网址）", FontSize = 10.5F, TextColor = Color.FromArgb("#8A97A5") });
		advPanel.Children.Add(_url);
		advPanel.Children.Add(_srcMgrBtn);
		_advPanel = advPanel;
		root.Children.Add(advToggle);
		root.Children.Add(advPanel);

		Grid bar = new() { ColumnSpacing = 6 };
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = 70 });
		bar.Add(_status, 0, 0);
		Button copy = new() { Text = "复制", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#34C759"), TextColor = Colors.White };
		copy.Clicked += async delegate
		{
			if ((_out.Text ?? "").Length == 0) { await DisplayAlert("提示", "还没有结果", "好"); return; }
			await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(_out.Text);
			_status.Text = "✓ 已复制";
			_status.TextColor = Color.FromArgb("#34C759");
		};
		bar.Add(copy, 1, 0);
		Grid copyRow = new() { ColumnSpacing = 6 };
		copyRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		copyRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		copyRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		copyRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button copyAll = new() { Text = "📋 复制全部", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White };
		copyAll.Clicked += async delegate { await CopyStatsAsync(); };   // 复制全部 = 只复制统计块
		Button copyZodiac = new() { Text = "复制为 生肖", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B") };
		copyZodiac.Clicked += async delegate { await CopyResultAsync(true); };
		copyRow.Add(copyAll, 0, 0);
		Button copyStats = new() { Text = "📋 复制统计", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B") };
		copyStats.Clicked += async delegate { await CopyStatsAsync(); };
		copyRow.Add(copyZodiac, 1, 0);
		copyRow.Add(copyStats, 2, 0);
		Button copyFail = new() { Text = "📋 复制失败", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#FFF3E0"), TextColor = Color.FromArgb("#8A4B00") };
		copyFail.Clicked += async delegate
		{
			try
			{
				List<string> fl = new List<string>();
				if (_last != null) fl.AddRange(BuildFailSourceLines(_last, _last.Period));
				try { foreach (FailItem fi in _runFails) fl.Add(FailLine(fi)); } catch { }
				if (fl.Count == 0) { _status.Text = "没有失败/没抓到的来源"; return; }
				await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(string.Join("\n", fl));
				_status.Text = "✓ 已复制 " + fl.Count + " 个失败来源（含网址）";
				_status.TextColor = Color.FromArgb("#34C759");
			}
			catch (Exception ex) { _status.Text = "复制失败：" + ex.Message; }
		};
		copyRow.Add(copyFail, 4, 0);
		// 用户要求：抓取页也要有清空（只清结果，不动类型/期数/来源设置）
		Button clearAll = new() { Text = "🗑 清空", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = Color.FromArgb("#444C57") };
		clearAll.Clicked += delegate
		{
			try
			{
				_out.Text = "";
				try { if (_failPanel != null) { _failPanel.Children.Clear(); _failPanel.IsVisible = false; } } catch { }
				_status.Text = "已清空结果（类型/期数/来源保留）";
			}
			catch { }
		};
		copyRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		copyRow.Add(clearAll, 3, 0);
		root.Children.Add(copyRow);
		root.Children.Add(bar);

		// 抓取进度（和查询/统计/方案同一张卡）：进度条 + 暂停/继续 + 中断；
		// 中断后结果区固定写「已中断：已抓 N/M 页」（三四五肖）或「已中断：已抓 i/n 个来源」（一肖/七尾）。
		_calcCard = new CalcProgressCard();
		_calcCard.Interrupted += delegate { try { _cts?.Cancel(); } catch { } };
		root.Children.Add(_calcCard);



		// 用户要求：删掉「三肖 / 删编号 / 删除 / 恢复」这一整行（界面太空、用不上）

		// 失败来源面板：放到结果上方，网址旁边直接有「📋 复制网址」按钮（点网址本身也能复制）
		_failPanel = new VerticalStackLayout { Spacing = 6, IsVisible = false };
		root.Children.Add(_failPanel);
		// 用户要求：没结果时不要留一大块白框；有抓取结果/提示时自动显示
		_out.IsVisible = false;
		_out.TextChanged += delegate
		{
			try { _out.IsVisible = !string.IsNullOrWhiteSpace(_out.Text); } catch { }
		};
		root.Children.Add(_out);

		// 用户要求：历史记录加「导入/导出」（备份全部类型的历史，换机/重装后可恢复）
		Grid histIO = new Grid { ColumnSpacing = 6, Margin = new Thickness(0, 8, 0, 0) };
		histIO.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		histIO.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		Button expHist = new() { Text = "📤 导出历史记录", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#E7F7EE"), TextColor = Color.FromArgb("#1F7A45") };
		expHist.Clicked += async delegate { await ExportHistoryAsync(); };
		Button impHist = new() { Text = "📥 导入历史记录", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B") };
		impHist.Clicked += async delegate { await ImportHistoryAsync(); };
		histIO.Add(expHist, 0, 0);
		histIO.Add(impHist, 1, 0);
		root.Children.Add(histIO);
		// 用户要求：结果框下面直接显示历史记录（不用再点进历史页）；未开奖的预测期标红
		root.Children.Add(new Label { Text = "📜 历史记录（最新在上；未开奖的预测期标红）", FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1F2A36"), Margin = new Thickness(0, 8, 0, 0) });
		_histInlineHost = new VerticalStackLayout { Spacing = 8 };
		root.Children.Add(_histInlineHost);
		Content = new ScrollView { Content = root };

		_mode.SelectedIndexChanged += delegate { if (!_rebuildingModes) { RebuildModeChips(); ApplyMode(); } };
		ApplyMode();
	}

	/// <summary>当前类型：三肖/四肖/五肖（各自独立）或抓取源里定义的 Kind（一肖 / 七尾 / 自定义）。</summary>
	private string CurrentKind
	{
		get
		{
			int i = _mode.SelectedIndex;
			return i >= 0 && i < _modeKinds.Count && _modeKinds[i].Length > 0 ? _modeKinds[i] : "三肖";
		}
	}

	/// <summary>三肖/四肖/五肖：走内置 ar_list 列表抓取，但每次只算选中的那一种，分开存档。</summary>
	private static bool Is345Kind(string k) { return k == "三肖" || k == "四肖" || k == "五肖"; }
	private static int CountOf345Kind(string k) { return k == "四肖" ? 4 : (k == "五肖" ? 5 : 3); }
	private bool IsMultiMode => CurrentKind.Length > 0 && !Is345Kind(CurrentKind);

	/// <summary>
	/// 按抓取源里现有的 Kind 重建类型下拉（内置固定 一肖/七尾，自定义类型追加在后面），
	/// 尽量保持当前选择。抓取源管理页保存后返回这里就会刷新。
	/// </summary>
	/// <summary>统计类型：后台读 ScrapeRuleStore（可能读盘），回主线程只重建 Picker。</summary>
	/// <summary>清洗类型名：去掉「（…）/(…)」后缀和空格，防止旧值（一肖（多源））混进下拉。</summary>
	/// <summary>显示名/旧名 → 存储 key（尾数（七尾）→七尾、平特一肖保持不变）。</summary>
	private static string StoreKind(string k)
	{
		string s = CleanKind(k);
		// 先判更具体的名字，避免「一肖中特/二肖中特/杀一肖」都被 Contains("一肖") 归成一类
		if (s.Contains("平特一尾") || s.Contains("平特尾")) return "平特一尾";
		if (s.Contains("平特一肖")) return "平特一肖";
		if (s.Contains("平特肖")) return "平特肖";
		if (s.Contains("杀一肖")) return "杀一肖";
		if (s.Contains("一肖中特")) return "一肖中特";
		if (s.Contains("二肖中特")) return "二肖中特";
		if (s.Contains("杀一尾")) return "杀一尾";
		if (s.Contains("杀半波")) return "杀半波";
		if (s.Contains("七尾") || s.Contains("尾数")) return "七尾";
		if (s.Contains("三肖") || s.Contains("345")) return "三肖";
		if (s.Contains("四肖")) return "四肖";
		if (s.Contains("五肖")) return "五肖";
		return s;
	}

	private static string CleanKind(string k)
	{
		if (string.IsNullOrEmpty(k)) return "";
		string s = Regex.Replace(k, @"[（(][^）)]*[）)]", "");
		s = s.Replace(" ", "").Replace("　", "").Trim();
		return s;
	}

	private void RefreshModeList()
	{
		string keep = CurrentKind;
		// 类型只来自用户自建规则（XY\抓取源.json / 抓取规则.json），不再硬编码内置类型
		// 内置三档 + 用户自建；三/四/五肖（空 kind）不参与一肖/七尾的多源逻辑
		// 类型严格来自用户规则；"" = 三/四/五肖（内置 ar_list 三档）
		// 内置：三四五肖(空 kind)、一肖、七尾；用户/内置规则带来的类型按顺序追加
		// 用户最新口径：一肖 与 一肖中特 是两种不同类型，都要显示（一肖=am1x 整页；一肖中特=①肖行；二肖中特=②肖行）
		// 用户最终口径：只留「一肖中特」，不再单列「一肖」（三/四/五肖、一肖中特、二肖中特、平特一肖、七尾、杀一肖…）
		// 用户最新口径：三肖 / 四肖 / 五肖 分开，不再合成「三/四/五肖」；七尾保留
		List<string> kinds = new List<string> { "三肖", "四肖", "五肖", "七尾" };
		try
		{
			foreach (ScrapeRule r in ScrapeRuleStore.Current)
			{
				if (r == null || string.IsNullOrEmpty(r.Kind)) continue;
				string ck0 = CleanKind(r.Kind);
				if (ck0 == "一肖") continue;   // 「一肖」与「一肖中特」重复，不列
				// 用户要求：49论坛新增的类型全部去掉（九肖/八肖/七尾/六尾/二波/三头 中特）
				if (ck0 == "九肖中特" || ck0 == "八肖中特" || ck0 == "七尾中特" || ck0 == "六尾中特" || ck0 == "二波中特" || ck0 == "三头中特") continue;
				if (ck0.Length > 0 && !kinds.Contains(ck0)) kinds.Add(ck0);
			}
		}
		catch { }
		// 已有历史存档的类型也列出来（导入的备份里可能有当前没有抓取源的类型；不列出来就切不过去、看不到）
		try
		{
			string histRoot = System.IO.Path.Combine(XyDirs.Root, "自定义统计");
			if (System.IO.Directory.Exists(histRoot))
			{
				foreach (string d in System.IO.Directory.GetDirectories(histRoot))
				{
					string hk = CleanKind(System.IO.Path.GetFileName(d));
					if (hk.Length == 0 || hk == "一肖") continue;
					if (!kinds.Contains(hk)) kinds.Add(hk);
				}
			}
		}
		catch { }
		// 长按删除过的类型不再显示；若抓取源里重新加了同类型的来源则自动恢复
		try
		{
			List<string> hidden = HiddenKindTokens();
			if (hidden.Count > 0)
			{
				HashSet<string> present = new HashSet<string>();
				foreach (ScrapeRule r in ScrapeRuleStore.Current) { if (r != null && !string.IsNullOrEmpty(r.Kind)) present.Add(CleanKind(r.Kind)); }
				bool changed = false;
				for (int hi = hidden.Count - 1; hi >= 0; hi--) { string hk = HiddenTokenToKey(hidden[hi]); if (hk.Length > 0 && present.Contains(hk)) { hidden.RemoveAt(hi); changed = true; } }
				if (changed) SaveHiddenKindTokens(hidden);
				kinds.RemoveAll(k => hidden.Contains(KindToken(k)));
			}
		}
		catch { }
		ApplyModeKinds(kinds, keep);
	}

	/// <summary>主线程：只做 Picker 重建（数据已由 RefreshModeList 后台算好）。</summary>
	/// <summary>类型标签：横向滑动的按钮条（点一下切换类型）。</summary>
	private List<int> ModeDisplayOrder()
	{
		List<int> all = new List<int>();
		for (int i = 0; i < _mode.Items.Count; i++) all.Add(i);
		try
		{
			string saved = Microsoft.Maui.Storage.Preferences.Default.Get("ui.kind_order", "") ?? "";
			if (saved.Length == 0) return all;
			List<int> ordered = new List<int>();
			foreach (string p in saved.Split('|'))
			{
				string s = (p ?? "").Trim(); if (s.Length == 0) continue;
				for (int i = 0; i < _mode.Items.Count; i++)
				{
					if (!ordered.Contains(i) && string.Equals((_mode.Items[i] ?? "").ToString(), s, StringComparison.Ordinal)) { ordered.Add(i); break; }
				}
			}
			foreach (int i in all) if (!ordered.Contains(i)) ordered.Add(i);
			return ordered;
		}
		catch { return all; }
	}
	
	private void RebuildModeChips()
	{
		try
		{
			if (_modeChips == null) return;
			_modeChips.Children.Clear();
			_modeChipButtons.Clear();
			_modeChipOrder.Clear();
			foreach (int i in ModeDisplayOrder())
			{
				int idx = i;
				bool sel = i == _mode.SelectedIndex;
				string text = _mode.Items[i] == null ? "" : _mode.Items[i].ToString();
				Button b = new Button
				{
					Text = text,
					FontSize = 11,
					HeightRequest = 26,
					MinimumHeightRequest = 24,
					Padding = new Thickness(9, 0),
					CornerRadius = 13,
					Margin = new Thickness(0, 0, 4, 4),
					BackgroundColor = sel ? Color.FromArgb("#5856D6") : Color.FromArgb("#F1F3F5"),
					TextColor = sel ? Colors.White : Color.FromArgb("#1F2A36"),
					HorizontalOptions = LayoutOptions.Start
				};
				FlexLayout.SetGrow(b, 0);
				FlexLayout.SetBasis(b, FlexBasis.Auto);
				b.Clicked += delegate { try { _mode.SelectedIndex = idx; } catch { } };
				DragGestureRecognizer drag = new DragGestureRecognizer { CanDrag = true };
				drag.DragStarting += delegate (object s2, DragStartingEventArgs e2) { try { e2.Data.Properties["kindLabel"] = text; } catch { } };
				b.GestureRecognizers.Add(drag);
				DropGestureRecognizer drop = new DropGestureRecognizer { AllowDrop = true };
				drop.Drop += delegate (object s2, DropEventArgs e2) { try { object v = null; if (e2.Data.Properties.TryGetValue("kindLabel", out v)) ReorderKindChip((v ?? "").ToString(), text); e2.Handled = true; } catch { } };
				b.GestureRecognizers.Add(drop);
				_modeChips.Children.Add(b);
				_modeChipButtons.Add(b);
				_modeChipOrder.Add(i);
				#if IOS
				HookKindLongPress(b, text, _modeKinds.Count > i ? _modeKinds[i] : "");
				#endif
			}
		}
		catch { }
	}
	
	private void ReorderKindChip(string fromLabel, string toLabel)
	{
		try
		{
			string a = (fromLabel ?? "").Trim(), b = (toLabel ?? "").Trim();
			if (a.Length == 0 || b.Length == 0 || a == b) return;
			int from = -1, to = -1;
			for (int k = 0; k < _modeChipOrder.Count; k++)
			{
				string lbl = (_mode.Items[_modeChipOrder[k]] ?? "").ToString().Trim();
				if (lbl == a && from < 0) from = k;
				if (lbl == b && to < 0) to = k;
			}
			if (from < 0 || to < 0 || from == to) return;
			int item = _modeChipOrder[from];
			_modeChipOrder.RemoveAt(from);
			_modeChipOrder.Insert(to, item);
			List<string> names = new List<string>();
			foreach (int k in _modeChipOrder) names.Add((_mode.Items[k] ?? "").ToString().Trim());
			try { Microsoft.Maui.Storage.Preferences.Default.Set("ui.kind_order", string.Join("|", names)); } catch { }
			RebuildModeChips();
		}
		catch { }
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
	
	private async System.Threading.Tasks.Task DeleteKindAsync(string label, string kind)
	{
		try
		{
			bool ok = await DisplayAlertAsync("删除类型", "确定删除类型「" + label + "」？会删除它的历史存档，并隐藏抓取源里的这个类型。", "删除", "取消");
			if (!ok) return;
			// 1) 隐藏抓取源里这个类型的所有来源
			try
			{
				List<string> toHide = new List<string>();
				foreach (ScrapeRuleStore.ScrapeRuleInfo info in ScrapeRuleStore.Infos())
				{
					if (info == null || info.Rule == null) continue;
					string nm = (info.Rule.Kind ?? "").Trim();
					if (nm.Length > 0 && CleanKind(nm) == kind) toHide.Add(nm);
				}
				foreach (string nm in toHide) { try { ScrapeRuleStore.HideKind(nm); } catch { } }
			}
			catch { }
			// 2) 删除该类型的历史存档目录
			try
			{
				string dir = Zodiac345Store.DirOf(kind);
				if (!string.IsNullOrEmpty(dir) && System.IO.Directory.Exists(dir)) System.IO.Directory.Delete(dir, true);
			try { Zodiac345Store.DeleteAutoBackups(kind); } catch { }
			}
			catch { }
			// 3) 记住删除，不再显示
			try { List<string> hidden = HiddenKindTokens(); string tok = KindToken(kind); if (!hidden.Contains(tok)) { hidden.Add(tok); SaveHiddenKindTokens(hidden); } } catch { }
			// 4) 刷新类型条
			try { RefreshModeList(); } catch { }
			try { if (IsMultiMode) RebuildSources(); } catch { }
			try { _status.Text = "已删除类型「" + label + "」"; } catch { }
		}
		catch (Exception ex)
		{
			try { _status.Text = "删除类型失败：" + ex.Message; } catch { }
		}
	}
	
	#if IOS
	private void HookKindLongPress(Button b, string label, string kind)
	{
		if (b == null) return;
		if (b.Handler != null) AttachKindLongPress(b, label, kind);
		b.HandlerChanged += delegate { AttachKindLongPress(b, label, kind); };
	}
	
	private void AttachKindLongPress(Button b, string label, string kind)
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
				try { if (gr == null || gr.State != UIKit.UIGestureRecognizerState.Began) return; _ = DeleteKindAsync(label, kind); } catch { }
			});
			lp.MinimumPressDuration = 0.5;
			lp.CancelsTouchesInView = false;
			view.UserInteractionEnabled = true;
			view.AddGestureRecognizer(lp);
		}
		catch { }
	}
	#endif
	
	private void OnModeChipPan(int bi, PanUpdatedEventArgs e)
	{
		try
		{
			if (bi < 0 || bi >= _modeChipButtons.Count) return;
			if (e.StatusType == GestureStatus.Started)
			{
				_modeDragFrom = bi; _modeDragTo = bi; _modeDragTx = 0; _modeDragTy = 0;
			}
			else if (e.StatusType == GestureStatus.Running)
			{
				_modeDragTx = e.TotalX; _modeDragTy = e.TotalY;
				if (Math.Abs(e.TotalX) + Math.Abs(e.TotalY) < 10) return;
				Button from = _modeChipButtons[_modeDragFrom];
				from.Opacity = 0.55;
				Rect fb = from.Bounds;
				double px = fb.X + fb.Width / 2 + e.TotalX;
				double py = fb.Y + fb.Height / 2 + e.TotalY;
				int nearest = _modeDragTo; double best = double.MaxValue;
				for (int k = 0; k < _modeChipButtons.Count; k++)
				{
					Rect bb = _modeChipButtons[k].Bounds;
					double dx = px - (bb.X + bb.Width / 2); double dy = py - (bb.Y + bb.Height / 2);
					double d = dx * dx + dy * dy;
					if (d < best) { best = d; nearest = k; }
				}
				if (nearest != _modeDragTo)
				{
					for (int k = 0; k < _modeChipButtons.Count; k++) { _modeChipButtons[k].BorderWidth = 0; }
					_modeDragTo = nearest;
					_modeChipButtons[_modeDragTo].BorderColor = Color.FromArgb("#5856D6");
					_modeChipButtons[_modeDragTo].BorderWidth = 2;
				}
			}
			else if (e.StatusType == GestureStatus.Completed || e.StatusType == GestureStatus.Canceled)
			{
				bool moved = Math.Abs(_modeDragTx) + Math.Abs(_modeDragTy) >= 12;
				int from = _modeDragFrom, to = _modeDragTo;
				_modeDragFrom = -1; _modeDragTo = -1;
				if (moved && from >= 0 && to >= 0 && from != to && from < _modeChipOrder.Count && to < _modeChipOrder.Count)
				{
					int item = _modeChipOrder[from];
					_modeChipOrder.RemoveAt(from);
					_modeChipOrder.Insert(to, item);
					List<string> names = new List<string>();
					foreach (int k in _modeChipOrder) names.Add((_mode.Items[k] ?? "").ToString().Trim());
					try { Microsoft.Maui.Storage.Preferences.Default.Set("ui.kind_order", string.Join("|", names)); } catch { }
					RebuildModeChips();
				}
				else if (!moved && from >= 0 && from < _modeChipOrder.Count)
				{
					try { _mode.SelectedIndex = _modeChipOrder[from]; } catch { }
					RebuildModeChips();
				}
				else RebuildModeChips();
			}
		}
		catch { }
	}
	
	private void ApplyModeKinds(List<string> kinds, string keep)
	{
		int oldIndex = _mode.SelectedIndex;
		_rebuildingModes = true;
		try
		{
			_modeKinds.Clear();
			_modeKinds.AddRange(kinds);
			_mode.Items.Clear();
			if (kinds.Count == 0)
			{
				_mode.Items.Add("还没有类型，点「新建类型」");
				_mode.SelectedIndex = 0;
				try { if (_run != null) _run.IsEnabled = false; } catch { }
				try { _status.Text = "还没有抓取类型：点「＋ 新建类型」自己命名并填网址。"; } catch { }
				return;
			}
			try { if (_run != null) _run.IsEnabled = true; } catch { }
			// 三肖/四肖/五肖各自独立；其它显示清洗后的用户名字
			int idx = -1;
			for (int i = 0; i < kinds.Count; i++)
			{
				string k = kinds[i];
				string show = k.Length == 0 ? "三肖" : CleanKind(k);
				_mode.Items.Add(show);
				if (k == keep && idx < 0) idx = i;
			}
			_mode.SelectedIndex = idx >= 0 ? idx : 0;
			RebuildModeChips();
		}
		finally
		{
			_rebuildingModes = false;
		}
		if (_mode.SelectedIndex != oldIndex) ApplyMode();
	}

	private async Task OpenSourceManagerAsync()
	{
		try
		{
			await Navigation.PushAsync(new ScrapeSourcePage());
		}
		catch
		{
			try { await Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(new NavigationPage(new ScrapeSourcePage()))); } catch { }
		}
	}

	protected override void OnAppearing()
	{
		long __uiT = QFApp.Services.UiPerf.Begin();
		base.OnAppearing();
		try
		{
			RefreshModeList();
			_ = UpdateQiAsync();
			if (IsMultiMode) RebuildSources();
			_ = ReloadInlineHistoryAsync();
		}
		catch
		{
		}
		QFApp.Services.UiPerf.End("生肖345页", __uiT);
	}

	/// <summary>导出全部历史记录：写 JSON 到缓存目录，再走系统分享面板（存储到文件/微信/网盘）。</summary>
	private async Task ExportHistoryAsync()
	{
		try
		{
			int n;
			string err;
			string json = Zodiac345Store.ExportHistoryJson(out n, out err);
			if (!string.IsNullOrEmpty(err)) { _status.Text = "导出失败：" + err; await DisplayAlert("导出失败", err, "好"); return; }
			if (n <= 0) { _status.Text = "还没有历史记录可导出"; await DisplayAlert("没有历史记录", "当前还没有可导出的历史记录。", "好"); return; }
			// 用户要求：导到 App 自带文件管理器（XY\历史记录备份\），「文件」页和 iOS「文件」里都能直接看到
			string dir = System.IO.Path.Combine(XyDirs.Root, "历史记录备份");
			System.IO.Directory.CreateDirectory(dir);
			string fileName = "AI数据大师-历史记录-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".json";
			string file = System.IO.Path.Combine(dir, fileName);
			System.IO.File.WriteAllText(file, json, new System.Text.UTF8Encoding(false));
			_status.Text = "✓ 已导出 " + n + " 条历史记录 → 文件管理器 → 历史记录备份/" + fileName;
			_status.TextColor = Color.FromArgb("#34C759");
			bool viewFile = await DisplayAlert("已导出历史记录",
				"已保存到 App 文件管理器：\n历史记录备份/" + fileName + "\n共 " + n + " 条。\n\n可直接在「文件」页查看；也可以再分享到微信/网盘备份。",
				"去文件查看", "分享到其他App");
			if (viewFile)
			{
				try { await Navigation.PushAsync(new FilesPage()); } catch { }
			}
			else
			{
				await Microsoft.Maui.ApplicationModel.DataTransfer.Share.Default.RequestAsync(new Microsoft.Maui.ApplicationModel.DataTransfer.ShareFileRequest
				{
					Title = "导出历史记录",
					File = new Microsoft.Maui.ApplicationModel.DataTransfer.ShareFile(file)
				});
			}
		}
		catch (Exception ex)
		{
			_status.Text = "导出失败：" + ex.Message;
			_status.TextColor = Color.FromArgb("#FF3B30");
		}
	}

	/// <summary>导入历史记录备份（.json）：按类型合并，重复/同期已有的跳过，不覆盖现有记录。</summary>
	private async Task ImportHistoryAsync()
	{
		try
		{
			// 用户要求：从 App 自带文件管理器里选备份（默认打开 历史记录备份 文件夹；也可返回上级选其它 .json）
			string pickPath = await FilesPage.PickAsync(this, "选择历史记录备份（.json / 自动备份 .txt）", ".json|.txt", "");
			if (string.IsNullOrEmpty(pickPath)) return;
			string json = System.IO.File.ReadAllText(pickPath, System.Text.Encoding.UTF8);
			int added, skipped;
			string err;
			bool ok = Zodiac345Store.ImportHistoryText(json, out added, out skipped, out err);
			if (!ok)
			{
				_status.Text = "导入失败：" + err;
				_status.TextColor = Color.FromArgb("#FF3B30");
				await DisplayAlert("导入失败", err + "\n\n请选择 .json 导出备份（文件管理器 → 历史记录备份）或 历史记录_自动备份_*.txt（文件管理器 → 历史记录自动备份）。", "好");
				return;
			}
			// 导入后可能不是当前类型：刷新类型条；当前类型里没有导入的记录就自动切到第一个导入类型，立刻能看到
			List<string> kinds = new List<string>();
			try { kinds = Zodiac345Store.LastImportKinds ?? new List<string>(); } catch { }
			string target = CurrentKind;
			if (kinds.Count > 0 && !kinds.Contains(target)) target = kinds[0];
			try { RefreshModeList(); } catch { }
			try
			{
				int idx = _modeKinds.IndexOf(target);
				if (idx >= 0 && idx != _mode.SelectedIndex)
				{
					_mode.SelectedIndex = idx;
					RebuildModeChips();
					ApplyMode();
				}
				else ApplyMode();
			}
			catch { }
			try { ReloadInlineHistory(); } catch { }
			string kindText = kinds.Count > 0 ? "（类型：" + string.Join("、", kinds) + "）" : "";
			string msg = added > 0
				? "已导入 " + added + " 条历史记录" + kindText + (skipped > 0 ? "；跳过 " + skipped + " 条（重复或同期已有）" : "")
				: "没有新增记录：这 " + skipped + " 条已存在" + (kinds.Count > 0 ? "（类型：" + string.Join("、", kinds) + "）" : "") + "，已切到对应类型显示";
			_status.Text = "✓ " + msg;
			_status.TextColor = Color.FromArgb("#34C759");
			await DisplayAlert("导入完成", msg, "好");
		}
		catch (Exception ex)
		{
			_status.Text = "导入失败：" + ex.Message;
			_status.TextColor = Color.FromArgb("#FF3B30");
		}
	}

	/// <summary>刷新页面内嵌的历史记录：先确保开奖库（含每日六合彩兜底）已就绪，再渲染最新 30 条。</summary>
	private async System.Threading.Tasks.Task ReloadInlineHistoryAsync()
	{
		try
		{
			await DrawStore.LoadAsync(false);
			try { await Zodiac345Store.EnsureFallbackDrawsAsync(); } catch { }
		}
		catch { }
		ReloadInlineHistory();
	}

	private void ReloadInlineHistory()
	{
		try
		{
			if (_histInlineHost == null) return;
			string kind = CurrentKind;
			_histInlineHost.Children.Clear();
			Zodiac345HistoryPage hp = new Zodiac345HistoryPage(kind);
			// 内嵌时把“已加入统计器/失败”等提示显示到本页状态栏；打开统计器由本页来开
			hp.InlineNotify = delegate (string msg, bool bad)
			{
				try
				{
					_status.Text = msg ?? "";
					_status.TextColor = bad ? Color.FromArgb("#FF3B30") : Color.FromArgb("#34C759");
				}
				catch { }
			};
			hp.InlineOpenStats = delegate { OpenStatsFromPage(); };
			View view = hp.BuildInlineHistory(kind, 30);
			_histInlineHost.Children.Add(view);
		}
		catch { }
	}

	/// <summary>打开统计器（带入历史页累计的「统计器输入.txt」）。</summary>
	private void OpenStatsFromPage()
	{
		try
		{
			string input = "";
			try
			{
				string f = System.IO.Path.Combine(Microsoft.Maui.Storage.FileSystem.AppDataDirectory, "统计器输入.txt");
				if (System.IO.File.Exists(f)) input = System.IO.File.ReadAllText(f);
			}
			catch { }
			try
			{
				if (string.IsNullOrEmpty(input)) input = QFApp.Services.HeCai.mvcs.model.tm_tool.MyGlobalData.Instance.InputData ?? "";
				QFApp.Services.HeCai.mvcs.model.tm_tool.MyGlobalData.Instance.InputData = input;
			}
			catch { }
			try
			{
				QFApp.Services.HeCai.mvcs.model.tm_tool.SettingOption.Instance.ToolMode =
					QFApp.Services.HeCai.mvcs.model.enums.tm_tool.ToolModeEnum.统计器;
			}
			catch { }
			QFApp.Pages.HeCai.HeCaiEntry.Open(this);
		}
		catch (Exception ex)
		{
			_status.Text = "打开统计器失败：" + ex.Message;
			_status.TextColor = Color.FromArgb("#FF3B30");
		}
	}

	/// <summary>期数框必须有值：读取中… → 最新开出期；无数据 → 无数据并禁用抓取。</summary>
	/// <summary>新建类型保存后刷新下拉。</summary>
	public void ReloadTypes() { try { RefreshModeList(); } catch { } }

	private void OnRulesChanged()
	{
		try { RefreshModeList(); } catch { }
	}

	private static int _lastTargetPeriod;
	private static int LastKnownTarget() { return _lastTargetPeriod > 0 ? _lastTargetPeriod : 347; }

	/// <summary>内置数据兜底：读 XY\Raw\q00011.txt 的最后一行期号（读不到返回 0）。</summary>
	private static int BuiltinLatestPeriod()
	{
		try
		{
			string path = System.IO.Path.Combine(XyDirs.Root, "Raw", "q00011.txt");
			if (!System.IO.File.Exists(path)) return 0;
			string[] lines = System.IO.File.ReadAllLines(path);
			for (int i = lines.Length - 1; i >= 0; i--)
			{
				Match mm = Regex.Match(lines[i] ?? "", @"(\d{1,4})\s*[期,]");
				if (mm.Success) { int v; if (int.TryParse(mm.Groups[1].Value, out v) && v > 0 && v < 400) return v; }
			}
		}
		catch { }
		return 0;
	}

	private async System.Threading.Tasks.Task UpdateQiAsync()
	{
		try
		{
			try { _qi.Text = "读取中…"; _qi.IsEnabled = false; } catch { }
			try { if (_run != null) _run.IsEnabled = false; } catch { }
			if (DrawStore.Rows.Count == 0 || DrawStore.LoadedType != DrawRepo.Current)
			{
				bool loaded = false;
				try
				{
					System.Threading.Tasks.Task load = DrawStore.LoadAsync(false);
					System.Threading.Tasks.Task done = await System.Threading.Tasks.Task.WhenAny(load, System.Threading.Tasks.Task.Delay(3000));
					loaded = ReferenceEquals(done, load) && load.Status == System.Threading.Tasks.TaskStatus.RanToCompletion;
				}
				catch { loaded = false; }
				if (!loaded)
				{
					// 3 秒超时/加载失败：用内置数据或上次缓存期号兜底，绝不永远「读取中…」
					int fb = BuiltinLatestPeriod() + 1;
					if (fb <= 1) fb = LastKnownTarget();
					_qi.Text = fb.ToString();
					_qi.IsEnabled = true;
					if (_run != null) _run.IsEnabled = true;
					_qiNote.Text = "数据读取失败，用内置数据（本期抓 " + fb + " 期）";
					_qiNote.TextColor = Color.FromArgb("#E53935");
					return;
				}
			}
			Draw latest = null;
			for (int i = DrawStore.Rows.Count - 1; i >= 0; i--)
			{
				Draw d = DrawStore.Rows[i];
				if (d != null && d.Balls != null && d.Balls.Length >= 7) { latest = d; break; }
			}
			if (latest == null)
			{
					int fb = BuiltinLatestPeriod() + 1;
					if (fb <= 1) fb = LastKnownTarget();
					_qi.Text = fb.ToString();
					_qi.IsEnabled = true;
					if (_run != null) _run.IsEnabled = true;
					_qiNote.Text = "数据读取失败，用内置数据（本期抓 " + fb + " 期）";
					_qiNote.TextColor = Color.FromArgb("#E53935");
					return;

				return;
			}
			int n = 1;
			try { int.TryParse((_qiN.Text ?? "").Trim(), out n); } catch { }
			n = Math.Max(1, Math.Min(10, n));
			int target = latest.Period + 1;
			_lastTargetPeriod = target;
			try { _qi.Text = (latest.Period + 1).ToString(); _qi.IsEnabled = true; } catch { }
			try { if (_run != null) _run.IsEnabled = true; } catch { }
			try
			{
				_qiNote.Text = n > 1
					? ("本期抓 " + target + " 期（连抓 " + n + " 期：" + Math.Max(1, target - n + 1) + "~" + target + "）")
					: ("基准 " + latest.Period + " 期（已开出），本期抓 " + target + " 期");

			}
			catch { }
		}
		catch { }
	}

	/// <summary>只读说明：本期抓 347 期（基准 346，连抓 N 期）。</summary>
	private void UpdateQiNote()
	{
		try
		{
			Draw latest = null;
			for (int i = DrawStore.Rows.Count - 1; i >= 0; i--)
			{
				Draw d = DrawStore.Rows[i];
				if (d != null && d.Balls != null && d.Balls.Length >= 7) { latest = d; break; }
			}
			if (latest == null) { _qiNote.Text = "开奖记录为空：先更新开奖数据再抓取。"; return; }
			int n = 1;
			try { int.TryParse((_qiN.Text ?? "").Trim(), out n); } catch { }
			n = Math.Max(1, Math.Min(10, n));
			int basePeriod = latest.Period;
			int target = basePeriod + 1;
			int typed = 0;
			try { int.TryParse((_qi.Text ?? "").Trim(), out typed); } catch { }
			if (typed > 0 && typed != target)
			{
				_qiNote.Text = "本期抓 " + typed + " 期" + (n > 1 ? "（连抓 " + n + " 期）" : "");
			}
			else
			{
				_qiNote.Text = n > 1
					? ("本期抓 " + target + " 期（连抓 " + n + " 期：" + Math.Max(1, target - n + 1) + "~" + target + "）")
					: ("基准 " + basePeriod + " 期（已开出），本期抓 " + target + " 期");
			}




		}
		catch { }
	}

	/// <summary>切换类型：换数据源、换来源清单、换删除行可见性，清空旧结果。</summary>'
	private void ApplyMode()
	{
		bool multi = IsMultiMode;
		// 换类型/清空时收起上一次的进度卡，并清掉可能残留的暂停/中断标记
		try
		{
			XyProgress.ResetCancel();
			XyProgress.SetPaused(false);
		}
		catch
		{
		}
		if (_calcCard != null) _calcCard.Hide();
		_ = ReloadInlineHistoryAsync();
		try
		{
			_kind.IsEnabled = !multi;
			_kind.SelectedIndex = 0;
			_url.IsVisible = !multi;
			_qi.Placeholder = multi ? "期号，如 343（留空=各源最新一期）" : "留空=抓到底";
			_delRow.IsVisible = !multi;
		}
		catch
		{
		}

		if (!multi)
		{
			Title = CurrentKind + "统计";
			_headLabel.Text = "🐲 " + CurrentKind + "统计";
			_url.Text = Default345Url;
			_srcBtn.IsVisible = false;
			_srcPanel.IsVisible = false;
			_status.Text = "准备就绪";
			_status.TextColor = Color.FromArgb("#8A97A5");
			_out.Text = "";
			return;
		}

		RebuildSources();
		string kind = CurrentKind;
		if (kind == "一肖")
		{
			Title = "一肖统计（多源）";
			_headLabel.Text = "🎯 一肖统计（多源）";
		}
		else if (kind == "七尾")
		{
			Title = "尾数统计（七尾·多源）";
			_headLabel.Text = "🔢 尾数统计（七尾·多源）";
		}
		else
		{
			// 自定义类型：标题跟 Kind 走，结果按 (?<value>) 抓到的文本分组计数
			Title = kind + "统计（多源）";
			_headLabel.Text = "📊 " + kind + "统计（多源）";
		}
		_status.Text = "来源：" + SourceScraper.RulesOf(kind).Count + " 个（可多选）";
		_status.TextColor = Color.FromArgb("#8A97A5");
		_out.Text = kind + "模式：先选来源（默认全部），再填期号（留空=各源最新一期），点「开始抓取」。\n"
			+ "只统计框里填的那一期；结果按来源分组显示每条来源贡献多少条。";
	}

	/// <summary>按当前类型重建来源勾选清单（全部默认勾选）。</summary>
	/// <summary>来源清单：后台读 ScrapeRuleStore/SourceScraper（可能读盘），回主线程只重建控件。</summary>
	private void RebuildSources()
	{
		string kind = CurrentKind;
		if (kind.Length == 0)
		{
			_srcChecks.Clear();
			_srcPanel.Children.Clear();
			_srcBtn.IsVisible = false;
			_srcPanel.IsVisible = false;
			return;
		}
		_ = System.Threading.Tasks.Task.Run(delegate
		{
			List<ScrapeRule> rules = null;
			try { rules = SourceScraper.RulesOf(kind); } catch { }
			Dispatcher.DispatchSafe("生肖345页·来源清单", delegate
			{
				try { BuildSourcesFrom(kind, rules ?? new List<ScrapeRule>()); } catch { }
			});
		});
	}

	/// <summary>主线程：只建来源勾选控件（rules 已由 RebuildSources 后台取好）。</summary>
	private void BuildSourcesFrom(string kind, List<ScrapeRule> rules)
	{
		_srcChecks.Clear();
		_srcPanel.Children.Clear();

		if (kind.Length == 0)
		{
			_srcBtn.IsVisible = false;
			_srcPanel.IsVisible = false;
			return;
		}
		_srcBtn.IsVisible = true;
		_srcPanel.IsVisible = false;

		Grid tools = new() { ColumnSpacing = 6 };
		tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		tools.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		tools.Add(new Label { Text = kind + "来源（勾选后合并统计）", FontSize = 10.5F, TextColor = Color.FromArgb("#8A97A5"), VerticalOptions = LayoutOptions.Center }, 0, 0);
		Button all = new() { Text = "全选", FontSize = 10.5F, HeightRequest = 28, Padding = new Thickness(8, 0), CornerRadius = 6, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B") };
		Button none = new() { Text = "全不选", FontSize = 10.5F, HeightRequest = 28, Padding = new Thickness(8, 0), CornerRadius = 6, BackgroundColor = Color.FromArgb("#F1F3F5"), TextColor = Color.FromArgb("#6B7A8A") };
		tools.Add(all, 1, 0);
		tools.Add(none, 2, 0);
		_srcPanel.Children.Add(tools);


		foreach (ScrapeRule rule in rules)
		{
			CheckBox cb = new() { IsChecked = true, VerticalOptions = LayoutOptions.Center };
			cb.CheckedChanged += delegate { UpdateSrcButton(); };
			HorizontalStackLayout row = new() { Spacing = 4 };
			row.Children.Add(cb);
			row.Children.Add(new Label { Text = rule.Name, FontSize = 11, TextColor = Color.FromArgb("#1F2A36"), VerticalOptions = LayoutOptions.Center });
			_srcPanel.Children.Add(row);
			_srcChecks.Add((rule, cb));
		}
		all.Clicked += delegate
		{
			foreach (var it in _srcChecks) it.box.IsChecked = true;
			UpdateSrcButton();
		};
		none.Clicked += delegate
		{
			foreach (var it in _srcChecks) it.box.IsChecked = false;
			UpdateSrcButton();
		};
		UpdateSrcButton();
	}

	private void UpdateSrcButton()
	{
		int total = _srcChecks.Count;
		int sel = _srcChecks.Count(x => x.box.IsChecked);
		_srcBtn.Text = "来源：已选 " + sel + "/" + total + (sel == total && total > 0 ? "（全部）" : "") + " ▾";
	}

	/// <summary>
	/// 期号输入：接受 343 / 343期 / 第343期 / 2026-343 / 2026年343期。
	/// 返回 343（1~999）；有 20xx 年份时带出 year。留空返回 0（=各源最新一期）。
	/// </summary>
	private static int ParsePeriodInput(string text, out int year)
	{
		year = 0;
		if (string.IsNullOrEmpty(text)) return 0;
		MatchCollection ms = Regex.Matches(text, @"\d+");
		if (ms.Count == 0) return 0;
		int period = 0;
		foreach (Match m in ms)
		{
			string s = m.Value;
			if (s.Length >= 4 && s.StartsWith("20", StringComparison.Ordinal))
			{
				if (int.TryParse(s.Substring(0, 4), out int y) && y >= 2000 && y <= 2099)
				{
					year = y;
					s = s.Length > 4 ? s.Substring(4) : "";
				}
			}
			if (s.Length == 0) continue;
			if (int.TryParse(s, out int p) && p > 0)
			{
				if (p > 999) p = p % 1000;
				if (p > 0) period = p;
			}
		}
		return period;
	}

	private static string PeriodLabel(int period, int year)
	{
		if (period <= 0) return "最新";
		return (year > 0 ? year + "年" : "") + period + "期";
	}

	/// <summary>解析 SourceScraper 的进度行「来源 3/8：xxx」→ (3, 8)，给进度卡算 i/n。</summary>
	private static bool TryParseSourceProgress(string s, out int i, out int n)
	{
		i = 0;
		n = 0;
		if (string.IsNullOrEmpty(s)) return false;
		Match m = Regex.Match(s, @"来源\s*(\d+)\s*/\s*(\d+)");
		if (!m.Success) return false;
		int.TryParse(m.Groups[1].Value, out i);
		int.TryParse(m.Groups[2].Value, out n);
		return i > 0 && n > 0;
	}

	private static int KindOf(int index)
	{
		return index >= 0 && index < KindValues.Length ? KindValues[index] : 3;
	}

	private static HttpClient CreateClient()
	{
		HttpClient c = new() { Timeout = TimeSpan.FromSeconds(15) };
		c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent",
			"Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Mobile/15E148 Safari/604.1");
		return c;
	}

	private async Task<string> FetchAsync(string url)
	{
		string lastErr = "";
		for (int i = 0; i < 2; i++)
		{
			try
			{
				using HttpResponseMessage r = await Http.GetAsync(url, _cts.Token);
				if (r.IsSuccessStatusCode)
				{
					byte[] raw = await r.Content.ReadAsByteArrayAsync(_cts.Token);
					return Services.XyFanText.DecodeText(raw);
				}
				lastErr = "HTTP " + (int)r.StatusCode;
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception ex)
			{
				lastErr = ex.Message;
				await Task.Delay(800);
			}
		}
		// 用户要求：抓取失败的网址也要显示出来、可复制，方便核对
		try
		{
			if (_runFails.Count < 40 && !_runFails.Any(x => x.Url == url))
				_runFails.Add(new FailItem { Name = "抓取失败", Url = url, Reason = string.IsNullOrEmpty(lastErr) ? "打不开" : lastErr });
		}
		catch { }
		return null;
	}

	private static string ToText(string html)
	{
		string t = Regex.Replace(html, "(?is)<(script|style).*?</\\1>", " ");
		t = Regex.Replace(t, "(?i)<br\\s*/?>", " ");
		t = Regex.Replace(t, "<[^>]+>", " ");
		t = WebUtility.HtmlDecode(t);
		return Regex.Replace(t, "[\\s\\u3000]+", " ");
	}

	private static List<(string name, string z)> Extract(string text, int cnt)
	{
		List<(string, string)> list = new();
		string cn = cnt == 3 ? "三" : cnt == 4 ? "四" : "五";
		// 【人名】N肖：【生肖】
		Regex cur = new("【([^】]{2,12})】\\s*" + cn + "\\s*肖\\s*[:：]\\s*【\\s*([^】]*?)\\s*】");
		foreach (Match m in cur.Matches(text))
		{
			string n = m.Groups[1].Value.Trim();
			string z = Regex.Replace(m.Groups[2].Value, "\\s+", "");
			if (!Valid(n, z, cnt)) continue;
			if (list.Any(x => x.Item1 == n)) continue;
			list.Add((n, z));
		}
		if (list.Count > 0) return list;

		// 兜底：N肖 后面 60 字内的连续 N 个生肖
		Regex loose = new(cn + "\\s*肖[^" + Zodiac + "]{0,60}([" + Zodiac + "]{" + cnt + "})(?![" + Zodiac + "])");
		foreach (Match m in loose.Matches(text))
		{
			string z = m.Groups[1].Value;
			int pos = text.IndexOf(z, StringComparison.Ordinal);
			string head = pos > 80 ? text.Substring(pos - 80, 80) : (pos > 0 ? text.Substring(0, pos) : "");
			Match nm = Regex.Match(head, "【([^】]{2,12})】");
			string n = nm.Success ? nm.Groups[1].Value.Trim() : "未署名";
			if (!Valid(n, z, cnt)) continue;
			if (list.Any(x => x.Item2 == z)) continue;
			list.Add((n, z));
		}
		return list;
	}

	private static bool Valid(string name, string z, int cnt)
	{
		if (z.Length != cnt) return false;
		if (z.Distinct().Count() != cnt) return false;
		foreach (char c in z) if (!Zodiac.Contains(c)) return false;
		foreach (string bw in BadWords) if (name.Contains(bw)) return false;
		return name.Length >= 2;
	}

	private List<(int idx, string name, string z)> Visible(int cnt)
	{
		List<(int, string, string)> list = new();
		foreach (KeyValuePair<string, string> kv in _data[cnt])
		{
			int idx = _idx[cnt].TryGetValue(kv.Key, out int v) ? v : 0;
			if (idx <= 0 || _deleted[cnt].Contains(idx)) continue;
			list.Add((idx, kv.Key, kv.Value));
		}
		list.Sort((a, b) => a.Item1.CompareTo(b.Item1));
		return list;
	}

	private string StatText(int cnt)
	{
		List<(int idx, string name, string z)> recs = Visible(cnt);
		int total = recs.Count;
		string cn = cnt == 3 ? "三" : cnt == 4 ? "四" : "五";
		if (total == 0) return "📊 " + _ql + " " + cn + "肖｜共 0 人";

		Dictionary<char, int> zc = new();
		foreach (char c in Zodiac) zc[c] = 0;
		foreach (var r in recs) foreach (char c in r.z) if (zc.ContainsKey(c)) zc[c]++;

		int check = zc.Values.Sum();
		bool ok = total * cnt == check;
		double pct = cnt * 100.0 / 12.0;

		List<string> lines = new()
		{
			"📊 " + _ql + " " + cn + "肖｜" + total + "人 理论" + pct.ToString("0.0") + "%",
			"校验 " + total + "×" + cnt + "=" + (total * cnt) + " 实际" + check + " " + (ok ? "✅" : "⚠️")
		};

		foreach (var g in zc.GroupBy(x => x.Value).OrderBy(g2 => g2.Key))
		{
			List<char> zs = g.Select(x => x.Key).ToList();
			lines.Add(g.Key + "次：" + string.Join("、", zs) + "（" + zs.Count + "）");
		}
		return string.Join("\n", lines);
	}

	private void Render()
	{
		if (IsMultiMode)
		{
			_out.Text = MultiStatText();
			return;
		}
		// 三肖/四肖/五肖分开：只输出当前选中的那一种
		ShowResult(StatText(CountOf345Kind(CurrentKind)));
	}

	/// <summary>把抓取结果写进结果区（不依赖弹窗/文件），并滚到顶部；空结果也给可操作文案。</summary>
	private void ShowResult(string text)
	{
		try
		{
			string s = text ?? "";
			if (s.Trim().Length == 0)
				s = "未抓到数据（检查：网址/类型/停止词/规则）";
			_out.Text = s;
			try { _out.CursorPosition = 0; } catch { }
			try { if (Content is ScrollView sv) _ = sv.ScrollToAsync(0, 0, false); } catch { }
			_status.TextColor = Color.FromArgb("#34C759");
		}
		catch { }
	}
	/// <summary>多源（一肖/七尾）结果：只保留统计与一行汇总，由 SourceStatsFormat 统一排版。</summary>
	private sealed class FailItem
	{
		public string Name = "";
		public string Url = "";
		public string Reason = "";
	}

	/// <summary>抓取失败/没抓到的来源清单（名字+网址+原因）。</summary>
	private static List<FailItem> BuildFailItems(MultiStatResult r, int period)
	{
		List<FailItem> list = new List<FailItem>();
		if (r == null || r.Sources == null) return list;
		foreach (SourceResult s in r.Sources)
		{
			if (s == null) continue;
			List<string> reasons = new List<string>();
			if (!string.IsNullOrEmpty(s.Error)) reasons.Add(s.Error);
			try
			{
				foreach (StatFail f in s.Fails)
				{
					if (f == null) continue;
					if (period > 0 && f.Period != period) continue;
					string rs = (f.Reason ?? "").Trim();
					if (rs.Length > 0 && !reasons.Contains(rs)) reasons.Add(rs);
				}
			}
			catch { }
			bool hasRow = false;
			try { hasRow = s.Rows.Any(x => period <= 0 || x.Period == period); } catch { }
			if (!hasRow && reasons.Count == 0) reasons.Add(period > 0 ? ("没有第 " + period + " 期的数据") : "没有抓到数据");
			if (hasRow && reasons.Count == 0) continue;
			list.Add(new FailItem { Name = string.IsNullOrEmpty(s.Name) ? "未命名来源" : s.Name, Url = s.Url ?? "", Reason = string.Join("；", reasons.Take(3)) });
		}
		return list;
	}

	/// <summary>抓取失败/没抓到的来源，逐条给出名字 + 网址 + 原因（给复制失败用）。</summary>
	private static string FailLine(FailItem fi)
	{
		return "· " + fi.Name + (fi.Url.Length > 0 ? "\n  " + fi.Url : "") + "\n  " + fi.Reason;
	}

	private static List<string> BuildFailSourceLines(MultiStatResult r, int period)
	{
		List<string> lines = new List<string>();
		foreach (FailItem fi in BuildFailItems(r, period)) lines.Add(FailLine(fi));
		return lines;
	}

	private void RenderRunFails()
	{
		try
		{
			List<FailItem> list = new List<FailItem>();
			try { list.AddRange(_runFails); } catch { }
			RenderFailItems(list, "抓取失败的网址");
		}
		catch { }
	}

	/// <summary>页面下方失败来源面板：每条地址后带「复制」按钮（替代弹窗）。</summary>
	private void RenderFailPanel(MultiStatResult r, int period)
	{
		try { RenderFailItems(BuildFailItems(r, period), "没抓到"); } catch { }
	}

	private void RenderFailItems(List<FailItem> items, string title)
	{
		try
		{
			if (_failPanel == null) return;
			_failPanel.Children.Clear();
			if (items == null || items.Count == 0) { _failPanel.IsVisible = false; return; }
			_failPanel.IsVisible = true;
			List<string> urls = new List<string>();
			foreach (FailItem x in items) if (x != null && !string.IsNullOrEmpty(x.Url) && !urls.Contains(x.Url)) urls.Add(x.Url);

			// 标题行：右边加「复制全部网址」，一次复制所有失败网址
			Grid head = new Grid { ColumnSpacing = 6 };
			head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			head.Add(new Label { Text = "⚠ " + title + " " + items.Count + " 条（点网址或「Alook 打开」去浏览器核对，也可复制）", FontSize = 12, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#8A4B00"), LineBreakMode = LineBreakMode.WordWrap, VerticalOptions = LayoutOptions.Center }, 0, 0);
			if (urls.Count > 0)
			{
				Button cpAll = new Button { Text = "📋 复制全部网址", FontSize = 11, HeightRequest = 30, Padding = new Thickness(8, 0), CornerRadius = 8, BackgroundColor = Color.FromArgb("#8A4B00"), TextColor = Colors.White };
				cpAll.Clicked += async delegate
				{
					try
					{
						await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(string.Join("\n", urls));
						_status.Text = "✓ 已复制 " + urls.Count + " 个失败网址";
						_status.TextColor = Color.FromArgb("#34C759");
					}
					catch (Exception ex) { _status.Text = "复制失败：" + ex.Message; }
				};
				head.Add(cpAll, 1, 0);
			}
			_failPanel.Children.Add(head);

			foreach (FailItem fi in items)
			{
				Border card = new Border { BackgroundColor = Color.FromArgb("#FFF8E8"), Stroke = Color.FromArgb("#F0DDB5"), StrokeThickness = 1, StrokeShape = new RoundRectangle { CornerRadius = 8 }, Padding = new Thickness(8, 6) };
				VerticalStackLayout v = new VerticalStackLayout { Spacing = 3 };
				v.Children.Add(new Label { Text = "· " + fi.Name, FontSize = 12, TextColor = Color.FromArgb("#1F2A36"), LineBreakMode = LineBreakMode.WordWrap });
				if (fi.Reason.Length > 0) v.Children.Add(new Label { Text = fi.Reason, FontSize = 11, TextColor = Color.FromArgb("#8A4B00"), LineBreakMode = LineBreakMode.WordWrap });

				string url = fi.Url ?? "";
				string copyText = url.Length > 0 ? url : (fi.Name + " " + fi.Reason);
				Label urlLbl = new Label
				{
					Text = url.Length > 0 ? "🔗 " + url : "（没有网址）",
					FontSize = 11.5F,
					TextColor = url.Length > 0 ? Color.FromArgb("#1B5BD6") : Color.FromArgb("#8A4B00"),
					TextDecorations = url.Length > 0 ? TextDecorations.Underline : TextDecorations.None,
					LineBreakMode = LineBreakMode.CharacterWrap,
					VerticalOptions = LayoutOptions.Center
				};
				if (url.Length > 0)
				{
					// 点网址 → 用 Alook 打开（没装 Alook 自动用系统浏览器）
					TapGestureRecognizer tap = new TapGestureRecognizer();
					tap.Tapped += async delegate
					{
						_status.Text = "正在用 Alook 打开网址…";
						_status.TextColor = Color.FromArgb("#6B7280");
						bool ok = await QFApp.Services.Alook.OpenAsync(url);
						_status.Text = ok ? "✓ 已用 Alook 打开网址" : "打不开网址（检查 Alook 是否安装）";
						_status.TextColor = ok ? Color.FromArgb("#34C759") : Color.FromArgb("#FF3B30");
					};
					urlLbl.GestureRecognizers.Add(tap);
				}
				v.Children.Add(urlLbl);

				HorizontalStackLayout btnRow = new HorizontalStackLayout { Spacing = 6 };
				if (url.Length > 0)
				{
					Button openBtn = new Button { Text = "🌐 用 Alook 打开", FontSize = 11.5F, HeightRequest = 32, Padding = new Thickness(10, 0), CornerRadius = 8, BackgroundColor = Color.FromArgb("#1F7A45"), TextColor = Colors.White };
					openBtn.Clicked += async delegate
					{
						_status.Text = "正在用 Alook 打开网址…";
						_status.TextColor = Color.FromArgb("#6B7280");
						bool ok = await QFApp.Services.Alook.OpenAsync(url);
						_status.Text = ok ? "✓ 已用 Alook 打开网址" : "打不开网址（检查 Alook 是否安装）";
						_status.TextColor = ok ? Color.FromArgb("#34C759") : Color.FromArgb("#FF3B30");
					};
					btnRow.Children.Add(openBtn);
				}
				Button cp = new Button { Text = url.Length > 0 ? "📋 复制网址" : "📋 复制", FontSize = 11.5F, HeightRequest = 32, Padding = new Thickness(10, 0), CornerRadius = 8, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B") };
				cp.Clicked += async delegate
				{
					try
					{
						await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(copyText);
						_status.Text = "✓ 已复制 " + (url.Length > 0 ? "网址" : "失败来源");
						_status.TextColor = Color.FromArgb("#34C759");
					}
					catch (Exception ex) { _status.Text = "复制失败：" + ex.Message; }
				};
				btnRow.Children.Add(cp);
				v.Children.Add(btnRow);
				card.Content = v;
				_failPanel.Children.Add(card);
			}
		}
		catch { }
	}

	private static string BuildFailSourcesText(MultiStatResult r, int period)
	{
		List<string> lines = BuildFailSourceLines(r, period);
		if (lines.Count == 0) return "";
		return "【未抓到的来源】\n" + string.Join("\n", lines);
	}
	
	private string MultiStatText()
	{
		return _last == null ? "" : SourceStatsFormat.Build(_last);
	}

	private async Task DeleteAsync()
	{
		int cnt = KindOf(_kind.SelectedIndex);
		string txt = (_delNo.Text ?? "").Trim();
		if (txt.Length == 0) { await DisplayAlert("提示", "先填要删的编号", "好"); return; }
		int n = 0;
		foreach (Match m in Regex.Matches(txt, "\\d+"))
		{
			if (int.TryParse(m.Value, out int i) && _idx[cnt].Values.Contains(i))
			{
				_deleted[cnt].Add(i);
				n++;
			}
		}
		_delNo.Text = "";
		Render();
		_status.Text = "已删 " + n + " 人（不参与统计）";
		_status.TextColor = Color.FromArgb("#FF3B30");
	}

	/// <summary>复制统计块（只复制 〖N次〗 行）。</summary>
	private async System.Threading.Tasks.Task CopyStatsAsync()
	{
		try
		{
			List<string> lines = new List<string>();
			foreach (string line in (_out.Text ?? "").Replace("\r", "").Split('\n'))
				if (line.TrimStart().StartsWith("〖", StringComparison.Ordinal)) lines.Add(line.TrimEnd());
			if (lines.Count == 0) { await DisplayAlert("提示", "还没有统计结果", "好"); return; }
			await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(string.Join("\n", lines));
			_status.Text = "✓ 已复制统计 " + lines.Count + " 行";
			_status.TextColor = Color.FromArgb("#34C759");
		}
		catch (Exception ex) { _status.Text = "复制失败：" + ex.Message; }
	}
	/// <summary>复制当前期结果：false → 每行「人名 生肖」；true → 只生肖。</summary>
	private async System.Threading.Tasks.Task CopyResultAsync(bool valuesOnly)
	{
		try
		{
			if (_last == null || _last.Period <= 0) { await DisplayAlert("提示", "还没有抓到结果", "好"); return; }
			int period = _last.Period;
			List<string> lines = new List<string>();
			HashSet<string> seen = new HashSet<string>();
			foreach (SourceResult s in _last.Sources)
			{
				foreach (StatRow row in s.Rows)
				{
					if (row.Period != period) continue;
					string line = valuesOnly ? row.Value : (row.Source + " " + row.Value);
					if (seen.Add(line)) lines.Add(line);
				}
			}
			if (lines.Count == 0) { await DisplayAlert("提示", "当前期没有结果", "好"); return; }
			await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(string.Join("\n", lines));
			_status.Text = "✓ 已复制 " + lines.Count + " 行";
			_status.TextColor = Color.FromArgb("#34C759");
		}
		catch (Exception ex) { _status.Text = "复制失败：" + ex.Message; }
	}

	private async Task RunAsync()
	{
		try { if (_failPanel != null) { _failPanel.Children.Clear(); _failPanel.IsVisible = false; } } catch { }
		try { _runFails.Clear(); } catch { }
		if (IsMultiMode) await RunMultiAsync();
		else await Run345Async();
	}

	/// <summary>
	/// 多源模式（一肖 / 七尾）：勾选的来源逐个抓，合并统计；
	/// 期号只认框里填的那一期（留空时才用各源最新一期，并在结果里写明）。
	/// </summary>
	private async Task RunMultiAsync()
	{
		if (_cts != null) return;
		string kind = CurrentKind;
		int year;
			int period = ParsePeriodInput(_qi.Text, out year);
			// 期数框显示「目标期」：默认 = 最新已开出 + 1；用户手填什么就抓什么。
			// 期数框里就是目标期（347），不再 +1
		_ql = PeriodLabel(period, year);

		// 一键全部抓取时：多源类型自动用全部来源；单点抓取时用勾选的来源
		List<ScrapeRule> rules = _allMode
			? _srcChecks.Select(x => x.rule).ToList()
			: _srcChecks.Where(x => x.box.IsChecked).Select(x => x.rule).ToList();
		if (rules.Count == 0)
		{
			_status.Text = kind + "：没有可抓的来源";
			_status.TextColor = Color.FromArgb("#FF3B30");
			if (!_allMode) await DisplayAlert("提示", "先在「来源」里勾选至少一个来源", "好");
			return;
		}

		_cts = new CancellationTokenSource();
		_run.IsEnabled = false;
		_last = null;
		_out.Text = _ql + " " + kind + "：开始抓取（" + rules.Count + " 个来源）…";
		_status.TextColor = Color.FromArgb("#8A97A5");

		// 进度卡：手动模式，总数 = 勾选的来源数（进度行是「来源 i/n」，抓到哪儿一目了然）
		_srcTotal = rules.Count;
		_srcDone = 0;
		_calcCard.StartManual(kind + "抓取");
		System.Diagnostics.Stopwatch __sw = System.Diagnostics.Stopwatch.StartNew();
		_calcCard.SetManual("已抓 0/" + _srcTotal + " 个来源", 0);

		try
		{
			Progress<string> progress = new(delegate (string s)
			{
				try
				{
					_status.Text = s;
					int i, n;
					if (TryParseSourceProgress(s, out i, out n))
					{
						_srcTotal = n;
						if (i - 1 > _srcDone) _srcDone = i - 1;
					}
					_calcCard.SetManual("已抓 " + _srcDone + "/" + _srcTotal + " 个来源 · 已用 " + __sw.Elapsed.TotalSeconds.ToString("0") + "s · " + (s ?? "").Trim(),
						_srcTotal > 0 ? _srcDone / (double)_srcTotal : -1);
				}
				catch
				{
				}
			});
			MultiStatResult r = await SourceScraper.FetchAsync(rules, period, progress, _cts.Token);
			_last = r;
			_srcDone = _srcTotal;

			if (!string.IsNullOrEmpty(r.Error))
			{
				_out.Text = "❌ " + kind + "抓取失败：\n" + r.Error;
				_status.Text = "抓取失败";
				_status.TextColor = Color.FromArgb("#FF3B30");
				_calcCard.Finish("抓取失败 · 已抓 " + _srcDone + "/" + _srcTotal + " 个来源");
				if (!_allMode) await DisplayAlert(kind + "抓取失败", r.Error, "好");
				return;
			}

			_ql = r.PeriodLabel.Length > 0 ? r.PeriodLabel : _ql;
			string text = MultiStatText();
			try { RenderFailPanel(r, r.Period); } catch { }
			int rows = r.RowCount(r.Period);
			int fails = r.FailCount(r.Period);
			if (rows == 0)
			{
				System.Text.StringBuilder zero = new System.Text.StringBuilder();
				zero.AppendLine("未抓到 " + r.Period + " 期数据（检查：网址/类型/停止词/规则）");
				foreach (StatFail f in r.Sources.SelectMany(s => s.Fails).Take(5)) zero.AppendLine("- " + f.Source + "：" + f.Reason);
				if (!string.IsNullOrEmpty(text)) zero.AppendLine(text);
				ShowResult(zero.ToString());
			}
			else
			{
			ShowResult(text);
			// 正式抓取成功 → 写历史（只存统计块；同内容按指纹去重）
			try
			{
				System.Text.StringBuilder hist = new System.Text.StringBuilder();
				foreach (string ln in (text ?? "").Replace("\r", "").Split("\n"))
				{
					string t2 = ln.TrimEnd();
					if (t2.StartsWith("统计：", StringComparison.Ordinal) || t2.StartsWith("〖", StringComparison.Ordinal)) hist.AppendLine(t2);
				}
				if (hist.Length > 0)
				{
					string savedHist = Zodiac345Store.SaveCustom(StoreKind(kind), r.Period, hist.ToString());
					try { ReloadInlineHistory(); } catch { }
					if (string.IsNullOrEmpty(savedHist)) { _status.Text = "历史保存失败：写文件失败"; _status.TextColor = Color.FromArgb("#FF3B30"); }
					else {
						// 用户要求：重复多少次不用提醒，静默去重即可
						_status.Text += "｜已更新 " + r.Period + " 期结果";
					}
				}
			}
			catch (Exception hex) { _status.Text = "历史保存失败：" + hex.Message; _status.TextColor = Color.FromArgb("#FF3B30"); }
			}




			if (rows == 0)
			{
				if (fails > 0)
				{
					_status.Text = "0 条成功（解析失败 " + fails + " 条）";
					_status.TextColor = Color.FromArgb("#FF3B30");
					if (!_allMode)
						await DisplayAlert("没有抓到" + kind,
							_ql + " 的 " + kind + " 全部解析失败（" + fails + " 个），结果区只保留失败条数。", "好");
				}
				else
				{
					// 这一期还没发布：归到「没有第 N 期」，不是失败
					_status.Text = "没有第 " + r.Period + " 期";
					_status.TextColor = Color.FromArgb("#FF3B30");
					if (!_allMode)
						await DisplayAlert("没有第 " + r.Period + " 期",
							string.IsNullOrEmpty(r.MissingPeriodNote) ? "这些来源里没有第 " + r.Period + " 期。" : r.MissingPeriodNote, "好");
				}
				_calcCard.Finish("抓取结束 · 已抓 " + _srcDone + "/" + _srcTotal + " 个来源");
				return;
			}

			try { await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(text); } catch { }

			// 一肖/七尾各自一个文件名前缀，和三肖/四肖/五肖的存档混不起来（同目录 XY\三肖统计\）
			string saved = Zodiac345Store.Save(r.Period > 0 ? r.Period + "期" : _ql, text, kind);
			try { ReloadInlineHistory(); } catch { }

			_status.Text = "✓ " + _ql + " " + kind + " " + rows + " 条";
			if (fails > 0) _status.Text += "（失败 " + fails + "）";
			int brokenCount = r.Sources.Count(x => !string.IsNullOrEmpty(x.Error));
			if (brokenCount > 0) _status.Text += "（" + brokenCount + " 个源打不开）";
			_status.Text += "　已复制";
			if (!string.IsNullOrEmpty(saved)) _status.Text += "　已存档";
			_status.TextColor = fails > 0 ? Color.FromArgb("#E5A000") : Color.FromArgb("#34C759");
			_calcCard.Finish("抓取完成 · 已抓 " + _srcDone + "/" + _srcTotal + " 个来源 · " + rows + " 条");

		}
		catch (OperationCanceledException)
		{
			_status.Text = "已中断";
			_status.TextColor = Color.FromArgb("#E5A000");
			_calcCard.SetManual("已抓 " + _srcDone + "/" + _srcTotal + " 个来源",
				_srcTotal > 0 ? _srcDone / (double)_srcTotal : 0);
			_calcCard.MarkInterrupted();
			ShowResult(_calcCard.StatusText);
		}
		catch (Exception ex)
		{
			ShowResult("❌ " + kind + "抓取出错：\n" + ex.GetType().Name + "：" + ex.Message);
			_status.Text = "抓取出错";
			_status.TextColor = Color.FromArgb("#FF3B30");
			_calcCard.Finish("抓取出错");
			await DisplayAlert(kind + "抓取出错", ex.GetType().Name + "：" + ex.Message, "好");
		}
		finally
		{
			if (_calcCard.IsWorking) _calcCard.Finish("抓取结束");
			_cts?.Dispose();
			_cts = null;
			_run.IsEnabled = !_allRunning;
		}
	}

	private async Task Run345Async()
	{
		if (_cts != null) return;
		string start = (_url.Text ?? "").Trim();
		if (!start.StartsWith("http")) { if (!_allMode) await DisplayAlert("提示", "网址无效", "好"); _status.Text = CurrentKind + "：网址无效"; return; }

		string kind = CurrentKind;
		int cnt = CountOf345Kind(kind);
		int qiYear;
		int qi = ParsePeriodInput(_qi.Text, out qiYear);
		_ql = qi > 0 ? PeriodLabel(qi, qiYear) : "本期";

		_cts = new CancellationTokenSource();
		_run.IsEnabled = false;
		_out.Text = _ql + " " + kind + " 统计中…";
		_last = null;
		try { _runFails.Clear(); } catch { }
		_data[cnt].Clear(); _idx[cnt].Clear(); _deleted[cnt].Clear();

		// 进度卡：手动模式，总数 = 列表页上限 40（源码列表地址 /p/{0}.html 从 1 翻到 40）
		_pageNo = 0;
		_calcCard.StartManual(kind + "抓取");
		_calcCard.SetManual("第 0/" + MaxListPages + " 页 · " + kind + " " + _data[cnt].Count + " 人", 0);

		try
		{
			string tpl = Regex.IsMatch(start, "/p/\\d+\\.html")
				? Regex.Replace(start, "/p/\\d+\\.html", "/p/{0}.html")
				: start.Replace(".html", "/p/{0}.html");

			HashSet<string> seen = new();
			int empty = 0;
			for (int page = 1; page <= MaxListPages; page++)
			{
				XyProgress.Checkpoint();   // 暂停：停在这里等；中断：抛 OperationCanceledException
				_pageNo = page;
				string listUrl = tpl.Replace("{0}", page.ToString());
				_status.Text = _ql + "｜" + kind + "｜第 " + page + " 页…";
				_calcCard.SetManual("第 " + page + "/" + MaxListPages + " 页 · " + kind + " " + _data[cnt].Count + " 人", (page - 1) / (double)MaxListPages);
				string listHtml = await FetchAsync(listUrl);
				if (listHtml == null) continue;

				List<string> urls = new();
				foreach (Match m in Regex.Matches(listHtml, "href=[\"']([^\"']*?/ar_content/[^\"']*?)[\"']", RegexOptions.IgnoreCase))
				{
					string full = new Uri(new Uri(listUrl), WebUtility.HtmlDecode(m.Groups[1].Value)).ToString().Split('?')[0];
					if (!urls.Contains(full)) urls.Add(full);
				}
				if (urls.Count == 0)
				{
					if (++empty >= 2) break;
					continue;
				}
				empty = 0;

				foreach (string u in urls)
				{
					XyProgress.Checkpoint();   // 每篇文章之间也检查（暂停/中断在这里停）
					if (!seen.Add(u)) continue;
					string html = await FetchAsync(u);
					if (html == null) continue;
					string text = ToText(html);
					// 按用户要求：只要框里填的那一期，其它期次直接跳过
					if (qi > 0 && !text.Contains(qi.ToString()))
						continue;
					// 三肖/四肖/五肖分开：只解析当前选中的肖数
					foreach ((string name, string z) in Extract(text, cnt))
					{
						if (_data[cnt].ContainsKey(name)) continue;
						_data[cnt][name] = z;
						_idx[cnt][name] = _idx[cnt].Count + 1;
					}
					_status.Text = _ql + "｜" + kind + " " + _data[cnt].Count + " 人";
					_calcCard.SetManual("第 " + page + "/" + MaxListPages + " 页 · " + kind + " " + _data[cnt].Count + " 人", (page - 1) / (double)MaxListPages);
					await Task.Delay(120, _cts.Token);
				}
				await Task.Delay(220, _cts.Token);
			}

			Render();
			try { RenderRunFails(); } catch { }
			if (_data[cnt].Count == 0)
			{
				_out.Text = qi > 0
					? (_ql + "：" + kind + " 网站上没有找到这一期（或该期还没发布），换个期数或稍后再试")
					: (_ql + " " + kind + " 无数据，检查网址/期数");
				_status.Text = "无数据";
				_status.TextColor = Color.FromArgb("#FF3B30");
				_calcCard.Finish("抓取结束 · 无数据");
				return;
			}

			// 只输出当前选中的这一种（三肖或四肖或五肖），不再三种混在一起
			string final = StatText(cnt);
			_out.Text = final;
			try { await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(final); } catch { }

			// 分开存档：三肖 → 自定义统计\三肖，四肖 → 自定义统计\四肖，五肖 → 自定义统计\五肖
			string saved = QFApp.Services.Zodiac345Store.SaveCustom(kind, qi, final);
			if (string.IsNullOrEmpty(saved)) saved = QFApp.Services.Zodiac345Store.Save(_ql, final, kind);
			try { ReloadInlineHistory(); } catch { }

			_status.Text = "✓ " + _ql + " " + kind + " " + _data[cnt].Count + " 人 已复制";
			if (!string.IsNullOrEmpty(saved)) _status.Text += "　已存档";
			_status.TextColor = Color.FromArgb("#34C759");
			_calcCard.Finish("抓取完成 · 已抓 " + _pageNo + "/" + MaxListPages + " 页 · " + kind + " " + _data[cnt].Count + " 人");
		}
		catch (OperationCanceledException)
		{
			// 暂停中点中断 / 点中断：内核不再往下抓，结果区固定写「已中断：已抓 N/M 页」
			_status.Text = "已中断";
			_status.TextColor = Color.FromArgb("#E5A000");
			_calcCard.SetManual("已抓 " + _pageNo + "/" + MaxListPages + " 页 · " + kind + " " + _data[cnt].Count + " 人", _pageNo / (double)MaxListPages);
			_calcCard.MarkInterrupted();
			ShowResult(_calcCard.StatusText);
		}
		catch (Exception ex)
		{
			_out.Text = "出错：" + ex;
		}
		finally
		{
			if (_calcCard.IsWorking) _calcCard.Finish("抓取结束");
			_cts?.Dispose();
			_cts = null;
			_run.IsEnabled = !_allRunning;
		}
	}

	/// <summary>
	/// 一键全部自动抓取：按当前「统计类型」列表逐个抓（三/四/五肖 + 一肖/七尾/自定义等）；
	/// 多源类型自动用全部来源；每种抓到的结果照常保存/显示，抓完给出成功/失败汇总；过程不弹窗。
	/// </summary>
	private async Task RunAllAsync()
	{
		if (_cts != null || _allRunning) return;
		if (_modeKinds.Count == 0)
		{
			await DisplayAlert("提示", "还没有抓取类型", "好");
			return;
		}
		_allRunning = true;
		_allMode = true;
		int total = _modeKinds.Count;
		int ok = 0;
		List<string> failed = new List<string>();
		try
		{
			_runAll.IsEnabled = false;
			_run.IsEnabled = false;
			XyProgress.ResetCancel();
			for (int i = 0; i < total; i++)
			{
				if (XyProgress.CancelRequested)
				{
					failed.Add("已中断");
					break;
				}
				string kind = i < _modeKinds.Count ? _modeKinds[i] : "";
				if (kind.Length == 0) continue;
				try
				{
					if (_mode.SelectedIndex != i) _mode.SelectedIndex = i;   // 切类型（会触发 ApplyMode）
					else ApplyMode();
				}
				catch { }
				// 多源类型的来源清单是后台读盘的：等它建好（最多 2 秒）
				if (IsMultiMode)
				{
					for (int w = 0; w < 20 && _srcChecks.Count == 0; w++) await Task.Delay(100);
				}
				await Task.Delay(80);
				_status.Text = "全部抓取 " + (i + 1) + "/" + total + "：" + kind + "…";
				_status.TextColor = Color.FromArgb("#8A97A5");
				try
				{
					if (IsMultiMode) await RunMultiAsync();
					else await Run345Async();
				}
				catch { }
				bool good = (_status.Text ?? "").Contains("✓");
				if (good) ok++;
				else failed.Add(kind);
				await Task.Delay(80);
			}
			string sum = "全部抓取完成：成功 " + ok + " / " + total + " 个类型"
				+ (failed.Count > 0 ? "；失败/无数据：" + string.Join("、", failed.ToArray()) : "");
			_status.Text = sum;
			_status.TextColor = failed.Count > 0 ? Color.FromArgb("#E5A000") : Color.FromArgb("#34C759");
			try { _out.Text = sum + "\n\n" + (_out.Text ?? ""); } catch { }
		}
		catch (Exception ex)
		{
			_status.Text = "全部抓取出错：" + ex.Message;
			_status.TextColor = Color.FromArgb("#FF3B30");
		}
		finally
		{
			_allRunning = false;
			_allMode = false;
			_runAll.IsEnabled = true;
			_run.IsEnabled = true;
			try { if (_calcCard != null && _calcCard.IsWorking) _calcCard.Finish("全部抓取结束"); } catch { }
		}
	}
}
