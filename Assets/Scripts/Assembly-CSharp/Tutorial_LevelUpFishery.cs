public class Tutorial_LevelUpFishery : TutorialBase2<Tutorial_LevelUpFishery>
{
	public enum StateList
	{
		WAIT_NEW_BOAT = 0,
		AKINDOSPEECH42 = 1,
		SHOP0 = 2,
		SHOP1 = 3
	}

	private static bool HasTappedShopButton;

	private static bool HasTappedNewBoat;

	private static bool IsTutorialSkip;

	private ItemList BuyableBoat = ItemList.NONE;

	public void WAIT_NEW_BOAT()
	{
	}

	public void AKINDOSPEECH42()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 42);
	}

	public void SHOP0()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		SetArrowOnShopButtonAndWait(ShopType.FISH);
	}

	public void SHOP1()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		BuyableBoat = FisheryController.sInstance.GetNextBoatInShop();
		SetArrowOnShopItemAndWait(BuyableBoat.ToString(), false);
	}

	protected override void Update()
	{
		base.Update();
		switch (base.Progress)
		{
		case 0:
			if (FisheryController.sInstance.m_HasExtended && FishingController.sInstance.m_FishingLevel >= 11)
			{
				NextTutorial();
			}
			break;
		case 3:
			if (HasTappedNewBoat)
			{
				NextTutorial();
			}
			else if (FisheryController.sInstance.GetNextBoatInShop() == ItemList.NONE)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 1:
		case 2:
			break;
		}
	}

	public static void OnTapShopButton()
	{
		HasTappedShopButton = true;
	}

	public static void OnTapNewBoat()
	{
		HasTappedNewBoat = true;
	}

	public static void OnTutorialSkip()
	{
		IsTutorialSkip = true;
	}

	public override void OnTutorialSkipFromServer()
	{
		base.OnTutorialSkipFromServer();
	}
}
