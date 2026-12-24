using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace QFApp.Pages;

/// <summary>
/// 结果「选择复制」页：只读 Editor，可以像文本一样自由选中一段再复制/分享。
/// </summary>
public class SelectCopyPage : ContentPage
{
	public SelectCopyPage(string title, string text)
	{
		Title = "选择复制";
		BackgroundColor = Color.FromArgb("#F3F5F7");

		Editor editor = new Editor
		{
			Text = text ?? "",
			IsReadOnly = true,
			FontFamily = "Menlo",
			FontSize = 12,
			BackgroundColor = Colors.White,
			AutoSize = EditorAutoSizeOption.Disabled,
			VerticalOptions = LayoutOptions.Fill,
			HorizontalOptions = LayoutOptions.Fill
		};

		Button copy = new Button
		{
			Text = "📋 复制全部",
			FontSize = 13,
			HeightRequest = 38,
			CornerRadius = 10,
			BackgroundColor = Color.FromArgb("#2F6BFF"),
			TextColor = Colors.White
		};
		copy.Clicked += async delegate
		{
			try
			{
				await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(editor.Text ?? "");
				await DisplayAlert("已复制", "全文已复制到剪贴板。", "好");
			}
			catch (Exception ex)
			{
				await DisplayAlert("复制失败", ex.Message, "好");
			}
		};

		Button share = new Button
		{
			Text = "📤 分享",
			FontSize = 13,
			HeightRequest = 38,
			CornerRadius = 10,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = Color.FromArgb("#1F2A36")
		};
		share.Clicked += async delegate
		{
			try
			{
				await Microsoft.Maui.ApplicationModel.DataTransfer.Share.Default.RequestAsync(
					new Microsoft.Maui.ApplicationModel.DataTransfer.ShareTextRequest { Text = editor.Text ?? "", Title = title ?? "结果" });
			}
			catch (Exception ex)
			{
				await DisplayAlert("分享失败", ex.Message, "好");
			}
		};

		HorizontalStackLayout bar = new HorizontalStackLayout { Spacing = 8, Padding = new Thickness(12, 8) };
		bar.Children.Add(copy);
		bar.Children.Add(share);

		Grid root = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Star }
			}
		};
		root.Add(new Label
		{
			Text = (title ?? "结果") + "（长按可选中一段复制）",
			FontSize = 12,
			TextColor = Color.FromArgb("#8A97A5"),
			Margin = new Thickness(14, 10, 14, 0)
		}, 0, 0);
		root.Add(new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 },
			Padding = 8,
			Margin = new Thickness(12, 8),
			Content = editor
		}, 0, 1);
		Content = root;
	}
}
