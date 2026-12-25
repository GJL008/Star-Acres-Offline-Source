using System.Collections.Generic;
using UnityEngine;

public class Tutorial_Order : TutorialBase2<Tutorial_Order>
{
	public enum StateList
	{
		MSG0 = 0,
		WAIT0 = 1,
		WAIT1 = 2,
		MOVECAMERA0 = 3,
		VISITOR0 = 4,
		CAT0 = 5,
		SHOP_OPEN_WAIT = 6,
		MSG1 = 7,
		DIALOG0 = 8,
		SHOP0 = 9,
		CLEAR_ORDER_WAIT = 10,
		WAIT_AND_QUIT = 11
	}

	private Transform visitorCatTransform;

	private bool cleared;

	public override void OnTutorialResume(int progress)
	{
		if (2 <= progress)
		{
			List<GameObject> visitCats = ShopLineManager.sInstance.m_VisitCats;
			if (visitCats.Count > 0)
			{
				visitorCatTransform = visitCats[0].transform;
			}
		}
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.CAT, 7);
	}

	public void WAIT0()
	{
		OrderShopCharaManager orderShopCharaManager = ShopLineManager.sInstance.SetVisitor(ShopLineManager.sInstance.m_LineStartBox.localPosition, 0);
		if (orderShopCharaManager == null)
		{
			QuitTutorial();
			return;
		}
		visitorCatTransform = orderShopCharaManager.transform;
		NextTutorial();
	}

	public void WAIT1()
	{
		SaveProgress();
		NextTutorial(1f);
	}

	public void MOVECAMERA0()
	{
		if (!_IfQuitFromVisitorCat())
		{
			StartCameraTracking(visitorCatTransform, new Vector2(0f, 1.5f), true);
			TouchController.m_TouchableFlag = false;
			NextTutorial(2f);
		}
	}

	public void VISITOR0()
	{
		if (!_IfQuitFromVisitorCat())
		{
			SaveProgress();
		}
	}

	public void CAT0()
	{
		if (!_IfQuitFromVisitorCat())
		{
			SaveProgress();
			SetArrowOnShop();
		}
	}

	public void SHOP_OPEN_WAIT()
	{
		WaitOrderShopOpened();
	}

	public override void OnOrderShopFinishOpen(OrderShopCharaManager cat)
	{
		base.OnOrderShopFinishOpen(cat);
		if (base.Progress < 6)
		{
			MoveTutorial(7, 0.5f);
		}
	}

	public void MSG1()
	{
		Speech(Tutorial.SpeechCatType.VISITOR_CAT, 8, 1.4f, false);
	}

	public void DIALOG0()
	{
		OpenDialog("ORDERTUTORIALTITLE1", "ORDERTUTORIALCOMMENT1", line.Controller.m_animeOrderPrefab, "Tutorial_Order", false);
	}

	public void SHOP0()
	{
		PrevTutorialOffset = 4;
		ActiveArrowOnPlayerShopItemAndWait("Item");
	}

	public void CLEAR_ORDER_WAIT()
	{
		PrevTutorialOffset = 5;
		WaitClearOrder();
	}

	public void WAIT_AND_QUIT()
	{
		SaveProgress();
		NextTutorial(3f);
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 4 && visitorCatTransform != null && TutorialUtility.IsAdjustShop(visitorCatTransform))
		{
			TouchController.m_TouchableFlag = true;
			StopCameraTracking();
			NextTutorial();
		}
	}

	private bool _IfQuitFromVisitorCat()
	{
		if (visitorCatTransform == null)
		{
			QuitTutorial();
			return true;
		}
		return false;
	}

	public override bool IsAbort()
	{
		if (cleared && base.Progress != 11)
		{
			return true;
		}
		if (PlayerController.GetDummyLevel() < 5)
		{
			return false;
		}
		if (base.Progress == 4 || base.Progress == 3)
		{
			TouchController.m_TouchableFlag = true;
		}
		return true;
	}

	public override void OnClearOrder(OrderShopCharaManager cat)
	{
		base.OnClearOrder(cat);
		cleared = true;
	}
}
