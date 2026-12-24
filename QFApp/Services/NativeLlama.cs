using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
#if QF_LOCAL_ENGINE
using System.Runtime.InteropServices;
#endif

namespace QFApp.Services;

#if QF_LOCAL_ENGINE

/// <summary>
/// 本地推理（llama.cpp）。只有本地引擎专用构建（定义 QF_LOCAL_ENGINE 并链接 libqf）才会编进 App。
/// 常规构建用下面的空实现，避免链接 __Internal 符号失败。
///
/// 防护原则（AI 页闪退修复）：
/// 1) 不再拿 qf_context_size(IntPtr.Zero) 去「探测」引擎在不在——把 0 当句柄送进原生代码，
///    原生端只要没判空就是 EXC_BAD_ACCESS，iOS 直接把进程杀掉，托管 try/catch 抓不到。
///    「有没有编进来」看编译期常量 QF_LOCAL_ENGINE 就够了，这是纯托管判断，零风险。
/// 2) 所有 DllImport 调用都包 try/catch，把 DllNotFound/EntryPointNotFound 之类变成 LastError 文本。
/// 3) 任何属性都不做 IO 之外的副作用；模型文件路径找不到时返回空串而不是抛。
///
/// 2026-12「模型加载成功、一生成就闪退」专项加固（真机日志：加载返回 ok=True 后再无任何日志）：
///   a. n_ctx 2048 → 512（KV 缓存 / Metal 计算缓冲按上下文放大，这是最大的一笔内存开销）
///   b. n_threads 固定 4（不再用 Environment.ProcessorCount，避免大核机开出 6~8 个线程）
///   c. maxTokens 256 → 128
///   d. 生成前后写面包屑：模型大小 / n_ctx / max / 物理内存 / GC 可用内存 / 已出字符数
///   e. 原生回调 cb 仍然传 IntPtr.Zero：iOS 是 AOT 全静态编译，把 C# 委托转成函数指针交给
///      native 必须带 AOT 能识别的标记（MonoPInvokeCallback 一类），漏配的话原生一回调就是
///      野指针、直接 abort（又是「无日志闪退」）。为了不引入新的进程级风险，进度改用托管侧
///      轮询输出缓冲区实现（见 QfGenerateWithProgress），同时用 GCHandle 把调用方的 onPiece
///      保活到本次生成结束，将来真接流式回调也不会踩「委托被 GC 回收」的坑。
/// </summary>
public static class NativeLlama
{
	private const string Lib = "__Internal";

	// ---------------- 生成参数（闪退加固后的固定值） ----------------

	/// <summary>默认上下文长度。iPhone 上 2048 容易把内存顶到 jetsam 边缘，固定 512。</summary>
	public const int DefaultContextSize = 512;

	/// <summary>默认推理线程数。固定 4，避免按 CPU 核数开线程。</summary>
	public const int DefaultThreads = 4;

	/// <summary>默认单次最多生成的 token 数。256 太长也更容易触发内存/看门狗问题，固定 128。</summary>
	public const int DefaultMaxTokens = 128;

	[DllImport(Lib, EntryPoint = "qf_load")]
	private static extern IntPtr Load(string path, int nCtx, int nThreads);

	[DllImport(Lib, EntryPoint = "qf_generate")]
	private static extern int QfGenerate(IntPtr handle, string prompt, int maxTokens,
		byte[] outBuf, int outCap, IntPtr cb, IntPtr ud);

	[DllImport(Lib, EntryPoint = "qf_free")]
	private static extern void Free(IntPtr handle);

	[DllImport(Lib, EntryPoint = "qf_context_size")]
	private static extern int QfContextSize(IntPtr handle);

	private static IntPtr _handle = IntPtr.Zero;
	private static string _loadedPath = "";
	private static readonly object Gate = new object();

	/// <summary>最近一次加载失败的原因（给界面显示用）。</summary>
	public static string LastError = "";

