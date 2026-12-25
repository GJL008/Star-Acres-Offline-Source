using System;
using System.Collections.Generic;

[Serializable]
public class ExplorerParameterModel
{
	private static bool m_IsEnable = false;

	public static int DROP_TIMBER_COUNT = 1;

	public static float ORDER_SCOOP_RATE = ExplorerParameterSettings.ORDER_SCOOP_RATE;

	public static List<DropPerItem> ORDER_SCOOP_TYPE_RATE = ExplorerParameterSettings.ORDER_SCOOP_TYPE_RATE;

	public static Dictionary<ItemList, int> EXPLORING_TIME = ExplorerParameterSettings.EXPLORING_TIME;

	public static Dictionary<ItemList, int> EXPLORING_MIN_DELIVERABLES_AT_ONE_TIME = ExplorerParameterSettings.EXPLORING_MIN_DELIVERABLES_AT_ONE_TIME;

	public static Dictionary<ItemList, int> EXPLORING_MAX_DELIVERABLES_AT_ONE_TIME = ExplorerParameterSettings.EXPLORING_MAX_DELIVERABLES_AT_ONE_TIME;

	public static Dictionary<ItemList, Dictionary<ItemList, int>> MINERAL_POP_RATE = ExplorerParameterSettings.MINERAL_POP_RATE;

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

	public static void SetServerExplorerParameters(ServerParameterModel param = null)
	{
		if (param == null)
		{
			Debug.LogError("SetExplorerParameters FAILURE");
			IsEnable = false;
			return;
		}
		IsEnable = true;
		DROP_TIMBER_COUNT = param.DROP_TIMBER_COUNT;
		ORDER_SCOOP_RATE = param.ORDER_SCOOP_RATE;
		ORDER_SCOOP_TYPE_RATE = _SetDropPerItemList(param.ORDER_SCOOP_TYPE_RATE);
		EXPLORING_TIME = _SetExplorerParameter(param.EXPLORING_TIME);
		EXPLORING_MIN_DELIVERABLES_AT_ONE_TIME = _SetExplorerParameter(param.EXPLORING_MIN_DELIVERABLES_AT_ONE_TIME);
		EXPLORING_MAX_DELIVERABLES_AT_ONE_TIME = _SetExplorerParameter(param.EXPLORING_MAX_DELIVERABLES_AT_ONE_TIME);
		MINERAL_POP_RATE = _SetMeneralPopRate(param.MINERAL_POP_RATE);
	}

	public static Dictionary<ItemList, int> _SetExplorerParameter(List<ExplorerParameterServerModel> param)
	{
		Dictionary<ItemList, int> dictionary = new Dictionary<ItemList, int>();
		if (param != null)
		{
			foreach (ExplorerParameterServerModel item in param)
			{
				dictionary.Add(ItemUtility.GetItemListById(item.itemId), item.count);
			}
			return dictionary;
		}
		m_IsEnable = false;
		Debug.Log("Explorer Parameter Not Found");
		return null;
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
		Debug.Log("Order Scoop Parameter Not Found");
		return null;
	}

	public static Dictionary<ItemList, Dictionary<ItemList, int>> _SetMeneralPopRate(List<MineralPopRateModel> param)
	{
		Dictionary<ItemList, Dictionary<ItemList, int>> dictionary = new Dictionary<ItemList, Dictionary<ItemList, int>>();
		if (param != null)
		{
			foreach (MineralPopRateModel item in param)
			{
				ItemList itemListById = ItemUtility.GetItemListById(item.toolId);
				Dictionary<ItemList, int> dictionary2 = new Dictionary<ItemList, int>();
				foreach (MineralWeightModel item2 in item.mineralWeight)
				{
					dictionary2.Add(ItemUtility.GetItemListById(item2.mineralId), item2.weight);
				}
				dictionary.Add(itemListById, dictionary2);
			}
			return dictionary;
		}
		m_IsEnable = false;
		Debug.Log("Mineral Pop Rate Parameter Not Found");
		return null;
	}
}
