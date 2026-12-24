using System;
using System.Collections.Generic;
using Microsoft.Maui.Controls;

namespace QFApp.Services;

/// <summary>
/// 「控件 ↔ UiState」一条线绑好：<c>Load()</c> 回填一次，控件一改就写回
/// （UiState 内部 200ms 防抖，敲字不会每键落盘一次），离开页面再 <c>SaveNow()</c> 兜底一次。
///
/// 用法（页面构造函数最后，所有 Items 都加完之后）：
/// <code>
///   _ui = new UiBinder(6)
///       .Period(_period, "period")      // 期次存「目标期标签」，列表重建后再恢复
///       .EntryBox(_analyze, "analyze")  // 分析期数
///       .Picker(_dir, "dir")            // 方向
///       .Check(_raw, "raw");            // 组原始数据
///   _ui.Load();                         // 回填（期间的事件不写回）
///   ...
///   OnAppearing: FillPeriods(); _ui.LoadDeferred();   // 列表晚建好的项（期次）在这里补
///   OnDisappearing: _ui.SaveNow();                    // 兜底保存 + Flush
/// </code>
///
/// 两条硬规则：
///  1) <see cref="Suppress"/> 返回 true 时不记（例：窗口7 正按方案回填设计区，方案值优先，不许被记忆盖掉/写脏）；
///  2) <see cref="Off"/> 掉的绑定既不读也不写（例：窗口7 的「按方案一档」在没打开方案时是关的）。
/// </summary>
public sealed class UiBinder
{
	private readonly int _window;
	private string _scope;                       // null = 窗口通用档；"plan1a2b3c4d" = 某个方案自己的一档
	private readonly List<Action> _loads = new List<Action>();
	private readonly List<Action> _deferred = new List<Action>();   // 列表晚建好才能恢复的项（期次）
	private readonly List<Action> _saves = new List<Action>();
	private bool _loading;
	private bool _off;

	public UiBinder(int window, string scope = null)
	{
		_window = window;
		_scope = string.IsNullOrEmpty(scope) ? null : scope;
	}

	/// <summary>返回 true 时这次改动不记（正在按方案回填控件等）。</summary>
	public Func<bool> Suppress;

	/// <summary>正在回填（这期间控件事件不写回记忆）。</summary>
	public bool Loading { get { return _loading; } }

	/// <summary>绑了多少项（自检/日志用）。</summary>
	public int Count { get { return _saves.Count; } }

	/// <summary>整条绑定停用（既不读也不写）。</summary>
	public UiBinder Off() { _off = true; return this; }

	/// <summary>重新启用。</summary>
	public UiBinder On() { _off = false; return this; }

	/// <summary>换分档（同一个页面打开不同方案时用，事件只注册一次，不重复挂钩）。</summary>
	public void SetScope(string scope)
	{
		_scope = string.IsNullOrEmpty(scope) ? null : scope;
	}

	// ------------------------------------------------------------------ 绑定控件

	/// <summary>下拉框：按 SelectedIndex 记。def &lt; 0 = 用绑定那一刻控件的当前值当默认。</summary>
	public UiBinder Picker(Picker p, string key, int def = -1)
	{
		if (p == null) return this;
		int fallback = def >= 0 ? def : p.SelectedIndex;
		_loads.Add(delegate
		{
			int n = p.Items.Count;
			if (n == 0) return;
			int v = Get<int>(key, fallback);
			if (v < 0 || v >= n) v = Math.Max(0, Math.Min(fallback < 0 ? 0 : fallback, n - 1));
			p.SelectedIndex = v;
		});
		p.SelectedIndexChanged += delegate
		{
			if (p.SelectedIndex >= 0) Set<int>(key, p.SelectedIndex);
		};
		_saves.Add(delegate
		{
			if (p.SelectedIndex >= 0) Set<int>(key, p.SelectedIndex);
		});
		return this;
	}

