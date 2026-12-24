using Microsoft.Maui.Graphics;
using QFApp.Services.HeCai.model;

namespace QFApp.Services.HeCai.mvcs.model.tm_tool;

public class SelectedInfo<T> : _SelectModelBase
{
	private T? value;

	private string label = "";

	private int selectedNum;

	private Color color = Color.FromRgb(218, 162, 32);

	public T? Value
	{
		get
		{
			return value;
		}
		set
		{
			this.value = value;
		}
	}

	public string Label
	{
		get
		{
			return label;
		}
		set
		{
			label = value;
		}
	}

	public int SelectedNum
	{
		get
		{
			return selectedNum;
		}
		set
		{
			if (selectedNum != value)
			{
				selectedNum = value;
				RaisePropertyChanged("SelectedNum");
			}
		}
	}

	public Color Color
	{
		get
		{
			return color;
		}
		set
		{
			color = value;
		}
	}
}
