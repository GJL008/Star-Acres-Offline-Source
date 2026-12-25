using System;
using System.Collections.Generic;
using UnityEngine;

public class SchoolGate : DecopartsManager
{
	public enum ActionType
	{
		WALK = 0,
		END = 1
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
	private List<ActionRoute> actionRoute;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_SchoolGate;

	public GameObject m_gate;

	[SerializeField]
	private Vector3 gateClosePosition;

	[SerializeField]
	private Vector3 gateOpenPosition;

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
			GateClose();
		}
	}

	public void Finish(int index)
	{
		enteringCount = 0;
		for (int i = 0; i < actionRoute.Count; i++)
		{
			isEntry[i] = false;
		}
		GateClose();
	}

	protected override void Awake()
	{
		base.Awake();
		enteringCount = 0;
		for (int i = 0; i < actionRoute.Count; i++)
		{
			isEntry.Add(false);
		}
		GateClose();
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		int num = UnityEngine.Random.Range(0, actionRoute.Count);
		Vector3 vector2 = GetEntryPoints()[num];
		List<Vector3> actionPoint = actionRoute[num].actionPoint;
		Vector3 exitPoint = RevisionTurn(actionRoute[num].exitPoint);
		if ((vector2 - vector).sqrMagnitude > 0.2f)
		{
			return null;
		}
		isEntry[num] = true;
		enteringCount++;
		RoutineParam routineParam = new RoutineParam();
		routineParam.entryIndex = num;
		routineParam.entryPoint = vector2;
		List<Vector3> list = new List<Vector3>();
		for (int i = 0; i < actionPoint.Count; i++)
		{
			list.Add(RevisionTurn(actionPoint[i]));
		}
		routineParam.actionPoint = list;
		routineParam.exitPoint = exitPoint;
		return CreateParam(changeState, routineParam);
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}

	public void GateOpen()
	{
		Vector3 pos = gateOpenPosition;
		if (IsTurned())
		{
			pos.x *= -1f;
		}
		m_gate.SetlocalPosition(pos);
	}

	public void GateClose()
	{
		Vector3 pos = gateClosePosition;
		if (IsTurned())
		{
			pos.x *= -1f;
		}
		m_gate.SetlocalPosition(pos);
	}
}
