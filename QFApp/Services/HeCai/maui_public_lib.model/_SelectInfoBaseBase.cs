using CommunityToolkit.Mvvm.ComponentModel;

namespace QFApp.Services.HeCai.model;

public class _SelectInfoBaseBase : BaseViewModelV2
{
	protected bool selected = true;

	private string label = "";

	public virtual bool Selected
	{
		get
		{
			return selected;
		}
		set
		{
			if (SetProperty<bool>(ref selected, value, "Selected"))
			{
				setSelected(value);
			}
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

	protected virtual void setSelected(bool val)
	{
	}
}
