using Microsoft.Maui.Graphics;

namespace QFApp.Services.HeCai.utils.platforms_services;

public interface IPlatformService
{
	void SetStatusBarColor(Color color);

	int getNavBarHeight();

	int getStatusBarHeight();

	bool isNavBarVisible();
}
