using DynamicAtlas;
using UnityEngine;

public class ShopItemManager : ShopIconHelper
{
	public enum STATE
	{
		WAIT = 0,
		INIT_WAIT = 1,
		LOADING = 2,
		READY = 3,
		NUM = 4
	}

	public exSpriteBorder m_MoneyButton;

	public TextMeshHelper m_PriceFont;

	public TextMeshHelper m_SoldOutText;

	public TextMeshHelper m_FourText;

	public exSprite m_ItemIcon;

	[SerializeField]
	private exSprite[] m_ItemIconOptions;

	public GameObject m_NewIcon;

	public GameObject m_HoldIcon;

	public exSprite m_MoneyIcon;

	public ItemList m_ItemList = ItemList.NONE;

	public BoxCollider m_BoxCollider;

	public int m_UnLockLevel;

	public int m_UnlockFishingLevel;

	public int m_Price;

	public GameObject m_Shadow;

	private Color m_SoldOutColor = new Color(0.3f, 0.3f, 0.3f, 1f);

	private Color m_SoldOutPriceTagColor = new Color(0.34f, 0.29f, 0.29f, 1f);

	private Color m_SoldOutTextColor = new Color(0.9f, 0.8f, 0.54f, 1f);

	private Color m_HoldTagColor = new Color(1f, 0.82f, 0.21f, 1f);

	private Vector2 m_HoldScale = new Vector2(0.7f, 0.7f);

	private Vector2 m_CoinScale = new Vector2(0.3f, 0.3f);

	private Vector2 m_EventCurrencyScale = new Vector2(0.5f, 0.5f);

	public GameObject m_CatOptionIcon;

	public GameObject m_SoundOptionIcon;

	public GameObject m_TileOptionIcon;

	public GameObject m_CatSoundOptionIcon;

	public GameObject m_CatTileOptionIcon;

	public ExtendShopIconManager m_ExtendShop;

	private exSprite m_ExtendShopIcon;

	public GameObject m_UnlockObject;

	public TextMeshHelper[] m_UnlockLevel = new TextMeshHelper[2];

	public exSprite m_UnlockTexture;

	public exSprite[] NextUnlockLevelTexture = new exSprite[2];

	private Vector3[] m_PricePosition = new Vector3[8]
	{
		new Vector3(-15f, 0f, -1f),
		new Vector3(-25f, 0f, -1f),
		new Vector3(-45f, 0f, -1f),
		new Vector3(-60f, 0f, -1f),
		new Vector3(-70f, 0f, -1f),
		new Vector3(-85f, 0f, -1f),
		new Vector3(-100f, 0f, -1f),
		new Vector3(-100f, 0f, -1f)
	};

	public ToolOption m_ToolOption;

	private ToolOption m_AxOption;

	private ToolOption m_PickaxOption;

	public STATE m_State;

	private float _newIconLimitZ = -6f;

