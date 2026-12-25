using UnityEngine;

public class Ryotei : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3[] threthouldPoints;

		public Vector3 sitPoint;

		public float sitTime;

		public int useMask;

		public float minActionTime;

		public float maxActionTime;

		public ProcessingFacilityManager facility;

		public int index;
	}

	private const int FRONT_NUMBER = 0;

	private const int BACK_NUMBER = 1;

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private Vector3[] threshouldPointsFront;

	[SerializeField]
	private Vector3[] threshouldPointsBack;

	[SerializeField]
	private Vector3 sitPointFront;

	[SerializeField]
	private Vector3 sitPointBack;

	private int sits;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Ryotei;

	[SerializeField]
	private float sitTime = 0.8f;

	[SerializeField]
	private float sideSitTime = 0.8f;

	[SerializeField]
	private float sideSitStartTiming = 0.7f;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private bool closeRyouteiStand;

	private ProcessingFacilityManager m_processingFacilityManager;

	public bool CloseRyouteiStand
	{
		get
		{
			return closeRyouteiStand;
		}
	}

	protected ProcessingFacilityManager CachedProccessingManager
	{
		get
		{
			if (m_processingFacilityManager == null)
			{
				m_processingFacilityManager = GetComponent<ProcessingFacilityManager>();
			}
			return m_processingFacilityManager;
		}
	}

	public void ChangeRyouteiStandFlag()
	{
		closeRyouteiStand ^= true;
	}

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return sits != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << entryPoints.Length) - 1;
		return (sits & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (sits & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		if (IsAllBusy() || IsRyouteiStandClose())
		{
			return true;
		}
		return false;
	}

	protected override void Awake()
	{
		base.Awake();
		sits = 0;
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
	}

	public int GetSits()
	{
		return sits;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((sits & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f) && (i != 1 || sits != 0))
			{
				if (CachedProccessingManager != null && (CachedProccessingManager.GetBuildingCompletionFlag() || (CachedProccessingManager.m_CookingStartTime == 0L && CachedProccessingManager.GetWaitItemList().Count == 0)))
				{
					closeRyouteiStand = true;
				}
				bool flag = i == 0;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.sitTime = sitTime;
				routineParam.sitPoint = RevisionTurn((!flag) ? sitPointBack : sitPointFront);
				routineParam.threthouldPoints = RevisionTurn((!flag) ? threshouldPointsBack : threshouldPointsFront);
				routineParam.useMask = num;
				routineParam.minActionTime = minSitTime;
				routineParam.maxActionTime = maxSitTime;
				routineParam.facility = CachedProccessingManager;
				routineParam.index = i;
				sits |= routineParam.useMask;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public bool IsRyouteiStandClose()
	{
		if (CachedProccessingManager != null && (CachedProccessingManager.GetBuildingCompletionFlag() || (CachedProccessingManager.m_CookingStartTime == 0L && CachedProccessingManager.GetWaitItemList().Count == 0)))
		{
			return true;
		}
		return false;
	}
}
