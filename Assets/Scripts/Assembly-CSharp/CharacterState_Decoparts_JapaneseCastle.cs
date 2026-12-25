using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_JapaneseCastle : CharacterState_DecopartsBase
{
	private JapaneseCastle m_Decoparts;

	private JapaneseCastle.RoutineParam m_Param;

	private Vector3 m_EntryPos = Vector3.zero;

	public CharacterState_Decoparts_JapaneseCastle(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_JapaneseCastle)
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
		m_Decoparts = (JapaneseCastle)decoparts;
		m_Param = (JapaneseCastle.RoutineParam)param_;
		m_EntryPos = m_Param.entryPoint;
		Vector3 thresholdPosition = decoparts.transform.localPosition + m_Param.thresholdPoint;
		Vector3 stayPosition = decoparts.transform.localPosition + m_Param.stayPoint;
		switch (m_Param.actionType)
		{
		case JapaneseCastle.ActionType.ENTERING:
			RunAsyncAndBlockedResume(_StayMode());
			yield return null;
			break;
		case JapaneseCastle.ActionType.RIDE:
			RunAsyncAndBlockedResume(_RideMode());
			yield return null;
			break;
		}
	}

	protected IEnumerator _FirstStayAnimation(float animTime)
	{
		JapaneseCastle decoHouse = (JapaneseCastle)decoparts;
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
		JapaneseCastle decoHouse = (JapaneseCastle)decoparts;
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
		RunAsyncAndBlockedResume(m_Decoparts.PlayOpenDoorAnimation());
		yield return null;
		GotoRunningLinerNoNormalize(thresholdPosition);
		yield return null;
		GotoRunningLinerNoNormalize(stayPosition);
		yield return null;
		RunAsyncAndBlockedResume(m_Decoparts.PlayCloseDoorAnimation());
		yield return null;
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
		RunAsyncAndBlockedResume(m_Decoparts.PlayOpenDoorAnimation());
		yield return null;
		GotoRunningLinerNoNormalize(thresholdPosition);
		yield return null;
		GotoRunningLinerNoNormalize(entryPosition);
		yield return null;
		SetNormalizePosition();
		RunAsyncAndBlockedResume(m_Decoparts.PlayCloseDoorAnimation());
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

	private IEnumerator _RideMode()
	{
		Vector3 entryPosition = m_Param.entryPoint;
		Vector3 landingPosition = m_Param.landingPoint;
		Vector3 sleepPosition = m_Param.sleepPoint;
		HideShadow();
		Bezier2 bezier = new Bezier2(entryPosition, (entryPosition + landingPosition) * 0.5f + Character.JumpVector * 2f, landingPosition);
		character.Direction = (Character.DIRECTION)(((entryPosition.x < landingPosition.x) ? 1 : 0) | ((entryPosition.y < landingPosition.y) ? 2 : 0));
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((entryPosition.x < landingPosition.x) ? 1 : 0) | ((entryPosition.y < landingPosition.y) ? 2 : 0));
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
		SetLookDirection(sleepPosition);
		GotoWalkLinerNoNormalize(sleepPosition);
		yield return null;
		SetDirection(true);
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sleeping);
		float t2 = 0f;
		float limit2 = Random.Range(m_Param.minSleepSec, m_Param.maxSleepSec);
		while (t2 < limit2 && !RequestingAbort())
		{
			t2 += Time.deltaTime;
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
		SetLookDirection(landingPosition);
		GotoWalkLinerNoNormalize(landingPosition);
		yield return null;
		Bezier2 bezier2 = new Bezier2(landingPosition, (landingPosition + entryPosition) * 0.5f + Character.JumpVector * 2f, entryPosition);
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < landingPosition.x)) ? 1 : 0) | ((!(entryPosition.y < landingPosition.y)) ? 2 : 0));
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < landingPosition.x)) ? 1 : 0) | ((!(entryPosition.y < landingPosition.y)) ? 2 : 0));
		animeManager.Play(CharaAnime.Jump2);
		float limit3 = animeManager.GetAnimeLength(CharaAnime.Jump2);
		float t3 = 0f;
		while (t3 < limit3)
		{
			SetPosition(bezier2.GetPointAtTime(t3 / limit3));
			t3 += Time.deltaTime;
			yield return null;
		}
		SetPosition(entryPosition);
		PlayAnimeAsync(CharaAnime.Jump3);
		yield return null;
		yield return null;
	}
}
