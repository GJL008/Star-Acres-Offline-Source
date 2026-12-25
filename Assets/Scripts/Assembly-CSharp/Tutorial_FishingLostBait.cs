using System.Collections;
using UnityEngine;

public class Tutorial_FishingLostBait : TutorialBase2<Tutorial_FishingLostBait>
{
	public enum StateList
	{
		WAIT_TUTORIAL_OF_LETS_FISHING = 0,
		WAIT_CLOSE_CAUTION = 1,
		SPEECH19 = 2,
		MOVE_CAMERA = 3,
		WAIT_TAP_BAIT_FACTORY = 4,
		WAIT_TAP_BUTTON_0 = 5,
		WAIT_TAP_CREATE_BUTTON = 6
	}

	private static bool HasClosedCaution;

	private static bool HasTappedBaitFactory;

	public void WAIT_TUTORIAL_OF_LETS_FISHING()
	{
	}

	public void WAIT_CLOSE_CAUTION()
	{
	}

	public void SPEECH19()
	{
		SaveProgress();
		StartCoroutine(DelayStart(0.8f));
		FishingPoint.Quit();
		HasTappedBaitFactory = false;
	}

	private IEnumerator DelayStart(float Delay)
	{
		yield return new WaitForSeconds(Delay);
		Speech(Tutorial.SpeechCatType.AKINDO, 19, 0f, false);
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
			if (HasClosedCaution)
			{
				NextTutorial();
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

	public static void OnCloseCaution()
	{
		HasClosedCaution = true;
	}

	public override void OnPopUpClose(Tutorial.PopupType type)
	{
		base.OnPopUpClose(type);
	}
}
