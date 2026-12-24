using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using QFApp.Services;

namespace FanEditor;

/// <summary>目录名字串区的一个槽（解码后的文本 + 原编码）。</summary>
internal sealed class TextSlotInfo
{
	public int Index;
	public int Offset;
	public string Text = "";
	public TextEnc Enc = TextEnc.Ascii;
	public bool IsEmpty;
	public int ByteLen;
}

/// <summary>
/// 一份打开的 .fan：字节 + 字段模型（FanFile）+ 树/各表（EdFanScheme）+ 文本槽。
///
/// 所有修改都只改内存里的 <see cref="Bytes"/>，点「保存」才落盘；
/// 每次改完重新 Reload 一遍，保证界面看到的就是磁盘上会写出去的东西。
/// </summary>
internal sealed class FanDoc
{
	public string FilePath = "";
	public byte[] Original;
	public byte[] Bytes;

	public FanFile Model;
	public EdFanScheme Scheme;
	public readonly List<TextSlotInfo> Texts = new List<TextSlotInfo>();
	/// <summary>结构变更说明（插入/删除/导入），给差异预览用。</summary>
	public readonly List<string> Notes = new List<string>();
	public string Error = "";

	private FanDoc _base;   // 打开时 / 上次保存时的样子

	public int StepCount { get { return Model == null ? 0 : Model.Steps.Count; } }

	public static FanDoc Open(string path, out string error)
	{
		error = null;
		byte[] b;
		try { b = File.ReadAllBytes(path); }
		catch (Exception ex) { error = "读取失败：" + ex.Message; return null; }
		FanDoc d = new FanDoc { FilePath = path };
		if (!d.LoadNew(b)) { error = d.Error; return null; }
		return d;
	}

	/// <summary>从字节构造（用于「从别的方案导入步骤」时临时打开）。</summary>
	public static FanDoc FromBytes(byte[] bytes, string path, out string error)
	{
		error = null;
		FanDoc d = new FanDoc { FilePath = path };
		if (!d.LoadNew(bytes)) { error = d.Error; return null; }
		return d;
	}

	private bool LoadNew(byte[] bytes)
	{
		Original = (byte[])bytes.Clone();
		Bytes = (byte[])bytes.Clone();
		if (!Reload()) return false;
		_base = new FanDoc { FilePath = FilePath, Original = Original, Bytes = Original };
		_base.LoadModelOnly(Original);
		return true;
	}

	private void LoadModelOnly(byte[] bytes)
	{
		try { Model = FanFile.Load(bytes); }
		catch (Exception) { Model = null; return; }
		Scheme = EdFanScheme.LoadBytes(bytes);
		ReadTexts();
	}

	/// <summary>按当前 Bytes 重建模型（字段、树、文本槽）。</summary>
	public bool Reload()
	{
		Error = "";
		try
		{
			Model = FanFile.Load(Bytes);
		}
		catch (Exception ex)
		{
			Error = ex.Message;
			Model = null;
			Scheme = null;
			Texts.Clear();
			return false;
		}
		Scheme = EdFanScheme.LoadBytes(Bytes);
		if (!string.IsNullOrEmpty(Scheme.Error))
		{
			Error = Scheme.Error;
			Model = null;
			return false;
		}
		ReadTexts();
		return true;
	}

	private void ReadTexts()
	{
		Texts.Clear();
		for (int i = 0; i < Scheme.Strings.Count; i++)
		{
			EdStringSlot s = Scheme.Strings[i];
			TextEnc enc;
			string t = FanText.Decode(s.Raw, out enc);
			Texts.Add(new TextSlotInfo
			{
				Index = i,
				Offset = s.Offset,
				Text = t,
				Enc = enc,
				IsEmpty = s.ByteLen == 0,
				ByteLen = s.ByteLen,
			});
		}
	}

