using UnityEngine;

public class CloudHouse : DecopartsManager
{
	private enum VisiableState
	{
		Visiable = 0,
		Invisiable = 1
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 thresholdPoint;

		public Vector3 stayPoint;

		public Vector3 stepPoint;

		public Vector3 sitPoint;

		public float stayAnimTime;

		public float jumpSpeed;

		public float jumpHeight;

		public float lookAroundMinTime;

		public float lookAroundMaxTime;

		public float sitParsent;

		public float minSitTime;

		public float maxSitTime;

		public int minStayCount;

		public int maxStayCount;
	}

	private enum ActionType
	{
		ENTER = 0,
		RIDE = 1,
		NONE = 2
	}

	private const string TAP_ANIMATION = "DecopartsTap";

	private const string TAP_ANIMATION2 = "DecopartsTap2";

	private const string HOUSE_ANIMATION = "DecoTreeHouse3";

	[SerializeField]
	private Vector3 m_EntryPoint;

	[SerializeField]
	private Vector3 m_ThresholdPoint;

	[SerializeField]
	private Vector3 m_LandingPoint;

	[SerializeField]
	private Vector3 m_JumpPoint;

	[SerializeField]
	private Vector3[] m_StayPoints;

	[SerializeField]
	private Vector3[] m_Stairs;

	[SerializeField]
	private GameObject m_CloseDoorObject;

	[SerializeField]
	private float m_StayAnimTime = 0.8f;

	[SerializeField]
	private float m_JumpSpeed = 0.8f;

	[SerializeField]
	private float m_JumpHeight = 0.8f;

	[SerializeField]
	private int m_MaxEnteringCount = 2;

	[SerializeField]
	private int m_MinStayCount = 3;

	[SerializeField]
	private int m_MaxStayCount = 4;

	[SerializeField]
	private float m_ExitRoomInterval = 1f;

	[SerializeField]
	private int m_enterProbability = 50;

	[SerializeField]
	private Vector3 m_StepPoint;

	[SerializeField]
	private Vector3 m_SitPoint;

	[SerializeField]
	private float m_LookAroundMinTime = 1.5f;

	[SerializeField]
	private float m_LookAroundMaxTime = 5f;

	[SerializeField]
	private float m_SitParsent = 0.5f;

	[SerializeField]
	private float m_MinSitTime = 5f;

	[SerializeField]
	private float m_MaxSitTime;

	[SerializeField]
	private int m_MaxRidingCount = 1;

	[SerializeField]
	private float m_param1;

	[SerializeField]
	private float m_param2;

	[SerializeField]
	private float m_param3;

	[SerializeField]
	private float m_param4;

	[SerializeField]
	private float m_param5;

	[SerializeField]
	private float m_param6;

	[SerializeField]
	private exSprite invisiableSprite;

	private int m_OpenDoorRequestCount;

	private int m_EnteringCount;

	private int m_RidingCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	public bool Jumping;

	private int used;

	private VisiableState state;

	private Color defaultColor;

	private Color targetColor;

	public float time;

	private Animation animation;

	public float Param1
	{
		get
		{
			return m_param1;
		}
	}

	public float Param2
	{
		get
		{
			return m_param2;
		}
	}

	public float Param3
	{
		get
		{
			return m_param3;
		}
	}

	public float Param4
	{
		get
		{
			return m_param4;
		}
	}

	public float Param5
	{
		get
		{
			return m_param5;
		}
	}

	public float Param6
	{
		get
		{
			return m_param6;
		}
	}

