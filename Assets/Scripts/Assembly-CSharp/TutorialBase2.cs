using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class TutorialBase2<TutorialParts> : TutorialBase
{
	private MethodInfo[] tutorials;

	[SerializeField]
	private int m_progress = -1;

	protected int PrevTutorialOffset = 1;

	private bool quit;

	private bool ___delay;

	private Tutorial.PopupType waitPopupType = Tutorial.PopupType.NONE;

	private string waitPopupTypeTarget;

	private bool m_IsNextTutorialByOpenShopDialog;

	private bool activeShopButton;

	private string m_NextByShopItem = string.Empty;

	private Transform m_ShopItem;

	private bool m_ShopItemPurchase = true;

	private bool m_NextWhenCloseDialog;

	private string m_shopItemName = string.Empty;

	private bool opendShopAkindo;

	private string waitDecideButton = string.Empty;

	private bool waitTapToShop;

	private bool arrowOnCatShop;

	private HashSet<string> alreadySpeech = new HashSet<string>();

	private Vector3 beforeObjectPosition = Vector3.zero;

	private bool openedDialog;

	private GameObject dialogObject;

	private HashSet<string> alreadyDialog = new HashSet<string>();

	private bool lockingDialog;

	private string playAnimeOnFinishBGOpen;

	private string waitTapPopupItem = string.Empty;

	private Tutorial.BuildingType waitBuildingType;

	private Tutorial.ButtonType waitButtonType;

	private int waitExtendFieldId = -1;

	private ItemList waitGetItem = ItemList.NONE;

	private string waitFinishOpenDialog = string.Empty;

	private string waitPurchaseObject = string.Empty;

	private Transform adverticeScaleTarget;

	private Transform adverticeTutorialArrow;

	private Vector3 advertiseBeginScale = Vector3.one;

	private Vector3 advertiseTutorialArrowOffset = Vector3.zero;

	private float advertiseTimer;

	private float adverticeScale = 1f;

	private float maxAdvertiseScale = 1f;

	private bool waitOrderShopOpened;

	private bool waitClearOrder;

	private bool cameraTracking;

	public int Progress
	{
		get
		{
			return m_progress;
		}
		private set
		{
			m_progress = value;
		}
	}

	private void _Reset()
	{
		m_IsNextTutorialByOpenShopDialog = false;
		m_NextWhenCloseDialog = false;
		m_NextByShopItem = string.Empty;
		openedDialog = false;
		playAnimeOnFinishBGOpen = null;
		waitTapPopupItem = string.Empty;
		waitClearOrder = false;
		waitPopupType = Tutorial.PopupType.NONE;
		waitBuildingType = Tutorial.BuildingType.NONE;
		waitButtonType = Tutorial.ButtonType.NONE;
		m_ShopItem = null;
		m_shopItemName = string.Empty;
		waitOrderShopOpened = false;
		opendShopAkindo = false;
		waitDecideButton = string.Empty;
		waitExtendFieldId = -1;
		activeShopButton = false;
		waitFinishOpenDialog = string.Empty;
		waitGetItem = ItemList.NONE;
		waitPurchaseObject = string.Empty;
		m_ShopItemPurchase = true;
		ResetAdvertise();
		waitPopupTypeTarget = null;
		PrevTutorialOffset = 1;
		_DestroyDialog();
		Progress = 0;
	}

	private static Type _GetStateListType()
	{
		Type typeFromHandle = typeof(TutorialParts);
		string assemblyQualifiedName = typeFromHandle.AssemblyQualifiedName;
		assemblyQualifiedName = assemblyQualifiedName.Insert(typeFromHandle.Name.Length, "+StateList");
		return Type.GetType(assemblyQualifiedName);
	}

	private void _SetupMethodList()
	{
		Type typeFromHandle = typeof(TutorialParts);
		Type enumType = _GetStateListType();
		Array values = Enum.GetValues(enumType);
		tutorials = new MethodInfo[values.Length];
		foreach (object item in values)
		{
			string text = Enum.GetName(enumType, item);
			MethodInfo method = typeFromHandle.GetMethod(text);
			tutorials[(int)item] = method;
		}
	}

	public override void Setup(int progress)
	{
		_Reset();
		_SetupMethodList();
		CurrentState = State.RUNNING;
		if (TutorialSkipController.I.IsTutorialSkip(base.Name, PlayerController.GetUserId()))
		{
			OnTutorialSkipFromServer();
			QuitTutorial();
			return;
		}
		if (progress <= 0)
		{
			TutorialLog.StartTutorial(base.Name);
			OnTutorialStart();
			Progress = -1;
		}
		else if (progress < tutorials.Length)
		{
			OnTutorialResume(progress);
			Progress = progress - 1;
		}
		else
		{
			Progress = tutorials.Length - 1;
		}
		NextTutorial();
	}

	protected void SaveProgress()
	{
		TutorialSaveManager.SetCurrentTutorialSubState(line.GetLineName(), Progress);
	}

	private void OnDisable()
	{
		UnityEngine.Object.Destroy(this);
	}

	private void _SetTutorial(int num)
	{
		if (!Running())
		{
			return;
		}
		_Clear();
		Progress = num;
		if (Progress >= tutorials.Length)
		{
			QuitTutorial();
			return;
		}
		if (Progress >= base.AkindoShopOpen && base.AkindoShopOpen >= 0)
		{
			line.Controller.ActiveShopButton();
		}
		tutorials[Progress].Invoke(this, new object[0]);
	}

	private void _Clear()
	{
		_IfUnlock();
		openedDialog = false;
		playAnimeOnFinishBGOpen = null;
		waitTapPopupItem = string.Empty;
		waitClearOrder = false;
		waitPopupType = Tutorial.PopupType.NONE;
		m_ShopItem = null;
		m_shopItemName = string.Empty;
		waitBuildingType = Tutorial.BuildingType.NONE;
		waitButtonType = Tutorial.ButtonType.NONE;
		waitOrderShopOpened = false;
		opendShopAkindo = false;
		waitDecideButton = string.Empty;
		waitExtendFieldId = -1;
		waitFinishOpenDialog = string.Empty;
		waitGetItem = ItemList.NONE;
		waitPurchaseObject = string.Empty;
		m_ShopItemPurchase = true;
		ResetAdvertise();
		waitPopupTypeTarget = null;
		waitTapToShop = false;
		if (arrowOnCatShop)
		{
			TutorialBase.activeArrowOnCatShop = false;
			arrowOnCatShop = false;
		}
		if (activeShopButton)
		{
			TutorialBase.arrowCountOnShopButton--;
			activeShopButton = false;
		}
		PrevTutorialOffset = 1;
		_DestroyDialog();
		line.DeactiveUIArrow();
		line.DeactiveGameArrow();
	}

	private IEnumerator _MoveTutorial(int num, float delay)
	{
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		___delay = false;
		_SetTutorial(num);
	}

	protected void MoveTutorial(int num, float nextTutorialDelay = 0f)
	{
		if (!quit)
		{
			if (nextTutorialDelay <= 0f)
			{
				TutorialController.sInstance.UpdateResource(base.Name);
				_SetTutorial(num);
			}
			else
			{
				TutorialController.sInstance.UpdateResource(base.Name);
				___delay = true;
				StartCoroutine(_MoveTutorial(num, nextTutorialDelay));
			}
		}
	}

	protected void NextTutorial(float nextTutorialDelay = 0f)
	{
		MoveTutorial(++Progress, nextTutorialDelay);
	}

	protected void PrevTutorial(float nextTutorialDelay = 0f)
	{
		Progress -= PrevTutorialOffset;
		MoveTutorial(Progress, nextTutorialDelay);
	}

	protected void QuitTutorial()
	{
		StopAllCoroutines();
		_Clear();
		_QuitTutorialInternal();
		quit = true;
	}

	private void _QuitTutorialInternal()
	{
		TutorialLog.EndTutorial(base.Name);
		if (base.AkindoShopOpen >= 0)
		{
			line.Controller.ActiveShopButton();
		}
		OnTutorialQuit();
		SaveProgress();
		line.CompleteTutorial(this);
		UnityEngine.Object.Destroy(base.gameObject);
	}

	public void ActiveArrowOnField(Transform trans)
	{
		ActiveArrowOnField(trans, Vector3.zero);
	}

	public void ActiveArrowOnField(Transform trans, Vector3 offset)
	{
		line.ActiveArrowOnField(trans, offset);
		SetAdvertiseTarget(trans);
	}

	public void ActiveGameArrow(Vector3 position)
	{
		line.ActiveGameArrow(position, Quaternion.identity);
	}

	public void ActiveGameArrow(Transform trans, Vector3 offset)
	{
		line.ActiveGameArrow(trans.position + offset, Quaternion.identity);
		SetAdvertiseTarget(trans);
	}

	public void ActiveUIArrow(Vector3 position, Transform parent = null)
	{
		line.ActiveUIArrow(position, Quaternion.identity, parent);
		SetAdvertiseTarget(parent);
	}

	public void ActiveUIArrow(Vector3 position, Quaternion rotate, Transform parent = null)
	{
		line.ActiveUIArrow(position, rotate, parent);
		SetAdvertiseTarget(parent);
	}

	public void DeactiveUIArrow()
	{
		line.DeactiveUIArrow();
	}

	public void DeactiveGameArrow()
	{
		line.DeactiveGameArrow();
	}

	public void ActiveGhostHand(Vector3 pos, string animation_name)
	{
		line.Controller.ActiveGhostHand(pos, animation_name);
	}

	public void DeactiveGhostHand()
	{
		line.Controller.DeactiveGhostHand();
	}

	public void ActiveArrowAndWaitPopupOpen(Tutorial.PopupType type, Transform target)
	{
		ActiveArrowAndWaitPopupOpen(type, target, Vector3.zero);
	}

	public void ActiveArrowAndWaitPopupOpen(Tutorial.PopupType type, Transform target, Vector3 offset, string targetName = null)
	{
		line.ActiveArrowOnField(target, offset - new Vector3(0f, 0f, -0.5f));
		if (type != Tutorial.PopupType.ANIMAL)
		{
			SetAdvertiseTarget(target);
		}
		waitPopupType = type;
		waitPopupTypeTarget = targetName;
	}

	public override void OnOpenShopDialog()
	{
		if (m_IsNextTutorialByOpenShopDialog)
		{
			NextTutorial();
			m_IsNextTutorialByOpenShopDialog = false;
		}
	}

	protected void SetArrowOnShopButtonAndWait(ShopType openTab)
	{
		if (ShopDialog.sInstance != null && ShopDialog.sInstance.IsShowing())
		{
			m_IsNextTutorialByOpenShopDialog = false;
			NextTutorial();
			return;
		}
		ShopDialog.SetNextOpenTab(openTab);
		m_IsNextTutorialByOpenShopDialog = true;
		if (TutorialBase.arrowCountOnShopButton <= 0)
		{
			Transform advertiseTarget = line.ActiveArrowOnShopButton();
			SetAdvertiseTarget(advertiseTarget);
		}
		TutorialBase.arrowCountOnShopButton++;
		activeShopButton = true;
	}

	protected void SetArrowOnShopItemAndWait(string itemName, bool purchaseItem = true, bool closeDialog = false, bool isAutoFocusEnable = false)
	{
		m_ShopItem = TutorialUtility.GetItemOnShop(itemName);
		m_shopItemName = itemName;
		SetAdvertiseTarget(m_ShopItem);
		if (m_ShopItem != null)
		{
			_SetShopScroolPositionOnItem(m_ShopItem, isAutoFocusEnable);
		}
		m_NextByShopItem = itemName;
		m_ShopItemPurchase = purchaseItem;
		m_NextWhenCloseDialog = closeDialog;
	}

	private void _SetShopScroolPositionOnItem(Transform itemTransform, bool isForce = false)
	{
		if (isForce || TutorialController.sInstance.m_ShopScrollLvMax >= PlayerController.GetDummyLevel())
		{
			ShopDialog.sInstance.SetScrollPosition(itemTransform.parent.localPosition.y);
		}
	}

	private void _UpdateShopItemArrow()
	{
		if ((m_ShopItem == null && string.IsNullOrEmpty(m_shopItemName)) || opendShopAkindo)
		{
			return;
		}
		if (!string.IsNullOrEmpty(m_shopItemName))
		{
			Transform itemOnShop = TutorialUtility.GetItemOnShop(m_shopItemName);
			if (itemOnShop != null && itemOnShop != m_ShopItem)
			{
				m_ShopItem = itemOnShop;
				SetAdvertiseTarget(m_ShopItem);
			}
		}
		if (m_ShopItem == null)
		{
			return;
		}
		Transform transform = ShopDialog.sInstance.m_ScrollObj.transform;
		Vector3 localPosition = transform.transform.localPosition;
		Vector3 vector = m_ShopItem.transform.position - transform.position;
		Vector3 vector2 = vector + localPosition;
		Camera camera = UICamera.Get();
		float num = camera.orthographicSize - 220f;
		float num2 = -100f - camera.orthographicSize;
		float y = vector2.y;
		if (num2 <= y && y <= num)
		{
			float num3 = 0f;
			ShopItemManager component = m_ShopItem.GetComponent<ShopItemManager>();
			if ((bool)component)
			{
				num3 = (component.m_BoxCollider.bounds.max - m_ShopItem.transform.position).y;
			}
			Vector3 pos = new Vector3(0f, num3 / adverticeScale + 40f, -5f);
			GameObject gameObject = line.ActiveUIArrow(pos, m_ShopItem);
			if (adverticeScaleTarget == m_ShopItem)
			{
				adverticeTutorialArrow = gameObject.transform;
				advertiseTutorialArrowOffset = pos;
			}
		}
		else
		{
			Quaternion rotate;
			if (y > 0f)
			{
				rotate = Quaternion.Euler(0f, 0f, 180f);
				localPosition -= new Vector3(0f, num + 160f, -7f);
			}
			else
			{
				rotate = Quaternion.identity;
				localPosition -= new Vector3(0f, num2 + 150f, -7f);
			}
			localPosition.x = 0f - vector.x;
			line.ActiveUIArrow(-localPosition, rotate, transform);
			adverticeTutorialArrow = null;
		}
	}

	private void SetArrowShopAkindBuyButton()
	{
		ShopAkindo akindoSpeech = ShopDialog.sInstance.m_AkindoSpeech;
		line.ActiveUIArrow(new Vector3(0f, -100f, 0f), Quaternion.Euler(0f, 0f, 180f), akindoSpeech.m_BuyButton.transform);
		SetAdvertiseTarget(akindoSpeech.m_BuyButton.transform);
	}

	public override void OnShopButtonReleased(string buttonName, string name, bool purchase)
	{
		if (string.IsNullOrEmpty(m_NextByShopItem))
		{
			return;
		}
		if (opendShopAkindo && buttonName == "NonPurchaseButton")
		{
			_SetTutorial(Progress);
		}
		else if (name == m_NextByShopItem)
		{
			if (buttonName == "ShopItemIcon" || buttonName == "ExtendShopIcon")
			{
				opendShopAkindo = true;
				SetArrowShopAkindBuyButton();
			}
			else if (purchase || (!m_ShopItemPurchase && buttonName == "PurchaseButton"))
			{
				m_NextByShopItem = string.Empty;
				NextTutorial();
			}
		}
	}

	public override void OnCloseShopDialog()
	{
		string nextByShopItem = m_NextByShopItem;
		bool nextWhenCloseDialog = m_NextWhenCloseDialog;
		m_NextByShopItem = string.Empty;
		m_IsNextTutorialByOpenShopDialog = false;
		m_NextWhenCloseDialog = false;
		if (nextWhenCloseDialog && nextByShopItem != string.Empty)
		{
			NextTutorial();
		}
		else if (nextByShopItem != string.Empty)
		{
			PrevTutorial();
		}
	}

	public void ActiveArrowOnAssistButtonDecide()
	{
		line.ActiveArrowOnAssistButtonDecide();
	}

	public void WaitDecideButton(string name)
	{
		waitDecideButton = name;
	}

	public override void OnAssistButtonDecide(ObjectManager target)
	{
		if (waitDecideButton == target.name)
		{
			waitDecideButton = string.Empty;
			NextTutorial();
		}
	}

	public override void OnAssistButtonCancel(ObjectManager target)
	{
		if (waitDecideButton != string.Empty)
		{
			waitDecideButton = string.Empty;
			PrevTutorial();
		}
	}

	protected void SetArrowOnShop()
	{
		if (!TutorialBase.activeArrowOnCatShop)
		{
			ActiveGameArrow(TutorialUtility.GetPositionByMapID(162) + new Vector3(-1.5f, 5f, -10f));
			arrowOnCatShop = true;
			TutorialBase.activeArrowOnCatShop = true;
		}
		waitTapToShop = true;
	}

	private void _Speech(GameObject catPprefab, string key, float delay, bool waitAnotherDialogClose)
	{
		if (alreadySpeech.Contains(key))
		{
			NextTutorial();
			return;
		}
		alreadySpeech.Add(key);
		if (catPprefab == null)
		{
			NextTutorial();
			return;
		}
		bool enableBg = catPprefab != line.Controller.m_SpeechNoBgCat && catPprefab != line.Controller.m_SpeechVisitorCat && catPprefab != line.Controller.m_SpeechSailorCatNoImg;
		TutorialController.SpeechCallBack onCompleted = (GameObject obj) =>
		{
			if (enableBg)
			{
				line.Controller.m_BgBlack.SetCloseAnima();
			}
			UnityEngine.Object.Destroy(obj);
			NextTutorial();
		};
		StartCoroutine(_SpeechInternal(catPprefab, onCompleted, key, delay, enableBg, waitAnotherDialogClose));
	}

	protected void Speech(Tutorial.SpeechCatType type, string id, float delay = 0f, bool waitAnotherDialogClose = true)
	{
		GameObject speakerObject = GetSpeakerObject(type);
		string speakerKey = GetSpeakerKey(type, id);
		_Speech(speakerObject, speakerKey, delay, waitAnotherDialogClose);
	}

	protected void Speech(Tutorial.SpeechCatType type, int id, float delay = 0f, bool waitAnotherDialogClose = true)
	{
		GameObject speakerObject = GetSpeakerObject(type);
		string speakerKey = GetSpeakerKey(type, id.ToString());
		_Speech(speakerObject, speakerKey, delay, waitAnotherDialogClose);
	}

	private GameObject GetSpeakerObject(Tutorial.SpeechCatType type)
	{
		switch (type)
		{
		case Tutorial.SpeechCatType.CAT:
			return line.Controller.m_SpeechCat;
		case Tutorial.SpeechCatType.NOBG_CAT:
			return line.Controller.m_SpeechNoBgCat;
		case Tutorial.SpeechCatType.AKINDO:
			return line.Controller.m_SpeechAkindoCat;
		case Tutorial.SpeechCatType.VISITOR_CAT:
			return line.Controller.m_SpeechVisitorCat;
		case Tutorial.SpeechCatType.SAILOR_CAT:
			return line.Controller.m_SpeechSailorCat;
		case Tutorial.SpeechCatType.SAILOR_CAT_NO_IMG:
			return line.Controller.m_SpeechSailorCatNoImg;
		case Tutorial.SpeechCatType.FUNASSYI:
			return line.Controller.m_SpeechFunassyi;
		case Tutorial.SpeechCatType.TAILOR:
			return line.Controller.m_SpeechTailor;
		case Tutorial.SpeechCatType.GACHAPIN:
			return line.Controller.m_SpeechGachapin;
		case Tutorial.SpeechCatType.MUKKU:
			return line.Controller.m_SpeechMukku;
		default:
			Debug.LogError("Tutorial unknown cat type.");
			return null;
		}
	}

	private string GetSpeakerKey(Tutorial.SpeechCatType type, string id)
	{
		switch (type)
		{
		case Tutorial.SpeechCatType.CAT:
			return "SPEECH" + id;
		case Tutorial.SpeechCatType.NOBG_CAT:
			return "SPEECH" + id;
		case Tutorial.SpeechCatType.AKINDO:
			return "AKINDOSPEECH" + id;
		case Tutorial.SpeechCatType.VISITOR_CAT:
			return "SPEECH" + id;
		case Tutorial.SpeechCatType.SAILOR_CAT:
			return "CAPTAINSPEECH" + id;
		case Tutorial.SpeechCatType.SAILOR_CAT_NO_IMG:
			return "CAPTAINSPEECH" + id;
		case Tutorial.SpeechCatType.FUNASSYI:
			return "FUNASSYISPEECH" + id;
		case Tutorial.SpeechCatType.TAILOR:
			return "TAILORSPEECH" + id;
		case Tutorial.SpeechCatType.GACHAPIN:
			return "GACHAPINSPEECH" + id;
		case Tutorial.SpeechCatType.MUKKU:
			return "MUKKUSPEECH" + id;
		default:
			Debug.Log("Unknown speaker type.");
			return string.Empty;
		}
	}

	protected IEnumerator _SpeechInternal(GameObject prefab, TutorialController.SpeechCallBack onCompleted, string key, float delay, bool enableBg, bool waitAnotherDialogClose)
	{
		if (waitAnotherDialogClose)
		{
			yield return StartCoroutine(_WaitCloseDialog());
		}
		if (enableBg)
		{
			line.Controller.m_BgBlack.SetOpenAnima();
		}
		line.Controller.SetSpeech(prefab, onCompleted, key, delay, string.Empty, string.Empty, string.Empty);
	}

	private void _UpdateMoveObject()
	{
		AssistButtons sInstance = AssistButtons.sInstance;
		if (sInstance == null)
		{
			return;
		}
		ObjectManager targetObject = sInstance.TargetObject;
		if (!(targetObject == null))
		{
			Vector3 position = targetObject.transform.position;
			if (position != beforeObjectPosition)
			{
				OnMoveTargetObject(targetObject);
			}
			beforeObjectPosition = position;
		}
	}

	private void _UpdateAbortCheck()
	{
		if (IsAbort())
		{
			StopAllCoroutines();
			QuitTutorial();
		}
	}

	protected bool Running()
	{
		return CurrentState == State.RUNNING;
	}

	protected virtual void Update()
	{
		if (Running())
		{
			_UpdateMoveObject();
			_UpdateShopItemArrow();
			_UpdateAbortCheck();
			_UpdateAdvertise();
		}
	}

	private void _DestroyDialog()
	{
		if (!(dialogObject == null))
		{
			UnityEngine.Object.Destroy(dialogObject);
			dialogObject = null;
		}
	}

	public override void OnCloseButtonOnPanel()
	{
		_DestroyDialog();
		if (openedDialog)
		{
			openedDialog = false;
			NextTutorial(0.5f);
		}
	}

	protected void OpenDialog(string title, string text, GameObject obj, string anime = "", bool waitAnotherDialog = true)
	{
		string item = title + text;
		if (alreadyDialog.Contains(item))
		{
			NextTutorial();
			return;
		}
		alreadyDialog.Add(item);
		StartCoroutine(_OpenDialogInternal(title, text, obj, anime, waitAnotherDialog));
	}

	private IEnumerator _WaitCloseDialog()
	{
		float unvisible = 0f;
		float limit = 0.1f;
		lockingDialog = true;
		while (_IsLocked())
		{
			yield return new WaitForSeconds(0f);
		}
		lockingDialog = false;
		_Lock();
		while (unvisible < limit)
		{
			unvisible = ((!Singleton<DialogManager>.I.IsShowingDialog() && !SpeechManager.m_SpeechingFlag && !UIController.IsParticleEmitting() && !GameCamera.IsMoved() && !UIController.IsPopupOpened() && !TouchController.sInstance.Holds && !TutorialLine.StopTutorialByNews) ? (unvisible + Time.deltaTime) : 0f);
			yield return new WaitForSeconds(0f);
		}
	}

	private IEnumerator _OpenDialogInternal(string title, string text, GameObject obj, string anime, bool waitAnotherDialog)
	{
		if (waitAnotherDialog)
		{
			yield return StartCoroutine(_WaitCloseDialog());
		}
		line.Controller.SetDialog(title, text);
		openedDialog = true;
		if (obj != null)
		{
			Transform parent = line.Controller.m_BgPaper.transform;
			dialogObject = UnityEngine.Object.Instantiate(obj);
			Vector3 localPosition = dialogObject.transform.position;
			dialogObject.transform.parent = parent;
			dialogObject.transform.localPosition = localPosition;
			dialogObject.transform.localScale = Vector3.one;
		}
		playAnimeOnFinishBGOpen = anime;
	}

	public override void OnFinishBGOpen()
	{
		if (!lockingDialog && playAnimeOnFinishBGOpen != null)
		{
			if (playAnimeOnFinishBGOpen != string.Empty)
			{
				dialogObject.transform.localScale = Vector3.one;
				TutorialAnimeBase component = dialogObject.GetComponent<TutorialAnimeBase>();
				component.Play(this, playAnimeOnFinishBGOpen);
			}
			else
			{
				TutorialController.ActiveCloseButton();
			}
		}
	}

	protected void ActiveArrowOnPopupItemAndWait(Tutorial.PopupType type, string itemName)
	{
		Transform advertiseTarget = line.ActiveArrowOnPopupItem(type, itemName);
		waitTapPopupItem = itemName;
		SetAdvertiseTarget(advertiseTarget);
	}

	protected void ActiveArrowOnPlayerShopItemAndWait(string itemName)
	{
		Transform parent = TutorialUtility.GetShopOrderItem().parent;
		Vector3 pos = new Vector3(0f, 60f, -2f);
		line.ActiveUIArrow(pos, parent);
		SetAdvertiseTarget(parent);
		waitTapPopupItem = itemName;
	}

	public override void OnPopUpClose(Tutorial.PopupType type)
	{
		if (waitTapPopupItem != string.Empty)
		{
			waitTapPopupItem = string.Empty;
			PrevTutorial();
		}
		if (waitButtonType != Tutorial.ButtonType.NONE)
		{
			waitButtonType = Tutorial.ButtonType.NONE;
			PrevTutorial();
		}
	}

	public override void OnPopUpOpen(Tutorial.PopupType type, string name)
	{
		if (waitPopupType == type && (waitPopupTypeTarget == null || waitPopupTypeTarget == name))
		{
			waitPopupType = Tutorial.PopupType.NONE;
			NextTutorial();
		}
	}

	public override void OnTapPopupItem(string itemName)
	{
		if (waitTapPopupItem == itemName)
		{
			NextTutorial();
			waitTapPopupItem = string.Empty;
		}
	}

	public override void OnTapOrderChara()
	{
		if (waitTapToShop)
		{
			waitTapToShop = false;
			NextTutorial();
		}
	}

	protected void WaitBuildCompletion(Tutorial.BuildingType type)
	{
		waitBuildingType = type;
	}

	public override void OnBuildCompletion(Tutorial.BuildingType type)
	{
		if (type == waitBuildingType)
		{
			NextTutorial();
		}
	}

	public override void OnTapButton(Tutorial.ButtonType type)
	{
		if (waitButtonType == type)
		{
			waitButtonType = Tutorial.ButtonType.NONE;
			NextTutorial();
		}
		else if (waitButtonType != Tutorial.ButtonType.NONE)
		{
			PrevTutorial();
		}
	}

	protected void ActiveArrowAndWaitTapButton(Tutorial.ButtonType type)
	{
		waitButtonType = type;
		if (type == Tutorial.ButtonType.FACILITY_COOK)
		{
			line.ActiveArrowOnFacilityPopupCookButton();
		}
	}

	protected void WaitTapExtend(int id)
	{
		waitExtendFieldId = id;
	}

	public override void OnTapExtendField(ExtendFieldManager extends)
	{
		if (waitExtendFieldId == extends.m_SignboardId)
		{
			NextTutorial();
		}
	}

	protected void WaitGetItem(ItemList item)
	{
		waitGetItem = item;
	}

	public override void OnGetItem(ItemList type, int count)
	{
		if (type == waitGetItem)
		{
			NextTutorial();
		}
	}

	public void WaitFinishOpenDialog(string name)
	{
		waitFinishOpenDialog = name;
	}

	public override void OnFinishOpenDialog(string name)
	{
		if (name == waitFinishOpenDialog)
		{
			NextTutorial();
		}
	}

	protected void WaitPurchaseObject(string name)
	{
		waitPurchaseObject = name;
	}

	protected void WaitPurchaseObjectIfEndForceDisposition(string name)
	{
		if (ForceDispositionManager.IsEnded)
		{
			WaitPurchaseObject(name);
		}
		else
		{
			NextTutorial();
		}
	}

	public override void OnPurchaseObject(ObjectManager obj)
	{
		if (obj.name == waitPurchaseObject)
		{
			NextTutorial();
		}
	}

	protected void SetAdvertiseTarget(Transform target)
	{
		if (adverticeScaleTarget == target)
		{
			return;
		}
		ResetAdvertise();
		if (line.Controller.m_AdvertiseLimitLevel > PlayerController.GetDummyLevel() && !(target == null) && !FriendIslandController.In())
		{
			adverticeScaleTarget = target;
			if (target == line.GetUIArrow().arrow.transform.parent)
			{
				adverticeTutorialArrow = line.GetUIArrow().arrow.transform;
			}
			else if (target == line.GetGameArrow().arrow.transform.parent)
			{
				adverticeTutorialArrow = line.GetGameArrow().arrow.transform;
			}
			if (adverticeTutorialArrow != null)
			{
				advertiseTutorialArrowOffset = adverticeTutorialArrow.localPosition;
			}
			float num = 1f;
			exSprite[] componentsInChildren = target.GetComponentsInChildren<exSprite>(true);
			foreach (exSprite exSprite2 in componentsInChildren)
			{
				num = Mathf.Max(Mathf.Max(exSprite2.width, exSprite2.height), num);
			}
			maxAdvertiseScale = (num + line.Controller.m_AdvertiseZoomPixel) / num;
			advertiseBeginScale = target.localScale;
			advertiseTimer = 0f;
		}
	}

	protected void ResetAdvertise()
	{
		if (!(adverticeScaleTarget == null))
		{
			adverticeScaleTarget.localScale = advertiseBeginScale;
			if (adverticeTutorialArrow != null)
			{
				adverticeTutorialArrow.localScale = Vector3.one;
			}
			adverticeScaleTarget = null;
			adverticeTutorialArrow = null;
			adverticeScale = 1f;
			maxAdvertiseScale = 1f;
		}
	}

	public override void OnStartEffect()
	{
		base.OnStartEffect();
		TutorialArrowObject.Show = false;
	}

	public override void OnStopEffect()
	{
		base.OnStopEffect();
		TutorialArrowObject.Show = true;
	}

	private void _UpdateAdvertise()
	{
		if (adverticeScaleTarget == null)
		{
			return;
		}
		if (TutorialArrowObject.Show)
		{
			float advertiseZoomInterval = line.Controller.m_AdvertiseZoomInterval;
			float advertiseZoomTime = line.Controller.m_AdvertiseZoomTime;
			float num = advertiseZoomInterval + advertiseZoomTime;
			if (num != 0f)
			{
				advertiseTimer = (advertiseTimer + Time.deltaTime) % num;
				if (advertiseTimer < advertiseZoomInterval)
				{
					adverticeScale = 1f;
				}
				else
				{
					float num2 = (advertiseTimer - advertiseZoomInterval) / advertiseZoomTime;
					num2 = num2 * 2f % 1f;
					num2 = ((!(num2 < 0.5f)) ? (2f - num2 - num2) : (num2 + num2));
					adverticeScale = Tween.easeOutCubic(1f, maxAdvertiseScale, num2);
				}
				adverticeScaleTarget.localScale = adverticeScale * advertiseBeginScale;
				if (adverticeTutorialArrow != null)
				{
					_SetAdvertiseInverse(adverticeTutorialArrow, advertiseTutorialArrowOffset);
				}
			}
		}
		else
		{
			adverticeScaleTarget.localScale = advertiseBeginScale;
			if (adverticeTutorialArrow != null)
			{
				adverticeTutorialArrow.localScale = Vector3.one;
			}
		}
	}

	private void _SetAdvertiseInverse(Transform trans, Vector3 offset)
	{
		trans.localScale = Vector3.one / adverticeScale;
		trans.localPosition = offset / adverticeScale;
	}

	public override void OnOrderShopFinishOpen(OrderShopCharaManager cat)
	{
		if (waitOrderShopOpened)
		{
			waitOrderShopOpened = false;
			NextTutorial(0.5f);
		}
	}

	protected void WaitOrderShopOpened()
	{
		waitOrderShopOpened = true;
	}

	public override void OnClearOrder(OrderShopCharaManager cat)
	{
		if (waitClearOrder)
		{
			waitClearOrder = false;
			NextTutorial(1f);
		}
		if (waitTapPopupItem != string.Empty)
		{
			waitTapPopupItem = string.Empty;
			PrevTutorial();
		}
	}

	public override void OnCancelOrder(OrderShopCharaManager cat)
	{
	}

	protected void WaitClearOrder()
	{
		waitClearOrder = true;
	}

	public override void OnCloseShopOrderDialog()
	{
		if (waitClearOrder)
		{
			waitClearOrder = false;
			PrevTutorial();
		}
		if (waitTapPopupItem != string.Empty)
		{
			waitTapPopupItem = string.Empty;
			PrevTutorial();
		}
	}

	public override void OnTutorialQuit()
	{
		if (cameraTracking)
		{
			StopCameraTracking();
		}
	}

	protected void StartCameraTracking(Transform target, Vector2 offset, bool highSpeed = false)
	{
		cameraTracking = true;
		StartCoroutine(_StartCameraTracking(target, offset, highSpeed));
	}

	private IEnumerator _StartCameraTracking(Transform target, Vector2 offset, bool highSpeed = false)
	{
		if (cameraTracking)
		{
			while (UIController.IsParticleEmitting())
			{
				yield return null;
			}
			if (highSpeed)
			{
				GameCamera.StartTrackingHighSpeed(target, offset);
			}
			else
			{
				GameCamera.StartTracking(target, offset);
			}
		}
	}

	protected void StopCameraTracking()
	{
		if (cameraTracking)
		{
			cameraTracking = false;
			GameCamera.StopTracking();
		}
	}

	protected void MoveCamera(Vector3 pos, float cameraSize = -1f)
	{
		StartCoroutine(_MoveCamera(pos, cameraSize));
	}

	protected IEnumerator _MoveCamera(Vector3 pos, float cameraSize)
	{
		while (UIController.IsParticleEmitting())
		{
			yield return null;
		}
		UIController.AllPopUpClose();
		line.Controller.SetMoveCamera(pos, cameraSize);
	}

	public void MoveCameraOnCatHouse()
	{
		Vector3 position = line.Controller.m_CatHouse.transform.position;
		MoveCamera(position + new Vector3(0f, 3.5f, 0f), 8f);
	}

	public void MoveCameraOnField(int mapId, float cameraSize = -1f)
	{
		Vector3 pos = MapController.m_MapGrid[mapId].m_MapPoint + Vector3.up;
		MoveCamera(pos, cameraSize);
	}

	protected bool IsShopOpend()
	{
		return ShopLevelController.GetShopLevel() >= 0;
	}
}
