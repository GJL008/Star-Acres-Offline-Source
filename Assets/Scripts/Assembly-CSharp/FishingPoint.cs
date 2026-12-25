using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FishingPoint : MonoBehaviour
{
	public enum State
	{
		None = 0,
		Fishing = 1,
		Fighting = 2,
		Cancel = 3
	}

	[Serializable]
	public class WatchPoint
	{
		public Vector3 position;

		public Vector3 route;

		public Character.DIRECTION direction;
	}

	[SerializeField]
	private Material[] usedMaterial;

	[SerializeField]
	public int EntryGrid = 300;

	[SerializeField]
	public Vector3[] Routes;

	[SerializeField]
	private Float fishingFloat;

	[SerializeField]
	private FightController fightController;

	[SerializeField]
	private FishManager fishManager;

	[SerializeField]
	private FishingCircleController fishingCircle;

	[SerializeField]
	private exSprite fishingArea;

	[SerializeField]
	public float zOffset;

	[SerializeField]
	private bool throwLeft = true;

	private FishingPopup fishingPopup;

	[SerializeField]
	private Vector3 popupOffset;

	private string baitName;

	private Transform gameFieldTransform;

	[SerializeField]
	public GameObject bucket;

	[SerializeField]
	public GameObject rodBox;

	[HideInInspector]
	public Character cat;

	private CharacterState_Fishing2 fishingCat;

	private long m_ResumeTime;

	private int m_LoseCount;

	public State state;

	public Fish targetFish;

	private bool finishStartAnimation;

	private bool floatLanding;

	private bool abortFishing;

	private bool throwBait;

	private Action tapAction;

	private ButtonManager fishingCollider;

	private bool waitThrowBait;

	private Vector3 fishingPoint;

	private bool waitTapSea;

	[SerializeField]
	private GameObject changeRodButton;

	[SerializeField]
	private List<string> keepFishingRod;

	private FishingRod fishingRod;

	private int selectRod;

	[SerializeField]
	private GameObject linePrefab;

	private FishingLine fishingLine;

	[SerializeField]
	private Vector2 attentionCameraOffset = new Vector2(-2f, 1f);

	[SerializeField]
	private float cameraSize = 6.5f;

	private int FieldCameraSize = 8;

	private Vector3 FieldCameraPosition = new Vector3(0f, 0f, 0f);

	[SerializeField]
	private GameObject returnButton;

	private HashSet<CharacterState_WatchFishing> watchers = new HashSet<CharacterState_WatchFishing>();

	[SerializeField]
	public WatchPoint[] watchPoint;

	[SerializeField]
	public float WatchPointRandomRadius;

	public static FishingPoint CurrentFishingPoint { get; private set; }

	public static bool IsActive
	{
		get
		{
			return CurrentFishingPoint != null;
		}
	}

	private void Start()
	{
		fishingPopup = GameObject.Find("UI").transform.Find("FishingPopUp").GetComponent<FishingPopup>();
		fishingCollider = GameObject.Find("UI").transform.Find("FishingCollider").GetComponent<ButtonManager>();
		gameFieldTransform = GameObject.Find("Game").transform;
		_HideReturnButton();
	}

	public void Initialize()
	{
		_WatcherBreakup();
		UIController.CloseFishingFightGauge();
		if (fishingCollider != null)
		{
			_SetFishingCollider(false);
			_ShowDefaultUI();
			UIController.CloseFishingFightUI();
			_EndFishing(fishingCat);
			_UnloadTexture();
			CurrentFishingPoint = null;
			_Reset();
		}
	}

	private void _UseItems()
	{
		if (fishingRod != null)
		{
			FishingController.UseFishingRod(fishingRod.name);
		}
		PlayerController.AddItemCount(GameController.GetItemNameByName(baitName), -1);
	}

	private bool _SummonCat(string baitName)
	{
		if (cat != null)
		{
			Tutorial_LetsFishing.OnSummonedCat();
			return false;
		}
		if (PlayerController.GetFreeCatCount() <= 0)
		{
			UIController.OpenCatEmptyDialog();
			return false;
		}
		_UpdateKeepFishingRod();
		if (FishingController.GetCurrentRodInfo().count <= 0)
		{
			UIController.OpenCautionDialogOfEmptyRod(FishingController.sInstance.m_UsingRod);
			return false;
		}
		_SetFishingRod();
		this.baitName = baitName;
		cat = CatController.Fishing(this);
		Tutorial_LetsFishing.OnSummonedCat();
		_SetWatcher();
		return true;
	}

	public void NotifyArrival()
	{
		StopAllCoroutines();
		if (!abortFishing && TouchController.sInstance.GetMovingObject() == null)
		{
			_HideDefaultUI();
			UIController.OpenFishingFightUI();
			StartCoroutine(_Fishing());
			Tutorial_LetsFishing.OnArrivedCat();
		}
		else if (cat != null)
		{
			CharacterState_Fishing2 stateClass = cat.GetStateClass<CharacterState_Fishing2>();
			stateClass.EndFishing();
			_EndFishing(stateClass);
			Initialize();
		}
	}

	public void AbortFishing()
	{
		abortFishing = true;
	}

	private void _Reset()
	{
		state = State.None;
		finishStartAnimation = false;
		floatLanding = false;
		abortFishing = false;
		targetFish = null;
	}

	private IEnumerator _CancelFishing()
	{
		fishingFloat.ClearApproachFish();
		_AttentionToCat();
		fishingLine.Mode = FishingLine.MODE.Tight;
		fishingFloat.Catchup(fishingRod);
		bool onComplete = false;
		fishingCat.CancelFishing(() =>
		{
			onComplete = true;
		});
		while (!onComplete)
		{
			yield return null;
		}
		_InactiveFishingLine();
		fishingFloat.gameObject.SetActive(false);
		_SetFishingCollider(false);
	}

	public bool IsFighting()
	{
		return fightController != null && fightController.IsFighting();
	}

	public bool HasCatSummoned()
	{
		return cat != null;
	}

	private IEnumerator _Fishing()
	{
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(0.5f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().StopAllSE();
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_Fishing_DL);
		});
		CurrentFishingPoint = this;
		_LoadTexture();
		fishingCat = cat.GetStateClass<CharacterState_Fishing2>();
		while (true)
		{
			_Reset();
			_AttentionToCat();
			yield return StartCoroutine(_WaitThrowBait());
			while (true)
			{
				if (!abortFishing)
				{
					_ShowReturnButton();
					yield return StartCoroutine(_WaitTapSea());
					_HideReturnButton();
					if (!abortFishing)
					{
						state = State.Fishing;
						_PreStartFishing();
						yield return StartCoroutine(_WaitForFinishStartAnimation());
						_StartFishing();
						_SetFishingCollider(true);
						while (state == State.Fishing)
						{
							yield return null;
						}
						if (state != State.Fighting)
						{
							yield return StartCoroutine(_CancelFishing());
							_Reset();
							_AttentionToCat();
							continue;
						}
						_UseItems();
						fishManager.OtherFishEscape(targetFish, true);
						targetFish.SetCenterToHead();
						fightController.Setup(targetFish, cat, fishingCat, fishingCollider, fishingCircle, fishingRod);
						m_ResumeTime = GameController.GetNowTime();
						while (fightController.IsFighting())
						{
							if (fishingLine != null)
							{
								fishingLine.Mode = FishingLine.MODE.Tight;
							}
							yield return null;
						}
						long diffTime = GameController.GetDiffTime(m_ResumeTime);
						WebRequest.sInstance.sendPlayFishingActionLog(fightController.IsWin(), targetFish.GetItemList().ToString(), fishingRod.name, baitName, diffTime, FishingController.GetLevel());
						if (fightController.IsWin())
						{
							bool isSuper = FishListParam.IsSuperRare(targetFish.GetItemList());
							_StartWatcherGlad(isSuper);
							targetFish.SetCenterToHead();
							PlayerController.AddItemCount(targetFish.GetItemList(), 1);
							if (targetFish != null && FishListParam.IsSuperRare(targetFish.GetItemList()))
							{
								FishingController.sInstance.RAREFISH_LATEST_GET_TIME = GameController.GetNowTime();
								if (Tutorial_FishingGoldenFish.IsGoldFishMode())
								{
									Tutorial_FishingGoldenFish.OnFinishGoldFishMode();
								}
							}
							yield return StartCoroutine(_FishingWin(isSuper));
							if (FishingController.GetLvUpFlag())
							{
								yield return StartCoroutine(_ShowLevelUpDialog());
							}
							if (FishingController.IsCurrentRodBroken())
							{
								yield return StartCoroutine(_ShowBrokenInfomation());
							}
							_EndWatcherGlad();
							if (!TutorialController.IsTutorialEnd("FishingOrderStart"))
							{
								Tutorial_FishingOrderStart.UpdateGetFishes();
							}
							if (!TutorialController.IsTutorialEnd("FishingBuyBambooRod"))
							{
								Tutorial_FishingBuyBambooRod.OnFinishFishing();
							}
							if (!TutorialController.IsTutorialEnd("FishingCreateBait"))
							{
								Tutorial_FishingCreateBait.CheckFishingLevel();
							}
						}
						else
						{
							yield return StartCoroutine(_FishingLose());
							if (FishingController.IsCurrentRodBroken())
							{
								yield return StartCoroutine(_ShowBrokenInfomation());
							}
							StartCoroutine(_HintDialog(targetFish.m_FishInfo.Name));
						}
						if (targetFish != null)
						{
							UnityEngine.Object.Destroy(targetFish.gameObject);
						}
						if (!abortFishing)
						{
							break;
						}
					}
				}
				fishingCat.EndFishing();
				_WatcherBreakup();
				UIController.CloseFishingFightGauge();
				_SetFishingCollider(false);
				_ShowDefaultUI();
				UIController.CloseFishingFightUI();
				_EndFishing(fishingCat);
				_RepositCamera();
				_UnloadTexture();
				CurrentFishingPoint = null;
				_Reset();
				EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(1f, () =>
				{
					EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_Game_DL);
				});
				yield break;
			}
			baitName = null;
		}
	}

	public void QuitFishingFromCat()
	{
		cat = null;
		UIController.SetFishingUI(false);
	}

	private void _EndFishing(CharacterState_Fishing2 fishingCat)
	{
		_InactiveFishingLine();
		_InactiveFishingRod();
		fishingFloat.gameObject.SetActive(false);
		_UnlockCamera();
		fishManager.AllFishEscape();
	}

	public bool IsFishing()
	{
		return state == State.Fishing;
	}

	private IEnumerator _FishingWin(bool isSuper)
	{
		targetFish.StopMove();
		EL_Singleton<SoundManager>.GetInstance().PlayJingle(SoundManager.JINGLE.FishGet);
		fishingCat.StartCatch();
		yield return new WaitForSeconds(0.1f);
		bool finished = false;
		GameCamera.StartTrackingWithDetail(cat.transform, new Vector2(5f, 2f), 5f, 5.5f);
		targetFish.JumpToCat(fishingCat.GetCatchupPosition(), () =>
		{
			finished = true;
		});
		fishingLine.SetEndPoint(targetFish.GetFishImageTransform(), Vector3.zero);
		fishingCat.WaitCatch();
		while (!finished)
		{
			yield return null;
		}
		fishingCat.WaitUIClose();
		yield return StartCoroutine(_OpenResultUI());
		_InactiveFishingLine();
		targetFish.gameObject.SetActive(false);
		finished = false;
		fishingCat.GladForWin(isSuper, () =>
		{
			finished = true;
		});
		while (!finished)
		{
			yield return null;
		}
		m_LoseCount = 0;
	}

	private IEnumerator _FishingLose()
	{
		_InactiveFishingLine();
		_InactiveFishingRod();
		bool onFinish = false;
		targetFish.Escape(cat.transform.position, true);
		fishingCat.FightLose(() =>
		{
			onFinish = true;
		});
		while (!onFinish)
		{
			yield return null;
		}
		m_LoseCount++;
	}

	private IEnumerator _OpenResultUI()
	{
		float size = targetFish.m_Size;
		FishingController.sInstance.SetFishRecord(targetFish.m_FishInfo, size, targetFish.m_MissCount);
		bool opend = true;
		FishingResultUI.sInstance.gameObject.SetActive(true);
		FishingResultUI.sInstance.SetUp(targetFish, size, () =>
		{
			opend = false;
		});
		while (opend)
		{
			yield return null;
		}
	}

	private IEnumerator _ShowLevelUpDialog()
	{
		while (Singleton<DialogManager>.I.ForefrontPanel != null)
		{
			yield return null;
		}
		bool isOpeningDialog = true;
		EL_Singleton<SoundManager>.GetInstance().PlayJingle(SoundManager.JINGLE.LevelUp);
		UIController.OpenFishingLevelUpDialog(() =>
		{
			isOpeningDialog = false;
		});
		yield return null;
		while (isOpeningDialog)
		{
			yield return null;
		}
		yield return null;
	}

	private IEnumerator _HintDialog(ItemList fishName)
	{
		if (FishingController.GetBuyableRod() != ItemList.NONE)
		{
			bool IsOpening = true;
			UIController.OpenCautionDialog(CautionDialog.CautionType.HINT_BUYABLE_ROD, new Dictionary<string, int>
			{
				{
					"ItemId",
					(int)FishingController.sInstance.m_UsingRod
				},
				{
					"FishId",
					(int)fishName
				}
			}, () =>
			{
				IsOpening = false;
			});
			while (IsOpening)
			{
				yield return null;
			}
			if (!TutorialController.IsTutorialEnd("FishingBuyRod"))
			{
				Tutorial_FishingBuyRod.OnLose();
			}
		}
		else if (FishingController.GetSuperordinateRod() != ItemList.NONE)
		{
			UIController.OpenCautionDialog(CautionDialog.CautionType.HINT_EQUIPABLE_ROD, new Dictionary<string, int>
			{
				{
					"ItemId",
					(int)FishingController.sInstance.m_UsingRod
				},
				{
					"FishId",
					(int)fishName
				}
			});
		}
		else
		{
			UIController.OpenCautionDialog(CautionDialog.CautionType.HINT_LOSE_FISHING, new Dictionary<string, int>
			{
				{
					"ItemId",
					(int)FishingController.sInstance.m_UsingRod
				},
				{
					"FishId",
					(int)fishName
				}
			});
		}
	}

	private void TapBucket()
	{
		OpenBaitPopUp();
	}

	public void OpenBaitPopUp()
	{
		if (FishingController.sInstance.m_UsingRod == ItemList.NONE && FishingController.sInstance.m_RodList.Count != 0)
		{
			FishingController.EquipRod(GameController.GetItemNameByName(FishingController.sInstance.m_RodList.First().Key));
		}
		if (cat == null)
		{
			UIController.SetFishingUI(true);
			fishingPopup.Open(base.transform.position + popupOffset, _TapBaitItem, () =>
			{
				UIController.SetFishingUI(false);
			});
			_SetFieldCameraParam((int)GameCamera.Get().orthographicSize, GameCamera.Get().transform.position);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
		}
		else if (state == State.None && IsActive)
		{
			_TrackPopUp();
			fishingPopup.Open(base.transform.position + popupOffset, _TapBaitItem, () =>
			{
				if (!abortFishing)
				{
					_AttentionToCat();
				}
			}, false);
		}
		Tutorial_LetsFishing.OnTapFishPoint();
	}

	private bool _TapBaitItem(string baitName)
	{
		ItemList itemNameByName = GameController.GetItemNameByName(baitName);
		if (PlayerController.GetItemCount(itemNameByName) <= 0)
		{
			UIController.OpenCautionDialogOfEmptyBait(itemNameByName);
			return false;
		}
		Transform hitObj = bucket.transform.Find("image");
		TouchController.CreateUseItems(hitObj, itemNameByName);
		this.baitName = baitName;
		if (cat != null)
		{
			fishManager.AllFishEscape();
			fishManager.Summon(baitName);
			if (IsActive)
			{
				_AttentionToCat();
			}
			return true;
		}
		if (_SummonCat(baitName))
		{
			abortFishing = false;
			fishManager.Summon(baitName);
			return true;
		}
		return false;
	}

	public bool IsAlreadyHiting()
	{
		return targetFish != null && state != State.Cancel;
	}

	public void FishHit(Fish fish)
	{
		targetFish = fish;
		targetFish.StopMove();
		fishingFloat.Hit();
		fishingLine.SetEndPoint(fish.GetFishingLinePoint(), Vector3.zero);
		state = State.Fighting;
		fishingLine.Mode = FishingLine.MODE.Tight;
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple, 0.4f);
	}

	public void NotifyFinishStartAnimation()
	{
		finishStartAnimation = true;
	}

	private IEnumerator _WaitForFinishStartAnimation()
	{
		while (!finishStartAnimation || !floatLanding)
		{
			float x1 = fishingFloat.transform.position.x;
			float x2 = fishingRod.GetTopPointTransform().position.x;
			if (fishingLine != null && (throwLeft ^ (x1 > x2)) && Mathf.Abs(x2 - x1) > 0.5f)
			{
				fishingLine.Mode = FishingLine.MODE.Dangle2;
			}
			yield return null;
		}
	}

	private void _PreStartFishing()
	{
		fishingCat.StartFishing(_ThrowFloat);
	}

	private void _ThrowFloat()
	{
		fishingFloat.Reset(this);
		fishingFloat.Throw(fishingRod.GetTopPointTransform().position, fishingPoint, () =>
		{
			floatLanding = true;
		});
		_ActiveFishingLine();
	}

	private void _StartFishing()
	{
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.FishSplash);
		fishingFloat.CreateRipple();
		fishingLine.Mode = FishingLine.MODE.Dangle2To1;
		_LockCamera();
	}

	private void _HideDefaultUI()
	{
		FishingController.sInstance.SetDefaultUIView(false);
	}

	private void _ShowDefaultUI()
	{
		FishingController.sInstance.SetDefaultUIView(true);
	}

	private void TapFishingCollider()
	{
		if (tapAction != null)
		{
			tapAction();
		}
		else
		{
			state = State.Cancel;
		}
	}

	private void _SetFishingCollider(bool active)
	{
		if (fishingCollider != null)
		{
			fishingCollider.gameObject.SetActive(active);
		}
		if (active)
		{
			fishingCollider.CallBackClass = base.gameObject;
			fishingCollider.MethodToInvoke = "TapFishingCollider";
		}
		else if (fishingCollider != null)
		{
			fishingCollider.CallBackClass = null;
			fishingCollider.MethodToInvoke = string.Empty;
		}
	}

	private bool _IsBaitEmpty(string name)
	{
		ItemList itemNameByName = GameController.GetItemNameByName(name);
		if (PlayerController.GetItemCount(itemNameByName) <= 0)
		{
			UIController.OpenCautionDialogOfEmptyBait(itemNameByName);
			return true;
		}
		return false;
	}

	private bool _SelectBait(string baitName)
	{
		if (_IsBaitEmpty(baitName))
		{
			return false;
		}
		FishingModel.RodInfo currentRodInfo = FishingController.GetCurrentRodInfo();
		if (currentRodInfo != null && currentRodInfo.count <= 0)
		{
			UIController.OpenCautionDialogOfEmptyRod(FishingController.sInstance.m_UsingRod);
			return false;
		}
		this.baitName = baitName;
		Transform hitObj = bucket.transform.Find("image");
		TouchController.CreateUseItems(hitObj, GameController.GetItemNameByName(baitName));
		fishManager.Summon(baitName);
		return true;
	}

	private void _CloseFishingPopup()
	{
		if (baitName == null)
		{
			abortFishing = true;
		}
	}

	public IEnumerator _WaitThrowBait()
	{
		waitThrowBait = true;
		if (baitName == null)
		{
			fishingPopup.Open(base.transform.position + popupOffset, _SelectBait, _CloseFishingPopup);
			while (baitName == null && !abortFishing)
			{
				yield return null;
			}
			if (abortFishing)
			{
				fishingPopup.Close();
				yield break;
			}
		}
		waitThrowBait = false;
		ItemList baitItem = GameController.GetItemNameByName(baitName);
		bool onFinished = false;
		fishingCat.ThrowBait(() =>
		{
			_ActiveFishingRod();
			onFinished = true;
		});
		while (!onFinished)
		{
			yield return null;
		}
		_AttentionToCat();
	}

	public IEnumerator _WaitTapSea()
	{
		fishingPoint = Vector3.zero;
		waitTapSea = true;
		while (fishingPoint == Vector3.zero && !abortFishing)
		{
			yield return null;
		}
		waitTapSea = false;
		if (!abortFishing)
		{
			fishingPoint = gameFieldTransform.InverseTransformPoint(fishingPoint);
			fishingPoint.z = fishingPoint.y;
			fishingPoint = gameFieldTransform.TransformPoint(fishingPoint);
		}
	}

	private void TapSea(Vector3 touchPositionOnScreen)
	{
		if (fishingPoint == Vector3.zero)
		{
			fishingPoint = GameCamera.Get().ScreenToWorldPoint(touchPositionOnScreen);
			Tutorial_LetsFishing.OnTapSea();
		}
	}

	private void TapBook()
	{
		UIController.OpenDialog("DialogFishDictionary");
	}

	private void _ActiveFishingArea()
	{
		fishingArea.gameObject.SetActive(true);
		string animation = "FishingAreaAnimation";
		fishingArea.GetComponent<Animation>()[animation].time = 0f;
		fishingArea.GetComponent<Animation>().Play(animation);
	}

	private void _InactiveFishingArea()
	{
		fishingArea.gameObject.SetActive(false);
	}

	public void SetFishingRod()
	{
		_SetFishingRod();
		_ActiveFishingRod();
	}

	private void _SetFishingRod()
	{
		ItemList usingRod = FishingController.sInstance.m_UsingRod;
		int num = keepFishingRod.IndexOf(usingRod.ToString());
		if (num != -1)
		{
			selectRod = num;
		}
	}

	private void _UpdateKeepFishingRod()
	{
		keepFishingRod = (from pair in FishingController.sInstance.m_RodList
			where pair.Value.count > 0 && pair.Value.isBuy
			select pair.Key).ToList();
		keepFishingRod.Sort();
	}

	private void _ActiveFishingRod()
	{
		if (fishingRod != null)
		{
			UnityEngine.Object.Destroy(fishingRod.gameObject);
		}
		if (!(cat == null))
		{
			if (selectRod < 0)
			{
				cat.GetStateClass<CharacterState_Fishing2>().Rod = null;
				return;
			}
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(Resources.Load(keepFishingRod[selectRod]));
			gameObject.name = gameObject.name.Replace("(Clone)", string.Empty);
			fishingRod = gameObject.GetComponent<FishingRod>();
			fishingRod.Setup(cat);
			cat.GetStateClass<CharacterState_Fishing2>().Rod = fishingRod;
		}
	}

	private void _InactiveFishingRod()
	{
		if (fishingRod != null)
		{
			UnityEngine.Object.Destroy(fishingRod.gameObject);
			fishingRod = null;
		}
	}

	public void _TapRodBox()
	{
		Tutorial_FishingEquipRod.OnTapRodButton();
		Tutorial_FishingRepairRod.OnTapRodRepairPoint();
		FishingRodDialog.sInstance.SetDialog();
		_UpdateKeepFishingRod();
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
	}

	private void _ActiveFishingLine()
	{
		if (fishingLine != null)
		{
			UnityEngine.Object.Destroy(fishingLine.gameObject);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(linePrefab);
		fishingLine = gameObject.GetComponent<FishingLine>();
		fishingLine.SetBeginPoint(fishingRod.GetTopPointTransform(), Vector3.zero);
		fishingLine.SetEndPoint(fishingFloat.transform, Vector3.zero);
		fishingLine.Mode = FishingLine.MODE.Tight;
		fishingLine.Setup(cat);
		fishingRod.Line = fishingLine;
	}

	private void _InactiveFishingLine()
	{
		if (fishingLine != null)
		{
			UnityEngine.Object.Destroy(fishingLine.gameObject);
			fishingLine = null;
		}
	}

	private void _SetFieldCameraParam(int size, Vector3 position)
	{
		FieldCameraSize = size;
		FieldCameraPosition = position;
	}

	private void _AttentionToCat()
	{
		GameCamera.StartTrackingWithDetail(cat.transform, attentionCameraOffset, 10f, cameraSize);
	}

	private void _TrackPopUp()
	{
		GameCamera.StartTrackingWithDetail(bucket.transform, new Vector2(-0.6568f, 2.11467f), 10f, cameraSize);
	}

	private void _LockCamera()
	{
		GameCamera.StartTrackingWithDetail(fishingFloat.transform, new Vector2(4f, 1f), 10f, cameraSize);
	}

	private void _UnlockCamera()
	{
		GameCamera.StopTracking();
	}

	private void _RepositCamera()
	{
		GameCamera.MoveHighSpeed(FieldCameraPosition, FieldCameraSize);
	}

	protected void _LoadTexture()
	{
		Material[] array = usedMaterial;
		foreach (Material material in array)
		{
			TextureManager.Retain(material);
		}
	}

	protected void _UnloadTexture()
	{
		Material[] array = usedMaterial;
		foreach (Material material in array)
		{
			TextureManager.Release(material);
		}
	}

	private void _ShowReturnButton()
	{
		returnButton.SetActive(true);
		returnButton.transform.localScale = Vector3.zero;
		returnButton.GetComponent<Animation>().Play("OpenButton");
	}

	private void _HideReturnButton()
	{
		returnButton.SetActive(false);
	}

	private void _PushReturnButton()
	{
		abortFishing = true;
	}

	public static void Quit()
	{
		if (CurrentFishingPoint != null)
		{
			CurrentFishingPoint._PushReturnButton();
		}
	}

	public static bool IsEnabledQuitButton()
	{
		if (CurrentFishingPoint != null)
		{
			return CurrentFishingPoint.waitTapSea || CurrentFishingPoint.waitThrowBait;
		}
		return false;
	}

	public void RegisterWatcher(CharacterState_WatchFishing watcher)
	{
		watchers.Add(watcher);
	}

	public void UnregisterWatcher(CharacterState_WatchFishing watcher)
	{
		watchers.Remove(watcher);
	}

	private void _StartWatcherGlad(bool super)
	{
		foreach (CharacterState_WatchFishing watcher in watchers)
		{
			watcher.StartGlad(super);
		}
	}

	private void _EndWatcherGlad()
	{
		foreach (CharacterState_WatchFishing watcher in watchers)
		{
			watcher.EndGlad();
		}
	}

	private void _WatcherBreakup()
	{
		foreach (CharacterState_WatchFishing watcher in watchers)
		{
			watcher.Abort();
		}
		watchers.Clear();
	}

	public Vector3 GetPosition()
	{
		return base.transform.parent.localPosition;
	}

	private void _SetWatcher()
	{
		Vector3 position = GetPosition();
		Character[] nearFreeCat = CatController.GetNearFreeCat(position, this.watchPoint.Length);
		this.watchPoint.Shuffle();
		for (int i = 0; i < nearFreeCat.Length; i++)
		{
			CharacterState_WatchFishing.Param param = new CharacterState_WatchFishing.Param();
			WatchPoint watchPoint = this.watchPoint[i];
			param.position = watchPoint.position + position + (Vector3)(UnityEngine.Random.insideUnitCircle * WatchPointRandomRadius);
			param.route = watchPoint.route + position;
			param.direction = watchPoint.direction;
			param.fishingPoint = this;
			CatController.WatchFishing(nearFreeCat[i], param);
		}
	}

	public Vector3 GetWatchPoint()
	{
		Vector3 position = base.transform.parent.parent.position;
		if (targetFish != null)
		{
			return targetFish.transform.position - position;
		}
		if (fishingFloat != null && fishingFloat.gameObject.activeSelf)
		{
			return fishingFloat.transform.position - position;
		}
		if (cat != null)
		{
			return cat.transform.position - position;
		}
		return base.transform.position - position;
	}

	private IEnumerator _ShowBrokenInfomation()
	{
		yield return new WaitForSeconds(0.5f);
		bool isOpeningDialog = true;
		UIController.OpenFishingBrokenDialog(FishingController.sInstance.m_UsingRod, () =>
		{
			isOpeningDialog = false;
		});
		yield return null;
		while (isOpeningDialog)
		{
			yield return null;
		}
		yield return null;
	}
}
