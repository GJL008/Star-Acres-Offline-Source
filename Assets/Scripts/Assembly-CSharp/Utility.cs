using System;
using System.Diagnostics;

public static class Utility
{
	[Conditional("UNITY_EDITOR")]
	public static void AssertArgument(bool e)
	{
		if (Property.release || e)
		{
			return;
		}
		throw new ArgumentException();
	}

	[Conditional("UNITY_EDITOR")]
	public static void Assert(bool e)
	{
		if (Property.release || e)
		{
			return;
		}
		throw new Exception();
	}

	[Conditional("UNITY_EDITOR")]
	public static void Assert(bool e, string msg)
	{
		if (Property.release || e)
		{
			return;
		}
		throw new Exception(msg);
	}
}
