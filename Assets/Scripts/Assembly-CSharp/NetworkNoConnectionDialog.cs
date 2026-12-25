using UnityEngine;

public class NetworkNoConnectionDialog : DialogBase
{
	public TextMeshHelper m_MainText;

	public GameObject m_RubyObject;

	public GameObject m_LoginBonusObject;

	public GameObject m_TwitterObject;

	public TextMeshHelper m_RubyText;

	public TextMeshHelper m_LoginBonusText;

	public TextMeshHelper m_TwitterText;

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	protected override void StartOpen()
	{
		m_MainText.SetTextByKeyString("NETWORK_NO_CONNECTION", true, string.Empty);
		m_RubyText.SetTextByKeyString("NETWORK_NO_CONNECTION_ADDRUBY", true, string.Empty);
		m_LoginBonusText.SetTextByKeyString("NETWORK_NO_CONNECTION_LOGINBONUS", true, string.Empty);
		m_TwitterText.SetTextByKeyString("NETWORK_NO_CONNECTION_TWITTER", true, string.Empty);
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
		TutorialLine.StopTutorial = false;
		TutorialLine.StopTutorialByNews = false;
		base.gameObject.SetActive(false);
	}

	public void SetDialog(string type)
	{
		switch (type)
		{
		case "Ruby":
			m_RubyObject.SetActive(true);
			m_LoginBonusObject.SetActive(false);
			m_TwitterObject.SetActive(false);
			break;
		case "LoginBonus":
			m_RubyObject.SetActive(false);
			m_LoginBonusObject.SetActive(true);
			m_TwitterObject.SetActive(false);
			break;
		case "Twitter":
			m_RubyObject.SetActive(false);
			m_LoginBonusObject.SetActive(false);
			m_TwitterObject.SetActive(true);
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
