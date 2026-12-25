using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FunassyiUmbrella : CharacterState_DecopartsBase
{
	private FunassyiChair.RoutineParam routineParam;

	public CharacterState_Decoparts_FunassyiUmbrella(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FunassyiUmbrella)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((FunassyiUmbrella)decoparts).StopRainDropAnimation();
			((FunassyiUmbrella)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (decoparts != null)
		{
			((FunassyiUmbrella)decoparts).StopRainDropAnimation();
			((FunassyiUmbrella)decoparts).Finish(routineParam.useFlag);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (FunassyiChair.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		FunassyiUmbrella umbrella = decoparts.GetComponent<FunassyiUmbrella>();
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.actionStartTiming);
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		umbrella.PlayRainDropAnimation();
		if (routineParam.actionType == FunassyiChair.ActionType.Sit)
		{
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			umbrella.PlaySE();
			animeManager.Play(CharaAnime.Sitdown);
			float t = 0f;
			float time = routineParam.actionTime;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
				yield return null;
			}
			animeManager.PlayLoop(CharaAnime.Sit);
			SetPosition(toPosition);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
			yield return null;
			SetLookDirectionLR(fromPosition);
			animeManager.Play(CharaAnime.Situp);
			t = 0f;
			time = routineParam.situpTime;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(toPosition, middlePosition, t / time));
				yield return null;
			}
			SetPosition(middlePosition);
		}
		else if (routineParam.actionType == FunassyiChair.ActionType.Dive)
		{
			SetLookDirection(toPosition);
			KeepGotoNoNormalize(toPosition);
			yield return null;
			PlayAnimeAsync(CharaAnime.FunassyiHeadBangingNyanko);
			yield return null;
			SetPosition(toPosition);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
			yield return null;
			SetLookDirectionLR(fromPosition);
		}
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
