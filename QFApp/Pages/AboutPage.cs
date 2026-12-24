using System;
using System.IO;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>关于 —— 版本、数据源、方案目录、统计口径说明。</summary>
public class AboutPage : ContentPage
{
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	public AboutPage()
	{
		Title = "关于";
		BackgroundColor = Theme.PageBackground;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(16, 16, 16, 28) };

		// 标题（隐藏入口）：长按 0.7 秒 → 「清除所有界面记忆」。
		// 用 Button 而不是 Label，是因为 MAUI 没有内置的长按手势；Button 的
		// Pressed/Released 事件能拿到真实按压时长，外观按标题样式摆（透明底、无边距）。
		Button titleBtn = new Button
		{
			Text = Theme.AppTitle,
			FontSize = 22,
			FontAttributes = FontAttributes.Bold,
			TextColor = TitleColor,
			BackgroundColor = Colors.Transparent,
			BorderWidth = 0,
			Padding = new Thickness(0),
			HeightRequest = 36,
			HorizontalOptions = LayoutOptions.Start,
			VerticalOptions = LayoutOptions.Center
		};
		DateTime pressAt = DateTime.MinValue;
		titleBtn.Pressed += delegate { pressAt = DateTime.Now; };
		titleBtn.Released += async delegate
		{
			if (pressAt == DateTime.MinValue) return;
			double held = (DateTime.Now - pressAt).TotalMilliseconds;
			pressAt = DateTime.MinValue;
			if (held < 700) return;          // 普通点按不算：隐藏入口只认长按
			await ShowUiMemoryResetAsync();
		};
		root.Children.Add(titleBtn);
		root.Children.Add(new Label { Text = "AI数据大师 iOS v" + QFApp.Services.BuildInfo.AppVersion, FontSize = 13, TextColor = TitleColor });
		// 用户要求：不再提供换图标（用回默认图标）
		root.Children.Add(new Label { Text = "引擎 " + QFApp.Services.BuildInfo.EngineBuild, FontSize = 12, TextColor = SubColor });
		try
		{
			int latest = 0, count = 0;
			foreach (Draw d in DrawStore.Rows)
			{
				if (d == null) continue;
				count++;
				if (d.Balls != null && d.Balls.Length >= 7) latest = d.Period;
			}
		// 用户要求：不显示「数据 0 期（xxx.txt，共 0 期）」这一行
		}
		catch { }

		// 用户要求：关于页不显示数据源、方案目录、自定属性/参数、文件目录这些信息

