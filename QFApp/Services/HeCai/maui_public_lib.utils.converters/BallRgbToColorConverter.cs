using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.mvcs.model;

namespace QFApp.Services.HeCai.utils.converters;

public class BallRgbToColorConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (CategoryEnum)value switch
		{
			CategoryEnum.红 => (object)Color.Parse("#A91C18"), 
			CategoryEnum.蓝 => Color.Parse("#3D71F2"), 
			CategoryEnum.绿 => Color.Parse("#17B86A"), 
			_ => Colors.Transparent, 
		};
	}

	public object? ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
