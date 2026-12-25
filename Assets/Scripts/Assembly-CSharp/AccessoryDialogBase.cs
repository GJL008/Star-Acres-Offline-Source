using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public abstract class AccessoryDialogBase : DialogBase
{
	[Serializable]
	public class Prefabs
	{
		public GameObject AccessoryMannequin;

		public GameObject RecommendShelf;

		public GameObject HeadShelf;

		public GameObject FaceShelf;

		public GameObject BodyShelf;
	}

	[Serializable]
	public class Badges
	{
		public GameObject Recommend;

		public GameObject Head;

		public GameObject Face;

		public GameObject Body;
	}

	private const float TUTORIAL_ARROW_HEIGHT = 57.5f;

	protected static readonly int MAX_NUMBER_OF_COLUMN = 4;

	protected static readonly Vector3 SHELF_POSITION_COEFFICIENT = new Vector3(-100f, -350f, -1f);

	protected static readonly Vector3 BADGE_POSITION_OFFSET = new Vector3(-430f, 185f, -0.1f);

	protected static readonly Vector3[,] DISPLAY_POSITIONS = new Vector3[4, 4]
	{
		{
			new Vector3(0f, 0f, -1f),
			Vector3.zero,
			Vector3.zero,
			Vector3.zero
		},
		{
			new Vector3(-120f, 0f, -1f),
			new Vector3(120f, 0f, -1f),
			Vector3.zero,
			Vector3.zero
		},
		{
			new Vector3(-230f, 0f, -1f),
			new Vector3(0f, 0f, -1f),
			new Vector3(230f, 0f, -1f),
			Vector3.zero
		},
		{
			new Vector3(-285f, 0f, -1f),
			new Vector3(-95f, 0f, -1f),
			new Vector3(95f, 0f, -1f),
			new Vector3(285f, 0f, -1f)
		}
	};

	protected static readonly string HEAD_NAME_TOP = "HEADPART_";

	protected static readonly string FACE_NAME_TOP = "FACE_";

	protected static readonly string BODY_NAME_TOP = "BODYPART_";

	[SerializeField]
	protected Prefabs m_Prefabs;

	[SerializeField]
	private Transform m_ParticleTarget;

	[SerializeField]
	private Vector3 m_SmokeParticleUIPos;

	[SerializeField]
	protected GameObject m_SmokeParticleUIPrefab;

	[SerializeField]
	private Vector3 m_ColorfulStarParticleUIPos;

	[SerializeField]
	protected GameObject m_ColorfulStarParticleUIPrefab;

	[SerializeField]
	protected Animation m_FittingRoomAnime;

	[SerializeField]
	protected Badges m_Badges;

	[SerializeField]
	protected Character m_UICharacter;

	[SerializeField]
	protected CharacterAccessoryManager m_UICharacterAccessory;

	[SerializeField]
	protected UICharacterButtonReaction m_UICharacterButtonReaction;

	[SerializeField]
	protected CharacterAnimeManager m_UICharacterAnime;

	[SerializeField]
	protected TextMeshHelper m_CharacterName;

	[SerializeField]
	protected GameObject m_OKButton;

	[SerializeField]
	protected TextMeshHelper m_OKButtonText;

	protected Dictionary<string, WearAccessoryInfo> m_CachedWearingWear = new Dictionary<string, WearAccessoryInfo>();

	protected Dictionary<ItemList, WearAccessoryInfo> m_RegisteredRecommendParts = new Dictionary<ItemList, WearAccessoryInfo>();

	protected Dictionary<ItemList, WearAccessoryInfo> m_RegisteredHeadParts = new Dictionary<ItemList, WearAccessoryInfo>();

	protected Dictionary<ItemList, WearAccessoryInfo> m_RegisteredFaceParts = new Dictionary<ItemList, WearAccessoryInfo>();

	protected Dictionary<ItemList, WearAccessoryInfo> m_RegisteredBodyParts = new Dictionary<ItemList, WearAccessoryInfo>();

	protected Dictionary<int, GameObject> m_RecommendShelfs = new Dictionary<int, GameObject>();

	protected Dictionary<string, AccessoryMannequin> m_RecommendMannequins = new Dictionary<string, AccessoryMannequin>();

	protected Dictionary<int, GameObject> m_HeadShelfs = new Dictionary<int, GameObject>();

	protected Dictionary<string, AccessoryMannequin> m_HeadMannequins = new Dictionary<string, AccessoryMannequin>();

	protected Dictionary<int, GameObject> m_FaceShelfs = new Dictionary<int, GameObject>();

	protected Dictionary<string, AccessoryMannequin> m_FaceMannequins = new Dictionary<string, AccessoryMannequin>();

	protected Dictionary<int, GameObject> m_BodyShelfs = new Dictionary<int, GameObject>();

	protected Dictionary<string, AccessoryMannequin> m_BodyMannequins = new Dictionary<string, AccessoryMannequin>();

	protected Character m_GameCharacter;

	protected CharacterAccessoryManager m_GameCharacterAccessory;

	protected bool m_IsNyankoSpeeching;

	protected Action EmptyCallback = () =>
	{
	};

	public void PrintLogCached()
	{
	}

	protected override void StartOpen()
	{
		Initialize();
		if (!AccessoryNetworkHelper.IsJsonSameAsBefore() || AccessoryNetworkHelper.m_HasUpdateBuyableAccessoryList)
		{
			ReloadAssortment();
		}
		AccessoryNetworkHelper.m_HasUpdateBuyableAccessoryList = false;
		LoadRegisteredWearAccessoryInfo();
		GenerateRecommendShelfs();
		RepositRecommendBadge();
		GenerateRecommendMannequin();
		GenerateHeadShelfs();
		RepositHeadBadge();
		GenerateHeadMannequin();
		GenerateBodyShelfs();
		RepositBodyBadge();
		GenerateBodyMannequin();
		m_UICharacter.Restart();
		m_UICharacter.SetLeft();
		m_UICharacterAccessory.UnSetAccessoryAll();
		SetLimit(CalculateScrollLimit());
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(0.5f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().StopAllSE();
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_AccessoryShop_DL);
		});
		foreach (Transform item in m_ParticleTarget.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
	}

	protected override void Open()
	{
	}

	protected override void FinishOpen()
	{
	}

	protected override void Opened()
	{
		CheckTouch();
		if (!m_IsNyankoSpeeching)
		{
			UpdateReverb();
			OverLimitCheck();
		}
	}

	protected override void StartClose()
	{
		EL_Singleton<SoundManager>.GetInstance().FadeoutBGM(1f, () =>
		{
			EL_Singleton<SoundManager>.GetInstance().FadeinBGM(1f, BGMClips.BGM_Game_DL);
		});
		foreach (Transform item in m_ParticleTarget.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
	}

	protected override void Close()
	{
	}

	protected override void FinishClose()
	{
		base.gameObject.SetActive(false);
		m_UICharacterButtonReaction.m_PushCount = 0;
	}

	public override void ButtonReleased(ButtonManager iButton)
	{
		if (iButton.name == "CloseButton")
		{
			m_CachedWearingWear.Clear();
			UIController.CloseDialog(base.name);
		}
		else if (iButton.name.IndexOf(HEAD_NAME_TOP) == 0)
		{
			OnTapHeadPartMannequin(iButton.name.Replace(HEAD_NAME_TOP, string.Empty));
		}
		else if (iButton.name.IndexOf(FACE_NAME_TOP) == 0)
		{
			OnTapFacePartMannequin(iButton.name.Replace(FACE_NAME_TOP, string.Empty));
		}
		else if (iButton.name.IndexOf(BODY_NAME_TOP) == 0)
		{
			OnTapBodyPartMannequin(iButton.name.Replace(BODY_NAME_TOP, string.Empty));
		}
		else if (iButton.name == "UndressButton")
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
			m_CachedWearingWear.Clear();
			m_UICharacterAccessory.UnSetAccessoryAll();
		}
		else if (iButton.name == "CopyButton")
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.CommonTap);
			UIController.sInstance.OpenDialogAccessoryCopy(this);
			TouchController.m_TouchableFlag = true;
			base.gameObject.SetActive(false);
		}
		else if (iButton.name == "ChangeNameButton")
		{
			UIController.sInstance.OpenDialogUpdateNyankoName(m_GameCharacter, m_GameCharacterAccessory, (string name) =>
			{
				m_CharacterName.text = name;
			});
		}
	}

	public override bool IsMoneyEnable()
	{
		return true;
	}

	public override bool IsBackgroundEnable()
	{
		return false;
	}

	public void SetCharacter(Character character)
	{
		m_GameCharacter = character;
		m_GameCharacterAccessory = character.GetComponent<CharacterAccessoryManager>();
	}

	public List<Accessory> GetAccessoriesList()
	{
		return m_UICharacterAccessory.GetAccessoryList();
	}

	public void OnFinishCopy()
	{
		UIController.sInstance.CloseAccessoryCopyUI();
		TouchController.m_TouchableFlag = false;
		base.gameObject.SetActive(true);
	}

	protected float CalculateScrollLimit()
	{
		int num = 0;
		num += m_RecommendShelfs.Count;
		num += m_HeadShelfs.Count;
		num += m_FaceShelfs.Count;
		num += m_BodyShelfs.Count;
		float num2 = 0f;
		if (num == 0 || num == 1)
		{
			return 50f;
		}
		return (num - 2) * 350 + 50;
	}

	protected void Initialize()
	{
		m_CachedWearingWear.Clear();
	}

	protected abstract void ReloadAssortment();

	protected abstract void LoadRegisteredWearAccessoryInfo();

	protected virtual void GenerateRecommendShelfs()
	{
	}

	protected virtual void RepositRecommendBadge()
	{
		m_Badges.Recommend.SetActive(false);
	}

	protected virtual void GenerateRecommendMannequin()
	{
	}

	protected virtual void SetWearMannequinPrice(string name, AccessoryMannequin mannequin)
	{
		mannequin.ToHide();
	}

	protected void GenerateHeadShelfs()
	{
		List<AccessoryHeadShelfModel> enableHeadShelfItems = GetEnableHeadShelfItems(AccessoryNetworkHelper.GetHeadSpace());
		int num = Mathf.Max(1, enableHeadShelfItems.Count);
		for (int i = 0; i < num; i++)
		{
			if (m_HeadShelfs.ContainsKey(i))
			{
				Debug.Log("An element with the same key already exists. " + i);
				continue;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(m_Prefabs.HeadShelf);
			Transform transform = gameObject.transform;
			transform.name = transform.name.Replace("(Clone)", string.Empty) + i;
			transform.parent = m_ScrollObj.transform;
			Vector3 sHELF_POSITION_COEFFICIENT = SHELF_POSITION_COEFFICIENT;
			float x = sHELF_POSITION_COEFFICIENT.x;
			Vector3 sHELF_POSITION_COEFFICIENT2 = SHELF_POSITION_COEFFICIENT;
			float y = sHELF_POSITION_COEFFICIENT2.y * (float)(i + m_RecommendShelfs.Count);
			Vector3 sHELF_POSITION_COEFFICIENT3 = SHELF_POSITION_COEFFICIENT;
			transform.localPosition = new Vector3(x, y, sHELF_POSITION_COEFFICIENT3.z);
			transform.localScale = Vector3.one;
			m_HeadShelfs.Add(i, gameObject);
		}
	}

	protected void RepositHeadBadge()
	{
		Transform transform = m_Badges.Head.transform;
		transform.parent = m_HeadShelfs[0].transform;
		transform.localPosition = BADGE_POSITION_OFFSET;
		transform.localScale = Vector3.one;
	}

	protected void GenerateHeadMannequin()
	{
		List<AccessoryHeadShelfModel> enableHeadShelfItems = GetEnableHeadShelfItems(AccessoryNetworkHelper.GetHeadSpace());
		for (int i = 0; i < enableHeadShelfItems.Count; i++)
		{
			AccessoryHeadShelfModel accessoryHeadShelfModel = enableHeadShelfItems[i];
			for (int j = 0; j < accessoryHeadShelfModel.items.Count; j++)
			{
				WearAccessoryInfo wearAccessoryInfo = m_RegisteredHeadParts[(ItemList)accessoryHeadShelfModel.items[j]];
				if (m_HeadMannequins.ContainsKey(wearAccessoryInfo.name))
				{
					SetWearMannequinPrice(wearAccessoryInfo.name, m_HeadMannequins[wearAccessoryInfo.name]);
					continue;
				}
				GameObject gameObject = UnityEngine.Object.Instantiate(m_Prefabs.AccessoryMannequin);
				Transform transform = gameObject.transform;
				transform.name = HEAD_NAME_TOP + wearAccessoryInfo.name;
				transform.parent = m_HeadShelfs[i].transform;
				transform.localScale = Vector3.one;
				transform.localPosition = GetDisplayPosition(j, accessoryHeadShelfModel.items.Count);
				AccessoryMannequin m = gameObject.GetComponent<AccessoryMannequin>();
				m.NormalCharacterButton.gameObject.SetActive(true);
				m.NormalCharacterButton.gameObject.name = transform.name;
				wearAccessoryInfo.AccessoryList.ForEach((Accessory obj) =>
				{
					m.NormalCharacterAccessoryManager.SetAccessory(obj, false);
					m.SyncAccessoryAnime();
				});
				m.NormalCharacter.SetLeft();
				m.NormalCharacterButton.CallBackClass = base.gameObject;
				m.NormalCharacterButton.SetDefaultScale(new Vector3(100f, 100f, 1f));
				m.NormalCharacterAnimeManager.SyncAccessoryAnime(true);
				SetWearMannequinPrice(wearAccessoryInfo.name, m);
				SetWearMannequinSpecialPose(wearAccessoryInfo, m);
				m_HeadMannequins.Add(wearAccessoryInfo.name, m);
			}
		}
	}

	private List<AccessoryHeadShelfModel> GetEnableHeadShelfItems(List<AccessoryHeadShelfModel> baseSpace)
	{
		List<AccessoryHeadShelfModel> list = new List<AccessoryHeadShelfModel>();
		foreach (AccessoryHeadShelfModel item in baseSpace)
		{
			AccessoryHeadShelfModel accessoryHeadShelfModel = new AccessoryHeadShelfModel();
			accessoryHeadShelfModel.items = new List<int>();
			foreach (int item2 in item.items)
			{
				ItemList itemList = (ItemList)item2;
				WearAccessoryInfo wearAccessoryInfo = EL_Singleton<AccessoryManager>.GetInstance().GetWearAccessoryInfo(itemList);
				if (!(wearAccessoryInfo != null))
				{
					continue;
				}
				ItemListParam.InnerClass itemParam = GameController.GetItemParam(itemList);
				if (itemParam != null)
				{
					if (itemParam.ShopType == ShopType.ACCESSORIES_BUYABLE)
					{
						accessoryHeadShelfModel.items.Add(item2);
					}
					else if (itemParam.ShopType == ShopType.ACCESSORIES_NONBUYABLE && 0 < PlayerController.GetItemCount(itemList))
					{
						accessoryHeadShelfModel.items.Add(item2);
					}
				}
			}
			if (0 < accessoryHeadShelfModel.items.Count)
			{
				list.Add(accessoryHeadShelfModel);
			}
		}
		return list;
	}

	protected void GenerateBodyShelfs()
	{
		List<AccessoryBodyShelfModel> enableBodyShelfItems = GetEnableBodyShelfItems(AccessoryNetworkHelper.GetBodySpace());
		int num = Mathf.Max(1, enableBodyShelfItems.Count);
		for (int i = 0; i < num; i++)
		{
			if (m_BodyShelfs.ContainsKey(i))
			{
				Debug.Log("An element with the same key already exists. " + i);
				continue;
			}
			GameObject gameObject = UnityEngine.Object.Instantiate(m_Prefabs.BodyShelf);
			Transform transform = gameObject.transform;
			transform.name = transform.name.Replace("(Clone)", string.Empty) + i;
			transform.parent = m_ScrollObj.transform;
			Vector3 sHELF_POSITION_COEFFICIENT = SHELF_POSITION_COEFFICIENT;
			float x = sHELF_POSITION_COEFFICIENT.x;
			Vector3 sHELF_POSITION_COEFFICIENT2 = SHELF_POSITION_COEFFICIENT;
			float y = sHELF_POSITION_COEFFICIENT2.y * (float)(i + m_RecommendShelfs.Count + m_HeadShelfs.Count + m_FaceShelfs.Count);
			Vector3 sHELF_POSITION_COEFFICIENT3 = SHELF_POSITION_COEFFICIENT;
			transform.localPosition = new Vector3(x, y, sHELF_POSITION_COEFFICIENT3.z);
			transform.localScale = Vector3.one;
			m_BodyShelfs.Add(i, gameObject);
		}
	}

	protected void RepositBodyBadge()
	{
		Transform transform = m_Badges.Body.transform;
		transform.parent = m_BodyShelfs[0].transform;
		transform.localPosition = BADGE_POSITION_OFFSET;
		transform.localScale = Vector3.one;
	}

	protected void GenerateBodyMannequin()
	{
		List<AccessoryBodyShelfModel> enableBodyShelfItems = GetEnableBodyShelfItems(AccessoryNetworkHelper.GetBodySpace());
		for (int i = 0; i < enableBodyShelfItems.Count; i++)
		{
			AccessoryBodyShelfModel accessoryBodyShelfModel = enableBodyShelfItems[i];
			for (int j = 0; j < accessoryBodyShelfModel.items.Count; j++)
			{
				WearAccessoryInfo wearAccessoryInfo = m_RegisteredBodyParts[(ItemList)accessoryBodyShelfModel.items[j]];
				if (m_BodyMannequins.ContainsKey(wearAccessoryInfo.name))
				{
					SetWearMannequinPrice(wearAccessoryInfo.name, m_BodyMannequins[wearAccessoryInfo.name]);
					continue;
				}
				GameObject gameObject = UnityEngine.Object.Instantiate(m_Prefabs.AccessoryMannequin);
				Transform transform = gameObject.transform;
				transform.name = BODY_NAME_TOP + wearAccessoryInfo.name;
				transform.parent = m_BodyShelfs[i].transform;
				transform.localScale = Vector3.one;
				transform.localPosition = GetDisplayPosition(j, accessoryBodyShelfModel.items.Count);
				AccessoryMannequin m = gameObject.GetComponent<AccessoryMannequin>();
				m.NormalCharacterButton.gameObject.SetActive(true);
				m.NormalCharacterButton.gameObject.name = transform.name;
				wearAccessoryInfo.AccessoryList.ForEach((Accessory obj) =>
				{
					m.NormalCharacterAccessoryManager.SetAccessory(obj, false);
					m.SyncAccessoryAnime();
				});
				m.NormalCharacter.SetLeft();
				m.NormalCharacterButton.CallBackClass = base.gameObject;
				m.NormalCharacterButton.SetDefaultScale(new Vector3(100f, 100f, 1f));
				m.NormalCharacterAnimeManager.SyncAccessoryAnime(true);
				SetWearMannequinPrice(wearAccessoryInfo.name, m);
				SetWearMannequinSpecialPose(wearAccessoryInfo, m);
				m_BodyMannequins.Add(wearAccessoryInfo.name, m);
			}
		}
	}

	private List<AccessoryBodyShelfModel> GetEnableBodyShelfItems(List<AccessoryBodyShelfModel> baseSpace)
	{
		List<AccessoryBodyShelfModel> list = new List<AccessoryBodyShelfModel>();
		foreach (AccessoryBodyShelfModel item in baseSpace)
		{
			AccessoryBodyShelfModel accessoryBodyShelfModel = new AccessoryBodyShelfModel();
			accessoryBodyShelfModel.items = new List<int>();
			foreach (int item2 in item.items)
			{
				ItemList itemList = (ItemList)item2;
				WearAccessoryInfo wearAccessoryInfo = EL_Singleton<AccessoryManager>.GetInstance().GetWearAccessoryInfo(itemList);
				if (!(wearAccessoryInfo != null))
				{
					continue;
				}
				ItemListParam.InnerClass itemParam = GameController.GetItemParam(itemList);
				if (itemParam != null)
				{
					if (itemParam.ShopType == ShopType.ACCESSORIES_BUYABLE)
					{
						accessoryBodyShelfModel.items.Add(item2);
					}
					else if (itemParam.ShopType == ShopType.ACCESSORIES_NONBUYABLE && 0 < PlayerController.GetItemCount(itemList))
					{
						accessoryBodyShelfModel.items.Add(item2);
					}
				}
			}
			if (0 < accessoryBodyShelfModel.items.Count)
			{
				list.Add(accessoryBodyShelfModel);
			}
		}
		return list;
	}

	protected void OnTapHeadPartMannequin(string wearName)
	{
		OnTapMannequin(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DHead[wearName]);
	}

	protected void OnTapFacePartMannequin(string wearName)
	{
		if (EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DEye.ContainsKey(wearName))
		{
			OnTapMannequin(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DEye[wearName]);
		}
		else if (EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DMouth.ContainsKey(wearName))
		{
			OnTapMannequin(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DMouth[wearName]);
		}
	}

	protected void OnTapBodyPartMannequin(string wearName)
	{
		if (EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DBodyUp.ContainsKey(wearName))
		{
			OnTapMannequin(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DBodyUp[wearName]);
		}
		else if (EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DBodyDown.ContainsKey(wearName))
		{
			OnTapMannequin(EL_Singleton<AccessoryManager>.GetInstance().m_PartPrefabs.DBodyDown[wearName]);
		}
	}

	protected void OnTapMannequin(WearAccessoryInfo wearInfo)
	{
		StartCoroutine(_OnTapMannequin(wearInfo));
	}

	private IEnumerator _OnTapMannequin(WearAccessoryInfo wearInfo)
	{
		bool hasSet = m_CachedWearingWear.ContainsKey(wearInfo.name);
		List<WearAccessoryInfo> sameWearInfos = GetSamePart(wearInfo);
		if (hasSet)
		{
			m_CachedWearingWear.Remove(wearInfo.name);
		}
		else
		{
			foreach (WearAccessoryInfo sameWearInfo in sameWearInfos)
			{
				m_CachedWearingWear.Remove(sameWearInfo.name);
			}
			m_CachedWearingWear.Add(wearInfo.name, wearInfo);
		}
		SmokeParticleUI();
		if (m_FittingRoomAnime.IsPlaying("FittingRoom"))
		{
			m_FittingRoomAnime.Stop();
		}
		m_FittingRoomAnime.Play("FittingRoom");
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Screenshot);
		yield return new WaitForSeconds(0.5f);
		PrintLogCached();
		ColorfulStarParticleUI();
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.MeowConnectStart);
		if (hasSet)
		{
			wearInfo.AccessoryList.ForEach((Accessory gear) =>
			{
				m_UICharacterAccessory.UnsetAccessory(gear.name);
			});
		}
		else
		{
			foreach (WearAccessoryInfo w in sameWearInfos)
			{
				w.AccessoryList.ForEach((Accessory gear) =>
				{
					m_UICharacterAccessory.UnsetAccessory(gear.name);
				});
			}
			wearInfo.AccessoryList.ForEach((Accessory gear) =>
			{
				m_UICharacterAccessory.SetAccessory(gear.name, false);
			});
		}
		m_UICharacterAnime.SyncAccessoryAnime(true);
		List<WearAccessoryInfo> buyTargets = GetNotHavingWearAccessoryInfo(m_CachedWearingWear.Values.ToList());
		UpdateBuyButton(buyTargets);
		Tutorial_BuyAccessoryShop.OnTapAccessoryMannequin(wearInfo);
		yield return null;
	}

	protected void UpdateBuyButton(List<WearAccessoryInfo> buyTargets)
	{
		if (buyTargets.Count == 0)
		{
			m_OKButtonText.SetTextByKeyString("WEAR_UI_CHANGE", true, string.Empty);
		}
		else
		{
			m_OKButtonText.SetTextByKeyString("SHOP_BUY", true, string.Empty);
		}
	}

	protected List<WearAccessoryInfo> GetHavingWearAccessoryInfo(List<WearAccessoryInfo> targets)
	{
		List<WearAccessoryInfo> list = new List<WearAccessoryInfo>();
		foreach (WearAccessoryInfo target in targets)
		{
			if (0 < PlayerController.GetItemCount(target.ToItemList()))
			{
				list.Add(target);
			}
		}
		return list;
	}

	protected List<WearAccessoryInfo> GetNotHavingWearAccessoryInfo(List<WearAccessoryInfo> targets)
	{
		List<WearAccessoryInfo> list = new List<WearAccessoryInfo>();
		foreach (WearAccessoryInfo target in targets)
		{
			if (PlayerController.GetItemCount(target.ToItemList()) == 0)
			{
				list.Add(target);
			}
		}
		return list;
	}

	protected List<WearAccessoryInfo> GetSamePart(WearAccessoryInfo wearInfo)
	{
		List<WearAccessoryInfo> list = new List<WearAccessoryInfo>();
		if (AccessoryPartUtil.IsHeadContain(wearInfo.Part))
		{
			foreach (WearAccessoryInfo value in m_CachedWearingWear.Values)
			{
				if (AccessoryPartUtil.IsHeadContain(value.Part))
				{
					list.Add(value);
				}
			}
		}
		if (AccessoryPartUtil.IsEyeContain(wearInfo.Part))
		{
			foreach (WearAccessoryInfo value2 in m_CachedWearingWear.Values)
			{
				if (AccessoryPartUtil.IsEyeContain(value2.Part))
				{
					list.Add(value2);
				}
			}
		}
		if (AccessoryPartUtil.IsMouthContain(wearInfo.Part))
		{
			foreach (WearAccessoryInfo value3 in m_CachedWearingWear.Values)
			{
				if (AccessoryPartUtil.IsMouthContain(value3.Part))
				{
					list.Add(value3);
				}
			}
		}
		if (AccessoryPartUtil.IsBodyUpContain(wearInfo.Part))
		{
			foreach (WearAccessoryInfo value4 in m_CachedWearingWear.Values)
			{
				if (AccessoryPartUtil.IsBodyUpContain(value4.Part))
				{
					list.Add(value4);
				}
			}
		}
		if (AccessoryPartUtil.IsBodyDownContain(wearInfo.Part))
		{
			foreach (WearAccessoryInfo value5 in m_CachedWearingWear.Values)
			{
				if (AccessoryPartUtil.IsBodyDownContain(value5.Part))
				{
					list.Add(value5);
				}
			}
		}
		return list;
	}

	protected void SetAccessoryToGameCharacter(List<WearAccessoryInfo> accessories)
	{
		m_GameCharacterAccessory.UnSetAccessoryAll();
		foreach (WearAccessoryInfo accessory in accessories)
		{
			m_GameCharacterAccessory.SetAccessories(accessory.AccessoryList);
		}
	}

	protected void SetAccessoryFromGameCharacter()
	{
		m_UICharacterAccessory.UnSetAccessoryAll();
		m_UICharacterAccessory.SetAccessories(m_GameCharacterAccessory.GetAccessoryList(), false);
	}

	protected void SetAccessoryToGameCharacter(WearAccessoryInfo list)
	{
		if (list == null)
		{
			return;
		}
		foreach (string item in AccessoryUtil.ToGearNames(list))
		{
			m_GameCharacterAccessory.SetAccessory(item);
		}
	}

	protected void SetWearMannequinSpecialPose(WearAccessoryInfo wearAccessoryInfo, AccessoryMannequin mannequin)
	{
		if (wearAccessoryInfo.SpecialMotion == CharaAnime.None)
		{
			mannequin.DisableSpecialPose();
		}
		else
		{
			mannequin.EnableSpecialPose();
		}
	}

	protected Vector3 GetDisplayPosition(int nowCount, int maxCount)
	{
		int num = maxCount % MAX_NUMBER_OF_COLUMN;
		if (nowCount < maxCount - num)
		{
			return DISPLAY_POSITIONS[MAX_NUMBER_OF_COLUMN - 1, nowCount % MAX_NUMBER_OF_COLUMN];
		}
		return DISPLAY_POSITIONS[maxCount % MAX_NUMBER_OF_COLUMN - 1, nowCount % MAX_NUMBER_OF_COLUMN];
	}

	protected int CalculateLineCount(params List<WearAccessoryInfo>[] items)
	{
		List<WearAccessoryInfo> list = new List<WearAccessoryInfo>();
		for (int i = 0; i < items.Length; i++)
		{
			list.AddRange(items[i]);
		}
		int num = list.Count / MAX_NUMBER_OF_COLUMN;
		if (list.Count % MAX_NUMBER_OF_COLUMN != 0)
		{
			num++;
		}
		return num;
	}

	public GameObject GetMannequinForTutorial(ItemList targetItem)
	{
		if (m_HeadMannequins.ContainsKey(targetItem.ToString()))
		{
			return m_HeadMannequins[targetItem.ToString()].gameObject;
		}
		if (m_FaceMannequins.ContainsKey(targetItem.ToString()))
		{
			return m_FaceMannequins[targetItem.ToString()].gameObject;
		}
		if (m_BodyMannequins.ContainsKey(targetItem.ToString()))
		{
			return m_BodyMannequins[targetItem.ToString()].gameObject;
		}
		return null;
	}

	public Vector3 GetTutorialArrowOffset(ItemList _target)
	{
		Transform transform = GetMannequinForTutorial(_target).transform;
		Camera camera = UICamera.Get();
		float num = camera.orthographicSize - 220f;
		float num2 = -100f - camera.orthographicSize;
		Vector3 vector = transform.position - camera.transform.position;
		Vector3 vector2 = transform.position - m_ScrollObj.transform.position;
		if (vector.y + 57.5f < num2)
		{
			return new Vector3(vector2.x, num2 + 150f + (camera.transform.position - m_ScrollObj.transform.position).y, -5f);
		}
		if (vector.y + 57.5f > num)
		{
			return new Vector3(vector2.x, num + 160f + (camera.transform.position - m_ScrollObj.transform.position).y, -5f);
		}
		return vector2 + new Vector3(0f, 225f, -0.5f);
	}

	public Quaternion GetTutorialArrowQuaternion(ItemList _target)
	{
		Transform transform = GetMannequinForTutorial(_target).transform;
		Camera camera = UICamera.Get();
		float num = camera.orthographicSize - 220f;
		float num2 = -100f - camera.orthographicSize;
		Vector3 vector = transform.position - camera.transform.position;
		Vector3 vector2 = transform.position - m_ScrollObj.transform.position;
		if (vector.y + 57.5f < num2)
		{
			return Quaternion.identity;
		}
		if (vector.y + 57.5f > num)
		{
			return Quaternion.Euler(0f, 0f, 180f);
		}
		return Quaternion.identity;
	}

	private void SmokeParticleUI()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_SmokeParticleUIPrefab);
		Transform transform = gameObject.transform;
		transform.parent = m_ParticleTarget;
		transform.localScale = Vector3.one;
		transform.localPosition = m_SmokeParticleUIPos;
	}

	private void ColorfulStarParticleUI()
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(m_ColorfulStarParticleUIPrefab);
		Transform transform = gameObject.transform;
		transform.parent = m_ParticleTarget;
		transform.localScale = Vector3.one;
		transform.localPosition = m_ColorfulStarParticleUIPos;
	}

	public GameObject GetOKButton()
	{
		return m_OKButton;
	}
}
