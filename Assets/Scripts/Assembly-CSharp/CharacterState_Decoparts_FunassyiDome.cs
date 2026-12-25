using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FunassyiDome : CharacterState_DecopartsBase
{
	private FunassyiDome dome;

	private FunassyiDome.RoutineParam routineParam;

	public CharacterState_Decoparts_FunassyiDome(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FunassyiDome)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((FunassyiDome)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (dome != null)
		{
			dome.transform.localScale = Vector3.one;
			dome.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		dome = (FunassyiDome)decoparts;
		routineParam = (FunassyiDome.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 middlePosition = basePosition + routineParam.middlePoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		Vector3 exitPosition = basePosition + routineParam.exitPoint;
		character.Direction = ((fromPosition.x < middlePosition.x) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		animeManager.PlayLoop(CharaAnime.CrawlBack);
		float t = 0f;
		float time = routineParam.crawlTime;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(fromPosition, middlePosition, t / time));
			yield return null;
		}
		dome.PlaySE();
		Character.DIRECTION sitDirection = (Character.DIRECTION)(((middlePosition.x < toPosition.x) ? 1 : 0) | ((middlePosition.y < toPosition.y) ? 2 : 0));
		character.Direction = sitDirection;
		animeManager.Play(CharaAnime.Sitdown);
		t = 0f;
		time = routineParam.actionTime;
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
		animeManager.PlayLoop(CharaAnime.CrawlFront);
		t = 0f;
		time = routineParam.crawlTime;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(middlePosition, exitPosition, t / time));
			yield return null;
		}
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
