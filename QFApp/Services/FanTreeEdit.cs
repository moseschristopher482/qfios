using System;

namespace QFApp.Services;

/// <summary>
/// 在 .fan 方案里「添子步骤」：在父步骤的子树之后插一条 100 字节的步骤记录，
/// 把父步骤（或它最后一个子步骤）的右子树指针置 1，并把文件头里三个区段偏移 +100。
/// 其余字节原样搬动，不改已有步骤。
///
/// 结构（同 XyFanScheme）：头 80 字节；步骤区从 anHead[11]=80 开始，每条 100 字节，
/// 顺序是「本结点 → 左子树 → 右子树」；左子树指针在 +8、右子树指针在 +12（只判非 0）。
/// </summary>
internal static class FanTreeEdit
{
	public const int HeaderStepsOffset = 178;
	public const int StepStart = 180;
	public const int StepSize = 100;

	/// <summary>加一个子步骤。成功返回 true，result 是新文件字节，newIndex 是新步骤的序号。</summary>
	public static bool AddChild(byte[] data, int parentIndex,
		int window, int workType, int help1, int help2, int resultMake, int resultSaveTo,
		out byte[] result, out int newIndex, out string error)
	{
		result = data;
		newIndex = -1;
		error = "";
		if (data == null || data.Length < StepStart + StepSize) { error = "文件太小"; return false; }
		XyFanScheme scheme = XyFanScheme.LoadBytes(data);
		if (scheme.Root == null) { error = "步骤树读取失败：" + scheme.Error; return false; }
		if (scheme.IsExtended) { error = "扩展格式（ForceOldFormat=0）暂不支持增删步骤：步骤头 16 字节是绝对地址，插一条会让后面的地址全部失效。请先在逍遥里用 ForceOldFormat=1 另存成老格式再编辑。"; return false; }

		XyFanStep node = null;
		int maxSpace = 0;
		foreach (XyFanStep s in scheme.Flat)
		{
			if (s.Index == parentIndex) node = s;
			if (s.DataSpace > maxSpace) maxSpace = s.DataSpace;
		}
		if (node == null) { error = "找不到第 " + (parentIndex + 1) + " 个步骤"; return false; }

		// 添子步骤 = 父步骤的第一个孩子；已经有孩子就挂到最后一个孩子的右子树（兄弟链）
		bool asLeft;
		XyFanStep owner;
		if (node.LChild == null)
		{
			owner = node;
			asLeft = true;
		}
		else
		{
			XyFanStep c = node.LChild;
			while (c.RChild != null) c = c.RChild;
			owner = c;
			asLeft = false;
		}

		int stepOff = BitConverter.ToInt32(data, 44);
		if (stepOff < 80 || stepOff >= data.Length) { error = "步骤区偏移无效：" + stepOff; return false; }

		int insertIndex = SubtreeEnd(owner) + 1;
		int insertOff = stepOff + insertIndex * StepSize;
		if (insertOff > data.Length || owner.Offset + 16 > data.Length)
		{
			error = "步骤区越界";
			return false;
		}

		byte[] rec = new byte[StepSize];
		rec[16] = 2;                                        // m_bValidStep = 2 有效
		rec[17] = (byte)(window & 0xFF);                    // m_bWindow
		rec[18] = (byte)(workType & 0xFF);                  // m_iWorkType
		rec[19] = (byte)((workType >> 8) & 0xFF);
		WriteI32(rec, 20, help1);                           // 数字参数1
		WriteI32(rec, 24, help2);                           // 数字参数2
		rec[28] = (byte)(resultMake & 0xFF);                // 结果提取
		WriteI32(rec, 32, resultSaveTo);                    // 上交方式
		WriteU16(rec, 98, maxSpace + 1);                    // 数据空间

		byte[] outData = new byte[data.Length + StepSize];
		Array.Copy(data, 0, outData, 0, insertOff);
		Array.Copy(rec, 0, outData, insertOff, StepSize);
		Array.Copy(data, insertOff, outData, insertOff + StepSize, data.Length - insertOff);

		// 三个区段（目录名/查询参数表/窗口设置值）整体后移 100；
		// 步骤条数没有单独字段（按树递归读），所以不能动 u16@178（那是步骤区里的字节）
		int[] secOffsets = { 20, 28, 36 };
		for (int i = 0; i < secOffsets.Length; i++)
		{
			int v = BitConverter.ToInt32(outData, secOffsets[i]);
			if (v > 0) WriteI32(outData, secOffsets[i], v + StepSize);
		}

		// 挂到父步骤（或最后一个兄弟）的子树指针
		WriteI32(outData, owner.Offset + (asLeft ? 8 : 12), 1);

		result = outData;
		newIndex = insertIndex;
		return true;
	}

