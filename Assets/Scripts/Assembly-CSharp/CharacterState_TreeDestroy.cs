using System;
using System.Collections;
using UnityEngine;

public class CharacterState_TreeDestroy : CharacterStateBase
{
	public CharacterState_TreeDestroy(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.TreeDestroy, CharacterStateType.Work)
	{
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		GameObject obj = (GameObject)param;
		ObstacleTreeManager tree = obj.GetComponent<ObstacleTreeManager>();
		ObjectManager objManager = obj.GetComponent<ObjectManager>();
		tree.DestroyReserve();
		GotoRunning(objManager, new Vector2Int[2]
		{
			new Vector2Int(0, 0),
			new Vector2Int(1, 1)
		});
		yield return null;
		Vector3 resumePosition = GetPosition();
		Vector3 pos = new Vector3((!(obj.transform.localPosition.x < GetPosition().x)) ? (-1.2f) : 1.2f, 1f, 1f);
		pos = CharacterStateBase.NormalizePosition(pos);
		GotoRunningLiner(objManager.transform.localPosition + pos);
		yield return null;
		Action action = () =>
		{
			tree.SetChopAction();
		};
		CharacterAnimeManager.CALLBACK_INFO[] callbacks = new CharacterAnimeManager.CALLBACK_INFO[3]
		{
			new CharacterAnimeManager.CALLBACK_INFO(3, action),
			new CharacterAnimeManager.CALLBACK_INFO(9, action),
			new CharacterAnimeManager.CALLBACK_INFO(15, action)
		};
		PlayAnimeAsync(CharaAnime.Chop, callbacks);
		yield return null;
		tree.SetFallsDownAction(GetPosition().x > tree.transform.localPosition.x);
		RunAsyncAndBlockedResume(GladOrFarmCare());
		yield return null;
		GotoWalkLiner(resumePosition);
		yield return null;
	}
}
