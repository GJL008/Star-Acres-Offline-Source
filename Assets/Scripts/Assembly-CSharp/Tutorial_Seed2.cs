public class Tutorial_Seed2 : TutorialBase2<Tutorial_Seed2>
{
	private enum StateList
	{
		ANIME0 = 0,
		MOVE = 1,
		POPUP0 = 2,
		POPUP1 = 3,
		FIELD = 4,
		GOTO_FIELD = 5,
		WAIT_AND_QUIT = 6
	}

	private const int FEEDS = 4;

	private FieldManager[] fields;

	public void ANIME0()
	{
		OpenDialog("ASTRAGALUSSEEDTUTORIALTITLE1", "ASTRAGALUSSEEDTUTORIALCOMMENT1", line.Controller.m_animeSeed2Prefab, "Tutorial_Seed2");
	}

	public void MOVE()
	{
		MoveCamera(fields[0].transform.position);
		NextTutorial();
	}

	public void POPUP0()
	{
		SaveProgress();
		if (_GetAstragalusOnField() >= 4)
		{
			_Quit();
			return;
		}
		for (int i = 0; i < fields.Length; i++)
		{
			FieldManager fieldManager = fields[i];
			if (fieldManager.m_State == FieldManager.FieldState.NONE)
			{
				ActiveArrowAndWaitPopupOpen(Tutorial.PopupType.HARVEST, fieldManager.transform);
				return;
			}
		}
		_Quit();
	}

	public void POPUP1()
	{
		ActiveArrowOnPopupItemAndWait(Tutorial.PopupType.HARVEST, "ASTRAGALUS");
	}

	public void FIELD()
	{
		_ShowArrowOnField();
	}

	public void GOTO_FIELD()
	{
		MoveTutorial(4);
	}

	public void WAIT_AND_QUIT()
	{
		SaveProgress();
		NextTutorial(2f);
	}

	private void _Quit()
	{
		MoveTutorial(6);
	}

	private void _ShowArrowOnField()
	{
		if (_GetAstragalusOnField() >= 4)
		{
			_Quit();
			return;
		}
		for (int i = 0; i < fields.Length; i++)
		{
			FieldManager fieldManager = fields[i];
			if (fieldManager.m_State == FieldManager.FieldState.NONE)
			{
				ActiveArrowOnField(fieldManager.transform);
				return;
			}
		}
		_Quit();
	}

	public override void OnPopUpOpen(Tutorial.PopupType type, string name)
	{
		base.OnPopUpOpen(type, name);
		if (type == Tutorial.PopupType.HARVEST && base.Progress == 4)
		{
			MoveTutorial(3);
		}
	}

	public override void OnSeed(FieldManager field, ItemList item)
	{
		if (2 <= base.Progress && base.Progress < 6)
		{
			NextTutorial();
		}
	}

	private int _GetAstragalusOnField()
	{
		int num = 0;
		FieldManager[] array = fields;
		foreach (FieldManager fieldManager in array)
		{
			if (fieldManager.m_GrowItem == ItemList.ASTRAGALUS && (fieldManager.m_State == FieldManager.FieldState.GROWING || fieldManager.m_State == FieldManager.FieldState.FINISH))
			{
				num++;
			}
		}
		return num;
	}

	public static void DebugSkip()
	{
		PlayerController.AddItemCount(ItemList.ASTRAGALUS, 4);
	}

	private void _Initialized()
	{
		fields = TutorialUtility.GetFieldsByID(new int[8] { 6, 7, 5, 4, 2, 3, 1, 0 });
	}

	public override void OnTutorialStart()
	{
		_Initialized();
	}

	public override void OnTutorialResume(int progress)
	{
		_Initialized();
	}

	public override bool IsAbort()
	{
		return PlayerController.IsMoveModeActived();
	}
}
