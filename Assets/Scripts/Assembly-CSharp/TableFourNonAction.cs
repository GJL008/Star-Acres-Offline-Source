using System;
using UnityEngine;

public class TableFourNonAction : DecopartsManager
{
	[Serializable]
	public class Route
	{
		public Vector3 sitStartPoint;

		public int sitPointIndex;
	}

	[Serializable]
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 sitStartPoint;

		public Vector3 sitPoint;

		public Vector3 lookPoint;

		public int index;
	}

	[SerializeField]
	public Vector3[] entryPoints;

	[SerializeField]
	public Route[] routes;

	[SerializeField]
	public Vector3[] sitPoints;

	[SerializeField]
	public Vector3[] sitLookPoints;

	[SerializeField]
	public float sittingTime = 0.6f;

	[SerializeField]
	public float minSitTime = 20f;

	[SerializeField]
	public float maxSitTime = 40f;

	private int busyBit;

	private int allBusy;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(entryPoints);
	}

	public override bool IsBusy()
	{
		return busyBit != 0;
	}

	public override bool IsAllBusy()
	{
		return busyBit == allBusy;
	}

	public override bool IsPlayingAnimation()
	{
		return false;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return ((1 << routes[entryPointIndex].sitPointIndex) & busyBit) != 0;
	}

	public override bool IsAnimationEnable()
	{
		return !IsBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		allBusy = (1 << sitPoints.Length) - 1;
	}

	public void Finish(RoutineParam param)
	{
		busyBit &= ~(1 << param.index);
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = RevisionTurn(chara.transform.localPosition - base.transform.localPosition);
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 vector2 = entryPoints[i];
			if (!((vector2 - vector).sqrMagnitude > 0.2f))
			{
				Route route = routes[i];
				int num = 1 << route.sitPointIndex;
				if ((busyBit & num) == 0)
				{
					busyBit |= num;
					RoutineParam routineParam = new RoutineParam();
					routineParam.entryPoint = TransformPoint(vector2);
					routineParam.sitStartPoint = TransformPoint(route.sitStartPoint);
					routineParam.sitPoint = TransformPoint(sitPoints[route.sitPointIndex]);
					routineParam.lookPoint = TransformPoint(sitLookPoints[route.sitPointIndex]);
					routineParam.index = route.sitPointIndex;
					return CreateParam(CharacterState.Decoparts_TableFourNonAction, routineParam);
				}
			}
		}
		return null;
	}
}
