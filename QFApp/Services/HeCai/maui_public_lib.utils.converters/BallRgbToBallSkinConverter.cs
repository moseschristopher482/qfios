using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using QFApp.Services.HeCai.mvcs.model;

namespace QFApp.Services.HeCai.utils.converters;

public class BallRgbToBallSkinConverter : IValueConverter
{
	public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return (CategoryEnum)value switch
		{
			CategoryEnum.红 => (object)"ball_red.png", 
			CategoryEnum.蓝 => "ball_blue.png", 
			CategoryEnum.绿 => "ball_green.png", 
			_ => "", 
		};
	}

	public object? ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
	{
		return null;
	}
}
