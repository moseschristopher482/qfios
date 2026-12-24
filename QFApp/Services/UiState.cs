using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;

namespace QFApp.Services;

/// <summary>
/// 界面记忆的底层存储。默认实现是 Preferences（iOS = NSUserDefaults，杀进程/重开 App 还在）；
/// 自测时可以换成内存实现（见 UiState.Store），这样不带手机也能验证「重建页面后值还在」。
/// </summary>
public interface IUiStateStore
{
	string Read(string key);
	void Write(string key, string value);
	void Remove(string key);
}

/// <summary>Preferences 版存储：统一按字符串存，类型只在读写时转。</summary>
public sealed class PreferencesUiStateStore : IUiStateStore
{
	public string Read(string key)
	{
		try { return Microsoft.Maui.Storage.Preferences.Get(key, (string)null); }
		catch { return null; }
	}

	public void Write(string key, string value)
	{
		try { Microsoft.Maui.Storage.Preferences.Set(key, value ?? ""); }
		catch { }
	}

	public void Remove(string key)
	{
		try
		{
			// 不要用 Preferences.ContainsKey：电脑版的兼容层（flpc/Compat.cs）只实现了 Get/Set/Remove。
			// Get(key, (string)null) 在手机端（iOS NSUserDefaults）和兼容层语义一致：没存过 = null。
			if (Microsoft.Maui.Storage.Preferences.Get(key, (string)null) != null) Microsoft.Maui.Storage.Preferences.Remove(key);
		}
		catch { }
	}
}

/// <summary>
/// 全 App 统一的「界面记忆」：所有窗口的控件值都只走这里，不再每页各写一套 Preferences。
///
/// key 规则：<c>ui.window{N}.{key}</c>，N = 窗口编号（1..9，与标题栏「窗口N」一致）；
/// 需要按方案分开的档（目前只有窗口7）用 <c>ui.window{N}.{scope}.{key}</c>。
///   例：ui.window1.terms = 6        窗口1 的「项数」
///       ui.window6.groups = 2       窗口6 的「组数」
///       ui.window7.plan1a2b3c4d.terms = 50   某个 .fan 方案自己的「连算N期」
///
/// 写入是防抖的（默认 200ms）：Entry 每敲一个字都调 Set 也只落盘一次；
/// 页面 OnDisappearing / 切换窗口前调 Flush() 立刻落盘。
/// 未落盘的值也在内存里（Get 先看待写队列），所以同一进程内切窗口读到的永远是最新值。
///
/// 支持 string / int / bool / double（long/float/其它 IFormattable 也能存）；
/// 参数勾选这类集合用 <see cref="GetIds"/> / <see cref="SetIds"/>（逗号分隔的 id 串）。
/// 回滚入口：<see cref="ClearWindow"/> / <see cref="ClearAll"/>（关于页隐藏入口「清除所有界面记忆」）。
/// </summary>
public static class UiState
{
	/// <summary>所有界面记忆键的前缀。ClearAll 只清这一片，不碰 AI Key、彩种、主题这些业务设置。</summary>
	public const string KeyPrefix = "ui.";

	/// <summary>已写过哪些键：Preferences 不能枚举，自己维护一份索引（兜底用）。</summary>
	private const string IndexKey = KeyPrefix + "index";

	private static readonly object Gate = new object();
	/// <summary>还没落盘的值（防抖窗口内）。</summary>
	private static readonly Dictionary<string, string> Pending = new Dictionary<string, string>(StringComparer.Ordinal);
	private static HashSet<string> _known;
	private static Timer _timer;

	/// <summary>防抖时间（毫秒）。≤0 = 每次 Set 立刻落盘。</summary>
	public static int DebounceMs = 200;

	/// <summary>底层存储（默认 Preferences；测试时可替换）。</summary>
	public static IUiStateStore Store = new PreferencesUiStateStore();

	// ------------------------------------------------------------------ key 规则

	/// <summary>窗口通用档：ui.window{N}.{key}。</summary>
	public static string KeyOf(int window, string key)
	{
		return KeyPrefix + "window" + window.ToString(CultureInfo.InvariantCulture) + "." + key;
	}

	/// <summary>分档（按方案等）：ui.window{N}.{scope}.{key}。</summary>
	public static string KeyOf(int window, string scope, string key)
	{
		string head = KeyPrefix + "window" + window.ToString(CultureInfo.InvariantCulture) + ".";
		if (string.IsNullOrEmpty(scope)) return head + key;
		return head + scope + "." + key;
	}

	/// <summary>这个窗口下所有记忆键（清除时列给用户看 / 自检用）。</summary>
	public static List<string> KeysOf(int window)
	{
		string head = KeyOf(window, "");
		List<string> list = new List<string>();
		lock (Gate)
		{
			foreach (string k in Pending.Keys) if (k.StartsWith(head, StringComparison.Ordinal) && !list.Contains(k)) list.Add(k);
			foreach (string k in KnownKeys()) if (k.StartsWith(head, StringComparison.Ordinal) && !list.Contains(k)) list.Add(k);
		}
		return list;
	}

