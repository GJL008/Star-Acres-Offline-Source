using UnityEngine;

public class Fujisan : DecopartsManager
{
	public class RoutineParam
	{
		public int useFlag;

		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public float waitAppearTime;

		public float waitHideTime;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] actionPoints;

	[SerializeField]
	public float waitAppearTime;

	[SerializeField]
	public float waitHideTime;

	private readonly string ANIME_NAME_SUNLIZE_START = "SunlizeStart";

	private readonly string ANIME_NAME_SUNLIZE_TODEFAULT = "SunlizeToDefault";

	private readonly string ANIME_NAME_SUNLIZE_END = "SunlizeEnd";

	private bool m_HasSunAppeared;

	private int m_UseMask;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return m_UseMask != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && m_UseMask != 0) || (simultaneousUse && m_UseMask == (1 << entryPoints.Length) - 1);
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
		GetComponent<Animation>().Stop();
		GetComponent<Animation>().Play(ANIME_NAME_SUNLIZE_TODEFAULT);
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
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((num & m_UseMask) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				m_UseMask |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.useFlag = num;
				routineParam.entryPoint = TransformPoint(entryPoints[i]);
				routineParam.actionPoint = TransformPoint(actionPoints[i]);
				routineParam.waitAppearTime = waitAppearTime;
				routineParam.waitHideTime = waitHideTime;
				return CreateParam(CharacterState.Decoparts_Fujisan, routineParam);
			}
		}
		return null;
	}

	public bool HasSunAppeared()
	{
		return m_HasSunAppeared;
	}

	public void RequestAppearSunlize()
	{
		if (!m_HasSunAppeared && !GetComponent<Animation>().IsPlaying(ANIME_NAME_SUNLIZE_START))
		{
			GetComponent<Animation>().Play(ANIME_NAME_SUNLIZE_START);
		}
	}

	public void RequestHideSunlize()
	{
		if (m_HasSunAppeared && !GetComponent<Animation>().IsPlaying(ANIME_NAME_SUNLIZE_END))
		{
			GetComponent<Animation>().Play(ANIME_NAME_SUNLIZE_END);
		}
	}

	public void OnAppearSun()
	{
		m_HasSunAppeared = true;
	}

	public void OnHidSun()
	{
		m_HasSunAppeared = false;
	}
}
