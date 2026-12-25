using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FisheryManager : MonoBehaviour
{
	public enum FisheryState
	{
		NONE = -1,
		RIDING = 0,
		FISHING = 1,
		OUTFISHING = 2,
		LANDING = 3,
		FINISH = 4,
		RESULT = 5,
		END = 6
	}

	[Serializable]
	public class RouteParam
	{
		public Vector3 entryPoint;

		public List<Vector3> middlePoint;

		public Vector3 lastPoint;

		public Vector3 offset;
	}

	private const int MAX_RESULT_TYPE_COUNT = 6;

	private static FisheryManager _sInstance;

	public FisheryState m_FisheryState = FisheryState.NONE;

	public Dictionary<ItemList, int> m_DeliverableItems;

	public Dictionary<ItemList, float> m_DeliverableData = new Dictionary<ItemList, float>();

	public exSprite[] m_Deliverables;

	public float m_FisheryTime;

	public long m_StartFisheryTime;

	public float m_ElapsedTime;

	public long m_FinishFisheryTime;

	public int m_richLevel;

	public int m_EntryGrid = 330;

	public GameObject m_BuoyParent;

	public GameObject m_RepairCover;

	public GameObject m_Bollard;

	public GameObject m_BollardNotRope;

	private bool m_FisheryFlag;

	private bool m_IsWorkingCat;

	private float m_DeltaTime;

	public bool m_IsReparBoat;

	public long m_RepairStartTime;

	public float m_RepairTime;

	public float m_ElapsedRepairTime;

	private float m_DeltaRepairTime;

	[SerializeField]
	private GameObject m_RepairBoatParticle;

	[HideInInspector]
	public List<Character> m_Cats = new List<Character>();

	public List<string> fishDataDebug = new List<string>();

	private HashSet<CharacterState_WatchFishing> watchers = new HashSet<CharacterState_WatchFishing>();

	[SerializeField]
	public RouteParam m_BoatRouteParam;

	[SerializeField]
	public List<Vector3> m_WatchPoint;

	[SerializeField]
	public List<Vector3> m_WaitPoint;

	public bool FisheryFlag
	{
		get
		{
			return m_FisheryFlag;
		}
		set
		{
			m_FisheryFlag = value;
		}
	}

	public bool IsWorkingCat { get; set; }

	public static FisheryManager sInstance
	{
		get
		{
			if (_sInstance != null)
			{
				return _sInstance;
			}
			if (FisheryController.sInstance.m_FisheryManager != null)
			{
				return FisheryController.sInstance.m_FisheryManager;
			}
			GameObject gameObject = GameObject.Find("FisheryBoat");
			if (gameObject == null)
			{
				return null;
			}
			_sInstance = gameObject.GetComponent<FisheryManager>();
			return _sInstance;
		}
	}

	private void Awake()
	{
		_sInstance = this;
	}

	private void Start()
	{
		IsWorkingCat = false;
		if (m_StartFisheryTime == 0L)
		{
			return;
		}
		FisheryBoat component = FisheryController.sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>();
		if (component != null)
		{
			if (m_FisheryFlag)
			{
				SetState(FisheryState.OUTFISHING);
				component.SetPositionOutSide();
			}
			else
			{
				SetState(FisheryState.FINISH);
			}
		}
	}

	private void Update()
	{
		if (m_FisheryFlag)
		{
			Fishing();
		}
		if (FisheryController.sInstance.GetUsingBoatObject() != null && (m_FisheryState == FisheryState.FISHING || m_FisheryState == FisheryState.OUTFISHING))
		{
			if (m_BuoyParent.activeSelf)
			{
				if (Vector3.Distance(m_BuoyParent.transform.position, FisheryController.sInstance.GetUsingBoatObject().transform.position) <= 10f)
				{
					SetActiveBuoy(false);
				}
			}
			else if (Vector3.Distance(m_BuoyParent.transform.position, FisheryController.sInstance.GetUsingBoatObject().transform.position) >= 10f)
			{
				SetActiveBuoy(true);
			}
		}
		else
		{
			SetActiveBuoy(false);
		}
		if (IsUsingBoatRepairing())
		{
			SetActiveBuoy(false);
			RepairingUsingBoat();
		}
		SetActiveRope(m_FisheryState == FisheryState.NONE || m_FisheryState == FisheryState.RIDING || m_FisheryState == FisheryState.FINISH || m_FisheryState == FisheryState.RESULT || m_FisheryState == FisheryState.END);
	}

	public int GetSideDiamond()
	{
		return GameController.GetDiamondSide(FisheryController.sInstance.m_UsingBoat);
	}

	public void OnTap()
	{
		if (m_FisheryState == FisheryState.FINISH)
		{
			if (!TutorialController.IsTutorialEnd("LetsFishery") && Tutorial_LetsFishery.IsTapSandbag())
			{
				Tutorial_LetsFishery.OnTutorialSkip();
			}
			StartCoroutine(GetDeliverables());
			FisheryController.UseUsingBoat();
			if (!TutorialController.IsTutorialEnd("LetsFishery"))
			{
				Tutorial_LetsFishery.OnTapSandbag();
			}
		}
	}

	public void SetState(FisheryState state)
	{
		m_FisheryState = state;
		if (state == FisheryState.FINISH && !TutorialController.IsTutorialEnd("LetsFishery"))
		{
			Tutorial_LetsFishery.OnFinishFishing();
		}
	}

	public bool IsDisplayTime()
	{
		return m_FisheryState == FisheryState.RIDING || m_FisheryState == FisheryState.FISHING || m_FisheryState == FisheryState.OUTFISHING || m_FisheryState == FisheryState.LANDING;
	}

	public void SkipTime()
	{
		if (!IsUsingBoatRepairing())
		{
			if (m_FisheryFlag)
			{
				m_StartFisheryTime = GameController.GetNowTime() - (long)m_FisheryTime * 10000000;
			}
		}
		else if (m_IsReparBoat)
		{
			m_RepairStartTime = GameController.GetNowTime() - (long)m_RepairTime * 10000000;
		}
	}

	public void SendSkipTimeActionLog(bool isSkipAll, string useRuby, UseRubyType useRubyType)
	{
		if (!IsUsingBoatRepairing())
		{
			if (m_FisheryFlag)
			{
				SendLog(FisheryController.sInstance.m_UsingBoat, useRuby, 1, useRubyType);
			}
		}
		else if (m_IsReparBoat)
		{
			SendLog(FisheryController.sInstance.m_UsingBoat, useRuby, 1, useRubyType);
		}
	}

	private void SendLog(ItemList itemList, string useRuby, int count, UseRubyType useRubyType)
	{
		string empty = string.Empty;
		string facility = string.Empty;
		if (itemList != ItemList.NONE)
		{
			empty = itemList.ToString();
			facility = base.transform.parent.name.ToString();
		}
		else
		{
			empty = base.name;
		}
		WebRequest.sInstance.sendSkiptimeActionLog(useRubyType.ToString(), empty, facility, count, useRuby);
	}

	public Dictionary<ItemList, int> SelectDeliverableItems()
	{
		fishDataDebug.Clear();
		m_DeliverableData.Clear();
		Dictionary<ItemList, int> dictionary = new Dictionary<ItemList, int>();
		FisheryBoatParam.Param usingBoatParamByName = FisheryController.sInstance.GetUsingBoatParamByName();
		if (usingBoatParamByName == null)
		{
			return null;
		}
		int num = 0;
		switch (m_richLevel)
		{
		case 0:
		{
			int maxResultCount = usingBoatParamByName.MaxResultCount;
			int minResultCount = usingBoatParamByName.MinResultCount;
			num = UnityEngine.Random.Range(minResultCount, maxResultCount + 1);
			break;
		}
		case 1:
			num = usingBoatParamByName.Rich1;
			break;
		case 2:
			num = usingBoatParamByName.Rich2;
			break;
		case 3:
			num = usingBoatParamByName.Rich3;
			break;
		}
		int num2 = ((num > 6) ? 6 : num);
		float num3 = 0f;
		Dictionary<ItemList, float> dictionary2 = new Dictionary<ItemList, float>();
		Dictionary<ItemList, float> resultItemListByUsingRoute = FisheryController.sInstance.GetResultItemListByUsingRoute();
		foreach (KeyValuePair<ItemList, float> item in resultItemListByUsingRoute)
		{
			num3 += item.Value;
			dictionary2.Add(item.Key, num3);
		}
		for (int i = 0; i < num2; i++)
		{
			float num4 = UnityEngine.Random.Range(0f, num3);
			ItemList itemList = ItemList.NONE;
			foreach (KeyValuePair<ItemList, float> item2 in dictionary2)
			{
				if (item2.Value > num4)
				{
					itemList = item2.Key;
					break;
				}
			}
			if (itemList == ItemList.NONE)
			{
				continue;
			}
			FishListParam.InnerClass fishParam = FishingController.GetFishParam(itemList);
			float num5 = GetFishSize((float)(fishParam.MaxSize + fishParam.MinSize) / 2f, (float)(fishParam.MaxSize - fishParam.MinSize) / 2f);
			if (dictionary.ContainsKey(itemList))
			{
				Dictionary<ItemList, int> dictionary4;
				Dictionary<ItemList, int> dictionary3 = (dictionary4 = dictionary);
				ItemList key2;
				ItemList key = (key2 = itemList);
				int num6 = dictionary4[key2];
				dictionary3[key] = num6 + 1;
				if (m_DeliverableData[itemList] < num5)
				{
					m_DeliverableData[itemList] = num5;
				}
			}
			else
			{
				dictionary.Add(itemList, 1);
				m_DeliverableData.Add(itemList, num5);
			}
		}
		if (num > num2)
		{
			dictionary2 = new Dictionary<ItemList, float>();
			num3 = 0f;
			foreach (KeyValuePair<ItemList, int> item3 in dictionary)
			{
				num3 += resultItemListByUsingRoute[item3.Key];
				dictionary2.Add(item3.Key, num3);
			}
			for (int j = num2; j < num; j++)
			{
				float num7 = UnityEngine.Random.Range(0f, num3);
				ItemList itemList2 = ItemList.NONE;
				foreach (KeyValuePair<ItemList, float> item4 in dictionary2)
				{
					if (item4.Value > num7)
					{
						itemList2 = item4.Key;
						break;
					}
				}
				if (itemList2 == ItemList.NONE)
				{
					continue;
				}
				FishListParam.InnerClass fishParam2 = FishingController.GetFishParam(itemList2);
				float num8 = GetFishSize((float)(fishParam2.MaxSize + fishParam2.MinSize) / 2f, (float)(fishParam2.MaxSize - fishParam2.MinSize) / 2f);
				if (dictionary.ContainsKey(itemList2))
				{
					Dictionary<ItemList, int> dictionary6;
					Dictionary<ItemList, int> dictionary5 = (dictionary6 = dictionary);
					ItemList key2;
					ItemList key3 = (key2 = itemList2);
					int num6 = dictionary6[key2];
					dictionary5[key3] = num6 + 1;
					if (m_DeliverableData[itemList2] < num8)
					{
						m_DeliverableData[itemList2] = num8;
					}
				}
				else
				{
					dictionary.Add(itemList2, 1);
					m_DeliverableData.Add(itemList2, num8);
				}
			}
		}
		return dictionary;
	}

	public int GetFishSize(float def, float rnd)
	{
		float value = UnityEngine.Random.value;
		float value2 = UnityEngine.Random.value;
		float num = Mathf.Sqrt(-2f * Mathf.Log(value)) * Mathf.Sin((float)Math.PI * 2f * value2);
		int num2 = (int)(def + rnd * num / 3f);
		if ((float)num2 > def + rnd)
		{
			return (int)(def + rnd);
		}
		if ((float)num2 < def - rnd)
		{
			return (int)(def - rnd);
		}
		return num2;
	}

	public int SelectRichLevel()
	{
		List<float> list = new List<float>();
		float fISHERY_RICH_RATE = FisherySettings.FISHERY_RICH_RATE;
		float fISHERY_RICH_RATE_ = FisherySettings.FISHERY_RICH_RATE_1;
		float fISHERY_RICH_RATE_2 = FisherySettings.FISHERY_RICH_RATE_2;
		float fISHERY_RICH_RATE_3 = FisherySettings.FISHERY_RICH_RATE_3;
		list.Add(fISHERY_RICH_RATE - (fISHERY_RICH_RATE_ + fISHERY_RICH_RATE_2 + fISHERY_RICH_RATE_3));
		list.Add(list[0] + fISHERY_RICH_RATE_);
		list.Add(list[1] + fISHERY_RICH_RATE_2);
		list.Add(list[2] + fISHERY_RICH_RATE_3);
		float num = UnityEngine.Random.Range(0f, fISHERY_RICH_RATE);
		int result = 0;
		for (int i = 0; i < 4; i++)
		{
			if (num <= list[i])
			{
				result = i;
				break;
			}
		}
		return result;
	}

	public void StartFishing(ItemList route)
	{
		if (m_FisheryState == FisheryState.NONE && !IsUsingBoatRepairing())
		{
			SetState(FisheryState.RIDING);
			m_FisheryTime = FisheryController.sInstance.GetTimeByName(route);
			m_StartFisheryTime = GameController.GetNowTime();
			m_FinishFisheryTime = 0L;
			m_FisheryFlag = true;
			m_richLevel = SelectRichLevel();
			FisheryController.sInstance.m_UsingRoute = route;
			FisheryBoat component = FisheryController.sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>();
			if (!(component == null))
			{
				component.ResetRidingCat();
				component.ResetWaitCatCount();
				m_Cats = component.AddCatController(FisheryController.sInstance.GetRouteParamByRouteName(route).NeedPeople);
				IsWorkingCat = true;
				StartWatchFishery();
			}
		}
	}

	public void Fishing()
	{
		if (!m_FisheryFlag)
		{
			m_FisheryFlag = true;
		}
		m_DeltaTime = GameController.GetDiffTime(m_StartFisheryTime);
		m_ElapsedTime = GameController.GetDiffTime(m_StartFisheryTime);
		if (m_DeltaTime < 0f)
		{
			m_StartFisheryTime = GameController.GetNowTime();
		}
		if (m_DeltaTime >= m_FisheryTime)
		{
			if (!TutorialController.IsTutorialEnd("LetsFishery") && !Tutorial_LetsFishery.IsFinishFishing())
			{
				m_richLevel = 3;
			}
			m_DeliverableItems = SelectDeliverableItems();
			FinishFishing();
		}
	}

	public void FinishFishing()
	{
		SetDeliverables();
		m_FisheryFlag = false;
		SetState(FisheryState.LANDING);
		FisheryBoat component = FisheryController.sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>();
		component.StopAllCoroutines();
		StartCoroutine(component.MoveBoat(component.m_OriginPosition, component.m_MoveSpeed, FisheryState.FINISH, false));
		m_DeltaTime = 0f;
		m_FinishFisheryTime = GameController.GetNowTime();
		m_Cats.Clear();
	}

	public IEnumerator GetDeliverables()
	{
		m_StartFisheryTime = 0L;
		m_DeltaTime = 0f;
		foreach (KeyValuePair<ItemList, int> getItem in m_DeliverableItems)
		{
			ItemListParam.InnerClass itemParam = GameController.sInstance.m_ItemList.Param[(int)getItem.Key];
			switch (itemParam.ShopType)
			{
			case ShopType.DECORATION:
			case ShopType.SEASON:
			case ShopType.NONSEASON:
				PlayerController.AddBoxItemList(getItem.Key, getItem.Value);
				break;
			case ShopType.FISH:
			{
				FishListParam.InnerClass fishParam = FishingController.GetFishParam(getItem.Key);
				if (fishParam != null && m_DeliverableData.ContainsKey(fishParam.Name))
				{
					FishingController.sInstance.SetFisheryFishRecord(fishParam, m_DeliverableData[fishParam.Name]);
				}
				if (PlayerController.AddItemCount(getItem.Key, getItem.Value))
				{
					AchievementController.sInstance.CountUpFacility(base.gameObject.name, getItem.Value);
				}
				break;
			}
			}
		}
		UIController.FisheryResultDialogOpen();
		SetState(FisheryState.RESULT);
		yield return null;
		yield return null;
	}

	public void SetDeliverables()
	{
		for (int i = 0; i < m_Deliverables.Length; i++)
		{
			m_Deliverables[i].gameObject.SetActive(false);
		}
		if (GetDeverabelsCount() == 0)
		{
			FisheryBoat component = FisheryController.sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>();
			if (!(component == null))
			{
				component.SetActiveSandbag(false);
				component.SetRichFlag(true);
			}
		}
		else
		{
			FisheryBoat component2 = FisheryController.sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>();
			if (!(component2 == null))
			{
				component2.SetActiveSandbag(true);
				component2.SetRichFlag();
			}
		}
	}

	public int GetDeverabelsCount()
	{
		int num = 0;
		foreach (KeyValuePair<ItemList, int> deliverableItem in m_DeliverableItems)
		{
			num += deliverableItem.Value;
		}
		return num;
	}

	public void OnTapSelectBoatButton()
	{
		if (!IsBrokenUsingBoat())
		{
			FisheryBoatDialog.sInstance.SetDialog();
		}
	}

	public void SetActiveBuoy(bool isActive)
	{
		if (m_BuoyParent != null)
		{
			if (isActive)
			{
				m_BuoyParent.GetComponent<Buoy>().Show();
			}
			else
			{
				m_BuoyParent.GetComponent<Buoy>().Hide();
			}
		}
	}

	public void SetActiveRepairCover(bool isActive)
	{
		if (m_RepairCover != null)
		{
			m_RepairCover.SetActive(isActive);
		}
	}

	public void SetActiveRope(bool isActive)
	{
		GameObject usingBoatObject = FisheryController.sInstance.GetUsingBoatObject();
		FisheryBoat fisheryBoat = null;
		if (usingBoatObject != null)
		{
			fisheryBoat = usingBoatObject.GetComponent<FisheryBoat>();
		}
		if (m_Bollard != null && m_BollardNotRope != null && fisheryBoat != null)
		{
			m_Bollard.SetActive(isActive);
			m_BollardNotRope.SetActive(!isActive);
			fisheryBoat.m_Rope.SetActive(isActive);
		}
	}

	public static void StartRepairBoat()
	{
		if (!TutorialController.IsTutorialEnd("RepairFishery"))
		{
			Tutorial_RepairFishery.OnTapRepairButton();
		}
		if (PlayerController.GetFreeCatCount() < 1)
		{
			UIController.OpenCatEmptyDialog();
			return;
		}
		Dictionary<ItemList, int> dictionary = new Dictionary<ItemList, int>();
		Dictionary<ItemList, int> dictionary2 = new Dictionary<ItemList, int>();
		FisheryBoatParam.Param usingBoatParamByName = FisheryController.sInstance.GetUsingBoatParamByName();
		ItemListParam.InnerClass itemParam = GameController.GetItemParam(usingBoatParamByName.Name);
		if (itemParam.Material_0 != ItemList.NONE)
		{
			dictionary.Add(itemParam.Material_0, itemParam.MaterialCount_0);
			if (PlayerController.GetItemCount(itemParam.Material_0) < itemParam.MaterialCount_0)
			{
				int value = itemParam.MaterialCount_0 - PlayerController.GetItemCount(itemParam.Material_0);
				dictionary2.Add(itemParam.Material_0, value);
			}
		}
		if (itemParam.Material_1 != ItemList.NONE)
		{
			dictionary.Add(itemParam.Material_1, itemParam.MaterialCount_1);
			if (PlayerController.GetItemCount(itemParam.Material_1) < itemParam.MaterialCount_1)
			{
				int value2 = itemParam.MaterialCount_1 - PlayerController.GetItemCount(itemParam.Material_1);
				dictionary2.Add(itemParam.Material_1, value2);
			}
		}
		if (itemParam.Material_2 != ItemList.NONE)
		{
			dictionary.Add(itemParam.Material_2, itemParam.MaterialCount_2);
			if (PlayerController.GetItemCount(itemParam.Material_2) < itemParam.MaterialCount_2)
			{
				int value3 = itemParam.MaterialCount_2 - PlayerController.GetItemCount(itemParam.Material_2);
				dictionary2.Add(itemParam.Material_2, value3);
			}
		}
		Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
		int num = 0;
		foreach (ItemList key in dictionary2.Keys)
		{
			dictionary3.Add("Item_" + num, (int)key);
			dictionary3.Add("ShortageCountItem_" + num, dictionary2[key]);
			num++;
		}
		if (dictionary3.Count > 0)
		{
			UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_BOAT_FACILITY_ITEM, dictionary3);
			return;
		}
		CatController.BoatRepair(sInstance);
		foreach (KeyValuePair<ItemList, int> item in dictionary)
		{
			PlayerController.AddItemCount(item.Key, -item.Value);
		}
		SetRepairParam();
	}

	public static void SetRepairParam()
	{
		sInstance.m_RepairStartTime = GameController.GetNowTime();
		sInstance.m_RepairTime = FisheryController.sInstance.GetUsingBoatParamByName().RepairTime;
		sInstance.m_IsReparBoat = true;
	}

	public static void RepairingUsingBoat()
	{
		if (IsUsingBoatRepairing())
		{
			sInstance.m_IsReparBoat = true;
		}
		sInstance.m_DeltaRepairTime = GameController.GetDiffTime(sInstance.m_RepairStartTime);
		sInstance.m_ElapsedRepairTime = GameController.GetDiffTime(sInstance.m_RepairStartTime);
		if (sInstance.m_DeltaRepairTime < 0f)
		{
			sInstance.m_RepairStartTime = GameController.GetNowTime();
		}
		if (!(sInstance.m_DeltaRepairTime >= sInstance.m_RepairTime))
		{
			return;
		}
		int[] array = new int[6] { 270, 271, 272, 300, 301, 302 };
		Vector3 vector = new Vector3(-16.5f, 12f, 6f);
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(sInstance.m_RepairBoatParticle);
			gameObject.transform.position = MapController.GetPositionByMapID(array[i]) + vector;
			OneShot component = gameObject.GetComponent<OneShot>();
			if (component != null)
			{
				component.SetOneShot(1.8f);
			}
		}
		RepairUsingBoat();
	}

	public static void RepairUsingBoat()
	{
		FisheryController.sInstance.GetUsingBoatObject().SetActive(true);
		sInstance.m_IsReparBoat = false;
		FisheryController.sInstance.m_BoatList[FisheryController.sInstance.m_UsingBoat.ToString()].count = FisheryController.sInstance.GetUsingBoatParamByName().MaxUseCount;
		sInstance.m_RepairStartTime = 0L;
		GrowMeter growMeter = UIController.sInstance.m_GrowMeter;
		if (growMeter != null && growMeter.m_Fishery != null)
		{
			growMeter.CountFlag = false;
			GrowMeter.sInstans.gameObject.SetActive(false);
		}
		UseRubyDialog dialog = UIController.GetDialog<UseRubyDialog>("DialogUseRuby");
		if (dialog != null && dialog.m_Fishery != null)
		{
			dialog.PlayCloseAnimation("CloseDialog");
		}
		FisheryController.sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>().SetActiveBrokenTexture(false);
	}

	public static bool IsBrokenUsingBoat()
	{
		return FisheryController.sInstance.m_BoatList[FisheryController.sInstance.m_UsingBoat.ToString()].count <= 0;
	}

	public static bool IsBoatRepairing(string boatName)
	{
		return sInstance.m_RepairStartTime > 0;
	}

	public static bool IsUsingBoatRepairing()
	{
		return FisheryController.sInstance.m_FisheryManager.m_IsReparBoat;
	}

	public void StartAddExpAnimation(int getCount, GameObject UIExpFishPrefab)
	{
		StartCoroutine(_AddExpAnimation(getCount, UIExpFishPrefab));
	}

	public void StartAddExpNonAnimation(int getCount, GameObject UIExpFishPrefab)
	{
		StartCoroutine(_AddExpNonAnimation(getCount, UIExpFishPrefab));
	}

	private IEnumerator _AddExpAnimation(int getCount, GameObject UIExpFishPrefab)
	{
		Vector3 screenPos = GameController.sInstance.m_MainCamera.WorldToScreenPoint(FisheryController.sInstance.GetUsingBoatObject().transform.position);
		for (int i = 0; i < getCount; i++)
		{
			GameObject UIFish = UnityEngine.Object.Instantiate(UIExpFishPrefab);
			UIFish.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
			UIFish.transform.localPosition = new Vector3(UIFish.transform.localPosition.x, UIFish.transform.localPosition.y, -6f);
			Transform parent = GameObject.Find("UI").transform.Find("UIFishingFight/FishingExp/FishIcon");
			UIFish.SetParent(parent);
			UIFish.GetComponent<UIExpFishingAnimation>().SetFish(null);
			UIFish.GetComponent<UIExpFishingAnimation>().SetAddExp(0);
			yield return new WaitForSeconds(0.1f);
		}
		FishingController.sInstance.UpdateFishingUI();
		yield return null;
		while (Singleton<DialogManager>.I.ForefrontPanel != null)
		{
			yield return null;
		}
		if (FishingController.GetLvUpFlag())
		{
			yield return StartCoroutine(_ShowLevelUpDialog());
		}
	}

	private IEnumerator _AddExpNonAnimation(int getCount, GameObject UIExpFishPrefab)
	{
		FishingController.sInstance.UpdateFishingUI();
		yield return null;
		if (FishingController.GetLvUpFlag())
		{
			yield return StartCoroutine(_ShowLevelUpDialog());
		}
	}

	private IEnumerator _ShowLevelUpDialog()
	{
		while (Singleton<DialogManager>.I.ForefrontPanel != null || FisheryResultDialog.sInstance.gameObject.activeSelf)
		{
			yield return null;
		}
		bool isOpeningDialog = true;
		EL_Singleton<SoundManager>.GetInstance().PlayJingle(SoundManager.JINGLE.LevelUp);
		UIController.OpenFishingLevelUpDialog(() =>
		{
			isOpeningDialog = false;
		});
		yield return null;
		while (isOpeningDialog)
		{
			yield return null;
		}
		yield return null;
	}

	public ItemList GetUsingItem()
	{
		ItemList itemList = ItemList.NONE;
		if (!IsUsingBoatRepairing())
		{
			return FisheryController.sInstance.m_UsingBoat;
		}
		return FisheryController.sInstance.m_UsingBoat;
	}

	private void StartWatchFishery()
	{
		int freeCatCount = PlayerController.GetFreeCatCount();
		int num = ((freeCatCount > m_WatchPoint.Count) ? m_WatchPoint.Count : freeCatCount);
		_SetWatcher();
	}

	private void _SetWatcher()
	{
		Vector3 position = base.transform.parent.position;
		Character[] nearFreeCat = CatController.GetNearFreeCat(position, m_WatchPoint.Count);
		m_WatchPoint.Shuffle();
		for (int i = 0; i < nearFreeCat.Length; i++)
		{
			CharacterState_WatchFishery.Param param = new CharacterState_WatchFishery.Param();
			param.offset = m_BoatRouteParam.offset;
			param.entryPoint = m_BoatRouteParam.entryPoint;
			param.middlePoint = m_BoatRouteParam.middlePoint;
			param.actionPoint = m_WatchPoint[i];
			param.catIndex = i;
			CatController.WatchFishery(nearFreeCat[i], param);
		}
	}
}
