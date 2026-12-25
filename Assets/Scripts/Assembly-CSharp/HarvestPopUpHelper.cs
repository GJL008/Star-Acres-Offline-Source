using System.Collections.Generic;
using UnityEngine;

public class HarvestPopUpHelper : MonoBehaviour
{
	public exSprite[] m_Icons;

	public exSprite m_Bg;

	private Vector2[] m_BgScaleList = new Vector2[3]
	{
		new Vector2(1f, 1f),
		new Vector2(1.5f, 1.5f),
		new Vector2(2f, 2f)
	};

	private Vector3[] m_IconPositionList1 = new Vector3[2]
	{
		new Vector3(-100f, 200f, -1f),
		new Vector3(-225f, 100f, -1f)
	};

	private Vector3[] m_IconPositionList2 = new Vector3[5]
	{
		new Vector3(-100f, 275f, -1f),
		new Vector3(-230f, 200f, -1f),
		new Vector3(-330f, 90f, -1f),
		new Vector3(-240f, 330f, -1f),
		new Vector3(-360f, 215f, -1f)
	};

	private Vector3[] m_IconPositionList3 = new Vector3[11]
	{
		new Vector3(-75f, 360f, -1f),
		new Vector3(-180f, 315f, -1f),
		new Vector3(-280f, 240f, -1f),
		new Vector3(-390f, 170f, -1f),
		new Vector3(-460f, 85f, -1f),
		new Vector3(-120f, 465f, -1f),
		new Vector3(-245f, 405f, -1f),
		new Vector3(-345f, 345f, -1f),
		new Vector3(-445f, 270f, -1f),
		new Vector3(-545f, 185f, -1f),
		new Vector3(-215f, 510f, -1f)
	};

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetUI()
	{
		int level = PlayerController.GetLevel();
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		List<int> list = new List<int>();
		int num = 0;
		for (int i = 0; i < itemList.Param.Length; i++)
		{
			if (itemList.Param[i].ShopType == ShopType.CROP)
			{
				list.Add(itemList.Param[i].UnLockLevel);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			if (list[j] <= level)
			{
				num++;
			}
		}
		for (int k = 0; k < m_Icons.Length; k++)
		{
			m_Icons[k].gameObject.SetActive(false);
		}
		m_Bg.gameObject.SetActive(true);
		if (num > 5)
		{
			m_Bg.scale = m_BgScaleList[2];
			for (int l = 0; l < num; l++)
			{
				m_Icons[l].gameObject.SetActive(true);
				m_Icons[l].transform.localScale = new Vector3(1f, 1f, 1f);
				m_Icons[l].scale = new Vector2(1f, 1f);
				m_Icons[l].transform.localPosition = m_IconPositionList3[l];
			}
		}
		else if (num > 2)
		{
			m_Bg.scale = m_BgScaleList[1];
			for (int m = 0; m < num; m++)
			{
				m_Icons[m].gameObject.SetActive(true);
				m_Icons[m].transform.localScale = new Vector3(1f, 1f, 1f);
				m_Icons[m].transform.localPosition = m_IconPositionList2[m];
			}
		}
		else
		{
			m_Bg.scale = m_BgScaleList[0];
			for (int n = 0; n < num; n++)
			{
				m_Icons[n].gameObject.SetActive(true);
				m_Icons[n].transform.localScale = new Vector3(1f, 1f, 1f);
				m_Icons[n].transform.localPosition = m_IconPositionList1[n];
			}
		}
	}
}
