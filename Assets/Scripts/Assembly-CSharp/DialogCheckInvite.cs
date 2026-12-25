public class DialogCheckInvite : DialogBase
{
	public override bool IsMoneyEnable()
	{
		return false;
	}

	protected new virtual void StartOpen()
	{
	}

	protected new virtual void Open()
	{
	}

	protected new virtual void FinishOpen()
	{
	}

	protected new virtual void Opened()
	{
	}

	protected new virtual void StartClose()
	{
	}

	protected new virtual void Close()
	{
	}

	protected new virtual void FinishClose()
	{
		Debug.Log(base.name + "is closed");
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
	}
}
