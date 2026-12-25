using UnityEngine;

public class ShutterBoxManager : MonoBehaviour
{
	public ItemList m_ItemName;

	public exSprite[] m_ItemSpriteList;

	public TextMeshHelper m_ItemCountText;

	public int m_Count;

	public exSprite m_MoveItemSprite;

	public TextMeshHelper m_MoveItemCount;

	public GameObject m_SoldOutObj;

	public exSprite m_SoldOutSprite;

	public Animation m_CounterBaseAnimation;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void SetShutterBoxParam(ItemList item, int count)
	{
		m_Count = count;
		m_ItemName = item;
		exAtlas atlas = m_ItemSpriteList[0].atlas;
		int num = m_Count / 10;
		if (num <= 0)
		{
			num = ((m_Count > 0) ? 1 : 0);
		}
		else if (num >= 9)
		{
			num = 9;
		}
		for (int i = 0; i < m_ItemSpriteList.Length; i++)
		{
			SpriteUtility.SetItemSprite(m_ItemSpriteList[i], item);
			m_ItemSpriteList[i].gameObject.SetActive(i < num);
		}
		SpriteUtility.SetItemSprite(m_MoveItemSprite, item);
		SpriteUtility.SetItemSprite(m_SoldOutSprite, item);
		if (m_Count > 0)
		{
			m_MoveItemCount.Color = Color.black;
			m_ItemCountText.Color = Color.black;
			m_SoldOutObj.SetActive(false);
			m_MoveItemSprite.gameObject.SetActive(true);
		}
		else
		{
			m_MoveItemCount.Color = Color.red;
			m_ItemCountText.Color = Color.red;
			m_SoldOutObj.SetActive(true);
			m_MoveItemSprite.gameObject.SetActive(false);
		}
		m_MoveItemCount.SetText(m_Count.ToString());
		m_ItemCountText.SetText(m_Count.ToString());
		m_MoveItemSprite.transform.name = m_ItemName.ToString();
	}

	public void SetShutterBoxParam(int count)
	{
		m_Count = count;
		int num = m_Count / 10;
		if (num <= 0)
		{
			num = ((m_Count > 0) ? 1 : 0);
		}
		else if (num >= 9)
		{
			num = 9;
		}
		for (int i = 0; i < m_ItemSpriteList.Length; i++)
		{
			m_ItemSpriteList[i].gameObject.SetActive(i < num);
		}
		if (m_Count > 0)
		{
			m_MoveItemCount.Color = Color.black;
			m_ItemCountText.Color = Color.black;
			m_SoldOutObj.SetActive(false);
			m_MoveItemSprite.gameObject.SetActive(true);
		}
		else
		{
			m_MoveItemCount.Color = Color.red;
			m_ItemCountText.Color = Color.red;
			m_SoldOutObj.SetActive(true);
			m_MoveItemSprite.gameObject.SetActive(false);
		}
		m_MoveItemCount.SetText(m_Count.ToString());
		m_ItemCountText.SetText(m_Count.ToString());
		m_CounterBaseAnimation.Play("ItemCounter");
	}
}
