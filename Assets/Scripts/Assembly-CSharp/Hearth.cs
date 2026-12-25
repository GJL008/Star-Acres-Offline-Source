using UnityEngine;

public class Hearth : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public Vector3 middlePoint;

		public float actionTime;

		public float situpTime;

		public float actionStartTiming;

		public float action2StartTiming;

		public int useFlag;

		public float minSitTime;

		public float maxSitTime;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] middlePoints;

	[SerializeField]
	public Vector3[] sitPoints;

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
	private CharacterState changeState = CharacterState.Decoparts_Hearth;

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
		used = 0;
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
				routineParam.actionStartTiming = sitStartTimings[i];
				routineParam.actionTime = sitTimes[i];
				routineParam.situpTime = sitTimes[i];
				routineParam.actionPoint = RevisionTurn(sitPoints[i]);
				routineParam.entryPoint = vector2;
				routineParam.middlePoint = RevisionTurn(middlePoints[i]);
				routineParam.useFlag = num;
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
