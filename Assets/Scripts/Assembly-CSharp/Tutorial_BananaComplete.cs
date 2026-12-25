using UnityEngine;

public class Tutorial_BananaComplete : TutorialBase2<Tutorial_BananaComplete>
{
	private enum StateList
	{
		START = 0,
		WAIT_GROWTH = 1,
		MOVECAMERA_AND_WAIT = 2,
		SHOW_ARROW = 3,
		MSG0 = 4
	}

	private TreeManager bananaTree;

	private bool alreadyMoved_ShowArrow;

	private bool alreadyMoved_MoveCamera;

	public void START()
	{
		TreeManager mostGrowthBananaTree = TutorialUtility.GetMostGrowthBananaTree();
		if (mostGrowthBananaTree == null)
		{
			QuitTutorial();
			return;
		}
		if (mostGrowthBananaTree.m_HarvestCount > 0)
		{
			QuitTutorial();
			return;
		}
		bananaTree = mostGrowthBananaTree;
		if (mostGrowthBananaTree.m_State == TreeManager.TreeState.FINISH)
		{
			MoveTutorial(2);
			return;
		}
		TreeManager.TreeState state = mostGrowthBananaTree.m_State;
		if (state == TreeManager.TreeState.Step1 || state == TreeManager.TreeState.Step2 || state == TreeManager.TreeState.Step3)
		{
			MoveTutorial(1);
		}
		else
		{
			QuitTutorial();
		}
	}

	public void WAIT_GROWTH()
	{
	}

	private bool _IsWatered()
	{
		TreeManager mostGrowthBananaTree = TutorialUtility.GetMostGrowthBananaTree();
		if (mostGrowthBananaTree == null)
		{
			return false;
		}
		return mostGrowthBananaTree.m_HarvestCount > 0 && (mostGrowthBananaTree.m_State == TreeManager.TreeState.Step1 || mostGrowthBananaTree.m_State == TreeManager.TreeState.Step2 || mostGrowthBananaTree.m_State == TreeManager.TreeState.Step3 || mostGrowthBananaTree.m_State == TreeManager.TreeState.FINISH || mostGrowthBananaTree.m_State == TreeManager.TreeState.DIE);
	}

	public void MOVECAMERA_AND_WAIT()
	{
		MoveCamera(bananaTree.transform.position + Vector3.up * 2f);
		if (!_IsWatered())
		{
			ActiveArrowOnField(bananaTree.transform, Vector3.up * 2f);
		}
		else
		{
			NextTutorial();
		}
	}

	public void SHOW_ARROW()
	{
		NextTutorial();
	}

	public void MSG0()
	{
		OpenDialog("WATERINGTUTORIALTITLE2", "WATERINGTUTORIALCOMMENT2", line.Controller.m_animeBananaPrefab, "Tutorial_Banana", false);
	}

	protected override void Update()
	{
		base.Update();
		if (!(bananaTree == null) && base.Progress == 2)
		{
			TreeManager mostGrowthBananaTree = TutorialUtility.GetMostGrowthBananaTree();
			if (mostGrowthBananaTree == null)
			{
				QuitTutorial();
			}
			else if (mostGrowthBananaTree.m_State == TreeManager.TreeState.WAIT && !alreadyMoved_ShowArrow)
			{
				alreadyMoved_ShowArrow = true;
				MoveTutorial(3, 1f);
			}
		}
	}

	public override void OnGrowth(TreeManager tree)
	{
		if (base.Progress == 1 && tree.name == "BANANATREE")
		{
			bananaTree = tree;
			if (!alreadyMoved_MoveCamera)
			{
				alreadyMoved_MoveCamera = true;
				MoveTutorial(2);
			}
		}
	}

	public override bool IsAbort()
	{
		TreeManager mostGrowthBananaTree = TutorialUtility.GetMostGrowthBananaTree();
		return mostGrowthBananaTree != null && mostGrowthBananaTree.m_HarvestCount > 1;
	}
}
