using System;

public class AccessoryResetDialog : DialogBase
{
	private Action m_OnAccept;

	private Action m_OnCancel;

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			m_OnAccept = null;
			UIController.CloseDialog(base.name);
			break;
		case "AcceptButton":
			m_OnCancel = null;
			UIController.CloseDialog(base.name);
			break;
		}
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
		base.gameObject.SetActive(false);
		if (m_OnAccept != null)
		{
			m_OnAccept();
		}
		if (m_OnCancel != null)
		{
			m_OnCancel();
		}
	}

	public void SetCallback(Action onAccept, Action onCancel)
	{
		m_OnAccept = onAccept;
		m_OnCancel = onCancel;
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
