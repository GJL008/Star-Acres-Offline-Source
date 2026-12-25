using UnityEngine;

public class OrderCatPopupManager : MonoBehaviour
{
	private enum PopupState
	{
		NONE = -1,
		OPEN = 0,
		OPENED = 1,
		CLOSE = 2,
		CLOSED = 3
	}

	public exSprite m_ItemSprite;

	private exAtlas m_ItemAtlas;

	private float m_CloseWateTime = 20f;

	private float m_ChangeItemTime = 10f;

	private ItemList[] m_Items = new ItemList[4];

	private bool m_OpenParam;

	private int m_ViewItemNum;

	private float m_OpenAnimDeltaTime;

	private PopupState m_PopupState;

	private float m_WaitDeltaTime;

	private float m_AlwaysAnimationDeltaTime;

	private bool m_AlwaysAnimationSwitcher;

	private void Start()
	{
		m_ItemAtlas = m_ItemSprite.atlas;
		base.transform.localScale = Vector3.zero;
	}

	private void Update()
	{
		if (m_OpenParam)
		{
			AlwaysAnimation();
			switch (m_PopupState)
			{
			case PopupState.OPEN:
				OpenPopup();
				break;
			case PopupState.OPENED:
				OpenedPopup();
				break;
			case PopupState.CLOSE:
				ClosePopup();
				break;
			case PopupState.CLOSED:
				ClosedPopup();
				break;
			}
		}
	}

	public void AlwaysAnimation()
	{
		m_AlwaysAnimationDeltaTime += ((!m_AlwaysAnimationSwitcher) ? (-0.05f) : 0.05f);
		base.transform.localPosition = Vector3.Lerp(new Vector3(-0.9f, 2f, 0f), new Vector3(-0.9f, 2.1f, 0f), m_AlwaysAnimationDeltaTime);
		if (m_AlwaysAnimationSwitcher && m_AlwaysAnimationDeltaTime >= 1f)
		{
			m_AlwaysAnimationSwitcher = false;
		}
		else if (!m_AlwaysAnimationSwitcher && m_AlwaysAnimationDeltaTime <= 0f)
		{
			m_AlwaysAnimationSwitcher = true;
		}
	}

	public void SetOpenParam(bool param, ItemList[] items)
	{
		m_OpenParam = param;
		m_Items = items;
		if (m_OpenParam)
		{
			base.gameObject.SetActive(true);
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}

	private void OpenPopup()
	{
		m_OpenAnimDeltaTime += 0.2f;
		base.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, m_OpenAnimDeltaTime);
		if (m_OpenAnimDeltaTime >= 1f)
		{
			m_OpenAnimDeltaTime = 0f;
			m_PopupState = PopupState.OPENED;
		}
	}

	private void OpenedPopup()
	{
		m_WaitDeltaTime += 0.1f;
		if (m_WaitDeltaTime >= m_ChangeItemTime * 4f)
		{
			m_PopupState = PopupState.CLOSE;
			m_ViewItemNum = 0;
			m_WaitDeltaTime = 0f;
		}
		else if (m_WaitDeltaTime >= m_ChangeItemTime * 3f)
		{
			if (m_Items[3] != ItemList.NONE && m_ViewItemNum != 3)
			{
				m_ViewItemNum = 3;
				SpriteUtility.SetItemSprite(m_ItemSprite, m_Items[3]);
			}
		}
		else if (m_WaitDeltaTime >= m_ChangeItemTime * 2f)
		{
			if (m_Items[2] != ItemList.NONE && m_ViewItemNum != 2)
			{
				m_ViewItemNum = 2;
				SpriteUtility.SetItemSprite(m_ItemSprite, m_Items[2]);
			}
		}
		else if (m_WaitDeltaTime >= m_ChangeItemTime)
		{
			if (m_Items[1] != ItemList.NONE && m_ViewItemNum != 1)
			{
				m_ViewItemNum = 1;
				SpriteUtility.SetItemSprite(m_ItemSprite, m_Items[1]);
			}
		}
		else if (m_WaitDeltaTime >= 0f && m_Items[0] != ItemList.NONE)
		{
			m_ViewItemNum = 0;
			SpriteUtility.SetItemSprite(m_ItemSprite, m_Items[0]);
		}
	}

	private void ClosePopup()
	{
		m_OpenAnimDeltaTime += 0.2f;
		base.transform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, m_OpenAnimDeltaTime);
		if (m_OpenAnimDeltaTime >= 1f)
		{
			m_OpenAnimDeltaTime = 0f;
			m_PopupState = PopupState.CLOSED;
			SpriteUtility.SetItemSprite(m_ItemSprite, m_Items[0]);
		}
	}

	private void ClosedPopup()
	{
		m_WaitDeltaTime += 0.1f;
		if (m_WaitDeltaTime >= m_CloseWateTime)
		{
			m_WaitDeltaTime = 0f;
			m_PopupState = PopupState.OPEN;
		}
	}
}
