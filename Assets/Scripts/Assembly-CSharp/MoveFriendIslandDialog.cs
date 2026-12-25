using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveFriendIslandDialog : DialogBase
{
	protected enum MODE
	{
		RECOMMEND = 0,
		FAN = 1,
		FAVORITE = 2,
		NUM = 3
	}

	private enum SideButtonTypes
	{
		Left = 1,
		Right = 2,
		Both = 3
	}

	private const int islandPerPage = 6;

	private const int pageCount = 10;

	private new static MoveFriendIslandDialog sInstance;

	[SerializeField]
	private exSprite bgSprite;

	[SerializeField]
	private Discovery discovery;

	[SerializeField]
	private GameObject ship;

	[SerializeField]
	private IslandBox islandBox;

	[SerializeField]
	private GameObject speechPrefab;

	[SerializeField]
	private GameObject[] sideButtons;

	[SerializeField]
	private TextMeshHelper pageText;

	[SerializeField]
	private GameObject catParent;

	private static float m_CatParentThickness = -5f;

	[SerializeField]
	private GameObject[] modeSelectButtons;

	[SerializeField]
	private GameObject[] modeTitles;

	private static MODE currentMode = MODE.FAVORITE;

	private static int oldModeOffset = 0;

	private static int oldModeTotal = 0;

	private bool firstChange = true;

	[SerializeField]
	private iTween.EaseType setModeEaseType = iTween.EaseType.easeOutElastic;

	[SerializeField]
	private float setModeTime = 1f;

	[SerializeField]
	private iTween.EaseType setModeButtonEaseType = iTween.EaseType.easeOutElastic;

	[SerializeField]
	private float setModeButtonTime = 1f;

	[SerializeField]
	private Vector3 setModeActiveButtonScale = new Vector3(0.8f, 0.8f, 1f);

	[SerializeField]
	private Vector3 setModeInactiveButtonScale = Vector3.one;

	private IslandDecoShopList m_IslandDecoShopList;

	[SerializeField]
	private float uiFadeoutDelay = 0.5f;

	[SerializeField]
	private float uiFadeoutTime = 1f;

	[SerializeField]
	private float uiFadeoutMoveLength = 200f;

	[SerializeField]
	private iTween.EaseType uiFadeoutEaseType = iTween.EaseType.easeOutElastic;

	[SerializeField]
	private float gameCameraMoveLength = 25f;

	[SerializeField]
	private iTween.EaseType gameCameraFadeoutEaseType = iTween.EaseType.linear;

	private bool openingDialog;

	[SerializeField]
	private float bgAlpha = 1f;

	private float beforeUICameraSize = 200f;

	private Vector2 beforeBgSpriteScale = Vector2.one;

	private Vector3 beforeBgSpritePosition = Vector3.zero;

	private static int[] islandOffset = new int[3];

	private static int[] islandTotalCount = new int[3];

	private static MODE requestMode = currentMode;

	private static List<FriendListInfoModel> recommendFriendList = null;

	private static List<FriendListInfoModel> favoriteList = null;

	private static FriendFollowerListModel fanList = null;

	private static List<FriendListInfoModel> oldRecommendFriendList = null;

	private static List<FriendListInfoModel> oldFavoriteList = null;

	private static FriendFollowerListModel oldFanList = null;

	private bool isRequestFinished;

	public static bool IsOpeningDialog
	{
		get
		{
			return sInstance.openingDialog;
		}
	}

	private void _SetModeView(MODE mode)
	{
		currentMode = mode;
		for (int i = 0; i < modeTitles.Length; i++)
		{
			modeTitles[i].SetActive(i == (int)mode);
			if (i != (int)mode)
			{
				modeTitles[i].transform.localScale = Vector3.zero;
			}
			iTween.ScaleTo(modeSelectButtons[i].gameObject, iTween.Hash("scale", (mode != (MODE)i) ? setModeInactiveButtonScale : setModeActiveButtonScale, "time", setModeButtonTime, "easetype", setModeButtonEaseType));
		}
		iTween.ScaleTo(modeTitles[(int)mode].gameObject, iTween.Hash("scale", Vector3.one, "time", setModeTime, "easetype", setModeEaseType));
	}

	private void _SetMode(MODE mode, bool getData = true)
	{
		if (currentMode == mode && getData)
		{
			return;
		}
		_BackupList();
		if (getData)
		{
			_StartWebRequest(mode, islandOffset[_GetModeIndex(mode)], () =>
			{
				_SetModeView(mode);
				_SetIslands(mode);
			}, () =>
			{
				_Restore();
			});
		}
		else
		{
			_SetModeView(mode);
		}
	}

	private new void Awake()
	{
		sInstance = this;
		if (m_IslandDecoShopList == null)
		{
			m_IslandDecoShopList = (IslandDecoShopList)Resources.Load("IslandDecoShopList.param");
		}
	}

	protected override void StartClose()
	{
		islandBox.DisableFireworkTrail();
		islandBox.ShowIslandName(false);
		GameController.CameraFarOn();
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(1f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_Game_DL);
		});
	}

	public void OpenDialog(MonoBehaviour dummy, bool immdiate = false)
	{
		_SetMode(currentMode, false);
		if (!FriendIslandController.In())
		{
			GameController.SaveAll();
			SaveDataManager.Backup(SaveDataManager.GetSaveData());
		}
		base.gameObject.SetActive(true);
		_StartWebRequest(currentMode, islandOffset[_GetModeIndex(currentMode)], () =>
		{
		}, () =>
		{
		});
		dummy.StartCoroutine(OpenDialogRoutine(currentMode, immdiate));
	}

	private void _UpdateBgAlpha(float a)
	{
		bgAlpha = a;
	}

	private IEnumerator OpenDialogRoutine(MODE mode, bool immdiate)
	{
		if (openingDialog)
		{
			yield break;
		}
		islandBox.ClearIslands();
		openingDialog = true;
		if (!immdiate)
		{
			Camera uiCamera = UICamera.Get();
			Camera gameCamera = GameCamera.Get();
			beforeUICameraSize = uiCamera.orthographicSize;
			beforeBgSpriteScale = bgSprite.scale;
			beforeBgSpritePosition = bgSprite.transform.localPosition;
			float lastCameraSizeScale = (beforeUICameraSize - uiFadeoutMoveLength) / beforeUICameraSize;
			base.transform.localScale = new Vector3(2f, 2f, 1f);
			iTween.ScaleTo(base.gameObject, iTween.Hash("scale", new Vector3(1f, 1f, 1f), "time", uiFadeoutTime + uiFadeoutTime, "delay", uiFadeoutDelay, "easetype", uiFadeoutEaseType));
			bgSprite.gameObject.SetActive(true);
			_SetBgAlpha(bgAlpha = 0f);
			iTween.ValueTo(base.gameObject, iTween.Hash("from", 0f, "to", 1f, "time", uiFadeoutTime, "delay", uiFadeoutDelay, "onupdate", "_UpdateBgAlpha"));
			yield return new WaitForSeconds(uiFadeoutTime + uiFadeoutDelay);
		}
		else
		{
			base.transform.localScale = Vector3.one;
			bgSprite.gameObject.SetActive(true);
			_SetBgAlpha(bgAlpha = 1f);
		}
		while (!_IsRequestFinished())
		{
			yield return null;
		}
		if (!_IsRequestSuccessed())
		{
			while (Singleton<DialogManager>.I.IsShowingDialog() && Singleton<DialogManager>.I.ForefrontPanel != this && Singleton<DialogManager>.I.ForefrontPanel.gameObject.activeSelf)
			{
				yield return null;
			}
			UIController.CloseDialog(base.name);
		}
		else
		{
			_SetIslands(mode);
		}
		openingDialog = false;
	}

	private IEnumerator _SpeechDiscovery()
	{
		bool onFinish = false;
		GameObject speech = UnityEngine.Object.Instantiate(speechPrefab);
		speech.transform.parent = ship.transform;
		Vector3 pos = speech.transform.localPosition;
		pos.z = -10f;
		speech.transform.localPosition = pos;
		speech.GetComponent<SpeechManager>().SetParam((GameObject speechManager) =>
		{
			onFinish = true;
			UnityEngine.Object.Destroy(speechManager);
		}, "CAPTAINSPEECH7", UICamera.Get(), 0f, string.Empty, string.Empty, string.Empty);
		while (!onFinish)
		{
			yield return null;
		}
	}

	protected override void StartOpen()
	{
		Resources.UnloadUnusedAssets();
		GC.Collect();
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(0.5f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().StopAllSE();
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_FriendIsland_DL);
		});
	}

	protected override void FinishOpen()
	{
		GameController.CameraFarOff();
	}

	protected override void Opened()
	{
		CheckTouch();
	}

	protected override void FinishClose()
	{
		islandBox.ClearIslands();
		base.gameObject.SetActive(false);
	}

	private void _SetBgAlpha(float a)
	{
		Color color = new Color(1f, 1f, 1f, a);
		bgSprite.color = color;
		exSprite[] componentsInChildren = m_ScrollObj.GetComponentsInChildren<exSprite>();
		foreach (exSprite exSprite2 in componentsInChildren)
		{
			exSprite2.color = color;
		}
	}

	protected override void Update()
	{
		base.Update();
		_SetBgAlpha(bgAlpha);
		_UpdatePageIndex();
	}

	private void _SetOffset(MODE mode, int offset)
	{
		_BackupList();
		if (mode == MODE.RECOMMEND || mode == MODE.FAVORITE)
		{
			_SetIslandOffset(mode, offset);
			_SetIslands(mode);
			return;
		}
		_StartWebRequest(currentMode, offset, () =>
		{
			_SetIslands(mode);
		}, () =>
		{
			_Restore();
		});
	}

	private void _MovePage(SideButtonTypes button)
	{
		int num = _GetModeIndex(currentMode);
		int num2 = ((button != SideButtonTypes.Left) ? 6 : (-6));
		int num3 = islandOffset[num];
		int num4 = _GetTotalIslands(currentMode);
		int num5 = (num4 + 6 - 1) / 6 * 6;
		num3 = (num3 + num2 + num5) % num5;
		num3 = num3 / 6 * 6;
		_SetOffset(currentMode, num3);
	}

	private void _SetIslandOffset(MODE mode, int offset)
	{
		islandOffset[_GetModeIndex(mode)] = offset;
	}

	private void _SetPageInfo(MODE mode, int total)
	{
		islandTotalCount[(int)mode] = total;
		int num = _GetTotalPage(mode);
		int value = islandOffset[(int)mode] / 6;
		islandOffset[(int)mode] = Mathf.Clamp(value, 0, num - 1) * 6;
		_ShowSideButton(num > 1);
	}

	private void _UpdatePageIndex()
	{
		int num = _GetTotalPage(currentMode);
		if (num > 0)
		{
			int num2 = _GetTotalIslands(currentMode);
			if (currentMode == MODE.FAVORITE)
			{
				num2--;
			}
			string empty = string.Empty;
			empty = ((Property.LanguageIndex == Property.LANGUAGES.JP) ? (num2 + GameString.GetString("MEN") + "(" + _GetCurPage(currentMode) + "/" + num + GameString.GetString("PAGE") + ")") : (num2 + " " + GameString.GetString("MEN") + "(" + _GetCurPage(currentMode) + "/" + num + GameString.GetString("PAGE") + ")"));
			pageText.gameObject.SetActive(true);
			pageText.SetText(empty);
		}
		else
		{
			pageText.gameObject.SetActive(false);
		}
	}

	private static int _GetModeIndex(MODE mode)
	{
		return (int)mode;
	}

	private static int _GetTotalIslands(MODE mode)
	{
		return islandTotalCount[_GetModeIndex(mode)];
	}

	private static int _GetCurPage(MODE mode)
	{
		return islandOffset[_GetModeIndex(mode)] / 6 + 1;
	}

	private static int _GetTotalPage(MODE mode)
	{
		return Mathf.Max((islandTotalCount[_GetModeIndex(mode)] + 6 - 1) / 6, 1);
	}

	protected void _SetIslands(MODE mode)
	{
		FriendListInfoModel[] array = null;
		int myIslandIndex = -1;
		array = new FriendListInfoModel[6];
		int num = _GetModeIndex(mode);
		int num2 = islandOffset[num];
		switch (mode)
		{
		case MODE.FAN:
			array = fanList.friends.ToArray();
			break;
		case MODE.FAVORITE:
		{
			int count = Mathf.Min(array.Length, favoriteList.Count - num2);
			favoriteList.CopyTo(num2, array, 0, count);
			myIslandIndex = ((num2 != 0) ? (-1) : 0);
			break;
		}
		case MODE.RECOMMEND:
		{
			int num3 = Mathf.Min(_GetTotalIslands(mode) - islandOffset[num], 6);
			array = new FriendListInfoModel[num3];
			if (num3 > 0)
			{
				recommendFriendList.CopyTo(num2, array, 0, num3);
			}
			break;
		}
		}
		islandBox.SetIslands(array, myIslandIndex);
	}

	private void _ShowSideButton(bool show, SideButtonTypes type = SideButtonTypes.Both)
	{
		for (int i = 0; i < sideButtons.Length; i++)
		{
			if (((uint)type & (uint)(1 << i)) == 0)
			{
				continue;
			}
			GameObject gameObject = sideButtons[i];
			gameObject.SetActive(show);
			if (show)
			{
				Animation componentInChildren = gameObject.GetComponentInChildren<Animation>();
				if (componentInChildren != null)
				{
					componentInChildren.Play();
				}
			}
		}
	}

	private void _BackupList()
	{
		oldRecommendFriendList = recommendFriendList;
		oldFavoriteList = favoriteList;
		oldFanList = fanList;
	}

	private void _ClearBackupList()
	{
		oldRecommendFriendList = null;
		oldFavoriteList = null;
		oldFanList = null;
	}

	private void _RestoreList()
	{
		recommendFriendList = oldRecommendFriendList;
		favoriteList = oldFavoriteList;
		fanList = oldFanList;
	}

	private void _Restore()
	{
		MODE mode = currentMode;
		_RestoreList();
		_SetPageInfo(mode, islandTotalCount[_GetModeIndex(mode)]);
		if (_IsRequestSuccessed())
		{
			_SetIslands(mode);
		}
	}

	private bool _IsRequestFinished()
	{
		return isRequestFinished;
	}

	public static bool IsRequestSuccessed()
	{
		return sInstance != null && sInstance._IsRequestSuccessed();
	}

	private bool _IsRequestSuccessed()
	{
		switch (requestMode)
		{
		case MODE.FAN:
			return fanList != null;
		case MODE.FAVORITE:
			return favoriteList != null;
		case MODE.RECOMMEND:
			return recommendFriendList != null;
		default:
			return false;
		}
	}

	private void _StartWebRequest(MODE mode, int offset, Action onSuccess, Action onFailed)
	{
		requestMode = mode;
		if (requestMode == MODE.RECOMMEND && recommendFriendList != null)
		{
			isRequestFinished = true;
			_SetOffset(mode, offset);
			_SetPageInfo(mode, recommendFriendList.Count);
			if (onSuccess != null)
			{
				onSuccess();
			}
			return;
		}
		_ShowSideButton(false);
		isRequestFinished = false;
		switch (requestMode)
		{
		case MODE.FAN:
			_StartGetFanList(onSuccess, onFailed, offset, 6);
			break;
		case MODE.FAVORITE:
			_StartGetFavoriteList(offset, onSuccess, onFailed);
			break;
		case MODE.RECOMMEND:
			_StartGetRecommend(offset, onSuccess, onFailed);
			break;
		}
	}

	private void _StartGetFanList(Action onSuccess, Action onFailed, int offset, int limit)
	{
		fanList = null;
		WebRequest.sInstance.GetFriendFollowerList(offset, limit, (FriendFollowerListModel model) =>
		{
			fanList = model;
			_SetIslandOffset(MODE.FAN, offset);
			_SetPageInfo(MODE.FAN, fanList.followerCount);
			if (onSuccess != null)
			{
				onSuccess();
			}
			isRequestFinished = true;
		}, () =>
		{
			if (onFailed != null)
			{
				onFailed();
			}
			isRequestFinished = true;
		});
	}

	public static void ClearRecommendIsland()
	{
		recommendFriendList = null;
	}

	private void _StartGetRecommend(int offset, Action onSuccess, Action onFailed)
	{
		ClearRecommendIsland();
		WebRequest.sInstance.GetRecommendUserList(60, (RecommendUserListModel model) =>
		{
			List<FriendListInfoModel> list = new List<FriendListInfoModel>();
			list.AddRange(model.randomUsers);
			list.AddRange(model.topUsers);
			list.Shuffle();
			recommendFriendList = list;
			_SetIslandOffset(MODE.FAVORITE, offset);
			_SetPageInfo(MODE.RECOMMEND, recommendFriendList.Count);
			if (onSuccess != null)
			{
				onSuccess();
			}
			isRequestFinished = true;
		}, () =>
		{
			if (onFailed != null)
			{
				onFailed();
			}
			isRequestFinished = true;
		});
	}

	private void _StartGetFavoriteList(int offset, Action onSuccess, Action onFailed)
	{
		favoriteList = null;
		int shopLevel = -1;
		int extendFieldLevel = -1;
		if (!FriendIslandController.In())
		{
			shopLevel = ShopLevelController.GetShopLevel();
			extendFieldLevel = MapController.sInstance.GetLvOfExtendedField();
		}
		WebRequest.sInstance.GetFriendFollowList((FriendFollowListModel model) =>
		{
			if (_ValidateFavoriteList(model))
			{
				favoriteList = new List<FriendListInfoModel>();
				favoriteList.Add(model.myIsland);
				favoriteList.AddRange(model.friends);
				_SetIslandOffset(MODE.FAVORITE, offset);
				_SetPageInfo(MODE.FAVORITE, favoriteList.Count);
				PlayerController.sInstance.m_MyIslandInfo = model.myIsland;
				if (onSuccess != null)
				{
					onSuccess();
				}
				isRequestFinished = true;
			}
			else
			{
				UIController.OpenOkDialogStartCoroutine(null, GameString.GetString("FRIEND_ISLAND_DATAFAILED1"), () =>
				{
					if (onSuccess != null)
					{
						onSuccess();
					}
					isRequestFinished = true;
				});
			}
		}, () =>
		{
			if (onFailed != null)
			{
				onFailed();
			}
			isRequestFinished = true;
		}, shopLevel, extendFieldLevel);
	}

	private static bool _ValidateFavoriteList(FriendFollowListModel model)
	{
		return model != null && model.myIsland != null && model.myIsland.friendDetail != null && model.friends != null;
	}

	private bool _IsButtonEnabled()
	{
		return !openingDialog && isRequestFinished;
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		if (!_IsButtonEnabled())
		{
			return;
		}
		switch (iButton.name)
		{
		case "CloseButton":
			if (!FriendIslandController.In())
			{
				UIController.CloseDialog(base.name);
				break;
			}
			GameController.DontOpenMoveFriendIslandDialog = true;
			FriendIslandController.BackToHome();
			break;
		case "CatParent":
		{
			Akindo component = iButton.GetComponent<Akindo>();
			if (component != null)
			{
				component.TapAction();
				EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.SailorVoice);
			}
			break;
		}
		case "Fireworks":
			if (!TutorialController.IsTutorialEnd("SuggestDecoration"))
			{
				StartCoroutine(WaitCloseTutorialDialog());
			}
			else
			{
				UIController.OpenDialog("DialogIslandDecoShop");
			}
			break;
		case "ConnectButton":
			UIController.OpenDialog("DialogConnectMethodSelect");
			Tutorial_InIslandMap.OnTapConnectFriend();
			break;
		case "FanButton":
			_SetMode(MODE.FAN);
			break;
		case "FavoriteButton":
			_SetMode(MODE.FAVORITE);
			break;
		case "RecommendButton":
			_SetMode(MODE.RECOMMEND);
			Tutorial_InIslandMap.OnTapRecommend();
			break;
		case "LeftArrow":
			_MovePage(SideButtonTypes.Left);
			break;
		case "RightArrow":
			_MovePage(SideButtonTypes.Right);
			break;
		}
	}

	private IEnumerator WaitCloseTutorialDialog()
	{
		Tutorial_SuggestDecoration.OnTapFWIcon();
		while (!TutorialController.IsTutorialEnd("SuggestDecoration"))
		{
			yield return null;
		}
		UIController.OpenDialog("DialogIslandDecoShop");
	}

	public static void SetFriendListInBootScene(FriendListModel model)
	{
	}

	public static void DiscoveryNewFriendIsland(FriendListInfoModel info)
	{
		if (sInstance != null)
		{
			sInstance.StartCoroutine(sInstance._DiscoveryNewFriendIsland(info));
		}
	}

	public IEnumerator _DiscoveryNewFriendIsland(FriendListInfoModel info)
	{
		bool onFinished = false;
		discovery.Open(info, () =>
		{
			onFinished = true;
		});
		while (!onFinished)
		{
			yield return null;
		}
		yield return new WaitForSeconds(1f);
		onFinished = false;
		discovery.Close(() =>
		{
			onFinished = true;
		});
		while (!onFinished)
		{
			yield return null;
		}
		islandBox.SetNewFriendIsland(info, false);
	}

	public static FriendIslandIcon GetMyIsland()
	{
		if (sInstance == null)
		{
			return null;
		}
		return sInstance.islandBox.GetMyIsland();
	}

	public static void SaveFavorite(FriendIslandModel model)
	{
	}

	public static void LoadFavorite(FriendIslandModel model)
	{
	}

	public override bool IsMoneyEnable()
	{
		return false;
	}

	public static void ResetCatPosition()
	{
		if (sInstance != null)
		{
			Vector3 localPosition = sInstance.catParent.transform.localPosition;
			sInstance.catParent.transform.localPosition = new Vector3(localPosition.x, localPosition.y, m_CatParentThickness);
		}
	}

	public static void SetCatPosition(float toZ, float offset)
	{
		if (sInstance != null)
		{
			Vector3 position = sInstance.catParent.transform.position;
			sInstance.catParent.transform.position = new Vector3(position.x, position.y, toZ + offset);
		}
	}
}
