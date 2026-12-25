using System;
using UnityEngine;

public class Ski : DecopartsManager
{
	[Serializable]
	public class WaitInfo
	{
		public Character chara;

		public Vector3 points;

		public PointState state;
	}

	[Serializable]
	public class SkiLiftRouteInfo
	{
		public Vector3 skiLiftPoint;

		public float time;

		public float distance;
	}

	[Serializable]
	public class ChangeClothInfo
	{
		public int Index;

		public Vector3 Point;

		public float time;
	}

	[Serializable]
	public class SpurRouteInfo
	{
		public Vector3 Point;

		public CharaAnime AnimeKind;

		public float TimeLength;

		public bool Loop;

		public bool Anger;
	}

	public enum PointState
	{
		MOVING = 0,
		WAIT = 1
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 waitPoint;

		public Vector3 ridewaitPoint;

		public Vector3 subridewaitPoint;

		public int useFlag;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public WaitInfo[] waitInfo;

	[SerializeField]
	public Vector3[] spurPoints;

	[SerializeField]
	public Vector3[] spurPoints1;

	[SerializeField]
	public Vector3[] spurPoints2;

	[SerializeField]
	public Vector3[] spurPoints3;

	[SerializeField]
	public Vector3[] spurPoints4;

	[SerializeField]
	public SpurRouteInfo[] spurRoute01_01;

	[SerializeField]
	public SpurRouteInfo[] spurRoute01_02;

	[SerializeField]
	public SpurRouteInfo[] spurRoute01_03;

	[SerializeField]
	public SpurRouteInfo[] spurRoute01_04;

	[SerializeField]
	public SpurRouteInfo[] spurRoute02_01;

	[SerializeField]
	public SpurRouteInfo[] spurRoute02_02;

	[SerializeField]
	public SpurRouteInfo[] spurRoute02_03;

	[SerializeField]
	public SpurRouteInfo[] spurRoute02_04;

	[SerializeField]
	public SpurRouteInfo[] spurRoute03_01;

	[SerializeField]
	public SpurRouteInfo[] spurRoute03_02;

	[SerializeField]
	public SpurRouteInfo[] spurRoute03_03;

	[SerializeField]
	public SpurRouteInfo[] spurRoute03_04;

	[SerializeField]
	public Vector3 ridewaitPoint;

	[SerializeField]
	public Vector3 subridewaitPoint;

	[SerializeField]
	public Vector3 sitOffSet;

	[SerializeField]
	public ChangeClothInfo[] changeClothes;

	[SerializeField]
	public SkiLift[] skiLift;

	[SerializeField]
	public SkiLiftRouteInfo[] skiLiftInfo;

	public float waitActionInterval = 1.5f;

	public int minWaitTime = 3;

	public int maxWaitTime = 5;

	public GameObject changeClothEffect;

	public Character waitCharacter;

	private int used;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Ski;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return waitInfo[waitInfo.Length - 1].chara != null;
	}

	public override bool IsAllBusy()
	{
		return IsBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return IsBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
	}

	public void Start()
	{
		float num = 0f;
		float num2 = 15f;
		for (int i = 0; i < skiLiftInfo.Length; i++)
		{
			Vector3 skiLiftPoint = skiLiftInfo[i].skiLiftPoint;
			Vector3 skiLiftPoint2 = skiLiftInfo[(i + 1) % skiLiftInfo.Length].skiLiftPoint;
			skiLiftPoint.z = 0f;
			skiLiftPoint2.z = 0f;
			num += Vector3.Distance(skiLiftPoint, skiLiftPoint2);
		}
		for (int j = 0; j < skiLiftInfo.Length; j++)
		{
			Vector3 skiLiftPoint3 = skiLiftInfo[j].skiLiftPoint;
			Vector3 skiLiftPoint4 = skiLiftInfo[(j + 1) % skiLiftInfo.Length].skiLiftPoint;
			skiLiftPoint3.z = 0f;
			skiLiftPoint4.z = 0f;
			skiLiftInfo[j].distance = Vector3.Distance(skiLiftPoint3, skiLiftPoint4);
			skiLiftInfo[j].time = skiLiftInfo[j].distance / num * num2;
		}
		int num3 = 0;
		int num4 = 0;
		float num5 = num / (float)skiLift.Length;
		do
		{
			if (num5 > skiLiftInfo[num3].distance)
			{
				for (int k = num3; k < skiLiftInfo.Length && num5 > skiLiftInfo[k].distance; k++)
				{
					num5 -= skiLiftInfo[k].distance;
					skiLiftInfo[num3].distance = 0f;
					num3++;
				}
			}
			skiLiftInfo[num3].distance -= num5;
			skiLift[num4].liftPointNum = num3;
			skiLift[num4].deltaTime = skiLiftInfo[num3].distance / num * num2;
			num4++;
			num5 = num / (float)skiLift.Length;
		}
		while (num4 < skiLift.Length);
		for (int l = 0; l < skiLift.Length; l++)
		{
			skiLift[l].GetComponent<SkiLift>().ChengeTexture();
		}
	}

