using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.controller.tm_tool;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.model.tm_tool;

public class SettingOption : BaseViewModelV2
{
	private readonly string PATH = "setting_options";

	private static SettingOption _instance;

	private ToolModeEnum toolMode;

	private ToolThemeEnum appTheme;

	private ToolNumModeEnum numMode = ToolNumModeEnum._49码;

	private string tongJiResultSeparator = " ";

	private bool enableHapticFeedback = true;

	public static SettingOption Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SettingOption();
			}
			return _instance;
		}
	}

	public ToolNumModeEnum NumMode
	{
		get
		{
			return numMode;
		}
		set
		{
			if (SetProperty<ToolNumModeEnum>(ref numMode, value, "NumMode"))
			{
				LivePlayerPrefs.SetNumber(PATH, "num_mode", (int)numMode);
				BallManager.Instance.CreateBalls(BallManager.Instance.CreateTime);
			}
		}
	}

	public ToolModeEnum ToolMode
	{
		get
		{
			return toolMode;
		}
		set
		{
			if (SetProperty<ToolModeEnum>(ref toolMode, value, "ToolMode"))
			{
				LivePlayerPrefs.SetNumber(PATH, "tool_mode", (int)toolMode);
			}
		}
	}

	public ToolThemeEnum AppTheme
	{
		get
		{
			return appTheme;
		}
		set
		{
			if (SetProperty<ToolThemeEnum>(ref appTheme, value, "AppTheme"))
			{
				LivePlayerPrefs.SetNumber(PATH, "app_theme", (int)appTheme);
			}
		}
	}

	public bool EnableHapticFeedback
	{
		get
		{
			return enableHapticFeedback;
		}
		set
		{
			if (SetProperty<bool>(ref enableHapticFeedback, value, "EnableHapticFeedback"))
			{
				LivePlayerPrefs.SetBool(PATH, "enable_haptic_feed_back", enableHapticFeedback);
			}
		}
	}

	public string TongJiResultSeparator
	{
		get
		{
			return tongJiResultSeparator;
		}
		set
		{
			if (SetProperty<string>(ref tongJiResultSeparator, value, "TongJiResultSeparator"))
			{
				LivePlayerPrefs.SetString(PATH, "tongji_result_separator", tongJiResultSeparator);
			}
		}
	}

	public SettingOption()
	{
		if (LivePlayerPrefs.HasKey(PATH, "tongji_result_separator"))
		{
			tongJiResultSeparator = LivePlayerPrefs.GetString(PATH, "tongji_result_separator");
		}
		if (LivePlayerPrefs.HasKey(PATH, "num_mode"))
		{
			numMode = (ToolNumModeEnum)LivePlayerPrefs.GetInt(PATH, "num_mode");
		}
		if (LivePlayerPrefs.HasKey(PATH, "tool_mode"))
		{
			toolMode = (ToolModeEnum)LivePlayerPrefs.GetInt(PATH, "tool_mode");
		}
		if (LivePlayerPrefs.HasKey(PATH, "app_theme"))
		{
			appTheme = (ToolThemeEnum)LivePlayerPrefs.GetInt(PATH, "app_theme");
		}
		if (LivePlayerPrefs.HasKey(PATH, "enable_haptic_feed_back"))
		{
			enableHapticFeedback = LivePlayerPrefs.GetBool(PATH, "enable_haptic_feed_back");
		}
	}
}
