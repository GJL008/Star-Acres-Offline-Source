using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CatLooks
{
	private enum SEX
	{
		MALE = 1,
		FEMALE = 2
	}

	public Color m_Color = Color.white;

	public List<string> m_OptionList;

	public Color m_FlowerColor;

	private static Color[] m_CatColorList = new Color[17]
	{
		new Color(1f, 0.91f, 0f, 1f),
		new Color(1f, 0.54f, 0.99f, 1f),
		new Color(0f, 0.78f, 1f, 1f),
		new Color(0.62f, 0.53f, 0.3f, 1f),
		new Color(0.9f, 0.82f, 0.24f, 1f),
		new Color(0.96f, 0.83f, 0.47f, 1f),
		new Color(1f, 0.51f, 0.73f, 1f),
		new Color(1f, 0.68f, 0.09f, 1f),
		new Color(0.84f, 1f, 0f, 1f),
		new Color(0.73f, 0.91f, 1f, 1f),
		new Color(0.69f, 0.63f, 0.95f, 1f),
		new Color(1f, 0.68f, 0.8f, 1f),
		new Color(0.95f, 1f, 0.09f, 1f),
		new Color(0.99f, 0.76f, 0.87f, 1f),
		new Color(0.71f, 0.93f, 1f, 1f),
		new Color(0.66f, 0.46f, 0.94f, 1f),
		new Color(1f, 0.92f, 0f, 1f)
	};

	private Color[] m_FlowerColorList = new Color[6]
	{
		new Color(1f, 0.298f, 0.349f, 1f),
		new Color(0f, 0.611f, 1f, 1f),
		new Color(0.808f, 0.565f, 0.961f, 1f),
		new Color(1f, 0.537f, 0.745f, 1f),
		new Color(1f, 0.816f, 0.086f, 1f),
		new Color(1f, 0.184f, 0.078f, 1f)
	};

	public CatLooks(Color color, List<string> optionList, Color flowerColor)
	{
		m_Color = color;
		m_OptionList = optionList;
		m_FlowerColor = flowerColor;
	}

	public CatLooks(OrderShopCharaManager cat)
	{
		Transform optionList = cat.m_OptionList;
		bool isFishOrder = cat.m_IsFishOrder;
		int num = Random.Range(0, m_CatColorList.Length - 1);
		m_Color = m_CatColorList[num];
		m_FlowerColor = m_FlowerColorList[Random.Range(0, m_FlowerColorList.Length - 1)];
		m_OptionList = new List<string>();
		List<CatOptionManager> list = new List<CatOptionManager>();
		foreach (Transform item in optionList)
		{
			CatOptionManager component = item.GetComponent<CatOptionManager>();
			if (component != null)
			{
				component.gameObject.SetActive(false);
				list.Add(component);
			}
		}
		string text = "HACHIMAKI";
		int num2 = Random.Range(1, 3);
		if (isFishOrder)
		{
			num2 = 1;
		}
		float value = Random.value;
		float num3 = 0f;
		CatOptionManager head;
		foreach (CatOptionManager item2 in list.Where((CatOptionManager i) => i.m_OptionType == CatOptionManager.PartType.HEAD))
		{
			head = item2;
			num3 += head.m_PartRate;
			if (isFishOrder && head.name == text)
			{
				foreach (GameObject item3 in from c in list
					where c.name == head.name
					select c.gameObject)
				{
					m_OptionList.Add(item3.name);
					item3.SetActive(true);
				}
				break;
			}
			if (isFishOrder || !(value < num3))
			{
				continue;
			}
			if (head.m_PartSexType != 0 && head.m_PartSexType != num2)
			{
				break;
			}
			if (head.name == "FLOWER_BASE")
			{
				head.GetComponent<exSprite>().color = m_FlowerColor;
				foreach (GameObject item4 in from c in list
					where c.name == head.name || c.name == "FLOWER_INNER"
					select c.gameObject)
				{
					m_OptionList.Add(item4.name);
					item4.SetActive(true);
				}
				break;
			}
			foreach (GameObject item5 in from c in list
				where c.name == head.name
				select c.gameObject)
			{
				m_OptionList.Add(item5.name);
				item5.SetActive(true);
			}
			break;
		}
		float value2 = Random.value;
		float num4 = 0f;
		CatOptionManager eye;
		foreach (CatOptionManager item6 in list.Where((CatOptionManager i) => i.m_OptionType == CatOptionManager.PartType.EYE))
		{
			eye = item6;
			num4 += eye.m_PartRate;
			if (!(value2 < num4) || !(eye.name != text))
			{
				continue;
			}
			if (eye.m_PartSexType != 0 && eye.m_PartSexType != num2)
			{
				break;
			}
			foreach (GameObject item7 in from c in list
				where c.name == eye.name
				select c.gameObject)
			{
				m_OptionList.Add(item7.name);
				item7.SetActive(true);
			}
			break;
		}
		float value3 = Random.value;
		float num5 = 0f;
		CatOptionManager mouth;
		foreach (CatOptionManager item8 in list.Where((CatOptionManager i) => i.m_OptionType == CatOptionManager.PartType.MOUTH))
		{
			mouth = item8;
			num5 += mouth.m_PartRate;
			if (!(value3 < num5) || !(mouth.name != text))
			{
				continue;
			}
			if (mouth.m_PartSexType != 0 && mouth.m_PartSexType != num2)
			{
				break;
			}
			foreach (GameObject item9 in from c in list
				where c.name == mouth.name
				select c.gameObject)
			{
				m_OptionList.Add(item9.name);
				item9.SetActive(true);
			}
			break;
		}
		foreach (CatOptionManager item10 in list.Where((CatOptionManager i) => i.m_OptionType == CatOptionManager.PartType.SPECIAL))
		{
			m_OptionList.Add(item10.name);
			item10.gameObject.SetActive(false);
			item10.m_ViewSpecialFlag = false;
		}
	}

	public static Color GetRandomCatColor()
	{
		return m_CatColorList[Random.Range(0, m_CatColorList.Length - 1)];
	}

	public void SetLooks(Transform option)
	{
		if (m_OptionList == null)
		{
			return;
		}
		foreach (Transform item in option)
		{
			CatOptionManager component = item.GetComponent<CatOptionManager>();
			if (!(component != null))
			{
				continue;
			}
			if (component.name != "MABUTA")
			{
				component.gameObject.SetActive(m_OptionList.Contains(component.name));
				if (component.name == "FLOWER_BASE")
				{
					component.GetComponent<exSprite>().color = m_FlowerColor;
				}
			}
			else
			{
				item.gameObject.SetActive(false);
			}
		}
	}
}
