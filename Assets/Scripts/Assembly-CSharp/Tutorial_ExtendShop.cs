public class Tutorial_ExtendShop : TutorialBase2<Tutorial_ExtendShop>
{
	private enum StateList
	{
		MSG0 = 0,
		SHOP0 = 1,
		SHOP1 = 2
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.AKINDO, 12);
	}

	public void SHOP0()
	{
		SetArrowOnShopButtonAndWait(ShopType.ANIMAL);
	}

	public void SHOP1()
	{
		SetArrowOnShopItemAndWait("EXTENDSHOP", false);
	}

	public override bool IsAbort()
	{
		return ShopLevelController.GetShopLevel() >= 1;
	}
}
