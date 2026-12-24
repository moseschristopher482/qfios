using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace QFApp.Services;

/// <summary>一个源的成功率统计（<c>XY\抓取统计.json</c> 里的一条）。</summary>
public sealed class ScrapeStatRow
{
	[JsonPropertyName("源名")]
	public string Source { get; set; } = "";

	[JsonPropertyName("尝试")]
	public int Tries { get; set; }

	[JsonPropertyName("成功")]
	public int Ok { get; set; }

	[JsonPropertyName("失败")]
	public int Fail { get; set; }

	[JsonPropertyName("最后成功时间")]
	public string LastOk { get; set; } = "";

	/// <summary>成功率（0~1）。</summary>
	[JsonIgnore]
	public double Rate
	{
		get { return Tries > 0 ? (double)Ok / Tries : 0; }
	}

	public string Line()
	{
		return (string.IsNullOrEmpty(Source) ? "?" : Source)
			+ " 尝试 " + Tries + " / 成功 " + Ok + " / 失败 " + Fail
			+ " / 成功率 " + (Tries > 0 ? (Rate * 100).ToString("0.0") + "%" : "-")
			+ (string.IsNullOrEmpty(LastOk) ? "" : " / 最后成功 " + LastOk);
	}
}

/// <summary>
/// 每个源的抓取成功率：<c>XY\抓取统计.json</c>。
/// 只记「源级」一次尝试（同一源失败重试 2 次算一次尝试），所以成功率反映的是
/// 「这个源到底靠不靠谱」，不是网络抖动的次数。
/// </summary>
public static class ScrapeStats
{
	private static readonly object Gate = new object();
	private static readonly JsonSerializerOptions JsonOpt = new JsonSerializerOptions
	{
		WriteIndented = true,
		Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
	};

	public static string FilePath
	{
		get { return XyDirs.Cfg("抓取统计.json"); }
	}

	/// <summary>记一次源级尝试（成功/失败）。</summary>
	public static void Record(string source, bool ok)
	{
		if (string.IsNullOrWhiteSpace(source)) return;
		lock (Gate)
		{
			List<ScrapeStatRow> list = LoadCore();
			ScrapeStatRow hit = null;
			foreach (ScrapeStatRow r in list)
			{
				if (r != null && string.Equals(r.Source, source, StringComparison.Ordinal)) { hit = r; break; }
			}
			if (hit == null)
			{
				hit = new ScrapeStatRow { Source = source };
				list.Add(hit);
			}
			hit.Tries++;
			if (ok)
			{
				hit.Ok++;
				hit.LastOk = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			}
			else
			{
				hit.Fail++;
			}
			SaveCore(list);
		}
	}

	/// <summary>全部统计（按成功率从高到低）。</summary>
	public static List<ScrapeStatRow> All()
	{
		lock (Gate)
		{
			List<ScrapeStatRow> list = LoadCore();
			list.Sort(delegate (ScrapeStatRow a, ScrapeStatRow b)
			{
				int c = b.Rate.CompareTo(a.Rate);
				if (c != 0) return c;
				return string.Compare(a.Source, b.Source, StringComparison.Ordinal);
			});
			return list;
		}
	}

	/// <summary>给界面/日志用：每行一个源。</summary>
	public static string Summary()
	{
		List<ScrapeStatRow> list = All();
		if (list.Count == 0) return "还没有抓取统计（" + FilePath + "）";
		StringBuilder sb = new StringBuilder();
		sb.Append("抓取统计（").Append(FilePath).Append("）：");
		foreach (ScrapeStatRow r in list) sb.Append("\n").Append(r.Line());
		return sb.ToString();
	}

	private static List<ScrapeStatRow> LoadCore()
	{
		List<ScrapeStatRow> list = null;
		try
		{
			string f = FilePath;
			if (File.Exists(f))
			{
				string s = File.ReadAllText(f, Encoding.UTF8);
				if (!string.IsNullOrWhiteSpace(s)) list = JsonSerializer.Deserialize<List<ScrapeStatRow>>(s);
			}
		}
		catch
		{
			list = null;
		}
		if (list == null) list = new List<ScrapeStatRow>();
		return list;
	}

	private static void SaveCore(List<ScrapeStatRow> list)
	{
		try
		{
			string f = FilePath;
			string dir = Path.GetDirectoryName(f);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
			string tmp = f + ".tmp";
			File.WriteAllText(tmp, JsonSerializer.Serialize(list, JsonOpt), new UTF8Encoding(false));
			File.Move(tmp, f, true);
		}
		catch
		{
		}
	}
}
