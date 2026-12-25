using System;

public class Tutorial_Seed : TutorialBase2<Tutorial_Seed>
{
	private enum StateList
	{
		MSG0 = 0,
		ANIME0 = 1,
		MOVE = 2,
		POPUP0 = 3,
		POPUP1 = 4,
		FIELD = 5,
		GOTO_FIELD = 6,
		WAIT_AND_QUIT = 7,
		MSG_TWICE_CROP = 8
	}

	private FieldManager[] fields;

	private void _Initialize()
	{
		fields = TutorialUtility.GetFieldsByID(TutorialBase.INIT_FIELD_ID);
	}

	public override void OnTutorialStart()
	{
		_Initialize();
	}

	public override void OnTutorialResume(int progress)
	{
		_Initialize();
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.CAT, 2);
	}

	public void ANIME0()
	{
		OpenDialog("SEEDTUTORIALTITLE1", "SEEDTUTORIALCOMMENT1", line.Controller.m_animeSeedPrefab, "Tutorial_Seed");
	}

	public void MOVE()
	{
		if (fields[0] == null)
		{
			_Quit();
			return;
		}
		MoveCamera(fields[0].transform.position);
		NextTutorial();
	}

	public void POPUP0()
	{
		for (int i = 0; i < TutorialBase.INIT_FIELD_ID.Length; i++)
		{
			if (fields[i].m_State == FieldManager.FieldState.NONE)
			{
				ActiveArrowAndWaitPopupOpen(Tutorial.PopupType.HARVEST, fields[i].transform);
				ActiveGhostHand(fields[i].transform.position, "GhostTap");
				return;
			}
		}
		_Quit();
		DeactiveGhostHand();
	}

	public void POPUP1()
	{
		ActiveArrowOnPopupItemAndWait(Tutorial.PopupType.HARVEST, "WHEAT");
		if (fields[0].m_State != FieldManager.FieldState.NONE)
		{
			DeactiveGhostHand();
		}
		else
		{
			ActiveGhostHand(fields[0].transform.position, "GhostHandSeed");
		}
	}

	public void FIELD()
	{
		_ShowArrowOnField();
	}

	public void GOTO_FIELD()
	{
		MoveTutorial(5);
	}

	public void WAIT_AND_QUIT()
	{
		SaveProgress();
		NextTutorial(2f);
	}

	public void MSG_TWICE_CROP()
	{
		OpenDialog("TWICECROPTUTORIALTITLE1", "TWICECROPTUTORIALCOMMENT1", line.Controller.m_twiceCropPrefab, string.Empty);
	}

	private void _Quit()
	{
		MoveTutorial(7);
	}

	private void _ShowArrowOnField()
	{
		for (int i = 0; i < fields.Length; i++)
		{
			FieldManager fieldManager = fields[i];
			if (fieldManager.m_State == FieldManager.FieldState.NONE)
			{
				ActiveArrowOnField(fieldManager.transform);
				DeactiveGhostHand();
				return;
			}
		}
		MoveTutorial(7);
	}

	public override void OnPopUpOpen(Tutorial.PopupType type, string name)
	{
		base.OnPopUpOpen(type, name);
		if (type == Tutorial.PopupType.HARVEST && base.Progress == 5)
		{
			MoveTutorial(4);
		}
	}

	public override void OnSeed(FieldManager field, ItemList item)
	{
		int fieldId = field.m_FieldId;
		if (item == ItemList.WHEAT && Array.IndexOf(TutorialBase.INIT_FIELD_ID, fieldId) != -1 && base.Progress == 5)
		{
			NextTutorial();
		}
	}

	public static void DebugSkip()
	{
		PlayerController.AddItemCount(ItemList.WHEAT, -4);
	}

	public override bool IsAbort()
	{
		return PlayerController.GetItemCount(ItemList.EGG) >= 3;
	}
}
