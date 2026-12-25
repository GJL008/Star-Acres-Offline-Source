using System.Collections.Generic;
using DynamicAtlas;
using UnityEngine;

public class ShopAkindo : ShopIconHelper
{
	public TextMeshHelper m_AkindoText;

	public TextMeshHelper m_PriceText;

	public TextMeshHelper m_NameText;

	public exSprite m_IconTexture;

	public GameObject m_BuyButton;

	public GameObject m_NotBuyButton;

	public TextMeshHelper m_BuyButtonText;

	public TextMeshHelper m_NotBuyButtonText;

	public exSprite m_PriceIcon;

	private int m_Price;

	private Mesh m_DynamicMesh;

	private Mesh m_StaticMesh;

	public TextMeshHelper m_OptionInvolvedWithCatText;

	public GameObject m_OptionInvolvedWithCat;

	public exSpriteBorder m_OptionInvolvedWithCatBg;

	public GameObject m_OptionSoundDecoParts;

	public exSpriteBorder m_OptionSoundDecoPartsBg;

	public GameObject m_OptionTileDecoParts;

	public exSpriteBorder m_OptionTileDecoPartsBg;

	public GameObject m_OptionFunassyiDecoparts;

	public exSpriteBorder m_OptionFunassyiDecopartsBg;

	public GameObject m_OptionGachapinDecoparts;

	public exSpriteBorder m_OptionGachapinDecopartsBg;

	public GameObject m_OptionMukkuDecoparts;

	public exSpriteBorder m_OptionMukkuDecopartsBg;

	public GameObject m_OptionPKidsDecoparts;

	public exSpriteBorder m_OptionPKidsDecopartsBg;

	[SerializeField]
	private Vector3 m_FirstOptionPosition;

	[SerializeField]
	private Vector3 m_FirstOptionDefaultPosition;

	[SerializeField]
	private Vector3 m_SecondOptionPosition;

	[SerializeField]
	private Vector3 m_SecondOptionDefaultPosition;

	[SerializeField]
	private Vector3 m_ThirdOptionPosition;

	[SerializeField]
	private Vector3 m_ThirdOptionDefaultPosition;

	[SerializeField]
	private float m_OptionBgDefaultHeight;

	[SerializeField]
	private float m_OptionBgHeight;

	[SerializeField]
	private exSprite[] m_ItemOptions;

	private Vector3[] m_ButtonPosition = new Vector3[2]
	{
		new Vector3(150f, -205f, -1f),
		new Vector3(0f, -205f, -1f)
	};

	private Vector3[] m_ExtendShopIconPosition = new Vector3[4]
	{
		new Vector3(-255f, 85f, -1f),
		new Vector3(-255f, 85f, -1f),
		new Vector3(-255f, 85f, -1f),
		new Vector3(-255f, 85f, -1f)
	};

	private Vector3[] m_ExtendShopIconScale = new Vector3[4]
	{
		new Vector3(0.75f, 0.75f, 1f),
		new Vector3(0.65f, 0.65f, 1f),
		new Vector3(0.65f, 0.65f, 1f),
		new Vector3(0.6f, 0.6f, 1f)
	};

	private Vector3[] m_ShopBgPosition = new Vector3[4]
	{
		new Vector3(50f, -75f, 1f),
		new Vector3(50f, -75f, 1f),
		new Vector3(50f, -75f, 1f),
		new Vector3(50f, -75f, 1f)
	};

	private Vector3[] m_PricePosition = new Vector3[8]
	{
		new Vector3(60f, -20f, -1f),
		new Vector3(60f, -20f, -1f),
		new Vector3(60f, -20f, -1f),
		new Vector3(60f, -20f, -1f),
		new Vector3(60f, -20f, -1f),
		new Vector3(60f, -20f, -1f),
		new Vector3(60f, -20f, -1f),
		new Vector3(60f, -20f, -1f)
	};

	public ExtendShopIconManager m_ExtendShopIcon;

	public Color BLACK = Color.white;

	public Color BROWN = Color.white;

	public Color RED = Color.white;

	public Color BLUE = Color.white;

	public Color YELLOW = Color.white;

	public TextMeshHelper m_CopyRightText;

	public List<GameObject> m_OptionList;

	public List<exSpriteBorder> m_OptionBgList;

	private void Start()
	{
	}

