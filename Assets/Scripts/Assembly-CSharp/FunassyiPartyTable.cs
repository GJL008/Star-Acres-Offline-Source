using System.Collections.Generic;
using UnityEngine;

public class FunassyiPartyTable : DecopartsManager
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

		public float minSittingTime;

		public float maxSittingTime;

		public int continuancePercent;
	}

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
	private float m_MinSitTime;

	[SerializeField]
	private float m_MaxSitTime;

	[SerializeField]
	private int m_ContinuancePercent;

	private int m_UsingBits;

	[SerializeField]
	protected List<SoundManager.SE> tapSE;

	[SerializeField]
	protected List<SoundManager.SE> actionSE;

	[SerializeField]
	private Renderer objectRenderer;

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
	}

	public void Finish(int useMask, bool isCenter)
	{
		m_UsingBits &= ~useMask;
	}

	public override void TapAction()
	{
		int index = Random.Range(0, tapSE.Count);
		EL_Singleton<SoundManager>.GetInstance().Play(tapSE[index]);
	}

	public void PlaySE()
	{
		int index = Random.Range(0, actionSE.Count);
		if (objectRenderer.isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(actionSE[index]);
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
				routineParam.sitSpeedTime = m_SitSpeedTime;
				routineParam.minSittingTime = m_MinSitTime;
				routineParam.maxSittingTime = m_MaxSitTime;
				routineParam.continuancePercent = m_ContinuancePercent;
				m_UsingBits |= num;
				return CreateParam(CharacterState.Decoparts_FunassyiPartyTable, routineParam);
			}
		}
		return null;
	}
}
