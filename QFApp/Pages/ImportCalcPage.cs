using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>用「自己粘贴的那批公式」计算，方便和原版同一批公式逐号对照。</summary>
public class ImportCalcPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly DrawInput _draw;
	private readonly Editor _editor = new Editor
	{
		Placeholder = "把原版查询出来的公式粘到这里，例如：\n[D单特类]期数合(009)+总分合(013)+特码合(013)+平六合(006)+01=45",
		HeightRequest = 220,
		FontSize = 12,
		BackgroundColor = Colors.White
	};
	private readonly Label _out = new Label { FontSize = 13, TextColor = TitleColor, FontFamily = "Menlo", LineHeight = 1.35, LineBreakMode = LineBreakMode.WordWrap };
	private readonly Label _info = new Label { FontSize = 12, TextColor = SubColor };

	public ImportCalcPage(DrawInput draw)
	{
		_draw = draw;
		Title = "导入公式计算";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(16, 8, 16, 24) };
		root.Children.Add(new Label
		{
			Text = "导入公式计算",
			FontSize = 22,
			FontAttributes = FontAttributes.Bold,
			TextColor = TitleColor
		});
		_info.Text = "数据：" + draw.Date + " " + draw.Period.ToString("000") + "期"
			+ "（" + string.Join(" ", Array.ConvertAll(draw.Balls, delegate (int x) { return x.ToString("00"); })) + "）";
		root.Children.Add(_info);

		Border box = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(12)
		};
		VerticalStackLayout form = new VerticalStackLayout { Spacing = 10 };
		form.Children.Add(new Label { Text = "公式（每行一条，支持带 (数值) 和 =结果的格式）", FontSize = 13, TextColor = SubColor });
		form.Children.Add(_editor);

		Button paste = new Button { Text = "从剪贴板粘贴", BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor, CornerRadius = 10 };
		paste.Clicked += async delegate
		{
			try
			{
				string text = await Clipboard.Default.GetTextAsync();
				if (!string.IsNullOrEmpty(text)) _editor.Text = text;
			}
			catch
			{
			}
		};
		form.Children.Add(paste);

		Button run = new Button { Text = "用这批公式计算", BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White, CornerRadius = 10 };
		run.Clicked += delegate { _ = ComputeAsync(); };
		form.Children.Add(run);

		Button clear = new Button { Text = "清空", BackgroundColor = Colors.Transparent, TextColor = SubColor, CornerRadius = 10 };
		clear.Clicked += delegate { _editor.Text = ""; _out.Text = ""; };
		form.Children.Add(clear);

		box.Content = form;
		root.Children.Add(box);

		Border outBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(12)
		};
		outBox.Content = _out;
		root.Children.Add(outBox);

		Content = new ScrollView { Content = root };
	}

	private async Task ComputeAsync()
	{
		string text = _editor.Text;
		if (string.IsNullOrEmpty(text))
		{
			await DisplayAlertAsync("提示", "先粘贴公式。", "好");
			return;
		}

		int bad;
		List<FormulaParser.Formula> list = FormulaParser.Parse(text, out bad);
		if (list.Count == 0)
		{
			await DisplayAlertAsync("公式没识别出来", "确认格式类似：\n期数合+总分合+特码合+平六合+01", "好");
			return;
		}

		int[] attrs = MxyEngine.Attributes(_draw.Balls, true, _draw.Period, _draw.PrevTotal,
			_draw.Year, _draw.Month, _draw.Day);

		int[] results = new int[list.Count];
		for (int i = 0; i < list.Count; i++)
		{
			results[i] = MxyEngine.EvalMod(attrs, list[i].Terms, list[i].Const, list[i].Mod > 0 ? list[i].Mod : 49);
		}

		int[] sel = MxyEngine.Synthesize(results, 10, 3);
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("公式 " + list.Count + " 条" + (bad > 0 ? "（跳过 " + bad + " 行无法识别的）" : ""));
		sb.AppendLine("每组10行 · 取次数≥3");
		sb.AppendLine();
		sb.Append(MxyEngine.Describe(sel));

		int target = _draw.NextBalls != null && _draw.NextBalls.Length == 7 ? _draw.NextBalls[5] : 0;
		if (target > 0)
		{
			sb.AppendLine();
			sb.AppendLine();
			sb.Append("下一期 " + _draw.NextDate + " " + _draw.NextPeriod.ToString("000")
				+ "期 落球第6个平码 = " + target.ToString("00") + " → 〖" + sel[target] + "次〗");
		}

		ResultPanel.Set(_out, sb.ToString());
	}
}
