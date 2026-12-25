using UnityEngine;

public class Tutorial_BeeComplete2 : TutorialBase2<Tutorial_BeeComplete2>
{
	private enum StateList
	{
		WAIT_START = 0,
		START = 1,
		WAIT_GROW = 2,
		END = 3,
		WAIT_AND_QUIT = 4
	}

	private Transform apiary;

	public override void OnTutorialStart()
	{
		_SetApiary();
	}

	public override void OnTutorialResume(int progress)
	{
		_SetApiary();
	}

	private void _SetApiary()
	{
		apiary = TutorialUtility.GetApiary();
	}

	public void WAIT_START()
	{
	}

	protected override void Update()
	{
		if (base.Progress == 0 && TutorialController.IsTutorialEnd("Bee"))
		{
			MoveTutorial(1);
		}
	}

	public void START()
	{
		if (PlayerController.GetItemCount(ItemList.HONEY) > 0)
		{
			QuitTutorial();
			return;
		}
		_SetApiary();
		NextTutorial();
	}

	public void WAIT_GROW()
	{
	}

	public void END()
	{
		SaveProgress();
		MoveCamera(apiary.position + Vector3.up * 3f, 6f);
		ActiveGameArrow(apiary.transform.position + Vector3.up * 3f);
	}

	public void WAIT_AND_QUIT()
	{
		SaveProgress();
		NextTutorial(3f);
	}

	public override void OnGrowth(AnimalManager animal)
	{
		if (animal.name == "BEE" && base.Progress == 2)
		{
			NextTutorial();
		}
	}

	public override void OnCompletionItem(ItemList item)
	{
		if (item == ItemList.HONEY && base.Progress == 3)
		{
			NextTutorial();
		}
	}

	public override bool IsAbort()
	{
		if (base.Progress == 4)
		{
			return false;
		}
		return PlayerController.GetItemCount(ItemList.HONEY) >= 1;
	}

	public static void DebugSkip()
	{
		PlayerController.AddItemCount(ItemList.HONEY, 2);
	}
}
