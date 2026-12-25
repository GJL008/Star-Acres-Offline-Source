using System;
using System.Collections.Generic;
using DynamicAtlas;
using UnityEngine;

public class CautionDialog : DialogBase
{
	public enum CautionType
	{
		NONE = -1,
		EMPTY_CROPS = 0,
		EMPTY_CATS_BUY = 1,
		EMPTY_CATS_WAIT = 2,
		EMPTY_MULTI_CATS_BUY = 3,
		EMPTY_MULTI_CATS_WAIT = 4,
		SHORTAGE_ORDER_ITEM = 5,
		EMPTY_ANIMAL_HOUSE = 6,
		SHORTAGE_MONEY = 7,
		SHORTAGE_RUBY = 8,
		SHORTAGE_FACILITY_ITEM = 9,
		FULL_FACILITY = 10,
		SHORTAGE_TOOL = 11,
		EMPTY_BAIT = 12,
		BROKEN_ROD = 13,
		EXIST_REPAIR_ROD = 14,
		HINT_BUYABLE_ROD = 15,
		HINT_EQUIPABLE_ROD = 16,
		HINT_LOSE_FISHING = 17,
		EMPTY_FLOWER_SEED = 18,
		SHORTAGE_EVENT_CURRENCY = 19,
		EMPTY_EXPLORER_SCOOP = 20,
		SHORTAGE_BOAT_FACILITY_ITEM = 21,
		BOAT_IS_SAILING = 22
	}

	private enum CurrencyType
	{
		NONE = -1,
		RUBY = 0,
		MONEY = 1
	}

	private enum ItemType
	{
		NONE = -1,
		CROPS = 0,
		EGG = 1,
		MILK = 2,
		HONEY = 3,
		PORK = 4,
		BANANA = 5,
		APPLE = 6,
		CACAO = 7,
		FOOD = 8,
		COCONUT = 9
	}

	private Dictionary<string, int> m_DataList;

	private Action m_Callback;

	private Vector3 m_IconDefaultPosition = new Vector3(0f, 5f, -1f);

	private Vector3 m_IconLeftPosition = new Vector3(-110f, 5f, -1f);

	public ShutterParentManager m_Shutter;

	public Transform m_InformationMain;

	private ItemList m_TargetItem;

	public ItemIconSprite m_TargetItemSprite;

	public TextMeshHelper m_TargetItemCount;

	public exSpriteBorder m_TargetItemCounterBorder;

	public TextMeshHelper m_CautionText;

	public TextMeshHelper m_HintText;

	public exSprite m_HintSprite;

	public GameObject m_HintIcon;

	private CautionType m_CautionType;

	public exAtlas m_MainAtlas;

	public exAtlas m_UIAtlas;

	public Transform m_FacilityMaterialItems;

	public GameObject m_UseRubyButton;

	public GameObject m_AddRubyButton;

	public TextMeshHelper m_RubyCountFont;

	private int m_RubyCount;

	private int m_AddSiloCount = 50;

	private int m_AddBarnCount = 50;

	private Vector2 m_DefaultHintSpriteSize = new Vector2(2f, 2f);

	public override bool IsPanelStackEnable
	{
		get
		{
			return false;
		}
	}

	protected override void StartOpen()
	{
		m_Shutter = UIController.sInstance.m_ShutterParent.GetComponent<ShutterParentManager>();
		if (!ProcessingFacilityUI2.isActive())
		{
			m_Shutter.AutoClose(true);
		}
		foreach (Transform facilityMaterialItem in m_FacilityMaterialItems)
		{
			ItemIconSprite component = facilityMaterialItem.GetComponent<ItemIconSprite>();
			if (component != null)
			{
				component.GetComponent<Renderer>().enabled = false;
			}
		}
		if (m_TargetItemSprite != null)
		{
			m_TargetItemSprite.GetComponent<Renderer>().enabled = false;
		}
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
	}

	protected override void Opened()
	{
		CheckTouch();
	}

