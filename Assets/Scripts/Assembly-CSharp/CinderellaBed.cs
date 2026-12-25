using System.Collections.Generic;
using UnityEngine;

public class CinderellaBed : DecopartsManager
{
	public enum ActionType
	{
		Sleep = 0,
		Dive = 1
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 stayPoint;

		public Vector3 exitPoint;

		public Vector3 sleepPoint;

		public float thresholdPointReachTime;

		public float sitTime;

		public float stayPointReachTime;

		public float stayAnimTime;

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

		public float minPlayTime;

		public float maxPlayTime;

		public int index;
	}

	[SerializeField]
	private int m_MaxEnteringCount = 1;

	[SerializeField]
	private List<Vector3> m_EntryPoint;

	[SerializeField]
	private List<Vector3> m_JumpPoint;

	[SerializeField]
	private List<Vector3> m_JumpPositionHigh;

	[SerializeField]
	private List<Vector3> m_SleepPoint;

	[SerializeField]
	private List<Vector3> diveLandingOffset;

	[SerializeField]
	public List<Vector3> divePoint;

	[SerializeField]
	private List<Vector3> m_ExitPoint;

	[SerializeField]
	private float m_ThresholdPointReachTime = 0.05f;

	[SerializeField]
	private float m_SitTime = 0.05f;

	[SerializeField]
	private int m_JumpCountMAX = 3;

	[SerializeField]
	private int m_JumpCountMIN = 3;

	[SerializeField]
	private int m_TermCountMIN = 1;

	[SerializeField]
	private int m_TermCountMAX = 4;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_CinderellaBed;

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
	private float minPlayTime = 5f;

	[SerializeField]
	private float maxPlayTime = 10f;

	[SerializeField]
	private List<GameObject> m_CloseDoorObjects;

	[SerializeField]
	private List<GameObject> m_OpenDoorObjects;

	[SerializeField]
	private List<ParticleSystem> m_dustParticle;

	private List<bool> m_isEntering = new List<bool>();

	private bool m_isSleeping;

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoint.ToArray());
	}

	public override bool IsBusy()
	{
		return m_EnteringCount > 0;
	}

	public override bool IsAllBusy()
	{
		if (m_EnteringCount >= m_MaxEnteringCount)
		{
			m_EnteringCount = m_MaxEnteringCount;
			return true;
		}
		return false;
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
		m_EnteringCount = 0;
		for (int i = 0; i < m_EntryPoint.Count; i++)
		{
			m_isEntering[i] = false;
		}
		m_isSleeping = false;
	}

	public void Finish(int index)
	{
		m_EnteringCount--;
		m_isEntering[index] = false;
		m_isSleeping = false;
	}

	protected override void Awake()
	{
		base.Awake();
		m_EnteringCount = 0;
		for (int i = 0; i < m_EntryPoint.Count; i++)
		{
			m_isEntering.Add(false);
		}
		m_isSleeping = false;
	}

	public void EmmitDustParticle(int index)
	{
		if (m_dustParticle != null && m_dustParticle[index] != null)
		{
			m_dustParticle[index].Play();
		}
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		if (m_isSleeping)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_MaxEnteringCount; i++)
		{
			if (!m_isEntering[i])
			{
				Vector3 vector2 = RevisionTurn(m_EntryPoint[i]);
				if ((vector2 - vector).sqrMagnitude > 0.2f)
				{
					return null;
				}
				bool flag = true;
				flag = m_EnteringCount != 0 || Random.Range(0f, 100f) < diveParsent;
				m_EnteringCount++;
				m_isEntering[i] = true;
				m_isSleeping = !flag;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.jumpPoint = RevisionTurn(m_JumpPoint[i]);
				routineParam.exitPoint = RevisionTurn(m_ExitPoint[i]);
				routineParam.minPlayTime = minPlayTime;
				routineParam.maxPlayTime = maxPlayTime;
				if (flag)
				{
					routineParam.actionStartTiming = diveStartTiming;
					routineParam.actionTime = diveTime;
					routineParam.actionPoint = RevisionTurn(divePoint[i]);
					routineParam.situpTime = diveSitupTime;
					routineParam.action2StartTiming = diveAnimeSwitchTiming;
					routineParam.diveJumpHeight = diveJumpHeight;
					routineParam.diveLandingOffset = diveLandingOffset[i];
					routineParam.actionType = ActionType.Dive;
				}
				else
				{
					routineParam.sleepPoint = m_SleepPoint[i];
					routineParam.thresholdPointReachTime = m_ThresholdPointReachTime;
					routineParam.sitTime = m_SitTime;
					routineParam.jumpPointHigh = m_JumpPositionHigh[i];
					routineParam.jumpCountMax = m_JumpCountMAX;
					routineParam.jumpCountMin = m_JumpCountMIN;
					routineParam.termCountMax = m_TermCountMAX;
					routineParam.termCountMin = m_TermCountMIN;
					routineParam.actionType = ActionType.Sleep;
				}
				routineParam.index = i;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public void OpenDoor()
	{
		m_CloseDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(false);
		});
		m_OpenDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(true);
		});
	}

	public void CloseDoor()
	{
		if (!IsBusy())
		{
			m_CloseDoorObjects.ForEach((GameObject o) =>
			{
				o.SetActive(true);
			});
			m_OpenDoorObjects.ForEach((GameObject o) =>
			{
				o.SetActive(false);
			});
		}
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
