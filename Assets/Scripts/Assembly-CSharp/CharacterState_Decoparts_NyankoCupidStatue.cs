using System.Collections;
using UnityEngine;

public class CharacterState_Decoparts_NyankoCupidStatue : CharacterState_DecopartsBase
{
	private NyankoCupidStatue m_Decoparts;

	private NyankoCupidStatue.RoutineParam m_Param;

	private Vector3 m_EntryPos;

	public CharacterState_Decoparts_NyankoCupidStatue(Character chara, CharacterAnimeManager anime)
		: base(chara, anime, CharacterState.Decoparts_NyankoCupidStatue)
	{
	}

	public override void OnFinished()
	{
		base.OnFinished();
		RestoreShadow();
		m_Decoparts.Release(this, m_Param);
		if (m_Decoparts != null)
		{
			m_Decoparts.Finish(m_Param);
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
		m_Param = (NyankoCupidStatue.RoutineParam)param_;
		m_Decoparts = (NyankoCupidStatue)decoparts;
		m_EntryPos = m_Param.entryPoint;
		Vector3 fromPosition = m_Param.entryPoint;
		Vector3 sitFromPosition = m_Param.sitFromPoint;
		Vector3 sitToPosition = m_Param.sitToPoint;
		Vector3 exitPosition = m_Param.exitPoint;
		GotoRunningLinerNoNormalize(fromPosition);
		yield return null;
		GotoRunningLinerNoNormalize(sitFromPosition);
		yield return null;
		playing = true;
		m_Decoparts.Assign(this, m_Param);
		RunAsyncAndBlockedResume(_Wait());
		yield return null;
		if (!RequestingAbort() && _GetPartner() != null)
		{
			character.Direction = (Character.DIRECTION)(((!(fromPosition.x < sitFromPosition.x)) ? 1 : 0) | ((!(fromPosition.y < sitFromPosition.y + 0.3f)) ? 2 : 0));
			animeManager.Play(CharaAnime.Sitdown2);
			float now = 0f;
			float limit = m_Param.toSitTime;
			while (now < limit)
			{
				now += Time.deltaTime;
				SetPosition(Vector3.Lerp(sitFromPosition, sitToPosition, now / limit));
				yield return null;
			}
			animeManager.PlayLoop(CharaAnime.Sit2);
			SetPosition(sitToPosition);
			WaitForSecondWithRequestingAbort(Random.Range(m_Param.minSittingTime, m_Param.maxSittingTime));
			yield return null;
			animeManager.Play(CharaAnime.Situp2);
			float now2 = 0f;
			float limit2 = m_Param.fromSitTime;
			while (now2 < limit2)
			{
				now2 += Time.deltaTime;
				SetPosition(Vector3.Lerp(sitToPosition, sitFromPosition, now2 / limit2));
				yield return null;
			}
		}
		playing = false;
		GotoWalkLinerNoNormalize(exitPosition);
		yield return null;
	}

	private CharacterState_Decoparts_NyankoCupidStatue _GetPartner()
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
