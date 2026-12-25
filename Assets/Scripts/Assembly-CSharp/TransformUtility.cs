using UnityEngine;

public static class TransformUtility
{
	public static void SetLocalXY(this Transform transform, Vector3 xy)
	{
		xy.z = transform.localPosition.z;
		transform.localPosition = xy;
	}
}
