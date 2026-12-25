using System;
using System.Collections.Generic;
using UnityEngine;

public class IceRink : DecopartsManager
{
	private enum GotoEntryPos
	{
		RIGHT_TOP1 = 0,
		RIGHT_TOP2 = 1,
		RIGHT_TOP3 = 2,
		RIGHT_DOWN1 = 3,
		RIGHT_DOWN2 = 4,
		RIGHT_DOWN3 = 5,
		LEFT_DOWN1 = 6,
		LEFT_DOWN2 = 7,
		LEFT_DOWN3 = 8,
		LEFT_TOP1 = 9,
		LEFT_TOP2 = 10,
		LEFT_TOP3 = 11,
		MAX = 12
	}

	private enum WalkEntryPos
	{
		DOWN = 0,
		LEFT = 1,
		TOP = 2,
		RIGHT = 3,
		MAX = 4
	}

	public enum Action
	{
		SKATE = 0,
		PANIC = 1
	}

	public class RoutineParam
	{
		public int index;

		public int useMask;

		public Action action;

		public Vector3 fromPoint;

		public Vector3 toPoint;

		public int toPointLength;

		public bool toPointIsEnd;

		public float minActionTime;

		public float maxActionTime;

		public int maxWalkIndex;
	}

	public static class MapUtil
	{
		public static bool IsEntryEnableRightTop(int mapId)
		{
			if (1710 - mapId < 30)
			{
				return true;
			}
			int num = mapId + 30;
			if (MapController.m_MapGrid[num].m_ObjectType == -1 && MapController.m_MapGrid[num].m_TileType == 910)
			{
				return false;
			}
			return true;
		}

		public static bool IsEntryEnableRightDown(int mapId)
		{
			if (mapId % 30 == 29)
			{
				return true;
			}
			int num = mapId + 1;
			if (MapController.m_MapGrid[num].m_ObjectType == -1 && MapController.m_MapGrid[num].m_TileType == 910)
			{
				return false;
			}
			return true;
		}

		public static bool IsEntryEnableLeftTop(int mapId)
		{
			if (mapId % 30 == 0)
			{
				return true;
			}
			int num = mapId - 1;
			if (MapController.m_MapGrid[num].m_ObjectType == -1 && MapController.m_MapGrid[num].m_TileType == 910)
			{
				return false;
			}
			return true;
		}

		public static bool IsEntryEnableLeftDown(int mapId)
		{
			if (mapId < 30)
			{
				return true;
			}
			int num = mapId - 30;
			if (MapController.m_MapGrid[num].m_ObjectType == -1 && MapController.m_MapGrid[num].m_TileType == 910)
			{
				return false;
			}
			return true;
		}

		public static int RecursionLeftTop(int mapId)
		{
			int result = mapId;
			int num = mapId;
			int num2 = num / 30;
			int num3 = num - 1;
			int num4 = num3 / 30;
			while (num2 == num4 && MapController.m_MapGrid[num3].m_ObjectType == -1 && MapController.m_MapGrid[num3].m_TileType == 910)
			{
				result = num3;
				num = num3;
				num2 = num / 30;
				num3 = num - 1;
				num4 = num3 / 30;
			}
			return result;
		}

		public static int RecursionRightDown(int mapId)
		{
			int result = mapId;
			int num = mapId;
			int num2 = num / 30;
			int num3 = num + 1;
			int num4 = num3 / 30;
			while (num2 == num4 && MapController.m_MapGrid[num3].m_ObjectType == -1 && MapController.m_MapGrid[num3].m_TileType == 910)
			{
				result = num3;
				num = num3;
				num2 = num / 30;
				num3 = num + 1;
				num4 = num3 / 30;
			}
			return result;
		}

		public static int RecursionLeftDown(int mapId)
		{
			int result = mapId;
			int num = mapId;
			int num2 = num - 30;
			while (0 <= num2 && MapController.m_MapGrid[num2].m_ObjectType == -1 && MapController.m_MapGrid[num2].m_TileType == 910)
			{
				result = num2;
				num = num2;
				num2 = num - 30;
			}
			return result;
		}

		public static int RecursionRightTop(int mapId)
		{
			int result = mapId;
			int num = mapId;
			int num2 = num + 30;
			while (num2 < 1710 && MapController.m_MapGrid[num2].m_ObjectType == -1 && MapController.m_MapGrid[num2].m_TileType == 910)
			{
				result = num2;
				num = num2;
				num2 = num + 30;
			}
			return result;
		}
	}

