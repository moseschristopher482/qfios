using System.Collections.ObjectModel;
using System.Linq;

namespace QFApp.Services.HeCai.utils.statics;

public static class ObservableCollectionExtensions
{
	public static ObservableCollection<T> Reverse2<T>(this ObservableCollection<T> collection)
	{
		ObservableCollection<T> observableCollection = new ObservableCollection<T>();
		foreach (T item in collection.Reverse())
		{
			observableCollection.Add(item);
		}
		return observableCollection;
	}
}
