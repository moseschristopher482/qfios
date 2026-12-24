using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;

namespace QFApp.Services;

/// <summary>一个开奖数据源的取数方式。</summary>
public enum DrawSourceKind
{
	/// <summary>「日期,期号,6正码,T特码」的整份文本（wuweicb 系列），能一次拿回全部历史。</summary>
	Txt,
	/// <summary>1234kj 的 JSON 接口，只能拿回最近几期（用来补最近漏掉的期次）。</summary>
	Json
}

/// <summary>一个候选数据源。</summary>
public sealed class DrawSource
{
	/// <summary>给人看的名字：主 / 备1 / 备2 / 接口（或 ini 里自定的名字）。</summary>
	public string Name = "";
	public string Url = "";
	public DrawSourceKind Kind = DrawSourceKind.Txt;
	/// <summary>JSON 源用：1234kj 的彩种号（实测 2033 = 新澳门私彩）。</summary>
	public int LotteryId;
	/// <summary>至少解析出多少期才算这份内容是对的（整份文本源 100，单期接口 1）。</summary>
	public int MinRows = 100;
	/// <summary>单个源最多等多久（秒）。</summary>
	public int TimeoutSec = 12;

	public override string ToString()
	{
		return Name + " " + Url;
	}
}

/// <summary>
/// 开奖数据源清单（硬编码默认 + XY\更新源.ini 覆盖）。
///
/// 默认顺序（任一成功即停，见 DrawUpdater）：
///   1. 主   https://wuweicb9.com/kj/CBAM1DHK1.txt            整份文本，实测可用
///   2. 备1  https://wuweicb1.com/kj/CBAM1DHK1.txt            同一份文件的另一台服务器
///   3. 备2  https://wuweicb9.com/kj/CBHK1.txt                备用变体（内容需校验，见下）
///   4. 接口 https://1234kj.net/api/HistoryOpenList?issueNum={year}&lotteryId=2033  JSON
///
/// 关于「备2」：这个文件确实是同一个站点、同一种「日期,期号,6码,T特码」文本，但实测它是
/// **香港彩**（2026-12-10 第 130 期），不是新澳（同一天是第 344 期）。直接并进新澳库会把
/// 期号搅乱，所以它只在「期号口径校验」通过时才会被采用；校验不通过就记一行日志、继续下一个源。
/// 校验逻辑在 DrawUpdater.Validate，判据是「最新一期的期号 ≈ 该日期在年内的第几天」（新澳成立）。
///
/// 换源不用重打包：XY\更新源.ini 每行一个 URL（按顺序尝试），
/// 支持 {year} / {lotteryId} 占位符；# 或 ; 开头是注释；也可以用「名字[TAB]URL」给源起名。
/// </summary>
public static class DrawSources
{
	/// <summary>1234kj 里新澳门私彩的 lotteryId（实测：CurrentInfo 返回 lastIssue=2026344、
	/// IssueOpenInfo?lotteryId=2033&amp;issue=2026344 返回 34,36,38,20,23,40,13，
	/// 与 wuweicb9 的 2026-12-10,344,...,T13 完全一致）。</summary>
	public const int XinAoLotteryId = 2033;

	/// <summary>覆盖用的配置文件（放在 XY 根目录，和 更新.ini 同级）。</summary>
	public const string IniFileName = "更新源.ini";

	public const string PrimaryUrl = "https://wuweicb9.com/kj/CBAM1DHK1.txt";
	public const string Spare1Url = "https://wuweicb1.com/kj/CBAM1DHK1.txt";
	public const string Spare2Url = "https://wuweicb9.com/kj/CBHK1.txt";
	public const string JsonUrl = "https://1234kj.net/api/HistoryOpenList?issueNum={year}&lotteryId=" + "2033";

	/// <summary>硬编码默认源列表（每次调用都新建，调用方可以随便改）。</summary>
	public static List<DrawSource> Default()
	{
		return new List<DrawSource>
		{
			new DrawSource { Name = "主", Url = PrimaryUrl, Kind = DrawSourceKind.Txt, MinRows = 100, TimeoutSec = 12 },
			new DrawSource { Name = "备1", Url = Spare1Url, Kind = DrawSourceKind.Txt, MinRows = 100, TimeoutSec = 12 },
			new DrawSource { Name = "备2", Url = Spare2Url, Kind = DrawSourceKind.Txt, MinRows = 100, TimeoutSec = 12 },
			new DrawSource
			{
				Name = "接口", Url = JsonUrl, Kind = DrawSourceKind.Json,
				LotteryId = XinAoLotteryId, MinRows = 1, TimeoutSec = 12
			},
		};
	}

	/// <summary>XY\更新源.ini 的路径（dir 传空就用当前 XY 根目录）。</summary>
	public static string IniPath(string dir)
	{
		string root = string.IsNullOrWhiteSpace(dir) ? SafeRoot() : dir;
		return Path.Combine(root, IniFileName);
	}

	private static string SafeRoot()
	{
		try { return XyDirs.Root; }
		catch { return Path.GetTempPath(); }
	}

