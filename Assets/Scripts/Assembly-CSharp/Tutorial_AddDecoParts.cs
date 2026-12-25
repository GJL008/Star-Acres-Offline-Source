public class Tutorial_AddDecoParts : TutorialBase2<Tutorial_AddDecoParts>
{
	private enum StateList
	{
		ADD_DECOPARTS = 0,
		MSG0 = 1,
		SHOP0 = 2,
		SHOP1 = 3
	}

	public static readonly ItemList targetDecoparts = ItemList.TRAMPOLINE;

	public void ADD_DECOPARTS()
	{
		PlayerController.AddBoxItemList(targetDecoparts);
		ShopLevelController.AddYetCountItem(targetDecoparts);
		NextTutorial();
	}

	public void MSG0()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 9);
	}

	public void SHOP0()
	{
		SetArrowOnShopButtonAndWait(ShopType.CROP);
		SaveProgress();
	}

	public void SHOP1()
	{
		SetArrowOnShopItemAndWait(targetDecoparts.ToString());
	}
}
