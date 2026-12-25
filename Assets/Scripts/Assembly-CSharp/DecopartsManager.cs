using System;
using System.Collections.Generic;
using UnityEngine;

public class DecopartsManager : MonoBehaviour
{
	[Serializable]
	public class EntryGrid
	{
		[NonSerialized]
		public LinkedListNode<EntryGrid> node;

		[NonSerialized]
		public DecopartsManager manager;

		[NonSerialized]
		public int index;

		public Vector2Int offset;
	}

	public class Param
	{
		public readonly DecopartsManager manager;

		public readonly object param;

		public readonly CharacterState state;

		public Param(DecopartsManager manager_, object param_, CharacterState state_)
		{
			manager = manager_;
			param = param_;
			state = state_;
		}
	}

	public const float ENTRY_DISTANCE_LIMIT_SQR = 0.2f;

	public const float TAP_INTERVAL_TIME_SEC = 1f;

	[SerializeField]
	public int attracts = 1;

	[SerializeField]
	public int attractsWhenCall = 1;

	[SerializeField]
	public bool enableAutoAttact;

	[SerializeField]
	public float minAutoAttractInterval = 60f;

	[SerializeField]
	public float maxAutoAttractInterval = 120f;

	[SerializeField]
	public int minAutoAttracts = 1;

	[SerializeField]
	public int maxAutoAttracts = 5;

	[NonSerialized]
	[HideInInspector]
	public bool Working;

	private float autoAttractInterval = -1f;

	[SerializeField]
	public int extraUseInterval;

	[HideInInspector]
	public float m_WaitTapTimeSec;

	[SerializeField]
	private List<SoundManager.SE> m_tapSEList;

	protected ObjectManager objManager;

	protected int edgeLength;

	private int beforeMpaId = -1;

	private bool register;

	private bool? beforeTurnFlag;

	protected List<EntryGrid> entryGrids;

	private static LinkedList<EntryGrid>[] decopartsMap;

	private int gotoCount;

	private bool playingBgm;

	[SerializeField]
	protected SoundManager.SE bgm;

	[SerializeField]
	private bool bgmLoop;

	private static bool isPlayingBGMGlobal;

	static DecopartsManager()
	{
		decopartsMap = new LinkedList<EntryGrid>[1710];
		isPlayingBGMGlobal = false;
		for (int i = 0; i < decopartsMap.Length; i++)
		{
			decopartsMap[i] = new LinkedList<EntryGrid>();
		}
	}

	protected virtual void OnChangePosition()
	{
	}

	protected virtual void OnChangeTurn()
	{
	}

	public Vector3 TransformPoint(Vector3 p)
	{
		p = RevisionTurn(p);
		return p += base.transform.localPosition;
	}

	public Vector3[] TransformPoint(List<Vector3> p)
	{
		return TransformPoint(p.ToArray());
	}

	public List<Vector3> TransformPointList(List<Vector3> p)
	{
		return new List<Vector3>(TransformPoint(p.ToArray()));
	}

	public Vector3[] TransformPoint(Vector3[] p)
	{
		return Array.ConvertAll(p, TransformPoint);
	}

	public Vector3 InverseTransformPoint(Vector3 p)
	{
		p -= base.transform.localPosition;
		return RevisionTurn(p);
	}

	protected virtual Param IsUsable(Character chara)
	{
		return null;
	}

	public bool IsTurned()
	{
		return objManager != null && objManager.TurnFlag;
	}

	public bool IsReady()
	{
		if (objManager != null && objManager.IsReady())
		{
			return true;
		}
		return false;
	}

	public virtual bool UsedQueueSystem()
	{
		return false;
	}

	public Vector3 RevisionTurn(Vector3 p)
	{
		if (!IsTurned())
		{
			return p;
		}
		p.x = 0f - p.x;
		return p;
	}

	public Vector3[] RevisionTurn(Vector3[] p)
	{
		return Array.ConvertAll(p, (Vector3 v) => RevisionTurn(v));
	}

	public List<Vector3> RevisionTurn(List<Vector3> p)
	{
		List<Vector3> list = new List<Vector3>();
		foreach (Vector3 item in p)
		{
			list.Add(RevisionTurn(item));
		}
		return list;
	}

