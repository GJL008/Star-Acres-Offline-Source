using UnityEngine;

public class BallPool : DecopartsManager
{
	public enum ActionType
	{
		Jump = 0,
		Dive = 1
	}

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

		public GameObject particle;

		public Vector3 particlePoint;

		public Vector3 jumpPointHigh;

		public int jumpCountMax;

		public int jumpCountMin;

		public int termCountMin;

		public int termCountMax;

		public float actionStartTiming;

		public float action2StartTiming;

		public float diveJumpHeight;

		public Vector3 diveLandingOffset;

		public ActionType actionType;

		public float actionTime;

		public Vector3 actionPoint;

		public float situpTime;

		public float minSitTime;

		public float maxSitTime;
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
	private GameObject m_BallParticle;

	[SerializeField]
	private Vector3 m_ParticlePoint;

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

	[SerializeField]
	private float diveParsent;

	[SerializeField]
	private float diveTime;

	[SerializeField]
	private float diveStartTiming;

	[SerializeField]
	private float diveJumpHeight;

	[SerializeField]
	private float diveAnimeSwitchTiming;

	[SerializeField]
	private float diveSitupTime;

	[SerializeField]
	private Vector3 diveLandingOffset;

	[SerializeField]
	public Vector3 divePoint;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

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
			bool flag = Random.Range(0f, 100f) < diveParsent;
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = vector2;
			routineParam.jumpPoint = RevisionTurn(m_JumpPoint);
			routineParam.exitPoint = RevisionTurn(m_ExitPoint);
			if (flag)
			{
				routineParam.actionStartTiming = diveStartTiming;
				routineParam.actionTime = diveTime;
				routineParam.actionPoint = RevisionTurn(divePoint);
				routineParam.situpTime = diveSitupTime;
				routineParam.action2StartTiming = diveAnimeSwitchTiming;
				routineParam.diveJumpHeight = diveJumpHeight;
				routineParam.diveLandingOffset = diveLandingOffset;
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				routineParam.particle = m_BallParticle;
				routineParam.particlePoint = m_ParticlePoint;
				routineParam.actionType = ActionType.Dive;
			}
			else
			{
				routineParam.thresholdPointReachTime = m_ThresholdPointReachTime;
				routineParam.sitTime = m_SitTime;
				routineParam.particle = m_BallParticle;
				routineParam.particlePoint = m_ParticlePoint;
				routineParam.jumpPointHigh = m_JumpPositionHigh;
				routineParam.jumpCountMax = m_JumpCountMAX;
				routineParam.jumpCountMin = m_JumpCountMIN;
				routineParam.termCountMax = m_TermCountMAX;
				routineParam.termCountMin = m_TermCountMIN;
				routineParam.actionType = ActionType.Jump;
			}
			return CreateParam(changeState, routineParam);
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public void PlaySE()
	{
		if (GetComponent<Renderer>().isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.BallPool);
		}
	}
}
