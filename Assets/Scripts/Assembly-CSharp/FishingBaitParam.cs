using System;

public class FishingBaitParam : DataClassBase
{
	[Serializable]
	public class Param
	{
		public BaitName Name;

		public int UnlockLevel;

		public int Coin;

		public int Ruby;

		public int Time;

		public int Summon;

		public int[] Ratio;

		public int SumRatio;
	}

	public Param[] Params;

	public Param GetParamByName(string name)
	{
		BaitName baitName;
		try
		{
			baitName = (BaitName)(int)Enum.Parse(typeof(BaitName), name);
		}
		catch (Exception)
		{
			return null;
		}
		Param[] array = Params;
		foreach (Param param in array)
		{
			if (param.Name == baitName)
			{
				return param;
			}
		}
		return null;
	}

	public ItemList GetItemList(BaitName name)
	{
		try
		{
			return (ItemList)(int)Enum.Parse(typeof(ItemList), name.ToString());
		}
		catch (Exception)
		{
			return ItemList.NONE;
		}
	}
}
