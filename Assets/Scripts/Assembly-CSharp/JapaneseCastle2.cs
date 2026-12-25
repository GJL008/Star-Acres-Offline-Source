using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class JapaneseCastle2 : DecopartsManager
{
	public enum ActionType
	{
		RIDE = 0,
		ENTERING = 1
	}

	[Serializable]
	public class EnteringParams
	{
		public List<Vector3> m_ThresholdPoints;

		public Vector3 m_StayPoint;

		public int m_MinStayCount = 3;

		public int m_MaxStayCount = 5;

		public float stayAnimTime = 0.8f;
	}

	[Serializable]
	public class RideParams
	{
		public List<Vector3> m_LandingPoints;

		public Vector3 m_SleepPoint;

		public int m_MinSleepSec = 10;

		public int m_MaxSleepSec = 30;
	}

	public class RoutineParam
	{
		public ActionType actionType;

		public int useMask;

		public Vector3 entryPoint;

		public Vector3[] thresholdPoints;

		public Vector3 stayPoint;

		public int minStayCount;

		public int maxStayCount;

		public float stayAnimTime;

		public Vector3[] landingPoints;

		public Vector3 sleepPoint;

		public int minSleepSec = 10;

		public int maxSleepSec = 30;
	}

	[SerializeField]
	private List<Vector3> m_EntryPoints;

	[SerializeField]
	private EnteringParams m_EnteringParam;

	[SerializeField]
	private List<RideParams> m_RideParams;

	[SerializeField]
	private float m_ExitRoomInterval = 1f;

	private static readonly int MAX_ENTERING_COUNT = 2;

	private static readonly int MAX_RIDE_COUNT = 2;

	private static readonly int MAX_ACTION_COUNT = MAX_ENTERING_COUNT + MAX_RIDE_COUNT;

	[SerializeField]
	private List<GameObject> m_CloseDoorObjects;

	[SerializeField]
	private List<GameObject> m_OpenDoorObjects;

	[SerializeField]
	private List<GameObject> m_LightOnObjects;

	[SerializeField]
	private List<GameObject> m_LightOffObjects;

	[SerializeField]
	private List<LegacyParticleEmitter> m_SmokeParticles;

	private int m_OpenDoorRequestCount;

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	private int m_UseMask;

	private readonly string DOOR_ANIME_NAME = "_door";

	private readonly string DOOR_OPEN = "_open";

	private readonly string DOOR_CLOSE = "_close";

	private readonly string DOOR_TURN = "___turn";

	private static List<JapaneseCastle2> decoHouses = new List<JapaneseCastle2>();

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints.ToArray());
	}

	public override bool IsBusy()
	{
		return m_UseMask != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_EntryPoints.Count) - 1;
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
		m_EnteringCount--;
		SetLight(false);
		SetSmog(false);
	}

	protected override void Awake()
	{
		base.Awake();
		m_UseMask = 0;
		m_EnteringCount = 0;
		decoHouses.Add(this);
	}

	private void OnDestroy()
	{
		decoHouses.Remove(this);
	}

	public static JapaneseCastle2 GetRandomDecoHouse()
	{
		if (decoHouses.Count == 0)
		{
			return null;
		}
		JapaneseCastle2[] array = decoHouses.Where((JapaneseCastle2 house) =>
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
		return array[UnityEngine.Random.Range(0, array.Length)];
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < MAX_ACTION_COUNT; i++)
		{
			if (IsBusyByEntryPoint(i))
			{
				continue;
			}
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(m_EntryPoints[i]);
				switch (i)
				{
				case 0:
				case 1:
					m_EnteringCount++;
					routineParam.actionType = ActionType.ENTERING;
					routineParam.thresholdPoints = TransformPoint(m_EnteringParam.m_ThresholdPoints);
					routineParam.stayPoint = TransformPoint(m_EnteringParam.m_StayPoint);
					routineParam.stayAnimTime = m_EnteringParam.stayAnimTime;
					routineParam.minStayCount = m_EnteringParam.m_MinStayCount;
					routineParam.maxStayCount = m_EnteringParam.m_MaxStayCount;
					break;
				case 2:
				case 3:
					routineParam.actionType = ActionType.RIDE;
					routineParam.landingPoints = TransformPoint(m_RideParams[i - MAX_ENTERING_COUNT].m_LandingPoints);
					routineParam.sleepPoint = TransformPoint(m_RideParams[i - MAX_ENTERING_COUNT].m_SleepPoint);
					routineParam.minSleepSec = m_RideParams[i - MAX_ENTERING_COUNT].m_MinSleepSec;
					routineParam.maxSleepSec = m_RideParams[i - MAX_ENTERING_COUNT].m_MaxSleepSec;
					break;
				}
				routineParam.useMask = 1 << i;
				m_UseMask |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_JapaneseCastle2, routineParam);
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
		m_CloseDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(false);
		});
		m_OpenDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(true);
		});
		m_OpenDoorRequestCount++;
	}

	public void CloseDoor()
	{
		m_OpenDoorRequestCount--;
		if (m_OpenDoorRequestCount == 0)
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

	public void ResetDoor()
	{
		m_OpenDoorRequestCount = 0;
		m_CloseDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(true);
		});
		m_OpenDoorObjects.ForEach((GameObject o) =>
		{
			o.SetActive(false);
		});
		SetLightForce(false);
		SetSmogForce(false);
	}

	public void SetLight(bool isEnable)
	{
		if (isEnable)
		{
			m_LightOnObjects.ForEach((GameObject o) =>
			{
				o.SetActive(true);
			});
			m_LightOffObjects.ForEach((GameObject o) =>
			{
				o.SetActive(false);
			});
		}
		else if (!isEnable && m_EnteringCount == 0)
		{
			m_LightOnObjects.ForEach((GameObject o) =>
			{
				o.SetActive(false);
			});
			m_LightOffObjects.ForEach((GameObject o) =>
			{
				o.SetActive(true);
			});
		}
	}

	private void SetLightForce(bool isEnable)
	{
		m_LightOnObjects.ForEach((GameObject o) =>
		{
			o.SetActive(isEnable);
		});
		m_LightOffObjects.ForEach((GameObject o) =>
		{
			o.SetActive(!isEnable);
		});
	}

	public void SetSmog(bool isEnable)
	{
		m_SmokeParticles.ForEach((LegacyParticleEmitter smoke) =>
		{
			if (isEnable)
			{
				smoke.emit = true;
			}
			else if (!isEnable && m_EnteringCount == 0)
			{
				smoke.emit = false;
			}
		});
	}

	private void SetSmogForce(bool isEnable)
	{
		m_SmokeParticles.ForEach((LegacyParticleEmitter smoke) =>
		{
			smoke.emit = isEnable;
		});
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
	}

	public void PlayAnimation()
	{
	}

	public bool IsAnimating()
	{
		return false;
	}

	private bool IsLockingAnimation()
	{
		return m_LockRequestCount > 0;
	}
}