	public void SetUI(ItemList item, AkindoShopType type)
	{
		m_IconTexture.transform.localPosition = new Vector3(-120f, -20f, -1f);
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		if (type == AkindoShopType.Purchase)
		{
			if (itemList.Param[(int)item].IsSiloItem)
			{
				m_AkindoText.SetTextByKeyString("AKINDO_LOST_PURCHASE_TEXT", true, string.Empty);
			}
			else
			{
				m_AkindoText.SetTextByKeyString("AKINDO_PURCHASE_TEXT", true, string.Empty);
			}
			m_NotBuyButtonText.SetTextByKeyString("SHOP_NOTBUY", true, string.Empty);
			m_BuyButtonText.SetTextByKeyString("SHOP_BUY", true, string.Empty);
			m_BuyButton.SetActive(true);
			m_BuyButton.transform.localPosition = m_ButtonPosition[(int)type];
			m_NotBuyButton.SetActive(true);
			m_PriceIcon.gameObject.SetActive(true);
			m_PriceText.gameObject.SetActive(true);
			int coinPrice = GameController.GetCoinPrice(item);
			int rubyPrice = GameController.GetRubyPrice(item);
			int eventId = GameController.GetEventId(item);
			int eventCurrencyPrice = GameController.GetEventCurrencyPrice(item);
			if (eventId > 0)
			{
				m_Price = eventCurrencyPrice;
				switch (eventId)
				{
				case 1:
					SpriteUtility.SetSpriteFromName(m_PriceIcon, "IconAtlasSnoopyCoin");
					break;
				case 2:
					m_PriceIcon.CancelLoad();
					SpriteUtility.SetSpriteFromName(m_PriceIcon, "Item1908");
					m_PriceIcon.LoadDynamicSprite();
					DynamicSpriteManager.NotifyBlitComplete(m_PriceIcon, "Item1908");
					break;
				case 3:
					m_PriceIcon.CancelLoad();
					SpriteUtility.SetSpriteFromName(m_PriceIcon, "Item2213");
					m_PriceIcon.LoadDynamicSprite();
					DynamicSpriteManager.NotifyBlitComplete(m_PriceIcon, "Item2213");
					break;
				}
				m_PriceIcon.scale = new Vector2(0.6f, 0.6f);
			}
			else if (coinPrice == -1)
			{
				m_Price = rubyPrice;
				SpriteUtility.SetSpriteFromName(m_PriceIcon, "IconAtlasRuby");
				m_PriceIcon.scale = new Vector2(1f, 1f);
			}
			else
			{
				m_Price = coinPrice;
				SpriteUtility.SetSpriteFromName(m_PriceIcon, "IconAtlasCoin");
				m_PriceIcon.scale = new Vector2(1f, 1f);
			}
			m_PriceText.SetText(m_Price.ToString());
			m_NameText.SetTextByKeyString(itemList.Param[(int)item].ObjectName.ToString(), true, string.Empty);
			m_NameText.transform.localPosition = new Vector3(0f, 115f, -2f);
			ItemList item2 = item;
			switch (item)
			{
			case ItemList.AX10:
				item2 = ItemList.AX;
				break;
			case ItemList.PICKAX10:
				item2 = ItemList.PICKAX;
				break;
			}
			m_IconTexture.dynamicAtlasAutoLoad = false;
			m_IconTexture.loadAsync = true;
			m_IconTexture.CancelLoad();
			SpriteUtility.SetItemSprite(m_IconTexture, item2);
			m_IconTexture.color = Color.white;
			GameController.ColorVariationDeco(item, m_IconTexture);
			m_IconTexture.LoadDynamicSprite(ResourceLoader.PRIORITY.MAX);
			m_IconTexture.SetDynamicSpritePriority(ResourceLoader.PRIORITY.MAX);
			m_IconTexture.GetComponent<Renderer>().enabled = false;
			m_IconTexture.enabled = false;
			if (m_IconTexture.atlas != null)
			{
				if (m_DynamicMesh == null)
				{
					m_DynamicMesh = new Mesh();
				}
				m_IconTexture.meshFilter.mesh = m_DynamicMesh;
			}
			float num = 0f;
			float num2 = 0f;
			num = ((!(m_IconTexture.width - m_IconTexture.height < 0f)) ? m_IconTexture.width : m_IconTexture.height);
			num2 = 180f / num;
			m_IconTexture.scale = new Vector2(num2, num2);
			switch (item)
			{
			case ItemList.REDLEAVESPOND:
				m_IconTexture.scale = new Vector2(0.8f, 0.8f);
				break;
			case ItemList.FOOTBALLBLUE:
			case ItemList.FOOTBALLYELLOW:
				m_IconTexture.scale = new Vector2(1.3f, 1.3f);
				break;
			case ItemList.ROCKSTARDECO:
			case ItemList.HOSSHI:
				m_IconTexture.scale = new Vector2(1.2f, 1.2f);
				break;
			case ItemList.PUBCHAIR:
				m_IconTexture.scale = new Vector2(1.4f, 1.4f);
				break;
			case ItemList.ILLUMINATIONCHRISTMASTREE:
				m_IconTexture.scale = new Vector2(1.5f, 1.5f);
				break;
			case ItemList.CHRISTMASPRESENTBOX:
				m_IconTexture.scale = new Vector2(1.7f, 1.7f);
				break;
			case ItemList.BIGROCKSTARDECO:
			case ItemList.WEDDINGCHAIRBACK:
				m_IconTexture.scale = new Vector2(1.8f, 1.8f);
				break;
			case ItemList.BIGPOND:
			case ItemList.TURRET:
			case ItemList.CINDERELLACASTLE:
				m_IconTexture.scale = new Vector2(2.2f, 2.2f);
				break;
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
			case ItemList.SALARDEUYUNI:
				m_IconTexture.scale = new Vector2(2f, 2f);
				break;
			case ItemList.HINADOLL:
				m_IconTexture.scale = new Vector2(-1.6f, 1.6f);
				break;
			case ItemList.SCHOOLPIPECHAIRBACK:
				m_IconTexture.scale = new Vector2(2f, 2f);
				break;
			}
			m_ExtendShopIcon.gameObject.SetActive(false);
			ItemIconOptionCheck(m_ItemOptions, m_IconTexture, item, this);
			m_IconTexture.GetComponent<Renderer>().enabled = false;
			for (int i = 0; i < m_ItemOptions.Length; i++)
			{
				m_ItemOptions[i].CancelLoad();
				if (m_ItemOptions[i].gameObject.activeInHierarchy)
				{
					m_ItemOptions[i].LoadDynamicSprite(ResourceLoader.PRIORITY.MAX);
					m_ItemOptions[i].SetDynamicSpritePriority(ResourceLoader.PRIORITY.MAX);
					m_ItemOptions[i].enabled = false;
				}
			}
			switch (item)
			{
			case ItemList.NYANKO:
				m_Price = GameController.GetCoinPrice(item);
				m_PriceText.SetText(m_Price.ToString());
				m_AkindoText.SetTextByKeyString("AKINDO_PURCHASE_TEXT2", true, string.Empty);
				m_NotBuyButtonText.SetTextByKeyString("SHOP_NOTMOVE", true, string.Empty);
				m_BuyButtonText.SetTextByKeyString("SHOP_MOVE", true, string.Empty);
				m_NameText.SetTextByKeyString("SHOP_MOVE_NAME", true, string.Empty);
				break;
			case ItemList.EXTENDSHOP:
				m_ExtendShopIcon.gameObject.SetActive(true);
				m_Price = GameController.GetCoinPrice(item);
				m_PriceText.SetText(m_Price.ToString());
				m_AkindoText.SetTextByKeyString("AKINDO_EXTEND_SHOP_TEXT", true, string.Empty);
				m_NotBuyButtonText.SetTextByKeyString("SHOP_NOTEXTEND", true, string.Empty);
				m_BuyButtonText.SetTextByKeyString("SHOP_EXTEND", true, string.Empty);
				m_NameText.SetTextByKeyString("EXTENDTITLE", true, string.Empty);
				m_ExtendShopIcon.UISet();
				break;
			default:
				if ((itemList.Param[(int)item].ShopType == ShopType.DECORATION || itemList.Param[(int)item].ShopType == ShopType.SEASON || itemList.Param[(int)item].ShopType == ShopType.NONSEASON || itemList.Param[(int)item].ObjectName == ItemList.FIELD || itemList.Param[(int)item].ObjectName == ItemList.FLOWERBED) && PlayerController.InBox(itemList.Param[(int)item].ObjectName))
				{
					m_IconTexture.transform.localPosition = new Vector3(0f, -20f, -1f);
					m_PriceIcon.gameObject.SetActive(false);
					m_AkindoText.SetTextByKeyString("AKINDO_REPOSIT", true, string.Empty);
					m_NotBuyButtonText.SetTextByKeyString("SHOP_NOTPUT", true, string.Empty);
					m_BuyButtonText.SetTextByKeyString("SHOP_PUT", true, string.Empty);
				}
				break;
			}
		}
		else
		{
			m_AkindoText.SetTextByKeyString("AKINDO_LOST_PRESENT_TEXT", true, string.Empty);
			m_BuyButtonText.SetTextByKeyString("SHOP_GET", true, string.Empty);
			m_BuyButton.SetActive(true);
			m_BuyButton.transform.localPosition = m_ButtonPosition[(int)type];
			m_NotBuyButton.SetActive(false);
			m_PriceText.gameObject.SetActive(true);
			m_Price = GameController.GetCoinPrice(item);
			m_PriceText.SetText(m_Price.ToString());
			m_NameText.SetTextByKeyString(itemList.Param[(int)item].ObjectName.ToString(), true, string.Empty);
			m_NameText.transform.localPosition = new Vector3(0f, 115f, -2f);
			m_IconTexture.dynamicAtlasAutoLoad = false;
			m_IconTexture.loadAsync = true;
			m_IconTexture.gameObject.SetActive(true);
			m_IconTexture.color = Color.white;
			SpriteUtility.SetSpriteFromName(m_PriceIcon, "IconAtlasCoin");
			m_PriceIcon.scale = new Vector2(1f, 1f);
			m_ExtendShopIcon.gameObject.SetActive(false);
			m_IconTexture.CancelLoad();
			SpriteUtility.SetItemSprite(m_IconTexture, item);
			m_IconTexture.LoadDynamicSprite(ResourceLoader.PRIORITY.MAX);
			m_IconTexture.SetDynamicSpritePriority(ResourceLoader.PRIORITY.MAX);
			m_IconTexture.GetComponent<Renderer>().enabled = false;
			m_IconTexture.enabled = false;
			if (m_IconTexture.atlas != null)
			{
				if (m_DynamicMesh == null)
				{
					m_DynamicMesh = new Mesh();
				}
				m_IconTexture.meshFilter.mesh = m_DynamicMesh;
			}
			float num3 = 0f;
			float num4 = 0f;
			num3 = ((!(m_IconTexture.width - m_IconTexture.height < 0f)) ? m_IconTexture.width : m_IconTexture.height);
			num4 = 180f / num3;
			m_IconTexture.scale = new Vector2(num4, num4);
			ItemIconOptionCheck(m_ItemOptions, m_IconTexture, item, this);
			for (int j = 0; j < m_ItemOptions.Length; j++)
			{
				m_ItemOptions[j].CancelLoad();
				if (m_ItemOptions[j].gameObject.activeInHierarchy)
				{
					m_ItemOptions[j].LoadDynamicSprite(ResourceLoader.PRIORITY.MAX);
					m_ItemOptions[j].SetDynamicSpritePriority(ResourceLoader.PRIORITY.MAX);
					m_ItemOptions[j].enabled = false;
				}
			}
		}
		int length = m_Price.ToString().Length;
		switch (length)
		{
		case 1:
			m_PriceIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 2:
			m_PriceIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 3:
			m_PriceIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 4:
			m_PriceIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 5:
			m_PriceIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 6:
			m_PriceIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 7:
			m_PriceIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		case 8:
			m_PriceIcon.transform.localPosition = m_PricePosition[length - 1];
			break;
		}
		OptionCheck(item);
		switch (itemList.Param[(int)item].CopyRightType)
		{
		case CopyRightType.SNOOPY:
			m_CopyRightText.gameObject.SetActive(true);
			m_CopyRightText.SetTextByKeyString("COPYRIGHT_PEANUTS", true, string.Empty);
			m_AkindoText.SetText(string.Format(GameString.GetString("AKINDO_PURCHASE_TEXT3"), EventController.SNOOPY_DECOPARTS_END_DATE));
			break;
		case CopyRightType.FUNASSYI:
			m_CopyRightText.gameObject.SetActive(true);
			m_CopyRightText.SetTextByKeyString("COPYRIGHT_FUNASSYI", true, string.Empty);
			m_AkindoText.SetTextByKeyString("AKINDO_PURCHASE_TEXT4", true, string.Empty);
			break;
		case CopyRightType.PKIDS:
			m_CopyRightText.gameObject.SetActive(true);
			m_CopyRightText.SetTextByKeyString("COPYRIGHT_PKIDS", true, string.Empty);
			m_AkindoText.SetTextByKeyString("AKINDO_PURCHASE_TEXT4", true, string.Empty);
			break;
		default:
			m_CopyRightText.gameObject.SetActive(false);
			break;
		}
	}