	/// <summary>
	/// 取本次要用的源列表：XY\更新源.ini 里写了有效 URL 就用它（整份替换默认列表），
	/// 没有这个文件 / 里面一条有效 URL 都没有，就用硬编码默认。
	/// </summary>
	public static List<DrawSource> Load(string dir)
	{
		string ini = IniPath(dir);
		List<DrawSource> custom = ReadIni(ini);
		if (custom != null && custom.Count > 0) return custom;
		return Default();
	}

	/// <summary>读 ini（不存在或读不成返回空表）。</summary>
	public static List<DrawSource> ReadIni(string iniPath)
	{
		List<DrawSource> list = new List<DrawSource>();
		try
		{
			if (string.IsNullOrWhiteSpace(iniPath) || !File.Exists(iniPath)) return list;
			foreach (string raw in File.ReadAllLines(iniPath, Encoding.UTF8))
			{
				string line = (raw ?? "").Trim().TrimStart('\uFEFF');
				if (line.Length == 0) continue;
				if (line[0] == '#' || line[0] == ';') continue;

				string name = "";
				string url = line;
				int tab = line.IndexOf('\t');
				if (tab > 0)
				{
					name = line.Substring(0, tab).Trim();
					url = line.Substring(tab + 1).Trim();
				}
				if (url.Length == 0) continue;
				if (url.IndexOf("://", StringComparison.Ordinal) < 0) continue;   // 不是地址就当写错了，跳过

				DrawSource s = FromUrl(url);
				if (name.Length > 0) s.Name = name;
				else s.Name = "自定" + (list.Count + 1);
				list.Add(s);
			}
		}
		catch
		{
		}
		return list;
	}

	/// <summary>按地址判断取数方式（有 /api/ 就是 JSON 接口，否则当整份文本）。</summary>
	public static DrawSource FromUrl(string url)
	{
		string u = (url ?? "").Trim();
		DrawSource s = new DrawSource { Url = u };
		bool json = u.IndexOf("/api/", StringComparison.OrdinalIgnoreCase) >= 0;
		s.Kind = json ? DrawSourceKind.Json : DrawSourceKind.Txt;
		s.MinRows = json ? 1 : 100;
		s.TimeoutSec = 12;
		if (json)
		{
			s.LotteryId = XinAoLotteryId;
			Match m = Regex.Match(u, @"[?&]lotteryId=(\d+)", RegexOptions.IgnoreCase);
			int id;
			if (m.Success && int.TryParse(m.Groups[1].Value, out id) && id > 0) s.LotteryId = id;
			// 老写法 /api/CurrentInfo?lotteryId= 只给期号不给号码，这里换成能取到号码的接口
			if (u.IndexOf("CurrentInfo", StringComparison.OrdinalIgnoreCase) >= 0)
				s.Url = JsonUrl.Replace("2033", s.LotteryId.ToString(CultureInfo.InvariantCulture));
		}
		return s;
	}

	/// <summary>把 {year} / {lotteryId} 占位符换成真值。</summary>
	public static string Expand(string url, DrawSource s)
	{
		if (string.IsNullOrEmpty(url)) return "";
		string u = url;
		u = u.Replace("{year}", DateTime.Now.Year.ToString(CultureInfo.InvariantCulture));
		if (s != null && s.LotteryId > 0)
			u = u.Replace("{lotteryId}", s.LotteryId.ToString(CultureInfo.InvariantCulture));
		return u;
	}

	/// <summary>ini 里没有就写一份带注释的模板（只在第一次写，之后用户怎么改都不覆盖）。</summary>
	public static bool EnsureIni(string dir)
	{
		try
		{
			string ini = IniPath(dir);
			if (File.Exists(ini)) return false;
			string d = Path.GetDirectoryName(ini);
			if (!string.IsNullOrEmpty(d) && !Directory.Exists(d)) Directory.CreateDirectory(d);
			File.WriteAllText(ini, IniTemplate, new UTF8Encoding(false));
			return true;
		}
		catch
		{
			return false;
		}
	}

	/// <summary>模板内容（默认源 + 注释）。</summary>
	public const string IniTemplate =
		"; XY\\更新源.ini —— 开奖数据源。每行一个地址，按从上到下的顺序尝试，任一成功即停。\r\n" +
		"; 以 # 或 ; 开头的是注释，空行忽略。也可以用「名字[TAB]地址」给源起名。\r\n" +
		"; 占位符：{year} = 当前年份，{lotteryId} = JSON 接口的彩种号。\r\n" +
		"; 地址里带 /api/ 的按 JSON 接口处理，其它按「日期,期号,6码,T特码」的整份文本处理。\r\n" +
		"; 注意：CBHK1.txt 那个变体实测是香港彩（期号口径不同），校验不通过时会自动跳过。\r\n" +
		"主\t" + PrimaryUrl + "\r\n" +
		"备1\t" + Spare1Url + "\r\n" +
		"备2\t" + Spare2Url + "\r\n" +
		"接口\t" + JsonUrl + "\r\n";
}
