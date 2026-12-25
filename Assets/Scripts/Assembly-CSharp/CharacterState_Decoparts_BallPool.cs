using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_BallPool : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	public CharacterState_Decoparts_BallPool(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_BallPool)
	{
	}

	public override void OnFinished()
	{
		GotoWalkLiner(defaultPosition);
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		playing = false;
		if (decoparts != null)
		{
			animeManager.SetActiveShadow(true);
			((BallPool)decoparts).Finish();
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		BallPool.RoutineParam routineParam = (BallPool.RoutineParam)param_;
		BallPool pool = (BallPool)decoparts;
		defaultPosition = GetPosition();
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = basePosition + routineParam.entryPoint;
		Vector3 jumpPosition = basePosition + routineParam.jumpPoint;
		Vector3 exitPosition = basePosition + routineParam.exitPoint;
		Vector3 particlePosition = basePosition + routineParam.particlePoint;
		Vector3 jumphigh = basePosition + routineParam.jumpPointHigh;
		playing = true;
		UpdateCharacterDivision(true);
		if (routineParam.actionType == BallPool.ActionType.Jump)
		{
			int jumpCountMax = routineParam.jumpCountMax;
			int jumpCountMin = routineParam.jumpCountMin;
			int termCountMax = routineParam.termCountMax;
			int termCountMin = routineParam.termCountMin;
			Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + jumpPosition) * 0.5f + Character.JumpVector * 2f, jumpPosition);
			SetLookDirection(jumpPosition);
			character.SetBack();
			animeManager.Play(CharaAnime.Jump1);
			animeManager.SetActiveShadow(false);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			SetLookDirection(jumpPosition);
			animeManager.Play(CharaAnime.Jump2);
			float time = animeManager.GetAnimeLength(CharaAnime.Jump2);
			float t = 0f;
			while (animeManager.IsPlaying())
			{
				float a = Mathf.Clamp01(t / time);
				SetPosition(bezier.GetPointAtTime(a));
				t += Time.deltaTime;
				yield return null;
			}
			((BallPool)decoparts).PlaySE();
			CreateParticle(routineParam.particle, particlePosition);
			SetDirection();
			character.SetFront();
			SetPosition(jumpPosition);
			animeManager.Play(CharaAnime.Jump3);
			while (animeManager.IsPlaying())
			{
				yield return null;
			}
			character.SetFront();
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
							((BallPool)decoparts).PlaySE();
							CreateParticle(routineParam.particle, particlePosition);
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
			yield return null;
		}
		else if (routineParam.actionType == BallPool.ActionType.Dive)
		{
			Vector3 fromPosition = basePosition + routineParam.entryPoint;
			Vector3 toPosition = basePosition + routineParam.actionPoint;
			Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.actionStartTiming);
			SetLookDirection(toPosition);
			character.SetBack();
			Bezier2 bezier2 = new Bezier2(middlePosition, (toPosition + middlePosition) * 0.5f + Character.JumpVector * routineParam.diveJumpHeight, toPosition);
			PlayAnimeAsync(CharaAnime.Jump1);
			animeManager.SetActiveShadow(false);
			yield return null;
			animeManager.Play(CharaAnime.Jump2);
			float t2 = 0f;
			float time2 = routineParam.actionTime;
			bool switchAnime = false;
			while (t2 < time2)
			{
				t2 += Time.deltaTime;
				float a2 = Mathf.Clamp01(t2 / time2);
				if (!switchAnime && a2 > routineParam.action2StartTiming)
				{
					animeManager.Play(CharaAnime.Dive);
					switchAnime = true;
				}
				SetPosition(bezier2.GetPointAtTime(a2));
				yield return null;
			}
			((BallPool)decoparts).PlaySE();
			CreateParticle(routineParam.particle, particlePosition);
			middlePosition = fromPosition + routineParam.diveLandingOffset;
			SetPosition(toPosition);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
			yield return null;
			SetLookDirectionLR(fromPosition);
			animeManager.Play(CharaAnime.Tumble2);
			yield return null;
			character.SetFront();
		}
		Bezier2 bezier_a = new Bezier2(jumpPosition, (jumpPosition + exitPosition) * 0.5f + Character.JumpVector * 2f, exitPosition);
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		animeManager.Play(CharaAnime.Jump2);
		float time_a = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t_a = 0f;
		while (animeManager.IsPlaying())
		{
			float a3 = Mathf.Clamp01(t_a / time_a);
			SetPosition(bezier_a.GetPointAtTime(a3));
			t_a += Time.deltaTime;
			yield return null;
		}
		animeManager.SetActiveShadow(true);
		playing = false;
		if (decoparts != null)
		{
			((BallPool)decoparts).Finish();
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
	}

	private void CreateParticle(GameObject particle, Vector3 pos)
	{
		GameObject gameObject = Object.Instantiate(particle);
		gameObject.SetParent(decoparts.transform);
		gameObject.transform.position = pos;
		Vector3 localPosition = gameObject.transform.localPosition;
		gameObject.transform.localPosition = new Vector3(localPosition.x, localPosition.y, -0.01f);
		gameObject.SetActive(true);
	}

	private void UpdateCharacterDivision(bool IsEnteringRoom)
	{
		if (IsEnteringRoom)
		{
			character.SetBack();
			if (objManager.TurnFlag)
			{
				character.SetRight();
			}
			else
			{
				character.SetLeft();
			}
		}
		else
		{
			character.SetFront();
			if (objManager.TurnFlag)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
		}
	}
}
