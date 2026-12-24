using System;
using System.ComponentModel;

namespace QFApp.Services.HeCai.utils.extensions;

public static class EnumExtensions
{
	public static string GetDescriptionV2(this Enum value)
	{
		if (Attribute.GetCustomAttribute(value.GetType().GetField(value.ToString()), typeof(DescriptionAttribute)) is DescriptionAttribute descriptionAttribute)
		{
			return descriptionAttribute.Description;
		}
		return value.ToString();
	}
}
