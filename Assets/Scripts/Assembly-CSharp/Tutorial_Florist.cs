public class Tutorial_Florist : TutorialBase2<Tutorial_Florist>
{
	public enum StateList
	{
		NYASPEECH33 = 0,
		WAIT_OPEN_FLORST_MENU = 1,
		SPEECH29 = 2
	}

	public static bool HasOpenFloristMenu { get; set; }

	public void NYASPEECH33()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 33);
	}

	public void WAIT_OPEN_FLORST_MENU()
	{
		SaveProgress();
	}

	public void SPEECH29()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.CAT, 29, 0f, false);
	}

	protected override void Update()
	{
		base.Update();
		int progress = base.Progress;
		if (progress == 1 && HasOpenFloristMenu)
		{
			NextTutorial();
		}
	}
}
