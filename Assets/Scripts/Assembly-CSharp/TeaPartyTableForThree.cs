using UnityEngine;

public class TeaPartyTableForThree : DecopartsManager
{
	public class RoutineParam
	{
		public int index;

		public int useMask;

		public Vector3 entryPoint;

		public Vector3 sitStartPoint;

		public Vector3 sitPoint;

		public bool isCenter;

		public Vector3 toJumpPoint;

		public float sitSpeedTime;

		public float teaWaitTime;

		public float minSittingTime;

		public float maxSittingTime;

		public int continuancePercent;
	}

	private static string POT_ANIME_BEGIN = "PotAnimationBegin";

	private static string POT_ANIME_BEGIN_R = "PotAnimationBegin_r";

	private static string POT_ANIME_END = "PotAnimationEnd";

	private static string POT_ANIME_END_R = "PotAnimationEnd_r";

	private static string POT_ANIME_DEF = "PotAnimationDef";

	private static string TEA_ANIME_BEGIN = "TeaAnimationBegin";

	private static string TEA_ANIME_END = "TeaAnimationEnd";

	private static string TEA_ANIME_DEF = "TeaAnimationDef";

	[SerializeField]
	private bool m_DebugSphere;

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_SitStartPoints;

	[SerializeField]
	private Vector3[] m_SitPoints;

	[SerializeField]
	private Vector3 m_ToJumpPoint;

	[SerializeField]
	private float m_SitSpeedTime;

	[SerializeField]
	private float m_TeaWaitTime;

	[SerializeField]
	private float m_MinSitTime;

	[SerializeField]
	private float m_MaxSitTime;

	[SerializeField]
	private int m_ContinuancePercent;

	[SerializeField]
	private GameObject m_PotLocater;

	[SerializeField]
	private GameObject m_TeaLocater;

	private Animation m_PotAnimation;

	private Animation m_TeaAnimation;

	private int m_UsingBits;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return m_UsingBits != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_SitPoints.Length) - 1;
		return (m_UsingBits & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (m_UsingBits & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		m_UsingBits = 0;
		m_PotAnimation = m_PotLocater.GetComponent<Animation>();
		m_TeaAnimation = m_TeaLocater.GetComponent<Animation>();
	}

	public void Finish(int useMask, bool isCenter)
	{
		m_UsingBits &= ~useMask;
		if (isCenter)
		{
			if (m_PotAnimation.isPlaying)
			{
				m_PotAnimation.Stop();
			}
			m_PotAnimation.Play(POT_ANIME_DEF);
			if (m_TeaAnimation.isPlaying)
			{
				m_TeaAnimation.Stop();
			}
			m_TeaAnimation.Play(TEA_ANIME_DEF);
		}
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			int num = 1 << i;
			if ((m_UsingBits & num) == 0 && !((RevisionTurn(m_EntryPoints[i]) - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.index = i;
				routineParam.useMask = num;
				routineParam.entryPoint = RevisionTurn(m_EntryPoints[i]);
				routineParam.sitStartPoint = RevisionTurn(m_SitStartPoints[i]);
				routineParam.sitPoint = RevisionTurn(m_SitPoints[i]);
				if (i == 1)
				{
					routineParam.isCenter = true;
					routineParam.toJumpPoint = RevisionTurn(m_ToJumpPoint);
				}
				routineParam.sitSpeedTime = m_SitSpeedTime;
				routineParam.teaWaitTime = m_TeaWaitTime;
				routineParam.minSittingTime = m_MinSitTime;
				routineParam.maxSittingTime = m_MaxSitTime;
				routineParam.continuancePercent = m_ContinuancePercent;
				m_UsingBits |= num;
				return CreateParam(CharacterState.Decoparts_TeaPartyTableForThree, routineParam);
			}
		}
		return null;
	}

	public void PotAnimationBegin()
	{
		if (!m_PotAnimation.IsPlaying(POT_ANIME_BEGIN) || !m_PotAnimation.IsPlaying(POT_ANIME_BEGIN_R))
		{
			if (objManager.TurnFlag)
			{
				m_PotAnimation.Play(POT_ANIME_BEGIN_R);
			}
			else
			{
				m_PotAnimation.Play(POT_ANIME_BEGIN);
			}
		}
	}

	public void PotAnimationEnd()
	{
		if (!m_PotAnimation.IsPlaying(POT_ANIME_END) || !m_PotAnimation.IsPlaying(POT_ANIME_END_R))
		{
			if (objManager.TurnFlag)
			{
				m_PotAnimation.Play(POT_ANIME_END_R);
			}
			else
			{
				m_PotAnimation.Play(POT_ANIME_END);
			}
		}
	}

	public void TeaAnimationBegin()
	{
		if (!m_TeaAnimation.IsPlaying(TEA_ANIME_BEGIN))
		{
			m_TeaAnimation.Play(TEA_ANIME_BEGIN);
		}
	}

	public void TeaAnimationEnd()
	{
		if (!m_TeaAnimation.IsPlaying(TEA_ANIME_END))
		{
			m_TeaAnimation.Play(TEA_ANIME_END);
		}
	}
}
