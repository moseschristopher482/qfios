using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
#if ANDROID
using Android.App;
using Android.Content;
using Android.Net;
using Android.OS;
using AndroidX.Core.Content;
using Java.IO;
#endif
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Graphics;
using Microsoft.Maui.Storage;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.service;

public class UpgradeServiceBase : BaseViewModel
{
	public readonly struct UpgradeModeEnum : IEquatable<UpgradeModeEnum>
	{
		private readonly string mode;

		public static UpgradeModeEnum App内更新 { get; } = new UpgradeModeEnum("app");

		public static UpgradeModeEnum 重新下载更新 { get; } = new UpgradeModeEnum("down");

		private UpgradeModeEnum(string _mode)
		{
			if (_mode == null)
			{
				throw new ArgumentNullException("mode");
			}
			if (_mode.Length == 0)
			{
				throw new ArgumentException("mode");
			}
			mode = _mode;
		}

		public bool Equals(UpgradeModeEnum other)
		{
			return Equals(other.mode);
		}

		public override string ToString()
		{
			return mode ?? string.Empty;
		}

		public static explicit operator UpgradeModeEnum(string? v)
		{
			if (!(v == "app"))
			{
				if (v == "down")
				{
					return 重新下载更新;
				}
				return App内更新;
			}
			return App内更新;
		}
	}

	public class UpgradeServiceResult : BaseViewModelV2
	{
		private bool needUpdate;

		private bool forceUpdate;

		private string newVersion = string.Empty;

		private string newVersionDes = string.Empty;

		public string downUrl = string.Empty;

		public string fileMd5 = string.Empty;

		private UpgradeModeEnum upgradeMode;

		public bool NeedUpdate
		{
			get
			{
				return needUpdate;
			}
			set
			{
				SetProperty<bool>(ref needUpdate, value, "NeedUpdate");
			}
		}

		public bool ForceUpdate
		{
			get
			{
				return forceUpdate;
			}
			set
			{
				forceUpdate = value;
			}
		}

		public string NewVersion
		{
			get
			{
				return newVersion;
			}
			set
			{
				SetProperty<string>(ref newVersion, value, "NewVersion");
			}
		}

		public string NewVersionDes
		{
			get
			{
				return newVersionDes;
			}
			set
			{
				SetProperty<string>(ref newVersionDes, value, "NewVersionDes");
			}
		}

		public UpgradeModeEnum UpgradeMode
		{
			get
			{
				return upgradeMode;
			}
			set
			{
				upgradeMode = value;
			}
		}

		public void CopyOther(UpgradeServiceResult other)
		{
			NeedUpdate = other.NeedUpdate;
			ForceUpdate = other.ForceUpdate;
			NewVersion = other.NewVersion;
			NewVersionDes = other.NewVersionDes;
			UpgradeMode = other.UpgradeMode;
		}
	}

	protected LiveHttpClient? _client;

	private string tmpDownUrl = string.Empty;

	private string tmpFileMd5 = string.Empty;

	private CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

	public event EventHandler<double>? OnDowning;

	public event EventHandler? OnDownStartd;

	public event EventHandler? OnDownCompleted;

	public UpgradeServiceBase()
	{
		_client = new LiveHttpClient(new LiveHttpClient.ServerConfigBean
		{
			ConnectTimeout = 30000.0
		});
	}

