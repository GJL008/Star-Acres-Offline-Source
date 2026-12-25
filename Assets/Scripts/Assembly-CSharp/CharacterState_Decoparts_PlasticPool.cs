using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_PlasticPool : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	public CharacterState_Decoparts_PlasticPool(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_PlasticPool)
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
			((PlasticPool)decoparts).Finish();
		}
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		PlasticPool.RoutineParam routineParam = (PlasticPool.RoutineParam)param_;
		PlasticPool pool = (PlasticPool)decoparts;
		defaultPosition = GetPosition();
		Vector3 entryPosition = decoparts.transform.localPosition + routineParam.entryPoint;
		Vector3 jumpPosition = decoparts.transform.localPosition + routineParam.jumpPoint;
		Vector3 exitPosition = decoparts.transform.localPosition + routineParam.exitPoint;
		Vector3 ripplePosition = decoparts.transform.localPosition + routineParam.ripplePoint;
		Vector3 ripplePosition2 = decoparts.transform.localPosition + routineParam.ripplePoint1;
		GameObject rippleeffect = routineParam.ripple;
		Vector3 jumphigh = decoparts.transform.localPosition + routineParam.jumpPointHigh;
		int jumpCountMax = routineParam.jumpCountMax;
		int jumpCountMin = routineParam.jumpCountMin;
		int termCountMax = routineParam.termCountMax;
		int termCountMin = routineParam.termCountMin;
		playing = true;
		UpdateCharacterDivision(true);
		Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + jumpPosition) * 0.5f + Character.JumpVector * 2f, jumpPosition);
		SetDirection();
		character.SetFront();
		animeManager.Play(CharaAnime.Jump1);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		SetDirection();
		character.SetFront();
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
		GameObject ripple = Object.Instantiate(rippleeffect);
		GameObject ripple2 = Object.Instantiate(rippleeffect);
		ripple.SetParent(decoparts.transform);
		ripple2.SetParent(decoparts.transform);
		ripple.transform.position = ripplePosition;
		ripple2.transform.position = ripplePosition2;
		EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
		SetDirection();
		character.SetFront();
		SetPosition(jumpPosition);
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
						ripple = Object.Instantiate(rippleeffect);
						ripple2 = Object.Instantiate(rippleeffect);
						ripple.SetParent(decoparts.transform);
						ripple2.SetParent(decoparts.transform);
						ripple.transform.position = ripplePosition;
						ripple2.transform.position = ripplePosition2;
						EL_Singleton<SoundManager>.GetInstance().Play(SoundManager.SE.Ripple);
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
			float a2 = Mathf.Clamp01(t_a / time_a);
			SetPosition(bezier_a.GetPointAtTime(a2));
			t_a += Time.deltaTime;
			yield return null;
		}
		SetPosition(exitPosition);
		animeManager.Play(CharaAnime.Jump3);
		while (animeManager.IsPlaying())
		{
			yield return null;
		}
		yield return null;
		playing = false;
		if (decoparts != null)
		{
			((PlasticPool)decoparts).Finish();
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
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
