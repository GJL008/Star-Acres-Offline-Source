using UnityEngine;

public class Tutorial_FishingRepairRod : TutorialBase2<Tutorial_FishingRepairRod>
{
	public enum StateList
	{
		WAIT_TUTORIAL_OF_LETS_FISHING = 0,
		WAIT_BROKEN_DIALOG = 1,
		SPEECH20 = 2,
		WAIT_TAP_ROD_REPAIR_POINT = 3,
		WAIT_TAP_ROD = 4,
		WAIT_TAP_REPAIR_BUTTON = 5
	}

	private static bool HasClosedBrokenDialog;

	private static bool HasTappedRodRepairPoint;

	private static bool HasTappedCurrentRod;

	private static bool HasTappedRepairButton;

	public void WAIT_TUTORIAL_OF_LETS_FISHING()
	{
	}

	public void WAIT_BROKEN_DIALOG()
	{
	}

	public void SPEECH20()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 20, 0f, false);
		HasTappedRodRepairPoint = false;
	}

	public void WAIT_TAP_ROD_REPAIR_POINT()
	{
		SaveProgress();
		Transform parent = GameObject.Find("Game").transform.Find("FishingPointLocater/FishingPoint/RodBox");
		Vector3 pos = new Vector3(0f, 3f, -1f);
		line.ActiveGameArrow(pos, parent);
		HasTappedCurrentRod = false;
	}

	public void WAIT_TAP_ROD()
	{
		SaveProgress();
		int usingRodIndex = FishingController.GetUsingRodIndex();
		Transform parent = GameObject.Find("UI").transform.Find("FishingRodPopUp/Menu/FrontPage/Button_" + usingRodIndex);
		Vector3 pos = new Vector3(0f, -100f, -1f);
		line.ActiveUIArrow(pos, Quaternion.Euler(new Vector3(0f, 0f, 180f)), parent);
		HasTappedRepairButton = false;
	}

	public void WAIT_TAP_REPAIR_BUTTON()
	{
		Transform parent = GameObject.Find("UI").transform.Find("FishingRodPopUp/Info/RepairButton");
		Vector3 pos = new Vector3(0f, 160f, -1f);
		line.ActiveUIArrow(pos, parent);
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
			if (HasClosedBrokenDialog)
			{
				FishingPoint.Quit();
				NextTutorial(1f);
			}
			break;
		case 3:
			if (HasTappedRodRepairPoint)
			{
				NextTutorial();
			}
			break;
		case 4:
			if (HasTappedCurrentRod)
			{
				NextTutorial();
			}
			break;
		case 5:
			if (HasTappedRepairButton)
			{
				NextTutorial();
			}
			break;
		case 2:
			break;
		}
	}

	public static void OnCloseCaution()
	{
		HasClosedBrokenDialog = true;
	}

	public static void OnTapRodRepairPoint()
	{
		HasTappedRodRepairPoint = true;
	}

	public static void OnTapRod(ItemList itemList)
	{
		if (itemList == FishingController.sInstance.m_UsingRod)
		{
			HasTappedCurrentRod = true;
		}
	}

	public static void OnTapRepairButton()
	{
		HasTappedRepairButton = true;
	}
}
