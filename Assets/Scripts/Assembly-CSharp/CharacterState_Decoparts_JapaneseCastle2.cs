using System;
using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_JapaneseCastle2 : CharacterState_DecopartsBase
{
	private JapaneseCastle2 m_Decoparts;

	private JapaneseCastle2.RoutineParam m_Param;

	private Vector3 m_EntryPos = Vector3.zero;

	public CharacterState_Decoparts_JapaneseCastle2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_JapaneseCastle2)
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
		m_Decoparts = (JapaneseCastle2)decoparts;
		m_Param = (JapaneseCastle2.RoutineParam)param_;
		m_EntryPos = m_Param.entryPoint;
		switch (m_Param.actionType)
		{
		case JapaneseCastle2.ActionType.ENTERING:
			RunAsyncAndBlockedResume(_StayMode());
			yield return null;
			break;
		case JapaneseCastle2.ActionType.RIDE:
			RunAsyncAndBlockedResume(_RideMode());
			yield return null;
			break;
		}
	}

	protected IEnumerator _FirstStayAnimation(float animTime)
	{
		JapaneseCastle2 decoHouse = (JapaneseCastle2)decoparts;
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
		JapaneseCastle2 decoHouse = (JapaneseCastle2)decoparts;
		float now = 0f;
		decoHouse.PlayAnimation();
		while (now < animTime)
		{
			now += Time.deltaTime;
			yield return null;
		}
		yield return new WaitForSeconds(UnityEngine.Random.Range(0.1f, 0.5f));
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
		Vector3[] thresholdPositions = m_Param.thresholdPoints;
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
		yield return null;
		Vector3[] array = thresholdPositions;
		foreach (Vector3 p in array)
		{
			GotoRunningLinerNoNormalize(p);
			yield return null;
		}
		GotoRunningLinerNoNormalize(stayPosition);
		yield return null;
		m_Decoparts.CloseDoor();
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
		int stayCount = UnityEngine.Random.Range(m_Param.minStayCount, m_Param.maxStayCount);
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
		yield return null;
		Array.Reverse(thresholdPositions);
		GotoRunningLinerNoNormalize(thresholdPositions);
		yield return null;
		GotoRunningLinerNoNormalize(entryPosition);
		yield return null;
		SetNormalizePosition();
		m_Decoparts.CloseDoor();
		yield return null;
		m_Decoparts.RequestLockAnimation(false);
		switch (UnityEngine.Random.Range(0, 4))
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
		Vector3[] landingPositions = m_Param.landingPoints;
		Vector3 sleepPosition = m_Param.sleepPoint;
		HideShadow();
		Vector3 beforePosition = entryPosition;
		Vector3[] array = landingPositions;
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 landingPosition = array[i];
			Bezier2 bezier = new Bezier2(beforePosition, (beforePosition + landingPosition) * 0.5f + Character.JumpVector * 2f, landingPosition);
			character.Direction = (Character.DIRECTION)(((beforePosition.x < landingPosition.x) ? 1 : 0) | ((beforePosition.y < landingPosition.y) ? 2 : 0));
			PlayAnimeAsync(CharaAnime.Jump1);
			yield return null;
			character.Direction = (Character.DIRECTION)(((beforePosition.x < landingPosition.x) ? 1 : 0) | ((beforePosition.y < landingPosition.y) ? 2 : 0));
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
			beforePosition = landingPosition;
		}
		SetLookDirection(sleepPosition);
		GotoWalkLinerNoNormalize(sleepPosition);
		yield return null;
		SetDirection(true);
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Sleeping);
		float t2 = 0f;
		float limit2 = UnityEngine.Random.Range(m_Param.minSleepSec, m_Param.maxSleepSec);
		while (t2 < limit2 && !RequestingAbort())
		{
			t2 += Time.deltaTime;
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
		Vector3 landingPosition2 = landingPositions[landingPositions.Length - 1];
		SetLookDirection(landingPosition2);
		GotoWalkLinerNoNormalize(landingPosition2);
		yield return null;
		Bezier2 bezier2 = new Bezier2(landingPosition2, (landingPosition2 + entryPosition) * 0.5f + Character.JumpVector * 2f, entryPosition);
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < landingPosition2.x)) ? 1 : 0) | ((!(entryPosition.y < landingPosition2.y)) ? 2 : 0));
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((!(entryPosition.x < landingPosition2.x)) ? 1 : 0) | ((!(entryPosition.y < landingPosition2.y)) ? 2 : 0));
		PlayLoop(CharaAnime.FastTurn);
		float limit3 = animeManager.GetAnimeLength(CharaAnime.FastTurn) * 4f;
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
