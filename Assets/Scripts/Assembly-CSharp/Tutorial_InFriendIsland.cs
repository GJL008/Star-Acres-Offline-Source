using UnityEngine;

public class Tutorial_InFriendIsland : TutorialBase2<Tutorial_InFriendIsland>
{
	public enum StateList
	{
		WAIT_VISIT_ISLAND = 0,
		SPEECH4 = 1,
		SPEECH9 = 2,
		SPEECH10 = 3,
		WAIT_TAP_SHIP = 4
	}

	private static bool HasTappedShip;

	public void WAIT_VISIT_ISLAND()
	{
		SaveProgress();
	}

	public void SPEECH4()
	{
		Speech(Tutorial.SpeechCatType.SAILOR_CAT, 4, 0f, false);
	}

	public void SPEECH9()
	{
		Speech(Tutorial.SpeechCatType.SAILOR_CAT, 9, 0f, false);
	}

	public void SPEECH10()
	{
		Speech(Tutorial.SpeechCatType.SAILOR_CAT, 10, 0f, false);
	}

	public void WAIT_TAP_SHIP()
	{
		line.ActiveGameArrow(new Vector3(5f, 0f, -2f), Quaternion.Euler(0f, 0f, 270f), Singleton<ShipController>.I.transform);
	}

	protected override void Update()
	{
		base.Update();
		if (HasTappedShip && CurrentState == State.RUNNING)
		{
			QuitTutorial();
			return;
		}
		switch (base.Progress)
		{
		case 0:
			if (FriendIslandController.In())
			{
				NextTutorial();
			}
			break;
		case 4:
			if (HasTappedShip)
			{
				QuitTutorial();
			}
			break;
		}
	}

	public static void OnTapShip()
	{
		HasTappedShip = true;
	}
}
