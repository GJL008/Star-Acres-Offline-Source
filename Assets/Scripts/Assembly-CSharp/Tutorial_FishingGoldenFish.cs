public class Tutorial_FishingGoldenFish : TutorialBase2<Tutorial_FishingGoldenFish>
{
	public enum StateList
	{
		WAIT_TUTORIAL_OF_LETS_FISHING = 0,
		WAIT_OVER_FISHING_LEVEL = 1,
		WAIT_OVER_FISHING_EXP = 2,
		WAIT_FISH_GOLDFISH = 3,
		FINISH_GOLDFISH_MODE = 4
	}

	private static bool m_IsGoldFishMode;

	private static bool m_HasGoldFishModeFinished;

	public void WAIT_TUTORIAL_OF_LETS_FISHING()
	{
	}

	public void WAIT_OVER_FISHING_LEVEL()
	{
	}

	public void WAIT_OVER_FISHING_EXP()
	{
	}

	public void WAIT_FISH_GOLDFISH()
	{
		SaveProgress();
		m_IsGoldFishMode = true;
	}

	public void FINISH_GOLDFISH_MODE()
	{
		m_IsGoldFishMode = false;
		QuitTutorial();
	}

	protected override void Update()
	{
		base.Update();
		switch (base.Progress)
		{
		case 0:
			if (TutorialController.IsTutorialEnd("LetsFishing"))
			{
				NextTutorial();
			}
			break;
		case 1:
			if (FishingController.sInstance.m_TutorialParam.GoldFishLevel <= FishingController.sInstance.m_FishingLevel)
			{
				NextTutorial();
			}
			break;
		case 2:
			if (FishingController.sInstance.m_TutorialParam.GoldFishExp <= FishingController.sInstance.m_FishingExp)
			{
				NextTutorial();
			}
			break;
		case 3:
			if (m_HasGoldFishModeFinished)
			{
				NextTutorial();
			}
			break;
		}
	}

	public static bool IsGoldFishMode()
	{
		return m_IsGoldFishMode;
	}

	public static void OnFinishGoldFishMode()
	{
		m_HasGoldFishModeFinished = true;
	}
}
