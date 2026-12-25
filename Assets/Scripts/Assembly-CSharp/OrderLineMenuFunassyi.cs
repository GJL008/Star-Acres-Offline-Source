using System.Collections.Generic;
using UnityEngine;

public class OrderLineMenuFunassyi : OrderLineMenu
{
	public int m_CutTimeCount;

	public List<GameObject> m_CutTimeObjects = new List<GameObject>();

	private Color32 FUNASSYI_TITLE_COLOR = new Color32(112, 181, byte.MaxValue, byte.MaxValue);

	private Color32 FUNASSYI_PAPER_COLOR = new Color32(byte.MaxValue, 247, 161, byte.MaxValue);

	protected new void Update()
	{
		base.Update();
		if (m_CatAnimation.gameObject.activeSelf && !m_CatAnimation.IsPlaying(string.Empty))
		{
			m_CatAnimation.Play("FunassyiWaitFrontTurn");
			foreach (Transform catOption in m_CatOptionList)
			{
				catOption.GetComponent<CatOptionAnimationManager>().SetAnimation();
			}
		}
		if (m_CutTimeCount == 0 || GetDiffTime() > 0)
		{
			return;
		}
		foreach (GameObject cutTimeObject in m_CutTimeObjects)
		{
			cutTimeObject.SetActive(false);
		}
		m_CutTimeCount = 0;
	}

	public new void ButtonReleased(ButtonManager iButton)
	{
		if (iButton.GetComponent<OrderLineMenuFunassyi>() != null || iButton.name == "ButtonOK")
		{
			if (OrderAddMoney.sInstance != null)
			{
				OrderAddMoney.sInstance.ResetAnimation();
			}
			if (m_TimeCountFlag)
			{
				UIController.OpenUseRubyDialog(GameController.getShortageRubyCount(-1 * GameController.GetDiffTime(m_RevisitTime)), base.gameObject, "skiptime_single");
			}
			else
			{
				if (m_MovingFlag)
				{
					return;
				}
				ShopOrderDialog dialog = UIController.GetDialog<ShopOrderDialog>("DialogShopOrder");
				if (dialog != null && m_Manager.transform.name == dialog.m_SelectCatName && m_Manager.m_OrderId == dialog.m_LastSetOrderId)
				{
					UIController.CloseDialog("DialogOrderLine");
					return;
				}
				OrderLineDialog orderLineDialog = null;
				foreach (GameObject dialog3 in UIController.DialogList)
				{
					if (dialog3.name == "DialogOrderLine")
					{
						dialog3.transform.localScale = Vector3.zero;
						orderLineDialog = dialog3.GetComponent<OrderLineDialog>();
						BackGroundAnimation.sInstance.SetBg(false);
						Singleton<DialogManager>.I.ForefrontPanel = ShopOrderDialog.sInstance;
						TouchController.m_TouchableFlag = true;
						dialog3.SetActive(false);
					}
				}
				Singleton<DialogManager>.I.ClearStack();
				UIController.OpenShopOrderDialog(m_Manager);
				EL_Singleton<SoundManager>.GetInstance().Play(FunassyiSettings.I.GetTapSEInOrderDialog());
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
				ShopOrderDialog dialog2 = UIController.GetDialog<ShopOrderDialog>("DialogShopOrder");
				if (m_Manager.transform.name == dialog2.m_SelectCatName || (OrderAddMoney.sInstance != null && OrderAddMoney.sInstance.m_AlreadyAddMoneyFlag))
				{
					UIController.CloseDialog("DialogShopOrder");
				}
			});
			TutorialController.OnCancelOrder(m_Manager);
			if (GameController.sInstance.m_OrderList.IsFishingOrder(m_Manager.m_OrderId))
			{
				Tutorial_FishingOrderComplete.OnFinishFishingOrder();
			}
			EL_Singleton<SoundManager>.GetInstance().Play(FunassyiSettings.I.GetSEByeByeOrder());
		}
		else if (iButton.name == "ShortageButton" && m_TimeCountFlag)
		{
			UIController.OpenUseRubyDialog(GameController.getShortageRubyCount(-1 * GameController.GetDiffTime(m_RevisitTime)), base.gameObject, "skiptime_single");
		}
	}

	public new void SkipTime()
	{
		if (m_TimeCountFlag)
		{
			m_RevisitTime = GameController.GetNowTime();
			ShopLineManager.sInstance.m_FunaWaitTimeList[m_WaitId] = new Pair<long, long>(GameController.GetNowTime(), 3900L);
			EL_Singleton<SoundManager>.GetInstance().Play(FunassyiSettings.I.GetSESkipTime());
		}
	}

	public void SetOrderLineWait(int id, long revisitTime, long maxRevisitTime, int cutTimeCount = 0)
	{
		base.SetOrderLineWait(id, revisitTime, maxRevisitTime);
		foreach (GameObject cutTimeObject in m_CutTimeObjects)
		{
			cutTimeObject.SetActive(false);
		}
		for (int i = 0; i < cutTimeCount; i++)
		{
			m_CutTimeObjects[i].SetActive(true);
		}
		m_CutTimeCount = cutTimeCount;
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
		WebRequest.sInstance.sendSkiptimeActionLog(UseRubyType.skiptime_visitor_event.ToString(), string.Empty, string.Empty, num, useRuby);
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
		OrderShopFunassyiManager component = order.GetComponent<OrderShopFunassyiManager>();
		SetOrderLineMenu(component);
	}

	private void SetOrderLineMenu(OrderShopFunassyiManager order)
	{
		OrderList orderList = GameController.sInstance.m_OrderList;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		exSpriteBorder component = GetComponent<exSpriteBorder>();
		component.color = FUNASSYI_PAPER_COLOR;
		component.SetBorder(m_NormalMemoBorder, component.atlas);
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
				TextMeshHelper component5 = item.Find("Text").GetComponent<TextMeshHelper>();
				component5.Color = NORMAL_TEXT_COLOR;
				component5.OutlineColor = NORMAL_OUTLINE_COLOR;
				component5.SetText(orderList.Param[m_OrderId].ExperiencePoint.ToString());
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
				component4.Color = INCREASE_TEXT_COLOR;
				component4.OutlineColor = NORMAL_OUTLINE_COLOR;
				component4.SetText(text);
				break;
			}
			case "SpecialItems":
			{
				item.gameObject.SetActive(true);
				int num = 0;
				foreach (Transform item2 in item)
				{
					if (m_Manager.m_SpecialItemList.Count <= num || m_Manager.m_SpecialItemList[num].ItemId == -1)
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
						int eventId = GameController.sInstance.m_ItemList.Param[(int)objectName].EventId;
						if (eventId > 0 && EventController.IsFunassyiPearEventTimeUp())
						{
							item2.gameObject.SetActive(false);
							transform3.gameObject.SetActive(true);
						}
						item2.GetComponent<exSprite>().color = ((!(item2.name == "Item_0")) ? DEFAULT_SHOP_LABEL_COLOR_RED : DEFAULT_SHOP_LABEL_COLOR_BLUE);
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
				TextMeshHelper component2 = item.GetComponent<TextMeshHelper>();
				component2.Color = FUNASSYI_TITLE_COLOR;
				component2.SetTextByKeyString("NORMAL_MEMO_TITLE", true, string.Empty);
				break;
			}
			}
		}
	}

	public override void SkipTimeAll()
	{
		foreach (Transform item in base.transform.parent)
		{
			OrderLineMenuFunassyi component = item.GetComponent<OrderLineMenuFunassyi>();
			if (component != null && item.gameObject.activeSelf)
			{
				component.SkipTime();
			}
		}
	}
}
