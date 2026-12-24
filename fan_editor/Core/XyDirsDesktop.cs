using System;
using System.IO;

namespace QFApp.Services;

/// <summary>
/// 桌面版最小 XyDirs（只给 FanGuard / 文件浏览面板用）。
///
/// 仓库里的 QFApp\Services\XyDirs.cs 依赖 MAUI（FileSystem.AppDataDirectory），
/// WinForms 版不能直接引用，这里按同一套目录约定实现，不含 MAUI 依赖：
///   {XY}\方案组\   ← 方案文件
///   {XY}\公式库\   ← 公式库
/// 桌面电脑版装好以后 XY 在安装目录下（本机 = D:\逍遥\新澳\XY），
/// 所以先认 D:\逍遥\新澳\XY，再认「我的文档\XY」，都不在就退回默认路径（只用于拼路径，不建目录）。
/// </summary>
internal static class XyDirs
{
	/// <summary>测试/换机器用：直接指定 XY 根目录。</summary>
	public static string RootOverride;

	private static readonly string[] Candidates =
	{
		@"D:\逍遥\新澳\XY",
	};

	/// <summary>XY 根目录（= 方案组 的上一级）。</summary>
	public static string Root
	{
		get
		{
			if (!string.IsNullOrEmpty(RootOverride)) return RootOverride;
			string env = "";
			try { env = Environment.GetEnvironmentVariable("FANEDITOR_XY"); } catch { }
			if (!string.IsNullOrEmpty(env)) return env.TrimEnd('\\', '/');

			for (int i = 0; i < Candidates.Length; i++)
			{
				try { if (Directory.Exists(Candidates[i])) return Candidates[i]; } catch { }
			}
			string docs = "";
			try { docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); } catch { }
			if (!string.IsNullOrEmpty(docs))
			{
				string d = Path.Combine(docs, "XY");
				try { if (Directory.Exists(d)) return d; } catch { }
			}
			// 一个都不在：仍按桌面版默认位置拼（只用于展示/拼路径）
			return Candidates[0];
		}
	}

	public static string PlanDir { get { return Path.Combine(Root, "方案组"); } }
	public static string LibDir { get { return Path.Combine(Root, "公式库"); } }
}
