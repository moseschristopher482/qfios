using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>目录里的一项：子目录或文件（只带列表要用的字段，避免逐项 new FileInfo 反复读盘）。</summary>
public sealed class DirEntry
{
	public string Path;
	public string Name;
	/// <summary>文件字节数；子目录为 0。</summary>
	public long Size;
	public bool IsDir;
}

/// <summary>
/// 一次目录枚举的结果。<see cref="FromCache"/> / <see cref="EnumerateMs"/> 给界面打点用：
/// 页脚会显示「读取 38 ms（缓存命中）」，一眼能看出这次有没有重复读盘。
/// </summary>
public sealed class DirSnapshot
{
	public string Dir;
	public string Pattern;
	public DateTime MtimeUtc;
	public DirEntry[] Dirs;
	public DirEntry[] Files;
	public bool FromCache;
	public long EnumerateMs;

	public int FileCount { get { return Files == null ? 0 : Files.Length; } }
	public int DirCount { get { return Dirs == null ? 0 : Dirs.Length; } }
}

/// <summary>
/// 目录枚举 + 缓存（方案列表 PlanPage / 文件浏览器 FilesPage 共用）。
///
/// 为什么要有它：方案集合这种目录有几万个 .fan，原来在主线程上
/// <c>Directory.GetFiles</c> + 逐项 <c>new FileInfo</c> + 逐行建 UI，几万行会把界面卡死。
/// 这里做三件事：
///   1) 枚举和排序只做一次，可以放到后台线程（<see cref="GetAsync"/>，调用方 Task.Run 也行）；
///   2) 结果按「目录 + 目录 mtime + 匹配模式」缓存，再次进入同一目录不重复读盘；
///   3) 枚举用 <c>EnumerateDirectories/EnumerateFiles</c> 惰性流式读取，文件大小直接取
///      枚举项自带的 Length（Windows/Unix 都由系统 find 数据给出，不再逐个 stat）。
///
/// 线程安全：缓存读写都在一把锁里；枚举期间持锁（枚举本身就是后台线程，不会挡 UI）。
/// 缓存上限：最多 4 个目录 / 合计 12 万项，超了淘汰最久没用的，避免大目录把内存吃满。
/// </summary>
public static class DirIndex
{
	private sealed class CacheEntry
	{
		public DateTime Mtime;
		/// <summary>写缓存的时刻（保鲜期用）。</summary>
		public DateTime CreatedUtc;
		public DirSnapshot Snap;
		public long Used;
	}

	private static readonly object Gate = new object();
	private static readonly Dictionary<string, CacheEntry> Cache =
		new Dictionary<string, CacheEntry>(StringComparer.OrdinalIgnoreCase);
	private const int MaxDirs = 4;
	private const int MaxItems = 120000;
	// 目录 mtime 在 Windows（NTFS 缓存）上不一定随「增删文件」立刻变，光靠 mtime 会拿到旧列表；
	// 所以再加一层最长保鲜期：5 分钟内且 mtime 没变 → 命中；过期 → 重新枚举一次（几万项也只要几十毫秒）。
	// App 自己写盘的地方（新建/导入/保存方案）另外显式调用 ClearDir，不依赖 mtime；界面「⟳」强制重读。
	private const int MaxAgeMs = 300000;
	private static long _useSeq;

	/// <summary>累计缓存命中/未命中次数（自检、打点用）。</summary>
	public static int CacheHits;
	public static int CacheMisses;
	/// <summary>最近一次真实枚举（未命中）花的时间。</summary>
	public static long LastEnumerateMs;

	/// <summary>后台线程枚举（Task.Run 包一层）；调用方 await 后自己回主线程。</summary>
	public static Task<DirSnapshot> GetAsync(string dir, string pattern, bool forceRefresh = false)
	{
		return Task.Run(delegate { return Get(dir, pattern, forceRefresh); });
	}

