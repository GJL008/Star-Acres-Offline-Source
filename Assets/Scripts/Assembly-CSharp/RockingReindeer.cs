using UnityEngine;

public class RockingReindeer : DecopartsManager
{
	public enum ActionType
	{
		Sit = 0
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public Vector3 jumpPoint;

		public Vector3 exitPoint;

		public ActionType actionType;

		public float actionTime;

		public float situpTime;

		public float actionStartTiming;

		public float action2StartTiming;

		public int useFlag;

		public float minSitTime;

		public float maxSitTime;

		public int index;

		public bool landing;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] sitPoints;

	[SerializeField]
	public Vector3[] jumpPoints;

	[SerializeField]
	public Vector3[] exitPoints;

	[SerializeField]
	private GameObject head;

	[SerializeField]
	private GameObject body;

	[SerializeField]
	private float[] sitTimes;

	[SerializeField]
	private float[] sitStartTimings;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private float minAngle = 1f;

	[SerializeField]
	private float maxAngle = 2f;

	[SerializeField]
	private float slowSpeed = 11f;

	[SerializeField]
	private float slowDownDt = 0.5f;

	private int currentFrame;

	private float angle;

	private int used;

	private bool landing;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_RockingReindeer;

	private RockingReindeerManager manager;

	private exSprite headSprite;

	private exSprite bodySprite;

	private exAtlas atlas;

	private CharacterState_Decoparts_RockingReindeer[] charas = new CharacterState_Decoparts_RockingReindeer[1];

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public RockingReindeerManager.CharaTransform GetCatTransform(RoutineParam param)
	{
		return manager.GetCharaTransform(param.index);
	}

	public void SetBodyTransform()
	{
		manager.SetSaddlePosition();
	}

	public void GetOn(CharacterState_Decoparts_RockingReindeer chara, RoutineParam param)
	{
		charas[param.index] = chara;
	}

	public void GetOff(RoutineParam param)
	{
		if (charas[param.index] != null)
		{
			charas[param.index] = null;
		}
	}

	public void SetDefaultSprite()
	{
		headSprite.SetSprite(atlas, atlas.GetIndexByName("RockingReindeerFront01"), true);
		bodySprite.SetSprite(atlas, atlas.GetIndexByName("RockingReindeerSit01"), true);
	}

	protected override void Update()
	{
		base.Update();
		if (used > 0)
		{
			if (angle >= maxAngle)
			{
				angle = minAngle;
			}
			float deltaTime = Time.deltaTime;
			if (charas[0] != null && charas[0].Landing && !charas[0].Exit)
			{
				manager.SetAngle(angle);
				angle += deltaTime;
			}
			else if (charas[0] != null && charas[0].Landing && charas[0].Exit)
			{
				manager.SetAngle(angle);
				deltaTime *= Mathf.InverseLerp(maxAngle, slowSpeed, angle) * slowDownDt + (1f - slowDownDt);
				angle += deltaTime;
			}
		}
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
		headSprite = head.GetComponent<exSprite>();
		bodySprite = body.GetComponent<exSprite>();
		atlas = headSprite.atlas;
		manager = GetComponentInChildren<RockingReindeerManager>();
	}

	public void Finish(RoutineParam param)
	{
		used &= ~(1 << param.index);
		angle = 0f;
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
				routineParam.index = i;
				routineParam.landing = landing;
				manager.SetAngle(0f);
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
