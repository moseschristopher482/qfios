using System;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using QFApp.Pages;
using QFApp.Services;

namespace QFApp;

public class App : Application
{
	protected override Window CreateWindow(IActivationState activationState)
	{
		// GBK/GB18030 代码页：.NET 默认只带 Unicode/ASCII，方案文本（逍遥 .fan 里的中文条件是 GBK）
		// 没有注册代码页就解不出来 → 条件变乱码 → 查询一条公式都匹配不到。
		// 桌面版在 PlanOps.Init() 注册过，手机端原来没注册，这里补上（越早越好）。
		try { System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance); } catch { }
		// 三肖统计：到点自动补星（后台每分钟检查，过了开奖时间就拉数据）
		try { Services.StarKeeper.Start(); } catch { }
		// 抓取定时器：开奖时间（新澳 21:36）之后自动补一次；常驻也靠它，5 分钟检查一次（失败静默）
		try { Services.ScrapeScheduler.StartWatch(); } catch { }
		// AI 配置 OTA：启动时后台拉一次 ai.json（12 秒超时），有新版本就原子替换 XY\AI配置.json；
		// 失败静默、保留旧配置、只写 XY\AI配置.log —— 不阻塞启动、不弹窗。
		try { Services.AiConfig.StartBackgroundPull(); } catch { }
		// 闪退留证据：全局异常写进 XY\崩溃日志.txt（手机端崩了也能看到原因）
		try
		{
			AppDomain.CurrentDomain.UnhandledException += delegate (object s, UnhandledExceptionEventArgs e)
			{
				LogCrash(e.ExceptionObject as Exception);
			};
			System.Threading.Tasks.TaskScheduler.UnobservedTaskException += delegate (object s, System.Threading.Tasks.UnobservedTaskExceptionEventArgs e)
			{
				LogCrash(e.Exception);
				e.SetObserved();
			};
		}
		catch
		{
		}

		// 先恢复「上次选的彩种 / 用户自定义彩种」，再建界面。
		// 之前是建完窗口才恢复，导致首次打开首页显示的彩种名和实际数据不一致，
		// 必须手动切换一次才对得上。
		try
		{
			DrawRepo.LoadCustom();
			DrawRepo.RestoreCurrent();
		}
		catch
		{
		}

		// 首次启动：XY\ 里没有 自定属性.sh5 / 自定参数.ca5 就把包内置那份复制过去
		// （和逍遥同一路径；已有则不动）。必须放在建界面之前 —— 页面一构造就要读属性表，
		// 晚了本次启动就会一直用「内置 JSON」那份。
		// 同时在后台预热包内资源（属性/参数表几百 KB），避免切窗口时在 UI 线程上同步读包而卡住。
		// 启动先把根目录下散落的配置/日志整理进 XY\配置（日志删掉，配置挪进去）
		try { Services.XyDirs.OrganizeConfigFiles(); } catch { }
		try { XyAttrFile.EnsureInstalled(); } catch { }
		try { PackageAsset.Preload(); } catch { }

