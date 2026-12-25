using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FlowerBedSettingsUtil
{
	private static FlowerBedSettingsUtil m_Instance;

	private HashSet<ItemList> m_CacheFlowerList;

	private HashSet<ItemList> m_CacheFlowerSeedList;

	private Dictionary<ItemList, Dictionary<int, ItemList>> m_CacheSeedLot = new Dictionary<ItemList, Dictionary<int, ItemList>>();

	private Dictionary<int, Pair<ItemList, int>> m_CacheOrderSeedLot;

	private Dictionary<int, Pair<ItemList, int>> m_CacheMoleLot;

	private Dictionary<int, Pair<ItemList, int>> m_CacheBigMoleLot;

	private Dictionary<int, Pair<ItemList, int>> m_CacheNormalCrabLot;

	private Dictionary<int, Pair<ItemList, int>> m_CacheBigCrabLot;

	private Dictionary<int, Pair<ItemList, int>> m_CacheButterflyLot;

	private Dictionary<int, string> m_CacheTerm;

	private Dictionary<FlowerBedSettingsBase.VARIETY, List<ItemList>> m_Variety2Flower = new Dictionary<FlowerBedSettingsBase.VARIETY, List<ItemList>>();

	private Dictionary<ItemList, Dictionary<ItemList, int>> m_LotData = new Dictionary<ItemList, Dictionary<ItemList, int>>();

	public static FlowerBedSettingsUtil I
	{
		get
		{
			return GetInstance();
		}
	}

	public HashSet<ItemList> FlowerList
	{
		get
		{
			if (m_CacheFlowerList == null)
			{
				m_CacheFlowerList = new HashSet<ItemList>();
				ItemListParam.InnerClass[] param = GameController.sInstance.m_ItemList.Param;
				foreach (ItemListParam.InnerClass innerClass in param)
				{
					if (innerClass.ShopType == ShopType.FLOWER)
					{
						m_CacheFlowerList.Add(innerClass.ObjectName);
					}
				}
			}
			return m_CacheFlowerList;
		}
	}

	public HashSet<ItemList> FlowerSeedList
	{
		get
		{
			if (m_CacheFlowerSeedList == null)
			{
				m_CacheFlowerSeedList = new HashSet<ItemList>();
				ItemListParam.InnerClass[] param = GameController.sInstance.m_ItemList.Param;
				foreach (ItemListParam.InnerClass innerClass in param)
				{
					if (innerClass.ShopType == ShopType.FLOWERSEED)
					{
						m_CacheFlowerSeedList.Add(innerClass.ObjectName);
					}
				}
			}
			return m_CacheFlowerSeedList;
		}
	}

	private FlowerBedSettingsUtil()
	{
	}

	private static FlowerBedSettingsUtil GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new FlowerBedSettingsUtil();
		}
		return m_Instance;
	}

	public void ClearCache()
	{
		m_CacheSeedLot = new Dictionary<ItemList, Dictionary<int, ItemList>>();
		m_CacheOrderSeedLot = null;
		m_CacheMoleLot = null;
		m_CacheBigMoleLot = null;
		m_CacheNormalCrabLot = null;
		m_CacheBigCrabLot = null;
		m_CacheButterflyLot = null;
	}

	public ItemList LotFlower(ItemList seed)
	{
		if (!m_CacheSeedLot.ContainsKey(seed))
		{
			m_CacheSeedLot.Add(seed, new Dictionary<int, ItemList>());
			int num = 0;
			foreach (KeyValuePair<ItemList, int> item in FlowerBedSettings.FLOWER_POP_RATE[seed])
			{
				for (int i = 0; i < item.Value; i++)
				{
					m_CacheSeedLot[seed].Add(num, item.Key);
					num++;
				}
			}
		}
		return m_CacheSeedLot[seed][UnityEngine.Random.Range(0, m_CacheSeedLot[seed].Count)];
	}

	public Pair<ItemList, int> LotOrderSeed()
	{
		if (m_CacheOrderSeedLot == null)
		{
			m_CacheOrderSeedLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in FlowerBedSettings.ORDER_SEED_TYPE_RATE)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheOrderSeedLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheOrderSeedLot[UnityEngine.Random.Range(0, m_CacheOrderSeedLot.Count)];
	}

	public Pair<ItemList, int> LotNormalMole()
	{
		if (m_CacheMoleLot == null)
		{
			m_CacheMoleLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in FlowerBedSettings.NORMAL_MOLE_PARAM)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheMoleLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheMoleLot[UnityEngine.Random.Range(0, m_CacheMoleLot.Count)];
	}

	public Pair<ItemList, int> LotBigMole()
	{
		if (m_CacheBigMoleLot == null)
		{
			m_CacheBigMoleLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in FlowerBedSettings.BIG_MOLE_PARAM)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheBigMoleLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheBigMoleLot[UnityEngine.Random.Range(0, m_CacheBigMoleLot.Count)];
	}

	public Pair<ItemList, int> LotNormalCrab()
	{
		if (m_CacheNormalCrabLot == null)
		{
			m_CacheNormalCrabLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in FlowerBedSettings.NORMAL_CRAB_PARAM)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheNormalCrabLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheNormalCrabLot[UnityEngine.Random.Range(0, m_CacheNormalCrabLot.Count)];
	}

	public Pair<ItemList, int> LotBigCrab()
	{
		if (m_CacheBigCrabLot == null)
		{
			m_CacheBigCrabLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in FlowerBedSettings.BIG_CRAB_PARAM)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheBigCrabLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheBigCrabLot[UnityEngine.Random.Range(0, m_CacheBigCrabLot.Count)];
	}

	public Pair<ItemList, int> LotNormalButterfly()
	{
		if (m_CacheButterflyLot == null)
		{
			m_CacheButterflyLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in FlowerBedSettings.NORMAL_BUTTERFLY_PARAM)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheButterflyLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheButterflyLot[UnityEngine.Random.Range(0, m_CacheButterflyLot.Count)];
	}

	public int GetButterflyDayCount()
	{
		string text = GetDate() + GetTerm();
		if (text != PrefsAccessor.GetButterflyTerm())
		{
			PrefsAccessor.SetButterflyTerm(GetDate(), GetTerm());
			PrefsAccessor.SetButterflyCount(0);
		}
		return PrefsAccessor.GetButterflyCount();
	}

	public void SetButterflyTermCount(int count)
	{
		string text = GetDate() + GetTerm();
		if (text != PrefsAccessor.GetButterflyTerm())
		{
			PrefsAccessor.SetButterflyTerm(GetDate(), GetTerm());
			PrefsAccessor.SetButterflyCount(0);
		}
		PrefsAccessor.SetButterflyCount(count);
	}

	private string GetTerm()
	{
		if (m_CacheTerm == null)
		{
			m_CacheTerm = new Dictionary<int, string>();
			for (int i = 0; i < 24; i++)
			{
				for (int j = 0; j < 60; j++)
				{
					int num = i * 60 + j;
					m_CacheTerm.Add(num, (num / FlowerBedSettings.BUTTERFLY_TERM_OF_MIN).ToString());
				}
			}
		}
		int num2 = int.Parse(DateTime.Now.ToString("HH"));
		int num3 = int.Parse(DateTime.Now.ToString("mm"));
		return m_CacheTerm[num2 * 60 + num3];
	}

	private string GetDate()
	{
		return DateTime.Now.ToString("yyyyMMdd");
	}

	public List<ItemList> GetTargetVariety(FlowerBedSettingsBase.VARIETY variety)
	{
		switch (variety)
		{
		case FlowerBedSettingsBase.VARIETY.FLORIST_ROSE:
			if (!m_Variety2Flower.ContainsKey(FlowerBedSettingsBase.VARIETY.FLORIST_ROSE))
			{
				m_Variety2Flower.Add(FlowerBedSettingsBase.VARIETY.FLORIST_ROSE, (from c in FlowerBedSettings.FLOWER_MATERIAL
					where c.Value.Variety == FlowerBedSettingsBase.VARIETY.FLORIST_ROSE
					select c.Key).ToList());
			}
			return m_Variety2Flower[FlowerBedSettingsBase.VARIETY.FLORIST_ROSE];
		case FlowerBedSettingsBase.VARIETY.FLORIST_TULIP:
			if (!m_Variety2Flower.ContainsKey(FlowerBedSettingsBase.VARIETY.FLORIST_TULIP))
			{
				m_Variety2Flower.Add(FlowerBedSettingsBase.VARIETY.FLORIST_TULIP, (from c in FlowerBedSettings.FLOWER_MATERIAL
					where c.Value.Variety == FlowerBedSettingsBase.VARIETY.FLORIST_TULIP
					select c.Key).ToList());
			}
			return m_Variety2Flower[FlowerBedSettingsBase.VARIETY.FLORIST_TULIP];
		case FlowerBedSettingsBase.VARIETY.FLORIST_PANSY:
			if (!m_Variety2Flower.ContainsKey(FlowerBedSettingsBase.VARIETY.FLORIST_PANSY))
			{
				m_Variety2Flower.Add(FlowerBedSettingsBase.VARIETY.FLORIST_PANSY, (from c in FlowerBedSettings.FLOWER_MATERIAL
					where c.Value.Variety == FlowerBedSettingsBase.VARIETY.FLORIST_PANSY
					select c.Key).ToList());
			}
			return m_Variety2Flower[FlowerBedSettingsBase.VARIETY.FLORIST_PANSY];
		case FlowerBedSettingsBase.VARIETY.FLORIST_VIOLET:
			if (!m_Variety2Flower.ContainsKey(FlowerBedSettingsBase.VARIETY.FLORIST_VIOLET))
			{
				m_Variety2Flower.Add(FlowerBedSettingsBase.VARIETY.FLORIST_VIOLET, (from c in FlowerBedSettings.FLOWER_MATERIAL
					where c.Value.Variety == FlowerBedSettingsBase.VARIETY.FLORIST_VIOLET
					select c.Key).ToList());
			}
			return m_Variety2Flower[FlowerBedSettingsBase.VARIETY.FLORIST_VIOLET];
		case FlowerBedSettingsBase.VARIETY.FLORIST_SWEETPEA:
			if (!m_Variety2Flower.ContainsKey(FlowerBedSettingsBase.VARIETY.FLORIST_SWEETPEA))
			{
				m_Variety2Flower.Add(FlowerBedSettingsBase.VARIETY.FLORIST_SWEETPEA, (from c in FlowerBedSettings.FLOWER_MATERIAL
					where c.Value.Variety == FlowerBedSettingsBase.VARIETY.FLORIST_SWEETPEA
					select c.Key).ToList());
			}
			return m_Variety2Flower[FlowerBedSettingsBase.VARIETY.FLORIST_SWEETPEA];
		case FlowerBedSettingsBase.VARIETY.FLORIST_NARCISSUS:
			if (!m_Variety2Flower.ContainsKey(FlowerBedSettingsBase.VARIETY.FLORIST_NARCISSUS))
			{
				m_Variety2Flower.Add(FlowerBedSettingsBase.VARIETY.FLORIST_NARCISSUS, (from c in FlowerBedSettings.FLOWER_MATERIAL
					where c.Value.Variety == FlowerBedSettingsBase.VARIETY.FLORIST_NARCISSUS
					select c.Key).ToList());
			}
			return m_Variety2Flower[FlowerBedSettingsBase.VARIETY.FLORIST_NARCISSUS];
		default:
			Debug.LogError("Invalid Rank.");
			return null;
		}
	}

	public void SaveLotFloristGoods(ItemList goods, Dictionary<ItemList, int> lotInfo)
	{
		if (m_LotData.ContainsKey(goods))
		{
			m_LotData[goods] = lotInfo;
		}
		else
		{
			m_LotData.Add(goods, lotInfo);
		}
	}

	public Dictionary<ItemList, int> LoadLotFloristGoods(ItemList goods)
	{
		return m_LotData[goods];
	}

	public Dictionary<ItemList, int> LotFloristGoods(ItemList goods)
	{
		Dictionary<ItemList, int> dictionary = new Dictionary<ItemList, int>();
		Dictionary<ItemList, int> dictionary2 = new Dictionary<ItemList, int>();
		foreach (ItemList item in GetTargetVariety(FlowerBedSettingsBase.VARIETY.FLORIST_ROSE))
		{
			dictionary2.Add(item, PlayerController.GetItemCount(item));
		}
		Dictionary<ItemList, int> dictionary3 = new Dictionary<ItemList, int>();
		foreach (ItemList item2 in GetTargetVariety(FlowerBedSettingsBase.VARIETY.FLORIST_TULIP))
		{
			dictionary3.Add(item2, PlayerController.GetItemCount(item2));
		}
		Dictionary<ItemList, int> dictionary4 = new Dictionary<ItemList, int>();
		foreach (ItemList item3 in GetTargetVariety(FlowerBedSettingsBase.VARIETY.FLORIST_PANSY))
		{
			dictionary4.Add(item3, PlayerController.GetItemCount(item3));
		}
		Dictionary<ItemList, int> dictionary5 = new Dictionary<ItemList, int>();
		foreach (ItemList item4 in GetTargetVariety(FlowerBedSettingsBase.VARIETY.FLORIST_VIOLET))
		{
			dictionary5.Add(item4, PlayerController.GetItemCount(item4));
		}
		Dictionary<ItemList, int> dictionary6 = new Dictionary<ItemList, int>();
		foreach (ItemList item5 in GetTargetVariety(FlowerBedSettingsBase.VARIETY.FLORIST_SWEETPEA))
		{
			dictionary6.Add(item5, PlayerController.GetItemCount(item5));
		}
		Dictionary<ItemList, int> dictionary7 = new Dictionary<ItemList, int>();
		foreach (ItemList item6 in GetTargetVariety(FlowerBedSettingsBase.VARIETY.FLORIST_NARCISSUS))
		{
			dictionary7.Add(item6, PlayerController.GetItemCount(item6));
		}
		foreach (FlowerBedSettingsBase.GoodsMaterial item7 in FlowerBedSettings.FLORIST_GOODS_MATERIAL[goods])
		{
			for (int i = 0; i < item7.Count; i++)
			{
				ItemList itemList = ItemList.NONE;
				switch (item7.Variety)
				{
				case FlowerBedSettingsBase.VARIETY.NONE:
					if (dictionary.ContainsKey(ItemList.NONE))
					{
						continue;
					}
					itemList = ItemList.NONE;
					break;
				case FlowerBedSettingsBase.VARIETY.FLORIST_ROSE:
				{
					List<ItemList> list6 = new List<ItemList>();
					foreach (KeyValuePair<ItemList, int> item8 in dictionary2)
					{
						if (0 < item8.Value)
						{
							list6.Add(item8.Key);
						}
					}
					if (0 < list6.Count)
					{
						itemList = list6[UnityEngine.Random.Range(0, list6.Count)];
						Dictionary<ItemList, int> dictionary19;
						Dictionary<ItemList, int> dictionary18 = (dictionary19 = dictionary2);
						ItemList key2;
						ItemList key7 = (key2 = itemList);
						int num = dictionary19[key2];
						dictionary18[key7] = num - 1;
					}
					else
					{
						itemList = ItemList.FLORISTROSEWHITE;
					}
					break;
				}
				case FlowerBedSettingsBase.VARIETY.FLORIST_TULIP:
				{
					List<ItemList> list4 = new List<ItemList>();
					foreach (KeyValuePair<ItemList, int> item9 in dictionary3)
					{
						if (0 < item9.Value)
						{
							list4.Add(item9.Key);
						}
					}
					if (0 < list4.Count)
					{
						itemList = list4[UnityEngine.Random.Range(0, list4.Count)];
						Dictionary<ItemList, int> dictionary15;
						Dictionary<ItemList, int> dictionary14 = (dictionary15 = dictionary3);
						ItemList key2;
						ItemList key5 = (key2 = itemList);
						int num = dictionary15[key2];
						dictionary14[key5] = num - 1;
					}
					else
					{
						itemList = ItemList.FLORISTTULIPWHITE;
					}
					break;
				}
				case FlowerBedSettingsBase.VARIETY.FLORIST_PANSY:
				{
					List<ItemList> list2 = new List<ItemList>();
					foreach (KeyValuePair<ItemList, int> item10 in dictionary4)
					{
						if (0 < item10.Value)
						{
							list2.Add(item10.Key);
						}
					}
					if (0 < list2.Count)
					{
						itemList = list2[UnityEngine.Random.Range(0, list2.Count)];
						Dictionary<ItemList, int> dictionary11;
						Dictionary<ItemList, int> dictionary10 = (dictionary11 = dictionary4);
						ItemList key2;
						ItemList key3 = (key2 = itemList);
						int num = dictionary11[key2];
						dictionary10[key3] = num - 1;
					}
					else
					{
						itemList = ItemList.FLORISTPANSYWHITE;
					}
					break;
				}
				case FlowerBedSettingsBase.VARIETY.FLORIST_VIOLET:
				{
					List<ItemList> list3 = new List<ItemList>();
					foreach (KeyValuePair<ItemList, int> item11 in dictionary5)
					{
						if (0 < item11.Value)
						{
							list3.Add(item11.Key);
						}
					}
					if (0 < list3.Count)
					{
						itemList = list3[UnityEngine.Random.Range(0, list3.Count)];
						Dictionary<ItemList, int> dictionary13;
						Dictionary<ItemList, int> dictionary12 = (dictionary13 = dictionary5);
						ItemList key2;
						ItemList key4 = (key2 = itemList);
						int num = dictionary13[key2];
						dictionary12[key4] = num - 1;
					}
					else
					{
						itemList = ItemList.FLORISTVIOLETWHITE;
					}
					break;
				}
				case FlowerBedSettingsBase.VARIETY.FLORIST_SWEETPEA:
				{
					List<ItemList> list5 = new List<ItemList>();
					foreach (KeyValuePair<ItemList, int> item12 in dictionary6)
					{
						if (0 < item12.Value)
						{
							list5.Add(item12.Key);
						}
					}
					if (0 < list5.Count)
					{
						itemList = list5[UnityEngine.Random.Range(0, list5.Count)];
						Dictionary<ItemList, int> dictionary17;
						Dictionary<ItemList, int> dictionary16 = (dictionary17 = dictionary6);
						ItemList key2;
						ItemList key6 = (key2 = itemList);
						int num = dictionary17[key2];
						dictionary16[key6] = num - 1;
					}
					else
					{
						itemList = ItemList.FLORISTSWEETPEAWHITE;
					}
					break;
				}
				case FlowerBedSettingsBase.VARIETY.FLORIST_NARCISSUS:
				{
					List<ItemList> list = new List<ItemList>();
					foreach (KeyValuePair<ItemList, int> item13 in dictionary7)
					{
						if (0 < item13.Value)
						{
							list.Add(item13.Key);
						}
					}
					if (0 < list.Count)
					{
						itemList = list[UnityEngine.Random.Range(0, list.Count)];
						Dictionary<ItemList, int> dictionary9;
						Dictionary<ItemList, int> dictionary8 = (dictionary9 = dictionary7);
						ItemList key2;
						ItemList key = (key2 = itemList);
						int num = dictionary9[key2];
						dictionary8[key] = num - 1;
					}
					else
					{
						itemList = ItemList.FLORISTNARCISSUSWHITE;
					}
					break;
				}
				}
				if (dictionary.ContainsKey(itemList))
				{
					Dictionary<ItemList, int> dictionary21;
					Dictionary<ItemList, int> dictionary20 = (dictionary21 = dictionary);
					ItemList key2;
					ItemList key8 = (key2 = itemList);
					int num = dictionary21[key2];
					dictionary20[key8] = num + 1;
				}
				else
				{
					dictionary.Add(itemList, 1);
				}
			}
		}
		return dictionary;
	}
}
