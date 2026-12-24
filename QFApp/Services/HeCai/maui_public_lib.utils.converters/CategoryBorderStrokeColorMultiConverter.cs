using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;

namespace QFApp.Services.HeCai.utils.converters;

public class CategoryBorderStrokeColorMultiConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		Color result = Colors.White;
		if (values.Length != 0 && values[0] is bool flag)
		{
			if (flag)
			{
				result = Colors.Transparent;
			}
			if (values.Length > 1)
			{
				object obj = values[1];
				Color val = (Color)((obj is Color) ? obj : null);
				if (val != null && values.Length > 2 && values[2] is ToolThemeEnum toolThemeEnum)
				{
					switch (toolThemeEnum)
					{
					case ToolThemeEnum.默认:
						result = (flag ? Colors.Transparent : val);
						break;
					case ToolThemeEnum.简约:
						result = (flag ? Colors.Transparent : Color.FromArgb("#2A2A2A"));
						break;
					}
				}
			}
		}
		return result;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return Array.Empty<object>();
	}
}
