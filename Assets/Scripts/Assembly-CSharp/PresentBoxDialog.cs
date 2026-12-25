using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PresentBoxDialog : DialogBase
{
	public class AcceptedItem
	{
		public int type { get; set; }

		public ItemList item { get; set; }

		public int count { get; set; }
	}

	public const int PRESENT_TYPE_GOLD = 1;

	public const int PRESENT_TYPE_MONEY = 2;

	public const int PRESENT_TYPE_PRODUCT = 3;

	public const int PRESENT_TYPE_DECO = 4;

	public PresentListModel m_PresentList;

	public GameObject[] m_ButtonList;

	public GameObject m_AcceptAllButton;

	public GameObject m_PageNextButton;

	public GameObject m_PagePrevButton;

	public TextMeshHelper m_TitleText;

	public TextMeshHelper m_AcceptAllText;

	public TextMeshHelper m_EmptyText;

	public TextMeshHelper m_PageText;

	private int m_NowPageNum;

	private int m_MaxPageNum;

	public override void ButtonReleased(ButtonManager iButton)
	{
		using (IEnumerator<GameObject> enumerator = m_ButtonList.Where((GameObject c) => c.name == iButton.name).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				GameObject current = enumerator.Current;
				string ids = current.GetComponent<PresentDetail>().m_PresentDetail.id.ToString();
				WebRequest.sInstance.AcceptPresent(ids, (PresentListModel result) =>
				{
					SetPresentData(result, true);
					SetPresentInfo(result);
					WebRequest.sInstance.GetPresentList((PresentListModel resultDummy) =>
					{
					});
				});
			}
		}
		switch (iButton.name)
		{
		case "AcceptMultiple":
		{
			string text = string.Empty;
			List<PresentDetailModel> list = null;
			if (m_PresentList.list != null)
			{
				list = m_PresentList.list;
			}
			else
			{
				if (m_PresentList.acceptList.nextPresents == null)
				{
					WebRequest.sInstance.GetPresentList((PresentListModel result) =>
					{
					});
					break;
				}
				list = m_PresentList.acceptList.nextPresents;
			}
			foreach (PresentDetailModel item in list)
			{
				text = text + item.id + ",";
			}
			text = text.TrimEnd(',');
			WebRequest.sInstance.AcceptPresent(text, (PresentListModel result) =>
			{
				SetPresentData(result, true);
				SetPresentInfo(result);
				WebRequest.sInstance.GetPresentList((PresentListModel resultDummy) =>
				{
				});
			});
			break;
		}
		case "PageNext":
			m_NowPageNum++;
			if (m_NowPageNum > m_MaxPageNum)
			{
				m_NowPageNum = 0;
			}
			SetPresentInfo();
			break;
		case "PagePrev":
			m_NowPageNum--;
			if (m_NowPageNum < 0)
			{
				m_NowPageNum = m_MaxPageNum;
			}
			SetPresentInfo();
			break;
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public void SetPresentData(PresentListModel result, bool showAcceptDialog = false)
	{
		List<AcceptedItem> list = new List<AcceptedItem>();
		if (result.acceptList == null)
		{
			return;
		}
		foreach (AcceptItemNumModel item in result.acceptList.typeAcceptedNumMap)
		{
			int type = item.type;
			if (type == 1 && result.my != null)
			{
				list.Add(new AcceptedItem
				{
					type = item.type,
					item = ItemList.RUBY,
					count = item.num
				});
				PlayerController.UpdateRuby(result.my.gold);
			}
		}
		foreach (int acceptedId in result.acceptList.acceptedIds)
		{
			PlayerController.RemovePresentId(acceptedId);
		}
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		foreach (AcceptItemNumModel item2 in result.acceptList.typeAcceptClientNumMap)
		{
			int type = item2.type;
			if (type == 2)
			{
				list.Add(new AcceptedItem
				{
					type = item2.type,
					item = ItemList.COIN,
					count = item2.num
				});
				PlayerController.AddMoney(item2.num);
				PlayerController.AddDummyMoney(item2.num);
				WebRequest.sInstance.sendGetMoneyActionLog(item2.num, "Present");
			}
			else
			{
				if (item2.type <= 1000)
				{
					continue;
				}
				int itemId = item2.type - 1000;
				ItemList itemList2 = ItemList.NONE;
				foreach (ItemList item3 in from c in itemList.Param
					where c.ObjectId == itemId
					select c.ObjectName)
				{
					itemList2 = item3;
				}
				if (itemList2 == ItemList.NONE)
				{
					continue;
				}
				ShopType shopType = itemList.Param[(int)itemList2].ShopType;
				if (shopType == ShopType.DECORATION || shopType == ShopType.SEASON || shopType == ShopType.NONSEASON)
				{
					list.Add(new AcceptedItem
					{
						type = 4,
						item = itemList2,
						count = item2.num
					});
					for (int num = 0; num < item2.num; num++)
					{
						PlayerController.AddBoxItemList(itemList2);
						ShopLevelController.AddYetCountItem(itemList2);
					}
					continue;
				}
				list.Add(new AcceptedItem
				{
					type = 3,
					item = itemList2,
					count = item2.num
				});
				PlayerController.AddItemCount(itemList2, item2.num);
				if (itemList2 == ItemList.PEARFUNASSYI)
				{
					PlayerController.AddItemCount(ItemList.PEARFUNASSYITOTAL, item2.num);
					if (EventController.IsFunassyiPearEventEnable())
					{
						EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PEARFUNASSYI).ToString());
					}
				}
				if (itemList2 == ItemList.PKIDSCOIN)
				{
					PlayerController.AddItemCount(ItemList.PKIDSCOINTOTAL, item2.num);
					if (EventController.IsPKidsCoinTradeEnable())
					{
						EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PKIDSCOIN).ToString());
					}
				}
			}
		}
		foreach (int acceptClientId in result.acceptList.acceptClientIds)
		{
			Debug.LogError("acceptedId = " + acceptClientId);
			PlayerController.AddPresentId(acceptClientId);
		}
		if (showAcceptDialog)
		{
			UIController.OpenPresentGetDialog(list);
		}
	}

	protected override void StartOpen()
	{
		m_TitleText.SetTextByKeyString("PRESENT_TITLE", true, string.Empty);
		m_AcceptAllText.SetTextByKeyString("PRESENT_ACCEPT_ALL", true, string.Empty);
		m_EmptyText.SetTextByKeyString("PRESENT_EMPTY", true, string.Empty);
		m_NowPageNum = 0;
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
		base.gameObject.SetActive(false);
	}

	public void SetPresentInfo(PresentListModel result = null)
	{
		if (result != null)
		{
			m_PresentList = result;
		}
		GameObject[] buttonList = m_ButtonList;
		foreach (GameObject gameObject in buttonList)
		{
			gameObject.SetActive(false);
		}
		List<PresentDetailModel> list = ((m_PresentList.list != null) ? m_PresentList.list : ((m_PresentList.acceptList == null) ? null : m_PresentList.acceptList.nextPresents));
		if (list != null && list.Count > 0)
		{
			List<int> acceptedItems = PlayerController.GetPresentIds();
			list = list.Where((PresentDetailModel c) => !acceptedItems.Contains(c.id)).ToList();
			for (int num = 0; num < m_ButtonList.Length; num++)
			{
				int num2 = m_NowPageNum * m_ButtonList.Length + num;
				if (num2 >= list.Count)
				{
					break;
				}
				PresentDetailModel presentDetailModel = list[num2];
				ItemList itemList = ItemList.NONE;
				ShopType shopType = ShopType.NONE;
				int presentNum = -1;
				if (int.TryParse(presentDetailModel.nm, out presentNum))
				{
					ItemListParam itemList2 = GameController.sInstance.m_ItemList;
					foreach (ItemListParam.InnerClass item in itemList2.Param.Where((ItemListParam.InnerClass c) => c.ObjectId == presentNum))
					{
						itemList = item.ObjectName;
						shopType = item.ShopType;
					}
				}
				string empty = string.Empty;
				switch (presentDetailModel.type)
				{
				case "gold":
					itemList = ItemList.RUBY;
					empty = presentDetailModel.nm + " x" + presentDetailModel.count;
					break;
				case "money":
					itemList = ItemList.COIN;
					empty = presentDetailModel.count + " " + presentDetailModel.nm;
					break;
				case "deco":
				case "product":
				{
					int result2 = -1;
					int.TryParse(presentDetailModel.count, out result2);
					string text = ((result2 <= 1) ? string.Empty : (" x" + presentDetailModel.count));
					empty = GameString.GetString(itemList.ToString()) + text;
					break;
				}
				default:
					empty = presentDetailModel.nm;
					break;
				}
				foreach (Transform item2 in m_ButtonList[num].transform)
				{
					switch (item2.name)
					{
					case "PresentName":
						if (empty != null && empty.Length > 8)
						{
							item2.GetComponent<TextMesh>().characterSize = 7f;
						}
						else
						{
							item2.GetComponent<TextMesh>().characterSize = 9f;
						}
						if (empty.Length > 14)
						{
							empty = empty.Substring(0, 14);
						}
						item2.GetComponent<TextMeshHelper>().SetText(empty);
						break;
					case "PresentDetail":
						item2.GetComponent<TextMeshHelper>().SetText(AutoLineFeed(presentDetailModel.text));
						break;
					case "PresentIcon":
						if (itemList != ItemList.NONE)
						{
							item2.gameObject.SetActive(true);
							if (itemList == ItemList.RUBY || itemList == ItemList.COIN)
							{
								item2.GetComponent<exSprite>().color = Color.white;
								item2.GetComponent<ItemIconSprite>().SetSprite(itemList, new Vector2(70f, 70f));
								break;
							}
							item2.GetComponent<exSprite>().color = Color.white;
							if (shopType == ShopType.ACCESSORIES_BUYABLE || shopType == ShopType.ACCESSORIES_NONBUYABLE)
							{
								item2.GetComponent<ItemIconSprite>().SetSprite(ItemList.CLHEADFUNASSYI1, new Vector2(80f, 80f));
							}
							else
							{
								item2.GetComponent<ItemIconSprite>().SetSprite(itemList, new Vector2(90f, 90f));
							}
						}
						else
						{
							item2.gameObject.SetActive(false);
						}
						break;
					}
				}
				m_ButtonList[num].GetComponent<PresentDetail>().m_PresentDetail = presentDetailModel;
				m_ButtonList[num].SetActive(true);
			}
			m_AcceptAllButton.SetActive(list.Count > 0);
			m_EmptyText.gameObject.SetActive(list.Count <= 0);
			UIController.SetPresentIconVisibility(list.Count > 0);
			m_MaxPageNum = Mathf.FloorToInt((float)list.Count / (float)(m_ButtonList.Length + 1));
			m_PageText.SetText(GameString.GetString("PAGE") + " " + (m_NowPageNum + 1));
		}
		else
		{
			m_AcceptAllButton.SetActive(false);
			m_EmptyText.gameObject.SetActive(true);
			UIController.SetPresentIconVisibility();
			m_PageText.SetText(GameString.GetString("PAGE") + " 1");
		}
	}

	private string AutoLineFeed(string text)
	{
		int num = 12;
		int num2 = 1;
		string text2 = "\n";
		if (Property.LanguageIndex != Property.LANGUAGES.JP)
		{
			num *= 2;
		}
		while (true)
		{
			int num3 = num * num2 + (num2 - 1) * text2.Length;
			if (text.Length >= num3)
			{
				text = text.Insert(num3, text2);
				num2++;
				continue;
			}
			break;
		}
		return text;
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
