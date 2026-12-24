using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
// 本页也引了 Microsoft.Maui.Controls.Shapes（RoundRectangle），那里的 Path 会和 System.IO.Path 撞名；
// 文件里裸写 Path 一律指文件系统路径。
using Path = System.IO.Path;
using CommunityToolkit.Maui.Behaviors;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using QFApp.Services;
using StepCheckResult = QFApp.Services.StepCheckResult;

namespace QFApp.Pages;

/// <summary>
/// 窗口7 · 方案设计 —— 版式照数据大师：
///   方案流程（上面板，未选时只显示「未加载方案」）
///   页签：管理 / 设计 / 信息 / 运算
///   面包屑：方案组 &gt; 各类 &gt; 1公式查询  [文件夹+] [文件+] [刷新]
///   方案文件列表（点一个就加载并显示步骤）
/// </summary>
public class PlanPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly Label _flow = new Label
	{
		Text = "未加载方案",
		FontSize = 13,
		TextColor = SubColor,
		HorizontalOptions = LayoutOptions.Center,
		VerticalOptions = LayoutOptions.Center,
		HorizontalTextAlignment = TextAlignment.Center
	};
	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 0 };
	private readonly VerticalStackLayout _ops = new VerticalStackLayout { Spacing = 6 };
	private ScrollView _resultScroll;
	private readonly Label _result = new Label { FontSize = 18, TextColor = TitleColor, FontFamily = "Menlo", LineHeight = 1.35, LineBreakMode = LineBreakMode.WordWrap };
	// ===== 方案结果：只给「最新一期未开奖」加统计开关 + 加到统计器；历史期不加按钮 =====
	private readonly VerticalStackLayout _resultHost = new VerticalStackLayout { Spacing = 8 };
	private readonly VerticalStackLayout _planStatPanel = new VerticalStackLayout { Spacing = 2, IsVisible = false, BackgroundColor = Colors.White, Padding = new Thickness(8, 5, 8, 7) };
	private readonly Label _planStatStatus = new Label { Text = "", FontSize = 11, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap, IsVisible = false };
	private readonly List<PlanStatLine> _planStatLines = new List<PlanStatLine>();
	private readonly HashSet<string> _planExcluded = new HashSet<string>();
	// 值级舍弃（点尾数/号码/生肖等 = 不统计进去，但不删除；再次点恢复）
	private readonly HashSet<string> _planValueExcluded = new HashSet<string>();
	private string _planShownText = "";
	private string _planHistText = "";
	private string _planStatKey = "";
	private string _planStatHeader = "";
	private int _planStatYear;
	private long _planStatIssue;
	private readonly Label _crumb = new Label { Text = "方案组 > 各类 > 1公式查询", FontSize = 12, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center, LineBreakMode = LineBreakMode.TailTruncation };
	private readonly Button[] _tabs = new Button[4];
	private Grid _tabBar;
	// 当前页签（0 管理 / 1 设计 / 2 信息 / 3 运算）：iOS 右滑要按它决定「切页签」还是「pop 回主页」
	private int _curTab;
#if IOS
	private nint _bgTask;
#endif
	private readonly VerticalStackLayout _infoPanel = new VerticalStackLayout { Spacing = 6, IsVisible = false };
	private readonly VerticalStackLayout _design = new VerticalStackLayout { Spacing = 8, IsVisible = false };
	private readonly Picker _dType = new Picker { Title = "步骤类型" };
	private readonly Picker _dAct = new Picker { Title = "步骤" };
	private readonly Entry _dNum1 = new Entry { Text = "0", Keyboard = Keyboard.Numeric };
	private readonly Entry _dNum2 = new Entry { Text = "0", Keyboard = Keyboard.Numeric };
	private readonly Picker _dTiqu = new Picker { Title = "结果提取" };
	// 步骤的文本参数（路径/目录）：桌面版「设置当前循环默认目录」这类就靠它
	private readonly Entry _dText = new Entry { Placeholder = "这个步骤的文本参数（可选目录）", FontSize = 12 };
	private string _dTextLoaded = "";
	private readonly Picker _dSubmit = new Picker { Title = "上交方式" };
	private string[] _makeNames = new string[0];
	// 「步骤」下拉里每一项对应的动作码（和文本并行存，避免从「13 幸运妹妹同位(...)」这种带长参数的名字里解析）
	private readonly List<int> _actCodes = new List<int>();
	private byte[] _copiedStep;
	private readonly VerticalStackLayout _flowList = new VerticalStackLayout { Spacing = 2 };
	// 流程树整块渲染：所有行拼成一个等宽文本块（FormattedString 分段只为按行上色），
	// 缩进 / │ / ├- / └- 全是字符，等宽字体 + NoWrap 下必然对齐，不会再被逐行 UI 的行距/换行搞乱。
	// 点按/长按按「y ÷ 实测行高」算行号，再用 _treeLineNodes 映射回步骤（行 0 是根行「[-]-■方案名称」）。
	private Label _treeBlock;                       // 整块文本（一行一个 Span）
	private Grid _treeHost;                         // 选中高亮条 + 文本
	private BoxView _treeSelBar;                    // 选中行的高亮条（叠在文字下面，不改文字颜色）
	private readonly List<XyStepTree.Node> _treeLineNodes = new List<XyStepTree.Node>();  // 行号 → 节点（0 = 根行，null）
	private int _treeSelectedLine = -1;
	private const double TreeFontSize = 13;
	private const double TreeLineHeightScale = 1.35;   // 行距倍数（真实行高布局后实测 = 整块高度 ÷ 行数）
	// 「运算」页签里的方案流程（只读视图）：文本来自同一个 BuildTreeLines，点行只高亮 + 看只读信息
	private Label _opTree;
	private BoxView _opTreeSelBar;
	private Label _opTreeInfo;
	private readonly List<XyStepTree.Node> _opTreeLines = new List<XyStepTree.Node>();
	private int _opTreeSelLine = -1;
	// 树块固定高度（按屏高算）：内容在框内滚动，控制区不会被挤出首屏
	private double _treePanelHeight = 260;
	private double _opTreePanelHeight = 200;
	private View _planHelp;   // 顶部帮助卡（运算页签收起来，给控制区让位）
	private Border _opTreeBox; // 运算页树块的外框（固定高度）
	// ---------------- 性能：解析缓存 / 树分页 / 列表选中刷新 / 打点 ----------------
	// 同一个 .fan（路径+大小+mtime 都没变）重复打开时不再重新解析；
	private string _cachePath;
	private long _cacheLen;
	private DateTime _cacheTime;
	private FanFile _cacheFan;
	private XyFanScheme _cacheScheme;
	// 大方案（几百上千步）一次只渲染前 N 行，点「显示更多」再往下加，避免 UILabel 排版上万字符
	private const int TreePageSize = 500;
	private int _planBuildSeq;   // 建树请求序号：快速切方案时旧结果丢弃
	private int _treeShowCount = TreePageSize;
	private List<string> _treeAllLines;
	private List<Color> _treeAllColors;
	private List<XyStepTree.Node> _treeAllNodes;
	private Label _treeNote;
	private Button _treeMoreBtn;
	// 方案列表的行（点列表项只切选中态，不重建整个列表）
	private readonly List<string> _planRowPaths = new List<string>();
	private readonly List<Grid> _planRowGrids = new List<Grid>();
	private readonly List<BoxView> _planRowBars = new List<BoxView>();
	private readonly List<Label> _planRowIcons = new List<Label>();
	private readonly List<Label> _planRowNames = new List<Label>();
	// 文件夹行：单击=选中（供「目录连算」用；不再单击直接进入），双击或点「进入」按钮才进目录
	private readonly List<string> _dirRowRels = new List<string>();
	private readonly List<Grid> _dirRowGrids = new List<Grid>();
	private readonly List<BoxView> _dirRowBars = new List<BoxView>();
	private readonly List<Label> _dirRowIcons = new List<Label>();
	private readonly List<Label> _dirRowNames = new List<Label>();
	private string _selectedDirRel = "";
	// ---------------- 方案列表：分页 / 搜索 / 后台枚举 / 缓存（2026-12-11）----------------
	// 方案集合这种目录有几万个 .fan，原来 Directory.GetFiles + 逐行 Row() 会把主线程卡死：
	//   ① 枚举放 Task.Run，期间界面照常滚动；
	//   ② 只渲染前 200 行，底部「已显示 200 / 共 35,769」+「加载更多」；
	//   ③ 顶部搜索框按文件名过滤（最多取 5000 条匹配，仍然分页）；
	//   ④ DirIndex 按「目录 + mtime」缓存，再进同一目录不重复读盘；
	//   ⑤ 首屏先摆最近打开/常用的 20 个方案（XY\最近方案.txt），页面立刻有内容。
	private const int PlanListPageSize = 200;
	private const int PlanFilterCap = 5000;
	private readonly Entry _planSearch = new Entry
	{
		Placeholder = "搜索方案名（输入即过滤）",
		FontSize = 12,
		ClearButtonVisibility = ClearButtonVisibility.WhileEditing,
		VerticalOptions = LayoutOptions.Center
	};
	// 用户要求：底部「已显示 N/共 M · 读取 X ms · 已选目录…」这些提示不显示（加载更多/刷新按钮保留）
	private readonly Label _listFoot = new Label { FontSize = 11, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap, IsVisible = false };
	private readonly VerticalStackLayout _listFooter = new VerticalStackLayout { Spacing = 6, Padding = new Thickness(12, 8) };
	private Grid _listFootButtons;
	private Button _listMoreBtn;
	private Button _listAllBtn;
	private Button _listRefreshBtn;
	private DateTime _lastListRefreshUtc = DateTime.MinValue;
	private IDispatcherTimer _listFilterTimer;
	private int _listSeq;              // 每次 LoadList 自增：迟到的后台枚举结果直接丢掉
	private int _listPumpSeq;          // 「全部加载」分块泵的令牌（换目录/过滤时作废）
	private DirSnapshot _listSnap;
	private List<DirEntry> _listMatch = new List<DirEntry>();
	private List<RecentPlan> _recents = new List<RecentPlan>();
	private int _listShown;
	private bool _listCapped;
	private bool _listBusyAll;
	private string _listTiming = "";
	private string _listQuery = "";

	private static bool PerfOn
	{
		get
		{
			try { return Environment.GetEnvironmentVariable("QFAPP_PERF") == "1"; }
			catch { return false; }
		}
	}

	private static void PerfLog(string tag, long ms)
	{
		if (!PerfOn) return;
		try { System.Diagnostics.Debug.WriteLine("[PERF] " + tag + ": " + ms + " ms"); } catch { }
	}

	/// <summary>屏高（pt）：用来给树块定固定高度（SE ~667、13 Pro Max ~932）。</summary>
	private static double ScreenHeightPoints()
	{
		try
		{
			Microsoft.Maui.Devices.DisplayInfo d = Microsoft.Maui.Devices.DeviceDisplay.MainDisplayInfo;
			if (d.Density > 0 && d.Height > 0) return d.Height / d.Density;
		}
		catch
		{
		}
		return 780;
	}

	/// <summary>按当前页面高度（旋屏/分屏会变）重算树块固定高度，保证控制区始终在首屏。</summary>
	protected override void OnSizeAllocated(double width, double height)
	{
		base.OnSizeAllocated(width, height);
		try
		{
			if (height <= 0 || width <= 0) return;
			double tree = Math.Max(190, Math.Min(320, height * 0.33));
			double opTree = Math.Max(170, Math.Min(260, height * 0.28));
			bool changed = Math.Abs(tree - _treePanelHeight) > 4 || Math.Abs(opTree - _opTreePanelHeight) > 4;
			_treePanelHeight = tree;
			_opTreePanelHeight = opTree;
			if (!changed) return;
			if (_flowPanelBox != null) _flowPanelBox.HeightRequest = tree;
			if (_flowPanelScroll != null) _flowPanelScroll.HeightRequest = Math.Max(120, tree - 46);
			if (_opTreeBox != null) _opTreeBox.HeightRequest = opTree;
		}
		catch
		{
		}
	}
	// 每次 LoadPlan 时算一遍的逐步校验结果（流程表、信息页、详细设置共用）
	private List<StepCheckResult> _stepChecks = new List<StepCheckResult>();
	// 当前方案的步骤树（填动作名模板里的 %d/%s 时取 m_nWorkHelp1/2 和文本参数）
	private XyFanScheme _tree;
	private static readonly Color WarnColor = Color.FromArgb("#B26A00");
	// 流程树（方案文本窗口）：所有文本、层级、方框都由 XyStepTree（照 FanganXy.cpp /
	// BaseData.cpp 逐条移植）算出来，这里只负责摆到界面上。
	//   源控件是 Dth742.rc:792 的 SysTreeView32（TVS_HASBUTTONS|TVS_HASLINES|TVS_LINESATROOT），
	//   方框和 ├ └ │ 连接线是**系统画的**，项文本里一个缩进空格都没有。
	//   这里按原版实拍补成纯文本：一级 = 两格半角，方框用 ASCII 的 [-]
	//   （⊟ U+229F 在 iOS 中文字体里缺字形，真机会显示成「日」）。
	private Border _listBox;
	private int _sel = -1;
	// 正在按选中的步骤回填「设计」页：这期间 Entry/Picker 的 TextChanged、SelectedIndexChanged
	// 一律不写回步骤（否则选中 B 会把 A 的数字参数写进 B —— 真机上「选中查询窗口设置却显示 260/269」就是这么来的）
	private bool _designBinding;
	// 「新步骤选择」区当前装着哪一步的参数（只有「返回设置」会设它；点其它步骤不会改）
	private int _designStep = -1;
	private readonly Picker _opPeriod = new Picker { Title = "期次", WidthRequest = 130 };
	private readonly Entry _opTerms = new Entry { Text = "1", Keyboard = Keyboard.Numeric, WidthRequest = 60 };
	private readonly Picker _opDir = new Picker { Title = "方向", WidthRequest = 100 };
	private readonly Picker _opTongwei = new Picker { Title = "同位" };
	private readonly Picker _opCalc = new Picker { Title = "计算方案" };
	private readonly CheckBox _opDetail = new CheckBox { IsChecked = true };
	private Button _execBtn;
	// 固定页头里的「▶ 开始 / ⏹ 停止」按钮（管理/运算页签显示，设计/信息隐藏）
	private Button _runBtn;
	private Button _dirRunBtn;
	private Microsoft.Maui.Dispatching.IDispatcherTimer _drawTimer;
	private Grid _headerBar;
	// 页头里的「▶ 运算」入口：把运算区作为独立页 PlanRunPage 打开
	private Button _opsEntryBtn;
	// 页头最左的「‹ 返回」（只在 PlanRunPage 显示）：PopAsync 回管理页
	private Button _runBackBtn;
	// 「更多功能」下拉的最近一次状态（成功/失败/进行中，明确反馈，不让人点了没反应）
	private Label _moreStatus;
	// 更多功能里「目录连算/新目录连算」用的提取方式（0 = 不提取，1..13 同 XyFanNames.ResultMakeName）
	private int _moreTiquMode = 1;   // 默认取结果综合
	private readonly ProgressBar _progress = new ProgressBar { Progress = 0, HeightRequest = 4 };
	private readonly ActivityIndicator _busy = new ActivityIndicator { IsRunning = false, IsVisible = false, Color = Color.FromArgb("#2F6BFF") };
	// 计算进度：照原版状态栏「开始时间(13:35:58), 正进行3262623次计算...」
	private readonly Label _progText = new Label { FontSize = 11, TextColor = SubColor, IsVisible = false };
	private IDispatcherTimer _progTimer;
	// 统一进度卡：计算中… N/M 组合 + 暂停/中断（XyProgress 计数；方案运算按 步骤×期数 估总数）
	private CalcProgressCard _calcCard;
	private bool _running;
	private System.Threading.CancellationTokenSource _cts;

	// ---------------------------------------------------------------- 设置记忆（窗口7）
	// 统一走 Services/UiState.cs：键 = ui.window7.xxx（通用档）/ ui.window7.plan{hash}.xxx（按方案一档）。
	// 只记「用户看得见、下次还想沿用」的选项，不记选中的步骤索引、剪贴板这类内部状态。
	//
	// 【方案值 vs UI 记忆】—— 改动前先读这条：
	//   1) 打开方案 → **方案优先**：步骤参数一律由 FillDesignFromStep 从 .fan 里读出来回填设计区；
	//      运算页设置按「这个方案自己那一档」恢复，没有这一档就保持当前值，
	//      绝不拿「上次的通用 UI 记忆」去盖方案里的东西；
	//   2) 用户手改 → 记到「该方案那一档」+ 通用档；
	//   3) 通用档（ui.window7.xxx）只服务「没打开方案 / 新建方案」的场景；
	//   4) 回填期间（_suspendUiSave / _designBinding）一律不写记忆：方案值不会污染记忆，
	//      点选步骤回填也不会把方案里的值写进通用档。
	private UiBinder _ui;             // 窗口7 通用档：运算页（无方案 / 新建方案）
	private UiBinder _designUi;       // 窗口7 通用档：设计区「新步骤」模板
	private UiBinder _planUi;         // 当前方案自己的一档（打开方案时优先；没打开时 Off）
	private string _planPath;         // 上一份方案的路径（判断有没有换方案）
	private bool _suspendUiSave;      // 正在程序化回填控件：这期间不写记忆

	// 老版本键（plan_ui_*）：只用于一次性迁移，不再写入
	private const string UiPrefPrefix = "plan_ui_";
	private const string PrefPeriod = UiPrefPrefix + "period";     // 期次（存标签文本，如 2026年342期）
	private const string PrefRounds = UiPrefPrefix + "rounds";     // 连算N期
	private const string PrefDir = UiPrefPrefix + "dir";           // 方向（SelectedIndex）
	private const string PrefTongwei = UiPrefPrefix + "tongwei";   // 同位（SelectedIndex）
	private const string PrefCalc = UiPrefPrefix + "calc";         // 计算方案（SelectedIndex）
	private const string PrefTiqu = UiPrefPrefix + "tiqu";         // 结果提取/提取方式（SelectedIndex）
	private const string PrefDetail = UiPrefPrefix + "detail";     // 详细内容勾选

	// ---------------------------------------------------------------- 步骤弹出菜单
	// 贴在按下的那一行旁边的小菜单（页面级浮层），点空白处关闭
	private AbsoluteLayout _menuLayer;
	private Border _menuCard;
	private VerticalStackLayout _menuList;
	private ScrollView _pageScroll;
	private double _savedScrollY;
	private bool _switchingBackNoPlan;
	private Border _flowPanelBox;
	private ScrollView _flowPanelScroll;
	private View _flowPanelHeader;
	// 保存成功的提示：不弹框，只在页面底部闪一行灰字（失败才 DisplayAlert）
	private readonly Label _toast = new Label
	{
		Text = "",
		FontSize = 11,
		TextColor = SubColor,
		BackgroundColor = Color.FromArgb("#E9EEF4"),
		Padding = new Thickness(10, 4),
		IsVisible = false,
		InputTransparent = true,
		HorizontalOptions = LayoutOptions.Center,
		VerticalOptions = LayoutOptions.End,
		HorizontalTextAlignment = TextAlignment.Center,
		Margin = new Thickness(12, 0, 12, 14)
	};
	private int _toastSeq;

	/// <summary>底部闪一行灰字（成功提示用），1.8 秒后自己消失；失败提示仍走 DisplayAlert。</summary>
	private void Toast(string msg)
	{
		try
		{
			_toast.Text = msg ?? "";
			_toast.IsVisible = true;
			int seq = ++_toastSeq;
			Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(1800), delegate
			{
				if (seq == _toastSeq) _toast.IsVisible = false;
			});
		}
		catch
		{
		}
	}

	private void StopRun()
	{
		if (_countingDown) { _countdownCancel = true; return; }
		try { _cts?.Cancel(); } catch { }
		// 光取消 _cts 停不住后台计算（RunOffThreadAsync 不看它），必须让内核自己退出：
		// 每次 Bump 都会检查这个标志并抛 OperationCanceledException。
		try { XyProgress.RequestCancel(); } catch { }
		_running = false;
		if (_execBtn != null) _execBtn.Text = "执行";
		UpdateRunButton();
		_busy.IsRunning = false;
		_busy.IsVisible = false;
		_progress.IsVisible = false;
		// 结果区口径统一（和查询/统计一样）：中断后写「已中断：已算 N/M 组合」，不是干巴巴的「已停止。」
		if (_calcCard != null)
		{
			_calcCard.MarkInterrupted();
			SetPlanStatus(_calcCard.StatusText);
		}
		else
		{
			SetPlanStatus("已停止。");
		}
		EndProgress();
	}

	/// <summary>「▶ 运算」：把运算区作为独立页打开（PlanRunPage），导航栈变成 主页 → 管理 → 运算，
	/// 右滑一次回管理页、再右滑回主页，全走系统手势，不需要任何自定义手势代码。</summary>
	private async System.Threading.Tasks.Task OpenRunPageAsync()
	{
		try
		{
			if (string.IsNullOrEmpty(_currentPath))
			{
				Toast("先在列表里点一个方案");
				return;
			}
			await Navigation.PushAsync(new PlanRunPage(_currentPath));   // 点「▶ 运算」= 直接开始算
		}
		catch (Exception ex)
		{
			await DisplayAlert("打开方案运算失败", ex.Message, "好");
		}
	}

	/// <summary>给 PlanRunPage 用：只显示运算区（收起页签、帮助卡、「▶ 运算」入口和顶部流程面板）。</summary>
	protected void EnterRunMode(string path)
	{
		if (!string.IsNullOrEmpty(path)) LoadPlan(path);
		if (_tabBar != null) _tabBar.IsVisible = false;
		if (_opsEntryBtn != null) _opsEntryBtn.IsVisible = false;
		if (_runBackBtn != null) _runBackBtn.IsVisible = true;   // 顶部最左「‹ 返回」
		SwitchTab(0);
		UpdateRunButton();
	}

	/// <summary>当前导航栈的类型名序列（真机贴在 PlanRunPage 底部，也写 Debug 日志）。</summary>
	protected string NavStackText()
	{
		try
		{
			if (Navigation == null || Navigation.NavigationStack == null) return "(Navigation 为 null)";
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			foreach (Page p in Navigation.NavigationStack)
			{
				if (sb.Length > 0) sb.Append(" → ");
				sb.Append(p != null ? p.GetType().Name : "null");
			}
			return sb.ToString();
		}
		catch (Exception ex)
		{
			return "(读栈失败：" + ex.Message + ")";
		}
	}

	/// <summary>
	/// 页头「▶ 开始 / ⏹ 停止」：空闲 → 按「计算方案」下拉启动计算；计算中 → 走 StopRun 取消
	/// （XyProgress.RequestCancel，结果区显示「已中断：已算 N/M」）。
	/// </summary>
	private bool _countingDown = false;
	private bool _countdownCancel = false;
	private readonly Label _runClock = new Label { FontSize = 12, TextColor = Color.FromArgb("#2F6BFF"), FontFamily = "Menlo", Margin = new Thickness(2, 2, 2, 0) };
	private Microsoft.Maui.Dispatching.IDispatcherTimer _runClockTimer;
	private DateTime _runClockStartUtc;
	private string _runClockFunc = "";
	private double _runClockPrev;
	// 居中「方案运算中」弹窗 + 后台运行小窗（对齐原版样式）
	private Grid _runModalLayer;
	private Border _runMiniBar;
	private Label _runModalPlan, _runModalPct, _runModalHint, _runMiniText;
	private ProgressBar _runModalBar;
	private Button _runModalPause, _runModalBg, _runModalStop, _runMiniBack, _runMiniStop;
	private Microsoft.Maui.Dispatching.IDispatcherTimer _runModalTimer;
	private bool _runModalMinimized;
	private int _runModalTotal;
	private string _runModalLastPct = "";
	private string _runModalLastMini = "";
	private double _runModalLastBar = -1;

	/// <summary>显示居中「方案运算中」弹窗，并启动进度刷新。</summary>
	private void ShowRunModal(string func)
	{
		try
		{
			_runModalPlan.Text = string.IsNullOrEmpty(_currentPath) ? (func ?? "") : System.IO.Path.GetFileNameWithoutExtension(_currentPath);
			_runModalTotal = 0;
			_runModalBar.Progress = 0;
			_runModalPct.Text = "进度 0% · 已用 00:00";
			_runModalPause.Text = "暂停";
			_runModalPause.IsEnabled = true;
			_runModalBg.IsEnabled = true;
			_runModalStop.IsEnabled = true;
			_runModalStop.Text = "中断";
			_runMiniStop.IsEnabled = true;
			_runModalMinimized = false;
			_runModalLastPct = ""; _runModalLastMini = ""; _runModalLastBar = -1;
			_runModalLayer.IsVisible = true;
			_runMiniBar.IsVisible = false;
			try { if (_calcCard != null) _calcCard.SetOverlayHidden(true); } catch { }
			if (_runModalTimer != null) { try { _runModalTimer.Stop(); } catch { } }
			_runModalTimer = Dispatcher.CreateTimer();
			_runModalTimer.Interval = TimeSpan.FromMilliseconds(800);
			_runModalTimer.Tick += delegate { try { TickRunModal(); } catch { } };
			_runModalTimer.Start();
			TickRunModal();
		}
		catch { }
	}

	private void TickRunModal()
	{
		try
		{
			if (_runModalLayer == null || (!_runModalLayer.IsVisible && !_runMiniBar.IsVisible)) return;
			long n = XyProgress.Count;
			int m = XyProgress.Total > 0 ? XyProgress.Total : _runModalTotal;
			if (m > 0) _runModalTotal = m;
			double pct;
			if (m > 0) pct = Math.Max(0, Math.Min(1.0, (double)n / m));
			else pct = _progress != null ? Math.Max(0, Math.Min(1.0, _progress.Progress)) : 0;
			double used = (DateTime.UtcNow - _runClockStartUtc).TotalSeconds;
			if (used < 0) used = 0;
			string el = ((int)(used / 60)).ToString("00") + ":" + ((int)(used % 60)).ToString("00");
			bool paused = XyProgress.Paused;
			if (Math.Abs(pct - _runModalLastBar) >= 0.002 || _runModalLastBar < 0) { _runModalBar.Progress = pct; _runModalLastBar = pct; }
			string pctText = (paused ? "已暂停 · " : "进度 ") + (pct * 100).ToString("0") + "% · 已用 " + el;
			if (pctText != _runModalLastPct) { _runModalPct.Text = pctText; _runModalLastPct = pctText; }
			string pbtn = paused ? "继续" : "暂停";
			if ((_runModalPause.Text ?? "") != pbtn) _runModalPause.Text = pbtn;
			string mini = (paused ? "方案已暂停 · " : "方案运算中 · ") + (pct * 100).ToString("0") + "% · 已用 " + el;
			if (mini != _runModalLastMini) { _runMiniText.Text = mini; _runModalLastMini = mini; }
		}
		catch { }
	}

	private void HideRunModal()
	{
		try
		{
			if (_runModalTimer != null) { _runModalTimer.Stop(); _runModalTimer = null; }
			if (_runModalLayer != null) _runModalLayer.IsVisible = false;
			if (_runMiniBar != null) _runMiniBar.IsVisible = false;
			_runModalMinimized = false;
			try { if (_calcCard != null) { _calcCard.SetOverlayHidden(false); _calcCard.Hide(); } } catch { }
		}
		catch { }
	}

	/// <summary>运行中每秒刷新「已用/预计剩余」，完成后显示用时。</summary>
	private void StartRunClock(string func)
	{
		try
		{
			_runClockFunc = func ?? "";
			_runClockStartUtc = DateTime.UtcNow;
			try { _runClockPrev = UiState.Get(7, "dur." + _runClockFunc, 0.0); } catch { }
			if (_runClockTimer != null) { try { _runClockTimer.Stop(); } catch { } }
			_runClockTimer = Dispatcher.CreateTimer();
			_runClockTimer.Interval = TimeSpan.FromSeconds(1);
			_runClockTimer.Tick += delegate { try { TickRunClock(); } catch { } };
			_runClockTimer.Start();
			_runClock.Text = "运行中… 已用 0.0 秒｜预计剩余 " + (_runClockPrev > 0 ? _runClockPrev.ToString("0") + " 秒" : "--");
		}
		catch { }
	}

	private void TickRunClock()
	{
		try
		{
			// 弹窗盖着时用时由弹窗显示，这里不再刷新被盖住的用时条
			if (_runModalLayer != null && _runModalLayer.IsVisible) return;
			double used = (DateTime.UtcNow - _runClockStartUtc).TotalSeconds;
			double pct = _progress != null ? Math.Max(0, Math.Min(1, _progress.Progress)) : 0;
			string left = _runClockPrev > 0 ? Math.Max(0, _runClockPrev * (1 - pct)).ToString("0") + " 秒" : "--";
			_runClock.Text = "运行中… 已用 " + used.ToString("0.0") + " 秒｜预计剩余 " + left;
		}
		catch { }
	}

	private void StopRunClock(double seconds)
	{
		try
		{
			if (_runClockTimer != null) { _runClockTimer.Stop(); _runClockTimer = null; }
			try { UiState.Set(7, "dur." + _runClockFunc, seconds); } catch { }
			_runClock.Text = "完成：" + _runClockFunc + "｜用时 " + seconds.ToString("0.0") + " 秒" + (_runClockPrev > 0 ? "（上次 " + _runClockPrev.ToString("0.0") + "）" : "");
		}
		catch { }
	}

	private void CancelRunClock()
	{
		try { if (_runClockTimer != null) { _runClockTimer.Stop(); _runClockTimer = null; } _runClock.Text = "已停止。"; } catch { }
	}

	private System.Threading.Tasks.Task<bool> CountdownAsync(string name)
	{
		// 用户要求：取消 3-2-1 倒计时，点击立即开始
		return System.Threading.Tasks.Task.FromResult(true);
	}

	/// <summary>只切换「计算方案」到指定项，不自动开始（目录连算等用户自己点开始）。</summary>
	private void SelectCalcMode(string mode)
	{
		try
		{
			int idx = _opCalc.Items.IndexOf(mode);
			if (idx >= 0 && _opCalc.SelectedIndex != idx) _opCalc.SelectedIndex = idx;
			SyncCalcModeButton();
			SetMoreStatus("已选择：" + mode + "（点「▶ 开始」运行）");
			Toast("已选择「" + mode + "」，点「▶ 开始」运行");
		}
		catch { }
	}

	/// <summary>页头「计算方案 ▾」：弹窗让用户自己选当前用哪一项，再点「开始」执行。</summary>
	private async System.Threading.Tasks.Task PickCalcModeAsync()
	{
		try
		{
			string[] opts = new string[] { "方案计算", "自动方案计算", "目录连算", "方案结果提取", "送数据中心" };
			string pick = await DisplayActionSheetAsync("选择计算方案", "取消", null, opts);
			if (string.IsNullOrEmpty(pick) || pick == "取消") return;
			int idx = _opCalc.Items.IndexOf(pick);
			if (idx >= 0) _opCalc.SelectedIndex = idx;
			SyncCalcModeButton();
		}
		catch { }
	}

	/// <summary>页头按钮文字跟当前「计算方案」同步。</summary>
	private void SyncCalcModeButton()
	{
		try
		{
			if (_dirRunBtn == null) return;
			string cur = _opCalc.SelectedIndex >= 0 ? (_opCalc.Items[_opCalc.SelectedIndex] ?? "") : "";
			_dirRunBtn.Text = (cur.Length > 0 ? cur : "计算方案") + " ▾";
		}
		catch { }
	}

	private async void ToggleRun()
	{
		if (_running) { StopRun(); return; }
		QFApp.Services.RunGuard.ArmUser();   // 用户点了「开始运算」才放行
		string f = _opCalc.SelectedIndex >= 0 ? _opCalc.Items[_opCalc.SelectedIndex] : "方案计算";
		if (!await CountdownAsync("开始运算")) return;
		// 「目录连算」和「更多功能」里那一项是同一件事：走 RunMoreAsync 才按源码写 XY\方案连算
		if (f == "目录连算") { _ = RunMoreAsync("目录连算"); return; }
		_ = RunAsync(f, _opTerms.Text);
	}

	/// <summary>刷新页头按钮状态：计算中红「⏹ 停止」，空闲蓝「▶ 开始」（位置不变）。</summary>
	protected System.Threading.Tasks.Task RunCurrentPlanAsync()
	{
		string f = _opCalc.SelectedIndex >= 0 ? _opCalc.Items[_opCalc.SelectedIndex] : "方案计算";
		if (f == "目录连算") return RunMoreAsync("目录连算");
		return RunAsync(f, _opTerms.Text);
	}

	private void UpdateRunButton()
	{
		try
		{
			if (_runBtn == null) return;
			if (_running)
			{
				_runBtn.Text = "⏹ 中断";
				_runBtn.BackgroundColor = Color.FromArgb("#E5484D");
			}
			else
			{
				_runBtn.Text = "▶ 开始";
				_runBtn.BackgroundColor = Color.FromArgb("#2F6BFF");
			}
		}
		catch
		{
		}
	}

	/// <summary>状态栏「开始时间(HH:mm:ss), 正进行N次计算...」——400ms 刷新，不阻塞 UI。</summary>
	private void BeginProgress()
	{
		DateTime start = DateTime.Now;
		_progText.IsVisible = true;
		_progText.Text = "开始时间(" + start.ToString("HH:mm:ss") + "), 正进行0次计算...";
		try
		{
			_progTimer = Dispatcher.CreateTimer();
			_progTimer.Interval = TimeSpan.FromMilliseconds(400);
			_progTimer.Tick += delegate { _progText.Text = XyProgress.Line(start); };
			_progTimer.Start();
		}
		catch
		{
		}
	}

	private void EndProgress()
	{
		try
		{
			if (_progTimer != null)
			{
				_progTimer.Stop();
				_progTimer = null;
			}
		}
		catch
		{
		}
		_progText.IsVisible = false;
	}
	private Label _emptyHint;
	private string _rel = "";
	private string _currentPath;
	private FanFile _current;

#if IOS
	/// <summary>申请 iOS 后台任务：切到别的 App 时计算不被立刻挂起；结束/取消时务必 End。</summary>
	private void BeginBgTask()
	{
		try { if (_bgTask == 0) _bgTask = UIKit.UIApplication.SharedApplication.BeginBackgroundTask("dsh.compute", delegate { }); } catch { }
	}

	private void EndBgTask()
	{
		try { if (_bgTask != 0) { UIKit.UIApplication.SharedApplication.EndBackgroundTask(_bgTask); _bgTask = 0; } } catch { }
	}
#else
	private void BeginBgTask() { }
	private void EndBgTask() { }
