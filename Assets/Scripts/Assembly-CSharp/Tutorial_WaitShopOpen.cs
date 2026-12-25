public class Tutorial_WaitShopOpen : TutorialBase2<Tutorial_WaitShopOpen>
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
		return IsShopOpend();
	}
}
