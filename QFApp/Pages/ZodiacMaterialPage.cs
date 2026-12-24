using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 料记录：粘贴别人给的料，自动识别类别（生肖/单特/尾数/头数/波色/合数），
/// 再和该期开奖结果比对，命中的打 ★。和三肖统计完全分开存。
/// </summary>
public class ZodiacMaterialPage : ContentPage
{
	private static readonly Color PageColor = Color.FromArgb("#F5F6F8");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");
	private static readonly Color HitColor = Color.FromArgb("#E53935");

	private readonly Entry _qi = new Entry { Text = "", Keyboard = Keyboard.Numeric, FontSize = 13 };
	private readonly Editor _paste = new Editor { HeightRequest = 160, FontSize = 13, Placeholder = "把料粘到这里，例如：\n【张三】3肖：鼠 牛 虎\n【李四】单特：04" };
	private readonly Label _status = new Label { FontSize = 12, TextColor = SubColor };
	private readonly VerticalStackLayout _result = new VerticalStackLayout { Spacing = 6 };

	private static readonly string[] Zodiacs = { "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };

	public ZodiacMaterialPage()
	{
		Title = "料记录";
		BackgroundColor = PageColor;

		VerticalStackLayout root = new VerticalStackLayout { Spacing = 8, Padding = new Thickness(12, 8, 12, 20) };

		Grid qRow = new Grid { ColumnSpacing = 8 };
		qRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		qRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		qRow.Add(new Label { Text = "期数", FontSize = 12, TextColor = SubColor, VerticalOptions = LayoutOptions.Center }, 0, 0);
		qRow.Add(_qi, 1, 0);
		root.Children.Add(qRow);

		root.Children.Add(_paste);

		Button run = new Button { Text = "自动识别并加星", FontSize = 14, HeightRequest = 40, CornerRadius = 8, BackgroundColor = Color.FromArgb("#4C6FFF"), TextColor = Colors.White };
		run.Clicked += delegate { Run(); };
		root.Children.Add(run);

		root.Children.Add(_status);
		root.Children.Add(_result);

		Content = new ScrollView { Content = root };
	}

	private void Run()
	{
		try
		{
			int qi;
			if (!int.TryParse((_qi.Text ?? "").Trim(), out qi) || qi <= 0)
			{
				_status.Text = "先填期数";
				return;
			}
			string text = _paste.Text ?? "";
			if (text.Trim().Length == 0)
			{
				_status.Text = "先粘贴料";
				return;
			}

			string sx = Zodiac345Store.SpecialZodiac(qi);       // 特肖
			int special = 0;   // TODO: 接入开奖库的取特码接口后再启用号码/尾数/头数比对
			_status.Text = qi + "期  特肖：" + (sx.Length > 0 ? sx : "—") + "   特码：" + (special > 0 ? special.ToString("00") : "—");

			_result.Children.Clear();
			StringBuilder save = new StringBuilder();
			save.AppendLine(qi + "期 特肖：" + sx + " 特码：" + special);

			foreach (string line0 in text.Replace("\r", "").Split('\n'))
			{
				string line = line0.Trim();
				if (line.Length == 0) continue;
				string who = "", items = line;
				int cut = line.IndexOf('】');
				if (line.StartsWith("【") && cut > 1)
				{
					who = line.Substring(1, cut - 1);
					items = line.Substring(cut + 1);
					int colon = items.IndexOfAny(new[] { '：', ':' });
					if (colon >= 0) items = items.Substring(colon + 1);
				}
				string kind = DetectKind(items);
				bool hit = Match(kind, items, sx, special);
				string show = (who.Length > 0 ? "【" + who + "】" : "") + kind + " " + items.Trim();
				Label lb = new Label { Text = (hit ? "🔥 " : "✗ ") + show, FontSize = 13, TextColor = hit ? HitColor : TitleColor };
				_result.Children.Add(lb);
				save.AppendLine((hit ? "🔥 " : "✗ ") + show);
			}

			try { Zodiac345Store.SaveMaterial(qi, save.ToString()); } catch { }
		}
		catch (Exception ex)
		{
			_status.Text = "出错：" + ex.Message;
		}
	}

	private static string DetectKind(string items)
	{
		foreach (string z in Zodiacs) if (items.Contains(z)) return "生肖";
		if (items.Contains("尾")) return "尾数";
		if (items.Contains("头")) return "头数";
		if (items.Contains("红") || items.Contains("蓝") || items.Contains("绿")) return "波色";
		if (items.Contains("合")) return "合数";
		if (items.Contains("单") || items.Contains("双")) return "单双";
		if (items.Contains("大") || items.Contains("小")) return "大小";
		return "号码";
	}

	private static bool Match(string kind, string items, string zhu, int special)
	{
		try
		{
			switch (kind)
			{
				case "生肖":
					return zhu.Length > 0 && items.Contains(zhu);
				case "尾数":
					if (special <= 0) return false;
					return items.Contains((special % 10).ToString());
				case "头数":
					if (special <= 0) return false;
					return items.Contains((special / 10).ToString());
				case "号码":
					if (special <= 0) return false;
					foreach (Match m in Regex.Matches(items, @"\d{1,2}"))
					{
						int v;
						if (int.TryParse(m.Value, out v) && v == special) return true;
					}
					return false;
				default:
					return false;
			}
		}
		catch
		{
			return false;
		}
	}
}
