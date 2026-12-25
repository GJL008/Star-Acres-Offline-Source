using System;
using System.Collections.Generic;
using UnityEngine;

public static class Util
{
	public static Vector3 GetNearPoint(Vector3 p, IList<Vector3> points)
	{
		return points[GetNearPointIndex(p, points)];
	}

	public static int GetNearPointIndex(Vector3 p, IList<Vector3> points)
	{
		int result = 0;
		float num = (points[0] - p).sqrMagnitude;
		for (int i = 1; i < points.Count; i++)
		{
			float sqrMagnitude = (points[i] - p).sqrMagnitude;
			if (!(num <= sqrMagnitude))
			{
				result = i;
				num = sqrMagnitude;
			}
		}
		return result;
	}

	public static int Lottery(int[] ratios)
	{
		int num = 0;
		foreach (int num2 in ratios)
		{
			num += num2;
		}
		if (num == 0)
		{
			return UnityEngine.Random.Range(0, ratios.Length);
		}
		int num3 = UnityEngine.Random.Range(0, num);
		for (int j = 0; j < ratios.Length; j++)
		{
			if (num3 < ratios[j])
			{
				return j;
			}
			num3 -= ratios[j];
		}
		return 0;
	}

	public static int Lottery<T>(T[] ratioArray, Func<T, int> getter)
	{
		int[] array = new int[ratioArray.Length];
		for (int i = 0; i < ratioArray.Length; i++)
		{
			array[i] = getter(ratioArray[i]);
		}
		return Lottery(array);
	}

	public static T SelectRandom<T>(params T[] args)
	{
		return args.RandomElement();
	}

	public static bool RandomBool()
	{
		return UnityEngine.Random.Range(0, 2) == 0;
	}

	public static Vector3 OnCirclePointXZ(float angle, float radius = 1f)
	{
		return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * radius;
	}

	public static void Swap<T>(ref T a, ref T b)
	{
		T val = a;
		a = b;
		b = val;
	}

	public static bool Percent(int p)
	{
		return UnityEngine.Random.Range(0, 100) < p;
	}
}
