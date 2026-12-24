using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 「保存公式」的内置目录选择器（只用 App 自己的 XY 目录树，不弹系统 Files，避免沙盒权限/跳转问题）：
///   · ↑ 上一级、点文件夹进入下一级、顶部显示当前相对路径；
///   · 点已有 .txt 直接填入文件名，也可以在下框自己输入新文件名；
///   · 底部「保存到此目录」返回绝对路径，取消返回空串。
/// 默认从 XY\公式库 开始（调用方传入），文件名默认 公式库.txt。
/// </summary>
public sealed class FormulaSavePicker : ContentPage
{
	private static readonly Color Bg = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly TaskCompletionSource<string> _tcs = new TaskCompletionSource<string>();
	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 0 };
	private readonly Label _crumb = new Label { FontSize = 12, TextColor = SubColor, VerticalOptions = LayoutOptions.Center };
	private readonly Entry _name = new Entry { FontSize = 13 };
	private string _rel = "";

	private FormulaSavePicker(string title, string startRel, string defaultName)
	{
		Title = title ?? "保存公式";
		BackgroundColor = Bg;
		_rel = NormalizeRel(startRel);
		_name.Text = string.IsNullOrWhiteSpace(defaultName) ? "公式库.txt" : defaultName.Trim();

		Grid top = new Grid { Padding = new Thickness(10, 8), BackgroundColor = Colors.White, ColumnSpacing = 6 };
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button up = new Button { Text = "↑", FontSize = 18, WidthRequest = 40, HeightRequest = 36, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		up.Clicked += delegate { GoUp(); };
		top.Add(up, 0, 0);
		top.Add(_crumb, 1, 0);
		Button mkdir = new Button { Text = "＋", FontSize = 18, WidthRequest = 40, HeightRequest = 36, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		mkdir.Clicked += async delegate { await NewFolderAsync(); };
		top.Add(mkdir, 2, 0);

		// Grid 三行：面包屑固定、目录列表独立滚动、文件名/按钮固定底部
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
		bottom.Children.Add(new Label { Text = "文件名（可改名，.txt 自动补）", FontSize = 11, TextColor = SubColor });
		bottom.Children.Add(_name);
		Grid btns = new Grid { ColumnSpacing = 8 };
		btns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		btns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button save = new Button
		{
			Text = "保存到此目录",
			FontSize = 14,
			HeightRequest = 40,
			CornerRadius = 10,
			BackgroundColor = Color.FromArgb("#2F6BFF"),
			TextColor = Colors.White
		};
		save.Clicked += async delegate { await FinishAsync(); };
		btns.Add(save, 0, 0);
		Button cancel = new Button
		{
			Text = "取消",
			FontSize = 14,
			HeightRequest = 40,
			CornerRadius = 10,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		cancel.Clicked += async delegate
		{
			_tcs.TrySetResult("");
			await Navigation.PopAsync();
		};
		btns.Add(cancel, 1, 0);
		bottom.Children.Add(btns);
		root.Add(bottom, 0, 2);
		Content = root;
		Refresh();
	}

	/// <summary>在当前目录下新建文件夹（保存公式时也能先建目录）。</summary>
	private async Task NewFolderAsync()
	{
		string name = await DisplayPromptAsync("新建文件夹", "在 " + (string.IsNullOrEmpty(_rel) ? "XY" : "XY / " + _rel.Replace(Path.DirectorySeparatorChar, '/')) + " 下创建：", "创建", "取消", "文件夹名", maxLength: 60);
		if (string.IsNullOrWhiteSpace(name)) return;
		name = name.Trim();
		foreach (char c in Path.GetInvalidFileNameChars()) if (name.IndexOf(c) >= 0) { await DisplayAlert("名称不合法", "不能包含：" + c, "好"); return; }
		try
		{
			string dir = Path.Combine(string.IsNullOrEmpty(_rel) ? Root : Path.Combine(Root, _rel), name);
			Directory.CreateDirectory(dir);
			Refresh();
		}
		catch (Exception ex)
		{
			await DisplayAlert("新建失败", ex.Message, "好");
		}
	}

	public static async Task<string> PickAsync(Page host, string startRel, string defaultName)
	{
		if (host == null) return "";
		FormulaSavePicker page = new FormulaSavePicker("保存公式到…", startRel, defaultName);
		await host.Navigation.PushAsync(page);
		return await page._tcs.Task;
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		_tcs.TrySetResult("");   // 返回键离开 = 取消
	}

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

	private void GoUp()
	{
		int i = _rel.LastIndexOf(Path.DirectorySeparatorChar);
		_rel = i > 0 ? _rel.Substring(0, i) : "";
		Refresh();
	}

	private string Root
	{
		get
		{
			XyDirs.Ensure();
			return XyDirs.Root;
		}
	}

	private void Refresh()
	{
		_list.Children.Clear();
		string cur = string.IsNullOrEmpty(_rel) ? Root : Path.Combine(Root, _rel);
		_crumb.Text = "XY" + (string.IsNullOrEmpty(_rel) ? "" : " / " + _rel.Replace(Path.DirectorySeparatorChar, '/'));
		try
		{
			if (!Directory.Exists(cur)) Directory.CreateDirectory(cur);
			List<string> dirs = new List<string>(Directory.GetDirectories(cur));
			dirs.Sort(StringComparer.OrdinalIgnoreCase);
			string[] files = Directory.GetFiles(cur, "*.txt");
			Array.Sort(files, StringComparer.OrdinalIgnoreCase);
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
			foreach (string f in files)
			{
				string file = f;
				FileInfo fi = new FileInfo(f);
				string size = fi.Length >= 1024 ? (fi.Length / 1024.0).ToString("0.0") + " KB" : fi.Length + " B";
				_list.Children.Add(Row("📄", Path.GetFileName(f), size, delegate { _name.Text = Path.GetFileName(file); }));
			}
			if (dirs.Count == 0 && files.Length == 0)
				_list.Children.Add(new Label { Text = "这个目录还是空的：可新建文件名直接保存。", FontSize = 12, TextColor = SubColor, Margin = new Thickness(16) });
		}
		catch (Exception ex)
		{
			_list.Children.Add(new Label { Text = "读取失败：" + ex.Message, FontSize = 12, TextColor = SubColor, Margin = new Thickness(16) });
		}
	}

	private async Task FinishAsync()
	{
		string name = (_name.Text ?? "").Trim();
		if (name.Length == 0)
		{
			await DisplayAlert("文件名不能为空", "填一个文件名，或点上面已有的 .txt。", "好");
			return;
		}
		foreach (char c in Path.GetInvalidFileNameChars())
		{
			if (name.IndexOf(c) >= 0)
			{
				await DisplayAlert("文件名不合法", "文件名里不能有：" + c, "好");
				return;
			}
		}
		if (!name.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)) name += ".txt";
		string dir = string.IsNullOrEmpty(_rel) ? Root : Path.Combine(Root, _rel);
		try
		{
			if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
		}
		catch (Exception ex)
		{
			await DisplayAlert("目录不可写", ex.Message, "好");
			return;
		}
		_tcs.TrySetResult(Path.Combine(dir, name));
		await Navigation.PopAsync();
	}

	private View Row(string icon, string name, string size, Action onTap)
	{
		Grid row = new Grid { Padding = new Thickness(14, 10), BackgroundColor = Colors.White, ColumnSpacing = 10 };
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		row.Add(new Label { Text = icon, FontSize = 18, VerticalOptions = LayoutOptions.Center }, 0, 0);
		VerticalStackLayout texts = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
		texts.Children.Add(new Label { Text = name, FontSize = 15, TextColor = TitleColor, LineBreakMode = LineBreakMode.MiddleTruncation });
		if (!string.IsNullOrEmpty(size)) texts.Children.Add(new Label { Text = size, FontSize = 11, TextColor = SubColor });
		row.Add(texts, 1, 0);
		Border b = new Border
		{
			StrokeThickness = 0,
			StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 0 },
			Content = row
		};
		TapGestureRecognizer tap = new TapGestureRecognizer();
		tap.Tapped += delegate { onTap(); };
		b.GestureRecognizers.Add(tap);
		return b;
	}
}
