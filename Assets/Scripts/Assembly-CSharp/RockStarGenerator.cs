using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RockStarGenerator : MonoBehaviour
{
	private enum State
	{
		NONE = 0,
		TAP = 1,
		START_GENERATE = 2,
		GENERATING = 3,
		SHOW_FAILED_DAILOG = 4
	}

	[SerializeField]
	private int m_TapLimitCount = 10;

	[SerializeField]
	private float m_ResetLimitTime = 3f;

	[SerializeField]
	private int m_Rank1Count = 3;

	[SerializeField]
	private Color m_Rank1Color;

	[SerializeField]
	private int m_Rank2Count = 5;

	[SerializeField]
	private Color m_Rank2Color;

	[SerializeField]
	private int m_Rank3Count = 10;

	[SerializeField]
	private Color m_Rank3Color;

	[SerializeField]
	private float m_GusMinSize = 0.5f;

	[SerializeField]
	private float m_GusMaxSize = 5f;

	[SerializeField]
	private float m_OpeningAnimeTime = 2f;

	[SerializeField]
	private float m_JingleWaitTime = 1f;

	[SerializeField]
	private float m_WaitFailedTime = 2f;

	[SerializeField]
	private float m_PeakPos = 20f;

	[SerializeField]
	private float m_PeakCameraPos = 10f;

	[SerializeField]
	private float m_ToPeakTime = 3f;

	[SerializeField]
	private float m_WaitPeakTime = 0.75f;

	[SerializeField]
	private float m_WaitMeteoriteTime = 0.25f;

	[SerializeField]
	private float m_ToStarTime = 2f;

	[SerializeField]
	private float m_WaitGenerateRockStar = 1f;

	[SerializeField]
	private float m_ReverberationTime = 1f;

	[SerializeField]
	private GameObject m_AnimateTarget;

	[SerializeField]
	private TextMeshHelper m_CounterHelper;

	[SerializeField]
	private TextMesh m_CounterMesh;

	[SerializeField]
	private LegacyParticleEmitter m_TapParticle;

	[SerializeField]
	private LegacyParticleEmitter m_SmokeParticle;

	[SerializeField]
	private LegacyParticleEmitter m_OuterParticle;

	[SerializeField]
	private LegacyParticleEmitter m_GusParticle;

	[SerializeField]
	private GameObject m_Camera;

	[SerializeField]
	private GameObject m_FieldCautionText;

	private Vector3 DEFAULT_GUS_PARTICLE_POS = new Vector3(-0.65f, 5f, -1f);

	private Vector3 DEFAULT_GUS_PARTICLE_POS_R = new Vector3(0.65f, 5f, -1f);

	private ObjectManager m_ObjectManager;

	private State m_State;

	private float m_DeltaTime;

	private int m_TouchCount;

	private exSprite m_Sprite;

	private void Awake()
	{
		m_ObjectManager = base.transform.GetComponent<ObjectManager>();
	}

	private void Start()
	{
		m_State = State.NONE;
		m_DeltaTime = 0f;
		m_TouchCount = 0;
		m_Sprite = GetComponent<exSprite>();
		if (m_CounterHelper == null)
		{
			m_CounterHelper = base.gameObject.transform.Find("Counter").GetComponent<TextMeshHelper>();
		}
		m_CounterHelper.gameObject.SetActive(false);
	}

	private void Update()
	{
		if (!m_ObjectManager.IsFixed())
		{
			ResetTapMode();
		}
		if (m_ObjectManager.IsReady() && m_Sprite != null)
		{
			m_Sprite.enabled = false;
		}
		switch (m_State)
		{
		case State.TAP:
			m_DeltaTime += Time.deltaTime;
			if (m_ResetLimitTime <= m_DeltaTime)
			{
				ResetTapMode();
			}
			break;
		case State.START_GENERATE:
			m_State = State.GENERATING;
			StartCoroutine(GenerateRockStar());
			break;
		}
	}

	public void OnTap()
	{
		Tutorial_HowToGoddess.OnTapGoddessStatues();
		State state = m_State;
		if (state == State.NONE || state == State.TAP)
		{
			m_State = State.TAP;
			CountUp();
		}
	}

	private IEnumerator ShowFailedDialog(string message)
	{
		CreateFieldCaution(base.transform, message, Color.black, -1, base.transform.localPosition + Vector3.up * 2f);
		yield return new WaitForSeconds(1f);
	}

	private IEnumerator ShowSuccessDialog()
	{
		bool isShowing = true;
		UIController.OpenOkDialogStartCoroutine(string.Empty, GameString.GetString("SUCCEED_GENERATE_ROCKSTAR"), () =>
		{
			isShowing = false;
		});
		while (isShowing)
		{
			yield return null;
		}
	}

	private void ResetTapMode()
	{
		m_State = State.NONE;
		m_DeltaTime = 0f;
		m_TouchCount = 0;
		m_CounterHelper.gameObject.SetActive(false);
		m_OuterParticle.emit = false;
		m_GusParticle.emit = false;
		if (m_ObjectManager.TurnFlag)
		{
			m_GusParticle.transform.localPosition = DEFAULT_GUS_PARTICLE_POS;
		}
		else
		{
			m_GusParticle.transform.localPosition = DEFAULT_GUS_PARTICLE_POS_R;
		}
		m_SmokeParticle.transform.localPosition = new Vector3(0f, 2f, -1f);
		m_Camera.transform.localPosition = new Vector3(0f, 2f, -1f);
		GameCamera.StopTracking();
	}

	private void CountUp()
	{
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.GoddessTap);
		m_DeltaTime = 0f;
		m_TouchCount++;
		float num = Mathf.Lerp(m_GusMinSize, m_GusMaxSize, (float)m_TouchCount / (float)m_TapLimitCount);
		m_GusParticle.minSize = num;
		m_GusParticle.maxSize = num;
		if (m_TouchCount == 1)
		{
			if (m_ObjectManager.TurnFlag)
			{
				m_GusParticle.transform.localPosition = DEFAULT_GUS_PARTICLE_POS;
			}
			else
			{
				m_GusParticle.transform.localPosition = DEFAULT_GUS_PARTICLE_POS_R;
			}
			m_OuterParticle.emit = true;
			m_GusParticle.emit = true;
		}
		if (m_Rank3Count <= m_TouchCount)
		{
			m_CounterMesh.characterSize = 0.375f;
			m_CounterHelper.Color = m_Rank3Color;
		}
		else if (m_Rank2Count <= m_TouchCount)
		{
			m_CounterMesh.characterSize = 0.375f;
			m_CounterHelper.Color = m_Rank2Color;
		}
		else if (m_Rank1Count <= m_TouchCount)
		{
			m_CounterMesh.characterSize = 0.2f;
			m_CounterHelper.Color = m_Rank1Color;
		}
		else
		{
			m_CounterMesh.characterSize = 0.2f;
			m_CounterHelper.Color = Color.white;
		}
		m_CounterHelper.SetText((m_TapLimitCount - m_TouchCount).ToString());
		m_CounterHelper.GetComponent<Animation>().Play("Counter");
		m_CounterHelper.gameObject.SetActive(true);
		StartCoroutine(TapParticle());
		if (m_TouchCount == m_TapLimitCount)
		{
			m_State = State.START_GENERATE;
		}
	}

	private void CreateFieldCaution(Transform hitObj, string text, Color color, int iconCount, Vector3 textPos)
	{
		foreach (Transform item in GameController.sInstance.m_GameTextBox.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		GameObject gameObject = UnityEngine.Object.Instantiate(m_FieldCautionText);
		gameObject.transform.parent = GameController.sInstance.m_GameTextBox.transform;
		gameObject.transform.position = new Vector3(textPos.x, textPos.y, hitObj.position.z + 1f);
		gameObject.GetComponent<FieldText>().SetParam(text, color, iconCount, gameObject.transform.position);
	}

	private IEnumerator TapParticle()
	{
		m_TapParticle.emit = true;
		yield return new WaitForSeconds(0.3f);
		m_TapParticle.emit = false;
	}

	private IEnumerator SmokeParticle()
	{
		m_SmokeParticle.emit = true;
		yield return new WaitForSeconds(0.3f);
		m_SmokeParticle.emit = false;
	}

	private List<int> ExtraEmptyMapID()
	{
		MapController.SetEmptyMapId();
		List<int> emptyMapId = MapController.GetEmptyMapId();
		List<int> list = new List<int>();
		list.Add(emptyMapId[UnityEngine.Random.Range(0, emptyMapId.Count)]);
		return list;
	}

	private IEnumerator GenerateRockStar()
	{
		TouchController.m_TouchableFlag = false;
		RockstarMasterModel rockstarMasterModel = null;
		string failedMessage = string.Empty;
		bool isOpeningAnimating = true;
		bool isWebRequesting = true;
		StartCoroutine(StartOpeningAnime(() =>
		{
			isOpeningAnimating = false;
			m_CounterHelper.gameObject.SetActive(false);
		}));
		WebRequest.sInstance.GetRockstarParam((RockstarMasterModel result) =>
		{
			rockstarMasterModel = result;
			GameController.sInstance.ROCKSTAR_MAX_COUNT = result.maxStarNum;
			GameController.sInstance.ROCKSTAR_RESPAWN_TIME = result.interval;
			isWebRequesting = false;
		}, () =>
		{
			failedMessage = GameString.GetString("FAILED_NETWORK_ROCKSTAR");
			isWebRequesting = false;
		});
		while (isOpeningAnimating || isWebRequesting)
		{
			yield return null;
		}
		MapController.SetEmptyMapId();
		if (GameController.IsStarRockMax())
		{
			failedMessage = GameString.GetString("FULL_ROCKSTAR");
			rockstarMasterModel = null;
		}
		else if (GameController.IsFirstStarRockExisting())
		{
			failedMessage = GameString.GetString("BREAK_FIRST_ROCKSTAR");
			rockstarMasterModel = null;
		}
		else if (MapController.GetEmptyMapId().Count == 0)
		{
			failedMessage = GameString.GetString("FIELD_FULL_ROCKSTAR");
			rockstarMasterModel = null;
		}
		if (rockstarMasterModel == null)
		{
			yield return new WaitForSeconds(m_WaitFailedTime);
			TouchController.m_TouchableFlag = true;
			yield return StartCoroutine(ShowFailedDialog(failedMessage));
			m_OuterParticle.emit = false;
			m_GusParticle.emit = false;
		}
		else
		{
			bool isFinaleAnimating = true;
			StartCoroutine(StartFinaleAnime(rockstarMasterModel, () =>
			{
				isFinaleAnimating = false;
			}));
			while (isFinaleAnimating)
			{
				yield return null;
			}
			TouchController.m_TouchableFlag = true;
		}
		ResetTapMode();
	}

	private IEnumerator StartOpeningAnime(Action onFinish)
	{
		GameCamera.StartTrackingHighSpeed(m_Camera.transform, Vector2.zero);
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Goddess10Tap);
		m_AnimateTarget.GetComponent<Animation>().Play("GodDessStatues");
		yield return new WaitForSeconds(m_OpeningAnimeTime);
		onFinish();
	}

	private IEnumerator StartFinaleAnime(RockstarMasterModel rockstarMasterModel, Action onFinish)
	{
		List<int> rockStarMapIDs = ExtraEmptyMapID();
		float deltaTime = 0f;
		float limitTime = m_ToPeakTime;
		Vector3 fromGusPos = m_GusParticle.transform.localPosition;
		Vector3 fromCameraPos = m_Camera.transform.localPosition;
		Vector3 toGusPos = m_GusParticle.transform.localPosition + Vector3.up * m_PeakPos + Vector3.back * 10f;
		Vector3 toCameraPos = m_GusParticle.transform.localPosition + Vector3.up * m_PeakCameraPos;
		Tween.EasingFunctionVector3 lerpEaseInCubic = Tween.GetEasingFunctionVector3(iTween.EaseType.easeInCubic);
		while (deltaTime < limitTime)
		{
			deltaTime += Time.deltaTime;
			m_GusParticle.transform.localPosition = lerpEaseInCubic(fromGusPos, toGusPos, deltaTime / limitTime);
			m_Camera.transform.localPosition = lerpEaseInCubic(fromCameraPos, toCameraPos, deltaTime / limitTime);
			yield return null;
		}
		m_GusParticle.emit = false;
		yield return new WaitForSeconds(m_WaitPeakTime);
		m_Camera.transform.localPosition = MapController.GetPositionByMapID(rockStarMapIDs[0]) - base.transform.localPosition;
		yield return new WaitForSeconds(m_WaitMeteoriteTime);
		m_GusParticle.transform.localPosition = GameCamera.Get().ViewportToWorldPoint(new Vector3(1f, 1f));
		m_GusParticle.emit = true;
		float deltaTime2 = 0f;
		float limitTime2 = m_ToStarTime;
		Vector3 fromGusPos2 = m_GusParticle.transform.localPosition;
		Vector3 starPos = MapController.GetPositionByMapID(rockStarMapIDs[0]);
		Vector3 cachePos = base.transform.localPosition;
		Vector3 toGusPos2 = new Vector3(starPos.x - cachePos.x, starPos.y - cachePos.y, starPos.y - 1f - cachePos.z);
		while (deltaTime2 < limitTime2)
		{
			deltaTime2 += Time.deltaTime;
			m_GusParticle.transform.localPosition = Vector3.Lerp(fromGusPos2, toGusPos2, deltaTime2 / limitTime2);
			yield return null;
		}
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.StarDrop);
		m_SmokeParticle.transform.localPosition = MapController.GetPositionByMapID(rockStarMapIDs[0]) - base.transform.localPosition;
		StartCoroutine(SmokeParticle());
		yield return new WaitForSeconds(m_WaitGenerateRockStar);
		GameController.sInstance.SetUpStarRock(rockStarMapIDs, 1, rockstarMasterModel);
		yield return new WaitForSeconds(m_ReverberationTime);
		onFinish();
	}
}
