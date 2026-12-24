using System;
using System.Collections.Generic;
using QFApp.Services;

namespace FanEditor;

/// <summary>
/// 步骤树的结构操作：取子树末尾、插入一条 100 字节记录、删除（连同子树）。
/// 磁盘顺序是「本结点 → 左子树 → 右兄弟链」，插入/删除后要把文件头里
/// 目录名区 / 参数表区 / 设置区 三个偏移整体平移，其余字节原样搬动。
/// </summary>
internal static class FanTreeOp
{
	public const int StepSize = 100;

	/// <summary>步骤记录 +16..+99 这 84 字节（不含 4 个指针字段）。</summary>
	public static byte[] MakeContent(int win, int act, int help1, int help2, int resultMake, int resultSaveTo,
		int setNo, int textNo, int parNo, int dataSpace)
	{
		byte[] r = new byte[StepSize - 16];
		r[0] = 2;                                   // +16 m_bValidStep = 2 有效
		r[1] = (byte)(win & 0xFF);                  // +17 m_bWindow
		WriteU16(r, 2, act);                        // +18 m_iWorkType
		WriteI32(r, 4, help1);                      // +20
		WriteI32(r, 8, help2);                      // +24
		r[12] = (byte)(resultMake & 0xFF);          // +28
		WriteI32(r, 16, resultSaveTo);              // +32
		r[20] = 0;                                  // +36 m_bHasXiangxiCanshu
		WriteU16(r, 76, setNo);                     // +92
		WriteU16(r, 78, textNo);                    // +94
		WriteU16(r, 80, parNo);                     // +96
		WriteU16(r, 82, dataSpace);                 // +98
		return r;
	}

	/// <summary>从一条现成记录里截出 +16..+99。</summary>
	public static byte[] ContentOf(byte[] data, int stepOffset)
	{
		byte[] r = new byte[StepSize - 16];
		Array.Copy(data, stepOffset + 16, r, 0, r.Length);
		return r;
	}

	/// <summary>结点子树（含自己）在 Flat 里的最后一个下标：按「深度 &gt; 本结点」判，兄弟不算进来。</summary>
	public static int SubtreeLastIndex(EdFanScheme scheme, int index)
	{
		int d = scheme.Flat[index].Depth;
		int j = index + 1;
		while (j < scheme.Flat.Count && scheme.Flat[j].Depth > d) j++;
		return j - 1;
	}

	/// <summary>
	/// 在 index 这一步「之后」插一条新步骤：没有子步骤就作为第一个子步骤，有子步骤就作为最后一个子步骤
	/// （和逍遥自己「添子步骤」的位置一致）。content84 = +16..+99。
	/// </summary>
	public static byte[] InsertAfter(EdFanScheme scheme, int index, byte[] content84,
		bool remapDataSpace, int forcedDataSpace, out int insertIndex, out int insertOffset, out string error)
	{
		insertIndex = -1;
		insertOffset = -1;
		error = "";
		byte[] data = scheme.Data;
		if (data == null || scheme.Flat.Count == 0) { error = "没有步骤数据"; return null; }
		if (index < 0 || index >= scheme.Flat.Count) { error = "步骤序号越界：" + (index + 1); return null; }
		if (content84 == null || content84.Length != StepSize - 16) { error = "记录长度不是 84 字节"; return null; }

		EdFanStep node = scheme.Flat[index];
		EdFanStep owner;
		bool asLeft;
		if (node.LChild == null)
		{
			owner = node;
			asLeft = true;
		}
		else
		{
			EdFanStep c = node.LChild;
			while (c.RChild != null) c = c.RChild;
			owner = c;
			asLeft = false;
		}

		int insertIdx = SubtreeLastIndex(scheme, owner.Index) + 1;
		int insertOff = scheme.StepOff + insertIdx * StepSize;
		if (insertOff > data.Length) { error = "插入位置越界"; return null; }

		byte[] rec = new byte[StepSize];
		Array.Copy(content84, 0, rec, 16, content84.Length);
		if (remapDataSpace) WriteU16(rec, 98, forcedDataSpace);

		byte[] outData = new byte[data.Length + StepSize];
		Array.Copy(data, 0, outData, 0, insertOff);
		Array.Copy(rec, 0, outData, insertOff, StepSize);
		Array.Copy(data, insertOff, outData, insertOff + StepSize, data.Length - insertOff);

		ShiftSections(outData, StepSize);
		WriteI32(outData, owner.Offset + (asLeft ? 8 : 12), 1);

		insertIndex = insertIdx;
		insertOffset = insertOff;
		return outData;
	}

	/// <summary>删除 index 这一步**连同它的整棵子树**。父结点/前一个兄弟的指针会改指向它的下一个兄弟。</summary>
	public static byte[] DeleteStep(EdFanScheme scheme, int index, out int removedCount, out int removedOffset, out string error)
	{
		removedCount = 0;
		removedOffset = 0;
		error = "";
		byte[] data = scheme.Data;
		if (data == null || scheme.Flat.Count == 0) { error = "没有步骤数据"; return null; }
		if (index < 0 || index >= scheme.Flat.Count) { error = "步骤序号越界：" + (index + 1); return null; }

		EdFanStep node = scheme.Flat[index];
		if (node.Parent == null && node.PrevSibling == null)
		{
			error = "根步骤不能删除（可以先删它的子步骤，再把内容替换成别的动作）";
			return null;
		}

		int last = SubtreeLastIndex(scheme, index);
		int count = last - index + 1;
		int subOff = node.Offset;
		int subLen = count * StepSize;
		if (subOff < scheme.StepOff || subOff + subLen > scheme.StepRegionEnd)
		{
			error = "子树超出步骤区，拒绝删除";
			return null;
		}

		// 删除后，index 之后的第一个同层兄弟会顶替它的位置
		bool hasFollowSibling = last + 1 < scheme.Flat.Count && scheme.Flat[last + 1].Depth == node.Depth;
		int follow = hasFollowSibling ? 1 : 0;

		byte[] outData = new byte[data.Length - subLen];
		Array.Copy(data, 0, outData, 0, subOff);
		Array.Copy(data, subOff + subLen, outData, subOff, data.Length - subOff - subLen);

		int ownerOff = node.PrevSibling != null ? node.PrevSibling.Offset : node.Parent.Offset;
		int ownerField = node.PrevSibling != null ? 12 : 8;
		WriteI32(outData, ownerOff + ownerField, follow);

		ShiftSections(outData, -subLen);

		removedCount = count;
		removedOffset = subOff;
		return outData;
	}

	/// <summary>文件头里三个区段偏移（+20 目录名 / +28 参数表 / +36 设置值）整体平移。</summary>
	private static void ShiftSections(byte[] data, int delta)
	{
		int[] offs = { 20, 28, 36 };
		for (int i = 0; i < offs.Length; i++)
		{
			int v = BitConverter.ToInt32(data, offs[i]);
			if (v > 0) WriteI32(data, offs[i], v + delta);
		}
	}

	public static void WriteI32(byte[] b, int off, int v)
	{
		b[off] = (byte)(v & 0xFF);
		b[off + 1] = (byte)((v >> 8) & 0xFF);
		b[off + 2] = (byte)((v >> 16) & 0xFF);
		b[off + 3] = (byte)((v >> 24) & 0xFF);
	}

	public static void WriteU16(byte[] b, int off, int v)
	{
		b[off] = (byte)(v & 0xFF);
		b[off + 1] = (byte)((v >> 8) & 0xFF);
	}
}
