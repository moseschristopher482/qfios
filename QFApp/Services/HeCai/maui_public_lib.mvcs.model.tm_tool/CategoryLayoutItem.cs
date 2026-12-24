using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.model;

namespace QFApp.Services.HeCai.mvcs.model.tm_tool;

public class CategoryLayoutItem : BaseViewModelV2
{
	private int _maxColumns = 1;

	public bool _show = true;

	public int Column { get; set; }

	public bool Show
	{
		get
		{
			return _show;
		}
		set
		{
			SetProperty<bool>(ref _show, value, "Show");
		}
	}

	public int MaxColumns
	{
		get
		{
			return _maxColumns;
		}
		set
		{
			SetProperty<int>(ref _maxColumns, value, "MaxColumns");
		}
	}

	public ObservableCollection<CategorySelectedInfo> Categorys { get; set; } = new ObservableCollection<CategorySelectedInfo>();
}
