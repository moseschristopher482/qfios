using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 选择候选元素（原版逍遥「选择公式查询参数」）。
///
/// 三档：基础参数（11 类 / 81 个，顺序与源码一致）/ 扩展属性 368 / 自定参数 108。
/// 分组标题行本身就是三态勾选框：点一下整组全选，再点一下整组取消；
/// 部分勾选时显示为半选（▣）。组标题右侧显示「已选/总数」（真机样式 9/9、3/3、0/9、0/7）。
/// 顶部汇总：「已选参数 N 类，M 个 · 可组合 X 条公式」，N/M/X 随勾选实时更新。
/// </summary>
public class ParamSelectPage : ContentPage
{
	private const int ModeBase = 0;
	private const int ModeAttr = 1;
	private const int ModeParam = 2;

	/// <summary>列表里的一个分组：标题行 + 该组条目（基础参数 / 扩展属性 / 自定参数通用）。</summary>
	private sealed class RowGroup
	{
		public SelectItem Header;
		public readonly List<SelectItem> Items = new List<SelectItem>();
	}

	private int _mode = ModeBase;
	private readonly List<SelectItem> _all = new List<SelectItem>();
	private readonly List<RowGroup> _rowGroups = new List<RowGroup>();
	private readonly Label _head = new Label { FontSize = 13, TextColor = Theme.BodyText };
	private readonly Label _headXy = new Label { FontSize = 12, TextColor = Theme.SubText };
	private readonly Label _modInfo = new Label { FontSize = 12, TextColor = Theme.SubText };
	private readonly SearchBar _search = new SearchBar { Placeholder = "搜索名称…" };
	private readonly CollectionView _list = new CollectionView { SelectionMode = SelectionMode.None };
	private readonly Button[] _tabs = new Button[3];
	private readonly Label _lblMin;
	private readonly Label _lblMax;

