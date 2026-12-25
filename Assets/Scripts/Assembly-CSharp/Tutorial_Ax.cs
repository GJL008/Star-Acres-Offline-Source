using UnityEngine;

public class Tutorial_Ax : TutorialBase2<Tutorial_Ax>
{
	private enum StateList
	{
		WAIT_GET_AX = 0,
		MSG0 = 1,
		AX0 = 2,
		AX1 = 3,
		AX2 = 4,
		WAIT = 5,
		PICKAXE0 = 6,
		PICKAXE1 = 7,
		PICKAXE2 = 8
	}

	public const int RockId = 229;

	public const int TreeId = 226;

	private Transform tree;

	private Transform rock;

	public void WAIT_GET_AX()
	{
		OrderShopCharaManager.SetCertainlyGetSpecialItem();
		WaitGetItem(ItemList.AX);
	}

	public void MSG0()
	{
		SaveProgress();
		if (TutorialUtility.IsOpeningShopDialog())
		{
			Speech(Tutorial.SpeechCatType.CAT, 13);
		}
		else
		{
			NextTutorial();
		}
	}

	public void AX0()
	{
		SaveProgress();
		tree = TutorialUtility.GetTree();
		if (PlayerController.GetItemCount(ItemList.AX) <= 0 || tree == null)
		{
			MoveTutorial(6);
			return;
		}
		MoveCamera(tree.position + new Vector3(0f, 5f, 0f), TutorialBase.NEAR_CAMERA_SIZE);
		ActiveArrowAndWaitPopupOpen(Tutorial.PopupType.AX, tree, new Vector3(0f, 5f, -1f));
	}

	public void AX1()
	{
		ActiveArrowOnPopupItemAndWait(Tutorial.PopupType.AX, "AX");
	}

	public void AX2()
	{
		ActiveArrowOnField(tree, new Vector3(0f, 5f, -1f));
	}

	public void WAIT()
	{
		SaveProgress();
		NextTutorial(1f);
	}

	public void PICKAXE0()
	{
		SaveProgress();
		rock = TutorialUtility.GetRock();
		if (PlayerController.GetItemCount(ItemList.PICKAX) <= 0 || rock == null)
		{
			QuitTutorial();
			return;
		}
		MoveCamera(rock.position, TutorialBase.NEAR_CAMERA_SIZE);
		ActiveArrowAndWaitPopupOpen(Tutorial.PopupType.PICKAXE, rock);
	}

	public void PICKAXE1()
	{
		ActiveArrowOnPopupItemAndWait(Tutorial.PopupType.PICKAXE, "PICKAX");
	}

	public void PICKAXE2()
	{
		ActiveArrowOnField(rock);
	}

	public override void OnGoCat(string type)
	{
		base.OnGoCat(type);
		if (type == "TREEDESTROY" && 2 <= base.Progress && base.Progress <= 4)
		{
			MoveTutorial(5);
		}
		else if (type == "ROCK" && 6 <= base.Progress && base.Progress <= 8)
		{
			QuitTutorial();
		}
	}

	public override void OnPopUpClose(Tutorial.PopupType type)
	{
		base.OnPopUpClose(type);
		switch (type)
		{
		case Tutorial.PopupType.AX:
			if (2 < base.Progress && base.Progress <= 4)
			{
				MoveTutorial(2);
			}
			break;
		case Tutorial.PopupType.PICKAXE:
			if (6 < base.Progress && base.Progress <= 8)
			{
				MoveTutorial(6);
			}
			break;
		}
	}

	public override bool IsAbort()
	{
		return 1 <= base.Progress && PlayerController.GetItemCount(ItemList.AX) == 0 && PlayerController.GetItemCount(ItemList.PICKAX) == 0;
	}
}
