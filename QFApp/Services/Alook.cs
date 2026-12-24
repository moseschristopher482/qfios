using System;
using System.Threading.Tasks;

namespace QFApp.Services
{
	/// <summary>
	/// 用 Alook 浏览器打开网址：Alook 的 URL Scheme 是 Alook:// 后接要打开的链接
	/// （例如 Alook://https://xxx）。点一下网址/按钮就直接跳转 Alook；
	/// 没装 Alook 或打不开时自动退回系统默认浏览器。
	/// </summary>
	public static class Alook
	{
		public static async Task<bool> OpenAsync(string url)
		{
			string u = (url ?? "").Trim();
			if (u.Length == 0) return false;
			if (!u.StartsWith("http://", StringComparison.OrdinalIgnoreCase) && !u.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
				return false;

			// iOS 上用原生 OpenUrl 传原始字符串，避免 new Uri() 把 https:// 里的冒号吃掉
#if IOS
			try
			{
				Foundation.NSUrl ns = new Foundation.NSUrl("Alook://" + u);
				if (UIKit.UIApplication.SharedApplication.OpenUrl(ns)) return true;
			}
			catch { }
#endif
			// 非 iOS / 原生跳转失败：退回系统浏览器
			try { return await Microsoft.Maui.ApplicationModel.Launcher.Default.OpenAsync(new Uri(u)); }
			catch { return false; }
		}
	}
}
