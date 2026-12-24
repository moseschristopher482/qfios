using Microsoft.Maui.ApplicationModel;

namespace QFApp.Services.HeCai.utils;

public class Version
{
	public string CurrentBuild = "1";

	public string CurrentVersion = "0.0";

	public static Version GetVersion()
	{
		return new Version
		{
			CurrentBuild = VersionTracking.CurrentBuild,
			CurrentVersion = VersionTracking.CurrentVersion
		};
	}
}
