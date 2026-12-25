using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_TallHouse : CharacterState_DecopartsBase
{
	private TallHouse m_Decoparts;

	private TallHouse.RoutineParam m_Param;

	private Vector3 m_EntryPos = Vector3.zero;

	public CharacterState_Decoparts_TallHouse(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_TallHouse)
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
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (TallHouse)decoparts;
		m_Param = (TallHouse.RoutineParam)param_;
		m_EntryPos = m_Param.entryPoint;
		switch (m_Param.actionType)
		{
		case TallHouse.ActionType.ENTERING:
			RunAsyncAndBlockedResume(_StayMode());
			yield return null;
			break;
		case TallHouse.ActionType.RIDE:
			RunAsyncAndBlockedResume(_RideMode());
			yield return null;
			break;
		}
	}

	protected IEnumerator _FirstStayAnimation(float animTime)
	{
		TallHouse decoHouse = (TallHouse)decoparts;
		float now = 0f;
		decoHouse.PlayTapAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
		yield return new WaitForSeconds(1f);
	}

	protected IEnumerator _StayAnimation(float animTime)
	{
		TallHouse decoHouse = (TallHouse)decoparts;
		float now = 0f;
		decoHouse.PlayAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
		yield return new WaitForSeconds(Random.Range(0.1f, 0.5f));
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

	private IEnumerator _StayMode()
	{
		Vector3 entryPosition = m_Param.entryPoint;
		Vector3 thresholdPosition = m_Param.thresholdPoint;
		Vector3 stayPosition = m_Param.stayPoint;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating())
		{
			yield return null;
		}
		m_Decoparts.OpenDoor();
		GotoRunningLinerNoNormalize(thresholdPosition);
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
		RunAsyncAndBlockedResume(_FirstStayAnimation(m_Param.stayAnimTime));
		yield return null;
		int stayCount = Random.Range(m_Param.minStayCount, m_Param.maxStayCount);
		while (stayCount > 0 && !RequestingAbort())
		{
			RunAsyncAndBlockedResume(_StayAnimation(m_Param.stayAnimTime));
			yield return null;
			stayCount--;
		}
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating() || !m_Decoparts.CanExitRoom())
		{
			yield return null;
		}
		Vector3 sitUpPosition = character.transform.localPosition;
		sitUpPosition += Vector3.back * 0.1f;
		SetPosition(sitUpPosition);
		playing = false;
		m_Decoparts.SetLight(false);
		m_Decoparts.SetSmog(false);
		m_Decoparts.OpenDoor();
		GotoRunningLinerNoNormalize(thresholdPosition);
		yield return null;
		GotoRunningLinerNoNormalize(entryPosition);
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
		Vector3 entryPosition = m_Param.entryPoint;
		Vector3 landingPosition = m_Param.landingPoint;
		Vector3 sleepPosition = m_Param.sleepPoint;
		Vector3 sitPosition = m_Param.sitPoint;
		Vector3 middlePosition = Vector3.Lerp(landingPosition, sitPosition, m_Param.sitStartTiming);
		HideShadow();
		SetLookDirection(landingPosition);
		PlayJumpMotionAsync(landingPosition);
		yield return null;
		SetLookDirection(sleepPosition);
		GotoWalkLinerNoNormalize(sleepPosition);
		yield return null;
		switch (Random.Range(0, 2))
		{
		case 0:
		{
			SetDirection(true);
			PlayAnimeAsync(CharaAnime.SleepBegin);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Sleeping);
			float t = 0f;
			float limit = Random.Range(m_Param.minSleepSec, m_Param.maxSleepSec);
			while (t < limit && !RequestingAbort())
			{
				t += Time.deltaTime;
				yield return null;
			}
			PlayAnimeAsync(CharaAnime.SleepEnd);
			yield return null;
			break;
		}
		case 1:
		{
			if (landingPosition.y < sleepPosition.y)
			{
				SetDirection(true);
			}
			else
			{
				SetDirection();
			}
			animeManager.Play(CharaAnime.Sitdown);
			float t = 0f;
			float time = m_Param.sitTime;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(middlePosition, sitPosition, t / time));
				yield return null;
			}
			animeManager.PlayLoop(CharaAnime.Sit);
			WaitForSecondWithRequestingAbort(Random.Range(m_Param.minSleepSec, m_Param.maxSleepSec));
			yield return null;
			animeManager.Play(CharaAnime.Situp);
			t = 0f;
			time = m_Param.sitTime;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(sitPosition, middlePosition, t / time));
				yield return null;
			}
			SetPosition(middlePosition);
			break;
		}
		}
		SetLookDirection(landingPosition);
		GotoWalkLinerNoNormalize(landingPosition);
		yield return null;
		SetLookDirection(entryPosition);
		PlayJumpMotionAsync(entryPosition);
		yield return null;
		yield return null;
	}
}
