using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using QFApp.Services;
using Microsoft.Maui.Graphics;

namespace QFApp.Pages;

/// <summary>
/// 结果框的公共行为（原版每个窗口都一样）：
///   ⛶ / ⤢  放大缩小 —— 全屏看结果（把页面上其它控件隐藏，再点恢复）
///   ⋮      菜单 —— 显示百分比 / 显示码次 / 本期☆标记 / 复制全部 / 另存为 / 存入公式库 / 清除结果
/// 三个勾选项会真正重排结果文本：百分比接在〖N次〗后面，码次接在取值行尾，☆按原计算里的标记保留/去掉。
/// </summary>
internal static class ResultPanel
{
	public static bool ShowPercent = true;
	public static bool ShowMaCi = true;
	public static bool MarkStar = true;

	// 每个结果框的「原始文本」：勾选项切换时从它重新排版，关掉再开能恢复
	private static readonly Dictionary<Label, string> Raw = new Dictionary<Label, string>();
	private static readonly Dictionary<Label, string> LastRendered = new Dictionary<Label, string>();
	// 需要把结果里的号码按波色上三色（红波/蓝波/绿波）的 Label（方案结果用）
	private static readonly HashSet<Label> BallColorBodies = new HashSet<Label>();

	/// <summary>按波色取号码文字颜色：红波/蓝波/绿波（和属性选择里的单特文字同色）。</summary>
	public static Color BallColorOf(int n)
	{
		switch (MxyEngine.Wave(n))
		{
			case 0: return Color.FromArgb("#E5484D");   // 红波
			case 1: return Color.FromArgb("#2F6BFF");   // 蓝波
			default: return Color.FromArgb("#1F9D55");  // 绿波
		}
	}

	/// <summary>取回结果原文（Label 用 FormattedText 上色后 Text 可能为空）。</summary>
	public static string RawText(Label body)
	{
		return body == null ? "" : RawOf(body);
	}

	/// <summary>把结果文本放进 Label：★ 红色、☆ 蓝色（五角星也带颜色）。</summary>
	public static void Set(Label body, string text)
	{
		Set(body, text, false);
	}

	/// <summary>把结果文本放进 Label；colorBalls=true 时把 01..49 的号码按波色上红/蓝/绿三色（方案结果用）。</summary>
	public static void Set(Label body, string text, bool colorBalls)
	{
		if (body == null) return;
		string t = text ?? "";
		Raw[body] = t;
		LastRendered[body] = t;
		if (colorBalls) BallColorBodies.Add(body);
		else BallColorBodies.Remove(body);
		bool truncated;
		string shown = UiPerf.Truncate(t, 2000, 500, out truncated);
		body.FormattedText = BuildColored(shown, colorBalls);
		// 双击结果框直接复制（MAUI 没有原生长按菜单）
		try
		{
			TapGestureRecognizer tap = new TapGestureRecognizer { NumberOfTapsRequired = 2 };
			tap.Tapped += delegate { _ = CopyWithToastAsync(body); };
			body.GestureRecognizers.Add(tap);
		}
		catch
		{
		}
	}

	/// <summary>复制结果原文并提示（双击结果框或菜单里调用）。</summary>
	public static async Task CopyWithToastAsync(Label body)
	{
		try
		{
			string text = RawOf(body);
			await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(text);
			Page page = null;
			try
			{
				if (Microsoft.Maui.Controls.Application.Current != null && Microsoft.Maui.Controls.Application.Current.Windows.Count > 0)
				{
					page = Microsoft.Maui.Controls.Application.Current.Windows[0].Page;
				}
			}
			catch
			{
			}
			if (page != null) await page.DisplayAlert("已复制", "结果已复制到剪贴板（" + text.Length + " 字）。", "好");
		}
		catch
		{
		}
	}

