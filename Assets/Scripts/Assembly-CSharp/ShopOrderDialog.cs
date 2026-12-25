using System.Collections.Generic;
using DynamicAtlas;
using UnityEngine;

public class ShopOrderDialog : DialogBase
{
	public enum AnimationType
	{
		start = 0,
		clear = 1,
		tap = 2,
		usual = 3,
		clearCampaign = 4,
		stop = 5
	}

	private const float m_GetAxRate = 0.025f;

	private const float m_GetPickaxeRate = 0.025f;

	private readonly Color COIN_CAMPAIGN_COLOR = new Color(1f, 4f / 15f, 114f / 255f, 1f);

	private readonly Color DEFAULT_SHOP_LABEL_COLOR_BLUE = new Color(77f / 255f, 196f / 255f, 1f, 1f);

	private readonly Color DEFAULT_SHOP_LABEL_COLOR_RED = new Color(1f, 98f / 255f, 146f / 255f, 1f);

	private readonly Color EVENT_SHOP_LABEL_COLOR = new Color(77f / 255f, 196f / 255f, 1f, 1f);

	public new static ShopOrderDialog sInstance;

	public exSprite[] m_CatBodySprite;

	public exSprite m_CatEye;

	public exSprite m_GachapinLeftEye;

	public exSprite m_GachapinRightEye;

	public exSprite m_MukkuLeftEye;

	public exSprite m_MukkuRightEye;

	public exSprite m_OrderItemSprite;

	public Transform[] m_OrderSpriteBase;

	public TextMeshHelper[] m_OrderCountFont;

	public Transform[] m_OrderAddCounter;

	public Transform m_VisitorCat;

	public Transform m_ClerkCat;

	public Transform m_VisitorFunassyi;

	public Transform m_VisitorGachapin;

	public Transform m_VisitorMukku;

	public exSpriteBorder m_OrderMemoBorder;

	public Transform m_UnderLine;

	public TextMeshHelper m_MoneyCount;

	public TextMeshHelper m_ExpCount;

	public GameObject[] m_ItemCheckMark;

	public TextMeshHelper m_ClearMoneyAnimationFont;

	public TextMeshHelper m_ClearMoneyCampaignAnimationFont;

	private bool m_CuteEyeFlag;

	public string m_SelectCatName;

	public TextMeshHelper m_MemoTitle;

	public exSprite[] m_ShopItemSprite;

	public exSprite[] m_SoldOutItemSprite;

	public OrderUserItem[] m_ShopItemCount;

	public List<GameObject> m_UseItemObjList;

	public Transform m_KagoCollider;

	public Animation m_KagoAnimation;

	public bool m_StartDelayFlag;

	public bool m_ClearDelayFlag;

	public bool m_ByeByeDelayFlag;

	private float m_DelayTimer;

	private float m_ClearDelayTime = 4f;

	private int[] m_ItemCount = new int[4];

	private int[] m_NeedItemCount = new int[4];

	public Transform m_BagPrefab;

	public GameObject m_SpecialItemInfo;

	public GameObject m_BonusMoney;

	public GameObject m_BonusExperience;

	private List<OrderShopModel.SpecialPresent> m_SpecialItemList = new List<OrderShopModel.SpecialPresent>();

	public GameObject m_GetSpecialItemObj;

	public GameObject[] m_GetSpecialItemCounts;

	public List<GameObject> m_SpecialItems = new List<GameObject>();

	public GameObject[] m_SpecialItemIcon;

	public Transform m_OrderListButton;

	private OrderShopCharaManager m_LastSetOrderCat;

	public int m_LastSetOrderId;

	private List<exSprite> m_LoadSprite = new List<exSprite>();

	private float m_MoneyTimer;

	private float m_ExpTimer;

	protected override void StartOpen()
	{
		sInstance = this;
		m_OrderListButton = UIController.sInstance.m_OrderLineButton.transform;
		m_OrderListButton.localPosition = new Vector3(m_OrderListButton.localPosition.x, m_OrderListButton.localPosition.y, base.transform.localPosition.z - 5f);
		m_MemoTitle.SetTextByKeyString("NORMAL_MEMO_TITLE", true, string.Empty);
		foreach (Transform item in m_KagoCollider)
		{
			Object.Destroy(item.gameObject);
		}
		if (OrderAddMoney.sInstance != null)
		{
			OrderAddMoney.sInstance.ResetAnimation();
		}
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
		TutorialController.OnOrderShopFinishOpen(m_LastSetOrderCat);
		OrderAddMoney.sInstance.m_AlreadyAddMoneyFlag = false;
		GameController.CameraFarOff();
	}

