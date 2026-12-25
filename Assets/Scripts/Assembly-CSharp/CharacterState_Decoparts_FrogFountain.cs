using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_FrogFountain : CharacterState_DecopartsBase
{
	private FrogFountain.RoutineParam routineParam;

	public CharacterState_Decoparts_FrogFountain(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_FrogFountain)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((FrogFountain)decoparts).Finish(routineParam.useMask);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		((FrogFountain)decoparts).StopAnimation();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (FrogFountain.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 middlePosition = basePosition + routineParam.middlePoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		Vector3 exitPosition = basePosition + routineParam.exitPoint;
		FrogFountain fountain = decoparts.GetComponent<FrogFountain>();
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		SetDirection();
		if (routineParam.splash)
		{
			playing = true;
			SetLookDirection(toPosition);
			PlayJumpMotionAsync(toPosition);
			yield return null;
			fountain.PlayWaterAnimation();
			fountain.PlaySplashAnimation();
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((fromPosition.x < toPosition.x) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			PlayAnimeAndMoveAsync(CharaAnime.Sitdown, basePosition + routineParam.sitPoint, -1f);
			yield return null;
			while (fountain.IsPlaySpriteAnimation())
			{
				yield return null;
			}
			fountain.StopAnimation();
			PlayAnimeAndMoveAsync(CharaAnime.Situp, toPosition, -1f);
			yield return null;
			SetPosition(toPosition);
			switch (Random.Range(0, 10))
			{
			case 0:
			case 1:
				PlayAnimeAsync(CharaAnime.FarmCare);
				yield return null;
				break;
			case 2:
			case 3:
				PlayAnimeAsync(CharaAnime.GladMute, 3);
				yield return null;
				break;
			default:
				PlayAnimeAsync(CharaAnime.Surprise);
				yield return null;
				break;
			}
			SetLookDirection(middlePosition);
			PlayJumpMotionAsync(middlePosition);
			yield return null;
			playing = false;
		}
		else
		{
			SetLookDirection(toPosition);
			KeepGotoNoNormalize(toPosition);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sing);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minActionTime, routineParam.maxActionTime));
			yield return null;
		}
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
