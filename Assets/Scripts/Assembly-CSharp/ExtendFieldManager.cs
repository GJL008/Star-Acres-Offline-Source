using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ExtendFieldManager : MonoBehaviour
{
	private const int EXTEND_MAX_ID = 35;

	private const int EXTEND_MAX_NUM = 5;

	private const int BUSH_LEFT_LINE_NUM = 5;

	private const int BUSH_RIGHT_LINE_NUM = 4;

	private const int HEIGHT_RIVER_LAND = 3;

	private const int HEIGHT_1ST_LAND = 12;

	private const int HEIGHT_2ND_LAND = 15;

	private const int HEIGHT_3RD_LAND = 24;

	private const int BRIDGE_INDEX = 20;

	private const int STAIRCASE_INDEX = 21;

	private int[] m_PriceList = new int[35]
	{
		1000, 10000, 50000, 200000, 400000, 5000, 30000, 100000, 300000, 500000,
		600000, 800000, 1000000, 2000000, 3000000, 700000, 900000, 1500000, 2500000, 3000000,
		500000, 3000000, 1, 1, 1, 1000000, 2000000, 3000000, 4000000, 5000000,
		1500000, 2500000, 3500000, 4500000, 1
	};

	private long[] m_TimeList = new long[35]
	{
		60L, 600L, 3600L, 21600L, 64800L, 120L, 1800L, 10800L, 43200L, 86400L,
		93600L, 108000L, 122400L, 136800L, 151200L, 100800L, 115200L, 129600L, 144000L, 158400L,
		86400L, 151200L, 60L, 60L, 60L, 122400L, 136800L, 151200L, 165600L, 180000L,
		129600L, 144000L, 158400L, 172800L, 187200L
	};

	private int[] m_LevelList = new int[35]
	{
		10, 10, 10, 10, 10, 10, 10, 10, 10, 10,
		30, 30, 30, 30, 30, 30, 30, 30, 30, 30,
		20, 40, 999, 999, 999, 40, 40, 40, 40, 40,
		40, 40, 40, 40, 40
	};

	private int[] m_WalkStartPointList = new int[35]
	{
		8, 6, 4, 2, 0, 21, 23, 25, 27, 29,
		398, 396, 394, 392, 390, 411, 413, 415, 417, 419,
		3350, 3350, 3350, 3350, 3350, 938, 936, 934, 932, 930,
		951, 953, 955, 957, 959
	};

	private int[] m_BridgeMapId = new int[6] { 374, 375, 404, 405, 434, 435 };

	private Color[] m_CatColor = new Color[17]
	{
		new Color(1f, 0.91f, 0f, 1f),
		new Color(1f, 0.54f, 0.99f, 1f),
		new Color(0f, 0.78f, 1f, 1f),
		new Color(0.62f, 0.53f, 0.3f, 1f),
		new Color(0.9f, 0.82f, 0.24f, 1f),
		new Color(0.96f, 0.83f, 0.47f, 1f),
		new Color(1f, 0.51f, 0.73f, 1f),
		new Color(1f, 0.68f, 0.09f, 1f),
		new Color(0.84f, 1f, 0f, 1f),
		new Color(0.73f, 0.91f, 1f, 1f),
		new Color(0.69f, 0.63f, 0.95f, 1f),
		new Color(1f, 0.68f, 0.8f, 1f),
		new Color(0.95f, 1f, 0.09f, 1f),
		new Color(0.99f, 0.76f, 0.87f, 1f),
		new Color(0.71f, 0.93f, 1f, 1f),
		new Color(0.66f, 0.46f, 0.94f, 1f),
		new Color(1f, 0.92f, 0f, 1f)
	};

	private static int[] m_CliffTopExtendID = new int[10] { 21, 25, 26, 27, 28, 29, 30, 31, 32, 33 };

	public static List<int> m_ExtendedFieldIds = new List<int>();

	public static readonly Vector3 m_ExtendCharaCreatePoint = new Vector3(5f, -40f, -40f);

	public static readonly Vector3 m_BridgeCharaCreatePoint = new Vector3(30f, -16f, -16f);

	public static readonly Vector3 m_StaircaseCharaCreatePoint = new Vector3(64f, 1f, 1f);

	public int m_CreateCount;

	public int m_SignboardId;

	public bool m_IsExtending;

	public Transform m_TurnPoint;

	public GameObject m_ExtendCharacter;

	public GameObject m_ExtendParticle;

	public GameObject m_BrokenBridge;

	public GameObject m_CompleteBridge;

	private long m_ExtendStartTime;

	private Vector3 m_ThisDefaultPosition;

	public int m_CliffTopCount;

	private void Awake()
	{
		m_ThisDefaultPosition = base.transform.localPosition;
	}

	private void Start()
	{
		if (m_ExtendStartTime != 0L)
		{
			m_IsExtending = true;
		}
	}

	private void Update()
	{
		if (!FriendIslandController.In() && m_IsExtending)
		{
			LoopExtend();
		}
	}

	public void SetExtendParam()
	{
		if (GetNextExtendId() >= 0)
		{
			UIController.OpenExtendFieldDialog(this);
		}
		else
		{
			Debug.Log("allOpen");
		}
	}

	public bool HasAllExtended()
	{
		bool result = true;
		for (int i = 0; i < 5; i++)
		{
			if (!m_ExtendedFieldIds.Contains(m_SignboardId * 5 + i))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	public long GetExtendStartTime()
	{
		return m_ExtendStartTime;
	}

	public void SetExtendStartTime(long val)
	{
		m_ExtendStartTime = val;
		m_IsExtending = val != 0;
		if (m_IsExtending)
		{
			StartGatenyanRoutine(true);
		}
	}

	public int GetPrice()
	{
		return m_PriceList[GetNextExtendId()];
	}

	public long GetExtendTime()
	{
		return m_TimeList[GetNextExtendId()];
	}

	public int GetExtendLimit()
	{
		if (GameController.GetDiffTime(m_ExtendStartTime) < 0)
		{
			m_ExtendStartTime = GameController.GetNowTime();
		}
		return (int)(GetExtendTime() - GameController.GetDiffTime(m_ExtendStartTime));
	}

	public int GetUnlockLevel()
	{
		if (IsBridge())
		{
			return m_LevelList[20];
		}
		if (IsStaircase())
		{
			return m_LevelList[21];
		}
		return m_LevelList[GetNextExtendId()];
	}

	public List<int> GetGatenyanWalkPointList()
	{
		List<int> list = new List<int>();
		for (int i = 1; i <= GetLandHeight(); i++)
		{
			list.Add(m_WalkStartPointList[GetNextExtendId()] + i * 30);
		}
		return list;
	}

	private int GetLandHeight()
	{
		switch (m_SignboardId)
		{
		case 0:
		case 1:
			return 12;
		case 2:
		case 3:
			return 15;
		case 5:
		case 6:
			return 24;
		default:
			return 0;
		}
	}

	public int GetNextExtendId()
	{
		int result = m_SignboardId * 5;
		foreach (int extendedFieldId in m_ExtendedFieldIds)
		{
			if (m_SignboardId == extendedFieldId / 5)
			{
				result = extendedFieldId + 1;
			}
		}
		return result;
	}

	public bool HasOpenedBridge()
	{
		return HasExtended(20);
	}

	public bool HasOpenedStaircase()
	{
		return HasExtended(21);
	}

	public static bool IsExtendNum(int num)
	{
		return m_ExtendedFieldIds.Any((int c) => c == num);
	}

	public static int GetExtendedCliffTop()
	{
		return m_ExtendedFieldIds.Intersect(m_CliffTopExtendID).Count();
	}

	public bool StartExtend()
	{
		if (PlayerController.GetMoney() < GetPrice())
		{
			Dictionary<string, int> dictionary = new Dictionary<string, int>();
			dictionary.Add("LostMoney", GetPrice() - PlayerController.GetMoney());
			Dictionary<string, int> data = dictionary;
			UIController.OpenCautionDialog(CautionDialog.CautionType.SHORTAGE_MONEY, data);
			return false;
		}
		if (PlayerController.AddMoney(-GetPrice()))
		{
			PlayerController.AddDummyMoney(-GetPrice());
			if (GetPrice() != 0)
			{
				WebRequest.sInstance.sendUseMoneyActionLog(GetPrice(), "ExtendField");
			}
			m_ExtendStartTime = GameController.GetNowTime();
			m_IsExtending = true;
			StartGatenyanRoutine(false);
			return true;
		}
		return false;
	}

	private int GetGatenyanCount()
	{
		if (m_SignboardId == 4)
		{
			return 4;
		}
		return GetGatenyanWalkPointList().Count / 2;
	}

	private Vector3 _GetBeginPosition(int charaIndex)
	{
		if (IsBridge() && 2 <= charaIndex)
		{
			return m_BridgeCharaCreatePoint;
		}
		if (IsStaircase() && 2 <= charaIndex)
		{
			return m_StaircaseCharaCreatePoint;
		}
		return m_ExtendCharaCreatePoint;
	}

	private void StartGatenyanRoutine(bool resume)
	{
		List<int> gatenyanWalkPointList = GetGatenyanWalkPointList();
		Vector3 turnPosition = ((!(m_TurnPoint != null)) ? Vector3.zero : m_TurnPoint.position);
		StartCoroutine(_GatenyanRoutine(GetGatenyanCount(), GetNextExtendId(), m_SignboardId, turnPosition, gatenyanWalkPointList, resume));
	}

	private IEnumerator _GatenyanRoutine(int catCount, int fieldId, int signboardId, Vector3 turnPosition, List<int> walkPointList, bool resume)
	{
		for (int charaId = 0; charaId < catCount; charaId++)
		{
			if (!resume)
			{
				yield return new WaitForSeconds(1f);
			}
			Vector3 pos = _GetBeginPosition(charaId);
			CharacterState_ExtendCat.Param param = new CharacterState_ExtendCat.Param
			{
				extendFieldManager = this,
				fieldId = fieldId,
				signboardId = signboardId,
				extendCharacterId = charaId,
				walkPointList = walkPointList,
				turnPoint = turnPosition
			};
			GameObject ins = Object.Instantiate(m_ExtendCharacter);
			Character character = ins.GetComponent<Character>();
			if (character != null)
			{
				character.transform.parent = GameController.sInstance.m_Game.transform;
				character.RandomMoveSpped = false;
				character.transform.localPosition = pos;
				exSprite sprite = character.GetComponent<exSprite>();
				if (sprite != null)
				{
					int random = Random.Range(0, m_CatColor.Length);
					Transform catTransform = character.GetComponent<Transform>();
					sprite.color = m_CatColor[random];
					catTransform.Find("FoodHand").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("LegMask").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("HandMask").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("HeadBack").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("Head").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("Body").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("Tail").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("LegBackRight").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("LegBackLeft").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("LegFrontRight").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("LegFrontLeft").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("HandBackRight").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("HandBackLeft").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("HandFrontRight").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("HandFrontLeft").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("DestroyHandRight").GetComponent<exSprite>().color = m_CatColor[random];
					catTransform.Find("DestroyHandLeft").GetComponent<exSprite>().color = m_CatColor[random];
				}
				if (!resume)
				{
					character.SetStartState(CharacterState.ExtendCat, param);
				}
				else
				{
					character.Resume(CharacterState.ExtendCat, param);
				}
			}
		}
	}

	public bool IsBridge()
	{
		return m_SignboardId == 4 && base.name == "BrokenBridgeBase";
	}

	public bool IsStaircase()
	{
		return m_SignboardId == 4 && base.name == "BrokenStaircaseBase";
	}

	public int GetDiffTime()
	{
		if (m_IsExtending)
		{
			return (int)(GetExtendTime() - GameController.GetDiffTime(m_ExtendStartTime));
		}
		return -1;
	}

	public void SkipTime()
	{
		FinishExtend();
	}

	public void SendSkipTimeActionLog(bool isSkipAll, string useRuby)
	{
		int count = 1;
		int nextExtendId = GetNextExtendId();
		WebRequest.sInstance.sendSkiptimeActionLog(UseRubyType.skiptime_extendfield.ToString(), nextExtendId.ToString(), string.Empty, count, useRuby);
	}

	private void LoopExtend()
	{
		if (GameController.GetDiffTime(m_ExtendStartTime) > GetExtendTime())
		{
			FinishExtend();
		}
	}

	public void FinishExtend()
	{
		ShowFinishParticle();
		m_ExtendedFieldIds.Add(GetNextExtendId());
		AchievementController.sInstance.Overwrite("EXTEND_ISLAND_GROUND", m_ExtendedFieldIds.Count);
		AchievementController.sInstance.Overwrite("EXTEND_CLIFF_TOP", GetExtendedCliffTop());
		ResetExtendField();
		m_ExtendStartTime = 0L;
		m_IsExtending = false;
		m_CreateCount = 0;
		BoxCollider component = base.transform.transform.parent.GetComponent<BoxCollider>();
		if (component != null)
		{
			component.enabled = m_IsExtending;
		}
	}

	private void ShowFinishParticle()
	{
		if (IsBridge() || IsStaircase())
		{
			for (int i = 0; i < m_BridgeMapId.Length; i++)
			{
				GameObject gameObject = Object.Instantiate(m_ExtendParticle);
				gameObject.transform.position = MapController.GetPositionByMapID(m_BridgeMapId[i]);
				OneShot component = gameObject.GetComponent<OneShot>();
				if (component != null)
				{
					component.SetOneShot(1.8f);
				}
			}
			return;
		}
		for (int j = 0; j < GetGatenyanWalkPointList().Count; j++)
		{
			GameObject gameObject2 = Object.Instantiate(m_ExtendParticle);
			gameObject2.transform.position = MapController.GetPositionByMapID(GetGatenyanWalkPointList()[j]);
			OneShot component2 = gameObject2.GetComponent<OneShot>();
			if (component2 != null)
			{
				component2.SetOneShot(1.8f);
			}
		}
	}

	public void ResetExtendField()
	{
		int num = ((m_SignboardId != 0) ? (GetNextExtendId() % (m_SignboardId * 5)) : GetNextExtendId());
		Debug.Log("[" + m_SignboardId + "] ResetExtendField:" + num);
		switch (m_SignboardId)
		{
		case 0:
			MapController.OpenArea0(num);
			break;
		case 1:
			MapController.OpenArea1(num);
			break;
		case 2:
			MapController.OpenArea2(num);
			break;
		case 3:
			MapController.OpenArea3(num);
			break;
		case 4:
			switch (num)
			{
			case 1:
				MapController.OpenArea4();
				break;
			case 2:
				MapController.OpenArea4();
				MapController.OpenArea5();
				break;
			}
			break;
		case 5:
			MapController.OpenArea9(num);
			break;
		case 6:
			MapController.OpenArea10(num);
			break;
		}
		SetVisibleBush();
		SetVisibleKanban();
	}

	public bool HasExtended(int fieldId)
	{
		return m_ExtendedFieldIds.Contains(fieldId);
	}

	private void SetVisibleBush()
	{
		List<Transform> list = new List<Transform>();
		foreach (Transform item in GameController.sInstance.m_BushBox.transform)
		{
			list.Add(item);
		}
		int i;
		for (i = 0; i <= 35; i++)
		{
			IEnumerable<GameObject> enumerable = from c in list
				where c.name == "BushList" + i
				select c.gameObject;
			foreach (GameObject item2 in enumerable)
			{
				if (!HasExtended(i))
				{
					item2.SetActive(true);
					if (item2.transform.name == "BushList" + GetNextExtendId())
					{
						SetBushWhiteColor(item2.transform);
					}
				}
				else
				{
					Object.Destroy(item2);
				}
			}
		}
	}

	private void SetVisibleKanban()
	{
		if (IsBridge())
		{
			bool flag = GetNextExtendId() > 20;
			MapController.sInstance.m_BrokenBridge.gameObject.SetActive(!flag);
			MapController.sInstance.m_CompleteBridge.gameObject.SetActive(flag);
			return;
		}
		if (IsStaircase())
		{
			bool flag2 = GetNextExtendId() > 21;
			MapController.sInstance.m_BrokenStaircase.gameObject.SetActive(!flag2);
			MapController.sInstance.m_CompleteStaircase.gameObject.SetActive(flag2);
			return;
		}
		int bushLineNum = ((m_SignboardId != 0 && m_SignboardId != 2 && m_SignboardId != 5) ? 4 : 5);
		int num = m_ExtendedFieldIds.Count((int c) => c >= m_SignboardId * 5 && c < m_SignboardId * 5 + bushLineNum);
		if (m_SignboardId == 0 || m_SignboardId == 2 || m_SignboardId == 5)
		{
			base.transform.localPosition = m_ThisDefaultPosition + new Vector3((float)num * -4f, (float)num * 2f, (float)num * 2f);
		}
		else if (m_SignboardId == 1 || m_SignboardId == 3 || m_SignboardId == 6)
		{
			base.transform.localPosition = m_ThisDefaultPosition + new Vector3((float)num * 4f, (float)num * -2f, (float)num * -2f);
		}
		base.gameObject.SetActive(num < bushLineNum);
	}

	private void SetBushWhiteColor(Transform obj)
	{
		foreach (Transform item in obj)
		{
			exSprite component = item.GetComponent<exSprite>();
			if (component != null)
			{
				component.color = Color.white;
			}
			SetBushWhiteColor(item);
		}
	}
}
