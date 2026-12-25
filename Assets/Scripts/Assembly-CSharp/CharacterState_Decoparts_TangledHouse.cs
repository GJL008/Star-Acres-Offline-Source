using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_TangledHouse : CharacterState_DecopartsBase
{
	private TangledHouse m_Decoparts;

	private TangledHouse.RoutineParam m_Param;

	private TangledHouse.ActionType m_ActionType;

	public CharacterState_Decoparts_TangledHouse(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_TangledHouse)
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
		SetPosition(m_Param.entryPoint);
		if (m_Decoparts != null)
		{
			m_Decoparts.transform.localScale = Vector3.one;
			m_Decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (TangledHouse)decoparts;
		m_Param = (TangledHouse.RoutineParam)param_;
		m_ActionType = TangledHouse.ActionType.TO_ROPE;
		while (true)
		{
			if (m_ActionType == TangledHouse.ActionType.TO_ROPE)
			{
				RunAsyncAndBlockedResume(_ActionToRope());
			}
			else if (m_ActionType == TangledHouse.ActionType.RIDE)
			{
				RunAsyncAndBlockedResume(_ActionRide());
			}
			else if (m_ActionType == TangledHouse.ActionType.TO_IN)
			{
				RunAsyncAndBlockedResume(_ActionToIn());
			}
			else if (m_ActionType == TangledHouse.ActionType.WAIT)
			{
				RunAsyncAndBlockedResume(_ActionWait());
			}
			else if (m_ActionType == TangledHouse.ActionType.LOOKON)
			{
				RunAsyncAndBlockedResume(_ActionLookOn());
			}
			else if (m_ActionType == TangledHouse.ActionType.TO_ROOF)
			{
				RunAsyncAndBlockedResume(_ActionToRoof());
			}
			else if (m_ActionType == TangledHouse.ActionType.SLEEP)
			{
				RunAsyncAndBlockedResume(_ActionSleep());
			}
			else if (m_ActionType == TangledHouse.ActionType.TO_TOP)
			{
				RunAsyncAndBlockedResume(_ActionToTop());
			}
			else if (m_ActionType == TangledHouse.ActionType.TO_EXIT_POINT)
			{
				RunAsyncAndBlockedResume(_ActionToExitPoint());
			}
			else if (m_ActionType == TangledHouse.ActionType.TO_EXIT)
			{
				RunAsyncAndBlockedResume(_ActionToExit());
			}
			else if (m_ActionType == TangledHouse.ActionType.END)
			{
				break;
			}
			yield return null;
		}
	}

	protected IEnumerator _ActionToRope()
	{
		GotoRunningLinerNoNormalize(m_Param.ropeStartPoint);
		yield return null;
		SetLookDirection(m_Param.ropeEndPoint);
		PlayLoop(CharaAnime.Wait);
		yield return new WaitForSeconds(m_Decoparts.m_WaitTimeBeforeRope);
		m_ActionType = TangledHouse.ActionType.RIDE;
	}

	protected IEnumerator _ActionRide()
	{
		animeManager.SetActiveShadow(false);
		character.SetBack();
		SetDirection(true);
		PlayAnimeAndMoveAsync(CharaAnime.RopeClimbing, m_Param.ropeEndPoint, 4.5f);
		yield return null;
		m_ActionType = TangledHouse.ActionType.TO_IN;
	}

	protected IEnumerator _ActionToIn()
	{
		character.SetBack();
		SetDirection();
		PlayJumpMotionAsync(m_Param.doorStartPoint, 7.2f, m_Decoparts.m_ToDoorJumpVector);
		yield return new WaitForSeconds(m_Decoparts.m_WaitTimeBeforeDoor);
		GotoRunningLinerNoNormalize(m_Param.doorThreshouldPoint);
		yield return null;
		GotoRunningLinerNoNormalize(m_Param.doorEndPoint);
		yield return null;
		m_ActionType = TangledHouse.ActionType.WAIT;
	}

	protected IEnumerator _ActionWait()
	{
		PlayLoop(CharaAnime.Wait);
		m_ActionType = TangledHouse.ActionType.LOOKON;
		yield return null;
	}

	protected IEnumerator _ActionLookOn()
	{
		character.SetFront();
		SetDirection();
		PlayLoop(CharaAnime.LieProne);
		yield return null;
		yield return new WaitForSeconds(1f);
		SetPosition(m_Param.lookOnStartPoint);
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.LieProne, m_Param.lookOnThreshouldPoint, 0.2f);
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.LieProne, m_Param.lookOnEndPoint, 0.2f);
		yield return null;
		PlayLoop(CharaAnime.Lay);
		yield return null;
		WaitForSecondWithRequestingAbort(m_Decoparts.m_WaitTimeLookOn);
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Lay, m_Param.lookOnThreshouldPoint, 0.2f);
		yield return null;
		PlayAnimeAndMoveAsync(CharaAnime.Lay, m_Param.lookOnStartPoint, 0.2f);
		yield return null;
		PlayLoop(CharaAnime.Wait);
		yield return new WaitForSeconds(m_Decoparts.m_WaitTimeAfterLookOn);
		character.SetFront();
		SetDirection(true);
		m_ActionType = TangledHouse.ActionType.TO_ROOF;
	}

	protected IEnumerator _ActionToRoof()
	{
		character.SetFront();
		SetDirection(true);
		yield return null;
		PlayLoop(CharaAnime.Wait);
		SetPosition(m_Param.toRoofStartPoint);
		float now = 0f;
		float limit = m_Decoparts.m_ActionTimeToRoofThrethould;
		while (now < limit)
		{
			now += Time.deltaTime;
			SetPosition(Vector3.Lerp(m_Param.toRoofStartPoint, m_Param.toRoofThreshouldPoint, now / limit));
			yield return null;
		}
		animeManager.SetActiveShadow(true);
		PlayJumpMotionAsync(m_Param.toRoofEndPoint);
		yield return null;
		m_ActionType = TangledHouse.ActionType.SLEEP;
	}

	protected IEnumerator _ActionSleep()
	{
		foreach (Vector3 p in m_Param.sleepThrethouldPoints)
		{
			GotoRunningLinerNoNormalize(p);
			yield return null;
		}
		GotoRunningLinerNoNormalize(m_Param.sleepPoint);
		yield return null;
		character.SetFront();
		PlayAnimeAsync(CharaAnime.SleepBegin);
		yield return null;
		PlayLoop(CharaAnime.Sleeping);
		float now = 0f;
		float limit = Random.Range(m_Decoparts.m_MinSleepTime, m_Decoparts.m_MaxSleepTime);
		while (now < limit && !RequestingAbort())
		{
			now += Time.deltaTime;
			yield return null;
		}
		PlayAnimeAsync(CharaAnime.SleepEnd);
		yield return null;
		m_ActionType = TangledHouse.ActionType.TO_EXIT_POINT;
	}

	protected IEnumerator _ActionToTop()
	{
		yield return null;
	}

	protected IEnumerator _ActionToExitPoint()
	{
		GotoRunningLinerNoNormalize(m_Param.exitStartPoint);
		yield return null;
		character.SetFront();
		yield return null;
		m_ActionType = TangledHouse.ActionType.TO_EXIT;
	}

	protected IEnumerator _ActionToExit()
	{
		HideShadow();
		Vector3 fromPos = m_Param.exitStartPoint;
		Vector3 toPos = m_Param.exitThrethouldPoint;
		Bezier2 bezier = new Bezier2(fromPos, (fromPos + toPos) * 0.5f + Character.JumpVector * m_Decoparts.m_ToExitJumpVector, toPos);
		character.Direction = (Character.DIRECTION)(((fromPos.x < toPos.x) ? 1 : 0) | 0);
		PlayAnimeAsync(CharaAnime.Jump1);
		yield return null;
		character.Direction = (Character.DIRECTION)(((fromPos.x < toPos.x) ? 1 : 0) | 0);
		animeManager.Play(CharaAnime.Jump2);
		float limit = animeManager.GetAnimeLength(CharaAnime.Jump2) + m_Decoparts.m_ToExitJumpTimeOffset;
		float t = 0f;
		while (t < limit)
		{
			SetPosition(bezier.GetPointAtTime(t / limit));
			t += Time.deltaTime;
			yield return null;
		}
		SetPosition(bezier.GetPointAtTime(1f));
		switch (Random.Range(0, 3))
		{
		case 1:
			RestoreShadow();
			animeManager.PlayLoop(CharaAnime.HalfSitting);
			WaitForSecond(0.13334f);
			yield return null;
			WaitForSecond(2f);
			yield return null;
			break;
		case 2:
			RestoreShadow();
			animeManager.PlayLoop(CharaAnime.HalfSitting);
			WaitForSecond(0.13334f);
			yield return null;
			PlayAnimeAndWaitTime(CharaAnime.Tumble1);
			yield return null;
			WaitForSecond(1f);
			yield return null;
			PlayAnimeAsync(CharaAnime.Angry);
			WaitForSecond(1f);
			yield return null;
			break;
		default:
			RestoreShadow();
			animeManager.PlayLoop(CharaAnime.HalfSitting);
			WaitForSecond(0.13334f);
			yield return null;
			WaitForSecond(Random.Range(0f, 1f));
			yield return null;
			PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
			yield return null;
			animeManager.PlayLoop(CharaAnime.SigPose);
			WaitForSecondWithRequestingAbort(2f);
			yield return null;
			PlayAnimeAndWaitTime(CharaAnime.SigPoseReserve);
			yield return null;
			break;
		}
		GotoWalkLinerNoNormalize(m_Param.exitEndPoint);
		yield return null;
		m_ActionType = TangledHouse.ActionType.END;
	}
}
