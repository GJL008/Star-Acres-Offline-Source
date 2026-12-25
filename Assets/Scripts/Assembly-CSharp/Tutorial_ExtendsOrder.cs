public class Tutorial_ExtendsOrder : TutorialBase2<Tutorial_ExtendsOrder>
{
	public enum StateList
	{
		WAIT = 0,
		MSG = 1
	}

	private static OrderShopCharaManager orderCat;

	public void WAIT()
	{
	}

	public void MSG()
	{
		Speech(Tutorial.SpeechCatType.VISITOR_CAT, 21, 1.4f, false);
	}

	protected override void Update()
	{
		base.Update();
		if (orderCat != null && base.Progress == 0)
		{
			MoveTutorial(1);
		}
	}

	public static void SetOrder(OrderShopCharaManager cat)
	{
		if (FriendIslandController.In())
		{
			return;
		}
		foreach (OrderShopModel.SpecialPresent specialItem in cat.m_SpecialItemList)
		{
			if (specialItem.ItemId == 34)
			{
				orderCat = cat;
				return;
			}
		}
		orderCat = null;
	}
}
