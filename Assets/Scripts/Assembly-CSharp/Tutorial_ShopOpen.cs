public class Tutorial_ShopOpen : TutorialBase2<Tutorial_ShopOpen>
{
	private enum StateList
	{
		WAIT = 0,
		SPEECH0 = 1,
		SHOPOPEN = 2,
		WAIT_ACTIVE_SHOPCAT = 3
	}

	private bool opened;

	public override void OnTutorialStart()
	{
		line.Controller.UnlockedOpenPlayerShop = true;
	}

	public override void OnTutorialResume(int progress)
	{
		line.Controller.UnlockedOpenPlayerShop = true;
	}

	public void WAIT()
	{
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 0 && (PlayerController.GetDummyLevel() >= 3 || TutorialController.IsTutorialEnd("Seed2")))
		{
			MoveTutorial(1);
		}
	}

	public void SPEECH0()
	{
		SaveProgress();
		if (opened)
		{
			MoveTutorial(3);
		}
		else
		{
			Speech(Tutorial.SpeechCatType.CAT, 6);
		}
	}

	public void SHOPOPEN()
	{
		if (opened)
		{
			MoveTutorial(3);
			return;
		}
		ShopOrderManager.sInstance.OpenShop();
		NextTutorial();
	}

	public void WAIT_ACTIVE_SHOPCAT()
	{
		SaveProgress();
	}

	public override void OnPreOpenPlayerShop()
	{
		ResetAdvertise();
	}

	public override void OnOpenPlayerShop()
	{
		if (!opened)
		{
			opened = true;
			NextTutorial();
		}
	}

	private bool _IsShopCatActive()
	{
		return OrderShopPositionManager.sInstance.m_Cat.gameObject.activeSelf;
	}

	public override bool IsAbort()
	{
		return TutorialSaveManager.GetShopOpenData() && _IsShopCatActive();
	}

	public static void DebugSkip()
	{
		TutorialController.sInstance.UnlockedOpenPlayerShop = true;
	}
}
