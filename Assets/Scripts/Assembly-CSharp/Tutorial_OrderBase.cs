using System.Collections.Generic;
using UnityEngine;

public class Tutorial_OrderBase : TutorialBase2<Tutorial_OrderBase>
{
	private enum StateList
	{
		WAIT0 = 0,
		WAIT1 = 1,
		MOVECAMERA0 = 2,
		VISITOR0 = 3,
		CAT0 = 4,
		CLEAR_ORDER_WAIT = 5,
		WAIT_AND_QUIT = 6
	}

	private bool cleared;

	private Transform visitorCatTransform;

	protected virtual int _GetOrderId()
	{
		return -1;
	}

	public override void OnTutorialResume(int progress)
	{
		if (1 <= progress)
		{
			List<GameObject> visitCats = ShopLineManager.sInstance.m_VisitCats;
			if (visitCats.Count > 0)
			{
				visitorCatTransform = visitCats[0].transform;
			}
		}
	}

	public void WAIT0()
	{
		ShopLineManager sInstance = ShopLineManager.sInstance;
		OrderShopCharaManager orderShopCharaManager = sInstance.SetVisitor(sInstance.m_LineStartBox.localPosition, _GetOrderId());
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
		NextTutorial(0.1f);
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

	public void CLEAR_ORDER_WAIT()
	{
		WaitClearOrder();
	}

	public void WAIT_AND_QUIT()
	{
		SaveProgress();
		NextTutorial(3f);
	}

	public override void OnClearOrder(OrderShopCharaManager cat)
	{
		base.OnClearOrder((OrderShopCharaManager)null);
		cleared = true;
	}

	public override void OnCloseShopOrderDialog()
	{
		base.OnCloseShopOrderDialog();
		if (!cleared)
		{
			MoveTutorial(4);
		}
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 3 && visitorCatTransform != null && TutorialUtility.IsAdjustShop(visitorCatTransform))
		{
			StopCameraTracking();
			TouchController.m_TouchableFlag = true;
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
		if (cleared && base.Progress != 6)
		{
			return true;
		}
		if (PlayerController.GetDummyLevel() < 5)
		{
			return false;
		}
		if (base.Progress == 3 || base.Progress == 2)
		{
			TouchController.m_TouchableFlag = true;
		}
		return true;
	}
}
