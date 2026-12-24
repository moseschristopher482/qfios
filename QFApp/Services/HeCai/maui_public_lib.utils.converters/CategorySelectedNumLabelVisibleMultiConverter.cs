using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;

namespace QFApp.Services.HeCai.utils.converters;

public class CategorySelectedNumLabelVisibleMultiConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		if (values.Length != 0 && values[0] is ToolModeEnum toolModeEnum)
		{
			if (toolModeEnum != ToolModeEnum.统计器)
			{
				return false;
			}
			if (values.Length > 1 && values[1] is bool flag)
			{
				return flag;
			}
		}
		return false;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return Array.Empty<object>();
	}
}
