using System.Collections;
using System.Collections.Generic;
using System.Runtime;

namespace QFApp.Services.HeCai.Concurrent;

public class ConcurrentList<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
{
	private List<T> _list;

	public int Count => _list.Count;

	T IList<T>.this[int index]
	{
		get
		{
			lock (this)
			{
				return _list[index];
			}
		}
		set
		{
			lock (this)
			{
				_list[index] = value;
			}
		}
	}

	public bool IsReadOnly => false;

	[TargetedPatchingOptOut("Performance critical to inline across NGen image boundaries")]
	public ConcurrentList()
	{
		_list = new List<T>();
	}

	public ConcurrentList(IEnumerable<T> collection)
	{
		_list = new List<T>(collection);
	}

	[TargetedPatchingOptOut("Performance critical to inline across NGen image boundaries")]
	public ConcurrentList(int capacity)
	{
		_list = new List<T>(capacity);
	}

	public void CopyTo(T[] array, int index)
	{
		lock (this)
		{
			_list.CopyTo(array, index);
		}
	}

	public void Clear()
	{
		lock (this)
		{
			_list.Clear();
		}
	}

	public bool Contains(T value)
	{
		lock (this)
		{
			return _list.Contains(value);
		}
	}

	public int IndexOf(T value)
	{
		lock (this)
		{
			return _list.IndexOf(value);
		}
	}

	public void Insert(int index, T value)
	{
		lock (this)
		{
			_list.Insert(index, value);
		}
	}

	IEnumerator<T> IEnumerable<T>.GetEnumerator()
	{
		lock (this)
		{
			return _list.GetEnumerator();
		}
	}

	public void Add(T item)
	{
		lock (this)
		{
			_list.Add(item);
		}
	}

	public bool Remove(T item)
	{
		lock (this)
		{
			return _list.Remove(item);
		}
	}

	public void RemoveAt(int index)
	{
		lock (this)
		{
			_list.RemoveAt(index);
		}
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		lock (this)
		{
			return _list.GetEnumerator();
		}
	}
}
