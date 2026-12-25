using System;
using System.Collections.Generic;

public class FisheryResultParam : DataClassBase
{
	[Serializable]
	public class Param : ICloneable
	{
		public int Id;

		public ItemList Name;

		public ItemList FishName;

		public float Rate;

		public int Sea;

		public object Clone()
		{
			return MemberwiseClone();
		}

		public void Copy(Param _param)
		{
			Id = _param.Id;
			Name = _param.Name;
			FishName = _param.FishName;
			Rate = _param.Rate;
			Sea = _param.Sea;
		}
	}

	public Param[] Params;

	private Dictionary<int, Param> paramTable;

	private void _CreateTable()
	{
		paramTable = new Dictionary<int, Param>();
		if (Params != null)
		{
			Param[] array = Params;
			foreach (Param param in array)
			{
				paramTable.Add(param.Id, param);
			}
		}
	}

	private void OnEnable()
	{
		_CreateTable();
	}

	public Param GetParamById(int id)
	{
		if (!paramTable.ContainsKey(id))
		{
			return null;
		}
		return paramTable[id];
	}

	public Dictionary<ItemList, float> GetFishListByName(ItemList name)
	{
		Dictionary<ItemList, float> dictionary = new Dictionary<ItemList, float>();
		Param[] array = Params;
		foreach (Param param in array)
		{
			if (param.Name == name)
			{
				dictionary.Add(param.FishName, param.Rate);
			}
		}
		return dictionary;
	}
}
