using UnityEngine;

public class Tutorial_Feedstuff : TutorialBase2<Tutorial_Feedstuff>
{
	private enum StateList
	{
		START = 0,
		MSG0 = 1,
		MSG1 = 2,
		COOP = 3,
		WHEAT_POPUP = 4,
		FEED = 5,
		FEED_END = 6,
		WAIT0 = 7,
		MSG2 = 8,
		WAIT1 = 9,
		MSG3 = 10
	}

	private Transform coop;

	private Transform[] chickens;

	private AnimalManager[] managers;

	public void START()
	{
		int num = _GetFeedCount();
		if (num == chickens.Length)
		{
			MoveTutorial(8);
		}
		else
		{
			NextTutorial();
		}
	}

	public void MSG0()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.CAT, 3);
	}

	public void MSG1()
	{
		OpenDialog("FEEDTUTORIALTITLE1", "FEEDTUTORIALCOMMENT1", line.Controller.m_animeFeedstuffPrefab, "Tutorial_Feedstuff");
	}

	public void COOP()
	{
		if (_GetFeedCount() == chickens.Length)
		{
			MoveTutorial(8);
			return;
		}
		MoveCamera(coop.position + Vector3.up * 3f, 6f);
		ActiveArrowAndWaitPopupOpen(Tutorial.PopupType.ANIMAL, coop.transform, new Vector3(0f, 3f, -5f));
		ActiveGhostHand(coop.position + Vector3.up * 3f, "GhostTap");
	}

	public void WHEAT_POPUP()
	{
		ActiveArrowOnPopupItemAndWait(Tutorial.PopupType.ANIMAL, "Dialog");
		ActiveGhostHand(coop.position + Vector3.up * 3f, "GhostHandSeedAnimal");
	}

	public void FEED()
	{
		for (int i = 0; i < chickens.Length; i++)
		{
			if (managers[i].m_State == AnimalManager.AnimalState.NONE)
			{
				ActiveGameArrow(chickens[i].transform, Vector3.up * 3f);
				return;
			}
		}
		DeactiveGhostHand();
		NextTutorial();
	}

	public void FEED_END()
	{
		SaveProgress();
		if (_GetFeedCount() == chickens.Length)
		{
			NextTutorial();
			DeactiveGhostHand();
		}
		else
		{
			MoveTutorial(5);
		}
	}

	public void WAIT0()
	{
		SaveProgress();
		NextTutorial(1f);
	}

	public void MSG2()
	{
		OpenDialog("EGGTUTORIALTITLE1", "EGGTUTORIALCOMMENT1", line.Controller.m_feedstuff2Prefab, string.Empty);
	}

	public void WAIT1()
	{
		SaveProgress();
		NextTutorial(2f);
	}

	public void MSG3()
	{
		Speech(Tutorial.SpeechCatType.CAT, 4);
	}

	public override void OnFeed(AnimalManager animal)
	{
		base.OnFeed(animal);
		if (animal.m_AnimalType == AnimalManager.AnimalType.CHICKEN && 3 <= base.Progress && base.Progress <= 5)
		{
			MoveTutorial(6);
		}
	}

	private int _GetFeedCount()
	{
		int num = 0;
		AnimalManager[] array = managers;
		foreach (AnimalManager animalManager in array)
		{
			if (animalManager.m_State == AnimalManager.AnimalState.GROWING || animalManager.m_State == AnimalManager.AnimalState.FINISH)
			{
				num++;
			}
		}
		return num;
	}

	public override bool IsAbort()
	{
		return PlayerController.GetItemCount(ItemList.EGG) >= 2;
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
		coop = TutorialUtility.GetChickenCoop();
		chickens = TutorialUtility.GetChickensInCoop();
		managers = new AnimalManager[chickens.Length];
		if (chickens.Length >= 2)
		{
			Transform first = chickens[0];
			chickens[0] = chickens[1];
			chickens[1] = first;
		}
		for (int i = 0; i < chickens.Length; i++)
		{
			managers[i] = chickens[i].gameObject.GetComponent<AnimalManager>();
		}
	}

	public override void OnTutorialQuit()
	{
		base.OnTutorialQuit();
		DeactiveGhostHand();
	}

	public static void DebugSkip()
	{
		PlayerController.AddItemCount(ItemList.EGG, 3);
	}
}
