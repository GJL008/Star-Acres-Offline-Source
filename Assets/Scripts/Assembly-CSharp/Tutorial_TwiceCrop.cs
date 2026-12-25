public class Tutorial_TwiceCrop : TutorialBase2<Tutorial_TwiceCrop>
{
	private enum StateList
	{
		MSG0 = 0
	}

	public void MSG0()
	{
		OpenDialog("TWICECROPTUTORIALTITLE1", "TWICECROPTUTORIALCOMMENT1", line.Controller.m_twiceCropPrefab, string.Empty);
	}
}
