using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.service;

public class AppAdService : SingleServiceInstance<AppAdService>
{
	public class GetRandForm : I_Form
	{
		public Dictionary<string, object> ToForm()
		{
			return new Dictionary<string, object>();
		}
	}

	public class AppAdItem : BaseViewModelV2, I_ServiceData
	{
		private string img = string.Empty;

		private AdJumpTypeEnum jumpType = AdJumpTypeEnum.App内跳转;

		private string jumpUrl = string.Empty;

		[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
		private AsyncRelayCommand? jumpCommand;

		public string Img
		{
			get
			{
				return HttpTool.FormatHttpUrl(img);
			}
			private set
			{
				SetProperty<string>(ref img, value, "Img");
			}
		}

		public AdJumpTypeEnum JumpType
		{
			get
			{
				return jumpType;
			}
			private set
			{
				SetProperty<AdJumpTypeEnum>(ref jumpType, value, "JumpType");
			}
		}

		public string JumpUrl
		{
			get
			{
				return jumpUrl;
			}
			private set
			{
				SetProperty<string>(ref jumpUrl, value, "JumpUrl");
			}
		}

		[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
		[ExcludeFromCodeCoverage]
		public IAsyncRelayCommand JumpCommand
		{
			get
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Expected Obj, but got Unknown
				//IL_0023: Expected Obj, but got Unknown
				AsyncRelayCommand obj = jumpCommand;
				if (obj == null)
				{
					AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)Jump);
					AsyncRelayCommand val2 = val;
					jumpCommand = val;
					obj = val2;
				}
				return (IAsyncRelayCommand)(object)obj;
			}
		}

		public void Copy(Dictionary<string, object> data)
		{
			if (data.ContainsKey("img"))
			{
				img = data["img"].ToString();
			}
			if (data.ContainsKey("jump_type") && uint.TryParse(data["jump_type"].ToString(), out var result))
			{
				jumpType = (AdJumpTypeEnum)result;
			}
			if (data.ContainsKey("jump_url"))
			{
				jumpUrl = data["jump_url"].ToString();
			}
		}

		public void CopyOther(AppAdItem other)
		{
			Img = other.img;
			JumpType = other.JumpType;
			JumpUrl = other.JumpUrl;
		}

		private async Task Jump()
		{
			_ = 1;
			try
			{
				switch (JumpType)
				{
				case AdJumpTypeEnum.App内跳转:
				{
					ShellNavigationQueryParameters val = new ShellNavigationQueryParameters();
					val.Add("web_url", (object)JumpUrl);
					ShellNavigationQueryParameters val2 = val;
					await HeCaiNav.GoAsync("WebViewPage", val2);
					break;
				}
				case AdJumpTypeEnum.浏览器打开:
				{
					Uri uri = new Uri(JumpUrl);
					await BrowserExtensions.OpenAsync(Browser.Default, uri, (BrowserLaunchMode)1);
					break;
				}
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private readonly string router = "/api/hecai/app-ad";

	public async Task<Body<AppAdItem>> GetRandInfo(GetRandForm form)
	{
		return await _Post<AppAdItem>(DefaultData.ApiServiceUrl + router + "/get-rand-info", form);
	}
}
