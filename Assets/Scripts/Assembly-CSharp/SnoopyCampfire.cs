using UnityEngine;

public class SnoopyCampfire : DecopartsManager
{
	public enum ActionType
	{
		SitAround = 0,
		Cooking = 1,
		Waiting = 2,
		MAX = 3
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 actionPoint;

		public ActionType actionType;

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
	public Vector3[] actionPoints;

	[SerializeField]
	public int MAX_COOKING_NUM = 3;

	[HideInInspector]
	public float minSitTime = 5f;

	[HideInInspector]
	public float maxSitTime = 10f;

	[HideInInspector]
	public int WAIT_PERCENT = 10;

	[HideInInspector]
	public int SURPRISE_PERCENT = 10;

	[HideInInspector]
	public ActionType PlayMode;

	private int used;

	private CharacterState changeState = CharacterState.Decoparts_SnoopyCampfire;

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
		PlayMode = ActionType.Cooking;
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
		if (used == 0)
		{
			PlayMode = (ActionType)Random.Range(0, 3);
		}
	}

	protected override Param IsUsable(Character chara)
	{
		if (!simultaneousUse && used != 0)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		int num = 0;
		num = ((PlayMode != ActionType.Cooking) ? entryPoints.Length : MAX_COOKING_NUM);
		for (int i = 0; i < num; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num2 = 1 << i;
			if ((num2 & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.4f))
			{
				used |= num2;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(entryPoints[i]);
				routineParam.middlePoint = TransformPoint(middlePoints[i]);
				routineParam.actionPoint = TransformPoint(actionPoints[i]);
				routineParam.actionType = PlayMode;
				routineParam.useFlag = num2;
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
