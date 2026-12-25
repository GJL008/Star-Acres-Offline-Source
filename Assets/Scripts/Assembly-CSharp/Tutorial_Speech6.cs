public class Tutorial_Speech6 : TutorialBase2<Tutorial_Speech6>
{
	private enum StateList
	{
		MSG0 = 0
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.CAT, 10);
	}
}
