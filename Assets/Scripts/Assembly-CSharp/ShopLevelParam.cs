using UnityEngine;

public class ShopLevelParam : DataClassBase
{
	[SerializeField]
	private int[] NeedExperience;

	public int GetNeedLevelUpExperience(int level)
	{
		return NeedExperience[level];
	}

	public int GetLimitLevel()
	{
		return NeedExperience.Length - 1;
	}
}