	protected override void Update()
	{
		base.Update();
		LiftMove();
		for (int i = 0; i < changeClothes.Length; i++)
		{
			changeClothes[i].time -= Time.deltaTime;
			if (changeClothes[i].time <= 0f)
			{
				changeClothes[i].time = 0f;
			}
		}
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
		AllWaitCharacterReset();
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if (!IsBusy() && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = RevisionTurn(vector2);
				routineParam.ridewaitPoint = RevisionTurn(ridewaitPoint);
				routineParam.subridewaitPoint = RevisionTurn(subridewaitPoint);
				routineParam.useFlag = num;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}

	public void LiftMove()
	{
		float num = Time.deltaTime;
		for (int i = 0; i < skiLiftInfo.Length; i++)
		{
			if (num >= skiLiftInfo[i].time)
			{
				num = skiLiftInfo[i].time;
			}
		}
		for (int j = 0; j < skiLift.Length; j++)
		{
			int num2 = skiLift[j].liftPointNum % skiLiftInfo.Length;
			Vector3 vector = RevisionTurn(skiLiftInfo[num2].skiLiftPoint);
			int num3 = skiLift[j].liftPointNum + 1;
			if (num3 >= skiLiftInfo.Length)
			{
				num3 %= skiLiftInfo.Length;
			}
			Vector3 vector2 = RevisionTurn(skiLiftInfo[num3].skiLiftPoint);
			float time = skiLiftInfo[num2].time;
			Vector3 localPosition = Vector3.Lerp(vector, vector2, skiLift[j].deltaTime / time);
			localPosition.z = vector.z;
			skiLift[j].transform.localPosition = localPosition;
			skiLift[j].deltaTime += num;
			skiLift[j].direction = RevisionTurn(vector2);
			if (skiLift[j].deltaTime >= time)
			{
				skiLift[j].liftPointNum++;
				if (skiLift[j].liftPointNum >= skiLiftInfo.Length)
				{
					skiLift[j].liftPointNum = 0;
					skiLift[j].busy = false;
				}
				if (skiLift[j].liftPointNum == 7)
				{
					skiLift[j].arrive = true;
				}
				if (skiLift[j].liftPointNum == 9)
				{
					skiLift[j].arrive = false;
				}
				skiLift[j].deltaTime = 0f;
				skiLift[j].ChengeTexture();
			}
		}
	}

	public bool WaitCheck(Character chara)
	{
		int num = -1;
		for (int i = 0; i < waitInfo.Length; i++)
		{
			if (waitInfo[i].chara == chara)
			{
				num = i;
			}
		}
		for (int j = 0; j < waitInfo.Length; j++)
		{
			if (waitInfo[j].chara == null && j < num)
			{
				return true;
			}
		}
		return false;
	}

	public Vector3 WaitPoint(Character chara, ref bool success)
	{
		WaitInfo waitInfo = null;
		for (int i = 0; i < this.waitInfo.Length; i++)
		{
			if (this.waitInfo[i].chara == null)
			{
				this.waitInfo[i].chara = chara;
				success = true;
				return RevisionTurn(this.waitInfo[i].points);
			}
		}
		success = false;
		return Vector3.zero;
	}

	public int WaitPointNumber(Character chara)
	{
		for (int i = 0; i < waitInfo.Length; i++)
		{
			if (waitInfo[i].chara != null && waitInfo[i].chara == chara)
			{
				return i;
			}
		}
		return -1;
	}

	public bool IsWaitPointCharacterNon(int num)
	{
		return waitInfo[num].chara == null;
	}

	public bool FreeLiftWaitCharacter()
	{
		return waitCharacter == null;
	}

	public bool FreeLiftWaitCharacter(Character character)
	{
		for (int i = 0; i < waitInfo.Length; i++)
		{
			if (waitInfo[i].chara == character)
			{
				waitInfo[i].chara = null;
				return true;
			}
		}
		return false;
	}

	public void AllWaitCharacterReset()
	{
		waitCharacter = null;
		WaitInfo[] array = this.waitInfo;
		foreach (WaitInfo waitInfo in array)
		{
			waitInfo.chara = null;
		}
	}

	public void ChangePointState(PointState state, int pointnum)
	{
		waitInfo[pointnum].state = state;
	}

	public void InstantiateChangeClothParticle(Vector3 p)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(changeClothEffect);
		gameObject.SetParent(base.transform);
		gameObject.transform.localPosition = p;
	}
}
