using UnityEngine;

public class GoemonBath : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 sitPoint;

		public Vector3 playPoint;

		public Vector3 exitPoint;

		public Vector3 particlePoint;

		public bool lonely;

		public float sitStartTiming;

		public float sitTime;

		public float actionMinTime;

		public float actionMaxTime;

		public float playingMinTime;

		public float playingMaxTime;

		public float closeMinTime;

		public float closeMaxTime;

		public int termCountMin;

		public int termCountMax;

		public int jumpCountMin;

		public int jumpCountMax;

		public int jumpRate;

		public int catCount;

		public int index;

		public int useMask;

		public GameObject ripple;

		public GameObject fire;

		public LegacyParticleEmitter smog;
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_JumpPoints;

	[SerializeField]
	private Vector3[] m_SitPoints;

	[SerializeField]
	private Vector3 m_PlayPoint;

	[SerializeField]
	private Vector3[] m_ExitPoints;

	[SerializeField]
	private Vector3 m_ParticlePoint;

	[SerializeField]
	private GameObject m_GoemonLid;

	[SerializeField]
	private GameObject m_GoemonBath;

	[SerializeField]
	private GameObject m_Fire;

	[SerializeField]
	private LegacyParticleEmitter m_Smog;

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
	private float m_PlayingMinTime = 30f;

	[SerializeField]
	private float m_PlayingMaxTime = 60f;

	[SerializeField]
	private int m_CloseMinTime = 10;

	[SerializeField]
	private int m_CloseMaxTime = 20;

	[SerializeField]
	private int m_JumpRate = 50;

	[SerializeField]
	private int m_TermCountMin = 1;

	[SerializeField]
	private int m_TermCountMax = 4;

	[SerializeField]
	private int m_JumpCountMin = 3;

	[SerializeField]
	private int m_JumpCountMax = 3;

	[SerializeField]
	public GameObject m_RippleParticle;

	private CharacterState changeState = CharacterState.Decoparts_GoemonBath;

	private int sits;

	private int catCount;

	private Vector3 m_LidDefaultPosition;

	private Animation m_LidAnimation;

	private string LID_OPEN_ANIM = "GoemonBath_Open";

	private string LID_CLOSE_ANIM = "GoemonBath_Close";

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
		if (catCount == 0)
		{
			StopLidAnimation();
			PlayLidCloseAnimation();
			m_Smog.emit = false;
		}
	}

	protected override void Awake()
	{
		base.Awake();
		sits = 0;
		catCount = 0;
		m_LidDefaultPosition = m_GoemonLid.transform.localPosition;
		m_LidAnimation = m_GoemonLid.GetComponent<Animation>();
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
				catCount++;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.exitPoint = exitPoint;
				if (sits == 0 && Random.Range(0, 100) < chara.Param.CenterSleepOnWhiteBench)
				{
					bool flag = m_SitPoints.Length / 2 == i;
					routineParam.sitStartTiming = ((!flag) ? m_SideSitStartTiming : m_SitStartTiming);
					routineParam.sitTime = ((!flag) ? m_SideSitTime : m_SitTime);
					routineParam.sitPoint = RevisionTurn(m_SitPoints[m_SitPoints.Length / 2]);
					routineParam.useMask = -1;
					routineParam.lonely = true;
					routineParam.playPoint = RevisionTurn(m_PlayPoint);
					routineParam.playingMinTime = m_PlayingMinTime;
					routineParam.playingMaxTime = m_PlayingMaxTime;
					routineParam.jumpRate = m_JumpRate;
					routineParam.jumpCountMin = m_JumpCountMin;
					routineParam.jumpCountMax = m_JumpCountMax;
					routineParam.termCountMin = m_TermCountMin;
					routineParam.termCountMax = m_TermCountMax;
					routineParam.closeMinTime = m_CloseMinTime;
					routineParam.closeMaxTime = m_CloseMaxTime;
				}
				else
				{
					routineParam.sitStartTiming = m_SitStartTiming;
					routineParam.sitTime = m_SitTime;
					routineParam.jumpPoint = RevisionTurn(m_JumpPoints[i]);
					routineParam.sitPoint = RevisionTurn(m_SitPoints[i]);
					routineParam.particlePoint = m_ParticlePoint;
					routineParam.useMask = num;
					routineParam.lonely = false;
					routineParam.actionMinTime = m_ActionMinTime;
					routineParam.actionMaxTime = m_ActionMaxTime;
					routineParam.closeMinTime = m_CloseMinTime;
					routineParam.closeMaxTime = m_CloseMaxTime;
				}
				routineParam.ripple = m_RippleParticle;
				routineParam.fire = m_Fire;
				routineParam.smog = m_Smog;
				routineParam.catCount = catCount;
				routineParam.index = i;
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

	public bool IsLidAnimation()
	{
		return m_LidAnimation.isPlaying;
	}

	public void LidSetDefault()
	{
		m_GoemonLid.transform.localPosition = m_LidDefaultPosition;
		m_GoemonLid.transform.rotation = Quaternion.Euler(Vector3.zero);
	}

	public void PlayLidOpenAnimation()
	{
		if (!m_LidAnimation.isPlaying)
		{
			m_LidAnimation.Play(LID_OPEN_ANIM);
		}
	}

	public void PlayLidCloseAnimation()
	{
		if (!m_LidAnimation.isPlaying)
		{
			m_LidAnimation.Play(LID_CLOSE_ANIM);
		}
	}

	public void StopLidAnimation()
	{
		if (m_LidAnimation.isPlaying)
		{
			m_LidAnimation.Stop();
		}
	}

	public void CatRelease()
	{
		catCount--;
	}

	public void CreateParticle(GameObject particle, Vector3 pos)
	{
		if (m_GoemonBath.GetComponent<Renderer>().isVisible)
		{
			GameObject gameObject = Object.Instantiate(particle);
			gameObject.SetParent(base.transform);
			gameObject.transform.position = pos;
			Vector3 localPosition = gameObject.transform.localPosition;
			gameObject.transform.localPosition = new Vector3(localPosition.x, localPosition.y, -0.01f);
			gameObject.SetActive(true);
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
		}
	}

	public void ResetParam()
	{
		catCount = 0;
	}
}
