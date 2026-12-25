using UnityEngine;

public class WeddingCake2 : DecopartsManager
{
	public class RoutineParam
	{
		public int index;

		public Vector3 lookPoint;

		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public int useMask;

		public float minActionTime;

		public float maxActionTime;

		public int sleepPro;

		public int gladPro;
	}

	[SerializeField]
	private Vector3 lookTarget;

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private Vector3[] actionPoints;

	[SerializeField]
	private Animation[] heartAnimes;

	private int sits;

	[SerializeField]
	private float sideSitTime = 0.8f;

	[SerializeField]
	private float sideSitStartTiming = 0.7f;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private int sleepPro = 33;

	[SerializeField]
	private int gladPro = 33;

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
		int num = (1 << actionPoints.Length) - 1;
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

	public void RequestHeartAnimation(int index)
	{
		if (heartAnimes[index].isPlaying)
		{
			heartAnimes[index].Stop();
		}
		heartAnimes[index].Play();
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
				routineParam.index = i;
				routineParam.entryPoint = vector2;
				routineParam.lookPoint = RevisionTurn(lookTarget);
				routineParam.actionPoint = RevisionTurn(actionPoints[i]);
				routineParam.useMask = num;
				routineParam.minActionTime = minSitTime;
				routineParam.maxActionTime = maxSitTime;
				routineParam.sleepPro = sleepPro;
				routineParam.gladPro = gladPro;
				sits |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_WeddingCake2, routineParam);
			}
		}
		return null;
	}
}
