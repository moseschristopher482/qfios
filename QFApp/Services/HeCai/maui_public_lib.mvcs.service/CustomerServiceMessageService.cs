using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using TouchSocket.Core;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums;

namespace QFApp.Services.HeCai.mvcs.service;

public class CustomerServiceMessageService : SingleServiceInstance<CustomerServiceMessageService>
{
	public class CustomerServicePageListMessageForm : BindUserPageFormBase
	{
		public string _specilistUsername = string.Empty;

		public string SpecilistUsername
		{
			get
			{
				return _specilistUsername;
			}
			set
			{
				SetProperty<string>(ref _specilistUsername, value, "SpecilistUsername");
			}
		}

		public override Dictionary<string, object> ToForm()
		{
			Dictionary<string, object> dictionary = base.ToForm();
			CollectionsExtension.AddOrUpdate<string, object>(dictionary, "specilist_username", (object)SpecilistUsername);
			return dictionary;
		}
	}

	public class CustomerServiceAskForm : BindUserPageFormBase
	{
		public string _specilistUsername = string.Empty;

		public string _messageContent = string.Empty;

		public string MessageContent
		{
			get
			{
				return _messageContent;
			}
			set
			{
				SetProperty<string>(ref _messageContent, value, "MessageContent");
			}
		}

		public string SpecilistUsername
		{
			get
			{
				return _specilistUsername;
			}
			set
			{
				SetProperty<string>(ref _specilistUsername, value, "SpecilistUsername");
			}
		}

		public override Dictionary<string, object> ToForm()
		{
			Dictionary<string, object> dictionary = base.ToForm();
			CollectionsExtension.AddOrUpdate<string, object>(dictionary, "specilist_username", (object)SpecilistUsername);
			CollectionsExtension.AddOrUpdate<string, object>(dictionary, "message_content", (object)MessageContent);
			return dictionary;
		}
	}

	public class CustomerServiceMessageItem : BaseViewModelV2, I_ServiceData
	{
		private uint bindUserId;

		private string messageContent = string.Empty;

		private CustomerServiceMessageTypeEnum messageType = CustomerServiceMessageTypeEnum.文本;

		private CustomerServiceMessageDirectionEnum messageDirection = CustomerServiceMessageDirectionEnum.用户_客服;

		private CustomerSerciceMessageStatusEnum status = CustomerSerciceMessageStatusEnum.未读;

		private DateTime time = DateTime.Now;

		public uint BindUserId
		{
			get
			{
				return bindUserId;
			}
			set
			{
				bindUserId = value;
			}
		}

		public string MessageContent
		{
			get
			{
				return messageContent;
			}
			set
			{
				messageContent = value;
			}
		}

		public CustomerServiceMessageTypeEnum MessageType
		{
			get
			{
				return messageType;
			}
			set
			{
				messageType = value;
			}
		}

		public CustomerServiceMessageDirectionEnum MessageDirection
		{
			get
			{
				return messageDirection;
			}
			set
			{
				messageDirection = value;
			}
		}

		public DateTime Time
		{
			get
			{
				return time;
			}
			set
			{
				time = value;
			}
		}

		public CustomerSerciceMessageStatusEnum Status
		{
			get
			{
				return status;
			}
			set
			{
				status = value;
			}
		}

		public bool IsMeSend => MessageDirection == CustomerServiceMessageDirectionEnum.用户_客服;

		public void CopyFromOther(CustomerServiceMessageItem other)
		{
			MessageContent = other.MessageContent;
			MessageType = other.MessageType;
			MessageDirection = other.MessageDirection;
			Time = other.Time;
			BindUserId = other.BindUserId;
		}

		public void Copy(Dictionary<string, object> data)
		{
			if (data != null)
			{
				if (data.ContainsKey("bind_user_id"))
				{
					uint.TryParse(data["bind_user_id"].ToString(), out bindUserId);
				}
				if (data.ContainsKey("message_content"))
				{
					messageContent = data["message_content"].ToString();
				}
				if (data.ContainsKey("message_type") && uint.TryParse(data["message_type"].ToString(), out var result))
				{
					messageType = (CustomerServiceMessageTypeEnum)result;
				}
				if (data.ContainsKey("message_direction") && uint.TryParse(data["message_direction"].ToString(), out var result2))
				{
					messageDirection = (CustomerServiceMessageDirectionEnum)result2;
				}
				if (data.ContainsKey("time"))
				{
					DateTime.TryParse(data["time"].ToString(), out time);
				}
				if (data.ContainsKey("status") && uint.TryParse(data["status"].ToString(), out var result3))
				{
					status = (CustomerSerciceMessageStatusEnum)result3;
				}
			}
		}
	}

	private readonly string router = "/api/hecai/customer-service/message";

	public async Task<Body<PageResult<CustomerServiceMessageItem>>> GetAskAndAnswerPageList(CustomerServicePageListMessageForm form)
	{
		string url = DefaultData.ApiServiceUrl + router + "/get-page-list";
		return await _PostPage<CustomerServiceMessageItem>(url, form);
	}

	public async Task<BodyBase> SendAskMessage(CustomerServiceAskForm form)
	{
		string url = DefaultData.ApiServiceUrl + router + "/ask";
		return await _Post(url, form);
	}
}
