using System.Collections;
using UnityEngine;

public class TileGate : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 waitPoint;

		public Vector3 exitPoint;
	}

	[SerializeField]
	private Vector3[] m_EntryPoints;

	[SerializeField]
	private Vector3[] m_WaitPoint;

	[SerializeField]
	private Vector3[] m_ExitPoints;

	[SerializeField]
	private Vector3 m_DoorDefaultPosition = new Vector3(0.5f, 1.25f, 0f);

	[SerializeField]
	private GameObject m_DoorObject;

	[SerializeField]
	private Animation m_DoorAnimation;

	private bool used;

	private readonly string DOOR_ANIME_NAME = "_Door";

	private readonly string DOOR_OPEN = "_Open";

	private readonly string DOOR_CLOSE = "_Close";

	private readonly string DOOR_TURN = "___turn";

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(m_EntryPoints);
	}

	public override bool IsBusy()
	{
		return used;
	}

	public override bool IsAllBusy()
	{
		return used;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return IsAllBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return m_DoorAnimation.isPlaying;
	}

	public void Finish()
	{
		used = false;
	}

	protected override void Awake()
	{
		base.Awake();
		used = false;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < m_EntryPoints.Length; i++)
		{
			if (!IsBusyByEntryPoint(i))
			{
				Vector3 vector2 = RevisionTurn(m_EntryPoints[i]);
				if (!((vector2 - vector).sqrMagnitude > 0.2f))
				{
					used = true;
					RoutineParam routineParam = new RoutineParam();
					routineParam.entryPoint = vector2;
					routineParam.waitPoint = RevisionTurn(m_WaitPoint[i]);
					routineParam.exitPoint = RevisionTurn(m_ExitPoints[i]);
					return CreateParam(CharacterState.Decoparts_TileGate, routineParam);
				}
			}
		}
		return null;
	}

	public void ResetDoor()
	{
		m_DoorAnimation.Stop();
		m_DoorAnimation.transform.localPosition = RevisionTurn(m_DoorDefaultPosition);
	}

	public IEnumerator PlayOpenDoorAnimation()
	{
		string doorAnimationName = base.transform.name + DOOR_ANIME_NAME + DOOR_OPEN;
		if (objManager.TurnFlag)
		{
			doorAnimationName += DOOR_TURN;
		}
		if (!m_DoorAnimation.isPlaying)
		{
			m_DoorAnimation.Play(doorAnimationName);
			yield return null;
		}
		while (m_DoorAnimation.IsPlaying(doorAnimationName))
		{
			yield return null;
		}
		yield return null;
	}

	public IEnumerator PlayCloseDoorAnimation()
	{
		string doorAnimationName = base.transform.name + DOOR_ANIME_NAME + DOOR_CLOSE;
		if (objManager.TurnFlag)
		{
			doorAnimationName += DOOR_TURN;
		}
		if (!m_DoorAnimation.isPlaying)
		{
			m_DoorAnimation.Play(doorAnimationName);
			yield return null;
		}
		yield return null;
	}
}
