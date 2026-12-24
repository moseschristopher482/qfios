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
using QFApp.Services;
using Path = System.IO.Path;

namespace QFApp.Pages;

/// <summary>
/// 方案编辑器 → 批量 → 文本路径：顶部「选目录…/选文件…」，两个大按钮
/// 「相同」（同一个 txt 给所有文本步骤）与「不相同」（目录真实 txt 依次分配，不自己编号）；
/// 另保留「前缀替换」。改完只写内存，回编辑器点「保存 / 另存副本」落盘。
/// </summary>
internal sealed class EditorTextPathPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#EEF2F6");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color Accent = Color.FromArgb("#2F6BFF");

	private readonly FanDoc _doc;
	private readonly Entry _path = new Entry { FontSize = 12, Placeholder = "目录或文件（先点「选目录…」/「选文件…」）" };
	private readonly Label _preview = new Label { FontSize = 11, TextColor = TitleColor, LineBreakMode = LineBreakMode.WordWrap };
	private readonly Label _status = new Label { FontSize = 11, TextColor = SubColor, Margin = new Thickness(12, 2, 12, 10) };
	private string _dir = "";
	private string _selFile = "";

	public EditorTextPathPage(FanDoc doc, string planPath)
	{
		_doc = doc;
		Title = "文本路径";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(12, 8, 12, 24) };
		root.Children.Add(new Label { Text = "文本路径（目录里的真实 .txt 文件名）", FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });
		root.Children.Add(_path);

		Grid pick = new Grid { ColumnSpacing = 8 };
		pick.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		pick.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		pick.Add(Big("📁 选目录…", async delegate { await PickDirAsync(); }, false), 0, 0);
		pick.Add(Big("📄 选文件…", async delegate { await PickFileAsync(); }, false), 1, 0);
		root.Children.Add(pick);

		Grid two = new Grid { ColumnSpacing = 10 };
		two.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		two.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		two.Add(Big("相同", async delegate { await SameAsync(); }, true), 0, 0);
		two.Add(Big("不相同", async delegate { await DifferAsync(); }, true), 1, 0);
		root.Children.Add(two);
		root.Children.Add(new Label { Text = "相同 = 所有文本步骤都用选中的那个 txt；不相同 = 从选中文件起按目录真实文件名依次分配（第 1 步→第 1 个…）", FontSize = 11, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap });

		root.Children.Add(Big("② 前缀替换（纯文本）", async delegate { await PrefixAsync(); }, false));

		root.Children.Add(new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 8 },
			Padding = new Thickness(10),
			Margin = new Thickness(0, 4),
			Content = _preview
		});
		root.Children.Add(_status);
		Content = new ScrollView { Content = root };

		try
		{
			string saved = UiState.Get(7, "design.textdir", "");
			if (!string.IsNullOrEmpty(saved)) { _dir = saved; _path.Text = saved; }
		}
		catch { }
	}

	private Button Big(string text, EventHandler click, bool primary)
	{
		Button b = new Button
		{
			Text = text,
			FontSize = 15,
			FontAttributes = primary ? FontAttributes.Bold : FontAttributes.None,
			HeightRequest = primary ? 46 : 40,
			CornerRadius = 10,
			BackgroundColor = primary ? Accent : Colors.White,
			TextColor = primary ? Colors.White : TitleColor
		};
		b.Clicked += click;
		return b;
	}

	private async Task PickDirAsync()
	{
		try
		{
			string dir = await FilesPage.PickFolderAsync(this, "选择 txt 目录");
			if (string.IsNullOrEmpty(dir)) return;
			_dir = dir;
			_selFile = "";
			_path.Text = dir;
			UiState.Set(7, "design.textdir", dir);
			List<string> files = await Task.Run(delegate { return TxtAssign.Scan(dir, "*.txt"); });
			_preview.Text = files.Count == 0 ? "这个目录里没有 .txt" : ("目录里共 " + files.Count + " 个 .txt：" + string.Join("、", files.GetRange(0, Math.Min(8, files.Count)).ConvertAll(Path.GetFileName)));
		}
		catch (Exception ex) { _status.Text = "选目录失败：" + ex.Message; }
	}

	private async Task PickFileAsync()
	{
		try
		{
			string file = await FilesPage.PickAsync(this, "选择 txt 文件", ".txt|.xyk");
			if (string.IsNullOrEmpty(file)) return;
			_selFile = file;
			_dir = Path.GetDirectoryName(file) ?? "";
			_path.Text = file;
			if (_dir.Length > 0) UiState.Set(7, "design.textdir", _dir);
			_preview.Text = "已选文件：" + Path.GetFileName(file) + "\n目录：" + _dir;
		}
		catch (Exception ex) { _status.Text = "选文件失败：" + ex.Message; }
	}

	private List<int> TextSteps()
	{
		List<int> list = new List<int>();
		for (int i = 0; i < _doc.Scheme.StepCount; i++)
		{
			TextSlotInfo t = _doc.TextOf(i);
			if (t != null && !t.IsEmpty) list.Add(i);
		}
		return list;
	}

	private async Task SameAsync()
	{
		if (string.IsNullOrEmpty(_selFile))
		{
			string p = (_path.Text ?? "").Trim();
			if (p.Length > 0 && File.Exists(p)) _selFile = p;
		}
		if (string.IsNullOrEmpty(_selFile)) { _status.Text = "先点「选文件…」选一个 txt（相同 = 所有步骤都用它）。"; return; }
		List<int> steps = TextSteps();
		if (steps.Count == 0) { _status.Text = "这个方案没有带文本参数的步骤。"; return; }
		StringBuilder sb = new StringBuilder();
		sb.Append("将 ").Append(steps.Count).Append(" 个文本步骤都改成 ").Append(Path.GetFileName(_selFile)).Append('\n');
		for (int i = 0; i < Math.Min(5, steps.Count); i++)
			sb.Append("第 ").Append(steps[i] + 1).Append(" 步 → ").Append(Path.GetFileName(_selFile)).Append('\n');
		_preview.Text = sb.ToString();
		if (!await DisplayAlertAsync("相同", sb.ToString(), "确定", "取消")) return;
		Dictionary<int, string> map = new Dictionary<int, string>();
		string rel = XyDirs.ToXyRelative(_selFile);
		foreach (int i in steps)
		{
			TextSlotInfo t = _doc.TextOf(i);
			if (t != null) map[t.Index] = rel;
		}
		Apply(map);
	}

	private async Task DifferAsync()
	{
		string dir = string.IsNullOrEmpty(_selFile) ? _dir : (Path.GetDirectoryName(_selFile) ?? _dir);
		if (string.IsNullOrEmpty(dir)) dir = (_path.Text ?? "").Trim();
		if (dir.Length > 0 && File.Exists(dir)) dir = Path.GetDirectoryName(dir) ?? dir;
		if (string.IsNullOrEmpty(dir)) { _status.Text = "先点「选目录…」或「选文件…」。"; return; }
		List<string> files = null;
		try { files = await Task.Run(delegate { return TxtAssign.Scan(dir, "*.txt"); }); }
		catch (Exception ex) { _status.Text = "读目录失败：" + ex.Message; return; }
		if (files.Count == 0) { _status.Text = "这个目录里没有 .txt"; _preview.Text = "这个目录里没有 .txt"; return; }
		int start = 0;
		if (!string.IsNullOrEmpty(_selFile))
		{
			start = files.FindIndex(x => string.Equals(Path.GetFileName(x), Path.GetFileName(_selFile), StringComparison.OrdinalIgnoreCase));
			if (start < 0) start = 0;
		}
		List<int> steps = TextSteps();
		int need = steps.Count;
		if (need == 0) { _status.Text = "这个方案没有带文本参数的步骤。"; return; }
		if (files.Count - start < need)
		{
			string msg = "目录里只有 " + files.Count + " 个 txt，差 " + (need - (files.Count - start)) + " 个";
			_status.Text = msg;
			_preview.Text = msg;
			return;
		}
		StringBuilder sb = new StringBuilder();
		sb.Append(need).Append(" 个文本步骤依次分配 ").Append(Path.GetFileName(files[start])).Append("…").Append(Path.GetFileName(files[start + need - 1])).Append("（目录里共 ").Append(files.Count).Append(" 个）\n");
		for (int i = 0; i < Math.Min(6, need); i++)
			sb.Append("第 ").Append(steps[i] + 1).Append(" 步 → ").Append(Path.GetFileName(files[start + i])).Append("（目录第 ").Append(start + i + 1).Append(" 个）\n");
		if (need > 6) sb.Append("… 共 ").Append(need).Append(" 步");
		_preview.Text = sb.ToString();
		if (!await DisplayAlertAsync("不相同", sb.ToString(), "确定", "取消")) return;
		Dictionary<int, string> map = new Dictionary<int, string>();
		for (int i = 0; i < need; i++)
		{
			TextSlotInfo t = _doc.TextOf(steps[i]);
			if (t != null) map[t.Index] = XyDirs.ToXyRelative(files[start + i]);
		}
		Apply(map);
	}

	private async Task PrefixAsync()
	{
		string oldPre = await DisplayPromptAsync("前缀替换", "旧前缀", "确定", "取消", "");
		if (string.IsNullOrEmpty(oldPre)) return;
		string newPre = await DisplayPromptAsync("前缀替换", "新前缀", "确定", "取消", "");
		if (newPre == null) return;
		Dictionary<int, string> map = new Dictionary<int, string>();
		StringBuilder sb = new StringBuilder();
		int shown = 0;
		foreach (int i in TextSteps())
		{
			TextSlotInfo t = _doc.TextOf(i);
			if (t == null || t.IsEmpty) continue;
			if (!t.Text.StartsWith(oldPre, StringComparison.OrdinalIgnoreCase)) continue;
			string nt = newPre + t.Text.Substring(oldPre.Length);
			map[t.Index] = nt;
			if (shown < 5) { sb.Append("第 ").Append(i + 1).Append(" 步 → ").Append(Path.GetFileName(nt)).Append('\n'); shown++; }
		}
		_preview.Text = map.Count == 0 ? "没有以「" + oldPre + "」开头的文本" : sb.ToString();
		if (map.Count == 0) return;
		if (!await DisplayAlertAsync("前缀替换", "将改 " + map.Count + " 个文本槽：\n" + sb.ToString(), "确定", "取消")) return;
		Apply(map);
	}

	private void Apply(Dictionary<int, string> map)
	{
		int changed = 0;
		string err = null;
		try { changed = _doc.ApplyTexts(map, out err); }
		catch (Exception ex) { err = ex.Message; }
		_status.Text = err != null ? ("失败：" + err) : ("已改 " + changed + " 个文本槽（内存），回编辑器点「保存 / 另存副本」落盘");
	}
}
