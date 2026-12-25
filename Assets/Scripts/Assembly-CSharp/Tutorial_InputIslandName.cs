using UnityEngine;

public class Tutorial_InputIslandName : TutorialBase2<Tutorial_InputIslandName>
{
	public enum StateList
	{
		ENTER_PORT = 0,
		EP_SPEECH22 = 1,
		SPEECH1 = 2,
		OPEN_DIALOG = 3,
		WAIT_OPEN_DIALOG = 4,
		WAIT_INPUT_NAME = 5,
		SPEECH2 = 6,
		SPEECH8 = 7,
		WAIT_PUSH_BUTTON = 8,
		UNREGIST_CALLBACK = 9
	}

	private static string TAG = "Tutorial_InputIslandName";

	public void ENTER_PORT()
	{
		Singleton<ShipController>.I.StartEnterPort(() =>
		{
			StopCameraTracking();
			TouchController.m_TouchableFlag = true;
			NextTutorial(1f);
		});
		TouchController.m_TouchableFlag = false;
		StartCameraTracking(Singleton<ShipController>.I.transform, new Vector2(0f, 0f), true);
	}

	public void EP_SPEECH22()
	{
		Speech(Tutorial.SpeechCatType.CAT, 22);
	}

	public void SPEECH1()
	{
		Speech(Tutorial.SpeechCatType.SAILOR_CAT, 1);
	}

	public void OPEN_DIALOG()
	{
		OpenDialogOfInputIslandName();
		NextTutorial();
	}

	public void WAIT_OPEN_DIALOG()
	{
		SaveProgress();
		Singleton<ShipController>.I.SetEnableShip(true);
	}

	public void WAIT_INPUT_NAME()
	{
	}

	protected override void Update()
	{
		base.Update();
		if (base.Progress == 4 && Singleton<DialogManager>.I.ForefrontPanel != null && Singleton<DialogManager>.I.ForefrontPanel.name == "DialogIslandName")
		{
			MoveTutorial(5, 0.1f);
		}
		if (base.Progress == 9)
		{
			NextTutorial();
		}
	}

	public void OnCloseDialog()
	{
		if (base.Progress == 5)
		{
			MoveTutorial(4, 0.1f);
		}
	}

	public void OnUpdateIslandName(string name)
	{
		if (base.Progress == 5)
		{
			FriendIslandController.HasRegisterFinished = true;
			MoveTutorial(6);
		}
	}

	public void OpenDialogOfInputIslandName()
	{
		UpdateIslandNameDialog.AddCallback("Tutorial_InputIslandName", OnCloseDialog, OnUpdateIslandName);
		UpdateIslandNameDialog.SetUp(true);
		UIController.OpenDialog("DialogIslandName");
	}

	public void ResumeInputIslandName()
	{
		OpenDialogOfInputIslandName();
	}

	public void SPEECH2()
	{
		SaveProgress();
		AutoSave.SaveWhenNextFrame();
		Singleton<ShipController>.I.SetEnableShip(true);
		Speech(Tutorial.SpeechCatType.SAILOR_CAT, 2);
	}

	public void SPEECH8()
	{
		Speech(Tutorial.SpeechCatType.SAILOR_CAT, 8);
	}

	public void WAIT_PUSH_BUTTON()
	{
		SaveProgress();
		Singleton<ShipController>.I.SetEnableShip(true);
		ShipController.RegisterOnPushShip(TAG, OnPushShipCallback);
		line.ActiveGameArrow(new Vector3(5f, 0f, -2f), Quaternion.Euler(0f, 0f, 270f), Singleton<ShipController>.I.transform);
	}

	public void OnPushShipCallback()
	{
		if (base.Progress == 8)
		{
			NextTutorial();
		}
	}

	public void UNREGIST_CALLBACK()
	{
		ShipController.UnregisterOnPushShip(TAG);
	}
}