	public bool m_EditorIsShowEntryPoints;

	public List<Vector3> m_EntryPoints;

	public bool m_EditorIsShowExitPoints;

	public List<Vector3> m_ExitPoints;

	public bool m_EditorIsShowWalkEntryPoints;

	public List<Vector3> m_WalkEntryPoints;

	public float m_MinActionTime;

	public float m_MaxActionTime;

	public int m_MaxWalkIndex;

	private int m_UseMask;

	private int m_CachedMapId = -1;

	public override Vector3[] GetEntryPoints()
	{
		return GetCheckedEntryPointsList().ToArray();
	}

	public override bool IsBusy()
	{
		return m_UseMask != 0;
	}

	public override bool IsAllBusy()
	{
		int num = m_EntryPoints.Count + m_WalkEntryPoints.Count;
		int num2 = (1 << num) - 1;
		return (m_UseMask & num2) == num2;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return (m_UseMask & (1 << entryPointIndex)) != 0;
	}

	public override bool IsPlayingAnimation()
	{
		return IsAllBusy();
	}

	protected override void Awake()
	{
		base.Awake();
		m_UseMask = 0;
	}

	protected override void Update()
	{
		base.Update();
		if (objManager.IsFixed() && objManager.m_MapId != m_CachedMapId)
		{
			m_CachedMapId = objManager.m_MapId;
			Singleton<TileDecopartsManager>.GetInstance().UpdateIceRink(objManager.m_MapId, this);
		}
	}

	private void OnDestroy()
	{
		try
		{
			Singleton<TileDecopartsManager>.GetInstance().UnregisterIceRink(objManager.m_MapId, this);
		}
		catch (NullReferenceException ex)
		{
			Debug.LogWarning(ex.Message);
		}
	}

	public void Finish(int useMask)
	{
		m_UseMask &= ~useMask;
	}

	private List<Vector3> GetCheckedEntryPointsList()
	{
		List<Vector3> list = new List<Vector3>();
		if (MapController.m_MapGrid[objManager.m_MapId].m_ObjectType == -1)
		{
			if (MapUtil.IsEntryEnableRightTop(objManager.m_MapId))
			{
				list.Add(m_EntryPoints[0]);
				list.Add(m_EntryPoints[1]);
				list.Add(m_EntryPoints[2]);
			}
			if (MapUtil.IsEntryEnableRightDown(objManager.m_MapId))
			{
				list.Add(m_EntryPoints[3]);
				list.Add(m_EntryPoints[4]);
				list.Add(m_EntryPoints[5]);
			}
			if (MapUtil.IsEntryEnableLeftDown(objManager.m_MapId))
			{
				list.Add(m_EntryPoints[6]);
				list.Add(m_EntryPoints[7]);
				list.Add(m_EntryPoints[8]);
			}
			if (MapUtil.IsEntryEnableLeftTop(objManager.m_MapId))
			{
				list.Add(m_EntryPoints[9]);
				list.Add(m_EntryPoints[10]);
				list.Add(m_EntryPoints[11]);
			}
		}
		return list;
	}

	private Vector3[] GetCheckedEntryPoints()
	{
		Vector3[] array = new Vector3[12];
		if (MapController.m_MapGrid[objManager.m_MapId].m_ObjectType == -1)
		{
			if (MapUtil.IsEntryEnableRightTop(objManager.m_MapId))
			{
				array[0] = m_EntryPoints[0];
				array[1] = m_EntryPoints[1];
				array[2] = m_EntryPoints[2];
			}
			if (MapUtil.IsEntryEnableRightDown(objManager.m_MapId))
			{
				array[3] = m_EntryPoints[3];
				array[4] = m_EntryPoints[4];
				array[5] = m_EntryPoints[5];
			}
			if (MapUtil.IsEntryEnableLeftDown(objManager.m_MapId))
			{
				array[6] = m_EntryPoints[6];
				array[7] = m_EntryPoints[7];
				array[8] = m_EntryPoints[8];
			}
			if (MapUtil.IsEntryEnableLeftTop(objManager.m_MapId))
			{
				array[9] = m_EntryPoints[9];
				array[10] = m_EntryPoints[10];
				array[11] = m_EntryPoints[11];
			}
		}
		return array;
	}

