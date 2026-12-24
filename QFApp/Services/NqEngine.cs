using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace QFApp.Services;

/// <summary>
/// nq 管道引擎：按 FormulaLab「NiuNiu 管道」的真实语法执行 .nq 脚本。
///
/// 语法（对照《FL管道指令知识库》1.1 / 1.2）：
///   指令名(参数1※参数2※…)      ※ 是全角乘号，无参写 指令名()
///   $变量 = 指令(…)            行首赋值，结果存变量
///   $变量名                    名参数：只剥壳不取值（暂存名、循环变量）
///   ${变量名}                  值参数：替换成变量当前值
///   一行一条，从上到下执行，上一条的输出就是下一条的输入（管道）
///
/// 说明：不整表照搬 340 条指令，只实现 .nq 脚本实际用得到的几条；
/// 未实现的指令会原样报「未实现」，不会静默算错。
/// </summary>
public static class NqEngine
{
	private sealed class RunState
	{
		public string Pipe = "";                                  // 当前管道数据
		public Dictionary<string, string> Stage = new Dictionary<string, string>();   // 暂存器
		public Dictionary<string, string> Var = new Dictionary<string, string>();     // $变量
	}

	/// <summary>文本看起来像 nq 脚本（给 AI 回复里挑 ```nq 代码块用）。</summary>
	public static bool Looks(string text)
	{
		if (string.IsNullOrWhiteSpace(text)) return false;
		foreach (string ln in text.Replace("\r", "").Split('\n'))
		{
			string t = ln.Trim();
			if (t.Length == 0 || t.StartsWith("#") || t.StartsWith("//")) continue;
			if (t.IndexOf('(') > 0 && t.EndsWith(")")) return true;
		}
		return false;
	}

	public static async Task<string> RunAsync(string text)
	{
		if (string.IsNullOrWhiteSpace(text)) return "（nq 内容为空）";
		RunState st = new RunState();
		StringBuilder log = new StringBuilder();
		int no = 0;

		foreach (string rawLine in text.Replace("\r", "").Split('\n'))
		{
			string line = rawLine.Trim();
			if (line.Length == 0 || line.StartsWith("#") || line.StartsWith("//")) continue;
			no++;

			// 行首赋值：$x = 指令(…)
			string varName = "";
			string expr = line;
			if (line.StartsWith("$"))
			{
				int eq = line.IndexOf('=');
				if (eq > 1)
				{
					varName = line.Substring(1, eq - 1).Trim();
					expr = line.Substring(eq + 1).Trim();
				}
			}

			try
			{
				string result;
				if (expr.IndexOf('(') > 0 && expr.EndsWith(")"))
				{
					int lp = expr.IndexOf('(');
					string name = expr.Substring(0, lp).Trim();
					string argText = expr.Substring(lp + 1, expr.Length - lp - 2);
					List<string> args = SplitArgs(argText, st);
					result = await ExecAsync(name, args, st);
					log.Append("[").Append(no).Append("] ").Append(name).Append(" → ")
					   .Append(Short(result)).Append('\n');
				}
				else
				{
					// $x = 数字 / 文本
					result = Subst(expr, st);
					log.Append("[").Append(no).Append("] 赋值 → ").Append(Short(result)).Append('\n');
				}
				if (varName.Length > 0) st.Var[varName] = result;
			}
			catch (Exception ex)
			{
				log.Append("[").Append(no).Append("] 执行失败：").Append(ex.Message).Append('\n');
			}
		}
		return log.ToString().TrimEnd() + (st.Pipe.Length > 0 ? "\n\n—— 管道最终结果 ——\n" + Short(st.Pipe) : "");
	}

	/// <summary>按 ※ 切参数，并处理 ${变量} 取值（$变量 保名不取值）。</summary>
	private static List<string> SplitArgs(string argText, RunState st)
	{
		List<string> list = new List<string>();
		if (string.IsNullOrWhiteSpace(argText)) return list;
		foreach (string p in argText.Split('※'))
		{
			string s = p.Trim();
			if (s.StartsWith("${") && s.EndsWith("}") && s.Length > 3) s = Subst(s, st);
			list.Add(s);
		}
		return list;
	}

