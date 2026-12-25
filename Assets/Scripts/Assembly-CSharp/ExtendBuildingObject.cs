using System.Collections;
using UnityEngine;

public class ExtendBuildingObject : MonoBehaviour
{
	public enum ExtendBuildingType
	{
		NORMAL = 0,
		FISHERY = 1
	}

	[SerializeField]
	private GameObject m_GateNyan_Prefab;

	[SerializeField]
	private Vector3 m_GateNyanCreatePoint = new Vector3(-67f, -3f, -3f);

	[SerializeField]
	private Vector3 m_GateNyanDestroyPoint = new Vector3(5f, -40f, -40f);

	[SerializeField]
	private int m_GateNyanCount = 4;

	[SerializeField]
	private GameObject m_ExtendParticle_Prefab;

	[SerializeField]
	private Vector3[] m_ToCheckPoints;

	[SerializeField]
	private Vector3[] m_WorkPoints;

	[SerializeField]
	private Vector3[] m_BackCheckPoints;

	[SerializeField]
	private string m_UseRubyTextKey;

	[SerializeField]
	private int m_Price;

	[SerializeField]
	private int m_BuildTime;

	[SerializeField]
	private ExtendBuildingType m_BuildingType;

	private long m_ExtendStartTime;

	private bool m_IsExtending;

	private bool m_HasExtended;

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

	public string UseRubyTextKey
	{
		get
		{
			return m_UseRubyTextKey;
		}
	}

	public int Price
	{
		get
		{
			return m_Price;
		}
	}

	public int BuildTime
	{
		get
		{
			return m_BuildTime;
		}
	}

	public ExtendBuildingType BuildingType
	{
		get
		{
			return m_BuildingType;
		}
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
		if (!FriendIslandController.In() && m_IsExtending && GameController.GetDiffTime(m_ExtendStartTime) > GetExtendTime())
		{
			switch (base.transform.name)
			{
			case "BrokenCave":
				FinishExtendExplorerCave();
				break;
			case "BrokenFisheryHarbor":
				FinishExtendFisheryHarbor();
				break;
			default:
				FinishExtend();
				break;
			}
		}
	}

	private void OnEnable()
	{
		if (m_IsExtending && base.transform.gameObject.activeSelf)
		{
			CreateCatRoutine(true);
		}
	}

	public bool StartExtend()
	{
		PlayerController.AddMoney(-m_Price);
		PlayerController.AddDummyMoney(-m_Price);
		SendLog(m_Price);
		m_ExtendStartTime = GameController.GetNowTime();
		m_IsExtending = true;
		m_HasExtended = false;
		CreateCatRoutine(false);
		return true;
	}

	public void SetSaveData(long startTime, bool hasExtended)
	{
		m_ExtendStartTime = startTime;
		m_HasExtended = hasExtended;
		if (startTime == 0L)
		{
			m_IsExtending = false;
		}
		else
		{
			m_IsExtending = true;
		}
		if (m_IsExtending && base.transform.gameObject.activeSelf)
		{
			CreateCatRoutine(true);
		}
	}

	private void SendLog(long price)
	{
		LogController.I.SendCoinLogData(0, (int)price, "ExtendField", null);
		WebRequest.sInstance.sendUseMoneyActionLog((int)price, "ExtendField");
		Native.TrackPageView("/USECOIN/ExtendField");
	}

	private void CreateCatRoutine(bool resume)
	{
		int gateNyanCount = m_GateNyanCount;
		if (base.transform.gameObject.activeSelf)
		{
			StartCoroutine(_CreateCatRoutine(gateNyanCount, m_ToCheckPoints, m_WorkPoints, m_BackCheckPoints, resume));
		}
	}

