using System.Collections.Generic;

namespace QFApp.Services.HeCai.mvcs.service;

public class PageResult<T> : I_ServiceData where T : I_ServiceData, new()
{
	private uint page = 1u;

	private uint pageSize = 20u;

	public uint totalPage = 1u;

	public uint total = 1u;

	public uint Page => page;

	public uint PageSize => pageSize;

	public uint TotalPage => totalPage;

	public uint Total => total;

	public bool CanNextPage => page < totalPage;

	public List<T> Items { get; set; } = new List<T>();

	public PageResult()
	{
	}

	public PageResult(Dictionary<string, object> data)
	{
		Copy(data);
	}

	public virtual void Copy(Dictionary<string, object> data)
	{
		if (data.ContainsKey("page"))
		{
			uint.TryParse(data["page"].ToString(), out page);
		}
		if (data.ContainsKey("pageSize"))
		{
			uint.TryParse(data["pageSize"].ToString(), out pageSize);
		}
		if (data.ContainsKey("totalPage"))
		{
			uint.TryParse(data["totalPage"].ToString(), out totalPage);
		}
		if (data.ContainsKey("total"))
		{
			uint.TryParse(data["total"].ToString(), out total);
		}
		if (data.ContainsKey("items") && data["items"] is List<object> { Count: >0 } list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				T item = new T();
				item.Copy(list[i] as Dictionary<string, object>);
				Items.Add(item);
			}
		}
	}
}
