using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;

namespace QFApp.Services.HeCai.utils.converters;

public class ToolModeToTitleConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (ToolModeEnum)value switch
		{
			ToolModeEnum.挑码 => (object)"挑码模式", 
			ToolModeEnum.统计器 => "统计器", 
			ToolModeEnum.筛选 => "筛选模式", 
			_ => "", 
		};
	}

	public object? ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
