using UnityEngine;

public class Spring : DecopartsManager
{
	public enum ActionType
	{
		Sit = 0
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 exitPoint;

		public Vector3 actionPoint;

		public ActionType actionType;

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
	public Vector3[] jumpPoints;

	[SerializeField]
	public Vector3[] exitPoints;

	[SerializeField]
	public Vector3[] sitPoints;

	[SerializeField]
	private float[] sitTimes;

	[SerializeField]
	private float[] sitStartTimings;

	[SerializeField]
	public float minSitTime = 5f;

	[SerializeField]
	public float maxSitTime = 10f;

	[SerializeField]
	public GameObject springBody;

	[SerializeField]
	public float timeScale = 0.5f;

	[SerializeField]
	public float angle;

	[SerializeField]
	public float angularSpeed;

	[SerializeField]
	public float exitAngular = 3f;

	[SerializeField]
	public float exitAngularSpeed = 5f;

	[SerializeField]
	public float maxSwingSpeed = 30f;

	[SerializeField]
	public float swingAccele = 10f;

	[SerializeField]
	public float swingCoefficient = 1.2f;

	[SerializeField]
	public float charaCoefficient = 1.2f;

	[SerializeField]
	public float firstSwingSpeed = 10f;

	[SerializeField]
	public float maxSwingAngle = 60f;

	[SerializeField]
	public float swingOffset = 1.2f;

	private int used;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Spring;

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
			Vector3 jumpPoint = RevisionTurn(jumpPoints[i]);
			Vector3 exitPoint = RevisionTurn(exitPoints[i]);
			int num = 1 << i;
			if ((num & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				bool flag = true;
				bool flag2 = i < sitPoints.Length && sitPoints[i] != Vector3.zero;
				if (flag2)
				{
					flag = flag2;
				}
				if (flag)
				{
					routineParam.actionStartTiming = sitStartTimings[i];
					routineParam.actionTime = sitTimes[i];
					routineParam.situpTime = sitTimes[i];
					routineParam.actionPoint = RevisionTurn(sitPoints[i]);
					routineParam.entryPoint = vector2;
					routineParam.jumpPoint = jumpPoint;
					routineParam.exitPoint = exitPoint;
					routineParam.actionType = ActionType.Sit;
				}
				routineParam.useFlag = num;
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