		// 直接进主界面（去掉启动画面）：不经过 SplashPage，启动只停一个纯白 launch screen
		Window w;
		try
		{
			try { LogNote("App 创建主界面 MainTabs"); } catch { }
			w = new Window(new MainTabs());
			try { LogNote("App 主界面创建完成"); } catch { }
		}
		catch (Exception ex)
		{
			// MainTabs 的构造函数里会 new AiPage()；万一某个页面的构造函数还是抛了，
			// 也要让 App 能起来（并留下日志），而不是「一启动就闪退」。
			LogCrash(ex);
			ContentPage fallback = new ContentPage
			{
				Content = new ScrollView
				{
					Content = new Label
					{
						Text = "界面创建失败：" + ex.Message
							+ "\n\n详细堆栈已写入 XY\\崩溃日志.txt（可在「文件」App 里看到）。",
						TextColor = Microsoft.Maui.Graphics.Color.FromArgb("#D93025"),
						FontSize = 13
					}
				}
			};
			w = new Window(fallback);
		}
		_ = StartupAsync();
		// 回前台检查一次（iOS 从后台切回来）：到点且本期没抓过就自动抓，失败静默
		try
		{
			if (w != null)
			{
				w.Activated += delegate
				{
					try { Services.ComputeBg.NoteForeground(); } catch { }
					_ = Services.ScrapeScheduler.CheckAsync("回前台");
				};
				// 切到别的 App 时**不中断正在跑的计算**（用户要求：后台运算别被打断）。
				// 只记录进后台的时间，回前台时用于提示「可能被系统挂起过」。
				w.Deactivated += delegate
				{
					try { Services.ComputeBg.NoteBackground(); } catch { }
				};
			}
		}
		catch
		{
		}
		return w;
	}

	/// <summary>启动：恢复彩种、整理公式库、导入 Inbox、建 nq 目录、联网更新开奖。</summary>
	private static async System.Threading.Tasks.Task StartupAsync()
	{
		try
		{
			DrawRepo.LoadCustom();          // 用户导入的彩种
			DrawRepo.RestoreCurrent();      // 上次选的彩种
			await DrawStore.LoadAsync(true);
		}
		catch
		{
		}

		try { QFApp.Services.Zodiac345Store.BackupAllHistory(); } catch { }
		try { QFApp.Services.ScrapeRuleStore.BackupNow(); } catch { }
		try { FormulaLibrary.EnsureFolders(); } catch { }
		try { FormulaLibrary.OrganizeExisting(); } catch { }
		// 方案校验要用「本机装了几类属性」：扫 XY\自定属性.sh5 / 自定参数.ca5（没装就是 0 条，
		// 和电脑/逍遥同一口径）。把 sh5 丢进 XY 目录后重启即生效。
		try { XyInstalledAttr.WarmUp(); } catch { }
		InboxImport();
		EnsureNqDir();

		try
		{
			// 启动即更新开奖数据：走统一更新器（多源自动切换 / 只增不减 / 写前备份 / 5 分钟退避），
			// 后台跑、不阻塞 UI、失败只在状态栏留一行文字，绝不弹窗。
			bool wrote = await DrawRepo.UpdateCurrentAsync();
			if (wrote) await DrawStore.LoadAsync(true);
		}
		catch
		{
		}

		// 启动检查一次定时抓取（开奖时间之后才真正抓；失败静默，只写 XY\抓取日志.txt）
		try { await ScrapeScheduler.CheckAsync("启动"); } catch { }
	}

	/// <summary>iOS「用其他应用打开/拷贝到本App」的文件会落在 Documents/Inbox，启动时导入公式库。</summary>
	private static void InboxImport()
	{
		try
		{
			string inbox = System.IO.Path.Combine(
				Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Inbox");
			if (!System.IO.Directory.Exists(inbox)) return;
			foreach (string f in System.IO.Directory.GetFiles(inbox))
			{
				try
				{
					if (!f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase)) continue;
					string text = System.IO.File.ReadAllText(f);
					if (text.Trim().Length == 0) continue;
					FormulaLibrary.Save(System.IO.Path.GetFileName(f), text, false);
					System.IO.File.Delete(f);
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
	}

	/// <summary>把未处理异常写到 XY\崩溃日志.txt，方便闪退后回查。</summary>
	/// <summary>面包屑：把「走到哪一步」写进崩溃日志，闪退后能看出死在哪。</summary>
	internal static void LogNote(string what)
	{
		try
		{
			Services.XyDirs.Ensure();
			string path = System.IO.Path.Combine(Services.XyDirs.Cfg("崩溃日志.txt"));
			System.IO.File.AppendAllText(path, DateTime.Now.ToString("HH:mm:ss") + "  " + what + "\r\n");
		}
		catch
		{
		}
	}

	internal static void LogCrash(Exception ex)
	{
		try
		{
			if (ex == null) return;
			Services.XyDirs.Ensure();
			string path = System.IO.Path.Combine(Services.XyDirs.Cfg("崩溃日志.txt"));
			string text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\r\n" + ex + "\r\n\r\n";
			System.IO.File.AppendAllText(path, text);
		}
		catch
		{
		}
	}

	/// <summary>「文件」App 里可见的 nq 指令目录。按用户要求放进 XY 里。</summary>
	private static void EnsureNqDir()
	{
		try
		{
			Services.XyDirs.Ensure();
			System.IO.Directory.CreateDirectory(System.IO.Path.Combine(Services.XyDirs.Root, "nq指令"));
			// 旧位置（Documents/nq指令）里如果有脚本，搬过来
			string oldDir = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "nq指令");
			if (System.IO.Directory.Exists(oldDir))
			{
				string newDir = System.IO.Path.Combine(Services.XyDirs.Root, "nq指令");
				foreach (string f in System.IO.Directory.GetFiles(oldDir, "*.nq"))
				{
					try
					{
						string dst = System.IO.Path.Combine(newDir, System.IO.Path.GetFileName(f));
						if (!System.IO.File.Exists(dst)) System.IO.File.Copy(f, dst);
					}
					catch
					{
					}
				}
			}
		}
		catch
		{
		}
	}
}
