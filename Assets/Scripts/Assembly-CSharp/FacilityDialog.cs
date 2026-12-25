using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FacilityDialog : DialogBase
{
	public GameObject[] m_FacilityItemBtnList;

	public exSprite[] m_FacilityIconList;

	public exSpriteFont[] m_FacilityTimeList;

	public List<ItemList> m_ItemList;

	public List<ItemList> m_MaterialList;

	public exSprite[] m_FacilityMaterialList;

	public ItemList m_SelectionItem;

	private bool[] m_ClearMaterial = new bool[6];

	private int m_FacilityId;

	private ProcessingFacilityManager m_Manager;

	[CompilerGenerated]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map38;

	[CompilerGenerated]
	private static Dictionary<string, int> _003C_003Ef__switch_0024map39;

	protected override void StartOpen()
	{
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
		m_ItemList = new List<ItemList>();
		m_MaterialList = new List<ItemList>();
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		string text = iButton.name;
		if (text != null)
		{
			if (_003C_003Ef__switch_0024map38 == null)
			{
				_003C_003Ef__switch_0024map38 = new Dictionary<string, int>(0);
			}
			int value;
			if (!_003C_003Ef__switch_0024map38.TryGetValue(text, out value))
			{
			}
		}
	}

	public void ButtonScrolled(ButtonManager iButton)
	{
		string text = iButton.name;
		if (text != null)
		{
			if (_003C_003Ef__switch_0024map39 == null)
			{
				_003C_003Ef__switch_0024map39 = new Dictionary<string, int>(0);
			}
			int value;
			if (!_003C_003Ef__switch_0024map39.TryGetValue(text, out value))
			{
			}
		}
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		for (int i = 0; i < m_FacilityItemBtnList.Length; i++)
		{
			if (iButton.name == "Btn_" + i)
			{
				m_SelectionItem = m_ItemList[i];
				SelectFacilityItem(m_SelectionItem);
			}
		}
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public void SelectFacilityItem(ItemList parentItem)
	{
		ItemListParam.InnerClass innerClass = GameController.sInstance.m_ItemList.Param[(int)parentItem];
		int i = 0;
		if (innerClass.AnyThingShopType == ShopType.NONE)
		{
			if (innerClass.Material_0 != ItemList.NONE)
			{
				for (int j = 0; j < innerClass.MaterialCount_0; j++)
				{
					m_FacilityMaterialList[i].gameObject.SetActive(true);
					SpriteUtility.SetItemSprite(m_FacilityMaterialList[i], innerClass.Material_0);
					m_FacilityMaterialList[i].color = Color.black;
					m_MaterialList.Add(innerClass.Material_0);
					i++;
				}
			}
			if (innerClass.Material_1 != ItemList.NONE)
			{
				for (int k = 0; k < innerClass.MaterialCount_1; k++)
				{
					m_FacilityMaterialList[i].gameObject.SetActive(true);
					SpriteUtility.SetItemSprite(m_FacilityMaterialList[i], innerClass.Material_1);
					m_FacilityMaterialList[i].color = Color.black;
					m_MaterialList.Add(innerClass.Material_1);
					i++;
				}
			}
			if (innerClass.Material_2 != ItemList.NONE)
			{
				for (int l = 0; l < innerClass.MaterialCount_2; l++)
				{
					m_FacilityMaterialList[i].gameObject.SetActive(true);
					SpriteUtility.SetItemSprite(m_FacilityMaterialList[i], innerClass.Material_2);
					m_FacilityMaterialList[i].color = Color.black;
					m_MaterialList.Add(innerClass.Material_2);
					i++;
				}
			}
			if (innerClass.Material_3 != ItemList.NONE)
			{
				for (int m = 0; m < innerClass.MaterialCount_3; m++)
				{
					m_FacilityMaterialList[i].gameObject.SetActive(true);
					SpriteUtility.SetItemSprite(m_FacilityMaterialList[i], innerClass.Material_3);
					m_FacilityMaterialList[i].color = Color.black;
					m_MaterialList.Add(innerClass.Material_3);
					i++;
				}
			}
			if (innerClass.Material_4 != ItemList.NONE)
			{
				for (int n = 0; n < innerClass.MaterialCount_4; n++)
				{
					m_FacilityMaterialList[i].gameObject.SetActive(true);
					SpriteUtility.SetItemSprite(m_FacilityMaterialList[i], innerClass.Material_4);
					m_FacilityMaterialList[i].color = Color.black;
					m_MaterialList.Add(innerClass.Material_4);
					i++;
				}
			}
		}
		else if (innerClass.AnyThingShopType == ShopType.FLOWER)
		{
			for (int num = 0; num < innerClass.MaterialCount_0; num++)
			{
				m_FacilityMaterialList[i].gameObject.SetActive(true);
				SpriteUtility.SetItemSprite(m_FacilityMaterialList[i], ItemList.FLORIST);
				m_FacilityMaterialList[i].color = Color.black;
				m_MaterialList.Add(ItemList.FLORIST);
				i++;
			}
		}
		for (; i < m_FacilityMaterialList.Length; i++)
		{
			m_FacilityMaterialList[i].gameObject.SetActive(false);
		}
	}

	public void SetPlayerItemCount(ItemList item)
	{
		int itemCount = PlayerController.GetItemCount(item);
		int num = 0;
		for (int i = 0; i < m_MaterialList.Count; i++)
		{
			if (m_MaterialList[i] == item)
			{
				m_FacilityMaterialList[i].color = Color.white;
				m_ClearMaterial[i] = true;
			}
			if (m_ClearMaterial[i])
			{
				num++;
			}
		}
		if (m_MaterialList.Count == num)
		{
			m_Manager.SetItem((int)m_SelectionItem);
			UIController.CloseDialog(base.name);
			TouchController.sInstance.GoCat("FACIRITY");
		}
	}

	public void SetFacilityInfo(ProcessingFacilityManager facility)
	{
		m_Manager = facility;
		m_FacilityId = facility.m_ProcessingFacilityId;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		exAtlas atlas = m_FacilityIconList[0].atlas;
		int num = 0;
		for (int i = 0; i < itemList.Param.Length; i++)
		{
			if (itemList.Param[i].FacilityId == m_FacilityId)
			{
				SpriteUtility.SetItemSprite(m_FacilityIconList[num], itemList.Param[i].ObjectName);
				m_FacilityTimeList[num].text = GameController.sInstance.ConvertTimer((int)itemList.Param[i].WaitTime);
				m_ItemList.Add(itemList.Param[i].ObjectName);
				num++;
			}
		}
		for (int j = 0; j < m_FacilityItemBtnList.Length; j++)
		{
			if (j < num)
			{
				m_FacilityItemBtnList[j].SetActive(true);
			}
			else
			{
				m_FacilityItemBtnList[j].SetActive(false);
			}
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
