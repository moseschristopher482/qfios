using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace QFApp.Pages
{
	/// <summary>
	/// 全屏列表选择（替代 iOS 原生 ActionSheet）：整页列表、行高紧凑、当前项高亮。
	/// 用户返回/取消时结果为空串，调用方按「没选」处理即可。
	/// </summary>
	public static class Pickers
	{
		public static async Task<string> Choose(Page host, string title, IList<string> items, int selected = -1)
		{
			if (host == null || items == null || items.Count == 0) return "";
			TaskCompletionSource<string> tcs = new TaskCompletionSource<string>();
			PickListSheet page = null;
			page = new PickListSheet(title, items, selected, delegate (int idx)
			{
				// 选中：PickListSheet 先把自己 Pop 掉、等 Pop 完成才回调到这里，
				// 调用方随后 Push 的目标页不会再被列表页那次 Pop 带走（切窗口跳不过去的老 bug）。
				tcs.TrySetResult(idx >= 0 && idx < items.Count ? items[idx] : "");
			});
			page.Disappearing += delegate
			{
				// 返回键 / 取消按钮离开：当成取消。
				// 选中路径 Picked=true，结果由上面的回调在 Pop 完成后设置，这里不要抢。
				if (!page.Picked) tcs.TrySetResult("");
			};
			try
			{
				// 普通导航栈优先；PushAsync 不可用（页面不在 NavigationPage 里）时退回模态，
				// 不能像以前那样静默 return "" —— 调用方会表现为「点了没反应」。
				if (host.Navigation != null) await host.Navigation.PushAsync(page);
				else await host.Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(new NavigationPage(page)), false);
			}
			catch
			{
				try
				{
					await host.Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(new NavigationPage(page)), false);
				}
				catch
				{
					return "";
				}
			}
			return await tcs.Task;
		}

		public static async Task<int> ChooseIndex(Page host, string title, IList<string> items, int selected = -1)
		{
			string pick = await Choose(host, title, items, selected);
			if (string.IsNullOrEmpty(pick)) return -1;
			for (int i = 0; i < items.Count; i++) if (items[i] == pick) return i;
			return -1;
		}
	}
}
