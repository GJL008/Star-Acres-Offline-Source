using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButterflyAnimationManager : MonoBehaviour
{
	public enum AnimeState
	{
		NONE = -1,
		START = 0,
		TOUCH = 1,
		WAIT = 2,
		MOVE = 3,
		END = 4,
		WAIT_DESTROY = 5
	}

	private const float MIN_MOVE_TIME = 2f;

	private const float MAX_MOVE_TIME = 3f;

	private const int MIN_MOVE_COUNT = 5;

	private const float APPER_TIME = 2f;

	private const float MIN_HOVERING_TIME = 0f;

	private const float MAX_HOVERING_TIME = 0.2f;

	private const float TOUCH_ACTION_TIME_1 = 1f;

	private const float TOUCH_ACTION_TIME_2 = 1f;

	private const float END_TOUCH_CLEAR_TIME = 1f;

	private const float END_ANIMATE_TIME = 1.5f;

	private const float DESTROY_TIME = 5f;

	private static readonly List<int> MOVE_POINTS_INDEX = new List<int>
	{
		0, 1, 7, 3, 2, 8, 4, 5, 11, 9,
		10, 6
	};

	public int m_MapId;

	[SerializeField]
	private List<Color> m_WingColorSamples;

	[SerializeField]
	private List<Transform> m_EntryPoints;

	[SerializeField]
	private List<Transform> m_TurnPoints;

	[SerializeField]
	private Transform m_ExitEndPoint;

	[SerializeField]
	private Transform m_BaseTransform;

	[SerializeField]
	private exSprite m_BodySprite;

	[SerializeField]
	private exSprite m_WingSprite;

	[SerializeField]
	private FlowerSeed m_FlowerSeedPrefab;

	[SerializeField]
	private exSpriteAnimation m_MoveAnimation;

	[SerializeField]
	private BoxCollider m_Collider;

	private float m_DeltaTime;

	private AnimeState m_State;

	private bool m_IsTouched;

	private Color m_WingColor = Color.white;

	private int m_MinMoveCount;

	private int m_MoveCount;

	private float m_MoveTime;

	private float m_HoveringTime;

	private Bezier3 m_MoveBezier;

	private Bezier2 m_TurnToBezier;

	private Bezier2 m_TurnBackBezier;

	private Vector3 m_TurnBasePos = Vector3.zero;

	private Tween.EasingFunctionVector3 lerpEaseInQuad = Tween.GetEasingFunctionVector3(iTween.EaseType.easeInQuad);

	private Vector3 m_ExitStartPoint = Vector3.zero;

	private int m_MoveIndex;

	public AnimeState State
	{
		get
		{
			return m_State;
		}
	}

	private int GetMoveIndex()
	{
		m_MoveIndex++;
		if (m_EntryPoints.Count <= m_MoveIndex)
		{
			m_MoveIndex = 0;
		}
		return MOVE_POINTS_INDEX[m_MoveIndex];
	}

	private void Awake()
	{
		m_MoveIndex = Random.Range(0, MOVE_POINTS_INDEX.Count);
		m_BaseTransform.localPosition = m_EntryPoints[GetMoveIndex()].localPosition;
		m_WingColor = m_WingColorSamples[Random.Range(0, m_WingColorSamples.Count)];
		m_HoveringTime = Random.Range(0f, 0.2f);
		m_WingSprite.color = Color.clear;
		m_BodySprite.color = Color.clear;
		m_Collider.enabled = true;
		m_MoveCount = 0;
		m_MinMoveCount = 5;
	}

	public void SetMinMoveCount(int count)
	{
		m_MinMoveCount = count;
	}

	private void Update()
	{
		switch (m_State)
		{
		case AnimeState.START:
			StartAnimeState();
			break;
		case AnimeState.WAIT:
			WaitAnimeState();
			break;
		case AnimeState.MOVE:
			MoveAnimeState();
			break;
		case AnimeState.TOUCH:
			TouchAnimeState();
			break;
		case AnimeState.END:
			EndAnimeState();
			break;
		}
	}

	private void StartAnimeState()
	{
		m_DeltaTime += Time.deltaTime;
		m_WingSprite.color = Color.Lerp(Color.clear, m_WingColor, m_DeltaTime / 2f);
		m_BodySprite.color = Color.Lerp(Color.clear, Color.white, m_DeltaTime / 2f);
		if (2f <= m_DeltaTime)
		{
			m_DeltaTime = 0f;
			m_HoveringTime = Random.Range(0f, 0.2f);
			m_State = AnimeState.WAIT;
		}
	}

	private void WaitAnimeState()
	{
		m_DeltaTime += Time.deltaTime;
		if (m_HoveringTime <= m_DeltaTime)
		{
			m_DeltaTime = 0f;
			if (m_MinMoveCount <= m_MoveCount && Random.value < 0.1f)
			{
				m_State = AnimeState.END;
				return;
			}
			m_MoveCount++;
			m_MoveTime = Random.Range(2f, 3f);
			Vector3 localPosition = m_BaseTransform.localPosition;
			Vector3 localPosition2 = m_EntryPoints[GetMoveIndex()].localPosition;
			Vector3 localPosition3 = m_EntryPoints[GetMoveIndex()].localPosition;
			Vector3 localPosition4 = m_EntryPoints[GetMoveIndex()].localPosition;
			m_MoveBezier = new Bezier3(localPosition, localPosition2, localPosition3, localPosition4);
			m_State = AnimeState.MOVE;
		}
	}

	private void MoveAnimeState()
	{
		m_DeltaTime += Time.deltaTime;
		Vector3 localPosition = m_BaseTransform.localPosition;
		Vector3 pointAtTime = m_MoveBezier.GetPointAtTime(Mathf.Clamp(m_DeltaTime / m_MoveTime, 0f, 1f));
		if (localPosition.x < pointAtTime.x)
		{
			m_BodySprite.scale = new Vector2(Mathf.Abs(m_BodySprite.scale.x) * -1f, m_BodySprite.scale.y);
			m_WingSprite.scale = new Vector2(Mathf.Abs(m_WingSprite.scale.x) * -1f, m_WingSprite.scale.y);
		}
		else
		{
			m_BodySprite.scale = new Vector2(Mathf.Abs(m_BodySprite.scale.x), m_BodySprite.scale.y);
			m_WingSprite.scale = new Vector2(Mathf.Abs(m_WingSprite.scale.x), m_WingSprite.scale.y);
		}
		m_BaseTransform.localPosition = pointAtTime;
		if (m_MoveTime * 0.8f < m_DeltaTime)
		{
			m_DeltaTime = 0f;
			m_HoveringTime = Random.Range(0f, 0.2f);
			m_State = AnimeState.WAIT;
		}
	}

	private void TouchAnimeState()
	{
		m_DeltaTime = 0f;
		m_State = AnimeState.END;
	}

	private void EndAnimeState()
	{
		m_DeltaTime += Time.deltaTime;
		if (!m_IsTouched)
		{
			m_WingSprite.color = Color.Lerp(m_WingColor, Color.clear, m_DeltaTime / 1.5f);
			m_BodySprite.color = Color.Lerp(Color.white, Color.clear, m_DeltaTime / 1.5f);
		}
		else
		{
			m_BodySprite.scale = new Vector2(Mathf.Abs(m_BodySprite.scale.x), m_BodySprite.scale.y);
			m_WingSprite.scale = new Vector2(Mathf.Abs(m_WingSprite.scale.x), m_WingSprite.scale.y);
			m_BaseTransform.localPosition = lerpEaseInQuad(m_ExitStartPoint, m_ExitEndPoint.localPosition, m_DeltaTime / 1.5f);
		}
		if (1.5f <= m_DeltaTime)
		{
			AnimalController.sInstance.m_ButterFlyLastSpawnTime = Time.time;
			StartCoroutine(_WaitDestroy());
			m_State = AnimeState.WAIT_DESTROY;
		}
	}

	public void TouchAnimal()
	{
		if (m_IsTouched || m_State == AnimeState.TOUCH || m_State == AnimeState.END)
		{
			return;
		}
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BarnEnter2);
		m_IsTouched = true;
		if (FriendIslandController.In())
		{
			TouchController.m_TouchableFlag = false;
			WebRequest.sInstance.GetFlowerSeedItem((FlowerSeedGetItemModel result) =>
			{
				m_ExitStartPoint = m_BaseTransform.localPosition;
				m_Collider.enabled = false;
				m_DeltaTime = 0f;
				m_State = AnimeState.TOUCH;
				StartCoroutine(_DelayOpenOkDialog());
				TouchController.m_TouchableFlag = true;
			}, () =>
			{
				m_IsTouched = false;
				TouchController.m_TouchableFlag = true;
			});
		}
		else
		{
			GameController.CreateExpStar(base.gameObject);
			Pair<ItemList, int> seed = FlowerBedSettingsUtil.I.LotNormalButterfly();
			StartCoroutine(_AutoGetSeedAnimation(seed));
			FlowerBedSettingsUtil.I.SetButterflyTermCount(FlowerBedSettingsUtil.I.GetButterflyDayCount() + 1);
			m_ExitStartPoint = m_BaseTransform.localPosition;
			m_Collider.enabled = false;
			m_DeltaTime = 0f;
			m_State = AnimeState.TOUCH;
		}
	}

	private IEnumerator _WaitDestroy()
	{
		float deltatime = 0f;
		while (true)
		{
			deltatime += Time.deltaTime;
			bool hasExpStar = false;
			foreach (Transform child in base.transform)
			{
				if (child.name == "ExpStar(Clone)")
				{
					hasExpStar = true;
					break;
				}
			}
			if (5f < deltatime || !hasExpStar)
			{
				break;
			}
			yield return null;
		}
		Object.Destroy(base.gameObject);
		yield return null;
	}

	private IEnumerator _AutoGetSeedAnimation(Pair<ItemList, int> seed)
	{
		for (int index = 0; index < seed.Value; index++)
		{
			FlowerSeed obj = Object.Instantiate(m_FlowerSeedPrefab);
			obj.transform.parent = GameController.sInstance.m_FlowerSeedBox.transform;
			obj.transform.position = base.transform.position;
			obj.transform.localScale = Vector3.one;
			obj.gameObject.SetActive(true);
			obj.SetItem(seed.Key, 1);
			obj.StartToShutterAnimation(seed);
			yield return new WaitForSeconds(0.2f);
		}
	}

	private IEnumerator _DelayOpenOkDialog()
	{
		yield return new WaitForSeconds(1f);
		UIController.OpenOkDialogStartCoroutine(null, GameString.GetString("FLOWERSEED_GET_TEXT"), null);
	}
}