	/// <summary>最近一次成功加载后的上下文长度（诊断用，0 表示没取到）。</summary>
	public static int LastContextSize = 0;

	/// <summary>最近一次生成期间，原生实际写出的字符数（诊断用，0 表示还卡在 prefill）。</summary>
	public static int LastOutputChars = 0;

	/// <summary>
	/// 引擎是否编进本包。只看编译期常量：定义了 QF_LOCAL_ENGINE 就说明 qf_* 符号已静态链入。
	/// 绝不调用原生函数探测（见类注释第 1 条），所以它在页面上随便调都安全。
	/// </summary>
	public static bool EngineLinked
	{
		get
		{
			try
			{
				return true;
			}
			catch
			{
				return false;
			}
		}
	}

	/// <summary>模型文件路径；找不到就返回空串（不抛）。</summary>
	public static string ModelPath()
	{
		try
		{
			// 用户选过的优先（模型页「使用」按钮）
			string want = "";
			try { want = Microsoft.Maui.Storage.Preferences.Get("local_model_file", ""); } catch { }
			if (!string.IsNullOrEmpty(want))
			{
				string p = Path.Combine(LocalModelStore.Dir, want);
				if (File.Exists(p) && new FileInfo(p).Length > 20L * 1024 * 1024) return p;
			}
			// 没选过就挑最大的那个（3B 优先于 1.5B，别默默用小的）
			string best = "";
			long bestLen = 0;
			foreach (string f in Directory.GetFiles(LocalModelStore.Dir, "*.gguf"))
			{
				long len = new FileInfo(f).Length;
				if (len > 20L * 1024 * 1024 && len > bestLen) { best = f; bestLen = len; }
			}
			return best;
		}
		catch
		{
		}
		return "";
	}

	/// <summary>模型文件大小（MB）；没有模型或读不到返回 0。纯托管，页面上随便调。</summary>
	public static long ModelSizeMB()
	{
		try
		{
			string p = ModelPath();
			if (string.IsNullOrEmpty(p) || !File.Exists(p)) return 0;
			return new FileInfo(p).Length / 1048576L;
		}
		catch
		{
			return 0;
		}
	}

	/// <summary>本机物理内存（MB）；仅 iOS 能取到，取不到返回 0。</summary>
	public static long PhysicalMemoryMB()
	{
		try
		{
#if IOS
			long b = (long)Foundation.NSProcessInfo.ProcessInfo.PhysicalMemory;
			if (b > 0) return b / 1048576L;
#endif
		}
		catch
		{
		}
		return 0;
	}

	/// <summary>GC 认为本进程还能用的内存（MB，GC.GetGCMemoryInfo）；取不到返回 0。</summary>
	public static long AvailableMemoryMB()
	{
		try
		{
			long b = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes;
			// iOS/Mono 上偶尔返回 0 或天文数字，过滤掉别写进日志误导人
			if (b > 0 && b < long.MaxValue / 2) return b / 1048576L;
		}
		catch
		{
		}
		return 0;
	}

	/// <summary>
	/// n_ctx 下的 KV 缓存 + Metal 计算缓冲预算（MB，保守估算）。
	/// llama.cpp 的 KV 是 2(K/V) × n_ctx × n_layer × n_kv_heads × head_dim × 2 字节，
	/// 再加首次 decode 的图缓冲；小模型 GQA 下 512 上下文实测约 60~130 MB。
	/// 这里统一按「每 128 上下文 32 MB」取整，宁可估大不估小。
	/// </summary>
	public static long KvBudgetMB(int nCtx = DefaultContextSize)
	{
		try
		{
			long ctx = nCtx > 0 ? nCtx : DefaultContextSize;
			long mb = (ctx + 127) / 128 * 32;
			return mb < 64 ? 64 : mb;
		}
		catch
		{
			return 128;
		}
	}

