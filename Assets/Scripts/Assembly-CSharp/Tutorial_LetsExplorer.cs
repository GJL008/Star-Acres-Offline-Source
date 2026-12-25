using UnityEngine;

public class Tutorial_LetsExplorer : TutorialBase2<Tutorial_LetsExplorer>
{
	public enum StateList
	{
		WAIT_UNLOCK_EXPLORER = 0,
		AKINDOSPEECH34 = 1,
		WAIT_TAP_BROKEN_EXPLORER_CAVE = 2,
		WAIT_REPAIR_BROKEN_EXPLORER_CAVE = 3,
		AKINDOSPEECH35 = 4,
		ADD_ITEM_SCOOP = 5,
		WAIT_TAP_EXPLORER_CAVE = 6,
		WAIT_TAP_USE_SCOOP = 7,
		FINISH_EXPLORING = 8,
		WAIT_TAP_SANDBAG = 9,
		AKINDOSPEECH36 = 10,
		SHOP0 = 11,
		WAIT_PURCHASE = 12,
		CLOSE_JEWELRYSTUDIO = 13,
		SPEECH34 = 14,
		SPEECH35 = 15,
		ADD_ITEM_TIMBER = 16,
		WAIT_TAP_SCOOPFACTORY = 17,
		WAIT_TAP_CREATE_SCOOP = 18
	}

	private static bool HasTappedBrokenExplorerCave;

	private static bool HasTappedExplorerCave;

	private static bool HasTappedUseScoop;

	private static bool HasFinishedExploring;

	private static bool HasTappedSandbag;

	private static bool HasClosedJewelryStudio;

	private static bool HasTappedScoopFactory;

	private static bool HasTappedCreateScoop;

	private static bool IsTutorialSkip;

	public void WAIT_UNLOCK_EXPLORER()
	{
	}

