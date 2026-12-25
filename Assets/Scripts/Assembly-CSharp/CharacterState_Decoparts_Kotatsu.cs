using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Kotatsu : CharacterState_DecopartsBase
{
	private const int SEATCOUNT = 4;

	private Kotatsu kotatsu;

	private Kotatsu.RoutineParam param;

	public CharacterState_Decoparts_Kotatsu(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Kotatsu)
	{
	}

	public override void OnFinished()
	{
		if (kotatsu != null)
		{
			kotatsu.Finish(param);
		}
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		kotatsu.Finish(param);
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		param = (Kotatsu.RoutineParam)param_;
		kotatsu = (Kotatsu)decoparts;
		if (param.index == 1)
		{
			kotatsu.IsIntoKotatsu(true, true);
		}
		else if (param.index == 2)
		{
			kotatsu.IsIntoKotatsu(true, false);
		}
		KeepGotoNoNormalize(param.sitStartPoint);
		yield return null;
		if (param.actionType == Kotatsu.ActionType.Sit)
		{
			SetLookDirection(param.lookPoint);
			PlayAnimeAndMoveAsync(CharaAnime.Sitdown2, param.sitPoint, kotatsu.sittingTime);
			yield return null;
			SetLookDirection(param.lookPoint);
			PlayLoop(CharaAnime.Sit2);
			float sitTime = Random.Range(kotatsu.minSitTime, kotatsu.maxSitTime);
			WaitForSecondWithRequestingAbort(sitTime);
			yield return null;
			SetLookDirection(param.lookPoint);
			PlayAnimeAndMoveAsync(CharaAnime.Situp2, param.sitEndPoint, kotatsu.sittingTime);
			yield return null;
			SetPosition(param.entryPoint);
			GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
		}
		else if (param.actionType == Kotatsu.ActionType.Lay)
		{
			SetLookDirection(param.lookPoint);
			PlayAnimeAndMoveAsync(CharaAnime.Lay, param.layPoint, kotatsu.sittingTime);
			yield return null;
			if (Random.value < 0.5f)
			{
				SetLookDirection(param.entryPoint);
			}
			PlayLoop(CharaAnime.Lay);
			float layTime = Random.Range(kotatsu.minSitTime * 1.5f, kotatsu.maxSitTime * 1.5f);
			WaitForSecondWithRequestingAbort(layTime);
			yield return null;
			PlayAnimeAndMoveAsync(CharaAnime.Lay, param.sitStartPoint, kotatsu.sittingTime);
			yield return null;
			GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
		}
		else if (param.actionType == Kotatsu.ActionType.Sleep)
		{
			SetLookDirection(param.lookPoint);
			PlayAnimeAndMoveAsync(CharaAnime.SleepBegin, param.sleepPoint, kotatsu.sittingTime);
			yield return null;
			SetLookDirection(param.lookPoint);
			PlayLoop(CharaAnime.Sleeping);
			float sleepTime = Random.Range(kotatsu.minSitTime * 2f, kotatsu.maxSitTime * 2f);
			WaitForSecondWithRequestingAbort(sleepTime);
			yield return null;
			SetLookDirection(param.lookPoint);
			PlayAnimeAndMoveAsync(CharaAnime.SleepEnd, param.sitStartPoint, kotatsu.sittingTime);
			yield return null;
			GotoRunningOrWalkNoNormalizeIfAbort(param.entryPoint);
		}
		if (param.index == 1)
		{
			kotatsu.IsIntoKotatsu(false, true);
		}
		else if (param.index == 2)
		{
			kotatsu.IsIntoKotatsu(false, false);
		}
	}
}
