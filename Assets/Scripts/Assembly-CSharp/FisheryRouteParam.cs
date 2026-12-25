using System;
using System.Collections.Generic;

public class FisheryRouteParam : DataClassBase
{
	[Serializable]
	public class Param : ICloneable
	{
		public int Id;

		public ItemList Name;

		public ItemList BoatName;

		public int NeedPeople;

		public int FisheryTime;

		public object Clone()
		{
			return MemberwiseClone();
		}

		public void Copy(Param _param)
		{
			Id = _param.Id;
			Name = _param.Name;
			BoatName = _param.BoatName;
			NeedPeople = _param.NeedPeople;
			FisheryTime = _param.FisheryTime;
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

	public Param GetParamByRoutAndBoatName(ItemList routeName, ItemList boatName)
	{
		Param[] array = Params;
		foreach (Param param in array)
		{
			if (param.Name == routeName && param.BoatName == boatName)
			{
				return param;
			}
		}
		return null;
	}
}
