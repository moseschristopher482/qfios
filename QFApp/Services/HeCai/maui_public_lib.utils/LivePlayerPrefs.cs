using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Maui.Storage;
using QFApp.Services.HeCai.MiniJSON;

namespace QFApp.Services.HeCai.utils;

public class LivePlayerPrefs
{
	public static string Company = "";

	public static string Product = "";

	private static Dictionary<string, Dictionary<string, object>> tmpDatas = new Dictionary<string, Dictionary<string, object>>();

	private static Dictionary<string, bool> tmpDatahasChangeds = new Dictionary<string, bool>();

	public static string DEFULT_PATH = "defult";

	public static bool HasKey(string path, string key)
	{
		getBase(path);
		if (!tmpDatas.ContainsKey(path))
		{
			return false;
		}
		if (!tmpDatas[path].ContainsKey(key))
		{
			return false;
		}
		if (tmpDatas[path][key] == null)
		{
			return false;
		}
		return true;
	}

	public static bool HasKey(string key)
	{
		return HasKey(DEFULT_PATH, key);
	}

	private static string GetDirPath()
	{
		string text = Path.Combine(FileSystem.AppDataDirectory, "setting");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		return text;
	}

	public static void SetDouble(object pATH, string v, object synchronizationTimeDifference)
	{
	}

	private static void getBase(string path)
	{
		if (tmpDatas.ContainsKey(path))
		{
			return;
		}
		string path2 = GetDirPath() + "/" + path;
		if (!File.Exists(path2))
		{
			return;
		}
		try
		{
			if (Json.Deserialize(File.ReadAllText(path2)) is Dictionary<string, object> value)
			{
				tmpDatas[path] = value;
			}
			tmpDatahasChangeds[path] = false;
		}
		catch (Exception)
		{
		}
	}

	public static Dictionary<string, object> GetPathObject(string path)
	{
		if (tmpDatas.ContainsKey(path))
		{
			return tmpDatas[path];
		}
		return new Dictionary<string, object>();
	}

	public static Dictionary<string, object> GetObject(string path, string key)
	{
		getBase(path);
		if (HasKey(path, key))
		{
			return tmpDatas[path][key] as Dictionary<string, object>;
		}
		return new Dictionary<string, object>();
	}

	public static Dictionary<string, object> GetObject(string key)
	{
		return GetObject(DEFULT_PATH, key);
	}

	public static List<object> GetList(string path, string key)
	{
		getBase(path);
		if (HasKey(path, key))
		{
			return tmpDatas[path][key] as List<object>;
		}
		return new List<object>();
	}

	public static List<object> GetList(string key)
	{
		return GetList(DEFULT_PATH, key);
	}

	public static long GetLong(string key)
	{
		return GetLong(DEFULT_PATH, key);
	}

	public static long GetLong(string path, string key)
	{
		getBase(path);
		long result = 0L;
		if (HasKey(path, key))
		{
			long.TryParse(tmpDatas[path][key].ToString(), out result);
		}
		return result;
	}

	public static int GetInt(string path, string key)
	{
		getBase(path);
		int result = 0;
		if (HasKey(path, key))
		{
			int.TryParse(tmpDatas[path][key].ToString(), out result);
		}
		return result;
	}

	public static uint GetUint(string path, string key)
	{
		getBase(path);
		uint result = 0u;
		if (HasKey(path, key))
		{
			uint.TryParse(tmpDatas[path][key].ToString(), out result);
		}
		return result;
	}

	public static int GetInt(string key)
	{
		return GetInt(DEFULT_PATH, key);
	}

	public static double GetDouble(string path, string key)
	{
		getBase(path);
		double result = 0.0;
		if (HasKey(path, key))
		{
			double.TryParse(tmpDatas[path][key].ToString(), out result);
		}
		return result;
	}

	public static double GetDouble(string key)
	{
		return GetDouble(DEFULT_PATH, key);
	}

	public static float GetFloat(string path, string key)
	{
		getBase(path);
		float result = 0f;
		if (HasKey(path, key))
		{
			float.TryParse(tmpDatas[path][key].ToString(), out result);
		}
		return result;
	}

	public static float GetFloat(string key)
	{
		return GetFloat(DEFULT_PATH, key);
	}

	public static string GetString(string path, string key)
	{
		getBase(path);
		if (HasKey(path, key))
		{
			return tmpDatas[path][key].ToString();
		}
		return "";
	}

	public static string GetString(string key)
	{
		return GetString(DEFULT_PATH, key);
	}

	public static bool GetBool(string path, string key)
	{
		getBase(path);
		bool result = false;
		if (HasKey(path, key) && !bool.TryParse(tmpDatas[path][key].ToString(), out result))
		{
			throw new Exception("wrong format!");
		}
		return result;
	}