	public void OptionCheck(ItemList item)
	{
		ResetOptionParam();
		if (GameController.sInstance.m_ItemList.Param[(int)item].InvolvedWithCatFalg)
		{
			m_OptionInvolvedWithCat.SetActive(true);
			m_OptionInvolvedWithCatText.SetTextByKeyString("SHOPADDCATTEXT", true, string.Empty);
			m_OptionList.Add(m_OptionInvolvedWithCat);
			m_OptionBgList.Add(m_OptionInvolvedWithCatBg);
		}
		if (GameController.sInstance.m_ItemList.Param[(int)item].SoundDecoPartsFalg)
		{
			m_OptionSoundDecoParts.SetActive(true);
			m_OptionList.Add(m_OptionSoundDecoParts);
			m_OptionBgList.Add(m_OptionSoundDecoPartsBg);
		}
		if (GameController.sInstance.m_ItemList.Param[(int)item].TileDecoPartsFlag)
		{
			m_OptionTileDecoParts.SetActive(true);
			m_OptionList.Add(m_OptionTileDecoParts);
			m_OptionBgList.Add(m_OptionTileDecoPartsBg);
		}
	}

	public void ResetOptionParam()
	{
		if (m_OptionList.Count != 0)
		{
			m_OptionList.Clear();
		}
		if (m_OptionBgList.Count != 0)
		{
			m_OptionBgList.Clear();
		}
		m_OptionInvolvedWithCat.transform.localPosition = m_SecondOptionDefaultPosition;
		m_OptionInvolvedWithCatBg.height = m_OptionBgDefaultHeight;
		m_OptionInvolvedWithCat.SetActive(false);
		m_OptionSoundDecoParts.transform.localPosition = m_FirstOptionDefaultPosition;
		m_OptionSoundDecoPartsBg.height = m_OptionBgDefaultHeight;
		m_OptionSoundDecoParts.SetActive(false);
		m_OptionTileDecoParts.transform.localPosition = m_FirstOptionDefaultPosition;
		m_OptionTileDecoPartsBg.height = m_OptionBgDefaultHeight;
		m_OptionTileDecoParts.SetActive(false);
		m_OptionFunassyiDecoparts.transform.localPosition = m_FirstOptionDefaultPosition;
		m_OptionFunassyiDecopartsBg.height = m_OptionBgDefaultHeight;
		m_OptionFunassyiDecoparts.SetActive(false);
		m_OptionGachapinDecoparts.transform.localPosition = m_FirstOptionDefaultPosition;
		m_OptionGachapinDecopartsBg.height = m_OptionBgDefaultHeight;
		m_OptionGachapinDecoparts.SetActive(false);
		m_OptionMukkuDecoparts.transform.localPosition = m_FirstOptionDefaultPosition;
		m_OptionMukkuDecopartsBg.height = m_OptionBgDefaultHeight;
		m_OptionMukkuDecoparts.SetActive(false);
		m_OptionPKidsDecoparts.transform.localPosition = m_FirstOptionDefaultPosition;
		m_OptionPKidsDecopartsBg.height = m_OptionBgDefaultHeight;
		m_OptionPKidsDecoparts.SetActive(false);
	}

