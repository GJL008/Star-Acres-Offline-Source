using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Nyanko;
using UnityEngine;

public class GameController : MonoBehaviour
{
	private class LateAction
	{
		public Action<object> func;

		public object argv;
	}

	private class ProductItemCompare : Comparer<ItemList>
	{
		public override int Compare(ItemList x, ItemList y)
		{
			ItemListParam.InnerClass[] param = sInstance.m_ItemList.Param;
			return param[(int)y].SellMoney - param[(int)x].SellMoney;
		}
	}

	public static GameController sInstance;

	public Camera m_MainCamera;

	public TouchController m_TouchController;

	public GameObject m_FieldObj;

	public GameObject m_FieldBox;

	public GameObject m_FlowerBedBox;

	public GameObject m_FlowerSeedBox;

	public GameObject m_DropEventItemBox;

	public GameObject m_TileBox;

	public GameObject m_RockBox;

	public GameObject m_BushBox;

	public GameObject m_ChickenCoopBox;

	public GameObject m_ApiaryBox;

	public GameObject m_CowPastureBox;

	public GameObject m_PigPenBox;

	public GameObject m_GameTextBox;

	public GameObject m_UICautionTextBox;

	public GameObject m_FacilityBox;

	private GameObject m_AmuseBox;

	public EventBoard m_EventBoard;

	public ItemListParam m_ItemList;

	public ItemPriceList m_ItemPriceListParam;

	public static Dictionary<ItemList, ItemPriceList.InnerClass> m_ItemPriceList;

	public LevelController m_LevelController;

	public OrderList m_OrderList;

	public SpecialPresentRateParam m_SpecialPresentRateList;

	public FishListParam m_FishList;

	public CharaAnimeOptionParam m_CharaAnimeOptionParam;

	public GameObject m_Tree;

	public GameObject m_TreeBox;

	public GameObject m_Game;

	public GameObject m_UI;

	private Dictionary<string, GameObject> m_ItemPrefabs = new Dictionary<string, GameObject>();


	private float m_CameraMoveDeltaTime;

	private float m_CameraMoveRate;

	private float m_CameraSizeDeltaTime;

	public Vector2 m_Screen;

	public Transform m_FocusObject;

	public long m_DeltaTime;

	public GameObject m_ValuableTreeBox;

	public GameObject m_BalloonCat;

	public GameObject m_StarRockBox;

	public long m_ResumeTime;

	public GameObject m_ShopExpParticle;

	public GameObject m_ShopExpHitParticle;

	public GameObject m_ShopLevelUpEffect;

	public GameObject m_ShopExpItemParticle;

	public GameObject m_ShopExpItemPoint;

	public GameObject m_OpenEffectsPrefab;

	private Vector3 m_ToCameraPos;

	private Vector3 m_FromCameraPos;

	public float m_ApproachCameraSize = 5f;

	public bool m_CameraMoveFlag;

	public bool m_CameraSizeFlag;

	public static Vector3 m_DiffCameraPosition;

	public DecoPartConnectManager m_ConnectDecoPart;

	public DecoPartConnectManager m_UnderConnectDecoPart;

	private bool m_SecondStartFlag = true;

	private long m_CreateStarRockTime;

	public int m_RockStarUniqueId;

	public GameObject m_RockStar;

	public GameObject m_CatFood;

	public GameObject m_FlowerSeed;

	public GameObject m_ExpStar;

	public GameObject m_FieldTree1;

	public GameObject m_FieldTree2;

	public GameObject m_FieldTree3;

	public GameObject m_FieldRock;

	public static bool m_Quit;

	public LocalNotificationManageer m_LocalNotification;

	public exAtlas[] itemAtlasList;

	public Material[] itemSimpleColorMaterialList;

	public int ROCKSTAR_MAX_COUNT = 3;

	public int ROCKSTAR_RESPAWN_TIME = 12;

	public static int GODDESSSTATUES_MAP_ID = 1034;

	public Color BLACK = Color.white;

	public Color BLACK2 = Color.white;

	public Color BROWN = Color.white;

	public Color RED = Color.white;

	public Color BLUE = Color.white;

	public Color YELLOW = Color.white;

	public Color PINK = Color.white;

	public Color PURPLE = Color.white;

	public Color DARKBLUE = Color.white;

	public Color GREEN = Color.white;

	public Color ORANGEFENCE = Color.white;

	public Color WHITETILE = Color.white;

	public Color PINKTILE = Color.white;

	public Color SAKURATILE = Color.white;

	public Color REDTILE = Color.white;

	public Color BROWNTILE = Color.white;

	public Color YELLOWTILE = Color.white;

	public Color ORANGETILE = Color.white;

	public Color BLUETILE = Color.white;

	public Color PURPLETILE = Color.white;

	public Color LIGHTBLUETILE = Color.white;

	public Color MINTTILE = Color.white;

	[SerializeField]
	public Color[] PINWHEELCOLOR;

	[SerializeField]
	public Color[] TIRECOLOR;

	[SerializeField]
	public Color[] GOTHICFENCECOLOR;

	[SerializeField]
	public Color[] PARKFENCECOLOR;

	[SerializeField]
	public Color[] BALLTOSSGAMECOLOR;

	[SerializeField]
	public Color[] HEARTFENCECOLOR;

	[SerializeField]
	public Color[] JAPANESETILE;

	[SerializeField]
	public Color[] MOSAICTILE;

	[SerializeField]
	private GameObject m_FieldText;

	private List<ObjectManager> m_FieldList = new List<ObjectManager>();

	private static readonly int LATE_ACT_CNT = 2;

	private static readonly int LATE_ACT_FRAME = 2;

	private List<LateAction> m_lateAction = new List<LateAction>();

	private int m_lateActionTime = LATE_ACT_FRAME;

	private List<int> m_lateMapIDs = new List<int>();

	public static bool BackToHome;

	public static bool DontOpenMoveFriendIslandDialog;

	private bool isGetMyIslandAccess;

	private Transform m_TargetAnimal;

	private Dictionary<string, ItemListParam.InnerClass> name2item = new Dictionary<string, ItemListParam.InnerClass>();

	private Dictionary<int, ItemListParam.InnerClass> objectId2item = new Dictionary<int, ItemListParam.InnerClass>();

	private static bool beforeIslandIsFriend;

	[SerializeField]
	private Material friendIslandAtlas;

	public GameObject AmuseBox
	{
		get
		{
			if (m_AmuseBox == null)
			{
				m_AmuseBox = new GameObject();
				m_AmuseBox.transform.parent = m_Game.transform;
				m_AmuseBox.transform.localPosition = Vector3.zero;
				m_AmuseBox.transform.localScale = Vector3.one;
				m_AmuseBox.transform.name = "AmuseBox";
			}
			return m_AmuseBox;
		}
	}

	public static bool InAdvancedBackup { get; private set; }

	public static void ResetStaticValues()
	{
		m_Quit = false;
	}

	public List<int> GetLateObjectMapIDs()
	{
		return m_lateMapIDs;
	}

	private void Awake()
	{
		sInstance = this;
		Application.targetFrameRate = 30;
		m_Screen = new Vector2(Screen.width, Screen.height);
		_InitializeItemTable();
		m_ItemPriceList = new Dictionary<ItemList, ItemPriceList.InnerClass>();
		ItemPriceList.InnerClass[] param = m_ItemPriceListParam.Param;
		foreach (ItemPriceList.InnerClass innerClass in param)
		{
			m_ItemPriceList.Add(innerClass.ObjectName, innerClass);
		}
		try
		{
			LocalNotificationPlugin.CancelAll();
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
	}

	public static bool IsStartBoot()
	{
		return Application.loadedLevelName == "Boot";
	}

	private void Start()
	{
		try
		{
			if (!IsStartBoot())
			{
				EL_Singleton<SoundManager>.GetInstance().StopBGM();
				if (!BackToHome || DontOpenMoveFriendIslandDialog)
				{
					EL_Singleton<SoundManager>.GetInstance().PlayBGM(BGMClips.BGM_Game_DL);
				}
				EL_Singleton<SoundManager>.GetInstance().SetBGMVolume(SoundManager.DefaultBGMVolume);
			}
		}
		catch (Exception message)
		{
			Debug.LogError(message);
		}
		try
		{
			if (PrefsAccessor.GetFirstActive())
			{
				SaveDataManager.Default();
				SaveDataManager.Load();
				FirstObjectSet();
				PrefsAccessor.SetFirstActive(true);
			}
			else
			{
				SaveDataManager.Load();
			}
		}
		catch (Exception ex)
		{
			UnityEngine.Debug.LogException(ex);
			if (FriendIslandController.In())
			{
				FriendIslandController.BackToHome(true);
				return;
			}
			SaveDataManager.LoadFinishFlag = false;
			SaveDataManager.SetDirty();
			UnityEngine.Debug.LogError("Local game load failed. Preserved data for recovery.");
			Application.Quit();
			return;
		}
		try
		{
			if (FriendIslandController.In() && FriendIslandController.IsCatFood)
			{
				CreateCatFood();
			}
		}
		catch (Exception message2)
		{
			Debug.LogError(message2);
		}
		try
		{
			if (FriendIslandController.In() && FriendIslandController.IsButterfly)
			{
				CreateFlowerSeed();
			}
		}
		catch (Exception message3)
		{
			Debug.LogError(message3);
		}
		try
		{
			CreateStarRock();
		}
		catch (Exception message4)
		{
			Debug.LogError(message4);
		}
		try
		{
			MapController.SetEmptyMapId();
		}
		catch (Exception message5)
		{
			Debug.LogError(message5);
		}
		try
		{
			CreateFreeCat();
		}
		catch (Exception message6)
		{
			Debug.LogError(message6);
		}
		try
		{
			ForceDispositionManager.Apply();
		}
		catch (Exception message7)
		{
			Debug.LogError(message7);
		}
		m_Quit = true;
		if (!FriendIslandController.In())
		{
			try
			{
				WebRequest.sInstance.WebRequestStart();
			}
			catch (Exception message8)
			{
				Debug.LogError(message8);
			}
			try
			{
				CheckPresentBox();
			}
			catch (Exception message9)
			{
				Debug.LogError(message9);
			}
			try
			{
				SetServerStatus();
			}
			catch (Exception message10)
			{
				Debug.LogError(message10);
			}
		}
		else
		{
			GameCamera.InstantMove(GameCamera.POSITION_SEASIDE, 10f);
		}
		try
		{
			AddPointManager.CountAddPointDecoparts();
		}
		catch (Exception message11)
		{
			Debug.LogError(message11);
		}
		if (!FriendIslandController.In() && !BackToHome)
		{
			SaveDataManager.Backup(SaveDataManager.GetSaveData());


		}
		if (FriendIslandController.In())
		{
			FunctionController.I.OnFriendSaveDataLoaded();
		}
		else
		{
			FunctionController.I.OnSaveDataLoaded();
		}
		VersionUpCheck();
		if (BackToHome)
		{
			if (!DontOpenMoveFriendIslandDialog)
			{
				UIController.OpenDialog("DialogMoveFriendIsland", true);
			}
			TutorialLine.StopTutorial = false;
			TutorialLine.StopTutorialByNews = false;
			BackToHome = false;
		}
		if (DontOpenMoveFriendIslandDialog)
		{
			DontOpenMoveFriendIslandDialog = false;
		}
		_ManageFriendAtlas();
		m_ResumeTime = GetNowTime();
		
		
		if (!FriendIslandController.In())
		{
			
		}
		if (!FriendIslandController.In())
		{
			FishingController.sInstance.m_FishingPoint.Initialize();
		}
		bool success = false;
		if (!ResourceManager.CheckDownLoadList(out success))
		{
			Singleton<ResourceManager>.I.DownloadVersionDicStart();
		}
	}

	public static void AdvancedBackup()
	{
		InAdvancedBackup = true;
		FriendIslandController.BackToHome();
	}

	public static void Restore(string userId, Action onSuccessed, Action<List<string>> onFaild)
	{
		Debug.Log("restore");
		Singleton<HTTPRequest2>.I.RequestAPI("/friendisland/getisland", HTTP.MakePostParams2("id", userId), (FriendIslandGetIslandModel result) =>
		{
			bool flag = false;
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				try
				{
					Nyanko.JSONSerializer.Deserialize<SaveDataModel>(result.saveData);
					PlayerPrefs.SetString("savedata", result.saveData);
					PlayerPrefs.SetString("savedata_backup", result.saveData);
					PrefsAccessor.SetFirstActive(true);
					PlayerPrefs.Save();
					flag = true;
				}
				catch (Exception)
				{
				}
			}
			if (flag)
			{
				if (onSuccessed != null)
				{
					onSuccessed();
				}
			}
			else if (onFaild != null)
			{
				onFaild(result.error);
			}
		}, () =>
		{
			onFaild(null);
		});
	}

	public static void CreateAdvancedAccount(string email, string password, string confirmPassword, string secretQuestionType, string secretQuestionAnswer, Action onSuccessed)
	{
		Singleton<HTTPRequest2>.I.RequestAPI("/register/createnyankoaccount", HTTP.MakePostParams2("email", email, "password", password, "confirmPassword", confirmPassword, "secretQuestionType", secretQuestionType, "secretQuestionAnswer", secretQuestionAnswer), (RegisterModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				onSuccessed();
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			Debug.LogError("SaveBackup. Request Error");
		});
	}

	public static void AuthAdvancedAccount(string email, string password, Action onSuccessed, Action<List<string>> onFaild)
	{
		string uniqueDeviceId = NetworkNative.getUniqueDeviceId();
		Singleton<HTTPRequest2>.I.RequestAPI("/register/authnyanko", HTTP.MakePostParams2("email", email, "password", password, "uniqueId", uniqueDeviceId), (RegisterModel result) =>
		{
			if (result.GetErrorCode() == ErrorCode.NON_ERROR)
			{
				Restore(result.userId.ToString(), onSuccessed, onFaild);
			}
			else
			{
				UIController.OpenNetworkErrorDialog(result.error);
			}
		}, () =>
		{
			Debug.LogError("SaveBackup. Request Error");
		});
	}

	private IEnumerator _BackupRoutine(string jsonData)
	{
		float delay = (InAdvancedBackup ? 0.2f : 1f);
		while (delay > 0f)
		{
			delay -= Time.deltaTime;
			yield return null;
		}
		if (!InAdvancedBackup)
		{
			SaveDataManager.Backup(jsonData);
			yield break;
		}
		SaveDataManager.Backup(jsonData, (bool suucess) =>
		{
			Action act = () =>
			{
				InAdvancedBackup = false;
			};
			if (suucess)
			{
				UIController.OpenOkDialogStartCoroutine("hoge", "ok", act);
			}
			else
			{
				UIController.OpenOkDialogStartCoroutine("huge", "error", act);
			}
		});
	}

	public static void OpenLogInBonus(bool isResume = false)
    {
        TutorialLine.StopTutorial = false;
        TutorialLine.StopTutorialByNews = false;
    }

	public static void SetServerStatus()
	{
		if (!FriendIslandController.In())
		{
			if (EventController.sInstance != null)
			{
				EventController.sInstance.ResetCampaignParameter();
			}
			ServerStatusController.sInstance.SetServerStatus();
		}
	}

	public void CheckPresentBox()
	{
	}

	public void SecondStart()
	{
		m_UnderConnectDecoPart.AllDecoPartCheck();
		m_ConnectDecoPart.AllDecoPartCheck();

	}

