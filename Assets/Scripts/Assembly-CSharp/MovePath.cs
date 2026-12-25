using UnityEngine;

public class MovePath
{
	public class Point
	{
		public Vector3 position;

		public Type type;

		public Point(Vector3 p, Type t)
		{
			position = p;
			type = t;
		}
	}

	public enum Type
	{
		Walk = 0,
		Running = 1,
		Jump = 2
	}

	public Point[] points;
}
