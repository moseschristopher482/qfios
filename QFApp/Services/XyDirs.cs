using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

/// <summary>
/// App 的工作目录结构 —— 与原版桌面版一致：
///   {AppData}/XY/方案组/   方案文件 .fan
///   {AppData}/XY/公式库/   公式库 .txt/.xyk
///   {AppData}/XY/分公式/   分公式结果
///   {AppData}/XY/固定号码/ 固定号码分组
///
/// 首次运行时把包内 328 个 .fan 样本拷进「方案组」，这样「方案计算」开箱就能算，
/// 用户也可以把自己的 .fan 直接丢进这个目录。
/// </summary>
public static class XyDirs
{
	private static bool _ready;
	private static readonly object Gate = new object();

	/// <summary>测试用：指定 XY 根目录（本地回归测试时避免依赖 MAUI FileSystem）。</summary>
	public static string RootOverride;

	/// <summary>
	/// 数据根目录：iOS 放 Documents/XY（这样「文件」App 和 Filza 都能直接看到，
	/// UIFileSharingEnabled 生效）；其它平台退化到 AppDataDirectory。
	/// </summary>
	public static string Root
	{
		get
		{
			if (RootOverride != null) return RootOverride;
			string docs = "";
			try { docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); } catch { }
			if (string.IsNullOrEmpty(docs)) docs = FileSystem.AppDataDirectory;
			return Path.Combine(docs, "XY");
		}
	}

	public static string PlanDir { get { return Path.Combine(Root, "方案组"); } }
	public static string LibDir { get { return Path.Combine(Root, "公式库"); } }
	public static string FenDir { get { return Path.Combine(Root, "分公式"); } }
	public static string FixedDir { get { return Path.Combine(Root, "固定号码"); } }
	// 桌面版 XY 下还有这些目录；文件 App / Filza 里看起来要和桌面版一致
	public static string ParamDir { get { return Path.Combine(Root, "参数选择"); } }
	public static string DrawDir { get { return Path.Combine(Root, "开奖数据"); } }
	public static string ScriptDir { get { return Path.Combine(Root, "方案脚本"); } }
	public static string FileGroupDir { get { return Path.Combine(Root, "文件分组"); } }
	public static string DataDir { get { return Path.Combine(Root, "数据"); } }
	public static string TempDir { get { return Path.Combine(Root, "临时公式"); } }
	public static string ResultDir { get { return Path.Combine(Root, "方案结果"); } }
	/// <summary>配置目录：AI 配置、抓取源/统计/记录、自定属性、解析提示、日志等内部文件都收这里。</summary>
	public static string ConfigDir { get { return Path.Combine(Root, "配置"); } }
	public static string Cfg(string name) { return Path.Combine(ConfigDir, name); }

	/// <summary>内部文件清单：启动时把 XY 根目录下遗留的挪进「配置」，日志类直接删掉。</summary>
	public static readonly string[] ConfigNames =
	{
		"AI配置.json", "抓取源.json", "抓取统计.json", "抓取记录.json", "自定属性.sh5", "解析提示.json", "自定参数.ca5"
	};
	public static readonly string[] LogNames =
	{
		"崩溃日志.txt", "抓取日志.txt", "更新日志.txt", "界面卡顿.log", "运行日志.txt", "AI配置.log"
	};

	/// <summary>把根目录下散落的配置/日志整理进「配置」文件夹（幂等，失败静默）。</summary>
	public static void OrganizeConfigFiles()
	{
		try
		{
			string root = Root;
			if (string.IsNullOrEmpty(root)) return;
			string cfg = ConfigDir;
			Directory.CreateDirectory(cfg);
			foreach (string n in ConfigNames)
			{
				try
				{
					string src = Path.Combine(root, n);
					if (!File.Exists(src)) continue;
					string dst = Path.Combine(cfg, n);
					if (File.Exists(dst)) File.Delete(src);
					else File.Move(src, dst);
				}
				catch { }
			}
			foreach (string n in LogNames)
			{
				try
				{
					string old = Path.Combine(root, n);
					string cur = Path.Combine(cfg, n);
					if (File.Exists(old)) File.Delete(old);
					if (File.Exists(cur)) File.Delete(cur);
				}
				catch { }
			}
		}
		catch { }
	}

	/// <summary>
	/// 方案里存路径的写法：相对「XY 的上一级」，也就是 <c>XY/公式库/三十二个公式库</c> 这种。
	/// 桌面版方案本来就存在装软件的同一层（XY 是它下面的子目录），相对写法换机器/换手机都不用改；
	/// 而 iOS 的 Documents 路径带随机容器号，存绝对路径重装后就废了。
	/// 传进来的本来就是相对写法 → 原样返回（分隔符统一成 /）。
	/// </summary>
	public static string ToXyRelative(string path)
	{
		if (string.IsNullOrEmpty(path)) return "";
		try
		{
			string t = path.Trim().Trim('"');
			if (!Path.IsPathRooted(t)) return t.Replace('\\', '/');
			string xy = Root.TrimEnd('\\', '/');
			string parent = Path.GetDirectoryName(xy);
			if (string.IsNullOrEmpty(parent)) return path;
			string root = Path.GetFullPath(parent).TrimEnd('\\', '/');
			string full = Path.GetFullPath(t);
			string sep = Path.DirectorySeparatorChar.ToString();
			if (string.Equals(full.TrimEnd('\\', '/'), root, StringComparison.OrdinalIgnoreCase))
				return Path.GetFileName(xy);
			if (full.StartsWith(root + sep, StringComparison.OrdinalIgnoreCase))
				return full.Substring(root.Length + 1).Replace('\\', '/');
			return path;   // XY 之外：只能原样存（真机上一般打不开，界面上会提示）
		}
		catch
		{
			return path;
		}
	}

	/// <summary>把 <c>XY/公式库/x</c> 这种相对写法还原成绝对路径；本来就是绝对路径就原样返回。</summary>
	public static string FromXyRelative(string text)
	{
		if (string.IsNullOrEmpty(text)) return "";
		try
		{
			string t = text.Trim().Trim('"');
			if (Path.IsPathRooted(t)) return t;
			string xy = Root.TrimEnd('\\', '/');
			string parent = Path.GetDirectoryName(xy);
			if (string.IsNullOrEmpty(parent)) return t;
			return Path.GetFullPath(Path.Combine(parent, t.Replace('/', Path.DirectorySeparatorChar)));
		}
		catch
		{
			return text;
		}
	}

	/// <summary>路径在 XY 树里的相对位置（给选择器定起始目录）；不在 XY 里返回 ""。</summary>
	public static string RelInXy(string path)
	{
		if (string.IsNullOrEmpty(path)) return "";
		try
		{
			string xy = Path.GetFullPath(Root).TrimEnd('\\', '/');
			string full = Path.GetFullPath(FromXyRelative(path));
			string sep = Path.DirectorySeparatorChar.ToString();
			if (string.Equals(full.TrimEnd('\\', '/'), xy, StringComparison.OrdinalIgnoreCase)) return "";
			if (full.StartsWith(xy + sep, StringComparison.OrdinalIgnoreCase)) return full.Substring(xy.Length + 1);
		}
		catch
		{
		}
		return "";
	}

	/// <summary>建目录 + 首次导入包内方案（幂等）。</summary>
	public static void Ensure()
	{
		lock (Gate)
		{
			// 老版本数据在 Library/XY，升级后搬到 Documents/XY（只搬第一次）
			try
			{
				string oldRoot = Path.Combine(FileSystem.AppDataDirectory, "XY");
				if (!string.Equals(oldRoot, Root, StringComparison.OrdinalIgnoreCase)
					&& Directory.Exists(oldRoot) && !Directory.Exists(Root))
				{
					CopyTree(oldRoot, Root);
					LastImportInfo = "已把旧目录搬到 Documents/XY";
				}
			}
			catch
			{
			}
			// 还有一种老布局：Documents 下面直接就是 公式库/方案组/分公式…
			// （Files 里能看到这些文件夹但前面没有 XY 目录），同样搬进 Documents/XY
			try
			{
				string docs = Path.GetDirectoryName(Root);
				if (!string.IsNullOrEmpty(docs) && !string.Equals(docs, Root, StringComparison.OrdinalIgnoreCase))
				{
					string[] legacy = { "方案组", "公式库", "分公式", "固定号码", "参数选择", "方案脚本", "开奖数据", "文件分组", "数据", "临时公式", "方案结果" };
					for (int i = 0; i < legacy.Length; i++)
					{
						string from = Path.Combine(docs, legacy[i]);
						string to = Path.Combine(Root, legacy[i]);
						if (Directory.Exists(from) && !Directory.Exists(to)) CopyTree(from, to);
					}
				}
			}
			catch
			{
			}

			// 先把根目录下散落的配置/日志挪进「配置」文件夹（只做一次，幂等）
			try { OrganizeConfigFiles(); } catch { }
			try
			{
				Directory.CreateDirectory(PlanDir);
				Directory.CreateDirectory(LibDir);
				Directory.CreateDirectory(FenDir);
				Directory.CreateDirectory(FixedDir);
				Directory.CreateDirectory(ParamDir);
				Directory.CreateDirectory(DrawDir);
				Directory.CreateDirectory(ScriptDir);
				Directory.CreateDirectory(FileGroupDir);
				Directory.CreateDirectory(DataDir);
				Directory.CreateDirectory(TempDir);
				Directory.CreateDirectory(ResultDir);
			}
			catch
			{
				return;
			}

			// XY 根目录下要有逍遥那两个数据文件：自定属性.sh5 / 自定参数.ca5。
			// 没有就从包内置那份复制过去（已有则一律不动，用户自己放的文件优先）。
			try { XyAttrFile.EnsureInstalled(); } catch { }
			// 参数池勾选文件同理：XY\参数选择\默认选择.csx（用户放的不覆盖）。
			try { ParamCsx.EnsureInstalled(); } catch { }

			if (_ready) return;
			_ready = true;

			// 已经导入过（且确实有文件）就不重复拷
			string marker = Path.Combine(PlanDir, ".imported");
			int have = 0;
			try { have = Directory.GetFiles(PlanDir, "*.fan", SearchOption.AllDirectories).Length; } catch { }
			if (have > 0)
			{
				try { File.WriteAllText(marker, "ok " + have); } catch { }
				LastImportInfo = "方案组已有 " + have + " 个 .fan";
				return;
			}

			try
			{
				int n = ImportBundledPlans();
				LastImportInfo = "导入自带方案 " + n + " 个";
				if (n > 0) { try { File.WriteAllText(marker, "imported " + n); } catch { } }
				else { _ready = false; }   // 一个都没导成就允许下次再试
			}
			catch (Exception ex)
			{
				LastImportInfo = "导入失败：" + ex.Message;
				_ready = false;
			}
		}
	}

	/// <summary>把公式库/临时公式/方案结果等目录里没有后缀的文本文件补上 .txt（老版本留下的）。</summary>
	public static int FixExtensions()
	{
		int fixedCount = 0;
		try
		{
			if (!Directory.Exists(Root)) return 0;
			foreach (string f in Directory.GetFiles(Root, "*", SearchOption.AllDirectories))
			{
				if (Path.GetExtension(f).Length != 0) continue;
				string dst = f + ".txt";
				try
				{
					if (!File.Exists(dst))
					{
						File.Move(f, dst);
						fixedCount++;
					}
				}
				catch
				{
				}
			}
		}
		catch
		{
		}
		return fixedCount;
	}

	/// <summary>整目录复制（搬旧数据用）。</summary>
	private static void CopyTree(string from, string to)
	{
		Directory.CreateDirectory(to);
		foreach (string f in Directory.GetFiles(from, "*", SearchOption.AllDirectories))
		{
			string rel = f.Substring(from.Length).TrimStart(Path.DirectorySeparatorChar);
			string dst = Path.Combine(to, rel);
			string dir = Path.GetDirectoryName(dst);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
			try { File.Copy(f, dst, true); } catch { }
		}
	}

	/// <summary>最近一次导入的情况（界面用于排查「为什么没有 fan」）。</summary>
	public static string LastImportInfo = "";

	/// <summary>强制重新导入包内方案（界面上手动触发）。</summary>
	public static Task<int> ReimportAsync()
	{
		return Task.Run(delegate
		{
			try { File.Delete(Path.Combine(PlanDir, ".imported")); } catch { }
			_ready = false;
			Ensure();
			try { return Directory.GetFiles(PlanDir, "*.fan", SearchOption.AllDirectories).Length; }
			catch { return 0; }
		});
	}

	/// <summary>列出方案组里的 .fan（递归）。</summary>
	public static List<string> ListPlans()
	{
		Ensure();
		List<string> list = new List<string>();
		try
		{
			foreach (string f in Directory.GetFiles(PlanDir, "*.fan", SearchOption.AllDirectories))
			{
				list.Add(f);
			}
		}
		catch
		{
		}
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list;
	}

	/// <summary>
	/// 按 manifest.json 把包内 .fan 写到 方案组（保留 方案组/各类/… 的子目录结构）。
	/// 返回成功写入的个数。
	/// </summary>
	private static int ImportBundledPlans()
	{
		string text = ReadAsset("qf/manifest.json");
		if (string.IsNullOrEmpty(text)) return 0;

		int written = 0;
		using (JsonDocument doc = JsonDocument.Parse(text))
		{
			JsonElement items;
			if (!doc.RootElement.TryGetProperty("items", out items)) return 0;
			foreach (JsonElement it in items.EnumerateArray())
			{
				string ext = Str(it, "ext");
				if (!string.Equals(ext, ".fan", StringComparison.OrdinalIgnoreCase)) continue;
				string id = Str(it, "id");
				string rel = Str(it, "rel");
				if (id.Length == 0 || rel.Length == 0) continue;

				byte[] bytes = ReadAssetBytes("qf/" + id + ".fan");
				if (bytes == null || bytes.Length < 16) continue;

				string target = Path.Combine(PlanDir, rel.Replace('/', Path.DirectorySeparatorChar));
				string dir = Path.GetDirectoryName(target);
				try
				{
					if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
					if (!File.Exists(target))
					{
						File.WriteAllBytes(target, bytes);
						written++;
					}
				}
				catch
				{
				}
			}
		}
		return written;
	}

	/// <summary>
	/// 从「文件」App（或分享面板）里挑一个 .fan 导入到方案组，返回提示文本。
	/// 同名文件自动改名成 xxx(1).fan，不覆盖已有方案。
	/// </summary>
	public static async Task<string> ImportFanAsync()
	{
		Ensure();
		try
		{
			FilePickerFileType type = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>>
			{
				{ DevicePlatform.iOS, new[] { "public.data", "public.item" } },
				{ DevicePlatform.MacCatalyst, new[] { "public.data", "public.item" } },
				{ DevicePlatform.Android, new[] { "*/*" } },
				{ DevicePlatform.WinUI, new[] { "*" } },
			});

			FileResult pick = await FilePicker.Default.PickAsync(new PickOptions
			{
				PickerTitle = "选择 .fan 方案文件",
				FileTypes = type
			});
			if (pick == null) return "没有选择文件。";

			return await ImportStreamAsync(pick.FileName, await pick.OpenReadAsync());
		}
		catch (Exception ex)
		{
			return "导入失败：" + ex.Message;
		}
	}

	/// <summary>把一段字节按文件名写进方案组（供分享面板/文档选择复用）。</summary>
	public static async Task<string> ImportStreamAsync(string fileName, Stream stream)
	{
		if (stream == null) return "导入失败：读不到文件内容。";
		Ensure();

		string name = string.IsNullOrWhiteSpace(fileName) ? ("导入_" + DateTime.Now.ToString("MMdd_HHmmss") + ".fan") : fileName;
		name = Path.GetFileName(name);
		if (!name.EndsWith(".fan", StringComparison.OrdinalIgnoreCase)) name += ".fan";

		string dir = PlanDir;
		string target = Path.Combine(dir, name);
		int n = 1;
		while (File.Exists(target))
		{
			string stem = Path.GetFileNameWithoutExtension(name);
			target = Path.Combine(dir, stem + "(" + n + ").fan");
			n++;
		}

		using (FileStream fs = File.Create(target))
		{
			await stream.CopyToAsync(fs);
		}
		stream.Dispose();

		FileInfo fi = new FileInfo(target);
		if (fi.Length < 20) return "导入失败：文件内容不对（只有 " + fi.Length + " 字节）。";
		return "已导入 " + Path.GetFileName(target) + "（" + Math.Max(1, fi.Length / 1024) + " KB）到方案组。";
	}

	private static string Str(JsonElement e, string name)
	{
		JsonElement v;
		if (e.TryGetProperty(name, out v) && v.ValueKind == JsonValueKind.String) return v.GetString() ?? "";
		return "";
	}

	private static string ReadAsset(string name)
	{
		byte[] b = ReadAssetBytes(name);
		return b == null ? null : System.Text.Encoding.UTF8.GetString(b);
	}

	private static byte[] ReadAssetBytes(string name)
	{
		try
		{
			// iOS 上同步阻塞取包内资源可能死锁，这里用 Task.Run 包一层
			using Stream s = PackageAsset.Open(name);
			using MemoryStream ms = new MemoryStream();
			s.CopyTo(ms);
			return ms.ToArray();
		}
		catch
		{
			return null;
		}
	}

	/// <summary>异步版本（启动时用，避免阻塞）。</summary>
	public static Task EnsureAsync()
	{
		return Task.Run(Ensure);
	}
}
