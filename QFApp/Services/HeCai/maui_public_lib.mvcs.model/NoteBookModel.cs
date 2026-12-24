using QFApp.Services.HeCai.model;
using QFApp.Services.HeCai.utils;

namespace QFApp.Services.HeCai.mvcs.model;

public class NoteBookModel : BaseViewModel
{
	private static NoteBookModel? instance;

	private string _path = "notebook_options";

	private string input = "";

	public static NoteBookModel Instance
	{
		get
		{
			if (instance == null)
			{
				instance = new NoteBookModel();
			}
			return instance;
		}
	}

	public string Input
	{
		get
		{
			return input;
		}
		set
		{
			if (!(input == value))
			{
				input = value;
				LivePlayerPrefs.SetString(_path, "input", input);
				RaisePropertyChanged("Input");
			}
		}
	}

	public NoteBookModel()
	{
		if (LivePlayerPrefs.HasKey(_path, "input"))
		{
			input = LivePlayerPrefs.GetString(_path, "input");
		}
	}

	/// <summary>
	/// 追加一条保存记录。和原来唯一的区别：记录开头多一行「期号=NNN（YYYY年）」。
	/// 这行是给「特肖标星」用的（HeCaiStarMark.Refresh 按它去开奖库对特肖）；
	/// 算不出当前期（开奖库没数据）就只加空串，记录内容和以前一模一样。
	/// </summary>
	public void Add(string _input)
	{
		string head = "";
		try
		{
			head = HeCaiStarMark.PeriodHeader();
		}
		catch
		{
			head = "";
		}
		string body = (_input ?? "");
		if (head.Length > 0) body = head + "\r\n" + body;
		Input = (Input + "\r\n\r\n" + body + "\r\n" + HeCaiStarMark.Sep).TrimStart();
	}

	public void Save()
	{
		LivePlayerPrefs.Save();
	}
}
