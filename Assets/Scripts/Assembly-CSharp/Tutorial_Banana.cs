public class Tutorial_Banana : TutorialBase2<Tutorial_Banana>
{
	private enum StateList
	{
		SKIP0 = 0,
		MSG0 = 1,
		SHOP0 = 2,
		SHOP1 = 3,
		SHOP2 = 4
	}

	private TreeManager bananaTree;

	private bool quit;

	private static bool _IsWatered(TreeManager tree)
	{
		return (tree.m_State != TreeManager.TreeState.NONE && tree.m_State != TreeManager.TreeState.WAIT) || tree.m_HarvestCount > 0;
	}

	public void SKIP0()
	{
		TreeManager mostGrowthBananaTree = TutorialUtility.GetMostGrowthBananaTree();
		if (mostGrowthBananaTree == null)
		{
			MoveTutorial(1);
		}
		else
		{
			QuitTutorial();
		}
	}

	public void MSG0()
	{
		Speech(Tutorial.SpeechCatType.AKINDO, "TREE1");
	}

	public void SHOP0()
	{
		SaveProgress();
		SetArrowOnShopButtonAndWait(ShopType.CROP);
	}

	public void SHOP1()
	{
		SetArrowOnShopItemAndWait("BANANATREE");
	}

	public void SHOP2()
	{
		WaitDecideButton("BANANATREE");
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
