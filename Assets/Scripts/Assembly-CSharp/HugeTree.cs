using System;
using System.Collections.Generic;
using UnityEngine;

public class HugeTree : DecopartsManager
{
	public enum ActionType
	{
		SIT_UNDER_TREE = 0,
		SIT_TOP_TREE = 1,
		JUMP_TOP_TREE = 2,
		RUNNING = 3,
		SING = 4,
		END = 5
	}

	[Serializable]
	public class ActionRoute
	{
		public Vector3 entryPoint;

		public List<Vector3> actionPoint;

		public Vector3 exitPoint;
	}

	public class RoutineParam
	{
		public int entryIndex;

		public Vector3 entryPoint;

		public List<Vector3> actionPoint;

		public Vector3 exitPoint;
	}

	[SerializeField]
	public float m_BGMTimeLength;

	[SerializeField]
	private List<ActionRoute> actionRoute;

	public float m_ActionTimeJumpStone = 1f;

	private List<bool> isEntry = new List<bool>();

	private int enteringCount;

	public override Vector3[] GetEntryPoints()
	{
		List<Vector3> list = new List<Vector3>();
		foreach (ActionRoute item in actionRoute)
		{
			list.Add(item.entryPoint);
		}
		return RevisionTurn(list.ToArray());
	}

	public List<Vector3>[] GetActionPoints()
	{
		List<List<Vector3>> list = new List<List<Vector3>>();
		foreach (ActionRoute item in actionRoute)
		{
			list.Add(RevisionTurn(item.actionPoint));
		}
		return list.ToArray();
	}

	public override bool IsBusy()
	{
		return enteringCount > 0;
	}

	public override bool IsAllBusy()
	{
		return enteringCount >= actionRoute.Count;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return isEntry[entryPointIndex];
	}

	public void Finish()
	{
		enteringCount = 0;
		for (int i = 0; i < actionRoute.Count; i++)
		{
			isEntry[i] = false;
		}
	}

	public void Finish(int index)
	{
		enteringCount--;
		isEntry[index] = false;
	}

	protected override void Awake()
	{
		base.Awake();
		enteringCount = 0;
		for (int i = 0; i < actionRoute.Count; i++)
		{
			isEntry.Add(false);
		}
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsAllBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < actionRoute.Count; i++)
		{
			if (isEntry[i])
			{
				continue;
			}
			Vector3 vector2 = GetEntryPoints()[i];
			List<Vector3> actionPoint = actionRoute[i].actionPoint;
			Vector3 exitPoint = actionRoute[i].exitPoint;
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				isEntry[i] = true;
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryIndex = i;
				routineParam.entryPoint = vector2;
				List<Vector3> list = new List<Vector3>();
				for (int j = 0; j < actionPoint.Count; j++)
				{
					list.Add(RevisionTurn(actionPoint[j]));
				}
				routineParam.actionPoint = list;
				routineParam.exitPoint = exitPoint;
				return CreateParam(CharacterState.Decoparts_HugeTree, routineParam);
			}
		}
		return null;
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public void ReqPlayBGM()
	{
		PlayBGM();
	}

	public void ReqStopBGM()
	{
		StopBGM();
	}
}
