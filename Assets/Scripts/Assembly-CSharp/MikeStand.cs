using UnityEngine;

public class MikeStand : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public float actionTime;

		public float singTime;

		public float actionStartTiming;

		public float action2StartTiming;

		public int useFlag;

		public float minSingTime;

		public float maxSingTime;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] singPoints;

	[SerializeField]
	private float[] singTimes;

	[SerializeField]
	private float[] singStartTimings;

	[SerializeField]
	private float minSingTime = 5f;

	[SerializeField]
	private float maxSingTime = 10f;

	private int used;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Sing;

	[SerializeField]
	private ParticleSystem singParticle;

	public void EmmitDustParticle()
	{
	}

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
				bool flag = i < singPoints.Length && singPoints[i] != Vector3.zero;
				routineParam.actionStartTiming = singStartTimings[i];
				routineParam.actionTime = singTimes[i];
				routineParam.singTime = singTimes[i];
				routineParam.actionPoint = RevisionTurn(singPoints[i]);
				routineParam.entryPoint = vector2;
				routineParam.useFlag = num;
				routineParam.minSingTime = minSingTime;
				routineParam.maxSingTime = maxSingTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
