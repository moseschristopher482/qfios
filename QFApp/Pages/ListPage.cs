using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

public class ListPage : ContentPage
{
	private string[] _groups;
	private string _prefix;
	private bool _prefixMode;
	private List<HpgItem> _all = new List<HpgItem>();
	private CollectionView _list;
	private SearchBar _search;

	public ListPage(string title, string prefix, bool prefixMode)
		{
		Title = title;
		_groups = new string[0];
		_prefix = prefix;
		_prefixMode = prefixMode;
		Build();
	}

	public ListPage(string title, params string[] groups)
	{
		Title = title;
		_groups = groups;
		Build();
	}

	private void Build()
	{
		BackgroundColor = Color.FromArgb("#EEF2F7");

		_search = new SearchBar
		{
			Placeholder = "搜索名称…",
			Margin = new Thickness(10, 6),
			BackgroundColor = Colors.White
		};
		_search.TextChanged += delegate { ApplyFilter(); };

		_list = new CollectionView
		{
			BackgroundColor = Colors.White,
			ItemTemplate = new DataTemplate(delegate { return Cell(); }),
			SelectionMode = SelectionMode.Single
		};
		_list.SelectionChanged += async delegate
		{
			HpgItem item = _list.SelectedItem as HpgItem;
			_list.SelectedItem = null;
			if (item != null)
			{
				await Navigation.PushAsync(new TextPage(item));
			}
		};

		Grid grid = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Star }
			},
			Padding = new Thickness(0, 0, 0, 0)
		};
		grid.Add(_search, 0, 0);
		grid.Add(_list, 0, 1);
		Content = grid;
	}

	private static View Cell()
	{
		Grid g = new Grid
		{
			Padding = new Thickness(16, 12),
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = 30 },
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = 14 }
			}
		};
		VerticalStackLayout txt = new VerticalStackLayout { Spacing = 2 };
		Label name = new Label { FontSize = 15, TextColor = Color.FromArgb("#1F2A36") };
		name.SetBinding(Label.TextProperty, "Name");
		Label size = new Label { FontSize = 11, TextColor = Color.FromArgb("#8A97A5") };
		size.SetBinding(Label.TextProperty, "SizeText");
		txt.Children.Add(name);
		txt.Children.Add(size);
		Label icon = new Label { Text = "📄", FontSize = 18, VerticalOptions = LayoutOptions.Center };
		Label arrow = new Label
		{
			Text = "›",
			FontSize = 20,
			TextColor = Color.FromArgb("#B8C4D2"),
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.End
		};
		g.Add(icon, 0, 0);
		Grid.SetColumnSpan(txt, 1);
		g.Add(txt, 1, 0);
		g.Add(arrow, 2, 0);
		return g;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (_all.Count == 0)
		{
			try
			{
				if (_prefixMode)
				{
					System.Collections.Generic.List<HpgItem> all = await HpgData.GetAllAsync();
					_all.AddRange(all.Where((HpgItem x) => (x.Rel ?? "").Replace('\\', '/').StartsWith(_prefix + "/", StringComparison.Ordinal)));
				}
				else
				{
					_all.AddRange(await HpgData.GetGroupAsync(_groups));
				}
				ApplyFilter();
			}
			catch (Exception ex)
			{
				await DisplayAlertAsync("读取失败", ex.Message, "好");
			}
		}
	}

	private void ApplyFilter()
	{
		string q = (_search.Text ?? "").Trim();
		IEnumerable<HpgItem> data = string.IsNullOrEmpty(q)
			? _all
			: _all.Where((HpgItem x) => x.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
		_list.ItemsSource = data.ToList();
	}
}
