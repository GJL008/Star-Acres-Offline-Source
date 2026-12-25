using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SalarDeUyuni : CharacterState_DecopartsBase
{
	private SalarDeUyuni uyuni;

	private SalarDeUyuni.RoutineParam routineParam;

	private Vector3 fromPosition;

	private Vector3 middlePosition;

	private Vector3 actionPosition;

	private exSprite reflection;

	private Color visibleColor = new Color(1f, 1f, 1f, 0.63f);

	private Color invisibleColor = new Color(1f, 1f, 1f, 0f);

	public CharacterState_Decoparts_SalarDeUyuni(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SalarDeUyuni)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (uyuni != null)
		{
			uyuni.Finish(routineParam.useFlag);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		if (uyuni != null)
		{
			uyuni.SetActiveMask(false);
			RestoreShadow();
			uyuni.Finish(routineParam.useFlag);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		uyuni = (SalarDeUyuni)decoparts;
		routineParam = (SalarDeUyuni.RoutineParam)param_;
		Vector3 basePosition = decoparts.transform.localPosition;
		fromPosition = basePosition + routineParam.entryPoint;
		middlePosition = basePosition + routineParam.middlePoint;
		actionPosition = basePosition + routineParam.actionPoint;
		reflection = character.gameObject.transform.Find("Reflection").GetComponent<exSprite>();
		GotoWalkLinerNoNormalize(middlePosition);
		yield return null;
		uyuni.SetActiveMask(true);
		animeManager.SetActiveShadow(false);
		RunAsyncAndBlockedResume(_ReflectionJumpTo());
		yield return null;
		int animNum = Random.Range(0, 6);
		float actionTime = Random.Range(routineParam.minActionTime, routineParam.maxActionTime);
		switch (animNum)
		{
		case 0:
			animeManager.PlayLoop(CharaAnime.ReflectionWaitFront);
			WaitForSecondWithRequestingAbort(actionTime);
			yield return null;
			break;
		case 1:
			animeManager.PlayLoop(CharaAnime.ReflectionGlad);
			WaitForSecondWithRequestingAbort(actionTime);
			yield return null;
			break;
		case 2:
			animeManager.PlayLoop(CharaAnime.ReflectionCrouch);
			WaitForSecondWithRequestingAbort(actionTime);
			yield return null;
			break;
		case 3:
			PlayAnimeAsync(CharaAnime.ReflectionSleepBegin);
			yield return null;
			animeManager.PlayLoop(CharaAnime.ReflectionSleeping);
			WaitForSecondWithRequestingAbort(actionTime);
			yield return null;
			PlayAnimeAsync(CharaAnime.ReflectionSleepEnd);
			yield return null;
			break;
		default:
			PlayAnimeAndWaitTime(CharaAnime.ReflectionSigPoseReserve);
			yield return null;
			animeManager.PlayLoop(CharaAnime.ReflectionSigPose);
			WaitForSecondWithRequestingAbort(actionTime / 3f);
			yield return null;
			PlayAnimeAndWaitTime(CharaAnime.ReflectionSigPoseReserve);
			yield return null;
			break;
		}
		SetLookDirection(middlePosition);
		animeManager.SetActiveShadow(false);
		RunAsyncAndBlockedResume(_ReflectionJumpFrom());
		yield return null;
		uyuni.SetActiveMask(false);
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}

	private IEnumerator _ReflectionJumpTo()
	{
		Bezier2 bezier = new Bezier2(middlePosition, (middlePosition + actionPosition) * 0.5f + Character.JumpVector * 2f, actionPosition);
		if (uyuni.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(middlePosition.x > actionPosition.x)) ? 1 : 0) | 2);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((middlePosition.x < actionPosition.x) ? 1 : 0) | 2);
		}
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		if (uyuni.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(middlePosition.x > actionPosition.x)) ? 1 : 0) | 2);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((middlePosition.x < actionPosition.x) ? 1 : 0) | 2);
		}
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float now = 0f;
		while (now < limit)
		{
			SetPosition(bezier.GetPointAtTime(now / limit));
			now += Time.deltaTime;
			yield return null;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		yield return null;
		animeManager.SetActiveShadow(true);
		animeManager.PlayLoop(CharaAnime.ReflectionHalfSittingBack);
		float alphaSpeed = routineParam.colorAlphaSpeed;
		float time = 0f;
		while (time < alphaSpeed)
		{
			reflection.color = Color.Lerp(invisibleColor, visibleColor, time / alphaSpeed);
			time += Time.deltaTime;
			yield return null;
		}
	}

	private IEnumerator _ReflectionJumpFrom()
	{
		Bezier2 bezier = new Bezier2(actionPosition, (actionPosition + fromPosition) * 0.5f + Character.JumpVector * 2f, fromPosition);
		if (uyuni.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((fromPosition.x > actionPosition.x) ? 1 : 0) | 0);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(fromPosition.x < actionPosition.x)) ? 1 : 0) | 0);
		}
		animeManager.Play(CharaAnime.ReflectionJumpFront1);
		float alphaSpeed = routineParam.colorAlphaSpeed;
		float time = 0f;
		while (time < alphaSpeed)
		{
			reflection.color = Color.Lerp(visibleColor, invisibleColor, time / alphaSpeed);
			time += Time.deltaTime;
			yield return null;
		}
		if (uyuni.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((fromPosition.x > actionPosition.x) ? 1 : 0) | 0);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(fromPosition.x < actionPosition.x)) ? 1 : 0) | 0);
		}
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float now = 0f;
		while (now < limit)
		{
			SetPosition(bezier.GetPointAtTime(now / limit));
			now += Time.deltaTime;
			yield return null;
		}
		animeManager.SetActiveShadow(true);
		SetPosition(fromPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}
}
