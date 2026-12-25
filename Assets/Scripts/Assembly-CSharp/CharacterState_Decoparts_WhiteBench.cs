using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_WhiteBench : CharacterState_DecopartsBase
{
	private WhiteBench.RoutineParam routineParam;

	public CharacterState_Decoparts_WhiteBench(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_WhiteBench)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((WhiteBench)decoparts).Finish(routineParam.useMask);
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (WhiteBench.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.sitPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.sitStartTiming);
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		SetDirection();
		animeManager.Play(CharaAnime.Sitdown);
		float t = 0f;
		float time = routineParam.sitTime;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
			yield return null;
		}
		SetPosition(toPosition);
		if (routineParam.sleep)
		{
			playing = true;
			SetDirection(true);
			SetPosition(basePosition + routineParam.sleepPoint);
			PlayAnimeAsync(CharaAnime.SleepChairBegin);
			yield return null;
			PlaySleepingAnimeWithRequestingAbort(Random.Range(routineParam.minActionTime, routineParam.maxActionTime));
			yield return null;
			PlayAnimeAsync(CharaAnime.SleepChairEnd);
			yield return null;
			SetDirection();
			playing = false;
		}
		else
		{
			animeManager.PlayLoop(CharaAnime.Sit);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minActionTime, routineParam.maxActionTime));
			yield return null;
		}
		animeManager.Play(CharaAnime.Situp);
		float t2 = 0f;
		float time2 = routineParam.sitTime;
		while (t2 < time2)
		{
			t2 += Time.deltaTime;
			SetPosition(Vector3.Lerp(toPosition, middlePosition, t2 / time2));
			yield return null;
		}
		SetPosition(middlePosition);
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
