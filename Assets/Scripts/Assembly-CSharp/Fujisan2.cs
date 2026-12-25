using System;
using UnityEngine;

public class Fujisan2 : DecopartsManager
{
	[Serializable]
	public class Route : ICloneable
	{
		public Vector3 p;

		public bool front;

		public MoveType moveType;

		public float slideSpeed;

		public float runningSpeed = 1f;

		public bool end;

		public bool reversePoint;

		public bool reverseSuccess;

		public bool reverseLR;

		public float charaRotate;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class RoutineParam
	{
		public int useFlag;

		public Vector3 entryPoint;

		public Vector3[] toActionPoints;

		public Vector3 actionPoint;

		public Vector3 startSlidePoint;

		public Vector3 exitPoint;

		public Route[] slide;

		public MoveType moveType;

		public int climbTiredCount;

		private static Route[] RoutesClone(Route[] routes)
		{
			Route[] array = new Route[routes.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (Route)routes[i].Clone();
			}
			return array;
		}

		public object Clone()
		{
			RoutineParam routineParam = (RoutineParam)MemberwiseClone();
			routineParam.slide = RoutesClone(slide);
			return routineParam;
		}
	}

	public enum MoveType
	{
		Slide = 0
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] m_EntryPoints;

	[SerializeField]
	public Vector3[] m_ToActionPoints;

	[SerializeField]
	public Vector3 m_ActionPoint;

	[SerializeField]
	public Vector3 m_StartSlidePoint;

	[SerializeField]
	public Vector3 m_ExitPoint;

	[SerializeField]
	public int m_ClimbTiredCount;

	[SerializeField]
	public RoutineParam param;

	public Vector3 sitdownOffset;

	public float sitdownTime;

	public float reverseParsent = 100f;

	public float endParsent = 30f;

	private int m_UseMask;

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
		return (!simultaneousUse && m_UseMask != 0) || (simultaneousUse && m_UseMask == (1 << m_EntryPoints.Length) - 1);
	}

	public override bool IsPlayingAnimation()
	{
		return (!simultaneousUse) ? IsBusy() : IsAllBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return ((1 << entryPointIndex) & m_UseMask) != 0;
		}
		return m_UseMask != 0;
	}

	protected override void Awake()
	{
		base.Awake();
		m_UseMask = 0;
	}

	public void OnDecopartsMoving()
	{
	}

	public void Finish(int useFlag)
	{
		m_UseMask &= ~useFlag;
	}

	protected override Param IsUsable(Character chara)
	{
		if (!simultaneousUse && m_UseMask != 0)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			int num = 1 << i;
			if ((num & m_UseMask) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				m_UseMask |= num;
				RoutineParam routineParam = (RoutineParam)param.Clone();
				routineParam.useFlag = num;
				routineParam.entryPoint = TransformPoint(m_EntryPoints[i]);
				routineParam.toActionPoints = TransformPoint(m_ToActionPoints);
				routineParam.actionPoint = TransformPoint(m_ActionPoint);
				routineParam.startSlidePoint = TransformPoint(m_StartSlidePoint);
				routineParam.exitPoint = TransformPoint(m_ExitPoint);
				routineParam.climbTiredCount = m_ClimbTiredCount;
				routineParam.moveType = MoveType.Slide;
				_NormalizeRoutes(routineParam.slide);
				return CreateParam(CharacterState.Decoparts_ClimbMt, routineParam);
			}
		}
		return null;
	}

	private void _NormalizeRoutes(Route[] routes)
	{
		for (int i = 0; i < routes.Length; i++)
		{
			routes[i].p = TransformPoint(routes[i].p);
		}
	}
}
