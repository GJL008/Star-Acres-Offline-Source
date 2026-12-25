using UnityEngine;

public class SalarDeUyuni : DecopartsManager
{
	public class RoutineParam
	{
		public int index;

		public int useFlag;

		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 actionPoint;

		public float minActionTime;

		public float maxActionTime;

		public float colorAlphaSpeed;
	}

	[SerializeField]
	private Vector3[] m_EntryPoint;

	[SerializeField]
	private Vector3[] m_MiddlePoint;

	[SerializeField]
	private Vector3[] m_ActionPoint;

	[SerializeField]
	private float[] m_MinActionTime;

	[SerializeField]
	private float[] m_MaxActionTime;

	[SerializeField]
	private float m_ColorAlphaSpeed = 0.5f;

	[SerializeField]
	private GameObject m_Mask;

	private int used;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoint);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return used == (1 << m_EntryPoint.Length) - 1;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << entryPointIndex) & used) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoint.Length; i++)
		{
			int num = 1 << i;
			if ((num & used) == 0)
			{
				Vector3 vector2 = GetEntryPoints()[i];
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					used |= num;
					RoutineParam routineParam = new RoutineParam();
					routineParam.index = i;
					routineParam.useFlag = num;
					routineParam.entryPoint = vector2;
					routineParam.middlePoint = RevisionTurn(m_MiddlePoint[i]);
					routineParam.actionPoint = RevisionTurn(m_ActionPoint[i]);
					routineParam.minActionTime = m_MinActionTime[i];
					routineParam.maxActionTime = m_MaxActionTime[i];
					routineParam.colorAlphaSpeed = m_ColorAlphaSpeed;
					return CreateParam(CharacterState.Decoparts_SalarDeUyuni, routineParam);
				}
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public void SetActiveMask(bool enabled)
	{
		m_Mask.SetActive(enabled);
	}
}
