using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace QFApp.Services;

/// <summary>一次功能调用的上下文（输入文本 + 开奖数据 + 各项参数）。</summary>
public sealed class XyFuncContext
{
	/// <summary>输入文本（公式行，或结果文本，看功能而定）。</summary>
	public string Input = "";

	/// <summary>本步骤的窗口设置表（原版 m_anXyXSetValue[55]：组数[2]、分析期数[12] 等）。</summary>
	public long[] Setting;

	/// <summary>步骤自带的文本参数（.fan 里的路径，可能指向 txt 公式文件）。</summary>
	public string TextParam = "";

	/// <summary>开奖数据，按期次升序。</summary>
	public List<XyVerify.Row> Rows = new List<XyVerify.Row>();

	/// <summary>基准期在 Rows 里的下标（通常是最后一期）。</summary>
	public int EndIndex;

	/// <summary>期数 N（验证/统计窗口）。</summary>
	public int Terms = 10;

	/// <summary>
	/// 公式类下标 0..24（-1 = 不提供）。
	/// 只有单窗口页面（窗口1「公式查询」等）把界面下拉/记忆值放这里；
	/// 方案运算（XyFanganOps.ComputeInner）**不读它**，属性类只认方案自己的设置
	/// （「设置公式属性」步骤 / 窗口设置块），见 XyFanStepExec.ClassOf。
	/// </summary>
	public int ClassIdx;

	/// <summary>计算方向：0..5 平码一~六，6 特别号。</summary>
	public int Dir = 6;

	/// <summary>参数A / 参数B（数字）。</summary>
	public int ParamA;
	public int ParamB;

	/// <summary>
	/// 明细内容开关（原版 窗口7 参数 [35]）：1 = 目录连算每期输出「开始进行[期次]…」+ 每方案明细；
	/// 0 = 只输出每期汇总。0 就是源码的默认值。
	/// </summary>
	public int Detail;

	/// <summary>参数A / 参数B（原文，给需要文本的操作用）。</summary>
	public string ParamAText = "";
	public string ParamBText = "";

	/// <summary>区域左右界。</summary>
	public int Left;
	public int Right;

	/// <summary>[D…] = 大小序，否则落球序。</summary>
	public bool SizeOrder = true;

	/// <summary>结果提取方式等附加参数。</summary>
	public string Note = "";

	/// <summary>
	/// 只算不写：不往 XY\方案结果 写本期结果（BaocunFanganResult 48393）。
	/// 只有「回归自检」会传 true —— 自检要跟逍遥的结果文件对拍，不能把参照数据改掉。
	/// 源码里 m_bResultMake 之外的这一步没有开关，界面/命令行正常跑一律 false。
	/// </summary>
	public bool NoResultSave;

	/// <summary>
	/// 勾了「保存公式」时是否还按老逻辑自动落盘到 XY\临时公式 和 XY\公式库。
	/// 窗口1 页面把它设成 false：改由页面弹内置目录选择器，让用户自己选目录/文件名。
	/// 方案步骤里保持 true（后续步骤要从临时公式库读）。
	/// </summary>
	public bool AutoSaveFormula = true;

	/// <summary>本次查询里勾「保存公式」收集到的公式行（SaveLine 文本），页面用来写用户选的文件。</summary>
	public List<string> SavedFormulas = new List<string>();

	/// <summary>基准期的年份（算年变化用）。</summary>
	public int Year
	{
		get
		{
			if (Rows == null || Rows.Count == 0) return DateTime.Now.Year;
			int i = Math.Max(0, Math.Min(EndIndex, Rows.Count - 1));
			return Rows[i].Year;
		}
	}

	/// <summary>基准期那一行。</summary>
	public XyVerify.Row Current
	{
		get
		{
			if (Rows == null || Rows.Count == 0) return null;
			return Rows[Math.Max(0, Math.Min(EndIndex, Rows.Count - 1))];
		}
	}
}

/// <summary>
/// 一个原版功能。实现类放在自己的文件里，注册表用反射自动发现，
/// 这样多个窗口可以并行开发、互不冲突。
/// </summary>
public interface IXyFunc
{
	/// <summary>功能名，必须与 WindowSpecs 里列出的完全一致（不含 (1)/(2) 后缀）。</summary>
	string Name { get; }

	/// <summary>执行，返回结果文本。</summary>
	string Run(XyFuncContext ctx);
}

/// <summary>功能注册表：反射收集所有 IXyFunc 实现。</summary>
public static class XyFuncRegistry
{
	private static Dictionary<string, IXyFunc> _map;

	private static Dictionary<string, IXyFunc> Map
	{
		get
		{
			if (_map == null)
			{
				_map = new Dictionary<string, IXyFunc>(StringComparer.Ordinal);
				Type iface = typeof(IXyFunc);
				foreach (Type t in Assembly.GetExecutingAssembly().GetTypes())
				{
					if (t.IsAbstract || t.IsInterface || !iface.IsAssignableFrom(t)) continue;
					if (t.GetConstructor(Type.EmptyTypes) == null) continue;
					try
					{
						IXyFunc f = (IXyFunc)Activator.CreateInstance(t);
						if (f != null && !string.IsNullOrEmpty(f.Name)) _map[f.Name] = f;
					}
					catch (Exception)
					{
						// 单个实现构造失败不影响其它功能
					}
				}
			}
			return _map;
		}
	}