	/// <summary>
	/// 本地模型「内存体检」：模型文件大小 + n_ctx 512 的 KV/计算缓冲预算，
	/// 超过「可用内存的 60%」就判定这台 iPhone 跑不动（加载/生成必被 jetsam 杀掉），
	/// 直接拒绝，不尝试 qf_load。纯托管计算，不碰原生，页面上随便调。
	/// </summary>
	public static bool AdmitLocalModel(out string reason)
	{
		reason = "";
		try
		{
			long modelMB = ModelSizeMB();
			if (modelMB <= 0)
			{
				reason = "没有可用模型：models 目录里没有 >20MB 的 .gguf（去「📦 模型」下载或导入）。";
				return false;
			}
			long kvMB = KvBudgetMB(DefaultContextSize);
			long needMB = modelMB + kvMB;
			long physMB = PhysicalMemoryMB();
			long availMB = AvailableMemoryMB();
			// GC 没给出可用内存（iOS/Mono 上常见 0）就按物理内存的 55% 估
			if (availMB <= 0 && physMB > 0) availMB = physMB * 55 / 100;
			string head = "模型太大，iPhone 内存不够，会闪退：模型 " + modelMB + " MB + n_ctx " + DefaultContextSize
				+ " 的 KV/计算缓冲预算 " + kvMB + " MB = " + needMB + " MB，";
			if (physMB > 0 && needMB > physMB * 60 / 100)
			{
				reason = head + "超过物理内存 " + physMB + " MB 的 60%。建议换 Qwen2.5-0.5B（约 400 MB）。";
				return false;
			}
			if (availMB > 0 && needMB > availMB * 60 / 100)
			{
				reason = head + "超过当前可用内存 " + availMB + " MB 的 60%。建议换 Qwen2.5-0.5B（约 400 MB）。";
				return false;
			}
			reason = "通过：模型 " + modelMB + " MB + KV/计算缓冲预算 " + kvMB + " MB = " + needMB
				+ " MB，物理内存 " + physMB + " MB，可用内存 " + availMB + " MB";
			return true;
		}
		catch (Exception ex)
		{
			reason = "内存体检失败：" + ex.GetType().Name + " " + ex.Message;
			return false;
		}
	}

	/// <summary>引擎已编入 + models 目录里有 >20MB 的 .gguf。纯托管判断，不碰原生。</summary>
	public static bool IsAvailable
	{
		get
		{
			try
			{
				return EngineLinked && ModelPath().Length > 0;
			}
			catch (Exception ex)
			{
				LastError = "检查本地模型可用性失败：" + ex.Message;
				return false;
			}
		}
	}