	/// <summary>按 ★/☆ 切段，星号用彩色 Span；太长的行按长度缩小字号，尽量保持一行。colorBalls=true 时号码按波色上三色。</summary>
	private static FormattedString BuildColored(string text, bool colorBalls = false)
	{
		FormattedString fs = new FormattedString();
		if (string.IsNullOrEmpty(text)) return fs;
		Color normal = Color.FromArgb("#1F2A36");
		Color starFull = Color.FromArgb("#E5484D");   // ★ 开出的特码：红
		Color starHollow = Color.FromArgb("#2F6BFF"); // ☆ 开出的平码：蓝

		string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');
		for (int li = 0; li < lines.Length; li++)
		{
			string line = lines[li];
			double size = 13;
			// 手机一行大概放 38 个半角字符；超长就按比例缩字号（最小 7），尽量不换行
			if (line.Length > 38)
			{
				size = Math.Max(7.0, Math.Min(13.0, 13.0 * 38.0 / line.Length));
			}
			AppendLineSpans(fs, line, size, normal, starFull, starHollow, colorBalls);
			if (li < lines.Length - 1) fs.Spans.Add(new Span { Text = "\n", FontSize = size, LineHeight = 1.35 });
		}
		return fs;
	}

	private static void AppendLineSpans(FormattedString fs, string line, double size, Color normal, Color starFull, Color starHollow, bool colorBalls = false)
	{
		StringBuilder buf = new StringBuilder();
		for (int i = 0; i < line.Length; i++)
		{
			char ch = line[i];
			if (colorBalls && ch >= '0' && ch <= '9')
			{
				int j = i;
				while (j < line.Length && line[j] >= '0' && line[j] <= '9') j++;
				string run = line.Substring(i, j - i);
				int n;
				if (run.Length == 2 && int.TryParse(run, out n) && n >= 1 && n <= 49)
				{
					char prev = i > 0 ? line[i - 1] : ' ';
					char next = j < line.Length ? line[j] : ' ';
					bool bad = prev == '第' || prev == '-' || prev == '/' || prev == '.'
						|| next == '-' || next == '/' || next == '.' || next == '%' || next == ':' || next == '：'
						|| next == '期' || next == '码' || next == '个' || next == '年' || next == '月' || next == '日' || next == '时' || next == '分' || next == '秒';
					if (!bad)
					{
						if (buf.Length > 0)
						{
							fs.Spans.Add(new Span { Text = buf.ToString(), TextColor = normal, FontSize = size, LineHeight = 1.35 });
							buf.Length = 0;
						}
						fs.Spans.Add(new Span { Text = run, TextColor = BallColorOf(n), FontAttributes = FontAttributes.Bold, FontSize = size, LineHeight = 1.35 });
						i = j - 1;
						continue;
					}
				}
				buf.Append(run);
				i = j - 1;
				continue;
			}
			if (ch == '★' || ch == '☆')
			{
				if (buf.Length > 0)
				{
					fs.Spans.Add(new Span { Text = buf.ToString(), TextColor = normal, FontSize = size, LineHeight = 1.35 });
					buf.Length = 0;
				}
				fs.Spans.Add(new Span
				{
					Text = "🔥",
					TextColor = ch == '★' ? starFull : starHollow,
					FontAttributes = FontAttributes.Bold,
					FontSize = Math.Min(size + 2, 15),
					LineHeight = 1.35
				});
			}
			else
			{
				buf.Append(ch);
			}
		}
		if (buf.Length > 0) fs.Spans.Add(new Span { Text = buf.ToString(), TextColor = normal, FontSize = size, LineHeight = 1.35 });
	}
	/// <summary>给方案结果里自定义的 Text 行用：号码按波色上三色 + ★/☆ 上色，返回 FormattedString。</summary>
	public static FormattedString ColorBallsLine(string text, double fontSize, Color normal)
	{
		FormattedString fs = new FormattedString();
		if (string.IsNullOrEmpty(text)) return fs;
		AppendLineSpans(fs, text, fontSize, normal, Color.FromArgb("#E5484D"), Color.FromArgb("#2F6BFF"), true);
		return fs;
	}

