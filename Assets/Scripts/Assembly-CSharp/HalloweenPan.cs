using UnityEngine;

public class HalloweenPan : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 LandingPoint;

		public Vector3 actionPoint;

		public int useFlag;

		public float minActionTime;

		public float maxActionTime;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] landingPoints;

	[SerializeField]
	public Vector3[] sitPoints;

	[SerializeField]
	private float minActionTime = 5f;

	[SerializeField]
	private float maxActionTime = 10f;

	private int used;

	[SerializeField]
	public GameObject m_Rod;

	[SerializeField]
	public GameObject m_WoodBox;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_HalloweenPan;

	[SerializeField]
	private ParticleSystem[] dustParticle;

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
		SetActiveRod(true);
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
				routineParam.entryPoint = RevisionTurn(entryPoints[i]);
				routineParam.LandingPoint = RevisionTurn(landingPoints[i]);
				routineParam.actionPoint = RevisionTurn(sitPoints[i]);
				routineParam.useFlag = num;
				routineParam.minActionTime = minActionTime;
				routineParam.maxActionTime = maxActionTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public void SetActiveRod(bool flag)
	{
		m_Rod.SetActive(flag);
	}

	public void SetActiveBox(bool flag)
	{
		m_WoodBox.SetActive(flag);
	}
}
