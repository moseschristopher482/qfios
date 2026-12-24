using System;
using System.Threading.Tasks;
#if IOS
using Microsoft.Maui.ApplicationModel;
#endif
using Microsoft.Maui.Storage;

namespace QFApp.Services
{
	/// <summary>iOS 备用图标：默认 / 生肖 / 深色 / 金色。切换必须在主线程，并把 NSError 显示出来。</summary>
	public static class AppIcons
	{
		public static readonly string[] Names = { "", "AppIcon2", "AppIcon3", "AppIcon4" };
		public static readonly string[] Labels = { "默认", "生肖款", "深色款", "金色款" };

		public static string Current
		{
			get { try { return Preferences.Get("app_icon", ""); } catch { return ""; } }
		}

		/// <summary>切换图标（主线程）；name 为空 = 默认。返回给用户看的提示。</summary>
		public static Task<string> SetAsync(string name)
		{
			try { Preferences.Set("app_icon", name ?? ""); } catch { }
			TaskCompletionSource<string> tcs = new TaskCompletionSource<string>();
#if IOS
			MainThread.BeginInvokeOnMainThread(delegate
			{
				try
				{
					UIKit.UIApplication.SharedApplication.SetAlternateIconName(
						string.IsNullOrEmpty(name) ? null : name,
						delegate (Foundation.NSError err)
						{
							if (err != null)
								tcs.TrySetResult("换图标失败：" + (err.LocalizedDescription ?? err.ToString()));
							else
								tcs.TrySetResult("已换图标，回到主屏查看（" + (string.IsNullOrEmpty(name) ? "默认" : name) + "）");
						});
				}
				catch (Exception ex) { tcs.TrySetResult("换图标失败：" + ex.Message); }
			});
			return tcs.Task;
#else
			return Task.FromResult("当前平台不支持换图标");
#endif
		}
	}
}
