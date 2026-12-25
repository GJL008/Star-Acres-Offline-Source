using System;
using System.Collections.Generic;
using UnityEngine;

public class FunassyiSettings
{
	private const int EVENT_ID = 1;

	private const string EVENT_NAME = "Funassy";

	public const int MAX_VISITOR_COUNT = 1;

	public const int ENABLE_LEVEL = 27;

	public const int MAX_SKIP_COUT = 12;

	public const int DEFAULT_REVISIT_TIME_BYEBYE = 3900;

	public const int DEFAULT_REVISIT_TIME_CLEAR = 3600;

	public const int MIN_REVISIT_TIME_BYEBYE = 300;

	public const int MIN_REVISIT_TIME_CLEAR = 3;

	public const int SHORT_TIME = 300;

	public const float COIN_INCREASE_MAX_RATE = 1.74f;

	public const float COIN_INCREASE_MIN_RATE = 1.74f;

	private static FunassyiSettings m_Instance = null;

	private static readonly HashSet<ItemList> PearDecoparts = new HashSet<ItemList>
	{
		ItemList.FUNASSYIHOUSE,
		ItemList.FUNASSYIDOME,
		ItemList.FUNASSYISTAGE,
		ItemList.FUNASSYIBALLOON,
		ItemList.FUNASSYIARCH,
		ItemList.FUNASSYIFOUNTAIN,
		ItemList.FUNASSYITABLE,
		ItemList.FUNASSYICHAIR,
		ItemList.FUNASSYITRAMPOLINE,
		ItemList.FUNASSYITRAMPOLINE2,
		ItemList.FUNASSYICUSHION,
		ItemList.FUNASSYIDOLL,
		ItemList.FUNASSYIPEAR2,
		ItemList.FUNASSYIPARTYTABLE,
		ItemList.FUNASSYICLUSH,
		ItemList.FUNASSYICOOL,
		ItemList.FUNASSYISTAND,
		ItemList.FUNASSYIFACECUSHION,
		ItemList.FUNASSYISHEET,
		ItemList.FUNASSYISWING,
		ItemList.FUNASSYIUMBRELLA
	};

	private Dictionary<int, Pair<ItemList, int>> m_CachePearTreeBearPearFunassyiLot;

	private Dictionary<int, Pair<ItemList, int>> m_CacheFunassyiMoleDropPearFunassyiLot;

	private Dictionary<int, Pair<ItemList, int>> m_CacheFunassyiBigMoleDropPearFunassyiLot;

	private Dictionary<int, Pair<ItemList, int>> m_CacheOrderPearFunassyiLot;

	private Dictionary<int, string> m_CacheTerm;

	public static FunassyiSettings I
	{
		get
		{
			return GetInstance();
		}
	}