#endif

	public PlanPage()
	{
		Title = "方案设计 窗口7";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 6, Padding = new Thickness(12, 6, 12, 16) };

		// 版式：树块固定高度（竖屏 30% 屏高，夹在 180~300pt），内容在框内横竖滚动；
		// 这样下面的期次/连算/执行永远在首屏，不用先滚过整棵树。
		double screenH = ScreenHeightPoints();
		_treePanelHeight = Math.Max(190, Math.Min(320, screenH * 0.33));
		_opTreePanelHeight = Math.Max(150, Math.Min(210, screenH * 0.22));

		// 功能注解 · 官方说明（窗口7 = assets/help/window7.txt）：默认 3 行，可展开
		View planHelp = HelpCard.Build(7);
		if (planHelp != null) root.Children.Add(planHelp);
		_planHelp = planHelp;

		// 方案流程面板
		Border flowBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10),
			HeightRequest = _treePanelHeight
		};
		VerticalStackLayout flowIn = new VerticalStackLayout { Spacing = 6 };
		Label flowHeader = new Label { Text = "🌳 方案流程", FontSize = 14, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center, VerticalTextAlignment = TextAlignment.Center };
		// 操作方式不摆在界面上：标题右边的「?」点开才说明（点按选中 / 长按菜单 / 红字无效）
		Button flowHelp = new Button
		{
			Text = "?",
			FontSize = 12,
			FontAttributes = FontAttributes.Bold,
			WidthRequest = 28,
			HeightRequest = 28,
			Padding = new Thickness(0),
			CornerRadius = 14,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = Color.FromArgb("#2F6BFF"),
			VerticalOptions = LayoutOptions.Center
		};
		flowHelp.Clicked += async delegate
		{
			try { await DisplayAlert("方案流程", "点按一行选中步骤并回填参数；长按弹出步骤菜单（返回设置 / 复制 / 删除…）。红色 = 无效步骤。", "好"); }
			catch { }
		};
		Grid flowHeadRow = new Grid
		{
			HeightRequest = 30,
			ColumnSpacing = 6
		};
		flowHeadRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		flowHeadRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		flowHeadRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button opsLink = new Button
		{
			Text = "⋯ 运算页",
			FontSize = 11,
			HeightRequest = 28,
			Padding = new Thickness(8, 0),
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = Color.FromArgb("#1E4FD8"),
			VerticalOptions = LayoutOptions.Center
		};
		opsLink.Clicked += delegate { _ = OpenRunPageAsync(); };
		opsLink.IsVisible = false;   // 运算已在页签里，这个入口默认隐藏
		flowHeadRow.Add(flowHeader, 0, 0);
		flowHeadRow.Add(opsLink, 1, 0);
		flowHeadRow.Add(flowHelp, 2, 0);
		_flowPanelHeader = flowHeadRow;
		flowIn.Children.Add(flowHeadRow);
		// 树块在固定高度的框里滚动（横竖都能滚）：不再把页面撑高
		ScrollView flowScroll = new ScrollView
		{
			Content = _flowList,
			HeightRequest = Math.Max(120, _treePanelHeight - 56),
			Orientation = ScrollOrientation.Both
		};
		_flowPanelScroll = flowScroll;
		flowIn.Children.Add(flowScroll);
		flowBox.Content = flowIn;
		_flowPanelBox = flowBox;
		root.Children.Add(flowBox);

		// 页签：方案运算已并进「设计」页，和桌面版一样设计/运行同一个窗口
		Grid tabBar = new Grid { ColumnSpacing = 0 };
		// 「运算」从页签改成独立页（PlanRunPage）：右滑返回就是回本页，符合系统手势
		// 用户要求：运算放最左；默认仍停在「管理」
		string[] tabNames = { "运算", "管理", "设计", "信息" };
		for (int i = 0; i < tabNames.Length; i++)
		{
			tabBar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			int captured = i;
			Button b = new Button
			{
				Text = tabNames[i],
				FontSize = 13,
				HeightRequest = 34,
				CornerRadius = 0,
				BackgroundColor = i == 1 ? Colors.White : Color.FromArgb("#EEF2F6"),
				TextColor = i == 1 ? Color.FromArgb("#2F6BFF") : TitleColor
			};
			b.Clicked += delegate { SwitchTab(captured); };
			_tabs[i] = b;
			tabBar.Add(b, i, 0);
		}
		_tabBar = tabBar;   // 不放进滚动内容：在 pageHost 里固定在最上面（用户要求钉死）
		SwitchTab(1);   // 默认停在「管理」

		// 管理：面包屑 + 图标 + 右侧「▶ 开始/⏹ 停止」（固定在页头，不随页面滚动）
		// 第 0 列是「‹ 返回」：只在运算独立页（PlanRunPage）显示，点一下 PopAsync 回管理页
		Grid crumbBar = new Grid
		{
			Padding = new Thickness(8, 6, 12, 4),
			BackgroundColor = PageColor,
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		// 「‹ 返回」：44×44 点击区，顶部最左
		_runBackBtn = new Button
		{
			Text = "‹",
			FontSize = 28,
			WidthRequest = 36,
			HeightRequest = 36,
			Padding = new Thickness(0),
			CornerRadius = 10,
			BackgroundColor = Colors.Transparent,
			TextColor = Color.FromArgb("#1E4FD8"),
			IsVisible = false
		};
		_runBackBtn.Clicked += async delegate
		{
			try { await Navigation.PopAsync(); } catch { }
		};
		crumbBar.Add(_runBackBtn, 0, 0);
		Button upBtn = new Button { Text = "↑", FontSize = 14, WidthRequest = 28, HeightRequest = 32, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		upBtn.Clicked += delegate { GoUp(); };
		crumbBar.Add(upBtn, 1, 0);
		crumbBar.Add(_crumb, 2, 0);
		// 新建文件夹/新建方案/刷新 已挪进「更多功能」弹窗（页头腾出位置放 计算方案 + 更多功能 + 开始）
		// 「▶ 运算」：进独立页 PlanRunPage（原来它是第 4 个页签，右滑会直接把整页弹回主页）
		_opsEntryBtn = new Button
		{
			Text = "▶ 运算",
			FontSize = 13,
			HeightRequest = 32,
			WidthRequest = 88,
			Padding = new Thickness(0),
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = Color.FromArgb("#1E4FD8")
		};
		_opsEntryBtn.Clicked += delegate { _ = OpenRunPageAsync(); };
		// 顶部只留「▶ 开始运算」；进运算页入口在方案流程卡片右上角
		// 开始/停止：空闲蓝「▶ 开始」，计算中红「⏹ 停止」，位置固定、计算中也能点
		// 用户要求：页头的「计算方案/方案计算 ▾」删掉（多余）；计算方案在运算区里选，页头只留「更多功能 ▾」+「▶ 开始」
		_runBtn = new Button
		{
			Text = "▶ 开始",
			FontSize = 12,
			HeightRequest = 32,
			WidthRequest = 76,
			Padding = new Thickness(0),
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#2F6BFF"),
			TextColor = Colors.White
		};
		_runBtn.Clicked += delegate { ToggleRun(); };
		crumbBar.Add(_runBtn, 5, 0);
		// 用户要求：更多功能也挪到「开始」旁边，点开弹窗
		Button moreHead = new Button
		{
			Text = "更多功能 ▾",
			FontSize = 11,
			HeightRequest = 32,
			WidthRequest = 78,
			Padding = new Thickness(0),
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = Color.FromArgb("#1E4FD8")
		};
		moreHead.Clicked += delegate { ShowMoreMenu(); };
		crumbBar.Add(moreHead, 4, 0);
		_headerBar = crumbBar;

		// 方案列表
		Border listBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(0)
		};
		_listBox = listBox;
		// 列表本身在固定高度里独立滚动（搜索框按用户要求去掉）
		VerticalStackLayout listPanel = new VerticalStackLayout { Spacing = 0 };
		Grid searchRow = new Grid
		{
			Padding = new Thickness(10, 8, 10, 6),
			ColumnSpacing = 8,
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		searchRow.Add(_planSearch, 0, 0);
		Button clearSearch = new Button
		{
			Text = "✕",
			FontSize = 12,
			WidthRequest = 32,
			HeightRequest = 30,
			Padding = new Thickness(0),
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor,
			CornerRadius = 8
		};
		clearSearch.Clicked += delegate { _planSearch.Text = ""; };
		searchRow.Add(clearSearch, 1, 0);
		// 搜索框不加入界面（用户要求去掉）；搜索能力保留在代码里，需要时再挂回来
		listPanel.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#EEF2F6") });
		listPanel.Children.Add(new ScrollView { Content = _list, HeightRequest = 420 });
		listBox.Content = listPanel;
		root.Children.Add(listBox);
		BuildListFooter();
		_planSearch.TextChanged += delegate { QueuePlanFilter(); };

		// 运算页（照图：期次/连算N期/方向/同位/计算方案/详细内容/执行/清除）
		_ops.IsVisible = false;
		// 用户要求：方案页面改回原先整页一起滑动（固定的几块太小了）
		// 运算页顶部的「方案流程」：和设计页同一份文本（BuildTreeLines），等宽 + 横向滚动，只读
		_ops.Children.Add(new Label { Text = "🌳 方案流程", FontSize = 13, TextColor = TitleColor, Margin = new Thickness(0, 2, 0, 0) });
		_opTreeSelBar = new BoxView
		{
			Color = Color.FromArgb("#332F6BFF"),
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Start,
			InputTransparent = true,
			IsVisible = false
		};
		_opTree = new Label
		{
			FontFamily = MonoFont,
			FontSize = TreeFontSize,
			LineHeight = TreeLineHeightScale,
			LineBreakMode = LineBreakMode.WordWrap,
			TextColor = TitleColor,
			HorizontalOptions = LayoutOptions.Start,
			VerticalOptions = LayoutOptions.Start
		};
		TapGestureRecognizer opTreeTap = new TapGestureRecognizer();
		opTreeTap.Tapped += delegate (object sender, TappedEventArgs e)
		{
			try
			{
				Point? pt = e.GetPosition(_opTree);
				if (!pt.HasValue) return;
				int line = OpTreeLineAtY(pt.Value.Y);
				if (line >= 0) OnOpTreeLineTapped(line);
			}
			catch
			{
			}
		};
		_opTree.GestureRecognizers.Add(opTreeTap);
		_opTree.SizeChanged += delegate { SetOpTreeSelection(_opTreeSelLine); };
#if IOS
		_opTree.HandlerChanged += delegate { HookOpTreeLongPress(); };
		HookOpTreeLongPress();
#endif
		Grid opTreeHost = new Grid { HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Start };
		opTreeHost.Add(_opTreeSelBar);
		opTreeHost.Add(_opTree);
		// 运算页的树也放进固定高度的框里滚动：下面的期次/连算/执行/清除永远在首屏
		_opTreeBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 10 },
			Padding = new Thickness(6),
			HeightRequest = _opTreePanelHeight,
			Content = new ScrollView
			{
				Orientation = ScrollOrientation.Both,
				HorizontalOptions = LayoutOptions.Fill,
				VerticalOptions = LayoutOptions.Fill,
				Content = opTreeHost
			}
		};
		_ops.Children.Add(_opTreeBox);
		_opTreeInfo = new Label
		{
			Text = "",
			IsVisible = false,
			FontSize = 11,
			TextColor = SubColor,
			LineBreakMode = LineBreakMode.WordWrap
		};
		_ops.Children.Add(_opTreeInfo);

		Grid op1 = new Grid { ColumnSpacing = 6 };
		for (int i = 0; i < 3; i++) op1.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		op1.Add(F("期次", _opPeriod), 0, 0);
		op1.Add(F("连算N期（最多100）", _opTerms), 1, 0);
		op1.Add(F("方向", _opDir), 2, 0);
		_ops.Children.Add(op1);

		Grid op2 = new Grid { ColumnSpacing = 6 };
		op2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		op2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		op2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		op2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		op2.Add(F("同位", _opTongwei), 0, 0);
		op2.Add(F("计算方案", _opCalc), 1, 0);
		Button clear = new Button { Text = "清除", BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor, CornerRadius = 10, HeightRequest = 38, WidthRequest = 76, VerticalOptions = LayoutOptions.End };
		clear.Clicked += delegate { ClearPlanResult(); };
		op2.Add(clear, 2, 0);
		HorizontalStackLayout detail2 = new HorizontalStackLayout { Spacing = 3, VerticalOptions = LayoutOptions.End, Margin = new Thickness(4, 0, 0, 6) };
		detail2.Children.Add(_opDetail);
		detail2.Children.Add(new Label { Text = "详细介绍", FontSize = 10, TextColor = SubColor, VerticalOptions = LayoutOptions.Center });
		op2.Add(detail2, 3, 0);
		_ops.Children.Add(op2);

		// 「更多功能 ▾ / 复制结果 / 分享」并排一行（靠右），不再各占一行
		Grid opActions = new Grid { ColumnSpacing = 6 };
		opActions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		opActions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		opActions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		opActions.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		_moreStatus = new Label { Text = "", IsVisible = false, FontSize = 10, TextColor = SubColor, VerticalOptions = LayoutOptions.Center, LineBreakMode = LineBreakMode.TailTruncation };
		opActions.Add(_moreStatus, 0, 0);
		Button copyRes = new Button { Text = "📋", FontSize = 14, HeightRequest = 32, WidthRequest = 42, CornerRadius = 8, Padding = new Thickness(0), BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = Color.FromArgb("#1F2A36"), VerticalOptions = LayoutOptions.Center };
		copyRes.Clicked += async delegate
		{
			try
			{
				await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(CurrentPlanText());
				await DisplayAlert("已复制", "方案结果已复制。", "好");
			}
			catch (Exception ex)
			{
				await DisplayAlert("复制失败", ex.Message, "好");
			}
		};
		opActions.Add(copyRes, 1, 0);
		Button shareRes = new Button { Text = "📤", FontSize = 14, HeightRequest = 32, WidthRequest = 42, CornerRadius = 8, Padding = new Thickness(0), BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White, VerticalOptions = LayoutOptions.Center };
		shareRes.Clicked += async delegate
		{
			try
			{
				await Microsoft.Maui.ApplicationModel.DataTransfer.Share.Default.RequestAsync(
					new Microsoft.Maui.ApplicationModel.DataTransfer.ShareTextRequest
					{
						Text = CurrentPlanText(),
						Title = "方案结果"
					});
			}
			catch (Exception ex)
			{
				await DisplayAlert("分享失败", ex.Message, "好");
			}
		};
		opActions.Add(shareRes, 2, 0);
		_ops.Children.Add(opActions);

		_calcCard = new CalcProgressCard();
		_ops.Children.Add(_calcCard);
		// 旧的细进度条不再放进界面：进度条 + 暂停/中断统一由 _calcCard 提供（统一样式）
		_progress.IsVisible = false;
		_ops.Children.Add(_progText);

		// 结果区：和原先一样固定高度（约屏高 55%，360~760），整页可以一起上下滑
		double resultH = Math.Max(360, Math.Min(760, ScreenHeightPoints() * 0.55));
		_ops.Children.Add(_runClock);
		_resultHost.Children.Add(_result);
		_resultHost.Children.Add(_planStatPanel);
		_resultScroll = new ScrollView { Content = _resultHost, HeightRequest = resultH, MinimumHeightRequest = 240 };
		_ops.Children.Add(_resultScroll);
		BuildDesign();
		root.Children.Add(_design);
		root.Children.Add(_infoPanel);
		root.Children.Add(_ops);   // 「运算」页签（整页一起滑动）

		// 页面级浮层：方案流程里长按步骤时，小菜单贴在那行旁边弹出；点空白关闭。
		// （MAUI 的 FlyoutBase.ContextFlyout 只在 Mac Catalyst/Windows 生效，iOS 不会弹，
		//   所以这里自己做一个同样形态的小菜单，iOS/Android 都能用。）
		_pageScroll = new ScrollView { Content = root };
		// 固定头部（不随页面滚动）：方案组面包屑那一行 + 右侧「▶ 开始 / ⏹ 停止」，
		// 计算中按钮留在原位可点，不会被结果区/进度条顶走。
		// 三行：页签（钉死最上） / 面包屑+开始按钮（固定） / 内容滚动
		Grid pageHost = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Star }
			}
		};
		if (_tabBar != null) pageHost.Add(_tabBar, 0, 0);
		pageHost.Add(crumbBar, 0, 1);
		pageHost.Add(_pageScroll, 0, 2);
		// 保存成功的灰字提示：贴在页面底部（不随内容滚动），1.8 秒后自己消失；菜单浮层在它上面
		pageHost.Add(_toast);
		Grid.SetRowSpan(_toast, 3);
		_menuLayer = new AbsoluteLayout { IsVisible = false };
		BoxView scrim = new BoxView { Color = Color.FromArgb("#22000000") };
		AbsoluteLayout.SetLayoutBounds(scrim, new Rect(0, 0, 1, 1));
		AbsoluteLayout.SetLayoutFlags(scrim, Microsoft.Maui.Layouts.AbsoluteLayoutFlags.All);
		TapGestureRecognizer closeMenu = new TapGestureRecognizer();
		closeMenu.Tapped += delegate { HideStepMenuPopup(); };
		scrim.GestureRecognizers.Add(closeMenu);
		_menuLayer.Children.Add(scrim);
		_menuList = new VerticalStackLayout { Spacing = 0 };
		_menuCard = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#D5DBE3"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 10 },
			Padding = new Thickness(4),
			Content = _menuList
		};
		_menuLayer.Children.Add(_menuCard);
		Grid.SetRowSpan(_menuLayer, 2);
		pageHost.Add(_menuLayer);

		// ===== 方案运算中：居中弹窗（方案名 + 进度条 + 进度%/已用 + 暂停/后台运行/中断）=====
		_runModalLayer = new Grid { IsVisible = false, BackgroundColor = Color.FromArgb("#99000000") };
		Border modalCard = new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 18 },
			Padding = new Thickness(20, 18, 20, 12),
			WidthRequest = 300,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		VerticalStackLayout mv = new VerticalStackLayout { Spacing = 10 };
		HorizontalStackLayout mtitle = new HorizontalStackLayout { Spacing = 8, HorizontalOptions = LayoutOptions.Center };
		mtitle.Children.Add(new ActivityIndicator { IsRunning = true, Color = Color.FromArgb("#1F9D7A"), WidthRequest = 22, HeightRequest = 22, VerticalOptions = LayoutOptions.Center });
		mtitle.Children.Add(new Label { Text = "方案运算中", FontSize = 17, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1F2A36"), VerticalOptions = LayoutOptions.Center });
		mv.Children.Add(mtitle);
		_runModalPlan = new Label { Text = "", FontSize = 14, TextColor = Color.FromArgb("#5A6675"), LineBreakMode = LineBreakMode.TailTruncation };
		mv.Children.Add(_runModalPlan);
		_runModalBar = new ProgressBar { Progress = 0, HeightRequest = 6, ProgressColor = Color.FromArgb("#1F9D7A"), BackgroundColor = Color.FromArgb("#DDF2EA") };
		mv.Children.Add(_runModalBar);
		_runModalPct = new Label { Text = "进度 0% · 已用 00:00", FontSize = 13, TextColor = Color.FromArgb("#1F2A36") };
		mv.Children.Add(_runModalPct);
		_runModalHint = new Label { Text = "可点击「后台运行」缩小为小窗继续计算（不降速）；点小窗可回到弹窗。", FontSize = 11, TextColor = Color.FromArgb("#7A8796"), LineBreakMode = LineBreakMode.WordWrap };
		mv.Children.Add(_runModalHint);
		Grid mb = new Grid { ColumnSpacing = 4, Margin = new Thickness(0, 4, 0, 0) };
		for (int mi = 0; mi < 3; mi++) mb.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		_runModalPause = new Button { Text = "暂停", FontSize = 14, HeightRequest = 40, BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#1F9D7A"), Padding = new Thickness(0) };
		_runModalBg = new Button { Text = "后台运行", FontSize = 14, HeightRequest = 40, BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#1F9D7A"), Padding = new Thickness(0) };
		_runModalStop = new Button { Text = "中断", FontSize = 14, HeightRequest = 40, BackgroundColor = Colors.Transparent, TextColor = Color.FromArgb("#1F9D7A"), Padding = new Thickness(0) };
		mb.Add(_runModalPause, 0, 0);
		mb.Add(_runModalBg, 1, 0);
		mb.Add(_runModalStop, 2, 0);
		mv.Children.Add(mb);
		modalCard.Content = mv;
		_runModalLayer.Children.Add(modalCard);
		pageHost.Add(_runModalLayer);
		Grid.SetRowSpan(_runModalLayer, 3);

		// 后台运行后的小窗条（贴在页面底部，点它回到弹窗）
		_runMiniBar = new Border
		{
			IsVisible = false,
			BackgroundColor = Color.FromArgb("#1F9D7A"),
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 22 },
			Padding = new Thickness(12, 4, 6, 4),
			Margin = new Thickness(10, 0, 10, 12),
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.End
		};
		HorizontalStackLayout mh = new HorizontalStackLayout { Spacing = 4 };
		_runMiniText = new Label { Text = "方案运算中 · 0% · 已用 00:00", FontSize = 12, TextColor = Colors.White, VerticalOptions = LayoutOptions.Center };
		_runMiniBack = new Button { Text = "回到弹窗", FontSize = 11, HeightRequest = 30, Padding = new Thickness(8, 0), CornerRadius = 14, BackgroundColor = Color.FromArgb("#33FFFFFF"), TextColor = Colors.White };
		_runMiniStop = new Button { Text = "中断", FontSize = 11, HeightRequest = 30, Padding = new Thickness(8, 0), CornerRadius = 14, BackgroundColor = Color.FromArgb("#33FFFFFF"), TextColor = Colors.White };
		mh.Children.Add(_runMiniText);
		mh.Children.Add(_runMiniBack);
		mh.Children.Add(_runMiniStop);
		_runMiniBar.Content = mh;
		pageHost.Add(_runMiniBar);
		Grid.SetRowSpan(_runMiniBar, 3);

		Content = WindowNav.Pin(this, 6, pageHost);

		// 弹窗按钮
		_runModalPause.Clicked += delegate
		{
			try
			{
				XyProgress.SetPaused(!XyProgress.Paused);
				_runModalPause.Text = XyProgress.Paused ? "继续" : "暂停";
				TickRunModal();
			}
			catch { }
		};
		_runModalBg.Clicked += delegate
		{
			try
			{
				_runModalMinimized = true; _runModalLayer.IsVisible = false; _runMiniBar.IsVisible = true;
				if (_calcCard != null) _calcCard.SetOverlayHidden(false);
				TickRunModal();
			}
			catch { }
		};
		_runModalStop.Clicked += delegate
		{
			try { _runModalPause.IsEnabled = false; _runModalStop.IsEnabled = false; _runModalBg.IsEnabled = false; _runModalPct.Text = "正在中断…"; } catch { }
			StopRun();
		};
		_runMiniBack.Clicked += delegate
		{
			try
			{
				_runModalMinimized = false; _runMiniBar.IsVisible = false; _runModalLayer.IsVisible = true;
				if (_calcCard != null) _calcCard.SetOverlayHidden(true);
			}
			catch { }
		};
		TapGestureRecognizer miniTap = new TapGestureRecognizer();
		miniTap.Tapped += delegate
		{
			try
			{
				_runModalMinimized = false; _runMiniBar.IsVisible = false; _runModalLayer.IsVisible = true;
				if (_calcCard != null) _calcCard.SetOverlayHidden(true);
			}
			catch { }
		};
		_runMiniBar.GestureRecognizers.Add(miniTap);
		_runMiniStop.Clicked += delegate
		{
			try { _runMiniStop.IsEnabled = false; _runMiniText.Text = "正在中断…"; } catch { }
			StopRun();
		};

		// 运算页的选项
		_opDir.Items.Add("特别号");
		for (int i = 1; i <= 6; i++) _opDir.Items.Add("平码" + "一二三四五六"[i - 1]);
		_opDir.SelectedIndex = 0;
		_opTongwei.Items.Add("同位");
		_opTongwei.Items.Add("绝对同位");
		_opTongwei.Items.Add("最高同位");
		_opTongwei.Items.Add("最低同位");
		_opTongwei.SelectedIndex = 0;
		_opCalc.Items.Add("方案计算");
		_opCalc.Items.Add("自动方案计算");
		_opCalc.Items.Add("目录连算");
		_opCalc.Items.Add("方案结果提取");
		_opCalc.Items.Add("送数据中心");
		_opCalc.SelectedIndex = 0;
		_opCalc.SelectedIndexChanged += delegate { SyncCalcModeButton(); };

		// 上面是「没存过」时的默认值；下面先搬老键，再统一回填一次 + 挂「一改就记」
		// 连算期数默认/上限都是 100 期（超过就夹回 100；输入时立刻纠正）
		_opTerms.TextChanged += delegate
		{
			int v;
			if (int.TryParse((_opTerms.Text ?? "").Trim(), out v) && v > 100) _opTerms.Text = "100";   // 只夹上限，不改默认
		};
		MigrateLegacyPrefs();
		BindUiPrefs();
		_ui.Load();

		LoadList();
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		// 从后台回来：计算不会被取消；若在后台待了 5 秒以上，提示一句「可能被系统挂起过」。
		try
		{
			double bgSecs;
			if (Services.ComputeBg.ConsumeSuspended(out bgSecs))
			{
				string tip = "已从后台恢复（在后台 " + ((int)bgSecs) + " 秒，计算可能被系统挂起过）";
				AppendPlanTip(tip);
			}
		}
		catch { }
		if (DrawStore.Rows.Count == 0 || DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
		// 重建期次列表不算「用户改设置」：这段里不写记忆，免得把上次选的期次盖掉
		_suspendUiSave = true;
		try
		{
			_opPeriod.Items.Clear();
			List<Draw> rows = DrawStore.Rows;
			if (rows.Count > 0)
			{
				// 期数口径（2026-12-12 按用户要求改成「以最新开出的一期为准」）：
				// 期次框只列**已开出**的期，默认选最新开出的那一期，它就是计算基准；
				// 结果里标的是它的下一期（预测期）。不再额外加一项「下一期」。
				int from = Math.Max(0, rows.Count - 60);
				for (int i = from; i < rows.Count; i++)
				{
					if (!IsDrawnRow(rows[i])) continue;
					_opPeriod.Items.Add(DrawText.YearPeriod(rows[i]));
				}
				if (_opPeriod.Items.Count == 0) return;
				// 默认：最后一项 = 最新开出的一期（计算基准）
				_opPeriod.SelectedIndex = _opPeriod.Items.Count - 1;
			}
		}
		finally
		{
			_suspendUiSave = false;
			// 期次列表刚建好：按标签恢复 —— 先通用档、再方案档（方案优先，最后写生效）
			try { _ui.LoadDeferred(); _planUi.LoadDeferred(); } catch { }
			// 期次：每次回到页面都跟到最新开出的那一期（不恢复旧期次，界面不显示未开出的期）
			try { if (_opPeriod.Items.Count > 0) _opPeriod.SelectedIndex = _opPeriod.Items.Count - 1; } catch { }
		}
		// 回到本页时重读当前目录：外部往目录里加了 .fan（电脑上传、别的工具生成）也能马上看到，
		// 不用等 DirIndex 的 5 分钟保鲜期，也不用用户手动点刷新。
		if ((DateTime.UtcNow - _lastListRefreshUtc).TotalSeconds > 2) RefreshList();

		// 离开页面时清空了大树；回来若树为空，从 PlanTreeCache 命中重建（同路径+mtime 不再读盘）
		if (_treeAllLines == null && !string.IsNullOrEmpty(_currentPath))
		{
			try { LoadPlan(_currentPath); } catch (Exception ex) { QFApp.Services.UiPerf.Crash("窗口7 方案页(回到页面重建树)", ex); }
		}
		if (_treeAllLines == null && !string.IsNullOrEmpty(_currentPath)) { try { LoadPlan(_currentPath); } catch { } }
		SyncCalcModeButton();
		StartDrawAutoRefresh();
	}

	/// <summary>运算页/管理页开着时：按彩种间隔自动拉最新开奖并刷新期次（5分彩=60秒；其它默认60秒）。</summary>
	private void StartDrawAutoRefresh()
	{
		try
		{
			if (_drawTimer != null) { _drawTimer.Stop(); _drawTimer = null; }
			// 各彩种分开刷新：5分彩/宾果 4分30秒；每日彩种 4分30秒检查一次，只在开奖窗口内联网
			int sec = DrawRepo.AutoRefreshCheckSeconds(DrawRepo.Cur);
			if (sec <= 0) return;
			_drawTimer = Dispatcher.CreateTimer();
			_drawTimer.Interval = TimeSpan.FromSeconds(sec);
			_drawTimer.Tick += async delegate { try { await AutoRefreshDrawsAsync(); } catch { } };
			_drawTimer.Start();
		}
		catch { }
	}

	private void StopDrawAutoRefresh()
	{
		try { if (_drawTimer != null) { _drawTimer.Stop(); _drawTimer = null; } } catch { }
	}

	/// <summary>手动刷新开奖记录：CC 类至少拉 60 期并翻到和本地重叠，补回没玩时漏掉的期数；合并去重。</summary>
	private async System.Threading.Tasks.Task ManualRefreshDrawsAsync()
	{
		try
		{
			SetMoreStatus("正在手动刷新开奖记录（只补当天，自动去重）…");
			bool ch = await DrawRepo.UpdateCurrentAsync(deep: true);
			await DrawStore.LoadAsync(true);
			if (DrawStore.LoadedType == DrawRepo.Current) RefreshOpPeriodList();
			string msg = ch ? "开奖记录已更新（已补当天、自动去重）" : "开奖记录已是最新（已去重）";
			SetMoreStatus(msg);
			Toast(msg);
			if (ch) { try { if (_treeAllLines != null && _treeAllLines.Count > 0) UpdateOpTree(ShownLines(), ShownNodes()); } catch { } }
		}
		catch (Exception ex)
		{
			SetMoreStatus("手动刷新失败：" + ex.Message);
			Toast("手动刷新失败：" + ex.Message);
		}
	}

	private async System.Threading.Tasks.Task AutoRefreshDrawsAsync()
	{
		try
		{
			if (_running) return;
			if (_busy != null && _busy.IsRunning) return;
			if (!DrawRepo.AutoRefreshDue(DrawRepo.Cur)) return;
			bool ch = await DrawRepo.UpdateCurrentAsync();
			if (!ch) return;
			await DrawStore.LoadAsync(true);
			if (DrawStore.LoadedType != DrawRepo.Current) return;
			RefreshOpPeriodList();
		}
		catch { }
	}

	/// <summary>开奖数据有新增后刷新期次列表：原来选的是最新一期就自动跟到新一期；手选了旧期则保留。</summary>
	private void RefreshOpPeriodList()
	{
		try
		{
			if (_opPeriod == null) return;
			string old = (_opPeriod.SelectedIndex >= 0 && _opPeriod.SelectedIndex < _opPeriod.Items.Count)
				? (_opPeriod.Items[_opPeriod.SelectedIndex] ?? "") : "";
			bool wasLast = _opPeriod.SelectedIndex >= 0 && _opPeriod.SelectedIndex == _opPeriod.Items.Count - 1;
			List<Draw> rows = DrawStore.Rows;
			if (rows == null || rows.Count == 0) return;
			_suspendUiSave = true;
			try
			{
				_opPeriod.Items.Clear();
				int from = Math.Max(0, rows.Count - 60);
				for (int i = from; i < rows.Count; i++)
				{
					if (!IsDrawnRow(rows[i])) continue;
					_opPeriod.Items.Add(DrawText.YearPeriod(rows[i]));
				}
				if (_opPeriod.Items.Count == 0) return;
				if (wasLast || old.Length == 0)
				{
					_opPeriod.SelectedIndex = _opPeriod.Items.Count - 1;
				}
				else
				{
					int idx = -1;
					for (int i = 0; i < _opPeriod.Items.Count; i++)
					{
						if (string.Equals(_opPeriod.Items[i], old, StringComparison.Ordinal)) { idx = i; break; }
					}
					_opPeriod.SelectedIndex = idx >= 0 ? idx : _opPeriod.Items.Count - 1;
				}
			}
			finally
			{
				_suspendUiSave = false;
			}
		}
		catch { }
	}

	/// <summary>「2026年343期」→「2026年344期」（跨年 999 → 次年 001）。</summary>
	private static string NextTargetLabel(string label)
	{
		System.Text.RegularExpressions.Match m =
			System.Text.RegularExpressions.Regex.Match(label ?? "", @"^(\d{4})年(\d{1,3})期$");
		if (!m.Success) return null;
		int year, period;
		if (!int.TryParse(m.Groups[1].Value, out year)) return null;
		if (!int.TryParse(m.Groups[2].Value, out period)) return null;
		period++;
		if (period > 999) { period = 1; year++; }
		return year + "年" + period.ToString("000") + "期";
	}

	protected override void OnDisappearing()
	{
		StopDrawAutoRefresh();
		HideStepMenuPopup();
		// 离开页面：把运算页/设计区的当前值全写一遍并立刻落盘（兜底，防抖队列里没写完的也不丢）
		try
		{
			if (_treeBlock != null) { _treeBlock.Text = ""; _treeBlock = null; }
			_treeAllLines = null; _treeAllColors = null; _treeAllNodes = null;
		}
		catch { }
		try { _ui.SaveNow(); _designUi.SaveNow(); _planUi.SaveNow(); } catch { }
		base.OnDisappearing();
	}

	/// <summary>这一行是不是「已开出」：至少有一个号码有值才算（未来的期不能当基准）。</summary>
	private static bool IsDrawnRow(Draw d)
	{
		if (d == null || d.Balls == null || d.Balls.Length < 7) return false;
		for (int i = 0; i < d.Balls.Length; i++)
		{
			if (d.Balls[i] >= 1) return true;
		}
		return false;
	}

	private static int LastDrawnRowIndex(List<Draw> rows)
	{
		if (rows == null || rows.Count == 0) return -1;
		for (int i = rows.Count - 1; i >= 0; i--)
		{
			if (IsDrawnRow(rows[i])) return i;
		}
		return rows.Count - 1;
	}

	/// <summary>
	/// 方案运算「期次」选中项 → **基准行**下标。
	/// 2026-12-12 口径（用户要求）：期次框列的是**最新开出的一期**，它就是基准；
	/// 计算结果标的是它的下一期（预测期）。所以基准 = 选中项那一行本身。
	/// </summary>
	private int SelectedOpBaseRow(int total)
	{
		List<Draw> rows = DrawStore.Rows;
		if (rows == null || rows.Count == 0) return -1;
		int idx = _opPeriod.SelectedIndex;
		if (idx >= 0 && idx < _opPeriod.Items.Count)
		{
			string sel = (_opPeriod.Items[idx] ?? "").Trim();
			for (int i = rows.Count - 1; i >= 0; i--)
			{
				if (!IsDrawnRow(rows[i])) continue;
				string key = DrawText.YearPeriod(rows[i]);
				if (key == sel) return i;
			}
		}
		return LastDrawnRowIndex(rows);
	}

	/// <summary>基准 2026-342（最新开出）→ 算 343 期。</summary>
	private static string BaseLineOf(List<Draw> rows, int row)
	{
		if (rows == null || row < 0 || row >= rows.Count) return "";
		Draw d = rows[row];
		string cur = d.Date.Substring(0, 4) + "-" + DrawText.Period(d);
		string next = d.Date.Substring(0, 4) + "-" + DrawText.NextPeriod(d);
		return "";   // 用户要求：期次旁不显示长提示（期次控件本身就显示最新开出的那一期）
	}

	private static string PrefText(string key, string def)
	{
		try { return Microsoft.Maui.Storage.Preferences.Get(key, def) ?? def; } catch { return def; }
	}

	private static int PrefInt(string key, int def)
	{
		try { return Microsoft.Maui.Storage.Preferences.Get(key, def); } catch { return def; }
	}

	private static bool PrefFlag(string key, bool def)
	{
		try { return Microsoft.Maui.Storage.Preferences.Get(key, def); } catch { return def; }
	}

	/// <summary>老版本（plan_ui_*）一次性搬到 ui.window7.*，免得升级后设置回默认。</summary>
	private void MigrateLegacyPrefs()
	{
		if (UiState.Get(7, "migrated", false)) return;
		try
		{
			UiState.Set(7, "terms", PrefText(PrefRounds, "1"));
			UiState.Set(7, "dir", PrefInt(PrefDir, _opDir.SelectedIndex));
			UiState.Set(7, "tongwei", PrefInt(PrefTongwei, _opTongwei.SelectedIndex));
			UiState.Set(7, "calc", PrefInt(PrefCalc, _opCalc.SelectedIndex));
			UiState.Set(7, "designTiqu", PrefInt(PrefTiqu, _dTiqu.SelectedIndex));
			UiState.Set(7, "detail", PrefFlag(PrefDetail, true));
			string period = PrefText(PrefPeriod, "");
			if (period.Length > 0) UiState.Set(7, "period", period);
			UiState.Set(7, "migrated", true);
		}
		catch
		{
		}
	}

	/// <summary>
	/// 哪些控件记到哪个键（窗口7）。加新控件只要在下面补一行；
	/// 值的读写/防抖/落盘都由 UiBinder + UiState 统一负责，页面里不再直接碰 Preferences。
	/// </summary>
	private void BindUiPrefs()
	{
		// 运算页（通用档）：没打开方案 / 新建方案时用的默认值
		_ui = new UiBinder(7);
		// 回填期间不写记忆（重建期次列表等程序化赋值不算用户设置）
		_ui.Suppress = delegate { return _suspendUiSave; };
		_ui
			.Period(_opPeriod, "period")        // 运算页：期次（最新开出的那一期），存标签
			.EntryBox(_opTerms, "terms")        // 运算页：连算N期
			.Picker(_opDir, "dir")              // 运算页：方向
			.Picker(_opTongwei, "tongwei")      // 运算页：同位（原版「同名/同位」那一项）
			.Picker(_opCalc, "calc")            // 运算页：计算方案
			.Check(_opDetail, "detail");        // 运算页：详细内容

		// 「设计」页（新步骤选择区）：只是「新建步骤」的模板。
		// 一旦绑到方案里的某一步（_designStep >= 0），这些值就属于方案、不算 UI 记忆：
		// 点选步骤回填（_designBinding）和之后的手改都不写 —— 方案值不会污染记忆。
		_designUi = new UiBinder(7);
		_designUi.Suppress = delegate { return _suspendUiSave || _designBinding || _designStep >= 0; };
		_designUi
			.PickerText(_dType, "designType")   // 步骤类型（按条目文字记，列表会被重建）
			.PickerText(_dAct, "designAct")     // 步骤
			.EntryBox(_dNum1, "designNum1")     // 数字参数1
			.EntryBox(_dNum2, "designNum2")     // 数字参数2
			.Picker(_dTiqu, "designTiqu")       // 结果提取
			.Picker(_dSubmit, "designSubmit")   // 上交方式
			.EntryBox(_dText, "designText");    // 目录/文本参数

		// 当前方案自己的一档：打开方案时 Off→On 并按它恢复（见 ApplyPlanUi）
		_planUi = new UiBinder(7).Off();
		_planUi.Suppress = delegate { return _suspendUiSave; };
		_planUi
			.Period(_opPeriod, "period")
			.EntryBox(_opTerms, "terms")
			.Picker(_opDir, "dir")
			.Picker(_opTongwei, "tongwei")
			.Picker(_opCalc, "calc")
			.Check(_opDetail, "detail");
	}

	/// <summary>
	/// 某个方案的记忆档名：用「相对 XY 的方案路径 + 文件大小」算 FNV-1a 短哈希。
	/// 不用文件名（不同目录下的同名 .fan 会串），也不用绝对路径（沙盒路径随安装变化）。
	/// </summary>
	private static string PlanScopeOf(string path)
	{
		if (string.IsNullOrEmpty(path)) return null;
		string key = path;
		try
		{
			string rel = XyDirs.ToXyRelative(path);
			long len = -1;
			try { len = new FileInfo(path).Length; } catch { }
			key = (rel ?? path) + "|" + len;
		}
		catch
		{
		}
		uint h = 2166136261u;
		for (int i = 0; i < key.Length; i++)
		{
			h ^= key[i];
			h *= 16777619u;
		}
		return "plan" + h.ToString("x8");
	}

	/// <summary>
	/// 打开方案时切到「这个方案自己的一档」：有记录就按它恢复，没有就保持当前值
	/// （绝不拿通用 UI 记忆去盖方案）。同一份方案重复点不重复套档。
	/// </summary>
	private void ApplyPlanUi(string path)
	{
		string scope = PlanScopeOf(path);
		if (scope == null)
		{
			_planUi.Off();
			_planPath = null;
			return;
		}
		if (string.Equals(path, _planPath, StringComparison.Ordinal))
		{
			_planUi.LoadDeferred();
			return;
		}
		_planPath = path;
		_planUi.SetScope(scope);
		_planUi.On();
		_planUi.Load();
		_planUi.LoadDeferred();
	}

	/// <summary>从「文件」页点某个 .fan 进来：直接载入并切到「运算」页签。</summary>
	public void OpenPlan(string path)
	{
		if (string.IsNullOrEmpty(path)) return;
		try
		{
			LoadPlan(path);
			SwitchTab(0);
		}
		catch
		{
		}
	}

	private void SwitchTab(int index)
	{
		_curTab = index;
		HideStepMenuPopup();
		for (int i = 0; i < _tabs.Length; i++)
		{
			_tabs[i].BackgroundColor = i == index ? Colors.White : Color.FromArgb("#EEF2F6");
			_tabs[i].TextColor = i == index ? Color.FromArgb("#2F6BFF") : TitleColor;
		}
		_ops.IsVisible = index == 0;
		if (_pageScroll != null) _pageScroll.IsVisible = true;
		if (index == 0)
		{
			try { if (_pageScroll != null && _ops != null) _ = _pageScroll.ScrollToAsync(_ops, ScrollToPosition.Start, false); } catch { }
			// 用户反馈：运算/管理有时点不动 —— 原来没加载方案时点「运算」会被强制退回「管理」；
			// 现在允许直接切到运算页，只在页面里提示先选方案（不再自动弹回）。
			if (_current == null)
			{
				try { if (_flow != null) _flow.Text = "先选一个方案"; } catch { }
				try
				{
					if (_opTreeInfo != null)
					{
						_opTreeInfo.Text = "还没加载方案：先在「管理」里点一个方案；也可以直接点文件夹做目录连算。";
						_opTreeInfo.IsVisible = true;
					}
				}
				catch { }
				Toast("还没加载方案：先在「管理」里选一个方案");
			}
			else
			{
				try
				{
					if (_opTreeInfo != null && (_opTreeInfo.Text ?? "").StartsWith("还没加载方案"))
					{
						_opTreeInfo.Text = "";
						_opTreeInfo.IsVisible = false;
					}
				}
				catch { }
			}
		}
		_ops.IsVisible = index == 0;
		_design.IsVisible = index == 2;
		_design.IsVisible = index == 2;

		if (_flowPanelBox != null) _flowPanelBox.IsVisible = index != 0;
		if (_planHelp != null) _planHelp.IsVisible = index != 0;
		// 页头（方案组这一行 + 开始/停止）只在「管理」「运算」页签显示，设计与信息页收起来
		if (_headerBar != null) _headerBar.IsVisible = index == 0 || index == 1;
		if (_listBox != null) _listBox.IsVisible = index == 1;
		if (_infoPanel != null) _infoPanel.IsVisible = index == 3;
		// 用户反馈：管理页已有方案流程，切到运算页却不显示 —— 切到运算页时用同一份 _treeAllLines 重刷
		// 「方案流程」块并重新排版（iOS 上隐藏后再显示，ScrollView 里的标签有时会被排成 0 高）。
		if (index == 0)
		{
			try
			{
				if (_treeAllLines != null && _treeAllLines.Count > 0)
				{
					UpdateOpTree(ShownLines(), ShownNodes());
					if (_opTree != null)
					{
						_opTree.WidthRequest = EstimateTreeWidth(ShownLines());
						_opTree.InvalidateMeasure();
					}
					if (_opTreeBox != null)
					{
						_opTreeBox.HeightRequest = _opTreePanelHeight;
						_opTreeBox.InvalidateMeasure();
					}
				}
			}
			catch { }
		}
		// 切回本页签时确保「方案流程」还在：隐藏/显示兄弟面板后 iOS 上 ScrollView 里那块
		// 有时会被重排成 0 高（表现为只剩标题、树空白）。这里在必要时重建一次并恢复选中行。
		if (index != 0)
		{
			try
			{
				bool empty = _flowList == null || _flowList.Children.Count == 0;
				bool zeroHeight = _treeBlock != null && _treeBlock.Height <= 0 && _treeAllLines != null && _treeAllLines.Count > 0;
				if (empty || zeroHeight) RenderDesignTree();
				if (_treeSelectedLine >= 0) SetTreeSelection(_treeSelectedLine);
				if (_flowPanelScroll != null) _flowPanelScroll.InvalidateMeasure();
				if (_treeBlock != null) _treeBlock.InvalidateMeasure();
			}
			catch
			{
			}
		}
		if (index == 3) BuildInfo();
	}


	/// <summary>
	/// 设计页：照原版「步骤类型 / 步骤 / 数字参数1·2 / 文本参数（结果提取·上交方式）/ 添子步骤」。
	/// 在「管理」页的流程表里点一个步骤，这里就载入它的参数；改动会写回 .fan。
	/// </summary>
	/// <summary>信息页：方案信息 + 步骤详情表（照原版）。</summary>
	private void BuildInfo()
	{
		_infoPanel.Children.Clear();
		if (_current == null)
		{
			_infoPanel.Children.Add(new Label { Text = "未选择方案", FontSize = 12, TextColor = SubColor });
			return;
		}

		_infoPanel.Children.Add(new Label { Text = "方案信息", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });
		string rel = "";
		try
		{
			if (!string.IsNullOrEmpty(_currentPath) && _currentPath.StartsWith(XyDirs.PlanDir))
				rel = _currentPath.Substring(XyDirs.PlanDir.Length).TrimStart(System.IO.Path.DirectorySeparatorChar);
			else rel = System.IO.Path.GetFileName(_currentPath ?? "");
		}
		catch { rel = System.IO.Path.GetFileName(_currentPath ?? ""); }

		FanFile.Step root = _current.Steps.Count > 0 ? _current.Steps[0] : null;
		InfoRow("方案名称：", System.IO.Path.GetFileNameWithoutExtension(_currentPath ?? ""));
		InfoRow("方案版本：", "1");
		InfoRow("来源路径：", rel);
		InfoRow("步骤总数：", _current.Steps.Count.ToString());
		try { InfoRow("方案步数：", (_current == null || _current.Steps == null ? "0" : _current.Steps.Count.ToString()) + " 步" + (string.IsNullOrEmpty(_currentPath) ? "" : "（" + System.IO.Path.GetFileName(_currentPath) + "）")); } catch { }
		if (root != null)
		{
			InfoRow("根步骤窗口：", root.Sub.ToString());
			InfoRow("根步骤类型：", root.Act.ToString());
			InfoRow("根步骤结果提取：", root.ResultMake.ToString());
			InfoRow("根步骤上交方式：", root.ResultSaveTo.ToString());
		}
		// 校验结果：级别照源码 FanganXy.cpp:1100-1104 / 1334-1338 ——
		//   m_nValidFangan == 2 → 「有效」，== 1 → 「有错」，< 1 → 「无效」。
		// 源码的 JudgeCanshuValid 只产 0 / 2（有一个步骤 return 0 就 m_nValidFangan=0），
		// 所以这里有硬性违规就是「无效」；我们判不了、也不该冒充有效的（要读运行时数据）记「有错」。
		int badSteps = 0, gapSteps = 0;
		int firstBadStep = -1;
		for (int i = 0; i < _stepChecks.Count; i++)
		{
			if (_stepChecks[i].State == StepCheckState.Invalid)
			{
				badSteps++;
				if (firstBadStep < 0) firstBadStep = i;
			}
			else if (_stepChecks[i].State == StepCheckState.Unchecked) gapSteps++;
		}
		// 结构没读全（校验结果比步骤少）时，缺的那些也按「有错」算，不能显示成有效
		if (_stepChecks.Count < _current.Steps.Count) gapSteps += _current.Steps.Count - _stepChecks.Count;
		string vtext;
		Color vcolor;
		if (badSteps > 0)
		{
			// 直接点名「第几步、第几条规则」，不再只说「N 个步骤无效」
			string first = "";
			if (firstBadStep >= 0 && firstBadStep < _stepChecks.Count && _stepChecks[firstBadStep].Why.Count > 0)
				first = "，第 " + (firstBadStep + 1) + " 步 规则1：" + _stepChecks[firstBadStep].Why[0];
			vtext = "❌ 无效（" + badSteps + " 个步骤无效" + (gapSteps > 0 ? "，" + gapSteps + " 个有错" : "") + first + "；整个方案无效）";
			vcolor = Colors.Red;
		}
		else if (gapSteps > 0)
		{
			vtext = "⚠ 有错（" + gapSteps + " 个步骤的规则本地判不了，见下方明细；不含硬性无效）";
			vcolor = WarnColor;
		}
		else
		{
			vtext = "✅ 有效";
			vcolor = Color.FromArgb("#2E9E7B");
		}
		Grid okRow = new Grid { ColumnSpacing = 8, ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Auto }, new ColumnDefinition { Width = GridLength.Star } } };
		okRow.Add(new Label { Text = "校验结果：", FontSize = 12, TextColor = SubColor }, 0, 0);
		okRow.Add(new Label { Text = vtext, FontSize = 12, TextColor = vcolor, LineBreakMode = LineBreakMode.WordWrap }, 1, 0);
		_infoPanel.Children.Add(okRow);

		_infoPanel.Children.Add(new Label { Text = "步骤详情", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, Margin = new Thickness(0, 8, 0, 0) });

		Grid head = new Grid { ColumnSpacing = 6 };
		string[] cols = { "层级", "窗口", "工作类型", "参数1", "参数2" };
		double[] widths = { 46, 96, 130, 52, 52 };
		for (int i = 0; i < cols.Length; i++)
		{
			head.ColumnDefinitions.Add(new ColumnDefinition { Width = widths[i] });
			head.Add(new Label { Text = cols[i], FontSize = 11, TextColor = SubColor }, i, 0);
		}
		_infoPanel.Children.Add(head);

		for (int i = 0; i < _current.Steps.Count; i++)
		{
			FanFile.Step st = _current.Steps[i];
			Grid row = new Grid { ColumnSpacing = 6 };
			for (int c = 0; c < cols.Length; c++) row.ColumnDefinitions.Add(new ColumnDefinition { Width = widths[c] });
			row.Add(new Label { Text = i.ToString(), FontSize = 11, TextColor = TitleColor }, 0, 0);
			row.Add(new Label { Text = st.Sub.ToString(), FontSize = 11, TextColor = TitleColor }, 1, 0);
			row.Add(new Label { Text = ActionText(i), FontSize = 11, TextColor = TitleColor, LineBreakMode = LineBreakMode.TailTruncation }, 2, 0);
			row.Add(new Label { Text = st.WorkHelp1.ToString(), FontSize = 11, TextColor = TitleColor }, 3, 0);
			row.Add(new Label { Text = st.WorkHelp2.ToString(), FontSize = 11, TextColor = TitleColor }, 4, 0);
			_infoPanel.Children.Add(row);
			_infoPanel.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#EEF2F6") });
		}

		// 校验明细：把每一步「为什么无效 / 哪条规则没校验」列出来，
		// 按「第几步 · 第几条规则」编号，跟源码 JudgeValidBuzou* 里的判断顺序一一对应；
		// 未实现的规则必须在这里和流程表里看得见，不允许静默当有效。
		if (badSteps > 0 || gapSteps > 0)
		{
			_infoPanel.Children.Add(new Label { Text = "校验明细", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, Margin = new Thickness(0, 10, 0, 0) });
			for (int i = 0; i < _stepChecks.Count && i < _current.Steps.Count; i++)
			{
				StepCheckResult cr = _stepChecks[i];
				if (cr.State == StepCheckState.Valid)
				{
					if (cr.Notes.Count == 0 && cr.Warns.Count == 0) continue;
					string stepName0 = "第 " + (i + 1) + " 步 " + _current.Steps[i].ClassName + "." + ActionText(i);
					_infoPanel.Children.Add(new Label { Text = "· " + stepName0 + "（有效，有说明）", FontSize = 10, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap });
					foreach (string n in cr.Notes)
						_infoPanel.Children.Add(new Label { Text = "    · " + n, FontSize = 10, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap });
					foreach (string w in cr.Warns)
						_infoPanel.Children.Add(new Label { Text = "    · " + w, FontSize = 10, TextColor = WarnColor, LineBreakMode = LineBreakMode.WordWrap });
					continue;
				}
				string stepName = "第 " + (i + 1) + " 步 " + _current.Steps[i].ClassName + "." + ActionText(i);
				if (cr.State == StepCheckState.Invalid)
				{
					_infoPanel.Children.Add(new Label { Text = "✗ " + stepName + "（无效）", FontSize = 11, TextColor = Colors.Red, LineBreakMode = LineBreakMode.WordWrap });
					for (int k = 0; k < cr.Why.Count; k++)
						_infoPanel.Children.Add(new Label { Text = "    规则" + (k + 1) + "：" + cr.Why[k], FontSize = 10, TextColor = Colors.Red, LineBreakMode = LineBreakMode.WordWrap });
				}
				else
				{
					_infoPanel.Children.Add(new Label { Text = "? " + stepName + "（有错：规则本地判不了）", FontSize = 11, TextColor = WarnColor, LineBreakMode = LineBreakMode.WordWrap });
					for (int k = 0; k < cr.Gaps.Count; k++)
						_infoPanel.Children.Add(new Label { Text = "    规则" + (k + 1) + "：" + cr.Gaps[k], FontSize = 10, TextColor = WarnColor, LineBreakMode = LineBreakMode.WordWrap });
				}
			}
		}
		// 判定规则不铺在界面上讲：需要时看官方说明卡 / 校验明细
	}

	private void InfoRow(string key, string val)
	{
		Grid g = new Grid { ColumnSpacing = 8, ColumnDefinitions = { new ColumnDefinition { Width = GridLength.Auto }, new ColumnDefinition { Width = GridLength.Star } } };
		g.Add(new Label { Text = key, FontSize = 12, TextColor = SubColor }, 0, 0);
		g.Add(new Label { Text = val, FontSize = 12, TextColor = TitleColor, LineBreakMode = LineBreakMode.TailTruncation }, 1, 0);
		_infoPanel.Children.Add(g);
	}

	private void BuildDesign()
	{
		if (_design.Children.Count > 0) return;
		foreach (KeyValuePair<int, string> kv in FanNames.ClassNames) _dType.Items.Add(kv.Key + " " + kv.Value);
		_dType.SelectedIndexChanged += delegate { FillActs(); };

		// 结果提取：原版下拉的 15 项（与桌面版文字一致）
		_makeNames = new[]
		{
			"不提取", "结果综合", "取百分比综合", "取最低位", "取最高位", "取两头",
			"取非最低位", "取非最高位", "取非两头", "取定位", "取绝对定位",
			"取最低位(只一项)", "取最高位(只一项)", "取次数", "直送数据中心"
		};
		foreach (string n in _makeNames) _dTiqu.Items.Add(n);
		_dTiqu.SelectedIndex = 1;   // 默认取结果综合

		// 上交方式：0 = 上交父步骤，1..11 = 添加暂存器
		_dSubmit.Items.Add("上交父步骤");
		for (int k = 1; k <= 11; k++) _dSubmit.Items.Add("添加暂存器" + k);
		_dSubmit.SelectedIndex = 0;

		_design.Children.Add(F("步骤类型", _dType));
		_design.Children.Add(F("步骤", _dAct));

		Grid nums = new Grid { ColumnSpacing = 6 };
		nums.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		nums.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		nums.Add(F("数字参数1", _dNum1), 0, 0);
		nums.Add(F("数字参数2", _dNum2), 1, 0);
		_design.Children.Add(nums);

		_design.Children.Add(new Label { Text = "文本参数", FontSize = 14, TextColor = TitleColor, Margin = new Thickness(0, 6, 0, 0) });

		Grid txt = new Grid { ColumnSpacing = 6 };
		txt.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		txt.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		txt.Add(F("结果提取", _dTiqu), 0, 0);
		txt.Add(F("上交方式", _dSubmit), 1, 0);
		_design.Children.Add(txt);

		Button addChild = new Button
		{
			Text = "添子步骤",
			FontSize = 13,
			CornerRadius = 18,
			HeightRequest = 40,
			WidthRequest = 120,
			HorizontalOptions = LayoutOptions.Start,
			BackgroundColor = Colors.White,
			TextColor = Color.FromArgb("#2F6BFF")
		};
		addChild.Clicked += delegate { AddChildStep(); };
		_design.Children.Add(addChild);
		Grid textRow = new Grid { ColumnSpacing = 8, Margin = new Thickness(0, 6, 0, 0) };
		textRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		textRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		textRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		textRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		textRow.Add(new Label { Text = "目录/文本参数", FontSize = 12, TextColor = Color.FromArgb("#8A97A5"), VerticalOptions = LayoutOptions.Center }, 0, 0);
		textRow.Add(_dText, 1, 0);
		Button pickDir = new Button { Text = "选择目录", FontSize = 12, HeightRequest = 34, Padding = new Thickness(10, 0), CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = Color.FromArgb("#1F2A36") };
		pickDir.Clicked += async delegate
		{
			// 走 App 内的文件管理器选目录（不用 iOS 文档选择器），选完回填「相对 XY」的写法
			string dir = await Pages.FilesPage.PickFolderAsync(this, "选择步骤目录");
			if (!string.IsNullOrEmpty(dir)) _dText.Text = XyDirs.ToXyRelative(dir);
		};
		textRow.Add(pickDir, 2, 0);
		Button pickFile = new Button { Text = "选择文件", FontSize = 12, HeightRequest = 34, Padding = new Thickness(10, 0), CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = Color.FromArgb("#1F2A36") };
		pickFile.Clicked += async delegate
		{
			// 小窗口文件浏览器：①仅当前步骤 / ②所有文本步骤同一个文件 / ③按序号依次填
			try
			{
				if (_current == null || _current.Steps.Count == 0) return;
				List<KeyValuePair<int, string>> textSteps = new List<KeyValuePair<int, string>>();
				for (int si = 0; si < _current.Steps.Count; si++)
				{
					FanFile.Step st = _current.Steps[si];
					if (st == null) continue;
					if (FanParamEdit.StringIndex(_current, st) <= 0) continue;
					textSteps.Add(new KeyValuePair<int, string>(si, FanParamEdit.GetText(_current, st) ?? ""));
				}
				string startDir = "";
				try { startDir = UiState.Get(7, "design.textdir", ""); } catch { }
				if (string.IsNullOrEmpty(startDir))
				{
					try { if (Directory.Exists(Path.Combine(XyDirs.PlanDir, "9肖"))) startDir = "9肖"; } catch { }
				}
				PlanFilePickerPage picker = new PlanFilePickerPage(textSteps, _sel < 0 ? 0 : _sel, startDir, delegate (int step, string rel)
				{
					try
					{
						if (step < 0 || step >= _current.Steps.Count) return;
						FanFile.Step st = _current.Steps[step];
						if (FanParamEdit.SetText(_current, st, rel))
						{
							if (step == _sel) { _dText.Text = rel; _dTextLoaded = rel; }
						}
					}
					catch { }
				});
				await Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(picker));
			}
			catch (Exception ex) { await DisplayAlertAsync("选择文件", ex.Message, "好"); }
		};
		textRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		textRow.Add(pickFile, 3, 0);
		textRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button clearDir = new Button { Text = "清空", FontSize = 12, HeightRequest = 34, Padding = new Thickness(10, 0), CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = Color.FromArgb("#1F2A36") };
		clearDir.Clicked += delegate { _dText.Text = ""; };
		textRow.Add(clearDir, 4, 0);
		_design.Children.Add(textRow);

		Button saveStep = new Button
		{
			Text = "保存修改",
			FontSize = 13,
			CornerRadius = 18,
			HeightRequest = 40,
			WidthRequest = 120,
			HorizontalOptions = LayoutOptions.Start,
			BackgroundColor = Color.FromArgb("#2F6BFF"),
			TextColor = Colors.White
		};
		saveStep.Clicked += delegate { SaveStep(); };
		_design.Children.Add(saveStep);
		Button batchText = new Button
		{
			Text = "批量改文本…",
			FontSize = 13,
			CornerRadius = 18,
			HeightRequest = 40,
			WidthRequest = 130,
			HorizontalOptions = LayoutOptions.Start,
			BackgroundColor = Color.FromArgb("#EEF4FF"),
			TextColor = Color.FromArgb("#1B3A8B")
		};
		batchText.Clicked += async delegate
		{
			if (_current == null || string.IsNullOrEmpty(_currentPath)) { await DisplayAlertAsync("批量改文本", "先打开一个方案。", "好"); return; }
			try
			{
				string p2 = _currentPath;
				await Navigation.PushAsync(new PlanTextBatchPage(p2, delegate { LoadPlan(p2); }));
			}
			catch (Exception ex) { await DisplayAlertAsync("批量改文本", ex.Message, "好"); }
		};
		_design.Children.Add(batchText);

		_dAct.SelectedIndexChanged += delegate { ApplyDesign(); };
		_dNum1.TextChanged += delegate { ApplyDesign(); };
		_dNum2.TextChanged += delegate { ApplyDesign(); };
		_dTiqu.SelectedIndexChanged += delegate { ApplyDesign(); };
		_dSubmit.SelectedIndexChanged += delegate { ApplyDesign(); };
	}

	private void FillActs()
	{
		_dAct.Items.Clear();
		_actCodes.Clear();
		if (_dType.SelectedIndex < 0) return;
		string first = (_dType.Items[_dType.SelectedIndex] ?? "").Split(' ')[0];
		int sub;
		if (!int.TryParse(first, out sub)) return;
		if (sub == 7)
		{
			// 基本操作类：动作码单独存在 FanNames.BasicOps 里（原来只查 Actions，列表是空的）
			List<KeyValuePair<int, string>> ops = new List<KeyValuePair<int, string>>(FanNames.BasicOps);
			ops.Sort(delegate (KeyValuePair<int, string> a, KeyValuePair<int, string> b) { return a.Key.CompareTo(b.Key); });
			foreach (KeyValuePair<int, string> kv in ops)
			{
				_dAct.Items.Add(kv.Key + " " + kv.Value);
				_actCodes.Add(kv.Key);
			}
		}
		else
		{
			foreach (KeyValuePair<int, string> kv in FanNames.Actions)
			{
				if (kv.Key / 1000 == sub)
				{
					_dAct.Items.Add((kv.Key % 1000) + " " + TmplPreview(kv.Value));
					_actCodes.Add(kv.Key % 1000);
				}
			}
		}
		if (_dAct.Items.Count == 0)
		{
			_dAct.Items.Add("0 （无动作）");
			_actCodes.Add(0);
		}
		_dAct.SelectedIndex = 0;
	}

	/// <summary>
	/// 点中某一步（用户确认的定稿口径）：**选中高亮 + 把这一步的参数回填到下方设计区**
	/// （类型/步骤/数字参数1、2/结果提取/上交方式/文本参数）。
	/// 回填期间用 _designBinding 屏蔽控件事件 —— **绝不写盘、不改方案**；
	/// 只有「修改同类步骤」才落盘。
	/// </summary>
	private void SelectStep(int index)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count) return;
		_sel = index;
		HighlightFlow(index);
		FillDesignFromStep(index);
	}

	/// <summary>
	/// 「返回设置」：和点选同一效果（回填 + 高亮 + 滚到该行），另外给一句 toast；
	/// 不 Push 窗口、不写方案、不改树。
	/// </summary>
	private void BindDesignFromStep(int index)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count) return;
		FillDesignFromStep(index);
		HighlightFlow(index);   // 返回设置也让这一步保持高亮（与点选一致）
		Toast("已把第 " + (index + 1) + " 步的参数带回「新步骤选择」区");
	}

	/// <summary>
	/// 把某一步的 类型/步骤/数字参数1、2/结果提取/上交方式/文本参数 回填到设计区。
	/// 只改控件，不碰 _current —— 所以在 _designBinding 守卫下绝不会有半行写回。
	/// </summary>
	private void FillDesignFromStep(int index)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count) return;
		FanFile.Step st = _current.Steps[index];
		// 照 STEPOFFANGAN 的真实字段取（旧代码是 Params[0..3]，碰巧对；现在模型换了，直接读字段）
		int p1 = st.WorkHelp1;      // +20 m_nWorkHelp1
		int p2 = st.WorkHelp2;      // +24 m_nWorkHelp2
		int rm = st.ResultMake;     // +28 m_bResultMake
		int rs = st.ResultSaveTo;   // +32 m_nResultSaveTo
		// 历史分析期数（窗口1 动作37）：空/0 时按默认 100 期回显（不点保存不会落盘）
		if (st.Sub == 1 && st.Act == 37 && p1 <= 0) p1 = 100;
		string text = "";
		try { text = QFApp.Services.FanParamEdit.GetText(_current, st); } catch { }

		_designStep = index;
		_designBinding = true;
		try
		{
			BuildDesign();
			// 设计区就在本页「设计」页签；不在这个页签时切过去，用户才看得到回填结果
			if (!_design.IsVisible) SwitchTab(2);
			for (int i = 0; i < _dType.Items.Count; i++)
			{
				string s = _dType.Items[i] ?? "";
				if (s.StartsWith(st.Sub + " ")) { _dType.SelectedIndex = i; break; }
			}
			FillActs();
			// 用动作码列表定位（动作名里可能带长参数/空格，靠文本前缀匹配不可靠）
			for (int i = 0; i < _actCodes.Count; i++)
			{
				if (_actCodes[i] == st.Act) { _dAct.SelectedIndex = i; break; }
			}
			_dNum1.Text = p1.ToString();
			_dNum2.Text = p2.ToString();
			_dTiqu.SelectedIndex = Math.Max(0, Math.Min(14, rm));
			_dSubmit.SelectedIndex = Math.Max(0, Math.Min(11, rs));
			_dText.Text = text;
			_dTextLoaded = text;
		}
		finally
		{
			_designBinding = false;
		}
	}

	/// <summary>
	/// 流程表里把当前步骤那一行上高亮条（无效步骤的文字本来就是红的，不动文字颜色）。
	/// 传的是步骤下标（== XyStepTree.Node.Index），这里按 _treeLineNodes 找到块里的行号。
	/// </summary>
	private void HighlightFlow(int index)
	{
		try
		{
			for (int line = 1; line < _treeLineNodes.Count; line++)
			{
				XyStepTree.Node n = _treeLineNodes[line];
				if (n != null && n.Index == index)
				{
					SetTreeSelection(line);
					return;
				}
			}
		}
		catch
		{
		}
	}

	/// <summary>树块的一行高度（布局完成后 = Label 高度 ÷ 行数；等宽 + NoWrap 每行等高）。</summary>
	private double TreePitch()
	{
		try
		{
			int n = _treeLineNodes.Count;
			if (_treeBlock == null || _treeBlock.Height <= 0 || n <= 0) return 0;
			return _treeBlock.Height / n;
		}
		catch
		{
			return 0;
		}
	}

	/// <summary>还没量到高度时的兜底行高（字体尺寸 × 行距倍数 × 约 1.2 倍字体的行高）。</summary>
	private static double TreePitchFallback
	{
		get { return TreeFontSize * TreeLineHeightScale * 1.2; }
	}

	/// <summary>
	/// 整块文本要的宽度：给 Label 一个「不小于实际宽度」的 WidthRequest，
	/// 这样即使 ScrollView 把宽度约束住，WordWrap 也绝不会真的换行（一换行行号就对不上了）。
	/// 半角算 1 格、全角（CJK/全角标点/全角Ｘ）算 2 格，一格约 0.62 em，再留 25% 余量。
	/// </summary>
	private static double EstimateTreeWidth(List<string> lines)
	{
		int maxCells = 0;
		foreach (string s in lines)
		{
			if (string.IsNullOrEmpty(s)) continue;
			int cells = 0;
			foreach (char c in s) cells += c >= 0x2E80 ? 2 : 1;
			if (cells > maxCells) maxCells = cells;
		}
		double w = (maxCells + 2) * TreeFontSize * 0.62 * 1.25;
		if (w < 220) w = 220;
		if (w > 8000) w = 8000;
		return w;
	}

	/// <summary>点击/长按的 y（相对整块 Label 左上角）→ 行号；越界夹到首/末行，-1 表示无效。</summary>
	private int TreeLineAtY(double y)
	{
		if (_treeLineNodes.Count == 0 || y < 0) return -1;
		double pitch = TreePitch();
		if (pitch <= 0) pitch = TreePitchFallback;
		int line = TreeLineAtY(y, pitch);   // 和运算页同一套换算
		if (line < 0) line = 0;
		if (line >= _treeLineNodes.Count) line = _treeLineNodes.Count - 1;
		return line;
	}

	/// <summary>行号 → 步骤下标；根行（0）或越界返回 -1。</summary>
	private int TreeStepIndex(int line)
	{
		if (line <= 0 || line >= _treeLineNodes.Count) return -1;
		XyStepTree.Node n = _treeLineNodes[line];
		return n != null ? n.Index : -1;
	}

	/// <summary>选中行：只挪高亮条（背景），不改文字。</summary>
	private void SetTreeSelection(int line)
	{
		_treeSelectedLine = line;
		try
		{
			if (_treeSelBar == null) return;
			double pitch = TreePitch();
			if (pitch <= 0) pitch = TreePitchFallback;
			if (line < 0 || line >= _treeLineNodes.Count)
			{
				_treeSelBar.IsVisible = false;
				return;
			}
			_treeSelBar.HeightRequest = pitch;
			_treeSelBar.TranslationY = line * pitch;
			_treeSelBar.IsVisible = true;
		}
		catch
		{
		}
	}

	/// <summary>点一行：选中（高亮）+ 回填设计页（和以前点一行一样）。</summary>
	private void OnTreeLineTapped(int line)
	{
		SetTreeSelection(line);
		int idx = TreeStepIndex(line);
		if (idx >= 0) SelectStep(idx);
	}

	/// <summary>长按一行：选中（高亮）+ 在这一行旁边弹出步骤菜单。</summary>
	private void OnTreeLineLongPress(int line)
	{
		int idx = TreeStepIndex(line);
		if (idx < 0) return;
		SetTreeSelection(line);
		ShowStepMenuPopup(idx, line);
	}

	/// <summary>y ÷ 行高 = 行号（设计页、运算页共用同一套命中换算，别各写一份）。</summary>
	private static int TreeLineAtY(double y, double pitch)
	{
		if (y < 0 || pitch <= 0) return -1;
		return (int)Math.Floor(y / pitch);
	}

	/// <summary>
	/// 方案流程整块文本（设计页、运算页**共用这一个方法**，保证逐字符一致）：
	/// 行 0 =「[-]-■方案名称: 文件名」，之后每行一个步骤（XyStepTree.Line(node)）。
	/// 顺带给出每行颜色（无效红 / 未校验棕 / 普通）和 行号→节点 表（行 0 是根行 = null）。
	/// </summary>
	private List<string> BuildTreeLines(List<XyStepTree.Node> nodeRows, string path, int badSteps,
		out List<Color> colors, out List<XyStepTree.Node> lineNodes)
	{
		List<string> lines = new List<string>();
		colors = new List<Color>();
		lineNodes = new List<XyStepTree.Node>();
		lines.Add(XyStepTree.RootPrefix + XyStepTree.RootText(path, badSteps > 0));
		colors.Add(badSteps > 0 ? Colors.Red : TitleColor);
		lineNodes.Add(null);
		foreach (XyStepTree.Node n in nodeRows)
		{
			StepCheckResult cr = (n.Index >= 0 && n.Index < _stepChecks.Count) ? _stepChecks[n.Index] : null;
			bool invalid = cr != null && cr.State == StepCheckState.Invalid;
			bool warn = cr != null && cr.State == StepCheckState.Unchecked;
			lines.Add(XyStepTree.Line(n));
			colors.Add(invalid ? Colors.Red : (warn ? WarnColor : TitleColor));
			lineNodes.Add(n);
		}
		// 树结构读不出来（不是 .fan / 文件坏了）：退回平铺，至少还能看到每一步
		if (nodeRows.Count == 0 && _current != null)
		{
			for (int i = 0; i < _current.Steps.Count; i++)
			{
				lines.Add("   " + _current.Steps[i].ClassName + "." + ActionText(i));
				colors.Add(TitleColor);
				lineNodes.Add(null);
			}
		}
		return lines;
	}

	// ---------------------------------------------------------------- 运算页的方案流程（只读）

	private double OpTreePitch()
	{
		try
		{
			int n = _opTreeLines.Count;
			if (_opTree == null || _opTree.Height <= 0 || n <= 0) return 0;
			return _opTree.Height / n;
		}
		catch
		{
			return 0;
		}
	}

	private int OpTreeLineAtY(double y)
	{
		if (_opTreeLines.Count == 0 || y < 0) return -1;
		double pitch = OpTreePitch();
		if (pitch <= 0) pitch = TreePitchFallback;
		int line = TreeLineAtY(y, pitch);
		if (line < 0) line = 0;
		if (line >= _opTreeLines.Count) line = _opTreeLines.Count - 1;
		return line;
	}

	private int OpTreeStepIndex(int line)
	{
		if (line <= 0 || line >= _opTreeLines.Count) return -1;
		XyStepTree.Node n = _opTreeLines[line];
		return n != null ? n.Index : -1;
	}

	private void SetOpTreeSelection(int line)
	{
		_opTreeSelLine = line;
		try
		{
			if (_opTreeSelBar == null) return;
			double pitch = OpTreePitch();
			if (pitch <= 0) pitch = TreePitchFallback;
			if (line < 0 || line >= _opTreeLines.Count)
			{
				_opTreeSelBar.IsVisible = false;
				return;
			}
			_opTreeSelBar.HeightRequest = pitch;
			_opTreeSelBar.TranslationY = line * pitch;
			_opTreeSelBar.IsVisible = true;
		}
		catch
		{
		}
	}

	/// <summary>运算页点一行：只高亮 + 在树下方显示这一步的只读信息；不改参数、不写盘、不改树。</summary>
	private void OnOpTreeLineTapped(int line)
	{
		SetOpTreeSelection(line);
		int idx = OpTreeStepIndex(line);
		if (idx < 0 || _current == null || idx >= _current.Steps.Count)
		{
			if (_opTreeInfo != null) { _opTreeInfo.Text = ""; _opTreeInfo.IsVisible = false; }
			return;
		}
		FanFile.Step st = _current.Steps[idx];
		int rm = st.ResultMake;     // +28 m_bResultMake
		int rs = st.ResultSaveTo;   // +32 m_nResultSaveTo
		_opTreeInfo.IsVisible = true;
		_opTreeInfo.Text = "第 " + (idx + 1) + " 步 · " + st.ClassName + "." + ActionText(idx)
			+ "\n窗口 " + st.Sub + " · 动作 " + st.Act
			+ " · 数字参数1=" + st.WorkHelp1 + " · 数字参数2=" + st.WorkHelp2
			+ "\n结果提取：" + MakeName(rm) + " · 上交：" + (rs > 0 ? "暂存器" + rs : "父步骤");
	}

	/// <summary>点列表项只切选中态：不重建列表（真实机 186KB 方案点一下卡十几秒，主要就是这里在重建列表）。</summary>
	private void RefreshListSelection()
	{
		try
		{
			string curName = System.IO.Path.GetFileNameWithoutExtension(_currentPath ?? "");
			for (int i = 0; i < _planRowPaths.Count; i++)
			{
				bool selected = curName.Length > 0
					&& string.Equals(System.IO.Path.GetFileNameWithoutExtension(_planRowPaths[i]), curName, StringComparison.OrdinalIgnoreCase);
				if (i < _planRowGrids.Count) _planRowGrids[i].BackgroundColor = selected ? Color.FromArgb("#332F6BFF") : Colors.White;
				if (i < _planRowBars.Count) _planRowBars[i].Color = selected ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#2E9E7B");
				if (i < _planRowIcons.Count) _planRowIcons[i].TextColor = selected ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#2E9E7B");
				if (i < _planRowNames.Count) _planRowNames[i].FontAttributes = selected ? FontAttributes.Bold : FontAttributes.None;
			}
			PerfLog("RefreshListSelection", 0);
		}
		catch
		{
		}
	}

	/// <summary>当前分页要显示的行 / 节点（行号表必须和显示的行一一对应，点选才不走位）。</summary>
	private List<string> ShownLines()
	{
		if (_treeAllLines == null) return new List<string>();
		int show = Math.Min(Math.Max(1, _treeShowCount), _treeAllLines.Count);
		return _treeAllLines.GetRange(0, show);
	}

	private List<XyStepTree.Node> ShownNodes()
	{
		if (_treeAllNodes == null) return new List<XyStepTree.Node>();
		int show = Math.Min(Math.Max(1, _treeShowCount), _treeAllNodes.Count);
		return _treeAllNodes.GetRange(0, show);
	}

	/// <summary>
	/// 设计页树块渲染：只渲染前 _treeShowCount 行（默认 200），下面一个「显示更多」按钮。
	/// 大方案一次性排版上千行会卡十几秒；分页后每次只排版 200 行。
	/// </summary>
	private void RenderDesignTree()
	{
		if (_treeAllLines == null || _treeAllLines.Count == 0 || _treeAllColors == null || _treeAllNodes == null)
		{
			// 没有可显示的行时也要给个明确说明，不能留一块空白
			try
			{
				_flowList.Children.Clear();
				_flowList.Children.Add(new Label
				{
					Text = _current == null ? "还没有加载方案。" : ((_current.Steps == null || _current.Steps.Count == 0) ? "这个方案没有步骤。" : "解析失败：步骤树为空（原因已写 XY\\崩溃日志.txt），请重新点一次方案或点「刷新列表」。"),
					FontSize = 12,
					TextColor = (_current != null && _current.Steps != null && _current.Steps.Count > 0) ? Color.FromArgb("#E53935") : SubColor,

				});
			}
			catch
			{
			}
			return;
		}
		int total = _treeAllLines.Count;
		int show = Math.Min(Math.Max(1, _treeShowCount), total);
		_treeShowCount = show;
		List<string> lines = _treeAllLines.GetRange(0, show);
		List<Color> colors = _treeAllColors.GetRange(0, show);
		_treeLineNodes.Clear();
		_treeLineNodes.AddRange(_treeAllNodes.GetRange(0, show));

		FormattedString fstr = new FormattedString();
		for (int i = 0; i < show; i++)
		{
			fstr.Spans.Add(new Span
			{
				Text = lines[i] + (i + 1 < show ? "\n" : ""),
				TextColor = colors[i],
				FontAttributes = i == 0 ? FontAttributes.Bold : FontAttributes.None
			});
		}
		_treeSelBar = new BoxView
		{
			Color = Color.FromArgb("#332F6BFF"),
			HorizontalOptions = LayoutOptions.Fill,
			VerticalOptions = LayoutOptions.Start,
			InputTransparent = true,
			IsVisible = false
		};
		_treeBlock = new Label
		{
			FormattedText = fstr,
			FontFamily = MonoFont,
			FontSize = TreeFontSize,
			LineHeight = TreeLineHeightScale,
			LineBreakMode = LineBreakMode.WordWrap,
			WidthRequest = EstimateTreeWidth(lines),
			HorizontalOptions = LayoutOptions.Start,
			VerticalOptions = LayoutOptions.Start
		};
		_treeHost = new Grid { HorizontalOptions = LayoutOptions.Start, VerticalOptions = LayoutOptions.Start };
		_treeHost.Add(_treeSelBar);
		_treeHost.Add(_treeBlock);
		TapGestureRecognizer tap = new TapGestureRecognizer();
		tap.Tapped += delegate (object sender, TappedEventArgs e)
		{
			try
			{
				Point? pt = e.GetPosition(_treeBlock);
				if (!pt.HasValue) return;
				int line = TreeLineAtY(pt.Value.Y);
				if (line >= 0) OnTreeLineTapped(line);
			}
			catch
			{
			}
		};
		_treeBlock.GestureRecognizers.Add(tap);
		_treeBlock.SizeChanged += delegate { SetTreeSelection(_treeSelectedLine); };
#if IOS
		_treeBlock.HandlerChanged += delegate { HookTreeLongPress(); };
		HookTreeLongPress();
#endif
		_flowList.Children.Clear();
		_flowList.Children.Add(_treeHost);
		if (_treeNote != null) _flowList.Children.Add(_treeNote);
		if (total > show)
		{
			_treeMoreBtn = new Button
			{
				Text = "显示更多（已显示 " + show + " / 共 " + total + " 行）",
				FontSize = 12,
				HeightRequest = 34,
				CornerRadius = 8,
				HorizontalOptions = LayoutOptions.Start,
				BackgroundColor = Color.FromArgb("#EEF2F6"),
				TextColor = TitleColor
			};
			_treeMoreBtn.Clicked += delegate
			{
				_treeShowCount += TreePageSize;
				RenderDesignTree();
				UpdateOpTree(ShownLines(), ShownNodes());
			};
			_flowList.Children.Add(_treeMoreBtn);
		}
		else
		{
			_treeMoreBtn = null;
		}
	}

	private void UpdateOpTree(List<string> lines, List<XyStepTree.Node> lineNodes)
	{
		try
		{
			if (_opTree == null) return;
			_opTree.Text = string.Join("\n", lines.ToArray());
			_opTree.WidthRequest = EstimateTreeWidth(lines);
			_opTreeLines.Clear();
			if (lineNodes != null) _opTreeLines.AddRange(lineNodes);
			_opTreeSelLine = -1;
			if (_opTreeSelBar != null) _opTreeSelBar.IsVisible = false;
			if (_opTreeInfo != null) { _opTreeInfo.Text = ""; _opTreeInfo.IsVisible = false; }
		}
		catch
		{
		}
	}

	/// <summary>元素在页面内容坐标系里的 Y（累加父级 Y，再减页面滚动）。</summary>
	private double ViewYInPage(VisualElement v)
	{
		try
		{
			double y = 0;
			Element e = v;
			Element stop = _pageScroll != null ? _pageScroll.Content : null;
			while (e != null && !ReferenceEquals(e, stop) && e is VisualElement ve)
			{
				y += ve.Y;
				e = ve.Parent;
			}
			if (_pageScroll != null) y -= _pageScroll.ScrollY;
			return y;
		}
		catch
		{
			return 0;
		}
	}

	/// <summary>运算页的长按菜单：返回设置 / 详细设置 / 添加子步骤 / 粘贴 / 删除 / 修改同类步骤（提示去设计页）。</summary>
	private void ShowOpStepMenu(int index, int line)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count || _menuLayer == null || _menuCard == null) return;
		_sel = index;
		_menuList.Children.Clear();
		string[] items = { "返回设置（去设计页回填）", "详细设置", "添加子步骤", "粘贴后步骤", "删除步骤", "修改同类步骤（请到设计页）", "关闭" };
		foreach (string raw in items)
		{
			string item = raw;
			Grid row = new Grid { HeightRequest = 34, BackgroundColor = Colors.Transparent, Padding = new Thickness(12, 0, 12, 0) };
			row.Add(new Label
			{
				Text = item,
				FontSize = 13,
				TextColor = TitleColor,
				VerticalOptions = LayoutOptions.Center,
				VerticalTextAlignment = TextAlignment.Center
			});
			TapGestureRecognizer tap = new TapGestureRecognizer();
			int capturedOpIndex = index;
			tap.Tapped += delegate
			{
				// 同上：先关浮层再执行会把当前行从视图树摘掉，统一排到下一帧
				string act2 = item;
				if (Dispatcher != null)
					Dispatcher.DispatchSafe("PlanPage", delegate { OnOpStepMenuItem(capturedOpIndex, act2); });
				else
					OnOpStepMenuItem(capturedOpIndex, act2);
			};
			row.GestureRecognizers.Add(tap);
			_menuList.Children.Add(row);
		}
		double menuH = items.Length * 34 + 8;
		double viewH = _menuLayer.Height > 0 ? _menuLayer.Height : (Height > 0 ? Height : 640);
		double pitch = OpTreePitch();
		if (pitch <= 0) pitch = TreePitchFallback;
		double rowY = ViewYInPage(_opTree) + line * pitch;
		double y = rowY;
		if (y + menuH > viewH - 8) y = rowY - menuH + pitch;
		if (y < 8) y = 8;
		double x = 16;
		if (Width > 0 && x + 232 > Width) x = Math.Max(8, Width - 240);
		AbsoluteLayout.SetLayoutBounds(_menuCard, new Rect(x, y, 228, menuH));
		_menuLayer.IsVisible = true;
	}

	/// <summary>把设计页流程块滚到某一步那一行（行号=步骤下标+1）。</summary>
	private void ScrollDesignTreeToLine(int stepIndex)
	{
		try
		{
			if (_flowPanelScroll == null) return;
			int line = stepIndex + 1;
			double pitch = TreePitch();
			if (pitch <= 0) pitch = TreePitchFallback;
			double y = Math.Max(0, line * pitch - 40);
			_ = _flowPanelScroll.ScrollToAsync(0, y, true);
		}
		catch
		{
		}
	}

	private void OnOpTreeLineLongPress(int line)
	{
		int idx = OpTreeStepIndex(line);
		if (idx < 0) return;
		SetOpTreeSelection(line);
		ShowOpStepMenu(idx, line);
	}

