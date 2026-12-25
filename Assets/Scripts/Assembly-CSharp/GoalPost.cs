using UnityEngine;

public class GoalPost : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 thresholdPoint;

		public Vector3 stayPoint;

		public Vector3 exitPoint;

		public float thresholdPointReachTime;

		public float stayPointReachTime;

		public float stayAnimTime;
	}

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_ThresholdPoint;

	[SerializeField]
	private Vector3 m_StayPoint;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private float m_ThresholdPointReachTime = 0.05f;

	[SerializeField]
	private int m_MaxEnteringCount = 1;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_GoalPost;

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(new Vector3[1] { m_EntryPoint });
	}

	public override bool IsBusy()
	{
		return m_EnteringCount > 0;
	}

	public override bool IsAllBusy()
	{
		return m_EnteringCount >= m_MaxEnteringCount;
	}

	public override bool IsBusyByEntryPoint(int i)
	{
		return IsAllBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish()
	{
		m_EnteringCount--;
	}

	protected override void Awake()
	{
		base.Awake();
		m_EnteringCount = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(m_EntryPoint);
		int num = 0;
		if (num < m_MaxEnteringCount)
		{
			if ((vector2 - vector).sqrMagnitude > 0.2f)
			{
				return null;
			}
			m_EnteringCount++;
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = vector2;
			routineParam.thresholdPoint = RevisionTurn(m_ThresholdPoint);
			routineParam.stayPoint = RevisionTurn(m_StayPoint);
			routineParam.exitPoint = RevisionTurn(m_ExitPoint);
			routineParam.thresholdPointReachTime = m_ThresholdPointReachTime;
			return CreateParam(changeState, routineParam);
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}
}
