using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

/// <summary>「计算项定义.txt」导入：年份换肖/换表时，用它覆盖内置生肖表。</summary>
public static class CalcItemStore
{
	/// <summary>号码 → 生肖取值(1起) 的覆盖表；null 表示用内置表</summary>
	public static int[] XiaoOverride;

	public static string Source = "";

	public static string Path
	{
		get { return System.IO.Path.Combine(FileSystem.AppDataDirectory, "calc_items.txt"); }
	}

	public static readonly string[] Names =
	{ "鼠", "牛", "虎", "兔", "龙", "蛇", "马", "羊", "猴", "鸡", "狗", "猪" };

	private static string Decode(byte[] bytes)
	{
		string s = Encoding.UTF8.GetString(bytes);
		if (s.IndexOf("生肖", StringComparison.Ordinal) >= 0)
		{
			return s;
		}
		try
		{
			s = Encoding.GetEncoding(936).GetString(bytes);
		}
		catch
		{
		}
		return s;
	}

	/// <summary>解析文本，返回是否成功。</summary>
	public static bool Apply(string text)
	{
		if (string.IsNullOrEmpty(text)) return false;
		int[] map = new int[50];
		bool inXiao = false;
		int idx = 0;
		foreach (string raw in text.Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length == 0) continue;
			if (line.StartsWith("自定义选项＝"))
			{
				inXiao = line.Substring(6).Trim() == "生肖";
				continue;
			}
			if (!inXiao || line.IndexOf('‖') < 0) continue;
			string[] parts = line.Split('‖');
			string name = parts[0].Trim();
			int xi = Array.IndexOf(Names, name);
			if (xi < 0) continue;
			foreach (string t in parts[1].Split(','))
			{
				int n;
				if (int.TryParse(t.Trim(), out n) && n >= 1 && n <= 49)
				{
					map[n] = xi + 1;
					idx++;
				}
			}
		}
		if (idx < 40) return false;      // 至少要覆盖大部分号码
		XiaoOverride = map;
		MxyEngine.XiaoOverride = map;
		return true;
	}

	public static async Task<bool> LoadFromFileAsync(string localPath)
	{
		try
		{
			if (!System.IO.File.Exists(localPath)) return false;
			byte[] bytes = System.IO.File.ReadAllBytes(localPath);
			if (!Apply(Decode(bytes))) return false;
			System.IO.File.WriteAllBytes(Path, bytes);
			Source = System.IO.Path.GetFileName(localPath);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static async Task LoadSavedAsync()
	{
		try
		{
			if (System.IO.File.Exists(Path))
			{
				if (Apply(Decode(System.IO.File.ReadAllBytes(Path))))
				{
					Source = "已保存的定义";
				}
			}
		}
		catch
		{
		}
	}
}
