using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 抓取工具（规则驱动）：一条规则可配 1~2 个站点，抓「人名 : 取值」后合并统计。
/// 规则存在 scrape_rules.json，可在页面里直接改 JSON。
/// </summary>
public class ScrapePage : ContentPage
{
	private static readonly Regex PatA = new(@"<a[^>]+href=[""']([^""']+)[""'][^>]*>(.*?)</a>",
		RegexOptions.Compiled | RegexOptions.Singleline | RegexOptions.IgnoreCase);
	private static readonly Regex PatTag = new("<[^>]+>", RegexOptions.Compiled);
	private static readonly Regex PatSpace = new(@"\s+", RegexOptions.Compiled);

	private static readonly HttpClient Http = CreateClient();

	private readonly Picker _rulePick = new() { Title = "抓取规则" };
	private readonly Entry _url1 = new() { FontSize = 12, ClearButtonVisibility = ClearButtonVisibility.WhileEditing };
	private readonly Entry _stop1 = new() { Placeholder = "终点人名1（留空用规则默认）", FontSize = 12 };
	private readonly Entry _url2 = new() { FontSize = 12, ClearButtonVisibility = ClearButtonVisibility.WhileEditing, IsVisible = false };
	private readonly Entry _stop2 = new() { Placeholder = "终点人名2（留空用规则默认）", FontSize = 12, IsVisible = false };
	private readonly Entry _qi = new() { Placeholder = "留空抓到底", FontSize = 13, Keyboard = Keyboard.Numeric, HorizontalTextAlignment = TextAlignment.Center };
	private readonly Label _status = new() { Text = "准备就绪", FontSize = 11, TextColor = Color.FromArgb("#8A97A5") };
	// 抓取进度卡：手动模式（已抓 N 页），暂停/中断按钮与其它窗口同一套
	private CalcProgressCard _calcCard;
	private readonly Editor _out = new() { IsReadOnly = true, FontSize = 11.5F, FontFamily = "Menlo", BackgroundColor = Colors.White };
	private readonly Editor _urlList = new() { FontSize = 11, HeightRequest = 96, BackgroundColor = Colors.White, Placeholder = "https://.../list.aspx?id=77\nhttps://.../list.aspx?id=78" };
	private readonly Editor _ruleJson = new() { FontSize = 10.5F, FontFamily = "Menlo", BackgroundColor = Color.FromArgb("#FBFCFE"), HeightRequest = 260, IsVisible = false };
	private readonly Button _run;
	private CancellationTokenSource _cts;
	private string _last = "";
	private List<ScrapeRule> _rules;
	/// <summary>抓取工具只列旧版「人名:取值」规则；一肖/七尾（Kind 非空）在统计页里多源跑。</summary>
	private List<ScrapeRule> _pickRules;

