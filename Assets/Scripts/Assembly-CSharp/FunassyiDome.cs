using System.Collections.Generic;
using UnityEngine;

public class FunassyiDome : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public Vector3 middlePoint;

		public Vector3 exitPoint;

		public float crawlTime;

		public float actionTime;

		public float situpTime;

		public float actionStartTiming;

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
	public Vector3[] sitPoints;

	[SerializeField]
	public Vector3[] exitPoints;

	[SerializeField]
	private float[] sitTimes;

	[SerializeField]
	private float[] sitStartTimings;

	[SerializeField]
	private float[] crawlTimes;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	protected List<SoundManager.SE> tapSE;

	[SerializeField]
	protected List<SoundManager.SE> actionSE;

	[SerializeField]
	private Renderer objectRenderer;

	private int used;

	private int m_EnteringCount;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_FunassyiDome;

	[SerializeField]
	private ParticleSystem dustParticle;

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
		m_EnteringCount = 0;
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
		m_EnteringCount--;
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
				m_EnteringCount++;
				routineParam.crawlTime = crawlTimes[i];
				routineParam.actionStartTiming = sitStartTimings[i];
				routineParam.actionTime = sitTimes[i];
				routineParam.situpTime = sitTimes[i];
				routineParam.actionPoint = RevisionTurn(sitPoints[i]);
				routineParam.entryPoint = vector2;
				routineParam.middlePoint = RevisionTurn(middlePoints[i]);
				routineParam.exitPoint = RevisionTurn(exitPoints[i]);
				routineParam.useFlag = num;
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