	public EdFanStep Node(int i)
	{
		if (Scheme == null || i < 0 || i >= Scheme.Flat.Count) return null;
		return Scheme.Flat[i];
	}

	public FanFile.Step Field(int i)
	{
		if (Model == null || i < 0 || i >= Model.Steps.Count) return null;
		return Model.Steps[i];
	}

	/// <summary>这一步引用的设置块（PosXySetValue == 0 或越界时返回 null）。</summary>
	public EdSetValue BlockOf(int i)
	{
		EdFanStep s = Node(i);
		if (s == null || Scheme == null) return null;
		if (s.PosXySetValue <= 0 || s.PosXySetValue >= Scheme.SetValues.Count) return null;
		return Scheme.SetValues[s.PosXySetValue];
	}

	public TextSlotInfo TextOf(int i)
	{
		EdFanStep s = Node(i);
		if (s == null || Texts.Count == 0) return null;
		if (s.PosPathfile < 0 || s.PosPathfile >= Texts.Count) return null;
		return Texts[s.PosPathfile];
	}

	public int MaxDataSpace()
	{
		int m = 0;
		if (Model == null) return 0;
		foreach (FanFile.Step s in Model.Steps) if (s.DataSpace > m) m = s.DataSpace;
		return m;
	}

	public bool IsModified()
	{
		return Bytes != null && Original != null && !BytesEqual(Bytes, Original);
	}

	/// <summary>这一步的 100 字节是否和打开时不一样（树上打 ✎）。</summary>
	public bool StepModified(int i)
	{
		if (_base == null || _base.Bytes == null || Bytes == null) return false;
		EdFanStep a = Node(i);
		if (a == null) return false;
		EdFanStep b = null;
		if (_base.Scheme != null && i < _base.Scheme.Flat.Count) b = _base.Scheme.Flat[i];
		if (b == null) return true;
		if (a.Offset != b.Offset) return true;
		if (a.Offset + 100 > Bytes.Length || b.Offset + 100 > _base.Bytes.Length) return true;
		for (int k = 0; k < 100; k++)
		{
			if (Bytes[a.Offset + k] != _base.Bytes[b.Offset + k]) return true;
		}
		return false;
	}

	// ================================================================== 改字段

	private bool ApplyOne(int stepIndex, string key, int value)
	{
		switch (key)
		{
			case "win": return Model.SetSub(stepIndex, value);
			case "act": return Model.SetAct(stepIndex, value);
			case "help1": return Model.SetParam(stepIndex, 0, value);
			case "help2": return Model.SetParam(stepIndex, 1, value);
			case "rm": return Model.SetParam(stepIndex, 2, value);
			case "rst": return Model.SetParam(stepIndex, 3, value);
			case "hasx": return Model.SetParam(stepIndex, 4, value);
			case "set": return Model.SetPosXySetValue(stepIndex, value);
			case "txt": return Model.SetPosPathfile(stepIndex, value);
			case "par": return Model.SetPosCanshu(stepIndex, value);
			case "ds": return Model.SetDataSpace(stepIndex, value);
			case "valid": return Model.SetValidStep(stepIndex, value);
			default: return false;
		}
	}

	/// <summary>改一个字段（内存），写完立刻重新解析。</summary>
	public bool SetField(int stepIndex, string key, int value)
	{
		if (Model == null) return false;
		if (!ApplyOne(stepIndex, key, value)) return false;
		Bytes = Model.Save();
		return Reload();
	}

	/// <summary>批量改：一次性写很多步的很多字段，最后只重解析一遍。</summary>
	public bool ApplyBatch(int[] steps, List<KeyValuePair<string, int>> fields)
	{
		if (Model == null) return false;
		int n = 0;
		foreach (int si in steps)
		{
			foreach (KeyValuePair<string, int> kv in fields)
			{
				if (ApplyOne(si, kv.Key, kv.Value)) n++;
			}
		}
		if (n == 0) return false;
		Bytes = Model.Save();
		return Reload();
	}

