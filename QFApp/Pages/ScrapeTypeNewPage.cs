using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages
{
	/// <summary>新建抓取类型（全屏）：名称 / 网址 / 停止词 / 结果示例 → AI 匹配 → 可编辑表单 → 测试 / 保存 / 取消。</summary>
	public class ScrapeTypeNewPage : ContentPage
	{
		private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
		private static readonly Color SubColor = Color.FromArgb("#8A97A5");
		private static readonly Color Accent = Color.FromArgb("#2F6BFF");
		private static readonly Color PageColor = Color.FromArgb("#F2F4F7");

		private readonly Entry _name = new() { Placeholder = "如 平特一肖", FontSize = 14 };
		private readonly Entry _url = new() { Placeholder = "列表页或详情页网址", FontSize = 13, Keyboard = Keyboard.Url };
		private readonly Entry _stop = new() { Placeholder = "可填，如 六六风起", FontSize = 13 };
		private readonly Entry _sample = new() { Placeholder = "可填，页面里的一段真实内容", FontSize = 12 };
		private readonly Editor _listRegex = new() { Placeholder = "列表页正则（可留空=详情页）", FontSize = 11, HeightRequest = 64, FontFamily = "Menlo" };
		private readonly Editor _bodyRegex = new() { Placeholder = "正文取值正则", FontSize = 11, HeightRequest = 64, FontFamily = "Menlo" };
		private readonly Label _hint = new() { FontSize = 11, TextColor = SubColor, LineBreakMode = LineBreakMode.WordWrap };
		private readonly Label _aiNote = new() { FontSize = 11, TextColor = Color.FromArgb("#1B3A8B"), LineBreakMode = LineBreakMode.WordWrap };
		private readonly Label _out = new() { FontSize = 12, FontFamily = "Menlo", TextColor = TitleColor, LineBreakMode = LineBreakMode.WordWrap };
		private readonly ActivityIndicator _busy = new() { IsRunning = false, IsVisible = false, Color = Accent };
		private readonly Zodiac345Page _back;
		private Button _save;
		private bool _testOk;
		private Button _aiBtn;
		private string _aiContentPattern = "";

		public ScrapeTypeNewPage(Zodiac345Page back)
		{
			_back = back;
			Title = "新建抓取类型";
			BackgroundColor = PageColor;
			VerticalStackLayout root = new() { Padding = new Thickness(12), Spacing = 8 };
			root.Add(new Label { Text = "新建抓取类型", FontSize = 20, FontAttributes = FontAttributes.Bold, TextColor = TitleColor });
			root.Add(Field("类型名称", _name));
			root.Add(Field("网址", _url));
			root.Add(Field("停止词", _stop));
			_busy.IsVisible = false;
			_aiBtn = Btn("🤖 AI 匹配", delegate { _ = AiMatchAsync(); });
			Button ai = _aiBtn;
			_save = Btn("保存", delegate { _ = SaveAsync(); });
			_save.IsEnabled = false;
			Button cancel = Btn("取消", async delegate { await Navigation.PopAsync(); });
			HorizontalStackLayout row = new() { Spacing = 6 };
			row.Children.Add(ai); row.Children.Add(_save); row.Children.Add(cancel);
			root.Add(row);
			root.Add(_aiNote);
			root.Add(_hint);
			root.Add(_busy);
			root.Add(_out);
			Content = new ScrollView { Content = root };
		}

		private static View Field(string title, Entry e)
		{
			return new VerticalStackLayout { Spacing = 2, Children = { new Label { Text = title, FontSize = 11, TextColor = SubColor }, e } };
		}

		private Button Btn(string text, Action act)
		{
			Button b = new() { Text = text, FontSize = 12, HeightRequest = 34, CornerRadius = 8, Padding = new Thickness(10, 0), BackgroundColor = Accent, TextColor = Colors.White };
			b.Clicked += delegate { act(); };
			return b;
		}

		private ScrapeRule BuildRule()
		{
			string name = (_name.Text ?? "").Trim();
			string url = (_url.Text ?? "").Trim();
			// 类型名称必填：用户起什么名字就是什么类型，不做任何默认替换
			if (name.Length == 0) return null;
			string kind = name;
			bool list = (url ?? "").Contains("ar_list");
			ScrapeRule r = new ScrapeRule
			{
				Id = "user-" + DateTime.Now.ToString("yyyyMMddHHmmss"),
				Name = name,
				Kind = kind,
				Url = url,
				SourceName = name,
				Encoding = "自动",
				StatsTitle = string.IsNullOrEmpty(_sample.Text) ? name : _sample.Text
			};
			if (list && !(url ?? "").Contains("{page}"))
				r.Url = Regex.Replace(url, @"p/\d+\.html", "p/{page}.html");
			r.ListPattern = (_listRegex.Text ?? "").Trim();
			if (r.ListPattern.Length == 0 && r.Url.Contains("{page}"))
				r.ListPattern = @"<a[^>]*href=""(?<url>/Article/ar_content/id/\d+(?:/tid/\d+)?\.html)""[^>]*>[^<]*?(?<title>【[^】]+】)";
			r.ItemPattern = (_bodyRegex.Text ?? "").Trim();
			r.ContentPattern = _aiContentPattern;
			if (r.ItemPattern.Length == 0)
				r.ItemPattern = @"(?<period>\d{3})期[^\n]*【(?<value>[鼠牛虎兔龙蛇马羊猴鸡狗猪]{1,12})】";
			r.StopKeyword = (_stop.Text ?? "").Trim();
			return r;
		}

	private async Task AiMatchAsync()
	{
		try
		{
			_busy.IsVisible = true; _busy.IsRunning = true;
			string name = (_name.Text ?? "").Trim();
			string url = (_url.Text ?? "").Trim();
			if (url.Length == 0) { _hint.Text = "先填网址。"; return; }
			if (name.Length == 0) name = "新建类型";
			string want = name + "；停止词 " + ((_stop.Text ?? "").Trim().Length > 0 ? _stop.Text.Trim() : "无")
				+ "；页面示例 " + ((_sample.Text ?? "").Trim().Length > 0 ? _sample.Text.Trim() : "无");
			_hint.Text = "抓取 AI 正在分析网页并生成规则…";
			await Task.Delay(50);
			Progress<string> pg = new(delegate (string m) { try { _hint.Text = m; } catch { } });
			ScrapeRuleAi.AiResult ar = await ScrapeRuleAi.GenerateAsync(url, want, "", "", false, pg, CancellationToken.None);
			if (!ar.Ok) { _hint.Text = "抓取 AI 失败：" + ar.Error; return; }
			int period = LatestTarget();
			List<string> fails = new List<string>();
			int ci = 0;
			foreach (ScrapeRuleAi.Candidate c in ar.Candidates)
			{
				ci++;
				ScrapeRule r = ScrapeRuleStore.TemplateFor(name);
				r.Id = "user-" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + ci;
				r.Name = name;
				r.Kind = name;
				r.SourceName = name;
				r.Url = url;
				r.ListPattern = (c.ListPattern ?? "").Trim();
				r.ItemPattern = (c.ItemPattern ?? "").Trim();
				r.ContentPattern = (c.ContentPattern ?? "").Trim();
				r.Encoding = "自动";
				r.StatsTitle = name;
				r.StopKeyword = (_stop.Text ?? "").Trim();
				string bad = ScrapeRuleStore.Validate(r);
				if (!string.IsNullOrEmpty(bad)) { fails.Add("候选" + ci + "：" + bad); continue; }
				try
				{
					SourceResult sr = await SourceScraper.TestAsync(r, null, CancellationToken.None);
					List<StatRow> rows = sr.Rows.Where(x => period <= 0 || x.Period == period).ToList();
					if (rows.Count == 0)
					{
						fails.Add("候选" + ci + "：" + (string.IsNullOrEmpty(sr.Error) ? ("没有 " + period + " 期数据") : sr.Error));
						continue;
					}
					_aiContentPattern = r.ContentPattern;
					_listRegex.Text = r.ListPattern;
					_bodyRegex.Text = r.ItemPattern;
					_aiNote.Text = "AI 候选 " + ci + "/" + ar.Candidates.Count + "：" + (c.Name ?? "规则")
						+ (string.IsNullOrWhiteSpace(c.Notes) ? "" : "（" + c.Notes + "）");
					_hint.Text = "候选 " + ci + " 测通，正在显示结果…";
					await TestAsync();
					return;
				}
				catch (Exception ex) { fails.Add("候选" + ci + "：" + ex.Message); }
			}
			_aiNote.Text = "抓取 AI 给了 " + ar.Candidates.Count + " 条候选，但都没有测通";
			_out.Text = string.Join("\n", fails.Take(6));
			_hint.Text = "AI 匹配没测通：可修改下面的正则后点「再试一次」，或换一个网址。";
		}
		catch (Exception ex) { _hint.Text = "AI 匹配失败：" + ex.Message; }
		finally { _busy.IsRunning = false; _busy.IsVisible = false; }
	}
	
		private async Task TestAsync()
		{
			try
			{
				_busy.IsVisible = true; _busy.IsRunning = true;
				ScrapeRule r = BuildRule();
				string bad = ScrapeRuleStore.Validate(r);
				if (!string.IsNullOrEmpty(bad)) { _hint.Text = "规则无效：" + bad; return; }
				_out.Text = "测试中…";
				SourceResult sr = await SourceScraper.TestAsync(r, null, CancellationToken.None);
				int period = LatestTarget();
				List<StatRow> rows = sr.Rows.Where(x => x.Period == period).ToList();
				System.Text.StringBuilder sb = new System.Text.StringBuilder();
				sb.AppendLine("测试：目标期 " + period + "｜抓到 " + rows.Count + " 条｜前 5 条：");
				foreach (StatRow row in rows.Take(5)) sb.AppendLine(row.Source + " " + row.Value);
				if (!string.IsNullOrEmpty(sr.ChainNote)) sb.AppendLine(sr.ChainNote);
				if (!string.IsNullOrEmpty(sr.Error)) sb.AppendLine("失败：" + sr.Error);
				_out.Text = sb.ToString();
				_testOk = rows.Count > 0;
				if (_save != null) _save.IsEnabled = _testOk;
				_hint.Text = _testOk ? "测试成功，可以保存。" : "测试失败：页面没有 " + period + " 期 / 正则不匹配 / 超时（可点「再试一次」）";
				if (!_testOk && _aiBtn != null) _aiBtn.Text = "再试一次";
			}
			catch (Exception ex) { _testOk = false; if (_save != null) _save.IsEnabled = false; _hint.Text = "测试失败：" + ex.Message + "（可点「再试一次」）"; if (_aiBtn != null) _aiBtn.Text = "再试一次"; }
			finally { _busy.IsRunning = false; _busy.IsVisible = false; }
		}

		private async Task SaveAsync()
		{

			try
			{
				if (!_testOk) { _hint.Text = "先点「🤖 AI 匹配」测试成功后才能保存。"; return; }


				ScrapeRule r = BuildRule();
				string bad = ScrapeRuleStore.Validate(r);
				if (!string.IsNullOrEmpty(bad)) { _hint.Text = "规则无效：" + bad; return; }
				string err;
				if (!ScrapeRuleStore.Add(r, out err)) { _hint.Text = "保存失败：" + err; return; }
				// 同步写 XY\抓取规则.json，便于 OTA/收藏统一
				try
				{
					ScrapeRuleOta.Apply(new List<OtaScrapeRule>
					{
						new OtaScrapeRule { Id = r.Id, Kind = r.Kind, ListUrl = r.Url, ListRegex = r.ListPattern, BodyRegex = r.ItemPattern, Note = r.StatsTitle }
					}, 2);
				}
				catch { }
				_hint.Text = "已保存并加入类型下拉：" + r.Name;
				_back?.ReloadTypes();
				await Navigation.PopAsync();
			}
			catch (Exception ex) { _hint.Text = "保存失败：" + ex.Message; }
		}

		private static int LatestTarget()
		{
			try
			{
				for (int i = DrawStore.Rows.Count - 1; i >= 0; i--)
				{
					Draw d = DrawStore.Rows[i];
					if (d != null && d.Balls != null && d.Balls.Length >= 7) return d.Period + 1;
				}
			}
			catch { }
			return 347;
		}
	}
}
