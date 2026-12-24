using System;
using System.Collections.Generic;
using QFApp.Services;

namespace FanEditor;

/// <summary>批量面板里「可以统一改的一项」。</summary>
internal sealed class FieldEdit
{
	public string Key = "";          // help1 / help2 / set2 / set3 / set6 / set12 / set41 / set53 / set33 ...
	public string Label = "";
	public int Kind;                 // 0 = 数字框，1 = 下拉
	public int Min, Max = 999;
	public string[] Options;         // Kind==1 时的选项（下标 = 值）
	public bool Checked;
	public string Unit = "";
}

/// <summary>动作/名称/各动作对应的可改字段表。</summary>
internal static class ActionCatalog
{
	/// <summary>窗口（m_bWindow）0..9。</summary>
	public static readonly string[] WindowNames =
	{
		"目录循环类", "公式查询类", "公式验证类", "批量计算类", "号码统计类",
		"结果综合类", "分组功能类", "基本操作类", "随机公式类", "方案后期处理类",
	};

	/// <summary>25 个内置属性类（XyClassTables.Names）。</summary>
	public static readonly string[] ClassNames =
	{
		"单特类", "合尾类", "生肖类", "肖位类", "尾数类", "码段类", "模七类", "半波类", "头数类",
		"五行类", "波色类", "单双类", "大小类", "半单双", "合大小", "合单双", "尾大小", "模六类",
		"模四类", "模三类", "合数类", "半头类", "家野类", "半合类", "二四余",
	};

	public static string ClassName(int c)
	{
		if (c >= 0 && c < ClassNames.Length) return ClassNames[c];
		return "自定" + c;
	}

	public static string WindowName(int w)
	{
		if (w >= 0 && w < WindowNames.Length) return WindowNames[w];
		return "窗口" + w;
	}

	/// <summary>把 FanNames 里的 ".查询 "、".设置公式项数 %d项 " 清理成可读名称。</summary>
	public static string CleanName(string raw)
	{
		if (string.IsNullOrEmpty(raw)) return "";
		string s = raw.Trim().TrimStart('.');
		s = s.Replace("%d", "").Replace("%s", "");
		s = s.Replace("  ", " ").Replace("  ", " ").Trim();
		// 去掉占位符留下的孤立单位字（「分析期数增减 %d期」→「分析期数增减」）
		string[] units = { "期", "项", "位", "次", "行", "个", "码", "项 " };
		for (int i = 0; i < units.Length; i++)
		{
			if (s.EndsWith(" " + units[i], StringComparison.Ordinal))
			{
				s = s.Substring(0, s.Length - units[i].Length - 1).TrimEnd();
				break;
			}
		}
		return s;
	}

	public static string ActionName(int win, int act)
	{
		string s;
		if (win == 7 && FanNames.BasicOps.TryGetValue(act, out s)) return CleanName(s);
		if (FanNames.Actions.TryGetValue(win * 1000 + act, out s)) return CleanName(s);
		return "#" + act.ToString("X2");
	}

	/// <summary>某个窗口下的全部已知动作（按动作码排序）。</summary>
	public static List<KeyValuePair<int, string>> ActionsOf(int win)
	{
		List<KeyValuePair<int, string>> list = new List<KeyValuePair<int, string>>();
		if (win == 7)
		{
			foreach (KeyValuePair<int, string> kv in FanNames.BasicOps)
			{
				list.Add(new KeyValuePair<int, string>(kv.Key, CleanName(kv.Value)));
			}
		}
		else
		{
			foreach (KeyValuePair<int, string> kv in FanNames.Actions)
			{
				if (kv.Key / 1000 != win) continue;
				list.Add(new KeyValuePair<int, string>(kv.Key % 1000, CleanName(kv.Value)));
			}
		}
		if (list.Count == 0) list.Add(new KeyValuePair<int, string>(0, "(无已知动作)"));
		list.Sort(delegate (KeyValuePair<int, string> a, KeyValuePair<int, string> b) { return a.Key.CompareTo(b.Key); });
		return list;
	}

