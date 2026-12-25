using UnityEngine;

public class TutorialBackGround : DialogBase
{
	public new static TutorialBackGround sInstance;

	public Transform m_TutorialHandParent;

	public TutorialHand m_TutorialHand;

	public GameObject m_CloseButton;

	public TutorialController m_TutorialController;

	protected override void StartOpen()
	{
		OpenAnimetionStart();
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
		OpenAnimetionFinish();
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
		CloseAnimetionFinish();
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			if (m_CloseButton.gameObject.activeSelf)
			{
				m_TutorialController.ButtonReleased(iButton);
			}
			break;
		}
	}

	public void OpenAnimetionStart()
	{
		TouchController.m_TouchableFlag = false;
		m_CloseButton.gameObject.SetActive(false);
	}

	public void OpenAnimetionFinish()
	{
		TutorialController.OnFinishBGOpen();
	}

	public void CloseAnimetionStart()
	{
	}

	public void CloseAnimetionFinish()
	{
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
