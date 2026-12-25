using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_RainShelterBus : CharacterState_DecopartsBase
{
	private RainShelterBus m_Decoparts;

	private RainShelterBus.RoutineParam m_Param;

	private Vector3 m_EntryPos = Vector3.zero;

	public CharacterState_Decoparts_RainShelterBus(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_RainShelterBus)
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
		m_Decoparts = (RainShelterBus)decoparts;
		m_Param = (RainShelterBus.RoutineParam)param_;
		m_EntryPos = m_Param.entryPoint;
		m_Decoparts.PlayRainDropAnimation();
		yield return null;
		switch (m_Param.actionType)
		{
		case RainShelterBus.ActionType.SIT:
			RunAsyncAndBlockedResume(_SitMode());
			yield return null;
			break;
		case RainShelterBus.ActionType.ENTERING:
			RunAsyncAndBlockedResume(_StayMode());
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

	private IEnumerator _SitMode()
	{
		RainShelterBus.Sitting param = m_Param.sittingParams;
		Vector3 fromPosition = m_Param.entryPoint;
		Vector3 middlePosition = param.thresholdPoint;
		Vector3 toPosition = param.sitPoint;
		Vector3 standPosition = param.standPoint;
		if (Random.value < param.standRate)
		{
			KeepGotoNoNormalize(standPosition);
			yield return null;
			Character.DIRECTION standDirection = (Character.DIRECTION)(((!(fromPosition.x < standPosition.x)) ? 1 : 0) | 0);
			character.Direction = standDirection;
			PlayAnimeAsync(CharaAnime.SurpriseMute);
			yield return null;
			animeManager.PlayLoop(CharaAnime.Wait);
			yield return null;
			WaitForSecondWithRequestingAbort(Random.Range(10f, 20f));
			yield return null;
		}
		else
		{
			KeepGotoNoNormalize(middlePosition);
			yield return null;
			Character.DIRECTION sitDirection = (Character.DIRECTION)(((!(fromPosition.x < toPosition.x)) ? 1 : 0) | 0);
			character.Direction = sitDirection;
			animeManager.Play(CharaAnime.Sitdown);
			float t = 0f;
			float time = param.sitStartTiming;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(middlePosition, toPosition, t / time));
				yield return null;
			}
			animeManager.PlayLoop(CharaAnime.Sit);
			SetPosition(toPosition);
			WaitForSecondWithRequestingAbort(Random.Range(10f, 20f));
			yield return null;
			SetLookDirectionLR(fromPosition);
			animeManager.Play(CharaAnime.Situp);
			t = 0f;
			time = param.sitStartTiming;
			while (t < time)
			{
				t += Time.deltaTime;
				SetPosition(Vector3.Lerp(toPosition, middlePosition, t / time));
				yield return null;
			}
			SetPosition(middlePosition);
		}
		GotoWalkLinerNoNormalize(fromPosition);
		yield return null;
	}

	private IEnumerator _StayMode()
	{
		RainShelterBus.Entering param = m_Param.enteringParams;
		Vector3 thresholdPosition = param.thresholdPoint;
		Vector3 stayPosition = param.stayPoint;
		Vector3 teaPosition = param.sitPoint;
		Vector3 middlePosition = Vector3.Lerp(stayPosition, teaPosition, 0.8f);
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating())
		{
			yield return null;
		}
		m_Decoparts.OpenDoor();
		yield return null;
		GotoRunningLinerNoNormalize(thresholdPosition);
		yield return null;
		GotoRunningLinerNoNormalize(stayPosition);
		yield return null;
		m_Decoparts.CloseDoor();
		yield return null;
		m_Decoparts.RequestLockAnimation(false);
		playing = true;
		m_Decoparts.SetLight(true);
		m_Decoparts.SetSmog(true);
		m_Decoparts.OpenWindow();
		character.Direction = ((!(stayPosition.x < teaPosition.x)) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		GotoWalkLinerNoNormalize(middlePosition);
		yield return null;
		SetDirection();
		animeManager.Play(CharaAnime.Sitdown);
		float t = 0f;
		float time = param.sitTime;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(middlePosition, teaPosition, t / time));
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sit);
		WaitForSecondWithRequestingAbort(Random.Range(param.minStaySec, param.maxStaySec));
		yield return null;
		animeManager.Play(CharaAnime.Situp);
		t = 0f;
		time = param.sitTime;
		while (t < time)
		{
			t += Time.deltaTime;
			SetPosition(Vector3.Lerp(teaPosition, middlePosition, t / time));
			yield return null;
		}
		SetPosition(middlePosition);
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating() || !m_Decoparts.CanExitRoom())
		{
			yield return null;
		}
		character.Direction = ((stayPosition.x < teaPosition.x) ? Character.DIRECTION.Right : Character.DIRECTION.Left);
		GotoWalkLinerNoNormalize(stayPosition);
		yield return null;
		m_Decoparts.CloseWindow();
		playing = false;
		m_Decoparts.SetLight(false);
		m_Decoparts.SetSmog(false);
		m_Decoparts.OpenDoor();
		yield return null;
		GotoRunningLinerNoNormalize(thresholdPosition);
		yield return null;
		GotoRunningLinerNoNormalize(m_EntryPos);
		yield return null;
		SetNormalizePosition();
		m_Decoparts.CloseDoor();
		yield return null;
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
}
