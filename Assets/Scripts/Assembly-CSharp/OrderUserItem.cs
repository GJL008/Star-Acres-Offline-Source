using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrderUserItem : MonoBehaviour
{
	public ShopOrderDialog m_ShopOrderDialog;

	public TextMeshHelper m_Counter;

	public exSprite m_ThisSprite;

	public GameObject[] m_BgItem;

	public GameObject m_SoldOut;

	public GameObject m_HintButton;

	public GameObject m_AddItemPrefab;

	public exSprite m_HatenaIconSprite;

	public exSprite m_HintIconSprite;

	public Transform m_BagCollider;

	public exAtlas m_UIAtlas;

	public ItemList m_Item = ItemList.NONE;

	private int m_OrderNum;

	private int m_ItemCount;

	private int m_SetItemCount;

	private int m_ItemNeedCount;

	private bool m_SetAutoItemFlag;

	private void Start()
	{
	}

	private void Update()
	{
	}

	private void OnTriggerEnter(Collider hitObj)
	{
		if (hitObj.transform == m_BagCollider && !m_SetAutoItemFlag)
		{
			StartCoroutine(AddItemAuto(PlayerController.GetItemCount(m_Item)));
			m_SetAutoItemFlag = true;
		}
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "HintButton":
		case "HatenaButton":
			if (!m_ShopOrderDialog.m_ClearDelayFlag)
			{
				Dictionary<string, int> dictionary = new Dictionary<string, int>();
				dictionary.Add("ItemId", (int)m_Item);
				dictionary.Add("NeedCount", m_ItemNeedCount);
				dictionary.Add("SeaKind", (int)FisheryController.sInstance.GetSeaKind(m_Item));
				dictionary.Add("Sea", FisheryController.sInstance.IsSeaFish(m_Item));
				Dictionary<string, int> data = dictionary;
				UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_ORDER_ITEM, data);
			}
			break;
		}
	}

	public void SetVisiblity(bool flag)
	{
		m_ThisSprite.color = new Color(1f, 1f, 1f, (!flag) ? 0f : 1f);
	}

	private void AddItem()
	{
		if (m_SetItemCount < m_ItemNeedCount && m_ItemCount > 0 && ShopOrderManager.sInstance.AddItem(m_OrderNum, m_Item))
		{
			OrderItemAddAnimation orderItemAddAnimation = OrderItemAddAnimation.Instantiate(m_AddItemPrefab.GetComponent<OrderItemAddAnimation>(), m_Item);
			orderItemAddAnimation.transform.parent = m_BagCollider;
			orderItemAddAnimation.transform.position = base.transform.parent.position;
			DecrementCount();
		}
	}

	public void AddShortageItem()
	{
		PlayerController.AddItemCount(m_Item, m_ItemNeedCount - m_SetItemCount);
		m_ItemCount = PlayerController.GetItemCount(m_Item) - m_SetItemCount;
		SetBgItems();
		m_Counter.Color = Color.black;
		m_Counter.SetText(m_ItemCount.ToString());
		m_SetAutoItemFlag = false;
	}

	public void AddItemSingle()
	{
		if (!m_SetAutoItemFlag)
		{
			AddItem();
		}
	}

	private IEnumerator AddItemAuto(int itemCount)
	{
		float randomWait = 0.1f;
		itemCount -= m_SetItemCount;
		for (int i = m_SetItemCount; i < m_ItemNeedCount; i++)
		{
			if (itemCount <= 0)
			{
				break;
			}
			itemCount--;
			AddItem();
			randomWait = Random.Range(0.05f, 0.1f);
			yield return new WaitForSeconds(randomWait);
		}
	}

	public void SetItemParam(ItemList item, int needCount, int orderNum)
	{
		m_Item = item;
		m_OrderNum = orderNum;
		m_ItemNeedCount = needCount;
		m_ItemCount = PlayerController.GetItemCount(item);
		m_SetItemCount = 0;
		m_SetAutoItemFlag = false;
		SetBgItems();
		m_Counter.Color = ((m_ItemNeedCount <= m_ItemCount) ? Color.black : Color.red);
		m_Counter.SetText(m_ItemCount.ToString());
	}

	public void ResetItemParam()
	{
		m_Item = ItemList.NONE;
		m_ItemCount = 0;
		m_SetItemCount = 0;
		m_SetAutoItemFlag = false;
		ResetPosition();
	}

	public void ResetPosition()
	{
		base.transform.localPosition = new Vector3(0f, 0f, -2f);
		SetVisiblity(false);
	}

	public bool DecrementCount(int count = 1)
	{
		if (m_ItemCount < count)
		{
			return false;
		}
		m_ItemCount -= count;
		m_SetItemCount += count;
		SetBgItems();
		m_Counter.Color = (((m_ItemCount != 0 || m_SetItemCount == m_ItemNeedCount) && !(m_Counter.Color == Color.red)) ? Color.black : Color.red);
		m_Counter.SetText(m_ItemCount.ToString());
		return true;
	}

	private void SetBgItems()
	{
		int num = 0;
		if (m_ItemCount > 0)
		{
			num = m_ItemCount / 10;
			if (num <= 0)
			{
				num = 1;
			}
			else if (num >= 5)
			{
				num = 5;
			}
			GetComponent<BoxCollider>().enabled = true;
			m_SoldOut.SetActive(false);
			m_HintButton.SetActive(false);
		}
		else if (m_SetItemCount == m_ItemNeedCount)
		{
			GetComponent<BoxCollider>().enabled = false;
			m_SoldOut.SetActive(false);
			m_HintButton.SetActive(false);
		}
		else
		{
			GetComponent<BoxCollider>().enabled = false;
			m_SoldOut.SetActive(true);
			m_HintButton.SetActive(true);
			m_SoldOut.GetComponent<Animation>().Play("SoldoutBoardAnimation");
			if (GameController.sInstance.m_ItemList.Param[(int)m_Item].ShopType == ShopType.FISH)
			{
				ItemList bait = GetBait(m_Item);
				if (bait != ItemList.NONE)
				{
					m_HatenaIconSprite.gameObject.SetActive(false);
					m_HintIconSprite.gameObject.SetActive(true);
					m_HintIconSprite.scale = new Vector3(1f, 1f, 1f);
					m_HintIconSprite.GetComponent<ItemIconSprite>().SetSprite(bait);
				}
				else
				{
					m_HatenaIconSprite.gameObject.SetActive(true);
					m_HintIconSprite.gameObject.SetActive(false);
				}
			}
			else
			{
				m_HatenaIconSprite.gameObject.SetActive(true);
				m_HintIconSprite.gameObject.SetActive(false);
			}
		}
		for (int i = 0; i < m_BgItem.Length; i++)
		{
			m_BgItem[i].GetComponent<ItemIconSprite>().SetSprite(m_Item);
			m_BgItem[i].gameObject.SetActive(i < num);
		}
	}

	public static ItemList GetBait(ItemList target)
	{
		ItemList result = ItemList.NONE;
		FishListParam.InnerClass fishParam = FishingController.GetFishParam(target);
		if (fishParam == null)
		{
			return ItemList.NONE;
		}
		for (int i = 0; i < fishParam.Bait.Length; i++)
		{
			result = FishingController.sInstance.fishBaitParam.GetItemList(fishParam.Bait[i]);
		}
		return result;
	}
}
