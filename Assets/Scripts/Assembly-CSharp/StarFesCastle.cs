using System.Collections.Generic;
using UnityEngine;

public class StarFesCastle : DecopartsManager
{
	public enum ActionType
	{
		ENTER = 0,
		CLIMB = 1,
		MAX = 2
	}

	public class RoutineParam
	{
		public ActionType type;

		public Vector3 entryPoint;

		public int useMask;

		public float waitTime;

		public List<Vector3> inPoints = new List<Vector3>();

		public List<Vector3> outPoints = new List<Vector3>();
	}

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private List<Vector3> m_climbPoints;

	[SerializeField]
	private Vector3 m_singPoint;

	[SerializeField]
	private List<Vector3> m_enterPoints;

	[SerializeField]
	private List<Vector3> m_leavePoints;

	private int sits;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_StarFesCastle;

	[SerializeField]
	private float m_climbWaitTime;

	[SerializeField]
	private float m_enterWaitTime;

	[SerializeField]
	private GameObject m_openedDoor;

	[SerializeField]
	private GameObject m_closedDoor;

	[SerializeField]
	private List<exSprite> m_lumpSprites;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return sits != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << entryPoints.Length) - 1;
		return (sits & num) == num;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (sits & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		SetLump(false);
		base.Awake();
		sits = 0;
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
	}

	public void OpenDoor()
	{
		m_closedDoor.SetActive(false);
		m_openedDoor.SetActive(true);
	}

	public void CloseDoor()
	{
		m_closedDoor.SetActive(true);
		m_openedDoor.SetActive(false);
	}

	public void SetLump(bool isEnable)
	{
		foreach (exSprite lumpSprite in m_lumpSprites)
		{
			lumpSprite.enabled = isEnable;
		}
	}

	public void SetLumpAlpha(float a)
	{
		foreach (exSprite lumpSprite in m_lumpSprites)
		{
			lumpSprite.color = new Color(1f, 1f, 1f, a);
		}
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 entryPoint = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((sits & num) != 0 || new Vector2(entryPoint.x - vector.x, entryPoint.y - vector.y).sqrMagnitude > 0.2f)
			{
				continue;
			}
			RoutineParam routineParam = new RoutineParam();
			routineParam.type = (ActionType)i;
			routineParam.entryPoint = entryPoint;
			routineParam.useMask = num;
			routineParam.waitTime = ((i != 0) ? m_climbWaitTime : m_enterWaitTime);
			RoutineParam routineParam2 = routineParam;
			if (i == 0)
			{
				foreach (Vector3 enterPoint in m_enterPoints)
				{
					routineParam2.inPoints.Add(RevisionTurn(enterPoint));
				}
				foreach (Vector3 leavePoint in m_leavePoints)
				{
					routineParam2.outPoints.Add(RevisionTurn(leavePoint));
				}
			}
			else
			{
				foreach (Vector3 climbPoint in m_climbPoints)
				{
					routineParam2.inPoints.Add(RevisionTurn(climbPoint));
				}
				routineParam2.inPoints.Add(RevisionTurn(m_singPoint));
				routineParam2.outPoints.Add(RevisionTurn(entryPoints[0]));
			}
			sits |= routineParam2.useMask;
			return CreateParam(changeState, routineParam2);
		}
		return null;
	}
}
