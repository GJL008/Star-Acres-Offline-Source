using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TallHouse : DecopartsManager
{
	public enum ActionType
	{
		RIDE = 0,
		ENTERING = 1
	}

	[Serializable]
	public class EnteringParams
	{
		public Vector3 m_ThresholdPoint;

		public Vector3 m_StayPoint;

		public int m_MinStayCount = 3;

		public int m_MaxStayCount = 5;

		public float stayAnimTime = 0.8f;
	}

	[Serializable]
	public class RideParams
	{
		public List<Vector3> m_LandingPoints;

		public List<Vector3> m_SleepPoints;

		public List<Vector3> m_SitPoints;

		public int m_MinSleepSec = 10;

		public int m_MaxSleepSec = 30;

		public float m_SitTime = 0.5f;

		public float m_SitStartTiming = 0.5f;
	}

	public class RoutineParam
	{
		public ActionType actionType;

		public int useMask;

		public Vector3 entryPoint;

		public Vector3 thresholdPoint;

		public Vector3 stayPoint;

		public int minStayCount;

		public int maxStayCount;

		public float stayAnimTime;

		public Vector3 landingPoint;

		public Vector3 sleepPoint;

		public Vector3 sitPoint;

		public int minSleepSec = 10;

		public int maxSleepSec = 30;

		public float sitTime = 0.5f;

		public float sitStartTiming = 0.5f;
	}

	[SerializeField]
	private List<Vector3> m_EntryPoints;

	[SerializeField]
	private EnteringParams m_EnteringParams;

	[SerializeField]
	private RideParams m_RideParams;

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

	private static List<TallHouse> decoHouses = new List<TallHouse>();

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

	public static TallHouse GetRandomDecoHouse()
	{
		if (decoHouses.Count == 0)
		{
			return null;
		}
		TallHouse[] array = decoHouses.Where((TallHouse house) =>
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
					routineParam.thresholdPoint = TransformPoint(m_EnteringParams.m_ThresholdPoint);
					routineParam.stayPoint = TransformPoint(m_EnteringParams.m_StayPoint);
					routineParam.stayAnimTime = m_EnteringParams.stayAnimTime;
					routineParam.minStayCount = m_EnteringParams.m_MinStayCount;
					routineParam.maxStayCount = m_EnteringParams.m_MaxStayCount;
					break;
				case 2:
				case 3:
					routineParam.actionType = ActionType.RIDE;
					routineParam.landingPoint = TransformPoint(m_RideParams.m_LandingPoints[i - MAX_ENTERING_COUNT]);
					routineParam.sleepPoint = TransformPoint(m_RideParams.m_SleepPoints[i - MAX_ENTERING_COUNT]);
					routineParam.sitPoint = TransformPoint(m_RideParams.m_SitPoints[i - MAX_ENTERING_COUNT]);
					routineParam.minSleepSec = m_RideParams.m_MinSleepSec;
					routineParam.maxSleepSec = m_RideParams.m_MaxSleepSec;
					routineParam.sitTime = m_RideParams.m_SitTime;
					routineParam.sitStartTiming = m_RideParams.m_SitStartTiming;
					break;
				}
				routineParam.useMask = 1 << i;
				m_UseMask |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_TallHouse, routineParam);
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
			int num = UnityEngine.Random.Range(0, GetComponent<Animation>().GetClipCount() - 1);
			GetComponent<Animation>().Play("DecoTallHouse" + num);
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

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	private bool IsLockingAnimation()
	{
		return m_LockRequestCount > 0;
	}
}