	protected override void Opened()
	{
		CheckTouch();
		if (m_StartDelayFlag)
		{
			m_DelayTimer += Time.deltaTime;
			if (m_DelayTimer >= 1.5f)
			{
				m_DelayTimer = 0f;
				m_StartDelayFlag = false;
			}
		}
		if (m_ClearDelayFlag)
		{
			m_DelayTimer += Time.deltaTime;
			if (m_DelayTimer >= m_ClearDelayTime)
			{
				m_SelectCatName = string.Empty;
				ShopOrderManager.sInstance.ClearOrderFieldAction();
				UIController.CloseDialog(base.name);
			}
		}
		else if (!OrderAddMoney.sInstance.m_AlreadyAddMoneyFlag)
		{
			UsualAnimationCheck();
		}
		OrderListIconCheck();
	}

	protected override void StartClose()
	{
		GameController.CameraFarOn();
		m_LoadSprite.Clear();
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		StopClearAnimation();
		foreach (GameObject useItemObj in m_UseItemObjList)
		{
			Object.Destroy(useItemObj);
		}
		foreach (Transform item in m_KagoCollider)
		{
			Object.Destroy(item.gameObject);
		}
		exSprite[] shopItemSprite = m_ShopItemSprite;
		foreach (exSprite exSprite2 in shopItemSprite)
		{
			exSprite2.GetComponent<OrderUserItem>().ResetItemParam();
		}
		ShopOrderManager.sInstance.ResetItemCount();
		m_UseItemObjList.Clear();
		m_DelayTimer = 0f;
		m_StartDelayFlag = false;
		m_ClearDelayFlag = false;
		m_SelectCatName = string.Empty;
		OrderAddMoney.sInstance.ResetMoneyCounterPos();
		m_OrderListButton.position = m_OrderListButton.GetComponent<ScreenPlacement>().m_DefaultPosition;
		foreach (GameObject specialItem in m_SpecialItems)
		{
			if (specialItem != null && specialItem.GetComponent<UISpecialItemManager>().m_MoneyCount > 0 && !specialItem.GetComponent<UISpecialItemManager>().m_AddDummyMoneyFlag)
			{
				specialItem.GetComponent<UISpecialItemManager>().m_AddDummyMoneyFlag = true;
				PlayerController.AddDummyMoney(specialItem.GetComponent<UISpecialItemManager>().m_MoneyCount);
			}
			Object.Destroy(specialItem);
		}
		m_OrderListButton.GetComponent<exSprite>().color = Color.white;
		m_OrderListButton.Find("Icon").GetComponent<exSprite>().color = Color.white;
		m_OrderListButton.GetComponent<BoxCollider>().enabled = true;
		if (m_VisitorCat.gameObject.activeSelf)
		{
			SetVisitorCatFace("Normal");
		}
		else if (m_VisitorGachapin.gameObject.activeSelf)
		{
			SetGachapinFace("Normal");
		}
		else if (m_VisitorMukku.gameObject.activeSelf)
		{
			SetMukkuFace("Normal");
		}
		base.gameObject.SetActive(false);
		foreach (Transform item2 in m_BagPrefab)
		{
			Object.Destroy(item2.gameObject);
		}
		if (OrderAddMoney.sInstance != null)
		{
			OrderAddMoney.sInstance.ResetAnimation();
		}
		TutorialController.OnCloseShopOrderDialog();
	}

