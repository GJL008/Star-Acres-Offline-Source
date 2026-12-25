using System;
using UnityEngine;

public class FishingAchieveAcceptDialog : DialogBase
{
	public enum AcceptType
	{
		Accept = 0,
		Exist = 1,
		NetworkError = 2
	}

	private TextMeshHelper m_Text;

	private GameObject m_AcceptObject;

	private GameObject m_ExistObject;

	private GameObject m_NetworkErrorObject;

	private Action m_AfterFunction;

	protected override void StartOpen()
	{
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
	}

	protected override void Opened()
	{
		CheckTouch();
	}

	protected override void StartClose()
	{
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		if (m_AfterFunction != null)
		{
			m_AfterFunction();
		}
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public void SetUp(AcceptType type, Action afterAct)
	{
		m_AfterFunction = afterAct;
		if (m_Text == null)
		{
			m_Text = base.transform.Find("MessageText").GetComponent<TextMeshHelper>();
		}
		TextMeshHelper text = m_Text;
		object keyString;
		switch (type)
		{
		case AcceptType.Accept:
			keyString = "FISHING_ACHIEVE_CLEAR";
			break;
		case AcceptType.Exist:
			keyString = "FISHING_ACHIEVE_EXIST";
			break;
		default:
			keyString = "FISHING_ACHIEVE_ERROR";
			break;
		}
		text.SetTextByKeyString((string)keyString, true, string.Empty);
		if (m_AcceptObject == null)
		{
			m_AcceptObject = base.transform.Find("AchieveAccept").gameObject;
		}
		if (m_ExistObject == null)
		{
			m_ExistObject = base.transform.Find("AchieveExist").gameObject;
		}
		if (m_NetworkErrorObject == null)
		{
			m_NetworkErrorObject = base.transform.Find("AchieveNetworkError").gameObject;
		}
		m_AcceptObject.SetActive(type == AcceptType.Accept);
		m_ExistObject.SetActive(type == AcceptType.Exist);
		m_NetworkErrorObject.SetActive(type == AcceptType.NetworkError);
		if (type == AcceptType.Accept)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.RodGet);
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
