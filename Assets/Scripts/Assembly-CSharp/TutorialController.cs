using System;
using System.Collections.Generic;
using UnityEngine;

public class TutorialController : MonoBehaviour
{
	public delegate void SpeechCallBack(GameObject obj);

	public static TutorialController sInstance;

	public Camera m_UICamera;

	public Transform m_TutoGhostHandParent;

	public exSprite m_TutoGhostHand;

	public exSprite m_CloseButton;

	public exSpriteBorder m_BgPaper;

	public TutorialBlackBackGround m_BgBlack;

	public GameObject m_ShopButton;

	public GameObject m_CatHouse;

	public GameObject m_OrderLineButton;

	public TextMeshHelper m_TutoDialogTitle;

	public TextMeshHelper m_TutoDialogComment;

	public GameObject m_LikeButton;

	public GameObject m_FriendButton;

	private string m_OpenAnimation = "OpenDialog";

	private string m_CloseAnimation = "CloseDialog";

	private bool m_MoveCameraFlag;

	private float m_MoveCameraDeltaTime;

	private float m_Coefficient;

	private float m_DefCoefficient = 1f;

	private Vector3 m_GameCameraNowPosition;

	private Vector3 m_GameCameraFromPosition;

	private Vector3 m_GameCameraToPosition;

	private float m_GameCameraFromSize;

	private float m_GameCameraToSize;

	private GameObject m_TargetArrowPrefab;

	private GameObject m_RecommendButton;

	private GameObject m_ConnectButton;

	private GameObject m_FavoriteButton;

	private GameObject m_FireworksIcon;

	private GameObject m_FireworksBuyButton;

	private bool m_VisitorRunningFlag;

	private bool m_MoveToVisiterSetPointFlag;

	public GameObject m_VisitorCat;

	public GameObject m_SpeechCat;

	public GameObject m_SpeechNoBgCat;

	public GameObject m_SpeechAkindoCat;

	public GameObject m_SpeechVisitorCat;

	public GameObject m_SpeechSailorCat;

	public GameObject m_SpeechSailorCatNoImg;

	public GameObject m_SpeechFunassyi;

	public GameObject m_SpeechTailor;

	public GameObject m_SpeechGachapin;

	public GameObject m_SpeechMukku;

	public GameObject m_animeCutPrefab;

	public GameObject m_animeSeedPrefab;

	public GameObject m_animeSeed2Prefab;

	public GameObject m_animeFeedstuffPrefab;

	public GameObject m_animeBeekeepingPrefab;

	public GameObject m_animeOrderPrefab;

	public GameObject m_animeBananaPrefab;

	public GameObject m_animeAddDecoPartsPrefab;

	public GameObject m_animeHowToFishingPrefab;

	public GameObject m_animeFightFishPrefab;

	public GameObject m_animeEquipRodPrefab;

	public GameObject m_animeHowToGoddessPrefab;

	public GameObject m_animeMeteorite;

	public GameObject m_animeHowToButterflyPrefab;

	public GameObject m_animeLongTapNyankoPrefab;

	public GameObject m_twiceCropPrefab;

	public GameObject m_feedstuff2Prefab;

	public GameObject m_bee2Prefab;

	public GameObject m_bakeryPrefab;

	public GameObject m_orderFormPrefab;

	public GameObject m_FireworksPrefab;

	public GameObject m_FlowerBedPrefab;

	public int m_AdvertiseLimitLevel = 5;

	public float m_AdvertiseZoomTime = 1f;

	public float m_AdvertiseZoomInterval = 1f;

	public float m_AdvertiseZoomPixel = 10f;

	public int m_ShopScrollLvMax = 8;

	public Material m_HanabiTutorialMaterial;

	public Material m_QueTutorialMaterial;

	public Material m_HachimtsuKanseiMaterial;

	public Material m_KakouMaterial;

	public Material m_TamagoKanseiMaterial;

	public Material m_Tutorial_RodStatus1Material;

	public Material m_Tutorial_RodStatus2Material;

	private List<TutorialLine> m_tutorialLines = new List<TutorialLine>();

	public bool UnlockedOpenPlayerShop;

	public static bool ButtonFlag1;

	public static bool ButtonFlag2;

