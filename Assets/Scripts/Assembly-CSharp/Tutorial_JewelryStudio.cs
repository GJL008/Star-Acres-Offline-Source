public class Tutorial_JewelryStudio : TutorialBase2<Tutorial_JewelryStudio>
{
	public enum StateList
	{
		AKINDOSPEECH36 = 0
	}

	public void AKINDOSPEECH36()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 36);
	}
}
