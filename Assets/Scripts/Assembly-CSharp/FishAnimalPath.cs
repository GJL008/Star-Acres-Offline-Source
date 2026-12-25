using System;
using UnityEngine;

public class FishAnimalPath : MonoBehaviour
{
	[SerializeField]
	public Vector3[] paths;

	[SerializeField]
	private float amplitude;

	[HideInInspector]
	public Vector3[] innerPaths;

	[HideInInspector]
	public float pathLength;

	[HideInInspector]
	public Vector3[] fromCenter;

	public Vector3[] GetPath(float moveLength)
	{
		int num = Mathf.CeilToInt(moveLength / pathLength + 0.2f);
		Vector3[] array = new Vector3[paths.Length * num];
		int num2 = UnityEngine.Random.Range(0, paths.Length);
		for (int i = 0; i < array.Length; i++)
		{
			int num3 = (i + num2) % paths.Length;
			array[i] = _GetPoint(num3) + fromCenter[num3] * UnityEngine.Random.Range(0f - amplitude, amplitude);
		}
		if (UnityEngine.Random.Range(0, 2) < 1)
		{
			Array.Reverse(array);
		}
		return array;
	}

	private Vector3 _GetPoint(int i)
	{
		return innerPaths[i];
	}

	private Vector3 _FromCenter(int i)
	{
		return fromCenter[i];
	}
}
