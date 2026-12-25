using UnityEngine;

public class VictoryStand : DecopartsManager
{
	public enum ActionType
	{
		First = 0,
		Second = 1,
		Third = 2,
		Audience = 3
	}

	public class RoutineParam
	{
		public int characterIndex;

		public bool getReady;

		public Vector3 entryPoint;

		public Vector3 actionPoint;

		public Vector3 landingPoint;

		public ActionType type;
	}

	private const int MAX_PLAYER_NUMBER = 3;

	[SerializeField]
	private bool simultaneousUse = true;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] actionPoints;

	[SerializeField]
	public Vector3[] landingPoints;

	[SerializeField]
	private ActionType[] types;

	[SerializeField]
	private Vector3 EndPosition;

	[SerializeField]
	public int ProbabilityGetAngry;

	[SerializeField]
	public int ProbabilityAllSleeping;

	private CharacterState_Decoparts_VictoryStand[] charas;

	private bool[] getReady;

	private int used;

	[SerializeField]
	public float waitActionInterval = 0.5f;

	[SerializeField]
	public float maxWaitTime = 10f;

	[SerializeField]
	public int minActionTime = 5;

	[SerializeField]
	public int maxActionTime = 10;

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
		return used == (1 << entryPoints.Length) - 1;
	}

	public override bool IsPlayingAnimation()
	{
		return IsBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << entryPointIndex) & used) != 0;
	}

	public void Finish(RoutineParam param)
	{
		int characterIndex = param.characterIndex;
		used &= ~(1 << characterIndex);
		charas[characterIndex] = null;
	}

	protected override void Awake()
	{
		base.Awake();
		charas = new CharacterState_Decoparts_VictoryStand[entryPoints.Length];
		getReady = new bool[entryPoints.Length];
		used = 0;
	}

	public void Assign(CharacterState_Decoparts_VictoryStand chara, RoutineParam param)
	{
		charas[param.characterIndex] = chara;
		getReady[param.characterIndex] = false;
	}

	public void Release(CharacterState_Decoparts_VictoryStand chara, RoutineParam param)
	{
		int characterIndex = param.characterIndex;
		if (charas[characterIndex] == chara)
		{
			charas[characterIndex] = null;
		}
		getReady[param.characterIndex] = false;
	}

	public Vector3[] getRoute(RoutineParam param)
	{
		Vector3[] array = new Vector3[2]
		{
			new Vector3(1f, 0.5f, -1.51f),
			new Vector3(4f, 2f, -0.01f)
		};
		Vector3[] array2 = new Vector3[2]
		{
			new Vector3(-3f, 2.5f, 0.49f),
			new Vector3(0f, 4f, 1.99f)
		};
		Vector3[] array3 = ((param.characterIndex % 2 == 0) ? array : array2);
		for (int i = 0; i < array3.Length; i++)
		{
			array3[i] = TransformPoint(array3[i]);
		}
		return array3;
	}

	public void isGetReady(RoutineParam param, bool flag)
	{
		getReady[param.characterIndex] = flag;
	}

	public bool IsAllGetReadyAction()
	{
		bool flag = true;
		for (int i = 0; i < 3; i++)
		{
			flag &= getReady[i];
		}
		return flag;
	}

	public Vector3 getFirstPersonPosition()
	{
		return TransformPoint(landingPoints[0]);
	}

	public int getCurrentAudienceNum()
	{
		CharacterState_Decoparts_VictoryStand[] audience = GetAudience();
		int num = 0;
		for (int i = 0; i < audience.Length; i++)
		{
			if (charas[3 + i] != null)
			{
				num++;
			}
		}
		return num;
	}

	public bool IsSufficientAudienceNum()
	{
		int num = entryPoints.Length - 3;
		if ((float)getCurrentAudienceNum() > Mathf.Ceil((float)num / 2f))
		{
			return true;
		}
		return false;
	}

	public CharacterState_Decoparts_VictoryStand[] GetAudience()
	{
		CharacterState_Decoparts_VictoryStand[] array = new CharacterState_Decoparts_VictoryStand[entryPoints.Length - 3];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = charas[3 + i];
		}
		return array;
	}

	public Vector3 getTossPosition()
	{
		Vector3 zero = Vector3.zero;
		CharacterState_Decoparts_VictoryStand[] audience = GetAudience();
		for (int i = 0; i < audience.Length; i++)
		{
			if (charas[3 + i] != null)
			{
				zero += actionPoints[3 + i];
			}
		}
		zero /= (float)getCurrentAudienceNum();
		zero.z = -0.001f;
		return TransformPoint(zero);
	}

	public Vector3 getEndPosition()
	{
		return TransformPoint(EndPosition);
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < entryPoints.Length; i++)
		{
			int num = 1 << i;
			if ((num & used) == 0 && !((entryPoints[i] - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(entryPoints[i]);
				routineParam.actionPoint = TransformPoint(actionPoints[i]);
				routineParam.landingPoint = TransformPoint(landingPoints[i]);
				routineParam.characterIndex = i;
				routineParam.type = types[i];
				return CreateParam(CharacterState.Decoparts_VictoryStand, routineParam);
			}
		}
		return null;
	}
}
