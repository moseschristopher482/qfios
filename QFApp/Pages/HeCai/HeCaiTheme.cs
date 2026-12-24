using System;
using CommunityToolkit.Maui.Converters;
using Microsoft.Maui;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.utils.converters;

namespace QFApp.Pages.HeCai;

/// <summary>
/// 统计器（HeCai）那一套页面在 XAML 里靠 {StaticResource xxx} 取转换器和样式。
/// 原工程是把它写进自己的 App.xaml / App.cs 里的；搬进数据大师后不能占 App.Resources，
/// 所以改成第一次进入统计器时把这些键合并进 Application.Current.Resources。
///
/// 键名与原工程逐字一致（见 _fan\port_heca\HeCai\HeCai\App.cs）。
/// 原工程另外合并的 Colors.xaml / Styles.xaml（__XamlGeneratedCode__）没有搬：
/// 统计器的代码里没有一处引用那两个字典里的键（只用到下面这些），
/// 所以搬过来只会白白多出 60 万字符的生成代码；代价是少数控件的默认配色会跟原版略有差异。
/// </summary>
public static class HeCaiTheme
{
	private static bool _installed;

	public static void Ensure()
	{
		if (_installed) return;
		ResourceDictionary res = Application.Current != null ? Application.Current.Resources : null;
		if (res == null) return;
		lock (typeof(HeCaiTheme))
		{
			if (_installed) return;
			try
			{
				AddKeys(res);
				_installed = true;
			}
			catch (Exception)
			{
			}
		}
	}

	private static void AddKeys(ResourceDictionary res)
	{
		// ---- 样式：杀号那几列表格用的紧凑标签 ----
		Style labelCategoryStyle = new Style(typeof(Label));
		labelCategoryStyle.Setters.Add(new Setter { Property = Label.FontSizeProperty, Value = 8.0 });
		labelCategoryStyle.Setters.Add(new Setter { Property = Label.FontAttributesProperty, Value = FontAttributes.Bold });
		labelCategoryStyle.Setters.Add(new Setter { Property = View.VerticalOptionsProperty, Value = LayoutOptions.Start });
		labelCategoryStyle.Setters.Add(new Setter { Property = Label.VerticalTextAlignmentProperty, Value = TextAlignment.Center });
		labelCategoryStyle.Setters.Add(new Setter { Property = Label.HorizontalTextAlignmentProperty, Value = TextAlignment.End });
		labelCategoryStyle.Setters.Add(new Setter { Property = VisualElement.HeightRequestProperty, Value = 34.0 });
		labelCategoryStyle.Setters.Add(new Setter { Property = Label.TextColorProperty, Value = Colors.DimGray });
		Set(res, "labelCategoryStyle", labelCategoryStyle);

		// ---- 杀号透明度 ----
		Set(res, "KillCodeShowAlpha", 0.5);
		Set(res, "KillCodeHideAlpha", 1.0);
		Set(res, "KillCodeAlphaValidConverter", new BoolToObjectConverter { TrueObject = 0.5, FalseObject = 1.0 });

		// ---- 号码球 / 分类格子配色 ----
		Set(res, "MyRgbToBallSkinConverter", new BallRgbToBallSkinConverter());
		Set(res, "MyToolModeToHeaderZodiacVisibleConverter", new ToolModeToHeaderZodiacVisibleConverter());
		Set(res, "MyBallRgbToColorConverter", new BallRgbToColorConverter());
		Set(res, "MyBallLabelColorMultiConverter", new BallLabelColorMultiConverter());
		Set(res, "MyCategoryColorMultiConverter", new CategoryColorMultiConverter());
		Set(res, "MyCategoryBorderStrokeColorMultiConverter", new CategoryBorderStrokeColorMultiConverter());
		Set(res, "MyCategoryLabelColorMultiConverter", new CategoryLabelColorMultiConverter());
		Set(res, "MyCategorySelectedNumLabelVisibleMultiConverter", new CategorySelectedNumLabelVisibleMultiConverter());
		Set(res, "MyToolModeToTitleConverter", new ToolModeToTitleConverter());

		// ---- CommunityToolkit 自带转换器（原工程也放进全局资源）----
		Set(res, "IsEqualConverter", new IsEqualConverter());
		Set(res, "IsNotEqualConverter", new IsNotEqualConverter());
		Set(res, "IsNotNullConverter", new IsNotNullConverter());
		Set(res, "InvertedBoolConverter", new InvertedBoolConverter());

		// ---- 选中/未选中的透明度与描边 ----
		Set(res, "MySelectedToAlpha", new BoolToObjectConverter { TrueObject = "1", FalseObject = "0.3" });
		Set(res, "MyBoolToObjectConverter", new BoolToObjectConverter());
		Set(res, "MyBallSelectedToAlpha", new BoolToObjectConverter { TrueObject = "1", FalseObject = "0.0" });
		Set(res, "MyCategoryBorderStrokeThickness", new BoolToObjectConverter { TrueObject = "0", FalseObject = "1" });

		Set(res, "BallSelectedLabelColorBrush", Colors.Black);
		Set(res, "BallNotSelectedLabelColorBrush", Colors.White);
		Set(res, "MyBallSelectedToLabelColor", new BoolToObjectConverter { TrueObject = Colors.Black, FalseObject = Colors.White });
	}

	private static void Set(ResourceDictionary res, string key, object value)
	{
		// 数据大师自己的资源里如果有同名键，就不覆盖（统计器优先用原有的）
		if (!res.ContainsKey(key)) res.Add(key, value);
	}
}
