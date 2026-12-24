using System;
using System.Text;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using QFApp.Services.HeCai.model;

namespace QFApp.Services.HeCai.mvcs.model.tm_tool;

public class StatisticationItemModel : BaseViewModelV2
{
	public required string itemTitle;

	private bool isNum;

	private string result = "";

	/// <summary>合并结果卡片用：点「重置」时恢复这份完整文本（不按 List 重算）。</summary>
	public string ResetResult = "";

	public List<StatisticationModel> List = new List<StatisticationModel>();

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? copyContentCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private RelayCommand? resetContentCommand;

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	private AsyncRelayCommand? addToNotesCommand;

	public string Result
	{
		get
		{
			return result;
		}
		set
		{
			SetProperty<string>(ref result, value, "Result");
		}
	}

	public bool IsNum
	{
		get
		{
			return isNum;
		}
		set
		{
			isNum = value;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand CopyContentCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = copyContentCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)CopyContent);
				AsyncRelayCommand val2 = val;
				copyContentCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IRelayCommand ResetContentCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			RelayCommand obj = resetContentCommand;
			if (obj == null)
			{
				RelayCommand val = new RelayCommand((Action)ResetContent);
				RelayCommand val2 = val;
				resetContentCommand = val;
				obj = val2;
			}
			return (IRelayCommand)(object)obj;
		}
	}

	[GeneratedCode("CommunityToolkit.Mvvm.SourceGenerators.RelayCommandGenerator", "8.4.0.0")]
	[ExcludeFromCodeCoverage]
	public IAsyncRelayCommand AddToNotesCommand
	{
		get
		{
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			//IL_001c: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Expected Obj, but got Unknown
			//IL_0023: Expected Obj, but got Unknown
			AsyncRelayCommand obj = addToNotesCommand;
			if (obj == null)
			{
				AsyncRelayCommand val = new AsyncRelayCommand((Func<Task>)AddToNotes);
				AsyncRelayCommand val2 = val;
				addToNotesCommand = val;
				obj = val2;
			}
			return (IAsyncRelayCommand)(object)obj;
		}
	}

	public void FormatResult()
	{
		List<string> list = new List<string>();
		int num = 0;
		string text = "次";
		string tongJiResultSeparator = SettingOption.Instance.TongJiResultSeparator;
		if (tongJiResultSeparator != " ")
		{
			text = "";
		}
		for (int i = 0; i < List.Count; i++)
		{
			StatisticationModel statisticationModel = List[i];
			string[] array = statisticationModel.numList.ToArray();
			if (statisticationModel.numKey > 0)
			{
				num += array.Length * statisticationModel.numKey;
			}
			string text2 = "〖" + statisticationModel.numKey.ToString().PadLeft(2, '0') + text + "〗";
			if (tongJiResultSeparator != " ")
			{
				text2 += ":";
			}
			string text3 = string.Join(tongJiResultSeparator, array);
			if (IsNum)
			{
				list.Add($"{text2}{text3} (共{array.Length}码)");
			}
			else
			{
				list.Add(text2 + text3);
			}
		}
		Result = $"【{itemTitle}】(总次数:{num}次)\r\n{string.Join("\r\n", list)}\r\n";
	}

	public void ComputeFullNumedReduction()
	{
		if (List.Count == 0)
		{
			return;
		}
		int num = -1;
		if (List[0].numKey == 0)
		{
			return;
		}
		for (int i = 0; i < List.Count; i++)
		{
			if (List[i].numKey != 0)
			{
				num = ((num != -1) ? Math.Min(List[i].numKey, num) : List[i].numKey);
			}
		}
		if (num != -1)
		{
			for (int j = 0; j < List.Count; j++)
			{
				List[j].numKey -= num;
			}
		}
	}

	/// <summary>
	/// 用户要求：统计器里「复制」只复制统计出来的号码（一行一组，只留两位数号码），
	/// 不带预测期号/彩种/类型/〖N次〗/共N码/时间 —— 避免粘贴到别处解析出错。
	/// </summary>
	public static string NumbersOnly(string result)
	{
		try
		{
			if (string.IsNullOrEmpty(result)) return "";
			StringBuilder sb = new StringBuilder();
			foreach (string raw in result.Replace("\r", "").Split('\n'))
			{
				string line = raw.Trim();
				if (line.Length == 0) continue;
				int a = line.IndexOf('〖');
				int b = line.IndexOf("次〗", StringComparison.Ordinal);
				if (a < 0 || b <= a) continue;
				// 兼容两种写法：有冒号「〖01次〗: 01 02」和没冒号「〖01次〗 01 02（共18码）」
				string data = line.Substring(b + "次〗".Length).TrimStart();
				if (data.Length > 0 && (data[0] == ':' || data[0] == '：')) data = data.Substring(1).TrimStart();
				int par = data.IndexOf('（');
				if (par < 0) par = data.IndexOf('(');
				if (par >= 0) data = data.Substring(0, par);
				data = data.Replace("★", "").Replace("☆", "").Replace("🔥", "");
				List<string> nums = new List<string>();
				foreach (string tok in data.Split(new char[] { ' ', ',', '，', '\t' }, StringSplitOptions.RemoveEmptyEntries))
				{
					string t = tok.Trim();
					int v;
					if (t.Length >= 1 && t.Length <= 2 && int.TryParse(t, out v)) nums.Add(v.ToString("00"));
				}
				if (nums.Count > 0) sb.AppendLine(string.Join(" ", nums.ToArray()));
			}
			return sb.ToString().TrimEnd();
		}
		catch { return ""; }
	}

	private async Task CopyContent()
	{
		if (string.IsNullOrEmpty(Result))
		{
			await ((IAlert)Toast.Make("内容为空", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
			return;
		}
		// 用户要求：复制只给统计出来的号码（纯数字，一行一组），不带任何标题/标签/时间
		string numOnly = NumbersOnly(Result);
		string textAsync = numOnly.Length > 0 ? numOnly : Result;
		await Clipboard.Default.SetTextAsync(textAsync);
		await ((IAlert)Toast.Make("已复制号码", (ToastDuration)0, 14.0)).Show(default(CancellationToken));
	}

	private void ResetContent()
	{
		if (!string.IsNullOrEmpty(ResetResult))
		{
			Result = ResetResult;
			return;
		}
		FormatResult();
	}

	private async Task AddToNotes()
	{
		DateTime now = DateTime.Now;
		// 用户要求：备忘/保存统计结果不要带广告头，只留统计结果 + 时间
		string input = Result + "\r\n\r\n[" + now.ToString("yyyy/M/d HH:mm:ss") + "]";
		NoteBookModel.Instance.Add(input);
		NoteBookModel.Instance.Save();
		// 用户要求：保存不要弹窗/提示，静默保存即可
	}
}
