using System.Collections.Generic;
using UnityEngine;

public class PKidsSettings
{
	private static PKidsSettings m_Instance = null;

	public static string EVENT_NAME = "PKIDS";

	public static int ENABLE_LEVEL = 10;

	private static readonly HashSet<ItemList> PKidsDecoparts = new HashSet<ItemList>
	{
		ItemList.PKIDSSTAGE,
		ItemList.PKIDSSWING,
		ItemList.PKIDSFOUNTAIN
	};

	private Dictionary<int, Pair<ItemList, int>> m_CacheOrderPKidsCoinLot;

	public static PKidsSettings I
	{
		get
		{
			return GetInstance();
		}
	}

	public static float ORDER_PKIDSCOIN_RATE
	{
		get
		{
			if (PKidsParameterModel.IsEnable)
			{
				return PKidsParameterModel.ORDER_PKIDSCOIN_RATE;
			}
			return 1f;
		}
	}

	public static List<DropPerItem> ORDER_PKIDSCOIN_TYPE_RATE
	{
		get
		{
			if (PKidsParameterModel.IsEnable)
			{
				return PKidsParameterModel.ORDER_PKIDSCOIN_TYPE_RATE;
			}
			return PKidsParameterBase.ORDER_PKIDSCOIN_TYPE_RATE;
		}
	}

	private PKidsSettings()
	{
	}

	private static PKidsSettings GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new PKidsSettings();
		}
		return m_Instance;
	}

	public bool IsPKidsDecoparts(ItemList item)
	{
		foreach (ItemList pKidsDecopart in PKidsDecoparts)
		{
			if (pKidsDecopart == item)
			{
				return true;
			}
		}
		return false;
	}

	public Pair<ItemList, int> LotOrderPKidsCoin()
	{
		if (m_CacheOrderPKidsCoinLot == null)
		{
			m_CacheOrderPKidsCoinLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in ORDER_PKIDSCOIN_TYPE_RATE)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheOrderPKidsCoinLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheOrderPKidsCoinLot[Random.Range(0, m_CacheOrderPKidsCoinLot.Count)];
	}

	public void ClearCache()
	{
		m_CacheOrderPKidsCoinLot = null;
	}
}
