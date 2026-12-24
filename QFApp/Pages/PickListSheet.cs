using Microsoft.Maui.Devices;
using System;
using System.Collections.Generic;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace QFApp.Pages
{
	/// <summary>
	/// 紧凑的「列表选择」弹窗——替代 iOS 原生 ActionSheet（原生那个每行太高、也不能自动定位）。
	/// 行高压到 40，打开时自动滚到当前项；期次这类列表最后一条就是最新一期，所以默认落到底部。
	/// </summary>
	public class PickListSheet : ContentPage
	{
		/// <summary>关闭自己：模态用 PopModalAsync，普通导航用 PopAsync（两种打开方式都支持）。</summary>
		private async System.Threading.Tasks.Task DismissAsync()
		{
			try
			{
				Microsoft.Maui.Controls.INavigation nav = Navigation;
				if (nav == null) return;
				if (nav.ModalStack.Count > 0) await nav.PopModalAsync();
				else if (nav.NavigationStack.Count > 1) await nav.PopAsync();
			}
			catch
			{
			}
		}

		private static readonly Color PageColor = Color.FromArgb("#F5F6F8");
		private static readonly Color TitleColor = Color.FromArgb("#1F2A36");
		private static readonly Color SubColor = Color.FromArgb("#8A97A5");

		private readonly List<string> _items;
		private readonly CollectionView _list;
		private readonly Action<int> _onPick;

		/// <summary>这一页是「选中某项」关掉的（不是取消/返回）。PickListSheet 自己 Pop 完才回调，
		/// 调用方据此知道：回调里再 Push 新页面时，列表页已经不在导航栈上了。</summary>
		public bool Picked { get; private set; }

		public PickListSheet(string title, IList<string> items, int selected, Action<int> onPick, bool scrollToEnd = false)
		{
			_items = new List<string>();
			if (items != null) foreach (string s in items) _items.Add(s ?? "");
			_onPick = onPick;
			Title = title;
			BackgroundColor = PageColor;
			// 全屏呈现 + 列表占满剩余高度（不再半屏卡片、不再截断选项）
			try
			{
				this.On<Microsoft.Maui.Controls.PlatformConfiguration.iOS>()
					.SetModalPresentationStyle(Microsoft.Maui.Controls.PlatformConfiguration.iOSSpecific.UIModalPresentationStyle.FullScreen);
			}
			catch { }

			Grid root = new Grid { RowSpacing = 0 };
			root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
			root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Star });
			root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

			Grid head = new Grid { ColumnSpacing = 8, Padding = new Thickness(12, 10, 12, 6) };
			head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
			head.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
			head.Add(new Label
			{
				Text = title,
				FontSize = 14,
				FontAttributes = FontAttributes.Bold,
				TextColor = TitleColor,
				VerticalOptions = LayoutOptions.Center
			}, 0, 0);
			Button cancelTop = new Button
			{
				Text = "取消",
				FontSize = 13,
				HeightRequest = 30,
				Padding = new Thickness(10, 0),
				CornerRadius = 8,
				BackgroundColor = Color.FromArgb("#EEF2F6"),
				TextColor = TitleColor
			};
			cancelTop.Clicked += async delegate { await DismissAsync(); };
			head.Add(cancelTop, 1, 0);
			root.Add(head, 0, 0);

			_list = new CollectionView
			{
				ItemsSource = _items,
				ItemSizingStrategy = ItemSizingStrategy.MeasureFirstItem,
				SelectionMode = SelectionMode.None,
				Margin = new Thickness(8, 0, 8, 0)
			};
			_list.ItemTemplate = new DataTemplate(() =>
			{
				Border card = new Border
				{
					BackgroundColor = Colors.White,
					StrokeThickness = 0,
					StrokeShape = new RoundRectangle { CornerRadius = 6 },
					Margin = new Thickness(0, 2),
					Padding = new Thickness(12, 0),
					HeightRequest = 40
				};
				Label text = new Label { FontSize = 17, TextColor = TitleColor, VerticalOptions = LayoutOptions.Center };
				text.SetBinding(Label.TextProperty, new Binding("."));
				card.Content = text;
				TapGestureRecognizer tap = new TapGestureRecognizer();
				tap.Tapped += async delegate
				{
					int idx = _items.IndexOf(text.Text ?? "");
					if (idx < 0) return;
					// 关键顺序：先关列表、等 Pop 真的完成，再回调调用方。
					// 原来是「先回调、再 Pop」：调用方在回调里 Push 的新页面还压在列表上面，
					// 紧接着这次 Pop 把新页面弹掉，表现就是「跳到目标窗口一瞬又弹回列表」。
					Picked = true;
					try { await DismissAsync(); } catch { }
					try { _onPick?.Invoke(idx); } catch { }
				};
				card.GestureRecognizers.Add(tap);
				return new Grid { Children = { card } };
			});
			root.Add(_list, 0, 1);

			Button cancel = new Button
			{
				Text = "取消",
				FontSize = 14,
				HeightRequest = 40,
				Margin = new Thickness(12, 6, 12, 34),   // 底部留安全区（Home 指示条）
				CornerRadius = 10,
				BackgroundColor = Color.FromArgb("#EEF2F6"),
				TextColor = TitleColor
			};
			cancel.Clicked += async delegate { await DismissAsync(); };
			root.Add(cancel, 0, 2);

			// 面板贴屏幕顶部：距安全区 8px，高度按内容自适应，最多 60% 屏高
			double screenH = 700;
			try { screenH = DeviceDisplay.MainDisplayInfo.Height / Math.Max(1, DeviceDisplay.MainDisplayInfo.Density); } catch { }
			double panelH = Math.Min(_items.Count * 44 + 70, screenH * 0.6);
			Border panel = new Border
			{
				BackgroundColor = PageColor,
				StrokeThickness = 0,
				StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(0, 0, 14, 14) },
				VerticalOptions = LayoutOptions.Start,
				HorizontalOptions = LayoutOptions.Fill,
				Margin = new Thickness(0, 8, 0, 0),
				HeightRequest = panelH
			};
			panel.Content = root;
			Grid topWrap = new Grid { BackgroundColor = Colors.Transparent, VerticalOptions = LayoutOptions.Fill };
			topWrap.Add(panel);
			TapGestureRecognizer bgTap = new TapGestureRecognizer();
			bgTap.Tapped += async delegate { await DismissAsync(); };
			topWrap.GestureRecognizers.Add(bgTap);
			Content = topWrap;
			// 从上方滑入
			panel.TranslationY = -40;
			panel.Opacity = 0;
			_ = panel.TranslateTo(0, 0, 180, Easing.CubicOut);
			_ = panel.FadeTo(1, 140);

			// 自动定位：有当前项就滚到当前项；否则滚到末尾（期次最后一条 = 最新一期）
			int target = (selected >= 0 && selected < _items.Count) ? selected : (scrollToEnd && _items.Count > 0 ? _items.Count - 1 : 0);
			Dispatcher.DispatchDelayed(TimeSpan.FromMilliseconds(150), () =>
			{
				try
				{
					if (target >= 0 && target < _items.Count)
						_list.ScrollTo(target, position: ScrollToPosition.Center, animate: false);
				}
				catch
				{
				}
			});
		}
	}
}
