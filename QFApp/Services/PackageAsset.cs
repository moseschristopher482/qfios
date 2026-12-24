using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>
/// 包内资源（qf/*.sh5 / *.ca5 / *.json）的读取缓存。
///
/// 为什么要有它：这些文件动辄 400 KB 以上，原来在 UI 线程上用
/// <c>OpenAppPackageFileAsync(...).GetAwaiter().GetResult()</c> 同步等异步，
/// iOS 上每读一次就是几百毫秒的卡顿（切窗口、首次计算、打开属性列表时最明显）。
///
/// 现在：
///   1) 每个文件只从包里读一次，之后都走内存缓存；
///   2) App 启动时在后台线程 <see cref="Preload"/> 预热，用户点进窗口时已经在内存里；
///   3) 缓存未命中时的读取仍然包在 Task.Run 里（避免 UI 线程死锁），但只发生一次。
/// </summary>
public static class PackageAsset
{
	private static readonly object Gate = new object();
	private static readonly Dictionary<string, byte[]> Cache = new Dictionary<string, byte[]>(StringComparer.OrdinalIgnoreCase);
	private static readonly HashSet<string> Missing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
	private static int _preloading;

	/// <summary>启动时预热的文件（改这里即可增加预热项）。</summary>
	private static readonly string[] Warm =
	{
		"qf/自定属性.sh5",
		"qf/自定参数.ca5",
		"qf/参数.json",
		"qf/属性.json",
	};

	/// <summary>读一份包内资源（命中缓存直接返回）。读不到返回 null。</summary>
	public static byte[] Read(string name)
	{
		if (string.IsNullOrEmpty(name)) return null;
		lock (Gate)
		{
			byte[] hit;
			if (Cache.TryGetValue(name, out hit)) return hit;
			if (Missing.Contains(name)) return null;
		}
		byte[] bytes = ReadFromPackage(name);
		lock (Gate)
		{
			if (bytes == null || bytes.Length == 0)
			{
				Missing.Add(name);
				return null;
			}
			Cache[name] = bytes;
			return bytes;
		}
	}

	/// <summary>包内是否已经有这份（缓存或刚读到）。</summary>
	public static bool Exists(string name)
	{
		byte[] b = Read(name);
		return b != null && b.Length > 0;
	}

	/// <summary>以只读流的形式给出包内资源（走缓存；调用方 using 即可）。读不到返回 null。</summary>
	public static Stream Open(string name)
	{
		byte[] b = Read(name);
		if (b == null || b.Length == 0) return null;
		return new MemoryStream(b, false);
	}

	/// <summary>在后台线程预热上面那几个文件；重复调用无副作用。</summary>
	public static void Preload()
	{
		if (Interlocked.Exchange(ref _preloading, 1) == 1) return;
		try
		{
			Task.Run(delegate
			{
				for (int i = 0; i < Warm.Length; i++)
				{
					try { Read(Warm[i]); } catch { }
				}
			});
		}
		catch
		{
		}
	}

	private static byte[] ReadFromPackage(string name)
	{
		try
		{
			using (Stream s = Task.Run(delegate { return Microsoft.Maui.Storage.FileSystem.OpenAppPackageFileAsync(name); }).GetAwaiter().GetResult())
			{
				if (s == null) return null;
				using (MemoryStream ms = new MemoryStream())
				{
					s.CopyTo(ms);
					return ms.ToArray();
				}
			}
		}
		catch
		{
			return null;
		}
	}
}
