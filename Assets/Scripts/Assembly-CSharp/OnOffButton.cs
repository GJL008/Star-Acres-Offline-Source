using UnityEngine;

public class OnOffButton : MonoBehaviour
{
	public enum ButtonType
	{
		SE = 0,
		BGM = 1,
		PUSH = 2,
		STOPPER = 3,
		SECURITY = 4,
		SNS = 5,
		NONE = 6
	}

	public const string SEICON = "set_switchIcon_1";

	public const string BGMICON = "set_switchIcon_2";

	public const string PUSHICON = "set_switchIcon_3";

	private readonly string SNS_ICON = "set_switchIcon_camera";

	public exSprite m_Button;

	public exSprite m_Icon;

	public GameObject m_OffGroup;

	public GameObject m_OnGroup;

	public Vector3 m_OnPosition;

	public Vector3 m_OffPosition;

	public bool m_IsOn;

	public ButtonType m_ButtonType;

	private void Start()
	{
		SetButtonType(m_ButtonType);
	}

	public void SetButtonType(ButtonType type)
	{
		int num = 0;
		switch (type)
		{
		default:
			return;
		case ButtonType.SE:
			num = m_Icon.atlas.GetIndexByName("set_switchIcon_1");
			break;
		case ButtonType.BGM:
			num = m_Icon.atlas.GetIndexByName("set_switchIcon_2");
			break;
		case ButtonType.PUSH:
			num = m_Icon.atlas.GetIndexByName("set_switchIcon_3");
			break;
		case ButtonType.SNS:
			num = m_Icon.atlas.GetIndexByName(SNS_ICON);
			break;
		case ButtonType.STOPPER:
		case ButtonType.SECURITY:
			return;
		}
		if (type != ButtonType.NONE || type != ButtonType.SECURITY || type != ButtonType.STOPPER)
		{
			m_Icon.SetSprite(m_Icon.atlas, num);
			m_Icon.Commit();
		}
	}

	public void On()
	{
		m_Button.gameObject.transform.localPosition = m_OnPosition;
		m_OnGroup.SetActive(true);
		m_OffGroup.SetActive(false);
		m_IsOn = true;
	}

	public void Off()
	{
		m_Button.gameObject.transform.localPosition = m_OffPosition;
		m_OffGroup.SetActive(true);
		m_OnGroup.SetActive(false);
		m_IsOn = false;
	}

	public void toggle()
	{
		if (m_IsOn)
		{
			Off();
		}
		else if (!m_IsOn)
		{
			On();
		}
	}
}
