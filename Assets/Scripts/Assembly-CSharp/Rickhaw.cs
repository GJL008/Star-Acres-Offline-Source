using UnityEngine;

public class Rickhaw : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 ridePoint;

		public Vector3 lookPoint;

		public float minSitTime;

		public float maxSitTime;

		public int characterIndex;

		public int minTurm;

		public int maxTurm;
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_JumpPoints;

	[SerializeField]
	private Vector3[] m_RidePoints;

	[SerializeField]
	private Vector3 m_LookPoint;

	public bool m_IsPlaying;

	public bool m_IsRiderAssign;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

	[SerializeField]
	private int minTurm = 2;

	[SerializeField]
	private int maxTurm = 4;

	private CharacterState_Decoparts_Rickhaw[] charas;

	private int used;

	[SerializeField]
	public float maxWaitTime = 10f;

	[SerializeField]
	public float waitActionInterval = 0.5f;

	[SerializeField]
	private GameObject onRickhaw;

	[SerializeField]
	private GameObject offRickhaw;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_Rickhaw;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << entryPointIndex) & used) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(RoutineParam param)
	{
		int characterIndex = param.characterIndex;
		used &= ~(1 << characterIndex);
		charas[characterIndex] = null;
		m_IsRiderAssign = false;
	}

	public void IsOnRickhaw(bool isOn)
	{
		if (isOn)
		{
			onRickhaw.SetActive(true);
			offRickhaw.SetActive(false);
		}
		else
		{
			onRickhaw.SetActive(false);
			offRickhaw.SetActive(true);
		}
	}

	protected override void Awake()
	{
		base.Awake();
		charas = new CharacterState_Decoparts_Rickhaw[m_EntryPoints.Length];
		used = 0;
	}

	public void Assign(CharacterState_Decoparts_Rickhaw chara, RoutineParam param)
	{
		charas[param.characterIndex] = chara;
		if (param.characterIndex == 0)
		{
			m_IsRiderAssign = true;
		}
	}

	public void Release(CharacterState_Decoparts_Rickhaw chara, RoutineParam param)
	{
		int characterIndex = param.characterIndex;
		if (charas[characterIndex] == chara)
		{
			charas[characterIndex] = null;
		}
		if (characterIndex == 0)
		{
			m_IsRiderAssign = false;
		}
	}

	public CharacterState_Decoparts_Rickhaw GetPartner(RoutineParam param)
	{
		int characterIndex = param.characterIndex;
		return charas[m_EntryPoints.Length - 1 - characterIndex];
	}

	public int GetPartnerCount(RoutineParam param)
	{
		int num = 0;
		CharacterState_Decoparts_Rickhaw[] array = charas;
		foreach (CharacterState_Decoparts_Rickhaw characterState_Decoparts_Rickhaw in array)
		{
			if (characterState_Decoparts_Rickhaw != null)
			{
				num++;
			}
		}
		return num;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			int num = 1 << i;
			if ((num & used) == 0 && !((m_EntryPoints[i] - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = TransformPoint(m_EntryPoints[i]);
				routineParam.jumpPoint = TransformPoint(m_JumpPoints[i]);
				routineParam.ridePoint = TransformPoint(m_RidePoints[i]);
				routineParam.lookPoint = TransformPoint(m_LookPoint);
				routineParam.minSitTime = minSitTime;
				routineParam.maxSitTime = maxSitTime;
				routineParam.minTurm = minTurm;
				routineParam.maxTurm = maxTurm;
				routineParam.characterIndex = i;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
