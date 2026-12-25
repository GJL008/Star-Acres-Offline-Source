using UnityEngine;

public class Tutorial_RestoreSlope : TutorialBase2<Tutorial_RestoreSlope>
{
	private enum StateList
	{
		DELAY = 0,
		MSG1 = 1,
		MOVECAMERA = 2,
		ARROW = 3
	}

	private const int MAPID = 914;

	public void DELAY()
	{
		NextTutorial();
	}

	public void MSG1()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 26);
	}

	public void MOVECAMERA()
	{
		MoveCameraOnField(914, TutorialBase.NEAR_CAMERA_SIZE);
		NextTutorial();
	}

	public void ARROW()
	{
		SaveProgress();
		ActiveGameArrow(TutorialUtility.GetPositionByMapID(914) + new Vector3(0f, 3f, -5f));
		WaitTapExtend(4);
	}
}
