using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace QFApp.Services;

/// <summary>
/// 固定号码分组文件 —— 逍遥/APK 的「固定NN组.dat」二进制格式（220 字节/组）。
///
/// 单条 = 55 个 int32（小端，共 220 字节）：
///   [0]     = 0 占位；
///   [1..49] = 号码标志（1 = 该组含此号码，0 = 不含；号码 N 对应下标 N）；
///   [50..53]= 0；
///   [54]    = 组号（1 起）。
/// 实测：固定24组.dat = 550 × 220 B（组号 1..550，每条 24 个 1）；
///       固定25组.dat = 1 × 220 B（组号 1，25 个 1）。
///
/// 用法：
///   FixedNumberGroup.Load(path)             读（.dat 先按二进制解析，不像二进制就退回文本）；
///   FixedNumberGroup.Save(path, groups)     写（.dat 写二进制，其它扩展名写文本行）。
/// 文本行沿用「第00001组:01,05,07」的老格式，老代码/老文件都能继续用。
/// </summary>
public static class FixedNumberGroup
{
	/// <summary>单条记录的字节数（55 个 int32）。</summary>
	public const int RecordSize = 220;

	/// <summary>单条记录的 int32 个数。</summary>
	public const int SlotCount = 55;

	/// <summary>号码个数（1..49，对应下标 1..49）。</summary>
	public const int NumberCount = 49;

	/// <summary>组号所在下标（若该值为 0，则按记录序号补 1 起）。</summary>
	public const int GroupNoIndex = 54;

	/// <summary>一条固定号码组（号码 + 文件里记的组号）。</summary>
	public sealed class Group
	{
		public int No;             // 组号（[54]）
		public int[] Numbers;      // 升序号码（1..49）

		public Group()
		{
			Numbers = new int[0];
		}

		public Group(int no, int[] numbers)
		{
			No = no;
			Numbers = numbers ?? new int[0];
		}

		/// <summary>「01,05,07」。</summary>
		public string NumbersText
		{
			get { return Join(Numbers); }
		}

		public override string ToString()
		{
			return "第" + No.ToString("00000") + "组:" + NumbersText;
		}
	}

	/// <summary>是不是 .dat 目标（写盘时按它决定二进制还是文本）。</summary>
	public static bool IsDat(string path)
	{
		if (string.IsNullOrEmpty(path)) return false;
		return string.Equals(Path.GetExtension(path), ".dat", StringComparison.OrdinalIgnoreCase);
	}

	/// <summary>读每组号码（1..49 里标志为 1 的）。读不到返回空表，不抛异常。</summary>
	public static List<int[]> Load(string path)
	{
		List<int[]> list = new List<int[]>();
		foreach (Group g in LoadGroups(path))
		{
			if (g.Numbers != null && g.Numbers.Length > 0) list.Add(g.Numbers);
		}
		return list;
	}

	/// <summary>读每组号码 + 组号（组号取 [54]）。</summary>
	public static List<Group> LoadGroups(string path)
	{
		List<Group> list = new List<Group>();
		if (string.IsNullOrEmpty(path)) return list;
		try
		{
			if (!File.Exists(path)) return list;
			byte[] bytes = File.ReadAllBytes(path);
			List<Group> bin = Decode(bytes);
			if (bin != null && bin.Count > 0) return bin;
			// 不像二进制（或空文件）→ 回退文本行格式
			return ParseText(Encoding.UTF8.GetString(bytes));
		}
		catch (Exception)
		{
			return list;
		}
	}

	/// <summary>
	/// 把二进制内容解成组；不是 220 字节整数倍、或标志位/占位不像本格式时返回 null（交给文本解析）。
	/// </summary>
	public static List<Group> Decode(byte[] bytes)
	{
		if (bytes == null || bytes.Length == 0) return null;
		if (bytes.Length % RecordSize != 0) return null;
		List<Group> list = new List<Group>();
		int count = bytes.Length / RecordSize;
		for (int r = 0; r < count; r++)
		{
			int[] slot = new int[SlotCount];
			for (int i = 0; i < SlotCount; i++)
			{
				int off = r * RecordSize + i * 4;
				slot[i] = bytes[off] | (bytes[off + 1] << 8) | (bytes[off + 2] << 16) | (bytes[off + 3] << 24);
			}
			if (slot[0] != 0) return null;                 // [0] 占位恒为 0
			List<int> nums = new List<int>();
			for (int v = 1; v <= NumberCount; v++)
			{
				int f = slot[v];
				if (f != 0 && f != 1) return null;         // 标志位只该是 0/1
				if (f == 1) nums.Add(v);
			}
			if (nums.Count == 0) return null;              // 一条里一个号码都没有 → 不像本格式
			int no = slot[GroupNoIndex];
			if (no <= 0) no = r + 1;
			list.Add(new Group(no, nums.ToArray()));
		}
		return list;
	}

