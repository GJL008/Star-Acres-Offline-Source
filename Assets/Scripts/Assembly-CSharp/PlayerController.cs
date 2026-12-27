using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
	public const int FACILITIES = 27;

	public const int UNLOCK_MOVE_MODE_LEVEL = 9;

	public static PlayerController sInstance;

	public ItemListParam m_ItemList;

	public LevelController m_LvController;

	public static int m_UserId;

	public int m_Level;

	public int m_DummyLevel;

	public int m_Money;

	public int m_DummyMoney;

	public int m_AllUseMoney;

	public int m_AllGetMoney;

	public int m_AllCatCount;

	public int m_WorkingCatCount;

	public int m_FreeCatCount;

	public int m_Ruby;

	public int m_Experience;

	public int m_DummyExperience;

	public int m_NextLevelExperience;

	public int[] m_ItemCount;

	public int m_MaxBarnCount;

	public int m_MaxSiloCount;

	public bool m_LvUpFlag;

	public int[] m_FacilityCount;

	public bool m_LoodFinishingFlag;

	public long m_SpecialOrderVisitDate;

	public Dictionary<ItemList, int> m_BoxItemList2 = new Dictionary<ItemList, int>();

	public HashSet<ItemList> m_UnlockedShopItemList = new HashSet<ItemList>();

	public HashSet<ItemList> m_NewShopItemList = new HashSet<ItemList>();

	public List<int> m_AcceptedPresentIds;

	public int m_LatestNewsId;

	public FriendListInfoModel m_MyIslandInfo;

	public HashSet<int> m_TurnObjectMapId = new HashSet<int>();

	public HashSet<int> m_TurnTileMapId = new HashSet<int>();

	public TextMeshHelper m_UserIdText;

	public TextMeshHelper m_MoneyText;

	private void Awake()
	{
		sInstance = this;
		m_ItemCount = new int[m_ItemList.Param.Length];
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public static bool LoodFinishing()
	{
		return sInstance.m_LoodFinishingFlag;
	}

	public static void SetUserId(int id)
	{
		Debug.Log("id:" + id);
		if (m_UserId <= 0)
		{
			m_UserId = id;
		}
	}

	public static int GetUserId()
	{
		return m_UserId;
	}

	internal static int StartingRubies(int level)
	{
		// Include the level rewards already earned on a pre-ruby offline farm.
		return 10 + Mathf.Clamp(level, 1, 1000) - 1;
	}

	public static void AddLevel()
	{
		sInstance.m_Level++;
		if (sInstance.m_Ruby < int.MaxValue)
		{
			UpdateRuby(sInstance.m_Ruby + 1, false);
			AutoSave.SaveWhenNextFrame();
		}
		Native.TrackPageView("/Level/" + sInstance.m_Level);
		SetExperience(0);
		AddLevelItemSet();
		EventController.sInstance.UpdateEventUI();
		if (sInstance.m_Level >= 10)
		{
			sInstance.SeasenDecoAdd();
		}
		sInstance.AddRequiredFishingLvAndPlayerLvItems();
		WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(1, 0, GetLevel(), string.Empty, null) + "]");
		WebRequest.sInstance.sendUserLevelUpActionLog();
	}

	public static void AddDummyLevel()
	{
		sInstance.m_DummyLevel++;
		SetDummyExperience(0);
		sInstance.m_LvUpFlag = true;
		if (!TouchController.GetTouchingFlag() && TouchController.m_TouchableFlag && Singleton<DialogManager>.I.ForefrontPanel == null)
		{
			UIController.OpenDialog("DialogLevelUp");
			EL_Singleton<SoundManager>.GetInstance().PlayJingle(SoundManager.JINGLE.LevelUp);
		}
		UIController.SetLevel();
	}

	public static int GetDummyLevel()
	{
		return sInstance.m_DummyLevel;
	}

	public static int GetLevel()
	{
		return sInstance.m_Level;
	}

	public static void SyncDummyLevel()
	{
		sInstance.m_DummyLevel = sInstance.m_Level;
	}

	public static void SetLevel(int lv)
	{
		sInstance.m_Level = lv;
		sInstance.m_DummyLevel = lv;
		UIController.SetLevel();
	}

	public static bool AddMoneyInternal(int addMoney, ref int money, ref int allGetMoney)
	{
		if (money + addMoney < 0)
		{
			return false;
		}
		money += addMoney;
		if (addMoney > 0)
		{
			allGetMoney += addMoney;
		}
		else
		{
			allGetMoney += Mathf.Abs(addMoney);
		}
		if (addMoney > 0 && AchievementController.sInstance != null)
		{
			AchievementController.sInstance.CountUp("TOTAL_GET_COIN", addMoney);
			AchievementController.sInstance.Overwrite("TOTAL_COIN", money);
		}
		return true;
	}

	public static bool AddMoney(int addMoney, bool sound = false)
	{
		if (!FriendIslandController.In())
		{
			bool ok = addMoney >= 0
				? AddMoneyInternal(addMoney, ref sInstance.m_Money, ref sInstance.m_AllGetMoney)
				: AddMoneyInternal(addMoney, ref sInstance.m_Money, ref sInstance.m_AllUseMoney);
			if (ok && addMoney != 0) AutoSave.AfterAction();
			return ok;
		}
		return FriendIslandController.AddMoneyToMyIsland(addMoney);
	}

	public static void AddDummyMoney(int addMoney, bool sound = true)
	{
		sInstance.m_DummyMoney += addMoney;
		UIController.SetMoney(sound);
	}

	public static bool HasMoney(int price)
	{
		return 0 <= sInstance.m_Money + price;
	}

	public static int GetMoney()
	{
		return FriendIslandController.In() ? FriendIslandController.GetMoneyFromMyIsland() : sInstance.m_Money;
	}

	public static int GetDummyMoney()
	{
		return sInstance.m_DummyMoney;
	}

	public static void SetMoney(int money)
	{
		sInstance.m_Money = money;
		UIController.SetMoney(false);
	}

	public static void SetDummyMoney(int money, bool sound = true)
	{
		sInstance.m_DummyMoney = money;
		UIController.SetMoney(sound);
	}

	public static int GetAllUseMoney()
	{
		return sInstance.m_AllUseMoney;
	}

	public static void SetAllUseMoney(int count)
	{
		sInstance.m_AllUseMoney = count;
	}

	public static int GetAllGetMoney()
	{
		return sInstance.m_AllGetMoney;
	}

	public static void SetAllGetMoney(int count)
	{
		sInstance.m_AllGetMoney = count;
	}

	public static void AddAllCatCount(int addAllCatCount)
	{
		sInstance.m_AllCatCount += addAllCatCount;
		UIController.SetCatCount();
		AchievementController.sInstance.Overwrite("TOTAL_WORK_NYANKO", sInstance.m_AllCatCount);
	}

	public static void AddWorkingCatCount(int addWorkingCatCount)
	{
		sInstance.m_WorkingCatCount += addWorkingCatCount;
		UIController.SetCatCount();
	}

	public static int GetAllCatCount()
	{
		return sInstance.m_AllCatCount;
	}

	public static void SetAllCatCount(int count)
	{
		sInstance.m_AllCatCount = count;
		UIController.SetCatCount();
	}

	public static int GetWarkingCatCount()
	{
		return sInstance.m_WorkingCatCount;
	}

	public static int GetFreeCatCount()
	{
		return GetAllCatCount() - GetWarkingCatCount();
	}

	public static bool UpdateRuby(int count, bool sound = true)
	{
		if (count >= 0)
		{
			sInstance.m_Ruby = count;
			UIController.SetRuby(sound);
			return true;
		}
		UIController.SetRuby(sound);
		return false;
	}

	public static int GetRuby()
	{
		return sInstance.m_Ruby;
	}

	public static void AddExperience(int addExperience)
	{
		sInstance.m_Experience += addExperience;
		if (GetExperience() >= GetNextLevelExperience())
		{
			int addExperience2 = GetExperience() - GetNextLevelExperience();
			AddLevel();
			AddExperience(addExperience2);
		}
	}

	public static void AddDummyExperience(int addExperience)
	{
		sInstance.m_DummyExperience += addExperience;
		if (GetDummyExperience() >= GetDummyNextLevelExperience())
		{
			int addExperience2 = GetDummyExperience() - GetDummyNextLevelExperience();
			AddDummyLevel();
			AddDummyExperience(addExperience2);
		}
		UIController.SetExperience();
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.ExperienceEnter);
	}

	public static int GetExperience()
	{
		return sInstance.m_Experience;
	}

	public static int GetDummyExperience()
	{
		return sInstance.m_DummyExperience;
	}

	public static void SetExperience(int exp)
	{
		sInstance.m_Experience = exp;
	}

	public static void SetDummyExperience(int exp)
	{
		sInstance.m_DummyExperience = exp;
		UIController.SetExperience();
	}

	public static int GetNextLevelExperience()
	{
		return sInstance.m_LvController.Param[GetLevel()].Experience;
	}

	public static int GetDummyNextLevelExperience()
	{
		return sInstance.m_LvController.Param[GetDummyLevel()].Experience;
	}

	public static void SetNextLevelExperience(int exp)
	{
		sInstance.m_NextLevelExperience = exp;
		UIController.SetExperience();
	}

	public static bool AddItemCount(ItemList addItemKind, int addItemCount)
	{
		if ((int)addItemKind < 0 || (int)addItemKind >= sInstance.m_ItemCount.Length
			|| (long)sInstance.m_ItemCount[(int)addItemKind] + addItemCount < 0
			|| (long)sInstance.m_ItemCount[(int)addItemKind] + addItemCount > int.MaxValue)
		{
			return false;
		}
		sInstance.m_ItemCount[(int)addItemKind] += addItemCount;
		if (addItemCount != 0) AutoSave.AfterAction();
		if (ShutterNormalManager.sInstance != null)
		{
			ShutterNormalManager.sInstance.SetInnerShutter();
		}
		TutorialController.OnGetItem(addItemKind, addItemCount);
		if (addItemCount > 0)
		{
			AchievementController.sInstance.CountUpItem(addItemKind, addItemCount);
		}
		return true;
	}

	public static int GetItemCount(ItemList ItemKind)
	{
		if (ItemKind < ItemList.WHEAT || sInstance.m_ItemCount.Length <= (int)ItemKind)
		{
			return 0;
		}
		return sInstance.m_ItemCount[(int)ItemKind];
	}

	public static void SetItemCount(int[] itemlist)
	{
		Array.Copy(itemlist, sInstance.m_ItemCount, Mathf.Min(itemlist.Length, sInstance.m_ItemCount.Length));
	}

	public static void AddMaxBarnCount(int addCount)
	{
		sInstance.m_MaxBarnCount += addCount;
	}

	public static int GetMaxBarnCount()
	{
		return sInstance.m_MaxBarnCount;
	}

	public static void AddMaxSiloCount(int addCount)
	{
		sInstance.m_MaxSiloCount += addCount;
		if (!(UIController.sInstance != null))
		{
		}
	}

	public static int GetMaxSiloCount()
	{
		return sInstance.m_MaxSiloCount;
	}

	public static void SetLvUpFlag(bool flag)
	{
		sInstance.m_LvUpFlag = flag;
	}

	public static bool GetLvUpFlag()
	{
		return sInstance.m_LvUpFlag;
	}

	public static int GetFacilityReservableCount(int facilityId)
	{
		return sInstance.m_FacilityCount[facilityId];
	}

	public static void SetFacilityCount(int[] list)
	{
		int[] array = list;
		if (list.Length < 27)
		{
			array = new int[27];
			for (int i = 0; i < list.Length; i++)
			{
				array[i] = list[i];
			}
			for (int j = list.Length; j < array.Length; j++)
			{
				array[j] = 3;
			}
		}
		sInstance.m_FacilityCount = array;
	}

	public static void AddFacilityCount(int facilityId)
	{
		sInstance.m_FacilityCount[facilityId]++;
	}

	public static long GetSpecialOrderVisitDate()
	{
		return sInstance.m_SpecialOrderVisitDate;
	}

	public static void SetSpecialOrderVisitDate(long date)
	{
		sInstance.m_SpecialOrderVisitDate = date;
	}

	public static void AddBoxItemList(ItemList item, int n = 1)
	{
		Dictionary<ItemList, int> boxItemList = sInstance.m_BoxItemList2;
		int value;
		if (boxItemList.TryGetValue(item, out value))
		{
			boxItemList[item] = value + n;
		}
		else
		{
			boxItemList.Add(item, n);
		}
	}

	public static void RemoveBoxItemList(ItemList item)
	{
		Dictionary<ItemList, int> boxItemList = sInstance.m_BoxItemList2;
		int value;
		if (boxItemList.TryGetValue(item, out value))
		{
			if (--value <= 0)
			{
				boxItemList.Remove(item);
			}
			else
			{
				boxItemList[item] = value;
			}
		}
	}

	public static bool InBox(ItemList item)
	{
		return sInstance.m_BoxItemList2.ContainsKey(item);
	}

	public static int GetCountInBox(ItemList item)
	{
		int value;
		if (sInstance.m_BoxItemList2.TryGetValue(item, out value))
		{
			return value;
		}
		return 0;
	}

	public static Dictionary<ItemList, int> GetBox()
	{
		return sInstance.m_BoxItemList2;
	}

	public static void SetNewShopItemList(HashSet<ItemList> list)
	{
		sInstance.m_NewShopItemList = list;
	}

	public static HashSet<ItemList> GetNewShopItemList()
	{
		return sInstance.m_NewShopItemList;
	}

	public static void AddNewShopItemList(ItemList item)
	{
		sInstance.m_NewShopItemList.Add(item);
	}

	public static void RemoveNewShopItemList(ItemList item)
	{
		if (sInstance.m_NewShopItemList.Contains(item))
		{
			sInstance.m_NewShopItemList.Remove(item);
		}
	}

	public static bool CheckNewShopItemList(ItemList item)
	{
		return sInstance.m_NewShopItemList.Contains(item);
	}

	public static bool AddShopLineItemList(ItemList item)
	{
		return sInstance.m_UnlockedShopItemList.Add(item);
	}

	public static void RemoveShopLineItemList(ItemList item)
	{
		if (sInstance.m_UnlockedShopItemList.Contains(item))
		{
			sInstance.m_UnlockedShopItemList.Remove(item);
		}
	}

	public static HashSet<ItemList> GetUnlockedShopLineItemList()
	{
		return sInstance.m_UnlockedShopItemList;
	}

	public static void SetUnlockedShopLineItemList(HashSet<ItemList> list)
	{
		sInstance.m_UnlockedShopItemList = list;
	}

	public static bool CheckShopLineItem(ItemList item)
	{
		return sInstance.m_UnlockedShopItemList.Contains(item);
	}

	public static HashSet<int> GetTurnObjectMapId()
	{
		return sInstance.m_TurnObjectMapId;
	}

	public static void SetTurnObjectMapId(HashSet<int> turnMapId)
	{
		sInstance.m_TurnObjectMapId = turnMapId;
	}

	public static HashSet<int> GetTurnTileMapId()
	{
		return sInstance.m_TurnTileMapId;
	}

	public static void SetTurnTileMapId(HashSet<int> turnMapId)
	{
		sInstance.m_TurnTileMapId = turnMapId;
	}

	public static bool IsMoveModeActived()
	{
		return 9 <= GetLevel();
	}

	public static void AddLevelItemSet()
	{
		int level = GetLevel();
		int num = 0;
		int num2 = 0;
		LevelController levelController = GameController.sInstance.m_LevelController;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		List<ItemList> list = new List<ItemList>();
		if (levelController.Param[level].LevelUnLockItem_0 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_0].FunctionType))
		{
			list.Add(levelController.Param[level].LevelUnLockItem_0);
			if (levelController.Param[level].LevelUnLockItemCount_0 > 0 && levelController.Param[level].LevelUnLockItem_0 != ItemList.COIN)
			{
				AddItemCount(levelController.Param[level].LevelUnLockItem_0, levelController.Param[level].LevelUnLockItemCount_0);
			}
			if (levelController.Param[level].LevelUnLockItem_0 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[level].LevelUnLockItem_0].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[level].LevelUnLockItem_0].ShopType != ShopType.CROP)
				{
					AddNewShopItemList(levelController.Param[level].LevelUnLockItem_0);
					AddShopLineItemList(levelController.Param[level].LevelUnLockItem_0);
					ColorVariationDecoAdd(levelController.Param[level].LevelUnLockItem_0);
				}
				else if (levelController.Param[level].LevelUnLockItem_0 == ItemList.COIN)
				{
					num2 = levelController.Param[level].LevelUnLockItemCount_0;
				}
			}
		}
		if (levelController.Param[level].LevelUnLockItem_1 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_1].FunctionType))
		{
			list.Add(levelController.Param[level].LevelUnLockItem_1);
			if (levelController.Param[level].LevelUnLockItemCount_1 > 0 && levelController.Param[level].LevelUnLockItem_1 != ItemList.COIN)
			{
				AddItemCount(levelController.Param[level].LevelUnLockItem_1, levelController.Param[level].LevelUnLockItemCount_1);
			}
			if (levelController.Param[level].LevelUnLockItem_1 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[level].LevelUnLockItem_1].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[level].LevelUnLockItem_1].ShopType != ShopType.CROP)
				{
					AddNewShopItemList(levelController.Param[level].LevelUnLockItem_1);
					AddShopLineItemList(levelController.Param[level].LevelUnLockItem_1);
					ColorVariationDecoAdd(levelController.Param[level].LevelUnLockItem_1);
				}
				else if (levelController.Param[level].LevelUnLockItem_1 == ItemList.COIN)
				{
					num2 = levelController.Param[level].LevelUnLockItemCount_1;
				}
			}
		}
		if (levelController.Param[level].LevelUnLockItem_2 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_2].FunctionType))
		{
			list.Add(levelController.Param[level].LevelUnLockItem_2);
			if (levelController.Param[level].LevelUnLockItemCount_2 > 0 && levelController.Param[level].LevelUnLockItem_2 != ItemList.COIN)
			{
				AddItemCount(levelController.Param[level].LevelUnLockItem_2, levelController.Param[level].LevelUnLockItemCount_2);
			}
			if (levelController.Param[level].LevelUnLockItem_2 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[level].LevelUnLockItem_2].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[level].LevelUnLockItem_2].ShopType != ShopType.CROP)
				{
					AddNewShopItemList(levelController.Param[level].LevelUnLockItem_2);
					AddShopLineItemList(levelController.Param[level].LevelUnLockItem_2);
					ColorVariationDecoAdd(levelController.Param[level].LevelUnLockItem_2);
				}
				else if (levelController.Param[level].LevelUnLockItem_2 == ItemList.COIN)
				{
					num2 = levelController.Param[level].LevelUnLockItemCount_2;
				}
			}
		}
		if (levelController.Param[level].LevelUnLockItem_3 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_3].FunctionType))
		{
			list.Add(levelController.Param[level].LevelUnLockItem_3);
			if (levelController.Param[level].LevelUnLockItemCount_3 > 0 && levelController.Param[level].LevelUnLockItem_3 != ItemList.COIN)
			{
				AddItemCount(levelController.Param[level].LevelUnLockItem_3, levelController.Param[level].LevelUnLockItemCount_3);
			}
			if (levelController.Param[level].LevelUnLockItem_3 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[level].LevelUnLockItem_3].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[level].LevelUnLockItem_3].ShopType != ShopType.CROP)
				{
					AddNewShopItemList(levelController.Param[level].LevelUnLockItem_3);
					AddShopLineItemList(levelController.Param[level].LevelUnLockItem_3);
					ColorVariationDecoAdd(levelController.Param[level].LevelUnLockItem_3);
					if (levelController.Param[level].LevelUnLockItem_3 == ItemList.CHICKENCOOP)
					{
						RemoveNewShopItemList(levelController.Param[level].LevelUnLockItem_3);
					}
				}
				else if (levelController.Param[level].LevelUnLockItem_3 == ItemList.COIN)
				{
					num2 = levelController.Param[level].LevelUnLockItemCount_3;
				}
			}
		}
		if (levelController.Param[level].LevelUnLockItem_4 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_4].FunctionType))
		{
			list.Add(levelController.Param[level].LevelUnLockItem_4);
			if (levelController.Param[level].LevelUnLockItemCount_4 > 0 && levelController.Param[level].LevelUnLockItem_4 != ItemList.COIN)
			{
				AddItemCount(levelController.Param[level].LevelUnLockItem_4, levelController.Param[level].LevelUnLockItemCount_4);
			}
			if (levelController.Param[level].LevelUnLockItem_4 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[level].LevelUnLockItem_4].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[level].LevelUnLockItem_4].ShopType != ShopType.CROP)
				{
					AddNewShopItemList(levelController.Param[level].LevelUnLockItem_4);
					AddShopLineItemList(levelController.Param[level].LevelUnLockItem_4);
					ColorVariationDecoAdd(levelController.Param[level].LevelUnLockItem_4);
				}
				else if (levelController.Param[level].LevelUnLockItem_4 == ItemList.COIN)
				{
					num2 = levelController.Param[level].LevelUnLockItemCount_4;
				}
			}
		}
		if (levelController.Param[level].LevelUnLockItem_5 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_5].FunctionType))
		{
			list.Add(levelController.Param[level].LevelUnLockItem_5);
			if (levelController.Param[level].LevelUnLockItemCount_5 > 0 && levelController.Param[level].LevelUnLockItem_5 != ItemList.COIN)
			{
				AddItemCount(levelController.Param[level].LevelUnLockItem_5, levelController.Param[level].LevelUnLockItemCount_5);
			}
			if (levelController.Param[level].LevelUnLockItem_5 != ItemList.NONE)
			{
				if (itemList.Param[(int)levelController.Param[level].LevelUnLockItem_5].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[level].LevelUnLockItem_5].ShopType != ShopType.CROP)
				{
					AddNewShopItemList(levelController.Param[level].LevelUnLockItem_5);
					AddShopLineItemList(levelController.Param[level].LevelUnLockItem_5);
					ColorVariationDecoAdd(levelController.Param[level].LevelUnLockItem_5);
				}
				else if (levelController.Param[level].LevelUnLockItem_5 == ItemList.COIN)
				{
					num2 = levelController.Param[level].LevelUnLockItemCount_5;
				}
			}
		}
		AddMoney(num2);
		if (num2 != 0)
		{
			WebRequest.sInstance.sendGetMoneyActionLog(num2, "LevelUp");
		}
		if (level == 6)
		{
			GameController.AXandPICKAXSell();
		}
	}

	public static void ColorVariationDecoAdd(ItemList item)
	{
		List<ItemList> list = new List<ItemList>();
		switch (item)
		{
		case ItemList.FLOWERRED:
			list.Add(ItemList.FLOWERLIGHTBLUE);
			list.Add(ItemList.FLOWERWHITE);
			list.Add(ItemList.FLOWERPINK);
			list.Add(ItemList.FLOWERYELLOW);
			list.Add(ItemList.FLOWERPURPLE);
			break;
		case ItemList.CHAIRBROWN:
			list.Add(ItemList.CHAIRWHITE);
			list.Add(ItemList.CHAIRBLACK);
			list.Add(ItemList.CHAIRRED);
			list.Add(ItemList.CHAIRYELLOW);
			list.Add(ItemList.CHAIRBLUE);
			break;
		case ItemList.WOODFENCE:
			list.Add(ItemList.BLACKFENCE);
			list.Add(ItemList.BROWNFENCE);
			list.Add(ItemList.REDFENCE);
			list.Add(ItemList.YELLOWFENCE);
			list.Add(ItemList.BLUEFENCE);
			list.Add(ItemList.PINKFENCE);
			list.Add(ItemList.PURPLEFENCE);
			list.Add(ItemList.DARKBLUEFENCE);
			list.Add(ItemList.GREENFENCE);
			list.Add(ItemList.ORANGEFENCE);
			break;
		case ItemList.TULIP:
			list.Add(ItemList.TULIPWHITE);
			list.Add(ItemList.TULIPYELLOW);
			break;
		case ItemList.CATCUSHION:
			list.Add(ItemList.BLUECUSHION);
			list.Add(ItemList.YELLOWCUSHION);
			break;
		case ItemList.ROSERED:
			list.Add(ItemList.ROSE);
			list.Add(ItemList.ROSEBLUE);
			break;
		case ItemList.WHITEBENCH:
			list.Add(ItemList.BLACKBENCH);
			list.Add(ItemList.BROWNBENCH);
			list.Add(ItemList.REDBENCH);
			list.Add(ItemList.YELLOWBENCH);
			list.Add(ItemList.BLUEBENCH);
			break;
		case ItemList.HYDRANGEA:
			list.Add(ItemList.HYDRANGEARED);
			break;
		}
		for (int i = 0; i < list.Count; i++)
		{
			AddNewShopItemList(list[i]);
			AddShopLineItemList(list[i]);
		}
	}

	public static void ColorVariationDecoAddUpDate()
	{
		List<ItemList> list = new List<ItemList>();
		if (GetUnlockedShopLineItemList().Contains(ItemList.FLOWERRED))
		{
			list.Add(ItemList.FLOWERLIGHTBLUE);
			list.Add(ItemList.FLOWERWHITE);
			list.Add(ItemList.FLOWERPINK);
			list.Add(ItemList.FLOWERYELLOW);
			list.Add(ItemList.FLOWERPURPLE);
		}
		if (GetUnlockedShopLineItemList().Contains(ItemList.CHAIRBROWN))
		{
			list.Add(ItemList.CHAIRWHITE);
			list.Add(ItemList.CHAIRBLACK);
			list.Add(ItemList.CHAIRRED);
			list.Add(ItemList.CHAIRYELLOW);
			list.Add(ItemList.CHAIRBLUE);
		}
		if (GetUnlockedShopLineItemList().Contains(ItemList.WOODFENCE))
		{
			list.Add(ItemList.BLACKFENCE);
			list.Add(ItemList.BROWNFENCE);
			list.Add(ItemList.REDFENCE);
			list.Add(ItemList.YELLOWFENCE);
			list.Add(ItemList.BLUEFENCE);
			list.Add(ItemList.PINKFENCE);
			list.Add(ItemList.PURPLEFENCE);
			list.Add(ItemList.DARKBLUEFENCE);
			list.Add(ItemList.GREENFENCE);
			list.Add(ItemList.ORANGEFENCE);
		}
		if (GetUnlockedShopLineItemList().Contains(ItemList.TULIP))
		{
			list.Add(ItemList.TULIPWHITE);
			list.Add(ItemList.TULIPYELLOW);
		}
		if (GetUnlockedShopLineItemList().Contains(ItemList.CATCUSHION))
		{
			list.Add(ItemList.BLUECUSHION);
			list.Add(ItemList.YELLOWCUSHION);
		}
		if (GetUnlockedShopLineItemList().Contains(ItemList.ROSERED))
		{
			list.Add(ItemList.ROSE);
			list.Add(ItemList.ROSEBLUE);
		}
		if (GetUnlockedShopLineItemList().Contains(ItemList.WHITEBENCH))
		{
			list.Add(ItemList.BLACKBENCH);
			list.Add(ItemList.BROWNBENCH);
			list.Add(ItemList.REDBENCH);
			list.Add(ItemList.YELLOWBENCH);
			list.Add(ItemList.BLUEBENCH);
		}
		if (GetUnlockedShopLineItemList().Contains(ItemList.HYDRANGEA))
		{
			list.Add(ItemList.HYDRANGEARED);
		}
		for (int i = 0; i < list.Count; i++)
		{
			AddShopLineItemList(list[i]);
		}
	}

	public void SeasenDecoAdd()
	{
		for (int i = 0; i < m_ItemList.Param.Length; i++)
		{
			if (m_ItemList.Param[i].ShopType == ShopType.SEASON || m_ItemList.Param[i].ShopType == ShopType.NONSEASON)
			{
				AddShopLineItemList(m_ItemList.Param[i].ObjectName);
			}
			if (m_ItemList.Param[i].ShopType == ShopType.DECORATION && m_ItemList.Param[i].UnLockLevel <= GetLevel())
			{
				AddShopLineItemList(m_ItemList.Param[i].ObjectName);
			}
		}
	}

	public void AddRequiredFishingLvAndPlayerLvItems(bool addNewShopItem = true)
	{
		foreach (ItemListParam.InnerClass item in m_ItemList.GetItemsRequiredFishingLv())
		{
			if (item.IsUnlockedLevel && FunctionController.I.IsFunctionUnlocked(item.FunctionType) && !CheckShopLineItem(item.ObjectName) && item.ShopType == ShopType.BUILDING)
			{
				AddShopLineItemList(item.ObjectName);
				if (addNewShopItem)
				{
					AddNewShopItemList(item.ObjectName);
				}
			}
		}
	}

	public static void AddPresentId(int id)
	{
		sInstance.m_AcceptedPresentIds.Add(id);
	}

	public static void RemovePresentId(int id)
	{
		if (sInstance.m_AcceptedPresentIds.Contains(id))
		{
			sInstance.m_AcceptedPresentIds.Remove(id);
		}
	}

	public static List<int> GetPresentIds()
	{
		return sInstance.m_AcceptedPresentIds;
	}

	public static void SetLatestNewsId(int id)
	{
		sInstance.m_LatestNewsId = id;
	}

	public static int GetLatestNewsId()
	{
		return sInstance.m_LatestNewsId;
	}

	public static int GetSeedCount()
	{
		int num = 0;
		foreach (ItemList flowerSeed in FlowerBedSettingsUtil.I.FlowerSeedList)
		{
			num += GetItemCount(flowerSeed);
		}
		return num;
	}
}
