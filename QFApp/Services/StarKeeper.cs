using System;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>
/// 三肖统计「到点自动补星」的后台看守：
/// 每个彩种有自己的开奖时间（新澳 21:36、CC天六 22:05 …），
/// 过了这个时间就每分钟拉一次开奖数据 —— 数据一到，历史页里的 ★ 就有了，
/// 不需要用户先打开页面或手动刷新。
/// </summary>
public static class StarKeeper
{
	private static bool _started;
	private static readonly object Gate = new object();

	public static void Start()
	{
		lock (Gate)
		{
			if (_started) return;
			_started = true;
		}
		_ = LoopAsync();
	}

	private static async Task LoopAsync()
	{
		while (true)
		{
			try
			{
				if (PastStarTime())
				{
					await DrawRepo.UpdateAsync();
					await DrawStore.LoadAsync(true);
				}
			}
			catch
			{
			}
			try
			{
				await Task.Delay(TimeSpan.FromSeconds(60));
			}
			catch
			{
				return;
			}
		}
	}

	private static bool PastStarTime()
	{
		try
		{
			int sh = 21, sm = 36;
			if (DrawRepo.Cur != null)
			{
				sh = DrawRepo.Cur.StarHour;
				sm = DrawRepo.Cur.StarMinute;
			}
			DateTime now = DateTime.Now;
			return now.Hour * 60 + now.Minute >= sh * 60 + sm;
		}
		catch
		{
			return false;
		}
	}
}
