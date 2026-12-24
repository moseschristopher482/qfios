using System.Collections.Generic;

namespace QFApp.Services.HeCai.mvcs.service;

public class ListResult<T> : I_ServiceData where T : I_ServiceData, new()
{
	public List<T> List { get; set; } = new List<T>();

	public virtual void CopyOther(ListResult<T> other)
	{
		if (other != null)
		{
			List.Clear();
			for (int i = 0; i < other.List.Count; i++)
			{
				List.Add(other.List[i]);
			}
		}
	}

	public virtual void Copy(Dictionary<string, object> data)
	{
		if (data.ContainsKey("list") && data["list"] is List<object> { Count: >0 } list)
		{
			for (int i = 0; i < list.Count; i++)
			{
				T item = new T();
				item.Copy(list[i] as Dictionary<string, object>);
				List.Add(item);
			}
		}
	}
}
