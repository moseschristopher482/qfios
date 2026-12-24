using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using QFApp.Services.HeCai.mvcs.model;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.service;

public class LotterResultService : SingleServiceInstance<LotterResultService>
{
	public class GetLotterySinglePageListForm : PageFormBase
	{
		public LotteryTypeEnum lotteryType;

		public string year = string.Empty;

		public string startYear = string.Empty;

		public string endYear = string.Empty;

		public bool hide_ball_categorys;

		public override Dictionary<string, object> ToForm()
		{
			Dictionary<string, object> dictionary = base.ToForm();
			dictionary["lottery_type"] = (uint)lotteryType;
			dictionary["start_year"] = startYear;
			dictionary["end_year"] = endYear;
			dictionary["year"] = year;
			dictionary["hide_ball_categorys"] = hide_ball_categorys;
			return dictionary;
		}
	}

	public class GetLotteryLastSingleForm : LotteryTypeFormBase
	{
		public string year = DateTime.Now.ToString("yyyy");

		public override Dictionary<string, object> ToForm()
		{
			Dictionary<string, object> dictionary = base.ToForm();
			dictionary["year"] = year;
			return dictionary;
		}
	}

	private readonly string router = "/api/hecai/lottery-result/";

	public async Task<Body<LotteryItemModel>> GetLastPeriodSingle(GetLotteryLastSingleForm form)
	{
		string url = $"{DefaultData.ApiServiceUrl}{ApiRouter.ApiGetLastPeriodSingle}";
		return await _Post<LotteryItemModel>(url, form);
	}

	public async Task<Body<ObservableCollection<LotteryItemModel>>> GetFirstPeriod(LotteryTypeEnum lotteryType)
	{
		string url = $"{DefaultData.ApiServiceUrl}{ApiRouter.ApiGetFirstPeriodRecord}";
		if (lotteryType != LotteryTypeEnum.NONE)
		{
			url = $"{DefaultData.ApiServiceUrl}{ApiRouter.ApiGetFirstPeriodRecord}?lottery_type={(byte)lotteryType}";
		}
		Body<ObservableCollection<LotteryItemModel>> result = new Body<ObservableCollection<LotteryItemModel>>
		{
			result = new ObservableCollection<LotteryItemModel>()
		};
		try
		{
			LiveHttpClient.Result result2 = await new LiveHttpClient(new LiveHttpClient.ServerConfigBean
			{
				ConnectTimeout = 30000.0
			}).Get(url);
			if (result2 != null)
			{
				if (result2.result is List<object> list)
				{
					result.code = result2.code;
					result.Message = result2.message;
					for (int i = 0; i < list.Count; i++)
					{
						LotteryItemModel lotteryItemModel = new LotteryItemModel();
						lotteryItemModel.Copy(list[i] as Dictionary<string, object>);
						result.result.Add(lotteryItemModel);
					}
				}
				else
				{
					result.code = -1;
					result.Message = "数据不完整";
				}
			}
		}
		catch (Exception)
		{
		}
		return result;
	}

	public async Task<Body<PageResult<LotteryItemModel>>> GetListForApp(LotteryTypeEnum lotteryType, string year)
	{
		string url = $"{DefaultData.ApiServiceUrl}{ApiRouter.ApiGetListForAppRecord}?lottery_type={(byte)lotteryType}&hide_ball_categorys=1&year={year}";
		return await _GetPage<LotteryItemModel>(url);
	}

	public async Task<Body<PageResult<LotteryItemModel>>> GetPageList(GetLotterySinglePageListForm form)
	{
		string url = DefaultData.ApiServiceUrl + router + "get-page-list";
		return await _PostPage<LotteryItemModel>(url, form);
	}
}