	public ScrapePage()
	{
		Title = "抓取工具";
		BackgroundColor = Color.FromArgb("#F5F6F8");
		_rules = ScrapeRule.Load();
		_pickRules = _rules.Where(r => r != null && !r.IsMultiSource).ToList();

		VerticalStackLayout root = new() { Spacing = 8, Padding = new Thickness(12, 8, 12, 12) };
		root.Children.Add(new Label { Text = "🧲 抓取工具", FontSize = 18, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1F2A36") });
		root.Children.Add(new Label { Text = "按规则抓「人名 : 取值」并统计；一条规则可配两个站点合并", FontSize = 11, TextColor = Color.FromArgb("#8A97A5") });

		foreach (ScrapeRule r in _pickRules) _rulePick.Items.Add(r.Name);
		if (_rulePick.Items.Count > 0) _rulePick.SelectedIndex = 0;
		_rulePick.SelectedIndexChanged += delegate { ApplyRule(); };
		root.Children.Add(_rulePick);
		root.Children.Add(_url1);
		root.Children.Add(_stop1);
		root.Children.Add(_url2);
		root.Children.Add(new Label { Text = "网址列表（一行一个，可选；填了就按列表抓，适合多站尾数）", FontSize = 10.5F, TextColor = Color.FromArgb("#8A97A5") });
		root.Children.Add(_urlList);
		root.Children.Add(_stop2);

		Grid row = new() { ColumnSpacing = 8 };
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = 64 });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = 74 });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		row.Add(new Label { Text = "指定期数", FontSize = 12, VerticalOptions = LayoutOptions.Center }, 0, 0);
		row.Add(_qi, 1, 0);
		Button run = new() { Text = "开始抓取", FontSize = 14, CornerRadius = 8, HeightRequest = 38, BackgroundColor = Color.FromArgb("#2F6BFF"), TextColor = Colors.White };
		run.Clicked += async delegate { await RunAsync(); };
		row.Add(run, 2, 0);
		_run = run;
		root.Children.Add(row);

		root.Children.Add(_calcCard = new CalcProgressCard());
		// 中断按钮：立刻取消在途请求，循环里的 Checkpoint 也会抛异常退出
		_calcCard.Interrupted += delegate { try { _cts?.Cancel(); } catch { } };
		Grid bar = new() { ColumnSpacing = 6 };
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = 72 });
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = 60 });
		bar.ColumnDefinitions.Add(new ColumnDefinition { Width = 62 });
		bar.Add(_status, 0, 0);

		Button copy = new() { Text = "复制", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#34C759"), TextColor = Colors.White };
		copy.Clicked += async delegate
		{
			if (_last.Length == 0) { await DisplayAlert("提示", "还没有结果", "好"); return; }
			await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(_last);
			_status.Text = "✓ 已复制";
			_status.TextColor = Color.FromArgb("#34C759");
		};
		bar.Add(copy, 1, 0);

		Button saveTxt = new() { Text = "存TXT", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#EEF2F8"), TextColor = Color.FromArgb("#1F2A36") };
		saveTxt.Clicked += async delegate
		{
			if (_last.Length == 0) { await DisplayAlert("提示", "还没有结果", "好"); return; }
			string path = SaveTxt(Current, 0, _last);
			if (path.Length > 0) await DisplayAlert("已保存", path, "好");
			else await DisplayAlert("保存失败", "写入失败", "好");
		};
		bar.Add(saveTxt, 2, 0);

		Button edit = new() { Text = "规则", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#EEF2F8"), TextColor = Color.FromArgb("#1F2A36") };
		edit.Clicked += delegate
		{
			_ruleJson.IsVisible = !_ruleJson.IsVisible;
			if (_ruleJson.IsVisible)
			{
				try
				{
					_ruleJson.Text = System.Text.Json.JsonSerializer.Serialize(_rules,
						new System.Text.Json.JsonSerializerOptions
						{
							WriteIndented = true,
							Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
						});
				}
				catch
				{
				}
			}
		};
		bar.Add(edit, 3, 0);
		root.Children.Add(bar);

		Button saveRule = new() { Text = "💾 保存规则", FontSize = 12, CornerRadius = 8, HeightRequest = 32, BackgroundColor = Color.FromArgb("#EAF1FF"), TextColor = Color.FromArgb("#1B3A8B") };
		saveRule.Clicked += async delegate
		{
			try
			{
				List<ScrapeRule> list = System.Text.Json.JsonSerializer.Deserialize<List<ScrapeRule>>(_ruleJson.Text ?? "");
				if (list == null || list.Count == 0) { await DisplayAlert("保存失败", "规则为空", "好"); return; }
				ScrapeRule.Save(list);
				_rules = list;
				_pickRules = _rules.Where(r => r != null && !r.IsMultiSource).ToList();
				_rulePick.Items.Clear();
				foreach (ScrapeRule r in _pickRules) _rulePick.Items.Add(r.Name);
				_rulePick.SelectedIndex = 0;
				ApplyRule();
				await DisplayAlert("已保存", "共 " + _rules.Count + " 条规则", "好");
			}
			catch (Exception ex)
			{
				await DisplayAlert("保存失败", ex.Message, "好");
			}
		};
		root.Children.Add(saveRule);
		root.Children.Add(_ruleJson);

		root.Children.Add(_out);
		_out.HeightRequest = 520;

		Content = new ScrollView { Content = root };
		ApplyRule();
	}

	private ScrapeRule Current =>
		_rulePick.SelectedIndex >= 0 && _rulePick.SelectedIndex < _pickRules.Count ? _pickRules[_rulePick.SelectedIndex] : null;

	private void ApplyRule()
	{
		ScrapeRule r = Current;
		if (r == null) return;
		_url1.Text = r.Url ?? "";
		_stop1.Text = "";
		bool two = !string.IsNullOrEmpty(r.Url2);
		_url2.IsVisible = two;
		_stop2.IsVisible = two;
		_url2.Text = two ? r.Url2 : "";
		_stop2.Text = "";
		_status.Text = "规则：" + r.Name + (two ? "（双站）" : "");
	}

	private static HttpClient CreateClient()
	{
		HttpClient c = new() { Timeout = TimeSpan.FromSeconds(15) };
		c.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent",
			"Mozilla/5.0 (iPhone; CPU iPhone OS 17_0 like Mac OS X) AppleWebKit/605.1.15 (KHTML, like Gecko) Version/17.0 Mobile/15E148 Safari/604.1");
		c.DefaultRequestHeaders.TryAddWithoutValidation("Accept-Language", "zh-CN,zh;q=0.9");
		return c;
	}

	private void Log(string s) => _out.Text = (_out.Text ?? "") + s + "\n";

	private async Task<string> FetchAsync(string url)
	{
		for (int attempt = 0; attempt < 3; attempt++)
		{
			try
			{
				using HttpResponseMessage resp = await Http.GetAsync(url, _cts.Token);
				if (!resp.IsSuccessStatusCode) continue;
				byte[] raw = await resp.Content.ReadAsByteArrayAsync(_cts.Token);
				return XyFanText.DecodeText(raw);
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch
			{
				await Task.Delay(900);
			}
		}
		return null;
	}

	private static string StripTags(string page) =>
		PatSpace.Replace(WebUtility.HtmlDecode(PatTag.Replace(page, " ")), " ").Trim();

	private static string PrevUrl(string page, string baseUrl)
	{
		foreach (Match m in PatA.Matches(page))
		{
			if (m.Groups[2].Value.Contains("上一篇"))
				return new Uri(new Uri(baseUrl), WebUtility.HtmlDecode(m.Groups[1].Value)).ToString();
		}
		return null;
	}

	private static string NextIdUrl(string url)
	{
		Match m = Regex.Match(url, @"id=(\d+)");
		if (!m.Success) return null;
		int next = int.Parse(m.Groups[1].Value) - 1;
		Uri u = new(url);
		return u.Scheme + "://" + u.Host + u.AbsolutePath + "?id=" + next;
	}

	/// <summary>抓一个站点，返回「键 → (期号, 取值)」。键在 KeyByPeriod 时是「期_名」。</summary>
	private async Task<Dictionary<string, (int qi, string v)>> ScrapeOneAsync(ScrapeRule rule, string startUrl, string stopWord, int targetQi, string tag)
	{
		Dictionary<string, (int qi, string v)> data = new();
		if (string.IsNullOrEmpty(startUrl) || !startUrl.StartsWith("http")) return data;

		_calcCard.StartManual("抓取");
		Log("▶ " + tag + " 开始：" + startUrl);
		string page = await FetchAsync(startUrl);
		if (page == null) { Log("❌ " + tag + " 打不开"); _calcCard.Finish("抓取失败"); return data; }

		Regex listPat = new(rule.ListPattern, RegexOptions.IgnoreCase);
		Regex itemPat = string.IsNullOrEmpty(rule.ItemPattern) ? null : new(rule.ItemPattern, RegexOptions.IgnoreCase);
		Regex itemPat2 = string.IsNullOrEmpty(rule.ItemPattern2) ? null : new(rule.ItemPattern2, RegexOptions.IgnoreCase);
		Regex qiPat = string.IsNullOrEmpty(rule.PeriodPattern) ? null : new(rule.PeriodPattern);

		List<string> queue = new();
		foreach (Match m in listPat.Matches(page))
		{
			string full = new Uri(new Uri(startUrl), WebUtility.HtmlDecode(m.Groups[1].Value)).ToString();
			if (!queue.Contains(full)) queue.Add(full);
		}
		if (queue.Count == 0) queue.Add(startUrl);

		HashSet<string> visited = new();
		string fallback = null;
		int maxQi = 0, fail = 0;
		bool hit = false;

		while ((queue.Count > 0 || fallback != null) && visited.Count < 200 && !hit)
		{
			// 暂停/中断检查点：暂停原地等，中断抛 OperationCanceledException（结果区写「已中断：已抓 N 页」）
			try
			{
				XyProgress.Checkpoint();
			}
			catch (OperationCanceledException)
			{
				_calcCard.SetManual("已抓 " + visited.Count + " 页 | 数据 " + data.Count + " 条", visited.Count / 200.0);
				_calcCard.MarkInterrupted();
				Log("⏹ " + tag + " " + _calcCard.StatusText);
				return data;
			}
			if (fail >= 200) { Log("🛑 连续 200 页无数据，停止 " + tag); break; }

			string url;
			if (queue.Count > 0) { url = queue[0]; queue.RemoveAt(0); }
			else { url = fallback; fallback = null; }
			if (string.IsNullOrEmpty(url) || !visited.Add(url)) continue;

			_status.Text = "[" + tag + "] 已抓 " + visited.Count + " 页 | 数据 " + data.Count + " 条";
			_calcCard.SetManual("[" + tag + "] 已抓 " + visited.Count + " 页 | 数据 " + data.Count + " 条", visited.Count / 200.0);

			string p = await FetchAsync(url);
			if (p == null) { fail++; fallback ??= NextIdUrl(url); continue; }

			string text = StripTags(p);
			if (qiPat != null)
			{
				List<int> qis = qiPat.Matches(text).Select(x => int.TryParse(x.Groups[1].Value, out int v) ? v : 0)
					.Where(v => v > 0).ToList();
				if (qis.Count > 0) maxQi = Math.Max(maxQi, qis.Max());
			}

			List<(int qi, string name, string v)> found = new();
			if (itemPat != null)
				foreach (Match m in itemPat.Matches(text))
					found.Add((int.TryParse(m.Groups[1].Value, out int q) ? q : 0, m.Groups[2].Value.Trim(), m.Groups[3].Value));
			if (found.Count == 0 && itemPat2 != null)
				foreach (Match m in itemPat2.Matches(text))
					found.Add((0, m.Groups[1].Value.Trim(), m.Groups[2].Value));

			bool any = false;
			foreach ((int qi, string name, string v0) in found)
			{
				string v = v0;
				string nm = name.Trim('〖', '〗', '【', '】').Replace("八肖", "").Replace("八码", "").Trim();
				if (nm.Length < 2) continue;
				if (targetQi > 0 && qi != targetQi) continue;
				if (!string.IsNullOrEmpty(rule.Universe))
					v = new string(v.Where(c => rule.Universe.Contains(c)).ToArray());
				if (v.Length == 0) continue;
				if (rule.ValueLength > 0 && v.Length != rule.ValueLength) continue;

				string key = rule.KeyByPeriod ? (qi + "_" + nm) : nm;
				any = true;
				fail = 0;
				if (!data.TryGetValue(key, out var old))
				{
					data[key] = (qi, v);
					Log("  ✅ " + nm + " : 【" + v + "】");
				}
				else if (qi > old.qi && !rule.KeyByPeriod)
				{
					data[key] = (qi, v);
					Log("  🔄 " + nm + " 更新至第" + qi + "期");
				}
			}

			// 兜底：命中停止词但正则没抓到
			if (!string.IsNullOrEmpty(stopWord) && text.Contains(stopWord) && !data.ContainsKey(stopWord))
			{
				int idx = text.IndexOf(stopWord, StringComparison.Ordinal);
				string snippet = idx + 200 <= text.Length ? text.Substring(idx, 200) : text.Substring(idx);
				string pure = new string(snippet.Where(c => rule.Universe.Contains(c)).ToArray());
				if (pure.Length >= rule.ValueLength && rule.ValueLength > 0)
				{
					string val = pure.Substring(0, rule.ValueLength);
					data[stopWord] = (targetQi > 0 ? targetQi : maxQi, val);
					Log("  🔨 兜底 " + stopWord + " : 【" + val + "】");
					any = true;
				}
			}

			if (!any) fail++;

			if (!string.IsNullOrEmpty(stopWord) && text.Contains(stopWord))
			{
				hit = true;
				Log("🛑 已捕获【" + stopWord + "】，" + tag + " 结束。");
				break;
			}

			if (queue.Count == 0)
			{
				string prev = PrevUrl(p, url);
				if (!string.IsNullOrEmpty(prev) && !visited.Contains(prev)) fallback = prev;
				else fallback ??= NextIdUrl(url);
			}

			await Task.Delay(200, _cts.Token);
		}

		Log("✅ " + tag + " 完成，共 " + data.Count + " 条\n");
		if (!XyProgress.CancelRequested)
			_calcCard.Finish("抓取完成 · 已抓 " + visited.Count + " 页 | 数据 " + data.Count + " 条");
		return data;
	}

	private async Task RunAsync()
	{
		if (_cts != null) return;
		ScrapeRule rule = Current;
		if (rule == null) { await DisplayAlert("提示", "没有可用规则", "好"); return; }

		int targetQi = int.TryParse((_qi.Text ?? "").Trim(), out int tq) ? tq : 0;
		string stop1 = (_stop1.Text ?? "").Trim();
		if (stop1.Length == 0) stop1 = rule.StopKeyword;
		string stop2 = (_stop2.Text ?? "").Trim();
		if (stop2.Length == 0) stop2 = rule.StopKeyword2;

		_cts = new CancellationTokenSource();
		_run.IsEnabled = false;
		_out.Text = "";
		_last = "";

		try
		{
			List<string> extra = new();
			foreach (string line in (_urlList.Text ?? "").Replace("\r", "").Split('\n'))
			{
				string u = line.Trim();
				if (u.StartsWith("http") && !extra.Contains(u)) extra.Add(u);
			}

			Dictionary<string, (int qi, string v)> m1 = await ScrapeOneAsync(rule, (_url1.Text ?? "").Trim(), stop1, targetQi, "站点1");
			// 中断后不要再开下一个站点（ScrapeOneAsync 里的 StartManual 会清取消标记，必须先拦住）
			if (XyProgress.CancelRequested) throw new OperationCanceledException();
			for (int i = 0; i < extra.Count; i++)
			{
				Dictionary<string, (int qi, string v)> mm = await ScrapeOneAsync(rule, extra[i], stop1, targetQi, "站点" + (i + 2));
				foreach (var kv in mm) m1[kv.Key] = kv.Value;
				if (XyProgress.CancelRequested) throw new OperationCanceledException();
			}
			Dictionary<string, (int qi, string v)> m2 = new();
			if (!string.IsNullOrEmpty((_url2.Text ?? "").Trim()))
			{
				Log("————————————");
				m2 = await ScrapeOneAsync(rule, (_url2.Text ?? "").Trim(), stop2, targetQi, "站点2");
				if (XyProgress.CancelRequested) throw new OperationCanceledException();
			}

			Dictionary<string, (int qi, string v)> all = new();
			foreach (var kv in m1) all[kv.Key] = kv.Value;
			foreach (var kv in m2) all[kv.Key] = kv.Value;

			if (all.Count == 0) { Log("\n❌ 没有抓到数据。"); return; }

			// 上期特肖
			char special = '\0';
			string specialInfo = "";
			try
			{
				if (DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
				if (DrawStore.Rows.Count > 0)
				{
					Draw lastDraw = DrawStore.Rows[DrawStore.Rows.Count - 1];
					int tn = lastDraw.Balls[6];
					int yr = int.TryParse(lastDraw.Date.Substring(0, 4), out int yy) ? yy : DateTime.Now.Year;
					special = ZodiacOfNumber(tn, yr);
					specialInfo = "上期特肖：" + special + "（第" + lastDraw.Period.ToString("000") + "期 特码 " + tn.ToString("00") + "）";
				}
			}
			catch
			{
			}


			List<string> stats = new()
			{
				"\n🏆 统计结果 (共 " + all.Count + " 条)",
				"统计结果:"
			};

			Dictionary<char, int> cnt = new();
			foreach (char c in rule.Universe) cnt[c] = 0;
			foreach (var kv in all)
				foreach (char c in kv.Value.v)
					if (cnt.ContainsKey(c)) cnt[c]++;

			foreach (var g in cnt.Where(x => x.Value > 0).GroupBy(x => x.Value).OrderBy(g2 => g2.Key))
			{
				List<char> zs = g.Select(kv => kv.Key).ToList();
				stats.Add("【" + g.Key + "次】:" + string.Join(",", zs.Select(c => c == special ? c + "🔥" : c.ToString())) + ",(共" + zs.Count + "个)");
			}

			if (special != '\0' && cnt.TryGetValue(special, out int sc))
			{
				int same = cnt.Count(kv => kv.Value == sc);
				stats.Add("特肖 " + special + " 出现在「" + sc + "次」这一档，同档 " + same + " 个");
			}

			int total = all.Count;
			var list = cnt.Select(kv => new
			{
				z = kv.Key,
				count = kv.Value,
				prob = total > 0 ? kv.Value * 100.0 / total : 0
			}).OrderByDescending(x => x.count).ToList();

			stats.Add("\n📊 【" + (string.IsNullOrEmpty(rule.StatsTitle) ? "出现概率" : rule.StatsTitle) + "】");
			stats.Add("(" + rule.TheoryLabel + ",理论命中率 " + rule.TheoryPct.ToString("0.##") + "%)\n");

			HashSet<char> stars = list.OrderBy(x => Math.Abs(x.prob - rule.TheoryPct)).Take(3).Select(x => x.z).ToHashSet();
			foreach (var it in list)
			{
				double diff = Math.Abs(it.prob - rule.TheoryPct);
				stats.Add(it.z + " : " + it.prob.ToString("0.0") + "% (" + it.count + "次) | 距"
					+ rule.TheoryPct.ToString("0.##") + "%差 " + diff.ToString("0.0") + "%"
					+ "" + (stars.Contains(it.z) ? " ⭐⭐⭐⭐⭐" : ""));
			}
			stats.Add("\n(总频次 " + cnt.Values.Sum() + " 次)");

			string statsText = string.Join("\n", stats);
			_last = statsText;
			try { await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(_last); } catch { }

			Log("\n" + new string('=', 18));
			Log(statsText);
			Log(new string('=', 18));

			int maxQi = all.Values.Select(x => x.qi).DefaultIfEmpty(0).Max();
			string saved = SaveTxt(rule, maxQi, _last);
			if (saved.Length > 0) Log("已保存：" + saved);

			_status.Text = "✓ 共 " + all.Count + " 条（已复制）";
			_status.TextColor = Color.FromArgb("#34C759");
		}
		catch (OperationCanceledException)
		{
			// 暂停中点中断 / 点中断：结果区写「已中断：已抓 N 页 | 数据 M 条」，和查询/统计同一口径
			_calcCard.MarkInterrupted();
			Log("\n" + _calcCard.StatusText);
		}
		catch (Exception ex)
		{
			Log("\n出错：" + ex);
		}
		finally
		{
			if (_calcCard.IsWorking) _calcCard.Finish("抓取结束");
			_cts?.Dispose();
			_cts = null;
			_run.IsEnabled = true;
		}
	}

	/// <summary>号码对应的实际生肖（按年份旋转）。</summary>
	private static char ZodiacOfNumber(int n, int year)
	{
		const string all = "鼠牛虎兔龙蛇马羊猴鸡狗猪";
		if (n < 1) n = 1;
		int r = ((year - 2020) % 12 + 12) % 12 + 1;
		int idx = ((r - 1 - ((n - 1) % 12)) % 12 + 12) % 12;
		return all[idx];
	}

	/// <summary>把结果写成 txt：App 数据目录/统计/规则名_第N期_时间.txt</summary>
	private static string SaveTxt(ScrapeRule rule, int qi, string text)
	{
		try
		{
			string dir = System.IO.Path.Combine(Microsoft.Maui.Storage.FileSystem.AppDataDirectory, "统计");
			System.IO.Directory.CreateDirectory(dir);
			string name = (rule?.Name ?? "抓取") + "_第" + qi + "期_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".txt";
			string path = System.IO.Path.Combine(dir, name);
			System.IO.File.WriteAllText(path, text ?? "");
			return path;
		}
		catch
		{
			return "";
		}
	}
}
