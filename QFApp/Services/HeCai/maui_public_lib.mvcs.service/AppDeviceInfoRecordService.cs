using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.service;

public class AppDeviceInfoRecordService
{
	private static AppDeviceInfoRecordService? instance;

	protected LiveHttpClient _client;

	public static AppDeviceInfoRecordService Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new AppDeviceInfoRecordService();
			}
			return instance;
		}
	}

	private AppDeviceInfoRecordService()
	{
		_client = new LiveHttpClient(new LiveHttpClient.ServerConfigBean
		{
			ConnectTimeout = 30000.0
		});
	}

	public async Task<Dictionary<string, object>> Record(AppTypeEnum appType, bool immediatelyDownApk = false)
	{
		string url = $"{DefaultData.ApiServiceUrl}{ApiRouter.AppDeviceInfoRecord}";
		string machineCode = MachineCodeTool.GetMachineCode();
		DisplayInfo mainDisplayInfo = DeviceDisplay.Current.MainDisplayInfo;
		Dictionary<string, object> form = new Dictionary<string, object>
		{
			{ "app_type", appType },
			{ "machine_code", machineCode },
			{
				"device_type",
				((object)DeviceInfo.DeviceType/*cast due to constrained. prefix*/).ToString()
			},
			{
				"platform",
				((object)DeviceInfo.Platform/*cast due to constrained. prefix*/).ToString()
			},
			{
				"platform_version",
				DeviceInfo.VersionString.ToString()
			},
			{
				"idiom",
				((object)DeviceInfo.Idiom/*cast due to constrained. prefix*/).ToString()
			},
			{
				"manufacturer",
				DeviceInfo.Manufacturer.ToString()
			},
			{
				"model",
				DeviceInfo.Model.ToString()
			},
			{ "screen_width", mainDisplayInfo.Width },
			{ "screen_height", mainDisplayInfo.Height },
			{ "screen_density", mainDisplayInfo.Density },
			{ "screen_refresh_rate", mainDisplayInfo.RefreshRate }
		};
		form.Add("version_code", VersionTracking.CurrentBuild);
		form.Add("version_name", VersionTracking.CurrentVersion);
		try
		{
			await _client.Post(url, form);
		}
		catch (Exception)
		{
		}
		return form;
	}
}
