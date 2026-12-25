using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_BeachChair : CharacterState_DecopartsBase
{
	public CharacterState_Decoparts_BeachChair(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_BeachChair)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		((BeachChair)decoparts).Finish();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		BeachChair.RoutineParam routineParam = (BeachChair.RoutineParam)param_;
		BeachChair chair = (BeachChair)decoparts;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.sitPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, chair.sitStartTiming);
		GotoWalkLiner(middlePosition);
		yield return null;
		SetDirection();
		animeManager.Play(CharaAnime.Sitdown);
		float t = 0f;
		float time = chair.sitTime;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
			yield return null;
		}
		playing = true;
		SetDirection(true);
		SetPosition(basePosition + routineParam.sleepPoint);
		PlayAnimeAsync(CharaAnime.SleepChairBegin);
		yield return null;
		PlaySleepingAnimeWithRequestingAbort(Random.Range(chair.minSleepTime, chair.maxSleepTime));
		yield return null;
		PlayAnimeAsync(CharaAnime.SleepChairEnd);
		yield return null;
		playing = false;
		SetDirection();
		animeManager.Play(CharaAnime.Situp);
		float t2 = 0f;
		float time2 = chair.sitTime;
		while (t2 < time2)
		{
			t2 += Time.deltaTime;
			SetPosition(Vector3.Lerp(toPosition, middlePosition, t2 / time2));
			yield return null;
		}
		SetPosition(middlePosition);
		GotoWalkLiner(fromPosition);
		yield return null;
	}
}
