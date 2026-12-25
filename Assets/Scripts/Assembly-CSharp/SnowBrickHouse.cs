using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SnowBrickHouse : DecopartsManager
{
	public enum AnimeState
	{
		EnteringHouse = 0,
		Sliding = 1
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 thresholdPoint;

		public Vector3 stayPoint;

		public float thresholdPointReachTime;

		public float stayPointReachTime;

		public float stayAnimTime;

		public int minStayCount;

		public int maxStayCount;

		public AnimeState state;
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_ThresholdPoints;

	[SerializeField]
	private Vector3[] m_StayPoints;

	[SerializeField]
	private GameObject m_CloseDoorObject;

	[SerializeField]
	private GameObject m_OpenDoorObject;

	[SerializeField]
	private GameObject m_LightOnObject;

	[SerializeField]
	private GameObject m_LightOffObject;

	[SerializeField]
	private float m_ThresholdPointReachTime = 0.8f;

	[SerializeField]
	private float m_StayPointReachTime = 0.8f;

	[SerializeField]
	private float m_StayAnimTime = 0.8f;

	[SerializeField]
	private int m_MaxEnteringCount = 2;

	[SerializeField]
	private int m_MinStayCount = 3;

	[SerializeField]
	private int m_MaxStayCount = 5;

	[SerializeField]
	private float m_ExitRoomInterval = 1f;

	[SerializeField]
	private int m_AdditionalPlayableNyanko = 1;

	[SerializeField]
	public Vector3 m_RoofPoint;

	[SerializeField]
	private Vector3[] m_RouteToGoBehindTheHouse;

	[SerializeField]
	public Vector3 m_WaitPoint;

	[SerializeField]
	private Vector3[] m_SliderRoute;

	[SerializeField]
	private float[] m_SlideTime;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_SnowBrickHouse;

	private int m_OpenDoorRequestCount;

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	private bool WaitForOtherSlideEnd;

	private static List<SnowBrickHouse> decoHouses = new List<SnowBrickHouse>();

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return m_EnteringCount > 0;
	}

	public override bool IsAllBusy()
	{
		return m_EnteringCount >= m_MaxEnteringCount + m_AdditionalPlayableNyanko;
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
		SetLight(false);
	}

	protected override void Awake()
	{
		base.Awake();
		m_EnteringCount = 0;
		WaitForOtherSlideEnd = false;
		decoHouses.Add(this);
	}

	private void OnDestroy()
	{
		decoHouses.Remove(this);
	}

	public static SnowBrickHouse GetRandomDecoHouse()
	{
		if (decoHouses.Count == 0)
		{
			return null;
		}
		SnowBrickHouse[] array = decoHouses.Where((SnowBrickHouse house) =>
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
		for (int i = 0; i < m_MaxEnteringCount + m_AdditionalPlayableNyanko; i++)
		{
			if (i >= m_EnteringCount)
			{
				Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
				if ((vector2 - vector).sqrMagnitude > 0.2f)
				{
					return null;
				}
				m_EnteringCount++;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.thresholdPoint = RevisionTurn(m_ThresholdPoints[i]);
				routineParam.stayPoint = RevisionTurn(m_StayPoints[i]);
				routineParam.thresholdPointReachTime = m_ThresholdPointReachTime;
				routineParam.stayPointReachTime = m_StayPointReachTime;
				routineParam.stayAnimTime = m_StayAnimTime;
				routineParam.minStayCount = m_MinStayCount;
				routineParam.maxStayCount = m_MaxStayCount;
				if (i < m_MaxEnteringCount)
				{
					routineParam.state = AnimeState.EnteringHouse;
				}
				else
				{
					routineParam.state = AnimeState.Sliding;
				}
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

	public void SetLight(bool flag, bool ForceToTurnOff = false)
	{
		if (flag)
		{
			m_LightOnObject.SetActive(true);
			m_LightOffObject.SetActive(false);
		}
		else if (!flag && m_EnteringCount == 0)
		{
			m_LightOnObject.SetActive(false);
			m_LightOffObject.SetActive(true);
		}
		if (ForceToTurnOff)
		{
			m_EnteringCount = 0;
			m_LightOnObject.SetActive(false);
			m_LightOffObject.SetActive(true);
		}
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
			GetComponent<Animation>().Play("DecoHouse" + num);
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

	public Vector3[] GetRouteForBehindTheHouse()
	{
		Vector3[] array = new Vector3[m_RouteToGoBehindTheHouse.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = TransformPoint(m_RouteToGoBehindTheHouse[i]);
		}
		return array;
	}

	public Vector3 GetRoofPoint()
	{
		return TransformPoint(m_RoofPoint);
	}

	public Vector3 GetWaitPoint()
	{
		return TransformPoint(m_WaitPoint);
	}

	public bool SemaphoreForSlide(bool flag)
	{
		if (!flag)
		{
			WaitForOtherSlideEnd = false;
			return true;
		}
		if (WaitForOtherSlideEnd)
		{
			return false;
		}
		WaitForOtherSlideEnd = true;
		return true;
	}

	public Vector3[] GetSLideRoute()
	{
		Vector3[] array = new Vector3[m_SliderRoute.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = TransformPoint(m_SliderRoute[i]);
		}
		return array;
	}

	public float[] GetSlideTime()
	{
		if (m_SlideTime.Length != m_SliderRoute.Length - 1)
		{
			Debug.LogError(" Array Length is not matched");
			return null;
		}
		return m_SlideTime;
	}

	public Vector3 GetExitPoint()
	{
		return TransformPoint(m_ExitPoint);
	}
}
