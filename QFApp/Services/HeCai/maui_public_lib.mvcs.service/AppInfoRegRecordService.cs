using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.service;

public class AppInfoRegRecordService : SingleServiceInstance<AppInfoRegRecordService>
{
	public enum FeedbackStatusEnum
	{
		未反馈,
		已反馈
	}

	public class FormData : FormBase
	{
		private AppInfoRegTypeEnum regType = AppInfoRegTypeEnum.Suggestion;

		private string title = "";

		private string message = "";

		private FileInfo img;

		private AppTypeEnum appType = AppTypeEnum.TiaoMa;

		private string platform = string.Empty;

		private string platform_version = string.Empty;

		private string idiom = string.Empty;

		private string model = string.Empty;

		private string app_version = string.Empty;

		public AppInfoRegTypeEnum RegType
		{
			get
			{
				return regType;
			}
			set
			{
				SetProperty<AppInfoRegTypeEnum>(ref regType, value, "RegType");
			}
		}

		public string Title
		{
			get
			{
				return title;
			}
			set
			{
				SetProperty<string>(ref title, value, "Title");
			}
		}

		public string Message
		{
			get
			{
				return message;
			}
			set
			{
				SetProperty<string>(ref message, value, "Message");
			}
		}

		public FileInfo Img
		{
			get
			{
				return img;
			}
			set
			{
				SetProperty<FileInfo>(ref img, value, "Img");
			}
		}

		public AppTypeEnum AppType
		{
			get
			{
				return appType;
			}
			set
			{
				SetProperty<AppTypeEnum>(ref appType, value, "AppType");
			}
		}

		public string Platform
		{
			get
			{
				return platform;
			}
			set
			{
				SetProperty<string>(ref platform, value, "Platform");
			}
		}

		public string PlatformVersion
		{
			get
			{
				return platform_version;
			}
			set
			{
				SetProperty<string>(ref platform_version, value, "PlatformVersion");
			}
		}

		public string Idiom
		{
			get
			{
				return idiom;
			}
			set
			{
				SetProperty<string>(ref idiom, value, "Idiom");
			}
		}

		public string Model
		{
			get
			{
				return model;
			}
			set
			{
				SetProperty<string>(ref model, value, "Model");
			}
		}

		public string AppVersion
		{
			get
			{
				return app_version;
			}
			set
			{
				SetProperty<string>(ref app_version, value, "AppVersion");
			}
		}

		public void Reset()
		{
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			//IL_001b: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0036: Unknown result type (might be due to invalid IL or missing references)
			//IL_0037: Unknown result type (might be due to invalid IL or missing references)
			//IL_0073: Unknown result type (might be due to invalid IL or missing references)
			//IL_0078: Unknown result type (might be due to invalid IL or missing references)
			//IL_0079: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0093: Unknown result type (might be due to invalid IL or missing references)
			//IL_0094: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
			Title = string.Empty;
			Message = string.Empty;
			DevicePlatform val = DeviceInfo.Platform;
			if (val == DevicePlatform.Android)
			{
				Platform = "Android";
			}
			else if (val == DevicePlatform.WinUI)
			{
				Platform = "Windows";
			}
			else
			{
				Platform = ((object)val/*cast due to constrained. prefix*/).ToString();
			}
			PlatformVersion = DeviceInfo.VersionString.ToString();
			DeviceIdiom val2 = DeviceInfo.Idiom;
			if (val2 == DeviceIdiom.Desktop)
			{
				Idiom = "桌面";
			}
			else if (val2 == DeviceIdiom.Tablet)
			{
				Idiom = "平板";
			}
			else if (val2 == DeviceIdiom.Phone)
			{
				Idiom = "手机";
			}
			else
			{
				Idiom = ((object)val2/*cast due to constrained. prefix*/).ToString();
			}
			Model = DeviceInfo.Model.ToString();
			AppVersion = "";
		}

		public override Dictionary<string, object> ToForm()
		{
			string machineCode = MachineCodeTool.GetMachineCode();
			return new Dictionary<string, object>
			{
				{
					"app_type",
					AppType.ToString()
				},
				{
					"type",
					RegType.ToString()
				},
				{ "machine_code", machineCode },
				{ "title", Title },
				{ "message", Message },
				{ "platform", Platform },
				{ "platform_version", PlatformVersion },
				{ "idiom", Idiom },
				{ "model", Model },
				{ "app_version", AppVersion }
			};
		}
	}

	public class GetFeedbackPageListForm : PageFormBase
	{
		private AppTypeEnum app_type;

		private string machine_code = string.Empty;

		public AppTypeEnum AppType
		{
			get
			{
				return app_type;
			}
			set
			{
				app_type = value;
			}
		}

		public string MachineCode
		{
			get
			{
				return machine_code;
			}
			set
			{
				machine_code = value;
			}
		}

		public override Dictionary<string, object> ToForm()
		{
			return new Dictionary<string, object>
			{
				{
					"app_type",
					AppType.ToString()
				},
				{
					"machine_code",
					MachineCode.ToString()
				}
			};
		}
	}

	public class FeedbackListItem : BaseViewModelV2, I_ServiceData
	{
		private string uuid = string.Empty;

		private string title = string.Empty;

		private FeedbackStatusEnum feedback_status;

		private DateTime createdAt = DateTime.Now;