	public bool IsTapEnable()
	{
		return m_WaitTapTimeSec <= 0f;
	}

	public void ResetTapInterval()
	{
		m_WaitTapTimeSec = 1f;
	}

	public virtual bool IsPlayingAnimation()
	{
		return false;
	}

	public virtual bool IsAnimationEnable()
	{
		return true;
	}

	public virtual bool IsBusy()
	{
		return false;
	}

	public virtual bool IsAllBusy()
	{
		return false;
	}

	public virtual bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return false;
	}

	public bool IsWearingEnable()
	{
		if (DecopartsBlackList.WearingBlackList.Contains(base.transform.name))
		{
			return false;
		}
		return true;
	}

	public virtual Vector3[] GetEntryPoints()
	{
		return null;
	}

	public virtual void TapAction()
	{
		if (m_tapSEList != null && m_tapSEList.Count > 0)
		{
			int index = UnityEngine.Random.Range(0, m_tapSEList.Count);
			EL_Singleton<SoundManager>.GetInstance().Play(m_tapSEList[index]);
		}
	}

	public bool CanUsing()
	{
		Vector3[] entryPoints = GetEntryPoints();
		return entryPoints != null && entryPoints.Length > 0;
	}

	public static Param GetUsableDecoparts(Character chara)
	{
		Vector3 localPosition = chara.transform.localPosition;
		int[] adjustGrid = MapController.GetAdjustGrid(localPosition);
		if (adjustGrid.Length == 0)
		{
			return null;
		}
		List<DecopartsManager> list = new List<DecopartsManager>();
		int[] array = adjustGrid;
		foreach (int num in array)
		{
			if (num == -1)
			{
				continue;
			}
			foreach (EntryGrid item in decopartsMap[num])
			{
				if (list.IndexOf(item.manager) == -1)
				{
					list.Add(item.manager);
				}
			}
		}
		if (list.Count == 0)
		{
			return null;
		}
		list.Shuffle();
		foreach (DecopartsManager item2 in list)
		{
			if (item2.IsWearingEnable() || !chara.m_AccessoryManager.CanUnset())
			{
				Param param = item2.IsUsable(chara);
				if (param != null && item2.IsReady())
				{
					chara.LastUseDecoparts = item2;
					return param;
				}
			}
		}
		return null;
	}

	protected Param CreateParam(CharacterState state, object param)
	{
		return new Param(this, param, state);
	}

	protected virtual void SetEntryGrid()
	{
		if (entryGrids == null)
		{
			entryGrids = new List<EntryGrid>();
		}
		for (int i = 0; i < edgeLength * edgeLength; i++)
		{
			int num = i % edgeLength;
			int num2 = i / edgeLength;
			if (num == 0 || num == edgeLength - 1 || num2 == 0 || num2 == edgeLength - 1)
			{
				EntryGrid entryGrid = new EntryGrid();
				entryGrid.offset = new Vector2Int(-num, num2);
				entryGrids.Add(entryGrid);
			}
		}
	}

	public virtual bool AcceptableFromQueue()
	{
		return false;
	}

	protected virtual void Awake()
	{
		objManager = GetComponent<ObjectManager>();
		edgeLength = objManager.EdgeLength();
		SetEntryGrid();
		for (int i = 0; i < entryGrids.Count; i++)
		{
			EntryGrid entryGrid = entryGrids[i];
			entryGrid.manager = this;
			entryGrid.index = i;
			entryGrid.node = new LinkedListNode<EntryGrid>(entryGrid);
		}
		autoAttractInterval = UnityEngine.Random.Range(minAutoAttractInterval, maxAutoAttractInterval);
	}

	protected virtual void Update()
	{
		if (!objManager.IsFixed())
		{
			_UnregisterMap();
			return;
		}
		int mapId = objManager.m_MapId;
		if (mapId != beforeMpaId || !register)
		{
			_UnregisterMap();
			_RegisterMap();
			beforeMpaId = mapId;
		}
		if (register)
		{
			bool turnFlag = objManager.TurnFlag;
			if (beforeTurnFlag.HasValue && turnFlag != beforeTurnFlag)
			{
				OnChangeTurn();
			}
			beforeTurnFlag = turnFlag;
		}
		if (enableAutoAttact)
		{
			float deltaTime = Time.deltaTime;
			autoAttractInterval -= deltaTime;
			if (autoAttractInterval < 0f)
			{
				int? callCount = UnityEngine.Random.Range(minAutoAttracts, maxAutoAttracts + 1);
				CatController.GotoFreeCatToDecoparts(objManager, false, callCount);
				autoAttractInterval = UnityEngine.Random.Range(minAutoAttractInterval, maxAutoAttractInterval);
			}
		}
		if (m_WaitTapTimeSec > 0f)
		{
			float deltaTime2 = Time.deltaTime;
			m_WaitTapTimeSec -= deltaTime2;
		}
	}

	private void _RegisterMap()
	{
		if (register)
		{
			return;
		}
		register = true;
		Vector2Int coordinateByMapId = MapController.GetCoordinateByMapId(objManager.m_MapId);
		foreach (EntryGrid entryGrid in entryGrids)
		{
			Vector2Int vector2Int = coordinateByMapId + entryGrid.offset;
			if (MapController.Inside(vector2Int))
			{
				int mapId = MapController.GetMapId(vector2Int);
				decopartsMap[mapId].AddLast(entryGrid.node);
			}
		}
		OnChangePosition();
	}

	public Vector3 GetCenter()
	{
		return objManager.GetCenter() + new Vector3(0f, 0f, -objManager.EdgeLength());
	}

	private void _UnregisterMap()
	{
		if (!register)
		{
			return;
		}
		register = false;
		foreach (EntryGrid entryGrid in entryGrids)
		{
			LinkedList<EntryGrid> list = entryGrid.node.List;
			if (list != null)
			{
				list.Remove(entryGrid.node);
			}
		}
	}

	public static void ResetStaticValues()
	{
		for (int i = 0; i < decopartsMap.Length; i++)
		{
			decopartsMap[i].Clear();
		}
	}

	protected Vector3 NormalizePositionOnMap(Vector3 p)
	{
		p.z = p.y - (float)GetComponent<ObjectManager>().EdgeLength() + -0.01f;
		return p;
	}

	protected List<Vector3> NormalizePositionOnMap(List<Vector3> ps)
	{
		List<Vector3> list = new List<Vector3>();
		foreach (Vector3 p in ps)
		{
			list.Add(new Vector3(p.x, p.y, p.y - (float)GetComponent<ObjectManager>().EdgeLength() + -0.01f));
		}
		return list;
	}

	public void AquireGotoDecoparts()
	{
		gotoCount++;
	}

	public void ReleaseGotoDecoparts()
	{
		gotoCount--;
	}

	public int GetGotoDecopartsChara()
	{
		return gotoCount;
	}

	private void OnDisable()
	{
		StopBGM();
	}

	protected void PlayBGM()
	{
		SoundManager instance = EL_Singleton<SoundManager>.GetInstance();
		if (!instance.IsPlayingSE(bgm) && !isPlayingBGMGlobal && PrefsAccessor.GetUseBGM())
		{
			if (bgmLoop)
			{
				instance.PlayLoop(bgm);
			}
			else
			{
				instance.Play(bgm);
			}
			playingBgm = true;
			isPlayingBGMGlobal = true;
			GameObject currentBGM = instance.getCurrentBGM();
			if (currentBGM != null && currentBGM.GetComponent<AudioSource>().clip.name == "BGM_Game")
			{
				instance.FadeoutBGM(0.1f);
			}
		}
	}

	protected void StopBGM()
	{
		if (playingBgm)
		{
			playingBgm = false;
			isPlayingBGMGlobal = false;
			SoundManager instance = EL_Singleton<SoundManager>.GetInstance();
			GameObject currentBGM = instance.getCurrentBGM();
			if (currentBGM == null)
			{
				instance.FadeinBGM(1f, BGMClips.BGM_Game_DL);
			}
			if (instance.IsPlayingSE(bgm))
			{
				instance.StopSE(bgm);
			}
		}
	}
}
