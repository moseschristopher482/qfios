using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 导入彩种数据：选一个 txt（每行「日期 期号 号码…」），命名后成为一个可用的彩种。
/// 适合官方没有接口、或者名字/玩法特殊的彩种（比如 7 个号的「快乐8」）。
/// </summary>
public class ImportDrawPage : ContentPage
{
	private readonly Entry _name = new() { Placeholder = "彩种名称，例如 快乐8", FontSize = 13 };
	private readonly Label _info = new() { Text = "还没有选择文件", FontSize = 11, TextColor = Color.FromArgb("#8A97A5") };
	private string _pickedText = "";
	private string _pickedName = "";

	public ImportDrawPage()
	{
		Title = "导入彩种数据";
		BackgroundColor = Color.FromArgb("#F5F6F8");

		VerticalStackLayout root = new() { Spacing = 10, Padding = new Thickness(14) };
		root.Children.Add(new Label { Text = "📥 导入彩种数据", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1F2A36") });
		root.Children.Add(new Label
		{
			Text = "文件格式：每行一条，日期 期号 号码……（空格或逗号分隔，7 个号最佳）。\n导入后这个彩种可以查看开奖、也能参与方案计算。",
			FontSize = 11,
			TextColor = Color.FromArgb("#8A97A5")
		});

		root.Children.Add(new Label { Text = "彩种名称", FontSize = 12, TextColor = Color.FromArgb("#1F2A36") });
		root.Children.Add(_name);

		Button pick = new() { Text = "选择数据文件（.txt）", FontSize = 13, CornerRadius = 8, HeightRequest = 40, BackgroundColor = Color.FromArgb("#EEF2F8"), TextColor = Color.FromArgb("#1F2A36") };
		pick.Clicked += async delegate { await PickAsync(); };
		root.Children.Add(pick);

		root.Children.Add(_info);

		Button save = new() { Text = "导入并设为当前彩种", FontSize = 14, CornerRadius = 8, HeightRequest = 42, BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White };
		save.Clicked += async delegate { await SaveAsync(); };
		root.Children.Add(save);

		Content = new ScrollView { Content = root };
	}

	private async Task PickAsync()
	{
		try
		{
			// 用 App 内置的文件浏览器（XY 目录），不调 iOS 的文档选择器
			string path = await FilesPage.PickAsync(this, "选择开奖数据文件", ".txt|.xyk|.csv|.nq");
			if (string.IsNullOrEmpty(path)) return;

			byte[] bytes = File.ReadAllBytes(path);
			_pickedText = XyFanText.DecodeText(bytes);
			_pickedName = Path.GetFileName(path);

			int lines = 0;
			foreach (string raw in _pickedText.Split('\n'))
				if (raw.Trim().Length > 10) lines++;

			_info.Text = "已选择：" + _pickedName + "\n有效行数：" + lines;
			_info.TextColor = Color.FromArgb("#34C759");
			if (string.IsNullOrEmpty(_name.Text) || _name.Text.Length == 0)
				_name.Text = Path.GetFileNameWithoutExtension(_pickedName);
		}
		catch (Exception ex)
		{
			_info.Text = "选择失败：" + ex.Message;
			_info.TextColor = Color.FromArgb("#FF3B30");
		}
	}

	private async Task SaveAsync()
	{
		if (string.IsNullOrEmpty(_pickedText)) { await DisplayAlert("提示", "先选择数据文件", "好"); return; }
		string name = (_name.Text ?? "").Trim();
		if (name.Length == 0) name = "自定义彩种";

		try
		{
			string dir = Path.Combine(FileSystem.AppDataDirectory, "custom");
			Directory.CreateDirectory(dir);
			string path = Path.Combine(dir, name + ".txt");
			File.WriteAllText(path, _pickedText);

			DrawRepo.AddCustom(name, path);
			int idx = DrawRepo.Types.Count - 1;
			DrawRepo.Current = idx;
			await DrawStore.LoadAsync(true);
			await DisplayAlert("已导入", "彩种「" + name + "」已加入，并设为当前彩种。", "好");
			await Navigation.PopAsync();
		}
		catch (Exception ex)
		{
			await DisplayAlert("导入失败", ex.Message, "好");
		}
	}
}
