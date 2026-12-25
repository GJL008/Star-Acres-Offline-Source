using UnityEngine;

public class HalloweenDeadTree : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 jumpPoint;

		public Vector3 exitPoint;

		public Animation LeftAnimation;

		public Animation RightAnimation;

		public float jumpHeight;
	}

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_JumpPoint;

	[SerializeField]
	private Vector3 m_ExitPoint;

	[SerializeField]
	private Animation LeftAnimation;

	[SerializeField]
	private Animation RightAnimation;

	[SerializeField]
	private int m_MaxEnteringCount = 1;

	[SerializeField]
	private float m_JumpHeight = 1f;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_HalloweenDeadTree;

	private Vector3 IvyDefaultPosition = new Vector3(0f, 0f, -0.02f);

	private int m_EnteringCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(new Vector3[1] { m_EntryPoint });
	}

	public override bool IsBusy()
	{
		return m_EnteringCount > 0;
	}

	public override bool IsAllBusy()
	{
		return m_EnteringCount >= m_MaxEnteringCount;
	}

	public override bool IsBusyByEntryPoint(int i)
	{
		return IsAllBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish()
	{
		m_EnteringCount--;
	}

	protected override void Awake()
	{
		base.Awake();
		m_EnteringCount = 0;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(m_EntryPoint);
		int num = 0;
		if (num < m_MaxEnteringCount)
		{
			if ((vector2 - vector).sqrMagnitude > 0.2f)
			{
				return null;
			}
			m_EnteringCount++;
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = vector2;
			routineParam.jumpPoint = RevisionTurn(m_JumpPoint);
			routineParam.exitPoint = RevisionTurn(m_ExitPoint);
			routineParam.LeftAnimation = LeftAnimation;
			routineParam.RightAnimation = RightAnimation;
			routineParam.jumpHeight = m_JumpHeight;
			return CreateParam(changeState, routineParam);
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public void IvySetDefault()
	{
		LeftAnimation.transform.localPosition = IvyDefaultPosition;
		LeftAnimation.transform.rotation = Quaternion.Euler(Vector3.zero);
		RightAnimation.transform.localPosition = IvyDefaultPosition;
		RightAnimation.transform.rotation = Quaternion.Euler(Vector3.zero);
	}

	public void IvyShakeAnimation()
	{
		LeftAnimation.Play(LeftAnimation.transform.name);
		RightAnimation.Play(RightAnimation.transform.name);
	}
}
