using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_WatchFishery : CharacterStateBase
{
	public new class Param
	{
		public Vector3 offset;

		public Vector3 entryPoint;

		public List<Vector3> middlePoint;

		public Vector3 actionPoint;

		public int catIndex;
	}

	private Param fishery;

	private Character.DIRECTION defaultDirection;

	private bool arrival;

	public CharacterState_WatchFishery(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.WatchFishery, CharacterStateType.Free)
	{
	}

	public override IEnumerator Routine(object param_, bool resumed)
	{
		fishery = (Param)param_;
		FisheryBoat boat = FisheryController.sInstance.GetUsingBoatObject().GetComponent<FisheryBoat>();
		Vector3 pos = GetPosition();
		Vector3 basePosition = FisheryManager.sInstance.transform.parent.position + fishery.offset + new Vector3(0f, 0f, 0.012f) * fishery.catIndex;
		Vector3 entryPosition = basePosition + fishery.entryPoint;
		List<Vector3> middlePosition = new List<Vector3>();
		foreach (Vector3 position in fishery.middlePoint)
		{
			middlePosition.Add(basePosition + position);
		}
		Vector3 actionPosition = basePosition + fishery.actionPoint;
		SetPosition(MapController.GetPositionByMapID(FisheryManager.sInstance.m_EntryGrid + 6));
		yield return null;
		GotoRunningLiner(entryPosition, true, false);
		yield return null;
		foreach (Vector3 position2 in middlePosition)
		{
			GotoRunningLiner(position2, true, false);
			yield return null;
		}
		GotoRunningLiner(actionPosition, true, false);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		while (FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.RIDING)
		{
			yield return null;
		}
		if (FisheryManager.sInstance.m_FisheryState == FisheryManager.FisheryState.FISHING)
		{
			animeManager.PlayLoop(CharaAnime.GladMute2);
			WaitForSecond(5.2f);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Wait);
			WaitForSecond(2.7f + 0.65f * (float)fishery.catIndex);
			yield return null;
		}
		for (int i = middlePosition.Count - 1; i >= 0; i--)
		{
			GotoRunningLiner(middlePosition[i], true, false);
			yield return null;
		}
		GotoRunningLiner(entryPosition, true, false);
		yield return null;
		GotoRunning(FisheryManager.sInstance.m_EntryGrid);
		yield return null;
	}
}
