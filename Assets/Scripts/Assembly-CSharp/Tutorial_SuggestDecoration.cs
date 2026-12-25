public class Tutorial_SuggestDecoration : TutorialBase2<Tutorial_SuggestDecoration>
{
	public enum StateList
	{
		WAIT_TAP_FW = 0,
		SHOW_DIALOG = 1
	}

	private static bool HasTappedFavorite;

	private static bool HasTappedFWIcon;

	public void WAIT_TAP_FW()
	{
		SaveProgress();
	}

	public void SHOW_DIALOG()
	{
		OpenDialog("FIREWORKSTUTORIALTITLE1", "FIREWORKSTUTORIALCOMMENT1", line.Controller.m_FireworksPrefab, string.Empty, false);
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 0 && HasTappedFWIcon)
		{
			NextTutorial();
		}
	}

	public static void OnTapFWIcon()
	{
		HasTappedFWIcon = true;
	}
}
