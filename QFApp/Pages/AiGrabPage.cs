using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 「📥 AI 抓数据」：极简到只留几个输入 ——
///   1. 类型名（可自己写，也可以从已有的类型里选；旁边显示存到哪儿）
///   2. 网址（一个或多个，一行一个）
///   3. 要抓什么（白话，例如「抓杀半波的数据」「每期的生肖」）
///   4. 结果示例（可选，例如「344 → 杀蓝波」；填了抓得更准，不填也能抓）
///   5. [开始抓取]
/// 点一下以后，打开网页、看内容、找数据、存文件全部交给 AI；成功后只提示一句。
/// 抓完给出「期号 → 值」预览、本次汇总（按出现期数分组）和没抓到的期。
///
/// 界面上不出现任何技术词（没有正则/选择器/列表页/详情页/编码/Header）：
/// 那些都在 <see cref="AiGrab"/> 里内部完成，失败也只回一句人话。
/// </summary>
public class AiGrabPage : ContentPage
{
		private static int _grabNValue = 1;
	private static readonly Color Bg = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color Accent = Color.FromArgb("#2F6BFF");
	private static readonly Color Line = Color.FromArgb("#E8ECF1");
	private static readonly Color OkColor = Color.FromArgb("#1F9D55");
	private static readonly Color BadColor = Color.FromArgb("#D93025");

	/// <summary>类型名：自己写，或点「选已有」从已有类型里挑。</summary>
	private readonly Entry _kind = new Entry
	{
		Placeholder = "例如 一肖、七尾、杀肖",
		FontSize = 14,
		ClearButtonVisibility = ClearButtonVisibility.WhileEditing
	};
	/// <summary>「保存到：XY\自定义统计\<类型>\」——随类型名实时变。</summary>
	private readonly Label _saveTo = new Label
	{
		FontSize = 10.5F,
		TextColor = SubColor,
		LineBreakMode = LineBreakMode.TailTruncation
	};
	/// <summary>网址：一行一个，可以填多个（第一个抓不到会自动换下一个）。</summary>
	private readonly Editor _urls = new Editor
	{
		Placeholder = "一行一个网址\n例如 https://aa.5705755.com/Article/am1x",
		FontSize = 12.5F,
		HeightRequest = 92,
		BackgroundColor = Colors.White,
		AutoSize = EditorAutoSizeOption.Disabled
	};
	/// <summary>要抓什么：白话自由填写。</summary>
	private readonly Editor _want = new Editor
	{
		Placeholder = "例如 抓杀半波的数据、每期开出的生肖、七个尾数",
		FontSize = 13,
		HeightRequest = 62,
		BackgroundColor = Colors.White,
		AutoSize = EditorAutoSizeOption.Disabled
	};
	/// <summary>结果示例（可选）：贴一两行「期号 → 值」，AI 就按这个形态抓。</summary>
	private readonly Editor _sample = new Editor
	{
		Placeholder = "344 → 杀蓝波\n343 → 杀红波",
		FontSize = 12.5F,
		HeightRequest = 58,
		BackgroundColor = Colors.White,
		AutoSize = EditorAutoSizeOption.Disabled
	};
	/// <summary>预览上方那行：「共抓 N 期 / M 条，已保存到 …」。</summary>
	private readonly Label _count = new Label
	{
		FontSize = 11.5F,
		TextColor = OkColor,
		LineBreakMode = LineBreakMode.WordWrap
	};
	/// <summary>抓到的前 10 条（期号 → 值1,值2,…）。</summary>
	private readonly Editor _preview = new Editor
	{
		IsReadOnly = true,
		FontSize = 11.5F,
		FontFamily = "Menlo",
		BackgroundColor = Colors.White,
		HeightRequest = 210,
		AutoSize = EditorAutoSizeOption.Disabled,
		Text = "暂无数据"
	};
	/// <summary>跨期汇总（本次所有期合起来按出现期数分组）。</summary>
	private readonly Editor _summary = new Editor
	{
		IsReadOnly = true,
		FontSize = 11.5F,
		FontFamily = "Menlo",
		BackgroundColor = Colors.White,
		HeightRequest = 170,
		AutoSize = EditorAutoSizeOption.Disabled,
		Text = "暂无统计"
	};
	/// <summary>那一行提示（成功/失败都只有这一句）。</summary>
	private readonly Label _status = new Label
	{
		FontSize = 12,
		TextColor = SubColor,
		LineBreakMode = LineBreakMode.WordWrap
	};
	private readonly Button _run = new Button
	{
		Text = "开始抓取",
		FontSize = 15,
		FontAttributes = FontAttributes.Bold,
		HeightRequest = 46,
		CornerRadius = 12,
		BackgroundColor = Accent,
		TextColor = Colors.White
	};
	private readonly ActivityIndicator _busy = new ActivityIndicator
	{
		IsRunning = false,
		IsVisible = false,
		Color = Accent,
		WidthRequest = 18,
		HeightRequest = 18,
		VerticalOptions = LayoutOptions.Center
	};

