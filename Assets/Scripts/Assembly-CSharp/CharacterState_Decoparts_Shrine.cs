using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterState_Decoparts_Shrine : CharacterState_DecopartsBase
{
	private Shrine m_Decoparts;

	private Shrine.RoutineParam m_Param;

	private Vector3 m_EntryPos;

	public CharacterState_Decoparts_Shrine(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Shrine)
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
		SetPosition(m_EntryPos);
		RestoreShadow();
		if (decoparts != null)
		{
			decoparts.transform.localScale = Vector3.one;
			decoparts.transform.localRotation = Quaternion.Euler(Vector3.zero);
		}
		m_Decoparts.ResetDoor();
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (Shrine)decoparts;
		m_Param = (Shrine.RoutineParam)param_;
		m_EntryPos = decoparts.transform.localPosition + m_Param.entryPoint;
		if (m_Param.isEnteringMode)
		{
			RunAsyncAndBlockedResume(_EnteringMode());
			yield return null;
		}
		else
		{
			RunAsyncAndBlockedResume(_SitMode());
			yield return null;
		}
	}

	private IEnumerator _EnteringMode()
	{
		Vector3 stayPos = decoparts.transform.localPosition + m_Param.stayPoint;
		Vector3 exitPos = decoparts.transform.localPosition + m_Param.exitPoint;
		List<Vector3> toStayPosList = new List<Vector3>();
		Vector3[] toStayPoints = m_Param.toStayPoints;
		foreach (Vector3 p in toStayPoints)
		{
			toStayPosList.Add(decoparts.transform.localPosition + p);
		}
		List<Vector3> m_ToExitPosList = new List<Vector3>();
		Vector3[] toExitPoints = m_Param.toExitPoints;
		foreach (Vector3 p2 in toExitPoints)
		{
			m_ToExitPosList.Add(decoparts.transform.localPosition + p2);
		}
		GotoRunningLinerNoNormalize(toStayPosList.ToArray());
		yield return null;
		UpdateCharacterDivision(true);
		animeManager.Play(CharaAnime.Wait);
		yield return new WaitForSeconds(0.5f);
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating())
		{
			yield return null;
		}
		RunAsyncAndBlockedResume(m_Decoparts.OpenDoor());
		yield return null;
		GotoRunningLinerNoNormalize(stayPos);
		yield return null;
		RunAsyncAndBlockedResume(m_Decoparts.CloseDoor());
		yield return null;
		m_Decoparts.RequestLockAnimation(false);
		playing = true;
		animeManager.Play(CharaAnime.Sit);
		Vector3 sitDownPosition = character.transform.localPosition;
		sitDownPosition += Vector3.forward * 0.1f;
		SetPosition(sitDownPosition);
		UpdateCharacterDivision(false);
		m_Decoparts.ReqPlayBGM();
		WaitForSecondWithRequestingAbort(m_Param.soundLength);
		yield return null;
		m_Decoparts.ReqStopBGM();
		m_Decoparts.RequestLockAnimation(true);
		while (m_Decoparts.IsAnimating() || !m_Decoparts.CanExitRoom())
		{
			yield return null;
		}
		Vector3 sitUpPosition = character.transform.localPosition;
		sitUpPosition += Vector3.back * 0.1f;
		SetPosition(sitUpPosition);
		playing = false;
		RunAsyncAndBlockedResume(m_Decoparts.OpenDoor());
		yield return null;
		for (int index = 0; index < m_ToExitPosList.Count; index++)
		{
			GotoRunningLinerNoNormalize(m_ToExitPosList[index]);
			yield return null;
			if (index == 0)
			{
				PlayLoop(CharaAnime.Wait);
				yield return null;
				RunAsyncAndBlockedResume(m_Decoparts.CloseDoor());
				yield return null;
				m_Decoparts.RequestLockAnimation(false);
			}
		}
		GotoRunningLinerNoNormalize(exitPos);
		yield return null;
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

	private IEnumerator _SitMode()
	{
		Vector3 sitPosition = decoparts.transform.localPosition + m_Param.sitPoint;
		List<Vector3> sitThreasholdPoint = new List<Vector3>();
		Vector3[] sitThreasholdPoint2 = m_Param.sitThreasholdPoint;
		foreach (Vector3 p in sitThreasholdPoint2)
		{
			sitThreasholdPoint.Add(decoparts.transform.localPosition + p);
		}
		foreach (Vector3 p2 in sitThreasholdPoint)
		{
			GotoWalkLinerNoNormalize(p2);
			yield return null;
		}
		PlayAnimeAndMoveAsync(CharaAnime.Sitdown, sitPosition, animeManager.GetAnimeLength(CharaAnime.Sitdown));
		yield return null;
		HideShadow();
		animeManager.PlayLoop(CharaAnime.Sit);
		WaitForSecondWithRequestingAbort(Random.Range(m_Param.minSitTimeSec, m_Param.maxSitTimeSec));
		yield return null;
		sitThreasholdPoint.Reverse();
		PlayAnimeAndMoveAsync(CharaAnime.Situp, sitThreasholdPoint[0], animeManager.GetAnimeLength(CharaAnime.Situp));
		yield return null;
		RestoreShadow();
		foreach (Vector3 p3 in sitThreasholdPoint)
		{
			GotoWalkLinerNoNormalize(p3);
			yield return null;
		}
		GotoRunningLinerNoNormalize(m_EntryPos);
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
