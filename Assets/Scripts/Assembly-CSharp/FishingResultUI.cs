using System;
using System.Collections;
using UnityEngine;

public class FishingResultUI : MonoBehaviour
{
	public static FishingResultUI _sInstance;

	public exAtlas m_FishAtlas;

	public Material[] m_usedMaterial;

	public TextMeshHelper m_AccountText;

	private Fish m_targetFish;

	[SerializeField]
	public GameObject m_UIFishPrefab;

	[SerializeField]
	public GameObject m_GameFishPrefab;

	[SerializeField]
	public GameObject m_GameEventFishPrefab;

	private exSprite m_AchieveIcon_1;

	private exSprite m_AchieveIcon_2;

	private exSprite m_AchieveIcon_3;

	private Transform m_AchieveDetail_1;

	private Transform m_AchieveDetail_2;

	private Transform m_AchieveDetail_3;

	[SerializeField]
	private GameObject m_AcheivementDialog;

	[SerializeField]
	private GameObject m_EventParticle;

	private Action onFinishClose;

	public static FishingResultUI sInstance
	{
		get
		{
			if (_sInstance == null)
			{
				GameObject gameObject = GameObject.Find("UI");
				if (gameObject == null)
				{
					return null;
				}
				UnityEngine.Object obj = Resources.Load("Dialog/UIFishingResult");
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
				gameObject2.name = "UIFishingResult";
				_sInstance = gameObject2.GetComponent<FishingResultUI>();
			}
			return _sInstance;
		}
	}

	private void Awake()
	{
		m_AchieveIcon_1 = base.transform.Find("Achieve_1").GetComponent<exSprite>();
		m_AchieveIcon_2 = base.transform.Find("Achieve_2").GetComponent<exSprite>();
		m_AchieveIcon_3 = base.transform.Find("Achieve_3").GetComponent<exSprite>();
		m_AchieveDetail_1 = base.transform.Find("AchieveDetail_1");
		m_AchieveDetail_2 = base.transform.Find("AchieveDetail_2");
		m_AchieveDetail_3 = base.transform.Find("AchieveDetail_3");
	}

	private void Start()
	{
		if (m_AccountText != null)
		{
			Vector3 localPosition = m_AccountText.transform.localPosition;
			localPosition.x = 0f;
			m_AccountText.transform.localPosition = localPosition;
		}
	}

	private void Update()
	{
	}

	public void ButtonReleased(ButtonManager iButton)
	{
		switch (iButton.name)
		{
		case "CloseButton":
			CloseUI();
			break;
		}
	}

