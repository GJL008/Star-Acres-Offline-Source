public class Tutorial_BeeComplete : TutorialBase2<Tutorial_BeeComplete>
{
	private enum StateList
	{
		DUMMY = 0
	}

	public void DUMMY()
	{
	}

	public override bool IsAbort()
	{
		return true;
	}
}
