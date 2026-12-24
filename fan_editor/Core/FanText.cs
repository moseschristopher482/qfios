using System;
using System.Collections.Generic;
using System.Text;

namespace FanEditor;

/// <summary>一个文本槽的编码判定结果。</summary>
internal enum TextEnc
{
	Ascii = 0,
	Gbk = 1,
	Utf8 = 2,
}

/// <summary>
/// .fan 文本字段（260 字节/条）的编解码：
///   · 老逍遥写的是**系统代码页 GBK**，也有被 UTF-8 工具导出/另存的方案；
///   · 纯 ASCII 两种解出来一样；
///   · 判据是「GBK 先解，UTF-8 严格解，两边都能解时比常用汉字占比」——这样 GBK 的「同位」
///     （CD AC CE BB，本身是合法 UTF-8，会解成 <c>ͬλ</c>）不会被误判成 UTF-8；
///   · 显示前再走一道乱码纠正（领域词命中拍板），正确 GBK 一定原样返回。
/// 保存时按**原编码**写回，用户没改的槽一个字节都不动。
/// </summary>
internal static class FanText
{
	public const int SlotSize = 260;

	private static readonly object InitLock = new object();
	private static bool _inited;
	private static Encoding _gbkStrict;
	private static Encoding _gbkReplace;
	private static readonly UTF8Encoding _utf8Strict = new UTF8Encoding(false, true);

	public static void Init()
	{
		if (_inited) return;
		lock (InitLock)
		{
			if (_inited) return;
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
			_gbkStrict = Encoding.GetEncoding(936, EncoderFallback.ExceptionFallback, DecoderFallback.ExceptionFallback);
			_gbkReplace = Encoding.GetEncoding(936, new EncoderReplacementFallback("?"), DecoderFallback.ReplacementFallback);
			_inited = true;
		}
	}

	/// <summary>取一个槽的原始字节（到第一个 0 为止）。</summary>
	public static byte[] TrimBytes(byte[] data, int offset)
	{
		int n = 0;
		while (n < SlotSize && data[offset + n] != 0) n++;
		byte[] raw = new byte[n];
		if (n > 0) Array.Copy(data, offset, raw, 0, n);
		return raw;
	}

	public static bool HasHigh(byte[] raw)
	{
		if (raw == null) return false;
		for (int i = 0; i < raw.Length; i++) if (raw[i] >= 0x80) return true;
		return false;
	}

	/// <summary>判定编码并解码。enc 输出编码类型；text 是**给界面显示用**的文本（含乱码纠正）。</summary>
	public static string Decode(byte[] raw, out TextEnc enc)
	{
		return DecodeCore(raw, out enc, true);
	}

	/// <summary>同上，但不做乱码纠正（批量转编码要用文件里真实的文本）。</summary>
	public static string DecodeStrict(byte[] raw, out TextEnc enc)
	{
		return DecodeCore(raw, out enc, false);
	}

	private static string DecodeCore(byte[] raw, out TextEnc enc, bool repair)
	{
		Init();
		enc = TextEnc.Ascii;
		if (raw == null || raw.Length == 0) return "";
		if (!HasHigh(raw))
		{
			enc = TextEnc.Ascii;
			return Encoding.ASCII.GetString(raw);
		}

		string gbk = TryDecodeGbk(raw);
		string utf8 = TryDecodeUtf8(raw);

		string pick;
		if (gbk == null)
		{
			enc = TextEnc.Utf8;
			pick = utf8 ?? _gbkReplace.GetString(raw);
		}
		else if (utf8 == null)
		{
			enc = TextEnc.Gbk;
			pick = gbk;
		}
		else if (string.Equals(gbk, utf8, StringComparison.Ordinal))
		{
			enc = TextEnc.Utf8;
			pick = utf8;
		}
		else
		{
			double g = ChineseScore(gbk);
			double u = ChineseScore(utf8);
			if (u > g + 1e-9)
			{
				enc = TextEnc.Utf8;
				pick = utf8;
			}
			else
			{
				enc = TextEnc.Gbk;
				pick = gbk;
			}
		}

		if (repair)
		{
			string fixedText;
			if (TryRepairMojibake(raw, out fixedText) && !string.IsNullOrEmpty(fixedText)) return fixedText;
		}
		return pick;
	}