		Label planDirBody = new Label { Text = "统计中…", FontSize = 12, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
		Border planDirCard = new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10, 10)
		};
		VerticalStackLayout planDirIn = new VerticalStackLayout { Spacing = 6 };
		planDirIn.Children.Add(new Label { Text = "方案目录", FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });
		planDirIn.Children.Add(planDirBody);
		planDirCard.Content = planDirIn;
		// root.Children.Add(planDirCard);
		System.Threading.Tasks.Task.Run(delegate
		{
			string planDir = "";
			try
			{
				XyDirs.Ensure();
				planDir = XyDirs.PlanDir;
			}
			catch (Exception ex) { planDir = "读取失败：" + ex.Message; }
			string text = planDir + "\n首次运行会把包内 328 个 .fan 方案导入该目录。";
			Dispatcher.DispatchSafe("关于页·方案目录", delegate { try { planDirBody.Text = text; } catch { } });
		});

		// 自定属性 / 自定参数：先显示「统计中…」，读包/统计放后台，回主线程只填文字
		Label attrBody = new Label { Text = "统计中…", FontSize = 12, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
		Border attrCard = new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10, 10)
		};
		VerticalStackLayout attrIn = new VerticalStackLayout { Spacing = 6 };
		attrIn.Children.Add(new Label { Text = "自定属性 / 自定参数", FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });
		attrIn.Children.Add(attrBody);
		attrCard.Content = attrIn;
		// root.Children.Add(attrCard);
		System.Threading.Tasks.Task.Run(delegate
		{
			string line = "";
			string detail = "";
			try
			{
				XyAttrFile.EnsureInstalled();
				line = XyAttr.SummaryLine;
				string apath = XyAttrFile.InstalledAttrPath();
				if (!string.IsNullOrEmpty(apath)) detail = "属性文件：" + apath;
				string ppath = XyAttrFile.InstalledParamPath();
				if (!string.IsNullOrEmpty(ppath)) detail += (detail.Length > 0 ? "\n" : "") + "参数文件：" + ppath;
				if (detail.Length == 0) detail = "XY 里没有这两个文件（用内置表）；打包内置的会在下次启动时补到 XY。";
			}
			catch (Exception ex)
			{
				line = "读取失败：" + ex.Message;
			}
			string text = line + "\n" + detail;
			try
			{
				Dispatcher.DispatchSafe("关于页·属性统计", delegate { try { attrBody.Text = text; } catch { } });
			}
			catch { }
		});

		// 越狱/Filza：直接把沙盒目录露出来，方便用 Filza 拖文件
		string dataDir = "";
		try { dataDir = Microsoft.Maui.Storage.FileSystem.AppDataDirectory; } catch { }
		string xyDir = "";
		try { xyDir = XyDirs.Root; } catch { }
		Border fileCard = Card("文件目录（Filza / 文件 App 可见）",
			"App 数据目录：\n" + dataDir + "\n\nXY 目录（方案组/公式库/分公式）：\n" + xyDir);
		Button copyBtn = new Button { Text = "复制路径", FontSize = 12, HeightRequest = 34, CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF4FF"), TextColor = Color.FromArgb("#1E4FD8") };
		copyBtn.Clicked += async delegate
		{
			try
			{
				await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(xyDir);
				await DisplayAlert("已复制", xyDir, "好");
			}
			catch (Exception ex) { await DisplayAlert("复制失败", ex.Message, "好"); }
		};
		Button filzaBtn = new Button { Text = "用 Filza 打开", FontSize = 12, HeightRequest = 34, CornerRadius = 8, BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White };
		filzaBtn.Clicked += async delegate
		{
			try
			{
				await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(xyDir);
			}
			catch
			{
			}
			// Filza 认 filza://<绝对路径>；先试直接定位到 XY 目录，不行再退回 Filza 首页
			bool opened = false;
			try
			{
				if (!string.IsNullOrEmpty(xyDir))
				{
					await Microsoft.Maui.ApplicationModel.Launcher.Default.OpenAsync(new Uri("filza://" + xyDir));
					opened = true;
				}
			}
			catch
			{
			}
			if (!opened)
			{
				try
				{
					await Microsoft.Maui.ApplicationModel.Launcher.Default.OpenAsync(new Uri("filza://"));
					opened = true;
				}
				catch
				{
				}
			}
			if (!opened) await DisplayAlert("打不开 Filza", "路径已复制：" + xyDir + "\n到 Filza 里粘贴即可。", "好");
		};
		HorizontalStackLayout fileBtns = new HorizontalStackLayout { Spacing = 8, Children = { copyBtn, filzaBtn } };
		Button backBtn = new Button { Text = "复制回跳链接", FontSize = 12, HeightRequest = 34, CornerRadius = 8, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = Color.FromArgb("#1F2A36") };
		backBtn.Clicked += async delegate
		{
			try
			{
				await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync("xiaobo://");
				await DisplayAlert("已复制", "在 Filza/浏览器里打开 xiaobo:// 就能跳回本 App；也可做成快捷指令/书签。", "好");
			}
			catch
			{
			}
		};
		fileBtns.Children.Add(backBtn);
		((VerticalStackLayout)fileCard.Content).Children.Add(fileBtns);
		// root.Children.Add(fileCard);

		// 支持开发者：文字在上，收款二维码图片在下面
		Border supportCard = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Theme.CardStroke,
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 14 },
			Padding = new Thickness(14)
		};
		VerticalStackLayout sup = new VerticalStackLayout { Spacing = 8 };
		sup.Children.Add(new Label { Text = "支持开发者", FontSize = 15, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });
		sup.Children.Add(new Label { Text = "如果这个软件帮到了你，欢迎扫码请我喝杯咖啡 ☕", FontSize = 13, TextColor = Color.FromArgb("#1F2A36"), LineBreakMode = LineBreakMode.WordWrap });
		try
		{
			sup.Children.Add(new Image { Source = "donate_qr.png", HeightRequest = 260, Aspect = Aspect.AspectFit, HorizontalOptions = LayoutOptions.Center });
		}
		catch { }
		sup.Children.Add(new Label { Text = "金额随意，心意最重要。感谢你的支持，我会继续维护更新。", FontSize = 12, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap });
		supportCard.Content = sup;
		root.Children.Add(supportCard);



		Content = new ScrollView { Content = root };
	}

	/// <summary>
	/// 隐藏入口（长按「关于」页标题 0.7 秒）：「清除所有界面记忆」。
	/// 界面记忆只影响控件默认值 —— 不动任何计算逻辑、不改 .fan 方案文件、
	/// 也不碰 AI Key / 彩种 / 主题这些业务设置。
	/// </summary>
	private async System.Threading.Tasks.Task ShowUiMemoryResetAsync()
	{
		string pick = await QFApp.Services.TopChoose.ShowAsync(this, "界面记忆 · 隐藏入口", new[] { "清除所有界面记忆", "清除某一个窗口" }, 0);
		if (pick == "清除所有界面记忆")
		{
			int total = 0;
			try { total = UiState.CountAll(); } catch { }
			bool ok = await DisplayAlertAsync("清除所有界面记忆",
				"将清掉 9 个窗口共 " + total + " 项界面设置（只影响控件默认值，不动计算逻辑、方案文件、AI Key/彩种）。\n\n继续？",
				"清除", "取消");
			if (!ok) return;
			try { UiState.ClearAll(); } catch { }
			await DisplayAlertAsync("已清除", "所有窗口的界面设置已回到默认值；再切换到各窗口看到的就是默认值。", "好");
			return;
		}
		if (pick == "清除某一个窗口")
		{
			string[] wins = new string[9];
			for (int i = 0; i < 9; i++)
			{
				int c = 0;
				try { c = UiState.KeysOf(i + 1).Count; } catch { }
				wins[i] = "窗口" + (i + 1) + "（" + WindowNav.NameOf(i) + "，" + c + " 项）";
			}
			string w = await QFApp.Services.TopChoose.ShowAsync(this, "清除哪个窗口的界面记忆", wins, 0);
			if (string.IsNullOrEmpty(w) || w == "取消") return;
			int idx = Array.IndexOf(wins, w);
			if (idx < 0) return;
			try { UiState.ClearWindow(idx + 1); } catch { }
			await DisplayAlertAsync("已清除", "窗口" + (idx + 1) + " 的界面设置已回到默认值。", "好");
		}
	}

	private static Border Card(string title, string body)
	{
		Border b = new Border
		{
			BackgroundColor = Colors.White,
			StrokeThickness = 0,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10, 10)
		};
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 6 };
		v.Children.Add(new Label { Text = title, FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });
		v.Children.Add(new Label { Text = body, FontSize = 12, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap });
		b.Content = v;
		return b;
	}
}
