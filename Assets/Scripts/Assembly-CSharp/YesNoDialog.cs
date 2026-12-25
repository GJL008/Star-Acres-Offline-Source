using System;

public class YesNoDialog : DialogBase
{
	public TextMeshHelper Text;

	private Action actionYes;

	private Action actionNo;

	private bool isPressedYes;

	public void SetMessage(string message)
	{
		Text.text = message;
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
		if (!isPressedYes && actionNo != null)
		{
			actionNo();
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
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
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
