using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 自定义号码属性（照逍遥的「自定义号码属性格式说明」读入）。
/// 格式：每行 `名称‖号码1,号码2,...`，空行分段，文件里可以有多组选项。
/// </summary>
public static class CustomAttrStore
{
	public sealed class Item
	{
		public string Group = "";
		public string Name = "";
		public int[] Numbers = new int[0];
	}

	private static List<Item> _items;
	private static string _source = "";

	public static IReadOnlyList<Item> Items
	{
		get
		{
			if (_items == null) Load();
			return _items;
		}
	}

	public static string SourcePath { get { return _source; } }

	private static string[] CandidateFiles()
	{
		List<string> list = new List<string>();
		try
		{
			XyDirs.Ensure();
			list.Add(Path.Combine(XyDirs.Root, "计算项定义.txt"));
			list.Add(Path.Combine(XyDirs.Root, "自定义属性.txt"));
			list.Add(Path.Combine(XyDirs.Root, "参数选择", "计算项定义.txt"));
			string plan = Path.Combine(XyDirs.Root, "方案组");
			if (Directory.Exists(plan))
			{
				string[] found = Directory.GetFiles(plan, "计算项定义.txt", SearchOption.AllDirectories);
				for (int i = 0; i < found.Length; i++) list.Add(found[i]);
			}
		}
		catch
		{
		}
		return list.ToArray();
	}

	public static void Reload()
	{
		_items = null;
		Load();
	}

	private static void Load()
	{
		List<Item> items = new List<Item>();
		_source = "";
		string[] files = CandidateFiles();
		for (int i = 0; i < files.Length; i++)
		{
			try
			{
				if (!File.Exists(files[i])) continue;
				List<Item> one = ParseFile(files[i]);
				if (one.Count > 0)
				{
					items = one;
					_source = files[i];
					break;
				}
			}
			catch
			{
			}
		}
		_items = items;
	}

	/// <summary>解析一个「计算项定义」文件。</summary>
	public static List<Item> ParseFile(string path)
	{
		List<Item> list = new List<Item>();
		byte[] raw = File.ReadAllBytes(path);
		string text;
		try
		{
			text = new UTF8Encoding(false, true).GetString(raw);
		}
		catch
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
			text = Encoding.GetEncoding(936).GetString(raw);
		}

		string group = "";
		string[] lines = text.Replace("\r", "").Split('\n');
		for (int li = 0; li < lines.Length; li++)
		{
			string line = lines[li].Trim();
			if (line.Length == 0)
			{
				group = "";
				continue;
			}
			if (line.StartsWith("自定义选项", StringComparison.Ordinal))
			{
				int eq = line.IndexOf('＝');
				if (eq < 0) eq = line.IndexOf('=');
				if (eq > 0) group = line.Substring(eq + 1).Trim();
				continue;
			}
			int sep = line.IndexOf('‖');
			if (sep <= 0) continue;
			string name = line.Substring(0, sep).Trim();
			if (name.Length == 0) continue;
			List<int> nums = new List<int>();
			string[] parts = line.Substring(sep + 1).Split(',');
			for (int pi = 0; pi < parts.Length; pi++)
			{
				int v;
				if (int.TryParse(parts[pi].Trim(), out v) && v >= 1 && v <= 49 && !nums.Contains(v)) nums.Add(v);
			}
			if (nums.Count == 0) continue;
			Item it = new Item();
			it.Group = group;
			it.Name = name;
			it.Numbers = nums.ToArray();
			list.Add(it);
		}
		return list;
	}
}