	public void SetUI()
	{
		ItemListParam.InnerClass item;
		GameController.TryGetItemByName(base.name, out item);
		m_ItemList = item.ObjectName;
		m_UnlockObject.SetActive(false);
		m_MoneyButton.gameObject.SetActive(true);
		m_ItemIcon.gameObject.SetActive(true);
		m_ItemIcon.loadAsync = true;
		m_ItemIcon.dynamicAtlasAutoLoad = false;
		SpriteUtility.SetItemSprite(m_ItemIcon, m_ItemList);
		if (m_ItemList == ItemList.AX10)
		{
			SpriteUtility.SetItemSprite(m_ItemIcon, ItemList.AX);
		}
		else if (m_ItemList == ItemList.PICKAX10)
		{
			SpriteUtility.SetItemSprite(m_ItemIcon, ItemList.PICKAX);
		}
		m_ItemIcon.color = Color.white;
		GameController.ColorVariationDeco(m_ItemList, m_ItemIcon);
		float num = 0f;
		float num2 = 0f;
		num = ((!(m_ItemIcon.width - m_ItemIcon.height < 0f)) ? m_ItemIcon.width : m_ItemIcon.height);
		if (num == 0f)
		{
			num = 1f;
		}
		num2 = 160f / num;
		m_ItemIcon.scale = new Vector2(num2, num2);
		switch (m_ItemList)
		{
		case ItemList.HUGETREE:
			m_ItemIcon.scale = new Vector2(0.47f, 0.47f);
			break;
		case ItemList.CASTLE:
		case ItemList.REDLEAVESPOND:
		case ItemList.MAIDENHAIRTREE:
		case ItemList.HUMANLOOKINGTREE:
		case ItemList.REDLEAVES2:
		case ItemList.MACARONTOWER:
		case ItemList.EASTERSTAGE:
		case ItemList.RAINBOWSLIDE:
			m_ItemIcon.scale = new Vector2(0.8f, 0.8f);
			break;
		case ItemList.APPLECUSHION:
		case ItemList.NORTHEUROPICNICSEAT:
		case ItemList.LOVEOBJET:
		case ItemList.PLAYHOUSESHEET:
		case ItemList.FUNASSYISHEET:
			m_ItemIcon.scale = new Vector2(1f, 1f);
			break;
		case ItemList.SUNFLOWERCHAIR:
		case ItemList.WATERMELONSEAT:
		case ItemList.MORTARANDMALLET:
		case ItemList.COFFEECUP:
		case ItemList.MUSHROOMSEAT:
		case ItemList.MUSHROOMTABLE:
		case ItemList.MUSHROOM:
		case ItemList.ORANGESTOOL:
			m_ItemIcon.scale = new Vector2(1.5f, 1.5f);
			break;
		case ItemList.BIGPOND:
		case ItemList.STARFISH:
		case ItemList.WHITEGHOST:
		case ItemList.FROGSLIDE:
			m_ItemIcon.scale = new Vector2(1.4f, 1.4f);
			break;
		case ItemList.TRAMPOLINEMUSHROOM:
		case ItemList.FOOTBALLBLUE:
		case ItemList.FOOTBALLYELLOW:
		case ItemList.MOSQUITOCOIL:
		case ItemList.SNOOPYSPRING:
		case ItemList.DEPTSPRINGPANDA:
		case ItemList.DEPTSPRINGNYANKO:
			m_ItemIcon.scale = new Vector2(1.3f, 1.3f);
			break;
		case ItemList.ICECASTLE:
		case ItemList.CHRISTMASCLOCKTOWER:
		case ItemList.PKIDSGACHADOLL:
		case ItemList.PKIDSMUKKUDOLL:
			m_ItemIcon.scale = new Vector2(1.6f, 1.6f);
			break;
		case ItemList.ROCKSTARDECO:
		case ItemList.HOSSHI:
		case ItemList.WILLOWTREE:
		case ItemList.BALLOONWAGON:
		case ItemList.EBISUNYANKO:
		case ItemList.EBISUNYANKOGOLD:
		case ItemList.PUBCHAIR:
		case ItemList.HINADAIKOCHAIR:
		case ItemList.CLOVERTILE:
		case ItemList.WEDDINGCAKE2:
		case ItemList.STARFESTILE:
		case ItemList.PKIDSGACHATRAMPOLINE:
		case ItemList.PKIDSMUKKUTRAMPOLINE:
			m_ItemIcon.scale = new Vector2(1.2f, 1.2f);
			break;
		case ItemList.BIGROCKSTARDECO:
		case ItemList.SHELL:
		case ItemList.SHISHIODOSHI:
		case ItemList.CLOCKTOWER:
		case ItemList.REDLEAVESSWING:
		case ItemList.SWEETSCASTLE:
		case ItemList.CINDERELLACLOCKTOWER:
		case ItemList.HORSETILE:
		case ItemList.SCHOOLCHAIRBACK:
		case ItemList.SPIRALSLIDE:
		case ItemList.WEDDINGCHAIRBACK:
		case ItemList.HYDRANGEATEMPLE:
		case ItemList.PKIDSGACHAHOUSE:
		case ItemList.PKIDSMUKKUHOUSE:
		case ItemList.PKIDSSWING:
			m_ItemIcon.scale = new Vector2(1.8f, 1.8f);
			break;
		case ItemList.MAIDENHAIRCUSSION:
		case ItemList.ILLUMINATIONCHRISTMASTREE:
		case ItemList.CHRISTMASPRESENTBOX:
		case ItemList.WHITECHRISTMASTREE:
		case ItemList.SNOOPYFOUNTAIN:
		case ItemList.SCHOOLPIPECHAIRBACK:
			m_ItemIcon.scale = new Vector2(1.7f, 1.7f);
			break;
		case ItemList.CUSHIONSAKURAMOCHI:
		case ItemList.TURRET:
		case ItemList.CINDERELLACASTLE:
		case ItemList.SNOWCASTLE2:
		case ItemList.FIVESTORIEDPAGODA:
		case ItemList.TANGLEDHOUSE:
		case ItemList.WEDDINGPLACE:
		case ItemList.FROGPOND:
		case ItemList.STARFESCASTLE:
			m_ItemIcon.scale = new Vector2(2.2f, 2.2f);
			break;
		case ItemList.TIREPINK:
		case ItemList.MERRYGOROUND:
		case ItemList.FERRIS:
		case ItemList.TIRERED:
		case ItemList.TIREYELLOW:
		case ItemList.TIREBLUE:
		case ItemList.PINWHEELYELLOW:
		case ItemList.PINWHEELORANGE:
		case ItemList.PINWHEELRED:
		case ItemList.PINWHEELPINK:
		case ItemList.PINWHEELLIGHTPINK:
		case ItemList.PINWHEELPURPLE:
		case ItemList.PINWHEELBLUE:
		case ItemList.PINWHEELLIGHTBLUE:
		case ItemList.PINWHEELGREEN:
		case ItemList.PINWHEELWHITE:
		case ItemList.MERRYGOROUNDCHRISTMAS:
		case ItemList.SNOOPYDOGHOUSE:
		case ItemList.SNOOPYSWING:
		case ItemList.NORTHEUROHOUSE1:
		case ItemList.TEMARI:
		case ItemList.SALARDEUYUNI:
		case ItemList.DEPTFERRIS:
		case ItemList.DEPTMERRYGOROUND:
		case ItemList.CASTLEPLAYEQUIP2:
		case ItemList.WEDDINGGLASSTOWER:
		case ItemList.BIGUMBRELLA:
		case ItemList.HYDRANGEAPOND:
		case ItemList.PKIDSCHALLENGE:
		case ItemList.PKIDSGACHABALLOON:
		case ItemList.PKIDSMUKKUBALLOON:
			m_ItemIcon.scale = new Vector2(2f, 2f);
			break;
		case ItemList.HINADOLL:
			m_ItemIcon.scale = new Vector2(-1.5f, 1.5f);
			break;
		case ItemList.TRAMPOLINE:
		{
			Vector3 localPosition = m_NewIcon.transform.localPosition;
			localPosition.z = Mathf.Clamp(localPosition.z, localPosition.z - 1f, _newIconLimitZ);
			m_NewIcon.transform.localPosition = localPosition;
			break;
		}
		}
		exCollisionHelper component = m_ItemIcon.GetComponent<exCollisionHelper>();
		if (component != null)
		{
			component.autoResizeCollision = true;
		}
		if (m_ItemList == ItemList.AX10)
		{
			if (m_AxOption == null)
			{
				ToolOption toolOption = Object.Instantiate(m_ToolOption);
				toolOption.transform.parent = m_ItemIcon.transform;
				toolOption.transform.localPosition = Vector3.zero;
				toolOption.ToolOptionSpriteSet(m_ItemList);
				toolOption.ToolOptionScale(m_ItemIcon.scale);
				m_AxOption = toolOption;
			}
		}
		else if (m_ItemList == ItemList.PICKAX10 && m_PickaxOption == null)
		{
			ToolOption toolOption2 = Object.Instantiate(m_ToolOption);
			toolOption2.transform.parent = m_ItemIcon.transform;
			toolOption2.transform.localPosition = Vector3.zero;
			toolOption2.ToolOptionSpriteSet(m_ItemList);
			toolOption2.ToolOptionScale(m_ItemIcon.scale);
			m_PickaxOption = toolOption2;
		}
		ItemIconOptionCheck(m_ItemIconOptions, m_ItemIcon, m_ItemList, this);
		m_BoxCollider = m_ItemIcon.GetComponent<BoxCollider>();
		m_BoxCollider.enabled = true;
		m_UnLockLevel = item.UnLockLevel;
		m_UnlockFishingLevel = item.UnLockFishingLevel;
		m_MoneyButton.color = Color.white;
		m_MoneyIcon.gameObject.SetActive(true);
		m_SoldOutText.gameObject.SetActive(false);
		int coinPrice = GameController.GetCoinPrice(m_ItemList);
		int rubyPrice = GameController.GetRubyPrice(m_ItemList);
		int eventCurrencyPrice = GameController.GetEventCurrencyPrice(m_ItemList);
		if (eventCurrencyPrice > 0)
		{
			m_Price = eventCurrencyPrice;
			m_MoneyIcon.SetSprite(m_MoneyIcon.atlas, m_MoneyIcon.atlas.GetIndexByName("IconUIAtlasPKidsCoin"));
		}
		else if (coinPrice == -1)
		{
			m_Price = rubyPrice;
			m_MoneyIcon.SetSprite(m_MoneyIcon.atlas, m_MoneyIcon.atlas.GetIndexByName("Ruby"));
		}
		else
		{
			m_Price = coinPrice;
			m_MoneyIcon.SetSprite(m_MoneyIcon.atlas, m_MoneyIcon.atlas.GetIndexByName("Coin"));
		}
		m_PriceFont.SetText(m_Price.ToString());
		m_HoldIcon.SetActive(false);
		m_FourText.gameObject.SetActive(false);
		if (m_ItemList == ItemList.FIELD && !ForceDispositionManager.IsEnded)
		{
			m_FourText.gameObject.SetActive(true);
			m_FourText.SetText("4" + GameString.GetString("SHOP_THE_NUMBER"));
		}
		if (item.ShopType == ShopType.NYANKO)
		{
			m_ItemIcon.transform.localPosition = new Vector3(0f, 30f, -1f);
			m_Shadow.transform.localPosition = new Vector3(0f, -30f, 0.1f);
		}
		if (item.ShopType == ShopType.TREE)
		{
			m_ItemIcon.transform.localPosition = new Vector3(0f, 30f, -1f);
			m_Shadow.transform.localPosition = new Vector3(0f, -30f, 0.1f);
		}
		if (m_ItemList == ItemList.CHICKEN)
		{
			m_ItemIcon.transform.localPosition = new Vector3(0f, 30f, -1f);
			m_Shadow.transform.localPosition = new Vector3(0f, -20f, 0.1f);
			m_ItemIcon.scale = new Vector2(1.2f, 1.2f);
		}
		if (m_ItemList == ItemList.COW)
		{
			m_ItemIcon.transform.localPosition = new Vector3(0f, 30f, -1f);
			m_Shadow.transform.localPosition = new Vector3(0f, -20f, 0.1f);
		}
		if (m_ItemList == ItemList.PIG)
		{
			m_ItemIcon.transform.localPosition = new Vector3(0f, 30f, -1f);
			m_Shadow.transform.localPosition = new Vector3(0f, -20f, 0.1f);
		}
		ItemList itemList = m_ItemList;
		if (itemList == ItemList.WHITEGHOST)
		{
			m_ItemIcon.transform.localPosition = new Vector3(0f, 30f, -1f);
		}
		if (item.ShopType == ShopType.DECORATION || item.ShopType == ShopType.SEASON || item.ShopType == ShopType.NONSEASON)
		{
			m_Shadow.SetActive(false);
		}
		else
		{
			m_Shadow.SetActive(true);
		}
		if (m_ItemList == ItemList.NYANKO)
		{
			m_Price = GameController.GetCoinPrice(m_ItemList);
			m_PriceFont.SetText(m_Price.ToString());
		}
		if (m_ItemList == ItemList.EXTENDSHOP)
		{
			ShopUISet();
		}
		SetPriceView();
		m_MoneyIcon.scale = m_CoinScale;
		OptionIconCheck(m_ItemList);
		NewChack();
		InitSprite();
	}

