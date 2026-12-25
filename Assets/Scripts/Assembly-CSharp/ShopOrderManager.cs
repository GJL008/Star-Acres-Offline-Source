using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ShopOrderManager : MonoBehaviour
{
	private const long SPECIAL_ORDER_TIME_SPAN = 43200L;

	private const int FishFishGold1_OrderId = 3748;

	private const int FishFishGold2_OrderId = 3749;

	public static ShopOrderManager sInstance;

	public ShopLineManager m_ShopLineManager;

	private OrderList m_OrderList;

	private ShopOrderDialog m_ShopOrderDialog;

	public int m_SelectOrderId;

	private int[] m_SetItemCount = new int[4];

	private static int m_CachedPlayerLv;

	private static int m_CachedPlayerFishingLv;

	private static int m_CachedPlayerFishingLvFromNormalOrder;

	private static int m_CachedFlowerBedLv;

	private static int m_CachedEventId;

	private static List<OrderList.InnerClass> m_CachedOrders;

	private static List<OrderList.InnerClass> m_CachedFishOrders;

	private static List<OrderList.InnerClass> m_CachedFlowerBedOrders;

	private static List<OrderList.InnerClass> m_CachedEventOrders;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
		m_OrderList = GameController.sInstance.m_OrderList;
	}

	public ShopOrderDialog GetShopOrderDialog()
	{
		if (m_ShopOrderDialog == null)
		{
			m_ShopOrderDialog = UIController._GetDialog("DialogShopOrder").GetComponent<ShopOrderDialog>();
		}
		return m_ShopOrderDialog;
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		List<GameObject> visitCats = m_ShopLineManager.m_VisitCats;
		switch (iButton.name)
		{
		case "CATHOUSE":
			if (visitCats.Count > 0 && visitCats[0].GetComponent<OrderShopCharaManager>().m_CharaState == OrderShopCharaManager.State.WAITSHOP)
			{
				UIController.OpenShopOrderDialog(visitCats[0].GetComponent<OrderShopCharaManager>());
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
			}
			else
			{
				TouchController.sInstance.CreateFieldCaution(iButton.transform, GameString.GetString("CAUTION4"), Color.black, -1, iButton.transform.position + new Vector3(0f, 6f, 0f));
			}
			break;
		}
	}

	public void OpenShop()
	{
		TutorialSaveManager.SetShopOpenData();
		ShopLevelController.Open();
		TutorialController.OnPreOpenPlayerShop();
		StartCoroutine(_OpenShop());
	}

	private IEnumerator _OpenShop()
	{
		TouchController.m_TouchableFlag = false;
		TutorialController.sInstance.SetMoveCamera(base.transform.position + new Vector3(0f, 3.5f, 0f), 8f);
		UIController.sInstance.ShowClackerParticle();
		base.transform.localPosition += new Vector3(0f, 0f, -300f);
		GameObject effect = UnityEngine.Object.Instantiate(GameController.sInstance.m_OpenEffectsPrefab);
		effect.transform.parent = base.transform;
		effect.transform.position = base.transform.position + new Vector3(0f, 3f, 3f);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.DRUMROLL);
		OrderShopPositionManager.sInstance.GladShopCat();
		yield return new WaitForSeconds(5f);
		OrderShopPositionManager.sInstance.SetShop();
		TutorialController.OnOpenPlayerShop();
		base.transform.localPosition += new Vector3(0f, 0f, 300f);
		UIController.InstantiateParticle(UIController.sInstance.m_ColorfulStarParticle, base.transform, new Vector3(0f, 0f, 5f), 1.5f);
		yield return new WaitForSeconds(2f);
		UIController.sInstance.HideClackerParticle();
		ShopDialog.m_BuyExtendShop = false;
		TouchController.m_TouchableFlag = true;
		UnityEngine.Object.Destroy(effect);
	}

	public int GetOrderId()
	{
		if (FriendIslandController.In())
		{
			return 0;
		}
		List<int> list = (from g in ShopLineManager.sInstance.m_VisitCats
			select g.GetComponent<OrderShopCharaManager>() into cat
			where cat.m_CharaState != OrderShopCharaManager.State.CLEARMOTION && cat.m_CharaState != OrderShopCharaManager.State.BYEBYEMOTION
			select cat.m_OrderId).ToList();
		Debug.Log("Visitor count:" + list.Count);
		List<int> difficultyList = list.Select((int id) => m_OrderList.Param[id].Difficulty).Distinct().ToList();
		int playerLv = PlayerController.GetLevel();
		int fishingLv = FishingController.GetLevel();
		if (playerLv != m_CachedPlayerLv || fishingLv != m_CachedPlayerFishingLvFromNormalOrder)
		{
			m_CachedOrders = (from c in m_OrderList.Param
				where c.OrderMinLevel <= playerLv && playerLv <= c.OrderMaxLevel && (c.OrderFishMinLevel == 0 || (c.OrderFishMinLevel <= fishingLv && fishingLv <= c.OrderFishMaxLevel)) && IsOrderItemFunctionEnable(c)
				select (c)).ToList();
			m_CachedPlayerLv = playerLv;
			m_CachedPlayerFishingLvFromNormalOrder = fishingLv;
		}
		List<OrderList.InnerClass> list2 = m_CachedOrders;
		List<OrderList.InnerClass> list3 = (from c in m_CachedOrders
			where !difficultyList.Contains(c.Difficulty)
			select (c)).ToList();
		if (list3.Count > 0)
		{
			list2 = list3;
		}
		List<OrderList.InnerClass> notSameOrders = GetNotSameOrders(list2, list);
		if (notSameOrders.Count == 0)
		{
			int index = UnityEngine.Random.Range(0, list2.Count);
			return list2[index].OrderId;
		}
		int index2 = UnityEngine.Random.Range(0, notSameOrders.Count);
		return notSameOrders[index2].OrderId;
	}

	private bool IsOrderItemFunctionEnable(OrderList.InnerClass order)
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (order.Order_0 != ItemList.NONE && !FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)order.Order_0].FunctionType))
		{
			return false;
		}
		if (order.Order_1 != ItemList.NONE && !FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)order.Order_1].FunctionType))
		{
			return false;
		}
		if (order.Order_2 != ItemList.NONE && !FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)order.Order_2].FunctionType))
		{
			return false;
		}
		if (order.Order_3 != ItemList.NONE && !FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)order.Order_3].FunctionType))
		{
			return false;
		}
		if (order.Order_4 != ItemList.NONE && !FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)order.Order_4].FunctionType))
		{
			return false;
		}
		if (order.Order_5 != ItemList.NONE && !FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)order.Order_5].FunctionType))
		{
			return false;
		}
		return true;
	}

	public int GetFishOrderId()
	{
		if (FriendIslandController.In())
		{
			return 0;
		}
		if (FishingController.sInstance.HasExtended())
		{
			List<int> visitorOrderIdList = (from g in ShopLineManager.sInstance.m_VisitCats
				select g.GetComponent<OrderShopCharaManager>() into cat
				where cat.m_CharaState != OrderShopCharaManager.State.CLEARMOTION && cat.m_CharaState != OrderShopCharaManager.State.BYEBYEMOTION
				select cat.m_OrderId).ToList();
			int specialFishOrderId = GetSpecialFishOrderId(visitorOrderIdList);
			if (specialFishOrderId > 0)
			{
				return specialFishOrderId;
			}
			if (m_CachedPlayerFishingLv != FishingController.GetLevel())
			{
				m_CachedFishOrders = m_OrderList.Param.Where((OrderList.InnerClass c) => c.OrderFishMinLevel <= FishingController.GetLevel() && c.OrderFishMaxLevel >= FishingController.GetLevel() && c.OrderMinLevel == 999 && c.OrderId != 3748 && c.OrderId != 3749 && IsOrderItemFunctionEnable(c)).ToList();
				m_CachedPlayerFishingLv = FishingController.GetLevel();
			}
			List<OrderList.InnerClass> cachedFishOrders = m_CachedFishOrders;
			int index = UnityEngine.Random.Range(0, cachedFishOrders.Count);
			return cachedFishOrders[index].OrderId;
		}
		return GetOrderId();
	}

	public int GetReceptionFlowerBedOrderId()
	{
		if (FriendIslandController.In())
		{
			return 0;
		}
		if (PlayerController.GetLevel() < FlowerBedSettings.ORDER_UNLOCK_MIN_LEVEL || FlowerBedSettings.ORDER_UNLOCK_MAX_LEVEL < PlayerController.GetLevel())
		{
			return GetOrderId();
		}
		List<int> visitorOrderIdList = (from g in ShopLineManager.sInstance.m_VisitCats
			select g.GetComponent<OrderShopCharaManager>() into cat
			where cat.m_CharaState != OrderShopCharaManager.State.CLEARMOTION && cat.m_CharaState != OrderShopCharaManager.State.BYEBYEMOTION
			select cat.m_OrderId).ToList();
		int specialFishOrderId = GetSpecialFishOrderId(visitorOrderIdList);
		if (specialFishOrderId > 0)
		{
			return specialFishOrderId;
		}
		List<OrderList.InnerClass> list = ExtractionFlowerBedOrder();
		List<OrderList.InnerClass> list2 = new List<OrderList.InnerClass>();
		foreach (OrderList.InnerClass item in list)
		{
			int num = 0;
			int num2 = 0;
			if (item.Order_0 != ItemList.NONE)
			{
				num++;
				if (item.OrderCount_0 <= PlayerController.GetItemCount(item.Order_0))
				{
					num2++;
				}
			}
			if (item.Order_1 != ItemList.NONE)
			{
				num++;
				if (item.OrderCount_1 <= PlayerController.GetItemCount(item.Order_1))
				{
					num2++;
				}
			}
			if (item.Order_2 != ItemList.NONE)
			{
				num++;
				if (item.OrderCount_2 <= PlayerController.GetItemCount(item.Order_2))
				{
					num2++;
				}
			}
			if (item.Order_3 != ItemList.NONE)
			{
				num++;
				if (item.OrderCount_3 <= PlayerController.GetItemCount(item.Order_3))
				{
					num2++;
				}
			}
			if (0.5f <= (float)num2 / (float)num)
			{
				list2.Add(item);
			}
		}
		if (list2.Count == 0)
		{
			return list[UnityEngine.Random.Range(0, list.Count)].OrderId;
		}
		return list2[UnityEngine.Random.Range(0, list2.Count)].OrderId;
	}

	private List<OrderList.InnerClass> ExtractionFlowerBedOrder()
	{
		int level = PlayerController.GetLevel();
		if (m_CachedFlowerBedLv != level)
		{
			m_CachedFlowerBedLv = level;
			m_CachedFlowerBedOrders = m_OrderList.Param.Where((OrderList.InnerClass c) => c.OrderFlowerBedMinLevel <= level && level <= c.OrderFlowerBedMaxLevel && c.OrderMinLevel == 999).ToList();
		}
		if (m_CachedFlowerBedOrders.Count == 0)
		{
			Debug.LogError("Order list is invalid.");
		}
		return m_CachedFlowerBedOrders;
	}

	public int GetRandomEventOrderId(int eventId)
	{
		if (FriendIslandController.In())
		{
			return 0;
		}
		int nowLv = PlayerController.GetLevel();
		if (m_CachedEventOrders == null || m_CachedEventId != eventId)
		{
			m_CachedEventOrders = m_OrderList.Param.Where((OrderList.InnerClass c) => c.EventId == eventId && c.OrderMinLevel <= nowLv && nowLv <= c.OrderMaxLevel).ToList();
			m_CachedEventId = eventId;
		}
		if (m_CachedEventOrders.Count == 0)
		{
			Debug.LogError("Event order count is 0.");
			return GetOrderId();
		}
		return m_CachedEventOrders[UnityEngine.Random.Range(0, m_CachedEventOrders.Count)].OrderId;
	}

	public static bool IsSpecialOrder(int orderId)
	{
		bool result = false;
		IEnumerable<int> enumerable = from c in sInstance.m_OrderList.Param
			where c.OrderId == orderId
			select c.Difficulty;
		foreach (int item in enumerable)
		{
			if (item >= 1000)
			{
				result = true;
			}
		}
		return result;
	}

	public void SelectOrder(int id)
	{
		m_SelectOrderId = id;
	}

	public bool AddItem(int orderNum, ItemList item, int count = 1)
	{
		OrderList.InnerClass innerClass = GameController.sInstance.m_OrderList.Param[m_SelectOrderId];
		switch (orderNum)
		{
		case 0:
			if (innerClass.OrderCount_0 <= m_SetItemCount[orderNum])
			{
				return false;
			}
			break;
		case 1:
			if (innerClass.OrderCount_1 <= m_SetItemCount[orderNum])
			{
				return false;
			}
			break;
		case 2:
			if (innerClass.OrderCount_2 <= m_SetItemCount[orderNum])
			{
				return false;
			}
			break;
		case 3:
			if (innerClass.OrderCount_3 <= m_SetItemCount[orderNum])
			{
				return false;
			}
			break;
		}
		m_SetItemCount[orderNum] += count;
		GetShopOrderDialog().AddItemCount(orderNum, m_SetItemCount[orderNum]);
		if (IsCompleate(innerClass))
		{
			if (innerClass.Order_0 != ItemList.NONE)
			{
				PlayerController.AddItemCount(innerClass.Order_0, -innerClass.OrderCount_0);
			}
			if (innerClass.Order_1 != ItemList.NONE)
			{
				PlayerController.AddItemCount(innerClass.Order_1, -innerClass.OrderCount_1);
			}
			if (innerClass.Order_2 != ItemList.NONE)
			{
				PlayerController.AddItemCount(innerClass.Order_2, -innerClass.OrderCount_2);
			}
			if (innerClass.Order_3 != ItemList.NONE)
			{
				PlayerController.AddItemCount(innerClass.Order_3, -innerClass.OrderCount_3);
			}
			ResetItemCount();
			float delay = AddPresent();
			GetShopOrderDialog().SetClearAnimation(delay, m_SelectOrderId);
			AchievementController.sInstance.CountUp("TOTAL_CLEAR_ORDER");
			int experiencePoint = innerClass.ExperiencePoint;
			PlayerController.AddExperience(experiencePoint);
			int num;
			if (EventController.IS_COIN_INCREASE_CAMPAIGN)
			{
				num = GetCampaignOrderMoney();
			}
			else if (EventController.IS_ORDER_REWARD_BONUS_EVENT && EventController.IsOrderRewardBonusEvent(m_SelectOrderId))
			{
				num = GetCampaignOrderMoney();
			}
			else if (ShopOrderDialog.sInstance.IsOrderCharaFunassyi())
			{
				num = GetSpecialGuestOrderMoney();
				EL_Singleton<SoundManager>.GetInstance().Play(FunassyiSettings.I.GetSEClearOrder());
			}
			else if (ShopOrderDialog.sInstance.IsOrderCharaGachapin())
			{
				num = GetSpecialGuestOrderMoney();
				EL_Singleton<SoundManager>.GetInstance().Play(GachapinSettings.I.GetSEClearOrder());
			}
			else if (ShopOrderDialog.sInstance.IsOrderCharaMukku())
			{
				num = GetSpecialGuestOrderMoney();
				EL_Singleton<SoundManager>.GetInstance().Play(MukkuSettings.I.GetSEClearOrder());
			}
			else
			{
				num = GetOrderMoney();
			}
			Debug.Log("Not dummy " + num);
			PlayerController.AddMoney(num);
			if (innerClass.Money != 0)
			{
				if (ShopOrderDialog.sInstance.IsOrderCharaFunassyi())
				{
					WebRequest.sInstance.sendGetMoneyActionLog(num, "OrderId:" + m_SelectOrderId, FunassyiSettings.I.GetEventName());
				}
				else
				{
					WebRequest.sInstance.sendGetMoneyActionLog(num, "OrderId:" + m_SelectOrderId);
				}
			}
			m_ShopLineManager.ClearCat();
			TutorialController.OnClearOrder(ShopLineManager.sInstance.m_SelectCat);
			if (GameController.sInstance.m_OrderList.IsFishingOrder(m_SelectOrderId))
			{
				Tutorial_FishingOrderComplete.OnFinishFishingOrder();
			}
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(4, m_SelectOrderId, 0, string.Empty, null) + "]");
		}
		return true;
	}

	private bool IsCompleate(OrderList.InnerClass selectOrder)
	{
		if (selectOrder.OrderCount_0 > m_SetItemCount[0] || selectOrder.OrderCount_1 > m_SetItemCount[1] || selectOrder.OrderCount_2 > m_SetItemCount[2] || selectOrder.OrderCount_3 > m_SetItemCount[3])
		{
			return false;
		}
		return true;
	}

	public void ResetItemCount()
	{
		for (int i = 0; i < m_SetItemCount.Length; i++)
		{
			m_SetItemCount[i] = 0;
		}
	}

	private float AddPresent()
	{
		int num = 0;
		float result = 4f;
		List<Pair<ItemList, int>> list = new List<Pair<ItemList, int>>();
		OrderShopCharaManager component = ShopLineManager.sInstance.m_SelectCat.GetComponent<OrderShopCharaManager>();
		foreach (OrderShopModel.SpecialPresent specialItem in component.m_SpecialItemList)
		{
			if (OrderShopCharaManager.m_certainlyGetSpecialItem)
			{
				for (int i = 0; i < 2; i++)
				{
					ItemList item = ((i != 0) ? ItemList.PICKAX : ItemList.AX);
					GameObject gameObject = UnityEngine.Object.Instantiate(GetShopOrderDialog().m_GetSpecialItemObj);
					gameObject.transform.parent = GetShopOrderDialog().transform;
					gameObject.transform.localPosition = Vector3.zero;
					gameObject.GetComponent<UISpecialItemManager>().SetItem(item, 1, i);
					GetShopOrderDialog().m_SpecialItems.Add(gameObject);
					ItemUtility.AddItem(item, 1);
				}
				result = 8f;
				OrderShopCharaManager.m_certainlyGetSpecialItem = false;
				break;
			}
			if (specialItem == null || specialItem.ItemId == -1)
			{
				continue;
			}
			ItemList objectName = GameController.sInstance.m_ItemList.Param[specialItem.ItemId].ObjectName;
			int itemCount = specialItem.ItemCount;
			GameObject gameObject2 = UnityEngine.Object.Instantiate(GetShopOrderDialog().m_GetSpecialItemObj);
			gameObject2.transform.parent = GetShopOrderDialog().transform;
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.GetComponent<UISpecialItemManager>().SetItem(objectName, itemCount, num);
			GetShopOrderDialog().m_SpecialItems.Add(gameObject2);
			switch (GameController.GetEventId(objectName))
			{
			case 2:
				PlayerController.AddItemCount(objectName, itemCount);
				PlayerController.AddItemCount(ItemList.PEARFUNASSYITOTAL, itemCount);
				if (EventCurrencyCounterManager.sInstance != null)
				{
					EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PEARFUNASSYI).ToString());
				}
				break;
			case 3:
				PlayerController.AddItemCount(objectName, itemCount);
				PlayerController.AddItemCount(ItemList.PKIDSCOINTOTAL, itemCount);
				if (EventCurrencyCounterManager.sInstance != null)
				{
					EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PKIDSCOIN).ToString());
				}
				break;
			default:
				ItemUtility.AddItem(objectName, itemCount);
				break;
			}
			list.Add(new Pair<ItemList, int>(objectName, itemCount));
			result = 8f;
			num++;
		}
		if (0 < list.Count)
		{
		}
		return result;
	}

	public void ClearOrderFieldAction()
	{
		OrderList orderList = GameController.sInstance.m_OrderList;
		int experiencePoint = orderList.Param[m_SelectOrderId].ExperiencePoint;
		m_ShopLineManager.SetClearCat(experiencePoint, m_SelectOrderId);
	}

	public int GetOrderMoney()
	{
		return GameController.sInstance.m_OrderList.Param[m_SelectOrderId].Money;
	}

	public int GetOrderMoney(int orderId)
	{
		return GameController.sInstance.m_OrderList.Param[orderId].Money;
	}

	public int GetCampaignOrderMoney()
	{
		OrderList orderList = GameController.sInstance.m_OrderList;
		OrderShopCharaManager orderCat = ShopOrderDialog.sInstance.GetOrderCat();
		UnityEngine.Random.seed = orderCat.m_RndSeed;
		float num = UnityEngine.Random.Range(EventController.COIN_INCREASE_MIN_RATE, EventController.COIN_INCREASE_MAX_RATE);
		int orderMoney = GetOrderMoney();
		return orderMoney + Mathf.CeilToInt((float)orderMoney * num);
	}

	public int GetSpecialGuestOrderMoney()
	{
		int orderMoney = GetOrderMoney();
		float num = 0f;
		OrderShopCharaManager orderCat = ShopOrderDialog.sInstance.GetOrderCat();
		UnityEngine.Random.seed = orderCat.m_RndSeed;
		if (m_ShopOrderDialog.IsOrderCharaFunassyi())
		{
			num = UnityEngine.Random.Range(1.74f, 1.74f);
		}
		else if (m_ShopOrderDialog.IsOrderCharaGachapin())
		{
			num = UnityEngine.Random.Range(1f, 1f);
		}
		else if (m_ShopOrderDialog.IsOrderCharaMukku())
		{
			num = UnityEngine.Random.Range(1f, 1f);
		}
		return orderMoney + Mathf.CeilToInt((float)orderMoney * num);
	}

	public int GetOrderDifficulty(int orderId)
	{
		return GameController.sInstance.m_OrderList.Param[orderId].Difficulty;
	}

	public void ByeByeFieldAction()
	{
	}

	private static ulong _GenerateOrderHash(OrderList.InnerClass order)
	{
		ItemList[] array = new ItemList[4] { order.Order_0, order.Order_1, order.Order_2, order.Order_3 };
		Array.Sort(array);
		ulong num = 0uL;
		ItemList[] array2 = array;
		foreach (ItemList itemList in array2)
		{
			num = (ulong)itemList + num * 1623;
		}
		return num;
	}

	private List<OrderList.InnerClass> GetNotSameOrders(List<OrderList.InnerClass> orders, List<int> visitorOrderIdList)
	{
		List<OrderList.InnerClass> list = new List<OrderList.InnerClass>();
		HashSet<ulong> hashSet = new HashSet<ulong>();
		foreach (int visitorOrderId in visitorOrderIdList)
		{
			hashSet.Add(_GenerateOrderHash(m_OrderList.Param[visitorOrderId]));
		}
		foreach (OrderList.InnerClass order in orders)
		{
			if (!hashSet.Contains(_GenerateOrderHash(order)))
			{
				list.Add(order);
			}
		}
		return list;
	}

	public int GetSpecialFishOrderId(List<int> visitorOrderIdList)
	{
		if (PlayerController.GetItemCount(ItemList.FISHFISHGOLD1) > 0)
		{
			foreach (int visitorOrderId in visitorOrderIdList)
			{
				if (visitorOrderId == 3748)
				{
					return -1;
				}
			}
			return 3748;
		}
		if (PlayerController.GetItemCount(ItemList.FISHFISHGOLD2) > 0)
		{
			foreach (int visitorOrderId2 in visitorOrderIdList)
			{
				if (visitorOrderId2 == 3749)
				{
					return -1;
				}
			}
			return 3749;
		}
		return -1;
	}
}
