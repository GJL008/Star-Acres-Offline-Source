using UnityEngine;

public class Tutorial_EggComplete : TutorialBase2<Tutorial_EggComplete>
{
	private enum StateList
	{
		SKIP = 0,
		WAIT = 1,
		SHOW_ARROW = 2
	}

	public void SKIP()
	{
		if (PlayerController.GetItemCount(ItemList.EGG) > 0)
		{
			QuitTutorial();
			return;
		}
		Transform chickenCoop = TutorialUtility.GetChickenCoop();
		DomesticAnimalManager component = chickenCoop.GetComponent<DomesticAnimalManager>();
		if (component.HasCompletionItem)
		{
			MoveTutorial(2);
		}
		else
		{
			NextTutorial();
		}
	}

	public void WAIT()
	{
	}

	public void SHOW_ARROW()
	{
		SaveProgress();
		Transform chickenCoop = TutorialUtility.GetChickenCoop();
		MoveCamera(chickenCoop.position + Vector3.up * 3f, 6f);
		ActiveGameArrow(chickenCoop.transform.position + Vector3.up * 3f);
	}

	public override void OnGrowth(AnimalManager animal)
	{
		if (animal.m_AnimalType == AnimalManager.AnimalType.CHICKEN && base.Progress == 1)
		{
			NextTutorial();
		}
	}

	public override bool IsAbort()
	{
		return PlayerController.GetItemCount(ItemList.EGG) > 0;
	}
}
