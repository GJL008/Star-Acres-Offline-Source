using System;
using UnityEngine;

public class YesBackDialog : DialogBase
{
	[SerializeField]
	private TextMeshHelper m_MainText;

	[SerializeField]
	private TextMeshHelper m_BackText;

	[SerializeField]
	private TextMeshHelper m_YesText;

	private Action actionYes;

	private Action actionBack;

	private bool isPressedYes;

	public void SetMessage(string message, string backText, string yesText)
	{
		m_MainText.SetText(message);
		m_BackText.SetText(backText);
		m_YesText.SetText(yesText);
	}

	public void SetAction(Action actYes, Action actBack)
	{
		actionYes = actYes;
		actionBack = actBack;
	}

	protected override void StartOpen()
	{
		isPressedYes = false;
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
		if (!isPressedYes && actionBack != null)
		{
			actionBack();
		}
		else if (isPressedYes && actionYes != null)
		{
			actionYes();
		}
	}

	public void ButtonPressed(ButtonManager iButton)
	{
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "ButtonOK":
			isPressedYes = true;
			UIController.CloseDialog(base.name);
			break;
		case "ButtonByeBye":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
