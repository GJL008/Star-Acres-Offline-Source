public class Tutorial_FishingBuyRod : TutorialBase2<Tutorial_FishingBuyRod>
{
	public enum StateList
	{
		WAIT_TUTORIAL_OF_LETS_FISHING = 0,
		WAIT_FISHING_LEVEL = 1,
		WAIT_NEED = 2,
		SPEECH = 3,
		SHOP0 = 4,
		SHOP1 = 5
	}

	private static bool WasNeed;

	private static bool IsLoseMode;

	private ItemList BuyableRod = ItemList.NONE;

	public void WAIT_TUTORIAL_OF_LETS_FISHING()
	{
	}

	public void WAIT_FISHING_LEVEL()
	{
		SaveProgress();
	}

	public void WAIT_NEED()
	{
	}

	public void SPEECH()
	{
		SaveProgress();
		if (IsLoseMode)
		{
			Speech(Tutorial.SpeechCatType.AKINDO, 23);
		}
		else
		{
			Speech(Tutorial.SpeechCatType.AKINDO, 24);
		}
	}

	public void SHOP0()
	{
		SaveProgress();
		SetArrowOnShopButtonAndWait(ShopType.FISH);
	}

	public void SHOP1()
	{
		BuyableRod = FishingController.GetBuyableRod();
		SetArrowOnShopItemAndWait(BuyableRod.ToString(), false);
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
				WasNeed = false;
				NextTutorial();
			}
			break;
		case 2:
			if (WasNeed)
			{
				FishingPoint.Quit();
				NextTutorial();
			}
			break;
		case 5:
			if (FishingController.sInstance.m_RodList.ContainsKey(BuyableRod.ToString()))
			{
				NextTutorial();
			}
			break;
		case 3:
		case 4:
			break;
		}
	}

	public static void OnLose()
	{
		WasNeed = true;
		IsLoseMode = true;
	}

	public static void OnNeedAnotherRod()
	{
		if (!FishingController.HasEquipableRod() && FishingController.GetBuyableRod() != ItemList.NONE)
		{
			WasNeed = true;
			IsLoseMode = false;
		}
	}
}
