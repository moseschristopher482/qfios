using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace QFApp.Services.HeCai.utils;

public class ObjDeteValTool
{
	public static void UpdateString(Dictionary<string, object> data, string key, ref string val)
	{
		if (data != null && data.ContainsKey(key) && data[key] != null)
		{
			val = data[key].ToString();
		}
	}

	public static void UpdateNumber(Dictionary<string, object> data, string key, ref int val)
	{
		if (data != null && data.ContainsKey(key) && data[key] != null && !int.TryParse(data[key].ToString(), out val))
		{
			val = 0;
		}
	}

	public static void UpdateNumber(Dictionary<string, object> data, string key, ref double val)
	{
		if (data != null && data.ContainsKey(key) && data[key] != null && !double.TryParse(data[key].ToString(), out val))
		{
			val = 0.0;
		}
	}

	public static void UpdateFloat(Dictionary<string, object> data, string key, ref float val)
	{
		if (data.ContainsKey(key) && data[key] != null && !float.TryParse(data[key].ToString(), out val))
		{
			val = 0f;
		}
	}

	public static void UpdateBool(Dictionary<string, object> data, string key, ref bool val)
	{
		if (data == null || !data.ContainsKey(key) || data[key] == null)
		{
			return;
		}
		string text = data[key].ToString();
		if (!bool.TryParse(text, out val))
		{
			int result = 1;
			if (int.TryParse(text, out result))
			{
				val = result == 1;
			}
		}
	}

	public static void UpdateList<T>(Dictionary<string, object> data, string key, ref ObservableCollection<T> val) where T : I_Item, new()
	{
		if (data.ContainsKey(key) && data[key] != null)
		{
			List<object> list = data[key] as List<object>;
			val.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				T item = new T();
				item.Copy(list[i] as Dictionary<string, object>);
				val.Add(item);
			}
		}
	}

	public static void UpdateList<T>(Dictionary<string, object> data, string key, ref List<T> val) where T : I_Item, new()
	{
		if (data.ContainsKey(key) && data[key] != null)
		{
			List<object> list = data[key] as List<object>;
			val.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				T item = new T();
				item.Copy(list[i] as Dictionary<string, object>);
				val.Add(item);
			}
		}
	}

	public static void UpdateObject<T>(Dictionary<string, object> data, string key, ref T val) where T : I_Item
	{
		if (data.ContainsKey(key) && data[key] != null)
		{
			val.Copy(data[key] as Dictionary<string, object>);
		}
	}

	public static List<object> ListToListObject<T>(List<T> list) where T : I_Item
	{
		List<object> list2 = new List<object>();
		for (int i = 0; i < list.Count; i++)
		{
			list2.Add(list[i].ToJson());
		}
		return list2;
	}
}
