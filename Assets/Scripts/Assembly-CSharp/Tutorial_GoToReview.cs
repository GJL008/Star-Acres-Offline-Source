public class Tutorial_GoToReview : TutorialBase2<Tutorial_GoToReview>
{
	private enum StateList
	{
		WAIT = 0,
		GO_TO_REVIEW = 1
	}

	public void WAIT()
	{
	}

	public void GO_TO_REVIEW()
	{
		Debug.Log("!!! Review !!!");
		Native.goReview();
		QuitTutorial();
	}

	protected override void Update()
	{
		base.Update();
		if (CharacterState_Decoparts_Trampoline.Used && base.Progress == 0)
		{
			MoveTutorial(1, 2f);
		}
	}
}
