using System.Collections.Generic;
using UnityEngine;

public class NyankoBus : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 jumpPoint;

		public Vector3 actionPoint;

		public int useFlag;

		public bool standing;

		public float stayAnimTime;

		public float actionTime;

		public float actionStartTiming;

		public int minStayCount;

		public int maxStayCount;

		public int entryNo;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] middlePoints;

	[SerializeField]
	public Vector3[] jumpPoints;

	[SerializeField]
	public Vector3[] actionPoints;

	[SerializeField]
	private float m_StartActionTiming = 0.5f;

	[SerializeField]
	private float m_StayAnimTime = 0.8f;

	[SerializeField]
	private float m_ExitRoomInterval = 1f;

	[SerializeField]
	private float m_ActionTime = 0.1f;

	[SerializeField]
	private int m_MinStayCount = 3;

	[SerializeField]
	private int m_MaxStayCount = 3;

	[SerializeField]
	private int m_MaxEnteringCount = 3;

	[SerializeField]
	private GameObject m_CloseDoorObject;

	[SerializeField]
	private GameObject m_OpenDoorObject;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_NyankoBus;

	[SerializeField]
	private TapSound m_actionSound;

	private int m_OpenDoorRequestCount;

	private int m_LockRequestCount;

	private float m_LastExitTime;

	private QueueSystem queue;

	private bool acceptable = true;

	private int used;

	private Stack<int> m_entryStack = new Stack<int>();

	public bool Play { get; private set; }

	public override Vector3[] GetEntryPoints()
	{
		return queue.GetEntryPoints();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return queue.IsBusyByEntryPoint(entryPointIndex);
	}

	public override bool UsedQueueSystem()
	{
		return true;
	}

	protected override Param IsUsable(Character chara)
	{
		return queue.IsUsable(chara);
	}

	public override bool AcceptableFromQueue()
	{
		return acceptable && !_Full();
	}

	public override bool IsBusy()
	{
		return m_entryStack.Count < m_MaxEnteringCount;
	}

	public override bool IsAllBusy()
	{
		return m_entryStack.Count <= 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
		if (m_entryStack.Count >= m_MaxEnteringCount)
		{
			Play = false;
			acceptable = true;
		}
	}

	public bool _Full()
	{
		return used > m_MaxEnteringCount;
	}

	public void PlayRandomSE()
	{
		if (m_actionSound != null)
		{
			m_actionSound.PlayForceRandomSE();
		}
	}

	protected override void Awake()
	{
		base.Awake();
		queue = GetComponent<QueueSystem>();
		used = 0;
		acceptable = true;
		for (int num = m_MaxEnteringCount - 1; num >= 0; num--)
		{
			m_entryStack.Push(num);
		}
	}

	public RoutineParam Assign(Character chara)
	{
		if (m_entryStack.Count <= 0)
		{
			return null;
		}
		RoutineParam routineParam = new RoutineParam();
		int num = m_entryStack.Pop();
		int num2 = 1 << num;
		used |= num2;
		if (num == 0)
		{
			routineParam.standing = true;
		}
		else
		{
			routineParam.standing = false;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		routineParam.entryPoint = RevisionTurn(entryPoints[num]);
		routineParam.middlePoint = RevisionTurn(middlePoints[num]);
		routineParam.jumpPoint = RevisionTurn(jumpPoints[num]);
		routineParam.actionPoint = RevisionTurn(actionPoints[num]);
		routineParam.stayAnimTime = m_StayAnimTime;
		routineParam.actionTime = m_ActionTime;
		routineParam.actionStartTiming = m_StartActionTiming;
		routineParam.minStayCount = m_MinStayCount;
		routineParam.maxStayCount = m_MaxStayCount;
		routineParam.useFlag = num2;
		routineParam.entryNo = num;
		if (m_entryStack.Count <= 0)
		{
			Play = true;
		}
		return routineParam;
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
		m_CloseDoorObject.SetActive(false);
		m_OpenDoorObject.SetActive(true);
		m_OpenDoorRequestCount++;
	}

	public void CloseDoor()
	{
		m_OpenDoorRequestCount--;
		if (m_OpenDoorRequestCount == 0)
		{
			m_CloseDoorObject.SetActive(true);
			m_OpenDoorObject.SetActive(false);
		}
	}

	public void ExitDeco(int no)
	{
		m_entryStack.Push(no);
	}

	public void ResetDoor()
	{
		m_OpenDoorRequestCount = 0;
		m_CloseDoorObject.SetActive(true);
		m_OpenDoorObject.SetActive(false);
	}

	public void ResetParam()
	{
		m_entryStack.Clear();
		for (int num = m_MaxEnteringCount - 1; num >= 0; num--)
		{
			m_entryStack.Push(num);
		}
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
			if (GetComponent<Animation>().GetClip("DecopartsTap") != null)
			{
				GetComponent<Animation>().Play("DecopartsTap");
			}
			if (GetComponent<Animation>().GetClip("DecopartsTap2") != null)
			{
				GetComponent<Animation>().Play("DecopartsTap2");
			}
		}
	}

	public void PlayAnimation()
	{
		if (!IsAnimating() && !IsLockingAnimation())
		{
			int num = Random.Range(0, GetComponent<Animation>().GetClipCount() - 1);
			GetComponent<Animation>().Play("DecoHouse" + num);
		}
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	private bool IsLockingAnimation()
	{
		return m_LockRequestCount > 0;
	}
}
