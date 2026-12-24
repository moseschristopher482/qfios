using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.mvcs.model.enums;

namespace QFApp.Services.HeCai.mvcs.service;

public class GalleryCategoryService : SingleServiceInstance<GalleryCategoryService>
{
	public class GalleryCategoryItem : BaseViewModelV2, I_ServiceData
	{
		private LotteryTypeEnum lottery_type;

		private uint type_id;

		private GalleryColorEnum color;

		private string name;

		private string keyword;

		private string thumb;

		private bool collected;

		public LotteryTypeEnum Lottery_type
		{
			get
			{
				return lottery_type;
			}
			set
			{
				lottery_type = value;
			}
		}

		public uint Type_id
		{
			get
			{
				return type_id;
			}
			set
			{
				type_id = value;
			}
		}

		public GalleryColorEnum Color
		{
			get
			{
				return color;
			}
			set
			{
				color = value;
			}
		}

		public string Name
		{
			get
			{
				return name;
			}
			set
			{
				name = value;
			}
		}

		public string Keyword
		{
			get
			{
				return keyword;
			}
			set
			{
				keyword = value;
			}
		}

		public string Thumb
		{
			get
			{
				return thumb;
			}
			set
			{
				thumb = value;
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

		public void Copy(Dictionary<string, object> data)
		{
			if (data != null)
			{
				if (data.ContainsKey("type_id"))
				{
					uint.TryParse(data["type_id"].ToString(), out type_id);
				}
				if (data.ContainsKey("lottery_type"))
				{
					lottery_type = (LotteryTypeEnum)Enum.Parse(typeof(LotteryTypeEnum), data["lottery_type"].ToString());
				}
				if (data.ContainsKey("color"))
				{
					color = (GalleryColorEnum)Enum.Parse(typeof(GalleryColorEnum), data["color"].ToString());
				}
				if (data.ContainsKey("name"))
				{
					name = data["name"].ToString();
				}
				if (data.ContainsKey("keyword"))
				{
					keyword = data["keyword"].ToString();
				}
				if (data.ContainsKey("thumb"))
				{
					thumb = data["thumb"].ToString();
				}
				if (data.ContainsKey("collected"))
				{
					bool.TryParse(data["collected"].ToString(), out collected);
				}
			}
		}
	}

	private readonly string router = "/api/hecai/gallery/category";

	public async Task<Body<PageResult<GalleryCategoryItem>>> GetPageList(BindUserLotteryTypePageFormBase form)
	{
		string url = DefaultData.ApiServiceUrl + router + "/get-page-list";
		return await _PostPage<GalleryCategoryItem>(url, form);
	}
}
