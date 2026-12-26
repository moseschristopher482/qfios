using System.Linq;
using System.Text.RegularExpressions;
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Storage;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// AI 助手：接入 DeepSeek（OpenAI 兼容）对话，并带「本地运算」工具
/// —— AI 可以调用 App 自己的验证/开奖数据，把真实结果算出来再回答。
/// </summary>
public class AiPage : ContentPage
{
	private static readonly Color Bg = Color.FromArgb("#F3F5F7");
	private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
	private static readonly Color SubColor = Color.FromArgb("#8A97A5");

	private Button savedToggle;
	private Border savedCard;
	private CheckBox _localCheck;
	private Border _bottomBar;
#if IOS
	private IDisposable _kbShow;
	private IDisposable _kbHide;
#endif
	private Label _localState;
	/// <summary>页面顶部的红条：初始化/刷新出错时显示一行原因，而不是让整个进程崩掉。</summary>
	private Label _errBar;

	/// <summary>对话区的滚动容器（新消息进来要滚到最底部）。</summary>
	private ScrollView _chatScroll;
	/// <summary>顶部控制区的滚动容器（控制项多时可内部滚动，不抢对话区的高度）。</summary>
	private ScrollView _headerScroll;
	/// <summary>对话区当前是否在（接近）底部：允许自动上拉；用户上翻看历史时置 false，不抢。</summary>
	private bool _autoScroll = true;
	/// <summary>一次「滚到最新」正在排队/执行中，用来合并连续多次触发（恢复 80 条历史时会连发很多次）。</summary>
	private bool _scrollPending;
	/// <summary>用户上一次手动滚动的时刻：刚拖过就别程序化抢占（真机上会和手指打架，表现为「滑不到底」）。</summary>
	private DateTime _lastUserScrollUtc = DateTime.MinValue;
	/// <summary>是否已经显示过一次（区分「首次进入」和「切页签回来」）。</summary>
	private bool _firstShown;

	/// <summary>本地模型入口「本次构建时已经提示过风险」，避免构造后紧接着的 OnAppearing 又弹一遍。</summary>
	private bool _localWarnedOnBuild;

	/// <summary>恢复历史时最多画多少个气泡（整页几十上百个自增高 Editor 会让 iOS 首次布局卡死被杀）。</summary>
	private const int MaxRestoreBubbles = 80;

	/// <summary>内存里保留多少条对话（提示词只取最近 6 条，留一些给「存脚本/分享」）。</summary>
	private const int MaxHistoryEntries = 400;

