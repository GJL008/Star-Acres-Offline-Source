using System;
using System.Collections.Generic;

public class FishingLevelParam : DataClassBase
{
	[Serializable]
	public class Param
	{
		public int Level;

		public int Exp;

		public string Rank;

		public ItemList[] Present;

		public int[] PresentCount;
	}

	public Param[] Params;

	private Dictionary<int, Param> paramTable;

	private void OnEnable()
	{
		paramTable = new Dictionary<int, Param>();
		if (Params != null)
		{
			Param[] array = Params;
			foreach (Param param in array)
			{
				paramTable.Add(param.Level, param);
			}
		}
	}

	public Param GetParamByLevel(int level)
	{
		if (paramTable.ContainsKey(level))
		{
			return paramTable[level];
		}
		return null;
	}
}