	public Animation m_Animation
	{
		get
		{
			if (animation != null)
			{
				return animation;
			}
			animation = GetComponentInChildren<Animation>();
			return animation;
		}
	}

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(new Vector3[1] { m_EntryPoint });
	}

	public override bool IsBusy()
	{
		return m_EnteringCount > 0 || m_RidingCount > 0;
	}

	public override bool IsAllBusy()
	{
		return m_EnteringCount >= m_MaxEnteringCount && m_RidingCount >= m_MaxRidingCount;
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

	public void FinishRiding()
	{
		m_RidingCount--;
	}

	protected override void Awake()
	{
		base.Awake();
		m_EnteringCount = 0;
		m_RidingCount = 0;
		time = 0f;
		exSprite exSprite2 = invisiableSprite;
		state = VisiableState.Visiable;
		Color color = (defaultColor = exSprite2.color);
		color.a *= 0f;
		targetColor = color;
	}

	public Vector3[] getStairsPos()
	{
		Vector3[] array = new Vector3[m_Stairs.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = TransformPoint(m_Stairs[i]);
		}
		return array;
	}

	public Vector3 getLandingPosition()
	{
		return TransformPoint(m_LandingPoint);
	}

	public Vector3 getJumpPosition()
	{
		return TransformPoint(m_JumpPoint);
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
		while (num < m_MaxEnteringCount)
		{
			if ((vector2 - vector).sqrMagnitude > 0.2f)
			{
				return null;
			}
			ActionType actionType = SelectActionType();
			if (actionType == ActionType.ENTER)
			{
				m_EnteringCount++;
			}
			else
			{
				if (actionType != ActionType.RIDE)
				{
					num++;
					continue;
				}
				m_RidingCount++;
			}
			RoutineParam routineParam = new RoutineParam();
			routineParam.entryPoint = vector2;
			routineParam.thresholdPoint = RevisionTurn(m_ThresholdPoint);
			routineParam.stayPoint = RevisionTurn(m_StayPoints[num]);
			routineParam.stayAnimTime = m_StayAnimTime;
			routineParam.jumpSpeed = m_JumpSpeed;
			routineParam.jumpHeight = m_JumpHeight;
			routineParam.minStayCount = m_MinStayCount;
			routineParam.maxStayCount = m_MaxStayCount;
			routineParam.stepPoint = RevisionTurn(m_StepPoint);
			routineParam.sitPoint = RevisionTurn(m_SitPoint);
			routineParam.lookAroundMinTime = m_LookAroundMinTime;
			routineParam.lookAroundMaxTime = m_LookAroundMaxTime;
			routineParam.sitParsent = m_SitParsent;
			routineParam.minSitTime = m_MinSitTime;
			routineParam.maxSitTime = m_MaxSitTime;
			return CreateParam(ChangeState(actionType), routineParam);
		}
		return null;
	}

	public void RequestLockAnimation(bool isLock)
	{
		if (isLock)
		{
			m_LockRequestCount++;
		}
		else
		{
			m_LockRequestCount--;
		}
	}

	public void OpenDoor()
	{
		state = VisiableState.Invisiable;
		time = 1f;
	}

	public void CloseDoor()
	{
		if (m_OpenDoorRequestCount == 0)
		{
			state = VisiableState.Visiable;
			time = 0f;
		}
	}

	public void RequestOpenDoor(bool open)
	{
		if (open)
		{
			m_OpenDoorRequestCount++;
		}
		else
		{
			m_OpenDoorRequestCount--;
		}
	}

	public void ResetDoor()
	{
		m_OpenDoorRequestCount = 0;
	}

	public bool CanExitRoom()
	{
		if (Time.time - m_LastExitTime > m_ExitRoomInterval)
		{
			m_LastExitTime = Time.time;
			return true;
		}
		return false;
	}

	public void PlayTapAnimation()
	{
		if (!IsAnimating() && !IsLockingAnimation())
		{
			if (m_Animation.GetClip("DecopartsTap") != null)
			{
				m_Animation.Play("DecopartsTap");
			}
			if (m_Animation.GetClip("DecopartsTap2") != null)
			{
				m_Animation.Play("DecopartsTap2");
			}
		}
	}

	public bool IsAnimating()
	{
		return m_Animation.isPlaying;
	}

	private bool IsLockingAnimation()
	{
		return m_LockRequestCount > 0;
	}

	private ActionType SelectActionType()
	{
		float num = Random.Range(0, 100);
		if (m_EnteringCount == 0 || num < (float)m_enterProbability)
		{
			return ActionType.ENTER;
		}
		if (m_RidingCount < m_MaxRidingCount)
		{
			return ActionType.RIDE;
		}
		if (m_EnteringCount < m_MaxEnteringCount)
		{
			return ActionType.ENTER;
		}
		return ActionType.NONE;
	}

	private CharacterState ChangeState(ActionType type)
	{
		if (type == ActionType.ENTER)
		{
			return CharacterState.Decoparts_EnterCloudHouse;
		}
		return CharacterState.Decoparts_RideCloudHouse;
	}

	private void _SetDefaultColor()
	{
		exSprite exSprite2 = invisiableSprite;
		exSprite2.color = defaultColor;
	}

	private void _SetColor(float a)
	{
		exSprite exSprite2 = invisiableSprite;
		exSprite2.color = Color.Lerp(targetColor, defaultColor, a);
	}

	protected override void Update()
	{
		base.Update();
		if (!objManager.IsFixed())
		{
			_SetDefaultColor();
			state = VisiableState.Visiable;
			return;
		}
		float deltaTime = Time.deltaTime;
		if (!(time > 1f) && !(time < 0f))
		{
			if (state == VisiableState.Invisiable)
			{
				time -= 0.1f + deltaTime / 100f;
			}
			else
			{
				time += 0.1f + deltaTime / 100f;
			}
			time = Mathf.Clamp01(time);
			_SetColor(time);
		}
	}

	public void PlayAnimation()
	{
		if (IsBusy() && !IsAnimating() && !IsLockingAnimation())
		{
			m_Animation.Play("DecoTreeHouse3");
		}
	}
}
