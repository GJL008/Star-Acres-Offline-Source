using UnityEngine;

public class ExtendShopIconManager : MonoBehaviour
{
	private Vector3[] m_ExtendShopIconPosition = new Vector3[5]
	{
		new Vector3(-15f, 0f, -1f),
		new Vector3(-15f, 0f, -1f),
		new Vector3(-25f, 0f, -1f),
		new Vector3(-45f, 0f, -1f),
		new Vector3(-60f, 0f, -1f)
	};

	private Vector2[] m_ExtendShopIconScale = new Vector2[5]
	{
		new Vector2(0.8f, 0.8f),
		new Vector2(0.8f, 0.8f),
		new Vector2(0.7f, 0.7f),
		new Vector2(0.7f, 0.7f),
		new Vector2(0.6f, 0.6f)
	};

	private Vector3[] m_ShopBgPosition = new Vector3[5]
	{
		new Vector3(50f, 75f, 1f),
		new Vector3(50f, 75f, 1f),
		new Vector3(35f, 65f, 1f),
		new Vector3(35f, 65f, 1f),
		new Vector3(35f, 60f, 1f)
	};

	public exSprite m_ExtendShopIcon;

	public GameObject m_ShopBg;

	public GameObject[] m_OptionItem = new GameObject[5];

	public void UISet()
	{
		SetIcon(ShopLevelController.GetMaxShopLevel() + 1);
	}

	public void DissableButton()
	{
		Collider component = GetComponent<Collider>();
		if (component != null)
		{
			component.enabled = false;
		}
		ButtonManager component2 = GetComponent<ButtonManager>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
	}

	public void SetHide()
	{
		for (int i = 0; i < m_OptionItem.Length; i++)
		{
			m_OptionItem[i].SetActive(false);
		}
	}

	public void SetIcon(int shopLevel)
	{
		for (int i = 0; i < m_OptionItem.Length; i++)
		{
			m_OptionItem[i].SetActive(false);
		}
		if (0 <= shopLevel && shopLevel < m_ExtendShopIconScale.Length)
		{
			m_OptionItem[shopLevel].SetActive(true);
			m_ExtendShopIcon.scale = m_ExtendShopIconScale[shopLevel];
			m_ShopBg.transform.localPosition = m_ShopBgPosition[shopLevel];
		}
		switch (shopLevel)
		{
		case 0:
		case 1:
			m_ExtendShopIcon.SetSprite(m_ExtendShopIcon.atlas, m_ExtendShopIcon.atlas.GetIndexByName("OrderShop0"));
			break;
		case 2:
		case 3:
			m_ExtendShopIcon.SetSprite(m_ExtendShopIcon.atlas, m_ExtendShopIcon.atlas.GetIndexByName("OrderShop1"));
			break;
		case 4:
			m_ExtendShopIcon.SetSprite(m_ExtendShopIcon.atlas, m_ExtendShopIcon.atlas.GetIndexByName("OrderShop2"));
			break;
		case 5:
			m_ExtendShopIcon.SetSprite(m_ExtendShopIcon.atlas, m_ExtendShopIcon.atlas.GetIndexByName("OrderShop2"));
			m_ExtendShopIcon.scale = m_ExtendShopIconScale[3];
			m_ShopBg.transform.localPosition = m_ShopBgPosition[3];
			break;
		}
		m_ExtendShopIcon.Commit();
	}
}
