using System;

namespace QFApp.Services
{
	/// <summary>
	/// 自动运算闸门：页面里的计算/抓取入口只在用户点按钮后放行（ArmUser）。
	/// 任何 OnAppearing / 延时任务里的调用都会被 Blocked 计数并写 XY\自动运算拦截.txt，便于排查。
	/// </summary>
	public static class RunGuard
	{
		private static int _armed;          // 1 = 用户刚点了按钮
		private static int _computeCount;   // 实际执行次数
		private static int _blockedCount;   // 被拦截的自动调用次数

		public static int ComputeCount { get { return System.Threading.Volatile.Read(ref _computeCount); } }
		public static int BlockedCount { get { return System.Threading.Volatile.Read(ref _blockedCount); } }

		/// <summary>用户点击按钮时调用：下一次计算放行。</summary>
		public static void ArmUser()
		{
			System.Threading.Volatile.Write(ref _armed, 1);
		}

		/// <summary>进入计算/抓取前调用；返回 false = 不是用户触发的，调用方必须直接返回。</summary>
		public static bool TryEnter(string where)
		{
			if (System.Threading.Interlocked.Exchange(ref _armed, 0) == 1)
			{
				System.Threading.Interlocked.Increment(ref _computeCount);
				return true;
			}
			System.Threading.Interlocked.Increment(ref _blockedCount);
			LogBlock(where);
			return false;
		}

		private static void LogBlock(string where)
		{
			try
			{
				string dir = QFApp.Services.XyDirs.Root;
				System.IO.File.AppendAllText(System.IO.Path.Combine(dir, "自动运算拦截.txt"),
					DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  拦截非用户触发的计算：" + (where ?? "") + "\r\n",
					new System.Text.UTF8Encoding(false));
			}
			catch { }
		}
	}
}
