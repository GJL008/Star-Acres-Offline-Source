using System;
using UnityEngine;

public class FishListParam : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		public int Id;

		public ItemList Name;

		public int X_Scale;

		public int Y_Scale;

		public int ImageScale;

		public int Exp;

		public ItemList[] ChangeItem;

		public int MinSize;

		public int MaxSize;

		public FishRare Rare;

		public float[] MedalValues;

		public string MoveType;

		public string[] FightTypes;

		public BaitName[] Bait;

		public float MinSpeed;

		public float MaxSpeed;

		public float GaugeDec;

		public float TapA;

		public float TapB;

		public float TapC;

		public float TapBad;

		public float VisionDegree;

		public FishingAchievementType Achieve1;

		public string Achieve1Value;

		public FishingAchievementType Achieve2;

		public string Achieve2Value;

		public FishingAchievementType Achieve3;

		public string Achieve3Value;

		public float DictionarySizeRate;
	}

	[SerializeField]
	private InnerClass[] m_Param;

	public InnerClass[] Param
	{
		get
		{
			return m_Param;
		}
	}

	public InnerClass GetRandomFish
	{
		get
		{
			return m_Param[UnityEngine.Random.Range(0, m_Param.Length)];
		}
	}

	public static bool IsSuperRare(ItemList name)
	{
		if (name == ItemList.FISHFISHGOLD1 || name == ItemList.FISHFISHGOLD2)
		{
			return true;
		}
		return false;
	}
}