	/// <summary>把一个 100 字节步骤记录插到指定步骤后面（同一个兄弟链里）。</summary>
	public static bool InsertAfter(byte[] data, int index, byte[] record, out byte[] result, out int newIndex, out string error)
	{
		result = data;
		newIndex = -1;
		error = "";
		if (data == null || record == null || record.Length != StepSize) { error = "记录长度不对"; return false; }
		XyFanScheme scheme = XyFanScheme.LoadBytes(data);
		if (scheme.Root == null) { error = "步骤树读取失败：" + scheme.Error; return false; }
		if (scheme.IsExtended) { error = "扩展格式暂不支持增删步骤（步骤头是绝对地址）。请先另存成老格式。"; return false; }
		XyFanStep node = null;
		foreach (XyFanStep s in scheme.Flat) if (s.Index == index) node = s;
		if (node == null) { error = "找不到第 " + (index + 1) + " 个步骤"; return false; }

		int stepOff = BitConverter.ToInt32(data, 44);
		if (stepOff < 80 || stepOff >= data.Length) { error = "步骤区偏移无效"; return false; }

		// 插在 node 的左子树之后：原来有右兄弟的话，新步骤的右子树指向它
		int after = node.LChild != null ? SubtreeEnd(node.LChild) : node.Index;
		int insertIndex = after + 1;
		int insertOff = stepOff + insertIndex * StepSize;
		if (insertOff > data.Length) { error = "步骤区越界"; return false; }

		byte[] rec = (byte[])record.Clone();
		WriteI32(rec, 12, node.RChild != null ? 1 : 0);   // 新步骤继承 node 的右兄弟

		byte[] outData = new byte[data.Length + StepSize];
		Array.Copy(data, 0, outData, 0, insertOff);
		Array.Copy(rec, 0, outData, insertOff, StepSize);
		Array.Copy(data, insertOff, outData, insertOff + StepSize, data.Length - insertOff);

		WriteI32(outData, node.Offset + 12, 1);          // node 的右子树指向新步骤
		int[] secOffsets = { 20, 28, 36 };
		for (int i = 0; i < secOffsets.Length; i++)
		{
			int v = BitConverter.ToInt32(outData, secOffsets[i]);
			if (v > 0) WriteI32(outData, secOffsets[i], v + StepSize);
		}
		result = outData;
		newIndex = insertIndex;
		return true;
	}

	/// <summary>删除一个「没有子步骤」的步骤。有子步骤时拒绝，避免丢数据。</summary>
	public static bool Delete(byte[] data, int index, out byte[] result, out string error)
	{
		result = data;
		error = "";
		if (data == null) { error = "没有数据"; return false; }
		XyFanScheme scheme = XyFanScheme.LoadBytes(data);
		if (scheme.Root == null) { error = "步骤树读取失败：" + scheme.Error; return false; }
		if (scheme.IsExtended) { error = "扩展格式暂不支持增删步骤（步骤头是绝对地址）。请先另存成老格式。"; return false; }

		XyFanStep node = null, parent = null, prev = null;
		Walk(scheme.Root, null, null, index, ref node, ref parent, ref prev);
		if (node == null) { error = "找不到第 " + (index + 1) + " 个步骤"; return false; }
		if (node.LChild != null) { error = "这个步骤还有子步骤，先删子步骤再删它"; return false; }

		int stepOff = BitConverter.ToInt32(data, 44);
		if (stepOff < 80 || node.Offset < stepOff || node.Offset + StepSize > data.Length) { error = "步骤区偏移无效"; return false; }

		byte[] outData = new byte[data.Length - StepSize];
		Array.Copy(data, 0, outData, 0, node.Offset);
		Array.Copy(data, node.Offset + StepSize, outData, node.Offset, data.Length - node.Offset - StepSize);

		// 父/前一个兄弟改指向 node 的右兄弟（没有就置 0）
		int follow = node.RChild != null ? 1 : 0;
		if (prev != null) WriteI32(outData, prev.Offset + 12, follow);
		else if (parent != null) WriteI32(outData, parent.Offset + 8, follow);

		int[] secOffsets = { 20, 28, 36 };
		for (int i = 0; i < secOffsets.Length; i++)
		{
			int v = BitConverter.ToInt32(outData, secOffsets[i]);
			if (v > 0) WriteI32(outData, secOffsets[i], v - StepSize);
		}
		result = outData;
		return true;
	}

	/// <summary>在树里找 index 对应的结点，同时带出父结点和前一个兄弟。</summary>
	private static bool Walk(XyFanStep s, XyFanStep parent, XyFanStep prev, int index,
		ref XyFanStep node, ref XyFanStep foundParent, ref XyFanStep foundPrev)
	{
		if (s == null) return false;
		if (s.Index == index)
		{
			node = s;
			foundParent = parent;
			foundPrev = prev;
			return true;
		}
		if (Walk(s.LChild, s, null, index, ref node, ref foundParent, ref foundPrev)) return true;
		if (Walk(s.RChild, parent, s, index, ref node, ref foundParent, ref foundPrev)) return true;
		return false;
	}

	private static int SubtreeEnd(XyFanStep s)
	{
		int end = s.Index;
		if (s.LChild != null)
		{
			int e = SubtreeEnd(s.LChild);
			if (e > end) end = e;
		}
		if (s.RChild != null)
		{
			int e = SubtreeEnd(s.RChild);
			if (e > end) end = e;
		}
		return end;
	}

	private static void WriteI32(byte[] b, int off, int v)
	{
		b[off] = (byte)(v & 0xFF);
		b[off + 1] = (byte)((v >> 8) & 0xFF);
		b[off + 2] = (byte)((v >> 16) & 0xFF);
		b[off + 3] = (byte)((v >> 24) & 0xFF);
	}

	private static void WriteU16(byte[] b, int off, int v)
	{
		b[off] = (byte)(v & 0xFF);
		b[off + 1] = (byte)((v >> 8) & 0xFF);
	}
}
