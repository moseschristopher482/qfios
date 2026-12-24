using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;

namespace QFApp.Services;

/// <summary>
/// 本地模型管理：列出可用模型、断点续传下载（国内镜像优先）、删除。
/// 模型放在 AppData/models 下，推理引擎接入后直接读这里的文件。
/// </summary>
public static class LocalModelStore
{
	public sealed class ModelInfo
	{
		public string Name = "";
		public string FileName = "";
		public long SizeHint;
		public string Note = "";
		/// <summary>下载地址，按顺序尝试：国内镜像 → 官方。</summary>
		public string[] Urls = new string[0];
	}

	private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromMinutes(30) };

	public static string Dir
	{
		get
		{
			string d = Path.Combine(FileSystem.AppDataDirectory, "models");
			Directory.CreateDirectory(d);
			return d;
		}
	}

	private static string[] Mirrors(string repo, string file)
	{
		return new[]
		{
			"https://hf-mirror.com/" + repo + "/resolve/main/" + file,
			"https://www.modelscope.cn/models/" + repo + "/resolve/master/" + file,
			"https://huggingface.co/" + repo + "/resolve/main/" + file
		};
	}

	public static readonly List<ModelInfo> Builtin = new List<ModelInfo>
	{
		new ModelInfo
		{
			Name = "Qwen2.5-0.5B-Instruct Q4",
			FileName = "qwen2.5-0.5b-instruct-q4_k_m.gguf",
			SizeHint = 398_000_000,
			Note = "最小可用，约 400 MB",
			Urls = Mirrors("Qwen/Qwen2.5-0.5B-Instruct-GGUF", "qwen2.5-0.5b-instruct-q4_k_m.gguf")
		},
		new ModelInfo
		{
			Name = "Qwen2.5-0.5B-Instruct Q5",
			FileName = "qwen2.5-0.5b-instruct-q5_k_m.gguf",
			SizeHint = 470_000_000,
			Note = "比 Q4 精度高一点，约 470 MB",
			Urls = Mirrors("Qwen/Qwen2.5-0.5B-Instruct-GGUF", "qwen2.5-0.5b-instruct-q5_k_m.gguf")
		},
		new ModelInfo
		{
			Name = "Qwen2.5-1.5B-Instruct Q4",
			FileName = "qwen2.5-1.5b-instruct-q4_k_m.gguf",
			SizeHint = 1_100_000_000,
			Note = "效果更好，约 1.1 GB",
			Urls = Mirrors("Qwen/Qwen2.5-1.5B-Instruct-GGUF", "qwen2.5-1.5b-instruct-q4_k_m.gguf")
		},
		new ModelInfo
		{
			Name = "Qwen2.5-1.5B-Instruct Q5",
			FileName = "qwen2.5-1.5b-instruct-q5_k_m.gguf",
			SizeHint = 1_300_000_000,
			Note = "精度更高，约 1.3 GB，8G 内存的机器才建议",
			Urls = Mirrors("Qwen/Qwen2.5-1.5B-Instruct-GGUF", "qwen2.5-1.5b-instruct-q5_k_m.gguf")
		},
		new ModelInfo
		{
			Name = "Qwen2.5-3B-Instruct Q3_K_M",
			FileName = "qwen2.5-3b-instruct-q3_k_m.gguf",
			SizeHint = 1_724_000_000,
			Note = "比 1.5B 聪明一截，约 1.7 GB；6G 内存机型可用",
			Urls = Mirrors("Qwen/Qwen2.5-3B-Instruct-GGUF", "qwen2.5-3b-instruct-q3_k_m.gguf")
		},
		new ModelInfo
		{
			Name = "Qwen2.5-3B-Instruct Q2_K",
			FileName = "qwen2.5-3b-instruct-q2_k.gguf",
			SizeHint = 1_377_000_000,
			Note = "3B 里最小，约 1.4 GB；质量略降，内存紧就用它",
			Urls = Mirrors("Qwen/Qwen2.5-3B-Instruct-GGUF", "qwen2.5-3b-instruct-q2_k.gguf")
		}
	};

	public static string PathOf(ModelInfo m) => Path.Combine(Dir, m.FileName);

	public static long DownloadedBytes(ModelInfo m)
	{
		try
		{
			string p = PathOf(m);
			return File.Exists(p) ? new FileInfo(p).Length : 0;
		}
		catch
		{
			return 0;
		}
	}

	public static bool IsDownloaded(ModelInfo m)
	{
		long len = DownloadedBytes(m);
		if (len <= 0) return false;
		if (m.SizeHint <= 0) return true;
		return len >= m.SizeHint * 0.98;
	}

	public static List<string> Installed()
	{
		List<string> list = new List<string>();
		try
		{
			foreach (string f in Directory.GetFiles(Dir, "*.gguf")) list.Add(Path.GetFileName(f));
		}
		catch
		{
		}
		return list;
	}

	/// <summary>断点续传下载；多个镜像依次尝试。progress 回调 0..1。</summary>
	public static async Task<string> DownloadAsync(ModelInfo m, IProgress<double> progress, CancellationToken ct)
	{
		string path = PathOf(m);
		long have = DownloadedBytes(m);

		HttpResponseMessage resp = null;
		Exception last = null;
		foreach (string url in m.Urls)
		{
			if (string.IsNullOrEmpty(url)) continue;
			try
			{
				HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Get, url);
				if (have > 0) req.Headers.Range = new RangeHeaderValue(have, null);
				HttpResponseMessage r2 = await Http.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, ct);
				if (!r2.IsSuccessStatusCode)
				{
					last = new Exception("HTTP " + (int)r2.StatusCode);
					r2.Dispose();
					continue;
				}
				resp = r2;
				break;
			}
			catch (Exception ex)
			{
				last = ex;
			}
		}
		if (resp == null) throw last ?? new Exception("所有下载地址都失败");

		using (resp)
		{
			long total = (resp.Content.Headers.ContentLength ?? 0) + (have > 0 ? have : 0);
			if (total <= 0) total = m.SizeHint;

			using Stream src = await resp.Content.ReadAsStreamAsync(ct);
			using FileStream dst = new FileStream(path, have > 0 ? FileMode.Append : FileMode.Create, FileAccess.Write, FileShare.None);

			byte[] buf = new byte[1 << 20];
			long got = have;
			while (true)
			{
				int n = await src.ReadAsync(buf, 0, buf.Length, ct);
				if (n <= 0) break;
				await dst.WriteAsync(buf, 0, n, ct);
				got += n;
				if (total > 0) progress?.Report(Math.Min(1.0, (double)got / total));
			}
			progress?.Report(1.0);
		}
		return path;
	}

	// ---------- 后台下载任务（离开页面也继续，回来能看到进度） ----------

	public sealed class Job
	{
		public string State = "";     // downloading / done / error / cancel
		public double Pct;
		public string Error = "";
		public CancellationTokenSource Cts;
	}

	private static readonly Dictionary<string, Job> _jobs = new Dictionary<string, Job>();

	public static Job JobOf(string fileName)
	{
		lock (_jobs)
		{
			Job j;
			if (_jobs.TryGetValue(fileName, out j)) return j;
			return null;
		}
	}

	/// <summary>开始后台下载；已经在跑就返回 false。</summary>
	public static bool StartDownload(ModelInfo m)
	{
		lock (_jobs)
		{
			Job old;
			if (_jobs.TryGetValue(m.FileName, out old) && old.State == "downloading") return false;
		}
		Job job = new Job { State = "downloading" };
		job.Cts = new CancellationTokenSource();
		lock (_jobs) { _jobs[m.FileName] = job; }

		_ = Task.Run(async delegate
		{
			Progress<double> p = new Progress<double>(v => job.Pct = v);
#if IOS
			// iOS 切到后台会把 App 挂起，这里申请一段后台执行时间，
			// 让下载在切出去后还能继续跑（系统给的额度有限，回前台会自动接着下）
			UIKit.UIApplication app = UIKit.UIApplication.SharedApplication;
			var bg = app.BeginBackgroundTask("model-download", delegate
			{
				job.State = "error";
				job.Error = "后台时间用完，已暂停；回 App 点「继续下载」接着下";
				try { job.Cts.Cancel(); } catch { }
			});
			try
			{
				await DownloadAsync(m, p, job.Cts.Token).ConfigureAwait(false);
				job.Pct = 1.0;
				job.State = "done";
			}
			catch (OperationCanceledException)
			{
				job.State = "cancel";
			}
			catch (Exception ex)
			{
				job.State = "error";
				job.Error = ex.Message;
			}
			finally
			{
				try { app.EndBackgroundTask(bg); } catch { }
			}
#else
			try
			{
				await DownloadAsync(m, p, job.Cts.Token).ConfigureAwait(false);
				job.Pct = 1.0;
				job.State = "done";
			}
			catch (OperationCanceledException)
			{
				job.State = "cancel";
			}
			catch (Exception ex)
			{
				job.State = "error";
				job.Error = ex.Message;
			}
#endif
		});
		return true;
	}

	public static void CancelDownload(ModelInfo m)
	{
		lock (_jobs)
		{
			Job j;
			if (_jobs.TryGetValue(m.FileName, out j) && j.Cts != null) j.Cts.Cancel();
		}
	}

	public static void Delete(ModelInfo m)
	{
		try
		{
			string p = PathOf(m);
			if (File.Exists(p)) File.Delete(p);
		}
		catch
		{
		}
	}
}
