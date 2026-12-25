using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_CinderellaBed : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	public CharacterState_Decoparts_CinderellaBed(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_CinderellaBed)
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
			((CinderellaBed)decoparts).Finish();
		}
		RestoreShadow();
		((CinderellaBed)decoparts).CloseDoor();
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		CinderellaBed.RoutineParam routineParam = (CinderellaBed.RoutineParam)param_;
		CinderellaBed bed = (CinderellaBed)decoparts;
		defaultPosition = GetPosition();
		Vector3 basePosition = decoparts.transform.localPosition;
		Vector3 entryPosition = basePosition + routineParam.entryPoint;
		Vector3 jumpPosition = basePosition + routineParam.jumpPoint;
		Vector3 exitPosition = basePosition + routineParam.exitPoint;
		Vector3 jumphigh = basePosition + routineParam.jumpPointHigh;
		playing = true;
		UpdateCharacterDivision(true);
		bed.OpenDoor();
		if (routineParam.actionType == CinderellaBed.ActionType.Sleep)
		{
			int jumpCountMax = routineParam.jumpCountMax;
			int jumpCountMin = routineParam.jumpCountMin;
			int termCountMax = routineParam.termCountMax;
			int termCountMin = routineParam.termCountMin;
			Vector3 sleepPosition = basePosition + routineParam.sleepPoint;
			SetDirection(true);
			character.SetBack();
			PlayJumpMotionAsync(jumpPosition, 7.2f, 1.2f);
			yield return null;
			playing = true;
			SetDirection(true);
			SetPosition(sleepPosition);
			PlayAnimeAsync(CharaAnime.SleepChairBegin);
			yield return null;
			PlaySleepingAnimeWithRequestingAbort(Random.Range(routineParam.minPlayTime, routineParam.maxPlayTime));
			yield return null;
			PlayAnimeAsync(CharaAnime.SleepChairEnd);
			yield return null;
			SetDirection();
			playing = false;
			yield return null;
			character.SetFront();
		}
		else if (routineParam.actionType == CinderellaBed.ActionType.Dive)
		{
			Vector3 fromPosition = basePosition + routineParam.entryPoint;
			Vector3 toPosition = basePosition + routineParam.actionPoint;
			Vector3 middlePosition = Vector3.Lerp(fromPosition, toPosition, routineParam.actionStartTiming);
			SetLookDirection(toPosition);
			character.SetBack();
			Bezier2 bezier = new Bezier2(middlePosition, (toPosition + middlePosition) * 0.5f + Character.JumpVector * routineParam.diveJumpHeight, toPosition);
			PlayAnimeAsync(CharaAnime.Jump1);
			animeManager.SetActiveShadow(false);
			yield return null;
			animeManager.Play(CharaAnime.Jump2);
			float t = 0f;
			float time = routineParam.actionTime;
			bool switchAnime = false;
			while (t < time)
			{
				t += Time.deltaTime;
				float a = Mathf.Clamp01(t / time);
				if (!switchAnime && a > routineParam.action2StartTiming)
				{
					animeManager.Play(CharaAnime.Dive);
					switchAnime = true;
				}
				SetPosition(bezier.GetPointAtTime(a));
				yield return null;
			}
			((CinderellaBed)decoparts).PlaySE();
			((CinderellaBed)decoparts).EmmitDustParticle(routineParam.index);
			middlePosition = fromPosition + routineParam.diveLandingOffset;
			SetPosition(toPosition);
			WaitForSecondWithRequestingAbort(Random.Range(routineParam.minPlayTime, routineParam.maxPlayTime));
			yield return null;
			SetLookDirectionLR(fromPosition);
			animeManager.Play(CharaAnime.Tumble2);
			yield return null;
			character.SetFront();
		}
		PlayJumpMotionAsync(exitPosition, 7.2f, 1.2f);
		yield return null;
		animeManager.SetActiveShadow(true);
		playing = false;
		if (decoparts != null)
		{
			((CinderellaBed)decoparts).Finish(routineParam.index);
		}
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
		bed.CloseDoor();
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
