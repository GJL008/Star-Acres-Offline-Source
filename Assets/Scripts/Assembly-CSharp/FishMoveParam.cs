using System;
using System.Collections.Generic;

public class FishMoveParam : DataClassBase
{
	[Serializable]
	public class Param : ICloneable
	{
		public string Name;

		public float MinSpeed;

		public float MaxSpeed;

		public float MinMoveInterval;

		public float MaxMoveInterval;

		public float MinMoveLength;

		public float MaxMoveLength;

		public float RotateLimit;

		public float RotateLimitTimeParam;

		public float Vision;

		public object Clone()
		{
			return MemberwiseClone();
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