	/// <summary>
	/// 加载模型。默认 n_ctx 512（原来是 2048：iPhone 上 KV 缓存 + Metal 缓冲太大，
	/// 加载能成功、第一次生成就被 jetsam 杀掉，表现就是「加载 ok 后闪退」）。
	/// </summary>
	public static Task<bool> EnsureLoadedAsync(int nCtx = DefaultContextSize)
	{
		return Task.Run(() =>
		{
			try
			{
				string path = ModelPath();
				long modelMB = 0;
				try
				{
					if (!string.IsNullOrEmpty(path) && File.Exists(path))
						modelMB = new FileInfo(path).Length / 1048576L;
				}
				catch
				{
				}
				// 模型太大 + Metal 会把内存打满，iOS 直接杀进程（表现为闪退，没有异常可捕）。
				// 这里先按「模型大小 vs 物理内存」做个硬性检查，宁可提示也不要崩。
				try
				{
					long mem = PhysicalMemoryMB();
					if (mem > 0 && modelMB > 0 && modelMB > mem * 42 / 100)
					{
						LastError = "模型太大（" + modelMB + " MB），本机内存 " + mem
							+ " MB，直接加载会闪退。请换更小的模型（1B~3B 的 Q4），或改用在线 API。";
						try { App.LogNote("模型加载 拒绝(模型太大) 模型=" + modelMB + " MB 物理内存=" + mem + " MB"); } catch { }
						return false;
					}
				}
				catch
				{
				}
				if (path.Length == 0)
				{
					LastError = "没有可用模型：models 目录里没有 >20MB 的 .gguf（去「📦 模型」下载或导入）";
					return false;
				}
				if (nCtx <= 0) nCtx = DefaultContextSize;
				if (nCtx > 2048) nCtx = 2048;
				lock (Gate)
				{
					if (_handle != IntPtr.Zero && _loadedPath == path) return true;
					if (_handle != IntPtr.Zero)
					{
						try { Free(_handle); } catch (Exception ex) { LastError = "释放旧句柄失败（已忽略）：" + ex.Message; }
						_handle = IntPtr.Zero;
					}
					try
					{
						App.LogNote("模型加载 开始(模型=" + modelMB + " MB, n_ctx=" + nCtx + ", n_threads=" + DefaultThreads
							+ ", 物理内存=" + PhysicalMemoryMB() + " MB, 可用内存=" + AvailableMemoryMB() + " MB)");
					}
					catch
					{
					}
					IntPtr h = IntPtr.Zero;
					try
					{
						// 线程数固定 4：按 CPU 核数给（大核机 6~8）会同步放大内存/调度压力
						h = Load(path, nCtx, DefaultThreads);
					}
					catch (Exception ex)
					{
						// DllNotFoundException / EntryPointNotFoundException / MarshalDirectiveException…
						// 都转成文字，别让它往上冒到 async void 里杀进程
						LastError = "调用 qf_load 失败：" + ex.GetType().Name + " " + ex.Message;
						_handle = IntPtr.Zero;
						_loadedPath = "";
						try { App.LogNote("模型加载 异常：" + ex.GetType().Name + " " + ex.Message); } catch { }
						return false;
					}
					_handle = h;
					_loadedPath = path;
					if (_handle == IntPtr.Zero)
					{
						LastError = "qf_load 返回空句柄（模型文件损坏 / 格式不支持 / 内存不足）";
						try { App.LogNote("模型加载 失败：qf_load 返回空句柄"); } catch { }
						return false;
					}
					try { LastContextSize = QfContextSize(_handle); } catch { LastContextSize = 0; }
					LastError = "";
					try { App.LogNote("模型加载 完成(n_ctx=" + nCtx + ", 实际上下文=" + LastContextSize + ")"); } catch { }
					return true;
				}
			}
			catch (Exception ex)
			{
				LastError = "加载本地模型出错：" + ex.GetType().Name + " " + ex.Message;
				try { App.LogNote("模型加载 异常：" + ex.GetType().Name + " " + ex.Message); } catch { }
				return false;
			}
		});
	}

