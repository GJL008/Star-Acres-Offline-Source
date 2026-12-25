using System.Collections.Generic;
using UnityEngine;

public static class AccessoryUtil
{
	private static AmuseBuildingManager m_TargetAmuse;

	private static ObjectManager m_TargetAmuseObjectManager;

	public static int BEGIN_ITEM_ID = 1434;

	public static List<string> ToGearNames(WearAccessoryInfo accessoriesList)
	{
		List<string> list = new List<string>();
		foreach (Accessory accessory in accessoriesList.AccessoryList)
		{
			list.Add(accessory.name.ToString().Replace("CL", string.Empty));
		}
		return list;
	}

	public static bool IsNamePlateEnable()
	{
		if (m_TargetAmuse == null)
		{
			Transform transform = GameController.sInstance.AmuseBox.transform.Find(ItemList.ACCESSORYSHOP.ToString());
			if (transform != null)
			{
				m_TargetAmuse = transform.GetComponent<AmuseBuildingManager>();
				m_TargetAmuseObjectManager = transform.GetComponent<ObjectManager>();
			}
		}
		if (m_TargetAmuse != null && m_TargetAmuseObjectManager != null && m_TargetAmuseObjectManager.IsFixed() && !m_TargetAmuse.IsBuilding && !m_TargetAmuse.HasBuildingCompletion)
		{
			return true;
		}
		return false;
	}

	public static bool IsNamePlateEnableState(CharacterState state)
	{
		if (IsNamePlateEnable())
		{
			switch (state)
			{
			case CharacterState.Walk:
			case CharacterState.Glad:
			case CharacterState.Sleep:
			case CharacterState.Focus:
				return true;
			}
		}
		return false;
	}

	public static bool IsAccessoryShopEnableState(CharacterState state)
	{
		switch (state)
		{
		case CharacterState.Walk:
		case CharacterState.Glad:
		case CharacterState.Sleep:
		case CharacterState.Focus:
			return true;
		default:
			return false;
		}
	}

	public static WearAccessoryInfo GetWearAccessoryInfo(Accessory accessory)
	{
		List<WearAccessoryInfo> list = new List<WearAccessoryInfo>();
		if (AccessoryPartUtil.IsHeadContain(accessory.part))
		{
			list.AddRange(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.Head);
		}
		if (AccessoryPartUtil.IsEyeContain(accessory.part))
		{
			list.AddRange(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.Eye);
		}
		if (AccessoryPartUtil.IsMouthContain(accessory.part))
		{
			list.AddRange(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.Mouth);
		}
		if (AccessoryPartUtil.IsBodyUpContain(accessory.part))
		{
			list.AddRange(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.BodyUp);
		}
		if (AccessoryPartUtil.IsBodyDownContain(accessory.part))
		{
			list.AddRange(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.BodyDown);
		}
		foreach (WearAccessoryInfo item in list)
		{
			if (item.AccessoryDictionary.ContainsKey(accessory.name))
			{
				return item;
			}
		}
		Debug.LogError("Accessory not found " + accessory.name);
		return null;
	}
}