	public static bool Has(string name)	{
		return !string.IsNullOrEmpty(name) && Map.ContainsKey(name);
	}


	/// <summary>
	/// 后台线程执行 + 可选超时保护：所有窗口的计算都走这里，避免卡住 UI 线程（表现为「卡死」）。
	/// timeoutMs &lt;= 0 表示不限制，只靠「停止」按钮（XyProgress.RequestCancel）中断 ——
	/// 方案运算这类重活（q00111 约 11 分钟/期）必须这样才跑得完。
	/// </summary>
	public static async System.Threading.Tasks.Task<string> RunOffThreadAsync(string name, XyFuncContext ctx, int timeoutMs = 150000)
	{
		// 每次开跑都清掉上一次的「停止」标记，否则新任务会瞬间被判定为已取消
		XyProgress.ResetCancel();
		System.Threading.Tasks.Task<string> work = System.Threading.Tasks.Task.Run(delegate { return Run(name, ctx); });
		if (timeoutMs > 0)
		{
			System.Threading.Tasks.Task done = await System.Threading.Tasks.Task.WhenAny(work, System.Threading.Tasks.Task.Delay(timeoutMs));
			if (done != (System.Threading.Tasks.Task)work)
			{
				return "计算超过 " + (timeoutMs / 1000) + " 秒，已放弃等待。请把期数或参数数量调小后重试。";
			}
		}
		try
		{
			// 用 await 而不是 work.Result：Result 会把 OperationCanceledException 包成
			// AggregateException，下面的「已停止」分支永远进不去。
			return await work;
		}
		catch (OperationCanceledException)
		{
			// 各窗口不各自处理取消：统一返回一行提示，页面显示即可
			return "已停止（你点了「停止」）。";
		}
		catch (Exception ex)
		{
			return "执行出错：" + ex.Message;
		}
	}

	/// <summary>
	/// 跑一个功能。返回值语义照逍遥的 nRet：
	///   功能正常跑完（哪怕一条结果都没有）→ 不算失败；
	///   功能自己报「做不下去」（<see cref="XyFuncStatus.Fail"/>）或抛异常 → 算失败。
	/// 调用方（方案步骤）只读 <see cref="XyFuncStatus.Failed"/>，不再猜输出文本。
	/// </summary>
	public static string Run(string name, XyFuncContext ctx)
	{
		IXyFunc f;
		if (!Map.TryGetValue(name ?? "", out f)) return null;
		XyFuncStatus.Enter();
		// 计算降到 BelowNormal，别和界面线程抢 CPU（iOS 上设优先级可能不支持，忽略即可）
		try { System.Threading.Thread.CurrentThread.Priority = System.Threading.ThreadPriority.BelowNormal; } catch { }
		try
		{
			return f.Run(ctx) ?? "";
		}
		catch (OperationCanceledException)
		{
			throw;   // 用户点了「停止」，交给页面处理
		}
		catch (Exception ex)
		{
			// 自检台要看完整堆栈时设 QFAPP_DIAG=1（界面上仍然只显示一行原因）
			if (Environment.GetEnvironmentVariable("QFAPP_DIAG") == "1") throw;
			return XyFuncStatus.Fail("执行出错：" + ex.GetType().Name + " " + ex.Message);
		}
		finally
		{
			XyFuncStatus.Exit();
		}
	}

	/// <summary>已注册的功能名（调试/自检用）。</summary>
	public static string[] Names
	{
		get
		{
			List<string> list = Map.Keys.ToList();
			list.Sort(StringComparer.Ordinal);
			return list.ToArray();
		}
	}
}

/// <summary>
/// 计算进度（原版状态栏「开始时间(13:35:58), 正进行3262623次计算...」）。
/// 内核每枚举一条候选公式就 Bump 一次，界面用定时器读 Count 显示，不碰 UI 线程。
/// 支持嵌套（极限/目录循环会多次进入查询），最外层 Begin 才清零。
/// </summary>
public static class XyProgress
{
	private static long _count;
	private static int _depth;
	private static int _running;
	private static readonly object Gate = new object();
	private static DateTime _start = DateTime.Now;
	private static int _cancel;
	private static int _paused;
	private static int _statsRun;
	/// <summary>历史分析时外层按块重复枚举，总数估算要乘块数（ChaXunMulti 设置，默认 1）。</summary>
	private static int _blocks = 1;
	public static int Blocks
	{
		get { return System.Threading.Volatile.Read(ref _blocks); }
		set { System.Threading.Volatile.Write(ref _blocks, value < 1 ? 1 : value); }
	}

