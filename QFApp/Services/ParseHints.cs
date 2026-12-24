using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;

namespace QFApp.Services
{
	/// <summary>
	/// 远端 ai.json 的 parseHints（OTA）：生肖表 / 标记词 / 分隔符 / 尾数标记 / 跳过已开出 / 优先最长。
	/// 由 AiConfig 在更新时写 XY\解析提示.json，SourceScraper 解析时真正使用。
	/// </summary>
	public static class ParseHints
	{
		public static string FilePath { get { return XyDirs.Cfg("解析提示.json"); } }

		public static string Zodiac = "鼠牛虎兔龙蛇马羊猴鸡狗猪";
		public static List<string> Markers = new List<string> { "平特一肖", "平特1肖", "平特肖", "①肖", "一肖", "生肖", "肖" };
		public static string MarkerSep = "：:|｜ 、";
		public static List<string> TailMarkers = new List<string> { "七尾", "六尾", "尾数", "尾" };
		public static bool SkipDrawn = true;
		public static bool PreferLongest = true;

		private static DateTime _stamp = DateTime.MinValue;

		/// <summary>每次解析前调用：文件变了就重读（读失败保留当前值）。</summary>
		public static void Refresh()
		{
			try
			{
				string path = FilePath;
				if (!File.Exists(path)) return;
				DateTime t = File.GetLastWriteTimeUtc(path);
				if (t == _stamp) return;
				_stamp = t;
				string text = File.ReadAllText(path, Encoding.UTF8);
				JsonObject o = JsonNode.Parse(text) as JsonObject;
				if (o == null) return;
				string z = (string)o["zodiac"];
				if (!string.IsNullOrEmpty(z)) Zodiac = z;
				JsonArray mk = o["markers"] as JsonArray;
				if (mk != null)
				{
					List<string> list = new List<string>();
					foreach (JsonNode n in mk) { string s = (string)n; if (!string.IsNullOrEmpty(s)) list.Add(s); }
					if (list.Count > 0) Markers = list;
				}
				string sep = (string)o["markerSep"];
				if (!string.IsNullOrEmpty(sep)) MarkerSep = sep;
				JsonArray tm = o["tailMarkers"] as JsonArray;
				if (tm != null)
				{
					List<string> list = new List<string>();
					foreach (JsonNode n in tm) { string s = (string)n; if (!string.IsNullOrEmpty(s)) list.Add(s); }
					if (list.Count > 0) TailMarkers = list;
				}
				JsonNode sd = o["skipDrawn"];
				if (sd != null) SkipDrawn = (bool)sd;
				JsonNode pl = o["preferLongest"];
				if (pl != null) PreferLongest = (bool)pl;
			}
			catch { }
		}

		/// <summary>保存提示（AiConfig 拉到 parseHints 后调用）；失败不影响配置更新。</summary>
		public static bool Save(string rawJson)
		{
			try
			{
				if (string.IsNullOrEmpty(rawJson)) return false;
				JsonObject o = JsonNode.Parse(rawJson) as JsonObject;
				if (o == null) return false;
				File.WriteAllText(FilePath, o.ToJsonString(new System.Text.Json.JsonSerializerOptions
				{
					Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
					WriteIndented = true
				}), new UTF8Encoding(false));
				_stamp = DateTime.MinValue;
				Refresh();
				return true;
			}
			catch { return false; }
		}
	}
}
