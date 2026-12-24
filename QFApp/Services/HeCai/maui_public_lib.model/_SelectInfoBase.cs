using CommunityToolkit.Mvvm.ComponentModel;

namespace QFApp.Services.HeCai.model;

public class _SelectInfoBase<T> : _SelectInfoBaseBase
{
	private T? _value;

	public T? Value
	{
		get
		{
			return _value;
		}
		set
		{
			SetProperty<T>(ref _value, value, "Value");
		}
	}
}
