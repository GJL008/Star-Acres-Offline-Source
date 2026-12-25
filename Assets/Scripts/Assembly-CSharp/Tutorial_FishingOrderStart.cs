using System.Collections.Generic;
using UnityEngine;

public class Tutorial_FishingOrderStart : TutorialBase2<Tutorial_FishingOrderStart>
{
	public enum StateList
	{
		WAIT_TUTORIAL_OF_LETS_FISHING = 0,
		WAIT_AVAILABLE_RESPOND = 1,
		SPEECH25 = 2,
		SUMMON_CAT = 3,
		RESUME_ESCAPER = 4,
		OPEN_SHOP_DIALOG = 5
	}

	private static int FISHFISHHAKOFUGU = 1;

	private static int FISHFISHSABA = 2;

	private static int FISHFISHKATAKUCHIIWASHI = 4;

	private static int FISHFISHIIDAKO = 8;

	private static int FISHFISHYARIIKA = 16;

	private static int FISHFISHSURUMEIKA = 32;

	private static int FISHFISHSANMA = 64;

	private static int FISHFISHMAIWASHI = 128;

	private static int FISHFISHSHISHAMO = 256;

	private static Dictionary<int, int> m_AvailableFishingOrder = new Dictionary<int, int>
	{
		{
			3750,
			FISHFISHHAKOFUGU | FISHFISHSABA | FISHFISHKATAKUCHIIWASHI
		},
		{
			3751,
			FISHFISHHAKOFUGU | FISHFISHIIDAKO | FISHFISHSHISHAMO
		},
		{
			3752,
			FISHFISHHAKOFUGU | FISHFISHYARIIKA | FISHFISHSURUMEIKA
		},
		{
			3753,
			FISHFISHHAKOFUGU | FISHFISHMAIWASHI | FISHFISHSANMA
		},
		{
			3754,
			FISHFISHSABA | FISHFISHIIDAKO | FISHFISHKATAKUCHIIWASHI
		},
		{
			3755,
			FISHFISHSABA | FISHFISHYARIIKA | FISHFISHSHISHAMO
		},
		{
			3756,
			FISHFISHSABA | FISHFISHMAIWASHI | FISHFISHSURUMEIKA
		},
		{
			3757,
			FISHFISHIIDAKO | FISHFISHYARIIKA | FISHFISHSANMA
		},
		{
			3758,
			FISHFISHIIDAKO | FISHFISHMAIWASHI | FISHFISHKATAKUCHIIWASHI
		},
		{
			3759,
			FISHFISHYARIIKA | FISHFISHMAIWASHI | FISHFISHSHISHAMO
		}
	};

	private static Dictionary<int, int> m_AvailableFishingOrderAttend = new Dictionary<int, int>
	{
		{ 3750, FISHFISHKATAKUCHIIWASHI },
		{ 3751, FISHFISHSHISHAMO },
		{ 3752, FISHFISHSURUMEIKA },
		{ 3753, FISHFISHSANMA }
	};

	private static int m_GetFishes = 0;

	private static int m_OrderId = 0;

	private OrderShopCharaManager m_VisitorCatManager;

	public void WAIT_TUTORIAL_OF_LETS_FISHING()
	{
	}

	public void WAIT_AVAILABLE_RESPOND()
	{
	}

	public void SPEECH25()
	{
		Speech(Tutorial.SpeechCatType.CAT, 25);
	}

	public void SUMMON_CAT()
	{
		TouchController.m_TouchableFlag = false;
		m_VisitorCatManager = ShopLineManager.sInstance.SetVisitor(ShopLineManager.sInstance.m_LineStartBox.localPosition, m_OrderId);
		if (m_VisitorCatManager == null)
		{
			QuitTutorial();
			return;
		}
		GameCamera.StartTrackingToDefaultSizeHighSpeed(m_VisitorCatManager.transform, Vector2.zero);
		NextTutorial();
	}

	public void RESUME_ESCAPER()
	{
		SaveProgress();
	}

