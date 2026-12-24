using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 长时间计算统一的进度卡：进度条 + 「计算中… N/M 组合」 + 暂停/继续 + 中断。
/// 数据源是 <see cref="XyProgress"/>：内核每枚举一条候选 Bump 一次，暂停期间 Bump 原地等待，
/// 「中断」把 CancelRequested 置 1，内核下一次 Bump 就抛 OperationCanceledException 真正停下。
/// 抓取这类没有内核计数的场景走手动模式：StartManual + SetManual("已抓 12/29 页", 12.0/29)，
/// 循环里用 XyProgress.Checkpoint() 检查暂停/中断（抓取页 ScrapePage / Zodiac345Page 都这样）。
/// 中断后文字固定为「已中断：已算 N/M 组合」，手动模式是「已中断：已抓 N/M 页」，不会再被计时器覆盖。
/// </summary>
public sealed class CalcProgressCard : Border
{
	private readonly Label _text;
	private readonly ProgressBar _bar;
	private readonly Button _pause;
	private readonly Button _stop;
	private IDispatcherTimer _timer;
	private bool _manual;
	private string _manualText = "";
	private double _manualProgress = -1;
	private bool _finished;
	private bool _started;   // 已经 Start 过（没 Start 就 Finish/中断不做事，避免空卡片盖掉结果）
	private int _total;
	// 计算模式（非手动）由进度卡负责 XyProgress.Begin/End：每次 Start 从 0 起算，
	// Finish / MarkInterrupted 收尾时配对 End，避免上一轮的数字漏到下一轮。
	private bool _begun;
	private bool _ended;
	/// <summary>被居中「方案运算中」弹窗盖住时不刷新自身文字/进度条（省 UI 重排，减少卡顿）；仍检测中断。</summary>
	private bool _overlayHidden;
	public void SetOverlayHidden(bool hidden)
	{
		_overlayHidden = hidden;
		try { IsVisible = !hidden && _started && !_finished; } catch { }
	}

	/// <summary>点「中断」或检测到取消时触发，页面可据此把结果区标成「已中断」。</summary>
	public event Action Interrupted;

	public CalcProgressCard()
	{
		BackgroundColor = Color.FromArgb("#F6F8FA");
		Stroke = Color.FromArgb("#E5EAF0");
		StrokeThickness = 1;
		StrokeShape = new RoundRectangle { CornerRadius = 8 };
		Padding = new Thickness(10, 6);
		IsVisible = false;

		VerticalStackLayout v = new VerticalStackLayout { Spacing = 4 };
		_text = new Label
		{
			Text = "",
			FontSize = 11,
			TextColor = Color.FromArgb("#1F2A36"),
			LineBreakMode = LineBreakMode.WordWrap
		};
		v.Children.Add(_text);

		Grid row = new Grid { ColumnSpacing = 6 };
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		_bar = new ProgressBar { Progress = 0, HeightRequest = 4, VerticalOptions = LayoutOptions.Center };
		_pause = new Button
		{
			Text = "暂停",
			FontSize = 11,
			HeightRequest = 28,
			Padding = new Thickness(8, 0),
			CornerRadius = 6,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = Color.FromArgb("#1F2A36")
		};
		_stop = new Button
		{
			Text = "中断",
			FontSize = 11,
			HeightRequest = 28,
			Padding = new Thickness(8, 0),
			CornerRadius = 6,
			BackgroundColor = Color.FromArgb("#E5484D"),
			TextColor = Colors.White
		};
		row.Add(_bar, 0, 0);
		row.Add(_pause, 1, 0);
		row.Add(_stop, 2, 0);
		v.Children.Add(row);
		Content = v;

		_pause.Clicked += delegate
		{
			XyProgress.SetPaused(!XyProgress.Paused);
			_pause.Text = XyProgress.Paused ? "继续" : "暂停";
		};
		_stop.Clicked += delegate
		{
			XyProgress.RequestCancel();
			NotifyInterrupted();                 // 页面先取消自己的 CTS（在途请求马上断）
			if (_manual)
			{
				// 抓取：让页面把最后的「已抓 N/M 页」写进 SetManual 再 MarkInterrupted，
				// 这里只先把按钮收掉，避免文字停在旧的一页
				_pause.IsVisible = false;
				_stop.IsEnabled = false;
				_stop.Text = "正在中断…";
				_text.Text = "正在中断…";
				StopTimer();   // 别让 300ms 的 Tick 把「正在中断…」又盖回旧的页数
				return;
			}
			MarkInterrupted();
		};
	}

	private bool _notified;
	/// <summary>取消 CTS 之类只通知一次（中断按钮和页面 catch 都会走到这里）。</summary>
	private void NotifyInterrupted()
	{
		if (_notified) return;
		_notified = true;
		try { Interrupted?.Invoke(); } catch { }
	}

	/// <summary>开始一次计算。total=0 时用内核 SetTotal 的口径（XyProgress.Total）。</summary>
	public void Start(string title, int total = 0)
	{
		StartCore(title, total, false);
	}

	/// <summary>手动模式（抓取等）：文字/进度由 SetManual 更新，不计 XyProgress。</summary>
	public void StartManual(string title)
	{
		StartCore(title, 0, true);
		_manualText = title;
		_manualProgress = -1;
	}

