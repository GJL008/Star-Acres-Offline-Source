using System;

public interface EL_IDMapValue<T_ID> where T_ID : IComparable
{
	T_ID GetID();
}
