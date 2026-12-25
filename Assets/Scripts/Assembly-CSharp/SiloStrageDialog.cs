using UnityEngine;

public class SiloStrageDialog : DialogBase
{
	public exClipping m_Clipping;

	public GameObject m_ItemList;

	public exSprite m_MeterInner;

	private Vector3 m_InitMousePos;

	private bool m_isOverScroll;

	private float m_ScrollerEnd;

	private bool m_PressFlag;

	protected override void StartOpen()
	{
	}

	protected override void Open()
	{
		m_ItemList.transform.localPosition = new Vector3(0f, 0f, -10f);
	}

	protected override void FinishOpen()
	{
	}

	protected override void Opened()
	{
		CheckTouch();
		if (m_isOverScroll)
		{
			OverScrollCheck();
		}
		if (DialogBase.sInstance.m_LastTouchObj != m_ItemList)
		{
			OverScrollCheck();
			m_InitMousePos = Input.mousePosition - m_ItemList.transform.localPosition;
		}
	}

	protected override void StartClose()
	{
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		m_MeterInner.offset = Vector2.zero;
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		m_PressFlag = true;
		switch (iButton.name)
		{
		case "ItemList":
			m_InitMousePos = Input.mousePosition - m_ItemList.transform.localPosition;
			break;
		}
	}

	public void ButtonScrolled(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "ItemList":
			if (m_PressFlag)
			{
				m_ItemList.transform.localPosition = new Vector3(0f, 0f - (m_InitMousePos - Input.mousePosition).y, -10f);
				break;
			}
			m_InitMousePos = Input.mousePosition - m_ItemList.transform.localPosition;
			m_PressFlag = true;
			break;
		}
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		m_PressFlag = false;
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "ItemList":
			m_isOverScroll = true;
			m_ScrollerEnd = m_ItemList.GetComponent<BoxCollider>().size.y - m_Clipping.height;
			OverScrollCheck();
			break;
		}
	}

	public void Clipping(GameObject clipping)
	{
		foreach (Transform item in clipping.transform)
		{
			exPlane component = item.GetComponent<exPlane>();
			if (component != null)
			{
				m_Clipping.AddPlane(component);
			}
			Clipping(item.gameObject);
		}
	}

	public void OverScrollCheck()
	{
		Vector3 localPosition = m_ItemList.transform.localPosition;
		if (localPosition.y < 0f)
		{
			m_ItemList.transform.localPosition = Vector3.Lerp(localPosition, new Vector3(0f, 0f, -10f), (!((double)localPosition.y > -0.1)) ? 0.1f : 1f);
		}
		else if (localPosition.y > m_ScrollerEnd)
		{
			m_ItemList.transform.localPosition = Vector3.Lerp(localPosition, new Vector3(0f, m_ScrollerEnd, -10f), (!((double)(localPosition.y - m_ScrollerEnd) < 0.1)) ? 0.1f : 1f);
		}
		else if (m_isOverScroll && (localPosition.y == 0f || localPosition.y == m_ScrollerEnd))
		{
			m_isOverScroll = false;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
