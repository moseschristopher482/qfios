using System.Collections.Generic;

namespace QFApp.Services.HeCai.mvcs.model;

public class LotterBall : SelectBallBasse
{
	public void CopyFromObj(Dictionary<string, object> data)
	{
		if (data.ContainsKey("num"))
		{
			uint.TryParse(data["num"].ToString(), out num);
		}
		if (data.ContainsKey("rgb") && ushort.TryParse(data["rgb"].ToString(), out var result))
		{
			Rgb = (CategoryEnum)result;
		}
		if (data.ContainsKey("zodiac") && ushort.TryParse(data["zodiac"].ToString(), out var result2))
		{
			Zodiac = (CategoryEnum)result2;
		}
		if (data.ContainsKey("five_element") && ushort.TryParse(data["five_element"].ToString(), out var result3))
		{
			FiveElement = (CategoryEnum)result3;
		}
		if (data.ContainsKey("big_or_samll") && ushort.TryParse(data["big_or_samll"].ToString(), out var result4))
		{
			BigOrSamll = (CategoryEnum)result4;
		}
		if (data.ContainsKey("single_or_double") && ushort.TryParse(data["single_or_double"].ToString(), out var result5))
		{
			SingleOrDouble = (CategoryEnum)result5;
		}
		if (data.ContainsKey("merge_big_or_samll") && ushort.TryParse(data["merge_big_or_samll"].ToString(), out var result6))
		{
			MergeBigOrSamll = (CategoryEnum)result6;
		}
		if (data.ContainsKey("merge_single_or_double") && ushort.TryParse(data["merge_single_or_double"].ToString(), out var result7))
		{
			MergeSingleOrDouble = (CategoryEnum)result7;
		}
		if (data.ContainsKey("tail_big_or_samll") && ushort.TryParse(data["tail_big_or_samll"].ToString(), out var result8))
		{
			TailBigOrSamll = (CategoryEnum)result8;
		}
	}
}
