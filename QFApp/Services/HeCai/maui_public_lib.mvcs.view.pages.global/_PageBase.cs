using Microsoft.Maui.Controls;

namespace QFApp.Services.HeCai.mvcs.view.pages.global;

public class _PageBase : ContentPage
{
	protected async void handlerBackLastPage(object sender, TappedEventArgs e)
	{
		await HeCaiNav.BackAsync();
	}
}