	private static string RawOf(Label body)
	{
		string cur = body == null ? "" : (body.Text ?? "");
		string last;
		// 上色用的是 FormattedText，Label.Text 可能是空的；不能用空 Text 覆盖原文
		if (cur.Length > 0)
		{
			if (!LastRendered.TryGetValue(body, out last) || last != cur) Raw[body] = cur;
		}
		return Raw.TryGetValue(body, out last) ? last : cur;
	}

	/// <summary>按当前三个开关重排文本并显示。</summary>
	public static void Render(Label body)
	{
		if (body == null) return;
		string raw = RawOf(body);
		string text = Apply(raw, ShowPercent, ShowMaCi, MarkStar);
		body.Text = text;
		LastRendered[body] = text;
	}

	/// <summary>对「〖N次〗:取值,取值,(N码)」这类统计文本做显示层重排。</summary>
	public static string Apply(string text, bool percent, bool maCi, bool star)
	{
		if (string.IsNullOrEmpty(text)) return text ?? "";
		string[] lines = text.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n');

		// 先去掉旧的百分比/码次/星标，保证从原始数据重排
		for (int i = 0; i < lines.Length; i++)
		{
			string l = Regex.Replace(lines[i], @"\[\d+(\.\d+)?%\]", "");
			l = Regex.Replace(l, @"\(\d+码\)", "");
			if (!star) l = l.Replace("★", "").Replace("☆", "");
			lines[i] = l;
		}

		int idx = 0;
		while (idx < lines.Length)
		{
			if (lines[idx].IndexOf('〖') < 0) { idx++; continue; }
			int start = idx;
			while (idx < lines.Length && lines[idx].IndexOf('〖') >= 0) idx++;
			int end = idx;   // [start, end) 是同一期的一组

			int total = 0;
			for (int i = start; i < end; i++)
			{
				int n;
				if (TryCount(lines[i], out n)) total += n;
			}
			for (int i = start; i < end; i++)
			{
				int n;
				if (!TryCount(lines[i], out n)) continue;
				string line = lines[i];
				if (percent && total > 0)
				{
					int pos = line.IndexOf("次〗", StringComparison.Ordinal);
					if (pos >= 0)
					{
						line = line.Insert(pos + 2, "[" + (100.0 * n / total).ToString("0.00") + "%]");
					}
				}
				if (maCi)
				{
					int colon = line.IndexOf(':');
					if (colon >= 0)
					{
						string data = line.Substring(colon + 1).TrimEnd();
						int codes = 0;
						foreach (string t in data.Split(',', '，'))
						{
							string s = t.Trim();
							if (s.Length > 0) codes++;
						}
						if (codes > 0) line = line.TrimEnd() + "(" + codes + "码)";
					}
				}
				lines[i] = line;
			}
		}
		return string.Join("\n", lines);
	}

	private static bool TryCount(string line, out int n)
	{
		n = 0;
		if (line == null) return false;
		int a = line.IndexOf('〖');
		int b = line.IndexOf("次〗", StringComparison.Ordinal);
		if (a < 0 || b <= a) return false;
		return int.TryParse(line.Substring(a + 1, b - a - 1).Trim(), out n);
	}

	/// <summary>把 root 里除 outBox 之外的子控件隐藏/恢复。</summary>
	public static void ToggleFullscreen(VerticalStackLayout root, View outBox)
	{
		if (root == null || outBox == null) return;
		bool othersVisible = false;
		foreach (IView c in root.Children)
		{
			View v = c as View;
			if (v == null || v == outBox) continue;
			if (v.IsVisible) { othersVisible = true; break; }
		}
		foreach (IView c in root.Children)
		{
			View v = c as View;
			if (v == null || v == outBox) continue;
			v.IsVisible = !othersVisible;
		}
	}

