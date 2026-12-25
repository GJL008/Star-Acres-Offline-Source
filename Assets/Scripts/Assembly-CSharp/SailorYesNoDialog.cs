using System;
using UnityEngine;

public class SailorYesNoDialog : DialogBase
{
	public TextMeshHelper Text;

	public TextMeshHelper YesText;

	public TextMeshHelper NoText;

	private Action actionYes;

	private Action actionNo;

	private bool isPressedYes;

	public void SetMessage(string message, string yes, string no)
	{
		Text.SetText(message);
		YesText.SetText(yes);
		NoText.SetText(no);
	}

	public void SetAction(Action actYes, Action actNo)
	{
		actionYes = actYes;
		actionNo = actNo;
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
		TouchController.m_TouchableFlag = true;
		if (!isPressedYes && actionNo != null)
		{
			actionNo();
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else if (isPressedYes && actionYes != null)
		{
			actionYes();
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public new void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "ButtonOK":
			isPressedYes = true;
			UIController.CloseDialog(this, null);
			break;
		case "ButtonNG":
			UIController.CloseDialog(this, null);
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
