using System;
using System.Collections.Generic;
using UnityEngine;

public class EasterEggInTheBag : DecopartsManager
{
	public enum ActionType
	{
		SLEEP = 0,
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

		public float sleepMaxTime;

		public float sleepMinTime;
	}

	[SerializeField]
	private List<ActionRoute> actionRoute;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_EasterEggInTheBag;

	public float m_SleepMinTime = 10f;

	public float m_SleepMaxTime = 20f;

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
		}
	}

	public void Finish(int index)
	{
		enteringCount = 0;
		for (int i = 0; i < actionRoute.Count; i++)
		{
			isEntry[i] = false;
		}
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
		if (IsBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		int num = UnityEngine.Random.Range(0, 2);
		if (num != 0)
		{
			num = 1;
		}
		Vector3 vector2 = GetEntryPoints()[num];
		List<Vector3> actionPoint = actionRoute[num].actionPoint;
		Vector3 exitPoint = actionRoute[num].exitPoint;
		if ((vector2 - vector).sqrMagnitude > 0.2f)
		{
			return null;
		}
		enteringCount = actionRoute.Count;
		for (int i = 0; i < actionRoute.Count; i++)
		{
			isEntry[i] = true;
		}
		RoutineParam routineParam = new RoutineParam();
		routineParam.entryIndex = num;
		routineParam.entryPoint = vector2;
		List<Vector3> list = new List<Vector3>();
		for (int j = 0; j < actionPoint.Count; j++)
		{
			list.Add(RevisionTurn(actionPoint[j]));
		}
		routineParam.actionPoint = list;
		routineParam.exitPoint = RevisionTurn(exitPoint);
		routineParam.sleepMaxTime = m_SleepMaxTime;
		routineParam.sleepMinTime = m_SleepMinTime;
		return CreateParam(changeState, routineParam);
	}

	public bool IsAnimating()
	{
		return GetComponent<Animation>().isPlaying;
	}
}
