using System;
using UnityEngine;

public class HalloweenCoffin : DecopartsManager
{
	[Serializable]
	public class State
	{
		public int OpenSleep = 30;

		public int CloseSleep = 30;

		public int Jump = 30;

		public int Peep = 30;

		public int Surprise = 30;
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 sleepPoint;

		public Vector3 peepPoint;

		public Vector3 exitPoint;

		public Animation ghost;

		public Animation coffinLib;

		public Animation parent;

		public float openSleepMinTime;

		public float openSleepMaxTime;

		public float closeSleepMinTime;

		public float closeSleepMaxTime;

		public int openSleepStateRate;

		public int closeSleepStateRate;

		public int jumpStateRate;

		public int peepStateRate;

		public int surpliseStateRate;
	}

	[SerializeField]
	private bool __DebugShowEntryPoint;

	[SerializeField]
	private bool __DebugShowJumpPoint;

	[SerializeField]
	private bool __DebugShowSleepPoint;

	[SerializeField]
	private bool __DebugShowPeepPoint;

	[SerializeField]
	private bool __DebugShowExitPoint;

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_JumpPoint;

	[SerializeField]
	private Vector3 m_SleepPoint;

	[SerializeField]
	private Vector3 m_PeepPoint;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private Animation GhostAnimation;

	[SerializeField]
	private Animation LidAnimation;

	[SerializeField]
	private Animation ParentAnimation;

	[SerializeField]
	private int m_MaxEnteringCount = 1;

	[SerializeField]
	private float m_CloseSleepMinTime = 30f;

	[SerializeField]
	private float m_CloseSleepMaxTime = 60f;

	[SerializeField]
	private float m_OpenSleepMinTime = 10f;

	[SerializeField]
	private float m_OpenSleepMaxTime = 20f;

	[SerializeField]
	private State m_State = new State();

	private CharacterState changeState = CharacterState.Decoparts_HalloweenCoffin;

	private Vector3 LidDefaultLocalPosition;

	private Vector3 GhostDefaultLocalPosition;

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(new Vector3[1] { m_EntryPoint });
	}

	public override bool IsBusy()
	{
		return m_EnteringCount > 0;
	}

	public override bool IsAllBusy()
	{
		return m_EnteringCount >= m_MaxEnteringCount;
	}

	public override bool IsBusyByEntryPoint(int i)
	{
		return IsAllBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish()
	{
		m_EnteringCount--;
		LidSetDefault();
		GhostSetDefault();
	}

	protected override void Awake()
	{
		base.Awake();
		m_EnteringCount = 0;
		LidDefaultLocalPosition = LidAnimation.transform.localPosition;
		GhostDefaultLocalPosition = GhostAnimation.transform.localPosition;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(m_EntryPoint);
		int num = 0;
		if (num < m_MaxEnteringCount)
		{
			if ((vector2 - vector).sqrMagnitude > 0.2f)
			{
				return null;
			}
			m_EnteringCount++;
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = vector2;
			routineParam.jumpPoint = RevisionTurn(m_JumpPoint);
			routineParam.sleepPoint = RevisionTurn(m_SleepPoint);
			routineParam.peepPoint = RevisionTurn(m_PeepPoint);
			routineParam.exitPoint = RevisionTurn(m_ExitPoint);
			routineParam.coffinLib = LidAnimation;
			routineParam.parent = ParentAnimation;
			routineParam.ghost = GhostAnimation;
			routineParam.openSleepMinTime = m_CloseSleepMinTime;
			routineParam.openSleepMaxTime = m_CloseSleepMaxTime;
			routineParam.closeSleepMinTime = m_OpenSleepMinTime;
			routineParam.closeSleepMaxTime = m_OpenSleepMaxTime;
			routineParam.openSleepStateRate = m_State.OpenSleep;
			routineParam.closeSleepStateRate = m_State.CloseSleep;
			routineParam.jumpStateRate = m_State.Jump;
			routineParam.peepStateRate = m_State.Peep;
			routineParam.surpliseStateRate = m_State.Surprise;
			return CreateParam(changeState, routineParam);
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	private void LidSetDefault()
	{
		LidAnimation.transform.localPosition = LidDefaultLocalPosition;
		LidAnimation.transform.rotation = Quaternion.Euler(Vector3.zero);
	}

	private void GhostSetDefault()
	{
		GhostAnimation.transform.localPosition = GhostDefaultLocalPosition;
		GhostAnimation.transform.GetComponent<exSprite>().color = new Color(1f, 1f, 1f, 0f);
		GhostAnimation.transform.Find("CoffinGhost").transform.GetComponent<exSprite>().color = new Color(1f, 1f, 1f, 0f);
	}
}