#if IOS
	/// <summary>给运算页流程块挂长按（和设计页同一套：原生 UILongPress → y → 行号）。</summary>
	private void HookOpTreeLongPress()
	{
		try
		{
			if (_opTree == null) return;
			UIKit.UIView view = _opTree.Handler != null ? _opTree.Handler.PlatformView as UIKit.UIView : null;
			if (view == null) return;
			if (view.GestureRecognizers != null)
			{
				for (int i = 0; i < view.GestureRecognizers.Length; i++)
					if (view.GestureRecognizers[i] is UIKit.UILongPressGestureRecognizer) return;
			}
			UIKit.UILongPressGestureRecognizer lp = new UIKit.UILongPressGestureRecognizer(OnOpTreeLongPress);
			lp.MinimumPressDuration = 0.45;
			lp.CancelsTouchesInView = false;
			view.UserInteractionEnabled = true;
			view.AddGestureRecognizer(lp);
		}
		catch
		{
		}
	}

	private void OnOpTreeLongPress(UIKit.UILongPressGestureRecognizer gr)
	{
		try
		{
			if (gr == null || gr.State != UIKit.UIGestureRecognizerState.Began) return;
			CoreGraphics.CGPoint p = gr.LocationInView(gr.View);
			int line = OpTreeLineAtY(p.Y);
			if (line >= 0) OnOpTreeLineLongPress(line);
		}
		catch
		{
		}
	}
