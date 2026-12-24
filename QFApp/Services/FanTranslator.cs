using System;
using System.Collections.Generic;
using System.Text;

namespace QFApp.Services;

/// <summary>解析 .fan（逍遥/MXY 方案）并翻译成步骤列表。</summary>
public static class FanTranslator
{
	public static string Translate(byte[] data)
	{
		if (data == null || data.Length < 200 || data[0] != (byte)'T' || data[1] != (byte)'G'
			|| data[2] != (byte)'F' || data[3] != (byte)'N' || data[4] != (byte)'P')
		{
			return "不是有效的 .fan 方案文件（缺少 TGFNP 头）。";
		}
		int steps = BitConverter.ToUInt16(data, 178) - 1;
		StringBuilder sb = new StringBuilder();
		sb.AppendLine("方案步骤：" + steps + " 步");
		sb.AppendLine();
		for (int i = 0; i < steps; i++)
		{
			int off = 180 + i * 100;
			if (off + 100 > data.Length)
			{
				sb.AppendLine("（文件截断，剩余步骤无法读取）");
				break;
			}
			int sub = data[off + 0x11];
			int act = BitConverter.ToUInt16(data, off + 0x12);
			string cls = FanNames.ClassNames.TryGetValue(sub, out string c) ? c : ("类" + sub);
			string name;
			if (sub == 7)
			{
				name = FanNames.BasicOps.TryGetValue(act, out string b) ? b : ("基本操作#" + act.ToString("X2"));
			}
			else if (!FanNames.Actions.TryGetValue(sub * 1000 + act, out name))
			{
				name = "#" + act.ToString("X2");
			}
			List<string> ps = new List<string>();
			for (int k = 0; k < 6; k++)
			{
				int v = BitConverter.ToInt32(data, off + 0x14 + k * 4);
				if (v != 0)
				{
					ps.Add(v.ToString());
				}
			}
			string param = ps.Count == 0 ? "" : "    参数[" + string.Join(", ", ps) + "]";
			sb.AppendLine((i + 1) + ". " + cls + "." + name + param);
		}
		return sb.ToString();
	}
}