	/// <summary>改设置块里的一个 int（55 个字段，按 int32 写）。</summary>
	public bool SetSetField(int stepIndex, int field, int value)
	{
		EdSetValue b = BlockOf(stepIndex);
		if (b == null || field < 0 || field >= EdSetValue.FieldCount) return false;
		int p = b.Offset + field * 4;
		if (p < 0 || p + 4 > Bytes.Length) return false;
		FanTreeOp.WriteI32(Bytes, p, value);
		return Reload();
	}

	/// <summary>批量写设置块（同一块只写一次）。</summary>
	public bool ApplySetFields(int[] steps, List<KeyValuePair<int, int>> fieldValues)
	{
		HashSet<int> done = new HashSet<int>();
		int n = 0;
		foreach (int si in steps)
		{
			EdSetValue b = BlockOf(si);
			if (b == null) continue;
			if (!done.Add(b.Index)) continue;
			foreach (KeyValuePair<int, int> kv in fieldValues)
			{
				if (kv.Key < 0 || kv.Key >= EdSetValue.FieldCount) continue;
				FanTreeOp.WriteI32(Bytes, b.Offset + kv.Key * 4, kv.Value);
				n++;
			}
		}
		if (n == 0) return false;
		return Reload();
	}

	/// <summary>写一个文本槽（按该槽原来的编码写回；超 259 字节报错）。</summary>
	public bool SetText(int slot, string text, out string error)
	{
		error = null;
		if (slot < 0 || slot >= Texts.Count) { error = "文本号越界：" + slot; return false; }
		TextSlotInfo t = Texts[slot];
		List<string> bad;
		byte[] enc = FanText.Encode(text ?? "", t.Enc, out bad);
		if (enc.Length > FanText.SlotSize - 1)
		{
			error = "文本编成 " + t.Enc + " 后 " + enc.Length + " 字节，超过 " + (FanText.SlotSize - 1) + " 字节上限";
			return false;
		}
		Array.Clear(Bytes, t.Offset, FanText.SlotSize);
		if (enc.Length > 0) Array.Copy(enc, 0, Bytes, t.Offset, enc.Length);
		if (!Reload()) { error = Error; return false; }
		if (bad.Count > 0) error = "有 " + bad.Count + " 个字符该编码写不出，已写成 ?";
		return true;
	}

	/// <summary>批量写文本槽（同一槽只写一次）。返回真正改动的槽数。</summary>
	public int ApplyTexts(Dictionary<int, string> slotTexts, out string error)
	{
		error = null;
		int n = 0;
		foreach (KeyValuePair<int, string> kv in slotTexts)
		{
			int slot = kv.Key;
			if (slot < 0 || slot >= Texts.Count) continue;
			TextSlotInfo t = Texts[slot];
			List<string> bad;
			byte[] enc = FanText.Encode(kv.Value ?? "", t.Enc, out bad);
			if (enc.Length > FanText.SlotSize - 1)
			{
				error = "文本#" + slot + " 编成 " + t.Enc + " 后 " + enc.Length + " 字节，超过上限，已跳过";
				continue;
			}
			Array.Clear(Bytes, t.Offset, FanText.SlotSize);
			if (enc.Length > 0) Array.Copy(enc, 0, Bytes, t.Offset, enc.Length);
			n++;
		}
		if (n == 0) return 0;
		if (!Reload()) { error = Error; return 0; }
		return n;
	}

	// ================================================================== 替换 / 插入 / 删除