	protected override void StartClose()
	{
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		m_FacilityMaterialItems.gameObject.SetActive(false);
		if (!ProcessingFacilityUI2.isActive())
		{
			m_Shutter.SetSlideParam(true);
		}
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			if (m_CautionType == CautionType.EMPTY_BAIT && !TutorialController.IsTutorialEnd("FishingLostBait"))
			{
				Tutorial_FishingLostBait.OnCloseCaution();
			}
			if (m_CautionType == CautionType.BROKEN_ROD && !TutorialController.IsTutorialEnd("FishingRepairRod"))
			{
				Tutorial_FishingRepairRod.OnCloseCaution();
			}
			m_CautionType = CautionType.NONE;
			if (m_Callback != null)
			{
				m_Callback();
				m_Callback = null;
			}
			TouchController.sInstance.ResetUITouchFlags();
			UIController.CloseDialog(base.name);
			break;
		case "RubyButton":
			Native.TrackPageView("/Caution/" + m_CautionType);
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/Caution/" + m_CautionType, null) + "]");
			m_FacilityMaterialItems.gameObject.SetActive(false);
			if (!ProcessingFacilityUI2.isActive())
			{
				m_Shutter.SetSlideParam(true);
			}
			switch (m_CautionType)
			{
			case CautionType.SHORTAGE_ORDER_ITEM:
			{
				exSprite[] shopItemSprite = UIController.GetDialog<ShopOrderDialog>("DialogShopOrder").m_ShopItemSprite;
				foreach (exSprite exSprite2 in shopItemSprite)
				{
					OrderUserItem component = exSprite2.GetComponent<OrderUserItem>();
					if (component != null && m_TargetItem == component.m_Item)
					{
						UIController.OpenUseRubyDialog(m_RubyCount, component.gameObject, "shortage");
						UIController.CloseDialog(base.name);
						break;
					}
				}
				break;
			}
			case CautionType.SHORTAGE_TOOL:
				if (m_TargetItem == ItemList.AX)
				{
					UIController.OpenUseRubyDialog(m_RubyCount, null, "ShortageAx");
				}
				else if (m_TargetItem == ItemList.PICKAX)
				{
					UIController.OpenUseRubyDialog(m_RubyCount, null, "ShortagePickAx");
				}
				UIController.CloseDialog(base.name);
				break;
			case CautionType.EMPTY_EXPLORER_SCOOP:
				if (m_TargetItem == ItemList.EXPLORERSCOOP)
				{
					UIController.OpenUseRubyDialog(m_RubyCount, null, "ShortageScoop");
				}
				else if (m_TargetItem == ItemList.EXPLORERSCOOPGOOD)
				{
					UIController.OpenUseRubyDialog(m_RubyCount, null, "ShortageScoopGood");
				}
				else if (m_TargetItem == ItemList.EXPLORERSCOOPBEST)
				{
					UIController.OpenUseRubyDialog(m_RubyCount, null, "ShortageScoopBest");
				}
				UIController.CloseDialog(base.name);
				break;
			case CautionType.SHORTAGE_FACILITY_ITEM:
				UIController.OpenUseRubyDialog(m_RubyCount, ProcessingFacilityUI2.sInstance.gameObject, "shortage");
				UIController.CloseDialog(base.name);
				break;
			case CautionType.SHORTAGE_BOAT_FACILITY_ITEM:
				UIController.OpenUseRubyDialog(m_RubyCount, FisheryManager.sInstance.gameObject, "shortageRepair");
				UIController.CloseDialog(base.name);
				break;
			}
			break;
		case "AddRuby":
			UIController.OpenDialog("DialogAddRuby");
			UIController.CloseDialog(base.name);
			break;
		}
	}

	private void SetHintSprite(exSprite sprite, string name)
	{
		SpriteUtility.SpriteInfo spriteInfo = SpriteUtility.SearchAtlas(name);
		if (spriteInfo != null)
		{
			sprite.CancelLoad();
			SpriteUtility.SetSpriteFromName(sprite, name);
			sprite.LoadDynamicSprite();
		}
		else
		{
			sprite.SetSprite(m_UIAtlas, m_UIAtlas.GetGUIDByName(name));
		}
	}

	private void FixedUpdate()
	{
		if (m_HintSprite.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_HintSprite);
		}
	}

	public void SetDialogType(CautionType type, Dictionary<string, int> data = null, Action callback = null)
	{
		string text = string.Empty;
		if (data != null && data.Count > 0)
		{
			foreach (KeyValuePair<string, int> datum in data)
			{
				text = ((data.Count <= 1) ? (text + string.Format("{0}:{1}", datum.Key, datum.Value)) : (text + string.Format("{0}:{1}/", datum.Key, datum.Value)));
			}
		}
		WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(5, (int)type, 0, text, null) + "]");
		m_CautionType = type;
		m_DataList = data;
		m_Callback = callback;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		int num = 0;
		foreach (Transform item in m_InformationMain)
		{
			item.gameObject.SetActive(false);
		}
		m_UseRubyButton.SetActive(false);
		m_AddRubyButton.SetActive(false);
		m_RubyCount = 1;
		m_HintSprite.gameObject.SetActive(true);
		m_HintText.gameObject.SetActive(true);
		m_HintIcon.gameObject.SetActive(true);
		m_HintText.GetComponent<TextMesh>().lineSpacing = 0.8f;
		m_HintText.transform.localPosition = new Vector3(-280f, 0f, -0.1f);
		switch (type)
		{
		case CautionType.EMPTY_CATS_BUY:
			SetTargetItem(true, ItemList.NYANKO, -1);
			m_CautionText.SetTextByKeyString("CAUTION2", true, string.Empty);
			m_HintText.SetTextByKeyString("HINT5", true, string.Empty);
			m_HintSprite.scale = m_DefaultHintSpriteSize;
			SetHintSprite(m_HintSprite, "COMMON_SHOP");
			break;
		case CautionType.EMPTY_CATS_WAIT:
			SetTargetItem(true, ItemList.NYANKO, -1);
			m_CautionText.SetTextByKeyString("CAUTION2", true, string.Empty);
			m_HintText.SetTextByKeyString("HINT4", true, string.Empty);
			m_HintSprite.scale = m_DefaultHintSpriteSize;
			SetHintSprite(m_HintSprite, "COMMON_TIME");
			break;
		case CautionType.EMPTY_MULTI_CATS_BUY:
			if (data != null)
			{
				SetTargetItem(true, ItemList.NYANKO, data["CatCount"]);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION8"), new string[1] { data["CatCount"].ToString() });
				m_HintText.SetTextByKeyString("HINT5", true, string.Empty);
				m_HintSprite.scale = m_DefaultHintSpriteSize;
				SetHintSprite(m_HintSprite, "COMMON_SHOP");
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.EMPTY_MULTI_CATS_WAIT:
			if (data != null)
			{
				SetTargetItem(true, ItemList.NYANKO, data["CatCount"]);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION8"), new string[1] { data["CatCount"].ToString() });
				m_HintText.SetTextByKeyString("HINT4", true, string.Empty);
				m_HintSprite.scale = m_DefaultHintSpriteSize;
				SetHintSprite(m_HintSprite, "COMMON_TIME");
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.EMPTY_CROPS:
			if (data != null)
			{
				ItemList objectName9 = itemList.Param[data["ItemId"]].ObjectName;
				SetTargetItem(true, objectName9);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION0"), new string[1] { objectName9.ToString() });
				int fieldItemCount = GameController.GetFieldItemCount(objectName9);
				if (fieldItemCount > 0)
				{
					SetFormatText(m_HintText, GameString.GetString("HINT12"), new string[1] { objectName9.ToString() });
					m_HintSprite.scale = m_DefaultHintSpriteSize;
					SetHintSprite(m_HintSprite, "COMMON_TIME");
				}
				else
				{
					m_HintText.SetTextByKeyString("HINT1", true, string.Empty);
					m_HintSprite.scale = m_DefaultHintSpriteSize;
					SetHintSprite(m_HintSprite, "COMMON_SHOP");
				}
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.EMPTY_FLOWER_SEED:
			if (data != null)
			{
				ItemList objectName15 = itemList.Param[data["ItemId"]].ObjectName;
				SetTargetItem(true, objectName15);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION14"), new string[1] { objectName15.ToString() });
				SetFormatText(m_HintText, GameString.GetString("HINT_FLOWER"), new string[1] { objectName15.ToString() });
				m_HintSprite.gameObject.SetActive(false);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.EMPTY_EXPLORER_SCOOP:
			if (data != null)
			{
				m_TargetItem = itemList.Param[data["ItemId"]].ObjectName;
				SetTargetItem(true, m_TargetItem);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION14"), new string[1] { m_TargetItem.ToString() });
				SetFormatText(m_HintText, GameString.GetString("HINT_EXPLORERTOOL"), new string[1] { m_TargetItem.ToString() });
				m_HintSprite.gameObject.SetActive(false);
				m_RubyCount = GameController.GetRubyPrice((ItemList)data["ItemId"]);
				m_RubyCountFont.SetText(m_RubyCount.ToString());
				m_UseRubyButton.SetActive(true);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.SHORTAGE_BOAT_FACILITY_ITEM:
			if (data != null)
			{
				SetTargetItem(false);
				m_FacilityMaterialItems.gameObject.SetActive(true);
				Vector3[] array2 = new Vector3[3]
				{
					new Vector3(-250f, 130f, -1f),
					new Vector3(-85f, 130f, -1f),
					new Vector3(85f, 130f, -1f)
				};
				switch (data.Count / 2)
				{
				case 1:
					array2[0] = new Vector3(0f, 130f, -1f);
					break;
				case 2:
					array2[0] = new Vector3(-85f, 130f, -1f);
					array2[1] = new Vector3(85f, 130f, -1f);
					break;
				case 3:
					array2[0] = new Vector3(-120f, 130f, -1f);
					array2[1] = new Vector3(0f, 130f, -1f);
					array2[2] = new Vector3(120f, 130f, -1f);
					break;
				}
				int num6 = 0;
				string text3 = string.Empty;
				foreach (Transform facilityMaterialItem in m_FacilityMaterialItems)
				{
					if (data.ContainsKey(facilityMaterialItem.name))
					{
						ItemList objectName19 = itemList.Param[data[facilityMaterialItem.name]].ObjectName;
						facilityMaterialItem.GetComponent<ItemIconSprite>().SetSprite(objectName19);
						facilityMaterialItem.localPosition = array2[num6];
						facilityMaterialItem.gameObject.SetActive(true);
						text3 = text3 + GetShortageItemHintText(objectName19, true) + "\n";
						num6++;
						if (data.ContainsKey("ShortageCount" + facilityMaterialItem.name))
						{
							TextMeshHelper component2 = facilityMaterialItem.Find("CounterBorder/CounterText").GetComponent<TextMeshHelper>();
							component2.SetText(data["ShortageCount" + facilityMaterialItem.name].ToString());
						}
					}
					else
					{
						facilityMaterialItem.gameObject.SetActive(false);
					}
				}
				if (num6 == 4)
				{
					m_HintText.GetComponent<TextMesh>().lineSpacing = 0.6f;
					m_HintText.transform.localPosition = new Vector3(-280f, 5f, -0.1f);
				}
				else
				{
					m_HintText.GetComponent<TextMesh>().lineSpacing = 0.8f;
				}
				text3 = text3.Remove(text3.LastIndexOf("\n"));
				m_CautionText.SetTextByKeyString("CAUTION7", true, string.Empty);
				m_HintText.SetText(text3);
				m_HintSprite.gameObject.SetActive(false);
				m_RubyCount = 0;
				ItemList usingBoat = FisheryController.sInstance.m_UsingBoat;
				if (itemList.Param[(int)usingBoat].AnyThingShopType == ShopType.NONE)
				{
					ItemList material_2 = itemList.Param[(int)usingBoat].Material_0;
					int num7 = 0;
					for (int j = 0; j < 3; j++)
					{
						ItemList num8;
						switch (j)
						{
						case 0:
							num8 = itemList.Param[(int)usingBoat].Material_0;
							break;
						case 1:
							num8 = itemList.Param[(int)usingBoat].Material_1;
							break;
						default:
							num8 = itemList.Param[(int)usingBoat].Material_2;
							break;
						}
						material_2 = num8;
						int num9;
						switch (j)
						{
						case 0:
							num9 = itemList.Param[(int)usingBoat].MaterialCount_0;
							break;
						case 1:
							num9 = itemList.Param[(int)usingBoat].MaterialCount_1;
							break;
						default:
							num9 = itemList.Param[(int)usingBoat].MaterialCount_2;
							break;
						}
						num7 = num9;
						if (material_2 != ItemList.NONE && PlayerController.GetItemCount(material_2) < num7)
						{
							m_RubyCount += GameController.GetRubyPrice(material_2) * (num7 - PlayerController.GetItemCount(material_2));
						}
					}
				}
				else if (itemList.Param[(int)usingBoat].AnyThingShopType == ShopType.FLOWER)
				{
					Dictionary<ItemList, int> dictionary2 = FlowerBedSettingsUtil.I.LoadLotFloristGoods(usingBoat);
					foreach (KeyValuePair<ItemList, int> item2 in dictionary2)
					{
						ItemList key2 = item2.Key;
						int value2 = item2.Value;
						if (key2 != ItemList.NONE && PlayerController.GetItemCount(key2) < value2)
						{
							m_RubyCount += GameController.GetRubyPrice(key2) * (value2 - PlayerController.GetItemCount(key2));
						}
					}
				}
				m_RubyCountFont.SetText(m_RubyCount.ToString());
				m_UseRubyButton.SetActive(m_RubyCount > 0);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.BOAT_IS_SAILING:
			if (data != null)
			{
				ItemList itemList3 = (ItemList)data["ItemId"];
				SetTargetItem(true, itemList3, -1);
				switch (itemList3)
				{
				case ItemList.FISHERYBOAT1:
					m_TargetItemSprite.SetScale(new Vector2(200f, 200f));
					break;
				case ItemList.FISHERYBOAT2:
					m_TargetItemSprite.SetScale(new Vector2(180f, 180f));
					break;
				}
				SetFormatText(m_CautionText, GameString.GetString("CAUTION16"), new string[1] { itemList3.ToString() });
				SetFormatText(m_HintText, GameString.GetString("HINT22"), new string[1] { itemList3.ToString() });
				m_HintSprite.gameObject.SetActive(false);
			}
			break;
		case CautionType.SHORTAGE_ORDER_ITEM:
			if (data != null)
			{
				m_TargetItem = itemList.Param[data["ItemId"]].ObjectName;
				m_TargetItemSprite.SetSprite(m_TargetItem);
				SetTargetItem(true, m_TargetItem);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION0"), new string[1] { m_TargetItem.ToString() });
				m_HintText.SetText(GetShortageItemHintText(m_TargetItem));
				switch (m_TargetItem)
				{
				case ItemList.BANANA:
				case ItemList.APPLE:
				case ItemList.CACAO:
				case ItemList.EGG:
				case ItemList.HONEY:
				case ItemList.MILK:
				case ItemList.PORK:
				case ItemList.COCONUT:
				case ItemList.PEAR:
					m_HintSprite.gameObject.SetActive(false);
					break;
				default:
					if (itemList.Param[(int)m_TargetItem].ShopType == ShopType.FISH)
					{
						bool flag = data["Sea"] == 1;
						ItemList itemList4 = (ItemList)data["SeaKind"];
						SetTargetItem(true, m_TargetItem, -1);
						m_HintSprite.gameObject.SetActive(true);
						ItemList bait = OrderUserItem.GetBait(m_TargetItem);
						if (flag)
						{
							SetFormatText(m_CautionText, GameString.GetString("HINT_FISH"), new string[2]
							{
								m_TargetItem.ToString(),
								itemList4.ToString()
							});
							m_HintSprite.scale = new Vector2(1f, 1f);
							SetHintSprite(m_HintSprite, "pelagickanban");
							string text4 = string.Format(GameString.GetString("HINT_BOAT"), GameString.GetString(itemList4.ToString()));
							m_HintText.SetText(text4);
						}
						else
						{
							SetFormatText(m_CautionText, GameString.GetString("HINT_FISH"), new string[2]
							{
								m_TargetItem.ToString(),
								bait.ToString()
							});
							m_HintSprite.scale = new Vector2(1.5f, 1.5f);
							string text5 = string.Format(GameString.GetString("HINT_LURE"), GameString.GetString("FISHBAITFACTORY"));
							m_HintText.SetText(text5);
							SetHintSprite(m_HintSprite, "Item0930");
							m_TargetItemSprite.SetSprite(bait);
						}
					}
					else if (itemList.Param[(int)m_TargetItem].ShopType == ShopType.CROP)
					{
						num = m_UIAtlas.GetIndexByName("COMMON_FIELD");
						m_HintSprite.gameObject.SetActive(false);
					}
					else if (itemList.Param[(int)m_TargetItem].ShopType == ShopType.FLOWER)
					{
						num = m_UIAtlas.GetIndexByName("COMMON_FIELD");
						m_HintSprite.gameObject.SetActive(false);
					}
					else if (itemList.Param[(int)m_TargetItem].FacilityId > -1)
					{
						int facilityId = itemList.Param[(int)m_TargetItem].FacilityId;
						GetFacilityInfoInFacilityId getFacilityInfoInFacilityId2 = new GetFacilityInfoInFacilityId(facilityId);
						ItemList itemList5 = getFacilityInfoInFacilityId2.GetItemList();
						m_HintSprite.gameObject.SetActive(false);
					}
					break;
				}
				int num10 = data["NeedCount"] - PlayerController.GetItemCount(m_TargetItem);
				m_RubyCount = num10 * GameController.GetRubyPrice((ItemList)data["ItemId"]);
				m_RubyCountFont.SetText(m_RubyCount.ToString());
				m_UseRubyButton.SetActive(m_RubyCount > 0);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.EMPTY_ANIMAL_HOUSE:
			if (data != null)
			{
				ItemList objectName16 = itemList.Param[data["HouseId"]].ObjectName;
				ItemList objectName17 = itemList.Param[data["AnimalId"]].ObjectName;
				SetTargetItem(true, objectName16, -1);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION1"), new string[1] { objectName16.ToString() });
				SetFormatText(m_HintText, GameString.GetString("HINT10"), new string[2]
				{
					objectName17.ToString(),
					objectName16.ToString()
				});
				m_HintSprite.scale = m_DefaultHintSpriteSize;
				SpriteUtility.SetItemSprite(m_HintSprite, objectName17);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.SHORTAGE_MONEY:
			if (data != null)
			{
				ItemList objectName13 = itemList.Param[34].ObjectName;
				SetTargetItem(true, objectName13, data["LostMoney"]);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION5"), new string[1] { data["LostMoney"].ToString() });
				m_HintText.SetTextByKeyString("HINT3", true, string.Empty);
				m_HintSprite.scale = m_DefaultHintSpriteSize;
				SetHintSprite(m_HintSprite, type.ToString());
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.SHORTAGE_RUBY:
			if (data != null)
			{
				m_HintSprite.gameObject.SetActive(false);
				m_HintText.gameObject.SetActive(false);
				m_HintIcon.gameObject.SetActive(false);
				m_AddRubyButton.SetActive(true);
				m_AddRubyButton.transform.Find("RubyText").GetComponent<TextMeshHelper>().SetTextByKeyString("RUBYSHOP", true, string.Empty);
				ItemList objectName6 = itemList.Param[33].ObjectName;
				SetTargetItem(true, objectName6, data["LostRuby"]);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION6"), new string[1] { data["LostRuby"].ToString() });
				m_HintText.SetTextByKeyString("HINT9", true, string.Empty);
				m_HintSprite.gameObject.SetActive(false);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.SHORTAGE_FACILITY_ITEM:
			if (data != null)
			{
				SetTargetItem(false);
				m_FacilityMaterialItems.gameObject.SetActive(true);
				Vector3[] array = new Vector3[4]
				{
					new Vector3(-250f, 130f, -1f),
					new Vector3(-85f, 130f, -1f),
					new Vector3(85f, 130f, -1f),
					new Vector3(250f, 130f, -1f)
				};
				switch (data.Count / 2)
				{
				case 1:
					array[0] = new Vector3(0f, 130f, -1f);
					break;
				case 2:
					array[0] = new Vector3(-85f, 130f, -1f);
					array[1] = new Vector3(85f, 130f, -1f);
					break;
				case 3:
					array[0] = new Vector3(-120f, 130f, -1f);
					array[1] = new Vector3(0f, 130f, -1f);
					array[2] = new Vector3(120f, 130f, -1f);
					break;
				}
				int num2 = 0;
				string text2 = string.Empty;
				foreach (Transform facilityMaterialItem2 in m_FacilityMaterialItems)
				{
					if (data.ContainsKey(facilityMaterialItem2.name))
					{
						ItemList objectName10 = itemList.Param[data[facilityMaterialItem2.name]].ObjectName;
						facilityMaterialItem2.GetComponent<ItemIconSprite>().SetSprite(objectName10);
						facilityMaterialItem2.localPosition = array[num2];
						facilityMaterialItem2.gameObject.SetActive(true);
						facilityMaterialItem2.GetComponent<Renderer>().enabled = false;
						text2 = text2 + GetShortageItemHintText(objectName10, true) + "\n";
						num2++;
						if (data.ContainsKey("ShortageCount" + facilityMaterialItem2.name))
						{
							TextMeshHelper component = facilityMaterialItem2.Find("CounterBorder/CounterText").GetComponent<TextMeshHelper>();
							component.SetText(data["ShortageCount" + facilityMaterialItem2.name].ToString());
						}
					}
					else
					{
						facilityMaterialItem2.gameObject.SetActive(false);
					}
				}
				if (num2 == 4)
				{
					m_HintText.GetComponent<TextMesh>().lineSpacing = 0.6f;
					m_HintText.transform.localPosition = new Vector3(-280f, 5f, -0.1f);
				}
				else
				{
					m_HintText.GetComponent<TextMesh>().lineSpacing = 0.8f;
				}
				text2 = text2.Remove(text2.LastIndexOf("\n"));
				m_CautionText.SetTextByKeyString("CAUTION7", true, string.Empty);
				m_HintText.SetText(text2);
				m_HintSprite.gameObject.SetActive(false);
				m_RubyCount = 0;
				ItemList targetItem = ProcessingFacilityUI2.sInstance.m_TargetItem;
				if (itemList.Param[(int)targetItem].AnyThingShopType == ShopType.NONE)
				{
					ItemList material_ = itemList.Param[(int)targetItem].Material_0;
					int num3 = 0;
					for (int i = 0; i < 4; i++)
					{
						ItemList num4;
						switch (i)
						{
						case 0:
							num4 = itemList.Param[(int)targetItem].Material_0;
							break;
						case 1:
							num4 = itemList.Param[(int)targetItem].Material_1;
							break;
						case 2:
							num4 = itemList.Param[(int)targetItem].Material_2;
							break;
						default:
							num4 = itemList.Param[(int)targetItem].Material_3;
							break;
						}
						material_ = num4;
						int num5;
						switch (i)
						{
						case 0:
							num5 = itemList.Param[(int)targetItem].MaterialCount_0;
							break;
						case 1:
							num5 = itemList.Param[(int)targetItem].MaterialCount_1;
							break;
						case 2:
							num5 = itemList.Param[(int)targetItem].MaterialCount_2;
							break;
						default:
							num5 = itemList.Param[(int)targetItem].MaterialCount_3;
							break;
						}
						num3 = num5;
						if (material_ != ItemList.NONE && PlayerController.GetItemCount(material_) < num3)
						{
							m_RubyCount += GameController.GetRubyPrice(material_) * (num3 - PlayerController.GetItemCount(material_));
						}
					}
				}
				else if (itemList.Param[(int)targetItem].AnyThingShopType == ShopType.FLOWER)
				{
					Dictionary<ItemList, int> dictionary = FlowerBedSettingsUtil.I.LoadLotFloristGoods(targetItem);
					foreach (KeyValuePair<ItemList, int> item3 in dictionary)
					{
						ItemList key = item3.Key;
						int value = item3.Value;
						if (key != ItemList.NONE && PlayerController.GetItemCount(key) < value)
						{
							m_RubyCount += GameController.GetRubyPrice(key) * (value - PlayerController.GetItemCount(key));
						}
					}
				}
				m_RubyCountFont.SetText(m_RubyCount.ToString());
				m_UseRubyButton.SetActive(m_RubyCount > 0);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.FULL_FACILITY:
			if (data != null)
			{
				int id = data["FacilityId"];
				GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(id);
				ItemList itemList2 = getFacilityInfoInFacilityId.GetItemList();
				SetTargetItem(true, itemList2, -1);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION3"), new string[1] { itemList2.ToString() });
				if (data["isFullExtend"] == 0)
				{
					m_HintText.SetTextByKeyString("HINT6", true, string.Empty);
					m_HintSprite.scale = m_DefaultHintSpriteSize;
					SetHintSprite(m_HintSprite, type.ToString());
				}
				else
				{
					m_HintText.SetTextByKeyString("HINT16", true, string.Empty);
					m_HintSprite.gameObject.SetActive(false);
				}
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.SHORTAGE_TOOL:
			if (data != null)
			{
				m_TargetItem = itemList.Param[data["ItemId"]].ObjectName;
				SetTargetItem(true, m_TargetItem);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION0"), new string[1] { m_TargetItem.ToString() });
				SetFormatText(m_HintText, GameString.GetString("HINT11"), new string[1] { m_TargetItem.ToString() });
				m_HintSprite.scale = m_DefaultHintSpriteSize;
				SetHintSprite(m_HintSprite, "SHORTAGE_MONEY");
				m_RubyCount = GameController.GetRubyPrice((ItemList)data["ItemId"]);
				m_RubyCountFont.SetText(m_RubyCount.ToString());
				m_UseRubyButton.SetActive(true);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.EMPTY_BAIT:
			if (data != null)
			{
				ItemList objectName18 = itemList.Param[data["ItemId"]].ObjectName;
				SetTargetItem(true, objectName18);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION10"), new string[1] { objectName18.ToString() });
				m_HintText.SetTextByKeyString("HINT18", true, string.Empty);
				m_HintSprite.scale = new Vector2(1.5f, 1.5f);
				SetHintSprite(m_HintSprite, "Item0930");
				m_HintSprite.gameObject.SetActive(true);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.BROKEN_ROD:
			if (data != null)
			{
				ItemList objectName14 = itemList.Param[data["ItemId"]].ObjectName;
				SetTargetItemByName(true, FishingController.GetRodParam(objectName14).BreakImageKey, -1);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION11"), new string[1] { objectName14.ToString() });
				m_HintText.SetTextByKeyString("HINT19", true, string.Empty);
				SpriteUtility.SpriteInfo spriteInfo2 = SpriteUtility.SearchAtlas("poleBox");
				if (spriteInfo2 != null)
				{
					m_HintSprite.scale = new Vector2(1f, 1f);
					SetHintSprite(m_HintSprite, "poleBox");
					m_HintSprite.gameObject.SetActive(true);
				}
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.EXIST_REPAIR_ROD:
			if (data != null)
			{
				ItemList objectName11 = itemList.Param[data["ItemId"]].ObjectName;
				ItemList objectName12 = itemList.Param[data["RepairingItemId"]].ObjectName;
				SetTargetItemByName(true, FishingController.GetRodParam(objectName11).BreakImageKey, -1);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION12"), new string[1] { objectName11.ToString() });
				SetFormatText(m_HintText, GameString.GetString("HINT20"), new string[1] { objectName12.ToString() });
				m_HintSprite.scale = m_DefaultHintSpriteSize;
				m_HintSprite.gameObject.SetActive(false);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.HINT_BUYABLE_ROD:
			if (data != null)
			{
				ItemList objectName7 = itemList.Param[data["ItemId"]].ObjectName;
				ItemList objectName8 = itemList.Param[data["FishId"]].ObjectName;
				SetTargetItem(true, objectName8, -1);
				m_TargetItemSprite.SetColor(Color.black);
				m_TargetItemSprite.SetScale(new Vector2(180f, 180f));
				SetFormatText(m_CautionText, GameString.GetString("HINT_ROD_TITLE"), new string[1] { objectName8.ToString() });
				m_HintText.SetTextByKeyString("HINT_ROD2_COMMENT", true, string.Empty);
				m_HintSprite.scale = m_DefaultHintSpriteSize;
				SetHintSprite(m_HintSprite, "COMMON_SHOP");
				m_HintSprite.gameObject.SetActive(true);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.HINT_EQUIPABLE_ROD:
			if (data != null)
			{
				ItemList objectName4 = itemList.Param[data["ItemId"]].ObjectName;
				ItemList objectName5 = itemList.Param[data["FishId"]].ObjectName;
				SetTargetItem(true, objectName5, -1);
				m_TargetItemSprite.SetColor(Color.black);
				m_TargetItemSprite.SetScale(new Vector2(180f, 180f));
				SetFormatText(m_CautionText, GameString.GetString("HINT_ROD_TITLE"), new string[1] { objectName5.ToString() });
				m_HintText.SetTextByKeyString("HINT_ROD1_COMMENT", true, string.Empty);
				SpriteUtility.SpriteInfo spriteInfo = SpriteUtility.SearchAtlas("poleBox");
				if (spriteInfo != null)
				{
					m_HintSprite.scale = new Vector2(1f, 1f);
					SetHintSprite(m_HintSprite, "poleBox");
					m_HintSprite.gameObject.SetActive(true);
				}
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.HINT_LOSE_FISHING:
			if (data != null)
			{
				ItemList objectName2 = itemList.Param[data["ItemId"]].ObjectName;
				ItemList objectName3 = itemList.Param[data["FishId"]].ObjectName;
				SetTargetItem(true, objectName3, -1);
				m_TargetItemSprite.SetColor(Color.black);
				m_TargetItemSprite.SetScale(new Vector2(180f, 180f));
				SetFormatText(m_CautionText, GameString.GetString("HINT_ROD_TITLE"), new string[1] { objectName3.ToString() });
				m_HintText.SetTextByKeyString("HINT_ROD3_COMMENT", true, string.Empty);
				m_HintSprite.gameObject.SetActive(false);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		case CautionType.SHORTAGE_EVENT_CURRENCY:
			if (data != null)
			{
				ItemList objectName = itemList.Param[1619].ObjectName;
				SetTargetItem(true, objectName, data["LostMoney"]);
				SetFormatText(m_CautionText, GameString.GetString("CAUTION17"), new string[1] { data["LostMoney"].ToString() });
				SetFormatText(m_HintText, GameString.GetString("HINT23"), new string[1] { objectName.ToString() });
				m_HintSprite.gameObject.SetActive(false);
			}
			else
			{
				Debug.LogError(string.Concat("[CautionType.", type, "] Dialog Data is not found!!"));
			}
			break;
		}
	}

	private void SetOrderItemInnerDialog(Transform dialog, int itemId)
	{
		ItemListParam itemListParam = GameController.sInstance.m_ItemList;
		ItemList itemList = itemListParam.Param[itemId].ObjectName;
		if (itemListParam.Param[itemId].ShopType == ShopType.FLOWER)
		{
			if (!(dialog.name == "FLOWERS"))
			{
				return;
			}
			dialog.gameObject.SetActive(true);
			foreach (Transform item in dialog)
			{
				if (item.name == "TargetItem")
				{
					exSprite component = item.GetComponent<exSprite>();
					SpriteUtility.SetItemSprite(component, (ItemList)itemId);
					item.Find("ItemName").GetComponent<TextMeshHelper>().SetTextByKeyString(itemList.ToString(), false, string.Empty);
				}
			}
			SetCautionText("<color='#fa4c65'>" + GameString.GetString(itemList.ToString()) + "</color>" + GameString.GetString("CAUTION14"));
			return;
		}
		if (itemListParam.Param[itemId].FacilityId <= -1 || !(dialog.name == "FOOD"))
		{
			return;
		}
		int facilityId = itemListParam.Param[itemId].FacilityId;
		dialog.gameObject.SetActive(true);
		foreach (Transform item2 in dialog)
		{
			exSprite component2 = item2.GetComponent<exSprite>();
			if (item2.name == "Facility")
			{
				GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(facilityId);
				ItemList itemList2 = getFacilityInfoInFacilityId.GetItemList();
				int index = (int)itemList2;
				component2.SetSprite(component2.atlas, index);
				string text = getFacilityInfoInFacilityId.GetName();
				item2.Find("ItemName").GetComponent<TextMeshHelper>().SetTextByKeyString(text, false, string.Empty);
				SetCautionText("<color='#fa4c65'>" + GameString.GetString(itemList.ToString()) + "</color>" + GameString.GetString("CAUTION11_1") + "<color='#fa4c65'>" + GameString.GetString(text) + "</color>" + GameString.GetString("CAUTION11_3"));
			}
		}
	}

	private void SetCautionText(string text)
	{
		m_CautionText.SetText(text);
		switch (m_CautionText.GetTextLineCount())
		{
		case 0:
			m_CautionText.transform.localPosition = new Vector3(0f, -140f, -1f);
			break;
		case 1:
			m_CautionText.transform.localPosition = new Vector3(0f, -150f, -1f);
			break;
		case 2:
			m_CautionText.transform.localPosition = new Vector3(0f, -140f, -1f);
			break;
		case 3:
			m_CautionText.transform.localPosition = new Vector3(0f, -140f, -1f);
			break;
		}
	}

	private void SetHintText(string text)
	{
		m_HintText.SetText(text);
	}

	private string GetShortageItemHintText(ItemList targetItem, bool isFacilityHintText = false)
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		switch (targetItem)
		{
		case ItemList.EGG:
			if (isFacilityHintText)
			{
				return string.Format(GameString.GetString("HINT14"), new string[2]
				{
					GameString.GetStringInSentence(targetItem.ToString(), true),
					GameString.GetStringInSentence(ItemList.CHICKEN.ToString(), true)
				});
			}
			if (GameController.GetFieldItemCount(ItemList.CHICKEN) > 0)
			{
				return string.Format(GameString.GetString("HINT15"), new string[2]
				{
					GameString.GetStringInSentence(ItemList.CHICKEN.ToString(), true),
					GameString.GetStringInSentence(targetItem.ToString(), true)
				});
			}
			return string.Format(GameString.GetString("HINT2"), new string[1] { GameString.GetStringInSentence(ItemList.CHICKEN.ToString(), true) });
		case ItemList.MILK:
			if (isFacilityHintText)
			{
				return string.Format(GameString.GetString("HINT14"), new string[2]
				{
					GameString.GetStringInSentence(targetItem.ToString(), true),
					GameString.GetStringInSentence(ItemList.COW.ToString(), true)
				});
			}
			if (GameController.GetFieldItemCount(ItemList.COW) > 0)
			{
				return string.Format(GameString.GetString("HINT15"), new string[2]
				{
					GameString.GetStringInSentence(ItemList.COW.ToString(), true),
					GameString.GetStringInSentence(targetItem.ToString(), true)
				});
			}
			return string.Format(GameString.GetString("HINT2"), new string[1] { GameString.GetStringInSentence(ItemList.COW.ToString(), true) });
		case ItemList.HONEY:
			if (isFacilityHintText)
			{
				return string.Format(GameString.GetString("HINT14"), new string[2]
				{
					GameString.GetStringInSentence(targetItem.ToString(), true),
					GameString.GetStringInSentence(ItemList.BEE.ToString(), true)
				});
			}
			if (GameController.GetFieldItemCount(ItemList.BEE) > 0)
			{
				return string.Format(GameString.GetString("HINT15"), new string[2]
				{
					GameString.GetStringInSentence(ItemList.BEE.ToString(), true),
					GameString.GetStringInSentence(targetItem.ToString(), true)
				});
			}
			return string.Format(GameString.GetString("HINT2"), new string[1] { GameString.GetStringInSentence(ItemList.BEE.ToString(), true) });
		case ItemList.PORK:
			if (isFacilityHintText)
			{
				return string.Format(GameString.GetString("HINT14"), new string[2]
				{
					GameString.GetStringInSentence(targetItem.ToString(), true),
					GameString.GetStringInSentence(ItemList.PIG.ToString(), true)
				});
			}
			if (GameController.GetFieldItemCount(ItemList.PIG) > 0)
			{
				return string.Format(GameString.GetString("HINT15"), new string[2]
				{
					GameString.GetStringInSentence(ItemList.PIG.ToString(), true),
					GameString.GetStringInSentence(targetItem.ToString(), true)
				});
			}
			return string.Format(GameString.GetString("HINT2"), new string[1] { GameString.GetStringInSentence(ItemList.PIG.ToString(), true) });
		case ItemList.BANANA:
			if (isFacilityHintText)
			{
				return string.Format(GameString.GetString("HINT14"), new string[2]
				{
					GameString.GetStringInSentence(targetItem.ToString(), true),
					GameString.GetStringInSentence(ItemList.BANANATREE.ToString(), true)
				});
			}
			if (GameController.GetFieldItemCount(targetItem) > 0)
			{
				return string.Format(GameString.GetString("HINT15"), new string[2]
				{
					GameString.GetStringInSentence(ItemList.BANANATREE.ToString(), true),
					GameString.GetStringInSentence(targetItem.ToString(), true)
				});
			}
			return string.Format(GameString.GetString("HINT2"), new string[1] { GameString.GetStringInSentence(ItemList.BANANATREE.ToString(), true) });
		case ItemList.APPLE:
			if (isFacilityHintText)
			{
				return string.Format(GameString.GetString("HINT14"), new string[2]
				{
					GameString.GetStringInSentence(targetItem.ToString(), true),
					GameString.GetStringInSentence(ItemList.APPLETREE.ToString(), true)
				});
			}
			if (GameController.GetFieldItemCount(targetItem) > 0)
			{
				return string.Format(GameString.GetString("HINT15"), new string[2]
				{
					GameString.GetStringInSentence(ItemList.APPLETREE.ToString(), true),
					GameString.GetStringInSentence(targetItem.ToString(), true)
				});
			}
			return string.Format(GameString.GetString("HINT2"), new string[1] { GameString.GetStringInSentence(ItemList.APPLETREE.ToString(), true) });
		case ItemList.CACAO:
			if (isFacilityHintText)
			{
				return string.Format(GameString.GetString("HINT14"), new string[2]
				{
					GameString.GetStringInSentence(targetItem.ToString(), true),
					GameString.GetStringInSentence(ItemList.CACAOTREE.ToString(), true)
				});
			}
			if (GameController.GetFieldItemCount(targetItem) > 0)
			{
				return string.Format(GameString.GetString("HINT15"), new string[2]
				{
					GameString.GetStringInSentence(ItemList.CACAOTREE.ToString(), true),
					GameString.GetStringInSentence(targetItem.ToString(), true)
				});
			}
			return string.Format(GameString.GetString("HINT2"), new string[1] { GameString.GetStringInSentence(ItemList.CACAOTREE.ToString(), true) });
		case ItemList.COCONUT:
			if (isFacilityHintText)
			{
				return string.Format(GameString.GetString("HINT14"), new string[2]
				{
					GameString.GetStringInSentence(targetItem.ToString(), true),
					GameString.GetStringInSentence(ItemList.COCONUTTREE.ToString(), true)
				});
			}
			if (GameController.GetFieldItemCount(targetItem) > 0)
			{
				return string.Format(GameString.GetString("HINT15"), new string[2]
				{
					GameString.GetStringInSentence(ItemList.COCONUTTREE.ToString(), true),
					GameString.GetStringInSentence(targetItem.ToString(), true)
				});
			}
			return string.Format(GameString.GetString("HINT2"), new string[1] { GameString.GetStringInSentence(ItemList.COCONUTTREE.ToString(), true) });
		case ItemList.PEAR:
			if (isFacilityHintText)
			{
				return string.Format(GameString.GetString("HINT14"), new string[2]
				{
					GameString.GetStringInSentence(targetItem.ToString(), true),
					GameString.GetStringInSentence(ItemList.PEARTREE.ToString(), true)
				});
			}
			if (GameController.GetFieldItemCount(targetItem) > 0)
			{
				return string.Format(GameString.GetString("HINT15"), new string[2]
				{
					GameString.GetStringInSentence(ItemList.PEARTREE.ToString(), true),
					GameString.GetStringInSentence(targetItem.ToString(), true)
				});
			}
			return string.Format(GameString.GetString("HINT2"), new string[1] { GameString.GetStringInSentence(ItemList.PEARTREE.ToString(), true) });
		default:
			if (itemList.Param[(int)targetItem].ShopType == ShopType.CROP)
			{
				if (isFacilityHintText)
				{
					return string.Format(GameString.GetString("HINT13"), new string[1] { GameString.GetStringInSentence(targetItem.ToString(), true) });
				}
				return string.Format(GameString.GetString("HINT0"), new string[1] { GameString.GetStringInSentence(targetItem.ToString(), true) });
			}
			if (itemList.Param[(int)targetItem].ShopType == ShopType.FLOWER)
			{
				FlowerBedSettingsBase.FlowerMaterial flowerMaterial = FlowerBedSettingsBase.FLOWER_MATERIAL[targetItem];
				return string.Format(GameString.GetString("HINT_FLOWER2"), new string[2]
				{
					GameString.GetStringInSentence(flowerMaterial.Variety.ToString(), true),
					GameString.GetStringInSentence(flowerMaterial.Seed.ToString(), true)
				});
			}
			if (itemList.Param[(int)targetItem].ShopType == ShopType.MATERIAL)
			{
				return string.Format(GameString.GetString("HINT_SCOOP"), new string[1] { GameString.GetStringInSentence(targetItem.ToString(), true) });
			}
			if (itemList.Param[(int)targetItem].ShopType == ShopType.MINERAL)
			{
				return string.Format(GameString.GetString("HINT_MINERAL"), new string[1] { GameString.GetStringInSentence(targetItem.ToString(), true) });
			}
			if (itemList.Param[(int)targetItem].FacilityId > -1)
			{
				int facilityId = itemList.Param[(int)targetItem].FacilityId;
				GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(facilityId);
				ItemList itemList2 = getFacilityInfoInFacilityId.GetItemList();
				return string.Format(GameString.GetString("HINT7"), new string[2]
				{
					GameString.GetStringInSentence(targetItem.ToString(), true),
					GameString.GetStringInSentence(itemList2.ToString(), true)
				});
			}
			if (itemList.Param[(int)targetItem].ShopType == ShopType.FISH)
			{
				m_HintSprite.gameObject.SetActive(false);
				ItemList bait = OrderUserItem.GetBait(targetItem);
				bool flag = false;
				if (FisheryController.sInstance.IsSeaFish(targetItem) == 1)
				{
					flag = true;
				}
				if (!flag)
				{
					return string.Format(GameString.GetString("HINT_FISH2"), new string[2]
					{
						GameString.GetStringInSentence(targetItem.ToString(), true),
						GameString.GetStringInSentence(bait.ToString(), true)
					});
				}
				ItemList seaKind = FisheryController.sInstance.GetSeaKind(targetItem);
				return string.Format(GameString.GetString("HINT_FISH"), new string[2]
				{
					GameString.GetString(targetItem.ToString()),
					GameString.GetString(seaKind.ToString())
				});
			}
			return null;
		}
	}

	private void SetTargetItem(bool visibility, ItemList item = ItemList.NONE, int count = 0)
	{
		if (!visibility)
		{
			m_TargetItemSprite.gameObject.SetActive(false);
			return;
		}
		if (count < 0)
		{
			m_TargetItemCounterBorder.gameObject.SetActive(false);
		}
		else
		{
			m_TargetItemCount.Color = Color.red;
			m_TargetItemCount.SetText(count.ToString());
			m_TargetItemCount.transform.parent.gameObject.SetActive(true);
			m_TargetItemCounterBorder.width = 90 + count.ToString().Length * 15;
		}
		m_TargetItemSprite.SetColor(Color.white);
		m_TargetItemSprite.SetSprite(item);
		m_TargetItemSprite.gameObject.SetActive(true);
	}

	private void SetTargetItemByName(bool visibility, string key, int count = 0)
	{
		if (!visibility)
		{
			m_TargetItemSprite.gameObject.SetActive(false);
			return;
		}
		if (count < 0)
		{
			m_TargetItemCounterBorder.gameObject.SetActive(false);
		}
		else
		{
			m_TargetItemCount.Color = Color.red;
			m_TargetItemCount.SetText(count.ToString());
			m_TargetItemCount.transform.parent.gameObject.SetActive(true);
			m_TargetItemCounterBorder.width = 90 + count.ToString().Length * 15;
		}
		m_TargetItemSprite.SetColor(Color.white);
		m_TargetItemSprite.SetImage(key);
		m_TargetItemSprite.gameObject.SetActive(true);
	}

	private void SetFormatText(TextMeshHelper font, string text, string[] items)
	{
		for (int i = 0; i < items.Length; i++)
		{
			string stringInSentence = GameString.GetStringInSentence(items[i], true);
			if (stringInSentence != null)
			{
				items[i] = stringInSentence;
			}
		}
		font.SetText(string.Format(text, items));
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
