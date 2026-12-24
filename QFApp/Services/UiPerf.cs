using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Controls;

namespace QFApp.Services;

/// <summary>
/// 界面性能/异常兜底（iOS/桌面共用）：
///   · <see cref="Begin"/> / <see cref="End"/>：量「OnAppearing → 可交互」，超过 200ms 写 XY\界面卡顿.log（一行：时间/页面/毫秒），界面不显示；
///   · <see cref="Guard"/> / <see cref="DispatchSafe"/>：所有 Dispatcher 回主线程操作包 try/catch，异常写 XY\崩溃日志.txt；
///   · <see cref="LoadAsync"/>：构造只搭骨架、OnAppearing 里 Task.Run 读盘、回主线程只赋值。
/// </summary>
public static class UiPerf
{
		/// <summary>所有模态页统一全屏（iOS 默认 pageSheet 会从底部半屏弹出）。</summary>
		public static Microsoft.Maui.Controls.Page Modal(Microsoft.Maui.Controls.Page page)
		{
			try
			{
				if (page == null) return page;
				Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.Page.SetModalPresentationStyle(
					page.On<Microsoft.Maui.Controls.PlatformConfiguration.iOS>(),
					Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.UIModalPresentationStyle.FullScreen);
			}
			catch { }
			return page;
		}
	public const long SlowMs = 200;

	private static readonly object Gate = new object();

	public static string SlowLogPath
	{
		get
		{
			try { return XyDirs.Cfg("界面卡顿.log"); }
			catch { return Path.Combine(AppContext.BaseDirectory, "界面卡顿.log"); }
		}
	}

	public static string CrashLogPath
	{
		get
		{
			try { return XyDirs.Cfg("崩溃日志.txt"); }
			catch { return Path.Combine(AppContext.BaseDirectory, "崩溃日志.txt"); }
		}
	}

	/// <summary>开始计时（OnAppearing 第一行调用）。</summary>
	public static long Begin()
	{
		return Stopwatch.GetTimestamp();
	}

	/// <summary>结束计时：超过 200ms 记一行到 界面卡顿.log（界面不显示）。</summary>
	public static long End(string page, long startTimestamp)
	{
		long ms = 0;
		try
		{
			ms = (long)Stopwatch.GetElapsedTime(startTimestamp).TotalMilliseconds;
			if (ms > SlowMs)
			{
				lock (Gate)
				{
					string line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\t" + page + "\t" + ms + "ms\r\n";
					try { File.AppendAllText(SlowLogPath, line); } catch { }
				}
			}
		}
		catch
		{
		}
		return ms;
	}

	/// <summary>异常兜底：写 XY\崩溃日志.txt，不弹框、不抛。</summary>
	public static void Crash(string where, Exception ex)
	{
		try
		{
			lock (Gate)
			{
				string line = "==================== " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ====================\r\n"
					+ "位置：" + where + "\r\n" + ex + "\r\n\r\n";
				File.AppendAllText(CrashLogPath, line);
			}
		}
		catch
		{
		}
	}

	/// <summary>包一段同步操作：异常只记日志。</summary>
	public static void Guard(string where, Action action)
	{
		if (action == null) return;
		try { action(); }
		catch (Exception ex) { Crash(where, ex); }
	}

	/// <summary>Dispatcher 回主线程：调用与回调内异常都兜住。</summary>
	public static void DispatchSafe(this IDispatcher dispatcher, string where, Action action)
	{
		if (action == null) return;
		try
		{
			if (dispatcher == null) { Guard(where, action); return; }
			dispatcher.Dispatch(delegate
			{
				try { action(); }
				catch (Exception ex) { Crash(where, ex); }
			});
		}
		catch (Exception ex)
		{
			Crash(where + "（Dispatch 调用）", ex);
		}
	}

	/// <summary>
	/// 构造只搭骨架、读盘放后台：work 在 Task.Run 里跑，结果回主线程 apply。
	/// 返回 Task，页面可以 `_ = UiPerf.LoadAsync(this, "页面名", work, apply);`
	/// </summary>
	public static Task LoadAsync(Page page, string name, Action work, Action apply)
	{
		long t0 = Begin();
		return Task.Run(delegate
		{
			try { work(); }
			catch (Exception ex) { Crash(name + "（后台读盘）", ex); }
		}).ContinueWith(delegate
		{
			try
			{
				IDispatcher d = page == null ? null : page.Dispatcher;
				d.DispatchSafe(name + "（回主线程）", delegate
				{
					try { if (apply != null) apply(); }
					finally { End(name, t0); }
				});
			}
			catch (Exception ex) { Crash(name + "（收尾）", ex); }
		}, TaskScheduler.Default);
	}

	/// <summary>文本超过 2000 行只给前 500 行（返回是否截断）。</summary>
	public static string Truncate(string text, int maxLines, int showLines, out bool truncated)
	{
		truncated = false;
		if (string.IsNullOrEmpty(text)) return "";
		string t = text.Replace("\r\n", "\n").Replace('\r', '\n');
		string[] lines = t.Split('\n');
		if (lines.Length <= maxLines || maxLines <= 0) return text;
		truncated = true;
		int n = Math.Min(showLines, lines.Length);
		string head = string.Join("\r\n", lines, 0, n);
		return head + "\r\n\r\n…（已截断显示前 " + n + " 行，共 " + lines.Length + " 行）";
	}
}
