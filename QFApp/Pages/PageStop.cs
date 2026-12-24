using System;
using Microsoft.Maui;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 在「执行」旁边加一个「⏹ 停止」：计算中可点，点了内核下一次 Bump 就退出。
/// </summary>
internal static class PageStop
{
	public static Button Attach(Page page, Grid row)
	{
		if (page == null || row == null) return null;
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button b = new Button
		{
			Text = "⏹",
			FontSize = 16,
			HeightRequest = 38,
			WidthRequest = 56,
			CornerRadius = 10,
			BackgroundColor = Color.FromArgb("#E5484D"),
			TextColor = Colors.White,
			IsEnabled = false,
			IsVisible = false,
			Margin = new Thickness(6, 0, 0, 0),
			VerticalOptions = LayoutOptions.End
		};
		b.Clicked += delegate
		{
			XyProgress.RequestCancel();
			b.Text = "正在停止…";
			b.IsEnabled = false;
		};
		row.Add(b, row.ColumnDefinitions.Count - 1, 0);

		try
		{
			IDispatcherTimer t = page.Dispatcher.CreateTimer();
			t.Interval = TimeSpan.FromMilliseconds(500);
			t.Tick += delegate
			{
				b.IsVisible = XyProgress.Running;
				b.IsEnabled = XyProgress.Running;
			};
			page.Appearing += delegate { t.Start(); };
			page.Disappearing += delegate { t.Stop(); };
		}
		catch
		{
		}
		return b;
	}
}
