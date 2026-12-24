using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>App 自带的文件选择窗口（照原版「文件」对话框）：面包屑 + 文件夹/文件列表 + 大小。</summary>
public class FolderPickerPage : ContentPage
{
	private static readonly Color Bg = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 0 };
	private readonly Label _crumb = new Label { FontSize = 12, TextColor = SubColor, VerticalOptions = LayoutOptions.Center };
	private readonly TaskCompletionSource<string> _tcs = new TaskCompletionSource<string>();
	private string _rel = "";

	private FolderPickerPage(string title)
	{
		Title = title ?? "选择文件";
		BackgroundColor = Bg;

		Grid top = new Grid { Padding = new Thickness(12, 10), BackgroundColor = Colors.White };
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button up = new Button { Text = "↑", FontSize = 18, WidthRequest = 40, HeightRequest = 36, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		up.Clicked += delegate { GoUp(); };
		top.Add(up, 0, 0);
		top.Add(_crumb, 1, 0);
		Button mkdir = new Button { Text = "＋", FontSize = 18, WidthRequest = 40, HeightRequest = 36, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		mkdir.Clicked += async delegate { await NewFolderAsync(); };
		top.Add(mkdir, 2, 0);
		Button refresh = new Button { Text = "⟳", FontSize = 16, WidthRequest = 40, HeightRequest = 36, Padding = new Thickness(0), BackgroundColor = Colors.Transparent, TextColor = TitleColor };
		refresh.Clicked += delegate { Refresh(); };
		top.Add(refresh, 3, 0);

		// 用 Grid（行0 Auto / 行1 Star）而不是 VerticalStackLayout：
		// 放进 Stack 里 ScrollView 会拿到无限高、永远不滚，列表就「堆死、滑不动」。
		Grid root = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Star }
			}
		};
		root.Add(top, 0, 0);
		root.Add(new ScrollView { Content = _list }, 0, 1);
		Content = root;
		Refresh();
	}

	/// <summary>在当前目录下新建文件夹（App 自带目录树，不用系统文件 App）。</summary>
	private async Task NewFolderAsync()
	{
		string name = await DisplayPromptAsync("新建文件夹", "在 " + (string.IsNullOrEmpty(_rel) ? "XY" : "XY / " + _rel.Replace(Path.DirectorySeparatorChar, '/')) + " 下创建：", "创建", "取消", "文件夹名", maxLength: 60);
		if (string.IsNullOrWhiteSpace(name)) return;
		name = name.Trim();
		foreach (char c in Path.GetInvalidFileNameChars()) if (name.IndexOf(c) >= 0) { await DisplayAlert("名称不合法", "不能包含：" + c, "好"); return; }
		try
		{
			string dir = Path.Combine(string.IsNullOrEmpty(_rel) ? XyDirs.Root : Path.Combine(XyDirs.Root, _rel), name);
			Directory.CreateDirectory(dir);
			Refresh();
		}
		catch (Exception ex)
		{
			await DisplayAlert("新建失败", ex.Message, "好");
		}
	}

	public static async Task<string> PickAsync(Page from, string title)
	{
		FolderPickerPage page = new FolderPickerPage(title);
		await from.Navigation.PushAsync(page);
		return await page._tcs.Task;
	}

	private void GoUp()
	{
		int i = _rel.LastIndexOf(Path.DirectorySeparatorChar);
		_rel = i > 0 ? _rel.Substring(0, i) : "";
		Refresh();
	}

	private void Refresh()
	{
		_list.Children.Clear();
		_crumb.Text = string.IsNullOrEmpty(_rel) ? "XY（App 数据目录）" : "XY / " + _rel.Replace(Path.DirectorySeparatorChar, '/');
		string dir = string.IsNullOrEmpty(_rel) ? XyDirs.Root : Path.Combine(XyDirs.Root, _rel);
		try
		{
			if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
			List<string> dirs = new List<string>(Directory.GetDirectories(dir));
			dirs.Sort(StringComparer.OrdinalIgnoreCase);
			string[] files = Directory.GetFiles(dir);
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
				string ext = Path.GetExtension(f).ToLowerInvariant();
				if (ext != ".txt" && ext != ".xyk" && ext.Length != 0) continue;
				string file = f;
				FileInfo fi = new FileInfo(f);
				string size = fi.Length >= 1024 ? (fi.Length / 1024.0).ToString("0.0") + " KB" : fi.Length + " B";
				_list.Children.Add(Row("📄", Path.GetFileName(f), size, delegate
				{
					_tcs.TrySetResult(file);
					_ = Navigation.PopAsync();
				}));
			}
			if (dirs.Count == 0 && files.Length == 0)
			{
				_list.Children.Add(new Label { Text = "这个目录是空的。", FontSize = 12, TextColor = SubColor, Margin = new Thickness(16) });
			}
		}
		catch (Exception ex)
		{
			_list.Children.Add(new Label { Text = "读取失败：" + ex.Message, FontSize = 12, TextColor = SubColor, Margin = new Thickness(16) });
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
		texts.Children.Add(new Label { Text = name, FontSize = 15, TextColor = TitleColor, LineBreakMode = LineBreakMode.MiddleTruncation });
		if (!string.IsNullOrEmpty(size)) texts.Children.Add(new Label { Text = size, FontSize = 11, TextColor = SubColor });
		row.Add(texts, 1, 0);
		row.Add(new Label { Text = "›", FontSize = 18, TextColor = SubColor, VerticalOptions = LayoutOptions.Center }, 2, 0);
		TapGestureRecognizer tap = new TapGestureRecognizer();
		tap.Tapped += delegate { onTap(); };
		row.GestureRecognizers.Add(tap);
		Border b = new Border { StrokeThickness = 0, StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 0 }, Content = row };
		return b;
	}
}
