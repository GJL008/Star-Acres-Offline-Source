using UnityEngine;

public class Bezier3
{
	private Vector3 a;

	private Vector3 x;

	private Vector3 y;

	private Vector3 z;

	public Bezier3(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
	{
		this.a = a;
		x = -3f * a + 3f * b;
		y = 3f * a - 6f * b + 3f * c;
		z = -a + 3f * b - 3f * c + d;
	}

	public Vector3 GetPointAtTime(float t)
	{
		return a + (x + (y + z * t) * t) * t;
	}
}
