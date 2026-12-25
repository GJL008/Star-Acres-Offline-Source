using System;
using UnityEngine;

public class NyankoCupidStatue : DecopartsManager
{
	[Serializable]
	public class RoutineParam
	{
		public int useMask;

		public int characterIndex;

		public Vector3 entryPoint;

		public Vector3 sitFromPoint;

		public Vector3 sitToPoint;

		public Vector3 exitPoint;

		public float maxWaitTimeSec;

		public float waitActionInterval;

		public int minSittingTime;

		public int maxSittingTime;

		public float toSitTime;

		public float fromSitTime;
	}

	[SerializeField]
	public Vector3[] m_EntryPoints;

	[SerializeField]
	public Vector3[] m_SitFromPoints;

	[SerializeField]
	public Vector3[] m_SitToPoints;

	[SerializeField]
	public Vector3[] m_ExitPoints;

	[SerializeField]
	public float m_MaxWaitTimeSec;

	[SerializeField]
	public float m_WaitActionInterval;

	[SerializeField]
	public int m_MinSittingTime;

	[SerializeField]
	public int m_MaxSittingTime;

	[SerializeField]
	public float m_ToSitTime;

	[SerializeField]
	public float m_FromSitTime;

	private int m_UseBit;

	private int m_AllUseBit;

	[SerializeField]
	private Animation m_HeartAnimation;

	private CharacterState_Decoparts_NyankoCupidStatue[] m_AssignedCharacter;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return m_UseBit != 0;
	}

	public override bool IsAllBusy()
	{
		return m_UseBit == m_AllUseBit;
	}

	public override bool IsPlayingAnimation()
	{
		return m_UseBit == m_AllUseBit;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << entryPointIndex) & m_UseBit) != 0;
	}

	public override bool IsAnimationEnable()
	{
		return m_UseBit == 0;
	}

	protected override void Awake()
	{
		base.Awake();
		m_AssignedCharacter = new CharacterState_Decoparts_NyankoCupidStatue[m_EntryPoints.Length];
		m_AllUseBit = (1 << m_EntryPoints.Length) - 1;
	}

	protected override void Update()
	{
		base.Update();
		if (m_AssignedCharacter[0] != null && m_AssignedCharacter[1] != null && !m_HeartAnimation.IsPlaying("NyankoCupidStatueHeart"))
		{
			m_HeartAnimation.gameObject.SetActive(true);
			m_HeartAnimation.Play();
		}
		if ((m_AssignedCharacter[0] == null || m_AssignedCharacter[1] == null) && m_HeartAnimation.IsPlaying("NyankoCupidStatueHeart"))
		{
			m_HeartAnimation.Stop();
			m_HeartAnimation.gameObject.SetActive(false);
		}
	}

	public void Finish(RoutineParam param)
	{
		m_UseBit &= ~param.useMask;
		m_AssignedCharacter[param.characterIndex] = null;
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
			int num = 1 << i;
			if ((m_UseBit & num) == 0)
			{
				Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					RoutineParam routineParam = new RoutineParam();
					routineParam.characterIndex = i;
					routineParam.entryPoint = TransformPoint(m_EntryPoints[i]);
					routineParam.sitFromPoint = TransformPoint(m_SitFromPoints[i]);
					routineParam.sitToPoint = TransformPoint(m_SitToPoints[i]);
					routineParam.exitPoint = TransformPoint(m_ExitPoints[i]);
					routineParam.waitActionInterval = m_WaitActionInterval;
					routineParam.maxWaitTimeSec = m_MaxWaitTimeSec;
					routineParam.minSittingTime = m_MinSittingTime;
					routineParam.maxSittingTime = m_MaxSittingTime;
					routineParam.toSitTime = m_ToSitTime;
					routineParam.fromSitTime = m_FromSitTime;
					routineParam.useMask = num;
					m_UseBit |= 1 << i;
					return CreateParam(CharacterState.Decoparts_NyankoCupidStatue, routineParam);
				}
			}
		}
		return null;
	}

	public void Assign(CharacterState_Decoparts_NyankoCupidStatue chara, RoutineParam param)
	{
		m_AssignedCharacter[param.characterIndex] = chara;
	}

	public void Release(CharacterState_Decoparts_NyankoCupidStatue chara, RoutineParam param)
	{
		if (m_AssignedCharacter[param.characterIndex] == chara)
		{
			m_AssignedCharacter[param.characterIndex] = null;
		}
	}

	public CharacterState_Decoparts_NyankoCupidStatue GetPartner(RoutineParam param)
	{
		return m_AssignedCharacter[1 - param.characterIndex];
	}
}
