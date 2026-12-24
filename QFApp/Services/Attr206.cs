using System;
using System.Collections.Generic;

namespace QFApp.Services;

/// <summary>
/// 逍遥的属性编号体系（源码 BaseData.cpp:59488 的 newshuxingdickBase）。
/// 25 个类别、合计 206 个属性值，下标 0..205。
/// .fan 里的 1024 字节勾选掩码就是用这套下标，所以必须按它来解释。
/// 本类只负责「编号 + 名字 + 类别定位」，取值逻辑由 MxyEngine 按类计算。
/// </summary>
public static class Attr206
{
	public sealed class Cls
	{
		public string Name = "";
		public int Mod;          // 本类有几个值
		public int Start;        // 起始下标
		public int Flag;         // 0=固定 1=干支变化 2=甲子变化
	}

	/// <summary>25 个类别，顺序与源码一致。</summary>
	public static readonly Cls[] Classes = new Cls[]
	{
		new Cls { Name = "单特类", Mod = 49, Start =   0, Flag = 0 },
		new Cls { Name = "合尾类", Mod = 10, Start =  49, Flag = 0 },
		new Cls { Name = "生肖类", Mod = 12, Start =  59, Flag = 0 },
		new Cls { Name = "肖位类", Mod = 12, Start =  71, Flag = 1 },
		new Cls { Name = "尾数类", Mod = 10, Start =  83, Flag = 0 },
		new Cls { Name = "码段类", Mod =  7, Start =  93, Flag = 0 },
		new Cls { Name = "模七类", Mod =  7, Start = 100, Flag = 0 },
		new Cls { Name = "半波类", Mod =  6, Start = 107, Flag = 0 },
		new Cls { Name = "头数类", Mod =  5, Start = 113, Flag = 0 },
		new Cls { Name = "五行类", Mod =  5, Start = 118, Flag = 2 },
		new Cls { Name = "波色类", Mod =  3, Start = 123, Flag = 0 },
		new Cls { Name = "单双类", Mod =  2, Start = 126, Flag = 0 },
		new Cls { Name = "大小类", Mod =  2, Start = 128, Flag = 0 },
		new Cls { Name = "半单双", Mod =  4, Start = 130, Flag = 0 },
		new Cls { Name = "合大小", Mod =  2, Start = 134, Flag = 0 },
		new Cls { Name = "合单双", Mod =  2, Start = 136, Flag = 0 },
		new Cls { Name = "尾大小", Mod =  2, Start = 138, Flag = 0 },
		new Cls { Name = "模六类", Mod =  6, Start = 140, Flag = 0 },
		new Cls { Name = "模四类", Mod =  4, Start = 146, Flag = 0 },
		new Cls { Name = "模三类", Mod =  3, Start = 150, Flag = 0 },
		new Cls { Name = "合数类", Mod = 13, Start = 153, Flag = 0 },
		new Cls { Name = "半头类", Mod = 10, Start = 166, Flag = 0 },
		new Cls { Name = "家野类", Mod =  2, Start = 176, Flag = 1 },
		new Cls { Name = "半合类", Mod =  4, Start = 178, Flag = 0 },
		new Cls { Name = "二四余", Mod = 24, Start = 182, Flag = 0 },
	};

	public const int Total = 206;

	private static string[] _names;

	/// <summary>206 个属性名，顺序即掩码下标。</summary>
	public static string[] Names
	{
		get
		{
			if (_names == null)
			{
				string[] n = new string[Total];
				foreach (Cls c in Classes)
				{
					for (int i = 0; i < c.Mod; i++)
					{
						int idx = c.Start + i;
						if (idx >= 0 && idx < Total) n[idx] = c.Name + (i + 1);
					}
				}
				_names = n;
			}
			return _names;
		}
	}

