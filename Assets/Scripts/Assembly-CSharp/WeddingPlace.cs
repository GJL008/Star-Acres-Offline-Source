using System;
using System.Collections.Generic;
using UnityEngine;

public class WeddingPlace : DecopartsManager
{
	public enum State
	{
		NONE = 0,
		GO_TO_STARTPOINT = 1,
		WAIT_SITDOWN = 2,
		TO_TURN_POINT_GROOM_BRIDE = 3,
		ENTERING_GROOM_BRIDE = 4,
		READY_BGM = 5,
		PLAYING_BGM = 6,
		OUT_GROOM_BRIDE = 7,
		EXIT = 8
	}

	public enum RoleType
	{
		GROOM = 0,
		BRIDE = 1,
		PRIEST = 2,
		GUEST = 3
	}

	[Serializable]
	public class Groom
	{
		public Vector3 startPoint;

		public Vector3 turnPoint;

		public Vector3 mainPoint;

		public Vector3 endPoint;
	}

	[Serializable]
	public class Bride
	{
		public Vector3 startPoint;

		public Vector3 turnPoint;

		public Vector3 mainPoint;

		public Vector3 endPoint;
	}

	[Serializable]
	public class Priest
	{
		public Vector3 startPoint;

		public List<Vector3> thresholdPoints;

		public Vector3 mainPoint;

		public Vector3 endPoint;
	}

	[Serializable]
	public class Guest
	{
		public Vector3 startPointLeft;

		public List<Vector3> turnPointsLeft;

		public List<Vector3> seatFrontLeft;

		public Vector3 startPointRight;

		public List<Vector3> turnPointsRight;

		public List<Vector3> seatFrontRight;

		public float sitTime;
	}

	public class RoutineParam
	{
		public int useMask;

		public RoleType roleType;

		public bool isRight;

		public int guestIndex;
	}

	private const int TYPE_GROOM = 0;

	private const int TYPE_BRIDE = 1;

	private const int TYPE_PRIEST = 2;

	public const int SEAT_CAPACITY = 2;

	public const int HOST_MAX_COUNT = 3;

	public const int GUEST_MAX_COUNT = 12;

	public State m_State;

	public Groom m_GroomParam;

	public CharacterState_Decoparts_WeddingPlace m_GroomChara;

	public Bride m_BrideParam;

	public CharacterState_Decoparts_WeddingPlace m_BrideChara;

	public Priest m_PriestParam;

	public CharacterState_Decoparts_WeddingPlace m_PriestChara;

	public Guest m_GuestParam;

	public List<CharacterState_Decoparts_WeddingPlace> m_GuestCharas;

	[SerializeField]
	public WeddingEffect m_WeddingEffect;

	[SerializeField]
	public Animation m_HeartEffect;

	[SerializeField]
	public Vector3 m_LookTargetFrontUpPoint;

	[SerializeField]
	public Vector3 m_LookTargetFrontDownPoint;

	[SerializeField]
	public Vector3 m_LookTargetBackUpPoint;

	[SerializeField]
	public Vector3 m_LookTargetBackDownPoint;

	[SerializeField]
	public Vector3 m_EntryPointLeft;

	[SerializeField]
	public Vector3 m_EntryPointRight;

	[SerializeField]
	public List<Vector3> m_SitPoints;

	[SerializeField]
	public Vector3 m_SitOffset;

	[SerializeField]
	public float m_BGMTime = 10f;

	[SerializeField]
	public float m_WaitSitDownTime = 25f;

	[SerializeField]
	public float m_BrideWalkStopTime = 1f;

	private int m_UseMask;

	public bool HasArrivedHosts()
	{
		return m_GroomChara != null && m_GroomChara.m_HasArrivedStartPoint && m_BrideChara != null && m_BrideChara.m_HasArrivedStartPoint && m_PriestChara != null && m_PriestChara.m_HasArrivedStartPoint;
	}

	public bool HasSitDownGuests()
	{
		for (int i = 0; i < m_GuestCharas.Count; i++)
		{
			if (!m_GuestCharas[i].m_HasSitDown)
			{
				return false;
			}
		}
		return true;
	}

	public bool HasReadyToPlayBGM()
	{
		return m_GroomChara != null && m_GroomChara.m_HasReadyToPlayBGM && m_BrideChara != null && m_BrideChara.m_HasReadyToPlayBGM && m_PriestChara != null && m_PriestChara.m_HasReadyToPlayBGM;
	}

	public bool HasFinishBGM()
	{
		return m_GroomChara != null && m_GroomChara.m_HasFinishBGM && m_BrideChara != null && m_BrideChara.m_HasFinishBGM && m_PriestChara != null && m_PriestChara.m_HasFinishBGM;
	}

