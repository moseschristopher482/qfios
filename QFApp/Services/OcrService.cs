using System;
using System.Collections.Generic;
using System.Threading.Tasks;

// iOS 专有框架只在 iOS 目标下引用：Windows 本地编译校验（-p:LocalCheck=true）是 net10.0，
// 没有 Foundation/UIKit，不加这层 #if 会直接报 CS0246。
#if IOS
using Foundation;
using UIKit;
using Vision;
#endif

namespace QFApp.Services;

/// <summary>
/// 图片文字识别（iOS 自带 Vision 框架，支持简体中文）。
/// 用于把截图里的开奖号码/公式转成文字喂给 AI。
/// </summary>
public static class OcrService
{
	/// <summary>识别图片里的文字，按行从上到下拼接。</summary>
	public static async Task<string> RecognizeAsync(string filePath)
	{
#if IOS
		try
		{
			List<string> lines = new();
			using NSUrl url = NSUrl.FromFilename(filePath);
			using VNImageRequestHandler handler = new(url, new NSDictionary());
			using VNRecognizeTextRequest req = new((request, error) => { });
			req.RecognitionLevel = VNRequestTextRecognitionLevel.Accurate;
			req.UsesLanguageCorrection = true;
			req.RecognitionLanguages = new[] { "zh-Hans", "zh-Hant", "en-US" };

			handler.Perform(new VNRequest[] { req }, out NSError err);
			if (err != null) return "";

			VNRecognizedTextObservation[] obs = req.GetResults<VNRecognizedTextObservation>();
			if (obs == null) return "";

			// 按纵向位置排序，保证阅读顺序
			Array.Sort(obs, (a, b) =>
			{
				double ya = a.BoundingBox.Y + a.BoundingBox.Height / 2.0;
				double yb = b.BoundingBox.Y + b.BoundingBox.Height / 2.0;
				return yb.CompareTo(ya);   // 屏幕坐标 y 向下增大
			});

			foreach (VNRecognizedTextObservation o in obs)
			{
				VNRecognizedText[] top = o.TopCandidates(1);
				if (top != null && top.Length > 0 && !string.IsNullOrWhiteSpace(top[0].String))
					lines.Add(top[0].String);
			}
			return string.Join("\n", lines);
		}
		catch
		{
			return "";
		}
#else
		await Task.CompletedTask;
		return "";
#endif
	}
}
