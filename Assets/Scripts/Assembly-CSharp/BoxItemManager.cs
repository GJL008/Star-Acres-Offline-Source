using System;
using UnityEngine;

public class BoxItemManager : MonoBehaviour
{
	public exSpriteBorder m_ShopItemButton;

	public exSprite m_ItemIcon;

	public ItemList m_ItemList;

	public BoxCollider m_BoxCollider;

	public int m_UnLockLevel;

	public int m_ObjectId;

	private void Start()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_ItemList = (ItemList)(int)Enum.Parse(typeof(ItemList), base.name);
		SpriteUtility.SetItemSprite(m_ItemIcon, m_ItemList);
		m_UnLockLevel = itemList.Param[(int)m_ItemList].UnLockLevel;
		m_ObjectId = itemList.Param[(int)m_ItemList].ObjectId;
		int num = 0;
		switch (itemList.Param[(int)m_ItemList].DiamondSide)
		{
		case 0:
		case 1:
			switch (m_ItemList)
			{
			case ItemList.BANANATREE:
			case ItemList.APPLETREE:
			case ItemList.CACAOTREE:
			case ItemList.COCONUTTREE:
			case ItemList.PEARTREE:
				m_ItemIcon.scale = new Vector2(2.5f, 2.5f);
				break;
			default:
				m_ItemIcon.scale = new Vector2(2f, 2f);
				break;
			}
			break;
		case 4:
			switch (m_ItemList)
			{
			case ItemList.FEEDMILL:
			case ItemList.BAKERY:
			case ItemList.DAIRY:
			case ItemList.FRYER:
			case ItemList.SMOKING:
			case ItemList.GRILL:
			case ItemList.BLENDER:
			case ItemList.POT:
			case ItemList.ICECREAMMAKER:
			case ItemList.KITCHEN:
			case ItemList.CAKEOVEN:
			case ItemList.TOFUFACTORY:
			case ItemList.STEAMER:
			case ItemList.HAMBURGERSHOP:
			case ItemList.PANCAKESHOP:
			case ItemList.SMOOTHIE:
			case ItemList.BREADFACTORY:
			case ItemList.BBQGRILL:
			case ItemList.SUSHISHOP:
			case ItemList.SANDWICHFACTORY:
			case ItemList.ACCESSORYSHOP:
			case ItemList.ODENSTAND:
			case ItemList.CHOCOLATEFACTORY:
			case ItemList.RYOTEI:
				m_ItemIcon.scale = new Vector2(2.5f, 2.5f);
				break;
			default:
				m_ItemIcon.scale = new Vector2(1f, 1f);
				break;
			}
			break;
		}
	}

	private void Update()
	{
	}

	private void SetNyankoStatus()
	{
	}
}
