using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_GoemonBath : CharacterState_DecopartsBase
{
	private GoemonBath goemon;

	private GoemonBath.RoutineParam routineParam;

	private Vector3 defaultPosition = Vector3.zero;

	private Vector3 entryPosition;

	private Vector3 jumpPosition;

	private Vector3 sitPosition;

	private Vector3 playPosition;

	private Vector3 exitPosition;

	private Vector3 particlePosition;

	public CharacterState_Decoparts_GoemonBath(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_GoemonBath)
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
		goemon.StopLidAnimation();
		goemon.PlayLidCloseAnimation();
		goemon.ResetParam();
		if (decoparts != null)
		{
			((GoemonBath)decoparts).Finish(routineParam.useMask);
		}
		return base.OnDecopartsMoving();
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (GoemonBath.RoutineParam)param_;
		goemon = (GoemonBath)decoparts;
		defaultPosition = GetPosition();
		Vector3 basePosition = decoparts.transform.localPosition;
		entryPosition = basePosition + routineParam.entryPoint;
		jumpPosition = basePosition + routineParam.jumpPoint;
		sitPosition = basePosition + routineParam.sitPoint;
		playPosition = basePosition + routineParam.playPoint;
		exitPosition = basePosition + routineParam.exitPoint;
		particlePosition = basePosition + routineParam.particlePoint;
		Vector3 offsetPosition = new Vector3(0f, 1f, 0f);
		float playingMinTime = routineParam.playingMinTime;
		float playingMaxTime = routineParam.playingMaxTime;
		float sitMinTime = routineParam.actionMinTime;
		float sitMaxTime = routineParam.actionMaxTime;
		float closeMinTime = routineParam.closeMinTime;
		float closeMaxTime = routineParam.closeMaxTime;
		int jumpRate = routineParam.jumpRate;
		int jumpCountMax = routineParam.jumpCountMax;
		int jumpCountMin = routineParam.jumpCountMin;
		int termCountMax = routineParam.termCountMax;
		int termCountMin = routineParam.termCountMin;
		playing = true;
		if (routineParam.lonely || routineParam.catCount == 1)
		{
			character.Direction = (Character.DIRECTION)(((!(entryPosition.x > sitPosition.x)) ? 1 : 0) | 2);
			while (goemon.IsLidAnimation())
			{
				PlayAnimeAsync(CharaAnime.Wait);
				yield return null;
			}
			goemon.PlayLidOpenAnimation();
			routineParam.smog.emit = true;
			while (goemon.IsLidAnimation())
			{
				PlayAnimeAsync(CharaAnime.Wait);
				yield return null;
			}
		}
		if (routineParam.lonely)
		{
			animeManager.SetActiveShadow(false);
			RunAsyncAndBlockedResume(_JumpTo(playPosition));
			yield return null;
			SetDirection();
			character.SetFront();
			SetPosition(playPosition);
			animeManager.Play(CharaAnime.Jump3);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			int term_count = 0;
			int term_playCount = Random.Range(termCountMin, termCountMax);
			while (term_count < term_playCount && !RequestingAbort())
			{
				int count = 0;
				int lastRippleCount = -1;
				int playCount = Random.Range(jumpCountMin, jumpCountMax);
				while (count < playCount && !RequestingAbort())
				{
					SetDirection();
					character.SetFront();
					animeManager.Play(CharaAnime.GladMute);
					exSpriteAnimation anime = animeManager.exSpriteAnime;
					while (animeManager.IsPlaying())
					{
						if (anime.GetCurFrameIndex() == 6 && lastRippleCount != count)
						{
							goemon.CreateParticle(routineParam.ripple, character.transform.localPosition);
							lastRippleCount = count;
						}
						yield return null;
					}
					count++;
					yield return null;
				}
				animeManager.Play(CharaAnime.Wait);
				while (animeManager.IsPlaying())
				{
					yield return null;
				}
				term_count++;
				yield return null;
			}
			RunAsyncAndBlockedResume(_JumpFrom(playPosition));
			yield return null;
		}
		else
		{
			animeManager.SetActiveShadow(false);
			RunAsyncAndBlockedResume(_JumpTo(jumpPosition));
			yield return null;
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(entryPosition.x > sitPosition.x)) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			PlayAnimeAndMoveAsync(CharaAnime.Sit, sitPosition, -1f);
			yield return null;
			float sitTime = Random.Range(sitMinTime, sitMaxTime);
			WaitForSecondWithRequestingAbort(sitTime);
			yield return null;
			animeManager.Play(CharaAnime.Situp);
			float t = 0f;
			float sitUpTime = 0.2f;
			while (t < sitUpTime)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(sitPosition, jumpPosition, t / sitUpTime));
				yield return null;
			}
			SetPosition(jumpPosition);
			RunAsyncAndBlockedResume(_JumpFrom(jumpPosition + offsetPosition));
			yield return null;
		}
		yield return null;
		if (Random.Range(0, 100) < 60)
		{
			PlayAnimeAsync(CharaAnime.GladMute, 3);
			yield return null;
		}
		else
		{
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
		}
		playing = false;
		goemon.CatRelease();
		if (decoparts != null)
		{
			((GoemonBath)decoparts).Finish(routineParam.useMask);
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
	}

	private IEnumerator _JumpTo(Vector3 toPosition)
	{
		Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + toPosition) * 0.5f + Character.JumpVector * 2f, toPosition);
		if (goemon.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(entryPosition.x > toPosition.x)) ? 1 : 0) | 2);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((entryPosition.x < toPosition.x) ? 1 : 0) | 2);
		}
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		if (goemon.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((!(entryPosition.x > toPosition.x)) ? 1 : 0) | 2);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((entryPosition.x < toPosition.x) ? 1 : 0) | 2);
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
		if (routineParam.ripple != null)
		{
			goemon.CreateParticle(routineParam.ripple, character.transform.position);
		}
		animeManager.PlayLoop(CharaAnime.HalfSitting);
		yield return null;
		WaitForSecond(0.2f);
		yield return null;
	}

	private IEnumerator _JumpFrom(Vector3 fromPosition)
	{
		Bezier2 bezier = new Bezier2(fromPosition, (fromPosition + entryPosition) * 0.5f + Character.JumpVector * 2f, entryPosition);
		if (goemon.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((entryPosition.x > fromPosition.x) ? 1 : 0) | 0);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(entryPosition.x < fromPosition.x)) ? 1 : 0) | 0);
		}
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		if (routineParam.ripple != null)
		{
			goemon.CreateParticle(routineParam.ripple, character.transform.position);
		}
		if (goemon.IsTurned())
		{
			character.Direction = (Character.DIRECTION)(((entryPosition.x > fromPosition.x) ? 1 : 0) | 0);
		}
		else
		{
			character.Direction = (Character.DIRECTION)(((!(entryPosition.x < fromPosition.x)) ? 1 : 0) | 0);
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
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
	}
}
