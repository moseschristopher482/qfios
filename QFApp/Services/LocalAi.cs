using System;
using System.Collections.Generic;

namespace QFApp.Services;

/// <summary>
/// 本地知识库：不联网也能回答「为什么不对 / 怎么设置 / 怎么对齐逍遥」这类问题。
/// 内容全部来自实际排查结论（尾数类定位、名次算法、窗口继承、保存校验等）。
/// 命中就本地答，命中不了再交给联网模型。
/// </summary>
public static class LocalAi
{
	private sealed class Entry
	{
		public string[] Keys;
		public string Answer;
		public int Weight;
	}

	private static readonly List<Entry> Db = new List<Entry>
	{
		new Entry
		{
			Keys = new[] { "单特", "尾数类变", "类别不对", "类变了", "显示成单特" },
			Weight = 3,
			Answer =
				"【为什么尾数类会变成单特类】\n" +
				"「数据中心组合处理」做排名时会把结果数组改写成 0/1，旧版本把 F[1]=方向、F[10]=位置、F[54]=类型 一起抹掉了，\n" +
				"类型变成 0 → 后面按 49 个号码排名 → 显示单特类。\n\n" +
				"修法（已修）：排名前先存下这三个字段，写完再还原。\n" +
				"判断是否修好：执行说明里应出现「数据中心 30 条；本期记录类=4」。"
		},
		new Entry
		{
			Keys = new[] { "次数乱序", "0次9次1次", "顺序不对", "排序" },
			Weight = 3,
			Answer =
				"【〖N次〗顺序不对】\n" +
				"桌面版是 0 次 → 1 次 → 2 次… 升序；旧版按号码出现顺序收集，所以出现 0/9/1。\n" +
				"修法（已修）：收集完次数后 order.Sort()。"
		},
		new Entry
		{
			Keys = new[] { "不提取", "第一步变", "结果提取被改", "参数被改" },
			Weight = 3,
			Answer =
				"【第一步的结果提取被改成「不提取」】\n" +
				"原因：表单回填时会触发下拉框的 Changed，旧逻辑立刻把值写回步骤，把 Params[2] 写成 0。\n" +
				"修法（已修）：回填期间禁止回写，只有「保存修改」和「添子步骤」才写回。\n" +
				"现在单纯查看、切页签都不会改方案。"
		},
		new Entry
		{
			Keys = new[] { "保存", "改坏", "保存后", "备份" },
			Weight = 2,
			Answer =
				"【保存把方案改坏】\n" +
				"保存前会生成 .bak-时间戳 的完整备份，写回后立即重读校验：\n" +
				"步骤数、每步的类（Sub）和动作码（Act）必须与内存一致，不一致自动还原并提示。\n" +
				"如果已经被改坏：找同目录的 .bak-时间戳 恢复。"
		},
		new Entry
		{
			Keys = new[] { "窗口设置", "继承", "设置#0", "属性不对" },
			Weight = 2,
			Answer =
				"【窗口设置是怎么继承的】\n" +
				"① 步骤自带设置（PosXySetValue>0）\n" +
				"② 本窗口「设置」步骤执行时载入的那份\n" +
				"③ 按方案顺序：同窗口、排在本步之前、最近的一次设置\n" +
				"④ 都没有才回落一份有效设置（执行说明会标「←回落」）\n\n" +
				"看到「←回落」说明这步没读到设置，要查方案结构，不是算法问题。"
		},
		new Entry
		{
			Keys = new[] { "和逍遥不一样", "对不上", "结果不一致", "逍遥不同" },
			Weight = 2,
			Answer =
				"【和逍遥结果不一致怎么查】\n" +
				"1. 先确认是同一期：我们的数据到 338 期时，引擎算的是 339 期（下一期），别拿 339 比 338。\n" +
				"2. 看执行说明里每步的「类 + 设置来源」，确认属性是对的（尾数类应为 4）。\n" +
				"3. 对照逍遥的「查询结果」：如果每期十尾次数就不同 → 查询/公式求值问题；\n" +
				"   次数相同但分组的尾不同 → 定位/取值规则问题。\n" +
				"4. 已知两条规则：名次按「次数去重档位」算；开奖值取下一期。"
		},
		new Entry
		{
			Keys = new[] { "定位", "绝对定位", "名次", "近期定位" },
			Weight = 2,
			Answer =
				"【定位 vs 绝对定位】\n" +
				"定位：次数去重升序后的档位，相同次数并列同名次（1,2,2,3）\n" +
				"绝对定位：按 次数×100+号码 全序排，名次唯一、连续（1,2,3,4）\n\n" +
				"「近期定位出最多=N」= 统计前 N 期开奖值所在的名次，取出现最多的名次，本期取该名次的值。"
		},
		new Entry
		{
			Keys = new[] { "参数", "自定参数", "参数表", "81" },
			Weight = 1,
			Answer =
				"【参数定义（81 个基础 + 自定）】\n" +
				"0-5 平码一..六｜6 特码数｜7 总分数｜8 上期数｜9-11 年/月/日\n" +
				"12-20 合尾｜21-29 尾数｜30-36 生肖｜37-43 肖位｜44-50 段码\n" +
				"51-57 头数｜58-64 五行｜65-71 波色｜72-80 合数\n\n" +
				"自定参数：下标 = 81 + 参数序号×7 + 位置（平一..平六、特码）\n" +
				"参数池上限 = 81 + 参数条数×7。"
		},
		new Entry
		{
			Keys = new[] { "电脑版", "电脑", "exe" },
			Weight = 1,
			Answer =
				"【电脑版】\n" +
				"桌面\\数据大师电脑版\\数据大师.exe\n" +
				"· 把 .fan 拖进窗口任意位置 → 直接算\n" +
				"· 复制结果、清除\n" +
				"· 记住上次方案，重启自动载入\n" +
				"· 计算在后台线程，状态栏显示秒数和节点数"
		},
		new Entry
		{
			Keys = new[] { "nq", "指令" },
			Weight = 1,
			Answer =
				"【/nq 指令】\n" +
				"在输入框直接写 /nq 命令，本机执行、不联网。\n" +
				"例：/nq 帮助、/nq 开奖 30、/nq 方案 查询30期\n" +
				"AI 回复里出现 ```nq 代码块时，会问你要不要一键执行。"
		}
	};

	/// <summary>命中返回答案，未命中返回 null。</summary>
	public static string TryAnswer(string question)
	{
		if (string.IsNullOrWhiteSpace(question)) return null;
		string q = question.Trim().ToLowerInvariant();

		Entry best = null;
		int bestScore = 0;
		foreach (Entry e in Db)
		{
			int score = 0;
			foreach (string k in e.Keys)
			{
				if (k.Length > 0 && q.Contains(k)) score += e.Weight;
			}
			if (score > bestScore)
			{
				bestScore = score;
				best = e;
			}
		}
		if (best == null || bestScore < 2) return null;
		return "📗 本地知识（未联网）\n\n" + best.Answer +
			"\n\n—— 需要更具体的分析，请填 API Key 后再问。";
	}
}
