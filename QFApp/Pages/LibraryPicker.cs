using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices;
using Microsoft.Maui.Storage;
using QFApp.Services;

namespace QFApp.Pages;

/// <summary>
/// 「从公式库导入」的公共选择器：可以选单个文件，也可以选一个文件夹（整目录合并导入）。
/// 一个窗口存进 XY/公式库 的文件/文件夹，别的窗口都能选出来用。
/// </summary>
internal static class LibraryPicker
{
	private const int MaxShow = 40;

	/// <summary>先问「文件还是文件夹」，再选，载入到 target 输入框。返回是否载入成功。</summary>
	public static async Task<bool> PickAsync(Page page, Editor target, string title)
	{
		if (page == null || target == null) return false;
		string text = await PickTextAsync(page, title);
		if (string.IsNullOrEmpty(text)) return false;
		target.Text = text;
		return true;
	}

	/// <summary>只取文本（窗口1 这种没有输入框、把公式直接交给查询内核的场合）。</summary>
	public static async Task<string> PickTextAsync(Page page, string title)
	{
		if (page == null) return "";
		string mode = await Pickers.Choose(page, title ?? "从公式库导入", new string[] { "选择公式库文件", "选择文件夹（整目录导入）", "从文件 App / Filza 选文件" });
		if (string.IsNullOrEmpty(mode) || mode == "取消") return "";
		if (mode.StartsWith("选择文件夹", StringComparison.Ordinal)) return await PickFolderTextAsync(page, title);
		if (mode.StartsWith("从文件", StringComparison.Ordinal)) return await PickSystemTextAsync(page, title);
		return await PickFileTextAsync(page, title);
	}

