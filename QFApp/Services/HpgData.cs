using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

public class HpgItem
{
	public string Id { get; set; }
	public string Ext { get; set; }
	public string Name { get; set; }
	public string Rel { get; set; }
	public string Group { get; set; }
	public long Size { get; set; }

	public string SizeText
	{
		get
		{
			return Size >= 1024 ? (Size / 1024.0).ToString("0.0") + " KB" : Size + " 字节";
		}
	}
}

public class HpgManifest
{
	public int Count { get; set; }
	public List<HpgItem> Items { get; set; } = new List<HpgItem>();
}

public static class HpgData
{
	private static HpgManifest _cache;

	public const string GroupPlan = "方案组";
	public const string GroupRecord = "开奖数据";
	public const string GroupAttr = "分公式";
	public const string GroupFormula = "参数选择";
	public const string GroupMagic = "固定号码";
	public const string GroupRule = "其他";

	public static async Task<HpgManifest> GetManifestAsync()
	{
		if (_cache != null)
		{
			return _cache;
		}
		using (System.IO.Stream stream = await FileSystem.OpenAppPackageFileAsync("qf/manifest.json"))
		using (System.IO.StreamReader reader = new System.IO.StreamReader(stream))
		{
			string json = await reader.ReadToEndAsync();
			JsonSerializerOptions options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			};
			_cache = JsonSerializer.Deserialize<HpgManifest>(json, options) ?? new HpgManifest();
		}
		return _cache;
	}

	public static async Task<List<HpgItem>> GetAllAsync()
	{
		return (await GetManifestAsync()).Items;
	}

	public static async Task<List<HpgItem>> GetGroupAsync(params string[] groups)
	{
		HpgManifest manifest = await GetManifestAsync();
		return manifest.Items.Where((HpgItem x) => groups.Contains(x.Group))
			.OrderBy((HpgItem x) => x.Name)
			.ToList();
	}

	public static async Task<string> ReadTextAsync(HpgItem item)
	{
		string path = "qf/" + item.Id + item.Ext;
		using (System.IO.Stream stream = await FileSystem.OpenAppPackageFileAsync(path))
		using (System.IO.StreamReader reader = new System.IO.StreamReader(stream))
		{
			return await reader.ReadToEndAsync();
		}
	}

	public static async Task<byte[]> ReadBytesAsync(HpgItem item)
	{
		string path = "qf/" + item.Id + item.Ext;
		using (System.IO.Stream stream = await FileSystem.OpenAppPackageFileAsync(path))
		using (System.IO.MemoryStream ms = new System.IO.MemoryStream())
		{
			await stream.CopyToAsync(ms);
			return ms.ToArray();
		}
	}
}