	/// <summary>下拉框：按「条目文字」记（列表内容会被重建的下拉，如窗口7 的步骤类型/步骤）。</summary>
	public UiBinder PickerText(Picker p, string key)
	{
		if (p == null) return this;
		Action load = delegate
		{
			string saved = Get<string>(key, null);
			if (string.IsNullOrEmpty(saved)) return;
			int at = ItemIndex(p, saved);
			if (at >= 0) p.SelectedIndex = at;
		};
		_loads.Add(load);
		_deferred.Add(load);
		p.SelectedIndexChanged += delegate
		{
			string text = ItemAt(p, p.SelectedIndex);
			if (text != null) Set<string>(key, text);
		};
		_saves.Add(delegate
		{
			string text = ItemAt(p, p.SelectedIndex);
			if (text != null) Set<string>(key, text);
		});
		return this;
	}

	/// <summary>
	/// 期次类下拉：存的是「目标期标签」（如 2026年344期），不存下标 ——
	/// 列表每次 OnAppearing 都会按最新开奖重建，下标会错位，标签才是稳定的。
	/// 恢复不到（换了彩种/那一期不在了）就保持当前默认（最后一项 = 最新开出的下一期）。
	/// </summary>
	public UiBinder Period(Picker p, string key)
	{
		if (p == null) return this;
		Action load = delegate
		{
			string saved = Get<string>(key, null);
			if (string.IsNullOrEmpty(saved)) return;
			int at = p.Items.IndexOf(saved);
			if (at >= 0) p.SelectedIndex = at;
		};
		_loads.Add(load);
		_deferred.Add(load);   // 期次列表在 OnAppearing 才建好 → 那里再补一次
		p.SelectedIndexChanged += delegate
		{
			string text = ItemAt(p, p.SelectedIndex);
			if (text != null) Set<string>(key, text);
		};
		_saves.Add(delegate
		{
			string text = ItemAt(p, p.SelectedIndex);
			if (text != null) Set<string>(key, text);
		});
		return this;
	}

	/// <summary>单行输入框：按文本记。</summary>
	public UiBinder EntryBox(Entry e, string key)
	{
		if (e == null) return this;
		_loads.Add(delegate
		{
			string v = Get<string>(key, null);
			if (v != null) e.Text = v;
		});
		e.TextChanged += delegate { Set<string>(key, e.Text ?? ""); };
		_saves.Add(delegate { Set<string>(key, e.Text ?? ""); });
		return this;
	}

	/// <summary>多行输入框（窗口9 的脚本、各窗口的公式输入框）：按文本记。</summary>
	public UiBinder EditorBox(Editor e, string key)
	{
		if (e == null) return this;
		_loads.Add(delegate
		{
			string v = Get<string>(key, null);
			if (v != null) e.Text = v;
		});
		e.TextChanged += delegate { Set<string>(key, e.Text ?? ""); };
		_saves.Add(delegate { Set<string>(key, e.Text ?? ""); });
		return this;
	}

	/// <summary>勾选框：按 IsChecked 记。</summary>
	public UiBinder Check(CheckBox c, string key)
	{
		if (c == null) return this;
		_loads.Add(delegate { c.IsChecked = Get<bool>(key, c.IsChecked); });
		c.CheckedChanged += delegate { Set<bool>(key, c.IsChecked); };
		_saves.Add(delegate { Set<bool>(key, c.IsChecked); });
		return this;
	}

	/// <summary>单选项：每个按钮各记一个 bool（不改它们原来的分组/联动行为）。</summary>
	public UiBinder Radio(RadioButton r, string key)
	{
		if (r == null) return this;
		_loads.Add(delegate { r.IsChecked = Get<bool>(key, r.IsChecked); });
		r.CheckedChanged += delegate { Set<bool>(key, r.IsChecked); };
		_saves.Add(delegate { Set<bool>(key, r.IsChecked); });
		return this;
	}