	/// <summary>
	/// 本地生成。maxTokens 默认 128（原来是 256）；onPiece 用 GCHandle 保活到生成结束。
	/// 生成前后都写面包屑日志，闪退后能一眼看出死在 prefill 还是 token 循环。
	/// </summary>
	public static string Generate(string prompt, int maxTokens, Action<string> onPiece)
	{
		GCHandle keepAlive = default(GCHandle);
		long started = Environment.TickCount;
		try
		{
			lock (Gate)
			{
				if (_handle == IntPtr.Zero)
				{
					LastErrorCode = -1;
					LastError = "模型句柄无效（模型没加载成功）";
					try { App.LogNote("生成 取消：模型句柄无效"); } catch { }
					return null;
				}
				if (prompt == null) prompt = "";
				if (maxTokens <= 0) maxTokens = DefaultMaxTokens;

				// onPiece 是托管委托：保活到本次生成结束（原生回调/后续 GC 都不会把它回收）。
				if (onPiece != null) keepAlive = GCHandle.Alloc(onPiece);

				long modelMB = 0;
				try
				{
					if (!string.IsNullOrEmpty(_loadedPath) && File.Exists(_loadedPath))
						modelMB = new FileInfo(_loadedPath).Length / 1048576L;
				}
				catch
				{
				}

				byte[] buf = new byte[64 * 1024];
				LastOutputChars = 0;
				try
				{
					App.LogNote("生成 开始(模型=" + modelMB + " MB, n_ctx="
						+ (LastContextSize > 0 ? LastContextSize : DefaultContextSize)
						+ ", max=" + maxTokens
						+ ", 物理内存=" + PhysicalMemoryMB() + " MB, 可用内存=" + AvailableMemoryMB() + " MB"
						+ ", 提示词=" + prompt.Length + "字符)");
				}
				catch
				{
				}

				int n;
				try
				{
					n = QfGenerateWithProgress(buf, prompt, maxTokens);
				}
				catch (Exception ex)
				{
					LastErrorCode = -5;
					LastError = "调用 qf_generate 失败：" + ex.GetType().Name + " " + ex.Message;
					try { App.LogNote("生成 异常：" + ex.GetType().Name + " " + ex.Message); } catch { }
					return null;
				}
				LastErrorCode = n;
				if (n <= 0)
				{
					if (n < 0) LastError = LastErrorText();
					try
					{
						App.LogNote("生成 失败(返回码 " + n + ", 已出 " + LastOutputChars + " 字符"
							+ (string.IsNullOrEmpty(LastError) ? "" : ", 错误=" + LastError) + ")");
					}
					catch
					{
					}
					return n == 0 ? "" : null;
				}
				int len = Array.IndexOf(buf, (byte)0);
				if (len < 0) len = buf.Length;
				if (len > buf.Length) len = buf.Length;
				string text = Encoding.UTF8.GetString(buf, 0, len);
				LastOutputChars = text.Length;
				onPiece?.Invoke(text);
				try
				{
					App.LogNote("生成 完成, 共" + text.Length + "字符(token=" + n + ", 用时 "
						+ Math.Max(0, Environment.TickCount - started) + " ms)");
				}
				catch
				{
				}
				return text;
			}
		}
		catch (Exception ex)
		{
			LastErrorCode = -5;
			LastError = "生成本地回复出错：" + ex.GetType().Name + " " + ex.Message;
			try { App.LogNote("生成 托管异常：" + ex.GetType().Name + " " + ex.Message); } catch { }
			return null;
		}
		finally
		{
			// 保活句柄必须释放，否则每次生成都漏一个 GCHandle
			if (keepAlive.IsAllocated)
			{
				try { keepAlive.Free(); } catch { }
			}
		}
	}

	/// <summary>
	/// 调 qf_generate（同步阻塞），同时另起一个后台线程轮询输出缓冲，把「已写出多少字符」
	/// 写进日志（每 16 字符一条）。这样既不用反向 P/Invoke（iOS AOT 下传 C# 委托指针
	/// 需要 AOT 能识别的回调标记，配错就是原生段错误），又能从日志区分：
	///   · 只有「生成 开始」没有「已出 N 字符」 → 死在 prefill / 首次 decode（多半是内存或 Metal）
	///   · 「已出 N 字符」停在半路 → 死在 token 循环（内存/超时）
	/// 轮询只读托管 byte[]，不碰原生，零风险。
	/// </summary>
	private static int QfGenerateWithProgress(byte[] buf, string prompt, int maxTokens)
	{
		bool[] done = new bool[1];
		Thread watcher = null;
		try
		{
			watcher = new Thread(delegate ()
			{
				int last = 0;
				try
				{
					while (!Volatile.Read(ref done[0]))
					{
						try
						{
							int len = Array.IndexOf(buf, (byte)0);
							if (len < 0) len = buf.Length;
							LastOutputChars = len;
							if (len - last >= 16)
							{
								last = len;
								try { App.LogNote("生成 已出 " + len + " 字符"); } catch { }
							}
						}
						catch
						{
						}
						Thread.Sleep(250);
					}
				}
				catch
				{
				}
			});
			watcher.IsBackground = true;
			watcher.Name = "qf-gen-progress";
			watcher.Start();
			return QfGenerate(_handle, prompt, maxTokens, buf, buf.Length, IntPtr.Zero, IntPtr.Zero);
		}
		finally
		{
			Volatile.Write(ref done[0], true);
			// 不 Join：后台线程最多再睡 250ms 就自己退出，Join 会拖慢生成返回
		}
	}

