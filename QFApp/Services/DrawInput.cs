using System;

namespace QFApp.Services;

/// <summary>一期开奖数据（供各计算页面传递）。</summary>
public class DrawInput
{
	public string Date;
	public int Period;
	public int[] Balls = new int[7];
	public int PrevTotal;
	public int Year;
	public int Month;
	public int Day;

	// 下一期（用于对照开奖结果，可为 null）
	public string NextDate;
	public int NextPeriod;
	public int[] NextBalls;
}