	private void ResetDialog()
	{
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "SpecialItemCollider":
			m_SpecialItemInfo.SetActive(true);
			m_SpecialItemInfo.GetComponent<Animation>().Play("PopSpecialPresentInformation");
			break;
		}
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "SpecialItemCollider":
			m_SpecialItemInfo.SetActive(false);
			break;
		case "CloseButton":
			if (!TutorialController.PlayingOrderTutorial())
			{
				if (m_ClearDelayFlag)
				{
					OrderAddMoney.sInstance.AddMoneyCounter();
					ShopOrderManager.sInstance.ClearOrderFieldAction();
					m_ClearDelayFlag = false;
				}
				m_SelectCatName = string.Empty;
				UIController.CloseDialog(base.name);
				m_SpecialItemInfo.SetActive(false);
			}
			break;
		case "Casher":
			iButton.GetComponent<Animation>().Play("Casher_tapAnimation");
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Casher);
			break;
		case "KagoCollider":
			m_KagoAnimation.Play("Kago_tapAnimation");
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BasketTap);
			break;
		case "ClerkCat":
			UIAnimation(AnimationType.tap.ToString(), iButton.transform, true);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CatVoice4);
			break;
		case "Cat":
			UIAnimation(AnimationType.tap.ToString(), iButton.transform, true);
			EL_Singleton<SoundManager>.GetInstance().Play(m_LastSetOrderCat.VoidId);
			break;
		case "Funassyi":
			UIAnimation(AnimationType.tap.ToString(), iButton.transform, true);
			EL_Singleton<SoundManager>.GetInstance().Play(FunassyiSettings.I.GetSEOpenOrderDialog());
			break;
		case "Gachapin":
			UIAnimation(AnimationType.tap.ToString(), iButton.transform, true);
			EL_Singleton<SoundManager>.GetInstance().Play(GachapinSettings.I.GetTapSEInOrderDialog());
			break;
		case "Mukku":
			UIAnimation(AnimationType.tap.ToString(), iButton.transform, true);
			EL_Singleton<SoundManager>.GetInstance().Play(MukkuSettings.I.GetTapSEInOrderDialog());
			break;
		case "HurtButton":
			UIController.OpenDialog("DialogShopLevel");
			break;
		}
	}

	public OrderShopCharaManager GetOrderCat()
	{
		return m_LastSetOrderCat;
	}

	public bool IsOrderCharaFunassyi()
	{
		return m_LastSetOrderCat.GetComponent<OrderShopFunassyiManager>() != null;
	}

	public bool IsOrderCharaGachapin()
	{
		return m_LastSetOrderCat.GetComponent<OrderShopGachapinManager>() != null;
	}

	public bool IsOrderCharaMukku()
	{
		return m_LastSetOrderCat.GetComponent<OrderShopMukkuManager>() != null;
	}

	public bool IsOrderEventCharacter()
	{
		return IsOrderCharaFunassyi() || IsOrderCharaGachapin() || IsOrderCharaMukku();
	}

	private void FixedUpdate()
	{
		for (int i = 0; i < m_LoadSprite.Count; i++)
		{
			if (m_LoadSprite[i].IsLoadComplete())
			{
				DynamicSpriteManager.NotifyBlitComplete(m_LoadSprite[i]);
				m_LoadSprite[i].GetComponent<Renderer>().enabled = true;
				m_LoadSprite.Remove(m_LoadSprite[i]);
				i--;
			}
		}
	}

	public void SetOrder(OrderShopCharaManager cat)
	{
		m_LastSetOrderCat = cat;
		m_LastSetOrderId = cat.m_OrderId;
		Tutorial_ExtendsOrder.SetOrder(cat);
		m_SelectCatName = cat.transform.name;
		OrderAddMoney.sInstance.ResetMoneyCounterPos();
		exSprite[] shopItemSprite = m_ShopItemSprite;
		foreach (exSprite exSprite2 in shopItemSprite)
		{
			exSprite2.GetComponent<OrderUserItem>().ResetItemParam();
		}
		ShopOrderManager.sInstance.ResetItemCount();
		m_UseItemObjList.Clear();
		exSprite[] catBodySprite = m_CatBodySprite;
		foreach (exSprite exSprite3 in catBodySprite)
		{
			exSprite3.color = cat.m_CatLooks.m_Color;
		}
		if (cat.gameObject.GetComponent<OrderShopFunassyiManager>() != null)
		{
			SetFunassyiLooks(cat);
		}
		else if (cat.gameObject.GetComponent<OrderShopGachapinManager>() != null)
		{
			SetGachapinLooks(cat);
		}
		else if (cat.gameObject.GetComponent<OrderShopMukkuManager>() != null)
		{
			SetMukkuLooks(cat);
		}
		else
		{
			SetCatLooks(cat);
		}
		m_SpecialItemList = cat.m_SpecialItemList;
		OrderList orderList = GameController.sInstance.m_OrderList;
		int orderId = cat.m_OrderId;
		int num = 0;
		num += (SetOrderItemSprite(0, orderList.Param[orderId].Order_0, orderList.Param[orderId].OrderCount_0) ? 1 : 0);
		num += (SetOrderItemSprite(1, orderList.Param[orderId].Order_1, orderList.Param[orderId].OrderCount_1) ? 1 : 0);
		num += (SetOrderItemSprite(2, orderList.Param[orderId].Order_2, orderList.Param[orderId].OrderCount_2) ? 1 : 0);
		num += (SetOrderItemSprite(3, orderList.Param[orderId].Order_3, orderList.Param[orderId].OrderCount_3) ? 1 : 0);
		int num2 = 0;
		foreach (OrderShopModel.SpecialPresent specialItem in cat.m_SpecialItemList)
		{
			if (specialItem.ItemId != -1)
			{
				num2++;
			}
		}
		switch (num)
		{
		case 1:
			m_OrderSpriteBase[0].localPosition = new Vector3(-100f, -180f, -2f);
			m_UnderLine.localPosition = new Vector3(0f, -300f, -0.1f);
			m_OrderMemoBorder.height = ((num2 < 2) ? 300f : 340f);
			break;
		case 2:
			m_OrderSpriteBase[0].localPosition = new Vector3(-100f, -130f, -2f);
			m_OrderSpriteBase[1].localPosition = new Vector3(-100f, -230f, -2f);
			m_UnderLine.localPosition = new Vector3(0f, -300f, -0.1f);
			m_OrderMemoBorder.height = ((num2 < 2) ? 300f : 340f);
			break;
		case 3:
			m_OrderSpriteBase[0].localPosition = new Vector3(-100f, -130f, -2f);
			m_OrderSpriteBase[1].localPosition = new Vector3(-100f, -210f, -2f);
			m_OrderSpriteBase[2].localPosition = new Vector3(-100f, -290f, -2f);
			m_UnderLine.localPosition = new Vector3(0f, -375f, -0.1f);
			m_OrderMemoBorder.height = ((num2 < 2) ? 350f : 390f);
			break;
		case 4:
			m_OrderSpriteBase[0].localPosition = new Vector3(-100f, -110f, -2f);
			m_OrderSpriteBase[1].localPosition = new Vector3(-100f, -180f, -2f);
			m_OrderSpriteBase[2].localPosition = new Vector3(-100f, -250f, -2f);
			m_OrderSpriteBase[3].localPosition = new Vector3(-100f, -320f, -2f);
			m_UnderLine.localPosition = new Vector3(0f, -375f, -0.1f);
			m_OrderMemoBorder.height = ((num2 < 2) ? 350f : 390f);
			break;
		}
		for (int k = 0; k < m_ItemCount.Length; k++)
		{
			m_ItemCount[k] = 0;
		}
		int orderMoney = ShopOrderManager.sInstance.GetOrderMoney();
		int experiencePoint = orderList.Param[orderId].ExperiencePoint;
		SetMemoIncentiveCount(orderMoney, experiencePoint, cat);
		m_LoadSprite.Clear();
		for (int l = 0; l < m_SpecialItemIcon.Length; l++)
		{
			if (!OrderShopCharaManager.m_certainlyGetSpecialItem && cat.m_SpecialItemList.Count > l && cat.m_SpecialItemList[l].ItemId != -1)
			{
				OrderShopModel.SpecialPresent specialPresent = cat.m_SpecialItemList[l];
				ItemList objectName = GameController.sInstance.m_ItemList.Param[specialPresent.ItemId].ObjectName;
				m_SpecialItemIcon[l].gameObject.SetActive(true);
				Transform transform = m_SpecialItemIcon[l].transform.Find("Item");
				Transform transform2 = m_SpecialItemIcon[l].transform.Find("Item_Coin");
				transform2.gameObject.SetActive(false);
				ItemIconSprite component = transform.GetComponent<ItemIconSprite>();
				exSprite component2 = transform.GetComponent<exSprite>();
				if (!specialPresent.HideIcon)
				{
					component.SetSprite(objectName);
					component2.CancelLoad();
					if (component2 != null)
					{
						SpriteUtility.SetItemSprite(component2, objectName);
					}
				}
				else
				{
					component.SetImage("PresentBoxRed");
					component2.CancelLoad();
					if (component2 != null)
					{
						SpriteUtility.SetSpriteFromName(component2, "PresentBoxRed");
					}
				}
				if (component2 != null)
				{
					component2.LoadDynamicSprite();
					component2.GetComponent<Renderer>().enabled = false;
					if (!m_LoadSprite.Contains(component2))
					{
						m_LoadSprite.Add(component2);
					}
				}
				ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)objectName];
				int eventId = innerClass.EventId;
				if (eventId > 0)
				{
					m_SpecialItemIcon[l].GetComponent<exSprite>().color = EVENT_SHOP_LABEL_COLOR;
					component.SetScale(new Vector2(57f, 57f));
					m_GetSpecialItemCounts[l].SetActive(true);
					m_GetSpecialItemCounts[l].transform.Find("Count").GetComponent<TextMeshHelper>().SetText(specialPresent.ItemCount.ToString());
				}
				else if (FlowerBedSettingsUtil.I.FlowerSeedList.Contains(objectName))
				{
					m_GetSpecialItemCounts[l].SetActive(true);
					m_GetSpecialItemCounts[l].transform.Find("Count").GetComponent<TextMeshHelper>().SetText(specialPresent.ItemCount.ToString());
				}
				else
				{
					m_GetSpecialItemCounts[l].SetActive(false);
					m_SpecialItemIcon[l].GetComponent<exSprite>().color = ((l != 0) ? DEFAULT_SHOP_LABEL_COLOR_RED : DEFAULT_SHOP_LABEL_COLOR_BLUE);
				}
				transform.gameObject.SetActive(true);
				foreach (Transform item in m_SpecialItemInfo.transform)
				{
					switch (item.name)
					{
					case "Hurt":
						item.Find("Count").GetComponent<TextMeshHelper>().SetText((ShopLevelController.GetShopLevel() + 1).ToString());
						break;
					case "Item_0":
						item.localPosition = ((m_SpecialItemList.Count != 1) ? new Vector3(-30f, 0f, -1f) : new Vector3(60f, 0f, -1f));
						item.gameObject.SetActive(true);
						item.Find("ItemIcon").GetComponent<ItemIconSprite>().SetSprite(objectName);
						item.Find("ItemCount").GetComponent<TextMeshHelper>().SetText(specialPresent.ItemCount.ToString());
						break;
					case "Item_1":
						if (m_SpecialItemList.Count >= 2)
						{
							item.localPosition = new Vector3(140f, 0f, -1f);
							item.gameObject.SetActive(true);
							item.Find("ItemIcon").GetComponent<ItemIconSprite>().SetSprite(objectName);
							item.Find("ItemCount").GetComponent<TextMeshHelper>().SetText(specialPresent.ItemCount.ToString());
						}
						else
						{
							item.gameObject.SetActive(false);
						}
						break;
					case "Title":
						item.GetComponent<TextMeshHelper>().SetTextByKeyString("SPECIAL_PRESENT_BONUS", true, string.Empty);
						break;
					}
				}
			}
			else
			{
				m_SpecialItemIcon[l].gameObject.SetActive(false);
			}
		}
		UIAnimation(AnimationType.start.ToString(), base.transform);
		m_StartDelayFlag = true;
	}

	private void SetMemoIncentiveCount(int baseMoney, int baseExp, OrderShopCharaManager cat)
	{
		m_MoneyCount.SetText(baseMoney.ToString());
		m_ExpCount.SetText(baseExp.ToString());
		if (EventController.IS_COIN_INCREASE_CAMPAIGN)
		{
			m_MoneyCount.Color = COIN_CAMPAIGN_COLOR;
			m_MoneyCount.SetColor(COIN_CAMPAIGN_COLOR);
		}
		else if (EventController.IS_ORDER_REWARD_BONUS_EVENT && EventController.IsOrderRewardBonusEvent(cat.m_OrderId))
		{
			m_MoneyCount.Color = COIN_CAMPAIGN_COLOR;
			m_MoneyCount.SetColor(COIN_CAMPAIGN_COLOR);
		}
		else if (IsOrderEventCharacter())
		{
			m_MoneyCount.Color = COIN_CAMPAIGN_COLOR;
			m_MoneyCount.SetColor(COIN_CAMPAIGN_COLOR);
		}
		else
		{
			m_MoneyCount.Color = Color.black;
			m_MoneyCount.SetColor(Color.black);
		}
		m_ClearMoneyAnimationFont.GetComponent<TextMesh>().characterSize = ((baseMoney > 99999) ? 16 : ((baseMoney > 9999) ? 16 : ((baseMoney <= 999) ? 16 : 16)));
		m_ClearMoneyAnimationFont.SetText(baseMoney.ToString());
		m_ClearMoneyCampaignAnimationFont.GetComponent<TextMesh>().characterSize = ((baseMoney > 99999) ? 16 : ((baseMoney > 9999) ? 16 : ((baseMoney <= 999) ? 16 : 16)));
		m_ClearMoneyCampaignAnimationFont.SetText(baseMoney.ToString());
	}

	private void MoneyBonusOnStart()
	{
		foreach (Transform item in m_BonusMoney.transform)
		{
			TextMeshHelper component = item.GetComponent<TextMeshHelper>();
			if (component != null)
			{
				component.SetAlpha(1f);
			}
			exSprite component2 = item.GetComponent<exSprite>();
			if (component2 != null)
			{
				component2.color = Color.white;
			}
			item.gameObject.SetActive(true);
		}
	}

	private void MoneyBonusOnUpdate()
	{
		m_MoneyTimer += Time.deltaTime;
		float num = (1f - m_MoneyTimer) / 0.3f;
		if (!(m_MoneyTimer > 0.7f))
		{
			return;
		}
		foreach (Transform item in m_BonusMoney.transform)
		{
			TextMeshHelper component = item.GetComponent<TextMeshHelper>();
			if (component != null)
			{
				component.SetAlpha(num);
			}
			exSprite component2 = item.GetComponent<exSprite>();
			if (component2 != null)
			{
				component2.color = new Color(1f, 1f, 1f, num);
			}
		}
	}

	private void MoneyBonusOnCompleate(List<float> moneyList)
	{
		UIController.SetCountText(m_MoneyCount, 10f, moneyList[0], moneyList[1], null, null, 0f);
		foreach (Transform item in m_BonusMoney.transform)
		{
			item.gameObject.SetActive(false);
		}
	}

	private void ExpBonusOnStart()
	{
		foreach (Transform item in m_BonusExperience.transform)
		{
			TextMeshHelper component = item.GetComponent<TextMeshHelper>();
			if (component != null)
			{
				component.SetAlpha(1f);
			}
			exSprite component2 = item.GetComponent<exSprite>();
			if (component2 != null)
			{
				component2.color = Color.white;
			}
			item.gameObject.SetActive(true);
		}
	}

	private void ExpBonusOnUpdate()
	{
		m_ExpTimer += Time.deltaTime;
		float num = (1f - m_ExpTimer) / 0.3f;
		if (!(m_ExpTimer > 0.7f))
		{
			return;
		}
		foreach (Transform item in m_BonusExperience.transform)
		{
			TextMeshHelper component = item.GetComponent<TextMeshHelper>();
			if (component != null)
			{
				component.SetAlpha(num);
			}
			exSprite component2 = item.GetComponent<exSprite>();
			if (component2 != null)
			{
				component2.color = new Color(1f, 1f, 1f, num);
			}
		}
	}

	private void ExpBonusOnCompleate(List<float> expList)
	{
		UIController.SetCountText(m_ExpCount, 10f, expList[0], expList[1], null, null, 0f);
		foreach (Transform item in m_BonusExperience.transform)
		{
			item.gameObject.SetActive(false);
		}
	}

	private void SetCatLooks(OrderShopCharaManager cat)
	{
		ResetVisitorLooks();
		m_VisitorCat.gameObject.SetActive(true);
		foreach (Transform item in m_VisitorCat)
		{
			if (item.name == "Options")
			{
				foreach (Transform item2 in item)
				{
					if (cat.m_CatLooks.m_OptionList.Contains(item2.name))
					{
						item2.gameObject.SetActive(true);
						if (item2.name == "MABUTA")
						{
							item2.GetComponent<exSprite>().color = cat.m_CatLooks.m_Color;
						}
						else if (item2.name == "FLOWER_BASE")
						{
							item2.GetComponent<exSprite>().color = cat.m_CatLooks.m_FlowerColor;
						}
					}
					else
					{
						item2.gameObject.SetActive(false);
					}
				}
			}
			else
			{
				if (!(item.name == "Head"))
				{
					continue;
				}
				foreach (Transform item3 in item)
				{
					if (item3.name == "Eye")
					{
						m_CuteEyeFlag = cat.m_CatLooks.m_OptionList.Contains("CUTEEYE");
						exSprite component = item3.GetComponent<exSprite>();
						int index = ((!m_CuteEyeFlag) ? component.atlas.GetIndexByName("order_catFaceNormal") : component.atlas.GetIndexByName("order_catFaceNormalCatE"));
						component.SetSprite(component.atlas, index);
						break;
					}
				}
			}
		}
	}

	public void SetFunassyiLooks(OrderShopCharaManager funassyi)
	{
		ResetVisitorLooks();
		m_VisitorFunassyi.gameObject.SetActive(true);
	}

	public void SetGachapinLooks(OrderShopCharaManager gachapin)
	{
		ResetVisitorLooks();
		m_VisitorGachapin.gameObject.SetActive(true);
	}

	public void SetMukkuLooks(OrderShopCharaManager mukku)
	{
		ResetVisitorLooks();
		m_VisitorMukku.gameObject.SetActive(true);
	}

	private void ResetVisitorLooks()
	{
		m_VisitorCat.gameObject.SetActive(false);
		m_VisitorFunassyi.gameObject.SetActive(false);
		m_VisitorGachapin.gameObject.SetActive(false);
		m_VisitorMukku.gameObject.SetActive(false);
	}

	private void UIAnimation(string type, Transform parent, bool parentanimation = false)
	{
		if (parentanimation && parent.GetComponent<Animation>() != null)
		{
			string animation = parent.name + "_" + type + "Animation";
			if (parent.GetComponent<Animation>()[animation] != null && parent.gameObject.activeSelf)
			{
				parent.GetComponent<Animation>().Play(animation);
			}
		}
		foreach (Transform item in parent)
		{
			if (item.GetComponent<Animation>() != null)
			{
				string animation2 = item.name + "_" + type + "Animation";
				if (item.GetComponent<Animation>()[animation2] != null && item.gameObject.activeSelf)
				{
					item.GetComponent<Animation>().Play(animation2);
				}
				else if (type == "stop")
				{
					item.GetComponent<Animation>().Stop();
					if (item.GetComponent<Animation>()[item.name + "_clearAnimation"] != null)
					{
						item.GetComponent<Animation>()[item.name + "_clearAnimation"].time = 0f;
					}
					else if (item.GetComponent<Animation>()[item.name + "_clearCampaignAnimation"] != null)
					{
						item.GetComponent<Animation>()[item.name + "_clearCampaignAnimation"].time = 0f;
					}
				}
			}
			UIAnimation(type, item);
		}
	}

	private bool SetOrderItemSprite(int orderNum, ItemList item, int needCount)
	{
		m_NeedItemCount[orderNum] = needCount;
		m_OrderAddCounter[orderNum].gameObject.SetActive(false);
		m_ItemCheckMark[orderNum].gameObject.SetActive(false);
		if (item != ItemList.NONE)
		{
			m_OrderSpriteBase[orderNum].gameObject.SetActive(true);
			m_OrderSpriteBase[orderNum].GetComponent<ItemIconSprite>().SetSprite(item);
			m_OrderCountFont[orderNum].SetText(needCount.ToString());
			m_OrderAddCounter[orderNum].gameObject.SetActive(false);
			m_ShopItemCount[orderNum].SetItemParam(item, needCount, orderNum);
			m_ShopItemSprite[orderNum].GetComponent<ItemIconSprite>().SetSprite(item);
			m_ShopItemSprite[orderNum].transform.parent.gameObject.SetActive(true);
			m_SoldOutItemSprite[orderNum].GetComponent<ItemIconSprite>().SetSprite(item);
			return true;
		}
		m_OrderSpriteBase[orderNum].gameObject.SetActive(false);
		m_ShopItemSprite[orderNum].transform.parent.gameObject.SetActive(false);
		return false;
	}

	public void SetClearAnimation(float delay = 4f, int orderId = 1)
	{
		if (m_VisitorCat.gameObject.activeSelf)
		{
			SetVisitorCatFace("clear");
		}
		else if (m_VisitorGachapin.gameObject.activeSelf)
		{
			SetGachapinFace("clear");
		}
		else if (m_VisitorMukku.gameObject.activeSelf)
		{
			SetMukkuFace("clear");
		}
		if (EventController.IS_COIN_INCREASE_CAMPAIGN)
		{
			ClearCampaignAnimation(delay, orderId);
		}
		else if (EventController.IS_ORDER_REWARD_BONUS_EVENT && EventController.IsOrderRewardBonusEvent(orderId))
		{
			ClearCampaignAnimation(delay, orderId);
		}
		else if (m_VisitorCat.gameObject.activeSelf)
		{
			ClearAnimation(delay, orderId);
		}
		else if (m_VisitorFunassyi.gameObject.activeSelf)
		{
			ClearCampaignAnimation(delay, orderId);
		}
		else if (m_VisitorGachapin.gameObject.activeSelf)
		{
			ClearCampaignAnimation(delay, orderId);
		}
		else if (m_VisitorMukku.gameObject.activeSelf)
		{
			ClearCampaignAnimation(delay, orderId);
		}
		else
		{
			Debug.LogError("Invalid visitor.");
		}
		m_ClearDelayFlag = true;
	}

	private void ClearAnimation(float delay, int orderId)
	{
		UIAnimation(AnimationType.clear.ToString(), base.transform);
		m_ClearDelayTime = delay;
	}

	private void ClearCampaignAnimation(float delay, int orderId)
	{
		UIAnimation(AnimationType.clearCampaign.ToString(), base.transform);
		if (m_LastSetOrderCat.m_SpecialItemList.Count > 1)
		{
			m_ClearDelayTime = delay;
		}
		else
		{
			m_ClearDelayTime = delay + 1.5f;
		}
	}

	public void StopClearAnimation()
	{
		UIAnimation(AnimationType.stop.ToString(), base.transform);
	}

	public void SetVisitorCatFace(string type)
	{
		int num = 0;
		switch (type)
		{
		case "clear":
			num = m_CatEye.atlas.GetIndexByName((!m_CuteEyeFlag) ? "order_catFaceHappy" : "order_catFaceHappyCatE");
			break;
		default:
			num = m_CatEye.atlas.GetIndexByName((!m_CuteEyeFlag) ? "order_catFaceNormal" : "order_catFaceNormalCatE");
			break;
		}
		m_CatEye.SetSprite(m_CatEye.atlas, num);
	}

	public void SetGachapinFace(string type)
	{
		exAtlas atlas = m_GachapinLeftEye.atlas;
		switch (type)
		{
		case "clear":
			m_GachapinLeftEye.SetSprite(m_GachapinLeftEye.atlas, atlas.GetIndexByName("order_gachapin_eyeleft_smile"));
			m_GachapinRightEye.SetSprite(m_GachapinLeftEye.atlas, atlas.GetIndexByName("order_gachapin_eyeright_smile"));
			break;
		case "Normal":
			m_GachapinLeftEye.SetSprite(m_GachapinLeftEye.atlas, atlas.GetIndexByName("order_gachapin_eyeleft"));
			m_GachapinRightEye.SetSprite(m_GachapinLeftEye.atlas, atlas.GetIndexByName("order_gachapin_eyeright"));
			break;
		}
	}

	public void SetMukkuFace(string type)
	{
		exAtlas atlas = m_MukkuLeftEye.atlas;
		switch (type)
		{
		case "clear":
			m_MukkuLeftEye.SetSprite(m_MukkuLeftEye.atlas, atlas.GetIndexByName("order_mukku_eyeleft_smile"));
			m_MukkuRightEye.SetSprite(m_MukkuLeftEye.atlas, atlas.GetIndexByName("order_mukku_eyeright_smile"));
			break;
		case "Normal":
			m_MukkuLeftEye.SetSprite(m_MukkuLeftEye.atlas, atlas.GetIndexByName("order_mukku_eyeleft"));
			m_MukkuRightEye.SetSprite(m_MukkuLeftEye.atlas, atlas.GetIndexByName("order_mukku_eyeright"));
			break;
		}
	}

	public void AddItemCount(int orderNum, int count)
	{
		if (m_ClearDelayFlag)
		{
			return;
		}
		if (m_NeedItemCount[orderNum] != 0)
		{
			if (m_NeedItemCount[orderNum] > count)
			{
				m_ItemCheckMark[orderNum].gameObject.SetActive(false);
				m_OrderAddCounter[orderNum].gameObject.SetActive(true);
				m_OrderAddCounter[orderNum].Find("Count").GetComponent<TextMeshHelper>().SetText(count.ToString());
			}
			else
			{
				m_ItemCheckMark[orderNum].gameObject.SetActive(true);
				m_OrderAddCounter[orderNum].gameObject.SetActive(false);
			}
		}
		else
		{
			m_ItemCheckMark[orderNum].gameObject.SetActive(false);
			m_OrderAddCounter[orderNum].gameObject.SetActive(false);
		}
	}

	public void UsualAnimationCheck()
	{
		if (!m_VisitorCat.GetComponent<Animation>().isPlaying)
		{
			UIAnimation(AnimationType.usual.ToString(), m_VisitorCat, true);
		}
		if (!m_VisitorFunassyi.GetComponent<Animation>().isPlaying)
		{
			UIAnimation(AnimationType.usual.ToString(), m_VisitorFunassyi, true);
		}
		if (!m_VisitorGachapin.GetComponent<Animation>().isPlaying)
		{
			UIAnimation(AnimationType.usual.ToString(), m_VisitorGachapin, true);
		}
		if (!m_VisitorMukku.GetComponent<Animation>().isPlaying)
		{
			UIAnimation(AnimationType.usual.ToString(), m_VisitorMukku, true);
		}
		if (!m_ClerkCat.GetComponent<Animation>().isPlaying)
		{
			UIAnimation(AnimationType.usual.ToString(), m_ClerkCat, true);
		}
	}

	public void OrderListIconCheck()
	{
		if (m_BagPrefab.childCount > 0)
		{
			m_OrderListButton.GetComponent<exSprite>().color = new Color(1f, 1f, 1f, 0.5f);
			m_OrderListButton.Find("Icon").GetComponent<exSprite>().color = new Color(1f, 1f, 1f, 0.5f);
			m_OrderListButton.GetComponent<BoxCollider>().enabled = false;
		}
		else
		{
			m_OrderListButton.GetComponent<exSprite>().color = Color.white;
			m_OrderListButton.Find("Icon").GetComponent<exSprite>().color = Color.white;
			m_OrderListButton.GetComponent<BoxCollider>().enabled = true;
		}
	}

	public void TouchShopOrderButton()
	{
		if (m_ClearDelayFlag)
		{
			OrderAddMoney.sInstance.AddMoneyCounter();
			ShopOrderManager.sInstance.ClearOrderFieldAction();
			m_ClearDelayFlag = false;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
