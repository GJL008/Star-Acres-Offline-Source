using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_HouseWithWindow2 : CharacterState_DecopartsBase
{
	private HouseWithWindow2 m_Decoparts;

	private HouseWithWindow2.RoutineParam m_Param;

	private Vector3 m_EntryPos = Vector3.zero;

	public CharacterState_Decoparts_HouseWithWindow2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_HouseWithWindow2)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish(m_Param.useMask);
		}
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		RestoreShadow();
		SetPosition(m_EntryPos);
		if (m_Decoparts != null)
		{
			m_Decoparts.transform.localScale = Vector3.one;
			m_Decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		m_Decoparts.ResetDoor();
		m_Decoparts.CloseWindow();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (HouseWithWindow2)decoparts;
		m_Param = (HouseWithWindow2.RoutineParam)param_;
		m_EntryPos = m_Param.entryPoint;
		switch (m_Param.actionType)
		{
		case HouseWithWindow2.ActionType.WINDOW:
			RunAsyncAndBlockedResume(_WindowMode());
			yield return null;
			break;
		case HouseWithWindow2.ActionType.ENTERING:
			RunAsyncAndBlockedResume(_StayMode());
			yield return null;
			break;
		case HouseWithWindow2.ActionType.RIDE:
			RunAsyncAndBlockedResume(_RideMode());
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

	private IEnumerator _WindowMode()
	{
		HouseWithWindow2.EnteringAndWindow param = m_Param.enteringAndWindowParams;
		List<Vector3> toDoorPositions = param.toDoorPoints;
		List<Vector3> thresholdPosition = param.thresholdPoints;
		Vector3 stayPosition = param.stayPoint;
		GotoRunningLinerNoNormalize(toDoorPositions.ToArray());
		yield return null;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating())
		{
			yield return null;
		}
		m_Decoparts.OpenDoor();
		GotoRunningLinerNoNormalize(thresholdPosition.ToArray());
		yield return null;
		GotoRunningLinerNoNormalize(stayPosition);
		yield return null;
		m_Decoparts.CloseDoor();
		m_Decoparts.RequestLockAnimation(false);
		playing = true;
		m_Decoparts.SetLight(true);
		m_Decoparts.SetSmog(true);
		animeManager.Play(CharaAnime.Sit);
		Vector3 sitDownPosition = character.transform.localPosition;
		sitDownPosition += Vector3.forward * 0.1f;
		SetPosition(sitDownPosition);
		UpdateCharacterDivision(false);
		if (param.isLieProne)
		{
			PlayLoop(CharaAnime.LieProne);
			yield return null;
			yield return new WaitForSeconds(2f);
			SetPosition(param.windowFromPoint);
			yield return null;
			m_Decoparts.OpenWindow();
			yield return null;
			PlayAnimeAndMoveAsync(CharaAnime.LieProne, param.windowThresholdPoint, 0.2f);
			yield return null;
			PlayAnimeAndMoveAsync(CharaAnime.LieProne, param.windowToPoint, 0.2f);
			yield return null;
			PlayLoop(CharaAnime.Lay);
			yield return null;
			WaitForSecondWithRequestingAbort(Random.Range(param.minViewSec, param.maxViewSec));
			yield return null;
			PlayLoop(CharaAnime.LieProne);
			yield return null;
			PlayAnimeAndMoveAsync(CharaAnime.LieProne, param.windowThresholdPoint, 0.2f);
			yield return null;
			PlayAnimeAndMoveAsync(CharaAnime.LieProne, param.windowFromPoint, 0.2f);
			yield return null;
			m_Decoparts.CloseWindow();
			yield return null;
			SetPosition(param.stayPoint);
			yield return null;
			yield return new WaitForSeconds(2f);
			yield return null;
		}
		else
		{
			SetLookDirection(param.windowToPoint);
			PlayLoop(CharaAnime.Wait);
			yield return null;
			yield return new WaitForSeconds(2f);
			SetPosition(param.windowToPoint);
			yield return null;
			m_Decoparts.OpenWindow();
			yield return null;
			WaitForSecondWithRequestingAbort(Random.Range(param.minViewSec, param.maxViewSec));
			yield return null;
			m_Decoparts.CloseWindow();
			yield return null;
			SetPosition(param.stayPoint);
			yield return null;
			yield return new WaitForSeconds(2f);
			yield return null;
		}
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating() || !m_Decoparts.CanExitRoom())
		{
			yield return null;
		}
		playing = false;
		m_Decoparts.SetLight(false);
		m_Decoparts.SetSmog(false);
		m_Decoparts.OpenDoor();
		GotoRunningLinerNoNormalize(thresholdPosition.ToArray());
		yield return null;
		toDoorPositions.Reverse();
		GotoRunningLinerNoNormalize(toDoorPositions.ToArray());
		yield return null;
		GotoRunningLinerNoNormalize(m_EntryPos);
		yield return null;
		SetNormalizePosition();
		m_Decoparts.CloseDoor();
		m_Decoparts.RequestLockAnimation(false);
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
		yield return null;
	}

	private IEnumerator _StayMode()
	{
		HouseWithWindow2.Entering param = m_Param.enteringParams;
		List<Vector3> toDoorPositions = param.toDoorPoints;
		List<Vector3> thresholdPositions = param.thresholdPoints;
		Vector3 stayPosition = param.stayPoint;
		GotoRunningLinerNoNormalize(toDoorPositions.ToArray());
		yield return null;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating())
		{
			yield return null;
		}
		m_Decoparts.OpenDoor();
		GotoRunningLinerNoNormalize(thresholdPositions.ToArray());
		yield return null;
		GotoRunningLinerNoNormalize(stayPosition);
		yield return null;
		m_Decoparts.CloseDoor();
		m_Decoparts.RequestLockAnimation(false);
		playing = true;
		m_Decoparts.SetLight(true);
		m_Decoparts.SetSmog(true);
		animeManager.Play(CharaAnime.Sit);
		Vector3 sitDownPosition = character.transform.localPosition;
		sitDownPosition += Vector3.forward * 0.1f;
		SetPosition(sitDownPosition);
		UpdateCharacterDivision(false);
		WaitForSecondWithRequestingAbort(Random.Range(param.minStaySec, param.maxStaySec));
		yield return null;
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating() || !m_Decoparts.CanExitRoom())
		{
			yield return null;
		}
		playing = false;
		m_Decoparts.SetLight(false);
		m_Decoparts.SetSmog(false);
		m_Decoparts.OpenDoor();
		GotoRunningLinerNoNormalize(thresholdPositions.ToArray());
		yield return null;
		toDoorPositions.Reverse();
		GotoRunningLinerNoNormalize(toDoorPositions.ToArray());
		yield return null;
		GotoRunningLinerNoNormalize(m_EntryPos);
		yield return null;
		SetNormalizePosition();
		m_Decoparts.CloseDoor();
		m_Decoparts.RequestLockAnimation(false);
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

	private IEnumerator _RideMode()
	{
		HouseWithWindow2.Riding param = m_Param.ridingParams;
		Vector3 entryPosition = m_Param.entryPoint;
		Vector3[] landingPositions = param.landingPoints;
		Vector3 sleepPosition = param.sleepPoint;
		HideShadow();
		for (int index = 0; index < landingPositions.Length; index++)
		{
			Vector3 landingPosition = landingPositions[index];
			Vector3 basePosition = GetPosition();
			Bezier2 bezier = new Bezier2(basePosition, (basePosition + landingPosition) * 0.5f + Character.JumpVector * 2f, landingPosition);
			character.Direction = (Character.DIRECTION)(((basePosition.x < landingPosition.x) ? 1 : 0) | ((basePosition.y < landingPosition.y) ? 2 : 0));
			PlayAnimeAsync(CharaAnime.Jump1);
			yield return null;
			character.Direction = (Character.DIRECTION)(((basePosition.x < landingPosition.x) ? 1 : 0) | ((basePosition.y < landingPosition.y) ? 2 : 0));
			animeManager.Play(CharaAnime.Jump2);
			float limit = animeManager.GetAnimeLength(CharaAnime.Jump2);
			float t = 0f;
			while (t < limit)
			{
				SetPosition(bezier.GetPointAtTime(t / limit));
				t += Time.deltaTime;
				yield return null;
			}
			SetPosition(bezier.GetPointAtTime(1f));
			animeManager.PlayLoop(CharaAnime.HalfSitting);
			yield return null;
			yield return new WaitForSeconds(0.2f);
		}
		SetLookDirection(sleepPosition);
		GotoWalkLinerNoNormalize(sleepPosition);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Crouch);
		WaitForSecondWithRequestingAbort(Random.Range(param.minSleepSec, param.maxSleepSec));
		yield return null;
		SetLookDirection(landingPositions[landingPositions.Length - 1]);
		GotoWalkLinerNoNormalize(landingPositions[landingPositions.Length - 1]);
		yield return null;
		Vector3 landingPosition2 = landingPositions[landingPositions.Length - 1];
		Bezier2 bezier2 = new Bezier2(landingPosition2, (landingPosition2 + entryPosition) * 0.5f + Character.JumpVector * 2f, entryPosition);
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < landingPosition2.x)) ? 1 : 0) | ((!(entryPosition.y < landingPosition2.y)) ? 2 : 0));
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < landingPosition2.x)) ? 1 : 0) | ((!(entryPosition.y < landingPosition2.y)) ? 2 : 0));
		animeManager.Play(CharaAnime.Jump2);
		float limit2 = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t2 = 0f;
		while (t2 < limit2)
		{
			SetPosition(bezier2.GetPointAtTime(t2 / limit2));
			t2 += Time.deltaTime;
			yield return null;
		}
		SetPosition(entryPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
		yield return null;
	}
}
