using UnityEngine;

public class Bezier2
{
	private Vector3 a;

	private Vector3 x;

	private Vector3 y;

	public Bezier2(Vector3 a, Vector3 b, Vector3 c)
	{
		this.a = a;
		x = -a - a + b + b;
		y = a - b - b + c;
	}

	public Vector3 GetPointAtTime(float t)
	{
		return a + (x + y * t) * t;
	}

	public float GetLength()
	{
		float num = 0f;
		Vector3 vector = Vector3.zero;
		float num2 = 1f / 32f;
		for (float num3 = num2; num3 <= 1f; num3 += num2)
		{
			Vector3 vector2 = (x + y * num3) * num3;
			num += Mathf.Sqrt((vector2 - vector).magnitude);
			vector = vector2;
		}
		return num;
	}
}