	public void SetUp(Fish targetFish, float size, Action onFinishClose)
	{
		m_targetFish = targetFish;
		FishListParam.InnerClass fishInfo = m_targetFish.m_FishInfo;
		if (this.onFinishClose != null)
		{
			this.onFinishClose();
		}
		this.onFinishClose = onFinishClose;
		_LoadTexture();
		Transform transform = base.transform.Find("PhotoContents/Photo/Fish");
		Transform transform2 = base.transform.Find("DetailContents/FishName");
		exSprite component = transform.GetComponent<exSprite>();
		component.CancelLoad();
		SpriteUtility.SetItemSprite(component, m_targetFish.m_FishInfo.Name);
		component.LoadDynamicSprite();
		string text = GameString.GetString(fishInfo.Name.ToString());
		transform2.GetComponent<TextMesh>().characterSize = ((text.Length <= 8) ? 10 : 8);
		transform2.GetComponent<TextMeshHelper>().SetText(text);
		SetRareStarStyle(targetFish);
		string text2 = GameString.GetString(fishInfo.Name.ToString() + "_TIPS");
		m_AccountText.SetText(text2);
		m_AccountText.gameObject.SetActive(false);
		base.transform.Find("RecordSizeBaseText/RecordSizeText").GetComponent<TextMeshHelper>().SetText(string.Format(GameString.GetString("Centimeter"), targetFish.m_Size));
		m_EventParticle.SetActive(false);
		if (EventController.IS_FISHING_CAMPAIGN)
		{
			base.transform.Find("RecordSizeBaseText/RecordSizeText").GetComponent<TextMeshHelper>().SetColor(new Color(1f, 0.3f, 0.3f, 1f));
			base.transform.Find("RecordSizeBaseText/RecordSizeText").GetComponent<Animation>().Play("FishingEventUIAnimation");
			m_EventParticle.SetActive(true);
		}
		else
		{
			base.transform.Find("RecordSizeBaseText/RecordSizeText").GetComponent<TextMeshHelper>().SetColor(new Color(0.56f, 0.25f, 0f, 1f));
		}
		FishingModel.FishRecord fishRecord = FishingController.GetFishRecord(fishInfo.Name);
		m_AchieveDetail_1.localEulerAngles = new Vector3(0f, 90f, 0f);
		m_AchieveDetail_1.Find("Light").gameObject.SetActive(false);
		m_AchieveDetail_2.localEulerAngles = new Vector3(0f, 90f, 0f);
		m_AchieveDetail_2.Find("Light").gameObject.SetActive(false);
		m_AchieveDetail_3.localEulerAngles = new Vector3(0f, 90f, 0f);
		m_AchieveDetail_3.Find("Light").gameObject.SetActive(false);
		m_AchieveDetail_1.Find("ClearText_us").gameObject.SetActive(false);
		m_AchieveDetail_2.Find("ClearText_us").gameObject.SetActive(false);
		m_AchieveDetail_3.Find("ClearText_us").gameObject.SetActive(false);
		m_AchieveDetail_1.Find("ClearText").gameObject.SetActive(false);
		m_AchieveDetail_1.Find("ClearText_us").gameObject.SetActive(true);
		m_AchieveDetail_1.Find("ClearText_us").gameObject.transform.localPosition = new Vector3(260f, 15f, -2f);
		m_AchieveDetail_2.Find("ClearText").gameObject.SetActive(false);
		m_AchieveDetail_2.Find("ClearText_us").gameObject.SetActive(true);
		m_AchieveDetail_2.Find("ClearText_us").gameObject.transform.localPosition = new Vector3(260f, 15f, -2f);
		m_AchieveDetail_3.Find("ClearText").gameObject.SetActive(false);
		m_AchieveDetail_3.Find("ClearText_us").gameObject.SetActive(true);
		m_AchieveDetail_3.Find("ClearText_us").gameObject.transform.localPosition = new Vector3(260f, 15f, -2f);
		m_AchieveIcon_1.transform.Find("AnimIcon").gameObject.SetActive(false);
		m_AchieveIcon_2.transform.Find("AnimIcon").gameObject.SetActive(false);
		m_AchieveIcon_3.transform.Find("AnimIcon").gameObject.SetActive(false);
		DestroyCloneParticle(m_AchieveIcon_1.transform);
		DestroyCloneParticle(m_AchieveIcon_2.transform);
		DestroyCloneParticle(m_AchieveIcon_3.transform);
		if (fishRecord != null)
		{
			int num = 1;
			if (fishRecord.achieve1_state > 0)
			{
				if (fishRecord.achieve1_state == 1)
				{
					Transform transform3 = base.transform.Find("AchieveDetail_" + num);
					TextMeshHelper component2 = transform3.Find("AchieveText").GetComponent<TextMeshHelper>();
					component2.SetText(FishingAchievement.GetAchievementText(fishInfo.Name, 1));
					transform3.GetComponent<Animation>().Play(transform3.name);
					SetAchieveView(m_AchieveIcon_1, false);
					StartCoroutine(SetAchieveIcon(transform3.GetComponent<Animation>(), m_AchieveIcon_1.transform));
					num++;
					fishRecord.achieve1_state = 2;
				}
				else
				{
					SetAchieveView(m_AchieveIcon_1, true);
				}
			}
			else
			{
				SetAchieveView(m_AchieveIcon_1, false);
			}
			if (fishRecord.achieve2_state > 0)
			{
				if (fishRecord.achieve2_state == 1)
				{
					Transform transform4 = base.transform.Find("AchieveDetail_" + num);
					TextMeshHelper component3 = transform4.Find("AchieveText").GetComponent<TextMeshHelper>();
					component3.SetText(FishingAchievement.GetAchievementText(fishInfo.Name, 2));
					transform4.GetComponent<Animation>().Play(transform4.name);
					SetAchieveView(m_AchieveIcon_2, false);
					StartCoroutine(SetAchieveIcon(transform4.GetComponent<Animation>(), m_AchieveIcon_2.transform));
					num++;
					fishRecord.achieve2_state = 2;
				}
				else
				{
					SetAchieveView(m_AchieveIcon_2, true);
				}
			}
			else
			{
				SetAchieveView(m_AchieveIcon_2, false);
			}
			if (fishRecord.achieve3_state > 0)
			{
				if (fishRecord.achieve3_state == 1)
				{
					Transform transform5 = base.transform.Find("AchieveDetail_" + num);
					TextMeshHelper component4 = transform5.Find("AchieveText").GetComponent<TextMeshHelper>();
					component4.SetText(FishingAchievement.GetAchievementText(fishInfo.Name, 3));
					transform5.GetComponent<Animation>().Play(transform5.name);
					SetAchieveView(m_AchieveIcon_3, false);
					StartCoroutine(SetAchieveIcon(transform5.GetComponent<Animation>(), m_AchieveIcon_3.transform));
					fishRecord.achieve3_state = 2;
				}
				else
				{
					SetAchieveView(m_AchieveIcon_3, true);
				}
			}
			else
			{
				SetAchieveView(m_AchieveIcon_3, false);
			}
			FishDictionaryObject.Check();
			FishingController.SetFishRecord(fishRecord, fishInfo.Name);
			base.transform.Find("PhotoContents/New").gameObject.SetActive(fishRecord.count == 1);
			base.transform.Find("PhotoContents/Get").gameObject.SetActive(fishRecord.count != 1);
		}
		StartCoroutine(ShakeDialog());
		StartCoroutine(PlaySound(GetComponent<Animation>()));
	}

