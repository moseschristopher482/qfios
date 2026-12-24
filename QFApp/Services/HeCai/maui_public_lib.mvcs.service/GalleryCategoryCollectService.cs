using System.Collections.Generic;
using System.Threading.Tasks;
using QFApp.Services.HeCai.mvcs.model;

namespace QFApp.Services.HeCai.mvcs.service;

public class GalleryCategoryCollectService : SingleServiceInstance<GalleryCategoryCollectService>
{
	public class CategoryCollectForm : BindUserLotteryTypeFormBase
	{
		public uint TypeId { get; set; }

		public override Dictionary<string, object> ToForm()
		{
			Dictionary<string, object> dictionary = base.ToForm();
			dictionary["type_id"] = TypeId;
			return dictionary;
		}
	}

	private readonly string router = "/api/hecai/gallery/category-collect";

	public async Task<Body<PageResult<GalleryCategoryService.GalleryCategoryItem>>> GetPageList(BindUserLotteryTypePageFormBase form)
	{
		string url = DefaultData.ApiServiceUrl + router + "/get-page-list";
		return await _PostPage<GalleryCategoryService.GalleryCategoryItem>(url, form);
	}

	public async Task<BodyBase> Collect(CategoryCollectForm form)
	{
		string url = DefaultData.ApiServiceUrl + router + "/collect";
		return await _Post(url, form);
	}

	public async Task<BodyBase> CancelCollect(CategoryCollectForm form)
	{
		string url = DefaultData.ApiServiceUrl + router + "/cancel-collect";
		return await _Post(url, form);
	}
}
