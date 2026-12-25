using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SnoopyDogHouse : CharacterState_DecopartsBase
{
	private SnoopyDogHouse dogHouse;

	private SnoopyDogHouse.RoutineParam param;

	public CharacterState_Decoparts_SnoopyDogHouse(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SnoopyDogHouse)
	{
	}

	public override void OnFinished()
	{
		if (dogHouse != null)
		{
			dogHouse.Finish();
		}
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		dogHouse.Finish();
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		param = (SnoopyDogHouse.RoutineParam)param_;
		dogHouse = (SnoopyDogHouse)decoparts;
		GotoRunningLinerNoNormalize(param.layStartPoint);
		yield return null;
		SetLookDirection(param.layPoint);
		PlayAnimeAndMoveAsync(CharaAnime.Lay, param.layPoint, dogHouse.sittingTime);
		yield return null;
		if (Random.value < 0.5f)
		{
			SetLookDirection(param.entryPoint);
		}
		PlayLoop(CharaAnime.Lay);
		float layTime = Random.Range(dogHouse.minLayTime, dogHouse.maxLayTime);
		WaitForSecondWithRequestingAbort(layTime);
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Lay, param.layEndPoint, dogHouse.sittingTime);
		yield return null;
		GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
		dogHouse.Finish();
	}
}
