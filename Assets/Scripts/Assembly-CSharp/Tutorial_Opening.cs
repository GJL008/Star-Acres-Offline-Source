public class Tutorial_Opening : TutorialBase2<Tutorial_Opening>
{
	private enum StateList
	{
		MSG0 = 0
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.CAT, 1);
	}
}