	public static float PEARTREE_BEAR_PEARFUNASSYI_RATE
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.PEARTREE_BEAR_PEARFUNASSYI_RATE;
			}
			return 0f;
		}
	}

	public static List<DropPerItem> PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE;
			}
			return FunassyiParameterBase.PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE;
		}
	}

	public static float FUNASSYIMOLE_APPER_RATE
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.FUNASSYIMOLE_APPER_RATE;
			}
			return 0f;
		}
	}

	public static int FUNASSYIMOLE_TERM_OF_MIN
	{
		get
		{
			return 360;
		}
	}

	public static int MAX_FUNASSYIMOLE_COUNT
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.MAX_FUNASSYIMOLE_COUNT;
			}
			return 1;
		}
	}

	public static int MAX_FUNASSYIMOLE_COUNT_IN_TERM
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.MAX_FUNASSYIMOLE_COUNT_IN_TERM;
			}
			return 3;
		}
	}

	public static int FUNASSYIMOLE_REAPPER_TIME
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.FUNASSYIMOLE_REAPPER_TIME;
			}
			return 180;
		}
	}

	public static float FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.FUNASSYIMOLE_DROP_PEARFUNASSYI_RATE;
			}
			return 0.1f;
		}
	}

	public static List<DropPerItem> FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE;
			}
			return FunassyiParameterBase.FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE;
		}
	}

	public static float FUNASSYIBIGMOLE_APPER_RATE
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.FUNASSYIBIGMOLE_APPER_RATE;
			}
			return 0f;
		}
	}

	public static int FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.FUNASSYIBIGMOLE_PEARFUNASSYI_RATIO;
			}
			return 10;
		}
	}

	public static int FUNASSYIBIGMOLE_MAX_COUNT
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.FUNASSYIBIGMOLE_MAX_COUNT;
			}
			return 5;
		}
	}

	public static List<DropPerItem> FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE;
			}
			return FunassyiParameterBase.FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE;
		}
	}

	public static float ORDER_PEARFUNASSYI_RATE
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.ORDER_PEARFUNASSYI_RATE;
			}
			return 1f;
		}
	}

	public static List<DropPerItem> ORDER_PEARFUNASSYI_TYPE_RATE
	{
		get
		{
			if (FunassyiParameterModel.IsEnable)
			{
				return FunassyiParameterModel.ORDER_PEARFUNASSYI_TYPE_RATE;
			}
			return FunassyiParameterBase.ORDER_PEARFUNASSYI_TYPE_RATE;
		}
	}

	private FunassyiSettings()
	{
	}

	private static FunassyiSettings GetInstance()
	{
		if (m_Instance == null)
		{
			m_Instance = new FunassyiSettings();
		}
		return m_Instance;
	}

	public string GetEventName()
	{
		return "Funassy";
	}

	public int GetEventID()
	{
		return 1;
	}

	public SoundManager.SE GetSEOpenOrderDialog()
	{
		float value = UnityEngine.Random.value;
		if (value < 0.25f)
		{
			return SoundManager.SE.Funassyi01;
		}
		if (value < 0.5f)
		{
			return SoundManager.SE.Funassyi07;
		}
		if (value < 0.75f)
		{
			return SoundManager.SE.Funassyi21;
		}
		return SoundManager.SE.Funassyi23;
	}

	public SoundManager.SE GetSEClearOrder()
	{
		return SoundManager.SE.Funassyi16;
	}

	public SoundManager.SE GetSEByeByeOrder()
	{
		float value = UnityEngine.Random.value;
		if (value < 0.5f)
		{
			return SoundManager.SE.Funassyi19;
		}
		return SoundManager.SE.Funassyi26;
	}

	public SoundManager.SE GetSESkipTime()
	{
		return SoundManager.SE.Funassyi18;
	}

	public SoundManager.SE GetTapSEInOrderDialog()
	{
		float value = UnityEngine.Random.value;
		if (value < 0.5f)
		{
			return SoundManager.SE.Funassyi01;
		}
		return SoundManager.SE.Funassyi09;
	}

	public SoundManager.SE GetTapSEOutOrderDialog()
	{
		return SoundManager.SE.Funassyi20;
	}

	public SoundManager.SE GetSEJumping()
	{
		return SoundManager.SE.Funassyi02;
	}

	public SoundManager.SE GetSEHeadBanging1()
	{
		return SoundManager.SE.Funassyi01;
	}

	public SoundManager.SE GetSEHeadBanging2()
	{
		return SoundManager.SE.Funassyi03;
	}

	public int GetByeByeTime()
	{
		return Mathf.Max(3900 - 300 * GetEnableSkipCount(), 300);
	}

	public int GetClearTime()
	{
		return Mathf.Max(3600 - 300 * GetEnableSkipCount(), 3);
	}

	public int GetEnableSkipCount()
	{
		return Mathf.Min(12, GetPearDecoCount());
	}

	private int GetPearDecoCount()
	{
		int num = 0;
		foreach (ItemList pearDecopart in PearDecoparts)
		{
			if (0 < PlayerController.GetItemCount(pearDecopart) || 0 < PlayerController.GetCountInBox(pearDecopart) || MapController.IsSetUp(pearDecopart))
			{
				num++;
			}
		}
		return num;
	}

	public void ClearCache()
	{
		m_CachePearTreeBearPearFunassyiLot = null;
		m_CacheFunassyiMoleDropPearFunassyiLot = null;
		m_CacheFunassyiBigMoleDropPearFunassyiLot = null;
		m_CacheOrderPearFunassyiLot = null;
		m_CacheTerm = null;
	}

	public Pair<ItemList, int> LotPearTreeBearPearFunassyi()
	{
		if (m_CachePearTreeBearPearFunassyiLot == null)
		{
			m_CachePearTreeBearPearFunassyiLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in PEARTREE_BEAR_PEARFUNASSYI_TYPE_RATE)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CachePearTreeBearPearFunassyiLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CachePearTreeBearPearFunassyiLot[UnityEngine.Random.Range(0, m_CachePearTreeBearPearFunassyiLot.Count)];
	}

	public Pair<ItemList, int> LotFunassyiMoleDropPearFunassyi()
	{
		if (m_CacheFunassyiMoleDropPearFunassyiLot == null)
		{
			m_CacheFunassyiMoleDropPearFunassyiLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in FUNASSYIMOLE_DROP_PEARFUNASSYI_TYPE_RATE)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheFunassyiMoleDropPearFunassyiLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheFunassyiMoleDropPearFunassyiLot[UnityEngine.Random.Range(0, m_CacheFunassyiMoleDropPearFunassyiLot.Count)];
	}

	public Pair<ItemList, int> LotFunassyiBigMoleDropPearFunassyi()
	{
		if (m_CacheFunassyiBigMoleDropPearFunassyiLot == null)
		{
			m_CacheFunassyiBigMoleDropPearFunassyiLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in FUNASSYIBIGMOLE_DROP_PEARFUNASSYI_TYPE_RATE)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheFunassyiBigMoleDropPearFunassyiLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheFunassyiBigMoleDropPearFunassyiLot[UnityEngine.Random.Range(0, m_CacheFunassyiBigMoleDropPearFunassyiLot.Count)];
	}

	public Pair<ItemList, int> LotOrderPearFunassyi()
	{
		if (m_CacheOrderPearFunassyiLot == null)
		{
			m_CacheOrderPearFunassyiLot = new Dictionary<int, Pair<ItemList, int>>();
			int num = 0;
			foreach (DropPerItem item in ORDER_PEARFUNASSYI_TYPE_RATE)
			{
				for (int i = 0; i < item.Per; i++)
				{
					m_CacheOrderPearFunassyiLot.Add(num, new Pair<ItemList, int>(item.Item, item.Qua));
					num++;
				}
			}
		}
		return m_CacheOrderPearFunassyiLot[UnityEngine.Random.Range(0, m_CacheOrderPearFunassyiLot.Count)];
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
					m_CacheTerm.Add(num, (num / FUNASSYIMOLE_TERM_OF_MIN).ToString());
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

	public int GetFunassyiMoleDayCount()
	{
		string text = GetDate() + GetTerm();
		if (text != PrefsAccessor.GetFunassyiMoleTerm())
		{
			PrefsAccessor.SetFunassyiMoleTerm(GetDate(), GetTerm());
			PrefsAccessor.SetFunassyiMoleCount(0);
		}
		return PrefsAccessor.GetFunassyiMoleCount();
	}

	public void SetFunassyiMoleTermCount(int count)
	{
		string text = GetDate() + GetTerm();
		if (text != PrefsAccessor.GetFunassyiMoleTerm())
		{
			PrefsAccessor.SetFunassyiMoleTerm(GetDate(), GetTerm());
			PrefsAccessor.SetFunassyiMoleCount(0);
		}
		PrefsAccessor.SetFunassyiMoleCount(count);
	}
}
