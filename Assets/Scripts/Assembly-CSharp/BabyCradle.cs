using UnityEngine;

public class BabyCradle : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitPoint;

		public Vector3 sleepPoint;
	}

	[SerializeField]
	public Vector3 entryPoint;

	[SerializeField]
	public Vector3 sitPoint;

	[SerializeField]
	public Vector3 sleepPoint;

	private bool sleep;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_BabyCradle;

	[SerializeField]
	public float sitTime = 0.8f;

	[SerializeField]
	public float sitStartTiming = 0.7f;

	[SerializeField]
	public float minSleepTime = 10f;

	[SerializeField]
	public float maxSleepTime = 20f;

	[SerializeField]
	public float maxSwingSpeed = 30f;

	[SerializeField]
	public float swingAccele = 10f;

	[SerializeField]
	public float swingCofficient = 1.2f;

	[SerializeField]
	public float firstSwingSpeed = 10f;

	[SerializeField]
	public float maxSwingAngle = 60f;

	[SerializeField]
	public float swingOffset = 1.2f;

	[SerializeField]
	private GameObject cradle;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(new Vector3[1] { entryPoint });
	}

	public override bool IsBusy()
	{
		return sleep;
	}

	public override bool IsAllBusy()
	{
		return sleep;
	}

	public override bool IsBusyByEntryPoint(int i)
	{
		return IsAllBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsBusy();
	}

	public void Finish()
	{
		sleep = false;
	}

	protected override void Awake()
	{
		base.Awake();
		sleep = false;
	}

	protected override Param IsUsable(Character chara)
	{
		if (sleep)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(entryPoint);
		if ((vector2 - vector).sqrMagnitude > 0.2f)
		{
			return null;
		}
		sleep = true;
		RoutineParam routineParam = new RoutineParam();
		routineParam.entryPoint = vector2;
		routineParam.sitPoint = RevisionTurn(sitPoint);
		routineParam.sleepPoint = RevisionTurn(sleepPoint);
		return CreateParam(changeState, routineParam);
	}

	public void SetCradleRotate(float angle)
	{
		cradle.transform.localEulerAngles = new Vector3(0f, 0f, angle);
	}
}