#endif

	/// <summary>
	/// 设计区控件变化时**不再实时写方案**（逍遥 GUI 实测：左下「新步骤选择」区的值只有在
	/// 「修改同类步骤」/「保存修改」这类明确动作时才落到某一步上）。
	/// 真正的写入统一走 ApplyDesignTo(index)。
	/// </summary>
	private void ApplyDesign()
	{
	}

	/// <summary>
	/// 把「新步骤选择」区当前的取值写到**指定的那一步**（只有保存/修改同类步骤会调用）。
	/// 只动 index 这一条：动作码、数字参数1/2、结果提取、上交方式、文本参数。
	/// </summary>
	private void ApplyDesignTo(int index)
	{
		if (_designBinding) return;
		if (_current == null || index < 0 || index >= _current.Steps.Count) return;
		FanFile.Step st = _current.Steps[index];
		if (_dAct.SelectedIndex >= 0 && _dAct.SelectedIndex < _actCodes.Count)
		{
			// 动作码直接取并行列表（不解析文本：动作名里可能带长参数/空格）
			_current.SetAct(index, _actCodes[_dAct.SelectedIndex]);
		}
		int v1, v2;
		if (int.TryParse((_dNum1.Text ?? "").Trim(), out v1))
		{
			// 历史分析期数（窗口1 动作37）：上限 100 期；超过就夹到 100 并回显
			if (st.Sub == 1 && st.Act == 37 && v1 > 100)
			{
				v1 = 100;
				if ((_dNum1.Text ?? "").Trim() != "100") _dNum1.Text = "100";
			}
			_current.SetParam(index, 0, v1);
		}
		if (int.TryParse((_dNum2.Text ?? "").Trim(), out v2)) _current.SetParam(index, 1, v2);
		if (_dTiqu.SelectedIndex >= 0) _current.SetParam(index, 2, _dTiqu.SelectedIndex);
		if (_dSubmit.SelectedIndex >= 0) _current.SetParam(index, 3, _dSubmit.SelectedIndex);
		// 文本参数（目录/路径）改动也一起写回 .fan
		try
		{
			string now = _dText.Text ?? "";
			if (!string.Equals(now, _dTextLoaded, StringComparison.Ordinal))
			{
				if (QFApp.Services.FanParamEdit.SetText(_current, st, now)) _dTextLoaded = now;
			}
		}
		catch
		{
		}
	}

	private void SaveStep()
	{
		if (_current == null || string.IsNullOrEmpty(_currentPath))
		{
			_ = DisplayAlert("提示", "先加载一个方案。", "好");
			return;
		}
		// 保存目标 = **当前高亮选中的那一步**（用户就是在这一步上改的）；
		// 没有选中（_sel<0）才退回「返回设置」带回设计区的那一步。
		int target = _sel >= 0 ? _sel : _designStep;
		if (target < 0 || target >= _current.Steps.Count)
		{
			_ = DisplayAlert("提示", "请先点选一个步骤（点树上的某一行，或长按「返回设置」），再点保存。", "好");
			return;
		}
		try
		{
			// 磁盘上的原字节才是要留的 .bak（内存里 _current.Data 已经被改过了）
			byte[] oldData = null;
			try { oldData = File.ReadAllBytes(_currentPath); } catch { }
			if (_designBinding) _designBinding = false;   // 防止守卫残留把写入挡掉
			ApplyDesignTo(target);   // 只写这一步
			byte[] newData = _current.Save();
			if (oldData != null && !FanFile.Differs(oldData, newData))
			{
				// 值没变：也要给反馈，不能“点了没反应”
				Toast("第 " + (target + 1) + " 步没有需要保存的修改");
				return;
			}
			// 写盘后必须让解析缓存失效：同一秒内 mtime 可能没变，否则重载会拿旧树
			InvalidatePlanCache();
			// 写完立刻重读方案 + 重建流程树：树上文字马上变成新参数（不再等下次加载）
			WritePlanAndReload(oldData, newData, target, "已保存第 " + (target + 1) + " 步");
		}
		catch (Exception ex)
		{
			_ = DisplayAlert("保存失败", ex.Message, "好");
		}
	}

	/// <summary>清掉解析缓存（写盘/外部改动后必须调，否则同一秒内重载会复用旧树）。</summary>
	private void InvalidatePlanCache()
	{
		_cachePath = null;
		_cacheLen = 0;
		_cacheTime = DateTime.MinValue;
		_cacheFan = null;
		_cacheScheme = null;
	}

	private void AddChildStep()
	{
		if (_current == null || string.IsNullOrEmpty(_currentPath))
		{
			_ = DisplayAlert("提示", "先加载一个方案。", "好");
			return;
		}
		// 没点步骤时默认加到根步骤下面，保证「添子步骤」随时可用
		int parent = _sel;
		if (parent < 0 || parent >= _current.Steps.Count) parent = 0;
		if (_dType.SelectedIndex < 0)
		{
			_dType.SelectedIndex = 0;
			FillActs();
		}

		int window = 7, act = 0, h1 = 0, h2 = 0;
		if (_dType.SelectedIndex >= 0)
		{
			string s = (_dType.Items[_dType.SelectedIndex] ?? "").Split(' ')[0];
			int.TryParse(s, out window);
		}
		if (_dAct.SelectedIndex >= 0 && _dAct.SelectedIndex < _actCodes.Count) act = _actCodes[_dAct.SelectedIndex];
		int.TryParse((_dNum1.Text ?? "").Trim(), out h1);
		int.TryParse((_dNum2.Text ?? "").Trim(), out h2);
		// 历史分析期数（窗口1 动作37）：界面上默认/上限都按 100 期
		if (window == 1 && act == 37)
		{
			if (h1 <= 0) h1 = 100;
			if (h1 > 100) h1 = 100;
		}
		int rm = _dTiqu.SelectedIndex < 0 ? 0 : _dTiqu.SelectedIndex;
		int rs = _dSubmit.SelectedIndex < 0 ? 0 : _dSubmit.SelectedIndex;

		byte[] data = _current.Save();
		byte[] result;
		int newIndex;
		string err;
		if (!FanTreeEdit.AddChild(data, parent, window, act, h1, h2, rm, rs, out result, out newIndex, out err))
		{
			_ = DisplayAlert("添子步骤失败", err, "好");
			return;
		}
		// 每次改结构先留一份原样备份，然后重载流程树；成功只在底部闪一行灰字，不弹框
		WritePlanAndReload(data, result, newIndex, "已加子步骤：第 " + (parent + 1) + " 步下面");
	}

	private string CurDir
	{
		get
		{
			string b = XyDirs.PlanDir;
			return string.IsNullOrEmpty(_rel) ? b : System.IO.Path.Combine(b, _rel);
		}
	}

	private void GoUp()
	{
		if (string.IsNullOrEmpty(_rel)) return;
		int i = _rel.LastIndexOf(System.IO.Path.DirectorySeparatorChar);
		_rel = i > 0 ? _rel.Substring(0, i) : "";
		_selectedDirRel = _rel;   // 回到上层后，默认把当前所在目录作为目录连算目标
		LoadList();
	}

	/// <summary>点「进入」/双击文件夹：进入该目录（同时把它作为目录连算目标）。</summary>
	private void EnterDir(string targetRel)
	{
		_rel = targetRel ?? "";
		_selectedDirRel = _rel;
		LoadList();
	}

	/// <summary>单击文件夹：只选中，不进入；并自动把「计算方案」切到「目录连算」。</summary>
	private void SelectDir(string targetRel)
	{
		_selectedDirRel = targetRel ?? "";
		RefreshDirSelection();
		try
		{
			int idx = _opCalc.Items.IndexOf("目录连算");
			if (idx >= 0 && _opCalc.SelectedIndex != idx) _opCalc.SelectedIndex = idx;
			SyncCalcModeButton();
		}
		catch { }
		UpdateListFooter();
	}

	private void RefreshDirSelection()
	{
		for (int i = 0; i < _dirRowRels.Count; i++)
		{
			bool selected = string.Equals(_dirRowRels[i], _selectedDirRel, StringComparison.OrdinalIgnoreCase);
			if (i < _dirRowGrids.Count) _dirRowGrids[i].BackgroundColor = selected ? Color.FromArgb("#332F6BFF") : Colors.White;
			if (i < _dirRowBars.Count) _dirRowBars[i].Color = selected ? Color.FromArgb("#2F6BFF") : Colors.Transparent;
			if (i < _dirRowNames.Count) _dirRowNames[i].FontAttributes = selected ? FontAttributes.Bold : FontAttributes.None;
		}
	}

	private string DirSelHint()
	{
		if (string.IsNullOrEmpty(_selectedDirRel)) return "";
		string name = "";
		try { name = System.IO.Path.GetFileName(_selectedDirRel.TrimEnd(System.IO.Path.DirectorySeparatorChar)); } catch { }
		if (name.Length == 0) name = "方案组";
		return " ｜ 已选目录：" + name + "（计算方案已切到「目录连算」）";
	}

	private async System.Threading.Tasks.Task NewFolderAsync()
	{
		string name = await DisplayPromptAsync("新建文件夹", "文件夹名", "创建", "取消", "例如 我的方案");
		if (string.IsNullOrWhiteSpace(name)) return;
		try
		{
			Directory.CreateDirectory(System.IO.Path.Combine(CurDir, name.Trim()));
			DirIndex.ClearDir(CurDir);   // 目录 mtime 在部分文件系统上不随增删变，缓存要手动失效
			LoadList();
		}
		catch (Exception ex)
		{
			await DisplayAlert("创建失败", ex.Message, "好");
		}
	}

	private async System.Threading.Tasks.Task AddFileAsync()
	{
		string pick = await Pickers.Choose(this, "新建方案", new string[] { "新建空方案（导入后编辑）", "从文件导入 .fan" });
		if (pick == null || pick == "取消") return;
		if (pick.StartsWith("从文件"))
		{
			await ImportAsync();
			return;
		}

		string name = await DisplayPromptAsync("新建方案", "方案名（自动加 .fan）", "创建", "取消", "新方案");
		if (string.IsNullOrWhiteSpace(name)) return;
		try
		{
			string file = name.Trim();
			if (!file.EndsWith(".fan", StringComparison.OrdinalIgnoreCase)) file += ".fan";
			string path = System.IO.Path.Combine(CurDir, file);
			if (!File.Exists(path))
			{
				// 用包内最小的方案做模板，保证是合法 TGFNP 文件。
				// ListPlans() 会递归扫整个方案组（5 万多个），放后台线程，别让「新建方案」卡住界面。
				byte[] tpl = null;
				try
				{
					tpl = await System.Threading.Tasks.Task.Run(delegate
					{
						byte[] t = null;
						List<string> all = XyDirs.ListPlans();
						if (all.Count > 0)
						{
							try { t = File.ReadAllBytes(all[0]); } catch { }
						}
						return t;
					});
				}
				catch
				{
				}
				if (tpl != null) FanGuard.Write(path, tpl, "新建方案");
				else FanGuard.Write(path, new byte[] { 84, 71, 70, 78, 80 });
			}
			DirIndex.ClearDir(CurDir);
			LoadList();
		}
		catch (Exception ex)
		{
			await DisplayAlert("创建失败", ex.Message, "好");
		}
	}

	private async System.Threading.Tasks.Task ReimportAsync()
	{
		int n = await XyDirs.ReimportAsync();
		DirIndex.Clear();   // 重新导入成批写盘：整片缓存作废
		LoadList();
		await DisplayAlert("重新导入", "方案组现在有 " + n + " 个 .fan", "好");
	}

	private async System.Threading.Tasks.Task ImportAsync()
	{
		string msg = await XyDirs.ImportFanAsync();
		DirIndex.Clear();   // 导入落在方案组里，可能不在当前目录
		LoadList();
		await DisplayAlert("导入方案", msg, "好");
	}

	private void LoadList()
	{
		_ = LoadListAsync(false);
	}

	/// <summary>右上角「⟳」：跳过缓存重新读盘。</summary>
	private void RefreshList()
	{
		_ = LoadListAsync(true);
	}

	/// <summary>
	/// 列表加载主流程（异步）：
	///   清列表 → 先摆最近打开/常用 → 后台枚举目录 → 回主线程只渲染前 200 行。
	/// 目录枚举（可能几万项）在 Task.Run 里，期间界面可以滚动、可以输入过滤，不会假死。
	/// </summary>
	private async System.Threading.Tasks.Task LoadListAsync(bool forceRefresh)
	{
		System.Diagnostics.Stopwatch perfList = System.Diagnostics.Stopwatch.StartNew();
		_lastListRefreshUtc = DateTime.UtcNow;
		int seq = ++_listSeq;
		_listPumpSeq++;
		_listBusyAll = false;
		_listSnap = null;
		_listMatch = new List<DirEntry>();
		_listShown = 0;
		_listCapped = false;
		_listTiming = "";
		_listQuery = (_planSearch.Text ?? "").Trim();
		_list.Children.Clear();
		ResetPlanRows();

		string dir = CurDir;
		_crumb.Text = CrumbText();

		// ① 先摆「最近打开 / 常用」：只读 XY\最近方案.txt（几十行），首屏立刻有内容
		_recents = new List<RecentPlan>();   // 不再读「最近打开」
		if (_listQuery.Length == 0) RenderRecents();

		// ② 枚举期间的状态行（列表本身仍可滚动、可输入，不假死）
		_listFoot.Text = "正在读取目录…（可先滚动或输入搜索，界面不会假死）";
		SetFootButtons(false, false);
		_list.Children.Add(_listFooter);

		// ③ 目录枚举丢到后台线程（DirIndex 内部还带「目录 + mtime」缓存）；XyDirs.Ensure() 也放进去：
		//    首次运行它要把包内方案拷进方案组、还会递归数一遍 .fan，绝不能占着 UI 线程。
		DirSnapshot snap = null;
		string err = "";
		try
		{
			snap = await System.Threading.Tasks.Task.Run(delegate
			{
				XyDirs.Ensure();
				return DirIndex.Get(dir, "*.fan", forceRefresh);
			});
		}
		catch (Exception ex)
		{
			err = ex.Message;
		}
		if (seq != _listSeq) return;   // 期间又切了目录/刷新：这次结果作废

		Microsoft.Maui.ApplicationModel.MainThread.BeginInvokeOnMainThread(delegate
		{
			if (seq != _listSeq) return;
			if (snap == null)
			{
				_listFoot.Text = "读取目录失败：" + err;
				SetFootButtons(false, false);
				return;
			}
			_listSnap = snap;
			_listTiming = snap.FromCache ? "缓存命中" : ("读取 " + snap.EnumerateMs + " ms");
			PerfLog("列表枚举 x" + snap.FileCount + (snap.FromCache ? "（缓存命中）" : "（未缓存）"), snap.EnumerateMs);
			ApplyPlanFilter();   // 填 _listMatch → 渲染前 200 行
			PerfLog("列表首屏 x" + _listShown + " 行（共 " + snap.FileCount + "，缓存" + (snap.FromCache ? "命中" : "未命中") + "）", perfList.ElapsedMilliseconds);
		});
	}

	private string CrumbText()
	{
		string crumb = "方案组";
		if (!string.IsNullOrEmpty(_rel))
		{
			crumb += " > " + _rel.Replace(System.IO.Path.DirectorySeparatorChar, '>').Replace(">", " > ");
		}
		return crumb;
	}

	private void ResetPlanRows()
	{
		_planRowPaths.Clear();
		_planRowGrids.Clear();
		_planRowBars.Clear();
		_planRowIcons.Clear();
		_planRowNames.Clear();
		_dirRowRels.Clear();
		_dirRowGrids.Clear();
		_dirRowBars.Clear();
		_dirRowIcons.Clear();
		_dirRowNames.Clear();
	}

	/// <summary>搜索框：200ms 防抖后再过滤（输入时不一个一个字符地重建行）。</summary>
	private void QueuePlanFilter()
	{
		try
		{
			if (Dispatcher == null)
			{
				ApplyPlanFilter();
				return;
			}
			if (_listFilterTimer == null)
			{
				_listFilterTimer = Dispatcher.CreateTimer();
				_listFilterTimer.Interval = TimeSpan.FromMilliseconds(200);
				_listFilterTimer.Tick += delegate
				{
					_listFilterTimer.Stop();
					ApplyPlanFilter();
				};
			}
			_listFilterTimer.Stop();
			_listFilterTimer.Start();
		}
		catch
		{
			ApplyPlanFilter();
		}
	}

	/// <summary>
	/// 按搜索词过滤（文件名或去扩展名的文件名，忽略大小写），最多取 5000 条匹配；
	/// 过滤只在本机内存里的路径表上做（几万条 IndexOf 只要几毫秒），不重新读盘。
	/// </summary>
	private void ApplyPlanFilter()
	{
		System.Diagnostics.Stopwatch perfFilter = System.Diagnostics.Stopwatch.StartNew();
		_listPumpSeq++;
		_listBusyAll = false;
		string q = (_planSearch.Text ?? "").Trim();
		_listQuery = q;
		_listMatch = new List<DirEntry>();
		_listCapped = false;
		if (_listSnap != null && _listSnap.Files != null)
		{
			DirEntry[] files = _listSnap.Files;
			for (int i = 0; i < files.Length; i++)
			{
				DirEntry f = files[i];
				if (f == null) continue;
				if (q.Length > 0)
				{
					string name = f.Name ?? "";
					string stem = System.IO.Path.GetFileNameWithoutExtension(name);
					if (stem.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0
						&& name.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
				}
				_listMatch.Add(f);
				// 「最多取 5000 个用于过滤」：只在有搜索词时截住；空搜索要能一直翻到「共 N」
				if (q.Length > 0 && _listMatch.Count >= PlanFilterCap)
				{
					_listCapped = true;
					break;
				}
			}
		}
		_listShown = Math.Min(PlanListPageSize, _listMatch.Count);
		RenderPlanList();
		PerfLog("列表过滤 q=\"" + q + "\" 匹配 " + _listMatch.Count + (_listCapped ? "(截断)" : "") + " 显示 " + _listShown, perfFilter.ElapsedMilliseconds);
	}

	/// <summary>整块重画列表（只在换目录/过滤/缓存刷新时调；「加载更多」只追加）。</summary>
	private void RenderPlanList()
	{
		_list.Children.Clear();
		ResetPlanRows();
		if (_listSnap == null)
		{
			// 枚举还没回来：最近方案 + 状态行（用户此时输入过滤词会走到这里）
			if (_listQuery.Length == 0) RenderRecents();
			SetFootButtons(false, false);
			_list.Children.Add(_listFooter);
			return;
		}
		if (_listQuery.Length == 0) RenderRecents();
		RenderDirRows();
		RenderFileRows(0, _listShown);
		RenderEmptyStateIfNeeded(CurDir);
		UpdateListFooter();
		_list.Children.Add(_listFooter);
		RefreshDirSelection();
		RefreshListSelection();
	}

	/// <summary>首屏「最近打开 / 常用」：点一行直接打开，和本目录里的文件行完全一样。</summary>
	private void RenderRecents()
	{
		// 用户要求：方案页不再显示「最近打开 / 常用」，列表直接从当前目录的文件夹/方案开始。
		// 这里保留方法名（调用点不动），但不渲染任何内容。
		if (_recents != null && _recents.Count > 0) _recents.Clear();
	}

	private void RenderDirRows()
	{
		if (_listSnap == null || _listSnap.Dirs == null) return;
		for (int i = 0; i < _listSnap.Dirs.Length; i++)
		{
			DirEntry d = _listSnap.Dirs[i];
			if (d == null) continue;
			string name = d.Name;
			string targetRel = string.IsNullOrEmpty(_rel) ? name : System.IO.Path.Combine(_rel, name);
			bool selected = string.Equals(targetRel, _selectedDirRel, StringComparison.OrdinalIgnoreCase);
			Grid row = Row("📁", name, "", Color.FromArgb("#2F6BFF"), delegate { SelectDir(targetRel); },
				selected ? Color.FromArgb("#2F6BFF") : null, selected, null, "进入", delegate { EnterDir(targetRel); }, targetRel);
			// 双击文件夹也能进入（单击仍是选中）
			try
			{
				TapGestureRecognizer dbl = new TapGestureRecognizer { NumberOfTapsRequired = 2 };
				dbl.Tapped += delegate { EnterDir(targetRel); };
				row.GestureRecognizers.Add(dbl);
			}
			catch { }
			_list.Children.Add(row);
			_list.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#EEF2F6") });
		}
	}

	/// <summary>渲染 [_listMatch] 的 [from, to) 行（分页/追加共用）。</summary>
	private void RenderFileRows(int from, int to)
	{
		string curName = "";
		try { curName = System.IO.Path.GetFileNameWithoutExtension(_currentPath ?? ""); } catch { }
		if (from < 0) from = 0;
		if (to > _listMatch.Count) to = _listMatch.Count;
		for (int i = from; i < to; i++)
		{
			DirEntry f = _listMatch[i];
			if (f == null) continue;
			string path = f.Path;
			string name = System.IO.Path.GetFileNameWithoutExtension(f.Name ?? "");
			long kb = f.Size / 1024;
			bool selected = curName.Length > 0 && string.Equals(name, curName, StringComparison.OrdinalIgnoreCase);
			// 选中：浅蓝底 + 左 3pt 蓝竖条 + 名字加粗（▮ 也从绿变蓝）；未选中保持原来的白底 + 绿 ▮
			Color accent = selected ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#2E9E7B");
			Grid row = Row("▮", name, kb > 0 ? kb + " KB" : "", accent,
				delegate { LoadPlan(path); }, selected ? Color.FromArgb("#2F6BFF") : null, selected, path);
			_list.Children.Add(row);
			_list.Children.Add(new BoxView { HeightRequest = 1, Color = Color.FromArgb("#EEF2F6") });
		}
	}

	private void RenderEmptyStateIfNeeded(string dir)
	{
		if (_listSnap == null) return;
		if (_listSnap.DirCount > 0 || _listSnap.FileCount > 0) return;
		if (_listQuery.Length > 0)
		{
			_list.Children.Add(new Label
			{
				Text = "没有文件名包含「" + _listQuery + "」的方案。",
				FontSize = 12,
				TextColor = SubColor,
				Margin = new Thickness(16, 12)
			});
			return;
		}
		VerticalStackLayout empty = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(12) };
		empty.Children.Add(new Label { Text = "这个目录里没有 .fan 文件。", FontSize = 12, TextColor = SubColor });
		empty.Children.Add(new Label { Text = "状态：" + (XyDirs.LastImportInfo ?? ""), FontSize = 11, TextColor = SubColor });
		empty.Children.Add(new Label { Text = dir, FontSize = 10, TextColor = SubColor });
		Button again = new Button { Text = "重新导入自带方案", FontSize = 12, HeightRequest = 36, CornerRadius = 8, BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White };
		again.Clicked += delegate { _ = ReimportAsync(); };
		empty.Children.Add(again);
		Button imp = new Button { Text = "从文件导入 .fan", FontSize = 12, HeightRequest = 36, CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
		imp.Clicked += delegate { _ = ImportAsync(); };
		empty.Children.Add(imp);
		_list.Children.Add(empty);
	}

	/// <summary>给状态行用的数字（35,769 这种带千分位，肉眼好读）。</summary>
	private static string NumText(int n)
	{
		return n.ToString("N0", System.Globalization.CultureInfo.InvariantCulture);
	}

	/// <summary>底部状态行 + 「加载更多 / 全部加载」按钮（只在有更多行时出现）。</summary>
	private void UpdateListFooter()
	{
		int total = _listSnap == null ? 0 : _listSnap.FileCount;
		if (_listBusyAll)
		{
			_listFoot.Text = "正在加载 " + NumText(_listShown) + " / " + NumText(_listMatch.Count) + "…（可继续滚动；嫌慢可点 ✕ 清空搜索或换目录）";
		}
		else if (_listQuery.Length > 0)
		{
			_listFoot.Text = (_listCapped
					? "匹配超过 " + NumText(PlanFilterCap) + " 条，只取前 " + NumText(PlanFilterCap) + " 条（多输几个字缩小范围）"
					: "匹配 " + NumText(_listMatch.Count) + " 条")
				+ " · 已显示 " + NumText(_listShown) + (_listTiming.Length > 0 ? " · " + _listTiming : "");
		}
		else
		{
			_listFoot.Text = "已显示 " + NumText(_listShown) + " / 共 " + NumText(total) + (_listTiming.Length > 0 ? " · " + _listTiming : "");
		}
		string dirHint = DirSelHint();
		if (dirHint.Length > 0) _listFoot.Text = (_listFoot.Text ?? "") + dirHint;
		bool more = _listShown < _listMatch.Count;
		SetFootButtons(more && !_listBusyAll, more && !_listBusyAll);
		if (_listMoreBtn != null) _listMoreBtn.Text = "加载更多（再 " + PlanListPageSize + "）";
		if (_listAllBtn != null) _listAllBtn.Text = "全部加载 (" + NumText(_listMatch.Count) + ")";
	}

	private void SetFootButtons(bool more, bool all)
	{
		if (_listFootButtons == null) return;
		_listFootButtons.IsVisible = more || all;
		if (_listMoreBtn != null) _listMoreBtn.IsVisible = more;
		if (_listAllBtn != null) _listAllBtn.IsVisible = all;
	}

	private void BuildListFooter()
	{
		_listMoreBtn = new Button
		{
			Text = "加载更多（再 " + PlanListPageSize + "）",
			FontSize = 12,
			HeightRequest = 34,
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = Color.FromArgb("#1E4FD8")
		};
		_listMoreBtn.Clicked += delegate { AppendMorePlanRows(PlanListPageSize); };
		_listAllBtn = new Button
		{
			Text = "全部加载",
			FontSize = 12,
			HeightRequest = 34,
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#FFF4E5"),
			TextColor = Color.FromArgb("#B26A00")
		};
		_listAllBtn.Clicked += delegate { _ = LoadAllPlanRowsAsync(); };
		_listFootButtons = new Grid
		{
			ColumnSpacing = 8,
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Auto },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		_listFootButtons.Add(_listMoreBtn, 0, 0);
		_listFootButtons.Add(_listAllBtn, 1, 0);
		_listFootButtons.IsVisible = false;
		// 「⟳ 刷新」：一直显示在列表底部，点了强制重读当前目录（新放进来的 .fan 立刻出现）
		_listRefreshBtn = new Button
		{
			Text = "⟳ 刷新",
			FontSize = 12,
			HeightRequest = 32,
			Padding = new Thickness(10, 0),
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = Color.FromArgb("#1E4FD8"),
			HorizontalOptions = LayoutOptions.Start
		};
		_listRefreshBtn.Clicked += delegate
		{
			try { DirIndex.ClearDir(CurDir); } catch { }
			RefreshList();
		};
		_listFooter.Children.Add(_listFoot);
		_listFooter.Children.Add(_listFootButtons);
		_listFooter.Children.Add(_listRefreshBtn);
	}

	/// <summary>「加载更多」：只追加新行，不重建已经显示的行（footer 先摘下来再放回最后）。</summary>
	private void AppendMorePlanRows(int count)
	{
		if (_listSnap == null || count <= 0) return;
		if (_listShown >= _listMatch.Count)
		{
			UpdateListFooter();
			return;
		}
		int to = Math.Min(_listMatch.Count, _listShown + count);
		bool footerThere = _list.Children.Contains(_listFooter);
		if (footerThere) _list.Children.Remove(_listFooter);
		RenderFileRows(_listShown, to);
		_listShown = to;
		if (footerThere) _list.Children.Add(_listFooter);
		UpdateListFooter();
		RefreshListSelection();
	}

	/// <summary>
	/// 「全部加载」：用户明确要求时一次铺完，但要先提示可能卡。
	/// 为了别一次性把主线程钉死，按 500 行一块用 Dispatcher 分批追加（界面还能滚）。
	/// </summary>
	private async System.Threading.Tasks.Task LoadAllPlanRowsAsync()
	{
		if (_listBusyAll || _listSnap == null) return;
		int remain = _listMatch.Count - _listShown;
		if (remain <= 0)
		{
			UpdateListFooter();
			return;
		}
		bool ok = await DisplayAlert(
			"全部加载",
			"要一次显示 " + NumText(_listMatch.Count) + " 行（还有 " + NumText(remain) + " 行没显示）。\n"
			+ "行数很多时可能卡几秒、也占内存；只想找某个方案的话，用上面的搜索框更快。\n\n仍要继续吗？",
			"继续", "取消");
		if (!ok) return;
		_listBusyAll = true;
		int token = ++_listPumpSeq;
		UpdateListFooter();
		PumpAllPlanRows(token);
	}

	private void PumpAllPlanRows(int token)
	{
		if (token != _listPumpSeq || !_listBusyAll) return;
		if (_listShown >= _listMatch.Count)
		{
			_listBusyAll = false;
			UpdateListFooter();
			return;
		}
		AppendMorePlanRows(500);
		try
		{
			if (Dispatcher != null) Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(16), delegate { PumpAllPlanRows(token); });
			else PumpAllPlanRows(token);
		}
		catch
		{
			PumpAllPlanRows(token);
		}
	}

	/// <summary>
	/// 方案/目录列表的一行。
	/// barColor 非空时最左边画 3pt 竖条（方案文件：未选绿、选中蓝）；
	/// selected=true 时整行半透明主色底（浅色模式看是浅蓝，深色模式也分辨得出）+ 名字加粗。
	/// </summary>
	private Grid Row(string icon, string name, string size, Color iconColor, Action onTap, Color barColor = null, bool selected = false, string planPath = null, string actionText = null, Action onAction = null, string dirRel = null)
	{
		Grid row = new Grid
		{
			Padding = new Thickness(0, 10, 12, 10),
			ColumnSpacing = 8,
			BackgroundColor = selected ? Color.FromArgb("#332F6BFF") : Colors.White,
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = 3 },                // 0：左侧竖条（选中蓝 / 未选绿 / 目录透明）
				new ColumnDefinition { Width = 24 },               // 1：图标（📁 / ▮）
				new ColumnDefinition { Width = GridLength.Star },  // 2：名字
				new ColumnDefinition { Width = GridLength.Auto }   // 3：大小
			}
		};
		BoxView bar = new BoxView { Color = barColor ?? Colors.Transparent, VerticalOptions = LayoutOptions.Fill };
		Label iconLabel = new Label { Text = icon, FontSize = 14, TextColor = iconColor, VerticalOptions = LayoutOptions.Center, HorizontalTextAlignment = TextAlignment.Center };
		Label nameLabel = new Label
		{
			Text = name,
			FontSize = 13,
			TextColor = TitleColor,
			FontAttributes = selected ? FontAttributes.Bold : FontAttributes.None,
			VerticalOptions = LayoutOptions.Center,
			LineBreakMode = LineBreakMode.TailTruncation
		};
		row.Add(bar, 0, 0);
		row.Add(iconLabel, 1, 0);
		row.Add(nameLabel, 2, 0);
		if (!string.IsNullOrEmpty(actionText) && onAction != null)
		{
			Button enterBtn = new Button
			{
				Text = actionText,
				FontSize = 10,
				HeightRequest = 26,
				Padding = new Thickness(7, 0),
				CornerRadius = 6,
				BackgroundColor = Color.FromArgb("#EEF2F6"),
				TextColor = Color.FromArgb("#1F2A36"),
				VerticalOptions = LayoutOptions.Center
			};
			enterBtn.Clicked += delegate { onAction(); };
			row.Add(enterBtn, 3, 0);
		}
		else if (!string.IsNullOrEmpty(size))
			row.Add(new Label { Text = size, FontSize = 10, TextColor = SubColor, VerticalOptions = LayoutOptions.Center }, 3, 0);
		if (onTap != null)
		{
			TapGestureRecognizer tap = new TapGestureRecognizer();
			tap.Tapped += delegate { onTap(); };
			row.GestureRecognizers.Add(tap);
		}
		// 方案文件行登记下来：点列表项时只改这些控件的选中态，不重建列表
		if (!string.IsNullOrEmpty(planPath))
		{
			_planRowPaths.Add(planPath);
			_planRowGrids.Add(row);
			_planRowBars.Add(bar);
			_planRowIcons.Add(iconLabel);
			_planRowNames.Add(nameLabel);
		}
		if (!string.IsNullOrEmpty(dirRel))
		{
			_dirRowRels.Add(dirRel);
			_dirRowGrids.Add(row);
			_dirRowBars.Add(bar);
			_dirRowIcons.Add(iconLabel);
			_dirRowNames.Add(nameLabel);
		}
		return row;
	}

	/// <summary>步骤菜单（全屏列表版，保留给别处用）：长按现在走 ShowStepMenuPopup 的行旁小菜单。</summary>
	private async System.Threading.Tasks.Task ShowStepMenu(int index)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count) return;
		_sel = index;
		string pick = await Pickers.Choose(this, "步骤操作（第 " + (index + 1) + " 步）", StepMenuItems);
		if (string.IsNullOrEmpty(pick) || pick == "取消") return;
		RunStepMenu(index, pick);
	}

	/// <summary>
	/// 已废弃的旧「返回设置」实现（会 Push 窗口页）。
	/// 按用户确认的最终口径：返回设置**只回填「新步骤选择」区**，不跳转到任何窗口，
	/// 现在右键菜单直接调 BindDesignFromStep(index)，本方法不再被调用，已删除。
	/// </summary>

	/// <summary>步骤参数编辑窗口的一个字段。</summary>
	private sealed class StepField
	{
		public string Label;
		public string Kind;        // int / pick / text
		public string[] Options;   // pick 用
		public int ParamIndex;     // 0 = m_nWorkHelp1，1 = m_nWorkHelp2
		public int Offset;         // pick：写入值 = SelectedIndex + Offset
		public int Min, Max;
		public int Value;
		public string Text;
		public string Hint;
		public Entry Entry;
		public Picker Picker;
	}

	private static StepField IntField(string label, int paramIndex, int value, int min, int max, string hint = "")
	{
		return new StepField { Label = label, Kind = "int", ParamIndex = paramIndex, Value = value, Min = min, Max = max, Hint = hint ?? "" };
	}

	private static StepField PickField(string label, int paramIndex, int value, string[] options, int offset, string hint = "")
	{
		return new StepField { Label = label, Kind = "pick", ParamIndex = paramIndex, Value = value, Options = options, Offset = offset, Hint = hint ?? "" };
	}

	private static StepField TextField(string label, string text, string hint = "")
	{
		return new StepField { Label = label, Kind = "text", Text = text ?? "", Hint = hint ?? "" };
	}

	/// <summary>按「窗口 + 动作码」列这一步真正需要的参数（照 ChuliFanganWindowN / m_nWorkHelp1/2）。</summary>
	private static List<StepField> BuildStepFields(FanFile.Step st)
	{
		List<StepField> f = new List<StepField>();
		if (st == null) return f;
		int h1 = st.WorkHelp1;      // +20 m_nWorkHelp1
		int h2 = st.WorkHelp2;      // +24 m_nWorkHelp2
		string[] tongwei = { "同位", "最高同位", "最低同位", "绝对同位", "最高绝对同位", "最低绝对同位" };
		switch (st.Sub)
		{
			case 0:   // 目录循环类
				switch (st.Act)
				{
					case 1:   // 数字循环
						f.Add(IntField("起始数", 0, h1, 1, 100000, "从起始数开始，每次 +1"));
						f.Add(IntField("结束数", 1, h2, 1, 100000, "到结束数为止；起始 > 结束时倒着数"));
						break;
					case 3:   // 默认目录的名称循环
						f.Add(PickField("用库", 0, h1, new[] { "通用库 (.txt)", "专用库 (.xyk)" }, 0, "按扩展名挑文件"));
						break;
					case 5:   // 同位循环
						f.Add(IntField("判断期数", 0, h1, 1, 99, "往前看几期的同位"));
						f.Add(PickField("同位模式", 1, h2, tongwei, 1, "对应 m_nWorkHelp2 = 1..6"));
						break;
					case 6:   // 多期计算直送数据中心
						f.Add(IntField("期数", 0, h1, 2, 99, "最近 N 期整批送数据中心"));
						break;
				}
				break;

			case 1:   // 公式查询类
				switch (st.Act)
				{
					// 「设置公式项数 / 加减公式项数」只改 m_nWorkHelp1，自己没有窗口界面：
					// 以前这里没有分支，「返回设置」只能跳去查询窗口，改了根本不写回步骤 →
					// 用户改 0项→2项 后流程树仍是 0项、仍然判无效。这里补上真正的输入框。
					case 29:  // 设置公式项数
					case 44:  // 设置公式项数（另一个动作码）
						f.Add(IntField("公式项数", 0, h1, 1, 36, "原版范围 1..36；填 0 会被判无效"));
						break;
					case 45:  // 加减公式项数
						f.Add(IntField("加减公式项数", 0, h1, -35, 35, "在原项数上加减，-35..35"));
						break;
				}
				break;

			case 7:   // 基本操作类
				switch (st.Act)
				{
					case 21:  // 修改当前循环的计算方向
						f.Add(IntField("计算方向", 0, h1, 1, 9, "1..6 平码一~六，7 特别号"));
						break;
					case 22:  // 增减当前循环的期次位置
						f.Add(IntField("增减期次", 0, h1, -1000, 1000, "负数为往前调"));
						break;
					case 23:  // 当前循环数字 → 默认名称
					case 24:  // 默认名称 → 默认目录
					case 27:  // 清空所有文本框
						break;
					case 25:  // 设置当前循环默认目录（文本参数在下面统一加）
					case 26:  // 设置当前循环默认名称
						break;
					case 13:  // 文本框内容添到另一文本框
					case 14:  // 文本框内容替换另一文本框
						f.Add(IntField("源文本框号", 0, h1, 12, 82, "12..82"));
						f.Add(IntField("目标文本框号", 1, h2, 12, 82, "12..82"));
						break;
					case 15:  // 保存到指定文本文件
					case 28:  // 添加到指定文本文件
					case 16:  // 指定文本文件替换文本框
					case 29:  // 指定文本文件添加文本框
						f.Add(IntField("文本框号", 0, h1, 12, 82, "12..82"));
						break;
					default:  // 其余都是「文本框号」
						f.Add(IntField("文本框号", 0, h1, 12, 82, "12..82（原版文本框编号）"));
						break;
				}
				break;

			case 9:   // 方案后期处理类
				switch (st.Act)
				{
					case 1:   // 设置写测试暂存器
						f.Add(PickField("写测试暂存器", 0, h1, new[] { "不允许", "允许" }, 0, "源码固定写 11 号测试暂存器；0=不允许、1=允许"));
						break;
					case 2:   // 默认方案结果的组合提取（组合条件在下面统一加）
						f.Add(IntField("分析期数", 0, h1, 1, 99, ""));
						break;
					case 4:   // 默认方案结果的同位
						f.Add(IntField("判断期数", 0, h1, 1, 99, ""));
						f.Add(PickField("同位模式", 1, h2, tongwei, 1, "对应 m_nWorkHelp2 = 1..6"));
						break;
					case 6:   // 清空指定暂存器
						f.Add(IntField("暂存器号", 0, h1, 1, 11, "1..11"));
						break;
					case 7:   // 暂存器替换文本框
					case 8:   // 暂存器添加文本框
						f.Add(IntField("暂存器号", 0, h1, 1, 11, "1..11"));
						f.Add(IntField("文本框号", 1, h2, 12, 82, "12..82"));
						break;
					case 9:   // 数据中心组合处理（组合条件在下面统一加）
					case 10:  // 数据中心带次数组合处理
						break;
					case 11:  // 默认方案结果送数据中心
						f.Add(IntField("期数", 0, h1, 1, 99, "最近 N 期方案结果送数据中心"));
						break;
					case 12:  // 数据中心显示到文本框
						f.Add(IntField("文本框号", 0, h1, 12, 82, "12..82"));
						break;
				}
				break;
		}
		return f;
	}

	/// <summary>这一步要不要文本参数（目录/名称/文件路径/组合条件）。</summary>
	private static bool StepNeedsText(FanFile.Step st)
	{
		if (st == null) return false;
		if (st.Sub == 7)
		{
			// 25/26 目录与名称；15/16/28/29 文本框 ↔ 指定文本文件；
			// 30..35 保存/添加公式到指定文件、从指定文件替换/添加公式（源码都用 m_iPosPathfile 当路径）
			if (st.Act >= 30 && st.Act <= 35) return true;
			return st.Act == 25 || st.Act == 26 || st.Act == 15 || st.Act == 16 || st.Act == 28 || st.Act == 29;
		}
		if (st.Sub == 9) return st.Act == 2 || st.Act == 9 || st.Act == 10;
		return false;
	}

	/// <summary>文本参数的路径类别：Dir=选目录、File=选文件、None=组合条件/名称这类长文本（不给 📁）。</summary>
	private enum PathKind
	{
		None,
		Dir,
		File
	}

	/// <summary>
	/// 哪一步的文本参数真是路径（照源码 m_iPosPathfile 的用途）：
	///   窗口7 动作25「设置当前循环默认目录」→ 目录；
	///   动作15/28（文本框内容存/加到指定文本文件）、16/29（指定文本文件替换/添加文本框）、
	///   30..35（保存/添加公式到指定文件、从指定文件替换/添加公式）→ 文件；
	///   动作26「设置当前循环默认名称」、窗口9 的组合条件（动作2/9/10）都是长文本，不给按钮。
	/// </summary>
	private static PathKind TextPathKind(FanFile.Step st)
	{
		if (st == null || st.Sub != 7) return PathKind.None;
		switch (st.Act)
		{
			case 25: return PathKind.Dir;
			case 15: case 16: case 28: case 29:
			case 30: case 31: case 32: case 33:
			case 34: case 35: return PathKind.File;
			default: return PathKind.None;
		}
	}

	/// <summary>
	/// 路径输入框下面那行小字：显示**相对 XY** 的路径（没有 D:\ 这种本机盘符），
	/// 并说明点 📁 只是回填，还要点「保存到方案」才写进 .fan。
	/// </summary>
	private static string PathHintText(string text, PathKind kind)
	{
		string what = kind == PathKind.Dir ? "目录" : "文件";
		if (string.IsNullOrEmpty(text))
			return "点 📁 从 App 的 XY 目录树里选" + what + "（真机没有 D 盘）；选完还要点「保存到方案」才生效。";
		bool exists = false;
		try
		{
			string abs = XyDirs.FromXyRelative(text);
			exists = kind == PathKind.Dir ? Directory.Exists(abs) : File.Exists(abs);
		}
		catch
		{
		}
		string tail = exists ? "（本机存在）" : "（本机还没有，运行时会建/找）";
		string rel = XyDirs.RelInXy(text);
		if (rel.Length > 0) return "相对 XY：" + rel.Replace('\\', '/') + tail;
		if (text.Length > 2 && char.IsLetter(text[0]) && text[1] == ':')
			return "这不是本机路径（" + text + "）；点 📁 从 XY 里重选。";
		return "不在 XY 里：" + text + "；点 📁 可从 XY 里重选。";
	}

	/// <summary>窗口0/7/9 的步骤设置窗口：按动作给出字段，改完写回 h1/h2/文本参数并重载方案（流程树跟着变）。</summary>
	private async System.Threading.Tasks.Task ShowStepParamEditor(int index)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count) return;
		FanFile.Step st = _current.Steps[index];
		int rm = st.ResultMake;     // +28 m_bResultMake
		int save = st.ResultSaveTo; // +32 m_nResultSaveTo
		string oldText = "";
		bool hasTextSlot = false;
		try
		{
			oldText = FanParamEdit.GetText(_current, st);
			hasTextSlot = FanParamEdit.StringIndex(_current, st) > 0;
		}
		catch
		{
		}

		List<StepField> fields = BuildStepFields(st);
		bool wantsText = StepNeedsText(st);
		if (fields.Count == 0 && !(wantsText && hasTextSlot) && rm == 0 && save == 0)
		{
			await DisplayAlert("该步骤没有可编辑参数",
				"「" + st.ClassName + "." + ActionText(index) + "」这一步没有需要填写的参数"
				+ (wantsText ? "（原方案里也没有它的文本参数槽）" : "") + "。",
				"好");
			return;
		}

		ContentPage page = new ContentPage { Title = "步骤设置", BackgroundColor = PageColor };
		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(14, 12, 14, 24) };
		root.Children.Add(new Label
		{
			Text = "第 " + (index + 1) + " 步  " + st.ClassName + "." + ActionText(index),
			FontSize = 15,
			TextColor = TitleColor,
			FontAttributes = FontAttributes.Bold,
			LineBreakMode = LineBreakMode.WordWrap
		});

		foreach (StepField f in fields)
		{
			if (f.Kind == "int")
			{
				f.Entry = new Entry { Text = f.Value.ToString(), Keyboard = Keyboard.Numeric, FontSize = 14 };
				root.Children.Add(F(f.Label + "（" + f.Min + ".." + f.Max + "）", f.Entry));
			}
			else if (f.Kind == "pick")
			{
				f.Picker = new Picker { Title = f.Label, FontSize = 14 };
				foreach (string o in f.Options) f.Picker.Items.Add(o);
				f.Picker.SelectedIndex = Math.Max(0, Math.Min(f.Options.Length - 1, f.Value - f.Offset));
				root.Children.Add(F(f.Label, f.Picker));
			}
			else
			{
				f.Entry = new Entry { Text = f.Text ?? "", FontSize = 14 };
				root.Children.Add(F(f.Label, f.Entry));
			}
			if (!string.IsNullOrEmpty(f.Hint))
				root.Children.Add(new Label { Text = f.Hint, FontSize = 10, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap });
		}

		StepField textField = null;
		if (wantsText)
		{
			if (hasTextSlot)
			{
				PathKind kind = TextPathKind(st);
				textField = TextField("文本参数", oldText, "目录 / 名称 / 文件路径 / 组合条件");
				Entry textEntry = new Entry { Text = oldText ?? "", FontSize = 14 };
				textField.Entry = textEntry;
				if (kind == PathKind.None)
				{
					// 组合条件、默认名称这类长文本：没有「选一个目录/文件」的语义，不给 📁
					root.Children.Add(F("文本参数", textEntry));
					root.Children.Add(new Label { Text = "目录 / 名称 / 文件路径 / 组合条件", FontSize = 10, TextColor = SubColor });
				}
				else
				{
					// 路径类：文本框右侧一个 📁，点开走 App 内置的 XY 目录选择器，选完只回填，不落盘
					Label hint = new Label
					{
						Text = PathHintText(textEntry.Text, kind),
						FontSize = 10,
						TextColor = SubColor,
						LineBreakMode = LineBreakMode.WordWrap
					};
					Grid pathRow = new Grid { ColumnSpacing = 6 };
					pathRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
					pathRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
					pathRow.Add(F(kind == PathKind.Dir ? "目录（点 📁 选）" : "文件（点 📁 选，.txt / .xyk）", textEntry), 0, 0);
					Button browse = new Button
					{
						Text = "📁",
						FontSize = 20,
						WidthRequest = 48,
						HeightRequest = 42,
						Padding = new Thickness(0),
						CornerRadius = 8,
						VerticalOptions = LayoutOptions.End,
						BackgroundColor = Color.FromArgb("#EEF2F6"),
						TextColor = TitleColor
					};
					pathRow.Add(browse, 1, 0);
					root.Children.Add(pathRow);
					root.Children.Add(hint);
					browse.Clicked += async delegate
					{
						try
						{
							string picked = await PlanPathPickerPage.PickAsync(this, kind == PathKind.Dir, textEntry.Text);
							if (string.IsNullOrEmpty(picked)) return;   // 取消：输入框原样不动
							// 存「相对 XY」的写法（XY/公式库/xxx）：换手机/换安装目录都不用改，也不带盘符
							textEntry.Text = XyDirs.ToXyRelative(picked);
							hint.Text = PathHintText(textEntry.Text, kind);
						}
						catch (Exception ex)
						{
							await DisplayAlert("选择失败", ex.Message, "好");
						}
					};
					textEntry.TextChanged += delegate { hint.Text = PathHintText(textEntry.Text, kind); };
				}
			}
			else
			{
				root.Children.Add(new Label
				{
					Text = "这一步在原方案里没有文本参数槽，这里改不了文本参数。",
					FontSize = 10,
					TextColor = WarnColor,
					LineBreakMode = LineBreakMode.WordWrap
				});
			}
		}

		Picker tiqu = new Picker { Title = "结果提取", FontSize = 14 };
		string[] makes = (_makeNames != null && _makeNames.Length > 0)
			? _makeNames
			: new[] { "不提取", "结果综合", "取最低位", "取最高位", "取次数", "直送数据中心" };
		foreach (string m in makes) tiqu.Items.Add(m);
		tiqu.SelectedIndex = Math.Max(0, Math.Min(makes.Length - 1, rm));
		root.Children.Add(F("结果提取", tiqu));

		Picker submit = new Picker { Title = "上交方式", FontSize = 14 };
		submit.Items.Add("上交父步骤");
		for (int k = 1; k <= 11; k++) submit.Items.Add("添加暂存器" + k);
		submit.SelectedIndex = Math.Max(0, Math.Min(11, save));
		root.Children.Add(F("上交方式", submit));

		Button saveBtn = new Button
		{
			Text = "保存到方案",
			FontSize = 13,
			CornerRadius = 18,
			HeightRequest = 42,
			BackgroundColor = Color.FromArgb("#2F6BFF"),
			TextColor = Colors.White
		};
		Button cancelBtn = new Button
		{
			Text = "取消",
			FontSize = 13,
			CornerRadius = 18,
			HeightRequest = 42,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		HorizontalStackLayout btns = new HorizontalStackLayout { Spacing = 8, Margin = new Thickness(0, 6, 0, 0) };
		btns.Children.Add(saveBtn);
		btns.Children.Add(cancelBtn);
		root.Children.Add(btns);
		page.Content = new ScrollView { Content = root };
		cancelBtn.Clicked += delegate { _ = Navigation.PopAsync(); };

		saveBtn.Clicked += delegate
		{
			// .bak 用磁盘上的原字节（内存 _current.Data 可能已经被设计页改过）
			byte[] oldData = null;
			try { oldData = File.ReadAllBytes(_currentPath); } catch { }
			foreach (StepField f in fields)
			{
				if (f.Kind == "int")
				{
					int v;
					if (!int.TryParse((f.Entry.Text ?? "").Trim(), out v))
					{
						_ = DisplayAlert("参数无效", f.Label + " 要填数字。", "好");
						return;
					}
					if (v < f.Min) v = f.Min;
					if (v > f.Max) v = f.Max;
					_current.SetParam(index, f.ParamIndex, v);
				}
				else if (f.Kind == "pick")
				{
					if (f.Picker.SelectedIndex < 0)
					{
						_ = DisplayAlert("参数无效", "请选择「" + f.Label + "」。", "好");
						return;
					}
					_current.SetParam(index, f.ParamIndex, f.Picker.SelectedIndex + f.Offset);
				}
			}
			if (textField != null && textField.Entry != null)
				FanParamEdit.SetText(_current, st, textField.Entry.Text ?? "");
			if (tiqu.SelectedIndex >= 0) _current.SetParam(index, 2, tiqu.SelectedIndex);
			if (submit.SelectedIndex >= 0) _current.SetParam(index, 3, submit.SelectedIndex);
			byte[] newData = _current.Save();
			// 写 .bak + 方案文件并重载：流程树文字立刻跟着变；成功只在底部闪一行灰字，不弹框
			WritePlanAndReload(oldData, newData, index, "已保存 第 " + (index + 1) + " 步");
			SwitchTab(1);                               // 回到「管理」页，直接看到流程树的新参数
			_ = Navigation.PopAsync();
		};

		await Navigation.PushAsync(page);
	}

	/// <summary>把这一步在 .fan 里的 1024 字节查询参数表列出来（下标 + 名称）。</summary>
	private void ShowCanshuTable(int index)
	{
		try
		{
			if (_current == null || string.IsNullOrEmpty(_currentPath)) return;
			Services.XyFanScheme scheme = Services.XyFanScheme.Load(_currentPath);
			if (scheme == null || scheme.Flat == null || index < 0 || index >= scheme.Flat.Count)
			{
				_ = DisplayAlert("没有参数表", "读不到方案结构。", "好");
				return;
			}
			Services.XyFanStep st = scheme.Flat[index];
			int pos = st.PosCanshu;
			if (pos <= 0 || scheme.Params == null || pos >= scheme.Params.Count)
			{
				_ = DisplayAlert("没有参数表",
					"第 " + (index + 1) + " 步 m_iPosCanshu=" + pos + "，方案里参数表共 "
					+ (scheme.Params == null ? 0 : scheme.Params.Count) + " 组。", "好");
				return;
			}
			byte[] buf = scheme.Params[pos];
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			sb.Append("第 ").Append(index + 1).Append(" 步 · m_iPosCanshu=").Append(pos).Append(" · 1024 字节\n\n");
			int n = 0;
			for (int i = 0; i < buf.Length; i++)
			{
				if (buf[i] == 0) continue;
				string name = i < Services.MxyEngine.Names.Length ? Services.MxyEngine.Names[i] : "参数#" + i;
				sb.Append(i.ToString("000")).Append("  =").Append(buf[i].ToString("000")).Append("  ").Append(name).Append('\n');
				n++;
			}
			if (n == 0) sb.Append("（全 0，没有勾选任何参数）");
			_ = Navigation.PushAsync(new SelectCopyPage("查询参数表", sb.ToString()));
		}
		catch (Exception ex)
		{
			_ = DisplayAlert("读取失败", ex.Message, "好");
		}
	}

	private void ShowStepDetail(int index)
	{
		FanFile.Step st = _current.Steps[index];
		string msg = "步骤：" + (index + 1) + "\n"
			+ "类型：" + st.ClassName + "（" + st.Sub + "）\n"
			+ "动作：" + ActionText(index) + "（" + st.Act + "）\n"
			+ "数字参数1：" + st.WorkHelp1 + "\n"
			+ "数字参数2：" + st.WorkHelp2 + "\n"
			+ "结果提取：" + MakeName(st.ResultMake) + "\n"
			+ "上交方式：" + (st.ResultSaveTo > 0 ? "添加暂存器" + st.ResultSaveTo : "上交父步骤") + "\n"
			+ "数据空间：" + st.DataSpace;
		if (index >= 0 && index < _stepChecks.Count)
		{
			StepCheckResult cr = _stepChecks[index];
			if (cr.State == StepCheckState.Invalid)
				msg += "\n\n校验：✗ 无效（整个方案无效）\n  · " + string.Join("\n  · ", cr.Why.ToArray());
			else if (cr.State == StepCheckState.Unchecked)
				msg += "\n\n校验：? 有错（规则本地判不了，不当作有效）\n  · " + string.Join("\n  · ", cr.Gaps.ToArray());
			else
				msg += "\n\n校验：✅ 有效";
		}
		_ = DisplayAlert("详细设置", msg, "好");
	}

	private string MakeName(int v)
	{
		if (v >= 0 && _makeNames != null && v < _makeNames.Length) return _makeNames[v];
		return v.ToString();
	}

	/// <summary>
	/// 「修改同类步骤」——按逍遥 GUI 实测（截图证据）：
	///   · 没有确认框；
	///   · **只改右键点中的那一步**（名字叫「同类」，但并不批量）；
	///   · 改完立即存盘 + 立即刷新树；
	///   · 设计区（新步骤选择）的类型和这一步不同 → 结果区打印「步骤类型不同,不能修改」，树不变、不存盘。
	/// 设计区里的 类型/步骤/数字参数1、2/结果提取/上交方式/文本参数 就是「新设置」，落到这一步上。
	/// </summary>
	private void ApplyToSameKind(int index)
	{
		try { System.Diagnostics.Debug.WriteLine("[STEPMENU] 修改同类步骤 index=" + index + " sel=" + _sel + " designStep=" + _designStep); } catch { }
		if (_current == null || string.IsNullOrEmpty(_currentPath))
		{
			Toast("先加载一个方案再修改");
			return;
		}
		if (index < 0 || index >= _current.Steps.Count)
		{
			Toast("这一步无效（index=" + index + "），请重新长按选一次");
			return;
		}
		FanFile.Step target = _current.Steps[index];

		// 设计区当前选中的「步骤类型」（大类型 = 窗口号）
		int designWindow = -1;
		if (_dType.SelectedIndex >= 0 && _dType.SelectedIndex < _dType.Items.Count)
		{
			int win;
			if (int.TryParse((_dType.Items[_dType.SelectedIndex] ?? "").Split(' ')[0], out win)) designWindow = win;
		}
		if (designWindow != target.Sub)
		{
			// 逍遥：结果框打印「步骤类型不同,不能修改」，树不变、不存盘
			SetPlanStatus("步骤类型不同,不能修改");
			Toast("步骤类型不同,不能修改（设计区=" + designWindow + "，这一步=" + target.Sub + "）");
			return;
		}

		try
		{
			byte[] oldData = null;
			try { oldData = File.ReadAllBytes(_currentPath); } catch { }
			_designBinding = false;        // 防止守卫残留把写入挡掉
			// 用户要求：真的批量——把所有「同窗口 + 同动作」的步骤一起改（不只是点中的这一步）
			List<int> targets = new List<int> { index };
			for (int i = 0; i < _current.Steps.Count; i++)
			{
				if (i == index) continue;
				FanFile.Step s = _current.Steps[i];
				if (s == null) continue;
				if (s.Sub == target.Sub && s.Act == target.Act) targets.Add(i);
			}
			int changed = 0;
			foreach (int t in targets)
			{
				try { ApplyDesignTo(t); changed++; } catch { }
			}
			_designStep = index;           // 设计区现在对应这一步
			byte[] newData = _current.Save();
			if (oldData != null && !FanFile.Differs(oldData, newData))
			{
				Toast("同类 " + targets.Count + " 步都没有需要修改的值");
				return;
			}
			InvalidatePlanCache();
			// 一次落盘 + 重载树；静默 toast，不弹确认框
			string msg = targets.Count > 1
				? "已修改 " + targets.Count + " 个同类步骤（窗口" + target.Sub + " 动作" + target.Act + "）"
				: "已修改第 " + (index + 1) + " 步";
			WritePlanAndReload(oldData, newData, index, msg);
		}
		catch (Exception ex)
		{
			// 绝不静默：失败必须有可见反馈
			Toast("修改失败：" + ex.Message);
			try { SetPlanStatus("修改失败：" + ex.Message); } catch { }
		}
	}

	private void PasteAfter(int index)
	{
		if (_copiedStep == null)
		{
			_ = DisplayAlert("还没有复制", "先在某一步上选「复制步骤」。", "好");
			return;
		}
		if (_current == null || string.IsNullOrEmpty(_currentPath)) return;
		byte[] data = _current.Save();
		byte[] result;
		int newIndex;
		string err;
		if (!FanTreeEdit.InsertAfter(data, index, _copiedStep, out result, out newIndex, out err))
		{
			_ = DisplayAlert("粘贴失败", err, "好");
			return;
		}
		WritePlanAndReload(data, result, newIndex, "已粘贴到第 " + (newIndex + 1) + " 步");
	}

	private void DeleteStep(int index)
	{
		if (_current == null || string.IsNullOrEmpty(_currentPath)) return;
		byte[] data = _current.Save();
		byte[] result;
		string err;
		if (!FanTreeEdit.Delete(data, index, out result, out err))
		{
			_ = DisplayAlert("删除失败", err, "好");
			return;
		}
		WritePlanAndReload(data, result, -1, "已删除第 " + (index + 1) + " 步");
	}

	/// <summary>
	/// 把改后的字节写回 .fan（原字节留一份 .bak），再重读方案、重建流程树。
	/// okMsg 非空时只在页面底部闪一行灰字，**不弹框**；写盘失败才 DisplayAlert。
	/// </summary>
	private void WritePlanAndReload(byte[] oldData, byte[] newData, int selectIndex, string okMsg = null)
	{
		if (_current == null || string.IsNullOrEmpty(_currentPath)) return;
		try
		{
			// oldData 为空说明调用方没拿到磁盘原字节，这时不写 .bak，免得把唯一一份原样冲掉
			// 用户要求：不生成 .bak 备份，直接写回方案文件
			FanGuard.Write(_currentPath, newData, "设计页保存");
		}
		catch (Exception ex)
		{
			_ = DisplayAlert("写入失败", ex.Message, "好");
			return;
		}
		// 写盘后缓存必须失效：同一秒内 mtime 可能不变，否则重载会拿到旧树
		InvalidatePlanCache();
		// 列表里这一行的大小/时间也可能变了（目录 mtime 在部分文件系统上不随文件内容变）
		try { DirIndex.ClearDir(System.IO.Path.GetDirectoryName(_currentPath)); } catch { }
		LoadPlan(_currentPath);
		if (selectIndex >= 0 && selectIndex < _current.Steps.Count) SelectStep(selectIndex);
		if (!string.IsNullOrEmpty(okMsg)) Toast(okMsg);
	}

	/// <summary>
	/// XyFanStep → XyStepTree.StepView：源码 GetText(314) 先按 m_iPosCanshu / m_iPosPathfile /
	/// m_iPosXySetValue 把参数取出来，再交给 GetTiaojianText 拼文本。
	/// </summary>
	private static XyStepTree.StepView StepViewOf(XyFanScheme sc, XyFanStep fs)
	{
		XyStepTree.StepView v = new XyStepTree.StepView();
		v.Window = fs.Window;
		v.WorkType = fs.WorkType;
		v.WorkHelp1 = fs.WorkHelp1;
		v.WorkHelp2 = fs.WorkHelp2;
		v.ResultMake = fs.ResultMake;
		v.ResultSaveTo = fs.ResultSaveTo;
		v.HasXiangxi = fs.HasXiangxi;
		v.ValidStep = fs.ValidStep;
		v.TextParam = PlanStepCheck.StepTextOf(sc, fs);
		v.PickCount = PlanStepCheck.CountPickedParams(sc, fs);
		v.QuZhuiduo = fs.QuZhuiduo != 0;
		v.QuZhuishao = fs.QuZhuishao != 0;
		v.QuZhongjian = fs.QuZhongjian != 0;
		v.SheZhuiduo = fs.SheZhuiduo != 0;
		v.SheZhuishao = fs.SheZhuishao != 0;
		v.SheZhongjian = fs.SheZhongjian != 0;
		v.QuZhuiduoN = fs.QuZhuiduoWeishu;
		v.QuZhuishaoN = fs.QuZhuishaoWeishu;
		v.QuZhongjianS = fs.QuZhongjianStart;
		v.QuZhongjianE = fs.QuZhongjianEnd;
		v.SheZhuiduoN = fs.SheZhuiduoWeishu;
		v.SheZhuishaoN = fs.SheZhuishaoWeishu;
		v.SheZhongjianS = fs.SheZhongjianStart;
		v.SheZhongjianE = fs.SheZhongjianEnd;
		return v;
	}

	private bool _flowHasInvalid;

	// ======================================================================
	// 步骤动作名里的 C 风格模板占位符（%d / %s）
	//
	// FanNames.Actions 是从桌面版资源里抄来的模板串，例如
	//   「.数字循环 从%d开始到%d结束共%d次」「.设置第N级对错期数 第%d级设为%d期」
	//   「.分组提取(%s)」「.默认方案结果的同位 %d期%s」
	// 原来流程行/信息页直接拼 ActionName，界面上就露出 %d / %s。这里按步骤实际参数填好：
	//   %d 依次取 m_nWorkHelp1(+20)、m_nWorkHelp2(+24)；
	//      数字循环（窗口0/动作1）的第三个 %d 是「共几次」= |h2-h1|+1 ——
	//      跟 XyFanStepExec 里 for(n=a;n<=b;n++) / for(n=a;n>=b;n--) 的循环次数一致（闭区间，可正可反）。
	//   %s 按各动作在 XyFanStepExec 里的实际用法取：
	//      同位循环 / 默认方案结果的同位 → TongweiModeName(h2-1)（源码 mode = m_nWorkHelp2-1）；
	//      各种「(%s)」条件（公式挑选/分组提取/数据中心组合处理）、幸运同位、文件分公式 → m_iPosPathfile 文本参数；
	//      设置写测试暂存器 %s允许 → h1!=0 显示「允许」、h1==0 显示「不允许」；
	//      暂存器替换/添加文本框 暂存器%d -> %s → 「文本框N」（N=m_nWorkHelp2）；
	//      数据中心显示到文本框 %s → 「文本框N」（N=m_nWorkHelp1）；
	//      默认文件级别挑选 %s用库 → 「通用库(.txt)」/「专用库(.xyk)」，照 DefaultFile(zhuanyong) 的取法。
	//   数值取不到填「?」；文本取不到就整段省略（再收掉空的 ()、空逗号、重复空格）。
	//   认不出的 % 序列（如「.设置结果带%号」里的 %号）原样保留 —— 不走 string.Format，免得抛异常。
	// ======================================================================

	/// <summary>把步骤动作模板填成实际参数再显示；结果里不会再出现 %d / %s。</summary>
	private static string StepActionText(XyFanScheme sc, XyFanStep fs, FanFile.Step st)
	{
		int win = fs != null ? fs.Window : (st != null ? st.Sub : -1);
		int act = fs != null ? fs.WorkType : (st != null ? st.Act : -1);
		string tpl = fs != null ? fs.ActionName : (st != null ? st.ActionName : "");
		// XyFanStep.ActionName 带前导「.」（FanFile.Step 的已 TrimStart），这里统一去掉，
		// 免得拼成「目录循环类..数字循环」
		tpl = (tpl ?? "").TrimStart('.');
		if (string.IsNullOrEmpty(tpl) || tpl.IndexOf('%') < 0) return tpl.Trim();
		int h1 = fs != null ? fs.WorkHelp1 : (st != null ? st.WorkHelp1 : 0);
		int h2 = fs != null ? fs.WorkHelp2 : (st != null ? st.WorkHelp2 : 0);
		string text = sc != null && fs != null ? PlanStepCheck.StepTextOf(sc, fs) : "";

		List<int> nums = new List<int>(3);
		nums.Add(h1);
		nums.Add(h2);
		if (win == 0 && act == 1) nums.Add(Math.Abs(h2 - h1) + 1);   // 数字循环的「共%d次」

		List<string> strs = new List<string>(2);
		switch (win * 1000 + act)
		{
			case 5:      // .同位循环 %d期%s
			case 9004:   // 默认方案结果的同位 %d期%s
				strs.Add(TongweiName(h2));
				break;
			case 9001:   // 设置写测试暂存器 %s允许（XyFanStepExec: AllowWriteTemp11 = WorkHelp1 != 0）
				strs.Add(h1 != 0 ? "" : "不");
				break;
			case 9007:   // 暂存器替换文本框 暂存器%d -> %s
			case 9008:   // 暂存器添加文本框 暂存器%d -> %s
				strs.Add(h2 > 0 ? "文本框" + h2 : "");
				break;
			case 9012:   // 数据中心显示到文本框 %s
				strs.Add(h1 > 0 ? "文本框" + h1 : "");
				break;
			case 1046:   // 默认文件级别挑选 %s用库（DefaultFile(false) → .txt 通用库）
				strs.Add("通");
				break;
			case 1047:   // 默认文件球模级别挑选（DefaultFile(true) → .xyk 专用库）
			case 1048:   // 默认文件区域级别挑选
				strs.Add("专");
				break;
			default:
				if (!string.IsNullOrEmpty(text)) strs.Add(text);
				break;
		}

		StringBuilder o = new StringBuilder(tpl.Length + 24);
		int ni = 0, si = 0;
		for (int i = 0; i < tpl.Length; i++)
		{
			char c = tpl[i];
			if (c != '%' || i + 1 >= tpl.Length)
			{
				o.Append(c);
				continue;
			}
			int j = i + 1;
			int width = 0;
			while (j < tpl.Length && tpl[j] >= '0' && tpl[j] <= '9')
			{
				width = width * 10 + (tpl[j] - '0');
				j++;
			}
			if (j >= tpl.Length)
			{
				o.Append(c);
				continue;
			}
			char conv = tpl[j];
			if (conv == 'd' || conv == 'i' || conv == 'u')
			{
				string v = ni < nums.Count ? nums[ni].ToString() : "?";
				ni++;
				while (v.Length < width) v = "0" + v;   // %04d 这类补零
				o.Append(v);
				i = j;
			}
			else if (conv == 's')
			{
				if (si < strs.Count) o.Append(strs[si] ?? "");
				si++;
				i = j;
			}
			else
			{
				o.Append(c);   // 「设置结果带%号」的 %号：不是占位符
			}
		}
		string result = o.ToString();
		result = result.Replace("()", "").Replace("（）", "")
			.Replace(",)", ")").Replace("，)", ")")
			.Replace("(,", "(").Replace("(，", "(");
		while (result.IndexOf("  ") >= 0) result = result.Replace("  ", " ");
		return result.Trim();
	}

	/// <summary>同位模式名：源码 mode = m_nWorkHelp2 - 1（1..6）。</summary>
	private static string TongweiName(int h2)
	{
		int mode = h2 - 1;
		if (mode < 0 || mode > 5) return "?";
		return XyFanStepExec.TongweiModeName(mode);
	}

	/// <summary>动作选择列表里的模板预览：%d/%s 换成 #/…，别让模板占位符原样露出来。</summary>
	private static string TmplPreview(string tpl)
	{
		if (string.IsNullOrEmpty(tpl) || tpl.IndexOf('%') < 0) return tpl ?? "";
		StringBuilder o = new StringBuilder(tpl.Length);
		for (int i = 0; i < tpl.Length; i++)
		{
			if (tpl[i] == '%' && i + 1 < tpl.Length)
			{
				int j = i + 1;
				while (j < tpl.Length && tpl[j] >= '0' && tpl[j] <= '9') j++;
				if (j < tpl.Length && (tpl[j] == 'd' || tpl[j] == 'i' || tpl[j] == 'u')) { o.Append('#'); i = j; continue; }
				if (j < tpl.Length && tpl[j] == 's') { o.Append('…'); i = j; continue; }
			}
			o.Append(tpl[i]);
		}
		return o.ToString();
	}

	/// <summary>按步骤序号取已格式化好的动作名（信息页、弹窗、复制提示共用）。</summary>
	private string ActionText(int index)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count) return "";
		XyFanStep fs = (_tree != null && index < _tree.Flat.Count) ? _tree.Flat[index] : null;
		return StepActionText(_tree, fs, _current.Steps[index]);
	}
	// 逐步校验的实现在 Services/PlanStepCheck.cs：照 BaseData.cpp 39366~40126 的
	// JudgeValidBuzou* 逐条移植（原来是本页的私有方法，为了让桌面版/回归台也能直接跑，
	// 原样搬成静态类，判定逻辑不在这里）。
	private StepCheckResult CheckStep(XyFanScheme sc, XyFanStep st) { return PlanStepCheck.CheckStep(sc, st); }

	private async void LoadPlan(string path)
	{
		try { if (_pageScroll != null) _savedScrollY = _pageScroll.ScrollY; } catch { }
		long __lpT0 = QFApp.Services.UiPerf.Begin();
		try { XyProgress.RequestCancel(); } catch { }
		System.Diagnostics.Stopwatch perfAll = System.Diagnostics.Stopwatch.StartNew();
		HideStepMenuPopup();
		try
		{
			byte[] data = File.ReadAllBytes(path);
			// 解析缓存：同一文件（路径+大小+mtime 不变）重复打开直接用上次的解析结果
			System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
			FileInfo fi = new FileInfo(path);
			bool cached = _cacheFan != null && string.Equals(_cachePath, path, StringComparison.Ordinal)
				&& _cacheLen == data.Length && _cacheTime == fi.LastWriteTimeUtc;
			if (cached)
			{
				_current = _cacheFan;
				_tree = _cacheScheme;
			}
			else
			{
				_current = FanFile.Load(data);
				_tree = XyFanScheme.LoadBytes(data);
				_cachePath = path;
				_cacheLen = data.Length;
				_cacheTime = fi.LastWriteTimeUtc;
				_cacheFan = _current;
				_cacheScheme = _tree;
			}
			_currentPath = path;
			// 「最近打开 / 常用」：记到 XY\最近方案.txt。方案列表首屏先摆这 20 个，页面立刻有内容。
			// 用户要求：不再记录「最近打开」方案
			// 属性库：方案目录（或上一级）自带 XY\自定属性.sh5 的就用它（和逍遥读方案那套一致）；
			// 没有才回落到 XY 根目录 / 内置属性表。必须在逐步校验之前切，否则 ✗ 判得和计算不一致。
			try { XyInstalledAttr.UseForPlan(path); } catch { }
			// 方案值优先：切到「这份方案自己的一档」（见本文件顶部「方案值 vs UI 记忆」）
			try { ApplyPlanUi(path); } catch { }
			PerfLog("parse(FanFile+XyFanScheme)" + (cached ? "(缓存命中)" : ""), sw.ElapsedMilliseconds);

			// 步骤树：照 FanganXy.cpp:1072 ShowTermTreeText / :203 ShowTermItem / :352 ShowSubTermItem 重建：
			//   根项「■方案名称: 文件名」是标题，根步骤 m_root 挂在它下面，
			//   再按「左孩子 = 子步骤、右兄弟 = 同级」深度优先展开（顺序=源码 InsertItem 的顺序）。
			List<FanFile.Step> steps = _current.Steps;
			XyFanScheme tree = _tree;

			// 1) 树结点等逐步骤校验完再建（源码 JudgeCanshuValid 会把 m_bValidStep 重算成 0/2，
			//    显示用的 Ｘ/？ 标记跟着重算结果走，而不是 .fan 里存的旧值）

			_flow.HorizontalOptions = LayoutOptions.Fill;
			_flow.VerticalOptions = LayoutOptions.Start;
			_flow.HorizontalTextAlignment = TextAlignment.Start;

			_flowHasInvalid = false;
			// 流程树：整块重画（点行号 → 设计页改这一步）
			_flowList.Children.Clear();
			_treeLineNodes.Clear();
			_treeSelectedLine = -1;
			_sel = -1;
			_designStep = -1;   // 换方案后设计区不再对应旧方案的任何一步

			// 先逐步骤校验一遍（照源码 JudgeValidBuzou*）：流程表、信息页、详细设置共用这份结果。
			// 无效 = ✗ 红字；有规则没实现/无法判定 = ? 棕字「未校验」，绝不静默当有效。
			_stepChecks = new List<StepCheckResult>(steps.Count);
			int badSteps = 0, gapSteps = 0;
			for (int i = 0; i < steps.Count; i++)
			{
				XyFanStep fs = (tree != null && i < tree.Flat.Count) ? tree.Flat[i] : null;
				StepCheckResult cr;
				try
				{
					cr = CheckStep(tree, fs);
				}
				catch (Exception cex)
				{
					cr = new StepCheckResult();
					cr.Gap("校验异常：" + cex.Message);
					cr.Finish();
				}
				_stepChecks.Add(cr);
				if (cr.State == StepCheckState.Invalid) badSteps++;
				else if (cr.State == StepCheckState.Unchecked) gapSteps++;
			}
			_flowHasInvalid = badSteps > 0;
			PerfLog("PlanStepCheck x" + steps.Count, sw.ElapsedMilliseconds);
			sw.Restart();

			// 2) 建树结点（先序 = Flat 顺序），项文本按 BaseData.cpp:38096 GetTiaojianText 拼。
			//    Ｘ/？ 跟着重算后的有效性走（源码 JudgeCanshuValid 会把 m_bValidStep 改成 0/2，
			//    .fan 里存的那份会被覆盖）。
			XyStepTree.Node rootNode = null;
			if (tree != null && tree.Root != null)
			{
				Dictionary<int, StepCheckState> stateOf = new Dictionary<int, StepCheckState>();
				for (int i = 0; i < _stepChecks.Count; i++) stateOf[i] = _stepChecks[i].State;
				System.Func<XyFanStep, XyStepTree.Node> make = null;
				make = delegate(XyFanStep fs)
				{
					if (fs == null) return null;
					XyStepTree.StepView v = StepViewOf(tree, fs);
					StepCheckState state;
					if (stateOf.TryGetValue(fs.Index, out state))
						v.ValidStep = state == StepCheckState.Invalid ? 0 : (state == StepCheckState.Unchecked ? 1 : 2);
					XyStepTree.Node n = new XyStepTree.Node();
					n.Index = fs.Index;
					n.Text = XyStepTree.Text(v);
					n.LChild = make(fs.LChild);
					n.RChild = make(fs.RChild);
					return n;
				};
				rootNode = make(tree.Root);
			}
			List<XyStepTree.Node> nodeRows = XyStepTree.Flatten(rootNode);

			// 3) 整块文本：设计页和运算页都调 BuildTreeLines（同一份文本，逐字符一致）。
			//    行 0 = 根行「[-]-■方案名称: …」，之后每行一个步骤（XyStepTree.Line）。
			List<Color> treeColors = null;
			List<XyStepTree.Node> tbNodes = null;
			// 最稳路径（iOS 回归后）：同步 BuildTreeLines，不走缓存、不后台；失败直接红字显示原因。
			List<string> treeLines = null;
			List<Color> treeColors2 = null;
			List<XyStepTree.Node> tbNodes2 = null;
			try
			{
				if (_flow != null) _flow.Text = "正在解析方案…（" + nodeRows.Count + " 步）";
				treeLines = BuildTreeLines(nodeRows, path, badSteps, out treeColors2, out tbNodes2);
			}
			catch (Exception ex)
			{
				try { QFApp.Services.UiPerf.Crash("方案页·建树", ex); } catch { }
				try { if (_flow != null) _flow.Text = "解析失败：" + ex.GetType().Name + "：" + ex.Message; } catch { }
			}
			if (treeLines == null || treeLines.Count == 0)
			{
				// 兜底：直接按 Steps 拼（保证一定能看到步骤）
				treeLines = new List<string>();
				treeColors2 = new List<Color>();
				tbNodes2 = new List<XyStepTree.Node>();
				treeLines.Add("■方案名称: " + System.IO.Path.GetFileNameWithoutExtension(path));
				treeColors2.Add(Color.FromArgb("#1F2A36"));
				tbNodes2.Add(new XyStepTree.Node());
				int __n = 0;
				foreach (FanFile.Step st in (steps ?? new List<FanFile.Step>()))
				{
					__n++;
					if (st == null) continue;
					string line = "  " + __n + " 窗口" + st.Sub + " 动作" + st.Act;
					treeLines.Add(line);
					treeColors2.Add(Color.FromArgb("#1F2A36"));
					XyStepTree.Node dd = new XyStepTree.Node();
					dd.Index = __n - 1;
					dd.Text = line;
					tbNodes2.Add(dd);
				}
				try
				{
					QFApp.Services.UiPerf.Crash("方案页·步骤树为空(已用兜底)", new Exception("path=" + path + " steps=" + (steps == null ? -1 : steps.Count) + " nodes=" + (nodeRows == null ? -1 : nodeRows.Count)));
				}
				catch { }
			}
			treeColors = treeColors2;
			tbNodes = tbNodes2;
			sw.Restart();
			_treeAllLines = treeLines;
			_treeAllColors = treeColors;
			_treeAllNodes = tbNodes;
			_treeShowCount = TreePageSize;
			StringBuilder block = new StringBuilder();
			for (int i = 0; i < treeLines.Count; i++)
			{
				if (i > 0) block.Append('\n');
				block.Append(treeLines[i]);
			}
			_flow.Text = block.ToString();   // 纯文本版（复制提示/排错用）
			// 注意行小字（放在树块下面）
			_treeNote = null;
			if (badSteps > 0 || gapSteps > 0)
			{
				string noteText = "";
				if (badSteps > 0) noteText += badSteps + " 个步骤无效";
				if (badSteps > 0 && gapSteps > 0) noteText += "、";
				if (gapSteps > 0) noteText += gapSteps + " 个步骤有错（规则本地判不了）";
				_treeNote = new Label
				{
					Text = "（" + noteText + "，原因见「信息」页）",
					FontSize = 11,
					TextColor = SubColor,
					Margin = new Thickness(2, 0, 2, 4)
				};
			}
			RenderDesignTree();
			UpdateOpTree(ShownLines(), ShownNodes());
			// 列表只切选中态（不重建：点一下 186KB 方案时重建列表会读盘+重排所有行）
			try
			{
				if (Dispatcher != null) Dispatcher.DispatchSafe("PlanPage", delegate { RefreshListSelection(); });
			}
			catch
			{
			}
			PerfLog("树块渲染 x" + Math.Min(_treeShowCount, treeLines.Count) + "行", sw.ElapsedMilliseconds);
			PerfLog("LoadPlan 合计", perfAll.ElapsedMilliseconds);
			try { if (_pageScroll != null && _savedScrollY > 0) _ = _pageScroll.ScrollToAsync(0, _savedScrollY, false); } catch { }
		}
		catch (Exception ex)
		{
			// 读不出来（不是 .fan、头/区段越界、步骤树坏）就把当前方案清掉，别让后面的「计算」拿旧方案凑数。
			_current = null;
			_tree = null;
			_currentPath = path;
			_stepChecks = new List<StepCheckResult>();
			_flowHasInvalid = false;
			_flowList.Children.Clear();
			_treeLineNodes.Clear();
			_treeSelectedLine = -1;
			_flow.Text = "读取失败：" + ex.Message;
			try { QFApp.Services.UiPerf.Crash("方案页·打开方案", ex); } catch { }
			// 方案没读出来：不再按「上一份方案」的记忆档写东西
			try { _planUi.Off(); _planPath = null; } catch { }
			try { _ = DisplayAlert("读取失败", ex.Message, "好"); } catch { }
		}
		QFApp.Services.UiPerf.End("窗口7 方案页(LoadPlan)", __lpT0);
	}

	private async System.Threading.Tasks.Task RunAsync(string func, string termsText)
	{
		BeginBgTask();
		if (!QFApp.Services.RunGuard.TryEnter("窗口7 方案运算"))
		{
			try { SetPlanStatus("已拦截：不是用户点击触发的计算（见 XY\\自动运算拦截.txt）。"); } catch { }
			return;
		}
		if (_running) return;
		_running = true;
		_cts = new System.Threading.CancellationTokenSource();
		if (_execBtn != null) _execBtn.Text = "停止";
		UpdateRunButton();
		_busy.IsVisible = true;
		_busy.IsRunning = true;
		_progress.IsVisible = true;
		_progress.Progress = 0.05;
		if (_emptyHint != null) _emptyHint.IsVisible = false;
		SetPlanStatus("运行中… 已用 0.0 秒｜预计剩余 --（可点「停止」）");
		StartRunClock(func);
		ShowRunModal(func);   // 居中「方案运算中」弹窗（暂停/后台运行/中断）
		BeginProgress();

		Stopwatch sw = Stopwatch.StartNew();
		string outp = "";
		string baseLine = "";
		bool planRejected = false;
		string planWhy = "";
		string planWarn = "";
		try
		{
			if (DrawStore.Rows.Count == 0 || DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
			_progress.Progress = 0.2;
			await System.Threading.Tasks.Task.Yield();

			int terms;
			if (!int.TryParse((termsText ?? "").Trim(), out terms) || terms < 1) terms = 1;
			if (terms > 100) terms = 100;   // 历史/连算期数统一上限 100 期

			int total = DrawStore.Rows.Count;
			// 基准期 = 期次选中项（默认最新开出一期）；只影响基准，连算期数照旧
			int baseRow = SelectedOpBaseRow(total);
			if (baseRow < 0) baseRow = Math.Max(0, total - 1);
			baseLine = BaseLineOf(DrawStore.Rows, baseRow);
			List<XyVerify.Row> rows = new List<XyVerify.Row>(total);
			foreach (Draw d in DrawStore.Rows)
			{
				int y;
				int.TryParse(d.Date.Substring(0, 4), out y);
				int mo, dy;
				int.TryParse(d.Date.Length >= 7 ? d.Date.Substring(5, 2) : "", out mo);
				int.TryParse(d.Date.Length >= 10 ? d.Date.Substring(8, 2) : "", out dy);
				rows.Add(new XyVerify.Row
				{
					Year = y,
					Month = mo > 0 ? mo : 1,
					Day = dy > 0 ? dy : 1,
					Period = d.Period,
					Balls = d.Balls
				});
			}
			_progress.Progress = 0.4;

			XyFuncContext ctx = new XyFuncContext
			{
				Input = _currentPath ?? "",
				Rows = rows,
				EndIndex = Math.Max(0, baseRow),
				Terms = terms,
				Dir = _opDir.SelectedIndex <= 0 ? 6 : _opDir.SelectedIndex - 1,
				ParamAText = System.IO.Path.GetFileNameWithoutExtension(_currentPath ?? ""),
				// 方案运算的属性类只看方案里的「设置公式属性」/窗口设置（XyFanganOps.ComputeInner +
				// XyFanStepExec.ClassOf）。这里显式 -1：不拿界面下拉/记忆（ui.window1.class）当默认值；
				// 界面值只在单窗口「公式查询」页用（WorkbenchPage.BuildContext）。
				ClassIdx = -1,
			};

			System.Threading.CancellationToken token = _cts.Token;
			// 方案运算不设超时（timeoutMs = 0）：重方案（数字循环套幸运同位）单期就要十几分钟，
			// 只靠「停止」按钮中断（StopRun → XyProgress.RequestCancel）。
			// 进度总数按「步骤数 × 连算期数」估（内核每个步骤 Bump 一次，见 XyFuncs_Window7.cs 561 行）
			int steps = _current != null ? Math.Max(1, _current.Steps.Count) : 1;

			// ---- 方案有效性预检：照逍遥 MakeFanganComputer(BaseData.cpp:40358) ----
			// 先跑 JudgeCanshuValid（逐步骤 PlanStepCheck.CheckStep），任一 Invalid 就只输出逍遥原文
			// 「方案检验无效,计算过程中止.」，一步都不算。桌面版 XyRunner.Run 是同一道闸（同一份逻辑）；
			// 手机端以前缺这一步，才会出现「逍遥判无效、我们照算并出结果」
			// （数字循环验证30组合 的 [3]=260 就是这么漏过去的）。
			if (_tree != null)
			{
				try
				{
					PlanStepCheck.PlanCheckResult pv = PlanStepCheck.CheckPlan(_tree);
					if (!pv.Ok) planWhy = pv.Detail;
					// 能算、但本机没装对应属性库 → 只提示（不中止），和电脑端同一条口径
					if (pv.Warns.Count > 0) planWarn = pv.WarnOneLine;
				}
				catch
				{
					// 校验器自己出错绝不能挡住正常开跑（和桌面版 CheckPlanOf 同一口径）
				}
			}
			if (planWhy.Length > 0)
			{
				planRejected = true;
				_progress.Progress = 1.0;
				// 第一行 = 逍遥原文（逐字一致）；后面列出第几步、哪条规则、值多少，方便对方案
				outp = PlanStepCheck.InvalidPlanText + "\r\n" + planWhy;
			}
			else
			{
				_calcCard.Start("方案运算", steps * terms);
				outp = await XyFuncRegistry.RunOffThreadAsync(func, ctx, 0);
				if (token.IsCancellationRequested) outp = "已停止。";
				_progress.Progress = 1.0;
			}
		}
		catch (OperationCanceledException)
		{
			outp = "已停止。";
		}
		catch (Exception ex)
		{
			outp = "执行出错：" + ex.Message;
		}
		finally
		{
			sw.Stop();
			EndProgress();
			if (XyProgress.CancelRequested)
			{
				_calcCard.MarkInterrupted();
				string head = _calcCard.StatusText;
				if (!outp.StartsWith("已中断"))
					outp = (string.IsNullOrEmpty(head) ? "已中断。" : head) + "\r\n" + outp;
			}
			else if (planRejected)
			{
				// 校验没过：没启动计算，进度卡不显示「计算完成」，直接报「检验未通过」
				_calcCard.Finish("检验未通过");
			}
			else
			{
				_calcCard.Finish("计算完成");
			}
			EndBgTask();
			_running = false;
			try { if (_resultScroll != null) _ = _resultScroll.ScrollToAsync(0, 0, true); } catch { }
			if (_execBtn != null) _execBtn.Text = "执行";
			UpdateRunButton();
			_busy.IsRunning = false;
			_busy.IsVisible = false;
			_progress.IsVisible = false;
			HideRunModal();
		}
		// 提示（不中止）：方案用的属性类超出「本机已装属性库」，按内置属性表计算 —— 结果区顶部一行小字
		if (planWarn.Length > 0 && !planRejected && !string.IsNullOrEmpty(outp) && !outp.StartsWith("已停止"))
		{
			outp = planWarn + "\n" + outp;
		}
		// 执行说明：方案里有无效步骤时照原版「整个方案无效」，结果开头先提醒，别让人把它当有效方案用。
		// 校验没过那条路已经把逍遥原文放在第一行了，不再往前面加这行，免得把原文挤走。
		if (_flowHasInvalid && !planRejected && !string.IsNullOrEmpty(outp) && !outp.StartsWith("已停止"))
		{
			outp = "[注意] 方案含无效步骤（见「管理」页 ✗），按原版规则整个方案无效，以下结果仅供参考。\n" + outp;
		}
		double usedSec = sw.Elapsed.TotalSeconds;
		StopRunClock(usedSec);
		StopRunClock(sw.Elapsed.TotalSeconds);
		string shown = "[" + func + " · " + sw.ElapsedMilliseconds + " 毫秒]\n" + (string.IsNullOrEmpty(baseLine) ? "" : baseLine + DrawStore.StaleSuffix() + "\n") + ResultFormat.Tidy(outp);
		SetPlanResult(shown);
		// 校验没过：除了结果区，再弹一次（逍遥原文 + 哪一步哪条），别让人以为「跑完了没结果」
		if (planRejected)
		{
			try { await DisplayAlertAsync("方案检验无效", PlanStepCheck.InvalidPlanText + "\r\n" + planWhy, "好"); }
			catch { }
		}
	}


	// ---------------------------------------------------------------- 更多功能（方案级，逍遥窗口7 功能下拉）
	/// <summary>
	/// 「更多功能」菜单项 —— 顺序照 Dth742.rc:2117-2135 的 IDC_XIAOYAO7_COMBO8（GBK 解出来 12 项，
	/// 第 0 项「计算方案」已经在「计算方案」下拉里，这里只列另外 11 项）。
	/// 分发关系见 XiaoYaoDlg.cpp:5446-5528 / g_FanganComputerFun 238-357。
	/// </summary>
	private static readonly string[] MoreFuncs =
	{
		"删除方案部分结果", "目录连算", "新目录连算", "连算结果", "目录方案同位",
		"目录方案提取", "合并方案结果", "目录自动", "幸运方案变化", "方案自动", "固定方案扩展"
	};

	/// <summary>页面底部弹出「更多功能」菜单（复用步骤菜单那套浮层，点空白处关闭）。</summary>
	private void ShowMoreMenu()
	{
		if (_menuLayer == null || _menuCard == null || _menuList == null) return;
		_menuList.Children.Clear();
		_menuList.Children.Add(new Label
		{
			Text = "更多功能",
			FontSize = 11,
			TextColor = SubColor,
			Padding = new Thickness(12, 6, 12, 4)
		});
		string[] fileActs = new string[] { "新建文件夹", "新建方案", "刷新列表", "手动刷新开奖记录" };
		foreach (string item in fileActs)
		{
			string captured = item;
			Grid row = new Grid { HeightRequest = 34, BackgroundColor = Colors.Transparent, Padding = new Thickness(12, 0, 12, 0) };
			row.Add(new Label
			{
				Text = captured,
				FontSize = 13,
				TextColor = TitleColor,
				VerticalOptions = LayoutOptions.Center,
				VerticalTextAlignment = TextAlignment.Center
			});
			TapGestureRecognizer tap = new TapGestureRecognizer();
			tap.Tapped += delegate
			{
				HideStepMenuPopup();
				if (captured == "新建文件夹") _ = NewFolderAsync();
				else if (captured == "新建方案") _ = AddFileAsync();
				else if (captured == "手动刷新开奖记录") _ = ManualRefreshDrawsAsync();
				else RefreshList();
			};
			row.GestureRecognizers.Add(tap);
			_menuList.Children.Add(row);
		}
		foreach (string item in MoreFuncs)
		{
			string captured = item;
			Grid row = new Grid { HeightRequest = 34, BackgroundColor = Colors.Transparent, Padding = new Thickness(12, 0, 12, 0) };
			row.Add(new Label
			{
				Text = item,
				FontSize = 13,
				TextColor = TitleColor,
				VerticalOptions = LayoutOptions.Center,
				VerticalTextAlignment = TextAlignment.Center
			});
			TapGestureRecognizer tap = new TapGestureRecognizer();
			tap.Tapped += delegate
			{
				HideStepMenuPopup();
				// 用户要求：目录连算不要自动开始，只把「计算方案」切到目录连算；由用户自己点「▶ 开始」
				if (captured == "目录连算")
				{
					SelectCalcMode("目录连算");
					return;
				}
				_ = RunMoreAsync(captured);
			};
			row.GestureRecognizers.Add(tap);
			_menuList.Children.Add(row);
		}
		double menuH = (MoreFuncs.Length + 4) * 34 + 46;
		double viewH = _menuLayer.Height > 0 ? _menuLayer.Height : (Height > 0 ? Height : 640);
		double viewW = _menuLayer.Width > 0 ? _menuLayer.Width : (Width > 0 ? Width : 420);
		double w = Math.Min(320, Math.Max(220, viewW - 32));
		double y = viewH - menuH - 16;
		if (y < 8) y = 8;
		AbsoluteLayout.SetLayoutBounds(_menuCard, new Rect(16, y, w, menuH));
		_menuLayer.IsVisible = true;
	}

	/// <summary>「更多功能」里每项的落点目录：当前加载的方案所在目录（在 方案组 下），否则 XY\方案组。</summary>
	private string OpPlanDir()
	{
		try
		{
			// 用户要求：列表里单击选中的文件夹（不进入）优先作为「目录连算」等功能的目录
			if (!string.IsNullOrEmpty(_selectedDirRel))
			{
				string sd = Path.Combine(XyDirs.PlanDir, _selectedDirRel);
				if (Directory.Exists(sd)) return sd;
			}
			string cur = _currentPath;
			if (!string.IsNullOrEmpty(cur))
			{
				string d = Path.GetDirectoryName(cur);
				if (!string.IsNullOrEmpty(d) && d.StartsWith(XyDirs.PlanDir, StringComparison.OrdinalIgnoreCase)) return d;
			}
			if (!string.IsNullOrEmpty(_rel))
			{
				string cd = CurDir;
				if (Directory.Exists(cd)) return cd;
			}
		}
		catch
		{
		}
		XyDirs.Ensure();
		return XyDirs.PlanDir;
	}

	/// <summary>连算期数（1..100，和「连算N期」输入框同口径）。</summary>
	private int OpTerms()
	{
		int t;
		if (!int.TryParse((_opTerms.Text ?? "").Trim(), out t) || t < 1) t = 1;
		if (t > 100) t = 100;
		return t;
	}

	/// <summary>按 DrawStore 建引擎用的开奖行 + 基准行（和 RunAsync 里那段同一套换算）。</summary>
	private void BuildOpRows(out List<XyVerify.Row> rows, out int baseRow)
	{
		List<Draw> src = DrawStore.Rows;
		rows = new List<XyVerify.Row>(src.Count);
		foreach (Draw d in src)
		{
			int y;
			int.TryParse(d.Date.Substring(0, 4), out y);
			int mo, dy;
			int.TryParse(d.Date.Length >= 7 ? d.Date.Substring(5, 2) : "", out mo);
			int.TryParse(d.Date.Length >= 10 ? d.Date.Substring(8, 2) : "", out dy);
			rows.Add(new XyVerify.Row
			{
				Year = y,
				Month = mo > 0 ? mo : 1,
				Day = dy > 0 ? dy : 1,
				Period = d.Period,
				Balls = d.Balls
			});
		}
		baseRow = SelectedOpBaseRow(src.Count);
		if (baseRow < 0) baseRow = Math.Max(0, src.Count - 1);
	}

	private void SetMoreStatus(string msg)
	{
		try
		{
			if (_moreStatus != null) { _moreStatus.Text = msg ?? ""; _moreStatus.IsVisible = !string.IsNullOrEmpty(msg); }
		}
		catch
		{
		}
	}

	/// <summary>把一次方案级功能的结果落到界面上：结果区 + 状态行 + 弹框（成功/失败都很明确）。</summary>
	private async System.Threading.Tasks.Task ShowOpResultAsync(string name, PlanOpResult r)
	{
		if (r == null) r = PlanOpResult.Fail(name, "没有返回结果");
		try
		{
			if (_emptyHint != null) _emptyHint.IsVisible = false;
			SetPlanResult(r.Text ?? "");
		}
		catch
		{
			SetPlanStatus(r.Text ?? "");
		}
		// 用户要求：取消操作结果弹窗；成功/失败只更新页面里的状态行和结果区
		SetMoreStatus(name + "：" + (r.Ok ? "成功" : "失败") + " · " + (r.Summary ?? ""));
		await System.Threading.Tasks.Task.CompletedTask;
	}

	/// <summary>「更多功能」分发：每项都保证有明确反馈（弹框 + 结果区 + 状态行）。</summary>
	private async System.Threading.Tasks.Task RunMoreAsync(string name)
	{
		if (_running)
		{
			SetMoreStatus(name + "：正在计算，先等当前计算结束或点「中断」");
			return;
		}
		SetMoreStatus(name + "：进行中…");
		// 上次「停止/中断」留下的内核取消标记、旧进度文字、旧状态先清干净，避免新一轮一开始就被判成已停止
		try { XyProgress.Restart(); } catch { }
		try { _runClock.Text = ""; } catch { }
		try { SetPlanStatus(""); } catch { }
		if (_busy != null)
		{
			_busy.IsVisible = true;
			_busy.IsRunning = true;
		}
		// 用户要求：开始/中断要同步 —— 目录连算等「更多功能」开始后，页头也变红「⏹ 中断」，结束恢复「▶ 开始」
		_running = true;
		UpdateRunButton();
		bool cardUsed = false;
		try
		{
			string planDir = OpPlanDir();
			int terms = OpTerms();
			List<XyVerify.Row> rows;
			int baseRow;
			BuildOpRows(out rows, out baseRow);
			int posTo = XyFal.OfBase(baseRow);          // 目标期位置（源码 m_anXy7Second[30]）
			int posFrom = posTo - terms + 1;            // 源码 nQiciMin = [30] - [31] + 1
			int dir = _opDir.SelectedIndex <= 0 ? 6 : _opDir.SelectedIndex - 1;
			int year = (rows.Count > 0 && posTo - 1 >= 0 && posTo - 1 < rows.Count) ? rows[posTo - 1].Year : DateTime.Now.Year;

			PlanOpResult r = null;
			switch (name)
			{
				// ---- a. 合并方案结果（BaseData.cpp:54077）：选一个来源目录，把里面的同名结果文件合进来
				case "合并方案结果":
				{
					string src = await PlanPathPickerPage.PickAsync(this, true, XyDirs.ToXyRelative(XyDirs.Root));
					if (string.IsNullOrEmpty(src))
					{
						SetMoreStatus(name + "：已取消（没选来源目录）");
						return;
					}
					string from = src;
					r = await System.Threading.Tasks.Task.Run(delegate
					{
						return PlanMoreFuncs.MergeResults(planDir, from, posFrom, posTo);
					});
					break;
				}

				// ---- b. 删除方案部分结果（BaseData.cpp:44355）
				case "删除方案部分结果":
				{
					int pt = posTo, tm = terms;
					List<XyVerify.Row> rr2 = rows;
					r = await System.Threading.Tasks.Task.Run(delegate
					{
						return PlanMoreFuncs.DeletePartialResults(pt, tm, rr2);
					});
					break;
				}

				// ---- c. 目录连算 / 新目录连算（BaseData.cpp:60931 / 61102）
				// 连算本身交给已注册功能「目录连算」（XyFuncs_Window7.cs:1595，Extract 方式取 ctx.ParamA），
				// 本页只负责：给目录、给期数、给提取方式，再把正文按源码口径落盘。
				case "目录连算":
				case "新目录连算":
				{
					if (name == "新目录连算")
					{
						// 源码 MuluFanganLianshuanNew(61102) 是**空实现**：清 72 号框、删 方案连算\目录连算.txt，
						// 只打印一行计数（nFaTotal/nFaTimes 恒 0），不连算、不写结果。用户要求全部按源码，这里照做。
						PlanMoreFuncs.ClearLianshuanText();
						StringBuilder nt = new StringBuilder();
						nt.Append("[新目录连算] 源码 MuluFanganLianshuanNew(BaseData.cpp:61102) 是空实现：\n");
						nt.Append("  ① 清空 72 号文本框；② 删掉 方案连算\\目录连算.txt；③ 只打印一行计数，不做计算、不写结果。\n\n");
						nt.Append("对[").Append(planDir).Append("]目录下的0个方案进行了0次计算.\r\n");
						r = new PlanOpResult
						{
							Ok = true,
							Title = name,
							Summary = "对[" + planDir + "]目录下的0个方案进行了0次计算.（源码空实现）",
							Text = nt.ToString(),
							Path = ""
						};
						break;
					}
					List<string> modes = new List<string>();
					// 用户要求：目录连算零弹窗，固定提取方式 = 取结果综合（1）
					int pa = 1;
					_moreTiquMode = pa;
					XyFuncContext ctx = new XyFuncContext
					{
						Input = planDir,
						Rows = rows,
						EndIndex = baseRow,
						Terms = terms,
						Dir = dir,
						ParamA = pa,
						ParamB = 0,
						ParamAText = System.IO.Path.GetFileNameWithoutExtension(planDir.TrimEnd(Path.DirectorySeparatorChar))
					};
					if (_calcCard != null)
					{
						_calcCard.Start(name, Math.Max(1, terms * Math.Max(1, ListFansCount(planDir))));
						cardUsed = true;
					}
					string outp = await XyFuncRegistry.RunOffThreadAsync("目录连算", ctx, 0);
					// 若被上一轮残留的「已停止」标记瞬间打断，清标记后重跑一次
					if (!XyProgress.CancelRequested && !string.IsNullOrEmpty(outp) && outp.StartsWith("已停止", StringComparison.Ordinal))
					{
						try { XyProgress.ResetCancel(); XyProgress.Restart(); } catch { }
						outp = await XyFuncRegistry.RunOffThreadAsync("目录连算", ctx, 0);
					}
					if (_calcCard != null && cardUsed) _calcCard.Finish(name + "完成");
					r = PlanMoreFuncs.SaveLianshuan(PlanMoreFuncs.DirRelName(planDir), outp, posFrom, posTo);
					r.Title = name;
					if (name == "新目录连算")
					{
						// 源码 61140 的总结口径（原版是空实现，这里把实际期数写清楚）
						r.Summary = "新目录连算：" + r.Summary;
					}
					break;
				}

				// ---- d. 连算结果（XiaoYaoDlg.cpp:296-317，只读不计算）
				case "连算结果":
				{
					string rel = PlanMoreFuncs.DirRelName(planDir);
					r = PlanMoreFuncs.LianshuanResult(rel, 5);
					break;
				}

				// ---- e. 目录方案同位（BaseData.cpp:44489，模式 = m_anXy7Second[33]）
				case "目录方案同位":
				{
					int mode = _opTongwei.SelectedIndex < 0 ? 0 : _opTongwei.SelectedIndex;
					string pd = planDir;
					// 引擎的 LoadPeriods/XyFal 口径：posEnd 是「基准行下标」，块号 = 基准行 + 1
					int pt = baseRow, tm = terms, d = dir, y = year;
					List<XyVerify.Row> rr = rows;
					if (_calcCard != null)
					{
						_calcCard.Start(name, Math.Max(1, ListFansCount(planDir)));
						cardUsed = true;
					}
					r = await System.Threading.Tasks.Task.Run(delegate
					{
						return PlanMoreFuncs.MuluTongwei(pd, rr, pt, tm, d, mode, y);
					});
					if (_calcCard != null && cardUsed) _calcCard.Finish(name + "完成");
					break;
				}

				// ---- f. 目录方案提取（BaseData.cpp:45873，提取方式 = TiquModeSelectLianshuan）
				case "目录方案提取":
				{
					// 用户要求：零弹窗，固定提取方式 = 取结果综合（1）
					int mode = 1;
					string pd = planDir;
					int pt = baseRow, d = dir, y = year;
					List<XyVerify.Row> rr = rows;
					if (_calcCard != null)
					{
						_calcCard.Start(name, Math.Max(1, ListFansCount(planDir)));
						cardUsed = true;
					}
					r = await System.Threading.Tasks.Task.Run(delegate
					{
						return PlanMoreFuncs.MuluTiqu(pd, rr, pt, d, mode, y);
					});
					if (_calcCard != null && cardUsed) _calcCard.Finish(name + "完成");
					break;
				}

				// ---- g. 生成类（目录自动 / 幸运方案变化 / 方案自动 / 固定方案扩展）----
				// 和桌面版 PlanOps 同一套：共享后端 PlanGenFuncs.Preview / Execute，
				// 先给清单预览 → 用户确认 → 生成（进度卡 + 可中断 + 数量上限）。
				case "目录自动":
				case "幸运方案变化":
				case "方案自动":
				case "固定方案扩展":
				{
					r = await RunGenAsync(name, planDir);
					if (r == null) return;      // 用户在预览/上限那一步取消了
					break;
				}

				default:
				{
					SetMoreStatus(name + "：未实现（" + PlanMoreFuncs.NotDoneReason(name) + "）");
					SetPlanStatus("[" + name + "] 未实现。\n" + PlanMoreFuncs.NotDoneReason(name) + "\n");
					return;
				}
			}
			await ShowOpResultAsync(name, r);
		}
		catch (Exception ex)
		{
			SetMoreStatus(name + "：失败 · " + ex.Message);
			SetPlanStatus("[" + name + "] 失败：" + ex.Message + "\n");
			try { if (_calcCard != null) _calcCard.Finish(name + " · 失败"); } catch { }
		}
		finally
		{
			_running = false;
			UpdateRunButton();
			if (_busy != null)
			{
				_busy.IsRunning = false;
				_busy.IsVisible = false;
			}
		}
	}

	/// <summary>目录下 .fan 个数（算进度用，出错按 1）。</summary>
	private static int ListFansCount(string dir)
	{
		try
		{
			return PlanMoreFuncs.ListFans(dir).Count;
		}
		catch
		{
			return 1;
		}
	}

	// ---------------------------------------------------------------- 生成类 4 项（要写 .fan）
	/// <summary>
	/// 固定方案扩展的上限记忆。源码 MakeXy7GudingFaKuozan（BaseData.cpp:53641）是
	/// 1000 组 × 20 小组 × 500 方案 = 1000 万个文件，真跑会把手机撑爆，所以必须限量（默认 500）。
	/// </summary>
	private int _genLimit = 500;

	/// <summary>
	/// 生成类 4 项：目录自动（55139）/ 幸运方案变化（59004）/ 方案自动（53777）/ 固定方案扩展（53641）。
	///
	/// 全部走共享后端 <see cref="PlanGenFuncs"/>，和桌面版 PlanOps.PromptGen/RunGen 是同一份实现：
	///   ① Preview 只算清单（要生成/改哪些文件、共几个、约多少字节），一个字节都不写；
	///   ② 弹框把清单给用户看，确认了才 Execute；
	///   ③ Execute 在后台线程写盘，进度走 _calcCard（它自己轮询 XyProgress），
	///      「中断」→ XyProgress.RequestCancel → Execute 里的 Checkpoint 抛 OperationCanceledException。
	///
	/// 写盘位置：手机端 XY 就是本程序自己的目录，所以 writeBack = true，
	/// 生成的方案直接落到 XY\方案组\…（幸运方案变化原地改，改前留 .bak），和源码一致。
	/// 返回 null 表示用户取消（状态行已经写好）。
	/// </summary>
	private async System.Threading.Tasks.Task<PlanOpResult> RunGenAsync(string name, string planDir)
	{
		bool isFile = name == "方案自动" || name == "固定方案扩展";
		string target = isFile ? (_currentPath ?? "") : planDir;
		if (isFile)
		{
			bool exists = false;
			try { exists = !string.IsNullOrEmpty(target) && File.Exists(target); } catch { }
			if (!exists)
				return PlanOpResult.Fail(name, name + "：请先在方案树里点开一个 .fan 方案（这一项是改方案文件，不是改目录）");
		}
		else
		{
			bool exists = false;
			try { exists = !string.IsNullOrEmpty(target) && Directory.Exists(target); } catch { }
			if (!exists)
				return PlanOpResult.Fail(name, name + "：目录不存在：" + target);
		}

		int limit = _genLimit > 0 ? _genLimit : 500;
		// 页面里选中的步骤（_sel 是 0 基；PlanGenFuncs 要 1 基，0 = 自动找）
		int stepNo = _sel >= 0 ? _sel + 1 : 0;

		if (name == "固定方案扩展")
		{
			string s = await DisplayPromptAsync("固定方案扩展 · 上限",
				"源码会生成 1000×20×500 = 1000 万个文件，必须限量。\n最多生成份数（1 - 1000000）：",
				"下一步", "取消", limit.ToString(), maxLength: 7, keyboard: Keyboard.Numeric);
			if (string.IsNullOrEmpty(s))
			{
				SetMoreStatus(name + "：已取消（没填上限）");
				return null;
			}
			int v;
			if (!int.TryParse(s.Trim(), out v) || v < 1) v = limit;
			if (v > 1000000) v = 1000000;
			limit = v;
			_genLimit = v;
		}
		if (name == "方案自动" || name == "固定方案扩展")
		{
			string s = await DisplayPromptAsync(name + " · 步骤序号",
				"按第几步生成（0 = 自动找第一个符合条件的步骤）：",
				"下一步", "取消", stepNo.ToString(), maxLength: 4, keyboard: Keyboard.Numeric);
			if (string.IsNullOrEmpty(s))
			{
				SetMoreStatus(name + "：已取消（没填步骤序号）");
				return null;
			}
			int v;
			stepNo = int.TryParse(s.Trim(), out v) && v >= 0 ? v : 0;
		}

		string xyPlanRoot = XyDirs.PlanDir;
		string outPlanRoot = Path.Combine(XyDirs.Root, "输出", "方案组");
		const bool writeBack = true;

		SetMoreStatus(name + "：正在算清单…");
		PlanGenFuncs.GenPreview pv;
		try
		{
			string tgt = target;
			int lim = limit, st = stepNo;
			pv = await System.Threading.Tasks.Task.Run(delegate
			{
				return PlanGenFuncs.Preview(name, tgt, st, lim, writeBack, xyPlanRoot, outPlanRoot);
			});
		}
		catch (Exception ex)
		{
			return PlanOpResult.Fail(name, "预览失败：" + ex.Message);
		}
		if (pv == null) return PlanOpResult.Fail(name, "预览没有返回结果");
		if (!pv.Ok) return PlanOpResult.Fail(name, pv.Error);

		string detail = pv.Detail ?? "";
		if (detail.Length > 3000) detail = detail.Substring(0, 3000) + "\n…（清单太长，只显示前 3000 字）";
		string ask = pv.Summary + "\n\n" + detail;
		if (pv.NeedsConfirm) ask += "\n\n确认后开始生成？";
		bool go;
		try { go = await DisplayAlert(name + " · 预览确认", ask, "开始生成", "取消"); }
		catch { go = false; }
		if (!go)
		{
			SetMoreStatus(name + "：已取消（预览后取消）");
			return null;
		}

		PlanGenFuncs.GenResult gr = null;
		if (_calcCard != null) _calcCard.Start(name, Math.Max(1, pv.Items.Count));
		try
		{
			string tgt = target;
			int lim = limit, st = stepNo;
			gr = await System.Threading.Tasks.Task.Run(delegate
			{
				return PlanGenFuncs.Execute(name, tgt, st, lim, writeBack, xyPlanRoot, outPlanRoot, null);
			});
		}
		catch (OperationCanceledException)
		{
			if (_calcCard != null) _calcCard.MarkInterrupted();
			SetMoreStatus(name + "：已中断（已写出的文件不回收）");
			return PlanOpResult.Fail(name, "已中断");
		}
		catch (Exception ex)
		{
			if (_calcCard != null) _calcCard.Finish(name + "失败");
			return PlanOpResult.Fail(name, "生成失败：" + ex.Message);
		}
		if (_calcCard != null)
		{
			if (XyProgress.CancelRequested) _calcCard.MarkInterrupted();
			else _calcCard.Finish(name + "完成");
		}
		if (gr == null) return PlanOpResult.Fail(name, "生成没有返回结果");
		// 上限被截断时，UI 上必须说清楚「不是全量生成」，否则会当成源码口径
		string extra = limit < int.MaxValue ? "\n（本次上限：最多 " + limit + " 份）" : "";
		PlanOpResult r = new PlanOpResult
		{
			Ok = gr.Ok,
			Title = name,
			Summary = gr.Summary,
			Text = gr.Text + extra,
			Path = gr.Path
		};
		return r;
	}

	// ---------------------------------------------------------------- 步骤弹出菜单（行旁小菜单）
	/// <summary>菜单项顺序照逍遥原版截图；「查看查询参数表」保留在最后（原 ⋮ 菜单里的功能不丢）。</summary>
	private static readonly string[] StepMenuItems =
	{
		"结果数据", "详细设置", "返回设置", "添加子步骤", "添加前步骤", "添加后步骤",
		"修改同类步骤", "复制步骤", "粘贴后步骤", "删除步骤", "查看查询参数表"
	};

	/// <summary>
	/// 在按下的那一行旁边弹出步骤菜单（页面级浮层；点空白处关闭）。
	/// line = 整块文本里的行号（0 = 根行），行高按实测 TreePitch() 算。
	/// </summary>
	private void ShowStepMenuPopup(int index, int line)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count || _menuLayer == null || _menuCard == null) return;
		_sel = index;
		BuildStepMenuItems(index);
		double menuH = StepMenuItems.Length * 34 + 8;
		double viewH = _menuLayer.Height > 0 ? _menuLayer.Height : (Height > 0 ? Height : 640);
		double pitch = TreePitch();
		if (pitch <= 0) pitch = TreePitchFallback;
		double blockTop = _treeHost != null ? _treeHost.Y : 0;   // 整块在 _flowList 里的 Y
		double rowY = RowYInPage(blockTop + line * pitch, pitch);
		// 默认从这一行往下展开；下面放不下就翻到这一行上方，再夹在可视区内
		double y = rowY;
		if (y + menuH > viewH - 8) y = rowY - menuH + pitch;
		if (y < 8) y = 8;
		double x = 16;
		if (Width > 0 && x + 212 > Width) x = Math.Max(8, Width - 220);
		AbsoluteLayout.SetLayoutBounds(_menuCard, new Rect(x, y, 208, menuH));
		_menuLayer.IsVisible = true;
	}

	private void HideStepMenuPopup()
	{
		try
		{
			if (_menuLayer != null) _menuLayer.IsVisible = false;
			if (_menuList != null) _menuList.Children.Clear();
		}
		catch
		{
		}
	}

	private void BuildStepMenuItems(int index)
	{
		_menuList.Children.Clear();
		foreach (string item in StepMenuItems)
		{
			string capturedItem = item;
			bool enabled = item != "粘贴后步骤" || _copiedStep != null;
			// Button 没有左对齐文本的属性，菜单项用「整行 Grid + 左对齐 Label」做，
			// 点整行都算命中；置灰项不挂手势（「粘贴后步骤」没剪贴板时点不动）
			Grid row = new Grid { HeightRequest = 34, BackgroundColor = Colors.Transparent, Padding = new Thickness(12, 0, 12, 0) };
			row.Add(new Label
			{
				Text = item,
				FontSize = 13,
				TextColor = enabled ? TitleColor : SubColor,
				VerticalOptions = LayoutOptions.Center,
				VerticalTextAlignment = TextAlignment.Center
			});
			if (enabled)
			{
				TapGestureRecognizer tap = new TapGestureRecognizer();
				// 注意：不能在点击回调里先 HideStepMenuPopup（会把当前这一行从视图树摘掉，
				// iOS 上后续代码可能不执行，表现为「点了没反应」）。排到下一帧再关浮层+执行。
				int capturedIndex = index;
				tap.Tapped += delegate
				{
					string item2 = capturedItem;
					if (Dispatcher != null)
						Dispatcher.DispatchSafe("PlanPage", delegate { HideStepMenuPopup(); RunStepMenu(capturedIndex, item2); });
					else
					{
						HideStepMenuPopup();
						RunStepMenu(capturedIndex, item2);
					}
				};
				row.GestureRecognizers.Add(tap);
			}
			_menuList.Children.Add(row);
		}
	}

	/// <summary>运算页长按菜单的执行（从手势回调里排到下一帧再执行，避免先关浮层把行摘掉）。</summary>
	private void OnOpStepMenuItem(int index, string item)
	{
		try
		{
			HideStepMenuPopup();
			switch (item)
			{
				case "返回设置（去设计页回填）":
					SelectStep(index);
					ScrollDesignTreeToLine(index);
					Toast("已把第 " + (index + 1) + " 步的参数带回设计页");
					break;
				case "详细设置":
					ShowStepDetail(index);
					break;
				case "添加子步骤":
					AddChildStep();
					break;
				case "粘贴后步骤":
					PasteAfter(index);
					break;
				case "删除步骤":
					DeleteStep(index);
					break;
				case "修改同类步骤（请到设计页）":
					Toast("修改同类步骤请到「设计」页：先返回设置，再长按这一步选「修改同类步骤」");
					break;
			}
		}
		catch (Exception ex)
		{
			Toast("操作失败：" + ex.Message);
		}
	}

	/// <summary>行在页面浮层坐标系里的 Y：页面滚动、流程面板滚动都算进去（rowTopInContent = 行在 _flowList 里的 Y）。</summary>
	private double RowYInPage(double rowTopInContent, double rowH)
	{
		try
		{
			double y = _flowPanelBox != null ? _flowPanelBox.Y : 0;          // 相对页面内容 root
			y += 10;                                                         // flowBox 的 Padding
			y += _flowPanelHeader != null ? _flowPanelHeader.Height + 6 : 0;  // 标题 + flowIn 间距
			y += rowTopInContent + rowH * 0.5;                               // 相对 _flowList（滚动内容）的行中心
			if (_flowPanelScroll != null) y -= _flowPanelScroll.ScrollY;
			if (_pageScroll != null) y -= _pageScroll.ScrollY;
			return y;
		}
		catch
		{
			return 0;
		}
	}

	/// <summary>
	/// 等宽字体：iOS 自带 Menlo（ASCII + 制表符/方框字符都是等宽，├- └- │ 才对得齐），
	/// Android 用 monospace，Windows 用 Consolas；都没有就 Courier New。
	/// </summary>
	private static string MonoFont
	{
		get
		{
			try
			{
				// DevicePlatform 是结构体不是 enum，不能 switch-case 常量，只能逐条比较
				if (Microsoft.Maui.Devices.DeviceInfo.Platform == Microsoft.Maui.Devices.DevicePlatform.iOS) return "Menlo";
				if (Microsoft.Maui.Devices.DeviceInfo.Platform == Microsoft.Maui.Devices.DevicePlatform.Android) return "monospace";
				if (Microsoft.Maui.Devices.DeviceInfo.Platform == Microsoft.Maui.Devices.DevicePlatform.WinUI) return "Consolas";
				return "Courier New";
			}
			catch
			{
				return "Menlo";
			}
		}
	}

