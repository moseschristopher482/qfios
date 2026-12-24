using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;

namespace QFApp.Services
{
	/// <summary>顶部选择弹层：卡片贴屏幕上方（不是底部 ActionSheet），点遮罩/取消关闭。</summary>
	public static class TopChoose
	{
		public static Task<string> ShowAsync(Page host, string title, IList<string> options, int selected)
		{
			TaskCompletionSource<string> tcs = new TaskCompletionSource<string>();
			ContentPage page = new ContentPage { BackgroundColor = Color.FromArgb("#66000000") };

			VerticalStackLayout list = new VerticalStackLayout { Spacing = 2, Padding = new Thickness(8) };
			for (int i = 0; i < (options == null ? 0 : options.Count); i++)
			{
				string text = options[i] ?? "";
				bool sel = i == selected;
				Button b = new Button
				{
					Text = text,
					FontSize = 15,
					HeightRequest = 44,
					CornerRadius = 8,
					HorizontalOptions = LayoutOptions.Fill,
					BackgroundColor = sel ? Color.FromArgb("#EAF1FF") : Colors.White,
					TextColor = sel ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#1F2A36")
				};
				int idx = i;
				b.Clicked += async delegate
				{
					tcs.TrySetResult(text);
					try { await page.Navigation.PopModalAsync(false); } catch { }
				};
				list.Children.Add(b);
			}
			Button cancel = new Button
			{
				Text = "取消",
				FontSize = 14,
				HeightRequest = 42,
				CornerRadius = 8,
				BackgroundColor = Color.FromArgb("#EEF2F6"),
				TextColor = Color.FromArgb("#1F2A36")
			};
			cancel.Clicked += async delegate
			{
				tcs.TrySetResult(null);
				try { await page.Navigation.PopModalAsync(false); } catch { }
			};
			list.Children.Add(cancel);

			ScrollView scroll = new() { Content = list, MaximumHeightRequest = 520 };
			Border card = new()
			{
				BackgroundColor = Color.FromArgb("#F7F9FC"),
				StrokeThickness = 0,
				StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 },
				Margin = new Thickness(0, 60, 0, 0),          // 顶部 60，贴上方
				HorizontalOptions = LayoutOptions.Center,
				WidthRequest = 340,                           // 92% 屏宽近似
				MaximumHeightRequest = 520,                   // 55% 屏高近似
				Padding = new Thickness(10),
				Content = new VerticalStackLayout
				{
					Spacing = 8,
					Children =
					{
						new Label { Text = title, FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1F2A36"), Margin = new Thickness(4, 0, 0, 2) },
						scroll
					}
				}
			};

			Grid root = new() { VerticalOptions = LayoutOptions.Fill };
			root.Add(card);
			TapGestureRecognizer bg = new();
			bg.Tapped += async delegate
			{
				tcs.TrySetResult(null);
				try { await page.Navigation.PopModalAsync(false); } catch { }
			};
			root.GestureRecognizers.Add(bg);
			page.Content = root;
			_ = host.Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(page));
			return tcs.Task;
		}
	}
}