	public ParamSelectPage()
	{
		Title = "选择候选元素";
		BackgroundColor = Theme.PageBackground;

		_lblMin = new Label { Text = ParamPool.ModMin.ToString(), FontSize = 13, TextColor = Theme.TitleText, VerticalOptions = LayoutOptions.Center, WidthRequest = 24, HorizontalTextAlignment = TextAlignment.Center };
		_lblMax = new Label { Text = ParamPool.ModMax.ToString(), FontSize = 13, TextColor = Theme.TitleText, VerticalOptions = LayoutOptions.Center, WidthRequest = 24, HorizontalTextAlignment = TextAlignment.Center };

		_search.BackgroundColor = Theme.CardBackground;
		_search.Margin = new Thickness(10, 6);
		_search.TextChanged += delegate { ApplyFilter(); };

		_list.BackgroundColor = Theme.CardBackground;
		_list.ItemTemplate = new DataTemplate(RowTemplate);

		VerticalStackLayout top = new VerticalStackLayout { Spacing = 6, Padding = new Thickness(0, 6, 0, 0) };
		top.Children.Add(new Label
		{
			Text = "选择候选元素",
			FontSize = 20,
			FontAttributes = FontAttributes.Bold,
			TextColor = Theme.TitleText,
			Margin = new Thickness(14, 4, 0, 0)
		});
		top.Children.Add(_head);
		_head.Margin = new Thickness(14, 0, 0, 0);
		top.Children.Add(_headXy);
		_headXy.Margin = new Thickness(14, 0, 0, 0);
		top.Children.Add(TabBar());
		top.Children.Add(ModBar());
		top.Children.Add(ActionBar());
		top.Children.Add(ActionBar2());

		Grid grid = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Star },
				new RowDefinition { Height = GridLength.Auto }
			}
		};
		grid.Add(top, 0, 0);
		grid.Add(_search, 0, 1);
		grid.Add(_list, 0, 2);

		Button ok = new Button
		{
			Text = "确定",
			BackgroundColor = Theme.Primary,
			TextColor = Colors.White,
			CornerRadius = 10,
			HeightRequest = 40,
			Margin = new Thickness(14, 6, 14, 10)
		};
		ok.Clicked += async delegate { await Navigation.PopAsync(); };
		grid.Add(ok, 0, 3);

		Content = grid;

		SwitchMode(ModeBase);
	}

	private View TabBar()
	{
		HorizontalStackLayout bar = new HorizontalStackLayout { Spacing = 8, Margin = new Thickness(14, 2, 14, 2) };
		string[] texts = { "基础属性 11类", "扩展属性 " + XyAttr.Count, "自定参数 " + XyAttr.ParamCount };
		for (int i = 0; i < 3; i++)
		{
			int captured = i;
			Button b = new Button
			{
				Text = texts[i],
				FontSize = 12,
				CornerRadius = 8,
				HeightRequest = 34,
				Padding = new Thickness(12, 0)
			};
			b.Clicked += delegate { SwitchMode(captured); };
			_tabs[i] = b;
			bar.Children.Add(b);
		}
		return bar;
	}

	/// <summary>「模数 N 至 M」条件（真机默认 5 至 13）。只作为筛选条件显示，不改参数下标。</summary>
	private View ModBar()
	{
		HorizontalStackLayout bar = new HorizontalStackLayout { Spacing = 4, Margin = new Thickness(14, 0, 14, 0) };
		bar.Children.Add(new Label { Text = "模数", FontSize = 12, TextColor = Theme.SubText, VerticalOptions = LayoutOptions.Center });
		bar.Children.Add(StepBtn("−", delegate { SetMod(-1, false); }));
		bar.Children.Add(_lblMin);
		bar.Children.Add(StepBtn("+", delegate { SetMod(1, false); }));
		bar.Children.Add(new Label { Text = "至", FontSize = 12, TextColor = Theme.SubText, VerticalOptions = LayoutOptions.Center });
		bar.Children.Add(StepBtn("−", delegate { SetMod(-1, true); }));
		bar.Children.Add(_lblMax);
		bar.Children.Add(StepBtn("+", delegate { SetMod(1, true); }));
		bar.Children.Add(_modInfo);
		_modInfo.VerticalOptions = LayoutOptions.Center;
		return bar;
	}

	private Button StepBtn(string text, EventHandler handler)
	{
		Button b = new Button
		{
			Text = text,
			BackgroundColor = Theme.PrimarySoft,
			TextColor = Theme.PrimaryDark,
			CornerRadius = 6,
			FontSize = 14,
			WidthRequest = 30,
			HeightRequest = 28,
			Padding = new Thickness(0)
		};
		b.Clicked += handler;
		return b;
	}

	/// <summary>调整模数区间（下限/上限），保证 2 ≤ 下限 ≤ 上限 ≤ 49。</summary>
	private void SetMod(int delta, bool max)
	{
		if (max) ParamPool.ModMax = ParamPool.ModMax + delta;
		else ParamPool.ModMin = ParamPool.ModMin + delta;
		if (ParamPool.ModMin < 2) ParamPool.ModMin = 2;
		if (ParamPool.ModMax > 49) ParamPool.ModMax = 49;
		if (ParamPool.ModMin > ParamPool.ModMax) ParamPool.ModMin = ParamPool.ModMax;
		if (ParamPool.ModMax < ParamPool.ModMin) ParamPool.ModMax = ParamPool.ModMin;
		_lblMin.Text = ParamPool.ModMin.ToString();
		_lblMax.Text = ParamPool.ModMax.ToString();
		RefreshModInfo();
	}

	private View ActionBar()
	{
		HorizontalStackLayout bar = new HorizontalStackLayout { Spacing = 8, Margin = new Thickness(14, 2, 14, 0) };
		bar.Children.Add(Btn("选择所有", delegate { SetAll(true); }));
		bar.Children.Add(Btn("反选", delegate { Invert(); }));
		bar.Children.Add(Btn("不选所有", delegate { SetAll(false); }));
		bar.Children.Add(Btn("恢复默认", delegate { ParamPool.Reset(); ParamPool.SelectedXy.Clear(); Rebuild(); }));
		return bar;
	}

	private View ActionBar2()
	{
		HorizontalStackLayout bar = new HorizontalStackLayout { Spacing = 8, Margin = new Thickness(14, 0, 14, 4) };
		bar.Children.Add(Btn("智能选择", async delegate { await SmartSelect(); }));
		bar.Children.Add(Btn("导入", async delegate { await ImportSel(); }));
		bar.Children.Add(Btn("导出", async delegate { await ExportSel(); }));
		return bar;
	}

	private Button Btn(string text, EventHandler handler)
	{
		Button b = new Button
		{
			Text = text,
			BackgroundColor = Theme.PrimarySoft,
			TextColor = Theme.PrimaryDark,
			CornerRadius = 8,
			FontSize = 12,
			HeightRequest = 32,
			Padding = new Thickness(12, 0)
		};
		b.Clicked += handler;
		return b;
	}

	private void SwitchMode(int mode)
	{
		_mode = mode;
		for (int i = 0; i < 3; i++)
		{
			bool on = i == mode;
			_tabs[i].BackgroundColor = on ? Theme.Primary : Theme.PrimarySoft;
			_tabs[i].TextColor = on ? Colors.White : Theme.PrimaryDark;
		}
		_search.Text = "";
		Rebuild();
	}

	// ---------------- 列表构建 ----------------

	private void Rebuild()
	{
		_all.Clear();
		_rowGroups.Clear();

		if (_mode == ModeBase)
		{
			for (int gi = 0; gi < ParamPool.Groups.Count; gi++)
			{
				ParamPool.Group g = ParamPool.Groups[gi];
				AddGroup(gi, g.Name + "（模" + g.Mod + "）", g.Ids, false);
			}
		}
		else if (_mode == ModeAttr)
		{
			for (int a = 0; a < XyAttr.Count; a++)
			{
				List<int> ids = new List<int>();
				for (int p = 0; p < 7; p++) ids.Add(a * 7 + p);
				AddGroup(a, XyAttr.Name(a) + " · 模" + XyAttr.Mo(a), ids, true);
			}
		}
		else
		{
			int baseId = XyAttr.Count * 7;
			for (int q = 0; q < XyAttr.ParamCount; q++)
			{
				List<int> ids = new List<int>();
				for (int p = 0; p < 7; p++) ids.Add(baseId + q * 7 + p);
				AddGroup(q, XyAttr.ParamName(q) + " · 模" + XyAttr.ParamMo(q), ids, true);
			}
		}

		for (int i = 0; i < _rowGroups.Count; i++) RefreshGroup(i);

		ApplyFilter();
		UpdateHead();
		RefreshModInfo();
	}

	private void AddGroup(int gi, string title, List<int> ids, bool isXy)
	{
		RowGroup rg = new RowGroup();
		rg.Header = new SelectItem
		{
			Name = title,
			Header = true,
			IsXy = isXy,
			GroupIndex = gi,
			GroupTotal = ids.Count
		};
		foreach (int id in ids)
		{
			string name = isXy ? XyAttr.AllNames[id] : MxyEngine.Names[id];
			SelectItem it = new SelectItem
			{
				Name = name,
				Id = id,
				IsXy = isXy,
				GroupIndex = gi,
				Checked = isXy ? ParamPool.SelectedXy.Contains(id) : ParamPool.Selected.Contains(id)
			};
			rg.Items.Add(it);
			_all.Add(it);
		}
		_rowGroups.Add(rg);
		_all.Insert(_all.Count - rg.Items.Count, rg.Header);
	}

	/// <summary>重算某组的「已选/总数」和三态勾选标记。</summary>
	private void RefreshGroup(int gi)
	{
		if (gi < 0 || gi >= _rowGroups.Count) return;
		RowGroup rg = _rowGroups[gi];
		int sel = 0;
		for (int i = 0; i < rg.Items.Count; i++) if (rg.Items[i].Checked) sel++;
		rg.Header.GroupSelected = sel;
		rg.Header.GroupTotal = rg.Items.Count;
		rg.Header.RaiseAll();
	}

	private void RefreshAllGroups()
	{
		for (int i = 0; i < _rowGroups.Count; i++) RefreshGroup(i);
	}

	/// <summary>整组勾选/取消（点分组标题）。</summary>
	private void ApplyGroup(RowGroup rg, bool on)
	{
		foreach (SelectItem it in rg.Items)
		{
			if (it.Checked == on) continue;
			it.Checked = on;
			HashSet<int> set = it.IsXy ? ParamPool.SelectedXy : ParamPool.Selected;
			if (on) set.Add(it.Id);
			else set.Remove(it.Id);
		}
		RefreshGroup(rg.Header.GroupIndex);
		UpdateHead();
	}

	private void ApplyFilter()
	{
		string q = (_search.Text ?? "").Trim();
		IEnumerable<SelectItem> data = _all;
		if (!string.IsNullOrEmpty(q))
		{
			data = _all.Where(x => x.Header || x.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		_list.ItemsSource = data.ToList();
	}

	// ---------------- 汇总与按钮 ----------------

	private void UpdateHead()
	{
		// 真机文案：已选参数:6类,48个 · 可组合 1128 条公式
		_head.Text = "已选参数:" + ParamPool.TypeCount + "类," + ParamPool.Count + "个 · 可组合 "
			+ ParamPool.ComboCount.ToString("N0") + " 条公式";
		_headXy.Text = "扩展已选 " + ParamPool.CountXy + " 个（共 3332 条可选）";
	}

	private void RefreshModInfo()
	{
		int n = 0;
		foreach (ParamPool.Group g in ParamPool.Groups)
		{
			if (g.Mod >= ParamPool.ModMin && g.Mod <= ParamPool.ModMax) n += g.Ids.Count;
		}
		_modInfo.Text = "（区间内 " + n + " 个）";
	}

	private void SetAll(bool on)
	{
		if (_mode == ModeBase)
		{
			if (on) ParamPool.SelectAll();
			else ParamPool.ClearAll();
		}
		else
		{
			// 扩展属性 / 自定参数共用 ParamPool.SelectedXy；只动当前页签的行，避免互相清空
			foreach (RowGroup rg in _rowGroups)
			{
				foreach (SelectItem it in rg.Items)
				{
					if (on) ParamPool.SelectedXy.Add(it.Id);
					else ParamPool.SelectedXy.Remove(it.Id);
				}
			}
		}
		Rebuild();
	}

	private void Invert()
	{
		if (_mode == ModeBase)
		{
			ParamPool.Invert();
		}
		else
		{
			foreach (RowGroup rg in _rowGroups)
			{
				foreach (SelectItem it in rg.Items)
				{
					if (ParamPool.SelectedXy.Contains(it.Id)) ParamPool.SelectedXy.Remove(it.Id);
					else ParamPool.SelectedXy.Add(it.Id);
				}
			}
		}
		Rebuild();
	}

	private async System.Threading.Tasks.Task SmartSelect()
	{
		if (_mode != ModeBase)
		{
			await DisplayAlert("智能选择", "智能选择只作用于「基础参数」页（按模数 " + ParamPool.ModMin + " 至 " + ParamPool.ModMax + " 挑选）。", "好");
			return;
		}
		ParamPool.SmartSelect();
		Rebuild();
	}

	private static string SelFile
	{
		get { return Path.Combine(FileSystem.Current.AppDataDirectory, "参数选择.csx"); }
	}

	private async System.Threading.Tasks.Task ExportSel()
	{
		try
		{
			File.WriteAllText(SelFile, ParamPool.ExportText());
			await DisplayAlert("导出", "已导出 " + ParamPool.Count + " 个参数到\n" + SelFile, "好");
		}
		catch (Exception ex)
		{
			await DisplayAlert("导出失败", ex.Message, "好");
		}
	}

	private async System.Threading.Tasks.Task ImportSel()
	{
		try
		{
			if (!File.Exists(SelFile))
			{
				await DisplayAlert("导入", "还没有导出过选择文件：\n" + SelFile, "好");
				return;
			}
			int n = ParamPool.ImportText(File.ReadAllText(SelFile));
			Rebuild();
			await DisplayAlert("导入", "导入了 " + n + " 个参数。", "好");
		}
		catch (Exception ex)
		{
			await DisplayAlert("导入失败", ex.Message, "好");
		}
	}

	// ---------------- 行模板 ----------------

	private View RowTemplate()
	{
		Grid g = new Grid
		{
			Padding = new Thickness(14, 9),
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = 28 },
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};

		Label mark = new Label { FontSize = 17, VerticalOptions = LayoutOptions.Center };
		mark.SetBinding(Label.TextProperty, "CheckMark");
		mark.SetBinding(Label.TextColorProperty, "MarkColor");

		Label name = new Label { FontSize = 14, TextColor = Theme.TitleText, VerticalOptions = LayoutOptions.Center };
		name.SetBinding(Label.TextProperty, "Name");
		name.SetBinding(Label.FontAttributesProperty, "NameFont");

		Label count = new Label { FontSize = 12, TextColor = Theme.SubText, VerticalOptions = LayoutOptions.Center };
		count.SetBinding(Label.TextProperty, "CountText");
		count.SetBinding(Label.IsVisibleProperty, "Header");

		g.Add(mark, 0, 0);
		g.Add(name, 1, 0);
		g.Add(count, 2, 0);

		TapGestureRecognizer tap = new TapGestureRecognizer();
		tap.Tapped += delegate
		{
			SelectItem it = (g.BindingContext as SelectItem);
			if (it == null) return;
			if (it.Header)
			{
				if (it.GroupIndex < 0 || it.GroupIndex >= _rowGroups.Count) return;
				RowGroup rg = _rowGroups[it.GroupIndex];
				bool all = rg.Items.Count > 0 && rg.Header.GroupSelected >= rg.Items.Count;
				ApplyGroup(rg, !all);
				return;
			}
			bool now = !it.Checked;
			it.Checked = now;
			HashSet<int> set = it.IsXy ? ParamPool.SelectedXy : ParamPool.Selected;
			if (now) set.Add(it.Id);
			else set.Remove(it.Id);
			RefreshGroup(it.GroupIndex);
			UpdateHead();
		};
		g.GestureRecognizers.Add(tap);
		return g;
	}
}

