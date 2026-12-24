using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 在线数据 —— 从别的网站读一段数据，直接在这里做统计，或对指定行做「号码 +X」。
/// 在线模式才联网；离线模式只能粘贴/读本地。
/// </summary>
public class OnlineDataPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private readonly Entry _url = new Entry { Placeholder = "https://… 数据地址（文本/网页都行）", FontSize = 12 };
	private readonly Editor _input = new Editor { Placeholder = "读取的数据会填到这里，也可以直接粘贴", HeightRequest = 180, FontSize = 12, BackgroundColor = Colors.White };
	private readonly Entry _from = new Entry { Text = "1", Keyboard = Keyboard.Numeric, WidthRequest = 56 };
	private readonly Entry _to = new Entry { Text = "10", Keyboard = Keyboard.Numeric, WidthRequest = 56 };
	private readonly Entry _add = new Entry { Text = "1", Keyboard = Keyboard.Numeric, WidthRequest = 56 };
	private readonly Entry _mod = new Entry { Text = "49", Keyboard = Keyboard.Numeric, WidthRequest = 56 };
	private readonly Label _out = new Label { FontSize = 12, TextColor = TitleColor, FontFamily = "Menlo", LineHeight = 1.35, LineBreakMode = LineBreakMode.WordWrap };
	private readonly Label _hint = new Label { FontSize = 12, TextColor = SubColor };
	private readonly ActivityIndicator _busy = new ActivityIndicator { IsRunning = false, IsVisible = false, Color = Color.FromArgb("#2F6BFF") };
	private readonly Button _read;

	public OnlineDataPage()
	{
		Title = "在线数据";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(12, 8, 12, 24) };
		root.Children.Add(new Label { Text = "在线数据", FontSize = 22, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });
		root.Children.Add(new Label { Text = "从其它网站读开奖/号码数据，直接统计，或对指定行做号码加 X", FontSize = 12, TextColor = SubColor });

		Border card = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(12)
		};
		VerticalStackLayout form = new VerticalStackLayout { Spacing = 8 };

		form.Children.Add(new Label { Text = "数据地址", FontSize = 11, TextColor = SubColor });
		form.Children.Add(_url);
		_read = new Button
		{
			Text = "🌐 在线读取",
			BackgroundColor = Color.FromArgb("#2F6BFF"),
			TextColor = Colors.White,
			CornerRadius = 10,
			HeightRequest = 38
		};
		_read.Clicked += delegate { _ = ReadAsync(); };
		form.Children.Add(_read);

		form.Children.Add(new Label { Text = "数据（读取后可在这里改）", FontSize = 11, TextColor = SubColor });
		form.Children.Add(_input);

		Grid ops = new Grid { ColumnSpacing = 6 };
		for (int i = 0; i < 2; i++) ops.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		ops.Add(Btn("📊 统计号码次数", true, delegate { Stats(); }), 0, 0);
		ops.Add(Btn("✏ 指定行加 X", false, delegate { AddRows(); }), 1, 0);
		form.Children.Add(ops);

		Grid range = new Grid { ColumnSpacing = 6 };
		for (int i = 0; i < 4; i++) range.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		range.Add(F("起始行", _from), 0, 0);
		range.Add(F("结束行", _to), 1, 0);
		range.Add(F("加 X", _add), 2, 0);
		range.Add(F("模", _mod), 3, 0);
		form.Children.Add(range);

		Grid ops2 = new Grid { ColumnSpacing = 6 };
		for (int i = 0; i < 2; i++) ops2.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		ops2.Add(Btn("💾 保存到数据目录", false, delegate { _ = SaveAsync(); }), 0, 0);
		ops2.Add(Btn("清空", false, delegate { _input.Text = ""; _out.Text = ""; _hint.Text = ""; }), 1, 0);
		form.Children.Add(ops2);

		form.Children.Add(_busy);
		card.Content = form;
		root.Children.Add(card);

		root.Children.Add(new Label { Text = "🔍 结果", FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });
		root.Children.Add(_hint);
		root.Children.Add(new ScrollView { Content = _out, HeightRequest = 400 });
		Content = new ScrollView { Content = root };
	}

	private async Task ReadAsync()
	{
		string url = (_url.Text ?? "").Trim();
		if (url.Length == 0) { await DisplayAlert("提示", "先填数据地址。", "好"); return; }
		if (!AppMode.Online)
		{
			await DisplayAlert("当前是离线模式", "离线模式不联网。可以点首页切到「在线」，或直接把数据粘贴到下面的输入框。", "好");
			return;
		}
		_busy.IsVisible = true; _busy.IsRunning = true;
		_hint.Text = "读取中…";
		try
		{
			string raw = await DrawData.TryGetLatin1Async(url);
			if (string.IsNullOrEmpty(raw)) raw = await DrawData.TryGetAsync(url);
			if (string.IsNullOrEmpty(raw))
			{
				_hint.Text = "读取失败：" + (string.IsNullOrEmpty(DrawData.LastError) ? "没有返回内容" : DrawData.LastError);
				return;
			}
			_input.Text = raw;
			_hint.Text = "已读取 " + raw.Length + " 字符，共 " + CountLines(raw) + " 行";
		}
		catch (Exception ex)
		{
			_hint.Text = "读取失败：" + ex.Message;
		}
		finally
		{
			_busy.IsRunning = false; _busy.IsVisible = false;
		}
	}

	private void Stats()
	{
		string text = _input.Text ?? "";
		if (text.Trim().Length == 0) { _hint.Text = "输入框是空的"; return; }
		int[] cnt = new int[50];
		int total = 0;
		foreach (Match m in Regex.Matches(text, @"\d+"))
		{
			int v;
			if (!int.TryParse(m.Value, out v)) continue;
			if (v < 1 || v > 49) continue;
			cnt[v]++;
			total++;
		}
		if (total == 0) { _hint.Text = "没找到 1~49 的号码"; return; }

		List<int> order = new List<int>();
		for (int n = 1; n <= 49; n++) if (cnt[n] > 0) order.Add(n);
		order.Sort(delegate (int a, int b)
		{
			int c = cnt[b].CompareTo(cnt[a]);
			return c != 0 ? c : a.CompareTo(b);
		});

		StringBuilder sb = new StringBuilder();
		sb.Append("共 ").Append(total).Append(" 个号码，出现 ").Append(order.Count).Append(" 种\n\n");
		sb.Append("次数降序：\n");
		foreach (int n in order)
		{
			sb.Append(n.ToString("00")).Append("  ").Append(cnt[n]).Append(" 次\n");
		}
		sb.Append("\n号码序：\n");
		for (int n = 1; n <= 49; n++) if (cnt[n] > 0) sb.Append(n.ToString("00")).Append(':').Append(cnt[n]).Append(' ');
		ResultPanel.Set(_out, sb.ToString());
		_hint.Text = "统计完成";
	}

	private void AddRows()
	{
		string text = _input.Text ?? "";
		if (text.Length == 0) { _hint.Text = "输入框是空的"; return; }
		int from, to, add, mod;
		if (!int.TryParse((_from.Text ?? "").Trim(), out from) || from < 1) from = 1;
		if (!int.TryParse((_to.Text ?? "").Trim(), out to) || to < from) to = from;
		if (!int.TryParse((_add.Text ?? "").Trim(), out add)) add = 1;
		if (!int.TryParse((_mod.Text ?? "").Trim(), out mod) || mod < 2) mod = 49;

		string[] lines = text.Replace("\r", "").Split('\n');
		int done = 0;
		for (int i = 0; i < lines.Length; i++)
		{
			int lineNo = i + 1;
			if (lineNo < from || lineNo > to) continue;
			lines[i] = Regex.Replace(lines[i], @"\d+", delegate (Match m)
			{
				int v;
				if (!int.TryParse(m.Value, out v)) return m.Value;
				if (v < 1 || v > mod) return m.Value;
				int nv = ((v - 1 + add) % mod + mod) % mod + 1;
				return nv.ToString(m.Value.Length >= 2 ? "00" : "0");
			});
			done++;
		}
		_input.Text = string.Join("\n", lines);
		_hint.Text = "第 " + from + "~" + to + " 行（共 " + done + " 行）号码已加 " + add + "，模 " + mod;
	}

	private async Task SaveAsync()
	{
		try
		{
			XyDirs.Ensure();
			string path = System.IO.Path.Combine(XyDirs.Root, "在线数据_" + DateTime.Now.ToString("MMdd_HHmmss") + ".txt");
			await System.IO.File.WriteAllTextAsync(path, _input.Text ?? "");
			await DisplayAlert("已保存", path, "好");
		}
		catch (Exception ex)
		{
			await DisplayAlert("保存失败", ex.Message, "好");
		}
	}

	private static int CountLines(string text)
	{
		if (string.IsNullOrEmpty(text)) return 0;
		return text.Replace("\r", "").Split('\n').Length;
	}

	private static View F(string label, View control)
	{
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 2 };
		v.Children.Add(new Label { Text = label, FontSize = 11, TextColor = SubColor });
		v.Children.Add(control);
		return v;
	}

	private static Button Btn(string text, bool primary, EventHandler click)
	{
		Button b = new Button
		{
			Text = text,
			FontSize = 12,
			HeightRequest = 36,
			CornerRadius = 10,
			BackgroundColor = primary ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#EEF2F6"),
			TextColor = primary ? Colors.White : TitleColor
		};
		b.Clicked += click;
		return b;
	}
}
