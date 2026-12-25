public class DialogCopy : DialogBase
{
	public TextMeshHelper m_MainText;

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		case "OkButton":
			UIController.CloseDialog(base.name);
			break;
		default:
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	protected override void StartOpen()
	{
		m_MainText.SetTextByKeyString("NEW_FRIEND_INVITE_COPY_TEXT", true, string.Empty);
	}

	public void initComplete()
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
		base.gameObject.SetActive(false);
	}
}
