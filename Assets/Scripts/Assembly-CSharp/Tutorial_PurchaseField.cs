public class Tutorial_PurchaseField : TutorialBase2<Tutorial_PurchaseField>
{
	public enum StateList
	{
		MSG0 = 0,
		SHOP0 = 1,
		SHOP2 = 2,
		WAIT_SHOP2 = 3,
		MSG1 = 4,
		SHOP_B1 = 5,
		SHOP_B3 = 6,
		WAIT_SHOPB3 = 7
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.AKINDO, 1);
		SaveProgress();
	}

	public void SHOP0()
	{
		SetArrowOnShopButtonAndWait(ShopType.CROP);
	}

	public void SHOP2()
	{
		SetArrowOnShopItemAndWait("FIELD");
	}

	public void WAIT_SHOP2()
	{
		SaveProgress();
		NextTutorial(1f);
	}

	public void MSG1()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 2);
	}

	public void SHOP_B1()
	{
		SetArrowOnShopButtonAndWait(ShopType.CROP);
		SaveProgress();
	}

	public void SHOP_B3()
	{
		SetArrowOnShopItemAndWait("FIELD");
	}

	public void WAIT_SHOPB3()
	{
		SaveProgress();
		NextTutorial(2f);
	}

	private int _GetNewFields()
	{
		FieldManager[] fieldsByID = TutorialUtility.GetFieldsByID(new int[4] { 4, 5, 6, 7 });
		int num = 0;
		FieldManager[] array = fieldsByID;
		foreach (FieldManager fieldManager in array)
		{
			if (fieldManager != null)
			{
				num++;
			}
		}
		return num;
	}

	public override bool IsAbort()
	{
		return (_GetNewFields() >= 2 && base.Progress != 7) || PlayerController.IsMoveModeActived();
	}
}
