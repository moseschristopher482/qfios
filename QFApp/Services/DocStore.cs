using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

/// <summary>
/// 本机资料库（喂资料）：导入 txt/md，自动切片，提问时按关键词检索最相关的几段。
/// 不做向量检索，用 2-gram 词频打分，够用且不依赖任何模型。
/// </summary>
public static class DocStore
{
	public sealed class Doc
	{
		public string Name = "";
		public string Text = "";
	}

	public sealed class Hit
	{
		public string Source = "";
		public string Text = "";
		public double Score;
	}

	private static readonly Dictionary<string, string> Cache = new Dictionary<string, string>();

	public static string Dir
	{
		get
		{
			string d = Path.Combine(FileSystem.AppDataDirectory, "docs");
			Directory.CreateDirectory(d);
			return d;
		}
	}

	public static List<string> Files()
	{
		List<string> list = new List<string>();
		try
		{
			foreach (string f in Directory.GetFiles(Dir, "*.*"))
			{
				string ext = Path.GetExtension(f).ToLowerInvariant();
				if (ext == ".gguf") continue;          // 模型不算资料
				list.Add(Path.GetFileName(f));
			}
		}
		catch
		{
		}
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list;
	}

	/// <summary>把字节按 UTF-8 → GBK 的顺序试探解码。</summary>
	public static string Decode(byte[] b)
	{
		if (b == null || b.Length == 0) return "";
		if (b.Length >= 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF)
			return Encoding.UTF8.GetString(b, 3, b.Length - 3);
		if (b.Length >= 2 && b[0] == 0xFF && b[1] == 0xFE) return Encoding.Unicode.GetString(b, 2, b.Length - 2);
		if (b.Length >= 2 && b[0] == 0xFE && b[1] == 0xFF) return Encoding.BigEndianUnicode.GetString(b, 2, b.Length - 2);
		try
		{
			return new UTF8Encoding(false, true).GetString(b);
		}
		catch
		{
			try
			{
				return Encoding.GetEncoding(936).GetString(b);
			}
			catch
			{
				return Encoding.UTF8.GetString(b);
			}
		}
	}

	/// <summary>直接存字节（导入文件用，自动识别编码）。</summary>
	public static void SaveBytes(string name, byte[] data)
	{
		Save(name, Decode(data));
	}

	public static void Save(string name, string text)
	{
		if (string.IsNullOrWhiteSpace(name)) name = "资料" + DateTime.Now.ToString("MMdd-HHmmss");
		if (Path.GetExtension(name).Length == 0) name += ".txt";
		File.WriteAllText(Path.Combine(Dir, name), text ?? "", Encoding.UTF8);
		Cache.Clear();
	}

	public static void Delete(string name)
	{
		try
		{
			string p = Path.Combine(Dir, name);
			if (File.Exists(p)) File.Delete(p);
		}
		catch
		{
		}
		Cache.Clear();
	}

	private static string Load(string name)
	{
		if (Cache.TryGetValue(name, out string t)) return t;
		try
		{
			t = File.ReadAllText(Path.Combine(Dir, name));
		}
		catch
		{
			t = "";
		}
		Cache[name] = t;
		return t;
	}

	/// <summary>按空行/标题切段，每段不超过 ~500 字。</summary>
	private static List<string> Chunks(string text)
	{
		List<string> outList = new List<string>();
		if (string.IsNullOrEmpty(text)) return outList;
		string[] parts = text.Replace("\r\n", "\n").Split('\n');
		StringBuilder cur = new StringBuilder();
		foreach (string raw in parts)
		{
			string ln = raw.TrimEnd();
			if (ln.Length == 0)
			{
				if (cur.Length > 40) { outList.Add(cur.ToString()); cur.Clear(); }
				continue;
			}
			cur.Append(ln).Append('\n');
			if (cur.Length > 500) { outList.Add(cur.ToString()); cur.Clear(); }
		}
		if (cur.Length > 20) outList.Add(cur.ToString());
		return outList;
	}

	private static List<string> Bigrams(string s)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrEmpty(s)) return list;
		string t = s.Replace(" ", "").Replace("\n", "").ToLowerInvariant();
		for (int i = 0; i + 1 < t.Length; i++) list.Add(t.Substring(i, 2));
		return list;
	}

	/// <summary>检索最相关的 top 段。</summary>
	public static List<Hit> Search(string query, int top)
	{
		List<Hit> hits = new List<Hit>();
		List<string> qg = Bigrams(query ?? "");
		if (qg.Count == 0) return hits;

		Dictionary<string, int> qf = new Dictionary<string, int>();
		foreach (string g in qg) qf[g] = qf.TryGetValue(g, out int c) ? c + 1 : 1;

		List<string> files = Files();
		if (files.Count == 0) return hits;

		// 文档频率，算 idf
		Dictionary<string, int> df = new Dictionary<string, int>();
		List<(string name, string chunk)> all = new List<(string, string)>();
		foreach (string f in files)
		{
			foreach (string ch in Chunks(Load(f)))
			{
				all.Add((f, ch));
				foreach (string g in new HashSet<string>(Bigrams(ch)))
				{
					df[g] = df.TryGetValue(g, out int d) ? d + 1 : 1;
				}
			}
		}
		int n = Math.Max(1, all.Count);

		foreach ((string name, string chunk) in all)
		{
			List<string> cg = Bigrams(chunk);
			if (cg.Count == 0) continue;
			Dictionary<string, int> cf = new Dictionary<string, int>();
			foreach (string g in cg) cf[g] = cf.TryGetValue(g, out int c) ? c + 1 : 1;

			double score = 0;
			foreach (KeyValuePair<string, int> kv in qf)
			{
				if (!cf.TryGetValue(kv.Key, out int tf)) continue;
				int d = df.TryGetValue(kv.Key, out int dd) ? dd : 1;
				double idf = Math.Log(1.0 + (double)n / d);
				score += kv.Value * (1.0 + Math.Log(1 + tf)) * idf;
			}
			if (score > 0) hits.Add(new Hit { Source = name, Text = chunk.Trim(), Score = score });
		}

		hits.Sort((a, b) => b.Score.CompareTo(a.Score));
		if (hits.Count > top) hits.RemoveRange(top, hits.Count - top);
		return hits;
	}

	/// <summary>把检索结果拼成给模型看的上下文。</summary>
	public static string Context(string query, int top = 3, int maxChars = 1800)
	{
		List<Hit> hits = Search(query, top);
		if (hits.Count == 0) return "";
		StringBuilder sb = new StringBuilder();
		foreach (Hit h in hits)
		{
			string body = h.Text;
			if (sb.Length + body.Length > maxChars) body = body.Substring(0, Math.Max(0, maxChars - sb.Length));
			sb.Append("【").Append(h.Source).Append("】\n").Append(body).Append("\n\n");
			if (sb.Length >= maxChars) break;
		}
		return sb.ToString().TrimEnd();
	}
}
