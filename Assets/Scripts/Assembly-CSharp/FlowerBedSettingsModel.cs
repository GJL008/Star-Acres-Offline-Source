using System;
using System.Collections.Generic;

[Serializable]
public class FlowerBedSettingsModel
{
	private static bool m_IsEnable = false;

	public static float ORDER_SEED_RATE = 0.05f;

	public static List<DropPerItem> ORDER_SEED_TYPE_RATE = FlowerBedSettingsBase.ORDER_SEED_TYPE_RATE;

	public static float NORMAL_MOLE_SEED_RATE = FlowerBedSettingsBase.NORMAL_MOLE_SEED_RATE;

	public static List<DropPerItem> NORMAL_MOLE_PARAM = FlowerBedSettingsBase.NORMAL_MOLE_PARAM;

	public static int BIG_MOLE_SEED_RATIO = 10;

	public static int BIG_MOLE_MAX_COUNT = 1;

	public static List<DropPerItem> BIG_MOLE_PARAM = FlowerBedSettingsBase.BIG_MOLE_PARAM;

	public static float NORMAL_CRAB_SEED_RATE = FlowerBedSettingsBase.NORMAL_CRAB_SEED_RATE;

	public static List<DropPerItem> NORMAL_CRAB_PARAM = FlowerBedSettingsBase.NORMAL_CRAB_PARAM;

	public static int BIG_CRAB_SEED_RATIO = 10;

	public static int BIG_CRAB_MAX_COUNT = 1;

	public static List<DropPerItem> BIG_CRAB_PARAM = FlowerBedSettingsBase.BIG_CRAB_PARAM;

	public static float BUTTERFLY_APPER_RATE = FlowerBedSettingsBase.BUTTERFLY_APPER_RATE;

	public static List<DropPerItem> NORMAL_BUTTERFLY_PARAM = FlowerBedSettingsBase.NORMAL_BUTTERFLY_PARAM;

	public static int BUTTERFLY_APPER_SEED_COUNT = FlowerBedSettingsBase.BUTTERFLY_APPER_SEED_COUNT;

	public static int MAX_BUTTERFLY_COUNT = FlowerBedSettingsBase.MAX_BUTTERFLY_COUNT;

	public static int MAX_BUTTERFLY_COUNT_IN_TERM = FlowerBedSettingsBase.MAX_BUTTERFLY_COUNT_IN_TERM;

	public static int BUTTERFLY_REAPPER_TIME = FlowerBedSettingsBase.BUTTERFLY_REAPPER_TIME;

	public static Dictionary<ItemList, Dictionary<ItemList, int>> FLOWER_POP_RATE = FlowerBedSettingsBase.FLOWER_POP_RATE;

	public static bool IsEnable
	{
		get
		{
			return m_IsEnable;
		}
		set
		{
			m_IsEnable = value;
		}
	}

	public static void SetServerFlowerParameters(ServerParameterModel param = null)
	{
		if (param == null)
		{
			IsEnable = false;
		}
		else
		{
			IsEnable = true;
			ORDER_SEED_RATE = param.ORDER_SEED_RATE;
			ORDER_SEED_TYPE_RATE = _SetDropPerItemList(param.ORDER_SEED_TYPE_RATE);
			NORMAL_MOLE_SEED_RATE = param.NORMAL_MOLE_SEED_RATE;
			NORMAL_MOLE_PARAM = _SetDropPerItemList(param.NORMAL_MOLE_PARAM);
			BIG_MOLE_SEED_RATIO = param.BIG_CRAB_SEED_RATIO;
			BIG_MOLE_MAX_COUNT = param.BIG_CRAB_MAX_COUNT;
			BIG_MOLE_PARAM = _SetDropPerItemList(param.BIG_MOLE_PARAM);
			NORMAL_CRAB_SEED_RATE = param.NORMAL_CRAB_SEED_RATE;
			NORMAL_CRAB_PARAM = _SetDropPerItemList(param.NORMAL_CRAB_PARAM);
			BIG_CRAB_SEED_RATIO = param.BIG_CRAB_SEED_RATIO;
			BIG_CRAB_MAX_COUNT = param.BIG_CRAB_MAX_COUNT;
			BIG_CRAB_PARAM = _SetDropPerItemList(param.BIG_CRAB_PARAM);
			BUTTERFLY_APPER_RATE = param.BUTTERFLY_APPER_RATE;
			NORMAL_BUTTERFLY_PARAM = _SetDropPerItemList(param.NORMAL_BUTTERFLY_PARAM);
			BUTTERFLY_APPER_SEED_COUNT = param.BUTTERFLY_APPER_SEED_COUNT;
			MAX_BUTTERFLY_COUNT = param.MAX_BUTTERFLY_COUNT;
			MAX_BUTTERFLY_COUNT_IN_TERM = param.MAX_BUTTERFLY_COUNT_IN_TERM;
			FLOWER_POP_RATE = _SetFlowerPopRate(param.FLOWER_POP_RATE);
		}
		FlowerBedSettingsUtil.I.ClearCache();
	}

	public static List<DropPerItem> _SetDropPerItemList(List<DropPerItemModel> param)
	{
		List<DropPerItem> list = new List<DropPerItem>();
		if (param != null)
		{
			foreach (DropPerItemModel item in param)
			{
				DropPerItem dropPerItem = new DropPerItem();
				dropPerItem.Per = item.per;
				dropPerItem.Item = ItemUtility.GetItemListById(item.item);
				dropPerItem.Qua = item.quantity;
				list.Add(dropPerItem);
			}
			return list;
		}
		m_IsEnable = false;
		Debug.LogError("Flower Parameter Not Found");
		return null;
	}

	public static Dictionary<ItemList, Dictionary<ItemList, int>> _SetFlowerPopRate(List<FlowerPopRateModel> param)
	{
		Dictionary<ItemList, Dictionary<ItemList, int>> dictionary = new Dictionary<ItemList, Dictionary<ItemList, int>>();
		if (param != null)
		{
			foreach (FlowerPopRateModel item in param)
			{
				ItemList itemListById = ItemUtility.GetItemListById(item.seedId);
				Dictionary<ItemList, int> dictionary2 = new Dictionary<ItemList, int>();
				foreach (FlowerWeightModel item2 in item.flowerWeight)
				{
					dictionary2.Add(ItemUtility.GetItemListById(item2.flowerId), item2.weight);
				}
				dictionary.Add(itemListById, dictionary2);
			}
			return dictionary;
		}
		m_IsEnable = false;
		Debug.LogError("Flower Parameter Not Found");
		return null;
	}
}
