using System;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai;

namespace QFApp.Pages.HeCai;

/// <summary>
/// 数据大师首页「统计器」卡片的入口。
///
/// 只推统计器自己的 <see cref="MainPage"/>，不进它的 AppShell / AppWindow：
/// 数据大师的 MainTabs + NavigationPage 仍然是唯一宿主，统计器只是压在栈上的一层页面，
/// 左上角的系统返回可以直接回到数据大师首页。
/// </summary>
public static class HeCaiEntry
{
	public static async void Open(Page from)
	{
		if (from == null) return;
		try
		{
			HeCaiTheme.Ensure();
			try
			{
				QFApp.Services.HeCai.mvcs.model.tm_tool.SettingOption.Instance.ToolMode =
					QFApp.Services.HeCai.mvcs.model.enums.tm_tool.ToolModeEnum.统计器;
			}
			catch { }
			MainPage page = new MainPage
			{
				Title = "统计器"
			};
			HeCaiNav.Attach(from.Navigation);
			await from.Navigation.PushAsync(page);
		}
		catch (Exception ex)
		{
			try
			{
				await from.DisplayAlert("统计器打不开", ex.Message, "好");
			}
			catch
			{
			}
		}
	}
}
