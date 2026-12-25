using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_SleighChair : CharacterState_DecopartsBase
{
	private Vector3 defaultPosition = Vector3.zero;

	private SleighChair.RoutineParam routineParam;

	public CharacterState_Decoparts_SleighChair(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_SleighChair)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		if (decoparts != null)
		{
			((SleighChair)decoparts).Finish(routineParam.useFlag);
			animeManager.SetActiveShadow(true);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		SetPosition(defaultPosition);
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		animeManager.SetActiveShadow(true);
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		routineParam = (SleighChair.RoutineParam)param_;
		SleighChair sleighChair = (SleighChair)decoparts;
		defaultPosition = GetPosition();
		Vector3 basePosition = sleighChair.transform.localPosition;
		Vector3 entryPosition = basePosition + routineParam.entryPoint;
		Vector3 thresholdPosition = basePosition + routineParam.thresholdPoint;
		Vector3 landingPosition = basePosition + routineParam.landingPoint;
		Vector3 stayPosition = basePosition + routineParam.stayPoint;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		SetPosition(thresholdPosition);
		SetLookDirection(stayPosition);
		animeManager.SetActiveShadow(false);
		PlayJumpMotionAsync(landingPosition, 7.2f, 0.1f);
		yield return null;
		animeManager.SetActiveShadow(true);
		playing = true;
		character.Direction = (decoparts.IsTurned() ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		animeManager.Play(CharaAnime.Sitdown);
		float sittingTime = 0.3f;
		for (float t = 0f; t < sittingTime; t += Time.deltaTime)
		{
			SetPosition(Vector3.Lerp(landingPosition, stayPosition, t / sittingTime));
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sit);
		WaitForSecondWithRequestingAbort(Random.Range(routineParam.minSitTime, routineParam.maxSitTime));
		yield return null;
		playing = false;
		SetLookDirection(entryPosition);
		SetPosition(landingPosition);
		animeManager.SetActiveShadow(false);
		PlayJumpMotionAsync(thresholdPosition, 7.2f, 0.1f);
		yield return null;
		SetPosition(entryPosition);
		animeManager.SetActiveShadow(true);
		switch (Random.Range(0, 4))
		{
		case 0:
			PlayAnimeAsync(CharaAnime.Glad);
			yield return null;
			break;
		case 1:
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
			break;
		case 2:
			PlayAnimeAsync(CharaAnime.Tumble);
			yield return null;
			PlayAnimeAsync(CharaAnime.Surprise);
			yield return null;
			break;
		}
	}

	private void UpdateCharacterDivision(bool IsEnteringRoom)
	{
		if (IsEnteringRoom)
		{
			character.SetBack();
			if (objManager.TurnFlag)
			{
				character.SetLeft();
			}
			else
			{
				character.SetRight();
			}
		}
		else
		{
			character.SetFront();
			if (objManager.TurnFlag)
			{
				character.SetRight();
			}
			else
			{
				character.SetLeft();
			}
		}
	}
}