	private void Update()
	{
		bool flag = true;
		if (ShopDialog.sInstance != null && ShopDialog.sInstance.GetState() == PanelState.OPENED)
		{
			flag = false;
		}
		if (m_lateAction.Count > 0 && flag)
		{
			m_lateActionTime--;
			if (m_lateActionTime <= 0)
			{
				List<LateAction> list = new List<LateAction>();
				for (int i = 0; i < LATE_ACT_CNT && i < m_lateAction.Count; i++)
				{
					m_lateAction[i].func(m_lateAction[i].argv);
					list.Add(m_lateAction[i]);
					if (m_lateMapIDs.Contains((int)m_lateAction[i].argv))
					{
						m_lateMapIDs.Remove((int)m_lateAction[i].argv);
					}
				}
				foreach (LateAction item in list)
				{
					m_lateAction.Remove(item);
				}
				if (m_lateAction.Count <= 0)
				{
					m_UnderConnectDecoPart.AllDecoPartCheck();
					m_ConnectDecoPart.AllDecoPartCheck();
				}
				m_lateActionTime = LATE_ACT_FRAME;
			}
		}
		if (m_SecondStartFlag)
		{
			SecondStart();
			m_SecondStartFlag = false;
		}
		if (m_CameraMoveFlag)
		{
			m_CameraMoveDeltaTime += Time.deltaTime;
			if (m_CameraMoveDeltaTime >= 1f)
			{
				m_CameraMoveDeltaTime = 1f;
				m_CameraMoveFlag = false;
			}
			CameraMove();
			if (m_CameraMoveDeltaTime == 1f)
			{
				m_CameraMoveDeltaTime = 0f;
			}
		}
		if (m_CameraSizeFlag)
		{
			m_CameraSizeDeltaTime += Time.deltaTime;
			if (m_CameraSizeDeltaTime >= 1f)
			{
				m_CameraSizeDeltaTime = 1f;
				m_CameraSizeFlag = false;
			}
			CameraSize();
			if (m_CameraSizeDeltaTime == 1f)
			{
				m_CameraSizeDeltaTime = 0f;
				m_CameraMoveRate = 1f;
				m_CameraMoveFlag = true;
			}
		}
		if (m_Quit && Input.GetKeyDown(KeyCode.Escape) && Singleton<DialogManager>.I.ForefrontPanel == null && !UIController.IsOpenProcessingFacilityUI())
		{
			if (TouchController.GetMovingModeFlag() && TouchController.sInstance.GetPurchaseFlag())
			{
				TouchController.sInstance.SetPurchaseFlag(false);
				TouchController.SetRubyRubyPurchaseFlag(false);
			}
			Native.applicationQuit();
		}
		if (PlayerController.GetLvUpFlag() && IsTouchFree())
		{
			UIController.OpenDialog("DialogLevelUp");
			EL_Singleton<SoundManager>.GetInstance().PlayJingle(SoundManager.JINGLE.LevelUp);
		}
	}

	public void GetMyIslandSuccess()
	{
		UIController.OpenDialog("DialogLineMatchingMenu");
		isGetMyIslandAccess = false;
	}

	public void GetMyIslandfailed()
	{
		Debug.Log("GetMyIslandfailedError");
		UIController.OpenOkDialogStartCoroutine(string.Empty, GameString.GetString("INVITE_MYISLAND_ERROR_TEXT1"), null);
		isGetMyIslandAccess = false;
	}

	public bool checkRod1(ItemList rod)
	{
		ItemListParam.InnerClass[] param = sInstance.m_ItemList.Param;
		List<ItemListParam.InnerClass> list = param.Where((ItemListParam.InnerClass c) => c.ShopType == ShopType.FISHINGROD).ToList();
		ItemListParam.InnerClass innerClass = param.FirstOrDefault((ItemListParam.InnerClass c) => c.ObjectName == rod);
		for (int num = 0; num < list.Count; num++)
		{
			FishingRodParam.Param rodParam = FishingController.GetRodParam(list[num].ObjectName);
			if (rodParam != null && rodParam.UnlockFishingLevel <= FishingController.GetLevel() && rod != list[num].ObjectName && innerClass.WaitTime < list[num].WaitTime)
			{
				return true;
			}
		}
		return false;
	}

	public bool checkRod2(ItemList rod)
	{
		ItemListParam.InnerClass[] param = sInstance.m_ItemList.Param;
		List<ItemListParam.InnerClass> list = param.Where((ItemListParam.InnerClass c) => c.ShopType == ShopType.FISHINGROD).ToList();
		ItemListParam.InnerClass innerClass = param.FirstOrDefault((ItemListParam.InnerClass c) => c.ObjectName == rod);
		for (int num = 0; num < list.Count; num++)
		{
			if (FishingController.GetRodBuyStatus(list[num].ObjectName.ToString()) && rod != list[num].ObjectName)
			{
				FishingRodParam.Param rodParam = FishingController.GetRodParam(list[num].ObjectName);
				if (rodParam != null && innerClass.WaitTime < list[num].WaitTime)
				{
					return true;
				}
			}
		}
		return false;
	}

	public IEnumerator CheckLineMatching()
	{
		yield return new WaitForSeconds(1f);
		while (LINEMatching.CheckLineMatchingToken())
		{
			if (BootController.sInstance != null)
			{
				if (BootController.sInstance.m_opening == null && Singleton<DialogManager>.I.ForefrontPanel == null && !isGetMyIslandAccess)
				{
					isGetMyIslandAccess = true;
					WebRequest.sInstance.GetMyIsland((FriendMyIslandModel result) =>
					{
						GetMyIslandSuccess();
					}, () =>
					{
						GetMyIslandfailed();
					}, true);
				}
			}
			else if (Singleton<DialogManager>.I.ForefrontPanel == null && !isGetMyIslandAccess)
			{
				isGetMyIslandAccess = true;
				WebRequest.sInstance.GetMyIsland((FriendMyIslandModel result) =>
				{
					GetMyIslandSuccess();
				}, () =>
				{
					GetMyIslandfailed();
				}, true);
			}
			yield return null;
		}
	}

	public int GetBeachOrder()
	{
		return 0;
	}

	public GameObject GetItemPrefab(string prefabName)
	{
		if (m_ItemPrefabs.ContainsKey(prefabName))
		{
			return m_ItemPrefabs[prefabName];
		}
		GameObject gameObject = Resources.Load(prefabName) as GameObject;
		if (gameObject != null)
		{
			m_ItemPrefabs.Add(prefabName, gameObject);
		}
		return gameObject;
	}

	public List<KeyValuePair<string, GameObject>> GetItemPrefabList()
	{
		List<KeyValuePair<string, GameObject>> list = new List<KeyValuePair<string, GameObject>>();
		foreach (KeyValuePair<string, GameObject> itemPrefab in m_ItemPrefabs)
		{
			list.Add(itemPrefab);
		}
		return list;
	}

	public ObjectManager ItemPurchase(ItemList item, bool ruby = false, bool hasTurned = false, int initMapId = -1)
	{
		string text = item.ToString();
		bool flag = false;
		int num = 0;
		GetItemPrefab(ItemList.FIELD.ToString());
		GetItemPrefab(ItemList.FLOWERBED.ToString());
		GetItemPrefab(ItemList.CHICKENCOOP.ToString());
		GetItemPrefab(ItemList.APIARY.ToString());
		GetItemPrefab(ItemList.COWPASTURE.ToString());
		GetItemPrefab(ItemList.PIGPEN.ToString());
		GetItemPrefab(ItemList.BANANATREE.ToString());
		GetItemPrefab(ItemList.APPLETREE.ToString());
		GetItemPrefab(ItemList.CACAOTREE.ToString());
		GetItemPrefab(ItemList.COCONUTTREE.ToString());
		GetItemPrefab(ItemList.FIELD.ToString());
		GetItemPrefab(ItemList.PEARTREE.ToString());
		List<KeyValuePair<string, GameObject>> itemPrefabList = GetItemPrefabList();
		for (int i = 0; i < itemPrefabList.Count; i++)
		{
			GameObject itemPrefab = GetItemPrefab(text);
			if (!(itemPrefab != null))
			{
				continue;
			}
			flag = true;
			Debug.Log("m_ItemPrefabs:" + itemPrefab);
			GameObject gameObject = UnityEngine.Object.Instantiate(itemPrefab);
			gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
			DecoPartConnect component = gameObject.GetComponent<DecoPartConnect>();
			DecoPartTile component2 = gameObject.GetComponent<DecoPartTile>();
			ShopType shopType = m_ItemList.Param[(int)item].ShopType;
			switch (item)
			{
			case ItemList.FIELD:
			{
				FieldManager component10 = gameObject.GetComponent<FieldManager>();
				if (component10 != null)
				{
					component10.m_State = FieldManager.FieldState.NONE;
					component10.m_FieldId = m_FieldBox.transform.childCount;
					component10.m_GrowItem = ItemList.NONE;
				}
				gameObject.transform.parent = m_FieldBox.transform;
				break;
			}
			case ItemList.FLOWERBED:
			{
				FlowerBedManager component7 = gameObject.GetComponent<FlowerBedManager>();
				if (component7 != null)
				{
					component7.m_GrowState = FlowerBedManager.GrowState.NONE;
					component7.m_FieldId = m_FlowerBedBox.transform.childCount;
					component7.m_GrowItem = ItemList.NONE;
				}
				gameObject.transform.parent = m_FlowerBedBox.transform;
				break;
			}
			case ItemList.CHICKENCOOP:
			{
				DomesticAnimalManager component9 = gameObject.GetComponent<DomesticAnimalManager>();
				if (component9 != null)
				{
					component9.m_DomesticAnimalProperId = m_ChickenCoopBox.transform.childCount;
					component9.transform.parent = m_ChickenCoopBox.transform;
				}
				break;
			}
			case ItemList.APIARY:
			{
				DomesticAnimalManager component5 = gameObject.GetComponent<DomesticAnimalManager>();
				if (component5 != null)
				{
					component5.m_DomesticAnimalProperId = m_ApiaryBox.transform.childCount;
					component5.transform.parent = m_ApiaryBox.transform;
				}
				break;
			}
			case ItemList.COWPASTURE:
			{
				DomesticAnimalManager component6 = gameObject.GetComponent<DomesticAnimalManager>();
				if (component6 != null)
				{
					component6.m_DomesticAnimalProperId = m_CowPastureBox.transform.childCount;
					component6.transform.parent = m_CowPastureBox.transform;
				}
				break;
			}
			case ItemList.PIGPEN:
			{
				DomesticAnimalManager component8 = gameObject.GetComponent<DomesticAnimalManager>();
				if (component8 != null)
				{
					component8.m_DomesticAnimalProperId = m_PigPenBox.transform.childCount;
					component8.transform.parent = m_PigPenBox.transform;
				}
				break;
			}
			case ItemList.BANANATREE:
			case ItemList.APPLETREE:
			case ItemList.CACAOTREE:
			case ItemList.COCONUTTREE:
			case ItemList.PEARTREE:
				gameObject.transform.parent = m_ValuableTreeBox.transform;
				break;
			default:
				if (component != null)
				{
					gameObject.transform.parent = m_ConnectDecoPart.transform;
					if (MapController.IsRoadObject(item))
					{
						gameObject.transform.parent = m_UnderConnectDecoPart.transform;
					}
				}
				else if (component2 != null)
				{
					gameObject.transform.parent = m_TileBox.transform;
				}
				else if (shopType == ShopType.BUILDING)
				{
					ProcessingFacilityManager component3 = gameObject.GetComponent<ProcessingFacilityManager>();
					if (component3 != null)
					{
						component3.PurchaseSet();
						component3.transform.parent = m_FacilityBox.transform;
						break;
					}
					AmuseBuildingManager component4 = gameObject.GetComponent<AmuseBuildingManager>();
					if (component4 != null)
					{
						component4.PurchaseSet();
						component4.transform.parent = AmuseBox.transform;
					}
				}
				else
				{
					gameObject.transform.parent = m_Game.transform;
				}
				break;
			}
			int mapId = -1;
			if (initMapId == -1)
			{
				Vector3 vector = m_TouchController.CheckNearPoint(m_MainCamera.transform.position);
				for (int j = 0; j < MapController.m_MapGrid.Length; j++)
				{
					if (MapController.m_MapGrid[j].m_MapPoint == vector)
					{
						mapId = j;
					}
				}
			}
			else
			{
				mapId = initMapId;
			}
			ObjectManager component11 = gameObject.GetComponent<ObjectManager>();
			if (component11 != null)
			{
				component11.SpriteLoad(false);
				component11.m_MapId = mapId;
				component11.m_Item = item;
				component11.m_ObjectType = (int)item;
				component11.m_OldMapId = -1;
				if (hasTurned)
				{
					component11.ObjectTurn();
				}
				gameObject.transform.localPosition = new Vector3(MapController.m_MapGrid[component11.m_MapId].m_MapPoint.x, MapController.m_MapGrid[component11.m_MapId].m_MapPoint.y - 1f, MapController.m_MapGrid[component11.m_MapId].m_MapPoint.y - 10f);
				if (!m_FieldList.Contains(component11))
				{
					m_FieldList.Add(component11);
				}
			}
			TouchController.sInstance.ItemDisposition(gameObject, true, ruby);
			if (item == ItemList.FIELD && num < 3 && !ForceDispositionManager.IsEnded)
			{
				i--;
				num++;
				continue;
			}
			return component11;
		}
		Debug.LogError("Not found " + text + " prefab in GameController's prefab list.");
		return null;
	}

	public ObjectManager ItemReposit(ItemList item, bool hasTurned = false, int initMapId = -1)
	{
		string prefabName = item.ToString();
		GameObject itemPrefab = GetItemPrefab(prefabName);
		if (itemPrefab != null)
		{
			Debug.LogError("ItemPrefabs Exist");
			GameObject gameObject = UnityEngine.Object.Instantiate(itemPrefab);
			gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
			DecoPartConnect component = gameObject.GetComponent<DecoPartConnect>();
			DecoPartTile component2 = gameObject.GetComponent<DecoPartTile>();
			int mapId = -1;
			if (initMapId == -1)
			{
				Vector3 vector = m_TouchController.CheckNearPoint(m_MainCamera.transform.position);
				for (int i = 0; i < MapController.m_MapGrid.Length; i++)
				{
					if (MapController.m_MapGrid[i].m_MapPoint == vector)
					{
						mapId = i;
					}
				}
			}
			else
			{
				mapId = initMapId;
			}
			gameObject.transform.parent = m_Game.transform;
			if (gameObject.name == "FIELD")
			{
				gameObject.transform.parent = m_FieldBox.transform;
			}
			if (gameObject.name == "FLOWERBED")
			{
				gameObject.transform.parent = m_FlowerBedBox.transform;
			}
			if (component != null)
			{
				gameObject.transform.parent = m_ConnectDecoPart.transform;
				if (MapController.IsRoadObject(item))
				{
					gameObject.transform.parent = m_UnderConnectDecoPart.transform;
				}
			}
			else if (component2 != null)
			{
				gameObject.transform.parent = m_TileBox.transform;
			}
			ObjectManager component3 = gameObject.GetComponent<ObjectManager>();
			if (component3 != null)
			{
				component3.SetBuySelectFlag();
				component3.SpriteLoad(false);
				component3.m_MapId = mapId;
				component3.m_Item = item;
				component3.m_ObjectType = (int)item;
				component3.m_OldMapId = -1;
				if (hasTurned)
				{
					component3.ObjectTurn();
				}
				if (!m_FieldList.Contains(component3))
				{
					m_FieldList.Add(component3);
				}
				gameObject.transform.localPosition = new Vector3(MapController.m_MapGrid[component3.m_MapId].m_MapPoint.x, MapController.m_MapGrid[component3.m_MapId].m_MapPoint.y - 1f, MapController.m_MapGrid[component3.m_MapId].m_MapPoint.y - 10f);
			}
			TouchController.sInstance.ItemDisposition(gameObject, false, false);
			return component3;
		}
		return null;
	}