	/// <summary>三点菜单。返回 true 表示结果被清空。</summary>
	public static async Task<bool> ShowMenuAsync(Page page, string title, Label body, Label hint, string libFileName)
	{
		string[] items =
		{
			(ShowPercent ? "✓ " : "  ") + "显示百分比",
			(ShowMaCi ? "✓ " : "  ") + "显示码次",
			(MarkStar ? "✓ " : "  ") + "本期☆标记",
			"选择复制（可选中一段）",
			"复制全部",
			"另存为",
			"存入公式库",
			"存入公式库（专用 .xyk）",
			"清除结果"
		};
		string pick = await Pickers.Choose(page, title + " · 结果操作", items);
		if (string.IsNullOrEmpty(pick) || pick == "取消") return false;

		string clean = pick.TrimStart(' ', '✓');
		bool redraw = false;
		switch (clean)
		{
			case "显示百分比":
				ShowPercent = !ShowPercent;
				redraw = true;
				break;
			case "显示码次":
				ShowMaCi = !ShowMaCi;
				redraw = true;
				break;
			case "本期☆标记":
				MarkStar = !MarkStar;
				redraw = true;
				break;
			case "选择复制（可选中一段）":
				await page.Navigation.PushAsync(new SelectCopyPage(title, RawOf(body)));
				break;
			case "复制全部":
				try
				{
					await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(RawOf(body));
					await page.DisplayAlert("已复制", "结果已复制到剪贴板。", "好");
				}
				catch (Exception ex)
				{
					await page.DisplayAlert("复制失败", ex.Message, "好");
				}
				break;
			case "分享到…":
				try
				{
					await Microsoft.Maui.ApplicationModel.DataTransfer.Share.Default.RequestAsync(
						new Microsoft.Maui.ApplicationModel.DataTransfer.ShareTextRequest { Text = RawOf(body), Title = title ?? "分享结果" });
				}
				catch (Exception ex)
				{
					await page.DisplayAlert("分享失败", ex.Message, "好");
				}
				break;
			case "另存为":
				await SaveAsync(page, body.Text, "结果");
				break;
			case "存入公式库":
				await SaveToLibAsync(page, body.Text, libFileName);
				break;
			case "存入公式库（专用 .xyk）":
				try
				{
					string path = Services.FormulaLibrary.SaveZyk("公式_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"), RawOf(body));
					await page.DisplayAlert("已存入公式库", path, "好");
				}
				catch (Exception ex)
				{
					await page.DisplayAlert("存入失败", ex.Message, "好");
				}
				break;
			case "清除结果":
				body.Text = "";
				Raw[body] = "";
				LastRendered[body] = "";
				if (hint != null) hint.Text = "";
				return true;
		}
		if (redraw) Render(body);
		return false;
	}

	private static async Task SaveAsync(Page page, string text, string prefix)
	{
		try
		{
			Services.XyDirs.Ensure();
			string path = Path.Combine(Services.XyDirs.Root, prefix + "_" + DateTime.Now.ToString("MMdd_HHmmss") + ".txt");
			await File.WriteAllTextAsync(path, text ?? "");
			await page.DisplayAlert("已另存为", path, "好");
		}
		catch (Exception ex)
		{
			await page.DisplayAlert("另存失败", ex.Message, "好");
		}
	}

	private static async Task SaveToLibAsync(Page page, string text, string libFileName)
	{
		try
		{
			// 统一按生成时间自动命名（不再弹输入框）
			string name = "公式_" + DateTime.Now.ToString("yyyyMMdd_HHmmss");
			// 用户要求：保存公式库时覆盖旧内容（下次导入/生成会清空之前的公式）
			string path = Services.FormulaLibrary.Save(name, text ?? "", false);
			if (string.IsNullOrEmpty(path))
			{
				await page.DisplayAlert("没有内容", "结果框里没有可保存的公式。", "好");
				return;
			}
			await page.DisplayAlert("已存入公式库", path, "好");
		}
		catch (Exception ex)
		{
			await page.DisplayAlert("存入失败", ex.Message, "好");
		}
	}
}
