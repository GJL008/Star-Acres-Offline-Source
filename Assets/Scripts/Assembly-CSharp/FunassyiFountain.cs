using System.Collections.Generic;
using UnityEngine;

public class FunassyiFountain : DecopartsManager
{
	public enum ActionType
	{
		SitAround = 0,
		PlayInPool = 1,
		JumpAndPose = 2
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 actionPoint;

		public ActionType actionType;

		public float actionTime;

		public float actionStartTiming;

		public GameObject ripple;

		public int useFlag;

		public float minActionTime;

		public float maxActionTime;

		public float minPlayTime;

		public float maxPlayTime;

		public float poseProbability;

		public Vector3 jumpOffset;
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
	private ActionType[] ActionTypes;

	[SerializeField]
	private float[] sitTimes;

	[SerializeField]
	private float[] sitStartTimings;

	[SerializeField]
	private GameObject m_Ripple;

	[SerializeField]
	private float minActionTime = 5f;

	[SerializeField]
	private float maxActionTime = 10f;

	[SerializeField]
	private float minPlayTime = 3f;

	[SerializeField]
	private float maxPlayTime = 10f;

	[SerializeField]
	private float poseProbability = 0.1f;

	[SerializeField]
	private Vector3 jumpOffset;

	[SerializeField]
	protected List<SoundManager.SE> tapSE;

	[SerializeField]
	protected List<SoundManager.SE> actionSE;

	[SerializeField]
	private Renderer objectRenderer;

	private int used;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_FunassyiFountain;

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

	public override void TapAction()
	{
		int index = Random.Range(0, tapSE.Count);
		EL_Singleton<SoundManager>.GetInstance().Play(tapSE[index]);
	}

	public void PlaySE()
	{
		int index = Random.Range(0, actionSE.Count);
		if (objectRenderer.isVisible)
		{
			EL_Singleton<SoundManager>.GetInstance().Play(actionSE[index]);
		}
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
				routineParam.entryPoint = TransformPoint(entryPoints[i]);
				routineParam.middlePoint = TransformPoint(middlePoints[i]);
				routineParam.actionPoint = TransformPoint(actionPoints[i]);
				routineParam.actionType = ActionTypes[i];
				routineParam.actionTime = sitTimes[i];
				routineParam.actionStartTiming = sitStartTimings[i];
				routineParam.ripple = m_Ripple;
				routineParam.useFlag = num;
				routineParam.minActionTime = minActionTime;
				routineParam.maxActionTime = maxActionTime;
				routineParam.minPlayTime = minPlayTime;
				routineParam.maxPlayTime = maxPlayTime;
				routineParam.poseProbability = poseProbability;
				routineParam.jumpOffset = jumpOffset;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