	private IEnumerator _CreateCatRoutine(int catCount, Vector3[] toCheckPoints, Vector3[] workPoints, Vector3[] backCheckPoints, bool resume)
	{
		for (int charaId = 0; charaId < catCount; charaId++)
		{
			if (!resume)
			{
				yield return new WaitForSeconds(1f);
			}
			CharacterState_GateNyan.Param param = new CharacterState_GateNyan.Param
			{
				extendCharacterId = charaId,
				extendBuildingObject = this,
				toCheckPoints = toCheckPoints,
				workPoints = workPoints,
				lookDirection = ((charaId % 2 != 0) ? Character.DIRECTION.Right : Character.DIRECTION.Left),
				backCheckPoints = backCheckPoints,
				charaAnime = CharaAnime.Hammer
			};
			GameObject obj = Object.Instantiate(m_GateNyan_Prefab);
			Character character = obj.GetComponent<Character>();
			if (character != null)
			{
				character.transform.parent = GameController.sInstance.m_Game.transform;
				character.RandomMoveSpped = false;
				character.transform.localPosition = m_GateNyanCreatePoint;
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
					character.SetStartState(CharacterState.GateNyan, param);
				}
				else
				{
					character.Resume(CharacterState.GateNyan, param);
				}
			}
		}
	}

	public bool IsExtending()
	{
		return m_IsExtending;
	}

	public bool HasExtended()
	{
		return m_HasExtended;
	}

	public int GetExtendTime()
	{
		return m_BuildTime;
	}

	public long GetExtendStartTime()
	{
		return m_ExtendStartTime;
	}

	public int GetExtendLimit()
	{
		if (GameController.GetDiffTime(m_ExtendStartTime) < 0)
		{
			m_ExtendStartTime = GameController.GetNowTime();
		}
		return (int)(GetExtendTime() - GameController.GetDiffTime(m_ExtendStartTime));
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
		switch (base.transform.name)
		{
		case "BrokenCave":
			FinishExtendExplorerCave();
			break;
		case "BrokenFisheryHarbor":
			FinishExtendFisheryHarbor();
			break;
		default:
			FinishExtend();
			break;
		}
	}

	public void FinishExtend()
	{
		int[] array = new int[6] { 270, 271, 272, 300, 301, 302 };
		Vector3 vector = new Vector3(-7f, 5f, 6f);
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = Object.Instantiate(m_ExtendParticle_Prefab);
			gameObject.transform.position = MapController.GetPositionByMapID(array[i]) + vector;
			OneShot component = gameObject.GetComponent<OneShot>();
			if (component != null)
			{
				component.SetOneShot(1.8f);
			}
		}
		m_ExtendStartTime = 0L;
		m_IsExtending = false;
		m_HasExtended = true;
		FishingController.sInstance.UnlockFishing();
	}

	public void FinishExtendExplorerCave()
	{
		int[] array = new int[6] { 880, 881, 882, 910, 911, 912 };
		Vector3 vector = new Vector3(0f, 0f, 0f);
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = Object.Instantiate(m_ExtendParticle_Prefab);
			gameObject.transform.position = MapController.GetPositionByMapID(array[i]) + vector;
			OneShot component = gameObject.GetComponent<OneShot>();
			if (component != null)
			{
				component.SetOneShot(1.8f);
			}
		}
		m_ExtendStartTime = 0L;
		m_IsExtending = false;
		m_HasExtended = true;
		ExplorerController.sInstance.UnlockExploring();
	}

	public void FinishExtendFisheryHarbor()
	{
		int[] array = new int[6] { 270, 271, 272, 300, 301, 302 };
		Vector3 vector = new Vector3(-12f, 8.5f, 6f);
		for (int i = 0; i < array.Length; i++)
		{
			GameObject gameObject = Object.Instantiate(m_ExtendParticle_Prefab);
			gameObject.transform.position = MapController.GetPositionByMapID(array[i]) + vector;
			OneShot component = gameObject.GetComponent<OneShot>();
			if (component != null)
			{
				component.SetOneShot(1.8f);
			}
		}
		m_ExtendStartTime = 0L;
		m_IsExtending = false;
		m_HasExtended = true;
		FisheryController.sInstance.UnlockFishing(true);
	}
}