	private void SetRareStarStyle(Fish targetFish)
	{
		Transform transform = base.transform.Find("DetailContents/Stars");
		Transform transform2 = base.transform.Find("DetailContents");
		Transform transform3 = base.transform.Find("Bg");
		Transform transform4 = base.transform.Find("RareLight");
		int num = (int)(transform.childCount - targetFish.m_FishInfo.Rare);
		string text = "rare_star_1";
		float minEmission = 0f;
		float maxEmission = 0f;
		if (num < 3)
		{
			transform3.GetComponent<exSpriteBorder>().color = Color.white;
			transform2.GetComponent<Animation>().Play("ResultDetailContents_low");
		}
		else if (num < 5)
		{
			text = "rare_star_2";
			transform3.GetComponent<exSpriteBorder>().color = Color.white;
			minEmission = 20f;
			maxEmission = 50f;
			transform2.GetComponent<Animation>().Play("ResultDetailContents_mid");
		}
		else
		{
			text = "rare_star_3";
			minEmission = 100f;
			maxEmission = 200f;
			transform3.GetComponent<exSpriteBorder>().color = Color.yellow;
			transform2.GetComponent<Animation>().Play("ResultDetailContents_high");
		}
		foreach (Transform item in transform)
		{
			int num2 = int.Parse(item.name.Replace("star_", string.Empty));
			exSprite component = item.GetComponent<exSprite>();
			component.SetSprite(component.atlas, component.atlas.GetIndexByName(text));
			component.color = ((num2 >= num) ? new Color(0.35f, 0.22f, 0.05f, 1f) : Color.white);
		}
		if (num > 2)
		{
			transform4.GetComponent<LegacyParticleEmitter>().minEmission = minEmission;
			transform4.GetComponent<LegacyParticleEmitter>().maxEmission = maxEmission;
			transform4.gameObject.SetActive(true);
		}
		else
		{
			transform4.gameObject.SetActive(false);
		}
	}

