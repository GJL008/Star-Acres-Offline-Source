using System;
using System.Collections;
using UnityEngine;

public class TutorialLine : MonoBehaviour
{
	private const string QUIT_TUTORIAL = "[Quit]";

	[SerializeField]
	public TutorialList tutorialList;

	[SerializeField]
	public bool IsEnableInFriendIsland;

	[SerializeField]
	private GameObject uiArrowPrefab;

	[SerializeField]
	private GameObject gameArrowPrefab;

	private TutorialArrow uiArrow;

	private TutorialArrow gameArrow;

	private TutorialBase currentTutorial;

	private int currentTutorialIndex;

	private TutorialController controller;

	public static bool StopTutorial;

	public static bool StopTutorialByNews = false;

	public TutorialBase CurrentTutorial
	{
		get
		{
			return currentTutorial;
		}
	}

	public TutorialController Controller
	{
		get
		{
			return controller;
		}
	}

	public TutorialArrow GetUIArrow()
	{
		if (uiArrow == null)
		{
			uiArrow = TutorialArrow.Create(base.transform, uiArrowPrefab);
		}
		return uiArrow;
	}

	public TutorialArrow GetGameArrow()
	{
		if (gameArrow == null)
		{
			gameArrow = TutorialArrow.Create(base.transform, gameArrowPrefab);
		}
		return gameArrow;
	}

	public GameObject ActiveUIArrow(Vector3 pos, Quaternion rotate, Transform parent = null)
	{
		return GetUIArrow().Active(pos, rotate, parent);
	}

	public GameObject ActiveUIArrow(Vector3 pos, Transform parent = null)
	{
		return GetUIArrow().Active(pos, Quaternion.identity, parent);
	}

	public void DeactiveUIArrow()
	{
		GetUIArrow().Deactive();
	}

	public void ActiveGameArrow(Vector3 pos, Quaternion rotate, Transform parent = null)
	{
		GetGameArrow().Active(pos, rotate, parent);
	}

	public void ActiveGameArrow(Vector3 pos, Transform parent = null)
	{
		GetGameArrow().Active(pos, Quaternion.identity, parent);
	}

	public void DeactiveGameArrow()
	{
		GetGameArrow().Deactive();
	}

	public Transform ActiveArrowOnShopButton()
	{
		GameObject gameObject = UIController.sInstance.m_ShopBadges[0].badge.gameObject;
		GameObject gameObject2 = ActiveUIArrow(new Vector3(-120f, 120f, -2f), gameObject.transform.parent);
		TutorialArrowObject componentInChildren = gameObject2.GetComponentInChildren<TutorialArrowObject>();
		if (componentInChildren != null)
		{
			componentInChildren.OnShopButton = true;
		}
		return gameObject.transform.parent;
	}

	public void ActiveArrowOnField(Vector3 position)
	{
		ActiveGameArrow(position + new Vector3(0f, 3f, -5f));
	}

	public void ActiveArrowOnField(Transform parent, Vector3 offset)
	{
		ActiveGameArrow(new Vector3(0f, 3f, -5f) + offset, parent);
	}

	public GameObject _GetPopup(Tutorial.PopupType type)
	{
		switch (type)
		{
		case Tutorial.PopupType.HARVEST:
			return UIController.sInstance.m_HarvestPopUp;
		case Tutorial.PopupType.ANIMAL:
			return UIController.sInstance.m_AnimalPopUp;
		case Tutorial.PopupType.TREE:
			return UIController.sInstance.m_TreePopUp;
		case Tutorial.PopupType.AX:
			return UIController.sInstance.m_AXPopUp;
		case Tutorial.PopupType.PICKAXE:
			return UIController.sInstance.m_PickaxPopUp;
		case Tutorial.PopupType.FLOWERBED:
			return UIController.sInstance.m_FlowerBedPopUp;
		case Tutorial.PopupType.EXPLORER:
			return UIController.sInstance.m_ExplorerPopUp;
		default:
			return null;
		}
	}

