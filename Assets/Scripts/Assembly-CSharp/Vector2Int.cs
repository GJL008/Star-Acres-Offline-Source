using System;
using UnityEngine;

[Serializable]
public struct Vector2Int
{
	public int x;

	public int y;

	public static readonly Vector2Int down = new Vector2Int(0, -1);

	public static readonly Vector2Int left = new Vector2Int(-1, 0);

	public static readonly Vector2Int one = new Vector2Int(1, 1);

	public static readonly Vector2Int right = new Vector2Int(1, 0);

	public static readonly Vector2Int up = new Vector2Int(0, 1);

	public static readonly Vector2Int zero = new Vector2Int(0, 0);

	public int this[int i]
	{
		get
		{
			switch (i)
			{
			case 0:
				return x;
			case 1:
				return y;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		set
		{
			switch (i)
			{
			case 0:
				x = value;
				break;
			case 1:
				y = value;
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
	}

	public Vector2Int(int x_, int y_)
	{
		x = x_;
		y = y_;
	}

	public static int Cross(Vector2Int lhs, Vector2Int rhs)
	{
		return lhs.x * rhs.y - lhs.y * rhs.x;
	}

	public static int Dot(Vector2Int lhs, Vector2Int rhs)
	{
		return lhs.x * rhs.x + lhs.y * rhs.y;
	}

	public override bool Equals(object other)
	{
		if (!(other is Vector2Int))
		{
			return false;
		}
		Vector2Int vector2Int = (Vector2Int)other;
		return vector2Int == this;
	}

	public override int GetHashCode()
	{
		return x.GetHashCode() ^ (y.GetHashCode() << 2);
	}

	public void Scale(Vector2Int scale)
	{
		x *= scale.x;
		y *= scale.y;
	}

	public void Set(int new_x, int new_y)
	{
		x = new_x;
		y = new_y;
	}

	public string ToString(string format)
	{
		return string.Format("({0}, {1})", new object[2]
		{
			x.ToString(format),
			y.ToString(format)
		});
	}

	public override string ToString()
	{
		return string.Format("({0}, {1})", new object[2] { x, y });
	}

	public static Vector2Int operator +(Vector2Int a, Vector2Int b)
	{
		return new Vector2Int(a.x + b.x, a.y + b.y);
	}

	public static Vector2Int operator /(Vector2Int a, int d)
	{
		return new Vector2Int(a.x / d, a.y / d);
	}

	public static bool operator ==(Vector2Int lhs, Vector2Int rhs)
	{
		return lhs.x == rhs.x && lhs.y == rhs.y;
	}

	public static bool operator !=(Vector2Int lhs, Vector2Int rhs)
	{
		return !(lhs == rhs);
	}

	public static Vector2Int operator *(int d, Vector2Int a)
	{
		return new Vector2Int(a.x * d, a.y * d);
	}

	public static Vector2Int operator *(Vector2Int a, int d)
	{
		return new Vector2Int(a.x * d, a.y * d);
	}

	public static Vector2Int operator -(Vector2Int a, Vector2Int b)
	{
		return new Vector2Int(a.x - b.x, a.y - b.y);
	}

	public static Vector2Int operator -(Vector2Int a)
	{
		return new Vector2Int(-a.x, -a.y);
	}

	public static explicit operator Vector2(Vector2Int v)
	{
		return new Vector2(v.x, v.y);
	}

	public static explicit operator Vector2Int(Vector2 v)
	{
		return new Vector2Int((int)v.x, (int)v.y);
	}
}