	public static bool GetBool(string key)
	{
		return GetBool(DEFULT_PATH, key);
	}

	private static void SetBase(string path, string key, object val)
	{
		if (!tmpDatas.ContainsKey(path))
		{
			tmpDatas[path] = new Dictionary<string, object>();
		}
		tmpDatas[path][key] = val;
		tmpDatahasChangeds[path] = true;
	}

	public static void SetObject(string path, string key, Dictionary<string, object> val)
	{
		SetBase(path, key, val);
	}

	public static void SetObject(string key, Dictionary<string, object> val)
	{
		SetBase(DEFULT_PATH, key, val);
	}

	public static void SetObject(string path, string key, string obj_key, object obj_val)
	{
		Dictionary<string, object> val = new Dictionary<string, object> { { obj_key, obj_val } };
		if (!tmpDatas.ContainsKey(path))
		{
			SetObject(path, key, val);
		}
		else if (!tmpDatas[path].ContainsKey(key))
		{
			SetObject(path, key, val);
		}
		else if (tmpDatas[path][key] is Dictionary<string, object>)
		{
			((Dictionary<string, object>)tmpDatas[path][key])[obj_key] = obj_val;
		}
	}

	public static void SetObject(string key, string obj_key, object obj_val)
	{
		SetObject(DEFULT_PATH, key, obj_key, obj_val);
	}

	public static void SetList(string path, string key, List<object> val)
	{
		SetBase(path, key, val);
	}

	public static void SetList(string key, List<object> val)
	{
		SetList(DEFULT_PATH, key, val);
	}

	public static void SetList(string path, string key, int index, object val)
	{
		if (!tmpDatas.ContainsKey(path))
		{
			List<object> list = new List<object>();
			for (int i = 0; i < index; i++)
			{
				if (i == index)
				{
					list.Add(val);
				}
				else
				{
					list.Add(null);
				}
			}
			SetList(path, key, list);
		}
		else if (tmpDatas[path][key] is List<object>)
		{
			((List<object>)tmpDatas[path][key])[index] = val;
		}
	}

	public static void SetList(string key, int index, object val)
	{
		SetList(DEFULT_PATH, key, index, val);
	}

	public static void SetInt(string path, string key, int val)
	{
		SetBase(path, key, val);
	}

	public static void SetInt(string key, int val)
	{
		SetInt(DEFULT_PATH, key, val);
	}

	public static void SetFloat(string path, string key, float val)
	{
		SetBase(path, key, val);
	}

	public static void SetFloat(string key, float val)
	{
		SetFloat(DEFULT_PATH, key, val);
	}

	public static void SetDouble(string path, string key, double val)
	{
		SetBase(path, key, val);
	}

	public static void SetDouble(string key, double val)
	{
		SetDouble(DEFULT_PATH, key, val);
	}

	public static void SetNumber<T>(string key, T val)
	{
		SetBase(DEFULT_PATH, key, val);
	}

	public static void SetNumber<T>(string path, string key, T val)
	{
		SetBase(path, key, val);
	}

	public static void SetString(string path, string key, string val)
	{
		SetBase(path, key, val);
	}

	public static void SetString(string key, string val)
	{
		SetString(DEFULT_PATH, key, val);
	}

	public static void SetBool(string path, string key, bool val)
	{
		SetBase(path, key, val);
	}

	public static void SetBool(string key, bool val)
	{
		SetBool(DEFULT_PATH, key, val);
	}

	public static void delete(string path, string key)
	{
		if (HasKey(path, key))
		{
			tmpDatas[path].Remove(key);
		}
	}

	public static void delete(string key)
	{
		delete(DEFULT_PATH, key);
	}

	public static void Save()
	{
		string dirPath = GetDirPath();
		foreach (KeyValuePair<string, Dictionary<string, object>> tmpData in tmpDatas)
		{
			if (tmpDatahasChangeds.ContainsKey(tmpData.Key) && tmpDatahasChangeds[tmpData.Key])
			{
				string text = dirPath + "/" + tmpData.Key;
				string fileName = dirPath + "/" + tmpData.Key + "_tmp";
				string value = Json.Serialize(tmpData.Value);
				FileInfo fileInfo = new FileInfo(fileName);
				StreamWriter streamWriter = fileInfo.AppendText();
				streamWriter.Write(value);
				streamWriter.Dispose();
				if (File.Exists(text))
				{
					File.Delete(text);
				}
				File.Move(fileInfo.FullName, text);
				tmpDatahasChangeds[tmpData.Key] = false;
			}
		}
	}
}
