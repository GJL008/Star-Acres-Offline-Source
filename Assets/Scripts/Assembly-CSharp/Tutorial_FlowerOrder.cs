using UnityEngine;

public class Tutorial_FlowerOrder : TutorialBase2<Tutorial_FlowerOrder>
{
	public enum StateList
	{
		WAIT_GET_RED_ROSE = 0,
		WAIT_VISITOR_SPACE = 1,
		SPEECH28 = 2,
		START_TRACKING = 3,
		STOP_TRACKING = 4
	}

	private OrderShopCharaManager m_Cat;

	private int ORDER_ID = 6004;

	public void WAIT_GET_RED_ROSE()
	{
	}

	public void WAIT_VISITOR_SPACE()
	{
		SaveProgress();
	}

	public void SPEECH28()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.CAT, 28);
	}

	public void START_TRACKING()
	{
		SaveProgress();
		if (!(m_Cat == null))
		{
			GameCamera.StartTrackingToDefaultSizeHighSpeed(m_Cat.transform, Vector2.zero);
		}
		NextTutorial();
	}

	public void STOP_TRACKING()
	{
		if (m_Cat == null)
		{
			NextTutorial();
		}
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 0)
		{
			if (0 < PlayerController.GetItemCount(ItemList.FLORISTROSERED))
			{
				NextTutorial();
			}
		}
		else if (base.Progress == 1)
		{
			if (ShopLineManager.sInstance.m_VisitCats.Count < ShopLineManager.MaxVisitorCount() && m_Cat == null)
			{
				m_Cat = ShopLineManager.sInstance.SetVisitor(ShopLineManager.sInstance.m_LineStartBox.localPosition, ORDER_ID);
				if (m_Cat != null)
				{
					NextTutorial();
				}
			}
		}
		else if (base.Progress == 4 && (m_Cat.m_CharaState == OrderShopCharaManager.State.WAITSHOP || m_Cat.m_CharaState == OrderShopCharaManager.State.CLEARMOTION || m_Cat.m_CharaState == OrderShopCharaManager.State.BYEBYEMOTION))
		{
			GameCamera.StopTracking();
			NextTutorial();
		}
	}
}