	/// <summary>用 Filza 打开 App 的公式库目录（路径同时复制到剪贴板）。</summary>
	public static async Task OpenFilzaAsync(Page page, Editor target = null)
	{
		try
		{
			XyDirs.Ensure();
			string dir = XyDirs.LibDir;
			try { await Microsoft.Maui.ApplicationModel.DataTransfer.Clipboard.SetTextAsync(dir); } catch { }
			bool ok = false;
			try { await Microsoft.Maui.ApplicationModel.Launcher.Default.OpenAsync(new Uri("filza://" + dir)); ok = true; } catch { }
			if (!ok)
			{
				try { await Microsoft.Maui.ApplicationModel.Launcher.Default.OpenAsync(new Uri("filza://")); ok = true; } catch { }
			}
			if (!ok && page != null)
			{
				await page.DisplayAlert("打不开 Filza",
					"目录：" + dir + "\n\n可以手动打开 Filza 复制文件，或点「从公式库选文件」。", "好");
			}
			// 从 Filza 切回来时自动弹出公式库选择
			try
			{
				Microsoft.Maui.Controls.Window win = Microsoft.Maui.Controls.Application.Current != null
					&& Microsoft.Maui.Controls.Application.Current.Windows.Count > 0
					? Microsoft.Maui.Controls.Application.Current.Windows[0] : null;
				if (win != null)
				{
					EventHandler h = null;
					h = async delegate
					{
						win.Resumed -= h;
						try
						{
							if (target != null)
							{
								await PickFileAsync(page, target, "从公式库选文件（已从 Filza 返回）");
							}
							else if (page != null)
							{
								await page.DisplayAlert("已回到 App", "现在点「从公式库选文件」即可。", "好");
							}
						}
						catch
						{
						}
					};
					win.Resumed += h;
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	/// <summary>系统文件选择 → 填进输入框。</summary>
	public static async Task<bool> PickSystemAsync(Page page, Editor target, string title)
	{
		string text = await PickSystemTextAsync(page, title);
		if (string.IsNullOrEmpty(text)) return false;
		target.Text = text;
		return true;
	}

	/// <summary>
	/// 「导入」按钮：直接用 App 自己的文件列表（FilesPage 选择模式）挑文件，不弹 iOS 文件选择器。
	/// 选中的文件如果不在公式库里，顺手复制一份进公式库，别的窗口也能选到。
	/// </summary>
	public static async Task<string> PickSystemTextAsync(Page page, string title)
	{
		try
		{
			// 只列文本类公式库文件：.fan 是二进制方案文件，误点会把乱码填进输入框
			string path = await FilesPage.PickAsync(page, title ?? "选择文件", ".txt|.xyk|.csv|.nq");
			if (string.IsNullOrEmpty(path)) return "";

			int bad;
			string text = FormulaLibrary.LoadText(path, out bad);
			if (string.IsNullOrWhiteSpace(text))
			{
				await page.DisplayAlert("导入失败", "这个文件里没有可读的公式：" + Path.GetFileName(path), "好");
				return "";
			}
			string name = Path.GetFileName(path);
			try
			{
				string libDir = Path.GetFullPath(FormulaLibrary.Dir);
				if (!Path.GetFullPath(path).StartsWith(libDir, StringComparison.OrdinalIgnoreCase))
				{
					FormulaLibrary.Save(name, text, false);
					name += "（已存入公式库）";
				}
			}
			catch
			{
			}
			// 成功提示不 await：先把文本交回调用方填进输入框，别让提示框卡住导入
			_ = page.DisplayAlert("已导入", name + "\n共 " + FormulaLibrary.CountLines(text) + " 条公式", "好");
			return text;
		}
		catch (Exception ex)
		{
			await page.DisplayAlert("导入失败", ex.Message, "好");
			return "";
		}
	}

	/// <summary>选单个公式库文件。</summary>
	public static async Task<bool> PickFileAsync(Page page, Editor target, string title)
	{
		string text = await PickFileTextAsync(page, title);
		if (string.IsNullOrEmpty(text)) return false;
		target.Text = text;
		return true;
	}

	/// <summary>选一个文件夹，把里面（含子目录）的公式库全部合并导入。</summary>
	public static async Task<bool> PickFolderAsync(Page page, Editor target, string title)
	{
		string text = await PickFolderTextAsync(page, title);
		if (string.IsNullOrEmpty(text)) return false;
		target.Text = text;
		return true;
	}

	/// <summary>
	/// 从公式库选文件：像文件管理器一样在公式库里逐级进入文件夹（从公式库根目录开始），
	/// 选中 .txt/.xyk 就载入。
	/// </summary>
	private static async Task<string> PickFileTextAsync(Page page, string title)
	{
		// 用 App 自带的文件夹选择页（照原版文件对话框：面包屑 + 文件夹/文件 + 大小）
		string picked = await FolderPickerPage.PickAsync(page, title ?? "从公式库选文件");
		if (string.IsNullOrEmpty(picked)) return "";
		int bad0;
		string pickedText = FormulaLibrary.LoadText(picked, out bad0);
		if (string.IsNullOrWhiteSpace(pickedText))
		{
			await page.DisplayAlert("载入失败", "这个文件里没有可读的公式：" + Path.GetFileName(picked), "好");
			return "";
		}
		await page.DisplayAlert("已导入", Path.GetFileName(picked) + "\n共 " + FormulaLibrary.CountLines(pickedText) + " 条公式", "好");
		return pickedText;
	}

	private static async Task<string> PickFileTextOldAsync(Page page, string title)
	{
		string rel = "";
		while (true)
		{
			// 自己写的文件夹浏览：从 XY 根目录开始，可以进任意子目录（公式库/开奖数据/方案组…）
			string dir = string.IsNullOrEmpty(rel) ? XyDirs.Root : Path.Combine(XyDirs.Root, rel);
			List<string> dirs = new List<string>();
			List<string> files = new List<string>();
			try
			{
				if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
				foreach (string d in Directory.GetDirectories(dir)) dirs.Add(Path.GetFileName(d));
				foreach (string f in Directory.GetFiles(dir, "*.txt")) files.Add(Path.GetFileName(f));
				foreach (string f in Directory.GetFiles(dir, "*.xyk")) files.Add(Path.GetFileName(f));
			}
			catch
			{
			}
			dirs.Sort(StringComparer.OrdinalIgnoreCase);
			files.Sort(StringComparer.OrdinalIgnoreCase);

			List<string> items = new List<string>();
			List<string> acts = new List<string>();
			if (rel.Length > 0)
			{
				items.Add("⬆ 上一级");
				acts.Add("..");
			}
			foreach (string d in dirs) { items.Add("📁 " + d); acts.Add("D:" + d); }
			foreach (string f in files) { items.Add("📄 " + f); acts.Add("F:" + f); }

			if (items.Count == 0)
			{
				await page.DisplayAlert("这里没有公式库文件",
					"当前目录：" + dir + "\n\n先在结果框 ⋮ →「存入公式库」，或把 .txt/.xyk 放进这个目录。", "好");
				return "";
			}
			if (items.Count > MaxShow)
			{
				items = items.GetRange(0, MaxShow);
				acts = acts.GetRange(0, MaxShow);
			}

			string where = string.IsNullOrEmpty(rel) ? "公式库" : "公式库/" + rel.Replace(Path.DirectorySeparatorChar, '/');
			string pick = await Pickers.Choose(page, (title ?? "从公式库导入") + "（" + where + "）", items);
			if (string.IsNullOrEmpty(pick) || pick == "取消") return "";
			int idx = items.IndexOf(pick);
			if (idx < 0) return "";
			string act = acts[idx];

			if (act == "..")
			{
				int i = rel.LastIndexOf(Path.DirectorySeparatorChar);
				rel = i > 0 ? rel.Substring(0, i) : "";
				continue;
			}
			if (act.StartsWith("D:", StringComparison.Ordinal))
			{
				string sub = act.Substring(2);
				rel = string.IsNullOrEmpty(rel) ? sub : Path.Combine(rel, sub);
				continue;
			}

			string path = Path.Combine(dir, act.Substring(2));
			int bad;
			string text = FormulaLibrary.LoadText(path, out bad);
			if (string.IsNullOrWhiteSpace(text))
			{
				await page.DisplayAlert("载入失败", "这个文件里没有可读的公式：" + act.Substring(2), "好");
				continue;
			}
			await page.DisplayAlert("已导入", act.Substring(2) + "\n共 " + FormulaLibrary.CountLines(text) + " 条公式", "好");
			return text;
		}
	}

	private static async Task<string> PickFolderTextAsync(Page page, string title)
	{
		List<string> dirs = FormulaLibrary.Directories();
		if (dirs.Count == 0)
		{
			await page.DisplayAlert("公式库是空的",
				"先在结果框右上角 ⋮ →「存入公式库」，或把 .txt/.xyk 放进 公式库 目录。\n\n目录：" + FormulaLibrary.Dir,
				"好");
			return "";
		}

		List<string> shown = new List<string>();
		for (int i = 0; i < dirs.Count && i < MaxShow; i++)
			shown.Add(string.IsNullOrEmpty(dirs[i]) ? "（整个公式库）" : dirs[i]);
		string pick = await Pickers.Choose(page, title ?? "从公式库文件夹导入", shown);
		if (string.IsNullOrEmpty(pick) || pick == "取消") return "";
		int idx = shown.IndexOf(pick);
		if (idx < 0) return "";

		int files, bad;
		string text = FormulaLibrary.LoadDirectory(dirs[idx], out files, out bad);
		if (string.IsNullOrWhiteSpace(text))
		{
			await page.DisplayAlert("载入失败", "这个文件夹里没有可读的公式库：" + shown[idx], "好");
			return "";
		}
		await page.DisplayAlert("已导入文件夹",
			shown[idx] + "\n共 " + files + " 个公式库文件、" + FormulaLibrary.CountLines(text) + " 条公式"
			+ (bad > 0 ? "\n（跳过 " + bad + " 条无效公式）" : ""), "好");
		return text;
	}
}
