namespace QFApp.Services.HeCai.mvcs.model.interfaces;

public interface I_PostDataModel
{
	string Uuid { get; }

	uint TotalLikeNum { get; set; }

	uint TotalCommentNum { get; set; }

	bool TodayIsLiked { get; set; }

	uint TotalReadNum { get; set; }

	PostLotteryInfo LotteryInfo { get; }
}
