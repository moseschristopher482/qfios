using System;

namespace QFApp.Services.HeCai.mvcs.model;

public readonly struct AppTypeEnum : IEquatable<AppTypeEnum>
{
	private readonly string appType;

	public static AppTypeEnum TiaoMa { get; } = new AppTypeEnum("tiaoma");

	public static AppTypeEnum 好彩头 { get; } = new AppTypeEnum("haocaitou");

	public AppTypeEnum(string _appType)
	{
		if (_appType == null)
		{
			throw new ArgumentNullException("appType");
		}
		if (_appType.Length == 0)
		{
			throw new ArgumentException("appType");
		}
		appType = _appType;
	}

	public bool Equals(AppTypeEnum other)
	{
		return Equals(other.appType);
	}

	public override string ToString()
	{
		return appType ?? string.Empty;
	}
}