	/// <summary>结果提取（m_bResultMake 0..14）。</summary>
	public static readonly string[] ResultMakeNames =
	{
		"不提取", "取结果综合", "取百分比综合", "取最低位", "取最高位", "取两头",
		"取非最低位", "取非最高位", "取非两头", "取定位", "取绝对定位",
		"取最低位(只一项)", "取最高位(只一项)", "取次数", "直送数据中心",
	};

	public static string ResultMakeName(int m)
	{
		if (m >= 0 && m < ResultMakeNames.Length) return ResultMakeNames[m];
		return "其它(" + m + ")";
	}

	/// <summary>上交方式（m_nResultSaveTo：0 交父步骤，1..11 暂存器）。</summary>
	public static readonly string[] SaveToNames =
	{
		"上交父步骤", "暂存器1", "暂存器2", "暂存器3", "暂存器4", "暂存器5", "暂存器6",
		"暂存器7", "暂存器8", "暂存器9", "暂存器10", "暂存器11",
	};

	public static string SaveToName(int v)
	{
		if (v >= 0 && v < SaveToNames.Length) return SaveToNames[v];
		return "其它(" + v + ")";
	}

	/// <summary>设置块（XIAZHU，55 个 int）里常用项的中文名（对照 HandleFangangTiaojianIn1 的 case）。</summary>
	public static string SetFieldName(int f)
	{
		switch (f)
		{
			case 0: return "球序（0落球序/1大小序）";
			case 2: return "公式级别";
			case 3: return "公式属性（类）";
			case 4: return "排除相同";
			case 5: return "排除相同期数";
			case 6: return "公式项数（存 N-1）";
			case 7: return "取数字项";
			case 8: return "显示选择";
			case 9: return "结果带%号";
			case 11: return "分析历史记录";
			case 12: return "分析期数";
			case 13: return "公式输出选择";
			case 14: return "保存专用格式";
			case 16: return "保存公式";
			case 17: return "显码数";
			case 18: return "无连中";
			case 19: return "强制使用参数";
			case 20: return "需要条数";
			case 21: return "首级对错模式";
			case 33: return "定位右界";
			case 41: return "对错期数(第1级)";
			case 42: return "对错期数(第2级)";
			case 53: return "定位左界";
			default: return "[" + f + "]";
		}
	}