	/// <summary>
	/// 一组 id（「已选参数集合」这类）：
	/// get 取当前集合、set 回填（恢复勾选 + 刷新「已选 N 类 M 个」）。
	/// </summary>
	public UiBinder Ints(string key, Func<List<int>> get, Action<List<int>> set)
	{
		_loads.Add(delegate
		{
			List<int> ids = GetIds(key);
			if (ids == null) return;   // 从没存过：保持默认勾选
			try { set(ids); }
			catch { }
		});
		_saves.Add(delegate
		{
			try
			{
				List<int> ids = get();
				if (ids != null) SetIds(key, ids);
			}
			catch { }
		});
		return this;
	}

	/// <summary>自定义一项：load 回填、save 取值（要按非标准方式记的时候用）。</summary>
	public UiBinder Custom(Action load, Action save)
	{
		if (load != null) _loads.Add(load);
		if (save != null) _saves.Add(save);
		return this;
	}

	// ------------------------------------------------------------------ 回填 / 保存

	/// <summary>把所有绑定回填一次（构造函数末尾、所有 Items 都加完之后调）。</summary>
	public void Load()
	{
		if (_off || _loads.Count == 0) return;
		_loading = true;
		try
		{
			foreach (Action a in _loads)
			{
				try { a(); }
				catch { }
			}
		}
		finally { _loading = false; }
	}

	/// <summary>把「列表晚一步才建好」的项（期次）再回填一次：OnAppearing 建完列表后调。</summary>
	public void LoadDeferred()
	{
		if (_off || _deferred.Count == 0) return;
		_loading = true;
		try
		{
			foreach (Action a in _deferred)
			{
				try { a(); }
				catch { }
			}
		}
		finally { _loading = false; }
	}

	/// <summary>立刻按当前控件值全写一遍并落盘（OnDisappearing 兜底）。</summary>
	public void SaveNow()
	{
		if (_off || _loading) return;
		foreach (Action a in _saves)
		{
			try { a(); }
			catch { }
		}
		UiState.Flush();
	}

	// ------------------------------------------------------------------ 内部

	private T Get<T>(string key, T fallback)
	{
		if (_off) return fallback;
		try
		{
			return _scope == null ? UiState.Get<T>(_window, key, fallback) : UiState.GetScoped<T>(_window, _scope, key, fallback);
		}
		catch { return fallback; }
	}

	private void Set<T>(string key, T value)
	{
		if (_off || _loading) return;
		try
		{
			Func<bool> s = Suppress;
			if (s != null && s()) return;
		}
		catch { }
		try
		{
			if (_scope == null) UiState.Set<T>(_window, key, value);
			else UiState.SetScoped<T>(_window, _scope, key, value);
		}
		catch { }
	}

	private List<int> GetIds(string key)
	{
		if (_off) return null;
		try
		{
			return _scope == null ? UiState.GetIds(_window, key) : UiState.GetIdsScoped(_window, _scope, key);
		}
		catch { return null; }
	}

	private void SetIds(string key, IEnumerable<int> ids)
	{
		if (_off || _loading) return;
		try
		{
			Func<bool> s = Suppress;
			if (s != null && s()) return;
		}
		catch { }
		try
		{
			if (_scope == null) UiState.SetIds(_window, key, ids);
			else UiState.SetIdsScoped(_window, _scope, key, ids);
		}
		catch { }
	}

	private static string ItemAt(Picker p, int index)
	{
		if (p == null || index < 0 || index >= p.Items.Count) return null;
		return p.Items[index] ?? "";
	}

	private static int ItemIndex(Picker p, string text)
	{
		if (p == null || string.IsNullOrEmpty(text)) return -1;
		for (int i = 0; i < p.Items.Count; i++)
		{
			if (string.Equals(p.Items[i], text, StringComparison.Ordinal)) return i;
		}
		return -1;
	}
}