	private readonly Entry _key = new Entry { Placeholder = "sk-…（DeepSeek API Key，只存在本机）", IsPassword = true, FontSize = 12 };
	private readonly Label _aiModeLabel = new Label { FontSize = 11, TextColor = SubColor, Margin = new Thickness(2, 0, 0, 0) };
	/// <summary>AI 页顶部「当前彩种」条：跟主页选中的彩种联动，一眼看出 AI 读的是哪个彩种。</summary>
	private readonly Label _drawTypeBanner = new Label { Text = "", FontSize = 12.5, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#1B3A8B"), BackgroundColor = Color.FromArgb("#EAF1FF"), Padding = new Thickness(9, 5), Margin = new Thickness(0, 3, 0, 1), LineBreakMode = LineBreakMode.TailTruncation };
	// AI 页「开奖记录（全部彩种）」卡片：跟主页一样彩色球+生肖；当前彩种高亮、实时刷新
	private readonly Label _drawLiveTime = new Label { FontSize = 10, TextColor = SubColor };
	private readonly VerticalStackLayout _drawListHost = new VerticalStackLayout { Spacing = 1 };
	private Button _drawRefreshBtn;
	private IDispatcherTimer _drawTimer;
	private bool _drawRefreshing;
	private readonly Entry _model = new Entry { Text = "deepseek-chat", FontSize = 12 };
	private readonly Entry _base = new Entry { Text = "https://api.deepseek.com", FontSize = 12 };
	// 视觉模型（可选）：填了就能直接发图，不必靠 OCR
	private readonly Entry _vKey = new Entry { Placeholder = "视觉模型 Key（可选，如通义千问）", IsPassword = true, FontSize = 12 };
	private readonly Entry _vModel = new Entry { Text = "qwen-vl-max", FontSize = 12 };
	private readonly Entry _vBase = new Entry { Text = "https://dashscope.aliyuncs.com/compatible-mode/v1", FontSize = 12 };
	private readonly Editor _input = new Editor { Placeholder = "问点什么…", HeightRequest = 76, FontSize = 13, BackgroundColor = Colors.White, AutoSize = EditorAutoSizeOption.Disabled, VerticalOptions = LayoutOptions.Fill };
	// 底部内边距留 0：让「最后一条气泡的下边缘 == 内容高度」，按 ScrollToPosition.End 滚就是精确的最底部
	//（视觉上的留白由外面 Border 的 Padding 提供）。
	private readonly VerticalStackLayout _log = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(4, 4, 4, 0) };
	private readonly ActivityIndicator _busy = new ActivityIndicator { IsRunning = false, IsVisible = false, Color = Color.FromArgb("#2F6BFF") };
	private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(120) };

	// 给模型看的对话记录（含工具调用/结果），和界面上的气泡分开
	private readonly List<JsonObject> _api = new List<JsonObject>();

	/// <summary>本次请求要带的 App 实时上下文（每次发送前重建，不写进对话历史）。</summary>
	private string _ctxBlock = "";

	public AiPage()
	{
		Title = "AI";
		BackgroundColor = Bg;

		// 顶部红字条：任何初始化失败都只在这里显示一行，绝不让异常冒到 MAUI 的 async void 里杀进程
		try
		{
			_errBar = new Label
			{
				Text = "",
				IsVisible = false,
				FontSize = 12,
				TextColor = Colors.White,
				BackgroundColor = Color.FromArgb("#D93025"),
				LineBreakMode = LineBreakMode.WordWrap,
				Padding = new Thickness(8, 6)
			};
		}
		catch
		{
			_errBar = null;
		}

		try { App.LogNote("AI页 构造 开始"); } catch { }
		try
		{
			BuildPage();
		}
		catch (Exception ex)
		{
			// 构造里任何一步（Preferences / 文件 IO / NativeLlama / 布局）出错，都退化成「红色错误页」
			LogSoft(ex, "构造");
			try
			{
				Content = FailView(ex);
			}
			catch
			{
				try
				{
					Content = new ScrollView
					{
						Content = new Label
						{
							Text = "AI 页初始化失败：" + (ex != null ? ex.Message : "未知错误") + "\n详见 XY\\崩溃日志.txt",
							TextColor = Color.FromArgb("#D93025"),
							FontSize = 13
						}
					};
				}
				catch
				{
				}
			}
		}
		try { App.LogNote("AI页 构造 完成"); } catch { }
	}

	/// <summary>真正的界面构建（原来的构造函数体）。整段被构造函数包在 try/catch 里。</summary>
	private void BuildPage()
	{
		Title = "AI";
		BackgroundColor = Bg;

		ToolbarItem back = new ToolbarItem { Text = "返回", Order = ToolbarItemOrder.Primary };
		back.Clicked += delegate
		{
			try
			{
				TabbedPage tabs = this.Parent?.Parent as TabbedPage ?? this.Parent as TabbedPage;
				if (tabs != null && tabs.Children.Count > 0) tabs.CurrentPage = tabs.Children[0];
			}
			catch
			{
			}
		};
		ToolbarItems.Add(back);

		// 右滑返回：AI 是页签根页，没有系统返回手势，这里自己加
		try
		{
			SwipeGestureRecognizer swipe = new SwipeGestureRecognizer { Direction = SwipeDirection.Right, Threshold = 40 };
			swipe.Swiped += delegate
			{
				try
				{
					TabbedPage tabs = this.Parent?.Parent as TabbedPage ?? this.Parent as TabbedPage;
					if (tabs != null && tabs.Children.Count > 0) tabs.CurrentPage = tabs.Children[0];
				}
				catch
				{
				}
			};
			if (Content != null) Content.GestureRecognizers.Add(swipe);
		}
		catch
		{
		}

		// 头部整体收紧：间距 10→6、顶部内边距 8→0，标题/说明字号也降一档，
		// 目标是把「标题 + 模型按钮 + 设置按钮 + 说明 + 本地模型行」这块高度砍掉约三分之一，
		// 一屏里能多看到几条聊天内容（下面的聊天框同时加高，见 logBox）。
		VerticalStackLayout root = new VerticalStackLayout { Spacing = 6, Padding = new Thickness(12, 0, 12, 12) };
		// 红条永远在最上面：初始化/刷新出错的唯一提示位（正常时不占高度）
		if (_errBar != null)
		{
			try
			{
				// 「重试」会再跑一遍这里：先把它从旧布局摘下来，避免同时挂在两棵树上
				if (_errBar.Parent is VerticalStackLayout oldParent && oldParent.Children.Contains(_errBar))
					oldParent.Children.Remove(_errBar);
			}
			catch
			{
			}
			root.Children.Add(_errBar);
		}
		// 顶部小工具条（页面最上面）：把「XY\崩溃日志.txt」直接分享出去，或者一键清空。
		// 闪退后用户第一件事就是找它，所以放在标题上方、右对齐。
		HorizontalStackLayout toolRow = new HorizontalStackLayout { Spacing = 6, HorizontalOptions = LayoutOptions.End };
		// OTA：不重新打包也能换提示词/知识/规则 —— 点一下立刻拉一次远端 ai.json
		Button refreshCfg = new Button
		{
			Text = "⟳ 更新 AI 配置",
			FontSize = 10,
			HeightRequest = 24,
			Padding = new Thickness(8, 0),
			CornerRadius = 7,
			BackgroundColor = Color.FromArgb("#E8F0FF"),
			TextColor = Color.FromArgb("#2F6BFF")
		};
		refreshCfg.Clicked += delegate { RunSafe(RefreshAiConfigAsync, "更新 AI 配置"); };
		toolRow.Children.Add(refreshCfg);
		Button exportLog = new Button
		{
			Text = "📤 导出崩溃日志",
			FontSize = 10,
			HeightRequest = 24,
			Padding = new Thickness(8, 0),
			CornerRadius = 7,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		exportLog.Clicked += delegate { RunSafe(ExportCrashLogAsync, "导出崩溃日志"); };
		Button clearLog = new Button
		{
			Text = "🗑 清空日志",
			FontSize = 10,
			HeightRequest = 24,
			Padding = new Thickness(8, 0),
			CornerRadius = 7,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor
		};
		clearLog.Clicked += delegate { RunSync(ClearCrashLog, "清空日志"); };
		toolRow.Children.Add(exportLog);
		toolRow.Children.Add(clearLog);
		root.Children.Add(toolRow);
		root.Children.Add(_aiModeLabel);

		Label titleLabel = new Label { Text = "🤖 AI 助手", FontSize = 17, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, Margin = new Thickness(0, 2, 0, 0) };
		root.Children.Add(titleLabel);
		root.Children.Add(new Label
		{
			Text = "接入 DeepSeek 后可对话；它能调用本机的「验证公式 / 开奖数据」自己算，再回答你",
			FontSize = 10,
			TextColor = SubColor,
			// 这行说明只占一行（原来换行成两行，白占十几像素），放不下就用省略号
			MaxLines = 1,
			LineBreakMode = LineBreakMode.TailTruncation
		});

		// 本地模型（离线推理）：只有「本地引擎包」链接了 libqf，并且 models 目录里有 >50MB 的 .gguf 才可用
		_localCheck = new CheckBox { IsChecked = false };
		_localState = new Label { FontSize = 10, TextColor = SubColor, VerticalOptions = LayoutOptions.Center };
		HorizontalStackLayout localRow = new HorizontalStackLayout { Spacing = 4, Margin = new Thickness(0, -2, 0, 0) };
		localRow.Children.Add(_localCheck);
		localRow.Children.Add(new Label { Text = "🤖 本地模型（离线）", FontSize = 11, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center });
		localRow.Children.Add(_localState);
		Button reloadLocal = new Button
		{
			Text = "重载",
			FontSize = 10,
			HeightRequest = 22,
			Padding = new Thickness(6, 0),
			CornerRadius = 7,
			BackgroundColor = Color.FromArgb("#EEF2F6"),
			TextColor = TitleColor,
			VerticalOptions = LayoutOptions.Center
		};
		reloadLocal.Clicked += delegate
		{
			RunSync(delegate
			{
				try { NativeLlama.Unload(); } catch { }
				RefreshLocalState();
			}, "重载本地模型");
			RunSafe(() => DisplayAlert("本地模型", LocalStateText(), "好"), "本地模型提示");
		};
		localRow.Children.Add(reloadLocal);
		// 模型切换：不用跑去模型页，这里直接选（列出 models 目录里所有 .gguf）
		Button pickModel = new Button
		{
			Text = "模型 ▾",
			FontSize = 10,
			HeightRequest = 22,
			Padding = new Thickness(6, 0),
			CornerRadius = 7,
			BackgroundColor = Color.FromArgb("#E8F0FF"),
			TextColor = Color.FromArgb("#2F6BFF"),
			VerticalOptions = LayoutOptions.Center
		};
		pickModel.Clicked += async delegate
		{
			try
			{
				await PickLocalModelAsync();
			}
			catch (Exception ex)
			{
				LogSoft(ex, "选本地模型");
				ShowFatal("选本地模型出错：" + ex.Message);
			}
		};
		localRow.Children.Add(pickModel);
		// 默认不勾选：进页面绝不自动加载模型（一进页面就吃掉几百 MB 是最容易被系统杀掉的动作）。
		// 只有用户手动勾选才会走「内存体检 → 加载 → 生成」。
		_localCheck.CheckedChanged += delegate (object s2, CheckedChangedEventArgs e)
		{
			RunSafe(delegate { return OnLocalCheckedAsync(e.Value); }, "勾选本地模型");
		};
		// 实验功能：默认整行隐藏（Preferences ai_local_hidden 默认 true）。
		// 隐藏时下面的 RefreshLocalState/OnAppearing 都不会执行，本页默认不调用任何 NativeLlama 成员。
		bool showLocal = !LocalEntryHidden;
		try { localRow.IsVisible = showLocal; } catch { }
		// 本地模型行已按用户要求去掉
		if (showLocal)
		{
			try
			{
				RefreshLocalState();
			}
			catch (Exception ex)
			{
				LogSoft(ex, "初始化本地状态");
				ShowFatal("本地模型状态检查失败：" + ex.Message);
			}
			WarnLocalExperimental();
			_localWarnedOnBuild = true;
		}

		Border card = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(12)
		};
		Button toggle = new Button
		{
			Text = "⚙️ AI 设置（点开填写 Key）",
			FontSize = 11,
			HeightRequest = 30,
			CornerRadius = 8,
			BackgroundColor = Color.FromArgb("#EEF2F8"),
			TextColor = TitleColor
		};
		card.IsVisible = false;   // 默认收起：一打开满屏输入框太乱
		toggle.Clicked += delegate
		{
			card.IsVisible = !card.IsVisible;
			toggle.Text = card.IsVisible ? "⚙️ 收起设置" : "⚙️ AI 设置（点开填写 Key）";
		};
		savedToggle = toggle;

		VerticalStackLayout form = new VerticalStackLayout { Spacing = 8 };
		form.Children.Add(new Label { Text = "API Key（可留空）", FontSize = 11, TextColor = SubColor });
		Grid keyRow = new Grid { ColumnSpacing = 6 };
		keyRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		keyRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		keyRow.Add(_key, 0, 0);
		Button eye = Btn("👁 显示", false, delegate { _key.IsPassword = !_key.IsPassword; });
		eye.FontSize = 11;
		keyRow.Add(eye, 1, 0);
		form.Children.Add(keyRow);
		form.Children.Add(new Label { Text = "视觉模型（可选，填了能直接发图识别）", FontSize = 11, TextColor = Color.FromArgb("#8A97A5") });
		form.Children.Add(_vKey);
		form.Children.Add(_vModel);
		form.Children.Add(_vBase);
		form.Children.Add(new Label { Text = "服务地址（可换第三方/局域网模型服务）", FontSize = 11, TextColor = SubColor });
		form.Children.Add(_base);
		form.Children.Add(new Label { Text = "模型", FontSize = 11, TextColor = SubColor });
		form.Children.Add(_model);

		Grid btns = new Grid { ColumnSpacing = 8 };
		btns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		btns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		btns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		Button save = Btn("💾 保存 Key", false, delegate
		{
			// Preferences 在 iOS 上也可能抛（沙盒/钥匙串异常），一律兜住
			try
			{
				Microsoft.Maui.Storage.Preferences.Set("ai_key", _key.Text ?? "");
				Microsoft.Maui.Storage.Preferences.Set("ai_model", _model.Text ?? "deepseek-chat");
				Microsoft.Maui.Storage.Preferences.Set("ai_base", _base.Text ?? "https://api.deepseek.com");
				Microsoft.Maui.Storage.Preferences.Set("ai_vkey", _vKey.Text ?? "");
				Microsoft.Maui.Storage.Preferences.Set("ai_vmodel", _vModel.Text ?? "qwen-vl-max");
				Microsoft.Maui.Storage.Preferences.Set("ai_vbase", _vBase.Text ?? "https://dashscope.aliyuncs.com/compatible-mode/v1");
			}
			catch (Exception ex)
			{
				LogSoft(ex, "保存设置");
				ShowFatal("保存设置失败：" + ex.Message);
				return;
			}
			try { QFApp.Services.AiConfig.SaveApiKey(_key.Text ?? ""); } catch { }
			if (savedToggle != null) savedToggle.Text = "⚙️ AI 设置（已保存）";
			UpdateAiModeLabel();
			if (savedCard != null) savedCard.IsVisible = false;
			RunSafe(() => DisplayAlert("已保存", "已保存（" + MaskKey(_key.Text ?? "") + "）\\nKey 只保存在本机。", "好"), "保存提示");
		});
		Button docs = Btn("📚 资料", false, delegate
		{
			RunSafe(() => Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(Modal(new DocPage()))), "打开资料页");
		});
		form.Children.Add(docs);

		// 本地推理是「实验」功能：默认关闭（ai_local_hidden 默认 true），这里只留一个显示开关。
		// 打开开关才会出现「本地模型（离线）」那一行，并且每次打开/勾选都先弹风险提示。
		CheckBox hideLocal = new CheckBox { IsChecked = !LocalEntryHidden, VerticalOptions = LayoutOptions.Center };
		hideLocal.CheckedChanged += delegate (object s2, CheckedChangedEventArgs e)
		{
			bool show = e.Value;
			try { Microsoft.Maui.Storage.Preferences.Set("ai_local_hidden", !show); } catch { }
			try { localRow.IsVisible = show; } catch { }
			try { App.LogNote("本地模型 实验入口 => " + (show ? "打开" : "关闭")); } catch { }
			if (show)
			{
				// 每次打开都先提示：本机跑本地推理可能闪退
				WarnLocalExperimental();
				try { RefreshLocalState(); } catch { }
				return;
			}
			// 关掉：取消勾选并释放句柄，之后本页不再碰本地推理
			try { if (_localCheck != null) _localCheck.IsChecked = false; } catch { }
			try { NativeLlama.Unload(); } catch { }
		};
		HorizontalStackLayout hideRow = new HorizontalStackLayout { Spacing = 4 };
		hideRow.Children.Add(hideLocal);
		hideRow.Children.Add(new Label
		{
			Text = "显示本地模型（实验）",
			FontSize = 11,
			TextColor = SubColor,
			VerticalOptions = LayoutOptions.Center
		});
		// 「显示本地模型（实验）」开关已去掉

		Button web = Btn("🌐 网页版", false, delegate
		{
			RunSafe(() => Microsoft.Maui.ApplicationModel.Launcher.Default.OpenAsync(new Uri("https://chat.deepseek.com")), "打开网页版");
		});
		Button clearKey = Btn("🗑 清除 Key", false, delegate
		{
			try { QFApp.Services.AiConfig.SaveApiKey(""); } catch { }
			try { Microsoft.Maui.Storage.Preferences.Remove("ai_key"); } catch { }
			_key.Text = "";
			UpdateAiModeLabel();
			RunSafe(() => DisplayAlert("已清除", "已回到本地知识模式（未配置 Key）。", "好"), "清除 Key");
		});
		btns.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		btns.Add(clearKey, 3, 0);
		btns.Add(save, 0, 0);
		btns.Add(web, 1, 0);
		Button refresh = Btn("🔄 更新模型", false, delegate { RunSafe(RefreshModelsAsync, "更新模型列表"); });
		btns.Add(refresh, 2, 0);
		form.Children.Add(btns);
		card.Content = form;
		savedCard = card;
		try
		{
			if (Microsoft.Maui.Storage.Preferences.Get("ai_key", "").Length > 0)
			{
				card.IsVisible = false;
				toggle.Text = "⚙️ AI 设置（已填写）";
			}
		}
		catch (Exception ex)
		{
			LogSoft(ex, "读取已保存的 Key");
		}
		root.Children.Add(card);

		// 「模型」入口放在最上面一行（原来折叠在设置里，收起后找不到）：
		// 左边显眼的蓝色「📦 模型」，右边是设置开关；
		// 第二行整行一条「📥 AI 抓数据」——只填「类型 + 网址 + 要抓什么」，其余交给 AI。
		Grid modelRow = new Grid { ColumnSpacing = 8, RowSpacing = 6 };
		modelRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		modelRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		modelRow.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		modelRow.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		Button models = Btn("📦 模型", true, delegate
		{
			RunSafe(() => Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(Modal(new ModelPage()))), "打开模型页");
		});
		models.WidthRequest = 100;
		models.HeightRequest = 30;
		models.FontSize = 12;
		models.VerticalOptions = LayoutOptions.Center;
		Button grabData = new Button
		{
			Text = "📥 AI 抓数据",
			FontSize = 12,
			HeightRequest = 30,
			CornerRadius = 9,
			BackgroundColor = Color.FromArgb("#EAF1FF"),
			TextColor = Color.FromArgb("#1B3A8B"),
			VerticalOptions = LayoutOptions.Center
		};
		grabData.Clicked += delegate
		{
			RunSafe(() => Navigation.PushModalAsync(QFApp.Services.UiPerf.Modal(Modal(new AiGrabPage()))), "打开 AI 抓数据");
		};
		toggle.VerticalOptions = LayoutOptions.Center;
		// 「📦 模型」按钮已按用户要求去掉（本地模型不再提供）
		modelRow.Add(toggle, 1, 0);
		modelRow.Add(grabData, 0, 1);
		Grid.SetColumnSpan(grabData, 2);
		// 插在标题正下方（不写死索引：上面多了工具条，索引会变）
		root.Children.Insert(root.Children.IndexOf(titleLabel) + 1, modelRow);
		// 当前彩种条：主页选哪个彩种就显示哪个；AI 读的也是这个彩种最近 20 期
		RefreshDrawTypeBanner();
		root.Children.Insert(root.Children.IndexOf(titleLabel) + 1, _drawTypeBanner);
		// 当前彩种开奖记录（实时 + 彩色 + 刷新）
		root.Children.Insert(root.Children.IndexOf(_drawTypeBanner) + 1, BuildDrawPanel());

		Border logBox = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 12 },
			Padding = new Thickness(10),
			// 左右留白和标题区 / 底部输入栏保持一致（都是 12），不再一边宽一边窄
			Margin = new Thickness(12, 6, 12, 0)
		};
		// 对话区不再写死高度、也不再套在外层 ScrollView 里
		//（ScrollView 套 ScrollView 正是「停在中间、顶部那条被切一半」的根因），
		// 改由下面 body 的 * 行撑满剩余空间，并自带滚动 + 自动贴底。
		_chatScroll = new ScrollView { Content = _log };
		_chatScroll.Scrolled += delegate
		{
			try
			{
				// 程序自己滚的时候不更新，否则动画中途会被误判成「用户在往上翻」
				if (_scrollPending) return;
				_lastUserScrollUtc = DateTime.UtcNow;   // 用户在手动滑
				_autoScroll = ChatAtBottom();
			}
			catch
			{
			}
		};
		logBox.Content = _chatScroll;
		// 内容高度一变（新增气泡 / 回复变长 / 首次测量完成）就自动贴底
		try
		{
			_log.SizeChanged += delegate { ScrollToLatest(true, false); };
		}
		catch
		{
		}
		// 视口高度变化（键盘弹出/收起、转屏、底部栏抬起）：滚动上限跟着变，
		// 原本在底部就重新贴底，否则最后一条会被挡住/露不出来。
		try
		{
			_chatScroll.SizeChanged += delegate
			{
				try
				{
					if (_autoScroll) ScrollToLatest(false, false);
				}
				catch
				{
				}
			};
		}
		catch
		{
		}

		// 输入框 + 右侧「➤ 发送」按钮：同一行、同一高度（VerticalOptions=Fill 撑满这一行，
		// 行高由左边输入框的 76 决定），所以按钮上下边和输入框完全平齐、文字居中，
		// 不会再出现「按钮偏下、和输入框不在一行」。
		Grid inputRow = new Grid { ColumnSpacing = 8 };
		inputRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		inputRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button sendInline = new Button
		{
			Text = "➤",
			FontSize = 18,
			WidthRequest = 52,
			CornerRadius = 12,
			Padding = new Thickness(0),
			BackgroundColor = Color.FromArgb("#2F6BFF"),
			TextColor = Colors.White,
			VerticalOptions = LayoutOptions.Fill,
			HorizontalOptions = LayoutOptions.Fill
		};
		sendInline.Clicked += delegate { RunSafe(SendAsync, "发送"); };
		inputRow.Add(_input, 0, 0);
		inputRow.Add(sendInline, 1, 0);
		// 固定底部：不放进 ScrollView，键盘弹出时输入框跟着上移，不会被遮
		Border bottomBar = new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E8ECF1"),
			StrokeThickness = 0,
			Padding = new Thickness(12, 6, 12, 10)
		};
		bottomBar.Content = inputRow;
		_bottomBar = bottomBar;

		Grid attachRow = new Grid { ColumnSpacing = 8 };
		attachRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		attachRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		attachRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		attachRow.Add(Btn("📎 文件", false, delegate { RunSafe(AttachFileAsync, "选文件"); }), 0, 0);
		attachRow.Add(Btn("🖼 图片", false, delegate { RunSafe(PickImageAsync, "选图片"); }), 1, 0);
		attachRow.Add(Btn("📤 分享", false, delegate { RunSafe(ShareLastAsync, "分享"); }), 2, 0);
		root.Children.Add(attachRow);

		// 用户要求：去掉「存脚本」和「Pythonista」两行按钮，把空间留给对话区

		Grid sendRow = new Grid { ColumnSpacing = 8 };
		sendRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		sendRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		sendRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Button send = Btn("发送", true, delegate { RunSafe(SendAsync, "发送"); });
		Button clear = Btn("清空对话", false, delegate
		{
			RunSync(delegate
			{
				_api.Clear();
				_log.Children.Clear();
				_input.Text = "";
			}, "清空对话");
		});
		sendRow.Add(send, 0, 0);
		sendRow.Add(clear, 1, 0);
		sendRow.Add(_busy, 2, 0);
		root.Children.Add(sendRow);

		// 顶部控制区（标题 / 模型 / 设置 / 附件按钮）：控制项多时可在自己内部滚动，
		// 高度最多占屏幕的一部分，剩下的高度全部留给对话区。
		_headerScroll = new ScrollView { Content = root };
		_headerScroll.HeightRequest = HeaderMaxHeight();
		try
		{
			root.SizeChanged += delegate
			{
				try
				{
					double want = root.Height;
					if (want > 0) _headerScroll.HeightRequest = Math.Min(want, HeaderMaxHeight());
				}
				catch
				{
				}
			};
		}
		catch
		{
		}

		Grid body = new Grid { RowSpacing = 0 };
		body.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });                        // 顶部控制区（按其高度）
		body.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });   // 对话区：占满剩余
		body.Add(_headerScroll, 0, 0);
		body.Add(logBox, 0, 1);

		Grid page = new Grid { RowSpacing = 0 };
		page.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
		page.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
		page.Add(body, 0, 0);
		page.Add(bottomBar, 0, 1);   // 参数是 (列, 行)：写成 (1,0) 会跑到右边那一列去
		Content = page;

		// 面包屑：如果闪退时日志停在「OnAppearing 完成」但没有「Loaded」，
		// 说明是 iOS 首次布局/渲染时被系统杀掉的（watchdog / 内存），不是托管异常。
		try
		{
			this.Loaded += delegate
			{
				try { App.LogNote("AI页 Loaded（界面渲染完成）"); } catch { }
				try { ScrollToLatest(false, false); } catch { }
			};
		}
		catch
		{
		}

		try
		{
			_key.Text = QFApp.Services.AiConfig.SavedKey;
			_model.Text = Microsoft.Maui.Storage.Preferences.Get("ai_model", "deepseek-chat");
			_base.Text = Microsoft.Maui.Storage.Preferences.Get("ai_base", "https://api.deepseek.com");
			_vKey.Text = Microsoft.Maui.Storage.Preferences.Get("ai_vkey", "");
			_vModel.Text = Microsoft.Maui.Storage.Preferences.Get("ai_vmodel", "qwen-vl-max");
			_vBase.Text = Microsoft.Maui.Storage.Preferences.Get("ai_vbase", "https://dashscope.aliyuncs.com/compatible-mode/v1");
		}
		catch (Exception ex)
		{
			LogSoft(ex, "读取设置");
			ShowFatal("读取 AI 设置失败（可以手动重填）：" + ex.Message);
		}
		try { UpdateAiModeLabel(); } catch { }
		try { LoadHistory(); } catch (Exception ex) { LogSoft(ex, "恢复聊天记录"); }
		if (_history.Count == 0)
		{
			try
			{
				AddBubble("assistant", "你好，我是AI数据大师的 AI 助手，懂本 App 的窗口/期次/公式/方案术语。填了 DeepSeek API Key 就能对话；要算公式、看最新开奖，直接说，我会在本机算完再回答。");
			}
			catch (Exception ex)
			{
				LogSoft(ex, "欢迎语");
			}
		}
	}


	/// <summary>记一条日志（面包屑 + 完整堆栈），本身永不抛。</summary>
	/// <summary>Key 掩码：前 3 + **** + 后 4。</summary>
	private static string MaskKey(string key)
	{
		key = (key ?? "").Trim();
		if (key.Length == 0) return "（空）";
		if (key.Length <= 8) return key.Substring(0, Math.Min(3, key.Length)) + "****";
		return key.Substring(0, 3) + "****" + key.Substring(key.Length - 4);
	}

	private void UpdateAiModeLabel()
	{
		try
		{
			string k = (_key.Text ?? "").Trim();
			if (k.Length == 0) k = QFApp.Services.AiConfig.SavedKey;
			_aiModeLabel.Text = k.Length > 0
				? ("远端模型模式（Key 已保存 " + MaskKey(k) + "）")
				: "本地知识模式（未配置 Key）";
			_aiModeLabel.TextColor = k.Length > 0 ? Color.FromArgb("#2E9E7B") : SubColor;
		}
		catch { }
	}

	private static void LogSoft(Exception ex, string what)
	{
		try { App.LogNote("AI页 " + what + " 失败"); } catch { }
		try { App.LogCrash(ex); } catch { }
	}

	/// <summary>
	/// 跑一个异步操作并兜住所有异常：原来页面上到处是 `_ = SendAsync();` 这种「发射后不管」，
	/// 一旦里面抛在 try 之外，就变成未观察异常（iOS 上可能直接杀进程）。必须全部走这里。
	/// </summary>
	private void RunSafe(Func<Task> work, string what)
	{
		_ = RunSafeAsync(work, what);
	}

	private async Task RunSafeAsync(Func<Task> work, string what)
	{
		try
		{
			if (work != null) await work();
		}
		catch (Exception ex)
		{
			LogSoft(ex, what);
			ShowError("AI 页出错：" + what + "失败 —— " + ex.Message);
			try
			{
				AddBubble("assistant", "「" + what + "」出错（已记录到 XY\\崩溃日志.txt）：" + ex.Message);
			}
			catch
			{
			}
		}
	}

	/// <summary>同步动作的兜底包装（同步事件处理器用）。</summary>
	private void RunSync(Action work, string what)
	{
		try
		{
			if (work != null) work();
		}
		catch (Exception ex)
		{
			LogSoft(ex, what);
			ShowError("AI 页出错：" + what + "失败 —— " + ex.Message);
		}
	}

	/// <summary>在页面顶部显示一行红字（初始化失败时用，统一前缀）。</summary>
	private void ShowFatal(string msg)
	{
		ShowError("AI 页初始化失败：" + msg);
	}

	/// <summary>在页面顶部显示一行红字（运行期出错时不加「初始化」前缀）；没有红条时静默忽略（日志里一定有）。</summary>
	private void ShowError(string msg)
	{
		try
		{
			if (_errBar == null) return;
			_errBar.Text = msg ?? "";
			_errBar.IsVisible = true;
		}
		catch
		{
		}
	}

	/// <summary>整页构建失败时用的兜底页：红色原因 + 日志路径 + 返回/重试，不做任何 IO。</summary>
	private View FailView(Exception ex)
	{
		VerticalStackLayout box = new VerticalStackLayout { Spacing = 10, Padding = new Thickness(10, 10) };
		box.Children.Add(new Label
		{
			Text = "AI 页初始化失败：" + (ex != null ? ex.Message : "未知错误"),
			TextColor = Color.FromArgb("#D93025"),
			FontSize = 13,
			LineBreakMode = LineBreakMode.WordWrap
		});
		box.Children.Add(new Label
		{
			Text = "原因已写进 XY\\崩溃日志.txt（「文件」App 里能看到）。"
				+ "这一页只是兜底：AI 的其它功能不受影响，可以点「重试」或「返回首页」。",
			TextColor = SubColor,
			FontSize = 11,
			LineBreakMode = LineBreakMode.WordWrap
		});
		HorizontalStackLayout row = new HorizontalStackLayout { Spacing = 8 };
		Button retry = Btn("重试", false, delegate
		{
			try
			{
				BuildPage();
			}
			catch (Exception ex2)
			{
				LogSoft(ex2, "重试构建");
				ShowFatal(ex2.Message);
			}
		});
		Button home = Btn("返回首页", true, delegate
		{
			try
			{
				TabbedPage tabs = this.Parent?.Parent as TabbedPage ?? this.Parent as TabbedPage;
				if (tabs != null && tabs.Children.Count > 0) tabs.CurrentPage = tabs.Children[0];
			}
			catch
			{
			}
		});
		row.Children.Add(retry);
		row.Children.Add(home);
		box.Children.Add(row);
		return new ScrollView { Content = box };
	}

	// ---------------- 对话区自动滚到最新 ----------------

	/// <summary>
	/// 对话区当前是否在（接近）底部。只有在这里才允许自动上拉；
	/// 用户手动往上翻看历史时它为 false，新消息进来不会把页面拽回底部。
	/// </summary>
	private bool ChatAtBottom()
	{
		try
		{
			if (_chatScroll == null) return true;
			double contentH = ContentHeightOfChat();
			double viewH = _chatScroll.Height;
			if (contentH <= 0 || viewH <= 0) return true;   // 还没布局完，按「可以自动滚」处理
			// 阈值取小一点（16）：只要用户确实滑到底（哪怕差几像素），就算「在底部」，
			// 之后新消息继续自动跟随；反过来也不会在半屏外就抢位置。
			return _chatScroll.ScrollY + viewH >= contentH - 16;
		}
		catch
		{
			return true;
		}
	}

	/// <summary>对话内容的总高度：优先用 ScrollView.ContentSize，布局刚变时用 _log.Height 兜底。</summary>
	private double ContentHeightOfChat()
	{
		try
		{
			double h = _chatScroll != null ? _chatScroll.ContentSize.Height : 0;
			double logH = _log != null ? _log.Height : 0;
			if (logH > h) h = logH;
			return h;
		}
		catch
		{
			return 0;
		}
	}

	/// <summary>顶部控制区最多多高：小屏上也不能把对话区挤没（留 ~六成给对话）。</summary>
	private static double HeaderMaxHeight()
	{
		try
		{
			DisplayInfo info = DeviceDisplay.MainDisplayInfo;
			double h = info.Height / (info.Density > 0 ? info.Density : 1);
			if (h < 400) h = 400;
			double cap = h * 0.44;
			if (cap < 200) cap = 200;
			if (cap > 360) cap = 360;
			return cap;
		}
		catch
		{
			return 240;
		}
	}

	/// <summary>
	/// 滚到最新一条。触发点见 OnAppearing / _log.SizeChanged / AddBubble / 键盘弹出。
	/// 关键点：不在这一帧直接滚——布局还没完成时 ContentSize 是 0，滚了也到不了底；
	/// 所以推到下一帧、延时后再滚，并在末尾补一次（多行文本/图片测量完高度会变）。
	/// force=true 忽略「用户正在上翻」的限制（首次进页面用）。
	/// </summary>
	private void ScrollToLatest(bool animated, bool force)
	{
		if (!force && !_autoScroll) return;
		if (_scrollPending) return;
		_scrollPending = true;
		try
		{
			var disp = Dispatcher;
			if (disp == null)
			{
				_scrollPending = false;
				return;
			}
			disp.Dispatch(async delegate
			{
				try
				{
					await Task.Delay(40);                       // 让这一帧的测量/布局落定
					await ScrollToLatestCoreAsync(animated, force);
					await Task.Delay(180);                      // 文本自动增高往往晚一帧
					await ScrollToLatestCoreAsync(false, force); // 末尾补一次，保证真的在底部
				}
				catch (Exception ex)
				{
					LogSoft(ex, "滚动到最新");
				}
				finally
				{
					_scrollPending = false;
					// 按「滚完之后实际停在哪」重算一次：真到底了就允许继续自动跟随；
					// 若用户在这期间抢着往上拖，就记成 false，之后不再抢他的位置。
					try { _autoScroll = ChatAtBottom(); } catch { }
				}
			});
		}
		catch (Exception ex)
		{
			_scrollPending = false;
			LogSoft(ex, "滚动到最新(派发)");
		}
	}

	/// <summary>真正执行滚动的部分（多次调用无害：已经在底部就跳过）。</summary>
	/// <remarks>
	/// 不再只靠 `ContentSize.Height - Height` 算目标：内容刚变长时 ContentSize 可能还是上一帧的，
	/// 会少滚一截（表现就是「滑不到最底部」）。这里改成：
	/// ① 先按「最后一条气泡」的布局坐标滚（ScrollToPosition.End，元素坐标是当帧的，不依赖 ContentSize）；
	/// ② 再按坐标比对一次，没到底就补滚（最多 3 次），每次重新读尺寸；
	/// ③ 用户刚手动滑过（700ms 内）就不抢，避免和手指打架把列表卡在半路。
	/// </remarks>
	private async Task ScrollToLatestCoreAsync(bool animated, bool force)
	{
		try
		{
			if (_chatScroll == null) return;
			if (!force)
			{
				if (!_autoScroll) return;   // 用户上翻看历史了，绝不抢
				// 刚手动滑过、而且现在不在最底部（还在拖/停在半路）：不抢，免得跟手指打架。
				// 注意：如果用户已经滑到底，这里放行——这样「滑到底后发新消息」仍会自动跟随。
				if (UserScrolledRecently() && !AtVeryBottom()) return;
			}
			await ScrollToTailAsync(animated);
			await NudgeToTailAsync();
		}
		catch (Exception ex)
		{
			LogSoft(ex, "滚动到最新(执行)");
		}
	}

	/// <summary>用户是否刚刚手动滑过（700ms 内）。</summary>
	private bool UserScrolledRecently()
	{
		try
		{
			return DateTime.UtcNow - _lastUserScrollUtc < TimeSpan.FromMilliseconds(700);
		}
		catch
		{
			return false;
		}
	}

	/// <summary>是否已经贴在真正的最底部（2px 容差，比 ChatAtBottom 严格）。</summary>
	private bool AtVeryBottom()
	{
		try
		{
			if (_chatScroll == null) return true;
			double contentH = ContentHeightOfChat();
			double viewH = _chatScroll.Height;
			if (contentH <= 0 || viewH <= 0) return true;
			return _chatScroll.ScrollY >= contentH - viewH - 2;
		}
		catch
		{
			return true;
		}
	}

	/// <summary>滚到最后一条气泡（没有气泡就回顶部）。</summary>
	private async Task ScrollToTailAsync(bool animated)
	{
		try
		{
			View last = LastLogChild();
			if (last != null)
			{
				try
				{
					await _chatScroll.ScrollToAsync(last, ScrollToPosition.End, animated);
					return;
				}
				catch
				{
					// 元素不在滚动内容里等情况：退回坐标滚
				}
			}
			await _chatScroll.ScrollToAsync(0, 0, animated);
		}
		catch (Exception ex)
		{
			LogSoft(ex, "滚动到最后一条");
		}
	}

	/// <summary>补滚到真正的底部：按当前尺寸反复校正（尺寸会晚一帧，所以循环几次）。</summary>
	private async Task NudgeToTailAsync()
	{
		for (int i = 0; i < 3; i++)
		{
			try
			{
				double contentH = ContentHeightOfChat();
				double viewH = _chatScroll.Height;
				if (contentH <= 0 || viewH <= 0) return;
				double max = Math.Max(0, contentH - viewH);
				if (_chatScroll.ScrollY >= max - 1) return;   // 真的到底了
				await _chatScroll.ScrollToAsync(0, max, false);
				if (i < 2) await Task.Delay(60);
			}
			catch (Exception ex)
			{
				LogSoft(ex, "补滚到最底部");
				return;
			}
		}
	}

	/// <summary>对话区最后一条气泡（用来算「滚到最底部」的位置）。</summary>
	private View LastLogChild()
	{
		try
		{
			if (_log == null) return null;
			int n = _log.Children.Count;
			if (n <= 0) return null;
			return _log.Children[n - 1] as View;
		}
		catch
		{
			return null;
		}
	}

	private string _lastReply = "";

	private static Button Btn(string text, bool primary, EventHandler click)
	{
		Button b = new Button
		{
			Text = text,
			FontSize = 12,
			HeightRequest = 36,
			CornerRadius = 10,
			BackgroundColor = primary ? Color.FromArgb("#2F6BFF") : Color.FromArgb("#EEF2F6"),
			TextColor = primary ? Colors.White : TitleColor
		};
		b.Clicked += click;
		return b;
	}

	private void AddBubble(string role, string text)
	{
		try
		{
			AddBubbleCore(role, text);
		}
		catch (Exception ex)
		{
			// 画气泡失败（控件已释放 / 内存紧张）不能连累调用方
			LogSoft(ex, "添加气泡");
		}
	}

	private void AddBubbleCore(string role, string text)
	{
		bool user = role == "user";
		Border b = new Border
		{
			BackgroundColor = user ? Color.FromArgb("#E8F0FF") : Color.FromArgb("#F7F9FC"),
			Stroke = Color.FromArgb("#E3E9F2"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 10 },
			Padding = new Thickness(10, 8),
			HorizontalOptions = user ? LayoutOptions.End : LayoutOptions.Start
		};
		// 气泡正文用 Label，不再用 Editor(AutoSize=TextChanges)：
		// iOS 上 Editor 的 AutoSize 在 ScrollView + VerticalStackLayout 里测量会过期（内容变长但
		// DesiredSize/ContentSize 不跟着变），表现就是「滚不到最底部、最后几条显示不全」。
		// Label 的高度测量是可靠的；复制整条消息靠下面那个 TapGesture，功能没丢。
		b.Content = new Label
		{
			Text = text ?? "",
			FontSize = 13,
			TextColor = TitleColor,
			LineBreakMode = LineBreakMode.WordWrap,
			HorizontalOptions = LayoutOptions.Fill
		};
		// 点一下气泡 = 复制这条消息
		try
		{
			TapGestureRecognizer tap = new TapGestureRecognizer();
			string copyText = text ?? "";
			tap.Tapped += async delegate
			{
				try
				{
					await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(copyText);
					_input.Placeholder = "✓ 已复制这条消息";
				}
				catch
				{
				}
			};
			b.GestureRecognizers.Add(tap);
		}
		catch
		{
		}
		_log.Children.Add(b);
		AddHistory(role, text);
		ScrollToLatest(true, false);   // 新消息进来：贴底（用户正在上翻时不抢）
	}

	/// <summary>聊天记录文件（闪退/重开都能恢复）。</summary>
	private static string HistoryFile
	{
		get
		{
			string dir = Microsoft.Maui.Storage.FileSystem.AppDataDirectory;
			System.IO.Directory.CreateDirectory(dir);
			return System.IO.Path.Combine(dir, "ai_chat.json");
		}
	}

	private readonly List<string[]> _history = new();

	/// <summary>把当前对话写盘。</summary>
	private void SaveHistory()
	{
		try
		{
			System.IO.File.WriteAllText(HistoryFile, System.Text.Json.JsonSerializer.Serialize(_history));
		}
		catch (Exception ex)
		{
			LogSoft(ex, "保存聊天记录");
		}
	}

	/// <summary>启动时恢复上次对话。</summary>
	/// <remarks>
	/// 防闪退要点：历史文件是只增不减的，几百条的时候一次画几百个「自增高 Editor」，
	/// iOS 首次布局会慢到被系统 watchdog 杀掉（表现就是「一进 AI 页闪退」，而且没有托管异常）。
	/// 所以：全部读进内存（提示词用），但界面上只画最近 MaxRestoreBubbles 条。
	/// </remarks>
	private void LoadHistory()
	{
		try
		{
			if (_history.Count > 0) return;   // 重试构建时不要重复加载
			if (!System.IO.File.Exists(HistoryFile)) return;
			string json = System.IO.File.ReadAllText(HistoryFile);
			if (string.IsNullOrWhiteSpace(json)) return;
			List<string[]> saved = System.Text.Json.JsonSerializer.Deserialize<List<string[]>>(json);
			if (saved == null || saved.Count == 0) return;
			foreach (string[] it in saved)
			{
				if (it == null || it.Length < 2) continue;
				_history.Add(it);
			}
			while (_history.Count > MaxHistoryEntries) _history.RemoveAt(0);
			int from = Math.Max(0, _history.Count - MaxRestoreBubbles);
			if (from > 0)
			{
				try { AddBubbleNoSave("assistant", "（更早的 " + from + " 条对话没有展开，只显示最近 " + MaxRestoreBubbles + " 条）"); } catch { }
			}
			for (int i = from; i < _history.Count; i++)
			{
				try
				{
					AddBubbleNoSave(_history[i][0], _history[i][1]);
				}
				catch (Exception ex)
				{
					// 单条画不出来就跳过，不能整页崩
					LogSoft(ex, "恢复第 " + i + " 条记录");
				}
			}
		}
		catch (Exception ex)
		{
			LogSoft(ex, "恢复聊天记录");
			ShowFatal("历史对话读取失败（已跳过，不影响使用）：" + ex.Message);
		}
	}

	/// <summary>只画气泡、不再写盘（恢复历史时用，避免重复保存）。</summary>
	private void AddBubbleNoSave(string role, string text)
	{
		bool user = role == "user";
		Border b = new Border
		{
			BackgroundColor = user ? Color.FromArgb("#E8F0FF") : Color.FromArgb("#F7F9FC"),
			Stroke = Color.FromArgb("#E3E9F2"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 10 },
			Padding = new Thickness(10, 8),
			HorizontalOptions = user ? LayoutOptions.End : LayoutOptions.Start
		};
		// 同上：Label 测量可靠，恢复历史后内容高度才是真的（否则手动滚不到底）
		b.Content = new Label
		{
			Text = text ?? "",
			FontSize = 13,
			TextColor = TitleColor,
			LineBreakMode = LineBreakMode.WordWrap,
			HorizontalOptions = LayoutOptions.Fill
		};
		_log.Children.Add(b);
	}

	/// <summary>「文件」里可见的 nq 指令目录。</summary>
	private static string NqDir
	{
		get
		{
			// nq 指令目录按用户要求放在 XY 里（和开奖数据、方案同处一级）
			string dir = System.IO.Path.Combine(Services.XyDirs.Root, "nq指令");
			try { System.IO.Directory.CreateDirectory(dir); } catch { }
			return dir;
		}
	}

	/// <summary>把 nq指令 目录里的文件读成一段提示，供 AI 选用。</summary>
	private static string NqCatalog()
	{
		try
		{
			if (!System.IO.Directory.Exists(NqDir)) return "";
			string[] files = System.IO.Directory.GetFiles(NqDir);
			if (files.Length == 0) return "";
			System.Text.StringBuilder sb = new();
			sb.Append("可用的 nq 指令文件（用户消息写「/nq 文件名」就能执行）：\n");
			int n = 0;
			foreach (string f in files)
			{
				if (n >= 30) break;
				sb.Append("- ").Append(System.IO.Path.GetFileName(f)).Append('\n');
				n++;
			}
			return sb.ToString();
		}
		catch
		{
			return "";
		}
	}

	/// <summary>从别的页面（如抓取源页）带一句需求跳到 AI 助手，自动发出，方便继续多轮聊。</summary>
	public void OpenWithPrompt(string prompt)
	{
		try
		{
			_input.Text = prompt ?? "";
			_ = SendAsync();
		}
		catch { }
	}

	private async Task SendAsync()
	{
		try { RefreshDrawTypeBanner(); } catch { }   // 发送前再同步一次当前彩种
		try { await RefreshDrawPanelAsync(false, true); } catch { }
		try
		{
			await SendCoreAsync();
		}
		catch (Exception ex)
		{
			// 发送链路上任何没被兜住的异常（含 async void 事件处理器里抛出来的）都在这里终结，不再杀进程
			LogSoft(ex, "发送");
			ShowError("AI 页出错：发送失败 —— " + ex.Message);
			try
			{
				AddBubble("assistant", "发送出错（已写日志）：" + ex.Message);
			}
			catch
			{
			}
		}
		finally
		{
			try
			{
				_busy.IsRunning = false;
				_busy.IsVisible = false;
			}
			catch
			{
			}
		}
	}

	/// <summary>发送的实际逻辑（外层 SendAsync 兜异常）。</summary>
	/// <summary>从页面/输入文字识别类型：平特一肖 > 平特肖 > 原名 > 一肖。</summary>
	private static string GuessKind(string text, string fallback)
	{
		string s = text ?? "";
		if (s.Contains("平特一肖")) return "平特一肖";
		if (s.Contains("平特肖")) return "平特肖";
		return string.IsNullOrEmpty(fallback) ? "一肖" : fallback;
	}

	/// <summary>一句话抓取：输入含 URL' + 平特一肖/抓这个/六六风起 → 套已跑通的规则直接抓，并收藏本次配置。</summary>
	private async System.Threading.Tasks.Task<bool> TryOneLineGrabAsync(string text)
	{
		if (string.IsNullOrEmpty(text)) return false;
		Match um = Regex.Match(text, @"https?://[^\s，。]+");
		if (!um.Success) return false;
		bool intent = text.Contains("平特一肖") || text.Contains("抓这个") || text.Contains("抓一次") || text.Contains("六六风起");
		if (!intent) return false;
		string url = um.Value.Trim();
		string rid = url.Contains("ar_list") ? "aa5705755-list" : "aa5705755-rungou";
		ScrapeRule rule = ScrapeRuleStore.Load().FirstOrDefault(x => x != null && x.Id == rid);
		if (rule == null) { AddBubble("assistant", "找不到内置规则 " + rid); return true; }
		rule.Url = url;
		int period = 347;
		try
		{
			// 用户要求：AI 窗口接上当前彩种 —— 抓取期号也按当前彩种最新一期 + 1
			if (DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
			for (int i = DrawStore.Rows.Count - 1; i >= 0; i--)
			{
				Draw d = DrawStore.Rows[i];
				if (d != null && d.Balls != null && d.Balls.Length >= 7) { period = d.Period + 1; break; }
			}
		}
		catch { }
		AddBubble("assistant", "一句话抓取：类型 一肖，目标期 " + period + "，规则 " + rid + "，开始抓取…");
		SourceResult sr = await SourceScraper.TestAsync(rule, null, System.Threading.CancellationToken.None);
		List<string> lines = new List<string>();
		foreach (StatRow row in sr.Rows)
		{
			if (row.Period != period) continue;
			lines.Add(row.Source + " " + row.Value);
		}
		string last = "";
		Match lm = Regex.Match(sr.ChainNote ?? "", @"最后一条\s*([^/]+)");
		if (lm.Success) last = lm.Groups[1].Value.Trim();
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		sb.AppendLine("抓取结果（" + (url.Contains("ar_list") ? "列表分页" : "下一篇链式") + "）：");
		foreach (string line in lines) sb.AppendLine(line);
		sb.AppendLine("共 " + lines.Count + " 条，" + period + " 期命中 " + lines.Count + " 条" + (last.Length > 0 ? "，最后一条 " + last : ""));
		if (!string.IsNullOrEmpty(sr.Error)) sb.AppendLine("失败：" + sr.Error);
		AddBubble("assistant", sb.ToString());
		// 收藏本次配置（XY\抓取规则.json），下次「按上次的抓一次」复用
		try
		{
			ScrapeRuleOta.Apply(new List<OtaScrapeRule>
			{
				new OtaScrapeRule { Id = "fav-" + rid, Kind = GuessKind(text + " " + url, rule.Kind), ListUrl = url, ListRegex = rule.ListPattern, BodyRegex = rule.ItemPattern, Note = "收藏：" + (url.Contains("ar_list") ? "列表分页" : "下一篇") + " 至六六风起" }
			}, 2);
		}
		catch { }
		return true;
	}

	private async Task SendCoreAsync()
	{
		string text = (_input.Text ?? "").Trim();
		if (text.Length == 0) return;
		string key = (_key.Text ?? "").Trim();
		_input.Text = "";
		try { if (await TryOneLineGrabAsync(text)) return; } catch (Exception ex) { AddBubble("assistant", "一句话抓取失败：" + ex.Message); return; }
		_input.Text = "";

		// 用户贴的是 nq 脚本：记下来，后面上下文里带上（模型要按 nq 语义逐行解释，不能当自然语言猜）
		try { if (NqEngine.Looks(text)) AiKnowledge.NoteNq(text, AiKnowledge.LastNqResult); } catch { }

		// /nq 指令：不联网，直接在本机算
		if (text.StartsWith("/nq", StringComparison.OrdinalIgnoreCase))
		{
			string nqText = text.Substring(3).Trim();
			if (nqText.Length == 0)
			{
				string cat = NqCatalog();
				nqText = cat.Length > 0 ? "帮助\n\n" + cat : "帮助";
			}
			else
			{
				// 若是一个文件名，就读出里面的指令来执行
				try
				{
					string guess = System.IO.Path.Combine(NqDir, nqText);
					if (!System.IO.File.Exists(guess)) guess = System.IO.Path.Combine(NqDir, nqText + ".txt");
					if (System.IO.File.Exists(guess))
						nqText = System.IO.File.ReadAllText(guess).Trim();
				}
				catch
				{
				}
			}
			_busy.IsVisible = true;
			_busy.IsRunning = true;
			try
			{
				string r = await NqEngine.RunAsync(nqText);
				AiKnowledge.NoteNq(nqText, r);
				AddBubble("assistant", "🛠 nq 执行结果\n" + (string.IsNullOrEmpty(r) ? "（没有输出）" : r));
			}
			catch (Exception ex)
			{
				AddBubble("assistant", "nq 执行失败：" + ex.Message);
			}
			finally
			{
				_busy.IsRunning = false;
				_busy.IsVisible = false;
			}
			return;
		}

		// 勾了「本地模型」：完全离线推理，不走联网 API
		if (_localCheck != null && _localCheck.IsChecked == true)
		{
			// 「你是谁」这类问题不让小模型自己编：直接给固定答案（1.5B 只会照着语料瞎认爹）
			if (IsIdentityQuestion(text))
			{
				string canned = "我是「AI数据大师」App 里的助手，跑在你手机本地的轻量模型上，"
					+ "能陪你聊、也能结合 App 里的开奖数据和公式结果做统计解释。\n"
					+ "离线可用，不联网也能答；复杂的公式运算请用上面的「验证 / 计算」功能。";
				AddBubble("user", text);
				AddBubble("assistant", canned);
				AddHistory("user", text);
				AddHistory("assistant", canned);
				return;
			}
			if (!NativeLlama.IsAvailable)
			{
				AddBubble("assistant", "本地模型还没就绪：" + LocalStateText()
					+ "\n\n· 现在装的是普通包（没链推理引擎）→ 需要「本地引擎包」\n"
					+ "· 引擎已就绪的话，去「📦 模型」下载或导入一个 >50MB 的 .gguf");
				return;
			}
			await RunLocalAsync(text);
			return;
		}

		// 先检索本机资料（喂资料）：命中就拼进上下文
		string docCtx = DocStore.Context(text, 3, 1800);

		// 再问本地知识库：不填 Key 也能回答规则类问题
		string local = LocalAi.TryAnswer(text);
		if (local != null)
		{
			AddBubble("assistant", local);
			return;
		}
		if (key.Length == 0)
		{
			if (docCtx.Length > 0)
			{
				AddBubble("assistant", "📚 从你的资料里找到这些相关内容（未联网）：\n\n" + docCtx);
				return;
			}
			// 关键词表来自 XY\AI配置.json（OTA 可更新），用来判断「这问题是不是本领域的」：
			// 命中就给一句更具体的引导，不命中才用原来的通用提示。
			List<string> hit = AiKnowledge.KeywordHit(text);
			if (hit.Count > 0)
			{
				AddBubble("assistant", "这是本领域的问题（命中关键词：" + string.Join("、", hit.ToArray())
					+ "），但本机知识库没有现成答案（当前 AI 配置 v" + AiConfig.CurrentVersion + "）。\n"
					+ "· 填 API Key 后联网问更准；\n"
					+ "· 提示词/抓取规则更新过的话，点右上角「⟳ 更新 AI 配置」再试。");
				return;
			}
			AddBubble("assistant", "这个问题本地知识库没有覆盖。可以：\n" +
				"· 填 API Key 后联网问；\n" +
				"· 或换个问法，比如「尾数类为什么变单特」「次数为什么乱序」「和逍遥不一致怎么查」。");
			return;
		}

		if (docCtx.Length > 0)
		{
			_api.Add(new JsonObject
			{
				["role"] = "system",
				["content"] = "以下是用户本机的资料摘录，回答时优先参考（不要编造资料里没有的内容）：\n\n" + docCtx
			});
		}

		// 每次都重新取一份 App 实时上下文（当前页面/方案/期次/最近结果/最新开奖/nq），
		// 单独作为一条 system 消息放在对话后面，不写进 _api 历史，免得越滚越长
		_ctxBlock = "";
		try { _ctxBlock = AiKnowledge.ContextMessage(await BuildContextAsync()); } catch { _ctxBlock = ""; }

		_api.Add(new JsonObject { ["role"] = "user", ["content"] = text });
		_busy.IsVisible = true;
		_busy.IsRunning = true;
		try
		{
			string raw = await ChatAsync(key);
			bool empty = string.IsNullOrWhiteSpace(raw);
			if (empty)
			{
				// 返回空不要假装回答：按原有兜底提示，并给一次可操作建议
				raw = "（模型这次返回为空，没拿到内容）\n"
					+ "可以：· 换个问法再问一次；· 要算具体数据就把公式/期数写清楚；· 检查 API Key 与模型名。";
			}
			AddBubble("assistant", raw);
			if (!empty)
			{
				_lastReply = raw;
				_api.Add(new JsonObject { ["role"] = "assistant", ["content"] = raw });
			}
		}
		catch (Exception ex)
		{
			AddBubble("assistant", "请求失败：" + ex.Message);
		}
		finally
		{
			_busy.IsRunning = false;
			_busy.IsVisible = false;
		}
	}

	/// <summary>一轮对话；模型要调用工具就本地执行，把结果喂回去，最多 3 轮。</summary>
	/// <summary>
	/// 系统提示词：内容全部在 Services\AiKnowledge.cs（便于维护/自检），
	/// 这里只负责取出来 —— 页面里不再塞几千字。
	/// </summary>
	private static string SysPrompt()
	{
		string baseP = AiKnowledge.Prompt();
		string tools = "\n【本机工具：可直接调用，不要只给步骤、不要叫用户去别的窗口】\n"
			+ "· 抓取源：list_sources 看现有类型/来源（含内置/已改/禁用）；ai_make_source 会调用抓取 AI 自动抓网页→生成多条正则→逐条测试→测通后直接保存；**改/替换已有来源的规则时，ai_make_source 带 replace=来源Id或名称（或 save_source_rule 自己写正则），测通后自动替换原规则并立即生效，不要让用户去抓取页手动改**（用户说“把这个网址加到某类型/帮我抓这个站/把 XX 的规则改成…”就直接用；**抓到的 value 必须是具体号码/生肖/内容，绝不能是期号，抓到期号会被判失败**）；scrape_kind 抓某类型并返回统计。\n"
			+ "· 计算：list_functions 看可用功能名；run_function 直接运行查询/验证/批量/号码统计/分组提取等功能；run_nq 跑 nq 脚本；verify_formulas 验证公式；draw_data 看开奖；refresh_draws 更新开奖。\n"
			+ "· 保存：save_formula_library 把公式存进公式库。\n"
			+ "· 流程：先 web_fetch 看网页内容；需要抓取就直接 ai_make_source 并等测试结果；需要计算就直接 run_function；完成后告诉用户做了什么、结果是什么。";
		return baseP + tools;
	}

	// ------------------------------------------------------------------ 当前上下文（每次发送前重建）

	/// <summary>
	/// 取一份 App 实时上下文：当前页面（看的是哪个窗口）/ 当前方案 / 基准期+目标期 /
	/// 最近一次结果前 10 行 / 开奖库最新一期 / 最近 nq 脚本与结果。
	/// 全部从现有对象读，取不到就不填（JSON 里是 null）。
	/// </summary>
	private async Task<AiKnowledge.ContextInfo> BuildContextAsync()
	{
		AiKnowledge.ContextInfo c = new AiKnowledge.ContextInfo();

		try { c.Page = CurrentPageName(); } catch { }

		// 开奖库：按当前彩种装载（切过彩种也不会拿到旧数据）
		try
		{
			if (DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
			else await DrawStore.LoadAsync(false);
		}
		catch
		{
		}
		try { c.DrawType = DrawRepo.Cur != null ? DrawRepo.Cur.Name : null; } catch { }

		try
		{
			Draw latest = DrawStore.Latest(DrawStore.Rows);
			if (latest != null)
			{
				string y = (latest.Date ?? "").Length >= 4 ? latest.Date.Substring(0, 4) : "";
				string head = y.Length > 0 ? y + "-" : "";
				c.BasePeriod = head + DrawText.Period(latest);
				c.TargetPeriod = AiKnowledge.TargetPeriodOf(latest);
				c.LatestDraw = DrawText.Period(latest) + "期 " + AiKnowledge.BallsText(latest)
					+ (string.IsNullOrEmpty(latest.Date) ? "" : "（" + latest.Date + "）");
			}
			// 预测用：当前彩种最近 20 期（只取当前彩种，切了彩种就是新彩种的数据）
			try
			{
				int take = Math.Min(20, DrawStore.Rows.Count);
				System.Text.StringBuilder rb = new System.Text.StringBuilder();
				for (int i = DrawStore.Rows.Count - take; i < DrawStore.Rows.Count; i++)
				{
					Draw rd = DrawStore.Rows[i];
					if (rd == null) continue;
					rb.Append(rd.Date).Append(' ').Append(DrawText.Period(rd)).Append("期 ").Append(AiKnowledge.BallsText(rd)).Append('\n');
				}
				if (rb.Length > 0) c.RecentDraws = rb.ToString().TrimEnd();
			}
			catch { }
		}
		catch
		{
		}

		// 最近结果：方案结果目录里最新落盘的那份，前 10 行
		string planFromResult = null;
		try
		{
			string file = AiKnowledge.NewestResultFile(out planFromResult);
			c.RecentResult = AiKnowledge.ReadHead(file, 10, 700);
		}
		catch
		{
		}

		// 当前方案：方案设计窗口里真正打开的那份优先，否则用最近结果的文件名
		try
		{
			string open = OpenedPlanPath();
			if (!string.IsNullOrEmpty(open)) planFromResult = System.IO.Path.GetFileNameWithoutExtension(open);
		}
		catch
		{
		}
		c.Plan = string.IsNullOrEmpty(planFromResult) ? null : planFromResult;

		// nq：最近执行过（或贴过）的脚本前 30 行 + 结果摘要
		c.NqScript = AiKnowledge.Head(AiKnowledge.LastNqScript, 30, 1200);
		c.NqResult = AiKnowledge.LastNqResult;
		return c;
	}

	/// <summary>当前可见页面 → 窗口名（AI 页自己除外，那种情况看其它页签停在哪个窗口）。</summary>
	private static string CurrentPageName()
	{
		try
		{
			TabbedPage tabs = Application.Current != null ? Application.Current.MainPage as TabbedPage : null;
			if (tabs == null) return null;
			Page cur = tabs.CurrentPage;
			if (cur != null && !(cur is AiPage))
			{
				string own = PageNameOf(TopOf(cur));
				if (!string.IsNullOrEmpty(own)) return own;
			}
			// 在 AI 页签上：窗口都挂在「数据大师」页签的导航栈里，找最近打开的那个
			foreach (Page t in tabs.Children)
			{
				if (ReferenceEquals(t, cur)) continue;
				string n = PageNameOf(TopOf(t));
				if (!string.IsNullOrEmpty(n)) return n;
			}
		}
		catch
		{
		}
		return null;
	}

	/// <summary>导航页的栈顶；本身不是导航页就返回自己。</summary>
	private static Page TopOf(Page p)
	{
		try
		{
			NavigationPage np = p as NavigationPage;
			if (np == null || np.Navigation == null || np.Navigation.NavigationStack == null) return p;
			var stack = np.Navigation.NavigationStack;
			return stack.Count > 0 ? stack[stack.Count - 1] : p;
		}
		catch
		{
			return p;
		}
	}

	/// <summary>页面类型 → 用户嘴里的窗口名。</summary>
	private static string PageNameOf(Page p)
	{
		if (p == null) return null;
		if (p is WorkbenchPage) return "窗口1 公式查询";
		if (p is VerifyPage) return "窗口2 公式验证";
		if (p is BatchPage) return "窗口3 批量计算";
		if (p is StatsPage) return "窗口4 号码统计";
		if (p is SynthPage) return "窗口5 结果综合";
		if (p is GroupPage) return "窗口6 分组功能";
		if (p is PlanPage) return "窗口7 方案运算";
		if (p is PlanRunPage) return "窗口7 方案运算";
		if (p is StepDetailPage) return "窗口7 方案步骤详情";
		if (p is RandomPage) return "窗口8 随机公式";
		if (p is DocPage) return "资料/帮助";
		if (p is FilesPage) return "文件页";
		if (p is HomePage) return "首页";
		if (p is ScrapePage) return "抓取页";
		if (p is AiPage) return "AI 页";
		return null;
	}

	/// <summary>方案设计窗口里当前打开的 .fan 路径（页面私有字段，只读反射；拿不到就算了）。</summary>
	private static string OpenedPlanPath()
	{
		try
		{
			TabbedPage tabs = Application.Current != null ? Application.Current.MainPage as TabbedPage : null;
			if (tabs == null) return null;
			foreach (Page t in tabs.Children)
			{
				NavigationPage np = t as NavigationPage;
				if (np == null || np.Navigation == null || np.Navigation.NavigationStack == null) continue;
				foreach (Page p in np.Navigation.NavigationStack)
				{
					if (!(p is PlanPage)) continue;
					System.Reflection.FieldInfo f = typeof(PlanPage).GetField(
						"_planPath",
						System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
					if (f == null) return null;
					return f.GetValue(p) as string;
				}
			}
		}
		catch
		{
		}
		return null;
	}

	/// <summary>
	/// 整理 _api 历史，保证符合 OpenAI/DeepSeek 的 tool_calls 协议：
	/// 每条带 tool_calls 的 assistant 后面立刻跟齐每个 tool_call_id 的 tool 消息；
	/// 缺的补占位结果；孤立的 tool 消息丢弃；tool_calls 为空/坏的降级成普通 assistant。
	/// </summary>
	private List<JsonObject> SanitizeApiHistory()
	{
		List<JsonObject> clean = new List<JsonObject>();
		try
		{
			int i = 0;
			while (i < _api.Count)
			{
				JsonObject m = _api[i];
				if (m == null) { i++; continue; }
				string role = m["role"]?.GetValue<string>() ?? "";
				JsonArray calls = m["tool_calls"] as JsonArray;
				if (role == "assistant" && calls != null && calls.Count > 0)
				{
					List<string> ids = new List<string>();
					foreach (JsonNode c in calls)
					{
						string cid = c?["id"]?.GetValue<string>() ?? "";
						if (cid.Length > 0) ids.Add(cid);
					}
					// 收集紧随其后的 tool 消息（可能只回了一部分）
					Dictionary<string, JsonObject> got = new Dictionary<string, JsonObject>(StringComparer.Ordinal);
					int j = i + 1;
					while (j < _api.Count)
					{
						JsonObject tm = _api[j];
						string tr = tm?["role"]?.GetValue<string>() ?? "";
						if (tr != "tool") break;
						string tid = tm?["tool_call_id"]?.GetValue<string>() ?? "";
						if (ids.Contains(tid) && !got.ContainsKey(tid)) got[tid] = tm;
						j++;
					}
					if (ids.Count == 0)
					{
						// 没有有效 id：不能作为 tool_calls 发出去，退化成普通 assistant 文本
						JsonObject plain = (JsonObject)m.DeepClone();
						plain.Remove("tool_calls");
						clean.Add(plain);
					}
					else
					{
						clean.Add((JsonObject)m.DeepClone());
						foreach (string id in ids)
						{
							JsonObject tm;
							if (got.TryGetValue(id, out tm)) clean.Add((JsonObject)tm.DeepClone());
							else clean.Add(new JsonObject { ["role"] = "tool", ["tool_call_id"] = id, ["content"] = "（上次工具调用结果丢失/被中断，请重新调用工具或据此继续）" });
						}
					}
					i = j;   // 跳过原历史里紧随的 tool 消息（含多余/不匹配的）
					continue;
				}
				if (role == "tool") { i++; continue; }   // 孤立 tool 消息直接丢弃
				clean.Add((JsonObject)m.DeepClone());
				i++;
			}
		}
		catch
		{
			return new List<JsonObject>(_api);
		}
		return clean;
	}

	private async Task<string> ChatAsync(string key)
	{
		string model = string.IsNullOrWhiteSpace(_model.Text) ? "deepseek-chat" : _model.Text.Trim();
		for (int round = 0; round < 10; round++)
		{
			JsonArray messages = new JsonArray();
			messages.Add(new JsonObject { ["role"] = "system", ["content"] = SysPrompt() });
			// 实时上下文单独一条 system（在历史前、系统提示后），每次请求都是最新的
			if (!string.IsNullOrEmpty(_ctxBlock))
				messages.Add(new JsonObject { ["role"] = "system", ["content"] = _ctxBlock });
			// 用户遇到 400「assistant tool_calls 后缺少 tool 消息」：请求前整理对话历史，
			// 缺的补一条占位 tool 结果、孤立的 tool 消息丢掉，保证每次请求都是合法序列。
			List<JsonObject> safeApi = SanitizeApiHistory();
			foreach (JsonObject m in safeApi) messages.Add(m.DeepClone());
			JsonObject payload = new JsonObject
			{
				["model"] = model,
				["messages"] = messages,
				["tools"] = Tools(),
				["tool_choice"] = "auto",
				["stream"] = false
			};

			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, BaseUrl() + "/chat/completions");
			req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
			req.Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json");
			using HttpResponseMessage resp = await Http.SendAsync(req);
			string body = await resp.Content.ReadAsStringAsync();
			if (!resp.IsSuccessStatusCode)
			{
				return "接口返回 " + (int)resp.StatusCode + "：" + Trunc(body, 300);
			}
			JsonNode root = JsonNode.Parse(body);
			JsonNode msg = root?["choices"]?[0]?["message"];
			if (msg == null) return "返回内容解析失败：" + Trunc(body, 300);

			JsonArray calls = msg["tool_calls"] as JsonArray;
			if (calls == null || calls.Count == 0)
			{
				string content = msg["content"]?.GetValue<string>() ?? "";

				// <<RUN>>{json}<</RUN>>：模型要看真实数据 → 本机执行 → 结果回传 → 让它总结（最多 2 轮）
				List<AiKnowledge.RunCmd> runs = AiKnowledge.ParseRun(content);
				if (runs.Count > 0 && round < 2)
				{
					List<string> outs = new List<string>();
					foreach (AiKnowledge.RunCmd rc in runs)
					{
						string r = await AiKnowledge.ExecuteAsync(rc);
						AddBubble("assistant", "🛠 本机执行 op=" + rc.Op + "\n" + Trunc(r, 400));
						outs.Add(r);
					}
					string pre = AiKnowledge.StripRun(content);
					if (pre.Length > 0) _api.Add(new JsonObject { ["role"] = "assistant", ["content"] = pre });
					_api.Add(new JsonObject { ["role"] = "user", ["content"] = AiKnowledge.RunResultText(runs, outs) });
					continue;
				}
				// 轮次用完或没解析出指令：控制标记不给用户看
				content = AiKnowledge.StripRun(content);
				// 回复里带 ```nq 代码块 -> 问一句要不要本机执行（这就是「AI 写指令、本机跑」）
				string nq = ExtractNq(content);
				if (nq.Length > 0)
				{
					bool go = await DisplayAlert("检测到 nq 指令",
						nq.Length > 600 ? nq.Substring(0, 600) + "…" : nq, "执行", "先不执行");
					if (go)
					{
						string r = await NqEngine.RunAsync(nq);
						AiKnowledge.NoteNq(nq, r);
						content += "\n\n—— nq 执行结果 ——\n" + (string.IsNullOrEmpty(r) ? "（没有输出）" : r);
					}
				}
				return content;
			}

			JsonObject assistant = new JsonObject
			{
				["role"] = "assistant",
				["content"] = msg["content"]?.GetValue<string>() ?? "",
				["tool_calls"] = calls.DeepClone()
			};
			_api.Add(assistant);
			foreach (JsonNode call in calls)
			{
				string id = call?["id"]?.GetValue<string>() ?? "";
				string name = "";
				string args = "{}";
				string result;
				try
				{
					name = call?["function"]?["name"]?.GetValue<string>() ?? "";
					args = call?["function"]?["arguments"]?.GetValue<string>() ?? "{}";
					result = await RunToolAsync(name, args);
				}
				catch (Exception tex)
				{
					// 工具执行/解析出异常也必须回一条 tool 消息，否则下一次请求会 400
					result = "工具执行失败：" + tex.GetType().Name + "：" + tex.Message;
					try { LogSoft(tex, "工具调用 " + name); } catch { }
				}
				try { AddBubble("assistant", "🛠 调用本机「" + name + "」\n" + Trunc(result, 500)); } catch { }
				_api.Add(new JsonObject { ["role"] = "tool", ["tool_call_id"] = id, ["content"] = result ?? "" });
			}
		}
		return "工具调用轮次过多，已停止。";
	}

	private static JsonArray Tools()
	{
		JsonArray arr = new JsonArray
		{
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "verify_formulas",
					["description"] = "用 App 的公式验证功能，验证一批公式最近 N 期的命中情况（一行一条公式，如 [L肖位类]特码波+平六波+00）",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["formulas"] = new JsonObject { ["type"] = "string", ["description"] = "公式文本，一行一条" },
							["periods"] = new JsonObject { ["type"] = "integer", ["description"] = "验证最近多少期，默认 10" },
							["dir"] = new JsonObject { ["type"] = "string", ["description"] = "方向：特别号 或 平码，默认特别号" }
						},
						["required"] = new JsonArray { "formulas" }
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "draw_data",
					["description"] = "读取 App 里的开奖数据（最近 N 期）",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["count"] = new JsonObject { ["type"] = "integer", ["description"] = "最近多少期，默认 10，最多 50" }
						}
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "run_nq",
					["description"] = "执行 nq 指令（本机运算，不联网）。一行一条：开奖 [N] / 查询 [期数=N][方向=X][左=N][右=N] 公式 / 验证 [期数=N] 公式 / 方案 <方案名> [期数=N]",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["text"] = new JsonObject { ["type"] = "string", ["description"] = "nq 指令文本，一行一条" }
						},
						["required"] = new JsonArray { "text" }
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "web_fetch",
					["description"] = "联网抓网页或接口，返回纯文本（自动去掉 html 标签）。查实时开奖、赔率、新闻、资料都用它",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["url"] = new JsonObject { ["type"] = "string", ["description"] = "http/https 完整地址" },
							["max_chars"] = new JsonObject { ["type"] = "integer", ["description"] = "最多返回多少字，默认 4000" }
						},
						["required"] = new JsonArray { "url" }
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "refresh_draws",
					["description"] = "联网把开奖数据更新到最新一期（App 内置接口，不用给参数）",
					["parameters"] = new JsonObject { ["type"] = "object", ["properties"] = new JsonObject() }
				}
			},
			// ===== 抓取源 & 本机功能（主页 AI 与抓取 AI 完全联通） =====
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "list_sources",
					["description"] = "列出 App 里现有的抓取类型和抓取源（类型名、来源名、网址）。",
					["parameters"] = new JsonObject { ["type"] = "object", ["properties"] = new JsonObject() }
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "ai_make_source",
					["description"] = "调用抓取 AI：给它网址和类型/需求，它自动抓网页、生成多条抓取规则并逐条测试，测通后直接保存成该类型的抓取源。用户说「把这个网址加到某某类型/帮我抓这个站」时直接用它，不要让用户自己去抓取窗口。",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["url"] = new JsonObject { ["type"] = "string", ["description"] = "要抓的网页地址（列表页或内容页）" },
							["kind"] = new JsonObject { ["type"] = "string", ["description"] = "统计类型名，如 杀半波 / 杀一尾 / 平特一肖；留空则用抓取 AI 建议的类型" },
							["want"] = new JsonObject { ["type"] = "string", ["description"] = "要抓什么（可选），如 绝杀半波的值、每期生肖" },
							["period"] = new JsonObject { ["type"] = "integer", ["description"] = "测试目标期号，0=自动" },
							["save"] = new JsonObject { ["type"] = "boolean", ["description"] = "测试通过后是否保存，默认 true" },
							["replace"] = new JsonObject { ["type"] = "string", ["description"] = "要替换/更新的现有抓取源：填来源 Id、名称或网址；留空=新增。测通后直接替换原规则并立即生效" }
						},
						["required"] = new JsonArray { "url" }
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "save_source_rule",
					["description"] = "直接新增或替换一条抓取源规则（自己写/改正则时用）。先测试抓取，测通才保存；replace 填现有来源 Id/名称/网址则替换它的规则，留空=新增。保存后抓取页立即生效，不需要用户手动编辑。",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["replace"] = new JsonObject { ["type"] = "string", ["description"] = "现有来源 Id/名称/网址；留空=新增" },
							["kind"] = new JsonObject { ["type"] = "string", ["description"] = "统计类型，如 七尾/平特一肖/三肖" },
							["name"] = new JsonObject { ["type"] = "string", ["description"] = "来源名称" },
							["url"] = new JsonObject { ["type"] = "string", ["description"] = "抓取网址" },
							["list_pattern"] = new JsonObject { ["type"] = "string", ["description"] = "列表正则（可选）" },
							["item_pattern"] = new JsonObject { ["type"] = "string", ["description"] = "正文正则（必填，命名组 value/zodiac/tails）" },
							["content_pattern"] = new JsonObject { ["type"] = "string", ["description"] = "正文截取（可选）" },
							["marker"] = new JsonObject { ["type"] = "string", ["description"] = "标记关键词（可选）" },
							["headers"] = new JsonObject { ["type"] = "string", ["description"] = "请求头（可选，一行一个）" },
							["cookies"] = new JsonObject { ["type"] = "string", ["description"] = "Cookie（可选）" },
							["enabled"] = new JsonObject { ["type"] = "boolean", ["description"] = "是否启用，默认 true" },
							["test"] = new JsonObject { ["type"] = "boolean", ["description"] = "保存前是否先测试抓取，默认 true" },
							["period"] = new JsonObject { ["type"] = "integer", ["description"] = "测试目标期号，0=最新" }
						},
						["required"] = new JsonArray()
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "scrape_kind",
					["description"] = "直接抓取某个统计类型的全部启用来源并返回统计结果（period=0 表示各源最新一期）。",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["kind"] = new JsonObject { ["type"] = "string", ["description"] = "统计类型名" },
							["period"] = new JsonObject { ["type"] = "integer", ["description"] = "期号，默认 0 = 最新" }
						},
						["required"] = new JsonArray { "kind" }
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "list_functions",
					["description"] = "列出本机可运行的功能名（窗口1~6 等的批量/统计/分组/挑选功能），给 run_function 用。",
					["parameters"] = new JsonObject { ["type"] = "object", ["properties"] = new JsonObject() }
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "run_function",
					["description"] = "直接运行本机功能（公式查询/验证/批量/号码统计/分组提取等）：用公式或结果文本作输入，返回输出文本。可用功能名先调 list_functions。",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["name"] = new JsonObject { ["type"] = "string", ["description"] = "功能名（list_functions 返回的名字）" },
							["input"] = new JsonObject { ["type"] = "string", ["description"] = "输入文本（公式行或结果文本）" },
							["class_name"] = new JsonObject { ["type"] = "string", ["description"] = "公式属性类名，如 尾数类/肖位类/单特类，默认 单特类" },
							["dir"] = new JsonObject { ["type"] = "string", ["description"] = "方向：特别号 或 平码，默认 特别号" },
							["terms"] = new JsonObject { ["type"] = "integer", ["description"] = "期数，默认 10" },
							["paramA"] = new JsonObject { ["type"] = "integer", ["description"] = "参数A（数字）" },
							["paramB"] = new JsonObject { ["type"] = "integer", ["description"] = "参数B（数字）" },
							["paramAText"] = new JsonObject { ["type"] = "string", ["description"] = "参数A 文本（提取条件等）" },
							["left"] = new JsonObject { ["type"] = "integer", ["description"] = "左界，默认 3" },
							["right"] = new JsonObject { ["type"] = "integer", ["description"] = "右界，默认 3" }
						},
						["required"] = new JsonArray { "name" }
					}
				}
			},
			new JsonObject
			{
				["type"] = "function",
				["function"] = new JsonObject
				{
					["name"] = "save_formula_library",
					["description"] = "把公式文本保存进 XY/公式库（自动按 [D类]/[L类] 标签放进对应属性文件夹），返回保存路径。",
					["parameters"] = new JsonObject
					{
						["type"] = "object",
						["properties"] = new JsonObject
						{
							["name"] = new JsonObject { ["type"] = "string", ["description"] = "文件名（可带 .txt）" },
							["text"] = new JsonObject { ["type"] = "string", ["description"] = "公式文本，一行一条" }
						},
						["required"] = new JsonArray { "name", "text" }
					}
				}
			},
		};
		return arr;
	}

	/// <summary>从回复里抽出第一个 ```nq 代码块的内容（AI 写指令、本机执行）。</summary>
	private static string ExtractNq(string text)
	{
		if (string.IsNullOrEmpty(text)) return "";
		int i = text.IndexOf("```nq", StringComparison.OrdinalIgnoreCase);
		if (i < 0) return "";
		int s = text.IndexOf('\n', i);
		if (s < 0) return "";
		int e = text.IndexOf("```", s + 1);
		if (e < 0) return "";
		return text.Substring(s + 1, e - s - 1).Trim();
	}

	/// <summary>联网抓取：HTTP GET → 去 html 标签 → 压空白 → 截断。给 AI 的 web_fetch 用。</summary>
	private static async Task<string> WebFetchAsync(string url, int maxChars)
	{
		if (string.IsNullOrWhiteSpace(url)) return "url 为空";
		url = url.Trim();
		if (!url.StartsWith("http://") && !url.StartsWith("https://")) return "只支持 http/https 地址";
		if (maxChars < 500) maxChars = 500;
		if (maxChars > 20000) maxChars = 20000;
		try
		{
			using HttpResponseMessage r = await Http.GetAsync(url);
			string body = await r.Content.ReadAsStringAsync();
			if (!r.IsSuccessStatusCode) return "抓取失败：HTTP " + (int)r.StatusCode;
			string text = System.Text.RegularExpressions.Regex.Replace(
				body, "<script[\\s\\S]*?</script>", " ",
				System.Text.RegularExpressions.RegexOptions.IgnoreCase);
			text = System.Text.RegularExpressions.Regex.Replace(
				text, "<style[\\s\\S]*?</style>", " ",
				System.Text.RegularExpressions.RegexOptions.IgnoreCase);
			text = System.Text.RegularExpressions.Regex.Replace(text, "<[^>]+>", " ");
			text = text.Replace("&nbsp;", " ").Replace("&amp;", "&").Replace("&lt;", "<").Replace("&gt;", ">");
			text = System.Text.RegularExpressions.Regex.Replace(text, "\\s+", " ").Trim();
			return text.Length <= maxChars ? text : text.Substring(0, maxChars) + "…（已截断）";
		}
		catch (Exception ex)
		{
			return "抓取失败：" + ex.Message;
		}
	}

	/// <summary>按 Id / 名称 / 网址 找现有抓取源（主页 AI 替换规则用）。</summary>
	private static ScrapeRuleStore.ScrapeRuleInfo FindSourceInfo(string key)
	{
		try
		{
			string k = (key ?? "").Trim();
			if (k.Length == 0) return null;
			List<ScrapeRuleStore.ScrapeRuleInfo> infos = ScrapeRuleStore.Infos();
			ScrapeRuleStore.ScrapeRuleInfo hit = infos.FirstOrDefault(x => x.Rule != null && string.Equals(x.Rule.Id ?? "", k, StringComparison.OrdinalIgnoreCase));
			if (hit != null) return hit;
			hit = infos.FirstOrDefault(x => x.Rule != null && string.Equals(((x.Rule.Name ?? x.Rule.SourceName) ?? "").Trim(), k, StringComparison.OrdinalIgnoreCase));
			if (hit != null) return hit;
			hit = infos.FirstOrDefault(x => x.Rule != null && ((x.Rule.Name ?? x.Rule.SourceName) ?? "").IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0);
			if (hit != null) return hit;
			hit = infos.FirstOrDefault(x => x.Rule != null && string.Equals((x.Rule.Url ?? "").Trim(), k, StringComparison.OrdinalIgnoreCase));
			if (hit != null) return hit;
			string nk = ScrapeRuleStore.NormUrl(k);
			if (nk.Length > 0)
				hit = infos.FirstOrDefault(x => x.Rule != null && ScrapeRuleStore.NormUrl(x.Rule.Url) == nk);
			return hit;
		}
		catch { return null; }
	}

	private async Task<string> RunToolAsync(string name, string argsJson)
	{
		try
		{
			JsonNode a = JsonNode.Parse(string.IsNullOrWhiteSpace(argsJson) ? "{}" : argsJson);
			if (name == "draw_data")
			{
				int count = a?["count"]?.GetValue<int>() ?? 10;
				if (count < 1) count = 1;
				if (count > 50) count = 50;
				// 强制按当前彩种重载：LoadAsync(false) 会直接用上一次缓存的 Rows，切了彩种就会读到别人家数据
				if (DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true); else await DrawStore.LoadAsync(false);
				List<Draw> rows = DrawStore.Rows;
				StringBuilder sb = new StringBuilder();
				QFApp.Services.DrawType t = DrawRepo.Cur;
				sb.Append("彩种：").Append(t.Name).Append("，共 ").Append(rows.Count).Append(" 期。最近 ").Append(count).Append(" 期：\n");
				bool isSsc = t != null && t.IsSsc;
				for (int i = Math.Max(0, rows.Count - count); i < rows.Count; i++)
				{
					Draw d = rows[i];
					// 期号按彩种口径显示（12/9/8 位）；号码按实际个数（CC5 5 个数字、六合彩 7 个、快乐8 20 个），不写死 7 个
					sb.Append(d.Date).Append(' ').Append(DrawText.Period(d)).Append("期 ").Append(AiKnowledge.BallsText(d));
					if (isSsc) sb.Append("（5个数字：万千百十个，没有特码）");
					sb.Append('\n');
				}
				return sb.ToString();
			}
			if (name == "verify_formulas")
			{
				string formulas = a?["formulas"]?.GetValue<string>() ?? "";
				int periods = a?["periods"]?.GetValue<int>() ?? 10;
				if (periods < 1) periods = 1;
				if (periods > 60) periods = 60;
				// 强制按当前彩种重载：LoadAsync(false) 会直接用上一次缓存的 Rows，切了彩种就会读到别人家数据
				if (DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true); else await DrawStore.LoadAsync(false);
				List<XyVerify.Row> rows = new List<XyVerify.Row>();
				foreach (Draw d in DrawStore.Rows)
				{
					// 年/月/日都从开奖日期取：只填年份的话，带「开奖月/开奖日」项的公式会按 1/1 算
					rows.Add(XyVerify.FromDraw(d));
				}
				if (rows.Count == 0) return "开奖数据为空，先更新数据。";
				string dirText = a?["dir"]?.GetValue<string>() ?? "特别号";
				int dir = dirText.Contains("平") ? 0 : 6;
				XyFuncContext ctx = new XyFuncContext
				{
					Input = formulas,
					Rows = rows,
					EndIndex = rows.Count - 1,
					Terms = periods,
					Dir = dir,
					ParamAText = "AI 验证"
				};
				string outp = await XyFuncRegistry.RunOffThreadAsync("验证", ctx, 120000);
				return Trunc(outp ?? "", 4000);
			}
			if (name == "run_nq")
			{
				string t = a?["text"]?.GetValue<string>() ?? "";
				return await NqEngine.RunAsync(t);
			}
			if (name == "web_fetch")
			{
				string url = a?["url"]?.GetValue<string>() ?? "";
				int max = a?["max_chars"]?.GetValue<int>() ?? 4000;
				return await WebFetchAsync(url, max);
			}
			if (name == "refresh_draws")
			{
				bool changed = await DrawRepo.UpdateAsync();
				await DrawStore.LoadAsync(true);
				return changed
					? ("已联网更新，现在共 " + DrawStore.Rows.Count + " 期")
					: ("已经是最新（共 " + DrawStore.Rows.Count + " 期），没有新数据");
			}
			if (name == "list_sources")
			{
				StringBuilder sb = new StringBuilder();
				List<ScrapeRuleStore.ScrapeRuleInfo> infos = ScrapeRuleStore.Infos();
				foreach (var g in infos.GroupBy(x => (x.Rule != null ? (x.Rule.Kind ?? "") : "").Trim()).OrderBy(g => g.Key))
				{
					sb.Append("【").Append(g.Key).Append("】").Append(g.Count()).Append(" 个来源\n");
					foreach (var info in g)
					{
						ScrapeRule r = info.Rule; if (r == null) continue;
						string flags = (info.IsBuiltin ? (info.IsModified ? "已改" : "内置") : "自建") + (info.IsDisabled ? "·已禁用" : "");
						sb.Append("  - ").Append(string.IsNullOrEmpty(r.Name) ? r.SourceName : r.Name).Append(" (").Append(r.Id).Append(") [").Append(flags).Append("] ").Append(r.Url).Append("\n");
					}
				}
				return sb.Length == 0 ? "还没有抓取源" : Trunc(sb.ToString(), 6000);
			}
			if (name == "ai_make_source")
			{
				string url = ArgStr(a, "url").Trim();
				if (url.Length == 0) return "缺少 url";
				string kind = ArgStr(a, "kind").Trim();
				string want = ArgStr(a, "want").Trim();
				int period = ArgInt(a, "period", 0);
				bool save = ArgBool(a, "save", true);
				string replace = ArgStr(a, "replace").Trim();
				ScrapeRuleStore.ScrapeRuleInfo target = null;
				if (replace.Length > 0)
				{
					target = FindSourceInfo(replace);
					if (target == null) return "找不到要替换的抓取源「" + replace + "」；先 list_sources 看现有来源 Id/名称。";
				}
				kind = ScrapeRuleAi.NormalizeKind(kind, want.Length > 0 ? want : ("抓取类型：" + kind));
				ScrapeRuleAi.AiResult ar = await ScrapeRuleAi.GenerateAsync(url, want.Length > 0 ? want : ("抓取类型：" + kind), "", "", false, null, System.Threading.CancellationToken.None);
				if (!ar.Ok) return "抓取 AI 失败：" + ar.Error;
				List<string> fails = new List<string>();
				int ci = 0;
				foreach (ScrapeRuleAi.Candidate c in ar.Candidates)
				{
					ci++;
					ScrapeRule r;
					if (target != null && target.Rule != null)
					{
						// 替换已有来源：保留 Id/名称/类型/其它配置，只更新网址与抓取规则
						r = target.Rule.Clone();
						if (!string.IsNullOrWhiteSpace(kind)) r.Kind = kind;
						if (!string.IsNullOrWhiteSpace(url)) r.Url = url;
						r.ListPattern = (c.ListPattern ?? "").Trim();
						r.ItemPattern = (c.ItemPattern ?? "").Trim();
						r.ContentPattern = (c.ContentPattern ?? "").Trim();
						r.Enabled = true;
					}
					else
					{
						r = ScrapeRuleStore.TemplateFor(string.IsNullOrWhiteSpace(kind) ? (c.Kind ?? "") : kind);
						r.Id = "";
						r.Kind = string.IsNullOrWhiteSpace(kind) ? (string.IsNullOrWhiteSpace(c.Kind) ? "自定义" : c.Kind.Trim()) : kind;
						r.Name = string.IsNullOrWhiteSpace(c.Name) ? ("AI-" + r.Kind) : c.Name.Trim();
						r.Url = url;
						r.ListPattern = (c.ListPattern ?? "").Trim();
						r.ItemPattern = (c.ItemPattern ?? "").Trim();
						r.ContentPattern = (c.ContentPattern ?? "").Trim();
						r.Enabled = true;
					}
					string verr = ScrapeRuleStore.Validate(r);
					if (verr.Length > 0) { fails.Add("候选" + ci + "(" + c.Name + ")：正则无效 " + verr); continue; }
					SourceResult sr = await SourceScraper.TestAsync(r, null, System.Threading.CancellationToken.None);
					if (ScrapeRuleAi.ValuesLookLikePeriod(sr))
					{
						fails.Add("候选" + ci + "(" + c.Name + ")：抓到的值是期号（" + ScrapeRuleAi.ValueSample(sr) + "），不是具体号码/内容");
						continue;
					}
					List<StatRow> rows = period > 0 ? sr.Rows.FindAll(x => x.Period == period) : sr.Rows;
					if (!string.IsNullOrEmpty(sr.Error) || rows.Count == 0)
					{
						fails.Add("候选" + ci + "(" + c.Name + ")：" + (string.IsNullOrEmpty(sr.Error) ? "没抓到数据" : sr.Error));
						continue;
					}
					string sample = string.Join("；", rows.Take(3).Select(x => (x.Period + "期 " + x.Value)));
					if (!save)
						return "候选" + ci + " 测通（" + rows.Count + " 条）：" + c.Name + "，itemPattern=" + r.ItemPattern + "，样例：" + sample;
					string aerr;
					bool ok = target != null
						? ScrapeRuleStore.Update(r, out aerr)
						: ScrapeRuleStore.Add(r, out aerr);
					if (ok)
					{
						try { ScrapeRuleStore.UnhideKind(r.Kind); } catch { }
						return (target != null
							? "已替换抓取源「" + r.Name + "」（" + r.Id + "）的规则，类型「" + r.Kind + "」，立即生效"
							: "已保存抓取源「" + r.Name + "」到类型「" + r.Kind + "」")
							+ "（抓到 " + rows.Count + " 条，样例：" + sample + "）";
					}
					return "测通但保存失败：" + aerr;
				}
				return "抓取 AI 给了 " + ar.Candidates.Count + " 条候选但都没测通：" + Trunc(string.Join("\n", fails), 2500);
			}
			if (name == "save_source_rule")
			{
				string replace = ArgStr(a, "replace").Trim();
				string kind = ArgStr(a, "kind").Trim();
				string nm = ArgStr(a, "name").Trim();
				string url = ArgStr(a, "url").Trim();
				string lp = ArgStr(a, "list_pattern").Trim();
				string ip = ArgStr(a, "item_pattern").Trim();
				string cp = ArgStr(a, "content_pattern").Trim();
				string mk = ArgStr(a, "marker").Trim();
				string hd = ArgStr(a, "headers").Trim();
				string ck = ArgStr(a, "cookies").Trim();
				bool enabled = ArgBool(a, "enabled", true);
				bool doTest = ArgBool(a, "test", true);
				int period = ArgInt(a, "period", 0);
				ScrapeRuleStore.ScrapeRuleInfo target = null;
				if (replace.Length > 0)
				{
					target = FindSourceInfo(replace);
					if (target == null || target.Rule == null) return "找不到要替换的抓取源「" + replace + "」；先 list_sources 看现有来源 Id/名称。";
				}
				ScrapeRule r;
				if (target != null)
				{
					r = target.Rule.Clone();
					if (url.Length > 0) r.Url = url;
					if (nm.Length > 0) r.Name = nm;
					if (kind.Length > 0) r.Kind = kind;
					if (lp.Length > 0) r.ListPattern = lp;
					if (ip.Length > 0) r.ItemPattern = ip;
					if (cp.Length > 0) r.ContentPattern = cp;
					if (mk.Length > 0) r.Marker = mk;
					if (hd.Length > 0) r.Headers = hd;
					if (ck.Length > 0) r.Cookies = ck;
					r.Enabled = enabled;
				}
				else
				{
					string k = kind.Length > 0 ? kind : "自定义";
					r = ScrapeRuleStore.TemplateFor(k);
					r.Id = "";
					r.Kind = k;
					r.Name = nm.Length > 0 ? nm : ("AI-" + k);
					r.Url = url;
					if (lp.Length > 0) r.ListPattern = lp;
					if (ip.Length > 0) r.ItemPattern = ip;
					if (cp.Length > 0) r.ContentPattern = cp;
					if (mk.Length > 0) r.Marker = mk;
					if (hd.Length > 0) r.Headers = hd;
					if (ck.Length > 0) r.Cookies = ck;
					r.Enabled = enabled;
				}
				string verr = ScrapeRuleStore.Validate(r);
				if (verr.Length > 0) return "规则校验失败：" + verr;
				List<StatRow> rows = new List<StatRow>();
				string terr = "";
				if (doTest)
				{
					SourceResult sr = await SourceScraper.TestAsync(r, null, System.Threading.CancellationToken.None);
					if (ScrapeRuleAi.ValuesLookLikePeriod(sr))
						return "抓到的值是期号（" + ScrapeRuleAi.ValueSample(sr) + "），不是要抓的具体号码/内容；请把 value 改成抓具体号码/生肖/尾数后再试（未保存）";
					terr = sr.Error ?? "";
					rows = period > 0 ? sr.Rows.FindAll(x => x.Period == period) : sr.Rows;
					if (string.IsNullOrEmpty(terr) && rows.Count == 0) terr = "没抓到数据";
				}
				if (doTest && (!string.IsNullOrEmpty(terr) || rows.Count == 0))
					return "测试没通过，未保存：" + (terr.Length > 0 ? terr : "没抓到数据") + "（规则：" + r.ItemPattern + "）";
				string serr;
				bool ok = target != null ? ScrapeRuleStore.Update(r, out serr) : ScrapeRuleStore.Add(r, out serr);
				if (!ok) return "保存失败：" + serr;
				try { ScrapeRuleStore.UnhideKind(r.Kind); } catch { }
				string sample = rows.Count > 0 ? ("；样例：" + string.Join("；", rows.Take(3).Select(x => x.Period + "期 " + x.Value))) : "";
				return (target != null ? "已替换抓取源「" + r.Name + "」（" + r.Id + "）的规则" : "已新增抓取源「" + r.Name + "」（" + r.Id + "）")
					+ "，类型「" + r.Kind + "」，立即生效（抓到 " + rows.Count + " 条" + sample + "）";
			}
			if (name == "scrape_kind")
			{
				string kind = ArgStr(a, "kind").Trim();
				if (kind.Length == 0) return "缺少 kind";
				int period = ArgInt(a, "period", 0);
				List<ScrapeRule> rules = SourceScraper.AllRules().Where(r => r != null && (r.Kind ?? "").Trim() == kind && r.Enabled).ToList();
				if (rules.Count == 0) return "类型「" + kind + "」没有启用的抓取源";
				MultiStatResult res = await SourceScraper.FetchAsync(rules, period, null, System.Threading.CancellationToken.None);
				string st = SourceStatsFormat.Build(res);
				return Trunc(st, 6000);
			}
			if (name == "list_functions")
			{
				string kw = ArgStr(a, "keyword").Trim();
				List<string> names = new List<string>();
				foreach (string nm in XyFuncRegistry.Names) { if (kw.Length == 0 || nm.Contains(kw)) names.Add(nm); }
				return "共 " + names.Count + " 个功能：\n" + Trunc(string.Join("、", names), 4000);
			}
			if (name == "run_function")
			{
				string fn = ArgStr(a, "name").Trim();
				if (fn.Length == 0) return "缺少 name";
				string[] all = XyFuncRegistry.Names;
				if (!all.Contains(fn)) return "没有功能「" + fn + "」，可先调 list_functions。例如：" + Trunc(string.Join("、", all.Take(40)), 600);
				if (DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true); else await DrawStore.LoadAsync(false);
				List<XyVerify.Row> rows = new List<XyVerify.Row>();
				foreach (Draw d in DrawStore.Rows) rows.Add(XyVerify.FromDraw(d));
				if (rows.Count == 0) return "开奖数据为空，先 refresh_draws";
				int terms = ArgInt(a, "terms", 10);
				if (terms < 1) terms = 1; if (terms > rows.Count) terms = rows.Count;
				XyFuncContext ctx = new XyFuncContext
				{
					Input = ArgStr(a, "input"),
					Rows = rows,
					EndIndex = rows.Count - 1,
					Terms = terms,
					Dir = ArgStr(a, "dir").Contains("平") ? 0 : 6,
					ParamA = ArgInt(a, "paramA", 0),
					ParamB = ArgInt(a, "paramB", 0),
					ParamAText = ArgStr(a, "paramAText"),
					ParamBText = ArgStr(a, "paramBText"),
					Left = ArgInt(a, "left", 3),
					Right = ArgInt(a, "right", 3),
					SizeOrder = ArgBool(a, "size_order", true),
					ClassIdx = ClassIndexFromName(ArgStr(a, "class_name"), ArgInt(a, "class_idx", 0))
				};
				try { XyProgress.Begin(); } catch { }
				string outp;
				try { outp = await XyFuncRegistry.RunOffThreadAsync(fn, ctx, 240000); }
				finally { try { XyProgress.End(); } catch { } }
				return Trunc(outp ?? "", 6000);
			}
			if (name == "save_formula_library")
			{
				string nm = ArgStr(a, "name").Trim();
				string text = ArgStr(a, "text");
				if (nm.Length == 0) nm = "AI公式_" + DateTime.Now.ToString("MMdd_HHmmss");
				string path = FormulaLibrary.Save(nm, text, false);
				return path.Length == 0 ? "没保存：公式文本为空" : ("已保存到：" + path);
			}
			return "未知工具：" + name;
		}
		catch (Exception ex)
		{
			return "工具执行失败：" + ex.Message;
		}
	}

	/// <summary>选一个文件，把内容（文本）附到输入框里发给 AI。</summary>
	private static string ArgStr(JsonNode a, string key)
	{
		JsonNode v = a?[key];
		if (v == null) return "";
		try { return v.GetValue<string>() ?? ""; } catch { try { return v.ToString(); } catch { return ""; } }
	}
	private static int ArgInt(JsonNode a, string key, int def)
	{
		JsonNode v = a?[key];
		if (v == null) return def;
		try { return v.GetValue<int>(); } catch { }
		try { int n; return int.TryParse(v.ToString().Trim(), out n) ? n : def; } catch { return def; }
	}
	private static bool ArgBool(JsonNode a, string key, bool def)
	{
		JsonNode v = a?[key];
		if (v == null) return def;
		try { return v.GetValue<bool>(); } catch { }
		string s = ""; try { s = (v.ToString() ?? "").Trim().ToLowerInvariant(); } catch { }
		if (s == "true" || s == "1" || s == "yes") return true;
		if (s == "false" || s == "0" || s == "no") return false;
		return def;
	}
	private static int ClassIndexFromName(string s, int def)
	{
		if (string.IsNullOrWhiteSpace(s)) return def;
		string t = s.Trim();
		for (int i = 0; i < MxyEngine.ClassNames.Length; i++) { if (MxyEngine.ClassNames[i] == t || t.StartsWith(MxyEngine.ClassNames[i])) return i; }
		int n; if (int.TryParse(t, out n) && n >= 0 && n < MxyEngine.ClassNames.Length) return n;
		return def;
	}
	private async Task AttachFileAsync()
	{
		try
		{
			// 用 App 内置文件浏览器（XY 目录），不调 iOS 的文档选择器
			string picked = await FilesPage.PickAsync(this, "选择要发送的文件", "");
			if (string.IsNullOrEmpty(picked)) return;
			byte[] bytes = System.IO.File.ReadAllBytes(picked);
			string fileName = System.IO.Path.GetFileName(picked);
			string text;
			try { text = new UTF8Encoding(false, true).GetString(bytes); }
			catch { try { Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance); text = Encoding.GetEncoding(936).GetString(bytes); } catch { text = Encoding.Latin1.GetString(bytes); } }
			if (text.Length > 20000) text = text.Substring(0, 20000) + "\n…（已截断）";
			_input.Text = (string.IsNullOrEmpty(_input.Text) ? "" : _input.Text + "\n") + "【文件 " + fileName + "】\n" + text;
			AddBubble("assistant", "📎 已把「" + fileName + "」（" + bytes.Length + " 字节）附到输入框，可编辑后再发送。");
		}
		catch (Exception ex)
		{
			await DisplayAlert("选文件失败", ex.Message, "好");
		}
	}

	/// <summary>选一张图片，直接用系统分享发到微信/其它 App。</summary>
	/// <summary>选相册图片 → 识别文字 → 作为一条消息发给 AI。</summary>
	/// <summary>把图片（base64）发给视觉模型，返回它的回答。</summary>
	private async Task<string> AskVisionAsync(string imagePath)
	{
		try
		{
			byte[] bytes = await File.ReadAllBytesAsync(imagePath);
			string b64 = Convert.ToBase64String(bytes);
			string ext = System.IO.Path.GetExtension(imagePath).ToLowerInvariant();
			string mime = ext == ".png" ? "image/png" : "image/jpeg";

			string baseUrl = Microsoft.Maui.Storage.Preferences.Get("ai_vbase", "https://dashscope.aliyuncs.com/compatible-mode/v1").TrimEnd('/');
			string model = Microsoft.Maui.Storage.Preferences.Get("ai_vmodel", "qwen-vl-max");
			string vkey = Microsoft.Maui.Storage.Preferences.Get("ai_vkey", "");

			System.Text.Json.Nodes.JsonArray content = new()
			{
				new System.Text.Json.Nodes.JsonObject
				{
					["type"] = "text",
					["text"] = "这是彩票相关图片。请把里面的文字和号码原样抄出来；如果是开奖号码，按期号 + 号码列出。"
				},
				new System.Text.Json.Nodes.JsonObject
				{
					["type"] = "image_url",
					["image_url"] = new System.Text.Json.Nodes.JsonObject { ["url"] = "data:" + mime + ";base64," + b64 }
				}
			};

			System.Text.Json.Nodes.JsonObject body = new()
			{
				["model"] = model,
				["messages"] = new System.Text.Json.Nodes.JsonArray
				{
					new System.Text.Json.Nodes.JsonObject { ["role"] = "user", ["content"] = content }
				}
			};

			using HttpClient http = new() { Timeout = TimeSpan.FromSeconds(90) };
			http.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", "Bearer " + vkey);
			using StringContent sc = new(body.ToJsonString(), System.Text.Encoding.UTF8, "application/json");
			using HttpResponseMessage r = await http.PostAsync(baseUrl + "/chat/completions", sc);
			string json = await r.Content.ReadAsStringAsync();
			if (!r.IsSuccessStatusCode) return "视觉接口报错：" + json;
			using System.Text.Json.JsonDocument doc = System.Text.Json.JsonDocument.Parse(json);
			System.Text.Json.JsonElement msgs = doc.RootElement.GetProperty("choices")[0].GetProperty("message");
			return msgs.TryGetProperty("content", out System.Text.Json.JsonElement c) ? (c.GetString() ?? "") : "";
		}
		catch (Exception ex)
		{
			return "视觉请求失败：" + ex.Message;
		}
	}

	private async Task PickImageAsync()
	{
		try
		{
			FileResult fr = null;
			try
			{
				fr = await Microsoft.Maui.Media.MediaPicker.Default.PickPhotoAsync();
			}
			catch
			{
				fr = null;
			}
			if (fr == null)
			{
				try
				{
					FilePickerFileType type = new(new Dictionary<DevicePlatform, IEnumerable<string>>
					{
						{ DevicePlatform.iOS, new[] { "public.image" } },
						{ DevicePlatform.Android, new[] { "image/*" } },
						{ DevicePlatform.WinUI, new[] { ".png", ".jpg", ".jpeg" } }
					});
					fr = await FilePicker.Default.PickAsync(new PickOptions { PickerTitle = "选择图片", FileTypes = type });
				}
				catch
				{
				}
			}
			if (fr == null) return;

			string path = System.IO.Path.Combine(FileSystem.CacheDirectory, fr.FileName);
			using (Stream src = await fr.OpenReadAsync())
			using (FileStream dst = File.Create(path))
			{
				await src.CopyToAsync(dst);
			}

			string vkey = Microsoft.Maui.Storage.Preferences.Get("ai_vkey", "");
			if (!string.IsNullOrWhiteSpace(vkey))
			{
				AddBubble("assistant", "🖼 正在把图片发给视觉模型…");
				string answer = await AskVisionAsync(path);
				if (!string.IsNullOrEmpty(answer))
				{
					AddBubble("assistant", answer);
					return;
				}
				AddBubble("assistant", "视觉模型没返回内容，改用本机识别。");
			}

			AddBubble("assistant", "🔍 正在识别图片文字…");
			string text = await QFApp.Services.OcrService.RecognizeAsync(path);
			if (string.IsNullOrWhiteSpace(text))
			{
				AddBubble("assistant", "这张图里没识别到文字。建议截「开奖号码/公式」这类文字清楚的图。");
				return;
			}

			if (text.Length > 3000) text = text.Substring(0, 3000);
			// 只填进输入框，让你补充问题后自己点「发送」
			_input.Text = text;
			_input.Placeholder = "已识别 " + text.Length + " 字，可在后面补一句要求再发送";
		}
		catch (Exception ex)
		{
			AddBubble("assistant", "图片处理失败：" + ex.Message);
		}
	}

	/// <summary>把上一条 AI 回复分享出去。</summary>
	private async Task ShareLastAsync()
	{
		try
		{
			if (string.IsNullOrEmpty(_lastReply))
			{
				await DisplayAlert("没有可分享的回复", "先让 AI 回答一次。", "好");
				return;
			}
			await Microsoft.Maui.ApplicationModel.DataTransfer.Share.Default.RequestAsync(
				new Microsoft.Maui.ApplicationModel.DataTransfer.ShareTextRequest { Text = _lastReply, Title = "AI 回复" });
		}
		catch (Exception ex)
		{
			await DisplayAlert("分享失败", ex.Message, "好");
		}
	}

	private string _lastScriptPath = "";

	/// <summary>把 AI 最后一条回复里的代码（或全文）存到 XY/脚本/，返回保存路径。</summary>
	private string SaveLastScript()
	{
		try
		{
			if (string.IsNullOrWhiteSpace(_lastReply)) return "";
			string text = _lastReply;
			int a = text.IndexOf("```");
			if (a >= 0)
			{
				int bl = text.IndexOf('\n', a);
				int b = text.IndexOf("```", bl > 0 ? bl : a + 3);
				if (bl > 0 && b > bl) text = text.Substring(bl + 1, b - bl - 1);
			}
			string ext = (text.IndexOf("import ") >= 0 || text.IndexOf("def ") >= 0) ? ".py"
				: (text.IndexOf("预测下一期") >= 0 || text.IndexOf("数据暂存") >= 0) ? ".nq" : ".txt";
			string dir = System.IO.Path.Combine(Services.XyDirs.Root, "脚本");
			if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
			string file = System.IO.Path.Combine(dir, "AI_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ext);
			File.WriteAllText(file, text, new UTF8Encoding(false));
			_lastScriptPath = file;
			return file;
		}
		catch
		{
			return "";
		}
	}

	private async Task SaveLastScriptAsync()
	{
		string f = SaveLastScript();
		if (string.IsNullOrEmpty(f))
		{
			await DisplayAlert("没有可保存的内容", "先让 AI 回答一次（最好带代码块）。", "好");
			return;
		}
		await DisplayAlert("已保存", f, "好");
	}

	private async Task OpenLastScriptAsync()
	{
		string f = string.IsNullOrEmpty(_lastScriptPath) ? SaveLastScript() : _lastScriptPath;
		if (string.IsNullOrEmpty(f) || !File.Exists(f))
		{
			await DisplayAlert("没有脚本", "先点「存为脚本」。", "好");
			return;
		}
		try
		{
			await Microsoft.Maui.ApplicationModel.DataTransfer.Share.Default.RequestAsync(
				new Microsoft.Maui.ApplicationModel.DataTransfer.ShareFileRequest
				{
					Title = "在 Pythonista 中打开",
					File = new Microsoft.Maui.ApplicationModel.DataTransfer.ShareFile(f)
				});
		}
		catch (Exception ex)
		{
			await DisplayAlert("打开失败", ex.Message, "好");
		}
	}

	private string BaseUrl()
	{
		string b = (_base.Text ?? "").Trim();
		if (b.Length == 0) b = "https://api.deepseek.com";
		return b.TrimEnd('/');
	}

	/// <summary>在线拉取模型列表（GET /models），选一个填进模型框。</summary>
	private async Task RefreshModelsAsync()
	{
		string key = (_key.Text ?? "").Trim();
		_busy.IsVisible = true;
		_busy.IsRunning = true;
		try
		{
			using HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, BaseUrl() + "/models");
			if (key.Length > 0) req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", key);
			using HttpResponseMessage resp = await Http.SendAsync(req);
			string body = await resp.Content.ReadAsStringAsync();
			if (resp.StatusCode == System.Net.HttpStatusCode.Unauthorized)
			{
				// 没填/填错 Key 时 /models 会 401：退回内置模型列表，仍可选
				string[] builtin = { "deepseek-chat", "deepseek-reasoner" };
				string pick0 = await Pickers.Choose(this, "需要有效的 API Key 才能在线更新；先选内置模型", builtin);
				if (!string.IsNullOrEmpty(pick0) && pick0 != "取消") { _model.Text = pick0; }
				await DisplayAlert("提示", "服务地址没问题，但 Key 没填或无效（401）。\\n填好 Key 后点「💾 记住 Key」再更新即可。", "好");
				return;
			}
			if (!resp.IsSuccessStatusCode)
			{
				await DisplayAlert("更新失败", "接口返回 " + (int)resp.StatusCode + "：" + Trunc(body, 200), "好");
				return;
			}
			List<string> ids = new List<string>();
			try
			{
				JsonNode root = JsonNode.Parse(body);
				JsonArray data = root?["data"] as JsonArray;
				if (data != null)
				{
					foreach (JsonNode it in data)
					{
						string id = it?["id"]?.GetValue<string>();
						if (!string.IsNullOrEmpty(id)) ids.Add(id);
					}
				}
			}
			catch
			{
			}
			if (ids.Count == 0)
			{
				await DisplayAlert("没有模型列表", "这个服务没有返回 /models，可直接手填模型名。", "好");
				return;
			}
			string pick = await Pickers.Choose(this, "选择模型（来自 " + BaseUrl() + "）", ids);
			if (!string.IsNullOrEmpty(pick) && pick != "取消")
			{
				_model.Text = pick;
				Microsoft.Maui.Storage.Preferences.Set("ai_model", pick);
				Microsoft.Maui.Storage.Preferences.Set("ai_base", BaseUrl());
			}
		}
		catch (Exception ex)
		{
			await DisplayAlert("更新失败", ex.Message, "好");
		}
		finally
		{
			_busy.IsRunning = false;
			_busy.IsVisible = false;
		}
	}

	/// <summary>
	/// 本地推理（离线）：加载 gguf → 生成 → 气泡显示。失败自动给出原因，不影响联网那条路。
	///
	/// 闪退加固（2026-12）：真机日志停在「模型加载返回 ok=True」之后就没有下文，
	/// 说明进程是在「生成」阶段被原生层干掉的（SIGSEGV / iOS jetsam OOM），托管 catch 抓不到。
	/// 所以这里：① 生成前后都写面包屑；② 大模型先提示；③ 参数全用 NativeLlama 里的固定小值。
	/// </summary>
	private async Task RunLocalAsync(string text)
	{
		string model = "";
		long modelMB = 0;
		try
		{
			model = System.IO.Path.GetFileName(NativeLlama.ModelPath());
			modelMB = NativeLlama.ModelSizeMB();
		}
		catch
		{
		}

		// 进门先做内存体检：模型文件 + n_ctx 512 的 KV/计算缓冲预算，
		// 超过可用内存 60% 就根本别加载（之前就是加载成功、生成时被系统杀掉，没有日志）。
		string why = "";
		bool admit = false;
		try { admit = NativeLlama.AdmitLocalModel(out why); }
		catch (Exception ex) { admit = false; why = "内存体检失败：" + ex.Message; }
		try { App.LogNote("本地生成 内存体检 => " + (admit ? "通过 " : "拒绝 ") + why); } catch { }
		if (!admit)
		{
			try { if (_localCheck != null) _localCheck.IsChecked = false; } catch { }
			AddBubble("assistant", "本地模型这次没有运行：\n" + why);
			return;
		}

		// 模型 > 800MB：iPhone 内存不够时会在生成阶段被系统直接杀掉（没有任何报错）。
		// 只提示、不强制阻止——用户点了「仍然生成」就照常走。
		if (modelMB > 800)
		{
			bool go = true;
			try
			{
				go = await DisplayAlert("模型较大（" + modelMB + " MB）",
					"这个模型超过 800 MB，iPhone 内存不足时会在生成阶段直接闪退（没有报错信息）。\n"
					+ "建议改用 Qwen2.5-0.5B（约 400 MB）这类小模型。\n\n仍然要生成吗？",
					"仍然生成", "先不生成");
			}
			catch
			{
				go = true;   // 弹窗本身失败就不拦
			}
			if (!go)
			{
				try { App.LogNote("本地生成 用户取消(模型=" + modelMB + " MB > 800 MB)"); } catch { }
				AddBubble("assistant", "已取消。可以在「📦 模型」里换一个更小的模型（如 Qwen2.5-0.5B）再试，"
					+ "或继续用联网 AI。");
				return;
			}
		}

		Label view = AddBubbleOnly("assistant", "🤖 本地模型" + (model.Length > 0 ? "（" + model + "）" : "") + " 生成中…（纯 CPU，可能要几十秒）");
		_busy.IsVisible = true;
		_busy.IsRunning = true;
		bool timedOut = false;   // 超时后不能在 finally 里 Unload（原生还在跑，强杀句柄就是段错误）
		try
		{
			try
			{
				App.LogNote("准备加载本地模型(模型=" + modelMB + " MB, n_ctx=" + NativeLlama.DefaultContextSize
					+ ", n_threads=" + NativeLlama.DefaultThreads + ", 物理内存=" + NativeLlama.PhysicalMemoryMB() + " MB)");
			}
			catch
			{
			}
			bool ok = await NativeLlama.EnsureLoadedAsync(NativeLlama.DefaultContextSize);
			try { App.LogNote("模型加载返回 ok=" + ok + " 错误=" + (NativeLlama.LastError ?? "")); } catch { }
			if (!ok)
			{
				SetBubble(view, "本地模型加载失败：文件可能不是 .gguf，或模型太大内存不够。");
				return;
			}
			// 数据上下文必须异步取：在 UI 线程上同步等 LoadAsync 会死锁（iOS 直接杀进程）
			string dataCtx = await BuildLocalDataContextAsync(text);
			string prompt = BuildLocalPrompt(text, dataCtx);

			// 生成前的最后一条面包屑：闪退时日志停在这里 = 死在 qf_generate 里面
			try
			{
				App.LogNote("本地生成 调用前(模型=" + modelMB + " MB, n_ctx=" + NativeLlama.DefaultContextSize
					+ ", max=" + NativeLlama.DefaultMaxTokens + ", 提示词=" + prompt.Length + "字符)");
			}
			catch
			{
			}
			// 生成放后台线程（Task.Run）+ 硬超时 60 秒：qf_generate 是同步原生调用、没法从托管侧取消，
			// 超时后就不再等它，UI 立刻恢复；但此时千万不能 qf_free（原生还在用这个句柄，
			// 强杀就是野指针段错误＝又一次「无日志闪退」），等它自己返回后再释放。
			Task<string> genTask = Task.Run(delegate { return NativeLlama.Generate(prompt, NativeLlama.DefaultMaxTokens, null); });
			Task first = await Task.WhenAny(genTask, Task.Delay(TimeSpan.FromSeconds(60)));
			if (first != genTask)
			{
				timedOut = true;
				try { App.LogNote("本地生成 超时(60秒)，放弃等待，模型在后台跑完后释放"); } catch { }
				SetBubble(view, "本地生成超过 60 秒还没出结果，已放弃这次请求。\n"
					+ "· 换更小的模型（建议 Qwen2.5-0.5B，约 400 MB）\n"
					+ "· 生成时别锁屏/切后台，iOS 会降频甚至冻结进程");
				_ = genTask.ContinueWith(delegate { try { NativeLlama.Unload(); } catch { } });
				return;
			}
			string reply = await genTask;
			try
			{
				App.LogNote("本地生成 返回(字符=" + (reply != null ? reply.Length : 0)
					+ ", 已出=" + NativeLlama.LastOutputChars + ", 错误=" + (NativeLlama.LastError ?? "") + ")");
			}
			catch
			{
			}
			if (string.IsNullOrWhiteSpace(reply))
			{
				SetBubble(view, "本地模型没有出字：\n· " + NativeLlama.LastErrorText()
					+ "\n\n如果是提示词太长，重启 App 再试；如果是模板不匹配，换 1.5B/3B 试试。");
				return;
			}
			reply = reply.Trim();
			SetBubble(view, reply);
			AddHistory("assistant", reply);
			_lastReply = reply;
		}
		catch (Exception ex)
		{
			// 能进这里的只有托管异常：原生段错误 / jetsam OOM 不会走到 catch
			try { App.LogNote("本地生成 托管异常：" + ex.GetType().Name + " " + ex.Message); } catch { }
			SetBubble(view, "本地推理出错：" + ex.Message);
		}
		finally
		{
			// 每轮结束释放原生句柄：否则第二次提问复用上下文会直接崩（原生 abort，catch 不到）
			try { App.LogNote("本地生成 结束，" + (timedOut ? "超时后等后台跑完再释放" : "释放模型")); } catch { }
			if (!timedOut) { try { NativeLlama.Unload(); } catch { } }
			_busy.IsRunning = false;
			_busy.IsVisible = false;
		}
	}

	/// <summary>本地推理的「实验功能」风险提示（每次打开入口、每次勾选都先弹一次）。</summary>
	private void WarnLocalExperimental()
	{
		RunSafe(WarnLocalExperimentalAsync, "本地模型风险提示");
	}

	private async Task WarnLocalExperimentalAsync()
	{
		try
		{
			await DisplayAlert("本地模型（实验）",
				"本地推理在本机可能闪退，出问题请关掉。\n\n"
				+ "· 这是实验功能：默认隐藏，只有你在「⚙️ AI 设置」里打开「显示本地模型（实验）」才会出现\n"
				+ "· 如果勾选后还是闪退，请把那个开关关掉——AI 页会完全走联网/本地知识库，不再碰本地推理",
				"知道了");
		}
		catch
		{
		}
	}

	/// <summary>
	/// 用户手动勾选/取消「本地模型（离线）」。
	/// 勾选时先弹风险提示，再做内存体检（模型 + n_ctx 512 的 KV 预算 vs 可用内存），不通过就直接取消勾选、
	/// 弹提示，绝不尝试 qf_load——之前「加载成功、生成闪退」就是从这一步开始的。
	/// 通过才后台加载（不占 UI 线程），加载失败也自动取消勾选。
	/// </summary>
	private async Task OnLocalCheckedAsync(bool on)
	{
		if (!on)
		{
			try { App.LogNote("本地模型 取消勾选（不加载）"); } catch { }
			return;
		}
		// 每次勾选都先提示：本地推理可能闪退
		await WarnLocalExperimentalAsync();
		string why = "";
		bool admit = false;
		try { admit = NativeLlama.AdmitLocalModel(out why); }
		catch (Exception ex) { admit = false; why = "内存体检失败：" + ex.Message; }
		try { App.LogNote("本地模型 内存体检 => " + (admit ? "通过 " : "拒绝 ") + why); } catch { }
		if (!admit)
		{
			// 体检不通过：把勾去掉，弹提示；这一步完全不碰原生，不可能崩
			try { if (_localCheck != null) _localCheck.IsChecked = false; } catch { }
			try { await DisplayAlert("本地模型不可用", why, "好"); } catch { }
			return;
		}
		try { _busy.IsVisible = true; _busy.IsRunning = true; } catch { }
		bool loaded = false;
		try
		{
			loaded = await NativeLlama.EnsureLoadedAsync(NativeLlama.DefaultContextSize);
		}
		catch (Exception ex)
		{
			try { App.LogNote("本地模型 加载异常：" + ex.GetType().Name + " " + ex.Message); } catch { }
		}
		finally
		{
			try { _busy.IsRunning = false; _busy.IsVisible = false; } catch { }
		}
		try { App.LogNote("本地模型 加载返回 ok=" + loaded + " 错误=" + (NativeLlama.LastError ?? "")); } catch { }
		try { RefreshLocalState(); } catch { }
		if (!loaded)
		{
			try { if (_localCheck != null) _localCheck.IsChecked = false; } catch { }
			try
			{
				await DisplayAlert("本地模型加载失败",
					(NativeLlama.LastError ?? "") + "\n\n建议换更小的模型（Qwen2.5-0.5B，约 400 MB）。", "好");
			}
			catch
			{
			}
		}
	}

	/// <summary>只画气泡、返回可改写的 Label（生成过程中要原地更新）。</summary>
	private Label AddBubbleOnly(string role, string text)
	{
		try
		{
			bool user = role == "user";
			Border b = new Border
			{
				BackgroundColor = user ? Color.FromArgb("#E8F0FF") : Color.FromArgb("#F7F9FC"),
				Stroke = Color.FromArgb("#E3E9F2"),
				StrokeThickness = 1,
				StrokeShape = new RoundRectangle { CornerRadius = 10 },
				Padding = new Thickness(10, 8),
				HorizontalOptions = user ? LayoutOptions.End : LayoutOptions.Start
			};
			// 和普通气泡一样用 Label：Editor(AutoSize) 在 ScrollView 里测量会过期，
			// 生成中边写边长的场景最容易把内容高度算小（结果就是滚不到底）。
			Label ed = new Label
			{
				Text = text ?? "",
				FontSize = 13,
				TextColor = TitleColor,
				LineBreakMode = LineBreakMode.WordWrap,
				HorizontalOptions = LayoutOptions.Fill
			};
			b.Content = ed;
			_log.Children.Add(b);
			ScrollToLatest(true, false);   // 「生成中…」气泡也要贴底
			return ed;
		}
		catch (Exception ex)
		{
			LogSoft(ex, "添加生成中气泡");
			return null;
		}
	}

	private static void SetBubble(Label ed, string text)
	{
		if (ed == null) return;
		try { ed.Text = text ?? ""; } catch { }
	}

	private void AddHistory(string role, string text)
	{
		try
		{
			_history.Add(new[] { role, text ?? "" });
			// 只留最近 MaxHistoryEntries 条：文件无限长会让下次进页面越来越慢
			while (_history.Count > MaxHistoryEntries) _history.RemoveAt(0);
			SaveHistory();
		}
		catch (Exception ex)
		{
			LogSoft(ex, "写会话历史");
		}
	}

	/// <summary>本地模型没工具调用能力，用一段紧凑的对话提示词。</summary>
	private string BuildLocalPrompt(string userText, string dataCtx)
	{
		string model = "";
		try { model = System.IO.Path.GetFileName(NativeLlama.ModelPath() ?? "").ToLowerInvariant(); } catch { }
		// Qwen2.5 用 ChatML；不用模板直接「用户：/助手：」的话，小模型会把这当成普通文本续写，
		// 输出代码或胡话（实测 1.5B 就是这样）
		bool chatml = model.Contains("qwen") || model.Contains("chatml") || model.Contains("internlm") || model.Contains("yi-");
		string sys = "你是「AI数据大师」App 里的助手，运行在手机本地的轻量模型上。"
			+ "回答用简洁的中文，先给结论，别啰嗦。只根据用户给出的话和 App 里的数据回答；"
			+ "不确定就直说不知道，不要编造来历、数字或结论。";
		try
		{
			QFApp.Services.DrawType dt = DrawRepo.Cur;
			sys += "【当前彩种】" + (dt != null ? dt.Name : "未知")
				+ (dt != null && dt.IsSsc ? "（时时彩：每期5个0~9数字，无特码/生肖；预测按5位数字给候选）" : "（六合彩：6平码+1特码01~49；可预测特码/生肖/尾数）")
				+ "；问到别的彩种就提醒用户回首页切换，不要拿当前数据硬套。";
		}
		catch
		{
		}
		// 本地模型没有工具调用，把「最近 N 期 + 能算的先算好」直接塞进系统提示
		if (!string.IsNullOrEmpty(dataCtx)) sys += "\n" + dataCtx;
		StringBuilder sb = new StringBuilder();
		int from = Math.Max(0, _history.Count - 6);
		if (chatml)
		{
			sb.Append("<|im_start|>system\n").Append(sys).Append("<|im_end|>\n");
			for (int i = from; i < _history.Count; i++)
			{
				if (_history[i] == null || _history[i].Length < 2) continue;
				sb.Append("<|im_start|>").Append(_history[i][0] == "user" ? "user" : "assistant").Append('\n')
				  .Append(_history[i][1]).Append("<|im_end|>\n");
			}
			sb.Append("<|im_start|>user\n").Append(userText).Append("<|im_end|>\n");
			sb.Append("<|im_start|>assistant\n");
		}
		else
		{
			sb.Append(sys).Append("\n");
			for (int i = from; i < _history.Count; i++)
			{
				if (_history[i] == null || _history[i].Length < 2) continue;
				sb.Append(_history[i][0] == "user" ? "用户：" : "助手：").Append(_history[i][1]).Append('\n');
			}
			sb.Append("用户：").Append(userText).Append('\n');
			sb.Append("助手：");
		}
		string prompt = sb.ToString();
		// n_ctx 现在只有 512（约 512 个 token），中文大致 1 字 1 token，还要给 128 个输出 token
		// 留位置，所以提示词压在 600 字符内。超了保留「头部系统提示 + 尾部最近的对话」——
		// 提示词太长会让 qf_tokenize 返回负数，界面就只剩一句「本地模型没有出字」。
		const int LocalPromptCharCap = 600;
		if (prompt.Length > LocalPromptCharCap)
		{
			int head = 200;
			int tail = LocalPromptCharCap - head - 5;
			prompt = prompt.Substring(0, head) + "\n…\n" + prompt.Substring(prompt.Length - tail);
		}
		return prompt;
	}

	private string LocalStateText()
	{
		try
		{
			// 这里只做「纯托管」判断：EngineLinked 是编译期常量，ModelPath() 只读文件系统，
			// 不再调 qf_context_size(NULL) 那种会把进程弄崩的原生探测。
			if (!NativeLlama.EngineLinked) return "引擎未编入本包（需本地引擎包）";
			string path = NativeLlama.ModelPath();
			if (string.IsNullOrEmpty(path)) return "引擎已链接，但没有 >50MB 的 .gguf";
			return "就绪：" + System.IO.Path.GetFileName(path);
		}
		catch (Exception ex)
		{
			LogSoft(ex, "读取本地模型状态");
			return "状态未知（见 XY\\崩溃日志.txt）";
		}
	}

	/// <summary>
	/// 「本地模型（离线）」入口是否隐藏。默认 true（隐藏）：这台机器上本地推理必闪退，
	/// 默认状态下 AI 页完全走联网/本地知识库，不引用任何 NativeLlama 成员。
	/// 优先级：读取失败也按隐藏处理（宁可看不到入口，也不要误加载原生库）。
	/// </summary>
	private static bool LocalEntryHidden
	{
		get
		{
			try
			{
				// 老版本里 ai_local_hidden 存的是「隐藏」开关（默认 false）。为了这次改成「默认隐藏」
				// 不被老值（false）顶掉，做一次性迁移：没写过新标记的机器先强制设为隐藏。
				if (!Microsoft.Maui.Storage.Preferences.Get("ai_local_migrated_v2", false))
				{
					Microsoft.Maui.Storage.Preferences.Set("ai_local_hidden", true);
					Microsoft.Maui.Storage.Preferences.Set("ai_local_migrated_v2", true);
				}
				return Microsoft.Maui.Storage.Preferences.Get("ai_local_hidden", true);
			}
			catch
			{
				// 读不到就按隐藏处理（宁可看不到入口，也不要误加载原生库）
				return true;
			}
		}
	}

	/// <summary>崩溃日志的完整路径（和 App.LogNote 写的是同一个文件）。</summary>
	private static string CrashLogPath
	{
		get
		{
			try { return System.IO.Path.Combine(Services.XyDirs.Cfg("崩溃日志.txt")); }
			catch { return ""; }
		}
	}

	/// <summary>
	/// 「⟳ 更新 AI 配置」：立刻拉一次远端 ai.json（12 秒超时），
	/// 提示只有三种 —— 已更新到 vN / 已是最新 / 失败（失败时旧配置原样保留）。
	/// 拉取/校验/写盘/记日志全在 <see cref="AiConfig.UpdateAsync"/> 里，这里只负责点一下和提示。
	/// </summary>
	private async Task RefreshAiConfigAsync()
	{
		AiConfig.UpdateResult r;
		try
		{
			r = await AiConfig.UpdateAsync("手动");
		}
		catch (Exception ex)
		{
			LogSoft(ex, "更新 AI 配置");
			r = new AiConfig.UpdateResult
			{
				Status = AiConfig.UpdateStatus.Failed,
				Message = "失败：" + ex.Message
			};
		}
		try { App.LogNote("AI 配置：" + r.Message); } catch { }
		await DisplayAlert("AI 配置", r.Message, "好");
	}

	/// <summary>把崩溃日志用系统分享发出去（用户可以直接发给开发者），失败就说清楚去「文件」App 找。</summary>
	private async Task ExportCrashLogAsync()
	{
		try
		{
			string path = CrashLogPath;
			if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
			{
				await DisplayAlert("还没有崩溃日志", "现在没有日志文件。等下次出问题后再点「📤 导出崩溃日志」。", "好");
				return;
			}
			long len = 0;
			try { len = new System.IO.FileInfo(path).Length; } catch { }
			if (len == 0)
			{
				await DisplayAlert("日志是空的", "现在日志文件里还没有内容。", "好");
				return;
			}
			try { App.LogNote("导出崩溃日志（" + len + " 字节）"); } catch { }
			await Microsoft.Maui.ApplicationModel.DataTransfer.Share.Default.RequestAsync(
				new Microsoft.Maui.ApplicationModel.DataTransfer.ShareFileRequest
				{
					Title = "AI数据大师 崩溃日志",
					File = new Microsoft.Maui.ApplicationModel.DataTransfer.ShareFile(path)
				});
		}
		catch (Exception ex)
		{
			try { App.LogNote("导出崩溃日志 失败：" + ex.GetType().Name + " " + ex.Message); } catch { }
			try
			{
				await DisplayAlert("导出失败",
					ex.Message + "\n\n也可以在「文件」App 里找到 XY\\崩溃日志.txt 手动发。", "好");
			}
			catch
			{
			}
		}
	}

	/// <summary>清空崩溃日志（只删这一个文件，不动其它数据）。</summary>
	private void ClearCrashLog()
	{
		try
		{
			string path = CrashLogPath;
			if (!string.IsNullOrEmpty(path) && System.IO.File.Exists(path)) System.IO.File.Delete(path);
			App.LogNote("崩溃日志 已清空");
			RunSafe(() => DisplayAlert("已清空", "崩溃日志已清空，下次记录从空开始。", "好"), "清空日志提示");
		}
		catch (Exception ex)
		{
			LogSoft(ex, "清空崩溃日志");
			ShowError("清空日志失败：" + ex.Message);
		}
	}

	private void RefreshLocalState()
	{
		try { App.LogNote("刷新本地状态 开始"); } catch { }
		try
		{
			if (_localState == null) return;
			bool avail = false;
			try
			{
				avail = NativeLlama.IsAvailable;
			}
			catch (Exception ex)
			{
				LogSoft(ex, "查询本地模型可用性");
			}
			_localState.Text = LocalStateText();
			_localState.TextColor = avail ? Color.FromArgb("#1F9D55") : SubColor;
			if (_localCheck != null)
			{
				// 只控制「能不能勾」，绝不自动帮用户勾上：
				// 勾上就意味着要加载几百 MB 模型，一进页面就干这个是被系统杀掉的高风险动作。
				_localCheck.IsEnabled = avail;
			}
		}
		catch (Exception ex)
		{
			LogSoft(ex, "刷新本地状态");
			ShowFatal("本地模型状态检查失败：" + ex.Message);
		}
	}

	/// <summary>开奖记录卡片：跟主页一样彩色球+生肖，列出全部彩种最新一期；当前彩种高亮，可刷新/自动刷新。</summary>
	private View BuildDrawPanel()
	{
		Grid head = new Grid { ColumnSpacing = 6 };
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
		Label title = new Label { Text = "📊 开奖记录（全部彩种）", FontSize = 11.5, FontAttributes = FontAttributes.Bold, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center };
		_drawRefreshBtn = new Button
		{
			Text = "⟳ 刷新",
			FontSize = 10.5,
			HeightRequest = 26,
			MinimumHeightRequest = 26,
			Padding = new Thickness(8, 0),
			CornerRadius = 7,
			BackgroundColor = Color.FromArgb("#EAF1FF"),
			TextColor = Color.FromArgb("#1B3A8B"),
			VerticalOptions = LayoutOptions.Center
		};
		_drawRefreshBtn.Clicked += async delegate { await RefreshDrawPanelAsync(true); };
		head.Add(title, 0, 0);
		head.Add(_drawRefreshBtn, 1, 0);
		VerticalStackLayout v = new VerticalStackLayout { Spacing = 2 };
		v.Children.Add(head);
		v.Children.Add(_drawLiveTime);
		v.Children.Add(_drawListHost);
		return new Border
		{
			BackgroundColor = Colors.White,
			Stroke = Color.FromArgb("#E3E8EF"),
			StrokeThickness = 1,
			StrokeShape = new RoundRectangle { CornerRadius = 10 },
			Padding = new Thickness(7, 5),
			Margin = new Thickness(0, 2, 0, 2),
			Content = v
		};
	}

	/// <summary>号码 → 当年生肖（和主页球下生肖同一口径）。</summary>
	private static string ZodiacForBall(int n, int year)
	{
		try
		{
			string[] sxs = MxyEngine.ShengXiaoNames(year);
			int idx = MxyEngine.ShengXiaoOf(n);
			if (sxs != null && sxs.Length >= 12 && idx >= 1 && idx <= 12) return sxs[idx - 1];
		}
		catch { }
		return "";
	}

	/// <summary>小号号码球（和主页一样：波色圆球 + 下方生肖；特别号黄边）。</summary>
	private static View MiniBall(int n, bool special, int year)
	{
		VerticalStackLayout box = new VerticalStackLayout { Spacing = 0, WidthRequest = 25 };
		Border b = new Border
		{
			BackgroundColor = ResultPanel.BallColorOf(n),
			Stroke = special ? Color.FromArgb("#FFD60A") : Color.FromArgb("#FFFFFF"),
			StrokeThickness = special ? 1.6 : 1,
			StrokeShape = new RoundRectangle { CornerRadius = 11 },
			WidthRequest = 22,
			HeightRequest = 22,
			HorizontalOptions = LayoutOptions.Center
		};
		b.Content = new Label
		{
			Text = n.ToString("00"),
			FontSize = 9.5,
			FontAttributes = FontAttributes.Bold,
			TextColor = Colors.White,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center
		};
		box.Children.Add(b);
		string z = ZodiacForBall(n, year);
		box.Children.Add(new Label { Text = z, FontSize = 7.5, TextColor = SubColor, HorizontalOptions = LayoutOptions.Center });
		return box;
	}

	/// <summary>一行彩种最新开奖：彩种名 + 期号 + 彩色球+生肖（当前彩种蓝底高亮；左右可滑，长期号不挤）。</summary>
	private View BuildDrawRow(DrawType t, Draw latest, bool current)
	{
		Grid row = new Grid { ColumnSpacing = 4, Padding = new Thickness(current ? 5 : 2, 2, 2, 2), BackgroundColor = current ? Color.FromArgb("#EAF1FF") : Colors.Transparent };
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(70) });
		row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
		row.Add(new Label
		{
			Text = (current ? "▶ " : "") + (t != null ? t.Name : "?"),
			FontSize = 10,
			FontAttributes = current ? FontAttributes.Bold : FontAttributes.None,
			TextColor = current ? Color.FromArgb("#1B3A8B") : TitleColor,
			VerticalOptions = LayoutOptions.Center,
			LineBreakMode = LineBreakMode.TailTruncation
		}, 0, 0);
		if (latest == null)
		{
			row.Add(new Label { Text = "暂无数据", FontSize = 10, TextColor = SubColor, VerticalOptions = LayoutOptions.Center }, 1, 0);
			return row;
		}
		int yr = 2026;
		try { if (!string.IsNullOrEmpty(latest.Date) && latest.Date.Length >= 4) int.TryParse(latest.Date.Substring(0, 4), out yr); } catch { }
		HorizontalStackLayout hs = new HorizontalStackLayout { Spacing = 1, VerticalOptions = LayoutOptions.Center };
		hs.Children.Add(new Label { Text = DrawText.Period(latest) + "期", FontSize = 9.5, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center, Margin = new Thickness(0, 0, 3, 0) });
		int bc = latest.BallCount > 0 && latest.BallCount <= latest.Balls.Length ? latest.BallCount : 7;
		for (int k = 0; k < bc && k < latest.Balls.Length; k++)
		{
			bool sp = bc == 7 && k == 6;
			if (sp) hs.Children.Add(new Label { Text = "+", FontSize = 12, TextColor = Color.FromArgb("#9AA6B2"), VerticalOptions = LayoutOptions.Center, Margin = new Thickness(1, 0, 1, 0) });
			hs.Children.Add(MiniBall(latest.Balls[k], sp, yr));
		}
		row.Add(new ScrollView { Orientation = ScrollOrientation.Horizontal, HorizontalScrollBarVisibility = ScrollBarVisibility.Never, Content = hs }, 1, 0);
		return row;
	}

	/// <summary>读所有彩种的最新一期（当前彩种用内存里的实时数据；其它彩种读本地/包内，不联网）。</summary>
	private async Task<List<(DrawType T, Draw Latest)>> LoadAllLatestAsync()
	{
		List<(DrawType T, Draw Latest)> list = new List<(DrawType, Draw)>();
		try
		{
			foreach (DrawType t in DrawRepo.Types)
			{
				if (t == null) continue;
				List<Draw> rows = null;
				if (t == DrawRepo.Cur) rows = DrawStore.Rows;
				if (rows == null || rows.Count == 0)
				{
					try
					{
						string txt = await DrawRepo.LoadForAsync(t);
						rows = string.IsNullOrEmpty(txt) ? new List<Draw>() : DrawStore.Parse(txt);
					}
					catch { rows = new List<Draw>(); }
				}
				Draw latest = rows != null && rows.Count > 0 ? rows[rows.Count - 1] : null;
				list.Add((t, latest));
			}
		}
		catch { }
		return list;
	}

	private void RenderAllDraws(List<(DrawType T, Draw Latest)> all)
	{
		try
		{
			_drawListHost.Children.Clear();
			if (all == null) return;
			foreach (var it in all) _drawListHost.Children.Add(BuildDrawRow(it.T, it.Latest, it.T == DrawRepo.Cur));
		}
		catch { }
	}

	/// <summary>刷新开奖记录：forceOnline=true 走联网（点「⟳ 刷新」，当前彩种 + 5分钟彩种）；false 读本地/按间隔自动补最新。</summary>
	private async Task RefreshDrawPanelAsync(bool forceOnline, bool silent = false)
	{
		if (_drawRefreshing) return;
		_drawRefreshing = true;
		try
		{
			if (!silent)
			{
				try { if (_drawRefreshBtn != null) { _drawRefreshBtn.IsEnabled = false; _drawRefreshBtn.Text = "刷新中…"; } } catch { }
			}
			try
			{
				if (forceOnline)
				{
					int keep = DrawRepo.Current;
					try
					{
						try { await DrawRepo.UpdateCurrentAsync(true, 3); } catch { }
						// 顺手更新其它 5 分钟彩种（澳门5分/宾果）；每日彩种不重复联网，避免拖慢
						for (int i = 0; i < DrawRepo.Types.Count; i++)
						{
							if (i == keep) continue;
							DrawType ot = DrawRepo.Types[i];
							if (ot == null || ot.AutoRefreshSeconds <= 0) continue;
							try { DrawRepo.Current = i; await DrawRepo.UpdateCurrentAsync(true, 3); } catch { }
						}
					}
					finally { DrawRepo.Current = keep; }
					try { await DrawStore.LoadAsync(true); } catch { }
				}
				else
				{
					try
					{
						if (DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
						else await DrawStore.LoadAsync(false);
					}
					catch { }
				}
			}
			catch { }
			RefreshDrawTypeBanner();
			List<(DrawType T, Draw Latest)> all = await LoadAllLatestAsync();
			RenderAllDraws(all);
			int okCount = 0;
			foreach (var it in all) if (it.Latest != null) okCount++;
			_drawLiveTime.Text = "当前 " + (DrawRepo.Cur != null ? DrawRepo.Cur.Name : "?") + " · " + okCount + "/" + DrawRepo.Types.Count + " 个彩种有数据 · 更新 " + DateTime.Now.ToString("HH:mm:ss") + " · 每 60 秒自动刷新";
			_drawLiveTime.TextColor = SubColor;
			if (forceOnline && (DrawStore.Rows == null || DrawStore.Rows.Count == 0))
			{
				string err = DrawRepo.LastFailText ?? "";
				if (err.Length > 100) err = err.Substring(0, 100) + "…";
				try
				{
					_drawLiveTime.Text = "刷新失败：" + (err.Length > 0 ? err : "拉不到开奖数据，可回主页刷新");
					_drawLiveTime.TextColor = Color.FromArgb("#FF3B30");
				}
				catch { }
			}
		}
		finally
		{
			_drawRefreshing = false;
			if (!silent)
			{
				try { if (_drawRefreshBtn != null) { _drawRefreshBtn.IsEnabled = true; _drawRefreshBtn.Text = "⟳ 刷新"; } } catch { }
			}
		}
	}

	/// <summary>AI 页可见时每 60 秒自动刷新当前彩种开奖，并重绘全部彩种最新记录。</summary>
	private void StartDrawTimer()
	{
		try
		{
			if (_drawTimer != null) _drawTimer.Stop();
			_drawTimer = Dispatcher.CreateTimer();
			_drawTimer.Interval = TimeSpan.FromSeconds(60);
			_drawTimer.Tick += async delegate
			{
				try
				{
					if (!IsVisible || _drawRefreshing) return;
					await RefreshDrawPanelAsync(false, true);
				}
				catch { }
			};
			_drawTimer.Start();
		}
		catch { }
	}

	private void StopDrawTimer()
	{
		try { if (_drawTimer != null) _drawTimer.Stop(); } catch { }
	}

	/// <summary>刷新 AI 页「当前彩种」条（与主页当前彩种联动）。</summary>
	private void RefreshDrawTypeBanner()
	{
		try
		{
			QFApp.Services.DrawType t = DrawRepo.Cur;
			string name = t != null && !string.IsNullOrEmpty(t.Name) ? t.Name : "未选择";
			_drawTypeBanner.Text = "🎯 当前彩种：" + name + "　｜　AI 只读这个彩种最近 20 期开奖（在主页切换彩种后自动跟随）";
		}
		catch
		{
			try { _drawTypeBanner.Text = "🎯 当前彩种：未知（到主页选择彩种）"; } catch { }
		}
	}

	protected override void OnAppearing()
	{
		try { App.LogNote("AI页 OnAppearing 开始"); } catch { }
		// 用户要求：AI 窗口接上主页选中的彩种 —— 每次进页面都确保开奖库是当前彩种，并刷新开奖记录卡片
		try { RefreshDrawTypeBanner(); } catch { }   // 当前彩种条同步（主页切了彩种，进 AI 页立刻显示）
		try { _ = RefreshDrawPanelAsync(false, true); } catch { }   // 开奖记录：全部彩种最新 + 当前彩种实时
		try { StartDrawTimer(); } catch { }
		// 基类调用也要兜：iOS 上 OnAppearing 里抛异常是「整页闪退」的经典触发点，
		// 而且 MAUI 自己的 async void 包装会把异常直接抛到未处理异常里。
		try
		{
			base.OnAppearing();
		}
		catch (Exception ex)
		{
			LogSoft(ex, "OnAppearing 基类");
		}
		// 本地推理入口默认隐藏：隐藏时这一整段都不执行，OnAppearing 不调用任何 NativeLlama 成员
		// （包括 EngineLinked / IsAvailable / ModelPath）——没本地引擎时页面就是纯联网那条路。
		if (!LocalEntryHidden)
		{
			// 「每次出现都先提示」：构造时已经提示过的那一次不重复，之后每次回到这一页都提示
			if (_localWarnedOnBuild) _localWarnedOnBuild = false;
			else WarnLocalExperimental();
			try
			{
				RefreshLocalState();
			}
			catch (Exception ex)
			{
				LogSoft(ex, "OnAppearing 刷新本地状态");
				ShowFatal("刷新本地模型状态失败：" + ex.Message);
			}
			// 每次进页面都回到「未勾选 + 不占内存」：本地模型必须用户手动勾选才会加载。
			try
			{
				if (_localCheck != null && _localCheck.IsChecked) _localCheck.IsChecked = false;
				NativeLlama.Unload();
			}
			catch (Exception ex)
			{
				LogSoft(ex, "OnAppearing 复位本地模型");
			}
		}
		// 进页面默认显示最新一条消息：首次进入强制贴底（不受「用户上翻」限制），
		// 之后切页签回来则按当前是否在底部决定，不打断正在看的历史。
		try
		{
			if (!_firstShown)
			{
				_firstShown = true;
				_autoScroll = true;
				ScrollToLatest(false, true);
			}
			else
			{
				ScrollToLatest(false, false);
			}
		}
		catch (Exception ex)
		{
			LogSoft(ex, "OnAppearing 滚动到最新");
		}
		try { App.LogNote("AI页 OnAppearing 完成"); } catch { }
#if IOS
		// iOS 键盘是浮层：不自己抬，输入栏就会被压在键盘底下（发送键看不见）。
		try
		{
			if (_kbShow == null)
			{
				_kbShow = UIKit.UIKeyboard.Notifications.ObserveWillShow(delegate (object s2, UIKit.UIKeyboardEventArgs e)
				{
					try { LiftBottomBar(e.FrameEnd.Height); } catch { }
				});
				_kbHide = UIKit.UIKeyboard.Notifications.ObserveWillHide(delegate (object s2, UIKit.UIKeyboardEventArgs e)
				{
					try { LiftBottomBar(0); } catch { }
				});
			}
		}
		catch (Exception ex)
		{
			LogSoft(ex, "注册键盘事件");
		}
#endif
	}

	/// <summary>离开页面时把键盘订阅解掉，避免订阅堆到被释放的控件上（iOS 上也会崩）。</summary>
	protected override void OnDisappearing()
	{
		try { StopDrawTimer(); } catch { }
		try
		{
			base.OnDisappearing();
		}
		catch (Exception ex)
		{
			LogSoft(ex, "OnDisappearing 基类");
		}
#if IOS
		try
		{
			if (_kbShow != null) { _kbShow.Dispose(); _kbShow = null; }
			if (_kbHide != null) { _kbHide.Dispose(); _kbHide = null; }
		}
		catch (Exception ex)
		{
			LogSoft(ex, "注销键盘事件");
		}
#endif
	}

	/// <summary>把底部输入栏抬到键盘上方。</summary>
	private void LiftBottomBar(double keyboardHeight)
	{
		try
		{
			Microsoft.Maui.ApplicationModel.MainThread.BeginInvokeOnMainThread(delegate
			{
				if (_bottomBar == null) return;
				// 键盘高度包含底部安全区，减太多会把输入栏顶太高；这里按安全区 + 少量余量修正
				double safe = 0;
#if IOS
				try { safe = UIKit.UIApplication.SharedApplication.KeyWindow.SafeAreaInsets.Bottom; } catch { }
#endif
				double lift = keyboardHeight > 0 ? Math.Max(0, keyboardHeight - safe - 6) : 0;
				_bottomBar.Margin = new Thickness(0, 0, 0, lift);
				// 键盘顶起来、对话区变矮：在底部的话跟着滚到最新，别让最后一条被挡住
				ScrollToLatest(false, false);
			});
		}
		catch
		{
		}
	}

	/// <summary>
	/// 弹窗页要包一层 NavigationPage：直接 PushModalAsync(页面) 的话没有导航栏，
	/// 页面上的「返回」ToolbarItem 根本不显示（模型页/资料页就出现过「没有返回」）。
	/// </summary>
	private static Page Modal(Page inner)
	{
		NavigationPage np = new NavigationPage(inner)
		{
			BarBackgroundColor = Colors.White,
			BarTextColor = Color.FromArgb("#1F2A36")
		};
		return np;
	}

	/// <summary>
	/// 本地模型没有工具调用能力，所以这里把「当前彩种最近 N 期」直接拼进提示词，
	/// 并且对「连肖/连码」这类有明显算法的问法先在本机算好，再让模型解释。
	/// </summary>
	private async System.Threading.Tasks.Task<string> BuildLocalDataContextAsync(string question)
	{
		try
		{
			if (DrawStore.LoadedType != DrawRepo.Current) await DrawStore.LoadAsync(true);
			List<Draw> rows = DrawStore.Rows;
			if (rows.Count == 0) return "";
			int n = 8;
			System.Text.RegularExpressions.Match m = System.Text.RegularExpressions.Regex.Match(question ?? "", @"(\d{1,2})\s*期");
			// 512 上下文塞不下 20 期：默认只喂最近 8 期（多问也最多 10 期），
			// 否则提示词必超长，native 侧截断后系统提示就没了，模型只会胡答。
			if (m.Success) { int v; if (int.TryParse(m.Groups[1].Value, out v) && v >= 3 && v <= 10) n = v; }
			if (n > rows.Count) n = rows.Count;

			bool sscMode = DrawRepo.Cur != null && DrawRepo.Cur.IsSsc;
			StringBuilder sb = new StringBuilder();
			sb.Append("【本机数据】彩种：").Append(DrawRepo.Cur != null ? DrawRepo.Cur.Name : "")
			  .Append("，共 ").Append(rows.Count).Append(" 期。下面是最近 ").Append(n).Append(sscMode ? " 期（期号 5个数字：万千百十个）：\n" : " 期（期号 生肖(按开奖顺序)）：\n");
			for (int i = rows.Count - n; i < rows.Count; i++)
			{
				Draw d = rows[i];
				sb.Append(DrawText.Period(d)).Append("  ");
				if (sscMode)
				{
					int bn = d.BallCount > 0 ? d.BallCount : 5;
					for (int k = 0; k < bn && k < d.Balls.Length; k++)
					{
						if (k > 0) sb.Append(' ');
						sb.Append(d.Balls[k].ToString("00"));
					}
				}
				else
				{
					for (int k = 0; k < 7 && k < d.Balls.Length; k++)
					{
						if (k > 0) sb.Append(' ');
						int z = XyWindow4Core.ValueOf(3, d.Balls[k], ParseYear(d.Date));
						sb.Append(XyClassValue.AnimalName(z));
					}
				}
				sb.Append('\n');
			}

			// 连肖：最近 n 期里每期都出现过的生肖（时时彩没有生肖，跳过）
			bool aboutLian = !sscMode && ((question ?? "").IndexOf("连肖", StringComparison.Ordinal) >= 0
				|| (question ?? "").IndexOf("连续", StringComparison.Ordinal) >= 0);
			if (aboutLian)
			{
				List<HashSet<string>> per = new List<HashSet<string>>();
				for (int i = rows.Count - n; i < rows.Count; i++)
				{
					HashSet<string> set = new HashSet<string>(StringComparer.Ordinal);
					for (int k = 0; k < 7 && k < rows[i].Balls.Length; k++)
					{
						int z = XyWindow4Core.ValueOf(3, rows[i].Balls[k], ParseYear(rows[i].Date));
						set.Add(XyClassValue.AnimalName(z));
					}
					per.Add(set);
				}
				List<string> common = new List<string>();
				for (int v = 1; v <= 12; v++)
				{
					string a = XyClassValue.AnimalName(v);
					bool all = true;
					foreach (HashSet<string> s in per) if (!s.Contains(a)) { all = false; break; }
					if (all) common.Add(a);
				}
				sb.Append("【本机已算】最近 ").Append(n).Append(" 期每期都出现的生肖（连肖）：")
				  .Append(common.Count == 0 ? "没有（没有哪个生肖能连着每期都出）" : string.Join("、", common))
				  .Append("\n");
			}
			sb.Append("回答时直接用这些数据，不要说「无法获取数据」；算法和口径要讲清楚。\n");
			return sb.ToString();
		}
		catch
		{
			return "";
		}
	}

	private static int ParseYear(string date)
	{
		int y;
		if (!string.IsNullOrEmpty(date) && date.Length >= 4 && int.TryParse(date.Substring(0, 4), out y)) return y;
		return DateTime.Now.Year;
	}

	/// <summary>AI 页里直接切换本地模型（不需要跑去模型页）。</summary>
	private async Task PickLocalModelAsync()
	{
		try
		{
			string dir = LocalModelStore.Dir;
			System.IO.Directory.CreateDirectory(dir);
			string[] files = System.IO.Directory.GetFiles(dir, "*.gguf");
			List<string> items = new List<string>();
			List<string> names = new List<string>();
			foreach (string f in files)
			{
				long mb = 0;
				try { mb = new System.IO.FileInfo(f).Length / 1048576; } catch { }
				if (mb < 20) continue;
				names.Add(System.IO.Path.GetFileName(f));
				items.Add(System.IO.Path.GetFileName(f) + "  (" + mb + " MB)");
			}
			if (items.Count == 0)
			{
				await DisplayAlert("还没有模型", "先去「📦 模型」下载或导入一个 .gguf（20 MB 以上才会被认）。", "好");
				return;
			}
			items.Add("⟳ 重新加载当前模型");
			string pick = await Pickers.Choose(this, "选一个本地模型", items);
			if (string.IsNullOrEmpty(pick) || pick == "取消") return;
			if (pick.StartsWith("⟳"))
			{
				// 只释放、不自动加载：加载只由「勾选本地模型」触发（那条路会先做内存体检）
				NativeLlama.Unload();
				try { if (_localCheck != null) _localCheck.IsChecked = false; } catch { }
				RefreshLocalState();
				await DisplayAlert("已释放模型", "模型已从内存释放。要重新加载，请勾选「🤖 本地模型（离线）」，勾选时会先做内存体检。", "好");
				return;
			}
			int idx = items.IndexOf(pick);
			if (idx < 0 || idx >= names.Count) return;
			Microsoft.Maui.Storage.Preferences.Set("local_model_file", names[idx]);
			NativeLlama.Unload();
			try { if (_localCheck != null) _localCheck.IsChecked = false; } catch { }
			RefreshLocalState();
			await DisplayAlert("已切换", names[idx] + "\n要使用它，请勾选「🤖 本地模型（离线）」（勾选时会先做内存体检）。", "好");
		}
		catch (Exception ex)
		{
			await DisplayAlert("切换失败", ex.Message, "好");
		}
	}

	/// <summary>「你是谁 / 介绍一下自己 / 什么模型」这类问题：固定回答，别让小模型编。</summary>
	private static bool IsIdentityQuestion(string text)
	{
		string t = (text ?? "").Trim();
		if (t.Length == 0 || t.Length > 40) return false;
		string[] keys = { "你是谁", "你是什么", "自我介绍", "介绍下你", "介绍介绍你",
			"什么模型", "哪个模型", "谁做的", "谁开发", "哪家公司", "你是ai", "你是AI", "你是人工智能" };
		foreach (string k in keys)
			if (t.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0) return true;
		return false;
	}

	private static string Trunc(string s, int n)
	{
		if (string.IsNullOrEmpty(s)) return "";
		return s.Length <= n ? s : s.Substring(0, n) + "…";
	}
}
