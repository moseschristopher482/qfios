namespace QFApp.Services.HeCai.model;

public class _SelectModelBase : BaseViewModel
{
	protected bool selected = true;

	private bool isKillCode;

	private bool isOutCode;

	public virtual bool Selected
	{
		get
		{
			if (isKillCode)
			{
				return false;
			}
			if (isOutCode)
			{
				return true;
			}
			return selected;
		}
		set
		{
			setSelected(value);
		}
	}

	public bool IsKillCode
	{
		get
		{
			return isKillCode;
		}
		set
		{
			if (isKillCode != value)
			{
				isKillCode = value;
				if (isKillCode)
				{
					isOutCode = !isKillCode;
					selected = false;
				}
				RaisePropertyChanged("IsKillCode");
				RaisePropertyChanged("Selected");
			}
		}
	}

	public bool IsOutCode
	{
		get
		{
			return isOutCode;
		}
		set
		{
			if (isOutCode != value)
			{
				isOutCode = value;
				if (isOutCode)
				{
					isKillCode = !isOutCode;
					selected = true;
				}
				RaisePropertyChanged("IsOutCode");
				RaisePropertyChanged("Selected");
			}
		}
	}

	public void ResetAll()
	{
		selected = false;
		isKillCode = false;
		isOutCode = false;
		RaisePropertyChanged("IsKillCode");
		RaisePropertyChanged("IsOutCode");
		RaisePropertyChanged("Selected");
	}

	public virtual void Inverse()
	{
		Selected = !Selected;
	}

	protected virtual void setSelected(bool val)
	{
		if (selected != val)
		{
			selected = val;
			RaisePropertyChanged("Selected");
		}
	}
}
