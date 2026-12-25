using System;
using System.Linq;
using UnityEngine;

public class PondAndBridge : DecopartsManager
{
	[Serializable]
	public class MakeRoute
	{
		public Vector3[] m_Route;

		public Vector3[] getRoute()
		{
			if (m_Route.Length < 1)
			{
				return null;
			}
			return m_Route;
		}
	}

	public enum ActionType
	{
		WalkThroughBridge = 0,
		WatchFishes = 1,
		SleepNearbyPond = 2
	}

	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 middlePoint;

		public Vector3 actionPoint;

		public ActionType actionType;

		public GameObject ripple;

		public int useFlag;

		public float minActionTime;

		public float maxActionTime;

		public int index;
	}

	[SerializeField]
	private bool simultaneousUse;

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Vector3[] middlePoints;

	[SerializeField]
	public Vector3[] actionPoints;

	[SerializeField]
	private ActionType[] ActionTypes;

	[SerializeField]
	private GameObject m_Ripple;

	[SerializeField]
	public int Prob_tumble = 30;

	[SerializeField]
	public int StopCenterBridge = 25;

	[SerializeField]
	private float minActionTime = 5f;

	[SerializeField]
	private float maxActionTime = 10f;

	[SerializeField]
	private float[] offsetOfEachChara;

	private int used;

	private CharacterState changeState = CharacterState.Decoparts_PondAndBridge;

	[SerializeField]
	public MakeRoute[] m_BridgeRoute;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return used != 0;
	}

	public override bool IsAllBusy()
	{
		return (!simultaneousUse && used != 0) || (simultaneousUse && used == (1 << entryPoints.Length) - 1);
	}

	public override bool IsPlayingAnimation()
	{
		return (!simultaneousUse) ? IsBusy() : IsAllBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		if (simultaneousUse)
		{
			return ((1 << entryPointIndex) & used) != 0;
		}
		return used != 0;
	}

	private Vector3 AdjustPos(Vector3 pos, int index)
	{
		float num = 0f;
		if (index < offsetOfEachChara.Length)
		{
			num = offsetOfEachChara.ElementAtOrDefault(index);
		}
		pos.z += num;
		return pos;
	}

	public Vector3[] AdjustPosArray(Vector3[] array, int index)
	{
		Vector3[] array2 = new Vector3[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = AdjustPos(array[i], index);
		}
		return array2;
	}

	protected override void Awake()
	{
		base.Awake();
		used = 0;
	}

	public void Finish(int useFlag)
	{
		used &= ~useFlag;
	}

	protected override Param IsUsable(Character chara)
	{
		if (!simultaneousUse && used != 0)
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((num & used) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				used |= num;
				RoutineParam routineParam = new RoutineParam();
				if (ActionTypes[i] == ActionType.WalkThroughBridge)
				{
					Vector3 p = AdjustPos(middlePoints[i], i);
					Vector3 p2 = AdjustPos(actionPoints[i], i);
					routineParam.entryPoint = TransformPoint(entryPoints[i]);
					routineParam.middlePoint = TransformPoint(p);
					routineParam.actionPoint = TransformPoint(p2);
				}
				else
				{
					routineParam.entryPoint = TransformPoint(entryPoints[i]);
					routineParam.middlePoint = TransformPoint(middlePoints[i]);
					routineParam.actionPoint = TransformPoint(actionPoints[i]);
				}
				routineParam.actionType = ActionTypes[i];
				routineParam.ripple = m_Ripple;
				routineParam.useFlag = num;
				routineParam.minActionTime = minActionTime;
				routineParam.maxActionTime = maxActionTime;
				routineParam.index = i;
				return CreateParam(changeState, routineParam);
			}
		}
		return null;
	}
}
