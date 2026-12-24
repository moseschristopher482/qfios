using System;
using System.Collections.Generic;
using System.Text;

namespace QFApp.Services
{
	/// <summary>
	/// 方案步骤的「文本参数」（就是 .fan 里 260 字节的字符串槽）读写。
	/// 步骤结构 +94 处是字符串下标（UInt16），指向文件头里 +20 偏移的字符串区。
	/// 桌面版里「设置当前循环默认目录」「生成公式库到指定目录」这类路径参数就存在这里。
	/// </summary>
	public static class FanParamEdit
	{
		private const int StrSize = 260;
		private const int PosPathfileOffset = 94;

		private static Encoding Gbk
		{
			get
			{
				try
				{
					Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);
					return Encoding.GetEncoding(936);
				}
				catch
				{
					return Encoding.UTF8;
				}
			}
		}

		/// <summary>步骤的字符串下标；没有返回 -1。</summary>
		public static int StringIndex(FanFile sc, FanFile.Step st)
		{
			try
			{
				if (sc == null || sc.Data == null || st == null) return -1;
				int p = st.Offset + PosPathfileOffset;
				if (p < 0 || p + 2 > sc.Data.Length) return -1;
				return BitConverter.ToUInt16(sc.Data, p);
			}
			catch
			{
				return -1;
			}
		}

		/// <summary>读步骤当前文本参数（空串表示没有）。</summary>
		public static string GetText(FanFile sc, FanFile.Step st)
		{
			try
			{
				int idx = StringIndex(sc, st);
				if (idx <= 0) return "";
				int off = BitConverter.ToInt32(sc.Data, 20);
				int cnt = BitConverter.ToInt32(sc.Data, 16);
				if (idx >= cnt) return "";
				int p = off + idx * StrSize;
				if (p < 0 || p + StrSize > sc.Data.Length) return "";
				int n = 0;
				while (n < StrSize && sc.Data[p + n] != 0) n++;
				if (n == 0) return "";
				return Gbk.GetString(sc.Data, p, n);
			}
			catch
			{
				return "";
			}
		}

		/// <summary>写步骤文本参数：复用原来的字符串槽（不新增、不动文件头），写完要自己 Save。</summary>
		public static bool SetText(FanFile sc, FanFile.Step st, string value)
		{
			try
			{
				int idx = StringIndex(sc, st);
				if (idx <= 0) return false;
				int off = BitConverter.ToInt32(sc.Data, 20);
				int cnt = BitConverter.ToInt32(sc.Data, 16);
				if (idx >= cnt) return false;
				int p = off + idx * StrSize;
				if (p < 0 || p + StrSize > sc.Data.Length) return false;
				for (int i = 0; i < StrSize; i++) sc.Data[p + i] = 0;
				if (string.IsNullOrEmpty(value)) return true;
				byte[] b = Gbk.GetBytes(value);
				Array.Copy(b, 0, sc.Data, p, Math.Min(b.Length, StrSize - 1));
				return true;
			}
			catch
			{
				return false;
			}
		}
	}
}
