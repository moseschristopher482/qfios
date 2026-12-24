using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

public class TextPage : ContentPage
{
	private readonly HpgItem _item;
	private readonly Editor _editor;

	public TextPage(HpgItem item)
	{
		_item = item;
		Title = item.Name;
		BackgroundColor = Color.FromArgb("#FBFCFD");

		Label info = new Label
		{
			Text = "大小 " + item.Size + " 字节 · " + item.Group,
			FontSize = 11,
			TextColor = Color.FromArgb("#8A97A5"),
			Margin = new Thickness(12, 8, 12, 4)
		};

		_editor = new Editor
		{
			IsReadOnly = true,
			FontSize = 13,
			BackgroundColor = Colors.White,
			TextColor = Color.FromArgb("#24313D"),
			Margin = new Thickness(8, 0, 8, 8)
		};

		Grid grid = new Grid
		{
			RowDefinitions =
			{
				new RowDefinition { Height = GridLength.Auto },
				new RowDefinition { Height = GridLength.Star }
			}
		};
		grid.Add(info, 0, 0);
		grid.Add(_editor, 0, 1);
		Content = grid;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (!string.IsNullOrEmpty(_editor.Text))
		{
			return;
		}
		bool isFan = _item.Ext == ".fan";
		bool binary = !isFan && (_item.Ext == ".dat" || _item.Ext == ".csx" || _item.Ext == ".ca5" || _item.Ext == ".sh5");
		if (isFan)
		{
			try
			{
				byte[] bytes = await HpgData.ReadBytesAsync(_item);
				_editor.Text = FanTranslator.Translate(bytes);
			}
			catch (System.Exception ex)
			{
				_editor.Text = "解析 .fan 失败：" + ex.GetType().Name + "\n" + ex.Message;
			}
			return;
		}
		if (binary)
		{
			_editor.Text = "（二进制文件，暂不支持预览）\n\n" + _item.Rel + "\n" + _item.Size + " 字节";
			return;
		}
		_editor.Text = await HpgData.ReadTextAsync(_item);
	}
}
