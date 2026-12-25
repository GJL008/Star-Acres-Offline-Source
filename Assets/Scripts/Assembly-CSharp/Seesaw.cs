using System;
using UnityEngine;

public class Seesaw : DecopartsManager
{
	[Serializable]
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitStartPoint;

		public int index;
	}

	private enum CharaState
	{
		Wait = 0,
		GoDown = 1
	}

	public float minWaitTime = 5f;

	public float maxWaitTime = 15f;

	public Vector3[] entryPoints;

	public Vector3[] sitStartPoints;

	public float sitTime;

	public float minPlayTime = 10f;

	public float maxPlayTime = 15f;

	[SerializeField]
	public float getOnJumpHeight = 1f;

	private int used;

	private int allUsedMask;

	private SeesawBoard board;

	public int centerCharaAsyncParsent = 30;

	public float minSpeedByCenterChara = 0.9f;

	public float maxSpeedByCenterChara = 1.2f;

	private CharacterState_Decoparts_Seesaw[] charas = new CharacterState_Decoparts_Seesaw[2];

	private int assignCount;

	[SerializeField]
	private float RowInterval = 0.5f;

	[SerializeField]
	private float maxBoardAngle = 16f;

	[SerializeField]
	private float speedDownAngular = 11f;

	[SerializeField]
	private float speedDownDt = 0.5f;

	[SerializeField]
	private float forceOnOneSide = 5f;

	[SerializeField]
	private float forceRowed = 4f;

	[SerializeField]
	private float maxBoardAngularSpeed = 30f;

	[SerializeField]
	private float minStopTime = 0.3f;

	[SerializeField]
	private float maxStopTime = 0.5f;

	[SerializeField]
	public Vector3 getonOffset = new Vector3(0f, 0.15f, 0f);

	private float boardAngularVelocity;

	private float angle;

	private bool rowedTurn;

	private float stopTime;

	private int usedCount;

	public float minJumpSpeed = 10f;

	public float maxJumpSpeed = 15f;

	public float firstJumpSpeed = 4f;

	public float gravity = -5f;

	public float landingAccele = 5f;

	public float jumpEndHeight = 0.1f;

	public int jumpModeParsent = 20;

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
		return used == allUsedMask;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (entryPointIndex < 2)
		{
			return (used & (1 << entryPointIndex)) != 0;
		}
		return _IsBusyCenter();
	}

	public override bool IsAnimationEnable()
	{
		return !IsBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
		allUsedMask = (1 << entryPoints.Length) - 1;
		board = GetComponentInChildren<SeesawBoard>();
	}

	private void Start()
	{
		board.SetAngle(angle = maxBoardAngle);
	}

	public void Finish(RoutineParam param)
	{
		used &= ~(1 << param.index);
	}

	public Vector3 GetBoardCenter()
	{
		return TransformPoint(board.transform.localPosition);
	}

	public Vector3? GetJumpCharaPosition()
	{
		CharacterState_Decoparts_Seesaw[] array = charas;
		foreach (CharacterState_Decoparts_Seesaw characterState_Decoparts_Seesaw in array)
		{
			if (characterState_Decoparts_Seesaw != null && characterState_Decoparts_Seesaw.Jumping)
			{
				return characterState_Decoparts_Seesaw.GetCharaPosition();
			}
		}
		return null;
	}

	public bool IsJumpeMode()
	{
		CharacterState_Decoparts_Seesaw[] array = charas;
		foreach (CharacterState_Decoparts_Seesaw characterState_Decoparts_Seesaw in array)
		{
			if (characterState_Decoparts_Seesaw != null && (characterState_Decoparts_Seesaw.Jumped || characterState_Decoparts_Seesaw.Jumping || characterState_Decoparts_Seesaw.GetMode() == CharacterState_Decoparts_Seesaw.PlayMode.WaitJump))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsEdgeAngular()
	{
		float num = maxBoardAngle * 0.95f;
		return angle < 0f - num || num < angle;
	}

	public bool OnTop(RoutineParam param)
	{
		float num = maxBoardAngle * 0.95f;
		return (param.index == 0 && angle > num) || (param.index == 1 && angle < 0f - num);
	}

	public bool OnBottom(RoutineParam param)
	{
		float num = maxBoardAngle * 0.95f;
		return (param.index == 1 && angle > num) || (param.index == 0 && angle < 0f - num);
	}

	public Vector3 GetCenterCharaPosition(float a)
	{
		return board.GetCenterCharaPosition(a);
	}

	public void GetOn(CharacterState_Decoparts_Seesaw chara, RoutineParam param)
	{
		charas[param.index] = chara;
		assignCount++;
	}

	public void GetOff(RoutineParam param)
	{
		if (charas[param.index] != null)
		{
			charas[param.index] = null;
			assignCount--;
		}
	}

	public bool ExistPartner(RoutineParam param)
	{
		return charas[1 - param.index] != null;
	}

	public int GetPartnerJumpCount(RoutineParam param)
	{
		CharacterState_Decoparts_Seesaw characterState_Decoparts_Seesaw = charas[1 - param.index];
		return (characterState_Decoparts_Seesaw != null) ? characterState_Decoparts_Seesaw.GetJumpCount() : 0;
	}

	public CharacterState_Decoparts_Seesaw.PlayMode GetPartnerMode(RoutineParam param)
	{
		CharacterState_Decoparts_Seesaw characterState_Decoparts_Seesaw = charas[1 - param.index];
		if (characterState_Decoparts_Seesaw == null)
		{
			return CharacterState_Decoparts_Seesaw.PlayMode.None;
		}
		return characterState_Decoparts_Seesaw.GetMode();
	}

	public bool IsRowed()
	{
		return charas[0] != null && charas[1] != null;
	}

	public SeesawBoard.CharaTransform GetCatTransform(RoutineParam param)
	{
		return board.GetCharaTransform(param.index);
	}

	public bool IsStoped()
	{
		return true;
	}

	public bool IsPlaying(RoutineParam param)
	{
		return true;
	}

	protected override void Update()
	{
		base.Update();
		if (!objManager.IsFixed())
		{
			board.SetAngle(angle);
		}
		if (assignCount <= 0)
		{
			return;
		}
		float num = 0f;
		bool flag = false;
		if (assignCount == 1)
		{
			if (charas[0] != null)
			{
				num = 0f - forceOnOneSide;
				rowedTurn = true;
			}
			else
			{
				num = forceOnOneSide;
				rowedTurn = false;
			}
		}
		else
		{
			num = ((!charas[0].Jumping && !charas[1].Jumping) ? ((!rowedTurn) ? forceRowed : (0f - forceRowed)) : ((!charas[0].Jumping) ? (0f - forceOnOneSide) : forceOnOneSide));
			if (charas[0].Jumped || charas[1].Jumped)
			{
				flag = true;
				rowedTurn = charas[0].Jumped;
				stopTime = 0f;
			}
		}
		float num2 = Time.deltaTime;
		if (stopTime <= 0f)
		{
			if (angle > speedDownAngular && num > 0f)
			{
				num2 *= Mathf.InverseLerp(maxBoardAngle, speedDownAngular, angle) * speedDownDt + (1f - speedDownDt);
			}
			else if (angle < 0f - speedDownAngular && num < 0f)
			{
				num2 *= Mathf.InverseLerp(0f - maxBoardAngle, 0f - speedDownAngular, angle) * speedDownDt + (1f - speedDownDt);
			}
			if (flag)
			{
				num2 *= landingAccele;
			}
			boardAngularVelocity += num * num2;
			boardAngularVelocity = Mathf.Clamp(boardAngularVelocity, 0f - maxBoardAngularSpeed, maxBoardAngularSpeed);
			angle += boardAngularVelocity * num2;
			if (angle > maxBoardAngle)
			{
				angle = maxBoardAngle;
				boardAngularVelocity = 0f;
				rowedTurn = true;
				stopTime = UnityEngine.Random.Range(minStopTime, maxStopTime);
			}
			else if (angle < 0f - maxBoardAngle)
			{
				angle = 0f - maxBoardAngle;
				boardAngularVelocity = 0f;
				rowedTurn = false;
				stopTime = UnityEngine.Random.Range(minStopTime, maxStopTime);
			}
		}
		else
		{
			stopTime -= num2;
		}
		board.SetAngle(angle);
	}

	protected override void OnChangePosition()
	{
		board.SetAngle(angle);
	}

	protected override void OnChangeTurn()
	{
		board.SetAngle(angle);
	}

	public Vector3 GetStandOffset(RoutineParam param)
	{
		return RevisionTurn(board.standOffset[param.index]);
	}

	public Vector3 GetSitOffset(RoutineParam param)
	{
		return RevisionTurn(board.sitOffset[param.index]);
	}

	private bool _IsBusyCenter()
	{
		if ((used & 3) != 3)
		{
			return true;
		}
		return (used & 4) != 0;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 localPosition = chara.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			if ((used & (1 << i)) == 0 && (i != 2 || !_IsBusyCenter()))
			{
				Vector3 vector = TransformPoint(entryPoints[i]);
				if (!((vector - localPosition).sqrMagnitude > 0.2f))
				{
					RoutineParam routineParam = new RoutineParam();
					routineParam.entryPoint = vector;
					routineParam.sitStartPoint = TransformPoint(sitStartPoints[i]);
					routineParam.index = i;
					used |= 1 << i;
					return CreateParam((i == 2) ? CharacterState.Decoparts_Seesaw2 : CharacterState.Decoparts_Seesaw, routineParam);
				}
			}
		}
		return null;
	}

	public void BeginUsed()
	{
		usedCount++;
	}

	public void EndUsed()
	{
		usedCount--;
	}

	public int GetUsedCount()
	{
		return usedCount;
	}
}
