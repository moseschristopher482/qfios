using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model.enums.tm_tool;

namespace QFApp.Services.HeCai.utils.converters;

public class CategoryLabelColorMultiConverter : IMultiValueConverter
{
	public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
	{
		Color result = Colors.White;
		ToolModeEnum toolModeEnum = (ToolModeEnum)parameter;
		if (values.Length != 0 && values[0] is bool flag)
		{
			if (values.Length > 1)
			{
				object obj = values[1];
				Color val = (Color)((obj is Color) ? obj : null);
				if (val != null)
				{
					if (values.Length > 2 && values[2] is ToolThemeEnum toolThemeEnum)
					{
						switch (toolThemeEnum)
						{
						case ToolThemeEnum.默认:
							result = (flag ? Colors.White : val);
							break;
						case ToolThemeEnum.简约:
							result = (flag ? Colors.Gold : Colors.WhiteSmoke);
							break;
						}
						if (toolThemeEnum == ToolThemeEnum.简约 && (toolModeEnum == ToolModeEnum.统计器 || toolModeEnum == ToolModeEnum.筛选))
						{
							result = (flag ? Colors.WhiteSmoke : Colors.Gold);
						}
					}
					goto IL_00aa;
				}
			}
			if (flag)
			{
				result = Colors.White;
			}
		}
		goto IL_00aa;
		IL_00aa:
		return result;
	}

	public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
	{
		return Array.Empty<object>();
	}
}
