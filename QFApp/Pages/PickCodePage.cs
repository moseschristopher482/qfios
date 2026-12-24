using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Layouts;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 挑码窗口：把某一期挑出来的号码 / 生肖存成一条记录。
///
/// 存档结构由 PickCodeStore 决定：一条记录 =「期号 + 正文」，全部记录写在
/// XY\挑码记录\挑码记录.txt 里（一期一段，追加不覆盖）。所以这里做的是：
///   · 新增 / 编辑某一期（改的就是那一段，不动其它期）；
///   · 改期号（重命名）、删掉某一期；
///   · 点条目展开，看这条挑码里到底有哪些号码、哪些生肖。
/// </summary>
public class PickCodePage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F5F6F8");
	private static readonly Color LineColor = Color.FromArgb("#E8ECF1");
	private static readonly Color SoftColor = Color.FromArgb("#EEF2F6");
	private static readonly string[] Zodiacs = { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };

	private readonly Entry _period = new Entry
	{
		Placeholder = "期数",
		Keyboard = Keyboard.Numeric,
		FontSize = 13,
		WidthRequest = 96,
		HorizontalTextAlignment = TextAlignment.Center
	};
	private readonly Editor _body = new Editor
	{
		HeightRequest = 130,
		FontSize = 13,
		Placeholder = "挑码内容，例如：\n03 08 15 22 31\n三肖：鼠 牛 虎"
	};
	private readonly Label _status = new Label { FontSize = 11, TextColor = Theme.SubText };
	private readonly Label _count = new Label { FontSize = 11, TextColor = Theme.SubText };
	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 8 };
	private readonly Button _cancelEdit = new Button
	{
		Text = "清空 / 取消编辑",
		FontSize = 12,
		HeightRequest = 34,
		Padding = new Thickness(12, 0),
		CornerRadius = 8,
		BackgroundColor = SoftColor,
		TextColor = Theme.TitleText,
		IsEnabled = false
	};

	/// <summary>0 = 新增；大于 0 = 正在改这一期（保存时会顺带改期号）。</summary>
	private int _editOld;

	public PickCodePage()
	{
		Title = "挑码";
		BackgroundColor = PageColor;

		Build();
		Rebuild();
	}

	protected override void OnAppearing()
	{
		base.OnAppearing();
		Rebuild();   // 别处改了挑码记录，回到本页刷新
	}

	// ---------- 界面骨架 ----------
	private void Build()
	{
		VerticalStackLayout root = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(12, 8, 12, 20) };

		// 顶部：返回 + 标题
		Grid head = new Grid { ColumnSpacing = 8 };
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		Button back = new Button
		{
			Text = "← 返回",
			FontSize = 13,
			HeightRequest = 32,
			Padding = new Thickness(10, 0),
			CornerRadius = 8,
			BackgroundColor = SoftColor,
			TextColor = Theme.TitleText
		};
		back.Clicked += async delegate
		{
			try { await Navigation.PopAsync(); }
			catch
			{
				try { await Navigation.PopModalAsync(); } catch { }
			}
		};
		head.Add(back, 0, 0);
		head.Add(new Label
		{
			Text = "🎯 挑码",
			FontSize = 18,
			FontAttributes = FontAttributes.Bold,
			TextColor = Theme.TitleText,
			VerticalOptions = LayoutOptions.Center
		}, 1, 0);
		root.Children.Add(head);

		root.Children.Add(new Label
		{
			Text = "存档：XY\\挑码记录\\挑码记录.txt（一期一段，新增不覆盖别的期）",
			FontSize = 11,
			TextColor = Theme.SubText
		});

		root.Children.Add(EditorCard());
		root.Children.Add(_count);
		root.Children.Add(_list);

		Content = new ScrollView { Content = root };
	}

	/// <summary>顶部的新增 / 编辑卡片。</summary>
	private View EditorCard()
	{
		Border card = new Border
		{
			BackgroundColor = Theme.CardBackground,
			Stroke = LineColor,
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10, 8)
		};

		VerticalStackLayout v = new VerticalStackLayout { Spacing = 6 };
		v.Children.Add(new Label
		{
			Text = "新增 / 编辑一条挑码",
			FontSize = 13,
			FontAttributes = FontAttributes.Bold,
			TextColor = Theme.TitleText
		});

		Grid per = new Grid { ColumnSpacing = 8 };
		per.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		per.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		per.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		per.Add(new Label
		{
			Text = "期数",
			FontSize = 12,
			TextColor = Theme.SubText,
			VerticalOptions = LayoutOptions.Center
		}, 0, 0);
		per.Add(_period, 1, 0);
		Button save = new Button
		{
			Text = "💾 保存",
			FontSize = 13,
			HeightRequest = 36,
			Padding = new Thickness(14, 0),
			CornerRadius = 8,
			BackgroundColor = Theme.Primary,
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.End
		};
		save.Clicked += async delegate { await SaveAsync(); };
		per.Add(save, 2, 0);
		v.Children.Add(per);

		v.Children.Add(_body);

		HorizontalStackLayout ops = new HorizontalStackLayout { Spacing = 8 };
		_cancelEdit.Clicked += delegate { ResetEditor(); };
		ops.Children.Add(_cancelEdit);
		v.Children.Add(ops);
		v.Children.Add(_status);   // 状态单独一行，长提示不会被按钮挤掉

		card.Content = v;
		return card;
	}

	// ---------- 列表 ----------
	private void Rebuild()
	{
		List<PickCodeStore.Entry> list = PickCodeStore.List();
		_count.Text = list.Count == 0
			? "还没有挑码记录，先在上面存一条。"
			: "共 " + list.Count + " 期挑码（新的在上面）　点条目看号码 / 生肖";

		_list.Children.Clear();
		foreach (PickCodeStore.Entry e in list) _list.Children.Add(Card(e));
	}

	private View Card(PickCodeStore.Entry e)
	{
		Border card = new Border
		{
			BackgroundColor = Theme.CardBackground,
			Stroke = LineColor,
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10, 8)
		};

		VerticalStackLayout v = new VerticalStackLayout { Spacing = 6 };

		// 头：期号 + 编辑 / 改期号 / 删除
		Grid head = new Grid { ColumnSpacing = 6 };
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.Add(new Label
		{
			Text = e.Period > 0 ? "第 " + e.Period + " 期" : "未标期号",
			FontSize = 13,
			FontAttributes = FontAttributes.Bold,
			TextColor = Theme.TitleText,
			VerticalOptions = LayoutOptions.Center
		}, 0, 0);
		Button edit = SmallButton("编辑", delegate { StartEdit(e); }, Theme.PrimarySoft, Theme.PrimaryDark);
		Button rename = SmallButton("改期号", delegate { _ = RenameAsync(e); }, SoftColor, Theme.TitleText);
		Button del = SmallButton("删除", delegate { _ = DeleteAsync(e); }, Color.FromArgb("#FDECEC"), Theme.Danger);
		head.Add(edit, 1, 0);
		head.Add(rename, 2, 0);
		head.Add(del, 3, 0);
		v.Children.Add(head);

		// 详情（默认收起）：号码 / 生肖 / 全文。
		// 可点区域只圈「摘要 + 详情」这一块，头行的编辑/改期号/删除按钮不在里面，
		// 免得点按钮时连卡片的展开一起触发。
		VerticalStackLayout detail = new VerticalStackLayout { Spacing = 5, IsVisible = false };
		Label fold = new Label { Text = "号码 / 生肖 ▾", FontSize = 11, TextColor = Theme.PrimaryDark };
		bool filled = false;
		Action toggle = delegate
		{
			if (!filled) { FillDetail(detail, e); filled = true; }
			detail.IsVisible = !detail.IsVisible;
			fold.Text = detail.IsVisible ? "收起 ▴" : "号码 / 生肖 ▾";
		};

		VerticalStackLayout body = new VerticalStackLayout { Spacing = 5 };
		body.Children.Add(new Label
		{
			Text = Preview(e.Body),
			FontSize = 11,
			TextColor = Theme.SubText,
			MaxLines = 2,
			LineBreakMode = LineBreakMode.TailTruncation
		});
		body.Children.Add(fold);
		body.Children.Add(detail);
		TapGestureRecognizer tap = new TapGestureRecognizer();
		tap.Tapped += delegate { try { toggle(); } catch { } };
		body.GestureRecognizers.Add(tap);

		v.Children.Add(body);
		card.Content = v;
		return card;
	}

	/// <summary>点开条目后看到的东西：解析出来的号码、生肖，再加原文。</summary>
	private void FillDetail(VerticalStackLayout box, PickCodeStore.Entry e)
	{
		box.Children.Clear();
		List<int> nums = Numbers(e.Body);
		List<string> zs = ZodiacsIn(e.Body);

		box.Children.Add(new Label
		{
			Text = "号码：" + (nums.Count == 0 ? "—" : Join(nums)) + "（" + nums.Count + " 个）",
			FontSize = 12,
			TextColor = Theme.BodyText
		});
		box.Children.Add(new Label
		{
			Text = "生肖：" + (zs.Count == 0 ? "—" : string.Join("、", zs)) + "（" + zs.Count + " 个）",
			FontSize = 12,
			TextColor = Theme.BodyText
		});

		FlexLayout chips = new FlexLayout
		{
			Wrap = FlexWrap.Wrap,
			Direction = FlexDirection.Row,
			AlignItems = FlexAlignItems.Center
		};
		foreach (int n in nums) chips.Children.Add(Chip(n.ToString("00"), Theme.PrimarySoft, Theme.PrimaryDark));
		foreach (string z in zs) chips.Children.Add(Chip(z, Theme.GoldSoft, Theme.Gold));
		if (chips.Children.Count > 0) box.Children.Add(chips);

		box.Children.Add(new Border
		{
			BackgroundColor = Color.FromArgb("#FAFBFC"),
			Stroke = LineColor,
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 8 },
			Padding = new Thickness(8, 6),
			Content = new Label
			{
				Text = string.IsNullOrEmpty(e.Body) ? "（空）" : e.Body.Trim(),
				FontSize = 12,
				TextColor = Theme.TitleText
			}
		});
	}

	// ---------- 动作 ----------
	private void StartEdit(PickCodeStore.Entry e)
	{
		_editOld = e.Period;
		_period.Text = e.Period > 0 ? e.Period.ToString() : "";
		_body.Text = e.Body ?? "";
		_cancelEdit.IsEnabled = true;
		_status.Text = "正在编辑第 " + e.Period + " 期，改完点保存";
		_status.TextColor = Theme.PrimaryDark;
	}

	private void ResetEditor()
	{
		_editOld = 0;
		_period.Text = "";
		_body.Text = "";
		_cancelEdit.IsEnabled = false;
		_status.Text = "";
	}

	private async System.Threading.Tasks.Task SaveAsync()
	{
		int period;
		if (!int.TryParse((_period.Text ?? "").Trim(), out period) || period <= 0)
		{
			_status.Text = "先填期数（数字）";
			_status.TextColor = Theme.Danger;
			return;
		}
		string body = (_body.Text ?? "").Trim();
		if (body.Length == 0)
		{
			_status.Text = "先填挑码内容";
			_status.TextColor = Theme.Danger;
			return;
		}

		// 编辑时改了期号：先把旧的那一段改名，避免留下一份旧的
		if (_editOld > 0 && _editOld != period) PickCodeStore.Rename(_editOld, period);

		bool edited = _editOld > 0;
		string path = PickCodeStore.Save(period, body);
		if (string.IsNullOrEmpty(path))
		{
			_status.Text = "保存失败（检查 XY 目录权限）";
			_status.TextColor = Theme.Danger;
			return;
		}

		ResetEditor();
		_status.Text = "✓ 已存第 " + period + " 期" + (edited ? "（已更新）" : "");
		_status.TextColor = Theme.Success;
		Rebuild();
	}

	private async System.Threading.Tasks.Task RenameAsync(PickCodeStore.Entry e)
	{
		string input = await DisplayPromptAsync("改期号", "把这条挑码改成哪一期？", "改", "取消", "期数", 8, Keyboard.Numeric, e.Period > 0 ? e.Period.ToString() : "");
		int np;
		if (!int.TryParse((input ?? "").Trim(), out np) || np <= 0) return;
		if (np == e.Period) return;

		bool ok = PickCodeStore.Rename(e.Period, np);
		_status.Text = ok ? "✓ 第 " + e.Period + " 期已改成第 " + np + " 期" : "改期号失败（那一期可能已被删）";
		_status.TextColor = ok ? Theme.Success : Theme.Danger;
		Rebuild();
	}

	private async System.Threading.Tasks.Task DeleteAsync(PickCodeStore.Entry e)
	{
		bool ok = await DisplayAlert("删除挑码", "删掉" + (e.Period > 0 ? "第 " + e.Period + " 期" : "这一条") + "的挑码记录？其余期不受影响。", "删除", "取消");
		if (!ok) return;

		bool done = PickCodeStore.Delete(e.Period);
		_status.Text = done ? "✓ 已删除" + (e.Period > 0 ? "第 " + e.Period + " 期" : "这一条") : "没找到这一期（可能已删过）";
		_status.TextColor = done ? Theme.Success : Theme.Danger;
		Rebuild();
	}

	// ---------- 解析 + 小控件 ----------
	/// <summary>正文里出现的号码（1~49，去重升序）。</summary>
	private static List<int> Numbers(string body)
	{
		List<int> nums = new List<int>();
		try
		{
			string b = body ?? "";
			foreach (Match m in Regex.Matches(b, @"\d{1,2}"))
			{
				// 「3肖」「5个」「7期」这种是数量，不是号码，跳过
				int end = m.Index + m.Length;
				if (end < b.Length && "肖个人期次位组头尾合单双大小".IndexOf(b[end]) >= 0) continue;

				int v;
				if (!int.TryParse(m.Value, out v)) continue;
				if (v < 1 || v > 49) continue;
				if (!nums.Contains(v)) nums.Add(v);
			}
		}
		catch
		{
		}
		nums.Sort();
		return nums;
	}

	/// <summary>正文里出现的生肖（按十二生肖顺序去重）。</summary>
	private static List<string> ZodiacsIn(string body)
	{
		List<string> zs = new List<string>();
		string b = body ?? "";
		foreach (string z in Zodiacs) if (b.Contains(z)) zs.Add(z);
		return zs;
	}

	private static string Join(List<int> nums)
	{
		List<string> parts = new List<string>();
		foreach (int n in nums) parts.Add(n.ToString("00"));
		return string.Join(" ", parts);
	}

	private static string Preview(string body)
	{
		string b = (body ?? "").Replace("\r", "");
		List<string> lines = new List<string>();
		foreach (string raw in b.Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length == 0) continue;
			lines.Add(line);
			if (lines.Count >= 2) break;
		}
		return lines.Count == 0 ? "（空）" : string.Join("　", lines);
	}

	private static Button SmallButton(string text, Action onTap, Color bg, Color fg)
	{
		Button b = new Button
		{
			Text = text,
			FontSize = 11,
			HeightRequest = 30,
			Padding = new Thickness(9, 0),
			CornerRadius = 8,
			BackgroundColor = bg,
			TextColor = fg
		};
		b.Clicked += delegate { try { onTap(); } catch { } };
		return b;
	}

	private static View Chip(string text, Color bg, Color fg)
	{
		return new Border
		{
			BackgroundColor = bg,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 6 },
			Padding = new Thickness(7, 3),
			Margin = new Thickness(0, 0, 5, 5),
			Content = new Label { Text = text, FontSize = 11, TextColor = fg }
		};
	}
}
