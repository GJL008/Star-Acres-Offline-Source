using UnityEngine;

public class CharaTransform
{
	public Vector3 position = Vector3.zero;

	public float rotate;

	public Character.DIRECTION? direction;

	public CharaTransform()
	{
	}

	public CharaTransform(Vector3 p)
	{
		position = p;
	}

	public CharaTransform(Vector3 p, float r)
	{
		position = p;
		rotate = r;
	}

	public CharaTransform(Vector3 p, float r, Character.DIRECTION d)
	{
		position = p;
		rotate = r;
		direction = d;
	}

	public CharaTransform(Vector3 p, Character.DIRECTION d)
	{
		position = p;
		direction = d;
	}
}