	public Transform ActiveArrowOnPopupItem(Tutorial.PopupType type, string itemName)
	{
		if (type == Tutorial.PopupType.FACILITY)
		{
			Transform facilityItem = TutorialUtility.GetFacilityItem(itemName);
			ActiveUIArrow(Vector3.up * 110f, facilityItem);
			return facilityItem;
		}
		return _ActiveArrowOnPopupItem(_GetPopup(type), itemName);
	}

	public void ActiveArrowOnFacilityPopupCookButton()
	{
		ProcessingFacilityUI2 sInstance = ProcessingFacilityUI2.sInstance;
		Transform parent = sInstance.m_Infos[0].m_GoodsInfromation.transform.Find("CookButton");
		ActiveUIArrow(Vector3.up * 110f, parent);
	}

	private Transform _ActiveArrowOnPopupItem(GameObject popup, string itemName)
	{
		if (popup == null)
		{
			return null;
		}
		Transform transform = popup.transform.Find(itemName);
		if (transform == null)
		{
			return null;
		}
		ActiveUIArrow(new Vector3(0f, 100f, -5f), transform);
		return transform;
	}

	public void ActiveArrowOnAssistButtonDecide()
	{
		if (!(UIController.sInstance == null))
		{
			Transform parent = UIController.sInstance.m_ObjectMoveAssistButtons.m_DecideButton.transform;
			ActiveUIArrow(new Vector3(0f, -100f, -0.5f), Quaternion.Euler(0f, 0f, 180f), parent);
		}
	}

	public TutorialArrow InstantiateUIArrow(Transform defaultParent)
	{
		return TutorialArrow.Create(defaultParent, uiArrowPrefab);
	}

	private static Type _GetTutorialType(string name)
	{
		return typeof(TutorialLine).Assembly.GetType("Tutorial_" + name);
	}

	public bool TutorialStart(TutorialController controller)
	{
		this.controller = controller;
		TutorialList.InnerClass[] param = tutorialList.Param;
		string currentTutorialName = TutorialSaveManager.GetCurrentTutorialName(GetLineName());
		string line = GetLineName();
        if (line == "InputIslandName.param" || line == "InIslandMap.param" ||
            line == "InFriendIsland.param" || line == "GoToReview.param")
        {
            TutorialSaveManager.SetCurrentTutorialName(line, "[Quit]");
            currentTutorialIndex = param.Length;
            _Quit();
            return false;
        }
        if (currentTutorialName == "[Quit]")
		{
			currentTutorialIndex = param.Length;
			_Quit();
			return true;
		}
		if (string.IsNullOrEmpty(currentTutorialName))
		{
			_StartFirstTutorial();
			return false;
		}
		bool flag = false;
		int progress = 0;
		currentTutorialIndex = -1;
		for (int i = 0; i < param.Length; i++)
		{
			TutorialList.InnerClass innerClass = param[i];
			flag |= innerClass.AkindoShopOpen >= 0;
			if (!(innerClass.Name != currentTutorialName))
			{
				currentTutorialIndex = i - 1;
				progress = TutorialSaveManager.GetCurrentTutorialSubState(GetLineName());
				// The feed selection popup does not survive closing the app.
				if (currentTutorialName == "Feedstuff" && progress >= 4 && progress <= 6) progress = 3;
				break;
			}
		}
		_NextTutorial(progress);
		return flag;
	}

	private IEnumerator DebugStartTutorial(TutorialBase tutorial)
	{
		currentTutorial = tutorial;
		currentTutorial.Initialize(this);
		yield return new WaitForSeconds(1f);
		currentTutorial.Setup(0);
	}

	private void _StartFirstTutorial()
	{
		currentTutorialIndex = -1;
		_NextTutorial(0);
	}

	public void CompleteTutorial(TutorialBase tutorial)
	{
		currentTutorial = null;
		_NextTutorial(0);
	}

	private void _Quit()
	{
		UnityEngine.Object.Destroy(this, 0.2f);
	}

