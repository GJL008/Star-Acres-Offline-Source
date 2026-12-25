public class Tutorial_UnlockOrderFormButton : TutorialBase2<Tutorial_UnlockOrderFormButton>
{
	private enum StateList
	{
		UNLOCK = 0
	}

	public void UNLOCK()
	{
		SaveProgress();
		TutorialController.sInstance.ActiveOrderLineButton();
		QuitTutorial();
	}
}