	public void InitSprite()
	{
		if (m_ItemIcon != null)
		{
			m_ItemIcon.loadAsync = true;
			m_ItemIcon.dynamicAtlasAutoLoad = false;
		}
		if (m_ExtendShopIcon != null)
		{
			m_ExtendShopIcon.loadAsync = true;
			m_ExtendShopIcon.dynamicAtlasAutoLoad = false;
		}
		if (m_ItemIconOptions != null)
		{
			for (int i = 0; i < m_ItemIconOptions.Length; i++)
			{
				m_ItemIconOptions[i].loadAsync = true;
				m_ItemIconOptions[i].dynamicAtlasAutoLoad = false;
			}
		}
		if (m_UnlockTexture != null)
		{
			m_UnlockTexture.loadAsync = true;
			m_UnlockTexture.dynamicAtlasAutoLoad = false;
		}
	}

	public void SetVisible(bool visible)
	{
		if (m_ItemIcon != null)
		{
			m_ItemIcon.GetComponent<Renderer>().enabled = visible;
			if (visible && !DynamicSpriteManager.NotifyBlitComplete(m_ItemIcon))
			{
			}
		}
		if (m_ExtendShopIcon != null)
		{
			m_ExtendShopIcon.GetComponent<Renderer>().enabled = visible;
			if (visible && !DynamicSpriteManager.NotifyBlitComplete(m_ExtendShopIcon))
			{
			}
		}
		if (m_ItemIconOptions != null)
		{
			for (int i = 0; i < m_ItemIconOptions.Length; i++)
			{
				m_ItemIconOptions[i].GetComponent<Renderer>().enabled = visible;
				if (!visible || DynamicSpriteManager.NotifyBlitComplete(m_ItemIconOptions[i]))
				{
				}
			}
		}
		if (m_UnlockTexture != null)
		{
			m_UnlockTexture.GetComponent<Renderer>().enabled = visible;
			if (visible && DynamicSpriteManager.NotifyBlitComplete(m_UnlockTexture))
			{
			}
		}
		if (m_ExtendShop != null)
		{
			if (!visible)
			{
				m_ExtendShop.SetHide();
			}
			else
			{
				m_ExtendShop.UISet();
			}
		}
	}

