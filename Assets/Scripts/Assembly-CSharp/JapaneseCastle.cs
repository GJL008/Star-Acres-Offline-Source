using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class JapaneseCastle : DecopartsManager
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

		public int m_MinSleepSec = 10;

		public int m_MaxSleepSec = 30;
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

		public int minSleepSec = 10;

		public int maxSleepSec = 30;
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

	[SerializeField]
	private Animation m_OpenDoorAnimation;

	private int m_OpenDoorRequestCount;

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	private int m_UseMask;

	private readonly string DOOR_ANIME_NAME = "_door";

	private readonly string DOOR_OPEN = "_open";

	private readonly string DOOR_CLOSE = "_close";

	private readonly string DOOR_TURN = "___turn";

	private static List<JapaneseCastle> decoHouses = new List<JapaneseCastle>();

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

	public static JapaneseCastle GetRandomDecoHouse()
	{
		if (decoHouses.Count == 0)
		{
			return null;
		}
		JapaneseCastle[] array = decoHouses.Where((JapaneseCastle house) =>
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
					routineParam.minSleepSec = m_RideParams.m_MinSleepSec;
					routineParam.maxSleepSec = m_RideParams.m_MaxSleepSec;
					break;
				}
				routineParam.useMask = 1 << i;
				m_UseMask |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_JapaneseCastle, routineParam);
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

	public void ResetDoor()
	{
		m_OpenDoorRequestCount = 0;
		m_OpenDoorAnimation.Stop();
		m_OpenDoorAnimation.transform.localPosition = Vector3.zero;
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
			GetComponent<Animation>().Play("DecoHouse" + num);
		}
	}

	public IEnumerator PlayOpenDoorAnimation()
	{
		string doorAnimationName = base.transform.name + DOOR_OPEN + DOOR_ANIME_NAME;
		if (objManager.TurnFlag)
		{
			doorAnimationName += DOOR_TURN;
		}
		if (!m_OpenDoorAnimation.isPlaying)
		{
			m_OpenDoorAnimation.Play(doorAnimationName);
			m_OpenDoorRequestCount++;
			yield return null;
		}
		while (m_OpenDoorAnimation.IsPlaying(doorAnimationName))
		{
			yield return null;
		}
		yield return null;
	}

	public IEnumerator PlayCloseDoorAnimation()
	{
		m_OpenDoorRequestCount--;
		if (m_OpenDoorRequestCount == 0)
		{
			string doorAnimationName = base.transform.name + DOOR_CLOSE + DOOR_ANIME_NAME;
			if (objManager.TurnFlag)
			{
				doorAnimationName += DOOR_TURN;
			}
			if (!m_OpenDoorAnimation.isPlaying)
			{
				m_OpenDoorAnimation.Play(doorAnimationName);
				yield return null;
			}
		}
		yield return null;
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