	/// <summary>把第 index 步的动作换成「窗口 window + 动作 act」，用默认参数生成；保留指针（父子关系）与数据空间。</summary>
	public bool ReplaceStep(int index, int window, int act, out string error)
	{
		error = null;
		EdFanStep node = Node(index);
		if (node == null) { error = "步骤序号越界"; return false; }
		int ds = node.DataSpace;
		byte[] content = FanTreeOp.MakeContent(window, act, 0, 0, 0, 0, 0, 0, 0, ds);
		Array.Copy(content, 0, Bytes, node.Offset + 16, content.Length);
		if (!Reload()) { error = Error; return false; }
		Notes.Add("第" + (index + 1) + "步替换为 " + ActionCatalog.WindowName(window) + "."
			+ ActionCatalog.ActionName(window, act));
		return true;
	}

	/// <summary>用另一条记录的 +16..+99 替换当前步（保留本步的父子指针与数据空间）。</summary>
	public bool ReplaceStepWithContent(int index, byte[] content84, out string error)
	{
		error = null;
		EdFanStep node = Node(index);
		if (node == null) { error = "步骤序号越界"; return false; }
		if (content84 == null || content84.Length != 84) { error = "记录长度不对"; return false; }
		byte[] c = (byte[])content84.Clone();
		FanTreeOp.WriteU16(c, 82, node.DataSpace);      // 保留数据空间
		Array.Copy(c, 0, Bytes, node.Offset + 16, c.Length);
		if (!Reload()) { error = Error; return false; }
		Notes.Add("第" + (index + 1) + "步内容被替换为导入的步骤");
		return true;
	}

	/// <summary>在第 index 步之后插入一条记录（+16..+99），数据空间重映射成新槽。</summary>
	public int InsertStep(int index, byte[] content84, out string error)
	{
		error = null;
		int newIndex, insertOff;
		int ds = MaxDataSpace() + 1;
		byte[] nd = FanTreeOp.InsertAfter(Scheme, index, content84, true, ds, out newIndex, out insertOff, out error);
		if (nd == null) return -1;
		Bytes = nd;
		if (!Reload()) { error = Error; return -1; }
		Notes.Add("在第" + (index + 1) + "步之后插入新步骤（现在是第" + (newIndex + 1) + "步，数据空间=" + ds + "）");
		return newIndex;
	}

	/// <summary>删除一步连同子树。返回删掉的步数。</summary>
	public int DeleteStep(int index, out string error)
	{
		error = null;
		int removed;
		int off;
		byte[] nd = FanTreeOp.DeleteStep(Scheme, index, out removed, out off, out error);
		if (nd == null) return -1;
		Bytes = nd;
		if (!Reload()) { error = Error; return -1; }
		Notes.Add("删除第" + (index + 1) + "步及其子树（共 " + removed + " 步）");
		return removed;
	}

	/// <summary>把某一步的记录恢复成打开时的样子（仅当步骤数没变）。</summary>
	public bool RevertStep(int index, out string error)
	{
		error = null;
		if (_base == null || _base.Model == null) { error = "没有基准"; return false; }
		if (Model.Steps.Count != _base.Model.Steps.Count) { error = "步骤数已变化（插入/删除过），不能单步撤销"; return false; }
		EdFanStep a = Node(index);
		EdFanStep b = _base.Scheme.Flat[index];
		if (a.Offset != b.Offset) { error = "偏移已变化，不能单步撤销"; return false; }
		Array.Copy(_base.Bytes, b.Offset, Bytes, a.Offset, 100);
		if (!Reload()) { error = Error; return false; }
		return true;
	}

	public void RestoreSnapshot(byte[] snapshot)
	{
		Bytes = (byte[])snapshot.Clone();
		Reload();
	}

	public byte[] TakeSnapshot()
	{
		return (byte[])Bytes.Clone();
	}

	/// <summary>保存成功后：把当前状态当成新基准（差异预览清零）。</summary>
	public void AcceptSaved()
	{
		Original = (byte[])Bytes.Clone();
		_base = new FanDoc { FilePath = FilePath, Original = Original, Bytes = Original };
		_base.LoadModelOnly(Original);
		Notes.Clear();
	}

	// ================================================================== 保存 / 校验

