using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.service;

public class PageBase : ContentPage
{
	protected override void OnAppearing()
	{
		OnAppearing();
		SingleInstance<CurrentPageService>.Instance.CurrentPage = this;
	}
}