	private void LateUpdate()
	{
		if (m_PriceIcon != null && m_PriceIcon.meshFilter.mesh == null)
		{
			m_PriceIcon.meshFilter.mesh = new Mesh();
		}
		if (m_IconTexture != null)
		{
			if (m_IconTexture.IsLoadComplete() && DynamicSpriteManager.NotifyBlitComplete(m_IconTexture))
			{
				if (m_IconTexture.GetComponent<Renderer>().enabled)
				{
					m_IconTexture.enabled = true;
				}
				m_IconTexture.GetComponent<Renderer>().enabled = true;
				m_IconTexture.OnPreRender();
			}
			if (m_IconTexture.atlas != null && !m_IconTexture.atlas.dynamic)
			{
				m_IconTexture.enabled = true;
				m_IconTexture.Commit();
				m_IconTexture.OnPreRender();
			}
		}
		if (m_ItemOptions == null)
		{
			return;
		}
		for (int i = 0; i < m_ItemOptions.Length; i++)
		{
			if (m_ItemOptions[i].gameObject.activeInHierarchy && m_ItemOptions[i].IsLoadComplete())
			{
				DynamicSpriteManager.NotifyBlitComplete(m_ItemOptions[i]);
				m_ItemOptions[i].enabled = true;
			}
		}
	}
}
