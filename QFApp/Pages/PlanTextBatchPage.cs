using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using FanEditor;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 设计页「批量改文本…」全屏页：列出本方案所有带文本参数的步骤（默认全选），
/// 支持 A 替换目录前缀 / B 替换关键字 / C 替换扩展名 / D 按序号连续编号 / E 选文件夹分配 txt；
/// 先预览（前 10 条 + 总数）→ 确认 → 写内存 → FanGuard.Write 保存 → 回调设计页刷新。
/// </summary>
public class PlanTextBatchPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#EEF2F6");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color Accent = Color.FromArgb("#2F6BFF");

	private readonly string _path;
	private readonly Action _onSaved;
	private readonly List<Row> _rows = new List<Row>();
	private readonly VerticalStackLayout _list = new VerticalStackLayout { Spacing = 2 };
	private readonly Label _preview = new Label { FontSize = 12, TextColor = TitleColor, LineBreakMode = LineBreakMode.WordWrap, Margin = new Thickness(12, 6) };
	private readonly Label _status = new Label { FontSize = 11, TextColor = SubColor, Margin = new Thickness(12, 2, 12, 8) };
	private FanDoc _doc;

	private sealed class Row
	{
		public int Step;
		public int Slot;
		public string Text = "";
		public CheckBox Box;
	}

	public PlanTextBatchPage(string path, Action onSaved)
	{
		_path = path;
		_onSaved = onSaved;
		Title = "批量改文本";
		BackgroundColor = PageColor;

		Grid root = new Grid { RowSpacing = 0 };
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

		Grid top = new Grid { ColumnSpacing = 6, Padding = new Thickness(12, 8, 12, 4) };
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		top.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		top.Add(new Label { Text = Path.GetFileName(path), FontSize = 14, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		top.Add(Btn("全选", delegate { foreach (Row r in _rows) r.Box.IsChecked = true; }), 1, 0);
		top.Add(Btn("全不选", delegate { foreach (Row r in _rows) r.Box.IsChecked = false; }), 2, 0);
		root.Add(top, 0, 0);

		root.Add(new ScrollView { Content = _list }, 0, 1);
		root.Add(_preview, 0, 2);
		root.Add(_status, 0, 3);
		Content = root;

		_ = LoadAsync();
	}

	private Button Btn(string text, EventHandler click)
	{
		Button b = new Button
		{
			Text = text,
			FontSize = 13,
			HeightRequest = 32,
			CornerRadius = 8,
			Padding = new Thickness(10, 0),
			BackgroundColor = Colors.White,
			TextColor = TitleColor
		};
		b.Clicked += click;
		return b;
	}

	private async Task LoadAsync()
	{
		_status.Text = "正在打开方案…";
		FanDoc doc = null;
		string err = null;
		string path = _path;
		await Task.Run(delegate
		{
			try { doc = FanDoc.Open(path, out err); } catch (Exception ex) { err = ex.Message; }
		});
		if (doc == null) { _status.Text = "打开失败：" + err; return; }
		_doc = doc;
		_rows.Clear();
		_list.Children.Clear();
		for (int i = 0; i < doc.Scheme.StepCount; i++)
		{
			TextSlotInfo t = doc.TextOf(i);
			if (t == null || t.IsEmpty) continue;
			EdFanStep s = doc.Node(i);
			string act = s == null ? "" : ActionCatalog.ActionName(s.Window, s.WorkType);
			string show = t.Text.Length > 40 ? t.Text.Substring(0, 40) + "…" : t.Text;
			if (_rows.Count >= 300) break;
			CheckBox cb = new CheckBox { IsChecked = true, VerticalOptions = LayoutOptions.Center };
			Row r = new Row { Step = i, Slot = t.Index, Text = t.Text, Box = cb };
			_rows.Add(r);
			Grid line = new Grid { ColumnSpacing = 6, Padding = new Thickness(10, 0) };
			line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			line.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			line.HeightRequest = 40;
			line.Add(cb, 0, 0);
			line.Add(new Label { Text = "第 " + (i + 1) + " 步  " + act + "  ← " + show, FontSize = 13, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center }, 1, 0);
			_list.Children.Add(line);
		}
		_status.Text = "带文本参数的步骤 " + _rows.Count + " 个（默认全选）";
		AddButtons();
	}

	private void AddButtons()
	{
		Grid ops = new Grid { ColumnSpacing = 6, Padding = new Thickness(12, 4) };
		ops.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		ops.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		ops.Add(Btn("选修改方式…", async delegate { await RunAsync(); }), 0, 0);
		ops.Add(Btn("预览", delegate { PreviewOnly(); }), 1, 0);
		_previewParent = ops;
	}

	private Grid _previewParent;

	private void PreviewOnly()
	{
		PreviewNow(out int total);
		_status.Text = "预览 " + total + " 条（前 10 条见下）";
	}

	private void PreviewNow(out int total)
	{
		total = Selected().Count;
		StringBuilder sb = new StringBuilder();
		sb.Append("已选 ").Append(total).Append(" 步");
		_preview.Text = sb.ToString();
	}

	private List<Row> Selected()
	{
		List<Row> list = new List<Row>();
		foreach (Row r in _rows) if (r.Box.IsChecked == true) list.Add(r);
		return list;
	}

	private async Task RunAsync()
	{
		if (_doc == null) return;
		List<Row> sel = Selected();
		if (sel.Count == 0) { await DisplayAlertAsync("批量改文本", "先勾选要改的步骤。", "好"); return; }
		string mode = await Pickers.Choose(this, "修改方式", new[]
		{
			"A 替换目录前缀", "B 替换关键字", "C 替换扩展名", "D 按序号连续编号", "E 选文件夹分配 txt"
		}, 0);
		if (string.IsNullOrEmpty(mode)) return;
		Dictionary<int, string> map = new Dictionary<int, string>();
		List<string> preview = new List<string>();
		string err = null;
		string folderForE = null;
		string a1 = null, a2 = null;
		int digits = 5;
		if (mode.StartsWith("A"))
		{
			a1 = await DisplayPromptAsync("替换目录前缀", "旧前缀（留空=不改目录）", "确定", "取消", "");
			if (a1 == null) return;
			a2 = await DisplayPromptAsync("替换目录前缀", "新前缀", "确定", "取消", "");
			if (a2 == null) return;
		}
		else if (mode.StartsWith("B"))
		{
			a1 = await DisplayPromptAsync("替换关键字", "旧词", "确定", "取消", "");
			if (string.IsNullOrEmpty(a1)) return;
			a2 = await DisplayPromptAsync("替换关键字", "新词", "确定", "取消", "");
			if (a2 == null) return;
		}
		else if (mode.StartsWith("C"))
		{
			a1 = await DisplayPromptAsync("替换扩展名", "旧扩展名", "确定", "取消", ".txt");
			a2 = await DisplayPromptAsync("替换扩展名", "新扩展名", "确定", "取消", ".xyk");
			if (a1 == null || a2 == null) return;
		}
		else if (mode.StartsWith("D"))
		{
			string ds = await DisplayPromptAsync("连续编号", "编号位数（末尾数字位数）", "确定", "取消", "5", keyboard: Keyboard.Numeric);
			if (!int.TryParse(ds, out digits) || digits < 1) return;
		}
		else
		{
			folderForE = await DisplayPromptAsync("分配 txt", "txt 目录（默认 方案组\\9肖）", "确定", "取消", Path.Combine(XyDirs.PlanDir, "9肖"));
			if (string.IsNullOrEmpty(folderForE)) return;
		}

		int seq = 1;
		List<string> txts = null;
		if (mode.StartsWith("E"))
		{
			string folder = folderForE;
			_status.Text = "正在扫描目录…";
			txts = await Task.Run(delegate
			{
				List<string> list = TxtAssign.Scan(folder, "*.txt");
				return list;
			});
			if (txts.Count < sel.Count)
			{
				await DisplayAlertAsync("分配 txt", "txt 只有 " + txts.Count + " 个，选中 " + sel.Count + " 步，差 " + (sel.Count - txts.Count) + " 个。", "好");
				if (txts.Count == 0) return;
			}
		}

		await Task.Run(delegate
		{
			try
			{
				int i = 0;
				foreach (Row r in sel)
				{
					string old = r.Text;
					string nt = old;
					if (mode.StartsWith("A"))
					{
						if (!string.IsNullOrEmpty(a1) && old.StartsWith(a1, StringComparison.OrdinalIgnoreCase)) nt = a2 + old.Substring(a1.Length);
					}
					else if (mode.StartsWith("B")) nt = old.Replace(a1, a2);
					else if (mode.StartsWith("C"))
					{
						string ext = old.EndsWith(a1, StringComparison.OrdinalIgnoreCase) ? a1 : Path.GetExtension(old);
						if (old.EndsWith(ext, StringComparison.OrdinalIgnoreCase)) nt = old.Substring(0, old.Length - ext.Length) + a2;
					}
					else if (mode.StartsWith("D"))
					{
						nt = Regex.Replace(old, "\\d{" + digits + "}(?=\\.[^.\\\\/]+$)", delegate (Match m)
						{
							string v = seq.ToString().PadLeft(digits, '0');
							seq++;
							return v;
						});
					}
					else if (mode.StartsWith("E"))
					{
						if (i < txts.Count) nt = txts[i];
						i++;
					}
					if (nt != old) { map[r.Slot] = nt; if (preview.Count < 10) preview.Add("第 " + (r.Step + 1) + " 步：" + Path.GetFileName(old) + " → " + Path.GetFileName(nt)); }
					else if (preview.Count < 10) preview.Add("第 " + (r.Step + 1) + " 步：（不变）" + Path.GetFileName(old));
				}
			}
			catch (Exception ex) { err = ex.Message; }
		});

		StringBuilder sb = new StringBuilder();
		foreach (string s in preview) sb.Append(s).Append('\n');
		sb.Append("共 ").Append(map.Count).Append(" 条会变（选中 ").Append(sel.Count).Append(" 步）");
		_preview.Text = sb.ToString();
		if (err != null) { _status.Text = "预览失败：" + err; return; }
		if (map.Count == 0) { _status.Text = "没有变化（选中步骤的文本不匹配）；"; return; }
		if (!await DisplayAlertAsync("批量改文本", "将改 " + map.Count + " 个文本槽，写入 1 个文件：\n" + _path + "\n\n确定写入？", "写入", "取消")) return;

		int changed = 0;
		string werr = null;
		Dictionary<int, string> apply = map;
		await Task.Run(delegate
		{
			try
			{
				changed = _doc.ApplyTexts(apply, out werr);
				if (changed > 0) FanGuard.Write(_path, _doc.Bytes, "方案编辑器·批量改文本");
			}
			catch (Exception ex) { werr = ex.Message; }
		});
		_status.Text = werr != null ? "写入失败：" + werr : "已改 " + sel.Count + " 步，" + changed + " 个文本槽";
		if (werr == null)
		{
			try { _onSaved?.Invoke(); } catch { }
			await DisplayAlertAsync("批量改文本", "已改 " + sel.Count + " 步，" + changed + " 个文本槽。", "好");
			await Navigation.PopAsync();
		}
	}
}
