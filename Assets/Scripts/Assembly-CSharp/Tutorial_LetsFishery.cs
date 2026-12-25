using UnityEngine;

public class Tutorial_LetsFishery : TutorialBase2<Tutorial_LetsFishery>
{
	public enum StateList
	{
		WAIT_UNLOCK_FISHERY = 0,
		AKINDOSPEECH37 = 1,
		WAIT_TAP_BROKEN_FISHERY_HARBOR = 2,
		WAIT_REPAIR_BROKEN_FISHERY_HARBOR = 3,
		AKINDOSPEECH38 = 4,
		WAIT_TAP_FISHERY_BOAT = 5,
		WAIT_TAP_SELECT_ROUTE = 6,
		WAIT_TAP_START_FISHERY = 7,
		FINISH_FISHERY = 8,
		WAIT_TAP_RESULT = 9,
		WAIT_CLOSE_RESULT = 10,
		AKINDOSPEECH39 = 11
	}

	private static bool HasTappedBrokenFisheryHarbor;

	private static bool HasTappedFisheryBoat;

	private static bool HasTappedFisheryRoute;

	private static bool HasTappedStartFishery;

	private static bool HasFinishedFishing;

	private static bool HasTappedSandbag;

	private static bool HasCloseResult;

	private static bool IsTutorialSkip;

	public void WAIT_UNLOCK_FISHERY()
	{
	}

	public void AKINDOSPEECH37()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 37);
	}

	public void WAIT_TAP_BROKEN_FISHERY_HARBOR()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		Transform transform = GameObject.Find("Game").transform.Find("FisheryPointLocater/BrokenFisheryHarbor/Harbor");
		GameCamera.Move(transform.position);
		Vector3 pos = new Vector3(-0.3f, 4f, -1f);
		line.ActiveGameArrow(pos, transform);
	}

	public void WAIT_REPAIR_BROKEN_FISHERY_HARBOR()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
		}
		else
		{
			SaveProgress();
		}
	}

	public void AKINDOSPEECH38()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 38);
	}

	public void WAIT_TAP_FISHERY_BOAT()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		Transform transform = GameObject.Find("Game").transform.Find("FisheryPointLocater/FisheryHarbor/FisheryBoat");
		GameCamera.Move(transform.position);
		Vector3 pos = new Vector3(-1f, 3.4f, -1f);
		line.ActiveGameArrow(pos, transform);
	}

	public void WAIT_TAP_SELECT_ROUTE()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		OnTapFisheryBoat();
		SaveProgress();
		Vector3 pos = new Vector3(0f, 150f, -5f);
		line.ActiveUIArrow(pos, GameObject.Find("UI").transform.Find("FisheryPopup/Menu/FrontPage/Button_0"));
	}

	public void WAIT_TAP_START_FISHERY()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		OnTapFisheryBoat();
		OnTapFisheryRoute();
		SaveProgress();
		if (GameObject.Find("UI").transform.Find("FisheryPopup/Info/StartButton").gameObject.activeSelf)
		{
			Vector3 pos = new Vector3(0f, 150f, -5f);
			line.ActiveUIArrow(pos, GameObject.Find("UI").transform.Find("FisheryPopup/Info/StartButton"));
		}
	}

	public void FINISH_FISHERY()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
		}
		else
		{
			SaveProgress();
		}
	}

	public void WAIT_TAP_RESULT()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		OnFinishFishing();
		Transform transform = GameObject.Find("Game").transform.Find("FisheryPointLocater/FisheryHarbor/FisheryBoat");
		GameCamera.Move(transform.position);
		Vector3 pos = new Vector3(-1f, 4.2f, -1f);
		line.ActiveGameArrow(pos, transform);
	}

	public void WAIT_CLOSE_RESULT()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		OnTapSandbag();
		OnFinishFishing();
	}

	public void AKINDOSPEECH39()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		OnTapSandbag();
		OnFinishFishing();
		Speech(Tutorial.SpeechCatType.AKINDO, 39);
	}

	protected override void Update()
	{
		base.Update();
		switch (base.Progress)
		{
		case 0:
			if (FishingController.sInstance.GetBrokenInfo().hasExtended && FishingController.GetLevel() >= FisherySettings.FISHERY_UNLOCK_FISHING_LEVEL)
			{
				NextTutorial();
			}
			break;
		case 2:
			if (HasTappedBrokenFisheryHarbor || FisheryController.sInstance.m_HasExtended)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 3:
			if (FisheryController.sInstance.m_HasExtended)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 5:
			if (HasTappedFisheryBoat)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 6:
			if (HasTappedFisheryRoute)
			{
				NextTutorial();
			}
			break;
		case 7:
			if (HasTappedStartFishery)
			{
				NextTutorial();
			}
			break;
		case 8:
			if (HasFinishedFishing)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 9:
			if (HasTappedSandbag)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 10:
			if (HasCloseResult)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 1:
		case 4:
			break;
		}
	}

	public static void OnTapBrokenFisheryHarbor()
	{
		HasTappedBrokenFisheryHarbor = true;
	}

	public static void OnTapFisheryBoat()
	{
		HasTappedFisheryBoat = true;
	}

	public static void OnTapFisheryRoute()
	{
		HasTappedFisheryRoute = true;
	}

	public static void OnTapStartFishery()
	{
		HasTappedStartFishery = true;
	}

	public static void OnFinishFishing()
	{
		HasFinishedFishing = true;
	}

	public static void OnTapSandbag()
	{
		HasTappedSandbag = true;
	}

	public static void OnCloseResult()
	{
		HasCloseResult = true;
	}

	public static void OnTutorialSkip()
	{
		IsTutorialSkip = true;
	}

	public override void OnTutorialSkipFromServer()
	{
		base.OnTutorialSkipFromServer();
	}

	public static bool IsFinishFishing()
	{
		return HasFinishedFishing;
	}

	public static bool IsTapSandbag()
	{
		return HasTappedSandbag;
	}
}
