using UnityEngine;

public class WhiteBench : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitPoint;

		public Vector3 sleepPoint;

		public float sitTime;

		public float sitStartTiming;

		public bool sleep;

		public int useMask;

		public float minActionTime;

		public float maxActionTime;
	}

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private Vector3[] sitPoints;

	[SerializeField]
	private Vector3 sleepPoint;

	private int sits;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Bench;

	[SerializeField]
	private float sitTime = 0.8f;

	[SerializeField]
	private float sitStartTimiing = 0.7f;

	[SerializeField]
	private float sideSitTime = 0.8f;

	[SerializeField]
	private float sideSitStartTiming = 0.7f;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private float minSleepTime = 10f;

	[SerializeField]
	private float maxSleepTime = 15f;

	[SerializeField]
	private bool isSleep = true;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return sits != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << sitPoints.Length) - 1;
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
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((sits & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				if (sits == 0 && Random.Range(0, 100) < chara.Param.CenterSleepOnWhiteBench && isSleep)
				{
					bool flag = sitPoints.Length / 2 == i;
					routineParam.sitStartTiming = ((!flag) ? sideSitStartTiming : sitStartTimiing);
					routineParam.sitTime = ((!flag) ? sideSitTime : sitTime);
					routineParam.sitPoint = RevisionTurn(sitPoints[sitPoints.Length / 2]);
					routineParam.useMask = -1;
					routineParam.sleep = true;
					routineParam.sleepPoint = RevisionTurn(sleepPoint);
					routineParam.minActionTime = minSleepTime;
					routineParam.maxActionTime = maxSleepTime;
				}
				else
				{
					routineParam.sitStartTiming = sitStartTimiing;
					routineParam.sitTime = sitTime;
					routineParam.sitPoint = RevisionTurn(sitPoints[i]);
					routineParam.useMask = num;
					routineParam.sleep = false;
					routineParam.minActionTime = minSitTime;
					routineParam.maxActionTime = maxSitTime;
				}
				sits |= routineParam.useMask;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
