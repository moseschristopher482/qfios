using System;
using System.Collections.Generic;

namespace QFApp.Services;

/// <summary>
/// 原版逍遥「参数类型」的排列：11 类 / 81 个，顺序 = 源码 BaseData.cpp:59812 的
/// 11 个基本参数类型表（名称 / 个数 / 起始下标），组内条目 = pyindex81 的 81 个参数下标
/// （BaseData.cpp:59793）。
///
/// 以前这里手写了第二份分组表，和 ParamPool 容易走样（尾数少「总分尾」、五行名字用「平一五行」、
/// 合数少「总分合/期数合」、组名用「排位生肖」）。现在直接按下标从 ParamPool / MxyEngine 取，
/// 只保留一个来源：参数下标永远不改，改的只是显示顺序。
/// </summary>
public static class XyParamLayout
{
	public sealed class Group
	{
		public string Title = "";
		public string[] Items = new string[0];
	}

	/// <summary>11 个参数类型名，按真机顺序。</summary>
	public static readonly string[] TypeOrder;

	/// <summary>按逍遥的分组给出每一项参数名（用于界面分组标题 + 条目）。</summary>
	public static readonly Group[] Groups;

	static XyParamLayout()
	{
		TypeOrder = new string[ParamPool.Groups.Count];
		Groups = new Group[ParamPool.Groups.Count];
		for (int i = 0; i < ParamPool.Groups.Count; i++)
		{
			ParamPool.Group g = ParamPool.Groups[i];
			TypeOrder[i] = g.Name;
			Group gr = new Group();
			gr.Title = g.Name;
			string[] items = new string[g.Ids.Count];
			for (int k = 0; k < g.Ids.Count; k++) items[k] = MxyEngine.Names[g.Ids[k]];
			gr.Items = items;
			Groups[i] = gr;
		}
	}

	/// <summary>所有参数名，按逍遥的分组顺序展开成一条线（81 个）。</summary>
	public static string[] Flat()
	{
		List<string> list = new List<string>();
		foreach (Group g in Groups)
		{
			foreach (string s in g.Items) list.Add(s);
		}
		return list.ToArray();
	}
}
