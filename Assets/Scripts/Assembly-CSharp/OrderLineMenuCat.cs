using System;
using UnityEngine;

public class OrderLineMenuCat : OrderLineMenu
{
	private Color FISH_TITLE_COLOR = new Color(0.353f, 0.678f, 1f);

	private Color FISH_PAPER_COLOR = new Color(0.631f, 0.929f, 0.988f);

	protected new void Update()
	{
		base.Update();
		if (!m_CatAnimation.gameObject.activeSelf || m_CatAnimation.IsPlaying(string.Empty))
		{
			return;
		}
		m_CatAnimation.Play("waitflont");
		foreach (Transform catOption in m_CatOptionList)
		{
			catOption.GetComponent<CatOptionAnimationManager>().SetAnimation();
		}
	}

	public new void ButtonReleased(ButtonManager iButton)
	{
		if (iButton.GetComponent<OrderLineMenuCat>() != null || iButton.name == "ButtonOK")
		{
			if (OrderAddMoney.sInstance != null)
			{
				OrderAddMoney.sInstance.ResetAnimation();
			}
			if (m_TimeCountFlag)
			{
				UIController.OpenUseRubyDialog(GameController.getShortageRubyCount(-1 * GameController.GetDiffTime(m_RevisitTime)), base.gameObject, "skiptime");
			}
			else
			{
				if (m_MovingFlag)
				{
					return;
				}
				if (m_Manager.transform.name == UIController.GetDialog<ShopOrderDialog>("DialogShopOrder").m_SelectCatName)
				{
					UIController.CloseDialog("DialogOrderLine");
					return;
				}
				OrderLineDialog orderLineDialog = null;
				foreach (GameObject dialog2 in UIController.DialogList)
				{
					if (dialog2.name == "DialogOrderLine")
					{
						dialog2.transform.localScale = Vector3.zero;
						orderLineDialog = dialog2.GetComponent<OrderLineDialog>();
						BackGroundAnimation.sInstance.SetBg(false);
						Singleton<DialogManager>.I.ForefrontPanel = ShopOrderDialog.sInstance;
						TouchController.m_TouchableFlag = true;
						dialog2.SetActive(false);
					}
				}
				Singleton<DialogManager>.I.ClearStack();
				UIController.OpenShopOrderDialog(m_Manager);
				if (orderLineDialog != null)
				{
					orderLineDialog.TextureRelease();
				}
			}
		}
		else if (iButton.name == "ButtonByeBye")
		{
			TutorialController.CatByebye();
			ShopLineManager.sInstance.ByeBye(m_Manager);
			UIController.CloseDialog("DialogOrderLine", () =>
			{
				ShopOrderDialog dialog = UIController.GetDialog<ShopOrderDialog>("DialogShopOrder");
				if (m_Manager.transform.name == dialog.m_SelectCatName || (OrderAddMoney.sInstance != null && OrderAddMoney.sInstance.m_AlreadyAddMoneyFlag))
				{
					UIController.CloseDialog("DialogShopOrder");
				}
			});
			TutorialController.OnCancelOrder(m_Manager);
			if (GameController.sInstance.m_OrderList.IsFishingOrder(m_Manager.m_OrderId))
			{
				Tutorial_FishingOrderComplete.OnFinishFishingOrder();
			}
		}
		else if (iButton.name == "ShortageButton" && m_TimeCountFlag)
		{
			UIController.OpenUseRubyDialog(GameController.getShortageRubyCount(-1 * GameController.GetDiffTime(m_RevisitTime)), base.gameObject, "skiptime");
		}
	}

	public new void SkipTime()
	{
		if (m_TimeCountFlag)
		{
			m_RevisitTime = GameController.GetNowTime();
			ShopLineManager.sInstance.m_CatWaitTimeList[m_WaitId] = GameController.GetNowTime();
		}
	}

	public override void SendSkipTimeActionLog(bool isSkipAll, string useRuby)
	{
		int num = 0;
		if (isSkipAll)
		{
			Transform transform = UIController.GetDialog<OrderLineDialog>("DialogOrderLine").transform.Find("StartPoint/ScrollObj");
			if (transform != null)
			{
				foreach (Transform item in transform)
				{
					OrderLineMenu component = item.GetComponent<OrderLineMenu>();
					if (component != null && component.m_TimeCountFlag && component.m_RevisitMaxTime > 0)
					{
						num++;
					}
				}
			}
		}
		else
		{
			num = 1;
		}
		WebRequest.sInstance.sendSkiptimeActionLog(UseRubyType.skiptime_visitor.ToString(), string.Empty, string.Empty, num, useRuby);
	}

