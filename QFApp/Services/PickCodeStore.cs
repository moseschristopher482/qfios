using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 挑码记录的存档：全部记录存在同一个 txt 里（XY\挑码记录\挑码记录.txt），
/// 新记录追加到末尾，不覆盖历史；修改某一期时只替换该期那一段。
/// 段落用 「════════ NNN期 ════════」 分隔。
/// </summary>
public static class PickCodeStore
{
	public sealed class Entry
	{
		public int Period;
		public string Body = "";        // 该期除标题行外的正文
	}

	private static string PathOf()
	{
		XyDirs.Ensure();
		string dir = Path.Combine(XyDirs.Root, "挑码记录");
		Directory.CreateDirectory(dir);
		return Path.Combine(dir, "挑码记录.txt");
	}

	private static string Head(int period)
	{
		return "════════ " + period + "期 ════════";
	}

	/// <summary>读全部记录（按期号从新到旧返回）。</summary>
	public static List<Entry> List()
	{
		List<Entry> list = new List<Entry>();
		try
		{
			string path = PathOf();
			if (!File.Exists(path)) return list;
			string[] lines = File.ReadAllText(path, Encoding.UTF8).Replace("\r", "").Split('\n');
			Entry cur = null;
			StringBuilder body = new StringBuilder();
			foreach (string line in lines)
			{
				if (line.StartsWith("════════") && line.Contains("期"))
				{
					if (cur != null)
					{
						cur.Body = body.ToString().TrimEnd();
						list.Add(cur);
					}
					body.Clear();
					cur = new Entry();
					int i = line.IndexOf("期");
					// 标题行是「════════ 340期 ════════」：期号在 ═ 之后，
					// 所以要 TrimStart（原来写成 TrimEnd，期号解析不出来 → 全部当成 0 期）
					string num = line.Substring(0, i).Trim('═', ' ');
					int p;
					cur.Period = int.TryParse(num, out p) ? p : 0;
				}
				else if (cur != null)
				{
					body.AppendLine(line);
				}
			}
			if (cur != null)
			{
				cur.Body = body.ToString().TrimEnd();
				list.Add(cur);
			}
		}
		catch
		{
		}
		list.Sort(delegate (Entry a, Entry b) { return b.Period.CompareTo(a.Period); });
		return list;
	}

	/// <summary>新增或替换某一期的记录（其余段落保持原样）。</summary>
	public static string Save(int period, string body)
	{
		try
		{
			List<Entry> list = List();
			bool found = false;
			foreach (Entry e in list)
			{
				if (e.Period == period)
				{
					e.Body = body ?? "";
					found = true;
					break;
				}
			}
			if (!found) list.Add(new Entry { Period = period, Body = body ?? "" });
			return Write(list) ? PathOf() : "";
		}
		catch
		{
			return "";
		}
	}

	/// <summary>删掉某一期的整段记录（其余段落保持原样）。返回是否真的删掉了。</summary>
	public static bool Delete(int period)
	{
		try
		{
			List<Entry> list = List();
			int n = 0;
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (list[i].Period != period) continue;
				list.RemoveAt(i);
				n++;
			}
			if (n == 0) return false;
			return Write(list);
		}
		catch
		{
			return false;
		}
	}

	/// <summary>改期号（相当于给这条记录改名）。新期号已经有记录时直接覆盖那一段。</summary>
	public static bool Rename(int oldPeriod, int newPeriod)
	{
		if (oldPeriod == newPeriod) return true;
		try
		{
			List<Entry> list = List();
			Entry src = null;
			foreach (Entry e in list)
			{
				if (e.Period == oldPeriod) { src = e; break; }
			}
			if (src == null) return false;
			list.Remove(src);
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (list[i].Period == newPeriod) list.RemoveAt(i);
			}
			src.Period = newPeriod;
			list.Add(src);
			return Write(list);
		}
		catch
		{
			return false;
		}
	}

	/// <summary>整份重写（按期号从新到旧）；挑码记录.txt 的唯一出口。</summary>
	private static bool Write(List<Entry> list)
	{
		try
		{
			string path = PathOf();
			list.Sort(delegate (Entry a, Entry b) { return b.Period.CompareTo(a.Period); });
			StringBuilder sb = new StringBuilder();
			foreach (Entry e in list)
			{
				sb.AppendLine(Head(e.Period));
				sb.AppendLine(e.Body ?? "");
				sb.AppendLine();
			}
			File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
			return true;
		}
		catch
		{
			return false;
		}
	}

	public static string FilePath { get { return PathOf(); } }
}
