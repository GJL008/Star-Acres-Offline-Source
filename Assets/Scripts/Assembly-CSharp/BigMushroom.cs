using System;
using UnityEngine;

public class BigMushroom : DecopartsManager
{
	[Serializable]
	public class SitParams
	{
		public Vector3 sitPoint;

		public Vector3 sitLandPoint;

		public float sitTiming;

		public float sitTime;

		public float minTime;

		public float maxTime;
	}

	[Serializable]
	public class SleepParams
	{
		public Vector3 point;

		public float minTime;

		public float maxTime;
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitPoint;

		public Vector3 sitLandPoint;

		public float sitTiming;

		public float sitTime;

		public float minSitTime;

		public float maxSitTime;

		public Vector3 sleepPoint;

		public float minSleepTime;

		public float maxSleepTime;

		public int useMask;

		public CharaAnime animeType;
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private SitParams[] m_SitParams;

	[SerializeField]
	private SleepParams[] m_Sleeps;

	private int m_playingBitFlag;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return m_playingBitFlag != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_EntryPoints.Length) - 1;
		return (m_playingBitFlag & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (m_playingBitFlag & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public override bool IsAnimationEnable()
	{
		return !IsBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		m_playingBitFlag = 0;
		attractsWhenCall = 2;
	}

	public void Finish(int useMask)
	{
		m_playingBitFlag &= ~useMask;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			if (IsBusyByEntryPoint(i))
			{
				continue;
			}
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				switch (i)
				{
				case 0:
					routineParam.sitPoint = RevisionTurn(m_SitParams[i].sitPoint);
					routineParam.sitLandPoint = RevisionTurn(m_SitParams[i].sitLandPoint);
					routineParam.sitTiming = m_SitParams[i].sitTiming;
					routineParam.sitTime = m_SitParams[i].sitTime;
					routineParam.minSitTime = m_SitParams[i].minTime;
					routineParam.maxSitTime = m_SitParams[i].maxTime;
					routineParam.animeType = CharaAnime.Sit;
					break;
				case 1:
					routineParam.sleepPoint = RevisionTurn(m_Sleeps[i - m_SitParams.Length].point);
					routineParam.minSleepTime = m_Sleeps[i - m_SitParams.Length].minTime;
					routineParam.maxSleepTime = m_Sleeps[i - m_SitParams.Length].maxTime;
					routineParam.animeType = CharaAnime.Sleeping;
					break;
				}
				routineParam.useMask = 1 << i;
				m_playingBitFlag |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_BigMushroom, routineParam);
			}
		}
		return null;
	}
}
