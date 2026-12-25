using System;
using System.Collections.Generic;
using UnityEngine;

public class Slope : DecopartsManager
{
	public class RoutineParam
	{
		public Vector3 point;
	}

	[SerializeField]
	public int usePersent = 30;

	[SerializeField]
	public Vector2 location;

	[SerializeField]
	public Vector2[] path;

	private Vector3[] points;

	public override bool IsBusy()
	{
		return false;
	}

	public override bool IsAllBusy()
	{
		return false;
	}

	public override bool IsPlayingAnimation()
	{
		return false;
	}

	public override bool IsBusyByEntryPoint(int entryPointIndex)
	{
		return false;
	}

	public override bool IsAnimationEnable()
	{
		return false;
	}

	protected override void Awake()
	{
		base.Awake();
		points = Array.ConvertAll(path, (Vector2 p) => MapController.GetCharaWalkPositionByMapID(MapController.GetMapId((Vector2Int)p)));
	}

	protected override Param IsUsable(Character chara)
	{
		if (!base.enabled)
		{
			return null;
		}
		Vector3 localPosition = chara.transform.localPosition;
		for (int i = 0; i < points.Length; i++)
		{
			Vector3 vector = points[i];
			if (!((vector - localPosition).sqrMagnitude > 0.2f))
			{
				if (UnityEngine.Random.Range(0, 100) > usePersent)
				{
					chara.LastUseDecopartsTime = GameController.GetAfterTime(0.2f);
					break;
				}
				RoutineParam routineParam = new RoutineParam();
				routineParam.point = points[1 - i];
				return CreateParam(CharacterState.Decoparts_Slope, routineParam);
			}
		}
		return null;
	}

	protected override void SetEntryGrid()
	{
		if (entryGrids == null)
		{
			entryGrids = new List<EntryGrid>();
		}
		for (int i = 0; i < path.Length; i++)
		{
			Vector2Int vector2Int = (Vector2Int)(path[i] - location);
			EntryGrid entryGrid = new EntryGrid();
			entryGrid.offset = new Vector2Int(vector2Int.x, vector2Int.y);
			entryGrids.Add(entryGrid);
		}
	}
}
