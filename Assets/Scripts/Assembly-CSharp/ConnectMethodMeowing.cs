public class ConnectMethodMeowing : DialogBase
{
	protected override void Update()
	{
		base.Update();
		CheckTouch();
	}

	protected override void StartOpen()
	{
		MoveFriendIslandDialog.SetCatPosition(base.transform.position.z, -5f);
	}

	protected override void FinishClose()
	{
		MoveFriendIslandDialog.ResetCatPosition();
		base.gameObject.SetActive(false);
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "Button_Start":
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.MeowConnectStart);
			UIController.OpenDialog("DialogSearchMeowing");
			UIController.CloseDialog(base.name);
			break;
		case "Close":
			UIController.CloseDialog(base.name);
			break;
		case "CloseButton":
			UIController.CloseDialog(base.name);
			break;
		}
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}
}
