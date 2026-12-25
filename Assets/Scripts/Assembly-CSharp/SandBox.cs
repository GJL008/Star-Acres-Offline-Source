using UnityEngine;

public class SandBox : DecopartsManager
{
	public enum DustMode
	{
		None = 0,
		Glad = 1,
		Tumble = 2,
		Build = 3
	}

	public enum ActionType
	{
		None = -1,
		Play = 0,
		Look = 1,
		Glad = 2,
		Sleep = 3,
		Build = 4,
		Watering = 5,
		JumpMove = 6
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public Vector3[] JumpingPoints;

		public ActionType[] actionType = new ActionType[4];

		public bool jumpMoveFlag;

		public int ProbabilityWillTumble;

		public int useFlag;

		public float minActionTime;

		public float maxActionTime;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] sitPoints;

	[SerializeField]
	public Vector3[] JumpMovePoints;

	[SerializeField]
	public int[] ProbabilityWillTumble;

	[SerializeField]
	private float minActionTime = 5f;

	[SerializeField]
	private float maxActionTime = 10f;

	private int used;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Bench;

	[SerializeField]
	private ParticleSystem[] dustParticle;

	public void EmitDustParticle(DustMode Mode, bool isLeft = true)
	{
		if (IsTurned())
		{
			isLeft = !isLeft;
		}
		int num = ((!isLeft) ? 1 : 0);
		float startLifetime;
		float startSpeed;
		switch (Mode)
		{
		case DustMode.Glad:
			startLifetime = 0.3f;
			startSpeed = 1.3f;
			break;
		case DustMode.Tumble:
			startLifetime = 1.5f;
			startSpeed = 1.3f;
			break;
		case DustMode.Build:
			startLifetime = 0.1f;
			startSpeed = 0.5f;
			break;
		default:
			startLifetime = 0.8f;
			startSpeed = 1.3f;
			break;
		}
		if (dustParticle != null)
		{
			dustParticle[num].startLifetime = startLifetime;
			dustParticle[num].startSpeed = startSpeed;
			dustParticle[num].Play();
		}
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
				routineParam.actionPoint = RevisionTurn(sitPoints[i]);
				routineParam.entryPoint = RevisionTurn(entryPoints[i]);
				routineParam.JumpingPoints = new Vector3[JumpMovePoints.Length];
				for (int j = 0; j < JumpMovePoints.Length; j++)
				{
					routineParam.JumpingPoints[j] = RevisionTurn(JumpMovePoints[j]);
				}
				routineParam.actionType = setActionType(routineParam.actionType.Length, 2 <= i);
				routineParam.jumpMoveFlag = ((i >= 2) ? true : false);
				routineParam.ProbabilityWillTumble = ProbabilityWillTumble[i];
				routineParam.useFlag = num;
				routineParam.minActionTime = minActionTime;
				routineParam.maxActionTime = maxActionTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	private ActionType[] setActionType(int length, bool JumpMove = false)
	{
		ActionType actionType = ActionType.None;
		ActionType actionType2 = ActionType.None;
		ActionType[] array = new ActionType[length];
		for (int i = 0; i < length; i++)
		{
			while (actionType2 == actionType)
			{
				switch (Random.Range(0, 10))
				{
				case 0:
				case 1:
				case 2:
				case 6:
				case 7:
					actionType = ActionType.Play;
					break;
				case 3:
					actionType = ActionType.Look;
					break;
				case 4:
				case 5:
					actionType = ActionType.Glad;
					break;
				case 8:
				case 9:
					actionType = ActionType.Sleep;
					break;
				default:
					actionType = ActionType.None;
					break;
				}
			}
			actionType2 = actionType;
			array[i] = actionType;
		}
		if (JumpMove)
		{
			array[0] = ActionType.JumpMove;
			for (int j = 1; j < length; j++)
			{
				array[j] = ActionType.None;
			}
		}
		return array;
	}
}
