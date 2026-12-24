using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;
using Path = System.IO.Path;

namespace QFApp.Pages;

/// <summary>
/// 设计页「选择文件」的小窗口（约 480×560，可拖动/关闭）：
/// 文件浏览器 + 两个大按钮「相同」（所有文本步骤用同一个文件）/「不相同」（按序号依次分配不同 txt）；
/// 双击文件 = 仅改当前步骤；记住目录（UiState design.textdir）；确认前预览，写内存，回设计页保存修改才落盘。
/// </summary>
public class PlanFilePickerPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#EEF2F6");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color Accent = Color.FromArgb("#2F6BFF");

	private readonly List<TextStep> _steps;
	private readonly int _currentStep;
	private readonly Action<int, string> _apply;
	private string _dir = "";
	private string _selectedRel = "";

	private readonly Label _pathLabel = new Label { FontSize = 11, TextColor = TitleColor, LineBreakMode = LineBreakMode.TailTruncation, VerticalOptions = LayoutOptions.Center };
	private readonly VerticalStackLayout _filesHost = new VerticalStackLayout { Spacing = 2 };
	private readonly Label _hint = new Label { FontSize = 10.5F, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
	private readonly CheckBox _remember = new CheckBox { IsChecked = true };
	private readonly Border _card;
	private readonly List<PickEntry> _entries = new List<PickEntry>();
	private int _shownCount;
	private Button _sameBtn, _differBtn;

	private sealed class PickEntry { public string Rel = ""; public bool IsDir; public string Label = ""; }

	private sealed class TextStep
	{
		public int Step;
		public string Text = "";
	}

	public PlanFilePickerPage(IList<KeyValuePair<int, string>> steps, int currentStep, string startDir, Action<int, string> apply)
	{
		_steps = new List<TextStep>();
		if (steps != null) foreach (KeyValuePair<int, string> kv in steps) _steps.Add(new TextStep { Step = kv.Key, Text = kv.Value ?? "" });
		_currentStep = currentStep;
		_apply = apply;
		Title = "选择文件";
		BackgroundColor = Color.FromArgb("#80000000");

		_card = new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 14 },
			WidthRequest = 480,
			HeightRequest = 560,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center,
			Padding = new Thickness(0)
		};

		Grid root = new Grid { RowSpacing = 0 };
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		// 标题 + 关闭
		Grid head = new Grid { ColumnSpacing = 6, Padding = new Thickness(12, 10, 10, 4) };
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.Add(new Label { Text = "选择文件", FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = TitleColor }, 0, 0);
		Button close = Btn("✕", delegate { _ = Navigation.PopModalAsync(); });
		close.WidthRequest = 32;
		head.Add(close, 1, 0);
		root.Add(head, 0, 0);

		// 路径栏
		Grid bar = new Grid { ColumnSpacing = 6, Padding = new Thickness(12, 2, 12, 6) };
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		bar.Add(Btn("⬆", delegate { _ = UpAsync(); }), 0, 0);
		bar.Add(_pathLabel, 1, 0);
		bar.Add(Btn("⟳", delegate { _ = LoadAsync(_dir); }), 2, 0);
		root.Add(bar, 0, 1);

		root.Add(new ScrollView { Content = _filesHost }, 0, 2);

		// 底部：两个大按钮（并排等宽）+ 小字提示 + 记住目录
		VerticalStackLayout bottom = new VerticalStackLayout { Spacing = 6, Padding = new Thickness(12, 6, 12, 10) };
		Grid two = new Grid { ColumnSpacing = 10 };
		two.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		two.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		_sameBtn = BigBtn("相同", async delegate { await ConfirmAsync(true); });
		_differBtn = BigBtn("不相同", async delegate { await ConfirmAsync(false); });
		_differBtn.BackgroundColor = Accent;
		_differBtn.TextColor = Colors.White;
		two.Add(_sameBtn, 0, 0);
		two.Add(_differBtn, 1, 0);
		bottom.Children.Add(_hint);
		bottom.Children.Add(two);
		bottom.Children.Add(new Label { Text = "只改当前步骤：直接双击文件即可", FontSize = 10.5F, TextColor = SubColor });
		HorizontalStackLayout rem = new HorizontalStackLayout { Spacing = 6 };
		rem.Children.Add(_remember);
		rem.Children.Add(new Label { Text = "记住这个目录", FontSize = 11, TextColor = SubColor, VerticalOptions = LayoutOptions.Center });
		bottom.Children.Add(rem);
		root.Add(bottom, 0, 3);

		_card.Content = root;

		// 拖动
		PanGestureRecognizer pan = new PanGestureRecognizer();
		double ox = 0, oy = 0;
		pan.PanUpdated += delegate (object s, PanUpdatedEventArgs e)
		{
			try
			{
				if (e.StatusType == GestureStatus.Started) { ox = _card.TranslationX; oy = _card.TranslationY; }
				else if (e.StatusType == GestureStatus.Running) { _card.TranslationX = ox + e.TotalX; _card.TranslationY = oy + e.TotalY; }
			}
			catch { }
		};
		_card.GestureRecognizers.Add(pan);

		Content = new Grid { Children = { _card } };
		_ = LoadAsync(string.IsNullOrEmpty(startDir) ? "" : startDir);
	}

	private Button Btn(string text, EventHandler click)
	{
		Button b = new Button
		{
			Text = text,
			FontSize = 12,
			HeightRequest = 32,
			CornerRadius = 8,
			Padding = new Thickness(10, 0),
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		b.Clicked += click;
		return b;
	}

	private Button BigBtn(string text, EventHandler click)
	{
		Button b = new Button
		{
			Text = text,
			FontSize = 15,
			FontAttributes = FontAttributes.Bold,
			HeightRequest = 46,
			CornerRadius = 10,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		b.Clicked += click;
		return b;
	}

	private string RootDir { get { try { return XyDirs.PlanDir; } catch { return ""; } } }

	private async Task UpAsync()
	{
		if (string.IsNullOrEmpty(_dir)) return;
		string d = _dir;
		int i = d.TrimEnd('/', '\\').LastIndexOfAny(new[] { '/', '\\' });
		await LoadAsync(i < 0 ? "" : d.Substring(0, i));
	}

	private async Task LoadAsync(string rel)
	{
		_dir = (rel ?? "").TrimStart('/', '\\');
		_pathLabel.Text = "当前目录：" + (string.IsNullOrEmpty(_dir) ? "方案组" : _dir);
		_filesHost.Children.Clear();
		_entries.Clear();
		_shownCount = 0;
		string abs = Path.Combine(RootDir, _dir);
		List<string> dirs = new List<string>();
		List<string> files = new List<string>();
		try
		{
			await Task.Run(delegate
			{
				try
				{
					if (Directory.Exists(abs))
					{
						dirs.AddRange(Directory.GetDirectories(abs));
						// 方案编辑器要能看到 .fan；文本参数用 .txt/.xyk
						files.AddRange(Directory.GetFiles(abs, "*.fan"));
						files.AddRange(Directory.GetFiles(abs, "*.txt"));
						files.AddRange(Directory.GetFiles(abs, "*.xyk"));
					}
				}
				catch { }
			});
		}
		catch { }
		dirs.Sort(StringComparer.OrdinalIgnoreCase);
		files.Sort(NaturalCompare);
		foreach (string d in dirs)
		{
			string name = Path.GetFileName(d);
			_entries.Add(new PickEntry
			{
				Rel = string.IsNullOrEmpty(_dir) ? name : Path.Combine(_dir, name),
				IsDir = true,
				Label = "📁 " + name
			});
		}
		foreach (string f in files)
		{
			string name = Path.GetFileName(f);
			long size = 0;
			try { size = new FileInfo(f).Length; } catch { }
			string kb = size >= 1024 ? (size / 1024) + " KB" : size + " B";
			_entries.Add(new PickEntry
			{
				Rel = string.IsNullOrEmpty(_dir) ? name : Path.Combine(_dir, name),
				IsDir = false,
				Label = "📄 " + name + "    " + kb
			});
		}
		RenderEntries();
		_hint.Text = "本方案文本步骤 " + _steps.Count + " 个；选中文件后点「相同」或「不相同」";
		UpdatePickButtons();
	}

	/// <summary>先列 200 项 + 「加载更多」，避免根目录几千项一次渲染。</summary>
	private void RenderEntries()
	{
		if (_filesHost == null) return;
		_filesHost.Children.Clear();
		_shownCount = Math.Min(200, _entries.Count);
		for (int i = 0; i < _shownCount; i++)
		{
			PickEntry e = _entries[i];
			_filesHost.Children.Add(Row(e.Label, e.Rel, !e.IsDir));
		}
		if (_entries.Count > _shownCount)
		{
			Button more = Btn("加载更多（已显示 " + _shownCount + " / 共 " + _entries.Count + " 项）", delegate
			{
				_shownCount = Math.Min(_shownCount + 200, _entries.Count);
				RenderEntries();
			});
			_filesHost.Children.Add(more);
		}
		if (_entries.Count == 0)
			_filesHost.Children.Add(new Label { Text = "这个目录是空的（列 .fan / .txt / .xyk）", FontSize = 12, TextColor = SubColor, Margin = new Thickness(12) });
	}

	private void UpdatePickButtons()
	{
		try
		{
			bool has = !string.IsNullOrEmpty(_selectedRel);
			if (_sameBtn != null) _sameBtn.IsEnabled = has;
			if (_differBtn != null) _differBtn.IsEnabled = has;
		}
		catch { }
	}

	private View Row(string text, string rel, bool isFile)
	{
		Border row = new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			HeightRequest = 40,
			Padding = new Thickness(12, 0),
			Margin = new Thickness(8, 1)
		};
		Label lb = new Label { Text = text, FontSize = 14, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center, LineBreakMode = LineBreakMode.TailTruncation };
		row.Content = lb;
		TapGestureRecognizer single = new TapGestureRecognizer();
		single.Tapped += delegate
		{
			if (isFile) SelectFile(rel, row);
			else _ = LoadAsync(rel);
		};
		row.GestureRecognizers.Add(single);
		if (isFile)
		{
			TapGestureRecognizer dbl = new TapGestureRecognizer { NumberOfTapsRequired = 2 };
			dbl.Tapped += async delegate { await ApplyCurrentOnlyAsync(rel); };
			row.GestureRecognizers.Add(dbl);
		}
		return row;
	}

	private Border _selRow;

	private void SelectFile(string rel, Border row)
	{
		_selectedRel = rel;
		if (_selRow != null) _selRow.BackgroundColor = Colors.White;
		_selRow = row;
		row.BackgroundColor = Color.FromArgb("#EAF1FF");
		UpdatePickButtons();
		_pathLabel.Text = "已选：" + rel;
	}

	private static int NaturalCompare(string a, string b)
	{
		try
		{
			System.Text.RegularExpressions.Match ma = System.Text.RegularExpressions.Regex.Match(Path.GetFileName(a), "\\d+");
			System.Text.RegularExpressions.Match mb = System.Text.RegularExpressions.Regex.Match(Path.GetFileName(b), "\\d+");
			if (ma.Success && mb.Success)
			{
				long x = long.Parse(ma.Value), y = long.Parse(mb.Value);
				if (x != y) return x.CompareTo(y);
			}
			return string.CompareOrdinal(Path.GetFileName(a), Path.GetFileName(b));
		}
		catch { return string.CompareOrdinal(a, b); }
	}

	private async Task ApplyCurrentOnlyAsync(string rel)
	{
		try
		{
			if (_steps.Count == 0) { await DisplayAlertAsync("选择文件", "这个方案没有带文本参数的步骤。", "好"); return; }
			_apply?.Invoke(_currentStep, rel);
			if (_remember.IsChecked == true) { try { UiState.Set(7, "design.textdir", _dir); } catch { } }
			await DisplayAlertAsync("已修改", "只改第 " + (_currentStep + 1) + " 步 → " + Path.GetFileName(rel), "好");
			await Navigation.PopModalAsync();
		}
		catch (Exception ex) { await DisplayAlertAsync("选择文件", ex.Message, "好"); }
	}

	private List<KeyValuePair<int, string>> PlanSame(out string err)
	{
		err = "";
		List<KeyValuePair<int, string>> plan = new List<KeyValuePair<int, string>>();
		if (string.IsNullOrEmpty(_selectedRel)) { err = "先选中一个文件。"; return plan; }
		foreach (TextStep s in _steps) plan.Add(new KeyValuePair<int, string>(s.Step, _selectedRel));
		return plan;
	}

	private List<KeyValuePair<int, string>> PlanDiffer(out string err, out int totalTxt)
	{
		err = "";
		totalTxt = 0;
		List<KeyValuePair<int, string>> plan = new List<KeyValuePair<int, string>>();
		if (_steps.Count == 0) { err = "这个方案没有带文本参数的步骤。"; return plan; }
		try
		{
			string absDir = string.IsNullOrEmpty(_selectedRel) ? Path.Combine(RootDir, _dir) : Path.GetDirectoryName(Path.Combine(RootDir, _selectedRel));
			if (string.IsNullOrEmpty(absDir)) absDir = RootDir;
			List<string> files = new List<string>(Directory.GetFiles(absDir, "*.txt"));
			files.Sort(NaturalCompare);
			totalTxt = files.Count;
			int start = 0;
			if (!string.IsNullOrEmpty(_selectedRel))
			{
				int at = files.FindIndex(x => string.Equals(Path.GetFileName(x), Path.GetFileName(_selectedRel), StringComparison.OrdinalIgnoreCase));
				if (at >= 0) start = at;
			}
			int need = _steps.Count;
			if (files.Count - start < need)
			{
				err = "目录里只有 " + totalTxt + " 个 txt，差 " + (need - (files.Count - start)) + " 个";
				return plan;
			}
			for (int i = 0; i < need; i++)
				plan.Add(new KeyValuePair<int, string>(_steps[i].Step, XyDirs.ToXyRelative(files[start + i])));
		}
		catch (Exception ex) { err = ex.Message; }
		return plan;
	}

	private async Task ConfirmAsync(bool same)
	{
		string err;
		List<KeyValuePair<int, string>> plan;
		string head;
		if (same)
		{
			plan = PlanSame(out err);
			if (err.Length > 0) { await DisplayAlertAsync("相同", err, "好"); return; }
			head = "将 " + plan.Count + " 个文本步骤都改成 " + Path.GetFileName(_selectedRel);
		}
		else
		{
			int total;
			plan = PlanDiffer(out err, out total);
			if (err.Length > 0) { await DisplayAlertAsync("不相同", err, "好"); return; }
			head = plan.Count + " 个文本步骤依次分配 " + Path.GetFileName(plan[0].Value) + "…" + Path.GetFileName(plan[plan.Count - 1].Value) + "（目录里共 " + total + " 个）";
		}
		if (plan.Count == 0) { await DisplayAlertAsync("选择文件", "没有要改的步骤。", "好"); return; }
		StringBuilder sb = new StringBuilder();
		sb.Append(head).Append('\n');
		for (int i = 0; i < Math.Min(5, plan.Count); i++)
			sb.Append("第 ").Append(plan[i].Key + 1).Append(" 步 → ").Append(Path.GetFileName(plan[i].Value)).Append('\n');
		if (plan.Count > 5) sb.Append("…（共 ").Append(plan.Count).Append(" 条）");
		if (!await DisplayAlertAsync("确认修改", sb.ToString(), "确定", "取消")) return;
		try
		{
			foreach (KeyValuePair<int, string> kv in plan) _apply?.Invoke(kv.Key, kv.Value);
			if (_remember.IsChecked == true) { try { UiState.Set(7, "design.textdir", _dir); } catch { } }
			await Navigation.PopModalAsync();
		}
		catch (Exception ex) { await DisplayAlertAsync("选择文件", ex.Message, "好"); }
	}
}
