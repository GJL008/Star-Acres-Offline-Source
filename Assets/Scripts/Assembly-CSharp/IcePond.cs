using UnityEngine;

public class IcePond : DecopartsManager
{
	public class RoutineParam
	{
		public int index;

		public int useFlag;

		public bool isSkateMode;

		public Vector3 entryPoint;

		public Vector3 exitPoint;

		public Vector3 sitFromPoint;

		public Vector3 sitToPoint;

		public Vector3 skateFromPoint;

		public Vector3 skateToPoint;

		public Vector3 tumbleModeOffset;

		public Vector3 slipModeOffset;

		public float minActionTime;

		public float maxActionTime;
	}

	[SerializeField]
	private bool m_DebugShowSitMode;

	[SerializeField]
	private bool m_DebugShowSkate1Mode;

	[SerializeField]
	private bool m_DebugShowSkate2Mode;

	[SerializeField]
	private bool m_DebugShowSkate3Mode;

	[SerializeField]
	private bool m_DebugShowSlipModeOffset;

	[SerializeField]
	private Vector3[] m_EntryPoint;

	[SerializeField]
	private Vector3[] m_ExitPoint;

	[SerializeField]
	private Vector3 m_SitFromPoint;

	[SerializeField]
	private Vector3 m_SitToPoint;

	[SerializeField]
	private Vector3[] m_SkateFromPoints;

	[SerializeField]
	private Vector3[] m_SkateToPoints;

	[SerializeField]
	private Vector3 m_TumbleModeOffset;

	[SerializeField]
	private Vector3 m_SlipModeOffset;

	[SerializeField]
	private float[] m_MinActionTimes;

	[SerializeField]
	private float[] m_MaxActionTimes;

	private int m_Used;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoint);
	}

	public override bool IsBusy()
	{
		return m_Used != 0;
	}

	public override bool IsAllBusy()
	{
		return m_Used == (1 << m_EntryPoint.Length) - 1;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << entryPointIndex) & m_Used) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useFlag)
	{
		m_Used &= ~useFlag;
	}

	protected override void Awake()
	{
		base.Awake();
		m_Used = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoint.Length; i++)
		{
			int num = 1 << i;
			if ((num & m_Used) != 0)
			{
				continue;
			}
			Vector3 vector2 = GetEntryPoints()[i];
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				m_Used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.index = i;
				routineParam.useFlag = num;
				routineParam.entryPoint = vector2;
				routineParam.exitPoint = RevisionTurn(m_ExitPoint[i]);
				if (i == 0)
				{
					routineParam.isSkateMode = false;
					routineParam.sitFromPoint = RevisionTurn(m_SitFromPoint);
					routineParam.sitToPoint = RevisionTurn(m_SitToPoint);
				}
				else
				{
					routineParam.isSkateMode = true;
					routineParam.skateFromPoint = RevisionTurn(m_SkateFromPoints[i - 1]);
					routineParam.skateToPoint = RevisionTurn(m_SkateToPoints[i - 1]);
					routineParam.tumbleModeOffset = RevisionTurn(m_TumbleModeOffset);
					routineParam.slipModeOffset = RevisionTurn(m_SlipModeOffset);
				}
				routineParam.minActionTime = m_MinActionTimes[i];
				routineParam.maxActionTime = m_MaxActionTimes[i];
				return CreateParam(CharacterState.Decoparts_IcePond, routineParam);
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}
}
