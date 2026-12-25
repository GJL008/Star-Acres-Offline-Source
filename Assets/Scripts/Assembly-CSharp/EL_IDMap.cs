using System;
using System.Collections.Generic;

public class EL_IDMap<T_ID, T_VALUE> : Dictionary<T_ID, T_VALUE> where T_ID : IComparable where T_VALUE : EL_IDMapValue<T_ID>
{
	private readonly T_ID mInvalidID;

	public EL_IDMap(T_VALUE[] iArray, T_ID iInvalidID)
	{
		mInvalidID = iInvalidID;
		for (int i = 0; i < iArray.Length; i++)
		{
			T_ID iD = iArray[i].GetID();
			if (iD.CompareTo(mInvalidID) != 0 && !ContainsKey(iD))
			{
				Add(iD, iArray[i]);
			}
		}
	}

	public T_VALUE Get(T_ID iID)
	{
		T_VALUE value;
		if (!TryGetValue(iID, out value))
		{
			return default(T_VALUE);
		}
		return value;
	}
}
