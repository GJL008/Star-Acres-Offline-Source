using System;
using UnityEngine;

public abstract class TutorialBase : MonoBehaviour
{
	public enum State
	{
		NONE = 0,
		INITIALIZED = 1,
		WAITING_LVUP = 2,
		RUNNING = 3
	}

	protected TutorialLine line;

	public State CurrentState;

	protected static readonly float DEFAULT_CAMERA_SIZE = 10f;

	protected static readonly float NEAR_CAMERA_SIZE = 6f;

	protected static readonly Vector3 GAME_ARROW_OFFSET_ON_FIELD = new Vector3(0f, 3f, -15f);

	protected static readonly int[] INIT_FIELD_ID = new int[4] { 2, 3, 1, 0 };

	protected static int semaphore = 0;

	private bool locked;

	protected static int arrowCountOnShopButton = 0;

	protected static bool activeArrowOnCatShop = false;

	public int UnlockLevel { get; private set; }

	public int UnlockShopLevel { get; private set; }

	public float Delay { get; private set; }

	public int AkindoShopOpen { get; private set; }

	public string Name { get; private set; }

	public virtual void Initialize(TutorialLine line)
	{
		this.line = line;
		CurrentState = State.INITIALIZED;
	}

	public virtual void Setup(int progress)
	{
	}

	public virtual void OnOpenShopDialog()
	{
	}

	public virtual void OnCloseShopDialog()
	{
	}

	public virtual void OnOpenShopTab(ShopType type)
	{
	}

	public virtual void OnShopButtonReleased(string buttonName, string name, bool purchase)
	{
	}

	public virtual void OnAssistButtonCancel(ObjectManager target)
	{
	}

	public virtual void OnAssistButtonDecide(ObjectManager target)
	{
	}

	public virtual void OnCloseButtonOnPanel()
	{
	}

	public virtual void OnMoveTargetObject(ObjectManager obj)
	{
	}

	public virtual void OnFinishBGOpen()
	{
	}

	public virtual void OnHarvest(FieldManager field)
	{
	}

	public virtual void OnTapField(FieldManager field)
	{
	}

	public virtual void OnPopUpOpen(Tutorial.PopupType type, string name)
	{
	}

	public virtual void OnPopUpClose(Tutorial.PopupType type)
	{
	}

	public virtual void OnSeed(FieldManager field, ItemList item)
	{
	}

	public virtual void OnTapPopupItem(string itemName)
	{
	}

	public virtual void OnOpenPlayerShop()
	{
	}

	public virtual void OnPreOpenPlayerShop()
	{
	}

	public virtual void OnTapOrderChara()
	{
	}

	public virtual void OnClearOrder(OrderShopCharaManager cat)
	{
	}

	public virtual void OnCancelOrder(OrderShopCharaManager cat)
	{
	}

	public virtual void OnCloseShopOrderDialog()
	{
	}

	public virtual void OnGrowth(AnimalManager animal)
	{
	}

	public virtual void OnGrowth(TreeManager tree)
	{
	}

	public virtual void OnFeed(AnimalManager animal)
	{
	}

	public virtual void OnCompletionItem(ItemList item)
	{
	}

	public virtual void OnBuildCompletion(Tutorial.BuildingType type)
	{
	}

	public virtual void OnTapButton(Tutorial.ButtonType type)
	{
	}

	public virtual void OnOrderShopFinishOpen(OrderShopCharaManager cat)
	{
	}

	public virtual void OnFruitCut(ItemList item)
	{
	}

	public virtual void OnTreeGrowStart(TreeManager tree)
	{
	}

	public virtual void OnTapExtendField(ExtendFieldManager extend)
	{
	}

	public virtual void OnGetItem(ItemList itemType, int count)
	{
	}

	public virtual void OnGoCat(string type)
	{
	}

	public virtual void OnFinishOpenDialog(string name)
	{
	}

	public virtual void OnPurchaseNewCat(Character chara)
	{
	}

	public virtual void OnPurchaseObject(ObjectManager name)
	{
	}

	public virtual void OnPushOkRubyDialog()
	{
	}

	public virtual void OnStartEffect()
	{
	}

	public virtual void OnStopEffect()
	{
	}

	public virtual void OnOpenObjectMoveAssist(GameObject obj)
	{
	}

	public virtual bool IsAbort()
	{
		return false;
	}

	public virtual void OnTutorialStart()
	{
	}

	public virtual void OnTutorialQuit()
	{
	}

	public virtual void OnTutorialResume(int progress)
	{
	}

	public virtual void OnTutorialSkipFromServer()
	{
	}

	public static TutorialBase CreateFromParam(TutorialList.InnerClass param)
	{
		Type type = typeof(TutorialBase).Assembly.GetType("Tutorial_" + param.Name);
		GameObject gameObject = new GameObject("Tutorial: " + type.Name);
		TutorialBase tutorialBase = (TutorialBase)gameObject.AddComponent(type);
		tutorialBase.UnlockLevel = param.UnlockLevel;
		tutorialBase.UnlockShopLevel = param.UnlockShopLevel;
		tutorialBase.Delay = param.Delay;
		tutorialBase.AkindoShopOpen = param.AkindoShopOpen;
		tutorialBase.Name = param.Name;
		return tutorialBase;
	}

	public static TutorialBase CreateFromType(Type type)
	{
		GameObject gameObject = new GameObject("Tutorial: " + type.Name);
		TutorialBase tutorialBase = (TutorialBase)gameObject.AddComponent(type);
		tutorialBase.UnlockLevel = 0;
		tutorialBase.UnlockShopLevel = -1;
		tutorialBase.Delay = 0f;
		tutorialBase.AkindoShopOpen = -1;
		tutorialBase.Name = type.Name.Substring("Tutorial_".Length);
		return tutorialBase;
	}

	public static void ResetStaticValues()
	{
		semaphore = 0;
		arrowCountOnShopButton = 0;
		activeArrowOnCatShop = false;
	}

	protected bool _IsLocked()
	{
		return semaphore > 0;
	}

	protected void _Lock()
	{
		semaphore++;
		locked = true;
	}

	protected void _IfUnlock()
	{
		if (locked)
		{
			semaphore--;
			locked = false;
		}
	}
}
