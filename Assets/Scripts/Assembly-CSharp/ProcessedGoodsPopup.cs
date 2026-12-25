using System.Collections.Generic;
using UnityEngine;

public class ProcessedGoodsPopup : MonoBehaviour
{
	public static ProcessedGoodsPopup sInstance;

	public exSpriteFont m_GrowTime;

	public exSprite[] m_Materials;

	private float m_DialogPos_X;

	private float m_DialogPos_Y;

	private float m_ScreenWidth;

	private float m_ScreenHeight;

	private Vector3 aInputPosition;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
		m_ScreenWidth = Screen.width;
		m_ScreenHeight = Screen.height;
	}

	private void Update()
	{
		SetDialogPosition();
	}

	private void SetDialogPosition()
	{
		if (Input.touchCount > 0)
		{
			aInputPosition = Input.GetTouch(0).position;
		}
		else if (Input.GetMouseButton(0))
		{
			aInputPosition = Input.mousePosition;
		}
		if (aInputPosition.x / m_ScreenWidth < 0.2f)
		{
			m_DialogPos_X = 260f;
		}
		else if (aInputPosition.x / m_ScreenWidth < 0.8f)
		{
			m_DialogPos_X = 0f;
		}
		else
		{
			m_DialogPos_X = -250f;
		}
		if (aInputPosition.y / m_ScreenHeight > 0.5f)
		{
			m_DialogPos_Y = -50f;
		}
		else
		{
			m_DialogPos_Y = 250f;
		}
		sInstance.transform.localPosition = new Vector3(m_DialogPos_X, m_DialogPos_Y, -10f);
	}

	public void SetItemDetail(int itemIndex)
	{
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[itemIndex];
		m_GrowTime.text = ConvertTimer((int)innerClass.WaitTime);
		if (innerClass.AnyThingShopType == ShopType.NONE)
		{
			if (innerClass.Material_0 != ItemList.NONE)
			{
				m_Materials[0].gameObject.SetActive(true);
				SpriteUtility.SetItemSprite(m_Materials[0], innerClass.Material_0);
				SetItemCount(m_Materials[0], innerClass.Material_0, innerClass.MaterialCount_0);
			}
			if (innerClass.Material_1 != ItemList.NONE)
			{
				m_Materials[1].gameObject.SetActive(true);
				SpriteUtility.SetItemSprite(m_Materials[1], innerClass.Material_1);
				SetItemCount(m_Materials[1], innerClass.Material_1, innerClass.MaterialCount_1);
			}
			else
			{
				m_Materials[1].gameObject.SetActive(false);
				m_Materials[2].gameObject.SetActive(false);
				m_Materials[3].gameObject.SetActive(false);
			}
			if (innerClass.Material_2 != ItemList.NONE)
			{
				m_Materials[2].gameObject.SetActive(true);
				SpriteUtility.SetItemSprite(m_Materials[2], innerClass.Material_2);
				SetItemCount(m_Materials[2], innerClass.Material_2, innerClass.MaterialCount_2);
			}
			else
			{
				m_Materials[2].gameObject.SetActive(false);
				m_Materials[3].gameObject.SetActive(false);
			}
			if (innerClass.Material_3 != ItemList.NONE)
			{
				m_Materials[3].gameObject.SetActive(true);
				SpriteUtility.SetItemSprite(m_Materials[3], innerClass.Material_3);
				SetItemCount(m_Materials[3], innerClass.Material_3, innerClass.MaterialCount_3);
			}
			else
			{
				m_Materials[3].gameObject.SetActive(false);
			}
		}
		else
		{
			if (innerClass.AnyThingShopType != ShopType.FLOWER)
			{
				return;
			}
			Dictionary<ItemList, int> dictionary = FlowerBedSettingsUtil.I.LoadLotFloristGoods((ItemList)itemIndex);
			int num = 0;
			foreach (KeyValuePair<ItemList, int> item in dictionary)
			{
				if (item.Key == ItemList.NONE)
				{
					m_Materials[num].gameObject.SetActive(false);
					break;
				}
				m_Materials[num].gameObject.SetActive(true);
				SpriteUtility.SetItemSprite(m_Materials[num], item.Key);
				SetItemCount(m_Materials[num], item.Key, item.Value);
				num++;
			}
		}
	}

	private void SetItemCount(exSprite material, ItemList item, int needCount)
	{
		int itemCount = PlayerController.GetItemCount(item);
		material.transform.Find("need").GetComponent<exSpriteFont>().text = needCount.ToString();
		exSpriteFont component = material.transform.Find("count").GetComponent<exSpriteFont>();
		if (itemCount < needCount)
		{
			component.topColor = Color.red;
			component.botColor = Color.red;
		}
		else
		{
			component.topColor = Color.white;
			component.botColor = Color.white;
		}
		component.text = PlayerController.GetItemCount(item).ToString();
	}

	private string ConvertTimer(int s)
	{
		int num = s / 60;
		if (s < 60)
		{
			return "00:" + ZeroCheck(s);
		}
		if (s < 3600)
		{
			return ZeroCheck(num) + ":" + ZeroCheck(s - 60 * num);
		}
		int num2 = num / 60;
		num -= 60 * num2;
		return ZeroCheck(num2) + ":" + ZeroCheck(num) + ":" + ZeroCheck(s - 60 * num);
	}

	private string ZeroCheck(int num)
	{
		if (num < 10)
		{
			return "0" + num;
		}
		return num.ToString();
	}
}
