using System;

public class Tutorial_Cut : TutorialBase2<Tutorial_Cut>
{
	private enum StateList
	{
		MSG0 = 0,
		MOVE = 1,
		FIELD = 2,
		GOTO_FIELD = 3,
		WAIT_AND_QUIT = 4
	}

	private FieldManager[] fields;

	public void MSG0()
	{
		OpenDialog("CUTTUTORIALTITLE1", "CUTTUTORIALCOMMENT1", line.Controller.m_animeCutPrefab, "Tutorial_Cut");
	}

	public void MOVE()
	{
		MoveCamera(fields[0].transform.position);
		NextTutorial();
	}

	public void FIELD()
	{
		_ShowArrowOnField();
	}

	public void GOTO_FIELD()
	{
		MoveTutorial(2);
	}

	public void WAIT_AND_QUIT()
	{
		SaveProgress();
		NextTutorial(2f);
	}

	private void _ShowArrowOnField()
	{
		for (int i = 0; i < fields.Length; i++)
		{
			FieldManager fieldManager = fields[i];
			if (fieldManager.m_State == FieldManager.FieldState.FINISH)
			{
				ActiveArrowOnField(fieldManager.transform);
				ActiveGhostHand(fields[0].transform.position, "GhostHandCut");
				return;
			}
		}
		DeactiveGhostHand();
		MoveTutorial(4);
	}

	public override void OnHarvest(FieldManager field)
	{
		int fieldId = field.m_FieldId;
		if (Array.IndexOf(TutorialBase.INIT_FIELD_ID, fieldId) != -1 && base.Progress == 2)
		{
			NextTutorial();
		}
	}

	public static void DebugSkip()
	{
		PlayerController.AddItemCount(ItemList.WHEAT, 8);
	}

	public override bool IsAbort()
	{
		return PlayerController.GetItemCount(ItemList.EGG) >= 3;
	}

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
		fields = TutorialUtility.GetFieldsByID(TutorialBase.INIT_FIELD_ID);
	}
}
