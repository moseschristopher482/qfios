using System;

namespace QFApp.Services.HeCai.mvcs.model;

public readonly struct ApiRouter : IEquatable<ApiRouter>
{
	private readonly string router;

	public static ApiRouter AppDeviceInfoRecord { get; } = new ApiRouter("/api/hecai/app-deviceinfo-record/record");

	[Obsolete]
	public static ApiRouter AppInfoRegRecord { get; } = new ApiRouter("/api/hecai/app-info-reg-record/record");

	public static ApiRouter ApiGetFirstPeriodRecord { get; } = new ApiRouter("/api/hecai/lottery-result/get-first-period");

	public static ApiRouter ApiGetLastPeriodSingle { get; } = new ApiRouter("/api/hecai/lottery-result/get-last-period-single");

	public static ApiRouter ApiGetListForAppRecord { get; } = new ApiRouter("/api/hecai/lottery-result/get-list-for-app");

	private ApiRouter(string _router)
	{
		if (_router == null)
		{
			throw new ArgumentNullException("router");
		}
		if (_router.Length == 0)
		{
			throw new ArgumentException("router");
		}
		router = _router;
	}

	public bool Equals(ApiRouter other)
	{
		return Equals(other.router);
	}

	public override string ToString()
	{
		return router ?? string.Empty;
	}
}
