using UnityEngine;

public class OdenStand : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitPoint;

		public Vector3 sleepPoint;

		public float sitTime;

		public float sitStartTiming;

		public bool sleep;

		public int useMask;

		public float minActionTime;

		public float maxActionTime;

		public ProcessingFacilityManager facility;
	}

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private Vector3[] sitPoints;

	[SerializeField]
	private Vector3 sleepPoint;

	private int sits;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_OdenStand;

	[SerializeField]
	private float sitTime = 0.8f;

	[SerializeField]
	private float sitStartTimiing = 0.7f;

	[SerializeField]
	private float sideSitTime = 0.8f;

	[SerializeField]
	private float sideSitStartTiming = 0.7f;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	public bool closeOdenStand;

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
		int num = (1 << sitPoints.Length) - 1;
		return (sits & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (sits & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		if (IsAllBusy() || IsOdenStandClose())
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

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((sits & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				ProcessingFacilityManager component = GetComponent<ProcessingFacilityManager>();
				if (component != null && (component.GetBuildingCompletionFlag() || (component.m_CookingStartTime == 0L && component.GetWaitItemList().Count == 0)))
				{
					closeOdenStand = true;
				}
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.sitStartTiming = sitStartTimiing;
				routineParam.sitTime = sitTime;
				routineParam.sitPoint = RevisionTurn(sitPoints[i]);
				routineParam.useMask = num;
				routineParam.sleep = false;
				routineParam.minActionTime = minSitTime;
				routineParam.maxActionTime = maxSitTime;
				routineParam.facility = GetComponent<ProcessingFacilityManager>();
				sits |= routineParam.useMask;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public bool IsOdenStandClose()
	{
		ProcessingFacilityManager component = GetComponent<ProcessingFacilityManager>();
		if (component != null && (component.GetBuildingCompletionFlag() || (component.m_CookingStartTime == 0L && component.GetWaitItemList().Count == 0)))
		{
			return true;
		}
		return false;
	}
}