	private void StartCore(string title, int total, bool manual)
	{
		_manual = manual;
		_finished = false;
		_started = true;
		_notified = false;
		_begun = false;
		_ended = false;
		_total = total;
		_text.Text = title;
		_bar.Progress = 0;
		_bar.IsVisible = true;
		_pause.IsVisible = true;
		_stop.IsVisible = true;
		_pause.IsEnabled = true;
		_stop.IsEnabled = true;
		_pause.Text = "暂停";
		_stop.Text = "中断";
		IsVisible = !_overlayHidden;
		XyProgress.SetPaused(false);
		// 新一轮从 0 起算：Restart 不看嵌套 depth（上次中断可能漏了 End），Begin 负责嵌套记账
		XyProgress.Restart();
		// 计算模式：计数从 0 开始（内核里的 Begin/End 会嵌套，depth 记账不会错）
		if (!manual)
		{
			try
			{
				XyProgress.Begin();
				_begun = true;
				_ended = false;
				// 清掉上一轮的总数，避免内核 SetTotal 之前显示「0/旧的M」；内核随后会覆盖
				XyProgress.SetTotal(total > 0 ? total : 0);
			}
			catch
			{
			}
		}
		RestartTimer();
	}

	public void SetManual(string text, double progress = -1)
	{
		_manualText = text ?? "";
		_manualProgress = progress;
		if (_manual && !_finished)
		{
			_text.Text = _manualText;
			if (progress >= 0 && progress <= 1) _bar.Progress = progress;
		}
	}

	public void SetTotal(int total)
	{
		if (total > 0) _total = total;
	}

	/// <summary>正常结束：收掉按钮，进度条拉满（message 非空时替换文字）。</summary>
	public void Finish(string message = "")
	{
		if (!_started || _finished) return;
		StopTimer();
		_finished = true;
		if (!string.IsNullOrEmpty(message)) _text.Text = message;
		_bar.Progress = 1;
		_pause.IsVisible = false;
		_stop.IsVisible = false;
		ReleaseKernel();
	}

	/// <summary>中断：固定显示「已中断：已算 N/M 组合」；抓取这类手动模式沿用最后一行的「已抓 N/M 页」。</summary>
	public void MarkInterrupted()
	{
		if (!_started || _finished) return;   // 没开始/已经 Finish 过，不要用「已中断」盖掉正常结果
		if (_manual)
		{
			// 抓取没有候选计数：把最后一行的进度原样带上，别显示成「已算 0/? 组合」
			_text.Text = "已中断：" + _manualText;
			_bar.Progress = _manualProgress >= 0 && _manualProgress <= 1 ? _manualProgress : 0;
		}
		else
		{
			long n = XyProgress.Count;
			int m = _total > 0 ? _total : XyProgress.Total;
			_text.Text = "已中断：" + KernelCountText(n, m);
			_bar.Progress = m > 0 ? Math.Min(1.0, (double)n / m) : 0;
		}
		StopTimer();
		_finished = true;
		_pause.IsVisible = false;
		_stop.IsVisible = false;
		ReleaseKernel();
		NotifyInterrupted();
	}

	/// <summary>Start 时 Begin 过就配对 End 一次（重复 Finish/中断不会重复减 depth）。</summary>
	private void ReleaseKernel()
	{
		if (!_begun || _ended) return;
		_ended = true;
		try { XyProgress.End(); } catch { }
	}

	/// <summary>「已算 N/M 组合」；M 还没算出来时退化成「已算 N 次」，不硬编一个假分母。</summary>
	private static string KernelCountText(long n, int m)
	{
		return m > 0
			? "已算 " + n.ToString("N0") + "/" + m.ToString("N0") + " 组合"
			: "已算 " + n.ToString("N0") + " 次";
	}

	public bool IsWorking { get { return IsVisible && !_finished; } }

	/// <summary>卡片当前那一行文字（中断后就是「已中断：已算 N/M 组合」，页面直接写进结果区，口径统一）。</summary>
	public string StatusText { get { return _text.Text ?? ""; } }

	/// <summary>收起卡片（换模式/清空结果时用）。</summary>
	public void Hide()
	{
		StopTimer();
		IsVisible = false;
		_finished = true;
		ReleaseKernel();
	}

	private void RestartTimer()
	{
		StopTimer();
		try
		{
			_timer = Dispatcher.CreateTimer();
			// 用户反馈：运行大方案时手机卡 —— UI 刷新从 300ms 放宽到 800ms，减少布局重排
			_timer.Interval = TimeSpan.FromMilliseconds(800);
			_timer.Tick += delegate { Tick(); };
			_timer.Start();
		}
		catch
		{
		}
	}

	private void StopTimer()
	{
		try
		{
			if (_timer != null)
			{
				_timer.Stop();
				_timer = null;
			}
		}
		catch
		{
		}
	}

	private void Tick()
	{
		if (_finished) return;
		// 弹窗盖着时不改文字/进度条（只保留取消检测），避免和弹窗抢主线程
		if (_overlayHidden)
		{
			if (XyProgress.CancelRequested) MarkInterrupted();
			return;
		}
		bool paused = XyProgress.Paused;
		if (_manual)
		{
			_text.Text = _manualText + (paused ? "（已暂停）" : "");
			if (_manualProgress >= 0 && _manualProgress <= 1) _bar.Progress = _manualProgress;
			return;
		}
		long n = XyProgress.Count;
		int m = _total > 0 ? _total : XyProgress.Total;
		_text.Text = "计算中… " + (m > 0 ? n.ToString("N0") + "/" + m.ToString("N0") + " 组合" : "已算 " + n.ToString("N0") + " 次")
			+ (paused ? "（已暂停）" : "");
		if (m > 0) _bar.Progress = Math.Min(1.0, (double)n / m);
		if (XyProgress.CancelRequested) MarkInterrupted();
	}
}
