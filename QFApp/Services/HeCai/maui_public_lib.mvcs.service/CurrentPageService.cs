using System;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.service;

public class CurrentPageService : SingleInstance<CurrentPageService>
{
	[Obsolete]
	public PageBase? CurrentPage { get; set; }
}
