using System;
using System.Collections.Generic;

public class FisheryBoatParam : DataClassBase
{
	[Serializable]
	public class Param : ICloneable
	{
		public ItemList Name;

		public int UnlockFishingLevel;

		public int MaxUseCount;

		public int RepairTime;

		public int MinResultCount;

		public int MaxResultCount;

		public int Rich1;

		public int Rich2;

		public int Rich3;

		public object Clone()
		{
			return MemberwiseClone();
		}

		public void Copy(Param _param)
		{
			Name = _param.Name;
			UnlockFishingLevel = _param.UnlockFishingLevel;
			MaxUseCount = _param.MaxUseCount;
			RepairTime = _param.RepairTime;
			MinResultCount = _param.MinResultCount;
			MaxResultCount = _param.MaxResultCount;
			Rich1 = _param.Rich1;
			Rich2 = _param.Rich2;
			Rich3 = _param.Rich3;
		}
	}

	public Param[] Params;

	private Dictionary<ItemList, Param> paramTable;

	private void _CreateTable()
	{
		paramTable = new Dictionary<ItemList, Param>();
		if (Params != null)
		{
			Param[] array = Params;
			foreach (Param param in array)
			{
				paramTable.Add(param.Name, param);
			}
		}
	}

	private void OnEnable()
	{
		_CreateTable();
	}

	public Param GetParamByName(ItemList name)
	{
		if (!paramTable.ContainsKey(name))
		{
			return null;
		}
		return paramTable[name];
	}
}
