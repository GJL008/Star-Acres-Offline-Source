using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HouseWithWindow2 : DecopartsManager
{
	public enum ActionType
	{
		RIDE = 0,
		WINDOW = 1,
		ENTERING = 2
	}

	[Serializable]
	public class EnteringAndWindow : ICloneable
	{
		public List<Vector3> toDoorPoints;

		public List<Vector3> thresholdPoints;

		public Vector3 stayPoint;

		public Vector3 windowFromPoint;

		public Vector3 windowThresholdPoint;

		public Vector3 windowToPoint;

		public int minViewSec = 10;

		public int maxViewSec = 30;

		public bool isLieProne;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class Entering : ICloneable
	{
		public List<Vector3> toDoorPoints;

		public List<Vector3> thresholdPoints;

		public Vector3 stayPoint;

		public int minStaySec = 3;

		public int maxStaySec = 5;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class Riding : ICloneable
	{
		public Vector3[] landingPoints;

		public Vector3 sleepPoint;

		public int minSleepSec = 10;

		public int maxSleepSec = 30;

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

		public EnteringAndWindow enteringAndWindowParams;

		public Entering enteringParams;

		public Riding ridingParams;
	}

	[SerializeField]
	private static int MAX_ENTERING_AND_WINDOW_COUNT = 1;

	[SerializeField]
	private static int MAX_ENTERING_COUNT = 2;

	[SerializeField]
	private static int MAX_RIDING_COUNT = 0;

	private static int MAX_ACTION_COUNT = MAX_ENTERING_AND_WINDOW_COUNT + MAX_ENTERING_COUNT + MAX_RIDING_COUNT;

	[SerializeField]
	private float[] offsetOfEachChara = new float[MAX_ACTION_COUNT];

	[SerializeField]
	private float m_ExitRoomInterval = 1f;

	[SerializeField]
	private List<Vector3> m_EntryPoints;

	[SerializeField]
	private EnteringAndWindow m_EnteringAndWindowParam;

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

	private int m_OpenDoorRequestCount;

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	private int m_UseMask;

	private static List<HouseWithWindow2> decoHouses = new List<HouseWithWindow2>();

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

	public static HouseWithWindow2 GetRandomDecoHouse()
	{
		if (decoHouses.Count == 0)
		{
			return null;
		}
		HouseWithWindow2[] array = decoHouses.Where((HouseWithWindow2 house) =>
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
				routineParam.useMask = 1 << i;
				routineParam.entryPoint = TransformPoint(m_EntryPoints[i]);
				if (i < MAX_ENTERING_AND_WINDOW_COUNT)
				{
					routineParam.actionType = ActionType.WINDOW;
					routineParam.enteringAndWindowParams = (EnteringAndWindow)m_EnteringAndWindowParam.Clone();
					routineParam.enteringAndWindowParams.toDoorPoints = AdjustPosList(routineParam.enteringAndWindowParams.toDoorPoints, i);
					routineParam.enteringAndWindowParams.thresholdPoints = AdjustPosList(routineParam.enteringAndWindowParams.thresholdPoints, i);
					routineParam.enteringAndWindowParams.stayPoint = AdjustPos(routineParam.enteringAndWindowParams.stayPoint, i);
					routineParam.enteringAndWindowParams.windowFromPoint = AdjustPos(routineParam.enteringAndWindowParams.windowFromPoint, i);
					routineParam.enteringAndWindowParams.windowThresholdPoint = AdjustPos(routineParam.enteringAndWindowParams.windowThresholdPoint, i);
					routineParam.enteringAndWindowParams.windowToPoint = AdjustPos(routineParam.enteringAndWindowParams.windowToPoint, i);
					routineParam.enteringAndWindowParams.toDoorPoints = TransformPointList(routineParam.enteringAndWindowParams.toDoorPoints);
					routineParam.enteringAndWindowParams.thresholdPoints = TransformPointList(routineParam.enteringAndWindowParams.thresholdPoints);
					routineParam.enteringAndWindowParams.stayPoint = TransformPoint(routineParam.enteringAndWindowParams.stayPoint);
					routineParam.enteringAndWindowParams.windowFromPoint = TransformPoint(routineParam.enteringAndWindowParams.windowFromPoint);
					routineParam.enteringAndWindowParams.windowThresholdPoint = TransformPoint(routineParam.enteringAndWindowParams.windowThresholdPoint);
					routineParam.enteringAndWindowParams.windowToPoint = TransformPoint(routineParam.enteringAndWindowParams.windowToPoint);
				}
				else if (i < MAX_ENTERING_AND_WINDOW_COUNT + MAX_ENTERING_COUNT)
				{
					routineParam.actionType = ActionType.ENTERING;
					routineParam.enteringParams = (Entering)m_EnteringParam.Clone();
					routineParam.enteringParams.toDoorPoints = AdjustPosList(routineParam.enteringParams.toDoorPoints, i);
					routineParam.enteringParams.thresholdPoints = AdjustPosList(routineParam.enteringParams.thresholdPoints, i);
					routineParam.enteringParams.stayPoint = AdjustPos(routineParam.enteringParams.stayPoint, i);
					routineParam.enteringParams.toDoorPoints = TransformPointList(routineParam.enteringParams.toDoorPoints);
					routineParam.enteringParams.thresholdPoints = TransformPointList(routineParam.enteringParams.thresholdPoints);
					routineParam.enteringParams.stayPoint = TransformPoint(routineParam.enteringParams.stayPoint);
				}
				else if (i < MAX_ENTERING_AND_WINDOW_COUNT + MAX_ENTERING_COUNT + MAX_RIDING_COUNT)
				{
					routineParam.actionType = ActionType.RIDE;
					routineParam.ridingParams = (Riding)m_RidingParam.Clone();
					routineParam.ridingParams.landingPoints = AdjustPosArray(routineParam.ridingParams.landingPoints, i);
					routineParam.ridingParams.sleepPoint = AdjustPos(routineParam.ridingParams.sleepPoint, i);
					routineParam.ridingParams.landingPoints = TransformPoint(routineParam.ridingParams.landingPoints);
					routineParam.ridingParams.sleepPoint = TransformPoint(routineParam.ridingParams.sleepPoint);
				}
				m_UseMask |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_HouseWithWindow2, routineParam);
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

	private Vector3 AdjustPos(Vector3 pos, int index)
	{
		float num = 0f;
		if (index < offsetOfEachChara.Length)
		{
			num = offsetOfEachChara.ElementAtOrDefault(index);
		}
		pos.z += num;
		return pos;
	}

	private List<Vector3> AdjustPosList(List<Vector3> posList, int index)
	{
		List<Vector3> list = new List<Vector3>();
		foreach (Vector3 pos in posList)
		{
			list.Add(AdjustPos(pos, index));
		}
		return list;
	}

	private Vector3[] AdjustPosArray(Vector3[] array, int index)
	{
		Vector3[] array2 = new Vector3[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = AdjustPos(array[i], index);
		}
		return array2;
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
