using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FishingController : MonoBehaviour
{
	[Serializable]
	public class TutorialParam
	{
		public int UnlockLevel = 30;

		public ItemList PresentRod = ItemList.FISHROD1;

		public ItemList PresentBait = ItemList.FISHBAIT1;

		public int PresentBaitNum = 10;

		public int CreateBaitLevel = 3;

		public int NewRodLevel = 2;

		public int OrderLimitLevel = 3;

		public int OrderLimitExp = 100;

		public int GoldFishLevel = 2;

		public int GoldFishExp = 15;
	}

	public static FishingController sInstance;

	public static Fish m_TargetFish;

	public static int[] m_FishOrderVisitorCountOffset = new int[2] { 2, 3 };

	[SerializeField]
	public Dictionary<string, float> m_FishDictionaryList = new Dictionary<string, float>();

	[SerializeField]
	public Dictionary<string, FishingModel.FishRecord> m_FishRecordList = new Dictionary<string, FishingModel.FishRecord>();

	[SerializeField]
	public SortedDictionary<string, FishingModel.RodInfo> m_RodList = new SortedDictionary<string, FishingModel.RodInfo>();

	public int m_FishingLevel;

	public int m_FishingExp;

	public ItemList m_UsingRod;

	public bool m_LvUpFlag;

	public int m_DummyLevel;

	[HideInInspector]
	public FishingPoint m_FishingPoint;

	[HideInInspector]
	public ExtendBuildingObject m_BrokenFishingPoint;

	[HideInInspector]
	public GameObject m_FishingRepairPoint;

	[HideInInspector]
	public GameObject m_LureShop;

	public float LimitMinSpeed = 7f;

	public float LimitMaxSpeed = 14f;

	public float LimitGaugeDec = 0.001f;

	private List<GameObject> m_HideUIList = new List<GameObject>();

	public long RAREFISH_SPAWN_INTERVAL = 86400L;

	public long RAREFISH_LATEST_GET_TIME;

	[SerializeField]
	public TutorialParam m_TutorialParam = new TutorialParam();

	[SerializeField]
	private FishingRodRepairer m_RodRepairer;

	private Dictionary<string, Action<ItemList>> m_RepairFinishNotifies = new Dictionary<string, Action<ItemList>>();

	[SerializeField]
	public FishingModel.Event m_Event = new FishingModel.Event();

	public int m_EventNumber;

	public int m_EventCount;

	public float m_EventLength;

	public int m_EventGetPresentNum;

	private bool m_FinishCameraMove;

	private bool m_FinishTouch;

	[SerializeField]
	private FishMoveParam fishMoveParam;

	[SerializeField]
	private FishFightParam fishFightParam;

	[SerializeField]
	public FishingBaitParam fishBaitParam;

	[SerializeField]
	public FishListParam fishParams;

	[SerializeField]
	public FishingRodParam fishRodParam;

	[SerializeField]
	public FishingLevelParam fishingLevelParam;

	private Dictionary<string, FishingBaitParam.Param> m_CachedFishBaitParam = new Dictionary<string, FishingBaitParam.Param>();

	public Dictionary<string, FishingModel.RodInfo> m_RodListIndexSorted
	{
		get
		{
			Dictionary<string, FishingModel.RodInfo> dictionary = new Dictionary<string, FishingModel.RodInfo>();
			for (int i = 0; i < fishRodParam.Params.Count(); i++)
			{
				string key = "FISHROD" + (i + 1);
				if (m_RodList != null && m_RodList.ContainsKey(key))
				{
					dictionary.Add(key, m_RodList[key]);
				}
			}
			return dictionary;
		}
	}

	private void Awake()
	{
		sInstance = this;
		FishingBaitParam.Param[] array = fishBaitParam.Params;
		foreach (FishingBaitParam.Param param in array)
		{
			m_CachedFishBaitParam.Add(param.Name.ToString(), param);
		}
		_CollectHideUIObject();
		_SetUpGameObjects();
	}

	private void _CollectHideUIObject()
	{
		Transform transform = GameObject.Find("UI").transform;
		string[] array = new string[9] { "Experience", "ShutterParent", "CatCount", "Ruby", "Money", "SHOP", "PresentBox", "OrderLine", "EventCurrency" };
		string[] array2 = array;
		foreach (string text in array2)
		{
			GameObject gameObject = transform.Find(text).gameObject;
			if (gameObject != null)
			{
				m_HideUIList.Add(gameObject);
			}
		}
	}

	private void _SetUpGameObjects()
	{
		Transform transform = GameObject.Find("Game").transform.Find("FishingPointLocater/FishingPoint");
		if (transform != null)
		{
			m_FishingPoint = transform.GetComponent<FishingPoint>();
		}
		Transform transform2 = GameObject.Find("Game").transform.Find("FishingPointLocater/BrokenFishingPoint");
		if (transform2 != null)
		{
			m_BrokenFishingPoint = transform2.GetComponent<ExtendBuildingObject>();
		}
	}

	public void SetFishRecord(FishListParam.InnerClass fishInfo, float fishSize, int missCount)
	{
		FishingModel.FishRecord value = new FishingModel.FishRecord();
		if (m_FishRecordList.TryGetValue(fishInfo.Name.ToString(), out value))
		{
			if (fishSize > value.size)
			{
				m_FishRecordList[fishInfo.Name.ToString()].size = fishSize;
			}
		}
		else
		{
			FishingModel.FishRecord fishRecord = new FishingModel.FishRecord();
			fishRecord.size = fishSize;
			fishRecord.isNew = true;
			value = fishRecord;
			m_FishRecordList.Add(fishInfo.Name.ToString(), value);
		}
		m_FishRecordList[fishInfo.Name.ToString()].count++;
		m_FishRecordList[fishInfo.Name.ToString()] = FishingAchievement.CheckAchievement(m_FishRecordList[fishInfo.Name.ToString()], fishInfo, GetEquipRod(), missCount);
	}

	public void SetFisheryFishRecord(FishListParam.InnerClass fishInfo, float fishSize)
	{
		FishingModel.FishRecord value = new FishingModel.FishRecord();
		if (m_FishRecordList.TryGetValue(fishInfo.Name.ToString(), out value))
		{
			if (fishSize > value.size)
			{
				m_FishRecordList[fishInfo.Name.ToString()].size = fishSize;
			}
		}
		else
		{
			FishingModel.FishRecord fishRecord = new FishingModel.FishRecord();
			fishRecord.size = fishSize;
			fishRecord.isNew = true;
			value = fishRecord;
			m_FishRecordList.Add(fishInfo.Name.ToString(), value);
		}
		m_FishRecordList[fishInfo.Name.ToString()].count++;
		m_FishRecordList[fishInfo.Name.ToString()] = FishingAchievement.CheckFisheryAchievement(m_FishRecordList[fishInfo.Name.ToString()], fishInfo);
	}

	public static void SetFishRecord(FishingModel.FishRecord record, ItemList fishName)
	{
		if (sInstance.m_FishRecordList.Any((KeyValuePair<string, FishingModel.FishRecord> c) => c.Key == fishName.ToString()))
		{
			sInstance.m_FishRecordList[fishName.ToString()] = record;
		}
	}

	public static FishingModel.FishRecord GetFishRecord(ItemList fish)
	{
		FishingModel.FishRecord value = new FishingModel.FishRecord();
		if (sInstance.m_FishRecordList.TryGetValue(fish.ToString(), out value))
		{
			return value;
		}
		return null;
	}

	public void SetDefaultUIView(bool isOn, bool isShutterIgnored = false)
	{
		foreach (GameObject hideUI in m_HideUIList)
		{
			if (hideUI.name == "EventCurrency")
			{
				if (isOn)
				{
					if (EventController.IsPKidsCoinTradeEnable())
					{
						hideUI.SetActive(true);
					}
					else
					{
						hideUI.SetActive(false);
					}
				}
				else
				{
					hideUI.SetActive(false);
				}
			}
			else if ((!(hideUI.name == "ShutterParent") || !isShutterIgnored) && (!(hideUI.name == "PresentBox") || UIController.m_HasPresent))
			{
				hideUI.SetActive(isOn);
			}
		}
	}

	public static void AddBaitCount(string baitName, int count)
	{
	}

	public static FishMoveParam.Param GetFishMoveParam(string name)
	{
		FishMoveParam.Param paramByName = sInstance.fishMoveParam.GetParamByName(name);
		return (FishMoveParam.Param)paramByName.Clone();
	}

	public static FishFightParam.Param GetFishFightParam(string name)
	{
		FishFightParam.Param paramByName = sInstance.fishFightParam.GetParamByName(name);
		return (FishFightParam.Param)paramByName.Clone();
	}

	public static FishingBaitParam.Param GetBaitParam(string name)
	{
		if (sInstance.m_CachedFishBaitParam.ContainsKey(name))
		{
			return sInstance.m_CachedFishBaitParam[name];
		}
		return null;
	}

	public static FishListParam.InnerClass[] GetFishParam(FishRare rare, BaitName baitName)
	{
		return sInstance.fishParams.Param.Where((FishListParam.InnerClass param) => param.Rare == rare && Array.IndexOf(param.Bait, baitName) != -1).ToArray();
	}

	public static FishListParam.InnerClass GetFishParam(ItemList item)
	{
		for (int i = 0; i < sInstance.fishParams.Param.Length; i++)
		{
			if (sInstance.fishParams.Param[i].Name == item)
			{
				return sInstance.fishParams.Param[i];
			}
		}
		return null;
	}

	public static FishingRodParam.Param GetRodParam(ItemList name)
	{
		return sInstance.fishRodParam.GetParamByName(name);
	}

	public static FishingLevelParam.Param GetFishingLevelParam(int level)
	{
		return sInstance.fishingLevelParam.GetParamByLevel(level);
	}

	public static bool IsUnlockBait(ItemList bait)
	{
		FishingBaitParam.Param baitParam = GetBaitParam(bait.ToString());
		if (baitParam == null)
		{
			return true;
		}
		return baitParam.UnlockLevel <= GetLevel();
	}

	public static void BuyRod(string rodName)
	{
		ItemListParam.InnerClass item;
		if (GameController.TryGetItemByName(rodName, out item))
		{
			sInstance.m_RodList.Add(rodName, new FishingModel.RodInfo
			{
				isBuy = true,
				count = GetRodParam(item.ObjectName).MaxCount,
				time = string.Empty
			});
		}
	}

	public static bool GetRodBuyStatus(string rodName)
	{
		if (!sInstance.m_RodList.ContainsKey(rodName))
		{
			return false;
		}
		return sInstance.m_RodList[rodName].isBuy;
	}

	public static int GetRodCount(string rodName)
	{
		if (!sInstance.m_RodList.ContainsKey(rodName))
		{
			return 0;
		}
		return sInstance.m_RodList[rodName].count;
	}

	public static void StartRepairRod(ItemList rodItem)
	{
		sInstance.m_RodRepairer.StartRepair(rodItem);
	}

	public static string GetRepairTime(string rodName)
	{
		return sInstance.m_RodRepairer.GetRepairFinishTime(GameController.GetItemNameByName(rodName));
	}

	public static bool IsRodRepairing(string rodName)
	{
		return sInstance.m_RodRepairer.IsRepairering(GameController.GetItemNameByName(rodName));
	}

	public static bool IsRepairingRodExist()
	{
		return sInstance.m_RodRepairer.IsExistRepairingRod();
	}

	public static bool IsRodBroken(string rodName)
	{
		return sInstance.m_RodRepairer.IsRodBroken(GameController.GetItemNameByName(rodName));
	}

	public static bool HasEquipableRod()
	{
		foreach (FishingModel.RodInfo value in sInstance.m_RodList.Values)
		{
			if (value.count != 0)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsCurrentRodBroken()
	{
		return sInstance.m_RodRepairer.IsRodBroken(sInstance.m_UsingRod);
	}

	public static int GetUsingRodIndex()
	{
		int num = 0;
		foreach (string key in sInstance.m_RodList.Keys)
		{
			if (sInstance.m_UsingRod.ToString() == key)
			{
				break;
			}
			num++;
		}
		Debug.Log("GetUsingRodIndex " + num);
		return num;
	}

	public static ItemList GetRepairingRod()
	{
		return sInstance.m_RodRepairer.GetRepairingRod();
	}

	public static void SkipRepairTime(ItemList rodItem)
	{
		sInstance.m_RodRepairer.FinishRepairRod(rodItem);
	}

	public static void ResumeRodRepaier()
	{
		sInstance.m_RodRepairer.ResumeRepair();
	}

	public static void AbortFishing()
	{
		sInstance.m_FishingPoint.AbortFishing();
	}

	public static FishingRodParam.Param GetSuperordinateRod(FishingRodParam.Param a, FishingRodParam.Param b)
	{
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)a.Name];
		ItemListParam.InnerClass innerClass2 = GameController.sInstance.m_ItemList.Param[(int)b.Name];
		if (innerClass.WaitTime < innerClass2.WaitTime)
		{
			return b;
		}
		return a;
	}

	public static ItemList GetBuyableRod(bool isCoinOnly = true, bool isSuperordinateOnly = true)
	{
		FishingRodParam.Param rodParam = GetRodParam(sInstance.m_UsingRod);
		FishingRodParam.Param[] array = sInstance.fishRodParam.Params;
		foreach (FishingRodParam.Param param in array)
		{
			if ((!isCoinOnly || 0 >= GameController.GetRubyPrice(param.Name)) && sInstance.m_FishingLevel >= param.UnlockFishingLevel && (!isSuperordinateOnly || GetSuperordinateRod(rodParam, param) != rodParam) && !sInstance.m_RodList.ContainsKey(param.Name.ToString()))
			{
				return param.Name;
			}
		}
		return ItemList.NONE;
	}

	public static ItemList GetSuperordinateRod()
	{
		FishingRodParam.Param rodParam = GetRodParam(sInstance.m_UsingRod);
		foreach (string key in sInstance.m_RodList.Keys)
		{
			FishingRodParam.Param rodParam2 = GetRodParam(GameController.GetItemNameByName(key));
			if (GetSuperordinateRod(rodParam, rodParam2) == rodParam)
			{
				continue;
			}
			return rodParam2.Name;
		}
		return ItemList.NONE;
	}

	public static void UseFishingRod(string rodName)
	{
		if (sInstance.m_RodList.ContainsKey(rodName))
		{
			sInstance.m_RodList[rodName].count--;
		}
	}

	public static void EquipRod(ItemList rod)
	{
		sInstance.m_UsingRod = rod;
		sInstance.m_FishingPoint.GetComponent<FishingPoint>().SetFishingRod();
	}

	public static ItemList GetEquipRod()
	{
		return sInstance.m_UsingRod;
	}

	public static FishingModel.RodInfo GetCurrentRodInfo()
	{
		if (sInstance.m_UsingRod != ItemList.NONE)
		{
			return sInstance.m_RodList[sInstance.m_UsingRod.ToString()];
		}
		return null;
	}

	public static bool IsUnlockRod(ItemList rod)
	{
		FishingRodParam.Param rodParam = GetRodParam(rod);
		return rodParam.UnlockFishingLevel <= GetLevel();
	}

	public static void AddLevel()
	{
		sInstance.m_FishingLevel++;
	}

	public static int GetLevel()
	{
		return sInstance.m_FishingLevel;
	}

	public void UpdateFishingUI()
	{
		FishingFightUI.sInstance.SetUpUI();
	}

	public void AddExpWithUpdateUI(int exp)
	{
		AddExp(exp);
		UpdateFishingUI();
	}

	public void AddExp(int exp)
	{
		int num = exp + GetExp();
		while (true)
		{
			FishingLevelParam.Param param = GetFishingLevelParam(GetLevel());
			if (param.Exp > num)
			{
				break;
			}
			if (GetFishingLevelParam(GetLevel() + 1) == null)
			{
				sInstance.m_FishingExp = param.Exp - 1;
				return;
			}
			sInstance.m_LvUpFlag = true;
			AddLevel();
			num -= param.Exp;
			WebRequest.sInstance.sendFishingLevelUpActionLog(GetLevel());
		}
		sInstance.m_FishingExp = num;
	}

	public static int GetExp()
	{
		return sInstance.m_FishingExp;
	}

	public static bool IsExpCounterStop()
	{
		FishingLevelParam.Param param = GetFishingLevelParam(GetLevel());
		FishingLevelParam.Param param2 = GetFishingLevelParam(GetLevel() + 1);
		return param2 == null && sInstance.m_FishingExp == param.Exp - 1;
	}

	public void SetSaveDataToBroken(long startTime, bool hasExtended)
	{
		m_BrokenFishingPoint.SetSaveData(startTime, hasExtended);
		if (hasExtended)
		{
			UnlockFishing();
		}
		else
		{
			LockFishing();
		}
	}

	public FishingModel.BrokenInfo GetBrokenInfo()
	{
		FishingModel.BrokenInfo brokenInfo = new FishingModel.BrokenInfo();
		brokenInfo.extendStartTime = m_BrokenFishingPoint.GetExtendStartTime().ToString();
		brokenInfo.hasExtended = m_BrokenFishingPoint.HasExtended();
		return brokenInfo;
	}

	public void LockFishing()
	{
		m_BrokenFishingPoint.gameObject.SetActive(true);
		m_FishingPoint.gameObject.SetActive(false);
	}

	public void UnlockFishing()
	{
		m_BrokenFishingPoint.gameObject.SetActive(false);
		m_FishingPoint.gameObject.SetActive(true);
		FisheryController.sInstance.ShowHarborOrFishingPointBack();
	}

	public bool HasExtended()
	{
		return m_BrokenFishingPoint.HasExtended();
	}

	public static void SetLvUpFlag(bool flag)
	{
		sInstance.m_LvUpFlag = flag;
	}

	public static bool GetLvUpFlag()
	{
		return sInstance.m_LvUpFlag;
	}

	public static Transform GetBaitFactory()
	{
		return GameObject.Find("Game").transform.Find("FishingPointLocater/FishingPoint/FISHBAITFACTORY");
	}

	public static Transform GetSignBoard()
	{
		return GameObject.Find("Game").transform.Find("FishingPointLocater/FishingPoint/Signboard");
	}

	public void RegisterFinishRepairingRod(string className, Action<ItemList> callback)
	{
		if (!m_RepairFinishNotifies.ContainsKey(className))
		{
			m_RepairFinishNotifies.Add(className, callback);
		}
	}

	public void OnFinishRepairingRod(ItemList rodItem)
	{
		foreach (Action<ItemList> value in m_RepairFinishNotifies.Values)
		{
			value(rodItem);
		}
	}

	public static bool IsModeFishing()
	{
		switch (sInstance.m_FishingPoint.state)
		{
		case FishingPoint.State.Fishing:
		case FishingPoint.State.Fighting:
		case FishingPoint.State.Cancel:
			return true;
		default:
			return false;
		}
	}

	public bool IsSpawnRareFish()
	{
		return GameController.GetDiffTime(RAREFISH_LATEST_GET_TIME) > RAREFISH_SPAWN_INTERVAL;
	}

	public static int GetFishingOrderLimit()
	{
		return (GetLevel() >= 6) ? m_FishOrderVisitorCountOffset[1] : m_FishOrderVisitorCountOffset[0];
	}

	public static void SetFishingEventModel(FishingModel.Event model)
	{
		sInstance.m_Event = model;
		sInstance.m_EventNumber = model.number;
		sInstance.m_EventCount = model.count;
		sInstance.m_EventLength = model.length;
		sInstance.m_EventGetPresentNum = model.getPresentNum;
		sInstance.m_FinishCameraMove = model.finishTutorialCameraMove;
		sInstance.m_FinishTouch = model.finishTutorialTouch;
	}

	public static FishingModel.Event GetFishingEventModel()
	{
		FishingModel.Event obj = new FishingModel.Event();
		obj.number = sInstance.m_EventNumber;
		obj.count = sInstance.m_EventCount;
		obj.length = sInstance.m_EventLength;
		obj.getPresentNum = sInstance.m_EventGetPresentNum;
		obj.finishTutorialCameraMove = sInstance.m_FinishCameraMove;
		obj.finishTutorialTouch = sInstance.m_FinishTouch;
		return obj;
	}

	public static bool CheckFishingEventNumber(int num)
	{
		FishingModel.Event fishingEventModel = GetFishingEventModel();
		if (fishingEventModel != null)
		{
			if (num == fishingEventModel.number)
			{
				return true;
			}
			Debug.Log("New FishingEvent");
			ResetEventCountAndLength(num);
			return false;
		}
		Debug.Log("Model is Null");
		return false;
	}

	public static void ResetEventCountAndLength(int versionId)
	{
		Debug.Log("ResetEventCountAndLength");
		FishingModel.Event fishingEventModel = GetFishingEventModel();
		if (fishingEventModel != null)
		{
			fishingEventModel.number = versionId;
			fishingEventModel.count = 0;
			fishingEventModel.length = 0f;
			fishingEventModel.getPresentNum = 0;
			SetFishingEventModel(fishingEventModel);
		}
	}

	public static void AddEventLength(float length)
	{
		sInstance.m_EventLength += length;
		Debug.Log("SumLength:" + sInstance.m_EventLength);
	}

	public static void AddEventCount()
	{
		sInstance.m_EventCount++;
		Debug.Log("SumCount:" + sInstance.m_EventCount);
	}

	public static void UpdateGetPresentNum(int count)
	{
		sInstance.m_EventGetPresentNum = count;
		Debug.Log("SumCount:" + sInstance.m_EventGetPresentNum);
	}

	public static int GetGetPresentNum()
	{
		return sInstance.m_EventGetPresentNum;
	}

	public static bool isReachToAchievement(float oldLength, float newLength)
	{
		int[] fISHING_EVENT_AIM_VALUE_ARRAY = EventController.FISHING_EVENT_AIM_VALUE_ARRAY;
		for (int i = 0; i < fISHING_EVENT_AIM_VALUE_ARRAY.Length; i++)
		{
			if (oldLength < (float)fISHING_EVENT_AIM_VALUE_ARRAY[i] && (float)fISHING_EVENT_AIM_VALUE_ARRAY[i] <= newLength)
			{
				return true;
			}
		}
		return false;
	}

	public static void FinishEventCameraMove()
	{
		sInstance.m_FinishCameraMove = true;
	}

	public static void FinishEventTouchSignBoard()
	{
		sInstance.m_FinishTouch = true;
	}

	public static void EventMoveCamera()
	{
		if (!sInstance.m_FinishCameraMove && GetSignBoard() != null)
		{
			GameController.sInstance.SetCameraPositionDiff(GetSignBoard().position);
			FinishEventCameraMove();
		}
	}
}
