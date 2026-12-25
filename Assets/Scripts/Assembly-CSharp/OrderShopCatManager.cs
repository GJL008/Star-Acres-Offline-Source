using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class OrderShopCatManager : OrderShopCharaManager
{
	private const int SPECIAL_ITEM_MAX_COUNT = 2;

	public static float LOT_1_WHEIGHT;

	public static float LOT_2_WHEIGHT;

	public OrderShopModel.VisitorData GetSaveData()
	{
		OrderShopModel.VisitorData visitorData = new OrderShopModel.VisitorData();
		visitorData.OrderId = m_OrderId;
		Vector3 localPosition = base.transform.localPosition;
		visitorData.x = localPosition.x;
		visitorData.y = localPosition.y;
		visitorData.z = localPosition.z;
		if (m_CatLooks != null)
		{
			visitorData.CatColor = m_CatLooks.m_Color;
			visitorData.OptionList = m_CatLooks.m_OptionList;
			visitorData.FlowerColor = m_CatLooks.m_FlowerColor;
		}
		visitorData.SpecialItems = m_SpecialItemList;
		return visitorData;
	}

	public void SetCatParam(int orderId, State state, List<Vector3> positions, CatLooks looks, List<OrderShopModel.SpecialPresent> specialPresents = null)
	{
		m_OrderId = orderId;
		OrderList.InnerClass order = GameController.sInstance.m_OrderList.Param[m_OrderId];
		m_IsFishOrder = _IsFishOrder(order);
		m_IsFlowerOrder = _IsFlowerOrder(order);
		if (looks != null)
		{
			m_CatLooks = looks;
			m_CatLooks.SetLooks(m_OptionList);
		}
		else
		{
			m_CatLooks = new CatLooks(this);
		}
		m_SpecialItemList.Clear();
		if (specialPresents == null)
		{
			SetSpecialItem();
		}
		else
		{
			m_SpecialItemList = specialPresents;
		}
		m_Sprite.color = m_CatLooks.m_Color;
		m_OptionList.Find("MABUTA").GetComponent<exSprite>().color = m_CatLooks.m_Color;
		SetCharaState(state);
		m_LastPos = base.transform.localPosition;
		m_TargetPosList = positions;
		m_TargetPos = m_TargetPosList[0];
		m_TargetPosList.RemoveAt(0);
		m_AfterMoveState = State.WAITSHOP;
		m_RndSeed = Mathf.CeilToInt(1000f * Random.value);
	}

	public static void SetLotItemList(ServerParameterModel presentInfo = null)
	{
		if (presentInfo == null)
		{
			OrderShopCharaManager.LotItemList = ServerParameterModel.GetDefaultItemList();
			return;
		}
		if (presentInfo.LotItemList != null)
		{
			List<ServerParameterModel.LotItem> list = new List<ServerParameterModel.LotItem>();
			foreach (ServerParameterModel.LotItem lotItem in presentInfo.LotItemList)
			{
				if (ItemUtility.GetItemListById(lotItem.itemId) != ItemList.NONE)
				{
					list.Add(lotItem);
				}
			}
			OrderShopCharaManager.LotItemList = list;
		}
		LOT_1_WHEIGHT = presentInfo.LotRate_1;
		LOT_2_WHEIGHT = presentInfo.LotRate_2;
	}

	private void SetSpecialItem()
	{
		OrderList.InnerClass innerClass = GameController.sInstance.m_OrderList.Param[m_OrderId];
		if (Random.value < GetAxRate())
		{
			m_SpecialItemList.Add(new OrderShopModel.SpecialPresent
			{
				ItemId = 36,
				ItemCount = 1
			});
		}
		if (Random.value < _GetPickaxeRate())
		{
			m_SpecialItemList.Add(new OrderShopModel.SpecialPresent
			{
				ItemId = 37,
				ItemCount = 1
			});
		}
		if (EventController.IS_SNOOPY_COIN_CAMPAIGN && m_SpecialItemList.Count < 2 && Random.value < _GetEventCurrencyRate())
		{
			m_SpecialItemList.Add(new OrderShopModel.SpecialPresent
			{
				ItemId = 1134,
				ItemCount = (int)_GetEventCurrencyCount()
			});
		}
		if (m_SpecialItemList.Count < 2 && TutorialController.IsTutorialEnd("LetsFlower") && Random.value < _GetFlowerSeedRate())
		{
			Pair<ItemList, int> pair = FlowerBedSettingsUtil.I.LotOrderSeed();
			m_SpecialItemList.Add(new OrderShopModel.SpecialPresent
			{
				ItemId = (int)pair.Key,
				ItemCount = pair.Value
			});
		}
		if (m_SpecialItemList.Count < 2 && TutorialController.IsTutorialEnd("LetsExplorer") && Random.value < _GetExplorerScoopRate())
		{
			Pair<ItemList, int> pair2 = ExplorerParameterSettingsUtil.I.LotOrderScoop();
			m_SpecialItemList.Add(new OrderShopModel.SpecialPresent
			{
				ItemId = (int)pair2.Key,
				ItemCount = pair2.Value
			});
		}
		int num = 1000;
		if (m_OrderId > 0)
		{
			num = innerClass.Money;
		}
		int shopLevel = ShopLevelController.GetShopLevel();
		if (shopLevel > -1 && _IsFishOrder(innerClass))
		{
			if (OrderShopCharaManager.LotItemList == null)
			{
				SetLotItemList();
			}
			List<ServerParameterModel.LotItem> list = OrderShopCharaManager.LotItemList.Where((ServerParameterModel.LotItem lot) =>
			{
				ItemListParam.InnerClass innerClass2 = GameController.sInstance.m_ItemList.Param[GameController.GetEnumCountByObjectId(lot.itemId)];
				return innerClass2 != null && innerClass2.IsUnlocked();
			}).ToList();
			float num2 = 0f;
			foreach (ServerParameterModel.LotItem item in list)
			{
				num2 += item.rate;
			}
			float num3 = ((!(LOT_1_WHEIGHT > 0f)) ? (num2 * 2f) : Random.Range(0f, num2 / LOT_1_WHEIGHT));
			float num4 = ((!(LOT_2_WHEIGHT > 0f)) ? (num2 * 2f) : Random.Range(num3, num2 / LOT_2_WHEIGHT));
			if (num3 < num2 || num4 < num2)
			{
				float num5 = 0f;
				bool flag = false;
				foreach (ServerParameterModel.LotItem item2 in list)
				{
					num5 += item2.rate;
					if (2 <= m_SpecialItemList.Count)
					{
						break;
					}
					if (m_SpecialItemList.Count < 2 && num3 < num5 && !flag)
					{
						m_SpecialItemList.Add(new OrderShopModel.SpecialPresent
						{
							ItemId = GameController.GetEnumCountByObjectId(item2.itemId),
							ItemCount = item2.count,
							HideIcon = true
						});
						flag = true;
					}
					if (m_SpecialItemList.Count < 2 && num4 < num5 && flag)
					{
						m_SpecialItemList.Add(new OrderShopModel.SpecialPresent
						{
							ItemId = GameController.GetEnumCountByObjectId(item2.itemId),
							ItemCount = item2.count,
							HideIcon = true
						});
					}
				}
			}
		}
		if (m_SpecialItemList.Count == 0)
		{
			m_SpecialItemList.Add(new OrderShopModel.SpecialPresent
			{
				ItemId = -1
			});
		}
	}

	private float _GetSpecialItemGetRate(ItemList item)
	{
		if (TutorialController.IsTutorialEnd("Ax"))
		{
			return GetItemRate(item);
		}
		return 0f;
	}

	private float _GetSpecialItemGetCount(ItemList item)
	{
		if (TutorialController.IsTutorialEnd("Ax"))
		{
			return GetItemCount(item);
		}
		return 0f;
	}

	private float GetItemRate(ItemList item)
	{
		int shopLevel = ShopLevelController.GetShopLevel();
		if (shopLevel < 0)
		{
			return 0f;
		}
		SpecialPresentRateParam specialPresentRateList = GameController.sInstance.m_SpecialPresentRateList;
		SpecialPresentRateParam.InnerClass innerClass = specialPresentRateList.Param.SingleOrDefault((SpecialPresentRateParam.InnerClass c) => c.ItemName == item);
		return innerClass.RateList[shopLevel];
	}

	private float GetItemCount(ItemList item)
	{
		int shopLevel = ShopLevelController.GetShopLevel();
		if (shopLevel < 0)
		{
			return 0f;
		}
		SpecialPresentRateParam specialPresentRateList = GameController.sInstance.m_SpecialPresentRateList;
		SpecialPresentRateParam.InnerClass innerClass = specialPresentRateList.Param.SingleOrDefault((SpecialPresentRateParam.InnerClass c) => c.ItemName == item);
		return Random.Range(innerClass.MinCountList[shopLevel], innerClass.MaxCountList[shopLevel]);
	}

	private float GetAxRate()
	{
		return _GetSpecialItemGetRate(ItemList.AX);
	}

	private float _GetPickaxeRate()
	{
		return _GetSpecialItemGetRate(ItemList.PICKAX);
	}

	private float _GetFlowerSeedRate()
	{
		return FlowerBedSettings.ORDER_SEED_RATE;
	}

	private float _GetExplorerScoopRate()
	{
		return ExplorerParameterSettings.ORDER_SCOOP_RATE;
	}

	private float _GetEventCurrencyRate()
	{
		return _GetSpecialItemGetRate(ItemList.SNOOPYCOIN);
	}

	private float _GetEventCurrencyCount()
	{
		return _GetSpecialItemGetCount(ItemList.SNOOPYCOIN);
	}

	private bool _IsFishOrder(OrderList.InnerClass order)
	{
		List<ItemList> list = new List<ItemList>();
		list.Add(order.Order_0);
		list.Add(order.Order_1);
		list.Add(order.Order_2);
		list.Add(order.Order_3);
		list.Add(order.Order_4);
		list.Add(order.Order_5);
		foreach (ItemList item2 in list)
		{
			ItemListParam.InnerClass item;
			if (GameController.TryGetItemByName(item2.ToString(), out item) && item.ShopType == ShopType.FISH)
			{
				return true;
			}
		}
		return false;
	}

	private bool _IsFlowerOrder(OrderList.InnerClass order)
	{
		List<ItemList> list = new List<ItemList>();
		list.Add(order.Order_0);
		list.Add(order.Order_1);
		list.Add(order.Order_2);
		list.Add(order.Order_3);
		list.Add(order.Order_4);
		list.Add(order.Order_5);
		foreach (ItemList item2 in list)
		{
			ItemListParam.InnerClass item;
			if (GameController.TryGetItemByName(item2.ToString(), out item) && item.ShopType == ShopType.FLOWER)
			{
				return true;
			}
		}
		return false;
	}
}
