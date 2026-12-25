using UnityEngine;

public class SchoolChairBack : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 actionPoint;

		public Vector3 exitPoint;

		public float sitStartTiming;

		public float sitdownTime;

		public float situpTime;

		public float actionTime;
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
	public Vector3[] exitPoints;

	[SerializeField]
	public float sitStartTiming;

	[SerializeField]
	public float sitdownTime;

	[SerializeField]
	public float situpTime;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_SchoolChairBack;

	private bool used;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return used;
	}

	public override bool IsAllBusy()
	{
		return IsBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return IsBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		used = false;
	}

	public void Finish()
	{
		used = false;
	}

	protected override Param IsUsable(Character chara)
	{
		if (used)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		int num = Random.Range(0, entryPoints.Length);
		Vector3 vector2 = RevisionTurn(entryPoints[num]);
		Vector3 vector3 = RevisionTurn(middlePoints[num]);
		Vector3 vector4 = RevisionTurn(sitPoints[num]);
		Vector3 exitPoint = RevisionTurn(exitPoints[num]);
		if ((vector2 - vector).sqrMagnitude > 1f)
		{
			return null;
		}
		used = true;
		RoutineParam routineParam = new RoutineParam();
		routineParam.entryPoint = RevisionTurn(entryPoints[num]);
		routineParam.middlePoint = RevisionTurn(middlePoints[num]);
		routineParam.actionPoint = RevisionTurn(sitPoints[num]);
		routineParam.exitPoint = exitPoint;
		routineParam.sitStartTiming = sitStartTiming;
		routineParam.sitdownTime = sitdownTime;
		routineParam.situpTime = situpTime;
		routineParam.actionTime = Random.Range(minSitTime, maxSitTime);
		return CreateParam(changeState, routineParam);
	}
}
