public class Tutorial_FishingOrderComplete : TutorialBase2<Tutorial_FishingOrderComplete>
{
	public enum StateList
	{
		WAIT_FINISH_FISHING_ORDER = 0
	}

	private static bool HasOrderFinish;

	public void WAIT_FINISH_FISHING_ORDER()
	{
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 0 && HasOrderFinish)
		{
			NextTutorial();
		}
	}

	public static void OnFinishFishingOrder()
	{
		HasOrderFinish = true;
	}

	public override bool IsAbort()
	{
		return FishingController.GetLevel() >= 4;
	}
}
