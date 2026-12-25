using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopLevelController : MonoBehaviour
{
	public const int MAX_LEVEL_EXPERIENCE = -1;

	[SerializeField]
	private ShopLevelParam param;

	private int shopLevel;

	private int dummyShopLevel;

	private int dummyMaxShopLevel;

	private int dummyTotalExperience;

	private int maxShopLevel;

	private int totalExperience;

	private bool opened;

	private Dictionary<ItemList, int> yetCountItems = new Dictionary<ItemList, int>();

	private static ShopLevelController sInstance;

	public static string GetRankTitleKeyString()
	{
		int num = GetDummyShopLevel();
		return "RANKTITLE" + (num + 1);
	}

	public static int GetLimitLevel()
	{
		return sInstance.param.GetLimitLevel();
	}

	public static void AddYetCountItem(ItemList key, int n = 1)
	{
		Dictionary<ItemList, int> dictionary = sInstance.yetCountItems;
		int value;
		if (!dictionary.TryGetValue(key, out value))
		{
			dictionary.Add(key, n);
		}
		else
		{
			dictionary[key] = value + n;
		}
	}

	public static Dictionary<ItemList, int> GetYetCountItems()
	{
		return sInstance.yetCountItems;
	}

	public static bool DecrimentIfYetCount(ItemList key)
	{
		Dictionary<ItemList, int> dictionary = sInstance.yetCountItems;
		int value;
		if (!dictionary.TryGetValue(key, out value))
		{
			return false;
		}
		if (--value <= 0)
		{
			dictionary.Remove(key);
		}
		else
		{
			dictionary[key] = value;
		}
		return true;
	}

	public static int GetExperiencePointByItem(ItemList item)
	{
		ItemListParam.InnerClass[] array = GameController.sInstance.m_ItemList.Param;
		if (item < ItemList.WHEAT || array.Length <= (int)item)
		{
			return 0;
		}
		return (int)array[(int)item].ShopExperiencePoint;
	}

	public static void AddDummyShopExperience(int point)
	{
		Debug.Log("adddummy:" + point);
		sInstance._AddDummyShopExperience(point);
	}

	public static void AddShopExperience(int point)
	{
		sInstance.totalExperience += point;
		sInstance._SetExperience(sInstance.totalExperience);
	}

	private static void _OnDummyLevelUp(int level)
	{
		TutorialController.OnLevelUp();
	}

	public static int GetShopLevel()
	{
		return (!sInstance.opened) ? (-1) : sInstance.shopLevel;
	}

	public static int GetDummyShopLevel()
	{
		return (!sInstance.opened) ? (-1) : sInstance.dummyShopLevel;
	}

	public static int GetRemainExperienceToNextLevel()
	{
		if (sInstance.dummyShopLevel == sInstance.param.GetLimitLevel())
		{
			return -1;
		}
		return sInstance._GetRemainExperience(sInstance.dummyShopLevel, sInstance.dummyTotalExperience);
	}

	public static int GetDummyTotalExperience()
	{
		return sInstance.dummyTotalExperience;
	}

	public static int GetMaxShopLevel()
	{
		return sInstance.dummyMaxShopLevel;
	}

	public static int GetTotalExpByOrder()
	{
		return sInstance.totalExperience;
	}

	public static bool IsOpened()
	{
		return sInstance.opened;
	}

	public static void Initialize(int maxLevel, bool opened, int totalExp, Dictionary<int, int> yetCount, Dictionary<string, int> yetCount2)
	{
		sInstance.maxShopLevel = maxLevel;
		sInstance.totalExperience = totalExp;
		sInstance.opened = opened || PlayerController.GetLevel() >= 3;
		sInstance.yetCountItems = new Dictionary<ItemList, int>();
		if (yetCount != null && yetCount.Count > 0)
		{
			foreach (KeyValuePair<int, int> item in yetCount)
			{
				sInstance.yetCountItems.Add((ItemList)item.Key, item.Value);
			}
		}
		else if (yetCount2 != null && yetCount2.Count > 0)
		{
			foreach (KeyValuePair<string, int> item2 in yetCount2)
			{
				try
				{
					ItemList key = (ItemList)(int)Enum.Parse(typeof(ItemList), item2.Key);
					sInstance.yetCountItems.Add(key, item2.Value);
				}
				catch (Exception)
				{
				}
			}
		}
		sInstance._Reset();
		OrderShopPositionManager.sInstance.SetShop(true);
	}

	public static void Initialize()
	{
		Initialize(0, false, sInstance._CalculateExperiencePointByMap(), new Dictionary<int, int>(), new Dictionary<string, int>());
	}

	public static void Open()
	{
		sInstance.opened = true;
	}

	public static int GetExperience()
	{
		return sInstance._GetExperience();
	}

	public static int GetNextLevelExperience()
	{
		return sInstance.param.GetNeedLevelUpExperience(sInstance.shopLevel);
	}

	public static float GetExperiencePersent()
	{
		return Mathf.Clamp01((float)GetExperience() / (float)GetNextLevelExperience());
	}

	private int _GetExperience()
	{
		int num = totalExperience;
		for (int i = 0; i < shopLevel; i++)
		{
			num -= param.GetNeedLevelUpExperience(i);
		}
		return num;
	}

	private void _AddDummyShopExperience(int point)
	{
		dummyTotalExperience += point;
		int num = _GetLevelByTotalExperience(dummyTotalExperience);
		if (dummyShopLevel != num)
		{
			int num2 = dummyMaxShopLevel;
			dummyMaxShopLevel = Mathf.Max(dummyMaxShopLevel, num);
			dummyShopLevel = num;
			if (num > num2)
			{
				_OnDummyLevelUp(num);
			}
		}
	}

	private int _GetLevelByTotalExperience(int e)
	{
		int i;
		for (i = 0; i < param.GetLimitLevel(); i++)
		{
			int needLevelUpExperience = param.GetNeedLevelUpExperience(i);
			if (e < needLevelUpExperience)
			{
				return i;
			}
			e -= needLevelUpExperience;
		}
		return i;
	}

	private int _GetRemainExperience(int level, int total)
	{
		if (level == param.GetLimitLevel())
		{
			return -1;
		}
		for (int i = 0; i <= level; i++)
		{
			int needLevelUpExperience = param.GetNeedLevelUpExperience(i);
			total -= needLevelUpExperience;
		}
		return -total;
	}

	private void _SetExperience(int e)
	{
		int num = e - totalExperience;
		totalExperience = e;
		if (shopLevel >= 0)
		{
			shopLevel = _GetLevelByTotalExperience(totalExperience);
			maxShopLevel = Mathf.Max(maxShopLevel, shopLevel);
		}
		if (num < 0)
		{
			dummyTotalExperience += num;
		}
	}

	private int _CalculateExperiencePointByMap()
	{
		int num = 0;
		MapGridController[] mapGrid = MapController.m_MapGrid;
		foreach (MapGridController mapGridController in mapGrid)
		{
			int objectType = mapGridController.m_ObjectType;
			num += GetExperiencePointByItem((ItemList)objectType);
		}
		return num;
	}

	private void _Reset()
	{
		_SetExperience(totalExperience);
		dummyTotalExperience = totalExperience;
		dummyMaxShopLevel = maxShopLevel;
		dummyShopLevel = shopLevel;
	}

	public static void DebugAddShopLevel()
	{
		AddShopLevel();
	}

	public static void AddShopLevel()
	{
		int remainExperienceToNextLevel = GetRemainExperienceToNextLevel();
		AddShopExperience(remainExperienceToNextLevel);
		AddDummyShopExperience(remainExperienceToNextLevel);
		AchievementController.sInstance.Overwrite("EXTEND_SHOP_HOUSE", GetShopLevel());
	}

	private void Awake()
	{
		sInstance = this;
	}
}
