using System;
using System.Collections.Generic;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 属性选择器（照原版「属性手工选择」）：25 个内置类 + 368 条自定属性（类下标 25..392），
/// 每类下面列全部属性值名，只显示名字（01 / 1合尾 / 鼠 / 红单 …），点一下就把这个名字追加到属性输入框。
///
/// 值名表不另存一份，直接用窗口4 内核里的 XyWindow4Core.ValueName(类, 值)
/// （25..392 它会转给 XyAttr 的值名表），保证「选择器里点出来的名字」和「统计内核认得的名字」永远是同一套。
/// 单特类的 01..49 按波色上色（红/蓝/绿），和原版彩球一致。
/// </summary>
internal static class AttrPickerView
{
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color ChipBg = Color.FromArgb("#EEF2F6");

	private static readonly Color RedBall = Color.FromArgb("#E5484D");
	private static readonly Color BlueBall = Color.FromArgb("#2F6BFF");
	private static readonly Color GreenBall = Color.FromArgb("#1F9D55");

	/// <summary>造一个完整的选择器：类按钮（点开列表）+ 值按钮网格 + 已追加提示。</summary>
	public static View Build(Page page, Editor target, int initialClass = 0)
	{
		VerticalStackLayout root = new VerticalStackLayout { Spacing = 6 };

		Label hint = new Label
		{
			Text = "",
			FontSize = 11,
			TextColor = SubColor
		};

		Button cls = new Button
		{
			Text = ClassLabel(initialClass) + "  ▾",
			FontSize = 12,
			HeightRequest = 34,
			Padding = new Thickness(10, 0),
			CornerRadius = 8,
			BackgroundColor = ChipBg,
			TextColor = TitleColor,
			HorizontalOptions = LayoutOptions.Start
		};

		FlexLayout grid = new FlexLayout
		{
			Direction = FlexDirection.Row,
			Wrap = FlexWrap.Wrap,
			AlignItems = FlexAlignItems.Start
		};

		HorizontalStackLayout head = new HorizontalStackLayout { Spacing = 8 };
		head.Children.Add(new Label
		{
			Text = "▦ 属性选择",
			FontSize = 12,
			TextColor = TitleColor,
			VerticalOptions = LayoutOptions.Center
		});
		head.Children.Add(cls);
		root.Children.Add(head);
		root.Children.Add(hint);
		root.Children.Add(grid);

		Action<int> fill = null;
		cls.Clicked += async delegate
		{
			string[] items = new string[XyClassValue.TotalCount];
			for (int c = 0; c < XyClassValue.TotalCount; c++) items[c] = ClassLabel(c);
			string pick = await Pickers.Choose(page, "属性类型（照桌面版写法）", items);
			if (string.IsNullOrEmpty(pick) || pick == "取消") return;
			int sel = Array.IndexOf(items, pick);
			if (sel < 0) return;
			cls.Text = ClassLabel(sel) + "  ▾";
			fill(sel);
		};

		fill = delegate (int c)
		{
			if (c < 0 || c >= XyClassValue.TotalCount) c = 0;
			grid.Children.Clear();
			int mod = XyClassValue.ModOf(c);
			for (int v = 1; v <= mod; v++)
			{
				string name = XyWindow4Core.ValueName(c, v);
				Button b = MakeChip(name, c, v);
				string captured = name;
				b.Clicked += delegate
				{
					Append(target, captured);
					hint.Text = "已追加：" + captured + "（" + XyClassValue.NameOf(c) + " " + mod + " 项）";
				};
				grid.Children.Add(b);
			}
			hint.Text = XyClassValue.NameOf(c) + "：共 " + mod + " 个属性值";
		};

		int start = Math.Max(0, Math.Min(initialClass, XyClassValue.TotalCount - 1));
		cls.Text = ClassLabel(start) + "  ▾";
		fill(start);

		return root;
	}

	/// <summary>桌面版写法：单特类公式[模49] -- 0（模数两位补零，后面是类索引）。自定属性 25..392 后面标「自定」。</summary>
	private static string ClassLabel(int c)
	{
		string tail = XyClassValue.IsCustom(c) ? "（自定）" : "";
		return XyClassValue.NameOf(c) + "公式[模" + XyClassValue.ModOf(c).ToString("00") + "] -- " + c + tail;
	}

	/// <summary>把名字追加到输入框：空则直接写，否则用「, 」分隔；已存在就不重复加。</summary>
	public static void Append(Editor target, string name)
	{
		if (target == null || string.IsNullOrEmpty(name)) return;
		string cur = target.Text ?? "";
		string trimmed = cur.TrimEnd();
		// 已经有这个名字就不重复追加（避免点两下变两条）
		foreach (string token in trimmed.Split(new[] { ',', '，', ' ', '\t', '\n', ';', '；' }, StringSplitOptions.RemoveEmptyEntries))
		{
			if (string.Equals(token.Trim(), name, StringComparison.Ordinal)) return;
		}
		target.Text = trimmed.Length == 0 ? name : trimmed + ", " + name;
	}

	private static Button MakeChip(string name, int cls, int value)
	{
		Button b = new Button
		{
			Text = name,
			FontSize = 12,
			HeightRequest = 30,
			MinimumWidthRequest = 44,
			CornerRadius = 8,
			Padding = new Thickness(8, 0),
			Margin = new Thickness(0, 0, 6, 6),
			BackgroundColor = ChipBg,
			TextColor = TextColorOf(cls, value)
		};
		return b;
	}

	/// <summary>单特类按波色给文字上色；其它类保持深灰。</summary>
	private static Color TextColorOf(int cls, int value)
	{
		if (cls != 0) return TitleColor;
		int wave = MxyEngine.Wave(value);
		if (wave == 0) return RedBall;
		if (wave == 1) return BlueBall;
		return GreenBall;
	}
}
