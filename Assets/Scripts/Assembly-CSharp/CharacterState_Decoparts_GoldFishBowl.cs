using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_GoldFishBowl : CharacterState_DecopartsBase
{
	private GoldFishBowl.RoutineParam param;

	public CharacterState_Decoparts_GoldFishBowl(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_GoldFishBowl)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((GoldFishBowl)decoparts).Finish(param.useMask);
		}
	}

	protected override IEnumerator DecopartsRoutine(object _param, bool resumed)
	{
		param = (GoldFishBowl.RoutineParam)_param;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPoint = basePosition + param.entryPoint;
		Vector3 sitEndPoint = basePosition + param.sitPoint;
		character.SetFront();
		SetDirection();
		GotoWalkLinerNoNormalize(sitEndPoint);
		yield return null;
		int random = param.sleepPro;
		if (Random.Range(0, 100) > random)
		{
			animeManager.PlayLoop(CharaAnime.Crouch);
			WaitForSecondWithRequestingAbort(Random.Range(param.minActionTime, param.maxActionTime));
			yield return null;
		}
		else
		{
			Vector3 pos = GetPosition();
			SetLookDirectionLR(decoparts.transform.localPosition, true);
			PlayAnimeAsync(CharaAnime.SleepBegin);
			yield return null;
			animeManager.PlayLoop(CharaAnime.SleepingOpenEye);
			WaitForSecondWithRequestingAbort(Random.Range(param.minActionTime, param.maxActionTime));
			yield return null;
		}
		GotoWalkLiner(entryPoint);
		yield return null;
	}
}
