using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using FanEditor;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Path = System.IO.Path;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 方案编辑器（独立整页，从主页进入）：文件 / 步骤 / 批量 三段。
/// 逻辑全部复用共享的 Services\Editor Core（与电脑版同一份代码），页面只负责交互。
/// </summary>
public class PlanEditorPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#EEF2F6");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color Accent = Color.FromArgb("#2F6BFF");

	private const int ListPage = 200;
	private const int StepShow = 500;

	private readonly string _root;
	private string _dir = "";
	private readonly List<PlanEntry> _all = new List<PlanEntry>();
	private readonly List<PlanEntry> _shown = new List<PlanEntry>();
	private int _shownCount;
	private string _query = "";

	private FanDoc _doc;
	private string _path = "";
	private List<int> _sameType = new List<int>();

	private readonly VerticalStackLayout _fileList = new VerticalStackLayout { Spacing = 2 };
	private readonly List<string> _stepLines = new List<string>();
	private int _stepShown = StepShow;
	private readonly Label _stepText = new Label { FontSize = 12, FontFamily = "Menlo", LineHeight = 1.25, TextColor = TitleColor, LineBreakMode = LineBreakMode.WordWrap };
	private readonly Label _detail = new Label { FontSize = 12, TextColor = TitleColor, LineBreakMode = LineBreakMode.WordWrap, Margin = new Thickness(12, 4) };
	private readonly Label _crumb = new Label { FontSize = 12, TextColor = SubColor, Margin = new Thickness(12, 6) };
	private readonly Label _status = new Label { FontSize = 11, TextColor = SubColor, Margin = new Thickness(12, 2, 12, 6) };
	private readonly Button _tabFile, _tabStep, _tabBatch;
	private readonly ScrollView _scroll;
	private readonly VerticalStackLayout _body;

	private sealed class PlanEntry
	{
		public string Name = "";
		public string Full = "";
		public bool IsDir;
	}

	public PlanEditorPage() : this(XyDirs.PlanDir)
	{
	}

	public PlanEditorPage(string root)
	{
		Title = "方案编辑器";
		BackgroundColor = PageColor;
		_root = string.IsNullOrEmpty(root) ? XyDirs.PlanDir : root;

		Grid rootGrid = new Grid { RowSpacing = 0 };
		rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
		rootGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		// 顶：搜索 + 返回
		Grid top = new Grid { ColumnSpacing = 8, Padding = new Thickness(12, 8, 12, 4) };
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		SearchBar search = new SearchBar { Placeholder = "搜索方案 / 目录", FontSize = 14 };
		search.TextChanged += delegate (object s, TextChangedEventArgs e) { _query = (e.NewTextValue ?? "").Trim(); ApplyFilter(); };
		top.Add(search, 0, 0);
		Button back = Small("返回", delegate { _ = Navigation.PopAsync(); });
		top.Add(back, 1, 0);
		rootGrid.Add(top, 0, 0);

		// 段：文件 / 步骤 / 批量
		Grid tabs = new Grid { ColumnSpacing = 6, Padding = new Thickness(12, 0, 12, 6) };
		tabs.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		tabs.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		tabs.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		_tabFile = Small("文件", delegate { SetTab(0); });
		_tabStep = Small("步骤", delegate { SetTab(1); });
		_tabBatch = Small("批量", delegate { SetTab(2); });
		tabs.Add(_tabFile, 0, 0); tabs.Add(_tabStep, 1, 0); tabs.Add(_tabBatch, 2, 0);
		rootGrid.Add(tabs, 0, 1);

		_body = new VerticalStackLayout { Spacing = 4 };
		_scroll = new ScrollView { Content = _body };
		rootGrid.Add(_scroll, 0, 2);
		rootGrid.Add(_status, 0, 3);
		Content = rootGrid;

		try
		{
			SetTab(0);
			_ = LoadDirAsync("");
		}
		catch (Exception ex)
		{
			try { QFApp.Services.UiPerf.Crash("方案编辑器·首屏", ex); } catch { }
			try { _status.Text = "加载失败：" + ex.Message; } catch { }
		}
	}

	private Button Small(string text, EventHandler click)
	{
		Button b = new Button
		{
			Text = text,
			FontSize = 14,
			HeightRequest = 36,
			CornerRadius = 8,
			Padding = new Thickness(8, 0),
			BackgroundColor = Colors.White,
			TextColor = TitleColor
		};
		b.Clicked += click;
		return b;
	}

	private void SetTab(int tab)
	{
		_body.Children.Clear();
		foreach (Button b in new[] { _tabFile, _tabStep, _tabBatch })
		{
			b.BackgroundColor = Colors.White;
			b.TextColor = TitleColor;
		}
		Button cur = tab == 0 ? _tabFile : tab == 1 ? _tabStep : _tabBatch;
		cur.BackgroundColor = Accent;
		cur.TextColor = Colors.White;
		if (tab == 0) BuildFileTab();
		else if (tab == 1) BuildStepTab();
		else BuildBatchTab();
	}

	// ---------------- 文件

	private void BuildFileTab()
	{
		_body.Children.Add(_crumb);
		_body.Children.Add(_fileList);
		Grid nav = new Grid { ColumnSpacing = 6 };
		nav.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		nav.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		nav.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		nav.Add(Small("⬆ 上一级", delegate { if (_dir.Length > 0) { int i = _dir.TrimEnd('/').LastIndexOf('/'); _ = LoadDirAsync(i < 0 ? "" : _dir.Substring(0, i)); } }), 0, 0);
		nav.Add(Small("⟳ 刷新", delegate { _ = LoadDirAsync(_dir); }), 1, 0);
		nav.Add(Small("📂 方案组", delegate { _ = LoadDirAsync(""); }), 2, 0);
		_body.Children.Add(nav);
		RenderFileList();
	}

	private async Task LoadDirAsync(string rel)
	{
		_dir = rel ?? "";
		_crumb.Text = "XY 方案组" + (_dir.Length == 0 ? "" : " / " + _dir);
		_all.Clear();
		_shownCount = 0;
		_status.Text = "正在读取目录…";
		string dir = Path.Combine(_root, _dir);
		string q = _query;
		List<PlanEntry> list = null;
		try
		{
			list = await Task.Run(delegate
			{
				List<PlanEntry> r = new List<PlanEntry>();
				try
				{
					foreach (string d in Directory.GetDirectories(dir))
						r.Add(new PlanEntry { Name = Path.GetFileName(d), Full = d, IsDir = true });
					foreach (string f in Directory.GetFiles(dir, "*.fan"))
						r.Add(new PlanEntry { Name = Path.GetFileName(f), Full = f, IsDir = false });
				}
				catch { }
				r.Sort(delegate (PlanEntry a, PlanEntry b)
				{
					if (a.IsDir != b.IsDir) return a.IsDir ? -1 : 1;
					return string.CompareOrdinal(a.Name, b.Name);
				});
				return r;
			});
		}
		catch (Exception ex) { try { QFApp.Services.UiPerf.Crash("方案编辑器·读取目录", ex); } catch { } _status.Text = "读取失败：" + ex.Message; }
		if (list != null) foreach (PlanEntry e in list) _all.Add(e);
		ApplyFilter();
		_status.Text = "目录 " + _all.Count + " 项";
	}

	private void ApplyFilter()
	{
		try
		{
			_shown.Clear();
			foreach (PlanEntry e in _all)
			{
				if (_query.Length > 0 && e.Name.IndexOf(_query, StringComparison.OrdinalIgnoreCase) < 0) continue;
				_shown.Add(e);
			}
			_shownCount = Math.Min(ListPage, _shown.Count);
			RenderFileList();
		}
		catch { }
	}

	private void RenderFileList()
	{
		_fileList.Children.Clear();
		for (int i = 0; i < _shownCount && i < _shown.Count; i++)
		{
			PlanEntry e = _shown[i];
			Button b = Small((e.IsDir ? "📁 " : "📄 ") + e.Name, delegate
			{
				if (e.IsDir) { _ = LoadDirAsync(Path.Combine(_dir, e.Name)); return; }
				_ = OpenPlanAsync(e.Full);
			});
			b.HorizontalOptions = LayoutOptions.Fill;
			_fileList.Children.Add(b);
		}
		if (_shown.Count > _shownCount)
		{
			Button more = Small("加载更多（已显示 " + _shownCount + " / 共 " + _shown.Count + " 项）", delegate
			{
				_shownCount = Math.Min(_shownCount + ListPage, _shown.Count);
				RenderFileList();
			});
			_fileList.Children.Add(more);
		}
	}

	// ---------------- 步骤

	private VerticalStackLayout _stepRowsHost;
	private readonly List<Border> _rowViews = new List<Border>();
	private Label _sameHint;
	private Button _editOneBtn, _editSameBtn, _pickSameBtn;
	private int _selStep = -1;

	private void BuildStepTab()
	{
		if (_doc == null)
		{
			_body.Children.Add(new Label { Text = "先在「文件」里打开一个 .fan 方案。", FontSize = 14, TextColor = SubColor, Margin = new Thickness(12) });
			return;
		}
		_body.Children.Add(new Label { Text = Path.GetFileName(_path) + "｜" + _doc.Scheme.StepCount + " 步（点一行看详情，可直接改）", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, Margin = new Thickness(12, 6) });
		_stepRowsHost = new VerticalStackLayout { Spacing = 2 };
		_body.Children.Add(new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 8 },
			Margin = new Thickness(12, 4),
			Padding = new Thickness(6),
			Content = _stepRowsHost
		});
		_sameHint = new Label { Text = "点一行步骤看详情", FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1B3A8B"), Margin = new Thickness(12, 4) };
		_body.Children.Add(_sameHint);
		_detail.Text = "";
		_body.Children.Add(new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 8 },
			Margin = new Thickness(12, 2),
			Padding = new Thickness(10),
			Content = _detail
		});
		_editOneBtn = Small("改这一步", async delegate { await EditStepsAsync(new List<int> { _selStep }, "这一步"); });
		_editSameBtn = Small("改这 N 个同类步骤", async delegate { await EditStepsAsync(_sameType, "同类步骤"); });
		_pickSameBtn = Small("选其它同类步骤…", async delegate { await PickSameStepsAsync(); });
		HorizontalStackLayout acts = new HorizontalStackLayout { Spacing = 6, Margin = new Thickness(12, 2) };
		acts.Children.Add(_editOneBtn);
		acts.Children.Add(_editSameBtn);
		acts.Children.Add(_pickSameBtn);
		_body.Children.Add(acts);
		_body.Children.Add(Small("💾 保存 / 另存副本（编辑输出）", async delegate { await SaveCopyAsync(); }));
		if (_stepLines.Count > _stepShown)
		{
			Button more = Small("加载更多步骤（已显示 " + _stepShown + " / 共 " + _stepLines.Count + " 行）", delegate
			{
				_stepShown = Math.Min(_stepShown + StepShow, _stepLines.Count);
				RenderSteps();
			});
			_body.Children.Add(more);
		}
		UpdateStepButtons();
		RenderSteps();
	}

	// RenderSteps 已合并进上方 BuildStepTab 区域的新实现

	private void SelectStep(int idx)
	{
		if (_doc == null || idx < 0 || idx >= _doc.Scheme.StepCount) return;
		_selStep = idx;
		for (int i = 0; i < _rowViews.Count; i++)
			if (_rowViews[i] != null) _rowViews[i].BackgroundColor = i == idx ? Color.FromArgb("#EAF1FF") : Colors.White;
		_titleDetail(idx);
		_sameType = new List<int>();
		try
		{
			EdFanStep cur = _doc.Node(idx);
			for (int i = 0; i < _doc.Scheme.StepCount; i++)
			{
				EdFanStep s = _doc.Node(i);
				if (s == null) continue;
				if (s.Window == cur.Window && s.WorkType == cur.WorkType) _sameType.Add(i);
			}
			_sameHint.Text = "本方案里同类步骤（窗口" + cur.Window + " 动作" + cur.WorkType + "）共 " + _sameType.Count + " 个";
		}
		catch { _sameHint.Text = "同类步骤统计失败"; }
		UpdateStepButtons();
	}

	private void UpdateStepButtons()
	{
		try
		{
			if (_sameHint == null) return;
			bool has = _selStep >= 0 && _selStep < _doc.Scheme.StepCount;
			if (_editOneBtn != null) _editOneBtn.IsEnabled = has;
			if (_editSameBtn != null) { _editSameBtn.IsEnabled = has && _sameType.Count > 0; _editSameBtn.Text = "改这 " + Math.Max(0, _sameType.Count) + " 个同类步骤"; }
			if (_pickSameBtn != null) _pickSameBtn.IsEnabled = has && _sameType.Count > 1;
		}
		catch { }
	}

	private async Task EditStepsAsync(List<int> steps, string what)
	{
		if (_doc == null || steps == null || steps.Count == 0) { _status.Text = "先点一行步骤。"; return; }
		string pick = await Pickers.Choose(this, "改哪个字段", new[] { "属性", "项数", "级别", "分析期数", "对错期数" }, 0);
		if (string.IsNullOrEmpty(pick)) return;
		string val = await DisplayPromptAsync("改成", pick + " 新值（整数）", "确定", "取消", "0", keyboard: Keyboard.Numeric);
		int v;
		if (string.IsNullOrEmpty(val) || !int.TryParse(val, out v)) return;
		int fieldNo = pick == "属性" ? 3 : pick == "项数" ? 6 : pick == "级别" ? 0 : pick == "分析期数" ? 42 : 33;
		int old = -1, blocks = 0;
		HashSet<int> seen = new HashSet<int>();
		foreach (int si in steps)
		{
			EdSetValue b = _doc.BlockOf(si);
			if (b == null) continue;
			if (old < 0) old = b.Fields[fieldNo];
			if (seen.Add(b.Index)) blocks++;
		}
		string head = "将改 " + steps.Count + " 步 / " + blocks + " 块：" + pick + " " + old + "→" + v + "（" + what + "）";
		if (!await DisplayAlertAsync("批量修改", head + "\n\n只改内存，点「保存 / 另存副本」才落盘。", "继续", "取消")) return;
		try
		{
			List<KeyValuePair<int, int>> fv = new List<KeyValuePair<int, int>> { new KeyValuePair<int, int>(fieldNo, v) };
			_doc.ApplySetFields(steps.ToArray(), fv);
			_status.Text = "已改 " + steps.Count + " 步 / " + blocks + " 块（" + pick + " " + old + "→" + v + "），点「保存 / 另存副本」落盘";
			_titleDetail(_selStep);
		}
		catch (Exception ex) { _status.Text = "批量修改失败：" + ex.Message; }
	}

	private async Task PickSameStepsAsync()
	{
		if (_doc == null || _sameType.Count == 0) return;
		List<string> names = new List<string>();
		foreach (int si in _sameType)
		{
			EdFanStep s = _doc.Node(si);
			names.Add("第 " + (si + 1) + " 步  " + ActionCatalog.ActionName(s.Window, s.WorkType));
		}
		string pick = await Pickers.Choose(this, "选一个同类步骤（可再点一次追加）", names, 0);
		if (string.IsNullOrEmpty(pick)) return;
		int at = names.IndexOf(pick);
		if (at < 0) return;
		await EditStepsAsync(new List<int> { _sameType[at] }, "单个同类步骤");
	}

	private void RenderSteps()
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < Math.Min(_stepShown, _stepLines.Count); i++)
		{
			if (i > 0) sb.Append('\n');
			sb.Append(_stepLines[i]);
		}
		_stepText.Text = sb.ToString();
	}

	private async Task OpenPlanAsync(string path)
	{
		_status.Text = "正在解析方案…";
		string err = null;
		FanDoc doc = null;
		await Task.Run(delegate
		{
			try { doc = FanDoc.Open(path, out err); } catch (Exception ex) { err = ex.Message; }
		});
		if (doc == null) { _status.Text = "打开失败：" + err; return; }
		_doc = doc;
		_path = path;
		_stepLines.Clear();
		for (int i = 0; i < _doc.Scheme.StepCount; i++)
		{
			EdFanStep s = _doc.Node(i);
			if (s == null) continue;
			string text = (i + 1).ToString().PadLeft(2, '0') + "  " + ActionCatalog.WindowName(s.Window) + " · " + ActionCatalog.ActionName(s.Window, s.WorkType) + "　" + ActionCatalog.StepValueSummary(s, _doc.BlockOf(i));
			_stepLines.Add(text.Length > 200 ? text.Substring(0, 200) : text);
		}
		_stepShown = StepShow;
		_titleDetail(0);
		_status.Text = "已打开：" + Path.GetFileName(path) + "｜" + _doc.Scheme.StepCount + " 步";
		// 打开方案后列表回到「方案组」根层：返回列表不会停在刚打开文件所在子目录
		_dir = "";
		_ = LoadDirAsync("");
		SetTab(1);
	}

	private void _titleDetail(int idx)
	{
		if (_doc == null) { _detail.Text = ""; return; }
		if (idx < 0 || idx >= _doc.Scheme.StepCount) idx = 0;
		EdFanStep s = _doc.Node(idx);
		EdSetValue b = _doc.BlockOf(idx);
		TextSlotInfo t = _doc.TextOf(idx);
		StringBuilder sb = new StringBuilder();
		sb.Append("第 ").Append(idx + 1).Append(" 步\n");
		sb.Append("窗口 ").Append(s.Window).Append("（").Append(ActionCatalog.WindowName(s.Window)).Append("）\n");
		sb.Append("动作 ").Append(s.WorkType).Append("（").Append(ActionCatalog.ActionName(s.Window, s.WorkType)).Append("）\n");
		sb.Append("数字参数1 ").Append(s.WorkHelp1).Append("｜数字参数2 ").Append(s.WorkHelp2).Append("\n");
		sb.Append("结果提取 ").Append(ActionCatalog.ResultMakeName(s.ResultMake)).Append("｜上交 ").Append(ActionCatalog.SaveToName(s.ResultSaveTo)).Append("\n");
		sb.Append("文本 ").Append(t == null || t.IsEmpty ? "（空）" : t.Text).Append("\n");
		if (b != null) sb.Append("设置块 级别").Append(b.Fields[0]).Append(" 属性").Append(b.Fields[3]).Append(" 项数").Append(b.Fields[6]).Append(" 分析").Append(b.Fields[42]).Append(" 对错").Append(b.Fields[33]).Append("\n");
		sb.Append("参数表项数 ").Append(ParamCountOf(idx));
		_detail.Text = sb.ToString();
	}

	private int ParamCountOf(int step)
	{
		try
		{
			EdFanStep s = _doc.Node(step);
			int par = s.PosCanshu;
			if (par <= 0 || par >= _doc.Scheme.Params.Count) return 0;
			int off = _doc.Scheme.Params[par].Offset;
			int n = 0;
			for (int k = 0; k < 1024 && off + k < _doc.Bytes.Length; k++) if (_doc.Bytes[off + k] != 0) n++;
			return n;
		}
		catch { return 0; }
	}

	// ---------------- 批量

	private void BuildBatchTab()
	{
		if (_doc == null)
		{
			_body.Children.Add(new Label { Text = "先在「文件」里打开一个 .fan 方案。", FontSize = 14, TextColor = SubColor, Margin = new Thickness(12) });
			return;
		}
		_body.Children.Add(new Label { Text = "批量（" + Path.GetFileName(_path) + "）", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, Margin = new Thickness(12, 6) });
		Button byType = Small("① 按动作类型改属性 → 0", async delegate { await BatchByTypeAsync(); });
		Button random = Small("② 批量随机（K 个参数 / 属性 / 项数 / N 份副本）", async delegate { await BatchRandomAsync(); });
		Button textPath = Small("③ 文本路径（选目录/文件名 → 序号连续化）", async delegate
		{
			if (_doc == null) { _status.Text = "先打开方案。"; return; }
			try { await Navigation.PushAsync(new EditorTextPathPage(_doc, _path)); }
			catch (Exception ex) { _status.Text = "打开文本路径失败：" + ex.Message; }
		});
		Button copy = Small("批量复制 01.fan…NN.fan", async delegate { await BatchCopyAsync(); });
		Button save = Small("另存副本（XY\\方案组\\编辑输出\\）", async delegate { await SaveCopyAsync(); });
		foreach (Button b in new[] { byType, random, textPath, copy, save })
		{
			b.HorizontalOptions = LayoutOptions.Fill;
			_body.Children.Add(b);
		}
		_body.Children.Add(new Label
		{
			Text = "提示：所有写盘前都会二次确认，默认另存到 编辑输出 目录，不动原方案。",
			FontSize = 11,
			TextColor = SubColor,
			Margin = new Thickness(12, 6)
		});
	}

	private async Task BatchByTypeAsync()
	{
		if (_doc == null) return;
		List<ActionTypeGroup> groups = BatchOps.GroupByAction(_doc);
		List<string> names = new List<string>();
		foreach (ActionTypeGroup g in groups) names.Add(g.Title + "（" + g.Steps.Count + " 步）");
		string pick = await Pickers.Choose(this, "按动作类型改值（选一类）", names, 0);
		if (string.IsNullOrEmpty(pick)) return;
		int gi = names.IndexOf(pick);
		if (gi < 0) return;
		ActionTypeGroup grp = groups[gi];
		string field = await Pickers.Choose(this, "改哪个字段", new[] { "属性", "项数", "级别", "分析期数", "对错期数" }, 0);
		if (string.IsNullOrEmpty(field)) return;
		string val = await DisplayPromptAsync("改成", field + " 新值（整数）", "确定", "取消", "0", keyboard: Keyboard.Numeric);
		int v;
		if (string.IsNullOrEmpty(val) || !int.TryParse(val, out v)) return;
		int fieldNo = field == "属性" ? 3 : field == "项数" ? 6 : field == "级别" ? 0 : field == "分析期数" ? 42 : 33;
		int old = -1;
		try { foreach (int si in grp.Steps) { EdSetValue b = _doc.BlockOf(si); if (b != null) { old = b.Fields[fieldNo]; break; } } } catch { }
		StringBuilder sb = new StringBuilder();
		sb.Append("将改 ").Append(grp.Steps.Count).Append(" 步（").Append(field).Append(" ").Append(old).Append("→").Append(v).Append("）");
		if (!await DisplayAlertAsync("批量修改", sb.ToString(), "继续", "取消")) return;
		int n = 0;
		try
		{
			HashSet<int> done = new HashSet<int>();
			List<KeyValuePair<int, int>> fv = new List<KeyValuePair<int, int>> { new KeyValuePair<int, int>(fieldNo, v) };
			foreach (int si in grp.Steps)
			{
				EdSetValue b = _doc.BlockOf(si);
				if (b == null || done.Contains(b.Index)) continue;
				done.Add(b.Index);
			}
			_doc.ApplySetFields(grp.Steps.ToArray(), fv);
			n = grp.Steps.Count;
		}
		catch (Exception ex) { _status.Text = "批量修改失败：" + ex.Message; return; }
		_status.Text = "已改 " + n + " 步（" + field + " " + old + "→" + v + "），记得另存副本";
		await SaveCopyAsync();
	}

	private async Task BatchRandomAsync()
	{
		if (_doc == null) return;
		string k = await DisplayPromptAsync("批量随机", "参数个数 K（不重复）", "确定", "取消", "20", keyboard: Keyboard.Numeric);
		int K;
		if (string.IsNullOrEmpty(k) || !int.TryParse(k, out K)) return;
		string n = await DisplayPromptAsync("批量随机", "生成几份副本", "确定", "取消", "5", keyboard: Keyboard.Numeric);
		int count;
		if (string.IsNullOrEmpty(n) || !int.TryParse(n, out count)) return;
		string seedS = await DisplayPromptAsync("批量随机", "随机种子（同样种子可复现）", "确定", "取消", "1", keyboard: Keyboard.Numeric);
		int seed;
		if (string.IsNullOrEmpty(seedS) || !int.TryParse(seedS, out seed)) return;
		string outDir = Path.Combine(XyDirs.PlanDir, "编辑输出");
		string err = null;
		int made = 0;
		_status.Text = "正在生成…";
		await Task.Run(delegate
		{
			try
			{
				RandomOptions o = new RandomOptions { Seed = seed, K = K, RandomItems = true, ItemsMin = 2, ItemsMax = 4, RandomClass = true, ClassPool = new[] { 0, 1, 2, 3, 4, 5, 6 } };
				List<GenRow> rows = RandomGen.Generate(_doc, outDir, count, o, out err);
				made = rows.Count;
			}
			catch (Exception ex) { err = ex.Message; }
		});
		_status.Text = err != null ? "随机失败：" + err : "已生成 " + made + " 份 → " + outDir;
	}

	private async Task TextPathAsync()
	{
		if (_doc == null) return;
		string pick = await Pickers.Choose(this, "文本路径", new[] { "序号连续化（00001→00002…）", "前缀替换", "分配 txt（选目录）" }, 0);
		if (string.IsNullOrEmpty(pick)) return;
		if (pick.StartsWith("序号"))
		{
			int changed = 0;
			string err = null;
			await Task.Run(delegate
			{
				try
				{
					Dictionary<int, string> texts = new Dictionary<int, string>();
					int seq = 1;
					for (int i = 0; i < _doc.Scheme.StepCount; i++)
					{
						TextSlotInfo t = _doc.TextOf(i);
						if (t == null || t.IsEmpty) continue;
						var m = System.Text.RegularExpressions.Regex.Match(t.Text, "(\\d{5})(\\.\\w+)$");
						if (!m.Success) continue;
						string want = seq.ToString("00000") + m.Groups[2].Value;
						string nt = t.Text.Substring(0, m.Groups[1].Index) + want;
						seq++;
						if (nt != t.Text) texts[t.Index] = nt;
					}
					changed = _doc.ApplyTexts(texts, out err);
				}
				catch (Exception ex) { err = ex.Message; }
			});
			_status.Text = "文本编号：改 " + changed + " 槽" + (err != null ? "｜" + err : "");
			await SaveCopyAsync();
			return;
		}
		if (pick.StartsWith("前缀"))
		{
			string oldPre = await DisplayPromptAsync("前缀替换", "旧前缀", "确定", "取消", "");
			if (string.IsNullOrEmpty(oldPre)) return;
			string newPre = await DisplayPromptAsync("前缀替换", "新前缀", "确定", "取消", "");
			if (newPre == null) return;
			int changed = 0;
			foreach (int i in AllTextSteps())
			{
				TextSlotInfo t = _doc.TextOf(i);
				if (t == null || t.IsEmpty) continue;
				if (!t.Text.StartsWith(oldPre, StringComparison.OrdinalIgnoreCase)) continue;
				if (_doc.SetText(t.Index, newPre + t.Text.Substring(oldPre.Length), out string e1)) changed++;
			}
			_status.Text = "前缀替换：改 " + changed + " 槽";
			await SaveCopyAsync();
			return;
		}
		_status.Text = "分配 txt 请在电脑版编辑器里做（手机端本轮先不做）";
	}

	private IEnumerable<int> AllTextSteps()
	{
		for (int i = 0; i < _doc.Scheme.StepCount; i++) yield return i;
	}

	private async Task BatchCopyAsync()
	{
		if (_doc == null) return;
		string n = await DisplayPromptAsync("批量复制", "复制几份（01.fan…NN.fan）", "确定", "取消", "10", keyboard: Keyboard.Numeric);
		int copies;
		if (string.IsNullOrEmpty(n) || !int.TryParse(n, out copies)) return;
		string outDir = Path.Combine(XyDirs.PlanDir, "编辑输出");
		if (!await DisplayAlertAsync("批量复制", "复制 " + copies + " 份到 " + outDir + "？", "复制", "取消")) return;
		int made = 0, failed = 0;
		_status.Text = "正在复制…";
		await Task.Run(delegate
		{
			try
			{
				CopyOptions o = new CopyOptions { SourceDir = Path.GetDirectoryName(_path), OutDir = outDir, Copies = copies, NamingMode = 0, Digits = 2, Start = 1 };
				o.Files.Add(_path);
				CopyResult r = BatchCopy.Run(o, null);
				made = r.Made; failed = r.Failed;
			}
			catch (Exception ex) { _status.Text = "复制失败：" + ex.Message; }
		});
		_status.Text = "批量复制：成 " + made + "，失败 " + failed + " → " + outDir;
	}

	private async Task SaveCopyAsync()
	{
		if (_doc == null) return;
		string outDir = Path.Combine(XyDirs.PlanDir, "编辑输出");
		try { Directory.CreateDirectory(outDir); } catch { }
		string target = Path.Combine(outDir, Path.GetFileNameWithoutExtension(_path) + "_编辑.fan");
		if (!await DisplayAlertAsync("另存副本", "写入 1 个文件：\n" + target, "写入", "取消")) return;
		string err = null;
		await Task.Run(delegate
		{
			try { FanGuard.Write(target, _doc.Bytes, "方案编辑器"); }
			catch (Exception ex) { err = ex.Message; }
		});
		_status.Text = err != null ? "保存失败：" + err : "已另存：" + target;
	}
}