	public void Check(AppTypeEnum appType, IView view = null)
	{
		Page page = Application.Current.Windows[0].Page;
		Task.Run(async () =>
		{
			UpgradeServiceResult upgradeResult = await CheckUpdatesAndInstall(appType);
			if (upgradeResult.NeedUpdate)
			{
				MainThreadStaticClass.InvokeOnMainThread(() =>
				{
					//IL_0033: Unknown result type (might be due to invalid IL or missing references)
					//IL_0038: Unknown result type (might be due to invalid IL or missing references)
					//IL_0043: Unknown result type (might be due to invalid IL or missing references)
					//IL_004e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0059: Unknown result type (might be due to invalid IL or missing references)
					//IL_0063: Unknown result type (might be due to invalid IL or missing references)
					//IL_006d: Unknown result type (might be due to invalid IL or missing references)
					//IL_007e: Unknown result type (might be due to invalid IL or missing references)
					//IL_0088: Unknown result type (might be due to invalid IL or missing references)
					//IL_0099: Unknown result type (might be due to invalid IL or missing references)
					//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
					//IL_00b3: Expected Obj, but got Unknown
					string text = "点击查看";
					TimeSpan duration = TimeSpan.FromSeconds(120L);
					Action action = async () =>
					{
						if (upgradeResult.ForceUpdate)
						{
							duration = TimeSpan.FromSeconds(10L);
							await page.DisplayAlertAsync("新版本" + upgradeResult.NewVersion, upgradeResult.NewVersionDes, "开始更新");
						}
						else if (await page.DisplayAlertAsync("新版本" + upgradeResult.NewVersion, upgradeResult.NewVersionDes, "开始更新", "下次更新"))
						{
							CheckNeedDownNewInstallPackage();
							await ((IAlert)Toast.Make("非常感谢支持,请耐心等待App后台下载更新完成,祝您万事如意!", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
						}
					};
					SnackbarOptions val = new SnackbarOptions
					{
						BackgroundColor = Colors.GreenYellow,
						TextColor = Colors.Black,
						ActionButtonTextColor = Colors.Gray,
						CornerRadius = new CornerRadius(10.0),
						Font = Microsoft.Maui.Font.SystemFontOfSize(24.0, (FontWeight)400, (FontSlant)0, true),
						ActionButtonFont = Microsoft.Maui.Font.SystemFontOfSize(14.0, (FontWeight)700, (FontSlant)0, true),
						CharacterSpacing = 0.5
					};
					((IAlert)Snackbar.Make("检测到新版本", action, text, (TimeSpan?)duration, val, view)).Show(cancellationTokenSource.Token);
				});
			}
		});
	}

	public async Task<UpgradeServiceResult> CheckUpdatesAsync(string routerPath, AppTypeEnum appType)
	{
		_ = DateTime.Now;
		string url = DefaultData.ApiServiceUrl + routerPath;
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		QFApp.Services.HeCai.utils.Version version = QFApp.Services.HeCai.utils.Version.GetVersion();
		dictionary.Add("version_code", version.CurrentBuild);
		dictionary.Add("version_name", version.CurrentVersion);
		dictionary.Add("app_type", appType);
		dictionary.Add("device_platform", ((object)DeviceInfo.Platform/*cast due to constrained. prefix*/).ToString().ToLower());
		UpgradeServiceResult result = new UpgradeServiceResult();
		try
		{
			LiveHttpClient.Result result2 = await _client.Post(url, dictionary);
			if (result2 != null && result2.code == 0 && result2.result is Dictionary<string, object> dictionary2 && dictionary2.ContainsKey("need_update"))
			{
				bool result3 = result.NeedUpdate;
				if (bool.TryParse(dictionary2["need_update"].ToString(), out result3))
				{
					result.NeedUpdate = result3;
					if (result.NeedUpdate && dictionary2.TryGetValue("item", out var value))
					{
						Dictionary<string, object> dictionary3 = (Dictionary<string, object>)value;
						string text = ((!dictionary3.ContainsKey("version_code")) ? "" : dictionary3["version_code"]?.ToString());
						string text2 = ((!dictionary3.ContainsKey("version_name")) ? "" : dictionary3["version_name"]?.ToString());
						if (dictionary3.ContainsKey("upgrade_mode") && dictionary3["upgrade_mode"] != null)
						{
							string text3 = dictionary3["upgrade_mode"].ToString();
							result.UpgradeMode = (UpgradeModeEnum)text3;
						}
						if (dictionary3.ContainsKey("force_update"))
						{
							bool result4 = result.ForceUpdate;
							if (bool.TryParse(dictionary3["force_update"].ToString(), out result4))
							{
								result.ForceUpdate = result4;
							}
						}
						if (dictionary3.ContainsKey("des"))
						{
							result.NewVersionDes = dictionary3["des"]?.ToString();
						}
						if (dictionary3.ContainsKey("url"))
						{
							result.downUrl = dictionary3["url"].ToString();
						}
						if (dictionary3.ContainsKey("file_md5"))
						{
							result.fileMd5 = dictionary3["file_md5"].ToString().ToUpper();
						}
						if (!string.IsNullOrEmpty(text) && !string.IsNullOrEmpty(text2))
						{
							result.NewVersion = text + "." + text2;
						}
					}
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}

	protected virtual string getRouterPath()
	{
		return string.Empty;
	}

	protected virtual string getDownFilePath()
	{
		if (!Directory.Exists(FileSystem.AppDataDirectory))
		{
			Directory.CreateDirectory(FileSystem.AppDataDirectory);
		}
		string packageName = AppInfo.Current.PackageName;
		return Path.Combine(FileSystem.AppDataDirectory, packageName + ".apk");
	}

	public async Task<UpgradeServiceResult> CheckUpdatesAsync(AppTypeEnum appType)
	{
		string routerPath = getRouterPath();
		UpgradeServiceResult upgradeServiceResult = await CheckUpdatesAsync(routerPath, appType);
		tmpDownUrl = upgradeServiceResult.downUrl;
		tmpFileMd5 = upgradeServiceResult.fileMd5;
		return upgradeServiceResult;
	}

	public async Task<UpgradeServiceResult> CheckUpdatesAndInstall(AppTypeEnum appType)
	{
		UpgradeServiceResult upgradeServiceResult = await CheckUpdatesAsync(appType);
		if (upgradeServiceResult.NeedUpdate && upgradeServiceResult.ForceUpdate)
		{
			DownAndInstall();
		}
		return upgradeServiceResult;
	}

	public void DownAndInstall()
	{
		getDownFilePath();
		CheckNeedDownNewInstallPackage();
	}

	public async void InstallNewVersion()
	{
		MainThreadStaticClass.InvokeOnMainThread(() =>
		{
			((IAlert)Toast.Make("开始安装", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
		});
		try
		{
#if ANDROID
			string packageName = AppInfo.Current.PackageName;
			string downFilePath = getDownFilePath();
			File val = new File(downFilePath);
			Intent val2 = new Intent("android.intent.action.VIEW");
			Uri val3;
			if ((int)VERSION.SdkInt >= 24)
			{
				val2.SetFlags((ActivityFlags)1);
				val3 = FileProvider.GetUriForFile(Application.Context, packageName + ".fileprovider", val);
			}
			else
			{
				val3 = Uri.FromFile(new File(downFilePath));
			}
			val2.SetDataAndType(val3, "application/vnd.android.package-archive");
			val2.AddFlags((ActivityFlags)268435456);
			Application.Context.StartActivity(val2);
#else
			// iOS 沙盒不允许应用自行安装 ipa：引导到 App Store / TestFlight 更新
			await Launcher.Default.OpenAsync(new Uri("https://apps.apple.com/"));
			MainThreadStaticClass.InvokeOnMainThread(() =>
			{
				((IAlert)Toast.Make("请通过 App Store 更新到最新版本", (ToastDuration)1, 14.0)).Show(default(CancellationToken));
			});
#endif
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			Exception ex3 = ex2;
			MainThreadStaticClass.InvokeOnMainThread(() =>
			{
				((IAlert)Toast.Make("安装Apk错误 " + ex3.Message, (ToastDuration)0, 14.0)).Show(default(CancellationToken));
			});
		}
	}

	public async void CheckNeedDownNewInstallPackage()
	{
		bool flag = false;
		bool canInstall = false;
		string downFile = getDownFilePath();
		if (File.Exists(downFile))
		{
			File.Delete(downFile);
		}
		if (File.Exists(downFile))
		{
			if (getLocalFileMd5(downFile) != tmpFileMd5)
			{
				flag = true;
			}
			else
			{
				canInstall = true;
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			OnDownStartd?.Invoke(this, new EventArgs());
			await Task.Run(async () =>
			{
				await DownloadFileAsync(DefaultData.DownServiceUrl + tmpDownUrl, (long downed, long total) =>
				{
				});
			});
			OnDownCompleted?.Invoke(this, new EventArgs());
			if (!(getLocalFileMd5(downFile) != tmpFileMd5))
			{
				canInstall = true;
			}
		}
		else
		{
			canInstall = true;
		}
		if (canInstall)
		{
			InstallNewVersion();
		}
	}

	public async Task DownloadFileAsync(string url, Action<long, long> downProgressAction)
	{
		string downFilePath = getDownFilePath();
		if (File.Exists(downFilePath))
		{
			File.Delete(downFilePath);
		}
		try
		{
			if (await _client.DownloadFile(url, downFilePath, downProgressAction))
			{
				MainThreadStaticClass.InvokeOnMainThread(() =>
				{
					((IAlert)Toast.Make("下载完成", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
				});
			}
			else
			{
				MainThreadStaticClass.InvokeOnMainThread(() =>
				{
					((IAlert)Toast.Make("失败  ", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
				});
			}
		}
		catch (Exception)
		{
		}
	}

	protected string getLocalFileMd5(string path)
	{
		if (string.IsNullOrWhiteSpace(path))
		{
			return string.Empty;
		}
		using MD5 mD = MD5.Create();
		using FileStream inputStream = File.OpenRead(path);
		return BitConverter.ToString(mD.ComputeHash(inputStream)).Replace("-", "").ToUpper();
	}
}
