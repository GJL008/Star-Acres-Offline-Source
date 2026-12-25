using System.Collections.Generic;
using UnityEngine;

public static class ArrayUtility_
{
	public static void Shuffle<T>(this IList<T> list)
	{
		int count = list.Count;
		for (int i = 0; i < count - 1; i++)
		{
			int index = Random.Range(i, count);
			T value = list[i];
			list[i] = list[index];
			list[index] = value;
		}
	}

	public static T RandomElement<T>(this IList<T> list)
	{
		return list[Random.Range(0, list.Count)];
	}
}
