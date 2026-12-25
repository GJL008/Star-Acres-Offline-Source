using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ItemListParam : DataClassBase
{
	[Serializable]
	public class InnerClass
	{
		[SerializeField]
		private int m_ObjectId;

		[SerializeField]
		private ItemList m_ObjectName;

		[SerializeField]
		private int m_BuyMoney;

		[SerializeField]
		private int m_SellMoney;

		[SerializeField]
		private int m_Ruby;

		[SerializeField]
		private int m_EventCurrency;

		[SerializeField]
		private int m_EventId;

		[SerializeField]
		private int m_ExperiencePoint;

		[SerializeField]
		private int m_UnLockLevel;

		[SerializeField]
		private ShopType m_ShopType = ShopType.NONE;

		[SerializeField]
		private DecoType m_DecoType = DecoType.NONE;

		[SerializeField]
		private float m_GachaPercent;

		[SerializeField]
		private bool m_IsNetwork;

		[SerializeField]
		private bool m_IsBarnItem;

		[SerializeField]
		private bool m_IsSiloItem;

		[SerializeField]
		private float m_WaitTime;

		[SerializeField]
		private float m_NewWaitTime;

		[SerializeField]
		private int m_FacilityId = -1;

		[SerializeField]
		private int m_NewFacilityId = -1;

		[SerializeField]
		private ShopType m_AnyThingShopType = ShopType.NONE;

		[SerializeField]
		private int m_AnyThingShopTypeCount = -1;

		[SerializeField]
		private ItemList m_Material_0;

		[SerializeField]
		private int m_MaterialCount_0;

		[SerializeField]
		private ItemList m_Material_1;

		[SerializeField]
		private int m_MaterialCount_1;

		[SerializeField]
		private ItemList m_Material_2;

		[SerializeField]
		private int m_MaterialCount_2;

		[SerializeField]
		private ItemList m_Material_3;

		[SerializeField]
		private int m_MaterialCount_3;

		[SerializeField]
		private ItemList m_Material_4;

		[SerializeField]
		private int m_MaterialCount_4;

		[SerializeField]
		private int m_DiamondSide;

		[SerializeField]
		private bool m_InvolvedWithCatFalg;

		[SerializeField]
		private bool m_SoundDecoPartsFalg;

		[SerializeField]
		private bool m_TileDecoPartsFlag;

		[SerializeField]
		private float m_ShopExperiencePoint;

		[SerializeField]
		private float m_AddCoinPoint;

		[SerializeField]
		private float m_AddExpPoint;

		[SerializeField]
		private int m_FacilityItemCount = 1;

		[SerializeField]
		private int m_NewFlag;

		[SerializeField]
		private CopyRightType m_CopyRightType;

		[SerializeField]
		private bool m_IsFloristItem;

		[SerializeField]
		private FunctionType m_FunctionType;

		[SerializeField]
		private int m_UnLockFishingLevel;

		[SerializeField]
		private bool m_PreinstallFlag;

		public int ObjectId
		{
			get
			{
				return m_ObjectId;
			}
			set
			{
				m_ObjectId = value;
			}
		}

		public ItemList ObjectName
		{
			get
			{
				return m_ObjectName;
			}
			set
			{
				m_ObjectName = value;
			}
		}

		public int BuyMoney
		{
			get
			{
				return m_BuyMoney;
			}
			set
			{
				m_BuyMoney = value;
			}
		}

		public int SellMoney
		{
			get
			{
				return m_SellMoney;
			}
			set
			{
				m_SellMoney = value;
			}
		}

		public int Ruby
		{
			get
			{
				return m_Ruby;
			}
			set
			{
				m_Ruby = value;
			}
		}

		public int EventCurrency
		{
			get
			{
				return m_EventCurrency;
			}
			set
			{
				m_EventCurrency = value;
			}
		}

		public int EventId
		{
			get
			{
				return m_EventId;
			}
			set
			{
				m_EventId = value;
			}
		}

		public int ExperiencePoint
		{
			get
			{
				return m_ExperiencePoint;
			}
			set
			{
				m_ExperiencePoint = value;
			}
		}

		public int UnLockLevel
		{
			get
			{
				return m_UnLockLevel;
			}
			set
			{
				m_UnLockLevel = value;
			}
		}

		public ShopType ShopType
		{
			get
			{
				return m_ShopType;
			}
			set
			{
				m_ShopType = value;
			}
		}

		public DecoType DecoType
		{
			get
			{
				return m_DecoType;
			}
			set
			{
				m_DecoType = value;
			}
		}

		public float GachaPercent
		{
			get
			{
				return m_GachaPercent;
			}
			set
			{
				m_GachaPercent = value;
			}
		}

		public bool IsNetwork
		{
			get
			{
				return m_IsNetwork;
			}
			set
			{
				m_IsNetwork = value;
			}
		}

		public bool IsBarnItem
		{
			get
			{
				return m_IsBarnItem;
			}
			set
			{
				m_IsBarnItem = value;
			}
		}

		public bool IsSiloItem
		{
			get
			{
				return m_IsSiloItem;
			}
			set
			{
				m_IsSiloItem = value;
			}
		}

		public float WaitTime
		{
			get
			{
				return m_WaitTime;
			}
			set
			{
				m_WaitTime = value;
			}
		}

		public float NewWaitTime
		{
			get
			{
				return m_NewWaitTime;
			}
			set
			{
				m_NewWaitTime = value;
			}
		}

		public int FacilityId
		{
			get
			{
				return m_FacilityId;
			}
			set
			{
				m_FacilityId = value;
			}
		}

		public int NewFacilityId
		{
			get
			{
				return m_NewFacilityId;
			}
			set
			{
				m_NewFacilityId = value;
			}
		}

		public ShopType AnyThingShopType
		{
			get
			{
				return m_AnyThingShopType;
			}
			set
			{
				m_AnyThingShopType = value;
			}
		}

		public ItemList Material_0
		{
			get
			{
				return m_Material_0;
			}
			set
			{
				m_Material_0 = value;
			}
		}

		public int MaterialCount_0
		{
			get
			{
				return m_MaterialCount_0;
			}
			set
			{
				m_MaterialCount_0 = value;
			}
		}

		public ItemList Material_1
		{
			get
			{
				return m_Material_1;
			}
			set
			{
				m_Material_1 = value;
			}
		}

		public int MaterialCount_1
		{
			get
			{
				return m_MaterialCount_1;
			}
			set
			{
				m_MaterialCount_1 = value;
			}
		}

		public ItemList Material_2
		{
			get
			{
				return m_Material_2;
			}
			set
			{
				m_Material_2 = value;
			}
		}

		public int MaterialCount_2
		{
			get
			{
				return m_MaterialCount_2;
			}
			set
			{
				m_MaterialCount_2 = value;
			}
		}

		public ItemList Material_3
		{
			get
			{
				return m_Material_3;
			}
			set
			{
				m_Material_3 = value;
			}
		}

		public int MaterialCount_3
		{
			get
			{
				return m_MaterialCount_3;
			}
			set
			{
				m_MaterialCount_3 = value;
			}
		}

		public ItemList Material_4
		{
			get
			{
				return m_Material_4;
			}
			set
			{
				m_Material_4 = value;
			}
		}

		public int MaterialCount_4
		{
			get
			{
				return m_MaterialCount_4;
			}
			set
			{
				m_MaterialCount_4 = value;
			}
		}

		public int DiamondSide
		{
			get
			{
				return m_DiamondSide;
			}
			set
			{
				m_DiamondSide = value;
			}
		}

		public bool InvolvedWithCatFalg
		{
			get
			{
				return m_InvolvedWithCatFalg;
			}
			set
			{
				m_InvolvedWithCatFalg = value;
			}
		}

		public bool SoundDecoPartsFalg
		{
			get
			{
				return m_SoundDecoPartsFalg;
			}
			set
			{
				m_SoundDecoPartsFalg = value;
			}
		}

		public bool TileDecoPartsFlag
		{
			get
			{
				return m_TileDecoPartsFlag;
			}
			set
			{
				m_TileDecoPartsFlag = value;
			}
		}

		public float ShopExperiencePoint
		{
			get
			{
				return m_ShopExperiencePoint;
			}
			set
			{
				m_ShopExperiencePoint = value;
			}
		}

		public float AddCoinPoint
		{
			get
			{
				return m_AddCoinPoint;
			}
			set
			{
				m_AddCoinPoint = value;
			}
		}

		public float AddExpPoint
		{
			get
			{
				return m_AddExpPoint;
			}
			set
			{
				m_AddExpPoint = value;
			}
		}

		public int FacilityItemCount
		{
			get
			{
				return m_FacilityItemCount;
			}
			set
			{
				m_FacilityItemCount = value;
			}
		}

		public bool NewFlag
		{
			get
			{
				return m_NewFlag == 1;
			}
			set
			{
				m_NewFlag = (value ? 1 : 0);
			}
		}

		public CopyRightType CopyRightType
		{
			get
			{
				return m_CopyRightType;
			}
			set
			{
				m_CopyRightType = value;
			}
		}

		public bool IsFloristItem
		{
			get
			{
				return m_IsFloristItem;
			}
			set
			{
				m_IsFloristItem = value;
			}
		}

		public FunctionType FunctionType
		{
			get
			{
				return m_FunctionType;
			}
			set
			{
				m_FunctionType = value;
			}
		}

		public int UnLockFishingLevel
		{
			get
			{
				return m_UnLockFishingLevel;
			}
			set
			{
				m_UnLockFishingLevel = value;
			}
		}

		public bool PreinstallFlag
		{
			get
			{
				return m_PreinstallFlag;
			}
			set
			{
				m_PreinstallFlag = value;
			}
		}

		public bool IsUnlockedPlayerLevel
		{
			get
			{
				return UnLockLevel <= PlayerController.GetLevel();
			}
		}

		public bool IsUnlockedFishingLevel
		{
			get
			{
				return UnLockFishingLevel <= FishingController.GetLevel();
			}
		}

		public bool IsUnlockedLevel
		{
			get
			{
				return IsUnlockedPlayerLevel && IsUnlockedFishingLevel;
			}
		}

		public bool IsRequiredFishingLevel
		{
			get
			{
				return UnLockFishingLevel > 0;
			}
		}

		public bool IsUnlocked()
		{
			switch (ShopType)
			{
			case ShopType.FISHINGBAIT:
				return FishingController.IsUnlockBait(ObjectName);
			case ShopType.FISHINGROD:
				return FishingController.IsUnlockRod(ObjectName);
			case ShopType.FISHERYBOAT:
				return FisheryController.sInstance.IsUnlockBoat(ObjectName);
			default:
				return IsUnlockedLevel;
			}
		}
	}

	public class PriceParam
	{
		public bool isRuby;

		public int count;
	}

	public class EventCurrencyPriceParam
	{
		public int eventId;

		public int count;
	}

	public class UnlockLevelInfo
	{
		public int unlockLevel { get; private set; }

		public int unlockFishingLevel { get; private set; }

		public UnlockLevelInfo(int unlockLevel, int unlockFishingLevel)
		{
			this.unlockLevel = unlockLevel;
			this.unlockFishingLevel = unlockFishingLevel;
		}
	}

	[SerializeField]
	private InnerClass[] m_Param;

	public ItemList minItem;

	public ItemList maxItem;

	[SerializeField]
	private bool ReadServerParam;

	private Dictionary<ItemList, InnerClass> paramTable;

	public InnerClass[] Param
	{
		get
		{
			return m_Param;
		}
	}

	private void OnEnable()
	{
		paramTable = new Dictionary<ItemList, InnerClass>();
		if (Param != null)
		{
			InnerClass[] param = Param;
			foreach (InnerClass innerClass in param)
			{
				paramTable.Add(innerClass.ObjectName, innerClass);
			}
		}
	}

	public InnerClass GetParamByName(ItemList name)
	{
		return paramTable[name];
	}

	public PriceParam GetPrice(ItemList name)
	{
		InnerClass item = paramTable[name];
		return _GetPrice(item);
	}

	public PriceParam GetPrice(InnerClass item)
	{
		return _GetPrice(item);
	}

	public PriceParam _GetPrice(InnerClass item)
	{
		PriceParam priceParam = new PriceParam();
		priceParam.isRuby = item.Ruby > 0;
		priceParam.count = ((item.Ruby <= 0) ? item.BuyMoney : item.Ruby);
		return priceParam;
	}

	public EventCurrencyPriceParam GetEventCurrencyPrice(ItemList name)
	{
		InnerClass item = paramTable[name];
		return _GetEventCurrencyPrice(item);
	}

	public EventCurrencyPriceParam GetEventCurrencyPrice(InnerClass item)
	{
		return _GetEventCurrencyPrice(item);
	}

	public EventCurrencyPriceParam _GetEventCurrencyPrice(InnerClass item)
	{
		EventCurrencyPriceParam eventCurrencyPriceParam = new EventCurrencyPriceParam();
		eventCurrencyPriceParam.eventId = item.EventId;
		eventCurrencyPriceParam.count = item.EventCurrency;
		return eventCurrencyPriceParam;
	}

	public UnlockLevelInfo GetUnlockLevelInfo(InnerClass item)
	{
		return new UnlockLevelInfo(item.UnLockLevel, item.UnLockFishingLevel);
	}

	public IEnumerable<InnerClass> GetItemsRequiredFishingLv()
	{
		return Param.Where((InnerClass x) => x.IsRequiredFishingLevel);
	}

	public IEnumerable<InnerClass> GetLockedItemsRequiredFishingLv()
	{
		return Param.Where((InnerClass x) => !x.IsUnlockedLevel && x.IsRequiredFishingLevel);
	}

	public InnerClass GetBeforeUnlockedBuilding(int lv)
	{
		int beforeLv = 0;
		InnerClass _class = null;
		Array.ForEach(Param, (InnerClass x) =>
		{
			if (x.UnLockLevel > beforeLv && x.UnLockLevel < lv && x.ShopType == ShopType.BUILDING)
			{
				beforeLv = x.UnLockLevel;
				_class = x;
			}
		});
		return _class;
	}

	public void OnFunctionInfoLoaded()
	{
		HashSet<FunctionType> itemListFunctionType = RequiredFishingLevelItemInfo.GetItemListFunctionType();
		foreach (FunctionType item in itemListFunctionType)
		{
			if (!FunctionController.I.IsFunctionUnlocked(item) && FunctionController.I.HasPrefsAccessorFunction(item))
			{
				FunctionController.I.AddUnlockedFunction(item);
			}
		}
	}
}
