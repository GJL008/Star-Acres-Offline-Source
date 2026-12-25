using System.Collections.Generic;
using UnityEngine;

public class StarFesBigBamboo : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 entryPoint;

		public Vector3 paintPoint;

		public int useMask;

		public bool isReverse;

		public float minActionTime;

		public float maxActionTime;
	}

	[SerializeField]
	private Vector3[] entryPoints;

	[SerializeField]
	private List<Vector3> m_paintPoints;

	private int sits;

	[SerializeField]
	private CharacterState changeState = CharacterState.Decoparts_StarFesBigBamboo;

	[SerializeField]
	private float sideSitTime = 0.8f;

	[SerializeField]
	private float sideSitStartTiming = 0.7f;

	[SerializeField]
	private float minSitTime = 5f;

	[SerializeField]
	private float maxSitTime = 10f;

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
		int num = (1 << m_paintPoints.Count) - 1;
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
		base.Awake();
		sits = 0;
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < entryPoints.Length; i++)
		{
			Vector3 entryPoint = RevisionTurn(entryPoints[i]);
			int num = 1 << i;
			if ((sits & num) == 0 && !(new Vector2(entryPoint.x - vector.x, entryPoint.y - vector.y).sqrMagnitude > 0.2f))
			{
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = entryPoint;
				routineParam.paintPoint = RevisionTurn(m_paintPoints[i]);
				routineParam.useMask = num;
				routineParam.isReverse = i == 0;
				routineParam.minActionTime = minSitTime;
				routineParam.maxActionTime = maxSitTime;
				RoutineParam routineParam2 = routineParam;
				sits |= routineParam2.useMask;
				return CreateParam(changeState, routineParam2);
			}
		}
		return null;
	}
}