	private bool _running;
	private CancellationTokenSource _cts;

	public AiGrabPage()
	{
		Title = "📥 AI 抓数据";
		BackgroundColor = Bg;

		ToolbarItem back = new ToolbarItem { Text = "返回", Order = ToolbarItemOrder.Primary };
		back.Clicked += async delegate
		{
			try { await Navigation.PopModalAsync(); }
			catch
			{
				try { await Navigation.PopAsync(); } catch { }
			}
		};
		ToolbarItems.Add(back);

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(10, 8, 10, 16) };

		root.Children.Add(new Label
		{
			Text = "📥 AI 抓数据",
			FontSize = 17,
			FontAttributes = FontAttributes.Bold,
			TextColor = TitleColor
		});

		// ---------------- 1. 类型名（+ 保存到） ----------------
		VerticalStackLayout kindBox = new VerticalStackLayout { Spacing = 6 };
		kindBox.Children.Add(Caption("类型名"));
		Grid kindRow = new Grid { ColumnSpacing = 8 };
		kindRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		kindRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		kindRow.Add(_kind, 0, 0);
		Button pickKind = new Button
		{
			Text = "选已有 ▾",
			FontSize = 11,
			HeightRequest = 36,
			Padding = new Thickness(10, 0),
			CornerRadius = 9,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor,
			VerticalOptions = LayoutOptions.Center
		};
		pickKind.Clicked += async delegate { await PickKindAsync(); };
		kindRow.Add(pickKind, 1, 0);
		kindBox.Children.Add(kindRow);
		kindBox.Children.Add(_saveTo);
		_kind.TextChanged += delegate { RefreshSaveTo(); };
		root.Children.Add(Card(kindBox));
		// 抓取期数（用户要求：看得见、能改）：类型下面单独一行
		VerticalStackLayout pBox = new VerticalStackLayout { Spacing = 6 };
		Grid nRow = new Grid { ColumnSpacing = 8 };
		nRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		nRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		nRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		nRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		nRow.Add(new Label { Text = "抓取期数", FontSize = 13, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		Entry grabN = new Entry { Text = "1", Keyboard = Keyboard.Numeric, WidthRequest = 64, FontSize = 14, HorizontalTextAlignment = TextAlignment.Center };
		nRow.Add(grabN, 1, 0);
		Button minus = new Button { Text = "−", FontSize = 14, WidthRequest = 34, HeightRequest = 34, CornerRadius = 8, Padding = 0, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
		Button plus = new Button { Text = "＋", FontSize = 14, WidthRequest = 34, HeightRequest = 34, CornerRadius = 8, Padding = 0, BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor };
		HorizontalStackLayout step = new HorizontalStackLayout { Spacing = 4 };
		step.Children.Add(minus);
		step.Children.Add(plus);
		step.Children.Add(new Label { Text = "期（1~10）", FontSize = 11, TextColor = SubColor, VerticalOptions = LayoutOptions.Center });
		nRow.Add(step, 2, 0);
		pBox.Children.Add(nRow);
		Label periodInfo = new Label { FontSize = 13, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1B3A8B"), LineBreakMode = LineBreakMode.WordWrap };
		pBox.Children.Add(periodInfo);
		UpdateGrabPeriodInfo(periodInfo, grabN);
		minus.Clicked += delegate { try { int v; if (!int.TryParse((grabN.Text ?? "").Trim(), out v)) v = 1; grabN.Text = Math.Max(1, v - 1).ToString(); } catch { } };
		plus.Clicked += delegate { try { int v; if (!int.TryParse((grabN.Text ?? "").Trim(), out v)) v = 1; grabN.Text = Math.Min(10, v + 1).ToString(); } catch { } };
		grabN.TextChanged += delegate
		{
			try { int v; if (int.TryParse((grabN.Text ?? "").Trim(), out v)) _grabNValue = Math.Max(1, Math.Min(10, v)); } catch { }
			UpdateGrabPeriodInfo(periodInfo, grabN);
		};
		root.Children.Add(Card(pBox));

		// ---------------- 2. 网址 ----------------
		VerticalStackLayout urlBox = new VerticalStackLayout { Spacing = 6 };
		urlBox.Children.Add(Caption("网址（一行一个，可以填多个）"));
		urlBox.Children.Add(_urls);
		root.Children.Add(Card(urlBox));

		// ---------------- 3. 要抓什么 ----------------
		VerticalStackLayout wantBox = new VerticalStackLayout { Spacing = 6 };
		wantBox.Children.Add(Caption("要抓什么"));
		wantBox.Children.Add(_want);
		root.Children.Add(Card(wantBox));

		// ---------------- 3.5 结果示例（可选） ----------------
		// 用户贴一两行「344 → 杀蓝波」这种期望格式，AI 就按这个形态抓；不填也能跑。
		VerticalStackLayout sampleBox = new VerticalStackLayout { Spacing = 6 };
		sampleBox.Children.Add(Caption("结果示例（可选）"));
		sampleBox.Children.Add(_sample);
		root.Children.Add(Card(sampleBox));

		// ---------------- 4. 开始抓取 + 一句话提示 ----------------
		_run.Clicked += async delegate { await RunAsync(); };
		root.Children.Add(_run);

		HorizontalStackLayout statusRow = new HorizontalStackLayout { Spacing = 6 };
		statusRow.Children.Add(_busy);
		statusRow.Children.Add(_status);
		root.Children.Add(statusRow);

		// ---------------- 结果预览 ----------------
		VerticalStackLayout previewBox = new VerticalStackLayout { Spacing = 6 };
		previewBox.Children.Add(Caption("结果预览（前 10 条）"));
		previewBox.Children.Add(_count);
		previewBox.Children.Add(_preview);
		root.Children.Add(Card(previewBox));

		// ---------------- 本次汇总 ----------------
		VerticalStackLayout sumBox = new VerticalStackLayout { Spacing = 6 };
		sumBox.Children.Add(Caption("本次汇总"));
		sumBox.Children.Add(_summary);
		root.Children.Add(Card(sumBox));

		Content = new ScrollView { Content = root };
		RefreshSaveTo();
	}

	// ------------------------------------------------------------------ 小控件

	private static Label Caption(string text)
	{
		return new Label { Text = text, FontSize = 12, TextColor = TitleColor, FontAttributes = FontAttributes.Bold };
	}

	private static Border Card(View content)
	{
		return new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Line,
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(12, 10),
			Content = content
		};
	}

	/// <summary>「保存到：XY\自定义统计\<类型>\」跟着类型名实时变。</summary>
	private void RefreshSaveTo()
	{
		string kind = (_kind.Text ?? "").Trim();
		_saveTo.Text = kind.Length == 0
			? "保存到：XY\\自定义统计\\（先填类型名）\\"
			: "保存到：" + AiGrab.DisplayDir(kind);
	}

	/// <summary>从已有类型里挑一个（也可以不挑，自己写）。</summary>
	private async Task PickKindAsync()
	{
		try
		{
			List<string> kinds = AiGrab.KnownKinds();
			if (kinds.Count == 0) return;
			string pick = await QFApp.Services.TopChoose.ShowAsync(this, "选一个已有的类型", kinds, 0);
			if (string.IsNullOrEmpty(pick) || pick == "取消") return;
			_kind.Text = pick;
		}
		catch
		{
		}
	}

	// ------------------------------------------------------------------ 抓取

	/// <summary>开奖记录里最新「已开出」的一期。</summary>
	private static Draw LatestDrawn()
	{
		try
		{
			for (int i = DrawStore.Rows.Count - 1; i >= 0; i--)
			{
				Draw d = DrawStore.Rows[i];
				if (d != null && d.Balls != null && d.Balls.Length >= 7 && d.Balls[0] >= 1) return d;
			}
		}
		catch { }
		return null;
	}

	private static int ParseGrabN() { return Math.Max(1, Math.Min(10, _grabNValue)); }

	/// <summary>只读文案：本期抓 347 期（最新开出 346 期）；连抓 N 期时 本期抓 347 期 × 3（345~347）。</summary>
	private void UpdateGrabPeriodInfo(Label label, Entry n)
	{
		try
		{
			Draw latest = LatestDrawn();
			if (latest == null) { label.Text = "开奖记录里没有最新一期，请先更新数据"; return; }
			int target = 0;
			int.TryParse(DrawText.NextPeriod(latest).Trim().TrimStart('0'), out target);
			int wantN = 1;
			try { int.TryParse((n.Text ?? "").Trim(), out wantN); } catch { }
			wantN = Math.Max(1, Math.Min(10, wantN));
			int from = Math.Max(1, target - wantN + 1);
			label.Text = wantN <= 1
				? ("本期抓 " + target + " 期（最新开出 " + latest.Period + " 期）")
				: ("本期抓 " + target + " 期 × " + wantN + "（" + from + "~" + target + "）");
		}
		catch { }
	}

	private async Task RunAsync()
	{
		if (_running) return;

		string kind = (_kind.Text ?? "").Trim();
		string urls = _urls.Text ?? "";
		string want = (_want.Text ?? "").Trim();
		string sample = _sample.Text ?? "";
		if (kind.Length == 0)
		{
			ShowHint("❌ 先填一下类型名（比如 一肖、七尾）。", false);
			return;
		}
		if (want.Length == 0)
		{
			ShowHint("❌ 再填一下要抓什么（比如 每期的生肖）。", false);
			return;
		}
		if (urls.Trim().Length == 0)
		{
			ShowHint("❌ 先填网址，一行一个。", false);
			return;
		}

		_running = true;
		_run.IsEnabled = false;
		_run.Text = "抓取中…";
		_busy.IsVisible = true;
		_busy.IsRunning = true;
		_status.Text = "正在准备…";
		_status.TextColor = SubColor;
		_preview.Text = "";
		_count.Text = "";
		_summary.Text = "";
		_cts = new CancellationTokenSource();

		try
		{
			// 抓取流程也走一次「中断/暂停」检查点：先把上一次点过的「停止」清掉，免得刚点开始就被打断
			try { XyProgress.ResetCancel(); } catch { }
			Progress<string> progress = new Progress<string>(delegate (string s)
			{
				try
				{
					_status.Text = s;
					_status.TextColor = SubColor;
				}
				catch
				{
				}
			});

			if (LatestDrawn() == null) { ShowHint("开奖记录里没有最新一期，请先更新数据", false); return; }
			int grabPeriods = ParseGrabN();
			AiGrabResult r = await AiGrab.RunAsync(kind, urls, want, progress, _cts.Token, sample, grabPeriods);
			ShowHint(r.Message, r.Ok);
			if (r.Ok)
			{
				// 抓的是开奖数据类：抓完刷新开奖记录，界面立刻能看到新一期
				try
				{
					if (!string.IsNullOrEmpty(kind) && (kind.IndexOf("开奖", StringComparison.Ordinal) >= 0 || kind.IndexOf("号码", StringComparison.Ordinal) >= 0))
						await DrawStore.LoadAsync(true);
				}
				catch { }
				_count.Text = r.CountLine;
				_preview.Text = PreviewText(r);
				_summary.Text = SummaryText(r);
			}
			else
			{
				_count.Text = "";
				_preview.Text = "暂无数据";
				_summary.Text = "暂无统计";
			}
		}
		catch (OperationCanceledException)
		{
			ShowHint("已停止。", false);
		}
		catch
		{
			// 任何异常都不给用户看技术文本：只留一句人话
			ShowHint("❌ 出了点小问题，稍等一下再点一次。", false);
		}
		finally
		{
			try { _cts?.Dispose(); } catch { }
			_cts = null;
			_running = false;
			_run.IsEnabled = true;
			_run.Text = "开始抓取";
			_busy.IsRunning = false;
			_busy.IsVisible = false;
		}
	}

	/// <summary>结果预览：每条一行「期号 → 值1,值2,…」，最多 10 条。</summary>
	private static string PreviewText(AiGrabResult r)
	{
		StringBuilder sb = new StringBuilder();
		int n = 0;
		foreach (AiGrabEntry e in r.Entries)
		{
			if (n >= AiGrab.MaxPreview) break;
			sb.Append(e.Line).Append('\n');
			n++;
		}
		if (r.Entries.Count > n)
			sb.Append("……还有 ").Append(r.Entries.Count - n).Append(" 期（已全部保存）\n");
		return sb.ToString().TrimEnd();
	}

	/// <summary>汇总区：跨期汇总 + 没抓到的期（「344 期没抓到」）。</summary>
	private static string SummaryText(AiGrabResult r)
	{
		StringBuilder sb = new StringBuilder();
		sb.Append(r.Summary ?? "");
		if (r.MissingPeriods.Count > 0)
		{
			if (sb.Length > 0) sb.Append("\n\n");
			foreach (int p in r.MissingPeriods)
			{
				sb.Append(p).Append(" 期没抓到\n");
			}
		}
		string text = sb.ToString().TrimEnd();
		return text.Length > 0 ? text : "没有汇总（这次没有抓到数据）。";
	}

	private void ShowHint(string text, bool ok)
	{
		try
		{
			_status.Text = text ?? "";
			_status.TextColor = ok ? OkColor : BadColor;
		}
		catch
		{
		}
	}
}
