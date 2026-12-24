using System;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>主题配色：选一个主色，立即重建主界面生效，并记住选择。</summary>
public class ThemePage : ContentPage
{
	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(16, 8) };

	public ThemePage()
	{
		Title = "主题外观";
		BackgroundColor = Theme.PageBackground;
		Content = new ScrollView { Content = _list };
		BuildRows();
	}

	private void BuildRows()
	{
		_list.Children.Clear();
		_list.Children.Add(new Label
		{
			Text = "选择一个界面主色（按钮、标题、筛选项会跟着变色）",
			FontSize = 12,
			TextColor = Theme.SubText,
			Margin = new Thickness(0, 0, 0, 6)
		});
		foreach (var p in Theme.Presets)
		{
			bool current = p.Key == Theme.CurrentTheme;
			var color = Color.FromArgb(p.Hex);
			Grid row = new Grid { ColumnSpacing = 10, Padding = new Thickness(12, 10) };
			row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			Border dot = new Border
			{
				BackgroundColor = color,
				StrokeThickness = 0,
				StrokeShape = new RoundRectangle { CornerRadius = 12 },
				WidthRequest = 26,
				HeightRequest = 26,
				VerticalOptions = LayoutOptions.Center
			};
			row.Add(dot, 0, 0);
			row.Add(new Label
			{
				Text = p.Name + "  " + p.Hex,
				FontSize = 14,
				TextColor = Theme.TitleText,
				VerticalOptions = LayoutOptions.Center
			}, 1, 0);
			if (current)
				row.Add(new Label { Text = "✓ 当前", FontSize = 12, TextColor = Theme.Success, VerticalOptions = LayoutOptions.Center }, 2, 0);
			Border card = new Border
			{
				BackgroundColor = Theme.CardBackground,
				Stroke = Theme.CardStroke,
				StrokeThickness = 1,
				StrokeShape = new RoundRectangle { CornerRadius = Theme.RadiusCard },
				Content = row
			};
			string key = p.Key;
			TapGestureRecognizer tap = new TapGestureRecognizer();
			tap.Tapped += async delegate { await ApplyAsync(key); };
			card.GestureRecognizers.Add(tap);
			_list.Children.Add(card);
		}
	}

	private async Task ApplyAsync(string key)
	{
		try
		{
			Microsoft.Maui.Storage.Preferences.Set("ui_theme", key);
		}
		catch { }
		BuildRows();
		await DisplayAlertAsync("主题", "已切换，重开 App 后全部页面生效。", "好");
		try
		{
			var win = Application.Current != null && Application.Current.Windows.Count > 0 ? Application.Current.Windows[0] : null;
			if (win != null) win.Page = new MainTabs();
		}
		catch { }
	}
}
