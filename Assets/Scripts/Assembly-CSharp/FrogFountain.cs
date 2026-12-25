using System.Collections.Generic;
using UnityEngine;

public class FrogFountain : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 actionPoint;

		public Vector3 exitPoint;

		public Vector3 sitPoint;

		public float sitTime;

		public float sitStartTiming;

		public bool splash;

		public int useMask;

		public float minActionTime;

		public float maxActionTime;
	}

	[SerializeField]
	private List<Vector3> m_EntryPoints;

	[SerializeField]
	private List<Vector3> m_MiddlePoints;

	[SerializeField]
	private List<Vector3> m_ActionPoints;

	[SerializeField]
	private List<Vector3> m_ExitPoints;

	[SerializeField]
	private Vector3 m_SitPoint;

	private int sits;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_FrogFountain;

	[SerializeField]
	private float m_SitTime = 0.8f;

	[SerializeField]
	private float m_SitStartTimiing = 0.7f;

	[SerializeField]
	private float m_SideSitTime = 0.8f;

	[SerializeField]
	private float m_SideSitStartTiming = 0.7f;

	[SerializeField]
	private float m_MinActionTime = 10f;

	[SerializeField]
	private float m_MaxActionTime = 15f;

	[SerializeField]
	private bool isSplash = true;

	[SerializeField]
	private exSpriteAnimation m_WaterAnimation;

	[SerializeField]
	private exSpriteAnimation m_SplashAnimation;

	[SerializeField]
	private exSpriteAnimation m_FountainAnimation;

	private readonly string WATER_ANIM_NAME = "FrogFountain_Water";

	private readonly string SPLASH_ANIM_NAME = "FrogFountain_Splash";

	private readonly string FOUNTAIN_ANIM_NAME = "FrogFountain_Fountain";

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints.ToArray());
	}

	public override bool IsBusy()
	{
		return sits != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << m_ActionPoints.Count) - 1;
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

	protected override void Awake()
	{
		base.Awake();
		sits = 0;
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Count; i++)
		{
			Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
			int num = 1 << i;
			if ((sits & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				if (i == 0 && isSplash)
				{
					bool flag = m_ActionPoints.Count / 2 == i;
					routineParam.sitStartTiming = ((!flag) ? m_SideSitStartTiming : m_SitStartTimiing);
					routineParam.sitTime = ((!flag) ? m_SideSitTime : m_SitTime);
					routineParam.middlePoint = RevisionTurn(m_MiddlePoints[i]);
					routineParam.actionPoint = RevisionTurn(m_ActionPoints[i]);
					routineParam.exitPoint = RevisionTurn(m_ExitPoints[i]);
					routineParam.sitPoint = RevisionTurn(m_SitPoint);
					routineParam.useMask = num;
					routineParam.splash = true;
					routineParam.minActionTime = m_MinActionTime;
					routineParam.maxActionTime = m_MaxActionTime;
				}
				else
				{
					routineParam.sitStartTiming = m_SitStartTimiing;
					routineParam.sitTime = m_SitTime;
					routineParam.middlePoint = RevisionTurn(m_MiddlePoints[i]);
					routineParam.actionPoint = RevisionTurn(m_ActionPoints[i]);
					routineParam.exitPoint = RevisionTurn(m_ExitPoints[i]);
					routineParam.useMask = num;
					routineParam.splash = false;
					routineParam.minActionTime = m_MinActionTime;
					routineParam.maxActionTime = m_MaxActionTime;
				}
				sits |= routineParam.useMask;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public void PlayWaterAnimation()
	{
		if (m_WaterAnimation != null)
		{
			m_WaterAnimation.gameObject.SetActive(true);
			m_WaterAnimation.Play(WATER_ANIM_NAME);
		}
	}

	public void PlaySplashAnimation()
	{
		if (m_SplashAnimation != null)
		{
			m_SplashAnimation.gameObject.SetActive(true);
			m_SplashAnimation.Play(SPLASH_ANIM_NAME);
		}
	}

	public void PlayFountainAnimation()
	{
		if (m_FountainAnimation != null)
		{
			m_FountainAnimation.gameObject.SetActive(true);
			m_FountainAnimation.Play(FOUNTAIN_ANIM_NAME);
		}
	}

	public void StopAnimation()
	{
		m_WaterAnimation.Stop();
		m_WaterAnimation.gameObject.SetActive(false);
		m_SplashAnimation.Stop();
		m_SplashAnimation.gameObject.SetActive(false);
	}

	public bool IsPlaySpriteAnimation()
	{
		return m_WaterAnimation.IsPlaying(WATER_ANIM_NAME);
	}
}