	// ------------------------------------------------------------------ 读 / 写

	/// <summary>读一个设置；没存过（或存的格式不对）就返回 fallback。</summary>
	public static T Get<T>(int window, string key, T fallback)
	{
		return Parse<T>(ReadRaw(KeyOf(window, key)), fallback);
	}

	/// <summary>写一个设置（防抖落盘）。</summary>
	public static void Set<T>(int window, string key, T value)
	{
		SetRaw(KeyOf(window, key), Format(value));
	}

	/// <summary>分档读（按方案分开记的时候用）。</summary>
	public static T GetScoped<T>(int window, string scope, string key, T fallback)
	{
		return Parse<T>(ReadRaw(KeyOf(window, scope, key)), fallback);
	}

	/// <summary>分档写。</summary>
	public static void SetScoped<T>(int window, string scope, string key, T value)
	{
		SetRaw(KeyOf(window, scope, key), Format(value));
	}

	/// <summary>读过没有（区分「存过空值」和「从没存过」）。</summary>
	public static bool Has<T>(int window, string key)
	{
		return ContainsRaw(KeyOf(window, key));
	}

	public static bool HasScoped(int window, string scope, string key)
	{
		return ContainsRaw(KeyOf(window, scope, key));
	}

	/// <summary>按完整 key 写（迁移老键、批量搬东西时用）。</summary>
	public static void SetRaw(string fullKey, string text)
	{
		if (string.IsNullOrEmpty(fullKey)) return;
		lock (Gate)
		{
			Pending[fullKey] = text ?? "";
			Schedule();
		}
	}

	/// <summary>按完整 key 读（待写队列优先，保证同一进程内读到最新值）。</summary>
	public static string ReadRaw(string fullKey)
	{
		if (string.IsNullOrEmpty(fullKey)) return null;
		lock (Gate)
		{
			string v;
			if (Pending.TryGetValue(fullKey, out v)) return v;
		}
		try { return Store.Read(fullKey); }
		catch { return null; }
	}

	private static bool ContainsRaw(string fullKey)
	{
		if (string.IsNullOrEmpty(fullKey)) return false;
		lock (Gate)
		{
			if (Pending.ContainsKey(fullKey)) return true;
		}
		try { return Store.Read(fullKey) != null; }
		catch { return false; }
	}

	// ------------------------------------------------------------------ 参数勾选这类 id 集合

	/// <summary>读一组 id（逗号分隔）。从没存过 = null；存过空串 = 空集合（用户全取消勾选）。</summary>
	public static List<int> GetIds(int window, string key)
	{
		return ParseIds(ReadRaw(KeyOf(window, key)));
	}

	public static List<int> GetIdsScoped(int window, string scope, string key)
	{
		return ParseIds(ReadRaw(KeyOf(window, scope, key)));
	}

	public static void SetIds(int window, string key, IEnumerable<int> ids)
	{
		SetRaw(KeyOf(window, key), IdsText(ids));
	}

	public static void SetIdsScoped(int window, string scope, string key, IEnumerable<int> ids)
	{
		SetRaw(KeyOf(window, scope, key), IdsText(ids));
	}

	/// <summary>id 集合 → 逗号串（排序后写，方便人看）。</summary>
	public static string IdsText(IEnumerable<int> ids)
	{
		if (ids == null) return "";
		List<int> list = new List<int>(ids);
		list.Sort();
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		foreach (int id in list) sb.Append(id).Append(',');
		return sb.ToString();
	}

