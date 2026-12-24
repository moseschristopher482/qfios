using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using QFApp.Services.HeCai.mvcs.model;

namespace QFApp.Services.HeCai.model;

public class BaseViewModel : ObservableValidator, INotifyPropertyChanged
{
	public event PropertyChangedEventHandler? PropertyChanged;

	protected string formatHttpUrl(string url)
	{
		if (string.IsNullOrEmpty(url))
		{
			return "";
		}
		if (url.IndexOf("http://") == 0 || url.IndexOf("https://") == 0)
		{
			return url;
		}
		return DefaultData.DownServiceUrl + url;
	}

	public virtual void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}
}