	/// <summary>把组编码成 220 字节/条的二进制（[54] 写组号 = 序号 + 1）。</summary>
	public static byte[] Encode(IList<int[]> groups)
	{
		byte[] bytes = new byte[(groups == null ? 0 : groups.Count) * RecordSize];
		for (int r = 0; r < (groups == null ? 0 : groups.Count); r++)
		{
			int[] g = groups[r] ?? new int[0];
			int off = r * RecordSize;
			// [0] 占位 = 0（byte[] 本来就是 0）；
			// [1..49] 号码标志
			for (int v = 1; v <= NumberCount; v++)
			{
				int val = Contains(g, v) ? 1 : 0;
				int p = off + v * 4;
				bytes[p] = (byte)(val & 0xFF);
				bytes[p + 1] = (byte)((val >> 8) & 0xFF);
				bytes[p + 2] = (byte)((val >> 16) & 0xFF);
				bytes[p + 3] = (byte)((val >> 24) & 0xFF);
			}
			// [50..53] 保持 0；[54] 组号
			int no = r + 1;
			int q = off + GroupNoIndex * 4;
			bytes[q] = (byte)(no & 0xFF);
			bytes[q + 1] = (byte)((no >> 8) & 0xFF);
			bytes[q + 2] = (byte)((no >> 16) & 0xFF);
			bytes[q + 3] = (byte)((no >> 24) & 0xFF);
		}
		return bytes;
	}

	/// <summary>
	/// 存盘：目标扩展名是 .dat 就写 220 字节二进制，否则写「第00001组:01,05,07」文本。
	/// 返回实际写入的路径；失败返回 null。
	/// </summary>
	public static string Save(string path, IList<int[]> groups)
	{
		if (string.IsNullOrEmpty(path)) return null;
		try
		{
			string dir = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
			if (IsDat(path))
			{
				File.WriteAllBytes(path, Encode(groups));
			}
			else
			{
				StringBuilder sb = new StringBuilder();
				for (int i = 0; i < (groups == null ? 0 : groups.Count); i++)
				{
					sb.Append("第").Append((i + 1).ToString("00000")).Append("组:");
					sb.AppendLine(Join(groups[i]));
				}
				File.WriteAllText(path, sb.ToString());
			}
			return path;
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>只写二进制（不管扩展名）。</summary>
	public static string SaveDat(string path, IList<int[]> groups)
	{
		if (string.IsNullOrEmpty(path)) return null;
		try
		{
			string dir = Path.GetDirectoryName(path);
			if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);
			File.WriteAllBytes(path, Encode(groups));
			return path;
		}
		catch (Exception)
		{
			return null;
		}
	}

	/// <summary>解析「第00001组:01,05,07」文本行（也认直接一行号码）。</summary>
	public static List<Group> ParseText(string text)
	{
		List<Group> list = new List<Group>();
		if (string.IsNullOrEmpty(text)) return list;
		foreach (string raw in text.Replace("\r", "").Split('\n'))
		{
			string line = raw.Trim();
			if (line.Length == 0) continue;
			int no = 0;
			// 行首「第NNNNN组」取组号
			int grp = line.IndexOf("组:", StringComparison.Ordinal);
			if (grp < 0) grp = line.IndexOf("组：", StringComparison.Ordinal);
			if (grp >= 0)
			{
				int start = line.IndexOf('第');
				string digits = line.Substring(start < 0 ? 0 : start + 1, (start < 0 ? grp : grp - start - 1));
				int.TryParse(digits, out no);
			}
			int colon = line.IndexOf(':');
			if (colon < 0) colon = line.IndexOf('：');
			string body = colon >= 0 ? line.Substring(colon + 1) : line;
			List<int> nums = new List<int>();
			foreach (string part in body.Split(new[] { ',', '，', ' ', '\t', '、' }))
			{
				string t = part.Trim();
				if (t.Length == 0) continue;
				int v;
				if (!int.TryParse(t, out v)) continue;
				if (v >= 1 && v <= NumberCount && !nums.Contains(v)) nums.Add(v);
			}
			if (nums.Count == 0) continue;
			nums.Sort();
			list.Add(new Group(no > 0 ? no : list.Count + 1, nums.ToArray()));
		}
		return list;
	}

	private static bool Contains(int[] nums, int v)
	{
		if (nums == null) return false;
		for (int i = 0; i < nums.Length; i++) if (nums[i] == v) return true;
		return false;
	}

	private static string Join(int[] nums)
	{
		StringBuilder sb = new StringBuilder();
		for (int i = 0; i < (nums == null ? 0 : nums.Length); i++)
		{
			if (i > 0) sb.Append(',');
			sb.Append(nums[i].ToString("00"));
		}
		return sb.ToString();
	}
}
