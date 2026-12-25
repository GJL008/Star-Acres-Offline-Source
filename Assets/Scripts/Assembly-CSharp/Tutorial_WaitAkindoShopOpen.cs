public class Tutorial_WaitAkindoShopOpen : TutorialBase2<Tutorial_WaitAkindoShopOpen>
{
	private enum StateList
	{
		WAIT = 0
	}

	public void WAIT()
	{
	}

	public override bool IsAbort()
	{
		return line.Controller.IsActivedShopButton();
	}
}
