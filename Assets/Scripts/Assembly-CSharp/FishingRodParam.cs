using System;
using System.Collections.Generic;

public class FishingRodParam : DataClassBase
{
	[Serializable]
	public class Param : ICloneable
	{
		public ItemList Name;

		public int UnlockFishingLevel;

		public int MaxCount;

		public int RepairTime;

		public int[] Ratio;

		public float MinSpeedOffset;

		public float MoveRadiusScale;

		public float DodgeCenter;

		public float GaugeDec;

		public float TapA;

		public float TapB;

		public float TapC;

		public float TapBad;

		public int TextAttack;

		public int TextDeffence;

		public int TextSpeed;

		public float MinSpeed;

		public float MaxSpeed;

		public string FloatImageKey;

		public string WaterImageKey;

		public string BreakImageKey;

		public object Clone()
		{
			return MemberwiseClone();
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
