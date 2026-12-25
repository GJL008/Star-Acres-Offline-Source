using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FrogPond : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private FrogPond.RoutineParam routineParam;

	public CharacterState_Decoparts_FrogPond(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FrogPond)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((FrogPond)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		RestoreShadow();
		playing = false;
		if (decoparts != null)
		{
			((FrogPond)decoparts).Finish(routineParam.useFlag);
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (FrogPond.RoutineParam)param_;
		FrogPond frogPond = (FrogPond)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 watchingPoint = decoparts.transform.localPosition + routineParam.watchingPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		Vector3 lookPosition = decoparts.transform.localPosition + routineParam.lookPoint;
		FrogPond.ActionType actionType = routineParam.actionType;
		float watchTime = routineParam.watchTime;
		GotoRunningLinerNoNormalize(watchingPoint);
		yield return null;
		animeManager.Play(CharaAnime.Wait);
		SetLookDirection(lookPosition);
		yield return null;
		if (actionType == FrogPond.ActionType.Sit)
		{
			WaitForSecond(0.5f);
			yield return null;
			HideShadow();
			Vector3 sitOffset = new Vector3(0f, -0.5f, 0f);
			PlayAnimeAndMoveAsync(CharaAnime.Sitdown2, Vector3.Lerp(watchingPoint, watchingPoint + sitOffset, 0.5f), 0.3f);
			yield return null;
			PlayAnimeAndMoveAsync(CharaAnime.Sit2, watchingPoint + sitOffset, 0.3f);
			yield return null;
			PlayLoop(CharaAnime.Sit2);
			float diffTime = 0f;
			while (diffTime < watchTime)
			{
				diffTime += Time.deltaTime;
				yield return null;
			}
			PlayAnimeAndMoveAsync(CharaAnime.Situp2, Vector3.Lerp(watchingPoint, watchingPoint + sitOffset, 0.3f), 0.4f);
			yield return null;
			PlayAnimeAndMoveAsync(CharaAnime.Wait, watchingPoint, 0.2f);
			yield return null;
			RestoreShadow();
			WaitForSecond(0.5f);
			yield return null;
		}
		else
		{
			WaitForSecond(0.5f);
			PlayLoop(CharaAnime.Wait);
			yield return null;
			float diffTime2 = 0f;
			float gladTime = Random.Range(1.5f, 3f);
			float gladDiffTime = 0f;
			while (diffTime2 < watchTime)
			{
				if (gladDiffTime >= gladTime)
				{
					PlayAnimeAsync(CharaAnime.GladMute2);
					yield return null;
					PlayLoop(CharaAnime.Wait);
					gladTime = Random.Range(1.5f, 3f);
					gladDiffTime = 0f;
				}
				gladDiffTime += Time.deltaTime;
				diffTime2 += Time.deltaTime;
				yield return null;
			}
			WaitForSecond(0.5f);
			yield return null;
		}
		GotoWalkLinerNoNormalize(exitPosition);
		playing = true;
		yield return null;
	}
}
