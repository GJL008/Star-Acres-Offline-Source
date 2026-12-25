using UnityEngine;

public class Spa : DecopartsManager
{
	public enum ActionType
	{
		SitFront = 0,
		SitBack = 1,
		Jump = 2,
		Sleep = 3
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 preactionPoint;

		public Vector3 actionPoint;

		public ActionType actionType;

		public float actionTime;

		public float situpTime;

		public float actionStartTiming;

		public float action2StartTiming;

		public float diveJumpHeight;

		public Vector3 diveLandingOffset;

		public int useFlag;

		public float minSitTime;

		public float maxSitTime;

		public float minSleepTime;

		public float maxSleepTime;

		public float minEnduranceTime;

		public float maxEnduranceTime;

		public float dagParsent;

		public float riceParsent;

		public int minTermCount;

		public int maxTermCount;

		public int minJumpCount;

		public int maxJumpCount;

		public float standParsent;

		public GameObject ripple;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] preactionPoints;

	[SerializeField]
	public Vector3[] actionPoints;

	[SerializeField]
	public float standParsent;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private float minSleepTime = 5f;

	[SerializeField]
	private float maxSleepTime = 10f;

	[SerializeField]
	private float minEnduranceTime = 0.1f;

	[SerializeField]
	private float maxEnduranceTime = 5f;

	[SerializeField]
	private float dagParsent = 0.06f;

	[SerializeField]
	private float riceParsent = 0.03f;

	[SerializeField]
	private int minTermCount = 2;

	[SerializeField]
	private int maxTermCount = 5;

	[SerializeField]
	private int minJumpCount = 3;

	[SerializeField]
	private int maxJumpCount = 5;

	[SerializeField]
	public GameObject dag;

	[SerializeField]
	public GameObject rice;

	private int used;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Spa;

	[SerializeField]
	private GameObject rippleParticle;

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

	public void PlayRippleSound()
	{
		if (GetComponent<Renderer>().isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
		}
	}

	public void OptionReset()
	{
		dag.SetActive(false);
		rice.SetActive(false);
	}

	public void DagAnimationPlay()
	{
		dag.SetActive(true);
		dag.GetComponent<Animation>().Play("Spa_dag");
	}

	public void RiceAnimationPlay()
	{
		rice.SetActive(true);
		rice.GetComponent<Animation>().Play("Spa_rice");
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
		if (used == 0)
		{
			OptionReset();
		}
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
				routineParam.actionPoint = RevisionTurn(actionPoints[i]);
				routineParam.preactionPoint = RevisionTurn(preactionPoints[i]);
				routineParam.entryPoint = vector2;
				switch (i)
				{
				case 0:
				case 1:
				case 2:
					routineParam.actionType = ActionType.Jump;
					break;
				case 3:
					routineParam.actionType = ActionType.Sleep;
					break;
				case 4:
				case 5:
					routineParam.actionType = ActionType.SitBack;
					break;
				default:
					routineParam.actionType = ActionType.SitFront;
					break;
				}
				routineParam.useFlag = num;
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				routineParam.minSleepTime = minSleepTime;
				routineParam.maxSleepTime = maxSleepTime;
				routineParam.minEnduranceTime = minEnduranceTime;
				routineParam.maxEnduranceTime = maxEnduranceTime;
				routineParam.minTermCount = minTermCount;
				routineParam.maxTermCount = maxTermCount;
				routineParam.minJumpCount = minJumpCount;
				routineParam.maxJumpCount = maxJumpCount;
				routineParam.dagParsent = dagParsent;
				routineParam.riceParsent = riceParsent;
				routineParam.standParsent = standParsent;
				routineParam.ripple = rippleParticle;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
