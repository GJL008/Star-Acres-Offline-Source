using System;
using System.Collections;
using UnityEngine;

public class CharacterState_RodBox : CharacterStateBase
{
	private FishingRodBox box;

	public CharacterState_RodBox(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.RodBox, CharacterStateType.Work)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		box = (FishingRodBox)param;
		while (_IsRepairing())
		{
			Vector3[] path = box.GetPath();
			int mapid = MapController.GetNearMapId(path[0]);
			if (!resumed)
			{
				GotoRunning(mapid);
				yield return null;
				GotoRunningLiner(path);
				yield return null;
			}
			else
			{
				SetNormalizePosition(path[path.Length - 1]);
			}
			resumed = false;
			character.Direction = Character.DIRECTION.Right;
			animeManager.PlayLoop(CharaAnime.RepairRod);
			while (_IsRepairing())
			{
				yield return null;
			}
			Array.Reverse(path);
			GotoRunningLiner(path);
			yield return null;
			GotoRunningLiner(CharacterStateBase.GetPositionByMapId(mapid));
			yield return null;
		}
		box.QuitRepair();
	}

	private bool _IsRepairing()
	{
		return FishingController.IsRepairingRodExist();
	}
}
