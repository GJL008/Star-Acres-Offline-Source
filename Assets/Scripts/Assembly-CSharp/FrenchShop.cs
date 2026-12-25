using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FrenchShop : DecopartsManager
{
	public enum ActionType
	{
		ENTERING_RIGHT = 0,
		ENTERING_LEFT = 1,
		RIDE_RIGHT = 2,
		RIDE_LEFT = 3
	}

	[Serializable]
	public class EnteringAndToRight : ICloneable
	{
		public List<Vector3> toDoorPoints;

		public List<Vector3> thresholdPoints;

		public List<Vector3> toStayPoints;

		public int minActionCount = 3;

		public int maxActionCount = 5;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class EnteringAndToLeft : ICloneable
	{
		public List<Vector3> toDoorPoints;

		public List<Vector3> thresholdPoints;

		public List<Vector3> toStayPoints;

		public int minActionCount = 3;

		public int maxActionCount = 5;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class Riding : ICloneable
	{
		public List<Vector3> landingPoints;

		public List<Vector3> runPoints;

		public int minActionCount = 2;

		public int maxActionCount = 5;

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

		public EnteringAndToRight enteringRightParams;

		public EnteringAndToLeft enteringLeftParams;

		public Riding ridingParams;
	}

	private static int MAX_ENTERING_RIGHT_COUNT = 1;

	private static int MAX_ENTERING_LEFT_COUNT = 1;

	private static int MAX_RIDING_COUNT = 3;

	private static int MAX_ACTION_COUNT = MAX_ENTERING_RIGHT_COUNT + MAX_ENTERING_LEFT_COUNT + MAX_RIDING_COUNT;

	[SerializeField]
	private float m_ExitRoomInterval = 1f;

	[SerializeField]
	private List<Vector3> m_EntryPoints;

	[SerializeField]
	private EnteringAndToRight m_EnteringAndToRightParam;

	[SerializeField]
	private EnteringAndToLeft m_EnteringAndToLeftParam;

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

	private static List<FrenchShop> decoHouses = new List<FrenchShop>();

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

	public static FrenchShop GetRandomDecoHouse()
	{
		if (decoHouses.Count == 0)
		{
			return null;
		}
		FrenchShop[] array = decoHouses.Where((FrenchShop house) =>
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
				if (i < MAX_ENTERING_RIGHT_COUNT)
				{
					routineParam.actionType = ActionType.ENTERING_RIGHT;
					routineParam.enteringRightParams = (EnteringAndToRight)m_EnteringAndToRightParam.Clone();
					routineParam.enteringRightParams.toDoorPoints = TransformPointList(routineParam.enteringRightParams.toDoorPoints);
					routineParam.enteringRightParams.thresholdPoints = TransformPointList(routineParam.enteringRightParams.thresholdPoints);
					routineParam.enteringRightParams.toStayPoints = TransformPointList(routineParam.enteringRightParams.toStayPoints);
				}
				else if (i < MAX_ENTERING_RIGHT_COUNT + MAX_ENTERING_LEFT_COUNT)
				{
					routineParam.actionType = ActionType.ENTERING_LEFT;
					routineParam.enteringLeftParams = (EnteringAndToLeft)m_EnteringAndToLeftParam.Clone();
					routineParam.enteringLeftParams.toDoorPoints = TransformPointList(routineParam.enteringLeftParams.toDoorPoints);
					routineParam.enteringLeftParams.thresholdPoints = TransformPointList(routineParam.enteringLeftParams.thresholdPoints);
					routineParam.enteringLeftParams.toStayPoints = TransformPointList(routineParam.enteringLeftParams.toStayPoints);
				}
				else if (i < MAX_ENTERING_RIGHT_COUNT + MAX_ENTERING_LEFT_COUNT + MAX_RIDING_COUNT)
				{
					routineParam.actionType = ActionType.RIDE_RIGHT;
					routineParam.ridingParams = (Riding)m_RidingParam.Clone();
					routineParam.ridingParams.landingPoints = TransformPointList(routineParam.ridingParams.landingPoints);
					routineParam.ridingParams.runPoints = TransformPointList(routineParam.ridingParams.runPoints);
				}
				m_UseMask |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_FrenchShop, routineParam);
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
