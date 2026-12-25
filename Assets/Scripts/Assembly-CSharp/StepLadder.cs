using UnityEngine;

public class StepLadder : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 stepPoint;

		public Vector3 sitPoint;

		public float lookAroundMinTime;

		public float lookAroundMaxTime;

		public float sitParsent;

		public float minSitTime;

		public float maxSitTime;
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_StepPoints;

	[SerializeField]
	private Vector3[] m_SitPoints;

	[SerializeField]
	private float m_LookAroundMinTime = 1.5f;

	[SerializeField]
	private float m_LookAroundMaxTime = 5f;

	[SerializeField]
	private float m_SitParsent = 0.5f;

	[SerializeField]
	private float m_MinSitTime = 5f;

	[SerializeField]
	private float m_MaxSitTime;

	private bool m_IsUsing;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return m_IsUsing;
	}

	public override bool IsAllBusy()
	{
		return IsBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return IsAllBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		m_IsUsing = false;
	}

	public void Finish()
	{
		m_IsUsing = false;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			if (!m_IsUsing)
			{
				Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					RoutineParam routineParam = new RoutineParam();
					routineParam.entryPoint = vector2;
					routineParam.stepPoint = RevisionTurn(m_StepPoints[0]);
					routineParam.sitPoint = RevisionTurn(m_SitPoints[0]);
					routineParam.lookAroundMinTime = m_LookAroundMinTime;
					routineParam.lookAroundMaxTime = m_LookAroundMaxTime;
					routineParam.sitParsent = m_SitParsent;
					routineParam.minSitTime = m_MinSitTime;
					routineParam.maxSitTime = m_MaxSitTime;
					m_IsUsing = true;
					return CreateParam(CharacterState.Decoparts_StepLadder, routineParam);
				}
			}
		}
		return null;
	}
}
