using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>扩展属性库：浏览 368 条自定属性 + 108 条自定参数（来自数据大师 APK 的数据）。</summary>
public class XyAttrPage : ContentPage
{
	private readonly List<XyAttrItem> _all = new List<XyAttrItem>();
	private CollectionView _list;
	private SearchBar _search;

	private const int ModeAttr = 0;
	private const int ModeParam = 1;
	private readonly int _mode;

	public XyAttrPage(int mode)
	{
		_mode = mode;
		Title = mode == ModeParam ? "自定参数" : "自定属性";
		Build();
		Load();
	}

	private void Build()
	{
		BackgroundColor = Theme.PageBackground;

		_search = new SearchBar
		{
			Placeholder = "搜索名称…",
			Margin = new Thickness(10, 6),
			BackgroundColor = Theme.CardBackground
		};
		_search.TextChanged += delegate { ApplyFilter(); };

		_list = new CollectionView
		{
			BackgroundColor = Theme.CardBackground,
			ItemTemplate = new DataTemplate(RowTemplate),
			SelectionMode = SelectionMode.None
		};

		Grid grid = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Star }
			}
		};
		grid.Add(_search, 0, 0);
		grid.Add(_list, 0, 1);
		Content = grid;
	}

	private View RowTemplate()
	{
		Grid g = new Grid
		{
			Padding = new Thickness(16, 10),
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = GridLength.Auto }
			}
		};

		VerticalStackLayout txt = new VerticalStackLayout { Spacing = 3 };
		Label name = new Label { FontSize = 15, TextColor = Theme.TitleText };
		name.SetBinding(Label.TextProperty, "Name");
		Label detail = new Label { FontSize = 11, TextColor = Theme.SubText };
		detail.SetBinding(Label.TextProperty, "Detail");
		txt.Children.Add(name);
		txt.Children.Add(detail);

		Label badge = new Label
		{
			FontSize = 11,
			TextColor = Theme.Primary,
			VerticalOptions = LayoutOptions.Center
		};
		badge.SetBinding(Label.TextProperty, "Badge");

		g.Add(txt, 0, 0);
		g.Add(badge, 1, 0);
		return g;
	}

	private void Load()
	{
		_all.Clear();
		if (_mode == ModeParam)
		{
			for (int i = 0; i < XyAttr.ParamCount; i++)
			{
				string pos = string.Join(" ", Enumerable.Range(0, 7).Select(p => XyAttr.ParamPosName(i, p)));
				_all.Add(new XyAttrItem
				{
					Name = XyAttr.ParamName(i),
					Detail = "模 " + XyAttr.ParamMo(i) + " · " + pos,
					Badge = "P" + (i + 1)
				});
			}
		}
		else
		{
			for (int i = 0; i < XyAttr.Count; i++)
			{
				int mo = XyAttr.Mo(i);
				string vals = string.Join("/", Enumerable.Range(1, Math.Min(mo, 8)).Select(v => XyAttr.ValueName(i, v)));
				_all.Add(new XyAttrItem
				{
					Name = XyAttr.Name(i),
					Detail = "模 " + mo + " · " + vals + (mo > 8 ? " …" : ""),
					Badge = XyAttr.IsYearVarying(i) ? "年变" : "定"
				});
			}
		}
		ApplyFilter();
	}

	private void ApplyFilter()
	{
		string q = (_search.Text ?? "").Trim();
		IEnumerable<XyAttrItem> data = string.IsNullOrEmpty(q)
			? _all
			: _all.Where(x => x.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
		_list.ItemsSource = data.ToList();
	}
}

public class XyAttrItem
{
	public string Name { get; set; }
	public string Detail { get; set; }
	public string Badge { get; set; }
}