#if IOS
	/// <summary>
	/// 给整块 Label 的原生 UILabel 挂 UILongPressGestureRecognizer：长按位置 → y → 行号 → 弹菜单。
	/// （Toolkit 的 LongPressCommand 不传坐标，没有别的办法知道「按在哪一行」。）
	/// </summary>
	private void HookTreeLongPress()
	{
		try
		{
			if (_treeBlock == null) return;
			UIKit.UIView view = _treeBlock.Handler != null ? _treeBlock.Handler.PlatformView as UIKit.UIView : null;
			if (view == null) return;
			view.UserInteractionEnabled = true;
			if (view.GestureRecognizers != null)
			{
				for (int i = 0; i < view.GestureRecognizers.Length; i++)
					if (view.GestureRecognizers[i] is UIKit.UILongPressGestureRecognizer) return;   // 已经挂过
			}
			UIKit.UILongPressGestureRecognizer lp = new UIKit.UILongPressGestureRecognizer(OnTreeLongPress);
			lp.MinimumPressDuration = 0.45;
			lp.CancelsTouchesInView = false;   // 别把点按和滚动吞掉
			view.AddGestureRecognizer(lp);
		}
		catch
		{
		}
	}

	private void OnTreeLongPress(UIKit.UILongPressGestureRecognizer gr)
	{
		try
		{
			if (gr == null || gr.State != UIKit.UIGestureRecognizerState.Began) return;
			CoreGraphics.CGPoint p = gr.LocationInView(gr.View);
			int line = TreeLineAtY(p.Y);
			if (line < 0) return;
			OnTreeLineLongPress(line);
		}
		catch
		{
		}
	}
