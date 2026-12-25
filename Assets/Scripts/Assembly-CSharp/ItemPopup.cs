using System;
using UnityEngine;

public class ItemPopup : MonoBehaviour
{
	public static ItemPopup sInstance;

	private Vector3 aInputPosition;

	private Vector3 m_InitMousePos;

	private exSpriteBorder m_Border;

	private float m_DialogPos_X;

	private float m_DialogPos_Y;

	private float m_ScreenWidth;

	private float m_ScreenHeight;

	public exSpriteFont m_GrowTime;

	public exSprite m_Clock;

	private void Awake()
	{
		sInstance = this;
	}

	private void Start()
	{
		m_Border = base.gameObject.GetComponent<exSpriteBorder>();
		SetGrowTime();
		m_ScreenWidth = Screen.width;
		m_ScreenHeight = Screen.height;
	}

	private void Update()
	{
		if (m_Border.enabled && DialogBase.sInstance.m_LastTouchObj != base.transform.parent.gameObject)
		{
			SwitchVisibility(false);
		}
	}

	private void SetTouchPos()
	{
		if (Input.touchCount > 0)
		{
			aInputPosition = Input.GetTouch(0).position;
		}
		else if (Input.GetMouseButton(0))
		{
			aInputPosition = Input.mousePosition;
		}
	}

	private void SetDialogPos()
	{
		if (aInputPosition.x / m_ScreenWidth < 0.4f)
		{
			m_DialogPos_X = 330f;
		}
		else
		{
			m_DialogPos_X = -150f;
		}
		if (aInputPosition.y / m_ScreenHeight < 0.3f)
		{
			m_DialogPos_Y = 220f;
		}
		else if (aInputPosition.y / m_ScreenHeight < 0.7f)
		{
			m_DialogPos_Y = 0f;
		}
		else
		{
			m_DialogPos_Y = -200f;
		}
	}

	public void ButtonPressed(ButtonManager iButton)
	{
		SetTouchPos();
		SetDialogPos();
		SwitchVisibility(true);
		m_InitMousePos = aInputPosition;
		base.transform.localPosition = new Vector3(m_DialogPos_X, m_DialogPos_Y, -30f);
	}

	public void ButtonScrolled(ButtonManager iButton)
	{
		SetTouchPos();
		SetDialogPos();
		if (!m_Border.enabled)
		{
			m_InitMousePos = Input.mousePosition;
			base.transform.localPosition = new Vector3(m_DialogPos_X, m_DialogPos_Y, -30f);
			SwitchVisibility(true);
		}
		else
		{
			base.transform.localPosition = new Vector3(m_DialogPos_X, m_DialogPos_Y, -30f) - (m_InitMousePos - aInputPosition);
		}
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		SwitchVisibility(false);
	}

	private void SetGrowTime()
	{
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		m_GrowTime.text = ConvertTimer((int)itemList.Param[(int)Enum.Parse(typeof(ItemList), base.transform.parent.name)].WaitTime);
	}

	private string ConvertTimer(int s)
	{
		int num = s / 60;
		if (s < 60)
		{
			return "00:" + ZeroCheck(s);
		}
		if (s < 3600)
		{
			return ZeroCheck(num) + ":" + ZeroCheck(s - 60 * num);
		}
		int num2 = num / 60;
		num -= 60 * num2;
		return ZeroCheck(num2) + ":" + ZeroCheck(num) + ":" + ZeroCheck(s - 60 * num);
	}

	private string ZeroCheck(int num)
	{
		if (num < 10)
		{
			return "0" + num;
		}
		return num.ToString();
	}

	private void SwitchVisibility(bool e)
	{
		m_Border.enabled = e;
		m_GrowTime.enabled = e;
		m_Clock.enabled = e;
	}
}