	/// <summary>逗号串 → id 集合；null（没存过）返回 null，空串返回空集合。</summary>
	public static List<int> ParseIds(string text)
	{
		if (text == null) return null;
		List<int> list = new List<int>();
		foreach (string s in text.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
		{
			int id;
			if (int.TryParse(s.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out id)) list.Add(id);
		}
		return list;
	}

	// ------------------------------------------------------------------ 落盘 / 清除

	/// <summary>把待写的值立刻落盘（离开页面、切窗口、清除前调用）。</summary>
	public static void Flush()
	{
		WritePending();
	}

	/// <summary>清掉某个窗口的全部记忆（窗口1..9）。</summary>
	public static void ClearWindow(int window)
	{
		ClearByPrefix(KeyOf(window, ""));
	}

	/// <summary>清掉所有窗口的界面记忆（关于页隐藏入口）。业务设置（AI Key/彩种/主题）不受影响。</summary>
	public static void ClearAll()
	{
		ClearByPrefix(KeyPrefix);
	}

	/// <summary>本地记忆条数（给「清除所有界面记忆」的确认框显示）。</summary>
	public static int CountAll()
	{
		lock (Gate)
		{
			HashSet<string> all = new HashSet<string>(KnownKeys(), StringComparer.Ordinal);
			foreach (string k in Pending.Keys) all.Add(k);
			return all.Count;
		}
	}

	private static void ClearByPrefix(string prefix)
	{
		List<string> keys = new List<string>();
		lock (Gate)
		{
			foreach (string k in new List<string>(Pending.Keys))
			{
				if (k.StartsWith(prefix, StringComparison.Ordinal)) { Pending.Remove(k); keys.Add(k); }
			}
			foreach (string k in new List<string>(KnownKeys()))
			{
				if (k.StartsWith(prefix, StringComparison.Ordinal)) keys.Add(k);
			}
			foreach (string k in keys) _known.Remove(k);
			if (_timer != null) { _timer.Dispose(); _timer = null; }
		}
		foreach (string k in keys)
		{
			try { Store.Remove(k); } catch { }
		}
		lock (Gate) { WriteIndex(); }
	}

	// ------------------------------------------------------------------ 内部：防抖 + 索引

	private static void Schedule()
	{
		int ms = DebounceMs;
		if (ms <= 0)
		{
			WritePending();      // 已在 Gate 里，lock 可重入
			return;
		}
		if (_timer == null) _timer = new Timer(delegate { WritePending(); }, null, ms, Timeout.Infinite);
		else _timer.Change(ms, Timeout.Infinite);
	}

	private static void WritePending()
	{
		Dictionary<string, string> copy;
		lock (Gate)
		{
			if (Pending.Count == 0) return;
			copy = new Dictionary<string, string>(Pending, StringComparer.Ordinal);
			Pending.Clear();
			if (_timer != null) { _timer.Dispose(); _timer = null; }
		}
		List<string> keys = new List<string>(copy.Keys);
		foreach (KeyValuePair<string, string> kv in copy)
		{
			try { Store.Write(kv.Key, kv.Value); } catch { }
		}
		lock (Gate)
		{
			bool changed = false;
			foreach (string k in keys)
			{
				if (k == IndexKey) continue;
				if (KnownKeys().Add(k)) changed = true;
			}
			if (changed) WriteIndex();
		}
	}

	private static HashSet<string> KnownKeys()
	{
		if (_known != null) return _known;
		HashSet<string> set = new HashSet<string>(StringComparer.Ordinal);
		try
		{
			string raw = Store.Read(IndexKey) ?? "";
			foreach (string s in raw.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
			{
				string k = s.Trim();
				if (k == IndexKey) continue;
				if (k.StartsWith(KeyPrefix, StringComparison.Ordinal)) set.Add(k);
			}
		}
		catch { }
		_known = set;
		return set;
	}

	private static void WriteIndex()
	{
		try
		{
			List<string> list = new List<string>(KnownKeys());
			list.Sort(StringComparer.Ordinal);
			Store.Write(IndexKey, string.Join(",", list.ToArray()));
		}
		catch { }
	}

	// ------------------------------------------------------------------ 内部：字符串 ↔ 类型

	private static string Format<T>(T value)
	{
		object o = value;
		if (o == null) return "";
		string s = o as string;
		if (s != null) return s;
		if (o is bool) return ((bool)o) ? "1" : "0";
		if (o is double) return ((double)o).ToString("R", CultureInfo.InvariantCulture);
		if (o is float) return ((float)o).ToString("R", CultureInfo.InvariantCulture);
		IFormattable f = o as IFormattable;
		if (f != null) return f.ToString(null, CultureInfo.InvariantCulture);
		return o.ToString();
	}

	private static T Parse<T>(string raw, T fallback)
	{
		if (raw == null) return fallback;
		Type t = typeof(T);
		if (t == typeof(string)) return (T)(object)raw;
		string s = raw.Trim();
		if (t == typeof(bool))
		{
			if (s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase)) return (T)(object)true;
			if (s == "0" || s.Equals("false", StringComparison.OrdinalIgnoreCase)) return (T)(object)false;
			return fallback;
		}
		if (s.Length == 0) return fallback;
		if (t == typeof(int))
		{
			int v;
			return int.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? (T)(object)v : fallback;
		}
		if (t == typeof(long))
		{
			long v;
			return long.TryParse(s, NumberStyles.Integer, CultureInfo.InvariantCulture, out v) ? (T)(object)v : fallback;
		}
		if (t == typeof(double))
		{
			double v;
			return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? (T)(object)v : fallback;
		}
		if (t == typeof(float))
		{
			float v;
			return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) ? (T)(object)v : fallback;
		}
		try { return (T)Convert.ChangeType(s, t, CultureInfo.InvariantCulture); }
		catch { return fallback; }
	}
}
