using UnityEngine;

public class Tutorial_BananaWatering : TutorialBase2<Tutorial_BananaWatering>
{
	private enum StateList
	{
		SKIP0 = 0,
		ANIME0 = 1,
		WATERING0 = 2,
		WATERING1 = 3,
		WATERING2 = 4,
		WAIT = 5
	}

	private TreeManager bananaTree;

	private bool quit;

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
		bananaTree = TutorialUtility.GetMostGrowthBananaTree();
	}

	private static bool _IsWatered(TreeManager tree)
	{
		return (tree.m_State != TreeManager.TreeState.NONE && tree.m_State != TreeManager.TreeState.WAIT) || tree.m_HarvestCount > 0;
	}

	public void SKIP0()
	{
		if (bananaTree == null)
		{
			QuitTutorial();
		}
		else if (_IsWatered(bananaTree))
		{
			QuitTutorial();
		}
		else
		{
			MoveTutorial(1);
		}
	}

	public void ANIME0()
	{
		if (!_IfQuit())
		{
			MoveCamera(bananaTree.transform.position);
			OpenDialog("WATERINGTUTORIALTITLE1", "WATERINGTUTORIALCOMMENT1", line.Controller.m_animeBananaPrefab, "Tutorial_Banana");
		}
	}

	public void WATERING0()
	{
		SaveProgress();
		if (!_IfQuit())
		{
			ActiveArrowAndWaitPopupOpen(Tutorial.PopupType.TREE, bananaTree.transform, new Vector3(0f, 1.5f, 0f));
		}
	}

	public void WATERING1()
	{
		if (!_IfQuit())
		{
			ActiveArrowOnPopupItemAndWait(Tutorial.PopupType.TREE, "WateringCan");
		}
	}

	public void WATERING2()
	{
		if (!_IfQuit())
		{
			ActiveArrowOnField(bananaTree.transform);
		}
	}

	public void WAIT()
	{
	}

	public override void OnPopUpOpen(Tutorial.PopupType type, string name)
	{
		base.OnPopUpOpen(type, name);
		GameObject hitObj = TouchController.sInstance.HitObj;
		if ((bool)hitObj)
		{
			TreeManager component = hitObj.GetComponent<TreeManager>();
			if (component != null && component.name == "BANANATREE")
			{
				bananaTree = component;
			}
		}
	}

	public override void OnPopUpClose(Tutorial.PopupType type)
	{
		base.OnPopUpClose(type);
		if (base.Progress == 3 || base.Progress == 4)
		{
			MoveTutorial(2);
		}
	}

	public override bool IsAbort()
	{
		return quit;
	}

	private bool _IfQuit()
	{
		if (quit)
		{
			QuitTutorial();
		}
		return quit;
	}

	public override void OnTreeGrowStart(TreeManager tree)
	{
		quit = true;
	}
}
