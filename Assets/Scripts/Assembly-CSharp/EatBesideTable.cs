using System;
using System.Collections.Generic;
using UnityEngine;

public class EatBesideTable : DecopartsManager
{
	[Serializable]
	public class Food
	{
		public Animation animation;

		public string AppearAnimName;

		public string VanishAnimName;

		public string[] EatAnimNames;

		public GameObject shadow;
	}

	public class RoutineParam
	{
		public int useMask;

		public int nextUseMask;

		public int index;

		public int nextIndex;

		public Vector3 entryPoint;

		public Vector3 eatPoint;

		public Vector3 stayPoint;

		public Food food;

		public ObjectManager objManager;

		public float minEatInterval;

		public float maxEatInterval;

		public bool isEatMode;

		public bool isWaitAndEatMode;

		public bool isAngryMode;
	}

	public Vector3[] EntryPoints;

	public Vector3[] EatPoints;

	public Vector3[] EnvyPoints;

	[SerializeField]
	public Food[] m_Foods;

	[SerializeField]
	private float m_MinEatInterval;

	[SerializeField]
	private float m_MaxEatInterval;

	private static readonly List<int> EAT_MODE_INDEX = new List<int> { 0, 1 };

	private static readonly List<int> WAIT_AND_EAT_MODE_INDEX = new List<int> { 2, 3 };

	private static readonly List<int> ANGRY_MODE_INDEX = new List<int> { 4, 5 };

	private static readonly Dictionary<int, int> TO_EAT_MODE_INDEX = new Dictionary<int, int>
	{
		{
			WAIT_AND_EAT_MODE_INDEX[0],
			EAT_MODE_INDEX[0]
		},
		{
			WAIT_AND_EAT_MODE_INDEX[1],
			EAT_MODE_INDEX[1]
		},
		{
			ANGRY_MODE_INDEX[0],
			EAT_MODE_INDEX[0]
		},
		{
			ANGRY_MODE_INDEX[1],
			EAT_MODE_INDEX[1]
		}
	};

	private int sits;

	public override Vector3[] GetEntryPoints()
	{
		return RevisionTurn(EntryPoints);
	}

	public override bool IsBusy()
	{
		return sits != 0;
	}

	public override bool IsAllBusy()
	{
		int num = (1 << EntryPoints.Length) - 1;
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

	public bool IsMeat0Eaten()
	{
		return IsBusyByEntryPoint(EAT_MODE_INDEX[0]);
	}

	public bool IsMeat1Eaten()
	{
		return IsBusyByEntryPoint(EAT_MODE_INDEX[1]);
	}

	public void ChangeUseMask(int nowUseMask, int nextUseMask)
	{
		sits &= ~nowUseMask;
		sits |= nextUseMask;
	}

	public void Finish(int useMask)
	{
		sits &= ~useMask;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		for (int i = 0; i < EntryPoints.Length; i++)
		{
			Vector3 vector2 = RevisionTurn(EntryPoints[i]);
			int num = 1 << i;
			if ((sits & num) == 0 && !((vector2 - vector).sqrMagnitude > 0.2f))
			{
				Debug.Log("@@@ " + i);
				RoutineParam routineParam = new RoutineParam();
				routineParam.entryPoint = vector2;
				routineParam.useMask = num;
				routineParam.index = i;
				routineParam.objManager = objManager;
				routineParam.minEatInterval = m_MinEatInterval;
				routineParam.maxEatInterval = m_MaxEatInterval;
				if (EAT_MODE_INDEX.Contains(i))
				{
					routineParam.isEatMode = true;
					routineParam.food = m_Foods[i];
					routineParam.eatPoint = RevisionTurn(EatPoints[i]);
				}
				else if (WAIT_AND_EAT_MODE_INDEX.Contains(i))
				{
					int num2 = (routineParam.nextIndex = TO_EAT_MODE_INDEX[i]);
					routineParam.nextUseMask = 1 << num2;
					routineParam.isWaitAndEatMode = true;
					routineParam.food = m_Foods[num2];
					routineParam.eatPoint = RevisionTurn(EatPoints[num2]);
					routineParam.stayPoint = RevisionTurn(EnvyPoints[i - EatPoints.Length]);
				}
				else
				{
					int nextIndex = TO_EAT_MODE_INDEX[i];
					routineParam.nextIndex = nextIndex;
					routineParam.isAngryMode = true;
					routineParam.stayPoint = RevisionTurn(EnvyPoints[i - EatPoints.Length]);
				}
				sits |= routineParam.useMask;
				return CreateParam(CharacterState.Decoparts_EatBesideTable, routineParam);
			}
		}
		return null;
	}
}
