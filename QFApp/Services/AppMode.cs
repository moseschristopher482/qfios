using System;
using System.IO;

namespace QFApp.Services;

/// <summary>
/// 在线 / 离线模式：
///   在线 = 联网更新开奖记录（新澳门、香港实时源）
///   离线 = 不联网，只用本地缓存或包内自带数据
/// 选择存在 XY/mode.txt，重启后保留。
/// </summary>
public static class AppMode
{
	private static bool _loaded;
	private static bool _online = true;

	public static bool Online
	{
		get
		{
			Load();
			return _online;
		}
		set
		{
			Load();
			_online = value;
			Save();
		}
	}

	public static string Text { get { return Online ? "在线" : "离线"; } }

	private static string FilePath
	{
		get
		{
			try
			{
				XyDirs.Ensure();
				return Path.Combine(XyDirs.Root, "mode.txt");
			}
			catch
			{
				return "";
			}
		}
	}

	public static void Load()
	{
		if (_loaded) return;
		_loaded = true;
		try
		{
			string p = FilePath;
			if (!string.IsNullOrEmpty(p) && File.Exists(p))
			{
				_online = !File.ReadAllText(p).Trim().Equals("offline", StringComparison.OrdinalIgnoreCase);
			}
		}
		catch
		{
		}
	}

	private static void Save()
	{
		try
		{
			string p = FilePath;
			if (!string.IsNullOrEmpty(p)) File.WriteAllText(p, _online ? "online" : "offline");
		}
		catch
		{
		}
	}
}
