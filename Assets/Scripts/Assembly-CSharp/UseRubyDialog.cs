using System.Collections.Generic;
using System.Linq;
using DynamicAtlas;
using UnityEngine;

public class UseRubyDialog : DialogBase
{
	public TextMeshHelper m_DescriptionFont;

	private string m_DescriptionKeyString = "USE_RUBY_TEXT_0";

	public TextMeshHelper m_SkipTimeCountSingleFont;

	public TextMeshHelper m_SkipTimeCountAllFont;

	public TextMeshHelper m_SkipTimeTitleSingleFont;

	public TextMeshHelper m_SkipTimeTitleAllFont;

	public TextMeshHelper m_SkipTimeSingleCountFont;

	public TextMeshHelper m_SkipTimeSingleTitleFont;

	public TextMeshHelper m_NormalCountFont;

	public Transform m_TextRubyIcon;

	public TextMeshHelper m_CoinCountText;

	public GameObject m_NormalButtonList;

	[SerializeField]
	private GameObject m_SkipTimeButtonList;

	[SerializeField]
	private GameObject m_SkipTimeSingleButtonList;

	public exSprite m_UISprite;

	public exAtlas m_UIAtlas;

	public exAtlas m_MainAtlas;

	public exAtlas m_PKidsAtlas;

	public exAtlas m_FisheryAtlas;

	public Transform m_MoneyCounter;

	public Transform m_RubyCounter;

	private Vector3 m_MoneyCounterDefPos;

	private Vector3 m_RubyCounterDefPos;

	public bool m_IsPushOkButton;

	public GameObject m_GrowMeter;

	public List<ItemList> m_TargetItemList;

	public int m_ToolCount;

	public exSpriteBorder m_Meter;

	public TextMeshHelper m_Timer;

	public exSprite m_GrowItemSprite;

	public UseRubyType m_UseRubyType;

	private int m_RubyCount;

	private ItemList m_ConfirmedRecipe = ItemList.NONE;

	private bool m_GrowMeterFlag;

	public GameObject m_ShortageItemSprites;

	private int m_AddCoinCount;

	public bool m_FinishTimerFlag;

	public FieldManager Field;

	public FlowerBedManager m_FlowerBed;

	public ExplorerManager m_Explorer;

	public FisheryManager m_Fishery;

	public AnimalManager Animal;

	public TreeManager Tree;

	public ProcessingFacilityManager Facility;

	public AmuseBuildingManager m_Amuse;

	public ProcessingFacilityUI2 FacilityUI;

	public OrderLineMenuCat m_OrderLineMenuCat;

	public OrderLineMenuFunassyi m_OrderLineMenuFunassyi;

	public OrderLineMenuGachapin m_OrderLineMenuGachapin;

	public OrderLineMenuMukku m_OrderLineMenuMukku;

	public OrderUserItem OrderUserItem;

	public ExtendFieldManager ExtendField;

	public ExtendBuildingObject ExtendBuilding;

	public FishingRodDialog m_FishingRodDialog;

	private void FixedUpdate()
	{
		if (m_UISprite != null && m_UISprite.atlas != null && m_UISprite.IsLoadComplete() && m_UISprite.atlas.dynamic)
		{
			DynamicSpriteManager.NotifyBlitComplete(m_UISprite, m_UISprite.textureName);
		}
		if (m_GrowItemSprite != null && m_GrowItemSprite.atlas != null && m_GrowItemSprite.IsLoadComplete())
		{
			DynamicSpriteManager.NotifyBlitComplete(m_GrowItemSprite, m_GrowItemSprite.textureName);
			m_GrowItemSprite.GetComponent<Renderer>().enabled = true;
		}
	}

	private static void AlignButtonLabel(TextMeshHelper label, float y)
	{
		if (label == null) return;
		var t = label.transform;
		t.localPosition = new Vector3(t.localPosition.x, y, t.localPosition.z);
	}

	protected override void StartOpen()
	{
		// Fixed local offsets keep repeated visits aligned with the restored font.
		AlignButtonLabel(m_SkipTimeCountSingleFont, 13f);
		AlignButtonLabel(m_SkipTimeCountAllFont, 13f);
		AlignButtonLabel(m_SkipTimeSingleCountFont, 13f);
		AlignButtonLabel(m_NormalCountFont, 13f);
		AlignButtonLabel(m_SkipTimeTitleSingleFont, 20f);
		AlignButtonLabel(m_SkipTimeTitleAllFont, 20f);
		AlignButtonLabel(m_SkipTimeSingleTitleFont, 20f);
		if (m_UISprite != null)
		{
			m_UISprite.dynamicAtlasAutoLoad = false;
			m_UISprite.loadAsync = true;
		}
		if (m_GrowItemSprite != null)
		{
			m_GrowItemSprite.dynamicAtlasAutoLoad = false;
			m_GrowItemSprite.loadAsync = true;
			m_GrowItemSprite.GetComponent<Renderer>().enabled = false;
		}
		if (Property.LanguageIndex == Property.LANGUAGES.EN)
		{
			Vector3 localPosition = m_DescriptionFont.transform.localPosition;
			localPosition.y = 165f;
			m_DescriptionFont.transform.localPosition = localPosition;
		}
		m_FinishTimerFlag = false;
	}

	protected override void Open()
	{
		Bounds bounds = m_DescriptionFont.GetComponent<Renderer>().bounds;
		m_TextRubyIcon.position = bounds.min;
	}

	protected override void FinishOpen()
	{
		Bounds bounds = m_DescriptionFont.GetComponent<Renderer>().bounds;
		m_TextRubyIcon.position = bounds.min;
		m_IsPushOkButton = false;
	}

	protected override void Opened()
	{
		CheckTouch();
		if (m_GrowMeterFlag && !m_IsPushOkButton && Singleton<DialogManager>.I.ForefrontPanel == this)
		{
			SetTimer();
		}
	}

