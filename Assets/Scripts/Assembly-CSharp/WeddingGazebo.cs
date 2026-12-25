using System.Collections;
using UnityEngine;

public class WeddingGazebo : DecopartsManager
{
	public enum ActionType
	{
		Sit = 0,
		Dive = 1
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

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
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] sitPoints;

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
	private CharacterState changeState = CharacterState.Decoparts_WeddingGazebo;

	[SerializeField]
	private ParticleSystem dustParticle;

	[SerializeField]
	private Animation[] heartAnimes;

	private int sitCount;

	private bool isCoroutine;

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
		sitCount--;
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
				bool flag = true;
				bool flag2 = i < sitPoints.Length && sitPoints[i] != Vector3.zero;
				bool flag3 = i < divePoints.Length && divePoints[i] != Vector3.zero;
				if ((!flag2 || !flag3) ? flag2 : (Random.value >= diveParsent))
				{
					routineParam.actionStartTiming = sitStartTimings[i];
					routineParam.actionTime = sitTimes[i];
					routineParam.situpTime = sitTimes[i];
					routineParam.actionPoint = RevisionTurn(sitPoints[i]);
					routineParam.entryPoint = vector2;
					routineParam.actionType = ActionType.Sit;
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
				routineParam.useFlag = num;
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public void RequestHeartAnimation(int index)
	{
		if (heartAnimes[index].isPlaying)
		{
			heartAnimes[index].Stop();
		}
		heartAnimes[index].Play();
	}

	public void CountUpSitCount()
	{
		sitCount++;
		if (sitCount >= entryPoints.Length)
		{
			StartCoroutine(_PopHeart());
		}
	}

	private IEnumerator _PopHeart()
	{
		float diffTime = 0f;
		float waitTime = heartAnimes[0].clip.length;
		while (sitCount >= entryPoints.Length)
		{
			diffTime += Time.deltaTime;
			if (diffTime >= waitTime)
			{
				diffTime = 0f;
				RequestHeartAnimation(0);
			}
			yield return null;
		}
	}
}
