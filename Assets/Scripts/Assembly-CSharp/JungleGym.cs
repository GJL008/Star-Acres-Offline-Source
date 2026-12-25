using System;
using UnityEngine;

public class JungleGym : DecopartsManager
{
	[Serializable]
	public class WalkParams
	{
		public int actionIndex;

		public Vector3[] pathes;

		public float minTime;

		public float maxTime;
	}

	[Serializable]
	public class SitParams
	{
		public Vector3 landPoint;

		public Vector3 rotatePoint;

		public Vector3 point;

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

		public int walkActionIndex;

		public Vector3[] walkPathes;

		public float minWalkActionTime;

		public float maxWalkActionTime;

		public Vector3 sitPoint;

		public Vector3 sitRotatePoint;

		public Vector3 sitLandPoint;

		public float minSitTime;

		public float maxSitTime;

		public Vector3 sleepPoint;

		public float minSleepTime;

		public float maxSleepTime;

		public int useMask;

		public CharaAnime animeType;
	}

	[SerializeField]
	private Vector3[] m_entryPoints;

	[SerializeField]
	private WalkParams[] m_Walks;

	[SerializeField]
	private SitParams[] m_SitParams;

	[SerializeField]
	private SleepParams[] m_Sleeps;

	private int m_playingBitFlag;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_entryPoints);
	}

	public override bool IsBusy()
	{
		return m_playingBitFlag != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_entryPoints.Length) - 1;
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
		attractsWhenCall = 4;
	}

	public void Finish(int useMask)
	{
		m_playingBitFlag &= ~useMask;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_entryPoints.Length; i++)
		{
			if (IsBusyByEntryPoint(i))
			{
				continue;
			}
			Vector3 vector2 = RevisionTurn(m_entryPoints[i]);
			if ((vector2 - vector).sqrMagnitude > 0.2f)
			{
				continue;
			}
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = vector2;
			switch (i)
			{
			case 0:
			{
				Vector3[] array = new Vector3[m_Walks[i].pathes.Length];
				for (int j = 0; j < m_Walks[i].pathes.Length; j++)
				{
					array[j] = RevisionTurn(m_Walks[i].pathes[j]);
				}
				routineParam.walkPathes = array;
				routineParam.walkActionIndex = m_Walks[i].actionIndex;
				routineParam.minWalkActionTime = m_Walks[i].minTime;
				routineParam.maxWalkActionTime = m_Walks[i].maxTime;
				routineParam.animeType = CharaAnime.Walk;
				break;
			}
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
			case 6:
				routineParam.sitPoint = RevisionTurn(m_SitParams[i - m_Walks.Length].point);
				routineParam.sitRotatePoint = RevisionTurn(m_SitParams[i - m_Walks.Length].rotatePoint);
				routineParam.sitLandPoint = RevisionTurn(m_SitParams[i - m_Walks.Length].landPoint);
				routineParam.minSitTime = m_SitParams[i - m_Walks.Length].minTime;
				routineParam.maxSitTime = m_SitParams[i - m_Walks.Length].maxTime;
				routineParam.animeType = CharaAnime.Sit;
				break;
			case 7:
				routineParam.sleepPoint = RevisionTurn(m_Sleeps[i - m_SitParams.Length - m_Walks.Length].point);
				routineParam.minSleepTime = m_Sleeps[i - m_SitParams.Length - m_Walks.Length].minTime;
				routineParam.maxSleepTime = m_Sleeps[i - m_SitParams.Length - m_Walks.Length].maxTime;
				routineParam.animeType = CharaAnime.Sleeping;
				break;
			}
			routineParam.useMask = 1 << i;
			m_playingBitFlag |= routineParam.useMask;
			return CreateParam(CharacterState.Decoparts_JungleGym, routineParam);
		}
		return null;
	}
}