	public void AccessoryReposit(ItemList item, Vector3? setPos = null)
	{
		string itemName = item.ToString();
		GameObject value = m_ItemPrefabs.FirstOrDefault((KeyValuePair<string, GameObject> c) => c.Value.name == itemName).Value;
		if (value != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(value);
			gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
			int num = -1;
			Vector3 mapCenterPos = m_TouchController.CheckNearPoint(m_MainCamera.transform.position);
			num = MapController.m_MapGrid.FirstOrDefault((MapGridController c) => c.m_MapPoint == mapCenterPos).m_MapId;
			gameObject.transform.parent = m_Game.transform;
			Vector3 localPosition = m_TouchController.CheckNearPoint((!setPos.HasValue) ? new Vector3(mapCenterPos.x, mapCenterPos.y - 1f, mapCenterPos.y - 5f) : setPos.Value);
			gameObject.transform.localPosition = localPosition;
			ObjectManager component = gameObject.GetComponent<ObjectManager>();
			if (component != null)
			{
				component.m_MapId = num;
				component.m_Item = item;
				component.m_ObjectType = (int)item;
				component.m_OldMapId = -1;
			}
		}
	}

	public void NyankoPurchase()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_BalloonCat);
		gameObject.transform.parent = m_Game.transform;
	}

	public void ShopExtendPurchase()
	{
		StartCoroutine(ExtendShopAnimation(TutorialController.sInstance.m_CatHouse.transform));
	}

	private IEnumerator ExtendShopAnimation(Transform shop)
	{
		TouchController.m_TouchableFlag = false;
		TutorialController.sInstance.SetMoveCamera(shop.position + new Vector3(0f, 6f, 0f), 8f);
		UIController.sInstance.ShowClackerParticle();
		shop.localPosition += new Vector3(0f, 0f, -300f);
		GameObject effect = UnityEngine.Object.Instantiate(sInstance.m_OpenEffectsPrefab);
		effect.transform.parent = shop;
		effect.transform.position = shop.position + new Vector3(0f, 3f, 3f);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.DRUMROLL);
		yield return new WaitForSeconds(5f);
		OrderShopPositionManager.sInstance.SetShop();
		shop.localPosition += new Vector3(0f, 0f, 300f);
		UIController.InstantiateParticle(UIController.sInstance.m_ColorfulStarParticle, shop, new Vector3(0f, 0f, 5f), 1.5f);
		yield return new WaitForSeconds(2f);
		iTween.ScaleTo(m_ShopLevelUpEffect, iTween.Hash("scale", Vector3.zero, "time", 0.5f, "easetype", "easeInBack", "oncompleate", "ShopLevelEffectOnCompleate", "oncompleatetarget", base.gameObject));
		UIController.sInstance.HideClackerParticle();
		ShopDialog.m_BuyExtendShop = false;
		TouchController.m_TouchableFlag = true;
		UnityEngine.Object.Destroy(effect);
	}

	private void ShopLevelEffectOnStart()
	{
		m_ShopLevelUpEffect.transform.localScale = Vector3.zero;
	}

	private void ShopLevelEffectOnCompleate()
	{
		m_ShopLevelUpEffect.SetActive(false);
		m_ShopLevelUpEffect.transform.localScale = Vector3.zero;
	}

	public void ActivateAnimal(ItemList itemList)
	{
		Transform transform = null;
		switch (itemList)
		{
		case ItemList.CHICKEN:
			transform = m_ChickenCoopBox.transform;
			break;
		case ItemList.BEE:
			transform = m_ApiaryBox.transform;
			break;
		case ItemList.COW:
			transform = m_CowPastureBox.transform;
			break;
		case ItemList.PIG:
			transform = m_PigPenBox.transform;
			break;
		}
		Debug.Log("animalBox:" + transform);
		foreach (Transform item in transform)
		{
			DomesticAnimalManager component = item.GetComponent<DomesticAnimalManager>();
			if (!(component != null))
			{
				continue;
			}
			for (int i = 0; i < transform.childCount; i++)
			{
				if (component.m_DomesticAnimalProperId == i && !component.IsActiveAnimalFull())
				{
					m_TargetAnimal = component.transform;
					Debug.Log("properId:" + i);
					break;
				}
			}
		}
		if (m_TargetAnimal != null)
		{
			_SetCameraMove(m_TargetAnimal.transform.position + new Vector3(0f, 3f, 0f));
			StartCoroutine(AnimalPurchaseWait());
		}
	}

	private void _SetCameraMove(Vector3 to, float moveRate = 5f)
	{
		m_CameraMoveRate = moveRate;
		m_CameraMoveFlag = true;
		m_FromCameraPos = m_MainCamera.transform.position;
		m_ToCameraPos = new Vector3(to.x, to.y, m_FromCameraPos.z);
	}

	private IEnumerator AnimalPurchaseWait()
	{
		while (m_CameraMoveFlag)
		{
			yield return null;
		}
		DomesticAnimalManager domesticAnimal = m_TargetAnimal.GetComponent<DomesticAnimalManager>();
		if (domesticAnimal != null)
		{
			domesticAnimal.ActivateAnimal();
		}
	}

	public void MapSet(AnimalShedModel animalShedModel)
	{
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		for (int i = 0; i < MapController.m_MapGrid.Length; i++)
		{
			list.Add(MapController.m_MapGrid[i].m_ObjectType);
		}
		List<int> list3 = new List<int>();
		list3.Add(13);
		list3.Add(14);
		list3.Add(15);
		list3.Add(16);
		list3.Add(17);
		list3.Add(38);
		list3.Add(40);
		list3.Add(41);
		list3.Add(42);
		list3.Add(411);
		for (int j = 0; j < MapController.m_MapGrid.Length; j++)
		{
			if (j == 764 && MapController.m_MapGrid[j].m_TileType == -1)
			{
				MapController.m_MapGrid[j].m_TileType = -1100;
			}
			if (MapController.sInstance.m_BrokenStaircase.HasOpenedStaircase())
			{
				switch (j)
				{
				case 1004:
				case 1033:
				case 1034:
				case 1035:
				case 1064:
					if (MapController.m_MapGrid[j].m_TileType == -1100)
					{
						MapController.m_MapGrid[j].m_TileType = -1;
					}
					break;
				}
			}
			else
			{
				switch (j)
				{
				case 1004:
				case 1033:
				case 1034:
				case 1035:
				case 1064:
					if (MapController.m_MapGrid[j].m_TileType == -1)
					{
						MapController.m_MapGrid[j].m_TileType = -1100;
					}
					break;
				}
			}
			if (MapController.m_MapGrid[j].m_TileType == -1 && (MapController.m_MapGrid[j].m_ObjectType == -1000 || MapController.m_MapGrid[j].m_ObjectType == -1001 || MapController.m_MapGrid[j].m_ObjectType == -1002 || MapController.m_MapGrid[j].m_ObjectType == -1003 || MapController.m_MapGrid[j].m_ObjectType == -1004 || MapController.m_MapGrid[j].m_ObjectType == -1005 || MapController.m_MapGrid[j].m_ObjectType == 411))
			{
				list2.Add(-1100);
				MapController.m_MapGrid[j].m_TileType = -1100;
			}
			else
			{
				list2.Add(MapController.m_MapGrid[j].m_TileType);
			}
			if (!list3.Contains(Math.Abs(MapController.m_MapGrid[j].m_ObjectType)) && MapController.m_MapGrid[j].m_TileType == -1100 && MapController.m_MapGrid[j].m_ObjectType != -1000 && MapController.m_MapGrid[j].m_ObjectType != -1001 && MapController.m_MapGrid[j].m_ObjectType != -1002 && MapController.m_MapGrid[j].m_ObjectType != -1003 && MapController.m_MapGrid[j].m_ObjectType != -1004 && MapController.m_MapGrid[j].m_ObjectType != -1005 && j != 764 && j != 1004 && j != 1033 && j != 1035 && j != 1064 && j != 1034)
			{
				MapController.m_MapGrid[j].m_TileType = -1;
			}
		}
		Dictionary<ItemList, bool> dictionary = new Dictionary<ItemList, bool>();
		dictionary.Add(ItemList.BAKERY, false);
		dictionary.Add(ItemList.DAIRY, false);
		dictionary.Add(ItemList.FRYER, false);
		dictionary.Add(ItemList.SMOKING, false);
		dictionary.Add(ItemList.GRILL, false);
		dictionary.Add(ItemList.BLENDER, false);
		dictionary.Add(ItemList.POT, false);
		dictionary.Add(ItemList.ICECREAMMAKER, false);
		dictionary.Add(ItemList.KITCHEN, false);
		dictionary.Add(ItemList.CAKEOVEN, false);
		dictionary.Add(ItemList.TOFUFACTORY, false);
		dictionary.Add(ItemList.STEAMER, false);
		dictionary.Add(ItemList.HAMBURGERSHOP, false);
		dictionary.Add(ItemList.PANCAKESHOP, false);
		dictionary.Add(ItemList.SMOOTHIE, false);
		dictionary.Add(ItemList.BREADFACTORY, false);
		dictionary.Add(ItemList.BBQGRILL, false);
		dictionary.Add(ItemList.SUSHISHOP, false);
		dictionary.Add(ItemList.SANDWICHFACTORY, false);
		dictionary.Add(ItemList.ODENSTAND, false);
		dictionary.Add(ItemList.RYOTEI, false);
		for (int k = 0; k < list.Count; k++)
		{
			int itemId = list[k];
			if (0 > itemId || itemId >= m_ItemList.Param.Length || itemId == -1002)
			{
				continue;
			}
			if (dictionary.ContainsKey((ItemList)itemId))
			{
				if (dictionary[(ItemList)itemId])
				{
					MapController.m_MapGrid[k].m_ObjectType = -1;
					continue;
				}
				dictionary[(ItemList)itemId] = true;
			}
			string itemName = m_ItemList.Param[itemId].ObjectName.ToString();
			bool tileDecoPartsFlag = m_ItemList.Param[itemId].TileDecoPartsFlag;
			GameObject itemObj = GetItemPrefab(itemName);
			if (tileDecoPartsFlag && itemObj != null)
			{
				MapController.m_MapGrid[k].m_ObjectType = -1;
				list2[k] = itemId;
			}
			if (tileDecoPartsFlag || !(itemObj != null))
			{
				continue;
			}
			if (m_ItemList.Param[itemId].ShopType == ShopType.DECORATION || m_ItemList.Param[itemId].ShopType == ShopType.SEASON || m_ItemList.Param[itemId].ShopType == ShopType.NONSEASON)
			{
				m_lateAction.Add(new LateAction
				{
					argv = k,
					func = (object o) =>
					{
						int mapId = (int)o;
						CreateItemObject(itemObj, itemId, mapId, itemName);
					}
				});
				SetTempMapData(itemId, k, itemName);
				m_lateMapIDs.Add(k);
			}
			else
			{
				CreateItemObject(itemObj, itemId, k, itemName);
			}
		}
		for (int num = 0; num < list2.Count; num++)
		{
			int itemId2 = list2[num];
			if (0 > itemId2 || itemId2 >= m_ItemList.Param.Length || itemId2 == -1002)
			{
				continue;
			}
			string text = m_ItemList.Param[itemId2].ObjectName.ToString();
			GameObject itemPrefab = GetItemPrefab(text);
			if (m_ItemList.Param[itemId2].TileDecoPartsFlag && itemPrefab != null)
			{
				m_lateAction.Add(new LateAction
				{
					argv = num,
					func = (object o) =>
					{
						int mapId = (int)o;
						CreateTileObject(itemPrefab, itemId2, mapId);
					}
				});
				SetTempMapData(itemId2, num, text, true);
				m_lateMapIDs.Add(num);
			}
		}
		MapController.SetEmptyMapId();
	}

	private void CreateItemObject(GameObject itemObj, int itemId, int mapId, string itemName)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(itemObj);
		gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
		switch (itemName)
		{
		case "FIELD":
		{
			FieldManager component6 = gameObject.GetComponent<FieldManager>();
			if (component6 != null)
			{
				component6.m_FieldId = m_FieldBox.transform.childCount;
				component6.transform.parent = m_FieldBox.transform;
			}
			break;
		}
		case "FLOWERBED":
		{
			FlowerBedManager component2 = gameObject.GetComponent<FlowerBedManager>();
			if (component2 != null)
			{
				component2.m_FieldId = m_FlowerBedBox.transform.childCount;
				component2.transform.parent = m_FlowerBedBox.transform;
			}
			break;
		}
		case "CHICKENCOOP":
		{
			DomesticAnimalManager component4 = gameObject.GetComponent<DomesticAnimalManager>();
			if (component4 != null)
			{
				component4.transform.parent = m_ChickenCoopBox.transform;
			}
			break;
		}
		case "APIARY":
		{
			DomesticAnimalManager component7 = gameObject.GetComponent<DomesticAnimalManager>();
			if (component7 != null)
			{
				component7.transform.parent = m_ApiaryBox.transform;
			}
			break;
		}
		case "COWPASTURE":
		{
			DomesticAnimalManager component5 = gameObject.GetComponent<DomesticAnimalManager>();
			if (component5 != null)
			{
				component5.transform.parent = m_CowPastureBox.transform;
			}
			break;
		}
		case "PIGPEN":
		{
			DomesticAnimalManager component3 = gameObject.GetComponent<DomesticAnimalManager>();
			if (component3 != null)
			{
				component3.transform.parent = m_PigPenBox.transform;
			}
			break;
		}
		case "BANANATREE":
		case "APPLETREE":
		case "CACAOTREE":
		case "COCONUTTREE":
		case "PEARTREE":
		{
			TreeManager component = gameObject.GetComponent<TreeManager>();
			if (component != null)
			{
				component.transform.parent = m_ValuableTreeBox.transform;
			}
			break;
		}
		case "ROCK":
			gameObject.transform.parent = m_RockBox.transform;
			gameObject.GetComponent<MeshCollider>().enabled = MapController.m_MapGrid[mapId].m_IsExtended;
			break;
		case "ROCKSTAR":
			gameObject.transform.parent = m_StarRockBox.transform;
			gameObject.GetComponent<MeshCollider>().enabled = MapController.m_MapGrid[mapId].m_IsExtended;
			break;
		case "GODDESSSTATUES":
			gameObject.transform.parent = m_Game.transform;
			gameObject.GetComponent<MeshCollider>().enabled = MapController.m_MapGrid[mapId].m_IsExtended;
			break;
		case "FLOWERPINK":
			gameObject.transform.parent = m_Game.transform;
			gameObject.GetComponent<MeshCollider>().enabled = MapController.m_MapGrid[mapId].m_IsExtended;
			break;
		case "TREE1":
		case "TREE2":
		case "TREE3":
			gameObject.transform.parent = m_TreeBox.transform;
			gameObject.GetComponent<MeshCollider>().enabled = MapController.m_MapGrid[mapId].m_IsExtended;
			break;
		case "SLOPE":
			gameObject.transform.parent = m_Game.transform;
			gameObject.GetComponent<Slope>().enabled = MapController.m_MapGrid[mapId].m_IsExtended;
			break;
		default:
			gameObject.transform.parent = m_Game.transform;
			break;
		}
		ProcessingFacilityManager component8 = gameObject.GetComponent<ProcessingFacilityManager>();
		if (component8 != null)
		{
			component8.transform.parent = m_FacilityBox.transform;
		}
		AmuseBuildingManager component9 = gameObject.GetComponent<AmuseBuildingManager>();
		if (component9 != null)
		{
			component9.transform.parent = AmuseBox.transform;
		}
		DecoPartConnect component10 = gameObject.GetComponent<DecoPartConnect>();
		if (component10 != null)
		{
			gameObject.transform.parent = m_ConnectDecoPart.transform;
			if (MapController.IsRoadObject((ItemList)itemId))
			{
				gameObject.transform.parent = m_UnderConnectDecoPart.transform;
			}
		}
		ObjectManager component11 = gameObject.GetComponent<ObjectManager>();
		if (component11 != null)
		{
			component11.SpriteLoad(false);
			component11.m_OldMapId = -1;
			component11.SetOnMap(mapId, itemId);
			if (PlayerController.GetTurnObjectMapId().Contains(component11.m_MapId))
			{
				component11.ObjectTurn();
			}
			if (!m_FieldList.Contains(component11))
			{
				m_FieldList.Add(component11);
			}
		}
	}

	private void CreateTileObject(GameObject itemPrefab, int itemId, int mapId)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(itemPrefab);
		DecoPartTile component = gameObject.GetComponent<DecoPartTile>();
		if (!(component != null))
		{
			return;
		}
		gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
		gameObject.transform.parent = m_TileBox.transform;
		ObjectManager component2 = gameObject.GetComponent<ObjectManager>();
		if (component2 != null)
		{
			component2.SpriteLoad(false);
			component2.m_OldMapId = -1;
			component2.SetOnMap(mapId, itemId);
			if (PlayerController.GetTurnTileMapId().Contains(component2.m_MapId))
			{
				component2.ObjectTurn();
			}
			if (!m_FieldList.Contains(component2))
			{
				m_FieldList.Add(component2);
			}
		}
	}

	private void SetTempMapData(int objType, int mapId, string objName, bool isTile = false)
	{
		int size = EdgeLength(GetDiamondSide((ItemList)objType));
		MapController.SetObjectType(mapId, size, objType, null, objName, (ItemList)objType, isTile);
	}

	private int EdgeLength(int diamondSize)
	{
		int i;
		for (i = 1; i * i < diamondSize; i++)
		{
		}
		return i;
	}

	private void CreateFreeCat()
	{
		CatController.ReductionCharaId();
		int nyankoCount = PlayerController.GetAllCatCount() - PlayerController.GetWarkingCatCount();
		CatController.CreateFreeCats(nyankoCount);
	}

	public void FirstObjectSet()
	{
		int num = 0;
		int num2 = 0;
		GetItemPrefab("FIELD");
		GetItemPrefab("CHICKENCOOP");
		GetItemPrefab("ROCK");
		GetItemPrefab("TREE1");
		GetItemPrefab("TREE2");
		GetItemPrefab("TREE3");
		GetItemPrefab("GODDESSSTATUES");
		GetItemPrefab("FLOWERPINK");
		GetItemPrefab("SLOPE");
		GetItemPrefab("ROCKSTAR");
		List<KeyValuePair<string, GameObject>> itemPrefabList = GetItemPrefabList();
		foreach (KeyValuePair<string, GameObject> item in itemPrefabList)
		{
			GameObject value = item.Value;
			value = GetItemPrefab(value.transform.name);
			if (value == null)
			{
				continue;
			}
			if (value.transform.name == "FIELD")
			{
				num2 = 13;
				for (int i = 0; i < 4; i++)
				{
					GameObject gameObject = UnityEngine.Object.Instantiate(value);
					switch (i)
					{
					case 0:
						num = 72;
						break;
					case 1:
						num = 73;
						break;
					case 2:
						num = 102;
						break;
					case 3:
						num = 103;
						break;
					}
					gameObject.transform.parent = m_FieldBox.transform;
					gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
					ObjectManager component = gameObject.GetComponent<ObjectManager>();
					if (component != null)
					{
						component.SpriteLoad(false);
						component.SetOnMap(num, num2);
						if (!m_FieldList.Contains(component))
						{
							m_FieldList.Add(component);
						}
					}
					FieldManager component2 = gameObject.GetComponent<FieldManager>();
					if (component2 != null)
					{
						component2.m_FieldId = i;
						component2.StartSet();
					}
				}
			}
			if (value.transform.name == "CHICKENCOOP")
			{
				num2 = 14;
				num = 252;
				GameObject gameObject2 = UnityEngine.Object.Instantiate(value);
				gameObject2.transform.parent = m_ChickenCoopBox.transform;
				gameObject2.transform.name = gameObject2.transform.name.Replace("(Clone)", string.Empty);
				ObjectManager component3 = gameObject2.GetComponent<ObjectManager>();
				if (component3 != null)
				{
					component3.SpriteLoad(false);
					component3.SetOnMap(num, num2);
					if (!m_FieldList.Contains(component3))
					{
						m_FieldList.Add(component3);
					}
				}
				DomesticAnimalManager component4 = gameObject2.GetComponent<DomesticAnimalManager>();
				if ((bool)component4)
				{
					component4.FirstStartSet();
				}
			}
			if (value.transform.name == "ROCK")
			{
				num2 = 38;
				int[] array = new int[124]
				{
					26, 28, 62, 64, 90, 123, 145, 156, 173, 177,
					181, 212, 215, 247, 266, 298, 354, 450, 455, 474,
					477, 483, 492, 498, 517, 535, 541, 550, 553, 589,
					605, 617, 621, 638, 652, 655, 665, 678, 710, 716,
					722, 730, 732, 736, 747, 756, 773, 780, 798, 817,
					822, 838, 844, 849, 856, 862, 963, 969, 991, 994,
					1025, 1088, 1116, 1171, 1179, 1266, 1299, 1353, 1380, 1384,
					1387, 1471, 1503, 1506, 1530, 1534, 1562, 1599, 1625, 1651,
					1658, 1009, 1032, 1124, 1187, 1190, 1211, 1271, 1309, 1362,
					1395, 1399, 1451, 1458, 1513, 1575, 1632, 1637, 980, 986,
					1014, 1048, 1102, 1135, 1138, 1164, 1227, 1281, 1314, 1348,
					1376, 1402, 1434, 1438, 1496, 1522, 1527, 1554, 1585, 1588,
					1641, 1644, 1677, 229
				};
				MapController.m_MapGrid[229].m_IsExtended = true;
				for (int j = 0; j < array.Length; j++)
				{
					GameObject gameObject3 = UnityEngine.Object.Instantiate(value);
					gameObject3.transform.parent = m_RockBox.transform;
					gameObject3.transform.name = gameObject3.transform.name.Replace("(Clone)", string.Empty);
					gameObject3.GetComponent<MeshCollider>().enabled = MapController.m_MapGrid[array[j]].m_ObjectType == -1;
					ObjectManager component5 = gameObject3.GetComponent<ObjectManager>();
					if (component5 != null)
					{
						component5.SpriteLoad(false);
						component5.SetOnMap(array[j], num2);
						if (!m_FieldList.Contains(component5))
						{
							m_FieldList.Add(component5);
						}
					}
				}
			}
			if (value.transform.name == "TREE1" || value.transform.name == "TREE2" || value.transform.name == "TREE3")
			{
				num2 = Convert.ToInt32(Enum.Parse(typeof(ItemList), value.transform.name));
				List<int> list = new List<int>();
				if (value.transform.name == "TREE1")
				{
					list.AddRange(new int[54]
					{
						2, 37, 91, 213, 268, 324, 337, 451, 456, 475,
						488, 514, 538, 549, 575, 596, 618, 691, 713, 757,
						776, 784, 818, 850, 865, 226, 984, 999, 1011, 1018,
						1038, 1055, 1104, 1108, 1165, 1204, 1206, 1389, 1391, 1397,
						1436, 1459, 1462, 1528, 1551, 1569, 1572, 1610, 1634, 1636,
						1650, 1661, 1671, 1676
					});
				}
				else if (value.transform.name == "TREE2")
				{
					list.AddRange(new int[50]
					{
						5, 85, 205, 246, 270, 331, 352, 467, 478, 490,
						522, 540, 561, 582, 643, 697, 717, 733, 767, 778,
						799, 837, 859, 961, 972, 993, 995, 1016, 1027, 1061,
						1110, 1143, 1156, 1160, 1192, 1197, 1249, 1310, 1378, 1382,
						1385, 1404, 1424, 1507, 1524, 1535, 1548, 1556, 1617, 1652
					});
				}
				else if (value.transform.name == "TREE3")
				{
					list.AddRange(new int[48]
					{
						27, 53, 88, 95, 210, 263, 303, 335, 357, 472,
						499, 533, 542, 594, 679, 695, 700, 723, 750, 774,
						782, 802, 843, 863, 1072, 1082, 1094, 1117, 1149, 1209,
						1231, 1245, 1254, 1258, 1272, 1335, 1350, 1357, 1372, 1470,
						1473, 1482, 1509, 1515, 1561, 1595, 1614, 1657
					});
				}
				for (int k = 0; k < list.Count; k++)
				{
					GameObject gameObject4 = UnityEngine.Object.Instantiate(value);
					gameObject4.transform.parent = m_TreeBox.transform;
					gameObject4.transform.name = gameObject4.transform.name.Replace("(Clone)", string.Empty);
					gameObject4.GetComponent<MeshCollider>().enabled = MapController.m_MapGrid[list[k]].m_ObjectType == -1;
					ObjectManager component6 = gameObject4.GetComponent<ObjectManager>();
					if (component6 != null)
					{
						component6.SpriteLoad(false);
						component6.SetOnMap(list[k], num2);
						if (!m_FieldList.Contains(component6))
						{
							m_FieldList.Add(component6);
						}
					}
				}
			}
			if (value.transform.name == "GODDESSSTATUES")
			{
				num2 = 377;
				num = GODDESSSTATUES_MAP_ID;
				GameObject gameObject5 = UnityEngine.Object.Instantiate(value);
				gameObject5.transform.parent = m_Game.transform;
				gameObject5.transform.name = gameObject5.name.Replace("(Clone)", string.Empty);
				gameObject5.GetComponent<RockStarGenerator>().enabled = MapController.m_MapGrid[num].m_ObjectType == -1;
				gameObject5.GetComponent<MeshCollider>().enabled = MapController.m_MapGrid[num].m_ObjectType == -1;
				ObjectManager component7 = gameObject5.GetComponent<ObjectManager>();
				component7.SpriteLoad(false);
				component7.SetOnMap(num, num2);
				component7.ObjectTurn();
				if (!m_FieldList.Contains(component7))
				{
					m_FieldList.Add(component7);
				}
			}
			if (value.transform.name == "FLOWERPINK")
			{
				num2 = 223;
				int[] array2 = new int[4] { 1004, 1033, 1035, 1064 };
				for (int l = 0; l < array2.Length; l++)
				{
					GameObject gameObject6 = UnityEngine.Object.Instantiate(value);
					gameObject6.transform.parent = m_Game.transform;
					gameObject6.transform.name = gameObject6.transform.name.Replace("(Clone)", string.Empty);
					gameObject6.GetComponent<MeshCollider>().enabled = MapController.m_MapGrid[array2[l]].m_ObjectType == -1;
					gameObject6.GetComponent<ObjectManager>().SpriteLoad(false);
					gameObject6.GetComponent<ObjectManager>().SetOnMap(array2[l], num2);
					if (!m_FieldList.Contains(gameObject6.GetComponent<ObjectManager>()))
					{
						m_FieldList.Add(gameObject6.GetComponent<ObjectManager>());
					}
				}
			}
			if (value.transform.name == "SLOPE")
			{
				num2 = 411;
				num = MapController.GetMapId(new Vector2Int(15, 30));
				GameObject gameObject7 = UnityEngine.Object.Instantiate(value);
				gameObject7.transform.parent = m_Game.transform;
				gameObject7.transform.name = gameObject7.name.Replace("(Clone)", string.Empty);
				gameObject7.GetComponent<Slope>().enabled = false;
				gameObject7.GetComponent<ObjectManager>().SetOnMap(num, num2);
			}
			if (!(value.transform.name == "ROCKSTAR"))
			{
				continue;
			}
			num2 = 43;
			num = 764;
			GameObject gameObject8 = UnityEngine.Object.Instantiate(value);
			gameObject8.transform.parent = m_StarRockBox.transform;
			gameObject8.transform.name = gameObject8.transform.name.Replace("(Clone)", string.Empty);
			gameObject8.GetComponent<MeshCollider>().enabled = MapController.m_MapGrid[num].m_ObjectType == -1;
			ObjectManager component8 = gameObject8.GetComponent<ObjectManager>();
			if (component8 != null)
			{
				component8.SpriteLoad(false);
				component8.SetOnMap(num, num2);
				if (!m_FieldList.Contains(component8))
				{
					m_FieldList.Add(component8);
				}
			}
			RockManager component9 = gameObject8.GetComponent<RockManager>();
			if (component9 != null)
			{
				component9.m_RockStarId = m_RockStarUniqueId;
			}
			m_RockStarUniqueId++;
		}
		MapController.SetEmptyMapId();
		ShopLevelController.Initialize();
		SaveAll();
	}

	public static void ApplicationTerminate()
	{
		sInstance.NativeOnDestroy();
		Native.ProcessKillCommit();
	}

	public static void AllLocalNotificationSend()
	{
		if (sInstance != null && sInstance.m_LocalNotification != null)
		{
			sInstance.m_LocalNotification.AllLocalNotificationSend();
		}
	}

	private void OnApplicationQuit()
	{
		if (SaveDataManager.GetLoadFinishFlag())
		{
			NativeOnDestroy();
		}
	}

	private void OnApplicationPause(bool pause)
	{
		if (!SaveDataManager.GetLoadFinishFlag())
		{
			return;
		}
		if (pause)
		{
			if (!Property.release)
			{
				Debug.Log("UnityPause");
			}
			NativeOnPause();
			AllLocalNotificationSend();
		}
		else
		{
			if (!Property.release)
			{
				Debug.Log("UnityResume");
			}
			NativeOnResume();
			LocalNotificationPlugin.CancelAll();
		}
	}

	private void NativeOnStart()
	{
	}

	private void NativeOnResume()
	{
		CreateStarRock();
		OpenLogInBonus(true);
		CheckPresentBox();
		SetServerStatus();
		
		m_ResumeTime = GetNowTime();
	}

	private void NativeOnPause()
	{
		WebRequest.m_CheckingRubyFlag = false;
		SaveAll();
		PlayerPrefs.Save();
		long diffTime = GetDiffTime(m_ResumeTime);

	}

	private void NativeOnDestroy()
	{
		SaveAll();
		long diffTime = GetDiffTime(m_ResumeTime);

	}

	public static SaveDataModel SaveAll()
	{
		SavePrepare();
		SaveDataModel result = SaveDataManager.Save();
		PlayerPrefs.Save();
		SaveDataManager.ReportProgress("save", result);
		return result;
	}

	public static void CameraFarOff()
	{
		sInstance.m_MainCamera.farClipPlane = sInstance.m_MainCamera.nearClipPlane + 0.01f;
	}

	public static void CameraFarOn()
	{
		sInstance.m_MainCamera.farClipPlane = 2000f;
	}

	public static void SetCameraPositionDiff(Vector3 position, Transform hitObject)
	{
		AnimalManager component = hitObject.GetComponent<AnimalManager>();
		if (component != null)
		{
			hitObject = component.m_Parent;
			position = hitObject.position;
		}
		if (!IsMoveCameraPermitted(hitObject))
		{
			return;
		}
		sInstance.m_FocusObject = hitObject;
		ObjectManager component2 = hitObject.GetComponent<ObjectManager>();
		int num = 0;
		if (component2 != null)
		{
			num = component2.m_SideDiamond;
		}
		else
		{
			ExplorerManager component3 = hitObject.GetComponent<ExplorerManager>();
			if (!(component3 != null))
			{
				Debug.LogError("Invalid object specified. " + hitObject.name);
				return;
			}
			num = component3.GetSideDiamond();
		}
		float num2 = 0f;
		switch (num)
		{
		case 1:
			num2 = 2f;
			if (hitObject.name == "TREE1" || hitObject.name == "TREE2" || hitObject.name == "TREE3")
			{
				num2 = 8f;
			}
			else if (hitObject.name == "APPLETREE" || hitObject.name == "BANANATREE" || hitObject.name == "CACAOTREE" || hitObject.name == "COCONUTTREE" || hitObject.name == "PEARTREE")
			{
				num2 = 5f;
			}
			break;
		case 4:
			num2 = 4f;
			break;
		case 9:
			num2 = 6f;
			break;
		case 16:
			num2 = 8f;
			break;
		default:
			Debug.LogError("Invalid diamond side specified.");
			break;
		}
		position = new Vector3(position.x, position.y + num2, position.z);
		Vector2 zero = Vector2.zero;
		zero = sInstance.m_MainCamera.WorldToViewportPoint(position);
		sInstance.m_CameraMoveRate = 1f;
		sInstance.m_CameraMoveFlag = true;
		bool flag = false;
		bool flag2 = false;
		float x = 0f;
		float y = 0f;
		float num3 = 0f;
		float num4 = 0f;
		float num5 = 0f;
		float num6 = 0f;
		switch (num)
		{
		case 1:
			if (hitObject.name == "FIELD")
			{
				switch (HarvestActiveCount())
				{
				case 1:
				case 2:
					num3 = 0.9f;
					num4 = 0.3f;
					num5 = 0.6f;
					num6 = 0.2f;
					break;
				case 3:
				case 4:
				case 5:
					num3 = 0.9f;
					num4 = 0.4f;
					num5 = 0.4f;
					num6 = 0.2f;
					break;
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
					num3 = 0.9f;
					num4 = 0.5f;
					num5 = 0.3f;
					num6 = 0.2f;
					break;
				default:
					Debug.Log("Invalid number specified.");
					break;
				}
			}
			else if (hitObject.name == "FLOWERBED")
			{
				switch (GetActiveFlowerBedCount())
				{
				case 1:
				case 2:
					num3 = 0.9f;
					num4 = 0.3f;
					num5 = 0.6f;
					num6 = 0.2f;
					break;
				case 3:
				case 4:
				case 5:
					num3 = 0.9f;
					num4 = 0.4f;
					num5 = 0.4f;
					num6 = 0.2f;
					break;
				case 6:
				case 7:
				case 8:
				case 9:
				case 10:
				case 11:
					num3 = 0.9f;
					num4 = 0.5f;
					num5 = 0.3f;
					num6 = 0.2f;
					break;
				default:
					Debug.Log("Invalid number specified.");
					break;
				}
			}
			else if (hitObject.name == "TREE1" || hitObject.name == "TREE2" || hitObject.name == "TREE3" || hitObject.name == "APPLETREE" || hitObject.name == "BANANATREE" || hitObject.name == "CACAOTREE" || hitObject.name == "COCONUTTREE" || hitObject.name == "PEARTREE")
			{
				num3 = 0.8f;
				num4 = 0.3f;
				num5 = 0.7f;
				num6 = 0.3f;
			}
			else
			{
				num3 = 0.9f;
				num4 = 0.3f;
				num5 = 0.7f;
				num6 = 0.2f;
			}
			break;
		case 4:
			num3 = 0.9f;
			num4 = 0.1f;
			num5 = 0.7f;
			num6 = 0.3f;
			break;
		case 9:
			num3 = 0.8f;
			num4 = 0.2f;
			num5 = 0.7f;
			num6 = 0.4f;
			break;
		case 16:
			num3 = 0.7f;
			num4 = 0.3f;
			num5 = 0.7f;
			num6 = 0.5f;
			break;
		default:
			Debug.LogError("Invalid diamond side specified.");
			break;
		}
		ProcessingFacilityManager component4 = hitObject.GetComponent<ProcessingFacilityManager>();
		if (component4 != null)
		{
			float num7 = sInstance.m_MainCamera.orthographicSize / 25f * 0.2f;
			flag = true;
			flag2 = true;
			x = zero.x - 0.7f + 0.5f;
			y = zero.y - 0.1f - num7 + 0.5f;
		}
		else
		{
			if (zero.x < num4)
			{
				x = 0.5f - (num4 - zero.x);
				flag = true;
			}
			else if (zero.x > num3)
			{
				x = 0.5f + (zero.x - num3);
				flag = true;
			}
			if (zero.y > num5)
			{
				y = 0.5f + (zero.y - num5);
				flag2 = true;
			}
			else if (zero.y < num6)
			{
				y = 0.5f - (num6 - zero.y);
				flag2 = true;
			}
		}
		zero = new Vector2(x, y);
		sInstance.m_FromCameraPos = sInstance.m_MainCamera.transform.position;
		sInstance.m_ToCameraPos = sInstance.m_MainCamera.ViewportToWorldPoint(zero);
		if (flag && flag2)
		{
			sInstance.m_ToCameraPos = new Vector3(sInstance.m_ToCameraPos.x, sInstance.m_ToCameraPos.y, sInstance.m_MainCamera.transform.position.z);
			sInstance.m_CameraMoveFlag = true;
			m_DiffCameraPosition = sInstance.m_MainCamera.transform.position - sInstance.m_ToCameraPos;
		}
		else if (flag && !flag2)
		{
			sInstance.m_ToCameraPos = new Vector3(sInstance.m_ToCameraPos.x, sInstance.m_MainCamera.transform.position.y, sInstance.m_MainCamera.transform.position.z);
			sInstance.m_CameraMoveFlag = true;
			m_DiffCameraPosition = sInstance.m_MainCamera.transform.position - sInstance.m_ToCameraPos;
		}
		else if (!flag && flag2)
		{
			sInstance.m_ToCameraPos = new Vector3(sInstance.m_MainCamera.transform.position.x, sInstance.m_ToCameraPos.y, sInstance.m_MainCamera.transform.position.z);
			sInstance.m_CameraMoveFlag = true;
			m_DiffCameraPosition = sInstance.m_MainCamera.transform.position - sInstance.m_ToCameraPos;
		}
		else if (!flag && !flag2)
		{
			sInstance.m_CameraMoveFlag = false;
			m_DiffCameraPosition = Vector3.zero;
		}
		sInstance.m_CameraMoveRate = 1f;
	}

	private static bool IsMoveCameraPermitted(Transform hitObj)
	{
		switch (hitObj.name)
		{
		case "OverBridgeFieldCollider":
		case "BushCollider":
		case "Bg_Wavegradetion":
		case "TutorialCover":
			return false;
		default:
		{
			if (hitObj.GetComponent<ExtendFieldManager>() != null)
			{
				return false;
			}
			if (hitObj.GetComponent<FieldCautionSpawner>() != null)
			{
				return false;
			}
			if (hitObj.GetComponent<BalloonAnimationManager>() != null)
			{
				return false;
			}
			FieldManager component = hitObj.GetComponent<FieldManager>();
			if (component != null && component.m_State == FieldManager.FieldState.NONE)
			{
				return true;
			}
			FlowerBedManager component2 = hitObj.GetComponent<FlowerBedManager>();
			if (component2 != null && component2.m_GrowState == FlowerBedManager.GrowState.NONE)
			{
				return true;
			}
			ExplorerManager component3 = hitObj.GetComponent<ExplorerManager>();
			if (component3 != null && component3.m_ExplorerState == ExplorerManager.ExplorerState.NONE)
			{
				return true;
			}
			ProcessingFacilityManager component4 = hitObj.GetComponent<ProcessingFacilityManager>();
			if (component4 != null && (!component4.CheckBuildingCompletionFlag() || component4.GetCompletionItemCount() == 0))
			{
				return false;
			}
			DomesticAnimalManager component5 = hitObj.GetComponent<DomesticAnimalManager>();
			if (component5 != null && component5.GetCompletionItemCount() == 0 && !component5.ActiveAnimalAllGrowing())
			{
				return true;
			}
			AnimalManager component6 = hitObj.GetComponent<AnimalManager>();
			if (component6 != null)
			{
				if (component6.m_State == AnimalManager.AnimalState.NONE)
				{
					return true;
				}
				return false;
			}
			FruitManager component7 = hitObj.GetComponent<FruitManager>();
			if (component7 != null)
			{
				TreeManager component8 = component7.transform.parent.GetComponent<TreeManager>();
				if (component8 != null && (component8.m_State == TreeManager.TreeState.NONE || component8.m_State == TreeManager.TreeState.WAIT))
				{
					return true;
				}
			}
			TreeManager component9 = hitObj.GetComponent<TreeManager>();
			if (component9 != null && (component9.m_State == TreeManager.TreeState.NONE || component9.m_State == TreeManager.TreeState.WAIT))
			{
				return true;
			}
			ObstacleTreeManager component10 = hitObj.GetComponent<ObstacleTreeManager>();
			if (component10 != null)
			{
				return true;
			}
			RockManager component11 = hitObj.GetComponent<RockManager>();
			if (component11 != null)
			{
				return true;
			}
			return false;
		}
		}
	}

	public static void SetCameraMoveOrder(Vector3 position, Transform hitObject)
	{
		sInstance.m_FocusObject = hitObject;
		Vector2 zero = Vector2.zero;
		zero = sInstance.m_MainCamera.WorldToViewportPoint(position);
		bool flag = false;
		bool flag2 = false;
		float num = zero.x - 0.8f;
		float num2 = zero.y - 0.2f;
		float num3 = zero.x + num;
		float num4 = zero.y + num2;
		num3 = Mathf.Round(num3 * 10f) / 10f;
		num4 = Mathf.Round(num4 * 10f) / 10f;
		zero = new Vector2(num3, num4);
		sInstance.m_FromCameraPos = sInstance.m_MainCamera.transform.position;
		sInstance.m_ToCameraPos = sInstance.m_MainCamera.ViewportToWorldPoint(zero);
		sInstance.m_CameraSizeFlag = true;
	}

	private void CameraMove()
	{
		sInstance.m_MainCamera.transform.position = Vector3.Lerp(sInstance.m_MainCamera.transform.position, sInstance.m_ToCameraPos, m_CameraMoveDeltaTime);
	}

	private void CameraSize()
	{
		sInstance.m_MainCamera.orthographicSize = Mathf.Lerp(sInstance.m_MainCamera.orthographicSize, m_ApproachCameraSize, m_CameraSizeDeltaTime);
		sInstance.m_TouchController.m_TouchAssistCamera.orthographicSize = Mathf.Lerp(sInstance.m_TouchController.m_TouchAssistCamera.orthographicSize, m_ApproachCameraSize, m_CameraSizeDeltaTime);
	}

	public void SetCameraPositionDiff(Vector3 toPosition)
	{
		m_CameraMoveFlag = true;
		m_ToCameraPos = toPosition;
	}

	public void SetCameraSize(float toSize)
	{
		m_CameraSizeFlag = true;
		m_ApproachCameraSize = toSize;
	}

	public static void TouchCameraMoveReset()
	{
		sInstance.m_CameraSizeFlag = false;
		sInstance.m_CameraSizeDeltaTime = 0f;
		sInstance.m_CameraMoveFlag = false;
		sInstance.m_CameraMoveDeltaTime = 0f;
	}

	public static void DeBugAddLevel(int level)
	{
		LevelController levelController = sInstance.m_LevelController;
		ItemListParam itemList = sInstance.m_ItemList;
		int num = 0;
		List<ItemList> list = new List<ItemList>();
		if (PlayerController.GetLevel() + level >= 2)
		{
			TutorialController.sInstance.ActiveShopButton();
		}
		if (PlayerController.GetLevel() + level >= 5)
		{
			TutorialController.sInstance.ActiveOrderLineButton();
		}
		for (int i = PlayerController.GetLevel() + 1; i < PlayerController.GetLevel() + level; i++)
		{
			if (levelController.Param[i].LevelUnLockItem_0 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_0].FunctionType))
			{
				list.Add(levelController.Param[i].LevelUnLockItem_0);
				if (0 < levelController.Param[i].LevelUnLockItemCount_0)
				{
					PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_0, levelController.Param[i].LevelUnLockItemCount_0);
				}
				if (itemList.Param[(int)levelController.Param[i].LevelUnLockItem_0].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_0].ShopType != ShopType.CROP)
				{
					num++;
					PlayerController.AddNewShopItemList(levelController.Param[i].LevelUnLockItem_0);
					PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_0);
					PlayerController.ColorVariationDecoAdd(levelController.Param[i].LevelUnLockItem_0);
				}
			}
			if (levelController.Param[i].LevelUnLockItem_1 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_1].FunctionType))
			{
				list.Add(levelController.Param[i].LevelUnLockItem_1);
				if (0 < levelController.Param[i].LevelUnLockItemCount_1)
				{
					PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_1, levelController.Param[i].LevelUnLockItemCount_1);
				}
				if (itemList.Param[(int)levelController.Param[i].LevelUnLockItem_1].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_1].ShopType != ShopType.CROP)
				{
					num++;
					PlayerController.AddNewShopItemList(levelController.Param[i].LevelUnLockItem_1);
					PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_1);
					PlayerController.ColorVariationDecoAdd(levelController.Param[i].LevelUnLockItem_1);
				}
			}
			if (levelController.Param[i].LevelUnLockItem_2 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_2].FunctionType))
			{
				list.Add(levelController.Param[i].LevelUnLockItem_2);
				if (0 < levelController.Param[i].LevelUnLockItemCount_2)
				{
					PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_2, levelController.Param[i].LevelUnLockItemCount_2);
				}
				if (itemList.Param[(int)levelController.Param[i].LevelUnLockItem_2].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_2].ShopType != ShopType.CROP)
				{
					num++;
					PlayerController.AddNewShopItemList(levelController.Param[i].LevelUnLockItem_2);
					PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_2);
					PlayerController.ColorVariationDecoAdd(levelController.Param[i].LevelUnLockItem_2);
				}
			}
			if (levelController.Param[i].LevelUnLockItem_3 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_3].FunctionType))
			{
				list.Add(levelController.Param[i].LevelUnLockItem_3);
				if (0 < levelController.Param[i].LevelUnLockItemCount_3)
				{
					PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_3, levelController.Param[i].LevelUnLockItemCount_3);
				}
				if (itemList.Param[(int)levelController.Param[i].LevelUnLockItem_3].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_3].ShopType != ShopType.CROP)
				{
					num++;
					PlayerController.AddNewShopItemList(levelController.Param[i].LevelUnLockItem_3);
					PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_3);
					PlayerController.ColorVariationDecoAdd(levelController.Param[i].LevelUnLockItem_3);
				}
			}
			if (levelController.Param[i].LevelUnLockItem_4 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_4].FunctionType))
			{
				list.Add(levelController.Param[i].LevelUnLockItem_4);
				if (0 < levelController.Param[i].LevelUnLockItemCount_4)
				{
					PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_4, levelController.Param[i].LevelUnLockItemCount_4);
				}
				if (itemList.Param[(int)levelController.Param[i].LevelUnLockItem_4].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_4].ShopType != ShopType.CROP)
				{
					num++;
					PlayerController.AddNewShopItemList(levelController.Param[i].LevelUnLockItem_4);
					PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_4);
					PlayerController.ColorVariationDecoAdd(levelController.Param[i].LevelUnLockItem_4);
				}
			}
			if (levelController.Param[i].LevelUnLockItem_5 != ItemList.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_5].FunctionType))
			{
				list.Add(levelController.Param[i].LevelUnLockItem_5);
				if (0 < levelController.Param[i].LevelUnLockItemCount_5)
				{
					PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_5, levelController.Param[i].LevelUnLockItemCount_5);
				}
				if (itemList.Param[(int)levelController.Param[i].LevelUnLockItem_5].ShopType != ShopType.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_5].ShopType != ShopType.CROP)
				{
					num++;
					PlayerController.AddNewShopItemList(levelController.Param[i].LevelUnLockItem_5);
					PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_5);
					PlayerController.ColorVariationDecoAdd(levelController.Param[i].LevelUnLockItem_5);
				}
			}
		}
		PlayerController.sInstance.m_Level = PlayerController.GetLevel() + level - 1;
		PlayerController.sInstance.m_DummyLevel = PlayerController.GetDummyLevel() + level - 1;
		PlayerController.AddLevel();
		PlayerController.AddDummyLevel();
	}

	public static int GetFieldItemCount(ItemList item)
	{
		ItemListParam itemList = sInstance.m_ItemList;
		int num = 0;
		ItemListParam.InnerClass innerClass = itemList.Param.ElementAtOrDefault((int)item);
		if (innerClass == null)
		{
			Debug.LogError(string.Concat(item, " int:", (int)item, " length:", itemList.Param.Length));
		}
		if (itemList.Param[(int)item].ShopType == ShopType.CROP)
		{
			foreach (Transform item2 in sInstance.m_FieldBox.transform)
			{
				FieldManager component = item2.GetComponent<FieldManager>();
				if (component != null && component.m_State != FieldManager.FieldState.NONE && component.m_GrowItem == item)
				{
					num++;
				}
			}
		}
		if (item == ItemList.BANANA || item == ItemList.APPLE || item == ItemList.CACAO || item == ItemList.COCONUT || item == ItemList.PEAR)
		{
			Transform transform2 = sInstance.m_Game.transform.Find("ValuableTreeBox");
			if (transform2 != null)
			{
				foreach (Transform item3 in transform2)
				{
					TreeManager component2 = item3.GetComponent<TreeManager>();
					if (component2 != null && component2.m_State != TreeManager.TreeState.DIE && component2.m_State != TreeManager.TreeState.NONE && (ItemList)component2.m_GrowItem == item)
					{
						num++;
					}
				}
			}
		}
		if (item == ItemList.CHICKEN || item == ItemList.BEE || item == ItemList.COW || item == ItemList.PIG)
		{
			string text = string.Empty;
			string text2 = string.Empty;
			switch (item)
			{
			case ItemList.CHICKEN:
				text = "ChickenCoopBox";
				text2 = "CHICKENCOOP/GameObject";
				break;
			case ItemList.BEE:
				text = "ApiaryBox";
				text2 = "APIARY/GameObject";
				break;
			case ItemList.COW:
				text = "CowPastureBox";
				text2 = "COWPASTURE/GameObject";
				break;
			case ItemList.PIG:
				text = "PigPenBox";
				text2 = "PIGPEN/GameObject";
				break;
			}
			foreach (Transform item4 in sInstance.m_Game.transform)
			{
				if (!(item4.name == text))
				{
					continue;
				}
				Transform transform5 = item4.Find(text2);
				if (!(transform5 != null))
				{
					continue;
				}
				foreach (Transform item5 in transform5)
				{
					if (item5.gameObject.activeSelf)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	public static ItemListParam.InnerClass GetItemParam(ItemList item)
	{
		if (item == ItemList.NONE)
		{
			return null;
		}
		return sInstance.m_ItemList.Param[(int)item];
	}

	public static ItemListParam.InnerClass GetItemParamByObjectId(int id)
	{
		return sInstance.objectId2item[id];
	}

	public static int GetEnumCountByObjectId(int id)
	{
		return (int)sInstance.objectId2item[id].ObjectName;
	}

	private void _InitializeItemTable()
	{
		ItemListParam.InnerClass[] param = m_ItemList.Param;
		foreach (ItemListParam.InnerClass innerClass in param)
		{
			name2item.Add(innerClass.ObjectName.ToString(), innerClass);
			objectId2item.Add(innerClass.ObjectId, innerClass);
		}
	}

	public static bool IsExistItem(string name)
	{
		return sInstance.name2item.ContainsKey(name);
	}

	public static bool TryGetItemByName(string name, out ItemListParam.InnerClass item)
	{
		return sInstance.name2item.TryGetValue(name, out item);
	}

	public static ItemList GetItemNameByName(string name)
	{
		return sInstance.name2item[name].ObjectName;
	}

	public static List<ItemListParam.InnerClass> GetItemsByShopType(ShopType type)
	{
		return (from c in sInstance.name2item
			where c.Value.ShopType == type
			select c.Value).ToList();
	}

	public static long GetNowTime()
	{
		long num = DateTime.Now.Ticks;
		if (Property.debugMenu)
		{
			num += sInstance.m_DeltaTime;
		}
		return num;
	}

	public static long GetDiffTime(long time)
	{
		long nowTime = GetNowTime();
		return (nowTime - time) / 10000000;
	}

	public static long GetAfterTime(long time)
	{
		long nowTime = GetNowTime();
		return nowTime + time * 1000 * 1000 * 10;
	}

	public static long GetAfterTime(float time)
	{
		long nowTime = GetNowTime();
		return nowTime + (long)(time * 10000000f);
	}

	public static int getShortageRubyCount(long time)
	{
		return (time <= 60) ? 1 : ((int)Math.Round(Mathf.Sqrt(5 * (time / 60) + 20) / 5f));
	}

	public string ConvertTimer(int second)
	{
		Converter<int, string> converter = null;
		converter = (int num3) => (num3 < 10) ? ("0" + num3) : num3.ToString();
		int num = second / 60;
		if (second < 60)
		{
			return "00:" + converter(second);
		}
		if (second < 3600)
		{
			return converter(num) + ":" + converter(second - 60 * num);
		}
		int num2 = num / 60;
		num -= 60 * num2;
		return converter(num2) + ":" + converter(num) + ":" + converter(second - 3600 * num2 - 60 * num);
	}

	private void CreateCatFood()
	{
		List<int> emptyMapId = MapController.GetEmptyMapId();
		if (emptyMapId.Count > 0)
		{
			int mapid = emptyMapId[UnityEngine.Random.Range(0, emptyMapId.Count)];
			GameObject gameObject = UnityEngine.Object.Instantiate(m_CatFood);
			gameObject.transform.parent = m_StarRockBox.transform;
			gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
			ObjectManager component = gameObject.GetComponent<ObjectManager>();
			component.SetOnMap(mapid, 234);
			MapController.SetEmptyMapId();
		}
	}

	private void CreateFlowerSeed()
	{
		if (FriendIslandController.GetLevelFromMyIsland() >= FlowerBedSettings.FLOWERBED_UNLOCK_LV && MapController.m_MapGrid.Where((MapGridController c) => c.m_ObjectType == 1135).Count() != 0)
		{
			ButterflyAnimationManager butterflyAnimationManager = AnimalController.sInstance.AppearButterflyInFriendIsland();
		}
	}

	public void CreateStarRock()
	{
		if (FriendIslandController.In())
		{
			return;
		}
		WebRequest.sInstance.GetRockstarParam((RockstarMasterModel result) =>
		{
			ROCKSTAR_MAX_COUNT = result.maxStarNum;
			ROCKSTAR_RESPAWN_TIME = result.interval;
			int childCount = m_StarRockBox.transform.childCount;
			if (childCount < ROCKSTAR_MAX_COUNT)
			{
				List<int> emptyMapId = MapController.GetEmptyMapId();
				if (emptyMapId.Count != 0)
				{
					long starRockTime = GetStarRockTime();
					if (starRockTime != 0L)
					{
						long diffTime = GetDiffTime(starRockTime);
						int num = (int)(diffTime / 3600);
						int num2 = num / ROCKSTAR_RESPAWN_TIME;
						int num3 = ROCKSTAR_MAX_COUNT - childCount;
						num2 = ((num3 <= num2) ? num3 : num2);
						if (num2 > 0)
						{
							Debug.Log("ROCKSTAR_RESPAWN_TIME:" + ROCKSTAR_RESPAWN_TIME);
							SetUpStarRock(emptyMapId, num2, result);
							SetStarRockTime(GetNowTime());
						}
					}
				}
			}
		}, () =>
		{
		});
	}

	public List<int> SetUpStarRock(List<int> emptyMapIDs, int count, RockstarMasterModel model)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < count; i++)
		{
			int index = UnityEngine.Random.Range(0, emptyMapIDs.Count);
			int num = emptyMapIDs[index];
			list.Add(num);
			emptyMapIDs.RemoveAt(index);
			GameObject gameObject = UnityEngine.Object.Instantiate(m_RockStar);
			gameObject.transform.parent = m_StarRockBox.transform;
			gameObject.transform.name = gameObject.transform.name.Replace("(Clone)", string.Empty);
			ObjectManager component = gameObject.GetComponent<ObjectManager>();
			if (component != null)
			{
				component.SetOnMap(num, 43);
			}
			RockManager component2 = gameObject.GetComponent<RockManager>();
			if (component2 != null)
			{
				component2.SetItem(model, m_RockStarUniqueId);
			}
			m_RockStarUniqueId++;
		}
		return list;
	}

	public static bool IsStarRockMax()
	{
		return sInstance.ROCKSTAR_MAX_COUNT <= sInstance.m_StarRockBox.transform.childCount;
	}

	public static bool IsFirstStarRockExisting()
	{
		return sInstance.m_CreateStarRockTime == 0;
	}

	public static void SetStarRockTime(long time)
	{
		sInstance.m_CreateStarRockTime = time;
	}

	public static long GetStarRockTime()
	{
		return sInstance.m_CreateStarRockTime;
	}

	public static void CreateExpStar(GameObject parentObj, ItemList growItem = ItemList.WHEAT)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(sInstance.m_ExpStar);
		gameObject.transform.parent = parentObj.transform;
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.GetComponent<Animation>().Play("ExpStar_" + UnityEngine.Random.Range(0, 4));
		gameObject.GetComponent<ExperienceStar>().m_GrowItem = growItem;
		gameObject.GetComponent<ExperienceStar>().m_DestroySelfFlag = true;
		bool flag = false;
		int addExperience = 0;
		if (parentObj != null)
		{
			switch (parentObj.name)
			{
			case "Mole(Clone)":
			case "BigMole(Clone)":
			case "Butterfly(Clone)":
				flag = true;
				addExperience = 1;
				break;
			case "Crab(Clone)":
			case "BigCrab(Clone)":
				flag = true;
				addExperience = 2;
				break;
			case "Fish(Clone)":
			case "BigFish(Clone)":
				flag = true;
				addExperience = 3;
				break;
			}
		}
		if (flag)
		{
			PlayerController.AddExperience(addExperience);
		}
		else
		{
			PlayerController.AddExperience(sInstance.m_ItemList.Param[(int)growItem].ExperiencePoint);
		}
	}

	public static int PresentCoinCount()
	{
		int num = 0;
		int level = PlayerController.GetLevel();
		float value = UnityEngine.Random.value;
		return level * 50 + (int)(Mathf.Pow(level, 2f) * value);
	}

	public static int PresentExpCount()
	{
		int num = 0;
		float value = UnityEngine.Random.value;
		return 100;
	}

	public static ItemList PresentProductItem()
	{
		ItemListParam.InnerClass[] param = sInstance.m_ItemList.Param;
		List<ItemList> list = new List<ItemList>();
		for (int i = 0; i < param.Length; i++)
		{
			if (param[i].IsUnlockedLevel && (param[i].IsBarnItem || param[i].IsSiloItem))
			{
				list.Add(param[i].ObjectName);
			}
		}
		list.Sort(new ProductItemCompare());
		if (list.Count == 0)
		{
			list.Add(ItemList.WHEAT);
		}
		int index = UnityEngine.Random.Range(0, Math.Min(10, list.Count));
		return list[index];
	}

	public static ItemList PresentDecoPart()
	{
		ItemListParam itemList = sInstance.m_ItemList;
		List<ItemList> list = new List<ItemList>();
		Dictionary<ItemList, float> dictionary = new Dictionary<ItemList, float>();
		int level = PlayerController.GetLevel();
		for (int i = 0; i < itemList.Param.Length; i++)
		{
			if (itemList.Param[i].UnLockLevel <= level && itemList.Param[i].DecoType == DecoType.ROCKSTAR)
			{
				dictionary.Add(itemList.Param[i].ObjectName, itemList.Param[i].GachaPercent);
			}
		}
		if (dictionary.Count == 0)
		{
			dictionary.Add(ItemList.PINKTILE, 100f);
		}
		ItemList itemList2 = ItemList.NONE;
		float value = UnityEngine.Random.value;
		float num = 0f;
		itemList2 = ItemList.NONE;
		foreach (KeyValuePair<ItemList, float> item in dictionary.Select((KeyValuePair<ItemList, float> c) => c))
		{
			num += item.Value;
			if (value < num)
			{
				itemList2 = item.Key;
				break;
			}
		}
		if (itemList2 == ItemList.NONE)
		{
			itemList2 = ItemList.PINKTILE;
		}
		return itemList2;
	}

	public static int HarvestActiveCount()
	{
		int num = 0;
		int level = PlayerController.GetLevel();
		ItemListParam itemList = sInstance.m_ItemList;
		for (int i = 0; i < itemList.Param.Length; i++)
		{
			if (itemList.Param[i].UnLockLevel <= level && itemList.Param[i].ShopType == ShopType.CROP)
			{
				num++;
			}
		}
		return num;
	}

	public static int GetActiveFlowerBedCount()
	{
		int num = 0;
		int level = PlayerController.GetLevel();
		ItemListParam itemList = sInstance.m_ItemList;
		for (int i = 0; i < itemList.Param.Length; i++)
		{
			if (itemList.Param[i].UnLockLevel <= level && itemList.Param[i].ShopType == ShopType.FLOWERSEED)
			{
				num++;
			}
		}
		return num;
	}

	public static List<ItemList> NotTurnObjectList()
	{
		List<ItemList> list = new List<ItemList>();
		list.Add(ItemList.WOODFENCE);
		list.Add(ItemList.HEDGE);
		list.Add(ItemList.SMALLHEDGE);
		return list;
	}

	public static void SavePrepare()
	{
		if (TouchController.GetMovingModeFlag() && TouchController.sInstance.GetPurchaseFlag())
		{
			TouchController.sInstance.SetPurchaseFlag(false);
			TouchController.SetRubyRubyPurchaseFlag(false);
		}
		if (ObjectManager.m_MovingObject != null)
		{
			if (ObjectManager.m_MovingObject.m_OldMapId != -1)
			{
				TouchController.sInstance.ReturnOldPosithin(ObjectManager.m_MovingObject);
				return;
			}
			ObjectManager.m_MovingObject.Destroy();
			TouchController.sInstance.CloseObjectMoveAssist();
			TouchController.sInstance.SetMovingObject(null);
			TouchController.SetMovingModeFlag(false);
		}
	}

	public static int GetDiamondSide(ItemList item)
	{
		ItemListParam.InnerClass[] param = sInstance.m_ItemList.Param;
		if (item < ItemList.WHEAT || param.Length <= (int)item)
		{
			return 0;
		}
		return param[(int)item].DiamondSide;
	}

	public static int GetSidesLength(ItemList item)
	{
		int diamondSide = GetDiamondSide(item);
		int i;
		for (i = 1; i * i < diamondSide; i++)
		{
		}
		return i;
	}

	public static void ColorVariationDeco(ItemList item, exSprite sprite)
	{
		switch (item)
		{
		case ItemList.BLACKFENCE:
		case ItemList.BROWNFENCE:
		case ItemList.REDFENCE:
		case ItemList.YELLOWFENCE:
		case ItemList.BLUEFENCE:
		case ItemList.PINKFENCE:
		case ItemList.PURPLEFENCE:
		case ItemList.DARKBLUEFENCE:
		case ItemList.GREENFENCE:
		case ItemList.ORANGEFENCE:
			SpriteUtility.SetItemSprite(sprite, ItemList.WOODFENCE);
			break;
		case ItemList.BLACKBENCH:
		case ItemList.BROWNBENCH:
		case ItemList.REDBENCH:
		case ItemList.YELLOWBENCH:
		case ItemList.BLUEBENCH:
			SpriteUtility.SetItemSprite(sprite, ItemList.WHITEBENCH);
			break;
		case ItemList.CHAIRBLACK:
		case ItemList.CHAIRBROWN:
		case ItemList.CHAIRRED:
		case ItemList.CHAIRYELLOW:
		case ItemList.CHAIRBLUE:
			SpriteUtility.SetItemSprite(sprite, ItemList.CHAIRWHITE);
			break;
		case ItemList.IRONFENCEPINK:
		case ItemList.IRONFENCEBLACK:
			SpriteUtility.SetItemSprite(sprite, ItemList.IRONFENCEWHITE);
			break;
		case ItemList.WHITETILE:
		case ItemList.PINKTILE:
		case ItemList.SAKURATILE:
		case ItemList.REDTILE:
		case ItemList.BROWNTILE:
		case ItemList.YELLOWTILE:
		case ItemList.ORANGETILE:
		case ItemList.BLUETILE:
		case ItemList.PURPLETILE:
		case ItemList.LIGHTBLUETILE:
		case ItemList.MINTTILE:
		case ItemList.WHITETILE2:
		case ItemList.BLACKTILE:
			SpriteUtility.SetItemSprite(sprite, ItemList.WHITETILE);
			break;
		case ItemList.WHITESTOOL:
		case ItemList.BLACKSTOOL:
		case ItemList.BROWNSTOOL:
		case ItemList.REDSTOOL:
		case ItemList.YELLOWSTOOL:
		case ItemList.BLUESTOOL:
			SpriteUtility.SetItemSprite(sprite, ItemList.WHITESTOOL);
			break;
		case ItemList.PINWHEELYELLOW:
		case ItemList.PINWHEELORANGE:
		case ItemList.PINWHEELRED:
		case ItemList.PINWHEELPINK:
		case ItemList.PINWHEELLIGHTPINK:
		case ItemList.PINWHEELPURPLE:
		case ItemList.PINWHEELBLUE:
		case ItemList.PINWHEELLIGHTBLUE:
		case ItemList.PINWHEELGREEN:
		case ItemList.PINWHEELWHITE:
			SpriteUtility.SetItemSprite(sprite, ItemList.PINWHEELYELLOW);
			break;
		case ItemList.TIREPINK:
		case ItemList.TIRERED:
		case ItemList.TIREYELLOW:
		case ItemList.TIREBLUE:
			SpriteUtility.SetItemSprite(sprite, ItemList.TIREPINK);
			break;
		case ItemList.TABLEBROWN:
		case ItemList.TABLEWHITE:
		case ItemList.TABLEDARKBROWN:
		case ItemList.TABLERED:
		case ItemList.TABLEYELLOW:
		case ItemList.TABLELIGHTBLUE:
			SpriteUtility.SetItemSprite(sprite, ItemList.TABLEBROWN);
			break;
		case ItemList.GOTHICFENCEWHITE:
		case ItemList.GOTHICFENCEPINK:
		case ItemList.GOTHICFENCEBROWN:
		case ItemList.GOTHICFENCEDDARKBROWN:
			SpriteUtility.SetItemSprite(sprite, ItemList.GOTHICFENCEWHITE);
			break;
		case ItemList.PARKFENCEPINK:
		case ItemList.PARKFENCERED:
		case ItemList.PARKFENCEPURPLE:
		case ItemList.PARKFENCEBLUE:
		case ItemList.PARKFENCEGREEN:
		case ItemList.PARKFENCEWHITE:
			SpriteUtility.SetItemSprite(sprite, ItemList.PARKFENCEPINK);
			break;
		case ItemList.BALLTOSSGAMERED:
		case ItemList.BALLTOSSGAMEYELLOW:
		case ItemList.BALLTOSSGAMEBLUE:
			SpriteUtility.SetItemSprite(sprite, ItemList.BALLTOSSGAMEWHITE);
			break;
		case ItemList.STUFFEDNYANKOPINK:
		case ItemList.STUFFEDNYANKOBLUE:
		case ItemList.STUFFEDNYANKOPURPLE:
			SpriteUtility.SetItemSprite(sprite, ItemList.STUFFEDNYANKORED);
			break;
		case ItemList.HEARTFENCE:
		case ItemList.HEARTFENCEHOTPINK:
		case ItemList.HEARTFENCEDEEPPINK:
		case ItemList.HEARTFENCEORANGE:
		case ItemList.HEARTFENCEBROWN:
		case ItemList.HEARTFENCEDARKBROWN:
			SpriteUtility.SetItemSprite(sprite, ItemList.HEARTFENCE);
			break;
		case ItemList.JAPANESETILEGRAY:
		case ItemList.JAPANESETILEBEIGE:
		case ItemList.JAPANESETILEGREEN:
			SpriteUtility.SetItemSprite(sprite, ItemList.JAPANESETILE);
			break;
		case ItemList.SNOOPYSNOWMANBLUE:
		case ItemList.SNOOPYSNOWMANPURPLE:
			SpriteUtility.SetItemSprite(sprite, ItemList.SNOOPYSNOWMANPINK);
			break;
		case ItemList.MOSAICTILE2:
		case ItemList.MOSAICTILE3:
		case ItemList.MOSAICTILE4:
		case ItemList.MOSAICTILE5:
		case ItemList.MOSAICTILE6:
		case ItemList.MOSAICTILE7:
			SpriteUtility.SetItemSprite(sprite, ItemList.MOSAICTILE1);
			break;
		}
		switch (item)
		{
		case ItemList.BLACKFENCE:
		case ItemList.BLACKBENCH:
		case ItemList.CHAIRBLACK:
		case ItemList.BLACKSTOOL:
		case ItemList.TABLEDARKBROWN:
			sprite.color = sInstance.BLACK;
			break;
		case ItemList.IRONFENCEBLACK:
			sprite.color = sInstance.BLACK2;
			break;
		case ItemList.BLUEFENCE:
		case ItemList.BLUEBENCH:
		case ItemList.CHAIRBLUE:
		case ItemList.BLUESTOOL:
		case ItemList.TABLELIGHTBLUE:
			sprite.color = sInstance.BLUE;
			break;
		case ItemList.BROWNFENCE:
		case ItemList.BROWNBENCH:
		case ItemList.CHAIRBROWN:
		case ItemList.BROWNSTOOL:
		case ItemList.TABLEBROWN:
			sprite.color = sInstance.BROWN;
			break;
		case ItemList.REDFENCE:
		case ItemList.REDBENCH:
		case ItemList.CHAIRRED:
		case ItemList.REDSTOOL:
		case ItemList.TABLERED:
			sprite.color = sInstance.RED;
			break;
		case ItemList.YELLOWFENCE:
		case ItemList.YELLOWBENCH:
		case ItemList.CHAIRYELLOW:
		case ItemList.YELLOWSTOOL:
		case ItemList.TABLEYELLOW:
			sprite.color = sInstance.YELLOW;
			break;
		case ItemList.IRONFENCEPINK:
		case ItemList.PINKFENCE:
			sprite.color = sInstance.PINK;
			break;
		case ItemList.PURPLEFENCE:
			sprite.color = sInstance.PURPLE;
			break;
		case ItemList.DARKBLUEFENCE:
			sprite.color = sInstance.DARKBLUE;
			break;
		case ItemList.GREENFENCE:
			sprite.color = sInstance.GREEN;
			break;
		case ItemList.ORANGEFENCE:
			sprite.color = sInstance.ORANGEFENCE;
			break;
		case ItemList.WHITEBENCH:
		case ItemList.WHITESTOOL:
		case ItemList.WHITETILE:
		case ItemList.TABLEWHITE:
		case ItemList.WHITETILE2:
			sprite.color = sInstance.WHITETILE;
			break;
		case ItemList.PINKTILE:
			sprite.color = sInstance.PINKTILE;
			break;
		case ItemList.SAKURATILE:
			sprite.color = sInstance.SAKURATILE;
			break;
		case ItemList.REDTILE:
			sprite.color = sInstance.REDTILE;
			break;
		case ItemList.BROWNTILE:
			sprite.color = sInstance.BROWNTILE;
			break;
		case ItemList.YELLOWTILE:
			sprite.color = sInstance.YELLOWTILE;
			break;
		case ItemList.ORANGETILE:
			sprite.color = sInstance.ORANGETILE;
			break;
		case ItemList.BLUETILE:
			sprite.color = sInstance.BLUETILE;
			break;
		case ItemList.PURPLETILE:
			sprite.color = sInstance.PURPLETILE;
			break;
		case ItemList.LIGHTBLUETILE:
			sprite.color = sInstance.LIGHTBLUETILE;
			break;
		case ItemList.MINTTILE:
			sprite.color = sInstance.MINTTILE;
			break;
		case ItemList.BLACKTILE:
			sprite.color = sInstance.BLACK;
			break;
		case ItemList.PINWHEELYELLOW:
			sprite.color = sInstance.PINWHEELCOLOR[0];
			break;
		case ItemList.PINWHEELORANGE:
			sprite.color = sInstance.PINWHEELCOLOR[1];
			break;
		case ItemList.PINWHEELRED:
			sprite.color = sInstance.PINWHEELCOLOR[2];
			break;
		case ItemList.PINWHEELPINK:
			sprite.color = sInstance.PINWHEELCOLOR[3];
			break;
		case ItemList.PINWHEELLIGHTPINK:
			sprite.color = sInstance.PINWHEELCOLOR[4];
			break;
		case ItemList.PINWHEELPURPLE:
			sprite.color = sInstance.PINWHEELCOLOR[5];
			break;
		case ItemList.PINWHEELBLUE:
			sprite.color = sInstance.PINWHEELCOLOR[6];
			break;
		case ItemList.PINWHEELLIGHTBLUE:
			sprite.color = sInstance.PINWHEELCOLOR[7];
			break;
		case ItemList.PINWHEELGREEN:
			sprite.color = sInstance.PINWHEELCOLOR[8];
			break;
		case ItemList.PINWHEELWHITE:
			sprite.color = sInstance.PINWHEELCOLOR[9];
			break;
		case ItemList.TIREPINK:
			sprite.color = sInstance.TIRECOLOR[0];
			break;
		case ItemList.TIRERED:
			sprite.color = sInstance.TIRECOLOR[1];
			break;
		case ItemList.TIREYELLOW:
			sprite.color = sInstance.TIRECOLOR[2];
			break;
		case ItemList.TIREBLUE:
			sprite.color = sInstance.TIRECOLOR[3];
			break;
		case ItemList.GOTHICFENCEWHITE:
			sprite.color = sInstance.GOTHICFENCECOLOR[0];
			break;
		case ItemList.GOTHICFENCEPINK:
			sprite.color = sInstance.GOTHICFENCECOLOR[1];
			break;
		case ItemList.GOTHICFENCEBROWN:
			sprite.color = sInstance.GOTHICFENCECOLOR[2];
			break;
		case ItemList.GOTHICFENCEDDARKBROWN:
			sprite.color = sInstance.GOTHICFENCECOLOR[3];
			break;
		case ItemList.PARKFENCEPINK:
			sprite.color = sInstance.PARKFENCECOLOR[0];
			break;
		case ItemList.PARKFENCERED:
			sprite.color = sInstance.PARKFENCECOLOR[1];
			break;
		case ItemList.PARKFENCEPURPLE:
			sprite.color = sInstance.PARKFENCECOLOR[2];
			break;
		case ItemList.PARKFENCEBLUE:
			sprite.color = sInstance.PARKFENCECOLOR[3];
			break;
		case ItemList.PARKFENCEGREEN:
			sprite.color = sInstance.PARKFENCECOLOR[4];
			break;
		case ItemList.PARKFENCEWHITE:
			sprite.color = sInstance.PARKFENCECOLOR[5];
			break;
		case ItemList.BALLTOSSGAMEWHITE:
			sprite.color = sInstance.BALLTOSSGAMECOLOR[0];
			break;
		case ItemList.BALLTOSSGAMERED:
			sprite.color = sInstance.BALLTOSSGAMECOLOR[1];
			break;
		case ItemList.BALLTOSSGAMEYELLOW:
			sprite.color = sInstance.BALLTOSSGAMECOLOR[2];
			break;
		case ItemList.BALLTOSSGAMEBLUE:
			sprite.color = sInstance.BALLTOSSGAMECOLOR[3];
			break;
		case ItemList.HEARTFENCE:
			sprite.color = sInstance.HEARTFENCECOLOR[0];
			break;
		case ItemList.HEARTFENCEHOTPINK:
			sprite.color = sInstance.HEARTFENCECOLOR[1];
			break;
		case ItemList.HEARTFENCEDEEPPINK:
			sprite.color = sInstance.HEARTFENCECOLOR[2];
			break;
		case ItemList.HEARTFENCEORANGE:
			sprite.color = sInstance.HEARTFENCECOLOR[3];
			break;
		case ItemList.HEARTFENCEBROWN:
			sprite.color = sInstance.HEARTFENCECOLOR[4];
			break;
		case ItemList.HEARTFENCEDARKBROWN:
			sprite.color = sInstance.HEARTFENCECOLOR[5];
			break;
		case ItemList.JAPANESETILEBEIGE:
			sprite.color = sInstance.JAPANESETILE[0];
			break;
		case ItemList.JAPANESETILEGREEN:
			sprite.color = sInstance.JAPANESETILE[1];
			break;
		case ItemList.JAPANESETILEGRAY:
			sprite.color = sInstance.JAPANESETILE[2];
			break;
		case ItemList.JAPANESETILE:
			sprite.color = sInstance.JAPANESETILE[3];
			break;
		case ItemList.MOSAICTILE1:
			sprite.color = sInstance.MOSAICTILE[0];
			break;
		case ItemList.MOSAICTILE2:
			sprite.color = sInstance.MOSAICTILE[1];
			break;
		case ItemList.MOSAICTILE3:
			sprite.color = sInstance.MOSAICTILE[2];
			break;
		case ItemList.MOSAICTILE4:
			sprite.color = sInstance.MOSAICTILE[3];
			break;
		case ItemList.MOSAICTILE5:
			sprite.color = sInstance.MOSAICTILE[4];
			break;
		case ItemList.MOSAICTILE6:
			sprite.color = sInstance.MOSAICTILE[5];
			break;
		case ItemList.MOSAICTILE7:
			sprite.color = sInstance.MOSAICTILE[6];
			break;
		}
	}

	public bool IsTouchFree()
	{
		return !TouchController.GetTouchingFlag() && TouchController.m_TouchableFlag && Singleton<DialogManager>.I.ForefrontPanel == null;
	}

	public static bool IsInGameScene()
	{
		if (sInstance != null)
		{
			return true;
		}
		return false;
	}

	public static int GetCoinPrice(ItemList item)
	{
		ItemListParam.InnerClass innerClass = sInstance.m_ItemList.Param[(int)item];
		int num = innerClass.BuyMoney;
		if (!ForceDispositionManager.IsEnded && item == ItemList.FIELD)
		{
			num *= 4;
		}
		else
		{
			switch (item)
			{
			case ItemList.CHICKEN:
			case ItemList.BEE:
			case ItemList.COW:
			case ItemList.PIG:
				num = GetAnimalCoinPrice(item);
				break;
			case ItemList.CHICKENCOOP:
			case ItemList.APIARY:
			case ItemList.COWPASTURE:
			case ItemList.PIGPEN:
				num = GetAnimalShedCoinPrice(item);
				break;
			case ItemList.NYANKO:
				num = NyankoPrice();
				break;
			case ItemList.EXTENDSHOP:
				num = ShopPrice();
				break;
			}
		}
		return num;
	}

	public static int GetCoinPriceAfterFixed(ItemList item)
	{
		ItemListParam.InnerClass innerClass = sInstance.m_ItemList.Param[(int)item];
		int num = innerClass.BuyMoney;
		if (!ForceDispositionManager.IsEnded && item == ItemList.FIELD)
		{
			num *= 4;
		}
		else
		{
			switch (item)
			{
			case ItemList.CHICKEN:
			case ItemList.BEE:
			case ItemList.COW:
			case ItemList.PIG:
				num = GetAnimalCoinPrice(item, -1);
				break;
			case ItemList.CHICKENCOOP:
			case ItemList.APIARY:
			case ItemList.COWPASTURE:
			case ItemList.PIGPEN:
				num = GetAnimalShedCoinPrice(item, -1);
				break;
			case ItemList.NYANKO:
				num = NyankoPrice();
				break;
			case ItemList.EXTENDSHOP:
				num = ShopPrice();
				break;
			}
		}
		return num;
	}

	public static int GetRubyPrice(ItemList item)
	{
		ItemListParam.InnerClass innerClass = sInstance.m_ItemList.Param[(int)item];
		int result = innerClass.Ruby;
		switch (item)
		{
		case ItemList.CHICKEN:
		case ItemList.BEE:
		case ItemList.COW:
		case ItemList.PIG:
			result = GetAnimalRubyPrice(item);
			break;
		case ItemList.CHICKENCOOP:
		case ItemList.APIARY:
		case ItemList.COWPASTURE:
		case ItemList.PIGPEN:
			result = GetAnimalShedRubyPrice(item);
			break;
		}
		return result;
	}

	public static int GetRubyPriceAfterFixed(ItemList item)
	{
		ItemListParam.InnerClass innerClass = sInstance.m_ItemList.Param[(int)item];
		int result = innerClass.Ruby;
		switch (item)
		{
		case ItemList.CHICKEN:
		case ItemList.BEE:
		case ItemList.COW:
		case ItemList.PIG:
			result = GetAnimalRubyPrice(item, -1);
			break;
		case ItemList.CHICKENCOOP:
		case ItemList.APIARY:
		case ItemList.COWPASTURE:
		case ItemList.PIGPEN:
			result = GetAnimalShedRubyPrice(item, -1);
			break;
		}
		return result;
	}

	public static int GetEventId(ItemList item)
	{
		ItemListParam.InnerClass innerClass = sInstance.m_ItemList.Param[(int)item];
		return innerClass.EventId;
	}

	public static int GetEventCurrencyPrice(ItemList item)
	{
		ItemListParam.InnerClass innerClass = sInstance.m_ItemList.Param[(int)item];
		return innerClass.EventCurrency;
	}

	private static int GetAnimalCoinPrice(ItemList item, int countOffset = 0)
	{
		Transform transform = null;
		switch (item)
		{
		case ItemList.CHICKEN:
			transform = sInstance.m_ChickenCoopBox.transform;
			break;
		case ItemList.BEE:
			transform = sInstance.m_ApiaryBox.transform;
			break;
		case ItemList.COW:
			transform = sInstance.m_CowPastureBox.transform;
			break;
		case ItemList.PIG:
			transform = sInstance.m_PigPenBox.transform;
			break;
		}
		int num = countOffset;
		foreach (Transform item2 in transform)
		{
			DomesticAnimalManager component = item2.GetComponent<DomesticAnimalManager>();
			if (component != null)
			{
				num += component.GetActiveAnimalCount();
			}
		}
		int result = 0;
		if (num < m_ItemPriceList[item].Coin.Length)
		{
			result = m_ItemPriceList[item].Coin[num];
		}
		return result;
	}

	private static int GetAnimalRubyPrice(ItemList item, int countOffset = 0)
	{
		Transform transform = null;
		switch (item)
		{
		case ItemList.CHICKEN:
			transform = sInstance.m_ChickenCoopBox.transform;
			break;
		case ItemList.BEE:
			transform = sInstance.m_ApiaryBox.transform;
			break;
		case ItemList.COW:
			transform = sInstance.m_CowPastureBox.transform;
			break;
		case ItemList.PIG:
			transform = sInstance.m_PigPenBox.transform;
			break;
		}
		int num = countOffset;
		foreach (Transform item2 in transform)
		{
			DomesticAnimalManager component = item2.GetComponent<DomesticAnimalManager>();
			if (component != null)
			{
				num += component.GetActiveAnimalCount();
			}
		}
		int result = 0;
		if (num < m_ItemPriceList[item].Ruby.Length)
		{
			result = m_ItemPriceList[item].Ruby[num];
		}
		return result;
	}

	private static int GetAnimalShedCoinPrice(ItemList item, int countOffset = 0)
	{
		int num = countOffset;
		switch (item)
		{
		case ItemList.CHICKENCOOP:
			num += sInstance.m_ChickenCoopBox.transform.childCount;
			break;
		case ItemList.APIARY:
			num += sInstance.m_ApiaryBox.transform.childCount;
			break;
		case ItemList.COWPASTURE:
			num += sInstance.m_CowPastureBox.transform.childCount;
			break;
		case ItemList.PIGPEN:
			num += sInstance.m_PigPenBox.transform.childCount;
			break;
		}
		int result = 0;
		if (num < m_ItemPriceList[item].Coin.Length)
		{
			result = m_ItemPriceList[item].Coin[num];
		}
		return result;
	}

	private static int GetAnimalShedRubyPrice(ItemList item, int countOffset = 0)
	{
		int num = countOffset;
		switch (item)
		{
		case ItemList.CHICKENCOOP:
			num += sInstance.m_ChickenCoopBox.transform.childCount;
			break;
		case ItemList.APIARY:
			num += sInstance.m_ApiaryBox.transform.childCount;
			break;
		case ItemList.COWPASTURE:
			num += sInstance.m_CowPastureBox.transform.childCount;
			break;
		case ItemList.PIGPEN:
			num += sInstance.m_PigPenBox.transform.childCount;
			break;
		}
		int result = 0;
		if (num < m_ItemPriceList[item].Ruby.Length)
		{
			result = m_ItemPriceList[item].Ruby[num];
		}
		return result;
	}

	public static int ShopPrice()
	{
		int num = ShopLevelController.GetShopLevel() + 1;
		int result = 0;
		switch (num)
		{
		case 1:
			result = ((Property.LanguageIndex == Property.LANGUAGES.JP) ? 1000 : 500);
			break;
		case 2:
			result = 100000;
			break;
		case 3:
			result = 500000;
			break;
		case 4:
			result = 1000000;
			break;
		}
		return result;
	}

	public static int NyankoPrice()
	{
		int allCatCount = PlayerController.GetAllCatCount();
		int num = 0;
		switch (allCatCount)
		{
		case 3:
			return 100;
		case 4:
			if (Property.LanguageIndex != Property.LANGUAGES.JP)
			{
				return 200;
			}
			return 300;
		case 5:
			if (Property.LanguageIndex != Property.LANGUAGES.JP)
			{
				return 400;
			}
			return 500;
		case 6:
			return 1000;
		case 7:
			return 2000;
		case 8:
			return 3000;
		case 9:
			return 5000;
		case 10:
			return 10000;
		case 11:
			return 50000;
		case 12:
			return 100000;
		default:
			return (allCatCount - 11) * 100000;
		}
	}

	public static bool isAtMarkCheck(string str)
	{
		if (str.IndexOf("@") >= 0)
		{
			return true;
		}
		return false;
	}

	public static void FriendQuickPermitSuccessInGameScene(FriendQuickPermitModel result)
	{
		DialogBase dialog = UIController.GetDialog<MoveFriendIslandDialog>("DialogMoveFriendIsland");
		DialogBase dialog2 = UIController.GetDialog<LineMatchingMenuDialog>("DialogLineMatchingMenu");
		if (Singleton<DialogManager>.I.HasOpenedDialog(dialog))
		{
			UIController.CloseDialog(Singleton<DialogManager>.I.ForefrontPanel.name);
			LINEMatching.ClearPartnerLineToken();
			Debug.Log("InFriendDialog");
			return;
		}
		UIController.CloseDialog(Singleton<DialogManager>.I.ForefrontPanel.name, () =>
		{
			UIController.OpenDialog("DialogMoveFriendIsland", false);
		});
		LINEMatching.ClearPartnerLineToken();
		Debug.Log("InOtherDialog");
	}

	public static void AXandPICKAXSell()
	{
		if (PlayerController.GetLevel() >= 6)
		{
			PlayerController.AddShopLineItemList(ItemList.AX);
			PlayerController.AddShopLineItemList(ItemList.AX10);
			PlayerController.AddShopLineItemList(ItemList.PICKAX);
			PlayerController.AddShopLineItemList(ItemList.PICKAX10);
		}
	}

	private void VersionUpCheck()
	{
		LevelController levelController = m_LevelController;
		ItemListParam itemList = m_ItemList;
		if (PlayerController.GetLevel() >= 6)
		{
			AXandPICKAXSell();
		}
		if (PlayerController.GetLevel() >= 10)
		{
			PlayerController.sInstance.SeasenDecoAdd();
		}
		if (FishingController.sInstance.m_FishingLevel >= 7)
		{
			PlayerController.AddShopLineItemList(ItemList.SUSHISHOP);
		}
		PlayerController.sInstance.AddRequiredFishingLvAndPlayerLvItems(false);
		PlayerController.ColorVariationDecoAddUpDate();
		for (int i = 0; i <= PlayerController.GetLevel(); i++)
		{
			if (levelController.Param[i].LevelUnLockItem_0 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_0].ShopType != ShopType.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_0].FunctionType) && PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_0))
			{
				PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_0, levelController.Param[i].LevelUnLockItemCount_0);
			}
			if (levelController.Param[i].LevelUnLockItem_1 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_1].ShopType != ShopType.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_1].FunctionType) && PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_1))
			{
				PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_1, levelController.Param[i].LevelUnLockItemCount_1);
			}
			if (levelController.Param[i].LevelUnLockItem_2 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_2].ShopType != ShopType.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_2].FunctionType) && PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_2))
			{
				PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_2, levelController.Param[i].LevelUnLockItemCount_2);
			}
			if (levelController.Param[i].LevelUnLockItem_3 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_3].ShopType != ShopType.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_3].FunctionType) && PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_3))
			{
				PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_3, levelController.Param[i].LevelUnLockItemCount_3);
			}
			if (levelController.Param[i].LevelUnLockItem_4 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_4].ShopType != ShopType.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_4].FunctionType) && PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_4))
			{
				PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_4, levelController.Param[i].LevelUnLockItemCount_4);
			}
			if (levelController.Param[i].LevelUnLockItem_5 != ItemList.NONE && itemList.Param[(int)levelController.Param[i].LevelUnLockItem_5].ShopType != ShopType.NONE && FunctionController.I.IsFunctionUnlocked(itemList.Param[(int)levelController.Param[i].LevelUnLockItem_5].FunctionType) && PlayerController.AddShopLineItemList(levelController.Param[i].LevelUnLockItem_5))
			{
				PlayerController.AddItemCount(levelController.Param[i].LevelUnLockItem_5, levelController.Param[i].LevelUnLockItemCount_5);
			}
		}
	}

	private void _ManageFriendAtlas()
	{
		bool flag = FriendIslandController.In();
		if (beforeIslandIsFriend != flag)
		{
			if (flag)
			{
				TextureManager.Retain(friendIslandAtlas);
			}
			else
			{
				TextureManager.Release(friendIslandAtlas);
			}
		}
		beforeIslandIsFriend = flag;
	}

	public static Transform GetAmuseTransform(string name)
	{
		return sInstance.AmuseBox.transform.Find(name);
	}

	public static Transform GetFacilityTransform(string name)
	{
		if (name == "FISHBAITFACTORY")
		{
			return FishingController.GetBaitFactory();
		}
		if (name == "SCOOPFACTORY")
		{
			return ExplorerController.GetScoopFactory();
		}
		return sInstance.m_FacilityBox.transform.Find(name);
	}

	public static IEnumerable<Transform> GetAmuseTransforms()
	{
		foreach (Transform item in sInstance.AmuseBox.transform)
		{
			yield return item;
		}
	}

	public static IEnumerable<Transform> GetFacilityTransforms()
	{
		foreach (Transform item in sInstance.m_FacilityBox.transform)
		{
			yield return item;
		}
		yield return FishingController.GetBaitFactory();
		yield return ExplorerController.GetScoopFactory();
	}

	public void CreateFieldText(Transform hitObj, string text, Color color, FieldText.IconType iconType)
	{
		foreach (Transform item in sInstance.m_GameTextBox.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(m_FieldText);
		gameObject.transform.parent = sInstance.m_GameTextBox.transform;
		gameObject.transform.position = hitObj.position + new Vector3(0f, 0f, -100f);
		gameObject.GetComponent<FieldText>().SetParam(text, color, iconType, gameObject.transform.position);
	}

	public bool FieldLoad(bool cancel, out int count, MapController.AREA area = MapController.AREA.NONE)
	{
		count = 0;
		if (m_FieldList.Count <= 0)
		{
			return false;
		}
		foreach (ObjectManager field in m_FieldList)
		{
			if (field.SpriteLoad(cancel, area))
			{
				count++;
			}
		}
		return true;
	}

	public bool IsFieldComplete(MapController.AREA area, int loadMax, out float prog)
	{
		int num = 1;
		loadMax++;
		foreach (ObjectManager field in m_FieldList)
		{
			if (!field.IsReady(area))
			{
				prog = (float)num / (float)loadMax;
				return false;
			}
			num++;
		}
		prog = (float)num / (float)loadMax;
		return true;
	}
}