	public new void SetOrderLineMenu(OrderShopCharaManager order)
	{
		m_Manager = order;
		m_OrderId = m_Manager.m_OrderId;
		m_MovingFlag = false;
		m_TimeCountFlag = false;
		OrderList orderList = GameController.sInstance.m_OrderList;
		m_OrderItem.Clear();
		m_OrderItemCount.Clear();
		if (orderList.Param[m_OrderId].Order_0 != ItemList.NONE)
		{
			m_OrderItem.Add(orderList.Param[m_OrderId].Order_0);
			m_OrderItemCount.Add(orderList.Param[m_OrderId].OrderCount_0);
		}
		if (orderList.Param[m_OrderId].Order_1 != ItemList.NONE)
		{
			m_OrderItem.Add(orderList.Param[m_OrderId].Order_1);
			m_OrderItemCount.Add(orderList.Param[m_OrderId].OrderCount_1);
		}
		if (orderList.Param[m_OrderId].Order_2 != ItemList.NONE)
		{
			m_OrderItem.Add(orderList.Param[m_OrderId].Order_2);
			m_OrderItemCount.Add(orderList.Param[m_OrderId].OrderCount_2);
		}
		if (orderList.Param[m_OrderId].Order_3 != ItemList.NONE)
		{
			m_OrderItem.Add(orderList.Param[m_OrderId].Order_3);
			m_OrderItemCount.Add(orderList.Param[m_OrderId].OrderCount_3);
		}
		OrderShopCatManager component = order.GetComponent<OrderShopCatManager>();
		SetOrderLineMenu(component);
	}

