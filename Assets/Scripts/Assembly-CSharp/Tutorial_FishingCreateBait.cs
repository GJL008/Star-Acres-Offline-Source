using UnityEngine;

public class Tutorial_FishingCreateBait : TutorialBase2<Tutorial_FishingCreateBait>
{
	public enum StateList
	{
		WAIT_TUTORIAL_OF_LETS_FISHING = 0,
		WAIT_FISHING_LEVEL = 1,
		SPEECH21 = 2,
		MOVE_CAMERA = 3,
		WAIT_TAP_BAIT_FACTORY = 4,
		WAIT_TAP_BUTTON_0 = 5,
		WAIT_TAP_CREATE_BUTTON = 6
	}

	private static bool HasTappedBaitFactory;

	private static bool HasOverLevel;

	private static bool HasUsedBaitFactory;

	public void WAIT_TUTORIAL_OF_LETS_FISHING()
	{
	}

	public void WAIT_FISHING_LEVEL()
	{
	}

	public void SPEECH21()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 21, 0f, false);
		HasTappedBaitFactory = false;
	}

	public void MOVE_CAMERA()
	{
		Transform baitFactory = FishingController.GetBaitFactory();
		Vector3 vector = baitFactory.position + new Vector3(0f, 2f, 0f);
		GameCamera.Move(vector);
		NextTutorial();
	}

	public void WAIT_TAP_BAIT_FACTORY()
	{
		SaveProgress();
		Transform baitFactory = FishingController.GetBaitFactory();
		Vector3 pos = new Vector3(0.5f, 6f, -1f);
		line.ActiveGameArrow(pos, baitFactory);
	}

	public void WAIT_TAP_BUTTON_0()
	{
		ActiveArrowOnPopupItemAndWait(Tutorial.PopupType.FACILITY, "Button_0");
	}

	public void WAIT_TAP_CREATE_BUTTON()
	{
		SaveProgress();
		ActiveArrowAndWaitTapButton(Tutorial.ButtonType.FACILITY_COOK);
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
			if (HasUsedBaitFactory)
			{
				QuitTutorial();
			}
			if (HasOverLevel)
			{
				FishingPoint.Quit();
				NextTutorial(1f);
			}
			break;
		case 4:
			if (HasTappedBaitFactory)
			{
				HasTappedBaitFactory = false;
				NextTutorial();
			}
			break;
		case 2:
		case 3:
			break;
		}
	}

	public static void OnTapBaitFactory()
	{
		HasTappedBaitFactory = true;
	}

	public static void CheckFishingLevel()
	{
		if (FishingController.sInstance.m_TutorialParam.CreateBaitLevel <= FishingController.GetLevel())
		{
			HasOverLevel = true;
		}
		ProcessingFacilityManager component = FishingController.GetBaitFactory().GetComponent<ProcessingFacilityManager>();
		if (component != null && component.IsBaking)
		{
			HasUsedBaitFactory = true;
		}
	}

	public override void OnPopUpClose(Tutorial.PopupType type)
	{
		base.OnPopUpClose(type);
	}
}