	public static bool IsEnded()
	{
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			if (!tutorialLine.IsEnded())
			{
				return false;
			}
		}
		return true;
	}

	private void Awake()
	{
		sInstance = this;
		m_BgPaper.gameObject.SetActive(false);
		string[] array = new string[2] { "TitleBg", "CommentText" };
		foreach (Transform item in m_BgPaper.gameObject.transform)
		{
			GameObject gameObject = item.gameObject;
			string value = gameObject.name;
			if (Array.IndexOf(array, value) == -1)
			{
				gameObject.SetActive(false);
			}
		}
		if (Property.debugMenu)
		{
			base.gameObject.AddComponent<DebugMenu>();
		}
	}

	private System.Collections.IEnumerator Start()
	{
		while (!SaveDataManager.GetLoadFinishFlag()) yield return null;
		_TutorialStart();
	}

	private void _TutorialStart()
	{
		m_tutorialLines.AddRange(GetComponents<TutorialLine>());
		bool flag = false;
		List<TutorialLine> list = new List<TutorialLine>(m_tutorialLines);
		foreach (TutorialLine item in list)
		{
			if (FriendIslandController.In())
			{
				if (item.IsEnableInFriendIsland)
				{
					flag |= item.TutorialStart(this);
				}
			}
			else
			{
				flag |= item.TutorialStart(this);
			}
		}
		if (!flag && PlayerController.GetLevel() <= 2)
		{
			ButtonFlag1 = true;
			m_ShopButton.SetActive(false);
		}
		if (!IsTutorialEnd("UnlockOrderFormButton"))
		{
			ButtonFlag2 = true;
			m_OrderLineButton.SetActive(false);
		}
		Singleton<ShipController>.I.SetEnableShip(false);
	}

	private void Update()
	{
		if (m_MoveCameraFlag)
		{
			m_MoveCameraDeltaTime += Time.deltaTime * m_Coefficient;
			if (m_MoveCameraDeltaTime >= 1f)
			{
				m_MoveCameraDeltaTime = 1f;
			}
			MoveCamera();
			if (m_MoveCameraDeltaTime == 1f)
			{
				m_MoveCameraFlag = false;
				m_MoveCameraDeltaTime = 0f;
			}
			if (TouchController.m_TouchableFlag && TouchController.GetTouchingFlag())
			{
				m_MoveCameraFlag = false;
				m_MoveCameraDeltaTime = 0f;
			}
		}
		TutorialArrowObject.ShowOnShopButton = !Singleton<DialogManager>.I.IsShowingDialog() && !ProcessingFacilityUI2.isActive();
	}

	private void MoveCamera()
	{
		TouchController.sInstance.m_GameCamera.transform.position = Vector3.Lerp(m_GameCameraFromPosition, m_GameCameraToPosition, m_MoveCameraDeltaTime);
		TouchController.sInstance.m_GameCamera.orthographicSize = Mathf.Lerp(m_GameCameraFromSize, m_GameCameraToSize, m_MoveCameraDeltaTime);
		TouchController.sInstance.m_TouchAssistCamera.orthographicSize = TouchController.sInstance.m_GameCamera.orthographicSize;
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
		{
			DialogBase component = m_BgPaper.GetComponent<DialogBase>();
			if (component != null)
			{
				component.PlayCloseAnimation(m_CloseAnimation);
			}
			m_BgBlack.SetCloseAnima();
			{
				foreach (TutorialLine tutorialLine in m_tutorialLines)
				{
					TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
					if (currentTutorial != null)
					{
						currentTutorial.OnCloseButtonOnPanel();
					}
				}
				break;
			}
		}
		}
	}

	public void ActiveShopButton()
	{
		m_ShopButton.SetActive(true);
	}

	public bool IsActivedShopButton()
	{
		return m_ShopButton.activeSelf;
	}

	public void ActiveOrderLineButton()
	{
		m_OrderLineButton.SetActive(true);
	}

	public void SetMoveCamera(Vector3 position, float cameraSize = -1f)
	{
		UIController.AllPopUpClose();
		SetMoveCameraWithCoefficient(position, m_DefCoefficient, cameraSize);
	}

	public void SetMoveCameraWithCoefficient(Vector3 position, float coefficient, float cameraSize = -1f)
	{
		Camera gameCamera = TouchController.sInstance.m_GameCamera;
		m_GameCameraNowPosition = gameCamera.transform.position;
		m_GameCameraFromPosition = m_GameCameraNowPosition;
		position.z = m_GameCameraNowPosition.z;
		m_GameCameraFromSize = (m_GameCameraToSize = gameCamera.orthographicSize);
		m_GameCameraToPosition = position;
		m_Coefficient = coefficient;
		m_MoveCameraFlag = true;
	}

	public void SetSpeech(GameObject prefab, SpeechCallBack callback, string SpeechId, float delay = 0f, string key0 = "", string key1 = "", string key2 = "")
	{
		Vector3 localPosition = base.transform.localPosition;
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		gameObject.transform.localPosition = new Vector3(localPosition.x, localPosition.y, localPosition.z - 1f);
		gameObject.GetComponent<SpeechManager>().SetParam(callback, SpeechId, m_UICamera, delay, key0, key1, key2);
	}

	public void DeactiveGhostHand()
	{
		m_TutoGhostHandParent.gameObject.SetActive(false);
		m_TutoGhostHand.gameObject.SetActive(false);
	}

	public void ActiveGhostHand(Vector3 pos, string animation_name)
	{
		m_TutoGhostHandParent.transform.position = pos;
		m_TutoGhostHandParent.gameObject.SetActive(true);
		m_TutoGhostHand.gameObject.SetActive(true);
		m_TutoGhostHand.GetComponent<Animation>().Play(animation_name);
	}

	public void SetDialog(string title, string text)
	{
		m_BgBlack.SetOpenAnima();
		m_BgPaper.gameObject.SetActive(true);
		m_TutoDialogTitle.SetTextByKeyString(title, true, string.Empty);
		m_TutoDialogComment.SetTextByKeyString(text, true, string.Empty);
		DialogBase component = m_BgPaper.GetComponent<DialogBase>();
		if (component != null)
		{
			component.PlayOpenAnimation(m_OpenAnimation, component);
		}
	}

	public static void ActiveCloseButton()
	{
		if (!(sInstance == null))
		{
			GameObject gameObject = sInstance.m_CloseButton.gameObject;
			gameObject.SetActive(true);
			gameObject.GetComponent<Animation>().Play("NextBtnAnimation");
		}
	}

	public static bool IsTutorialEnd(string tutorialName)
	{
		if (sInstance == null)
		{
			return true;
		}
		bool flag = true;
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			flag &= tutorialLine.IsTutorialEnd(tutorialName);
		}
		return flag;
	}

	public static void QuitTutorialLine(TutorialLine line)
	{
		if (!(sInstance == null))
		{
			sInstance.m_tutorialLines.Remove(line);
		}
	}

	public static void OnOpenShopDialog()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnOpenShopDialog();
			}
		}
	}

	public static void OnCloseShopDialog()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnCloseShopDialog();
			}
		}
	}

	public static void OnOpenShopTab(ShopType type)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnOpenShopTab(type);
			}
		}
	}

	public static void OnShopButtonReleased(string buttonName, string name, bool purchase)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnShopButtonReleased(buttonName, name, purchase);
			}
		}
	}

	public static void OnAssistButtonCancel(ObjectManager target)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnAssistButtonCancel(target);
			}
		}
	}

	public static void OnAssistButtonDecide(ObjectManager target)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnAssistButtonDecide(target);
			}
		}
	}

	public static void OnLevelUp()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			tutorialLine.OnLevelUp();
		}
	}

	public static void OnFinishBGOpen()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnFinishBGOpen();
			}
		}
	}

	public static void OnHarvest(FieldManager field)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnHarvest(field);
			}
		}
	}

	public static void OnTapField(FieldManager field)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnTapField(field);
			}
		}
	}

	public static void OnPopUpOpen(Tutorial.PopupType type, string name)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnPopUpOpen(type, name);
			}
		}
	}

	public static void OnPopUpClose(Tutorial.PopupType type)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnPopUpClose(type);
			}
		}
	}

	public static void OnSeed(FieldManager field, ItemList item)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnSeed(field, item);
			}
		}
	}

	public static void OnTapPopupItem(string name)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnTapPopupItem(name);
			}
		}
	}

	public static void OnOpenPlayerShop()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnOpenPlayerShop();
			}
		}
	}

	public static void OnPreOpenPlayerShop()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnPreOpenPlayerShop();
			}
		}
	}

	public static void OnTapOrderChara()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnTapOrderChara();
			}
		}
	}

	public static void OnClearOrder(OrderShopCharaManager orderCat)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnClearOrder(orderCat);
			}
		}
	}

	public static void OnCancelOrder(OrderShopCharaManager orderCat)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnCancelOrder(orderCat);
			}
		}
	}

	public static void OnCloseShopOrderDialog()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnCloseShopOrderDialog();
			}
		}
	}

	public static void OnGrowth(AnimalManager animal)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnGrowth(animal);
			}
		}
	}

	public static void OnGrowth(TreeManager tree)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnGrowth(tree);
			}
		}
	}

	public static void OnFeed(AnimalManager animal)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnFeed(animal);
			}
		}
	}

	public static void OnCompletionItem(ItemList item)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnCompletionItem(item);
			}
		}
	}

	public static void OnBuildCompletion(Tutorial.BuildingType type)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnBuildCompletion(type);
			}
		}
	}

	public static void OnTapButton(Tutorial.ButtonType type)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnTapButton(type);
			}
		}
	}

	public static void OnOrderShopFinishOpen(OrderShopCharaManager cat)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnOrderShopFinishOpen(cat);
			}
		}
	}

	public static void OnFruitCut(ItemList item)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnFruitCut(item);
			}
		}
	}

	public static void OnTreeGrowStart(TreeManager tree)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnTreeGrowStart(tree);
			}
		}
	}

	public static void OnTapExtendField(ExtendFieldManager extend)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnTapExtendField(extend);
			}
		}
	}

	public static void OnGetItem(ItemList itemType, int count)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnGetItem(itemType, count);
			}
		}
	}

	public static void OnGoCat(string type)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnGoCat(type);
			}
		}
	}

	public static void OnFinishOpenDialog(string name)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnFinishOpenDialog(name);
			}
		}
	}

	public static void OnPurchaseNewCat(Character chara)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnPurchaseNewCat(chara);
			}
		}
	}

	public static void OnPurchaseObject(ObjectManager obj)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnPurchaseObject(obj);
			}
		}
	}

	public static void OnPushOkRubyDialog()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnPushOkRubyDialog();
			}
		}
	}

	public static void OnStartEffect()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnStartEffect();
			}
		}
	}

	public static void OnStopEffect()
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnStopEffect();
			}
		}
	}

	public static void OnOpenObjectMoveAssist(GameObject obj)
	{
		if (sInstance == null)
		{
			return;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			TutorialBase currentTutorial = tutorialLine.CurrentTutorial;
			if (currentTutorial != null && currentTutorial.CurrentState == TutorialBase.State.RUNNING)
			{
				currentTutorial.OnOpenObjectMoveAssist(obj);
			}
		}
	}

	public static void CatByebye()
	{
		TutorialSaveManager.SetCatByebye();
	}

	public static bool PlayingOrderTutorial()
	{
		if (IsTutorialEnd("Order") && IsTutorialEnd("ExtendsOrder"))
		{
			return false;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			Tutorial_Order tutorial_Order = tutorialLine.CurrentTutorial as Tutorial_Order;
			if (tutorial_Order != null)
			{
				return tutorial_Order.Progress <= 8;
			}
			Tutorial_ExtendsOrder tutorial_ExtendsOrder = tutorialLine.CurrentTutorial as Tutorial_ExtendsOrder;
			if (tutorial_ExtendsOrder != null)
			{
				return tutorial_ExtendsOrder.Progress == 1;
			}
		}
		return false;
	}

	public static T GetTutorial<T>() where T : class
	{
		if (sInstance == null)
		{
			return (T)null;
		}
		foreach (TutorialLine tutorialLine in sInstance.m_tutorialLines)
		{
			T val = tutorialLine.CurrentTutorial as T;
			if (val != null)
			{
				return val;
			}
		}
		return (T)null;
	}

	public void UpdateResource(string str)
	{
		if (str == "Feedstuff")
		{
			m_TamagoKanseiMaterial.mainTexture = Resources.Load<Texture>("Tutorial/Tutorial_tamagoKansei");
		}
		if (str == "Bee")
		{
			m_HachimtsuKanseiMaterial.mainTexture = Resources.Load<Texture>("Tutorial/Tutorial_hachimtsuKansei");
		}
		if (str == "CreateBread")
		{
			m_KakouMaterial.mainTexture = Resources.Load<Texture>("Tutorial/Tutorial_kakou");
		}
		if (str == "OrderForm")
		{
			m_QueTutorialMaterial.mainTexture = Resources.Load<Texture>("Tutorial/queTutorial");
		}
		if (str == "SuggestDecoration")
		{
			m_HanabiTutorialMaterial.mainTexture = Resources.Load<Texture>("Tutorial/HanabiTutorial");
		}
	}

	public GameObject GetRecommendButton()
	{
		if (m_RecommendButton == null)
		{
			GameObject gameObject = UIController._GetDialog("DialogMoveFriendIsland");
			if (gameObject != null)
			{
				m_RecommendButton = gameObject.transform.Find("CenterTopAnchor/Title/Buttons/RecommendButton").gameObject;
			}
		}
		return m_RecommendButton;
	}

	public GameObject GetConnectButton()
	{
		if (m_ConnectButton == null)
		{
			GameObject gameObject = UIController._GetDialog("DialogMoveFriendIsland");
			if (gameObject != null)
			{
				m_ConnectButton = gameObject.transform.Find("LeftBottomAnchor/ConnectButton").gameObject;
			}
		}
		return m_ConnectButton;
	}
}
