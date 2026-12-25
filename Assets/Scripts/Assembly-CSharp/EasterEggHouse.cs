using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class EasterEggHouse : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 thresholdPoint;

		public Vector3 stayPoint;

		public float thresholdPointReachTime;

		public float stayPointReachTime;

		public float stayAnimTime;

		public float jumpSpeed;

		public float jumpHeight;

		public int useFlag;

		public int minStayCount;

		public int maxStayCount;
	}

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_ThresholdPoint;

	[SerializeField]
	private Vector3 m_LandingPoint;

	[SerializeField]
	private Vector3 m_JumpPoint;

	[SerializeField]
	private Vector3[] m_StayPoints;

	[SerializeField]
	private Vector3[] m_Stairs;

	[SerializeField]
	private GameObject m_CloseDoorObject;

	[SerializeField]
	private GameObject m_OpenDoorObject;

	[SerializeField]
	private float m_ThresholdPointReachTime = 0.8f;

	[SerializeField]
	private float m_StayPointReachTime = 0.8f;

	[SerializeField]
	private float m_StayAnimTime = 0.8f;

	[SerializeField]
	private float m_JumpSpeed = 0.8f;

	[SerializeField]
	private float m_JumpHeight = 0.8f;

	[SerializeField]
	private int m_MaxEnteringCount = 2;

	[SerializeField]
	private int m_MinStayCount = 3;

	[SerializeField]
	private int m_MaxStayCount = 4;

	[SerializeField]
	private float m_ExitRoomInterval = 1f;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_EasterEggHouse;

	private int m_OpenDoorRequestCount;

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	private int used;

	private static List<EasterEggHouse> decoHouses = new List<EasterEggHouse>();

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

	public void Finish(int useFlag)
	{
		m_EnteringCount--;
		used &= ~useFlag;
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
		m_EnteringCount = 0;
		decoHouses.Add(this);
	}

	public Vector3[] getStairsPos()
	{
		Vector3[] array = new Vector3[m_Stairs.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = TransformPoint(m_Stairs[i]);
		}
		return array;
	}

	public Vector3 getLandingPosition()
	{
		return TransformPoint(m_LandingPoint);
	}

	public Vector3 getJumpPosition()
	{
		return TransformPoint(m_JumpPoint);
	}

	private void OnDestroy()
	{
		decoHouses.Remove(this);
	}

	public static EasterEggHouse GetRandomDecoHouse()
	{
		if (decoHouses.Count == 0)
		{
			return null;
		}
		EasterEggHouse[] array = decoHouses.Where((EasterEggHouse house) =>
		{
			if (house == null || house.objManager == null)
			{
				return false;
			}
			return house.objManager.IsFixed() && !house.IsAllBusy();
		}).ToArray();
		if (array.Length <= 0)
		{
			return null;
		}
		return array[Random.Range(0, array.Length)];
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(m_EntryPoint);
		for (int i = 0; i < m_MaxEnteringCount; i++)
		{
			int num = 1 << i;
			if ((num & used) == 0)
			{
				if ((vector2 - vector).sqrMagnitude > 0.2f)
				{
					return null;
				}
				used |= num;
				m_EnteringCount++;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.thresholdPoint = RevisionTurn(m_ThresholdPoint);
				routineParam.stayPoint = RevisionTurn(m_StayPoints[i]);
				routineParam.thresholdPointReachTime = m_ThresholdPointReachTime;
				routineParam.stayPointReachTime = m_StayPointReachTime;
				routineParam.stayAnimTime = m_StayAnimTime;
				routineParam.jumpSpeed = m_JumpSpeed;
				routineParam.jumpHeight = m_JumpHeight;
				routineParam.useFlag = num;
				routineParam.minStayCount = m_MinStayCount;
				routineParam.maxStayCount = m_MaxStayCount;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public void RequestLockAnimation(bool isLock)
	{
		if (isLock)
		{
			m_LockRequestCount++;
		}
		else
		{
			m_LockRequestCount--;
		}
	}

	public void OpenDoor()
	{
		m_CloseDoorObject.SetActive(false);
		m_OpenDoorObject.SetActive(true);
		m_OpenDoorRequestCount++;
	}

	public void CloseDoor()
	{
		m_OpenDoorRequestCount--;
		if (m_OpenDoorRequestCount == 0)
		{
			m_CloseDoorObject.SetActive(true);
			m_OpenDoorObject.SetActive(false);
		}
	}

	public void ResetDoor()
	{
		m_OpenDoorRequestCount = 0;
		m_CloseDoorObject.SetActive(true);
		m_OpenDoorObject.SetActive(false);
	}

	public bool CanExitRoom()
	{
		if (Time.time - m_LastExitTime > m_ExitRoomInterval)
		{
			m_LastExitTime = Time.time;
			return true;
		}
		return false;
	}

	public void PlayTapAnimation()
	{
		if (!IsAnimating() && !IsLockingAnimation())
		{
			if (GetComponent<Animation>().GetClip("DecopartsTap") != null)
			{
				GetComponent<Animation>().Play("DecopartsTap");
			}
			if (GetComponent<Animation>().GetClip("DecopartsTap2") != null)
			{
				GetComponent<Animation>().Play("DecopartsTap2");
			}
		}
	}

	public void PlayAnimation()
	{
		if (!IsAnimating() && !IsLockingAnimation())
		{
			int num = Random.Range(0, GetComponent<Animation>().GetClipCount() - 1);
			GetComponent<Animation>().Play("DecoTreeHouse" + num);
		}
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	private bool IsLockingAnimation()
	{
		return m_LockRequestCount > 0;
	}
}
