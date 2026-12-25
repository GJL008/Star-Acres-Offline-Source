using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class NorthEuroHouse : DecopartsManager
{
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
	}

	[SerializeField]
	protected Vector3 m_EntryPoint;

	[SerializeField]
	protected Vector3 m_ThresholdPoint;

	[SerializeField]
	protected Vector3 m_StayPoint;

	[SerializeField]
	protected GameObject m_CloseDoorObject;

	[SerializeField]
	protected GameObject m_OpenDoorObject;

	[SerializeField]
	protected float m_ThresholdPointReachTime = 0.8f;

	[SerializeField]
	protected float m_StayPointReachTime = 0.8f;

	[SerializeField]
	protected float m_StayAnimTime = 0.8f;

	[SerializeField]
	protected int m_MaxEnteringCount = 2;

	[SerializeField]
	protected int m_MinStayCount = 3;

	[SerializeField]
	protected int m_MaxStayCount = 5;

	[SerializeField]
	protected float m_ExitRoomInterval = 1f;

	[SerializeField]
	protected CharacterState changeState = CharacterState.Decoparts_DecoHouse;

	[SerializeField]
	protected GameObject m_LightUpWindow;

	[SerializeField]
	protected GameObject m_LightDownWindow;

	protected int m_EnteringCount;

	private int m_OpenDoorRequestCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	private static List<NorthEuroHouse> decoHouses = new List<NorthEuroHouse>();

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
		decoHouses.Add(this);
	}

	private void OnDestroy()
	{
		decoHouses.Remove(this);
	}

	public static NorthEuroHouse GetRandomDecoHouse()
	{
		if (decoHouses.Count == 0)
		{
			return null;
		}
		NorthEuroHouse[] array = decoHouses.Where((NorthEuroHouse house) =>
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
			routineParam.stayPoint = RevisionTurn(m_StayPoint);
			routineParam.thresholdPointReachTime = m_ThresholdPointReachTime;
			routineParam.stayPointReachTime = m_StayPointReachTime;
			routineParam.stayAnimTime = m_StayAnimTime;
			routineParam.minStayCount = m_MinStayCount;
			routineParam.maxStayCount = m_MaxStayCount;
			return CreateParam(changeState, routineParam);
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
		ToggleLightUp();
	}

	public void ResetDoor()
	{
		m_OpenDoorRequestCount = 0;
		m_CloseDoorObject.SetActive(true);
		m_OpenDoorObject.SetActive(false);
		if (m_LightDownWindow != null && m_LightUpWindow != null)
		{
			m_LightUpWindow.SetActive(false);
			m_LightDownWindow.SetActive(true);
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

	public virtual void PlayAnimation()
	{
		if (!IsAnimating() && !IsLockingAnimation())
		{
			int num = Random.Range(0, GetComponent<Animation>().GetClipCount() - 1);
			GetComponent<Animation>().Play("DecoTreeHouse" + num);
		}
	}

	public virtual void ToggleLightUp()
	{
		if (m_LightDownWindow != null && m_LightUpWindow != null)
		{
			m_LightUpWindow.SetActive(IsBusy());
			m_LightDownWindow.SetActive(!IsBusy());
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
