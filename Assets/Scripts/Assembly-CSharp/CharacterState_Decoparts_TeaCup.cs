using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_TeaCup : CharacterState_DecopartsBase
{
	private TeaCup cup;

	private TeaCup.RoutineParam routineParam;

	private Vector3 defaultPosition = Vector3.zero;

	private Vector3 entryPosition;

	private Vector3 sitPosition;

	private Vector3 sleepPosition;

	private Vector3 exitPosition;

	public CharacterState_Decoparts_TeaCup(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_TeaCup)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(defaultPosition);
		animeManager.SetActiveShadow(true);
		RestoreShadow();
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
			((TeaCup)decoparts).Finish(routineParam.useMask);
		}
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (TeaCup.RoutineParam)param_;
		cup = (TeaCup)decoparts;
		defaultPosition = GetPosition();
		entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		sitPosition = decoparts.transform.localPosition + routineParam.sitPoint;
		sleepPosition = decoparts.transform.localPosition + routineParam.sleepPoint;
		exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		float sleepMinTime = routineParam.sleepingMinTime;
		float sleepMaxTime = routineParam.sleepingMaxTime;
		float sitMinTime = routineParam.actionMinTime;
		float sitMaxTime = routineParam.actionMaxTime;
		float closeMinTime = routineParam.closeMinTime;
		float closeMaxTime = routineParam.closeMaxTime;
		int sleepCloseLibRate = routineParam.sleepLibCloseRate;
		int jumpRate = routineParam.jumpRate;
		playing = true;
		animeManager.SetActiveShadow(false);
		RunAsyncAndBlockedResume(_JumpTo());
		yield return null;
		if (routineParam.sleep)
		{
			SetPosition(sleepPosition);
			SetDirection();
			character.SetFront();
			animeManager.Play(CharaAnime.SleepBegin);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			animeManager.PlayLoop(CharaAnime.Sleeping);
			yield return null;
			float sleepTime = Random.Range(sleepMinTime, sleepMaxTime);
			WaitForSecondWithRequestingAbort(sleepTime);
			yield return null;
			animeManager.Play(CharaAnime.SleepEnd);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
		}
		else
		{
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(entryPosition.x < sitPosition.x)) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			SetPosition(sitPosition);
			animeManager.PlayLoop(CharaAnime.Crouch);
			yield return null;
			float sitTime = Random.Range(sitMinTime, sitMaxTime);
			WaitForSecondWithRequestingAbort(sitTime);
			yield return null;
		}
		yield return null;
		RunAsyncAndBlockedResume(_JumpFrom());
		yield return null;
		playing = false;
		if (decoparts != null)
		{
			((TeaCup)decoparts).Finish(routineParam.useMask);
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
	}

	private IEnumerator _JumpTo()
	{
		Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + sitPosition) * 0.5f + Character.JumpVector * 2f, sitPosition);
		if (cup.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(entryPosition.x > sitPosition.x)) ? 1 : 0) | 2);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((entryPosition.x < sitPosition.x) ? 1 : 0) | 2);
		}
		animeManager.Play(CharaAnime.Jump1);
		yield return null;
		if (cup.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(entryPosition.x > sitPosition.x)) ? 1 : 0) | 2);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((entryPosition.x < sitPosition.x) ? 1 : 0) | 2);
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
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		WaitForSecond(0.2f);
		yield return null;
	}

	private IEnumerator _JumpFrom()
	{
		Bezier2 bezier = new Bezier2(sitPosition, (sitPosition + entryPosition) * 0.5f + Character.JumpVector * 2f, entryPosition);
		if (cup.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((entryPosition.x > sitPosition.x) ? 1 : 0) | 0);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(entryPosition.x < sitPosition.x)) ? 1 : 0) | 0);
		}
		animeManager.Play(CharaAnime.Jump1);
		yield return null;
		if (cup.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((entryPosition.x > sitPosition.x) ? 1 : 0) | 0);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(entryPosition.x < sitPosition.x)) ? 1 : 0) | 0);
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
		SetPosition(entryPosition);
		animeManager.Play(CharaAnime.Jump3);
		yield return null;
	}
}
