using System;

public class ExplorerPointEventDialog : DialogBase
{
	public Action m_OnClose;

	public void SetCallback(Action onClose)
	{
		m_OnClose = onClose;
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
		if (m_OnClose != null)
		{
			m_OnClose();
			m_OnClose = null;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
