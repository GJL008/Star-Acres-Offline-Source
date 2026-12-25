using UnityEngine;

public class TeaCup : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitPoint;

		public Vector3 sleepPoint;

		public Vector3 exitPoint;

		public bool sleep;

		public float sitStartTiming;

		public float sitTime;

		public float actionMinTime;

		public float actionMaxTime;

		public float sleepingMinTime;

		public float sleepingMaxTime;

		public float closeMinTime;

		public float closeMaxTime;

		public int sleepLibCloseRate;

		public int jumpRate;

		public int useMask;
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_SitPoints;

	[SerializeField]
	private Vector3 m_SleepPoint;

	[SerializeField]
	private Vector3[] m_ExitPoints;

	[SerializeField]
	private float m_ActionMinTime = 30f;

	[SerializeField]
	private float m_ActionMaxTime = 60f;

	[SerializeField]
	private float m_SitTime = 0.8f;

	[SerializeField]
	private float m_SitStartTiming = 0.7f;

	[SerializeField]
	private float m_SideSitTime = 0.8f;

	[SerializeField]
	private float m_SideSitStartTiming = 0.7f;

	[SerializeField]
	private float m_SleepingMinTime = 30f;

	[SerializeField]
	private float m_SleepingMaxTime = 60f;

	[SerializeField]
	private int m_CloseMinTime = 10;

	[SerializeField]
	private int m_CloseMaxTime = 20;

	[SerializeField]
	private int m_JumpRate = 50;

	[SerializeField]
	private bool m_IsSleep = true;

	private CharacterState changeState = CharacterState.Decoparts_TeaCup;

	private int sits;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return sits != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_SitPoints.Length) - 1;
		return (sits & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (sits & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
	}

	protected override void Awake()
	{
		base.Awake();
		sits = 0;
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
			Vector3 exitPoint = RevisionTurn(m_ExitPoints[i]);
			int num = 1 << i;
			if ((sits & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.exitPoint = exitPoint;
				if (sits == 0 && Random.Range(0, 100) < chara.Param.CenterSleepOnWhiteBench && m_IsSleep)
				{
					bool flag = m_SitPoints.Length / 2 == i;
					routineParam.sitStartTiming = ((!flag) ? m_SideSitStartTiming : m_SitStartTiming);
					routineParam.sitTime = ((!flag) ? m_SideSitTime : m_SitTime);
					routineParam.sitPoint = RevisionTurn(m_SitPoints[m_SitPoints.Length / 2]);
					routineParam.useMask = -1;
					routineParam.sleep = true;
					routineParam.sleepPoint = RevisionTurn(m_SleepPoint);
					routineParam.sleepingMinTime = m_SleepingMinTime;
					routineParam.sleepingMaxTime = m_SleepingMaxTime;
					routineParam.jumpRate = m_JumpRate;
					routineParam.closeMinTime = m_CloseMinTime;
					routineParam.closeMaxTime = m_CloseMaxTime;
				}
				else
				{
					routineParam.sitStartTiming = m_SitStartTiming;
					routineParam.sitTime = m_SitTime;
					routineParam.sitPoint = RevisionTurn(m_SitPoints[i]);
					routineParam.useMask = num;
					routineParam.sleep = false;
					routineParam.actionMinTime = m_ActionMinTime;
					routineParam.actionMaxTime = m_ActionMaxTime;
					routineParam.jumpRate = m_JumpRate;
					routineParam.closeMinTime = m_CloseMinTime;
					routineParam.closeMaxTime = m_CloseMaxTime;
				}
				sits |= routineParam.useMask;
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
