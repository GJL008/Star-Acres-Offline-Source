using UnityEngine;

public class SleighChair : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 thresholdPoint;

		public Vector3 landingPoint;

		public Vector3 stayPoint;

		public int minSitTime;

		public int maxSitTime;

		public int useFlag;
	}

	[SerializeField]
	private bool simultaneousUse;

	private int used;

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_ThreshouldPoints;

	[SerializeField]
	private Vector3[] m_LandingPoints;

	[SerializeField]
	private Vector3[] m_StayPoints;

	[SerializeField]
	private int m_MaxEnteringCount = 2;

	[SerializeField]
	private int m_MinSitTime = 5;

	[SerializeField]
	private int m_MaxSitTime = 10;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_SleighChair;

	private int m_EnteringCount;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && used != 0) || (simultaneousUse && used == (1 << m_EntryPoints.Length) - 1);
	}

	public override bool IsPlayingAnimation()
	{
		return (!simultaneousUse) ? IsBusy() : IsAllBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return ((1 << entryPointIndex) & used) != 0;
		}
		return used != 0;
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			int num = 1 << i;
			if ((num & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.thresholdPoint = RevisionTurn(m_ThreshouldPoints[i]);
				routineParam.landingPoint = RevisionTurn(m_LandingPoints[i]);
				routineParam.stayPoint = RevisionTurn(m_StayPoints[i]);
				routineParam.minSitTime = m_MinSitTime;
				routineParam.maxSitTime = m_MaxSitTime;
				routineParam.useFlag = num;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}
}
