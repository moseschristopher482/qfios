using System;

namespace QFApp.Services.HeCai.mvcs.service;

public readonly struct AppInfoRegTypeEnum : IEquatable<AppInfoRegTypeEnum>
{
	private readonly string infoRegType;

	public static AppInfoRegTypeEnum Bug { get; } = new AppInfoRegTypeEnum("bug");

	public static AppInfoRegTypeEnum Suggestion { get; } = new AppInfoRegTypeEnum("suggestion");

	public static AppInfoRegTypeEnum Cooperate { get; } = new AppInfoRegTypeEnum("cooperate");

	public AppInfoRegTypeEnum(string _infoRegType)
	{
		if (_infoRegType == null)
		{
			throw new ArgumentNullException("infoRegType");
		}
		if (_infoRegType.Length == 0)
		{
			throw new ArgumentException("infoRegType");
		}
		infoRegType = _infoRegType;
	}

	public bool Equals(AppInfoRegTypeEnum other)
	{
		return Equals(other.infoRegType);
	}

	public override string ToString()
	{
		return infoRegType ?? string.Empty;
	}
}
