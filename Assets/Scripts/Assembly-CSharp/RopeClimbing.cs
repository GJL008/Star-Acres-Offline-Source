using System;
using UnityEngine;

public class RopeClimbing : DecopartsManager
{
	[Serializable]
	public class ActionPointParam
	{
		public Vector3 EntryPoint;

		[SerializeField]
		private Vector3[] m_toActionPoints;

		[SerializeField]
		private Vector3 m_actionPoint;

		[SerializeField]
		private CLIMBING_DIRECTION m_direction;

		public Vector3[] ToActionPoints
		{
			get
			{
				return m_toActionPoints;
			}
		}

		public Vector3 ActionPoint
		{
			get
			{
				return m_actionPoint;
			}
		}

		public CLIMBING_DIRECTION Direction
		{
			get
			{
				return m_direction;
			}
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

		public CLIMBING_DIRECTION direction;
	}

	public enum CLIMBING_DIRECTION
	{
		LEFT = 0,
		RIGHT = 1
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	private ActionPointParam[] m_actionPointParam;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private CharacterState nextCharacterState = CharacterState.Decoparts_RopeClimbing;

	private Vector3[] entryPointsArray;

	public SoundManager.SE m_actionSE;

	private int m_UseMask;

	public Vector3[] EntryPointsArray
	{
		get
		{
			if (entryPointsArray == null)
			{
				int num = m_actionPointParam.Length;
				entryPointsArray = new Vector3[num];
				for (int i = 0; i < num; i++)
				{
					entryPointsArray[i] = m_actionPointParam[i].EntryPoint;
				}
			}
			return entryPointsArray;
		}
	}

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(EntryPointsArray);
	}

	public override bool IsBusy()
	{
		return m_UseMask != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && m_UseMask != 0) || (simultaneousUse && m_UseMask == (1 << m_actionPointParam.Length) - 1);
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
		for (int i = 0; i < m_actionPointParam.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(m_actionPointParam[i].EntryPoint);
			int num = 1 << i;
			if ((num & m_UseMask) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				m_UseMask |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.useFlag = num;
				routineParam.entryPoint = TransformPoint(m_actionPointParam[i].EntryPoint);
				routineParam.toActionPoints = TransformPoint(m_actionPointParam[i].ToActionPoints);
				routineParam.actionPoint = TransformPoint(m_actionPointParam[i].ActionPoint);
				routineParam.exitPoint = TransformPoint(m_ExitPoint);
				routineParam.direction = m_actionPointParam[i].Direction;
				return CreateParam(nextCharacterState, routineParam);
			}
		}
		return null;
	}
}
