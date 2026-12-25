using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.mvcs.model.tm_tool;

namespace QFApp.Services;

/// <summary>
/// 把 AI数据大师 的当前彩种 / 最新开奖 / 当前统计结果整理成一段上下文，
/// 通过 iOS 分享面板发给 DSH Go（DSH Go 的分享扩展会把它放进新对话的输入框）。
/// 只调用系统分享，不嵌入 DSH 代码，不涉及 AGPL 混编。
/// </summary>
public static class DshGoShare
{
	/// <summary>本机是否装了 DSH Go（dshgo:// 能被打开）。</summary>
	public static bool IsInstalled()
	{
#if IOS
		try { return UIKit.UIApplication.SharedApplication.CanOpenUrl(new Foundation.NSUrl("dshgo://")); }
		catch { return false; }
#else
		return true;
#endif
	}

	/// <summary>最近一次统计器结果（号码统计 + 预测期号/彩种/类型）。</summary>
	public static string CurrentStatsText()
	{
		try
		{
			ObservableCollection<StatisticationItemModel> items = MyGlobalData.Instance.TmpResultModelList;
			if (items == null || items.Count == 0) return "";
			StringBuilder sb = new StringBuilder();
			foreach (StatisticationItemModel it in items)
			{
				if (it == null || string.IsNullOrWhiteSpace(it.Result)) continue;
				if (sb.Length > 0) sb.AppendLine();
				sb.AppendLine((it.Result ?? "").Trim());
			}
			string s = sb.ToString().Trim();
			if (s.Length > 6000) s = s.Substring(0, 6000) + "\n…（内容较长，已截断）";
			return s;
		}
		catch { return ""; }
	}

	/// <summary>当前彩种 + 最新开奖一行。</summary>
	public static string LatestDrawLine()
	{
		try
		{
			List<Draw> rows = DrawStore.Rows;
			if (rows == null || rows.Count == 0) return "";
			Draw d = rows[rows.Count - 1];
			int count = d.BallCount > 0 ? d.BallCount : 7;
			if (d.Balls == null || d.Balls.Length == 0) return "";
			if (count > d.Balls.Length) count = d.Balls.Length;
			StringBuilder sb = new StringBuilder();
			sb.Append(d.Date).Append(" 第").Append(DrawText.YearPeriod(d)).Append(" ");
			int reg = count >= 7 ? count - 1 : count;
			for (int i = 0; i < reg; i++) sb.Append(d.Balls[i].ToString("00")).Append(' ');
			if (count >= 7)
			{
				int sp = d.Balls[count - 1];
				sb.Append("+ ").Append(sp.ToString("00")).Append("（特码 ").Append(sp.ToString("00")).Append("）");
			}
			return sb.ToString().Trim();
		}
		catch { return ""; }
	}

	/// <summary>拼出发给 DSH Go 的上下文。
	/// statsText 传 null 用当前统计器结果；传空串表示不带统计；传具体文本用那段（统计结果页用）。</summary>
	public static string BuildPrompt(string note, string statsText = null)
	{
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("以下上下文来自「AI数据大师」App（当前彩种 / 最新开奖 / 统计结果），请基于这些数据帮我分析：");
		sb.AppendLine();
		try { sb.AppendLine("【当前彩种】" + DrawRepo.Cur.Name); } catch { }
		string draw = LatestDrawLine();
		if (draw.Length > 0) sb.AppendLine("【最新开奖】" + draw);
		string stats = statsText == null ? CurrentStatsText() : (statsText ?? "").Trim();
		if (stats.Length > 0)
		{
			sb.AppendLine();
			sb.AppendLine("【当前统计结果】");
			sb.AppendLine(stats);
		}
		sb.AppendLine();
		sb.AppendLine("【我的需求】");
		string n = (note ?? "").Trim();
		if (n.Length == 0) n = "请结合当前彩种、最新开奖和统计结果，帮我分析下一期走势，并给出选号参考。";
		sb.AppendLine(n);
		return sb.ToString().Trim();
	}

	/// <summary>打开系统分享面板（选 DSH Go）；DSH Go 收到后会把文本放进新对话输入框，不会自动发送。</summary>
	public static async Task ShareAsync(Page page, string prompt)
	{
		try
		{
			if (!IsInstalled())
			{
				bool go = true;
				try
				{
					go = await page.DisplayAlert("未检测到 DSH Go",
						"请先安装 DSH Go（社区移动客户端，分 Android/iOS/鸿蒙；iPhone 上想脱离电脑本机运行需要装带本机引擎的 iOS 构建，普通版可连接电脑远程使用）。\n装好后这里会把当前彩种/最新开奖/统计结果直接送到 DSH Go 的新对话输入框。\n\n现在仍要打开分享面板吗？",
						"仍分享", "取消");
				}
				catch { }
				if (!go) return;
			}
			await Microsoft.Maui.ApplicationModel.DataTransfer.Share.Default.RequestAsync(
				new Microsoft.Maui.ApplicationModel.DataTransfer.ShareTextRequest
				{
					Title = "发给 DSH Go",
					Subject = "AI数据大师",
					Text = prompt
				});
		}
		catch (Exception ex)
		{
			try { await page.DisplayAlert("发送失败", ex.Message, "好"); } catch { }
		}
	}
}