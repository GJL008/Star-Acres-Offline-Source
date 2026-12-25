using UnityEngine;

public class SnowCatsle : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public int useMask;

		public float minActionTime;

		public float maxActionTime;

		public int sleepPro;

		public int minTermCount;

		public int maxTermCount;

		public int minActionCount;

		public int maxActionCount;

		public bool fixedFlag;
	}

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private Vector3[] sitPoints;

	[SerializeField]
	private Vector3[] fixedPoints;

	private int sits;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_SnowCatsle;

	[SerializeField]
	private float sideSitTime = 0.8f;

	[SerializeField]
	private float sideSitStartTiming = 0.7f;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private int sleepPro = 50;

	[SerializeField]
	private int minTermCount = 2;

	[SerializeField]
	private int maxTermCount = 5;

	[SerializeField]
	private int minActionCount = 2;

	[SerializeField]
	private int maxActionCount = 5;

	[SerializeField]
	private float fixedParsent = 0.5f;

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
				bool flag = true;
				bool flag2 = i < sitPoints.Length && sitPoints[i] != Vector3.zero;
				bool flag3 = i < fixedPoints.Length && fixedPoints[i] != Vector3.zero;
				flag = ((!flag2 || !flag3) ? flag2 : (Random.value >= fixedParsent));
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				if (flag)
				{
					routineParam.actionPoint = RevisionTurn(sitPoints[i]);
					routineParam.useMask = num;
					routineParam.minActionTime = minSitTime;
					routineParam.maxActionTime = maxSitTime;
					routineParam.sleepPro = sleepPro;
					routineParam.fixedFlag = false;
				}
				else
				{
					routineParam.actionPoint = RevisionTurn(fixedPoints[i]);
					routineParam.useMask = num;
					routineParam.minActionTime = minSitTime;
					routineParam.maxActionTime = maxSitTime;
					routineParam.minTermCount = minTermCount;
					routineParam.maxTermCount = maxTermCount;
					routineParam.minActionCount = minActionCount;
					routineParam.maxActionCount = maxActionCount;
					routineParam.sleepPro = sleepPro;
					routineParam.fixedFlag = true;
				}
				sits |= routineParam.useMask;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