	/// <summary>把 ${x} 换成变量值；$x（名参数）原样保留。</summary>
	private static string Subst(string s, RunState st)
	{
		if (string.IsNullOrEmpty(s) || s.IndexOf("${", StringComparison.Ordinal) < 0) return s;
		StringBuilder sb = new StringBuilder();
		int i = 0;
		while (i < s.Length)
		{
			int a = s.IndexOf("${", i, StringComparison.Ordinal);
			if (a < 0) { sb.Append(s.Substring(i)); break; }
			sb.Append(s.Substring(i, a - i));
			int b = s.IndexOf('}', a + 2);
			if (b < 0) { sb.Append(s.Substring(a)); break; }
			string key = s.Substring(a + 2, b - a - 2).Trim();
			string v;
			sb.Append(st.Var.TryGetValue(key, out v) ? v : s.Substring(a, b - a + 1));
			i = b + 1;
		}
		return sb.ToString();
	}

	private static async Task<string> ExecAsync(string name, List<string> a, RunState st)
	{
		string A(int i, string def) { return i < a.Count && a[i].Length > 0 ? a[i] : def; }
		string pipeIn = st.Pipe;

		switch (name)
		{
			case "清空所有暂存数据":
				st.Stage.Clear();
				st.Var.Clear();
				st.Pipe = "";
				return "已清空暂存与变量";

			case "数据暂存":
			{
				string key = A(0, "默认");
				string mode = A(1, "追加");
				string old;
				bool has = st.Stage.TryGetValue(key, out old);
				if (has && mode.Contains("追加") && old.Length > 0 && pipeIn.Length > 0)
					st.Stage[key] = old + "\r\n" + pipeIn;
				else
					st.Stage[key] = pipeIn;
				st.Pipe = "";
				return "已暂存到「" + key + "」（" + CountLines(st.Stage[key]) + " 行）";
			}

			case "取出暂存数据":
			{
				string key = A(0, "默认");
				string v;
				if (!st.Stage.TryGetValue(key, out v)) return "暂存「" + key + "」不存在";
				st.Pipe = v;
				return "已取出「" + key + "」（" + CountLines(v) + " 行）";
			}

			case "载入开奖数据":
			{
				List<XyVerify.Row> rows = await RowsAsync();
				if (rows.Count == 0) return "开奖库为空，先联网更新数据";
				StringBuilder sb = new StringBuilder();
				int from = Math.Max(0, rows.Count - 200);
				for (int i = from; i < rows.Count; i++)
				{
					XyVerify.Row r = rows[i];
					sb.Append(r.Year).Append('-').Append(r.Period.ToString("000"));
					for (int k = 0; k < 7 && k < r.Balls.Length; k++)
						sb.Append(',').Append(r.Balls[k].ToString("00"));
					sb.Append('\n');
				}
				st.Pipe = sb.ToString().TrimEnd();
				return "已载入 " + CountLines(st.Pipe) + " 行（共 " + rows.Count + " 期，取最近 200 期）";
			}

			case "数据统计_提取前N行后N行":
			{
				string[] lines = Lines(pipeIn);
				int front = Num(A(0, "0")), back = Num(A(1, "0"));
				List<string> keep = new List<string>();
				if (front > 0) for (int i = 0; i < Math.Min(front, lines.Length); i++) keep.Add(lines[i]);
				if (back > 0) for (int i = Math.Max(0, lines.Length - back); i < lines.Length; i++) keep.Add(lines[i]);
				st.Pipe = string.Join("\n", keep);
				return "留前 " + front + " 后 " + back + "，剩 " + keep.Count + " 行";
			}

			case "数据统计_号码统计":
			{
				// (参数1※参数2※参数3※参数4) —— 按号码出现次数从多到少列出
				string[] lines = Lines(pipeIn);
				Dictionary<int, int> cnt = new Dictionary<int, int>();
				foreach (string ln in lines)
				{
					foreach (string part in ln.Split(new[] { ',', '，', ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries))
					{
						string p = part.Trim().TrimStart('T', 't');
						int v;
						if (int.TryParse(p, out v) && v >= 1 && v <= 49)
						{
							int c; cnt.TryGetValue(v, out c);
							cnt[v] = c + 1;
						}
					}
				}
				List<KeyValuePair<int, int>> list = new List<KeyValuePair<int, int>>(cnt);
				list.Sort(delegate (KeyValuePair<int, int> x, KeyValuePair<int, int> y)
				{
					int d = y.Value.CompareTo(x.Value);
					return d != 0 ? d : x.Key.CompareTo(y.Key);
				});
				StringBuilder sb = new StringBuilder();
				foreach (KeyValuePair<int, int> kv in list)
					sb.Append(kv.Key.ToString("00")).Append('(').Append(kv.Value).Append(") ");
				st.Pipe = sb.ToString().TrimEnd();
				return "统计 " + cnt.Count + " 个号码";
			}

			case "预测下一期":
			{
				string model = A(0, "全部");
				int codes = Num(A(2, "20"));
				if (codes < 1) codes = 1;
				if (codes > 49) codes = 49;
				List<XyVerify.Row> rows = await RowsAsync();
				if (rows.Count < 10) return "开奖数据不足，先更新数据";
				Dictionary<int, double> score = new Dictionary<int, double>();
				for (int i = rows.Count - 30; i < rows.Count; i++)
				{
					if (i < 0) continue;
					double w = 1.0 + (i - (rows.Count - 30)) * 0.05;
					for (int k = 0; k < 7 && k < rows[i].Balls.Length; k++)
					{
						int v = rows[i].Balls[k];
						double s; score.TryGetValue(v, out s);
						score[v] = s + w;
					}
				}
				List<KeyValuePair<int, double>> list = new List<KeyValuePair<int, double>>(score);
				list.Sort(delegate (KeyValuePair<int, double> x, KeyValuePair<int, double> y) { return y.Value.CompareTo(x.Value); });
				StringBuilder sb = new StringBuilder();
				for (int i = 0; i < Math.Min(codes, list.Count); i++)
					sb.Append(list[i].Key.ToString("00")).Append(' ');
				st.Pipe = sb.ToString().TrimEnd();
				return "模型=" + model + " 出 " + Math.Min(codes, list.Count) + " 码";
			}

			case "开奖":
			{
				int n = Num(A(0, "10"));
				List<XyVerify.Row> rows = await RowsAsync();
				if (rows.Count == 0) return "开奖库为空";
				StringBuilder sb = new StringBuilder();
				for (int i = Math.Max(0, rows.Count - n); i < rows.Count; i++)
				{
					XyVerify.Row r = rows[i];
					sb.Append(r.Year).Append(" 第").Append(r.Period.ToString("000")).Append(" 期：");
					for (int k = 0; k < 7 && k < r.Balls.Length; k++) sb.Append(r.Balls[k].ToString("00")).Append(' ');
					sb.Append('\n');
				}
				st.Pipe = sb.ToString().TrimEnd();
				return "最近 " + n + " 期";
			}
			// ---- 方案互通：列方案 / 读方案结果 ----
			case "方案列表":
			case "列出方案":
			{
				int n = Num(A(0, "30"));
				if (n < 1) n = 30;
				List<string> all = AllPlans();
				if (all.Count == 0) return "方案目录里没有 .fan。";
				StringBuilder sb = new StringBuilder();
				sb.Append("方案 ").Append(all.Count).Append(" 个（显示前 ").Append(Math.Min(n, all.Count)).Append("）：\n");
				for (int i = 0; i < all.Count && i < n; i++)
					sb.Append("  ").Append(Path.GetFileNameWithoutExtension(all[i])).Append('\n');
				return sb.ToString().TrimEnd();
			}
			case "方案结果":
			case "读方案结果":
			{
				string nm = A(0, "");
				if (nm.Length == 0) return "要写方案名，例如：方案结果(查询30期近期定位出最多)";
				string file = Path.Combine(XyDirs.ResultDir, nm + ".txt");
				if (!File.Exists(file))
				{
					string hit = null;
					try
					{
						foreach (string f in Directory.GetFiles(XyDirs.ResultDir, "*.txt", SearchOption.AllDirectories))
						{
							if (Path.GetFileNameWithoutExtension(f).IndexOf(nm, StringComparison.OrdinalIgnoreCase) >= 0) { hit = f; break; }
						}
					}
					catch { }
					if (hit == null) return "结果目录里没找到「" + nm + "」。";
					file = hit;
				}
				string body = File.ReadAllText(file);
				st.Pipe = body;
				return body.Length <= 4000 ? body : body.Substring(0, 4000) + "\n…（已截断，完整在 " + file + "）";
			}

			// ---- 知识库第 1 组「逍遥执行」：nq 直接调逍遥方案引擎（算 .fan）----
			case "逍遥方案计算":
			case "逍遥目录连算":
			{
				string plan = A(0, "");
				if (plan.Length == 0) return "要写方案名，例如：逍遥方案计算(B300001)/5/特别号";
				plan = FindPlan(plan);
				int terms = Num(A(1, "5"));
				if (terms < 1) terms = 1;
				if (terms > 200) terms = 200;
				int dir = DirOf(A(2, "特别号"));
				List<XyVerify.Row> rows = await RowsAsync();
				if (rows.Count == 0) return "开奖库为空，先更新数据";
				XyFuncContext ctx = new XyFuncContext
				{
					Input = plan,
					Rows = rows,
					EndIndex = rows.Count - 1,
					Terms = terms,
					Dir = dir,
					ParamAText = plan
				};
				string outp = await XyFuncRegistry.RunOffThreadAsync("方案计算", ctx, 300000);
				st.Pipe = outp ?? "";
				return "方案 " + plan + " 已计算（" + terms + " 期，方向 " + DirName(dir) + "）";
			}

		}

		return "【未实现】" + name + "（本 App 只做兼容实现，不整表照搬）";
	}

	private static int DirOf(string s)
	{
		if (string.IsNullOrEmpty(s)) return 6;
		if (s.Contains("平特码")) return 8;
		if (s.Contains("纯平码")) return 7;
		string[] cn = { "平码一", "平码二", "平码三", "平码四", "平码五", "平码六" };
		for (int i = 0; i < cn.Length; i++) if (s.Contains(cn[i])) return i;
		return 6;
	}

	private static string DirName(int dir)
	{
		string[] cn = { "平码一", "平码二", "平码三", "平码四", "平码五", "平码六" };
		if (dir >= 0 && dir < cn.Length) return cn[dir];
		if (dir == 7) return "纯平码";
		if (dir == 8) return "平特码";
		return "特别号";
	}

	private static async Task<List<XyVerify.Row>> RowsAsync()
	{
		await DrawStore.LoadAsync(false);
		List<XyVerify.Row> rows = new List<XyVerify.Row>();
		foreach (Draw d in DrawStore.Rows)
		{
			// 年/月/日都从开奖日期取：只填年份的话，带「开奖月/开奖日」项的公式会按 1/1 算
			rows.Add(XyVerify.FromDraw(d));
		}
		return rows;
	}

	private static string[] Lines(string s)
	{
		if (string.IsNullOrEmpty(s)) return new string[0];
		List<string> list = new List<string>();
		foreach (string ln in s.Replace("\r", "").Split('\n'))
			if (ln.Trim().Length > 0) list.Add(ln.Trim());
		return list.ToArray();
	}

	/// <summary>方案名 → 完整路径：支持写全路径、写文件名、写名字的一部分。</summary>
	private static string FindPlan(string name)
	{
		if (string.IsNullOrEmpty(name)) return name;
		if (File.Exists(name)) return name;
		if (name.EndsWith(".fan", StringComparison.OrdinalIgnoreCase) && File.Exists(name)) return name;

		List<string> all = AllPlans();
		// 先精确同名
		foreach (string f in all)
		{
			if (string.Equals(Path.GetFileNameWithoutExtension(f), name, StringComparison.OrdinalIgnoreCase)) return f;
		}
		// 再包含匹配
		foreach (string f in all)
		{
			if (Path.GetFileNameWithoutExtension(f).IndexOf(name, StringComparison.OrdinalIgnoreCase) >= 0) return f;
		}
		return name;   // 找不到就原样交给引擎，让引擎报错
	}

	private static List<string> AllPlans()
	{
		List<string> list = new List<string>();
		try
		{
			XyDirs.Ensure();
			foreach (string f in Directory.GetFiles(XyDirs.PlanDir, "*.fan", SearchOption.AllDirectories)) list.Add(f);
		}
		catch { }
		list.Sort(StringComparer.OrdinalIgnoreCase);
		return list;
	}

	private static int CountLines(string s)
	{
		return string.IsNullOrEmpty(s) ? 0 : Lines(s).Length;
	}

	private static int Num(string s)
	{
		if (string.IsNullOrEmpty(s)) return 0;
		string d = "";
		foreach (char c in s) { if (char.IsDigit(c) || c == '-') d += c; else if (d.Length > 0) break; }
		int v;
		return int.TryParse(d, out v) ? v : 0;
	}

	private static string Short(string s)
	{
		if (string.IsNullOrEmpty(s)) return "（空）";
		string one = s.Replace("\r", "").Replace("\n", " ⏎ ");
		return one.Length <= 120 ? one : one.Substring(0, 120) + "…";
	}
}