	public void AKINDOSPEECH34()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 34);
	}

	public void WAIT_TAP_BROKEN_EXPLORER_CAVE()
	{
		SaveProgress();
		Transform transform = GameObject.Find("Game").transform.Find("ExplorerLocater/BrokenCave");
		GameCamera.Move(transform.position);
		Vector3 pos = new Vector3(0f, 3f, -1f);
		line.ActiveGameArrow(pos, transform);
	}

	public void WAIT_REPAIR_BROKEN_EXPLORER_CAVE()
	{
		SaveProgress();
	}

	public void AKINDOSPEECH35()
	{
		SaveProgress();
		Speech(Tutorial.SpeechCatType.AKINDO, 35);
	}

	public void ADD_ITEM_SCOOP()
	{
		PlayerController.AddItemCount(ItemList.EXPLORERSCOOP, 1);
		NextTutorial();
	}

	public void WAIT_TAP_EXPLORER_CAVE()
	{
		SaveProgress();
		Transform transform = GameObject.Find("Game").transform.Find("ExplorerLocater/ExplorerCave");
		GameCamera.Move(transform.position);
		Vector3 pos = new Vector3(0f, 3f, -1f);
		line.ActiveGameArrow(pos, transform);
	}

	public void WAIT_TAP_USE_SCOOP()
	{
		SaveProgress();
		Vector3 pos = new Vector3(0f, 110f, -5f);
		line.ActiveUIArrow(pos, GameObject.Find("UI").transform.Find("ExplorerPopUp/EXPLORERSCOOP"));
	}

	public void FINISH_EXPLORING()
	{
		SaveProgress();
	}

	public void WAIT_TAP_SANDBAG()
	{
		SaveProgress();
		Transform transform = GameObject.Find("Game").transform.Find("ExplorerLocater/ExplorerCave/cave/box/SandbagParent");
		GameCamera.Move(transform.position);
		Vector3 pos = new Vector3(0f, 3f, -1f);
		line.ActiveGameArrow(pos, transform);
	}

	public void AKINDOSPEECH36()
	{
		if (HasClosedJewelryStudio)
		{
			NextTutorial();
			return;
		}
		if (IsExistJewelryItem())
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		OnFinishExploring();
		Speech(Tutorial.SpeechCatType.AKINDO, 36);
	}

	public void SHOP0()
	{
		if (HasClosedJewelryStudio)
		{
			NextTutorial();
			return;
		}
		if (IsExistJewelryItem())
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		OnFinishExploring();
		SetArrowOnShopButtonAndWait(ShopType.BUILDING);
	}

	public void WAIT_PURCHASE()
	{
		Debug.LogError("WAIT_PURCHASE");
		if (HasClosedJewelryStudio)
		{
			NextTutorial();
			return;
		}
		if (IsExistJewelryItem())
		{
			NextTutorial();
			return;
		}
		SaveProgress();
		OnFinishExploring();
		WaitPurchaseObjectIfEndForceDisposition("JEWELRYSTUDIO");
	}

	public void CLOSE_JEWELRYSTUDIO()
	{
		Debug.LogError("CLOSE_JEWELRYSTUDIO");
		SaveProgress();
		OnFinishExploring();
	}

	public void SPEECH34()
	{
		Debug.LogError("SPEECH34");
		SaveProgress();
		OnFinishExploring();
		Speech(Tutorial.SpeechCatType.CAT, 34);
	}

	public void SPEECH35()
	{
		Debug.LogError("SPEECH35");
		SaveProgress();
		OnFinishExploring();
		Speech(Tutorial.SpeechCatType.CAT, 35);
	}

	public void ADD_ITEM_TIMBER()
	{
		Debug.LogError("ADD_ITEM_TIMBER");
		PlayerController.AddItemCount(ItemList.EXPLORERTIMBER, 2);
		NextTutorial();
	}

	public void WAIT_TAP_SCOOPFACTORY()
	{
		Debug.LogError("WAIT_TAP_SCOOPFACTORY");
		SaveProgress();
		OnFinishExploring();
		Transform transform = GameObject.Find("Game").transform.Find("ExplorerLocater/ExplorerCave/SCOOPFACTORY");
		GameCamera.Move(transform.position);
		Vector3 pos = new Vector3(0f, 3f, -1f);
		line.ActiveGameArrow(pos, transform);
	}

	public void WAIT_TAP_CREATE_SCOOP()
	{
		Debug.LogError("WAIT_TAP_CREATE_SCOOP");
		SaveProgress();
		OnFinishExploring();
		ActiveArrowOnPopupItemAndWait(Tutorial.PopupType.FACILITY, "Button_0");
	}

	protected override void Update()
	{
		base.Update();
		switch (base.Progress)
		{
		case 0:
			NextTutorial();
			break;
		case 2:
			if (HasTappedBrokenExplorerCave)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 3:
			if (ExplorerController.sInstance.HasExtended())
			{
				NextTutorial();
			}
			else if (!IsTutorialSkip)
			{
			}
			break;
		case 6:
			if (HasTappedExplorerCave)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 7:
			if (HasTappedUseScoop)
			{
				NextTutorial();
			}
			break;
		case 8:
			if (HasFinishedExploring)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 9:
			if (HasTappedSandbag)
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 13:
			if (HasClosedJewelryStudio)
			{
				NextTutorial();
			}
			else if (IsExistJewelryItem())
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 17:
			if (HasTappedScoopFactory)
			{
				NextTutorial();
			}
			else if (IsExistExplorerTool())
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 18:
			if (HasTappedCreateScoop)
			{
				NextTutorial();
			}
			else if (IsExistExplorerTool())
			{
				NextTutorial();
			}
			else if (IsTutorialSkip)
			{
				NextTutorial();
			}
			break;
		case 1:
		case 4:
		case 5:
		case 10:
		case 11:
		case 12:
		case 14:
		case 15:
		case 16:
			break;
		}
	}

	public static void OnTapBrokenExplorerCave()
	{
		HasTappedBrokenExplorerCave = true;
	}

	public static void OnTapExplorerCave()
	{
		HasTappedExplorerCave = true;
	}

	public static void OnTapUseScoop()
	{
		HasTappedUseScoop = true;
	}

	public static void OnFinishExploring()
	{
		HasFinishedExploring = true;
	}

	public static void OnTapSandbag()
	{
		HasTappedSandbag = true;
	}

	public static void OnColseJewelryStudio()
	{
		HasClosedJewelryStudio = true;
	}

	public static void OnTapScoopFactory()
	{
		HasTappedScoopFactory = true;
	}

	public static void OnTapCreateScoop()
	{
		HasTappedCreateScoop = true;
	}

	public static void OnTutorialSkip()
	{
		IsTutorialSkip = true;
	}

	public override void OnTutorialSkipFromServer()
	{
		base.OnTutorialSkipFromServer();
		PlayerController.AddItemCount(ItemList.EXPLORERSCOOP, 1);
		PlayerController.AddItemCount(ItemList.EXPLORERTIMBER, 2);
	}

	public static bool IsFinishExploring()
	{
		return HasFinishedExploring;
	}

	public static bool IsOnCloseJewelryStudioUI()
	{
		return HasClosedJewelryStudio;
	}

	public static bool IsTapScoopFactory()
	{
		return HasTappedScoopFactory;
	}

	public static bool IsExistJewelryItem()
	{
		if (PlayerController.GetItemCount(ItemList.EXPLORERBROOCH) > 0)
		{
			return true;
		}
		if (PlayerController.GetItemCount(ItemList.EXPLORERNECKLACE) > 0)
		{
			return true;
		}
		if (PlayerController.GetItemCount(ItemList.EXPLORERSILVERRING) > 0)
		{
			return true;
		}
		if (PlayerController.GetItemCount(ItemList.EXPLORERGOLDRING) > 0)
		{
			return true;
		}
		return false;
	}

	public static bool IsExistExplorerTool()
	{
		if (PlayerController.GetItemCount(ItemList.EXPLORERSCOOP) > 1)
		{
			return true;
		}
		if (PlayerController.GetItemCount(ItemList.EXPLORERSCOOPGOOD) > 0)
		{
			return true;
		}
		if (PlayerController.GetItemCount(ItemList.EXPLORERSCOOPBEST) > 0)
		{
			return true;
		}
		return false;
	}
}
