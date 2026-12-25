using UnityEngine;

public class Tutorial_CreateBread : TutorialBase2<Tutorial_CreateBread>
{
	public enum StateList
	{
		SKIP0 = 0,
		WAIT_BUILD = 1,
		MSG1 = 2,
		WAIT_OPEN_POPUP = 3,
		MSG2 = 4,
		FACILITY0 = 5,
		FACILITY1 = 6,
		WAIT2 = 7,
		MSG3 = 8
	}

	private Transform bakeryTransform;

	private ProcessingFacilityManager manager;

	public override void OnTutorialStart()
	{
		_Initialize();
	}

	public override void OnTutorialResume(int progress)
	{
		_Initialize();
	}

	private void _Initialize()
	{
		bakeryTransform = TutorialUtility.GetBakery();
	}

	public void SKIP0()
	{
		if (bakeryTransform == null)
		{
			QuitTutorial();
			return;
		}
		manager = bakeryTransform.GetComponent<ProcessingFacilityManager>();
		if (manager.IsBuilding)
		{
			MoveTutorial(1);
		}
		else if (manager.IsBaking || manager.HasCompletedItem || PlayerController.GetItemCount(ItemList.BREAD) > 0 || PlayerController.GetItemCount(ItemList.HONEYTOAST) > 0)
		{
			QuitTutorial();
		}
		else
		{
			MoveTutorial(2);
		}
	}

	public void WAIT_BUILD()
	{
		WaitBuildCompletion(Tutorial.BuildingType.FACILITY);
	}

	public void MSG1()
	{
		Speech(Tutorial.SpeechCatType.CAT, 12);
	}

	public void WAIT_OPEN_POPUP()
	{
		_MoveCamera();
		ActiveArrowAndWaitPopupOpen(Tutorial.PopupType.FACILITY, bakeryTransform.transform, new Vector3(0f, 3.5f, 4f), "BAKERY");
	}

	public void MSG2()
	{
		OpenDialog("PROCESSTUTORIALTITLE1", "PROCESSTUTORIALCOMMENT1", line.Controller.m_bakeryPrefab, string.Empty, false);
	}

	public void FACILITY0()
	{
		PrevTutorialOffset = 2;
		ActiveArrowOnPopupItemAndWait(Tutorial.PopupType.FACILITY, "Button_0");
	}

	public void FACILITY1()
	{
		ActiveArrowAndWaitTapButton(Tutorial.ButtonType.FACILITY_COOK);
	}

	public void WAIT2()
	{
		NextTutorial(2f);
	}

	public void MSG3()
	{
		Speech(Tutorial.SpeechCatType.CAT, 11);
	}

	private void _MoveCamera()
	{
		MoveCamera(bakeryTransform.transform.localPosition + new Vector3(0f, 4f, 0f), TutorialBase.NEAR_CAMERA_SIZE);
	}
}
