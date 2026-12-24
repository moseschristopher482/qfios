using System;

namespace QFApp.Services
{
	/// <summary>
	/// 版本 / 引擎号（iOS 与桌面共用的唯一来源）。
	/// 每次出包改这里的 EngineBuild 即可（格式 ENG-yyyy-MM-dd-HHmm）。
	/// </summary>
	public static class BuildInfo
	{
		/// <summary>产品版本号。</summary>
		public const string AppVersion = "1.2.10";

		/// <summary>引擎构建号（打包时间），例如 ENG-2026-12-13-0031。</summary>
		public const string EngineBuild = "ENG-2026-12-24-0125";

		/// <summary>打包日期文本。</summary>
		public const string BuildDate = "2026-12-18";

		/// <summary>「关于」三行里的标题行。</summary>
		public static string VersionLine
		{
			get { return "AI数据大师 电脑版 v" + AppVersion; }
		}

		public static string EngineLine
		{
			get { return "引擎 " + EngineBuild; }
		}
	}
}
