using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UIController : MonoBehaviour
{
	[Serializable]
	public class BadgeContainer
	{
		public exSprite badge;

		public TextMeshHelper text;
	}

	public enum BadgeType
	{
		NORMAL = 0,
		FISHING = 1,
		SNOOPY = 2,
		FUNASSYI = 3,
		PKIDS = 4
	}

	public static UIController sInstance;

	private static readonly Vector3 INITIAL_ITEM_POS = new Vector3(40f, -30f, -10f);

	public static readonly float m_ColSpan = -180f;

	public static readonly float m_RowSpan = 190f;

	public Camera m_UICamera;

	public GameObject m_ExperienceNum;

	public exSpriteBorder m_ExperienceMeter;

	public exSpriteBorder m_CatCountBg;

	public TextMeshHelper Level;

	public TextMeshHelper Experience;

	public TextMeshHelper ExperienceNow;

	public TextMeshHelper CatCount;

	public TextMeshHelper MoneyCount;

	public TextMeshHelper RubyCount;

	public GameObject m_HarvestPopUp;

	public GameObject m_FlowerBedPopUp;

	public GameObject m_ExplorerPopUp;

	public GameObject m_FisheryPopUp;

	public GameObject m_FisheryResultPopUp;

	public GameObject m_AnimalPopUp;

	public GameObject m_TreePopUp;

	public GameObject m_AXPopUp;

	public GameObject m_PickaxPopUp;

	public GrowMeter m_GrowMeter;

	private UINamePlate m_NamePlate;

	public GameObject m_OrderBoardUI;

	public GameObject m_ExperienceGauge;

	public GameObject m_CoinIcon;

	public GameObject m_RubyIcon;

	public GameObject m_ShopIcon;

	public GameObject m_PresentIcon;

	public GameObject m_OrderLineButton;

	public exSpriteBorder m_EventCurrency;

	public exSprite m_EventCurrencyIcon;

	[SerializeField]
	private ScreenShotAction m_ScreenShotIcon;

	[SerializeField]
	private List<GameObject> m_DialogList;

	[SerializeField]
	private static List<GameObject> m_DialogListInternal = new List<GameObject>();

	public static bool m_MoveCameraFlag;

	private static float m_CameraDeltaTime;

	private static float m_AddTime;

	private static Vector3 m_CameraStartPos;

	private static Vector3 m_CameraGoalPos;

	private static GameObject m_SelectedObj;

	private static GameObject m_OpenPopup;

	private float m_OneSecTimer;

	public GameObject m_ShutterParent;

	public GameObject m_Shutter;

	public Transform m_ShutterIcon;

	private bool m_HarvestFlag;

	public AssistButtons m_ObjectMoveAssistButtons;

	[SerializeField]
	public BadgeContainer[] m_ShopBadges;

	private Dictionary<string, Vector3> m_CropsPositionList = new Dictionary<string, Vector3>();

	public Transform m_Crackers;

	public Transform m_FisheryCrackers;

	public GameObject m_ColorfulStarParticle;

	public GameObject m_MoveFriendIslandButton;

	public List<GameObject> m_FriendIslandUIs = new List<GameObject>();

	public GameObject m_NetworkConnectPanel;

	public GameObject m_FavoriteButton;

	public GameObject m_LikeButton;

	public GameObject m_LikeCount;

	public GameObject m_LikeEffect;

	public GameObject m_SailorSpeechYesNo;

	public GameObject m_FriendAddress;

	private List<GameObject> m_DefaultUIPrefabs;

	private static bool m_bAlreadyLike;

	private static bool m_bAlreadyFriend;

	private ProcessingFacilityUI2 m_ProcessingFacilityUI;

	public static bool m_CanInviteFlag;

	public static bool m_HasPresent;

	public GameObject m_FriendButton;

	public GameObject m_FbButton;

	private Queue<ItemList> m_NewFlowerQueue = new Queue<ItemList>();

	private Queue<int> m_FlowerPointEventQueue = new Queue<int>();

	private Queue<int> m_ExplorerPointEventQueue = new Queue<int>();

	private Vector3 BADGE_POSITION_HIGH = new Vector3(-220f, 55f, -1f);

	private Vector3 BADGE_POSITION_LOW = new Vector3(-220f, -30f, -1f);

	private Vector3 ClackerDefaultPosition = new Vector3(0f, -40f, -110f);

	private Vector3 FisheryClackerDefaultPosition = new Vector3(0f, -40f, 5f);

	private List<Popup> popupList = new List<Popup>();

	public UINamePlate NamePlate
	{
		get
		{
			if (m_NamePlate == null)
			{
				UnityEngine.Object original = Resources.Load("Prefabs/UINamePlate");
				GameObject gameObject = UnityEngine.Object.Instantiate(original) as GameObject;
				m_NamePlate = gameObject.GetComponent<UINamePlate>();
				m_NamePlate.transform.parent = GameController.sInstance.m_UI.transform;
				m_NamePlate.transform.localPosition = Vector3.zero;
				m_NamePlate.transform.localScale = Vector3.one;
				m_NamePlate.name = "UINamePlate";
			}
			return m_NamePlate;
		}
	}

	public static List<GameObject> DialogList
	{
		get
		{
			int num = 0;
			while (num < m_DialogListInternal.Count)
			{
				if (m_DialogListInternal[num] == null)
				{
					m_DialogListInternal.RemoveAt(num);
				}
				else
				{
					num++;
				}
			}
			return m_DialogListInternal;
		}
	}

	public static void AddDialog(GameObject obj)
	{
		m_DialogListInternal.Add(obj);
	}

	public static void ResetStaticValues()
	{
		m_MoveCameraFlag = false;
		m_CameraDeltaTime = 0f;
		m_AddTime = 0f;
		m_CameraStartPos = (m_CameraGoalPos = Vector3.zero);
		m_SelectedObj = null;
		m_OpenPopup = null;
	}

	private void Awake()
	{
		sInstance = this;
		// This scene originally bound the counter to the RUBYOFFLINE status.
		// Detach it before TextMeshHelper.Start can replace the loaded balance.
		if (RubyCount != null) RubyCount.KeyString = string.Empty;
		m_DialogListInternal.AddRange(m_DialogList);
		GameObject gameObject = GameObject.Find("UI");
		foreach (GameObject dialog in DialogList)
		{
			if ((!(dialog.transform.parent != null) || !(dialog.transform.parent.name == "DialogInvite")) && dialog.transform.parent != gameObject.transform)
			{
				dialog.transform.parent = gameObject.transform;
			}
		}
	}

	private void Start()
	{
		if (FriendIslandController.In())
		{
			_SetFriendIslandUI();
		}
		else
		{
			_SetHomeIslandUI();
			SetEventCurrencyUI();
			UpdateActiveShareIcon();
		}
		if (m_FbButton != null) m_FbButton.SetActive(false);
		if (m_FriendButton != null) m_FriendButton.SetActive(false);
		if (m_MoveFriendIslandButton != null) m_MoveFriendIslandButton.SetActive(false);
		m_PresentIcon.SetActive(false);
	}

	private void _SetFriendIslandUI()
	{
		m_ShutterParent.gameObject.SetActive(false);
		m_ShopIcon.transform.parent.gameObject.SetActive(false);
		m_OrderLineButton.SetActive(false);
		foreach (Transform item in m_ExperienceGauge.transform)
		{
			item.gameObject.SetActive(false);
		}
		m_ExperienceGauge.GetComponent<Renderer>().enabled = false;
		m_ExperienceGauge.transform.Find("Experience").gameObject.SetActive(true);
		m_ExperienceGauge.transform.Find("FriendIslandBG").gameObject.SetActive(true);
		if (Property.LanguageIndex == Property.LANGUAGES.EN)
		{
			exSpriteBorder component = m_ExperienceGauge.transform.Find("FriendIslandBG").GetComponent<exSpriteBorder>();
			if (component != null)
			{
				string friendIslandName = FriendIslandController.GetFriendIslandName();
				if (friendIslandName.Length > 10)
				{
					component.width = 517f + (float)(friendIslandName.Length - 10) * 44.6f;
				}
				else
				{
					component.width = 517f;
				}
			}
		}
		SetFriendIslandName();
		SetFriendIslandAddress();
		SetFriendIslandLike();
		EnableFriendIslandUI();
	}

	private void EnableFriendIslandUI()
	{
		foreach (GameObject friendIslandUI in m_FriendIslandUIs)
		{
			friendIslandUI.SetActive(true);
		}
		if (!(m_LikeButton == null))
		{
			m_LikeButton.SetActive(true);
			ChangeLikeMark(m_bAlreadyLike);
			if (!(m_FavoriteButton == null))
			{
				m_FavoriteButton.SetActive(true);
				ChangeFriendMark(m_bAlreadyFriend);
				m_FriendAddress.SetActive(false);
				m_RubyIcon.transform.parent.gameObject.SetActive(false);
				m_CoinIcon.transform.parent.gameObject.SetActive(false);
				DisableEventCurrencyUI();
				m_EventCurrency.gameObject.SetActive(false);
				m_PresentIcon.SetActive(false);
				ShowShareIcon(false);
			}
		}
	}

	private void SetFriendIslandName()
	{
		string friendIslandName = FriendIslandController.GetFriendIslandName();
		TextMeshHelper component = m_ExperienceGauge.transform.Find("FriendIslandBG/FriendName").GetComponent<TextMeshHelper>();
		component.SetText(friendIslandName);
	}

	private void SetFriendIslandAddress()
	{
		string friendIslandAddress = FriendIslandController.GetFriendIslandAddress();
		TextMeshHelper component = m_FriendAddress.GetComponent<TextMeshHelper>();
		component.SetText(friendIslandAddress);
	}

	private void SetFriendIslandLike()
	{
		FriendListDetailModel friendIslandDetail = FriendIslandController.FriendIslandDetail;
		if (friendIslandDetail != null)
		{
			string text = friendIslandDetail.likeCount.ToString();
			TextMeshHelper component = m_LikeCount.GetComponent<TextMeshHelper>();
			component.SetText(text);
			exSpriteBorder component2 = m_LikeButton.transform.Find("Bg").GetComponent<exSpriteBorder>();
			component2.width = 60f + (float)(text.Length - 1) * 30f;
		}
	}

	private void _SetHomeIslandUI()
	{
		DisableFriendIslandUI();
	}

	private void DisableFriendIslandUI()
	{
		foreach (GameObject friendIslandUI in m_FriendIslandUIs)
		{
			if (friendIslandUI != null && friendIslandUI.activeSelf)
			{
				friendIslandUI.SetActive(false);
			}
		}
		if (m_LikeButton != null)
		{
			m_LikeButton.SetActive(false);
		}
		if (m_FavoriteButton != null)
		{
			m_FavoriteButton.SetActive(false);
		}
		m_FriendAddress.SetActive(false);
		m_RubyIcon.transform.parent.gameObject.SetActive(true);
		m_CoinIcon.transform.parent.gameObject.SetActive(true);
		var addMoney = m_CoinIcon.transform.parent.Find("AddMoney");
		if (addMoney != null) addMoney.gameObject.SetActive(true);
		var addRuby = m_RubyIcon.transform.parent.Find("AddRuby");
		if (addRuby != null) addRuby.gameObject.SetActive(true);
		if (RubyCount != null) RubyCount.transform.localPosition = new Vector3(-3f, 14f, -5f);
		SetRuby(false);
		SetEventCurrencyUI();
	}

	private void Update()
	{
		m_OneSecTimer += Time.deltaTime;
		if (m_MoveCameraFlag)
		{
			MoveCamera();
		}
		if (1f <= m_OneSecTimer)
		{
			m_OneSecTimer = 0f;
			CheckNewFlowerQueue();
			CheckFlowerPointEventQueue();
			CheckExplorerPointEventQueue();
		}
	}

	public void OnLevelUp()
	{
		UpdateActiveShareIcon();
	}

	public static void SetLevel()
	{
		sInstance.Level.SetText(PlayerController.GetDummyLevel().ToString());
	}

	public static void SetExperience()
	{
		sInstance.ExperienceNow.SetText("<color='#50ffff'>" + PlayerController.GetDummyExperience() + "</color>");
		sInstance.Experience.SetText("/" + PlayerController.GetNextLevelExperience());
		sInstance.m_ExperienceNum.GetComponent<Animation>().Play("AddExperience");
		exSpriteBorder experienceMeter = sInstance.m_ExperienceMeter;
		experienceMeter.scale = new Vector2((float)PlayerController.GetDummyExperience() / (float)PlayerController.GetNextLevelExperience(), 1f);
	}

	public static void SetCatCount()
	{
		if (PlayerController.GetFreeCatCount() > 0)
		{
			sInstance.m_CatCountBg.color = Color.white;
			sInstance.CatCount.Color = new Color(0.7f, 0.51f, 0f);
		}
		else
		{
			sInstance.m_CatCountBg.color = new Color(0.95f, 0.35f, 0.2f);
			sInstance.CatCount.Color = Color.white;
		}
		sInstance.CatCount.SetText(PlayerController.GetFreeCatCount().ToString());
	}

	public static void SetMoney(bool sound = true)
	{
		MoneyCounterManager.sInstance.SetMoney(true);
		if (sound)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CoinEnter);
		}
	}

	public static void SetRuby(bool sound = true)
	{
		if (sInstance == null || sInstance.RubyCount == null || PlayerController.sInstance == null) return;
		sInstance.RubyCount.SetText(PlayerController.GetRuby().ToString());
		if (PlayerController.GetRuby() == -1)
		{
			sInstance.RubyCount.SetText("---");
		}
		if (sound)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.RubyEnter);
		}
	}

	public static void UpdateLastEventCurrency(int id)
	{
		if (EventCurrencyCounterManager.sInstance != null)
		{
			EventCurrencyCounterManager.sInstance.SetLastCurrencyCount(id);
		}
	}

	public static void SetEventCurrency(int id)
	{
		if (EventCurrencyCounterManager.sInstance != null)
		{
			EventCurrencyCounterManager.sInstance.SetEventCurrency(id, true);
		}
	}

	public static void SetItemCount(ItemList itemKind, bool farmItem)
	{
		if (farmItem)
		{
			TextMeshHelper component = sInstance.m_HarvestPopUp.transform.Find(itemKind.ToString() + "/Counter/Count").GetComponent<TextMeshHelper>();
			int itemCount = PlayerController.GetItemCount(itemKind);
			component.SetText(GetItemCountText(itemCount));
			exSpriteBorder component2 = sInstance.m_HarvestPopUp.transform.Find(itemKind.ToString() + "/Counter").GetComponent<exSpriteBorder>();
			component2.width = ((itemCount > 99) ? 90 : ((itemCount <= 999) ? 70 : 100));
		}
		else
		{
			TextMeshHelper component3 = sInstance.m_AnimalPopUp.transform.Find("Dialog/Counter/Count").GetComponent<TextMeshHelper>();
			int itemCount2 = PlayerController.GetItemCount(itemKind);
			component3.SetText(GetItemCountText(itemCount2));
		}
	}

	public static void SetHarvestItemCount(ItemList itemKind)
	{
		TextMeshHelper component = sInstance.m_HarvestPopUp.transform.Find(itemKind.ToString() + "/Counter/Count").GetComponent<TextMeshHelper>();
		int itemCount = PlayerController.GetItemCount(itemKind);
		component.SetText(GetItemCountText(itemCount));
		exSpriteBorder component2 = sInstance.m_HarvestPopUp.transform.Find(itemKind.ToString() + "/Counter").GetComponent<exSpriteBorder>();
		component2.width = ((itemCount > 99) ? 90 : ((itemCount <= 999) ? 70 : 100));
	}

	public static void SetAnimalItemCount(ItemList itemKind)
	{
		TextMeshHelper component = sInstance.m_AnimalPopUp.transform.Find("Dialog/Counter/Count").GetComponent<TextMeshHelper>();
		int itemCount = PlayerController.GetItemCount(itemKind);
		component.SetText(GetItemCountText(itemCount));
		exSpriteBorder component2 = sInstance.m_AnimalPopUp.transform.Find("Dialog/Counter").GetComponent<exSpriteBorder>();
		component2.width = ((itemCount > 99) ? 90 : ((itemCount <= 999) ? 70 : 100));
	}

	public static void SetFlowerBedItemCount(ItemList itemKind)
	{
		TextMeshHelper component = sInstance.m_FlowerBedPopUp.transform.Find(itemKind.ToString() + "/Counter/Count").GetComponent<TextMeshHelper>();
		int itemCount = PlayerController.GetItemCount(itemKind);
		component.SetText(GetItemCountText(itemCount));
		exSpriteBorder component2 = sInstance.m_FlowerBedPopUp.transform.Find(itemKind.ToString() + "/Counter").GetComponent<exSpriteBorder>();
		component2.width = ((itemCount > 99) ? 90 : ((itemCount <= 999) ? 70 : 100));
	}

	public static void SetExplorerToolItemCount(ItemList itemKind)
	{
		TextMeshHelper component = sInstance.m_ExplorerPopUp.transform.Find(itemKind.ToString() + "/Counter/Count").GetComponent<TextMeshHelper>();
		int itemCount = PlayerController.GetItemCount(itemKind);
		component.SetText(GetItemCountText(itemCount));
		exSpriteBorder component2 = sInstance.m_ExplorerPopUp.transform.Find(itemKind.ToString() + "/Counter").GetComponent<exSpriteBorder>();
		component2.width = ((itemCount > 99) ? 90 : ((itemCount <= 999) ? 70 : 100));
	}

	public void Open(ButtonManager iButton)
	{
		if (TouchController.GetMovingModeFlag())
		{
			return;
		}
		string text = iButton.name;
		if (BootController.startGameBlocked)
		{
			if (GameObject.Find("UICamera") != null)
			{
				BootController.startGameBlocked = false;
			}
			if (text.Equals("SHOP"))
			{
				return;
			}
		}
		else if (GameObject.Find("UICamera") == null)
		{
			return;
		}
		AllPopUpClose();
		switch (text)
		{
		case "AddRuby":
		case "AddMoney":
			OpenDialog("DialogAddMoney");
			return;
		case "Friend":
			OpenDialog("DialogCheckInviteMode");
			return;
		}
		if (iButton.CustomAction != null)
		{
			iButton.CustomAction.OnTouched(iButton);
		}
		else
		{
			OpenDialog("Dialog" + text);
		}
	}

	public void Close(ButtonManager iButton)
	{
		Debug.Log("Button:" + iButton);
		CloseDialog("Dialog" + iButton.name);
	}

	public static void OpenDialog(string dialogName, object param = null)
	{
		switch (dialogName)
		{
			case "DialogAddRuby": case "DialogChargeProtection":
			case "DialogCheckInviteMode": case "DialogInvite": case "DialogAdvanced":
			case "DialogPresentBox": case "DialogSerialInput": case "DialogWebView":
			case "DialogScreenShot": case "DialogLineMatchingMenu": return;
		}
		GameObject gameObject = _GetDialog(dialogName);
		if (!(gameObject != null))
		{
			return;
		}
		DialogBase panel = gameObject.GetComponent<DialogBase>();
		if (!(panel != null))
		{
			return;
		}
		switch (dialogName)
		{
		case "DialogAddMoney":
			if (Singleton<DialogManager>.I.ForefrontPanel == null || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogSHOP" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogCaution" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogPreviewIslandDeco" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogAccessorySpeech")
			{
				panel.gameObject.SetActive(true);
				panel.PlayOpenAnimation("OpenDialog", panel);
			}
			break;
		case "DialogAddRuby":
		{
			ChargeProtectionDialog dialog = GetDialog<ChargeProtectionDialog>("DialogChargeProtection");
			if (dialog != null)
			{
				dialog.m_NextPanel = panel;
				OpenDialog("DialogChargeProtection");
			}
			break;
		}
		case "DialogChargeProtection":
		case "DialogBirth":
			if (Singleton<DialogManager>.I.ForefrontPanel == null || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogCaution" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogSHOP" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogAddRuby" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogPassword" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogPreviewIslandDeco" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogModelChange" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogIslandName" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogMoveFriendIsland" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogScreenShot" || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogAccessorySpeech")
			{
				panel.gameObject.SetActive(true);
				panel.PlayOpenAnimation("OpenDialog", panel);
				ChargeProtectionDialog component2 = panel.GetComponent<ChargeProtectionDialog>();
				if (component2 != null && param != null && (Action)param != null)
				{
					component2.RegisterOnSuccess((Action)param);
				}
			}
			break;
		case "DialogOrderLine":
			if (Singleton<DialogManager>.I.ForefrontPanel == null)
			{
				panel.gameObject.SetActive(true);
				panel.PlayOpenAnimation("OpenDialog", panel);
			}
			if (Singleton<DialogManager>.I.ForefrontPanel.name == "DialogShopOrder")
			{
				panel.gameObject.SetActive(true);
				Singleton<DialogManager>.I.ForefrontPanel.GetComponent<ShopOrderDialog>().TouchShopOrderButton();
				panel.PlayOpenAnimation("OpenDialog", panel);
			}
			break;
		case "DialogAchievementComplete":
			if (Singleton<DialogManager>.I.ForefrontPanel == null || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogAchievement")
			{
				panel.gameObject.SetActive(true);
				panel.PlayOpenAnimation("OpenLevelUpDialog", panel);
			}
			break;
		case "DialogLevelUp":
			if (Singleton<DialogManager>.I.ForefrontPanel == null)
			{
				panel.gameObject.SetActive(true);
				panel.PlayOpenAnimation("OpenLevelUpDialog", panel);
			}
			break;
		case "DialogLoginBonus":
			if (Singleton<DialogManager>.I.ForefrontPanel == null)
			{
				panel.gameObject.SetActive(true);
				panel.PlayOpenAnimation("OpenLoginBonusDialog", panel);
			}
			break;
		case "DialogPresentBox":
			if (Singleton<DialogManager>.I.ForefrontPanel == null || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogConfig")
			{
				WebRequest.sInstance.GetPresentList((PresentListModel result) =>
				{
					panel.gameObject.SetActive(true);
					panel.PlayOpenAnimation("OpenDialog", panel);
				}, () =>
				{
					OpenNetworkErrorDialog();
				});
			}
			break;
		case "DialogNetworkError":
		case "DialogNetworkNoConnection":
			panel.gameObject.SetActive(true);
			panel.PlayOpenAnimation("OpenDialog", panel);
			break;
		case "DialogSerialInput":
		case "DialogAdvanced":
			panel.gameObject.SetActive(true);
			panel.PlayOpenAnimation("OpenDialog", panel);
			break;
		case "DialogShopLevel":
			if (Singleton<DialogManager>.I.ForefrontPanel == null || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogShopOrder")
			{
				panel.gameObject.SetActive(true);
				panel.PlayOpenAnimation("OpenDialog", panel);
			}
			break;
		case "DialogMoveFriendIsland":
		{
			MoveFriendIslandDialog component = panel.GetComponent<MoveFriendIslandDialog>();
			panel.PlayOpenAnimation("DummyOpenAnime", panel);
			if (component != null)
			{
				bool immdiate = param != null && (bool)param;
				component.OpenDialog(sInstance, immdiate);
			}
			break;
		}
		case "DialogMyIslandMenu":
		case "DialogIslandDecoShop":
		case "DialogIslandName":
		case "DialogFriendIslandMenu":
		case "DialogLineMatchingMenu":
		case "DialogConnectMethodSelect":
		case "DialogFishingBaitShop":
		case "DialogAchievement":
			panel.gameObject.SetActive(true);
			panel.PlayOpenAnimation("OpenDialog", panel);
			break;
		case "DialogSearchMeowing":
			panel.gameObject.SetActive(true);
			panel.PlayOpenAnimation("OpenDialog", panel);
			break;
		default:
			if (Singleton<DialogManager>.I.ForefrontPanel == null)
			{
				panel.gameObject.SetActive(true);
				panel.PlayOpenAnimation("OpenDialog", panel);
			}
			break;
		}
	}

	public static void CloseDialog(string dialogName, Action afterAct = null)
	{
		CloseDialog(dialogName, "CloseDialog", afterAct);
	}

	public static void CloseDialog(string dialogName, string animName, Action afterAct = null)
	{
		GameObject gameObject = _GetDialog(dialogName);
		if (gameObject != null)
		{
			switch (dialogName)
			{
			case "DialogShopOrder":
			case "DialogLevelUp":
			case "DialogFishingLevelUp":
			case "DialogLoginBonus":
				gameObject.GetComponent<DialogBase>().CloseNonAnimation(afterAct);
				break;
			default:
				gameObject.GetComponent<DialogBase>().PlayCloseAnimation(animName, afterAct);
				break;
			}
		}
	}

	public static void CloseDialog(DialogBase panel, string animationName)
	{
		panel.PlayCloseAnimation(animationName);
	}

	public static void CloseDialogNonAnimation(string dialogName, Action afterAct = null)
	{
		GameObject gameObject = _GetDialog(dialogName);
		if (gameObject != null)
		{
			gameObject.GetComponent<DialogBase>().CloseNonAnimation(afterAct);
		}
	}

	public static void OpenFishingAchieveAcceptDialog(FishingAchieveAcceptDialog.AcceptType type, Action afterFunc = null)
	{
		GameObject gameObject = _GetDialog("DialogFishingAchieveAccept");
		if (gameObject != null)
		{
			FishingAchieveAcceptDialog component = gameObject.GetComponent<FishingAchieveAcceptDialog>();
			component.SetUp(type, afterFunc);
			gameObject.gameObject.SetActive(true);
			component.PlayOpenAnimation("OpenDialog", component);
		}
	}

	public static void OpenRockStarItemDialog(RockManager rockStar)
	{
		GameObject gameObject = _GetDialog("DialogRockStarItem");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenRockStarItemDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<RockStarItemDialog>().SetItemInfo(rockStar);
		}
	}

	public static void OpenNekocanDialog(CatfoodGetItemModel result)
	{
		GameObject gameObject = _GetDialog("DialogNekocan");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenNekocanItemDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<NekocanItemDialog>().SetItemInfo(result);
		}
	}

	public static void OpenExtendFieldDialog(ExtendFieldManager extend)
	{
		GameObject gameObject = _GetDialog("DialogExtendField");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<ExtendFieldDialog>().SetManager(extend);
		}
	}

	public static void OpenFishingExtendDialog(ExtendBuildingObject extend)
	{
		GameObject gameObject = _GetDialog("DialogBuildingExtend");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<ExtendBuildingDialog>().SetObject(GameString.GetString("FISHINGSCRIPTION"), extend);
		}
	}

	public static void OpenShopOrderDialog(OrderShopCharaManager cat)
	{
		GameObject gameObject = _GetDialog("DialogShopOrder");
		if (gameObject != null)
		{
			ShopOrderManager.sInstance.SelectOrder(cat.m_OrderId);
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<ShopOrderDialog>().SetOrder(cat);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			ShopLineManager.sInstance.m_SelectCat = cat;
		}
	}

	public static void OpenFishingLevelUpDialog(Action callback)
	{
		GameObject gameObject = _GetDialog("DialogFishingLevelUp");
		if (gameObject != null && Singleton<DialogManager>.I.ForefrontPanel == null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenFishingLevelUpDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<LvUpFishingDialog>().SetUp(callback);
			EL_Singleton<SoundManager>.GetInstance().PlayJingle(SoundManager.JINGLE.LevelUp);
		}
	}

	public static void OpenFishingBrokenDialog(ItemList rodItem, Action callback)
	{
		GameObject gameObject = _GetDialog("DialogFishingBroken");
		if (gameObject != null && rodItem != ItemList.NONE)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<FishingBrokenDialog>().SetUp(rodItem, callback);
			SoundManager.SE sE = gameObject.GetComponent<FishingBrokenDialog>().GetSE();
			EL_Singleton<SoundManager>.GetInstance().Play(sE);
		}
	}

	public void OpenFisheryBoatBrokenDialog()
	{
		StartCoroutine(_OpenFisheryBoatBrokenDialog());
	}

	private IEnumerator _OpenFisheryBoatBrokenDialog()
	{
		while (Singleton<DialogManager>.I.IsShowingDialog())
		{
			yield return null;
		}
		GameObject panel = _GetDialog("DialogFisheryBoatBroken");
		if (panel != null)
		{
			panel.gameObject.SetActive(true);
			panel.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", panel.GetComponent<DialogBase>());
			panel.GetComponent<DialogFisheryBoatBroken>().SetUp();
			SoundManager.SE se = panel.GetComponent<DialogFisheryBoatBroken>().GetSE();
			EL_Singleton<SoundManager>.GetInstance().Play(se);
		}
		yield return null;
	}

	public static void OpenCautionDialog(CautionDialog.CautionType type, Dictionary<string, int> data = null, Action callback = null)
	{
		GameObject gameObject = _GetDialog("DialogCaution");
		if (!(gameObject != null))
		{
			return;
		}
		if (type != CautionDialog.CautionType.NONE)
		{
			if (data != null)
			{
				gameObject.GetComponent<CautionDialog>().SetDialogType(type, data, callback);
			}
			else
			{
				gameObject.GetComponent<CautionDialog>().SetDialogType(type, null, callback);
			}
		}
		gameObject.gameObject.SetActive(true);
		gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.NotEnough);
	}

	public static void OpenCautionDialogOfEmptyCrops(ItemList item)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add("ItemId", (int)item);
		OpenCautionDialog(CautionDialog.CautionType.EMPTY_CROPS, dictionary);
	}

	public static void OpenCautionDialogOfEmptyFlowerSeed(ItemList item)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add("ItemId", (int)item);
		OpenCautionDialog(CautionDialog.CautionType.EMPTY_FLOWER_SEED, dictionary);
	}

	public static void OpenCautionDialogOfEmptyExplorerScoop(ItemList item)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add("ItemId", (int)item);
		OpenCautionDialog(CautionDialog.CautionType.EMPTY_EXPLORER_SCOOP, dictionary);
	}

	public static void OpenCautionDialogOfEmptyBait(ItemList item)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add("ItemId", (int)item);
		OpenCautionDialog(CautionDialog.CautionType.EMPTY_BAIT, dictionary);
	}

	public static void OpenCautionDialogOfEmptyRod(ItemList item)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add("ItemId", (int)item);
		OpenCautionDialog(CautionDialog.CautionType.BROKEN_ROD, dictionary);
	}

	public static void OpenCautionDialogOfExistRepair(ItemList item, ItemList repairingItem)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>();
		dictionary.Add("ItemId", (int)item);
		dictionary.Add("RepairingItemId", (int)repairingItem);
		OpenCautionDialog(CautionDialog.CautionType.EXIST_REPAIR_ROD, dictionary);
	}

	public static void OpenCatEmptyDialog()
	{
		if (PlayerController.CheckShopLineItem(ItemList.NYANKO) && GetDialog<ShopDialog>("DialogSHOP").GetBuyableNyankoCount() > PlayerController.GetAllCatCount())
		{
			OpenCautionDialog(CautionDialog.CautionType.EMPTY_CATS_BUY);
		}
		else
		{
			OpenCautionDialog(CautionDialog.CautionType.EMPTY_CATS_WAIT);
		}
	}

	public static void OpenUseRubyDialog(int rubyCount, GameObject mngObject, string type, int coin_count = 0)
	{
		GameObject gameObject = _GetDialog("DialogUseRuby");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			if (mngObject != null)
			{
				gameObject.GetComponent<UseRubyDialog>().SetDialog(rubyCount, mngObject, type);
			}
			else
			{
				gameObject.GetComponent<UseRubyDialog>().SetDialog(rubyCount, type, coin_count);
			}
		}
	}

	public static void OpenOkDialogStartCoroutine(string title, string message, Action act, DialogBase nextPanel = null, bool autoLineFeed = false)
	{
		if (sInstance != null)
		{
			sInstance.StartCoroutine(OpenOkDialog(title, message, act, nextPanel, autoLineFeed));
		}
		else
		{
			OpenOkDialogInBoot(title, message, act, autoLineFeed);
		}
	}

	public static void OpenOkDialogInBoot(string title, string message, Action act, bool autoLineFeed)
	{
		GameObject gameObject = _GetDialog("DialogOk");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<OkDialog>().SetMessage(message, autoLineFeed);
			gameObject.GetComponent<OkDialog>().SetAction(act);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.NotEnough);
		}
	}

	public static IEnumerator OpenOkDialog(string title, string message, Action act, DialogBase nextPanel = null, bool autoLineFeed = false)
	{
		if (nextPanel != null)
		{
			while (nextPanel.gameObject.activeSelf)
			{
				yield return null;
			}
		}
		GameObject panel = _GetDialog("DialogOk");
		if (panel != null)
		{
			panel.gameObject.SetActive(true);
			panel.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", panel.GetComponent<DialogBase>());
			panel.GetComponent<OkDialog>().SetMessage(message, autoLineFeed);
			panel.GetComponent<OkDialog>().SetAction(act);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.NotEnough);
		}
	}

	public static void OpenYesNoDialog(string title, string message, Action actYes, Action actNo)
	{
		GameObject gameObject = _GetDialog("DialogYesNo");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<YesNoDialog>().SetMessage(message);
			gameObject.GetComponent<YesNoDialog>().SetAction(actYes, actNo);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.NotEnough);
		}
	}

	public static void OpenYesBackDialog(string message, string yesText, string backText, Action actYes, Action actBack)
	{
		GameObject gameObject = _GetDialog("DialogYesBack");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<YesBackDialog>().SetMessage(message, backText, yesText);
			gameObject.GetComponent<YesBackDialog>().SetAction(actYes, actBack);
		}
	}

	public static IEnumerator OpenExplorerItemDialog(ExplorerManager explorer)
	{
		if (TutorialController.IsTutorialEnd("LetsExplorer"))
		{
			while (!ExplorerController.GetRequestFinished())
			{
				yield return null;
			}
		}
		GameObject panel = _GetDialog("DialogExplorerItem");
		if (panel != null)
		{
			panel.gameObject.SetActive(true);
			panel.GetComponent<DialogBase>().PlayOpenAnimation("OpenExplorerItemDialog", panel.GetComponent<DialogBase>());
			panel.GetComponent<ExplorerItemDialog>().SetItemInfo(explorer);
		}
	}

	public void OpenNewFlowerDialogRequest(ItemList item)
	{
		StartCoroutine(_OpenNewFlowerDialogRequest(item));
	}

	private IEnumerator _OpenNewFlowerDialogRequest(ItemList item)
	{
		yield return new WaitForSeconds(1f);
		m_NewFlowerQueue.Enqueue(item);
	}

	private static void OpenNewFlowerDialog(ItemList item, Action onClose)
	{
		GameObject gameObject = _GetDialog("DialogNewFlower");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<NewFlowerDialog>().SetItem(item);
			gameObject.GetComponent<NewFlowerDialog>().SetCallback(onClose);
		}
	}

	private void CheckNewFlowerQueue()
	{
		GameObject gameObject = _GetDialog("DialogNewFlower");
		if (gameObject != null && !Singleton<DialogManager>.I.IsShowingDialog() && m_NewFlowerQueue.Count != 0)
		{
			OpenNewFlowerDialog(m_NewFlowerQueue.Dequeue(), () =>
			{
				CheckNewFlowerQueue();
			});
		}
	}

	public void OpenFlowerPointEventDialogRequest()
	{
		m_FlowerPointEventQueue.Enqueue(0);
	}

	private void CheckFlowerPointEventQueue()
	{
		if (!Singleton<DialogManager>.I.IsShowingDialog() && m_NewFlowerQueue.Count == 0 && m_FlowerPointEventQueue.Count != 0)
		{
			m_FlowerPointEventQueue.Dequeue();
			OpenFlowerPointEventDialog();
		}
	}

	private static void OpenFlowerPointEventDialog()
	{
		GameObject gameObject = _GetDialog("DialogFlowerPointEvent");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
		}
	}

	public void OpenExplorerPointEventDialogRequest()
	{
		m_ExplorerPointEventQueue.Enqueue(0);
	}

	private void CheckExplorerPointEventQueue()
	{
		if (!Singleton<DialogManager>.I.IsShowingDialog() && m_NewFlowerQueue.Count == 0 && m_ExplorerPointEventQueue.Count != 0)
		{
			m_ExplorerPointEventQueue.Dequeue();
			OpenExplorerPointEventDialog();
		}
	}

	private static void OpenExplorerPointEventDialog()
	{
		GameObject gameObject = _GetDialog("DialogExplorerPointEvent");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
		}
	}

	public static void OpenPasswordDialog(Action act)
	{
		GameObject gameObject = _GetDialog("DialogPassword");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<PasswordDialog>().SetAction(act);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.NotEnough);
		}
	}

	public static void OpenPreviewIslandDecoDialog(int index, IslandDecoShopList.InnerClass param, Action actYes, Action actNo)
	{
		GameObject gameObject = _GetDialog("DialogPreviewIslandDeco");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<PreviewIslandDeco>().SetIndex(index);
			gameObject.GetComponent<PreviewIslandDeco>().SetUp(param);
			gameObject.GetComponent<PreviewIslandDeco>().SetAction(actYes, actNo);
		}
	}

	public static void OpenHardProtectionDialog(string message, int chargeLimit)
	{
		HardProtectionDialog dialog = GetDialog<HardProtectionDialog>("DialogHardProtection");
		IEnumerable<GameObject> enumerable = from p in DialogList
			where p.name == "DialogHardProtection"
			select p.gameObject;
		foreach (GameObject item in enumerable)
		{
			DialogBase component = item.GetComponent<DialogBase>();
			if (component != null && (Singleton<DialogManager>.I.ForefrontPanel == null || Singleton<DialogManager>.I.ForefrontPanel.name == "DialogAddRuby") && dialog != null)
			{
				dialog.SetCautionMessage(message);
				dialog.SetChargeLimit(chargeLimit);
				dialog.m_NextPanel = Singleton<DialogManager>.I.ForefrontPanel;
				component.gameObject.SetActive(true);
				component.PlayOpenAnimation("OpenDialog", component);
			}
		}
	}

	public static void OpenExplorerExtendDialog(ExtendBuildingObject extend)
	{
		GameObject gameObject = _GetDialog("DialogExtendCave");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<ExtendBuildingDialog>().SetObject(GameString.GetString("EXPLORERCAVESCRIPTION"), extend);
		}
	}

	public static void OpenFisheryExtendDialog(ExtendBuildingObject extend)
	{
		GameObject gameObject = _GetDialog("DialogExtendFishery");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<ExtendBuildingDialog>().SetObject(GameString.GetString("FISHERYSCRIPTION"), extend);
		}
	}

	public static void OpenNetworkErrorDialog(List<string> errorLog = null, Action callback = null)
	{
		NetworkErrorDialog dialog = GetDialog<NetworkErrorDialog>("DialogNetworkError");
		if (dialog != null && !dialog.gameObject.activeSelf)
		{
			dialog.gameObject.SetActive(true);
			dialog.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", dialog.GetComponent<DialogBase>());
			dialog.GetComponent<NetworkErrorDialog>().SetErrorText(errorLog);
			dialog.GetComponent<NetworkErrorDialog>().SetCallback(callback);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.NotEnough);
		}
	}

	public static void OpenErrorDialog(string errorLog = null, Action callback = null)
	{
		NetworkErrorDialog dialog = GetDialog<NetworkErrorDialog>("DialogNetworkError");
		if (dialog != null && !dialog.gameObject.activeSelf)
		{
			dialog.gameObject.SetActive(true);
			dialog.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", dialog.GetComponent<DialogBase>());
			dialog.GetComponent<NetworkErrorDialog>().SetErrorText(errorLog);
			dialog.GetComponent<NetworkErrorDialog>().SetCallback(callback);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.NotEnough);
		}
	}

	public static void OpenWebView(string url)
	{
		WebViewDialog dialog = GetDialog<WebViewDialog>("DialogWebView");
		if (dialog != null)
		{
			dialog.gameObject.SetActive(true);
			dialog.GetComponent<WebViewDialog>().SetURL(url);
			dialog.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", dialog.GetComponent<DialogBase>());
		}
	}

	public void OpenNewsDialog()
	{
		if (ServerStatusController.sInstance != null && !EventController.IS_COIN_INCREASE_CAMPAIGN)
		{
			ServerStatusController.sInstance.SetServerStatus();
		}
		NewsDialog dialog = GetDialog<NewsDialog>("DialogNews");
		if (dialog != null)
		{
			dialog.gameObject.SetActive(true);
			dialog.GetComponent<NewsDialog>().SetURL("/news/show");
			dialog.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", dialog.GetComponent<DialogBase>());
		}
		else
		{
			TutorialLine.StopTutorialByNews = false;
		}
	}

	public void OpenFacebook()
	{
		if (GameController.IsInGameScene())
		{
			WebRequest.sInstance.sendLogData("[" + LogController.GenerateLogDataJson(7, 0, 0, "/facebook", null) + "]");
		}
		Native.TrackPageView("/facebook");
		WebRequest.sInstance.FacebookReward();
		Native.OpenURL("https://www.facebook.com/MeowMeowStarAcresOFCL");
	}

	public void OpenNewsDialog(string url)
	{
		NewsDialog dialog = GetDialog<NewsDialog>("DialogNews");
		if (dialog != null)
		{
			dialog.gameObject.SetActive(true);
			dialog.GetComponent<NewsDialog>().SetURL(url);
			dialog.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", dialog.GetComponent<DialogBase>());
		}
		else
		{
			TutorialLine.StopTutorialByNews = false;
		}
	}

	public void OpenEventNewsDialog()
	{
		EventNewsDialog dialog = GetDialog<EventNewsDialog>("DialogEventNews");
		if (dialog != null)
		{
			dialog.gameObject.SetActive(true);
			dialog.GetComponent<EventNewsDialog>().SetURL("/eventnews/showfishingevent");
			dialog.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", dialog.GetComponent<DialogBase>());
		}
	}

	public void OpenEventNewsDialog(string url)
	{
		EventNewsDialog dialog = GetDialog<EventNewsDialog>("DialogEventNews");
		if (dialog != null)
		{
			dialog.gameObject.SetActive(true);
			dialog.GetComponent<EventNewsDialog>().SetURL(url);
			dialog.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", dialog.GetComponent<DialogBase>());
		}
	}

	public static void OpenPresentGetDialog(List<PresentBoxDialog.AcceptedItem> itemInfoList)
	{
		PresentGetDialog dialog = GetDialog<PresentGetDialog>("DialogPresentGet");
		if (dialog != null || Singleton<DialogManager>.I.ForefrontPanel.name != dialog.name)
		{
			dialog.gameObject.SetActive(true);
			dialog.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", dialog.GetComponent<DialogBase>());
			dialog.SetItemText(itemInfoList);
		}
	}

	public static void OpenNetworkNoConnection(string type)
	{
		NetworkNoConnectionDialog dialog = GetDialog<NetworkNoConnectionDialog>("DialogNetworkNoConnection");
		if (dialog != null || Singleton<DialogManager>.I.ForefrontPanel.name != dialog.name)
		{
			dialog.gameObject.SetActive(true);
			dialog.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", dialog.GetComponent<DialogBase>());
			dialog.SetDialog(type);
		}
	}

	public static void OpenSailorYesNoDialog(string message, string yes, string no, Action actionYes, Action actionNo)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(sInstance.m_SailorSpeechYesNo);
		gameObject.transform.parent = GameController.sInstance.m_UI.transform;
		gameObject.transform.localPosition = new Vector3(0f, 0f, 100f);
		SailorYesNoDialog component = gameObject.GetComponent<SailorYesNoDialog>();
		component.SetMessage(message, yes, no);
		component.SetAction(actionYes, actionNo);
		gameObject.GetComponent<DialogBase>().PlayOpenAnimation(null, component.GetComponent<DialogBase>());
	}

	public static void OpenInviteDialogStartCoroutine(string title, string message, Action act, DialogBase nextPanel = null, bool autoLineFeed = false)
	{
		if (sInstance != null)
		{
			sInstance.StartCoroutine(OpenInviteDialog(title, message, act, nextPanel, autoLineFeed));
		}
		else
		{
			OpenInviteDialogInBoot(title, message, act, autoLineFeed);
		}
	}

	public static void OpenInviteDialogInBoot(string title, string message, Action act, bool autoLineFeed)
	{
		GameObject gameObject = _GetDialog(title);
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			DialogTimeoutRetry component = gameObject.GetComponent<DialogTimeoutRetry>();
			if (component != null)
			{
				component.SetAction(act);
			}
			if (message != string.Empty && component != null)
			{
				component.SetMessage(message, autoLineFeed);
			}
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.NotEnough);
		}
	}

	public static IEnumerator OpenInviteDialog(string title, string message, Action act, DialogBase nextPanel = null, bool autoLineFeed = false)
	{
		if (nextPanel != null)
		{
			while (nextPanel.gameObject.activeSelf)
			{
				yield return null;
			}
		}
		GameObject panel = _GetDialog(title);
		if (panel != null)
		{
			panel.gameObject.SetActive(true);
			panel.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", panel.GetComponent<DialogBase>());
			DialogTimeoutRetry dialog = panel.GetComponent<DialogTimeoutRetry>();
			if (dialog != null)
			{
				dialog.SetAction(act);
			}
			if (message != string.Empty && dialog != null)
			{
				dialog.SetMessage(message, autoLineFeed);
			}
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.NotEnough);
		}
	}

	public static void OpenScreenShotDialog(Texture2D texture)
	{
		GameObject gameObject = _GetDialog("DialogScreenShot");
		if (gameObject != null)
		{
			gameObject.GetComponent<ScreenShotDialog>().SetUp(texture);
			DialogBase component = gameObject.GetComponent<DialogBase>();
			component.PlayOpenAnimation(null, component);
			gameObject.gameObject.SetActive(true);
		}
	}

	public static void OpenSuccessionBuyDialog(ItemList item, Action onPurchased, Action onCancel)
	{
		GameObject gameObject = _GetDialog("DialogSuccessionBuy");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<SuccessionBuyDialog>().SetUI(item, onPurchased, onCancel);
		}
	}

	public static void OpenChargeProtectionWithCallback(Action callback)
	{
		if (callback != null)
		{
			OpenDialog("DialogChargeProtection", callback);
		}
	}

	public static void SetOrderLineList()
	{
		GameObject gameObject = _GetDialog("DialogOrderLine");
		if (gameObject != null)
		{
			gameObject.GetComponent<OrderLineDialog>().SetOrderLineDialog(ShopLineManager.sInstance);
		}
	}

	private static void SetMoveCameraInfo(GameObject popup, Vector3 startPos, Vector3 goalPos, float t = 0.1f)
	{
		m_OpenPopup = popup;
		m_CameraStartPos = startPos;
		m_CameraGoalPos = goalPos;
		m_AddTime = t;
		m_MoveCameraFlag = true;
	}

	private void MoveCamera()
	{
		m_CameraDeltaTime += m_AddTime;
		m_AddTime *= 0.9f;
		GameController.sInstance.m_MainCamera.transform.localPosition = Vector3.Lerp(m_CameraStartPos, m_CameraGoalPos, m_CameraDeltaTime);
		if (!(m_CameraDeltaTime > 0.8f))
		{
			return;
		}
		m_MoveCameraFlag = false;
		m_CameraDeltaTime = 0f;
		m_AddTime = 0f;
		Vector3 vector = sInstance.m_UICamera.ScreenToWorldPoint(GameController.sInstance.m_MainCamera.WorldToScreenPoint(m_SelectedObj.transform.position));
		GameObject openPopup = m_OpenPopup;
		openPopup.SetActive(true);
		openPopup.transform.position = new Vector3(vector.x - 150f, vector.y, -500f);
		openPopup.GetComponent<Animation>().Play("OpenPopUp");
		foreach (Transform item in openPopup.transform)
		{
			item.gameObject.SetActive(true);
			if (item.name == "BASKET")
			{
				item.gameObject.SetActive(sInstance.m_HarvestFlag);
			}
			if (m_OpenPopup.name != "SicklePopUp" && m_OpenPopup.name != "TreePopUp" && m_OpenPopup.name != "AnimalPopUp" && m_OpenPopup.name != "PickaxPopUp" && item.name != "Bg")
			{
				SetHarvestItemCount((ItemList)(int)Enum.Parse(typeof(ItemList), item.name));
			}
		}
	}

	public static void OpenShutter(bool afterPermit = false)
	{
		ShutterParentManager.sInstance.AutoOpen(afterPermit, ShutterParentManager.ShutterType.NORMAL);
	}

	public static void CloseShutter(bool afterPermit = true)
	{
		if (sInstance != null && !ProcessingFacilityUI2.isActive())
		{
			ShutterParentManager.sInstance.AutoClose(afterPermit);
		}
	}

	public static void HarvestPopUpOpen(Vector3 position)
	{
		GameObject harvestPopUp = sInstance.m_HarvestPopUp;
		harvestPopUp.SetActive(true);
		HarvestPopUpHelper component = harvestPopUp.GetComponent<HarvestPopUpHelper>();
		if (component != null)
		{
			component.SetUI();
		}
		foreach (Transform item2 in harvestPopUp.transform)
		{
			ItemListParam.InnerClass item;
			if (GameController.TryGetItemByName(item2.name, out item))
			{
				SetHarvestItemCount(item.ObjectName);
			}
		}
		Vector3 vector = sInstance.m_UICamera.ScreenToWorldPoint(position);
		harvestPopUp.transform.position = new Vector3(vector.x, vector.y, harvestPopUp.transform.position.z);
		harvestPopUp.GetComponent<Animation>().Play("OpenPopUp");
		TutorialController.OnPopUpOpen(Tutorial.PopupType.HARVEST, null);
	}

	public static void HarvestPopUpClose()
	{
		sInstance.m_HarvestPopUp.SetActive(false);
		TutorialController.OnPopUpClose(Tutorial.PopupType.HARVEST);
	}

	public static void FlowerBedPopUpOpen(Vector3 position)
	{
		GameObject flowerBedPopUp = sInstance.m_FlowerBedPopUp;
		flowerBedPopUp.SetActive(true);
		FlowerBedPopUpHelper component = flowerBedPopUp.GetComponent<FlowerBedPopUpHelper>();
		if (component != null)
		{
			component.SetUI();
		}
		foreach (Transform item2 in flowerBedPopUp.transform)
		{
			ItemListParam.InnerClass item;
			if (GameController.TryGetItemByName(item2.name, out item))
			{
				SetFlowerBedItemCount(item.ObjectName);
			}
		}
		Vector3 vector = sInstance.m_UICamera.ScreenToWorldPoint(position);
		flowerBedPopUp.transform.position = new Vector3(vector.x, vector.y, flowerBedPopUp.transform.position.z);
		flowerBedPopUp.GetComponent<Animation>().Play("OpenPopUp");
	}

	public static void FlowerBedPopUpClose()
	{
		sInstance.m_FlowerBedPopUp.SetActive(false);
	}

	public static void ExplorerPopUpOpen(Vector3 position)
	{
		GameObject explorerPopUp = sInstance.m_ExplorerPopUp;
		explorerPopUp.SetActive(true);
		ExplorerPopUpHelper component = explorerPopUp.GetComponent<ExplorerPopUpHelper>();
		if (component != null)
		{
			component.SetUI();
		}
		foreach (Transform item2 in explorerPopUp.transform)
		{
			ItemListParam.InnerClass item;
			if (GameController.TryGetItemByName(item2.name, out item))
			{
				SetExplorerToolItemCount(item.ObjectName);
			}
		}
		Vector3 vector = sInstance.m_UICamera.ScreenToWorldPoint(position);
		explorerPopUp.transform.position = new Vector3(vector.x, vector.y, explorerPopUp.transform.position.z);
		explorerPopUp.GetComponent<Animation>().Play("OpenPopUp");
	}

	public static void ExplorerPopUpClose()
	{
		sInstance.m_ExplorerPopUp.SetActive(false);
	}

	public static void FisheryPopUpOpen()
	{
		GameObject fisheryPopUp = sInstance.m_FisheryPopUp;
		FisheryBoatDialog component = fisheryPopUp.GetComponent<FisheryBoatDialog>();
		if (component != null)
		{
			component.SetDialog();
		}
	}

	public static void FisheryPopUpClose()
	{
		// The game and boot UI coexist while the farm loads.
        var popup = sInstance != null ? sInstance.m_FisheryPopUp : null;
        if (popup == null || !popup.activeSelf) return;
        var panel = popup.GetComponent<FisheryBoatDialog>();
        if (panel != null) panel.CloseUI();
	}

	public static void FisheryResultDialogOpen()
	{
		GameObject fisheryResultPopUp = sInstance.m_FisheryResultPopUp;
		FisheryResultDialog component = fisheryResultPopUp.GetComponent<FisheryResultDialog>();
		if (component != null)
		{
			component.SetDialog();
		}
	}

	public static void FisheryResultDialogClose()
	{
		FisheryResultDialog.sInstance.CloseUI();
	}

	public static void AnimalPopUpOpen(Vector3 position, bool harvest, int domesticId, GameObject hitObj)
	{
		GameObject animalPopUp = sInstance.m_AnimalPopUp;
		animalPopUp.SetActive(true);
		foreach (Transform item in animalPopUp.transform)
		{
			item.gameObject.SetActive(true);
		}
		Transform transform2 = animalPopUp.transform.Find("Dialog");
		Transform transform3 = animalPopUp.transform.Find("Dialog/Counter/Count");
		if (transform2 != null && transform3 != null)
		{
			exSprite component = transform2.GetComponent<exSprite>();
			TextMeshHelper component2 = transform3.GetComponent<TextMeshHelper>();
			AnimalPopUp component3 = animalPopUp.GetComponent<AnimalPopUp>();
			if (component != null && component2 != null)
			{
				ItemList itemList = ItemList.NONE;
				switch (hitObj.name)
				{
				case "CHICKEN":
				case "CHICKENCOOP":
					if (hitObj.name == "CHICKEN")
					{
						component3.m_DomesticAnimalManager = hitObj.transform.parent.parent.GetComponent<DomesticAnimalManager>();
					}
					else if (hitObj.name == "CHICKENCOOP")
					{
						component3.m_DomesticAnimalManager = hitObj.transform.GetComponent<DomesticAnimalManager>();
					}
					itemList = ItemList.WHEAT;
					break;
				case "BEE":
				case "APIARY":
					if (hitObj.name == "BEE")
					{
						component3.m_DomesticAnimalManager = hitObj.transform.parent.parent.GetComponent<DomesticAnimalManager>();
					}
					else if (hitObj.name == "APIARY")
					{
						component3.m_DomesticAnimalManager = hitObj.transform.GetComponent<DomesticAnimalManager>();
					}
					itemList = ItemList.ASTRAGALUS;
					break;
				case "COW":
				case "COWPASTURE":
					if (hitObj.name == "COW")
					{
						component3.m_DomesticAnimalManager = hitObj.transform.parent.parent.GetComponent<DomesticAnimalManager>();
					}
					else if (hitObj.name == "COWPASTURE")
					{
						component3.m_DomesticAnimalManager = hitObj.transform.GetComponent<DomesticAnimalManager>();
					}
					itemList = ItemList.CORN;
					break;
				case "PIG":
				case "PIGPEN":
					if (hitObj.name == "PIG")
					{
						component3.m_DomesticAnimalManager = hitObj.transform.parent.parent.GetComponent<DomesticAnimalManager>();
					}
					else if (hitObj.name == "PIGPEN")
					{
						component3.m_DomesticAnimalManager = hitObj.transform.GetComponent<DomesticAnimalManager>();
					}
					itemList = ItemList.CARROT;
					break;
				}
				if (itemList != ItemList.NONE)
				{
					component2.SetText(PlayerController.GetItemCount(itemList).ToString());
					SetAnimalItemCount(itemList);
					SpriteUtility.SetItemSprite(component, itemList);
					component.LoadDynamicSprite();
				}
			}
		}
		transform2.localPosition = new Vector3(-110f, 110f, -1f);
		transform2.localScale = Vector3.one;
		Vector3 vector = sInstance.m_UICamera.ScreenToWorldPoint(position);
		animalPopUp.transform.position = new Vector3(vector.x, vector.y, animalPopUp.transform.position.z);
		animalPopUp.GetComponent<Animation>().Play("OpenPopUp");
		sInstance.m_HarvestFlag = harvest;
		TutorialController.OnPopUpOpen(Tutorial.PopupType.ANIMAL, hitObj.name);
	}

	public static void AnimalPopUpClose()
	{
		sInstance.m_AnimalPopUp.SetActive(false);
		TutorialController.OnPopUpClose(Tutorial.PopupType.ANIMAL);
	}

	public static void AnimalPopUpPartActiveNon(GameObject hitobj)
	{
		foreach (Transform item in sInstance.m_AnimalPopUp.transform)
		{
			if (item.gameObject != hitobj)
			{
				item.gameObject.SetActive(false);
			}
		}
	}

	public static void HarvestPopUpPartActiveNon(GameObject hitobj)
	{
		foreach (Transform item in sInstance.m_HarvestPopUp.transform)
		{
			if (item.gameObject != hitobj)
			{
				item.gameObject.SetActive(false);
			}
		}
	}

	public static void FlowerBedPopUpPartActiveNon(GameObject hitobj)
	{
		foreach (Transform item in sInstance.m_FlowerBedPopUp.transform)
		{
			if (item.gameObject != hitobj)
			{
				item.gameObject.SetActive(false);
			}
		}
	}

	public static void ExplorerPopUpPartActiveNon(GameObject hitobj)
	{
		foreach (Transform item in sInstance.m_ExplorerPopUp.transform)
		{
			if (item.gameObject != hitobj)
			{
				item.gameObject.SetActive(false);
			}
		}
	}

	public static void TreePopUpOpen(Vector3 position)
	{
		GameObject treePopUp = sInstance.m_TreePopUp;
		treePopUp.SetActive(true);
		Vector3 vector = sInstance.m_UICamera.ScreenToWorldPoint(position);
		treePopUp.transform.position = new Vector3(vector.x, vector.y, treePopUp.transform.position.z);
		treePopUp.GetComponent<Animation>().Play("OpenPopUp");
		TutorialController.OnPopUpOpen(Tutorial.PopupType.TREE, null);
	}

	public static void TreePopUpClose()
	{
		sInstance.m_TreePopUp.SetActive(false);
		Transform transform = sInstance.m_TreePopUp.transform.Find("WateringCan");
		if (transform != null)
		{
			transform.localPosition = new Vector3(-150f, 140f, -1f);
			transform.localScale = Vector3.one;
		}
		TutorialController.OnPopUpClose(Tutorial.PopupType.TREE);
	}

	public static void TreePopUpPartActiveNon(GameObject hitobj)
	{
		foreach (Transform item in sInstance.m_TreePopUp.transform)
		{
			if (item.gameObject != hitobj)
			{
				item.gameObject.SetActive(false);
			}
		}
	}

	public static void AXPopUpOpen(Vector3 position)
	{
		GameObject aXPopUp = sInstance.m_AXPopUp;
		aXPopUp.SetActive(true);
		SetAXCount();
		aXPopUp.transform.Find("AX").localScale = Vector3.one;
		Vector3 vector = sInstance.m_UICamera.ScreenToWorldPoint(position);
		aXPopUp.transform.position = new Vector3(vector.x, vector.y, aXPopUp.transform.position.z);
		aXPopUp.GetComponent<Animation>().Play("OpenPopUp");
		TutorialController.OnPopUpOpen(Tutorial.PopupType.AX, null);
	}

	public static void SetAXCount()
	{
		TextMeshHelper component = sInstance.m_AXPopUp.transform.Find("AX/Counter/Count").GetComponent<TextMeshHelper>();
		int itemCount = PlayerController.GetItemCount(ItemList.AX);
		component.SetText(GetItemCountText(itemCount));
		exSpriteBorder component2 = sInstance.m_AXPopUp.transform.Find("AX/Counter").GetComponent<exSpriteBorder>();
		component2.width = ((itemCount > 99) ? 90 : ((itemCount <= 999) ? 70 : 100));
	}

	public static void AXPopUpClose()
	{
		sInstance.m_AXPopUp.SetActive(false);
		Transform transform = sInstance.m_AXPopUp.transform.Find("AX");
		if (transform != null)
		{
			transform.localPosition = new Vector3(-140f, 130f, -1f);
			transform.localScale = Vector3.one;
		}
		TutorialController.OnPopUpClose(Tutorial.PopupType.AX);
	}

	public static void AXPopUpPartActiveNon(GameObject hitobj)
	{
		foreach (Transform item in sInstance.m_AXPopUp.transform)
		{
			if (item.gameObject != hitobj)
			{
				item.gameObject.SetActive(false);
			}
		}
	}

	public static void PickaxPopUpOpen(Vector3 position)
	{
		GameObject pickaxPopUp = sInstance.m_PickaxPopUp;
		pickaxPopUp.SetActive(true);
		SetPickaxCount();
		pickaxPopUp.transform.Find("PICKAX").localScale = Vector3.one;
		Vector3 vector = sInstance.m_UICamera.ScreenToWorldPoint(position);
		pickaxPopUp.transform.position = new Vector3(vector.x, vector.y, pickaxPopUp.transform.position.z);
		pickaxPopUp.GetComponent<Animation>().Play("OpenPopUp");
		TutorialController.OnPopUpOpen(Tutorial.PopupType.PICKAXE, null);
	}

	public static void SetPickaxCount()
	{
		TextMeshHelper component = sInstance.m_PickaxPopUp.transform.Find("PICKAX/Counter/Count").GetComponent<TextMeshHelper>();
		int itemCount = PlayerController.GetItemCount(ItemList.PICKAX);
		component.SetText(GetItemCountText(itemCount));
		exSpriteBorder component2 = sInstance.m_PickaxPopUp.transform.Find("PICKAX/Counter").GetComponent<exSpriteBorder>();
		component2.width = ((itemCount > 99) ? 90 : ((itemCount <= 999) ? 70 : 100));
	}

	public static void PickaxPopUpClose()
	{
		sInstance.m_PickaxPopUp.SetActive(false);
		TutorialController.OnPopUpClose(Tutorial.PopupType.PICKAXE);
	}

	public static void PickaxPopUpPartActiveNon(GameObject hitobj)
	{
		foreach (Transform item in sInstance.m_PickaxPopUp.transform)
		{
			if (item.gameObject != hitobj)
			{
				item.gameObject.SetActive(false);
			}
		}
	}

	public static void FishingBaitPopUpOpen(Vector3 position)
	{
		GameObject gameObject = _GetDialog("FishingBaitPopUp");
		gameObject.SetActive(true);
		SetBaitCount();
		foreach (Transform item in gameObject.transform)
		{
			if (item.tag == "UIObject")
			{
				item.localScale = Vector3.one;
			}
		}
		Vector3 vector = sInstance.m_UICamera.ScreenToWorldPoint(position);
		gameObject.transform.position = new Vector3(vector.x, vector.y, gameObject.transform.position.z);
		gameObject.GetComponent<Animation>().Play("OpenPopUp");
	}

	public static void OpenConnectMethodMeowing()
	{
		GameObject gameObject = _GetDialog("DialogConnectMethodMeowing");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
		}
	}

	public static void OpenConnectMethodLINE()
	{
		GameObject gameObject = _GetDialog("DialogConnectMethodLINE");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
		}
	}

	public static void SetBaitCount()
	{
	}

	public static void FishingBaitPopUpClose()
	{
		sInstance.m_AXPopUp.SetActive(false);
	}

	public void NamePlateActiveOn(Character character, Vector3 position)
	{
		NamePlate.transform.position = position;
		NamePlate.SetUpUI(character);
		NamePlate.gameObject.SetActive(true);
	}

	public static void GrowMeterActiveOn(FieldManager farm, Vector3 position)
	{
		GrowMeter growMeter = sInstance.m_GrowMeter;
		growMeter.transform.position = position;
		growMeter.m_Meter.scale = new Vector2(0f, 1f);
		growMeter.ResetManager();
		growMeter.Farm = farm;
		growMeter.gameObject.SetActive(true);
		growMeter.CountFlag = true;
		growMeter.Apply(farm.m_GrowItem, 75f);
		growMeter.m_TargetItem = farm.m_GrowItem;
	}

	public static void GrowMeterActiveOn(FlowerBedManager flowerBed, Vector3 position)
	{
		GrowMeter growMeter = sInstance.m_GrowMeter;
		growMeter.transform.position = position;
		growMeter.m_Meter.scale = new Vector2(0f, 1f);
		growMeter.ResetManager();
		growMeter.m_FlowerBed = flowerBed;
		growMeter.gameObject.SetActive(true);
		growMeter.CountFlag = true;
		growMeter.Apply(flowerBed.m_GrowItem, 75f);
		growMeter.m_TargetItem = flowerBed.m_GrowItem;
	}

	public static void GrowMeterActiveOn(ExplorerManager explorer, Vector3 position)
	{
		GrowMeter growMeter = sInstance.m_GrowMeter;
		growMeter.transform.position = position;
		growMeter.m_Meter.scale = new Vector2(0f, 1f);
		growMeter.ResetManager();
		growMeter.m_Explorer = explorer;
		growMeter.gameObject.SetActive(true);
		growMeter.CountFlag = true;
		SetItemSpriteAutoScale(growMeter.m_CropImages, explorer.m_ExplorerItem, 75f);
		growMeter.m_TargetItem = explorer.m_ExplorerItem;
	}

	public static void GrowMeterActiveOn(FisheryManager fishery, Vector3 position)
	{
		GrowMeter growMeter = sInstance.m_GrowMeter;
		growMeter.transform.position = position;
		growMeter.m_Meter.scale = new Vector2(0f, 1f);
		growMeter.ResetManager();
		growMeter.m_Fishery = fishery;
		growMeter.gameObject.SetActive(true);
		growMeter.CountFlag = true;
		SetItemSpriteAutoScale(growMeter.m_CropImages, FisheryManager.sInstance.GetUsingItem(), 75f);
		growMeter.m_TargetItem = FisheryManager.sInstance.GetUsingItem();
	}

	public static void GrowMeterActiveOn(AnimalManager animal, Vector3 position, string state)
	{
		GrowMeter growMeter = sInstance.m_GrowMeter;
		growMeter.transform.position = position;
		growMeter.m_Meter.scale = new Vector2(0f, 1f);
		growMeter.ResetManager();
		growMeter.Animal = animal;
		growMeter.gameObject.SetActive(true);
		growMeter.CountFlag = true;
		switch (state)
		{
		case "NONE":
			growMeter.gameObject.SetActive(false);
			break;
		case "FINISH":
			growMeter.m_Timer.text = "READY TO COLLECT";
			break;
		}
		growMeter.Apply(animal.m_GrowItem, 75f);
		growMeter.m_TargetItem = animal.m_GrowItem;
	}

	public static void GrowMeterActiveOn(TreeManager tree, Vector3 position)
	{
		GrowMeter growMeter = sInstance.m_GrowMeter;
		growMeter.transform.position = position;
		growMeter.m_Meter.scale = new Vector2(0f, 1f);
		growMeter.ResetManager();
		growMeter.Tree = tree;
		growMeter.gameObject.SetActive(true);
		growMeter.CountFlag = true;
		growMeter.Apply(tree.m_GrowItem, 75f);
		growMeter.m_TargetItem = tree.m_GrowItem;
	}

	public static void GrowMeterActiveOn(ProcessingFacilityManager facility, Vector3 position)
	{
		GrowMeter growMeter = sInstance.m_GrowMeter;
		growMeter.transform.position = position;
		growMeter.m_Meter.scale = new Vector2(0f, 1f);
		growMeter.ResetManager();
		growMeter.Facility = facility;
		growMeter.gameObject.SetActive(true);
		growMeter.CountFlag = true;
		ItemList itemList = (ItemList)(int)Enum.Parse(typeof(ItemList), facility.name);
		growMeter.Apply(itemList, 75f);
		growMeter.m_TargetItem = itemList;
	}

	public static void GrowMeterActiveOn(AmuseBuildingManager amuse, Vector3 position)
	{
		GrowMeter growMeter = sInstance.m_GrowMeter;
		growMeter.transform.position = position;
		growMeter.m_Meter.scale = new Vector2(0f, 1f);
		growMeter.ResetManager();
		growMeter.m_Amuse = amuse;
		growMeter.gameObject.SetActive(true);
		growMeter.CountFlag = true;
		ItemList itemList = (ItemList)(int)Enum.Parse(typeof(ItemList), amuse.name);
		growMeter.Apply(itemList, 75f);
		growMeter.m_TargetItem = itemList;
	}

	public static void GrowMeterActiveOn(ExtendFieldManager extend, Vector3 position)
	{
		GrowMeter growMeter = sInstance.m_GrowMeter;
		growMeter.transform.position = position;
		growMeter.m_Meter.scale = new Vector2(0f, 1f);
		growMeter.ResetManager();
		growMeter.Extend = extend;
		growMeter.gameObject.SetActive(true);
		growMeter.CountFlag = true;
		exSprite cropImages = growMeter.m_CropImages;
		growMeter.Apply("kanban", 75f);
	}

	public static void GrowMeterActiveOn(ExtendBuildingObject extendBuilding, Vector3 position)
	{
		GrowMeter growMeter = sInstance.m_GrowMeter;
		growMeter.transform.position = position;
		growMeter.m_Meter.scale = new Vector2(0f, 1f);
		growMeter.ResetManager();
		growMeter.ExtendBuilding = extendBuilding;
		growMeter.gameObject.SetActive(true);
		growMeter.CountFlag = true;
		ExtendBuildingObject.ExtendBuildingType buildingType = extendBuilding.BuildingType;
		if (buildingType != ExtendBuildingObject.ExtendBuildingType.NORMAL && buildingType == ExtendBuildingObject.ExtendBuildingType.FISHERY)
		{
			growMeter.Apply("pelagickanban", 75f);
		}
		else
		{
			growMeter.Apply("kanban", 75f);
		}
	}

	public void HideUINamePlate()
	{
		NamePlate.gameObject.SetActive(false);
	}

	public static void GrowMeterActiveOff()
	{
		sInstance.m_GrowMeter.gameObject.SetActive(false);
	}

	private ProcessingFacilityUI2 GetFacilityPopup()
	{
		if (m_ProcessingFacilityUI == null)
		{
			GameObject gameObject = GameObject.Find("UI");
			if (gameObject == null)
			{
				return null;
			}
			UnityEngine.Object obj = Resources.Load("Dialog/FacilityPopUp");
			if (obj == null)
			{
				return null;
			}
			GameObject gameObject2 = UnityEngine.Object.Instantiate(obj) as GameObject;
			if (gameObject2 == null)
			{
				return null;
			}
			Vector3 localPosition = gameObject2.transform.localPosition;
			gameObject2.transform.parent = gameObject.transform;
			gameObject2.transform.localPosition = localPosition;
			gameObject2.name = "FacilityPopUp";
			m_ProcessingFacilityUI = gameObject2.GetComponent<ProcessingFacilityUI2>();
		}
		return m_ProcessingFacilityUI;
	}

	public static void SetFacility(ProcessingFacilityManager facility)
	{
		ProcessingFacilityUI2.sInstance.OpenUI(facility);
		TutorialController.OnPopUpOpen(Tutorial.PopupType.FACILITY, facility.name);
	}

	public static void CloseFacility()
	{
		if (ProcessingFacilityUI2.isActive(true))
		{
			ProcessingFacilityUI2.sInstance.CloseUI();
		}
	}

	public static void CloseMineFacilityUI(ProcessingFacilityManager facility)
	{
		ProcessingFacilityUI2 processingFacilityUI = ProcessingFacilityUI2.sInstance;
		if (processingFacilityUI.m_FacilityManager == facility)
		{
			processingFacilityUI.CloseUI();
		}
	}

	public static void SetFacilityReserve(List<ItemList> items, ProcessingFacilityManager manager)
	{
		ProcessingFacilityUI2 processingFacilityUI = ProcessingFacilityUI2.sInstance;
		if (manager == processingFacilityUI.m_FacilityManager)
		{
			processingFacilityUI.SetReserveSpace(items);
		}
	}

	public static void OpenFishingFightUI()
	{
		FishingFightUI.sInstance.OpenUI();
	}

	public static void SetFishingUI(bool enable, bool ignoreShutter = false)
	{
		if (enable)
		{
			OpenFishingFightUI();
		}
		else
		{
			CloseFishingFightUI();
		}
		FishingController.sInstance.SetDefaultUIView(!enable, ignoreShutter);
	}

	public static void CloseFishingFightUI()
	{
		FishingFightUI.sInstance.CloseUI();
	}

	public static void OpenFishingFightGauge()
	{
		FishingFightUI.sInstance.OpenFightGauge();
	}

	public static void CloseFishingFightGauge()
	{
		var gauge = FishingFightUI.sInstance;
		if (gauge != null) gauge.CloseFightGauge();
	}

	// A timer may expire while the UI is still hidden during a local restore.
	public static void NotifyTimerFinished()
	{
		var dialog = UnityEngine.Object.FindFirstObjectByType<UseRubyDialog>();
		if (dialog != null) dialog.m_FinishTimerFlag = true;
	}

	public static void CloseFishingResult()
	{
		if (FishingResultUI._sInstance != null)
		{
			FishingResultUI.sInstance.CloseUI();
		}
	}

	public static void CloseFishingRodPopup()
	{
		if (FishingRodDialog._sInstance != null)
		{
			FishingRodDialog.sInstance.CloseUI();
		}
	}

	public static void OpenGetFishingRodDialog(ItemList item)
	{
		GameObject gameObject = _GetDialog("DialogGetFishingRod");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenGetFishingRodDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<GetFishingRodDialog>().SetUp(item);
		}
	}

	public static void OpenDialogRodHint(RodHintType type)
	{
		GameObject gameObject = _GetDialog("DialogRodHint");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<RodHintDialog>().Setup(type);
		}
	}

	public static void OpenDialogFishDictionaryDetail(ItemList item)
	{
		GameObject gameObject = _GetDialog("DialogFishDictionaryDetail");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<FishDictionaryDetailDialog>().Setup(item);
		}
	}

	public static void AllPopUpClose()
	{
		HarvestPopUpClose();
		FlowerBedPopUpClose();
		ExplorerPopUpClose();
		FisheryPopUpClose();
		GrowMeterActiveOff();
		sInstance.HideUINamePlate();
		CloseFacility();
		AnimalPopUpClose();
		TreePopUpClose();
		PickaxPopUpClose();
		AXPopUpClose();
		CloseShutter();
		CloseFishingResult();
		CloseFishingRodPopup();
		if (sInstance != null)
		{
			sInstance._ClosePopups();
		}
	}

	public static void SetNetworkConnectPanel(bool visible)
	{
		if (sInstance != null)
		{
			if (WebRequest.sInstance.m_VisibleConnectingPanel)
			{
				sInstance.m_NetworkConnectPanel.SetActive(visible);
			}
		}
		else if (BootController.sInstance != null && BootController.sInstance.NetWorkIcon != null && WebRequest.sInstance.m_VisibleConnectingPanel)
		{
			BootController.sInstance.NetWorkIcon.SetActive(visible);
		}
	}

	public static void OpenObjectMoveAssistButtons(Vector3 position, int sideDiamond, GameObject targetObj, bool purchaseFlag)
	{
		MoveObjectMoveAssistButtons(position);
		sInstance.m_ObjectMoveAssistButtons.gameObject.SetActive(true);
		int num = 0;
		ItemListParam itemList = GameController.sInstance.m_ItemList;
		ObjectManager component = targetObj.GetComponent<ObjectManager>();
		ItemList itemList2 = ItemList.NONE;
		if (component != null)
		{
			num = component.m_ObjectType;
			sInstance.m_ObjectMoveAssistButtons.SetTargetObject(targetObj);
			if (purchaseFlag || TouchController.sInstance.GetRepositFlag())
			{
				sInstance.m_ObjectMoveAssistButtons.PurchasePattern();
			}
			else if (itemList.Param[num].ShopType == ShopType.DECORATION || itemList.Param[num].ShopType == ShopType.SEASON || itemList.Param[num].ShopType == ShopType.NONSEASON)
			{
				sInstance.m_ObjectMoveAssistButtons.MoveDecoPattern();
			}
			else if ((itemList.Param[num].ShopType != ShopType.DECORATION && itemList.Param[num].ShopType != ShopType.SEASON) || itemList.Param[num].ShopType != ShopType.NONSEASON)
			{
				sInstance.m_ObjectMoveAssistButtons.MoveNonDecoPattern();
			}
		}
		Transform transform = sInstance.m_ObjectMoveAssistButtons.transform.Find("ButtonsParent");
		if (transform != null)
		{
			float y = 0f;
			switch (sideDiamond)
			{
			case 1:
				y = -50f;
				break;
			case 4:
				y = -50f;
				break;
			case 9:
				y = -50f;
				break;
			}
			transform.transform.localPosition = new Vector3(0f, y, 0f);
		}
		sInstance.m_ObjectMoveAssistButtons.GetComponent<Animation>().Play("OpenPopUp");
	}

	public static void CloseObjectMoveAssistButtons()
	{
		sInstance.m_ObjectMoveAssistButtons.gameObject.SetActive(false);
	}

	public static void MoveObjectMoveAssistButtons(Vector3 position)
	{
		Vector2 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(position);
		Vector2 vector2 = sInstance.m_UICamera.ScreenToWorldPoint(vector);
		sInstance.m_ObjectMoveAssistButtons.transform.position = new Vector3(vector2.x, vector2.y, sInstance.m_ObjectMoveAssistButtons.transform.position.z);
	}

	public static void ShopBadgeOn(int val, BadgeType type = BadgeType.NORMAL)
	{
		ShopBadgeOn(val.ToString(), type);
	}

	public static void ShopSnoopyBadgeOn()
	{
		BadgeContainer[] shopBadges = sInstance.m_ShopBadges;
		foreach (BadgeContainer badgeContainer in shopBadges)
		{
			badgeContainer.badge.gameObject.SetActive(false);
		}
		sInstance.m_ShopBadges[2].badge.gameObject.SetActive(true);
		sInstance.m_ShopBadges[2].text.gameObject.SetActive(false);
		sInstance.m_ShopBadges[2].badge.transform.localPosition = sInstance.BADGE_POSITION_HIGH;
	}

	public static void ShopFunassyiBadgeOn()
	{
		BadgeContainer[] shopBadges = sInstance.m_ShopBadges;
		foreach (BadgeContainer badgeContainer in shopBadges)
		{
			badgeContainer.badge.gameObject.SetActive(false);
		}
		sInstance.m_ShopBadges[3].badge.gameObject.SetActive(true);
		sInstance.m_ShopBadges[3].text.gameObject.SetActive(false);
		sInstance.m_ShopBadges[3].badge.transform.localPosition = sInstance.BADGE_POSITION_HIGH;
	}

	public static void ShopPKidsBadgeOn()
	{
		BadgeContainer[] shopBadges = sInstance.m_ShopBadges;
		foreach (BadgeContainer badgeContainer in shopBadges)
		{
			badgeContainer.badge.gameObject.SetActive(false);
		}
		sInstance.m_ShopBadges[4].badge.gameObject.SetActive(true);
		sInstance.m_ShopBadges[4].text.gameObject.SetActive(false);
		sInstance.m_ShopBadges[4].badge.transform.localPosition = sInstance.BADGE_POSITION_HIGH;
	}

	public static void ShopBadgeOn(string text, BadgeType type = BadgeType.NORMAL)
	{
		int num = 0;
		for (int i = 0; i < Enum.GetNames(typeof(BadgeType)).Length; i++)
		{
			if (i == (int)type)
			{
				sInstance.m_ShopBadges[i].badge.gameObject.SetActive(true);
				sInstance.m_ShopBadges[i].text.SetText(text);
			}
			if (num > 0)
			{
				sInstance.m_ShopBadges[i].badge.transform.localPosition = sInstance.BADGE_POSITION_LOW;
			}
			else
			{
				sInstance.m_ShopBadges[i].badge.transform.localPosition = sInstance.BADGE_POSITION_HIGH;
			}
			if (sInstance.m_ShopBadges[i].badge.gameObject.activeSelf)
			{
				num++;
			}
		}
	}

	public static void ShopBadgeOff(BadgeType type = BadgeType.NORMAL)
	{
		BadgeContainer[] shopBadges = sInstance.m_ShopBadges;
		foreach (BadgeContainer badgeContainer in shopBadges)
		{
			badgeContainer.badge.gameObject.SetActive(false);
		}
	}

	public static void SetPresentIconVisibility(bool visibility = false)
	{
		m_HasPresent = visibility;
		sInstance.m_PresentIcon.SetActive(false);
	}

	public void ShowShareIcon(bool isShow)
	{
		if (m_ScreenShotIcon != null) m_ScreenShotIcon.gameObject.SetActive(false);
	}

	public void UpdateActiveShareIcon()
	{
		ShowShareIcon(false);
	}

	public static void InstantiateParticle(GameObject prefab, Transform parent, Vector3 pos, float lifeTime)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(prefab);
		gameObject.transform.parent = parent.transform;
		gameObject.transform.localPosition = pos;
		OneShot component = gameObject.GetComponent<OneShot>();
		if (component != null)
		{
			component.SetOneShot(lifeTime);
		}
	}

	public void ShowClackerParticle(Transform obj = null)
	{
		m_Crackers.transform.localPosition = ((!(obj != null)) ? ClackerDefaultPosition : new Vector3(0f, -40f, obj.localPosition.z));
		m_Crackers.gameObject.SetActive(true);
		foreach (Transform cracker in m_Crackers)
		{
			LegacyParticleEmitter component = cracker.GetComponent<LegacyParticleEmitter>();
			if (component != null)
			{
				component.emit = true;
			}
		}
	}

	public void HideClackerParticle()
	{
		foreach (Transform cracker in m_Crackers)
		{
			LegacyParticleEmitter component = cracker.GetComponent<LegacyParticleEmitter>();
			if (component != null)
			{
				component.emit = false;
			}
		}
		StartCoroutine(DelayHideClackerParticle());
	}

	private IEnumerator DelayHideClackerParticle()
	{
		yield return new WaitForSeconds(6f);
		m_Crackers.transform.localPosition = ClackerDefaultPosition;
		m_Crackers.gameObject.SetActive(false);
	}

	public static bool IsParticleEmitting()
	{
		if (sInstance == null)
		{
			return false;
		}
		LegacyParticleEmitter[] componentsInChildren = sInstance.m_Crackers.GetComponentsInChildren<LegacyParticleEmitter>();
		foreach (LegacyParticleEmitter particleEmitter in componentsInChildren)
		{
			if (particleEmitter.emit)
			{
				return true;
			}
		}
		return false;
	}

	public void ShowFisheryClackerParticle(Transform obj = null)
	{
		m_FisheryCrackers.transform.localPosition = ((!(obj != null)) ? FisheryClackerDefaultPosition : new Vector3(0f, -40f, obj.localPosition.z));
		m_FisheryCrackers.gameObject.SetActive(true);
		foreach (Transform fisheryCracker in m_FisheryCrackers)
		{
			LegacyParticleEmitter component = fisheryCracker.GetComponent<LegacyParticleEmitter>();
			if (component != null)
			{
				component.emit = true;
			}
		}
	}

	public void HideFisheryClackerParticle()
	{
		foreach (Transform fisheryCracker in m_FisheryCrackers)
		{
			LegacyParticleEmitter component = fisheryCracker.GetComponent<LegacyParticleEmitter>();
			if (component != null)
			{
				component.emit = false;
			}
		}
		StartCoroutine(DelayHideFisheryClackerParticle());
	}

	private IEnumerator DelayHideFisheryClackerParticle()
	{
		yield return new WaitForSeconds(6f);
		m_FisheryCrackers.transform.localPosition = FisheryClackerDefaultPosition;
		m_FisheryCrackers.gameObject.SetActive(false);
	}

	public static bool IsFisheryParticleEmitting()
	{
		if (sInstance == null)
		{
			return false;
		}
		LegacyParticleEmitter[] componentsInChildren = sInstance.m_FisheryCrackers.GetComponentsInChildren<LegacyParticleEmitter>();
		foreach (LegacyParticleEmitter particleEmitter in componentsInChildren)
		{
			if (particleEmitter.emit)
			{
				return true;
			}
		}
		return false;
	}

	public void SetSpriteAutoScale(exSprite img, string guid, float scaleRate, exAtlas atlas = null)
	{
		img.SetSprite((!(atlas != null)) ? img.atlas : atlas, guid);
		_SetSpriteScale(img, scaleRate);
	}

	public void SetSpriteAutoScale(exSprite img, int index, float scaleRate, exAtlas atlas = null)
	{
		img.SetSprite((!(atlas != null)) ? img.atlas : atlas, index);
		_SetSpriteScale(img, scaleRate);
	}

	private static void _SetSpriteScale(exSprite sprite, float scaleRate)
	{
		float num = scaleRate / Mathf.Max(sprite.width, sprite.height);
		sprite.scale = new Vector2(num, num);
	}

	public static void SetItemSpriteAutoScale(exSprite img, ItemList item, float scaleRate)
	{
		img.loadAsync = true;
		img.dynamicAtlasAutoLoad = false;
		img.CancelLoad();
		SpriteUtility.SetItemSprite(img, item);
		_SetSpriteScale(img, scaleRate);
		img.LoadDynamicSprite();
	}

	public static void SetItemSpriteAutoScaleFromName(exSprite img, string name, float scaleRate)
	{
		img.loadAsync = true;
		img.dynamicAtlasAutoLoad = false;
		img.CancelLoad();
		SpriteUtility.SetSpriteFromName(img, name);
		_SetSpriteScale(img, scaleRate);
		img.LoadDynamicSprite();
	}

	public static string GetItemCountText(int count)
	{
		return (count <= 999) ? count.ToString() : "999+";
	}

	public static void SetCountText(TextMeshHelper text, float time, float startPoint, float endPoint, Action onComplete = null, Action onPlaying = null, float threshould = 0f)
	{
		sInstance.StartCoroutine(sInstance.Counter(text, time, startPoint, endPoint, onComplete, onPlaying, threshould));
	}

	private IEnumerator Counter(TextMeshHelper text, float time, float startPoint, float endPoint, Action onComplete = null, Action onPlaying = null, float threshould = 0f)
	{
		float addTime = time / 20f;
		float timer = 0f;
		bool alreadyPlaying = false;
		while (true)
		{
			text.SetText(Mathf.CeilToInt(startPoint + (endPoint - startPoint) * (timer / time)).ToString());
			if (onPlaying != null && !alreadyPlaying && time > threshould)
			{
				onPlaying();
				alreadyPlaying = true;
			}
			timer += addTime;
			if (time <= timer)
			{
				break;
			}
			yield return addTime;
		}
		text.SetText(endPoint.ToString());
		if (onComplete != null)
		{
			onComplete();
		}
	}

	public static T GetDialog<T>(string dialogName) where T : DialogBase
	{
		IEnumerable<GameObject> source = DialogList.Where((GameObject dialog) =>
		{
			if (dialog != null)
			{
				DialogBase component = dialog.GetComponent<DialogBase>();
				if (component != null)
				{
					return component.GetType() == typeof(T);
				}
				Debug.Log("has not DialogBase : " + dialog.name);
			}
			return false;
		});
		if (source.ToList().Count > 0 && source.ToList()[0] != null)
		{
			return (T)source.ToList()[0].GetComponent<T>();
		}
		GameObject gameObject = GameObject.Find("UI");
		if (gameObject == null)
		{
			return (T)null;
		}
		T componentInChildren = gameObject.transform.GetComponentInChildren<T>();
		if (componentInChildren != null)
		{
			m_DialogListInternal.Add(componentInChildren.gameObject);
			return componentInChildren;
		}
		T val = (T)null;
		if (componentInChildren != null)
		{
			val = (T)componentInChildren.GetComponent<T>();
			if (val != null)
			{
				return val;
			}
		}
		UnityEngine.Object obj = null;
		obj = Resources.Load("Dialog/" + dialogName);
		if (obj == null)
		{
			return (T)null;
		}
		GameObject gameObject2 = UnityEngine.Object.Instantiate(obj) as GameObject;
		val = gameObject2.GetComponent<T>();
		if (val == null)
		{
			return (T)null;
		}
		val.name = dialogName;
		Vector3 localPosition = val.transform.localPosition;
		val.transform.parent = GameObject.Find("UI").transform;
		val.transform.localPosition = localPosition;
		m_DialogListInternal.Add(val.gameObject);
		return val;
	}

	public static GameObject _GetDialog(string dialogName)
	{
		GameObject gameObject = DialogList.Find((GameObject gameObject4) => gameObject4.name == dialogName);
		if (gameObject != null)
		{
			return gameObject;
		}
		Transform transform = null;
		GameObject gameObject2 = GameObject.Find("UI");
		if (gameObject2 == null)
		{
			return null;
		}
		transform = gameObject2.transform.Find(dialogName);
		if (transform == null)
		{
			UnityEngine.Object obj = null;
			GameObject gameObject3 = null;
			obj = Resources.Load("Dialog/" + dialogName);
			if (obj == null)
			{
				return null;
			}
			gameObject3 = UnityEngine.Object.Instantiate(obj) as GameObject;
			if (gameObject3 == null)
			{
				return null;
			}
			gameObject3.name = dialogName;
			Vector3 localPosition = gameObject3.transform.localPosition;
			gameObject3.transform.parent = gameObject2.transform;
			transform = gameObject3.transform;
			transform.localPosition = localPosition;
		}
		if (transform.GetComponent<DialogBase>() == null)
		{
			return null;
		}
		gameObject = transform.gameObject;
		m_DialogListInternal.Add(gameObject);
		return gameObject;
	}

	public static bool IsPopupOpened()
	{
		return sInstance.m_HarvestPopUp.activeSelf || sInstance.m_AnimalPopUp.activeSelf || sInstance.m_TreePopUp.activeSelf || sInstance.m_AXPopUp.activeSelf || sInstance.m_PickaxPopUp.activeSelf || sInstance.m_FlowerBedPopUp.activeSelf || sInstance.m_ExplorerPopUp.activeSelf || sInstance.m_FisheryPopUp.activeSelf || sInstance.m_FisheryResultPopUp.activeSelf;
	}

	public static bool IsOpenProcessingFacilityUI()
	{
		return sInstance.GetFacilityPopup().gameObject.activeSelf;
	}

	public static void CanInviteSccess()
	{
		m_CanInviteFlag = true;
		FiendButtonOn();
	}

	public void ReturnHome(ButtonManager iButton)
	{
		if (FriendIslandController.In())
		{
			FriendIslandController.BackToHome();
		}
	}

	public void PushLikeButton(ButtonManager iButton)
	{
		int friendUserId = FriendIslandController.GetFriendUserId();
		if (friendUserId < 0)
		{
			return;
		}
		if (m_bAlreadyLike)
		{
			TouchController.sInstance.CreateUICaution(m_LikeButton.transform, GameString.GetString("LIKE_LIMIT_NYANKO_TEXT"), new Color(0.11f, 0.32f, 0.36f, 1f), new Vector3(-70f, 50f, 0f));
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Like);
			return;
		}
		WebRequest.sInstance.AddLikeCount(friendUserId, () =>
		{
			ChangeLikeMark(true);
			SetFriendIslandLike();
			GameObject gameObject = UnityEngine.Object.Instantiate(m_LikeEffect);
			gameObject.transform.parent = m_LikeButton.transform;
			gameObject.transform.localPosition = new Vector3(0f, 0f, -10f);
			Transform transform = m_LikeButton.transform.Find("Bg");
			transform.GetComponent<Animation>().Play("LikeCount");
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Like);
		});
	}

	private void ChangeLikeMark(bool alreadyLike)
	{
		if (!(m_LikeButton == null))
		{
			m_LikeButton.transform.Find("Like_After_Icon").gameObject.SetActive(alreadyLike);
			m_LikeButton.transform.Find("Like_Before_Icon").gameObject.SetActive(!alreadyLike);
			SetAlreadyLike(alreadyLike);
		}
	}

	public void SetAlreadyLike(bool alreadyLike)
	{
		m_bAlreadyLike = alreadyLike;
	}

	public void PushFriendButton(ButtonManager iButton)
	{
		int id = FriendIslandController.GetFriendUserId();
		if (id < 0)
		{
			return;
		}
		if (!m_bAlreadyFriend)
		{
			OpenSailorYesNoDialog(GameString.GetString("SPEECH_SAILOR_FRIEND_CONFIRM"), GameString.GetString("FRIEND_FOLLOW_YES"), GameString.GetString("FRIEND_FOLLOW_NO"), () =>
			{
				WebRequest.sInstance.FriendFollow(id, (FriendFollowModel result) =>
				{
					ChangeFriendMark(true);
				});
			}, () =>
			{
			});
			return;
		}
		OpenYesBackDialog(GameString.GetString("FRIEND_UNFOLLOW_TEXT"), GameString.GetString("FRIEND_UNFOLLOW_YES"), GameString.GetString("FRIEND_UNFOLLOW_NO"), () =>
		{
			WebRequest.sInstance.FriendUnfollow(id, (FriendUnfollowModel result) =>
			{
				ChangeFriendMark(false);
			});
		}, () =>
		{
		});
	}

	private void ChangeFriendMark(bool alreadyFriend)
	{
		if (!(m_FavoriteButton == null))
		{
			m_FavoriteButton.transform.Find("Friend_After_Icon").gameObject.SetActive(alreadyFriend);
			m_FavoriteButton.transform.Find("Friend_Before_Icon").gameObject.SetActive(!alreadyFriend);
			SetAlreadyFriend(alreadyFriend);
		}
	}

	public void SetAlreadyFriend(bool alreadyFriend)
	{
		m_bAlreadyFriend = alreadyFriend;
	}

	public static void OpenDialogAccessoryShop(Character character)
	{
		GameObject gameObject = _GetDialog("DialogAccessoryShop");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<AccessoryDialogBase>().SetCharacter(character);
		}
		else
		{
			Debug.LogError("DialogAccessoryShop isn't found.");
		}
	}

	public static void OpenDialogAccessoryCloset(Character character)
	{
		GameObject gameObject = _GetDialog("DialogAccessoryCloset");
		if (gameObject == null)
		{
			Debug.LogError("DialogAccessoryCloset isn't found.");
			return;
		}
		gameObject.gameObject.SetActive(true);
		gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
		gameObject.GetComponent<AccessoryDialogBase>().SetCharacter(character);
	}

	public void OpenDialogAccessorySpeech(List<WearAccessoryInfo> wears, Action<WearAccessoryInfo> onAccept, Action onCancel, Action onFinish)
	{
		GameObject gameObject = _GetDialog("DialogAccessorySpeech");
		if (gameObject != null)
		{
			gameObject.gameObject.SetActive(true);
			gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
			gameObject.GetComponent<AccessorySpeechDialog>().SetUp(wears, onAccept, onCancel, onFinish);
		}
		else
		{
			Debug.LogError("DialogAccessorySpeech isn't found.");
		}
	}

	public void OpenDialogUpdateNyankoName(Character character, CharacterAccessoryManager accessory, Action<string> onComplete)
	{
		GameObject gameObject = _GetDialog("DialogUpdateNyankoName");
		if (gameObject == null)
		{
			Debug.LogError("DialogUpdateNyankoName isn't found.");
			return;
		}
		gameObject.gameObject.SetActive(true);
		gameObject.GetComponent<DialogBase>().PlayOpenAnimation("OpenDialog", gameObject.GetComponent<DialogBase>());
		gameObject.GetComponent<UpdateNyankoNameDialog>().SetUp(character, accessory, onComplete);
	}

	public void OpenDialogAccessoryCopy(AccessoryDialogBase dialog)
	{
		ToggleAccessoryCopyUI(true, dialog);
	}

	public void CloseAccessoryCopyUI()
	{
		ToggleAccessoryCopyUI(false, null);
	}

	public void ToggleAccessoryCopyUI(bool isEnable, AccessoryDialogBase dialog)
	{
		if (isEnable)
		{
			AccessoryCopyUI.sInstance.OpenUI(dialog);
		}
		else
		{
			AccessoryCopyUI.sInstance.CloseUI();
		}
		foreach (GameObject defaultUIPrefab in m_DefaultUIPrefabs)
		{
			if (m_HasPresent || !(defaultUIPrefab.name == "PresentBox"))
			{
				defaultUIPrefab.SetActive(!isEnable);
			}
		}
	}

	public void SetEventCurrencyUI()
	{
		if (EventController.IS_SNOOPY_COIN_CAMPAIGN)
		{
			ScreenPlacement component = m_PresentIcon.GetComponent<ScreenPlacement>();
			if (component != null)
			{
				component.m_ScreenPosition.y = -370f;
				component.Reposition();
			}
			m_EventCurrency.gameObject.SetActive(true);
			m_EventCurrency.color = Color.white;
			m_EventCurrencyIcon.scale = new Vector2(0.6f, 0.6f);
			m_EventCurrencyIcon.SetSprite(m_EventCurrencyIcon.atlas, m_EventCurrencyIcon.atlas.GetIndexByName("snoopy_coin"));
		}
		else if (EventController.IsFlowerPointEventEnable())
		{
			ScreenPlacement component2 = m_PresentIcon.GetComponent<ScreenPlacement>();
			if (component2 != null)
			{
				component2.m_ScreenPosition.y = -370f;
				component2.Reposition();
			}
			m_EventCurrency.gameObject.SetActive(true);
			m_EventCurrency.color = Color.white;
			m_EventCurrencyIcon.scale = new Vector2(1f, 1f);
			m_EventCurrencyIcon.SetSprite(m_EventCurrencyIcon.atlas, m_EventCurrencyIcon.atlas.GetIndexByName("flower_event_ui_picon"));
			if (EventCurrencyCounterManager.sInstance != null)
			{
				EventCurrencyCounterManager.sInstance.SetEventCurrencyText(FlowerPointEventController.I.m_SaveData.point.ToString());
			}
		}
		else if (EventController.IsExplorerPointEventEnable())
		{
			ScreenPlacement component3 = m_PresentIcon.GetComponent<ScreenPlacement>();
			if (component3 != null)
			{
				component3.m_ScreenPosition.y = -370f;
				component3.Reposition();
			}
			m_EventCurrency.gameObject.SetActive(true);
			m_EventCurrency.color = Color.white;
			m_EventCurrencyIcon.scale = new Vector2(1f, 1f);
			m_EventCurrencyIcon.SetSprite(m_EventCurrencyIcon.atlas, m_EventCurrencyIcon.atlas.GetIndexByName("tansaku_event_ui_picon"));
			if (EventCurrencyCounterManager.sInstance != null)
			{
				EventCurrencyCounterManager.sInstance.SetEventCurrencyText(ExplorerPointEventController.I.m_SaveData.point.ToString());
			}
		}
		else if (EventController.IsFunassyiPearTradeEnable())
		{
			ScreenPlacement component4 = m_PresentIcon.GetComponent<ScreenPlacement>();
			if (component4 != null)
			{
				component4.m_ScreenPosition.y = -370f;
				component4.Reposition();
			}
			m_EventCurrency.gameObject.SetActive(true);
			m_EventCurrency.color = Color.white;
			m_EventCurrencyIcon.scale = new Vector2(1f, 1f);
			SpriteUtility.SetSpriteFromName(m_EventCurrencyIcon, "IconUIAtlasFunashi");
			if (EventCurrencyCounterManager.sInstance != null)
			{
				EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PEARFUNASSYI).ToString());
			}
		}
		else if (EventController.IsPKidsCoinTradeEnable())
		{
			ScreenPlacement component5 = m_PresentIcon.GetComponent<ScreenPlacement>();
			if (component5 != null)
			{
				component5.m_ScreenPosition.y = -370f;
				component5.Reposition();
			}
			m_EventCurrency.gameObject.SetActive(true);
			m_EventCurrency.color = Color.white;
			m_EventCurrencyIcon.scale = new Vector2(0.6f, 0.6f);
			SpriteUtility.SetSpriteFromName(m_EventCurrencyIcon, "IconUIAtlasPKidsCoin");
			if (EventCurrencyCounterManager.sInstance != null)
			{
				EventCurrencyCounterManager.sInstance.SetEventCurrencyText(PlayerController.GetItemCount(ItemList.PKIDSCOIN).ToString());
			}
		}
		else
		{
			ScreenPlacement component6 = m_PresentIcon.GetComponent<ScreenPlacement>();
			if (component6 != null)
			{
				component6.m_ScreenPosition.y = -280f;
				component6.Reposition();
			}
			m_EventCurrency.gameObject.SetActive(false);
			m_EventCurrency.color = Color.white;
		}
	}

	public void DisableEventCurrencyUI()
	{
		if (!EventController.IsPKidsCoinTradeEnable())
		{
			m_EventCurrency.gameObject.SetActive(false);
			m_EventCurrency.color = Color.white;
		}
	}

	public void SetVisible(bool visible)
	{
		if (CatCount != null)
		{
			CatCount.gameObject.SetActive(visible);
		}
		if (Experience != null)
		{
			Experience.gameObject.SetActive(visible);
		}
		if (m_OrderLineButton != null)
		{
			if (visible)
			{
				if (!TutorialController.ButtonFlag2)
				{
					m_OrderLineButton.gameObject.SetActive(visible);
				}
			}
			else
			{
				m_OrderLineButton.gameObject.SetActive(visible);
			}
		}
		if (RubyCount != null)
		{
			RubyCount.gameObject.SetActive(visible);
		}
		if (m_ShopIcon != null)
		{
			if (visible)
			{
				if (!TutorialController.ButtonFlag1)
				{
					m_ShopIcon.transform.parent.gameObject.SetActive(visible);
				}
			}
			else
			{
				m_ShopIcon.transform.parent.gameObject.SetActive(visible);
			}
		}
		if (m_ShutterParent != null)
		{
			m_ShutterParent.transform.parent.gameObject.SetActive(visible);
		}
	}

	public void RegisterPopup(Popup popup)
	{
		popupList.Add(popup);
	}

	private void _ClosePopups()
	{
		foreach (Popup popup in popupList)
		{
			popup.Close();
		}
	}

	public static void FiendButtonOff()
	{
		Debug.Log("FiendButtonOff");
		sInstance.m_FriendButton.SetActive(false);
	}

	public static void FiendButtonOn()
	{
		Debug.Log("FiendButtonOn");
		sInstance.m_FriendButton.SetActive(false);
	}
}
