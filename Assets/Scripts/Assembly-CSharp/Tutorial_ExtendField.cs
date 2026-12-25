using UnityEngine;

public class Tutorial_ExtendField : TutorialBase2<Tutorial_ExtendField>
{
	private enum StateList
	{
		DELAY = 0,
		MSG1 = 1,
		MOVECAMERA = 2,
		ARROW = 3
	}

	private const int MAPID = 189;

	public void DELAY()
	{
		NextTutorial();
	}

	public void MSG1()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 11);
	}

	public void MOVECAMERA()
	{
		MoveCameraOnField(189, TutorialBase.NEAR_CAMERA_SIZE);
		NextTutorial();
	}

	public void ARROW()
	{
		SaveProgress();
		ActiveGameArrow(TutorialUtility.GetPositionByMapID(189) + new Vector3(-1.75f, 4f, -6f));
		WaitTapExtend(0);
	}

	public void MSG2()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 15);
	}

	public override bool IsAbort()
	{
		return ExtendFieldManager.IsExtendNum(0);
	}
}