	/// <summary>
	/// 取目录列表：先查缓存（目录 + mtime 都对得上就直接返回），否则枚举一遍并写缓存。
	/// forceRefresh = true 时跳过缓存（界面上的「⟳」用）。
	/// </summary>
	public static DirSnapshot Get(string dir, string pattern, bool forceRefresh = false)
	{
		if (string.IsNullOrEmpty(pattern)) pattern = "*";
		DirSnapshot empty = new DirSnapshot
		{
			Dir = dir ?? "",
			Pattern = pattern,
			Dirs = Array.Empty<DirEntry>(),
			Files = Array.Empty<DirEntry>(),
			MtimeUtc = DateTime.MinValue
		};
		if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return empty;

		string key = dir + "|" + pattern;
		DateTime mtime;
		try { mtime = Directory.GetLastWriteTimeUtc(dir); }
		catch { mtime = DateTime.MinValue; }

		lock (Gate)
		{
			CacheEntry hit;
			if (!forceRefresh && Cache.TryGetValue(key, out hit) && hit.Snap != null && hit.Mtime == mtime
				&& (DateTime.UtcNow - hit.CreatedUtc).TotalMilliseconds <= MaxAgeMs)
			{
				hit.Used = ++_useSeq;
				CacheHits++;
				// 共享同一份数组，只换打点标记，避免复制几万个对象
				return new DirSnapshot
				{
					Dir = hit.Snap.Dir,
					Pattern = hit.Snap.Pattern,
					MtimeUtc = hit.Snap.MtimeUtc,
					Dirs = hit.Snap.Dirs,
					Files = hit.Snap.Files,
					FromCache = true,
					EnumerateMs = 0
				};
			}

			Stopwatch sw = Stopwatch.StartNew();
			List<DirEntry> dirs = new List<DirEntry>();
			List<DirEntry> files = new List<DirEntry>();
			try
			{
				DirectoryInfo di = new DirectoryInfo(dir);
				foreach (DirectoryInfo d in di.EnumerateDirectories())
				{
					dirs.Add(new DirEntry { Path = d.FullName, Name = d.Name, IsDir = true });
				}
				foreach (FileInfo f in di.EnumerateFiles(pattern))
				{
					long len = 0;
					try { len = f.Length; } catch { }
					files.Add(new DirEntry { Path = f.FullName, Name = f.Name, Size = len });
				}
			}
			catch
			{
				// 没权限/目录被删：返回已经读到的部分，界面照样能显示
			}
			dirs.Sort(CompareByName);
			files.Sort(CompareByName);
			sw.Stop();
			LastEnumerateMs = sw.ElapsedMilliseconds;
			CacheMisses++;

			DirSnapshot snap = new DirSnapshot
			{
				Dir = dir,
				Pattern = pattern,
				MtimeUtc = mtime,
				Dirs = dirs.ToArray(),
				Files = files.ToArray(),
				FromCache = false,
				EnumerateMs = sw.ElapsedMilliseconds
			};
			Cache[key] = new CacheEntry { Mtime = mtime, CreatedUtc = DateTime.UtcNow, Snap = snap, Used = ++_useSeq };
			TrimLocked();
			return snap;
		}
	}

	/// <summary>清掉全部缓存（重新导入/修后缀这类会成批改文件的操作后调）。</summary>
	public static void Clear()
	{
		lock (Gate)
		{
			Cache.Clear();
		}
	}

	/// <summary>清掉某个目录的缓存（该目录下有增删改时调，避免显示旧列表）。</summary>
	public static void ClearDir(string dir)
	{
		if (string.IsNullOrEmpty(dir)) return;
		lock (Gate)
		{
			List<string> drop = new List<string>();
			foreach (string k in Cache.Keys)
			{
				if (k.StartsWith(dir + "|", StringComparison.OrdinalIgnoreCase)) drop.Add(k);
			}
			for (int i = 0; i < drop.Count; i++) Cache.Remove(drop[i]);
		}
	}

	/// <summary>列表里显示的大小：和原来 FilesPage 的写法一致（&lt;1KB 显示 B，否则一位小数 KB）。</summary>
	public static string FormatSize(long bytes)
	{
		if (bytes < 1024) return bytes + " B";
		return (bytes / 1024.0).ToString("0.0") + " KB";
	}

	private static int CompareByName(DirEntry a, DirEntry b)
	{
		return StringComparer.OrdinalIgnoreCase.Compare(a == null ? "" : a.Name, b == null ? "" : b.Name);
	}

	private static void TrimLocked()
	{
		int total = 0;
		foreach (CacheEntry e in Cache.Values)
		{
			if (e.Snap == null) continue;
			total += e.Snap.DirCount + e.Snap.FileCount;
		}
		while (Cache.Count > MaxDirs || (Cache.Count > 1 && total > MaxItems))
		{
			string oldestKey = null;
			long oldest = long.MaxValue;
			foreach (KeyValuePair<string, CacheEntry> kv in Cache)
			{
				if (kv.Value.Used < oldest) { oldest = kv.Value.Used; oldestKey = kv.Key; }
			}
			if (oldestKey == null) break;
			CacheEntry gone;
			if (Cache.TryGetValue(oldestKey, out gone) && gone.Snap != null)
				total -= gone.Snap.DirCount + gone.Snap.FileCount;
			Cache.Remove(oldestKey);
		}
	}
}
