using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_DeptSpring : CharacterState_DecopartsBase
{
	private DeptSpring spring;

	private DeptSpring.RoutineParam routineParam;

	public CharacterState_Decoparts_DeptSpring(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_DeptSpring)
	{
	}

	public override void OnFinished()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		if (decoparts != null)
		{
			((DeptSpring)decoparts).StopSpriteAnimation();
			((DeptSpring)decoparts).RequestStopBGM();
			((DeptSpring)decoparts).Finish(routineParam.useMask);
		}
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		if (decoparts != null)
		{
			((DeptSpring)decoparts).StopSpriteAnimation();
			((DeptSpring)decoparts).RequestStopBGM();
			((DeptSpring)decoparts).Finish(routineParam.useMask);
		}
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (DeptSpring.RoutineParam)param_;
		spring = (DeptSpring)decoparts;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = basePosition + routineParam.entryPoint;
		Vector3 middlePosition = basePosition + routineParam.middlePoint;
		Vector3 actionPosition = basePosition + routineParam.actionPoint;
		Vector3 exitPosition = basePosition + routineParam.exitPoint;
		playing = true;
		animeManager.SetActiveShadow(false);
		character.Direction = (Character.DIRECTION)(((entryPosition.x < middlePosition.x) ? 1 : 0) | 0);
		PlayJumpMotionAsync(middlePosition);
		yield return null;
		character.Direction = (Character.DIRECTION)(((entryPosition.x < actionPosition.x) ? 1 : 0) | 0);
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown, actionPosition, -1f);
		yield return null;
		spring.RequestPlayBGM();
		yield return null;
		spring.PlaySpriteAnimation();
		animeManager.PlayLoop(CharaAnime.Sit);
		WaitForSecondWithRequestingAbort(Random.Range(routineParam.minActionTime, routineParam.maxActionTime));
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Situp, middlePosition, -1f);
		yield return null;
		spring.StopSpriteAnimation();
		spring.RequestStopBGM();
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < actionPosition.x)) ? 1 : 0) | 2);
		PlayJumpMotionAsync(exitPosition);
		yield return null;
		playing = false;
		yield return null;
	}
}
