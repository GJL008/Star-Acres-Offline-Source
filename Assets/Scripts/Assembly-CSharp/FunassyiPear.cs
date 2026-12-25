using System.Collections.Generic;
using UnityEngine;

public class FunassyiPear : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 sleepPoint;

		public Vector3 exitPoint;

		public Animation pumpkinBox_LidAnimation;

		public Animation parentAnimation;

		public float sleepingMinTime;

		public float sleepingMaxTime;

		public float closeMinTime;

		public float closeMaxTime;

		public int sleepLibCloseRate;

		public int jumpRate;

		public float funassyiJumpRate;
	}

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_JumpPoint;

	[SerializeField]
	private Vector3 m_SleepPoint;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private Animation PumpkinBox_LidAnimation;

	[SerializeField]
	private Animation ParentAnimation;

	[SerializeField]
	private int m_MaxEnteringCount = 1;

	[SerializeField]
	private float m_SleepingMinTime = 30f;

	[SerializeField]
	private float m_SleepingMaxTime = 60f;

	[SerializeField]
	private int m_CloseMinTime = 10;

	[SerializeField]
	private int m_CloseMaxTime = 20;

	[SerializeField]
	private int m_SleepLibCloseRate = 50;

	[SerializeField]
	private int m_JumpRate = 50;

	[SerializeField]
	private float m_FunassyiJumpRate = 0.3f;

	[SerializeField]
	protected List<SoundManager.SE> tapSE;

	[SerializeField]
	protected List<SoundManager.SE> actionSE;

	[SerializeField]
	private Renderer objectRenderer;

	private CharacterState changeState = CharacterState.Decoparts_FunassyiPear;

	private Vector3 LidDefaultLocalPosition = new Vector3(0f, 1.5f, -0.08f);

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
	}

	protected override void Awake()
	{
		base.Awake();
		m_EnteringCount = 0;
	}

	public override void TapAction()
	{
		int index = Random.Range(0, tapSE.Count);
		EL_Singleton<SoundManager>.GetInstance().Play(tapSE[index]);
	}

	public void PlaySE()
	{
		int index = Random.Range(0, actionSE.Count);
		if (objectRenderer.isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(actionSE[index]);
		}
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
			routineParam.exitPoint = RevisionTurn(m_ExitPoint);
			routineParam.pumpkinBox_LidAnimation = PumpkinBox_LidAnimation;
			routineParam.sleepingMinTime = m_SleepingMinTime;
			routineParam.sleepingMaxTime = m_SleepingMaxTime;
			routineParam.sleepLibCloseRate = m_SleepLibCloseRate;
			routineParam.jumpRate = m_JumpRate;
			routineParam.closeMinTime = m_CloseMinTime;
			routineParam.closeMaxTime = m_CloseMaxTime;
			routineParam.parentAnimation = ParentAnimation;
			return CreateParam(changeState, routineParam);
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public void LidSetDefault()
	{
		ParentAnimation.Stop();
		PumpkinBox_LidAnimation.Stop();
		PumpkinBox_LidAnimation.transform.localPosition = LidDefaultLocalPosition;
		PumpkinBox_LidAnimation.transform.rotation = Quaternion.Euler(Vector3.zero);
	}
}
