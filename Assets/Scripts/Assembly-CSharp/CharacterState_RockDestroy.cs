using System;
using System.Collections;
using UnityEngine;

public class CharacterState_RockDestroy : CharacterStateBase
{
	public CharacterState_RockDestroy(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.RockDestroy, CharacterStateType.Work)
	{
	}

	private bool _RockDestroyReserve(RockManager rock)
	{
		if (rock == null)
		{
			return false;
		}
		bool result = true;
		try
		{
			rock.DestroyReserve();
		}
		catch (Exception)
		{
			result = false;
		}
		return result;
	}

	public override IEnumerator Routine(object param, bool resumed)
	{
		GameObject obj = (GameObject)param;
		RockManager rock = obj.GetComponent<RockManager>();
		ObjectManager objManager = obj.GetComponent<ObjectManager>();
		if (_RockDestroyReserve(rock))
		{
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
			PlayAnimeAsync(CharaAnime.Pickaxe, 6, () =>
			{
				rock.CreateParticle();
			});
			yield return null;
			PlayAnimeAsync(CharaAnime.Pickaxe, 6, () =>
			{
				rock.DestroyStart();
			});
			yield return null;
			RunAsyncAndBlockedResume(GladOrFarmCare());
			yield return null;
			GotoWalkLiner(resumePosition);
			yield return null;
		}
	}
}
