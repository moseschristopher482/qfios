using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;

namespace QFApp.Services.HeCai.utils.converters;

public class CategoryColorMultiConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values.Length != 0)
		{
			object obj = values[0];
			Color val = (Color)((obj is Color) ? obj : null);
			if (val != null)
			{
				if (values.Length > 1 && values[1] is ToolThemeEnum toolThemeEnum)
				{
					switch (toolThemeEnum)
					{
					case ToolThemeEnum.默认:
						return val;
					case ToolThemeEnum.简约:
						return Colors.DarkGoldenrod;
					}
				}
				return val;
			}
		}
		return Colors.Black;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return Array.Empty<object>();
	}
}