	/// <summary>按指定编码把文本编回字节；编不出来的字符记进 bad（写成 ?）。</summary>
	public static byte[] Encode(string text, TextEnc enc, out List<string> bad)
	{
		Init();
		bad = new List<string>();
		if (string.IsNullOrEmpty(text)) return new byte[0];
		if (enc == TextEnc.Ascii || enc == TextEnc.Utf8)
		{
			return _utf8Strict == null ? new UTF8Encoding(false).GetBytes(text) : new UTF8Encoding(false).GetBytes(text);
		}

		// GBK：逐字符编，编不出来的记下来（和 FanRecode 的口径一致）
		List<byte> list = new List<byte>(text.Length * 2);
		char[] one = new char[1];
		for (int i = 0; i < text.Length; i++)
		{
			char c = text[i];
			if (char.IsSurrogate(c))
			{
				int len = (char.IsHighSurrogate(c) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1])) ? 2 : 1;
				bad.Add(text.Substring(i, len));
				list.Add((byte)'?');
				i += len - 1;
				continue;
			}
			one[0] = c;
			try
			{
				byte[] bs = _gbkStrict.GetBytes(one);
				list.AddRange(bs);
			}
			catch (EncoderFallbackException)
			{
				bad.Add(c.ToString());
				list.Add((byte)'?');
			}
		}
		return list.ToArray();
	}

	/// <summary>编码后的字节数（按该编码）。</summary>
	public static int ByteCount(string text, TextEnc enc)
	{
		List<string> bad;
		return Encode(text, enc, out bad).Length;
	}

	private static string TryDecodeGbk(byte[] raw)
	{
		try { return _gbkStrict.GetString(raw); }
		catch { return null; }
	}

	private static string TryDecodeUtf8(byte[] raw)
	{
		try { return _utf8Strict.GetString(raw); }
		catch { return null; }
	}

	private static bool IsHan(char c)
	{
		return (c >= 0x4E00 && c <= 0x9FFF) || (c >= 0x3400 && c <= 0x4DBF);
	}

	private static double ChineseScore(string s)
	{
		if (string.IsNullOrEmpty(s)) return 0;
		int han = 0, total = 0;
		foreach (char c in s)
		{
			if (c < 0x20) continue;
			total++;
			if (IsHan(c)) han++;
		}
		return total == 0 ? 0 : (double)han / total;
	}

	// ==================================================================== 乱码纠正

	private static readonly string[] MojibakeWords =
	{
		"数据中心", "组合处理", "特别号", "条件", "定位", "同位", "提取", "分组",
		"公式", "查询", "号码", "方向", "平码", "绝对", "尾数", "生肖", "单双", "大小",
	};

	private static int WordHits(string s)
	{
		if (string.IsNullOrEmpty(s)) return 0;
		int n = 0;
		for (int i = 0; i < MojibakeWords.Length; i++)
		{
			int from = 0;
			while (from < s.Length)
			{
				int k = s.IndexOf(MojibakeWords[i], from, StringComparison.Ordinal);
				if (k < 0) break;
				n++;
				from = k + MojibakeWords[i].Length;
			}
		}
		return n;
	}

	/// <summary>
	/// 字节级乱码纠正（照 XyFanText.TryRepairMojibake 的判据精简版）：
	/// 把 GBK 解出来的文本再按 GBK 编回字节、严格解 UTF-8，最多三层；候选里领域词命中更多才采用。
	/// 正确 GBK（「同位=1」）编回去的字节不是合法 UTF-8 → 一定返回 false，一个字都不会被改。
	/// </summary>
	public static bool TryRepairMojibake(byte[] raw, out string fixedText)
	{
		fixedText = null;
		if (raw == null || raw.Length == 0 || !HasHigh(raw)) return false;

		string s = TryDecodeGbk(raw);
		if (s == null) s = _gbkReplace.GetString(raw);
		if (string.IsNullOrEmpty(s)) return false;

		List<string> candidates = new List<string>();
		AddRepairChain(candidates, s);
		string asUtf8 = TryDecodeUtf8(raw);
		if (asUtf8 != null && !string.Equals(asUtf8, s, StringComparison.Ordinal)) AddRepairChain(candidates, asUtf8);

		int baseHits = WordHits(s);
		double baseScore = ChineseScore(s);
		string best = null;
		int bestHits = baseHits;
		double bestScore = baseScore;
		for (int i = 0; i < candidates.Count; i++)
		{
			string cand = candidates[i];
			if (string.IsNullOrEmpty(cand) || string.Equals(cand, s, StringComparison.Ordinal)) continue;
			int hits = WordHits(cand);
			double score = ChineseScore(cand);
			bool better = hits > baseHits && score >= baseScore - 1e-9;
			if (!better) continue;
			if (best != null && (hits < bestHits || (hits == bestHits && score <= bestScore + 1e-9))) continue;
			best = cand;
			bestHits = hits;
			bestScore = score;
		}
		if (best == null) return false;
		fixedText = best;
		return true;
	}

	private static void AddRepairChain(List<string> candidates, string seed)
	{
		Init();
		string cur = seed ?? "";
		for (int level = 0; level < 3; level++)
		{
			byte[] back;
			try { back = _gbkStrict.GetBytes(cur); }
			catch { return; }
			if (back == null || back.Length == 0) return;
			string next = TryDecodeUtf8(back);
			if (next == null || next.Length == 0 || string.Equals(next, cur, StringComparison.Ordinal)) return;
			candidates.Add(next);
			cur = next;
		}
	}
}
