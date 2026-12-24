using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using QFApp.Services;

namespace QFApp.Services
{
	/// <summary>远端 ai.json 里的一条抓取规则（OTA）。</summary>
	public sealed class OtaScrapeRule
	{
		public string Id = "";
		public string Kind = "";
		public string ListUrl = "";
		public string ListRegex = "";
		public string BodyRegex = "";
		public string Note = "";
	}

	/// <summary>把远端规则合并进本机：同 Id 覆盖，保留用户自建；写 XY\抓取规则.json + 更新日志。</summary>
	public static class ScrapeRuleOta
	{
		public static string JsonPath { get { return Path.Combine(XyDirs.Root, "抓取规则.json"); } }
		public static string LogPath { get { return Path.Combine(XyDirs.Root, "抓取规则更新.log"); } }

		/// <summary>最近一次 Apply 成功合并的条数（界面提示用）。</summary>
		public static int LastMergedCount { get; private set; }

		/// <summary>应用一批远端规则，返回成功合并的条数。</summary>
		public static int Apply(List<OtaScrapeRule> rules, int version)
		{
			int ok = 0, fail = 0;
			if (rules != null)
			{
				foreach (OtaScrapeRule o in rules)
				{
					if (o == null || string.IsNullOrEmpty(o.Id)) continue;
					try
					{
						ScrapeRule r = new ScrapeRule
						{
							Id = o.Id,
							Name = string.IsNullOrEmpty(o.Note) ? o.Id : o.Note,
							Kind = o.Kind ?? "",
							Url = o.ListUrl ?? "",
							ListPattern = o.ListRegex ?? "",
							ItemPattern = o.BodyRegex ?? "",
							SourceName = string.IsNullOrEmpty(o.Note) ? o.Id : o.Note,
							Encoding = "自动"
						};
						ScrapeRule exist = ScrapeRuleStore.Load().FirstOrDefault(x => x != null && x.Id == o.Id);
						string err;
						bool done = exist != null ? ScrapeRuleStore.Update(r, out err) : ScrapeRuleStore.Add(r, out err);
						if (done) ok++; else { fail++; Log("失败 " + o.Id + "：" + err); }
					}
					catch (Exception ex) { fail++; Log("失败 " + o.Id + "：" + ex.Message); }
				}
			}
			try
			{
				JsonObject root = new JsonObject();
				root["version"] = version;
				root["updated"] = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
				JsonArray arr = new JsonArray();
				if (rules != null)
				{
					foreach (OtaScrapeRule o in rules)
					{
						if (o == null) continue;
						arr.Add(new JsonObject
						{
							["id"] = o.Id,
							["kind"] = o.Kind,
							["listUrl"] = o.ListUrl,
							["listRegex"] = o.ListRegex,
							["bodyRegex"] = o.BodyRegex,
							["note"] = o.Note
						});
					}
				}
				root["scrapeRules"] = arr;
				File.WriteAllText(JsonPath, root.ToJsonString(new JsonSerializerOptions
				{
					Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
					WriteIndented = true
				}), new UTF8Encoding(false));
			}
			catch (Exception ex) { Log("写抓取规则.json 失败：" + ex.Message); }
			LastMergedCount = ok;
			Log("v" + version + "：成 " + ok + " 条，失败 " + fail + " 条");
			return ok;
		}

		private static void Log(string line)
		{
			try
			{
				File.AppendAllText(LogPath, DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + line + "\r\n", new UTF8Encoding(false));
			}
			catch { }
		}
	}
}
