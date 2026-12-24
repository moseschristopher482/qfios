using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.service;

public class GalleryResultService : SingleServiceInstance<GalleryResultService>
{
	public class GetInfoForm : BindUserLotteryTypeFormBase
	{
		private uint pictureType;

		private string year = DateTime.Now.Year.ToString();

		private uint period;

		public uint PictureType
		{
			get
			{
				return pictureType;
			}
			set
			{
				pictureType = value;
			}
		}

		public string Year
		{
			get
			{
				return year;
			}
			set
			{
				year = value;
			}
		}

		public uint Period
		{
			get
			{
				return period;
			}
			set
			{
				SetProperty<uint>(ref period, value, "Period");
			}
		}

		public override Dictionary<string, object> ToForm()
		{
			Dictionary<string, object> dictionary = base.ToForm();
			if (pictureType != 0)
			{
				dictionary["picture_type"] = pictureType;
			}
			if (!string.IsNullOrEmpty(year))
			{
				dictionary["year"] = year;
			}
			if (period != 0)
			{
				dictionary["period"] = period;
			}
			dictionary["bind_user_id"] = BindUserId;
			return dictionary;
		}
	}

	public class GalleryResultItem : _PostBaseModel
	{
		private uint _lastPeriod;

		private string big_picture_url = string.Empty;

		private string picture_url = string.Empty;

		private DateTime createdAt;

		private DateTime updatedAt;

		private bool collected;

		private uint totalCommentNum;

		private uint totalLikeNum;

		private bool todayIsLiked;

		public uint LastPeriod
		{
			get
			{
				return _lastPeriod;
			}
			set
			{
				_lastPeriod = value;
			}
		}

		public string BigPictureUrl
		{
			get
			{
				return HttpTool.FormatHttpUrl(big_picture_url);
			}
			set
			{
				SetProperty<string>(ref big_picture_url, value, "BigPictureUrl");
			}
		}

		public string PictureUrl
		{
			get
			{
				if (string.IsNullOrEmpty(picture_url))
				{
					return BigPictureUrl;
				}
				return HttpTool.FormatHttpUrl(picture_url);
			}
			set
			{
				SetProperty<string>(ref picture_url, value, "PictureUrl");
			}
		}

		public DateTime CreatedAt
		{
			get
			{
				return createdAt;
			}
			set
			{
				SetProperty<DateTime>(ref createdAt, value, "CreatedAt");
			}
		}

		public DateTime UpdatedAt
		{
			get
			{
				return updatedAt;
			}
			set
			{
				SetProperty<DateTime>(ref updatedAt, value, "UpdatedAt");
			}
		}

		public bool Collected
		{
			get
			{
				return collected;
			}
			set
			{
				SetProperty<bool>(ref collected, value, "Collected");
			}
		}

		public void CopyOther(GalleryResultItem other)
		{
			CopyOther((_PostBaseModel)other);
			LastPeriod = other.LastPeriod;
			BigPictureUrl = other.BigPictureUrl;
			PictureUrl = other.PictureUrl;
			CreatedAt = other.CreatedAt;
			UpdatedAt = other.UpdatedAt;
			Collected = other.Collected;
		}

		public override void Copy(Dictionary<string, object> data)
		{
			base.Copy(data);
			if (data == null)
			{
				return;
			}
			try
			{
				if (data.ContainsKey("last_period"))
				{
					uint.TryParse(data["last_period"].ToString(), out _lastPeriod);
				}
				if (data.ContainsKey("picture_url"))
				{
					picture_url = data["picture_url"].ToString();
				}
				if (data.ContainsKey("big_picture_url"))
				{
					big_picture_url = data["big_picture_url"].ToString();
				}
				if (data.ContainsKey("createdAt"))
				{
					DateTime.TryParse(data["createdAt"].ToString(), out createdAt);
				}
				if (data.ContainsKey("updatedAt"))
				{
					DateTime.TryParse(data["updatedAt"].ToString(), out updatedAt);
				}
				if (data.ContainsKey("collected"))
				{
					bool.TryParse(data["collected"].ToString(), out collected);
				}
				if (data.ContainsKey("total_comment_num"))
				{
					uint.TryParse(data["total_comment_num"].ToString(), out totalCommentNum);
				}
			}
			catch (Exception)
			{
			}
		}
	}

	private readonly string router = "/api/hecai/gallery/result";

	public async Task<Body<GalleryResultItem>> GetInfo(GetInfoForm form)
	{
		string url = DefaultData.ApiServiceUrl + router + "/get-info-for-app";
		return await _Post<GalleryResultItem>(url, form);
	}
}