	public void OPEN_SHOP_DIALOG()
	{
		if (m_VisitorCatManager != null)
		{
			UIController.OpenShopOrderDialog(m_VisitorCatManager);
		}
		QuitTutorial();
	}

	protected override void Update()
	{
		base.Update();
		switch (base.Progress)
		{
		case 0:
			if (TutorialController.IsTutorialEnd("LetsFishing"))
			{
				NextTutorial();
			}
			break;
		case 1:
			if (m_OrderId != 0)
			{
				FishingPoint.Quit();
				NextTutorial(1f);
			}
			break;
		case 4:
			if (m_VisitorCatManager == null)
			{
				QuitTutorial();
			}
			else if (TutorialUtility.IsAdjustShop(m_VisitorCatManager.transform))
			{
				GameCamera.StopTracking();
				TouchController.m_TouchableFlag = true;
				NextTutorial();
			}
			break;
		case 2:
		case 3:
			break;
		}
	}

	public static void UpdateGetFishes()
	{
		if (PlayerController.GetItemCount(ItemList.FISHFISHHAKOFUGU) > 0 && (m_GetFishes & FISHFISHHAKOFUGU) == 0)
		{
			m_GetFishes |= FISHFISHHAKOFUGU;
		}
		if (PlayerController.GetItemCount(ItemList.FISHFISHSABA) > 0 && (m_GetFishes & FISHFISHSABA) == 0)
		{
			m_GetFishes |= FISHFISHSABA;
		}
		if (PlayerController.GetItemCount(ItemList.FISHFISHKATAKUCHIIWASHI) > 0 && (m_GetFishes & FISHFISHKATAKUCHIIWASHI) == 0)
		{
			m_GetFishes |= FISHFISHKATAKUCHIIWASHI;
		}
		if (PlayerController.GetItemCount(ItemList.FISHFISHIIDAKO) > 0 && (m_GetFishes & FISHFISHIIDAKO) == 0)
		{
			m_GetFishes |= FISHFISHIIDAKO;
		}
		if (PlayerController.GetItemCount(ItemList.FISHFISHYARIIKA) > 0 && (m_GetFishes & FISHFISHYARIIKA) == 0)
		{
			m_GetFishes |= FISHFISHYARIIKA;
		}
		if (PlayerController.GetItemCount(ItemList.FISHFISHSURUMEIKA) > 0 && (m_GetFishes & FISHFISHSURUMEIKA) == 0)
		{
			m_GetFishes |= FISHFISHSURUMEIKA;
		}
		if (PlayerController.GetItemCount(ItemList.FISHFISHSANMA) > 0 && (m_GetFishes & FISHFISHSANMA) == 0)
		{
			m_GetFishes |= FISHFISHSANMA;
		}
		if (PlayerController.GetItemCount(ItemList.FISHFISHMAIWASHI) > 0 && (m_GetFishes & FISHFISHMAIWASHI) == 0)
		{
			m_GetFishes |= FISHFISHMAIWASHI;
		}
		if (PlayerController.GetItemCount(ItemList.FISHFISHSHISHAMO) > 0 && (m_GetFishes & FISHFISHSHISHAMO) == 0)
		{
			m_GetFishes |= FISHFISHSHISHAMO;
		}
		foreach (int key in m_AvailableFishingOrder.Keys)
		{
			int num = m_AvailableFishingOrder[key];
			if ((m_GetFishes & num) == num)
			{
				m_OrderId = key;
				break;
			}
		}
		if (m_OrderId != 0 || FishingController.sInstance.m_TutorialParam.OrderLimitLevel > FishingController.sInstance.m_FishingLevel || FishingController.sInstance.m_TutorialParam.OrderLimitExp > FishingController.sInstance.m_FishingExp)
		{
			return;
		}
		foreach (int key2 in m_AvailableFishingOrderAttend.Keys)
		{
			int num2 = m_AvailableFishingOrderAttend[key2];
			if ((m_GetFishes & num2) == num2)
			{
				m_OrderId = key2;
				break;
			}
		}
	}

	public override bool IsAbort()
	{
		return FishingController.GetLevel() >= 4;
	}
}
