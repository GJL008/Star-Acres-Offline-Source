using UnityEngine;

public class RockStarGetItem : MonoBehaviour
{
	private ItemList m_GetItem;

	public exSprite m_ItemIcon;

	private PresentItemType m_PresentType;

	private Vector3 m_PrevInputPosition;

	private int m_PresentCount;

	public UIGetCoinAnimation m_UIGetCoin;

	public UIGetItemAnimation m_UIGetItem;

	public UIGetRubyAnimation m_UIGetRuby;

	public GameObject m_GameObjectChild;

	public GameObject m_CountBg;

	public TextMeshHelper m_CountText;

	private void Start()
	{
		SetItem();
	}

	private void Update()
	{
	}

	public void SetItem()
	{
		SpriteUtility.SetItemSprite(m_ItemIcon, m_GetItem);
		m_CountBg.SetActive(false);
	}

	public void SetGetItem(ItemList item)
	{
		m_GetItem = item;
	}

	public void SetPresentType(PresentItemType type)
	{
		m_PresentType = type;
	}

	public void SetPresentCount(int count)
	{
		m_PresentCount = count;
	}

	public void UIGetItemCreate()
	{
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		Vector3 zero3 = Vector3.zero;
		GameObject gameObject = null;
		switch (m_PresentType)
		{
		case PresentItemType.COIN:
		{
			gameObject = Object.Instantiate(m_UIGetCoin.gameObject);
			UIGetCoinAnimation component2 = gameObject.GetComponent<UIGetCoinAnimation>();
			if (component2 != null)
			{
				component2.m_AddMoneyCount = m_PresentCount;
			}
			gameObject.transform.parent = UIController.sInstance.m_CoinIcon.transform;
			zero = TouchController.sInstance.m_GameCamera.WorldToScreenPoint(m_GameObjectChild.transform.position);
			zero2 = TouchController.sInstance.m_UICamera.ScreenToWorldPoint(zero);
			zero3 = new Vector3(zero2.x, zero2.y, 0f);
			gameObject.transform.position = zero3;
			break;
		}
		case PresentItemType.PRODUCT:
		{
			gameObject = Object.Instantiate(m_UIGetItem.gameObject);
			UIGetItemAnimation component3 = gameObject.GetComponent<UIGetItemAnimation>();
			if (component3 != null)
			{
				component3.SetItemSprite(m_GetItem);
			}
			gameObject.transform.parent = UIController.sInstance.m_ShutterIcon.transform;
			zero = TouchController.sInstance.m_GameCamera.WorldToScreenPoint(m_GameObjectChild.transform.position);
			zero2 = TouchController.sInstance.m_UICamera.ScreenToWorldPoint(zero);
			zero3 = new Vector3(zero2.x, zero2.y, 0f);
			gameObject.transform.position = zero3;
			PlayerController.AddItemCount(m_GetItem, 1);
			break;
		}
		case PresentItemType.DECOPART:
		{
			gameObject = Object.Instantiate(m_UIGetItem.gameObject);
			UIGetItemAnimation component = gameObject.GetComponent<UIGetItemAnimation>();
			if (component != null)
			{
				component.SetItemSprite(m_GetItem);
			}
			gameObject.transform.parent = UIController.sInstance.m_ShopIcon.transform;
			zero = TouchController.sInstance.m_GameCamera.WorldToScreenPoint(m_GameObjectChild.transform.position);
			zero2 = TouchController.sInstance.m_UICamera.ScreenToWorldPoint(zero);
			zero3 = new Vector3(zero2.x, zero2.y, 0f);
			gameObject.transform.position = zero3;
			PlayerController.AddBoxItemList(m_GetItem);
			break;
		}
		}
		Object.Destroy(base.gameObject);
	}

	public void ActiveCountBg()
	{
		if (m_PresentType == PresentItemType.COIN)
		{
			m_CountBg.SetActive(true);
			m_CountText.SetText("+" + m_PresentCount);
		}
	}
}
