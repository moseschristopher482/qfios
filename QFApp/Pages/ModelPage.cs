using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Storage;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>模型管理：下载 / 删除本地模型（GGUF）。</summary>
public class ModelPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F5F6F8");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color Accent = Color.FromArgb("#2F6BFF");

	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 10 };
	private readonly VerticalStackLayout _extra = new VerticalStackLayout { Spacing = 8 };
	private readonly Label _hint = new Label { FontSize = 11, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
	private readonly Dictionary<string, (ProgressBar bar, Label txt, Button btn, Button use)> _rows = new();
	private CancellationTokenSource _cts;

	public ModelPage()
	{
		Title = "模型管理";
		ToolbarItem close = new ToolbarItem { Text = "返回", Order = ToolbarItemOrder.Primary };
		close.Clicked += async delegate
		{
			try { await Navigation.PopModalAsync(); } catch { }
		};
		ToolbarItems.Add(close);

		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(14) };
		Grid head = new Grid { ColumnSpacing = 8 };
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		head.Add(new Label
		{
			Text = "本地模型",
			FontSize = 16,
			FontAttributes = FontAttributes.Bold,
			TextColor = TitleColor,
			VerticalOptions = LayoutOptions.Center
		}, 0, 0);
		Button back = new Button
		{
			Text = "← 返回",
			FontSize = 13,
			HeightRequest = 32,
			Padding = new Thickness(10, 0),
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		back.Clicked += async delegate
		{
			try { await Navigation.PopModalAsync(); }
			catch
			{
				try { await Navigation.PopAsync(); } catch { }
			}
		};
		head.Add(back, 1, 0);
		root.Children.Add(head);
		Button importBtn = new Button
		{
			Text = "📥 导入模型文件（.gguf）",
			FontSize = 13,
			CornerRadius = 8,
			HeightRequest = 40,
			BackgroundColor = Color.FromArgb("#EEF2F8"),
			TextColor = TitleColor
		};
		importBtn.Clicked += async delegate { await ImportModelAsync(); };
		root.Children.Add(importBtn);

		_hint.Text = "下载后保存在本机（App 数据目录 models 下），供本地推理使用。\n" +
			"推理引擎接入后，这里下载的模型会被自动使用；没接入之前也可以先下好备用。";
		root.Children.Add(_hint);

		foreach (LocalModelStore.ModelInfo m in LocalModelStore.Builtin) root.Children.Add(BuildRow(m));
		root.Children.Add(_list);
		root.Children.Add(new Label { Text = "已导入的其它模型", FontSize = 12, TextColor = SubColor, Margin = new Thickness(0, 8, 0, 0) });
		root.Children.Add(_extra);

		Button refresh = new Button
		{
			Text = "⟳ 刷新状态",
			FontSize = 13,
			HeightRequest = 38,
			CornerRadius = 10,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		refresh.Clicked += delegate { Refresh(); };
		root.Children.Add(refresh);

		Content = new ScrollView { Content = root };
		Refresh();
	}

	private View BuildRow(LocalModelStore.ModelInfo m)
	{
		Border card = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E3E9F2"),
			StrokeThickness = 1,
			StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(12)
		};

		VerticalStackLayout v = new VerticalStackLayout { Spacing = 6 };
		v.Children.Add(new Label { Text = m.Name, FontSize = 14, TextColor = TitleColor, FontAttributes = FontAttributes.Bold });
		v.Children.Add(new Label { Text = m.Note, FontSize = 11, TextColor = SubColor });

		ProgressBar bar = new ProgressBar { Progress = 0, HeightRequest = 4, ProgressColor = Accent, IsVisible = false };
		Label txt = new Label { Text = "", FontSize = 11, TextColor = SubColor };

		Button btn = new Button
		{
			Text = "下载",
			FontSize = 13,
			HeightRequest = 36,
			WidthRequest = 96,
			CornerRadius = 18,
			BackgroundColor = Accent,
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.Start
		};
		btn.Clicked += async delegate { await ToggleAsync(m); };

		Button use = new Button
		{
			Text = "使用",
			FontSize = 12,
			HeightRequest = 30,
			Padding = new Thickness(12, 0),
			CornerRadius = 15,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor,
			HorizontalOptions = LayoutOptions.Start
		};
		use.Clicked += delegate
		{
			try
			{
				Microsoft.Maui.Storage.Preferences.Set("local_model_file", m.FileName);
				try { NativeLlama.Unload(); } catch { }
				Refresh();
			}
			catch
			{
			}
		};

		HorizontalStackLayout btnRow = new HorizontalStackLayout { Spacing = 8 };
		btnRow.Children.Add(btn);
		btnRow.Children.Add(use);
		v.Children.Add(bar);
		v.Children.Add(txt);
		v.Children.Add(btnRow);
		card.Content = v;
		_rows[m.FileName] = (bar, txt, btn, use);
		return card;
	}

	/// <summary>从 App 内置文件浏览器的 XY 目录里挑一个 .gguf 复制进模型目录（不用 iOS 的文档选择器）。</summary>
	private async Task ImportModelAsync()
	{
		try
		{
			string picked = await FilesPage.PickAsync(this, "选择模型文件（.gguf）", ".gguf");
			if (string.IsNullOrEmpty(picked)) return;
			string target = Path.Combine(LocalModelStore.Dir, Path.GetFileName(picked));
			File.Copy(picked, target, true);
			_hint.Text = "已导入：" + Path.GetFileName(picked)
				+ "\n提示：外部文件先放进「文件」App 里的 XY 目录（或 AI 页的 Inbox），再从这里选。";
			Refresh();
		}
		catch (Exception ex)
		{
			await DisplayAlert("导入失败", ex.Message, "好");
		}
	}

	private void Refresh()
	{
		foreach (LocalModelStore.ModelInfo m in LocalModelStore.Builtin)
		{
			if (!_rows.TryGetValue(m.FileName, out var r)) continue;
			if (LocalModelStore.IsDownloaded(m))
			{
				long mb = LocalModelStore.DownloadedBytes(m) / 1048576;
				r.txt.Text = "已下载 " + mb + " MB";
				r.btn.Text = "删除";
				r.btn.BackgroundColor = Color.FromArgb("#EEF2F6");
				r.btn.TextColor = TitleColor;
				r.bar.IsVisible = false;
				string curSel = "";
				try { curSel = Microsoft.Maui.Storage.Preferences.Get("local_model_file", ""); } catch { }
				if (string.IsNullOrEmpty(curSel))
				{
					string biggest = "";
					long bl = 0;
					foreach (LocalModelStore.ModelInfo mm in LocalModelStore.Builtin)
					{
						if (!LocalModelStore.IsDownloaded(mm)) continue;
						long len = LocalModelStore.DownloadedBytes(mm);
						if (len > bl) { bl = len; biggest = mm.FileName; }
					}
					curSel = biggest;
				}
				r.use.IsVisible = true;
				if (curSel == m.FileName)
				{
					r.use.Text = "✓ 当前";
					r.use.BackgroundColor = Color.FromArgb("#2F6BFF");
					r.use.TextColor = Colors.White;
				}
				else
				{
					r.use.Text = "使用";
					r.use.BackgroundColor = Color.FromArgb("#EEF2F6");
					r.use.TextColor = TitleColor;
				}
			}
			else
			{
				long have = LocalModelStore.DownloadedBytes(m);
				r.txt.Text = have > 0 ? ("已下 " + (have / 1048576) + " MB，可继续") : "未下载";
				r.use.IsVisible = false;
				r.btn.Text = have > 0 ? "继续下载" : "下载";
				r.btn.BackgroundColor = Accent;
				r.btn.TextColor = Colors.White;
				r.bar.IsVisible = have > 0;
			}
		}
		List<string> installed = LocalModelStore.Installed();
		_hint.Text = "模型目录：" + LocalModelStore.Dir + "\n已装 " + installed.Count + " 个模型文件。";
		BuildExtraRows(installed);
	}

	/// <summary>列出所有不在内置列表里的 .gguf（自己导入的），每个都能「使用/删除」。</summary>
	private void BuildExtraRows(List<string> installed)
	{
		_extra.Children.Clear();
		string cur = "";
		try { cur = Microsoft.Maui.Storage.Preferences.Get("local_model_file", ""); } catch { }
		HashSet<string> builtin = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (LocalModelStore.ModelInfo m in LocalModelStore.Builtin) builtin.Add(m.FileName);

		int n = 0;
		foreach (string file in installed)
		{
			if (builtin.Contains(file)) continue;
			string path = Path.Combine(LocalModelStore.Dir, file);
			long mb = 0;
			try { mb = new FileInfo(path).Length / 1048576; } catch { }
			if (mb < 20) continue;   // 太小的不是模型

			Border card = new Border
			{
				BackgroundColor = Colors.White,
				Stroke = Color.FromArgb("#E3E9F2"),
				StrokeThickness = 1,
				StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 10 },
				Padding = new Thickness(10, 8)
			};
			VerticalStackLayout v = new VerticalStackLayout { Spacing = 6 };
			v.Children.Add(new Label { Text = file, FontSize = 12, TextColor = TitleColor });
			v.Children.Add(new Label { Text = "已导入 " + mb + " MB", FontSize = 11, TextColor = SubColor });

			HorizontalStackLayout btns = new HorizontalStackLayout { Spacing = 8 };
			Button use = new Button
			{
				Text = cur == file ? "✓ 当前" : "使用",
				FontSize = 12,
				HeightRequest = 30,
				Padding = new Thickness(12, 0),
				CornerRadius = 15,
				BackgroundColor = cur == file ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#EEF2F6"),
				TextColor = cur == file ? Colors.White : TitleColor
			};
			string captured = file;
			use.Clicked += delegate
			{
				try
				{
					Microsoft.Maui.Storage.Preferences.Set("local_model_file", captured);
					try { NativeLlama.Unload(); } catch { }
					Refresh();
				}
				catch
				{
				}
			};
			Button del = new Button
			{
				Text = "删除",
				FontSize = 12,
				HeightRequest = 30,
				Padding = new Thickness(12, 0),
				CornerRadius = 15,
				BackgroundColor = Color.FromArgb("#EEF2F6"),
				TextColor = TitleColor
			};
			del.Clicked += async delegate
			{
				bool ok = await DisplayAlert("删除模型", "确定删除 " + captured + " ？", "删除", "取消");
				if (!ok) return;
				try { File.Delete(Path.Combine(LocalModelStore.Dir, captured)); } catch { }
				try
				{
					if (Microsoft.Maui.Storage.Preferences.Get("local_model_file", "") == captured)
						Microsoft.Maui.Storage.Preferences.Set("local_model_file", "");
				}
				catch
				{
				}
				Refresh();
			};
			btns.Children.Add(use);
			btns.Children.Add(del);
			v.Children.Add(btns);
			card.Content = v;
			_extra.Children.Add(card);
			n++;
		}
		if (n == 0)
		{
			_extra.Children.Add(new Label { Text = "（没有额外导入的模型）", FontSize = 11, TextColor = SubColor });
		}
	}

	private async Task ToggleAsync(LocalModelStore.ModelInfo m)
	{
		if (LocalModelStore.IsDownloaded(m))
		{
			bool ok = await DisplayAlert("删除模型", "确定删除 " + m.Name + " ？", "删除", "取消");
			if (!ok) return;
			LocalModelStore.Delete(m);
			Refresh();
			return;
		}

		// 已在下载 → 这个按钮变成「取消」
		LocalModelStore.Job running = LocalModelStore.JobOf(m.FileName);
		if (running != null && running.State == "downloading")
		{
			LocalModelStore.CancelDownload(m);
			if (_rows.TryGetValue(m.FileName, out var rc)) rc.txt.Text = "已取消，可继续";
			return;
		}

		// 后台下载：不 await，离开页面也继续；页面只负责显示进度
		bool started = LocalModelStore.StartDownload(m);
		if (_rows.TryGetValue(m.FileName, out var r0))
		{
			r0.bar.IsVisible = true;
			r0.btn.Text = started ? "下载中…" : "已在下载";
			r0.btn.IsEnabled = true;
		}
		StartWatch();
	}

	private IDispatcherTimer _watch;

	/// <summary>每 500ms 把后台下载进度刷到界面；页面关掉就停。</summary>
	private void StartWatch()
	{
		try
		{
			if (_watch != null) return;
			_watch = Dispatcher.CreateTimer();
			_watch.Interval = TimeSpan.FromMilliseconds(500);
			_watch.Tick += delegate { TickWatch(); };
			_watch.Start();
		}
		catch
		{
		}
	}

	/// <summary>把 LocalModelStore 里的后台任务状态刷到行上。</summary>
	private void TickWatch()
	{
		bool any = false;
		foreach (LocalModelStore.ModelInfo m in LocalModelStore.Builtin)
		{
			if (!_rows.TryGetValue(m.FileName, out var r)) continue;
			LocalModelStore.Job j = LocalModelStore.JobOf(m.FileName);
			if (j == null) continue;
			if (j.State == "downloading")
			{
				any = true;
				r.bar.IsVisible = true;
				r.bar.Progress = j.Pct;
				r.txt.Text = (j.Pct * 100).ToString("0.0") + "%（后台下载中，可返回）";
				r.btn.Text = "取消";
			}
			else if (j.State == "done")
			{
				j.State = "";
				Refresh();
			}
			else if (j.State == "error")
			{
				any = true;
				r.txt.Text = "下载失败：" + j.Error;
				r.btn.Text = "重试";
				j.State = "";
			}
			else if (j.State == "cancel")
			{
				j.State = "";
				Refresh();
			}
		}
		if (!any && _watch != null) { _watch.Stop(); _watch = null; }
	}
	
	protected override void OnAppearing()
	{
		base.OnAppearing();
		Refresh();
		foreach (LocalModelStore.ModelInfo m in LocalModelStore.Builtin)
		{
			LocalModelStore.Job j = LocalModelStore.JobOf(m.FileName);
			if (j != null && j.State == "downloading") { StartWatch(); break; }
		}
	}

	protected override void OnDisappearing()
	{
		base.OnDisappearing();
		if (_watch != null) { _watch.Stop(); _watch = null; }
	}

}
