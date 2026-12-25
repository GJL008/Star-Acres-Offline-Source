using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_Shrine2 : CharacterState_DecopartsBase
{
	private Shrine2 m_Decoparts;

	private Shrine2.RoutineParam m_Param;

	private Vector3 m_EntryPos;

	public CharacterState_Decoparts_Shrine2(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_Shrine2)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		m_Decoparts.Release(this, m_Param);
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish(m_Param.useMask, m_Param.characterIndex);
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
		RunAsyncAndBlockedResume(base.OnDecopartsMoving());
		yield return null;
	}

	protected override IEnumerator DecopartsRoutine(object param_, bool resumed)
	{
		m_Decoparts = (Shrine2)decoparts;
		m_Param = (Shrine2.RoutineParam)param_;
		m_EntryPos = m_Param.entryPoint;
		Vector3 decoPos = m_Decoparts.transform.localPosition;
		Vector3[] toSitPoints = m_Param.toSitPoints;
		foreach (Vector3 p in toSitPoints)
		{
			GotoRunningLinerNoNormalize(p);
			yield return null;
		}
		GotoRunningLinerNoNormalize(m_Param.sitPoint);
		yield return null;
		m_Decoparts.Assign(this, m_Param);
		RunAsyncAndBlockedResume(_Wait());
		yield return null;
		if (!RequestingAbort() && _GetPartner() != null)
		{
			if (m_Decoparts.IsTurned())
			{
				character.Direction = Character.DIRECTION.Left;
			}
			else
			{
				character.Direction = Character.DIRECTION.Right;
			}
			WaitForSecondWithRequestingAbort(1f);
			yield return null;
			m_Decoparts.RequestPlayBGM();
			yield return null;
			animeManager.PlayLoop(CharaAnime.Crouch);
			WaitForSecondWithRequestingAbort(m_Param.sitTimeSec);
			yield return null;
			m_Decoparts.RequestStopBGM();
			yield return null;
			PlayAnimeAsync(CharaAnime.FarmCare);
			yield return null;
		}
		m_Decoparts.Release(this, m_Param);
		playing = false;
		Vector3[] toExitPoints = m_Param.toExitPoints;
		foreach (Vector3 p2 in toExitPoints)
		{
			GotoWalkLinerNoNormalize(p2);
			yield return null;
		}
		GotoWalkLinerNoNormalize(m_Param.exitPoint);
		yield return null;
	}

	private CharacterState_Decoparts_Shrine2 _GetPartner()
	{
		return m_Decoparts.GetPartner(m_Param);
	}

	private IEnumerator _Wait()
	{
		animeManager.PlayLoop(CharaAnime.Wait);
		float actionTimer = 0f;
		float limit = m_Param.maxWaitTimeSec;
		while (_GetPartner() == null && !RequestingAbort() && limit > 0f)
		{
			float dt = Time.deltaTime;
			actionTimer -= dt;
			limit -= dt;
			if (actionTimer < 0f)
			{
				if (decoparts.GetGotoDecopartsChara() == 0)
				{
					CatController.GotoFreeCatToDecoparts(objManager, false, 1);
				}
				else
				{
					limit += actionTimer * 0.5f;
				}
				Character.DIRECTION beforeDirection = character.Direction;
				character.SetLeftOrRight(Random.Range(0, 2) == 0);
				character.SetFrontOrBack(Random.Range(0, 2) == 0);
				actionTimer = m_Param.waitActionInterval;
				if (character.Direction != beforeDirection)
				{
					animeManager.UpdateImage();
				}
			}
			yield return null;
		}
		if (_GetPartner() == null)
		{
			PlayAnimeAsync(CharaAnime.Heartbroken, 3);
			yield return null;
		}
	}
}