	private void LateUpdate()
	{
		switch (m_State)
		{
		case STATE.WAIT:
			break;
		case STATE.INIT_WAIT:
			if (m_ItemList != ItemList.NONE)
			{
				SpriteLoad();
				m_State = STATE.LOADING;
			}
			break;
		case STATE.LOADING:
			StateLoading();
			break;
		case STATE.READY:
			StateReady();
			break;
		}
	}

	private void StateLoading()
	{
		if (IsLoading())
		{
			SetVisible(true);
			m_State = STATE.READY;
		}
	}

	public void StateReady()
	{
	}

	public bool IsLoading()
	{
		bool result = true;
		if (m_ItemIcon != null && !m_ItemIcon.IsLoadComplete())
		{
			m_ItemIcon.SetDynamicSpritePriority(ResourceLoader.PRIORITY.UNDISPENSABLE_PREINSTALL);
			result = false;
		}
		if (m_ExtendShopIcon != null && !m_ExtendShopIcon.IsLoadComplete())
		{
			m_ExtendShopIcon.SetDynamicSpritePriority(ResourceLoader.PRIORITY.UNDISPENSABLE_PREINSTALL);
			result = false;
		}
		if (m_ItemIconOptions != null)
		{
			for (int i = 0; i < m_ItemIconOptions.Length; i++)
			{
				if (!m_ItemIconOptions[i].IsLoadComplete())
				{
					m_ItemIconOptions[i].SetDynamicSpritePriority(ResourceLoader.PRIORITY.UNDISPENSABLE_PREINSTALL);
					result = false;
				}
			}
		}
		if (m_UnlockTexture != null && !m_UnlockTexture.IsLoadComplete())
		{
			m_UnlockTexture.SetDynamicSpritePriority(ResourceLoader.PRIORITY.UNDISPENSABLE_PREINSTALL);
			result = false;
		}
		return result;
	}

	public void OnEnable()
	{
		m_State = STATE.INIT_WAIT;
	}

	public void OnDisable()
	{
		CancelLoad();
		m_State = STATE.WAIT;
	}

	public void SpriteLoad()
	{
		CancelLoad();
		if (m_ItemIcon != null)
		{
			m_ItemIcon.LoadDynamicSprite();
		}
		if (m_ExtendShopIcon != null)
		{
			m_ExtendShopIcon.LoadDynamicSprite();
		}
		if (m_ItemIconOptions != null)
		{
			for (int i = 0; i < m_ItemIconOptions.Length; i++)
			{
				m_ItemIconOptions[i].LoadDynamicSprite();
			}
		}
		if (m_UnlockTexture != null)
		{
			m_UnlockTexture.LoadDynamicSprite();
		}
	}

