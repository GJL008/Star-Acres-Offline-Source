using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_WeddingPlace : CharacterState_DecopartsBase
{
	private WeddingPlace m_Decoparts;

	private WeddingPlace.RoutineParam m_Param;

	public bool m_HasArrivedStartPoint;

	public bool m_HasArrivedTurnPoint;

	public bool m_HasArrivedMainPoint;

	public bool m_HasReadyToPlayBGM;

	public bool m_HasFinishBGM;

	public bool m_HasArrivedExitPoint;

	public bool m_HasSitDown;

	public CharacterState_Decoparts_WeddingPlace(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_WeddingPlace)
	{
	}

	public override void OnFinished()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		if (m_Decoparts != null)
		{
			UnregistRoleType();
			m_Decoparts.Finish(m_Param.useMask);
			if (m_Param.roleType == WeddingPlace.RoleType.GROOM)
			{
				m_Decoparts.RequestStopBGM();
			}
		}
		base.OnFinished();
	}

	protected override IEnumerator OnDecopartsMoving()
	{
		animeManager.SetActiveShadow(true);
		RestoreShadow();
		if (m_Decoparts != null)
		{
			UnregistRoleType();
			m_Decoparts.Finish(m_Param.useMask);
		}
		return base.OnDecopartsMoving();
	}

	private void UnregistRoleType()
	{
		switch (m_Param.roleType)
		{
		case WeddingPlace.RoleType.GROOM:
			m_Decoparts.m_GroomChara = null;
			break;
		case WeddingPlace.RoleType.BRIDE:
			m_Decoparts.m_BrideChara = null;
			break;
		case WeddingPlace.RoleType.PRIEST:
			m_Decoparts.m_PriestChara = null;
			break;
		case WeddingPlace.RoleType.GUEST:
			m_Decoparts.m_GuestCharas.Remove(this);
			break;
		}
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (WeddingPlace)decoparts;
		m_Param = (WeddingPlace.RoutineParam)param_;
		switch (m_Param.roleType)
		{
		case WeddingPlace.RoleType.GROOM:
			RunAsyncAndBlockedResume(_GroomMainRoutine());
			yield return null;
			break;
		case WeddingPlace.RoleType.BRIDE:
			RunAsyncAndBlockedResume(_BrideMainRoutine());
			yield return null;
			break;
		case WeddingPlace.RoleType.PRIEST:
			RunAsyncAndBlockedResume(_PRIEST());
			yield return null;
			break;
		case WeddingPlace.RoleType.GUEST:
			RunAsyncAndBlockedResume(_GUEST());
			yield return null;
			break;
		}
		yield return null;
	}

	private IEnumerator _GroomMainRoutine()
	{
		WeddingPlace.Groom groom = m_Decoparts.m_GroomParam;
		m_Decoparts.m_GroomChara = this;
		GotoRunningLinerNoNormalize(TransPoint(groom.startPoint));
		yield return null;
		m_HasArrivedStartPoint = true;
		bool isCancel = false;
		float time = 0f;
		float oneSecAction = 0f;
		animeManager.PlayLoop(CharaAnime.Wait);
		while (m_Decoparts.m_State == WeddingPlace.State.GO_TO_STARTPOINT)
		{
			time += Time.deltaTime;
			oneSecAction += Time.deltaTime;
			if (1f < oneSecAction)
			{
				oneSecAction = 0f;
				if (m_Decoparts.m_BrideChara == null || m_Decoparts.m_PriestChara == null || m_Decoparts.m_GuestCharas.Count < 12)
				{
					CatController.GotoFreeCatToDecoparts(objManager, false, 10);
				}
				Character.DIRECTION beforeDirection = character.Direction;
				character.SetLeftOrRight(Random.Range(0, 2) == 0);
				character.SetFrontOrBack(Random.Range(0, 2) == 0);
				if (character.Direction != beforeDirection)
				{
					animeManager.UpdateImage();
				}
			}
			if (m_Decoparts.m_WaitSitDownTime < time)
			{
				isCancel = true;
				break;
			}
			yield return null;
		}
		if (isCancel)
		{
			SetLookDirection(TransPoint(groom.endPoint));
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
			yield return null;
			GotoRunningLinerNoNormalize(TransPoint(groom.endPoint));
			yield return null;
			yield break;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.WAIT_SITDOWN)
		{
			yield return null;
		}
		GotoWalkLinerNoNormalize(TransPoint(groom.turnPoint));
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		m_HasArrivedTurnPoint = true;
		while (m_Decoparts.m_State == WeddingPlace.State.TO_TURN_POINT_GROOM_BRIDE)
		{
			yield return null;
		}
		m_Decoparts.RequestPlayBGM();
		GotoWalkLinerNoNormalize(TransPoint(groom.mainPoint), null, 1.5f);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		m_HasArrivedMainPoint = true;
		while (m_Decoparts.m_State == WeddingPlace.State.ENTERING_GROOM_BRIDE)
		{
			yield return null;
		}
		yield return new WaitForSeconds(m_Decoparts.m_BGMTime);
		m_HasReadyToPlayBGM = true;
		while (m_Decoparts.m_State == WeddingPlace.State.READY_BGM)
		{
			yield return null;
		}
		SetLookDirection(m_Decoparts.m_BrideChara.character.transform.localPosition);
		yield return new WaitForSeconds(1f);
		m_HasFinishBGM = true;
		while (m_Decoparts.m_State == WeddingPlace.State.PLAYING_BGM)
		{
			yield return null;
		}
		m_Decoparts.RequestStopBGM();
		SetLookDirection(TransPoint(m_Decoparts.m_LookTargetBackDownPoint));
		yield return null;
		WaitForSecondWithRequestingAbort(2f);
		yield return null;
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		animeManager.PlayLoop(CharaAnime.SigPose);
		m_Decoparts.RequestHeartAnimation();
		WaitForSecondWithRequestingAbort(2f);
		yield return null;
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		yield return new WaitForSeconds(3f);
		GotoRunningLinerNoNormalize(TransPoint(groom.endPoint));
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		m_HasArrivedExitPoint = true;
		yield return new WaitForSeconds(1f);
	}

	private IEnumerator _BrideMainRoutine()
	{
		WeddingPlace.Bride bride = m_Decoparts.m_BrideParam;
		m_Decoparts.m_BrideChara = this;
		GotoRunningLinerNoNormalize(TransPoint(bride.startPoint));
		yield return null;
		m_HasArrivedStartPoint = true;
		bool isCancel = false;
		float time = 0f;
		float oneSecAction = 0f;
		animeManager.PlayLoop(CharaAnime.Wait);
		SetLookDirection(TransPoint(m_Decoparts.m_LookTargetFrontDownPoint));
		while (m_Decoparts.m_State == WeddingPlace.State.GO_TO_STARTPOINT)
		{
			time += Time.deltaTime;
			oneSecAction += Time.deltaTime;
			if (1f < oneSecAction)
			{
				oneSecAction = 0f;
				if (m_Decoparts.m_GroomChara == null || m_Decoparts.m_PriestChara == null || m_Decoparts.m_GuestCharas.Count < 12)
				{
					CatController.GotoFreeCatToDecoparts(objManager, false, 10);
				}
			}
			if (m_Decoparts.m_WaitSitDownTime < time)
			{
				isCancel = true;
				break;
			}
			yield return null;
		}
		if (isCancel)
		{
			SetLookDirection(TransPoint(bride.endPoint));
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
			yield return null;
			GotoRunningLinerNoNormalize(TransPoint(bride.endPoint));
			yield return null;
			yield break;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.WAIT_SITDOWN)
		{
			yield return null;
		}
		GotoWalkLinerNoNormalize(TransPoint(bride.turnPoint));
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		m_HasArrivedTurnPoint = true;
		while (m_Decoparts.m_State == WeddingPlace.State.TO_TURN_POINT_GROOM_BRIDE)
		{
			yield return null;
		}
		GotoWalkLinerNoNormalize(TransPoint(bride.mainPoint), null, 1.5f);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		m_HasArrivedMainPoint = true;
		while (m_Decoparts.m_State == WeddingPlace.State.ENTERING_GROOM_BRIDE)
		{
			yield return null;
		}
		yield return new WaitForSeconds(m_Decoparts.m_BGMTime);
		m_HasReadyToPlayBGM = true;
		while (m_Decoparts.m_State == WeddingPlace.State.READY_BGM)
		{
			yield return null;
		}
		SetLookDirection(m_Decoparts.m_GroomChara.character.transform.localPosition);
		yield return new WaitForSeconds(1f);
		PlayAnimeAsync(CharaAnime.BrideBow);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		yield return new WaitForSeconds(3f);
		m_HasFinishBGM = true;
		while (m_Decoparts.m_State == WeddingPlace.State.PLAYING_BGM)
		{
			yield return null;
		}
		SetLookDirection(TransPoint(m_Decoparts.m_LookTargetBackDownPoint));
		yield return null;
		WaitForSecondWithRequestingAbort(2f);
		yield return null;
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		animeManager.PlayLoop(CharaAnime.SigPose);
		WaitForSecondWithRequestingAbort(2f);
		yield return null;
		PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		yield return new WaitForSeconds(3f);
		GotoRunningLinerNoNormalize(TransPoint(bride.endPoint));
		yield return null;
		animeManager.PlayLoop(CharaAnime.Wait);
		m_HasArrivedExitPoint = true;
		yield return new WaitForSeconds(1f);
	}

	private IEnumerator _PRIEST()
	{
		WeddingPlace.Priest priest = m_Decoparts.m_PriestParam;
		m_Decoparts.m_PriestChara = this;
		GotoRunningLinerNoNormalize(TransPoint(priest.startPoint));
		yield return null;
		foreach (Vector3 p in priest.thresholdPoints)
		{
			GotoRunningLinerNoNormalize(TransPoint(p));
			yield return null;
		}
		GotoRunningLinerNoNormalize(TransPoint(priest.mainPoint));
		yield return null;
		character.PlayLoopAnime(CharaAnime.Wait);
		m_HasArrivedStartPoint = true;
		m_HasReadyToPlayBGM = true;
		m_HasFinishBGM = true;
		while (m_Decoparts.m_State == WeddingPlace.State.GO_TO_STARTPOINT)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.WAIT_SITDOWN)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.TO_TURN_POINT_GROOM_BRIDE)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.ENTERING_GROOM_BRIDE)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.READY_BGM)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.PLAYING_BGM)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.OUT_GROOM_BRIDE)
		{
			yield return null;
		}
		GotoWalkLinerNoNormalize(TransPoint(priest.endPoint));
		yield return null;
	}

	private IEnumerator _GUEST()
	{
		WeddingPlace.Guest guest = m_Decoparts.m_GuestParam;
		m_Decoparts.m_GuestCharas.Add(this);
		int index = m_Param.guestIndex;
		int seatNumber = ((!m_Param.isRight) ? (m_Param.guestIndex - 6) : m_Param.guestIndex);
		int seatLine = seatNumber / 2;
		if (m_Param.isRight)
		{
			GotoRunningLinerNoNormalize(TransPoint(guest.startPointRight));
			yield return null;
			GotoRunningLinerNoNormalize(TransPoint(guest.turnPointsRight[seatLine]));
			yield return null;
			GotoRunningLinerNoNormalize(TransPoint(guest.seatFrontRight[seatNumber]));
			yield return null;
		}
		else
		{
			GotoRunningLinerNoNormalize(TransPoint(guest.startPointLeft));
			yield return null;
			GotoRunningLinerNoNormalize(TransPoint(guest.turnPointsLeft[seatLine]));
			yield return null;
			GotoRunningLinerNoNormalize(TransPoint(guest.seatFrontLeft[seatNumber]));
			yield return null;
		}
		character.SetBack();
		SetLookDirectionLR(TransPoint(m_Decoparts.m_LookTargetFrontUpPoint));
		animeManager.Play(CharaAnime.Sitdown2);
		float actionTime = animeManager.GetAnimeLength(CharaAnime.Sitdown2);
		float time = 0f;
		Vector3 fromPosition = GetPosition();
		Vector3 toPosition = TransPoint(m_Decoparts.m_SitPoints[index]);
		while (time < actionTime)
		{
			time += Time.deltaTime;
			SetPosition(Vector3.Lerp(fromPosition, toPosition, time / actionTime));
			yield return null;
		}
		animeManager.PlayLoop(CharaAnime.Sit2);
		m_HasSitDown = true;
		yield return null;
		while (m_Decoparts.m_State == WeddingPlace.State.GO_TO_STARTPOINT)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.WAIT_SITDOWN)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.TO_TURN_POINT_GROOM_BRIDE)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.ENTERING_GROOM_BRIDE)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.READY_BGM)
		{
			yield return null;
		}
		while (m_Decoparts.m_State == WeddingPlace.State.PLAYING_BGM)
		{
			yield return null;
		}
		animeManager.Play(CharaAnime.Situp);
		float actionTime2 = animeManager.GetAnimeLength(CharaAnime.Situp);
		float time2 = 0f;
		Vector3 fromPosition2 = GetPosition();
		Vector3 toPosition2 = TransPoint((!m_Param.isRight) ? guest.seatFrontLeft[seatNumber] : guest.seatFrontRight[seatNumber]);
		while (time2 < actionTime2)
		{
			time2 += Time.deltaTime;
			SetPosition(Vector3.Lerp(fromPosition2, toPosition2, time2 / actionTime2));
			yield return null;
		}
		character.PlayLoopAnime(CharaAnime.Wait);
		if (m_Param.isRight)
		{
			SetLookDirection(TransPoint(m_Decoparts.m_LookTargetBackUpPoint));
		}
		else
		{
			SetLookDirection(TransPoint(m_Decoparts.m_LookTargetFrontDownPoint));
		}
		while (m_Decoparts.m_State == WeddingPlace.State.OUT_GROOM_BRIDE)
		{
			if (0.6f < Random.value)
			{
				m_Decoparts.RequestEffect(RevTurn((!m_Param.isRight) ? guest.seatFrontLeft[seatNumber] : guest.seatFrontRight[seatNumber]));
			}
			PlayAnimeAsync(CharaAnime.Glad, Random.Range(1, 4));
			yield return null;
		}
		if (m_Param.isRight)
		{
			GotoRunningLinerNoNormalize(TransPoint(guest.turnPointsRight[seatLine]));
			yield return null;
		}
		else
		{
			GotoRunningLinerNoNormalize(TransPoint(guest.turnPointsLeft[seatLine]));
			yield return null;
		}
		yield return null;
	}

	private Vector3 TransPoint(Vector3 p)
	{
		return m_Decoparts.TransformPoint(p);
	}

	private Vector3 RevTurn(Vector3 p)
	{
		return m_Decoparts.RevisionTurn(p);
	}
}