	protected override Param IsUsable(Character chara)
	{
		Vector3 vector = chara.transform.localPosition - base.transform.localPosition;
		if (chara.State == CharacterState.GotoDecoparts)
		{
			Vector3[] checkedEntryPoints = GetCheckedEntryPoints();
			for (int i = 0; i < checkedEntryPoints.Length; i++)
			{
				if (!IsBusyByEntryPoint(i) && !(checkedEntryPoints[i] == Vector3.zero))
				{
					Vector3 vector2 = checkedEntryPoints[i];
					if (!((vector2 - vector).sqrMagnitude > 0.2f))
					{
						int toIceRinkMapId = GetToIceRinkMapId(i, objManager.m_MapId);
						IceRink iceRink = Singleton<TileDecopartsManager>.I.GetIceRink(toIceRinkMapId);
						RoutineParam routineParam = new RoutineParam();
						routineParam.index = i;
						routineParam.useMask = 1 << routineParam.index;
						routineParam.fromPoint = vector2 + base.transform.localPosition;
						routineParam.toPoint = iceRink.m_ExitPoints[i] + iceRink.transform.localPosition;
						routineParam.toPointLength = GetToIceRinkLength(i, objManager.m_MapId, toIceRinkMapId);
						routineParam.toPointIsEnd = true;
						routineParam.action = Action.SKATE;
						routineParam.minActionTime = m_MinActionTime;
						routineParam.maxActionTime = m_MaxActionTime;
						m_UseMask |= routineParam.useMask;
						return CreateParam(CharacterState.Decoparts_IceRink, routineParam);
					}
				}
			}
		}
		if (chara.State == CharacterState.Walk)
		{
			Vector3[] array = m_WalkEntryPoints.ToArray();
			for (int j = 0; j < array.Length; j++)
			{
				if (MapController.m_MapGrid[objManager.m_MapId].m_ObjectType != -1 || IsBusyByEntryPoint(j + 12))
				{
					continue;
				}
				Vector3 vector3 = array[j];
				if (!((vector3 - vector).sqrMagnitude > 0.2f))
				{
					Vector3 vector4 = Vector3.zero;
					switch (j)
					{
					case 0:
						vector4 = ((UnityEngine.Random.Range(0, 2) != 0) ? array[3] : array[1]);
						break;
					case 1:
						vector4 = ((UnityEngine.Random.Range(0, 2) != 0) ? array[0] : array[2]);
						break;
					case 2:
						vector4 = ((UnityEngine.Random.Range(0, 2) != 0) ? array[1] : array[3]);
						break;
					case 3:
						vector4 = ((UnityEngine.Random.Range(0, 2) != 0) ? array[2] : array[0]);
						break;
					}
					RoutineParam routineParam2 = new RoutineParam();
					routineParam2.index = j + 12;
					routineParam2.useMask = 1 << routineParam2.index;
					routineParam2.fromPoint = vector3 + base.transform.localPosition;
					routineParam2.toPoint = vector4 + base.transform.localPosition;
					routineParam2.action = Action.PANIC;
					routineParam2.maxWalkIndex = m_MaxWalkIndex;
					m_UseMask |= routineParam2.useMask;
					return CreateParam(CharacterState.Decoparts_IceRink, routineParam2);
				}
			}
		}
		return null;
	}

	private int GetToIceRinkMapId(int index, int mapId)
	{
		switch (index)
		{
		case 0:
		case 1:
		case 2:
			return MapUtil.RecursionLeftDown(objManager.m_MapId);
		case 3:
		case 4:
		case 5:
			return MapUtil.RecursionLeftTop(objManager.m_MapId);
		case 6:
		case 7:
		case 8:
			return MapUtil.RecursionRightTop(objManager.m_MapId);
		case 9:
		case 10:
		case 11:
			return MapUtil.RecursionRightDown(objManager.m_MapId);
		default:
			return mapId;
		}
	}

	private int GetToIceRinkLength(int index, int fromMapId, int toMapId)
	{
		if (fromMapId == toMapId)
		{
			return 1;
		}
		switch (index)
		{
		case 0:
		case 1:
		case 2:
			return (fromMapId - toMapId) / 30 + 1;
		case 3:
		case 4:
		case 5:
			return fromMapId - toMapId + 1;
		case 6:
		case 7:
		case 8:
			return (toMapId - fromMapId) / 30 + 1;
		case 9:
		case 10:
		case 11:
			return toMapId - fromMapId + 1;
		default:
			return 1;
		}
	}
}
