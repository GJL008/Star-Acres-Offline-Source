using UnityEngine;

public class ShutterItemHitCheck : MonoBehaviour
{
	public GameObject m_HitObj;

	public GameObject m_ItemCountBase;

	public exSpriteFont m_ItemCountFont;

	public ItemList m_Item;

	public int m_ItemCount;

	private ShutterItemManager m_ShutterItemMng;

	private void Start()
	{
		m_ShutterItemMng = base.transform.parent.parent.GetComponent<ShutterItemManager>();
	}

	private void Update()
	{
	}

	private void OnTriggerStay(Collider other)
	{
		m_HitObj = other.gameObject;
	}

	public void SetItem(ItemList item)
	{
		m_Item = item;
	}

	public void SetCount(int num)
	{
		m_ItemCount = num;
		m_ItemCountFont.text = m_ItemCount.ToString();
		m_ItemCountBase.SetActive(true);
		GetComponent<BoxCollider>().enabled = m_ItemCount > 0;
	}

	public void DecrementCount(int num = 1)
	{
		m_ItemCount -= num;
		m_ItemCountFont.text = m_ItemCount.ToString();
		m_ShutterItemMng.SetItemCount(m_ItemCount, true);
		if (m_ItemCount <= 0)
		{
			m_ItemCountFont.topColor = Color.red;
			m_ItemCountFont.botColor = Color.red;
			GetComponent<BoxCollider>().enabled = false;
		}
		else
		{
			m_ItemCountFont.topColor = Color.black;
			m_ItemCountFont.botColor = Color.black;
		}
	}
}
