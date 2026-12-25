using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_BigLotus : CharacterState_DecopartsBase
{
	private BigLotus.RoutineParam routineParam;

	public CharacterState_Decoparts_BigLotus(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_BigLotus)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (decoparts != null && routineParam != null)
		{
			((BigLotus)decoparts).Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		if (decoparts != null && routineParam != null)
		{
			((BigLotus)decoparts).Finish(routineParam.useFlag);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (BigLotus.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		BigLotus lotus = decoparts.GetComponent<BigLotus>();
		Vector3 fromPosition = basePosition + routineParam.entryPoint;
		Vector3 toPosition = basePosition + routineParam.actionPoint;
		Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.actionStartTiming);
		KeepGotoNoNormalize(middlePosition);
		yield return null;
		if (routineParam.actionType == BigLotus.ActionType.Sit)
		{
			lotus.PlayRainDropAnimation();
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | 0);
			character.Direction = sitDirection;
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
		}
		else if (routineParam.actionType == BigLotus.ActionType.Jump)
		{
			Vector3 jumpPosition = basePosition + routineParam.jumpPoint;
			SetLookDirection(jumpPosition);
			PlayJumpMotionAsync(jumpPosition);
			yield return null;
			SetDirection(true);
			Character.DIRECTION sitDirection2 = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | 0);
			character.Direction = sitDirection2;
			PlayAnimeAndMoveAsync(CharaAnime.Sitdown, basePosition + routineParam.actionPoint, -1f);
			yield return null;
			lotus.PlayRainDropAnimation();
		}
		else if (routineParam.actionType == BigLotus.ActionType.Dive)
		{
			SetLookDirection(toPosition);
			Bezier2 bezier = new Bezier2(middlePosition, (toPosition + middlePosition) * 0.5f + Character.JumpVector * routineParam.diveJumpHeight, toPosition);
			PlayAnimeAsync(CharaAnime.Jump1);
			yield return null;
			animeManager.Play(CharaAnime.Jump2);
			float t2 = 0f;
			float time2 = routineParam.actionTime;
			bool switchAnime = false;
			while (t2 < time2)
			{
				t2 += Time.deltaTime;
				float a = Mathf.Clamp01(t2 / time2);
				if (!switchAnime && a > routineParam.action2StartTiming)
				{
					animeManager.Play(CharaAnime.Dive);
					switchAnime = true;
				}
				SetPosition(bezier.GetPointAtTime(a));
				yield return null;
			}
			if (lotus != null)
			{
				lotus.EmmitDustParticle();
			}
			middlePosition = fromPosition + routineParam.diveLandingOffset;
		}
		SetPosition(toPosition);
		WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
		yield return null;
		SetLookDirectionLR(fromPosition);
		animeManager.Play(CharaAnime.Situp);
		float t3 = 0f;
		float time3 = routineParam.situpTime;
		while (t3 < time3)
		{
			t3 += Time.deltaTime;
			SetPosition(Vector3.Lerp(toPosition, middlePosition, t3 / time3));
			yield return null;
		}
		SetPosition(middlePosition);
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}
}
