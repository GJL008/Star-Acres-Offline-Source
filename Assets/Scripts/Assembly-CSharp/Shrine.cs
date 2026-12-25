using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Shrine : DecopartsManager
{
	public class EditorInfo
	{
		public Vector3 EntryPoint;

		public Vector3[] ToStayPoints;

		public Vector3[] ToExitPoints;

		public Vector3 StayPoint;

		public Vector3 ExitPoint;
	}

	public class RoutineParam
	{
		public bool isEnteringMode;

		public int useMask;

		public Vector3 entryPoint;

		public Vector3[] toStayPoints;

		public Vector3 stayPoint;

		public Vector3[] toExitPoints;

		public Vector3 exitPoint;

		public Vector3 sitPoint;

		public Vector3[] sitThreasholdPoint;

		public int minSitTimeSec;

		public int maxSitTimeSec;

		public float soundLength;
	}

	private static int MAX_NYANKO_COUNT = 5;

	[SerializeField]
	public Vector3[] m_EntryPoints;

	[SerializeField]
	public Vector3[] m_ToStayPoints;

	[SerializeField]
	public Vector3 m_StayPoint;

	[SerializeField]
	public Vector3[] m_ToExitPoints;

	[SerializeField]
	public Vector3 m_ExitPoint;

	[SerializeField]
	private float m_SoundLength = 15f;

	[SerializeField]
	private int m_MaxStandInLineCount = 10;

	[SerializeField]
	private float m_ExitRoomInterval = 1f;

	[SerializeField]
	private Vector3 m_SitPoint;

	[SerializeField]
	private Vector3[] m_SitThreasholdPoints;

	[SerializeField]
	private int m_MinSitTimeSec = 10;

	[SerializeField]
	private int m_MaxSitTimeSec = 30;

	[SerializeField]
	private Animation m_DoorLeft;

	[SerializeField]
	private Animation m_DoorRight;

	private readonly string DOOR_ANIME_NAME = "SlidingDoor";

	private readonly string DOOR_LEFT = "_Left";

	private readonly string DOOR_RIGHT = "_Right";

	private readonly string DOOR_OPEN = "_Open";

	private readonly string DOOR_CLOSE = "_Close";

	private readonly string DOOR_TURN = "___turn";

	private int m_OpenDoorRequestCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	private int m_UseMask;

	private static List<Shrine> decoHouses = new List<Shrine>();

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return m_UseMask != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << MAX_NYANKO_COUNT) - 1;
		return (m_UseMask & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (m_UseMask & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useMask)
	{
		m_UseMask &= ~useMask;
	}

	protected override void Awake()
	{
		base.Awake();
		m_UseMask = 0;
		decoHouses.Add(this);
	}

	protected override void Update()
	{
		base.Update();
		if (objManager != null && !objManager.IsFixed())
		{
			StopBGM();
		}
	}

	private void OnDestroy()
	{
		decoHouses.Remove(this);
	}

	public static Shrine GetRandomDecoHouse()
	{
		if (decoHouses.Count == 0)
		{
			return null;
		}
		Shrine[] array = decoHouses.Where((Shrine house) =>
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
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < MAX_NYANKO_COUNT; i++)
		{
			if (IsBusyByEntryPoint(i))
			{
				continue;
			}
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				switch (i)
				{
				case 0:
				case 1:
				case 2:
				case 3:
					routineParam.isEnteringMode = true;
					break;
				case 4:
				case 5:
					routineParam.isEnteringMode = false;
					break;
				}
				routineParam.entryPoint = RevisionTurn(m_EntryPoints[i]);
				routineParam.toStayPoints = RevisionTurn(m_ToStayPoints);
				routineParam.stayPoint = RevisionTurn(m_StayPoint);
				routineParam.toExitPoints = RevisionTurn(m_ToExitPoints);
				routineParam.exitPoint = RevisionTurn(m_ExitPoint);
				routineParam.soundLength = m_SoundLength;
				routineParam.sitPoint = RevisionTurn(m_SitPoint);
				routineParam.sitThreasholdPoint = RevisionTurn(m_SitThreasholdPoints);
				routineParam.minSitTimeSec = m_MinSitTimeSec;
				routineParam.maxSitTimeSec = m_MaxSitTimeSec;
				routineParam.useMask = 1 << i;
				m_UseMask |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_Shrine, routineParam);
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

	public IEnumerator OpenDoor()
	{
		string leftAnimeName = DOOR_ANIME_NAME + DOOR_LEFT + DOOR_OPEN;
		string rightAnimeName = DOOR_ANIME_NAME + DOOR_RIGHT + DOOR_OPEN;
		if (objManager.TurnFlag)
		{
			leftAnimeName += DOOR_TURN;
			rightAnimeName += DOOR_TURN;
		}
		m_DoorLeft.Play(leftAnimeName);
		m_DoorRight.Play(rightAnimeName);
		m_OpenDoorRequestCount++;
		yield return null;
		while (m_DoorLeft.IsPlaying(leftAnimeName) || m_DoorRight.IsPlaying(rightAnimeName))
		{
			yield return null;
		}
		yield return null;
	}

	public IEnumerator CloseDoor()
	{
		m_OpenDoorRequestCount--;
		if (m_OpenDoorRequestCount == 0)
		{
			string leftAnimeName = DOOR_ANIME_NAME + DOOR_LEFT + DOOR_CLOSE;
			string rightAnimeName = DOOR_ANIME_NAME + DOOR_RIGHT + DOOR_CLOSE;
			if (objManager.TurnFlag)
			{
				leftAnimeName += DOOR_TURN;
				rightAnimeName += DOOR_TURN;
			}
			m_DoorLeft.Play(leftAnimeName);
			m_DoorRight.Play(rightAnimeName);
			yield return null;
			while (m_DoorLeft.IsPlaying(leftAnimeName) || m_DoorRight.IsPlaying(rightAnimeName))
			{
				yield return null;
			}
		}
		yield return null;
	}

	public void ResetDoor()
	{
		m_OpenDoorRequestCount = 0;
		m_DoorLeft.Stop();
		m_DoorLeft.transform.localPosition = Vector3.zero;
		m_DoorRight.Stop();
		m_DoorRight.transform.localPosition = Vector3.zero;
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

	public void ReqPlayBGM()
	{
		PlayBGM();
	}

	public void ReqStopBGM()
	{
		StopBGM();
	}
}
