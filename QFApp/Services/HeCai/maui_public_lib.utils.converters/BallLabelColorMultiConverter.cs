using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;

namespace QFApp.Services.HeCai.utils.converters;

public class BallLabelColorMultiConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		Color result = Colors.White;
		ToolModeEnum toolModeEnum = (ToolModeEnum)parameter;
		if (values.Length == 2 && values[0] is bool flag)
		{
			if (values[1] is ToolThemeEnum toolThemeEnum)
			{
				switch (toolThemeEnum)
				{
				case ToolThemeEnum.默认:
					result = (flag ? Colors.Black : Colors.White);
					break;
				case ToolThemeEnum.简约:
					result = Colors.White;
					break;
				}
				if (toolModeEnum == ToolModeEnum.统计器)
				{
					switch (toolThemeEnum)
					{
					case ToolThemeEnum.默认:
						result = Colors.Black;
						break;
					case ToolThemeEnum.简约:
						result = Colors.White;
						break;
					}
				}
			}
			else
			{
				result = (flag ? Colors.Black : Colors.White);
			}
		}
		return result;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return Array.Empty<object>();
	}
}
