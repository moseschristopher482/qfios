using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

public class FolderRow
{
	public string Title { get; set; }
	public string Sub { get; set; }
	public string Icon { get; set; }
	public bool IsFolder { get; set; }
	public HpgItem Item { get; set; }
	public string Folder { get; set; }
}

/// <summary>按原版「文件」页：显示子文件夹 + 当前目录下的 .fan 文件。</summary>
public class FolderPage : ContentPage
{
	private string _prefix;
	private List<FolderRow> _rows = new List<FolderRow>();
	private CollectionView _list;

	public FolderPage(string title, string prefix)
	{
		Title = title;
		_prefix = prefix;
		BackgroundColor = Color.FromArgb("#FFFFFF");
		Build();
	}

	private void Build()
	{
		_list = new CollectionView
		{
			BackgroundColor = Colors.White,
			ItemTemplate = new DataTemplate(delegate { return Cell(); }),
			SelectionMode = SelectionMode.Single
		};
		_list.SelectionChanged += async delegate
		{
			FolderRow row = _list.SelectedItem as FolderRow;
			_list.SelectedItem = null;
			if (row == null)
			{
				return;
			}
			if (row.IsFolder)
			{
				await Navigation.PushAsync(new FolderPage(row.Title, row.Folder));
			}
			else if (row.Item != null)
			{
				await Navigation.PushAsync(new TextPage(row.Item));
			}
		};
		Content = _list;
	}

	private static View Cell()
	{
		Grid g = new Grid
		{
			Padding = new Thickness(16, 12),
			ColumnDefinitions =
			{
				new ColumnDefinition { Width = 34 },
				new ColumnDefinition { Width = GridLength.Star },
				new ColumnDefinition { Width = 14 }
			}
		};
		Label icon = new Label { FontSize = 18, VerticalOptions = LayoutOptions.Center };
		icon.SetBinding(Label.TextProperty, "Icon");
		VerticalStackLayout txt = new VerticalStackLayout { Spacing = 2, VerticalOptions = LayoutOptions.Center };
		Label name = new Label { FontSize = 15, TextColor = Color.FromArgb("#1F2A36") };
		name.SetBinding(Label.TextProperty, "Title");
		Label sub = new Label { FontSize = 11, TextColor = Color.FromArgb("#8A97A5") };
		sub.SetBinding(Label.TextProperty, "Sub");
		txt.Children.Add(name);
		txt.Children.Add(sub);
		Label arrow = new Label { Text = "›", FontSize = 20, TextColor = Color.FromArgb("#C3CEDA"), VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.End };
		g.Add(icon, 0, 0);
		g.Add(txt, 1, 0);
		g.Add(arrow, 2, 0);
		return g;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (_rows.Count > 0)
		{
			return;
		}
		try
		{
			List<HpgItem> all = await HpgData.GetAllAsync();
			List<string> rels = all.Select((HpgItem x) => (x.Rel ?? "").Replace('\\', '/')).ToList();

			// 子文件夹
			HashSet<string> folders = new HashSet<string>();
			foreach (string r in rels)
			{
				if (r.StartsWith(_prefix + "/", StringComparison.Ordinal))
				{
					string rest = r.Substring(_prefix.Length + 1);
					int slash = rest.IndexOf('/');
					if (slash > 0)
					{
						folders.Add(rest.Substring(0, slash));
					}
				}
			}
			foreach (string f in folders.OrderBy((string s) => s))
			{
				_rows.Add(new FolderRow
				{
					Title = f,
					Sub = "",
					Icon = "📁",
					IsFolder = true,
					Folder = _prefix + "/" + f
				});
			}

			// 当前目录下的文件
			foreach (HpgItem item in all)
			{
				string rel = (item.Rel ?? "").Replace('\\', '/');
				int slash = rel.LastIndexOf('/');
				string dir = slash > 0 ? rel.Substring(0, slash) : "";
				if (dir == _prefix)
				{
					_rows.Add(new FolderRow
					{
						Title = item.Name,
						Sub = item.SizeText,
						Icon = "📄",
						IsFolder = false,
						Item = item
					});
				}
			}
			_list.ItemsSource = _rows;
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("读取失败", ex.Message, "好");
		}
	}
}
