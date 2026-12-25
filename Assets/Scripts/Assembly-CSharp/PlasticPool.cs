using UnityEngine;

public class PlasticPool : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 stayPoint;

		public Vector3 exitPoint;

		public float thresholdPointReachTime;

		public float sitTime;

		public float stayPointReachTime;

		public float stayAnimTime;

		public GameObject ripple;

		public Vector3 ripplePoint;

		public Vector3 ripplePoint1;

		public Vector3 jumpPointHigh;

		public int jumpCountMax;

		public int jumpCountMin;

		public int termCountMin;

		public int termCountMax;
	}

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_JumpPoint;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private float m_ThresholdPointReachTime = 0.05f;

	[SerializeField]
	private float m_SitTime = 0.05f;

	[SerializeField]
	private int m_MaxEnteringCount = 1;

	[SerializeField]
	private GameObject m_Ripple;

	[SerializeField]
	private Vector3 m_RipplePoint;

	[SerializeField]
	private Vector3 m_RipplePoint1;

	[SerializeField]
	private Vector3 m_JumpPositionHigh;

	[SerializeField]
	private int m_JumpCountMAX = 3;

	[SerializeField]
	private int m_JumpCountMIN = 3;

	[SerializeField]
	private int m_TermCountMIN = 1;

	[SerializeField]
	private int m_TermCountMAX = 4;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_PlasticPool;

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
			routineParam.jumpPoint = RevisionTurn(m_JumpPoint);
			routineParam.exitPoint = RevisionTurn(m_ExitPoint);
			routineParam.thresholdPointReachTime = m_ThresholdPointReachTime;
			routineParam.sitTime = m_SitTime;
			routineParam.ripple = m_Ripple;
			routineParam.ripplePoint = m_RipplePoint;
			routineParam.ripplePoint1 = m_RipplePoint1;
			routineParam.jumpPointHigh = m_JumpPositionHigh;
			routineParam.jumpCountMax = m_JumpCountMAX;
			routineParam.jumpCountMin = m_JumpCountMIN;
			routineParam.termCountMax = m_TermCountMAX;
			routineParam.termCountMin = m_TermCountMIN;
			return CreateParam(changeState, routineParam);
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}
}
