using System;

namespace QFApp.Services
{
	/// <summary>
	/// 计算过程中的前后台切换记录：只做「记时间 + 回前台给提示」，绝不取消计算。
	/// iOS 上由 App 的 Window.Deactivated / Activated 调用；桌面版不调用（不影响）。
	/// </summary>
	public static class ComputeBg
	{
		private static DateTime _bgAt = DateTime.MinValue;
		private static bool _suspended;

		/// <summary>进入后台：记时间。</summary>
		public static void NoteBackground()
		{
			_bgAt = DateTime.UtcNow;
		}

		/// <summary>回到前台：在后台超过 5 秒就标记「可能被系统挂起过」。</summary>
		public static void NoteForeground()
		{
			if (_bgAt == DateTime.MinValue) return;
			double secs = (DateTime.UtcNow - _bgAt).TotalSeconds;
			_bgAt = DateTime.MinValue;
			if (secs >= 5) _suspended = true;
		}

		/// <summary>取走「是否被挂起过」标记（取一次就清掉），返回后台秒数。</summary>
		public static bool ConsumeSuspended(out double seconds)
		{
			seconds = 0;
			if (!_suspended) return false;
			_suspended = false;
			return true;
		}
	}
}
