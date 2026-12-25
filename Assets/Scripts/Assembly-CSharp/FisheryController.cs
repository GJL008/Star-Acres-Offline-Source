using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FisheryController : MonoBehaviour
{
	public static FisheryController sInstance;

	[SerializeField]
	public SortedDictionary<string, FisheryModel.BoatInfo> m_BoatList = new SortedDictionary<string, FisheryModel.BoatInfo>();

	[SerializeField]
	public SortedDictionary<string, FisheryModel.RouteInfo> m_RouteList = new SortedDictionary<string, FisheryModel.RouteInfo>();

	public ItemList m_UsingBoat = ItemList.NONE;

	public ItemList m_UsingRoute = ItemList.NONE;

	public bool m_HasExtended;

	[SerializeField]
	public FisheryBoatParam m_FisheryBoatParam;

	[SerializeField]
	public FisheryRouteParam m_FisheryRouteParam;

	[SerializeField]
	public FisheryResultParam m_FisheryResultParam;

	[SerializeField]
	private GameObject m_HarborLocator;

	[SerializeField]
	public GameObject m_FishingPointBack;

	[SerializeField]
	private GameObject m_FisheryHarbor;

	[SerializeField]
	private ExtendBuildingObject m_BrokenFisheryHarbor;

	[SerializeField]
	public GameObject m_Bollard;

	[SerializeField]
	private GameObject m_ChangeBoatParticle;

	[SerializeField]
	public FisheryManager m_FisheryManager;

	[SerializeField]
	private Vector3 extendedBookPosition = new Vector3(-5f, 7.75f, 2f);

	public Dictionary<string, FisheryModel.BoatInfo> m_BoatListIndexSorted
	{
		get
		{
			Dictionary<string, FisheryModel.BoatInfo> dictionary = new Dictionary<string, FisheryModel.BoatInfo>();
			List<FisheryRouteParam.Param> fISHERY_ROUTE_PARAMS = FisherySettings.FISHERY_ROUTE_PARAMS;
			for (int i = 0; i < fISHERY_ROUTE_PARAMS.Count; i++)
			{
				string text = "FISHERYBOAT" + (i + 1);
				if (m_RouteList != null && m_BoatList.ContainsKey(text))
				{
					dictionary.Add(text.ToString(), m_BoatList[text]);
				}
			}
			return dictionary;
		}
	}

	public Dictionary<string, FisheryModel.RouteInfo> m_RouteListIndexSorted
	{
		get
		{
			Dictionary<string, FisheryModel.RouteInfo> dictionary = new Dictionary<string, FisheryModel.RouteInfo>();
			List<FisheryRouteParam.Param> fISHERY_ROUTE_PARAMS = FisherySettings.FISHERY_ROUTE_PARAMS;
			for (int i = 0; i < fISHERY_ROUTE_PARAMS.Count(); i++)
			{
				string key = "FISHERYMAP" + (i + 1);
				if (m_RouteList != null && m_RouteList.ContainsKey(key))
				{
					dictionary.Add(key, m_RouteList[key]);
				}
			}
			return dictionary;
		}
	}

	private void Awake()
	{
		sInstance = this;
	}

	public void UnlockFishery()
	{
		if (FishingController.sInstance.HasExtended())
		{
			m_HarborLocator.SetActive(true);
			m_FishingPointBack.SetActive(false);
		}
		else
		{
			m_HarborLocator.SetActive(false);
			m_FishingPointBack.SetActive(false);
		}
	}

	public void LockFishery()
	{
		if (FishingController.sInstance.HasExtended())
		{
			m_HarborLocator.SetActive(false);
			m_FishingPointBack.SetActive(true);
		}
		else
		{
			m_HarborLocator.SetActive(false);
			m_FishingPointBack.SetActive(false);
		}
	}

	public void OnFunctionInfoLoaded()
	{
		UnlockFishery();
	}

	public void OnFriendFunctionInfoLoaded()
	{
		UnlockFishery();
	}

	public FisheryBoatParam.Param GetBoatParamByName(ItemList boat)
	{
		List<FisheryBoatParam.Param> fISHERY_BOAT_PARAMS = FisherySettings.FISHERY_BOAT_PARAMS;
		foreach (FisheryBoatParam.Param item in fISHERY_BOAT_PARAMS)
		{
			if (item.Name == boat)
			{
				return item;
			}
		}
		return null;
	}

	public FisheryBoatParam.Param GetUsingBoatParamByName()
	{
		return GetBoatParamByName(m_UsingBoat);
	}

	public FisheryRouteParam.Param GetRouteParamByRouteAndBoatName(ItemList routeName, ItemList boatName)
	{
		List<FisheryRouteParam.Param> fISHERY_ROUTE_PARAMS = FisherySettings.FISHERY_ROUTE_PARAMS;
		foreach (FisheryRouteParam.Param item in fISHERY_ROUTE_PARAMS)
		{
			if (item.Name == routeName && item.BoatName == boatName)
			{
				return item;
			}
		}
		return null;
	}

	public FisheryRouteParam.Param GetRouteParamByRouteName(ItemList routeName)
	{
		return GetRouteParamByRouteAndBoatName(routeName, m_UsingBoat);
	}

	public int GetTimeByName(ItemList routeName)
	{
		int num = 0;
		FisheryRouteParam.Param routeParamByRouteName = GetRouteParamByRouteName(routeName);
		if (routeParamByRouteName != null)
		{
			return routeParamByRouteName.FisheryTime;
		}
		return 0;
	}

	public ItemList GetNextBoatInShop()
	{
		Dictionary<string, FisheryModel.BoatInfo> boatListIndexSorted = m_BoatListIndexSorted;
		foreach (KeyValuePair<string, FisheryModel.BoatInfo> item in boatListIndexSorted)
		{
			if (!item.Value.isBuy)
			{
				return GameController.GetItemNameByName(item.Key);
			}
		}
		return ItemList.NONE;
	}

	public FisheryBoatParam.Param GetNextBoatParamInShop()
	{
		ItemList nextBoatInShop = GetNextBoatInShop();
		if (nextBoatInShop == ItemList.NONE)
		{
			return null;
		}
		return GetBoatParamByName(nextBoatInShop);
	}

	public bool IsUnlockBoat(ItemList boat)
	{
		FisheryBoatParam.Param boatParamByName = GetBoatParamByName(boat);
		if (boatParamByName == null)
		{
			return true;
		}
		return boatParamByName.UnlockFishingLevel <= FishingController.GetLevel();
	}

	public Dictionary<ItemList, float> GetResultItemListByRouteName(ItemList route)
	{
		Dictionary<ItemList, float> dictionary = new Dictionary<ItemList, float>();
		List<FisheryResultParam.Param> fISHERY_RESULT_PARAMS = FisherySettings.FISHERY_RESULT_PARAMS;
		if (route != ItemList.NONE)
		{
			foreach (FisheryResultParam.Param item in fISHERY_RESULT_PARAMS)
			{
				if (item.Name == route)
				{
					dictionary.Add(item.FishName, item.Rate);
				}
			}
		}
		return dictionary;
	}

	public Dictionary<ItemList, float> GetResultItemListByUsingRoute()
	{
		return GetResultItemListByRouteName(m_UsingRoute);
	}

	public static int GetBoatCount(string boatName)
	{
		if (sInstance.m_BoatList.ContainsKey(boatName))
		{
			return sInstance.m_BoatList[boatName].count;
		}
		return 0;
	}

	public static int GetUsingBoatCount()
	{
		return GetBoatCount(sInstance.m_UsingBoat.ToString());
	}

	public static bool GetBoatBuyStatus(string boatName)
	{
		if (!sInstance.m_BoatList.ContainsKey(boatName))
		{
			return false;
		}
		return sInstance.m_BoatList[boatName].isBuy;
	}

	public bool IsFisheryBoatItem(ItemList item)
	{
		return sInstance.GetBoatParamByName(item) != null;
	}

	public void ShowHarborOrFishingPointBack()
	{
		if (FishingController.sInstance.HasExtended())
		{
			m_HarborLocator.SetActive(true);
			m_FishingPointBack.SetActive(false);
		}
		else
		{
			m_HarborLocator.SetActive(false);
			m_FishingPointBack.SetActive(false);
		}
	}

	public void UnlockFishing(bool isFirst = false)
	{
		m_BrokenFisheryHarbor.gameObject.SetActive(false);
		m_FisheryHarbor.gameObject.SetActive(true);
		if (isFirst)
		{
			CreateBoatSaveData();
			BuyBoat("FISHERYBOAT1");
			ChangeUsingBoat();
		}
		Transform transform = GameObject.Find("Game").transform.Find("FishingPointLocater/FishingPoint/Book");
		transform.localPosition = extendedBookPosition;
		m_HasExtended = true;
	}

	public void LockFishing()
	{
		m_BrokenFisheryHarbor.gameObject.SetActive(true);
		m_FisheryHarbor.gameObject.SetActive(false);
	}

	public ItemList GetLatestBoat()
	{
		Dictionary<string, FisheryModel.BoatInfo> boatListIndexSorted = sInstance.m_BoatListIndexSorted;
		string text = string.Empty;
		foreach (KeyValuePair<string, FisheryModel.BoatInfo> item in boatListIndexSorted)
		{
			if (!item.Value.isBuy)
			{
				break;
			}
			text = item.Key;
		}
		if (text == string.Empty)
		{
			return ItemList.NONE;
		}
		return GameController.GetItemNameByName(text);
	}

	public void ChangeUsingBoat(bool isLoad = false)
	{
		ItemList latestBoat = GetLatestBoat();
		if (m_UsingBoat != latestBoat && m_FisheryManager.m_StartFisheryTime == 0L)
		{
			if (FisheryManager.IsUsingBoatRepairing())
			{
				FisheryManager.RepairUsingBoat();
			}
			m_UsingBoat = latestBoat;
			CreateRouteListByUsingBoat();
			if (isLoad)
			{
				DisplayUsingBoat();
			}
			else
			{
				StartCoroutine(WaitDisplayUsingBoat());
			}
		}
	}

	private IEnumerator WaitDisplayUsingBoat()
	{
		int[] particlePosMapID = new int[6] { 270, 271, 272, 300, 301, 302 };
		Vector3 offset = new Vector3(-16.5f, 12f, 6f);
		for (int i = 0; i < particlePosMapID.Length; i++)
		{
			GameObject particle = Object.Instantiate(m_ChangeBoatParticle);
			particle.transform.position = MapController.GetPositionByMapID(particlePosMapID[i]) + offset;
			OneShot oneshot = particle.GetComponent<OneShot>();
			if (oneshot != null)
			{
				oneshot.SetOneShot(1.8f);
			}
		}
		yield return new WaitForSeconds(0.5f);
		DisplayUsingBoat();
	}

	public void DisplayUsingBoat()
	{
		foreach (KeyValuePair<string, FisheryModel.BoatInfo> item in m_BoatListIndexSorted)
		{
			Transform transform = m_FisheryManager.transform.Find(item.Key);
			if (!(transform == null))
			{
				if (GameController.GetItemNameByName(item.Key) == m_UsingBoat)
				{
					transform.gameObject.SetActive(true);
				}
				else
				{
					transform.gameObject.SetActive(false);
				}
			}
		}
	}

	public static void BuyBoat(string boatName)
	{
		ItemListParam.InnerClass item;
		if (GameController.TryGetItemByName(boatName, out item))
		{
			if (sInstance.m_BoatList.ContainsKey(boatName))
			{
				sInstance.m_BoatList[boatName].isBuy = true;
				return;
			}
			sInstance.m_BoatList.Add(boatName, new FisheryModel.BoatInfo
			{
				isBuy = true
			});
		}
	}

	public static void CreateRouteListByUsingBoat()
	{
		List<FisheryRouteParam.Param> fISHERY_ROUTE_PARAMS = FisherySettings.FISHERY_ROUTE_PARAMS;
		foreach (FisheryRouteParam.Param item2 in fISHERY_ROUTE_PARAMS)
		{
			if (item2.BoatName == sInstance.m_UsingBoat)
			{
				ItemListParam.InnerClass item = new ItemListParam.InnerClass();
				if (GameController.TryGetItemByName(item2.Name.ToString(), out item) && !sInstance.m_RouteList.ContainsKey(item2.Name.ToString()))
				{
					sInstance.m_RouteList.Add(item2.Name.ToString(), new FisheryModel.RouteInfo());
				}
			}
		}
	}

	public static void UseUsingBoat()
	{
		sInstance.m_BoatList[sInstance.m_UsingBoat.ToString()].count--;
	}

	public GameObject GetUsingBoatObject()
	{
		if (m_UsingBoat != ItemList.NONE)
		{
			return m_FisheryManager.transform.Find(m_UsingBoat.ToString()).gameObject;
		}
		return null;
	}

	public bool HasBoughtBoatBeforeRank(ItemList item)
	{
		return item == ItemList.FISHERYBOAT1 || (item == ItemList.FISHERYBOAT2 && m_BoatListIndexSorted[ItemList.FISHERYBOAT1.ToString()].isBuy) || (item == ItemList.FISHERYBOAT3 && m_BoatListIndexSorted[ItemList.FISHERYBOAT2.ToString()].isBuy);
	}

	public void CreateBoatSaveData()
	{
		List<FisheryBoatParam.Param> fISHERY_BOAT_PARAMS = FisherySettings.FISHERY_BOAT_PARAMS;
		foreach (FisheryBoatParam.Param item2 in fISHERY_BOAT_PARAMS)
		{
			ItemListParam.InnerClass item = new ItemListParam.InnerClass();
			if (GameController.TryGetItemByName(item2.Name.ToString(), out item))
			{
				sInstance.m_BoatList.Add(item2.Name.ToString(), new FisheryModel.BoatInfo
				{
					count = item2.MaxUseCount
				});
			}
		}
	}

	public void SetSaveDataToFishing(string item, string route, bool isFishing, string time, int richLevel)
	{
		if (!string.IsNullOrEmpty(item) && !string.IsNullOrEmpty(route))
		{
			if (item != ItemList.NONE.ToString())
			{
				sInstance.m_UsingBoat = GameController.GetItemNameByName(item);
			}
			if (route != ItemList.NONE.ToString())
			{
				sInstance.m_UsingRoute = GameController.GetItemNameByName(route);
				m_FisheryManager.m_FisheryTime = sInstance.GetRouteParamByRouteName(sInstance.m_UsingRoute).FisheryTime;
			}
			if (m_FisheryManager != null)
			{
				m_FisheryManager.FisheryFlag = isFishing;
				m_FisheryManager.m_StartFisheryTime = long.Parse(time);
				m_FisheryManager.m_richLevel = richLevel;
			}
			if (sInstance.m_UsingBoat == ItemList.NONE)
			{
				ChangeUsingBoat(true);
			}
			else
			{
				DisplayUsingBoat();
			}
			if (m_FisheryManager != null && (isFishing || m_FisheryManager.m_StartFisheryTime != 0L))
			{
				int needPeople = sInstance.GetRouteParamByRouteName(sInstance.m_UsingRoute).NeedPeople;
				m_FisheryManager.m_Cats = sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>().ResumeAddCatController(needPeople);
				m_FisheryManager.Fishing();
			}
		}
	}

	public FisheryModel.FishingInfo GetFishingInfo()
	{
		FisheryModel.FishingInfo fishingInfo = new FisheryModel.FishingInfo();
		fishingInfo.boat = sInstance.m_UsingBoat.ToString();
		fishingInfo.route = sInstance.m_UsingRoute.ToString();
		if (m_HasExtended)
		{
			fishingInfo.isFishing = m_FisheryManager.FisheryFlag;
			fishingInfo.startTime = m_FisheryManager.m_StartFisheryTime.ToString();
			fishingInfo.richLevel = m_FisheryManager.m_richLevel;
		}
		else
		{
			fishingInfo.isFishing = false;
			fishingInfo.startTime = "0";
			fishingInfo.richLevel = 0;
		}
		return fishingInfo;
	}

	public void SetSaveDataToBrokenInfo(long startTime, bool hasExtended)
	{
		m_BrokenFisheryHarbor.SetSaveData(startTime, hasExtended);
		m_HasExtended = hasExtended;
		if (hasExtended)
		{
			UnlockFishing();
		}
		else
		{
			LockFishing();
		}
	}

	public FisheryModel.BrokenInfo GetBrokenInfo()
	{
		FisheryModel.BrokenInfo brokenInfo = new FisheryModel.BrokenInfo();
		brokenInfo.extendStartTime = m_BrokenFisheryHarbor.GetExtendStartTime().ToString();
		brokenInfo.hasExtended = m_BrokenFisheryHarbor.HasExtended();
		return brokenInfo;
	}

	public void SetSaveDataToBoatInfo(string itemName, Dictionary<string, FisheryModel.BoatInfo> boatList)
	{
		m_BoatList = new SortedDictionary<string, FisheryModel.BoatInfo>();
		if (itemName != ItemList.NONE.ToString() && !string.IsNullOrEmpty(itemName))
		{
			sInstance.m_UsingBoat = GameController.GetItemNameByName(itemName);
		}
		foreach (KeyValuePair<string, FisheryModel.BoatInfo> boat in boatList)
		{
			m_BoatList.Add(boat.Key, new FisheryModel.BoatInfo
			{
				isBuy = boat.Value.isBuy,
				count = boat.Value.count,
				time = boat.Value.time
			});
		}
		foreach (KeyValuePair<string, FisheryModel.BoatInfo> boat2 in boatList)
		{
			if (boat2.Value.count == 0)
			{
				m_FisheryManager.transform.Find(boat2.Key).GetComponent<FisheryBoat>().SetActiveBrokenTexture(true);
				Tutorial_RepairFishery.OnBrokenBoat();
				Tutorial_RepairFishery.OnCloseDialog();
			}
			else
			{
				m_FisheryManager.transform.Find(boat2.Key).GetComponent<FisheryBoat>().SetActiveBrokenTexture(false);
			}
			if (boat2.Key == sInstance.m_UsingBoat.ToString())
			{
				long num = long.Parse(boat2.Value.time);
				long num2 = sInstance.GetUsingBoatParamByName().RepairTime;
				if (num != 0L)
				{
					m_FisheryManager.m_RepairStartTime = num;
					m_FisheryManager.m_RepairTime = num2;
					m_FisheryManager.m_IsReparBoat = true;
					FisheryManager.RepairingUsingBoat();
					CatController.ResumeBoatRepair(m_FisheryManager);
				}
			}
		}
	}

	public Dictionary<string, FisheryModel.BoatInfo> GetBoatInfo()
	{
		foreach (KeyValuePair<string, FisheryModel.BoatInfo> boat in m_BoatList)
		{
			if (boat.Key == m_UsingBoat.ToString())
			{
				m_BoatList[boat.Key].time = m_FisheryManager.m_RepairStartTime.ToString();
			}
			else
			{
				m_BoatList[boat.Key].time = "0";
			}
		}
		return sInstance.m_BoatListIndexSorted;
	}

	public void SetSaveDataToRouteInfo(Dictionary<string, FisheryModel.RouteInfo> routeList)
	{
		m_RouteList = new SortedDictionary<string, FisheryModel.RouteInfo>();
		foreach (KeyValuePair<string, FisheryModel.RouteInfo> route in routeList)
		{
			m_RouteList.Add(route.Key, new FisheryModel.RouteInfo
			{
				hasTapped = route.Value.hasTapped
			});
		}
	}

	public Dictionary<string, FisheryModel.RouteInfo> GetRouteInfo()
	{
		return sInstance.m_RouteListIndexSorted;
	}

	public int IsSeaFish(ItemList item)
	{
		List<FisheryResultParam.Param> fISHERY_RESULT_PARAMS = FisherySettings.FISHERY_RESULT_PARAMS;
		if (fISHERY_RESULT_PARAMS == null || fISHERY_RESULT_PARAMS.Count == 0)
		{
			return 0;
		}
		FisheryResultParam.Param param = null;
		for (int i = 0; i < fISHERY_RESULT_PARAMS.Count; i++)
		{
			if (fISHERY_RESULT_PARAMS[i].FishName == item && fISHERY_RESULT_PARAMS[i].Sea == 1)
			{
				return 1;
			}
		}
		return 0;
	}

	public ItemList GetSeaKind(ItemList item)
	{
		List<FisheryResultParam.Param> fISHERY_RESULT_PARAMS = FisherySettings.FISHERY_RESULT_PARAMS;
		if (fISHERY_RESULT_PARAMS == null || fISHERY_RESULT_PARAMS.Count == 0)
		{
			return ItemList.NONE;
		}
		FisheryResultParam.Param param = null;
		for (int i = 0; i < fISHERY_RESULT_PARAMS.Count; i++)
		{
			if (fISHERY_RESULT_PARAMS[i].FishName == item)
			{
				return fISHERY_RESULT_PARAMS[i].Name;
			}
		}
		return ItemList.NONE;
	}
}
