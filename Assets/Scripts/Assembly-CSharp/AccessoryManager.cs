using System;
using System.Collections.Generic;

public class AccessoryManager : EL_Singleton<AccessoryManager>
{
	[Serializable]
	public class PartPrefabs
	{
		public List<WearAccessoryInfo> Head = new List<WearAccessoryInfo>();

		public Dictionary<string, WearAccessoryInfo> DHead = new Dictionary<string, WearAccessoryInfo>();

		public List<WearAccessoryInfo> Eye = new List<WearAccessoryInfo>();

		public Dictionary<string, WearAccessoryInfo> DEye = new Dictionary<string, WearAccessoryInfo>();

		public List<WearAccessoryInfo> Mouth = new List<WearAccessoryInfo>();

		public Dictionary<string, WearAccessoryInfo> DMouth = new Dictionary<string, WearAccessoryInfo>();

		public List<WearAccessoryInfo> BodyUp = new List<WearAccessoryInfo>();

		public Dictionary<string, WearAccessoryInfo> DBodyUp = new Dictionary<string, WearAccessoryInfo>();

		public List<WearAccessoryInfo> BodyDown = new List<WearAccessoryInfo>();

		public Dictionary<string, WearAccessoryInfo> DBodyDown = new Dictionary<string, WearAccessoryInfo>();

		public PartPrefabs()
		{
			Head = new List<WearAccessoryInfo>();
			Eye = new List<WearAccessoryInfo>();
			Mouth = new List<WearAccessoryInfo>();
			BodyUp = new List<WearAccessoryInfo>();
			BodyDown = new List<WearAccessoryInfo>();
		}
	}

	public PartPrefabs m_PartPrefabs = new PartPrefabs();

	protected override void Initialize()
	{
		m_PartPrefabs.DHead = new Dictionary<string, WearAccessoryInfo>();
		m_PartPrefabs.Head.ForEach((WearAccessoryInfo wear) =>
		{
			m_PartPrefabs.DHead.Add(wear.name, wear);
		});
		m_PartPrefabs.DEye = new Dictionary<string, WearAccessoryInfo>();
		m_PartPrefabs.Eye.ForEach((WearAccessoryInfo wear) =>
		{
			m_PartPrefabs.DEye.Add(wear.name, wear);
		});
		m_PartPrefabs.DMouth = new Dictionary<string, WearAccessoryInfo>();
		m_PartPrefabs.Mouth.ForEach((WearAccessoryInfo wear) =>
		{
			m_PartPrefabs.DMouth.Add(wear.name, wear);
		});
		m_PartPrefabs.DBodyUp = new Dictionary<string, WearAccessoryInfo>();
		m_PartPrefabs.BodyUp.ForEach((WearAccessoryInfo wear) =>
		{
			m_PartPrefabs.DBodyUp.Add(wear.name, wear);
		});
		m_PartPrefabs.DBodyDown = new Dictionary<string, WearAccessoryInfo>();
		m_PartPrefabs.BodyDown.ForEach((WearAccessoryInfo wear) =>
		{
			m_PartPrefabs.DBodyDown.Add(wear.name, wear);
		});
	}

	public WearAccessoryInfo GetWearAccessoryInfo(ItemList itemList)
	{
		if (m_PartPrefabs.DHead.ContainsKey(itemList.ToString()))
		{
			return m_PartPrefabs.DHead[itemList.ToString()];
		}
		if (m_PartPrefabs.DEye.ContainsKey(itemList.ToString()))
		{
			return m_PartPrefabs.DEye[itemList.ToString()];
		}
		if (m_PartPrefabs.DMouth.ContainsKey(itemList.ToString()))
		{
			return m_PartPrefabs.DMouth[itemList.ToString()];
		}
		if (m_PartPrefabs.DBodyUp.ContainsKey(itemList.ToString()))
		{
			return m_PartPrefabs.DBodyUp[itemList.ToString()];
		}
		if (m_PartPrefabs.DBodyDown.ContainsKey(itemList.ToString()))
		{
			return m_PartPrefabs.DBodyDown[itemList.ToString()];
		}
		return null;
	}

	public void UpdateItemLIst(int itemId, bool isBuyable, float rem)
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		ItemListParam.InnerClass innerClass = itemList.Param[itemId];
		if (innerClass != null && (innerClass.ShopType == ShopType.ACCESSORIES_BUYABLE || innerClass.ShopType == ShopType.ACCESSORIES_NONBUYABLE))
		{
			if (!isBuyable || rem <= 0f)
			{
				itemList.Param[itemId].ShopType = ShopType.ACCESSORIES_NONBUYABLE;
			}
			else
			{
				itemList.Param[itemId].ShopType = ShopType.ACCESSORIES_BUYABLE;
			}
		}
	}

	public void ResetItemList()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		foreach (WearAccessoryInfo item in m_PartPrefabs.Head)
		{
			if (itemList.Param[(int)item.ToItemList()] != null && itemList.Param[(int)item.ToItemList()].ShopType == ShopType.ACCESSORIES_BUYABLE)
			{
				itemList.Param[(int)item.ToItemList()].ShopType = ShopType.ACCESSORIES_NONBUYABLE;
			}
		}
		foreach (WearAccessoryInfo item2 in m_PartPrefabs.Eye)
		{
			if (itemList.Param[(int)item2.ToItemList()] != null && itemList.Param[(int)item2.ToItemList()].ShopType == ShopType.ACCESSORIES_BUYABLE)
			{
				itemList.Param[(int)item2.ToItemList()].ShopType = ShopType.ACCESSORIES_NONBUYABLE;
			}
		}
		foreach (WearAccessoryInfo item3 in m_PartPrefabs.Mouth)
		{
			if (itemList.Param[(int)item3.ToItemList()] != null && itemList.Param[(int)item3.ToItemList()].ShopType == ShopType.ACCESSORIES_BUYABLE)
			{
				itemList.Param[(int)item3.ToItemList()].ShopType = ShopType.ACCESSORIES_NONBUYABLE;
			}
		}
		foreach (WearAccessoryInfo item4 in m_PartPrefabs.BodyUp)
		{
			if (itemList.Param[(int)item4.ToItemList()] != null && itemList.Param[(int)item4.ToItemList()].ShopType == ShopType.ACCESSORIES_BUYABLE)
			{
				itemList.Param[(int)item4.ToItemList()].ShopType = ShopType.ACCESSORIES_NONBUYABLE;
			}
		}
		foreach (WearAccessoryInfo item5 in m_PartPrefabs.BodyDown)
		{
			if (itemList.Param[(int)item5.ToItemList()] != null && itemList.Param[(int)item5.ToItemList()].ShopType == ShopType.ACCESSORIES_BUYABLE)
			{
				itemList.Param[(int)item5.ToItemList()].ShopType = ShopType.ACCESSORIES_NONBUYABLE;
			}
		}
	}
}
