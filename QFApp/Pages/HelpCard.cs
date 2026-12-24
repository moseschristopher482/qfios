using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 「官方说明」折叠卡 —— 直接显示 APK 自带帮助原文（assets/help/windowN.txt，
/// 由 Services/WindowHelp.cs 读 Resources\Raw\qf\help\windowN.txt 并清洗成手机可读）。
///
/// 默认只占一行「📖 官方说明 · 点开」，点一下展开全文、再点收起；
/// 展开状态记在 UiState（ui.window{N}.helpOpen），下次进页面还是上次的状态。
/// 窗口没有帮助文件时 Build 返回 null，调用方跳过即可。
/// </summary>
internal static class HelpCard
{
	/// <summary>展开状态在 UiState 里的键名（完整键 = ui.window{N}.helpOpen）。</summary>
	public const string OpenKey = "helpOpen";

	public static View Build(int windowNo)
	{
		// 用户要求：界面上不再显示「功能注解 / 官方说明 / 帮助卡」（帮助原文文件保留在
		// Resources\Raw\qf\help\windowN.txt，需要时仍可查；这里只是不渲染）。
		return null;
	}

	private static View BuildLegacy(int windowNo)
	{
		string text = WindowHelp.Of(windowNo);
		if (string.IsNullOrEmpty(text)) return null;

		bool open = UiState.Get(windowNo, OpenKey, false);

		Label head = new Label
		{
			Text = HeadText(open),
			FontSize = 11,
			TextColor = Color.FromArgb("#2F6BFF"),
			FontAttributes = FontAttributes.Bold,
			VerticalOptions = LayoutOptions.Center,
			VerticalTextAlignment = TextAlignment.Center
		};
		Label caret = new Label
		{
			Text = open ? "▴" : "▾",
			FontSize = 11,
			TextColor = Color.FromArgb("#2F6BFF"),
			VerticalOptions = LayoutOptions.Center,
			VerticalTextAlignment = TextAlignment.Center
		};
		Label body = new Label
		{
			Text = text,
			FontSize = 10,
			TextColor = Color.FromArgb("#5A6672"),
			LineHeight = 1.15,
			LineBreakMode = LineBreakMode.WordWrap,
			IsVisible = open
		};

		Grid row = new Grid
		{
			HeightRequest = 30,
			ColumnSpacing = 4,
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};
		row.Add(head, 0, 0);
		row.Add(caret, 1, 0);

		TapGestureRecognizer tap = new TapGestureRecognizer();
		tap.Tapped += delegate
		{
			open = !open;
			head.Text = HeadText(open);
			caret.Text = open ? "▴" : "▾";
			body.IsVisible = open;
			UiState.Set(windowNo, OpenKey, open);
		};
		row.GestureRecognizers.Add(tap);

		VerticalStackLayout inner = new VerticalStackLayout { Spacing = 4 };
		inner.Children.Add(row);
		inner.Children.Add(body);

		return new Border
		{
			BackgroundColor = Color.FromArgb("#F6F8FA"),
			Stroke = Color.FromArgb("#E5EAF0"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 8 },
			Padding = new Thickness(10, 2),
			Content = inner
		};
	}

	private static string HeadText(bool open)
	{
		return open ? "📖 官方说明 · 收起" : "📖 官方说明 · 点开";
	}
}