	protected override void StartClose()
	{
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		ResetAllManager();
		m_GrowMeterFlag = false;
		m_FinishTimerFlag = false;
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "ButtonOK":
		case "ButtonOKAll":
			if (m_IsPushOkButton || m_UseRubyType == UseRubyType.NONE) return;
			bool all = iButton.name == "ButtonOKAll";
			int price = all ? GetSkiptimeAllRubyCount() : m_RubyCount;
			m_IsPushOkButton = true;
			if (WebRequest.sInstance.CheckRuby(m_UseRubyType.ToString(), price.ToString(), ItemList.NONE, all))
			{
				if (m_UseRubyType == UseRubyType.skiptime_animal) TutorialController.OnPushOkRubyDialog();
				if (FacilityUI != null) UIController.CloseFacility();
			}
			else
			{
				ResetDoubleTouch();
			}
			break;
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public void ResetDoubleTouch()
	{
		m_IsPushOkButton = false;
	}

	public void SetDialog(int count, string type, int coin_count = 0)
	{
		m_FinishTimerFlag = false;
		m_TargetItemList.Clear();
		m_ToolCount = 0;
		ResetAllManager();
		m_RubyCount = count;
		m_NormalCountFont.SetText(m_RubyCount.ToString());
		m_CoinCountText.gameObject.SetActive(false);
		m_UISprite.scale = new Vector2(2.5f, 2.5f);
		m_UISprite.transform.localPosition = new Vector3(0f, 0f, -3f);
		m_NormalButtonList.SetActive(true);
		m_SkipTimeButtonList.SetActive(false);
		m_SkipTimeSingleButtonList.SetActive(false);
		m_UISprite.CancelLoad();
		switch (type)
		{
		case "ShortageAx":
			m_DescriptionKeyString = "USE_RUBY_TEXT_5";
			m_TargetItemList.Add(ItemList.AX);
			m_ToolCount = 1;
			m_UseRubyType = UseRubyType.shortage_tools;
			m_GrowMeterFlag = false;
			m_GrowMeter.SetActive(false);
			m_UISprite.gameObject.SetActive(true);
			m_ShortageItemSprites.SetActive(false);
			SpriteUtility.SetItemSprite(m_UISprite, m_TargetItemList[0]);
			break;
		case "ShortagePickAx":
			m_DescriptionKeyString = "USE_RUBY_TEXT_5";
			m_TargetItemList.Add(ItemList.PICKAX);
			m_ToolCount = 1;
			m_UseRubyType = UseRubyType.shortage_tools;
			m_GrowMeterFlag = false;
			m_GrowMeter.SetActive(false);
			m_UISprite.gameObject.SetActive(true);
			m_ShortageItemSprites.SetActive(false);
			SpriteUtility.SetItemSprite(m_UISprite, m_TargetItemList[0]);
			break;
		case "ShortageScoop":
			m_DescriptionKeyString = "USE_RUBY_TEXT_5";
			m_TargetItemList.Add(ItemList.EXPLORERSCOOP);
			m_ToolCount = 1;
			m_UseRubyType = UseRubyType.shortage_explorertools;
			m_GrowMeterFlag = false;
			m_GrowMeter.SetActive(false);
			m_UISprite.gameObject.SetActive(true);
			m_ShortageItemSprites.SetActive(false);
			SpriteUtility.SetItemSprite(m_UISprite, m_TargetItemList[0]);
			break;
		case "ShortageScoopGood":
			m_DescriptionKeyString = "USE_RUBY_TEXT_5";
			m_TargetItemList.Add(ItemList.EXPLORERSCOOPGOOD);
			m_ToolCount = 1;
			m_UseRubyType = UseRubyType.shortage_explorertools;
			m_GrowMeterFlag = false;
			m_GrowMeter.SetActive(false);
			m_UISprite.gameObject.SetActive(true);
			m_ShortageItemSprites.SetActive(false);
			SpriteUtility.SetItemSprite(m_UISprite, m_TargetItemList[0]);
			break;
		case "ShortageScoopBest":
			m_DescriptionKeyString = "USE_RUBY_TEXT_5";
			m_TargetItemList.Add(ItemList.EXPLORERSCOOPBEST);
			m_ToolCount = 1;
			m_UseRubyType = UseRubyType.shortage_explorertools;
			m_GrowMeterFlag = false;
			m_GrowMeter.SetActive(false);
			m_UISprite.gameObject.SetActive(true);
			m_ShortageItemSprites.SetActive(false);
			SpriteUtility.SetItemSprite(m_UISprite, m_TargetItemList[0]);
			break;
		case "BuyCoin":
			m_DescriptionKeyString = "USE_RUBY_TEXT_6";
			m_TargetItemList.Add(ItemList.COIN);
			m_UseRubyType = UseRubyType.buy_money;
			m_GrowMeterFlag = false;
			m_GrowMeter.SetActive(false);
			m_UISprite.gameObject.SetActive(true);
			m_ShortageItemSprites.SetActive(false);
			m_CoinCountText.gameObject.SetActive(true);
			m_CoinCountText.SetText(coin_count + " " + GameString.GetString("COIN_COUNT"));
			SpriteUtility.SetItemSprite(m_UISprite, m_TargetItemList[0]);
			m_UISprite.scale = new Vector2(2f, 2f);
			m_UISprite.transform.localPosition = new Vector3(-200f, 0f, -3f);
			Debug.Log("coin_count:" + coin_count);
			m_AddCoinCount = coin_count;
			break;
		}
		m_UISprite.LoadDynamicSprite();
		if (m_UISprite.atlas != null && !m_UISprite.atlas.dynamic && m_UISprite.meshFilter.mesh == null)
		{
			m_UISprite.meshFilter.mesh = new Mesh();
		}
		if (m_DescriptionKeyString == "USE_RUBY_TEXT_5")
		{
			m_DescriptionFont.SetText(string.Format(GameString.GetString(m_DescriptionKeyString), new string[2]
			{
				m_RubyCount.ToString(),
				GameString.GetStringInSentence(m_TargetItemList[0].ToString())
			}));
		}
		else
		{
			m_DescriptionFont.SetText(string.Format(GameString.GetString(m_DescriptionKeyString), m_RubyCount.ToString()));
		}
	}

	public void SetDialog(int count, GameObject mngObj, string type)
	{
		m_FinishTimerFlag = false;
		m_TargetItemList.Clear();
		m_ToolCount = 0;
		ResetAllManager();
		m_CoinCountText.gameObject.SetActive(false);
		m_UISprite.scale = new Vector2(2.5f, 2.5f);
		m_UISprite.transform.localPosition = new Vector3(0f, 0f, -3f);
		m_NormalButtonList.SetActive(false);
		m_SkipTimeButtonList.SetActive(false);
		m_SkipTimeSingleButtonList.SetActive(false);
		string text = string.Empty;
		exAtlas exAtlas2 = m_UIAtlas;
		FieldManager component = mngObj.GetComponent<FieldManager>();
		if (component != null)
		{
			Field = component;
			m_DescriptionKeyString = "USE_RUBY_ALLITEM1";
			m_SkipTimeTitleSingleFont.SetTextByKeyString("USE_RUBY_ALLITEM2", true, string.Empty);
			m_SkipTimeTitleAllFont.SetTextByKeyString("USE_RUBY_ALLITEM3", true, string.Empty);
			m_TargetItemList.Add(Field.m_GrowItem);
			m_UseRubyType = UseRubyType.skiptime_crops;
		}
		FlowerBedManager component2 = mngObj.GetComponent<FlowerBedManager>();
		if (component2 != null)
		{
			m_FlowerBed = component2;
			m_DescriptionKeyString = "USE_RUBY_ALLITEM1";
			m_SkipTimeTitleSingleFont.SetTextByKeyString("USE_RUBY_ALLITEM2", true, string.Empty);
			m_SkipTimeTitleAllFont.SetTextByKeyString("USE_RUBY_ALLITEM3", true, string.Empty);
			m_TargetItemList.Add(m_FlowerBed.m_GrowItem);
			m_UseRubyType = UseRubyType.skiptime_flowers;
		}
		ExplorerManager component3 = mngObj.GetComponent<ExplorerManager>();
		if (component3 != null)
		{
			m_Explorer = component3;
			m_DescriptionKeyString = "USE_RUBY_TEXT_11";
			m_TargetItemList.Add(m_Explorer.m_ExplorerItem);
			m_UseRubyType = UseRubyType.skiptime_explorer;
		}
		FisheryManager component4 = mngObj.GetComponent<FisheryManager>();
		if (component4 != null)
		{
			m_Fishery = component4;
			if (type == "skiptime")
			{
				if (!FisheryManager.IsUsingBoatRepairing())
				{
					m_DescriptionKeyString = "USE_RUBY_TEXT_12";
					m_TargetItemList.Add(FisheryController.sInstance.m_UsingBoat);
					m_UseRubyType = UseRubyType.skiptime_fishery;
				}
				else
				{
					m_DescriptionKeyString = "USE_RUBY_TEXT_11";
					m_TargetItemList.Add(FisheryController.sInstance.m_UsingBoat);
					m_UseRubyType = UseRubyType.skiptime_repair_boat;
				}
			}
			else if (type == "shortageRepair")
			{
				text = "box";
				m_DescriptionKeyString = "USE_RUBY_TEXT_4";
				m_UseRubyType = UseRubyType.shortage_material_boat_repair;
				m_ConfirmedRecipe = FisheryController.sInstance.m_UsingBoat;
				ItemListParam itemList = GameController.sInstance.m_ItemList;
				IEnumerable<ItemIconSprite> enumerable = from c in m_ShortageItemSprites.GetComponentsInChildren<ItemIconSprite>(true)
					where c.name == "ItemSprite"
					select c;
				if (itemList.Param[(int)FisheryController.sInstance.m_UsingBoat].AnyThingShopType == ShopType.NONE)
				{
					m_TargetItemList.Add(itemList.Param[(int)FisheryController.sInstance.m_UsingBoat].Material_0);
					m_TargetItemList.Add(itemList.Param[(int)FisheryController.sInstance.m_UsingBoat].Material_1);
					m_TargetItemList.Add(itemList.Param[(int)FisheryController.sInstance.m_UsingBoat].Material_2);
					m_TargetItemList.Add(itemList.Param[(int)FisheryController.sInstance.m_UsingBoat].Material_3);
				}
				int num = 0;
				foreach (ItemIconSprite item in enumerable)
				{
					if (num < m_TargetItemList.Count && m_TargetItemList[num] != ItemList.NONE)
					{
						item.gameObject.SetActive(true);
						item.SetSprite(m_TargetItemList[num]);
					}
					else
					{
						item.gameObject.SetActive(false);
					}
					num++;
				}
			}
		}
		AnimalManager component5 = mngObj.GetComponent<AnimalManager>();
		if (component5 != null)
		{
			Animal = component5;
			m_DescriptionKeyString = "USE_RUBY_ALLITEM1";
			m_SkipTimeTitleSingleFont.SetTextByKeyString("USE_RUBY_ALLITEM2", true, string.Empty);
			m_SkipTimeTitleAllFont.SetTextByKeyString("USE_RUBY_ALLITEM3", true, string.Empty);
			m_TargetItemList.Add(Animal.m_GrowItem);
			m_UseRubyType = UseRubyType.skiptime_animal;
		}
		TreeManager component6 = mngObj.GetComponent<TreeManager>();
		if (component6 != null)
		{
			Tree = component6;
			m_DescriptionKeyString = "USE_RUBY_ALLITEM1";
			m_SkipTimeTitleSingleFont.SetTextByKeyString("USE_RUBY_ALLITEM2", true, string.Empty);
			m_SkipTimeTitleAllFont.SetTextByKeyString("USE_RUBY_ALLITEM3", true, string.Empty);
			m_TargetItemList.Add(Tree.m_GrowItem);
			m_UseRubyType = UseRubyType.skiptime_fruit;
		}
		AmuseBuildingManager component7 = mngObj.GetComponent<AmuseBuildingManager>();
		if (component7 != null)
		{
			m_Amuse = component7;
			m_DescriptionKeyString = "USE_RUBY_TEXT_0";
			m_TargetItemList.Add(GameController.sInstance.m_ItemList.Param[(int)m_Amuse.m_ItemListID].ObjectName);
			m_UseRubyType = UseRubyType.skiptime_building;
		}
		ProcessingFacilityManager component8 = mngObj.GetComponent<ProcessingFacilityManager>();
		if (component8 != null)
		{
			Facility = component8;
			m_DescriptionKeyString = "USE_RUBY_TEXT_0";
			m_TargetItemList.Add(GameController.sInstance.m_ItemList.Param[Facility.FacilityItemListId].ObjectName);
			m_UseRubyType = UseRubyType.skiptime_building;
		}
		ProcessingFacilityUI2 component9 = mngObj.GetComponent<ProcessingFacilityUI2>();
		if (component9 != null)
		{
			FacilityUI = component9;
			switch (type)
			{
			case "skiptime":
				if (FacilityUI.m_FacilityManager == null || FacilityUI.m_FacilityManager.GetWaitItemList().Count == 0)
				{
					UIController.CloseDialog(base.name);
					return;
				}
				m_DescriptionKeyString = "USE_RUBY_ALLITEM1";
				m_SkipTimeTitleSingleFont.SetTextByKeyString("USE_RUBY_ALLITEM2", true, string.Empty);
				m_SkipTimeTitleAllFont.SetTextByKeyString("USE_RUBY_ALLITEM3", true, string.Empty);
				m_TargetItemList.Add(FacilityUI.m_FacilityManager.GetWaitItemList()[0]);
				m_UseRubyType = UseRubyType.skiptime_goods;
				if (FacilityUI.m_FacilityManager != null)
				{
					GetFacilityInfoInFacilityId getFacilityInfoInFacilityId = new GetFacilityInfoInFacilityId(FacilityUI.m_FacilityManager.m_ProcessingFacilityId);
					string text2 = getFacilityInfoInFacilityId.GetName();
					if (text2 == "FISHBAITFACTORY")
					{
						m_UseRubyType = UseRubyType.skiptime_fishingbait;
					}
				}
				break;
			case "extend":
				text = "FULL_FACILITY";
				m_DescriptionKeyString = "USE_RUBY_TEXT_1";
				m_UseRubyType = UseRubyType.extend_facilitybox;
				break;
			case "shortage":
			{
				text = "box";
				m_DescriptionKeyString = "USE_RUBY_TEXT_4";
				m_UseRubyType = UseRubyType.shortage_material;
				m_ConfirmedRecipe = FacilityUI.m_TargetItem;
				foreach (var ingredient in ProcessingFacilityManager.RecipeIngredients(m_ConfirmedRecipe))
					if (ingredient.Key != ItemList.NONE && PlayerController.GetItemCount(ingredient.Key) < ingredient.Value)
						m_TargetItemList.Add(ingredient.Key);
				int index = 0;
				foreach (var icon in m_ShortageItemSprites.GetComponentsInChildren<ItemIconSprite>(true))
				{
					if (icon.name != "ItemSprite") continue;
					icon.gameObject.SetActive(index < m_TargetItemList.Count);
					if (index < m_TargetItemList.Count) icon.SetSprite(m_TargetItemList[index]);
					index++;
				}
				break;
			}
			}
		}
		OrderLineMenuCat component10 = mngObj.GetComponent<OrderLineMenuCat>();
		if (component10 != null)
		{
			m_OrderLineMenuCat = component10;
			text = "kago";
			m_DescriptionKeyString = "USE_RUBY_ALLNYANKO1";
			m_SkipTimeTitleSingleFont.SetTextByKeyString("USE_RUBY_ALLNYANKO2", true, string.Empty);
			m_SkipTimeTitleAllFont.SetTextByKeyString("USE_RUBY_ALLNYANKO3", true, string.Empty);
			m_UseRubyType = UseRubyType.skiptime_visitor;
		}
		OrderLineMenuFunassyi component11 = mngObj.GetComponent<OrderLineMenuFunassyi>();
		if (component11 != null)
		{
			m_OrderLineMenuFunassyi = component11;
			text = "IconAtlasFunassy";
			exAtlas2 = m_MainAtlas;
			m_DescriptionKeyString = "USE_RUBY_FUNASSYI1";
			m_SkipTimeSingleTitleFont.SetTextByKeyString("USE_RUBY_FUNASSYI2", true, string.Empty);
			m_UseRubyType = UseRubyType.skiptime_visitor_event;
		}
		OrderLineMenuGachapin component12 = mngObj.GetComponent<OrderLineMenuGachapin>();
		if (component12 != null)
		{
			m_OrderLineMenuGachapin = component12;
			text = "GachapinUpperBody";
			exAtlas2 = m_PKidsAtlas;
			m_DescriptionKeyString = "USE_RUBY_PKIDSGACHA1";
			m_SkipTimeSingleTitleFont.SetTextByKeyString("USE_RUBY_PKIDSGACHA2", true, string.Empty);
			m_UseRubyType = UseRubyType.skiptime_visitor_event;
		}
		OrderLineMenuMukku component13 = mngObj.GetComponent<OrderLineMenuMukku>();
		if (component13 != null)
		{
			m_OrderLineMenuMukku = component13;
			text = "MukkuUpperBody";
			exAtlas2 = m_PKidsAtlas;
			m_DescriptionKeyString = "USE_RUBY_PKIDSMUKKU1";
			m_SkipTimeSingleTitleFont.SetTextByKeyString("USE_RUBY_PKIDSMUKKU2", true, string.Empty);
			m_UseRubyType = UseRubyType.skiptime_visitor_event;
		}
		OrderUserItem component14 = mngObj.GetComponent<OrderUserItem>();
		if (component14 != null)
		{
			OrderUserItem = component14;
			m_DescriptionKeyString = "USE_RUBY_TEXT_5";
			m_TargetItemList.Add(OrderUserItem.m_Item);
			m_UseRubyType = UseRubyType.shortage_orderitem;
			IEnumerable<ItemIconSprite> enumerable3 = from c in m_ShortageItemSprites.GetComponentsInChildren<ItemIconSprite>(true)
				where c.name == "ItemSprite"
				select c;
			foreach (ItemIconSprite item4 in enumerable3)
			{
				item4.gameObject.SetActive(true);
				item4.SetSprite(m_TargetItemList[0]);
			}
		}
		ExtendFieldManager component15 = mngObj.GetComponent<ExtendFieldManager>();
		if (component15 != null)
		{
			ExtendField = component15;
			text = "kanban";
			exAtlas2 = m_MainAtlas;
			if (ExtendField.IsBridge())
			{
				m_DescriptionKeyString = "USE_RUBY_TEXT_7";
			}
			else
			{
				m_DescriptionKeyString = "USE_RUBY_TEXT_3";
			}
			m_UseRubyType = UseRubyType.skiptime_extendfield;
		}
		ExtendBuildingObject component16 = mngObj.GetComponent<ExtendBuildingObject>();
		if (component16 != null)
		{
			ExtendBuilding = component16;
			ExtendBuildingObject.ExtendBuildingType buildingType = component16.BuildingType;
			if (buildingType != ExtendBuildingObject.ExtendBuildingType.NORMAL && buildingType == ExtendBuildingObject.ExtendBuildingType.FISHERY)
			{
				text = "pelagickanban";
				exAtlas2 = m_FisheryAtlas;
			}
			else
			{
				text = "kanban";
				exAtlas2 = m_MainAtlas;
			}
			m_DescriptionKeyString = component16.UseRubyTextKey;
			m_UseRubyType = UseRubyType.skiptime_building;
		}
		FishingRodDialog component17 = mngObj.GetComponent<FishingRodDialog>();
		if (component17 != null)
		{
			m_FishingRodDialog = component17;
			m_TargetItemList.Add(m_FishingRodDialog.GetSelectedRod());
			exAtlas2 = m_MainAtlas;
			m_DescriptionKeyString = "USE_RUBY_TEXT_9";
			m_UseRubyType = UseRubyType.skiptime_fishingrod;
		}
		m_RubyCount = count;
		m_NormalCountFont.SetText(m_RubyCount.ToString());
		m_SkipTimeCountSingleFont.SetText(m_RubyCount.ToString());
		m_SkipTimeSingleCountFont.SetText(m_RubyCount.ToString());
		if (type == "skiptime")
		{
			m_GrowMeterFlag = true;
			m_GrowMeter.SetActive(true);
			m_UISprite.gameObject.SetActive(false);
			m_ShortageItemSprites.SetActive(false);
			if (text != string.Empty)
			{
				string gUIDByName = exAtlas2.GetGUIDByName(text);
				m_GrowItemSprite.CancelLoad();
				UIController.sInstance.SetSpriteAutoScale(m_GrowItemSprite, gUIDByName, 75f, exAtlas2);
				m_GrowItemSprite.GetComponent<Renderer>().enabled = true;
			}
			else
			{
				m_GrowItemSprite.CancelLoad();
				SpriteUtility.SetItemSprite(m_GrowItemSprite, m_TargetItemList[0]);
				UIController.sInstance.SetSpriteAutoScale(m_GrowItemSprite, m_GrowItemSprite.textureGUID, 75f, m_GrowItemSprite.atlas);
				m_GrowItemSprite.LoadDynamicSprite();
				m_GrowItemSprite.GetComponent<Renderer>().enabled = false;
			}
			SetTimer();
			if (IsSkiptimeAllType(m_UseRubyType))
			{
				m_SkipTimeCountAllFont.SetText(GetSkiptimeAllRubyCount().ToString());
				m_NormalButtonList.SetActive(false);
				m_SkipTimeButtonList.SetActive(true);
				m_SkipTimeSingleButtonList.SetActive(false);
			}
			else
			{
				m_NormalButtonList.SetActive(true);
				m_SkipTimeButtonList.SetActive(false);
				m_SkipTimeSingleButtonList.SetActive(false);
			}
		}
		else if (type == DialogType.skiptime_single.ToString())
		{
			m_GrowMeterFlag = true;
			m_GrowMeter.SetActive(true);
			m_UISprite.gameObject.SetActive(false);
			m_ShortageItemSprites.SetActive(false);
			if (text != string.Empty)
			{
				int indexByName = exAtlas2.GetIndexByName(text);
				UIController.sInstance.SetSpriteAutoScale(m_GrowItemSprite, indexByName, 75f, exAtlas2);
			}
			else
			{
				SpriteUtility.SetItemSprite(m_GrowItemSprite, m_TargetItemList[0]);
				UIController.sInstance.SetSpriteAutoScale(m_GrowItemSprite, m_GrowItemSprite.atlas.GetIndexByName(m_GrowItemSprite.textureName), 75f, m_GrowItemSprite.atlas);
			}
			SetTimer();
			m_NormalButtonList.SetActive(false);
			m_SkipTimeButtonList.SetActive(false);
			m_SkipTimeSingleButtonList.SetActive(true);
		}
		else
		{
			switch (type)
			{
			case "extend":
				m_GrowMeterFlag = false;
				m_GrowMeter.SetActive(false);
				m_UISprite.OnPreRender();
				m_UISprite.gameObject.SetActive(true);
				m_ShortageItemSprites.SetActive(false);
				m_UISprite.SetSprite(m_UIAtlas, m_UIAtlas.GetIndexByName(text));
				m_NormalButtonList.SetActive(true);
				m_SkipTimeButtonList.SetActive(false);
				break;
			case "shortage":
				m_GrowMeterFlag = false;
				m_GrowMeter.SetActive(false);
				m_UISprite.gameObject.SetActive(false);
				m_ShortageItemSprites.SetActive(true);
				m_NormalButtonList.SetActive(true);
				m_SkipTimeButtonList.SetActive(false);
				break;
			case "shortageRepair":
				m_GrowMeterFlag = false;
				m_GrowMeter.SetActive(false);
				m_UISprite.gameObject.SetActive(false);
				m_ShortageItemSprites.SetActive(true);
				m_NormalButtonList.SetActive(true);
				m_SkipTimeButtonList.SetActive(false);
				break;
			default:
				m_GrowMeterFlag = false;
				m_GrowMeter.SetActive(false);
				m_UISprite.gameObject.SetActive(false);
				m_ShortageItemSprites.SetActive(false);
				m_NormalButtonList.SetActive(true);
				m_SkipTimeButtonList.SetActive(false);
				break;
			}
		}
		if (m_UISprite.atlas != null && !m_UISprite.atlas.dynamic && m_UISprite.meshFilter.mesh == null)
		{
			m_UISprite.meshFilter.mesh = new Mesh();
		}
		if (m_DescriptionKeyString == "USE_RUBY_TEXT_5")
		{
			m_DescriptionFont.SetText(string.Format(GameString.GetString(m_DescriptionKeyString), new string[2]
			{
				m_RubyCount.ToString(),
				GameString.GetStringInSentence(m_TargetItemList[0].ToString())
			}));
		}
		else
		{
			m_DescriptionFont.SetText(string.Format(GameString.GetString(m_DescriptionKeyString), m_RubyCount.ToString()));
		}
	}

	private void SetTimer()
	{
		int num = 0;
		if (Field != null)
		{
			num = (int)(GrowMeter.sInstans.Farm.m_GrowTime - GrowMeter.sInstans.Farm.m_FixedTime);
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x = GrowMeter.sInstans.Farm.m_FixedTime / GrowMeter.sInstans.Farm.m_GrowTime;
			m_Meter.scale = new Vector2(x, 1f);
		}
		else if (m_FlowerBed != null)
		{
			num = (int)(GrowMeter.sInstans.m_FlowerBed.m_GrowTime - GrowMeter.sInstans.m_FlowerBed.m_ElapsedTime);
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x2 = GrowMeter.sInstans.m_FlowerBed.m_ElapsedTime / GrowMeter.sInstans.m_FlowerBed.m_GrowTime;
			m_Meter.scale = new Vector2(x2, 1f);
		}
		else if (m_Explorer != null)
		{
			num = (int)(GrowMeter.sInstans.m_Explorer.m_ExplorerTime - GrowMeter.sInstans.m_Explorer.m_ElapsedTime);
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x3 = GrowMeter.sInstans.m_Explorer.m_ElapsedTime / GrowMeter.sInstans.m_Explorer.m_ExplorerTime;
			m_Meter.scale = new Vector2(x3, 1f);
		}
		else if (m_Fishery != null)
		{
			float num2 = 0f;
			if (!FisheryManager.IsUsingBoatRepairing())
			{
				num = (int)(m_Fishery.m_FisheryTime - m_Fishery.m_ElapsedTime);
				num2 = m_Fishery.m_ElapsedTime / m_Fishery.m_FisheryTime;
				if (num <= 0)
				{
					m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
					m_Meter.scale = new Vector2(num2, 1f);
					UIController.CloseDialog(base.name);
					return;
				}
			}
			else
			{
				num = (int)(m_Fishery.m_RepairTime - m_Fishery.m_ElapsedRepairTime);
				num2 = m_Fishery.m_ElapsedRepairTime / m_Fishery.m_RepairTime;
				if (num <= 0)
				{
					m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
					m_Meter.scale = new Vector2(num2, 1f);
					return;
				}
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			m_Meter.scale = new Vector2(num2, 1f);
		}
		else if (Animal != null)
		{
			num = (int)(GrowMeter.sInstans.Animal.GrowTime - GrowMeter.sInstans.Animal.m_FixedTime);
			if (m_FinishTimerFlag)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x4 = GrowMeter.sInstans.Animal.m_FixedTime / GrowMeter.sInstans.Animal.GrowTime;
			m_Meter.scale = new Vector2(x4, 1f);
		}
		else if (Tree != null)
		{
			num = (int)(GrowMeter.sInstans.Tree.m_GrowTime - GrowMeter.sInstans.Tree.m_FixedTime);
			if (m_FinishTimerFlag)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x5 = GrowMeter.sInstans.Tree.m_FixedTime / GrowMeter.sInstans.Tree.m_GrowTime;
			m_Meter.scale = new Vector2(x5, 1f);
		}
		else if (FacilityUI != null)
		{
			var manager = FacilityUI.m_FacilityManager;
			if (manager == null || manager.m_WaitTime <= 0f || m_FinishTimerFlag)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			num = (int)manager.m_WaitTime - (int)manager.m_DeltaTime;
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			m_Meter.scale = new Vector2(manager.m_DeltaTime / manager.m_WaitTime, 1f);
		}
		else if (Facility != null)
		{
			num = (int)(GrowMeter.sInstans.Facility.m_BuildingTime - GrowMeter.sInstans.Facility.m_BuildingFixedTime);
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x7 = GrowMeter.sInstans.Facility.m_BuildingFixedTime / GrowMeter.sInstans.Facility.m_BuildingTime;
			m_Meter.scale = new Vector2(x7, 1f);
		}
		else if (m_Amuse != null)
		{
			num = (int)(GrowMeter.sInstans.m_Amuse.m_BuildingTime - GrowMeter.sInstans.m_Amuse.m_BuildingFixedTime);
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x8 = GrowMeter.sInstans.m_Amuse.m_BuildingFixedTime / GrowMeter.sInstans.m_Amuse.m_BuildingTime;
			m_Meter.scale = new Vector2(x8, 1f);
		}
		else if (m_OrderLineMenuCat != null)
		{
			num = (int)m_OrderLineMenuCat.GetDiffTime();
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x9 = ((float)m_OrderLineMenuCat.m_RevisitMaxTime - (float)m_OrderLineMenuCat.GetDiffTime()) / (float)m_OrderLineMenuCat.m_RevisitMaxTime;
			m_Meter.scale = new Vector2(x9, 1f);
		}
		else if (m_OrderLineMenuFunassyi != null)
		{
			num = (int)m_OrderLineMenuFunassyi.GetDiffTime();
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x10 = ((float)m_OrderLineMenuFunassyi.m_RevisitMaxTime - (float)m_OrderLineMenuFunassyi.GetDiffTime()) / (float)m_OrderLineMenuFunassyi.m_RevisitMaxTime;
			m_Meter.scale = new Vector2(x10, 1f);
		}
		else if (m_OrderLineMenuGachapin != null)
		{
			num = (int)m_OrderLineMenuGachapin.GetDiffTime();
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x11 = ((float)m_OrderLineMenuGachapin.m_RevisitMaxTime - (float)m_OrderLineMenuGachapin.GetDiffTime()) / (float)m_OrderLineMenuGachapin.m_RevisitMaxTime;
			m_Meter.scale = new Vector2(x11, 1f);
		}
		else if (m_OrderLineMenuMukku != null)
		{
			num = (int)m_OrderLineMenuMukku.GetDiffTime();
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x12 = ((float)m_OrderLineMenuMukku.m_RevisitMaxTime - (float)m_OrderLineMenuMukku.GetDiffTime()) / (float)m_OrderLineMenuMukku.m_RevisitMaxTime;
			m_Meter.scale = new Vector2(x12, 1f);
		}
		else if (ExtendField != null)
		{
			num = ExtendField.GetDiffTime();
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x13 = ((float)ExtendField.GetExtendTime() - (float)num) / (float)ExtendField.GetExtendTime();
			m_Meter.scale = new Vector2(x13, 1f);
		}
		else if (ExtendBuilding != null)
		{
			num = ExtendBuilding.GetDiffTime();
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float x14 = ((float)ExtendBuilding.GetExtendTime() - (float)num) / (float)ExtendBuilding.GetExtendTime();
			m_Meter.scale = new Vector2(x14, 1f);
		}
		else if (m_FishingRodDialog != null)
		{
			num = (int)m_FishingRodDialog.GetDiffTime();
			if (num < 0)
			{
				UIController.CloseDialog(base.name);
				return;
			}
			m_Timer.SetText(GameController.sInstance.ConvertTimer(num));
			float num3 = m_FishingRodDialog.GetRepairFullTime();
			float x15 = (num3 - (float)num) / num3;
			m_Meter.scale = new Vector2(x15, 1f);
		}
		int shortageRubyCount = GameController.getShortageRubyCount(num);
		if (m_RubyCount > shortageRubyCount)
		{
			m_RubyCount = shortageRubyCount;
			m_DescriptionFont.SetText(string.Format(GameString.GetString(m_DescriptionKeyString), m_RubyCount.ToString()));
			m_NormalCountFont.SetText(m_RubyCount.ToString());
			m_SkipTimeCountSingleFont.SetText(m_RubyCount.ToString());
			m_SkipTimeSingleCountFont.SetText(m_RubyCount.ToString());
			Bounds bounds = m_DescriptionFont.GetComponent<Renderer>().bounds;
			m_TextRubyIcon.position = bounds.min;
		}
		m_SkipTimeCountAllFont.SetText(GetSkiptimeAllRubyCount().ToString());
	}

	internal static int MissingMaterialPrice(ItemList item)
	{
		if (item == ItemList.NONE) return 0;
		int price = 0;
		foreach (var ingredient in ProcessingFacilityManager.RecipeIngredients(item))
		{
			if (ingredient.Key == ItemList.NONE) continue;
			int missing = ingredient.Value - PlayerController.GetItemCount(ingredient.Key);
			if (missing <= 0) continue;
			int unit = GameController.GetRubyPrice(ingredient.Key);
			if (unit <= 0 || unit > (int.MaxValue - price) / missing) return 0;
			price += unit * missing;
		}
		return price;
	}

	internal bool CanSpend(UseRubyType type, int price, bool all)
	{
		// A timer or the selected production queue can change while confirmation is open.
		if (!m_IsPushOkButton || type != m_UseRubyType || !gameObject.activeInHierarchy
			|| (m_GrowMeterFlag && m_FinishTimerFlag)) return false;
		if (all ? !IsSkiptimeAllType(type) || price != GetSkiptimeAllRubyCount() : price != m_RubyCount)
			return false;
		var manager = FacilityUI != null ? FacilityUI.m_FacilityManager : null;
		switch (type)
		{
		case UseRubyType.buy_money:
			return m_AddCoinCount > 0 && PlayerController.GetMoney() <= int.MaxValue - m_AddCoinCount;
		case UseRubyType.shortage_tools:
		case UseRubyType.shortage_explorertools:
			return m_TargetItemList.Count > 0 && m_TargetItemList[0] != ItemList.NONE && m_ToolCount > 0;
		case UseRubyType.shortage_material:
			if (manager == null || !manager.CanQueueNow() || FacilityUI.m_TargetItem == ItemList.NONE
				|| FacilityUI.m_TargetItem != m_ConfirmedRecipe || !manager.HasAvailableWorker()) return false;
			var recipe = GameController.sInstance.m_ItemList.Param[(int)FacilityUI.m_TargetItem];
			return (recipe.FacilityId == manager.m_ProcessingFacilityId || recipe.NewFacilityId == manager.m_ProcessingFacilityId)
				&& (recipe.AnyThingShopType == ShopType.NONE || recipe.AnyThingShopType == ShopType.FLOWER)
				&& price == MissingMaterialPrice(FacilityUI.m_TargetItem);
		case UseRubyType.extend_facilitybox:
			if (manager == null) return false;
			int slots = manager.GetFacilityReservableCount();
			return slots < FacilityUI.m_ReserveFrameList.Length && ProcessingFacilityUI2.NeedRubyCountAtAddSpace(slots) == price;
		case UseRubyType.skiptime_goods:
		case UseRubyType.skiptime_fishingbait:
			return manager != null && m_TargetItemList.Count > 0 && manager.GetWaitItemList().Count > 0
				&& manager.GetWaitItemList()[0] == m_TargetItemList[0] && manager.m_WaitTime > manager.m_DeltaTime;
		case UseRubyType.skiptime_crops:
			return Field != null && Field.GetRemainingTime() > 0;
		case UseRubyType.skiptime_flowers:
			return m_FlowerBed != null && m_FlowerBed.GetRemainingTime() > 0;
		case UseRubyType.skiptime_animal:
			return Animal != null && Animal.GetRemainingTime() > 0;
		case UseRubyType.skiptime_fruit:
			return Tree != null && Tree.GetRemainingTime() > 0;
		case UseRubyType.skiptime_explorer:
			return m_Explorer != null && m_Explorer.m_ExplorerTime > m_Explorer.m_ElapsedTime;
		case UseRubyType.skiptime_fishery:
			return m_Fishery != null && m_Fishery.m_FisheryTime > m_Fishery.m_ElapsedTime;
		case UseRubyType.skiptime_repair_boat:
			return m_Fishery != null && m_Fishery.m_RepairTime > m_Fishery.m_ElapsedRepairTime;
		case UseRubyType.skiptime_building:
			return (Facility != null && Facility.m_BuildingTime > Facility.m_BuildingFixedTime)
				|| (m_Amuse != null && m_Amuse.m_BuildingTime > m_Amuse.m_BuildingFixedTime)
				|| (ExtendBuilding != null && ExtendBuilding.GetDiffTime() > 0);
		case UseRubyType.skiptime_fishingrod:
			return m_FishingRodDialog != null && m_TargetItemList.Count > 0 && m_FishingRodDialog.GetDiffTime() > 0;
		case UseRubyType.skiptime_visitor:
			return m_OrderLineMenuCat != null && m_OrderLineMenuCat.GetDiffTime() > 0;
		case UseRubyType.skiptime_visitor_event:
			return (m_OrderLineMenuFunassyi != null && m_OrderLineMenuFunassyi.GetDiffTime() > 0)
				|| (m_OrderLineMenuGachapin != null && m_OrderLineMenuGachapin.GetDiffTime() > 0)
				|| (m_OrderLineMenuMukku != null && m_OrderLineMenuMukku.GetDiffTime() > 0);
		case UseRubyType.skiptime_extendfield:
			return ExtendField != null && ExtendField.GetDiffTime() > 0;
		case UseRubyType.shortage_orderitem:
			return OrderUserItem != null;
		case UseRubyType.shortage_material_boat_repair:
			return m_Fishery != null && m_TargetItemList.Count > 0 && !FisheryManager.IsUsingBoatRepairing()
				&& FisheryController.sInstance.m_UsingBoat == m_ConfirmedRecipe && PlayerController.GetFreeCatCount() > 0
				&& price == MissingMaterialPrice(m_ConfirmedRecipe);
		default:
			return false;
		}
	}

	public void UseRubyResult(bool isSkipAll = false)
	{
		if (isSkipAll)
		{
			switch (m_UseRubyType)
			{
			case UseRubyType.skiptime_crops:
				if (Field != null)
				{
					Field.SkipTimeAll();
				}
				break;
			case UseRubyType.skiptime_flowers:
				if (m_FlowerBed != null)
				{
					m_FlowerBed.SkipTimeAll();
				}
				break;
			case UseRubyType.skiptime_fruit:
				if (Tree != null)
				{
					Tree.SkipTimeAll();
				}
				break;
			case UseRubyType.skiptime_animal:
				if (Animal != null)
				{
					Animal.SkipTimeAll();
				}
				break;
			case UseRubyType.skiptime_goods:
			case UseRubyType.skiptime_fishingbait:
				if (FacilityUI != null)
				{
					FacilityUI.SkipTimeAll();
				}
				break;
			case UseRubyType.skiptime_visitor:
				if (m_OrderLineMenuCat != null)
				{
					m_OrderLineMenuCat.SkipTimeAll();
				}
				break;
			case UseRubyType.skiptime_visitor_event:
				if (m_OrderLineMenuFunassyi != null)
				{
					m_OrderLineMenuFunassyi.SkipTimeAll();
				}
				if (m_OrderLineMenuGachapin != null)
				{
					m_OrderLineMenuGachapin.SkipTimeAll();
				}
				if (m_OrderLineMenuMukku != null)
				{
					m_OrderLineMenuMukku.SkipTimeAll();
				}
				break;
			}
		}
		else
		{
			switch (m_UseRubyType)
			{
			case UseRubyType.skiptime_crops:
				if (Field != null)
				{
					Field.SkipTime();
				}
				break;
			case UseRubyType.skiptime_flowers:
				if (m_FlowerBed != null)
				{
					m_FlowerBed.SkipTime();
				}
				break;
			case UseRubyType.skiptime_explorer:
				if (m_Explorer != null)
				{
					m_Explorer.SkipTime();
				}
				break;
			case UseRubyType.skiptime_fishery:
			case UseRubyType.skiptime_repair_boat:
				if (m_Fishery != null)
				{
					m_Fishery.SkipTime();
				}
				break;
			case UseRubyType.skiptime_animal:
				if (Animal != null)
				{
					Animal.SkipTime();
				}
				break;
			case UseRubyType.skiptime_fruit:
				if (Tree != null)
				{
					Tree.SkipTime();
				}
				break;
			case UseRubyType.skiptime_goods:
			case UseRubyType.skiptime_fishingbait:
				if (FacilityUI != null)
				{
					FacilityUI.SkipTime();
				}
				break;
			case UseRubyType.skiptime_building:
				if (Facility != null)
				{
					Facility.SkipTime();
				}
				if (m_Amuse != null)
				{
					m_Amuse.SkipTime();
				}
				if (ExtendBuilding != null)
				{
					ExtendBuilding.SkipTime();
				}
				break;
			case UseRubyType.skiptime_fishingrod:
				if (m_FishingRodDialog != null)
				{
					m_FishingRodDialog.SkipTime(m_TargetItemList[0]);
				}
				break;
			case UseRubyType.extend_facilitybox:
				if (FacilityUI != null)
				{
					FacilityUI.AddSpace();
				}
				break;
			case UseRubyType.skiptime_visitor:
				if (m_OrderLineMenuCat != null)
				{
					m_OrderLineMenuCat.SkipTime();
				}
				break;
			case UseRubyType.skiptime_visitor_event:
				if (m_OrderLineMenuFunassyi != null)
				{
					m_OrderLineMenuFunassyi.SkipTime();
				}
				if (m_OrderLineMenuGachapin != null)
				{
					m_OrderLineMenuGachapin.SkipTime();
				}
				if (m_OrderLineMenuMukku != null)
				{
					m_OrderLineMenuMukku.SkipTime();
				}
				break;
			case UseRubyType.skiptime_extendfield:
				if (ExtendField != null)
				{
					ExtendField.SkipTime();
				}
				break;
			case UseRubyType.shortage_orderitem:
				if (OrderUserItem != null)
				{
					OrderUserItem.AddShortageItem();
				}
				break;
			case UseRubyType.shortage_tools:
			case UseRubyType.shortage_explorertools:
				PlayerController.AddItemCount(m_TargetItemList[0], m_ToolCount);
				break;
			case UseRubyType.shortage_material_boat_repair:
			{
				ItemListParam itemList2 = GameController.sInstance.m_ItemList;
				List<int> list2 = new List<int>();
				if (itemList2.Param[(int)FisheryController.sInstance.m_UsingBoat].AnyThingShopType == ShopType.NONE)
				{
					list2.Add(itemList2.Param[(int)FisheryController.sInstance.m_UsingBoat].MaterialCount_0);
					list2.Add(itemList2.Param[(int)FisheryController.sInstance.m_UsingBoat].MaterialCount_1);
					list2.Add(itemList2.Param[(int)FisheryController.sInstance.m_UsingBoat].MaterialCount_2);
					list2.Add(itemList2.Param[(int)FisheryController.sInstance.m_UsingBoat].MaterialCount_3);
				}
				for (int j = 0; j < m_TargetItemList.Count; j++)
				{
					if (m_TargetItemList[j] != ItemList.NONE)
					{
						int num2 = list2[j] - PlayerController.GetItemCount(m_TargetItemList[j]);
						if (num2 > 0)
						{
							PlayerController.AddItemCount(m_TargetItemList[j], num2);
						}
					}
				}
				FisheryManager.StartRepairBoat();
				break;
			}
			case UseRubyType.buy_money:
				PlayerController.AddMoney(m_AddCoinCount);
				PlayerController.AddDummyMoney(m_AddCoinCount);
				break;
			case UseRubyType.shortage_material:
			{
				foreach (var ingredient in ProcessingFacilityManager.RecipeIngredients(FacilityUI.m_TargetItem))
				{
					if (ingredient.Key == ItemList.NONE) continue;
					int missing = ingredient.Value - PlayerController.GetItemCount(ingredient.Key);
					if (missing > 0) PlayerController.AddItemCount(ingredient.Key, missing);
				}
				FacilityUI.StartMakeItem();
				break;
			}
			}
		}
		if (Singleton<DialogManager>.I.ForefrontPanel != null && Singleton<DialogManager>.I.ForefrontPanel.name == "DialogSHOP")
		{
			UIController.CloseDialog(Singleton<DialogManager>.I.ForefrontPanel.name);
		}
		else
		{
			UIController.CloseDialog(base.name);
		}
	}

	public void SendSkipTImeActionLog(bool isSkipAll, string useRuby)
	{
		switch (m_UseRubyType)
		{
		case UseRubyType.skiptime_crops:
			if (Field != null)
			{
				Field.SendSkipTimeActionLog(isSkipAll, useRuby);
			}
			break;
		case UseRubyType.skiptime_flowers:
			if (m_FlowerBed != null)
			{
				m_FlowerBed.SendSkipTimeActionLog(isSkipAll, useRuby);
			}
			break;
		case UseRubyType.skiptime_explorer:
			if (m_Explorer != null)
			{
				m_Explorer.SendSkipTimeActionLog(isSkipAll, useRuby, m_UseRubyType);
			}
			break;
		case UseRubyType.skiptime_fishery:
		case UseRubyType.skiptime_repair_boat:
			if (m_Fishery != null)
			{
				m_Fishery.SendSkipTimeActionLog(isSkipAll, useRuby, m_UseRubyType);
			}
			break;
		case UseRubyType.skiptime_fruit:
			if (Tree != null)
			{
				Tree.SendSkipTimeActionLog(isSkipAll, useRuby);
			}
			break;
		case UseRubyType.skiptime_animal:
			if (Animal != null)
			{
				Animal.SendSkipTimeActionLog(isSkipAll, useRuby);
			}
			break;
		case UseRubyType.skiptime_goods:
		case UseRubyType.skiptime_fishingbait:
			if (FacilityUI != null)
			{
				FacilityUI.SendSkipTimeActionLog(isSkipAll, useRuby, m_UseRubyType);
			}
			break;
		case UseRubyType.skiptime_visitor:
			if (m_OrderLineMenuCat != null)
			{
				m_OrderLineMenuCat.SendSkipTimeActionLog(isSkipAll, useRuby);
			}
			break;
		case UseRubyType.skiptime_visitor_event:
			if (m_OrderLineMenuFunassyi != null)
			{
				m_OrderLineMenuFunassyi.SendSkipTimeActionLog(isSkipAll, useRuby);
			}
			if (m_OrderLineMenuGachapin != null)
			{
				m_OrderLineMenuGachapin.SendSkipTimeActionLog(isSkipAll, useRuby);
			}
			if (m_OrderLineMenuMukku != null)
			{
				m_OrderLineMenuMukku.SendSkipTimeActionLog(isSkipAll, useRuby);
			}
			break;
		case UseRubyType.skiptime_building:
			if (Facility != null)
			{
				Facility.SendSkipTimeActionLog(isSkipAll, useRuby, m_UseRubyType);
			}
			if (m_Amuse != null)
			{
				m_Amuse.SendSkipTimeActionLog(isSkipAll, useRuby, m_UseRubyType);
			}
			break;
		case UseRubyType.skiptime_extendfield:
			if (ExtendField != null)
			{
				ExtendField.SendSkipTimeActionLog(isSkipAll, useRuby);
			}
			break;
		case UseRubyType.skiptime_fishingrod:
			if (m_FishingRodDialog != null)
			{
				m_FishingRodDialog.SendSkipTimeActionLog(isSkipAll, useRuby, m_TargetItemList[0]);
			}
			break;
		case UseRubyType.shortage_material:
		case UseRubyType.shortage_orderitem:
		case UseRubyType.shortage_tools:
		case UseRubyType.shortage_explorertools:
		case UseRubyType.shortage_material_boat_repair:
		case UseRubyType.shopitem_decoparts:
		case UseRubyType.buy_money:
		case UseRubyType.extend_facilitybox:
		case UseRubyType.extend_animalbox:
		case UseRubyType.buy_animal:
		case UseRubyType.buy_fishingrod:
			break;
		}
	}

	public void SendAddFacilityCountActionLog(string useRuby)
	{
		UseRubyType useRubyType = m_UseRubyType;
		if (useRubyType == UseRubyType.extend_facilitybox && FacilityUI != null)
		{
			FacilityUI.SendAddSpaceActionLog(useRuby);
		}
	}

	public bool IsSkiptimeAllType(UseRubyType type)
	{
		switch (type)
		{
		case UseRubyType.skiptime_crops:
		case UseRubyType.skiptime_fruit:
		case UseRubyType.skiptime_animal:
		case UseRubyType.skiptime_goods:
		case UseRubyType.skiptime_visitor:
		case UseRubyType.skiptime_fishingbait:
		case UseRubyType.skiptime_flowers:
			return true;
		default:
			return false;
		}
	}

	public int GetSkiptimeAllRubyCount()
	{
		int rubyCount = 0;
		List<ItemList> items = new List<ItemList>();
		switch (m_UseRubyType)
		{
		case UseRubyType.skiptime_crops:
			if (!(Field != null))
			{
				break;
			}
			foreach (Transform item in GameController.sInstance.m_FieldBox.transform)
			{
				FieldManager component4 = item.GetComponent<FieldManager>();
				if (component4 != null && Field.m_GrowItem.ToString() == component4.m_GrowItem.ToString())
				{
					int remainingTime4 = component4.GetRemainingTime();
					if (remainingTime4 > 0)
					{
						rubyCount += GameController.getShortageRubyCount(remainingTime4);
						items.Add(component4.m_GrowItem);
					}
				}
			}
			SetButtonItemSprite(items);
			break;
		case UseRubyType.skiptime_flowers:
			if (!(m_FlowerBed != null))
			{
				break;
			}
			foreach (Transform item2 in GameController.sInstance.m_FlowerBedBox.transform)
			{
				FlowerBedManager component2 = item2.GetComponent<FlowerBedManager>();
				if (component2 != null && m_FlowerBed.m_GrowItem.ToString() == component2.m_GrowItem.ToString())
				{
					int remainingTime2 = component2.GetRemainingTime();
					if (remainingTime2 > 0)
					{
						rubyCount += GameController.getShortageRubyCount(remainingTime2);
						items.Add(component2.m_GrowItem);
					}
				}
			}
			SetButtonItemSprite(items);
			break;
		case UseRubyType.skiptime_fruit:
			if (!(Tree != null))
			{
				break;
			}
			foreach (Transform item3 in GameController.sInstance.m_ValuableTreeBox.transform)
			{
				TreeManager component3 = item3.GetComponent<TreeManager>();
				if (component3 != null && component3.m_GrowItem.ToString() == Tree.m_GrowItem.ToString())
				{
					int remainingTime3 = component3.GetRemainingTime();
					if (remainingTime3 > 0)
					{
						rubyCount += GameController.getShortageRubyCount(remainingTime3);
						items.Add(component3.m_GrowItem);
					}
				}
			}
			SetButtonItemSprite(items);
			break;
		case UseRubyType.skiptime_animal:
		{
			if (!(Animal != null))
			{
				break;
			}
			Transform transform = null;
			switch (Animal.m_AnimalType)
			{
			case AnimalManager.AnimalType.CHICKEN:
				transform = GameController.sInstance.m_ChickenCoopBox.transform;
				break;
			case AnimalManager.AnimalType.BEE:
				transform = GameController.sInstance.m_ApiaryBox.transform;
				break;
			case AnimalManager.AnimalType.COW:
				transform = GameController.sInstance.m_CowPastureBox.transform;
				break;
			case AnimalManager.AnimalType.PIG:
				transform = GameController.sInstance.m_PigPenBox.transform;
				break;
			}
			foreach (Transform item4 in transform)
			{
				Transform transform3 = item4.Find("GameObject");
				if (!(transform3 != null))
				{
					continue;
				}
				foreach (Transform item5 in transform3)
				{
					AnimalManager component = item5.GetComponent<AnimalManager>();
					if (component != null && component.m_AnimalType == Animal.m_AnimalType)
					{
						int remainingTime = component.GetRemainingTime();
						if (remainingTime > 0)
						{
							rubyCount += GameController.getShortageRubyCount(remainingTime);
							items.Add(component.m_GrowItem);
						}
					}
				}
			}
			SetButtonItemSprite(items);
			break;
		}
		case UseRubyType.skiptime_goods:
		case UseRubyType.skiptime_fishingbait:
		{
			if (!(FacilityUI != null) || !(FacilityUI.m_FacilityManager != null))
			{
				break;
			}
			bool flag = true;
			foreach (float waitTime in FacilityUI.m_FacilityManager.m_WaitTimeList)
			{
				float num = waitTime;
				if (flag)
				{
					rubyCount += GameController.getShortageRubyCount((long)FacilityUI.m_FacilityManager.m_WaitTime - (long)FacilityUI.m_FacilityManager.m_DeltaTime);
					flag = false;
				}
				else if ((int)num > 0)
				{
					rubyCount += GameController.getShortageRubyCount((long)num);
				}
			}
			SetButtonItemSprite(FacilityUI.m_FacilityManager.GetWaitItemList());
			break;
		}
		case UseRubyType.skiptime_visitor:
		{
			if (!(m_OrderLineMenuCat != null))
			{
				break;
			}
			List<OrderLineMenuCat> normalOrder = UIController.GetDialog<OrderLineDialog>("DialogOrderLine").m_NormalOrder;
			normalOrder.ForEach((OrderLineMenuCat menu) =>
			{
				if (menu.m_TimeCountFlag)
				{
					rubyCount += GameController.getShortageRubyCount(-1 * GameController.GetDiffTime(menu.m_RevisitTime));
					items.Add(ItemList.NYANKO);
				}
			});
			SetButtonItemSprite(items);
			break;
		}
		case UseRubyType.skiptime_visitor_event:
		{
			if (m_OrderLineMenuFunassyi != null)
			{
				List<OrderLineMenuFunassyi> list = new List<OrderLineMenuFunassyi>();
				list.Add(UIController.GetDialog<OrderLineDialog>("DialogOrderLine").m_FunaOrder);
				List<OrderLineMenuFunassyi> list2 = list;
				list2.ForEach((OrderLineMenuFunassyi menu) =>
				{
					if (menu.m_TimeCountFlag)
					{
						rubyCount += GameController.getShortageRubyCount(-1 * GameController.GetDiffTime(menu.m_RevisitTime));
						items.Add(ItemList.NONE);
					}
				});
				SetButtonItemSprite(items);
			}
			if (m_OrderLineMenuGachapin != null)
			{
				List<OrderLineMenuGachapin> list3 = new List<OrderLineMenuGachapin>();
				list3.Add(UIController.GetDialog<OrderLineDialog>("DialogOrderLine").m_GachapinOrder);
				List<OrderLineMenuGachapin> list4 = list3;
				list4.ForEach((OrderLineMenuGachapin menu) =>
				{
					if (menu.m_TimeCountFlag)
					{
						rubyCount += GameController.getShortageRubyCount(-1 * GameController.GetDiffTime(menu.m_RevisitTime));
						items.Add(ItemList.NONE);
					}
				});
				SetButtonItemSprite(items);
			}
			if (!(m_OrderLineMenuMukku != null))
			{
				break;
			}
			List<OrderLineMenuMukku> list5 = new List<OrderLineMenuMukku>();
			list5.Add(UIController.GetDialog<OrderLineDialog>("DialogOrderLine").m_MukkuOrder);
			List<OrderLineMenuMukku> list6 = list5;
			list6.ForEach((OrderLineMenuMukku menu) =>
			{
				if (menu.m_TimeCountFlag)
				{
					rubyCount += GameController.getShortageRubyCount(-1 * GameController.GetDiffTime(menu.m_RevisitTime));
					items.Add(ItemList.NONE);
				}
			});
			SetButtonItemSprite(items);
			break;
		}
		default:
			return 0;
		case UseRubyType.skiptime_explorer:
		case UseRubyType.skiptime_fishery:
		case UseRubyType.skiptime_repair_boat:
			break;
		}
		return rubyCount;
	}

	private void SetButtonItemSprite(List<ItemList> itemlist)
	{
		if (itemlist.Count <= 0)
		{
			return;
		}
		ItemIconSprite component = m_SkipTimeButtonList.transform.Find("ButtonOK/ItemSprite").GetComponent<ItemIconSprite>();
		exSprite component2 = component.GetComponent<exSprite>();
		if (itemlist[0] == ItemList.NONE)
		{
			component2.color = Color.clear;
		}
		else if (itemlist[0] == ItemList.NYANKO)
		{
			if (component2.color == Color.white)
			{
				component2.color = CatLooks.GetRandomCatColor();
			}
			component.SetSprite(itemlist[0]);
		}
		else
		{
			component2.color = Color.white;
			component.SetSprite(itemlist[0]);
		}
		List<ItemIconSprite> list = new List<ItemIconSprite>();
		foreach (Transform item in m_SkipTimeButtonList.transform.Find("ButtonOKAll/Items"))
		{
			ItemIconSprite component3 = item.GetComponent<ItemIconSprite>();
			if (component3 != null)
			{
				list.Add(component3);
				component3.gameObject.SetActive(false);
			}
		}
		list.Sort((ItemIconSprite a, ItemIconSprite b) => string.Compare(a.name, b.name));
		for (int num = 0; num < itemlist.Count && num < list.Count; num++)
		{
			exSprite component4 = list[num].GetComponent<exSprite>();
			if (itemlist[num] == ItemList.NYANKO)
			{
				if (component4.color == Color.white)
				{
					component4.color = CatLooks.GetRandomCatColor();
				}
			}
			else
			{
				component4.color = Color.white;
			}
			list[num].SetSprite(itemlist[num]);
			list[num].gameObject.SetActive(true);
		}
		ItemIconSprite component5 = m_SkipTimeSingleButtonList.transform.Find("ButtonOK/ItemSprite").GetComponent<ItemIconSprite>();
		exSprite component6 = component5.GetComponent<exSprite>();
		if (itemlist[0] == ItemList.NONE)
		{
			component6.color = Color.clear;
		}
		else if (itemlist[0] == ItemList.NYANKO)
		{
			if (component6.color == Color.white)
			{
				component6.color = CatLooks.GetRandomCatColor();
			}
			component5.SetSprite(itemlist[0]);
		}
		else
		{
			component6.color = Color.white;
			component5.SetSprite(itemlist[0]);
		}
	}

	private void ResetAllManager()
	{
		m_UseRubyType = UseRubyType.NONE;
		m_ConfirmedRecipe = ItemList.NONE;
		m_IsPushOkButton = false;
		Field = null;
		m_FlowerBed = null;
		m_Explorer = null;
		Animal = null;
		Tree = null;
		Facility = null;
		FacilityUI = null;
		m_Amuse = null;
		m_OrderLineMenuCat = null;
		m_OrderLineMenuFunassyi = null;
		m_OrderLineMenuGachapin = null;
		m_OrderLineMenuMukku = null;
		OrderUserItem = null;
		ExtendField = null;
		ExtendBuilding = null;
		m_FishingRodDialog = null;
		m_Fishery = null;
	}

	public override bool IsMoneyEnable()
	{
		return true;
	}
}