		[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
		private RelayCommand? routerToInfoPageCommand;

		public string Uuid => uuid;

		public string Title => title;

		public FeedbackStatusEnum FeedbackStatus => feedback_status;

		public DateTime CreatedAt => createdAt;

		public string FormatFeedbackStatus => feedback_status switch
		{
			FeedbackStatusEnum.未反馈 => "等待回复", 
			FeedbackStatusEnum.已反馈 => "已回复", 
			_ => "", 
		};

		[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
		[ExcludeFromCodeCoverage]
		public IRelayCommand RouterToInfoPageCommand
		{
			get
			{
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				//IL_001c: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Expected Obj, but got Unknown
				//IL_0023: Expected Obj, but got Unknown
				RelayCommand obj = routerToInfoPageCommand;
				if (obj == null)
				{
					RelayCommand val = new RelayCommand((Action)RouterToInfoPage);
					RelayCommand val2 = val;
					routerToInfoPageCommand = val;
					obj = val2;
				}
				return (IRelayCommand)(object)obj;
			}
		}

		public async void RouterToInfoPage()
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object> { { "uuid", Uuid } };
			await HeCaiNav.GoAsync("InfoRegFeedbackInfoPage", dictionary);
		}

		public void Copy(Dictionary<string, object> data)
		{
			if (data != null)
			{
				uuid = data.GetValueOrDefault("uuid", "").ToString();
				title = data.GetValueOrDefault("title", "").ToString();
				if (data.ContainsKey("feedback_status") && int.TryParse(data["feedback_status"].ToString(), out var result))
				{
					feedback_status = (FeedbackStatusEnum)result;
				}
				if (data.ContainsKey("createdAt") && DateTime.TryParse(data["createdAt"].ToString(), out var result2))
				{
					createdAt = result2;
				}
			}
		}
	}

	public class GetFeedbackInfoForm : FormBase
	{
		private string uuid = string.Empty;

		public string Uuid
		{
			get
			{
				return uuid;
			}
			set
			{
				uuid = value;
			}
		}

		public override Dictionary<string, object> ToForm()
		{
			return new Dictionary<string, object> { { "uuid", Uuid } };
		}
	}

	public class FeedbackInfoItem : BaseViewModelV2, I_ServiceData
	{
		private string uuid = string.Empty;

		private string title = string.Empty;

		private string img = string.Empty;

		private string message = string.Empty;

		private FeedbackStatusEnum feedback_status;

		private string feedback_message = string.Empty;

		private string feedback_img = string.Empty;

		public string Uuid => uuid;

		public string Title
		{
			get
			{
				return title;
			}
			private set
			{
				SetProperty<string>(ref title, value, "Title");
			}
		}

		public FeedbackStatusEnum FeedbackStatus
		{
			get
			{
				return feedback_status;
			}
			private set
			{
				SetProperty<FeedbackStatusEnum>(ref feedback_status, value, "FeedbackStatus");
				OnPropertyChanged("FormatFeedbackStatus");
			}
		}

		public string FormatFeedbackStatus => feedback_status switch
		{
			FeedbackStatusEnum.未反馈 => "等待回复", 
			FeedbackStatusEnum.已反馈 => "已回复", 
			_ => "", 
		};

		public string FeedbackMessage
		{
			get
			{
				return feedback_message;
			}
			private set
			{
				SetProperty<string>(ref feedback_message, value, "FeedbackMessage");
			}
		}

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

		public string Message
		{
			get
			{
				return message;
			}
			private set
			{
				SetProperty<string>(ref message, value, "Message");
			}
		}

		public string FeedbackImg
		{
			get
			{
				return HttpTool.FormatHttpUrl(feedback_img);
			}
			private set
			{
				SetProperty<string>(ref feedback_img, value, "FeedbackImg");
			}
		}

		public void Copy(Dictionary<string, object> data)
		{
			if (data != null)
			{
				uuid = data.GetValueOrDefault("uuid", "").ToString();
				title = data.GetValueOrDefault("title", "").ToString();
				img = data.GetValueOrDefault("img", "").ToString();
				message = data.GetValueOrDefault("message", "").ToString();
				if (data.ContainsKey("feedback_status") && int.TryParse(data["feedback_status"].ToString(), out var result))
				{
					feedback_status = (FeedbackStatusEnum)result;
				}
				feedback_message = data.GetValueOrDefault("feedback_message", "").ToString();
				feedback_img = data.GetValueOrDefault("feedback_img", "").ToString();
			}
		}

		public void CopyOther(FeedbackInfoItem other)
		{
			uuid = other.uuid;
			Title = other.Title;
			Message = other.Message;
			Img = other.img;
			FeedbackStatus = other.FeedbackStatus;
			FeedbackImg = other.feedback_img;
			FeedbackMessage = other.FeedbackMessage;
		}

		public override Dictionary<string, object> ToDic()
		{
			return new Dictionary<string, object>
			{
				{ "uuid", Uuid },
				{ "title", title },
				{ "message", message },
				{ "img", img },
				{
					"feedback_status",
					(int)FeedbackStatus
				},
				{ "feedback_message", FeedbackMessage },
				{ "feedback_img", feedback_img }
			};
		}
	}

	private readonly string router = "/api/hecai/app-info-reg-record";

	public async Task<BodyBase> Record(FormData form)
	{
		string url = DefaultData.ApiServiceUrl + router + "/record";
		return await _Post(url, form, form.Img);
	}

	public async Task<Body<PageResult<FeedbackListItem>>> GetYourRecordListPageResult(GetFeedbackPageListForm form)
	{
		string url = DefaultData.ApiServiceUrl + router + "/get-your-record-list-page";
		return await _PostPage<FeedbackListItem>(url, form);
	}

	public async Task<Body<FeedbackInfoItem>> GetYourRecordInfoResult(GetFeedbackInfoForm form)
	{
		string url = DefaultData.ApiServiceUrl + router + "/get-your-record";
		return await _Post<FeedbackInfoItem>(url, form);
	}
}