	/// <summary>下标属于哪个类别；越界返回 null。</summary>
	public static Cls ClassOf(int index)
	{
		foreach (Cls c in Classes)
		{
			if (index >= c.Start && index < c.Start + c.Mod) return c;
		}
		return null;
	}

	/// <summary>下标在本类中的序号（0 起）。</summary>
	public static int OffsetIn(int index)
	{
		Cls c = ClassOf(index);
		return c == null ? -1 : index - c.Start;
	}

	/// <summary>类别名（用于诊断）。</summary>
	public static string ClassNameOf(int index)
	{
		Cls c = ClassOf(index);
		return c == null ? "越界" : c.Name;
	}

	/// <summary>按一行开奖数据算出 206 个属性值（干支类暂留 0，待接入 600 表）。</summary>
	public static int[] Values(int[] balls, bool sizeOrder, int period, int year, int month, int day, int prevPeriod)
	{
		int[] v = new int[Total];
		int[] flat = new int[6];
		Array.Copy(balls, 0, flat, 0, 6);
		if (sizeOrder)
		{
			int[] s6 = new int[6];
			Array.Copy(balls, 0, s6, 0, 6);
			Array.Sort(s6);
			flat = s6;
		}
		int special = balls.Length > 6 ? balls[6] : 0;

		for (int i = 0; i < 6; i++) SetAt(v, "单特类", i, flat[i]);
		SetAt(v, "单特类", 6, special);

		for (int k = 0; k < 6; k++) FillByNumber(v, flat[k], k, year);
		FillByNumber(v, special, 6, year);

		// 合尾/合数 第 7 位（总分）
		int total = 0;
		for (int i = 0; i < 6; i++) total += flat[i];
		SetAt(v, "合尾类", 7, SumTail(total));
		SetAt(v, "合数类", 7, SumTail(total));

		// 期号相关：单特类第 8 位（源码 usValue = m_nTimes）
		SetAt(v, "单特类", 8, prevPeriod > 0 ? prevPeriod % 49 : period % 49);

		return v;
	}

	private static void FillByNumber(int[] v, int n, int slot, int year)
	{
		SetAt(v, "合尾类", slot, SumTail(n));
		SetAt(v, "生肖类", slot, ((n - 1) % 12) + 1);
		SetAt(v, "尾数类", slot, n % 10 == 0 ? 10 : n % 10);
		SetAt(v, "码段类", slot, (n - 1) / 7 + 1);
		SetAt(v, "模七类", slot, (n - 1) % 7 + 1);
		SetAt(v, "头数类", slot, n / 10 + 1);
		SetAt(v, "波色类", slot, Wave3(n));
		SetAt(v, "单双类", slot, n % 2 == 0 ? 2 : 1);
		SetAt(v, "大小类", slot, n >= 25 ? 2 : 1);
		SetAt(v, "合数类", slot, SumTail(n));
	}

	private static void SetAt(int[] v, string cls, int slot, int value)
	{
		for (int ci = 0; ci < Classes.Length; ci++)
		{
			Cls c = Classes[ci];
			if (c.Name != cls) continue;
			if (slot < 0) slot = 0;
			if (slot >= c.Mod) return;
			int idx = c.Start + slot;
			if (idx >= 0 && idx < Total) v[idx] = value;
			return;
		}
	}

	/// <summary>合尾：各位数字相加到一位，0 记 10。</summary>
	public static int SumTail(int n)
	{
		int s = 0;
		int t = Math.Abs(n);
		while (t > 0) { s += t % 10; t /= 10; }
		while (s >= 10)
		{
			int u = 0;
			while (s > 0) { u += s % 10; s /= 10; }
			s = u;
		}
		return s == 0 ? 10 : s;
	}

	/// <summary>波色：源码用 3=红、1=蓝、2=绿（我们 MxyEngine.Wave 是 0=红/1=蓝/2=绿）。</summary>
	public static int Wave3(int n)
	{
		int w = MxyEngine.Wave(n);
		return w == 0 ? 3 : w;
	}
}