	/// <summary>最近一次 qf_generate 的返回码（&gt;0 生成字数，0 一个都没出，&lt;0 出错，-5 托管侧异常）。</summary>
	public static int LastErrorCode = 0;

	/// <summary>把错误码翻译成人话，界面直接显示，省得只会说「没有输出」。</summary>
	public static string LastErrorText()
	{
		try
		{
			if (!string.IsNullOrEmpty(LastError) && LastErrorCode < 0) return LastError + "（返回码 " + LastErrorCode + "）";
			switch (LastErrorCode)
			{
				case 0: return "模型没吐出任何 token（可能是这个模型的对话模板不匹配，或返回了结束符）";
				case -1: return "模型句柄无效（模型没加载成功）";
				case -2: return "提示词无法切分成 token（提示词太长或含异常字符）";
				case -3: return "推理上下文没建好（内存不足，换更小的模型试试）";
				case -4: return "模型解码失败（提示词超出上下文长度）";
				case -5: return string.IsNullOrEmpty(LastError) ? "本地推理调用异常（详见 XY\\崩溃日志.txt）" : LastError;
				default: return "返回码 " + LastErrorCode;
			}
		}
		catch
		{
			return "本地推理状态未知";
		}
	}

	public static void Unload()
	{
		try
		{
			lock (Gate)
			{
				if (_handle != IntPtr.Zero)
				{
					try { Free(_handle); } catch { }
					_handle = IntPtr.Zero;
					_loadedPath = "";
				}
			}
		}
		catch
		{
		}
	}
}

#else

/// <summary>
/// 常规构建的占位实现：没有链接本地推理库，一切返回「不可用」，
/// 上层自动回落到「资料检索 + 联网 API」。
/// 注意：这里的方法一律不碰原生、不抛异常——AI 页可以放心地在构造/OnAppearing 里调用。
/// 参数常量和真实现保持同名同值，AI 页的日志/调用代码两种构建都能编过。
/// </summary>
public static class NativeLlama
{
	public const int DefaultContextSize = 512;

	public const int DefaultThreads = 4;

	public const int DefaultMaxTokens = 128;

	public static bool EngineLinked => false;

	public static bool IsAvailable => false;

	public static int LastErrorCode = 0;

	public static int LastContextSize = 0;

	public static int LastOutputChars = 0;

	/// <summary>普通包里没有本地引擎，保留同名字段，便于共用调用代码。</summary>
	public static string LastError = "";


	public static string LastErrorText() => "本地推理引擎没有编进这个包（普通包），请装「本地引擎」版";

	public static string ModelPath() => "";

	public static long ModelSizeMB() => 0;

	public static long PhysicalMemoryMB() => 0;

	public static long AvailableMemoryMB() => 0;

	public static long KvBudgetMB(int nCtx = DefaultContextSize) => 0;

	public static bool AdmitLocalModel(out string reason)
	{
		reason = "本地推理引擎没有编进这个包（普通包），请装「本地引擎」版";
		return false;
	}

	public static Task<bool> EnsureLoadedAsync(int nCtx = DefaultContextSize) => Task.FromResult(false);

	public static string Generate(string prompt, int maxTokens, Action<string> onPiece) => null;

	public static void Unload()
	{
	}
}

#endif
