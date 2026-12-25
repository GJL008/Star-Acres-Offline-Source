public class Tutorial_Bakery : TutorialBase2<Tutorial_Bakery>
{
	public enum StateList
	{
		START0 = 0,
		MSG0 = 1,
		SHOP0 = 2,
		SHOP1 = 3,
		WAIT_PURCHASE = 4
	}

	public void START0()
	{
		if (TutorialUtility.GetBakery() != null)
		{
			QuitTutorial();
		}
		else
		{
			NextTutorial();
		}
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.AKINDO, 8);
	}

	public void SHOP0()
	{
		SetArrowOnShopButtonAndWait(ShopType.BUILDING);
	}

	public void SHOP1()
	{
		SetArrowOnShopItemAndWait("BAKERY");
	}

	public void WAIT_PURCHASE()
	{
		WaitPurchaseObjectIfEndForceDisposition("BAKERY");
	}

	public override bool IsAbort()
	{
		return base.Progress != 4 && TutorialUtility.GetBakery() != null;
	}
}
