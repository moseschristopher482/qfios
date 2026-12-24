using System;

namespace FanEditor
{
	/// <summary>数字自然序比较：(001) &lt; (002) &lt; (010)，中文按码位比，忽略大小写。</summary>
	internal static class Natural
	{
		public static int Compare(string a, string b)
		{
			if (string.Equals(a, b, StringComparison.Ordinal)) return 0;
			if (a == null) return -1;
			if (b == null) return 1;
			int i = 0, j = 0;
			while (i < a.Length && j < b.Length)
			{
				bool da = char.IsDigit(a[i]);
				bool db = char.IsDigit(b[j]);
				if (da && db)
				{
					int si = i, sj = j;
					while (i < a.Length && char.IsDigit(a[i])) i++;
					while (j < b.Length && char.IsDigit(b[j])) j++;
					string na = a.Substring(si, i - si).TrimStart('0');
					string nb = b.Substring(sj, j - sj).TrimStart('0');
					if (na.Length != nb.Length) return na.Length - nb.Length;
					int c = string.CompareOrdinal(na, nb);
					if (c != 0) return c;
					// 数值相同：位数少的（前导 0 少）排前面，稳定一点
					int la = i - si, lb = j - sj;
					if (la != lb) return la - lb;
					continue;
				}
				char ca = char.ToUpperInvariant(a[i]);
				char cb = char.ToUpperInvariant(b[j]);
				if (ca != cb) return ca.CompareTo(cb);
				i++; j++;
			}
			return (a.Length - i) - (b.Length - j);
		}
	}
}
