using System;
using System.Collections.Generic;

public static class APIModelErrorDefinition
{
	private static Dictionary<Type, Predicate<ErrorCode>> errorDefinitionDictionary = new Dictionary<Type, Predicate<ErrorCode>>();

	public static bool IsKnownError(Type t, ErrorCode errorCode)
	{
		if (!errorDefinitionDictionary.ContainsKey(t))
		{
			return false;
		}
		return CommonErrorDefinition(errorCode) || errorDefinitionDictionary[t](errorCode);
	}

	private static bool CommonErrorDefinition(ErrorCode errorCode)
	{
		if (errorCode == ErrorCode.ERR_UNKNOWN)
		{
			return true;
		}
		return false;
	}

	public static bool IsHarmlessError(ErrorCode errorCode)
	{
		return false;
	}
}
