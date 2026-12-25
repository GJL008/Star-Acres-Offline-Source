public class Tutorial_ExtendShopAfter : TutorialBase2<Tutorial_ExtendShopAfter>
{
	private enum StateList
	{
		DELAY = 0,
		MSG0 = 1
	}

	public void DELAY()
	{
		NextTutorial(1f);
	}

	public void MSG0()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 15);
	}
}
