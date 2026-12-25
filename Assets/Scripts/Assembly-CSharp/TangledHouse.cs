using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TangledHouse : DecopartsManager
{
	public enum ActionType
	{
		TO_ROPE = 0,
		RIDE = 1,
		TO_IN = 2,
		WAIT = 3,
		LOOKON = 4,
		TO_ROOF = 5,
		SLEEP = 6,
		TO_TOP = 7,
		TO_EXIT_POINT = 8,
		TO_EXIT = 9,
		END = 10
	}

	[Serializable]
	public class RoutineParam : ICloneable
	{
		public int characterIndex;

		public int useMask;

		public Vector3 entryPoint;

		public Vector3 ropeStartPoint;

		public Vector3 ropeEndPoint;

		public Vector3 doorStartPoint;

		public Vector3 doorThreshouldPoint;

		public Vector3 doorEndPoint;

		public Vector3 lookOnStartPoint;

		public Vector3 lookOnThreshouldPoint;

		public Vector3 lookOnEndPoint;

		public Vector3 toRoofStartPoint;

		public Vector3 toRoofThreshouldPoint;

		public Vector3 toRoofEndPoint;

		public List<Vector3> sleepThrethouldPoints;

		public Vector3 sleepPoint;

		public Vector3 exitStartPoint;

		public float flipStartTime;

		public Vector3 exitThrethouldPoint;

		public Vector3 exitEndPoint;

		public object Clone()
		{
			RoutineParam routineParam = (RoutineParam)MemberwiseClone();
			RoutineParam routineParam2 = new RoutineParam();
			routineParam2.flipStartTime = routineParam.flipStartTime;
			return routineParam2;
		}
	}

	[SerializeField]
	private List<GameObject> m_CloseDoorObjects;

	[SerializeField]
	private List<GameObject> m_OpenDoorObjects;

	[SerializeField]
	private List<Vector3> m_EntryPoints;

	public float m_WaitTimeBeforeRope = 0.5f;

	public float m_WaitTimeBeforeDoor = 0.5f;

	public float m_WaitTimeLookOn = 2f;

	public float m_WaitTimeAfterLookOn = 2f;

	public float m_ActionTimeToRoofThrethould = 1f;

	public float m_ActionTimeSleep = 1f;

	public float m_ToDoorJumpVector = 1.7f;

	public float m_ToExitJumpVector = 3f;

	public float m_ToExitJumpTimeOffset;

	public float m_MinSleepTime = 1f;

	public float m_MaxSleepTime = 1f;

	[SerializeField]
	private List<RoutineParam> m_Params = new List<RoutineParam>();

	private int m_UseMask;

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
	}

	protected override void Awake()
	{
		base.Awake();
		m_UseMask = 0;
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
			if (!IsBusyByEntryPoint(i))
			{
				Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					RoutineParam routineParam = (RoutineParam)m_Params[i].Clone();
					routineParam.characterIndex = i;
					routineParam.useMask = 1 << i;
					routineParam.entryPoint = TransformPoint(m_EntryPoints[i]);
					routineParam.ropeStartPoint = TransformPoint(m_Params[i].ropeStartPoint);
					routineParam.ropeEndPoint = TransformPoint(m_Params[i].ropeEndPoint);
					routineParam.doorStartPoint = TransformPoint(m_Params[i].doorStartPoint);
					routineParam.doorThreshouldPoint = TransformPoint(m_Params[i].doorThreshouldPoint);
					routineParam.doorEndPoint = TransformPoint(m_Params[i].doorEndPoint);
					routineParam.lookOnStartPoint = TransformPoint(m_Params[i].lookOnStartPoint);
					routineParam.lookOnThreshouldPoint = TransformPoint(m_Params[i].lookOnThreshouldPoint);
					routineParam.lookOnEndPoint = TransformPoint(m_Params[i].lookOnEndPoint);
					routineParam.toRoofStartPoint = TransformPoint(m_Params[i].toRoofStartPoint);
					routineParam.toRoofThreshouldPoint = TransformPoint(m_Params[i].toRoofThreshouldPoint);
					routineParam.toRoofEndPoint = TransformPoint(m_Params[i].toRoofEndPoint);
					routineParam.sleepThrethouldPoints = TransformPoint(m_Params[i].sleepThrethouldPoints.ToArray()).ToList();
					routineParam.sleepPoint = TransformPoint(m_Params[i].sleepPoint);
					routineParam.exitStartPoint = TransformPoint(m_Params[i].exitStartPoint);
					routineParam.flipStartTime = m_Params[i].flipStartTime;
					routineParam.exitThrethouldPoint = TransformPoint(m_Params[i].exitThrethouldPoint);
					routineParam.exitEndPoint = TransformPoint(m_Params[i].exitEndPoint);
					m_UseMask |= routineParam.useMask;
					return CreateParam(CharacterState.Decoparts_TangledHouse, routineParam);
				}
			}
		}
		return null;
	}

	public void PlayTapAnimation()
	{
		if (!IsBusy() && GetComponent<Animation>().GetClip("DecopartsTap") != null)
		{
			GetComponent<Animation>().Play("DecopartsTap");
		}
	}
}
