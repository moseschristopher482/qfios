using System;
using System.Collections.Generic;
using System.IO;

namespace QFApp.Services;

/// <summary>
/// 方案步骤树文本缓存：键 = 文件路径 + mtime(+长度)，内存 LRU 最多 3 份。
/// 大方案（几万步）再进同一页时直接命中，避免重复读盘+拼几万行文本。
/// </summary>
internal static class PlanTreeCache
{
	public sealed class Entry
	{
		public string Path = "";
		public string Stamp = "";
		public List<string> Lines = new List<string>();
		public List<Microsoft.Maui.Graphics.Color> Colors = new List<Microsoft.Maui.Graphics.Color>();
		public List<XyStepTree.Node> Nodes = new List<XyStepTree.Node>();
		public long Bytes;
	}

	private const int MaxEntries = 3;
	private static readonly object Gate = new object();
	private static readonly List<Entry> Items = new List<Entry>();

	public static string Stamp(string path)
	{
		try
		{
			FileInfo fi = new FileInfo(path);
			if (!fi.Exists) return "";
			return fi.LastWriteTimeUtc.Ticks.ToString() + "|" + fi.Length.ToString();
		}
		catch { return ""; }
	}

	public static bool TryGet(string path, string stamp, out Entry entry)
	{
		entry = null;
		if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(stamp)) return false;
		lock (Gate)
		{
			for (int i = 0; i < Items.Count; i++)
			{
				Entry e = Items[i];
				if (e.Path == path && e.Stamp == stamp)
				{
					Items.RemoveAt(i);
					Items.Insert(0, e);   // 命中即提到最前（LRU）
					entry = e;
					return true;
				}
			}
		}
		return false;
	}

	public static void Put(string path, string stamp, List<string> lines, List<Microsoft.Maui.Graphics.Color> colors, List<XyStepTree.Node> nodes)
	{
		if (string.IsNullOrEmpty(path) || string.IsNullOrEmpty(stamp) || lines == null) return;
		lock (Gate)
		{
			for (int i = Items.Count - 1; i >= 0; i--)
			{
				if (Items[i].Path == path) Items.RemoveAt(i);
			}
			Items.Insert(0, new Entry
			{
				Path = path,
				Stamp = stamp,
				Lines = lines,
				Colors = colors ?? new List<Microsoft.Maui.Graphics.Color>(),
				Nodes = nodes ?? new List<XyStepTree.Node>(),
				Bytes = lines.Count
			});
			while (Items.Count > MaxEntries) Items.RemoveAt(Items.Count - 1);
		}
	}

	/// <summary>离开页面/换方案时清掉某个文件（可选）。</summary>
	public static void Drop(string path)
	{
		if (string.IsNullOrEmpty(path)) return;
		lock (Gate)
		{
			for (int i = Items.Count - 1; i >= 0; i--)
			{
				if (Items[i].Path == path) Items.RemoveAt(i);
			}
		}
	}

	public static int Count { get { lock (Gate) { return Items.Count; } } }
}
