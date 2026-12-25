using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpiralSlide : DecopartsManager
{
	public enum MoveState
	{
		GO_LANDING_POINT = 0,
		WAIT_LANDING_POINT = 1,
		GO_TOP_POINT_3 = 2,
		WAIT_TOP_POINT_3 = 3,
		GO_TOP_POINT_2 = 4,
		WAIT_TOP_POINT_2 = 5,
		GO_TOP_POINT_1 = 6,
		WAIT_TOP_POINT_1 = 7,
		SLIDING = 8,
		FINISH = 9,
		ABORT = 10
	}

	[Serializable]
	public class Route : ICloneable
	{
		public Vector3 p;

		public bool isFront;

		public bool isRight;

		public float slideSpeed;

		public float runningSpeed = 1f;

		public bool end;

		public bool reversePoint;

		public bool reverseSuccess;

		public bool reverseLR;

		public float charaRotate;

		public object Clone()
		{
			return MemberwiseClone();
		}
	}

	[Serializable]
	public class RoutineParam : ICloneable
	{
		public List<Vector3> goLandingPoints;

		public Vector3 landingPoint;

		public List<Vector3> goTop3Points;

		public Vector3 top3Point;

		public List<Vector3> goTop2Points;

		public Vector3 top2Point;

		public List<Vector3> goTop1Points;

		public Vector3 top1Point;

		public List<Route> slidingPoints;

		public Vector3 exitPoint;

		public int index;

		private static Route[] RoutesClone(Route[] routes)
		{
			Route[] array = new Route[routes.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (Route)routes[i].Clone();
			}
			return array;
		}

		private static Vector3 PosClone(Vector3 pos)
		{
			return new Vector3(pos.x, pos.y, pos.z);
		}

		public object Clone()
		{
			RoutineParam routineParam = (RoutineParam)MemberwiseClone();
			routineParam.goLandingPoints = new List<Vector3>(goLandingPoints);
			routineParam.landingPoint = PosClone(landingPoint);
			routineParam.goTop3Points = new List<Vector3>(goTop3Points);
			routineParam.top3Point = PosClone(top3Point);
			routineParam.goTop2Points = new List<Vector3>(goTop2Points);
			routineParam.top2Point = PosClone(top2Point);
			routineParam.goTop1Points = new List<Vector3>(goTop1Points);
			routineParam.top1Point = PosClone(top1Point);
			routineParam.slidingPoints = new List<Route>(RoutesClone(slidingPoints.ToArray()));
			return routineParam;
		}
	}

	private const int MAX_USE_COUNT = 3;

	private bool m_IsBusy;

	private int m_UseCount;

	public Vector3 m_EntryPoint;

	public Vector3 m_ExitPoint;

	public float jumpSpeed = 7.2f;

	public float slideSpeed = 4.2f;

	public float endParsent = 30f;

	public float waitTimeOnTop = 0.5f;

	public float m_Speed = 0.12f;

	public Vector3 sitdownOffset;

	public float sitdownTime;

	public Vector3 tumbleOffset;

	public float tumbleTime;

	public float reverseParsent = 100f;

	public float slideParsent = 85f;

	public float jumpPath1Parsent = 2.5f;

	public float jumpPath2Parsent = 2.5f;

	private List<bool> isUsingIndex = new List<bool>();

	public Vector3 baseOffset = new Vector3(0f, 0f, 0.012f);

	[SerializeField]
	private float[] offsetOfEachChara = new float[3];

	[SerializeField]
	public RoutineParam param;

	public override Vector3[] GetEntryPoints()
	{
		return new Vector3[1] { RevisionTurn(m_EntryPoint) };
	}

	public override bool IsBusy()
	{
		return 3 <= m_UseCount;
	}

	public override bool IsAllBusy()
	{
		return IsBusy();
	}

	public override bool IsPlayingAnimation()
	{
		return IsBusy();
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return IsBusy();
	}

	public void Finish()
	{
		m_UseCount--;
		m_IsBusy = false;
	}

	protected override Param IsUsable(Character chara)
	{
		if (IsBusy())
		{
			return null;
		}
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		Vector3 vector2 = RevisionTurn(m_EntryPoint);
		if ((vector2 - vector).sqrMagnitude > 0.2f)
		{
			return null;
		}
		RoutineParam routineParam = (RoutineParam)param.Clone();
		routineParam.goLandingPoints = AdjustPosList(routineParam.goLandingPoints, m_UseCount);
		routineParam.landingPoint = AdjustPos(routineParam.landingPoint, m_UseCount);
		routineParam.goTop3Points = AdjustPosList(routineParam.goTop3Points, m_UseCount);
		routineParam.top3Point = AdjustPos(routineParam.top3Point, m_UseCount);
		routineParam.top2Point = AdjustPos(routineParam.top2Point, m_UseCount);
		routineParam.goTop1Points = AdjustPosList(routineParam.goTop1Points, m_UseCount);
		routineParam.top1Point = AdjustPos(routineParam.top1Point, m_UseCount);
		_NormalizePositions(routineParam.goLandingPoints);
		_NormalizePositions(routineParam.landingPoint);
		_NormalizePositions(routineParam.goTop3Points);
		_NormalizePositions(routineParam.top3Point);
		_NormalizePositions(routineParam.goTop2Points);
		_NormalizePositions(routineParam.top2Point);
		_NormalizePositions(routineParam.goTop1Points);
		_NormalizePositions(routineParam.top1Point);
		_NormalizeRoutes(routineParam.slidingPoints.ToArray());
		routineParam.exitPoint = TransformPoint(m_ExitPoint);
		m_UseCount++;
		routineParam.index = 0;
		return CreateParam(CharacterState.Decoparts_SpiralSlide, routineParam);
	}

	private void _NormalizeRoutes(Route[] routes)
	{
		for (int i = 0; i < routes.Length; i++)
		{
			routes[i].p = TransformPoint(routes[i].p + baseOffset * m_UseCount);
		}
	}

	private void _NormalizePositions(Vector3 pos)
	{
		pos = TransformPoint(pos + baseOffset * m_UseCount);
	}

	private void _NormalizePositions(List<Vector3> poses)
	{
		for (int i = 0; i < poses.Count; i++)
		{
			poses[i] = TransformPoint(poses[i] + baseOffset * m_UseCount);
		}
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

	private List<Vector3> AdjustPosList(List<Vector3> posList, int index)
	{
		List<Vector3> list = new List<Vector3>();
		foreach (Vector3 pos in posList)
		{
			list.Add(AdjustPos(pos, index));
		}
		return list;
	}

	public int getCatIndex()
	{
		int num = -1;
		int count = isUsingIndex.Count;
		for (int i = 0; i < count; i++)
		{
			if (!isUsingIndex[i])
			{
				isUsingIndex[i] = true;
				num = i;
				break;
			}
		}
		if (num < 0)
		{
			isUsingIndex.Add(true);
			num = isUsingIndex.Count - 1;
		}
		return num;
	}

	public void SetResetIsUsingIndex()
	{
		isUsingIndex.Clear();
	}

	public void SetNotUsingIndex(int index)
	{
		if (index < isUsingIndex.Count)
		{
			isUsingIndex[index] = false;
		}
	}
}