	public bool SaveTo(string path, bool backup, out string backupPath, out string error)
	{
		backupPath = null;
		error = null;
		string tmp = path + ".fanedit-tmp-" + Environment.ProcessId;
		try
		{
			using (FileStream fs = new FileStream(tmp, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				fs.Write(Bytes, 0, Bytes.Length);
				fs.Flush(true);
			}
			if (!BytesEqual(File.ReadAllBytes(tmp), Bytes)) { error = "临时文件回读与内存不一致"; return false; }

			if (backup && File.Exists(path))
			{
				string ts = DateTime.Now.ToString("yyyyMMdd-HHmmss");
				string bak = path + ".bak-" + ts;
				int k = 2;
				while (File.Exists(bak)) bak = path + ".bak-" + ts + "-" + (k++);
				File.Copy(path, bak, false);
				backupPath = bak;
			}
			File.Move(tmp, path, true);
			if (!BytesEqual(File.ReadAllBytes(path), Bytes)) { error = "最终文件回读不一致"; return false; }
			FilePath = path;
			return true;
		}
		catch (Exception ex)
		{
			error = ex.GetType().Name + " " + ex.Message;
			return false;
		}
		finally
		{
			try { if (File.Exists(tmp)) File.Delete(tmp); } catch { }
		}
	}

	/// <summary>
	/// 写盘走 FanGuard（.fan 的唯一写入口，计算期间会被拦下并记日志）：写完立刻回读比对。
	/// 目录批量改（含文本路径）走这里；单文件另存仍走 SaveTo（带临时文件 + 备份）。
	/// </summary>
	public bool SaveGuarded(string path, out string error)
	{
		error = null;
		try
		{
			FanGuard.Write(path, Bytes, "方案编辑器·目录批量改");
			byte[] disk = File.ReadAllBytes(path);
			if (!BytesEqual(disk, Bytes)) { error = "回读与内存不一致"; return false; }
			FilePath = path;
			return true;
		}
		catch (Exception ex)
		{
			error = ex.GetType().Name + " " + ex.Message;
			return false;
		}
	}

	/// <summary>保存后立刻重新读取，断言：步数、每步动作码、当前模型里的字段值都对得上。</summary>
	public List<string> VerifySaved(string path)
	{
		List<string> errs = new List<string>();
		byte[] disk;
		try { disk = File.ReadAllBytes(path); }
		catch (Exception ex) { errs.Add("重新读取失败：" + ex.Message); return errs; }

		if (!BytesEqual(disk, Bytes)) errs.Add("磁盘文件与内存字节不一致");

		string e;
		FanDoc re = FanDoc.Open(path, out e);
		if (re == null)
		{
			errs.Add("重新解析失败：" + e);
			return errs;
		}
		if (re.StepCount != StepCount) errs.Add("步数不一致：" + StepCount + " → " + re.StepCount);
		int n = Math.Min(re.StepCount, StepCount);
		for (int i = 0; i < n; i++)
		{
			FanFile.Step a = Model.Steps[i];
			FanFile.Step b = re.Model.Steps[i];
			if (a.Window != b.Window || a.WorkType != b.WorkType)
			{
				errs.Add("第" + (i + 1) + "步动作码不一致（" + a.WorkType + " → " + b.WorkType + "）");
				break;
			}
			if (a.WorkHelp1 != b.WorkHelp1 || a.WorkHelp2 != b.WorkHelp2
				|| a.ResultMake != b.ResultMake || a.ResultSaveTo != b.ResultSaveTo
				|| a.PosXySetValue != b.PosXySetValue || a.PosPathfile != b.PosPathfile
				|| a.PosCanshu != b.PosCanshu || a.DataSpace != b.DataSpace)
			{
				errs.Add("第" + (i + 1) + "步字段回读不一致");
				break;
			}
		}
		for (int i = 0; i < Math.Min(re.Texts.Count, Texts.Count); i++)
		{
			if (re.Texts[i].Text != Texts[i].Text) { errs.Add("文本#" + i + " 回读不一致"); break; }
		}
		return errs;
	}

	// ================================================================== 差异

	/// <summary>一句话（多步时几行）差异：改了哪些字段、原值→新值。</summary>
	public string DiffSummary()
	{
		if (_base == null || _base.Model == null) return "（没有基准，无法比较）";
		StringBuilder sb = new StringBuilder();
		if (Model == null) return "（当前文件解析失败）";

		if (Model.Steps.Count != _base.Model.Steps.Count)
		{
			sb.Append("步数 ").Append(_base.Model.Steps.Count).Append("→").Append(Model.Steps.Count);
			for (int i = 0; i < Notes.Count; i++) sb.Append("；").Append(Notes[i]);
			return sb.ToString();
		}

		List<string> stepLines = new List<string>();
		Dictionary<string, int> counter = new Dictionary<string, int>();
		List<string> order = new List<string>();
		for (int i = 0; i < Model.Steps.Count; i++)
		{
			FanFile.Step a = _base.Model.Steps[i];
			FanFile.Step b = Model.Steps[i];
			List<string> parts = new List<string>();
			AddDiff(parts, counter, order, "窗口", a.Window, b.Window, a.Window + "→" + b.Window);
			if (a.WorkType != b.WorkType)
			{
				AddDiff(parts, counter, order, "动作", a.WorkType, b.WorkType,
					a.WorkType + "→" + b.WorkType + "（" + ActionCatalog.ActionName(b.Window, b.WorkType) + "）");
			}
			AddDiff(parts, counter, order, "参数1", a.WorkHelp1, b.WorkHelp1, a.WorkHelp1 + "→" + b.WorkHelp1);
			AddDiff(parts, counter, order, "参数2", a.WorkHelp2, b.WorkHelp2, a.WorkHelp2 + "→" + b.WorkHelp2);
			AddDiff(parts, counter, order, "结果提取", a.ResultMake, b.ResultMake,
				ActionCatalog.ResultMakeName(a.ResultMake) + "→" + ActionCatalog.ResultMakeName(b.ResultMake));
			AddDiff(parts, counter, order, "上交方式", a.ResultSaveTo, b.ResultSaveTo,
				ActionCatalog.SaveToName(a.ResultSaveTo) + "→" + ActionCatalog.SaveToName(b.ResultSaveTo));
			AddDiff(parts, counter, order, "设置块号", a.PosXySetValue, b.PosXySetValue,
				a.PosXySetValue + "→" + b.PosXySetValue);
			AddDiff(parts, counter, order, "文本号", a.PosPathfile, b.PosPathfile,
				a.PosPathfile + "→" + b.PosPathfile);
			AddDiff(parts, counter, order, "参数表号", a.PosCanshu, b.PosCanshu,
				a.PosCanshu + "→" + b.PosCanshu);
			AddDiff(parts, counter, order, "数据空间", a.DataSpace, b.DataSpace,
				a.DataSpace + "→" + b.DataSpace);
			AddDiff(parts, counter, order, "有效标志", a.ValidStep, b.ValidStep,
				a.ValidStep + "→" + b.ValidStep);
			if (parts.Count > 0) stepLines.Add("第" + (i + 1) + "步：" + string.Join("，", parts));
		}

		List<string> textLines = new List<string>();
		for (int i = 0; i < Math.Min(Texts.Count, _base.Texts.Count); i++)
		{
			if (Texts[i].Text == _base.Texts[i].Text) continue;
			textLines.Add("文本#" + i + "：\"" + Clip(_base.Texts[i].Text) + "\"→\"" + Clip(Texts[i].Text) + "\"");
		}
		List<string> setLines = new List<string>();
		for (int b = 0; b < Math.Min(Scheme.SetValues.Count, _base.Scheme.SetValues.Count); b++)
		{
			EdSetValue x = _base.Scheme.SetValues[b];
			EdSetValue y = Scheme.SetValues[b];
			for (int f = 0; f < EdSetValue.FieldCount; f++)
			{
				if (x.Fields[f] == y.Fields[f]) continue;
				setLines.Add("设置块#" + b + "[" + f + "] " + ActionCatalog.SetFieldName(f) + " " + x.Fields[f] + "→" + y.Fields[f]);
			}
		}

		if (stepLines.Count == 0 && textLines.Count == 0 && setLines.Count == 0 && Notes.Count == 0)
			return "没有修改（与打开时逐字节相同）";

		int show = 6;
		for (int i = 0; i < stepLines.Count && i < show; i++) sb.Append(stepLines[i]).Append("\r\n");
		if (stepLines.Count > show) sb.Append("…等 ").Append(stepLines.Count).Append(" 个步骤改动\r\n");
		for (int i = 0; i < textLines.Count && i < 3; i++) sb.Append(textLines[i]).Append("\r\n");
		if (textLines.Count > 3) sb.Append("…等 ").Append(textLines.Count).Append(" 个文本改动\r\n");
		for (int i = 0; i < setLines.Count && i < 4; i++) sb.Append(setLines[i]).Append("\r\n");
		if (setLines.Count > 4) sb.Append("…等 ").Append(setLines.Count).Append(" 个设置项改动\r\n");
		for (int i = 0; i < Notes.Count; i++) sb.Append(Notes[i]).Append("\r\n");

		if (stepLines.Count > 1 && order.Count > 0)
		{
			sb.Append("字段统计：");
			for (int i = 0; i < order.Count; i++)
			{
				if (i > 0) sb.Append("；");
				sb.Append(order[i]).Append(" ×").Append(counter[order[i]]);
			}
			sb.Append("\r\n");
		}
		List<string> ranges = ChangedRanges();
		if (ranges.Count > 0)
		{
			sb.Append("字节差异区间：");
			for (int i = 0; i < ranges.Count && i < 6; i++) { if (i > 0) sb.Append('，'); sb.Append(ranges[i]); }
			if (ranges.Count > 6) sb.Append("…");
		}
		return sb.ToString().TrimEnd();
	}

	private static void AddDiff(List<string> parts, Dictionary<string, int> counter, List<string> order,
		string name, int a, int b, string text)
	{
		if (a == b) return;
		parts.Add(name + " " + text);
		string key = name + " " + text;
		if (counter.ContainsKey(key)) counter[key]++;
		else { counter[key] = 1; order.Add(key); }
	}

	private static string Clip(string s)
	{
		if (s == null) return "";
		s = s.Replace("\r", "\\r").Replace("\n", "\\n");
		return s.Length <= 40 ? s : s.Substring(0, 40) + "…";
	}

	/// <summary>字节差异区间（同一长度时给出精确区间；长度不同时按公共部分给）。</summary>
	public List<string> ChangedRanges()
	{
		List<string> list = new List<string>();
		if (Original == null || Bytes == null) return list;
		int n = Math.Min(Original.Length, Bytes.Length);
		int i = 0;
		while (i < n)
		{
			if (Original[i] == Bytes[i]) { i++; continue; }
			int s = i;
			while (i < n && Original[i] != Bytes[i]) i++;
			list.Add(s + "-" + (i - 1) + "（" + (i - s) + " 字节）");
			if (list.Count >= 40) { list.Add("…"); break; }
		}
		if (Original.Length != Bytes.Length) list.Add("长度 " + Original.Length + "→" + Bytes.Length);
		return list;
	}

	public static bool BytesEqual(byte[] a, byte[] b)
	{
		if (a == null || b == null) return a == b;
		if (a.Length != b.Length) return false;
		for (int i = 0; i < a.Length; i++) if (a[i] != b[i]) return false;
		return true;
	}
}
