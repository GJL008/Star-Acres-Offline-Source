using System.Collections.Generic;

public static class ArrayBoundUtility
{
	public delegate Value GetterDelegate<Obj, Value>(Obj obj);

	public delegate int CompareDelegate<Value>(Value a, Value b);

	public static int LowerBound<T>(this IList<T> array, T value, IComparer<T> compare)
	{
		int num = array.Count;
		int result = num;
		int num2 = 0;
		while (num > 0)
		{
			int num3 = num >> 1;
			int num4 = num2 + num3;
			if (compare.Compare(value, array[num4]) <= 0)
			{
				num = num3;
				result = num4;
			}
			else
			{
				num2 = num4 + 1;
				num = num - num3 - 1;
			}
		}
		return result;
	}

	public static int LowerBound<T>(this IList<T> array, T value)
	{
		return array.LowerBound(value, Comparer<T>.Default);
	}

	public static int LowerBound<Obj, Value>(this IList<Obj> array, Value value, GetterDelegate<Obj, Value> getter, CompareDelegate<Value> compare = null)
	{
		if (compare == null)
		{
			compare = Comparer<Value>.Default.Compare;
		}
		int num = array.Count;
		int result = num;
		int num2 = 0;
		while (num > 0)
		{
			int num3 = num >> 1;
			int num4 = num2 + num3;
			if (compare(value, getter(array[num4])) <= 0)
			{
				num = num3;
				result = num4;
			}
			else
			{
				num2 = num4 + 1;
				num = num - num3 - 1;
			}
		}
		return result;
	}

	public static int UpperBound<T>(this IList<T> array, T value, IComparer<T> compare = null)
	{
		if (compare == null)
		{
			compare = Comparer<T>.Default;
		}
		int num = array.Count;
		int result = num;
		int num2 = 0;
		while (num > 0)
		{
			int num3 = num >> 1;
			int num4 = num2 + num3;
			if (compare.Compare(value, array[num4]) < 0)
			{
				num = num3;
				result = num4;
			}
			else
			{
				num2 = num4 + 1;
				num = num - num3 - 1;
			}
		}
		return result;
	}
}
