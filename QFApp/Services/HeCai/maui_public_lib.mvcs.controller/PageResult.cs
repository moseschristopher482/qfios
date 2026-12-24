using System.Collections.Generic;
using QFApp.Services.HeCai.mvcs.model;

namespace QFApp.Services.HeCai.mvcs.controller;

public class PageResult<T> : PageResultBase where T : DbBaseViewModel, new()
{
	public List<T> List = new List<T>();
}
