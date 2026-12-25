using UnityEngine;

public class Tutorial_RepairFishery : TutorialBase2<Tutorial_RepairFishery>
{
	public enum StateList
	{
		WAIT_BROKEN_BOAT = 0,
		WAIT_CLOSE_DIALOG = 1,
		AKINDOSPEECH40 = 2,
		AKINDOSPEECH41 = 3,
		ADD_ITEM_MATERIAL = 4,
		WAIT_TAP_BROKEN_BOAT = 5,
		WAIT_TAP_REPAIR_BUTTON = 6
	}

	private static bool HasBrokenBoat;

	private static bool HasCloseDialog;

	private static bool HasTalkAkindo;

	private static bool HasTappedBrokenBoat;

	private static bool HasTappedRepairButton;

	private static bool IsTutorialSkip;

	public void WAIT_BROKEN_BOAT()
	{
		Debug.Log("@@ WAIT BROKEN BOAT");
	}

	public void AKINDOSPEECH40()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 40);
	}

	public void AKINDOSPEECH41()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		HasTalkAkindo = true;
		Speech(Tutorial.SpeechCatType.AKINDO, 41);
	}

	public void WAIT_CLOSE_DIALOG()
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

	public void ADD_ITEM_MATERIAL()
	{
		PlayerController.AddItemCount(ItemList.EXPLORERTIMBER, 2);
		NextTutorial();
	}

	public void WAIT_TAP_BROKEN_BOAT()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		Transform parent = FisheryController.sInstance.GetUsingBoatObject().transform;
		Vector3 pos = new Vector3(0f, 3f, -2f);
		line.ActiveGameArrow(pos, parent);
	}

	public void WAIT_TAP_REPAIR_BUTTON()
	{
		if (IsTutorialSkip)
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		if (GameObject.Find("UI").transform.Find("FisheryPopup/Info/RepairButton").gameObject.activeSelf)
		{
			Vector3 pos = new Vector3(0f, 150f, -5f);
			line.ActiveUIArrow(pos, GameObject.Find("UI").transform.Find("FisheryPopup/Info/RepairButton"));
		}
	}

	protected override void Update()
	{
		base.Update();
		switch (base.Progress)
		{
		case 0:
			if (FisheryController.sInstance.m_HasExtended && FisheryManager.IsBrokenUsingBoat() && FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.NONE)
			{
				NextTutorial();
			}
			break;
		case 1:
			if (HasCloseDialog)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 5:
			if (HasTappedBrokenBoat)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 6:
			if (HasTappedRepairButton)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 2:
		case 3:
		case 4:
			break;
		}
	}

	public static void OnBrokenBoat()
	{
		HasBrokenBoat = true;
	}

	public static bool IsBrokenBoat()
	{
		return HasBrokenBoat;
	}

	public static void OnCloseDialog()
	{
		HasCloseDialog = true;
	}

	public static bool IsCloseDialog()
	{
		return HasCloseDialog;
	}

	public static void OnTapBrokenBoat()
	{
		HasTappedBrokenBoat = true;
	}

	public static void OnTapRepairButton()
	{
		HasTappedRepairButton = true;
	}

	public static void OnTutorialSkip()
	{
		IsTutorialSkip = true;
	}

	public override void OnTutorialSkipFromServer()
	{
		base.OnTutorialSkipFromServer();
		PlayerController.AddItemCount(ItemList.EXPLORERTIMBER, 2);
	}
}