#endif

	/// <summary>菜单项分发：全部走原来 ShowStepMenu 的分支（返回设置/复制/删除… 行为不变）。</summary>
	private void RunStepMenu(int index, string item)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count) return;
		_sel = index;
		switch (item)
		{
			case "结果数据":
				ShowStepResult(index);
				break;
			case "详细设置":
				ShowStepDetail(index);
				break;
			case "返回设置":
				// 逍遥实测：只把该步参数回填到左下「新步骤选择」区；不跳页、不弹窗口、不写方案、不改树
				BindDesignFromStep(index);
				break;
			case "添加子步骤":
				AddChildStep();
				break;
			case "添加前步骤":
			case "添加后步骤":
				_ = DisplayAlert("暂未开放", item + " 需要重排整棵步骤树，下一步再补；现在可以先用「添加子步骤」或复制/粘贴。", "好");
				break;
			case "修改同类步骤":
				ApplyToSameKind(index);
				break;
			case "复制步骤":
				CopyStep(index);
				break;
			case "粘贴后步骤":
				PasteAfter(index);
				break;
			case "删除步骤":
				DeleteStep(index);
				break;
			case "查看查询参数表":
				ShowCanshuTable(index);
				break;
		}
	}

	private void ShowStepResult(int index)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count) return;
		FanFile.Step st = _current.Steps[index];
		_ = DisplayAlert("结果数据",
			"这一步的结果在「运算」页执行后显示。\n\n步骤：" + st.ClassName + "." + ActionText(index)
			+ "\n数据空间：" + st.DataSpace, "好");
	}

	private void CopyStep(int index)
	{
		if (_current == null || index < 0 || index >= _current.Steps.Count) return;
		FanFile.Step st = _current.Steps[index];
		byte[] data = _current.Save();
		if (st.Offset >= 0 && st.Offset + 100 <= data.Length)
		{
			_copiedStep = new byte[100];
			Array.Copy(data, st.Offset, _copiedStep, 0, 100);
			_ = DisplayAlert("已复制", "已复制：" + st.ClassName + "." + ActionText(index) + "\n在别的步骤上长按选「粘贴后步骤」即可插入。", "好");
		}
	}

	private static View F(string label, View control)
	{
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 2 };
		v.Children.Add(new Label { Text = label, FontSize = 11, TextColor = SubColor });
		v.Children.Add(control);
		return v;
	}

	private View BuildSwitcher(int cur)
	{
		Picker win = new Picker { Title = "切换窗口", FontSize = 13 };
		string[] modes = { "query", "verify", "batch", "stats", "synth", "group", "fangan", "random" };
		string[] names =
		{
			"公式查询 窗口1", "公式验证 窗口2", "批量计算 窗口3", "号码统计 窗口4",
			"结果综合 窗口5", "分组功能 窗口6", "方案设计 窗口7", "随机公式 窗口8"
		};
		foreach (string n in names) win.Items.Add(n);
		win.SelectedIndex = cur;
		win.SelectedIndexChanged += delegate
		{
			int i = win.SelectedIndex;
			if (i < 0 || i == cur) return;
			if (i == 1) { _ = Navigation.PushAsync(new VerifyPage()); return; }
			if (i == 2) { _ = Navigation.PushAsync(new BatchPage()); return; }
			if (i == 3) { _ = Navigation.PushAsync(new StatsPage()); return; }
			if (i == 4) { _ = Navigation.PushAsync(new SynthPage()); return; }
			if (i == 5) { _ = Navigation.PushAsync(new GroupPage()); return; }
			_ = Navigation.PushAsync(new WorkbenchPage(modes[i]));
		};
		return win;
	}
	// ================= 方案结果：最新一期未开奖的「统计开关 + 加到统计器」 =================
	private void SetPlanResult(string shown)
	{
		_planShownText = shown ?? "";
		_planHistText = _planShownText;
		BuildPlanStatPanel();
		_result.IsVisible = !string.IsNullOrWhiteSpace(_planHistText);
		// 方案结果里的号码按波色上三色（红波/蓝波/绿波）
		ResultPanel.Set(_result, _planHistText, true);
	}

	private void SetPlanStatus(string text)
	{
		_planShownText = "";
		_planHistText = text ?? "";
		_planStatPanel.IsVisible = false;
		_planStatLines.Clear();
		_result.IsVisible = true;
		ResultPanel.Set(_result, _planHistText);
	}

	private void ClearPlanResult()
	{
		_planShownText = "";
		_planHistText = "";
		_planStatKey = "";
		_planExcluded.Clear();
		_planValueExcluded.Clear();
		_planStatPanel.IsVisible = false;
		_planStatLines.Clear();
		_planStatStatus.IsVisible = false;
		_result.IsVisible = true;
		ResultPanel.Set(_result, "");
	}

	private string CurrentPlanText()
	{
		if (!string.IsNullOrEmpty(_planShownText)) return _planShownText;
		return ResultPanel.RawText(_result);
	}

	private void AppendPlanTip(string tip)
	{
		string baseText = string.IsNullOrEmpty(_planShownText) ? ResultPanel.RawText(_result) : _planShownText;
		_planShownText = (baseText ?? "") + "\n" + tip + "\n";
		SetPlanResult(_planShownText);
	}

	/// <summary>
	/// 解析方案结果：只把「最新一期未开奖」那一段挪到下方带按钮的统计区；
	/// 前面已经开奖的历史期原样留在结果文本里，不加按钮。
	/// </summary>
	private void BuildPlanStatPanel()
	{
		try
		{
			_planStatPanel.Children.Clear();
			_planStatPanel.IsVisible = false;
			_planStatLines.Clear();
			_planStatStatus.IsVisible = false;
			_planStatStatus.Text = "";
			_planHistText = _planShownText ?? "";
			string norm = (_planShownText ?? "").Replace("\r\n", "\n").Replace("\r", "\n");
			if (string.IsNullOrWhiteSpace(norm)) return;
			string[] lines = norm.Split('\n');
			// 支持三种结果块头：①「方案：… 2026年第357期 … 计算结果」②「2026年357期[目录]目录方案连算…」③「202612230007期[目录]目录方案连算…」
			Regex hdrPlan = new Regex(@"^\s*方案[:：].*?(?:(\d{4})\s*年\s*)?(\d{4,12})\s*期.*计算结果");
			Regex hdrDir = new Regex(@"^\s*(?:(\d{4})\s*年\s*)?(\d{4,12})\s*期.*目录");
			List<int> starts = new List<int>();
			List<int> startY = new List<int>();
			List<long> startI = new List<long>();
			for (int i = 0; i < lines.Length; i++)
			{
				Match m = hdrPlan.Match(lines[i]);
				if (!m.Success) m = hdrDir.Match(lines[i]);
				if (!m.Success) continue;
				long ii;
				if (!long.TryParse(m.Groups[2].Value, out ii)) continue;
				int y;
				if (!int.TryParse(m.Groups[1].Value, out y) || y <= 0)
				{
					// 12 位官网期号（202612230007）自带年份
					y = ii >= 100000000000 ? (int)(ii / 100000000) : DateTime.Now.Year;
				}
				starts.Add(i); startY.Add(y); startI.Add(ii);
			}
			if (starts.Count == 0) return;
			int bestK = -1, bestY = 0, bestStart = 0, bestEnd = 0;
			long bestI = 0;
			for (int k = 0; k < starts.Count; k++)
			{
				int st = starts[k];
				int en = (k + 1 < starts.Count) ? starts[k + 1] : lines.Length;
				int y = startY[k]; long ii = startI[k];
				if (bestK < 0 || y > bestY || (y == bestY && ii > bestI))
				{
					bestK = k; bestY = y; bestI = ii; bestStart = st; bestEnd = en;
				}
			}
			if (bestK < 0) return;
			// 目录连算：不管这期开没开，最大/目标这一期都做成可点击的统计结果（点值=舍弃，不加入统计）；
			// 方案计算仍只给「最新未开奖期」加按钮，已开奖的历史期不加。
			bool isDirResult = hdrDir.IsMatch(lines[bestStart]) && !hdrPlan.IsMatch(lines[bestStart]);
			if (!isDirResult && !IsLatestUnpredictedPeriod(bestY, bestI)) return;
			_planStatYear = bestY;
			_planStatIssue = bestI;
			_planStatHeader = lines[bestStart].Trim();
			// 历史部分（不含最新这一期）
			List<string> hist = new List<string>();
			for (int i = 0; i < lines.Length; i++)
			{
				if (i >= bestStart && i < bestEnd) continue;
				hist.Add(lines[i]);
			}
			_planHistText = string.Join("\n", hist).TrimEnd();
			// 读取本期「不统计」标记
			string key = bestY + "_" + bestI;
			if (_planStatKey != key)
			{
				_planStatKey = key;
				_planExcluded.Clear();
				_planValueExcluded.Clear();
				try
				{
					string saved = Microsoft.Maui.Storage.Preferences.Get("plan_excl_" + key, "") ?? "";
					foreach (string x in saved.Split('\u001f')) if (x.Length > 0) _planExcluded.Add(x);
					string savedV = Microsoft.Maui.Storage.Preferences.Get("plan_exclval_" + key, "") ?? "";
					foreach (string x in savedV.Split('\u001f')) if (x.Length > 0) _planValueExcluded.Add(x);
				}
				catch { }
			}
			_planStatPanel.Children.Add(new Label { Text = isDirResult ? "📊 本期统计（点尾数/号码=舍弃不加入统计，再点恢复；不删除）" : "📊 最新未开奖期（点尾数/号码=舍弃不统计，再点恢复；不删除；历史期不加按钮）", FontSize = 11, TextColor = Color.FromArgb("#1F7A45"), FontAttributes = FontAttributes.Bold });
			_planStatPanel.Children.Add(new Label { Text = _planStatHeader, FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, LineBreakMode = LineBreakMode.WordWrap });
			for (int i = bestStart + 1; i < bestEnd; i++)
			{
				string raw = lines[i].TrimEnd();
				if (raw.Trim().Length == 0) continue;
				bool isStat = Regex.IsMatch(raw, @"^\s*〖\s*\d+\s*次\s*〗");
				PlanStatLine ln = new PlanStatLine { Raw = raw, Body = raw.Trim(), IsStat = isStat };
				if (isStat) ParsePlanStatLine(ln);
				_planStatLines.Add(ln);
				if (isStat) AddPlanStatRow(ln);
				else _planStatPanel.Children.Add(new Label { FormattedText = ResultPanel.ColorBallsLine(raw, 11, SubColor), FontSize = 11, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap, Margin = new Thickness(0, 0, 0, 0) });
			}
			HorizontalStackLayout btns = new HorizontalStackLayout { Spacing = 8, Margin = new Thickness(0, 4, 0, 0) };
			Button add = new Button { Text = "📊 加到统计器", FontSize = 12, HeightRequest = 32, Padding = new Thickness(10, 0), CornerRadius = 8, BackgroundColor = Color.FromArgb("#E7F7EE"), TextColor = Color.FromArgb("#1F7A45") };
			add.Clicked += async delegate { await AddLatestPlanToStatsAsync(); };
			Button open = new Button { Text = "📊 打开统计器", FontSize = 12, HeightRequest = 32, Padding = new Thickness(10, 0), CornerRadius = 8, BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White };
			open.Clicked += async delegate { await OpenPlanStatsAsync(); };
			btns.Children.Add(add);
			btns.Children.Add(open);
			_planStatPanel.Children.Add(btns);
			_planStatPanel.Children.Add(_planStatStatus);
			_planStatPanel.IsVisible = true;
		}
		catch { _planStatPanel.IsVisible = false; }
	}

	private static readonly Regex PlanStatLineRe = new Regex(@"^(?<pre>\s*〖[^〗]*〗\s*[:：])\s*(?<rest>.*)$");

	/// <summary>把一行「〖N次〗：5尾,1尾,(2码)」拆成 前缀 + 可点击值 + 尾部码数。</summary>
	private static void ParsePlanStatLine(PlanStatLine ln)
	{
		try
		{
			Match m = PlanStatLineRe.Match(ln.Raw ?? "");
			if (!m.Success) return;
			ln.Prefix = m.Groups["pre"].Value;
			string rest = m.Groups["rest"].Value.Trim();
			Match sfx = Regex.Match(rest, @"[（(]\s*(?:共)?\s*\d+\s*(?:码|个)?\s*[）)]\s*$");
			if (sfx.Success)
			{
				ln.Suffix = sfx.Value.Trim();
				rest = rest.Substring(0, sfx.Index).Trim();
			}
			rest = rest.TrimEnd(',', '，', '、', ' ');
			foreach (string part in Regex.Split(rest, @"[,，、]"))
			{
				string p = part.Trim();
				if (p.Length == 0) continue;
				bool fire = p.StartsWith("🔥", StringComparison.Ordinal) || p.StartsWith("★", StringComparison.Ordinal) || p.StartsWith("☆", StringComparison.Ordinal);
				string tok = Regex.Replace(p, @"^[🔥★☆\s]+", "").Trim();
				if (tok.Length == 0) continue;
				ln.Values.Add(new PlanStatValue { Token = tok, Display = (fire ? "🔥" : "") + tok });
			}
		}
		catch { }
	}

	private static string PlanValKey(string body, string token)
	{
		return (body ?? "") + "\u001e" + (token ?? "");
	}

	private void AddPlanStatRow(PlanStatLine ln)
	{
		bool lineExcluded = _planExcluded.Contains(ln.Body);
		Grid row = new Grid { ColumnSpacing = 4 };
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		FlexLayout flow = new FlexLayout { Wrap = FlexWrap.Wrap, Direction = FlexDirection.Row, AlignItems = FlexAlignItems.Center };
		flow.Children.Add(new Label
		{
			Text = ln.Prefix,
			FontSize = 12,
			TextColor = lineExcluded ? SubColor : TitleColor,
			VerticalOptions = LayoutOptions.Center,
			Margin = new Thickness(0, 0, 1, 0)
		});
		foreach (PlanStatValue v in ln.Values)
		{
			bool vex = lineExcluded || _planValueExcluded.Contains(PlanValKey(ln.Body, v.Token));
			Border chip = new Border
			{
				BackgroundColor = vex ? Color.FromArgb("#F1F3F5") : Color.FromArgb("#EEF5FF"),
				Stroke = vex ? Color.FromArgb("#E2E6EB") : Color.FromArgb("#C7DAFF"),
				StrokeThickness = 1,
				StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 8 },
				Padding = new Thickness(5, 1),
				Margin = new Thickness(1, 1, 1, 1),
				Content = new Label
				{
					Text = v.Display,
					FontSize = 12,
					FontAttributes = FontAttributes.Bold,
					TextColor = vex ? SubColor : TitleColor,
					TextDecorations = vex ? TextDecorations.Strikethrough : TextDecorations.None,
					VerticalOptions = LayoutOptions.Center
				}
			};
			string capBody = ln.Body;
			PlanStatValue capVal = v;
			TapGestureRecognizer tap = new TapGestureRecognizer();
			tap.Tapped += delegate
			{
				string vk = PlanValKey(capBody, capVal.Token);
				if (_planValueExcluded.Contains(vk)) _planValueExcluded.Remove(vk);
				else _planValueExcluded.Add(vk);
				SavePlanExcluded();
				BuildPlanStatPanel();
			};
			chip.GestureRecognizers.Add(tap);
			flow.Children.Add(chip);
		}
		if (!string.IsNullOrEmpty(ln.Suffix))
		{
			flow.Children.Add(new Label
			{
				Text = ln.Suffix,
				FontSize = 11,
				TextColor = SubColor,
				VerticalOptions = LayoutOptions.Center,
				Margin = new Thickness(2, 0, 0, 0)
			});
		}
		row.Add(flow, 0, 0);
		Button tog = new Button
		{
			Text = lineExcluded ? "统计" : "不统计",
			FontSize = 9,
			HeightRequest = 22,
			Padding = new Thickness(5, 0),
			CornerRadius = 6,
			BackgroundColor = lineExcluded ? Color.FromArgb("#E7F7EE") : Color.FromArgb("#FFF0F0"),
			TextColor = lineExcluded ? Color.FromArgb("#1F7A45") : Color.FromArgb("#C62828"),
			VerticalOptions = LayoutOptions.Start
		};
		tog.Clicked += delegate
		{
			if (lineExcluded) _planExcluded.Remove(ln.Body);
			else _planExcluded.Add(ln.Body);
			SavePlanExcluded();
			BuildPlanStatPanel();
		};
		row.Add(tog, 1, 0);
		_planStatPanel.Children.Add(row);
	}

	private void SavePlanExcluded()
	{
		try
		{
			Microsoft.Maui.Storage.Preferences.Set("plan_excl_" + _planStatKey, string.Join("\u001f", _planExcluded));
			Microsoft.Maui.Storage.Preferences.Set("plan_exclval_" + _planStatKey, string.Join("\u001f", _planValueExcluded));
		}
		catch { }
	}

	private void SetPlanStatStatus(string text, bool err)
	{
		try
		{
			_planStatStatus.Text = text ?? "";
			_planStatStatus.TextColor = err ? Color.FromArgb("#C62828") : Color.FromArgb("#1F7A45");
			_planStatStatus.IsVisible = true;
		}
		catch { }
	}

	/// <summary>最新一期是不是还没开奖：按开奖库里同期号量级的最新一期比较（港彩≤200期，新澳/老澳>200期）。</summary>
	private static bool IsLatestUnpredictedPeriod(int year, long issue)
	{
		try
		{
			// 12 位官网期号（202612230007）先折成库里的 7 位（1223007）再比较
			long cmp = issue >= 100000000000
				? ((((issue / 1000000) % 100) * 100 + ((issue / 10000) % 100)) * 1000 + (issue % 10000))
				: issue;
			bool big = cmp > 200;
			long latestP = 0; int latestY = 0;
			foreach (Draw d in DrawStore.Rows)
			{
				if (d == null || d.Balls == null || d.Balls.Length < 7 || d.Period <= 0) continue;
				if ((d.Period > 200) != big) continue;
				int dy = 0;
				try
				{
					if (!string.IsNullOrEmpty(d.Date) && d.Date.Length >= 4) int.TryParse(d.Date.Substring(0, 4), out dy);
				}
				catch { }
				if (dy <= 0) dy = DateTime.Now.Year;
				if (dy > latestY || (dy == latestY && d.Period > latestP)) { latestY = dy; latestP = d.Period; }
			}
			if (latestP <= 0) return true;
			return year > latestY || (year == latestY && cmp > latestP);
		}
		catch { return true; }
	}

	private async Task AddLatestPlanToStatsAsync()
	{
		try
		{
			if (_planStatLines.Count == 0) { SetPlanStatStatus("这一期没有可统计的行", true); return; }
			List<string> toks = new List<string>();
			foreach (PlanStatLine ln in _planStatLines)
			{
				if (!ln.IsStat || _planExcluded.Contains(ln.Body)) continue;
				string useLine = ln.Raw;
				if (ln.Values.Count > 0)
				{
					List<string> keep = new List<string>();
					foreach (PlanStatValue v in ln.Values)
					{
						if (_planValueExcluded.Contains(PlanValKey(ln.Body, v.Token))) continue;
						keep.Add(v.Token);
					}
					if (keep.Count == 0) continue;
					useLine = ln.Prefix + string.Join(",", keep) + (string.IsNullOrEmpty(ln.Suffix) ? "" : "," + ln.Suffix);
				}
				foreach (string t in CollectPlanStatTokens(useLine))
				{
					if (!toks.Contains(t)) toks.Add(t);
				}
			}
			if (toks.Count == 0) { SetPlanStatStatus("没有可统计的值（都标了不统计）", true); return; }
			string tag = PlanStatsTag(_planStatHeader, _planStatYear, _planStatIssue);
			List<KeyValuePair<string, List<string>>> batches = new List<KeyValuePair<string, List<string>>>();
			batches.Add(new KeyValuePair<string, List<string>>(tag, toks));
			int total = MergePlanStatBatches(batches);
			if (total < 0) SetPlanStatStatus("加到统计器失败", true);
			else SetPlanStatStatus("✓ 已加入统计器：" + PlanPeriodText(_planStatYear, _planStatIssue) + "（" + toks.Count + " 个值），累计 " + total + " 期；之前的不清空", false);
			await Task.CompletedTask;
		}
		catch (Exception ex)
		{
			SetPlanStatStatus("加到统计器失败：" + ex.Message, true);
		}
	}

	private static string PlanPeriodText(int year, long issue)
	{
		return issue >= 1000000 ? issue + "期" : year + "年" + issue + "期";
	}

	private static string PlanStatsTag(string header, int year, long issue)
	{
		string plan = "";
		string kind = "";
		try
		{
			if ((header ?? "").Contains("目录"))
			{
				Match md = Regex.Match(header ?? "", @"\[([^\]]+)\]");
				if (md.Success) plan = "目录·" + md.Groups[1].Value.Trim();
			}
			else
			{
				Match m = Regex.Match(header ?? "", @"方案[:：]\s*(.*?)\s*\d{4}\s*年");
				if (m.Success) plan = m.Groups[1].Value.Trim();
				Match m2 = Regex.Match(header ?? "", @"期\s*(.*?)\s*计算结果");
				if (m2.Success) kind = m2.Groups[1].Value.Trim();
			}
		}
		catch { }
		string tag = "方案";
		if (plan.Length > 0) tag += "·" + plan;
		if (kind.Length > 0) tag += "·" + kind.Replace(" ", "");
		return tag + " " + PlanPeriodText(year, issue);
	}

	private static string PlanStatsInputPath()
	{
		try { return Path.Combine(Microsoft.Maui.Storage.FileSystem.AppDataDirectory, "统计器输入.txt"); }
		catch { return ""; }
	}

	private static string LoadPlanStatsInput()
	{
		try
		{
			string old = QFApp.Services.HeCai.mvcs.model.tm_tool.MyGlobalData.Instance.InputData ?? "";
			old = old.Replace("\r", "").TrimEnd('\n');
			if (old.Length == 0)
			{
				string f = PlanStatsInputPath();
				if (!string.IsNullOrEmpty(f) && File.Exists(f)) old = File.ReadAllText(f).Replace("\r", "").TrimEnd('\n');
			}
			return old;
		}
		catch { return ""; }
	}

	private static int MergePlanStatBatches(List<KeyValuePair<string, List<string>>> batches)
	{
		try
		{
			if (batches == null || batches.Count == 0) return -1;
			string oldInput = LoadPlanStatsInput();
			List<string> lines = oldInput.Length == 0 ? new List<string>() : oldInput.Split('\n').ToList();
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
				else lines.Add(joined);
			}
			if (lines.Count == 0) return -1;
			string combined = string.Join("\r\n", lines);
			try { string f = PlanStatsInputPath(); if (!string.IsNullOrEmpty(f)) File.WriteAllText(f, combined); } catch { }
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

	private static List<string> CollectPlanStatTokens(string text)
	{
		List<string> vals = new List<string>();
		try
		{
			foreach (string raw in (text ?? "").Replace("\r", "").Split('\n'))
			{
				string line = raw.Trim();
				if (line.StartsWith("[不统计]", StringComparison.Ordinal)) continue;
				Match m = Regex.Match(line, @"^\s*[〖【\[]?\s*\d+\s*次\s*[〗】\]]?\s*[:：]\s*(.*)$");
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

	private async Task OpenPlanStatsAsync()
	{
		try
		{
			string oldInput = LoadPlanStatsInput();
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
		catch (Exception ex)
		{
			SetPlanStatStatus("打开统计器失败：" + ex.Message, true);
		}
	}
}

/// <summary>
/// 步骤「文本参数」的路径选择器（照 FormulaSavePicker / FolderPickerPage 那套）：
/// 只浏览 App 自己的 XY 目录树（真机没有 D 盘），面包屑固定、列表可滚、＋ 新建文件夹；
/// 目录模式点「选这个目录」返回当前目录，文件模式点 .txt / .xyk 返回文件。
/// 返回**绝对路径**，调用方再用 XyDirs.ToXyRelative 换成「XY/…」的相对写法存进方案；取消返回空串。
/// </summary>
internal sealed class PlanPathPickerPage : ContentPage
{
	private static readonly Color PBg = Color.FromArgb("#F3F5F7");
	private static readonly Color PText = Color.FromArgb("#1F2A36");
	private static readonly Color PSub = Color.FromArgb("#8A97A5");

	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 0 };
	private readonly Label _crumb = new Label { FontSize = 12, TextColor = PSub, VerticalOptions = LayoutOptions.Center, LineBreakMode = LineBreakMode.TailTruncation };
	private readonly System.Threading.Tasks.TaskCompletionSource<string> _tcs = new System.Threading.Tasks.TaskCompletionSource<string>();
	private readonly bool _dirMode;
	private string _rel = "";

	private PlanPathPickerPage(bool dirMode, string startRel)
	{
		_dirMode = dirMode;
		_rel = NormalizeRel(startRel);
		Title = dirMode ? "选择目录" : "选择文件";
		BackgroundColor = PBg;

		Grid top = new Grid { Padding = new Thickness(10, 8), BackgroundColor = Colors.White, ColumnSpacing = 6 };
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button up = new Button { Text = "↑", FontSize = 18, WidthRequest = 42, HeightRequest = 38, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = PText };
		up.Clicked += delegate { GoUp(); };
		top.Add(up, 0, 0);
		top.Add(_crumb, 1, 0);
		Button mkdir = new Button { Text = "＋", FontSize = 20, WidthRequest = 42, HeightRequest = 38, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = PText };
		mkdir.Clicked += async delegate { await NewFolderAsync(); };
		top.Add(mkdir, 2, 0);

		// 面包屑固定、列表独立滚动、底部按钮固定（和 FormulaSavePicker 一样用 Grid 三行）
		Grid root = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Star },
				new RowDefinition { Height = GridLength.Auto }
			}
		};
		root.Add(top, 0, 0);
		root.Add(new ScrollView { Content = _list }, 0, 1);

		VerticalStackLayout bottom = new VerticalStackLayout { Spacing = 6, Padding = new Thickness(10, 8), BackgroundColor = Colors.White };
		if (_dirMode)
		{
			Button use = new Button
			{
				Text = "选这个目录",
				FontSize = 14,
				HeightRequest = 42,
				CornerRadius = 10,
				BackgroundColor = Color.FromArgb("#2F6BFF"),
				TextColor = Colors.White
			};
			use.Clicked += async delegate { await FinishAsync(CurrentDir()); };
			bottom.Children.Add(use);
		}
		else
		{
			// 底部不再放「怎么点」的说明：文件行本身就是选择入口
		}
		Button cancel = new Button
		{
			Text = "取消",
			FontSize = 14,
			HeightRequest = 40,
			CornerRadius = 10,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = PText
		};
		cancel.Clicked += async delegate { await FinishAsync(""); };
		bottom.Children.Add(cancel);
		root.Add(bottom, 0, 2);
		Content = root;
		Refresh();
	}

	/// <summary>打开选择器：dirMode=true 选目录，false 选 .txt/.xyk 文件。返回绝对路径，取消返回 ""。</summary>
	public static async System.Threading.Tasks.Task<string> PickAsync(Page host, bool dirMode, string startPath)
	{
		if (host == null || host.Navigation == null) return "";
		string rel = "";
		try
		{
			string abs = XyDirs.FromXyRelative(startPath ?? "");
			rel = XyDirs.RelInXy(abs);
			if (!dirMode && rel.Length > 0)
			{
				// 文件参数：从它所在目录开始浏览
				int i = rel.LastIndexOfAny(new[] { '/', '\\' });
				rel = i > 0 ? rel.Substring(0, i) : "";
			}
		}
		catch
		{
		}
		PlanPathPickerPage page = new PlanPathPickerPage(dirMode, rel);
		await host.Navigation.PushAsync(page);
		return await page._tcs.Task;
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		_tcs.TrySetResult("");   // 侧滑/返回键离开 = 取消（已经有结果的这次调用不会覆盖）
	}

	/// <summary>把「公式库/三十二个公式库」这类写法规整成分隔符统一的相对路径。</summary>
	private static string NormalizeRel(string rel)
	{
		string s = (rel ?? "").Replace('\\', '/').Trim('/');
		List<string> parts = new List<string>();
		foreach (string p in s.Split(new[] { '/' }, StringSplitOptions.RemoveEmptyEntries))
		{
			if (p == "." || p == "..") continue;
			parts.Add(p);
		}
		return string.Join(Path.DirectorySeparatorChar.ToString(), parts);
	}

	private string XyRoot
	{
		get
		{
			XyDirs.Ensure();
			return XyDirs.Root;
		}
	}

	private string CurrentDir()
	{
		return string.IsNullOrEmpty(_rel) ? XyRoot : Path.Combine(XyRoot, _rel);
	}

	private void GoUp()
	{
		int i = _rel.LastIndexOf(Path.DirectorySeparatorChar);
		_rel = i > 0 ? _rel.Substring(0, i) : "";
		Refresh();
	}

	/// <summary>在当前目录下新建文件夹（App 自带目录树，不弹系统「文件」App）。</summary>
	private async System.Threading.Tasks.Task NewFolderAsync()
	{
		string at = string.IsNullOrEmpty(_rel) ? "XY" : "XY / " + _rel.Replace(Path.DirectorySeparatorChar, '/');
		string name = await DisplayPromptAsync("新建文件夹", "在 " + at + " 下创建：", "创建", "取消", "文件夹名", maxLength: 60);
		if (string.IsNullOrWhiteSpace(name)) return;
		name = name.Trim();
		foreach (char c in Path.GetInvalidFileNameChars())
		{
			if (name.IndexOf(c) >= 0)
			{
				await DisplayAlert("名称不合法", "不能包含：" + c, "好");
				return;
			}
		}
		try
		{
			Directory.CreateDirectory(Path.Combine(CurrentDir(), name));
			Refresh();
		}
		catch (Exception ex)
		{
			await DisplayAlert("新建失败", ex.Message, "好");
		}
	}

	private void Refresh()
	{
		_list.Children.Clear();
		string cur = CurrentDir();
		_crumb.Text = "XY" + (string.IsNullOrEmpty(_rel) ? "" : " / " + _rel.Replace(Path.DirectorySeparatorChar, '/'));
		try
		{
			if (!Directory.Exists(cur)) Directory.CreateDirectory(cur);
			List<string> dirs = new List<string>(Directory.GetDirectories(cur));
			dirs.Sort(StringComparer.OrdinalIgnoreCase);
			foreach (string d in dirs)
			{
				string name = Path.GetFileName(d);
				string rel = _rel;
				_list.Children.Add(Row("📁", name, "", delegate
				{
					_rel = string.IsNullOrEmpty(rel) ? name : Path.Combine(rel, name);
					Refresh();
				}));
			}
			if (!_dirMode)
			{
				List<string> files = new List<string>();
				try { files.AddRange(Directory.GetFiles(cur, "*.txt")); } catch { }
				try { files.AddRange(Directory.GetFiles(cur, "*.xyk")); } catch { }
				files.Sort(StringComparer.OrdinalIgnoreCase);
				foreach (string f in files)
				{
					string file = f;
					FileInfo fi = new FileInfo(f);
					string size = fi.Length >= 1024 ? (fi.Length / 1024.0).ToString("0.0") + " KB" : fi.Length + " B";
					_list.Children.Add(Row("📄", Path.GetFileName(f), size, delegate { _ = FinishAsync(file); }));
				}
				if (dirs.Count == 0 && files.Count == 0)
					_list.Children.Add(new Label { Text = "这个目录是空的", FontSize = 12, TextColor = PSub, Margin = new Thickness(16) });
			}
			else if (dirs.Count == 0)
			{
				_list.Children.Add(new Label { Text = "没有子目录", FontSize = 12, TextColor = PSub, Margin = new Thickness(16) });
			}
		}
		catch (Exception ex)
		{
			_list.Children.Add(new Label { Text = "读取失败：" + ex.Message, FontSize = 12, TextColor = PSub, Margin = new Thickness(16) });
		}
	}

	private async System.Threading.Tasks.Task FinishAsync(string path)
	{
		_tcs.TrySetResult(path ?? "");
		try
		{
			if (Navigation != null) await Navigation.PopAsync();
		}
		catch
		{
		}
	}

	private View Row(string icon, string name, string size, Action onTap)
	{
		Grid row = new Grid { Padding = new Thickness(14, 10), BackgroundColor = Colors.White, ColumnSpacing = 10 };
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		row.Add(new Label { Text = icon, FontSize = 18, VerticalOptions = LayoutOptions.Center }, 0, 0);
		VerticalStackLayout texts = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
		texts.Children.Add(new Label { Text = name, FontSize = 15, TextColor = PText, LineBreakMode = LineBreakMode.MiddleTruncation });
		if (!string.IsNullOrEmpty(size)) texts.Children.Add(new Label { Text = size, FontSize = 11, TextColor = PSub });
		row.Add(texts, 1, 0);
		row.Add(new Label { Text = "›", FontSize = 18, TextColor = PSub, VerticalOptions = LayoutOptions.Center }, 2, 0);
		TapGestureRecognizer tap = new TapGestureRecognizer();
		tap.Tapped += delegate { onTap(); };
		row.GestureRecognizers.Add(tap);
		Border b = new Border
		{
			StrokeThickness = 0,
			StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 0 },
			Content = row
		};
		return b;
	}



}

internal sealed class PlanStatLine
{
	public string Raw = "";
	public string Body = "";
	public string Prefix = "";
	public string Suffix = "";
	public readonly List<PlanStatValue> Values = new List<PlanStatValue>();
	public bool IsStat;
}

internal sealed class PlanStatValue
{
	public string Token = "";
	public string Display = "";
}
