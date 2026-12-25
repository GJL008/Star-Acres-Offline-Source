using System.Collections.Generic;

public class ObjectCacheManager<T> where T : new()
{
	private List<T> list = new List<T>();

	private int free;

	public T Acquire()
	{
		if (free <= 0)
		{
			return new T();
		}
		free--;
		return list[free];
	}

	public void Release(T item)
	{
		free++;
		if (free <= list.Count)
		{
			list[free - 1] = item;
		}
		else
		{
			list.Add(item);
		}
	}

	public int GetCapacity()
	{
		return list.Capacity;
	}

	public int GetFreeObjects()
	{
		return free;
	}
}
