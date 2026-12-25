public class Tutorial_PurchaseAstragalus : TutorialBase2<Tutorial_PurchaseAstragalus>
{
	public enum StateList
	{
		MSG0 = 0,
		SHOP0 = 1,
		SHOP1 = 2
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.AKINDO, 4);
	}

	public void SHOP0()
	{
		SetArrowOnShopButtonAndWait(ShopType.CROP);
	}

	public void SHOP1()
	{
		SetArrowOnShopItemAndWait("ASTRAGALUS");
	}
}
