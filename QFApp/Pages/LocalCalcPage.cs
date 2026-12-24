using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>本地计算：读开奖记录 -> 属性 -> 公式池 -> 分组 -> 结果综合，全程离线。</summary>
public class LocalCalcPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private sealed class DrawRow
	{
		public string Date;
		public int Period;
		public int[] Balls = new int[7];
		public int Total;

		public string Label => Date + "  " + Period.ToString("000") + "期";
	}

	private readonly List<DrawRow> _rows = new List<DrawRow>();
	private readonly Picker _picker = new Picker { Title = "选择期次" };
	private readonly Picker _class = new Picker { Title = "公式类", WidthRequest = 140 };
	private readonly Label _classInfo = new Label { FontSize = 12, TextColor = SubColor };
	private readonly Label _result = new Label
	{
		FontSize = 14,
		TextColor = TitleColor,
		FontFamily = "Menlo", LineHeight = 1.35,
		LineBreakMode = LineBreakMode.WordWrap
	};
	private readonly Label _hint = new Label { FontSize = 12, TextColor = SubColor };

	private static List<int[]> _pool;

	public LocalCalcPage()
	{
		Title = "本地计算";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(16, 8, 16, 24) };
		root.Children.Add(new Label
		{
			Text = "本地计算（离线）",
			FontSize = 22,
			FontAttributes = FontAttributes.Bold,
			TextColor = TitleColor
		});
		root.Children.Add(_hint);

		Border box = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(14)
		};
		VerticalStackLayout form = new VerticalStackLayout { Spacing = 10 };
		form.Children.Add(new Label { Text = "用哪一期的数据算下一期", FontSize = 13, TextColor = SubColor });
		form.Children.Add(_picker);

		// 公式类：模数由类决定（原版 nGongShiMo = 类的 m_nTotal）
		foreach (string cn in MxyEngine.ClassNames) _class.Items.Add(cn);
		_class.SelectedIndex = 0;
		_class.SelectedIndexChanged += delegate { UpdateClassInfo(); };
		form.Children.Add(new Label { Text = "公式类（决定模数）", FontSize = 13, TextColor = SubColor });
		HorizontalStackLayout cl = new HorizontalStackLayout { Spacing = 10 };
		cl.Children.Add(_class);
		cl.Children.Add(_classInfo);
		form.Children.Add(cl);
		UpdateClassInfo();
		Button run = new Button { Text = "开始计算", BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White, CornerRadius = 10 };
		run.Clicked += delegate { _ = ComputeAsync(); };
		form.Children.Add(run);
		Button upd = new Button { Text = "更新开奖数据", BackgroundColor = Color.FromArgb("#EEF2F6"), TextColor = TitleColor, CornerRadius = 10 };
		upd.Clicked += delegate { _ = UpdateDataAsync(true); };
		form.Children.Add(upd);
		Button self = new Button { Text = "对比原版结果（自检）", BackgroundColor = Color.FromArgb("#FFF2F2"), TextColor = Color.FromArgb("#C62828"), CornerRadius = 10 };
		self.Clicked += delegate { _ = RunSelfTestAsync(); };
		form.Children.Add(self);
		Button def = new Button { Text = "导入计算项定义（换肖用）", BackgroundColor = Color.FromArgb("#F3F7EE"), TextColor = Color.FromArgb("#2E7D32"), CornerRadius = 10 };
		def.Clicked += delegate { _ = ImportDefAsync(); };
		form.Children.Add(def);
		Button imp = new Button { Text = "导入同一批公式计算", BackgroundColor = Color.FromArgb("#F1F6FF"), TextColor = Color.FromArgb("#1E4FD8"), CornerRadius = 10 };
		imp.Clicked += delegate { _ = OpenImportAsync(); };
		form.Children.Add(imp);
		box.Content = form;
		root.Children.Add(box);

		Border outBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(14)
		};
		outBox.Content = _result;
		root.Children.Add(outBox);

		Content = new ScrollView { Content = root };
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (_rows.Count > 0) return;
		await LoadAsync();
		// 每次进入自动检查一次更新（失败静默，不影响离线计算）
		await UpdateDataAsync(false);
	}

	private async Task LoadAsync()
	{
		try
		{
			_hint.Text = "正在读取开奖记录…";
			string text = await DrawData.LoadAsync();
			LoadText(text);
			FillPicker();
			UpdateHint();
			if (_result.Text == null)
			{
				_result.Text = "请选择一期";
			}
		}
		catch (Exception ex)
		{
			_hint.Text = "读取失败：" + ex.Message;
		}
	}

	private void UpdateHint()
	{
		if (_rows.Count == 0)
		{
			_hint.Text = "没有可用的开奖记录";
			return;
		}
		_hint.Text = "共 " + _rows.Count + " 期（" + _rows[0].Date + " ~ "
			+ _rows[_rows.Count - 1].Date + "）；公式池 " + PoolCount + " 条"
			+ (DrawData.LastSource.Length > 0 ? "；数据源 " + DrawData.LastSource : "");
	}

	private async Task UpdateDataAsync(bool showResult)
	{
		_hint.Text = "正在联网更新开奖数据…";
		bool ok = false;
		try
		{
			ok = await DrawData.UpdateAsync();
		}
		catch
		{
		}
		if (ok)
		{
			string text = await DrawData.LoadAsync();
			LoadText(text);
			FillPicker();
			UpdateHint();
			if (showResult)
			{
				await DisplayAlertAsync("更新成功", "已更新到最新开奖记录。\n来源：" + DrawData.LastSource + "\n" + _hint.Text, "好");
			}
		}
		else
		{
			UpdateHint();
			if (showResult)
			{
				await DisplayAlertAsync("没有更新", "已经是最新数据，或网络暂时不通。\n" + _hint.Text, "好");
			}
		}
	}

	public void LoadText(string text)
	{
		_rows.Clear();
		string[] lines = text.Split('\n');
		foreach (string raw in lines)
		{
			string line = raw.Trim();
			if (line.Length < 20) continue;
			string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			if (parts.Length < 9) continue;
			DateTime dt;
			if (!DateTime.TryParseExact(parts[0], "yyyy-MM-dd", CultureInfo.InvariantCulture,
				DateTimeStyles.None, out dt)) continue;
			int period;
			if (!int.TryParse(parts[1], out period)) continue;
			DrawRow row = new DrawRow { Date = parts[0], Period = period };
			bool ok = true;
			for (int i = 0; i < 7; i++)
			{
				int n;
				if (!int.TryParse(parts[2 + i], out n)) { ok = false; break; }
				row.Balls[i] = n;
				row.Total += n;
			}
			if (ok) _rows.Add(row);
		}
	}

	private int ClassMod()
	{
		int i = _class.SelectedIndex;
		return (i >= 0 && i < MxyEngine.ClassMods.Length) ? MxyEngine.ClassMods[i] : 49;
	}

	private void UpdateClassInfo()
	{
		int i = _class.SelectedIndex;
		if (i < 0 || i >= MxyEngine.ClassNames.Length) { _classInfo.Text = "模 49"; return; }
		int mo = MxyEngine.ClassMods[i];
		_classInfo.Text = MxyEngine.ClassNames[i] + " · 模 " + mo + " · 结果 1.." + mo;
	}

	private void FillPicker()
	{
		_picker.Items.Clear();
		int from = Math.Max(0, _rows.Count - 40);
		for (int i = from; i < _rows.Count; i++)
		{
			_picker.Items.Add(_rows[i].Label);
		}
		_picker.SelectedIndex = _picker.Items.Count - 1;
	}

	private static int PoolCount => _pool == null ? 0 : _pool.Count;

	private void EnsurePool()
	{
		if (_pool == null)
		{
			_pool = MxyEngine.BuildPool();
		}
	}

	private async Task OpenImportAsync()
	{
		if (_rows.Count == 0)
		{
			await DisplayAlertAsync("提示", "请先载入开奖记录。", "好");
			return;
		}
		int sel = _picker.SelectedIndex;
		if (sel < 0)
		{
			await DisplayAlertAsync("提示", "先选一期。", "好");
			return;
		}
		int index = Math.Max(0, _rows.Count - 40) + sel;
		DrawRow cur = _rows[index];
		DrawRow prev = index > 0 ? _rows[index - 1] : null;
		DrawRow next = index + 1 < _rows.Count ? _rows[index + 1] : null;
		string[] d = cur.Date.Split('-');

		DrawInput input = new DrawInput();
		input.Date = cur.Date;
		input.Period = cur.Period;
		input.Balls = cur.Balls;
		input.PrevTotal = prev != null ? prev.Total : 0;
		input.Year = int.Parse(d[0]);
		input.Month = int.Parse(d[1]);
		input.Day = int.Parse(d[2]);
		if (next != null)
		{
			input.NextDate = next.Date;
			input.NextPeriod = next.Period;
			input.NextBalls = next.Balls;
		}
		await Navigation.PushAsync(new ImportCalcPage(input));
	}

	private async Task ImportDefAsync()
	{
		try
		{
			// 用 App 内置文件浏览器，不调 iOS 的文档选择器
			string picked = await FilesPage.PickAsync(this, "选择计算项定义文件", ".txt|.xyk|.nq");
			if (string.IsNullOrEmpty(picked)) return;
			bool ok = await CalcItemStore.LoadFromFileAsync(picked);
			await DisplayAlertAsync("计算项定义", ok ? ("已导入并生效：生肖表已按此文件计算\n" + CalcItemStore.Source) : "解析失败：文件里找不到「自定义选项＝生肖」段", "好");
		}
		catch (Exception ex)
		{
			await DisplayAlertAsync("导入失败", ex.Message, "好");
		}
	}

	private async Task RunSelfTestAsync()
	{
		_hint.Text = "正在跑对比自检…";
		string report;
		try
		{
			report = await SelfTest.RunAsync();
		}
		catch (Exception ex)
		{
			report = "自检出错：" + ex.Message;
		}
		UpdateHint();
		_result.Text = report;
		await DisplayAlertAsync("对比自检", report, "好");
	}

	private async Task ComputeAsync()
	{
		if (_rows.Count == 0)
		{
			await DisplayAlertAsync("提示", "请先载入开奖记录。", "好");
			return;
		}
		int sel = _picker.SelectedIndex;
		if (sel < 0)
		{
			await DisplayAlertAsync("提示", "先选一期。", "好");
			return;
		}
		int index = Math.Max(0, _rows.Count - 40) + sel;
		DrawRow cur = _rows[index];
		int prevTotal = index > 0 ? _rows[index - 1].Total : 0;
		string[] d = cur.Date.Split('-');

		await Task.Run(delegate
		{
			EnsurePool();
			int[] attrs = MxyEngine.Attributes(cur.Balls, true, cur.Period, prevTotal,
				int.Parse(d[0]), int.Parse(d[1]), int.Parse(d[2]));
			int[] res = MxyEngine.EvalAll(attrs, _pool, ClassMod());
			int[] sel2 = MxyEngine.Synthesize(res, 10, 3);
			string body = MxyEngine.Describe(sel2);

			DrawRow next = index + 1 < _rows.Count ? _rows[index + 1] : null;
			string tail = "";
			if (next != null)
			{
				int target = next.Balls[5];
				tail = "\n\n下一期 " + next.Date + "  " + next.Period.ToString("000")
					+ "期  落球第6个平码 = " + target.ToString("00")
					+ "  →  落在 〖" + sel2[target] + "次〗";
			}

			MainThread.BeginInvokeOnMainThread(delegate
			{
				_result.Text = "用 " + cur.Date + " " + cur.Period.ToString("000") + "期 的数据\n"
					+ "公式池 " + _pool.Count + " 条，每组10行，取次数≥3\n\n" + body + tail;
				_hint.Text = "已载入 " + _rows.Count + " 期；公式池 " + _pool.Count + " 条";
			});
		});
	}
}
