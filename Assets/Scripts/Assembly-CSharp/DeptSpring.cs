using System.Collections.Generic;
using UnityEngine;

public class DeptSpring : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 actionPoint;

		public Vector3 exitPoint;

		public float minActionTime;

		public float maxActionTime;

		public int index;

		public int useMask;
	}

	[SerializeField]
	private List<Vector3> m_EntryPoint;

	[SerializeField]
	private List<Vector3> m_MiddlePoint;

	[SerializeField]
	private List<Vector3> m_ActionPoint;

	[SerializeField]
	private List<Vector3> m_ExitPoint;

	[SerializeField]
	private List<float> m_MinActionTime;

	[SerializeField]
	private List<float> m_MaxActionTime;

	[SerializeField]
	private exSpriteAnimation m_FrontAnimation;

	[SerializeField]
	private exSpriteAnimation m_BackAnimation;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_DeptSpring;

	private int sits;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoint.ToArray());
	}

	public override bool IsBusy()
	{
		return sits != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_ActionPoint.Count) - 1;
		return (sits & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (sits & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
	}

	protected override void Awake()
	{
		base.Awake();
		sits = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoint.Count; i++)
		{
			Vector3 entryPoint = RevisionTurn(m_EntryPoint[i]);
			Vector3 middlePoint = RevisionTurn(m_MiddlePoint[i]);
			Vector3 actionPoint = RevisionTurn(m_ActionPoint[i]);
			Vector3 exitPoint = RevisionTurn(m_ExitPoint[i]);
			int num = 1 << i;
			if ((sits & num) == 0)
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = entryPoint;
				routineParam.middlePoint = middlePoint;
				routineParam.actionPoint = actionPoint;
				routineParam.exitPoint = exitPoint;
				routineParam.minActionTime = m_MinActionTime[i];
				routineParam.maxActionTime = m_MaxActionTime[i];
				routineParam.index = i;
				routineParam.useMask = num;
				sits |= routineParam.useMask;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public bool IsFrontOrBackAnimating()
	{
		return m_FrontAnimation.IsPlaying(m_FrontAnimation.defaultAnimation.name) || m_BackAnimation.IsPlaying(m_BackAnimation.defaultAnimation.name);
	}

	public void PlaySpriteAnimation()
	{
		if (!IsFrontOrBackAnimating())
		{
			m_FrontAnimation.Play(m_FrontAnimation.defaultAnimation.name);
			m_BackAnimation.Play(m_BackAnimation.defaultAnimation.name);
		}
	}

	public void StopSpriteAnimation()
	{
		if (IsFrontOrBackAnimating())
		{
			m_FrontAnimation.Stop();
			m_BackAnimation.Stop();
		}
	}

	public void RequestPlayBGM()
	{
		PlayBGM();
	}

	public void RequestStopBGM()
	{
		StopBGM();
	}
}
