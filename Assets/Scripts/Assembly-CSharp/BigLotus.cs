using System.Collections.Generic;
using UnityEngine;

public class BigLotus : DecopartsManager
{
	public enum ActionType
	{
		Sit = 0,
		Jump = 1,
		Dive = 2
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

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
	}

	[SerializeField]
	private bool simultaneousUse = true;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] sitPoints;

	[SerializeField]
	public Vector3[] jumpPoints;

	[SerializeField]
	public Vector3[] divePoints;

	[SerializeField]
	private float[] sitTimes;

	[SerializeField]
	private float[] sitStartTimings;

	[SerializeField]
	private float diveParsent;

	[SerializeField]
	private float[] diveTimes;

	[SerializeField]
	private float[] diveStartTimings;

	[SerializeField]
	private float[] diveJumpHeight;

	[SerializeField]
	private float[] diveAnimeSwitchTimings;

	[SerializeField]
	private float[] diveSitupTimes;

	[SerializeField]
	private Vector3[] diveLandingOffset;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	private int used;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_BigLotus;

	[SerializeField]
	private ParticleSystem dustParticle;

	[SerializeField]
	private List<exSpriteAnimation> m_RainDropAnimation;

	public void EmmitDustParticle()
	{
		if (dustParticle != null)
		{
			dustParticle.Play();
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
		int num = (1 << sitPoints.Length) - 1;
		return (used & num) == num;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return (used & (1 << entryPointIndex)) != 0;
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
		if (used == 0)
		{
			StopRainDropAnimation();
		}
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((num & used) != 0 || (vector2 - vector).sqrMagnitude > 0.2f)
			{
				continue;
			}
			used |= num;
			RoutineParam routineParam = new RoutineParam();
			bool flag = true;
			bool flag2 = i < sitPoints.Length && sitPoints[i] != Vector3.zero;
			bool flag3 = i < divePoints.Length && divePoints[i] != Vector3.zero;
			flag = ((!flag2 || !flag3) ? flag2 : (Random.value >= diveParsent));
			switch (i)
			{
			case 0:
			case 2:
				routineParam.actionStartTiming = sitStartTimings[i];
				routineParam.actionTime = sitTimes[i];
				routineParam.situpTime = sitTimes[i];
				routineParam.actionPoint = RevisionTurn(sitPoints[i]);
				routineParam.entryPoint = vector2;
				routineParam.actionType = ActionType.Sit;
				break;
			case 1:
				if (flag)
				{
					routineParam.jumpPoint = RevisionTurn(jumpPoints[i]);
					routineParam.actionStartTiming = sitStartTimings[i];
					routineParam.actionTime = sitTimes[i];
					routineParam.situpTime = sitTimes[i];
					routineParam.actionPoint = RevisionTurn(sitPoints[i]);
					routineParam.entryPoint = vector2;
					routineParam.actionType = ActionType.Jump;
				}
				else
				{
					routineParam.actionStartTiming = diveStartTimings[i];
					routineParam.actionTime = diveTimes[i];
					routineParam.actionPoint = RevisionTurn(divePoints[i]);
					routineParam.situpTime = diveSitupTimes[i];
					routineParam.action2StartTiming = diveAnimeSwitchTimings[i];
					routineParam.diveJumpHeight = diveJumpHeight[i];
					routineParam.diveLandingOffset = diveLandingOffset[i];
					routineParam.entryPoint = vector2;
					routineParam.actionType = ActionType.Dive;
				}
				break;
			}
			routineParam.useFlag = num;
			routineParam.minSitTime = minSitTime;
			routineParam.maxSitTime = maxSitTime;
			return CreateParam(changeState, routineParam);
		}
		return null;
	}

	public void PlayRainDropAnimation()
	{
		if (m_RainDropAnimation == null)
		{
			return;
		}
		foreach (exSpriteAnimation item in m_RainDropAnimation)
		{
			item.gameObject.SetActive(true);
			item.Play(item.defaultAnimation.name);
		}
	}

	public void StopRainDropAnimation()
	{
		if (m_RainDropAnimation == null)
		{
			return;
		}
		foreach (exSpriteAnimation item in m_RainDropAnimation)
		{
			item.Stop();
			item.gameObject.SetActive(false);
		}
	}
}
