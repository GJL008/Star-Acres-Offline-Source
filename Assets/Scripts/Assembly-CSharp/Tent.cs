using UnityEngine;

public class Tent : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 thresholdPoint;

		public Vector3 slidingEndPoint;

		public Vector3 stayPoint;

		public Vector3 tentExitPoint;

		public Vector3 exitPoint;

		public Vector3 crouchPoint;

		public float thresholdPointReachTime;

		public float stayPointReachTime;

		public float stayAnimTime;

		public float crouchTime;

		public float crouchWaitTime;
	}

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_ThresholdPoint;

	[SerializeField]
	private Vector3 m_SlidingEndPoint;

	[SerializeField]
	private Vector3 m_StayPoint;

	[SerializeField]
	private Vector3 m_TentExitPoint;

	[SerializeField]
	private Vector3 m_CrouchPoint;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private GameObject m_CloseDoorObject;

	[SerializeField]
	private GameObject m_OpenDoorObject;

	[SerializeField]
	private float m_ThresholdPointReachTime = 0.05f;

	[SerializeField]
	private float m_CrouchTime = 0.05f;

	[SerializeField]
	private float m_CrouchWaitTime = 0.05f;

	[SerializeField]
	private float m_StayAnimTime = 2f;

	[SerializeField]
	private int m_MaxEnteringCount = 1;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Tent;

	private int m_EnteringCount;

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
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = vector2;
			routineParam.thresholdPoint = RevisionTurn(m_ThresholdPoint);
			routineParam.slidingEndPoint = RevisionTurn(m_SlidingEndPoint);
			routineParam.stayPoint = RevisionTurn(m_StayPoint);
			routineParam.exitPoint = RevisionTurn(m_ExitPoint);
			routineParam.tentExitPoint = RevisionTurn(m_TentExitPoint);
			routineParam.crouchPoint = RevisionTurn(m_CrouchPoint);
			routineParam.thresholdPointReachTime = m_ThresholdPointReachTime;
			routineParam.stayAnimTime = m_StayAnimTime;
			routineParam.crouchTime = m_CrouchTime;
			routineParam.crouchWaitTime = m_CrouchWaitTime;
			return CreateParam(changeState, routineParam);
		}
		return null;
	}

	public void OpenDoor()
	{
		m_CloseDoorObject.SetActive(false);
		m_OpenDoorObject.SetActive(true);
	}

	public void CloseDoor()
	{
		m_CloseDoorObject.SetActive(true);
		m_OpenDoorObject.SetActive(false);
	}

	public void ResetDoor()
	{
		m_CloseDoorObject.SetActive(false);
		m_OpenDoorObject.SetActive(true);
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}
}
