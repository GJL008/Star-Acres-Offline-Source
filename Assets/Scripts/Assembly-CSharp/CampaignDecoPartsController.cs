using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CampaignDecoPartsController : MonoBehaviour
{
	private static HashSet<ItemList> newYearDecoPartsTable;

	private static HashSet<ItemList> newYearDecoPartsLeftTable;

	private static HashSet<ItemList> snoopyDecoPartsTable;

	private static HashSet<ItemList> funassyiDecopartsTable;

	private static HashSet<ItemList> m_EnableCampaingDecoparts;

	public static HashSet<ItemList> SnoopyDecoPartsTable
	{
		get
		{
			return snoopyDecoPartsTable;
		}
	}

	public static HashSet<ItemList> FunassyiDecoPartsTable
	{
		get
		{
			return funassyiDecopartsTable;
		}
	}

	public static HashSet<ItemList> CampaingDecoPartsTable
	{
		get
		{
			return m_EnableCampaingDecoparts;
		}
	}

	static CampaignDecoPartsController()
	{
		newYearDecoPartsTable = new HashSet<ItemList>();
		newYearDecoPartsLeftTable = new HashSet<ItemList>();
		snoopyDecoPartsTable = new HashSet<ItemList>();
		funassyiDecopartsTable = new HashSet<ItemList>();
		m_EnableCampaingDecoparts = new HashSet<ItemList>();
		newYearDecoPartsTable.Add(ItemList.FUJISAN);
		newYearDecoPartsTable.Add(ItemList.SHRINE);
		newYearDecoPartsTable.Add(ItemList.TURRET2);
		newYearDecoPartsTable.Add(ItemList.KADOMATSU);
		newYearDecoPartsTable.Add(ItemList.STUFFEDSHEEP);
		newYearDecoPartsTable.Add(ItemList.MORTARANDMALLET2);
		newYearDecoPartsTable.Add(ItemList.REDANDWHITECURTAIN);
		newYearDecoPartsTable.Add(ItemList.KOTATSU);
		newYearDecoPartsTable.Add(ItemList.TATAMI);
		newYearDecoPartsTable.Add(ItemList.TATAMI2);
		newYearDecoPartsTable.Add(ItemList.ROUNDRICECAKE);
		newYearDecoPartsLeftTable.Add(ItemList.FUJISAN);
		newYearDecoPartsLeftTable.Add(ItemList.TATAMI);
		newYearDecoPartsLeftTable.Add(ItemList.TATAMI2);
	}

	public static void NewYearDecoPartsToSeason()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		foreach (ItemList item in newYearDecoPartsLeftTable)
		{
			itemList.Param[(int)item].ShopType = ShopType.SEASON;
		}
	}

	public static void NewYearDecoPartsToNonSeason()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		foreach (ItemList item in newYearDecoPartsTable)
		{
			itemList.Param[(int)item].ShopType = ShopType.NONSEASON;
		}
	}

	public static void SnoopyDecoPartsToSeason()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		foreach (ItemList item in snoopyDecoPartsTable)
		{
			itemList.Param[(int)item].ShopType = ShopType.SEASON;
		}
	}

	public static void SnoopyDecoPartsToNonSeason()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		foreach (ItemList item in snoopyDecoPartsTable)
		{
			itemList.Param[(int)item].ShopType = ShopType.NONSEASON;
		}
	}

	public static void FunassyiDecoPartsToSeason()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		foreach (ItemList item in funassyiDecopartsTable)
		{
			itemList.Param[(int)item].ShopType = ShopType.SEASON;
		}
	}

	public static void FunassyiDecoPartsToNonSeason()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		foreach (ItemList item in funassyiDecopartsTable)
		{
			itemList.Param[(int)item].ShopType = ShopType.NONSEASON;
		}
	}

	public static void ShopDecoPartsUpdate(int itemId, bool isSeason)
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (isSeason)
		{
			itemList.Param[itemId].ShopType = ShopType.SEASON;
		}
		else
		{
			itemList.Param[itemId].ShopType = ShopType.NONSEASON;
		}
	}

	public static void SaveDataCheck()
	{
	}

	public static void CheckSnoopyDecoparts()
	{
		if (EventController.SNOOPY_DECOPARTS_ITEM_LIST == null && snoopyDecoPartsTable.Count == 0)
		{
			return;
		}
		if (EventController.SNOOPY_DECOPARTS_ITEM_LIST != null)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			snoopyDecoPartsTable = new HashSet<ItemList>();
			CampaignDecoPartsModel model;
			foreach (CampaignDecoPartsModel item in EventController.SNOOPY_DECOPARTS_ITEM_LIST)
			{
				model = item;
				foreach (ItemList item2 in from c in itemList.Param
					where c.ObjectId == model.id
					select c.ObjectName)
				{
					Debug.Log("item:" + item2);
					snoopyDecoPartsTable.Add(item2);
				}
			}
		}
		Debug.Log("EventController.IS_ACTIVE_SNOOPY_DECOPARTS:" + EventController.IS_ACTIVE_SNOOPY_DECOPARTS);
		if (EventController.IS_ACTIVE_SNOOPY_DECOPARTS)
		{
			SnoopyDecoPartsToSeason();
		}
		else
		{
			SnoopyDecoPartsToNonSeason();
		}
	}

	public static void CheckFunassyiDecoparts()
	{
		if (EventController.FUNASSYI_DECOPARTS_ITEM_LIST == null && funassyiDecopartsTable.Count == 0)
		{
			return;
		}
		if (EventController.FUNASSYI_DECOPARTS_ITEM_LIST != null)
		{
			ItemListParam itemList = GameController.sInstance.m_ItemList;
			funassyiDecopartsTable = new HashSet<ItemList>();
			CampaignDecoPartsModel model;
			foreach (CampaignDecoPartsModel item in EventController.FUNASSYI_DECOPARTS_ITEM_LIST)
			{
				model = item;
				foreach (ItemList item2 in from c in itemList.Param
					where c.ObjectId == model.id
					select c.ObjectName)
				{
					Debug.Log("item:" + item2);
					funassyiDecopartsTable.Add(item2);
				}
			}
		}
		if (EventController.IS_ACTIVE_FUNASSYI_DECOPARTS)
		{
			FunassyiDecoPartsToSeason();
		}
		else
		{
			FunassyiDecoPartsToNonSeason();
		}
	}

	public static void UpdateShopTypeCampaingDecoparts()
	{
		if (EventController.CAMPAIGN_DECOPARTS_ITEM_LIST == null && m_EnableCampaingDecoparts.Count == 0)
		{
			return;
		}
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (EventController.CAMPAIGN_DECOPARTS_ITEM_LIST != null)
		{
			m_EnableCampaingDecoparts = new HashSet<ItemList>();
			foreach (ShopDecoPartsModel item in EventController.CAMPAIGN_DECOPARTS_ITEM_LIST)
			{
				ItemList id = (ItemList)item.id;
				m_EnableCampaingDecoparts.Add(id);
			}
		}
		foreach (ItemList enableCampaingDecopart in m_EnableCampaingDecoparts)
		{
			if (EventController.IS_ACTIVE_CAMPAIGN_DECOPARTS)
			{
				itemList.Param[(int)enableCampaingDecopart].ShopType = ShopType.SEASON;
			}
			else
			{
				itemList.Param[(int)enableCampaingDecopart].ShopType = ShopType.NONSEASON;
			}
		}
	}
}
