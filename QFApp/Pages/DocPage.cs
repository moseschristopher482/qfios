using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services;

using Microsoft.Maui.Storage;

namespace QFApp.Pages;

/// <summary>资料库：导入 txt/md，供 AI 检索（喂资料）。</summary>
public class DocPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F5F6F8");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color Accent = Color.FromArgb("#2F6BFF");

	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 8 };
	private readonly Label _hint = new Label { FontSize = 11, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };

	public DocPage()
	{
		Title = "资料库";
		ToolbarItem close = new ToolbarItem { Text = "返回", Order = ToolbarItemOrder.Primary };
		close.Clicked += async delegate
		{
			try { await Navigation.PopModalAsync(); } catch { }
		};
		ToolbarItems.Add(close);

		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(14) };
		root.Children.Add(new Label
		{
			Text = "资料库",
			FontSize = 16,
			FontAttributes = FontAttributes.Bold,
			TextColor = TitleColor
		});
		_hint.Text = "导入的资料会存在本机。提问时自动检索最相关的几段，拼进上下文——模型不用重新训练，也能用上你的资料。";
		root.Children.Add(_hint);

		Button imp = new Button
		{
			Text = "📎 导入文件（可多选）",
			FontSize = 13,
			HeightRequest = 38,
			CornerRadius = 10,
			BackgroundColor = Accent,
			TextColor = Colors.White
		};
		imp.Clicked += async delegate { await ImportAsync(); };
		root.Children.Add(imp);

		Button paste = new Button
		{
			Text = "✍ 粘贴一段文字",
			FontSize = 13,
			HeightRequest = 38,
			CornerRadius = 10,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		paste.Clicked += async delegate { await PasteAsync(); };
		root.Children.Add(paste);

		root.Children.Add(_list);
		Content = new ScrollView { Content = root };
		Refresh();
	}

	private void Refresh()
	{
		_list.Children.Clear();
		var files = DocStore.Files();
		if (files.Count == 0)
		{
			_list.Children.Add(new Label { Text = "还没有资料。", FontSize = 12, TextColor = SubColor });
			return;
		}
		foreach (string f in files)
		{
			string name = f;
			long kb = 0;
			try { kb = new FileInfo(Path.Combine(DocStore.Dir, name)).Length / 1024; } catch { }

			Border card = new Border
			{
				BackgroundColor = Colors.White,
				Stroke = Color.FromArgb("#E3E9F2"),
				StrokeThickness = 1,
				StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 10 },
				Padding = new Thickness(12, 8)
			};
			Grid g = new Grid { ColumnSpacing = 8 };
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			g.Add(new Label { Text = name + "\n" + kb + " KB", FontSize = 12, TextColor = TitleColor }, 0, 0);
			Button del = new Button
			{
				Text = "删除",
				FontSize = 11,
				WidthRequest = 64,
				HeightRequest = 32,
				CornerRadius = 16,
				BackgroundColor = Color.FromArgb("#FDECEC"),
				TextColor = Color.FromArgb("#C24141")
			};
			del.Clicked += async delegate
			{
				if (!await DisplayAlert("删除资料", "确定删除 " + name + " ？", "删除", "取消")) return;
				DocStore.Delete(name);
				Refresh();
			};
			g.Add(del, 1, 0);
			card.Content = g;
			_list.Children.Add(card);
		}
	}

	private async Task ImportAsync()
	{
		try
		{
			// 多选：一次可以导入多个文件
			var picks = await FilePicker.Default.PickMultipleAsync(new PickOptions { PickerTitle = "选择资料文件（可多选）" });
			if (picks == null) return;
			int ok = 0, skip = 0;
			long chars = 0;
			var sb = new System.Text.StringBuilder();
			foreach (FileResult pick in picks)
			{
				try
				{
					using Stream s = await pick.OpenReadAsync();
					using MemoryStream ms = new MemoryStream();
					await s.CopyToAsync(ms);
					byte[] data = ms.ToArray();
					// 二进制文件（含大量 0 字节）跳过
					int zeros = 0;
					for (int i = 0; i < data.Length && i < 4096; i++) if (data[i] == 0) zeros++;
					if (data.Length > 0 && zeros > 64)
					{
						skip++;
						sb.Append("  跳过（非文本）：").Append(pick.FileName).Append('\n');
						continue;
					}
					string text = DocStore.Decode(data);
					if (text.Length == 0) { skip++; continue; }
					DocStore.Save(pick.FileName, text);
					ok++;
					chars += text.Length;
					sb.Append("  已导入：").Append(pick.FileName).Append("（").Append(text.Length).Append(" 字）\n");
				}
				catch (Exception ex)
				{
					skip++;
					sb.Append("  失败：").Append(pick.FileName).Append(" — ").Append(ex.Message).Append('\n');
				}
			}
			Refresh();
			await DisplayAlert("导入结果",
				"成功 " + ok + " 个，跳过 " + skip + " 个，共 " + chars + " 字\n\n" + sb.ToString(), "好");
		}
		catch (Exception ex)
		{
			await DisplayAlert("导入失败", ex.Message, "好");
		}
	}

	private async Task PasteAsync()
	{
		string name = await DisplayPromptAsync("粘贴资料", "给这段资料起个名字", "确定", "取消", "例如 方案笔记");
		if (string.IsNullOrWhiteSpace(name)) return;
		string text = await DisplayPromptAsync("粘贴资料", "把内容粘进来（太长建议存成 txt 导入）", "保存", "取消", "");
		if (string.IsNullOrWhiteSpace(text)) return;
		DocStore.Save(name, text);
		Refresh();
	}
}
