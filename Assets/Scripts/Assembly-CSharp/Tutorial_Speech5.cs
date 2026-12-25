public class Tutorial_Speech5 : TutorialBase2<Tutorial_Speech5>
{
	private enum StateList
	{
		MSG0 = 0
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.CAT, 5);
	}
}