	public void CancelLoad()
	{
		if (m_ItemIcon != null)
		{
			m_ItemIcon.CancelLoad();
		}
		if (m_ExtendShopIcon != null)
		{
			m_ExtendShopIcon.CancelLoad();
		}
		if (m_ItemIconOptions != null)
		{
			for (int i = 0; i < m_ItemIconOptions.Length; i++)
			{
				m_ItemIconOptions[i].CancelLoad();
			}
		}
		if (m_UnlockTexture != null)
		{
			m_UnlockTexture.CancelLoad();
		}
		SetVisible(false);
	}

	public void SetFishingItem()
	{
		m_UnlockObject.SetActive(false);
		m_MoneyButton.gameObject.SetActive(true);
		m_HoldIcon.SetActive(false);
		m_ItemIcon.gameObject.SetActive(true);
		m_ItemIcon.loadAsync = true;
		m_ItemIcon.dynamicAtlasAutoLoad = false;
		SpriteUtility.SetItemSprite(m_ItemIcon, m_ItemList);
		m_ItemIcon.scale = new Vector2(1.6f, 1.6f);
		m_ItemIcon.color = Color.white;
		exCollisionHelper component = m_ItemIcon.GetComponent<exCollisionHelper>();
		if (component != null)
		{
			component.autoResizeCollision = true;
		}
		ItemListParam.PriceParam price = GameController.sInstance.m_ItemList.GetPrice(m_ItemList);
		int indexByName = m_MoneyIcon.atlas.GetIndexByName((!price.isRuby) ? "Coin" : "Ruby");
		m_MoneyIcon.SetSprite(m_MoneyIcon.atlas, indexByName);
		m_Price = price.count;
		m_PriceFont.SetText(m_Price.ToString());
		SetPriceView();
		if (FishingController.GetRodBuyStatus(m_ItemList.ToString()))
		{
			SoldOut();
		}
		m_MoneyIcon.scale = m_CoinScale;
	}

	public void SetFisheryItem()
	{
		m_UnlockObject.SetActive(false);
		m_MoneyButton.gameObject.SetActive(true);
		m_HoldIcon.SetActive(false);
		m_ItemIcon.gameObject.SetActive(true);
		SpriteUtility.SetItemSprite(m_ItemIcon, m_ItemList);
		m_ItemIcon.scale = new Vector2(2f, 2f);
		m_ItemIcon.color = Color.white;
		exCollisionHelper component = m_ItemIcon.GetComponent<exCollisionHelper>();
		if (component != null)
		{
			component.autoResizeCollision = true;
		}
		ItemListParam.PriceParam price = GameController.sInstance.m_ItemList.GetPrice(m_ItemList);
		int indexByName = m_MoneyIcon.atlas.GetIndexByName((!price.isRuby) ? "Coin" : "Ruby");
		m_MoneyIcon.SetSprite(m_MoneyIcon.atlas, indexByName);
		m_Price = price.count;
		m_PriceFont.SetText(m_Price.ToString());
		SetPriceView();
		if (FisheryController.GetBoatBuyStatus(m_ItemList.ToString()))
		{
			SoldOut();
		}
		m_MoneyIcon.scale = m_CoinScale;
	}

