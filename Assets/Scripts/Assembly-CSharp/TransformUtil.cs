using System.Collections.Generic;
using UnityEngine;

public static class TransformUtil
{
	public static List<Transform> FindChildRecursive(Transform target)
	{
		List<Transform> list = new List<Transform>();
		if (target.childCount != 0)
		{
			for (int i = 0; i < target.childCount; i++)
			{
				Transform child = target.GetChild(i);
				list.Add(child);
				foreach (Transform item in FindChildRecursive(child))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}
}