	private IEnumerator ShakeDialog()
	{
		yield return new WaitForSeconds(1f);
		m_AccountText.gameObject.SetActive(true);
		GameObject UIFish = UnityEngine.Object.Instantiate(m_UIFishPrefab);
		Vector3 screenPos = GameController.sInstance.m_MainCamera.WorldToScreenPoint(m_targetFish.transform.position);
		UIFish.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0f));
		UIFish.transform.localPosition = new Vector3(UIFish.transform.localPosition.x, UIFish.transform.localPosition.y, -6f);
		Transform parent = GameObject.Find("UI").transform.Find("UIFishingFight/FishingExp/FishIcon");
		UIFish.SetParent(parent);
		UIFish.GetComponent<UIExpFishingAnimation>().SetFish(m_targetFish);
		if (EventController.IS_FISHING_CAMPAIGN)
		{
			if (TutorialController.IsTutorialEnd("LetsFishing") && FishingController.GetFishingEventModel().length == 0f)
			{
				Transform tra = FishingController.GetSignBoard();
				if (tra != null)
				{
					SignboardController sign = tra.GetComponent<SignboardController>();
					if (sign != null)
					{
						sign.SetEnabledAllChildren();
						sign.SetEnabledParticle(false);
					}
					else
					{
						Debug.Log("sign is Null");
					}
				}
				else
				{
					Debug.Log("FishingController.GetSignBoard is Null");
				}
			}
			FishingController.AddEventLength(m_targetFish.m_Size);
			FishingController.AddEventCount();
			FishingModel.Event model = FishingController.GetFishingEventModel();
			if (FishingController.isReachToAchievement((int)(model.length - m_targetFish.m_Size), (int)model.length))
			{
				Debug.Log("Open");
				m_AcheivementDialog.SetActive(true);
				SignboardController.sInstance.SetEnableAchievementObject(true);
			}
			GameObject GameEventFish = UnityEngine.Object.Instantiate(m_GameEventFishPrefab);
			Transform text = base.transform.Find("RecordSizeBaseText/RecordSizeText");
			GameEventFish.SetParent(text);
			GameEventFish.transform.localPosition = new Vector3(0f, 0f, -1f);
			Transform signBoard = GameObject.Find("Game").transform.Find("FishingPointLocater/FishingPoint/Signboard");
			Vector3 textScreenPoint = UIController.sInstance.m_UICamera.WorldToViewportPoint(text.position);
			Vector3 signBoardScreenPoint = GameController.sInstance.m_MainCamera.WorldToViewportPoint(signBoard.position);
			Vector3 signBoardWorldPoint = UIController.sInstance.m_UICamera.ViewportToWorldPoint(signBoardScreenPoint);
			GameEventFish.GetComponent<EventExpFishingAnimation>().SetGoalPosition(signBoardWorldPoint, signBoard);
		}
		else
		{
			SignboardController.sInstance.SetEnabledAllChildren(false);
		}
		iTween.ShakePosition(base.gameObject, iTween.Hash("amount", new Vector3(50f, 50f, 0f), "time", 0.3f));
	}

	private IEnumerator PlaySound(Animation anim)
	{
		while (anim.isPlaying)
		{
			yield return null;
		}
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.FishJan);
	}

	private void SetAchieveView(exSprite targetSprite, bool view)
	{
		int indexByName = targetSprite.atlas.GetIndexByName((!view) ? "achieve_off" : "achieve_on");
		targetSprite.SetSprite(targetSprite.atlas, indexByName);
	}

	private IEnumerator SetAchieveIcon(Animation anim, Transform achieveIcon)
	{
		while (anim.isPlaying)
		{
			yield return null;
		}
		achieveIcon.GetComponent<Animation>().Play("AchieveIconGetAnim");
	}

	public void CloseUI()
	{
		if (!GetComponent<Animation>().isPlaying && base.gameObject.activeSelf)
		{
			m_AcheivementDialog.SetActive(false);
			base.gameObject.SetActive(false);
			_UnloadTexture();
			CreateUIFish();
			if (onFinishClose != null)
			{
				Action action = onFinishClose;
				onFinishClose = null;
				action();
			}
		}
	}

	private void CreateUIFish()
	{
		if (m_targetFish != null)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(m_targetFish.transform.Find("UIGetItem").gameObject);
			gameObject.SetActive(true);
			gameObject.transform.parent = GameObject.Find("UI").transform.Find("ShutterEntryPoint");
			gameObject.layer = LayerMask.NameToLayer("Nyanko UI");
			Vector3 vector = GameController.sInstance.m_MainCamera.WorldToScreenPoint(m_targetFish.transform.position);
			gameObject.transform.position = UIController.sInstance.m_UICamera.ScreenToWorldPoint(new Vector3(vector.x, vector.y, 0f));
			gameObject.transform.localPosition += new Vector3(0f, 0f, 1f);
			gameObject.AddComponent<UIGetItemAnimation>();
			gameObject.GetComponent<UIGetItemAnimation>().SetItemSprite(m_targetFish.GetItemList());
		}
	}

	private void DestroyCloneParticle(Transform target)
	{
		foreach (Transform item in target)
		{
			LegacyParticleEmitter component = item.GetComponent<LegacyParticleEmitter>();
			if (component != null && item.name == "CloneParticle")
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
	}

	protected void _LoadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Retain(material);
		}
	}

	protected void _UnloadTexture()
	{
		Material[] usedMaterial = m_usedMaterial;
		foreach (Material material in usedMaterial)
		{
			TextureManager.Release(material);
		}
	}
}