	public void SetSnoopyItem()
	{
		m_UnlockObject.SetActive(false);
		m_MoneyButton.gameObject.SetActive(true);
		m_HoldIcon.SetActive(false);
		m_ItemIcon.gameObject.SetActive(true);
		SpriteUtility.SetItemSprite(m_ItemIcon, m_ItemList);
		m_ItemIcon.scale = new Vector2(1.6f, 1.6f);
		m_ItemIcon.color = Color.white;
		exCollisionHelper component = m_ItemIcon.GetComponent<exCollisionHelper>();
		if (component != null)
		{
			component.autoResizeCollision = true;
		}
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)m_ItemList];
		int indexByName;
		if (innerClass.EventId > 0)
		{
			ItemListParam.EventCurrencyPriceParam eventCurrencyPrice = GameController.sInstance.m_ItemList.GetEventCurrencyPrice(m_ItemList);
			indexByName = m_MoneyIcon.atlas.GetIndexByName("snoopy_coin");
			m_Price = eventCurrencyPrice.count;
		}
		else
		{
			ItemListParam.PriceParam price = GameController.sInstance.m_ItemList.GetPrice(m_ItemList);
			indexByName = m_MoneyIcon.atlas.GetIndexByName((!price.isRuby) ? "Coin" : "Ruby");
			m_Price = price.count;
		}
		m_MoneyIcon.SetSprite(m_MoneyIcon.atlas, indexByName);
		m_PriceFont.SetText(m_Price.ToString());
		SetPriceView();
		m_MoneyIcon.scale = m_CoinScale;
	}

	public void SetFunassyiItem()
	{
		m_UnlockObject.SetActive(false);
		m_MoneyButton.gameObject.SetActive(true);
		m_HoldIcon.SetActive(false);
		m_ItemIcon.gameObject.SetActive(true);
		SpriteUtility.SetItemSprite(m_ItemIcon, m_ItemList);
		m_ItemIcon.scale = new Vector2(1.6f, 1.6f);
		m_ItemIcon.color = Color.white;
		exCollisionHelper component = m_ItemIcon.GetComponent<exCollisionHelper>();
		if (component != null)
		{
			component.autoResizeCollision = true;
		}
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)m_ItemList];
		if (innerClass.EventId > 0)
		{
			ItemListParam.EventCurrencyPriceParam eventCurrencyPrice = GameController.sInstance.m_ItemList.GetEventCurrencyPrice(m_ItemList);
			SpriteUtility.SetSpriteFromName(m_MoneyIcon, "Item1908");
			m_Price = eventCurrencyPrice.count;
			m_MoneyIcon.scale = m_EventCurrencyScale;
		}
		else
		{
			ItemListParam.PriceParam price = GameController.sInstance.m_ItemList.GetPrice(m_ItemList);
			int indexByName = m_MoneyIcon.atlas.GetIndexByName((!price.isRuby) ? "Coin" : "Ruby");
			m_Price = price.count;
			m_MoneyIcon.SetSprite(m_MoneyIcon.atlas, indexByName);
			m_MoneyIcon.scale = m_CoinScale;
		}
		m_PriceFont.SetText(m_Price.ToString());
		SetPriceView();
	}

	public void SetPKidsItem()
	{
		m_UnlockObject.SetActive(false);
		m_MoneyButton.gameObject.SetActive(true);
		m_HoldIcon.SetActive(false);
		m_ItemIcon.gameObject.SetActive(true);
		SpriteUtility.SetItemSprite(m_ItemIcon, m_ItemList);
		m_ItemIcon.scale = new Vector2(1.6f, 1.6f);
		m_ItemIcon.color = Color.white;
		exCollisionHelper component = m_ItemIcon.GetComponent<exCollisionHelper>();
		if (component != null)
		{
			component.autoResizeCollision = true;
		}
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)m_ItemList];
		if (innerClass.EventId > 0)
		{
			ItemListParam.EventCurrencyPriceParam eventCurrencyPrice = GameController.sInstance.m_ItemList.GetEventCurrencyPrice(m_ItemList);
			SpriteUtility.SetSpriteFromName(m_MoneyIcon, "IconUIAtlasPKidsCoin");
			m_Price = eventCurrencyPrice.count;
		}
		else
		{
			ItemListParam.PriceParam price = GameController.sInstance.m_ItemList.GetPrice(m_ItemList);
			int indexByName = m_MoneyIcon.atlas.GetIndexByName((!price.isRuby) ? "Coin" : "Ruby");
			m_Price = price.count;
			m_MoneyIcon.SetSprite(m_MoneyIcon.atlas, indexByName);
			m_MoneyIcon.scale = m_CoinScale;
		}
		m_PriceFont.SetText(m_Price.ToString());
		SetPriceView();
	}

	private void SetPriceView()
	{
		TextMesh component = m_PriceFont.GetComponent<TextMesh>();
		if (component != null)
		{
			component.fontSize = 35;
		}
		int length = m_Price.ToString().Length;
		switch (length)
		{
		case 1:
			m_MoneyButton.width = 200f;
			m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 2:
			m_MoneyButton.width = 200f;
			m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 3:
			m_MoneyButton.width = 200f;
			m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 4:
			m_MoneyButton.width = 200f;
			m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 5:
			m_MoneyButton.width = 200f;
			m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 6:
			m_MoneyButton.width = 220f;
			m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 7:
			m_MoneyButton.width = 240f;
			m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 8:
			m_MoneyButton.width = 240f;
			m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
			if (component != null)
			{
				component.fontSize = 30;
			}
			break;
		}
	}

	public void SoldOut()
	{
		switch (m_ItemList)
		{
		case ItemList.COWPASTURE:
			if (PlayerController.GetLevel() < 35)
			{
				NextOpen(0, 35);
				return;
			}
			break;
		case ItemList.COW:
		{
			if (PlayerController.GetLevel() < 35)
			{
				NextOpen(0, 35);
				return;
			}
			bool flag2 = true;
			if (GameController.sInstance.m_CowPastureBox.transform.childCount < 2)
			{
				flag2 = false;
			}
			foreach (Transform item in GameController.sInstance.m_CowPastureBox.transform)
			{
				DomesticAnimalManager component2 = item.GetComponent<DomesticAnimalManager>();
				if (component2 != null && component2.m_AnimalMax[(int)component2.m_AnimalType] - component2.GetActiveAnimalCount() > 0)
				{
					flag2 = false;
				}
			}
			if (flag2)
			{
				break;
			}
			SetUI();
			return;
		}
		case ItemList.PIGPEN:
			if (PlayerController.GetLevel() < 42)
			{
				NextOpen(0, 42);
				return;
			}
			break;
		case ItemList.PIG:
		{
			if (PlayerController.GetLevel() < 42)
			{
				NextOpen(0, 42);
				return;
			}
			bool flag = true;
			if (GameController.sInstance.m_PigPenBox.transform.childCount < 2)
			{
				flag = false;
			}
			foreach (Transform item2 in GameController.sInstance.m_PigPenBox.transform)
			{
				DomesticAnimalManager component = item2.GetComponent<DomesticAnimalManager>();
				if (component != null && component.m_AnimalMax[(int)component.m_AnimalType] - component.GetActiveAnimalCount() > 0)
				{
					flag = false;
				}
			}
			if (flag)
			{
				break;
			}
			SetUI();
			return;
		}
		}
		m_MoneyButton.color = m_SoldOutPriceTagColor;
		m_ItemIcon.color = m_SoldOutColor;
		if (m_ExtendShopIcon != null)
		{
			m_ExtendShopIcon.color = m_SoldOutColor;
		}
		m_MoneyIcon.gameObject.SetActive(false);
		m_SoldOutText.gameObject.SetActive(true);
		m_FourText.gameObject.SetActive(false);
		m_MoneyButton.width = 200f;
		m_SoldOutText.SetTextByKeyString("SHOP_SOLDOUT", true, string.Empty);
		if (m_ItemList == ItemList.NYANKO)
		{
			m_MoneyButton.width = 220f;
			m_SoldOutText.SetTextByKeyString("SHOP_SEARCHFOR", true, string.Empty);
		}
		m_SoldOutText.Color = m_SoldOutTextColor;
		if (m_BoxCollider != null)
		{
			m_BoxCollider.enabled = false;
		}
		PlayerController.RemoveNewShopItemList(m_ItemList);
		OptionIconAllOFF();
		NewChack();
	}

	public void Hold(int count)
	{
		m_MoneyIcon.gameObject.SetActive(true);
		m_HoldIcon.SetActive(true);
		m_PriceFont.SetText(UIController.GetItemCountText(count));
		if (m_BoxCollider != null)
		{
			m_BoxCollider.enabled = true;
		}
		m_MoneyButton.color = m_HoldTagColor;
		int length = count.ToString().Length;
		switch (length)
		{
		case 1:
		case 2:
		case 3:
		case 4:
		case 5:
			m_MoneyButton.width = 200f;
			m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 6:
		case 7:
			m_MoneyButton.width = 240f;
			m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		}
		m_MoneyIcon.SetSprite(m_MoneyIcon.atlas, m_MoneyIcon.atlas.GetIndexByName("shop_icon_5"));
		m_MoneyIcon.scale = m_HoldScale;
		OptionIconCheck(m_ItemList);
	}

	public void NewChack()
	{
		if (PlayerController.CheckNewShopItemList(m_ItemList))
		{
			m_NewIcon.SetActive(true);
		}
		else
		{
			m_NewIcon.SetActive(false);
		}
	}

	public void ShopUISet()
	{
		if (m_ExtendShopIcon == null)
		{
			GameObject gameObject = Object.Instantiate(m_ExtendShop.gameObject);
			gameObject.transform.parent = base.transform;
			gameObject.transform.localPosition = new Vector3(0f, 0f, -1f);
			m_ExtendShop = gameObject.GetComponent<ExtendShopIconManager>();
			m_ExtendShopIcon = gameObject.GetComponent<exSprite>();
		}
		m_ExtendShopIcon.color = Color.white;
		m_BoxCollider = m_ExtendShop.GetComponent<BoxCollider>();
		m_ExtendShop.UISet();
		m_ItemIcon.gameObject.SetActive(false);
		m_Price = GameController.GetCoinPrice(ItemList.EXTENDSHOP);
		m_PriceFont.SetText(m_Price.ToString());
		int shopLevel = ShopLevelController.GetShopLevel();
		if (shopLevel == 4)
		{
			SoldOut();
		}
		OptionIconAllOFF();
	}

	public void NextOpen(int count = 0, int unlockLevel = 0)
	{
		m_ItemIcon.gameObject.SetActive(false);
		if (count == 0)
		{
			m_HoldIcon.SetActive(false);
			m_MoneyButton.gameObject.SetActive(false);
		}
		else
		{
			m_HoldIcon.SetActive(true);
			m_MoneyButton.gameObject.SetActive(true);
			m_PriceFont.SetText(UIController.GetItemCountText(count));
			m_MoneyIcon.SetSprite(m_MoneyIcon.atlas, m_MoneyIcon.atlas.GetIndexByName("shop_icon_5"));
			m_MoneyIcon.scale = m_HoldScale;
			m_MoneyButton.color = m_HoldTagColor;
			int length = m_PriceFont.ToString().Length;
			switch (length)
			{
			case 1:
				m_MoneyButton.width = 200f;
				m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
				break;
			case 2:
				m_MoneyButton.width = 200f;
				m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
				break;
			case 3:
				m_MoneyButton.width = 200f;
				m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
				break;
			case 4:
				m_MoneyButton.width = 200f;
				m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
				break;
			case 5:
				m_MoneyButton.width = 200f;
				m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
				break;
			case 6:
				m_MoneyButton.width = 220f;
				m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
				break;
			case 7:
				m_MoneyButton.width = 240f;
				m_MoneyIcon.transform.localPosition = m_PricePosition[length - 1];
				break;
			}
		}
		m_UnlockObject.SetActive(true);
		m_UnlockTexture.CancelLoad();
		SpriteUtility.SetItemSprite(m_UnlockTexture, m_ItemList);
		ItemListParam.InnerClass itemParam = GameController.GetItemParam(m_ItemList);
		exSprite exSprite2 = NextUnlockLevelTexture[0];
		exSprite exSprite3 = NextUnlockLevelTexture[1];
		if (itemParam.IsRequiredFishingLevel && itemParam.ObjectName != ItemList.SUSHISHOP)
		{
			exSprite2.gameObject.SetActive(true);
			exSprite2.SetSprite(exSprite2.atlas, exSprite2.atlas.GetIndexByName("fishLevel"));
			exSprite3.gameObject.SetActive(true);
			exSprite3.SetSprite(exSprite3.atlas, exSprite3.atlas.GetIndexByName("iconStar"));
			Vector3 localPosition = exSprite2.gameObject.transform.localPosition;
			localPosition = new Vector3(localPosition.x + 150f, localPosition.y, localPosition.z);
			exSprite2.gameObject.transform.localPosition = localPosition;
		}
		else if (m_ItemList == ItemList.SUSHISHOP || FisheryController.sInstance.IsFisheryBoatItem(m_ItemList))
		{
			exSprite2.gameObject.SetActive(true);
			exSprite2.SetSprite(exSprite2.atlas, exSprite2.atlas.GetIndexByName("fishLevel"));
			exSprite3.gameObject.SetActive(false);
		}
		else
		{
			exSprite2.gameObject.SetActive(true);
			exSprite2.SetSprite(exSprite2.atlas, exSprite2.atlas.GetIndexByName("iconStar"));
			exSprite3.gameObject.SetActive(false);
		}
		GameController.ColorVariationDeco(m_ItemList, m_UnlockTexture);
		m_UnlockTexture.LoadDynamicSprite();
		float num = 0f;
		float num2 = 0f;
		num = ((!(m_UnlockTexture.width - m_UnlockTexture.height < 0f)) ? m_UnlockTexture.width : m_UnlockTexture.height);
		if (num == 0f)
		{
			num = 1f;
		}
		num2 = 120f / num;
		m_UnlockTexture.scale = new Vector2(num2, num2);
		if (unlockLevel == 0 && !itemParam.IsRequiredFishingLevel)
		{
			m_UnlockLevel[0].SetText(m_UnLockLevel.ToString());
			if (m_ItemList == ItemList.SUSHISHOP)
			{
				m_UnlockLevel[0].SetText(7.ToString());
			}
			else if (FisheryController.sInstance.IsFisheryBoatItem(m_ItemList))
			{
				m_UnlockLevel[0].SetText(FisheryController.sInstance.GetBoatParamByName(m_ItemList).UnlockFishingLevel.ToString());
			}
		}
		else if (itemParam.IsRequiredFishingLevel)
		{
			m_UnlockLevel[0].SetText(m_UnlockFishingLevel.ToString());
			if (unlockLevel == 0)
			{
				if (m_UnLockLevel != 0)
				{
					m_UnlockLevel[1].SetText(m_UnLockLevel.ToString());
				}
			}
			else
			{
				m_UnlockLevel[1].SetText(unlockLevel.ToString());
			}
		}
		else
		{
			m_UnlockLevel[0].SetText(unlockLevel.ToString());
		}
		OptionIconAllOFF();
	}

	public void Destroy()
	{
		Object.Destroy(base.gameObject);
	}

	public void OptionIconAllOFF()
	{
		m_CatOptionIcon.SetActive(false);
		m_SoundOptionIcon.SetActive(false);
		m_TileOptionIcon.SetActive(false);
		m_CatSoundOptionIcon.SetActive(false);
		m_CatTileOptionIcon.SetActive(false);
	}

	public void OptionIconCheck(ItemList item)
	{
		m_CatOptionIcon.SetActive(false);
		m_SoundOptionIcon.SetActive(false);
		m_TileOptionIcon.SetActive(false);
		m_CatSoundOptionIcon.SetActive(false);
		m_CatTileOptionIcon.SetActive(false);
		if (GameController.sInstance.m_ItemList.Param[(int)item].InvolvedWithCatFalg && !GameController.sInstance.m_ItemList.Param[(int)item].SoundDecoPartsFalg && !GameController.sInstance.m_ItemList.Param[(int)item].TileDecoPartsFlag)
		{
			m_CatOptionIcon.SetActive(true);
		}
		else if (!GameController.sInstance.m_ItemList.Param[(int)item].InvolvedWithCatFalg && GameController.sInstance.m_ItemList.Param[(int)item].SoundDecoPartsFalg && !GameController.sInstance.m_ItemList.Param[(int)item].TileDecoPartsFlag)
		{
			m_SoundOptionIcon.SetActive(true);
		}
		else if (!GameController.sInstance.m_ItemList.Param[(int)item].InvolvedWithCatFalg && !GameController.sInstance.m_ItemList.Param[(int)item].SoundDecoPartsFalg && GameController.sInstance.m_ItemList.Param[(int)item].TileDecoPartsFlag)
		{
			m_TileOptionIcon.SetActive(true);
		}
		else if (GameController.sInstance.m_ItemList.Param[(int)item].InvolvedWithCatFalg && GameController.sInstance.m_ItemList.Param[(int)item].SoundDecoPartsFalg && !GameController.sInstance.m_ItemList.Param[(int)item].TileDecoPartsFlag)
		{
			m_CatSoundOptionIcon.SetActive(true);
		}
		else if (GameController.sInstance.m_ItemList.Param[(int)item].InvolvedWithCatFalg && !GameController.sInstance.m_ItemList.Param[(int)item].SoundDecoPartsFalg && GameController.sInstance.m_ItemList.Param[(int)item].TileDecoPartsFlag)
		{
			m_CatTileOptionIcon.SetActive(true);
		}
	}
}