	public bool HasFinishWedding()
	{
		return m_GroomChara != null && m_GroomChara.m_HasArrivedExitPoint && m_BrideChara != null && m_BrideChara.m_HasArrivedExitPoint;
	}

	public void RequestPlayBGM()
	{
		PlayBGM();
	}

	public void RequestStopBGM()
	{
		StopBGM();
	}

	public void RequestHeartAnimation()
	{
		m_HeartEffect.Play();
	}

	public void RequestEffect(Vector3 position)
	{
		m_WeddingEffect.EffectStart(position);
	}

	public override Vector3[] GetEntryPoints()
	{
		Vector3[] p = new Vector3[15]
		{
			m_EntryPointLeft, m_EntryPointRight, m_EntryPointLeft, m_EntryPointRight, m_EntryPointLeft, m_EntryPointRight, m_EntryPointLeft, m_EntryPointRight, m_EntryPointLeft, m_EntryPointRight,
			m_EntryPointLeft, m_EntryPointRight, m_EntryPointLeft, m_EntryPointRight, m_EntryPointLeft
		};
		return RevisionTurn(p);
	}

	public override bool IsBusy()
	{
		return m_UseMask != 0;
	}

	public override bool IsAllBusy()
	{
		int num = 32767;
		bool flag = (m_UseMask & num) == num;
		return (m_UseMask & num) == num;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public override bool IsBusyByEntryPoint(int index)
	{
		bool flag = (m_UseMask & (1 << index)) != 0;
		return (m_UseMask & (1 << index)) != 0;
	}

	protected override void Awake()
	{
		base.Awake();
		m_UseMask = 0;
		m_GuestCharas = new List<CharacterState_Decoparts_WeddingPlace>();
	}

	protected override void Update()
	{
		base.Update();
		if (!IsBusy())
		{
			m_State = State.NONE;
		}
		switch (m_State)
		{
		case State.NONE:
			m_State = (IsBusy() ? State.GO_TO_STARTPOINT : m_State);
			break;
		case State.GO_TO_STARTPOINT:
			m_State = ((!HasArrivedHosts()) ? m_State : State.WAIT_SITDOWN);
			break;
		case State.WAIT_SITDOWN:
			m_State = ((!HasSitDownGuests()) ? m_State : State.TO_TURN_POINT_GROOM_BRIDE);
			break;
		case State.TO_TURN_POINT_GROOM_BRIDE:
			m_State = ((!m_GroomChara.m_HasArrivedTurnPoint || !m_BrideChara.m_HasArrivedTurnPoint) ? m_State : State.ENTERING_GROOM_BRIDE);
			break;
		case State.ENTERING_GROOM_BRIDE:
			m_State = ((!m_GroomChara.m_HasArrivedMainPoint || !m_BrideChara.m_HasArrivedMainPoint) ? m_State : State.READY_BGM);
			break;
		case State.READY_BGM:
			m_State = ((!HasReadyToPlayBGM()) ? m_State : State.PLAYING_BGM);
			break;
		case State.PLAYING_BGM:
			m_State = ((!HasFinishBGM()) ? m_State : State.OUT_GROOM_BRIDE);
			break;
		case State.OUT_GROOM_BRIDE:
			m_State = ((!HasFinishWedding()) ? m_State : State.EXIT);
			break;
		case State.EXIT:
			m_State = ((m_GroomChara != null) ? m_State : State.NONE);
			break;
		}
	}

	public void Finish(int useFlag)
	{
		m_UseMask &= ~useFlag;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < 15; i++)
		{
			int num = 1 << i;
			if ((num & m_UseMask) != 0)
			{
				continue;
			}
			Vector3 vector2 = RevisionTurn(m_EntryPointLeft);
			Vector3 vector3 = RevisionTurn(m_EntryPointRight);
			if (!(0.2f < (vector2 - vector).sqrMagnitude) || !(0.2f < (vector3 - vector).sqrMagnitude))
			{
				m_UseMask |= num;
				RoutineParam routineParam = new RoutineParam();
				routineParam.useMask = num;
				switch (i)
				{
				case 0:
					routineParam.roleType = RoleType.GROOM;
					break;
				case 1:
					routineParam.roleType = RoleType.BRIDE;
					break;
				case 2:
					routineParam.roleType = RoleType.PRIEST;
					break;
				default:
					routineParam.guestIndex = i - 3;
					routineParam.roleType = RoleType.GUEST;
					routineParam.isRight = routineParam.guestIndex < 6;
					break;
				}
				return CreateParam(CharacterState.Decoparts_WeddingPlace, routineParam);
			}
		}
		return null;
	}
}
