namespace QFApp.Services.HeCai.mvcs.model;

public class Ball : SelectBallBasse
{
	private int col;

	private int row;

	private bool selectedManual = true;

	private int compontNBum;

	public int Col
	{
		get
		{
			return col;
		}
		set
		{
			col = value;
		}
	}

	public int Row
	{
		get
		{
			return row;
		}
		set
		{
			row = value;
		}
	}

	public bool SelectedManual
	{
		get
		{
			return selectedManual;
		}
		set
		{
			if (selectedManual != value)
			{
				selectedManual = value;
				RaisePropertyChanged("SelectedManual");
			}
		}
	}

	public int CompontNBum
	{
		get
		{
			return compontNBum;
		}
		set
		{
			if (compontNBum != value)
			{
				compontNBum = value;
				RaisePropertyChanged("CompontNBum");
			}
		}
	}

	public override void Inverse()
	{
		base.Inverse();
		SelectedManual = !SelectedManual;
	}
}
