using UnityEngine;

public class Tutorial_Beekeeping : TutorialBase2<Tutorial_Beekeeping>
{
	public enum StateList
	{
		SKIP0 = 0,
		MSG0 = 1,
		SKIP1 = 2,
		SHOP_A1 = 3,
		SHOP_A2 = 4,
		SHOP_A3 = 5,
		WAIT_SHOP_A3 = 6,
		SKIP2 = 7,
		MSG1 = 8,
		SKIP3 = 9,
		SHOP_B1 = 10,
		SHOP_B2 = 11,
		SKIP4 = 12
	}

	private Transform apiary;

	private Transform[] bee;

	public void SKIP0()
	{
		apiary = TutorialUtility.GetApiary();
		if (apiary != null)
		{
			MoveTutorial(7);
		}
		else
		{
			NextTutorial();
		}
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.AKINDO, 4);
	}

	public void SKIP1()
	{
		apiary = TutorialUtility.GetApiary();
		if (apiary != null)
		{
			MoveTutorial(7);
		}
		else
		{
			NextTutorial();
		}
	}

	public void SHOP_A1()
	{
		SetArrowOnShopButtonAndWait(ShopType.ANIMAL);
	}

	public void SHOP_A2()
	{
		SetArrowOnShopItemAndWait("APIARY");
	}

	public void SHOP_A3()
	{
		WaitPurchaseObjectIfEndForceDisposition("APIARY");
	}

	public void WAIT_SHOP_A3()
	{
		NextTutorial(3f);
	}

	public void SKIP2()
	{
		apiary = TutorialUtility.GetApiary();
		if (_GetBeeCount() >= 1)
		{
			MoveTutorial(12);
		}
		else
		{
			NextTutorial();
		}
	}

	public void MSG1()
	{
		Speech(Tutorial.SpeechCatType.AKINDO, 5);
	}

	public void SKIP3()
	{
		SKIP2();
	}

	public void SHOP_B1()
	{
		SetArrowOnShopButtonAndWait(ShopType.ANIMAL);
	}

	public void SHOP_B2()
	{
		SetArrowOnShopItemAndWait("BEE");
	}

	public void SKIP4()
	{
		QuitTutorial();
	}

	public void MSG2()
	{
		bee = TutorialUtility.GetBee();
		Speech(Tutorial.SpeechCatType.AKINDO, 6);
	}

	public void SKIP5()
	{
		SKIP4();
	}

	public void SHOP_C1()
	{
		SetArrowOnShopButtonAndWait(ShopType.ANIMAL);
	}

	public void SHOP_C2()
	{
		SetArrowOnShopItemAndWait("BEE");
	}

	private int _GetBeeCount()
	{
		if (apiary == null)
		{
			apiary = TutorialUtility.GetApiary();
		}
		bee = TutorialUtility.GetBee();
		return (bee != null) ? bee.Length : 0;
	}

	protected override void Update()
	{
		base.Update();
		if (3 <= base.Progress && base.Progress <= 4 && TutorialUtility.GetApiary() != null)
		{
			MoveTutorial(7);
		}
	}

	public override bool IsAbort()
	{
		return PlayerController.GetItemCount(ItemList.HONEY) > 0;
	}
}
