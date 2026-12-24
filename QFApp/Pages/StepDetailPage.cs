using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace QFApp.Pages;

/// <summary>
/// 步骤详情页（照桌面版版式）：
///   基本参数：一行一行的「名称  值」
///   窗口设置快照：蓝色小标签块，4 列自动换行
///   查询参数：每 8 个一行，右对齐显示
/// 由方案信息页的「查看」进入，右上/底部有关闭。
/// </summary>
public class StepDetailPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color Green = Color.FromArgb("#2E9E7B");
	private static readonly Color Blue = Color.FromArgb("#2F6BFF");
	private static readonly Color ChipBack = Color.FromArgb("#E8F0FE");

	public StepDetailPage(string title,
		List<KeyValuePair<string, string>> basic,
		List<KeyValuePair<string, long>> snapshot,
		List<int> paramValues,
		int paramBytes)
	{
		Title = "步骤详情";
		BackgroundColor = PageColor;

		VerticalStackLayout body = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(10, 10) };

		body.Add(new Label
		{
			Text = title,
			FontSize = 16,
			FontAttributes = FontAttributes.Bold,
			TextColor = TitleColor,
			LineBreakMode = LineBreakMode.WordWrap
		});

		// ---- 基本参数 ----
		body.Add(Section("基本参数"));
		Border basicCard = Card();
		VerticalStackLayout basicStack = new VerticalStackLayout { Spacing = 6 };
		foreach (KeyValuePair<string, string> kv in basic)
		{
			Grid r = new Grid { ColumnSpacing = 10 };
			r.ColumnDefinitions.Add(new ColumnDefinition { Width = 96 });
			r.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			r.Add(new Label { Text = kv.Key, FontSize = 13, TextColor = SubColor }, 0, 0);
			r.Add(new Label { Text = kv.Value, FontSize = 13, TextColor = TitleColor, LineBreakMode = LineBreakMode.WordWrap }, 1, 0);
			basicStack.Add(r);
		}
		basicCard.Content = basicStack;
		body.Add(basicCard);

		// ---- 窗口设置快照 ----
		if (snapshot != null && snapshot.Count > 0)
		{
			body.Add(Section("窗口设置快照 (setValues)"));
			Border svCard = Card();
			Grid wrap = new Grid { ColumnSpacing = 6, RowSpacing = 6 };
			for (int c = 0; c < 4; c++) wrap.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			int ri = 0, ci = 0;
			foreach (KeyValuePair<string, long> kv in snapshot)
			{
				Border chip = new Border
				{
					BackgroundColor = ChipBack,
					StrokeThickness = 0,
					StrokeShape = new RoundRectangle { CornerRadius = 8 },
					Padding = new Thickness(8, 5),
					Content = new Label
					{
						Text = kv.Key + "=" + kv.Value,
						FontSize = 12,
						TextColor = Blue,
						LineBreakMode = LineBreakMode.TailTruncation,
						MaxLines = 1
					}
				};
				if (ci == 0) wrap.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
				wrap.Add(chip, ci, ri);
				ci++;
				if (ci == 4) { ci = 0; ri++; }
			}
			svCard.Content = wrap;
			body.Add(svCard);
		}

		// ---- 查询参数 ----
		if (paramBytes > 0)
		{
			body.Add(Section("查询参数 (params)"));
			Border pCard = Card();
			VerticalStackLayout ps = new VerticalStackLayout { Spacing = 6 };
			ps.Add(new Label { Text = "参数长度：" + paramBytes + " 字节", FontSize = 13, TextColor = TitleColor });
			ps.Add(new Label
			{
				Text = paramValues != null && paramValues.Count > 0
					? "共 " + paramValues.Count + " 个非零项："
					: "（没有非零项）",
				FontSize = 13,
				TextColor = TitleColor
			});
			if (paramValues != null && paramValues.Count > 0)
			{
				Grid pw = new Grid { ColumnSpacing = 6, RowSpacing = 6 };
				for (int c = 0; c < 8; c++) pw.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
				int ri2 = 0, ci2 = 0;
				foreach (int v in paramValues)
				{
					if (ci2 == 0) pw.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
					pw.Add(new Border
					{
						BackgroundColor = ChipBack,
						StrokeThickness = 0,
						StrokeShape = new RoundRectangle { CornerRadius = 8 },
						Padding = new Thickness(6, 4),
						Content = new Label { Text = v.ToString(), FontSize = 12, TextColor = Blue, HorizontalTextAlignment = TextAlignment.Center }
					}, ci2, ri2);
					ci2++;
					if (ci2 == 8) { ci2 = 0; ri2++; }
				}
				ps.Add(pw);
			}
			pCard.Content = ps;
			body.Add(pCard);
		}

		Button close = new Button
		{
			Text = "关闭",
			FontSize = 15,
			HeightRequest = 46,
			CornerRadius = 12,
			BackgroundColor = Colors.White,
			TextColor = Green,
			Margin = new Thickness(0, 8, 0, 0)
		};
		close.Clicked += async delegate { await Navigation.PopModalAsync(); };
		body.Add(close);

		Content = new ScrollView { Content = body };
	}

	private static Label Section(string text)
	{
		return new Label
		{
			Text = text,
			FontSize = 14,
			FontAttributes = FontAttributes.Bold,
			TextColor = Green,
			Margin = new Thickness(2, 4, 0, 0)
		};
	}

	private static Border Card()
	{
		return new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10, 10)
		};
	}
}
