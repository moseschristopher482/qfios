using System;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 提取组合条件生成器：逻辑（且/或）+ 类型（19 种条件）+ 模式 + 数值 → 拼成
/// 「定位=1 且 次数>2 或 同位=1」这样的组合条件文本（格式与 Xy6Zuhe 解析一致）。
/// </summary>
public class ConditionBuilderPage : ContentPage
{
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private readonly Entry _text;
	private readonly Picker _logic;
	private readonly Picker _type;
	private readonly Picker _mode;
	private readonly Entry _value;
	private readonly TaskCompletionSource<string> _tcs;

	public ConditionBuilderPage(string initial, TaskCompletionSource<string> tcs)
	{
		_tcs = tcs;
		Title = "提取组合条件生成器";
		BackgroundColor = Color.FromArgb("#F3F5F7");

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(14, 12, 14, 20) };
		root.Children.Add(new Label { Text = "提取组合条件生成器", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });

		_text = new Entry { Text = initial ?? "", Placeholder = "例如 定位=1 或 次数>2", FontSize = 15, BackgroundColor = Colors.White };
		root.Children.Add(new Label { Text = "组合条件", FontSize = 12, TextColor = SubColor });
		root.Children.Add(_text);

		Grid g = new Grid { ColumnSpacing = 8, RowSpacing = 8 };
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		_logic = new Picker { Title = "逻辑" };
		_logic.Items.Add("且");
		_logic.Items.Add("或");
		_logic.SelectedIndex = 0;
		_type = new Picker { Title = "类型" };
		foreach (string n in Xy6Zuhe.Names) _type.Items.Add(n);
		_type.SelectedIndex = 0;
		_mode = new Picker { Title = "模式" };
		_value = new Entry { Text = "1", Keyboard = Keyboard.Numeric, FontSize = 15, BackgroundColor = Colors.White };
		g.Add(Wrap("逻辑", _logic), 0, 0);
		g.Add(Wrap("类型", _type), 1, 0);
		g.Add(Wrap("模式", _mode), 0, 1);
		g.Add(Wrap("数值", _value), 1, 1);
		root.Children.Add(g);

		_type.SelectedIndexChanged += delegate { RebuildModes(); };
		RebuildModes();

		Button add = new Button { Text = "添组合", FontSize = 14, CornerRadius = 8, HeightRequest = 38, BackgroundColor = Color.FromArgb("#1F8A6B"), TextColor = Colors.White, HorizontalOptions = LayoutOptions.Start };
		add.Clicked += delegate { AddCombine(); };
		root.Children.Add(add);

		Grid bottom = new Grid { ColumnSpacing = 8 };
		bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		bottom.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		Button cancel = new Button { Text = "取消", FontSize = 14, CornerRadius = 8, HeightRequest = 40, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
		Button ok = new Button { Text = "确定", FontSize = 14, CornerRadius = 8, HeightRequest = 40, BackgroundColor = Color.FromArgb("#1F8A6B"), TextColor = Colors.White };
		cancel.Clicked += async delegate
		{
			try { _tcs.TrySetResult(null); } catch { }
			try { await Navigation.PopModalAsync(); } catch { }
		};
		ok.Clicked += async delegate
		{
			try { _tcs.TrySetResult((_text.Text ?? "").Trim()); } catch { }
			try { await Navigation.PopModalAsync(); } catch { }
		};
		bottom.Add(cancel, 0, 0);
		bottom.Add(ok, 1, 0);
		root.Children.Add(bottom);
		root.Children.Add(new Label { Text = "说明：同一条里用「且」连接；「或」表示新的一条（同行或分行都可以）。", FontSize = 11, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap });

		Content = new ScrollView { Content = root };
	}

	private static View Wrap(string title, View field)
	{
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 2 };
		v.Children.Add(new Label { Text = title, FontSize = 11, TextColor = Color.FromArgb("#8A97A5") });
		v.Children.Add(field);
		return v;
	}

	private void RebuildModes()
	{
		try
		{
			int t = _type.SelectedIndex + 1;
			int count = Xy6Zuhe.ModeCount(t);
			_mode.Items.Clear();
			if (count == 6)
			{
				for (int m = 1; m <= 6; m++) _mode.Items.Add(Xy6Zuhe.ModeText(m));
			}
			else if (count == 2)
			{
				_mode.Items.Add("=");
				_mode.Items.Add("<>");
			}
			else
			{
				_mode.Items.Add("=");
			}
			_mode.SelectedIndex = 0;
		}
		catch
		{
		}
	}

	private void AddCombine()
	{
		try
		{
			int ti = _type.SelectedIndex;
			if (ti < 0 || ti >= Xy6Zuhe.Names.Length) return;
			string name = Xy6Zuhe.Names[ti];
			string mode = _mode.SelectedIndex >= 0 && _mode.SelectedIndex < _mode.Items.Count ? _mode.Items[_mode.SelectedIndex] : "=";
			int val;
			if (!int.TryParse((_value.Text ?? "").Trim(), out val)) val = 0;
			string cond = name + mode + val;
			string logic = _logic.SelectedIndex == 1 ? "或" : "且";
			string cur = (_text.Text ?? "").Trim();
			_text.Text = cur.Length == 0 ? cond : (cur + " " + logic + " " + cond);
		}
		catch { }
	}
}
