using System;
using System.Collections.Generic;

public class FishFightParam : DataClassBase
{
	[Serializable]
	public class Param : ICloneable
	{
		public string Name;

		public int[] Ratio;

		public int SumRatio;

		public float QuickTurnFreq;

		public float MinSpeedOffset;

		public float MoveRadiusScale;

		public float DodgeCenter;

		public object Clone()
		{
			Param param = (Param)MemberwiseClone();
			param.Ratio = (int[])param.Ratio.Clone();
			return param;
		}
	}

	public Param[] Params;

	private Dictionary<string, Param> paramTable;

	private void OnEnable()
	{
		paramTable = new Dictionary<string, Param>();
		if (Params != null)
		{
			Param[] array = Params;
			foreach (Param param in array)
			{
				paramTable.Add(param.Name, param);
			}
		}
	}

	public Param GetParamByName(string name)
	{
		return paramTable[name];
	}
}
