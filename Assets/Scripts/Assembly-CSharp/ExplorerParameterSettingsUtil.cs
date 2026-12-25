using System.Collections.Generic;
using UnityEngine;

public class ExplorerParameterSettingsUtil
{
	private static ExplorerParameterSettingsUtil m_Instance = null;

	private static Dictionary<ItemList, Dictionary<int, ItemList>> m_CacheMineralLot = new Dictionary<ItemList, Dictionary<int, ItemList>>();

	private Dictionary<int, Pair<ItemList, int>> m_CacheOrderScoopLot;

	public static ExplorerParameterSettingsUtil I
	{
		get
		{
			return GetInstance();
		}
	}

	private ExplorerParameterSettingsUtil()
	{
	}

	private static ExplorerParameterSettingsUtil GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new ExplorerParameterSettingsUtil();
		}
		return m_Instance;
	}

	public float SetExploringTime(ItemList tool)
	{
		return ExplorerParameterSettings.EXPLORING_TIME[tool];
	}

	public int SetExploringMinDeliverablesAtOneTime(ItemList tool)
	{
		return ExplorerParameterSettings.EXPLORING_MIN_DELIVERABLES_AT_ONE_TIME[tool];
	}

	public int SetExploringMaxDeliverablesAtOneTime(ItemList tool)
	{
		return ExplorerParameterSettings.EXPLORING_MAX_DELIVERABLES_AT_ONE_TIME[tool];
	}

	public ItemList LotMineral(ItemList tool)
	{
		m_CacheMineralLot.Clear();
		if (!m_CacheMineralLot.ContainsKey(tool))
		{
			m_CacheMineralLot.Add(tool, new Dictionary<int, ItemList>());
			int num = 0;
			foreach (KeyValuePair<ItemList, int> item in ExplorerParameterSettings.MINERAL_POP_RATE[tool])
			{
				for (int i = 0; i < item.Value; i++)
				{
					m_CacheMineralLot[tool].Add(num, item.Key);
					num++;
				}
			}
		}
		return m_CacheMineralLot[tool][Random.Range(0, m_CacheMineralLot[tool].Count)];
	}

	public Pair<ItemList, int> LotOrderScoop()
	{
		if (m_CacheOrderScoopLot == null)
		{
			m_CacheOrderScoopLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in ExplorerParameterSettings.ORDER_SCOOP_TYPE_RATE)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheOrderScoopLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheOrderScoopLot[Random.Range(0, m_CacheOrderScoopLot.Count)];
	}
}
