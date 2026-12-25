using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TeaRoom : DecopartsManager
{
	public enum ActionType
	{
		RIDE = 0,
		SIT = 1,
		ENTERING = 2
	}

	[Serializable]
	public class Sitting : ICloneable
	{
		public Vector3 thresholdPoint;

		public Vector3 sitPoint;

		public Vector3 windowFromPoint;

		public Vector3 windowThresholdPoint;

		public Vector3 windowToPoint;

		public int minViewSec = 10;

		public int maxViewSec = 30;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class Entering : ICloneable
	{
		public Vector3 thresholdPoint;

		public Vector3 stayPoint;

		public Vector3 teaPoint;

		public int minStaySec = 3;

		public int maxStaySec = 5;

		public float sitTime = 0.1f;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class Riding : ICloneable
	{
		public Vector3 thresholdPoint;

		public Vector3 stayPoint;

		public Vector3 teaPoint;

		public int minSleepSec = 10;

		public int maxSleepSec = 30;

		public float sitTime = 0.1f;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	public class RoutineParam
	{
		public int index;

		public int useMask;

		public Vector3 entryPoint;

		public ActionType actionType;

		public Sitting sittingParams;

		public Entering enteringParams;

		public Riding ridingParams;
	}

	[SerializeField]
	private static int MAX_SITTING_COUNT = 1;

	[SerializeField]
	private static int MAX_ENTERING_COUNT = 1;

	[SerializeField]
	private static int MAX_RIDING_COUNT = 0;

	private static int MAX_ACTION_COUNT = MAX_SITTING_COUNT + MAX_ENTERING_COUNT + MAX_RIDING_COUNT;

	[SerializeField]
	private float m_ExitRoomInterval = 1f;

	[SerializeField]
	private List<Vector3> m_EntryPoints;

	[SerializeField]
	private Sitting m_SittingParam;

	[SerializeField]
	private Entering m_EnteringParam;

	[SerializeField]
	private Riding m_RidingParam;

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
	private List<GameObject> m_CloseWindowObjects;

	[SerializeField]
	private List<GameObject> m_OpenWindowObjects;

	[SerializeField]
	private Animation m_DoorAnimation;

	private int m_OpenDoorRequestCount;

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	private int m_UseMask;

	private readonly string DOOR_ANIME_NAME = "_Door";

	private readonly string DOOR_OPEN = "_Open";

	private readonly string DOOR_CLOSE = "_Close";

	private readonly string DOOR_TURN = "___turn";

	private static List<TeaRoom> decoHouses = new List<TeaRoom>();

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

	public static TeaRoom GetRandomDecoHouse()
	{
		if (decoHouses.Count == 0)
		{
			return null;
		}
		TeaRoom[] array = decoHouses.Where((TeaRoom house) =>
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
		for (int i = 0; i < m_EntryPoints.Count; i++)
		{
			if (IsBusyByEntryPoint(i))
			{
				continue;
			}
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.useMask = 1 << i;
				routineParam.entryPoint = TransformPoint(m_EntryPoints[i]);
				switch (i)
				{
				case 0:
					routineParam.actionType = ActionType.ENTERING;
					routineParam.enteringParams = (Entering)m_EnteringParam.Clone();
					routineParam.enteringParams.thresholdPoint = TransformPoint(routineParam.enteringParams.thresholdPoint);
					routineParam.enteringParams.stayPoint = TransformPoint(routineParam.enteringParams.stayPoint);
					routineParam.enteringParams.teaPoint = TransformPoint(routineParam.enteringParams.teaPoint);
					break;
				case 1:
					routineParam.actionType = ActionType.SIT;
					routineParam.sittingParams = (Sitting)m_SittingParam.Clone();
					routineParam.sittingParams.thresholdPoint = TransformPoint(routineParam.sittingParams.thresholdPoint);
					routineParam.sittingParams.sitPoint = TransformPoint(routineParam.sittingParams.sitPoint);
					break;
				}
				m_UseMask |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_TeaRoom, routineParam);
			}
		}
		return null;
	}

	public override bool IsAnimationEnable()
	{
		return !IsBusy();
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
		string doorAnimationName = base.transform.name + DOOR_ANIME_NAME + DOOR_OPEN;
		if (objManager.TurnFlag)
		{
			doorAnimationName += DOOR_TURN;
		}
		if (!m_DoorAnimation.isPlaying)
		{
			m_DoorAnimation.Play(doorAnimationName);
			m_OpenDoorRequestCount++;
			yield return null;
		}
		while (m_DoorAnimation.IsPlaying(doorAnimationName))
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
			string doorAnimationName = base.transform.name + DOOR_ANIME_NAME + DOOR_CLOSE;
			if (objManager.TurnFlag)
			{
				doorAnimationName += DOOR_TURN;
			}
			if (!m_DoorAnimation.isPlaying)
			{
				m_DoorAnimation.Play(doorAnimationName);
				yield return null;
			}
		}
		yield return null;
	}

	public void ResetDoor()
	{
		m_OpenDoorRequestCount = 0;
		m_DoorAnimation.Stop();
		m_DoorAnimation.transform.localPosition = Vector3.zero;
		SetLightForce(false);
		SetSmogForce(false);
	}

	public void OpenWindow()
	{
		m_CloseWindowObjects.ForEach((GameObject o) =>
		{
			o.SetActive(false);
		});
		m_OpenWindowObjects.ForEach((GameObject o) =>
		{
			o.SetActive(true);
		});
	}

	public void CloseWindow()
	{
		m_CloseWindowObjects.ForEach((GameObject o) =>
		{
			o.SetActive(true);
		});
		m_OpenWindowObjects.ForEach((GameObject o) =>
		{
			o.SetActive(false);
		});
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

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	private bool IsLockingAnimation()
	{
		return m_LockRequestCount > 0;
	}
}
