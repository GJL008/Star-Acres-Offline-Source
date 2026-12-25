using UnityEngine;

public class PaletteSeat : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public Vector3 middlePoint;

		public Vector3 centerPoint;

		public Vector3 tumblePoint;

		public Vector3 slipPoint;

		public Vector3 exitPoint;

		public int useFlag;

		public float minSitTime;

		public float maxSitTime;
	}

	[SerializeField]
	private bool simultaneousUse = true;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] sitPoints;

	[SerializeField]
	public Vector3[] middlePoints;

	[SerializeField]
	public Vector3 m_CenterPoint;

	[SerializeField]
	public Vector3 m_ExitPoint;

	[SerializeField]
	public Vector3 m_SlipPoint;

	[SerializeField]
	public Vector3 m_TumblePoint;

	[SerializeField]
	public exSprite m_Paint;

	[SerializeField]
	public PaletteSeat_paint m_Timer;

	[SerializeField]
	private float[] sitTimes;

	[SerializeField]
	private float[] sitStartTimings;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	private int used;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_PaletteSeat;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && used != 0) || (simultaneousUse && used == (1 << entryPoints.Length) - 1);
	}

	public override bool IsPlayingAnimation()
	{
		return (!simultaneousUse) ? IsBusy() : IsAllBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return ((1 << entryPointIndex) & used) != 0;
		}
		return used != 0;
	}

	protected override void Awake()
	{
		base.Awake();
		m_Paint.gameObject.SetActive(false);
		used = 0;
	}

	public void SetPaint(int index)
	{
		m_Paint.gameObject.SetActive(true);
		m_Timer.SetFlagAndColor(index);
	}

	public int GetMixedColorCount()
	{
		return m_Timer.GetMixedColorCount();
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
	}

	protected override Param IsUsable(Character chara)
	{
		if (!simultaneousUse && used != 0)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((num & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.actionPoint = TransformPoint(sitPoints[i]);
				routineParam.entryPoint = TransformPoint(entryPoints[i]);
				routineParam.middlePoint = TransformPoint(middlePoints[i]);
				routineParam.centerPoint = TransformPoint(m_CenterPoint);
				routineParam.tumblePoint = TransformPoint(m_TumblePoint);
				routineParam.slipPoint = TransformPoint(m_SlipPoint);
				routineParam.exitPoint = TransformPoint(m_ExitPoint);
				routineParam.useFlag = num;
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
