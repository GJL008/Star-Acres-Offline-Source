using System.Collections.Generic;
using UnityEngine;

public class BigPuddle : DecopartsManager
{
	public class RoutineParam
	{
		public int index;

		public int useFlag;

		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 actionPoint;

		public float minActionTime;

		public float maxActionTime;

		public float colorAlphaSpeed;

		public GameObject ripple;

		public Vector3 ripplePoint;

		public Vector3 ripplePoint1;

		public Vector3 ripplePoint2;

		public Vector3 ripplePoint3;

		public Vector3 ripplePoint4;

		public Vector3 ripplePoint5;
	}

	[SerializeField]
	private Vector3[] m_EntryPoint;

	[SerializeField]
	private Vector3[] m_MiddlePoint;

	[SerializeField]
	private Vector3[] m_ActionPoint;

	[SerializeField]
	private float[] m_MinActionTime;

	[SerializeField]
	private float[] m_MaxActionTime;

	[SerializeField]
	private float m_ColorAlphaSpeed = 0.5f;

	[SerializeField]
	private GameObject ripple;

	[SerializeField]
	private Vector3 ripplePoint;

	[SerializeField]
	private Vector3 ripplePoint1;

	[SerializeField]
	private Vector3 ripplePoint2;

	[SerializeField]
	private Vector3 ripplePoint3;

	[SerializeField]
	private Vector3 ripplePoint4;

	[SerializeField]
	private Vector3 ripplePoint5;

	[SerializeField]
	private List<exSpriteAnimation> m_RippleAnimations;

	private int used;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoint);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return used == (1 << m_EntryPoint.Length) - 1;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << entryPointIndex) & used) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
		if (used == 0)
		{
			StopAllRippleAnimation();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoint.Length; i++)
		{
			int num = 1 << i;
			if ((num & used) == 0)
			{
				Vector3 vector2 = GetEntryPoints()[i];
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					used |= num;
					RoutineParam routineParam = new RoutineParam();
					routineParam.index = i;
					routineParam.useFlag = num;
					routineParam.entryPoint = vector2;
					routineParam.middlePoint = RevisionTurn(m_MiddlePoint[i]);
					routineParam.actionPoint = RevisionTurn(m_ActionPoint[i]);
					routineParam.minActionTime = m_MinActionTime[i];
					routineParam.maxActionTime = m_MaxActionTime[i];
					routineParam.colorAlphaSpeed = m_ColorAlphaSpeed;
					routineParam.ripple = ripple;
					routineParam.ripplePoint = RevisionTurn(ripplePoint);
					routineParam.ripplePoint1 = RevisionTurn(ripplePoint1);
					routineParam.ripplePoint2 = RevisionTurn(ripplePoint2);
					routineParam.ripplePoint3 = RevisionTurn(ripplePoint3);
					routineParam.ripplePoint4 = RevisionTurn(ripplePoint4);
					routineParam.ripplePoint5 = RevisionTurn(ripplePoint5);
					return CreateParam(CharacterState.Decoparts_BigPuddle, routineParam);
				}
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public void PlayRippleAnimation(int index)
	{
		if (m_RippleAnimations[index] != null)
		{
			m_RippleAnimations[index].gameObject.SetActive(true);
			m_RippleAnimations[index].Play(m_RippleAnimations[index].defaultAnimation.name);
		}
	}

	public void StopRippleAnimation(int index)
	{
		if (m_RippleAnimations[index] != null)
		{
			m_RippleAnimations[index].Stop();
			m_RippleAnimations[index].gameObject.SetActive(false);
		}
	}

	public void StopAllRippleAnimation()
	{
		if (m_RippleAnimations == null)
		{
			return;
		}
		foreach (exSpriteAnimation rippleAnimation in m_RippleAnimations)
		{
			rippleAnimation.Stop();
			rippleAnimation.gameObject.SetActive(false);
		}
	}
}