	private void SetOrderLineMenu(OrderShopCatManager order)
	{
		OrderList orderList = GameController.sInstance.m_OrderList;
		bool flag = IsFishOrder(orderList.Param[m_OrderId].Order_0) || IsFishOrder(orderList.Param[m_OrderId].Order_1) || IsFishOrder(orderList.Param[m_OrderId].Order_2) || IsFishOrder(orderList.Param[m_OrderId].Order_3);
		foreach (Transform item in base.transform)
		{
			switch (item.name)
			{
			case "ButtonByeBye":
			case "ButtonOK":
			case "CatParent":
			case "Lines":
				item.gameObject.SetActive(true);
				break;
			case "Exp":
			{
				item.gameObject.SetActive(true);
				TextMeshHelper component2 = item.Find("Text").GetComponent<TextMeshHelper>();
				component2.Color = NORMAL_TEXT_COLOR;
				component2.OutlineColor = NORMAL_OUTLINE_COLOR;
				component2.SetText(orderList.Param[m_OrderId].ExperiencePoint.ToString());
				break;
			}
			case "Item_0":
				SetUpItem(item, 0);
				break;
			case "Item_1":
				if (1 < m_OrderItem.Count)
				{
					SetUpItem(item, 1);
				}
				else
				{
					item.gameObject.SetActive(false);
				}
				break;
			case "Item_2":
				if (2 < m_OrderItem.Count)
				{
					SetUpItem(item, 2);
				}
				else
				{
					item.gameObject.SetActive(false);
				}
				break;
			case "Item_3":
				if (3 < m_OrderItem.Count)
				{
					SetUpItem(item, 3);
				}
				else
				{
					item.gameObject.SetActive(false);
				}
				break;
			case "Money":
			{
				item.gameObject.SetActive(true);
				string text = ShopOrderManager.sInstance.GetOrderMoney(m_OrderId).ToString();
				TextMeshHelper component4 = item.Find("Text").GetComponent<TextMeshHelper>();
				component4.GetComponent<TextMesh>().characterSize = ((text.Length >= 6) ? 8 : 9);
				if (EventController.IS_COIN_INCREASE_CAMPAIGN)
				{
					component4.Color = INCREASE_TEXT_COLOR;
				}
				else if (EventController.IS_ORDER_REWARD_BONUS_EVENT && EventController.IsOrderRewardBonusEvent(m_OrderId))
				{
					component4.Color = INCREASE_TEXT_COLOR;
				}
				else
				{
					component4.Color = NORMAL_TEXT_COLOR;
				}
				component4.OutlineColor = NORMAL_OUTLINE_COLOR;
				component4.SetText(text);
				break;
			}
			case "SpecialItems":
			{
				item.gameObject.SetActive(true);
				int num = 0;
				ItemListParam itemList = GameController.sInstance.m_ItemList;
				foreach (Transform item2 in item)
				{
					if (m_Manager.m_SpecialItemList.Count <= 0 + num || m_Manager.m_SpecialItemList[num].ItemId == -1)
					{
						item2.gameObject.SetActive(false);
					}
					else
					{
						item2.gameObject.SetActive(true);
						OrderShopModel.SpecialPresent specialPresent = m_Manager.m_SpecialItemList[num];
						ItemList objectName = itemList.Param[specialPresent.ItemId].ObjectName;
						Transform transform3 = item2.Find("Item");
						ItemIconSprite component3 = transform3.GetComponent<ItemIconSprite>();
						if (!specialPresent.HideIcon)
						{
							component3.SetSprite(objectName, new Vector2(60f, 60f));
						}
						else
						{
							component3.SetImage("PresentBoxRed", new Vector2(50f, 50f));
						}
						ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)objectName];
						int eventId = innerClass.EventId;
						DateTimeOffset dateTimeOffset = DateTime.Now;
						DateTimeOffset dateTimeOffset2 = DateTimeOffset.Parse(EventController.SNOOPY_COIN_CAMPAIGN_END_DATE);
						if (eventId > 0)
						{
							item2.GetComponent<exSprite>().color = EVENT_SHOP_LABEL_COLOR;
							component3.SetScale(new Vector2(57f, 57f));
							if (dateTimeOffset > dateTimeOffset2 || !EventController.IS_SNOOPY_COIN_CAMPAIGN)
							{
								item2.gameObject.SetActive(false);
							}
						}
						else
						{
							item2.GetComponent<exSprite>().color = ((!(item2.name == "Item_0")) ? DEFAULT_SHOP_LABEL_COLOR_RED : DEFAULT_SHOP_LABEL_COLOR_BLUE);
						}
						if (eventId > 0 && (dateTimeOffset > dateTimeOffset2 || !EventController.IS_SNOOPY_COIN_CAMPAIGN))
						{
							transform3.gameObject.SetActive(true);
						}
						item2.Find("Item_Coin").gameObject.SetActive(false);
					}
					num++;
				}
				break;
			}
			case "Timer":
				item.gameObject.SetActive(false);
				break;
			case "Title":
			{
				item.gameObject.SetActive(true);
				TextMeshHelper component = item.GetComponent<TextMeshHelper>();
				if (flag)
				{
					component.Color = FISH_TITLE_COLOR;
				}
				else
				{
					component.Color = NORMAL_TITLE_COLOR;
				}
				component.SetTextByKeyString("NORMAL_MEMO_TITLE", true, string.Empty);
				break;
			}
			}
			exSpriteBorder component5 = GetComponent<exSpriteBorder>();
			if (flag)
			{
				component5.color = FISH_PAPER_COLOR;
			}
			else
			{
				component5.color = NORMAL_PAPER_COLOR;
			}
			component5.SetBorder(m_NormalMemoBorder, component5.atlas);
			m_CatAnimation.GetComponent<exSprite>().color = order.m_CatLooks.m_Color;
			Transform transform4 = m_CatAnimation.transform.Find("Option");
			foreach (Transform item3 in transform4)
			{
				if (order.m_CatLooks.m_OptionList.Contains(item3.name))
				{
					item3.gameObject.SetActive(true);
					if (item3.name == "MABUTA")
					{
						item3.GetComponent<exSprite>().color = order.m_CatLooks.m_Color;
					}
					else if (item3.name == "FLOWER_BASE")
					{
						item3.GetComponent<exSprite>().color = order.m_CatLooks.m_FlowerColor;
					}
				}
				else
				{
					item3.gameObject.SetActive(false);
				}
			}
		}
	}

	private bool IsFishOrder(ItemList item)
	{
		ItemListParam.InnerClass item2;
		if (GameController.TryGetItemByName(item.ToString(), out item2))
		{
			return item2.ShopType == ShopType.FISH;
		}
		return false;
	}

	public override void SkipTimeAll()
	{
		foreach (Transform item in base.transform.parent)
		{
			OrderLineMenuCat component = item.GetComponent<OrderLineMenuCat>();
			if (component != null && item.gameObject.activeSelf)
			{
				component.SkipTime();
			}
		}
	}
}
