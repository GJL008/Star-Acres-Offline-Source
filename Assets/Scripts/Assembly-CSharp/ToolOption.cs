using UnityEngine;

public class ToolOption : MonoBehaviour
{
	public exSprite m_ToolOption1;

	public exSprite m_ToolOption2;

	private void Start()
	{
	}

	private void Update()
	{
		if (!m_ToolOption1.IsLoadComplete())
		{
			m_ToolOption1.GetComponent<Renderer>().enabled = false;
		}
		else
		{
			m_ToolOption1.GetComponent<Renderer>().enabled = true;
		}
		if (!m_ToolOption2.IsLoadComplete())
		{
			m_ToolOption2.GetComponent<Renderer>().enabled = false;
		}
		else
		{
			m_ToolOption2.GetComponent<Renderer>().enabled = true;
		}
	}

	public void ToolOptionSpriteSet(ItemList item)
	{
		switch (item)
		{
		case ItemList.AX10:
			SpriteUtility.SetItemSprite(m_ToolOption1, ItemList.AX);
			SpriteUtility.SetItemSprite(m_ToolOption2, ItemList.AX);
			if (!m_ToolOption1.IsLoadComplete())
			{
				m_ToolOption1.LoadDynamicSprite();
			}
			if (!m_ToolOption2.IsLoadComplete())
			{
				m_ToolOption2.LoadDynamicSprite();
			}
			break;
		case ItemList.PICKAX10:
			SpriteUtility.SetItemSprite(m_ToolOption1, ItemList.PICKAX);
			SpriteUtility.SetItemSprite(m_ToolOption2, ItemList.PICKAX);
			if (!m_ToolOption1.IsLoadComplete())
			{
				m_ToolOption1.LoadDynamicSprite();
			}
			if (!m_ToolOption2.IsLoadComplete())
			{
				m_ToolOption2.LoadDynamicSprite();
			}
			break;
		}
	}

	public void ToolOptionScale(Vector2 scale)
	{
		m_ToolOption1.scale = scale;
		m_ToolOption2.scale = scale;
	}
}
