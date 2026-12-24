using System;
using System.Collections.Generic;

namespace QFApp.Services;

/// <summary>解析 MXY 的公式文本（查询结果、方案里的公式行都能吃）。</summary>
public static class FormulaParser
{
	public sealed class Formula
	{
		public int[] Terms;
		public int Const;
		public bool SizeOrder = true;   // [D…]=大小序, [L…]=落球序
		public string Tag = "";         // 例：肖位类 / 生肖类 / 单特类
		public int Mod;                 // 由 Tag 决定的模数；0 = 未指定（调用方回落）
		/// <summary>每一项的符号：+1 = 加，-1 = 减（原版 GONGSHIT.m_nItem 用负数表示减项）。</summary>
		public int[] Signs;

		/// <summary>按符号求和各参数项（不含常数）。</summary>
		public int SumTerms(int[] attrs)
		{
			int s = 0;
			for (int i = 0; i < Terms.Length; i++)
			{
				int v = attrs[Terms[i]];
				s += (Signs != null && i < Signs.Length && Signs[i] < 0) ? -v : v;
			}
			return s;
		}
	}

	/// <summary>
	/// 支持的行格式：
	///   [D单特类]期数合(009)+总分合(013)+特码合(013)+平六合(006)+01=45
	///   期数合+总分合+特码合+平六合+01
	/// </summary>
	public static List<Formula> Parse(string text, out int badLines)
	{
		List<Formula> list = new List<Formula>();
		badLines = 0;
		if (string.IsNullOrEmpty(text)) return list;

		// 从桌面/网页/微信粘过来的文本常带全角＋、全角减、全角空格、BOM，先统一成半角
		text = text.Replace("\uFEFF", "").Replace('＋', '+').Replace('－', '-')
			.Replace('\u3000', ' ').Replace("\r\n", "\n").Replace('\r', '\n');

		foreach (string raw in text.Split('\n'))
		{
			string line = raw.Trim();
			// 兼容查询输出格式：属性名后面带 (三位数值) 注记，末尾有 =生肖/号码 的结果注记
			if (line.Length > 3 && line.IndexOf('(') >= 0)
			{
				line = System.Text.RegularExpressions.Regex.Replace(line, @"\(\d+\)", "");
			}
			int eqPos = line.LastIndexOf('=');
			if (eqPos > 0 && line.IndexOf('+') >= 0)
			{
				// 末尾 "=猴," 这类结果注记去掉（保留中间的加减号表达式）
				string tail = line.Substring(eqPos + 1).Trim().TrimEnd(',', ';', ' ');
				if (tail.Length > 0 && tail.IndexOf('+') < 0 && tail.IndexOf('-') < 0)
					line = line.Substring(0, eqPos).TrimEnd(',', ';', ' ');
			}
			if (line.Length == 0) continue;
			if (line.StartsWith("#") || line.StartsWith("方案")) continue;
			// 允许行尾的中文句号/逗号（有些网站复制出来会带）
			line = line.TrimEnd('。', '，', ',', ';', '；', ' ');

			int eq = line.LastIndexOf('=');
			if (eq > 0 && eq < line.Length - 1)
			{
				string tail = line.Substring(eq + 1).Trim();
				int probe;
				if (int.TryParse(tail, out probe)) line = line.Substring(0, eq);
			}

			bool sizeOrder = true;
			string tagText = "";
			if (line.StartsWith("["))
			{
				int close = line.IndexOf(']');
				if (close > 0)
				{
					string tag = line.Substring(1, close - 1);
					if (tag.StartsWith("L")) sizeOrder = false;
					tagText = tag.Length > 1 ? tag.Substring(1) : "";
					line = line.Substring(close + 1);
				}
			}

			// 按 + / - 切分，'-' 表示减项（原版对称）
			List<string> rawParts = new List<string>();
			List<int> signs = new List<int>();
			{
				System.Text.StringBuilder cur = new System.Text.StringBuilder();
				int sign = 1;
				bool any = false;
				foreach (char ch in line)
				{
					if (ch == '+')
					{
						if (any) { rawParts.Add(cur.ToString()); signs.Add(sign); }
						cur.Length = 0; sign = 1; any = false;
					}
					else if (ch == '-')
					{
						if (any) { rawParts.Add(cur.ToString()); signs.Add(sign); }
						cur.Length = 0; sign = -1; any = false;
					}
					else
					{
						cur.Append(ch);
						any = true;
					}
				}
				if (any) { rawParts.Add(cur.ToString()); signs.Add(sign); }
			}

			List<int> terms = new List<int>();
			List<int> termSigns = new List<int>();
			int constVal = 0;
			bool ok = true;
			for (int pi = 0; pi < rawParts.Count; pi++)
			{
				string p = rawParts[pi].Trim();
				if (p.Length == 0) continue;
				int paren = p.IndexOf('(');
				if (paren > 0) p = p.Substring(0, paren).Trim();

				int num;
				if (int.TryParse(p, out num))
				{
					constVal += signs[pi] * num;      // 常数项也带符号
					continue;
				}
				int idx;
				if (!MxyEngine.TryIdx(p, out idx))
				{
					ok = false;
					break;
				}
				terms.Add(idx);
				termSigns.Add(signs[pi]);
			}
			if (!ok || terms.Count == 0)
			{
				badLines++;
				continue;
			}
			Formula f = new Formula();
			f.Terms = terms.ToArray();
			f.Signs = termSigns.ToArray();
			f.Const = constVal;
			f.SizeOrder = sizeOrder;
			f.Tag = tagText;
			// 模数只由公式类决定（原版 nGongShiMo = 类的 m_nTotal）。没有类前缀就留 0，
			// 由调用方回落到界面上选择的模数；绝不能按首项属性去猜。
			f.Mod = MxyEngine.ModOfClass(tagText);
			list.Add(f);
		}
		return list;
	}
}
