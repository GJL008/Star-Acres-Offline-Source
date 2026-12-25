using UnityEngine;

public class Tutorial_AddCat : TutorialBase2<Tutorial_AddCat>
{
	private enum StateList
	{
		MSG1 = 0,
		SHOP0 = 1,
		SHOP1 = 2,
		WAIT = 3,
		TRACKING = 4,
		MSG2 = 5,
		DELAY = 6
	}

	private bool gotoMSG2;

	private Character cat;

	public void WAIT0()
	{
	}

	public void MSG1()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 3);
	}

	public void SHOP0()
	{
		SetArrowOnShopButtonAndWait(ShopType.NYANKO);
	}

	public void SHOP1()
	{
		SetArrowOnShopItemAndWait("NYANKO");
	}

	public void WAIT()
	{
	}

	public override void OnPurchaseNewCat(Character chara)
	{
		if (cat == null)
		{
			cat = chara;
			MoveTutorial(4, 0.1f);
		}
	}

	public void TRACKING()
	{
		if (!(cat == null))
		{
			SaveProgress();
			Transform catBalloon = TutorialUtility.GetCatBalloon();
			if (catBalloon == null)
			{
				catBalloon = cat.transform;
			}
			StartCameraTracking(catBalloon, Vector2.zero);
		}
	}

	private void _TrackingCamera()
	{
		if (!(cat == null) && base.Progress == 4 && !gotoMSG2)
		{
			TouchController.m_TouchableFlag = false;
			if (cat.gameObject.activeSelf)
			{
				TouchController.m_TouchableFlag = true;
				gotoMSG2 = true;
				StopCameraTracking();
				MoveTutorial(5, 2f);
			}
			_BreakBallon();
		}
	}

	protected override void Update()
	{
		base.Update();
		_TrackingCamera();
	}

	private void _BreakBallon()
	{
		TouchPhase touchPhase;
		Vector3 screenPoint;
		if (Input.touchCount > 0)
		{
			touchPhase = Input.GetTouch(0).phase;
			screenPoint = Input.GetTouch(0).position;
		}
		else
		{
			if (!Input.GetMouseButtonDown(0))
			{
				return;
			}
			touchPhase = TouchPhase.Began;
			screenPoint = Input.mousePosition;
		}
		if (touchPhase != TouchPhase.Began)
		{
			return;
		}
		RaycastHit[] array = Physics.RaycastAll(GameCamera.GetRay(screenPoint));
		foreach (RaycastHit raycastHit in array)
		{
			BalloonAnimationManager component = raycastHit.transform.gameObject.GetComponent<BalloonAnimationManager>();
			if (!(component == null))
			{
				component.TouchBalloon(true);
				break;
			}
		}
	}

	public void MSG2()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.CAT, 9);
	}

	public void DELAY()
	{
		SaveProgress();
		NextTutorial(1f);
	}

	public override bool IsAbort()
	{
		return (base.Progress <= 2 && PlayerController.GetAllCatCount() >= 4) || (4 <= base.Progress && cat == null);
	}

	public static void DebugSkip()
	{
		PlayerController.AddAllCatCount(1);
	}
}
