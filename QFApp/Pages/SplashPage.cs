using System;
using System.Threading.Tasks;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace QFApp.Pages;

/// <summary>
/// 启动画面：照 Windows 开机那样 —— 纯黑底、居中图标、下面一圈转动的圆点，没有多余文字。
/// 图标沿用三色（深蓝底 + 白色柱状 + 红点），和 App 图标是同一套配色。
/// </summary>
public class SplashPage : ContentPage
{
	private readonly GraphicsView _logo;
	private readonly Grid _ring;
	private readonly Label _name;
	private bool _started;

	public SplashPage()
	{
		BackgroundColor = Colors.Black;

		_logo = new GraphicsView
		{
			Drawable = new SplashIcon(),
			WidthRequest = 132,
			HeightRequest = 132,
			HorizontalOptions = LayoutOptions.Center,
			VerticalOptions = LayoutOptions.Center,
			Opacity = 0,
			Scale = 0.92
		};

		// 一圈白点（Windows 开机那种），靠 TranslationX/Y 排成圆，整体旋转
		_ring = new Grid
		{
			WidthRequest = 56,
			HeightRequest = 56,
			HorizontalOptions = LayoutOptions.Center,
			Opacity = 0
		};
		for (int i = 0; i < 8; i++)
		{
			double a = i * Math.PI / 4.0;
			Ellipse dot = new Ellipse
			{
				WidthRequest = 9,
				HeightRequest = 9,
				Fill = new SolidColorBrush(Colors.White),
				Opacity = 0.15 + 0.85 * (i / 7.0),
				TranslationX = 21 * Math.Cos(a),
				TranslationY = 21 * Math.Sin(a),
				HorizontalOptions = LayoutOptions.Center,
				VerticalOptions = LayoutOptions.Center
			};
			_ring.Children.Add(dot);
		}

		_name = new Label
		{
			Text = "AI数据大师",
			FontSize = 15,
			TextColor = Color.FromArgb("#7A8A9A"),
			HorizontalOptions = LayoutOptions.Center,
			Margin = new Thickness(0, 18, 0, 0),
			Opacity = 0
		};

		VerticalStackLayout root = new VerticalStackLayout
		{
			Spacing = 28,
			VerticalOptions = LayoutOptions.Center,
			HorizontalOptions = LayoutOptions.Center
		};
		// 按用户要求：启动画面去掉中间图标，只留转圈和名字
		// root.Children.Add(_logo);
		root.Children.Add(_ring);
		root.Children.Add(_name);

		Grid page = new Grid();
		page.Children.Add(root);
		Content = page;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if (_started) return;
		_started = true;

		_ = Spin();
		try
		{
			// 图标已移除，不再对它做淡入
			// await _logo.FadeTo(1, 420, Easing.CubicOut);
			// await _logo.ScaleTo(1.0, 260, Easing.CubicOut);
			await Task.WhenAll(_ring.FadeTo(0.9, 260), _name.FadeTo(1, 260));
			await Task.Delay(900);
		}
		catch
		{
		}

		try
		{
			if (Application.Current != null && Application.Current.Windows.Count > 0)
			{
				Application.Current.Windows[0].Page = new MainTabs();
			}
		}
		catch
		{
		}
	}

	/// <summary>圆点匀速转圈，一直转到换页为止。</summary>
	private async Task Spin()
	{
		while (true)
		{
			try
			{
				_ring.Rotation = 0;
				await _ring.RotateTo(360, 1050, Easing.Linear);
			}
			catch
			{
				return;
			}
		}
	}
}

/// <summary>启动画面里的图标：深蓝圆角底 + 三根白柱 + 红点（和 App 图标同一套三色）。</summary>
internal sealed class SplashIcon : IDrawable
{
	public void Draw(ICanvas canvas, RectF rect)
	{
		float w = rect.Width;
		float h = rect.Height;
		float r = w * 0.22f;

		canvas.FillColor = Color.FromArgb("#0E2A54");
		canvas.FillRoundedRectangle(rect.X, rect.Y, w, h, r);

		// 下半部分压一层亮蓝，做出渐变感（不依赖渐变 API）
		canvas.FillColor = Color.FromArgb("#1E88E5");
		canvas.SaveState();
		canvas.ClipPath(BuildBottomHalf(rect));
		canvas.FillRectangle(rect.X, rect.Y + h * 0.42f, w, h * 0.58f);
		canvas.RestoreState();

		canvas.FillColor = Colors.White;
		float bw = w * 0.105f;
		float bx = w * 0.30f;
		float gap = w * 0.075f;
		float[] heights = { h * 0.30f, h * 0.38f, h * 0.48f };
		float baseY = h * 0.62f;
		for (int i = 0; i < 3; i++)
		{
			float x = bx + i * (bw + gap);
			canvas.FillRoundedRectangle(x, baseY - heights[i], bw, heights[i], bw * 0.28f);
		}

		// 红点：最高柱正上方
		float cx = bx + 2 * (bw + gap) + bw / 2f;
		float rad = w * 0.066f;
		canvas.FillColor = Color.FromArgb("#E63946");
		canvas.FillCircle(cx, baseY - heights[2] - rad * 1.15f, rad);

		// 底部一条细白线
		canvas.FillColor = Colors.White;
		canvas.FillRoundedRectangle(bx, h * 0.80f, bw * 2 + gap + bw, h * 0.028f, h * 0.014f);
	}

	private static PathF BuildBottomHalf(RectF rect)
	{
		float w = rect.Width;
		float h = rect.Height;
		float r = w * 0.22f;
		PathF p = new PathF();
		float y0 = rect.Y + h * 0.42f;
		p.MoveTo(rect.X, y0);
		p.LineTo(rect.X + w, y0);
		p.LineTo(rect.X + w, rect.Y + h - r);
		p.QuadTo(rect.X + w, rect.Y + h, rect.X + w - r, rect.Y + h);
		p.LineTo(rect.X + r, rect.Y + h);
		p.QuadTo(rect.X, rect.Y + h, rect.X, rect.Y + h - r);
		p.Close();
		return p;
	}
}
