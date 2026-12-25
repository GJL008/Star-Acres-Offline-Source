using System.Collections.Generic;
using UnityEngine;

public static class TutorialUtility
{
	public static Transform GetChickenCoop()
	{
		Transform transform = GameController.sInstance.m_ChickenCoopBox.transform;
		return transform.Find("CHICKENCOOP");
	}

	public static Transform[] GetChickensInCoop()
	{
		Transform chickenCoop = GetChickenCoop();
		List<Transform> list = new List<Transform>();
		foreach (Transform item in chickenCoop.Find("GameObject"))
		{
			if (item.name == "CHICKEN" && item.gameObject.activeSelf)
			{
				list.Add(item);
			}
		}
		return list.ToArray();
	}

	public static Transform GetApiary()
	{
		Transform transform = GameController.sInstance.m_ApiaryBox.transform;
		return transform.Find("APIARY");
	}

	public static Transform[] GetBee()
	{
		Transform apiary = GetApiary();
		List<Transform> list = new List<Transform>();
		if (apiary != null)
		{
			foreach (Transform item in apiary.Find("GameObject"))
			{
				if (item.name == "BEE" && item.gameObject.activeSelf)
				{
					list.Add(item);
				}
			}
		}
		return list.ToArray();
	}

	public static FieldManager GetFieldByID(int id)
	{
		Transform transform = GameController.sInstance.m_FieldBox.transform;
		foreach (Transform item in transform)
		{
			FieldManager component = item.GetComponent<FieldManager>();
			if (component != null && component.m_FieldId == id)
			{
				return component;
			}
		}
		return null;
	}

	public static FieldManager[] GetFieldsByID(int[] idArray)
	{
		FieldManager[] array = new FieldManager[idArray.Length];
		Transform transform = GameController.sInstance.m_FieldBox.transform;
		foreach (Transform item in transform)
		{
			FieldManager component = item.GetComponent<FieldManager>();
			if (component == null)
			{
				continue;
			}
			for (int i = 0; i < idArray.Length; i++)
			{
				if (component.m_FieldId == idArray[i])
				{
					array[i] = component;
				}
			}
		}
		return array;
	}

	public static TreeManager[] GetBananaTrees()
	{
		List<TreeManager> list = new List<TreeManager>();
		TreeManager[] componentsInChildren = GameController.sInstance.m_ValuableTreeBox.transform.GetComponentsInChildren<TreeManager>();
		foreach (TreeManager treeManager in componentsInChildren)
		{
			if (treeManager.name == "BANANATREE")
			{
				list.Add(treeManager);
			}
		}
		return list.ToArray();
	}

	public static bool IsAdjustShop(Transform cat)
	{
		OrderShopCharaManager component = cat.GetComponent<OrderShopCharaManager>();
		if (component != null && component.m_CharaState == OrderShopCharaManager.State.WAITSHOP)
		{
			return true;
		}
		Vector3 position = ShopLineManager.sInstance.m_Mat.transform.position;
		return ((Vector2)(cat.position - position)).sqrMagnitude < 0.01f;
	}

	private static bool TreeStateLess(TreeManager.TreeState a, TreeManager.TreeState b)
	{
		if (a == b)
		{
			return false;
		}
		if (a == TreeManager.TreeState.WAIT)
		{
			return true;
		}
		if (b == TreeManager.TreeState.WAIT)
		{
			return false;
		}
		return a < b;
	}

	public static TreeManager GetMostGrowthBananaTree()
	{
		TreeManager[] bananaTrees = GetBananaTrees();
		if (bananaTrees == null || bananaTrees.Length == 0)
		{
			return null;
		}
		TreeManager treeManager = bananaTrees[0];
		for (int i = 1; i < bananaTrees.Length; i++)
		{
			TreeManager treeManager2 = bananaTrees[i];
			if (treeManager.m_HarvestCount < treeManager2.m_HarvestCount || (treeManager.m_HarvestCount == treeManager2.m_HarvestCount && TreeStateLess(treeManager.m_State, treeManager2.m_State)))
			{
				treeManager = treeManager2;
			}
		}
		return treeManager;
	}

	public static Transform GetBakery()
	{
		return GameController.GetFacilityTransform("BAKERY");
	}

	public static Transform GetItemOnShop(string name)
	{
		if (ShopDialog.sInstance == null)
		{
			Debug.LogError("ShopDialog is null.");
		}
		else
		{
			GameObject scrollObj = ShopDialog.sInstance.m_ScrollObj;
			foreach (Transform item in scrollObj.transform)
			{
				foreach (Transform item2 in item.transform)
				{
					if (item2.name == name)
					{
						return item2;
					}
				}
			}
		}
		return null;
	}

	public static Vector3 GetPositionByMapID(int mapid)
	{
		return MapController.m_MapGrid[mapid].m_MapPoint;
	}

	public static bool GetIsExtends(int mapid)
	{
		return MapController.m_MapGrid[mapid].m_IsExtended;
	}

	public static Transform GetShopOrderItem()
	{
		ShopOrderDialog shopOrderDialog = ShopOrderManager.sInstance.GetShopOrderDialog();
		return shopOrderDialog.m_ShopItemCount[0].transform;
	}

	public static Transform GetFacilityItem(string name)
	{
		ProcessingFacilityUI2 sInstance = ProcessingFacilityUI2.sInstance;
		return sInstance.m_FrontPage.transform.Find(name);
	}

	private static bool _IsTutorialRock(ObjectManager obj)
	{
		int mapId = obj.m_MapId;
		if (!GetIsExtends(mapId))
		{
			return false;
		}
		if (obj.m_MapId != 229)
		{
			return false;
		}
		if (MapController.m_MapGrid[mapId].m_ObjectType != 38)
		{
			return false;
		}
		return true;
	}

	public static Transform GetRock()
	{
		foreach (Transform item in GameController.sInstance.m_RockBox.transform)
		{
			ObjectManager component = item.GetComponent<ObjectManager>();
			if (!_IsTutorialRock(component) || !item.gameObject.activeSelf || !(item.name == "ROCK"))
			{
				continue;
			}
			return item;
		}
		return null;
	}

	private static bool _IsTutorialTree(ObjectManager obj)
	{
		int mapId = obj.m_MapId;
		if (!GetIsExtends(mapId))
		{
			return false;
		}
		if (obj.m_MapId != 226)
		{
			return false;
		}
		if (MapController.m_MapGrid[mapId].m_ObjectType != 40)
		{
			return false;
		}
		return true;
	}

	public static Transform GetTree()
	{
		foreach (Transform item in GameController.sInstance.m_TreeBox.transform)
		{
			ObjectManager component = item.GetComponent<ObjectManager>();
			if (!_IsTutorialTree(component) || !item.gameObject.activeSelf || !(item.name == "TREE1"))
			{
				continue;
			}
			return item;
		}
		return null;
	}

	public static Transform GetCatBalloon()
	{
		return GameController.sInstance.m_Game.transform.Find("CatBalloon(Clone)");
	}

	public static bool IsOpeningShopDialog()
	{
		return Singleton<DialogManager>.I.ForefrontPanel != null && Singleton<DialogManager>.I.ForefrontPanel.gameObject.activeSelf && Singleton<DialogManager>.I.ForefrontPanel.name == "DialogShopOrder";
	}
}
