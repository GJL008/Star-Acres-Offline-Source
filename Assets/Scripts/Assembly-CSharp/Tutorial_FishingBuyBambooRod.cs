public class Tutorial_FishingBuyBambooRod : TutorialBase2<Tutorial_FishingBuyBambooRod>
{
	public enum StateList
	{
		WAIT_TUTORIAL_OF_LETS_FISHING = 0,
		WAIT_FISHING_LEVEL = 1,
		WAIT_FINISH_FISHING = 2,
		SPEECH = 3,
		SHOP0 = 4,
		SHOP1 = 5
	}

	private static bool m_HasFishingFinish;

	public void WAIT_TUTORIAL_OF_LETS_FISHING()
	{
	}

	public void WAIT_FISHING_LEVEL()
	{
		SaveProgress();
	}

	public void WAIT_FINISH_FISHING()
	{
	}

	public void SPEECH()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 25);
	}

	public void SHOP0()
	{
		SaveProgress();
		SetArrowOnShopButtonAndWait(ShopType.FISH);
	}

	public void SHOP1()
	{
		SetArrowOnShopItemAndWait(ItemList.FISHROD2.ToString(), false);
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
			if (FishingController.sInstance.m_TutorialParam.NewRodLevel <= FishingController.GetLevel())
			{
				NextTutorial();
			}
			break;
		case 2:
			if (m_HasFishingFinish)
			{
				FishingPoint.Quit();
				NextTutorial(0.5f);
			}
			break;
		case 5:
			if (FishingController.sInstance.m_RodList.ContainsKey(ItemList.FISHROD2.ToString()))
			{
				QuitTutorial();
			}
			break;
		case 3:
		case 4:
			break;
		}
	}

	public static void OnFinishFishing()
	{
		m_HasFishingFinish = true;
	}
}