	public static bool Running { get { return System.Threading.Volatile.Read(ref _running) == 1; } }
	private static int _total;
	public static int Total { get { return System.Threading.Volatile.Read(ref _total); } }
	public static void SetTotal(int n) { System.Threading.Volatile.Write(ref _total, n); }
	public static long Count { get { return System.Threading.Interlocked.Read(ref _count); } }
	public static DateTime StartTime { get { return _start; } }

	/// <summary>点了「停止」：内核下一次 Bump 就抛 OperationCanceledException 退出。</summary>
	public static bool CancelRequested { get { return System.Threading.Volatile.Read(ref _cancel) == 1; } }
	public static void RequestCancel() { System.Threading.Volatile.Write(ref _cancel, 1); }
	public static void ResetCancel() { System.Threading.Volatile.Write(ref _cancel, 0); }

	/// <summary>暂停：Bump 在暂停期间原地等待（可被「中断」打断），继续后接着算。</summary>
	public static bool Paused { get { return System.Threading.Volatile.Read(ref _paused) == 1; } }
	public static void SetPaused(bool on) { System.Threading.Volatile.Write(ref _paused, on ? 1 : 0); }

	/// <summary>
	/// 窗口4「号码统计」页面自己在跑统计时为 true：统计内核此时才 SetTotal/Bump（进度卡显示 N/M）。
	/// 方案运算里执行统计步骤时是 false —— 否则会把这个方案卡片的「步骤×期数」总数冲掉。
	/// </summary>
	public static bool StatsRun
	{
		get { return System.Threading.Volatile.Read(ref _statsRun) == 1; }
		set { System.Threading.Volatile.Write(ref _statsRun, value ? 1 : 0); }
	}

	/// <summary>
	/// 开始新一轮（进度卡 Start 调用）：强制把计数 / 总数 / 暂停 / 中断清零。
	/// 和 Begin 的区别：Begin 只在最外层（depth 0）清，万一上次内核里 End 没配对
	/// （异常直接跳出），depth 会一直大于 0，Begin 就再也清不动计数；Restart 不看 depth。
	/// </summary>
	public static void Restart()
	{
		lock (Gate)
		{
			System.Threading.Interlocked.Exchange(ref _count, 0);
			_start = DateTime.Now;
			System.Threading.Volatile.Write(ref _cancel, 0);
			System.Threading.Volatile.Write(ref _paused, 0);
			System.Threading.Volatile.Write(ref _running, 0);   // 新一轮开始，旧的「正在算」状态作废
		}
	}

	public static void Begin()
	{
		lock (Gate)
		{
			if (_depth == 0)
			{
				System.Threading.Interlocked.Exchange(ref _count, 0);
				_start = DateTime.Now;
				System.Threading.Volatile.Write(ref _cancel, 0);
				System.Threading.Volatile.Write(ref _paused, 0);
			}
			_depth++;
			System.Threading.Volatile.Write(ref _running, 1);
		}
	}

	public static void End()
	{
		lock (Gate)
		{
			if (_depth > 0) _depth--;
			if (_depth == 0)
			{
				System.Threading.Volatile.Write(ref _running, 0);
				System.Threading.Volatile.Write(ref _paused, 0);
			}
		}
	}

	/// <summary>
	/// 抓取这类「没有候选计数」的循环每圈调一次：只做暂停/中断检查，不加计数。
	/// 暂停期间原地等，点「中断」立刻抛 OperationCanceledException；和 Bump 共用同一对标志，
	/// 所以进度卡上的「暂停 / 中断」在所有窗口都是同一套行为。
	/// </summary>
	public static void Checkpoint()
	{
		// 暂停：原地等，期间点「中断」也能马上退出
		while (System.Threading.Volatile.Read(ref _paused) == 1)
		{
			if (System.Threading.Volatile.Read(ref _cancel) == 1) throw new OperationCanceledException("已停止");
			System.Threading.Thread.Sleep(40);
		}
		if (System.Threading.Volatile.Read(ref _cancel) == 1)
		{
			throw new OperationCanceledException("已停止");
		}
	}

	/// <summary>内核里每算一条候选就调一次（Interlocked，开销可忽略）。</summary>
	public static void Bump(long n = 1)
	{
		Checkpoint();
		long c = System.Threading.Interlocked.Add(ref _count, n);
		// 用户反馈：运行大方案手机卡 —— 每 32768 次候选让出 1ms，界面线程/系统动画不被 CPU 长占（速度影响约 1~3%）
		if ((c & 0x7FFF) == 0) { try { System.Threading.Thread.Sleep(1); } catch { } }
	}

	/// <summary>状态栏一行文字（界面每 400ms 取一次）：开始时间 + 已用秒数 + 当前计算次数。</summary>
	public static string Line(DateTime start)
	{
		TimeSpan el = DateTime.Now - start;
		if (el.TotalMilliseconds < 0) el = TimeSpan.Zero;
		string used = ((int)el.TotalMinutes).ToString("00") + ":" + el.Seconds.ToString("00");
		return "已用 " + used + "  ·  已算 " + Count.ToString("N0") + " 次  ·  开始 " + start.ToString("HH:mm:ss");
	}
}
