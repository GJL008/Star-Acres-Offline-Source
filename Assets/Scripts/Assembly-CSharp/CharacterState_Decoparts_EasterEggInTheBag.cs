using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_EasterEggInTheBag : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private EasterEggInTheBag.RoutineParam routineParam;

	private EasterEggInTheBag.ActionType actionType;

	public CharacterState_Decoparts_EasterEggInTheBag(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_EasterEggInTheBag)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((EasterEggInTheBag)decoparts).Finish(routineParam.entryIndex);
		}
		RestoreShadow();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		SetPosition(decoparts.transform.localPosition + routineParam.entryPoint);
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
			((EasterEggInTheBag)decoparts).Finish(routineParam.entryIndex);
		}
		RestoreShadow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (EasterEggInTheBag.RoutineParam)param_;
		EasterEggInTheBag sakuraPond = (EasterEggInTheBag)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		List<Vector3> actionPosition = routineParam.actionPoint;
		int actionNum = actionPosition.Count;
		for (int i = 0; i < actionNum; i++)
		{
			actionPosition[i] = decoparts.transform.localPosition + actionPosition[i];
		}
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		int entryIndex = routineParam.entryIndex;
		if (entryIndex == 0 || entryIndex == 1)
		{
			actionType = EasterEggInTheBag.ActionType.SLEEP;
		}
		while (true)
		{
			if (actionType == EasterEggInTheBag.ActionType.SLEEP)
			{
				RunAsyncAndBlockedResume(_Sleep(entryPosition, actionPosition, exitPosition, Random.Range(routineParam.sleepMinTime, routineParam.sleepMaxTime)));
			}
			else if (actionType == EasterEggInTheBag.ActionType.END)
			{
				break;
			}
			yield return null;
		}
	}

	protected IEnumerator _Sleep(Vector3 entryPosition, List<Vector3> actionPosition, Vector3 exitPosition, float sleepTime)
	{
		SetLookDirection(actionPosition[0]);
		Vector3 jumpStartPosition = entryPosition;
		Vector3 jumpEndPosition = actionPosition[0];
		PlayJumpMotionAsync(jumpEndPosition);
		yield return null;
		bool sleep = false;
		if (Random.Range(0f, 1f) > 0.5f)
		{
			sleep = true;
		}
		if (sleep)
		{
			animeManager.PlayLoop(CharaAnime.Wait);
			SetDirection(true);
			character.SetFront();
			yield return null;
			SetDirection(true);
			character.SetFront();
			PlayAnimeAsync(CharaAnime.SleepBegin);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sleeping);
			float t_sleep = 0f;
			while (sleepTime > t_sleep)
			{
				t_sleep += Time.deltaTime;
				yield return null;
			}
			yield return null;
			PlayAnimeAsync(CharaAnime.SleepEnd);
			yield return null;
		}
		else
		{
			animeManager.PlayLoop(CharaAnime.Wait);
			SetLookDirection(entryPosition);
			yield return null;
			animeManager.PlayLoop(CharaAnime.HalfSitting);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sit);
			SetPosition(actionPosition[1]);
			float t_sleep2 = 0f;
			while (sleepTime > t_sleep2)
			{
				t_sleep2 += Time.deltaTime;
				yield return null;
			}
			yield return null;
			animeManager.PlayLoop(CharaAnime.HalfSitting);
			yield return null;
		}
		SetPosition(actionPosition[0]);
		SetLookDirection(exitPosition);
		animeManager.PlayLoop(CharaAnime.Wait);
		float t_wait = 0f;
		while (0.5f > t_wait)
		{
			t_wait += Time.deltaTime;
			yield return null;
		}
		SetPosition(actionPosition[0]);
		SetLookDirection(exitPosition);
		yield return null;
		SetLookDirection(exitPosition);
		jumpStartPosition = actionPosition[0];
		jumpEndPosition = exitPosition;
		PlayJumpMotionAsync(jumpEndPosition);
		yield return null;
		actionType = EasterEggInTheBag.ActionType.END;
	}
}