public class SelectItem : INotifyPropertyChanged
{
	private bool _checked;

	public string Name { get; set; }
	public bool Header { get; set; }
	public bool IsXy { get; set; }
	public int Id { get; set; }
	/// <summary>所属分组序号（标题行、条目都带，用来同步组头三态）。</summary>
	public int GroupIndex { get; set; }
	/// <summary>标题行：本组已选个数。</summary>
	public int GroupSelected { get; set; }
	/// <summary>标题行：本组总数。</summary>
	public int GroupTotal { get; set; }

	public bool Checked
	{
		get { return _checked; }
		set
		{
			if (_checked == value) return;
			_checked = value;
			Raise(nameof(CheckMark));
		}
	}

	/// <summary>三态勾选：全选 ☑ / 部分 ▣ / 全不选 ☐（条目只有 ☑ / ☐）。</summary>
	public string CheckMark
	{
		get
		{
			if (!Header) return _checked ? "☑" : "☐";
			if (GroupSelected <= 0) return "☐";
			if (GroupSelected >= GroupTotal) return "☑";
			return "▣";
		}
	}

	/// <summary>组标题右侧的「已选/总数」：全选只显示总数（真机 9、3），否则 0/9、3/9、0/7。</summary>
	public string CountText
	{
		get
		{
			if (GroupTotal > 0 && GroupSelected >= GroupTotal) return GroupTotal.ToString();
			return GroupSelected + "/" + GroupTotal;
		}
	}

	public FontAttributes NameFont
	{
		get { return Header ? FontAttributes.Bold : FontAttributes.None; }
	}

	public Color MarkColor
	{
		get { return Header ? Theme.PrimaryDark : Theme.Primary; }
	}

	public void Raise(string name)
	{
		PropertyChangedEventHandler h = PropertyChanged;
		if (h != null) h(this, new PropertyChangedEventArgs(name));
	}

	public void RaiseAll()
	{
		Raise(nameof(CheckMark));
		Raise(nameof(CountText));
	}

	public event PropertyChangedEventHandler PropertyChanged;
}
