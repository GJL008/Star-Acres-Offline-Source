using UnityEngine;

public class Tutorial_SettingMoveObject : TutorialBase2<Tutorial_SettingMoveObject>
{
	private enum StateList
	{
		WAIT = 0,
		MSG1 = 1,
		DIALOG = 2
	}

	public void WAIT()
	{
	}

	public override void OnOpenObjectMoveAssist(GameObject obj)
	{
		if (base.Progress == 0)
		{
			MoveTutorial(1);
		}
	}

	public void MSG1()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 10);
	}

	public void DIALOG()
	{
		OpenDialog("MOVETUTORIALTITLE1", "MOVETUTORIALCOMMENT1", line.Controller.m_animeAddDecoPartsPrefab, "Tutorial_AddDecoParts");
	}
}
