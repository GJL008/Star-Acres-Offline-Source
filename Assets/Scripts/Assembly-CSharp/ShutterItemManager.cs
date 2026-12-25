using System;
using UnityEngine;

public class ShutterItemManager : MonoBehaviour
{
	public exSpriteFont m_CountFont;

	public exSprite m_ItemIcon;

	public exSprite[] m_ItemChildIcon = new exSprite[9];

	public ItemList m_ItemList;

	public int m_Count;

	private void Start()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_ItemList = (ItemList)(int)Enum.Parse(typeof(ItemList), base.name);
		m_Count = PlayerController.GetItemCount(m_ItemList);
		SetItemCount(m_Count);
		SpriteUtility.SetItemSprite(m_ItemIcon, m_ItemList);
		exSprite[] itemChildIcon = m_ItemChildIcon;
		foreach (exSprite sprite in itemChildIcon)
		{
			SpriteUtility.SetItemSprite(sprite, m_ItemList);
		}
	}

	private void Update()
	{
	}

	public void SetItemCount(int count, bool active = false)
	{
		m_Count = count;
		if (m_Count <= 0 && !active)
		{
			base.gameObject.SetActive(false);
			return;
		}
		base.gameObject.SetActive(true);
		m_CountFont.text = m_Count.ToString();
		int num = m_Count / 10;
		if (num <= 0)
		{
			num = ((m_Count > 0) ? 1 : 0);
		}
		else if (num >= 9)
		{
			num = 9;
		}
		for (int i = 0; i < m_ItemChildIcon.Length; i++)
		{
			m_ItemChildIcon[i].gameObject.SetActive(i < num);
		}
	}
}