	/// <summary>批量面板里该动作默认显示哪几项（值 = FieldEdit，Checked 默认勾上）。</summary>
	public static List<FieldEdit> BatchSpecs(int win, int act, bool hasSetBlock)
	{
		List<FieldEdit> list = new List<FieldEdit>();
		FieldEdit e;
		switch (win * 1000 + act)
		{
			case 1023: // 设置公式属性
				e = ClassSel("help1", "属性类（Help1）"); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = ClassSel("set3", "设置块[3] 公式属性"); e.Checked = true; list.Add(e); }
				break;
			case 1029:
			case 1044: // 设置公式项数
				e = Num("help1", "公式项数（Help1，1..36）", 1, 36); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Num("set6", "设置块[6] 项数（1..36，写回存 N-1）", 1, 36); e.Checked = true; list.Add(e); }
				break;
			case 1045: // 加减公式项数
				e = Num("help1", "加减项数（Help1，可负）", -35, 35); e.Checked = true; list.Add(e);
				break;
			case 1020: // 设置球序
				e = Combo("help1", "球序（Help1）", new string[] { "落球序", "大小序" }); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Combo("set0", "设置块[0] 球序", new string[] { "落球序", "大小序" }); e.Checked = true; list.Add(e); }
				break;
			case 1021: // 设置公式级别类型
				e = Num("help1", "公式级别（Help1，0..22）", 0, 22); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Num("set2", "设置块[2] 公式级别", 0, 22); e.Checked = true; list.Add(e); }
				break;
			case 1039: // 设置第N级对错期数
				e = Num("help1", "级别 N（1..12）", 1, 12); list.Add(e);
				e = Num("help2", "期数（Help2，0..1000）", 0, 1000); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Num("set41", "设置块[41] 第1级对错期数", 0, 1000); list.Add(e); }
				break;
			case 1040: // 加减第N级对错期数
				e = Num("help1", "级别 N（1..12）", 1, 12); list.Add(e);
				e = Num("help2", "加减期数（可负）", -100, 100); e.Checked = true; list.Add(e);
				break;
			case 1037: // 设定历史分析期数
				e = Num("help1", "分析期数（Help1，2..1000）", 2, 1000); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Num("set12", "设置块[12] 分析期数", 2, 1000); e.Checked = true; list.Add(e); }
				break;
			case 1041: // 定位左界
				e = Num("help1", "左界（Help1，0..24）", 0, 24); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Num("set53", "设置块[53] 定位左界", 0, 24); e.Checked = true; list.Add(e); }
				break;
			case 1042: // 定位右界
				e = Num("help1", "右界（Help1，0..24）", 0, 24); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Num("set33", "设置块[33] 定位右界", 0, 24); e.Checked = true; list.Add(e); }
				break;
			case 1028: // 设置排除相同期数
				e = Num("help1", "排除相同期数（1..100）", 1, 100); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Num("set5", "设置块[5] 排除相同期数", 1, 100); e.Checked = true; list.Add(e); }
				break;
			case 1025: e = Combo("help1", "显码数（Help1）", new string[] { "关", "开" }); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Combo("set17", "设置块[17] 显码数", new string[] { "关", "开" }); e.Checked = true; list.Add(e); }
				break;
			case 1026: e = Combo("help1", "强制使用参数（Help1）", new string[] { "关", "开" }); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Combo("set19", "设置块[19] 强制使用参数", new string[] { "关", "开" }); e.Checked = true; list.Add(e); }
				break;
			case 1027: e = Combo("help1", "排除相同（Help1）", new string[] { "关", "开" }); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Combo("set4", "设置块[4] 排除相同", new string[] { "关", "开" }); e.Checked = true; list.Add(e); }
				break;
			case 1030: e = Combo("help1", "取数字项（Help1）", new string[] { "关", "开" }); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Combo("set7", "设置块[7] 取数字项", new string[] { "关", "开" }); e.Checked = true; list.Add(e); }
				break;
			case 1031: e = Num("help1", "公式显示选择（0..5）", 0, 5); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Num("set8", "设置块[8] 显示选择", 0, 5); e.Checked = true; list.Add(e); }
				break;
			case 1032: e = Combo("help1", "结果带%号（Help1）", new string[] { "关", "开" }); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Combo("set9", "设置块[9] 结果带%号", new string[] { "关", "开" }); e.Checked = true; list.Add(e); }
				break;
			case 1033: e = Num("help1", "公式输出选择（0..3）", 0, 3); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Num("set13", "设置块[13] 公式输出选择", 0, 3); e.Checked = true; list.Add(e); }
				break;
			case 1034: e = Combo("help1", "保存公式（Help1）", new string[] { "关", "开" }); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Combo("set16", "设置块[16] 保存公式", new string[] { "关", "开" }); e.Checked = true; list.Add(e); }
				break;
			case 1035: e = Combo("help1", "保存专用格式（Help1）", new string[] { "关", "开" }); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Combo("set14", "设置块[14] 保存专用格式", new string[] { "关", "开" }); e.Checked = true; list.Add(e); }
				break;
			case 1036: e = Combo("help1", "分析历史记录（Help1）", new string[] { "关", "开" }); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Combo("set11", "设置块[11] 分析历史记录", new string[] { "关", "开" }); e.Checked = true; list.Add(e); }
				break;
			case 1038: e = Combo("help1", "首级对错模式（Help1）", new string[] { "连对", "连错" }); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Combo("set21", "设置块[21] 首级对错模式", new string[] { "连对", "连错" }); e.Checked = true; list.Add(e); }
				break;
			case 6002: e = Num("help1", "分析期数（Help1，2..1000）", 2, 1000); e.Checked = true; list.Add(e);
				if (hasSetBlock) { e = Num("set12", "设置块[12] 分析期数", 2, 1000); e.Checked = true; list.Add(e); }
				break;
			case 6003: e = Num("help1", "增减期数（可负）", -1000, 1000); e.Checked = true; list.Add(e);
				break;
			case 1001:
			case 6001:
			case 5001:
			case 8001:
			case 4001:
			case 2001:
			case 3001:
				// 各窗口的「窗口设置」：属性类/项数/分析期数/对错期数/左右界 **全在设置块里**，不是步骤字段
				if (hasSetBlock)
				{
					e = Num("set2", "设置块[2] 公式级别", 0, 22); list.Add(e);
					e = ClassSel("set3", "设置块[3] 属性类（公式属性）"); e.Checked = true; list.Add(e);
					e = Num("set6", "设置块[6] 公式项数（1..36，块里存 N-1）", 1, 36); list.Add(e);
					e = Num("set12", "设置块[12] 分析期数", 2, 1000); list.Add(e);
					e = Num("set41", "设置块[41] 对错期数(第1级)", 0, 1000); list.Add(e);
					e = Num("set53", "设置块[53] 定位左界", 0, 24); list.Add(e);
					e = Num("set33", "设置块[33] 定位右界", 0, 24); list.Add(e);
				}
				break;
			default:
				e = Num("help1", "数字参数1（Help1）", -999999999, 999999999); e.Checked = true; list.Add(e);
				e = Num("help2", "数字参数2（Help2）", -999999999, 999999999); list.Add(e);
				break;
		}
		if (list.Count == 0)
		{
			e = Num("help1", "数字参数1（Help1）", -999999999, 999999999); e.Checked = true; list.Add(e);
		}
		return list;
	}

	private static FieldEdit Num(string key, string label, int min, int max)
	{
		return new FieldEdit { Key = key, Label = label, Kind = 0, Min = min, Max = max };
	}

	/// <summary>属性类下拉：25 个内置类的中文名（Kind=2，批量面板按类名显示）。</summary>
	private static FieldEdit ClassSel(string key, string label)
	{
		return new FieldEdit { Key = key, Label = label, Kind = 2, Min = 0, Max = ClassNames.Length - 1 };
	}

	private static FieldEdit Combo(string key, string label, string[] options)
	{
		return new FieldEdit { Key = key, Label = label, Kind = 1, Min = 0, Max = options.Length - 1, Options = options };
	}

	/// <summary>批量面板右侧的「当前值摘要」。</summary>
	public static string StepValueSummary(EdFanStep s, EdSetValue blk)
	{
		int k = s.Window * 1000 + s.WorkType;
		switch (k)
		{
			case 1023: return "属性类=" + ClassName(s.WorkHelp1) + (blk != null ? "，设置块[3]=" + ClassName(blk.Fields[3]) : "");
			case 1029:
			case 1044: return "项数=" + s.WorkHelp1 + (blk != null ? "，设置块[6]=" + (blk.Fields[6] + 1) : "");
			case 1020: return "球序=" + (s.WorkHelp1 == 1 ? "大小序" : "落球序");
			case 1021: return "级别=" + s.WorkHelp1;
			case 1039: return "第" + s.WorkHelp1 + "级=" + s.WorkHelp2 + "期";
			case 1037: return "分析期数=" + s.WorkHelp1;
			default:
				return "Help1=" + s.WorkHelp1 + "  Help2=" + s.WorkHelp2
					+ (s.PosXySetValue > 0 ? "  设置#" + s.PosXySetValue : "")
					+ (s.PosCanshu > 0 ? "  参数#" + s.PosCanshu : "")
					+ (s.DataSpace > 0 ? "  空间=" + s.DataSpace : "");
		}
	}
}
