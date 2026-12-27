using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ShopDialog : DialogBase
{
	public class cItemInfo
	{
		public enum UITYPE
		{
			NONE = 0,
			UI = 1,
			NUM = 2
		}

		public ItemList ItemListNumber = ItemList.NONE;

		public ShopItemManager PrefabItem;

		public Transform ParentBoard;

		public ShopItemManager ItemInstance;

		public string ItemName = string.Empty;

		public Vector3 LocalPos = Vector3.zero;

		public Vector3 LocalScale = Vector3.one;

		public GameObject BtnCallBack;

		public GameObject BtnExtCallBack;

		public int UnlockLevel;

		public int VisibleCount;

		public UITYPE UIType;

		public bool HoldEnable;

		public int HoldCount;

		public bool NextOpenEnable;

		public int NextOpenCount;

		public int NextOpenLevel;

		public bool SoldOutEnable;

		public bool SnoopyEnable;

		public string CallBackChildName = string.Empty;

		public GameObject CallBackChildObj;

		public bool FishingItemEnable;

		public bool FisheryItemEnable;

		public bool FunassyiItemEnable;

		public bool PKidsItemEnable;

		public Transform m_dummyObject;

		public void Release()
		{
			if (ItemInstance != null)
			{
				ItemInstance.OnDisable();
				UnityEngine.Object.Destroy(ItemInstance.gameObject);
				ItemInstance = null;
			}
		}

		public void Clear()
		{
			Release();
			ItemListNumber = ItemList.NONE;
			ParentBoard = null;
			PrefabItem = null;
			ItemName = string.Empty;
			LocalPos = Vector3.zero;
			LocalScale = Vector3.one;
			UIType = UITYPE.NONE;
			BtnCallBack = null;
			BtnExtCallBack = null;
			HoldEnable = false;
			HoldCount = 0;
			NextOpenEnable = false;
			NextOpenCount = 0;
			NextOpenLevel = 0;
			SoldOutEnable = false;
			SnoopyEnable = false;
			CallBackChildName = string.Empty;
			CallBackChildObj = null;
			FishingItemEnable = false;
			FisheryItemEnable = false;
			FunassyiItemEnable = false;
			PKidsItemEnable = false;
			VisibleCount = 0;
		}

		public void Set(string itemName, ShopItemManager prefab, ItemList itemList)
		{
			ItemListNumber = itemList;
			PrefabItem = prefab;
			ItemName = itemName;
		}

		public bool CheckItemList(ItemList item)
		{
			if (item == ItemListNumber)
			{
				return true;
			}
			return false;
		}

		public void SetUIType(UITYPE type)
		{
			UIType = type;
			if (UIType == UITYPE.UI)
			{
				ItemListParam.InnerClass item = null;
				GameController.TryGetItemByName(ItemName, out item);
				if (item != null)
				{
					UnlockLevel = item.UnLockLevel;
				}
			}
		}

		public void SetHold(int count)
		{
			HoldEnable = true;
			HoldCount = count;
		}

		public void ClearHold()
		{
			HoldEnable = false;
			HoldCount = 0;
		}

		public void SetSoldOut()
		{
			SoldOutEnable = true;
		}

		public void ClearSoldOut()
		{
			SoldOutEnable = false;
		}

		public void SetNextOpen(int count = 0, int unlockLevel = 0)
		{
			NextOpenEnable = true;
			NextOpenCount = count;
			NextOpenLevel = unlockLevel;
		}

		public void ClearNextOpen()
		{
			NextOpenEnable = false;
			NextOpenCount = 0;
			NextOpenLevel = 0;
		}

		public void SetSnoopy()
		{
			SnoopyEnable = true;
		}

		public void SetCallBackChild(string childName, GameObject callObj)
		{
			CallBackChildName = childName;
			CallBackChildObj = callObj;
		}

		public void SetFishingItem()
		{
			FishingItemEnable = true;
		}

		public void SetFisheryItem()
		{
			FisheryItemEnable = true;
		}

		public void SetFunassyiItem()
		{
			FunassyiItemEnable = true;
		}

		public void SetPKidsItem()
		{
			PKidsItemEnable = true;
		}

		public bool CheckVisible()
		{
			if (ParentBoard != null)
			{
				if (Mathf.Abs(ParentBoard.transform.position.y - 5000f) > 650f)
				{
					return false;
				}
				return true;
			}
			return false;
		}

		public void Apply()
		{
			if (!CheckVisible())
			{
				Release();
			}
			else
			{
				if (ItemInstance != null)
				{
					return;
				}
				ItemInstance = UnityEngine.Object.Instantiate(PrefabItem);
				if (ItemInstance == null)
				{
					return;
				}
				ItemInstance.gameObject.name = ItemName;
				if (ParentBoard == null)
				{
				}
				if (ParentBoard != null)
				{
					ItemInstance.transform.parent = ParentBoard;
				}
				ItemInstance.transform.localPosition = LocalPos;
				ItemInstance.transform.localScale = LocalScale;
				if (BtnCallBack != null)
				{
					ButtonManager component = ItemInstance.m_ItemIcon.GetComponent<ButtonManager>();
					if (component != null)
					{
						component.CallBackClass = BtnCallBack;
					}
				}
				if (BtnExtCallBack != null)
				{
					ButtonManager component2 = ItemInstance.m_ExtendShop.GetComponent<ButtonManager>();
					if (component2 != null)
					{
						component2.CallBackClass = BtnExtCallBack;
					}
				}
				if (UIType != UITYPE.NONE && UIType == UITYPE.UI)
				{
					ItemInstance.SetUI();
				}
				if (SoldOutEnable)
				{
					ItemInstance.SoldOut();
				}
				if (SnoopyEnable)
				{
					ItemInstance.SetSnoopyItem();
				}
				if (FishingItemEnable)
				{
					ItemInstance.SetFishingItem();
				}
				if (FisheryItemEnable)
				{
					ItemInstance.SetFisheryItem();
				}
				if (FunassyiItemEnable)
				{
					ItemInstance.SetFunassyiItem();
				}
				if (PKidsItemEnable)
				{
					ItemInstance.SetPKidsItem();
				}
				if (HoldEnable)
				{
					ItemInstance.Hold(HoldCount);
				}
				if (NextOpenEnable)
				{
					ItemInstance.NextOpen(NextOpenCount, NextOpenLevel);
				}
				if (CallBackChildObj != null)
				{
					ItemInstance.transform.Find(CallBackChildName).GetComponent<ButtonManager>().CallBackClass = CallBackChildObj;
				}
			}
		}
	}

	private class ShopItemManagerCompare : Comparer<ShopItemManager>
	{
		public override int Compare(ShopItemManager x, ShopItemManager y)
		{
			if (x.m_UnLockLevel != y.m_UnLockLevel)
			{
				return x.m_UnLockLevel - y.m_UnLockLevel;
			}
			return x.m_ItemList - y.m_ItemList;
		}
	}

	private class ItemInfoCompare : Comparer<cItemInfo>
	{
		public override int Compare(cItemInfo x, cItemInfo y)
		{
			if (x.UnlockLevel != y.UnlockLevel)
			{
				return x.UnlockLevel - y.UnlockLevel;
			}
			return x.ItemListNumber - y.ItemListNumber;
		}
	}

	public new static ShopDialog sInstance;

	private Vector3 m_InitMousePos;

	private bool m_isButtonPressed;

	private Vector3[] m_ShelfPosition1 = new Vector3[1]
	{
		new Vector3(0f, 0f, -1f)
	};

	private Vector3[] m_ShelfPosition2 = new Vector3[2]
	{
		new Vector3(-120f, 0f, -1f),
		new Vector3(120f, 0f, -1f)
	};

	private Vector3[] m_ShelfPosition3 = new Vector3[3]
	{
		new Vector3(-300f, 0f, -1f),
		new Vector3(0f, 0f, -1f),
		new Vector3(300f, 0f, -1f)
	};

	private Vector3[] m_ShelfPosition4 = new Vector3[4]
	{
		new Vector3(-360f, 0f, -1f),
		new Vector3(-120f, 0f, -1f),
		new Vector3(120f, 0f, -1f),
		new Vector3(360f, 0f, -1f)
	};

	[SerializeField]
	private UnityEngine.Object m_emptyPrefab;

	public GameObject m_BuildingShelf0;

	public GameObject m_BuildingShelf1;

	public GameObject m_BuildingShelf2;

	public GameObject m_BuildingShelf3;

	public GameObject m_BuildingShelf4;

	public GameObject m_BuildingShelf5;

	public GameObject m_BuildingShelf6;

	public GameObject m_BuildingShelf7;

	public GameObject m_BuildingShelf8;

	public GameObject m_AnimalShelf0;

	public GameObject m_AnimalShelf1;

	public GameObject m_NyankoShelf;

	public GameObject m_TreeShelf;

	public GameObject m_ToolShelf;

	public GameObject m_DecoPartShelf;

	public GameObject m_DecoPartShelfBase;

	public GameObject m_SeasonShelf;

	public GameObject m_SeasonShelfBase;

	public GameObject m_FishingShelf;

	public GameObject m_FishingShelfBase;

	public GameObject m_FisheryShelf;

	public GameObject m_FisheryShelfBase;

	public GameObject m_SnoopyShelf;

	public GameObject m_SnoopyShelfBase;

	public GameObject m_FunassyiShelf;

	public GameObject m_FunassyiShelfBase;

	public GameObject m_PKidsShelf;

	public GameObject m_PKidsShelfBase;

	public GameObject[] m_Shelfs = new GameObject[7];

	public TextMeshHelper m_BuildingLabelText;

	public TextMeshHelper m_AnimalLabelText;

	public TextMeshHelper m_NyankoLabelText;

	public TextMeshHelper m_TreeLabelText;

	public TextMeshHelper m_DecaPartLabelText;

	public TextMeshHelper m_ReccomendLabelText;

	public TextMeshHelper m_FishingRodLabelText;

	private List<cItemInfo> m_BuildingShelf0List = new List<cItemInfo>();

	private List<cItemInfo> m_BuildingShelf1List = new List<cItemInfo>();

	private List<cItemInfo> m_BuildingShelf2List = new List<cItemInfo>();

	private List<cItemInfo> m_BuildingShelf3List = new List<cItemInfo>();

	private List<cItemInfo> m_BuildingShelf4List = new List<cItemInfo>();

	private List<cItemInfo> m_BuildingShelf5List = new List<cItemInfo>();

	private List<cItemInfo> m_BuildingShelf6List = new List<cItemInfo>();

	private List<cItemInfo> m_BuildingShelf7List = new List<cItemInfo>();

	private List<cItemInfo> m_BuildingShelf8List = new List<cItemInfo>();

	private List<cItemInfo> m_AnimalShelf0List = new List<cItemInfo>();

	private List<cItemInfo> m_AnimalShelf1List = new List<cItemInfo>();

	private List<cItemInfo> m_NyankoShelfList = new List<cItemInfo>();

	private List<cItemInfo> m_TreeShelfList = new List<cItemInfo>();

	private List<cItemInfo> m_ToolShelfList = new List<cItemInfo>();

	private List<cItemInfo> m_DecoPartShelfList = new List<cItemInfo>();

	private List<Transform> m_DecoShelfList = new List<Transform>();

	private List<cItemInfo> m_SeasonPartShelfList = new List<cItemInfo>();

	private List<Transform> m_SeasonShelfList = new List<Transform>();

	private List<cItemInfo> m_FishingPartShelfList = new List<cItemInfo>();

	private List<Transform> m_FishingShelfList = new List<Transform>();

	private List<cItemInfo> m_FisheryPartShelfList = new List<cItemInfo>();

	private List<Transform> m_FisheryShelfList = new List<Transform>();

	private List<cItemInfo> m_SnoopyPartShelfList = new List<cItemInfo>();

	private List<Transform> m_SnoopyShelfList = new List<Transform>();

	private List<cItemInfo> m_FunassyiPartShelfList = new List<cItemInfo>();

	private List<Transform> m_FunassyiShelfList = new List<Transform>();

	private List<cItemInfo> m_PKidsPartShelfList = new List<cItemInfo>();

	private List<Transform> m_PKidsShelfList = new List<Transform>();

	private ItemList m_NextUnlockBuilding = ItemList.NONE;

	private ItemList m_NextUnlockAnimal = ItemList.NONE;

	private ItemList m_NextUnlockShack = ItemList.NONE;

	private ItemList m_NextUnlockTree = ItemList.NONE;

	private ItemList m_NextUnlockBuildingRequiredFishingLv = ItemList.NONE;

	private ItemList m_NowDisplayNextBuilding = ItemList.NONE;

	private ItemList m_NowDisplayNextAnimal = ItemList.NONE;

	private ItemList m_NowDisplayNextShack = ItemList.NONE;

	private ItemList m_NowDisplayNextTree = ItemList.NONE;

	private ItemList m_NowDisplayNextLvBuildingRequiredFishingLv = ItemList.NONE;

	private cItemInfo m_NowDisplayNextBuildingShopManager;

	private cItemInfo m_NowDisplayNextAnimalShopManager;

	private cItemInfo m_NowDisplayNextShackShopManager;

	private cItemInfo m_NowDisplayNextTreeShopManager;

	private cItemInfo m_NowDisplayNextBoatShopItemManager;

	private cItemInfo m_NowDisplayNextBuildingShopManagerRequiredFishingLv;

	private List<ItemList> m_LockDecoList = new List<ItemList>();

	private List<ItemList> m_DisplayDecoList = new List<ItemList>();

	private List<cItemInfo> m_LockDecoShopManagerList = new List<cItemInfo>();

	private List<Renderer> m_EnableMeshRender = new List<Renderer>();

	private List<ItemList> m_LockFishingList = new List<ItemList>();

	private List<ItemList> m_DisplayFishingList = new List<ItemList>();

	private List<ItemList> m_LockFisheryList = new List<ItemList>();

	private List<ItemList> m_DisplayFisheryList = new List<ItemList>();

	private List<ItemList> m_RecommendSnoopyList = new List<ItemList>();

	private List<ItemList> m_RecommendFunassyiList = new List<ItemList>();

	private List<ItemList> m_RecommendPKidsList = new List<ItemList>();

	private List<ShopItemManager> m_ShopSpriteList = new List<ShopItemManager>();

	private int m_DecoPartCount;

	private int m_FishingCount;

	private int m_FisheryCount;

	private int m_SeasonCount;

	private int m_ShelfCount;

	private Transform m_TargetDecoShelf;

	private Transform m_TargetSeasonShelf;

	private Transform m_TargetFishingShelf;

	private Transform m_TargetFisheryShelf;

	private Transform m_TargetSnoopyShelf;

	private Transform m_TargetFunassyiShelf;

	private Transform m_TargetPKidsShelf;

	public Transform m_ShopItemList;

	public ShopItemManager m_ShopItemObj;

	public GameObject[] m_ItemLists = new GameObject[25];

	public GameObject m_BoxLists;

	public Dictionary<cItemInfo, bool> m_CurrentShopItems = new Dictionary<cItemInfo, bool>();

	public Dictionary<ItemList, cItemInfo> m_SnoopyShopItems = new Dictionary<ItemList, cItemInfo>();

	public Dictionary<ItemList, cItemInfo> m_FunassyiShopItems = new Dictionary<ItemList, cItemInfo>();

	public Dictionary<ItemList, cItemInfo> m_PKidsShopItems = new Dictionary<ItemList, cItemInfo>();

	public exSpriteBorder[] m_Tabs = new exSpriteBorder[5];

	public TextMeshHelper[] m_TabsCountFont = new TextMeshHelper[5];

	public GameObject[] m_TabsBadge = new GameObject[5];

	public exSpriteBorder m_BoxTab;

	public int m_NyankoPrice;

	public GameObject m_CloseButton;

	public ShopItemManager m_ShopItem;

	public Transform m_ShopItemBox;

	public GameObject m_GetItem;

	private bool m_PurchaseFlag;

	private ItemList m_SelectItem;

	public ShopAkindo m_AkindoSpeech;

	[SerializeField]
	private DialogTabJumper m_SnoopyCampaignTabJumber;

	[SerializeField]
	private TextMeshHelper m_SnoopyCampaignEndDate;

	[SerializeField]
	private DialogTabJumper m_FunassyiCampaignTabJumber;

	[SerializeField]
	private TextMeshHelper m_FunassyiCampaignEndDate;

	[SerializeField]
	private DialogTabJumper m_PKidsCampaignTabJumber;

	[SerializeField]
	public ShopAkindo m_AkindoBoatSpeech;

	private bool m_AkindoSpeechFlag;

	internal const int SeedPackSize = 3;
	private ItemList m_LostItem = ItemList.NONE;

	private HashSet<ItemList> m_soldOutItemList = new HashSet<ItemList>();

	public static bool m_BuyExtendShop;

	private bool m_BuyButtonTouchFlag;

	private Dictionary<int, int> m_SuccessionInfo = new Dictionary<int, int>();

	private bool m_HasSuccessionDialogShown;

	private List<cItemInfo> m_ItemInfo = new List<cItemInfo>();

	private bool ApplyItemComplete;

	private int ApplyItemInfoCount;

	private Vector3 m_TabtopPos;

	private Vector3 m_TabNyankoPos;

	private Vector3 m_TabRecommendPos;

	private Vector3 m_TabDecopartPos;

	private ItemList m_LastBuilding = ItemList.RYOTEI;

	private ItemList m_LastAnimal = ItemList.PIG;

	private ItemList m_LastShack = ItemList.PIGPEN;

	private ItemList m_LastTree = ItemList.COCONUT;

	private ItemList m_LastBuildingRequiredFishingLv = ItemList.RYOTEI;

	private ShopItemManager m_SelectedItemManager;

	private Vector3 scrollPosition = Vector3.zero;

	private Dictionary<string, cItemInfo> m_itemCacheList = new Dictionary<string, cItemInfo>();

	public Dictionary<int, int> SuccessionInfo
	{
		get
		{
			return m_SuccessionInfo;
		}
	}

	public bool HashSuccessionDialogShown
	{
		get
		{
			return m_HasSuccessionDialogShown;
		}
		set
		{
			m_HasSuccessionDialogShown = value;
		}
	}

	public void ReleaseItemInfo()
	{
		foreach (cItemInfo item in m_ItemInfo)
		{
			if (item != null)
			{
				item.Release();
			}
		}
	}

	public void ApplyItemInfo(int max = -1)
	{
		int num = 0;
		cItemInfo cItemInfo2 = null;
		if (max == -1)
		{
			ApplyItemInfoCount = 0;
		}
		for (int i = ApplyItemInfoCount; i < m_ItemInfo.Count; i++)
		{
			cItemInfo2 = m_ItemInfo[i];
			num++;
			ApplyItemInfoCount++;
			if (cItemInfo2 != null)
			{
				cItemInfo2.Apply();
			}
			if (i >= m_ItemInfo.Count - 1)
			{
				ApplyItemInfoCount = 0;
			}
			if (max == num)
			{
				break;
			}
		}
	}

	public new static void ResetStaticValues()
	{
		m_BuyExtendShop = false;
	}

	private new void Awake()
	{
		sInstance = this;
		Transform transform = base.transform.Find("Header/TabTop");
		if (transform != null)
		{
			m_TabtopPos = transform.localPosition;
		}
		transform = base.transform.Find("Header/TabNyanko");
		if (transform != null)
		{
			m_TabNyankoPos = transform.localPosition;
		}
		transform = base.transform.Find("Header/TabRecommend");
		if (transform != null)
		{
			m_TabRecommendPos = transform.localPosition;
		}
		transform = base.transform.Find("Header/TabDecopart");
		if (transform != null)
		{
			m_TabDecopartPos = transform.localPosition;
		}
	}

	public static void SetNextOpenTab(ShopType tab)
	{
		if (!(sInstance == null) && tab == ShopType.BOX)
		{
		}
	}

	protected override void StartOpen()
	{
		Resources.UnloadUnusedAssets();
		GC.Collect();
		int num = 0;
		SpriteLoad(false);
		FishingController.AbortFishing();
		TouchController.SetRubyRubyPurchaseFlag(false);
		CampaignDecoPartsController.CheckSnoopyDecoparts();
		CampaignDecoPartsController.CheckFunassyiDecoparts();
		CampaignDecoPartsController.UpdateShopTypeCampaingDecoparts();
		UISet();
		NextObjectDestroy();
		ShopLineItemCountCheck();
		NonSeasonDecoDestroy();
		SetShopLineItemList(() =>
		{
			NextCheck();
			SetUpSnoopyDecoparts();
			SetUpFunassyiDecoparts();
			SetUpPKidsDecoparts();
			SetNextUnlock();
			SetShelf();
			DecoUISet();
			AkindoSpeechOff();
			TutorialController.OnOpenShopDialog();
			m_BuyExtendShop = false;
			UIController.ShopBadgeOff();
			AkindoBoatSpeechOff();
			m_ScrollObj.transform.localPosition = scrollPosition;
			for (int i = 0; i < m_EnableMeshRender.Count; i++)
			{
				if (m_EnableMeshRender[i] != null)
				{
					m_EnableMeshRender[i].enabled = true;
				}
			}
			Vector2 scale = new Vector3(1.7f, 1.3f);
			Vector3 zero = Vector3.zero;
			float num2 = -40f;
			exSprite exSprite2 = null;
			Transform transform = base.transform.Find("Header/TabTop");
			if (transform != null)
			{
				zero = m_TabtopPos;
				zero.x -= num2 * 1f;
				transform.localPosition = zero;
				exSprite2 = transform.Find("Board").GetComponent<exSprite>();
				exSprite2.scale = scale;
			}
			transform = base.transform.Find("Header/TabNyanko");
			if (transform != null)
			{
				zero = m_TabNyankoPos;
				zero.x -= num2 * 2f;
				transform.localPosition = zero;
				exSprite2 = transform.Find("Board").GetComponent<exSprite>();
				exSprite2.scale = scale;
				if (transform != null)
				{
					TextMesh component = transform.Find("Text").GetComponent<TextMesh>();
					if (component != null)
					{
						component.text = GameString.GetString("SHOP_SHORTCUT_CAT");
					}
				}
			}
			transform = base.transform.Find("Header/TabRecommend");
			if (transform != null)
			{
				zero = m_TabRecommendPos;
				zero.x -= num2 * 3f;
				transform.localPosition = zero;
				exSprite2 = transform.Find("Board").GetComponent<exSprite>();
				exSprite2.scale = scale;
			}
			transform = base.transform.Find("Header/TabDecopart");
			if (transform != null)
			{
				zero = m_TabDecopartPos;
				zero.x -= num2 * 4f;
				transform.localPosition = zero;
				exSprite2 = transform.Find("Board").GetComponent<exSprite>();
				exSprite2.scale = scale;
			}
			if (EventController.IS_ACTIVE_SNOOPY_DECOPARTS && 10 <= PlayerController.GetLevel() && !PrefsAccessor.HasSnoopyDecoPartsRecommended())
			{
				PrefsAccessor.EnableSnoopyDecoPartsRecommended();
				m_SnoopyCampaignTabJumber.RequestAutoScroll();
			}
			if (EventController.IS_ACTIVE_SNOOPY_DECOPARTS && 10 <= PlayerController.GetLevel())
			{
				m_SnoopyCampaignTabJumber.gameObject.SetActive(true);
				m_SnoopyCampaignTabJumber.transform.localPosition = new Vector3(230f, 20f, -0.1f);
			}
			else
			{
				m_SnoopyCampaignTabJumber.gameObject.SetActive(false);
			}
			if (EventController.IS_ACTIVE_FUNASSYI_DECOPARTS && 10 <= PlayerController.GetLevel() && !PrefsAccessor.HasFunassyiDecoPartsRecommended())
			{
				PrefsAccessor.EnableFunassyiDecoPartsRecommended();
				m_FunassyiCampaignTabJumber.RequestAutoScroll();
			}
			if (EventController.IS_ACTIVE_FUNASSYI_DECOPARTS && 10 <= PlayerController.GetLevel())
			{
				m_FunassyiCampaignTabJumber.gameObject.SetActive(true);
				m_FunassyiCampaignTabJumber.transform.localPosition = new Vector3(230f, 20f, -0.1f);
			}
			else
			{
				m_FunassyiCampaignTabJumber.gameObject.SetActive(false);
			}
			if (EventController.IS_ACTIVE_CAMPAIGN_DECOPARTS && 10 <= PlayerController.GetLevel() && !PrefsAccessor.HasCampaignDecoPartsRecommended(EventController.CAMPAIGN_DECOPARTS_NAME) && EventController.CAMPAIGN_DECOPARTS_NAME == PKidsSettings.EVENT_NAME)
			{
				PrefsAccessor.EnableCampaignDecoPartsRecommended(EventController.CAMPAIGN_DECOPARTS_NAME);
				m_PKidsCampaignTabJumber.RequestAutoScroll();
			}
			if (EventController.IS_ACTIVE_CAMPAIGN_DECOPARTS && 10 <= PlayerController.GetLevel())
			{
				m_PKidsCampaignTabJumber.gameObject.SetActive(true);
				m_PKidsCampaignTabJumber.transform.localPosition = new Vector3(230f, 20f, -0.1f);
			}
			else
			{
				m_PKidsCampaignTabJumber.gameObject.SetActive(false);
			}
			ApplyItemInfo();
			ApplyItemComplete = true;
		});
	}

	protected override void Open()
	{
		m_SuccessionInfo.Clear();
		m_HasSuccessionDialogShown = false;
	}

	protected override void FinishOpen()
	{
		GameController.CameraFarOff();
		m_LostItem = ItemList.NONE;
		int num = 10000;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		for (int i = 0; i < itemList.Param.Length; i++)
		{
			var crop = itemList.Param[i];
			if (crop.ShopType == ShopType.CROP && crop.IsSiloItem && crop.UnLockLevel < num
				&& crop.UnLockLevel <= PlayerController.GetDummyLevel()
				&& PlayerController.GetItemCount(crop.ObjectName) == 0 && GameController.GetFieldItemCount(crop.ObjectName) == 0)
			{
				m_LostItem = itemList.Param[i].ObjectName;
				num = itemList.Param[i].UnLockLevel;
			}
		}
		if (m_LostItem != ItemList.NONE)
		{
			m_SelectItem = ItemList.NONE;
			m_AkindoSpeech.gameObject.SetActive(true);
			m_AkindoSpeechFlag = true;
			switch (m_LostItem)
			{
			case ItemList.WHEAT:
			case ItemList.ASTRAGALUS:
				m_AkindoSpeech.SetUI(m_LostItem, AkindoShopType.Present);
				break;
			default:
				m_AkindoSpeech.SetUI(m_LostItem, AkindoShopType.Purchase);
				break;
			}
		}
		m_EnableMeshRender.Clear();
		UpdateMeshRender(base.transform);
	}

	protected override void Opened()
	{
		if (ApplyItemComplete)
		{
			ApplyItemInfo(50);
		}
		CheckTouch();
		if (!m_AkindoSpeechFlag)
		{
			UpdateReverb();
			OverLimitCheck();
		}
	}

	protected override void StartClose()
	{
		ApplyItemComplete = false;
		ReleaseItemInfo();
		GameController.CameraFarOn();
		foreach (ItemList unlockedShopLineItem in PlayerController.GetUnlockedShopLineItemList())
		{
			PlayerController.RemoveNewShopItemList(unlockedShopLineItem);
		}
		Resources.UnloadUnusedAssets();
		GC.Collect();
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		TutorialController.OnCloseShopDialog();
		scrollPosition = m_ScrollObj.transform.localPosition;
		for (int i = 0; i < m_EnableMeshRender.Count; i++)
		{
			if (m_EnableMeshRender[i] != null)
			{
				m_EnableMeshRender[i].enabled = false;
			}
		}
		int num = 0;
		SpriteLoad(true);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		ItemList itemList2 = ItemList.NONE;
		bool flag = false;
		m_PurchaseFlag = false;
		switch (iButton.name)
		{
		case "CatParent":
		{
			Akindo component = iButton.GetComponent<Akindo>();
			if (component != null)
			{
				component.TapAction();
			}
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CatVoice1);
			break;
		}
		case "CloseButton":
			if (m_IsAkindoSpeechOpen())
			{
				AkindoSpeechOff();
			}
			else if (m_IsAkindoBoatSpeechOpen())
			{
				AkindoBoatSpeechOff();
			}
			else
			{
				UIController.CloseDialog(base.name);
			}
			break;
		case "PurchaseButton":
		{
			ItemList itemList3 = m_SelectItem;
			if (m_SelectItem == ItemList.NONE && m_LostItem != ItemList.NONE)
			{
				itemList3 = m_LostItem;
			}
			if (itemList3 == ItemList.NONE || !m_AkindoSpeechFlag || GetState() != PanelState.OPENED) return;
			switch (itemList3.ToString())
			{
			case "NYANKO":
				if (PlayerController.AddMoney(-GameController.GetCoinPrice(ItemList.NYANKO)))
				{
					PlayerController.AddDummyMoney(-GameController.GetCoinPrice(ItemList.NYANKO));
					if (GameController.GetCoinPrice(ItemList.NYANKO) != 0)
					{
						WebRequest.sInstance.sendUseMoneyActionLog(GameController.GetCoinPrice(ItemList.NYANKO), itemList3.ToString());
					}
					GameController.sInstance.NyankoPurchase();
					UIController.CloseDialog(base.name);
					m_PurchaseFlag = true;
				}
				else
				{
					int value9 = PlayerController.GetMoney() - GameController.GetCoinPrice(ItemList.NYANKO);
					Dictionary<string, int> dictionary10 = new Dictionary<string, int>();
					dictionary10.Add("LostMoney", Mathf.Abs(value9));
					UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary10);
				}
				PlayerController.RemoveNewShopItemList(ItemList.NYANKO);
				break;
			case "EXTENDSHOP":
				if (PlayerController.AddMoney(-GameController.GetCoinPrice(ItemList.EXTENDSHOP)))
				{
					PlayerController.AddDummyMoney(-GameController.GetCoinPrice(ItemList.EXTENDSHOP));
					if (GameController.GetCoinPrice(ItemList.EXTENDSHOP) != 0)
					{
						WebRequest.sInstance.sendUseMoneyActionLog(GameController.GetCoinPrice(ItemList.EXTENDSHOP), itemList3.ToString());
					}
					ShopLevelController.AddShopLevel();
					GameController.sInstance.ShopExtendPurchase();
					UIController.CloseDialog(base.name);
					m_BuyExtendShop = true;
					m_PurchaseFlag = true;
				}
				else
				{
					int value8 = PlayerController.GetMoney() - GameController.GetCoinPrice(ItemList.EXTENDSHOP);
					Dictionary<string, int> dictionary9 = new Dictionary<string, int>();
					dictionary9.Add("LostMoney", Mathf.Abs(value8));
					UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary9);
				}
				break;
			case "CHICKEN":
			case "BEE":
			case "COW":
			case "PIG":
				PurchaseAnimal(itemList3.ToString());
				break;
			case "AX":
			case "PICKAX":
			case "AX10":
			case "PICKAX10":
				WebRequest.sInstance.CheckRuby(UseRubyType.shortage_tools.ToString(),
					GameController.GetRubyPrice(itemList3).ToString(), itemList3);
				break;
			default:
			{
				int coinPrice = GameController.GetCoinPrice(itemList3);
				Debug.Log("This Item's ShopType: " + itemList.Param[(int)itemList3].ShopType);
				if (itemList.Param[(int)itemList3].IsSiloItem)
				{
					// The merchant offers a seed pack only after the last seed and crop are gone.
					if (itemList3 != m_LostItem || coinPrice < 0 || PlayerController.GetItemCount(itemList3) != 0
						|| GameController.GetFieldItemCount(itemList3) != 0)
					{
						AkindoSpeechOff();
						return;
					}
					if (coinPrice == 0 || PlayerController.AddMoney(-coinPrice))
					{
						m_LostItem = ItemList.NONE;
						m_PurchaseFlag = true;
						PlayerController.AddItemCount(itemList3, SeedPackSize);
						AutoSave.SaveWhenNextFrame();
						if (coinPrice > 0) PlayerController.AddDummyMoney(-coinPrice);
						for (int i = 0; i < SeedPackSize; i++)
						{
							GameObject gameObject = UnityEngine.Object.Instantiate(m_GetItem);
							gameObject.transform.parent = UIController.sInstance.m_ShutterIcon;
							gameObject.transform.position = TouchController.sInstance.m_UICamera.transform.position;
							float num = UnityEngine.Random.Range(-100f, 100f);
							float num2 = UnityEngine.Random.Range(-100f, 100f);
							gameObject.transform.localPosition = new Vector3(gameObject.transform.localPosition.x + num, gameObject.transform.localPosition.y + num2, 1f * (float)i);
							gameObject.GetComponent<UIGetItemAnimation>().SetItemSprite(itemList3);
						}
						EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Casher);
						UIController.CloseDialog(base.name);
					}
					else
					{
						int value2 = PlayerController.GetMoney() - coinPrice;
						Dictionary<string, int> dictionary3 = new Dictionary<string, int>();
						dictionary3.Add("LostMoney", Mathf.Abs(value2));
						UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary3);
					}
				}
				else if (itemList.Param[(int)itemList3].ShopType == ShopType.BUILDING && itemList3.ToString() != "FIELD")
				{
					if (PlayerController.GetMoney() >= coinPrice && PlayerController.GetFreeCatCount() > 0)
					{
						GameController.sInstance.ItemPurchase(itemList3);
						UIController.CloseDialog(base.name);
						m_PurchaseFlag = true;
					}
					else if (PlayerController.GetMoney() < coinPrice)
					{
						int value3 = PlayerController.GetMoney() - coinPrice;
						Dictionary<string, int> dictionary4 = new Dictionary<string, int>();
						dictionary4.Add("LostMoney", Mathf.Abs(value3));
						UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary4);
					}
					else if (PlayerController.GetFreeCatCount() < 1)
					{
						UIController.OpenCatEmptyDialog();
					}
				}
				else if ((itemList.Param[(int)itemList3].ShopType == ShopType.DECORATION || itemList.Param[(int)itemList3].ShopType == ShopType.SEASON || itemList.Param[(int)itemList3].ShopType == ShopType.NONSEASON || itemList.Param[(int)itemList3].ObjectName == ItemList.FIELD) && PlayerController.InBox(itemList.Param[(int)itemList3].ObjectName))
				{
					GameController.sInstance.ItemReposit(itemList3);
					UIController.CloseDialog(base.name);
					flag = true;
				}
				else if ((itemList.Param[(int)itemList3].ShopType == ShopType.SEASON || itemList.Param[(int)itemList3].ShopType == ShopType.NONSEASON) && itemList.Param[(int)itemList3].EventId > 0)
				{
					int eventId = GameController.GetEventId(itemList3);
					coinPrice = GameController.GetEventCurrencyPrice(itemList3);
					switch (eventId)
					{
					case 1:
					{
						if (EventController.GetEventCurrency(eventId) >= coinPrice)
						{
							GameController.sInstance.ItemPurchase(itemList3);
							UIController.CloseDialog(base.name);
							break;
						}
						int value6 = EventController.GetEventCurrency(eventId) - coinPrice;
						Dictionary<string, int> dictionary7 = new Dictionary<string, int>();
						dictionary7.Add("LostMoney", Mathf.Abs(value6));
						UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_EVENT_CURRENCY, dictionary7);
						break;
					}
					case 2:
					{
						if (PlayerController.GetItemCount(ItemList.PEARFUNASSYI) >= coinPrice)
						{
							GameController.sInstance.ItemPurchase(itemList3);
							UIController.CloseDialog(base.name);
							break;
						}
						int value5 = PlayerController.GetItemCount(ItemList.PEARFUNASSYI) - coinPrice;
						Dictionary<string, int> dictionary6 = new Dictionary<string, int>();
						dictionary6.Add("LostMoney", Mathf.Abs(value5));
						UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_EVENT_CURRENCY, dictionary6);
						break;
					}
					case 3:
					{
						if (PlayerController.GetItemCount(ItemList.PKIDSCOIN) >= coinPrice)
						{
							GameController.sInstance.ItemPurchase(itemList3);
							UIController.CloseDialog(base.name);
							break;
						}
						int value4 = PlayerController.GetItemCount(ItemList.PKIDSCOIN) - coinPrice;
						Dictionary<string, int> dictionary5 = new Dictionary<string, int>();
						dictionary5.Add("LostMoney", Mathf.Abs(value4));
						UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_EVENT_CURRENCY, dictionary5);
						break;
					}
					}
				}
				else if (coinPrice == -1)
				{
					Debug.Log("item:" + itemList3);
					GameController.sInstance.ItemPurchase(itemList3, true);
					m_PurchaseFlag = true;
					UIController.CloseDialog(base.name);
				}
				else if (PlayerController.GetMoney() >= coinPrice)
				{
					GameController.sInstance.ItemPurchase(itemList3);
					m_PurchaseFlag = true;
					UIController.CloseDialog(base.name);
				}
				else
				{
					int value7 = PlayerController.GetMoney() - coinPrice;
					Dictionary<string, int> dictionary8 = new Dictionary<string, int>();
					dictionary8.Add("LostMoney", Mathf.Abs(value7));
					UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary8);
				}
				break;
			}
			}
			PlayerController.RemoveNewShopItemList(itemList3);
			break;
		}
		case "NonPurchaseButton":
			AkindoSpeechOff();
			break;
		case "NonPurchaseBoatButton":
			AkindoBoatSpeechOff();
			break;
		case "FisheryBoatBuyButton":
		{
			if (m_BuyButtonTouchFlag)
			{
				break;
			}
			if (FisheryController.GetBoatBuyStatus(m_SelectItem.ToString()))
			{
				if (m_SelectedItemManager != null)
				{
					m_SelectedItemManager.SoldOut();
					m_SelectedItemManager = null;
				}
				base.transform.Find("FisheryBoatShopSpeech").gameObject.SetActive(false);
				return;
			}
			m_BuyButtonTouchFlag = true;
			if (FisheryManager.sInstance.m_FisheryState != FisheryManager.FisheryState.NONE)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				dictionary.Add("ItemId", (int)FisheryController.sInstance.m_UsingBoat);
				UIController.OpenCautionDialog(CautionDialog.CautionType.BOAT_IS_SAILING, dictionary);
				m_BuyButtonTouchFlag = false;
				return;
			}
			ItemListParam.PriceParam price = GameController.sInstance.m_ItemList.GetPrice(m_SelectItem);
			if (price.isRuby)
			{
				m_BuyButtonTouchFlag = false;
				if (WebRequest.sInstance.CheckRuby(UseRubyType.buy_fishingrod.ToString(), price.count.ToString(), m_SelectItem))
				{
					base.transform.Find("FisheryBoatShopSpeech").gameObject.SetActive(false);
					GameCamera.InstantMove(FisheryController.sInstance.GetUsingBoatObject().transform.position, 10f);
					UIController.CloseDialog(base.name);
					FisheryController.sInstance.ChangeUsingBoat();
				}
				break;
			}
			if (PlayerController.AddMoney(-price.count))
			{
				PlayerController.AddDummyMoney(-price.count);
				FisheryController.BuyBoat(m_SelectItem.ToString());
				if (m_SelectedItemManager != null)
				{
					m_SelectedItemManager.SoldOut();
					m_SelectedItemManager = null;
				}
				WebRequest.sInstance.sendUseMoneyActionLog(price.count, m_SelectItem.ToString());
				Native.TrackPageView("/USECOIN/" + m_SelectItem);
				m_BuyButtonTouchFlag = false;
				base.transform.Find("FisheryBoatShopSpeech").gameObject.SetActive(false);
				GameCamera.InstantMove(FisheryController.sInstance.GetUsingBoatObject().transform.position, 10f);
				UIController.CloseDialog(base.name);
				FisheryController.sInstance.ChangeUsingBoat();
			}
			else
			{
				int value = PlayerController.GetMoney() - price.count;
				Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
				dictionary2.Add("LostMoney", Mathf.Abs(value));
				UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary2);
			}
			m_BuyButtonTouchFlag = false;
			break;
		}
		case "FishingBuyButton":
		{
			if (m_BuyButtonTouchFlag)
			{
				break;
			}
			if (FishingController.GetRodBuyStatus(m_SelectItem.ToString()))
			{
				if (m_SelectedItemManager != null)
				{
					m_SelectedItemManager.SoldOut();
					m_SelectedItemManager = null;
				}
				base.transform.Find("FishingShopSpeech").gameObject.SetActive(false);
				return;
			}
			m_BuyButtonTouchFlag = true;
			ItemListParam.PriceParam price2 = GameController.sInstance.m_ItemList.GetPrice(m_SelectItem);
			if (price2.isRuby)
			{
				WebRequest.sInstance.CheckRuby("buy_fishingrod", price2.count.ToString(), m_SelectItem);
				m_BuyButtonTouchFlag = false;
				base.transform.Find("FishingShopSpeech").gameObject.SetActive(false);
				break;
			}
			if (PlayerController.AddMoney(-price2.count))
			{
				PlayerController.AddDummyMoney(-price2.count);
				FishingController.BuyRod(m_SelectItem.ToString());
				if (m_SelectedItemManager != null)
				{
					m_SelectedItemManager.SoldOut();
					m_SelectedItemManager = null;
				}
				WebRequest.sInstance.sendUseMoneyActionLog(price2.count, m_SelectItem.ToString());
				Native.TrackPageView("/USECOIN/" + m_SelectItem);
				m_BuyButtonTouchFlag = false;
				base.transform.Find("FishingShopSpeech").gameObject.SetActive(false);
				UIController.OpenGetFishingRodDialog(m_SelectItem);
			}
			else
			{
				int value10 = PlayerController.GetMoney() - price2.count;
				Dictionary<string, int> dictionary11 = new Dictionary<string, int>();
				dictionary11.Add("LostMoney", Mathf.Abs(value10));
				UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary11);
			}
			m_BuyButtonTouchFlag = false;
			break;
		}
		case "FishingBackButton":
			base.transform.Find("FishingShopSpeech").gameObject.SetActive(false);
			m_BuyButtonTouchFlag = false;
			break;
		case "FishingEquipButton":
			FishingController.EquipRod(m_SelectItem);
			base.transform.Find("FishingEquipSpeech").gameObject.SetActive(false);
			UIController.CloseDialog(base.name);
			break;
		case "FishingNonEquipButton":
			base.transform.Find("FishingEquipSpeech").gameObject.SetActive(false);
			UIController.CloseDialog(base.name);
			break;
		default:
		{
			m_SelectItem = iButton.transform.parent.GetComponent<ShopItemManager>().m_ItemList;
			ItemListParam.InnerClass item;
			if (!GameController.TryGetItemByName(m_SelectItem.ToString(), out item))
			{
				break;
			}
			if (item.ShopType == ShopType.FISHINGROD)
			{
				SetSpeechDialog(item, iButton.transform.parent.GetComponent<ShopItemManager>());
				base.transform.Find("FishingShopSpeech").gameObject.SetActive(true);
			}
			else if (item.ShopType == ShopType.FISHERYBOAT)
			{
				SetBoatSpeechDialog(item, iButton.transform.parent.GetComponent<ShopItemManager>());
				base.transform.Find("FisheryBoatShopSpeech").gameObject.SetActive(true);
				if (!TutorialController.IsTutorialEnd("LevelUpFishery"))
				{
					Tutorial_LevelUpFishery.OnTapNewBoat();
				}
			}
			else
			{
				m_AkindoSpeech.gameObject.SetActive(true);
				m_AkindoSpeech.SetUI(m_SelectItem, AkindoShopType.Purchase);
				m_AkindoSpeechFlag = true;
			}
			break;
		}
		}
		iButton.transform.localScale = Vector3.one;
		TutorialController.OnShopButtonReleased(iButton.name, m_SelectItem.ToString(), m_PurchaseFlag || flag);
	}

	private void PurchaseAnimal(string itemString)
	{
		ItemList itemList = ItemList.NONE;
		ItemList value = ItemList.NONE;
		Transform transform = null;
		switch (itemString)
		{
		case "CHICKEN":
			itemList = ItemList.CHICKEN;
			value = ItemList.CHICKENCOOP;
			transform = GameController.sInstance.m_ChickenCoopBox.transform;
			break;
		case "BEE":
			itemList = ItemList.BEE;
			value = ItemList.APIARY;
			transform = GameController.sInstance.m_ApiaryBox.transform;
			break;
		case "COW":
			itemList = ItemList.COW;
			value = ItemList.COWPASTURE;
			transform = GameController.sInstance.m_CowPastureBox.transform;
			break;
		case "PIG":
			itemList = ItemList.PIG;
			value = ItemList.PIGPEN;
			transform = GameController.sInstance.m_PigPenBox.transform;
			break;
		}
		bool flag = false;
		if (transform != null && transform.childCount != 0)
		{
			foreach (Transform item in transform)
			{
				DomesticAnimalManager component = item.GetComponent<DomesticAnimalManager>();
				if (component != null && !component.IsActiveAnimalFull())
				{
					flag = true;
					break;
				}
			}
		}
		if (flag)
		{
			int coinPrice = GameController.GetCoinPrice(itemList);
			int rubyPrice = GameController.GetRubyPrice(itemList);
			if (coinPrice == -1)
			{
				WebRequest.sInstance.CheckRuby(UseRubyType.buy_animal.ToString(), rubyPrice.ToString(), itemList);
			}
			else if (PlayerController.AddMoney(-1 * coinPrice))
			{
				PlayerController.AddDummyMoney(-1 * coinPrice);
				if (coinPrice != 0)
				{
					WebRequest.sInstance.sendUseMoneyActionLog(coinPrice, itemList.ToString());
				}
				GameController.sInstance.ActivateAnimal(itemList);
				UIController.CloseDialog(base.name);
				m_PurchaseFlag = true;
			}
			else
			{
				int value2 = PlayerController.GetMoney() - coinPrice;
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				dictionary.Add("LostMoney", Mathf.Abs(value2));
				UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, dictionary);
			}
		}
		else
		{
			Dictionary<string, int> dictionary2 = new Dictionary<string, int>();
			dictionary2.Add("AnimalId", (int)itemList);
			dictionary2.Add("HouseId", (int)value);
			UIController.OpenCautionDialog(CautionDialog.CautionType.EMPTY_ANIMAL_HOUSE, dictionary2);
		}
		PlayerController.RemoveNewShopItemList(itemList);
	}

	internal bool CanBuyWithRubies(UseRubyType kind, ItemList item, int cost)
	{
		if (item == ItemList.NONE || (m_SelectItem != item && !(m_SelectItem == ItemList.NONE && item == m_LostItem)))
			return false;
		if (kind == UseRubyType.buy_animal)
			return (item == ItemList.CHICKEN || item == ItemList.BEE || item == ItemList.COW || item == ItemList.PIG)
				&& GameController.GetRubyPrice(item) == cost;
		if (kind == UseRubyType.shortage_tools)
			return (item == ItemList.AX || item == ItemList.AX10 || item == ItemList.PICKAX || item == ItemList.PICKAX10)
				&& GameController.GetRubyPrice(item) == cost;

		var price = GameController.sInstance.m_ItemList.GetPrice(item);
		if (!price.isRuby || price.count != cost) return false;
		switch (GameController.sInstance.m_ItemList.Param[(int)item].ShopType)
		{
		case ShopType.FISHINGROD:
			return !FishingController.GetRodBuyStatus(item.ToString());
		case ShopType.FISHERYBOAT:
			return !FisheryController.GetBoatBuyStatus(item.ToString())
				&& FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.NONE;
		default:
			return false;
		}
	}

	public void UseRubyResult(ItemList itemList)
	{
		switch (itemList)
		{
		case ItemList.CHICKEN:
		case ItemList.BEE:
		case ItemList.COW:
		case ItemList.PIG:
			GameController.sInstance.ActivateAnimal(itemList);
			break;
		case ItemList.AX:
		case ItemList.AX10:
			PlayerController.AddItemCount(ItemList.AX, itemList == ItemList.AX10 ? 10 : 1);
			break;
		case ItemList.PICKAX:
		case ItemList.PICKAX10:
			PlayerController.AddItemCount(ItemList.PICKAX, itemList == ItemList.PICKAX10 ? 10 : 1);
			break;
		default:
			bool rod = GameController.sInstance.m_ItemList.Param[(int)itemList].ShopType == ShopType.FISHINGROD;
			if (rod) FishingController.BuyRod(itemList.ToString());
			else FisheryController.BuyBoat(itemList.ToString());
			m_BuyButtonTouchFlag = false;
			if (m_SelectedItemManager != null) m_SelectedItemManager.SoldOut();
			m_SelectedItemManager = null;
			if (rod) UIController.OpenGetFishingRodDialog(itemList);
			return;
		}
		m_PurchaseFlag = true;
		UIController.CloseDialog(base.name);
	}

	private void ShopLineItemCountCheck()
	{
		m_soldOutItemList.Clear();
		foreach (ItemList unlockedShopLineItem in PlayerController.GetUnlockedShopLineItemList())
		{
			switch (unlockedShopLineItem)
			{
			case ItemList.FIELD:
				SetField(ItemList.FIELD);
				break;
			case ItemList.FLOWERBED:
				SetFlowerBed();
				break;
			case ItemList.CHICKEN:
			case ItemList.BEE:
			case ItemList.COW:
			case ItemList.PIG:
				SetSoldOutInfoAnimal(unlockedShopLineItem);
				break;
			case ItemList.CHICKENCOOP:
			case ItemList.APIARY:
			case ItemList.COWPASTURE:
			case ItemList.PIGPEN:
				SetSoldOutInfoAnimalSheds();
				break;
			case ItemList.FEEDMILL:
			case ItemList.BAKERY:
			case ItemList.DAIRY:
			case ItemList.FRYER:
			case ItemList.SMOKING:
			case ItemList.GRILL:
			case ItemList.BLENDER:
			case ItemList.POT:
			case ItemList.ICECREAMMAKER:
			case ItemList.KITCHEN:
			case ItemList.CAKEOVEN:
			case ItemList.TOFUFACTORY:
			case ItemList.STEAMER:
			case ItemList.HAMBURGERSHOP:
			case ItemList.PANCAKESHOP:
			case ItemList.SMOOTHIE:
			case ItemList.BREADFACTORY:
			case ItemList.BBQGRILL:
			case ItemList.SUSHISHOP:
			case ItemList.SANDWICHFACTORY:
			case ItemList.ODENSTAND:
			case ItemList.CHOCOLATEFACTORY:
			case ItemList.FLORIST:
			case ItemList.SCOOPFACTORY:
			case ItemList.JEWELRYSTUDIO:
			case ItemList.RYOTEI:
				SetFacility(unlockedShopLineItem);
				break;
			case ItemList.ACCESSORYSHOP:
				SetSoldOutAmuse(unlockedShopLineItem);
				break;
			case ItemList.NYANKO:
				if (GetBuyableNyankoCount() <= PlayerController.GetAllCatCount())
				{
					m_soldOutItemList.Add(unlockedShopLineItem);
				}
				break;
			}
		}
	}

	public void SetShelf()
	{
		int num = 0;
		if (m_BuildingShelf0List.Count > 0)
		{
			m_BuildingShelf0.SetActive(true);
		}
		else
		{
			m_BuildingShelf0.SetActive(false);
		}
		if (m_BuildingShelf1List.Count > 0)
		{
			m_BuildingShelf1.SetActive(true);
		}
		else
		{
			m_BuildingShelf1.SetActive(false);
		}
		if (m_BuildingShelf2List.Count > 0)
		{
			m_BuildingShelf2.SetActive(true);
		}
		else
		{
			m_BuildingShelf2.SetActive(false);
		}
		if (m_BuildingShelf3List.Count > 0)
		{
			m_BuildingShelf3.SetActive(true);
		}
		else
		{
			m_BuildingShelf3.SetActive(false);
		}
		if (m_BuildingShelf4List.Count > 0)
		{
			m_BuildingShelf4.SetActive(true);
		}
		else
		{
			m_BuildingShelf4.SetActive(false);
		}
		if (m_BuildingShelf5List.Count > 0)
		{
			m_BuildingShelf5.SetActive(true);
		}
		else
		{
			m_BuildingShelf5.SetActive(false);
		}
		if (m_BuildingShelf6List.Count > 0)
		{
			m_BuildingShelf6.SetActive(true);
		}
		else
		{
			m_BuildingShelf6.SetActive(false);
		}
		if (m_BuildingShelf7List.Count > 0)
		{
			m_BuildingShelf7.SetActive(true);
		}
		else
		{
			m_BuildingShelf7.SetActive(false);
		}
		if (m_BuildingShelf8List.Count > 0)
		{
			m_BuildingShelf8.SetActive(true);
		}
		else
		{
			m_BuildingShelf8.SetActive(false);
		}
		if (m_AnimalShelf0List.Count > 0)
		{
			m_AnimalShelf0.SetActive(true);
		}
		else
		{
			m_AnimalShelf0.SetActive(false);
		}
		if (m_AnimalShelf1List.Count > 0)
		{
			m_AnimalShelf1.SetActive(true);
		}
		else
		{
			m_AnimalShelf1.SetActive(false);
		}
		if (m_TreeShelfList.Count > 0)
		{
			m_TreeShelf.SetActive(true);
		}
		else
		{
			m_TreeShelf.SetActive(false);
		}
		if (m_ToolShelfList.Count > 0)
		{
			m_ToolShelf.SetActive(true);
		}
		else
		{
			m_ToolShelf.SetActive(false);
		}
		if (m_NyankoShelfList.Count > 0)
		{
			m_NyankoShelf.SetActive(true);
		}
		else
		{
			m_NyankoShelf.SetActive(false);
		}
		if (m_DecoPartShelfList.Count > 0)
		{
			m_DecoPartShelf.SetActive(true);
		}
		else
		{
			m_DecoPartShelf.SetActive(false);
		}
		if (m_SeasonPartShelfList.Count > 0)
		{
			m_SeasonShelf.SetActive(true);
		}
		else
		{
			m_SeasonShelf.SetActive(false);
		}
		for (int i = 0; i < m_Shelfs.Length; i++)
		{
			if (m_Shelfs[i].activeSelf)
			{
				m_Shelfs[i].transform.localPosition = new Vector3(-100f, -350f * (float)num, -1f);
				num++;
			}
		}
		for (int j = 0; j < m_FishingShelfList.Count; j++)
		{
			m_FishingShelfList[j].transform.localPosition = new Vector3(-100f, -350f * (float)num, -1f);
			m_FishingShelfList[j].transform.localScale = Vector3.one;
			num++;
		}
		for (int k = 0; k < m_FisheryShelfList.Count; k++)
		{
			m_FisheryShelfList[k].transform.localPosition = new Vector3(-100f, -350f * (float)num, -1f);
			m_FisheryShelfList[k].transform.localScale = Vector3.one;
			num++;
		}
		for (int l = 0; l < m_SnoopyShelfList.Count; l++)
		{
			m_SnoopyShelfList[l].transform.localPosition = new Vector3(-100f, -350f * (float)num, -1f);
			m_SnoopyShelfList[l].transform.localScale = Vector3.one;
			num++;
		}
		for (int m = 0; m < m_FunassyiShelfList.Count; m++)
		{
			m_FunassyiShelfList[m].transform.localPosition = new Vector3(-100f, -350f * (float)num, -1f);
			m_FunassyiShelfList[m].transform.localScale = Vector3.one;
			num++;
		}
		for (int n = 0; n < m_PKidsShelfList.Count; n++)
		{
			m_PKidsShelfList[n].transform.localPosition = new Vector3(-100f, -350f * (float)num, -1f);
			m_PKidsShelfList[n].transform.localScale = Vector3.one;
			num++;
		}
		for (int num2 = 0; num2 < m_SeasonShelfList.Count; num2++)
		{
			m_SeasonShelfList[num2].transform.localPosition = new Vector3(-100f, -350f * (float)num, -1f);
			m_SeasonShelfList[num2].transform.localScale = Vector3.one;
			num++;
		}
		for (int num3 = 0; num3 < m_DecoShelfList.Count; num3++)
		{
			m_DecoShelfList[num3].transform.localPosition = new Vector3(-100f, -350f * (float)num, -1f);
			m_DecoShelfList[num3].transform.localScale = Vector3.one;
			num++;
		}
		float num4 = 0f;
		num4 = ((num >= 2) ? ((float)((num - 2) * 350 + 50)) : 50f);
		SetLimit(num4);
	}

	private void UISet()
	{
		m_BuildingLabelText.SetTextByKeyString("SHOP_LABEL_BUILDING", true, string.Empty);
		m_AnimalLabelText.SetTextByKeyString("SHOP_LABEL_ANIMAL", true, string.Empty);
		m_NyankoLabelText.SetTextByKeyString("SHOP_LABEL_NYANKO", true, string.Empty);
		m_TreeLabelText.SetTextByKeyString("SHOP_LABEL_TREE", true, string.Empty);
		m_DecaPartLabelText.SetTextByKeyString("SHOP_LABEL_DECOPART", true, string.Empty);
		m_ReccomendLabelText.SetTextByKeyString("SHOP_LABEL_RECOMMEND", true, string.Empty);
		m_FishingRodLabelText.SetTextByKeyString("SHOP_LABEL_FISHINGROD", true, string.Empty);
	}

	private void NonSeasonDecoDestroy()
	{
		bool flag = false;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		Dictionary<cItemInfo, bool> dictionary = new Dictionary<cItemInfo, bool>();
		foreach (cItemInfo key in m_CurrentShopItems.Keys)
		{
			if (key != null && itemList.Param[(int)key.ItemListNumber].ShopType == ShopType.NONSEASON && !PlayerController.InBox(key.ItemListNumber))
			{
				m_LockDecoShopManagerList.Remove(key);
				m_DisplayDecoList.Remove(key.ItemListNumber);
				dictionary.Add(key, false);
				m_SeasonPartShelfList.Remove(key);
				key.Clear();
				m_SeasonCount--;
				if (m_SeasonCount == -1)
				{
					m_SeasonCount = 3;
				}
				flag = true;
			}
		}
		foreach (cItemInfo key2 in dictionary.Keys)
		{
			m_CurrentShopItems.Remove(key2);
		}
		if (flag)
		{
			StartOverSeasonShelfSet();
		}
	}

	private void DecoUISet()
	{
		List<cItemInfo> list = new List<cItemInfo>();
		for (int i = 0; i < m_LockDecoShopManagerList.Count; i++)
		{
			if (PlayerController.GetUnlockedShopLineItemList().Contains(m_LockDecoShopManagerList[i].ItemListNumber))
			{
				if (m_LockDecoShopManagerList[i] == null)
				{
					continue;
				}
				m_LockDecoShopManagerList[i].SetUIType(cItemInfo.UITYPE.UI);
				m_LockDecoShopManagerList[i].LocalScale = Vector3.one;
				m_LockDecoShopManagerList[i].ClearHold();
				m_LockDecoShopManagerList[i].ClearNextOpen();
				m_LockDecoShopManagerList[i].BtnCallBack = base.gameObject;
				if (!m_CurrentShopItems.ContainsKey(m_LockDecoShopManagerList[i]))
				{
					m_CurrentShopItems.Add(m_LockDecoShopManagerList[i], false);
				}
				m_LockDecoShopManagerList[i].LocalPos = new Vector3(m_LockDecoShopManagerList[i].LocalPos.x, 0f, m_LockDecoShopManagerList[i].LocalPos.z);
				list.Add(m_LockDecoShopManagerList[i]);
				m_DisplayDecoList.Remove(m_LockDecoShopManagerList[i].ItemListNumber);
			}
			if (PlayerController.InBox(m_LockDecoShopManagerList[i].ItemListNumber) && PlayerController.GetUnlockedShopLineItemList().Contains(m_LockDecoShopManagerList[i].ItemListNumber))
			{
				int countInBox = PlayerController.GetCountInBox(m_LockDecoShopManagerList[i].ItemListNumber);
				m_LockDecoShopManagerList[i].SetHold(countInBox);
			}
			else if (PlayerController.InBox(m_LockDecoShopManagerList[i].ItemListNumber) && !PlayerController.GetUnlockedShopLineItemList().Contains(m_LockDecoShopManagerList[i].ItemListNumber))
			{
				int countInBox2 = PlayerController.GetCountInBox(m_LockDecoShopManagerList[i].ItemListNumber);
				m_LockDecoShopManagerList[i].SetNextOpen(countInBox2);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			m_LockDecoShopManagerList.Remove(list[j]);
		}
		foreach (cItemInfo key in m_CurrentShopItems.Keys)
		{
			if (key != null)
			{
				key.SetUIType(cItemInfo.UITYPE.UI);
				if (m_soldOutItemList.Contains(key.ItemListNumber))
				{
					key.SetSoldOut();
				}
				else
				{
					key.ClearSoldOut();
				}
				if (PlayerController.InBox(key.ItemListNumber))
				{
					int countInBox3 = PlayerController.GetCountInBox(key.ItemListNumber);
					key.SetHold(countInBox3);
				}
				else
				{
					key.ClearHold();
				}
			}
		}
		StartOverDecoShelfSet();
	}

	private void SetSpeechDialog(ItemListParam.InnerClass param, ShopItemManager mng)
	{
		m_SelectedItemManager = mng;
		m_SelectItem = param.ObjectName;
		FishingRodParam.Param rodParam = FishingController.GetRodParam(param.ObjectName);
		Transform transform = base.transform.Find("FishingShopSpeech/Info");
		transform.Find("TipsText").GetComponent<TextMeshHelper>().SetTextByKeyString(param.ObjectName.ToString() + "_TIPS", true, string.Empty);
		transform.Find("ItemIcon").GetComponent<ItemIconSprite>().SetSprite(param.ObjectName);
		transform.Find("CounterText").GetComponent<TextMeshHelper>().SetText(string.Format(GameString.GetString("FISHINGROD_COUNTER"), "<color='#ff0000'>" + rodParam.MaxCount + "</color>"));
		transform.Find("ItemName").GetComponent<TextMesh>().fontSize = 31;
		transform.Find("ItemName").GetComponent<TextMeshHelper>().SetTextByKeyString(param.ObjectName.ToString(), true, string.Empty);
		ItemListParam.PriceParam price = GameController.sInstance.m_ItemList.GetPrice(param.ObjectName);
		transform.Find("PriceIcon").GetComponent<ItemIconSprite>().SetSprite((!price.isRuby) ? ItemList.COIN : ItemList.RUBY);
		transform.Find("PriceIcon/PriceText").GetComponent<TextMeshHelper>().SetText(price.count.ToString());
		transform.Find("FishingBuyButton/Text").GetComponent<TextMeshHelper>().SetTextByKeyString("SHOP_BUY", true, string.Empty);
		transform.Find("FishingBackButton/Text").GetComponent<TextMeshHelper>().SetTextByKeyString("SHOP_NOTBUY", true, string.Empty);
		transform.Find("Status").GetComponent<RodStatus>().Init(rodParam);
	}

	private void SetBoatSpeechDialog(ItemListParam.InnerClass param, ShopItemManager mng)
	{
		m_SelectedItemManager = mng;
		m_SelectItem = param.ObjectName;
		Transform transform = base.transform.Find("FisheryBoatShopSpeech/Purchase");
		transform.Find("ItemIcon").GetComponent<ItemIconSprite>().SetSprite(param.ObjectName);
		transform.Find("ItemName").GetComponent<TextMeshHelper>().SetTextByKeyString(param.ObjectName.ToString(), true, string.Empty);
		ItemListParam.PriceParam price = GameController.sInstance.m_ItemList.GetPrice(param.ObjectName);
		transform.Find("PriceIcon").GetComponent<ItemIconSprite>().SetSprite((!price.isRuby) ? ItemList.COIN : ItemList.RUBY);
		transform.Find("PriceIcon/PriceText").GetComponent<TextMeshHelper>().SetText(price.count.ToString());
		transform.Find("FisheryBoatBuyButton/PurchaseText").GetComponent<TextMeshHelper>().SetTextByKeyString("SHOP_EXTEND", true, string.Empty);
		transform.Find("NonPurchaseBoatButton/NonPurchaseText").GetComponent<TextMeshHelper>().SetTextByKeyString("SHOP_NOTEXTEND", true, string.Empty);
	}

	public void OpenEquipSpeechDialog()
	{
		Transform transform = base.transform.Find("FishingEquipSpeech");
		if (transform != null)
		{
			TextMeshHelper component = transform.Find("Info/ItemName").GetComponent<TextMeshHelper>();
			if (component != null)
			{
				component.isAutoLineFeed = true;
			}
		}
		StartCoroutine(_OpenEquipSpeechDialog());
	}

	private IEnumerator _OpenEquipSpeechDialog()
	{
		yield return new WaitForSeconds(0.5f);
		SetEquipSpeechDialog();
		base.transform.Find("FishingEquipSpeech").gameObject.SetActive(true);
	}

	private void SetEquipSpeechDialog()
	{
		ItemListParam.InnerClass paramByName = GameController.sInstance.m_ItemList.GetParamByName(m_SelectItem);
		Transform transform = base.transform.Find("FishingEquipSpeech/Info");
		transform.Find("ItemIcon").GetComponent<ItemIconSprite>().SetSprite(paramByName.ObjectName);
		transform.Find("ItemName").GetComponent<TextMeshHelper>().SetTextByKeyString(paramByName.ObjectName.ToString(), true, string.Empty);
	}

	private void StartOverDecoShelfSet()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		List<cItemInfo> list = new List<cItemInfo>();
		List<cItemInfo> list2 = new List<cItemInfo>();
		List<List<cItemInfo>> list3 = new List<List<cItemInfo>>();
		foreach (int value in Enum.GetValues(typeof(DecoType)))
		{
			if (value != -1)
			{
				list3.Add(new List<cItemInfo>());
			}
		}
		List<cItemInfo> list4 = new List<cItemInfo>();
		for (int i = 0; i < m_DecoPartShelfList.Count; i++)
		{
			if (m_CurrentShopItems.ContainsKey(m_DecoPartShelfList[i]))
			{
				list.Add(m_DecoPartShelfList[i]);
				foreach (int value2 in Enum.GetValues(typeof(DecoType)))
				{
					if (itemList.Param[(int)m_DecoPartShelfList[i].ItemListNumber].DecoType == (DecoType)value2 && value2 != -1)
					{
						list3[value2].Add(m_DecoPartShelfList[i]);
						list4.Add(m_DecoPartShelfList[i]);
					}
				}
			}
			else if (m_LockDecoShopManagerList.Contains(m_DecoPartShelfList[i]))
			{
				list2.Add(m_DecoPartShelfList[i]);
			}
		}
		for (int j = 0; j < list4.Count; j++)
		{
			list.Remove(list4[j]);
		}
		list.Sort(new ItemInfoCompare());
		list2.Sort(new ItemInfoCompare());
		for (int k = 0; k < list3.Count; k++)
		{
			list.AddRange(list3[k]);
		}
		list.AddRange(list2);
		int num = 0;
		int num2 = 0;
		for (int l = 0; l < list.Count; l++)
		{
			if (num < 3)
			{
				list[l].ParentBoard = m_DecoShelfList[num2];
				list[l].LocalPos = m_ShelfPosition4[num];
			}
			else if (num == 3)
			{
				list[l].ParentBoard = m_DecoShelfList[num2];
				list[l].LocalPos = m_ShelfPosition4[num];
				num2++;
			}
			num++;
			if (num >= 4)
			{
				num = 0;
			}
			list[l].LocalScale = Vector3.one;
		}
		StartOverSeasonDecoShelfSet();
	}

	private void StartOverSeasonDecoShelfSet()
	{
		List<cItemInfo> shopDeco = new List<cItemInfo>();
		HashSet<DecoType> hashSet = new HashSet<DecoType>();
		foreach (int value in Enum.GetValues(typeof(DecoType)))
		{
			if (value != -1)
			{
				hashSet.Add((DecoType)value);
			}
		}
		List<cItemInfo> list = new List<cItemInfo>();
		List<List<cItemInfo>> list2 = new List<List<cItemInfo>>();
		foreach (int value2 in Enum.GetValues(typeof(DecoType)))
		{
			if (value2 != -1)
			{
				list2.Add(new List<cItemInfo>());
			}
		}
		ItemListParam.InnerClass[] param = GameController.sInstance.m_ItemList.Param;
		for (int i = 0; i < m_SeasonPartShelfList.Count; i++)
		{
			if (m_CurrentShopItems.ContainsKey(m_SeasonPartShelfList[i]))
			{
				DecoType decoType3 = param[(int)m_SeasonPartShelfList[i].ItemListNumber].DecoType;
				if (hashSet.Contains(decoType3))
				{
					list2[(int)decoType3].Add(m_SeasonPartShelfList[i]);
				}
				else
				{
					shopDeco.Add(m_SeasonPartShelfList[i]);
				}
			}
			else if (m_LockDecoShopManagerList.Contains(m_SeasonPartShelfList[i]))
			{
				list.Add(m_SeasonPartShelfList[i]);
			}
		}
		shopDeco.Sort(new ItemInfoCompare());
		list.Sort(new ItemInfoCompare());
		list2.ForEach((List<cItemInfo> obj) =>
		{
			shopDeco.AddRange(obj);
		});
		shopDeco.AddRange(list);
		int num = 0;
		int num2 = 0;
		for (int num3 = 0; num3 < shopDeco.Count; num3++)
		{
			if (num < 3)
			{
				shopDeco[num3].ParentBoard = m_SeasonShelfList[num2];
				shopDeco[num3].LocalPos = m_ShelfPosition4[num];
			}
			else if (num == 3)
			{
				shopDeco[num3].ParentBoard = m_SeasonShelfList[num2];
				shopDeco[num3].LocalPos = m_ShelfPosition4[num];
				num2++;
			}
			num++;
			if (num >= 4)
			{
				num = 0;
			}
			shopDeco[num3].LocalScale = Vector3.one;
		}
	}

	private void SetField(ItemList field)
	{
		if (FieldCount() - GameController.sInstance.m_FieldBox.transform.childCount + PlayerController.GetCountInBox(field) <= 0)
		{
			m_soldOutItemList.Add(field);
		}
		else
		{
			m_soldOutItemList.Remove(field);
		}
	}

	private void SetFlowerBed()
	{
		if (FlowerBedCount() - (GameController.sInstance.m_FlowerBedBox.transform.childCount + PlayerController.GetCountInBox(ItemList.FLOWERBED)) <= 0)
		{
			m_soldOutItemList.Add(ItemList.FLOWERBED);
		}
		else
		{
			m_soldOutItemList.Remove(ItemList.FLOWERBED);
		}
	}

	private void SetSoldOutInfoAnimalSheds()
	{
		int num = 1;
		int num2 = 0;
		int num3 = 0;
		int num4 = 0;
		int level = PlayerController.GetLevel();
		for (int i = 0; i < level + 1; i++)
		{
			Dictionary<ItemList, int> dictionary = GenerateUnlockItem(i);
			if (dictionary.ContainsKey(ItemList.CHICKENCOOP))
			{
				num += dictionary[ItemList.CHICKENCOOP];
			}
			if (dictionary.ContainsKey(ItemList.APIARY))
			{
				num2 += dictionary[ItemList.APIARY];
			}
			if (dictionary.ContainsKey(ItemList.COWPASTURE))
			{
				num3 += dictionary[ItemList.COWPASTURE];
			}
			if (dictionary.ContainsKey(ItemList.PIGPEN))
			{
				num4 += dictionary[ItemList.PIGPEN];
			}
		}
		if (num - GameController.sInstance.m_ChickenCoopBox.transform.childCount <= 0)
		{
			m_soldOutItemList.Add(ItemList.CHICKENCOOP);
		}
		if (num2 - GameController.sInstance.m_ApiaryBox.transform.childCount <= 0)
		{
			m_soldOutItemList.Add(ItemList.APIARY);
		}
		if (num3 - GameController.sInstance.m_CowPastureBox.transform.childCount <= 0)
		{
			m_soldOutItemList.Add(ItemList.COWPASTURE);
		}
		if (num4 - GameController.sInstance.m_PigPenBox.transform.childCount <= 0)
		{
			m_soldOutItemList.Add(ItemList.PIGPEN);
		}
	}

	private Dictionary<ItemList, int> GenerateUnlockItem(int level)
	{
		Dictionary<ItemList, int> dictionary = new Dictionary<ItemList, int>();
		LevelController levelController = GameController.sInstance.m_LevelController;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (levelController.Param[level].LevelUnLockItem_0 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_0].FunctionType))
		{
			dictionary.Add(levelController.Param[level].LevelUnLockItem_0, levelController.Param[level].LevelUnLockItemCount_0);
		}
		if (levelController.Param[level].LevelUnLockItem_1 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_1].FunctionType))
		{
			dictionary.Add(levelController.Param[level].LevelUnLockItem_1, levelController.Param[level].LevelUnLockItemCount_1);
		}
		if (levelController.Param[level].LevelUnLockItem_2 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_2].FunctionType))
		{
			dictionary.Add(levelController.Param[level].LevelUnLockItem_2, levelController.Param[level].LevelUnLockItemCount_2);
		}
		if (levelController.Param[level].LevelUnLockItem_3 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_3].FunctionType))
		{
			dictionary.Add(levelController.Param[level].LevelUnLockItem_3, levelController.Param[level].LevelUnLockItemCount_3);
		}
		if (levelController.Param[level].LevelUnLockItem_4 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_4].FunctionType))
		{
			dictionary.Add(levelController.Param[level].LevelUnLockItem_4, levelController.Param[level].LevelUnLockItemCount_4);
		}
		if (levelController.Param[level].LevelUnLockItem_5 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level].LevelUnLockItem_5].FunctionType))
		{
			dictionary.Add(levelController.Param[level].LevelUnLockItem_5, levelController.Param[level].LevelUnLockItemCount_5);
		}
		return dictionary;
	}

	private void SetFacility(ItemList facility)
	{
		string text = facility.ToString();
		foreach (Transform facilityTransform in GameController.GetFacilityTransforms())
		{
			if (facilityTransform.name == text)
			{
				m_soldOutItemList.Add(facility);
			}
		}
	}

	private void SetSoldOutAmuse(ItemList amuseItemList)
	{
		string text = amuseItemList.ToString();
		foreach (Transform amuseTransform in GameController.GetAmuseTransforms())
		{
			if (amuseTransform.name == text)
			{
				m_soldOutItemList.Add(amuseItemList);
				break;
			}
		}
	}

	private void SetSoldOutInfoAnimal(ItemList animal)
	{
		bool flag = true;
		switch (animal.ToString())
		{
		case "CHICKEN":
			if (GameController.sInstance.m_ChickenCoopBox.transform.childCount == 0)
			{
				flag = false;
				break;
			}
			foreach (Transform item in GameController.sInstance.m_ChickenCoopBox.transform)
			{
				DomesticAnimalManager component3 = item.GetComponent<DomesticAnimalManager>();
				if (component3 != null && component3.m_AnimalMax[(int)component3.m_AnimalType] - component3.GetActiveAnimalCount() > 0)
				{
					flag = false;
				}
			}
			break;
		case "BEE":
			if (GameController.sInstance.m_ApiaryBox.transform.childCount == 0)
			{
				flag = false;
				break;
			}
			foreach (Transform item2 in GameController.sInstance.m_ApiaryBox.transform)
			{
				DomesticAnimalManager component2 = item2.GetComponent<DomesticAnimalManager>();
				if (component2 != null && component2.m_AnimalMax[(int)component2.m_AnimalType] - component2.GetActiveAnimalCount() > 0)
				{
					flag = false;
				}
			}
			break;
		case "COW":
			if (GameController.sInstance.m_CowPastureBox.transform.childCount == 0)
			{
				flag = false;
				break;
			}
			foreach (Transform item3 in GameController.sInstance.m_CowPastureBox.transform)
			{
				DomesticAnimalManager component4 = item3.GetComponent<DomesticAnimalManager>();
				if (component4 != null && !component4.IsActiveAnimalFull())
				{
					flag = false;
					break;
				}
			}
			break;
		case "PIG":
			if (GameController.sInstance.m_PigPenBox.transform.childCount == 0)
			{
				flag = false;
				break;
			}
			foreach (Transform item4 in GameController.sInstance.m_PigPenBox.transform)
			{
				DomesticAnimalManager component = item4.GetComponent<DomesticAnimalManager>();
				if (component != null && component.m_AnimalMax[(int)component.m_AnimalType] - component.GetActiveAnimalCount() > 0)
				{
					flag = false;
				}
			}
			break;
		}
		if (flag)
		{
			m_soldOutItemList.Add(animal);
		}
	}

	private int FieldCount()
	{
		int num = 4;
		int level = PlayerController.GetLevel();
		LevelController levelController = GameController.sInstance.m_LevelController;
		for (int i = 0; i < level + 1; i++)
		{
			if (levelController.Param[i].LevelUnLockItem_0 == ItemList.FIELD)
			{
				num += levelController.Param[i].LevelUnLockItemCount_0;
			}
			if (levelController.Param[i].LevelUnLockItem_1 == ItemList.FIELD)
			{
				num += levelController.Param[i].LevelUnLockItemCount_1;
			}
			if (levelController.Param[i].LevelUnLockItem_2 == ItemList.FIELD)
			{
				num += levelController.Param[i].LevelUnLockItemCount_2;
			}
			if (levelController.Param[i].LevelUnLockItem_3 == ItemList.FIELD)
			{
				num += levelController.Param[i].LevelUnLockItemCount_3;
			}
			if (levelController.Param[i].LevelUnLockItem_4 == ItemList.FIELD)
			{
				num += levelController.Param[i].LevelUnLockItemCount_4;
			}
			if (levelController.Param[i].LevelUnLockItem_5 == ItemList.FIELD)
			{
				num += levelController.Param[i].LevelUnLockItemCount_5;
			}
		}
		return num;
	}

	private int FlowerBedCount()
	{
		int num = 0;
		int level = PlayerController.GetLevel();
		LevelController levelController = GameController.sInstance.m_LevelController;
		for (int i = 0; i < level + 1; i++)
		{
			if (levelController.Param[i].LevelUnLockItem_0 == ItemList.FLOWERBED)
			{
				num += levelController.Param[i].LevelUnLockItemCount_0;
			}
			if (levelController.Param[i].LevelUnLockItem_1 == ItemList.FLOWERBED)
			{
				num += levelController.Param[i].LevelUnLockItemCount_1;
			}
			if (levelController.Param[i].LevelUnLockItem_2 == ItemList.FLOWERBED)
			{
				num += levelController.Param[i].LevelUnLockItemCount_2;
			}
			if (levelController.Param[i].LevelUnLockItem_3 == ItemList.FLOWERBED)
			{
				num += levelController.Param[i].LevelUnLockItemCount_3;
			}
			if (levelController.Param[i].LevelUnLockItem_4 == ItemList.FLOWERBED)
			{
				num += levelController.Param[i].LevelUnLockItemCount_4;
			}
			if (levelController.Param[i].LevelUnLockItem_5 == ItemList.FLOWERBED)
			{
				num += levelController.Param[i].LevelUnLockItemCount_5;
			}
		}
		return num;
	}

	public int GetBuyableNyankoCount()
	{
		int num = 3;
		int level = PlayerController.GetLevel();
		LevelController levelController = GameController.sInstance.m_LevelController;
		for (int i = 0; i < level + 1; i++)
		{
			if (levelController.Param[i].LevelUnLockItem_0 == ItemList.NYANKO)
			{
				num++;
			}
			if (levelController.Param[i].LevelUnLockItem_1 == ItemList.NYANKO)
			{
				num++;
			}
			if (levelController.Param[i].LevelUnLockItem_2 == ItemList.NYANKO)
			{
				num++;
			}
			if (levelController.Param[i].LevelUnLockItem_3 == ItemList.NYANKO)
			{
				num++;
			}
			if (levelController.Param[i].LevelUnLockItem_4 == ItemList.NYANKO)
			{
				num++;
			}
			if (levelController.Param[i].LevelUnLockItem_5 == ItemList.NYANKO)
			{
				num++;
			}
		}
		return num;
	}

	public void SetShopLineItemList(Action _OnFinish)
	{
		StartCoroutine(_SetShopLineItemList(_OnFinish));
	}

	private IEnumerator _SetShopLineItemList(Action _OnFinish)
	{
		ItemListParam itemParam = GameController.sInstance.m_ItemList;
		Dictionary<ItemList, bool> currentShopItemDic = new Dictionary<ItemList, bool>();
		foreach (cItemInfo manager in m_CurrentShopItems.Keys)
		{
			currentShopItemDic.Add(manager.ItemListNumber, false);
		}
		int workCount = 0;
		foreach (ItemList unlockedItem in PlayerController.GetUnlockedShopLineItemList())
		{
			if ((EventController.IS_ACTIVE_SNOOPY_DECOPARTS && CampaignDecoPartsController.SnoopyDecoPartsTable.Contains(unlockedItem)) || (EventController.IS_ACTIVE_FUNASSYI_DECOPARTS && CampaignDecoPartsController.FunassyiDecoPartsTable.Contains(unlockedItem)) || (EventController.IS_ACTIVE_CAMPAIGN_DECOPARTS && CampaignDecoPartsController.CampaingDecoPartsTable.Contains(unlockedItem)) || currentShopItemDic.ContainsKey(unlockedItem))
			{
				continue;
			}
			switch (itemParam.Param[(int)unlockedItem].ShopType)
			{
			case ShopType.NONSEASON:
				if (!PlayerController.InBox(unlockedItem) || m_DisplayDecoList.Contains(unlockedItem))
				{
					continue;
				}
				break;
			case ShopType.DECORATION:
				if (m_DisplayDecoList.Contains(unlockedItem))
				{
					continue;
				}
				break;
			case ShopType.BUILDING:
				if (unlockedItem == ItemList.ACCESSORYSHOP && PlayerController.GetLevel() < itemParam.Param[(int)unlockedItem].UnLockLevel)
				{
					continue;
				}
				break;
			case ShopType.CROP:
			case ShopType.FISHINGBAIT:
			case ShopType.FISHINGROD:
			case ShopType.ACCESSORIESSET:
			case ShopType.ACCESSORIES:
			case ShopType.FISHERYBOAT:
			case ShopType.ACCESSORIES_BUYABLE:
			case ShopType.ACCESSORIES_NONBUYABLE:
				continue;
			}
			cItemInfo itemManager = CreateShopItem(unlockedItem.ToString(), unlockedItem);
			itemManager.SetUIType(cItemInfo.UITYPE.UI);
			ShopType shopType = itemParam.Param[(int)itemManager.ItemListNumber].ShopType;
			switch (shopType)
			{
			case ShopType.BUILDING:
				if (m_BuildingShelf0List.Count < 4)
				{
					itemManager.ParentBoard = m_BuildingShelf0.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf0List.Count];
					m_BuildingShelf0List.Add(itemManager);
				}
				else if (m_BuildingShelf1List.Count < 4)
				{
					itemManager.ParentBoard = m_BuildingShelf1.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf1List.Count];
					m_BuildingShelf1List.Add(itemManager);
				}
				else if (m_BuildingShelf2List.Count < 4)
				{
					itemManager.ParentBoard = m_BuildingShelf2.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf2List.Count];
					m_BuildingShelf2List.Add(itemManager);
				}
				else if (m_BuildingShelf3List.Count < 4)
				{
					itemManager.ParentBoard = m_BuildingShelf3.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf3List.Count];
					m_BuildingShelf3List.Add(itemManager);
				}
				else if (m_BuildingShelf4List.Count < 4)
				{
					itemManager.ParentBoard = m_BuildingShelf4.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf4List.Count];
					m_BuildingShelf4List.Add(itemManager);
				}
				else if (m_BuildingShelf5List.Count < 4)
				{
					itemManager.ParentBoard = m_BuildingShelf5.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf5List.Count];
					m_BuildingShelf5List.Add(itemManager);
				}
				else if (m_BuildingShelf6List.Count < 4)
				{
					itemManager.ParentBoard = m_BuildingShelf6.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf6List.Count];
					m_BuildingShelf6List.Add(itemManager);
				}
				else if (m_BuildingShelf7List.Count < 4)
				{
					itemManager.ParentBoard = m_BuildingShelf7.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf7List.Count];
					m_BuildingShelf7List.Add(itemManager);
				}
				else if (m_BuildingShelf8List.Count < 4)
				{
					itemManager.ParentBoard = m_BuildingShelf8.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf8List.Count];
					m_BuildingShelf8List.Add(itemManager);
				}
				break;
			case ShopType.ANIMAL:
				if (m_AnimalShelf0List.Count < 4)
				{
					itemManager.ParentBoard = m_AnimalShelf0.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_AnimalShelf0List.Count];
					m_AnimalShelf0List.Add(itemManager);
				}
				else if (m_AnimalShelf1List.Count < 4)
				{
					itemManager.ParentBoard = m_AnimalShelf1.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_AnimalShelf1List.Count];
					m_AnimalShelf1List.Add(itemManager);
				}
				break;
			case ShopType.TREE:
				if (m_TreeShelfList.Count < 4)
				{
					itemManager.ParentBoard = m_TreeShelf.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_TreeShelfList.Count];
					m_TreeShelfList.Add(itemManager);
				}
				break;
			case ShopType.TOOL:
				if (m_ToolShelfList.Count < 4)
				{
					itemManager.ParentBoard = m_ToolShelf.transform;
					itemManager.LocalPos = m_ShelfPosition4[m_ToolShelfList.Count];
					m_ToolShelfList.Add(itemManager);
				}
				break;
			case ShopType.NYANKO:
				if (m_NyankoShelfList.Count < 1)
				{
					itemManager.ParentBoard = m_NyankoShelf.transform;
					itemManager.LocalPos = m_ShelfPosition1[m_NyankoShelfList.Count];
					m_NyankoShelfList.Add(itemManager);
				}
				break;
			case ShopType.DECORATION:
				DecoShelfSet(itemManager);
				break;
			case ShopType.SEASON:
				SeasonShelfSet(itemManager);
				break;
			case ShopType.NONSEASON:
				if (PlayerController.InBox(itemParam.Param[(int)itemManager.ItemListNumber].ObjectName))
				{
					SeasonShelfSet(itemManager);
				}
				break;
			}
			if (itemManager != null && shopType != ShopType.CROP)
			{
				itemManager.LocalScale = Vector3.one;
				itemManager.BtnCallBack = base.gameObject;
				itemManager.BtnExtCallBack = base.gameObject;
				if (!m_CurrentShopItems.ContainsKey(itemManager))
				{
					m_CurrentShopItems.Add(itemManager, false);
				}
			}
			workCount++;
			if (workCount == 50)
			{
				workCount = 0;
				yield return null;
			}
		}
		yield return null;
		_OnFinish();
	}

	private void SetNextUnlock()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (m_NextUnlockBuilding != ItemList.NONE && m_NowDisplayNextBuilding != m_NextUnlockBuilding)
		{
			cItemInfo cItemInfo2 = null;
			cItemInfo2 = CreateShopItem(m_NextUnlockBuilding.ToString(), m_NextUnlockBuilding);
			cItemInfo2.SetUIType(cItemInfo.UITYPE.UI);
			cItemInfo2.SetNextOpen();
			SetNextUnlock(cItemInfo2);
			m_NowDisplayNextBuilding = m_NextUnlockBuilding;
			m_NowDisplayNextBuildingShopManager = cItemInfo2;
		}
		if (m_NextUnlockBuildingRequiredFishingLv != ItemList.NONE && m_NowDisplayNextLvBuildingRequiredFishingLv != m_NextUnlockBuildingRequiredFishingLv)
		{
			ItemList beforeUnlockedItem = RequiredFishingLevelItemInfo.GetBeforeUnlockedItem(m_NextUnlockBuildingRequiredFishingLv);
			if ((beforeUnlockedItem != ItemList.NONE && PlayerController.GetLevel() >= itemList.Param[(int)beforeUnlockedItem].UnLockLevel) || m_NextUnlockBuildingRequiredFishingLv == ItemList.SUSHISHOP)
			{
				cItemInfo cItemInfo3 = null;
				cItemInfo3 = CreateShopItem(m_NextUnlockBuildingRequiredFishingLv.ToString(), m_NextUnlockBuildingRequiredFishingLv);
				cItemInfo3.SetUIType(cItemInfo.UITYPE.UI);
				cItemInfo3.SetNextOpen();
				SetNextUnlock(cItemInfo3);
				m_NowDisplayNextLvBuildingRequiredFishingLv = m_NextUnlockBuildingRequiredFishingLv;
				m_NowDisplayNextBuildingShopManagerRequiredFishingLv = cItemInfo3;
			}
		}
		if (m_NextUnlockAnimal != ItemList.NONE && m_NowDisplayNextAnimal != m_NextUnlockAnimal)
		{
			cItemInfo cItemInfo4 = null;
			cItemInfo4 = CreateShopItem(m_NextUnlockAnimal.ToString(), m_NextUnlockAnimal);
			cItemInfo4.SetUIType(cItemInfo.UITYPE.UI);
			cItemInfo4.SetNextOpen();
			m_NowDisplayNextAnimal = m_NextUnlockAnimal;
			m_NowDisplayNextAnimalShopManager = cItemInfo4;
			if (m_AnimalShelf0List.Count < 4)
			{
				cItemInfo4.ParentBoard = m_AnimalShelf0.transform;
				cItemInfo4.LocalPos = m_ShelfPosition4[m_AnimalShelf0List.Count];
				m_AnimalShelf0List.Add(cItemInfo4);
			}
			else if (m_AnimalShelf1List.Count < 4)
			{
				cItemInfo4.ParentBoard = m_AnimalShelf1.transform;
				cItemInfo4.LocalPos = m_ShelfPosition4[m_AnimalShelf1List.Count];
				m_AnimalShelf1List.Add(cItemInfo4);
			}
			cItemInfo4.LocalScale = Vector3.one;
		}
		if (m_NextUnlockShack != ItemList.NONE && m_NowDisplayNextShack != m_NextUnlockShack)
		{
			cItemInfo cItemInfo5 = null;
			cItemInfo5 = CreateShopItem(m_NextUnlockShack.ToString(), m_NextUnlockShack);
			cItemInfo5.SetUIType(cItemInfo.UITYPE.UI);
			cItemInfo5.SetNextOpen();
			m_NowDisplayNextShack = m_NextUnlockShack;
			m_NowDisplayNextShackShopManager = cItemInfo5;
			if (m_AnimalShelf0List.Count < 4)
			{
				cItemInfo5.ParentBoard = m_AnimalShelf0.transform;
				cItemInfo5.LocalPos = m_ShelfPosition4[m_AnimalShelf0List.Count];
				m_AnimalShelf0List.Add(cItemInfo5);
			}
			else if (m_AnimalShelf1List.Count < 4)
			{
				cItemInfo5.ParentBoard = m_AnimalShelf1.transform;
				cItemInfo5.LocalPos = m_ShelfPosition4[m_AnimalShelf1List.Count];
				m_AnimalShelf1List.Add(cItemInfo5);
			}
			cItemInfo5.LocalScale = Vector3.one;
		}
		if (m_NextUnlockTree != ItemList.NONE && m_NowDisplayNextTree != m_NextUnlockTree)
		{
			cItemInfo cItemInfo6 = null;
			cItemInfo6 = CreateShopItem(m_NextUnlockTree.ToString(), m_NextUnlockTree);
			cItemInfo6.SetUIType(cItemInfo.UITYPE.UI);
			cItemInfo6.SetNextOpen();
			m_NowDisplayNextTree = m_NextUnlockTree;
			m_NowDisplayNextTreeShopManager = cItemInfo6;
			if (m_TreeShelfList.Count < 4)
			{
				cItemInfo6.ParentBoard = m_TreeShelf.transform;
				cItemInfo6.LocalPos = m_ShelfPosition3[m_TreeShelfList.Count];
				m_TreeShelfList.Add(cItemInfo6);
			}
			cItemInfo6.LocalScale = Vector3.one;
		}
	}

	private void SetNextUnlock(cItemInfo _shopItemManager)
	{
		if (m_BuildingShelf0List.Count < 4)
		{
			_shopItemManager.ParentBoard = m_BuildingShelf0.transform;
			_shopItemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf0List.Count];
			m_BuildingShelf0List.Add(_shopItemManager);
		}
		else if (m_BuildingShelf1List.Count < 4)
		{
			_shopItemManager.ParentBoard = m_BuildingShelf1.transform;
			_shopItemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf1List.Count];
			m_BuildingShelf1List.Add(_shopItemManager);
		}
		else if (m_BuildingShelf2List.Count < 4)
		{
			_shopItemManager.ParentBoard = m_BuildingShelf2.transform;
			_shopItemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf2List.Count];
			m_BuildingShelf2List.Add(_shopItemManager);
		}
		else if (m_BuildingShelf3List.Count < 4)
		{
			_shopItemManager.ParentBoard = m_BuildingShelf3.transform;
			_shopItemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf3List.Count];
			m_BuildingShelf3List.Add(_shopItemManager);
		}
		else if (m_BuildingShelf4List.Count < 4)
		{
			_shopItemManager.ParentBoard = m_BuildingShelf4.transform;
			_shopItemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf4List.Count];
			m_BuildingShelf4List.Add(_shopItemManager);
		}
		else if (m_BuildingShelf5List.Count < 4)
		{
			_shopItemManager.ParentBoard = m_BuildingShelf5.transform;
			_shopItemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf5List.Count];
			m_BuildingShelf5List.Add(_shopItemManager);
		}
		else if (m_BuildingShelf6List.Count < 4)
		{
			_shopItemManager.ParentBoard = m_BuildingShelf6.transform;
			_shopItemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf6List.Count];
			m_BuildingShelf6List.Add(_shopItemManager);
		}
		else if (m_BuildingShelf7List.Count < 4)
		{
			_shopItemManager.ParentBoard = m_BuildingShelf7.transform;
			_shopItemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf7List.Count];
			m_BuildingShelf7List.Add(_shopItemManager);
		}
		else if (m_BuildingShelf8List.Count < 4)
		{
			_shopItemManager.ParentBoard = m_BuildingShelf8.transform;
			_shopItemManager.LocalPos = m_ShelfPosition4[m_BuildingShelf8List.Count];
			m_BuildingShelf8List.Add(_shopItemManager);
		}
		_shopItemManager.LocalScale = Vector3.one;
	}

	private void DecoShelfSet(cItemInfo item)
	{
		if (m_DecoPartShelfList.Count < 4)
		{
			item.ParentBoard = m_DecoPartShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_DecoPartShelfList.Count];
			if (m_DecoPartShelfList.Count == 0)
			{
				m_DecoShelfList.Add(m_DecoPartShelf.transform);
			}
		}
		else if (m_DecoPartCount == 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_DecoPartShelfBase);
			m_DecoShelfList.Add(gameObject.transform);
			gameObject.transform.parent = m_ScrollObj.transform;
			m_TargetDecoShelf = gameObject.transform;
			item.ParentBoard = m_TargetDecoShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_DecoPartCount];
		}
		else if (m_DecoPartCount < 4)
		{
			item.ParentBoard = m_TargetDecoShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_DecoPartCount];
		}
		m_DecoPartCount++;
		if (m_DecoPartCount >= 4)
		{
			m_DecoPartCount = 0;
		}
		if (!m_DecoPartShelfList.Contains(item))
		{
			m_DecoPartShelfList.Add(item);
		}
		item.LocalScale = Vector3.one;
	}

	private void SeasonShelfSet(cItemInfo item)
	{
		if (m_SeasonPartShelfList.Count < 4)
		{
			item.ParentBoard = m_SeasonShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_SeasonPartShelfList.Count];
			if (m_SeasonPartShelfList.Count == 0)
			{
				m_SeasonShelfList.Add(m_SeasonShelf.transform);
			}
		}
		else if (m_SeasonCount == 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_SeasonShelfBase);
			m_SeasonShelfList.Add(gameObject.transform);
			gameObject.transform.parent = m_ScrollObj.transform;
			m_TargetSeasonShelf = gameObject.transform;
			item.ParentBoard = m_TargetSeasonShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_SeasonCount];
		}
		else if (m_SeasonCount < 4)
		{
			if (m_TargetSeasonShelf == null)
			{
				m_TargetSeasonShelf = m_SeasonShelfList[m_SeasonShelfList.Count - 1];
			}
			item.ParentBoard = m_TargetSeasonShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_SeasonCount];
		}
		m_SeasonCount++;
		if (m_SeasonCount >= 4)
		{
			m_SeasonCount = 0;
		}
		m_SeasonPartShelfList.Add(item);
		item.LocalScale = Vector3.one;
	}

	private void StartOverSeasonShelfSet()
	{
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < m_SeasonPartShelfList.Count; i++)
		{
			if (num < 3)
			{
				m_SeasonPartShelfList[i].ParentBoard = m_SeasonShelfList[num2];
				m_SeasonPartShelfList[i].LocalPos = m_ShelfPosition4[num];
			}
			else if (num == 3)
			{
				m_SeasonPartShelfList[i].ParentBoard = m_SeasonShelfList[num2];
				m_SeasonPartShelfList[i].LocalPos = m_ShelfPosition4[num];
				num2++;
			}
			num++;
			if (num >= 4)
			{
				num = 0;
			}
			m_SeasonPartShelfList[i].LocalScale = Vector3.one;
		}
		Transform transform = null;
		for (int j = 0; j < m_SeasonShelfList.Count; j++)
		{
			if (m_SeasonShelfList[j].childCount == 0)
			{
				transform = m_SeasonShelfList[j];
			}
		}
		if (!(transform != null))
		{
		}
	}

	private void FishingShelfSet(cItemInfo item)
	{
		if (m_FishingPartShelfList.Count < 4)
		{
			item.ParentBoard = m_FishingShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_FishingPartShelfList.Count];
			if (m_FishingPartShelfList.Count == 0)
			{
				m_FishingShelfList.Add(m_FishingShelf.transform);
			}
		}
		else if (m_FishingCount == 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_FishingShelfBase);
			m_FishingShelfList.Add(gameObject.transform);
			gameObject.transform.parent = m_ScrollObj.transform;
			m_TargetFishingShelf = gameObject.transform;
			item.ParentBoard = m_TargetFishingShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_FishingCount];
		}
		else if (m_FishingCount < 4)
		{
			item.ParentBoard = m_TargetFishingShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_FishingCount];
		}
		m_FishingCount++;
		if (m_FishingCount >= 4)
		{
			m_FishingCount = 0;
		}
		if (!m_FishingPartShelfList.Contains(item))
		{
			m_FishingPartShelfList.Add(item);
		}
		item.LocalScale = Vector3.one;
	}

	private void FisheryShelfSet(cItemInfo item)
	{
		if (m_FisheryPartShelfList.Count < 4)
		{
			item.ParentBoard = m_FisheryShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_FisheryPartShelfList.Count];
			if (m_FisheryPartShelfList.Count == 0)
			{
				m_FisheryShelfList.Add(m_FisheryShelf.transform);
			}
		}
		else if (m_FisheryCount == 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_FisheryShelfBase);
			m_FisheryShelfList.Add(gameObject.transform);
			gameObject.transform.parent = m_ScrollObj.transform;
			m_TargetFisheryShelf = gameObject.transform;
			item.ParentBoard = m_TargetFisheryShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_FisheryCount];
		}
		else if (m_FisheryCount < 4)
		{
			item.ParentBoard = m_TargetFisheryShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_FisheryCount];
		}
		m_FisheryCount++;
		if (m_FisheryCount >= 4)
		{
			m_FisheryCount = 0;
		}
		if (!m_FisheryPartShelfList.Contains(item))
		{
			m_FisheryPartShelfList.Add(item);
		}
		item.LocalScale = Vector3.one;
	}

	private void SnoopyShelfSet(cItemInfo item)
	{
		if (m_SnoopyPartShelfList.Count == 0)
		{
			m_SnoopyShelfList.Add(m_SnoopyShelf.transform);
			item.ParentBoard = m_SnoopyShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_SnoopyPartShelfList.Count];
			m_TargetSnoopyShelf = m_SnoopyShelf.transform;
		}
		else if (m_SnoopyPartShelfList.Count % 4 == 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_SnoopyShelfBase);
			m_SnoopyShelfList.Add(gameObject.transform);
			gameObject.transform.parent = m_ScrollObj.transform;
			m_TargetSnoopyShelf = gameObject.transform;
			item.ParentBoard = m_TargetSnoopyShelf.transform;
			item.LocalPos = m_ShelfPosition4[0];
		}
		else
		{
			item.ParentBoard = m_TargetSnoopyShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_SnoopyPartShelfList.Count % 4];
		}
		if (!m_SnoopyPartShelfList.Contains(item))
		{
			m_SnoopyPartShelfList.Add(item);
		}
		item.LocalScale = Vector3.one;
	}

	private void FunassyiShelfSet(cItemInfo item)
	{
		if (m_FunassyiPartShelfList.Count == 0)
		{
			m_FunassyiShelfList.Add(m_FunassyiShelf.transform);
			item.ParentBoard = m_FunassyiShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_FunassyiPartShelfList.Count];
			m_TargetFunassyiShelf = m_FunassyiShelf.transform;
		}
		else if (m_FunassyiPartShelfList.Count % 4 == 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_FunassyiShelfBase);
			m_FunassyiShelfList.Add(gameObject.transform);
			gameObject.transform.parent = m_ScrollObj.transform;
			m_TargetFunassyiShelf = gameObject.transform;
			item.ParentBoard = m_TargetFunassyiShelf.transform;
			item.LocalPos = m_ShelfPosition4[0];
		}
		else
		{
			item.ParentBoard = m_TargetFunassyiShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_FunassyiPartShelfList.Count % 4];
		}
		if (!m_FunassyiPartShelfList.Contains(item))
		{
			m_FunassyiPartShelfList.Add(item);
		}
		item.LocalScale = Vector3.one;
	}

	private void PKidsShelfSet(cItemInfo item)
	{
		if (m_PKidsPartShelfList.Count == 0)
		{
			m_PKidsShelfList.Add(m_PKidsShelf.transform);
			item.ParentBoard = m_PKidsShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_PKidsPartShelfList.Count];
			m_TargetPKidsShelf = m_PKidsShelf.transform;
		}
		else if (m_PKidsPartShelfList.Count % 4 == 0)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_PKidsShelfBase);
			m_PKidsShelfList.Add(gameObject.transform);
			gameObject.transform.parent = m_ScrollObj.transform;
			m_TargetPKidsShelf = gameObject.transform;
			item.ParentBoard = m_TargetPKidsShelf.transform;
			item.LocalPos = m_ShelfPosition4[0];
		}
		else
		{
			item.ParentBoard = m_TargetPKidsShelf.transform;
			item.LocalPos = m_ShelfPosition4[m_PKidsPartShelfList.Count % 4];
		}
		if (!m_PKidsPartShelfList.Contains(item))
		{
			m_PKidsPartShelfList.Add(item);
		}
		item.LocalScale = Vector3.one;
	}

	private void AkindoSpeechOff()
	{
		m_SelectItem = ItemList.NONE;
		m_AkindoSpeech.gameObject.SetActive(false);
		m_AkindoSpeechFlag = false;
	}

	private void AkindoBoatSpeechOff()
	{
		m_SelectItem = ItemList.NONE;
		m_AkindoBoatSpeech.gameObject.SetActive(false);
		m_AkindoSpeechFlag = false;
	}

	public void SetScrollPosition(float yPosition)
	{
		Transform transform = m_ScrollObj.transform;
		float num = float.MaxValue;
		float num2 = float.MinValue;
		foreach (Transform item in transform)
		{
			if (item.gameObject.activeSelf && item.name.IndexOf("Shelf") != -1)
			{
				float y = item.localPosition.y;
				num = Mathf.Min(y, num);
				num2 = Mathf.Max(y, num2);
			}
		}
		num = Mathf.Min(num + 300f, num2);
		Vector3 localPosition = transform.localPosition;
		localPosition.y = 0f - Mathf.Clamp(yPosition, num, num2);
		transform.localPosition = (scrollPosition = localPosition);
	}

	public void NextCheck()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (PlayerController.GetLevel() >= 10)
		{
			if (PlayerController.GetLevel() < itemList.Param[(int)m_LastBuilding].UnLockLevel || FishingController.sInstance.m_FishingLevel < itemList.Param[(int)m_LastBuildingRequiredFishingLv].UnLockFishingLevel)
			{
				NextBuildingCheck();
			}
			if (PlayerController.GetLevel() < itemList.Param[(int)m_LastAnimal].UnLockLevel)
			{
				NextAnimalCheck();
			}
			if (PlayerController.GetLevel() < itemList.Param[(int)m_LastTree].UnLockLevel)
			{
				NextTreeCheck();
			}
		}
		UnlockDecoCreate();
		SetFishingItem();
		SetFisheryItem();
	}

	public void SetUpSnoopyDecoparts()
	{
		if (10 <= PlayerController.GetLevel() && EventController.IS_ACTIVE_SNOOPY_DECOPARTS)
		{
			m_SnoopyShelf.SetActive(true);
			m_SnoopyCampaignEndDate.SetText(string.Format(GameString.GetString("SHOPLIMITEDTIME"), EventController.SNOOPY_DECOPARTS_END_DATE));
			ItemListParam.InnerClass[] param = GameController.sInstance.m_ItemList.Param;
			{
				foreach (ItemList item in CampaignDecoPartsController.SnoopyDecoPartsTable)
				{
					if (m_RecommendSnoopyList.Contains(item) && m_SnoopyShopItems.ContainsKey(item))
					{
						cItemInfo cItemInfo2 = m_SnoopyShopItems[item];
						cItemInfo2.SetSnoopy();
						cItemInfo2.SetUIType(cItemInfo.UITYPE.UI);
						if (PlayerController.InBox(cItemInfo2.ItemListNumber))
						{
							Debug.Log("@@ " + PlayerController.GetCountInBox(cItemInfo2.ItemListNumber));
							cItemInfo2.SetHold(PlayerController.GetCountInBox(cItemInfo2.ItemListNumber));
						}
						else
						{
							cItemInfo2.ClearHold();
						}
						continue;
					}
					cItemInfo cItemInfo3 = CreateShopItem(item.ToString(), item);
					cItemInfo3.SetSnoopy();
					cItemInfo3.SetUIType(cItemInfo.UITYPE.UI);
					if (PlayerController.InBox(cItemInfo3.ItemListNumber))
					{
						Debug.Log("@@ " + PlayerController.GetCountInBox(cItemInfo3.ItemListNumber));
						cItemInfo3.SetHold(PlayerController.GetCountInBox(cItemInfo3.ItemListNumber));
					}
					else
					{
						cItemInfo3.ClearHold();
					}
					SnoopyShelfSet(cItemInfo3);
					if (!m_RecommendSnoopyList.Contains(item))
					{
						m_RecommendSnoopyList.Add(item);
					}
					if (!m_SnoopyShopItems.ContainsKey(item))
					{
						m_SnoopyShopItems.Add(item, cItemInfo3);
					}
					cItemInfo3.SetCallBackChild("ShopItemIcon", base.gameObject);
				}
				return;
			}
		}
		m_SnoopyShelf.SetActive(false);
		foreach (Transform snoopyShelf in m_SnoopyShelfList)
		{
			snoopyShelf.gameObject.SetActive(false);
		}
	}

	public void SetUpFunassyiDecoparts()
	{
		if (10 <= PlayerController.GetLevel() && EventController.IS_ACTIVE_FUNASSYI_DECOPARTS)
		{
			m_FunassyiShelf.SetActive(true);
			m_FunassyiCampaignEndDate.SetText(string.Format(GameString.GetString("SHOPLIMITEDTIME"), EventController.FUNASSYI_DECOPARTS_END_DATE));
			ItemListParam.InnerClass[] param = GameController.sInstance.m_ItemList.Param;
			{
				foreach (ItemList item in CampaignDecoPartsController.FunassyiDecoPartsTable)
				{
					if (m_RecommendFunassyiList.Contains(item) && m_FunassyiShopItems.ContainsKey(item))
					{
						cItemInfo cItemInfo2 = m_FunassyiShopItems[item];
						cItemInfo2.SetFunassyiItem();
						cItemInfo2.SetUIType(cItemInfo.UITYPE.UI);
						if (PlayerController.InBox(cItemInfo2.ItemListNumber))
						{
							cItemInfo2.SetHold(PlayerController.GetCountInBox(cItemInfo2.ItemListNumber));
						}
						else
						{
							cItemInfo2.ClearHold();
						}
						continue;
					}
					cItemInfo cItemInfo3 = CreateShopItem(item.ToString(), item);
					cItemInfo3.SetFunassyiItem();
					cItemInfo3.SetUIType(cItemInfo.UITYPE.UI);
					if (PlayerController.InBox(cItemInfo3.ItemListNumber))
					{
						cItemInfo3.SetHold(PlayerController.GetCountInBox(cItemInfo3.ItemListNumber));
					}
					else
					{
						cItemInfo3.ClearHold();
					}
					FunassyiShelfSet(cItemInfo3);
					if (!m_RecommendFunassyiList.Contains(item))
					{
						m_RecommendFunassyiList.Add(item);
					}
					if (!m_FunassyiShopItems.ContainsKey(item))
					{
						m_FunassyiShopItems.Add(item, cItemInfo3);
					}
					cItemInfo3.SetCallBackChild("ShopItemIcon", base.gameObject);
				}
				return;
			}
		}
		m_FunassyiShelf.SetActive(false);
		foreach (Transform funassyiShelf in m_FunassyiShelfList)
		{
			funassyiShelf.gameObject.SetActive(false);
		}
	}

	public void SetUpPKidsDecoparts()
	{
		if (10 <= PlayerController.GetLevel() && EventController.IS_ACTIVE_CAMPAIGN_DECOPARTS && EventController.CAMPAIGN_DECOPARTS_NAME == PKidsSettings.EVENT_NAME)
		{
			m_PKidsShelf.SetActive(true);
			foreach (Transform pKidsShelf in m_PKidsShelfList)
			{
				pKidsShelf.gameObject.SetActive(true);
			}
			ItemListParam.InnerClass[] param = GameController.sInstance.m_ItemList.Param;
			{
				foreach (ItemList item in CampaignDecoPartsController.CampaingDecoPartsTable)
				{
					if (m_RecommendPKidsList.Contains(item) && m_PKidsShopItems.ContainsKey(item))
					{
						cItemInfo cItemInfo2 = m_PKidsShopItems[item];
						cItemInfo2.SetPKidsItem();
						cItemInfo2.SetUIType(cItemInfo.UITYPE.UI);
						if (PlayerController.InBox(cItemInfo2.ItemListNumber))
						{
							cItemInfo2.SetHold(PlayerController.GetCountInBox(cItemInfo2.ItemListNumber));
						}
						else
						{
							cItemInfo2.ClearHold();
						}
						continue;
					}
					cItemInfo cItemInfo3 = CreateShopItem(item.ToString(), item);
					cItemInfo3.SetPKidsItem();
					cItemInfo3.SetUIType(cItemInfo.UITYPE.UI);
					if (PlayerController.InBox(cItemInfo3.ItemListNumber))
					{
						cItemInfo3.SetHold(PlayerController.GetCountInBox(cItemInfo3.ItemListNumber));
					}
					else
					{
						cItemInfo3.ClearHold();
					}
					PKidsShelfSet(cItemInfo3);
					if (!m_RecommendPKidsList.Contains(item))
					{
						m_RecommendPKidsList.Add(item);
					}
					if (!m_PKidsShopItems.ContainsKey(item))
					{
						m_PKidsShopItems.Add(item, cItemInfo3);
					}
					cItemInfo3.SetCallBackChild("ShopItemIcon", base.gameObject);
				}
				return;
			}
		}
		m_PKidsShelf.SetActive(false);
		foreach (Transform pKidsShelf2 in m_PKidsShelfList)
		{
			pKidsShelf2.gameObject.SetActive(false);
		}
	}

	private void NextBuildingCheck()
	{
		int level = PlayerController.GetLevel();
		int num = 1;
		LevelController levelController = GameController.sInstance.m_LevelController;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		bool flag = true;
		while (flag)
		{
			if (levelController.Param[level + num].LevelUnLockItem_0 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_0].FunctionType) && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_0].ShopType == ShopType.BUILDING && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_0].ObjectName != ItemList.FIELD && !itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_0].IsRequiredFishingLevel && (level < FlowerBedSettings.FLOWERBED_UNLOCK_LV || itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_0].ObjectName != ItemList.FLOWERBED))
			{
				m_NextUnlockBuilding = levelController.Param[level + num].LevelUnLockItem_0;
				flag = false;
			}
			if (levelController.Param[level + num].LevelUnLockItem_1 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_1].FunctionType) && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_1].ShopType == ShopType.BUILDING && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_1].ObjectName != ItemList.FIELD && !itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_1].IsRequiredFishingLevel && (level < FlowerBedSettings.FLOWERBED_UNLOCK_LV || itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_1].ObjectName != ItemList.FLOWERBED))
			{
				m_NextUnlockBuilding = levelController.Param[level + num].LevelUnLockItem_1;
				flag = false;
			}
			if (levelController.Param[level + num].LevelUnLockItem_2 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_2].FunctionType) && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_2].ShopType == ShopType.BUILDING && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_2].ObjectName != ItemList.FIELD && !itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_2].IsRequiredFishingLevel && (level < FlowerBedSettings.FLOWERBED_UNLOCK_LV || itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_2].ObjectName != ItemList.FLOWERBED))
			{
				m_NextUnlockBuilding = levelController.Param[level + num].LevelUnLockItem_2;
				flag = false;
			}
			if (levelController.Param[level + num].LevelUnLockItem_3 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_3].FunctionType) && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_3].ShopType == ShopType.BUILDING && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_3].ObjectName != ItemList.FIELD && !itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_3].IsRequiredFishingLevel && (level < FlowerBedSettings.FLOWERBED_UNLOCK_LV || itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_3].ObjectName != ItemList.FLOWERBED))
			{
				m_NextUnlockBuilding = levelController.Param[level + num].LevelUnLockItem_3;
				flag = false;
			}
			if (levelController.Param[level + num].LevelUnLockItem_4 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_4].FunctionType) && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_4].ShopType == ShopType.BUILDING && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_4].ObjectName != ItemList.FIELD && !itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_4].IsRequiredFishingLevel && (level < FlowerBedSettings.FLOWERBED_UNLOCK_LV || itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_4].ObjectName != ItemList.FLOWERBED))
			{
				m_NextUnlockBuilding = levelController.Param[level + num].LevelUnLockItem_4;
				flag = false;
			}
			if (levelController.Param[level + num].LevelUnLockItem_5 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_5].FunctionType) && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_5].ShopType == ShopType.BUILDING && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_5].ObjectName != ItemList.FIELD && !itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_5].IsRequiredFishingLevel && (level < FlowerBedSettings.FLOWERBED_UNLOCK_LV || itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_5].ObjectName != ItemList.FLOWERBED))
			{
				m_NextUnlockBuilding = levelController.Param[level + num].LevelUnLockItem_5;
				flag = false;
			}
			num++;
			if (100 < num)
			{
				flag = false;
			}
		}
		NextBuildingRequiredFishingLvCheck(itemList);
	}

	private void NextBuildingRequiredFishingLvCheck(ItemListParam itemParam)
	{
		if (FishingController.sInstance.HasExtended())
		{
			List<ItemList> nextUnlockRequiredFishingLvBuildingList = GetNextUnlockRequiredFishingLvBuildingList(itemParam);
			if (nextUnlockRequiredFishingLvBuildingList != null)
			{
				m_NextUnlockBuildingRequiredFishingLv = GetNextUnlockBuildingRequiredFishingLv(nextUnlockRequiredFishingLvBuildingList);
			}
		}
	}

	private ItemList GetNextUnlockBuildingRequiredFishingLv(List<ItemList> _itemList)
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		ItemList itemList2 = ItemList.NONE;
		foreach (ItemList _item in _itemList)
		{
			if (_item == ItemList.NONE || itemList2 == _item)
			{
				continue;
			}
			if (itemList2 != ItemList.NONE)
			{
				int unLockFishingLevel = itemList.Param[(int)itemList2].UnLockFishingLevel;
				int unLockFishingLevel2 = itemList.Param[(int)_item].UnLockFishingLevel;
				if (unLockFishingLevel > unLockFishingLevel2)
				{
					itemList2 = _item;
				}
			}
			else
			{
				itemList2 = _item;
			}
		}
		return itemList2;
	}

	private List<ItemList> GetNextUnlockRequiredFishingLvBuildingList(ItemListParam itemParam)
	{
		List<ItemList> list = new List<ItemList>();
		if (!PlayerController.CheckShopLineItem(ItemList.SUSHISHOP) && !list.Contains(ItemList.SUSHISHOP))
		{
			list.Add(ItemList.SUSHISHOP);
		}
		foreach (ItemListParam.InnerClass item in itemParam.GetLockedItemsRequiredFishingLv())
		{
			ItemList objectName = item.ObjectName;
			if (!list.Contains(objectName) && item.ShopType == ShopType.BUILDING && !PlayerController.CheckShopLineItem(objectName) && FunctionController.I.IsFunctionUnlocked(item.FunctionType))
			{
				list.Add(objectName);
			}
		}
		return list;
	}

	public void NextAnimalCheck()
	{
		int level = PlayerController.GetLevel();
		bool flag = true;
		int num = 1;
		ItemList itemList = ItemList.NONE;
		LevelController levelController = GameController.sInstance.m_LevelController;
		ItemListParam itemList2 = GameController.sInstance.m_ItemList;
		while (flag)
		{
			if (levelController.Param[level + num].LevelUnLockItem_0 != ItemList.NONE)
			{
				if (itemList2.Param[(int)levelController.Param[level + num].LevelUnLockItem_0].ShopType == ShopType.ANIMAL)
				{
					itemList = levelController.Param[level + num].LevelUnLockItem_0;
					flag = false;
				}
			}
			else if (levelController.Param[level + num].LevelUnLockItem_1 != ItemList.NONE)
			{
				if (itemList2.Param[(int)levelController.Param[level + num].LevelUnLockItem_1].ShopType == ShopType.ANIMAL)
				{
					itemList = levelController.Param[level + num].LevelUnLockItem_1;
					flag = false;
				}
			}
			else if (levelController.Param[level + num].LevelUnLockItem_2 != ItemList.NONE)
			{
				if (itemList2.Param[(int)levelController.Param[level + num].LevelUnLockItem_2].ShopType == ShopType.ANIMAL)
				{
					itemList = levelController.Param[level + num].LevelUnLockItem_2;
					flag = false;
				}
			}
			else if (levelController.Param[level + num].LevelUnLockItem_3 != ItemList.NONE)
			{
				if (itemList2.Param[(int)levelController.Param[level + num].LevelUnLockItem_3].ShopType == ShopType.ANIMAL)
				{
					itemList = levelController.Param[level + num].LevelUnLockItem_3;
					flag = false;
				}
			}
			else if (levelController.Param[level + num].LevelUnLockItem_4 != ItemList.NONE)
			{
				if (itemList2.Param[(int)levelController.Param[level + num].LevelUnLockItem_4].ShopType == ShopType.ANIMAL)
				{
					itemList = levelController.Param[level + num].LevelUnLockItem_4;
					flag = false;
				}
			}
			else if (levelController.Param[level + num].LevelUnLockItem_5 != ItemList.NONE && itemList2.Param[(int)levelController.Param[level + num].LevelUnLockItem_5].ShopType == ShopType.ANIMAL)
			{
				itemList = levelController.Param[level + num].LevelUnLockItem_5;
				flag = false;
			}
			num++;
			if (num > 100)
			{
				flag = false;
			}
		}
		if (itemList != ItemList.NONE)
		{
			switch (itemList)
			{
			case ItemList.CHICKENCOOP:
			case ItemList.CHICKEN:
				m_NextUnlockAnimal = ItemList.CHICKEN;
				m_NextUnlockShack = ItemList.CHICKENCOOP;
				break;
			case ItemList.APIARY:
			case ItemList.BEE:
				m_NextUnlockAnimal = ItemList.BEE;
				m_NextUnlockShack = ItemList.APIARY;
				break;
			case ItemList.COWPASTURE:
			case ItemList.COW:
				m_NextUnlockAnimal = ItemList.COW;
				m_NextUnlockShack = ItemList.COWPASTURE;
				break;
			case ItemList.PIGPEN:
			case ItemList.PIG:
				m_NextUnlockAnimal = ItemList.PIG;
				m_NextUnlockShack = ItemList.PIGPEN;
				break;
			}
		}
	}

	public void NextTreeCheck()
	{
		int level = PlayerController.GetLevel();
		bool flag = true;
		int num = 1;
		LevelController levelController = GameController.sInstance.m_LevelController;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		while (flag)
		{
			if (levelController.Param[level + num].LevelUnLockItem_0 != ItemList.NONE && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_0].ShopType == ShopType.TREE)
			{
				m_NextUnlockTree = levelController.Param[level + num].LevelUnLockItem_0;
				break;
			}
			if (levelController.Param[level + num].LevelUnLockItem_1 != ItemList.NONE && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_1].ShopType == ShopType.TREE)
			{
				m_NextUnlockTree = levelController.Param[level + num].LevelUnLockItem_1;
				break;
			}
			if (levelController.Param[level + num].LevelUnLockItem_2 != ItemList.NONE && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_2].ShopType == ShopType.TREE)
			{
				m_NextUnlockTree = levelController.Param[level + num].LevelUnLockItem_2;
				break;
			}
			if (levelController.Param[level + num].LevelUnLockItem_3 != ItemList.NONE && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_3].ShopType == ShopType.TREE)
			{
				m_NextUnlockTree = levelController.Param[level + num].LevelUnLockItem_3;
				break;
			}
			if (levelController.Param[level + num].LevelUnLockItem_4 != ItemList.NONE && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_4].ShopType == ShopType.TREE)
			{
				m_NextUnlockTree = levelController.Param[level + num].LevelUnLockItem_4;
				break;
			}
			if (levelController.Param[level + num].LevelUnLockItem_5 != ItemList.NONE && itemList.Param[(int)levelController.Param[level + num].LevelUnLockItem_5].ShopType == ShopType.TREE)
			{
				m_NextUnlockTree = levelController.Param[level + num].LevelUnLockItem_5;
				break;
			}
			num++;
			if (num > 100)
			{
				flag = false;
			}
		}
	}

	public void NextObjectDestroy()
	{
		if (PlayerController.GetUnlockedShopLineItemList().Contains(m_NowDisplayNextBuilding))
		{
			NextObjectRemove(m_NowDisplayNextBuildingShopManager);
		}
		if (PlayerController.GetUnlockedShopLineItemList().Contains(m_NowDisplayNextLvBuildingRequiredFishingLv))
		{
			NextObjectRemove(m_NowDisplayNextBuildingShopManagerRequiredFishingLv);
		}
		if (PlayerController.GetUnlockedShopLineItemList().Contains(m_NowDisplayNextAnimal) && m_NowDisplayNextAnimalShopManager != null)
		{
			if (m_AnimalShelf0List.Contains(m_NowDisplayNextAnimalShopManager))
			{
				m_AnimalShelf0List.Remove(m_NowDisplayNextAnimalShopManager);
			}
			else if (m_AnimalShelf1List.Contains(m_NowDisplayNextAnimalShopManager))
			{
				m_AnimalShelf1List.Remove(m_NowDisplayNextAnimalShopManager);
			}
			m_NowDisplayNextAnimalShopManager.Clear();
			m_NowDisplayNextAnimalShopManager = null;
		}
		if (PlayerController.GetUnlockedShopLineItemList().Contains(m_NowDisplayNextShack) && m_NowDisplayNextShackShopManager != null)
		{
			if (m_AnimalShelf0List.Contains(m_NowDisplayNextShackShopManager))
			{
				m_AnimalShelf0List.Remove(m_NowDisplayNextShackShopManager);
			}
			else if (m_AnimalShelf1List.Contains(m_NowDisplayNextShackShopManager))
			{
				m_AnimalShelf1List.Remove(m_NowDisplayNextShackShopManager);
			}
			m_NowDisplayNextShackShopManager.Clear();
			m_NowDisplayNextShackShopManager = null;
		}
		if (PlayerController.GetUnlockedShopLineItemList().Contains(m_NowDisplayNextTree) && m_NowDisplayNextTreeShopManager != null)
		{
			if (m_TreeShelfList.Contains(m_NowDisplayNextTreeShopManager))
			{
				m_TreeShelfList.Remove(m_NowDisplayNextTreeShopManager);
			}
			m_NowDisplayNextTreeShopManager.Clear();
			m_NowDisplayNextTreeShopManager = null;
		}
	}

	private void NextObjectRemove(cItemInfo _shopItemManager)
	{
		if (_shopItemManager != null)
		{
			_shopItemManager.Clear();
			if (m_BuildingShelf0List.Contains(_shopItemManager))
			{
				m_BuildingShelf0List.Remove(_shopItemManager);
				m_BuildingShelf0.GetComponent<Shelf>().ForceSetChildActive();
			}
			else if (m_BuildingShelf1List.Contains(_shopItemManager))
			{
				m_BuildingShelf1List.Remove(_shopItemManager);
				m_BuildingShelf1.GetComponent<Shelf>().ForceSetChildActive();
			}
			else if (m_BuildingShelf2List.Contains(_shopItemManager))
			{
				m_BuildingShelf2List.Remove(_shopItemManager);
				m_BuildingShelf2.GetComponent<Shelf>().ForceSetChildActive();
			}
			else if (m_BuildingShelf3List.Contains(_shopItemManager))
			{
				m_BuildingShelf3List.Remove(_shopItemManager);
				m_BuildingShelf3.GetComponent<Shelf>().ForceSetChildActive();
			}
			else if (m_BuildingShelf4List.Contains(_shopItemManager))
			{
				m_BuildingShelf4List.Remove(_shopItemManager);
				m_BuildingShelf4.GetComponent<Shelf>().ForceSetChildActive();
			}
			else if (m_BuildingShelf5List.Contains(_shopItemManager))
			{
				m_BuildingShelf5List.Remove(_shopItemManager);
				m_BuildingShelf5.GetComponent<Shelf>().ForceSetChildActive();
			}
			else if (m_BuildingShelf6List.Contains(_shopItemManager))
			{
				m_BuildingShelf6List.Remove(_shopItemManager);
				m_BuildingShelf6.GetComponent<Shelf>().ForceSetChildActive();
			}
			else if (m_BuildingShelf7List.Contains(_shopItemManager))
			{
				m_BuildingShelf7List.Remove(_shopItemManager);
				m_BuildingShelf7.GetComponent<Shelf>().ForceSetChildActive();
			}
			else if (m_BuildingShelf8List.Contains(_shopItemManager))
			{
				m_BuildingShelf8List.Remove(_shopItemManager);
				m_BuildingShelf8.GetComponent<Shelf>().ForceSetChildActive();
			}
		}
	}

	public void UnlockDecoCreate()
	{
		m_LockDecoList = new List<ItemList>();
		int level = PlayerController.GetLevel();
		LevelController levelController = GameController.sInstance.m_LevelController;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		Dictionary<ItemList, bool> dictionary = new Dictionary<ItemList, bool>();
		foreach (cItemInfo key in m_CurrentShopItems.Keys)
		{
			dictionary.Add(key.ItemListNumber, false);
		}
		if (level >= 10)
		{
			for (int i = 0; i < levelController.Param.Length; i++)
			{
				if (levelController.Param[i].LevelUnLockItem_0 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_0].ShopType == ShopType.DECORATION)
				{
					m_LockDecoList.Add(levelController.Param[i].LevelUnLockItem_0);
				}
				if (levelController.Param[i].LevelUnLockItem_1 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_1].ShopType == ShopType.DECORATION)
				{
					m_LockDecoList.Add(levelController.Param[i].LevelUnLockItem_1);
				}
				if (levelController.Param[i].LevelUnLockItem_2 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_2].ShopType == ShopType.DECORATION)
				{
					m_LockDecoList.Add(levelController.Param[i].LevelUnLockItem_2);
				}
				if (levelController.Param[i].LevelUnLockItem_3 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_3].ShopType == ShopType.DECORATION)
				{
					m_LockDecoList.Add(levelController.Param[i].LevelUnLockItem_3);
				}
				if (levelController.Param[i].LevelUnLockItem_4 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_4].ShopType == ShopType.DECORATION)
				{
					m_LockDecoList.Add(levelController.Param[i].LevelUnLockItem_4);
				}
				if (levelController.Param[i].LevelUnLockItem_5 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_5].ShopType == ShopType.DECORATION)
				{
					m_LockDecoList.Add(levelController.Param[i].LevelUnLockItem_5);
				}
			}
			for (int j = 0; j < m_LockDecoList.Count; j++)
			{
				if (!m_DisplayDecoList.Contains(m_LockDecoList[j]) && !dictionary.ContainsKey(m_LockDecoList[j]))
				{
					cItemInfo cItemInfo2 = CreateShopItem(m_LockDecoList[j].ToString(), m_LockDecoList[j]);
					cItemInfo2.SetUIType(cItemInfo.UITYPE.UI);
					cItemInfo2.SetNextOpen();
					if (!m_LockDecoShopManagerList.Contains(cItemInfo2))
					{
						m_LockDecoShopManagerList.Add(cItemInfo2);
					}
					if (!m_DisplayDecoList.Contains(cItemInfo2.ItemListNumber))
					{
						m_DisplayDecoList.Add(cItemInfo2.ItemListNumber);
					}
					DecoShelfSet(cItemInfo2);
				}
			}
			return;
		}
		foreach (ItemList key2 in PlayerController.GetBox().Keys)
		{
			if (!m_DisplayDecoList.Contains(key2) && !dictionary.ContainsKey(key2))
			{
				cItemInfo cItemInfo2 = CreateShopItem(key2.ToString(), key2);
				int countInBox = PlayerController.GetCountInBox(key2);
				cItemInfo2.SetUIType(cItemInfo.UITYPE.UI);
				cItemInfo2.SetNextOpen(countInBox);
				if (!m_LockDecoShopManagerList.Contains(cItemInfo2))
				{
					m_LockDecoShopManagerList.Add(cItemInfo2);
				}
				if (!m_DisplayDecoList.Contains(cItemInfo2.ItemListNumber))
				{
					m_DisplayDecoList.Add(cItemInfo2.ItemListNumber);
				}
				if (itemList.Param[(int)key2].ShopType == ShopType.DECORATION)
				{
					DecoShelfSet(cItemInfo2);
				}
				else if (itemList.Param[(int)key2].ShopType == ShopType.SEASON || itemList.Param[(int)key2].ShopType == ShopType.NONSEASON)
				{
					SeasonShelfSet(cItemInfo2);
				}
			}
		}
	}

	public void SetFishingItem()
	{
		if (!FishingController.sInstance.HasExtended())
		{
			m_FishingShelf.SetActive(false);
			return;
		}
		m_FishingShelf.SetActive(true);
		ItemListParam.InnerClass[] param = GameController.sInstance.m_ItemList.Param;
		foreach (ItemListParam.InnerClass item in param.Where((ItemListParam.InnerClass c) => c.ShopType == ShopType.FISHINGROD))
		{
			ItemList objectName = item.ObjectName;
			int unlockFishingLevel = FishingController.sInstance.fishRodParam.GetParamByName(objectName).UnlockFishingLevel;
			if (FishingController.GetLevel() >= unlockFishingLevel && !m_DisplayFishingList.Contains(objectName))
			{
				cItemInfo cItemInfo2 = CreateShopItem(objectName.ToString(), objectName);
				int countInBox = PlayerController.GetCountInBox(objectName);
				cItemInfo2.SetUIType(cItemInfo.UITYPE.UI);
				cItemInfo2.SetFishingItem();
				FishingShelfSet(cItemInfo2);
				m_DisplayFishingList.Add(objectName);
				cItemInfo2.SetCallBackChild("ShopItemIcon", base.gameObject);
			}
		}
	}

	public void SetFisheryItem()
	{
		if (!FisheryController.sInstance.m_HasExtended)
		{
			return;
		}
		m_FisheryShelf.SetActive(true);
		ItemListParam.InnerClass[] param = GameController.sInstance.m_ItemList.Param;
		foreach (ItemListParam.InnerClass item in param.Where((ItemListParam.InnerClass c) => c.ShopType == ShopType.FISHERYBOAT))
		{
			ItemList objectName = item.ObjectName;
			if (FishingController.GetLevel() < FisheryController.sInstance.GetBoatParamByName(objectName).UnlockFishingLevel)
			{
				if (!m_DisplayFisheryList.Contains(item.ObjectName) && FisheryController.sInstance.HasBoughtBoatBeforeRank(item.ObjectName))
				{
					AddForetellableBoat(objectName);
				}
				break;
			}
			if (m_DisplayFisheryList.Contains(objectName))
			{
				if (m_NowDisplayNextBoatShopItemManager != null && m_NowDisplayNextBoatShopItemManager.CheckItemList(objectName))
				{
					RemoveForetellableBoat(objectName);
					AddBuyableBoat(objectName);
				}
			}
			else if (FisheryController.sInstance.HasBoughtBoatBeforeRank(objectName))
			{
				AddBuyableBoat(objectName);
			}
		}
	}

	private void AddBuyableBoat(ItemList itemList)
	{
		cItemInfo cItemInfo2 = CreateShopItem(itemList.ToString(), itemList);
		int countInBox = PlayerController.GetCountInBox(itemList);
		cItemInfo2.SetUIType(cItemInfo.UITYPE.UI);
		cItemInfo2.SetFisheryItem();
		FisheryShelfSet(cItemInfo2);
		m_DisplayFisheryList.Add(itemList);
		cItemInfo2.SetCallBackChild("ShopItemIcon", base.gameObject);
	}

	private void AddForetellableBoat(ItemList itemList)
	{
		cItemInfo cItemInfo2 = CreateShopItem(itemList.ToString(), itemList);
		int countInBox = PlayerController.GetCountInBox(itemList);
		cItemInfo2.SetUIType(cItemInfo.UITYPE.UI);
		cItemInfo2.SetFisheryItem();
		FisheryShelfSet(cItemInfo2);
		m_DisplayFisheryList.Add(itemList);
		cItemInfo2.SetCallBackChild("ShopItemIcon", base.gameObject);
		cItemInfo2.SetNextOpen(countInBox);
		m_NowDisplayNextBoatShopItemManager = cItemInfo2;
	}

	private void RemoveForetellableBoat(ItemList itemList)
	{
		m_FisheryPartShelfList.Remove(m_NowDisplayNextBoatShopItemManager);
		m_NowDisplayNextBoatShopItemManager.Clear();
		m_NowDisplayNextBoatShopItemManager = null;
		m_DisplayFisheryList.Remove(itemList);
	}

	public bool m_IsAkindoSpeechOpen()
	{
		return m_AkindoSpeech.gameObject.activeSelf;
	}

	public bool m_IsAkindoBoatSpeechOpen()
	{
		return m_AkindoBoatSpeech.gameObject.activeSelf;
	}

	private void UpdateMeshRender(Transform trans)
	{
		Renderer renderer = null;
		Transform transform = null;
		if (trans == null)
		{
			return;
		}
		for (int i = 0; i < trans.childCount; i++)
		{
			transform = trans.GetChild(i);
			if (transform.gameObject.activeInHierarchy)
			{
				renderer = transform.GetComponent<Renderer>();
				if (renderer != null)
				{
					m_EnableMeshRender.Add(renderer);
				}
				UpdateMeshRender(transform);
			}
		}
	}

	public override bool IsMoneyEnable()
	{
		return true;
	}

	public void SpriteLoad(bool cancel)
	{
		foreach (ShopItemManager shopSprite in m_ShopSpriteList)
		{
			if (shopSprite != null)
			{
				if (cancel)
				{
					shopSprite.SetVisible(false);
				}
				else
				{
					shopSprite.OnEnable();
				}
			}
		}
	}

	public Transform GetItemTrans(string itemName)
	{
		cItemInfo cItemInfo2 = null;
		if (m_itemCacheList.ContainsKey(itemName))
		{
			cItemInfo2 = m_itemCacheList[itemName];
		}
		else
		{
			cItemInfo2 = m_ItemInfo.Where((cItemInfo c) => c.ItemName == itemName).FirstOrDefault();
			if (cItemInfo2 != null)
			{
				m_itemCacheList.Add(itemName, cItemInfo2);
			}
		}
		if (cItemInfo2 == null)
		{
			return null;
		}
		if (cItemInfo2.ItemInstance != null && cItemInfo2.ItemInstance.transform != null)
		{
			return cItemInfo2.ItemInstance.transform;
		}
		if (cItemInfo2.m_dummyObject == null)
		{
			cItemInfo2.m_dummyObject = ((GameObject)UnityEngine.Object.Instantiate(m_emptyPrefab)).transform;
			cItemInfo2.m_dummyObject.parent = cItemInfo2.ParentBoard;
			cItemInfo2.m_dummyObject.localPosition = cItemInfo2.LocalPos + Vector3.up * 128f;
			cItemInfo2.m_dummyObject.localScale = cItemInfo2.LocalScale;
		}
		return cItemInfo2.m_dummyObject;
	}

	private cItemInfo CreateShopItem(string itemName, ItemList itemList)
	{
		if (sInstance.m_ShopItemObj == null)
		{
			return null;
		}
		cItemInfo cItemInfo2 = new cItemInfo();
		cItemInfo2.Set(itemName, sInstance.m_ShopItemObj, itemList);
		m_ItemInfo.Add(cItemInfo2);
		return cItemInfo2;
	}
}