	private void OnDestroy()
	{
		TutorialController.QuitTutorialLine(this);
		if (uiArrow != null)
		{
			UnityEngine.Object.Destroy(uiArrow.arrow);
		}
		if (gameArrow != null)
		{
			UnityEngine.Object.Destroy(gameArrow.arrow);
		}
	}

	private void _NextTutorial(int progress)
	{
		TutorialList.InnerClass[] param = tutorialList.Param;
		if (currentTutorialIndex + 1 >= param.Length)
		{
			TutorialSaveManager.SetCurrentTutorialName(GetLineName(), "[Quit]");
			_Quit();
			return;
		}
		currentTutorialIndex++;
		TutorialList.InnerClass innerClass = param[currentTutorialIndex];
		TutorialSaveManager.SetCurrentTutorialSubState(GetLineName(), progress);
		TutorialSaveManager.SetCurrentTutorialName(GetLineName(), innerClass.Name);
		currentTutorial = TutorialBase.CreateFromParam(innerClass);
		currentTutorial.transform.parent = base.transform;
		currentTutorial.Initialize(this);
		if (_Unlocked())
		{
			TutorialController.sInstance.UpdateResource(innerClass.Name);
			_StartTutorial(progress);
		}
		else
		{
			currentTutorial.CurrentState = TutorialBase.State.WAITING_LVUP;
		}
	}

	private bool _Unlocked()
	{
		return currentTutorial.UnlockLevel <= PlayerController.GetDummyLevel() && currentTutorial.UnlockShopLevel <= ShopLevelController.GetDummyShopLevel();
	}

	private void _StartTutorial(int progress)
	{
		StartCoroutine(_StartTutorialInternal(progress));
	}

	public static void ResetStaticValues()
	{
		StopTutorial = false;
		StopTutorialByNews = false;
	}

	private IEnumerator _StartTutorialInternal(int progress)
	{
		while (StopTutorialByNews && !FriendIslandController.In())
		{
			yield return null;
		}
		float abortCount = 0f;
		while (StopTutorial || !BootController.QuitBootScene)
		{
			if (BootController.QuitBootScene)
			{
				abortCount += Time.deltaTime;
			}
			if (abortCount > 5f)
			{
				StopTutorial = false;
			}
			yield return null;
		}
		if (currentTutorial.Delay > 0f)
		{
			yield return new WaitForSeconds(currentTutorial.Delay);
		}
		if (!(currentTutorial.Name == "VisitFriendIsland") && !(currentTutorial.Name == "SuggestDecoration"))
		{
			float unvisible = 0f;
			float limit = 0.3f;
			while (unvisible < limit)
			{
				unvisible = ((!Singleton<DialogManager>.I.IsShowingDialog()) ? (unvisible + Time.deltaTime) : 0f);
				yield return new WaitForSeconds(0f);
			}
		}
		currentTutorial.Setup(progress);
	}

	public string GetLineName()
	{
		return tutorialList.name;
	}

	public bool IsTutorialEnd(string tutorialName)
	{
		if (IsEnded())
		{
			return true;
		}
		TutorialList.InnerClass[] param = tutorialList.Param;
		if (param[currentTutorialIndex].Name == tutorialName)
		{
			return false;
		}
		for (int i = currentTutorialIndex + 1; i < param.Length; i++)
		{
			TutorialList.InnerClass innerClass = param[i];
			if (innerClass.Name == tutorialName)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsEnded()
	{
		return currentTutorialIndex + 1 >= tutorialList.Param.Length && currentTutorial == null;
	}

	public void OnLevelUp()
	{
		if (!(currentTutorial == null) && currentTutorial.CurrentState == TutorialBase.State.WAITING_LVUP && _Unlocked())
		{
			currentTutorial.CurrentState = TutorialBase.State.INITIALIZED;
			Debug.Log("Error currentTutorial.Name " + currentTutorial.Name);
			_StartTutorial(0);
		}
	}
}
