using System;
using UnityEngine;

public class Tutorial_Bee : TutorialBase2<Tutorial_Bee>
{
	public enum StateList
	{
		SKIP0 = 0,
		MSG0 = 1,
		BEE0 = 2,
		BEE1 = 3,
		BEE2 = 4,
		BEE3 = 5,
		WAIT0 = 6,
		MSG1 = 7,
		WAIT1 = 8,
		MSG2 = 9
	}

	private Transform apiary;

	private AnimalManager[] bees;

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
		Transform[] bee = TutorialUtility.GetBee();
		bees = Array.ConvertAll(bee, (Transform trans) => trans.GetComponent<AnimalManager>());
		apiary = TutorialUtility.GetApiary();
	}

	public void SKIP0()
	{
		if (bees.Length == 0)
		{
			QuitTutorial();
		}
		else if (_GetFeedCount() == bees.Length)
		{
			QuitTutorial();
		}
		else
		{
			NextTutorial(2f);
		}
	}

	public void MSG0()
	{
		OpenDialog("BEEFEEDTUTORIALTITLE1", "BEEFEEDTUTORIALCOMMENT1", line.Controller.m_animeBeekeepingPrefab, "Tutorial_Beekeeping");
	}

	public void BEE0()
	{
		SaveProgress();
		if (_GetFeedCount() == bees.Length)
		{
			QuitTutorial();
			return;
		}
		MoveCamera(apiary.position + Vector3.up * 3f, 6f);
		ActiveArrowAndWaitPopupOpen(Tutorial.PopupType.ANIMAL, apiary.transform, Vector3.up * 3f);
	}

	public void BEE1()
	{
		if (_GetFeedCount() == bees.Length)
		{
			QuitTutorial();
		}
		else
		{
			ActiveArrowOnPopupItemAndWait(Tutorial.PopupType.ANIMAL, "Dialog");
		}
	}

	public void BEE2()
	{
		for (int i = 0; i < bees.Length; i++)
		{
			if (bees[i].m_State == AnimalManager.AnimalState.NONE)
			{
				ActiveGameArrow(bees[i].transform.position + Vector3.up * 3f);
				break;
			}
		}
	}

	public void BEE3()
	{
		if (_GetFeedCount() == bees.Length)
		{
			NextTutorial();
		}
		else
		{
			PrevTutorial();
		}
	}

	public void WAIT0()
	{
		NextTutorial(3f);
		SaveProgress();
	}

	public void MSG1()
	{
		OpenDialog("BEETUTORIALTITLE1", "BEETUTORIALCOMMENT1", line.Controller.m_bee2Prefab, string.Empty);
	}

	public void WAIT1()
	{
		NextTutorial(3f);
		SaveProgress();
	}

	public void MSG2()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 7);
	}

	public override void OnFeed(AnimalManager animal)
	{
		base.OnFeed(animal);
		if (bees != null && base.Progress == 4)
		{
			NextTutorial();
		}
	}

	public override void OnPopUpOpen(Tutorial.PopupType type, string name)
	{
		base.OnPopUpOpen(type, name);
		if (type == Tutorial.PopupType.ANIMAL && (name == "BEE" || name == "APIARY") && base.Progress == 4)
		{
			MoveTutorial(3);
		}
	}

	public override bool IsAbort()
	{
		return PlayerController.GetItemCount(ItemList.HONEY) > 0;
	}

	private int _GetFeedCount()
	{
		int num = 0;
		AnimalManager[] array = bees;
		foreach (AnimalManager animalManager in array)
		{
			if (animalManager.m_State != AnimalManager.AnimalState.NONE)
			{
				num++;
			}
		}
		return num;
	}
}
