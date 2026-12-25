using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EventController : EL_Singleton<EventController>
{
	public static EventController sInstance;

	public static float COIN_INCREASE_MIN_RATE = 0f;

	public static float COIN_INCREASE_MAX_RATE = 0f;

	public static bool IS_COIN_INCREASE_CAMPAIGN = false;

	public static float CAMPAIGN_TIME_REMAINING = 0f;

	public static float LEVEL_ENABLE_TO_PARTICIPATE_CAMPAIGN = 10f;

	public static bool IS_FISHING_CAMPAIGN = false;

	public static int FISHING_EVENT_VERSION = 1;

	public static float FISHING_EVENT_TIME_REMAINING = 0f;

	public static int Fishing_Event_Score = 0;

	public static int[] FISHING_EVENT_AIM_VALUE_ARRAY;

	public static bool IS_ACTIVE_NEW_YEAR_DECOPARTS = false;

	public static bool IS_ACTIVE_SNOOPY_DECOPARTS = false;

	public static float SNOOPY_DECOPARTS_TIME_REMAINING = 0f;

	public static string SNOOPY_DECOPARTS_END_DATE = string.Empty;

	public static List<CampaignDecoPartsModel> SNOOPY_DECOPARTS_ITEM_LIST = null;

	public static bool IS_SNOOPY_COIN_CAMPAIGN = false;

	public static string SNOOPY_COIN_CAMPAIGN_END_DATE = "2015-03-09 16:00:00";

	public static int TICKET_EVENT_ID = 0;

	public static bool IS_ACTIVE_FUNASSYI_DECOPARTS = false;

	public static float FUNASSYI_DECOPARTS_TIME_REMAINING = 0f;

	public static string FUNASSYI_DECOPARTS_END_DATE = string.Empty;

	public static List<CampaignDecoPartsModel> FUNASSYI_DECOPARTS_ITEM_LIST = null;

	public static bool IS_ACTIVE_CAMPAIGN_DECOPARTS = false;

	public static string CAMPAIGN_DECOPARTS_NAME = string.Empty;

	public static float CAMPAIGN_DECOPARTS_TIME_REMAINING = 0f;

	public static List<ShopDecoPartsModel> CAMPAIGN_DECOPARTS_ITEM_LIST = null;

	public static FunassyiPearEventModel FUNASSYI_PEAR_EVENT = new FunassyiPearEventModel();

	public static bool IS_ORDER_REWARD_BONUS_EVENT = false;

	public static float ORDER_REWARD_BONUS_EVENT_REMAINING = 0f;

	public static List<OrderItemModel> ORDER_REWARD_BONUS_TARGET_ITEMS = null;

	public static List<BuyableAccessoryListModel> SHOP_ACCESSORY = new List<BuyableAccessoryListModel>
	{
		new BuyableAccessoryListModel(1486, true, float.MaxValue)
	};

	public static FlowerPointEventModel FLOWER_POINT_EVENT = new FlowerPointEventModel();

	public static ExplorerPointEventModel EXPLORER_POINT_EVENT = new ExplorerPointEventModel();

	public static FunassyiOrderEventModel FUNASSYIORDER_EVENT = new FunassyiOrderEventModel();

	public static PKidsOrderEventModel PKIDSORDER_EVENT = new PKidsOrderEventModel();

	public static PKidsCoinEventModel PKIDS_COIN_EVENT = new PKidsCoinEventModel();

	public static bool IS_EVENT_BOARD_ENABLE = false;

	public static bool IS_EVENT_BALLOON_ENABLE = false;

	public Dictionary<int, int> m_CurrencyData = new Dictionary<int, int>();

	public Dictionary<string, int> m_NewCurrencyData = new Dictionary<string, int>();

	public static int[] getDefaultAimValueArray()
	{
		return new int[5] { 1000000000, 1000000000, 1000000000, 1000000000, 1000000000 };
	}

	public static void AddEventCurrency(int id, int count)
	{
		string key = id.ToString();
		int value = count + GetEventCurrency(id);
		if (sInstance.m_NewCurrencyData.ContainsKey(key))
		{
			sInstance.m_NewCurrencyData[key] = value;
		}
		else
		{
			sInstance.m_NewCurrencyData.Add(key, count);
		}
		UIController.SetEventCurrency(id);
		if (count < 0)
		{
			AutoSave.SaveWhenNextFrame();
		}
	}

	public static int GetEventCurrency(int id)
	{
		string key = id.ToString();
		if (sInstance.m_NewCurrencyData.ContainsKey(key))
		{
			return sInstance.m_NewCurrencyData[key];
		}
		return 0;
	}

	public static bool HasEventCurrency(int id, int price)
	{
		string key = id.ToString();
		if (sInstance.m_NewCurrencyData.ContainsKey(key))
		{
			return 0 <= sInstance.m_NewCurrencyData[key] + price;
		}
		return false;
	}

	public static void SetEventCurrencyModel(EventCurrencyModel model)
	{
		sInstance.m_CurrencyData = model.data;
	}

	public static EventCurrencyModel GetEventCurrencyModel()
	{
		EventCurrencyModel eventCurrencyModel = new EventCurrencyModel();
		eventCurrencyModel.data = sInstance.m_CurrencyData;
		return eventCurrencyModel;
	}

	public static void SetNewEventCurrencyModel(NewEventCurrencyModel model)
	{
		sInstance.m_NewCurrencyData = model.data;
	}

	public static NewEventCurrencyModel GetNewEventCurrencyModel()
	{
		NewEventCurrencyModel newEventCurrencyModel = new NewEventCurrencyModel();
		newEventCurrencyModel.data = sInstance.m_NewCurrencyData;
		return newEventCurrencyModel;
	}

	public static void ConvertRecord()
	{
		foreach (KeyValuePair<int, int> currencyDatum in sInstance.m_CurrencyData)
		{
			if (!sInstance.m_NewCurrencyData.ContainsKey(currencyDatum.Key.ToString()))
			{
				sInstance.m_NewCurrencyData.Add(currencyDatum.Key.ToString(), currencyDatum.Value);
			}
		}
		sInstance.m_CurrencyData = new Dictionary<int, int>();
	}

	public void InitCampaignParameter()
	{
		COIN_INCREASE_MIN_RATE = 0f;
		COIN_INCREASE_MAX_RATE = 0f;
		IS_COIN_INCREASE_CAMPAIGN = false;
		CAMPAIGN_TIME_REMAINING = 0f;
		LEVEL_ENABLE_TO_PARTICIPATE_CAMPAIGN = 10f;
		IS_FISHING_CAMPAIGN = false;
		FISHING_EVENT_VERSION = 1;
		FISHING_EVENT_TIME_REMAINING = 0f;
		FISHING_EVENT_AIM_VALUE_ARRAY = getDefaultAimValueArray();
		IS_ACTIVE_SNOOPY_DECOPARTS = false;
		SNOOPY_DECOPARTS_TIME_REMAINING = 0f;
		SNOOPY_DECOPARTS_END_DATE = string.Empty;
		SNOOPY_DECOPARTS_ITEM_LIST = null;
		m_CurrencyData = new Dictionary<int, int>();
		m_NewCurrencyData = new Dictionary<string, int>();
		IS_SNOOPY_COIN_CAMPAIGN = false;
		TICKET_EVENT_ID = 0;
		IS_ACTIVE_FUNASSYI_DECOPARTS = false;
		FUNASSYI_DECOPARTS_TIME_REMAINING = 0f;
		FUNASSYI_DECOPARTS_END_DATE = string.Empty;
		FUNASSYI_DECOPARTS_ITEM_LIST = null;
		CampaignDecoPartsController.CheckFunassyiDecoparts();
		IS_ACTIVE_CAMPAIGN_DECOPARTS = false;
		CAMPAIGN_DECOPARTS_NAME = string.Empty;
		CAMPAIGN_DECOPARTS_TIME_REMAINING = 0f;
		CAMPAIGN_DECOPARTS_ITEM_LIST = null;
		CampaignDecoPartsController.UpdateShopTypeCampaingDecoparts();
		IS_ORDER_REWARD_BONUS_EVENT = false;
		ORDER_REWARD_BONUS_EVENT_REMAINING = 0f;
		CampaignDecoPartsController.CheckSnoopyDecoparts();
		FlowerBedSettingsModel.IsEnable = false;
		ORDER_REWARD_BONUS_TARGET_ITEMS = null;
		FLOWER_POINT_EVENT = new FlowerPointEventModel();
		EXPLORER_POINT_EVENT = new ExplorerPointEventModel();
		FUNASSYIORDER_EVENT = new FunassyiOrderEventModel();
		FUNASSYI_PEAR_EVENT = new FunassyiPearEventModel();
		PKIDSORDER_EVENT = new PKidsOrderEventModel();
		PKIDS_COIN_EVENT = new PKidsCoinEventModel();
		IS_EVENT_BOARD_ENABLE = false;
		IS_EVENT_BALLOON_ENABLE = false;
	}

	public void ResetCampaignParameter()
	{
		COIN_INCREASE_MIN_RATE = 0f;
		COIN_INCREASE_MAX_RATE = 0f;
		IS_COIN_INCREASE_CAMPAIGN = false;
		CAMPAIGN_TIME_REMAINING = 0f;
		LEVEL_ENABLE_TO_PARTICIPATE_CAMPAIGN = 10f;
		IS_FISHING_CAMPAIGN = false;
		FISHING_EVENT_VERSION = 1;
		FISHING_EVENT_TIME_REMAINING = 0f;
		FISHING_EVENT_AIM_VALUE_ARRAY = getDefaultAimValueArray();
		IS_ACTIVE_SNOOPY_DECOPARTS = false;
		SNOOPY_DECOPARTS_TIME_REMAINING = 0f;
		SNOOPY_DECOPARTS_END_DATE = string.Empty;
		SNOOPY_DECOPARTS_ITEM_LIST = null;
		IS_SNOOPY_COIN_CAMPAIGN = false;
		TICKET_EVENT_ID = 0;
		IS_ACTIVE_FUNASSYI_DECOPARTS = false;
		FUNASSYI_DECOPARTS_TIME_REMAINING = 0f;
		FUNASSYI_DECOPARTS_END_DATE = string.Empty;
		FUNASSYI_DECOPARTS_ITEM_LIST = null;
		CampaignDecoPartsController.CheckFunassyiDecoparts();
		IS_ACTIVE_CAMPAIGN_DECOPARTS = false;
		CAMPAIGN_DECOPARTS_NAME = string.Empty;
		CAMPAIGN_DECOPARTS_TIME_REMAINING = 0f;
		CAMPAIGN_DECOPARTS_ITEM_LIST = null;
		CampaignDecoPartsController.UpdateShopTypeCampaingDecoparts();
		EL_Singleton<AccessoryManager>.GetInstance().ResetItemList();
		List<BuyableAccessoryListModel> list = new List<BuyableAccessoryListModel>();
		list.Add(new BuyableAccessoryListModel(1486, true, float.MaxValue));
		SHOP_ACCESSORY = list;
		UpdateShopAccessory(SHOP_ACCESSORY);
		IS_ORDER_REWARD_BONUS_EVENT = false;
		ORDER_REWARD_BONUS_EVENT_REMAINING = 0f;
		CampaignDecoPartsController.CheckSnoopyDecoparts();
		FlowerBedSettingsModel.IsEnable = false;
		ORDER_REWARD_BONUS_TARGET_ITEMS = null;
		FLOWER_POINT_EVENT = new FlowerPointEventModel();
		EXPLORER_POINT_EVENT = new ExplorerPointEventModel();
		IS_EVENT_BOARD_ENABLE = false;
		IS_EVENT_BALLOON_ENABLE = false;
	}

	public static void SetServerEventParameters(ServerParameterModel parameters)
	{
		Debug.Log("@@@ SetServerEventParameters");
		COIN_INCREASE_MIN_RATE = parameters.MIN_RATE;
		COIN_INCREASE_MAX_RATE = parameters.MAX_RATE;
		LEVEL_ENABLE_TO_PARTICIPATE_CAMPAIGN = parameters.LEVEL_ENABLE_TO_PARTICIPATE_CAMPAIGN;
		CAMPAIGN_TIME_REMAINING = parameters.TIME_REMAINING;
		IS_COIN_INCREASE_CAMPAIGN = parameters.IS_CAMPAIGN;
		IS_FISHING_CAMPAIGN = parameters.IS_FISHING_CAMPAIGN;
		FISHING_EVENT_VERSION = parameters.FISHING_EVENT_VERSION;
		FISHING_EVENT_TIME_REMAINING = parameters.FISHING_EVENT_TIME_REMAINING;
		FISHING_EVENT_AIM_VALUE_ARRAY = parameters.FISHING_EVENT_AIM_VALUE_ARRAY;
		FishingController.CheckFishingEventNumber(FISHING_EVENT_VERSION);
		if (parameters.IS_FISHING_CAMPAIGN && TutorialController.IsTutorialEnd("LetsFishing"))
		{
			Transform signBoard = FishingController.GetSignBoard();
			if (signBoard != null)
			{
				SignboardController component = signBoard.GetComponent<SignboardController>();
				if (component != null)
				{
					component.SetEnabledAllChildren();
					component.SetEnabledParticle(false);
					FishingController.EventMoveCamera();
				}
				else
				{
					Debug.Log("sign is Null");
				}
			}
			else
			{
				Debug.Log("FishingController.GetSignBoard is Null");
			}
		}
		else
		{
			Transform signBoard2 = FishingController.GetSignBoard();
			if (signBoard2 != null)
			{
				SignboardController component2 = signBoard2.GetComponent<SignboardController>();
				if (component2 != null)
				{
					component2.SetEnabledAllChildren(false);
				}
			}
		}
		CampaignDecoPartsController.NewYearDecoPartsToNonSeason();
		CampaignDecoPartsController.NewYearDecoPartsToSeason();
		IS_ACTIVE_SNOOPY_DECOPARTS = parameters.IS_ACTIVE_SNOOPY_DECOPARTS;
		SNOOPY_DECOPARTS_TIME_REMAINING = parameters.SNOOPY_DECOPARTS_TIME_REMAINING;
		SNOOPY_DECOPARTS_END_DATE = parameters.SNOOPY_DECOPARTS_END_DATE;
		SNOOPY_DECOPARTS_ITEM_LIST = parameters.SNOOPY_DECOPARTS_ITEM_LIST;
		IS_SNOOPY_COIN_CAMPAIGN = parameters.IS_SNOOPY_COIN_CAMPAIGN;
		TICKET_EVENT_ID = parameters.SNOOPY_COIN_CAMPAIGN_ID;
		if (!FriendIslandController.In() && 10 <= PlayerController.GetLevel() && IS_ACTIVE_SNOOPY_DECOPARTS && !PrefsAccessor.HasSnoopyBadgeShown())
		{
			PrefsAccessor.EnableSnoopyBadgeShown();
			UIController.ShopSnoopyBadgeOn();
		}
		IS_ACTIVE_FUNASSYI_DECOPARTS = parameters.IS_ACTIVE_FUNASSYI_DECOPARTS;
		FUNASSYI_DECOPARTS_TIME_REMAINING = parameters.FUNASSYI_DECOPARTS_TIME_REMAINING;
		FUNASSYI_DECOPARTS_END_DATE = parameters.FUNASSYI_DECOPARTS_END_DATE;
		FUNASSYI_DECOPARTS_ITEM_LIST = parameters.FUNASSYI_DECOPARTS_ITEM_LIST;
		Debug.Log("@@@ Update FUNASSYI_DECOPARTS_ITEM_LIST");
		if (!FriendIslandController.In() && 10 <= PlayerController.GetLevel() && IS_ACTIVE_FUNASSYI_DECOPARTS && !PrefsAccessor.HasFunassyiBadgeShown())
		{
			PrefsAccessor.EnableFunassyiBadgeShown();
			UIController.ShopFunassyiBadgeOn();
		}
		IS_ACTIVE_CAMPAIGN_DECOPARTS = parameters.IS_ACTIVE_CAMPAIGN_DECOPARTS;
		CAMPAIGN_DECOPARTS_NAME = parameters.CAMPAIGN_DECOPARTS_NAME;
		CAMPAIGN_DECOPARTS_TIME_REMAINING = parameters.CAMPAIGN_DECOPARTS_TIME_REMAINING;
		CAMPAIGN_DECOPARTS_ITEM_LIST = parameters.CAMPAIGN_DECOPARTS_ITEM_LIST;
		Debug.Log("@@@ Update CAMPAIGN_DECOPARTS_ITEM_LIST");
		if (!FriendIslandController.In() && 10 <= PlayerController.GetLevel() && IS_ACTIVE_CAMPAIGN_DECOPARTS && !PrefsAccessor.HasCampaingBadgeShown(CAMPAIGN_DECOPARTS_NAME))
		{
			PrefsAccessor.EnableCampaignBadgeShown(CAMPAIGN_DECOPARTS_NAME);
			if (CAMPAIGN_DECOPARTS_NAME == "PKIDS")
			{
				UIController.ShopPKidsBadgeOn();
			}
		}
		IS_ORDER_REWARD_BONUS_EVENT = parameters.IS_ORDER_REWARD_BONUS_EVENT;
		ORDER_REWARD_BONUS_EVENT_REMAINING = parameters.ORDER_REWARD_BONUS_EVENT_REMAINING;
		ORDER_REWARD_BONUS_TARGET_ITEMS = parameters.ORDER_REWARD_BONUS_TARGET_ITEMS;
		List<ShopDecoPartsModel> sHOP_DECOPARTS = parameters.SHOP_DECOPARTS;
		List<string> list = new List<string>();
		if (sHOP_DECOPARTS != null)
		{
			foreach (ShopDecoPartsModel item in sHOP_DECOPARTS)
			{
				CampaignDecoPartsController.ShopDecoPartsUpdate(item.id, item.isSeason);
				list.Add(JSONSerializer.Serialize(item));
			}
		}
		PrefsAccessor.SetShopDecoPartsList(string.Join(",", list.ToArray()));
		SHOP_ACCESSORY = parameters.SHOP_ACCESSORY;
		UpdateShopAccessory(SHOP_ACCESSORY);
		List<AccessoryRecommendShelfModel> aCCESSORY_RECOMMEND_SPACE = parameters.ACCESSORY_RECOMMEND_SPACE;
		List<string> list2 = new List<string>();
		if (aCCESSORY_RECOMMEND_SPACE != null)
		{
			foreach (AccessoryRecommendShelfModel item2 in aCCESSORY_RECOMMEND_SPACE)
			{
				list2.Add(JSONSerializer.Serialize(item2));
			}
		}
		PrefsAccessor.SetAccessoryRecommendSpaceList(string.Join("\n", list2.ToArray()));
		List<AccessoryHeadShelfModel> aCCESSORY_HEAD_SPACE = parameters.ACCESSORY_HEAD_SPACE;
		List<string> list3 = new List<string>();
		if (aCCESSORY_HEAD_SPACE != null)
		{
			foreach (AccessoryHeadShelfModel item3 in aCCESSORY_HEAD_SPACE)
			{
				list3.Add(JSONSerializer.Serialize(item3));
			}
		}
		PrefsAccessor.SetAccessoryHeadSpaceList(string.Join("\n", list3.ToArray()));
		List<AccessoryBodyShelfModel> aCCESSORY_BODY_SPACE = parameters.ACCESSORY_BODY_SPACE;
		List<string> list4 = new List<string>();
		if (aCCESSORY_BODY_SPACE != null)
		{
			foreach (AccessoryBodyShelfModel item4 in aCCESSORY_BODY_SPACE)
			{
				list4.Add(JSONSerializer.Serialize(item4));
			}
		}
		PrefsAccessor.SetAccessoryBodySpaceList(string.Join("\n", list4.ToArray()));
		AccessoryNetworkHelper.m_IsShowAccessoryNews = parameters.IS_SHOW_ACCESSORY_NEWS;
		FLOWER_POINT_EVENT = parameters.FLOWER_POINT_EVENT;
		EXPLORER_POINT_EVENT = parameters.EXPLORER_POINT_EVENT;
		FUNASSYIORDER_EVENT = parameters.FUNASSYI_ORDER_EVENT;
		FUNASSYIORDER_EVENT.isConnected = true;
		FUNASSYI_PEAR_EVENT = parameters.FUNASSYI_PEAR_EVENT;
		PKIDSORDER_EVENT = parameters.PKIDS_ORDER_EVENT;
		PKIDSORDER_EVENT.isConnected = true;
		PKIDS_COIN_EVENT = parameters.PKIDS_COIN_EVENT;
		IS_EVENT_BOARD_ENABLE = parameters.IS_EVENT_BOARD_ENABLE;
		IS_EVENT_BALLOON_ENABLE = parameters.IS_EVENT_BALLOON_ENABLE;
		sInstance.UpdateFlowerPointEventObjects();
		sInstance.UpdateExplorerPointEventObjects();
		sInstance.UpdateFunassyiPearEventObjects();
		sInstance.UpdatePKidsCoinEventObjects();
		if (!FriendIslandController.In() && !FishingPoint.IsActive && !FishingPopup.IsActive)
		{
			UIController.sInstance.SetEventCurrencyUI();
		}
	}

	public void ShopDecoPartsUpdateForOffline()
	{
		List<string> list = new List<string>(PrefsAccessor.GetShopDecoPartsList().Split());
		List<ShopDecoPartsModel> list2 = new List<ShopDecoPartsModel>();
		if (list != null && list.Count > 0)
		{
			foreach (string item in list)
			{
				if (item != null && item != string.Empty)
				{
					list2.Add(JSONSerializer.Deserialize<ShopDecoPartsModel>(item));
				}
			}
		}
		if (list2 == null)
		{
			return;
		}
		foreach (ShopDecoPartsModel item2 in list2)
		{
			CampaignDecoPartsController.ShopDecoPartsUpdate(item2.id, item2.isSeason);
		}
	}

	private void Update()
	{
		CountDownTimer(ref CAMPAIGN_TIME_REMAINING);
		CountDownTimer(ref FISHING_EVENT_TIME_REMAINING);
		CountDownTimer(ref SNOOPY_DECOPARTS_TIME_REMAINING);
		CountDownTimer(ref ORDER_REWARD_BONUS_EVENT_REMAINING);
		CountDownTimer(ref FLOWER_POINT_EVENT.e_remaining);
		CountDownTimer(ref FLOWER_POINT_EVENT.b_remaining);
		CountDownTimer(ref EXPLORER_POINT_EVENT.e_remaining);
		CountDownTimer(ref EXPLORER_POINT_EVENT.b_remaining);
		CountDownTimer(ref FUNASSYIORDER_EVENT.e_remaining);
		CountDownTimer(ref FUNASSYI_DECOPARTS_TIME_REMAINING);
		CountDownTimer(ref FUNASSYI_PEAR_EVENT.e_remaining);
		CountDownTimer(ref FUNASSYI_PEAR_EVENT.t_remaining);
		CountDownTimer(ref PKIDSORDER_EVENT.e_remaining);
		CountDownTimer(ref PKIDS_COIN_EVENT.e_remaining);
		CountDownTimer(ref PKIDS_COIN_EVENT.t_remaining);
		foreach (BuyableAccessoryListModel item in SHOP_ACCESSORY)
		{
			if (item.isBuyable)
			{
				CountDownTimer(ref item.rem);
			}
		}
		CountDownTimer(ref CAMPAIGN_DECOPARTS_TIME_REMAINING);
		CheckCampaignFlag();
		CheckFishingEventFlag();
		CheckSnoopyDecopartsFlag();
		CheckOrderRewardBonusEventFlag();
		CheckFlowerPointEventFlag();
		CheckExplorerPointEventFlag();
		CheckFunassyiOrderEventFlag();
		CheckFunassyiDecopartsFlag();
		CheckCampaignDecopartsFlag();
		CheckFunassyiPearTradeFlag();
		CheckPKidsCoinTradeFlag();
		UpdateShopAccessory(SHOP_ACCESSORY);
	}

	public void CountDownTimer(ref float timer)
	{
		if (0f <= timer)
		{
			timer -= Time.deltaTime;
		}
		else
		{
			timer = 0f;
		}
	}

	protected override void Initialize()
	{
		sInstance = this;
		InitCampaignParameter();
		if (ServerParameterController.I != null && ServerParameterLoadState.m_IsServerRequestSuccess)
		{
			ServerParameterController.I.SetParameters();
		}
	}

	public void CheckCampaignFlag()
	{
		IS_COIN_INCREASE_CAMPAIGN = false;
		if (COIN_INCREASE_MIN_RATE > 0f && COIN_INCREASE_MAX_RATE > 0f)
		{
			IS_COIN_INCREASE_CAMPAIGN = true;
			if ((float)PlayerController.GetLevel() >= LEVEL_ENABLE_TO_PARTICIPATE_CAMPAIGN)
			{
				IS_COIN_INCREASE_CAMPAIGN = true;
				if (CAMPAIGN_TIME_REMAINING > 0f)
				{
					IS_COIN_INCREASE_CAMPAIGN = true;
				}
				else
				{
					IS_COIN_INCREASE_CAMPAIGN = false;
				}
			}
			else
			{
				IS_COIN_INCREASE_CAMPAIGN = false;
			}
		}
		else
		{
			IS_COIN_INCREASE_CAMPAIGN = false;
		}
	}

	public void CheckFishingEventFlag()
	{
		IS_FISHING_CAMPAIGN = false;
		if (FISHING_EVENT_TIME_REMAINING > 0f && TutorialController.IsTutorialEnd("LetsFishing"))
		{
			IS_FISHING_CAMPAIGN = true;
		}
	}

	public void CheckOrderRewardBonusEventFlag()
	{
		IS_ORDER_REWARD_BONUS_EVENT = false;
		if (ORDER_REWARD_BONUS_EVENT_REMAINING > 0f)
		{
			IS_ORDER_REWARD_BONUS_EVENT = true;
		}
	}

	public static bool IsOrderRewardBonusEvent(int orderId)
	{
		if (ORDER_REWARD_BONUS_TARGET_ITEMS == null)
		{
			return false;
		}
		OrderList.InnerClass innerClass = GameController.sInstance.m_OrderList.Param[orderId];
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		foreach (OrderItemModel oRDER_REWARD_BONUS_TARGET_ITEM in ORDER_REWARD_BONUS_TARGET_ITEMS)
		{
			if (innerClass.Order_0 == (ItemList)oRDER_REWARD_BONUS_TARGET_ITEM.id || innerClass.Order_1 == (ItemList)oRDER_REWARD_BONUS_TARGET_ITEM.id || innerClass.Order_2 == (ItemList)oRDER_REWARD_BONUS_TARGET_ITEM.id || innerClass.Order_3 == (ItemList)oRDER_REWARD_BONUS_TARGET_ITEM.id || innerClass.Order_4 == (ItemList)oRDER_REWARD_BONUS_TARGET_ITEM.id || innerClass.Order_5 == (ItemList)oRDER_REWARD_BONUS_TARGET_ITEM.id)
			{
				return true;
			}
		}
		return false;
	}

	public void CheckSnoopyDecopartsFlag()
	{
		IS_ACTIVE_SNOOPY_DECOPARTS = false;
		if (SNOOPY_DECOPARTS_TIME_REMAINING > 0f && PlayerController.GetLevel() >= 10)
		{
			IS_ACTIVE_SNOOPY_DECOPARTS = true;
			return;
		}
		IS_SNOOPY_COIN_CAMPAIGN = false;
		if (!FriendIslandController.In())
		{
			UIController.sInstance.DisableEventCurrencyUI();
		}
	}

	public void CheckFunassyiDecopartsFlag()
	{
		IS_ACTIVE_FUNASSYI_DECOPARTS = false;
		if (FUNASSYI_DECOPARTS_TIME_REMAINING > 0f && PlayerController.GetLevel() >= 10)
		{
			IS_ACTIVE_FUNASSYI_DECOPARTS = true;
		}
	}

	public void CheckCampaignDecopartsFlag()
	{
		if (0f < CAMPAIGN_DECOPARTS_TIME_REMAINING && 10 <= PlayerController.GetLevel())
		{
			IS_ACTIVE_CAMPAIGN_DECOPARTS = true;
		}
		else
		{
			IS_ACTIVE_CAMPAIGN_DECOPARTS = false;
		}
	}

	public static bool IsFlowerPointEventEnable()
	{
		if (PlayerController.GetLevel() < FlowerBedSettings.FLOWERBED_UNLOCK_LV || FLOWER_POINT_EVENT == null || string.IsNullOrEmpty(FLOWER_POINT_EVENT.key) || FLOWER_POINT_EVENT.e_remaining <= 0f)
		{
			return false;
		}
		return true;
	}

	public static bool IsFlowerPointEventBoardEnable()
	{
		if (PlayerController.GetLevel() < FlowerBedSettings.FLOWERBED_UNLOCK_LV || FLOWER_POINT_EVENT == null || string.IsNullOrEmpty(FLOWER_POINT_EVENT.key) || FLOWER_POINT_EVENT.b_remaining <= 0f)
		{
			return false;
		}
		return true;
	}

	public static bool IsExplorerPointEventEnable()
	{
		if (PlayerController.GetLevel() < ExplorerParameterSettings.EXPLORER_UNLOCK_LV || EXPLORER_POINT_EVENT == null || string.IsNullOrEmpty(EXPLORER_POINT_EVENT.key) || EXPLORER_POINT_EVENT.e_remaining <= 0f)
		{
			return false;
		}
		return true;
	}

	public static bool IsExplorerPointEventBoardEnable()
	{
		if (PlayerController.GetLevel() < ExplorerParameterSettings.EXPLORER_UNLOCK_LV || EXPLORER_POINT_EVENT == null || string.IsNullOrEmpty(EXPLORER_POINT_EVENT.key) || EXPLORER_POINT_EVENT.b_remaining <= 0f)
		{
			return false;
		}
		return true;
	}

	public static bool IsFunassyiOrderEventTimeUp()
	{
		return FUNASSYIORDER_EVENT.isConnected && FUNASSYIORDER_EVENT.e_remaining <= 0f;
	}

	public static bool IsFunassyiOrderEventEnable()
	{
		if (FUNASSYIORDER_EVENT == null || FUNASSYIORDER_EVENT.e_remaining <= 0f || PlayerController.GetLevel() < 27)
		{
			return false;
		}
		return true;
	}

	public static bool IsFunassyiPearEventTimeUp()
	{
		return FUNASSYI_PEAR_EVENT.e_remaining <= 0f;
	}

	public static bool IsFunassyiPearEventEnable()
	{
		if (FUNASSYI_PEAR_EVENT == null || FUNASSYI_PEAR_EVENT.e_remaining <= 0f)
		{
			return false;
		}
		return true;
	}

	public static bool IsFunassyiPearTradeEnable()
	{
		if (FUNASSYI_PEAR_EVENT == null || FUNASSYI_PEAR_EVENT.t_remaining <= 0f)
		{
			return false;
		}
		return true;
	}

	public static bool IsPKidsOrderEventTimeUp()
	{
		return PKIDSORDER_EVENT.isConnected && PKIDSORDER_EVENT.e_remaining <= 0f;
	}

	public static bool IsPKidsOrderEventEnable()
	{
		if (PKIDSORDER_EVENT == null || PKIDSORDER_EVENT.e_remaining <= 0f || PlayerController.GetLevel() < PKidsSettings.ENABLE_LEVEL)
		{
			return false;
		}
		return true;
	}

	public static bool IsPKidsCoinEventEnable()
	{
		if (PKIDS_COIN_EVENT == null || PKIDS_COIN_EVENT.e_remaining <= 0f)
		{
			return false;
		}
		return true;
	}

	public static bool IsPKidsCoinTradeEnable()
	{
		if (PKIDS_COIN_EVENT == null || PKIDS_COIN_EVENT.t_remaining <= 0f)
		{
			return false;
		}
		return true;
	}

	public void CheckFlowerPointEventFlag()
	{
		if (!IsFlowerPointEventEnable() && !FriendIslandController.In())
		{
			UIController.sInstance.DisableEventCurrencyUI();
		}
	}

	public void CheckExplorerPointEventFlag()
	{
		if (!IsExplorerPointEventEnable() && !FriendIslandController.In())
		{
			UIController.sInstance.DisableEventCurrencyUI();
		}
	}

	public void CheckFunassyiOrderEventFlag()
	{
		if (!IsFunassyiOrderEventEnable() && FriendIslandController.In())
		{
		}
	}

	public void CheckFunassyiPearTradeFlag()
	{
		if (!IsFunassyiPearTradeEnable() && !FriendIslandController.In())
		{
			UIController.sInstance.DisableEventCurrencyUI();
		}
	}

	public void CheckPKidsCoinTradeFlag()
	{
		if (!IsPKidsCoinTradeEnable() && !FriendIslandController.In())
		{
			UIController.sInstance.DisableEventCurrencyUI();
		}
	}

	public static void UpdateShopAccessory(List<BuyableAccessoryListModel> shopAccessory)
	{
		AccessoryNetworkHelper.m_HasUpdateBuyableAccessoryList = true;
		if (shopAccessory == null)
		{
			return;
		}
		foreach (BuyableAccessoryListModel item in shopAccessory)
		{
			EL_Singleton<AccessoryManager>.GetInstance().UpdateItemLIst(item.id, item.isBuyable, item.rem);
		}
	}

	private IEnumerator _ReSetFlowerEventCurrencyText()
	{
		while (EventCurrencyCounterManager.sInstance == null)
		{
			yield return new WaitForSeconds(0.5f);
		}
		EventCurrencyCounterManager.sInstance.SetEventCurrencyText(FlowerPointEventController.I.m_SaveData.point.ToString());
		yield return null;
	}

	private IEnumerator _ReSetExplorerEventCurrencyText()
	{
		while (EventCurrencyCounterManager.sInstance == null)
		{
			yield return new WaitForSeconds(0.5f);
		}
		EventCurrencyCounterManager.sInstance.SetEventCurrencyText(ExplorerPointEventController.I.m_SaveData.point.ToString());
		yield return null;
	}

	private IEnumerator _ReSetFunassyiPearEventCurrencyText()
	{
		while (EventCurrencyCounterManager.sInstance == null)
		{
			yield return new WaitForSeconds(0.5f);
		}
		EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PEARFUNASSYI).ToString());
		yield return null;
	}

	private IEnumerator _ReSetPKidsCoinEventCurrencyText()
	{
		while (EventCurrencyCounterManager.sInstance == null)
		{
			yield return new WaitForSeconds(0.5f);
		}
		EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PKIDSCOIN).ToString());
		yield return null;
	}

	private void UpdateFlowerPointEventObjects()
	{
		if (IsFlowerPointEventEnable())
		{
			if (FlowerPointEventController.I.IsNewEvent(FLOWER_POINT_EVENT.key))
			{
				FlowerPointEventController.I.Initialize(FLOWER_POINT_EVENT.key);
			}
			sInstance.StartCoroutine(sInstance._ReSetFlowerEventCurrencyText());
		}
	}

	private void UpdateExplorerPointEventObjects()
	{
		if (IsExplorerPointEventEnable())
		{
			if (ExplorerPointEventController.I.IsNewEvent(EXPLORER_POINT_EVENT.key))
			{
				ExplorerPointEventController.I.Initialize(EXPLORER_POINT_EVENT.key);
			}
			sInstance.StartCoroutine(sInstance._ReSetExplorerEventCurrencyText());
		}
	}

	private void UpdateFunassyiPearEventObjects()
	{
		if (IsFunassyiPearTradeEnable())
		{
			sInstance.StartCoroutine(sInstance._ReSetFunassyiPearEventCurrencyText());
		}
	}

	private void UpdatePKidsCoinEventObjects()
	{
		if (IsPKidsCoinTradeEnable())
		{
			sInstance.StartCoroutine(sInstance._ReSetPKidsCoinEventCurrencyText());
		}
	}

	public void UpdateEventUI()
	{
		UpdateFlowerPointEventObjects();
		UpdateExplorerPointEventObjects();
		UpdateFunassyiPearEventObjects();
		UpdatePKidsCoinEventObjects();
		if (!FriendIslandController.In())
		{
			UIController.sInstance.SetEventCurrencyUI();
		}
	}
}
